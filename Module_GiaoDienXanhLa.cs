// TÓM TẮT MODULE Module_GiaoDienXanhLa (tự sinh bằng công cụ quét Roslyn E:\25. TomTatModule, không sửa tay, chạy lại công cụ để cập nhật)
// Khai báo: Module_GiaoDienXanhLa (static class), KhungXanh (class), TheXanh (class)
// Được dùng ở 13 tệp: 4 form, 9 module.
//    Các form gọi: Form3_10_ThiDua_XuatExcelTinhToan, Form3_14_ThiDua_QuanLyQuyetDinh, Form3_15_ThiDua_NapQuyetDinh, Form6_14_CaiDat_GoCaiDat
//    Các module gọi: Module_GiaoDien_1_2_HeThong_DangKyTaiKhoan, Module_GiaoDien_1_3_HeThong_QuenMatKhau,
//       Module_GiaoDien_1_7_HeThong_ThongTinNguoiDung, Module_GiaoDien_6_13_CaiDat_PhienBanVaLienHe, Module_GiaoDien_6_14_CaiDat_GoCaiDat,
//       Module_GiaoDienHopThongTin, Module_HopThoaiViTriSai, Module_HopThoaiXanhLa, Module_QuyetDinhThiDua
//
// 1. Hằng CaoDauTrang được dùng ở 9 tệp:
//    - Form3_15_ThiDua_NapQuyetDinh, trong hàm: DungGiaoDien
//    - Module_GiaoDien_1_2_HeThong_DangKyTaiKhoan, trong hàm: Dung
//    - Module_GiaoDien_1_3_HeThong_QuenMatKhau, trong hàm: Dung
//    - Module_GiaoDien_1_7_HeThong_ThongTinNguoiDung, trong hàm: Dung
//    - Module_GiaoDien_6_13_CaiDat_PhienBanVaLienHe, trong hàm: Dung, DungKhung
//    - Module_GiaoDien_6_14_CaiDat_GoCaiDat, trong hàm: Dung
//    - Module_GiaoDienHopThongTin, trong hàm: Hien
//    - Module_HopThoaiViTriSai, trong hàm: khởi tạo
//    - Module_HopThoaiXanhLa, trong hàm: khởi tạo
//
// 2. Hàm Chuyen được gọi ở 5 tệp:
//    - Module_GiaoDien_1_2_HeThong_DangKyTaiKhoan, trong hàm: Dung
//    - Module_GiaoDien_1_3_HeThong_QuenMatKhau, trong hàm: Dung, khởi tạo
//    - Module_GiaoDien_1_7_HeThong_ThongTinNguoiDung, trong hàm: Dung
//    - Module_GiaoDien_6_13_CaiDat_PhienBanVaLienHe, trong hàm: DungKhung
//    - Module_GiaoDien_6_14_CaiDat_GoCaiDat, trong hàm: Dung
//
// 3. Biến FontNhan được dùng ở 3 tệp:
//    - Form3_14_ThiDua_QuanLyQuyetDinh, trong hàm: HoiNam
//    - Form3_15_ThiDua_NapQuyetDinh, trong hàm: BangThongTin
//    - Module_GiaoDien_1_3_HeThong_QuenMatKhau, trong hàm: Dung
//
// 4. Biến FontNut được dùng ở 1 tệp:
//    - Module_GiaoDien_6_13_CaiDat_PhienBanVaLienHe, trong hàm: khởi tạo
//
// 5. Biến FontO được dùng ở 4 tệp:
//    - Form3_14_ThiDua_QuanLyQuyetDinh, trong hàm: DungGiaoDien, HoiNam, HoiTen
//    - Form3_15_ThiDua_NapQuyetDinh, trong hàm: DungGiaoDien
//    - Module_GiaoDien_1_2_HeThong_DangKyTaiKhoan, trong hàm: Dung
//    - Module_GiaoDien_1_3_HeThong_QuenMatKhau, trong hàm: khởi tạo
//
// 6. Biến FontTieuDeThe được dùng ở 2 tệp:
//    - Form3_14_ThiDua_QuanLyQuyetDinh, trong hàm: TieuDeThe
//    - Form3_15_ThiDua_NapQuyetDinh, trong hàm: TieuDeThe
//
// 7. Lớp KhungXanh được dùng ở 6 tệp:
//    - Module_GiaoDien_1_2_HeThong_DangKyTaiKhoan, trong hàm: Dung
//    - Module_GiaoDien_1_3_HeThong_QuenMatKhau, trong hàm: Dung
//    - Module_GiaoDien_1_7_HeThong_ThongTinNguoiDung, trong hàm: Dung
//    - Module_GiaoDien_6_13_CaiDat_PhienBanVaLienHe, trong hàm: Dung, DungKhung
//    - Module_GiaoDien_6_14_CaiDat_GoCaiDat, trong hàm: Dung
//    - Module_GiaoDienHopThongTin, trong hàm: Hien
//
// 8. Hàm KieuNhan được gọi ở 5 tệp:
//    - Module_GiaoDien_1_2_HeThong_DangKyTaiKhoan, trong hàm: ThemCauHoi, ThemO
//    - Module_GiaoDien_1_3_HeThong_QuenMatKhau, trong hàm: ThemCauHoi, ThemO
//    - Module_GiaoDien_1_7_HeThong_ThongTinNguoiDung, trong hàm: ThemO
//    - Module_GiaoDien_6_13_CaiDat_PhienBanVaLienHe, trong hàm: DungThe
//    - Module_GiaoDien_6_14_CaiDat_GoCaiDat, trong hàm: Dung
//
// 9. Hàm KieuNutChinh được gọi ở 5 tệp:
//    - Form3_10_ThiDua_XuatExcelTinhToan, trong hàm: khởi tạo
//    - Module_GiaoDien_1_2_HeThong_DangKyTaiKhoan, trong hàm: Dung
//    - Module_GiaoDien_1_3_HeThong_QuenMatKhau, trong hàm: Dung
//    - Module_GiaoDien_1_7_HeThong_ThongTinNguoiDung, trong hàm: Dung
//    - Module_GiaoDien_6_13_CaiDat_PhienBanVaLienHe, trong hàm: Dung
//
// 10. Hàm KieuNutNguyHiem được gọi ở 1 tệp:
//    - Module_GiaoDien_6_14_CaiDat_GoCaiDat, trong hàm: Dung
//
// 11. Hàm KieuNutPhu được gọi ở 4 tệp:
//    - Form3_10_ThiDua_XuatExcelTinhToan, trong hàm: khởi tạo
//    - Module_GiaoDien_1_2_HeThong_DangKyTaiKhoan, trong hàm: Dung
//    - Module_GiaoDien_1_3_HeThong_QuenMatKhau, trong hàm: Dung
//    - Module_GiaoDien_6_14_CaiDat_GoCaiDat, trong hàm: Dung
//
// 12. Hàm KieuONhap được gọi ở 4 tệp:
//    - Module_GiaoDien_1_2_HeThong_DangKyTaiKhoan, trong hàm: ThemO
//    - Module_GiaoDien_1_7_HeThong_ThongTinNguoiDung, trong hàm: ThemO
//    - Module_GiaoDien_6_13_CaiDat_PhienBanVaLienHe, trong hàm: DungThe
//    - Module_GiaoDien_6_14_CaiDat_GoCaiDat, trong hàm: Dung
//
// 13. Biến Nen được dùng ở 11 tệp:
//    - Form3_14_ThiDua_QuanLyQuyetDinh, trong hàm: DungGiaoDien, HoiNam, HoiTen
//    - Form3_15_ThiDua_NapQuyetDinh, trong hàm: DungGiaoDien
//    - Module_GiaoDien_1_2_HeThong_DangKyTaiKhoan, trong hàm: Dung
//    - Module_GiaoDien_1_3_HeThong_QuenMatKhau, trong hàm: Dung
//    - Module_GiaoDien_1_7_HeThong_ThongTinNguoiDung, trong hàm: Dung
//    - Module_GiaoDien_6_13_CaiDat_PhienBanVaLienHe, trong hàm: Dung, DungTrang, OnPaint
//    - Module_GiaoDien_6_14_CaiDat_GoCaiDat, trong hàm: Dung
//    - Module_GiaoDienHopThongTin, trong hàm: Hien
//    - Module_HopThoaiViTriSai, trong hàm: OnPaint, khởi tạo
//    - Module_HopThoaiXanhLa, trong hàm: OnPaint, OnPaintBackground, khởi tạo
//    - Module_QuyetDinhThiDua, trong hàm: OnPaintBackground
//
// 14. Hàm Px được gọi ở 8 tệp:
//    - Form3_14_ThiDua_QuanLyQuyetDinh, trong hàm: Px
//    - Form3_15_ThiDua_NapQuyetDinh, trong hàm: Px
//    - Module_GiaoDien_1_2_HeThong_DangKyTaiKhoan, trong hàm: Dung
//    - Module_GiaoDien_1_3_HeThong_QuenMatKhau, trong hàm: Dung, OnLayout, OnPaint, ThemO
//    - Module_GiaoDien_1_7_HeThong_ThongTinNguoiDung, trong hàm: Dung
//    - Module_GiaoDien_6_13_CaiDat_PhienBanVaLienHe, trong hàm: Dung, DungKhung, OnLayout, OnPaint
//    - Module_GiaoDien_6_14_CaiDat_GoCaiDat, trong hàm: Dung
//    - Module_GiaoDienHopThongTin, trong hàm: CaoCua, Hien, OnPaint
//
// 15. Hàm TaoDauTrang được gọi ở 9 tệp:
//    - Form3_15_ThiDua_NapQuyetDinh, trong hàm: DungGiaoDien
//    - Module_GiaoDien_1_2_HeThong_DangKyTaiKhoan, trong hàm: Dung
//    - Module_GiaoDien_1_3_HeThong_QuenMatKhau, trong hàm: Dung
//    - Module_GiaoDien_1_7_HeThong_ThongTinNguoiDung, trong hàm: Dung
//    - Module_GiaoDien_6_13_CaiDat_PhienBanVaLienHe, trong hàm: Dung
//    - Module_GiaoDien_6_14_CaiDat_GoCaiDat, trong hàm: Dung
//    - Module_GiaoDienHopThongTin, trong hàm: Hien
//    - Module_HopThoaiViTriSai, trong hàm: khởi tạo
//    - Module_HopThoaiXanhLa, trong hàm: khởi tạo
//
// 16. Lớp TheXanh được dùng ở 6 tệp:
//    - Module_GiaoDien_1_2_HeThong_DangKyTaiKhoan, trong hàm: Dung, ThemCauHoi, ThemO
//    - Module_GiaoDien_1_3_HeThong_QuenMatKhau, trong hàm: Dung, ThemCauHoi, ThemO
//    - Module_GiaoDien_1_7_HeThong_ThongTinNguoiDung, trong hàm: Dung, ThemO
//    - Module_GiaoDien_6_13_CaiDat_PhienBanVaLienHe, trong hàm: DungThe, DungTrang, OnLayout
//    - Module_GiaoDien_6_14_CaiDat_GoCaiDat, trong hàm: Dung
//    - Module_GiaoDienHopThongTin, trong hàm: Hien
//
// 17. Thuộc tính TheXanh.CaoChuan được dùng ở 2 tệp:
//    - Module_GiaoDien_6_13_CaiDat_PhienBanVaLienHe, trong hàm: OnLayout
//    - Module_GiaoDien_6_14_CaiDat_GoCaiDat, trong hàm: Dung
//
// 18. Hằng TheXanh.CaoHang được dùng ở 2 tệp:
//    - Module_GiaoDien_1_3_HeThong_QuenMatKhau, trong hàm: CaoTheCauHoi, CaoTheKetQua
//    - Module_GiaoDien_1_7_HeThong_ThongTinNguoiDung, trong hàm: CaoThe
//
// 19. Hằng TheXanh.CaoTieuDe được dùng ở 3 tệp:
//    - Module_GiaoDien_1_3_HeThong_QuenMatKhau, trong hàm: CaoTheCauHoi, CaoTheKetQua
//    - Module_GiaoDien_1_7_HeThong_ThongTinNguoiDung, trong hàm: CaoThe
//    - Module_GiaoDienHopThongTin, trong hàm: Hien
//
// 20. Thuộc tính TheXanh.GianHang được dùng ở 1 tệp:
//    - Module_GiaoDien_6_14_CaiDat_GoCaiDat, trong hàm: Dung
//
// 21. Hằng TheXanh.LeDuoi được dùng ở 4 tệp:
//    - Module_GiaoDien_1_3_HeThong_QuenMatKhau, trong hàm: CaoTheCauHoi, CaoTheKetQua
//    - Module_GiaoDien_1_7_HeThong_ThongTinNguoiDung, trong hàm: CaoThe
//    - Module_GiaoDien_6_14_CaiDat_GoCaiDat, trong hàm: Dung
//    - Module_GiaoDienHopThongTin, trong hàm: Hien
//
// 22. Hằng TheXanh.LeNgang được dùng ở 3 tệp:
//    - Module_GiaoDien_1_2_HeThong_DangKyTaiKhoan, trong hàm: Dung
//    - Module_GiaoDien_6_14_CaiDat_GoCaiDat, trong hàm: Dung
//    - Module_GiaoDienHopThongTin, trong hàm: Hien
//
// 23. Hàm TheXanh.Px được gọi ở 5 tệp:
//    - Module_GiaoDien_1_2_HeThong_DangKyTaiKhoan, trong hàm: Dung
//    - Module_GiaoDien_1_3_HeThong_QuenMatKhau, trong hàm: Dung
//    - Module_GiaoDien_1_7_HeThong_ThongTinNguoiDung, trong hàm: Dung
//    - Module_GiaoDien_6_14_CaiDat_GoCaiDat, trong hàm: Dung
//    - Module_GiaoDienHopThongTin, trong hàm: Hien
//
// 24. Hàm TheXanh.Them được gọi ở 5 tệp:
//    - Module_GiaoDien_1_2_HeThong_DangKyTaiKhoan, trong hàm: ThemCauHoi, ThemO
//    - Module_GiaoDien_1_3_HeThong_QuenMatKhau, trong hàm: ThemCauHoi, ThemO
//    - Module_GiaoDien_1_7_HeThong_ThongTinNguoiDung, trong hàm: ThemO
//    - Module_GiaoDien_6_13_CaiDat_PhienBanVaLienHe, trong hàm: DungThe
//    - Module_GiaoDien_6_14_CaiDat_GoCaiDat, trong hàm: Dung
//
// 25. Hàm TheXanh.ThemTuDo được gọi ở 5 tệp:
//    - Module_GiaoDien_1_2_HeThong_DangKyTaiKhoan, trong hàm: Dung
//    - Module_GiaoDien_1_3_HeThong_QuenMatKhau, trong hàm: Dung
//    - Module_GiaoDien_1_7_HeThong_ThongTinNguoiDung, trong hàm: Dung
//    - Module_GiaoDien_6_14_CaiDat_GoCaiDat, trong hàm: Dung
//    - Module_GiaoDienHopThongTin, trong hàm: Hien
//
// 26. Hàm Tim được gọi ở 5 tệp:
//    - Module_GiaoDien_1_2_HeThong_DangKyTaiKhoan, trong hàm: Dung, ThemCauHoi, ThemO
//    - Module_GiaoDien_1_3_HeThong_QuenMatKhau, trong hàm: Dung, ThemCauHoi, ThemO
//    - Module_GiaoDien_1_7_HeThong_ThongTinNguoiDung, trong hàm: Dung, ThemO
//    - Module_GiaoDien_6_13_CaiDat_PhienBanVaLienHe, trong hàm: Dung, DungThe, DungTrang
//    - Module_GiaoDien_6_14_CaiDat_GoCaiDat, trong hàm: Dung
//
// 27. Biến Vien được dùng ở 6 tệp:
//    - Form6_14_CaiDat_GoCaiDat, trong hàm: NormalBorderColor
//    - Module_GiaoDien_1_3_HeThong_QuenMatKhau, trong hàm: OnPaint
//    - Module_GiaoDien_6_13_CaiDat_PhienBanVaLienHe, trong hàm: OnPaint
//    - Module_HopThoaiViTriSai, trong hàm: OnPaint, khởi tạo
//    - Module_HopThoaiXanhLa, trong hàm: OnPaint, OnPaintBackground, khởi tạo
//    - Module_QuyetDinhThiDua, trong hàm: OnPaint, OnPaintBackground
//
// 28. Hàm VienKhiChon được gọi ở 2 tệp:
//    - Module_GiaoDien_1_2_HeThong_DangKyTaiKhoan, trong hàm: ThemO
//    - Module_GiaoDien_1_7_HeThong_ThongTinNguoiDung, trong hàm: ThemO
//
// 29. Biến XanhRe được dùng ở 4 tệp:
//    - Module_GiaoDien_1_2_HeThong_DangKyTaiKhoan, trong hàm: Dung
//    - Module_GiaoDien_1_3_HeThong_QuenMatKhau, trong hàm: Dung
//    - Module_GiaoDien_6_13_CaiDat_PhienBanVaLienHe, trong hàm: OnPaint
//    - Module_QuyetDinhThiDua, trong hàm: GanCombo, OnPaint
// HẾT TÓM TẮT MODULE Module_GiaoDienXanhLa
using System.ComponentModel;
using System.Drawing.Drawing2D;
using Krypton.Toolkit;
using Color = System.Drawing.Color;
using Font = System.Drawing.Font;
namespace PhanMemThiDua2026
{
    // =====================================================================================
    //  MẪU GIAO DIỆN "KIỂU TRANG WEB" TÔNG XANH LÁ — phần dùng chung, CHỈ TRÌNH BÀY
    //  Dùng cho: Form6_13_CaiDat_PhienBanVaLienHe (thông tin, chữ ký số), Form6_14_CaiDat_GoCaiDat (gỡ cài đặt), Form1_2_HeThong_DangKyTaiKhoan (tạo tài khoản), hộp "Phiên bản".
    //  Gồm: dải đầu trang (DauTrang + bảng màu trong Module_GiaoDienCapKhoa.cs), thẻ trắng bo góc TheXanh,
    //  khung tự xếp KhungXanh và kiểu cho ô nhập / nhãn / nút Krypton của Designer.
    //  Kích thước tính theo 96 DPI rồi nhân DeviceDpi (không dùng TableLayoutPanel để tránh lề ô Krypton bị nhân lặp).
    // =====================================================================================
    internal static class Module_GiaoDienXanhLa
    {
        public static readonly Color Nen = Color.FromArgb(241, 248, 243);
        public static readonly Color Vien = Color.FromArgb(205, 226, 212);
        public static readonly Color XanhRe = Color.FromArgb(220, 252, 231);
        public static readonly Font FontTieuDeThe = new(Module_HeThong.TenFontHeThongDam, 10.5F);
        public static readonly Font FontNhan = new(Module_HeThong.TenFontHeThong, 8.75F);
        public static readonly Font FontO = new(Module_HeThong.TenFontHeThong, 10F);
        public static readonly Font FontNut = new(Module_HeThong.TenFontHeThongDam, 10F);

        public const int CaoDauTrang = 84;

        public static int Px(Control c, float giaTri) => (int)Math.Round(giaTri * c.DeviceDpi / 96f);

        public static T? Tim<T>(Control goc, string ten) where T : Control
            => goc.Controls.Find(ten, true).OfType<T>().FirstOrDefault();

        public static DauTrang TaoDauTrang(Form? f, string tieuDe, string dongPhu)
        {
            using var bieuTuongExe = Module_GiaoDienCapKhoa.BieuTuongExe(128);
            // Không đọc được biểu tượng exe thì dùng biểu tượng cửa sổ
            return new DauTrang(tieuDe, dongPhu, bieuTuongExe ?? f?.Icon);
        }

        /// <summary>Đưa control của Designer sang khung mới; sự kiện và tham chiếu trong code của form giữ nguyên.</summary>
        public static void Chuyen(Control dich, Control c)
        {
            c.Parent?.Controls.Remove(c);
            c.Dock = DockStyle.None;
            c.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            c.Margin = new Padding(0);
            dich.Controls.Add(c);
        }

        public static void KieuNhan(Label nhan)
        {
            nhan.Text = nhan.Text.Trim().TrimEnd(':');
            nhan.AutoSize = false;
            nhan.Font = FontNhan;
            nhan.ForeColor = Module_GiaoDienCapKhoa.ChuPhu;
            nhan.BackColor = Color.White;
            nhan.TextAlign = ContentAlignment.BottomLeft;
        }

        public static void KieuONhap(KryptonTextBox o, bool chiDoc = false, bool nhieuDong = false)
        {
            o.ReadOnly = chiDoc;
            o.Multiline = nhieuDong;
            o.StateCommon.Back.Color1 = Color.White;
            o.StateCommon.Border.DrawBorders = PaletteDrawBorders.All;
            o.StateCommon.Border.Rounding = 10F;
            o.StateCommon.Border.Width = 1;
            o.StateCommon.Border.Color1 = Vien;
            o.StateCommon.Border.Color2 = Vien;
            o.StateCommon.Content.Color1 = Module_GiaoDienCapKhoa.Chu;
            o.StateCommon.Content.Font = FontO;
            o.StateCommon.Content.Padding = new Padding(6, 3, 6, 3);
        }

        /// <summary>Ô nhập được chọn thì viền xanh (giữ 1 px: viền dày hơn làm ô cao hơn khung, bị cắt cạnh dưới).</summary>
        public static void VienKhiChon(KryptonTextBox o)
        {
            o.Enter += (_, _) => DatMauVien(o, Module_GiaoDienCapKhoa.Xanh);
            o.Leave += (_, _) => DatMauVien(o, Vien);

            static void DatMauVien(KryptonTextBox o, Color mau)
            {
                o.StateCommon.Border.Color1 = o.StateCommon.Border.Color2 = mau;
                o.Invalidate(true);
            }
        }

        public static void KieuNutChinh(KryptonButton b) => KieuNut(b, Module_GiaoDienCapKhoa.Xanh,
            Module_GiaoDienCapKhoa.XanhDam, Module_GiaoDienCapKhoa.XanhSam, Module_GiaoDienCapKhoa.Xanh, Color.White);

        public static void KieuNutPhu(KryptonButton b) => KieuNut(b, Color.White, XanhRe,
            Color.FromArgb(187, 247, 208), Module_GiaoDienCapKhoa.Xanh, Module_GiaoDienCapKhoa.XanhDam);

        /// <summary>Nút cho thao tác không hoàn tác được (gỡ cài đặt): giữ màu đỏ.</summary>
        public static void KieuNutNguyHiem(KryptonButton b) => KieuNut(b, Color.FromArgb(220, 38, 38),
            Color.FromArgb(185, 28, 28), Color.FromArgb(153, 27, 27), Color.FromArgb(220, 38, 38), Color.White);

        private static void KieuNut(KryptonButton b, Color nen, Color re, Color nhan, Color vien, Color chu)
        {
            b.StateCommon.Back.ColorStyle = PaletteColorStyle.Solid;
            b.StateCommon.Border.DrawBorders = PaletteDrawBorders.All;
            b.StateCommon.Border.Rounding = 10F;
            b.StateCommon.Border.Width = 1;
            b.StateCommon.Content.ShortText.Font = FontNut;
            b.StateCommon.Back.Color1 = b.StateCommon.Back.Color2 = nen;
            b.StateCommon.Border.Color1 = b.StateCommon.Border.Color2 = vien;
            b.StateCommon.Content.ShortText.Color1 = b.StateCommon.Content.ShortText.Color2 = chu;
            Dat(b.StateNormal, nen, vien, chu);
            Dat(b.StateTracking, re, vien, chu);
            Dat(b.StatePressed, nhan, vien, chu);
            foreach (var ghiDe in new[] { b.OverrideFocus, b.OverrideDefault })
            {
                ghiDe.Back.ColorStyle = PaletteColorStyle.Solid;
                ghiDe.Back.Color1 = ghiDe.Back.Color2 = nen;
                ghiDe.Border.Color1 = ghiDe.Border.Color2 = vien;
                ghiDe.Content.ShortText.Color1 = ghiDe.Content.ShortText.Color2 = chu;
                ghiDe.Content.ShortText.Font = FontNut;
            }
            b.Cursor = Cursors.Hand;

            static void Dat(PaletteTriple trangThai, Color nen, Color vien, Color chu)
            {
                trangThai.Back.Color1 = trangThai.Back.Color2 = nen;
                trangThai.Border.Color1 = trangThai.Border.Color2 = vien;
                trangThai.Content.ShortText.Color1 = trangThai.Content.ShortText.Color2 = chu;
            }
        }
    }

    /// <summary>Nền trang phủ kín form; vị trí các khối do hàm xếp được truyền vào quyết định.</summary>
    [DesignerCategory("Code")]
    internal sealed class KhungXanh : Panel
    {
        private readonly Action<KhungXanh> _xep;

        public KhungXanh(Action<KhungXanh> xep)
        {
            _xep = xep;
            Dock = DockStyle.Fill;
            BackColor = Module_GiaoDienXanhLa.Nen;
            DoubleBuffered = true;
        }

        protected override void OnLayout(LayoutEventArgs e)
        {
            base.OnLayout(e);
            if (Width > 0 && Height > 0) _xep(this);
        }
    }

    /// <summary>Thẻ trắng bo góc: tiêu đề, các ô "nhãn trên - ô dưới" xếp 1 hoặc 2 cột và control đặt tự do.</summary>
    [DesignerCategory("Code")]
    internal sealed class TheXanh : Panel
    {
        public const int CaoTieuDe = 38, CaoHang = 52, ThemHangCao = 30, LeDuoi = 10, LeNgang = 18;

        private readonly string _tieuDe;
        private readonly List<(Control Nhan, Control ONhap, int Hang, int Cot, bool CaHang, bool Cao, Control? NutPhu)> _cacO = new();
        private readonly List<(Control Control, Func<TheXanh, Rectangle> Vung)> _tuDo = new();

        /// <summary>Khoảng cách thêm giữa hai hàng ô (96 DPI); 0 = xếp sát như mẫu chung.</summary>
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Visible)]
        public int GianHang { get; init; }

        public TheXanh(string tieuDe)
        {
            _tieuDe = tieuDe;
            BackColor = Color.White;
            DoubleBuffered = true;
            ResizeRedraw = true;
        }

        /// <summary>Chiều cao thẻ ở 96 DPI tính theo các ô (ô cao luôn nằm ở hàng cuối).</summary>
        public int CaoChuan => CaoTieuDe + LeDuoi
                               + (_cacO.Count == 0 ? 0 : (_cacO.Max(o => o.Hang) + 1) * (CaoHang + GianHang) - GianHang)
                               + (_cacO.Any(o => o.Cao) ? ThemHangCao : 0);

        public void Them(Control nhan, Control oNhap, int hang, int cot = 0, bool caHang = false, bool cao = false,
            Control? nutPhu = null)
        {
            _cacO.Add((nhan, oNhap, hang, cot, caHang, cao, nutPhu));
            Module_GiaoDienXanhLa.Chuyen(this, nhan);
            Module_GiaoDienXanhLa.Chuyen(this, oNhap);
            oNhap.TabIndex = Controls.Count;
            if (nutPhu == null) return;
            Controls.Add(nutPhu);
            nutPhu.TabIndex = Controls.Count;
        }

        /// <param name="vung">Trả về vị trí tính bằng điểm ảnh thật của màn hình.</param>
        public void ThemTuDo(Control c, Func<TheXanh, Rectangle> vung)
        {
            _tuDo.Add((c, vung));
            Module_GiaoDienXanhLa.Chuyen(this, c);
            c.TabIndex = Controls.Count;
        }

        public int Px(float giaTri) => Module_GiaoDienXanhLa.Px(this, giaTri);

        protected override void OnLayout(LayoutEventArgs e)
        {
            base.OnLayout(e);
            int le = Px(LeNgang), khe = Px(16);
            int rongCot = (Width - 2 * le - khe) / 2;
            foreach (var (nhan, oNhap, hang, cot, caHang, cao, nutPhu) in _cacO)
            {
                int x = le + cot * (rongCot + khe);
                int y = Px(CaoTieuDe + hang * (CaoHang + GianHang));
                int rong = caHang ? Width - 2 * le : rongCot;
                nhan.SetBounds(x, y, rong, Px(18));
                int rongNut = nutPhu == null ? 0 : Px(42);
                int caoO = cao ? Px(28 + ThemHangCao) : oNhap.Height;
                oNhap.SetBounds(x, y + Px(20), rong - rongNut, caoO);
                nutPhu?.SetBounds(x + rong - Px(36), y + Px(20), Px(36), oNhap.Height);
            }
            foreach (var (c, vung) in _tuDo) c.Bounds = vung(this);
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(Parent?.BackColor ?? Module_GiaoDienXanhLa.Nen);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var duong = Module_GiaoDienCapKhoa.BoGoc(new RectangleF(0.5f, 0.5f, Width - 2, Height - 2), Px(14)))
            using (var but = new Pen(Module_GiaoDienXanhLa.Vien))
            {
                g.FillPath(Brushes.White, duong);
                g.DrawPath(but, duong);
            }
            TextRenderer.DrawText(g, _tieuDe, Module_GiaoDienXanhLa.FontTieuDeThe, new Point(Px(15), Px(11)),
                Module_GiaoDienCapKhoa.XanhDam, TextFormatFlags.NoPrefix);
        }
    }
}
