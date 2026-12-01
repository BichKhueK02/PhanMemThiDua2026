using System.Diagnostics;
using Color = System.Drawing.Color;
using Font = System.Drawing.Font;
namespace PhanMemThiDua2026
{
    // =====================================================================================
    //  GIAO DIỆN "KIỂU TRANG WEB" CHO Form64_ThongTinThiDuaKhenThuongNamCu — CHỈ TRÌNH BÀY, KHÔNG CÓ LOGIC NGHIỆP VỤ
    //  Cùng ngôn ngữ thiết kế với Form46 / Form63: nền trang xám nhạt, thẻ trắng bo góc có tiêu đề, combo bo tròn,
    //  bảng có khung bo tròn + tiêu đề tím nhạt, nút theme tím.
    //  - Dùng lại TheBoGocF4 và OComboWebF4 trong Module_GiaoDienForm4Web.cs (file đó phải còn trong project).
    //  - Dùng trong Form64: constructor, sau InitializeComponent:   Module_GiaoDienForm64Web.ApDung(this);
    // =====================================================================================
    internal static class Module_GiaoDienForm64Web
    {
        private const int DemKhungBang = 4;
        private static readonly int CotCuoiKhenThuong = Module_TraCuuNamCu.CotKhenThuong.Length - 1;
        private static readonly Color MauNen = Color.FromArgb(244, 246, 250);
        private static readonly Color MauTieuDeBang = Color.FromArgb(238, 232, 255);
        private static readonly Color MauChuTieuDeBang = Color.FromArgb(91, 33, 182);
        private static readonly Color MauKeBang = Color.FromArgb(235, 238, 243);
        private static readonly Color MauChuBang = Color.FromArgb(51, 65, 85);
        private static readonly Color MauChonDong = Color.FromArgb(239, 246, 255);
        private static readonly Color MauChuChon = Color.FromArgb(29, 78, 216);
        private static readonly Font FontNut = new Font(Module_HeThong.TenFontHeThongDam, 9F, FontStyle.Regular, GraphicsUnit.Point);
        private static readonly Font FontBang = new Font(Module_HeThong.TenFontHeThong, 9.5F, FontStyle.Regular, GraphicsUnit.Point);
        private static readonly Font FontTieuDeBang = new Font(Module_HeThong.TenFontHeThongDam, 10.5F, FontStyle.Regular, GraphicsUnit.Point);

        public static void ApDung(Form f)
        {
            f.SuspendLayout();
            try
            {
                f.BackColor = MauNen;
                An(() => DinhKhung(f), "Khung");
                An(() => BocCacThe(f), "CacThe");
                An(() => DinhDieuKhien(f), "DieuKhien");
                An(() => DinhThanhTrangThai(f), "TrangThai");
            }
            finally
            {
                f.ResumeLayout(true);
            }
        }

        /// <summary>Đổi tiêu đề một nhóm (sau khi ApDung đã thay GroupBox bằng thẻ; thay không được thì GroupBox vẫn còn).</summary>
        public static void DatTieuDe(GroupBox nhom, string tieuDe)
        {
            if (nhom.Tag is TheBoGocF4 the) the.TieuDe = tieuDe;
            else nhom.Text = tieuDe;
        }

        private static void An(Action viec, string ten)
        {
            try { viec(); }
            catch (Exception ex) { Debug.WriteLine($"[Module_GiaoDienForm64Web.{ten}] {ex.Message}"); }
        }

        private static T? Tim<T>(Control goc, string ten) where T : Control
            => goc.Controls.Find(ten, true).OfType<T>().FirstOrDefault();

        private static int Px(Control c, int v) => (int)Math.Round(v * c.DeviceDpi / 96.0);

        private static void DinhKhung(Form f)
        {
            var goc = Tim<TableLayoutPanel>(f, "tableLayoutPanel1");
            if (goc == null) return;
            goc.BackColor = MauNen;
            goc.Padding = new Padding(Px(f, 12), Px(f, 8), Px(f, 12), 0);
            if (goc.RowStyles.Count != 5) return;
            // Thẻ 1 dòng cao vừa khít (lề 8 + đầu thẻ 36 + tiêu đề bảng 34 + 1 dòng 28 + đáy 10) để bảng khen thưởng được rộng nhất
            goc.RowStyles[0] = new RowStyle(SizeType.Absolute, Px(f, 108));
            foreach (int dong in new[] { 1, 3, 4 }) goc.RowStyles[dong] = new RowStyle(SizeType.Absolute, Px(f, 118));
            // Màn hình thấp: giữ thẻ khen thưởng đủ xem vài dòng và cho cả trang cuộn, thay vì ép nó dẹt lại
            int caoKhenToiThieu = Px(f, 240);
            int caoCoDinh = goc.Padding.Vertical + Px(f, 108 + 3 * 118);
            goc.SizeChanged += (_, _) =>
            {
                bool thap = goc.Height - caoCoDinh < caoKhenToiThieu;
                if (thap == goc.AutoScroll) return;
                goc.RowStyles[2] = thap ? new RowStyle(SizeType.Absolute, caoKhenToiThieu) : new RowStyle(SizeType.Percent, 100F);
                goc.AutoScroll = thap;
            };
        }

        // GroupBox (tiêu đề đỏ nghiêng) -> thẻ trắng bo góc cùng vị trí; chuyển nguyên control con (giữ mọi sự kiện)
        private static void BocCacThe(Form f)
        {
            foreach (var gb in Tim<TableLayoutPanel>(f, "tableLayoutPanel1")?.Controls.OfType<GroupBox>().ToArray() ?? Array.Empty<GroupBox>())
            {
                var cha = (TableLayoutPanel)gb.Parent!;
                var con = gb.Controls.Cast<Control>().ToArray();
                var luoi = con.OfType<DataGridView>().FirstOrDefault();
                int gap = luoi != null ? DemKhungBang : 0;
                var the = new TheBoGocF4
                {
                    Name = "the_" + gb.Name,
                    Dock = DockStyle.Fill,
                    Margin = new Padding(0, 0, 0, Px(f, 8)),
                    TieuDe = gb.Text,
                    DemKhung = gap,
                    LuoiBang = luoi,
                    // 32 = vùng tiêu đề thẻ
                    Padding = new Padding(Px(f, 12 + gap), Px(f, 32 + gap), Px(f, 12 + gap), Px(f, 6 + gap))
                };
                var viTri = cha.GetPositionFromControl(gb);
                cha.Controls.Remove(gb);
                cha.Controls.Add(the, viTri.Column, viTri.Row);
                foreach (var c in con)
                {
                    gb.Controls.Remove(c);
                    c.Dock = DockStyle.Fill;
                    the.Controls.Add(c);
                }
                gb.Tag = the;   // form vẫn giữ tham chiếu GroupBox: DatTieuDe đi qua đây
                if (luoi != null) DinhLuoi(luoi);
            }
        }

        private static void DinhLuoi(DataGridView luoi)
        {
            luoi.BackgroundColor = Color.White;
            luoi.Font = FontBang;
            luoi.GridColor = MauKeBang;
            luoi.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            luoi.MultiSelect = false;
            luoi.EnableHeadersVisualStyles = false;
            var h = luoi.ColumnHeadersDefaultCellStyle;
            h.BackColor = MauTieuDeBang;
            h.ForeColor = MauChuTieuDeBang;
            h.SelectionBackColor = MauTieuDeBang;
            h.SelectionForeColor = MauChuTieuDeBang;
            h.Font = FontTieuDeBang;
            h.WrapMode = DataGridViewTriState.True;
            // Bảng khen thưởng (tiêu đề dài): cao theo số dòng chữ, màn hình hẹp không bị cắt. Bảng 1 dòng: cao cố định
            // (chỉ tính lại khi thêm cột / đổi cỡ - chế độ AutoSize của lưới tính lại liên tục, mở trang chậm gấp đôi)
            if (luoi.ColumnHeadersHeight > 40)
            {
                void CaoTheoChu() => An(() => { if (luoi.ColumnCount > 0) luoi.AutoResizeColumnHeadersHeight(); }, "CaoTieuDe");
                luoi.ColumnAdded += (_, e) => { if (e.Column.Index == CotCuoiKhenThuong) CaoTheoChu(); };
                luoi.SizeChanged += (_, _) => CaoTheoChu();
            }
            else luoi.ColumnHeadersHeight = Px(luoi, 34);
            luoi.DefaultCellStyle.ForeColor = MauChuBang;
            luoi.DefaultCellStyle.SelectionBackColor = MauChonDong;
            luoi.DefaultCellStyle.SelectionForeColor = MauChuChon;
            if (luoi is not Krypton.Toolkit.KryptonDataGridView k) return;
            k.GridStyles.Style = Krypton.Toolkit.DataGridViewStyle.List;
            k.StateCommon.Background.Color1 = Color.White;
            k.StateCommon.HeaderColumn.Content.Color1 = MauChuTieuDeBang;
            k.StateCommon.HeaderColumn.Content.Font = FontTieuDeBang;
            k.StateCommon.HeaderColumn.Content.MultiLine = Krypton.Toolkit.InheritBool.True;
            k.StateCommon.HeaderColumn.Content.TextH = Krypton.Toolkit.PaletteRelativeAlign.Center;
            k.StateCommon.DataCell.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.All;
            k.StateCommon.DataCell.Border.Color1 = MauKeBang;
            k.StateCommon.DataCell.Border.Width = 1;
            k.StateCommon.DataCell.Content.Color1 = MauChuBang;
            k.StateSelected.DataCell.Back.Color1 = MauChonDong;
            k.StateSelected.DataCell.Back.Color2 = MauChonDong;
            k.StateSelected.DataCell.Content.Color1 = MauChuChon;
            foreach (var (nen, vien) in new[]
                     {
                         (k.StateCommon.HeaderColumn.Back, k.StateCommon.HeaderColumn.Border),
                         (k.StateTracking.HeaderColumn.Back, k.StateTracking.HeaderColumn.Border),
                         (k.StatePressed.HeaderColumn.Back, k.StatePressed.HeaderColumn.Border)
                     })
            {
                nen.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
                nen.Color1 = MauTieuDeBang; nen.Color2 = MauTieuDeBang;
                vien.Color1 = MauTieuDeBang; vien.Color2 = MauTieuDeBang;
            }
        }

        private static void DinhDieuKhien(Form f)
        {
            var nhan = Tim<Label>(f, "label_ThoiGianLoc");
            if (nhan != null) nhan.ForeColor = Color.FromArgb(71, 85, 105);
            var cacNut = new[] { "kryptonButton_XuatData", "kryptonButton_Dong" }
                .Select(ten => Tim<Krypton.Toolkit.KryptonButton>(f, ten)).OfType<Krypton.Toolkit.KryptonButton>().ToArray();
            foreach (var nut in cacNut) DinhNut(nut);
            var combo = Tim<ComboBox>(f, "comboBox_ThoiGianLoc");
            if (combo == null) return;
            // ComboBox không đặt thẳng Height được: chuyển sang tự vẽ + ItemHeight để cao lên, rồi cho 2 nút cao ĐÚNG BẰNG nó
            combo.DrawMode = DrawMode.OwnerDrawFixed;
            combo.ItemHeight = Px(f, 28);
            if (combo.Parent is not TableLayoutPanel hang) return;
            // Bảng bố cục canh giữa ComboBox theo chiều cao "ưa thích" (nhỏ hơn thật) => tự canh: cả 3 bám mép trên, cùng lề
            combo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            foreach (var nut in cacNut) nut.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            void CanBangNhau(object? s, EventArgs e)
            {
                var le = new Padding(3, Math.Max(0, (hang.Height - combo.Height) / 2), 3, 0);
                combo.Margin = le;
                foreach (var nut in cacNut)
                {
                    nut.Height = combo.Height;
                    nut.Margin = le;
                }
            }
            combo.SizeChanged += CanBangNhau;
            hang.SizeChanged += CanBangNhau;
            f.Load += CanBangNhau;   // sau khi mọi co giãn theo DPI đã xong
            CanBangNhau(null, EventArgs.Empty);
            OComboWebF4.Gan(combo);
        }

        private static void DinhNut(Krypton.Toolkit.KryptonButton nut)
        {
            Color nen = Color.FromArgb(237, 233, 254), re = Color.FromArgb(221, 214, 254),
                  nhanXuong = Color.FromArgb(196, 181, 253), chu = Color.FromArgb(109, 40, 217);
            nut.StateCommon.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            nut.StateCommon.Border.Rounding = 8F;
            nut.StateCommon.Border.Width = 1;
            nut.StateCommon.Content.ShortText.Font = FontNut;
            foreach (var (trangThai, mau) in new[] { (nut.StateNormal, nen), (nut.StateTracking, re), (nut.StatePressed, nhanXuong) })
            {
                trangThai.Back.Color1 = mau; trangThai.Back.Color2 = mau;
                trangThai.Border.Color1 = nhanXuong; trangThai.Border.Color2 = nhanXuong;
                trangThai.Content.ShortText.Color1 = chu;
            }
            foreach (var ghiDe in new[] { nut.OverrideFocus, nut.OverrideDefault })
            {
                ghiDe.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
                ghiDe.Back.Color1 = nen; ghiDe.Back.Color2 = nen;
                ghiDe.Border.Color1 = nhanXuong; ghiDe.Border.Color2 = nhanXuong;
                ghiDe.Content.ShortText.Color1 = chu;
            }
            nut.Cursor = Cursors.Hand;
        }

        private static void DinhThanhTrangThai(Form f)
        {
            var ss = Tim<StatusStrip>(f, "statusStrip1");
            if (ss == null) return;
            ss.BackColor = Color.White;
            ss.ForeColor = Color.FromArgb(71, 85, 105);
            ss.Padding = new Padding(10, 0, 16, 0);
        }
    }
}
