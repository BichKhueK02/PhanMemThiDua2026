using System.Diagnostics;
using PhanMemThiDua2026;
using Xunit;

namespace PhanMemThiDua2026.Tests
{
    /// <summary>Nhật ký "AES:v5|" (SIV nhẹ): khứ hồi, đọc được v4 cũ, phát hiện sửa/hỏng, gọn hơn v4.</summary>
    public sealed class NhatKyMaHoaTests
    {
        [Theory]
        [InlineData("a")]
        [InlineData("Đăng nhập thành công")]
        [InlineData("Nguyễn Văn A | Đơn vị 1 | tháng 12/2026")]
        public void V5_KhuHoi(string goc)
        {
            string m = Module_BaoMatAES.MaHoa_NhatKy(goc);
            Assert.StartsWith(Module_BaoMatAES.PREFIX_NHATKY_V5, m);
            Assert.Equal(goc, Module_BaoMatAES.GiaiMa_NhatKy(m));
        }

        [Fact]
        public void V5_DoDaiBien()
        {
            foreach (int n in new[] { 1, 15, 16, 17, 31, 32, 33, 500, 4096, 4097, 6000 })
            {
                string goc = new string('x', n);
                Assert.Equal(goc, Module_BaoMatAES.GiaiMa_NhatKy(Module_BaoMatAES.MaHoa_NhatKy(goc)));
            }
        }

        [Fact]
        public void V5_CungBanRo_CungBanMa_VaNhoHonV4()
        {
            string a = Module_BaoMatAES.MaHoa_NhatKy("Đăng nhập hệ thống");
            Assert.Equal(a, Module_BaoMatAES.MaHoa_NhatKy("Đăng nhập hệ thống"));
            Module_BaoMatAES.GhiNhatKyV5 = false;
            try
            {
                string v4 = Module_BaoMatAES.MaHoa_NhatKy("Đăng nhập hệ thống");
                Assert.StartsWith(Module_BaoMatAES.PREFIX_STEALTH_V4, v4);
                Assert.Equal("Đăng nhập hệ thống", Module_BaoMatAES.GiaiMa_NhatKy(v4));   // vẫn đọc được v4 cũ
                Assert.True(a.Length < v4.Length);
            }
            finally { Module_BaoMatAES.GhiNhatKyV5 = true; }
        }

        [Fact]
        public void V5_BiSuaHoacCat_TraRong()
        {
            string m = Module_BaoMatAES.MaHoa_NhatKy("Xóa dữ liệu tháng 12");
            char[] c = m.ToCharArray();
            int i = c.Length - 3;
            c[i] = c[i] == 'A' ? 'B' : 'A';
            Assert.Equal(string.Empty, Module_BaoMatAES.GiaiMa_NhatKy(new string(c)));
            Assert.Equal(string.Empty, Module_BaoMatAES.GiaiMa_NhatKy(m.Substring(0, m.Length / 2)));
            Assert.Equal(string.Empty, Module_BaoMatAES.GiaiMa_NhatKy(Module_BaoMatAES.PREFIX_NHATKY_V5 + "!!!"));
        }

        [Fact]
        public void V5_RongThiRong() => Assert.Equal(string.Empty, Module_BaoMatAES.MaHoa_NhatKy(""));

        [Fact]
        public void V5_DoToc_10000Dong()
        {
            var ma = new string[10000 * 4];
            var sw = Stopwatch.StartNew();
            for (int i = 0; i < 10000; i++)
            {
                ma[i * 4] = Module_BaoMatAES.MaHoa_NhatKy("MAY-" + (i % 3));
                ma[i * 4 + 1] = Module_BaoMatAES.MaHoa_NhatKy("admin");
                ma[i * 4 + 2] = Module_BaoMatAES.MaHoa_NhatKy("Đăng nhập " + (i % 20));
                ma[i * 4 + 3] = Module_BaoMatAES.MaHoa_NhatKy("Ghi chú dòng số " + i);
            }
            long msGhi = sw.ElapsedMilliseconds;
            Module_BaoMatAES.XoaBoDemNhatKy();
            sw.Restart();
            for (int i = 0; i < ma.Length; i++) Assert.NotEqual(string.Empty, Module_BaoMatAES.GiaiMa_NhatKy(ma[i]));
            Console.WriteLine($"[NK5] ghi 40.000 ô: {msGhi} ms; giải mã 40.000 ô: {sw.ElapsedMilliseconds} ms");
            Assert.True(msGhi < 3000);
        }

        [Fact]
        public void V5_SongSong_KhongXungDot()
        {
            int loi = 0;
            Parallel.For(0, 40000, i =>
            {
                string goc = "Dòng " + (i % 700) + " | " + new string('y', i % 90);
                if (Module_BaoMatAES.GiaiMa_NhatKy(Module_BaoMatAES.MaHoa_NhatKy(goc)) != goc) Interlocked.Increment(ref loi);
            });
            Assert.Equal(0, loi);
        }
    }
}
