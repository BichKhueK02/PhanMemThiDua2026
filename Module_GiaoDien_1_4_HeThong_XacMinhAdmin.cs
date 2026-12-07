using System.Diagnostics;
using System.Runtime.InteropServices;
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
        private const int CaoDai = Module_GiaoDien_1_1_HeThong_DangNhapWeb.CaoDai;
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
                    typeof(Control).GetProperty("DoubleBuffered", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)?.SetValue(nen, true);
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
                        o.StateCommon.Back.Color1 = Module_GiaoDien_1_1_HeThong_DangNhapWeb.MauNenO;
                        o.StateCommon.Border.Color1 = Module_GiaoDien_1_1_HeThong_DangNhapWeb.MauNenO;   // bỏ viền mặc định
                        o.StateCommon.Border.Color2 = Module_GiaoDien_1_1_HeThong_DangNhapWeb.MauNenO;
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
                    Module_GiaoDien_1_1_HeThong_DangNhapWeb.NutNhatKhongVien(thoat);
                    Module_GiaoDien_1_1_HeThong_DangNhapWeb.NutChinhKhongVien(xacThuc);
                    thoat.Location = new Point(x0, yNut);
                    xacThuc.Location = new Point(x0 + rongTrong - rn, yNut);
                });
                nen.Paint += (s, e) => Module_GiaoDien_1_1_HeThong_DangNhapWeb.VeNen(nen, e, quang, k, tanBinh);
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
    }
}
