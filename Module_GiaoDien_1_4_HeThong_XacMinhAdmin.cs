// TÓM TẮT MODULE Module_GiaoDien_1_4_HeThong_XacMinhAdmin (tự sinh bằng công cụ quét Roslyn E:\25. TomTatModule, không sửa tay, chạy lại công cụ để cập nhật)
// Khai báo: Module_GiaoDien_1_4_HeThong_XacMinhAdmin (static class)
// Được dùng ở 1 tệp: 1 form.
//    Các form gọi: Form1_4_HeThong_XacMinhAdmin
//
// 1. Hàm ApDung được gọi ở 1 tệp:
//    - Form1_4_HeThong_XacMinhAdmin, trong hàm: ApDungGiaoDienHienDai
//
// 2. Biến MauNenO được dùng ở 1 tệp:
//    - Form1_4_HeThong_XacMinhAdmin, trong hàm: NormalBorderColor
// HẾT TÓM TẮT MODULE Module_GiaoDien_1_4_HeThong_XacMinhAdmin
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Drawing.Drawing2D;
using Krypton.Toolkit;
namespace PhanMemThiDua2026
{
    /// <summary>
    /// Form1_4_HeThong_XacMinhAdmin kiểu "Hiện đại": cùng ngôn ngữ thiết kế với màn hình đăng nhập kiểu web
    /// (Module_GiaoDien_1_1_HeThong_DangNhapWeb): MỘT khung ngang không viền, dải xanh phía trên (logo + tiêu đề + mô tả),
    /// 2 ô nhập xếp dọc nền xanh nhạt không viền, hàng nút Thoát | Xác thực sát hai mép, dòng lưu ý nhỏ ở cuối.
    /// Kiểu "Cổ điển" giữ nguyên bố cục 2 cột của Designer.
    /// CHỈ TRÌNH BÀY: không đổi tên / sự kiện / logic xác minh; mọi phần có try/catch riêng.
    /// </summary>
    internal static class Module_GiaoDien_1_4_HeThong_XacMinhAdmin
    {
        private const int RongForm = 640, CaoForm = 410;     // đơn vị thiết kế
        private const int CaoDai = 112;   // chiều cao dải xanh (đơn vị thiết kế)
        /// <summary>Nền ô nhập (xanh rất nhạt). Dùng luôn làm màu viền thường => ô không có viền.</summary>
        internal static readonly Color MauNenO = Color.FromArgb(235, 242, 255);
        [DllImport("user32.dll")] private static extern bool ReleaseCapture();
        [DllImport("user32.dll")] private static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, int lParam);
        [DllImport("dwmapi.dll")] private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int val, int size);

        public static void ApDung(Form f, Control cu, PictureBox logo, Label tieuDe, Label moTa, Label luuY,
            Label nhanTen, KryptonTextBox oTen, Label nhanMk, KryptonTextBox oMk, CheckBox hienMk, Label capsLock,
            KryptonButton xacThuc, KryptonButton thoat, bool tanBinh)
        {
            float k = oTen.Width > 0 ? oTen.Width / 402f : f.DeviceDpi / 96f;
            int P(float v) => (int)Math.Round(v * k);
            Rectangle quang = Rectangle.Empty;
            var nen = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
            f.SuspendLayout();
            try
            {
                Chay("khung", () =>
                {
                    f.FormBorderStyle = FormBorderStyle.None;
                    f.Padding = new Padding(0);
                    f.BackColor = Color.White;
                    f.ClientSize = new Size(P(RongForm), P(CaoForm));
                    cu.Visible = false;                       // khung 2 cột cũ: không dùng (các control được chuyển sang nền mới)
                    f.Controls.Add(nen);
                    nen.BringToFront();
                    Module_HeThong.BatDoubleBuffer(nen);
                    f.HandleCreated += (s, e) => BoGocKhongVien(f.Handle);
                    nen.MouseDown += (s, e) => KeoForm(f, e);
                });
                int rong = f.ClientSize.Width;
                int x0 = P(40), rongTrong = rong - 2 * x0;
                Point D(float y) => new Point(x0, P(y));
                Chay("logo", () =>
                {
                    nen.Controls.Add(logo);
                    logo.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                    logo.BackColor = Color.Transparent;
                    logo.Size = new Size(P(92), P(58));
                    logo.Location = new Point(x0, P((CaoDai - 58) / 2f));
                    logo.Cursor = Cursors.Hand;
                    logo.BringToFront();
                    quang = Rectangle.Inflate(logo.Bounds, P(22), P(14));
                });
                Chay("chu", () =>
                {
                    int xChu = x0 + P(92 + 24), rongChu = rong - xChu - P(30);
                    Chu(nen, tieuDe, new Font(Module_HeThong.TenFontHeThongDam, 17F, FontStyle.Regular), Color.White, ContentAlignment.MiddleLeft,
                        new Point(xChu, P(26)), new Size(rongChu, P(38)));
                    Chu(nen, moTa, new Font(Module_HeThong.TenFontHeThong, 10F, FontStyle.Regular), Color.FromArgb(219, 234, 254), ContentAlignment.MiddleLeft,
                        new Point(xChu, P(66)), new Size(rongChu, P(40)));
                    var fNhan = new Font(Module_HeThong.TenFontHeThongDam, 9.5F, FontStyle.Regular);
                    Chu(nen, nhanTen, fNhan, Module_GiaoDien_1_1_HeThong_DangNhapWeb.MauNhan, ContentAlignment.MiddleLeft, D(CaoDai + 16), Size.Empty);
                    Chu(nen, nhanMk, fNhan, Module_GiaoDien_1_1_HeThong_DangNhapWeb.MauNhan, ContentAlignment.MiddleLeft, D(CaoDai + 92), Size.Empty);
                    Chu(nen, luuY, new Font(Module_HeThong.TenFontHeThong, 8.5F, FontStyle.Regular), Module_GiaoDien_1_1_HeThong_DangNhapWeb.MauPhu, ContentAlignment.MiddleCenter,
                        D(CaoDai + 250), new Size(rongTrong, P(38)));
                });
                Chay("o nhap", () =>
                {
                    Module_GiaoDien_1_1_HeThong_DangNhap.DinhONhap(oTen, "NguoiDung", k);
                    Module_GiaoDien_1_1_HeThong_DangNhap.DinhONhap(oMk, "KhoaMK", k);
                    foreach (var o in new[] { oTen, oMk })
                    {
                        nen.Controls.Add(o);
                        o.Dock = DockStyle.None; o.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                        o.StateCommon.Back.Color1 = MauNenO;
                        o.StateCommon.Border.Color1 = MauNenO;   // bỏ viền mặc định
                        o.StateCommon.Border.Color2 = MauNenO;
                        o.Width = rongTrong;
                    }
                    oTen.Location = D(CaoDai + 36);
                    oMk.Location = D(CaoDai + 112);
                    Module_GiaoDien_1_1_HeThong_DangNhap.GanNutMat(oMk, hienMk, k);   // con mắt thay ô tick "Hiện mật khẩu"
                });
                Chay("phu", () =>
                {
                    nen.Controls.Add(hienMk);
                    hienMk.Visible = false;
                    nen.Controls.Add(capsLock);
                    capsLock.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                    capsLock.AutoSize = true;
                    capsLock.BackColor = Color.Transparent;
                    capsLock.Location = new Point(x0, P(CaoDai + 164));
                    capsLock.BringToFront();
                });
                Chay("nut", () =>
                {
                    int yNut = P(CaoDai + 196), rn = P(230), cn = P(38);
                    foreach (var b in new[] { thoat, xacThuc })
                    {
                        nen.Controls.Add(b);
                        b.Dock = DockStyle.None; b.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                        b.Values.Image = null;                    // kiểu web: nút chỉ có chữ (như màn hình đăng nhập)
                        b.Values.Text = b.Values.Text.Trim();
                        b.Size = new Size(rn, cn);
                    }
                    NutNhatKhongVien(thoat);
                    NutChinhKhongVien(xacThuc);
                    thoat.Location = new Point(x0, yNut);
                    xacThuc.Location = new Point(x0 + rongTrong - rn, yNut);
                });
                nen.Paint += (s, e) => VeNen(nen, e, quang, k, tanBinh);
            }
            finally { f.ResumeLayout(true); }
        }
        private static void Chu(Control cha, Label lb, Font font, Color mau, ContentAlignment can, Point vt, Size kt)
        {
            cha.Controls.Add(lb);
            lb.Dock = DockStyle.None;
            lb.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            lb.BackColor = Color.Transparent;
            lb.Font = font; lb.ForeColor = mau; lb.TextAlign = can;
            if (kt != Size.Empty) { lb.AutoSize = false; lb.Size = kt; }
            lb.Location = vt;
            lb.MouseDown += (s, e) => KeoForm(lb.FindForm(), e);
        }
        private static void KeoForm(Form? f, MouseEventArgs e)
        {
            if (f == null || e.Button != MouseButtons.Left) return;
            ReleaseCapture();
            SendMessage(f.Handle, 0xA1 /*WM_NCLBUTTONDOWN*/, 0x2 /*HTCAPTION*/, 0);
        }
        /// <summary>Windows 11: bo góc + bỏ viền hệ thống (DWMWA_COLOR_NONE) để dải xanh tràn sát mép. Lỗi/Windows cũ: bỏ qua.</summary>
        private static void BoGocKhongVien(IntPtr h)
        {
            try
            {
                if (Environment.OSVersion.Version.Build < 22000) return;
                int kieu = 2;
                DwmSetWindowAttribute(h, 33, ref kieu, sizeof(int));
                int mau = unchecked((int)0xFFFFFFFE);
                DwmSetWindowAttribute(h, 34, ref mau, sizeof(int));
            }
            catch { }
        }
        private static void Chay(string ten, Action a)
        {
            try { a(); }
            catch (Exception ex) { Debug.WriteLine("[GiaoDienXacMinhAdmin] " + ten + ": " + ex.Message); }
        }
        // ---------------- Nền: trắng + dải màu mảnh trên đỉnh + quầng sáng sau logo ----------------
        private static void VeNen(Control phai, PaintEventArgs e, Rectangle quangLogo, float k, bool tanBinh)
        {
            try
            {
                var g = e.Graphics;
                var kt = phai.ClientSize;
                if (kt.Width < 2 || kt.Height < 2) return;
                Color q1 = tanBinh ? Color.FromArgb(16, 185, 129) : Color.FromArgb(99, 102, 241);
                Color q2 = tanBinh ? Color.FromArgb(45, 212, 191) : Color.FromArgb(56, 189, 248);
                Color c1 = tanBinh ? Color.FromArgb(4, 120, 87) : Color.FromArgb(29, 78, 216);
                Color c2 = tanBinh ? Color.FromArgb(52, 211, 153) : Color.FromArgb(56, 189, 248);
                // Tô dải xanh KHÔNG khử răng cưa và tràn ra ngoài mép 1px (khử răng cưa làm hàng/cột sát mép nhạt nửa màu => lộ vạch trắng)
                var dai = new Rectangle(-1, -1, kt.Width + 2, (int)Math.Round(CaoDai * k) + 1);
                g.SmoothingMode = SmoothingMode.None;
                using (var to = new LinearGradientBrush(dai, c1, c2, 0f)) g.FillRectangle(to, dai);
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.SetClip(dai);
                using (var m = new SolidBrush(Color.FromArgb(22, Color.White)))
                {
                    g.FillEllipse(m, kt.Width - 190 * k, -110 * k, 300 * k, 300 * k);
                    g.FillEllipse(m, kt.Width * 0.52f, 40 * k, 150 * k, 150 * k);
                }
                g.ResetClip();
                if (quangLogo.Width > 0)
                {
                    using var duong = new GraphicsPath();
                    duong.AddEllipse(quangLogo);
                    using var qs = new PathGradientBrush(duong)
                    {
                        CenterColor = Color.FromArgb(90, Color.White),
                        SurroundColors = new[] { Color.FromArgb(0, Color.White) }
                    };
                    g.FillEllipse(qs, quangLogo);
                }
            }
            catch (Exception ex) { Debug.WriteLine("[GiaoDienXacMinhAdmin] ve nen: " + ex.Message); }
        }
        // ---------------- Nút không viền ----------------
        private static void NutChinhKhongVien(KryptonButton b)
        {
            Module_GiaoDien_1_1_HeThong_DangNhap.NutChinh(b, 1f);   // viền cùng màu nền => không thấy viền, vẫn bo tròn
        }
        private static void NutNhatKhongVien(KryptonButton b)
        {
            var font = new Font(Module_HeThong.TenFontHeThongDam, 11F, FontStyle.Regular);
            Color chu = Color.FromArgb(30, 64, 175);
            void Dat(PaletteBack back, PaletteContent nd, Color nen)
            {
                back.ColorStyle = PaletteColorStyle.Solid;
                back.Color1 = nen; back.Color2 = nen;
                nd.ShortText.Color1 = chu; nd.ShortText.Color2 = chu;
                nd.ShortText.Font = font;
            }
            Color nhat = Color.FromArgb(219, 234, 254);
            Dat(b.StateCommon.Back, b.StateCommon.Content, nhat);
            Dat(b.StateNormal.Back, b.StateNormal.Content, nhat);
            Dat(b.OverrideDefault.Back, b.OverrideDefault.Content, nhat);
            Dat(b.OverrideFocus.Back, b.OverrideFocus.Content, nhat);
            Dat(b.StateTracking.Back, b.StateTracking.Content, Color.FromArgb(191, 219, 254));
            Dat(b.StatePressed.Back, b.StatePressed.Content, Color.FromArgb(147, 197, 253));
            // Viền cùng màu nền từng trạng thái (DrawBorders.None làm mất bo góc của Krypton)
            b.StateCommon.Border.DrawBorders = PaletteDrawBorders.All;
            b.StateCommon.Border.Width = 1;
            b.StateCommon.Border.Rounding = 10F;
            b.StateCommon.Border.Color1 = nhat; b.StateCommon.Border.Color2 = nhat;
            b.StateTracking.Border.Color1 = Color.FromArgb(191, 219, 254); b.StateTracking.Border.Color2 = Color.FromArgb(191, 219, 254);
            b.StatePressed.Border.Color1 = Color.FromArgb(147, 197, 253); b.StatePressed.Border.Color2 = Color.FromArgb(147, 197, 253);
        }
    }
}
