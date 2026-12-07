using Xunit;
using DuLieu = PhanMemThiDua2026.Module_ManifestCSDL.DuLieuManifest;

namespace PhanMemThiDua2026.Tests
{
    public class ManifestCSDLTests
    {
        private static DuLieu Cu(bool dangMo = false, string lyDo = "") => new()
        {
            DangMo = dangMo,
            LyDo = lyDo,
            Tep = Module_ManifestCSDL.TepTheoDoi.ToDictionary(t => t, t => "A")
        };

        private static Dictionary<string, string?> HienTai(params (string Ten, string? Ma)[] doi)
        {
            var d = Module_ManifestCSDL.TepTheoDoi.ToDictionary(t => t, t => (string?)"A");
            foreach (var (ten, ma) in doi) d[ten] = ma;
            return d;
        }

        private static List<string> Chay(DuLieu cu, Dictionary<string, string?> ht)
            => Module_ManifestCSDL.DoiChieu(cu, ht, _ => "");

        [Fact]
        public void KhongDoi_ImLang() => Assert.Empty(Chay(Cu(), HienTai()));

        [Fact]
        public void TepBiThayTheVaTepBiThieu_BaoTungTep()
        {
            var kq = Chay(Cu(), HienTai(("csdl2.db", "B"), ("csdlex.xlsx", "")));
            Assert.Equal(2, kq.Count);
            Assert.StartsWith("• csdlex.xlsx: không tìm thấy", kq[0]);
            Assert.StartsWith("• csdl2.db: đã bị thay đổi", kq[1]);
        }

        [Fact]
        public void KhongDocDuoc_KhongKetLuan() => Assert.Empty(Chay(Cu(), HienTai(("csdl2.db", null))));

        [Fact]
        public void TatKhongDungCach_ChiBaoMotDongKhongXacDinh()
        {
            var kq = Chay(Cu(dangMo: true), HienTai(("csdl2.db", "B"), ("csdl3.db", "B")));
            string dong = Assert.Single(kq);
            Assert.Contains("tắt không đúng cách", dong);
            Assert.Contains("csdl2.db, csdl3.db", dong);
        }

        [Theory]
        [InlineData(Module_ManifestCSDL.LY_DO_SAO_LUU)]
        [InlineData(Module_ManifestCSDL.LY_DO_KHOI_PHUC)]
        public void DichVuGhiNhatKy_ChiCsdl3Doi_ImLang(string lyDo)
            => Assert.Empty(Chay(Cu(lyDo: lyDo), HienTai(("csdl3.db", "B"))));

        [Fact]
        public void SauSaoLuu_TepKhacDoi_VanBao()
            => Assert.StartsWith("• csdl1.db: đã bị thay đổi",
                Assert.Single(Chay(Cu(lyDo: Module_ManifestCSDL.LY_DO_SAO_LUU), HienTai(("csdl1.db", "B"), ("csdl3.db", "B")))));

        [Fact]
        public void SauKhoiPhuc_GopMotDong()
        {
            var kq = Chay(Cu(lyDo: Module_ManifestCSDL.LY_DO_KHOI_PHUC), HienTai(("csdl1.db", "B"), ("csdl4.db", "B")));
            Assert.Contains("chức năng Khôi phục: csdl1.db, csdl4.db", Assert.Single(kq));
        }

        // ===== Thư mục LuuTruThiDua_LichSu =====
        private static DuLieu CuLichSu(bool dangMo = false, string lyDo = "") => new()
        {
            DangMo = dangMo, LyDo = lyDo,
            LichSu = new() { ["a.db"] = "10|100|AA", ["Sub/b.bak"] = "20|200|BB" }
        };

        private static Dictionary<string, (long Size, long Ticks)> Quet(params (string Ten, long Size, long Ticks)[] ds)
            => ds.ToDictionary(x => x.Ten, x => (x.Size, x.Ticks));

        [Fact]
        public void LichSu_KhongDoi_ImLang_KhongBam()
            => Assert.Empty(Module_ManifestCSDL.DoiChieuLichSu(CuLichSu(), Quet(("a.db", 10, 100), ("Sub/b.bak", 20, 200)),
                _ => throw new Xunit.Sdk.XunitException("không được băm")));

        [Fact]
        public void LichSu_ChiDoiGio_HashGiongThiImLang()
            => Assert.Empty(Module_ManifestCSDL.DoiChieuLichSu(CuLichSu(), Quet(("a.db", 10, 999), ("Sub/b.bak", 20, 200)), _ => "AA"));

        [Fact]
        public void LichSu_SuaXoaThem_BaoTungLoai()
        {
            var kq = Module_ManifestCSDL.DoiChieuLichSu(CuLichSu(), Quet(("a.db", 10, 999), ("moi.db", 5, 1)), _ => "KHAC");
            Assert.Equal(3, kq.Count);
            Assert.Contains("tệp bị thay đổi (1): a.db", kq[0]);
            Assert.Contains("tệp bị xóa (1): Sub/b.bak", kq[1]);
            Assert.Contains("tệp mới xuất hiện (1): moi.db", kq[2]);
        }

        [Fact]
        public void LichSu_ManifestBanCu_KhongBao()
            => Assert.Empty(Module_ManifestCSDL.DoiChieuLichSu(new DuLieu(), Quet(("a.db", 1, 1)), _ => "X"));

        [Fact]
        public void LichSu_TatKhongDungCach_GopMotDong()
            => Assert.Contains("tắt không đúng cách",
                Assert.Single(Module_ManifestCSDL.DoiChieuLichSu(CuLichSu(dangMo: true), Quet(), _ => "X")));
    }
}
