using System.Data;
using Microsoft.Data.Sqlite;
using PhanMemThiDua2026;
using Xunit;

namespace PhanMemThiDua2026.Tests
{
    /// <summary>
    /// Form2_01_PhanLoai_DanhSach là gốc: sửa thông tin ở danh sách thì Ba nhất / thi đua / khen thưởng đổi theo; dữ liệu lịch sử giữ nguyên.
    /// Kèm bộ nạp danh sách nhanh và tìm theo Số hiệu trên cột còn mã hóa.
    /// </summary>
    public sealed class DongBoThongTinCBCSTests : IDisposable
    {
        private const CheDoDoiTuong CheDo = CheDoDoiTuong.CBCS;
        private readonly string _c2 = Path.Combine(Path.GetTempPath(), $"pmtd_dongbo_{Guid.NewGuid():N}_2.db");
        private readonly string _c4 = Path.Combine(Path.GetTempPath(), $"pmtd_dongbo_{Guid.NewGuid():N}_4.db");

        private static readonly string[] CotGoc =
            { "HoVaTen", "SoHieu", "NamSinh", "QueQuan", "NgayVaoCAND", "CapBac", "ChucVu", "DonVi", "PhanLoai", "GhiChu" };
        private static string M(string s) => Module_BaoMatAES.MaHoa(s);
        private static string R(string s) => Module_DongBoThiDua.GiaiMaAnToan(s);

        private static void Chay(string csdl, string sql, params string[] giaTri)
        {
            using var cn = new SqliteConnection($"Data Source={csdl};Pooling=False");
            cn.Open();
            using var cmd = cn.CreateCommand();
            cmd.CommandText = sql;
            for (int i = 0; i < giaTri.Length; i++) cmd.Parameters.AddWithValue($"@p{i}", giaTri[i]);
            cmd.ExecuteNonQuery();
        }
        private static List<Dictionary<string, string>> Doc(string csdl, string bang)
        {
            using var cn = new SqliteConnection($"Data Source={csdl};Pooling=False");
            cn.Open();
            using var cmd = cn.CreateCommand();
            cmd.CommandText = $"SELECT * FROM {bang} ORDER BY ID";
            using var rd = cmd.ExecuteReader();
            var ds = new List<Dictionary<string, string>>();
            while (rd.Read())
                ds.Add(Enumerable.Range(0, rd.FieldCount).ToDictionary(rd.GetName, i => rd.IsDBNull(i) ? "" : rd.GetValue(i).ToString()!));
            return ds;
        }
        private static void TaoBang(string csdl, string bang, params string[] cot) =>
            Chay(csdl, $"CREATE TABLE {bang} (ID INTEGER PRIMARY KEY AUTOINCREMENT, {string.Join(", ", cot.Select(c => c + " TEXT"))})");
        private static void Them(string csdl, string bang, params (string Cot, string GiaTri)[] o) =>
            Chay(csdl, $"INSERT INTO {bang} ({string.Join(",", o.Select(x => x.Cot))}) VALUES ({string.Join(",", o.Select((_, i) => $"@p{i}"))})",
                 o.Select(x => M(x.GiaTri)).ToArray());

        private string Goc => Module_CheDoDoiTuong.DanhSach(CheDo);
        private string BaNhat => Module_CheDoDoiTuong.BaNhat(CheDo);
        private string SoVang => Module_CheDoDoiTuong.SoVangBaNhat(CheDo);
        private string ThiDua => Module_CheDoDoiTuong.ThiDuaThang(CheDo);
        private string Khen => Module_CheDoDoiTuong.KhenThuongNguoi(CheDo);
        private string GiayKhen => Module_CheDoDoiTuong.GiayKhen(CheDo);

        public DongBoThongTinCBCSTests()
        {
            TaoBang(_c2, Goc, CotGoc);
            TaoBang(_c2, BaNhat, CotGoc.Append("ThanhTich").ToArray());
            TaoBang(_c2, SoVang, CotGoc);
            TaoBang(_c4, ThiDua, "HoVaTen", "SoHieu", "DonVi", "Thang_1");
            TaoBang(_c4, Khen, "HoVaTen", "SoHieu", "DonVi");
            TaoBang(_c4, GiayKhen, "HoVaTen", "SoHieu", "DonVi");
            foreach (var (sh, ten) in new[] { ("100001", "Nguyễn Văn A"), ("100002", "Trần Văn B") })
            {
                Them(_c2, Goc, ("HoVaTen", ten + " (mới)"), ("SoHieu", sh), ("NamSinh", "1990"), ("CapBac", "U2"), ("ChucVu", "Tổ trưởng"),
                     ("DonVi", "Đội 2"), ("PhanLoai", "Loại 1"), ("GhiChu", ""));
                foreach (var bang in new[] { BaNhat, SoVang })
                    Them(_c2, bang, ("HoVaTen", ten), ("SoHieu", sh), ("NamSinh", "1989"), ("CapBac", "U1"), ("ChucVu", "Cán bộ"),
                         ("DonVi", "Đội 1"), ("GhiChu", "ghi chú cũ"));
                foreach (var bang in new[] { ThiDua, Khen, GiayKhen })
                    Them(_c4, bang, ("HoVaTen", ten), ("SoHieu", sh), ("DonVi", "Đội 1"));
            }
            Chay(_c2, $"UPDATE {BaNhat} SET ThanhTich = @p0", M("thành tích riêng"));
        }

        [Fact]
        public void MotNguoi_CapNhatBangDangDung_GiuNguyenLichSuVaNguoiKhac()
        {
            var kq = Module_DongBoThongTinCBCS.DongBo(_c2, _c4, CheDo, new[] { " 100001 " });
            Assert.Empty(kq.Loi);
            Assert.Equal((1, 1, 1), (kq.BaNhat, kq.ThiDua, kq.KhenThuong));
            var b = Doc(_c2, BaNhat);
            Assert.Equal("Nguyễn Văn A (mới)", R(b[0]["HoVaTen"]));
            Assert.Equal("1990", R(b[0]["NamSinh"]));
            Assert.Equal("U2", R(b[0]["CapBac"]));
            Assert.Equal("Tổ trưởng", R(b[0]["ChucVu"]));
            Assert.Equal("Đội 2", R(b[0]["DonVi"]));
            Assert.Equal("", R(b[0]["GhiChu"]));                     // xóa ghi chú ở Form2_01_PhanLoai_DanhSach cũng lan sang
            Assert.Equal("thành tích riêng", R(b[0]["ThanhTich"]));  // cột riêng của Ba nhất giữ nguyên
            Assert.Equal("Trần Văn B", R(b[1]["HoVaTen"]));          // người không sửa
            Assert.Equal("Đội 2", R(Doc(_c4, ThiDua)[0]["DonVi"]));
            Assert.Equal("Nguyễn Văn A (mới)", R(Doc(_c4, Khen)[0]["HoVaTen"]));
            Assert.Equal("Đội 1", R(Doc(_c2, SoVang)[0]["DonVi"]));  // lịch sử
            Assert.Equal("Đội 1", R(Doc(_c4, GiayKhen)[0]["DonVi"]));
        }

        [Fact]
        public void ToanBo_ChayLaiKhongGhiThem()
        {
            var lan1 = Module_DongBoThongTinCBCS.DongBo(_c2, _c4, CheDo);
            Assert.Equal(6, lan1.TongSoDong);
            Assert.Equal(0, Module_DongBoThongTinCBCS.DongBo(_c2, _c4, CheDo).TongSoDong);
        }

        [Fact]
        public void SoHieuTrungTrongPhanLoai_BoQua()
        {
            Them(_c2, Goc, ("HoVaTen", "Người trùng số"), ("SoHieu", "100001"), ("DonVi", "Đội 9"));
            var kq = Module_DongBoThongTinCBCS.DongBo(_c2, _c4, CheDo, new[] { "100001" });
            Assert.Equal(0, kq.TongSoDong);
            Assert.Equal("Đội 1", R(Doc(_c4, ThiDua)[0]["DonVi"]));
        }

        [Fact]
        public void HoTenDonViTrong_KhongXoaGiaTriDangCo()
        {
            Chay(_c2, $"UPDATE {Goc} SET DonVi = ''");
            Module_DongBoThongTinCBCS.DongBo(_c2, _c4, CheDo);
            Assert.Equal("Đội 1", R(Doc(_c4, ThiDua)[0]["DonVi"]));
            Assert.Equal("Đội 1", R(Doc(_c2, BaNhat)[0]["DonVi"]));
        }

        [Fact]
        public void NapDanhSach_SapTheoSTT_GiaiMaDungCot_TimDuocSoHieuConMaHoa()
        {
            Chay(_c2, "CREATE TABLE Nap (ID INTEGER PRIMARY KEY, STT INTEGER, HoVaTen TEXT, SoHieu TEXT, DonVi TEXT, PhanLoai TEXT, GhiChu TEXT)");
            Chay(_c2, "INSERT INTO Nap VALUES (1, 2, @p0, @p1, @p2, NULL, @p3)", M("Người Hai"), M("725002"), M("Đội 1"), M("ghi"));
            Chay(_c2, "INSERT INTO Nap VALUES (2, 1, @p0, @p1, @p2, NULL, NULL)", M("Người Một"), M("725001"), M("Đội 1"));
            using var cn = new SqliteConnection($"Data Source={_c2};Pooling=False");
            cn.Open();
            DataTable dt = Module_NapDanhSach.Doc(cn, "Nap", new[] { "HoVaTen", "DonVi" }, R, new[] { "SoHieu" });
            Assert.Equal("Người Một", dt.Rows[0]["HoVaTen"]);
            Assert.Equal(2L, dt.Rows[1]["STT"]);
            Assert.Equal(DBNull.Value, dt.Rows[0]["PhanLoai"]);
            Assert.NotEqual("725001", dt.Rows[0]["SoHieu"]);   // cột này vẫn giữ bản mã trong RAM
            var loc = BoLocDanhSach.TaoTu(dt, R);
            Assert.Equal(new[] { 1 }, loc.Loc("725002", null, null, false, Array.Empty<string>()));
            Assert.Empty(loc.Loc("v5", null, null, false, Array.Empty<string>())!);   // không khớp vào chuỗi mã
        }

        public void Dispose()
        {
            foreach (var f in new[] { _c2, _c4 })
                try { File.Delete(f); } catch { /* tệp tạm */ }
        }
    }
}
