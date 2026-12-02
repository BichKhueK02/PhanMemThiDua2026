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
    }
}
