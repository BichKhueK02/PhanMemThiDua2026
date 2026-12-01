using ClosedXML.Excel;
using Xunit;
using P = PhanMemThiDua2026.Module_XuatPhieu;

namespace PhanMemThiDua2026.Tests
{
    public class XuatPhieuTests
    {
        private static readonly (string Ten, string DonVi, string Loai, int Stt)[] DanhSach =
        {
            ("ch2", "BCH", "Loại 2", 2), ("ch1", "BCH", "Loại 1", 1), ("ch3", "BCH", "Loại 3", 3),
            ("a", "C1", "Loại 3", 6), ("b", "C1", "Loại 1", 5), ("c", "C1", "Loại 2", 4),
            ("d", "C1", "Loại 4", 7), ("e", "C1", "", 8), ("ngoai", "C9", "Loại 1", 9),
        };

        private static string[] Ten(P.PhanChia kq, string sheet) =>
            kq.TheoSheet.TryGetValue(sheet, out var ds) ? ds.Select(i => DanhSach[i].Ten).ToArray() : Array.Empty<string>();

        private static P.PhanChia Chia(bool nam) => P.ChiaPhieu(
            DanhSach.Select((x, i) => new P.MucPhanLoai(i, x.Stt, x.DonVi, x.Loai)), dv => dv == "BCH", new[] { "C1" }, nam);

        [Fact]
        public void XetThang_ChiPhieuChiHuy_XepTheoSTT()
        {
            var kq = Chia(false);
            Assert.Equal(new[] { P.SheetThangBCH }, kq.TheoSheet.Keys);
            Assert.Equal(new[] { "ch1", "ch2", "ch3" }, Ten(kq, P.SheetThangBCH));
        }

        [Fact]
        public void XetNam_ChiaTheoPhanLoai_ChiHuyKhongCoPhieuHoanThanh()
        {
            var kq = Chia(true);
            Assert.Equal(new[] { "ch1" }, Ten(kq, P.SheetNamTDBCH));
            Assert.Equal(new[] { "ch2" }, Ten(kq, P.SheetNamTTBCH));
            Assert.Equal(new[] { "b" }, Ten(kq, P.SheetNamTDCBCS));
            Assert.Equal(new[] { "c" }, Ten(kq, P.SheetNamTTCBCS));
            Assert.Equal(new[] { "a" }, Ten(kq, P.SheetNamHTCBCS));
            Assert.Equal(5, kq.TheoSheet.Count);
            Assert.Equal(1, kq.SoNgoaiDanhSachDonVi);
        }

        [Theory]
        [InlineData(false, "4", 1, "1. PHIẾU BIỂU QUYẾT THÁNG 04 NĂM 2026 - 080509_29112026.xlsx")]
        [InlineData(false, "11", 3, "3. PHIẾU BIỂU QUYẾT THÁNG 11 NĂM 2026 - 080509_29112026.xlsx")]
        [InlineData(true, "11", 12, "12. PHIẾU BẦU NĂM 2026 - 080509_29112026.xlsx")]
        public void TenTep(bool nam, string thang, int stt, string mongDoi) =>
            Assert.Equal(mongDoi, P.TenTepXuat(nam, thang, "2026", stt, new DateTime(2026, 11, 29, 8, 5, 9)));

        [Fact]
        public void DemTepExcel_BoTepKhoaVaTepKhac()
        {
            string thuMuc = Directory.CreateTempSubdirectory("pmtd_phieu_").FullName;
            try
            {
                foreach (var ten in new[] { "a.xlsx", "b.XLSX", "c.xls", "~$a.xlsx", ".phieu.tmp.xlsx", "d.docx" })
                    File.WriteAllText(Path.Combine(thuMuc, ten), "");
                Assert.Equal(3, P.DemTepExcel(thuMuc));
            }
            finally { Directory.Delete(thuMuc, true); }
        }

        [Theory]
        [InlineData("TIỂU ĐOÀN 2", "Tiểu đoàn 2")]
        [InlineData("ĐẠI ĐỘI CSCĐ", "Đại đội CSCĐ")]
        [InlineData("Tiểu đoàn 2", "Tiểu đoàn 2")]
        [InlineData("", "")]
        public void TenDonViTrongTieuDe(string vao, string ra) => Assert.Equal(ra, P.VietThuongTenDonVi(vao));

        // "TIỂU ĐOÀN 2" (11 ký tự): gạch 7 ký tự giữa, đúng như ô A2 của tờ trình
        [Theory]
        [InlineData(2, 0, 2)]
        [InlineData(3, 1, 1)]
        [InlineData(11, 2, 7)]
        public void GachChanTenDonVi(int n, int batDau, int doDai) =>
            Assert.Equal((batDau, doDai), Module_XuatPhanLoai.ViTriGachChan(n));

        [Theory]
        [InlineData("05/03/1980", "1980")]
        [InlineData("1980", "1980")]
        public void NamSinh(string vao, string ra) => Assert.Equal(ra, P.LayNamSinh(vao));

        // Phiếu tháng mẫu cao 84,3 + 18 điểm mỗi người
        [Theory]
        [InlineData(1, 4)]
        [InlineData(5, 4)]
        [InlineData(6, 3)]
        [InlineData(8, 3)]
        [InlineData(9, 2)]
        [InlineData(16, 2)]
        [InlineData(17, 1)]
        public void SoPhieuTrenTrang(int soNguoi, int soBan) => Assert.Equal(soBan, P.ChonSoPhieuTrenTrang(84.3 + 18 * soNguoi));

        // Mẫu rút gọn: đầu phiếu, tiêu đề bảng ở dòng 3, 2 dòng ví dụ, dòng ghi chú gộp ô
        private static XLWorkbook TaoMau(out IXLWorksheet ws)
        {
            var wb = new XLWorkbook();
            ws = wb.AddWorksheet("PHIEU");
            ws.Cell("A1").Value = "PHIẾU BIỂU QUYẾT";
            string[] tieuDe = { "STT", "Họ và tên", "Năm sinh", "Chức vụ", "Đồng ý" };
            for (int c = 0; c < tieuDe.Length; c++) ws.Cell(3, c + 1).Value = tieuDe[c];
            foreach (int r in new[] { 4, 5 }) { ws.Cell(r, 1).Value = "…"; ws.Cell(r, 2).Value = "ví dụ"; }
            ws.Cell("A6").Value = "Ghi chú: đánh dấu X.";
            ws.Range("A6:E6").Merge();
            return wb;
        }

        private static P.DongPhieu[] Dong(int n) =>
            Enumerable.Range(1, n).Select(i => new P.DongPhieu($"Người <{i}> & bạn", "1990", "CS", null)).ToArray();

        [Fact]
        public void GhiNhanh_DoDuDong_DoiGhiChuXuongDuoi()
        {
            string thuMuc = Directory.CreateTempSubdirectory("pmtd_phieu_").FullName;
            try
            {
                string mau = Path.Combine(thuMuc, "mau.xlsx"), ra = Path.Combine(thuMuc, "ra.xlsx");
                using (var wb = TaoMau(out var ws))
                {
                    wb.SaveAs(mau);
                    var bang = P.ChuanBiBang(ws, Dong(500));
                    using var khung = new MemoryStream();
                    wb.SaveAs(khung);
                    P.HoanThienTep(khung, ra, mau, new[] { "PHIEU" }, new Dictionary<string, P.BangPhieu> { ["PHIEU"] = bang });
                }
                using var kq = new XLWorkbook(ra);
                var s = kq.Worksheet("PHIEU");
                Assert.Equal(1, s.Cell(4, 1).GetValue<int>());
                Assert.Equal("Người <1> & bạn", s.Cell(4, 2).GetString());
                Assert.Equal(1990, s.Cell(4, 3).GetValue<int>());
                Assert.True(s.Cell(4, 5).IsEmpty());
                Assert.Equal(500, s.Cell(503, 1).GetValue<int>());
                Assert.StartsWith("Ghi chú", s.Cell(504, 1).GetString());
                Assert.Equal("A504:E504", Assert.Single(s.MergedRanges).RangeAddress.ToString());
            }
            finally { Directory.Delete(thuMuc, true); }
        }

        [Fact]
        public void PhieuThang_NhanBanBangNhau()
        {
            using var wb = TaoMau(out var ws);
            P.GhiPhieuThang(ws, Dong(3));
            // Phiếu gốc 7 dòng (1..3 đầu bảng, 3 người, ghi chú ở dòng 7) + 2 dòng ngăn cách mỗi bản
            var dongGhiChu = ws.Column(1).CellsUsed().Where(c => c.GetString().StartsWith("Ghi chú")).Select(c => c.Address.RowNumber).ToArray();
            Assert.Equal(new[] { 7, 16, 25, 34 }, dongGhiChu);
            Assert.Equal("Người <3> & bạn", ws.Cell(33, 2).GetString());
            Assert.Equal(XLBorderStyleValues.Dashed, ws.Cell(8, 1).Style.Border.BottomBorder);
            // Khoảng cách giữa 2 bản liên tiếp bằng đúng 1/4 trang A4 (sai số làm tròn dưới 1 điểm)
            double Cao(int tu, int den) => Enumerable.Range(tu, den - tu).Sum(r => ws.Row(r).Height);
            foreach (int dau in new[] { 1, 10, 19 }) Assert.InRange(Cao(dau, dau + 9), 841.89 / 4 - 1, 841.89 / 4 + 1);
            // Cả vùng in cao đúng bằng trang A4 trừ lề (bản cuối được chừa trắng đến hết trang), ép vừa 1 trang
            Assert.InRange(Cao(1, 36), 841.89 - 32 - 1, 841.89 - 32);
            Assert.Equal(35, Assert.Single(ws.PageSetup.PrintAreas).RangeAddress.LastAddress.RowNumber);
            Assert.Equal((1, 1), (ws.PageSetup.PagesWide, ws.PageSetup.PagesTall));
        }
    }
}
