using Microsoft.Data.Sqlite;
using Xunit;
using C = PhanMemThiDua2026.Module_ChiHuy;

namespace PhanMemThiDua2026.Tests
{
    public class ChiHuyTests
    {
        // Giá trị mặc định của CSDL: Loại 1 = 50%, Loại 2 = 100%, Loại 3 = 0 cho mọi cột tập thể; cột Không PL = 0.
        private const string BangTyLe =
            "CREATE TABLE QuyDinhTyLe_BCH_CBCS (ID INTEGER PRIMARY KEY, TenLoaiTapThe TEXT, Loai_1 TEXT, Loai_2 TEXT, Loai_3 TEXT, Loai_4 TEXT, Khong_PL TEXT);" +
            "INSERT INTO QuyDinhTyLe_BCH_CBCS VALUES (1,NULL,'75','50','50','50','0'), (2,NULL,'100','100','50','50','0'), (3,NULL,'0','0','100','100','0');";

        private static SqliteConnection MoRam(string sql)
        {
            var cn = new SqliteConnection("Data Source=:memory:");
            cn.Open();
            using var cmd = cn.CreateCommand();
            cmd.CommandText = sql;
            cmd.ExecuteNonQuery();
            return cn;
        }

        [Theory]
        [InlineData("Loại 1", 0)]
        [InlineData("ĐVQT", 0)]
        [InlineData("Loại 2", 1)]
        [InlineData("ĐVTT", 1)]
        [InlineData("HTNV", 2)]
        [InlineData("Loại 3", 2)]
        [InlineData("KHTNV", 3)]
        [InlineData("Không PL", 4)]
        [InlineData("", 4)]
        public void CotTheoDeNghi_NhanCaTenThangVaTenNam(string deNghi, int cot) => Assert.Equal(cot, C.CotTheoDeNghi(deNghi));

        [Fact]
        public void ChuaCaiDat_DungBCH_TinhTheoTyLe()
        {
            using var cn = MoRam(BangTyLe);
            var ch = C.DocCauHinh(cn);
            Assert.Equal("BCH", ch.TenDonVi);
            Assert.Equal(C.CachTinh.TyLe, ch.Cach);
            Assert.True(ch.LaDonViChiHuy(" bch "));
            Assert.Equal(new C.ChiTieu(3, 1, 0, 0, 0), ch.TinhChiTieu(4, "Loại 1"));   // 75% của 4
            Assert.Equal(new C.ChiTieu(2, 2, 0, 0, 0), ch.TinhChiTieu(4, "ĐVTT"));     // xét năm dùng đúng cột Loại 2
            Assert.Equal(new C.ChiTieu(1, 1, 2, 0, 0), ch.TinhChiTieu(4, "Loại 3"));
            Assert.Equal(0, ch.TinhChiTieu(4, "Không PL").Tong);
            Assert.Equal(0, ch.TinhChiTieu(0, "Loại 1").Tong);
        }

        [Fact]
        public void TuyChinh_DungDungSoDaNhap_VaDonViDaChon()
        {
            using var cn = MoRam(BangTyLe);
            using (var tran = cn.BeginTransaction())
            {
                C.GhiCauHinh(cn, tran, new C.CauHinh { Cach = C.CachTinh.SoLuong, SoLoai1 = 2, SoLoai2 = 1, SoLoai3 = 1 });
                tran.Commit();
            }
            var ch = C.DocCauHinh(cn);
            Assert.Equal(C.CachTinh.SoLuong, ch.Cach);
            foreach (var deNghi in new[] { "Loại 1", "ĐVTT", "Không PL", "" })
                Assert.Equal(new C.ChiTieu(2, 1, 1, 0, 0), ch.TinhChiTieu(9, deNghi));

            // Tên đơn vị lưu dạng chữ thường (CSDL dựng tay) => đọc nguyên văn, so khớp chính xác, không còn nhận "BCH"
            using var cmd = cn.CreateCommand();
            cmd.CommandText = "UPDATE CauHinh_BCH_CBCS SET DonViChiHuy = 'Ban Giám đốc', CachTinh = 'TyLe'";
            cmd.ExecuteNonQuery();
            var khac = C.DocCauHinh(cn);
            Assert.Equal("Ban Giám đốc", khac.TenDonVi);
            Assert.Equal(C.CachTinh.TyLe, khac.Cach);
            Assert.True(khac.LaDonViChiHuy("Ban Giám đốc "));
            Assert.False(khac.LaDonViChiHuy("BCH"));
            Assert.False(khac.LaDonViChiHuy("ban giám đốc"));
        }

        [Fact]
        public void GhiDonVi_KhongDoiCachTinhVaSoLuong()
        {
            using var cn = MoRam(BangTyLe);
            using (var tran = cn.BeginTransaction())
            {
                C.GhiDonVi(cn, tran, "");   // CSDL chưa có bảng => tự tạo, mặc định theo tỷ lệ
                tran.Commit();
            }
            Assert.Equal(C.CachTinh.TyLe, C.DocCauHinh(cn).Cach);
            using (var tran = cn.BeginTransaction())
            {
                C.GhiCauHinh(cn, tran, new C.CauHinh { Cach = C.CachTinh.SoLuong, SoLoai1 = 2, SoLoai2 = 1, SoLoai3 = 3 });
                C.GhiDonVi(cn, tran, "");
                tran.Commit();
            }
            var ch = C.DocCauHinh(cn);
            Assert.Equal(C.CachTinh.SoLuong, ch.Cach);
            Assert.Equal(new C.ChiTieu(2, 1, 3, 0, 0), ch.TinhChiTieu(9, "Loại 1"));
        }

        [Fact]
        public void KhongCoBangTyLe_GiuGiaTriDuPhongCu()
        {
            using var cn = MoRam("CREATE TABLE x (y)");
            Assert.Equal(new C.ChiTieu(2, 2, 0, 0, 0), C.DocCauHinh(cn).TinhChiTieu(4, "Loại 1"));
        }
    }
}
