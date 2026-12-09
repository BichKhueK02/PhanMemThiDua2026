using Microsoft.Data.Sqlite;
using PhanMemThiDua2026;
using Xunit;

namespace PhanMemThiDua2026.Tests
{
    /// <summary>Module_ThongKeQuanSo: đếm quân số theo đơn vị + phân loại hoàn toàn trên RAM, dùng chung cho Bảng 1/Bảng 2/BCH.</summary>
    [Collection("OnDinhCheDo")]   // chạy riêng: dùng trạng thái chung (chế độ đang chạy, bộ đệm, Bảng 2 đã công bố)
    public sealed class ThongKeQuanSoTests : IDisposable
    {
        private readonly string _db = Path.Combine(Path.GetTempPath(), $"pmtd_quanso_{Guid.NewGuid():N}.db");
        private static string M(string s) => Module_BaoMatAES.MaHoa(s);

        public ThongKeQuanSoTests()
        {
            Chay("CREATE TABLE DanhSach_CBCS (ID INTEGER PRIMARY KEY AUTOINCREMENT, DonVi TEXT, PhanLoai TEXT);" +
                 "CREATE TABLE QuanSoThiDuaD2_CBCS (ID INTEGER PRIMARY KEY AUTOINCREMENT, DonVi TEXT, TongQS TEXT);");
        }

        public void Dispose()
        {
            Module_ThongKeQuanSo.XoaBoDem();
            SqliteConnection.ClearAllPools();
            foreach (var f in new[] { _db, _db + "-wal", _db + "-shm" })
                try { File.Delete(f); } catch { }
        }

        private void Chay(string sql, params string?[] p)
        {
            using var cn = new SqliteConnection($"Data Source={_db};Pooling=False");
            cn.Open();
            using var cmd = cn.CreateCommand();
            cmd.CommandText = sql;
            for (int i = 0; i < p.Length; i++) cmd.Parameters.AddWithValue($"@p{i}", (object?)p[i] ?? DBNull.Value);
            cmd.ExecuteNonQuery();
        }
        private void Them(string? donVi, string? phanLoai) =>
            Chay("INSERT INTO DanhSach_CBCS (DonVi, PhanLoai) VALUES (@p0, @p1)", donVi, phanLoai);
        private static DongQuanSo Dv(AnhQuanSo anh, string ten) => Assert.Single(anh.DonVi, r => r.DonVi == ten);

        [Fact]
        public void DemDungTheoDonVi_VaTong_KhongGhiCSDL()
        {
            Them(M("Đội A"), M("Loại 1"));
            Them(M("Đội A"), M("Loại 2"));
            Them(M("Đội A"), M("Loại 3"));
            Them(M("Đội B"), M("Loại 4"));
            Them(M("Đội B"), "");
            Them(M("Đội A"), M("loại 2"));     // khác hoa/thường vẫn là Loại 2
            Them("Đội B", "Loai 1");            // dữ liệu chữ thường cũ, không dấu

            var anh = Module_ThongKeQuanSo.Lay(_db, CheDoDoiTuong.CBCS);

            var a = Dv(anh, "Đội A");
            Assert.Equal((4, 1, 2, 1, 0, 0), (a.TongQS, a.Loai1, a.Loai2, a.Loai3, a.Loai4, a.KhongPL));
            var b = Dv(anh, "Đội B");
            Assert.Equal((3, 1, 0, 0, 1, 1), (b.TongQS, b.Loai1, b.Loai2, b.Loai3, b.Loai4, b.KhongPL));
            Assert.Equal((7, 2, 2, 1, 1, 1), (anh.Tong.TongQS, anh.Tong.Loai1, anh.Tong.Loai2, anh.Tong.Loai3, anh.Tong.Loai4, anh.Tong.KhongPL));

            // Không ghi gì vào bảng quân số cũ
            using var cn = new SqliteConnection($"Data Source={_db};Pooling=False");
            cn.Open();
            using var cmd = cn.CreateCommand();
            cmd.CommandText = "SELECT COUNT(*) FROM QuanSoThiDuaD2_CBCS";
            Assert.Equal(0L, (long)cmd.ExecuteScalar()!);
        }

        [Fact]
        public void NguoiThieuDonVi_OHong_PhanLoaiLa_DuocDemRieng()
        {
            Them(M("Đội A"), M("Loại 1"));
            Them(null, M("Loại 1"));                 // thiếu đơn vị
            Them("v5|hong-khong-giai-duoc", M("Loại 1"));   // ô đơn vị hỏng: KHÔNG được thành một dòng đơn vị rác
            Them(M("Đội A"), "v5|hong");             // ô phân loại hỏng => Không PL
            Them(M("Đội A"), M("Xuất sắc"));         // giá trị lạ => Không PL

            var anh = Module_ThongKeQuanSo.Lay(_db, CheDoDoiTuong.CBCS);

            Assert.Single(anh.DonVi);
            Assert.Equal(1, anh.SoKhongDonVi);
            Assert.Equal(1, anh.SoDonViHong);
            Assert.Equal(1, anh.SoPhanLoaiHong);
            Assert.Equal(1, anh.PhanLoaiLa["Xuất sắc"]);
            Assert.Equal(2, anh.Tong.KhongPL);
        }

        [Fact]
        public void BoDem_DungLaiKhiKhongDoi_QuetLaiKhiCSDLDoi()
        {
            Them(M("Đội A"), M("Loại 1"));
            var lan1 = Module_ThongKeQuanSo.Lay(_db, CheDoDoiTuong.CBCS);
            Assert.Same(lan1, Module_ThongKeQuanSo.Lay(_db, CheDoDoiTuong.CBCS));

            // KHÔNG báo thay đổi (không DataCache.Clear / DanhDauThayDoi): module vẫn phải thấy ngay
            Them(M("Đội A"), M("Loại 3"));
            var lan2 = Module_ThongKeQuanSo.Lay(_db, CheDoDoiTuong.CBCS);
            Assert.NotSame(lan1, lan2);
            Assert.Equal(2, lan2.Tong.TongQS);

            // Khôi phục / chuyển giao gọi XoaBoDemDamBao => ảnh chụp cũ bị bỏ
            Module_CheDoDoiTuong.XoaBoDemDamBao();
            Assert.NotSame(lan2, Module_ThongKeQuanSo.Lay(_db, CheDoDoiTuong.CBCS));
        }

        /// <summary>
        /// Trường hợp khó nhất cho bộ đệm: chỉ SỬA phân loại 1 người (không thêm/xóa dòng, độ dài ô như cũ), ghi qua kết nối khác
        /// trong lúc kết nối chung (pooling, WAL) đang mở — như Form2_2 ghi rồi Trang chủ hỏi ngay. Không được trả số cũ.
        /// </summary>
        [Fact]
        public void SuaPhanLoai_KhongBao_KhongDoiDoDai_NhanNgay()
        {
            Chay("PRAGMA journal_mode=WAL;");
            for (int i = 0; i < 50; i++) Them(M("Đội A"), M("Loại 2"));
            using var giuMo = new SqliteConnection($"Data Source={_db}");   // kết nối dùng chung, giữ mở như phần mềm thật
            giuMo.Open();
            var truoc = Module_ThongKeQuanSo.Lay(giuMo, _db, CheDoDoiTuong.CBCS);
            Assert.Equal((0, 50, 0), (truoc.Tong.Loai1, truoc.Tong.Loai2, truoc.Tong.Loai3));

            for (int lan = 1; lan <= 5; lan++)
            {
                // Loại 2 -> Loại 1 cho 1 người mỗi lượt, ghi ngay rồi hỏi ngay (cùng mili giây)
                Chay("UPDATE DanhSach_CBCS SET PhanLoai = @p0 WHERE ID = @p1", M("Loại 1"), lan.ToString());
                var sau = Module_ThongKeQuanSo.Lay(giuMo, _db, CheDoDoiTuong.CBCS);
                Assert.Equal((lan, 50 - lan), (sau.Tong.Loai1, sau.Tong.Loai2));
            }
            // Ghi lại ĐÚNG giá trị cũ (bản mã mới, nội dung giải mã như cũ) => đếm lại, số không đổi
            Chay("UPDATE DanhSach_CBCS SET PhanLoai = @p0 WHERE ID = 1", M("Loại 1"));
            Assert.Equal(5, Module_ThongKeQuanSo.Lay(giuMo, _db, CheDoDoiTuong.CBCS).Tong.Loai1);
            // Xóa người, đổi đơn vị
            Chay("DELETE FROM DanhSach_CBCS WHERE ID = 50");
            Chay("UPDATE DanhSach_CBCS SET DonVi = @p0 WHERE ID = 49", M("Đội B"));
            var cuoi = Module_ThongKeQuanSo.Lay(giuMo, _db, CheDoDoiTuong.CBCS);
            Assert.Equal(49, cuoi.Tong.TongQS);
            Assert.Equal(1, Dv(cuoi, "Đội B").TongQS);
        }

        [Fact]
        public void Bang1_SapTheoUuTien_DongTongCuoi_PhanTramNhuCu()
        {
            Them(M("Đội B"), M("Loại 3"));
            Them(M("Đội A"), M("Loại 1"));
            Them(M("Đội A"), M("Loại 2"));
            Them(M("Đội A"), M("Loại 2"));
            Them(M("Đội A"), M("Loại 3"));

            var anh = Module_ThongKeQuanSo.Lay(_db, CheDoDoiTuong.CBCS);
            var dt = Module_ThongKeQuanSo.TaoBang1(anh, new[] { "Đội A", "Đội C" });   // Đội C không có ai => không hiện

            Assert.Equal(new[] { "Đội A", "Đội B", "Tổng cộng" }, dt.Rows.Cast<System.Data.DataRow>().Select(r => (string)r["DonVi"]));
            var a = dt.Rows[0];
            Assert.Equal(Math.Round(100.0 / 3, 2).ToString(), a["PhanTramLoai_1"]);   // L1/(L1+L2)
            Assert.Equal(Math.Round(75.0, 2).ToString(), a["PhanTramLoai_2"]);        // (L1+L2)/Tổng
            Assert.Equal(5, dt.Rows[2]["TongQS"]);
        }

        [Fact]
        public void ChiHuy_DemQuanSoTheoDonVi_DungChungAnhChup()
        {
            Them(M("BCH"), M("Loại 1"));
            Them(M("BCH"), M("Loại 2"));
            Them(M("Đội A"), M("Loại 2"));
            using var cn = new SqliteConnection($"Data Source={_db};Pooling=False;Mode=ReadOnly");
            cn.Open();
            var d = Module_ChiHuy.DemQuanSoTheoDonVi(cn);
            Assert.Equal(2, d["BCH"]);
            Assert.Equal(1, d["Đội A"]);
        }

        /// <summary>
        /// Bảng 1 mới phải trùng TỪNG Ô với thuật toán cũ của Form1_6 (chép nguyên văn dưới đây) trên dữ liệu ngẫu nhiên
        /// gồm đơn vị ưu tiên có/không có người, đơn vị chưa khai báo, phân loại trống.
        /// </summary>
        [Fact]
        public void Bang1_TrungTungO_VoiThuatToanCu_DuLieuNgauNhien()
        {
            var rnd = new Random(20261209);
            string[] donVi = { "BCH", "C1,D2", "C2,D2", "Trung đội 10", "Trung đội 2", "TTM,D2" };
            string[] pl = { "Loại 1", "Loại 2", "Loại 3", "Loại 4", "", "Không PL" };
            var duLieu = new List<(string Dv, string Pl)>();
            using (var cn = new SqliteConnection($"Data Source={_db};Pooling=False"))
            {
                cn.Open();
                using var tx = cn.BeginTransaction();
                using var cmd = cn.CreateCommand();
                cmd.Transaction = tx;
                cmd.CommandText = "INSERT INTO DanhSach_CBCS (DonVi, PhanLoai) VALUES (@a, @b)";
                var a = cmd.Parameters.Add("@a", SqliteType.Text); var b = cmd.Parameters.Add("@b", SqliteType.Text);
                for (int i = 0; i < 3000; i++)
                {
                    var x = (donVi[rnd.Next(donVi.Length)], pl[rnd.Next(pl.Length)]);
                    duLieu.Add(x);
                    a.Value = M(x.Item1); b.Value = x.Item2.Length == 0 ? "" : M(x.Item2);
                    cmd.ExecuteNonQuery();
                }
                tx.Commit();
            }
            string[] uuTien = { "TTM,D2", "Đơn vị trống", "C2,D2", "BCH" };

            var moi = Module_ThongKeQuanSo.TaoBang1(Module_ThongKeQuanSo.Lay(_db, CheDoDoiTuong.CBCS), uuTien);
            var cu = Bang1Cu(duLieu, uuTien);

            Assert.Equal(cu.Count, moi.Rows.Count);
            for (int r = 0; r < cu.Count; r++)
                for (int c = 0; c < 12; c++)
                    Assert.Equal(Convert.ToString(cu[r][c]), Convert.ToString(moi.Rows[r][c]));
        }

        // Chép nguyên văn logic QuetVaTinhBang1 bản trước 09/12 (trừ phần đọc CSDL)
        private static List<object[]> Bang1Cu(List<(string Dv, string Pl)> duLieu, string[] donViUuTien)
        {
            var thuTu = new List<string>();
            var dict = new Dictionary<string, int[]>(Module_DonVi.SoSanhBang);
            foreach (var dv in donViUuTien)
            {
                if (string.IsNullOrWhiteSpace(dv) || dict.ContainsKey(dv)) continue;
                dict[dv] = new int[6]; thuTu.Add(dv);
            }
            foreach (var (donvi, phanloai) in duLieu)
            {
                if (donvi.Length == 0) continue;
                if (!dict.TryGetValue(donvi, out var tk)) { tk = new int[6]; dict[donvi] = tk; thuTu.Add(donvi); }
                tk[0]++;
                switch (phanloai)
                {
                    case Module_HeThong.Loai_1: tk[1]++; break;
                    case Module_HeThong.Loai_2: tk[2]++; break;
                    case Module_HeThong.Loai_3: tk[3]++; break;
                    case Module_HeThong.Loai_4: tk[4]++; break;
                    default: tk[5]++; break;
                }
            }
            static string Pt(double tu, double mau) => mau > 0 ? Math.Round(tu * 100.0 / mau, 2).ToString() : "0";
            var kq = new List<object[]>();
            int sQS = 0, s1 = 0, s2 = 0, s3 = 0, s4 = 0, sK = 0;
            foreach (var ten in thuTu)
            {
                if (!dict.TryGetValue(ten, out var t) || t[0] <= 0) continue;
                kq.Add(new object[] { ten, t[0], t[1], t[2], t[3], t[4], t[5],
                    Pt(t[1], t[1] + t[2]), Pt(t[1] + t[2], t[0]), Pt(t[3], t[0]), Pt(t[4], t[0]), Pt(t[5], t[0]) });
                sQS += t[0]; s1 += t[1]; s2 += t[2]; s3 += t[3]; s4 += t[4]; sK += t[5];
            }
            if (kq.Count > 0)
                kq.Add(new object[] { "Tổng cộng", sQS, s1, s2, s3, s4, sK, Pt(s1, s1 + s2), Pt(s1 + s2, sQS), Pt(s3, sQS), Pt(s4, sQS), Pt(sK, sQS) });
            return kq;
        }

        /// <summary>
        /// Báo cáo (Ba nhất, Trình ký, Tổng hợp) đọc Module_TyLeBang2.Hien: sửa phân loại ở trang khác mà chưa về Trang chủ
        /// thì số liệu vẫn phải mới, tỷ lệ % giữ như Trang chủ đã tính; dữ liệu không đổi thì trả đúng đối tượng đã công bố.
        /// </summary>
        [Fact]
        public void Bang2DaCongBo_TuDemLaiKhiDanhSachDoi_GiuTyLe()
        {
            Assert.Equal(CheDoDoiTuong.CBCS, Module_CheDoDoiTuong.Hien);
            for (int i = 0; i < 6; i++) Them(M("Đội A"), M("Loại 2"));
            Them(M("Đội A"), M("Loại 1"));
            Them(M("Đội A"), M("Loại 3"));
            Them(M("Đội A"), M("Loại 4"));
            var anh = Module_ThongKeQuanSo.Lay(_db, CheDoDoiTuong.CBCS);
            var daTinh = Module_TyLeBang2.Tinh(anh.Tong.TongQS, anh.Tong.Loai1, anh.Tong.Loai2, anh.Tong.Loai3, anh.Tong.Loai4,
                                               anh.Tong.KhongPL, 50, 80) with { TyLeLoai3 = 20 };
            Module_TyLeBang2.CongBo(daTinh, _db);
            Assert.Same(daTinh, Module_TyLeBang2.Hien);

            // "Xét thi đua tháng" gán Loại 4 -> Loại 2, thêm 1 người Loại 1 (không về Trang chủ)
            Chay("UPDATE DanhSach_CBCS SET PhanLoai = @p0 WHERE ID = 9", M("Loại 2"));
            Them(M("Đội B"), M("Loại 1"));
            var moi = Module_TyLeBang2.Hien!;
            var mongDoi = Module_TyLeBang2.Tinh(10, 2, 7, 1, 0, 0, 50, 80);
            Assert.Equal((10, 2, 7, 1, 0, 0), (moi.TongQS, moi.Loai1, moi.Loai2, moi.Loai3, moi.Loai4, moi.KhongPL));
            Assert.Equal((mongDoi.DuDieuKien, mongDoi.CanDatLoai1, mongDoi.CanDatLoai2Tong, mongDoi.CanDatLoai3),
                         (moi.DuDieuKien, moi.CanDatLoai1, moi.CanDatLoai2Tong, moi.CanDatLoai3));
            Assert.Equal((50.0, 80.0, 20.0), (moi.TyLeLoai1, moi.TyLeLoai2, moi.TyLeLoai3));
            // Bản để vẽ biểu đồ Trang chủ không đọc CSDL
            Assert.Same(daTinh, Module_TyLeBang2.DaTinhGanNhat);
            Module_TyLeBang2.CongBo(Module_TyLeBang2.Tinh(0, 0, 0, 0, 0, 0, 0, 0), null);   // trả trạng thái chung cho test khác
        }

        [Theory]
        [InlineData("Loại 1", 1)]
        [InlineData(" LOẠI 4 ", 4)]
        [InlineData("Loai 3", 3)]
        [InlineData("Loại 5", 5)]
        [InlineData("Không PL", 5)]
        [InlineData("", 5)]
        [InlineData(null, 5)]
        public void NhomPhanLoai(string? pl, int nhom) => Assert.Equal(nhom, Module_ThongKeQuanSo.NhomPhanLoai(pl));
    }
}
