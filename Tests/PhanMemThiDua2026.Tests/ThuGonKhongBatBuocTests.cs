using Microsoft.Data.Sqlite;
using PhanMemThiDua2026;
using Xunit;
namespace PhanMemThiDua2026.Tests;
/// <summary>
/// Module_HeThong.ThuGonKhongBatBuoc: VACUUM sau khi đã Commit chỉ là bước tùy chọn,
/// lỗi không được ném ra ngoài (trước đây làm việc xóa/nạp đã lưu bị báo là thất bại). Chỉ dùng tệp tạm.
/// </summary>
public sealed class ThuGonKhongBatBuocTests : IDisposable
{
    private readonly string _thuMuc = Path.Combine(Path.GetTempPath(), "PMTD_Test_" + Guid.NewGuid().ToString("N"));
    public ThuGonKhongBatBuocTests() => Directory.CreateDirectory(_thuMuc);
    public void Dispose()
    {
        SqliteConnection.ClearAllPools();
        try { Directory.Delete(_thuMuc, true); } catch (IOException) { } catch (UnauthorizedAccessException) { }
    }
    private SqliteConnection TaoCSDLCoRac()
    {
        var cn = Module_KetNoiCSDL.MoKetNoi(Path.Combine(_thuMuc, "a.db"), pooling: false);
        using var cmd = cn.CreateCommand();
        cmd.CommandText = "CREATE TABLE T (ID INTEGER PRIMARY KEY, V TEXT);" +
                          "WITH RECURSIVE n(i) AS (SELECT 1 UNION ALL SELECT i+1 FROM n WHERE i < 2000) " +
                          "INSERT INTO T (V) SELECT hex(randomblob(200)) FROM n;" +
                          "DELETE FROM T;";
        cmd.ExecuteNonQuery();
        return cn;
    }
    private static long SoTrangTrong(SqliteConnection cn)
    {
        using var cmd = cn.CreateCommand();
        cmd.CommandText = "PRAGMA freelist_count;";
        return Convert.ToInt64(cmd.ExecuteScalar());
    }
    [Fact]
    public void BinhThuong_ThuGonDuoc()
    {
        using var cn = TaoCSDLCoRac();
        Assert.True(SoTrangTrong(cn) > 0);
        Assert.True(Module_HeThong.ThuGonKhongBatBuoc(cn, "test"));
        Assert.Equal(0, SoTrangTrong(cn));
    }
    [Fact]
    public void VacuumLoi_KhongNemLoi_DuLieuGiuNguyen()
    {
        using var cn = TaoCSDLCoRac();
        using (var cmd = cn.CreateCommand()) { cmd.CommandText = "INSERT INTO T (V) VALUES ('giu');"; cmd.ExecuteNonQuery(); }
        // VACUUM không chạy được trong giao dịch đang mở => SQLite báo lỗi ngay; hàm phải nuốt lỗi và trả false
        using var tran = cn.BeginTransaction();
        Assert.False(Module_HeThong.ThuGonKhongBatBuoc(cn, "test"));
        tran.Rollback();
        using var dem = cn.CreateCommand();
        dem.CommandText = "SELECT COUNT(*) FROM T WHERE V = 'giu';";
        Assert.Equal(1L, Convert.ToInt64(dem.ExecuteScalar()));
    }
}
