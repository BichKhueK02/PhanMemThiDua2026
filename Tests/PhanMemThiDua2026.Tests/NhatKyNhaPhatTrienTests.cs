using Xunit;

namespace PhanMemThiDua2026.Tests
{
    /// <summary>Dọn thư mục nhật ký nhà phát triển (chạy trong thư mục tạm).</summary>
    public sealed class NhatKyNhaPhatTrienTests : IDisposable
    {
        private const int NgayGiuLoi = 30;
        private static readonly DateTime BayGio = new(2026, 11, 30, 12, 0, 0);
        private readonly string _thuMuc = Directory.CreateTempSubdirectory("pmtd_nhatky_").FullName;

        public void Dispose() => Directory.Delete(_thuMuc, true);

        private string TaoTep(string ten, double soNgayTruoc, long kichThuoc = 10)
        {
            string p = Path.Combine(_thuMuc, ten);
            Directory.CreateDirectory(Path.GetDirectoryName(p)!);
            using (var s = File.Create(p)) s.SetLength(kichThuoc);
            File.SetLastWriteTime(p, BayGio.AddDays(-soNgayTruoc));
            return p;
        }

        private void DonDep() => Module_NhatKyNhaPhatTrien.DonDep(_thuMuc, NgayGiuLoi, BayGio);

        [Fact]
        public void NhatKyChanDoanGiu7Ngay_NhatKyLoiGiu30Ngay()
        {
            string chanDoanMoi = TaoTep("hieunang-a.log", 6);
            string chanDoanCu = TaoTep("hieunang-b.log", 8);
            string loiMoi = TaoTep("error-a.log", 29);
            string loiCu = TaoTep("error-b.log", 31);
            string loiAppData = TaoTep("appdata-cu-error-a.log", 20);

            DonDep();

            Assert.True(File.Exists(chanDoanMoi));
            Assert.False(File.Exists(chanDoanCu));
            Assert.True(File.Exists(loiMoi));
            Assert.False(File.Exists(loiCu));
            Assert.True(File.Exists(loiAppData));
        }

        [Fact]
        public void VuotTranDungLuong_XoaChanDoanCuTruoc_GiuLoiVaTepHomNay()
        {
            long motPhanBa = Module_NhatKyNhaPhatTrien.TongDungLuongToiDa / 3;
            string loi = TaoTep("error-a.log", 5, motPhanBa);
            string chanDoanCuNhat = TaoTep("form15-a.log", 4, motPhanBa);
            string chanDoanCu = TaoTep("form15-b.log", 3, motPhanBa);
            string homNay = TaoTep("hieunang-a.log", 0, motPhanBa);

            DonDep();

            Assert.False(File.Exists(chanDoanCuNhat));
            Assert.True(File.Exists(chanDoanCu));
            Assert.True(File.Exists(loi));
            Assert.True(File.Exists(homNay));
        }

        [Fact]
        public void KhongDungTepKhongPhaiNhatKy()
        {
            string[] giuLai =
            {
                TaoTep("jit-khoidong.profile", 100),
                TaoTep("BaoTri_NhatKy.txt", 100, Module_NhatKyNhaPhatTrien.TongDungLuongToiDa),
                TaoTep("LichThuGonCSDL.txt", 100),
            };

            DonDep();

            Assert.All(giuLai, p => Assert.True(File.Exists(p)));
        }

        [Fact]
        public void XoaTepTamSot_GiuTepTamMoi()
        {
            string cu = TaoTep(Path.Combine("TepTam", "sot.tmp"), 1);
            string moi = TaoTep(Path.Combine("TepTam", "dangdung.tmp"), 0);
            string thuMucCu = Path.Combine(_thuMuc, "TepTam", "Xuat_cu");
            TaoTep(Path.Combine("TepTam", "Xuat_cu", "a.pdf"), 1);
            Directory.SetLastWriteTime(thuMucCu, BayGio.AddDays(-1));

            DonDep();

            Assert.False(File.Exists(cu));
            Assert.True(File.Exists(moi));
            Assert.False(Directory.Exists(thuMucCu));
        }
    }
}
