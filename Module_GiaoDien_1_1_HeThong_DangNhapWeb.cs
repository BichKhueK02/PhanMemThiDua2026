using System.Diagnostics;
using System.Drawing.Drawing2D;
using Krypton.Toolkit;
namespace PhanMemThiDua2026
{
    /// <summary>
    /// Màn hình đăng nhập (Form1_1_HeThong_DangNhap) kiểu "Hiện đại": MỘT khung chữ nhật NGANG, tông xanh, không viền.
    ///  - Dải xanh chuyển màu phía trên (logo + tên phần mềm + dòng phụ chữ trắng, nút đóng/thu nhỏ trắng).
    ///  - Phần trắng bên dưới: 2 ô nhập xếp dọc (nền xanh nhạt, KHÔNG viền; viền xanh chỉ hiện khi đang nhập),
    ///    "Quên mật khẩu?" dưới ô mật khẩu, HÀNG NÚT: Thoát và Đăng nhập BẰNG NHAU, giữa có khoảng cách (Thoát xanh nhạt, Đăng nhập xanh đặc).
    /// Kiểu "Cổ điển" dùng Module_GiaoDien_1_1_HeThong_DangNhap (giao diện chia đôi trước đây).
    /// CHỈ TRÌNH BÀY: không đổi tên / sự kiện / logic đăng nhập; mọi phần có try/catch riêng.
    /// Vị trí tính theo đơn vị thiết kế nhân hệ số tự co giãn hiện tại => đúng trên mọi DPI.
    /// </summary>
    internal static class Module_GiaoDien_1_1_HeThong_DangNhapWeb
    {
        private const int RongForm = 640, CaoForm = 426;
        internal const int CaoDai = 112;   // chiều cao dải xanh (đơn vị thiết kế) — Form1_4_HeThong_XacMinhAdmin dùng chung     // đơn vị thiết kế
        /// <summary>Nền ô nhập (xanh rất nhạt). Dùng luôn làm màu viền thường => ô không có viền.</summary>
        public static readonly Color MauNenO = Color.FromArgb(235, 242, 255);
        internal static readonly Color MauChinh = Color.FromArgb(37, 99, 235);
        internal static readonly Color MauChinhNhan = Color.FromArgb(30, 64, 175);
        internal static readonly Color MauTieuDe = Color.FromArgb(15, 23, 42);
        internal static readonly Color MauPhu = Color.FromArgb(100, 116, 139);
        internal static readonly Color MauNhan = Color.FromArgb(51, 65, 85);
        internal static readonly Color MauBieuTuong = Color.FromArgb(148, 163, 184);
        private static bool _tanBinh;
        private static Rectangle _quangLogo;
        private static float _k = 1f;

        public static void ApDung(Form f, TableLayoutPanel trai, PictureBox logo, Panel phai, Label tieuDe, Label phuDe,
            Label nhanTen, KryptonTextBox oTen, Label nhanMk, KryptonTextBox oMk, CheckBox hienMk, LinkLabel quenMk,
            KryptonButton dangNhap, KryptonButton thoat, LinkLabel dangKy, Label thongBaoPhienBan, Label phienBan,
            Label dong, Label thuNho)
        {
            float k = oTen.Width > 0 ? oTen.Width / 400f : f.DeviceDpi / 96f;
            _k = k;
            int P(float v) => (int)Math.Round(v * k);
            f.SuspendLayout();
            phai.SuspendLayout();
            try
            {
                Chay("khung", () =>
                {
                    f.Padding = new Padding(0);
                    f.BackColor = Color.White;
                    trai.Visible = false;                    // phần trang trí bên trái của kiểu cũ: không dùng
                    f.ClientSize = new Size(P(RongForm), P(CaoForm));
                    phai.BackColor = Color.White;
                    phai.Paint += (s, e) => VeNen(phai, e, _quangLogo, _k, _tanBinh);
                });
                int rong = f.ClientSize.Width, cao = f.ClientSize.Height;
                int x0 = P(40), rongTrong = rong - 2 * x0, khe = P(24), rongNua = (rongTrong - khe) / 2;
                int xPhai = x0 + rongNua + khe;
                Point D(float y) => new Point(x0, P(y));

                Chay("logo", () =>
                {
                    phai.Controls.Add(logo);
                    logo.BackColor = Color.Transparent;
                    logo.Size = new Size(P(92), P(58));
                    logo.Anchor = AnchorStyles.Top | AnchorStyles.Left;   // Designer: Anchor=None => bị đẩy lệch khi khung đổi cỡ
                    logo.Location = new Point(x0, P((CaoDai - 58) / 2f));
                    logo.Cursor = Cursors.Hand;
                    logo.BringToFront();
                    _quangLogo = Rectangle.Inflate(logo.Bounds, P(22), P(14));
                });
                Chay("chu", () =>
                {
                    int xChu = x0 + P(92 + 24);
                    tieuDe.AutoSize = false;
                    tieuDe.BackColor = Color.Transparent;
                    tieuDe.Font = new Font(Module_HeThong.TenFontHeThongDam, 17F, FontStyle.Regular);
                    tieuDe.ForeColor = Color.White;
                    tieuDe.TextAlign = ContentAlignment.MiddleLeft;
                    tieuDe.Size = new Size(rong - xChu - P(60), P(38));
                    tieuDe.Location = new Point(xChu, P(26));
                    phuDe.AutoSize = false;
                    phuDe.BackColor = Color.Transparent;
                    phuDe.Font = new Font(Module_HeThong.TenFontHeThong, 10F, FontStyle.Regular);
                    phuDe.ForeColor = Color.FromArgb(219, 234, 254);
                    phuDe.TextAlign = ContentAlignment.MiddleLeft;
                    phuDe.Size = new Size(rong - xChu - P(60), P(22));
                    phuDe.Location = new Point(xChu, P(66));
                    nhanTen.Location = new Point(x0, P(CaoDai + 16));
                    nhanMk.Location = new Point(x0, P(CaoDai + 92));
                    foreach (var nhan in new[] { nhanTen, nhanMk })
                    {
                        nhan.BackColor = Color.Transparent;
                        nhan.Font = new Font(Module_HeThong.TenFontHeThongDam, 9.5F, FontStyle.Regular);
                        nhan.ForeColor = MauNhan;
                    }
                });
                Chay("o nhap", () =>
                {
                    Module_GiaoDien_1_1_HeThong_DangNhap.DinhONhap(oTen, "NguoiDung", k);
                    Module_GiaoDien_1_1_HeThong_DangNhap.DinhONhap(oMk, "KhoaMK", k);
                    foreach (var o in new[] { oTen, oMk })
                    {
                        o.StateCommon.Back.Color1 = MauNenO;
                        o.StateCommon.Border.Color1 = MauNenO;     // bỏ viền mặc định (chỉ hiện viền xanh khi đang nhập)
                        o.StateCommon.Border.Color2 = MauNenO;
                        o.Width = rongTrong;
                    }
                    oTen.Location = new Point(x0, P(CaoDai + 36));
                    oMk.Location = new Point(x0, P(CaoDai + 112));
                    Module_GiaoDien_1_1_HeThong_DangNhap.GanNutMat(oMk, hienMk, k);
                });
                Chay("lien ket", () =>
                {
                    hienMk.Visible = false;   // thay bằng nút con mắt trong ô mật khẩu (vẫn bật/tắt chính ô tick này)
                    foreach (var lk in new[] { quenMk, dangKy })
                    {
                        lk.BackColor = Color.Transparent;
                        lk.LinkColor = MauChinh; lk.VisitedLinkColor = MauChinh; lk.ActiveLinkColor = MauChinhNhan;
                        lk.Font = new Font(Module_HeThong.TenFontHeThongDam, 9.5F, FontStyle.Regular);
                    }
                    quenMk.Size = new Size(rongNua, P(22));
                    quenMk.TextAlign = ContentAlignment.MiddleRight;
                    quenMk.Location = new Point(xPhai, P(CaoDai + 162));
                    dangKy.Size = new Size(rongNua, P(22));
                    dangKy.TextAlign = ContentAlignment.MiddleLeft;
                    dangKy.Location = new Point(x0, P(CaoDai + 162));
                });
                Chay("nut", () =>
                {
                    int yNut = P(CaoDai + 196);
                    NutChinhKhongVien(dangNhap);
                    NutNhatKhongVien(thoat);
                    int rn = P(230), cn = P(38);                  // 2 nút BẰNG NHAU, rộng hơn, sát mép trái/phải của 2 ô nhập
                    thoat.Size = new Size(rn, cn);
                    thoat.Location = new Point(x0, yNut);
                    dangNhap.Size = new Size(rn, cn);
                    dangNhap.Location = new Point(x0 + rongTrong - rn, yNut);
                });
                Chay("phien ban", () =>
                {
                    foreach (var (lb, y) in new[] { (thongBaoPhienBan, CaoForm - 38f), (phienBan, CaoForm - 22f) })
                    {
                        lb.AutoSize = false;
                        lb.BackColor = Color.Transparent;
                        lb.TextAlign = ContentAlignment.MiddleCenter;
                        lb.Size = new Size(rongTrong, P(16));
                        lb.Location = new Point(x0, P(y));
                    }
                    phienBan.ForeColor = MauBieuTuong;
                });
                Chay("nut he thong", () =>
                {
                    foreach (var lb in new[] { dong, thuNho })
                    {
                        lb.BackColor = Color.Transparent;
                        lb.ForeColor = Color.White;
                    }
                    dong.Anchor = AnchorStyles.Top | AnchorStyles.Left; thuNho.Anchor = AnchorStyles.Top | AnchorStyles.Left;   // vị trí tuyệt đối, không bị dịch thêm khi khung co giãn
                    dong.Location = new Point(rong - dong.Width, P(4));
                    thuNho.Location = new Point(rong - dong.Width - thuNho.Width, P(4));
                    dong.BringToFront(); thuNho.BringToFront();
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
            catch (Exception ex) { Debug.WriteLine("[GiaoDienDangNhapWeb] " + ten + ": " + ex.Message); }
        }
        /// <summary>Form1_1_HeThong_DangNhap gọi khi biết phiên bản (Tân binh: tông xanh lá; còn lại: tông xanh dương).</summary>
        public static void DatTanBinh(Control phai, bool tanBinh)
        {
            if (_tanBinh == tanBinh) return;
            _tanBinh = tanBinh;
            phai.Invalidate(true);
        }
        // ---------------- Nền: trắng + dải màu mảnh trên đỉnh + quầng sáng sau logo ----------------
        internal static void VeNen(Control phai, PaintEventArgs e, Rectangle quangLogo, float k, bool tanBinh)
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
            catch (Exception ex) { Debug.WriteLine("[GiaoDienDangNhapWeb] ve nen: " + ex.Message); }
        }
        // ---------------- Nút không viền ----------------
        internal static void NutChinhKhongVien(KryptonButton b)
        {
            Module_GiaoDien_1_1_HeThong_DangNhap.NutChinh(b, 1f);   // viền cùng màu nền => không thấy viền, vẫn bo tròn
        }
        internal static void NutNhatKhongVien(KryptonButton b)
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
