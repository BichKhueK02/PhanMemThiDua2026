// TÓM TẮT MODULE Module_GiaoDienChung (tự sinh bằng công cụ quét Roslyn E:\25. TomTatModule, không sửa tay, chạy lại công cụ để cập nhật)
// Khai báo: Module_GiaoDienChung (static class), Module_FormKhongVien (static class)
// Được dùng ở 27 tệp: 1 form, 26 module.
//    Các form gọi: Form7_2_CongCu_CauHinhCSDL
//    Các module gọi: Module_GiaoDien_1_6_HeThong_TrangChu, Module_GiaoDien_1_8_HeThong_TaiKhoanDaDangKy, Module_GiaoDien_1_9_HeThong_NhatKy,
//       Module_GiaoDien_2_2_PhanLoai_DanhSach, Module_GiaoDien_2_3_PhanLoai_NhapCBCS, Module_GiaoDien_2_10_PhanLoai_CBCSTrongDienQuanLy,
//       Module_GiaoDien_3_2_ThiDua_CaNhan, Module_GiaoDien_3_3_ThiDua_TapThe, Module_GiaoDien_3_4_ThiDua_CaNhanNamCu,
//       Module_GiaoDien_3_8_ThiDua_KetQuaTuan, Module_GiaoDien_3_9_ThiDua_TinhPhanLoaiThang, Module_GiaoDien_4_2_KhenThuong_CaNhan,
//       Module_GiaoDien_4_3_KhenThuong_TapThe, Module_GiaoDien_4_5_KhenThuong_TapTheNamCu, Module_GiaoDien_5_2_3_BaNhat_QuanLyVaSoVang,
//       Module_GiaoDien_6_1_CaiDat_TrangChinh, Module_GiaoDien_6_2_CaiDat_DanhSachDonVi, Module_GiaoDien_6_3_CaiDat_DonViTrucThuoc,
//       Module_GiaoDien_6_5_CaiDat_ChiHuyKyDuyet, Module_GiaoDien_6_6_CaiDat_TinhThanhPho, Module_GiaoDien_6_7_CaiDat_LichXet,
//       Module_GiaoDien_6_8_CaiDat_TyLeQuyDinhE29, Module_GiaoDien_6_9_CaiDat_TyLeBanChiHuy, Module_GiaoDien_6_10_CaiDat_TyLeBaNhat,
//       Module_GiaoDien_6_11_CaiDat_TyLeXetThiDuaNam, Module_KhoiDongLai
//
// 1. Hàm BocControlBangThe được gọi ở 2 tệp:
//    - Module_GiaoDien_4_3_KhenThuong_TapThe, trong hàm: BocCacThe
//    - Module_GiaoDien_4_5_KhenThuong_TapTheNamCu, trong hàm: BocCacThe
//
// 2. Hàm DatCot được gọi ở 2 tệp:
//    - Module_GiaoDien_2_2_PhanLoai_DanhSach, trong hàm: CanHangTren
//    - Module_GiaoDien_6_1_CaiDat_TrangChinh, trong hàm: CanTabThongSo, CanTabTieuDe
//
// 3. Hàm DatHang được gọi ở 2 tệp:
//    - Module_GiaoDien_2_2_PhanLoai_DanhSach, trong hàm: CanHangTren
//    - Module_GiaoDien_6_1_CaiDat_TrangChinh, trong hàm: CanBoCuc, CanTabThongSo, CanTabTieuDe
//
// 4. Hàm KieuNutBoTron được gọi ở 20 tệp:
//    - Module_GiaoDien_1_6_HeThong_TrangChu, trong hàm: KieuNut
//    - Module_GiaoDien_1_8_HeThong_TaiKhoanDaDangKy, trong hàm: KieuNut
//    - Module_GiaoDien_1_9_HeThong_NhatKy, trong hàm: KieuNut
//    - Module_GiaoDien_3_2_ThiDua_CaNhan, trong hàm: KieuNut
//    - Module_GiaoDien_3_3_ThiDua_TapThe, trong hàm: KieuNut
//    - Module_GiaoDien_3_4_ThiDua_CaNhanNamCu, trong hàm: KieuNut
//    - Module_GiaoDien_3_8_ThiDua_KetQuaTuan, trong hàm: KieuNut
//    - Module_GiaoDien_4_2_KhenThuong_CaNhan, trong hàm: KieuNut
//    - Module_GiaoDien_4_3_KhenThuong_TapThe, trong hàm: KieuNut
//    - Module_GiaoDien_4_5_KhenThuong_TapTheNamCu, trong hàm: KieuNut
//    - Module_GiaoDien_5_2_3_BaNhat_QuanLyVaSoVang, trong hàm: KieuNut
//    - Module_GiaoDien_6_2_CaiDat_DanhSachDonVi, trong hàm: KieuNut
//    - Module_GiaoDien_6_3_CaiDat_DonViTrucThuoc, trong hàm: KieuNut
//    - Module_GiaoDien_6_5_CaiDat_ChiHuyKyDuyet, trong hàm: KieuNut
//    - Module_GiaoDien_6_6_CaiDat_TinhThanhPho, trong hàm: KieuNut
//    - Module_GiaoDien_6_7_CaiDat_LichXet, trong hàm: KieuNut
//    - Module_GiaoDien_6_8_CaiDat_TyLeQuyDinhE29, trong hàm: KieuNut
//    - Module_GiaoDien_6_9_CaiDat_TyLeBanChiHuy, trong hàm: KieuNut
//    - Module_GiaoDien_6_10_CaiDat_TyLeBaNhat, trong hàm: KieuNut
//    - Module_GiaoDien_6_11_CaiDat_TyLeXetThiDuaNam, trong hàm: KieuNut
//
// 5. Hàm KieuNutVienDeuTrangThai được gọi ở 3 tệp:
//    - Module_GiaoDien_2_2_PhanLoai_DanhSach, trong hàm: KieuNut
//    - Module_GiaoDien_2_3_PhanLoai_NhapCBCS, trong hàm: KieuNut
//    - Module_GiaoDien_2_10_PhanLoai_CBCSTrongDienQuanLy, trong hàm: KieuNut
//
// 6. Hàm KieuVienOBoTron được gọi ở 12 tệp:
//    - Module_GiaoDien_1_9_HeThong_NhatKy, trong hàm: KieuOKrypton
//    - Module_GiaoDien_3_2_ThiDua_CaNhan, trong hàm: KieuVienO
//    - Module_GiaoDien_3_4_ThiDua_CaNhanNamCu, trong hàm: KieuVienO
//    - Module_GiaoDien_4_2_KhenThuong_CaNhan, trong hàm: KieuVienO
//    - Module_GiaoDien_4_3_KhenThuong_TapThe, trong hàm: KieuVienO
//    - Module_GiaoDien_4_5_KhenThuong_TapTheNamCu, trong hàm: KieuVienO
//    - Module_GiaoDien_6_2_CaiDat_DanhSachDonVi, trong hàm: KieuOKrypton
//    - Module_GiaoDien_6_5_CaiDat_ChiHuyKyDuyet, trong hàm: KieuOKrypton
//    - Module_GiaoDien_6_8_CaiDat_TyLeQuyDinhE29, trong hàm: KieuOKrypton
//    - Module_GiaoDien_6_9_CaiDat_TyLeBanChiHuy, trong hàm: KieuOKrypton
//    - Module_GiaoDien_6_10_CaiDat_TyLeBaNhat, trong hàm: KieuOKrypton
//    - Module_GiaoDien_6_11_CaiDat_TyLeXetThiDuaNam, trong hàm: KieuOKrypton
//
// 7. Hàm MauLuoiSauNap được gọi ở 2 tệp:
//    - Module_GiaoDien_5_2_3_BaNhat_QuanLyVaSoVang, trong hàm: MauSauNap
//    - Module_GiaoDien_6_3_CaiDat_DonViTrucThuoc, trong hàm: MauSauNap
//
// 8. Hàm Module_FormKhongVien.ApDung được gọi ở 1 tệp:
//    - Form7_2_CongCu_CauHinhCSDL, trong hàm: khởi tạo
//
// 9. Hàm Module_FormKhongVien.BoGocCoVien được gọi ở 1 tệp:
//    - Module_KhoiDongLai, trong hàm: khởi tạo
//
// 10. Hàm TatCa được gọi ở 12 tệp:
//    - Module_GiaoDien_1_6_HeThong_TrangChu, trong hàm: BoTronCacCombo, CanBoCuc
//    - Module_GiaoDien_1_9_HeThong_NhatKy, trong hàm: BoTronCacCombo
//    - Module_GiaoDien_3_2_ThiDua_CaNhan, trong hàm: BoTronCacCombo
//    - Module_GiaoDien_3_3_ThiDua_TapThe, trong hàm: BoTronCacCombo
//    - Module_GiaoDien_3_4_ThiDua_CaNhanNamCu, trong hàm: BoTronCacCombo
//    - Module_GiaoDien_3_9_ThiDua_TinhPhanLoaiThang, trong hàm: BoTronCacCombo
//    - Module_GiaoDien_4_2_KhenThuong_CaNhan, trong hàm: BoTronCacCombo
//    - Module_GiaoDien_4_3_KhenThuong_TapThe, trong hàm: BoTronCacCombo
//    - Module_GiaoDien_4_5_KhenThuong_TapTheNamCu, trong hàm: BoTronCacCombo
//    - Module_GiaoDien_5_2_3_BaNhat_QuanLyVaSoVang, trong hàm: BoTronCacCombo, HoanThien
//    - Module_GiaoDien_6_3_CaiDat_DonViTrucThuoc, trong hàm: HoanThien
//    - Module_GiaoDien_6_6_CaiDat_TinhThanhPho, trong hàm: HoanThien
//
// 11. Hàm ThayBangThe được gọi ở 3 tệp:
//    - Module_GiaoDien_3_8_ThiDua_KetQuaTuan, trong hàm: BocDauTrang
//    - Module_GiaoDien_6_2_CaiDat_DanhSachDonVi, trong hàm: BocTheNhap
//    - Module_GiaoDien_6_5_CaiDat_ChiHuyKyDuyet, trong hàm: BocTheNhap
//
// 12. Hàm ThayGroupBoxBangThe được gọi ở 2 tệp:
//    - Module_GiaoDien_4_3_KhenThuong_TapThe, trong hàm: BocCacThe
//    - Module_GiaoDien_4_5_KhenThuong_TapTheNamCu, trong hàm: BocCacThe
//
// 13. Hàm TieuDeBangPhang được gọi ở 15 tệp:
//    - Module_GiaoDien_1_6_HeThong_TrangChu, trong hàm: TieuDePhang
//    - Module_GiaoDien_1_8_HeThong_TaiKhoanDaDangKy, trong hàm: TieuDePhang
//    - Module_GiaoDien_1_9_HeThong_NhatKy, trong hàm: TieuDePhang
//    - Module_GiaoDien_3_2_ThiDua_CaNhan, trong hàm: TieuDePhang
//    - Module_GiaoDien_3_3_ThiDua_TapThe, trong hàm: TieuDePhang
//    - Module_GiaoDien_3_4_ThiDua_CaNhanNamCu, trong hàm: TieuDePhang
//    - Module_GiaoDien_3_9_ThiDua_TinhPhanLoaiThang, trong hàm: TieuDePhang
//    - Module_GiaoDien_4_2_KhenThuong_CaNhan, trong hàm: TieuDePhang
//    - Module_GiaoDien_4_3_KhenThuong_TapThe, trong hàm: TieuDePhang
//    - Module_GiaoDien_4_5_KhenThuong_TapTheNamCu, trong hàm: TieuDePhang
//    - Module_GiaoDien_5_2_3_BaNhat_QuanLyVaSoVang, trong hàm: TieuDePhang
//    - Module_GiaoDien_6_2_CaiDat_DanhSachDonVi, trong hàm: TieuDePhang
//    - Module_GiaoDien_6_3_CaiDat_DonViTrucThuoc, trong hàm: TieuDePhang
//    - Module_GiaoDien_6_5_CaiDat_ChiHuyKyDuyet, trong hàm: TieuDePhang
//    - Module_GiaoDien_6_6_CaiDat_TinhThanhPho, trong hàm: TieuDePhang
//
// 14. Hàm VeKhungBangNhap được gọi ở 2 tệp:
//    - Module_GiaoDien_6_8_CaiDat_TyLeQuyDinhE29, trong hàm: VeBangNhap
//    - Module_GiaoDien_6_9_CaiDat_TyLeBanChiHuy, trong hàm: VeBangNhap
//
// 15. Hàm VeOGocSTT được gọi ở 2 tệp:
//    - Module_GiaoDien_2_2_PhanLoai_DanhSach, trong hàm: DinhVungLuoi
//    - Module_GiaoDien_2_3_PhanLoai_NhapCBCS, trong hàm: DinhLuoi
// HẾT TÓM TẮT MODULE Module_GiaoDienChung
using System.Drawing.Drawing2D;
using Krypton.Toolkit;
using static PhanMemThiDua2026.Module_HinhVe;
using System.Runtime.InteropServices;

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

        /// <summary>Đặt chiều cao cố định cho hàng (chỉ gán khi khác => không layout lại vô ích). Hàng không tồn tại => bỏ qua.</summary>
        public static void DatHang(TableLayoutPanel t, int hang, int cao)
        {
            if (hang >= t.RowStyles.Count) return;
            var st = t.RowStyles[hang];
            if (st.SizeType != SizeType.Absolute || Math.Abs(st.Height - cao) > 0.5f)
                t.RowStyles[hang] = new RowStyle(SizeType.Absolute, cao);
        }

        /// <summary>Đặt độ rộng cố định cho cột (chỉ gán khi khác). Cột không tồn tại => bỏ qua.</summary>
        public static void DatCot(TableLayoutPanel t, int cot, int rong)
        {
            if (cot >= t.ColumnStyles.Count) return;
            var st = t.ColumnStyles[cot];
            if (st.SizeType != SizeType.Absolute || Math.Abs(st.Width - rong) > 0.5f)
                t.ColumnStyles[cot] = new ColumnStyle(SizeType.Absolute, rong);
        }

        /// <summary>
        /// Gắn vào CellPainting: ô góc trên-trái của lưới (phía trên cột số thứ tự) vẽ chữ "STT" tông tím nhạt.
        /// Tự vẽ nền + chữ nên không phụ thuộc cách Krypton vẽ ô này; chỉ trình bày, không đụng dữ liệu.
        /// </summary>
        public static void VeOGocSTT(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex != -1 || e.ColumnIndex != -1 || sender is not DataGridView dgv) return;
            var o = e.CellBounds;
            using (var nen = new SolidBrush(Color.FromArgb(237, 233, 254)))
                e.Graphics!.FillRectangle(nen, o);
            using (var vien = new Pen(Color.FromArgb(221, 214, 254)))
            {
                e.Graphics.DrawLine(vien, o.Left, o.Bottom - 1, o.Right - 1, o.Bottom - 1);
                e.Graphics.DrawLine(vien, o.Right - 1, o.Top, o.Right - 1, o.Bottom - 1);
            }
            var font = dgv.ColumnHeadersDefaultCellStyle.Font ?? dgv.Font;   // cùng font đậm với tiêu đề cột
            TextRenderer.DrawText(e.Graphics, "STT", font, o, Color.FromArgb(91, 33, 182),
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine);
            e.Handled = true;
        }

        /// <summary>
        /// Màu dòng kẻ + dòng chọn của lưới kiểu web (xám nhạt / xanh dương nhạt). Mã gốc của form đặt lại màu cũ mỗi lần nạp dữ liệu
        /// => gọi lại sau mỗi lần nạp.
        /// </summary>
        public static void MauLuoiSauNap(KryptonDataGridView d)
        {
            if (d.IsDisposed) return;
            d.StateCommon.DataCell.Border.Color1 = Color.FromArgb(235, 238, 243);
            d.StateSelected.DataCell.Back.Color1 = Color.FromArgb(239, 246, 255);
            d.StateSelected.DataCell.Back.Color2 = Color.FromArgb(239, 246, 255);
            d.StateSelected.DataCell.Content.Color1 = Color.FromArgb(29, 78, 216);
        }

        /// <summary>
        /// Thay 1 control nằm trong ô TableLayoutPanel bằng TheBoGocF4 (thẻ trắng bo góc của Form1_6_HeThong_TrangChu) đúng ô đó,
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

// ════════════════════ Phần gộp từ Module_FormKhongVien.cs (2026-12-09) ════════════════════
///TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026
namespace PhanMemThiDua2026
{
    /// <summary>
    /// Form không viền, bo góc, kéo thả bằng chuột. Dùng chung cho Form7_2_CongCu_CauHinhCSDL và Form6_14_CaiDat_GoCaiDat.
    /// Gọi 1 lần trong hàm khởi tạo, ngay sau InitializeComponent():
    ///     Module_FormKhongVien.ApDung(this, this, cardPanel, pnlHeader, picLogo, lblTitle, lblSubtitle);
    /// - Windows 11: nhờ DWM bo góc gốc của hệ điều hành (mép mịn, có viền mảnh), KHÔNG dùng Region.
    /// - Windows 10 trở xuống: dùng Region bo góc (mép hơi răng cưa do GDI không khử răng cưa cho Region).
    /// </summary>
    internal static class Module_FormKhongVien
    {
        private const int WM_NCLBUTTONDOWN = 0xA1;
        private const int HTCAPTION = 0x2;
        private const int BAN_KINH_REGION = 14;              // pixel ở 96 DPI, chỉ dùng cho nhánh Region (Windows 10)
        private const int DWMWA_WINDOW_CORNER_PREFERENCE = 33;
        private const int DWMWA_BORDER_COLOR = 34;
        private const int DWMWCP_ROUND = 2;
        private const int BUILD_WINDOWS_11 = 22000;
        // COLORREF = 0x00BBGGRR  (viền slate-600: 71,85,105)
        private const int MAU_VIEN_DWM = 71 | (85 << 8) | (105 << 16);
        [DllImport("user32.dll")] private static extern bool ReleaseCapture();
        [DllImport("user32.dll")] private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);
        [DllImport("dwmapi.dll")] private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int value, int size);
        /// <param name="vungKeo">Các điều khiển cho phép nắm kéo cả form (nên gồm chính form và các panel/nhãn/logo phủ lên nó).</param>
        public static void ApDung(Form form, params Control[] vungKeo)
        {
            form.HandleCreated += (_, _) => BoGoc(form);
            form.SizeChanged += (_, _) =>
            {
                // Chỉ nhánh Region mới cần tính lại khi đổi kích thước/DPI
                if (form.IsHandleCreated && form.Region != null) BoGocRegion(form);
            };
            foreach (Control c in vungKeo)
                c.MouseDown += (_, e) => KeoForm(form, e);
        }
        /// <summary>Chỉ bo góc (không gắn kéo thả), viền theo màu chỉ định. Gọi trong hàm khởi tạo của form không viền, kích thước cố định.</summary>
        public static void BoGocCoVien(Form form, Color mauVien)
        {
            int colorRef = mauVien.R | (mauVien.G << 8) | (mauVien.B << 16);
            form.HandleCreated += (_, _) => BoGoc(form, colorRef);
        }
        private static void BoGoc(Form form, int mauVien = MAU_VIEN_DWM)
        {
            if (!BoGocHeThong(form, mauVien)) BoGocRegion(form);
        }
        // Windows 11: bo góc gốc + màu viền; trả về false nếu hệ điều hành không hỗ trợ
        private static bool BoGocHeThong(Form form, int mauVien)
        {
            try
            {
                if (Environment.OSVersion.Version.Build < BUILD_WINDOWS_11) return false;
                int kieu = DWMWCP_ROUND;
                if (DwmSetWindowAttribute(form.Handle, DWMWA_WINDOW_CORNER_PREFERENCE, ref kieu, sizeof(int)) != 0) return false;
                DwmSetWindowAttribute(form.Handle, DWMWA_BORDER_COLOR, ref mauVien, sizeof(int));   // lỗi ở bước này không quan trọng
                Region? cu = form.Region;
                if (cu != null) { form.Region = null; cu.Dispose(); }
                return true;
            }
            catch (Exception ex) when (ex is DllNotFoundException || ex is EntryPointNotFoundException)
            {
                return false;
            }
        }
        private static void BoGocRegion(Form form)
        {
            int w = form.Width, h = form.Height;
            if (w <= 0 || h <= 0) return;
            int d = Math.Min((int)Math.Round(BAN_KINH_REGION * 2 * form.DeviceDpi / 96.0), Math.Min(w, h));
            using var path = new GraphicsPath();
            path.AddArc(0, 0, d, d, 180, 90);
            path.AddArc(w - d, 0, d, d, 270, 90);
            path.AddArc(w - d, h - d, d, d, 0, 90);
            path.AddArc(0, h - d, d, d, 90, 90);
            path.CloseFigure();
            Region? cu = form.Region;
            form.Region = new Region(path);
            cu?.Dispose();
        }
        private static void KeoForm(Form form, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left || !form.IsHandleCreated) return;
            ReleaseCapture();
            SendMessage(form.Handle, WM_NCLBUTTONDOWN, (IntPtr)HTCAPTION, IntPtr.Zero);
        }
    }
}
