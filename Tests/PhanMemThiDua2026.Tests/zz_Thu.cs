using Xunit;
using Xunit.Abstractions;
namespace PhanMemThiDua2026.Tests;
public class ZzThu(ITestOutputHelper o)
{
    [Fact] public void Doc()
    {
        foreach (var f in Directory.GetFiles(@"E:\PhanMemThiDua2026", "DanhSach_TongHop*.xlsx"))
        {
            var sw = System.Diagnostics.Stopwatch.StartNew();
            try
            {
                var ds = Module_NapKetQuaTuDonVi.DocExcel(f);
                o.WriteLine($"{Path.GetFileName(f)}: {ds.Count} dòng, {sw.ElapsedMilliseconds}ms; mẫu SH={ds.FirstOrDefault()?.SoHieu} PL={ds.FirstOrDefault()?.PhanLoai} HT={ds.FirstOrDefault()?.HoTen}");
                o.WriteLine("  PL khác nhau: " + string.Join(" | ", ds.Select(x => x.PhanLoai).Distinct().Take(10)));
            }
            catch (Exception ex) { o.WriteLine($"{Path.GetFileName(f)}: LỖI {sw.ElapsedMilliseconds}ms {ex.Message}"); }
            using var wb = new ClosedXML.Excel.XLWorkbook(f);
            foreach (var ws in wb.Worksheets)
            {
                o.WriteLine($"  sheet {ws.Name} rows={ws.LastRowUsed()?.RowNumber()} cols={ws.LastColumnUsed()?.ColumnNumber()}");
                for (int r = 1; r <= 3; r++) o.WriteLine("    " + string.Join(" ; ", ws.Row(r).Cells(1, Math.Min(16, ws.LastColumnUsed()?.ColumnNumber() ?? 1)).Select(c => c.GetString().Length > 20 ? c.GetString()[..20] : c.GetString())));
            }
        }
    }
}
