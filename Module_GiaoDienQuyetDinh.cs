using System.ComponentModel;
using System.Drawing.Drawing2D;
namespace PhanMemThiDua2026
{
    //TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026
    // Thành phần giao diện tông xanh lá dùng chung cho Form3_14_ThiDua_QuanLyQuyetDinh và Form3_15_ThiDua_NapQuyetDinh
    // (cùng bảng màu với Module_GiaoDienCapKhoa / Module_GiaoDienXanhLa). Chỉ trình bày, không có logic nghiệp vụ.

    /// <summary>Thẻ trắng bo góc có viền xanh nhạt.</summary>
    [DesignerCategory("Code")]
    internal sealed class KhungTheQD : Panel
    {
        public KhungTheQD()
        {
            BackColor = Color.White;
            DoubleBuffered = true;
            ResizeRedraw = true;
        }
        protected override void OnPaintBackground(PaintEventArgs e)
        {
            e.Graphics.Clear(Parent?.BackColor ?? Module_GiaoDienXanhLa.Nen);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            float k = DeviceDpi / 96f;
            var khung = new RectangleF(0.5f, 0.5f, Width - 2, Height - 2);
            using var duong = Module_GiaoDienCapKhoa.BoGoc(khung, 10 * k);
            using var to = new SolidBrush(Color.White);
            using var but = new Pen(Module_GiaoDienXanhLa.Vien, 1.2f * k);
            e.Graphics.FillPath(to, duong);
            e.Graphics.DrawPath(but, duong);
        }
    }

    /// <summary>Khung viền xanh nhạt bo góc bọc quanh một điều khiển (vd danh sách thả tệp), điều khiển con nằm trong, không viền riêng.</summary>
    [DesignerCategory("Code")]
    internal sealed class KhungVienBoGoc : Panel
    {
        public KhungVienBoGoc()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = Color.White;
        }
        protected override void OnPaintBackground(PaintEventArgs e)
        {
            e.Graphics.Clear(Parent?.BackColor ?? Color.White);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            float k = DeviceDpi / 96f;
            using var duong = Module_GiaoDienCapKhoa.BoGoc(new RectangleF(0.5f, 0.5f, Width - 2, Height - 2), 10 * k);
            using var to = new SolidBrush(Color.White);
            using var but = new Pen(Module_GiaoDienXanhLa.Vien, 1.2f * k);
            e.Graphics.FillPath(to, duong);
            e.Graphics.DrawPath(but, duong);
        }
    }

    /// <summary>Ô chỉ-đọc bo góc (thay TextBox chỉ để hiển thị): viền xanh nhạt, nền xám xanh rất nhạt.</summary>
    [DesignerCategory("Code")]
    internal sealed class OHienThiBoGoc : Control
    {
        public OHienThiBoGoc()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw
                     | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            TabStop = false;
        }
        protected override void OnTextChanged(EventArgs e) { base.OnTextChanged(e); Invalidate(); }
        protected override void OnPaint(PaintEventArgs e)
        {
            if (Width < 8 || Height < 8) return;
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            float k = DeviceDpi / 96f;
            var khung = new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f);
            using (var duong = Module_GiaoDienCapKhoa.BoGoc(khung, 5 * k))
            using (var to = new SolidBrush(Color.FromArgb(243, 248, 245)))
            using (var but = new Pen(Module_GiaoDienXanhLa.Vien, 1f))
            {
                g.FillPath(to, duong);
                g.DrawPath(but, duong);
            }
            TextRenderer.DrawText(g, Text, Font, new Rectangle((int)(9 * k), 0, Width - (int)(14 * k), Height), Module_GiaoDienCapKhoa.Chu,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
        }
    }

    internal static class Module_GiaoDienQuyetDinh
    {
        /// <summary>ComboBox bo góc cùng kiểu các form khác (OComboWebF12), viền/lựa chọn tông xanh lá. Gọi SAU khi combo đã nằm trong khung chứa.</summary>
        public static void GanCombo(ComboBox cb)
            => OComboWebF12.Gan(cb, Module_GiaoDienCapKhoa.Xanh, Module_GiaoDienXanhLa.XanhRe, Module_GiaoDienCapKhoa.XanhSam);
    }

    /// <summary>Thanh tiến độ mảnh, bo tròn, gradient xanh lá.</summary>
    [DesignerCategory("Code")]
    internal sealed class ThanhXanhQD : Control
    {
        private double _tyLe;
        public ThanhXanhQD()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }
        public double TyLe
        {
            get => _tyLe;
            set { _tyLe = Math.Clamp(value, 0, 1); Invalidate(); }
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(Parent?.BackColor ?? Color.White);
            if (Width < 4 || Height < 4) return;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var nen = new RectangleF(0, 0, Width - 1, Height - 1);
            float ban = nen.Height / 2;
            using (var duong = Module_GiaoDienCapKhoa.BoGoc(nen, ban))
            using (var to = new SolidBrush(Module_GiaoDienXanhLa.XanhRe))
                g.FillPath(to, duong);
            float rong = (float)(nen.Width * _tyLe);
            if (rong < nen.Height) return;
            var dayXanh = new RectangleF(0, 0, rong, nen.Height);
            using var duong2 = Module_GiaoDienCapKhoa.BoGoc(dayXanh, ban);
            using var to2 = new LinearGradientBrush(dayXanh, Module_GiaoDienCapKhoa.XanhDam, Module_GiaoDienCapKhoa.Xanh, 0f);
            g.FillPath(to2, duong2);
        }
    }
}
