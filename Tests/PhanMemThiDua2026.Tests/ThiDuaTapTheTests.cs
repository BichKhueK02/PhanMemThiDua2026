using System.Reflection;
using Microsoft.Data.Sqlite;
using PhanMemThiDua2026;
using Xunit;
using T = PhanMemThiDua2026.Module_ThiDuaTapThe;

namespace PhanMemThiDua2026.Tests
{
    /// <summary>Thi đua tập thể: đơn vị cấp trên (ID = 1) + mỗi đơn vị trực thuộc 1 dòng (cột DonVi).</summary>
    public class ThiDuaTapTheTests
    {
        private static SqliteConnection MoRam(string sql = "")
        {
            var cn = new SqliteConnection("Data Source=:memory:");
            cn.Open();
            if (sql.Length > 0) Chay(cn, sql);
            return cn;
        }
        private static object? Chay(SqliteConnection cn, string sql)
        {
            using var cmd = cn.CreateCommand();
            cmd.CommandText = sql;
            return cmd.ExecuteScalar();
        }
        private static long Dem(SqliteConnection cn) => (long)Chay(cn, $"SELECT COUNT(*) FROM {T.Bang}")!;
        private static string O(T.DongTapThe d, string cot) => d.GiaTri[T.CacKy.ToList().FindIndex(k => k.Cot == cot)];

        [Fact]
        public void CsdlCu_ThemCotDonVi_GiuDuLieu()
        {
            using var cn = MoRam($"CREATE TABLE {T.Bang} (ID INTEGER NOT NULL, " +
                string.Join(", ", T.CacKy.Select(k => k.Cot + " TEXT")) + ", PRIMARY KEY(ID AUTOINCREMENT));" +
                $"INSERT INTO {T.Bang} (ID, Thang_1) VALUES (1, '{Module_BaoMatAES.MaHoa("Loại 1")}');");
            T.DamBaoBang(cn);
            T.DamBaoBang(cn);   // chạy lại không lỗi
            var ds = T.Doc(cn);
            Assert.Single(ds);
            Assert.Equal("Loại 1", O(ds[0], "Thang_1"));
        }

        [Fact]
        public void Ghi_TachBietTungDonVi_VaMaHoa()
        {
            using var cn = MoRam();
            T.DamBaoBang(cn);
            T.Ghi(cn, "", "Thang_1", "Loại 1");
            T.Ghi(cn, "Tổ Tham mưu", "Thang_1", "Loại 2");
            T.Ghi(cn, "Đại đội 2", "Thang_1", "Loại 3");
            T.Ghi(cn, "Tổ Tham mưu", "Thang_2", "Loại 4");
            Assert.Equal(3, Dem(cn));
            var ds = T.Doc(cn);
            Assert.Equal("Loại 1", O(ds[0], "Thang_1"));
            var ttm = ds.Single(d => d.DonVi == "Tổ Tham mưu");
            Assert.Equal("Loại 2", O(ttm, "Thang_1"));
            Assert.Equal("Loại 4", O(ttm, "Thang_2"));
            Assert.Equal(0L, Chay(cn, $"SELECT COUNT(*) FROM {T.Bang} WHERE DonVi IN ('Tổ Tham mưu', 'Đại đội 2') OR Thang_1 IN ('Loại 1', 'Loại 2', 'Loại 3')"));   // so khớp nguyên văn: LIKE trên bản mã ngẫu nhiên thỉnh thoảng trùng chuỗi con
        }

        [Fact]
        public void Ghi_XoaHetKetQua_BoDongDonVi_NhungGiuDonViChinh()
        {
            using var cn = MoRam();
            T.DamBaoBang(cn);
            T.Ghi(cn, "Đại đội 1", "Thang_1", "Loại 1");
            T.Ghi(cn, "Đại đội 1", "Thang_2", "Loại 1");
            T.Ghi(cn, "Đại đội 1", "Thang_1", "");
            Assert.Equal(2, Dem(cn));
            T.Ghi(cn, "Đại đội 1", "Thang_2", "");
            Assert.Equal(1, Dem(cn));
            T.Ghi(cn, "Chưa có", "Thang_2", "");
            T.Ghi(cn, "", "Thang_2", "");
            Assert.Equal(1, Dem(cn));
            Assert.Throws<ArgumentException>(() => T.Ghi(cn, "", "ID", "x"));
        }

        [Fact]
        public void GhepDanhSach_ThuTuKhaiBao_BoBCH_GiuDonViLa()
        {
            var trong = Enumerable.Repeat("", T.CacKy.Count).ToArray();
            var daLuu = new List<T.DongTapThe> { new("", trong), new("Đơn vị cũ", trong), new("Đại đội 2", trong) };
            var kq = T.GhepDanhSach(daLuu, new[] { "BCH", "Tổ Tham mưu", "Đại đội 2", "Tổ Tham mưu", "TIỂU ĐOÀN 2" }, "TIỂU ĐOÀN 2");
            Assert.Equal(new[] { "", "Tổ Tham mưu", "Đại đội 2", "Đơn vị cũ" }, kq.Select(d => d.DonVi));
        }

        [Theory]
        [InlineData("Loại 1", "01", false, "Thang_1")]
        [InlineData("Loại 4", "11", false, "Thang_11")]
        [InlineData("Không PL", "3", false, "Thang_3")]
        [InlineData("Loại 2", "12", false, "Thang_12_Nam_Cu")]
        [InlineData("ĐVQT", "12", false, "TongKet_Nam")]
        [InlineData("HTNV", "", true, "TongKet_Nam")]
        [InlineData("Không PL", "12", true, "TongKet_Nam")]
        [InlineData("Loại 1", "", false, null)]
        [InlineData("Loại 1", "13", false, null)]
        [InlineData("Linh tinh", "3", false, null)]
        public void XacDinhCotKy(string phanLoai, string thang, bool xetTheoNam, string? cot)
            => Assert.Equal(cot, T.XacDinhCotKy(phanLoai, thang, xetTheoNam));

        [Fact]
        public void TimDonVi_SoNguyenVan()
        {
            var khaiBao = new[] { "BCH", "C1,D2", "Tổ Tham mưu" };
            Assert.Equal("", T.TimDonVi("TIỂU ĐOÀN 2", "TIỂU ĐOÀN 2", khaiBao));
            Assert.Equal("C1,D2", T.TimDonVi(" C1,D2 ", "TIỂU ĐOÀN 2", khaiBao));
            Assert.Null(T.TimDonVi("TỔ THAM MƯU", "TIỂU ĐOÀN 2", khaiBao));
            Assert.Null(T.TimDonVi("BCH", "TIỂU ĐOÀN 2", khaiBao));
            Assert.Null(T.TimDonVi("", "", khaiBao));
        }

        [Fact]
        public void TimDonVi_TenKhaiBaoCoDuoiDonViCapTren()
        {
            var khaiBao = new[] { "Đại đội 1, TIỂU ĐOÀN 2", "Đại đội 3, TIỂU ĐOÀN 2" };
            Assert.Equal("Đại đội 1, TIỂU ĐOÀN 2", T.TimDonVi("Đại đội 1", "TIỂU ĐOÀN 2", khaiBao));
            Assert.Null(T.TimDonVi("Đại đội 2", "TIỂU ĐOÀN 2", khaiBao));
        }

        private static readonly (string, string)[] DanhMuc =
        {
            ("TIỂU ĐOÀN 2", "D2"), ("TIỂU ĐOÀN 3", "D3"), ("ĐẠI ĐỘI 1", "C1"), ("ĐẠI ĐỘI 4", "C4"), ("ĐẠI ĐỘI 5", "C4"),
            ("TỔ THAM MƯU", "TTM")
        };

        [Theory]
        [InlineData("C1,D2", "ĐẠI ĐỘI 1")]
        [InlineData("C1, D2", "ĐẠI ĐỘI 1")]
        [InlineData("TTM", "TỔ THAM MƯU")]
        [InlineData("C1,D3", "ĐẠI ĐỘI 1, TIỂU ĐOÀN 3")]
        [InlineData("ĐẠI ĐỘI 1", "ĐẠI ĐỘI 1")]
        [InlineData("C4,D2", "C4,D2")]      // ký hiệu dùng cho 2 tên => không đoán
        [InlineData("C9,D2", "C9,D2")]
        [InlineData("c1,D2", "c1,D2")]
        public void TenDayDu(string donVi, string ten)
            => Assert.Equal(ten, new T.BangTenDonVi(DanhMuc, "TIỂU ĐOÀN 2", "D2").TenDayDu(donVi));

        [Fact]
        public void TimDonVi_TheoTenTrongDanhMuc()
        {
            var bang = new T.BangTenDonVi(DanhMuc, "TIỂU ĐOÀN 2", "D2");
            var khaiBao = new[] { "BCH", "TTM,D2", "C1,D2", "C4,D2" };
            Assert.Equal("C1,D2", T.TimDonVi("ĐẠI ĐỘI 1", "TIỂU ĐOÀN 2", khaiBao, bang));
            Assert.Equal("TTM,D2", T.TimDonVi("TỔ THAM MƯU", "TIỂU ĐOÀN 2", khaiBao, bang));
            Assert.Equal("", T.TimDonVi("TIỂU ĐOÀN 2", "TIỂU ĐOÀN 2", khaiBao, bang));
            Assert.Null(T.TimDonVi("ĐẠI ĐỘI 5", "TIỂU ĐOÀN 2", khaiBao, bang));
            // 2 đơn vị khai báo cùng ra 1 tên => không tự chọn
            Assert.Null(T.TimDonVi("ĐẠI ĐỘI 1", "TIỂU ĐOÀN 2", new[] { "C1", "C1,D2" }, bang));
        }

        [Fact]
        public void DocBangTenDonVi_GiaiMa_VaThieuBang()
        {
            using var cn = MoRam();
            Assert.Equal("C1,D2", T.DocBangTenDonVi(cn, "TIỂU ĐOÀN 2").TenDayDu("C1,D2"));
            Chay(cn, "CREATE TABLE DanhSachDonVi_CapTrucThuoc (ID INTEGER PRIMARY KEY, STT INTEGER, TenDonVi TEXT, KyHieu TEXT);" +
                $"INSERT INTO DanhSachDonVi_CapTrucThuoc VALUES (1, 1, '{Module_BaoMatAES.MaHoa("TIỂU ĐOÀN 2")}', '{Module_BaoMatAES.MaHoa("D2")}')," +
                $"(2, 2, '{Module_BaoMatAES.MaHoa("ĐẠI ĐỘI 1")}', '{Module_BaoMatAES.MaHoa("C1")}');");
            Assert.Equal("ĐẠI ĐỘI 1", T.DocBangTenDonVi(cn, "TIỂU ĐOÀN 2").TenDayDu("C1,D2"));
        }

        [Fact]
        public void CoTen_ChiNhanTenCoTrongDanhMuc()
        {
            var bang = new T.BangTenDonVi(new[] { ("TIỂU ĐOÀN 2", "D2"), ("ĐẠI ĐỘI 1", "C1") }, "TIỂU ĐOÀN 2", "D2");
            Assert.True(bang.CoTen("ĐẠI ĐỘI 1"));
            Assert.False(bang.CoTen("ĐẠI ĐỘI 9"));
            Assert.False(bang.CoTen("C1"));
        }

        [Fact]
        public void GhepDanhSach_ThiDuaTapTheKhongHienDonViKhongKhaiBao()
        {
            var daLuu = new[] { new T.DongTapThe("", new string[T.CacKy.Count]), new T.DongTapThe("ĐẠI ĐỘI 1", new string[T.CacKy.Count]) };
            var kq = T.GhepDanhSach(daLuu, new[] { "C1,D2" }, "TIỂU ĐOÀN 2", kemDonViKhongKhaiBao: false);
            Assert.Equal(new[] { "", "C1,D2" }, kq.Select(d => d.DonVi));
        }

        [Fact]
        public void DocTuExcel_DocDungTepPhanLoaiXuat()
        {
            string tep = Path.Combine(Path.GetTempPath(), $"pmtd_baocao_{Guid.NewGuid():N}.xlsx");
            try
            {
                // Đúng như Form_201_PhanLoai_DanhSach xuất: bản mã CSDL được bọc thêm lớp gia cố
                var module = typeof(T).Assembly.GetType("PhanMemThiDua2026.Module_XuatNhapDuLieuThiDua")!;
                var them = module.GetMethod("ThemSheetBaoCaoTongHop", BindingFlags.NonPublic | BindingFlags.Static)!;
                using (var wb = new ClosedXML.Excel.XLWorkbook())
                {
                    wb.Worksheets.Add("DuLieu");
                    (string, string, string, string)? tt = (Module_BaoMatAES.MaHoa("tóm tắt"), "ĐẠI ĐỘI 1", "Loại 2", "11");
                    them.Invoke(null, new object?[] { wb, tt });
                    var ws = wb.Worksheet("BAO_CAO_TONG_HOP");
                    Assert.Equal("Tháng đề nghị", ws.Cell("A4").GetString());
                    Assert.StartsWith("v3|", ws.Cell("B1").GetString());   // B1 vẫn mã hóa
                    Assert.Equal(new[] { "ĐẠI ĐỘI 1", "Loại 2", "11" }, new[] { "B2", "B3", "B4" }.Select(o => ws.Cell(o).GetString()));   // B2..B4 chữ rõ
                    wb.SaveAs(tep);
                }
                Assert.Equal(new T.KetQuaDonVi("ĐẠI ĐỘI 1", "Loại 2", "11"), T.DocTuExcel(tep));
            }
            finally { if (File.Exists(tep)) File.Delete(tep); }
        }

        private static List<string> NapExcel(string duongDan, string[] cot, params string?[][] dong)
        {
            var module = typeof(T).Assembly.GetType("PhanMemThiDua2026.Module_XuatNhapDuLieuThiDua")!;
            var kieu = module.GetNestedType("DuLieuTapThe", BindingFlags.NonPublic)!;
            object du = Activator.CreateInstance(kieu)!;
            var tenCot = (List<string>)kieu.GetProperty("TenCot")!.GetValue(du)!;
            var chiSo = (List<int>)kieu.GetProperty("ChiSoCot")!.GetValue(du)!;
            for (int i = 0; i < cot.Length; i++) { tenCot.Add(cot[i]); chiSo.Add(i); }
            ((List<string?[]>)kieu.GetProperty("Dong")!.GetValue(du)!).AddRange(dong);
            Func<string, string?> khop = ten => ten.StartsWith("Lạ") ? null : ten;   // đơn vị "Lạ…" = không khớp khai báo
            return (List<string>)module.GetMethod("GhiTapTheVoi", BindingFlags.NonPublic | BindingFlags.Static)!.Invoke(null, new object[] { duongDan, du, khop })!;
        }

        [Fact]
        public void NapExcel_TepMoiThayToanBo_TepCuChiThayDonViChinh()
        {
            string tep = Path.Combine(Path.GetTempPath(), $"pmtd_taptthe_{Guid.NewGuid():N}.db");
            try
            {
                using var cn = new SqliteConnection($"Data Source={tep};Pooling=False");
                cn.Open();
                T.DamBaoBang(cn);
                T.Ghi(cn, "Sẽ bị thay", "Thang_1", "Loại 4");
                // Tệp mới (có DonVi): đơn vị trực thuộc đứng trước đơn vị chính vẫn không chiếm ID = 1
                NapExcel(tep, new[] { "ID", "Thang_1", "DonVi" },
                    new[] { "7", "Loại 2", "Đại đội 1" },
                    new[] { "1", "Loại 1", null },
                    new[] { null, "Loại 3", "Đại đội 1" });
                var ds = T.Doc(cn);
                Assert.Equal(new[] { "", "Đại đội 1" }, ds.Select(d => d.DonVi));
                Assert.Equal("Loại 1", O(ds[0], "Thang_1"));
                Assert.Equal("Loại 2", O(ds[1], "Thang_1"));
                // Tệp cũ (không DonVi, ô ID trống như bản trước xuất ra): chỉ thay dòng đơn vị chính
                NapExcel(tep, new[] { "ID", "Thang_1" }, new[] { null, "Loại 3" });
                ds = T.Doc(cn);
                Assert.Equal(2, ds.Count);
                Assert.Equal("Loại 3", O(ds[0], "Thang_1"));
                Assert.Equal(2, Dem(cn));
                // Tệp chỉ có đơn vị trực thuộc: dòng ID = 1 được tạo lại, trống
                NapExcel(tep, new[] { "Thang_1", "DonVi" }, new[] { "Loại 2", "Đại đội 2" });
                ds = T.Doc(cn);
                Assert.Equal(new[] { "", "Đại đội 2" }, ds.Select(d => d.DonVi));
                Assert.Equal("", O(ds[0], "Thang_1"));
                Assert.Equal(1L, Chay(cn, $"SELECT COUNT(*) FROM {T.Bang} WHERE ID = 1 AND DonVi IS NULL"));
                // Đơn vị không khớp khai báo: không được tạo dòng mới, được báo lại
                var boQua = NapExcel(tep, new[] { "Thang_1", "DonVi" }, new[] { "Loại 1", "Đại đội 2" }, new[] { "Loại 2", "Lạ 9" });
                ds = T.Doc(cn);
                Assert.Equal(new[] { "", "Đại đội 2" }, ds.Select(d => d.DonVi));
                Assert.Equal(new[] { "Lạ 9" }, boQua);
            }
            finally
            {
                SqliteConnection.ClearAllPools();
                if (File.Exists(tep)) File.Delete(tep);
            }
        }
    }
}
