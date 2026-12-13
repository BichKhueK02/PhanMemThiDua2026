using Xunit;

namespace PhanMemThiDua2026.Tests
{
    /// <summary>Đổi tên lối tắt Desktop theo chế độ + năm (chạy trong thư mục tạm, không đụng Desktop thật).</summary>
    public sealed class LoiTatDesktopTests : IDisposable
    {
        private readonly string _thuMuc = Directory.CreateTempSubdirectory("pmtd_loitat_").FullName;
        private readonly string _exe;

        public LoiTatDesktopTests()
        {
            _exe = TaoTep("PhanMemThiDua2026.exe");
        }

        public void Dispose() => Directory.Delete(_thuMuc, true);

        private string TaoTep(string ten)
        {
            string p = Path.Combine(_thuMuc, ten);
            File.WriteAllText(p, "x");
            return p;
        }

        // WScript.Shell chỉ lưu được tên không dấu => tạo tên tạm rồi đổi sang tên cần thử.
        private void TaoLoiTat(string ten, string dich)
        {
            string tam = Path.Combine(_thuMuc, "tam.lnk");
            dynamic wsh = Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell")!)!;
            dynamic lnk = wsh.CreateShortcut(tam);
            lnk.TargetPath = dich;
            lnk.Save();
            File.Move(tam, Path.Combine(_thuMuc, ten + ".lnk"));
        }

        private string[] CacLoiTat() => Directory.GetFiles(_thuMuc, "*.lnk")
            .Select(f => Path.GetFileNameWithoutExtension(f)).OrderBy(f => f, StringComparer.Ordinal).ToArray();

        [Theory]
        [InlineData(CheDoDoiTuong.CBCS, "Thi đua CBCS 2026")]
        [InlineData(CheDoDoiTuong.TanBinh, "Thi đua Tân binh 2026")]
        [InlineData(CheDoDoiTuong.HocVien, "Thi đua Học viên 2026")]
        public void TenTheoCheDoVaNam(CheDoDoiTuong c, string mongDoi) =>
            Assert.Equal(mongDoi, Module_LoiTatDesktop.TenLoiTat(c, 2026));

        [Fact]
        public void DoiNhieuLanQuaCacCheDo_VanDocDuocDichTenCoDau()
        {
            TaoLoiTat("PhanMemThiDua2026", _exe);
            foreach (string ten in new[] { "Thi đua Học viên 2026", "Thi đua Tân binh 2027", "Thi đua CBCS 2027" })
            {
                Module_LoiTatDesktop.DoiTenTrongThuMuc(_thuMuc, _exe, ten);
                Assert.Equal(new[] { ten }, CacLoiTat());
                Assert.Equal(_exe, Module_LoiTatDesktop.DocDich(Path.Combine(_thuMuc, ten + ".lnk")), ignoreCase: true);
            }
        }

        [Fact]
        public void KhongDungLoiTatCuaChuongTrinhKhac()
        {
            TaoLoiTat("Word", TaoTep("word.exe"));
            Module_LoiTatDesktop.DoiTenTrongThuMuc(_thuMuc, _exe, "Thi đua CBCS 2026");
            Assert.Equal(new[] { "Word" }, CacLoiTat());
        }

        [Fact]
        public void KhongGhiDeTenTrung()
        {
            string khac = TaoTep("banKhac.exe");
            TaoLoiTat("Thi đua CBCS 2026", khac);
            TaoLoiTat("PhanMemThiDua2026", _exe);
            Module_LoiTatDesktop.DoiTenTrongThuMuc(_thuMuc, _exe, "Thi đua CBCS 2026");
            Assert.Equal(new[] { "PhanMemThiDua2026", "Thi đua CBCS 2026" }, CacLoiTat());
            Assert.Equal(khac, Module_LoiTatDesktop.DocDich(Path.Combine(_thuMuc, "Thi đua CBCS 2026.lnk")), ignoreCase: true);
        }

        [Fact]
        public void UuTienLoiTatDaDatTen_GiuLoiTatNguoiDungTuDat()
        {
            TaoLoiTat("Cua toi", _exe);
            TaoLoiTat("Thi đua CBCS 2026", _exe);
            Module_LoiTatDesktop.DoiTenTrongThuMuc(_thuMuc, _exe, "Thi đua Học viên 2026");
            Assert.Equal(new[] { "Cua toi", "Thi đua Học viên 2026" }, CacLoiTat());
        }

        [Fact]
        public void NhanRaBanChayTuThuMucDuAn()
        {
            string bin = Directory.CreateDirectory(Path.Combine(_thuMuc, "bin", "Release", "net10.0-windows")).FullName;
            string exe = Path.Combine(bin, "PhanMemThiDua2026.exe");
            Assert.False(Module_LoiTatDesktop.NamTrongDuAn(exe));   // bản cài đặt: không có tệp dự án phía trên
            TaoTep("PhanMemThiDua2026.csproj");
            Assert.True(Module_LoiTatDesktop.NamTrongDuAn(exe));
        }

        [Fact]
        public void TaoMotLanDuyNhat_TenCoDau_ThuMucLamViecDung()
        {
            string thuMucCaiDat = Directory.CreateDirectory(Path.Combine(_thuMuc, "Phần mềm Đội 1")).FullName;
            string exe = Path.Combine(thuMucCaiDat, "PhanMemThiDua2026.exe");
            File.WriteAllText(exe, "x");
            for (int i = 0; i < 2; i++)
                Module_LoiTatDesktop.TaoNeuChuaCo(_thuMuc, new[] { _thuMuc }, exe, "Thi đua Học viên 2026");

            Assert.Equal(new[] { "Thi đua Học viên 2026" }, CacLoiTat());
            string lnk = Path.Combine(_thuMuc, "Thi đua Học viên 2026.lnk");
            Assert.Equal(exe, Module_LoiTatDesktop.DocDich(lnk), ignoreCase: true);

            // Đối chiếu bằng WScript.Shell (đổi sang tên không dấu mới mở được)
            string tam = Path.Combine(_thuMuc, "tam.lnk");
            File.Move(lnk, tam);
            dynamic wsh = Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell")!)!;
            dynamic doc = wsh.CreateShortcut(tam);
            Assert.Equal("", (string)doc.Arguments);
            Assert.EndsWith("PhanMemThiDua2026.exe", (string)doc.TargetPath, StringComparison.OrdinalIgnoreCase);
            Assert.NotEqual("", (string)doc.WorkingDirectory);
        }

        [Fact]
        public void KhongTaoKhiDesktopChungDaCoLoiTat()
        {
            TaoLoiTat("PhanMemThiDua2026", _exe);
            string desktopRieng = Directory.CreateDirectory(Path.Combine(_thuMuc, "rieng")).FullName;
            Module_LoiTatDesktop.TaoNeuChuaCo(desktopRieng, new[] { desktopRieng, _thuMuc }, _exe, "Thi đua CBCS 2026");
            Assert.Empty(Directory.GetFiles(desktopRieng));
        }

        [Fact]
        public void TaoKhongGhiDeLoiTatTrungTen()
        {
            string khac = TaoTep("banKhac.exe");
            TaoLoiTat("Thi đua CBCS 2026", khac);
            Module_LoiTatDesktop.TaoNeuChuaCo(_thuMuc, new[] { _thuMuc }, _exe, "Thi đua CBCS 2026");
            Assert.Equal(new[] { "Thi đua CBCS 2026", "Thi đua CBCS 2026 (2)" }, CacLoiTat());
            Assert.Equal(khac, Module_LoiTatDesktop.DocDich(Path.Combine(_thuMuc, "Thi đua CBCS 2026.lnk")), ignoreCase: true);
            Assert.Equal(_exe, Module_LoiTatDesktop.DocDich(Path.Combine(_thuMuc, "Thi đua CBCS 2026 (2).lnk")), ignoreCase: true);
        }

        [Fact]
        public void NhanRaExeNamTrongThuMucTam()
        {
            Assert.True(Module_LoiTatDesktop.NamTrongThuMuc(_exe, Path.GetTempPath()));
            Assert.False(Module_LoiTatDesktop.NamTrongThuMuc(_exe, Path.Combine(_thuMuc, "khac")));
        }

        [Fact]
        public void TraVeTenGocTruocKhiGoCaiDat()
        {
            TaoLoiTat("Thi đua Tân binh 2026", _exe);
            Module_LoiTatDesktop.TraVeTenGocTrongThuMuc(_thuMuc, _exe);
            Assert.Equal(new[] { "PhanMemThiDua2026" }, CacLoiTat());
        }
    }
}
