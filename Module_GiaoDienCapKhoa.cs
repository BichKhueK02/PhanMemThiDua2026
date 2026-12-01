#nullable enable
using System.ComponentModel;
using System.Drawing.Drawing2D;
namespace PhanMemThiDua2026
{
    /// <summary>
    /// GIAO DIỆN CẤP KHÓA (tông xanh) — dùng chung cho Form_CapKhoa của phần mềm thi đua và công cụ ServiceKey
    /// (dự án công cụ biên dịch liên kết tệp này, nên hai bên luôn giống nhau).
    /// </summary>
    internal static class Module_GiaoDienCapKhoa
    {
        public static readonly Color Nen = Color.FromArgb(248, 250, 252);
        public static readonly Color Chu = Color.FromArgb(15, 23, 42);
        public static readonly Color ChuPhu = Color.FromArgb(100, 116, 139);
        public static readonly Color Vien = Color.FromArgb(226, 232, 240);
        public static readonly Color Xanh = Color.FromArgb(22, 163, 74);
        public static readonly Color XanhDam = Color.FromArgb(21, 128, 61);
        public static readonly Color XanhSam = Color.FromArgb(20, 83, 45);
        public static readonly Color XanhNhat = Color.FromArgb(240, 253, 244);
        public static readonly Color Do = Color.FromArgb(185, 28, 28);
        public static readonly Color Cam = Color.FromArgb(180, 83, 9);

        public static GraphicsPath BoGoc(RectangleF r, float banKinh)
        {
            float d = banKinh * 2;
            var p = new GraphicsPath();
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        /// <summary>Biểu tượng của exe đang chạy ở cỡ lớn để vẽ trên dải đầu trang. Không đọc được thì null.</summary>
        public static Icon? BieuTuongExe(int co)
        {
            try { return Environment.ProcessPath is string exe ? Icon.ExtractIcon(exe, 0, co) : null; }
            catch (Exception) { return null; }   // thiếu biểu tượng chỉ ảnh hưởng hình vẽ
        }
    }

    /// <summary>Nút bo góc: nút chính tô xanh đặc, nút phụ nền trắng viền xanh.</summary>
    [DesignerCategory("Code")]
    internal sealed class NutBoGoc : Button
    {
        private readonly bool _chinh;
        private bool _reChuot;
        private bool _dangNhan;

        public NutBoGoc(string chu, bool chinh)
        {
            _chinh = chinh;
            Text = chu;
            Font = new Font("Segoe UI Semibold", 10.5F);
            Cursor = Cursors.Hand;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
        }

        protected override void OnMouseEnter(EventArgs e) { _reChuot = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _reChuot = false; _dangNhan = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs mevent) { _dangNhan = true; Invalidate(); base.OnMouseDown(mevent); }
        protected override void OnMouseUp(MouseEventArgs mevent) { _dangNhan = false; Invalidate(); base.OnMouseUp(mevent); }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            Graphics g = pevent.Graphics;
            float k = DeviceDpi / 96f;
            g.Clear(Parent?.BackColor ?? Module_GiaoDienCapKhoa.Nen);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Color nen, vien, chu;
            if (!Enabled)
            {
                nen = Color.FromArgb(226, 232, 240);
                vien = nen;
                chu = Color.FromArgb(148, 163, 184);
            }
            else if (_chinh)
            {
                nen = _dangNhan ? Module_GiaoDienCapKhoa.XanhSam : _reChuot ? Module_GiaoDienCapKhoa.XanhDam : Module_GiaoDienCapKhoa.Xanh;
                vien = nen;
                chu = Color.White;
            }
            else
            {
                nen = _dangNhan ? Color.FromArgb(187, 247, 208) : _reChuot ? Module_GiaoDienCapKhoa.XanhNhat : Color.White;
                vien = Module_GiaoDienCapKhoa.Xanh;
                chu = Module_GiaoDienCapKhoa.XanhDam;
            }
            var khung = new RectangleF(1, 1, Width - 3, Height - 3);
            using (var duong = Module_GiaoDienCapKhoa.BoGoc(khung, 9 * k))
            using (var to = new SolidBrush(nen))
            using (var but = new Pen(vien, 1.4f * k))
            {
                g.FillPath(to, duong);
                g.DrawPath(but, duong);
            }
            if (Focused && ShowFocusCues)
            {
                khung.Inflate(-4 * k, -4 * k);
                using var duong = Module_GiaoDienCapKhoa.BoGoc(khung, 6 * k);
                using var but = new Pen(chu) { DashStyle = DashStyle.Dot };
                g.DrawPath(but, duong);
            }
            TextRenderer.DrawText(g, Text, Font, ClientRectangle, chu,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
        }
    }

    /// <summary>Dải đầu trang: biểu tượng phần mềm, tiêu đề và dòng phụ.</summary>
    [DesignerCategory("Code")]
    internal sealed class DauTrang : Control
    {
        private readonly Font _fontTieuDe = new("Segoe UI Semibold", 16F);
        private readonly Font _fontDongPhu = new("Segoe UI", 9.5F);
        private readonly string _tieuDe;
        private readonly string _dongPhu;
        private readonly Bitmap? _hinh;

        public DauTrang(string tieuDe, string dongPhu, Icon? bieuTuong)
        {
            _tieuDe = tieuDe;
            _dongPhu = dongPhu;
            _hinh = bieuTuong?.ToBitmap();
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (Width <= 0 || Height <= 0) return;
            Graphics g = e.Graphics;
            float k = DeviceDpi / 96f;
            using (var to = new LinearGradientBrush(ClientRectangle, Module_GiaoDienCapKhoa.XanhSam, Module_GiaoDienCapKhoa.Xanh, 0f))
                g.FillRectangle(to, ClientRectangle);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            var vong = new RectangleF(24 * k, (Height - 52 * k) / 2, 52 * k, 52 * k);
            g.FillEllipse(Brushes.White, vong);
            if (_hinh != null)
            {
                vong.Inflate(-10 * k, -10 * k);
                g.DrawImage(_hinh, vong);
            }
            int x = (int)(90 * k);
            TextRenderer.DrawText(g, _tieuDe, _fontTieuDe, new Point(x, (int)(Height / 2 - 30 * k)), Color.White,
                TextFormatFlags.NoPadding);
            TextRenderer.DrawText(g, _dongPhu, _fontDongPhu, new Point(x + (int)(2 * k), (int)(Height / 2 + 6 * k)),
                Color.FromArgb(220, 252, 231), TextFormatFlags.NoPadding);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _fontTieuDe.Dispose();
                _fontDongPhu.Dispose();
                _hinh?.Dispose();
            }
            base.Dispose(disposing);
        }
    }

    /// <summary>Thẻ trắng liệt kê "nhãn : giá trị"; chưa có dữ liệu thì là khung gợi ý nét đứt.</summary>
    [DesignerCategory("Code")]
    internal sealed class TheThongTin : Control
    {
        private readonly Font _fontNhan = new("Segoe UI", 9.5F);
        private readonly Font _fontGiaTri = new("Segoe UI Semibold", 10F);
        private readonly Font _fontGoiY = new("Segoe UI Semibold", 11F);
        private (string Nhan, string GiaTri)[]? _dong;
        private string _goiYChinh = "";
        private string _goiYPhu = "";

        public TheThongTin() =>
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                     | ControlStyles.ResizeRedraw, true);

        public void Hien((string Nhan, string GiaTri)[] dong)
        {
            _dong = dong;
            Invalidate();
        }

        public void HienGoiY(string chinh, string phu)
        {
            _dong = null;
            _goiYChinh = chinh;
            _goiYPhu = phu;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            float k = DeviceDpi / 96f;
            g.Clear(Parent?.BackColor ?? Module_GiaoDienCapKhoa.Nen);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var khung = new RectangleF(1, 1, Width - 3, Height - 3);
            using (var duong = Module_GiaoDienCapKhoa.BoGoc(khung, 12 * k))
            using (var but = new Pen(_dong == null ? Color.FromArgb(148, 163, 184) : Module_GiaoDienCapKhoa.Vien, 1.2f * k))
            {
                if (_dong == null) but.DashStyle = DashStyle.Dash;
                g.FillPath(Brushes.White, duong);
                g.DrawPath(but, duong);
            }
            if (_dong == null)
            {
                var tren = new Rectangle(0, 0, Width, Height / 2 + (int)(2 * k));
                var duoi = new Rectangle((int)(12 * k), Height / 2 + (int)(6 * k), Width - (int)(24 * k), Height / 2 - (int)(8 * k));
                TextRenderer.DrawText(g, _goiYChinh, _fontGoiY, tren, Module_GiaoDienCapKhoa.Chu,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.Bottom);
                TextRenderer.DrawText(g, _goiYPhu, _fontNhan, duoi, Module_GiaoDienCapKhoa.ChuPhu,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.WordBreak);
                return;
            }
            if (_dong.Length == 0) return;
            int cao = (Height - (int)(16 * k)) / _dong.Length;
            int y = (int)(8 * k);
            const TextFormatFlags co = TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine
                                       | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix;
            foreach (var (nhan, giaTri) in _dong)
            {
                TextRenderer.DrawText(g, nhan, _fontNhan, new Rectangle((int)(20 * k), y, (int)(100 * k), cao),
                    Module_GiaoDienCapKhoa.ChuPhu, co);
                TextRenderer.DrawText(g, giaTri, _fontGiaTri, new Rectangle((int)(124 * k), y, Width - (int)(140 * k), cao),
                    Module_GiaoDienCapKhoa.Chu, co);
                y += cao;
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _fontNhan.Dispose();
                _fontGiaTri.Dispose();
                _fontGoiY.Dispose();
            }
            base.Dispose(disposing);
        }
    }

    /// <summary>Thẻ một bước thực hiện: số thứ tự (xong thì thành dấu tích), tiêu đề, giải thích và nút bên phải.</summary>
    [DesignerCategory("Code")]
    internal sealed class TheBuoc : Control
    {
        private readonly Font _fontSo = new("Segoe UI Semibold", 12F);
        private readonly Font _fontTieuDe = new("Segoe UI Semibold", 10.5F);
        private readonly Font _fontMoTa = new("Segoe UI", 9F);
        private readonly int _so;
        private readonly string _tieuDe;
        private readonly string _moTa;
        private bool _hoanThanh;

        public NutBoGoc Nut { get; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool HoanThanh
        {
            get => _hoanThanh;
            set { _hoanThanh = value; Invalidate(); }
        }

        /// <param name="rong">Chiều rộng thẻ ở 96 DPI (cần trước để đặt nút sát mép phải).</param>
        public TheBuoc(int so, string tieuDe, string moTa, string chuNut, bool nutChinh, int rong)
        {
            _so = so;
            _tieuDe = tieuDe;
            _moTa = moTa;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                     | ControlStyles.ResizeRedraw, true);
            BackColor = Color.White;   // nút con lấy màu này làm nền quanh góc bo
            Size = new Size(rong, 80);
            Nut = new NutBoGoc(chuNut, nutChinh) { Bounds = new Rectangle(rong - 152, 20, 136, 40) };
            Nut.EnabledChanged += (_, _) => Invalidate();
            Controls.Add(Nut);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            float k = DeviceDpi / 96f;
            g.Clear(Parent?.BackColor ?? Module_GiaoDienCapKhoa.Nen);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var khung = new RectangleF(1, 1, Width - 3, Height - 3);
            using (var duong = Module_GiaoDienCapKhoa.BoGoc(khung, 12 * k))
            using (var but = new Pen(Module_GiaoDienCapKhoa.Vien, 1.2f * k))
            {
                g.FillPath(Brushes.White, duong);
                g.DrawPath(but, duong);
            }
            var vong = new RectangleF(16 * k, (Height - 36 * k) / 2, 36 * k, 36 * k);
            bool bat = Nut.Enabled;
            Color nenVong = _hoanThanh ? Module_GiaoDienCapKhoa.Xanh
                : bat ? Color.FromArgb(220, 252, 231) : Color.FromArgb(241, 245, 249);
            using (var to = new SolidBrush(nenVong)) g.FillEllipse(to, vong);
            if (_hoanThanh)
            {
                using var but = new Pen(Color.White, 3f * k) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
                g.DrawLines(but, new[]
                {
                    new PointF(vong.X + 10 * k, vong.Y + 19 * k),
                    new PointF(vong.X + 16 * k, vong.Y + 25 * k),
                    new PointF(vong.X + 27 * k, vong.Y + 12 * k)
                });
            }
            else
            {
                TextRenderer.DrawText(g, _so.ToString(), _fontSo, Rectangle.Round(vong),
                    bat ? Module_GiaoDienCapKhoa.XanhDam : Color.FromArgb(148, 163, 184),
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }
            int x = (int)(64 * k);
            int rongChu = Nut.Left - x - (int)(8 * k);
            TextRenderer.DrawText(g, _tieuDe, _fontTieuDe, new Rectangle(x, (int)(12 * k), rongChu, (int)(22 * k)),
                Module_GiaoDienCapKhoa.Chu, TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
            TextRenderer.DrawText(g, _moTa, _fontMoTa, new Rectangle(x, (int)(36 * k), rongChu, Height - (int)(40 * k)),
                Module_GiaoDienCapKhoa.ChuPhu, TextFormatFlags.WordBreak | TextFormatFlags.NoPadding);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _fontSo.Dispose();
                _fontTieuDe.Dispose();
                _fontMoTa.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
