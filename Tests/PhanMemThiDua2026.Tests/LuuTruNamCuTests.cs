using Microsoft.Data.Sqlite;
using Xunit;
namespace PhanMemThiDua2026.Tests;
/// <summary>Lưu thi đua sang tệp năm cũ: dữ liệu và Ghi chú phải cùng xong hoặc cùng hoàn tác.</summary>
public sealed class LuuTruNamCuTests : IDisposable
{
    private const string BANG = "ThiDuaThang_CBCS";
    private readonly string _thuMuc = Directory.CreateTempSubdirectory("pmtd_namcu_").FullName;
    private string Nguon => Path.Combine(_thuMuc, "nguon.db");
    private string Dich => Path.Combine(_thuMuc, "dich.db");
    public void Dispose()
    {
        SqliteConnection.ClearAllPools();
        Directory.Delete(_thuMuc, true);
    }
    private static object? Chay(string tep, string sql)
    {
        using var cn = new SqliteConnection($"Data Source={tep};Pooling=False");
        cn.Open();
        using var cmd = cn.CreateCommand();
        cmd.CommandText = sql;
        return cmd.ExecuteScalar();
    }
    private void Luu(bool thayBangCu)
    {
        var ghiChu = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase) { ["100"] = "ghi chú mới" };
        Module_HoTroLuuDataTheoNamCu.SaoChepBangVaDuLieuChuanXac(Nguon, Dich, new[] { BANG }, thayBangCu,
            (cn, tran) => Module_HoTroLuuDataTheoNamCu.GhiCotGhiChu(cn, tran, BANG, ghiChu));
    }
    private void TaoNguon() => Chay(Nguon, $"CREATE TABLE {BANG}(ID INTEGER PRIMARY KEY, SoHieu TEXT, Thang_1 TEXT);" +
        $"INSERT INTO {BANG} VALUES (1, '{Module_BaoMatAES.MaHoa("100")}', 'moi'), (2, '{Module_BaoMatAES.MaHoa("200")}', 'moi');");

    [Fact]
    public void TepMoi_CoDuDuLieuVaGhiChu_KhongDungNguon()
    {
        TaoNguon();
        Luu(thayBangCu: false);
        Assert.Equal(2L, Chay(Dich, $"SELECT COUNT(*) FROM {BANG}"));
        Assert.Equal("ghi chú mới", Chay(Dich, $"SELECT GhiChu FROM {BANG} WHERE ID = 1"));
        Assert.Equal(DBNull.Value, Chay(Dich, $"SELECT GhiChu FROM {BANG} WHERE ID = 2"));
        Assert.Equal(0L, Chay(Nguon, $"SELECT COUNT(*) FROM pragma_table_info('{BANG}') WHERE name = 'GhiChu'"));
    }

    [Fact]
    public void GhiChuLoi_TepCuGiuNguyen()
    {
        TaoNguon();
        // Trigger được chép theo bảng => bước ghi Ghi chú chắc chắn lỗi
        Chay(Nguon, $"CREATE TRIGGER chan BEFORE UPDATE ON {BANG} BEGIN SELECT RAISE(ABORT, 'lỗi thử'); END;");
        Chay(Dich, $"CREATE TABLE {BANG}(ID INTEGER PRIMARY KEY, SoHieu TEXT, Thang_1 TEXT, GhiChu TEXT); INSERT INTO {BANG} VALUES (9, 'x', 'cu', 'ghi chú cũ');");
        Assert.Throws<SqliteException>(() => Luu(thayBangCu: true));
        Assert.Equal(1L, Chay(Dich, $"SELECT COUNT(*) FROM {BANG}"));
        Assert.Equal("ghi chú cũ", Chay(Dich, $"SELECT GhiChu FROM {BANG} WHERE ID = 9 AND Thang_1 = 'cu'"));
    }

    [Fact]
    public void DoiTenBangCuThatBai_TepConDuLieu_KhongBiXoa()
    {
        string thuMucLichSu = Module_DanduongGPS.ThuMucLichSuThiDua;
        Directory.CreateDirectory(thuMucLichSu);
        string tep = Path.Combine(thuMucLichSu, "ThiDua_CBCS_Nam1901.db");
        try
        {
            // Bảng tên cũ còn dữ liệu; một VIEW chiếm tên mới => ALTER TABLE ... RENAME thất bại (âm thầm, như khi tệp bị khóa)
            Chay(tep, $"CREATE TABLE ThiDuaThang(ID INTEGER PRIMARY KEY, Thang_1 TEXT); INSERT INTO ThiDuaThang VALUES (1, 'L1');" +
                      $"CREATE VIEW {BANG} AS SELECT 1 AS x WHERE 0;");
            Assert.False(Module_HoTroLuuDataTheoNamCu.XoaTepLichSuNeuRong(tep));
            Assert.True(File.Exists(tep));
            Assert.Equal(1L, Chay(tep, "SELECT COUNT(*) FROM ThiDuaThang"));
        }
        finally
        {
            SqliteConnection.ClearAllPools();
            if (File.Exists(tep)) File.Delete(tep);
        }
    }

    [Fact]
    public void TepRong_ThatSuBiXoa()
    {
        string thuMucLichSu = Module_DanduongGPS.ThuMucLichSuThiDua;
        Directory.CreateDirectory(thuMucLichSu);
        string tep = Path.Combine(thuMucLichSu, "ThiDua_CBCS_Nam1902.db");
        try
        {
            Chay(tep, "CREATE TABLE ThiDuaThang(ID INTEGER PRIMARY KEY, Thang_1 TEXT);");
            Assert.True(Module_HoTroLuuDataTheoNamCu.XoaTepLichSuNeuRong(tep));
            Assert.False(File.Exists(tep));
        }
        finally
        {
            SqliteConnection.ClearAllPools();
            if (File.Exists(tep)) File.Delete(tep);
        }
    }
}
