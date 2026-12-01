using System.Security.Cryptography;
using PhanMemThiDua2026;
using Xunit;

namespace PhanMemThiDua2026.Tests
{
    /// <summary>Định dạng key theo máy — dùng khóa GIẢ và vân tay GIẢ, không đụng khóa thật.</summary>
    public class KhoaMayTests
    {
        private static readonly BoKhoaGoc Khoa = new("iv-mot", "iv-hai", "khoa-gia-mot", "khoa-gia-hai");
        private static readonly byte[] MayA = SHA256.HashData("may A"u8);
        private static readonly byte[] MayB = SHA256.HashData("may B"u8);

        [Fact]
        public void KeyDungMay_MoRaDungKhoaGoc()
        {
            var kq = Module_DinhDangKhoa.MoKey(Module_DinhDangKhoa.TaoKey(Khoa, MayA, "MAY-A"), MayA);
            Assert.Equal(TrangThaiKey.HopLe, kq.TrangThai);
            Assert.Equal(Khoa, kq.Khoa);
            Assert.Equal("MAY-A", kq.ThongTin!.TenMay);
        }

        [Fact]
        public void KeyMayKhac_BiTuChoi_KhongTraKhoa()
        {
            var kq = Module_DinhDangKhoa.MoKey(Module_DinhDangKhoa.TaoKey(Khoa, MayA, "MAY-A"), MayB);
            Assert.Equal(TrangThaiKey.KhacMay, kq.TrangThai);
            Assert.Null(kq.Khoa);
            Assert.Contains("MAY-A", kq.ThongBao);
        }

        [Fact]
        public void CapLaiCungMayCungKhoa_ChuoiMaKhacNhau()
        {
            string a = Module_DinhDangKhoa.TaoKey(Khoa, MayA, "MAY-A");
            string b = Module_DinhDangKhoa.TaoKey(Khoa, MayA, "MAY-A");
            Assert.NotEqual(a, b);
            Assert.Equal(Module_DinhDangKhoa.MoKey(a, MayA).Khoa, Module_DinhDangKhoa.MoKey(b, MayA).Khoa);
        }

        [Fact]
        public void KeyKhongLoKhoaDangRo()
        {
            string key = Module_DinhDangKhoa.TaoKey(Khoa, MayA, "MAY-A");
            byte[] goi = Convert.FromBase64String(string.Concat(key.Split('\n').Skip(1).Select(s => s.Trim())));
            string tho = System.Text.Encoding.Latin1.GetString(goi);
            Assert.DoesNotContain("khoa-gia", tho);
            Assert.DoesNotContain("MAY-A", tho);
        }

        [Fact]
        public void KeyBiSua_BiTuChoi()
        {
            string[] dong = Module_DinhDangKhoa.TaoKey(Khoa, MayA, "MAY-A").Split("\r\n");
            char[] c = dong[2].ToCharArray();
            c[10] = c[10] == 'A' ? 'B' : 'A';
            dong[2] = new string(c);
            var kq = Module_DinhDangKhoa.MoKey(string.Join("\r\n", dong), MayA);
            Assert.Equal(TrangThaiKey.Hong, kq.TrangThai);
            Assert.Null(kq.Khoa);
        }

        [Theory]
        [InlineData("")]
        [InlineData("abc")]
        [InlineData("PMTD-KHOAMAY|2\r\n!!!!")]
        [InlineData("PMTD-KHOAMAY|2\r\nQUJD")]
        public void TepRac_KhongNemLoi(string vanBan) =>
            Assert.Equal(TrangThaiKey.Hong, Module_DinhDangKhoa.MoKey(vanBan, MayA).TrangThai);

        [Fact]
        public void KhoaKieuCu_KhongDuocChapNhan_NhungKhoVanDocDuoc()
        {
            static string B(string s) => Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(s));
            string d1 = "PMTD-KEYFILE|1";
            string d2 = $"{B(Khoa.IV1)}|{B(Khoa.IV2)}|{B(Khoa.Khoa1)}|{B(Khoa.Khoa2)}";
            string d3 = Convert.ToHexString(SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(d1 + "\n" + d2)), 0, 16);
            string tep = d1 + "\n" + d2 + "\n" + d3 + "\n";
            Assert.Equal(TrangThaiKey.KeyKieuCu, Module_DinhDangKhoa.MoKey(tep, MayA).TrangThai);
            Assert.True(Module_DinhDangKhoa.DocKhoaTho(tep, out var bo, out _));
            Assert.Equal(Khoa, bo);
        }

        [Fact]
        public void DeNghi_DocLaiDung_VaMoiLanMotChuoi()
        {
            var dn = new DeNghiCapKey("MAY-A", "canbo", Convert.ToBase64String(MayA), "01-12-2026 08:00:00", "1.2.352.0");
            string a = Module_DinhDangKhoa.TaoDeNghi(dn);
            Assert.NotEqual(a, Module_DinhDangKhoa.TaoDeNghi(dn));
            Assert.Equal(dn, Module_DinhDangKhoa.DocDeNghi(a));
            Assert.Throws<InvalidDataException>(() => Module_DinhDangKhoa.DocDeNghi("khong phai de nghi"));
        }

        [Fact]
        public void Kho_DungMatKhauMoi_SaiMatKhauBiTuChoi()
        {
            string kho = Module_DinhDangKhoa.TaoKho(Khoa, "mat-khau-thu");
            Assert.Equal(Khoa, Module_DinhDangKhoa.MoKho(kho, "mat-khau-thu"));
            Assert.Throws<InvalidDataException>(() => Module_DinhDangKhoa.MoKho(kho, "mat-khau-sai"));
            Assert.Throws<ArgumentException>(() => Module_DinhDangKhoa.TaoKho(Khoa, "abc"));
        }

        [Fact]
        public void KhoaGia_KhongQuaKiemTraKhoaGoc() =>
            Assert.NotEqual(true, Module_DinhDangKhoa.LaDungKhoaGoc(Khoa));

        /// <summary>Key đúng máy nhưng chứa khóa gốc khác: không được nạp, không được cài (dùng sẽ hỏng dữ liệu).</summary>
        [Fact]
        public void KeyDungMaySaiKhoaGoc_KhongNapVaKhongCai()
        {
            // Bản build không nhúng dấu kiểm tra (vd. CI không có KhoaBaoMat) thì không có gì để đối chiếu
            if (Module_DinhDangKhoa.LaDungKhoaGoc(Khoa) == null) return;
            string key = Module_DinhDangKhoa.TaoKey(Khoa, Module_MaMay.LayVanTay(), "MAY-NAY");
            string ngoai = Path.Combine(Path.GetTempPath(), "pmtd-" + Guid.NewGuid().ToString("N") + ".pmtdkey");
            try
            {
                Module_DinhDangKhoa.GhiNguyenTu(ngoai, key);
                Assert.False(Module_TepKhoa.CaiKey(ngoai, out string thongBao));
                Assert.Contains("khóa gốc", thongBao);
                Assert.True(File.Exists(ngoai));
                Assert.False(File.Exists(Module_TepKhoa.DuongDanChinh));

                Module_DinhDangKhoa.GhiNguyenTu(Module_TepKhoa.DuongDanChinh, key);
                Assert.Null(Module_TepKhoa.Nap());
                Assert.Contains("khóa gốc", Module_TepKhoa.LoiGanNhat);
            }
            finally
            {
                File.Delete(ngoai);
                File.Delete(Module_TepKhoa.DuongDanChinh);
            }
        }

        [Fact]
        public void VanTay_DoiTheoTenMayHoacODia_KhongPhanBietHoaThuong()
        {
            byte[] goc = Module_MaMay.TinhVanTay("May-A", 0x1234ABCD);
            Assert.Equal(goc, Module_MaMay.TinhVanTay("MAY-A", 0x1234ABCD));
            Assert.NotEqual(goc, Module_MaMay.TinhVanTay("MAY-B", 0x1234ABCD));
            Assert.NotEqual(goc, Module_MaMay.TinhVanTay("MAY-A", 0x1234ABCE));
        }

        [Fact]
        public void VanTayMayThat_OnDinh()
        {
            byte[] v = Module_MaMay.LayVanTay();
            Assert.Equal(32, v.Length);
            Assert.Equal(v, Module_MaMay.LayVanTay());
            Assert.Matches("^[0-9A-F]{4}(-[0-9A-F]{4}){3}$", Module_MaMay.MaHienThi(v));
        }
    }
}
