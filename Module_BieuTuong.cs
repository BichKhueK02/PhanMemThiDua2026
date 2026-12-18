// TÓM TẮT MODULE Module_BieuTuong (tự sinh bằng công cụ quét Roslyn E:\25. TomTatModule, không sửa tay, chạy lại công cụ để cập nhật)
// Khai báo: Module_BieuTuongNut (static class), Module_DanhSachBieuTuongNut (static class), Module_BieuTuongMenu (static class), Module_IconLuoi (static class), Module_BieuTuongTabDuLieu (static class)
// Được dùng ở 72 tệp: 62 form, 10 module.
//    Các form gọi: Form1_2_HeThong_DangKyTaiKhoan, Form1_3_HeThong_QuenMatKhau, Form1_4_HeThong_XacMinhAdmin, Form1_5_HeThong_KhungChinh,
//       Form1_6_HeThong_TrangChu, Form1_7_HeThong_ThongTinNguoiDung, Form1_8_HeThong_TaiKhoanDaDangKy, Form1_9_HeThong_NhatKy, Form2_1_PhanLoai_Vo,
//       Form2_2_PhanLoai_DanhSach, Form2_3_PhanLoai_NhapCBCS, Form2_5_PhanLoai_LamMoiKetQua, Form2_6_PhanLoai_XuatSangThongKe,
//       Form2_7_PhanLoai_KiemTraTyLe, Form2_8_PhanLoai_PhanTichQuanSo, Form2_9_PhanLoai_TrungTen, Form2_10_PhanLoai_CBCSTrongDienQuanLy,
//       Form2_11_PhanLoai_TraCuuThiDuaGanDay, Form3_1_ThiDua_Vo, Form3_2_ThiDua_CaNhan, Form3_3_ThiDua_TapThe, Form3_4_ThiDua_CaNhanNamCu,
//       Form3_5_ThiDua_TapTheNamCu, Form3_6_ThiDua_XemTapTheNamCu, Form3_7_ThiDua_HoSoCBCS, Form3_8_ThiDua_KetQuaTuan,
//       Form3_9_ThiDua_TinhPhanLoaiThang, Form3_10_ThiDua_XuatExcelTinhToan, Form3_11_ThiDua_XoaDuLieuThang, Form3_12_ThiDua_XoaThongKeNangCao,
//       Form3_13_ThiDua_DongBoNamTruoc, Form3_14_ThiDua_QuanLyQuyetDinh, Form3_15_ThiDua_NapQuyetDinh, Form4_1_KhenThuong_Vo,
//       Form4_2_KhenThuong_CaNhan, Form4_3_KhenThuong_TapThe, Form4_4_KhenThuong_CaNhanNamCu, Form4_5_KhenThuong_TapTheNamCu,
//       Form4_6_KhenThuong_ChiTiet, Form5_1_BaNhat_Vo, Form5_2_BaNhat_QuanLy, Form5_3_BaNhat_SoVang, Form5_4_BaNhat_TomTatThanhTich,
//       Form6_1_CaiDat_TrangChinh, Form6_2_CaiDat_DanhSachDonVi, Form6_3_CaiDat_DonViTrucThuoc, Form6_5_CaiDat_ChiHuyKyDuyet,
//       Form6_6_CaiDat_TinhThanhPho, Form6_7_CaiDat_LichXet, Form6_8_CaiDat_TyLeQuyDinhE29, Form6_9_CaiDat_TyLeBanChiHuy, Form6_10_CaiDat_TyLeBaNhat,
//       Form6_11_CaiDat_TyLeXetThiDuaNam, Form6_12_CaiDat_BoQuaCanhBaoTyLe, Form6_13_CaiDat_PhienBanVaLienHe, Form6_14_CaiDat_GoCaiDat,
//       Form7_1_CongCu_SucKhoeCSDL, Form7_2_CongCu_CauHinhCSDL, Form7_3_CongCu_ChuyenGiaoDuLieu, Form7_4_CongCu_XuatTepPdf,
//       Form7_7_CongCu_XemTruocKhiIn, FormWelcome
//    Các module gọi: Module_DatabaseBackup, Module_GiaoDien_1_1_HeThong_DangNhap, Module_GiaoDien_1_9_HeThong_NhatKy,
//       Module_GiaoDien_2_2_PhanLoai_DanhSach, Module_GiaoDien_2_10_PhanLoai_CBCSTrongDienQuanLy, Module_GiaoDien_3_9_ThiDua_TinhPhanLoaiThang,
//       Module_GiaoDien_7_4_CongCu_XuatTepPdf, Module_GoiY, Module_KieuIcon, Module_Sidebar
//    (Module dùng rộng: mỗi mục dưới đây chỉ ghi tên tệp gọi; tìm hàm gọi cụ thể bằng Find All References / Shift+F12.)
// 1. Kiểu enum Loai được dùng ở 10 tệp: Form1_6_HeThong_TrangChu, Form1_8_HeThong_TaiKhoanDaDangKy, Form1_9_HeThong_NhatKy, Form2_2_PhanLoai_DanhSach,
//       Form2_10_PhanLoai_CBCSTrongDienQuanLy, Form3_9_ThiDua_TinhPhanLoaiThang, Form4_2_KhenThuong_CaNhan, Form4_4_KhenThuong_CaNhanNamCu,
//       Form5_2_BaNhat_QuanLy, Form7_1_CongCu_SucKhoeCSDL
// 2. Giá trị Loai.CSDL được dùng ở 2 tệp: Form1_9_HeThong_NhatKy, Form7_1_CongCu_SucKhoeCSDL
// 3. Giá trị Loai.CanhBao được dùng ở 1 tệp: Form1_9_HeThong_NhatKy
// 4. Giá trị Loai.ChuaDat được dùng ở 2 tệp: Form1_6_HeThong_TrangChu, Form7_1_CongCu_SucKhoeCSDL
// 5. Giá trị Loai.DangNhap được dùng ở 1 tệp: Form1_9_HeThong_NhatKy
// 6. Giá trị Loai.Dat được dùng ở 2 tệp: Form1_6_HeThong_TrangChu, Form7_1_CongCu_SucKhoeCSDL
// 7. Giá trị Loai.KhenThuong được dùng ở 3 tệp: Form2_10_PhanLoai_CBCSTrongDienQuanLy, Form4_2_KhenThuong_CaNhan, Form4_4_KhenThuong_CaNhanNamCu
// 8. Giá trị Loai.Luu được dùng ở 1 tệp: Form1_9_HeThong_NhatKy
// 9. Giá trị Loai.MacDinh được dùng ở 2 tệp: Form1_8_HeThong_TaiKhoanDaDangKy, Form1_9_HeThong_NhatKy
// 10. Giá trị Loai.NguoiDangDung được dùng ở 1 tệp: Form1_8_HeThong_TaiKhoanDaDangKy
// 11. Giá trị Loai.NguoiDung được dùng ở 1 tệp: Form1_8_HeThong_TaiKhoanDaDangKy
// 12. Giá trị Loai.Sao được dùng ở 3 tệp: Form2_2_PhanLoai_DanhSach, Form3_9_ThiDua_TinhPhanLoaiThang, Form5_2_BaNhat_QuanLy
// 13. Giá trị Loai.TroGiup được dùng ở 1 tệp: Form1_9_HeThong_NhatKy
// 14. Giá trị Loai.Xoa được dùng ở 1 tệp: Form1_9_HeThong_NhatKy
// 15. Giá trị Loai.Xuat được dùng ở 1 tệp: Form1_9_HeThong_NhatKy
// 16. Hàm Module_BieuTuongMenu.DatDangChon được gọi ở 1 tệp: Module_Sidebar
// 17. Hàm Module_BieuTuongMenu.DoiCapAnh được gọi ở 1 tệp: Module_KieuIcon
// 18. Hàm Module_BieuTuongMenu.GanBieuTuongChungThu được gọi ở 2 tệp: Form1_5_HeThong_KhungChinh, Module_Sidebar
// 19. Hàm Module_BieuTuongMenu.GanBieuTuongVe được gọi ở 1 tệp: Module_Sidebar
// 20. Hàm Module_BieuTuongMenu.GanBieuTuongVeCoDien được gọi ở 1 tệp: Form1_5_HeThong_KhungChinh
// 21. Hàm Module_BieuTuongMenu.LoaiCuaNut được gọi ở 1 tệp: Module_Sidebar
// 22. Hàm Module_BieuTuongMenu.MauRieng được gọi ở 1 tệp: Module_Sidebar
// 23. Hàm Module_BieuTuongMenu.Ve được gọi ở 1 tệp: Module_GiaoDien_1_1_HeThong_DangNhap
// 24. Hàm Module_BieuTuongMenu.VeChungThu được gọi ở 1 tệp: Module_DatabaseBackup
// 25. Hàm Module_BieuTuongNut.ApDung được gọi ở 56 tệp: Form1_2_HeThong_DangKyTaiKhoan, Form1_3_HeThong_QuenMatKhau, Form1_4_HeThong_XacMinhAdmin,
//       Form1_6_HeThong_TrangChu, Form1_7_HeThong_ThongTinNguoiDung, Form1_8_HeThong_TaiKhoanDaDangKy, Form1_9_HeThong_NhatKy,
//       Form2_2_PhanLoai_DanhSach, Form2_3_PhanLoai_NhapCBCS, Form2_5_PhanLoai_LamMoiKetQua, Form2_6_PhanLoai_XuatSangThongKe,
//       Form2_7_PhanLoai_KiemTraTyLe, Form2_8_PhanLoai_PhanTichQuanSo, Form2_10_PhanLoai_CBCSTrongDienQuanLy, Form2_11_PhanLoai_TraCuuThiDuaGanDay,
//       Form3_1_ThiDua_Vo, Form3_2_ThiDua_CaNhan, Form3_3_ThiDua_TapThe, Form3_4_ThiDua_CaNhanNamCu, Form3_5_ThiDua_TapTheNamCu,
//       Form3_6_ThiDua_XemTapTheNamCu, Form3_7_ThiDua_HoSoCBCS, Form3_8_ThiDua_KetQuaTuan, Form3_9_ThiDua_TinhPhanLoaiThang,
//       Form3_10_ThiDua_XuatExcelTinhToan, Form3_11_ThiDua_XoaDuLieuThang, Form3_12_ThiDua_XoaThongKeNangCao, Form3_13_ThiDua_DongBoNamTruoc,
//       Form4_1_KhenThuong_Vo, Form4_2_KhenThuong_CaNhan, Form4_3_KhenThuong_TapThe, Form4_4_KhenThuong_CaNhanNamCu, Form4_5_KhenThuong_TapTheNamCu,
//       Form4_6_KhenThuong_ChiTiet, Form5_1_BaNhat_Vo, Form5_2_BaNhat_QuanLy, Form5_3_BaNhat_SoVang, Form5_4_BaNhat_TomTatThanhTich,
//       Form6_1_CaiDat_TrangChinh, Form6_2_CaiDat_DanhSachDonVi, Form6_3_CaiDat_DonViTrucThuoc, Form6_5_CaiDat_ChiHuyKyDuyet,
//       Form6_6_CaiDat_TinhThanhPho, Form6_7_CaiDat_LichXet, Form6_8_CaiDat_TyLeQuyDinhE29, Form6_9_CaiDat_TyLeBanChiHuy, Form6_10_CaiDat_TyLeBaNhat,
//       Form6_11_CaiDat_TyLeXetThiDuaNam, Form6_12_CaiDat_BoQuaCanhBaoTyLe, Form6_13_CaiDat_PhienBanVaLienHe, Form6_14_CaiDat_GoCaiDat,
//       Form7_1_CongCu_SucKhoeCSDL, Form7_2_CongCu_CauHinhCSDL, Form7_3_CongCu_ChuyenGiaoDuLieu, Form7_4_CongCu_XuatTepPdf, FormWelcome
// 26. Hàm Module_BieuTuongNut.GanBieuTuongChoMucThem được gọi ở 6 tệp: Form2_2_PhanLoai_DanhSach, Form2_9_PhanLoai_TrungTen,
//       Form3_4_ThiDua_CaNhanNamCu, Form3_5_ThiDua_TapTheNamCu, Form4_2_KhenThuong_CaNhan, Form4_3_KhenThuong_TapThe
// 27. Hàm Module_BieuTuongNut.GanBieuTuongChoNutThem được gọi ở 1 tệp: Module_GiaoDien_1_9_HeThong_NhatKy
// 28. Hàm Module_BieuTuongNut.IconForm được gọi ở 2 tệp: Form3_8_ThiDua_KetQuaTuan, Form6_7_CaiDat_LichXet
// 29. Hàm Module_BieuTuongNut.LoaiChoGoiY được gọi ở 1 tệp: Module_GoiY
// 30. Hàm Module_BieuTuongNut.MauCua được gọi ở 1 tệp: Module_GoiY
// 31. Hàm Module_BieuTuongNut.TuCoGianBieuTuong được gọi ở 3 tệp: Form1_6_HeThong_TrangChu, Form5_3_BaNhat_SoVang,
//       Module_GiaoDien_2_2_PhanLoai_DanhSach
// 32. Hàm Module_BieuTuongNut.VeBieuTuong được gọi ở 10 tệp: Form1_5_HeThong_KhungChinh, Form1_6_HeThong_TrangChu, Form2_9_PhanLoai_TrungTen,
//       Form3_14_ThiDua_QuanLyQuyetDinh, Form3_15_ThiDua_NapQuyetDinh, Form7_4_CongCu_XuatTepPdf, Form7_7_CongCu_XemTruocKhiIn,
//       Module_GiaoDien_2_10_PhanLoai_CBCSTrongDienQuanLy, Module_GiaoDien_7_4_CongCu_XuatTepPdf, Module_GoiY
// 33. Hàm Module_BieuTuongNut.VeLaiTheoChu được gọi ở 2 tệp: Form3_7_ThiDua_HoSoCBCS, Form3_8_ThiDua_KetQuaTuan
// 34. Hàm Module_BieuTuongNut.VeMinhHoa được gọi ở 1 tệp: Module_GiaoDien_3_9_ThiDua_TinhPhanLoaiThang
// 35. Hàm Module_BieuTuongNut.XoaBoDemBieuTuongForm được gọi ở 1 tệp: Module_KieuIcon
// 36. Hàm Module_BieuTuongTabDuLieu.VeCoDo được gọi ở 1 tệp: Form2_1_PhanLoai_Vo
// 37. Hàm Module_BieuTuongTabDuLieu.VeCuonSach được gọi ở 2 tệp: Form3_1_ThiDua_Vo, Form5_1_BaNhat_Vo
// 38. Hàm Module_BieuTuongTabDuLieu.VeSaoVang được gọi ở 2 tệp: Form2_1_PhanLoai_Vo, Form5_1_BaNhat_Vo
// 39. Hàm Module_IconLuoi.BanSao được gọi ở 1 tệp: Form7_1_CongCu_SucKhoeCSDL
// 40. Hàm Module_IconLuoi.CoTheoDpi được gọi ở 10 tệp: Form1_6_HeThong_TrangChu, Form1_8_HeThong_TaiKhoanDaDangKy, Form1_9_HeThong_NhatKy,
//       Form2_2_PhanLoai_DanhSach, Form2_10_PhanLoai_CBCSTrongDienQuanLy, Form3_9_ThiDua_TinhPhanLoaiThang, Form4_2_KhenThuong_CaNhan,
//       Form4_4_KhenThuong_CaNhanNamCu, Form5_2_BaNhat_QuanLy, Form7_1_CongCu_SucKhoeCSDL
// 41. Hằng Module_IconLuoi.PhanNenO được dùng ở 6 tệp: Form1_6_HeThong_TrangChu, Form2_2_PhanLoai_DanhSach, Form4_2_KhenThuong_CaNhan,
//       Form4_4_KhenThuong_CaNhanNamCu, Form5_2_BaNhat_QuanLy, Form7_1_CongCu_SucKhoeCSDL
// 42. Hàm Module_IconLuoi.VeTrongO được gọi ở 10 tệp: Form1_6_HeThong_TrangChu, Form1_8_HeThong_TaiKhoanDaDangKy, Form1_9_HeThong_NhatKy,
//       Form2_2_PhanLoai_DanhSach, Form2_10_PhanLoai_CBCSTrongDienQuanLy, Form3_9_ThiDua_TinhPhanLoaiThang, Form4_2_KhenThuong_CaNhan,
//       Form4_4_KhenThuong_CaNhanNamCu, Form5_2_BaNhat_QuanLy, Form7_1_CongCu_SucKhoeCSDL
// HẾT TÓM TẮT MODULE Module_BieuTuong
// Tệp gộp (2026-11-30) từ 4 module: Module_BieuTuongNut, Module_DanhSachBieuTuongNut, Module_BieuTuongMenu, Module_IconLuoi. Mỗi phần sau phần đầu bắt đầu bằng dòng "═══ Phần gộp từ ...".
using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;
using System.Reflection;
using System.Text;
using Krypton.Toolkit;
using System.Runtime.CompilerServices;
using System.Collections.Concurrent;
using static PhanMemThiDua2026.Module_HinhVe;
namespace PhanMemThiDua2026
{
    /// <summary>
    /// Biểu tượng NÚT của mọi form (KryptonButton, mục menu, nhãn thanh trạng thái) — gọi 1 dòng ngay sau InitializeComponent():
    ///     Module_BieuTuongNut.ApDung(this);
    /// Ảnh chèn cũ đã bỏ khỏi Designer/.resx VÀ khỏi exe; danh sách control có biểu tượng nằm ở Module_DanhSachBieuTuongNut.
    /// Cả 2 kiểu giao diện đều VẼ biểu tượng bằng GDI+ (nét mảnh, có màu theo chức năng), chọn theo chữ / tên của nút
    /// (Lưu, Xóa, Xuất, Nhập, Làm mới, Tìm kiếm...). Nút nền đậm => biểu tượng trắng (xét lại lúc Load khi đã có màu nền).
    ///  - "Cổ điển" khác "Hiện đại" duy nhất ở chỗ: KHÔNG thêm biểu tượng cho nút vốn không có ảnh (giữ bố cục cổ điển).
    /// PictureBox: hình minh họa vẽ (BangHinh); riêng ảnh "GOC" (ảnh đại diện mặc định Form1_2_HeThong_DangKyTaiKhoan) vẫn nhúng vì được lưu vào CSDL.
    /// Mọi lỗi đều bỏ qua: nút chỉ mất biểu tượng, chức năng không đổi.
    /// </summary>
    internal static class Module_BieuTuongNut
    {
        private const string TienTo = "CoDien.";
        private static Dictionary<string, List<(string Control, string TaiNguyen)>>? _theoLop;
        private static readonly Lock _khoa = new();
        private const BindingFlags BF = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
        // Form có module giao diện web đặt kích thước bằng px cố định, KHÔNG tự nhân DPI => Module_TyLeDpi hiệu chỉnh lúc Load
        private static readonly HashSet<string> FormCanHieuChinhDpi = new(StringComparer.Ordinal)
        {
            "Form1_9_HeThong_NhatKy", "Form3_2_ThiDua_CaNhan", "Form6_2_CaiDat_DanhSachDonVi", "Form6_4_CaiDat_DanhSachChucVu", "Form4_2_KhenThuong_CaNhan",
            "Form5_2_BaNhat_QuanLy", "Form5_3_BaNhat_SoVang", "Form6_3_CaiDat_DonViTrucThuoc", "Form6_6_CaiDat_TinhThanhPho",
            // 17/12: module đặt hàng/cột/nút/lưới/ClientSize/MaximumSize nhãn bằng px 100%, không tự nhân DPI, gọi SAU Module_BieuTuongNut
            "Form1_8_HeThong_TaiKhoanDaDangKy", "Form2_6_PhanLoai_XuatSangThongKe", "Form6_11_CaiDat_TyLeXetThiDuaNam",
            "Form7_1_CongCu_SucKhoeCSDL", "Form7_3_CongCu_ChuyenGiaoDuLieu"
            // Form3_5_ThiDua_TapTheNamCu (11/12): bố cục dùng chung Module_GiaoDien_3_3 đã tự nhân DPI => không hiệu chỉnh thêm
        };
        // Trang đã tự gọi Module_BoCucThichUng.CuonKhiQuaNho trong module giao diện riêng => không gắn thêm cuộn tự động
        private static readonly HashSet<string> TrangTuLoCuon = new(StringComparer.Ordinal)
        {
            "Form1_6_HeThong_TrangChu", "Form1_9_HeThong_NhatKy", "Form2_2_PhanLoai_DanhSach", "Form3_2_ThiDua_CaNhan",
            "Form4_2_KhenThuong_CaNhan", "Form6_1_CaiDat_TrangChinh"
        };
        // Nhãn "Tổng cộng / Tổng quân số" ở thanh trạng thái cuối form: biểu tượng hình người
        private static readonly HashSet<string> NhanQuanSo = new(StringComparer.Ordinal)
        {
            "Form2_2_PhanLoai_DanhSach.toolStripStatusLabel1", "Form3_2_ThiDua_CaNhan.toolStripStatusLabel1",
            "Form4_2_KhenThuong_CaNhan.toolStripStatusLabel1", "Form4_4_KhenThuong_CaNhanNamCu.toolStripStatusLabel1", "Form5_2_BaNhat_QuanLy.toolStripStatusLabel1",
            "Form5_3_BaNhat_SoVang.toolStripStatusLabel1_ThongBao"
        };
        public static void ApDung(Form f)
        {
            try
            {
                Module_KieuIcon.GhiNhoForm(f);
                // Trước mọi việc khác: lề ô nhập Krypton bị WinForms nhân lặp ở tỷ lệ 125/150% => đặt lại đúng 1 lần co giãn
                try { Module_BoCucThichUng.SuaLeNhanLapONhap(f); }
                catch (Exception ex) { Debug.WriteLine("[BieuTuongNut] lề ô nhập " + f.GetType().Name + ": " + ex.Message); }
                Module_ComboNhanh.ApDung(f);
                string lop = f.GetType().Name;
                Module_LuoiTuDanCot.GanChoForm(f);   // cột tên đơn vị/tập thể tự dãn + dòng dài xuống dòng, không bị cắt (mọi trang, kể cả trang tự lo cuộn)
                // Cửa sổ lớn hơn màn hình => thu cỡ + cuộn; trang nhúng có bảng bị ép thấp => cuộn dọc (trang tự lo phần cuộn thì bỏ qua)
                if (!TrangTuLoCuon.Contains(lop)) Module_BoCucThichUng.TuDongThichUng(f);
                // Chụp kích thước NGAY sau InitializeComponent (đã được Windows co giãn theo DPI) - trước khi module giao diện đặt lại
                var chupDpi = FormCanHieuChinhDpi.Contains(lop) ? Module_TyLeDpi.Chup(f) : null;
                bool coDien;
                try { coDien = Module_KieuGiaoDien.LaCoDien(Module_KieuGiaoDien.DangApDung ?? Module_KieuGiaoDien.DocChiDoc()); }
                catch { coDien = false; }
                float k = Math.Max(1f, f.DeviceDpi / 96f);
                var daXuLy = new HashSet<object>(ReferenceEqualityComparer.Instance);
                var nutCanXetLai = new List<(KryptonButton Nut, string Loai)>();
                foreach (var (ten, taiNguyen) in DanhSachCua(lop))
                {
                    try
                    {
                        object? o = f.GetType().GetField(ten, BF)?.GetValue(f);
                        if (o == null) continue;
                        daXuLy.Add(o);
                        if (o is PictureBox pb)
                        {
                            if (BangHinh.TryGetValue(lop + "." + ten, out var lh) && lh == "GOC")
                            {
                                var goc = NapAnh(taiNguyen);   // ảnh có ý nghĩa dữ liệu (lưu vào CSDL): dùng ảnh gốc nhúng
                                if (goc != null) pb.Image = goc;
                            }
                            else GanHinhMinhHoa(pb, lop, ten);
                            continue;
                        }
                        string loai = NhanQuanSo.Contains(lop + "." + ten) ? "QuanSo" : ChonLoai(o, ten);
                        GanAnh(o, VeBieuTuong(loai, CoAnh(o, k), MauCua(loai)));
                        if (o is KryptonButton kb) nutCanXetLai.Add((kb, loai));
                    }
                    catch (Exception ex) { Debug.WriteLine("[BieuTuongNut] " + lop + "." + ten + ": " + ex.Message); }
                }
                // Lúc Load (module giao diện web đã tô màu + đặt kích thước, bố cục đã có kích thước thật):
                //  1) hiệu chỉnh DPI cho các giá trị px cố định; 2) Hiện đại: thêm biểu tượng cho nút chưa có ảnh (nếu đủ chỗ);
                //  3) nút nền đậm => biểu tượng trắng; biểu tượng co theo chiều cao nút thật.
                void KhiLoad(object? s, EventArgs e)
                {
                    f.Load -= KhiLoad;
                    try { if (chupDpi != null) Module_TyLeDpi.HieuChinh(f, chupDpi); }
                    catch (Exception ex) { Debug.WriteLine("[BieuTuongNut] DPI " + lop + ": " + ex.Message); }
                    if (!coDien)   // Cổ điển: giữ bố cục cũ, không thêm biểu tượng cho nút vốn không có ảnh
                    {
                        try { ThemBieuTuongChoNutChuaCo(f, daXuLy, nutCanXetLai, k); }
                        catch (Exception ex) { Debug.WriteLine("[BieuTuongNut] thêm " + lop + ": " + ex.Message); }
                    }
                    foreach (var (nut, loai) in nutCanXetLai)
                    {
                        try
                        {
                            if (nut.IsDisposed) continue;
                            GanAnh(nut, VeBieuTuong(loai, CoAnh(nut, k), LaNenDam(nut) ? Color.White : MauCua(loai)));
                        }
                        catch { }
                    }
                }
                f.Load += KhiLoad;
            }
            catch (Exception ex) { Debug.WriteLine("[BieuTuongNut] " + ex.Message); }
        }
        /// <summary>Gắn biểu tượng VẼ cho nút do CODE tạo thêm lúc chạy, theo chữ của nút (vd "Hướng dẫn" => dấu hỏi).</summary>
        public static void GanBieuTuongChoNutThem(KryptonButton b, int coPx)
        {
            try
            {
                string loai = ChonLoai(b, "");
                b.Values.Image = VeBieuTuong(loai, coPx, MauCua(loai));
            }
            catch (Exception ex) { Debug.WriteLine("[BieuTuongNut] nút thêm " + b?.Name + ": " + ex.Message); }
        }
        /// <summary>
        /// Biểu tượng tự co giãn theo chiều cao THẬT của nút: mỗi khi nút đổi cỡ (hoặc bật lại sau khi code tạm bỏ/trả ảnh)
        /// thì VẼ LẠI đúng số pixel cần, không phóng/thu ảnh bitmap => hình không bao giờ bị bể/nhòe.
        /// Gọi sau ApDung (loại biểu tượng xác định theo chữ hiện tại của nút).
        /// </summary>
        /// <summary>
        /// Nút đổi chữ lúc chạy (vd Form3_8_ThiDua_KetQuaTuan: "Cập nhật" <-> "Đóng") => vẽ lại biểu tượng theo CHỮ HIỆN TẠI
        /// (không xét tên control, vì tên vẫn là "..._CapNhat").
        /// </summary>
        public static void VeLaiTheoChu(KryptonButton b)
        {
            try
            {
                if (b == null || b.IsDisposed) return;
                string loai = ChonLoai(b, "");
                int co = CoAnh(b, Math.Max(1f, b.DeviceDpi / 96f));
                b.Values.Image = VeBieuTuong(loai, co, LaNenDam(b) ? Color.White : MauCua(loai));
            }
            catch (Exception ex) { Debug.WriteLine("[BieuTuongNut] vẽ lại " + b?.Name + ": " + ex.Message); }
        }
        public static void TuCoGianBieuTuong(KryptonButton b)
        {
            try
            {
                string loai = ChonLoai(b, b.Name);
                void VeLai(object? s, EventArgs e)
                {
                    try
                    {
                        var anh = b.Values.Image;
                        if (b.IsDisposed || anh == null || b.Height <= 0) return;   // đang tạm bỏ ảnh (vd "Đang lưu...") => để nguyên
                        int co = CoAnh(b, Math.Max(1f, b.DeviceDpi / 96f));
                        if (anh.Width == co && anh.Height == co) return;
                        b.Values.Image = VeBieuTuong(loai, co, LaNenDam(b) ? Color.White : MauCua(loai));
                    }
                    catch (Exception ex) { Debug.WriteLine("[BieuTuongNut] co giãn " + b.Name + ": " + ex.Message); }
                }
                b.SizeChanged += VeLai;
                b.EnabledChanged += VeLai;
                VeLai(b, EventArgs.Empty);
            }
            catch (Exception ex) { Debug.WriteLine("[BieuTuongNut] co giãn " + b?.Name + ": " + ex.Message); }
        }
        /// <summary>
        /// Gắn biểu tượng VẼ cho mục menu do CODE tạo thêm lúc chạy (cả 2 kiểu giao diện), theo chữ của mục
        /// (vd "Làm mới" => mũi tên vòng).
        /// </summary>
        public static void GanBieuTuongChoMucThem(Form f, ToolStripItem muc)
        {
            try
            {
                string loai = ChonLoai(muc, muc.Name ?? "");
                if (loai is "Diem" or "ThongTin") return;   // không rõ chức năng => không gắn
                float k = Math.Max(1f, f.DeviceDpi / 96f);
                GanAnh(muc, VeBieuTuong(loai, CoAnh(muc, k), MauCua(loai)));
            }
            catch (Exception ex) { Debug.WriteLine("[BieuTuongNut] mục thêm " + muc?.Name + ": " + ex.Message); }
        }
        /// <summary>
        /// Nút KHÔNG có ảnh từ trước: gán biểu tượng vẽ nếu nhận ra được chức năng VÀ còn đủ chỗ cho cả biểu tượng lẫn chữ
        /// (không làm chữ bị cắt). Nút đã có ảnh do code gán lúc chạy thì để nguyên.
        /// </summary>
        private static void ThemBieuTuongChoNutChuaCo(Form f, HashSet<object> daXuLy, List<(KryptonButton, string)> ketQua, float k)
        {
            foreach (var b in TatCaNut(f))
            {
                // (Không xét Visible: lúc Load form chưa hiện nên mọi control đều Visible = false)
                if (daXuLy.Contains(b) || b.Values.Image != null) continue;
                string chu = (b.Values.Text ?? "").Trim();
                if (chu.Length == 0) continue;
                string loai = ChonLoai(b, b.Name);
                if (loai is "Diem" or "ThongTin") continue;       // không rõ chức năng => không thêm
                int co = CoAnh(b, k);
                var font = b.StateCommon.Content.ShortText.Font ?? b.Font;
                int rongChu = TextRenderer.MeasureText(chu, font).Width;
                int canRong = rongChu + co + (int)Math.Round(26 * k);   // chữ + biểu tượng + khoảng cách + lề hai bên
                if (b.Width < canRong || b.Height < co + (int)Math.Round(6 * k)) continue;
                GanAnh(b, VeBieuTuong(loai, co, MauCua(loai)));
                ketQua.Add((b, loai));
            }
        }
        private static IEnumerable<KryptonButton> TatCaNut(Control goc)
        {
            foreach (Control c in goc.Controls)
            {
                if (c is KryptonButton kb) yield return kb;
                if (c.HasChildren) foreach (var con in TatCaNut(c)) yield return con;
            }
        }
        // ---------------- Danh sách control có biểu tượng, theo lớp form ----------------
        // Phần tử: (tên control, tiền tố tài nguyên "CoDien.Lop__control") — tiền tố chỉ dùng cho ảnh "GOC" còn nhúng.
        private static List<(string, string)> DanhSachCua(string lop)
        {
            lock (_khoa)
            {
                if (_theoLop == null)
                {
                    _theoLop = new Dictionary<string, List<(string, string)>>(StringComparer.Ordinal);
                    foreach (var tep in Module_DanhSachBieuTuongNut.TenControl)   // Lop__control
                    {
                        int vt = tep.IndexOf("__", StringComparison.Ordinal);
                        if (vt <= 0) continue;
                        string l = tep.Substring(0, vt), ctl = tep.Substring(vt + 2);
                        if (!_theoLop.TryGetValue(l, out var ds)) _theoLop[l] = ds = new();
                        ds.Add((ctl, TienTo + tep));
                    }
                }
                return _theoLop.TryGetValue(lop, out var kq) ? kq : new();
            }
        }
        private static Image? NapAnh(string tienToTaiNguyen)
        {
            var asm = typeof(Module_BieuTuongNut).Assembly;
            string? taiNguyen = asm.GetManifestResourceNames()
                .FirstOrDefault(t => t.StartsWith(tienToTaiNguyen + ".", StringComparison.Ordinal));
            if (taiNguyen == null) return null;
            using var luong = asm.GetManifestResourceStream(taiNguyen);
            if (luong == null) return null;
            var ms = new MemoryStream();          // giữ luồng suốt đời ảnh (GIF động cần)
            luong.CopyTo(ms);
            ms.Position = 0;
            if (taiNguyen.EndsWith(".ico", StringComparison.OrdinalIgnoreCase))
                using (var ic = new Icon(ms)) return ic.ToBitmap();
            return Image.FromStream(ms);
        }
        private static void GanAnh(object o, Image anh)
        {
            switch (o)
            {
                case KryptonButton kb: kb.Values.Image = anh; break;
                case ToolStripItem it: it.Image = anh; break;
                case ButtonBase b: b.Image = anh; break;
                case PictureBox pb: pb.Image = anh; break;
            }
        }
        private static int CoAnh(object o, float k)
        {
            if (o is ToolStripItem it)
            {
                int h = it.Owner?.ImageScalingSize.Height ?? 0;
                if (it is ToolStripStatusLabel || h <= 0) h = (int)Math.Round(16 * k);
                return Math.Max(14, h);
            }
            int co = (int)Math.Round(18 * k);
            // Biểu tượng co theo chiều cao THẬT của nút (nút thấp => biểu tượng nhỏ lại, không đè lên chữ / bị cắt)
            if (o is Control c && c.Height > 0) co = Math.Min(co, c.Height - (int)Math.Round(10 * k));
            return Math.Max(12, co);
        }
        private static bool LaNenDam(KryptonButton b)
        {
            Color c = b.StateCommon.Back.Color1;
            if (c.IsEmpty || c.A < 128) c = b.StateNormal.Back.Color1;
            if (c.IsEmpty || c.A < 128) return false;
            return (c.R * 299 + c.G * 587 + c.B * 114) / 1000 < 140;
        }
        // ---------------- Chọn loại biểu tượng theo chữ / tên ----------------
        /// <summary>Biểu tượng cho khung "Gợi ý thao tác": theo nút trước, không rõ thì theo câu gợi ý, vẫn không rõ => chữ i.</summary>
        internal static string LoaiChoGoiY(Control c, string noiDung)
        {
            string cau = BoDau(noiDung);
            if (cau.StartsWith("dang nhap", StringComparison.Ordinal)) return "ChiaKhoa";
            if (cau.StartsWith("chon duong dan", StringComparison.Ordinal)) return "ThuMuc";
            string loai = ChonLoai(c, c.Name);
            if (loai == "Diem") loai = ChonLoai(noiDung, "");
            return loai == "Diem" ? "ThongTin" : loai;
        }
        private static string ChonLoai(object o, string ten)
        {
            string chu = o switch
            {
                KryptonButton kb => kb.Values.Text ?? "",
                ToolStripItem it => it.Text ?? "",
                Control c => c.Text ?? "",
                string chuoi => chuoi,
                _ => ""
            };
            string s = " " + BoDau(chu) + " " + BoDau(TachTen(ten)) + " ";
            bool Co(params string[] tu) => tu.Any(t => s.Contains(t, StringComparison.Ordinal));
            if (Co("xem tep", "xem truoc", "xem in")) return "XemIn";
            if (Co("xoa tim kiem", "lam moi cac o tim kiem")) return "XoaLoc";
            if (Co("sao luu")) return "SaoLuu";
            if (Co("khoi phuc")) return "KhoiPhuc";
            if (Co("dong bo")) return "DongBo";
            if (Co("lam moi", "refresh", "refersh", "dat lai", "reset")) return "LamMoi";   // trước "lọc": "Làm mới bộ lọc"
            if (Co("tim kiem", "quet tim", " loc ")) return "KinhLup";
            if (Co("xoa")) return "ThungRac";
            if (Co("pdf")) return "Pdf";
            if (Co("cap phat")) return "BienBan";   // trước "xuất": "Xuất danh sách cấp phát"
            if (Co("xuat", "tao tep")) return "XuatTep";
            if (Co("nhap")) return "NhapTep";
            if (Co("them anh")) return "Anh";
            if (Co("tang co")) return "ChuTo";
            if (Co("giam co")) return "ChuNho";
            if (Co(" luu", "dang ky")) return "Luu";
            if (Co("them")) return "Cong";
            if (Co(" sua", "cap nhat")) return "ButChi";
            if (Co("di chuyen len")) return "MuiTenLen";
            if (Co("di chuyen xuong")) return "MuiTenXuong";
            if (Co("tiep theo")) return "MuiTenPhai";
            if (Co("tro lai", "tro ve", "quay lai")) return "MuiTenTrai";
            if (Co(" dong ", " dong", "thoat")) return "DongX";
            if (Co("huong dan", "chi tiet")) return "HoiCham";
            if (Co("kiem tra", "xac thuc", " ok ")) return "KiemTra";
            if (Co("may tinh", "tinh phan loai", "tinh toan")) return "MayTinh";
            if (Co("ty le")) return "BieuDoTron";
            if (Co("phan tich", "thong ke", "bao cao", "xem ket qua")) return "BieuDoCot";
            if (Co("khen thuong", "thanh tich", "so vang", "ba nhat", "thi dua")) return "HuyChuong";
            if (Co("tai khoan")) return "NguoiDung";
            if (Co("tap the", "cbcs")) return "NhomNguoi";
            if (Co("csdl", "vacuum", "cau hinh", "ket noi", "tai nguyen")) return "CSDL";
            if (Co("thu muc")) return "ThuMuc";
            if (Co("to trinh")) return "TepTin";
            if (Co("thoi gian")) return "DongHo";
            if (o is ToolStripItem) return "ThongTin";     // nhãn thanh trạng thái / menu không rõ chức năng
            return "Diem";
        }
        private static string TachTen(string ten)
        {
            // "kryptonButton1_XoaTatCa" -> "xoa tat ca"; bỏ tiền tố kiểu control
            var sb = new StringBuilder(" ");
            foreach (char c in ten.Replace("_", " "))
            {
                if (char.IsUpper(c)) sb.Append(' ');
                sb.Append(char.ToLowerInvariant(c));
            }
            return sb.ToString().Replace("krypton button", " ").Replace("tool strip menu item", " ")
                     .Replace("tool strip status label", " ").Replace("tool strip label", " ");
        }
        private static string BoDau(string s)
        {
            var d = s.ToLowerInvariant().Replace('đ', 'd').Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder(d.Length);
            foreach (char c in d)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark) continue;
                char ra = char.IsLetterOrDigit(c) ? c : ' ';
                if (ra == ' ' && sb.Length > 0 && sb[^1] == ' ') continue;   // gộp chuỗi khoảng trắng (thay Regex " +" -> " ": gọi cho mọi nút lúc dựng form)
                sb.Append(ra);
            }
            return sb.ToString();
        }
        // ---------------- Màu theo chức năng ----------------
        private static readonly Dictionary<string, Icon> _iconForm = new();
        /// <summary>
        /// Biểu tượng thanh tiêu đề cho form tự viết (Form3_8_ThiDua_KetQuaTuan/Form6_7_CaiDat_LichXet...) vẽ bằng cùng bộ biểu tượng tự vẽ (32 px, màu theo loại).
        /// Mỗi loại tạo 1 lần, giữ suốt phiên (HICON không hủy - số lượng cố định, rất nhỏ).
        /// </summary>
        internal static Icon IconForm(string loai)
        {
            lock (_iconForm)
            {
                if (_iconForm.TryGetValue(loai, out var ico)) return ico;
                using var bmp = VeBieuTuong(loai, 32, MauCua(loai));
                ico = Icon.FromHandle(bmp.GetHicon());
                _iconForm[loai] = ico;
                return ico;
            }
        }
        internal static Color MauCua(string loai) => loai switch
        {
            "Luu" or "KinhLup" or "XemIn" or "NguoiDung" or "ThongTin" or "QuanSo" => Color.FromArgb(37, 99, 235),
            "SaoLuu" or "XuatTep" or "Cong" or "KiemTra" => Color.FromArgb(22, 163, 74),
            "KhoiPhuc" or "BieuDoCot" => Color.FromArgb(234, 88, 12),
            "ThungRac" or "Pdf" => Color.FromArgb(220, 38, 38),
            "XoaLoc" => Color.FromArgb(225, 29, 72),
            "LamMoi" or "TepTin" => Color.FromArgb(13, 148, 136),
            "DongBo" or "CSDL" => Color.FromArgb(8, 145, 178),
            "NhapTep" => Color.FromArgb(79, 70, 229),
            "ButChi" or "ThuMuc" => Color.FromArgb(217, 119, 6),
            "Lich" => Color.FromArgb(37, 99, 235),
            "HuyChuong" => Color.FromArgb(202, 138, 4),
            "BienBan" => Color.FromArgb(37, 99, 235),
            "HoiCham" or "NhomNguoi" or "Diem" => Color.FromArgb(124, 58, 237),
            "Anh" => Color.FromArgb(219, 39, 119),
            "DongX" => Color.FromArgb(100, 116, 139),
            "ManHinh" or "Goi" => Color.FromArgb(79, 70, 229),
            "ChiaKhoa" => Color.FromArgb(217, 119, 6),
            "Nha" => Color.FromArgb(37, 99, 235),
            "MayChu" => Color.FromArgb(8, 145, 178),
            _ => Color.FromArgb(71, 85, 105),
        };
        // ---------------- Hình minh họa (thay ảnh nặng trong PictureBox) ----------------
        // "Lop.control" -> loại hình. "" = để trống (module giao diện của form vốn bỏ ảnh đó). Tiền tố "Bang:" = dải chữ.
        private static readonly Dictionary<string, string> BangHinh = new(StringComparer.Ordinal)
        {
            ["Form1_9_HeThong_NhatKy.pictureBox1"] = "ManHinh",
            ["Form6_1_CaiDat_TrangChinh.pictureBox9"] = "ThongTin",
            ["Form2_5_PhanLoai_LamMoiKetQua.pictureBox1"] = "LamMoi",
            ["Form2_6_PhanLoai_XuatSangThongKe.pictureBox1"] = "",
            ["Form3_11_ThiDua_XoaDuLieuThang.pictureBox1"] = "ThungRac",
            ["Form1_4_HeThong_XacMinhAdmin.PictureBox1"] = "NguoiDung",
            ["Form1_8_HeThong_TaiKhoanDaDangKy.pictureBox1"] = "ChiaKhoa",
            ["Form2_8_PhanLoai_PhanTichQuanSo.pictureBox1"] = "Nha",
            ["Form2_10_PhanLoai_CBCSTrongDienQuanLy.pictureBox3"] = "NguoiDung",
            ["Form1_2_HeThong_DangKyTaiKhoan.PictureBox1"] = "HoiCham",
            ["Form1_2_HeThong_DangKyTaiKhoan.pictureBox2"] = "Bang:Đăng ký tài khoản mới theo mẫu dưới đây",
            // GIỮ ẢNH GỐC: Form1_2_HeThong_DangKyTaiKhoan lưu chính ảnh đang hiện vào CSDL làm ảnh đại diện mặc định (LuuAnhDaiDienVaoCSDL) => không được đổi
            ["Form1_2_HeThong_DangKyTaiKhoan.pictureBox2_AnhDaiDienAdmin"] = "GOC",
            ["Form1_2_HeThong_DangKyTaiKhoan.pictureBox2_ThongTin_DKTK"] = "ThongTin",
            ["Form7_1_CongCu_SucKhoeCSDL.pictureBox2"] = "NguoiDung",
            ["Form7_1_CongCu_SucKhoeCSDL.pictureBox3"] = "DongBo",
            ["Form3_9_ThiDua_TinhPhanLoaiThang.pictureBox3"] = "NguoiDung",
            ["Form3_12_ThiDua_XoaThongKeNangCao.pictureBox2"] = "ThungRac",
            ["Form1_7_HeThong_ThongTinNguoiDung.pictureBox2_AnhDaiDienAdmin"] = "NguoiDung",
            ["Form1_6_HeThong_TrangChu.pictureBox2"] = "ThuMuc",
            ["Form5_4_BaNhat_TomTatThanhTich.pictureBox1"] = "DiaCau",
            ["Form5_4_BaNhat_TomTatThanhTichTapThe.pictureBox1"] = "DiaCau",
            ["Form3_4_ThiDua_CaNhanNamCu.pictureBox1"] = "ManHinh",
            ["Form7_4_CongCu_XuatTepPdf.pictureBox2"] = "ThuMuc",
            ["Form4_3_KhenThuong_TapThe.pictureBox1"] = "ManHinh",
            ["Form1_3_HeThong_QuenMatKhau.PictureBox2"] = "NguoiDung",
            ["Form4_5_KhenThuong_TapTheNamCu.pictureBox1"] = "CSDL",
            ["Form3_13_ThiDua_DongBoNamTruoc.pictureBox1"] = "CSDL",
            ["Form3_5_ThiDua_TapTheNamCu.pictureBox1"] = "CSDL",
            ["Form6_13_CaiDat_PhienBanVaLienHe.PictureBox1"] = "Goi",
            ["Form6_13_CaiDat_PhienBanVaLienHe.pictureBox2"] = "HuyChuong",
            ["Form6_13_CaiDat_PhienBanVaLienHe.pictureBox3"] = "HoiCham",
            ["Form6_13_CaiDat_PhienBanVaLienHe.pictureBox4"] = "HoiCham",
            ["Form7_2_CongCu_CauHinhCSDL.picLogo"] = "DiaCau",
            ["Form6_14_CaiDat_GoCaiDat.PictureBox3"] = "Goi",
        };
        private static void GanHinhMinhHoa(PictureBox pb, string lop, string ten)
        {
            if (!BangHinh.TryGetValue(lop + "." + ten, out var loai) || loai.Length == 0) return;
            if (loai.StartsWith("Bang:", StringComparison.Ordinal))
            {
                pb.SizeMode = PictureBoxSizeMode.StretchImage;
                pb.Image = VeBang(loai.Substring(5), Math.Max(40, pb.Width), Math.Max(16, pb.Height), pb.DeviceDpi / 96f);
                return;
            }
            pb.SizeMode = PictureBoxSizeMode.Zoom;
            pb.Image = VeMinhHoa(loai, Math.Max(24, Math.Min(pb.Width, pb.Height)));
        }
        /// <summary>Hình minh họa kiểu "app icon": ô bo tròn màu chuyển sắc + hình trắng ở giữa + ánh sáng nhẹ.</summary>
        internal static Bitmap VeMinhHoa(string loai, int coPx)
        {
            coPx = Math.Max(24, coPx);
            var bmp = new Bitmap(coPx, coPx, PixelFormat.Format32bppPArgb);
            using var g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.Clear(Color.Transparent);
            Color mau = loai == "DiaCau" ? Color.FromArgb(14, 165, 233) : MauCua(loai);
            Color sang = Color.FromArgb(Math.Min(255, mau.R + 55), Math.Min(255, mau.G + 55), Math.Min(255, mau.B + 55));
            float le = coPx * 0.06f;
            var o = new RectangleF(le, le, coPx - 2 * le, coPx - 2 * le);
            using (var p = BoGoc(o, o.Width * 0.24f))
            {
                using (var to = new LinearGradientBrush(o, sang, mau, 60f)) g.FillPath(to, p);
                var st = g.Save();
                g.SetClip(p);
                using (var bong = new SolidBrush(Color.FromArgb(38, Color.White)))
                    g.FillEllipse(bong, o.X - o.Width * 0.3f, o.Y - o.Height * 0.55f, o.Width * 1.2f, o.Height * 0.95f);
                g.Restore(st);
            }
            int coHinh = (int)Math.Round(coPx * 0.6f);
            using (var hinh = VeHinh(loai, coHinh, Color.White, 1.9f))
                g.DrawImage(hinh, (coPx - coHinh) / 2f, (coPx - coHinh) / 2f, coHinh, coHinh);
            return bmp;
        }
        /// <summary>Dải tiêu đề chữ (thay ảnh chữ chụp sẵn): nền xanh nhạt bo tròn, chữ đậm căn giữa.</summary>
        internal static Bitmap VeBang(string chu, int w, int h, float k)
        {
            var bmp = new Bitmap(w, h, PixelFormat.Format32bppPArgb);
            using var g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.Transparent);
            var o = new RectangleF(0.5f, 0.5f, w - 1f, h - 1f);
            using (var p = BoGoc(o, Math.Min(10f * k, h / 2f)))
            using (var to = new LinearGradientBrush(o, Color.FromArgb(239, 246, 255), Color.FromArgb(224, 231, 255), 0f))
            using (var vien = new Pen(Color.FromArgb(199, 210, 254)))
            {
                g.FillPath(to, p);
                g.DrawPath(vien, p);
            }
            float coChu = Math.Max(10f, Math.Min(h * 0.36f, 17f * k));
            using var font = new Font(Module_HeThong.TenFontHeThongDam, coChu, FontStyle.Regular, GraphicsUnit.Pixel);
            // Nền ảnh trong suốt: KHÔNG dùng TextRenderer/ClearType (viền chữ bị nhòe, đậm) => khử răng cưa thường
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
            using var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap };
            using var bc = new SolidBrush(Color.FromArgb(55, 48, 163));
            g.DrawString(chu, font, bc, o, sf);
            return bmp;
        }
        // ---------------- Vẽ (khung thiết kế 24x24, nét 1.8) ----------------
        internal static Bitmap VeBieuTuong(string loai, int coPx, Color mau)
            => Module_KieuIcon.Ve(coPx, mau, 1.9f, (co, m, net) => VeHinh(loai, co, m, net));

        /// <summary>Đổi kiểu biểu tượng: biểu tượng thanh tiêu đề tạo sau này theo kiểu mới.</summary>
        internal static void XoaBoDemBieuTuongForm() { lock (_iconForm) _iconForm.Clear(); }

        private static Bitmap VeHinh(string loai, int coPx, Color mau, float net)
        {
            coPx = Math.Max(12, coPx);
            var bmp = new Bitmap(coPx, coPx, PixelFormat.Format32bppPArgb);
            using var g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.Clear(Color.Transparent);
            g.ScaleTransform(coPx / 24f, coPx / 24f);
            using var but = new Pen(mau, net) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
            bool trang = mau.R == 255 && mau.G == 255 && mau.B == 255;
            switch (loai)
            {
                case "Luu":
                    using (var p = BoGoc(new RectangleF(4f, 4f, 16f, 16f), 2.4f)) g.DrawPath(but, p);
                    g.DrawLines(but, new PointF[] { new(8f, 4f), new(8f, 8.6f), new(15f, 8.6f), new(15f, 4f) });
                    using (var p = BoGoc(new RectangleF(7.6f, 13f, 8.8f, 7f), 1f)) g.DrawPath(but, p);
                    break;
                case "SaoLuu":
                    g.DrawLines(but, new PointF[] { new(4f, 14.5f), new(4f, 20f), new(20f, 20f), new(20f, 14.5f) });
                    g.DrawLine(but, 12f, 15.5f, 12f, 4f);
                    g.DrawLines(but, new PointF[] { new(7.8f, 8.2f), new(12f, 4f), new(16.2f, 8.2f) });
                    break;
                case "NhapTep":
                    g.DrawLines(but, new PointF[] { new(4f, 14.5f), new(4f, 20f), new(20f, 20f), new(20f, 14.5f) });
                    g.DrawLine(but, 12f, 3.5f, 12f, 15f);
                    g.DrawLines(but, new PointF[] { new(7.8f, 10.8f), new(12f, 15f), new(16.2f, 10.8f) });
                    break;
                case "KhoiPhuc":
                    g.DrawArc(but, 4f, 4f, 16f, 16f, 200f, 290f);
                    g.DrawLines(but, new PointF[] { new(3.6f, 5.6f), new(4.6f, 10.2f), new(9.2f, 9.2f) });
                    g.DrawLines(but, new PointF[] { new(12f, 8.2f), new(12f, 12.2f), new(14.8f, 13.8f) });
                    break;
                case "LamMoi":     // vòng tròn hở + đầu mũi tên đặc gắn liền đầu cung (hướng theo chiều kim đồng hồ)
                    g.DrawArc(but, 4.5f, 4.5f, 15f, 15f, 0f, 300f);   // cung kết thúc tại (15.75; 5.5)
                    var dauMui = new PointF[] { new(17.6f, 2.3f), new(19.4f, 7.6f), new(13.9f, 8.7f) };
                    using (var to = new SolidBrush(mau)) g.FillPolygon(to, dauMui);
                    g.DrawPolygon(but, dauMui);   // viền nét tròn => đầu mũi tên bo mềm
                    break;
                case "DongBo":
                    g.DrawArc(but, 4f, 4f, 16f, 16f, 200f, 140f);
                    g.DrawLines(but, new PointF[] { new(16.8f, 3.4f), new(19.6f, 7.6f), new(15.2f, 9f) });
                    g.DrawArc(but, 4f, 4f, 16f, 16f, 20f, 140f);
                    g.DrawLines(but, new PointF[] { new(7.2f, 20.6f), new(4.4f, 16.4f), new(8.8f, 15f) });
                    break;
                case "ThungRac":
                    g.DrawLine(but, 4f, 6.5f, 20f, 6.5f);
                    g.DrawLines(but, new PointF[] { new(9.5f, 6.5f), new(9.5f, 3.8f), new(14.5f, 3.8f), new(14.5f, 6.5f) });
                    g.DrawLines(but, new PointF[] { new(6f, 6.5f), new(7f, 20.5f), new(17f, 20.5f), new(18f, 6.5f) });
                    g.DrawLine(but, 10.2f, 10.5f, 10.2f, 16.8f);
                    g.DrawLine(but, 13.8f, 10.5f, 13.8f, 16.8f);
                    break;
                case "XemIn":      // máy in TÔ ĐẶC xanh lá (khay giấy, thân, tờ in ra) + kính lúp viền màu nút ở góc dưới phải = xem trước khi in
                case "MayIn":      // chỉ máy in (nút "In tài liệu")
                    {
                        var xanhLa = trang ? Color.White : Color.FromArgb(22, 163, 74);
                        var nenGiay = trang ? Color.FromArgb(0, 0, 0, 0) : Color.White;
                        using var butXL = new Pen(xanhLa, net) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
                        using var toXL = new SolidBrush(xanhLa);
                        using var toGiay = new SolidBrush(nenGiay);
                        using (var kp = BoGoc(new RectangleF(6.5f, 3f, 11f, 5.5f), 1f)) { g.FillPath(toXL, kp); g.DrawPath(butXL, kp); }
                        using (var than = BoGoc(new RectangleF(2.5f, 7.5f, 19f, 9.5f), 2.2f)) { g.FillPath(toXL, than); g.DrawPath(butXL, than); }
                        using (var to = BoGoc(new RectangleF(6.5f, 13.5f, 11f, 7.5f), 1f)) { g.FillPath(toGiay, to); g.DrawPath(butXL, to); }
                        if (!trang) using (var den = new SolidBrush(Color.White)) g.FillEllipse(den, 17f, 9.6f, 2f, 2f);
                        if (loai == "XemIn")
                        {
                            if (!trang) using (var vien = new SolidBrush(Color.White)) g.FillEllipse(vien, 11.2f, 10.8f, 9.6f, 9.6f);   // tách kính lúp khỏi máy in
                            using (var kinh = new SolidBrush(trang ? Color.FromArgb(0, 0, 0, 0) : Color.FromArgb(235, 243, 255))) g.FillEllipse(kinh, 12.4f, 12f, 7.2f, 7.2f);
                            g.DrawEllipse(but, 12.4f, 12f, 7.2f, 7.2f);
                            g.DrawLine(but, 18.6f, 18.2f, 21.4f, 21f);
                        }
                    }
                    break;
                case "KinhLup":
                    g.DrawEllipse(but, 4f, 4f, 11.5f, 11.5f);
                    g.DrawLine(but, 14f, 14f, 20f, 20f);
                    break;
                case "XoaLoc":
                    g.DrawLines(but, new PointF[] { new(3.5f, 4.5f), new(17f, 4.5f), new(11.8f, 11f), new(11.8f, 18.5f), new(8.7f, 16.6f), new(8.7f, 11f), new(3.5f, 4.5f) });
                    g.DrawLine(but, 15.2f, 13.6f, 20.4f, 18.8f);
                    g.DrawLine(but, 20.4f, 13.6f, 15.2f, 18.8f);
                    break;
                case "XuatTep":
                case "Pdf":
                case "TepTin":
                    g.DrawLines(but, new PointF[] { new(13f, 3f), new(5.5f, 3f), new(5.5f, 21f), new(18.5f, 21f), new(18.5f, 8.5f), new(13f, 3f), new(13f, 8.5f), new(18.5f, 8.5f) });
                    if (loai == "XuatTep")
                    {
                        g.DrawLine(but, 9f, 15f, 15f, 15f);
                        g.DrawLines(but, new PointF[] { new(12.5f, 12.5f), new(15f, 15f), new(12.5f, 17.5f) });
                    }
                    else if (loai == "Pdf")
                    {
                        using var nen = new SolidBrush(mau);
                        using (var p = BoGoc(new RectangleF(3f, 12f, 13f, 7f), 1.4f)) g.FillPath(nen, p);
                        using var chu = new Pen(trang ? Color.FromArgb(220, 38, 38) : Color.White, 1.3f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
                        g.DrawLine(chu, 5.6f, 14f, 13.4f, 14f);
                        g.DrawLine(chu, 5.6f, 16.8f, 10.6f, 16.8f);
                    }
                    else
                    {
                        g.DrawLine(but, 9f, 13f, 15f, 13f);
                        g.DrawLine(but, 9f, 16.5f, 13.5f, 16.5f);
                    }
                    break;
                case "BienBan":   // tờ biên bản có dòng chữ, chữ ký + con dấu ruy băng vàng ở góc dưới phải
                    g.DrawLines(but, new PointF[] { new(11f, 21.5f), new(4f, 21.5f), new(4f, 2.5f), new(17.5f, 2.5f), new(17.5f, 8.5f) });
                    g.DrawLine(but, 7.4f, 7f, 14f, 7f);
                    g.DrawLine(but, 7.4f, 11f, 10.8f, 11f);
                    g.DrawBezier(but, 6.8f, 17.4f, 8.4f, 13.6f, 9f, 19.8f, 11f, 15.8f);
                    using (var ruyBang = new SolidBrush(trang ? Color.White : Color.FromArgb(220, 38, 38)))
                    {
                        g.FillPolygon(ruyBang, new PointF[] { new(14.4f, 17f), new(13f, 23.2f), new(15.4f, 21.8f), new(16.8f, 23.2f), new(17.4f, 18f) });
                        g.FillPolygon(ruyBang, new PointF[] { new(20.6f, 17f), new(22f, 23.2f), new(19.6f, 21.8f), new(18.2f, 23.2f), new(17.6f, 18f) });
                    }
                    using (var dauVang = new SolidBrush(trang ? Color.White : Color.FromArgb(234, 160, 8)))
                        g.FillEllipse(dauVang, 12.6f, 9.8f, 9.8f, 9.8f);
                    using (var loiDau = new SolidBrush(trang ? mau : Color.White))
                        g.FillPolygon(loiDau, new PointF[] { new(17.5f, 11.7f), new(18.4f, 13.7f), new(20.5f, 13.9f), new(18.9f, 15.3f),
                            new(19.4f, 17.5f), new(17.5f, 16.3f), new(15.6f, 17.5f), new(16.1f, 15.3f), new(14.5f, 13.9f), new(16.6f, 13.7f) });
                    break;
                case "Cong":
                    g.DrawEllipse(but, 3.5f, 3.5f, 17f, 17f);
                    g.DrawLine(but, 12f, 8f, 12f, 16f);
                    g.DrawLine(but, 8f, 12f, 16f, 12f);
                    break;
                case "ButChi":
                    g.DrawLines(but, new PointF[] { new(4.5f, 19.5f), new(5.4f, 15.4f), new(15.6f, 5.2f), new(18.8f, 8.4f), new(8.6f, 18.6f), new(4.5f, 19.5f) });
                    g.DrawLine(but, 13.4f, 7.4f, 16.6f, 10.6f);
                    break;
                case "MuiTenTrai":
                case "MuiTenPhai":
                case "MuiTenLen":
                case "MuiTenXuong":
                    {
                        var st = g.Save();
                        g.TranslateTransform(12f, 12f);
                        g.RotateTransform(loai switch { "MuiTenPhai" => 180f, "MuiTenLen" => 90f, "MuiTenXuong" => -90f, _ => 0f });
                        g.TranslateTransform(-12f, -12f);
                        g.DrawLine(but, 5f, 12f, 19f, 12f);
                        g.DrawLines(but, new PointF[] { new(10.5f, 6.5f), new(5f, 12f), new(10.5f, 17.5f) });
                        g.Restore(st);
                    }
                    break;
                case "RaNgoai":    // nút Thoát: ô vuông bo góc tô đặc + khung cửa và mũi tên đi ra (nét trắng)
                {
                    using (var nen = new SolidBrush(mau))
                    using (var p = BoGoc(new RectangleF(2.5f, 2.5f, 19f, 19f), 4.6f)) g.FillPath(nen, p);
                    using var ra = new Pen(trang ? Color.FromArgb(220, 38, 38) : Color.White, 1.8f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
                    g.DrawLines(ra, new PointF[] { new(11.2f, 7f), new(7.4f, 7f), new(7.4f, 17f), new(11.2f, 17f) });
                    g.DrawLine(ra, 10.6f, 12f, 17.4f, 12f);
                    g.DrawLines(ra, new PointF[] { new(14.6f, 9.2f), new(17.4f, 12f), new(14.6f, 14.8f) });
                    break;
                }
                case "DongX":
                    g.DrawEllipse(but, 3.5f, 3.5f, 17f, 17f);
                    g.DrawLine(but, 9f, 9f, 15f, 15f);
                    g.DrawLine(but, 15f, 9f, 9f, 15f);
                    break;
                case "HoiCham":
                    g.DrawEllipse(but, 3.5f, 3.5f, 17f, 17f);
                    g.DrawArc(but, 9.2f, 7f, 5.6f, 5.4f, 190f, 250f);
                    g.DrawLine(but, 12f, 12.4f, 12f, 13.8f);
                    g.DrawLine(but, 12f, 16.6f, 12f, 16.7f);
                    break;
                case "KiemTra":
                    g.DrawEllipse(but, 3.5f, 3.5f, 17f, 17f);
                    g.DrawLines(but, new PointF[] { new(8f, 12.4f), new(10.8f, 15.2f), new(16.2f, 9.2f) });
                    break;
                case "MayTinh":
                    using (var p = BoGoc(new RectangleF(5.5f, 3f, 13f, 18f), 2f)) g.DrawPath(but, p);
                    g.DrawLine(but, 8.5f, 7.5f, 15.5f, 7.5f);
                    foreach (float y in new[] { 12f, 15.2f, 18f })
                        foreach (float x in new[] { 9f, 12f, 15f })
                            g.DrawLine(but, x, y, x + 0.1f, y);
                    break;
                case "BieuDoCot":
                    g.DrawLine(but, 3.8f, 20.2f, 20.2f, 20.2f);
                    using (var p = BoGoc(new RectangleF(5.5f, 12.5f, 3.4f, 7.7f), 1f)) g.DrawPath(but, p);
                    using (var p = BoGoc(new RectangleF(10.3f, 8f, 3.4f, 12.2f), 1f)) g.DrawPath(but, p);
                    using (var p = BoGoc(new RectangleF(15.1f, 4f, 3.4f, 16.2f), 1f)) g.DrawPath(but, p);
                    break;
                case "BieuDoTron":
                    if (trang)
                    {
                        g.DrawEllipse(but, 3f, 3f, 18f, 18f);
                        g.DrawLine(but, 12f, 12f, 12f, 3f);
                        g.DrawLine(but, 12f, 12f, 19.5f, 16.5f);
                        break;
                    }
                    using (var b1 = new SolidBrush(Color.FromArgb(37, 99, 235))) g.FillPie(b1, 3f, 3f, 18f, 18f, -90f, 216f);
                    using (var b2 = new SolidBrush(Color.FromArgb(22, 163, 74))) g.FillPie(b2, 3f, 3f, 18f, 18f, 126f, 108f);
                    using (var b3 = new SolidBrush(Color.FromArgb(245, 158, 11))) g.FillPie(b3, 3f, 3f, 18f, 18f, 234f, 36f);
                    break;
                case "HuyChuong":
                    g.DrawLines(but, new PointF[] { new(8.6f, 13.6f), new(7f, 21f), new(12f, 18.6f), new(17f, 21f), new(15.4f, 13.6f) });
                    g.DrawEllipse(but, 6f, 3f, 12f, 12f);
                    g.DrawPolygon(but, Sao(12f, 9f, 3.1f, 1.35f));
                    break;
                case "NguoiDung":
                    g.DrawEllipse(but, 8.2f, 3.8f, 7.6f, 7.6f);
                    g.DrawArc(but, 4.5f, 13.2f, 15f, 14f, 200f, 140f);
                    break;
                case "QuanSo":     // hình người đặc (đầu + vai): rõ nét ở cỡ 16 px của thanh trạng thái
                    using (var nen = new SolidBrush(mau))
                    {
                        g.FillEllipse(nen, 7.4f, 2.2f, 9.2f, 9.2f);
                        using var vai = new GraphicsPath();
                        vai.AddArc(3.4f, 13f, 17.2f, 17f, 180f, 180f);   // nửa trên hình bầu dục, đáy phẳng
                        vai.CloseFigure();
                        g.FillPath(nen, vai);
                    }
                    break;
                case "NhomNguoi":
                    g.DrawEllipse(but, 5f, 4.5f, 6.4f, 6.4f);
                    g.DrawArc(but, 2.2f, 13.4f, 12f, 11f, 200f, 140f);
                    g.DrawEllipse(but, 14f, 6f, 5f, 5f);
                    g.DrawArc(but, 13f, 13.4f, 9f, 9f, 215f, 110f);
                    break;
                case "CSDL":
                    g.DrawEllipse(but, 5f, 3.5f, 14f, 5f);
                    g.DrawLine(but, 5f, 6f, 5f, 18f);
                    g.DrawLine(but, 19f, 6f, 19f, 18f);
                    g.DrawArc(but, 5f, 9.5f, 14f, 5f, 0f, 180f);
                    g.DrawArc(but, 5f, 15.5f, 14f, 5f, 0f, 180f);
                    break;
                case "ThuMuc":
                    g.DrawLines(but, new PointF[] { new(3f, 18.5f), new(3f, 5.5f), new(9f, 5.5f), new(11f, 8f), new(21f, 8f), new(21f, 18.5f), new(3f, 18.5f) });
                    g.DrawLine(but, 3f, 11f, 21f, 11f);
                    break;
                case "Anh":
                    using (var p = BoGoc(new RectangleF(3f, 4.5f, 18f, 15f), 2.2f)) g.DrawPath(but, p);
                    g.DrawEllipse(but, 6.5f, 7.5f, 3.6f, 3.6f);
                    g.DrawLines(but, new PointF[] { new(3.5f, 17.5f), new(9f, 12.5f), new(13f, 16f), new(16f, 13.2f), new(20.5f, 17.2f) });
                    break;
                case "ChuTo":
                case "ChuNho":
                    using (var f = new Font(Module_HeThong.TenFontHeThongDam, loai == "ChuTo" ? 13f : 10f, FontStyle.Regular, GraphicsUnit.Pixel))
                    using (var bc = new SolidBrush(mau))
                        g.DrawString("A", f, bc, loai == "ChuTo" ? 2f : 3.5f, loai == "ChuTo" ? 4f : 7f);
                    g.DrawLine(but, 15f, 12f, 21f, 12f);
                    if (loai == "ChuTo") g.DrawLine(but, 18f, 9f, 18f, 15f);
                    break;
                case "Lich":   // tờ lịch: khung + gáy 2 vòng + ô ngày
                    using (var p = BoGoc(new RectangleF(3.5f, 5f, 17f, 15.5f), 2.2f)) g.DrawPath(but, p);
                    g.DrawLine(but, 3.5f, 9.6f, 20.5f, 9.6f);
                    g.DrawLine(but, 8f, 3f, 8f, 6.8f);
                    g.DrawLine(but, 16f, 3f, 16f, 6.8f);
                    using (var nen = new SolidBrush(mau))
                    {
                        foreach (var (x, y) in new[] { (7.4f, 12.6f), (11.2f, 12.6f), (15f, 12.6f), (7.4f, 16.2f), (11.2f, 16.2f) })
                            g.FillRectangle(nen, x, y, 2f, 2f);
                    }
                    break;
                case "DongHo":
                    g.DrawEllipse(but, 3.5f, 3.5f, 17f, 17f);
                    g.DrawLines(but, new PointF[] { new(12f, 7.5f), new(12f, 12f), new(15.2f, 14f) });
                    break;
                case "ThongTin":
                    using (var nen = new SolidBrush(mau)) g.FillEllipse(nen, 3f, 3f, 18f, 18f);
                    using (var chu = new Pen(trang ? Color.FromArgb(37, 99, 235) : Color.White, 2.2f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                    {
                        g.DrawLine(chu, 12f, 11f, 12f, 16.6f);
                        g.DrawLine(chu, 12f, 7.6f, 12f, 7.7f);
                    }
                    break;
                case "ChiaKhoa":
                    g.DrawEllipse(but, 3.5f, 9f, 8f, 8f);
                    g.DrawLine(but, 11.5f, 13f, 20.5f, 13f);
                    g.DrawLine(but, 17.5f, 13f, 17.5f, 16.5f);
                    g.DrawLine(but, 20.5f, 13f, 20.5f, 16f);
                    break;
                case "ManHinh":    // màn hình máy tính
                    using (var p = BoGoc(new RectangleF(3f, 4f, 18f, 12.5f), 1.8f)) g.DrawPath(but, p);
                    g.DrawLine(but, 12f, 16.5f, 12f, 19.5f);
                    g.DrawLine(but, 8f, 20f, 16f, 20f);
                    break;
                case "Nha":
                    g.DrawLines(but, new PointF[] { new(3f, 11.5f), new(12f, 3.8f), new(21f, 11.5f) });
                    g.DrawLines(but, new PointF[] { new(5.5f, 9.6f), new(5.5f, 20.2f), new(18.5f, 20.2f), new(18.5f, 9.6f) });
                    g.DrawLines(but, new PointF[] { new(10f, 20.2f), new(10f, 14.5f), new(14f, 14.5f), new(14f, 20.2f) });
                    break;
                case "DiaCau":     // quả địa cầu: vòng tròn + kinh tuyến + vĩ tuyến
                    g.DrawEllipse(but, 3f, 3f, 18f, 18f);
                    g.DrawEllipse(but, 8f, 3f, 8f, 18f);
                    g.DrawLine(but, 3.4f, 12f, 20.6f, 12f);
                    g.DrawArc(but, 4.5f, 2f, 15f, 8f, 20f, 140f);
                    g.DrawArc(but, 4.5f, 14f, 15f, 8f, 200f, 140f);
                    break;
                case "Goi":        // hộp phần mềm
                    g.DrawPolygon(but, new PointF[] { new(12f, 3f), new(20.5f, 7.5f), new(20.5f, 16.5f), new(12f, 21f), new(3.5f, 16.5f), new(3.5f, 7.5f) });
                    g.DrawLines(but, new PointF[] { new(3.5f, 7.5f), new(12f, 12f), new(20.5f, 7.5f) });
                    g.DrawLine(but, 12f, 12f, 12f, 21f);
                    break;
                case "MayChu":     // máy chủ: 3 ngăn xếp chồng + đèn
                    foreach (float y in new[] { 3.5f, 9.5f, 15.5f })
                    {
                        using (var p = BoGoc(new RectangleF(4f, y, 16f, 5f), 1.2f)) g.DrawPath(but, p);
                        g.DrawLine(but, 7f, y + 2.5f, 7.1f, y + 2.5f);
                        g.DrawLine(but, 13f, y + 2.5f, 17f, y + 2.5f);
                    }
                    break;
                default:   // "Diem": viên kim cương nhỏ
                    using (var nen = new SolidBrush(mau))
                        g.FillPolygon(nen, new PointF[] { new(12f, 5f), new(19f, 12f), new(12f, 19f), new(5f, 12f) });
                    break;
            }
            return bmp;
        }
        private static GraphicsPath BoGoc(RectangleF r, float bk) => Module_HinhVe.BoGocBanKinhThuc(r, bk);
    }
}

// ════════════════════ Phần gộp từ Module_DanhSachBieuTuongNut.cs (2026-11-30) ════════════════════
namespace PhanMemThiDua2026
{
    /// <summary>
    /// Danh sách control có biểu tượng (dạng "Lớp form__tên control"), trước đây suy ra từ tên ảnh nhúng Icon\CoDien\*.
    /// Ảnh gốc đã bỏ khỏi exe (cả 2 kiểu giao diện đều tự vẽ) => giữ lại danh sách tên ở đây cho Module_BieuTuongNut.
    /// </summary>
    internal static class Module_DanhSachBieuTuongNut
    {
        internal static readonly string[] TenControl =
        {
            "Form1_9_HeThong_NhatKy__kryptonButton1_LamMoiBoLoc",
            "Form1_9_HeThong_NhatKy__kryptonButton1_LocTheoNgayThangNam",
            "Form1_9_HeThong_NhatKy__kryptonButton_TiepTheo",
            "Form1_9_HeThong_NhatKy__kryptonButton_TroLai",
            "Form1_9_HeThong_NhatKy__lamMoi_ToolStripMenuItem",
            "Form1_9_HeThong_NhatKy__pictureBox1",
            "Form1_9_HeThong_NhatKy__thongKeTaiKhoanDaTungSuDungToolStripMenuItem",
            "Form1_9_HeThong_NhatKy__toolStripStatusLabel1",
            "Form1_9_HeThong_NhatKy__trangTiepTheo_ToolStripMenuItem",
            "Form1_9_HeThong_NhatKy__trangTroLai_ToolStripMenuItem",
            "Form1_9_HeThong_NhatKy__xoaToanBoDuLieu_ToolStripMenuItem",
            "Form1_9_HeThong_NhatKy__xuatNhatKy_ToolStripMenuItem",
            "Form6_1_CaiDat_TrangChinh__pictureBox9",
            "Form6_1_CaiDat_TrangChinh__toolStripStatusLabel1",
            "Form6_5_CaiDat_ChiHuyKyDuyet__kryptonButton1_Btn_Capnhat",
            "Form3_2_ThiDua_CaNhan__dongBoDuLieu_ToolStripMenuItem",
            "Form3_2_ThiDua_CaNhan__dongBoKetQuaThiDuaNamTruocVeHienTaiToolStripMenuItem",
            "Form3_2_ThiDua_CaNhan__kryptonButton_CapNhat",
            "Form3_2_ThiDua_CaNhan__kryptonButton_LamMoiCacOTimKiem",
            "Form3_2_ThiDua_CaNhan__kryptonButton_XuatData",
            "Form3_2_ThiDua_CaNhan__lamMoi_ToolStripMenuItem",
            "Form3_2_ThiDua_CaNhan__nhapDuLieuTuTepExcel_ExcelToolStripMenuItem",
            "Form3_2_ThiDua_CaNhan__suaThongTin_ToolStripMenuItem",
            "Form3_2_ThiDua_CaNhan__taoBanSaoLuuTruTheoNamToolStripMenuItem",
            "Form3_2_ThiDua_CaNhan__tinhPhanLoaiThang_ToolStripMenuItem",
            "Form3_2_ThiDua_CaNhan__toolStripStatusLabel1",
            "Form3_2_ThiDua_CaNhan__toolStripStatusLabel2",
            "Form3_2_ThiDua_CaNhan__xoaDuLieuThiDuaThang_ToolStripMenuItem",
            "Form3_2_ThiDua_CaNhan__xoaDuLieu_ToolStripMenuItem",
            "Form3_2_ThiDua_CaNhan__xoaTatCaDuLieu_ToolStripMenuItem",
            "Form3_2_ThiDua_CaNhan__xuatDuLieu_ToolStripMenuItem",
            "Form2_5_PhanLoai_LamMoiKetQua__btn_ResetPhanLoai",
            "Form2_5_PhanLoai_LamMoiKetQua__pictureBox1",
            "Form2_6_PhanLoai_XuatSangThongKe__kryptonButton_XuatDuLieuSangThongKe",
            "Form2_6_PhanLoai_XuatSangThongKe__pictureBox1",
            "Form2_6_PhanLoai_XuatSangThongKe__toolStripStatusLabel1_PhienBanPhanMem",
            "Form2_6_PhanLoai_XuatSangThongKe__toolStripStatusLabel1_ThongBaoThanhCong",
            "Form3_11_ThiDua_XoaDuLieuThang__kryptonButton_XoaDuLieuThangThongKe",
            "Form3_11_ThiDua_XoaDuLieuThang__pictureBox1",
            "Form6_2_CaiDat_DanhSachDonVi__kryptonButton1_Sua",
            "Form6_2_CaiDat_DanhSachDonVi__kryptonButton1_Them",
            "Form6_2_CaiDat_DanhSachDonVi__kryptonButton1_Xoa",
            "Form6_4_CaiDat_DanhSachChucVu__kryptonButton1_Sua",
            "Form6_4_CaiDat_DanhSachChucVu__kryptonButton1_Them",
            "Form6_4_CaiDat_DanhSachChucVu__kryptonButton1_Xoa",
            "Form3_7_ThiDua_HoSoCBCS__kryptonButton1_CapNhat",
            "Form3_7_ThiDua_HoSoCBCS__toolStripLabel1",
            "Form3_3_ThiDua_TapThe__kryptonButton1_CapNhat",
            "Form3_3_ThiDua_TapThe__kryptonButton1_XoaTatCaDataPhanLoaiTapThe",
            "Form3_3_ThiDua_TapThe__kryptonButton_XuatTepExcel",
            "Form3_3_ThiDua_TapThe__toolStripLabel1",
            "Form1_4_HeThong_XacMinhAdmin__PictureBox1",
            "Form1_4_HeThong_XacMinhAdmin__btn_Thoat",
            "Form1_4_HeThong_XacMinhAdmin__btn_XacThuc",
            "Form1_8_HeThong_TaiKhoanDaDangKy__dongForm_ToolStripMenuItem",
            "Form1_8_HeThong_TaiKhoanDaDangKy__kryptonButton_Dong",
            "Form1_8_HeThong_TaiKhoanDaDangKy__lamMoi_ToolStripMenuItem",
            "Form1_8_HeThong_TaiKhoanDaDangKy__pictureBox1",
            "Form1_8_HeThong_TaiKhoanDaDangKy__toolStripStatusLabel1",
            "Form1_8_HeThong_TaiKhoanDaDangKy__xuatDuLieuExcel_ToolStripMenuItem",
            "Form2_8_PhanLoai_PhanTichQuanSo__kryptonButton1_Dong",
            "Form2_8_PhanLoai_PhanTichQuanSo__pictureBox1",
            "Form2_8_PhanLoai_PhanTichQuanSo__toolStripStatusLabel1",
            "Form6_8_CaiDat_TyLeQuyDinhE29__kryptonButton_LuuTyLeBCHE09",
            "Form6_8_CaiDat_TyLeQuyDinhE29__toolStripStatusLabel1",
            "Form2_10_PhanLoai_CBCSTrongDienQuanLy__kryptonButton1_Dong",
            "Form2_10_PhanLoai_CBCSTrongDienQuanLy__kryptonButton1_TimKiemThongTinCBCSQuanLy",
            "Form2_10_PhanLoai_CBCSTrongDienQuanLy__kryptonButton_LamMoiCacOTimKiem",
            "Form2_10_PhanLoai_CBCSTrongDienQuanLy__lamMoi_ToolStripMenuItem",
            "Form2_10_PhanLoai_CBCSTrongDienQuanLy__pictureBox3",
            "Form2_10_PhanLoai_CBCSTrongDienQuanLy__quayLaiTrangXuLyData_ToolStripMenuItem",
            "Form2_10_PhanLoai_CBCSTrongDienQuanLy__toolStripStatusLabel4",
            "Form2_10_PhanLoai_CBCSTrongDienQuanLy__xoaTimKiem_ToolStripMenuItem",
            "Form2_10_PhanLoai_CBCSTrongDienQuanLy__xuatDuLieu_ToolStripMenuItem",
            "Form2_11_PhanLoai_TraCuuThiDuaGanDay__kryptonButton_Dong",
            "Form2_11_PhanLoai_TraCuuThiDuaGanDay__kryptonButton_XuatData",
            "Form7_3_CongCu_ChuyenGiaoDuLieu__btn_NhapDuLieuJson",
            "Form7_3_CongCu_ChuyenGiaoDuLieu__btn_QuetTimKiem",
            "Form7_3_CongCu_ChuyenGiaoDuLieu__btn_XuatDuLieuJson",
            "Form7_3_CongCu_ChuyenGiaoDuLieu__kryptonButton1_HuongDanSuDung",
            "Form7_3_CongCu_ChuyenGiaoDuLieu__kryptonButton2_MoThuMuc",
            "Form7_3_CongCu_ChuyenGiaoDuLieu__kryptonButton_Dong",
            "Form7_1_CongCu_SucKhoeCSDL__ToolStripMenuItem_ChiTietCSDL",
            "Form7_1_CongCu_SucKhoeCSDL__chayVacuum_ToolStripMenuItem",
            "Form7_1_CongCu_SucKhoeCSDL__kryptonButton1_CapNhat",
            "Form7_1_CongCu_SucKhoeCSDL__kryptonButton1_CauhinhCSDL",
            "Form7_1_CongCu_SucKhoeCSDL__kiemTraKetNoi_ToolStripMenuItem",
            "Form7_1_CongCu_SucKhoeCSDL__kryptonButton1_KiemTraTaiNguyenLoi",
            "Form7_1_CongCu_SucKhoeCSDL__lamMoi_ToolStripMenuItem",
            "Form7_1_CongCu_SucKhoeCSDL__pictureBox2",
            "Form7_1_CongCu_SucKhoeCSDL__pictureBox3",
            "Form7_1_CongCu_SucKhoeCSDL__toolStripStatusLabel1_ThoiGianKhaiThac",
            "Form4_2_KhenThuong_CaNhan__capNhatThongTinKhenThuong_ToolStripMenuItem",
            "Form4_4_KhenThuong_CaNhanNamCu__capNhatThongTinKhenThuong_ToolStripMenuItem",
            "Form4_2_KhenThuong_CaNhan__khoiPhucDuLieuKhenThuong_ToolStripMenuItem",
            "Form4_2_KhenThuong_CaNhan__kryptonButton_GoiFromChiTietKhenThuong",
            "Form4_4_KhenThuong_CaNhanNamCu__kryptonButton_GoiFromChiTietKhenThuong",
            "Form4_2_KhenThuong_CaNhan__kryptonButton_LamMoiCacOTimKiem",
            "Form4_4_KhenThuong_CaNhanNamCu__kryptonButton_LamMoiCacOTimKiem",
            "Form4_2_KhenThuong_CaNhan__lamMoi_ToolStripMenuItem",
            "Form4_4_KhenThuong_CaNhanNamCu__lamMoi_ToolStripMenuItem",
            "Form4_2_KhenThuong_CaNhan__phanTichKhenThuong_ToolStripMenuItem",
            "Form4_2_KhenThuong_CaNhan__saoLuuToanBoDuLieuKhenThuong_toolStripMenuItem",
            "Form4_2_KhenThuong_CaNhan__thongKeKhenThuong_ToolStripMenuItem",
            "Form4_2_KhenThuong_CaNhan__toolStripMenuItem_LuuKetQuaThiDuaTheoNam",
            "Form4_2_KhenThuong_CaNhan__toolStripMenuItem_XuatToanBoDanhSachRaTepExcel",
            "Form4_2_KhenThuong_CaNhan__toolStripStatusLabel1",
            "Form4_4_KhenThuong_CaNhanNamCu__toolStripStatusLabel1",
            "Form4_2_KhenThuong_CaNhan__xoaTimKiem_ToolStripMenuItem",
            "Form4_4_KhenThuong_CaNhanNamCu__xoaTimKiem_ToolStripMenuItem",
            "Form4_2_KhenThuong_CaNhan__xoaToanBoDuLieu_ToolStripMenuItem",
            "Form4_2_KhenThuong_CaNhan__xuatDuLieuRaTepExcel_ToolStripMenuItem",
            "Form4_4_KhenThuong_CaNhanNamCu__xuatDuLieuRaTepExcel_ToolStripMenuItem",
            "Form4_6_KhenThuong_ChiTiet__kryptonButton3_DongForm",
            "Form4_6_KhenThuong_ChiTiet__kryptonButton_Sua",
            "Form4_6_KhenThuong_ChiTiet__kryptonButton_Them",
            "Form4_6_KhenThuong_ChiTiet__kryptonButton_Xoa",
            "Form4_6_KhenThuong_ChiTiet__toolStripStatusLabel1",
            "Form3_9_ThiDua_TinhPhanLoaiThang__kryptonButton1_Dong",
            "Form3_9_ThiDua_TinhPhanLoaiThang__kryptonButton1_TinhToan",
            "Form3_9_ThiDua_TinhPhanLoaiThang__kryptonButton_LamMoiCacOTimKiem",
            "Form3_9_ThiDua_TinhPhanLoaiThang__lamMoi_ToolStripMenuItem",
            "Form3_9_ThiDua_TinhPhanLoaiThang__pictureBox3",
            "Form3_9_ThiDua_TinhPhanLoaiThang__toolStripStatusLabel1",
            "Form3_9_ThiDua_TinhPhanLoaiThang__troVeThongKe_ToolStripMenuItem",
            "Form3_9_ThiDua_TinhPhanLoaiThang__xuatDuLieu_ToolStripMenuItem",
            "Form3_12_ThiDua_XoaThongKeNangCao__btn_XoaDuLieuThongKe",
            "Form3_12_ThiDua_XoaThongKeNangCao__pictureBox2",
            "Form3_10_ThiDua_XuatExcelTinhToan__kryptonButton_TaoTepExcel",
            "Form1_7_HeThong_ThongTinNguoiDung__kryptonButton1_DongFrom",
            "Form1_7_HeThong_ThongTinNguoiDung__pictureBox2_AnhDaiDienAdmin",
            "Form1_2_HeThong_DangKyTaiKhoan__PictureBox1",
            "Form1_2_HeThong_DangKyTaiKhoan__btn_Luu",
            "Form1_2_HeThong_DangKyTaiKhoan__btn_Thoat",
            "Form1_2_HeThong_DangKyTaiKhoan__kryptonButton1_ThemAnhDaiDien",
            "Form1_2_HeThong_DangKyTaiKhoan__pictureBox2",
            "Form1_2_HeThong_DangKyTaiKhoan__pictureBox2_AnhDaiDienAdmin",
            "Form1_2_HeThong_DangKyTaiKhoan__pictureBox2_ThongTin_DKTK",
            "Form6_12_CaiDat_BoQuaCanhBaoTyLe__kryptonButton1_DongFrom",
            "Form6_9_CaiDat_TyLeBanChiHuy__kryptonButton_LuuTyLeBCHE09",
            "Form6_9_CaiDat_TyLeBanChiHuy__toolStripStatusLabel1",
            "Form5_2_BaNhat_QuanLy__ToolStripMenuItem_XuatDanhSach",
            "Form5_2_BaNhat_QuanLy__kryptonButton1_ThanhTichTapThe",
            "Form5_2_BaNhat_QuanLy__kryptonButton1_Thoat",
            "Form5_2_BaNhat_QuanLy__kryptonButton2_GiamCoChuRichText",
            "Form5_2_BaNhat_QuanLy__kryptonButton2_TangCoChuRichText",
            "Form5_2_BaNhat_QuanLy__kryptonButton_LamMoiCacOTimKiem",
            "Form5_2_BaNhat_QuanLy__kryptonButton_LuuDataDeNghi",
            "Form5_2_BaNhat_QuanLy__kryptonButton_RefershCSDL",
            "Form5_2_BaNhat_QuanLy__lamMoiHeThong",
            "Form5_2_BaNhat_QuanLy__toolStripMenuItem5_XuatDanhSachGoc",
            "Form5_2_BaNhat_QuanLy__toolStripMenuItem_MoSoVang",
            "Form5_2_BaNhat_QuanLy__toolStripMenuItem_NhapDuLieu",
            "Form5_2_BaNhat_QuanLy__toolStripMenuItem_ThiDuaTapThe",
            "Form5_2_BaNhat_QuanLy__toolStripMenuItem_ToTrinhBaNhat",
            "Form5_2_BaNhat_QuanLy__toolStripMenuItem_XoaChonTatCa",
            "Form5_2_BaNhat_QuanLy__toolStripMenuItem_luuVaoSoVang",
            "Form5_2_BaNhat_QuanLy__toolStripStatusLabel1",
            "Form5_2_BaNhat_QuanLy__xoaTimKiem",
            "Form5_4_BaNhat_TomTatThanhTich__kryptonButton2_GiamCoChuRichText",
            "Form5_4_BaNhat_TomTatThanhTich__kryptonButton2_TangCoChuRichText",
            "Form5_4_BaNhat_TomTatThanhTich__kryptonButton_LuuDataDeNghi",
            "Form5_4_BaNhat_TomTatThanhTich__pictureBox1",
            "Form5_4_BaNhat_TomTatThanhTich__toolStripStatusLabel1_SoLuongKyTu",
            "Form5_3_BaNhat_SoVang__ToolStripMenuItem_XuatDanhSach",
            "Form5_3_BaNhat_SoVang__kryptonButton1_Thoat",
            "Form5_3_BaNhat_SoVang__kryptonButton1_XoaCBCS",
            "Form5_3_BaNhat_SoVang__kryptonButton_LamMoiCacOTimKiem",
            "Form5_3_BaNhat_SoVang__kryptonButton_LuuDataSoVang",
            "Form5_3_BaNhat_SoVang__kryptonButton_RefershCSDL",
            "Form5_3_BaNhat_SoVang__lamMoiHeThong",
            "Form5_3_BaNhat_SoVang__toolStripMenuItem4_NhapDataVaoCSDL",
            "Form5_3_BaNhat_SoVang__toolStripMenuItem_ThoatTrang",
            "Form5_3_BaNhat_SoVang__toolStripMenuItem_XoaChonTatCa",
            "Form5_3_BaNhat_SoVang__toolStripMenuItem_XuatSoVangGoc",
            "Form5_3_BaNhat_SoVang__toolStripStatusLabel1_ThongBao",
            "Form5_3_BaNhat_SoVang__xoaTimKiem",
            "Form6_10_CaiDat_TyLeBaNhat__btnLuu",
            "Form3_4_ThiDua_CaNhanNamCu__dongFomTroVeFrom15ToolStripMenuItem",
            "Form3_4_ThiDua_CaNhanNamCu__huongDan_ToolStripMenuItem",
            "Form3_4_ThiDua_CaNhanNamCu__kryptonButton1_XemKetQuaThiDuaTapThe",
            "Form3_4_ThiDua_CaNhanNamCu__kryptonButton_CapNhat",
            "Form3_4_ThiDua_CaNhanNamCu__kryptonButton_LamMoiCacOTimKiem",
            "Form3_4_ThiDua_CaNhanNamCu__kryptonButton_XuatData",
            "Form3_4_ThiDua_CaNhanNamCu__lamMoiTrangToolStripMenuItem",
            "Form3_4_ThiDua_CaNhanNamCu__toolStripMenuItem_XoaCSDL",
            "Form3_4_ThiDua_CaNhanNamCu__toolStripMenuItem_XoaTimKiem",
            "Form3_4_ThiDua_CaNhanNamCu__toolStripStatusLabel1",
            "Form3_4_ThiDua_CaNhanNamCu__xoaTimKiem_ToolStripMenuItem",
            "Form3_4_ThiDua_CaNhanNamCu__xuatDuLieuTepExcel_ToolStripMenuItem",
            "Form3_4_ThiDua_CaNhanNamCu__xuatDuLieuToolStripMenuItem",
            "Form6_3_CaiDat_DonViTrucThuoc__kryptonButton1_Sua",
            "Form6_3_CaiDat_DonViTrucThuoc__kryptonButton1_Them",
            "Form6_3_CaiDat_DonViTrucThuoc__kryptonButton1_Xoa",
            "Form7_4_CongCu_XuatTepPdf__pictureBox2",
            "Form7_4_CongCu_XuatTepPdf__kryptonButton_XuatTepPdf",
            "Form7_4_CongCu_XuatTepPdf__toolStripStatusLabel1_TongCongTepPdf",
            "Form4_3_KhenThuong_TapThe__kryptonButton2_GiamCoChuRichText",
            "Form4_3_KhenThuong_TapThe__kryptonButton2_TangCoChuRichText",
            "Form4_3_KhenThuong_TapThe__kryptonButton_LamMoiCacOTimKiem",
            "Form4_3_KhenThuong_TapThe__kryptonButton_SuaVaLuuKhenThuong",
            "Form4_3_KhenThuong_TapThe__kryptonButton_ThemKhenThuong",
            "Form4_3_KhenThuong_TapThe__kryptonButton_XoaKhenThuong",
            "Form4_3_KhenThuong_TapThe__pictureBox1",
            "Form4_3_KhenThuong_TapThe__toolStripStatusLabel1",
            "Form4_3_KhenThuong_TapThe__xoaTimKiem_ToolStripMenuItem",
            "Form4_3_KhenThuong_TapThe__xoaToanBoDuLieu_ToolStripMenuItem",
            "Form4_3_KhenThuong_TapThe__xuatDuLieuRaTepExcel_ToolStripMenuItem",
            "Form1_6_HeThong_TrangChu__kryptonButton1_TomTatThanhTich",
            "Form1_6_HeThong_TrangChu__kryptonButton1_XuatTepPdf",
            "Form1_6_HeThong_TrangChu__kryptonButton_KiemTraTLvaQS",
            "Form1_6_HeThong_TrangChu__kryptonButton_MayTinh",
            "Form1_6_HeThong_TrangChu__kryptonButton_MoThuMuc",
            "Form1_6_HeThong_TrangChu__kryptonButton_Refresh",
            "Form1_6_HeThong_TrangChu__kryptonButton_XuatPhieu",
            "Form1_6_HeThong_TrangChu__kryptonButton_XuatTatCa",
            "Form1_6_HeThong_TrangChu__kryptonButton_XuatTrinhKy",
            "Form1_6_HeThong_TrangChu__pictureBox2",
            "Form1_6_HeThong_TrangChu__toolStripStatusLabel1",
            "Form4_5_KhenThuong_TapTheNamCu__kryptonButton2_GiamCoChuRichText",
            "Form4_5_KhenThuong_TapTheNamCu__kryptonButton2_TangCoChuRichText",
            "Form4_5_KhenThuong_TapTheNamCu__kryptonButton_LamMoiCacOTimKiem",
            "Form4_5_KhenThuong_TapTheNamCu__kryptonButton_SuaVaLuuKhenThuong",
            "Form4_5_KhenThuong_TapTheNamCu__kryptonButton_ThemKhenThuong",
            "Form4_5_KhenThuong_TapTheNamCu__kryptonButton_XoaKhenThuong",
            "Form4_5_KhenThuong_TapTheNamCu__toolStripStatusLabel1",
            "Form4_5_KhenThuong_TapTheNamCu__xoaTimKiem_ToolStripMenuItem",
            "Form4_5_KhenThuong_TapTheNamCu__xoaToanBoDuLieu_ToolStripMenuItem",
            "Form4_5_KhenThuong_TapTheNamCu__xuatDuLieuRaTepExcel_ToolStripMenuItem",
            "Form4_1_KhenThuong_Vo__quanLyKhenThuongNamCu_ToolStripMenuItem",
            "Form4_1_KhenThuong_Vo__quanLyKhenThuongNamHienTai_ToolStripMenuItem",
            "Form4_1_KhenThuong_Vo__toolStripMenuItem_KhenThuongCBCSNamHienTai",
            "Form4_1_KhenThuong_Vo__toolStripMenuItem_KhenThuongTapTheNamHienTai",
            "Form4_1_KhenThuong_Vo__toolStripMenuItem_QuanLyKhenThuongCBCSNamCu",
            "Form4_1_KhenThuong_Vo__toolStripMenuItem_QuanLyKhenThuongTapTheNamCu",
            "Form3_1_ThiDua_Vo__quanLyThiDuaCBCSNamCu_ToolStripMenuItem",
            "Form3_1_ThiDua_Vo__quanLyThiDuaCBCS_ToolStripMenuItem",
            "Form3_1_ThiDua_Vo__quanLyThiDuaNamCu_ToolStripMenuItem",
            "Form3_1_ThiDua_Vo__quanLyThiDuaNamHienTai_ToolStripMenuItem",
            "Form3_1_ThiDua_Vo__quanLyThiDuaTapTheNamCu_ToolStripMenuItem",
            "Form3_1_ThiDua_Vo__quanLyThiDuaTapThe_ToolStripMenuItem",
            "Form3_6_ThiDua_XemTapTheNamCu__kryptonButton1_CapNhat",
            "Form3_6_ThiDua_XemTapTheNamCu__kryptonButton_Dong",
            "Form3_6_ThiDua_XemTapTheNamCu__kryptonButton_XuatTepExcel",
            "Form3_6_ThiDua_XemTapTheNamCu__toolStripLabel1",
            "Form5_1_BaNhat_Vo__quanLySoVangThiDuaBaNhat_ToolStripMenuItem",
            "Form5_1_BaNhat_Vo__quanLyThiDuaBaNhat_ToolStripMenuItem",
            "Form5_4_BaNhat_TomTatThanhTichTapThe__kryptonButton2_GiamCoChuRichText",
            "Form5_4_BaNhat_TomTatThanhTichTapThe__kryptonButton2_TangCoChuRichText",
            "Form5_4_BaNhat_TomTatThanhTichTapThe__kryptonButton_LuuDataDeNghi",
            "Form5_4_BaNhat_TomTatThanhTichTapThe__pictureBox1",
            "Form5_4_BaNhat_TomTatThanhTichTapThe__toolStripStatusLabel1_SoLuongKyTu",
            "Form6_6_CaiDat_TinhThanhPho__kryptonButton1_NhapData",
            "Form6_6_CaiDat_TinhThanhPho__kryptonButton1_Sua",
            "Form6_6_CaiDat_TinhThanhPho__kryptonButton1_Them",
            "Form6_6_CaiDat_TinhThanhPho__kryptonButton1_Xoa",
            "Form6_6_CaiDat_TinhThanhPho__kryptonButton1_XuatData",
            "Form3_13_ThiDua_DongBoNamTruoc__kryptonButton_DongBoDuLieuNamCuVaoCSDLHienTai",
            "Form3_13_ThiDua_DongBoNamTruoc__kryptonButton_HuongDanSuDung",
            "Form3_13_ThiDua_DongBoNamTruoc__pictureBox1",
            "Form3_5_ThiDua_TapTheNamCu__kryptonButton1_LamMoi",
            "Form3_5_ThiDua_TapTheNamCu__kryptonButton_CapNhatThiDuaTapTheNamCu",
            "Form3_5_ThiDua_TapTheNamCu__kryptonButton_XoaThiDuaTapThe",
            "Form3_5_ThiDua_TapTheNamCu__toolStripStatusLabel1",
            "Form3_5_ThiDua_TapTheNamCu__xoaTimKiem_ToolStripMenuItem",
            "Form3_5_ThiDua_TapTheNamCu__xoaToanBoDuLieu_ToolStripMenuItem",
            "Form3_5_ThiDua_TapTheNamCu__xuatDuLieuRaTepExcel_ToolStripMenuItem",
            "Form1_3_HeThong_QuenMatKhau__PictureBox2",
            "Form2_3_PhanLoai_NhapCBCS__btnThemMoi",
            "Form2_3_PhanLoai_NhapCBCS__diChuyenLen_ToolStripMenuItem",
            "Form2_3_PhanLoai_NhapCBCS__diChuyenXuong_ToolStripMenuItem",
            "Form2_3_PhanLoai_NhapCBCS__dongFrom_ToolStripMenuItem",
            "Form2_3_PhanLoai_NhapCBCS__kryptonButton1_DiChuyenDataCBCSLen",
            "Form2_3_PhanLoai_NhapCBCS__kryptonButton1_DiChuyenDataCBCSXuong",
            "Form2_3_PhanLoai_NhapCBCS__kryptonButton1_DongForm",
            "Form2_3_PhanLoai_NhapCBCS__kryptonButton_LamMoiCacOTimKiem",
            "Form2_3_PhanLoai_NhapCBCS__kryptonButton_RefershCSDL",
            "Form2_3_PhanLoai_NhapCBCS__lamMoiTrang_ToolStripMenuItem",
            "Form2_3_PhanLoai_NhapCBCS__nhapDuLieuTuTepExcel_ToolStripMenuItem",
            "Form2_3_PhanLoai_NhapCBCS__toolStripStatusLabel1",
            "Form2_3_PhanLoai_NhapCBCS__xoaTimKiem_ToolStripMenuItem",
            "Form2_3_PhanLoai_NhapCBCS__xuatTepMau_ToolStripMenuItem",
            "Form6_11_CaiDat_TyLeXetThiDuaNam__kryptonButton1_LuuVaDongForm",
            "Form3_8_ThiDua_KetQuaTuan__kryptonButton_CapNhat",
            "Form6_7_CaiDat_LichXet__kryptonButton_DatLaiMacDinh",
            "Form6_7_CaiDat_LichXet__kryptonButton_Huy",
            "Form6_7_CaiDat_LichXet__kryptonButton_Luu",
            "Form2_2_PhanLoai_DanhSach__cBCSTrongDienQuanLy_ToolStripMenuItem",
            "Form2_2_PhanLoai_DanhSach__kryptonButton1_HuongDanThemDuLieu",
            "Form2_2_PhanLoai_DanhSach__kryptonButton_LamMoiCacOTimKiem",
            "Form2_2_PhanLoai_DanhSach__kryptonButton_LuuDataCapNhat",
            "Form2_2_PhanLoai_DanhSach__kryptonButton_RefershCSDL",
            "Form2_2_PhanLoai_DanhSach__kryptonButton_XoaDataCBCS",
            "Form2_2_PhanLoai_DanhSach__kryptonButton_XoaKetQuaPhanLoai",
            "Form2_2_PhanLoai_DanhSach__lamMoiHeThong",
            "Form2_2_PhanLoai_DanhSach__nhapKetQuaPhanLoaiTuDonVi_ToolStripMenuItem",
            "Form2_2_PhanLoai_DanhSach__phanTichDuLieuTrungTen_ToolStripMenuItem",
            "Form2_2_PhanLoai_DanhSach__themDuLieuTuFileExce_ToolStripMenuItem",
            "Form2_2_PhanLoai_DanhSach__thongTinThiDuaKhenThuongGanDay_ToolStripMenuItem",
            "Form2_2_PhanLoai_DanhSach__toolStripMenuItem_PhanTichQuanSo",
            "Form2_2_PhanLoai_DanhSach__toolStripStatusLabel1",
            "Form2_2_PhanLoai_DanhSach__xoaTimKiem",
            "Form2_2_PhanLoai_DanhSach__xoaToanBoDuLieuDSCBCS_ToolStripMenuItem",
            "Form2_2_PhanLoai_DanhSach__xuatDuLieuSangThongKe_ToolStripMenuItem",
            "Form2_2_PhanLoai_DanhSach__xuatDuLieuThiDuaRaTepExcel_ToolStripMenuItem",
            "Form6_13_CaiDat_PhienBanVaLienHe__PictureBox1",
            "Form6_13_CaiDat_PhienBanVaLienHe__kryptonButton1_Dong",
            "Form6_13_CaiDat_PhienBanVaLienHe__kryptonButton1_DongFrom",
            "Form6_13_CaiDat_PhienBanVaLienHe__pictureBox2",
            "Form6_13_CaiDat_PhienBanVaLienHe__pictureBox3",
            "Form6_13_CaiDat_PhienBanVaLienHe__pictureBox4",
            "Form7_2_CongCu_CauHinhCSDL__picLogo",
            "Form6_14_CaiDat_GoCaiDat__PictureBox3",
        };
    }
}

// ════════════════════ Phần gộp từ Module_BieuTuongMenu.cs (2026-11-30) ════════════════════
namespace PhanMemThiDua2026
{
    /// <summary>
    /// Biểu tượng 8 nút menu trái của Form1_5_HeThong_KhungChinh.
    ///  - "Hiện đại": VẼ bằng GDI+ lúc chạy (nét mảnh kiểu web, khung 24x24 nhân theo DPI) — không giải mã ảnh nào khi dựng Form1_5_HeThong_KhungChinh.
    ///    Mỗi nút có 2 bản: màu thường + màu trắng (rê chuột / nhấn / đang chọn).
    ///  - "Cổ điển": cũng VẼ (GanBieuTuongVeCoDien): màu chữ tím đậm của sidebar cổ điển, mục đang chọn => trắng.
    /// Nút được nhận ra theo Name (Trangchu, XuLyData, CaiDat, NhatKy, ThongKe, KhenThuong, HuongDan, Thoat).
    /// Mọi lỗi đều bỏ qua: nút chỉ mất biểu tượng, không ảnh hưởng chức năng.
    /// </summary>
    internal static class Module_BieuTuongMenu
    {
        private static readonly (string KhoaTen, string Loai)[] BangTen =
        {
            ("Trangchu", "TrangChu"), ("XuLyData", "DuLieu"), ("CaiDat", "CaiDat"), ("NhatKy", "NhatKy"),
            ("ThongKe", "ThongKe"), ("KhenThuong", "KhenThuong"), ("HuongDan", "HuongDan"), ("Thoat", "Thoat"),
        };
        /// <summary>Màu riêng của từng biểu tượng menu (kiểu Hiện đại, trên nền tối).</summary>
        public static Color MauRieng(string? loai) => loai switch
        {
            "TrangChu" => Color.FromArgb(96, 165, 250),     // xanh dương
            "DuLieu" => Color.FromArgb(34, 211, 238),       // xanh lơ
            "CaiDat" => Color.FromArgb(167, 139, 250),      // tím nhạt
            "NhatKy" => Color.FromArgb(52, 211, 153),       // xanh ngọc
            "ThongKe" => Color.FromArgb(251, 146, 60),      // cam
            "KhenThuong" => Color.FromArgb(250, 204, 21),   // vàng
            "HuongDan" => Color.FromArgb(244, 114, 182),    // hồng
            "Thoat" => Color.FromArgb(251, 113, 133),       // đỏ hồng
            _ => Color.FromArgb(190, 184, 228)
        };
        public static string? LoaiCuaNut(Control b)
        {
            foreach (var (k, loai) in BangTen)
                if (b.Name.Contains(k, StringComparison.OrdinalIgnoreCase)) return loai;
            return null;
        }
        // ======================================================================
        //  HIỆN ĐẠI: biểu tượng vẽ
        // ======================================================================
        private sealed class CapAnh { public Bitmap Thuong = null!, Sang = null!; }
        private static readonly ConditionalWeakTable<KryptonButton, CapAnh> _anhVe = new();
        /// <summary>Gán biểu tượng vẽ cho nút (màu thường + bản trắng khi rê chuột / nhấn).</summary>
        public static void GanBieuTuongVe(KryptonButton b, int coPx, Color mauThuong, Color mauSang)
        {
            try
            {
                string? loai = LoaiCuaNut(b);
                if (loai == null) return;
                var cap = new CapAnh { Thuong = Ve(loai, coPx, mauThuong), Sang = Ve(loai, coPx, mauSang) };
                // Gọi lại mỗi lần thu gọn / mở menu và đổi DPI => hủy cặp ảnh cũ, chỉ đăng ký Disposed 1 lần
                bool daCo = _anhVe.TryGetValue(b, out var cu);
                _anhVe.AddOrUpdate(b, cap);
                b.Values.Image = cap.Thuong;
                b.Values.ImageStates.ImageTracking = cap.Sang;
                b.Values.ImageStates.ImagePressed = cap.Sang;
                b.Values.ImageStates.ImageCheckedTracking = cap.Sang;
                b.Values.ImageStates.ImageCheckedPressed = cap.Sang;
                if (daCo) { cu!.Thuong.Dispose(); cu.Sang.Dispose(); }   // nút đã trỏ hết sang ảnh mới
                else b.Disposed += HuyAnhVe;
            }
            catch (Exception ex) { Debug.WriteLine("[BieuTuongMenu] Vẽ " + b.Name + ": " + ex.Message); }
        }
        private static void HuyAnhVe(object? sender, EventArgs e)
        {
            if (sender is KryptonButton b && _anhVe.TryGetValue(b, out var cap)) { cap.Thuong.Dispose(); cap.Sang.Dispose(); }
        }
        /// <summary>Mục đang chọn (nền tím, chữ trắng) => biểu tượng trắng; bỏ chọn => về màu thường.</summary>
        public static void DatDangChon(KryptonButton b, bool dangChon)
        {
            if (!_anhVe.TryGetValue(b, out var cap)) return;
            var anh = dangChon ? cap.Sang : cap.Thuong;
            if (!ReferenceEquals(b.Values.Image, anh)) b.Values.Image = anh;
        }
        /// <summary>Vẽ 1 biểu tượng (khung thiết kế 24x24, nét 1.8) ra ảnh vuông coPx.</summary>
        internal static Bitmap Ve(string loai, int coPx, Color mau)
            => Module_KieuIcon.Ve(coPx, mau, 1.8f, (co, m, net) => VeHinh(loai, co, m, net));

        /// <summary>Đổi kiểu biểu tượng: thay luôn cặp ảnh thường / đang chọn mà <see cref="DatDangChon"/> dùng.</summary>
        public static void DoiCapAnh(KryptonButton b, Func<Image?, Image?> doi)
        {
            if (!_anhVe.TryGetValue(b, out var cap)) return;
            cap.Thuong = (Bitmap)doi(cap.Thuong)!;
            cap.Sang = (Bitmap)doi(cap.Sang)!;
        }

        private static Bitmap VeHinh(string loai, int coPx, Color mau, float net)
        {
            coPx = Math.Max(12, coPx);
            var bmp = new Bitmap(coPx, coPx, PixelFormat.Format32bppPArgb);
            using var g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.Clear(Color.Transparent);
            g.ScaleTransform(coPx / 24f, coPx / 24f);
            using var but = new Pen(mau, net) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
            switch (loai)
            {
                case "TrangChu":   // ngôi nhà
                    g.DrawLines(but, new PointF[] { new(3f, 11.5f), new(12f, 3.8f), new(21f, 11.5f) });
                    g.DrawLines(but, new PointF[] { new(5.5f, 9.6f), new(5.5f, 20.2f), new(18.5f, 20.2f), new(18.5f, 9.6f) });
                    g.DrawLines(but, new PointF[] { new(10f, 20.2f), new(10f, 14.5f), new(14f, 14.5f), new(14f, 20.2f) });
                    break;
                case "DuLieu":     // cơ sở dữ liệu (trụ 3 tầng)
                    g.DrawEllipse(but, 5f, 3.5f, 14f, 5f);
                    g.DrawLine(but, 5f, 6f, 5f, 18f);
                    g.DrawLine(but, 19f, 6f, 19f, 18f);
                    g.DrawArc(but, 5f, 9.5f, 14f, 5f, 0f, 180f);
                    g.DrawArc(but, 5f, 15.5f, 14f, 5f, 0f, 180f);
                    break;
                case "CaiDat":     // bánh răng
                    g.DrawEllipse(but, 12f - 6f, 12f - 6f, 12f, 12f);
                    g.DrawEllipse(but, 12f - 2.6f, 12f - 2.6f, 5.2f, 5.2f);
                    using (var rang = new Pen(mau, 2.6f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                        for (int i = 0; i < 8; i++)
                        {
                            double a = i * Math.PI / 4;
                            float c = (float)Math.Cos(a), s = (float)Math.Sin(a);
                            g.DrawLine(rang, 12f + 6.6f * c, 12f + 6.6f * s, 12f + 8.6f * c, 12f + 8.6f * s);
                        }
                    break;
                case "NhatKy":     // trang nhật ký có dòng chữ
                    using (var p = BoGoc(new RectangleF(5f, 3.5f, 14f, 17f), 2.5f)) g.DrawPath(but, p);
                    g.DrawLine(but, 8.5f, 8.5f, 15.5f, 8.5f);
                    g.DrawLine(but, 8.5f, 12.2f, 15.5f, 12.2f);
                    g.DrawLine(but, 8.5f, 15.9f, 12.8f, 15.9f);
                    break;
                case "ThongKe":    // biểu đồ cột
                    g.DrawLine(but, 3.8f, 20.2f, 20.2f, 20.2f);
                    using (var p = BoGoc(new RectangleF(5.5f, 12.5f, 3.4f, 7.7f), 1f)) g.DrawPath(but, p);
                    using (var p = BoGoc(new RectangleF(10.3f, 8f, 3.4f, 12.2f), 1f)) g.DrawPath(but, p);
                    using (var p = BoGoc(new RectangleF(15.1f, 4f, 3.4f, 16.2f), 1f)) g.DrawPath(but, p);
                    break;
                case "KhenThuong": // huy chương: vòng tròn ngôi sao + 2 dải ruy băng
                    g.DrawLines(but, new PointF[] { new(8.6f, 13.6f), new(7f, 21f), new(12f, 18.6f), new(17f, 21f), new(15.4f, 13.6f) });
                    g.DrawEllipse(but, 12f - 6f, 3f, 12f, 12f);
                    g.DrawPolygon(but, Sao(12f, 9f, 3.1f, 1.35f));
                    break;
                case "HuongDan":   // quyển sách mở
                    g.DrawLines(but, new PointF[] { new(12f, 7f), new(9f, 5f), new(3.5f, 5f), new(3.5f, 18f), new(9f, 18f), new(12f, 20f) });
                    g.DrawLines(but, new PointF[] { new(12f, 7f), new(15f, 5f), new(20.5f, 5f), new(20.5f, 18f), new(15f, 18f), new(12f, 20f) });
                    g.DrawLine(but, 12f, 7f, 12f, 20f);
                    break;
                case "NguoiDung":  // ô tên tài khoản: đầu + vai
                    g.DrawEllipse(but, 8.2f, 3.8f, 7.6f, 7.6f);
                    g.DrawArc(but, 4.5f, 13.2f, 15f, 14f, 200f, 140f);
                    break;
                case "KhoaMK":     // ô mật khẩu: ổ khóa
                    using (var p = BoGoc(new RectangleF(5f, 10.5f, 14f, 10f), 2.2f)) g.DrawPath(but, p);
                    g.DrawArc(but, 8f, 4f, 8f, 10f, 180f, 180f);
                    g.DrawLine(but, 8f, 9f, 8f, 10.5f);
                    g.DrawLine(but, 16f, 9f, 16f, 10.5f);
                    g.DrawLine(but, 12f, 14.3f, 12f, 16.7f);
                    break;
                case "Mat":        // hiện mật khẩu: con mắt
                case "MatTat":     // ẩn mật khẩu: con mắt có gạch chéo
                    g.DrawBezier(but, 2.5f, 12f, 6f, 5.5f, 18f, 5.5f, 21.5f, 12f);
                    g.DrawBezier(but, 2.5f, 12f, 6f, 18.5f, 18f, 18.5f, 21.5f, 12f);
                    g.DrawEllipse(but, 9.2f, 9.2f, 5.6f, 5.6f);
                    if (loai == "MatTat") g.DrawLine(but, 4f, 20f, 20f, 4f);
                    break;
                case "Thoat":      // nút nguồn: vòng tròn hở phía trên + vạch dọc
                    g.DrawArc(but, 4.4f, 5.2f, 15.2f, 15.2f, 270f + 38f, 360f - 76f);
                    g.DrawLine(but, 12f, 2.8f, 12f, 11.6f);
                    break;
            }
            return bmp;
        }
        private static GraphicsPath BoGoc(RectangleF r, float bk) => Module_HinhVe.BoGocBanKinhThuc(r, bk);
        // ======================================================================
        //  BIỂU TƯỢNG CHỨNG THƯ SỐ (thanh trên Form1_5_HeThong_KhungChinh): tấm khiên gradient xanh–tím + dấu tích trắng
        // ======================================================================
        /// <summary>Gán biểu tượng chứng thư số vẽ tay cho ô ảnh (cỡ theo chiều cao ô, nét theo DPI). Lỗi => để trống.</summary>
        public static void GanBieuTuongChungThu(PictureBox pb)
        {
            try
            {
                int co = Math.Max(16, Math.Min(pb.Height, pb.Width) - 2);
                var cu = pb.Image;
                pb.SizeMode = PictureBoxSizeMode.Zoom;
                pb.Image = VeChungThu(co);
                if (cu != null && !ReferenceEquals(cu, pb.Image)) cu.Dispose();
            }
            catch (Exception ex) { Debug.WriteLine("[BieuTuongMenu] Chứng thư: " + ex.Message); }
        }
        internal static Bitmap VeChungThu(int coPx)
        {
            coPx = Math.Max(16, coPx);
            var bmp = new Bitmap(coPx, coPx, PixelFormat.Format32bppPArgb);
            using var g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.Clear(Color.Transparent);
            g.ScaleTransform(coPx / 24f, coPx / 24f);
            // Tấm khiên
            using var khien = new GraphicsPath();
            khien.AddBezier(12f, 1.6f, 15f, 3.4f, 18.2f, 4.2f, 21f, 4.3f);
            khien.AddLine(21f, 4.3f, 21f, 11f);
            khien.AddBezier(21f, 11f, 21f, 16.6f, 17.2f, 20.4f, 12f, 22.6f);
            khien.AddBezier(12f, 22.6f, 6.8f, 20.4f, 3f, 16.6f, 3f, 11f);
            khien.AddLine(3f, 11f, 3f, 4.3f);
            khien.AddBezier(3f, 4.3f, 5.8f, 4.2f, 9f, 3.4f, 12f, 1.6f);
            khien.CloseFigure();
            using (var to = new LinearGradientBrush(new RectangleF(3f, 1.6f, 18f, 21f), Color.FromArgb(34, 197, 94), Color.FromArgb(21, 128, 61), 60f))   // xanh lá cây
                g.FillPath(to, khien);
            // Ánh sáng nhẹ nửa trái
            using (var sang = new GraphicsPath())
            {
                sang.AddBezier(12f, 1.6f, 9f, 3.4f, 5.8f, 4.2f, 3f, 4.3f);
                sang.AddLine(3f, 4.3f, 3f, 11f);
                sang.AddBezier(3f, 11f, 3f, 16.6f, 6.8f, 20.4f, 12f, 22.6f);
                sang.CloseFigure();
                using var bSang = new SolidBrush(Color.FromArgb(40, Color.White));
                g.FillPath(bSang, sang);
            }
            // Dấu tích trắng
            using var tich = new Pen(Color.White, 2.3f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
            g.DrawLines(tich, new PointF[] { new(7.6f, 12.2f), new(10.8f, 15.3f), new(16.6f, 8.8f) });
            return bmp;
        }
        // ======================================================================
        //  CỔ ĐIỂN: cũng vẽ (ảnh gốc đã bỏ khỏi exe)
        // ======================================================================
        /// <summary>
        /// Sidebar cổ điển: nền tím, rê chuột => nền lavender sáng (chữ vẫn tím đậm) nên biểu tượng KHÔNG đổi màu khi rê/nhấn;
        /// chỉ mục đang chọn (viên tím đậm, chữ trắng) mới dùng bản trắng — Module_SidebarCoDien.DatTrangThai gọi DatDangChon.
        /// </summary>
        public static void GanBieuTuongVeCoDien(int coPx, Color mau, params KryptonButton[] cacNut)
        {
            foreach (var b in cacNut)
            {
                if (b == null) continue;
                GanBieuTuongVe(b, coPx, mau, Color.White);
                if (b.Name.Contains("Thoat", StringComparison.OrdinalIgnoreCase)) continue;   // Thoát: rê chuột nền đỏ chữ trắng => giữ bản trắng
                b.Values.ImageStates.ImageTracking = null;
                b.Values.ImageStates.ImagePressed = null;
            }
        }
    }
}

// ════════════════════ Phần gộp từ Module_IconLuoi.cs (2026-11-30) ════════════════════
namespace PhanMemThiDua2026
{
    /// <summary>
    /// Biểu tượng nhỏ TỰ VẼ (thay ảnh Properties.Resources cũ: true/false, ic_star, ic_khenthuong, ic_login, ic_database,
    /// ic_save, ic_export, ic_help, ic_delete, ic_warning, ic_default, ic_user, client_account_template) — vẽ lại ĐÚNG hình dáng ảnh cũ bằng GDI+.
    ///  - Resources mỗi lần gọi đều GIẢI MÃ PNG thành ảnh mới, rồi DrawImage co/giãn ảnh cho MỖI ô MỖI lần vẽ.
    ///  - Ở đây: vẽ 1 lần theo (loại, cỡ px), lưu Bitmap 32bppPArgb DÙNG CHUNG toàn app => ô lưới chỉ còn DrawImageUnscaled,
    ///    sắc nét ở mọi DPI (vẽ vector, không phóng ảnh 16px).
    ///  - Ảnh trả về là của bộ đệm: KHÔNG Dispose (cần ảnh riêng, vd gán cho ToolStripItem, thì dùng BanSao).
    /// Dùng trong CellPainting: e.Paint(e.CellBounds, PhanNenO) rồi VeTrongO(...) — tự căn giữa dọc, không lấn ra mép ô.
    /// </summary>
    internal static class Module_IconLuoi
    {
        internal enum Loai
        {
            Dat, ChuaDat, Sao, KhenThuong,
            DangNhap, CSDL, Luu, Xuat, TroGiup, Xoa, CanhBao, MacDinh,
            NguoiDangDung, NguoiDung
        }
        // Phần nền ô khi tự vẽ icon: KHÔNG gồm Border (đường kẻ ô) và Focus (khung chấm chấm) => ô có icon không bị vẽ viền riêng
        internal const DataGridViewPaintParts PhanNenO = DataGridViewPaintParts.Background | DataGridViewPaintParts.SelectionBackground;
        private static readonly ConcurrentDictionary<int, Bitmap> _kho = new();
        /// <summary>Cỡ icon theo DPI (16px ở 96 DPI).</summary>
        internal static int CoTheoDpi(Control c, int coGoc = 16) => Math.Max(10, (int)Math.Round(coGoc * c.DeviceDpi / 96f));
        internal static Bitmap Lay(Loai loai, int coPx)
        {
            coPx = Math.Clamp(coPx, 8, 128);
            int khoa = ((int)loai << 8) | coPx;
            return _kho.GetOrAdd(khoa, _ => Ve(loai, coPx));
        }
        /// <summary>Bản sao riêng (người nhận được phép Dispose) — dùng cho menu/nút.</summary>
        internal static Bitmap BanSao(Loai loai, int coPx) => new Bitmap(Lay(loai, coPx));
        /// <summary>Vẽ icon tại x, căn giữa dọc ô; tự thu nhỏ nếu ô thấp. Trả về mép phải của icon.</summary>
        internal static int VeTrongO(Graphics g, Loai loai, Rectangle o, int x, int coPx)
        {
            int co = Math.Min(coPx, Math.Max(8, o.Height - 4));   // chừa 2px trên/dưới: không đè đường kẻ ngang
            int y = o.Y + (o.Height - co) / 2;
            g.DrawImageUnscaled(Lay(loai, co), x, y);
            return x + co;
        }

        // ---------------- Bảng màu (lấy theo ảnh cũ) ----------------
        private static readonly Color LaSang = Color.FromArgb(190, 230, 70), LaVua = Color.FromArgb(120, 185, 30), LaDam = Color.FromArgb(62, 120, 18);
        private static readonly Color CamSang = Color.FromArgb(255, 214, 160), CamVua = Color.FromArgb(240, 150, 80), CamDam = Color.FromArgb(185, 95, 35);
        private static readonly Color XamSang = Color.FromArgb(240, 240, 240), XamVua = Color.FromArgb(185, 185, 185), XamDam = Color.FromArgb(110, 110, 110);
        private static readonly Color LamSang = Color.FromArgb(150, 195, 245), LamVua = Color.FromArgb(55, 125, 215), LamDam = Color.FromArgb(25, 75, 150);

        // ---------------- Vẽ (khung thiết kế 16x16, đúng khung ảnh cũ) ----------------
        private static Bitmap Ve(Loai loai, int coPx)
        {
            var bmp = new Bitmap(coPx, coPx, PixelFormat.Format32bppPArgb);
            using var g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.Clear(Color.Transparent);
            g.ScaleTransform(coPx / 16f, coPx / 16f);
            switch (loai)
            {
                case Loai.Dat: VeDauTich(g); break;
                case Loai.ChuaDat: VeTamGiacDo(g); break;
                case Loai.Sao: VeHuyHieuSao(g); break;
                case Loai.KhenThuong: VeHuyChuong(g); break;
                case Loai.DangNhap: VeHaiNguoi(g); break;
                case Loai.CSDL:
                    VeTruCSDL(g);
                    VeMuiTenVong(g);
                    break;
                case Loai.Luu:
                    VeTruCSDL(g);
                    VeDia(g);
                    break;
                case Loai.Xuat: VeXuatExcel(g); break;
                case Loai.TroGiup: VeTroGiup(g); break;
                case Loai.Xoa: VeBangXoa(g); break;
                case Loai.CanhBao: VeThoiCanhBao(g); break;
                case Loai.NguoiDangDung: VeNguoiVaThe(g); break;
                case Loai.NguoiDung: VeNguoiAoXanh(g); break;
                default: VeDungCu(g); break;
            }
            return bmp;
        }
        // true.png: dấu tích xanh lá dày, viền xanh đậm
        private static void VeDauTich(Graphics g)
        {
            var pts = new PointF[] { new(0.8f, 8.6f), new(3.4f, 6f), new(6.2f, 8.8f), new(12.6f, 2.2f), new(15.2f, 4.8f), new(6.2f, 13.8f) };
            using var to = new LinearGradientBrush(new RectangleF(0, 2, 16, 12), LaSang, LaVua, 90f);
            using var vien = new Pen(LaDam, 0.9f) { LineJoin = LineJoin.Round };
            g.FillPolygon(to, pts);
            g.DrawPolygon(vien, pts);
        }
        // false.png: tam giác viền đỏ, lòng vàng, dấu chấm than đen
        private static void VeTamGiacDo(Graphics g)
        {
            using (var p = TamGiacBo(new PointF(8f, 0.8f), new PointF(15.4f, 14.6f), new PointF(0.6f, 14.6f), 1.2f))
            using (var to = new LinearGradientBrush(new RectangleF(0, 0, 16, 16), Color.FromArgb(250, 90, 70), Color.FromArgb(205, 30, 25), 90f))
            using (var vien = new Pen(Color.FromArgb(150, 20, 15), 0.8f))
            {
                g.FillPath(to, p);
                g.DrawPath(vien, p);
            }
            using (var p = TamGiacBo(new PointF(8f, 4.2f), new PointF(12.9f, 13.1f), new PointF(3.1f, 13.1f), 0.6f))
            using (var vang = new SolidBrush(Color.FromArgb(255, 220, 60)))
                g.FillPath(vang, p);
            using var den = new SolidBrush(Color.FromArgb(30, 30, 30));
            g.FillRectangle(den, 7.25f, 6.4f, 1.5f, 3.9f);
            g.FillRectangle(den, 7.25f, 11f, 1.5f, 1.4f);
        }
        // ic_star.png: dải băng xanh lá chữ V ở trên + ngôi sao cam bên dưới
        private static void VeHuyHieuSao(Graphics g)
        {
            using (var la = new LinearGradientBrush(new RectangleF(0, 0, 16, 8), LaSang, LaVua, 90f))
            using (var vien = new Pen(LaDam, 0.8f) { LineJoin = LineJoin.Round })
            {
                var bang = new PointF[] { new(2.6f, 0.6f), new(13.4f, 0.6f), new(13.4f, 2.6f), new(9.6f, 7.4f), new(6.4f, 7.4f), new(2.6f, 2.6f) };
                g.FillPolygon(la, bang);
                g.DrawPolygon(vien, bang);
                using var lom = new SolidBrush(LaDam);
                g.FillPolygon(lom, new PointF[] { new(5.6f, 2.6f), new(10.4f, 2.6f), new(8f, 5.6f) });
            }
            using var p = NgoiSao(8f, 10.6f, 5.3f, 2.3f);
            using var to = new LinearGradientBrush(new RectangleF(2, 5, 12, 11), CamSang, CamVua, 90f);
            using var vs = new Pen(CamDam, 0.8f) { LineJoin = LineJoin.Round };
            g.FillPath(to, p);
            g.DrawPath(vs, p);
        }
        // ic_khenthuong.png: huy chương tròn cam + 2 đuôi băng xanh lá chéo xuống hai bên
        private static void VeHuyChuong(Graphics g)
        {
            using (var la = new LinearGradientBrush(new RectangleF(0, 6, 16, 10), LaSang, LaVua, 90f))
            using (var vien = new Pen(LaDam, 0.8f) { LineJoin = LineJoin.Round })
            {
                var trai = new PointF[] { new(5f, 8.6f), new(7.6f, 10.6f), new(4.2f, 15.4f), new(3f, 13.6f), new(0.8f, 14.2f) };
                var phai = new PointF[] { new(11f, 8.6f), new(8.4f, 10.6f), new(11.8f, 15.4f), new(13f, 13.6f), new(15.2f, 14.2f) };
                g.FillPolygon(la, trai); g.DrawPolygon(vien, trai);
                g.FillPolygon(la, phai); g.DrawPolygon(vien, phai);
            }
            var o = new RectangleF(2.6f, 0.8f, 10.8f, 10.8f);
            using (var to = new LinearGradientBrush(o, CamSang, CamVua, 90f))
            using (var vien = new Pen(CamDam, 0.9f))
            {
                g.FillEllipse(to, o);
                g.DrawEllipse(vien, o);
            }
            using var vong = new Pen(Color.FromArgb(160, 205, 115, 45), 0.8f);
            g.DrawEllipse(vong, 4.7f, 2.9f, 6.6f, 6.6f);
        }
        // ic_login.png: hai người (tóc nâu, áo xanh) + mũi tên xanh lá chỉ sang phải ở góc dưới phải
        private static void VeHaiNguoi(Graphics g)
        {
            VeNguoi(g, 10.6f, 0.6f, Color.FromArgb(120, 170, 90), Color.FromArgb(70, 115, 50));   // người sau
            VeNguoi(g, 5.2f, 3.4f, Color.FromArgb(80, 140, 220), Color.FromArgb(35, 80, 160));    // người trước
            var mt = new PointF[] { new(7.6f, 10.4f), new(10.8f, 10.4f), new(10.8f, 7.8f), new(15.4f, 12.1f), new(10.8f, 16f - 0.4f), new(10.8f, 13.8f), new(7.6f, 13.8f) };
            using var to = new LinearGradientBrush(new RectangleF(7, 7, 9, 9), LaSang, LaVua, 90f);
            using var vien = new Pen(LaDam, 0.8f) { LineJoin = LineJoin.Round };
            g.FillPolygon(to, mt);
            g.DrawPolygon(vien, mt);
        }
        private static void VeNguoi(Graphics g, float cx, float y, Color ao, Color aoDam)
        {
            using (var to = new LinearGradientBrush(new RectangleF(cx - 4.6f, y + 5.4f, 9.2f, 7.2f), ao, aoDam, 90f))
            using (var vien = new Pen(aoDam, 0.7f))
            using (var p = new GraphicsPath())
            {
                p.AddArc(cx - 4.4f, y + 5.6f, 8.8f, 7f, 180f, 180f);
                p.AddLine(cx + 4.4f, y + 9.1f, cx + 4.4f, y + 12.4f);
                p.AddLine(cx + 4.4f, y + 12.4f, cx - 4.4f, y + 12.4f);
                p.CloseFigure();
                g.FillPath(to, p);
                g.DrawPath(vien, p);
            }
            using (var da = new SolidBrush(Color.FromArgb(245, 200, 160)))
            using (var vienDa = new Pen(Color.FromArgb(175, 120, 80), 0.6f))
            {
                g.FillEllipse(da, cx - 2.6f, y + 0.6f, 5.2f, 5.6f);
                g.DrawEllipse(vienDa, cx - 2.6f, y + 0.6f, 5.2f, 5.6f);
            }
            using var toc = new SolidBrush(Color.FromArgb(120, 70, 30));
            g.FillPie(toc, cx - 2.8f, y + 0.3f, 5.6f, 4.4f, 180f, 180f);
        }
        // Trụ CSDL xám (dùng chung cho ic_database và ic_save)
        private static void VeTruCSDL(Graphics g)
        {
            const float x = 0.8f, w = 11.4f, tren = 1f, cao = 12.6f, e = 3.6f;
            using var than = new GraphicsPath();
            than.AddArc(x, tren, w, e, 180f, 180f);
            than.AddLine(x + w, tren + e / 2, x + w, tren + cao - e / 2);
            than.AddArc(x, tren + cao - e, w, e, 0f, 180f);
            than.CloseFigure();
            using (var to = new LinearGradientBrush(new RectangleF(x, 0, w, 16), XamSang, XamVua, 0f))
            {
                var cb = new ColorBlend { Colors = new[] { XamVua, XamSang, XamVua, Color.FromArgb(150, 150, 150) }, Positions = new[] { 0f, 0.35f, 0.75f, 1f } };
                to.InterpolationColors = cb;
                g.FillPath(to, than);
            }
            using var vien = new Pen(XamDam, 0.8f);
            g.DrawPath(vien, than);
            using (var mat = new SolidBrush(Color.FromArgb(225, 225, 225))) g.FillEllipse(mat, x, tren, w, e);
            g.DrawEllipse(vien, x, tren, w, e);
            using var ke = new Pen(Color.FromArgb(140, 140, 140), 0.6f);
            g.DrawArc(ke, x, tren + 3.6f, w, e, 0f, 180f);
            g.DrawArc(ke, x, tren + 7.2f, w, e, 0f, 180f);
        }
        // ic_database.png: 2 mũi tên vòng xanh lá ở góc dưới phải
        private static void VeMuiTenVong(Graphics g)
        {
            using var nen = new Pen(LaDam, 3.2f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
            using var la = new Pen(LaSang, 1.7f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
            var o = new RectangleF(7.4f, 7.4f, 7.2f, 7.2f);
            foreach (var but in new[] { nen, la })
            {
                g.DrawArc(but, o, 200f, 110f);
                g.DrawArc(but, o, 20f, 110f);
            }
            using var dau = new SolidBrush(LaVua);
            using var vien = new Pen(LaDam, 0.6f) { LineJoin = LineJoin.Round };
            var d1 = new PointF[] { new(13.2f, 6.2f), new(15.8f, 8.8f), new(12.2f, 9.6f) };
            var d2 = new PointF[] { new(8.8f, 15.8f), new(6.2f, 13.2f), new(9.8f, 12.4f) };
            g.FillPolygon(dau, d1); g.DrawPolygon(vien, d1);
            g.FillPolygon(dau, d2); g.DrawPolygon(vien, d2);
        }
        // ic_save.png: đĩa mềm xanh dương ở góc dưới phải
        private static void VeDia(Graphics g)
        {
            var o = new RectangleF(7.2f, 7.2f, 8.4f, 8.4f);
            using (var to = new LinearGradientBrush(o, LamSang, LamVua, 90f))
            using (var vien = new Pen(LamDam, 0.8f))
            {
                g.FillRectangle(to, o);
                g.DrawRectangle(vien, o.X, o.Y, o.Width, o.Height);
            }
            using var trang = new SolidBrush(Color.White);
            g.FillRectangle(trang, 9f, 7.6f, 4.8f, 3f);
            g.FillRectangle(trang, 9.2f, 12f, 4.4f, 3.2f);
            using var lam = new SolidBrush(LamVua);
            g.FillRectangle(lam, 10.2f, 12.6f, 1.3f, 2.2f);
        }
        // ic_export.png: tờ giấy xanh nhạt (mép cuộn) + ô Excel xanh lá có chữ X ở góc dưới phải
        private static void VeXuatExcel(Graphics g)
        {
            using (var p = new GraphicsPath())
            {
                p.AddLine(2.6f, 1f, 14.4f, 1f);
                p.AddLine(14.4f, 1f, 14.4f, 3f);
                p.AddLine(12.4f, 3f, 12.4f, 12.6f);
                p.AddLine(12.4f, 12.6f, 0.8f, 12.6f);
                p.AddLine(0.8f, 12.6f, 2.6f, 10.6f);
                p.CloseFigure();
                using var to = new LinearGradientBrush(new RectangleF(0, 0, 16, 13), Color.FromArgb(240, 248, 255), Color.FromArgb(200, 225, 250), 0f);
                using var vien = new Pen(LamVua, 0.8f) { LineJoin = LineJoin.Round };
                g.FillPath(to, p);
                g.DrawPath(vien, p);
            }
            var o = new RectangleF(6.6f, 6.6f, 8.8f, 8.8f);
            using (var trang = new SolidBrush(Color.White)) g.FillRectangle(trang, o);
            using (var xanh = new Pen(Color.FromArgb(30, 125, 55), 1.3f))
                g.DrawRectangle(xanh, o.X, o.Y, o.Width, o.Height);
            using var x = new Pen(Color.FromArgb(30, 125, 55), 1.5f) { StartCap = LineCap.Square, EndCap = LineCap.Square };
            g.DrawLine(x, 8.8f, 8.8f, 13.2f, 13.2f);
            g.DrawLine(x, 13.2f, 8.8f, 8.8f, 13.2f);
        }
        // ic_help.png: hình tròn xanh dương có vòng trắng bên trong và dấu hỏi trắng
        private static void VeTroGiup(Graphics g)
        {
            var o = new RectangleF(0.7f, 0.7f, 14.6f, 14.6f);
            using (var to = new LinearGradientBrush(o, LamSang, LamVua, 90f))
            using (var vien = new Pen(LamDam, 0.9f))
            {
                g.FillEllipse(to, o);
                g.DrawEllipse(vien, o);
            }
            using (var vong = new Pen(Color.FromArgb(220, 255, 255, 255), 0.8f))
                g.DrawEllipse(vong, 2.3f, 2.3f, 11.4f, 11.4f);
            using var but = new Pen(Color.White, 1.8f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
            using (var p = new GraphicsPath())
            {
                p.AddArc(5.6f, 4f, 4.8f, 4.4f, 190f, 250f);
                p.AddLine(9.3f, 8.1f, 8f, 9.2f);
                p.AddLine(8f, 9.2f, 8f, 9.8f);
                g.DrawPath(but, p);
            }
            using var cham = new SolidBrush(Color.White);
            g.FillEllipse(cham, 7f, 11f, 2f, 2f);
        }
        // ic_delete.png: bảng (tiêu đề xanh, ô trắng kẻ xanh nhạt) + hình tròn đỏ có gạch trắng ở góc dưới phải
        private static void VeBangXoa(Graphics g)
        {
            var o = new RectangleF(0.6f, 1f, 14f, 12f);
            using (var trang = new SolidBrush(Color.White)) g.FillRectangle(trang, o);
            using (var tieuDe = new LinearGradientBrush(new RectangleF(o.X, o.Y, o.Width, 3f), LamSang, LamVua, 90f))
                g.FillRectangle(tieuDe, o.X, o.Y, o.Width, 3f);
            using (var ke = new Pen(Color.FromArgb(170, 200, 235), 0.6f))
            {
                foreach (float xk in new[] { 4.2f, 7.8f, 11.2f }) g.DrawLine(ke, xk, o.Y + 3f, xk, o.Bottom);
                foreach (float yk in new[] { 6.6f, 9.8f }) g.DrawLine(ke, o.X, yk, o.Right, yk);
            }
            using (var vien = new Pen(LamVua, 0.8f)) g.DrawRectangle(vien, o.X, o.Y, o.Width, o.Height);
            var tron = new RectangleF(8.2f, 8.2f, 7.4f, 7.4f);
            using (var to = new LinearGradientBrush(tron, Color.FromArgb(250, 100, 90), Color.FromArgb(200, 25, 25), 90f))
            using (var vienDo = new Pen(Color.FromArgb(140, 15, 15), 0.8f))
            {
                g.FillEllipse(to, tron);
                g.DrawEllipse(vienDo, tron);
            }
            using var gach = new SolidBrush(Color.White);
            g.FillRectangle(gach, 9.8f, 11.2f, 4.2f, 1.4f);
        }
        // ic_warning.png: hình thoi vàng cam, chấm than xanh đậm
        private static void VeThoiCanhBao(Graphics g)
        {
            using (var p = new GraphicsPath())
            {
                p.AddPolygon(new PointF[] { new(8f, 0.6f), new(15.4f, 8f), new(8f, 15.4f), new(0.6f, 8f) });
                using var to = new LinearGradientBrush(new RectangleF(0, 0, 16, 16), Color.FromArgb(255, 235, 140), Color.FromArgb(245, 175, 30), 90f);
                using var vien = new Pen(Color.FromArgb(200, 125, 10), 0.9f) { LineJoin = LineJoin.Round };
                g.FillPath(to, p);
                g.DrawPath(vien, p);
            }
            using var cham = new SolidBrush(Color.FromArgb(30, 40, 120));
            g.FillRectangle(cham, 7.2f, 3.6f, 1.6f, 6.2f);
            g.FillRectangle(cham, 7.2f, 11f, 1.6f, 1.6f);
        }
        // ic_default.png: cờ lê xám + tua vít cán xanh bắt chéo
        private static void VeDungCu(Graphics g)
        {
            using (var vien = new Pen(XamDam, 3.2f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
            using (var than = new Pen(Color.FromArgb(205, 205, 205), 1.8f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
            {
                // cờ lê: thân chéo từ trên-trái xuống dưới-phải
                g.DrawLine(vien, 3.4f, 3.4f, 11.6f, 11.6f);
                g.DrawLine(than, 3.4f, 3.4f, 11.6f, 11.6f);
                // tua vít: thân kim loại chéo từ trên-phải
                g.DrawLine(vien, 14.4f, 1.6f, 8.6f, 7.4f);
                g.DrawLine(than, 14.4f, 1.6f, 8.6f, 7.4f);
            }
            // đầu cờ lê: vòng xám có khe
            using (var dau = new SolidBrush(Color.FromArgb(200, 200, 200)))
            using (var vien = new Pen(XamDam, 0.8f))
            {
                g.FillEllipse(dau, 0.6f, 0.6f, 5.6f, 5.6f);
                g.DrawEllipse(vien, 0.6f, 0.6f, 5.6f, 5.6f);
            }
            using (var khe = new SolidBrush(Color.Transparent))
            {
                var cu = g.CompositingMode;
                g.CompositingMode = CompositingMode.SourceCopy;
                g.FillPolygon(khe, new PointF[] { new(0.2f, 2.6f), new(2.6f, 0.2f), new(4.2f, 1.8f), new(1.8f, 4.2f) });
                g.CompositingMode = cu;
            }
            // cán xanh dương của 2 dụng cụ
            using var canVien = new Pen(LamDam, 3.8f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
            using var can = new Pen(Color.FromArgb(80, 160, 235), 2.4f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
            g.DrawLine(canVien, 11.6f, 11.6f, 14.2f, 14.2f);
            g.DrawLine(can, 11.6f, 11.6f, 14.2f, 14.2f);
            g.DrawLine(canVien, 8f, 8f, 2.4f, 13.6f);
            g.DrawLine(can, 8f, 8f, 2.4f, 13.6f);
        }
        // ic_user.png: một người áo xanh lá, cổ áo trắng
        private static void VeNguoiAoXanh(Graphics g)
            => VeBanThan(g, 8f, 0.3f, 1f, Color.FromArgb(160, 215, 20), Color.FromArgb(66, 138, 0), Color.White);
        // client_account_template.png: thẻ hồ sơ viền xanh dương phía sau + người áo xám phía trước
        private static void VeNguoiVaThe(Graphics g)
        {
            using (var nen = new SolidBrush(Color.White))
            using (var vien = new Pen(Color.FromArgb(10, 124, 184), 1.1f) { LineJoin = LineJoin.Round })
            {
                g.FillRectangle(nen, 6.6f, 0.7f, 8.7f, 11f);
                g.DrawRectangle(vien, 6.6f, 0.7f, 8.7f, 11f);
            }
            using (var xam = new SolidBrush(Color.FromArgb(185, 185, 190)))
            using (var lam = new SolidBrush(Color.FromArgb(20, 200, 245)))
            {
                g.FillRectangle(xam, 8.4f, 2.4f, 3f, 1.2f);
                g.FillRectangle(lam, 12.2f, 2.2f, 1.6f, 1.6f);
                g.FillRectangle(lam, 8.4f, 5f, 5.4f, 1.8f);
                g.FillRectangle(xam, 8.4f, 8.2f, 5.4f, 1.1f);
            }
            VeBanThan(g, 5.1f, 2.2f, 0.9f, Color.FromArgb(135, 135, 140), Color.FromArgb(80, 80, 84), Color.FromArgb(40, 40, 44));
        }
        /// <summary>Nửa thân người: tóc nâu, mặt vàng nhạt, áo bo vai. (cx, y) = giữa đỉnh đầu; tl = tỷ lệ so với ic_user.png.</summary>
        private static void VeBanThan(Graphics g, float cx, float y, float tl, Color ao, Color aoDam, Color coAo)
        {
            var cu = g.Save();
            g.TranslateTransform(cx, y);
            g.ScaleTransform(tl, tl);
            using (var than = new GraphicsPath())
            {
                than.AddBezier(-5f, 14f, -5.4f, 9.4f, -4.2f, 7.6f, -1.8f, 7.4f);
                than.AddLine(-1.8f, 7.4f, 1.8f, 7.4f);
                than.AddBezier(1.8f, 7.4f, 4.2f, 7.6f, 5.4f, 9.4f, 5f, 14f);
                than.CloseFigure();
                using var to = new LinearGradientBrush(new RectangleF(-6f, 7f, 12f, 8f), ao, aoDam, 90f);
                using var vien = new Pen(aoDam, 0.8f) { LineJoin = LineJoin.Round };
                g.FillPath(to, than);
                g.DrawPath(vien, than);
            }
            using (var co = new SolidBrush(coAo))
                g.FillPolygon(co, new PointF[] { new(-1.8f, 7.4f), new(1.8f, 7.4f), new(0f, 11f) });
            using (var toc = new LinearGradientBrush(new RectangleF(-3.2f, -0.2f, 6.4f, 7f), Color.FromArgb(176, 112, 24), Color.FromArgb(98, 44, 6), 0f))
                g.FillEllipse(toc, -3f, 0f, 6f, 6.6f);
            using (var mat = new LinearGradientBrush(new RectangleF(-2.6f, 2.4f, 5.2f, 6.2f), Color.FromArgb(255, 226, 160), Color.FromArgb(205, 155, 85), 45f))
                g.FillEllipse(mat, -2.2f, 2.7f, 4.4f, 5.4f);
            g.Restore(cu);
        }
        // ---------------- Tiện ích hình ----------------
        private static GraphicsPath NgoiSao(float cx, float cy, float rNgoai, float rTrong)
        {
            var pts = new PointF[10];
            for (int i = 0; i < 10; i++)
            {
                double goc = -Math.PI / 2 + i * Math.PI / 5;
                float r = (i % 2 == 0) ? rNgoai : rTrong;
                pts[i] = new PointF(cx + (float)(r * Math.Cos(goc)), cy + (float)(r * Math.Sin(goc)));
            }
            var p = new GraphicsPath();
            p.AddPolygon(pts);
            return p;
        }
        private static GraphicsPath TamGiacBo(PointF a, PointF b, PointF c, float bk)
        {
            // Tam giác bo nhẹ góc: nối các điểm lùi vào từ đỉnh bằng đường cong Bezier qua đỉnh
            var dinh = new[] { a, b, c };
            var p = new GraphicsPath();
            for (int i = 0; i < 3; i++)
            {
                PointF truoc = dinh[(i + 2) % 3], d = dinh[i], sau = dinh[(i + 1) % 3];
                PointF p1 = LuiVe(d, truoc, bk), p2 = LuiVe(d, sau, bk);
                p.AddBezier(p1, d, d, p2);
            }
            p.CloseFigure();
            return p;
        }
        private static PointF LuiVe(PointF tu, PointF den, float d)
        {
            float dx = den.X - tu.X, dy = den.Y - tu.Y;
            float l = MathF.Sqrt(dx * dx + dy * dy);
            return l < 0.001f ? tu : new PointF(tu.X + dx / l * d, tu.Y + dy / l * d);
        }
    }
}

// ════════════════════ Phần gộp từ Module_BieuTuongTabDuLieu.cs (2026-12-09) ════════════════════
namespace PhanMemThiDua2026
{
    //TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026
    // Biểu tượng tự vẽ (GDI+, không dùng ảnh nhúng) cho 2 tab của Form2_1_PhanLoai_Vo:
    //   Tab 1 "Xét thi đua tháng/năm": lá cờ đỏ phấp phới trên cột, có sao vàng nhỏ giữa cờ.
    //   Tab 2 "Xét thi đua Ba nhất"  : ngôi sao vàng lớn có viền.
    internal static class Module_BieuTuongTabDuLieu
    {
        public static Bitmap VeCoDo(int kichThuoc)
        {
            float s = kichThuoc;
            var bmp = new Bitmap(kichThuoc, kichThuoc);
            using var g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            // lá cờ đỏ lượn sóng, không cột, không viền (giống biểu tượng phần mềm)
            using var duong = new GraphicsPath();
            duong.AddBezier(0.04f * s, 0.20f * s, 0.30f * s, 0.04f * s, 0.62f * s, 0.34f * s, 0.96f * s, 0.16f * s);
            duong.AddLine(0.96f * s, 0.16f * s, 0.96f * s, 0.78f * s);
            duong.AddBezier(0.96f * s, 0.78f * s, 0.62f * s, 0.96f * s, 0.30f * s, 0.66f * s, 0.04f * s, 0.82f * s);
            duong.CloseFigure();
            using (var nen = new LinearGradientBrush(new RectangleF(0, 0, s, s),
                       Color.FromArgb(239, 68, 68), Color.FromArgb(200, 30, 30), 0f))
                g.FillPath(nen, duong);
            // sao vàng giữa cờ
            using (var sao = new SolidBrush(Color.FromArgb(255, 221, 0)))
                g.FillPolygon(sao, Module_HinhVe.Sao(0.50f * s, 0.50f * s, 0.24f * s, 0.095f * s));
            return bmp;
        }
        /// <summary>Cuốn sách mở màu xanh lá (menu "Tra cứu quyết định").</summary>
        public static Bitmap VeCuonSach(int kichThuoc)
        {
            float s = kichThuoc;
            var bmp = new Bitmap(kichThuoc, kichThuoc);
            using var g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            // bìa sách xanh đậm phía sau
            using (var bia = new GraphicsPath())
            {
                bia.AddBezier(0.50f * s, 0.26f * s, 0.34f * s, 0.14f * s, 0.14f * s, 0.14f * s, 0.04f * s, 0.20f * s);
                bia.AddLine(0.04f * s, 0.20f * s, 0.04f * s, 0.84f * s);
                bia.AddBezier(0.04f * s, 0.84f * s, 0.14f * s, 0.78f * s, 0.34f * s, 0.78f * s, 0.50f * s, 0.90f * s);
                bia.AddBezier(0.50f * s, 0.90f * s, 0.66f * s, 0.78f * s, 0.86f * s, 0.78f * s, 0.96f * s, 0.84f * s);
                bia.AddLine(0.96f * s, 0.84f * s, 0.96f * s, 0.20f * s);
                bia.AddBezier(0.96f * s, 0.20f * s, 0.86f * s, 0.14f * s, 0.66f * s, 0.14f * s, 0.50f * s, 0.26f * s);
                bia.CloseFigure();
                using var nen = new LinearGradientBrush(new RectangleF(0, 0, s, s), Color.FromArgb(34, 160, 90), Color.FromArgb(16, 110, 60), 90f);
                g.FillPath(nen, bia);
            }
            // hai trang giấy sáng, hơi thụt vào
            using (var trai = new GraphicsPath())
            {
                trai.AddBezier(0.47f * s, 0.30f * s, 0.34f * s, 0.21f * s, 0.18f * s, 0.21f * s, 0.11f * s, 0.25f * s);
                trai.AddLine(0.11f * s, 0.25f * s, 0.11f * s, 0.72f * s);
                trai.AddBezier(0.11f * s, 0.72f * s, 0.18f * s, 0.69f * s, 0.34f * s, 0.69f * s, 0.47f * s, 0.78f * s);
                trai.CloseFigure();
                using var giay = new SolidBrush(Color.FromArgb(245, 252, 247));
                g.FillPath(giay, trai);
                using var phai = new Matrix(-1, 0, 0, 1, s, 0);
                trai.Transform(phai);
                g.FillPath(giay, trai);
            }
            // vài dòng chữ trên trang
            using var net = new Pen(Color.FromArgb(120, 190, 150), Math.Max(1f, s / 24f));
            for (int i = 0; i < 3; i++)
            {
                float y = (0.36f + i * 0.11f) * s;
                g.DrawLine(net, 0.17f * s, y, 0.40f * s, y + 0.02f * s);
                g.DrawLine(net, 0.60f * s, y + 0.02f * s, 0.83f * s, y);
            }
            return bmp;
        }
        public static Bitmap VeSaoVang(int kichThuoc)
        {
            float s = kichThuoc;
            var bmp = new Bitmap(kichThuoc, kichThuoc);
            using var g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var diem = Module_HinhVe.Sao(0.5f * s, 0.53f * s, 0.47f * s, 0.19f * s);
            using (var nen = new LinearGradientBrush(new RectangleF(0, 0, s, s),
                       Color.FromArgb(255, 230, 80), Color.FromArgb(245, 158, 11), 90f))
                g.FillPolygon(nen, diem);
            using var vien = new Pen(Color.FromArgb(202, 138, 4), Math.Max(1f, s / 22f)) { LineJoin = LineJoin.Round };
            g.DrawPolygon(vien, diem);
            return bmp;
        }
    }
}
