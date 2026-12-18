// TÓM TẮT MODULE Module_GiaoDien_1_6_HeThong_TrangChu (tự sinh bằng công cụ quét Roslyn E:\25. TomTatModule, không sửa tay, chạy lại công cụ để cập nhật)
// Khai báo: Module_GiaoDien_1_6_HeThong_TrangChu (static class), TheBoGocF4 (class), ThanhTabDonGianF4 (class), VeHinhF4 (static class), OComboWebF4 (class), PopupDanhSachF4 (class), Module_ChamKetNoi (static class), Module_BieuDoTronTrangChu (static class), Module_Welcome (static class)
// Được dùng ở 37 tệp: 9 form, 28 module.
//    Các form gọi: Form1_1_HeThong_DangNhap, Form1_6_HeThong_TrangChu, Form2_2_PhanLoai_DanhSach, Form2_11_PhanLoai_TraCuuThiDuaGanDay,
//       Form3_2_ThiDua_CaNhan, Form4_4_KhenThuong_CaNhanNamCu, Form4_6_KhenThuong_ChiTiet, Form5_2_BaNhat_QuanLy, Form5_3_BaNhat_SoVang
//    Các module gọi: Module_BoCucThichUng, Module_GiaoDien_1_8_HeThong_TaiKhoanDaDangKy, Module_GiaoDien_1_9_HeThong_NhatKy,
//       Module_GiaoDien_2_2_PhanLoai_DanhSach, Module_GiaoDien_2_3_PhanLoai_NhapCBCS, Module_GiaoDien_2_11_PhanLoai_TraCuuThiDuaGanDay,
//       Module_GiaoDien_3_2_ThiDua_CaNhan, Module_GiaoDien_3_3_ThiDua_TapThe, Module_GiaoDien_3_4_ThiDua_CaNhanNamCu,
//       Module_GiaoDien_3_8_ThiDua_KetQuaTuan, Module_GiaoDien_3_9_ThiDua_TinhPhanLoaiThang, Module_GiaoDien_4_2_KhenThuong_CaNhan,
//       Module_GiaoDien_4_3_KhenThuong_TapThe, Module_GiaoDien_4_5_KhenThuong_TapTheNamCu, Module_GiaoDien_5_2_3_BaNhat_QuanLyVaSoVang,
//       Module_GiaoDien_6_1_CaiDat_TrangChinh, Module_GiaoDien_6_2_CaiDat_DanhSachDonVi, Module_GiaoDien_6_3_CaiDat_DonViTrucThuoc,
//       Module_GiaoDien_6_5_CaiDat_ChiHuyKyDuyet, Module_GiaoDien_6_6_CaiDat_TinhThanhPho, Module_GiaoDien_6_7_CaiDat_LichXet,
//       Module_GiaoDien_6_8_CaiDat_TyLeQuyDinhE29, Module_GiaoDien_6_9_CaiDat_TyLeBanChiHuy, Module_GiaoDien_6_10_CaiDat_TyLeBaNhat,
//       Module_GiaoDien_6_11_CaiDat_TyLeXetThiDuaNam, Module_GiaoDien_7_3_CongCu_ChuyenGiaoDuLieu, Module_GiaoDienChung, Module_NapKetQuaTuDonVi
//    (Module dùng rộng: mỗi mục dưới đây chỉ ghi tên tệp gọi; tìm hàm gọi cụ thể bằng Find All References / Shift+F12.)
// 1. Hàm ApDung được gọi ở 1 tệp: Form1_6_HeThong_TrangChu
// 2. Hàm HienNutXuatPhieu được gọi ở 1 tệp: Form1_6_HeThong_TrangChu
// 3. Hàm Module_BieuDoTronTrangChu.CapNhatBieuDoTrangChuAsync được gọi ở 2 tệp: Form2_2_PhanLoai_DanhSach, Module_NapKetQuaTuDonVi
// 4. Lớp Module_GiaoDien_1_6_HeThong_TrangChu được dùng ở 1 tệp: Form1_1_HeThong_DangNhap
// 5. Hàm Module_Welcome.ShowWelcomeIfNeeded được gọi ở 1 tệp: Form1_6_HeThong_TrangChu
// 6. Lớp OComboWebF4 được dùng ở 1 tệp: Form5_2_BaNhat_QuanLy
// 7. Hàm OComboWebF4.Gan được gọi ở 14 tệp: Module_GiaoDien_1_9_HeThong_NhatKy, Module_GiaoDien_2_2_PhanLoai_DanhSach,
//       Module_GiaoDien_2_3_PhanLoai_NhapCBCS, Module_GiaoDien_2_11_PhanLoai_TraCuuThiDuaGanDay, Module_GiaoDien_3_2_ThiDua_CaNhan,
//       Module_GiaoDien_3_3_ThiDua_TapThe, Module_GiaoDien_3_4_ThiDua_CaNhanNamCu, Module_GiaoDien_3_9_ThiDua_TinhPhanLoaiThang,
//       Module_GiaoDien_4_2_KhenThuong_CaNhan, Module_GiaoDien_4_3_KhenThuong_TapThe, Module_GiaoDien_4_5_KhenThuong_TapTheNamCu,
//       Module_GiaoDien_5_2_3_BaNhat_QuanLyVaSoVang, Module_GiaoDien_6_7_CaiDat_LichXet, Module_GiaoDien_7_3_CongCu_ChuyenGiaoDuLieu
// 8. Hàm OComboWebF4.MoDanhSachCua được gọi ở 1 tệp: Form1_6_HeThong_TrangChu
// 9. Hàm OComboWebF4.NapKhiCanDung được gọi ở 2 tệp: Form1_6_HeThong_TrangChu, Form5_3_BaNhat_SoVang
// 10. Lớp TheBoGocF4 được dùng ở 26 tệp: Form2_11_PhanLoai_TraCuuThiDuaGanDay, Form3_2_ThiDua_CaNhan, Form4_4_KhenThuong_CaNhanNamCu,
//       Form4_6_KhenThuong_ChiTiet, Module_BoCucThichUng, Module_GiaoDien_1_8_HeThong_TaiKhoanDaDangKy, Module_GiaoDien_1_9_HeThong_NhatKy,
//       Module_GiaoDien_3_2_ThiDua_CaNhan, Module_GiaoDien_3_3_ThiDua_TapThe, Module_GiaoDien_3_4_ThiDua_CaNhanNamCu,
//       Module_GiaoDien_3_8_ThiDua_KetQuaTuan, Module_GiaoDien_3_9_ThiDua_TinhPhanLoaiThang, Module_GiaoDien_4_2_KhenThuong_CaNhan,
//       Module_GiaoDien_4_3_KhenThuong_TapThe, Module_GiaoDien_4_5_KhenThuong_TapTheNamCu, Module_GiaoDien_5_2_3_BaNhat_QuanLyVaSoVang,
//       Module_GiaoDien_6_2_CaiDat_DanhSachDonVi, Module_GiaoDien_6_3_CaiDat_DonViTrucThuoc, Module_GiaoDien_6_5_CaiDat_ChiHuyKyDuyet,
//       Module_GiaoDien_6_6_CaiDat_TinhThanhPho, Module_GiaoDien_6_7_CaiDat_LichXet, Module_GiaoDien_6_8_CaiDat_TyLeQuyDinhE29,
//       Module_GiaoDien_6_9_CaiDat_TyLeBanChiHuy, Module_GiaoDien_6_10_CaiDat_TyLeBaNhat, Module_GiaoDien_6_11_CaiDat_TyLeXetThiDuaNam,
//       Module_GiaoDienChung
// 11. Thuộc tính TheBoGocF4.DemKhung được dùng ở 18 tệp: Form2_11_PhanLoai_TraCuuThiDuaGanDay, Form4_6_KhenThuong_ChiTiet,
//       Module_GiaoDien_1_8_HeThong_TaiKhoanDaDangKy, Module_GiaoDien_1_9_HeThong_NhatKy, Module_GiaoDien_3_2_ThiDua_CaNhan,
//       Module_GiaoDien_3_3_ThiDua_TapThe, Module_GiaoDien_3_4_ThiDua_CaNhanNamCu, Module_GiaoDien_3_8_ThiDua_KetQuaTuan,
//       Module_GiaoDien_3_9_ThiDua_TinhPhanLoaiThang, Module_GiaoDien_4_2_KhenThuong_CaNhan, Module_GiaoDien_4_3_KhenThuong_TapThe,
//       Module_GiaoDien_4_5_KhenThuong_TapTheNamCu, Module_GiaoDien_5_2_3_BaNhat_QuanLyVaSoVang, Module_GiaoDien_6_2_CaiDat_DanhSachDonVi,
//       Module_GiaoDien_6_3_CaiDat_DonViTrucThuoc, Module_GiaoDien_6_5_CaiDat_ChiHuyKyDuyet, Module_GiaoDien_6_6_CaiDat_TinhThanhPho,
//       Module_GiaoDien_6_7_CaiDat_LichXet
// 12. Thuộc tính TheBoGocF4.KhungTheoLuoi được dùng ở 2 tệp: Form4_6_KhenThuong_ChiTiet, Module_GiaoDien_1_9_HeThong_NhatKy
// 13. Thuộc tính TheBoGocF4.LuoiBang được dùng ở 19 tệp: Form2_11_PhanLoai_TraCuuThiDuaGanDay, Form4_4_KhenThuong_CaNhanNamCu,
//       Form4_6_KhenThuong_ChiTiet, Module_GiaoDien_1_8_HeThong_TaiKhoanDaDangKy, Module_GiaoDien_1_9_HeThong_NhatKy,
//       Module_GiaoDien_3_2_ThiDua_CaNhan, Module_GiaoDien_3_3_ThiDua_TapThe, Module_GiaoDien_3_4_ThiDua_CaNhanNamCu,
//       Module_GiaoDien_3_8_ThiDua_KetQuaTuan, Module_GiaoDien_3_9_ThiDua_TinhPhanLoaiThang, Module_GiaoDien_4_2_KhenThuong_CaNhan,
//       Module_GiaoDien_4_3_KhenThuong_TapThe, Module_GiaoDien_4_5_KhenThuong_TapTheNamCu, Module_GiaoDien_5_2_3_BaNhat_QuanLyVaSoVang,
//       Module_GiaoDien_6_2_CaiDat_DanhSachDonVi, Module_GiaoDien_6_3_CaiDat_DonViTrucThuoc, Module_GiaoDien_6_5_CaiDat_ChiHuyKyDuyet,
//       Module_GiaoDien_6_6_CaiDat_TinhThanhPho, Module_GiaoDien_6_7_CaiDat_LichXet
// 14. Thuộc tính TheBoGocF4.TieuDe được dùng ở 25 tệp: Form2_11_PhanLoai_TraCuuThiDuaGanDay, Form3_2_ThiDua_CaNhan, Form4_4_KhenThuong_CaNhanNamCu,
//       Form4_6_KhenThuong_ChiTiet, Module_GiaoDien_1_8_HeThong_TaiKhoanDaDangKy, Module_GiaoDien_1_9_HeThong_NhatKy,
//       Module_GiaoDien_3_2_ThiDua_CaNhan, Module_GiaoDien_3_3_ThiDua_TapThe, Module_GiaoDien_3_4_ThiDua_CaNhanNamCu,
//       Module_GiaoDien_3_8_ThiDua_KetQuaTuan, Module_GiaoDien_3_9_ThiDua_TinhPhanLoaiThang, Module_GiaoDien_4_2_KhenThuong_CaNhan,
//       Module_GiaoDien_4_3_KhenThuong_TapThe, Module_GiaoDien_4_5_KhenThuong_TapTheNamCu, Module_GiaoDien_5_2_3_BaNhat_QuanLyVaSoVang,
//       Module_GiaoDien_6_2_CaiDat_DanhSachDonVi, Module_GiaoDien_6_3_CaiDat_DonViTrucThuoc, Module_GiaoDien_6_5_CaiDat_ChiHuyKyDuyet,
//       Module_GiaoDien_6_6_CaiDat_TinhThanhPho, Module_GiaoDien_6_7_CaiDat_LichXet, Module_GiaoDien_6_8_CaiDat_TyLeQuyDinhE29,
//       Module_GiaoDien_6_9_CaiDat_TyLeBanChiHuy, Module_GiaoDien_6_10_CaiDat_TyLeBaNhat, Module_GiaoDien_6_11_CaiDat_TyLeXetThiDuaNam,
//       Module_GiaoDienChung
// 15. Hàm VeHinhF4.BoGoc được gọi ở 1 tệp: Module_GiaoDien_6_1_CaiDat_TrangChinh
// HẾT TÓM TẮT MODULE Module_GiaoDien_1_6_HeThong_TrangChu
// Tệp gộp (2026-11-30) từ 3 module: Module_GiaoDien_1_6_HeThong_TrangChu, Module_ChamKetNoi, Module_BieuDoTronTrangChu. Mỗi phần sau phần đầu bắt đầu bằng dòng "═══ Phần gộp từ ...".
using System.Drawing.Drawing2D;
using Color = System.Drawing.Color;
using Font = System.Drawing.Font;
using System.Drawing.Imaging;
using System.Runtime.CompilerServices;
using static PhanMemThiDua2026.Module_GiaoDienChung;
using static PhanMemThiDua2026.Module_HinhVe;
using Microsoft.Data.Sqlite;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
namespace PhanMemThiDua2026
{
    // =====================================================================================
    //  GIAO DIỆN "KIỂU TRANG WEB" CHO Form1_6_HeThong_TrangChu (Trang chủ) — CHỈ TRÌNH BÀY, KHÔNG CÓ LOGIC NGHIỆP VỤ
    //  - Lớp static độc lập (không phải form) => không tạo .resx, KHÔNG cần sửa .csproj.
    //  - Chỉ cần 1 dòng trong constructor Form1_6_HeThong_TrangChu, ngay SAU InitializeComponent():
    //        Module_GiaoDien_1_6_HeThong_TrangChu.ApDung(this);
    //  - Tìm control theo Name (không phụ thuộc private) => không đổi tên/kiểu/sự kiện của bất kỳ control nào.
    //  - Những thứ code gốc tự điều khiển lúc chạy được GIỮ NGUYÊN: màu chữ nhãn phần trăm / ô "Mở file" /
    //    đường dẫn lưu, cỡ chữ label11, màu header 2 bảng (tím), màu nút xuất khi hết dữ liệu...
    //  - Kích thước theo đơn vị thiết kế (WinForms tự scale theo font/DPI).
    //
    //  BẢN NÀY SỬA 2 CHỖ:
    //  1) 2 bảng dữ liệu: KHÔNG còn cắt góc bảng bằng Region (nguyên nhân làm góc bảng bị "mất", răng cưa, lẹm vào ô).
    //     Thay bằng 1 KHUNG BO TRÒN liền mạch vẽ ở thẻ cha; bảng nằm gọn bên trong khung, dải tiêu đề tô cùng màu
    //     với tiêu đề bảng (đọc trực tiếp từ ColumnHeadersDefaultCellStyle nên luôn khớp với màu code gốc đặt).
    //     Tiêu đề bảng ép nền PHẲNG + viền cùng màu nền (Krypton mặc định vẽ chuyển sắc + viền hở ở ô góc) và ô góc ghi "STT".
    //  2) Tab "Thông tin nhanh" / "Biểu đồ minh họa": bỏ kiểu tự vẽ viên thuốc; dùng thanh tab phẳng đơn giản
    //     (chữ + gạch chân xanh ở tab đang chọn). TabControl/TabPage gốc vẫn còn, chỉ ẩn phần tiêu đề tab gốc.
    //  3) Hàng "Chọn loại xuất": combo ngắn lại; hàng nút Xuất phiếu / Xuất trình họp / Xuất tất cả / Xuất tệp (*.pdf) rộng đều nhau.
    //  5) Mọi ComboBox bo tròn góc (OComboWebF4 + PopupDanhSachF4: ô chọn + danh sách sổ xuống vẽ tay bo tròn, ComboBox gốc giữ nguyên logic).
    //  4) Mọi nút dùng theme tím nhạt (nền #EDE9FE, viền #C4B5FD, chữ #6D28D9); nút chính đậm hơn một nấc. Sửa lỗi nút "Lưu thông tin"
    //     sau khi lưu bị chữ trắng trên nền trắng (do trạng thái focus của Krypton dùng nền theme nhưng chữ của nút).
    // =====================================================================================
    internal static class Module_GiaoDien_1_6_HeThong_TrangChu
    {
        private static readonly Color MauNen = Color.FromArgb(244, 246, 250);
        private static readonly Color MauChuNhan = Color.FromArgb(71, 85, 105);
        private static readonly Font FontNhan = new Font(Module_HeThong.TenFontHeThong, 9F, FontStyle.Regular, GraphicsUnit.Point);
        private static readonly Font FontKyHieu = new Font(Module_HeThong.TenFontHeThongDam, 10F, FontStyle.Regular, GraphicsUnit.Point);
        private static readonly Font FontNut = new Font(Module_HeThong.TenFontHeThongDam, 9F, FontStyle.Regular, GraphicsUnit.Point);
        private static readonly Font FontNutLon = new Font(Module_HeThong.TenFontHeThongDam, 10F, FontStyle.Regular, GraphicsUnit.Point);
        private static readonly Font FontDanhSach = new Font(Module_HeThong.TenFontHeThong, 10F, FontStyle.Regular, GraphicsUnit.Point);
        // Khoảng đệm giữa khung bo tròn và bảng (px thiết kế): đủ để 4 góc vuông của bảng nằm lọt trong cung bo bán kính 10
        private const int DemKhungBang = 5;
        // Màu tiêu đề bảng (trùng màu code gốc đặt: nền tím nhạt, chữ tím đậm) — dùng để ép Krypton vẽ tiêu đề PHẲNG, không chuyển sắc
        private static readonly Color MauTieuDeBang = Color.FromArgb(238, 232, 255);
        private static readonly Color MauChuTieuDeBang = Color.FromArgb(75, 20, 130);
        // Bộ màu nút theo theme tím nhạt (lấy đúng màu ảnh mẫu): (Nền, Hover, Nhấn, Viền, Chữ)
        //   NutTim    : nền #EDE9FE, viền #C4B5FD, chữ #6D28D9  (nút thường)
        //   NutTimDam : đậm hơn một nấc cùng tông (nút chính: Lưu thông tin, Xuất tệp, Xuất tất cả) — chữ luôn tối trên nền sáng
        private static readonly (Color Nen, Color Hover, Color Down, Color Vien, Color Chu) NutTim =
            (Color.FromArgb(237, 233, 254), Color.FromArgb(221, 214, 254), Color.FromArgb(196, 181, 253), Color.FromArgb(196, 181, 253), Color.FromArgb(109, 40, 217));
        private static readonly (Color Nen, Color Hover, Color Down, Color Vien, Color Chu) NutTimDam =
            (Color.FromArgb(221, 214, 254), Color.FromArgb(196, 181, 253), Color.FromArgb(167, 139, 250), Color.FromArgb(167, 139, 250), Color.FromArgb(91, 33, 182));
        public static void ApDung(Form f)
        {
            f.SuspendLayout();
            try
            {
                f.BackColor = MauNen;
                DinhBoCuc(f);
                BocCacThe(f);
                DinhKhoiKhaiBao(f);
                DinhKhoiLenh(f);
                BoTronCacCombo(f);
                DinhLuoi(f);
                TuCanHaiBang(f);
                DinhTabVaDanhSach(f);
                DinhThanhTrangThai(f);
            }
            finally
            {
                f.ResumeLayout(true);
            }
            // Mọi kích thước phụ thuộc màn hình (cỡ cửa sổ + tỷ lệ 100/125/150%) canh ở CanBoCuc
            Module_BoCucThichUng.CuonKhiQuaNho(f, RongToiThieu, CaoToiThieu);
            Module_BoCucThichUng.CanLaiKhiDoiCo(f, () => CanBoCuc(f));
            RongDeNghiTheoDiaDiem(f);
        }
        /// <summary>
        /// Ô "Đề nghị" (hàng 2) rộng bằng ô địa điểm (hàng 1, cùng mép trái) thay vì giãn hết hàng; nhãn Loại 1/2/3 đứng ngay sau,
        /// cột cuối nhận phần thừa. Bám theo mỗi lần ô địa điểm đổi cỡ (cửa sổ, tỷ lệ màn hình); không hẹp hơn chữ dài nhất trong danh sách.
        /// </summary>
        private static void RongDeNghiTheoDiaDiem(Form f)
        {
            var t16 = Tim<TableLayoutPanel>(f, "tableLayoutPanel16");
            var diaDiem = Tim<ComboBox>(f, "comboBox_DiaDiem");
            var deNghi = Tim<ComboBox>(f, "com_DeNghi");
            if (t16 == null || diaDiem == null || deNghi == null || t16.ColumnStyles.Count < 5 || t16.GetColumn(deNghi) != 1) return;
            t16.ColumnStyles[4] = new ColumnStyle(SizeType.Percent, 100F);
            void Can()
            {
                if (t16.IsDisposed || diaDiem.IsDisposed || deNghi.IsDisposed || diaDiem.Width <= 0) return;
                int chuDaiNhat = 0;
                foreach (var muc in deNghi.Items)
                    chuDaiNhat = Math.Max(chuDaiNhat, TextRenderer.MeasureText(muc?.ToString() ?? "", deNghi.Font).Width);
                int toiThieu = chuDaiNhat + (int)Math.Round(34 * Module_BoCucThichUng.HeSo(f));   // chữ + mũi tên + lề trong
                DatCotRong(t16, 1, Math.Max(diaDiem.Width, toiThieu) + deNghi.Margin.Horizontal);
            }
            diaDiem.SizeChanged += (_, _) => Can();
            Can();
        }
        // =====================================================================================
        //  BỐ CỤC THÍCH ỨNG (px thiết kế 96 DPI, nhân DPI thật của form)
        //    Trang "hẹp"  (< 1200): bớt khe, cột nhãn vừa đúng chữ, ẩn chữ "Ngày", chữ nút nhỏ hơn một chút,
        //                           nút không đủ chỗ cho cả chữ + biểu tượng thì cất BIỂU TƯỢNG (luôn giữ đủ chữ).
        //    Trang "thấp" (< 640) : hạ chiều cao hàng khai báo, tiêu đề thẻ, tiêu đề bảng để bảng còn chỗ hiện dòng.
        //    Nhỏ hơn cỡ tối thiểu: hiện thanh cuộn.
        // =====================================================================================
        private const int RongToiThieu = 880, CaoToiThieu = 580;
        private static readonly Font FontNutNho = new Font(Module_HeThong.TenFontHeThongDam, 8.25F, FontStyle.Regular, GraphicsUnit.Point);
        private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Krypton.Toolkit.KryptonButton, Image> _anhDangAn = new();
        private static bool LaTrangThap(Form f) => f.ClientSize.Height / Module_BoCucThichUng.HeSo(f) < 640;
        private static bool LaRatHep(Form f) => f.ClientSize.Width / Module_BoCucThichUng.HeSo(f) < 960;   // vd 1366x768 ở 125%
        // =====================================================================================
        //  2 BẢNG TRANG CHỦ: tiêu đề cột gọn + chia chiều cao theo số dòng thật
        //    Bảng 2 (ít dòng) cao vừa đủ, phần còn lại dành cho Bảng 1. Cả 2 cùng nhiều dòng thì Bảng 2 tối đa một nửa.
        //    Bảng 1 phải cuộn thì cao đúng số dòng nguyên (không có dòng bị cắt chân chữ), phần lẻ trả cho Bảng 2.
        // =====================================================================================
        /// <summary>Chiều cao hàng tiêu đề cột (px thật): thấp khi mọi tên cột nằm trên 1 dòng, có cột phải xuống dòng thì vừa 2 dòng.</summary>
        private static int CaoTieuDeBang(DataGridView d)
        {
            var font = d.ColumnHeadersDefaultCellStyle.Font ?? d.Font;
            int le = Module_BoCucThichUng.Px(d, 8);
            var vo = new Size(int.MaxValue, int.MaxValue);
            bool haiDong = d.Columns.Cast<DataGridViewColumn>().Any(c => c.Visible &&
                TextRenderer.MeasureText(c.HeaderText, font, vo, TextFormatFlags.NoPadding | TextFormatFlags.SingleLine).Width > c.Width - le);
            int dong = TextRenderer.MeasureText("Ấg", font).Height;
            return haiDong ? Math.Max(Module_BoCucThichUng.Px(d, 36), 2 * dong)
                           : Math.Max(Module_BoCucThichUng.Px(d, 28), dong + Module_BoCucThichUng.Px(d, 4));
        }
        private static bool CanDoiTieuDe(DataGridView d) =>
            d.Columns.Count > 0 && d.ColumnHeadersHeightSizeMode != DataGridViewColumnHeadersHeightSizeMode.AutoSize
            && d.ColumnHeadersHeight != CaoTieuDeBang(d);
        private static void CanHaiBang(Form f)
        {
            if (Tim<SplitContainer>(f, "splitContainer2") is not { } sc
                || Tim<DataGridView>(f, "kryptonDataGridView1") is not { Parent: TheBoGocF4 the1 } b1
                || Tim<DataGridView>(f, "kryptonDataGridView2") is not { Parent: TheBoGocF4 the2 } b2) return;
            foreach (var d in new[] { b1, b2 })
                if (CanDoiTieuDe(d)) d.ColumnHeadersHeight = CaoTieuDeBang(d);
            // Phần cố định của 1 thẻ: tiêu đề thẻ + lề + tiêu đề cột + thanh cuộn ngang (nếu có) + 1px dư
            int Khung(TheBoGocF4 the, DataGridView d) => the.Padding.Vertical + d.ColumnHeadersHeight + 1
                + d.Controls.OfType<HScrollBar>().Where(s => s.Visible).Sum(s => s.Height);
            int CaoCacDong(DataGridView d) => d.Rows.Count > 0
                ? d.Rows.GetRowsHeight(DataGridViewElementStates.Visible)
                : 4 * d.RowTemplate.Height;   // chưa có dữ liệu: chừa chỗ 4 dòng
            int tong = sc.Height - sc.SplitterWidth;
            int khung1 = Khung(the1, b1), can1 = khung1 + CaoCacDong(b1);
            int can2 = Khung(the2, b2) + CaoCacDong(b2);
            int duoi = Math.Min(can2, Math.Max(tong - can1, tong / 2));
            if (can1 > tong - duoi && b1.Rows.Count > 0)
            {
                int dong = b1.Rows.GetRowsHeight(DataGridViewElementStates.Visible) / b1.Rows.Count;
                int soDong = dong > 0 ? (tong - duoi - khung1) / dong : 0;
                if (soDong >= 1) duoi = tong - (khung1 + soDong * dong);
            }
            int toiDa = tong - sc.Panel2MinSize;
            if (toiDa < sc.Panel1MinSize) return;
            int tren = Math.Clamp(tong - duoi, sc.Panel1MinSize, toiDa);
            if (sc.SplitterDistance != tren) sc.SplitterDistance = tren;
        }
        // Canh lại khi nạp dữ liệu / đổi cỡ. Đổi bề rộng cột chỉ canh khi số dòng tiêu đề đổi (không đè thanh chia người dùng tự kéo).
        private static void TuCanHaiBang(Form f)
        {
            if (Tim<SplitContainer>(f, "splitContainer2") is not { } sc) return;
            bool dangCho = false;
            void YeuCau()
            {
                if (dangCho || f.IsDisposed || !f.IsHandleCreated) return;
                dangCho = true;
                f.BeginInvoke(new Action(() =>
                {
                    dangCho = false;
                    if (!f.IsDisposed) CanHaiBang(f);
                }));
            }
            sc.SizeChanged += (_, _) => YeuCau();
            foreach (var ten in new[] { "kryptonDataGridView1", "kryptonDataGridView2" })
                if (Tim<DataGridView>(f, ten) is { } d)
                {
                    d.DataBindingComplete += (_, _) => YeuCau();
                    d.ColumnWidthChanged += (_, _) => { if (CanDoiTieuDe(d)) YeuCau(); };
                }
        }
        private static void CanBoCuc(Form f)
        {
            float k = Module_BoCucThichUng.HeSo(f);
            int P(float v) => (int)Math.Round(v * k);
            bool hep = f.ClientSize.Width / k < 1200, thap = LaTrangThap(f), ratHep = LaRatHep(f);
            Module_TamDungBoCuc.ChayKhongDanTrang(f, () =>
            {
                // ---- Khung ngoài ----
                var t1 = Tim<TableLayoutPanel>(f, "tableLayoutPanel1");
                if (t1 != null && t1.RowStyles.Count > 0)
                {
                    t1.Padding = hep ? new Padding(P(8), P(6), P(8), P(4)) : new Padding(P(12), P(10), P(12), P(8));
                    t1.RowStyles[0] = new RowStyle(SizeType.Absolute, P(thap ? 214 : 244));
                }
                foreach (var ten in new[] { "splitContainer1", "splitContainer2", "splitContainer3" })
                    if (Tim<SplitContainer>(f, ten) is { } sc) sc.SplitterWidth = P(hep || thap ? 8 : 10);
                if (Tim<SplitContainer>(f, "splitContainer1") is { } sc1m) sc1m.Margin = new Padding(0, P(thap ? 6 : 10), 0, 0);
                foreach (var the in TatCa<TheBoGocF4>(f))
                {
                    int g = P(the.DemKhung);
                    bool coBang = the.LuoiBang != null;   // thẻ chứa bảng: lề trên/dưới gọn hơn để bảng thêm chỗ
                    the.Padding = new Padding(P(12) + g, P(coBang ? 31 : thap ? 32 : 36) + g,
                                              P(12) + g, P(coBang ? 4 : thap ? 6 : 10) + g);
                }
                // ---- Thẻ 1: Khai báo ----
                if (Tim<TableLayoutPanel>(f, "tableLayoutPanel5") is { } t5 && t5.RowStyles.Count > 4)
                    t5.RowStyles[4] = new RowStyle(SizeType.Absolute, P(thap ? 36 : 44));
                if (Tim<Krypton.Toolkit.KryptonButton>(f, "kryptonButton_LuuThongTin") is { } luu)
                    luu.Size = new Size(P(170), P(thap ? 30 : 34));
                int cotNhan = 0;
                foreach (var ten in new[] { "label5", "label12", "label10", "label4" })
                    if (Tim<Label>(f, ten) is { } l) cotNhan = Math.Max(cotNhan, Module_BoCucThichUng.RongChuNhan(l));
                cotNhan += P(ratHep ? 2 : hep ? 6 : 24);
                foreach (var ten in new[] { "tableLayoutPanel15", "tableLayoutPanel16", "tableLayoutPanel9", "tableLayoutPanel3" })
                    DatCotRong(Tim<TableLayoutPanel>(f, ten), 0, cotNhan);
                // Hàng ngày/tháng/năm: 3 combo rộng CỐ ĐỊNH (luôn đọc được), ô địa điểm ăn phần còn lại
                var t15 = Tim<TableLayoutPanel>(f, "tableLayoutPanel15");
                if (t15 != null && t15.ColumnStyles.Count > 7)
                {
                    t15.ColumnStyles[1] = new ColumnStyle(SizeType.Percent, 100F);
                    DatCotRong(t15, 3, P(ratHep ? 54 : 62));
                    DatCotRong(t15, 5, P(ratHep ? 54 : 62));
                    DatCotRong(t15, 7, P(ratHep ? 70 : 80));
                }
                if (Tim<Label>(f, "label6") is { } nhanNgay) { nhanNgay.Visible = !hep; nhanNgay.Margin = new Padding(P(10), 0, P(6), 0); }
                foreach (var ten in new[] { "comboBox_Ngay", "comboBox_Thang", "comboBox_Nam" })
                    if (Tim<ComboBox>(f, ten) is { } cb)
                        cb.Margin = new Padding(ten == "comboBox_Ngay" && hep ? P(6) : ten != "comboBox_Ngay" && ratHep ? P(3) : 0, P(3), 0, P(3));
                foreach (var ten in new[] { "label7", "label8" })
                    if (Tim<Label>(f, ten) is { } l)
                    {
                        l.Visible = !ratHep;   // rất hẹp: bỏ dấu "/" giữa ngày - tháng - năm, nhường chỗ cho ô địa điểm
                        l.Margin = new Padding(P(hep ? 1 : 6), 0, P(hep ? 1 : 6), 0);
                    }
                if (Tim<CheckBox>(f, "checkBox1_TuDongChonNgayThang") is { } tuDong) tuDong.Margin = new Padding(P(hep ? 6 : 12), P(3), 0, P(3));
                foreach (var ten in new[] { "label__PhanTramLoai1", "label__PhanTramLoai2", "label__PhanTramLoai3" })
                    if (Tim<Label>(f, ten) is { } l) { l.AutoSize = true; l.Margin = new Padding(P(hep ? 6 : 18), 0, 0, 0); }
                // ---- Thẻ 2: Lệnh ----
                var t11 = Tim<TableLayoutPanel>(f, "tableLayoutPanel11");
                DatCotRong(t11, 0, P(hep ? 36 : 44));
                DatCotRong(t11, 1, P(hep ? 60 : 72));
                DatCotRong(t11, 4, P(ratHep ? 92 : hep ? 104 : 124));   // nút "Mở thư mục"
                var t12 = Tim<TableLayoutPanel>(f, "tableLayoutPanel12");
                foreach (var b in CacNutLenh(f))
                {
                    b.Height = P(thap ? 29 : 32);
                    b.StateCommon.Content.ShortText.Font = hep ? FontNutNho : FontNut;
                    // Hàng nút xuất + hàng nút tiện ích: cùng một kiểu lề (nút cuối hàng không có lề phải)
                    if (b.Parent is TableLayoutPanel { Name: "tableLayoutPanel7" or "tableLayoutPanel12" })
                        b.Margin = new Padding(0, 0, b.Name is "kryptonButton_MayTinh" or "kryptonButton1_XuatTepPdf" ? 0 : P(ratHep ? 5 : 8), 0);
                }
                // Hàng nút tiện ích chia đều 4 cột (DinhKhoiLenh); hàng nút xuất chép y nguyên cột hàng này => 2 hàng thẳng cột
                CotHangXuatTheoHangDuoi(f);
            });
            f.PerformLayout();
            ChiaHaiTheTren(f, P, hep);
            // Cột thẻ "Trạng thái chương trình": khoảng 27% bề ngang, không hẹp quá / rộng quá
            if (Tim<SplitContainer>(f, "splitContainer1") is { } chinh)
            {
                int w = chinh.Width - chinh.SplitterWidth;
                DatKhoangChia(chinh, w - Math.Clamp((int)(w * 0.27f), P(236), P(420)));
            }
            f.PerformLayout();
            CanHaiBang(f);
            AnBieuTuongKhiChat(f, P);
        }
        // Chia bề ngang giữa thẻ "Khai báo" và thẻ "Lệnh" theo chỗ MỖI THẺ THẬT SỰ CẦN để không ô nào bị bóp
        private static void ChiaHaiTheTren(Form f, Func<float, int> P, bool hep)
        {
            var sc = Tim<SplitContainer>(f, "splitContainer3");
            var t15 = Tim<TableLayoutPanel>(f, "tableLayoutPanel15");
            if (sc == null || t15 == null || t15.ColumnStyles.Count < 8) return;
            int RongO(string ten) => Tim<Control>(f, ten) is { } c ? c.PreferredSize.Width + c.Margin.Horizontal : 0;
            bool ratHep = LaRatHep(f);
            int can1 = (int)t15.ColumnStyles[0].Width + P(104) + (hep ? P(6) : RongO("label6"))
                       + P(ratHep ? 54 + 54 + 70 + 6 : 62 + 62 + 80) + (ratHep ? 0 : RongO("label7") + RongO("label8"))
                       + RongO("checkBox1_TuDongChonNgayThang") + P(26);
            // Thẻ Lệnh: hàng 4 nút xuất là hàng chật nhất
            // 4 cột chia đều => mỗi cột phải đủ cho chữ dài nhất của cả hai hàng nút
            int chuDaiNhat = 0;
            foreach (var ten in new[] { "kryptonButton_XuatPhieu", "kryptonButton_XuatTrinhKy", "kryptonButton_XuatTatCa", "kryptonButton1_XuatTepPdf",
                                        "kryptonButton1_TomTatThanhTich", "kryptonButton_Refresh", "kryptonButton_KiemTraTLvaQS", "kryptonButton_MayTinh" })
                if (Tim<Krypton.Toolkit.KryptonButton>(f, ten) is { } b)
                    chuDaiNhat = Math.Max(chuDaiNhat, TextRenderer.MeasureText(b.Values.Text, hep ? FontNutNho : FontNut).Width);
            int can2 = P(26) + 3 * P(ratHep ? 5 : 8) + 4 * (chuDaiNhat + P(12));
            int tong = sc.Width - sc.SplitterWidth;
            int rong1 = Math.Max(can1, tong / 2);
            if (tong - rong1 < can2) rong1 = Math.Max(can1, tong - can2);
            if (rong1 + can2 > tong) rong1 = (int)(tong * (can1 / (float)(can1 + can2)));   // thiếu chỗ cho cả 2: chia theo nhu cầu
            DatKhoangChia(sc, rong1);
        }
        private static void DatKhoangChia(SplitContainer sc, int khoang)
        {
            int toiDa = (sc.Orientation == Orientation.Vertical ? sc.Width : sc.Height) - sc.Panel2MinSize - sc.SplitterWidth;
            if (toiDa < sc.Panel1MinSize) return;
            khoang = Math.Clamp(khoang, sc.Panel1MinSize, toiDa);
            if (Math.Abs(sc.SplitterDistance - khoang) > 2) sc.SplitterDistance = khoang;
        }
        private static void DatCotRong(TableLayoutPanel? t, int cot, int rong)
        {
            if (t == null || cot >= t.ColumnStyles.Count) return;
            var st = t.ColumnStyles[cot];
            if (st.SizeType != SizeType.Absolute || Math.Abs(st.Width - rong) > 0.5f)
                t.ColumnStyles[cot] = new ColumnStyle(SizeType.Absolute, rong);
        }
        private static IEnumerable<Krypton.Toolkit.KryptonButton> CacNutLenh(Form f)
        {
            foreach (var ten in new[] { "kryptonButton_MoThuMuc", "kryptonButton_XuatPhieu",
                                        "kryptonButton_XuatTrinhKy", "kryptonButton_XuatTatCa", "kryptonButton1_XuatTepPdf",
                                        "kryptonButton1_TomTatThanhTich", "kryptonButton_Refresh", "kryptonButton_KiemTraTLvaQS",
                                        "kryptonButton_MayTinh", "kryptonButton_ChonDuongDanLuu", "kryptonButton_XemTep" })
                if (Tim<Krypton.Toolkit.KryptonButton>(f, ten) is { } b) yield return b;
        }
        // Nút không đủ chỗ cho "biểu tượng + chữ" => cất biểu tượng (chữ không bị cắt "..."); đủ chỗ lại thì trả biểu tượng
        private static void AnBieuTuongKhiChat(Form f, Func<float, int> P)
        {
            foreach (var b in CacNutLenh(f))
            {
                if (b.Name == "kryptonButton_ChonDuongDanLuu" || b.Width <= 0) continue;
                Image? anh = b.Values.Image;
                if (anh == null && !_anhDangAn.TryGetValue(b, out anh)) continue;
                if (anh == null) continue;
                int chu = TextRenderer.MeasureText(b.Values.Text, b.StateCommon.Content.ShortText.Font ?? b.Font).Width;
                bool du = b.Width >= chu + anh.Width + P(18);
                if (du && b.Values.Image == null) { b.Values.Image = anh; _anhDangAn.Remove(b); }
                else if (!du && b.Values.Image != null) { _anhDangAn.AddOrUpdate(b, anh); b.Values.Image = null; }
            }
        }
        // ---------- Tìm control theo Name ----------
        private static T? Tim<T>(Control goc, string ten) where T : Control
            => goc.Controls.Find(ten, true).OfType<T>().FirstOrDefault();
        // ---------- Bố cục tổng ----------
        private static void DinhBoCuc(Form f)
        {
            var t1 = Tim<TableLayoutPanel>(f, "tableLayoutPanel1");
            if (t1 != null)
            {
                t1.BackColor = MauNen;
                t1.Padding = new Padding(12, 10, 12, 8);
                t1.ColumnStyles.Clear();
                t1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
                t1.RowStyles.Clear();
                t1.RowStyles.Add(new RowStyle(SizeType.Absolute, 244F));   // hàng 1: khai báo + lệnh (cố định, không bị bóp khi cửa sổ nhỏ)
                t1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));    // hàng 2: các bảng + trạng thái (ăn hết phần còn lại)
            }
            foreach (var ten in new[] { "splitContainer1", "splitContainer2", "splitContainer3" })
            {
                var sc = Tim<SplitContainer>(f, ten);
                if (sc == null) continue;
                sc.BackColor = MauNen;
                sc.Panel1.BackColor = MauNen;
                sc.Panel2.BackColor = MauNen;
                sc.Margin = new Padding(0);
                try { sc.SplitterWidth = 10; }          // khe hở giữa các thẻ
                catch (ArgumentException) { }
            }
            var sc1 = Tim<SplitContainer>(f, "splitContainer1");
            if (sc1 != null) sc1.Margin = new Padding(0, 10, 0, 0);
        }
        // ---------- 5 GroupBox -> 5 thẻ trắng bo góc ----------
        // GroupBox gốc được giữ lại (ẩn) trong thẻ để code gốc nếu gán .Text thì tiêu đề thẻ tự cập nhật theo.
        private static void BocCacThe(Form f)
        {
            foreach (var ten in new[] { "groupBox5", "groupBox4", "groupBox1", "groupBox2", "groupBox3" })
            {
                var gb = Tim<GroupBox>(f, ten);
                if (gb != null) BocThe(gb);
            }
        }
        private static void BocThe(GroupBox gb)
        {
            var cha = gb.Parent;
            if (cha == null || gb.Controls.Count == 0) return;
            var noiDung = gb.Controls[0];
            // Thẻ chứa bảng dữ liệu: chừa thêm DemKhungBang quanh bảng để vẽ khung bo tròn liền mạch (không cắt góc bảng)
            var luoi = noiDung as DataGridView;
            int gap = luoi != null ? DemKhungBang : 0;
            var the = new TheBoGocF4
            {
                Dock = DockStyle.Fill,
                TieuDe = gb.Text,
                DemKhung = gap,
                Padding = new Padding(12 + gap, 36 + gap, 12 + gap, 10 + gap)   // 36 = vùng tiêu đề thẻ, nội dung luôn nằm dưới tiêu đề
            };
            cha.SuspendLayout();
            try
            {
                cha.Controls.Remove(gb);
                cha.Controls.Add(the);
                gb.Visible = false;
                gb.Dock = DockStyle.None;
                the.Controls.Add(noiDung);        // chuyển nguyên bảng/lưới/tab sang thẻ (mọi sự kiện + logic giữ nguyên)
                noiDung.Dock = DockStyle.Fill;
                the.Controls.Add(gb);
                gb.TextChanged += (s, e) => the.TieuDe = gb.Text;
                if (luoi != null)
                {
                    the.LuoiBang = luoi;
                    // Code gốc đặt màu / chiều cao tiêu đề bảng lúc chạy -> khung vẽ lại để dải tiêu đề luôn khớp màu
                    luoi.ColumnHeadersHeightChanged += (s, e) => the.Invalidate();
                    luoi.ColumnHeadersDefaultCellStyleChanged += (s, e) => the.Invalidate();
                    luoi.DataBindingComplete += (s, e) => the.Invalidate();
                }
            }
            finally
            {
                cha.ResumeLayout(true);
            }
        }
        // ---------- Thẻ 1: Khai báo thông tin (5 hàng) ----------
        private static void DinhKhoiKhaiBao(Form f)
        {
            var t5 = Tim<TableLayoutPanel>(f, "tableLayoutPanel5");
            if (t5 != null)
            {
                t5.Margin = new Padding(0);
                t5.RowStyles.Clear();
                for (int i = 0; i < 4; i++) t5.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
                t5.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));   // hàng nút Lưu
            }
            // Cột nhãn đầu hàng cố định 140 -> ô nhập của 4 hàng thẳng cột với nhau
            // Hàng 1: Thời gian, địa điểm | địa điểm | Ngày | / | Tháng | / | Năm | Tự động
            DinhHang(f, "tableLayoutPanel15", 172F, new[] { (SizeType.Percent, 40F), (SizeType.AutoSize, 0F), (SizeType.Percent, 14F), (SizeType.AutoSize, 0F),
                                                         (SizeType.Percent, 14F), (SizeType.AutoSize, 0F), (SizeType.Percent, 18F), (SizeType.AutoSize, 0F) });
            // Hàng 2: Đề nghị | combo | Loại 1 | Loại 2 | Loại 3  (nhãn phần trăm do logic điền chữ + màu)
            DinhHang(f, "tableLayoutPanel16", 172F, new[] { (SizeType.Percent, 100F), (SizeType.AutoSize, 0F), (SizeType.AutoSize, 0F), (SizeType.AutoSize, 0F) });
            // Hàng 3: Chỉ huy phê duyệt | combo | Chế độ xét thi đua | combo
            DinhHang(f, "tableLayoutPanel9", 172F, new[] { (SizeType.Percent, 60F), (SizeType.AutoSize, 0F), (SizeType.Percent, 40F) });
            // Hàng 4: Tiêu đề báo cáo | loại | Chọn tháng | số tháng | Chọn tuần | số tuần (logic ẩn/hiện từng cái)
            DinhHang(f, "tableLayoutPanel3", 172F, new[] { (SizeType.Percent, 34F), (SizeType.AutoSize, 0F), (SizeType.Percent, 33F),
                                                        (SizeType.AutoSize, 0F), (SizeType.Percent, 33F) });
            foreach (var ten in new[] { "label5", "label12", "label10", "label4" })
                DinhNhan(Tim<Label>(f, ten), true);
            foreach (var ten in new[] { "label6", "label2_LabelThang", "label2_ChonTuan", "label1_CheDoXetThiDuaTanBinh" })
                DinhNhan(Tim<Label>(f, ten));
            // Dấu "/" giữa ngày/tháng/năm
            foreach (var ten in new[] { "label7", "label8" })
            {
                var l = Tim<Label>(f, ten);
                if (l == null) continue;
                l.Font = FontKyHieu; l.ForeColor = MauChuNhan; l.Anchor = AnchorStyles.None; l.Margin = new Padding(6, 0, 6, 0);
            }
            // Nhãn phần trăm Loại 1/2/3: chỉ chỉnh font + vị trí (chữ + màu do logic điền)
            foreach (var ten in new[] { "label__PhanTramLoai1", "label__PhanTramLoai2", "label__PhanTramLoai3" })
            {
                var l = Tim<Label>(f, ten);
                if (l == null) continue;
                l.Font = FontNhan; l.Anchor = AnchorStyles.Left; l.Margin = new Padding(12, 0, 0, 0);
            }
            foreach (var ten in new[] { "comboBox_DiaDiem", "comboBox_Ngay", "comboBox_Thang", "comboBox_Nam", "com_DeNghi",
                                        "comboBox_ChiHuyD", "comboBox1_CheDoXetThiDua", "comboBox1_ChonLoaiBaoCao",
                                        "comboBox2_ChonSoThang", "comboBox2_ChonSoTuan" })
                DinhOCombo(Tim<ComboBox>(f, ten));
            var tuDong = Tim<CheckBox>(f, "checkBox1_TuDongChonNgayThang");
            if (tuDong != null) { tuDong.Font = FontNhan; tuDong.ForeColor = MauChuNhan; tuDong.Margin = new Padding(12, 3, 0, 3); }
            var luu = Tim<Krypton.Toolkit.KryptonButton>(f, "kryptonButton_LuuThongTin");
            if (luu != null)
            {
                KieuNut(luu, NutTimDam);
                luu.StateCommon.Content.ShortText.Font = FontNutLon;
                luu.Anchor = AnchorStyles.None;     // căn giữa ô 44px
                luu.Size = new Size(170, 34);
            }
        }
        // ---------- Thẻ 2: Lệnh xử lý data (3 hàng) ----------
        private static void DinhKhoiLenh(Form f)
        {
            var t6 = Tim<TableLayoutPanel>(f, "tableLayoutPanel6");
            if (t6 != null) t6.Margin = new Padding(0);
            // Hàng 1: [icon] [....] đường dẫn lưu ............ [Mở file] [Mở thư mục]
            DatCot(f, "tableLayoutPanel11", (SizeType.Absolute, 44F), (SizeType.Absolute, 72F), (SizeType.Percent, 100F),
                                            (SizeType.AutoSize, 0F), (SizeType.Absolute, 124F));
            DinhAnhBieuTuong(Tim<PictureBox>(f, "pictureBox2"));
            var chon = Tim<Krypton.Toolkit.KryptonButton>(f, "kryptonButton_ChonDuongDanLuu");
            if (chon != null) { KieuNut(chon, NutTim); CanNut(chon, new Padding(0)); }
            var l11 = Tim<Label>(f, "label11");              // cỡ chữ + màu do logic điều khiển -> chỉ chỉnh vị trí
            if (l11 != null) { l11.Anchor = AnchorStyles.Left; l11.Margin = new Padding(10, 0, 6, 0); }
            var moFile = Tim<CheckBox>(f, "Check_MoThuMuc");  // màu xanh/đỏ do logic điều khiển
            if (moFile != null) { moFile.Font = FontNhan; moFile.Anchor = AnchorStyles.Left; moFile.Margin = new Padding(8, 0, 8, 0); }
            NutTrongO(f, "kryptonButton_MoThuMuc", NutTim, new Padding(0));
            // Hàng "Xem tệp": nhãn + ô chọn tệp xem trước khi in (tạo ở Form1_6_HeThong_TrangChu.TaoHangXemTep)
            DinhNhan(Tim<Label>(f, "label_XemTep"), true);
            DinhOCombo(Tim<ComboBox>(f, "comboBox_XemTep"));
            NutTrongO(f, "kryptonButton_XemTep", NutTimDam, new Padding(0));
            // Hàng 2: [Xuất phiếu] [Xuất trình họp] [Xuất tất cả] [Xuất tệp (*.pdf)] — cùng bố cục hàng 3 (4 cột, lề phải 8, cao 32)
            DatCot(f, "tableLayoutPanel12", (SizeType.Percent, 25F), (SizeType.Percent, 25F), (SizeType.Percent, 25F), (SizeType.Percent, 25F));
            NutTrongO(f, "kryptonButton_XuatPhieu", NutTim, new Padding(0, 0, 8, 0));
            NutTrongO(f, "kryptonButton_XuatTrinhKy", NutTim, new Padding(0, 0, 8, 0));
            NutTrongO(f, "kryptonButton_XuatTatCa", NutTimDam, new Padding(0, 0, 8, 0));
            NutTrongO(f, "kryptonButton1_XuatTepPdf", NutTim, new Padding(0));
            // Hàng 3: 4 nút tiện ích (đều nhau)
            DatCot(f, "tableLayoutPanel7", (SizeType.Percent, 25F), (SizeType.Percent, 25F), (SizeType.Percent, 25F), (SizeType.Percent, 25F));
            NutTrongO(f, "kryptonButton1_TomTatThanhTich", NutTim, new Padding(0, 0, 8, 0));
            NutTrongO(f, "kryptonButton_Refresh", NutTim, new Padding(0, 0, 8, 0));
            NutTrongO(f, "kryptonButton_KiemTraTLvaQS", NutTim, new Padding(0, 0, 8, 0));
            NutTrongO(f, "kryptonButton_MayTinh", NutTim, new Padding(0));
        }
        /// <summary>Ẩn/hiện nút "Xuất phiếu" (chỉ CBCS). Ẩn thì thu cột về 0 để 3 nút còn lại giãn đều.</summary>
        public static void HienNutXuatPhieu(Form f, bool hien)
        {
            var nut = Tim<Krypton.Toolkit.KryptonButton>(f, "kryptonButton_XuatPhieu");
            var t = nut?.Parent as TableLayoutPanel;
            if (nut == null || t == null || t.ColumnStyles.Count < 4) return;
            t.SuspendLayout();
            nut.Visible = hien;
            CotHangXuatTheoHangDuoi(f, !hien);   // nút đang ẩn: cột 0 bằng 0, 3 nút còn lại giãn ra
            t.ResumeLayout(true);
        }
        /// <summary>
        /// Hàng nút xuất (tableLayoutPanel12) lấy hàng nút tiện ích (tableLayoutPanel7) làm chuẩn: chép đúng kiểu + độ rộng từng cột,
        /// nên 4 nút trên nằm thẳng cột với 4 nút dưới (chỉ khác chữ trên nút).
        /// </summary>
        // anXuatPhieu null = giữ trạng thái hiện tại (cột 0 đang Absolute 0 tức là nút "Xuất phiếu" đang ẩn).
        // Không dùng nut.Visible: khi form chưa hiện, Visible luôn trả về false.
        private static void CotHangXuatTheoHangDuoi(Form f, bool? anXuatPhieu = null)
        {
            var tren = Tim<TableLayoutPanel>(f, "tableLayoutPanel12");
            var duoi = Tim<TableLayoutPanel>(f, "tableLayoutPanel7");
            if (tren == null || duoi == null || tren.ColumnStyles.Count < 4 || duoi.ColumnStyles.Count < 4) return;
            bool an = anXuatPhieu ?? (tren.ColumnStyles[0].SizeType == SizeType.Absolute && tren.ColumnStyles[0].Width <= 0.5f);
            for (int i = 0; i < 4; i++)
            {
                var chuan = duoi.ColumnStyles[i];
                var kieu = i == 0 && an ? SizeType.Absolute : chuan.SizeType;
                float rong = i == 0 && an ? 0F : chuan.Width;
                var hienTai = tren.ColumnStyles[i];
                if (hienTai.SizeType != kieu || Math.Abs(hienTai.Width - rong) > 0.01f)
                    tren.ColumnStyles[i] = new ColumnStyle(kieu, rong);
            }
        }
        // ---------- Mọi ComboBox: bo tròn góc, đồng bộ với nút + thẻ ----------
        // ComboBox gốc của WinForms không có kiểu bo góc, còn đổi sang KryptonComboBox thì phải sửa Designer + code gốc.
        // Nên giữ nguyên control (cùng tên, vị trí, sự kiện, màu nền do logic đặt, ẩn/hiện do logic) và chỉ vẽ phủ viền bo tròn lên chính nó.
        private static void BoTronCacCombo(Form f)
        {
            foreach (var cb in TatCa<ComboBox>(f).ToList())   // ToList: vì Gan thêm control vào thẻ trong lúc duyệt
                if (cb.GetType() == typeof(ComboBox))      // đúng ComboBox gốc; bỏ qua lớp con (vd. phần ruột của control Krypton)
                    OComboWebF4.Gan(cb);
        }
        // ---------- Lưới: tiêu đề phẳng liền khung, ô góc ghi "STT", viền dòng nhạt ----------
        // Góc bo tròn của bảng KHÔNG xử lý ở đây (không dùng Region) mà do khung của thẻ cha vẽ (xem TheBoGocF4.VeKhungBang).
        // Nguyên nhân viền "mất góc" trước đây: Krypton tự vẽ tiêu đề bằng nền CHUYỂN SẮC + viền xanh xám, riêng ô góc trên-trái
        // không có cạnh trên => viền hở. Ở đây ép tiêu đề thành nền phẳng (cùng màu dải tiêu đề của khung) và viền cùng màu nền
        // (vô hình), nên khung bo tròn + tiêu đề hợp thành 1 đường viền liền mạch.
        private static void DinhLuoi(Form f)
        {
            foreach (var ten in new[] { "kryptonDataGridView1", "kryptonDataGridView2" })
            {
                var d = Tim<Krypton.Toolkit.KryptonDataGridView>(f, ten);
                if (d == null) continue;
                d.AllowUserToAddRows = false;         // bảng chỉ xem: bỏ dòng trống "*" chiếm chỗ cuối bảng
                d.BackgroundColor = Color.White;      // vùng trống dưới dòng cuối: trắng liền với thẻ, không lộ nền xám
                d.StateCommon.Background.Color1 = Color.White;
                d.StateCommon.DataCell.Border.Color1 = Color.FromArgb(235, 238, 243);
                d.StateCommon.HeaderRow.Back.Color1 = Color.FromArgb(250, 248, 255);
                d.StateCommon.HeaderRow.Back.Color2 = Color.FromArgb(250, 248, 255);
                d.StateCommon.HeaderRow.Border.Color1 = Color.FromArgb(237, 233, 254);
                d.StateSelected.DataCell.Back.Color1 = Color.FromArgb(239, 246, 255);
                d.StateSelected.DataCell.Back.Color2 = Color.FromArgb(239, 246, 255);
                // Hàng tiêu đề (gồm cả ô góc trên-trái): nền phẳng + viền cùng màu nền
                TieuDePhang(d.StateCommon.HeaderColumn.Back, d.StateCommon.HeaderColumn.Border);
                TieuDePhang(d.StateTracking.HeaderColumn.Back, d.StateTracking.HeaderColumn.Border);   // rê chuột lên tiêu đề cũng không đổi sang chuyển sắc
                TieuDePhang(d.StatePressed.HeaderColumn.Back, d.StatePressed.HeaderColumn.Border);
                GhiSttOGoc(d);
            }
        }
        private static void TieuDePhang(Krypton.Toolkit.PaletteBack back, Krypton.Toolkit.PaletteBorder vien)
            => Module_GiaoDienChung.TieuDeBangPhang(back, vien, MauTieuDeBang);
        // Ô góc trên-trái (phía trên cột số thứ tự) ghi "STT". Krypton vẽ xong cả ô rồi mới gọi CellPainting nên chỉ cần vẽ chữ đè lên;
        // lấy font/màu từ kiểu tiêu đề hiện hành (code gốc đổi cỡ chữ theo kích thước form) => luôn khớp với các tiêu đề cột.
        private static void GhiSttOGoc(Krypton.Toolkit.KryptonDataGridView d)
        {
            d.CellPainting += (s, e) =>
            {
                if (e.RowIndex != -1 || e.ColumnIndex != -1 || e.Graphics == null) return;
                var kieu = d.ColumnHeadersDefaultCellStyle;
                var font = kieu.Font ?? d.Font;
                var mau = kieu.ForeColor.IsEmpty ? MauChuTieuDeBang : kieu.ForeColor;
                TextRenderer.DrawText(e.Graphics, "STT", font, e.CellBounds, mau,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                    TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine);
            };
        }
        // ---------- Thẻ 5: tab "Thông tin nhanh" / "Biểu đồ minh họa" ----------
        // Ẩn thanh tiêu đề tab gốc của TabControl (khó làm đẹp), thay bằng thanh tab phẳng đơn giản ở phía trên.
        // TabControl, 2 TabPage, listBox1, pieChart và thứ tự/sự kiện của code gốc vẫn y nguyên; thanh mới chỉ đổi SelectedIndex.
        private static void DinhTabVaDanhSach(Form f)
        {
            foreach (var ten in new[] { "tabPage1", "pieChart" })
            {
                var tp = Tim<TabPage>(f, ten);
                if (tp == null) continue;
                tp.UseVisualStyleBackColor = false;
                tp.BackColor = Color.White;
            }
            var tc = Tim<TabControl>(f, "tabControl1");
            if (tc != null)
            {
                tc.Appearance = TabAppearance.FlatButtons;   // FlatButtons: không vẽ khung 3D quanh nội dung tab
                tc.SizeMode = TabSizeMode.Fixed;
                tc.ItemSize = new Size(0, 1);                // thu thanh tiêu đề gốc còn 1px (không thấy)
                tc.Padding = new Point(0, 0);
                tc.Multiline = false;
                tc.TabStop = false;
                if (tc.Parent is Control cha)
                {
                    var thanh = new ThanhTabDonGianF4(tc);   // Dock = Top
                    cha.SuspendLayout();
                    try
                    {
                        cha.Controls.Add(thanh);
                        cha.Controls.SetChildIndex(tc, 0);    // TabControl (Fill) xếp trước để được tính bố cục SAU thanh Top
                    }
                    finally
                    {
                        cha.ResumeLayout(true);
                    }
                }
            }
            var lb = Tim<ListBox>(f, "listBox1");
            if (lb != null) { lb.Font = FontDanhSach; lb.BackColor = Color.White; }   // bỏ Times New Roman cho đồng bộ
        }
        // ---------- Thanh trạng thái ----------
        private static void DinhThanhTrangThai(Form f)
        {
            var ss = Tim<StatusStrip>(f, "statusStrip1");
            if (ss == null) return;
            ss.BackColor = Color.White;
            ss.ForeColor = MauChuNhan;
            ss.SizingGrip = false;
            ss.Padding = new Padding(10, 0, 10, 0);
            foreach (var ten in new[] { "toolStripStatusLabel1", "toolStripStatusLabel2" })
            {
                var it = ss.Items.Find(ten, false).FirstOrDefault();
                if (it != null) it.Font = FontNhan;
            }
            // Thay biểu tượng cạnh "Đang kết nối CSDL..." bằng chấm xanh nhấp nháy (tự vẽ)
            Module_ChamKetNoi.GanCho(ss.Items.Find("toolStripStatusLabel1", false).FirstOrDefault() as ToolStripStatusLabel);
        }
        // =====================================================================================
        //  TIỆN ÍCH TRÌNH BÀY
        // =====================================================================================
        // Đặt kiểu cột cho 1 bảng: cột 0 = nhãn đầu hàng (rộng cố định), các cột sau theo danh sách
        private static void DinhHang(Form f, string ten, float rongNhan, (SizeType Kieu, float Gia)[] cacCot)
        {
            var t = Tim<TableLayoutPanel>(f, ten);
            if (t == null) return;
            t.Margin = new Padding(0);
            t.ColumnStyles.Clear();
            t.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, rongNhan));
            foreach (var c in cacCot) t.ColumnStyles.Add(new ColumnStyle(c.Kieu, c.Gia));
        }
        private static TableLayoutPanel? DatCot(Form f, string ten, params (SizeType Kieu, float Gia)[] cacCot)
        {
            var t = Tim<TableLayoutPanel>(f, ten);
            if (t == null) return null;
            t.Margin = new Padding(0);
            if (t.ColumnCount < cacCot.Length) t.ColumnCount = cacCot.Length;   // cột đệm cuối (Percent) cần có ô; vị trí các control gốc không đổi
            t.ColumnStyles.Clear();
            foreach (var c in cacCot) t.ColumnStyles.Add(new ColumnStyle(c.Kieu, c.Gia));
            return t;
        }
        private static void DinhNhan(Label? lb, bool dauHang = false)
        {
            if (lb == null) return;
            lb.Font = FontNhan;
            lb.ForeColor = MauChuNhan;
            lb.Anchor = AnchorStyles.Left;
            lb.Margin = new Padding(dauHang ? 0 : 12, 0, 6, 0);
        }
        private static void DinhOCombo(ComboBox? c)
        {
            if (c == null) return;
            c.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            c.Margin = new Padding(0, 3, 0, 3);
        }
        private static void DinhAnhBieuTuong(PictureBox? p)
        {
            if (p == null) return;
            p.Dock = DockStyle.Fill;
            p.SizeMode = PictureBoxSizeMode.Zoom;     // trước đây StretchImage -> méo hình
            p.Margin = new Padding(0, 4, 8, 4);
        }
        private static void NutTrongO(Form f, string ten, (Color Nen, Color Hover, Color Down, Color Vien, Color Chu) m, Padding margin)
        {
            var b = Tim<Krypton.Toolkit.KryptonButton>(f, ten);
            if (b == null) return;
            KieuNut(b, m);
            CanNut(b, margin);
        }
        // Nút lấp đầy chiều ngang ô, cao đều 32
        private static void CanNut(Krypton.Toolkit.KryptonButton b, Padding margin)
        {
            b.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            b.Margin = margin;
            b.Height = 32;
        }
        private static void KieuNut(Krypton.Toolkit.KryptonButton b, (Color Nen, Color Hover, Color Down, Color Vien, Color Chu) m)
            => Module_GiaoDienChung.KieuNutBoTron(b, m, FontNut);
    }
    /// <summary>
    /// Thẻ trắng bo góc + tiêu đề có thanh nhấn xanh (thay GroupBox). Chỉ để trình bày.
    /// Nếu gán LuoiBang: thẻ vẽ thêm 1 KHUNG BO TRÒN liền mạch quanh bảng (viền tím nhạt + dải tiêu đề cùng màu tiêu đề bảng).
    /// </summary>
    // DesignerCategory("Code"): lớp này chỉ là code, VS không mở bằng Designer và không tạo .resx.
    [System.ComponentModel.DesignerCategory("Code")]
    internal sealed class TheBoGocF4 : Panel
    {
        private static readonly Font FontTieuDe = new Font(Module_HeThong.TenFontHeThongDam, 9.5F, FontStyle.Regular, GraphicsUnit.Point);
        private static readonly Color MauVienKhung = Color.FromArgb(221, 214, 254);
        private static readonly Color MauTieuDeMacDinh = Color.FromArgb(238, 232, 255);
        private string _tieuDe = "";
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Visible)]
        public string TieuDe
        {
            get => _tieuDe;
            set { _tieuDe = value ?? ""; DamBaoDemTieuDe(); Invalidate(); }
        }
        // Vùng tiêu đề (Padding.Top) luôn đủ cho chữ tiêu đề THẬT ở tỷ lệ màn hình hiện tại (16/12): nhiều module đặt Padding.Top = 36 px
        // thiết kế không nhân DPI, còn tiêu đề vẽ ở y = 10 x tỷ lệ với phông 9.5pt => ở 150% nội dung đè lên chân chữ tiêu đề.
        // Chỉ NỚI khi thiếu; 100% / 125% vốn đủ nên không đổi gì.
        private void DamBaoDemTieuDe()
        {
            if (_tieuDe.Length == 0) return;
            float k = DeviceDpi / 96f;
            int can = (int)(10 * k) + (int)Math.Ceiling(FontTieuDe.GetHeight(DeviceDpi)) + (int)Math.Round(2 * k) + (int)Math.Round(DemKhung * k);
            if (Padding.Top < can) Padding = new Padding(Padding.Left, can, Padding.Right, Padding.Bottom);
        }
        protected override void OnPaddingChanged(EventArgs e)
        {
            DamBaoDemTieuDe();   // đặt lại Padding => gọi lại đúng 1 lần, lần sau đã đủ nên dừng
            base.OnPaddingChanged(e);
        }
        protected override void OnDpiChangedAfterParent(EventArgs e)
        {
            base.OnDpiChangedAfterParent(e);
            DamBaoDemTieuDe();
        }
        /// <summary>Bảng dữ liệu nằm trong thẻ (nếu có) -> thẻ vẽ khung bo tròn quanh bảng.</summary>
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Visible)]
        public DataGridView? LuoiBang { get; set; }
        /// <summary>Khoảng đệm (px thiết kế) giữa khung bo tròn và nội dung; đã được cộng vào Padding của thẻ.</summary>
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Visible)]
        public int DemKhung { get; set; }
        /// <summary>true: khung bo tròn ôm đúng bảng (bảng có thể không lấp hết vùng Padding, vd. còn thanh phân trang ở chân thẻ).
        /// false (mặc định): khung theo vùng Padding của thẻ như trước.</summary>
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Visible)]
        public bool KhungTheoLuoi { get; set; }
        public TheBoGocF4()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
            BackColor = Color.White;
        }
        protected override void OnPaintBackground(PaintEventArgs e) =>
            e.Graphics.Clear(Parent?.BackColor ?? Color.FromArgb(244, 246, 250));
        protected override void OnPaint(PaintEventArgs e)
        {
            if (Width < 8 || Height < 8) return;
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            float k = DeviceDpi / 96f;
            var r = new Rectangle(0, 0, Width - 1, Height - 1);
            using (var path = TaoDuongBoGoc(r, (int)(20 * k)))
            using (var nen = new SolidBrush(Color.White))
            using (var vien = new Pen(Color.FromArgb(226, 232, 240)))
            {
                g.FillPath(nen, path);
                g.DrawPath(vien, path);
            }
            if (LuoiBang != null) VeKhungBang(g, k);
            if (_tieuDe.Length == 0) return;
            int x = (int)(14 * k), w = Math.Max(3, (int)(3 * k));
            using (var bar = new SolidBrush(Color.FromArgb(37, 99, 235)))
                g.FillRectangle(bar, x, (int)(12 * k), w, (int)(14 * k));
            TextRenderer.DrawText(g, _tieuDe, FontTieuDe, new Point(x + w + (int)(7 * k), (int)(10 * k)), Color.FromArgb(30, 41, 59),
                TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix | TextFormatFlags.Left | TextFormatFlags.SingleLine);
        }
        // Khung bo tròn quanh bảng: 4 góc vuông của bảng nằm lọt trong cung bo nên không bị lẹm/mất góc.
        // Phần đệm trên cùng + hai bên của hàng tiêu đề được tô cùng màu tiêu đề bảng => tiêu đề nhìn như bo tròn liền với khung.
        private void VeKhungBang(Graphics g, float k)
        {
            var luoi = LuoiBang;
            if (luoi == null || luoi.IsDisposed) return;
            int gap = (int)Math.Round(DemKhung * k);
            var kh = KhungTheoLuoi && luoi.Parent == this
                ? Rectangle.FromLTRB(luoi.Left - gap, luoi.Top - gap, luoi.Right + gap - 1, luoi.Bottom + gap - 1)
                : new Rectangle(Padding.Left - gap, Padding.Top - gap,
                                Width - Padding.Horizontal + 2 * gap - 1, Height - Padding.Vertical + 2 * gap - 1);
            if (kh.Width < 24 || kh.Height < 24) return;
            int d = (int)Math.Round(20 * k);   // đường kính cung bo (bán kính 10)
            // 1) Dải tiêu đề: từ mép trên khung đến mép dưới hàng tiêu đề của bảng, màu đọc trực tiếp từ code gốc đặt
            int cao = luoi.ColumnHeadersVisible ? luoi.ColumnHeadersHeight : 0;
            int day = Math.Min(luoi.Top + cao, kh.Bottom);
            var mau = luoi.ColumnHeadersDefaultCellStyle.BackColor;
            if (mau.IsEmpty) mau = MauTieuDeMacDinh;
            var dai = new Rectangle(kh.X, kh.Y, kh.Width, day - kh.Y);
            if (dai.Height > d)
            {
                using var pDai = TaoDuongBoGocTren(dai, d);
                using var bDai = new SolidBrush(mau);
                g.FillPath(bDai, pDai);
            }
            // 2) Viền khung bo tròn liền mạch (vẽ sau cùng để phủ mép dải tiêu đề)
            using var pKhung = TaoDuongBoGoc(kh, d);
            using var pen = new Pen(MauVienKhung);
            g.DrawPath(pen, pKhung);
        }
        // Hình chữ nhật chỉ bo 2 góc TRÊN (dải tiêu đề)
        private static GraphicsPath TaoDuongBoGocTren(Rectangle r, int d)
        {
            var path = new GraphicsPath();
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddLine(r.Right, r.Bottom, r.X, r.Bottom);
            path.CloseFigure();
            return path;
        }
    }
    /// <summary>
    /// Thanh tab phẳng, đơn giản: chữ + gạch chân xanh ở tab đang chọn, đường kẻ mảnh bên dưới.
    /// Chỉ đọc tên các TabPage và đổi SelectedIndex của TabControl gốc — không có logic nghiệp vụ.
    /// </summary>
    [System.ComponentModel.DesignerCategory("Code")]
    internal sealed class ThanhTabDonGianF4 : Control
    {
        private static readonly Font FontChon = new Font(Module_HeThong.TenFontHeThongDam, 9.5F, FontStyle.Regular, GraphicsUnit.Point);
        private static readonly Font FontThuong = new Font(Module_HeThong.TenFontHeThong, 9.5F, FontStyle.Regular, GraphicsUnit.Point);
        private static readonly Color MauChon = Color.FromArgb(37, 99, 235);
        private static readonly Color MauThuong = Color.FromArgb(100, 116, 139);
        private static readonly Color MauHover = Color.FromArgb(30, 41, 59);
        private static readonly Color MauDuongKe = Color.FromArgb(226, 232, 240);
        private const TextFormatFlags CoDoChu = TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine;
        private readonly TabControl _tc;
        private int _hover = -1;
        public ThanhTabDonGianF4(TabControl tc)
        {
            _tc = tc;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            SetStyle(ControlStyles.Selectable, false);
            TabStop = false;
            BackColor = Color.White;
            Height = (int)(34 * DeviceDpi / 96f);
            Dock = DockStyle.Top;
            _tc.SelectedIndexChanged += (s, e) => Invalidate();
        }
        // Vị trí từng tab: luôn đo bằng font đậm (rộng nhất) để vị trí không xê dịch khi đổi tab
        private Rectangle[] TinhCacTab()
        {
            float k = DeviceDpi / 96f;
            int dem = (int)(14 * k);
            var kq = new Rectangle[_tc.TabPages.Count];
            int x = (int)(2 * k);
            // Thẻ hẹp: thu lề 2 bên mỗi tab để tab cuối không bị cắt chữ
            int tongChu = 0;
            foreach (TabPage tp in _tc.TabPages)
                tongChu += TextRenderer.MeasureText(tp.Text, FontChon, new Size(int.MaxValue, int.MaxValue), CoDoChu).Width;
            if (kq.Length > 0 && Width > 0) dem = Math.Max((int)(3 * k), Math.Min(dem, (Width - x - tongChu) / (2 * kq.Length)));
            for (int i = 0; i < kq.Length; i++)
            {
                int w = TextRenderer.MeasureText(_tc.TabPages[i].Text, FontChon, new Size(int.MaxValue, int.MaxValue), CoDoChu).Width + 2 * dem;
                kq[i] = new Rectangle(x, 0, w, Height);
                x += w;
            }
            return kq;
        }
        private int TimTab(Point p)
        {
            var cacTab = TinhCacTab();
            for (int i = 0; i < cacTab.Length; i++)
                if (cacTab[i].Contains(p)) return i;
            return -1;
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            float k = DeviceDpi / 96f;
            using (var pen = new Pen(MauDuongKe))
                g.DrawLine(pen, 0, Height - 1, Width, Height - 1);
            int dayGach = Math.Max(2, (int)Math.Round(2 * k));
            var cacTab = TinhCacTab();
            for (int i = 0; i < cacTab.Length; i++)
            {
                bool chon = i == _tc.SelectedIndex;
                var r = cacTab[i];
                Color mau = chon ? MauChon : (i == _hover ? MauHover : MauThuong);
                var vungChu = new Rectangle(r.X, r.Y, r.Width, r.Height - dayGach);
                TextRenderer.DrawText(g, _tc.TabPages[i].Text, chon ? FontChon : FontThuong, vungChu, mau,
                    CoDoChu | TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                if (chon)
                {
                    using var gach = new SolidBrush(MauChon);
                    int le = (int)(6 * k);
                    g.FillRectangle(gach, r.X + le, Height - dayGach, Math.Max(1, r.Width - 2 * le), dayGach);
                }
            }
        }
        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            int idx = TimTab(e.Location);
            if (idx == _hover) return;
            _hover = idx;
            Cursor = idx >= 0 ? Cursors.Hand : Cursors.Default;
            Invalidate();
        }
        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            if (_hover == -1) return;
            _hover = -1;
            Cursor = Cursors.Default;
            Invalidate();
        }
        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button != MouseButtons.Left) return;
            int idx = TimTab(e.Location);
            if (idx >= 0 && idx != _tc.SelectedIndex) _tc.SelectedIndex = idx;
        }
    }
    // =====================================================================================
    //  COMBOBOX KIỂU WEB (thay cho vẽ phủ viền): ô chọn bo tròn + danh sách sổ xuống bo tròn
    //  Cách làm: ComboBox gốc vẫn nằm nguyên trong form (cùng tên, Items, SelectedIndex, sự kiện, BackColor, Visible, Enabled do code gốc điều khiển)
    //  nhưng được "ẩn hình" (Region rỗng). Một ô vẽ tay OComboWebF4 đặt đúng vị trí của nó, đọc lại trạng thái của ComboBox gốc để vẽ,
    //  và khi người dùng chọn thì GÁN cb.SelectedIndex => mọi sự kiện SelectedIndexChanged của code gốc chạy y như cũ.
    //  Danh sách sổ xuống là cửa sổ riêng PopupDanhSachF4 (bo tròn, hover, dấu tick mục đang chọn, thanh cuộn mảnh).
    // =====================================================================================
    internal static class VeHinhF4
    {
        public static GraphicsPath BoGoc(RectangleF r, float d)
        {
            d = Math.Max(1f, Math.Min(d, Math.Min(r.Width, r.Height)));
            var path = new GraphicsPath();
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
    [System.ComponentModel.DesignerCategory("Code")]
    internal sealed class OComboWebF4 : Control
    {
        private static readonly Color MauVien = Color.FromArgb(203, 213, 225);
        private static readonly Color MauVienHover = Color.FromArgb(167, 139, 250);
        private static readonly Color MauVienChon = Color.FromArgb(139, 92, 246);
        private static readonly Color MauVienKhoa = Color.FromArgb(226, 232, 240);
        private static readonly Color MauChu = Color.FromArgb(30, 41, 59);
        private static readonly Color MauChuKhoa = Color.FromArgb(148, 163, 184);
        private static readonly Color MauMuiTen = Color.FromArgb(100, 116, 139);
        private readonly ComboBox _cb;
        private readonly List<Control> _chuoi = new List<Control>();
        private Control? _host;
        private bool _hover;
        private PopupDanhSachF4? _popup;
        private long _tDong;
        public static void Gan(ComboBox cb) { _ = new OComboWebF4(cb); }
        // Form đăng ký để nạp Items ngay trước khi dùng (danh sách rất dài, không nạp sẵn ở mỗi lượt lọc)
        private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<ComboBox, Action> _napKhiCanDung = new();
        public static void NapKhiCanDung(ComboBox cb, Action nap) => _napKhiCanDung.AddOrUpdate(cb, nap);
        private void NapDanhSachNeuCan() { if (_napKhiCanDung.TryGetValue(_cb, out var nap)) nap(); }
        // Mở danh sách bo tròn từ code. KHÔNG gán cb.DroppedDown = true: lệnh đó bung danh sách VUÔNG của ComboBox gốc.
        private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<ComboBox, OComboWebF4> _theoCombo = new();
        public static bool MoDanhSachCua(ComboBox cb)
        {
            if (!_theoCombo.TryGetValue(cb, out var o) || o.IsDisposed || !o.Visible) return false;
            o.Focus();
            o.MoDanhSach();
            return true;
        }
        private OComboWebF4(ComboBox cb)
        {
            _cb = cb;
            _theoCombo.AddOrUpdate(cb, this);
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw | ControlStyles.Selectable | ControlStyles.StandardClick, true);
            TabStop = true;
            Font = cb.Font;
            Visible = false;
            cb.TabStop = false;                                  // phím Tab đi qua ô mới
            cb.Region = new Region(new Rectangle(0, 0, 0, 0));   // ẩn hình ComboBox gốc (vẫn tồn tại + hoạt động)
            cb.ParentChanged += (s, e) => GanChuoi();
            cb.LocationChanged += DongBo;
            cb.SizeChanged += DongBo;
            cb.VisibleChanged += DongBo;
            cb.EnabledChanged += DongBo;
            cb.FontChanged += (s, e) => { Font = cb.Font; Invalidate(); };
            cb.SelectedIndexChanged += (s, e) => Invalidate();
            cb.SelectedValueChanged += (s, e) => Invalidate();
            cb.TextChanged += (s, e) => Invalidate();
            cb.BackColorChanged += (s, e) => Invalidate();
            cb.ForeColorChanged += (s, e) => Invalidate();
            cb.DataSourceChanged += (s, e) => Invalidate();
            cb.Disposed += (s, e) => Dispose();
            GanChuoi();
        }
        // Ô vẽ tay nằm ở thẻ chứa (không phải trong TableLayoutPanel để khỏi chen vào ô lưới); bám theo mọi thay đổi vị trí của chuỗi cha
        private void GanChuoi()
        {
            foreach (var c in _chuoi) { c.LocationChanged -= DongBo; c.SizeChanged -= DongBo; c.VisibleChanged -= DongBo; }
            _chuoi.Clear();
            var p = _cb.Parent;
            while (p != null && (p is TableLayoutPanel || p is FlowLayoutPanel)) { _chuoi.Add(p); p = p.Parent; }
            if (p == null) return;
            if (_host != p)
            {
                _host?.Controls.Remove(this);
                _host = p;
                _host.Controls.Add(this);
                BringToFront();
            }
            foreach (var c in _chuoi) { c.LocationChanged += DongBo; c.SizeChanged += DongBo; c.VisibleChanged += DongBo; }
            DongBo(null, EventArgs.Empty);
        }
        private void DongBo(object? sender, EventArgs e)
        {
            if (_host == null || IsDisposed) return;
            var pt = _cb.Location;
            for (var c = _cb.Parent; c != null && c != _host; c = c.Parent) pt.Offset(c.Location);
            SetBounds(pt.X, pt.Y, _cb.Width, _cb.Height);
            Enabled = _cb.Enabled;
            Visible = _cb.Visible;
            // Chỉ đưa lên trên khi đang nằm DƯỚI khung chứa combo gốc. Gọi BringToFront mỗi lần đồng bộ thì nhiều ô chung 1 thẻ
            // liên tục giành nhau vị trí trên cùng, mỗi lần đổi thứ tự là thẻ dàn trang lại => mở form chậm.
            if (Visible && NamDuoiKhungChua()) BringToFront();
            Invalidate();
        }
        private bool NamDuoiKhungChua()
        {
            Control duoi = _chuoi.Count > 0 ? _chuoi[_chuoi.Count - 1] : _cb;   // con trực tiếp của _host chứa combo gốc
            if (_host == null || duoi.Parent != _host || Parent != _host) return true;
            return _host.Controls.GetChildIndex(this) > _host.Controls.GetChildIndex(duoi);
        }
        private string LayChu()
        {
            if (_cb.SelectedIndex >= 0 && _cb.SelectedItem != null) return _cb.GetItemText(_cb.SelectedItem)!;
            return _cb.Text ?? "";
        }
        protected override void OnPaintBackground(PaintEventArgs e) =>
            e.Graphics.Clear(Parent?.BackColor ?? Color.White);
        protected override void OnPaint(PaintEventArgs e)
        {
            if (Width < 16 || Height < 12) return;
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            float k = DeviceDpi / 96f;
            bool on = Enabled;
            bool mo = _popup != null;
            bool nhan = on && (mo || Focused);
            Color nen = !on ? Color.FromArgb(248, 250, 252)
                            : (_cb.BackColor == SystemColors.Window ? Color.White : _cb.BackColor);
            Color vien = !on ? MauVienKhoa : nhan ? MauVienChon : _hover ? MauVienHover : MauVien;
            Color chu = !on ? MauChuKhoa : (_cb.ForeColor == SystemColors.WindowText ? MauChu : _cb.ForeColor);
            // 1 nét viền đều 4 cạnh (cùng độ dày), bo bán kính 8
            float pw = nhan ? 1.5f : 1f;
            var khung = new RectangleF(pw / 2f, pw / 2f, Width - pw, Height - pw);
            using (var path = VeHinhF4.BoGoc(khung, 16f * k))
            using (var bNen = new SolidBrush(nen))
            using (var pen = new Pen(vien, pw))
            {
                g.FillPath(bNen, path);
                g.DrawPath(pen, path);
            }
            bool oHep = Width < 80 * k;   // ô hẹp (ngày/tháng/năm): thu lề để vẫn đọc đủ số
            int le = (int)((oHep ? 7 : 10) * k), phai = (int)((oHep ? 21 : 30) * k);
            TextRenderer.DrawText(g, LayChu(), Font, new Rectangle(le, 0, Math.Max(1, Width - le - phai), Height), chu,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis |
                TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
            // Mũi tên (chevron) mảnh, lật lên khi đang mở
            float cx = Width - (Width < 80 * k ? 11f : 15f) * k, cy = Height / 2f, h = 3.2f * k, w = 4.6f * k;
            float dy = mo ? -1f : 1f;
            using var penM = new Pen(on ? MauMuiTen : MauChuKhoa, Math.Max(1.5f, 1.6f * k)) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
            g.DrawLines(penM, new[] { new PointF(cx - w, cy - dy * h / 2f), new PointF(cx, cy + dy * h / 2f), new PointF(cx + w, cy - dy * h / 2f) });
        }
        protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); _hover = true; Invalidate(); }
        protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); _hover = false; Invalidate(); }
        protected override void OnGotFocus(EventArgs e) { base.OnGotFocus(e); Invalidate(); }
        protected override void OnLostFocus(EventArgs e) { base.OnLostFocus(e); Invalidate(); }
        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button != MouseButtons.Left) return;
            Focus();
            if (Environment.TickCount64 - _tDong < 300) return;   // bấm lúc danh sách đang mở: danh sách vừa tự đóng => coi như bấm để đóng
            MoDanhSach();
        }
        protected override bool IsInputKey(Keys keyData) =>
            (keyData & Keys.KeyCode) is Keys.Up or Keys.Down or Keys.Home or Keys.End || base.IsInputKey(keyData);
        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode is Keys.Up or Keys.Down or Keys.Home or Keys.End) NapDanhSachNeuCan();
            switch (e.KeyCode)
            {
                case Keys.F4:
                case Keys.Space:
                    MoDanhSach(); e.Handled = true; break;
                case Keys.Down:
                    if (e.Alt) MoDanhSach(); else Chon(_cb.SelectedIndex + 1);
                    e.Handled = true; break;
                case Keys.Up: Chon(_cb.SelectedIndex - 1); e.Handled = true; break;
                case Keys.Home: Chon(0); e.Handled = true; break;
                case Keys.End: Chon(_cb.Items.Count - 1); e.Handled = true; break;
            }
        }
        // Gõ chữ đầu để nhảy tới mục tương ứng (giống ComboBox gốc)
        protected override void OnKeyPress(KeyPressEventArgs e)
        {
            base.OnKeyPress(e);
            if (char.IsControl(e.KeyChar)) return;
            NapDanhSachNeuCan();
            int n = _cb.Items.Count;
            for (int b = 1; b <= n; b++)
            {
                int i = (Math.Max(_cb.SelectedIndex, -1) + b) % n;
                if (_cb.GetItemText(_cb.Items[i])!.StartsWith(e.KeyChar.ToString(), StringComparison.CurrentCultureIgnoreCase))
                { Chon(i); e.Handled = true; return; }
            }
        }
        private void Chon(int i)
        {
            if (i < 0 || i >= _cb.Items.Count || i == _cb.SelectedIndex) return;
            _cb.SelectedIndex = i;      // kích hoạt sự kiện SelectedIndexChanged của code gốc
        }
        private void MoDanhSach()
        {
            if (_popup != null || !Enabled) return;
            NapDanhSachNeuCan();
            if (_cb.Items.Count == 0) return;
            float k = DeviceDpi / 96f;
            var ds = new List<string>(_cb.Items.Count);
            foreach (var it in _cb.Items) ds.Add(_cb.GetItemText(it)!);
            // Đo chữ rất tốn: danh sách hàng nghìn mục (ghi chú...) chỉ đo các mục nhiều ký tự nhất
            IEnumerable<string> canDo = ds.Count <= 64 ? ds : ds.OrderByDescending(t => t.Length).Take(64);
            int dai = 0;
            foreach (var t in canDo) dai = Math.Max(dai, TextRenderer.MeasureText(t, Font).Width);
            int rong = Math.Max(Width, Math.Min(dai + (int)(52 * k), (int)(520 * k)));
            var pop = new PopupDanhSachF4(ds, _cb.SelectedIndex, rong, k, Font, Chon);
            var o = PointToScreen(new Point(0, Height + (int)(4 * k)));
            var wa = Screen.FromControl(this).WorkingArea;
            if (o.Y + pop.Height > wa.Bottom) o.Y = PointToScreen(Point.Empty).Y - pop.Height - (int)(4 * k);
            if (o.X + pop.Width > wa.Right) o.X = wa.Right - pop.Width;
            pop.Location = o;
            pop.FormClosed += (s, e) => { _tDong = Environment.TickCount64; _popup = null; if (!IsDisposed) Invalidate(); };
            _popup = pop;
            Invalidate();
            if (TopLevelControl is Form f) pop.Show(f); else pop.Show();
        }
        protected override void Dispose(bool disposing)
        {
            if (disposing) { _popup?.Close(); foreach (var c in _chuoi) { c.LocationChanged -= DongBo; c.SizeChanged -= DongBo; c.VisibleChanged -= DongBo; } }
            base.Dispose(disposing);
        }
    }
    /// <summary>Danh sách sổ xuống bo tròn: hover tím nhạt, mục đang chọn có nền + dấu tick, thanh cuộn mảnh, hỗ trợ bàn phím + lăn chuột.</summary>
    [System.ComponentModel.DesignerCategory("Code")]
    internal sealed class PopupDanhSachF4 : Form
    {
        private const int MaxHienThi = 8;
        private static readonly Color MauVien = Color.FromArgb(221, 214, 254);
        private static readonly Color MauHoverNen = Color.FromArgb(245, 243, 255);
        private static readonly Color MauChonNen = Color.FromArgb(237, 233, 254);
        private static readonly Color MauChonChu = Color.FromArgb(91, 33, 182);
        private static readonly Color MauChu = Color.FromArgb(30, 41, 59);
        private readonly List<string> _ds;
        private readonly Action<int> _chon;
        private readonly Font _fontDam;
        private readonly Font _font;
        private readonly float _k;
        private readonly int _cao, _le, _soHienThi, _dangChon;
        private int _dau, _hover;
        private bool _keo;
        public PopupDanhSachF4(List<string> ds, int dangChon, int rong, float k, Font font, Action<int> chon)
        {
            _ds = ds; _chon = chon; _k = k; _font = font; _dangChon = dangChon;
            _fontDam = new Font(Module_HeThong.TenFontHeThongDam, font.SizeInPoints, FontStyle.Regular, GraphicsUnit.Point);
            AutoScaleMode = AutoScaleMode.None;
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            BackColor = Color.White;
            DoubleBuffered = true;
            _cao = (int)Math.Round(30 * k);
            _le = (int)Math.Round(5 * k);
            _soHienThi = Math.Min(ds.Count, MaxHienThi);
            ClientSize = new Size(rong, _soHienThi * _cao + 2 * _le);
            _hover = dangChon;
            if (dangChon >= _soHienThi) _dau = Math.Max(0, Math.Min(dangChon - _soHienThi / 2, ds.Count - _soHienThi));
            using (var path = VeHinhF4.BoGoc(new RectangleF(0, 0, Width, Height), 20f * k))
                Region = new Region(path);
            Deactivate += (s, e) => Close();
        }
        protected override CreateParams CreateParams
        {
            get { var cp = base.CreateParams; cp.ExStyle |= 0x80; return cp; }   // WS_EX_TOOLWINDOW: không hiện trong Alt+Tab
        }
        private bool CoCuon => _ds.Count > _soHienThi;
        private int VungCuonX => Width - _le - (int)(14 * _k);
        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var path = VeHinhF4.BoGoc(new RectangleF(0.5f, 0.5f, Width - 1, Height - 1), 20f * _k))
            using (var pen = new Pen(MauVien))
                g.DrawPath(pen, path);
            int cuonW = CoCuon ? (int)(10 * _k) : 0;
            for (int v = 0; v < _soHienThi; v++)
            {
                int i = _dau + v;
                var r = new Rectangle(_le, _le + v * _cao, Width - 2 * _le - cuonW, _cao);
                bool chon = i == _dangChon, hov = i == _hover;
                if (chon || hov)
                {
                    using var p = VeHinhF4.BoGoc(new RectangleF(r.X, r.Y + 1, r.Width, r.Height - 2), 16f * _k);
                    using var b = new SolidBrush(chon ? MauChonNen : MauHoverNen);
                    g.FillPath(b, p);
                }
                TextRenderer.DrawText(g, _ds[i], chon ? _fontDam : _font,
                    new Rectangle(r.X + (int)(10 * _k), r.Y, r.Width - (int)(34 * _k), r.Height),
                    chon ? MauChonChu : MauChu,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis |
                    TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
                if (chon)   // dấu tick
                {
                    float cx = r.Right - 16f * _k, cy = r.Y + r.Height / 2f, s = 4f * _k;
                    using var pt = new Pen(MauChonChu, Math.Max(1.6f, 1.8f * _k)) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
                    g.DrawLines(pt, new[] { new PointF(cx - s, cy), new PointF(cx - s * 0.3f, cy + s * 0.75f), new PointF(cx + s, cy - s * 0.7f) });
                }
            }
            if (CoCuon)   // thanh cuộn mảnh bo tròn
            {
                int tong = _soHienThi * _cao;
                int thumb = Math.Max((int)(24 * _k), tong * _soHienThi / _ds.Count);
                int y = _le + (tong - thumb) * _dau / Math.Max(1, _ds.Count - _soHienThi);
                var t = new RectangleF(Width - _le - 7f * _k, y, 4f * _k, thumb);
                using var p = VeHinhF4.BoGoc(t, 4f * _k);
                using var b = new SolidBrush(_keo ? Color.FromArgb(148, 163, 184) : Color.FromArgb(203, 213, 225));
                g.FillPath(b, p);
            }
        }
        private int ViTri(Point p)
        {
            if (p.Y < _le || p.Y >= _le + _soHienThi * _cao) return -1;
            if (CoCuon && p.X >= VungCuonX) return -1;
            return _dau + (p.Y - _le) / _cao;
        }
        private void DatDauTheoY(int y)
        {
            float t = Math.Max(0f, Math.Min(1f, (y - _le) / (float)(_soHienThi * _cao)));
            _dau = (int)Math.Round(t * (_ds.Count - _soHienThi));
            Invalidate();
        }
        private void CuonDen(int i)
        {
            if (i < _dau) _dau = i;
            else if (i >= _dau + _soHienThi) _dau = i - _soHienThi + 1;
            _dau = Math.Max(0, Math.Min(_dau, _ds.Count - _soHienThi));
        }
        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (_keo) { DatDauTheoY(e.Y); return; }
            int i = ViTri(e.Location);
            if (i != _hover) { _hover = i; Invalidate(); }
        }
        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button != MouseButtons.Left) return;
            if (CoCuon && e.X >= VungCuonX) { _keo = true; Capture = true; DatDauTheoY(e.Y); return; }
            int i = ViTri(e.Location);
            if (i >= 0) { _chon(i); Close(); }
        }
        protected override void OnMouseUp(MouseEventArgs e) { base.OnMouseUp(e); _keo = false; Capture = false; Invalidate(); }
        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            if (!CoCuon) return;
            _dau = Math.Max(0, Math.Min(_dau - Math.Sign(e.Delta) * 2, _ds.Count - _soHienThi));
            Invalidate();
        }
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            int n = _ds.Count;
            switch (keyData)
            {
                case Keys.Escape: Close(); return true;
                case Keys.Enter: if (_hover >= 0) _chon(_hover); Close(); return true;
                case Keys.Down: _hover = Math.Min(n - 1, _hover + 1); break;
                case Keys.Up: _hover = Math.Max(0, _hover - 1); break;
                case Keys.Home: _hover = 0; break;
                case Keys.End: _hover = n - 1; break;
                case Keys.PageDown: _hover = Math.Min(n - 1, _hover + _soHienThi); break;
                case Keys.PageUp: _hover = Math.Max(0, _hover - _soHienThi); break;
                default: return base.ProcessCmdKey(ref msg, keyData);
            }
            CuonDen(_hover);
            Invalidate();
            return true;
        }
        protected override void Dispose(bool disposing)
        {
            if (disposing) _fontDam.Dispose();
            base.Dispose(disposing);
        }
    }
}

// ════════════════════ Phần gộp từ Module_ChamKetNoi.cs (2026-11-30) ════════════════════
namespace PhanMemThiDua2026
{
    /// <summary>
    /// Chấm tròn trạng thái kết nối CSDL ở thanh trạng thái (tự vẽ bằng GDI+, không dùng ảnh):
    ///  - Còn kết nối: chấm tròn xanh lá nhấp nháy HIỆN rồi ẨN (chuyển mềm), có quầng sáng nhẹ khi hiện.
    ///  - Mất kết nối (chữ nhãn bắt đầu bằng "Mất kết nối"): chấm đỏ đứng yên.
    /// Vẽ lại TRÊN CÙNG 1 Bitmap rồi Invalidate nhãn => không gán Image mới mỗi nhịp, thanh trạng thái không bị layout lại.
    /// </summary>
    internal static class Module_ChamKetNoi
    {
        private const int ChuKyMs = 1200;   // 1 lần hiện + ẩn
        private static readonly ConditionalWeakTable<ToolStripStatusLabel, BoVe> _daGan = new();
        public static void GanCho(ToolStripStatusLabel? nhan)
        {
            if (nhan == null || _daGan.TryGetValue(nhan, out _)) return;
            try { _daGan.Add(nhan, new BoVe(nhan)); }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine("[ChamKetNoi] " + ex.Message); }
        }
        private sealed class BoVe
        {
            private static readonly Color XanhLa = Color.FromArgb(34, 197, 94);
            private static readonly Color XanhLaDam = Color.FromArgb(21, 128, 61);
            private static readonly Color Do = Color.FromArgb(239, 68, 68);
            private static readonly Color DoDam = Color.FromArgb(185, 28, 28);
            private readonly ToolStripStatusLabel _nhan;
            private readonly System.Windows.Forms.Timer _timer = new() { Interval = 50 };
            private readonly System.Diagnostics.Stopwatch _dongHo = System.Diagnostics.Stopwatch.StartNew();
            private Bitmap? _anh;
            private bool? _daVeMatKetNoi;   // đã vẽ khung tĩnh "mất kết nối" => khỏi vẽ lại
            public BoVe(ToolStripStatusLabel nhan)
            {
                _nhan = nhan;
                _nhan.ImageScaling = ToolStripItemImageScaling.None;   // giữ đúng điểm ảnh, không bị co giãn mờ
                _nhan.ImageAlign = ContentAlignment.MiddleLeft;
                _nhan.TextImageRelation = TextImageRelation.ImageBeforeText;
                TaoAnh();
                VeKhung();
                _timer.Tick += (s, e) => Nhip();
                _timer.Start();
                _nhan.Disposed += (s, e) => { _timer.Stop(); _timer.Dispose(); _anh?.Dispose(); _anh = null; };
            }
            private float HeSoDpi => Math.Max(1f, (_nhan.Owner?.DeviceDpi ?? 96) / 96f);
            private void TaoAnh()
            {
                int co = (int)Math.Round(16 * HeSoDpi);
                if (_anh != null && _anh.Width == co) return;
                var cu = _anh;
                _anh = new Bitmap(co, co, PixelFormat.Format32bppPArgb);
                _nhan.Image = _anh;   // gán 1 lần (hoặc khi đổi DPI) => chỉ lúc này mới layout lại
                cu?.Dispose();
            }
            private bool MatKetNoi => (_nhan.Text ?? "").StartsWith("Mất kết nối", StringComparison.Ordinal);
            private void Nhip()
            {
                try
                {
                    if (_nhan.IsDisposed || _nhan.Owner == null || _nhan.Owner.IsDisposed) { _timer.Stop(); return; }
                    if (!_nhan.Visible || !_nhan.Owner.Visible) return;
                    var f = _nhan.Owner.FindForm();
                    if (f != null && f.WindowState == FormWindowState.Minimized) return;   // thu nhỏ: khỏi vẽ
                    TaoAnh();
                    bool mat = MatKetNoi;
                    if (mat && _daVeMatKetNoi == true) return;   // chấm đỏ tĩnh đã vẽ rồi
                    VeKhung();
                    _nhan.Invalidate();
                }
                catch (Exception ex) { System.Diagnostics.Debug.WriteLine("[ChamKetNoi] " + ex.Message); }
            }
            private void VeKhung()
            {
                if (_anh == null) return;
                bool mat = MatKetNoi;
                _daVeMatKetNoi = mat;
                float t = (_dongHo.ElapsedMilliseconds % ChuKyMs) / (float)ChuKyMs;   // 0..1
                // Nhấp nháy HIỆN rồi ẨN: sáng rõ ~45% chu kỳ, tắt hẳn ~35%, chuyển mềm 2 đầu (10% mỗi đầu)
                float hien = mat ? 1f : DoHien(t);
                int co = _anh.Width;
                float tam = co / 2f;
                float rLoi = co * 0.30f;                     // bán kính chấm
                Color mau = mat ? Do : XanhLa;
                Color mauDam = mat ? DoDam : XanhLaDam;
                using var g = Graphics.FromImage(_anh);
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                g.Clear(Color.Transparent);
                if (hien <= 0.01f) return;                   // pha ẩn: để trống
                int A(int goc) => (int)Math.Round(goc * hien);
                // Quầng sáng mềm quanh chấm (chỉ khi đang kết nối)
                if (!mat)
                {
                    float rQuang = co / 2f - 0.5f;
                    using var quang = new GraphicsPath();
                    quang.AddEllipse(tam - rQuang, tam - rQuang, 2 * rQuang, 2 * rQuang);
                    using var brQ = new PathGradientBrush(quang)
                    {
                        CenterColor = Color.FromArgb(A(110), mau),
                        SurroundColors = new[] { Color.FromArgb(0, mau) }
                    };
                    g.FillPath(brQ, quang);
                }
                // Chấm tròn: đổ màu, đốm sáng góc trên-trái cho có khối, viền đậm
                var vung = new RectangleF(tam - rLoi, tam - rLoi, 2 * rLoi, 2 * rLoi);
                using (var duong = new GraphicsPath())
                {
                    duong.AddEllipse(vung);
                    using var br = new PathGradientBrush(duong)
                    {
                        CenterPoint = new PointF(tam - rLoi * 0.3f, tam - rLoi * 0.3f),
                        CenterColor = Color.FromArgb(A(255), Pha(mau, Color.White, 0.45f)),
                        SurroundColors = new[] { Color.FromArgb(A(255), Pha(mauDam, mau, 0.6f)) }
                    };
                    g.FillPath(br, duong);
                }
                using (var vien = new Pen(Color.FromArgb(A(210), mauDam), Math.Max(1f, co / 20f)))
                    g.DrawEllipse(vien, vung);
            }
            // Độ hiện 0..1 theo vị trí trong chu kỳ: lên mềm -> sáng -> xuống mềm -> tắt
            private static float DoHien(float t)
            {
                float x;
                if (t < 0.10f) x = t / 0.10f;
                else if (t < 0.55f) x = 1f;
                else if (t < 0.65f) x = 1f - (t - 0.55f) / 0.10f;
                else x = 0f;
                return x * x * (3f - 2f * x);                // smoothstep cho mượt
            }
            private static Color Pha(Color a, Color b, float t)
            {
                t = Math.Clamp(t, 0f, 1f);
                return Color.FromArgb(
                    (int)Math.Round(a.R + (b.R - a.R) * t),
                    (int)Math.Round(a.G + (b.G - a.G) * t),
                    (int)Math.Round(a.B + (b.B - a.B) * t));
            }
        }
    }
}

// ════════════════════ Phần gộp từ Module_BieuDoTronTrangChu.cs (2026-11-30) ════════════════════
namespace PhanMemThiDua2026
{
    internal static class Module_BieuDoTronTrangChu
    {
        /// <summary>
        /// Cập nhật lại biểu đồ tròn trên Form1_6_HeThong_TrangChu (Trang chủ).
        /// Có thể gọi từ bất kỳ Form nào sau khi dữ liệu thay đổi.
        /// </summary>
        public static async Task CapNhatBieuDoTrangChuAsync()
        {
            var frm4 = Application.OpenForms
                                  .OfType<Form1_6_HeThong_TrangChu>()
                                  .FirstOrDefault();
            if (frm4 == null || frm4.IsDisposed)
                return;
            await frm4.RefreshPieChartAsync();
        }
    }
}

// ════════════════════ Phần gộp từ Module_Welcome.cs (2026-12-09) ════════════════════
namespace PhanMemThiDua2026
{
    //TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026
    public static class Module_Welcome
    {
        //"Dấu vân tay môi trường" (GenerateCurrentFingerprint)
        private static string? Csdl2Path
        {
            get
            {
                try
                {
                    string path = Module_DanduongGPS.DuongDanCSDL2;
                    if (string.IsNullOrWhiteSpace(path)) return null;
                    return path;
                }
                catch
                {
                    return null;
                }
            }
        }
        // 1. TẠO DẤU VÂN TAY "TÀNG HÌNH" - HIỆU SUẤT CAO, AN TOÀN AV      
        private static string GenerateCurrentFingerprint()
        {
            try
            {
                // Lấy tên tài khoản hiện tại trong RAM phần mềm
                string taiKhoan = Module_TaiKhoan.TenTaiKhoan_RAM ?? "SYSTEM";
                // Lấy tên máy tính
                string tenMay = Environment.MachineName ?? "UNKNOWN_PC";
                // Lấy tên người dùng Windows (Đổi User Windows cũng tính là người mới)
                string userWindows = Environment.UserName ?? "UNKNOWN_USER";
                // Lấy số định danh thư mục Windows (Đảm bảo tính duy nhất của hệ điều hành)
                string winDir = Environment.GetFolderPath(Environment.SpecialFolder.Windows);
                long dirTicks = 0;
                if (Directory.Exists(winDir))
                {
                    dirTicks = new DirectoryInfo(winDir).CreationTimeUtc.Ticks;
                }
                // Gộp tất cả thành một chuỗi đặc trưng môi trường
                string rawData = $"{taiKhoan}|{tenMay}|{userWindows}|{dirTicks}";
                // Băm SHA-256 để tạo chuỗi bảo mật 64 ký tự (Antivirus hoàn toàn không soi hành vi này)
                return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(rawData)));
            }
            catch
            {
                // Nếu lỗi, trả về một chuỗi ngẫu nhiên cố định để không làm sập phần mềm
                return "FAILSAFE_FINGERPRINT_2026";
            }
        }     
        // 2. KHỞI TẠO BẢNG DỮ LIỆU
        public static void KhoiTaoBangWelcome()
        {
            string? dbPath = Csdl2Path;
            if (string.IsNullOrEmpty(dbPath) || !File.Exists(dbPath)) return;
            try
            {
                using var conn = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(dbPath));
                conn.Open();
                using var cmd = conn.CreateCommand();
                cmd.CommandText = @"
                    CREATE TABLE IF NOT EXISTS Welcome (
                        ID INTEGER PRIMARY KEY,
                        TrangThai TEXT
                    );";
                cmd.ExecuteNonQuery();
                // Đảm bảo dòng ID = 1 luôn tồn tại
                cmd.CommandText = "SELECT COUNT(*) FROM Welcome WHERE ID = 1;";
                long count = (long)cmd.ExecuteScalar()!;
                if (count == 0)
                {
                    cmd.CommandText = "INSERT INTO Welcome (ID, TrangThai) VALUES (1, @val);";
                    cmd.Parameters.AddWithValue("@val", "FIRST_RUN_BLANK");
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("KhoiTaoBangWelcome lỗi: " + ex.Message);
            }
        }
        // 3. ĐỌC DẤU VÂN TAY CŨ TỪ CSDL 
        private static string GetSavedFingerprintFromDB()
        {
            string? dbPath = Csdl2Path;
            if (string.IsNullOrEmpty(dbPath) || !File.Exists(dbPath)) return string.Empty;
            try
            {
                using var conn = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(dbPath));
                conn.Open();
                using var cmd = conn.CreateCommand();
                cmd.CommandText = "SELECT TrangThai FROM Welcome WHERE ID = 1 LIMIT 1;";
                object? result = cmd.ExecuteScalar();
                if (result == null || result == DBNull.Value)
                    return string.Empty;
                return result.ToString()!.Trim();
            }
            catch (Exception ex)
            {
                Debug.WriteLine("GetSavedFingerprintFromDB lỗi: " + ex.Message);
                return string.Empty;
            }
        }      
        // 4. LƯU DẤU VÂN TAY MỚI VÀO CSDL  
        public static void SaveFingerprintAfterShow()
        {
            string? dbPath = Csdl2Path;
            if (string.IsNullOrEmpty(dbPath) || !File.Exists(dbPath)) return;
            try
            {
                string newFingerprint = GenerateCurrentFingerprint();
                using var conn = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(dbPath));
                conn.Open();
                using var cmd = conn.CreateCommand();
                cmd.CommandText = "UPDATE Welcome SET TrangThai = @val WHERE ID = 1;";
                cmd.Parameters.AddWithValue("@val", newFingerprint);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Debug.WriteLine("SaveFingerprintAfterShow lỗi: " + ex.Message);
            }
        }   
        // 5. BỘ NÃO ĐIỀU KHIỂN - GỌI KHI KHỞI ĐỘNG PHẦN MỀM    
        public static void ShowWelcomeIfNeeded()
        {
            // Kiểm tra đường dẫn CSDL trước khi làm việc
            if (string.IsNullOrEmpty(Csdl2Path) || !File.Exists(Csdl2Path)) return;
            try
            {
                // Bước 1: Đảm bảo cấu trúc bảng ổn định
                KhoiTaoBangWelcome();
                // Bước 2: Lấy vân tay cũ và vân tay hiện tại để so sánh
                string savedPrint = GetSavedFingerprintFromDB();
                string currentPrint = GenerateCurrentFingerprint();
                // Bước 3: Nếu phát hiện đổi người hoặc đổi máy (vân tay khác nhau)
                if (savedPrint != currentPrint)
                {
                    // Chạy Form hiển thị giới thiệu của bạn
                    using var frm = new FormWelcome();
                    // ShowDialog ép người dùng đọc xong, nếu họ đóng Form thành công
                    if (frm.ShowDialog() == DialogResult.OK || frm.DialogResult == DialogResult.Cancel)
                    {
                        // Ghi dấu vân tay mới xuống làm mốc chặn cho lần sau
                        SaveFingerprintAfterShow();
                    }
                }
            }
            catch (Exception ex)
            {
                // Bẫy lỗi Fail-Safe tuyệt đối: Có lỗi xảy ra thì bỏ qua Welcome để người dùng vào thẳng phần mềm làm việc
                Debug.WriteLine("ShowWelcomeIfNeeded lỗi: " + ex.Message);
            }
        }
    }
}
