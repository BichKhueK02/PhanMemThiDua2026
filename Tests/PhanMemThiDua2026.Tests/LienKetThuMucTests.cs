using System.Diagnostics;
using Xunit;

namespace PhanMemThiDua2026.Tests
{
    /// <summary>Chốt chặn trước khi dọn: không xóa xuyên junction ra ngoài thư mục cài đặt.</summary>
    public sealed class LienKetThuMucTests : IDisposable
    {
        private readonly string _thuMuc = Directory.CreateTempSubdirectory("pmtd_lk_").FullName;
        private string Goc => Path.Combine(_thuMuc, "PhanMem");
        private string Ngoai => Path.Combine(_thuMuc, "Ngoai");

        public LienKetThuMucTests()
        {
            Directory.CreateDirectory(Path.Combine(Goc, "Database", "Bansaoluu"));
            Directory.CreateDirectory(Path.Combine(Ngoai, "Con"));
        }

        public void Dispose()
        {
            // Gỡ junction trước: xóa đệ quy gặp junction thì .NET đòi quyền quản trị
            foreach (string lk in new[] { Path.Combine(Goc, "LienKet"), Path.Combine(_thuMuc, "LoiVao") })
                if (Directory.Exists(lk)) Directory.Delete(lk, false);
            Directory.Delete(_thuMuc, true);
        }

        // Junction không cần quyền quản trị (symlink thì cần)
        private static void TaoJunction(string lienKet, string dich)
        {
            using var p = Process.Start(new ProcessStartInfo("cmd.exe", $"/c mklink /J \"{lienKet}\" \"{dich}\"")
            { UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true })!;
            p.WaitForExit();
            Assert.True((File.GetAttributes(lienKet) & FileAttributes.ReparsePoint) != 0);
        }

        private static bool AnToan(string d, string goc) => Module_KhoiTaoCSDL.LaThuMucAnToanDeDon(d, goc);

        [Fact]
        public void ThuMucThat_TrongPhanMem_DuocDon()
        {
            Assert.True(AnToan(Path.Combine(Goc, "Database"), Goc));
            Assert.True(AnToan(Path.Combine(Goc, "Database", "Bansaoluu") + "\\", Goc + "\\"));
            Assert.True(AnToan(Path.Combine(Goc, "ChuaTao"), Goc));
        }

        [Fact]
        public void NgoaiPhanMem_HoacChinhThuMucGoc_BiTuChoi()
        {
            Assert.False(AnToan(Goc, Goc));
            Assert.False(AnToan(Ngoai, Goc));
            Assert.False(AnToan(Goc + "Khac", Goc));
            Assert.False(AnToan(Path.Combine(Goc, "..", "Ngoai"), Goc));
            Assert.False(AnToan(Path.GetPathRoot(Goc)!, Goc));
        }

        [Fact]
        public void LaJunction_HoacNamSauJunction_BiTuChoi()
        {
            string lk = Path.Combine(Goc, "LienKet");
            TaoJunction(lk, Ngoai);
            Assert.False(AnToan(lk, Goc));
            Assert.False(AnToan(lk + "\\", Goc));
            Assert.False(AnToan(Path.Combine(lk, "Con"), Goc));
        }

        [Fact]
        public void CaPhanMemDatSauJunction_VanDonBinhThuong()
        {
            string lk = Path.Combine(_thuMuc, "LoiVao");
            TaoJunction(lk, Goc);
            Assert.True(AnToan(Path.Combine(lk, "Database"), lk));
        }
    }
}
