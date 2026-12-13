using ClosedXML.Excel;
using Microsoft.Data.Sqlite;
using Xunit;
using B = PhanMemThiDua2026.Module_XuatBienBan;

namespace PhanMemThiDua2026.Tests
{
    /// <summary>Danh sách cấp phát Giấy khen CSTĐ cơ sở (sheet DS_CAPPHAT_GKTDCS, Form2_2_PhanLoai_DanhSach xét năm).</summary>
    public class XuatCapPhatCSTDTests : IDisposable
    {
        private readonly string _thuMuc = Path.Combine(Path.GetTempPath(), "pmtd_capphat_" + Guid.NewGuid().ToString("N"));

        public XuatCapPhatCSTDTests() => Directory.CreateDirectory(_thuMuc);

        public void Dispose()
        {
            SqliteConnection.ClearAllPools();
            try { Directory.Delete(_thuMuc, true); } catch (IOException) { } catch (UnauthorizedAccessException) { }
        }

        [Theory]
        [InlineData("01/10/1998", "10/1998")]
        [InlineData("5/3/2020", "03/2020")]
        [InlineData("10/1998", "10/1998")]
        [InlineData("", "")]
        [InlineData(" 2005 ", "2005")]
        public void ThangNamVaoCAND(string vao, string ra) => Assert.Equal(ra, B.ThangNamVaoCAND(vao));

        [Fact]
        public void CanBoCapPhat_MotNguoi_LayTheoGiayKhen() =>
            Assert.Equal("Thiếu úy A", B.ChonCanBoCapPhat(1, new[] { "Thiếu úy A", "thiếu úy  A." }, "Trung úy B"));

        [Fact]
        public void CanBoCapPhat_NhieuNguoi_LayCaiDat() =>
            Assert.Equal("Trung úy B", B.ChonCanBoCapPhat(3, new[] { "Thiếu úy A", "Thiếu úy A" }, "Trung úy B"));

        [Theory]
        [InlineData("", "")]          // giấy khen chưa ghi cán bộ cấp phát
        [InlineData("Thiếu úy A", "Đại úy C")]   // 1 người nhưng các giấy khen ghi khác nhau
        public void CanBoCapPhat_MotNguoi_KhongRo_LayCaiDat(string a, string b) =>
            Assert.Equal("Trung úy B", B.ChonCanBoCapPhat(1, new[] { a, b }, " Trung úy B "));

        [Fact]
        public void DocCapPhat_ChiLayLoai1_TheoSTT_VaCanBoLapDanhSach()
        {
            string db = Path.Combine(_thuMuc, "csdl2.db");
            using (var cn = new SqliteConnection($"Data Source={db};Pooling=False"))
            {
                cn.Open();
                using var cmd = cn.CreateCommand();
                cmd.CommandText = $@"CREATE TABLE [{Module_CheDoDoiTuong.DanhSach(CheDoDoiTuong.CBCS)}] (ID INTEGER PRIMARY KEY, STT TEXT, HoVaTen TEXT, SoHieu TEXT,
                        NamSinh TEXT, QueQuan TEXT, NgayVaoCAND TEXT, CapBac TEXT, ChucVu TEXT, DonVi TEXT, PhanLoai TEXT);
                    INSERT INTO [{Module_CheDoDoiTuong.DanhSach(CheDoDoiTuong.CBCS)}] (STT, HoVaTen, SoHieu, NamSinh, QueQuan, NgayVaoCAND, CapBac, ChucVu, DonVi, PhanLoai) VALUES
                        ('3', 'Người C', '333', '01/02/2001', 'Q3', '01/10/2020', 'H1', 'CS', 'C1', 'Loại 1'),
                        ('1', 'Người A', '111', '1979', 'Q1', '10/1998', 'T2', 'D Phó', 'BCH', 'Loại 1'),
                        ('2', 'Người B', '222', '1990', 'Q2', '', 'U1', 'Cán bộ', 'C2', 'Loại 2'),
                        ('4', 'Người D', '444', '1995', 'Q4', '', 'U1', 'Cán bộ', 'C2', '');
                    {B.TaoBangCanBoLapDanhSach};
                    INSERT INTO {B.BangCanBoLapDanhSach} (ID, HoVaTen) VALUES (1, 'Trung úy Nguyễn Văn Hậu');";
                cmd.ExecuteNonQuery();
            }
            var (dong, canBo) = B.DocCapPhatCSTD(db);
            Assert.Equal(new[] { "Người A", "Người C" }, dong.Select(d => d.HoVaTen));
            Assert.Equal("2001", dong[1].NamSinh);
            Assert.Equal("10/2020", dong[1].VaoCAND);
            Assert.Equal("Trung úy Nguyễn Văn Hậu", canBo);
        }

        [Fact]
        public void DungSheet_TuMauThat()
        {
            string? mau = TimMau();
            if (mau == null) return;   // máy không có tệp mẫu (bin\Release\...\Database\csdlex.xlsx)
            using var luong = Module_XuatPhieu.NapMau(mau, 13);
            using var wb = new XLWorkbook(luong);
            if (!wb.Worksheets.Contains(B.SheetCapPhatCSTD)) return;
            foreach (var s in wb.Worksheets.Where(s => s.Name != B.SheetCapPhatCSTD).ToList()) wb.Worksheets.Delete(s.Name);
            var ws = wb.Worksheet(B.SheetCapPhatCSTD);
            var dau = new B.ThongTinDau("CÔNG AN TỈNH X\nTRUNG ĐOÀN Y", "TIỂU ĐOÀN 9", "Hà Nội", "01", "2031", new[] { "TIỂU ĐOÀN TRƯỞNG" }, "Thiếu tá Trần Văn B");
            var dong = Enumerable.Range(1, 30).Select(i => new B.CapPhatCSTDDTO($"Người {i}", $"H{i:00000}", "2001", "Xã A, Tỉnh B", "02/2020", "H1", "CS", "C1,D2")).ToList();
            B.DungSheetCapPhatCSTD(ws, dau, dong, "Trung úy Nguyễn Văn Hậu");
            string ra = Environment.GetEnvironmentVariable("PMTD_XUAT_CAPPHAT_THU") is { Length: > 0 } p ? p : Path.Combine(_thuMuc, "ra.xlsx");
            wb.SaveAs(ra);

            using var doc = new XLWorkbook(ra);
            var w = doc.Worksheet(B.SheetCapPhatCSTD);
            Assert.Equal("CÔNG AN TỈNH X\nTRUNG ĐOÀN Y", w.Cell("A1").GetString().Replace("\r", ""));
            Assert.Equal("TIỂU ĐOÀN 9", w.Cell("A3").GetString());
            Assert.Contains("NĂM 2031", w.Cell("A7").GetString());
            Assert.Equal("Người 1", w.Cell("B11").GetString());
            Assert.Equal("Người 30", w.Cell("B40").GetString());
            Assert.Equal(B.ThangNamVaoCAND("02/2020"), w.Cell("F11").GetString());
            Assert.Equal(Module_HeThong.PL_CSTD, w.Cell("J40").GetString());
            Assert.Equal($"Tổng cộng: 30 {Module_HeThong.Tu_dong_chi}./.", w.Cell("A41").GetString());
            Assert.DoesNotContain(w.Column(1).CellsUsed(), c => c.GetString().TrimStart().StartsWith("Ghi chú", StringComparison.OrdinalIgnoreCase));
            Assert.Equal("CÁN BỘ CẤP PHÁT", w.Column(1).CellsUsed().First(c => c.Address.RowNumber > 41).GetString());
            var ten = w.Column(1).CellsUsed().Last();
            Assert.Equal("Trung úy Nguyễn Văn Hậu", ten.GetString());
            Assert.Equal("Thiếu tá Trần Văn B", w.Cell(ten.Address.RowNumber, 7).GetString());
        }

        private static string? TimMau()
        {
            for (var d = new DirectoryInfo(AppContext.BaseDirectory); d != null; d = d.Parent)
            {
                string p = Path.Combine(d.FullName, "bin", "Release", "net10.0-windows", "Database", "csdlex.xlsx");
                if (File.Exists(p)) return p;
            }
            return null;
        }
    }
}
