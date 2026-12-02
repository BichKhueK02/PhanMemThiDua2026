using PhanMemThiDua2026;
using Xunit;

namespace PhanMemThiDua2026.Tests
{
    /// <summary>Giải mã an toàn khi đồng bộ: bản mã hỏng KHÔNG được thành khóa/giá trị nghiệp vụ; dữ liệu cũ chưa mã hóa vẫn đọc được.</summary>
    public sealed class GiaiMaAnToanTests
    {
        [Fact]
        public void BanMaHopLe_GiaiRaBanRo() =>
            Assert.Equal("CA-123", Module_DongBoThiDua.GiaiMaAnToan(Module_BaoMatAES.MaHoa("CA-123")));

        [Fact]
        public void DuLieuCuChuaMaHoa_GiuNguyenVanBan() =>
            Assert.Equal("Nguyễn Văn A", Module_DongBoThiDua.GiaiMaAnToan("  Nguyễn Văn A "));

        [Fact]
        public void BanMaV5Hong_TraRong()
        {
            string hong = Module_BaoMatAES.MaHoa("CA-123");
            Assert.True(Module_BaoMatAES.LaChuoiMa(hong));
            // Cắt cụt phần thân bản mã => giải mã thất bại
            string cut = hong.Substring(0, hong.Length / 2);
            Assert.Equal(string.Empty, Module_DongBoThiDua.GiaiMaAnToan(cut));
        }

        [Fact]
        public void BanMaV2GiaMao_TraRong() =>
            Assert.Equal(string.Empty, Module_DongBoThiDua.GiaiMaAnToan("v2|khong-phai-base64!!"));

        [Fact]
        public void RongHoacTrang_TraRong()
        {
            Assert.Equal(string.Empty, Module_DongBoThiDua.GiaiMaAnToan(null));
            Assert.Equal(string.Empty, Module_DongBoThiDua.GiaiMaAnToan("   "));
        }
    }
}
