using System.Drawing;
using System.Runtime.ExceptionServices;
using System.Windows.Forms;
using Xunit;
namespace PhanMemThiDua2026.Tests;
/// <summary>Ô thông tin CSDL (Chuyển giao dữ liệu) nạp RTF một lần: chữ, màu, kiểu chữ phải y hệt cách nối từng đoạn trước đây.</summary>
public class ThongTinCSDLRtfTests
{
    private static void ChaySTA(Action viec)
    {
        ExceptionDispatchInfo? loi = null;
        var t = new Thread(() => { try { viec(); } catch (Exception ex) { loi = ExceptionDispatchInfo.Capture(ex); } });
        t.SetApartmentState(ApartmentState.STA);
        t.Start();
        t.Join();
        loi?.Throw();
    }
    private static RichTextBox TaoO()
    {
        var o = new RichTextBox { Font = new Font("Segoe UI", 12F, FontStyle.Italic), Size = new Size(751, 402) };
        _ = o.Handle;
        return o;
    }
    private static List<string> DocTungKyTu(RichTextBox o)
    {
        var kq = new List<string>();
        string chu = o.Text;
        for (int i = 0; i < chu.Length; i++)
        {
            if (chu[i] == '\n') { kq.Add("xuống dòng"); continue; }
            o.Select(i, 1);
            kq.Add($"{chu[i]} {o.SelectionColor.ToArgb():X8} {o.SelectionFont?.Style} {o.SelectionFont?.SizeInPoints}");
        }
        return kq;
    }
    [Fact]
    public void TaoRtf_GiongCachNoiTungDoan() => ChaySTA(() =>
    {
        var doan = new List<(string Chu, Color Mau, bool Dam)>
        {
            ("❌ THÔNG TIN PHÂN VÙNG CSDL\n", Color.FromArgb(0, 51, 153), true),
            ("----------\n", Color.DarkGray, false),
            ("  • Đường dẫn tệp     : ", Color.Black, true),
            ("C:\\Thư mục {thử}\\csdl1.db\n", Color.DimGray, false),
            ("   [01] ", Color.DimGray, false),
            ("ThiDuaThang_CBCS", Color.Black, true),
            (" ➜ Sẵn sàng xuất bản\n", Color.MediumSeaGreen, false)
        };
        using var cu = TaoO();
        using var dam = new Font(cu.Font, FontStyle.Bold);
        foreach (var (chu, mau, d) in doan)
        {
            cu.SelectionStart = cu.TextLength;
            cu.SelectionLength = 0;
            cu.SelectionColor = mau;
            cu.SelectionFont = d ? dam : cu.Font;
            cu.AppendText(chu);
        }
        using var moi = TaoO();
        moi.Rtf = Module_ChuyenGiaoDuLieu.TaoRtf(moi.Font, doan);
        Assert.Equal(cu.Text, moi.Text);
        moi.Select(moi.Text.IndexOf("ThiDuaThang_CBCS", StringComparison.Ordinal), 16);
        Assert.Equal("Segoe UI", moi.SelectionFont?.Name);
        Assert.Equal(DocTungKyTu(cu), DocTungKyTu(moi));
        // Nội dung nạp sau đó bằng Clear + AppendText (mục "Chọn tất cả") phải ra cùng kiểu chữ như trước
        foreach (var o in new[] { cu, moi })
        {
            o.SelectionStart = 0;
            o.SelectionLength = 0;
            o.Clear();
            o.SelectionColor = Color.Navy;
            o.AppendText("Tên tài khoản: ");
        }
        Assert.Equal(DocTungKyTu(cu), DocTungKyTu(moi));
    });
    [Fact]
    public void InThongTin_NhieuBang_DuMoiBang() => ChaySTA(() =>
    {
        using var o = TaoO();
        var bang = Enumerable.Range(1, 300).Select(i => "Bang_" + i).ToList();
        Module_ChuyenGiaoDuLieu.InThongTinDatabaseLenRichTextBox(o, @"C:\a\csdl3.db", bang, new List<string> { "Integrity Check: ok" });
        Assert.Contains("(300 BẢNG DỮ LIỆU)", o.Text);
        Assert.Contains("[01] Bang_1 ➜ Sẵn sàng xuất bản\n", o.Text);
        Assert.Contains("[300] Bang_300 ➜ Sẵn sàng xuất bản", o.Text);
        Module_ChuyenGiaoDuLieu.InThongTinDatabaseLenRichTextBox(o, @"C:\a\csdl3.db", @"Tệp {hỏng} \ không mở được");
        Assert.Contains(@"Tệp {hỏng} \ không mở được", o.Text);
        Assert.Contains(@"C:\a\csdl3.db", o.Text);
    });
}
