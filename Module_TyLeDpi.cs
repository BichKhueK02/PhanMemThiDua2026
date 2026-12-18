// TÓM TẮT MODULE Module_TyLeDpi (tự sinh bằng công cụ quét Roslyn E:\25. TomTatModule, không sửa tay, chạy lại công cụ để cập nhật)
// Khai báo: Module_TyLeDpi (static class), Module_KhoiDongTrangChu (static class)
// Được dùng ở 6 tệp: 5 module, 1 tệp khác.
//    Các module gọi: Module_BieuTuong, Module_GiaoDien_3_8_ThiDua_KetQuaTuan, Module_GiaoDien_6_7_CaiDat_LichXet,
//       Module_GiaoDien_6_8_CaiDat_TyLeQuyDinhE29, Module_GiaoDien_6_9_CaiDat_TyLeBanChiHuy
//    Tệp khác gọi: Program
//
// 1. Lớp BanChup được dùng ở 5 tệp:
//    - Module_BieuTuong, trong hàm: ApDung
//    - Module_GiaoDien_3_8_ThiDua_KetQuaTuan, trong hàm: ApDung
//    - Module_GiaoDien_6_7_CaiDat_LichXet, trong hàm: ApDung
//    - Module_GiaoDien_6_8_CaiDat_TyLeQuyDinhE29, trong hàm: ApDung
//    - Module_GiaoDien_6_9_CaiDat_TyLeBanChiHuy, trong hàm: ApDung
//
// 2. Hàm Chup được gọi ở 5 tệp:
//    - Module_BieuTuong, trong hàm: ApDung
//    - Module_GiaoDien_3_8_ThiDua_KetQuaTuan, trong hàm: ApDung
//    - Module_GiaoDien_6_7_CaiDat_LichXet, trong hàm: ApDung
//    - Module_GiaoDien_6_8_CaiDat_TyLeQuyDinhE29, trong hàm: ApDung
//    - Module_GiaoDien_6_9_CaiDat_TyLeBanChiHuy, trong hàm: ApDung
//
// 3. Hàm HieuChinh được gọi ở 5 tệp:
//    - Module_BieuTuong, trong hàm: ApDung
//    - Module_GiaoDien_3_8_ThiDua_KetQuaTuan, trong hàm: ApDung
//    - Module_GiaoDien_6_7_CaiDat_LichXet, trong hàm: ApDung
//    - Module_GiaoDien_6_8_CaiDat_TyLeQuyDinhE29, trong hàm: ApDung
//    - Module_GiaoDien_6_9_CaiDat_TyLeBanChiHuy, trong hàm: ApDung
//
// 4. Hàm Module_KhoiDongTrangChu.KiemTraVaCanhBaoTyLeManHinh được gọi ở 1 tệp:
//    - Program, trong hàm: Main
// HẾT TÓM TẮT MODULE Module_TyLeDpi
// Tệp gộp (2026-11-30) từ 2 module: Module_TyLeDpi, Module_KhoiDongTrangChu. Mỗi phần sau phần đầu bắt đầu bằng dòng "═══ Phần gộp từ ...".
using System.Diagnostics;
using Krypton.Toolkit;
namespace PhanMemThiDua2026
{
    /// <summary>
    /// Hiệu chỉnh DPI cho các giá trị kích thước mà module giao diện web đặt bằng px CỐ ĐỊNH (chưa nhân tỷ lệ màn hình).
    /// Vấn đề: Windows co giãn mọi kích thước trong Designer ở cuối InitializeComponent (125% => x1,25); module giao diện chạy SAU đó
    /// và đặt lại vd. "cao nút tối đa 32", "hàng 48" theo px 100% => trên máy 125%/150% chữ to lên nhưng nút/hàng vẫn 32/48 px: chữ bị cắt.
    /// Cách làm (không phải sửa từng module):
    ///  1) Chup(f): ngay sau InitializeComponent (trước module giao diện) chụp kích thước nút, Min/MaxSize, hàng/cột Absolute của
    ///     TableLayoutPanel, chiều cao dòng/tiêu đề lưới, ClientSize của form.
    ///  2) HieuChinh(f, chup) lúc Load: giá trị nào KHÁC bản chụp => do module đặt bằng px 100% => nhân tỷ lệ DPI.
    ///     Giá trị không đổi (đã được Windows co giãn) giữ nguyên => không nhân 2 lần. Ở 100% (96 DPI) không làm gì.
    /// Chỉ dùng cho form có module KHÔNG tự nhân DPI (danh sách trong Module_BieuTuongNut), hoặc module tự gọi Chup/HieuChinh
    /// quanh phần đặt px 100% của mình (3_8, 6_7, 6_8, 6_9: form gọi module trước Module_BieuTuongNut / module còn thêm phần đã nhân DPI).
    /// </summary>
    internal static class Module_TyLeDpi
    {
        internal sealed class BanChup
        {
            public readonly Dictionary<TableLayoutPanel, (List<(SizeType, float)> Hang, List<(SizeType, float)> Cot)> Bang = new();
            public readonly Dictionary<Control, (Size Co, Size Min, Size Max)> Nut = new();
            public readonly Dictionary<DataGridView, (int Dong, int TieuDe)> Luoi = new();
            public readonly Dictionary<SplitContainer, int> Chia = new();
            public readonly Dictionary<Control, (Size Min, Size Max)> Nhan = new();   // nhãn: module hay đặt MaximumSize (vd. 460,0) để ngắt dòng
            public Size ClientSize;
        }
        public static BanChup Chup(Form f)
        {
            var c = new BanChup { ClientSize = f.ClientSize };
            void Duyet(Control goc)
            {
                foreach (Control x in goc.Controls)
                {
                    switch (x)
                    {
                        case TableLayoutPanel t:
                            c.Bang[t] = (t.RowStyles.Cast<RowStyle>().Select(r => (r.SizeType, r.Height)).ToList(),
                                         t.ColumnStyles.Cast<ColumnStyle>().Select(r => (r.SizeType, r.Width)).ToList());
                            break;
                        case KryptonButton or ButtonBase:
                            c.Nut[x] = (x.Size, x.MinimumSize, x.MaximumSize);
                            break;
                        case DataGridView d:
                            c.Luoi[d] = (d.RowTemplate.Height, d.ColumnHeadersHeight);
                            break;
                        case SplitContainer sc:
                            c.Chia[sc] = sc.SplitterDistance;
                            break;
                        case Label or KryptonLabel:
                            c.Nhan[x] = (x.MinimumSize, x.MaximumSize);
                            break;
                    }
                    if (x.HasChildren) Duyet(x);
                }
            }
            Duyet(f);
            return c;
        }
        /// <summary>CHỈ để kiểm thử trên máy 100%: giả lập tỷ lệ DPI (null = dùng DPI thật).</summary>
        internal static float? TyLeGiaLap;
        public static void HieuChinh(Form f, BanChup c)
        {
            float k = TyLeGiaLap ?? f.DeviceDpi / 96f;
            if (k < 1.05f) return;                       // 100%: không cần
            Module_TamDungBoCuc.ChayKhongDanTrang(f, () => NhanTheoTyLe(f, c, k));
        }
        private static void NhanTheoTyLe(Form f, BanChup c, float k)
        {
            int S(int v) => v <= 0 ? v : (int)Math.Round(v * k);
            float SF(float v) => v * k;
            f.SuspendLayout();
            try
            {
                // Form tự đặt cỡ cửa sổ bằng px 100% (vd. hộp thoại 760x560)
                if (f.TopLevel && f.ClientSize != c.ClientSize && f.WindowState == FormWindowState.Normal)
                {
                    var wa = Screen.FromControl(f).WorkingArea;
                    f.ClientSize = new Size(Math.Min(S(f.ClientSize.Width), wa.Width - 40), Math.Min(S(f.ClientSize.Height), wa.Height - 60));
                }
                foreach (var (t, (hangCu, cotCu)) in c.Bang)
                {
                    if (t.IsDisposed) continue;
                    t.SuspendLayout();
                    try
                    {
                        bool hangMoi = t.RowStyles.Count != hangCu.Count;   // module dựng lại toàn bộ kiểu hàng => mọi Absolute là px 100%
                        for (int i = 0; i < t.RowStyles.Count; i++)
                        {
                            var r = t.RowStyles[i];
                            if (r.SizeType != SizeType.Absolute) continue;
                            if (hangMoi || hangCu[i].Item1 != SizeType.Absolute || Math.Abs(hangCu[i].Item2 - r.Height) > 0.5f) r.Height = SF(r.Height);
                        }
                        bool cotMoi = t.ColumnStyles.Count != cotCu.Count;
                        for (int i = 0; i < t.ColumnStyles.Count; i++)
                        {
                            var col = t.ColumnStyles[i];
                            if (col.SizeType != SizeType.Absolute) continue;
                            if (cotMoi || cotCu[i].Item1 != SizeType.Absolute || Math.Abs(cotCu[i].Item2 - col.Width) > 0.5f) col.Width = SF(col.Width);
                        }
                    }
                    finally { t.ResumeLayout(false); }
                }
                foreach (var (x, (co, min, max)) in c.Nut)
                {
                    if (x.IsDisposed) continue;
                    if (x.MinimumSize != min) x.MinimumSize = new Size(S(x.MinimumSize.Width), S(x.MinimumSize.Height));
                    if (x.MaximumSize != max) x.MaximumSize = new Size(S(x.MaximumSize.Width), S(x.MaximumSize.Height));
                    if (x.Dock == DockStyle.None && !x.AutoSize)   // AutoSize: tự co theo chữ (đã đúng DPI) => không nhân
                    {
                        bool keoNgang = (x.Anchor & (AnchorStyles.Left | AnchorStyles.Right)) == (AnchorStyles.Left | AnchorStyles.Right);
                        bool keoDoc = (x.Anchor & (AnchorStyles.Top | AnchorStyles.Bottom)) == (AnchorStyles.Top | AnchorStyles.Bottom);
                        int w = x.Width, h = x.Height;
                        if (!keoNgang && w != co.Width) w = S(w);
                        if (!keoDoc && h != co.Height) h = S(h);
                        if (w != x.Width || h != x.Height) x.Size = new Size(w, h);
                    }
                }
                // Chiều cao hàng thẻ phía trên (khung chia NGANG, Panel1 cố định) do module đặt bằng px 100%.
                // Khung chia DỌC thường được tính từ bề rộng thật (đã đúng px) => không nhân.
                foreach (var (sc, cu) in c.Chia)
                {
                    if (sc.IsDisposed || sc.Orientation != Orientation.Horizontal || sc.SplitterDistance == cu) continue;
                    try { sc.SplitterDistance = Math.Min(S(sc.SplitterDistance), Math.Max(sc.Panel1MinSize, sc.Height - sc.Panel2MinSize - sc.SplitterWidth)); }
                    catch (ArgumentException) { }
                }
                // Nhãn: chỉ Min/MaxSize (bề rộng ngắt dòng). Size của nhãn AutoSize tự theo chữ nên không đụng.
                foreach (var (x, (min, max)) in c.Nhan)
                {
                    if (x.IsDisposed) continue;
                    if (x.MinimumSize != min) x.MinimumSize = new Size(S(x.MinimumSize.Width), S(x.MinimumSize.Height));
                    if (x.MaximumSize != max) x.MaximumSize = new Size(S(x.MaximumSize.Width), S(x.MaximumSize.Height));
                }
                foreach (var (d, (dong, tieuDe)) in c.Luoi)
                {
                    if (d.IsDisposed) continue;
                    if (d.RowTemplate.Height != dong) d.RowTemplate.Height = S(d.RowTemplate.Height);
                    if (d.ColumnHeadersHeight != tieuDe && d.ColumnHeadersHeightSizeMode != DataGridViewColumnHeadersHeightSizeMode.AutoSize)
                        d.ColumnHeadersHeight = S(d.ColumnHeadersHeight);
                }
            }
            catch (Exception ex) { Debug.WriteLine("[TyLeDpi] " + f.GetType().Name + ": " + ex.Message); }
            finally { f.ResumeLayout(true); }
        }
    }
}

// ════════════════════ Phần gộp từ Module_KhoiDongTrangChu.cs (2026-11-30) ════════════════════
namespace PhanMemThiDua2026
{
    /// <summary>
    /// Bản rút gọn: chỉ giữ việc cảnh báo tỷ lệ màn hình (Program gọi).
    /// Phần PreloadKhungChinh/GetKhungChinh cũ đã bỏ vì không còn dùng (việc nạp trước Form1_5_HeThong_KhungChinh do Module_GiaoDien_1_5_HeThong_KhungChinh đảm nhiệm)
    /// và còn gọi BeginInvoke khi form chưa có handle nên sẽ lỗi nếu bị gọi.
    /// </summary>
    internal static class Module_KhoiDongTrangChu
    {
        public static void KiemTraVaCanhBaoTyLeManHinh()
        {
            try
            {
                float dpiX;
                // Lấy DPI thực tế của màn hình chính
                using (Graphics graphics = Graphics.FromHwnd(IntPtr.Zero))
                {
                    dpiX = graphics.DpiX;
                }
                float scalePercentage = (dpiX / 96f) * 100f; // 100% = 96 DPI
                // 17/12: giao diện đã tự co giãn theo DPI và tự cuộn khi thiếu chỗ => 150% trên màn 1920x1080 vẫn đủ (1280x720 điểm).
                // Chỉ cảnh báo khi vùng làm việc QUY VỀ 100% quá chật (vd. laptop 1366x768 để 150% => ~910x480), không cảnh báo theo % đơn thuần.
                var vung = Screen.PrimaryScreen?.WorkingArea ?? Rectangle.Empty;
                float k = dpiX / 96f;
                int rongLogic = (int)(vung.Width / k), caoLogic = (int)(vung.Height / k);
                if (vung.Width > 0 && (rongLogic < RongLogicToiThieu || caoLogic < CaoLogicToiThieu))
                {
                    MessageBox.Show(
                        $"Màn hình chính đang ở tỷ lệ hiển thị (Scale) {Math.Round(scalePercentage)}% nên vùng hiển thị chỉ còn tương đương {rongLogic} x {caoLogic} điểm ở mức 100%.\n\n" +
                        "Phần mềm vẫn dùng được (các trang sẽ có thanh cuộn), nhưng hiển thị sẽ chật.\n\n" +
                        "Khuyến nghị: Nhấn chuột phải vào màn hình Desktop -> Chọn 'Display settings' -> Giảm mục 'Scale' xuống một mức (vd. 125% hoặc 100%) để có trải nghiệm tốt nhất.",
                        "Cảnh báo tỷ lệ màn hình",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Lỗi kiểm tra DPI màn hình: " + ex.Message);
            }
        }
        // Vùng làm việc tối thiểu (điểm ở 100%) để trang chính không phải cuộn quá nhiều: 1366x768 ở 125% (~1092x582) vẫn đạt.
        private const int RongLogicToiThieu = 960, CaoLogicToiThieu = 540;
    }
}
