// Tệp gộp (2026-11-30) từ 4 module: Module_GiaoDienForm12Web, Module_TabWeb, Module_ComboWebF12, Module_BieuTuongForm12. Mỗi phần sau phần đầu bắt đầu bằng dòng "═══ Phần gộp từ ...".
using Krypton.Toolkit;
using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.ComponentModel;
using Color = System.Drawing.Color;
using Font = System.Drawing.Font;
using System.Drawing.Imaging;
namespace PhanMemThiDua2026
{
    /// <summary>
    /// Giao diện kiểu web cho Form12 (Cài đặt) - CHỈ trình bày, không đụng logic / Designer.
    /// Dùng đúng 1 dòng ở cuối constructor của Form12:   GiaoDienForm12Web.ApDung(this);
    ///
    /// Gồm:
    ///  1) Thanh tab kiểu web cho 4 tab (chữ xanh đậm + gạch chân khi chọn, chữ xám khi không chọn, hover, đường kẻ nền)
    ///     - Tab thật (tabControl1) vẫn giữ nguyên: mọi sự kiện SelectedIndexChanged cũ (nạp Form33, nhúng Form cấu hình...) vẫn chạy.
    ///     - Phần vẽ là lớp Module_TabWeb ở cuối tệp này (dùng lại được cho TabControl khác).
    ///  2) Nền trang tab phẳng, nhãn/ô chọn/nút theo bảng màu hiện đại.
    /// Mỗi phần có try/catch riêng: một phần lỗi không làm hỏng phần còn lại (log: Debug output).
    /// </summary>
    internal static class Module_GiaoDienForm12Web
    {
        // ===== Bảng màu =====
        private static readonly Color MauNen = Color.FromArgb(250, 250, 252);
        private static readonly Color MauChu = Color.FromArgb(55, 65, 81);
        private static readonly Color MauChuTieuDe = Color.FromArgb(31, 41, 55);
        private static readonly Color MauXanh = Color.FromArgb(59, 111, 240);
        private static readonly Color MauXanhDam = Color.FromArgb(43, 88, 214);
        private static readonly Color MauXanhNhat = Color.FromArgb(238, 242, 255);
        private static readonly Color MauXanhHover = Color.FromArgb(224, 231, 255);
        private static readonly Color MauXanhNhan = Color.FromArgb(199, 210, 254);
        private static readonly Color MauVien = Color.FromArgb(199, 210, 254);
        private static readonly Color MauChuXanhDam = Color.FromArgb(55, 48, 163);
        private const float BanKinhNut = 8f;
        private static readonly Dictionary<(string, float, FontStyle), Font> _fonts = new();
        private static Font LayFont(string ten, float co, FontStyle kieu)
        {
            lock (_fonts)
            {
                var k = (ten, co, kieu);
                if (!_fonts.TryGetValue(k, out var f))
                    _fonts[k] = f = new Font(ten, co, kieu, GraphicsUnit.Point);
                return f;
            }
        }
        public static void ApDung(Form? f)
        {
            if (f == null) return;
            Chay("thanh tab", () => DungThanhTab(f));
            Chay("nen trang", () => ChinhNenCacTrang(f));
            Chay("khung", () => ChinhKhung(f));
            Chay("nhan", () => ChinhNhan(f));
            Chay("nut", () => ChinhNut(f));
            Chay("le o nhap", () => GiuLeDocONhap(f));
        }
        // ------------------------------------------------------------------
        //  Ô nhập KryptonTextBox bị LỆCH XUỐNG so với nhãn khi màn hình ≠ 100% (vd 125%):
        //  lúc tự co giãn DPI trong InitializeComponent, WinForms nhân lề TRÊN/DƯỚI của KryptonTextBox
        //  lặp lại mỗi lần một khung con ResumeLayout (2 -> 3 -> 4 -> 5 -> 7 -> 9 -> 12 ... -> 21),
        //  còn lề trái/phải giữ nguyên. Lề trên+dưới quá lớn => TableLayoutPanel không căn giữa được,
        //  đẩy ô xuống và cắt viền đáy. Nhãn vẫn đúng giữa hàng nên trông như "nhãn bị lệch".
        //  Sửa: đặt lề trên/dưới bằng lề trái (Designer của Form12 đều là Padding(2) đồng đều),
        //  và canh lại nếu lề bị nhân tiếp (đổi màn hình khác DPI).
        // ------------------------------------------------------------------
        private static void GiuLeDocONhap(Form f)
        {
            foreach (var tb in LayTatCa<KryptonTextBox>(f))
            {
                SuaLeDoc(tb);
                tb.MarginChanged += (s, e) => { if (s is KryptonTextBox t) SuaLeDoc(t); };
            }
        }
        private static void SuaLeDoc(KryptonTextBox tb)
        {
            var m = tb.Margin;
            if (m.Top == m.Left && m.Bottom == m.Left) return;   // cũng chặn vòng lặp khi chính ta đặt lại
            tb.Margin = new Padding(m.Left, m.Left, m.Right, m.Left);
        }
        private static void Chay(string ten, Action a)
        {
            try { a(); }
            catch (Exception ex) { Debug.WriteLine("[GiaoDienForm12Web] " + ten + ": " + ex.Message); }
        }
        private static T? Tim<T>(Control goc, string ten) where T : Control
            => goc.Controls.Find(ten, true).OfType<T>().FirstOrDefault();
        // ------------------------------------------------------------------
        //  1) THANH TAB KIỂU WEB
        // ------------------------------------------------------------------
        private static void DungThanhTab(Form f)
        {
            var tc = Tim<TabControl>(f, "tabControl1");
            if (tc == null) return;
            // Vẽ lại ngay chính TabControl (xem lớp Module_TabWeb bên dưới): giữ nguyên bố cục, sự kiện, TabPages
            Module_TabWeb.ApDung(tc, MauNen);
        }
        // ------------------------------------------------------------------
        //  2) NỀN TRANG + KHUNG + NHÃN + NÚT
        // ------------------------------------------------------------------
        private static void ChinhNenCacTrang(Form f)
        {
            var tc = Tim<TabControl>(f, "tabControl1");
            if (tc == null) return;
            foreach (TabPage p in tc.TabPages)
            {
                p.UseVisualStyleBackColor = false;
                p.BackColor = MauNen;
                p.ForeColor = MauChu;
                if (p.Padding.All == 0 || p.Padding == new Padding(2, 4, 2, 4))
                    p.Padding = new Padding(10, 10, 10, 6);
            }
        }
        private static void ChinhKhung(Form f)
        {
            string tenFont = Module_HeThong.TenFontHeThong;
            foreach (var gb in LayTatCa<GroupBox>(f))
            {
                gb.BackColor = Color.White;
                gb.ForeColor = MauChuTieuDe;
                gb.Font = LayFont(tenFont, 10.5f, FontStyle.Bold);
            }
        }
        private static void ChinhNhan(Form f)
        {
            string tenFont = Module_HeThong.TenFontHeThong;
            foreach (var lb in LayTatCa<Label>(f))
            {
                // Chỉ đổi nhãn tiêu đề trường (chữ xanh lá nghiêng); nhãn thông báo/phiên bản... giữ nguyên
                if (lb.ForeColor.ToArgb() != Color.Green.ToArgb()) continue;
                lb.ForeColor = MauChu;
                lb.Font = LayFont(tenFont, Math.Max(9.5f, lb.Font.Size), FontStyle.Regular);
            }
            foreach (var cb in LayTatCa<CheckBox>(f))
            {
                cb.ForeColor = MauChu;
                cb.Font = LayFont(tenFont, Math.Max(9.5f, cb.Font.Size), FontStyle.Regular);
            }
        }
        private static void ChinhNut(Form f)
        {
            foreach (var b in LayTatCa<KryptonButton>(f))
            {
                bool chinh = LaNutChinh(b);
                DatKieuNut(b, chinh);
            }
        }
        // Chỉ 2 nút "Lưu thông tin" và "Lưu cấu hình" là nút chính (xanh đặc). "Sao lưu CSDL" và các nút khác: kiểu nhạt.
        private static bool LaNutChinh(KryptonButton b)
        {
            string chu = (b.Values.Text ?? "").Trim();
            if (chu.Equals("Lưu thông tin", StringComparison.OrdinalIgnoreCase)
                || chu.Equals("Lưu cấu hình", StringComparison.OrdinalIgnoreCase)) return true;
            // Dự phòng theo tên điều khiển (không tính "SaoLuu"), phòng khi nút đang đổi chữ tạm thời
            string ten = b.Name;
            if (ten.Contains("SaoLuu", StringComparison.OrdinalIgnoreCase)) return false;
            return ten.Contains("LuuThongTin", StringComparison.OrdinalIgnoreCase)
                || ten.Contains("LuuCauHinh", StringComparison.OrdinalIgnoreCase);
        }
        internal static void DatKieuNut(KryptonButton b, bool chinh)
        {
            Color nen = chinh ? MauXanh : MauXanhNhat;
            Color hover = chinh ? MauXanhDam : MauXanhHover;
            Color nhan = chinh ? Color.FromArgb(34, 70, 180) : MauXanhNhan;
            Color chu = chinh ? Color.White : MauChuXanhDam;
            Color vien = chinh ? MauXanh : MauVien;
            b.StateCommon.Back.ColorStyle = PaletteColorStyle.Solid;
            b.StateCommon.Back.Color1 = nen;
            b.StateCommon.Back.Color2 = nen;
            b.StateCommon.Border.Rounding = BanKinhNut;
            b.StateCommon.Border.Width = 1;
            b.StateCommon.Border.Color1 = vien;
            b.StateCommon.Border.Color2 = vien;
            b.StateCommon.Content.ShortText.Color1 = chu;
            b.StateCommon.Content.ShortText.Color2 = chu;
            b.OverrideDefault.Back.Color1 = nen;
            b.OverrideDefault.Back.Color2 = nen;
            b.StateTracking.Back.Color1 = hover;
            b.StateTracking.Back.Color2 = hover;
            b.StatePressed.Back.Color1 = nhan;
            b.StatePressed.Back.Color2 = nhan;
            b.StateTracking.Content.ShortText.Color1 = chu;
            b.StateTracking.Content.ShortText.Color2 = chu;
            b.StatePressed.Content.ShortText.Color1 = chu;
            b.StatePressed.Content.ShortText.Color2 = chu;
        }
        private static IEnumerable<T> LayTatCa<T>(Control goc) where T : Control
        {
            foreach (Control c in goc.Controls)
            {
                if (c is T t) yield return t;
                foreach (var con in LayTatCa<T>(c)) yield return con;
            }
        }
    }
}

// ════════════════════ Phần gộp từ Module_TabWeb.cs (2026-11-30) ════════════════════
namespace PhanMemThiDua2026
{
    /// <summary>
    /// Biến TabControl chuẩn của WinForms thành thanh tab kiểu web: chữ phẳng, tab đang chọn chữ đậm màu xanh
    /// có gạch chân, tab còn lại chữ xám (đậm lên khi rê chuột), không viền 3D. Dùng được cho BẤT KỲ TabControl nào:
    ///     Module_TabWeb.ApDung(tabControl1);
    /// Cách làm: giữ nguyên TabControl (nên SelectedIndexChanged, TabPages, nhúng form... không đổi gì) và chỉ
    /// thay phần VẼ bằng cách chặn WM_PAINT của chính nó.
    /// </summary>
    internal static class Module_TabWeb
    {
        public static readonly Color Xanh = Color.FromArgb(59, 111, 240);
        public static readonly Color ChuXam = Color.FromArgb(100, 110, 125);
        public static readonly Color ChuHover = Color.FromArgb(40, 50, 65);
        public static readonly Color DuongKe = Color.FromArgb(226, 229, 235);
        public static readonly Color NenMacDinh = Color.FromArgb(247, 248, 250);
        private static readonly ConditionalWeakTable<TabControl, TabVe> _daAp = new();
        public static void ApDung(TabControl? tc, Color? nen = null, int cao = 40)
        {
            if (tc == null || tc.IsDisposed) return;
            if (_daAp.TryGetValue(tc, out _)) return;
            Color mauNen = nen ?? NenMacDinh;
            // 1) Các trang không tự đặt Font đang KẾ THỪA font của TabControl -> chốt font hiện tại cho từng trang
            //    trước khi đổi font tab, để nội dung bên trong không bị đổi chữ theo.
            foreach (TabPage p in tc.TabPages)
            {
                p.Font = p.Font;
                p.UseVisualStyleBackColor = false;
                p.BackColor = mauNen;
            }
            // 2) Thanh tab: cao hơn, font đậm vừa (để độ rộng tab đủ chứa chữ đậm), khoảng cách ngang rộng
            tc.Appearance = TabAppearance.Normal;
            tc.SizeMode = TabSizeMode.Normal;
            tc.Multiline = false;
            var fontDam = new Font(Module_HeThong.TenFontHeThongDam, 10.5F, FontStyle.Regular, GraphicsUnit.Point);
            tc.Font = fontDam;
            tc.Padding = new Point(tc.LogicalToDeviceUnits(18), tc.LogicalToDeviceUnits(6));
            tc.ItemSize = new Size(0, tc.LogicalToDeviceUnits(cao));
            var ve = new TabVe(tc, mauNen, fontDam);
            _daAp.Add(tc, ve);
        }
        private sealed class TabVe : NativeWindow
        {
            private const int WM_PAINT = 0x000F, WM_ERASEBKGND = 0x0014, WM_SETCURSOR = 0x0020, WM_PRINTCLIENT = 0x0318;
            [StructLayout(LayoutKind.Sequential)]
            private struct PAINTSTRUCT
            {
                public IntPtr hdc; public bool fErase; public RECT rcPaint; public bool fRestore; public bool fIncUpdate;
                [MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)] public byte[] rgbReserved;
            }
            [StructLayout(LayoutKind.Sequential)]
            private struct RECT { public int Left, Top, Right, Bottom; }
            [DllImport("user32.dll")] private static extern IntPtr BeginPaint(IntPtr hWnd, out PAINTSTRUCT ps);
            [DllImport("user32.dll")] private static extern bool EndPaint(IntPtr hWnd, ref PAINTSTRUCT ps);
            [DllImport("user32.dll")] private static extern IntPtr SetCursor(IntPtr hCursor);
            private readonly TabControl _tc;
            private readonly Color _nen;
            private readonly Font _fontDam, _fontThuong;
            private int _hover = -1;
            public TabVe(TabControl tc, Color nen, Font fontDam)
            {
                _tc = tc; _nen = nen; _fontDam = fontDam;
                _fontThuong = new Font(fontDam, FontStyle.Regular);
                tc.HandleCreated += (s, e) => Gan();
                tc.HandleDestroyed += (s, e) => ReleaseHandle();
                tc.MouseMove += (s, e) => DatHover(TimTab(e.Location));
                tc.MouseLeave += (s, e) => DatHover(-1);
                tc.Disposed += (s, e) => { ReleaseHandle(); _fontDam.Dispose(); _fontThuong.Dispose(); };
                if (tc.IsHandleCreated) Gan();
            }
            private void Gan()
            {
                if (Handle != IntPtr.Zero) ReleaseHandle();
                AssignHandle(_tc.Handle);
                _tc.Invalidate();
            }
            private int TimTab(Point p)
            {
                for (int i = 0; i < _tc.TabCount; i++)
                    if (_tc.GetTabRect(i).Contains(p)) return i;
                return -1;
            }
            private void DatHover(int i)
            {
                if (i == _hover) return;
                _hover = i;
                if (_tc.IsHandleCreated && _tc.TabCount > 0)
                    _tc.Invalidate(new Rectangle(0, 0, _tc.ClientSize.Width, _tc.GetTabRect(0).Bottom + 4));
            }
            protected override void WndProc(ref Message m)
            {
                switch (m.Msg)
                {
                    case WM_ERASEBKGND:
                        m.Result = (IntPtr)1;     // không xóa nền: tự vẽ bằng bộ đệm -> không chớp
                        return;
                    case WM_PAINT:
                        {
                            if (m.WParam != IntPtr.Zero) { Ve(m.WParam); m.Result = IntPtr.Zero; return; }
                            var ps = new PAINTSTRUCT { rgbReserved = new byte[32] };
                            IntPtr hdc = BeginPaint(m.HWnd, out ps);
                            try { if (hdc != IntPtr.Zero) Ve(hdc); }
                            catch (Exception ex) { System.Diagnostics.Debug.WriteLine("[TabWeb] " + ex.Message); }
                            finally { EndPaint(m.HWnd, ref ps); }
                            m.Result = IntPtr.Zero;
                            return;
                        }
                    case WM_PRINTCLIENT:
                        Ve(m.WParam);
                        m.Result = IntPtr.Zero;
                        return;
                    case WM_SETCURSOR:
                        {
                            var p = _tc.PointToClient(Cursor.Position);
                            if (TimTab(p) >= 0)
                            {
                                SetCursor(Cursors.Hand.Handle);
                                m.Result = (IntPtr)1;
                                return;
                            }
                            break;
                        }
                }
                base.WndProc(ref m);
            }
            private void Ve(IntPtr hdc)
            {
                var rc = _tc.ClientRectangle;
                if (rc.Width <= 0 || rc.Height <= 0) return;
                using var bo = BufferedGraphicsManager.Current.Allocate(hdc, rc);
                var g = bo.Graphics;
                g.Clear(_nen);
                if (_tc.TabCount > 0)
                {
                    g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
                    int day = _tc.GetTabRect(0).Bottom;
                    using (var pen = new Pen(DuongKe, 1f))
                        g.DrawLine(pen, 0, day, rc.Width, day);
                    for (int i = 0; i < _tc.TabCount; i++)
                    {
                        var r = _tc.GetTabRect(i);
                        bool chon = i == _tc.SelectedIndex;
                        var mau = chon ? Xanh : (i == _hover ? ChuHover : ChuXam);
                        TextRenderer.DrawText(g, _tc.TabPages[i].Text, chon ? _fontDam : _fontThuong, r, mau,
                            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                            TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
                        if (chon)
                        {
                            g.SmoothingMode = SmoothingMode.AntiAlias;
                            using var br = new SolidBrush(Xanh);
                            int h = Math.Max(2, _tc.LogicalToDeviceUnits(3));
                            g.FillRectangle(br, new Rectangle(r.Left + 4, day - h + 1, Math.Max(1, r.Width - 8), h));
                        }
                    }
                }
                bo.Render(hdc);
            }
        }
    }
}

// ════════════════════ Phần gộp từ Module_ComboWebF12.cs (2026-11-30) ════════════════════
namespace PhanMemThiDua2026
{
    // =====================================================================================
    //  Ô CHỌN "KIỂU WEB" CHO Form12_CaiDat — CHỈ TRÌNH BÀY, KHÔNG ĐỔI LOGIC
    //  - ComboBox gốc vẫn còn nguyên (tên, Items, Text, SelectedIndex, sự kiện của code gốc) nhưng bị ẩn hình
    //    (Region rỗng). Một ô tự vẽ (double-buffer) nằm đè đúng vị trí/kích thước của nó => không lệch bố cục.
    //  - ComboBox kiểu DropDown (cho gõ thêm): bên trong ô có 1 TextBox không viền, đồng bộ 2 chiều với cb.Text
    //    => gõ được, không bị Windows tự bôi xanh chữ, không nhấp nháy khi rê chuột.
    //  - Danh sách sổ xuống tự vẽ, tự lật lên trên / dịch vào trong khi sát mép màn hình.
    //  Gọi 1 lần: Module_ComboWebF12.ApDung(this);
    // =====================================================================================
    internal static class Module_ComboWebF12
    {
        public static void ApDung(Control goc)
        {
            foreach (var cb in TatCa(goc).ToList())
                if (cb.GetType() == typeof(ComboBox))   // đúng ComboBox gốc, bỏ qua lớp con của control khác
                    OComboWebF12.Gan(cb);
        }
        private static IEnumerable<ComboBox> TatCa(Control goc)
        {
            foreach (Control c in goc.Controls)
            {
                if (c is ComboBox cb) yield return cb;
                foreach (var con in TatCa(c)) yield return con;
            }
        }
    }
    [DesignerCategory("Code")]
    internal sealed class OComboWebF12 : Control
    {
        private static readonly Color MauNen = Color.White;
        private static readonly Color MauNenKhoa = Color.FromArgb(246, 247, 249);
        private static readonly Color MauVien = Color.FromArgb(200, 206, 216);
        private static readonly Color MauVienHover = Color.FromArgb(140, 165, 205);
        private static readonly Color MauVienChon = Color.FromArgb(0, 120, 215);
        private static readonly Color MauVienKhoa = Color.FromArgb(222, 226, 232);
        private static readonly Color MauChu = Color.FromArgb(30, 41, 59);
        private static readonly Color MauChuKhoa = Color.FromArgb(150, 160, 175);
        private static readonly Color MauMuiTen = Color.FromArgb(100, 112, 130);
        private const float DuongKinhBo = 10f;   // bo nhẹ (bán kính 5px ở 100%)
        private readonly ComboBox _cb;
        private readonly TextBox? _tb;          // chỉ có khi cb là DropDown (cho gõ)
        private readonly List<Control> _chuoi = new List<Control>();
        private Control? _host;
        private bool _hover, _dongBoChu;
        private PopupDanhSachF12? _popup;
        private long _tDong;
        /// <param name="mauNhan">Viền khi đang chọn; bỏ trống = xanh dương mặc định.</param>
        public static void Gan(ComboBox cb, Color? mauNhan = null, Color? mauChonNen = null, Color? mauChonChu = null)
        {
            var o = new OComboWebF12(cb);
            o._mauNhan = mauNhan ?? MauVienChon;
            o._mauChonNen = mauChonNen;
            o._mauChonChu = mauChonChu;
        }
        private Color _mauNhan = MauVienChon;
        private Color? _mauChonNen, _mauChonChu;
        private OComboWebF12(ComboBox cb)
        {
            _cb = cb;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw | ControlStyles.Selectable | ControlStyles.StandardClick |
                     ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;   // góc ngoài đường bo lấy đúng nền của khung chứa
            TabStop = false;                 // phím Tab đi theo thứ tự của ComboBox gốc (xem cb.Enter, ProcessDialogKey)
            Font = cb.Font;
            Visible = false;
            if (cb.DropDownStyle == ComboBoxStyle.DropDown)
            {
                _tb = new TextBox
                {
                    BorderStyle = BorderStyle.None,
                    Font = cb.Font,
                    BackColor = MauNen,
                    ForeColor = MauChuCua(cb),
                    Text = cb.Text,
                    TabStop = false,
                };
                _tb.TextChanged += Tb_TextChanged;
                _tb.Enter += (s, e) => { Invalidate(); BeginInvoke(DatConTroCuoi); };
                _tb.Leave += (s, e) => Invalidate();
                _tb.MouseEnter += (s, e) => CapNhatHover();
                _tb.MouseLeave += (s, e) => CapNhatHover();
                _tb.KeyDown += Tb_KeyDown;
                Controls.Add(_tb);
            }
            cb.Region = new Region(Rectangle.Empty);   // ẩn hình ComboBox gốc (vẫn tồn tại + hoạt động)
            // Code gốc gọi cb.Focus() / Tab rơi vào cb (đã ẩn) => chuyển focus sang ô hiển thị
            cb.GotFocus += (s, e) =>
            {
                if (IsDisposed || !IsHandleCreated) return;
                BeginInvoke(() => { if (!IsDisposed && Visible) (_tb ?? (Control)this).Focus(); });
            };
            cb.ParentChanged += (s, e) => GanChuoi();
            cb.LocationChanged += DongBo;
            cb.SizeChanged += DongBo;
            cb.VisibleChanged += DongBo;
            cb.EnabledChanged += DongBo;
            cb.FontChanged += (s, e) => { Font = cb.Font; if (_tb != null) _tb.Font = cb.Font; DatViTriTb(); Invalidate(); };
            cb.ForeColorChanged += (s, e) => { if (_tb != null) _tb.ForeColor = MauChuCua(cb); Invalidate(); };
            cb.TextChanged += Cb_TextChanged;
            cb.SelectedIndexChanged += Cb_TextChanged;
            cb.DataSourceChanged += (s, e) => Invalidate();
            cb.Disposed += (s, e) => Dispose();
            GanChuoi();
        }
        // ---------- Bám vị trí ComboBox gốc ----------
        // Ô vẽ nằm ở khung chứa (không nằm trong TableLayoutPanel để khỏi chen vào ô lưới)
        private void GanChuoi()
        {
            foreach (var c in _chuoi) { c.LocationChanged -= DongBo; c.SizeChanged -= DongBo; c.VisibleChanged -= DongBo; }
            _chuoi.Clear();
            var p = _cb.Parent;
            while (p != null && (p is TableLayoutPanel || p is FlowLayoutPanel)) { _chuoi.Add(p); p = p.Parent; }
            if (p == null) return;
            if (_host != p)
            {
                _host?.Controls.Remove(this);
                _host = p;
                _host.Controls.Add(this);
            }
            foreach (var c in _chuoi) { c.LocationChanged += DongBo; c.SizeChanged += DongBo; c.VisibleChanged += DongBo; }
            DongBo(null, EventArgs.Empty);
        }
        private void DongBo(object? sender, EventArgs e)
        {
            if (_host == null || IsDisposed) return;
            var pt = _cb.Location;
            for (var c = _cb.Parent; c != null && c != _host; c = c.Parent) pt.Offset(c.Location);
            bool hien = _cb.Visible && _chuoi.TrueForAll(c => c.Visible);
            if (Bounds != new Rectangle(pt, _cb.Size)) SetBounds(pt.X, pt.Y, _cb.Width, _cb.Height);
            if (Enabled != _cb.Enabled)
            {
                Enabled = _cb.Enabled;
                if (_tb != null) _tb.BackColor = _cb.Enabled ? MauNen : MauNenKhoa;
                Invalidate();
            }
            if (Visible != hien) { Visible = hien; if (hien) BringToFront(); }
        }
        protected override void OnSizeChanged(EventArgs e) { base.OnSizeChanged(e); DatViTriTb(); }
        protected override void OnDpiChangedAfterParent(EventArgs e) { base.OnDpiChangedAfterParent(e); DatViTriTb(); }
        private float K => DeviceDpi / 96f;
        private int LeTrai => (int)Math.Round(9 * K);
        private int VungNut => (int)Math.Round(26 * K);
        private void DatViTriTb()
        {
            if (_tb == null) return;
            int w = Math.Max(1, Width - LeTrai - VungNut);
            _tb.SetBounds(LeTrai, Math.Max(0, (Height - _tb.Height) / 2), w, _tb.Height);
        }
        // ---------- Đồng bộ chữ 2 chiều (chỉ ô cho gõ) ----------
        private void Tb_TextChanged(object? sender, EventArgs e)
        {
            if (_dongBoChu || _tb == null) return;
            _dongBoChu = true;
            try { _cb.Text = _tb.Text; }   // kích hoạt TextChanged của code gốc
            finally { _dongBoChu = false; }
        }
        private void Cb_TextChanged(object? sender, EventArgs e)
        {
            if (_tb != null && !_dongBoChu && _tb.Text != _cb.Text)
            {
                _dongBoChu = true;
                try { _tb.Text = _cb.Text; DatConTroCuoi(); }
                finally { _dongBoChu = false; }
            }
            if (_tb == null) Invalidate();
        }
        private void DatConTroCuoi()
        {
            if (_tb == null || _tb.IsDisposed) return;
            _tb.SelectionStart = _tb.TextLength;
            _tb.SelectionLength = 0;
        }
        private void Tb_KeyDown(object? sender, KeyEventArgs e)
        {
            if ((e.KeyCode == Keys.Down && e.Alt) || e.KeyCode == Keys.F4) { MoDanhSach(); e.Handled = e.SuppressKeyPress = true; }
            else if (e.KeyCode == Keys.Down) { Chon(_cb.SelectedIndex + 1); e.Handled = e.SuppressKeyPress = true; }
            else if (e.KeyCode == Keys.Up) { Chon(Math.Max(0, _cb.SelectedIndex - 1)); e.Handled = e.SuppressKeyPress = true; }
        }
        // ---------- Vẽ ----------
        private static Color MauChuCua(ComboBox cb) => cb.ForeColor == SystemColors.WindowText ? MauChu : cb.ForeColor;
        private string LayChu()
        {
            if (_cb.SelectedIndex >= 0 && _cb.SelectedItem != null) return _cb.GetItemText(_cb.SelectedItem) ?? "";
            return _cb.Text ?? "";
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            if (Width < 16 || Height < 12) return;
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            float k = K;
            bool on = Enabled;
            bool mo = _popup != null;
            bool nhan = on && (mo || ContainsFocus);
            Color vien = !on ? MauVienKhoa : nhan ? _mauNhan : _hover ? MauVienHover : MauVien;
            // 1 nét viền mảnh đều 4 cạnh, chỉ đổi màu theo trạng thái (không đổi độ dày)
            var khung = new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f);
            using (var path = VeHinhF4.BoGoc(khung, DuongKinhBo * k))
            using (var bNen = new SolidBrush(on ? MauNen : MauNenKhoa))
            using (var pen = new Pen(vien, 1f))
            {
                g.FillPath(bNen, path);
                g.DrawPath(pen, path);
            }
            if (_tb == null)
            {
                TextRenderer.DrawText(g, LayChu(), Font, new Rectangle(LeTrai, 0, Math.Max(1, Width - LeTrai - VungNut), Height),
                    on ? MauChuCua(_cb) : MauChuKhoa,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis |
                    TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
            }
            // Mũi tên mảnh, lật lên khi đang mở
            float cx = Width - VungNut / 2f - 1f, cy = Height / 2f, h = 3f * k, w = 4.2f * k;
            float dy = mo ? -1f : 1f;
            using var penM = new Pen(on ? MauMuiTen : MauChuKhoa, Math.Max(1.4f, 1.5f * k))
            { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
            g.DrawLines(penM, new[] { new PointF(cx - w, cy - dy * h / 2f), new PointF(cx, cy + dy * h / 2f), new PointF(cx + w, cy - dy * h / 2f) });
        }
        // ---------- Trạng thái chuột / focus: chỉ vẽ lại khi thật sự đổi ----------
        private void CapNhatHover()
        {
            bool h = Enabled && ClientRectangle.Contains(PointToClient(Cursor.Position));
            if (h == _hover) return;
            _hover = h;
            Invalidate();
        }
        protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); CapNhatHover(); }
        protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); CapNhatHover(); }
        protected override void OnGotFocus(EventArgs e) { base.OnGotFocus(e); Invalidate(); }
        protected override void OnLostFocus(EventArgs e) { base.OnLostFocus(e); Invalidate(); }
        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button != MouseButtons.Left || !Enabled) return;
            if (_tb != null)
            {
                _tb.Focus();
                if (e.X < Width - VungNut) { DatConTroCuoi(); return; }   // bấm vào vùng chữ: chỉ để gõ
            }
            else Focus();
            if (Environment.TickCount64 - _tDong < 300) return;   // vừa bấm để đóng danh sách
            MoDanhSach();
        }
        // ---------- Bàn phím ----------
        // Tab / Shift+Tab: đi tiếp theo thứ tự của ComboBox gốc trong form
        protected override bool ProcessDialogKey(Keys keyData)
        {
            if ((keyData & Keys.KeyCode) == Keys.Tab && (keyData & (Keys.Control | Keys.Alt)) == 0)
            {
                var f = _cb.FindForm();
                if (f != null && f.SelectNextControl(_cb, (keyData & Keys.Shift) == 0, true, true, true)) return true;
            }
            return base.ProcessDialogKey(keyData);
        }
        protected override bool IsInputKey(Keys keyData) =>
            (keyData & Keys.KeyCode) is Keys.Up or Keys.Down or Keys.Home or Keys.End || base.IsInputKey(keyData);
        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            switch (e.KeyCode)
            {
                case Keys.F4:
                case Keys.Space:
                    MoDanhSach(); e.Handled = true; break;
                case Keys.Down:
                    if (e.Alt) MoDanhSach(); else Chon(_cb.SelectedIndex + 1);
                    e.Handled = true; break;
                case Keys.Up: Chon(_cb.SelectedIndex - 1); e.Handled = true; break;
                case Keys.Home: Chon(0); e.Handled = true; break;
                case Keys.End: Chon(_cb.Items.Count - 1); e.Handled = true; break;
            }
        }
        protected override void OnKeyPress(KeyPressEventArgs e)   // gõ chữ đầu để nhảy tới mục
        {
            base.OnKeyPress(e);
            if (char.IsControl(e.KeyChar)) return;
            int n = _cb.Items.Count;
            for (int b = 1; b <= n; b++)
            {
                int i = (Math.Max(_cb.SelectedIndex, -1) + b) % n;
                if ((_cb.GetItemText(_cb.Items[i]) ?? "").StartsWith(e.KeyChar.ToString(), StringComparison.CurrentCultureIgnoreCase))
                { Chon(i); e.Handled = true; return; }
            }
        }
        private void Chon(int i)
        {
            if (i < 0 || i >= _cb.Items.Count || i == _cb.SelectedIndex) return;
            _cb.SelectedIndex = i;      // kích hoạt SelectedIndexChanged của code gốc
        }
        // ---------- Danh sách sổ xuống ----------
        private void MoDanhSach()
        {
            if (_popup != null || _cb.Items.Count == 0 || !Enabled) return;
            float k = K;
            var ds = new List<string>();
            int dai = 0;
            foreach (var it in _cb.Items)
            {
                string t = _cb.GetItemText(it) ?? "";
                ds.Add(t);
                dai = Math.Max(dai, TextRenderer.MeasureText(t, Font).Width);
            }
            int chon = _cb.SelectedIndex;
            if (chon < 0 && !string.IsNullOrEmpty(_cb.Text)) chon = _cb.FindStringExact(_cb.Text);
            var wa = Screen.FromControl(this).WorkingArea;
            int rong = Math.Min(Math.Max(Width, dai + (int)(48 * k)), Math.Max(Width, wa.Width / 2));
            var pop = new PopupDanhSachF12(ds, chon, rong, k, Font, Chon, _mauChonNen, _mauChonChu);
            int khe = (int)(3 * k);
            var o = PointToScreen(new Point(0, Height + khe));
            if (o.Y + pop.Height > wa.Bottom) o.Y = PointToScreen(Point.Empty).Y - pop.Height - khe;   // sát đáy: lật lên
            if (o.Y < wa.Top) o.Y = wa.Top;
            if (o.X + pop.Width > wa.Right) o.X = wa.Right - pop.Width;                              // sát phải: dịch vào
            if (o.X < wa.Left) o.X = wa.Left;
            pop.Location = o;
            pop.FormClosed += (s, e) =>
            {
                _tDong = Environment.TickCount64;
                _popup = null;
                if (IsDisposed) return;
                Invalidate();
                if (_tb != null) { _tb.Focus(); DatConTroCuoi(); }
            };
            _popup = pop;
            Invalidate();
            if (TopLevelControl is Form f) pop.Show(f); else pop.Show();
        }
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _popup?.Close();
                foreach (var c in _chuoi) { c.LocationChanged -= DongBo; c.SizeChanged -= DongBo; c.VisibleChanged -= DongBo; }
            }
            base.Dispose(disposing);
        }
    }
    /// <summary>Danh sách sổ xuống bo góc nhẹ: hover xanh nhạt, mục đang chọn có nền + dấu tick, thanh cuộn mảnh, hỗ trợ bàn phím + lăn chuột.</summary>
    [DesignerCategory("Code")]
    internal sealed class PopupDanhSachF12 : Form
    {
        private const int MaxHienThi = 8;
        private static readonly Color MauVien = Color.FromArgb(200, 206, 216);
        private static readonly Color MauHoverNen = Color.FromArgb(241, 245, 251);
        private readonly Color MauChonNen = Color.FromArgb(225, 236, 250);
        private readonly Color MauChonChu = Color.FromArgb(0, 95, 184);
        private static readonly Color MauChu = Color.FromArgb(30, 41, 59);
        private readonly List<string> _ds;
        private readonly Action<int> _chon;
        private readonly Font _fontDam;
        private readonly Font _font;
        private readonly float _k;
        private readonly int _cao, _le, _soHienThi, _dangChon;
        private int _dau, _hover;
        private bool _keo;
        public PopupDanhSachF12(List<string> ds, int dangChon, int rong, float k, Font font, Action<int> chon,
            Color? mauChonNen = null, Color? mauChonChu = null)
        {
            MauChonNen = mauChonNen ?? MauChonNen;
            MauChonChu = mauChonChu ?? MauChonChu;
            _ds = ds; _chon = chon; _k = k; _font = font; _dangChon = dangChon;
            _fontDam = new Font(font, FontStyle.Bold);
            AutoScaleMode = AutoScaleMode.None;
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            BackColor = Color.White;
            DoubleBuffered = true;
            _cao = Math.Max((int)Math.Round(26 * k), TextRenderer.MeasureText("Ag", font).Height + (int)(8 * k));
            _le = (int)Math.Round(4 * k);
            _soHienThi = Math.Min(ds.Count, MaxHienThi);
            ClientSize = new Size(rong, _soHienThi * _cao + 2 * _le);
            _hover = dangChon;
            if (dangChon >= _soHienThi) _dau = Math.Max(0, Math.Min(dangChon - _soHienThi / 2, ds.Count - _soHienThi));
            using (var path = VeHinhF4.BoGoc(new RectangleF(0, 0, Width, Height), 12f * k))
                Region = new Region(path);
            Deactivate += (s, e) => Close();
        }
        protected override CreateParams CreateParams
        {
            get { var cp = base.CreateParams; cp.ExStyle |= 0x80; return cp; }   // WS_EX_TOOLWINDOW: không hiện trong Alt+Tab
        }
        private bool CoCuon => _ds.Count > _soHienThi;
        private int VungCuonX => Width - _le - (int)(12 * _k);
        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var path = VeHinhF4.BoGoc(new RectangleF(0.5f, 0.5f, Width - 1, Height - 1), 12f * _k))
            using (var pen = new Pen(MauVien))
                g.DrawPath(pen, path);
            int cuonW = CoCuon ? (int)(10 * _k) : 0;
            for (int v = 0; v < _soHienThi; v++)
            {
                int i = _dau + v;
                var r = new Rectangle(_le, _le + v * _cao, Width - 2 * _le - cuonW, _cao);
                bool chon = i == _dangChon, hov = i == _hover;
                if (chon || hov)
                {
                    using var p = VeHinhF4.BoGoc(new RectangleF(r.X, r.Y + 1, r.Width, r.Height - 2), 8f * _k);
                    using var b = new SolidBrush(chon ? MauChonNen : MauHoverNen);
                    g.FillPath(b, p);
                }
                TextRenderer.DrawText(g, _ds[i], chon ? _fontDam : _font,
                    new Rectangle(r.X + (int)(8 * _k), r.Y, r.Width - (int)(30 * _k), r.Height),
                    chon ? MauChonChu : MauChu,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis |
                    TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
                if (chon)   // dấu tick
                {
                    float cx = r.Right - 14f * _k, cy = r.Y + r.Height / 2f, s = 3.6f * _k;
                    using var pt = new Pen(MauChonChu, Math.Max(1.5f, 1.6f * _k)) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
                    g.DrawLines(pt, new[] { new PointF(cx - s, cy), new PointF(cx - s * 0.3f, cy + s * 0.75f), new PointF(cx + s, cy - s * 0.7f) });
                }
            }
            if (CoCuon)   // thanh cuộn mảnh bo tròn
            {
                int tong = _soHienThi * _cao;
                int thumb = Math.Max((int)(24 * _k), tong * _soHienThi / _ds.Count);
                int y = _le + (tong - thumb) * _dau / Math.Max(1, _ds.Count - _soHienThi);
                var t = new RectangleF(Width - _le - 6f * _k, y, 4f * _k, thumb);
                using var p = VeHinhF4.BoGoc(t, 4f * _k);
                using var b = new SolidBrush(_keo ? Color.FromArgb(148, 163, 184) : Color.FromArgb(203, 213, 225));
                g.FillPath(b, p);
            }
        }
        private int ViTri(Point p)
        {
            if (p.Y < _le || p.Y >= _le + _soHienThi * _cao) return -1;
            if (CoCuon && p.X >= VungCuonX) return -1;
            return _dau + (p.Y - _le) / _cao;
        }
        private void DatDauTheoY(int y)
        {
            float t = Math.Max(0f, Math.Min(1f, (y - _le) / (float)(_soHienThi * _cao)));
            _dau = (int)Math.Round(t * (_ds.Count - _soHienThi));
            Invalidate();
        }
        private void CuonDen(int i)
        {
            if (i < _dau) _dau = i;
            else if (i >= _dau + _soHienThi) _dau = i - _soHienThi + 1;
            _dau = Math.Max(0, Math.Min(_dau, _ds.Count - _soHienThi));
        }
        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (_keo) { DatDauTheoY(e.Y); return; }
            int i = ViTri(e.Location);
            if (i != _hover) { _hover = i; Invalidate(); }
        }
        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button != MouseButtons.Left) return;
            if (CoCuon && e.X >= VungCuonX) { _keo = true; Capture = true; DatDauTheoY(e.Y); return; }
            int i = ViTri(e.Location);
            if (i >= 0) { _chon(i); Close(); }
        }
        protected override void OnMouseUp(MouseEventArgs e) { base.OnMouseUp(e); _keo = false; Capture = false; Invalidate(); }
        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            if (!CoCuon) return;
            _dau = Math.Max(0, Math.Min(_dau - Math.Sign(e.Delta) * 2, _ds.Count - _soHienThi));
            Invalidate();
        }
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            int n = _ds.Count;
            switch (keyData)
            {
                case Keys.Escape: Close(); return true;
                case Keys.Enter: if (_hover >= 0) _chon(_hover); Close(); return true;
                case Keys.Down: _hover = Math.Min(n - 1, _hover + 1); break;
                case Keys.Up: _hover = Math.Max(0, _hover - 1); break;
                case Keys.Home: _hover = 0; break;
                case Keys.End: _hover = n - 1; break;
                case Keys.PageDown: _hover = Math.Min(n - 1, _hover + _soHienThi); break;
                case Keys.PageUp: _hover = Math.Max(0, _hover - _soHienThi); break;
                default: return base.ProcessCmdKey(ref msg, keyData);
            }
            CuonDen(_hover);
            Invalidate();
            return true;
        }
        protected override void Dispose(bool disposing)
        {
            if (disposing) _fontDam.Dispose();
            base.Dispose(disposing);
        }
    }
}

// ════════════════════ Phần gộp từ Module_BieuTuongForm12.cs (2026-11-30) ════════════════════
namespace PhanMemThiDua2026
{
    /// <summary>
    /// Biểu tượng của Form12 (Cài đặt): ảnh động bánh răng ở đầu trang (pictureBox1) + 15 nút có ảnh.
    /// Cả 2 kiểu giao diện (Hiện đại / Cổ điển) đều VẼ bằng GDI+ lúc dựng form, mỗi nút một màu (nút chính Lưu: biểu tượng trắng);
    /// bánh răng tĩnh có màu => không giải mã ảnh nào, không còn ảnh GIF động; ảnh gốc đã bỏ khỏi exe.
    /// Mọi lỗi đều bỏ qua (nút chỉ mất biểu tượng, không ảnh hưởng chức năng).
    /// </summary>
    internal static class Module_BieuTuongForm12
    {
        private static readonly Color Trang = Color.White;
        private static readonly (string Ten, string Loai, Color Mau)[] BangNut =
        {
            ("kryptonButton_LuuThongTin", "Luu", Trang),
            ("kryptonButton_LuuCauHinh", "Luu", Trang),
            ("kryptonButton_CapNhatDanhSachChiHuyD", "NhomNguoi", Color.FromArgb(124, 58, 237)),
            ("kryptonButton1_CapNhatChucVu", "TheChucVu", Color.FromArgb(217, 119, 6)),
            ("kryptonButton1_CapNhatDanhSachDonVi", "ToaNha", Color.FromArgb(37, 99, 235)),
            ("kryptonButton1_Khoiphuc", "KhoiPhuc", Color.FromArgb(234, 88, 12)),
            ("kryptonButton1_SaoLuu", "SaoLuu", Color.FromArgb(22, 163, 74)),
            ("kryptonButton1_CapNhatTinhThanhPho", "GhimBanDo", Color.FromArgb(220, 38, 38)),
            ("kryptonButton1_BoQuaKiemTraTyLeDoViDacBiet", "NgoiSao", Color.FromArgb(202, 138, 4)),
            ("kryptonButton1_CaiDatFileExcel", "TepTin", Color.FromArgb(13, 148, 136)),
            ("kryptonButton2_ChuyenGiaoDuLieu", "ChuyenDoi", Color.FromArgb(8, 145, 178)),
            ("kryptonButton1_CaiDatTyLePhanTramBCH", "BieuDoTron", Color.Empty),
            ("kryptonButton1_CaiDatTyLePhanTramE29", "BieuDoTron", Color.Empty),
            ("kryptonButton_TyLePhanTramBaNhat", "BieuDoTron", Color.Empty),
            ("kryptonButton1_TyLePhanTramXetThiDuaNam", "BieuDoTron", Color.Empty),
        };
        // 5 mục menu trên cùng (ToolStripMenuItem)
        private static readonly (string Ten, string Loai, Color Mau)[] BangMenu =
        {
            ("quenMatKhauAd_ToolStripMenuItem", "ChiaKhoa", Color.FromArgb(217, 119, 6)),
            ("taoTaiKhoan_ToolStripMenuItem", "ThemNguoi", Color.FromArgb(37, 99, 235)),
            ("goCaiDat_ToolStripMenuItem", "ThungRac", Color.FromArgb(220, 38, 38)),
            ("chuKySo_ToolStripMenuItem", "DanhThiep", Color.FromArgb(22, 163, 74)),
            ("thongTin_ToolStripMenuItem", "ThongTin", Color.FromArgb(37, 99, 235)),
        };
        public static void ApDung(Form f)
        {
            float k = f.DeviceDpi / 96f;
            foreach (var (ten, loai, mau) in BangNut)
            {
                try
                {
                    if (f.Controls.Find(ten, true).FirstOrDefault() is not KryptonButton b) continue;
                    var anh = Ve(loai, (int)Math.Round(18 * k), mau);
                    b.Values.Image = anh;
                    b.Disposed += (s, e) => anh.Dispose();
                }
                catch (Exception ex) { Debug.WriteLine("[BieuTuongForm12] " + ten + ": " + ex.Message); }
            }
            try
            {
                if (f.Controls.Find("menuStrip1", true).FirstOrDefault() is MenuStrip ms)
                {
                    int coMenu = ms.ImageScalingSize.Height > 0 ? ms.ImageScalingSize.Height : (int)Math.Round(21 * k);
                    foreach (var (ten, loai, mau) in BangMenu)
                    {
                        try
                        {
                            if (ms.Items.Find(ten, true).FirstOrDefault() is not ToolStripItem it) continue;
                            it.Image = Ve(loai, coMenu, mau);
                        }
                        catch (Exception ex) { Debug.WriteLine("[BieuTuongForm12] " + ten + ": " + ex.Message); }
                    }
                }
            }
            catch (Exception ex) { Debug.WriteLine("[BieuTuongForm12] menu: " + ex.Message); }
            try
            {
                if (f.Controls.Find("pictureBox1", true).FirstOrDefault() is PictureBox pb)
                {
                    pb.SizeMode = PictureBoxSizeMode.Zoom;
                    pb.Image = VeBanhRang((int)Math.Round(56 * k));
                }
            }
            catch (Exception ex) { Debug.WriteLine("[BieuTuongForm12] pictureBox1: " + ex.Message); }
        }
        // ---------------- Vẽ (khung 24x24, nét 1.8) ----------------
        internal static Bitmap Ve(string loai, int coPx, Color mau)
        {
            coPx = Math.Max(12, coPx);
            var bmp = new Bitmap(coPx, coPx, PixelFormat.Format32bppPArgb);
            using var g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.Clear(Color.Transparent);
            g.ScaleTransform(coPx / 24f, coPx / 24f);
            using var but = new Pen(mau.IsEmpty ? Color.Gray : mau, 1.8f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
            switch (loai)
            {
                case "Luu":         // đĩa lưu
                    using (var p = BoGoc(new RectangleF(4f, 4f, 16f, 16f), 2.4f)) g.DrawPath(but, p);
                    g.DrawLines(but, new PointF[] { new(8f, 4f), new(8f, 8.6f), new(15f, 8.6f), new(15f, 4f) });
                    using (var p = BoGoc(new RectangleF(7.6f, 13f, 8.8f, 7f), 1f)) g.DrawPath(but, p);
                    break;
                case "NhomNguoi":   // nhóm người (danh sách chỉ huy)
                    g.DrawEllipse(but, 5f, 4.5f, 6.4f, 6.4f);
                    g.DrawArc(but, 2.2f, 13.4f, 12f, 11f, 200f, 140f);
                    g.DrawEllipse(but, 14f, 6f, 5f, 5f);
                    g.DrawArc(but, 13f, 13.4f, 9f, 9f, 215f, 110f);
                    break;
                case "TheChucVu":   // thẻ chức vụ
                    using (var p = BoGoc(new RectangleF(3f, 5.5f, 18f, 13f), 2.2f)) g.DrawPath(but, p);
                    g.DrawEllipse(but, 6f, 8.6f, 4.2f, 4.2f);
                    g.DrawLine(but, 5.8f, 15.6f, 10.4f, 15.6f);
                    g.DrawLine(but, 13.2f, 10f, 18f, 10f);
                    g.DrawLine(but, 13.2f, 13.6f, 16.6f, 13.6f);
                    break;
                case "ToaNha":      // tòa nhà (đơn vị)
                    using (var p = BoGoc(new RectangleF(5f, 3.5f, 14f, 17f), 1.6f)) g.DrawPath(but, p);
                    foreach (float y in new[] { 7.5f, 11f })
                    {
                        g.DrawLine(but, 9f, y, 9.4f, y);
                        g.DrawLine(but, 14.6f, y, 15f, y);
                    }
                    g.DrawLines(but, new PointF[] { new(10.3f, 20.5f), new(10.3f, 15.5f), new(13.7f, 15.5f), new(13.7f, 20.5f) });
                    break;
                case "KhoiPhuc":    // khôi phục: mũi tên vòng ngược + kim đồng hồ
                    g.DrawArc(but, 4f, 4f, 16f, 16f, 200f, 290f);
                    g.DrawLines(but, new PointF[] { new(3.6f, 5.6f), new(4.6f, 10.2f), new(9.2f, 9.2f) });
                    g.DrawLines(but, new PointF[] { new(12f, 8.2f), new(12f, 12.2f), new(14.8f, 13.8f) });
                    break;
                case "SaoLuu":      // sao lưu: khay + mũi tên lên
                    g.DrawLines(but, new PointF[] { new(4f, 14.5f), new(4f, 20f), new(20f, 20f), new(20f, 14.5f) });
                    g.DrawLine(but, 12f, 15.5f, 12f, 4f);
                    g.DrawLines(but, new PointF[] { new(7.8f, 8.2f), new(12f, 4f), new(16.2f, 8.2f) });
                    break;
                case "GhimBanDo":   // ghim bản đồ (tỉnh thành)
                    g.DrawArc(but, 5.5f, 3f, 13f, 13f, 135f, 270f);
                    g.DrawLine(but, 7.4f, 14.1f, 12f, 21f);
                    g.DrawLine(but, 16.6f, 14.1f, 12f, 21f);
                    g.DrawEllipse(but, 9.8f, 7.3f, 4.4f, 4.4f);
                    break;
                case "NgoiSao":     // đơn vị đặc biệt: ngôi sao tô nhạt + viền
                    var sao = Sao(12f, 12.6f, 9.4f, 4f);
                    using (var to = new SolidBrush(Color.FromArgb(60, mau))) g.FillPolygon(to, sao);
                    g.DrawPolygon(but, sao);
                    break;
                case "TepTin":      // tệp có góc gấp
                    g.DrawLines(but, new PointF[] { new(14f, 3f), new(6f, 3f), new(6f, 21f), new(19f, 21f), new(19f, 8f), new(14f, 3f), new(14f, 8f), new(19f, 8f) });
                    g.DrawLine(but, 9f, 13f, 16f, 13f);
                    g.DrawLine(but, 9f, 16.5f, 14f, 16.5f);
                    break;
                case "ChuyenDoi":   // chuyển giao: 2 mũi tên ngược chiều
                    g.DrawLine(but, 4f, 8f, 19.5f, 8f);
                    g.DrawLines(but, new PointF[] { new(15.5f, 4f), new(19.5f, 8f), new(15.5f, 12f) });
                    g.DrawLine(but, 20f, 16f, 4.5f, 16f);
                    g.DrawLines(but, new PointF[] { new(8.5f, 12f), new(4.5f, 16f), new(8.5f, 20f) });
                    break;
                case "ChiaKhoa":    // quên mật khẩu: chìa khóa
                    g.DrawEllipse(but, 3.5f, 9f, 8f, 8f);
                    g.DrawLine(but, 11.5f, 13f, 20.5f, 13f);
                    g.DrawLine(but, 17.5f, 13f, 17.5f, 16.5f);
                    g.DrawLine(but, 20.5f, 13f, 20.5f, 16f);
                    break;
                case "ThemNguoi":   // tạo tài khoản: người + dấu cộng
                    g.DrawEllipse(but, 5f, 4f, 7f, 7f);
                    g.DrawArc(but, 1.8f, 13.6f, 13.4f, 12f, 200f, 140f);
                    g.DrawLine(but, 18.5f, 8f, 18.5f, 14f);
                    g.DrawLine(but, 15.5f, 11f, 21.5f, 11f);
                    break;
                case "ThungRac":    // gỡ cài đặt: thùng rác
                    g.DrawLine(but, 4f, 6.5f, 20f, 6.5f);
                    g.DrawLines(but, new PointF[] { new(9.5f, 6.5f), new(9.5f, 3.8f), new(14.5f, 3.8f), new(14.5f, 6.5f) });
                    g.DrawLines(but, new PointF[] { new(6f, 6.5f), new(7f, 20.5f), new(17f, 20.5f), new(18f, 6.5f) });
                    g.DrawLine(but, 10.2f, 10.5f, 10.2f, 16.8f);
                    g.DrawLine(but, 13.8f, 10.5f, 13.8f, 16.8f);
                    break;
                case "DanhThiep":   // thông tin và liên hệ: danh thiếp
                    using (var p = BoGoc(new RectangleF(2.5f, 5f, 19f, 14f), 2.2f)) g.DrawPath(but, p);
                    g.DrawEllipse(but, 5.6f, 8.2f, 4.4f, 4.4f);
                    g.DrawLine(but, 5.2f, 15.8f, 10.4f, 15.8f);
                    g.DrawLine(but, 13f, 9.6f, 18.6f, 9.6f);
                    g.DrawLine(but, 13f, 13f, 17.2f, 13f);
                    break;
                case "ThongTin":    // phiên bản: chữ i trong vòng tròn (tô màu, chữ trắng)
                    using (var nen = new SolidBrush(mau)) g.FillEllipse(nen, 2.5f, 2.5f, 19f, 19f);
                    using (var chu = new Pen(Color.White, 2.2f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                    {
                        g.DrawLine(chu, 12f, 11f, 12f, 17f);
                        g.DrawLine(chu, 12f, 7.4f, 12f, 7.5f);
                    }
                    break;
                case "BieuDoTron":  // tỷ lệ %: biểu đồ tròn 3 màu
                    var r = new RectangleF(3f, 3f, 18f, 18f);
                    using (var b1 = new SolidBrush(Color.FromArgb(37, 99, 235))) g.FillPie(b1, r.X, r.Y, r.Width, r.Height, -90f, 216f);
                    using (var b2 = new SolidBrush(Color.FromArgb(22, 163, 74))) g.FillPie(b2, r.X, r.Y, r.Width, r.Height, 126f, 108f);
                    using (var b3 = new SolidBrush(Color.FromArgb(245, 158, 11))) g.FillPie(b3, r.X, r.Y, r.Width, r.Height, 234f, 36f);
                    using (var ke = new Pen(Color.White, 1.1f))
                    {
                        foreach (float goc in new[] { -90f, 126f, 234f })
                        {
                            double a = goc * Math.PI / 180;
                            g.DrawLine(ke, 12f, 12f, 12f + 9f * (float)Math.Cos(a), 12f + 9f * (float)Math.Sin(a));
                        }
                    }
                    break;
            }
            return bmp;
        }
        /// <summary>Bánh răng lớn có màu ở đầu trang Cài đặt (thay ảnh GIF động).</summary>
        internal static Bitmap VeBanhRang(int coPx)
        {
            coPx = Math.Max(16, coPx);
            var bmp = new Bitmap(coPx, coPx, PixelFormat.Format32bppPArgb);
            using var g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.Clear(Color.Transparent);
            g.ScaleTransform(coPx / 24f, coPx / 24f);
            var khung = new RectangleF(1f, 1f, 22f, 22f);
            using var to = new LinearGradientBrush(khung, Color.FromArgb(59, 130, 246), Color.FromArgb(79, 70, 229), 45f);
            using (var rang = new Pen(to, 3.4f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                for (int i = 0; i < 8; i++)
                {
                    double a = i * Math.PI / 4 + Math.PI / 8;
                    float c = (float)Math.Cos(a), s = (float)Math.Sin(a);
                    g.DrawLine(rang, 12f + 6.5f * c, 12f + 6.5f * s, 12f + 9.6f * c, 12f + 9.6f * s);
                }
            g.FillEllipse(to, 12f - 7.6f, 12f - 7.6f, 15.2f, 15.2f);
            using (var lo = new SolidBrush(Color.White)) g.FillEllipse(lo, 12f - 3.1f, 12f - 3.1f, 6.2f, 6.2f);
            using (var sang = new SolidBrush(Color.FromArgb(45, Color.White))) g.FillPie(sang, 12f - 7.6f, 12f - 7.6f, 15.2f, 15.2f, 180f, 120f);
            return bmp;
        }
        private static PointF[] Sao(float cx, float cy, float rNgoai, float rTrong)
        {
            var d = new PointF[10];
            for (int i = 0; i < 10; i++)
            {
                double a = -Math.PI / 2 + i * Math.PI / 5;
                float r = i % 2 == 0 ? rNgoai : rTrong;
                d[i] = new PointF(cx + r * (float)Math.Cos(a), cy + r * (float)Math.Sin(a));
            }
            return d;
        }
        private static GraphicsPath BoGoc(RectangleF r, float bk)
        {
            var p = new GraphicsPath();
            float d = bk * 2;
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }
    }
}
