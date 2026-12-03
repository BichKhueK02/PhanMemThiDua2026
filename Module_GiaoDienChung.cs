using System.Drawing.Drawing2D;
using Krypton.Toolkit;
using static PhanMemThiDua2026.Module_HinhVe;

namespace PhanMemThiDua2026
{
    // PHẦN TRÌNH BÀY DÙNG CHUNG của các Module_GiaoDienFormNWeb. Chỉ đổi kiểu, KHÔNG có logic nghiệp vụ.
    // Font và màu do từng module truyền vào vì mỗi trang có thể khác nhau (vd. cỡ chữ nút).
    internal static class Module_GiaoDienChung
    {
        // Mọi control con (mọi cấp) thuộc kiểu T
        public static IEnumerable<T> TatCa<T>(Control goc) where T : Control
        {
            foreach (Control c in goc.Controls)
            {
                if (c is T t) yield return t;
                foreach (var con in TatCa<T>(c)) yield return con;
            }
        }

        /// <summary>
        /// Thay 1 control nằm trong ô TableLayoutPanel bằng TheBoGocF4 (thẻ trắng bo góc của Form_106_HeThong_TrangChu) đúng ô đó,
        /// rồi đặt chính control đó vào thẻ (không đổi tên, không đổi sự kiện).
        /// </summary>
        public static TheBoGocF4? ThayBangThe(Control nguon, string tieuDe, Padding padding, Padding margin)
        {
            if (nguon.Parent is not TableLayoutPanel cha) return null;
            var vt = cha.GetPositionFromControl(nguon);
            int spanCot = cha.GetColumnSpan(nguon), spanHang = cha.GetRowSpan(nguon);
            var the = new TheBoGocF4
            {
                Name = "the_" + nguon.Name,
                Dock = DockStyle.Fill,
                Margin = margin,
                TieuDe = tieuDe,
                Padding = padding
            };
            cha.SuspendLayout();
            the.SuspendLayout();
            try
            {
                cha.Controls.Remove(nguon);
                cha.Controls.Add(the, vt.Column, vt.Row);
                the.Controls.Add(nguon);
                if (spanCot > 1) cha.SetColumnSpan(the, spanCot);
                if (spanHang > 1) cha.SetRowSpan(the, spanHang);
            }
            finally
            {
                the.ResumeLayout(false);
                cha.ResumeLayout(true);
            }
            return the;
        }

        public static TheBoGocF4? TaoThe(string tenGoc, string tieuDe, Padding margin) => new TheBoGocF4
        {
            Name = "the_" + tenGoc,
            Dock = DockStyle.Fill,
            Margin = margin,
            TieuDe = tieuDe,
            Padding = new Padding(12, 36, 12, 8)
        };

        /// <summary>Thay GroupBox bằng thẻ cùng vị trí, chuyển nguyên control con sang thẻ (GroupBox giữ lại, không Dispose).</summary>
        public static void ThayGroupBoxBangThe(GroupBox gb, Padding margin)
        {
            var cha = gb.Parent;
            if (cha == null) return;
            var the = TaoThe(gb.Name, gb.Text, margin)!;
            cha.SuspendLayout();
            the.SuspendLayout();
            try
            {
                var con = gb.Controls.Cast<Control>().ToArray();
                if (cha is TableLayoutPanel tlp)
                {
                    var vt = tlp.GetPositionFromControl(gb);
                    tlp.Controls.Remove(gb);
                    tlp.Controls.Add(the, vt.Column, vt.Row);
                }
                else
                {
                    cha.Controls.Remove(gb);
                    cha.Controls.Add(the);
                }
                foreach (var c in con)
                {
                    gb.Controls.Remove(c);
                    c.Dock = DockStyle.Fill;
                    the.Controls.Add(c);
                }
            }
            finally
            {
                the.ResumeLayout(false);
                cha.ResumeLayout(true);
            }
        }

        /// <summary>Bọc 1 control (đang nằm trong ô của TableLayoutPanel) vào 1 thẻ có tiêu đề, cùng ô.</summary>
        public static void BocControlBangThe(Control noiDung, string tieuDe, Padding margin)
        {
            var cha = noiDung.Parent;
            if (cha == null) return;
            var the = TaoThe(noiDung.Name, tieuDe, margin)!;
            cha.SuspendLayout();
            the.SuspendLayout();
            try
            {
                if (cha is TableLayoutPanel tlp)
                {
                    var vt = tlp.GetPositionFromControl(noiDung);
                    tlp.Controls.Remove(noiDung);
                    tlp.Controls.Add(the, vt.Column, vt.Row);
                }
                else
                {
                    cha.Controls.Remove(noiDung);
                    cha.Controls.Add(the);
                }
                noiDung.Dock = DockStyle.Fill;
                the.Controls.Add(noiDung);
            }
            finally
            {
                the.ResumeLayout(false);
                cha.ResumeLayout(true);
            }
        }

        // Nút bo tròn 8px đủ mọi trạng thái (không đặt con trỏ chuột: nơi gọi tự đặt nếu cần)
        public static void KieuNutBoTron(KryptonButton b, (Color Nen, Color Hover, Color Down, Color Vien, Color Chu) m, Font font)
        {
            b.StateCommon.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            b.StateCommon.Border.Rounding = 8F;
            b.StateCommon.Border.Width = 1;
            b.StateCommon.Content.ShortText.Font = font;
            b.StateCommon.Content.ShortText.Color1 = m.Chu;
            b.StateNormal.Back.Color1 = m.Nen; b.StateNormal.Back.Color2 = m.Nen;
            b.StateNormal.Border.Color1 = m.Vien; b.StateNormal.Border.Color2 = m.Vien;
            b.StateNormal.Content.ShortText.Color1 = m.Chu;
            b.StateTracking.Back.Color1 = m.Hover; b.StateTracking.Back.Color2 = m.Hover;
            b.StateTracking.Border.Color1 = m.Vien; b.StateTracking.Border.Color2 = m.Vien;
            b.StateTracking.Border.Rounding = 8F;
            b.StateTracking.Content.ShortText.Color1 = m.Chu;
            b.StatePressed.Back.Color1 = m.Down; b.StatePressed.Back.Color2 = m.Down;
            b.StatePressed.Border.Color1 = m.Vien; b.StatePressed.Border.Color2 = m.Vien;
            b.StatePressed.Content.ShortText.Color1 = m.Chu;
            // Nút đang giữ focus (vừa bấm xong, hoặc nút mặc định của form): Krypton lấy nền/viền từ theme (thường trắng) nhưng chữ vẫn
            // lấy từ trạng thái của nút => trước đây nút "Lưu thông tin" sau khi lưu bị chữ trắng trên nền trắng. Ép giống trạng thái thường.
            foreach (var ov in new[] { b.OverrideFocus, b.OverrideDefault })
            {
                ov.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
                ov.Back.Color1 = m.Nen; ov.Back.Color2 = m.Nen;
                ov.Border.Color1 = m.Vien; ov.Border.Color2 = m.Vien;
                ov.Content.ShortText.Color1 = m.Chu;
            }
            // Nút bị khóa (vd. đang lưu / chưa có dữ liệu để xuất): tím rất nhạt, chữ tím nhạt vẫn đọc được
            b.StateDisabled.Back.Color1 = Color.FromArgb(245, 243, 255); b.StateDisabled.Back.Color2 = Color.FromArgb(245, 243, 255);
            b.StateDisabled.Border.Color1 = Color.FromArgb(221, 214, 254); b.StateDisabled.Border.Color2 = Color.FromArgb(221, 214, 254);
            b.StateDisabled.Content.ShortText.Color1 = Color.FromArgb(167, 139, 250);
        }

        // Nút bo tròn, giữ bo góc cả khi có tiêu điểm; trạng thái khóa màu xám
        public static void KieuNutVienDeuTrangThai(KryptonButton b, (Color Nen, Color Hover, Color Down, Color Vien, Color Chu) m, Font font)
        {
            b.StateCommon.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            b.StateCommon.Border.Rounding = 8F;
            b.StateCommon.Border.Width = 1;
            b.StateCommon.Content.ShortText.Font = font;
            b.StateCommon.Content.ShortText.Color1 = m.Chu;
            b.StateNormal.Back.Color1 = m.Nen; b.StateNormal.Back.Color2 = m.Nen;
            b.StateNormal.Border.Color1 = m.Vien; b.StateNormal.Border.Color2 = m.Vien;
            b.StateNormal.Content.ShortText.Color1 = m.Chu;
            b.StateTracking.Back.Color1 = m.Hover; b.StateTracking.Back.Color2 = m.Hover;
            b.StateTracking.Border.Color1 = m.Vien; b.StateTracking.Border.Color2 = m.Vien;
            b.StateTracking.Border.Rounding = 8F;
            b.StateTracking.Content.ShortText.Color1 = m.Chu;
            b.StatePressed.Back.Color1 = m.Down; b.StatePressed.Back.Color2 = m.Down;
            b.StatePressed.Border.Color1 = m.Vien; b.StatePressed.Border.Color2 = m.Vien;
            b.StatePressed.Content.ShortText.Color1 = m.Chu;
            // Trạng thái có FOCUS (sau khi bấm, nút giữ focus): nếu không đặt sẽ rơi về nền trắng của theme -> nút nhìn như trống.
            foreach (var ov in new[] { b.OverrideFocus, b.OverrideDefault })
            {
                ov.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
                ov.Back.Color1 = m.Nen; ov.Back.Color2 = m.Nen;
                ov.Border.Color1 = m.Vien; ov.Border.Color2 = m.Vien;
                ov.Border.Rounding = 8F;
                ov.Border.Width = 1;
                ov.Content.ShortText.Color1 = m.Chu;
                ov.Content.ShortText.Color2 = m.Chu;
            }
            b.StateDisabled.Back.Color1 = Color.FromArgb(241, 245, 249); b.StateDisabled.Back.Color2 = Color.FromArgb(241, 245, 249);
            b.StateDisabled.Border.Color1 = Color.FromArgb(226, 232, 240); b.StateDisabled.Border.Color2 = Color.FromArgb(226, 232, 240);
            b.StateDisabled.Content.ShortText.Color1 = Color.FromArgb(148, 163, 184);
        }

        // Viền ô nhập / ô chọn bo tròn, đổi màu khi đang chọn
        public static void KieuVienOBoTron(PaletteBorder vien, PaletteBorder vienActive, Color mauVien, Color mauChon)
        {
            vien.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.All;
            vien.Color1 = mauVien; vien.Color2 = mauVien;
            vien.Rounding = 8F;
            vien.Width = 1;
            vienActive.Color1 = mauChon; vienActive.Color2 = mauChon;
        }

        // Tiêu đề lưới: nền phẳng, viền cùng màu nền (vô hình)
        public static void TieuDeBangPhang(PaletteBack back, PaletteBorder vien, Color mau)
        {
            back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            back.Color1 = mau; back.Color2 = mau;
            vien.Color1 = mau; vien.Color2 = mau;
        }

        // Bảng nhập tỷ lệ: dải tiêu đề (bo 2 góc trên), đường kẻ giữa các dòng và khung bo tròn liền mạch.
        // Gọi trong sự kiện CellPaint của TableLayoutPanel.
        public static void VeKhungBangNhap(object? sender, TableLayoutCellPaintEventArgs e, int banKinh, Color mauTieuDe, Color mauKe, Color mauVien)
        {
            if (sender is not TableLayoutPanel t) return;
            var g = e.Graphics;
            Rectangle r = e.CellBounds;
            int cuoiCot = t.ColumnCount - 1;
            int cuoiHang = t.RowCount - 1;
            if (e.Row == 0)
            {
                var cu = g.SmoothingMode;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using var duong = HinhDauBang(r, e.Column == 0, e.Column == cuoiCot, banKinh);
                using var nen = new SolidBrush(mauTieuDe);
                g.FillPath(nen, duong);
                g.SmoothingMode = cu;
            }
            else if (e.Row < cuoiHang)
            {
                using var ke = new Pen(mauKe);
                g.DrawLine(ke, r.Left, r.Bottom - 1, r.Right, r.Bottom - 1);
            }
            // Khung ngoài: vẽ lại sau MỖI ô để chắc chắn nằm trên cùng, không phụ thuộc thứ tự vẽ ô của TableLayoutPanel
            var sm = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var khung = BoGocBanKinh(new Rectangle(0, 0, t.ClientSize.Width - 1, t.ClientSize.Height - 1), banKinh))
            using (var but = new Pen(mauVien))
                g.DrawPath(but, khung);
            g.SmoothingMode = sm;
        }
    }
}
