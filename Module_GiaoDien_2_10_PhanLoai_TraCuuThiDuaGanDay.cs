using System.Diagnostics;
using Color = System.Drawing.Color;
using Font = System.Drawing.Font;
namespace PhanMemThiDua2026
{
    // =====================================================================================
    //  GIAO DIỆN "KIỂU TRANG WEB" CHO Form2_10_PhanLoai_TraCuuThiDuaGanDay — CHỈ TRÌNH BÀY, KHÔNG CÓ LOGIC NGHIỆP VỤ
    //  Cùng ngôn ngữ thiết kế với Form3_03_ThiDua_CaNhanNamCu / Form6_07_CaiDat_LichXet: combo bo tròn, bảng tiêu đề tím nhạt, nút theme tím.
    //  Bố cục, thẻ bo góc, cỡ chữ nhãn, màu nền: khai báo trong Designer của Form2_10_PhanLoai_TraCuuThiDuaGanDay - ở đây chỉ còn phần Designer không làm được.
    //  - Dùng lại TheBoGocF4 và OComboWebF4 trong Module_GiaoDien_1_06_HeThong_TrangChu.cs (file đó phải còn trong project).
    //  - Dùng trong Form2_10_PhanLoai_TraCuuThiDuaGanDay: constructor, sau InitializeComponent:   Module_GiaoDien_2_10_PhanLoai_TraCuuThiDuaGanDay.ApDung(this);
    // =====================================================================================
    internal static class Module_GiaoDien_2_10_PhanLoai_TraCuuThiDuaGanDay
    {
        private static readonly int CotCuoiKhenThuong = Module_TraCuuGanDay.CotKhenThuong.Length - 1;
        private static readonly Color MauTieuDeBang = Color.FromArgb(238, 232, 255);
        private static readonly Color MauChuTieuDeBang = Color.FromArgb(91, 33, 182);
        private static readonly Color MauKeBang = Color.FromArgb(235, 238, 243);
        private static readonly Color MauChuBang = Color.FromArgb(51, 65, 85);
        private static readonly Color MauChonDong = Color.FromArgb(239, 246, 255);
        private static readonly Color MauChuChon = Color.FromArgb(29, 78, 216);
        private static readonly Font FontNut = new Font(Module_HeThong.TenFontHeThongDam, 9F, FontStyle.Regular, GraphicsUnit.Point);
        private static readonly Font FontBang = new Font(Module_HeThong.TenFontHeThong, 9.5F, FontStyle.Regular, GraphicsUnit.Point);
        private static readonly Font FontTieuDeBang = new Font(Module_HeThong.TenFontHeThongDam, 9F, FontStyle.Regular, GraphicsUnit.Point);

        public static void ApDung(Form f)
        {
            f.SuspendLayout();
            try
            {
                foreach (var luoi in TatCa<DataGridView>(f)) An(() => DinhLuoi(luoi), "Luoi");
                An(() => DinhDieuKhien(f), "DieuKhien");
            }
            finally
            {
                f.ResumeLayout(true);
            }
        }

        private static void An(Action viec, string ten)
        {
            try { viec(); }
            catch (Exception ex) { Debug.WriteLine($"[Module_GiaoDien_2_10_PhanLoai_TraCuuThiDuaGanDay.{ten}] {ex.Message}"); }
        }

        private static IEnumerable<T> TatCa<T>(Control goc) where T : Control
            => goc.Controls.Cast<Control>().SelectMany(c => c is T t ? new[] { t } : TatCa<T>(c));

        private static T? Tim<T>(Control goc, string ten) where T : Control
            => goc.Controls.Find(ten, true).OfType<T>().FirstOrDefault();

        private static int Px(Control c, int v) => (int)Math.Round(v * c.DeviceDpi / 96.0);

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
            if (luoi.Name == "kryptonDataGridView_KhenThuong")
            {
                void CaoTheoChu() => An(() => { if (luoi.ColumnCount > 0) luoi.AutoResizeColumnHeadersHeight(); }, "CaoTieuDe");
                luoi.ColumnAdded += (_, e) => { if (e.Column.Index == CotCuoiKhenThuong) CaoTheoChu(); };
                luoi.SizeChanged += (_, _) => CaoTheoChu();
            }
            else luoi.ColumnHeadersHeight = Px(luoi, 30);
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
            var cacNut = TatCa<Krypton.Toolkit.KryptonButton>(f).ToArray();
            foreach (var nut in cacNut) DinhNut(nut);
            var combo = Tim<ComboBox>(f, "comboBox_ThoiGianLoc");
            if (combo == null || cacNut.Length == 0) return;
            // ComboBox không đặt thẳng Height được: chỉnh ItemHeight cho cao ĐÚNG BẰNG nút (nút lấp đầy dòng của bảng bố cục)
            var mau = cacNut[0];
            void CaoBangNut(object? s, EventArgs e)
            {
                int lech = mau.Height - combo.Height;
                if (lech != 0) combo.ItemHeight = Math.Max(15, combo.ItemHeight + lech);
            }
            mau.SizeChanged += CaoBangNut;
            f.Load += CaoBangNut;   // sau khi mọi co giãn theo DPI đã xong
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
    }
}
