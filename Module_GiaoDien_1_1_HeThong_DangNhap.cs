using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using Krypton.Toolkit;
namespace PhanMemThiDua2026
{
    /// <summary>
    /// Màn hình đăng nhập (Form1_1_HeThong_DangNhap) kiểu "Hiện đại" — chọn ở Form6_1_CaiDat_TrangChinh > Tab 2 > mục 11 (cùng lựa chọn với Form1_5_HeThong_KhungChinh).
    /// CHỈ TRÌNH BÀY: không đổi tên / sự kiện / logic đăng nhập; kiểu "Cổ điển" giữ nguyên Designer.
    ///  - Bên trái: nền gradient tím–chàm tự vẽ + vòng tròn trang trí mờ, chữ trắng (Tân binh: xanh lá–ngọc).
    ///  - Bên phải: tiêu đề đậm, ô nhập bo tròn có biểu tượng người / ổ khóa, ô mật khẩu có nút "con mắt" hiện/ẩn
    ///    (bật/tắt chính ô tick "Hiện mật khẩu" đã ẩn đi => trạng thái vẫn được lưu như cũ), viền tím khi đang nhập.
    ///  - Nút Đăng nhập tím đậm, đổi màu tức thì khi rê/nhấn; nút Thoát dạng viền mảnh.
    /// Vị trí tính theo đơn vị thiết kế (Designer) nhân hệ số tự co giãn hiện tại => đúng trên mọi DPI.
    /// Mọi phần có try/catch riêng: lỗi trình bày không bao giờ chặn đăng nhập.
    /// </summary>
    internal static class Module_GiaoDien_1_1_HeThong_DangNhap
    {
        // ===== Bảng màu (đồng bộ Form1_5_HeThong_KhungChinh Hiện đại) =====
        public static readonly Color MauVienThuong = Color.FromArgb(203, 213, 225);
        public static readonly Color MauVienFocus = Color.FromArgb(37, 99, 235);
        public static readonly Color MauNenLoi = Color.FromArgb(254, 226, 226);   // ô bỏ trống khi bấm Đăng nhập
        private static readonly Color MauChinh = Color.FromArgb(37, 99, 235);       // xanh dương (bỏ tím)
        private static readonly Color MauChinhHover = Color.FromArgb(29, 78, 216);
        private static readonly Color MauChinhNhan = Color.FromArgb(30, 64, 175);
        private static readonly Color MauChinhKhoa = Color.FromArgb(147, 197, 253);
        private static readonly Color MauTieuDe = Color.FromArgb(15, 23, 42);
        private static readonly Color MauPhu = Color.FromArgb(100, 116, 139);
        private static readonly Color MauNhan = Color.FromArgb(51, 65, 85);
        private static readonly Color MauBieuTuong = Color.FromArgb(148, 163, 184);
        private static readonly Color MauVienNhat = Color.FromArgb(226, 232, 240);
        private static bool _tanBinh;
        private static Bitmap? _anhMat, _anhMatTat;
        public static void ApDung(Form f, TableLayoutPanel trai, PictureBox logo, Label chaoMung, Label moTa,
            Panel phai, Label tieuDe, Label phuDe, Label nhanTen, KryptonTextBox oTen, Label nhanMk, KryptonTextBox oMk,
            CheckBox hienMk, LinkLabel quenMk, KryptonButton dangNhap, KryptonButton thoat, LinkLabel dangKy,
            Label thongBaoPhienBan, Label phienBan, Label dong, Label thuNho)
        {
            // Hệ số co giãn thực tế (Designer: ô nhập rộng 400) => đặt vị trí theo đơn vị thiết kế mà vẫn đúng DPI
            float k = oTen.Width > 0 ? oTen.Width / 400f : f.DeviceDpi / 96f;
            int P(float v) => (int)Math.Round(v * k);
            f.SuspendLayout();
            phai.SuspendLayout();
            try
            {
                Chay("khung", () =>
                {
                    f.Padding = new Padding(0);   // màu đổ sát mép form (trước: viền 1px để lộ khe sáng quanh phần màu)
                    f.BackColor = Color.White;
                    phai.BackColor = Color.White;
                    dong.BackColor = Color.White; thuNho.BackColor = Color.White;
                    trai.Width = P(300);           // phần trang trí bên trái hẹp lại, phần đăng nhập rộng rãi hơn
                });
                Chay("ben trai", () => DinhBenTrai(trai, logo, chaoMung, moTa, k));
                Chay("vach chay", () => new VachChayF1(trai, k).GanVaoForm(f));
                // Khung đăng nhập rộng 400 (thiết kế), căn giữa phần trắng bên phải
                int x0 = Math.Max(P(24), (f.ClientSize.Width - trai.Width - P(400)) / 2);
                Point D(float y) => new Point(x0, P(y));
                Chay("chu", () =>
                {
                    tieuDe.Font = new Font(Module_HeThong.TenFontHeThongDam, 17F, FontStyle.Regular);
                    tieuDe.ForeColor = MauTieuDe;
                    tieuDe.Location = new Point(x0 - P(2), P(62));
                    phuDe.Font = new Font(Module_HeThong.TenFontHeThong, 10F, FontStyle.Regular);
                    phuDe.ForeColor = MauPhu;
                    phuDe.Location = D(100);
                    foreach (var (nhan, y) in new[] { (nhanTen, 146f), (nhanMk, 226f) })
                    {
                        nhan.Font = new Font(Module_HeThong.TenFontHeThongDam, 9.5F, FontStyle.Regular);
                        nhan.ForeColor = MauNhan;
                        nhan.Location = D(y);
                    }
                });
                Chay("o nhap", () =>
                {
                    DinhONhap(oTen, "NguoiDung", k);
                    DinhONhap(oMk, "KhoaMK", k);
                    oTen.Location = D(168);
                    oMk.Location = D(248);
                    GanNutMat(oMk, hienMk, k);
                });
                Chay("lien ket", () =>
                {
                    hienMk.Visible = false;   // thay bằng nút con mắt trong ô mật khẩu (vẫn bật/tắt chính ô tick này)
                    foreach (var lk in new[] { quenMk, dangKy })
                    {
                        lk.LinkColor = MauChinh; lk.VisitedLinkColor = MauChinh; lk.ActiveLinkColor = MauChinhNhan;
                        lk.Font = new Font(Module_HeThong.TenFontHeThongDam, 9.5F, FontStyle.Regular);
                    }
                    quenMk.Location = new Point(x0 + P(400) - quenMk.Width, P(300));
                    dangKy.Location = D(450);
                    dangKy.Width = P(400);
                });
                Chay("nut", () =>
                {
                    NutChinh(dangNhap, k);
                    dangNhap.Location = D(334);
                    dangNhap.Size = new Size(P(400), P(46));
                    NutVien(thoat, k);
                    thoat.Location = D(392);
                    thoat.Size = new Size(P(400), P(42));
                });
                Chay("phien ban", () =>
                {
                    thongBaoPhienBan.Location = D(474);
                    phienBan.Location = D(490);
                    phienBan.ForeColor = MauBieuTuong;
                });
            }
            finally
            {
                phai.ResumeLayout(true);
                f.ResumeLayout(true);
            }
        }
        private static void Chay(string ten, Action a)
        {
            try { a(); }
            catch (Exception ex) { Debug.WriteLine("[GiaoDienDangNhapHienDai] " + ten + ": " + ex.Message); }
        }
        // ---------------- Bên trái: nền tối (cùng tông menu Form1_5_HeThong_KhungChinh) + quầng sáng sau logo + lưới chấm mờ ----------------
        private static void DinhBenTrai(TableLayoutPanel trai, PictureBox logo, Label chaoMung, Label moTa, float k)
        {
            logo.BackColor = Color.Transparent;
            chaoMung.BackColor = Color.Transparent;
            chaoMung.ForeColor = Color.White;
            chaoMung.Font = new Font(Module_HeThong.TenFontHeThongDam, 16F, FontStyle.Regular);
            moTa.BackColor = Color.Transparent;
            moTa.ForeColor = Color.FromArgb(160, 170, 200);
            moTa.Font = new Font(Module_HeThong.TenFontHeThong, 9.75F, FontStyle.Regular);
            trai.Paint += (s, e) => VeNenTrai(e.Graphics, trai.ClientRectangle, logo.Visible ? logo.Bounds : Rectangle.Empty, k);
            trai.Resize += (s, e) => trai.Invalidate();
        }
        /// <summary>Form1_1_HeThong_DangNhap gọi khi biết phiên bản (Tân binh: tông xanh lá; còn lại: tông xanh dương).</summary>
        public static void DatTanBinh(Control trai, bool tanBinh)
        {
            _tanBinh = tanBinh;
            trai.Invalidate(true);
        }
        private static void VeNenTrai(Graphics g, Rectangle r, Rectangle oLogo, float k)
        {
            if (r.Width < 2 || r.Height < 2) return;
            Color tren = _tanBinh ? Color.FromArgb(10, 46, 38) : Color.FromArgb(27, 24, 54);    // cùng màu menu trái Form1_5_HeThong_KhungChinh
            Color duoi = _tanBinh ? Color.FromArgb(4, 28, 24) : Color.FromArgb(14, 12, 32);
            Color sang = _tanBinh ? Color.FromArgb(16, 185, 129) : Color.FromArgb(59, 130, 246); // màu quầng sáng
            using (var to = new LinearGradientBrush(r, tren, duoi, 90f))
                g.FillRectangle(to, r);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            // Quầng sáng tròn mềm phía sau logo
            if (oLogo.Width > 0)
            {
                float d = Math.Max(oLogo.Width, oLogo.Height) * 1.55f;
                var vung = new RectangleF(oLogo.X + oLogo.Width / 2f - d / 2f, oLogo.Y + oLogo.Height / 2f - d / 2f, d, d);
                using var duong = new GraphicsPath();
                duong.AddEllipse(vung);
                using var qs = new PathGradientBrush(duong)
                {
                    CenterColor = Color.FromArgb(95, sang),
                    SurroundColors = new[] { Color.FromArgb(0, sang) }
                };
                g.FillEllipse(qs, vung);
            }
            // Lưới chấm mờ góc trên-phải và dưới-trái (họa tiết kiểu web)
            using (var cham = new SolidBrush(Color.FromArgb(38, Color.White)))
            {
                float buoc = 14 * k, rc = Math.Max(1.2f, 1.5f * k);
                for (int hang = 0; hang < 5; hang++)
                    for (int cot = 0; cot < 6; cot++)
                    {
                        g.FillEllipse(cham, r.Right - 20 * k - cot * buoc, 18 * k + hang * buoc, rc * 2, rc * 2);
                        g.FillEllipse(cham, r.Left + 20 * k + cot * buoc, r.Bottom - 22 * k - hang * buoc, rc * 2, rc * 2);
                    }
            }
            // (Vạch nhấn dưới lời chào: control riêng VachChayF1 — có hiệu ứng chạy, chỉ vẽ lại vùng nhỏ của nó)
        }
        private static Color MauNenTaiDo(float tiLeY)
        {
            Color tren = _tanBinh ? Color.FromArgb(10, 46, 38) : Color.FromArgb(27, 24, 54);
            Color duoi = _tanBinh ? Color.FromArgb(4, 28, 24) : Color.FromArgb(14, 12, 32);
            float t = Math.Clamp(tiLeY, 0f, 1f);
            return Color.FromArgb((int)(tren.R + (duoi.R - tren.R) * t), (int)(tren.G + (duoi.G - tren.G) * t), (int)(tren.B + (duoi.B - tren.B) * t));
        }
        private static Color MauSang => _tanBinh ? Color.FromArgb(16, 185, 129) : Color.FromArgb(59, 130, 246);
        private const float ViTriVach = 0.70f;   // theo chiều cao phần trái (ngay dưới "Chào mừng trở lại")
        /// <summary>
        /// Vạch nhấn dưới "Chào mừng trở lại" có 1 vệt sáng chạy từ trái sang phải.
        /// NHẸ: control riêng ~96x3 px (mỗi khung chỉ vẽ lại đúng vùng này, không vẽ lại nền/logo), ~30 khung/giây,
        /// vị trí tính theo đồng hồ (mượt dù bộ đếm bị trễ), bộ đếm CHỈ chạy khi cửa sổ đăng nhập đang hiện & không thu nhỏ
        /// (đăng nhập xong form ẩn => dừng hẳn; đóng form => hủy).
        /// </summary>
        [System.ComponentModel.DesignerCategory("Code")]
        private sealed class VachChayF1 : Control
        {
            private const int ChuKyMs = 1800;
            private readonly Control _trai;
            private readonly System.Windows.Forms.Timer _timer = new() { Interval = 33 };
            private readonly long _goc = Environment.TickCount64;
            public VachChayF1(Control trai, float k)
            {
                _trai = trai;
                SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.Opaque, true);
                SetStyle(ControlStyles.Selectable, false);
                TabStop = false;
                Size = new Size(Math.Max(24, (int)Math.Round(96 * k)), Math.Max(2, (int)Math.Round(3 * k)));
                _timer.Tick += (s, e) => Invalidate();
                trai.SizeChanged += (s, e) => DatViTri();
                trai.LocationChanged += (s, e) => DatViTri();
            }
            public void GanVaoForm(Form f)
            {
                f.Controls.Add(this);
                BringToFront();
                DatViTri();
                f.VisibleChanged += (s, e) => CapNhatChay(f);
                f.Resize += (s, e) => CapNhatChay(f);           // thu nhỏ / phục hồi
                f.FormClosed += (s, e) => _timer.Stop();
                CapNhatChay(f);
            }
            private void CapNhatChay(Form f)
            {
                bool chay = f.Visible && f.WindowState != FormWindowState.Minimized && !IsDisposed;
                if (chay && !_timer.Enabled) _timer.Start();
                else if (!chay && _timer.Enabled) _timer.Stop();
            }
            private void DatViTri()
            {
                Location = new Point(_trai.Left + (_trai.Width - Width) / 2, _trai.Top + (int)(_trai.Height * ViTriVach));
            }
            protected override void Dispose(bool disposing)
            {
                if (disposing) { _timer.Stop(); _timer.Dispose(); }
                base.Dispose(disposing);
            }
            protected override void OnPaint(PaintEventArgs e)
            {
                var g = e.Graphics;
                Color sang = MauSang;
                Color nen = MauNenTaiDo(_trai.Height > 0 ? (float)(Top - _trai.Top) / _trai.Height : ViTriVach);
                // Rãnh: màu nhấn hòa 35% vào nền
                Color ranh = Color.FromArgb(nen.R + (sang.R - nen.R) * 35 / 100, nen.G + (sang.G - nen.G) * 35 / 100, nen.B + (sang.B - nen.B) * 35 / 100);
                g.Clear(ranh);
                // Vệt sáng dài 45% chạy từ ngoài mép trái sang hết mép phải, nhanh dần rồi chậm dần
                double t = ((Environment.TickCount64 - _goc) % ChuKyMs) / (double)ChuKyMs;
                double e2 = t < 0.5 ? 2 * t * t : 1 - Math.Pow(-2 * t + 2, 2) / 2;
                float dai = Width * 0.45f;
                float x = (float)(-dai + (Width + dai) * e2);
                var vung = new RectangleF(x, 0, dai, Height);
                using var to = new LinearGradientBrush(new RectangleF(x - 1, 0, dai + 2, Height), ranh, ranh, 0f)
                {
                    InterpolationColors = new ColorBlend
                    {
                        Colors = new[] { ranh, sang, Color.FromArgb(Math.Min(255, sang.R + 60), Math.Min(255, sang.G + 60), Math.Min(255, sang.B + 40)), sang, ranh },
                        Positions = new[] { 0f, 0.35f, 0.5f, 0.65f, 1f }
                    }
                };
                g.FillRectangle(to, vung);
            }
        }
        // ---------------- Ô nhập ----------------
        internal static void DinhONhap(KryptonTextBox o, string bieuTuong, float k)
        {
            o.StateCommon.Back.Color1 = Color.White;
            o.StateCommon.Border.DrawBorders = PaletteDrawBorders.All;
            o.StateCommon.Border.Color1 = MauVienThuong;
            o.StateCommon.Border.Color2 = MauVienThuong;
            o.StateCommon.Border.Rounding = 10F;
            o.StateCommon.Content.Font = new Font(Module_HeThong.TenFontHeThong, 11F, FontStyle.Regular);
            o.StateCommon.Content.Color1 = MauTieuDe;
            o.StateCommon.Content.Padding = new Padding((int)(4 * k), (int)(8 * k), (int)(8 * k), (int)(8 * k));
            o.Width = (int)Math.Round(400 * k);
            var bt = new ButtonSpecAny
            {
                Image = Module_BieuTuongMenu.Ve(bieuTuong, (int)Math.Round(18 * k), MauBieuTuong),
                Edge = PaletteRelativeEdgeAlign.Near,
                Style = PaletteButtonStyle.Inherit,
                Enabled = ButtonEnabled.False           // chỉ để trang trí, không bấm được
            };
            bt.ImageStates.ImageDisabled = bt.Image;     // giữ màu biểu tượng khi "khóa"
            o.ButtonSpecs.Add(bt);
        }
        /// <summary>
        /// Nút "con mắt" TỰ VẼ nằm đè mép phải ô mật khẩu (không dùng ButtonSpec của Krypton vì nó vẽ khung vuông):
        /// không viền, rê chuột hiện nền tròn mờ. Ô mật khẩu chừa lề phải để chữ không chạy xuống dưới nút.
        /// </summary>
        internal static void GanNutMat(KryptonTextBox oMk, CheckBox hienMk, float k)
        {
            int co = (int)Math.Round(18 * k);
            _anhMat ??= Module_BieuTuongMenu.Ve("Mat", co, MauBieuTuong);
            _anhMatTat ??= Module_BieuTuongMenu.Ve("MatTat", co, MauBieuTuong);
            var pad = oMk.StateCommon.Content.Padding;
            oMk.StateCommon.Content.Padding = new Padding(pad.Left, pad.Top, (int)Math.Round(40 * k), pad.Bottom);
            var nut = new NutMatF1(oMk) { Size = new Size((int)Math.Round(30 * k), (int)Math.Round(30 * k)) };
            void CapNhat() { nut.Anh = hienMk.Checked ? _anhMatTat : _anhMat; }
            CapNhat();
            // Bấm con mắt = bấm ô tick "Hiện mật khẩu" (đã ẩn): CheckedChanged gốc đổi ký tự che + lưu CSDL như cũ
            nut.Click += (s, e) => { hienMk.Checked = !hienMk.Checked; oMk.Focus(); };
            hienMk.CheckedChanged += (s, e) => CapNhat();
        }
        /// <summary>Nút con mắt tự vẽ: nền cùng màu nền ô nhập (kể cả khi ô tô đỏ vì bỏ trống), hover = tròn xám nhạt.</summary>
        [System.ComponentModel.DesignerCategory("Code")]
        private sealed class NutMatF1 : Control
        {
            private readonly KryptonTextBox _o;
            private bool _hover;
            private Image? _anh;
            public Image? Anh { get => _anh; set { _anh = value; Invalidate(); } }
            public NutMatF1(KryptonTextBox o)
            {
                _o = o;
                SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
                SetStyle(ControlStyles.Selectable, false);
                TabStop = false;
                Cursor = Cursors.Hand;
                new ToolTip().SetToolTip(this, "Hiện / ẩn mật khẩu");
                o.LocationChanged += (s, e) => DatViTri();
                o.SizeChanged += (s, e) => DatViTri();
                o.VisibleChanged += (s, e) => Visible = o.Visible;
                o.TextChanged += (s, e) => Invalidate();     // nền ô đổi (tô đỏ khi bỏ trống / trả trắng) => vẽ lại theo
                o.ParentChanged += (s, e) => GanCha();
                GanCha();
            }
            private void GanCha()
            {
                if (_o.Parent == null || Parent == _o.Parent) { DatViTri(); return; }
                Parent?.Controls.Remove(this);
                _o.Parent.Controls.Add(this);
                DatViTri();
            }
            private void DatViTri()
            {
                if (Parent == null) return;
                int le = (int)Math.Round(6 * DeviceDpi / 96f);
                Location = new Point(_o.Right - Width - le, _o.Top + (_o.Height - Height) / 2);
                BringToFront();
            }
            // Kích thước được gán SAU constructor (và đổi theo DPI) => tính lại vị trí mỗi lần đổi cỡ
            protected override void OnSizeChanged(EventArgs e) { base.OnSizeChanged(e); DatViTri(); }
            protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); _hover = true; Invalidate(); }
            protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); _hover = false; Invalidate(); }
            protected override void OnPaintBackground(PaintEventArgs e)
            {
                Color nen = _o.StateCommon.Back.Color1;
                e.Graphics.Clear(nen.IsEmpty || nen.A == 0 ? Color.White : nen);
            }
            protected override void OnPaint(PaintEventArgs e)
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                if (_hover)
                {
                    using var b = new SolidBrush(Color.FromArgb(241, 245, 249));
                    g.FillEllipse(b, 0, 0, Width - 1, Height - 1);
                }
                if (_anh != null)
                    g.DrawImage(_anh, (Width - _anh.Width) / 2, (Height - _anh.Height) / 2, _anh.Width, _anh.Height);
            }
        }
        // ---------------- Nút ----------------
        internal static void NutChinh(KryptonButton b, float k)
        {
            var font = new Font(Module_HeThong.TenFontHeThongDam, 11F, FontStyle.Regular);
            Dat(b.StateCommon.Back, b.StateCommon.Border, b.StateCommon.Content, MauChinh, MauChinh, Color.White, font);
            Dat(b.StateNormal.Back, b.StateNormal.Border, b.StateNormal.Content, MauChinh, MauChinh, Color.White, font);
            Dat(b.OverrideDefault.Back, b.OverrideDefault.Border, b.OverrideDefault.Content, MauChinh, MauChinh, Color.White, font);
            Dat(b.OverrideFocus.Back, b.OverrideFocus.Border, b.OverrideFocus.Content, MauChinh, MauChinh, Color.White, font);
            Dat(b.StateTracking.Back, b.StateTracking.Border, b.StateTracking.Content, MauChinhHover, MauChinhHover, Color.White, font);
            Dat(b.StatePressed.Back, b.StatePressed.Border, b.StatePressed.Content, MauChinhNhan, MauChinhNhan, Color.White, font);
            // Đang xác thực (nút bị khóa): tím nhạt, chữ trắng "Đang đăng nhập..." vẫn đọc rõ (Krypton mặc định xám)
            Dat(b.StateDisabled.Back, b.StateDisabled.Border, b.StateDisabled.Content, MauChinhKhoa, MauChinhKhoa, Color.White, font);
            b.StateCommon.Border.Rounding = 10F;
            b.StateCommon.Border.Width = 1;
            b.StateCommon.Border.DrawBorders = PaletteDrawBorders.All;
        }
        internal static void NutVien(KryptonButton b, float k)
        {
            var font = new Font(Module_HeThong.TenFontHeThong, 10F, FontStyle.Regular);
            Color chu = Color.FromArgb(71, 85, 105);
            Dat(b.StateCommon.Back, b.StateCommon.Border, b.StateCommon.Content, Color.White, MauVienNhat, chu, font);
            Dat(b.StateNormal.Back, b.StateNormal.Border, b.StateNormal.Content, Color.White, MauVienNhat, chu, font);
            Dat(b.OverrideDefault.Back, b.OverrideDefault.Border, b.OverrideDefault.Content, Color.White, MauVienNhat, chu, font);
            Dat(b.OverrideFocus.Back, b.OverrideFocus.Border, b.OverrideFocus.Content, Color.White, MauVienNhat, chu, font);
            Dat(b.StateTracking.Back, b.StateTracking.Border, b.StateTracking.Content, Color.FromArgb(248, 250, 252), MauVienThuong, chu, font);
            Dat(b.StatePressed.Back, b.StatePressed.Border, b.StatePressed.Content, Color.FromArgb(241, 245, 249), MauVienThuong, chu, font);
            b.StateCommon.Border.Rounding = 10F;
            b.StateCommon.Border.Width = 1;
            b.StateCommon.Border.DrawBorders = PaletteDrawBorders.All;
        }
        private static void Dat(PaletteBack back, PaletteBorder vien, PaletteContent noiDung, Color mauNen, Color mauVien, Color mauChu, Font font)
        {
            back.ColorStyle = PaletteColorStyle.Solid;
            back.Color1 = mauNen; back.Color2 = mauNen;
            vien.Color1 = mauVien; vien.Color2 = mauVien;
            noiDung.ShortText.Color1 = mauChu; noiDung.ShortText.Color2 = mauChu;
            noiDung.ShortText.Font = font;
        }
    }
}

// ════════════════════ Phần gộp từ Module_GiaoDien_1_1_HeThong_DangNhapWeb.cs (2026-12-09) ════════════════════
namespace PhanMemThiDua2026
{
    /// <summary>
    /// Màn hình đăng nhập (Form1_1_HeThong_DangNhap) kiểu "Hiện đại", bố cục như trang đăng nhập web:
    ///  - Bên phải (nền trắng): nút thu nhỏ / đóng, tên phần mềm (xanh lá đậm), 2 ô nhập viền mảnh, "Quên mật khẩu?" cùng hàng nhãn Mật khẩu, hàng nút Thoát + Đăng nhập bằng nhau, liên kết đăng ký.
    ///  - Bên trái: tranh bo góc tự vẽ (các ngôi sao đồng tâm tỏa ra từ logo), lời chào, chế độ + phiên bản phần mềm.
    ///  - Viền + quầng sáng ô nhập và màu nút chuyển dần khi rê chuột / chọn; lỗi nhập hiện ngay dưới ô, không bật hộp thoại.
    ///  - Vòng quay trên nút lúc đang đăng nhập vẽ ở LUỒNG RIÊNG nên vẫn quay đều khi luồng giao diện bận dựng khung chính.
    /// Kiểu "Cổ điển" dùng Module_GiaoDien_1_1_HeThong_DangNhap.
    /// CHỈ TRÌNH BÀY: không đổi tên / sự kiện / logic đăng nhập; mọi phần có try/catch riêng.
    /// Tranh nền chỉ dựng 1 lần rồi giữ ảnh; không có bộ đếm nào chạy khi người dùng không thao tác.
    /// </summary>
    internal sealed class Module_GiaoDien_1_1_HeThong_DangNhapWeb
    {
        // Đơn vị thiết kế (96 DPI)
        private const int RongForm = 880, CaoForm = 540;
        private const int RongTranh = 330, LeTranh = 12;
        private const int XCot = LeTranh + RongTranh + 59, RongCot = 420;
        private const int CaoO = 46, LeQuang = 4;          // ô nhập cao 46, chừa 4 quanh ô cho quầng sáng khi chọn
        private static readonly Color MauTenPhanMem = Color.FromArgb(22, 101, 52);   // xanh lá cây đậm
        private static readonly Color MauTieuDe = Color.FromArgb(15, 23, 42);
        internal static readonly Color MauPhu = Color.FromArgb(100, 116, 139);
        internal static readonly Color MauNhan = Color.FromArgb(51, 65, 85);
        private static readonly Color MauVien = Color.FromArgb(203, 213, 225);
        private static readonly Color MauVienRe = Color.FromArgb(148, 163, 184);
        private static readonly Color MauLoi = Color.FromArgb(220, 38, 38);

        private readonly TranhNen _tranh;
        private readonly KhungO _khungTen, _khungMk;
        private readonly NutChuyenMau _nutChinh;
        private readonly KryptonButton _dangNhap;
        private readonly Label _loi;
        private readonly LinkLabel[] _lienKet;
        private readonly VongQuay _vongQuay;

        public Module_GiaoDien_1_1_HeThong_DangNhapWeb(Form f, Control trai, PictureBox logo, Label chaoMung, Label moTa,
            Panel nen, Label tieuDe, Label phuDe, Label nhanTen, KryptonTextBox oTen, Label nhanMk, KryptonTextBox oMk,
            CheckBox hienMk, LinkLabel quenMk, KryptonButton dangNhap, KryptonButton thoat, LinkLabel dangKy,
            Label thongBaoPhienBan, Label phienBan, Label dong, Label thuNho, MouseEventHandler keoForm)
        {
            float k = f.DeviceDpi / 96f;
            int P(float v) => (int)Math.Round(v * k);
            Rectangle O(float x, float y, float w, float h) => new(P(x), P(y), P(w), P(h));
            _dangNhap = dangNhap;
            _lienKet = new[] { quenMk, dangKy };
            _tranh = new TranhNen(chaoMung.Text, moTa.Text);
            _khungTen = new KhungO(oTen, "NguoiDung") { TabIndex = oTen.TabIndex };
            _khungMk = new KhungO(oMk, "KhoaMK") { TabIndex = oMk.TabIndex };
            _nutChinh = new NutChuyenMau(dangNhap);
            _vongQuay = new VongQuay { Visible = false };
            _loi = new Label { Visible = false };
            f.SuspendLayout();
            nen.SuspendLayout();
            try
            {
                Chay("khung", () =>
                {
                    f.Padding = new Padding(0);
                    f.BackColor = Color.White;
                    nen.BackColor = Color.White;
                    trai.Visible = false;                    // khung trang trí của kiểu Cổ điển: không dùng
                    f.ClientSize = new Size(P(RongForm), P(CaoForm));
                });
                Chay("tranh", () =>
                {
                    _tranh.Bounds = O(LeTranh, LeTranh, RongTranh, CaoForm - 2 * LeTranh);
                    _tranh.MouseDown += keoForm;
                    nen.Controls.Add(_tranh);
                    _tranh.Controls.Add(logo);
                    logo.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                    logo.BackColor = Color.Transparent;
                    logo.Bounds = O(TranhNen.XSao - 92, TranhNen.YSao - 62, 184, 124);
                });
                Chay("nut cua so", () =>
                {
                    NutCuaSo(dong, true);
                    NutCuaSo(thuNho, false);
                    dong.Bounds = O(RongForm - 12 - 34, 12, 34, 30);
                    thuNho.Bounds = O(RongForm - 12 - 34 - 4 - 34, 12, 34, 30);
                });
                Chay("chu", () =>
                {
                    Chu(tieuDe, 17F, true, MauTenPhanMem, ContentAlignment.MiddleLeft, O(XCot - 5, 88, RongCot + 26, 36));
                    Chu(phuDe, 10F, false, MauPhu, ContentAlignment.MiddleLeft, O(XCot - 2, 126, RongCot, 22));
                    Chu(nhanTen, 9.5F, true, MauNhan, ContentAlignment.MiddleLeft, O(XCot - 2, 176, RongCot, 22));
                    Chu(nhanMk, 9.5F, true, MauNhan, ContentAlignment.MiddleLeft, O(XCot - 2, 262, RongCot / 2f, 22));
                    Chu(_loi, 9F, false, MauLoi, ContentAlignment.MiddleLeft, O(XCot - 2, 340, RongCot + 4, 24));
                    nen.Controls.Add(_loi);
                });
                Chay("o nhap", () =>
                {
                    nen.Controls.Add(_khungTen);
                    nen.Controls.Add(_khungMk);
                    _khungTen.Bounds = O(XCot - LeQuang, 202 - LeQuang, RongCot + 2 * LeQuang, CaoO + 2 * LeQuang);
                    _khungMk.Bounds = O(XCot - LeQuang, 288 - LeQuang, RongCot + 2 * LeQuang, CaoO + 2 * LeQuang);
                    hienMk.Visible = false;   // thay bằng nút con mắt trong ô mật khẩu (vẫn bật/tắt chính ô tick này)
                    Module_GiaoDien_1_1_HeThong_DangNhap.GanNutMat(oMk, hienMk, k);
                    oTen.TextChanged += (s, e) => XoaLoi();
                    oMk.TextChanged += (s, e) => XoaLoi();
                });
                Chay("lien ket", () =>
                {
                    Chu(quenMk, 9.5F, false, MauPhu, ContentAlignment.MiddleRight, O(XCot + RongCot / 2f, 262, RongCot / 2f + 3, 22));
                    Chu(dangKy, 9.5F, true, MauPhu, ContentAlignment.MiddleCenter, O(XCot, 430, RongCot, 24));
                });
                Chay("nut", () =>
                {
                    const int khe = 16, rongNut = (RongCot - khe) / 2;
                    thoat.Bounds = O(XCot, 370, rongNut, 46);
                    dangNhap.Bounds = O(XCot + rongNut + khe, 370, rongNut, 46);
                    new NutChuyenMau(thoat).DatMau(Color.FromArgb(241, 245, 249), Color.FromArgb(226, 232, 240), MauVien, MauNhan, MauVien);
                    int co = P(18);
                    _vongQuay.Bounds = new Rectangle(dangNhap.Left + P(10), dangNhap.Top + (dangNhap.Height - co) / 2, co, co);
                    nen.Controls.Add(_vongQuay);
                    _vongQuay.BringToFront();
                });
                Chay("phien ban", () =>
                {
                    int y = CaoForm - 2 * LeTranh;      // đáy tranh
                    Chu(thongBaoPhienBan, 9F, true, Color.White, ContentAlignment.MiddleLeft, O(TranhNen.XChu - 3, y - 62, RongTranh - 2 * TranhNen.XChu, 20));
                    Chu(phienBan, 9F, false, TranhNen.MauChuPhu, ContentAlignment.MiddleLeft, O(TranhNen.XChu - 3, y - 41, RongTranh - 2 * TranhNen.XChu, 20));
                    foreach (var lb in new[] { thongBaoPhienBan, phienBan })
                    {
                        _tranh.Controls.Add(lb);
                        lb.BackColor = Color.Transparent;
                    }
                });
                Chay("mau", () => DatTanBinh(false));
            }
            finally
            {
                nen.ResumeLayout(true);
                f.ResumeLayout(true);
            }
        }
        private static void Chay(string ten, Action a)
        {
            try { a(); }
            catch (Exception ex) { Debug.WriteLine("[GiaoDienDangNhapWeb] " + ten + ": " + ex.Message); }
        }
        private static void Chu(Label lb, float co, bool dam, Color mau, ContentAlignment can, Rectangle o)
        {
            lb.AutoSize = false;
            lb.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            lb.BackColor = Color.White;
            lb.Font = new Font(dam ? Module_HeThong.TenFontHeThongDam : Module_HeThong.TenFontHeThong, co, FontStyle.Regular);
            lb.ForeColor = mau;
            lb.TextAlign = can;
            lb.Bounds = o;
        }
        // ---------------- Form gọi ----------------
        /// <summary>Tân binh / Học viên: tông xanh lá; CBCS: tông xanh dương.</summary>
        public void DatTanBinh(bool tanBinh)
        {
            Color chinh = tanBinh ? Color.FromArgb(4, 120, 87) : Color.FromArgb(37, 99, 235);
            Color re = tanBinh ? Color.FromArgb(6, 95, 70) : Color.FromArgb(29, 78, 216);
            Color nhan = tanBinh ? Color.FromArgb(6, 78, 59) : Color.FromArgb(30, 64, 175);
            _tranh.DatTanBinh(tanBinh);
            _khungTen.DatMauChinh(chinh);
            _khungMk.DatMauChinh(chinh);
            _nutChinh.DatMau(chinh, re, nhan, Color.White, Tron(chinh, Color.White, 0.55f));
            _vongQuay.BackColor = re;                 // nút bị khóa lúc đang đăng nhập dùng đúng màu này
            foreach (var lk in _lienKet) { lk.LinkColor = chinh; lk.VisitedLinkColor = chinh; lk.ActiveLinkColor = nhan; }
        }
        /// <summary>Hiện lỗi ngay dưới ô mật khẩu và viền đỏ các ô liên quan; tự mất khi người dùng gõ tiếp.</summary>
        public void BaoLoi(string noiDung, bool oTen, bool oMk)
        {
            _khungTen.DatLoi(oTen);
            _khungMk.DatLoi(oMk);
            _loi.Text = noiDung;
            _loi.Visible = true;
        }
        public void XoaLoi()
        {
            _loi.Visible = false;
            _khungTen.DatLoi(false);
            _khungMk.DatLoi(false);
        }
        /// <summary>Bật / tắt vòng quay trên nút Đăng nhập (gọi sau khi đã đổi chữ nút).</summary>
        public void DangXuLy(bool bat)
        {
            try
            {
                if (bat)
                {
                    int rongChu = TextRenderer.MeasureText(_dangNhap.Values.Text, _dangNhap.StateCommon.Content.ShortText.Font).Width;
                    _vongQuay.Left = _dangNhap.Left + (_dangNhap.Width - rongChu) / 2 - _vongQuay.Width * 3 / 2;
                }
                _vongQuay.Visible = bat;
            }
            catch (Exception ex) { Debug.WriteLine("[GiaoDienDangNhapWeb] vong quay: " + ex.Message); }
        }
        // ---------------- Chuyển động ----------------
        private static Color Tron(Color a, Color b, float t) => Color.FromArgb(
            (int)(a.R + (b.R - a.R) * t), (int)(a.G + (b.G - a.G) * t), (int)(a.B + (b.B - a.B) * t));
        /// <summary>
        /// Giá trị 0..1 chạy dần về đích. Tính theo đồng hồ nên luồng giao diện bận thì bỏ khung hình chứ không kéo dài;
        /// tới đích là dừng bộ đếm. Windows tắt hiệu ứng / Remote Desktop => nhảy thẳng tới đích.
        /// </summary>
        private sealed class ChuyenDong : IDisposable
        {
            private const float ThoiGianMs = 150f;
            private readonly System.Windows.Forms.Timer _dem = new() { Interval = 15 };
            private readonly Action _ve;
            private float _tu, _den;
            private long _batDau;
            public float GiaTri { get; private set; }
            public ChuyenDong(Action ve)
            {
                _ve = ve;
                _dem.Tick += (s, e) => Buoc();
            }
            public void DenDich(bool bat)
            {
                float den = bat ? 1f : 0f;
                if (den == _den) return;
                _tu = GiaTri; _den = den;
                _batDau = Stopwatch.GetTimestamp();
                if (SystemInformation.UIEffectsEnabled && !SystemInformation.TerminalServerSession) { _dem.Start(); return; }
                GiaTri = den;
                _ve();
            }
            private void Buoc()
            {
                float t = Math.Min(1f, (float)Stopwatch.GetElapsedTime(_batDau).TotalMilliseconds / ThoiGianMs);
                if (t >= 1f) _dem.Stop();
                GiaTri = _tu + (_den - _tu) * (1f - (1f - t) * (1f - t) * (1f - t));
                _ve();
            }
            public void Dispose() => _dem.Dispose();
        }
        // ---------------- Ô nhập ----------------
        /// <summary>Khung ô nhập tự vẽ: viền mảnh + biểu tượng, quầng sáng hiện dần khi chọn. Ô Krypton bên trong không viền.</summary>
        [System.ComponentModel.DesignerCategory("Code")]
        private sealed class KhungO : Panel
        {
            private readonly KryptonTextBox _o;
            private readonly string _bieuTuong;
            private readonly ChuyenDong _chon, _re;
            private Color _mauChinh = Color.RoyalBlue;
            private Bitmap? _anhThuong, _anhChon;
            private bool _loi;
            public KhungO(KryptonTextBox o, string bieuTuong)
            {
                _o = o; _bieuTuong = bieuTuong;
                _chon = new ChuyenDong(Invalidate);
                _re = new ChuyenDong(Invalidate);
                SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
                BackColor = Color.White;
                Cursor = Cursors.IBeam;
                o.StateCommon.Back.Color1 = Color.White;
                o.StateCommon.Border.DrawBorders = PaletteDrawBorders.None;
                o.StateCommon.Border.Rounding = 0F;
                o.StateCommon.Content.Font = new Font(Module_HeThong.TenFontHeThong, 11F, FontStyle.Regular);
                o.StateCommon.Content.Color1 = MauTieuDe;
                o.StateCommon.Content.Padding = new Padding(0);
                o.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                Controls.Add(o);
                o.Enter += (s, e) => _chon.DenDich(true);
                o.Leave += (s, e) => _chon.DenDich(false);
                o.SizeChanged += (s, e) => XepO();
                MouseEnter += (s, e) => _re.DenDich(true);
                MouseLeave += (s, e) => _re.DenDich(ClientRectangle.Contains(PointToClient(MousePosition)));   // sang ô chữ bên trong vẫn tính là đang rê
                MouseDown += (s, e) => _o.Focus();
                o.MouseLeave += (s, e) => _re.DenDich(ClientRectangle.Contains(PointToClient(MousePosition)));
            }
            private float K => Height / (float)(CaoO + 2 * LeQuang);
            public void DatMauChinh(Color mau) { _mauChinh = mau; BoAnh(); Invalidate(); }
            public void DatLoi(bool loi) { if (_loi == loi) return; _loi = loi; Invalidate(); }
            protected override void OnSizeChanged(EventArgs e) { base.OnSizeChanged(e); BoAnh(); XepO(); }
            private void XepO()
            {
                int trai = (int)Math.Round((LeQuang + 44) * K), phai = (int)Math.Round((LeQuang + 6) * K);
                _o.SetBounds(trai, (Height - _o.Height) / 2, Math.Max(10, Width - trai - phai), 0, BoundsSpecified.Location | BoundsSpecified.Width);
            }
            private void BoAnh()
            {
                _anhThuong?.Dispose(); _anhChon?.Dispose();
                _anhThuong = _anhChon = null;
            }
            protected override void OnPaint(PaintEventArgs e)
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                float k = K, t = _chon.GiaTri, le = LeQuang * k;
                Color nhan = _loi ? MauLoi : _mauChinh;
                var o = new RectangleF(le, le, Width - 2 * le - 1, Height - 2 * le - 1);
                if (t > 0.01f)
                {
                    var q = RectangleF.Inflate(o, le * 0.8f * t, le * 0.8f * t);
                    using var duongQ = Module_HinhVe.BoGocBanKinhThuc(q, (10 + 3 * t) * k);
                    using var coQ = new SolidBrush(Color.FromArgb((int)(42 * t), nhan));
                    g.FillPath(coQ, duongQ);
                }
                using (var duong = Module_HinhVe.BoGocBanKinhThuc(o, 10 * k))
                using (var co = new SolidBrush(Color.White))
                using (var but = new Pen(_loi ? MauLoi : Tron(Tron(MauVien, MauVienRe, _re.GiaTri), nhan, t), k * (1f + 0.4f * t)))
                {
                    g.FillPath(co, duong);
                    g.DrawPath(but, duong);
                }
                int coAnh = (int)Math.Round(18 * k);
                _anhThuong ??= Module_BieuTuongMenu.Ve(_bieuTuong, coAnh, MauVienRe);
                _anhChon ??= Module_BieuTuongMenu.Ve(_bieuTuong, coAnh, _mauChinh);
                g.DrawImage(t > 0.5f ? _anhChon : _anhThuong, (int)Math.Round(le + 15 * k), (Height - coAnh) / 2, coAnh, coAnh);
            }
            protected override void Dispose(bool disposing)
            {
                if (disposing) { _chon.Dispose(); _re.Dispose(); BoAnh(); }
                base.Dispose(disposing);
            }
        }
        // ---------------- Nút ----------------
        /// <summary>Nút Krypton phẳng bo góc, màu nền chuyển dần khi rê chuột.</summary>
        private sealed class NutChuyenMau
        {
            private readonly KryptonButton _b;
            private readonly ChuyenDong _re;
            private readonly Font _font = new(Module_HeThong.TenFontHeThongDam, 11F, FontStyle.Regular);
            private Color _thuong, _mauRe, _vienChon;
            private bool _chonBangPhim;   // chỉ viền "đang chọn" khi tới nút bằng bàn phím (Tab); bấm chuột thì không viền
            public NutChuyenMau(KryptonButton b)
            {
                _b = b;
                _re = new ChuyenDong(ToMau);
                b.MouseEnter += (s, e) => _re.DenDich(true);
                b.MouseLeave += (s, e) => _re.DenDich(false);
                b.GotFocus += (s, e) => { _chonBangPhim = Control.MouseButtons == MouseButtons.None; ToMau(); };
                b.LostFocus += (s, e) => { _chonBangPhim = false; ToMau(); };
                b.MouseDown += (s, e) => { if (_chonBangPhim) { _chonBangPhim = false; ToMau(); } };
                b.Disposed += (s, e) => _re.Dispose();
            }
            public void DatMau(Color thuong, Color re, Color nhan, Color chu, Color vienChon)
            {
                _thuong = thuong; _mauRe = re; _vienChon = vienChon;
                void Kieu(PaletteBack nen, PaletteBorder vien, PaletteContent nd)
                {
                    nen.ColorStyle = PaletteColorStyle.Solid;
                    vien.DrawBorders = PaletteDrawBorders.All;
                    vien.Width = vien == _b.OverrideDefault.Border || vien == _b.OverrideFocus.Border ? 2 : 1;
                    vien.Rounding = 10F;
                    nd.ShortText.Color1 = chu; nd.ShortText.Color2 = chu;
                    nd.ShortText.Font = _font;
                }
                Kieu(_b.StateCommon.Back, _b.StateCommon.Border, _b.StateCommon.Content);
                Kieu(_b.StateNormal.Back, _b.StateNormal.Border, _b.StateNormal.Content);
                Kieu(_b.StateTracking.Back, _b.StateTracking.Border, _b.StateTracking.Content);
                Kieu(_b.StatePressed.Back, _b.StatePressed.Border, _b.StatePressed.Content);
                Kieu(_b.StateDisabled.Back, _b.StateDisabled.Border, _b.StateDisabled.Content);
                Kieu(_b.OverrideDefault.Back, _b.OverrideDefault.Border, _b.OverrideDefault.Content);
                Kieu(_b.OverrideFocus.Back, _b.OverrideFocus.Border, _b.OverrideFocus.Content);
                Dat(_b.StatePressed.Back, _b.StatePressed.Border, nhan);
                Dat(_b.StateDisabled.Back, _b.StateDisabled.Border, re);
                ToMau();
            }
            private void ToMau()
            {
                if (_b.IsDisposed) return;
                Color m = Tron(_thuong, _mauRe, _re.GiaTri);
                Dat(_b.StateCommon.Back, _b.StateCommon.Border, m);
                Dat(_b.StateNormal.Back, _b.StateNormal.Border, m);
                Dat(_b.StateTracking.Back, _b.StateTracking.Border, m);
                Dat(_b.OverrideDefault.Back, _b.OverrideDefault.Border, m);
                Dat(_b.OverrideFocus.Back, _b.OverrideFocus.Border, m);
                if (!_b.Focused || !_chonBangPhim) return;
                // Đi bằng phím Tab vẫn thấy nút đang chọn. Nút được chọn cũng thành nút mặc định nên OverrideDefault đè lên OverrideFocus => đặt cả hai
                foreach (var vien in new[] { _b.OverrideDefault.Border, _b.OverrideFocus.Border }) { vien.Color1 = _vienChon; vien.Color2 = _vienChon; }
            }
            private static void Dat(PaletteBack nen, PaletteBorder vien, Color m)
            {
                nen.Color1 = m; nen.Color2 = m;
                vien.Color1 = m; vien.Color2 = m;
            }
        }
        /// <summary>Nút đóng / thu nhỏ: chữ của nhãn được thay bằng nét tự vẽ, rê chuột hiện nền bo góc.</summary>
        private static void NutCuaSo(Label lb, bool dong)
        {
            lb.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            lb.BackColor = Color.White;
            lb.Text = "";
            lb.AccessibleName = dong ? "Đóng" : "Thu nhỏ";
            var re = new ChuyenDong(lb.Invalidate);
            lb.MouseEnter += (s, e) => re.DenDich(true);
            lb.MouseLeave += (s, e) => re.DenDich(false);
            lb.Disposed += (s, e) => re.Dispose();
            lb.Paint += (s, e) =>
            {
                var g = e.Graphics;
                float k = lb.Height / 30f, cx = lb.Width / 2f, cy = lb.Height / 2f, r = 4.5f * k;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (var duong = Module_HinhVe.BoGocBanKinhThuc(new RectangleF(0, 0, lb.Width - 1, lb.Height - 1), 8 * k))
                using (var co = new SolidBrush(Tron(Color.White, dong ? MauLoi : Color.FromArgb(226, 232, 240), re.GiaTri)))
                    g.FillPath(co, duong);
                using var but = new Pen(dong ? Tron(MauPhu, Color.White, re.GiaTri) : MauPhu, 1.4f * k) { StartCap = LineCap.Round, EndCap = LineCap.Round };
                if (!dong) { g.DrawLine(but, cx - r, cy, cx + r, cy); return; }
                g.DrawLine(but, cx - r, cy - r, cx + r, cy + r);
                g.DrawLine(but, cx - r, cy + r, cx + r, cy - r);
            };
        }
        // ---------------- Tranh nền ----------------
        /// <summary>Tranh bo góc bên phải. Dựng 1 lần thành ảnh theo kích thước + tông màu, các lần vẽ sau chỉ chép ảnh.</summary>
        [System.ComponentModel.DesignerCategory("Code")]
        private sealed class TranhNen : Panel
        {
            public const int XSao = RongTranh / 2, YSao = 178;     // tâm các ngôi sao = tâm logo
            public const int XChu = 28;
            public static readonly Color MauChuPhu = Color.FromArgb(226, 236, 250);
            private readonly string _chaoMung, _moTa;
            private bool _tanBinh;
            private Bitmap? _anh;
            public TranhNen(string chaoMung, string moTa)
            {
                _chaoMung = chaoMung; _moTa = moTa;
                SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true);
                AccessibleName = chaoMung;
            }
            public void DatTanBinh(bool tanBinh)
            {
                if (_tanBinh == tanBinh) return;
                _tanBinh = tanBinh;
                BoAnh();
                Invalidate(true);
            }
            private void BoAnh() { _anh?.Dispose(); _anh = null; }
            protected override void OnSizeChanged(EventArgs e) { base.OnSizeChanged(e); BoAnh(); Invalidate(true); }
            // Đăng nhập xong form chỉ ẩn chứ không đóng => trả ảnh nền (~1 MB ở 125%); hiện lại thì dựng lại
            protected override void OnVisibleChanged(EventArgs e) { base.OnVisibleChanged(e); if (!Visible) BoAnh(); }
            // Logo và 2 nhãn trong suốt cũng gọi hàm này để lấy nền phía sau chúng
            protected override void OnPaintBackground(PaintEventArgs e)
            {
                if (Width < 2 || Height < 2) return;
                _anh ??= Dung();
                e.Graphics.DrawImage(_anh, 0, 0, _anh.Width, _anh.Height);
            }
            private Bitmap Dung()
            {
                int w = Width, h = Height;
                float k = w / (float)RongTranh;
                using var mau = new Bitmap(w, h, PixelFormat.Format32bppPArgb);
                using (var g = Graphics.FromImage(mau)) VeTranh(g, w, h, k);
                var kq = new Bitmap(w, h, PixelFormat.Format32bppPArgb);
                using (var g = Graphics.FromImage(kq))
                {
                    g.Clear(Color.White);
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.PixelOffsetMode = PixelOffsetMode.Half;
                    using var duong = Module_HinhVe.BoGocBanKinhThuc(new RectangleF(0, 0, w, h), 18 * k);
                    using var co = new TextureBrush(mau);
                    g.FillPath(co, duong);
                }
                return kq;
            }
            private void VeTranh(Graphics g, int w, int h, float k)
            {
                Color tren = _tanBinh ? Color.FromArgb(5, 150, 105) : Color.FromArgb(37, 99, 235);
                Color duoi = _tanBinh ? Color.FromArgb(6, 60, 48) : Color.FromArgb(20, 40, 120);
                Color sang = _tanBinh ? Color.FromArgb(110, 231, 183) : Color.FromArgb(125, 211, 252);
                using (var co = new LinearGradientBrush(new Rectangle(-1, -1, w + 2, h + 2), tren, duoi, 75f)) g.FillRectangle(co, 0, 0, w, h);
                g.SmoothingMode = SmoothingMode.AntiAlias;
                float cx = XSao * k, cy = YSao * k;
                // Sao đồng tâm: khoảng cách giãn dần, nhạt dần ra ngoài
                float bk = 128 * k, buoc = 24 * k;
                for (int i = 0; i < 15; i++)
                {
                    using var but = new Pen(Color.FromArgb(Math.Max(10, 92 - i * 7), sang), 1.25f * k) { LineJoin = LineJoin.Round };
                    g.DrawPolygon(but, Module_HinhVe.Sao(cx, cy, bk, bk * 0.5f));
                    bk += buoc; buoc *= 1.1f;
                }
                // Quầng sáng sau logo
                using (var duong = new GraphicsPath())
                {
                    float q = 170 * k;
                    duong.AddEllipse(cx - q, cy - q, 2 * q, 2 * q);
                    using var co = new PathGradientBrush(duong) { CenterColor = Color.FromArgb(150, sang), SurroundColors = new[] { Color.FromArgb(0, sang) } };
                    g.FillPath(co, duong);
                }
                // Nền tối dần phía dưới để chữ dễ đọc
                var day = new Rectangle(0, (int)(h - 270 * k), w, (int)(270 * k) + 1);
                using (var co = new LinearGradientBrush(new Rectangle(day.X, day.Y - 1, day.Width, day.Height + 2), Color.FromArgb(0, duoi), Color.FromArgb(235, duoi), 90f))
                    g.FillRectangle(co, day);
                int x = (int)(XChu * k), rong = w - 2 * x;
                const TextFormatFlags cach = TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix;
                using var fLon = new Font(Module_HeThong.TenFontHeThongDam, 26 * k, FontStyle.Regular, GraphicsUnit.Pixel);
                using var fNho = new Font(Module_HeThong.TenFontHeThong, 14 * k, FontStyle.Regular, GraphicsUnit.Pixel);
                TextRenderer.DrawText(g, _chaoMung, fLon, new Rectangle(x, (int)(h - 182 * k), rong, (int)(40 * k)), Color.White, cach);
                TextRenderer.DrawText(g, _moTa, fNho, new Rectangle(x, (int)(h - 140 * k), rong, (int)(48 * k)), MauChuPhu, cach);
                // Kẻ mảnh ngăn lời chào với chế độ / phiên bản
                using var ke = new Pen(Color.FromArgb(60, Color.White), k);
                g.DrawLine(ke, x, h - 78 * k, w - x, h - 78 * k);
            }
            protected override void Dispose(bool disposing)
            {
                if (disposing) BoAnh();
                base.Dispose(disposing);
            }
        }
        // ---------------- Vòng quay ----------------
        /// <summary>
        /// Vòng quay nhỏ lúc đang đăng nhập. Luồng giao diện khi đó bận dựng khung chính (bộ đếm WinForms sẽ giật),
        /// nên một luồng nền chép các khung hình dựng sẵn thẳng lên cửa sổ của control. Ẩn / hủy control => luồng dừng hẳn trước.
        /// </summary>
        [System.ComponentModel.DesignerCategory("Code")]
        private sealed class VongQuay : Control
        {
            private const int SoKhung = 45, NhipMs = 16;
            private Thread? _luong;
            private ManualResetEventSlim? _dung;
            public VongQuay()
            {
                SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.Opaque, true);
                SetStyle(ControlStyles.Selectable, false);
                TabStop = false;
            }
            protected override void OnVisibleChanged(EventArgs e)
            {
                base.OnVisibleChanged(e);
                if (Visible && IsHandleCreated) BatDau(); else Dung();
            }
            protected override void OnHandleDestroyed(EventArgs e) { Dung(); base.OnHandleDestroyed(e); }
            protected override void OnPaint(PaintEventArgs e)
            {
                if (_luong == null) VeKhung(e.Graphics, Width, BackColor, 0);   // đang quay: luồng kia tự vẽ lại trong 16 ms
            }
            private void BatDau()
            {
                if (_luong != null) return;
                IntPtr cuaSo = Handle;
                int co = Width;
                Color nen = BackColor;
                var dung = _dung = new ManualResetEventSlim(false);
                _luong = new Thread(() => Quay(cuaSo, co, nen, dung)) { IsBackground = true, Name = "VongQuayDangNhap", Priority = ThreadPriority.AboveNormal };
                _luong.Start();
            }
            private void Dung()
            {
                if (_luong == null) return;
                _dung!.Set();
                _luong.Join();           // luồng kia không gọi về luồng giao diện nên không thể chờ lẫn nhau
                _dung.Dispose();
                _luong = null; _dung = null;
            }
            private static void Quay(IntPtr cuaSo, int co, Color nen, ManualResetEventSlim dung)
            {
                var khung = new Bitmap?[SoKhung];
                try
                {
                    using var g = Graphics.FromHwnd(cuaSo);
                    long batDau = Stopwatch.GetTimestamp();
                    do
                    {
                        int i = (int)(Stopwatch.GetElapsedTime(batDau).TotalMilliseconds / NhipMs) % SoKhung;
                        if (khung[i] == null)
                        {
                            khung[i] = new Bitmap(co, co, PixelFormat.Format32bppPArgb);
                            using var gk = Graphics.FromImage(khung[i]!);
                            VeKhung(gk, co, nen, i * 360f / SoKhung);
                        }
                        g.DrawImage(khung[i]!, 0, 0, co, co);
                        g.Flush(FlushIntention.Sync);
                    }
                    while (!dung.Wait(NhipMs));
                }
                catch (Exception ex) { Debug.WriteLine("[VongQuayDangNhap] " + ex.Message); }
                finally { foreach (var b in khung) b?.Dispose(); }
            }
            private static void VeKhung(Graphics g, int co, Color nen, float goc)
            {
                g.Clear(nen);
                g.SmoothingMode = SmoothingMode.AntiAlias;
                float net = co / 8f;
                var o = new RectangleF(net, net, co - 2 * net - 1, co - 2 * net - 1);
                using (var mo = new Pen(Color.FromArgb(80, Color.White), net)) g.DrawEllipse(mo, o);
                using var but = new Pen(Color.White, net) { StartCap = LineCap.Round, EndCap = LineCap.Round };
                g.DrawArc(but, o, goc - 90f, 100f);
            }
        }
    }
    /// <summary>
    /// "3. Cơ chế chống dò mật khẩu" (Cài đặt > Tab 2), cờ lưu ở csdl1 Check_KhoiDong ID=3. Mặc định TẮT = như gốc: sai 3 lần thoát phần mềm.
    /// BẬT: sai tên đăng nhập / mật khẩu lần thứ 5 => khóa 2 phút, lần 6 => 4 phút, lần 7 => 6 phút... (cấp số cộng, công sai 2);
    /// đăng nhập ĐÚNG hoặc qua 0 giờ 00 (nửa đêm, giờ máy) sang ngày mới thì đếm lại từ đầu (khóa đang chạy cũng được gỡ).
    /// Trạng thái LƯU BỀN ở csdl1 Check_KhoiDong ID=2 (mã hóa v6, "số lần sai|giờ hết khóa UTC|ngày sai cuối yyyyMMdd giờ máy")
    /// => tắt/mở lại phần mềm không xóa được. Thời gian khóa tính theo giờ máy nên vẫn trôi khi phần mềm tắt
    /// (người dùng chấp nhận việc chỉnh giờ Windows tới trước sẽ rút ngắn khóa; lùi giờ thì bị chặn trên bởi đúng mức khóa).
    /// Môi trường phát triển (Visual Studio / exe trong thư mục dự án): mở lại phần mềm thì bỏ thời gian khóa còn dở, giữ số lần sai.
    /// </summary>
    internal static class Module_KhoaDangNhapTangDan
    {
        internal const int SoLanSaiBatDauKhoa = 5;
        internal const int BuocPhut = 2;
        private const int ID_TRANG_THAI = 2;   // Check_KhoiDong: ID=1 là "Hiện mật khẩu"
        private const int ID_BAT_TAT = 3;
        private static readonly object _khoa = new();
        private static int _soLanSai;
        private static long _hetKhoaUtc;   // DateTime.Ticks (UTC); 0 = không khóa
        private static int _ngaySaiCuoi;   // yyyyMMdd theo giờ máy của lần sai gần nhất; 0 = chưa biết (dữ liệu dạng cũ)
        private static bool _bat;
        private static bool _daNap;
        /// <summary>Chỉ cho kiểm thử: tệp csdl1 tạm. null = csdl1 thật.</summary>
        internal static string? DuongDanThu;
        /// <summary>Chỉ cho kiểm thử: giả lập môi trường phát triển / bản đóng gói.</summary>
        internal static Func<bool> LaMoiTruongPhatTrien = Module_ManifestCSDL.DangChayMoiTruongPhatTrien;
        private static string DuongDan => DuongDanThu ?? Module_DanduongGPS.DuongDanCSDL1;
        /// <summary>Số phút khóa ứng với lần sai thứ <paramref name="soLanSai"/>: 0 khi chưa tới ngưỡng, rồi 2, 4, 6...</summary>
        internal static int SoPhutKhoa(int soLanSai)
            => soLanSai < SoLanSaiBatDauKhoa ? 0 : (soLanSai - SoLanSaiBatDauKhoa + 1) * BuocPhut;
        /// <summary>Ô "Phê duyệt" của mục "3. Cơ chế chống dò mật khẩu" đang được tích?</summary>
        internal static bool DangBat()
        {
            lock (_khoa) { DamBaoDaNap(); return _bat; }
        }
        /// <summary>
        /// Lưu ô "Phê duyệt" (Form6_1_CaiDat_TrangChinh). Đổi trạng thái thì xóa số lần sai/khóa đang có (bật lại đếm từ đầu).
        /// Lỗi ghi CSDL được ném ra để nơi lưu báo lỗi.
        /// </summary>
        internal static void GhiBatTat(bool bat)
        {
            lock (_khoa)
            {
                DamBaoDaNap();
                using var cn = MoGhi() ?? throw new InvalidOperationException("Không tìm thấy csdl1.");
                using var tx = cn.BeginTransaction();
                using (var cmd = cn.CreateCommand())
                {
                    cmd.Transaction = tx;
                    string ma = Module_BaoMatAES.MaHoa_CSDL1(bat ? "TRUE" : "FALSE", OCSDL1.HienMatKhau);
                    if (ma.Length == 0) throw new InvalidOperationException("Không mã hóa được cài đặt chống dò mật khẩu.");
                    cmd.CommandText = TAO_BANG + $"INSERT INTO Check_KhoiDong (ID, GiaTri_Luu) VALUES ({ID_BAT_TAT}, @Val) ON CONFLICT(ID) DO UPDATE SET GiaTri_Luu = @Val;";
                    cmd.Parameters.AddWithValue("@Val", ma);
                    cmd.ExecuteNonQuery();
                }
                if (bat != _bat)
                {
                    using var xoa = cn.CreateCommand();
                    xoa.Transaction = tx;
                    xoa.CommandText = $"DELETE FROM Check_KhoiDong WHERE ID = {ID_TRANG_THAI};";
                    xoa.ExecuteNonQuery();
                }
                tx.Commit();
                if (bat != _bat) { _soLanSai = 0; _hetKhoaUtc = 0; _ngaySaiCuoi = 0; }
                _bat = bat;
            }
        }
        /// <summary>Thời gian còn bị khóa (Zero = được đăng nhập, hoặc cơ chế đang tắt).</summary>
        internal static TimeSpan ConLai() => ConLai(DateTime.UtcNow);
        internal static TimeSpan ConLai(DateTime bayGioUtc)
        {
            lock (_khoa)
            {
                DamBaoDaNap();
                DatLaiNeuQuaNgay(bayGioUtc);
                if (!_bat || _hetKhoaUtc == 0) return TimeSpan.Zero;
                long ms = (_hetKhoaUtc - bayGioUtc.Ticks) / TimeSpan.TicksPerMillisecond;
                if (ms <= 0) return TimeSpan.Zero;
                // Lùi giờ Windows (kể cả đồng bộ giờ Internet sửa một đồng hồ chạy nhanh): không bao giờ khóa lâu hơn
                // đúng mức của số lần sai hiện tại. Neo lại giờ hết khóa = bây giờ + mức khóa, nếu chỉ cắt trần thì
                // đếm ngược đứng yên ở "02:00" cho tới khi giờ máy đuổi kịp mốc cũ (có thể nhiều giờ/ngày).
                long tran = SoPhutKhoa(_soLanSai) * 60_000L;
                if (ms > tran)
                {
                    _hetKhoaUtc = bayGioUtc.Ticks + tran * TimeSpan.TicksPerMillisecond;
                    LuuTrangThai();
                    ms = tran;
                }
                return TimeSpan.FromMilliseconds(ms);
            }
        }
        /// <summary>Ghi nhận 1 lần sai (lưu ngay vào CSDL); trả về số lần sai hiện tại và số phút bị khóa (0 = chưa khóa).</summary>
        internal static (int SoLanSai, int SoPhut) GhiNhanSai() => GhiNhanSai(DateTime.UtcNow);
        internal static (int SoLanSai, int SoPhut) GhiNhanSai(DateTime bayGioUtc)
        {
            lock (_khoa)
            {
                DamBaoDaNap();
                DatLaiNeuQuaNgay(bayGioUtc);
                _soLanSai++;
                _ngaySaiCuoi = NgayMay(bayGioUtc);
                int phut = SoPhutKhoa(_soLanSai);
                if (phut > 0) _hetKhoaUtc = bayGioUtc.Ticks + phut * TimeSpan.TicksPerMinute;
                LuuTrangThai();
                return (_soLanSai, phut);
            }
        }
        /// <summary>Đăng nhập đúng: xóa đếm sai và khóa (không có gì để xóa thì không chạm CSDL).</summary>
        internal static void DatLai()
        {
            lock (_khoa)
            {
                DamBaoDaNap();
                if (_soLanSai == 0 && _hetKhoaUtc == 0) return;
                _soLanSai = 0;
                _hetKhoaUtc = 0;
                _ngaySaiCuoi = 0;
                LuuTrangThai();
            }
        }
        /// <summary>Ngày theo giờ máy (yyyyMMdd) của thời điểm UTC.</summary>
        private static int NgayMay(DateTime bayGioUtc)
        {
            DateTime d = DateTime.SpecifyKind(bayGioUtc, DateTimeKind.Utc).ToLocalTime();
            return d.Year * 10000 + d.Month * 100 + d.Day;
        }
        /// <summary>
        /// Tự đặt lại lúc 0 giờ 00 hằng ngày: lần sai cuối thuộc một ngày TRƯỚC hôm nay (giờ máy) => xóa đếm sai và khóa.
        /// Lùi giờ về ngày cũ hơn thì không đặt lại. Dữ liệu dạng cũ (chưa có ngày) => coi như sai trong hôm nay.
        /// Gọi trong lock.
        /// </summary>
        private static void DatLaiNeuQuaNgay(DateTime bayGioUtc)
        {
            if (_soLanSai == 0 && _hetKhoaUtc == 0) return;
            int homNay = NgayMay(bayGioUtc);
            if (_ngaySaiCuoi == 0) { _ngaySaiCuoi = homNay; LuuTrangThai(); return; }
            if (homNay <= _ngaySaiCuoi) return;
            _soLanSai = 0;
            _hetKhoaUtc = 0;
            _ngaySaiCuoi = 0;
            LuuTrangThai();   // _soLanSai = 0 => xóa dòng ID=2
        }
        /// <summary>Chỉ cho kiểm thử: quên trạng thái trên RAM như vừa tắt/mở lại phần mềm.</summary>
        internal static void QuenTrangThaiRam()
        {
            lock (_khoa) { _daNap = false; _bat = false; _soLanSai = 0; _hetKhoaUtc = 0; _ngaySaiCuoi = 0; }
        }
        private const string TAO_BANG = "CREATE TABLE IF NOT EXISTS Check_KhoiDong (ID INTEGER NOT NULL, GiaTri_Luu TEXT, PRIMARY KEY(ID AUTOINCREMENT));";
        private static Microsoft.Data.Sqlite.SqliteConnection? MoGhi()
        {
            string p = DuongDan;
            if (string.IsNullOrWhiteSpace(p) || !File.Exists(p)) return null;
            return Module_KetNoiCSDL.MoKetNoi(p, khongTaoMoi: true, pooling: false, thoiGianCho: 5);
        }
        /// <summary>Đọc cờ bật/tắt + trạng thái đã lưu đúng 1 lần mỗi lần chạy. Hỏng/không giải mã được => coi như tắt / chưa sai lần nào.</summary>
        private static void DamBaoDaNap()
        {
            if (_daNap) return;
            _daNap = true;
            try
            {
                string p = DuongDan;
                if (string.IsNullOrWhiteSpace(p) || !File.Exists(p)) return;
                using var cn = Module_KetNoiCSDL.MoKetNoi(p, chiDoc: true, khongTaoMoi: true, pooling: false, thoiGianCho: 5);
                using var cmd = cn.CreateCommand();
                cmd.CommandText = $"SELECT ID, GiaTri_Luu FROM Check_KhoiDong WHERE ID IN ({ID_TRANG_THAI}, {ID_BAT_TAT})";
                using var rd = cmd.ExecuteReader();
                while (rd.Read())
                {
                    if (rd.IsDBNull(1)) continue;
                    string ro = Module_BaoMatAES.GiaiMa_CSDL1(rd.GetString(1), OCSDL1.HienMatKhau);
                    if (rd.GetInt64(0) == ID_BAT_TAT) _bat = ro == "TRUE";
                    else (_soLanSai, _hetKhoaUtc, _ngaySaiCuoi) = TachGiaTri(ro);
                }
                if (LaMoiTruongPhatTrien()) _hetKhoaUtc = 0;   // phát triển: mở lại không phải chờ hết khóa
            }
            catch (Exception ex) { Debug.WriteLine("[KhoaDangNhap] đọc: " + ex.Message); }   // chưa có bảng Check_KhoiDong...
        }
        /// <summary>
        /// "số lần sai|giờ hết khóa (Ticks UTC)|ngày sai cuối (yyyyMMdd giờ máy)"; dạng cũ chỉ 2 phần => ngày = 0; sai dạng => (0, 0, 0).
        /// </summary>
        internal static (int SoLanSai, long HetKhoaUtc, int NgaySaiCuoi) TachGiaTri(string? s)
        {
            if (string.IsNullOrEmpty(s)) return (0, 0, 0);
            string[] a = s.Split('|');
            int ngay = 0;
            if ((a.Length != 2 && a.Length != 3) || !int.TryParse(a[0], out int soLan) || !long.TryParse(a[1], out long het)
                || soLan < 0 || soLan > 1_000_000 || het < 0 || het > DateTime.MaxValue.Ticks
                || (a.Length == 3 && (!int.TryParse(a[2], out ngay) || ngay < 0 || ngay > 99991231))) return (0, 0, 0);
            return (soLan, het, ngay);
        }
        private static void LuuTrangThai()
        {
            try
            {
                using var cn = MoGhi();
                if (cn == null) return;
                using var cmd = cn.CreateCommand();
                if (_soLanSai == 0)
                {
                    cmd.CommandText = $"DELETE FROM Check_KhoiDong WHERE ID = {ID_TRANG_THAI};";
                }
                else
                {
                    string ma = Module_BaoMatAES.MaHoa_CSDL1($"{_soLanSai}|{_hetKhoaUtc}|{_ngaySaiCuoi}", OCSDL1.HienMatKhau);
                    if (ma.Length == 0) { Debug.WriteLine("[KhoaDangNhap] không mã hóa được, chỉ khóa trên RAM"); return; }
                    cmd.CommandText = TAO_BANG + $"INSERT INTO Check_KhoiDong (ID, GiaTri_Luu) VALUES ({ID_TRANG_THAI}, @Val) ON CONFLICT(ID) DO UPDATE SET GiaTri_Luu = @Val;";
                    cmd.Parameters.AddWithValue("@Val", ma);
                }
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex) { Debug.WriteLine("[KhoaDangNhap] ghi: " + ex.Message); }   // lỗi ghi: vẫn khóa trên RAM
        }
        /// <summary>Chữ đếm ngược "mm:ss" (làm tròn lên giây để không hiện 00:00 khi vẫn còn khóa).</summary>
        internal static string DinhDang(TimeSpan conLai)
        {
            long giay = (long)Math.Ceiling(conLai.TotalSeconds);
            return $"{giay / 60:00}:{giay % 60:00}";
        }
    }
}
