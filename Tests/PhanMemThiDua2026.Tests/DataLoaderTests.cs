using Microsoft.Data.Sqlite;
using Xunit;
namespace PhanMemThiDua2026.Tests;
/// <summary>Thứ tự danh sách do Module_NapDanhSach.Doc trả về: bộ đệm và trang Phân loại dùng thẳng, không sắp lại.</summary>
public class DataLoaderTests
{
    [Fact]
    public void Doc_SapTheoSttRoiId_ChiuDuocDuLieuBan()
    {
        using var cn = new SqliteConnection("Data Source=:memory:");
        cn.Open();
        using var cmd = cn.CreateCommand();
        cmd.CommandText = "CREATE TABLE T(ID INTEGER PRIMARY KEY, STT, DonVi TEXT);" +
            "INSERT INTO T VALUES (1, 10, 'A'), (2, 2, 'B'), (3, '1', 'C'), (4, 2, 'A'), (5, NULL, 'A'), (6, 'abc', 'B'), (7, ' 3 ', 'B');";
        cmd.ExecuteNonQuery();
        var dt = Module_NapDanhSach.Doc(cn, "T", Array.Empty<string>(), s => s);
        // STT rỗng/không phải số coi như 0 (đứng đầu); trùng STT thì theo ID; so theo số chứ không theo chữ
        Assert.Equal(new long[] { 5, 6, 3, 2, 4, 7, 1 }, dt.Rows.Cast<System.Data.DataRow>().Select(r => (long)r["ID"]));
        var ban = dt.Copy();
        ban.Rows[0]["DonVi"] = "đã sửa";
        Assert.Equal("A", dt.Rows[0]["DonVi"]);   // sửa bản sao không đụng bộ đệm
    }
}
