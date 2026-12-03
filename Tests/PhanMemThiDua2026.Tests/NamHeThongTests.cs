using Microsoft.Data.Sqlite;
using Xunit;

namespace PhanMemThiDua2026.Tests;

public class NamHeThongTests
{
    [Theory]
    [InlineData(2027, 2026, 2027)]   // đồng hồ đúng
    [InlineData(2026, 2026, 2026)]
    [InlineData(2009, 2026, 2026)]   // máy cũ hết pin CMOS nhảy lùi
    [InlineData(1980, 2026, 2026)]
    [InlineData(2150, 2026, 2026)]   // đồng hồ vượt khoảng
    public void NamDuPhong_KhongTinDongHoSai(int namMay, int namPhatHanh, int mongDoi)
        => Assert.Equal(mongDoi, Module_HeThong.ChonNamDuPhong(namMay, namPhatHanh));

    [Theory]
    [InlineData("2026", true)]
    [InlineData(" 2027 ", true)]
    [InlineData(2028L, true)]
    [InlineData("", false)]
    [InlineData(null, false)]
    [InlineData("hai nghìn", false)]
    [InlineData("20266", false)]
    [InlineData("1999", false)]
    [InlineData("-2026", false)]
    [InlineData("99999999999999999999", false)]
    public void ThuDocNam_ChiNhanNamHopLe(object? giaTri, bool hopLe)
        => Assert.Equal(hopLe, Module_HeThong.ThuDocNam(giaTri, out _));

    [Fact]
    public void DocNam_ThieuTepThieuBangDuLieuRac_TraNull()
    {
        string tep = Path.Combine(Path.GetTempPath(), $"pmtd_nam_{Guid.NewGuid():N}.db");
        try
        {
            Assert.Null(Module_HeThong.DocNamTuCSDL(tep));
            Assert.False(File.Exists(tep));   // đọc không được tạo tệp rỗng
            using (var cn = Mo(tep)) Chay(cn, "CREATE TABLE Khac(ID INTEGER)");
            Assert.Null(Module_HeThong.DocNamTuCSDL(tep));
            using (var cn = Mo(tep)) Chay(cn, "CREATE TABLE NamHeThong(ID INTEGER PRIMARY KEY, NAM INTEGER); INSERT INTO NamHeThong VALUES (1, 'abc')");
            Assert.Null(Module_HeThong.DocNamTuCSDL(tep));
            File.WriteAllText(tep + ".hong", "khong phai sqlite");
            Assert.Null(Module_HeThong.DocNamTuCSDL(tep + ".hong"));
        }
        finally
        {
            SqliteConnection.ClearAllPools();   // DocNamTuCSDL dùng kết nối gộp: nhả tệp trước khi xóa
            File.Delete(tep);
            File.Delete(tep + ".hong");
        }
    }

    [Fact]
    public void GhiNam_ThieuBangVanGhiDuoc_DocLaiDung_DamBaoBangKhongDe()
    {
        string tep = Path.Combine(Path.GetTempPath(), $"pmtd_nam_{Guid.NewGuid():N}.db");
        try
        {
            using (var cn = Mo(tep))
            {
                Module_HeThong.GhiNamHeThong(cn, null, 2031);
                Module_HeThong.DamBaoBangNamHeThong(cn);
            }
            Assert.Equal(2031, Module_HeThong.DocNamTuCSDL(tep));
            using (var cn = Mo(tep))
            using (var tran = cn.BeginTransaction())
            {
                Module_HeThong.GhiNamHeThong(cn, tran, 2032);
                tran.Commit();
            }
            Assert.Equal(2032, Module_HeThong.DocNamTuCSDL(tep));
            using (var cn = Mo(tep))
                Assert.Throws<ArgumentOutOfRangeException>(() => Module_HeThong.GhiNamHeThong(cn, null, 20260));
            Assert.Equal(2032, Module_HeThong.DocNamTuCSDL(tep));
        }
        finally
        {
            SqliteConnection.ClearAllPools();
            File.Delete(tep);
        }
    }

    private static SqliteConnection Mo(string tep)
    {
        var cn = new SqliteConnection($"Data Source={tep};Pooling=False");
        cn.Open();
        return cn;
    }

    private static void Chay(SqliteConnection cn, string sql)
    {
        using var cmd = cn.CreateCommand();
        cmd.CommandText = sql;
        cmd.ExecuteNonQuery();
    }
}

public class TuDongChuyenNamTests
{
    [Xunit.Theory]
    [Xunit.InlineData(2026, 2026, 2027, 2027)]   // sang năm mới
    [Xunit.InlineData(2026, 2027, 2027, null)]   // đã xét rồi, người dùng chọn lại năm cũ => không đè
    [Xunit.InlineData(2026, 2026, 2026, null)]   // chưa sang năm
    [Xunit.InlineData(2028, 2026, 2027, null)]   // người dùng cài trước năm mới
    [Xunit.InlineData(2026, 2026, 2040, null)]   // đồng hồ máy sai
    public void LuatChuyenNam(int dangCai, int daXet, int namMay, int? mongDoi) =>
        Xunit.Assert.Equal(mongDoi, PhanMemThiDua2026.Module_HeThong.TinhNamTuChuyen(dangCai, daXet, namMay));
}
