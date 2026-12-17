using System.Reflection;
using PhanMemThiDua2026;
using Xunit;

namespace PhanMemThiDua2026.Tests
{
    /// <summary>Module_XacThucAdmin với ô mật khẩu BCrypt của CSDL cũ: mật khẩu thật khớp, chép nguyên chuỗi băm thì không.</summary>
    public sealed class XacThucAdminBcryptTests
    {
        private static bool Khop(string hash, string nhap)
        {
            var m = typeof(Module_XacThucAdmin).GetMethod("BcryptKhop", BindingFlags.NonPublic | BindingFlags.Static)!;
            return (bool)m.Invoke(null, new object[] { hash, nhap })!;
        }

        [Fact]
        public void MatKhauThat_Khop_ChuoiBam_KhongKhop()
        {
            string hash = BCrypt.Net.BCrypt.HashPassword("MatKhau#1", 4);
            Assert.True(Khop(hash, "MatKhau#1"));
            Assert.True(Khop(hash, "  MatKhau#1 "));   // giống Form1_1: thử bản đã Trim
            Assert.False(Khop(hash, hash));            // lỗ cũ: gõ chính chuỗi băm
            Assert.False(Khop(hash, "matkhau#1"));
        }

        [Fact]
        public void ChuoiBamSaiDinhDang_KhongKhop_KhongNem()
        {
            Assert.False(Khop("$2a$hong", "x"));
        }
    }
}
