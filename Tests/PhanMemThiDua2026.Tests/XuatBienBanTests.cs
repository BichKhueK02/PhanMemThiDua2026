using Xunit;
using B = PhanMemThiDua2026.Module_XuatBienBan;

namespace PhanMemThiDua2026.Tests
{
    public class XuatBienBanTests
    {
        [Theory]
        [InlineData(0, "Không đồng")]
        [InlineData(5, "Năm đồng")]
        [InlineData(15, "Mười lăm đồng")]
        [InlineData(21, "Hai mươi mốt đồng")]
        [InlineData(105, "Một trăm linh năm đồng")]
        [InlineData(1005, "Một nghìn không trăm linh năm đồng")]
        [InlineData(700000, "Bảy trăm nghìn đồng chẵn")]
        [InlineData(1400000, "Một triệu bốn trăm nghìn đồng chẵn")]
        [InlineData(1000000000, "Một tỷ đồng chẵn")]
        [InlineData(2005000015, "Hai tỷ không trăm linh năm triệu không trăm mười lăm đồng")]
        public void DocTienBangChu(long tien, string mongDoi) => Assert.Equal(mongDoi, B.TienBangChu(tien));

        [Theory]
        [InlineData("1.400.000", 1400000)]
        [InlineData("700,000 đ", 700000)]
        [InlineData("", 0)]
        [InlineData("không kèm", 0)]
        public void DocSoTien(string vao, long ra) => Assert.Equal(ra, B.DocTien(vao));

        [Theory]
        [InlineData("tham gia diễn tập.", "đã có thành tích xuất sắc trong tham gia diễn tập")]
        [InlineData("Công tác dân vận", "đã có thành tích xuất sắc trong công tác dân vận")]
        [InlineData("Đã đạt thành tích trong huấn luyện", "đã đạt thành tích trong huấn luyện")]
        [InlineData("Có thành tích tiêu biểu", "đã có thành tích tiêu biểu")]
        [InlineData("trong công tác  tuần tra", "đã có thành tích xuất sắc trong công tác tuần tra")]
        [InlineData("CAND học tập", "đã có thành tích xuất sắc trong CAND học tập")]
        public void NoiTiepNoiDung_KhongLapChu(string vao, string ra) => Assert.Equal(ra, B.NoiTiepNoiDung(vao));

        [Fact]
        public void TieuDe_CungNoiDung_GhiNoiDung_CoTienThuong() => Assert.Equal(
            "Về việc cấp phát giấy khen và tiền thưởng cho CBCS đã có thành tích xuất sắc trong diễn tập",
            B.TaoTieuDe(new[] { "Giấy khen", "giấy khen" }, new[] { "diễn tập", "Diễn  tập." }, 700000, "CBCS"));

        [Fact]
        public void TieuDe_KhongTienThuong_BoCumTienThuong() => Assert.Equal(
            "Về việc cấp phát bằng khen cho CBCS đã có thành tích xuất sắc trong diễn tập",
            B.TaoTieuDe(new[] { "Bằng khen" }, new[] { "diễn tập" }, 0, "CBCS"));

        [Fact]
        public void TieuDe_KhacNoiDung_ChiGhiHinhThuc() => Assert.Equal(
            "Về việc cấp phát giấy khen, bằng khen cho CBCS",
            B.TaoTieuDe(new[] { "Giấy khen", "Bằng khen" }, new[] { "diễn tập", "dân vận" }, 700000, "CBCS"));

        [Fact]
        public void TenTep() => Assert.Equal("3. DANH SÁCH CẤP PHÁT KHEN THƯỞNG TẬP THỂ - 080509_29112026.xlsx",
            B.TenTepXuat("TẬP THỂ", 3, new DateTime(2026, 11, 29, 8, 5, 9)));
    }
}
