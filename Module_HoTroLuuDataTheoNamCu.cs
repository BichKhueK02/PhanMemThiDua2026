// TÓM TẮT MODULE Module_HoTroLuuDataTheoNamCu (tự sinh bằng công cụ quét Roslyn E:\25. TomTatModule, không sửa tay, chạy lại công cụ để cập nhật)
// Khai báo: FileLichSuDTO (class), HistoryCBCSDTO (class), HistoryTanBinhDTO (class), Module_HoTroLuuDataTheoNamCu (static class)
// Được dùng ở 7 tệp: 7 form.
//    Các form gọi: Form3_1_ThiDua_Vo, Form3_2_ThiDua_CaNhan, Form3_4_ThiDua_CaNhanNamCu, Form3_5_ThiDua_TapTheNamCu, Form4_2_KhenThuong_CaNhan,
//       Form4_4_KhenThuong_CaNhanNamCu, Form4_5_KhenThuong_TapTheNamCu
//
// 1. Hàm CapNhatAnHienMenuDongBo được gọi ở 1 tệp:
//    - Form3_2_ThiDua_CaNhan, trong hàm: KhoiTaoMotLan, Module_TaiKhoan_OnPhienBanThayDoi, contextMenuStrip1_Opening
//
// 2. Hàm CapNhatTinhTrangLichSuTuDanhSachGoc được gọi ở 1 tệp:
//    - Form3_4_ThiDua_CaNhanNamCu, trong hàm: DocGoiLichSu
//
// 3. Hàm CapNhatTinhTrangThiDuaNamCu được gọi ở 1 tệp:
//    - Form3_4_ThiDua_CaNhanNamCu, trong hàm: kryptonButton_CapNhat_Click
//
// 4. Hàm DonRacThuMucLichSu được gọi ở 2 tệp:
//    - Form3_4_ThiDua_CaNhanNamCu, trong hàm: LoadDanhSachFileLichSu
//    - Form3_5_ThiDua_TapTheNamCu, trong hàm: TaiDanhSachCoSoDuLieuNamCuAsync
//
// 5. Hàm DuongDanTepThiDuaNamHienTai được gọi ở 1 tệp:
//    - Form3_2_ThiDua_CaNhan, trong hàm: taoBanSaoLuuTruTheoNamToolStripMenuItem_Click
//
// 6. Lớp FileLichSuDTO được dùng ở 3 tệp:
//    - Form3_4_ThiDua_CaNhanNamCu, trong hàm: CapNhatNutXoaCsdl, LayNguoiTaiDong, LoadDanhSachFileLichSu, ThucHienTaiDuLieuLichSuAsync,
//         XoaCsdlNam_Click, capNhatKetQuaThiDua_Click, và 3 hàm khác
//    - Form4_4_KhenThuong_CaNhanNamCu, trong hàm: ComboBox_ChonCSDLNam_SelectedIndexChanged, NapDanhSachNam
//    - Form4_5_KhenThuong_TapTheNamCu, trong hàm: ComboBox1_ChonCscdKhenThuongTapTheNamCu_SelectedIndexChanged, DongBoDanhSachNamMotLuotAsync,
//         xuatDuLieuRaTepExcel_ToolStripMenuItem_Click
//
// 7. Thuộc tính FileLichSuDTO.BangThiDua được dùng ở 1 tệp:
//    - Form3_4_ThiDua_CaNhanNamCu, trong hàm: XoaCsdlNam_Click, kryptonButton_XuatData_Click, xoaNguoiNamCu_Click
//
// 8. Thuộc tính FileLichSuDTO.CheDo được dùng ở 1 tệp:
//    - Form3_4_ThiDua_CaNhanNamCu, trong hàm: LoadDanhSachFileLichSu, kryptonButton_XuatData_Click
//
// 9. Thuộc tính FileLichSuDTO.DuongDan được dùng ở 3 tệp:
//    - Form3_4_ThiDua_CaNhanNamCu, trong hàm: CapNhatNutXoaCsdl, LoadDanhSachFileLichSu, ThucHienTaiDuLieuLichSuAsync, XoaCsdlNam_Click,
//         capNhatKetQuaThiDua_Click, kryptonButton_CapNhat_Click, và 2 hàm khác
//    - Form4_4_KhenThuong_CaNhanNamCu, trong hàm: ComboBox_ChonCSDLNam_SelectedIndexChanged, NapDanhSachNam
//    - Form4_5_KhenThuong_TapTheNamCu, trong hàm: ComboBox1_ChonCscdKhenThuongTapTheNamCu_SelectedIndexChanged, DongBoDanhSachNamMotLuotAsync
//
// 10. Thuộc tính FileLichSuDTO.LaTanBinh được dùng ở 1 tệp:
//    - Form3_4_ThiDua_CaNhanNamCu, trong hàm: LayNguoiTaiDong, LoadDanhSachFileLichSu, ThucHienTaiDuLieuLichSuAsync, XoaCsdlNam_Click,
//         capNhatKetQuaThiDua_Click, kryptonButton_CapNhat_Click, và 2 hàm khác
//
// 11. Thuộc tính FileLichSuDTO.TenHienThi được dùng ở 3 tệp:
//    - Form3_4_ThiDua_CaNhanNamCu, trong hàm: LoadDanhSachFileLichSu, ThucHienTaiDuLieuLichSuAsync, XoaCsdlNam_Click, capNhatKetQuaThiDua_Click,
//         kryptonButton_XuatData_Click, xoaNguoiNamCu_Click
//    - Form4_4_KhenThuong_CaNhanNamCu, trong hàm: ComboBox_ChonCSDLNam_SelectedIndexChanged, NapDanhSachNam
//    - Form4_5_KhenThuong_TapTheNamCu, trong hàm: DongBoDanhSachNamMotLuotAsync, xuatDuLieuRaTepExcel_ToolStripMenuItem_Click
//
// 12. Lớp HistoryCBCSDTO được dùng ở 1 tệp:
//    - Form3_4_ThiDua_CaNhanNamCu, trong hàm: ApplyFilter, CBCS, DocGoiLichSu, KryptonDataGridView1_CellValueNeeded, LayNguoiTaiDong, _dataCacheCBCS
//
// 13. Biến HistoryCBCSDTO.CotPhatSinh được dùng ở 1 tệp:
//    - Form3_4_ThiDua_CaNhanNamCu, trong hàm: DocGoiLichSu, KryptonDataGridView1_CellValueNeeded
//
// 14. Biến HistoryCBCSDTO.DonVi được dùng ở 1 tệp:
//    - Form3_4_ThiDua_CaNhanNamCu, trong hàm: ApplyFilter, DocGoiLichSu, KryptonDataGridView1_CellValueNeeded, LayNguoiTaiDong
//
// 15. Biến HistoryCBCSDTO.GhiChu được dùng ở 1 tệp:
//    - Form3_4_ThiDua_CaNhanNamCu, trong hàm: ApplyFilter, DocGoiLichSu, KryptonDataGridView1_CellValueNeeded
//
// 16. Biến HistoryCBCSDTO.HoVaTen được dùng ở 1 tệp:
//    - Form3_4_ThiDua_CaNhanNamCu, trong hàm: DocGoiLichSu, KryptonDataGridView1_CellValueNeeded, LayNguoiTaiDong
//
// 17. Biến HistoryCBCSDTO.HoVaTen_Search được dùng ở 1 tệp:
//    - Form3_4_ThiDua_CaNhanNamCu, trong hàm: ApplyFilter, DocGoiLichSu
//
// 18. Biến HistoryCBCSDTO.ID được dùng ở 1 tệp:
//    - Form3_4_ThiDua_CaNhanNamCu, trong hàm: DocGoiLichSu, LayNguoiTaiDong
//
// 19. Biến HistoryCBCSDTO.KQ_TD được dùng ở 1 tệp:
//    - Form3_4_ThiDua_CaNhanNamCu, trong hàm: DocGoiLichSu, KryptonDataGridView1_CellValueNeeded
//
// 20. Biến HistoryCBCSDTO.KQ_XL_CB được dùng ở 1 tệp:
//    - Form3_4_ThiDua_CaNhanNamCu, trong hàm: DocGoiLichSu, KryptonDataGridView1_CellValueNeeded
//
// 21. Biến HistoryCBCSDTO.KQ_XL_DV được dùng ở 1 tệp:
//    - Form3_4_ThiDua_CaNhanNamCu, trong hàm: DocGoiLichSu, KryptonDataGridView1_CellValueNeeded
//
// 22. Biến HistoryCBCSDTO.Sau_Thang_Dau_Nam được dùng ở 1 tệp:
//    - Form3_4_ThiDua_CaNhanNamCu, trong hàm: DocGoiLichSu, KryptonDataGridView1_CellValueNeeded
//
// 23. Biến HistoryCBCSDTO.SoHieu được dùng ở 1 tệp:
//    - Form3_4_ThiDua_CaNhanNamCu, trong hàm: DocGoiLichSu, KryptonDataGridView1_CellValueNeeded, LayNguoiTaiDong
//
// 24. Biến HistoryCBCSDTO.SortPriority được dùng ở 1 tệp:
//    - Form3_4_ThiDua_CaNhanNamCu, trong hàm: DocGoiLichSu
//
// 25. Biến HistoryCBCSDTO.T12 được dùng ở 1 tệp:
//    - Form3_4_ThiDua_CaNhanNamCu, trong hàm: DocGoiLichSu, KryptonDataGridView1_CellValueNeeded
//
// 26. Biến HistoryCBCSDTO.TS_Loai1 được dùng ở 1 tệp:
//    - Form3_4_ThiDua_CaNhanNamCu, trong hàm: DocGoiLichSu, KryptonDataGridView1_CellValueNeeded
//
// 27. Biến HistoryCBCSDTO.TS_Loai2 được dùng ở 1 tệp:
//    - Form3_4_ThiDua_CaNhanNamCu, trong hàm: DocGoiLichSu, KryptonDataGridView1_CellValueNeeded
//
// 28. Biến HistoryCBCSDTO.TS_Loai3 được dùng ở 1 tệp:
//    - Form3_4_ThiDua_CaNhanNamCu, trong hàm: DocGoiLichSu, KryptonDataGridView1_CellValueNeeded
//
// 29. Biến HistoryCBCSDTO.TS_Loai4 được dùng ở 1 tệp:
//    - Form3_4_ThiDua_CaNhanNamCu, trong hàm: DocGoiLichSu, KryptonDataGridView1_CellValueNeeded
//
// 30. Biến HistoryCBCSDTO.Thang được dùng ở 1 tệp:
//    - Form3_4_ThiDua_CaNhanNamCu, trong hàm: DocGoiLichSu, KryptonDataGridView1_CellValueNeeded
//
// 31. Biến HistoryCBCSDTO.TinhTrang được dùng ở 1 tệp:
//    - Form3_4_ThiDua_CaNhanNamCu, trong hàm: ApplyFilter, DocGoiLichSu, KryptonDataGridView1_CellValueNeeded, LayNguoiTaiDong
//
// 32. Biến HistoryCBCSDTO.TongKet_Nam được dùng ở 1 tệp:
//    - Form3_4_ThiDua_CaNhanNamCu, trong hàm: ApplyFilter, DocGoiLichSu, KryptonDataGridView1_CellValueNeeded
//
// 33. Lớp HistoryTanBinhDTO được dùng ở 1 tệp:
//    - Form3_4_ThiDua_CaNhanNamCu, trong hàm: ApplyFilter, DocGoiLichSu, KryptonDataGridView1_CellValueNeeded, TanBinh, _dataCacheTanBinh
//
// 34. Biến HistoryTanBinhDTO.CotPhatSinh được dùng ở 1 tệp:
//    - Form3_4_ThiDua_CaNhanNamCu, trong hàm: DocGoiLichSu, KryptonDataGridView1_CellValueNeeded
//
// 35. Biến HistoryTanBinhDTO.DonVi được dùng ở 1 tệp:
//    - Form3_4_ThiDua_CaNhanNamCu, trong hàm: ApplyFilter, DocGoiLichSu, KryptonDataGridView1_CellValueNeeded
//
// 36. Biến HistoryTanBinhDTO.DuLieuThang được dùng ở 1 tệp:
//    - Form3_4_ThiDua_CaNhanNamCu, trong hàm: DocGoiLichSu, KryptonDataGridView1_CellValueNeeded
//
// 37. Biến HistoryTanBinhDTO.GhiChu được dùng ở 1 tệp:
//    - Form3_4_ThiDua_CaNhanNamCu, trong hàm: ApplyFilter, DocGoiLichSu, KryptonDataGridView1_CellValueNeeded
//
// 38. Biến HistoryTanBinhDTO.HoVaTen được dùng ở 1 tệp:
//    - Form3_4_ThiDua_CaNhanNamCu, trong hàm: DocGoiLichSu, KryptonDataGridView1_CellValueNeeded
//
// 39. Biến HistoryTanBinhDTO.HoVaTen_Search được dùng ở 1 tệp:
//    - Form3_4_ThiDua_CaNhanNamCu, trong hàm: ApplyFilter, DocGoiLichSu
//
// 40. Biến HistoryTanBinhDTO.ID được dùng ở 1 tệp:
//    - Form3_4_ThiDua_CaNhanNamCu, trong hàm: DocGoiLichSu
//
// 41. Biến HistoryTanBinhDTO.SoHieu được dùng ở 1 tệp:
//    - Form3_4_ThiDua_CaNhanNamCu, trong hàm: DocGoiLichSu, KryptonDataGridView1_CellValueNeeded
//
// 42. Biến HistoryTanBinhDTO.SortPriority được dùng ở 1 tệp:
//    - Form3_4_ThiDua_CaNhanNamCu, trong hàm: DocGoiLichSu
//
// 43. Biến HistoryTanBinhDTO.TS_Loai1 được dùng ở 1 tệp:
//    - Form3_4_ThiDua_CaNhanNamCu, trong hàm: DocGoiLichSu, KryptonDataGridView1_CellValueNeeded
//
// 44. Biến HistoryTanBinhDTO.TS_Loai2 được dùng ở 1 tệp:
//    - Form3_4_ThiDua_CaNhanNamCu, trong hàm: DocGoiLichSu, KryptonDataGridView1_CellValueNeeded
//
// 45. Biến HistoryTanBinhDTO.TS_Loai3 được dùng ở 1 tệp:
//    - Form3_4_ThiDua_CaNhanNamCu, trong hàm: DocGoiLichSu, KryptonDataGridView1_CellValueNeeded
//
// 46. Biến HistoryTanBinhDTO.TS_Loai4 được dùng ở 1 tệp:
//    - Form3_4_ThiDua_CaNhanNamCu, trong hàm: DocGoiLichSu, KryptonDataGridView1_CellValueNeeded
//
// 47. Biến HistoryTanBinhDTO.TinhTrang được dùng ở 1 tệp:
//    - Form3_4_ThiDua_CaNhanNamCu, trong hàm: ApplyFilter, DocGoiLichSu, KryptonDataGridView1_CellValueNeeded
//
// 48. Hàm LaPhienBanCBCS được gọi ở 2 tệp:
//    - Form3_1_ThiDua_Vo, trong hàm: CapNhatGiaoDienTheoPhienBan, MoTrangAsync, NapTruocCacFormConAsync
//    - Form3_2_ThiDua_CaNhan, trong hàm: dongBoKetQuaThiDuaNamTruocVeHienTaiToolStripMenuItem_Click
//
// 49. Hàm LayDanhSachFileLichSu_KhenThuongCaNhan được gọi ở 2 tệp:
//    - Form4_4_KhenThuong_CaNhanNamCu, trong hàm: NapDanhSachNam
//    - Form4_5_KhenThuong_TapTheNamCu, trong hàm: DongBoDanhSachNamMotLuotAsync
//
// 50. Hàm LoadDataFromHistoryDB được gọi ở 1 tệp:
//    - Form3_4_ThiDua_CaNhanNamCu, trong hàm: DocGoiLichSu
//
// 51. Hàm LuuTruDuLieuKhenThuongToanDienNam được gọi ở 1 tệp:
//    - Form4_2_KhenThuong_CaNhan, trong hàm: toolStripMenuItem_LuuKetQuaThiDuaTheoNam_Click
//
// 52. Hàm LuuTruDuLieuThiDuaNam được gọi ở 1 tệp:
//    - Form3_2_ThiDua_CaNhan, trong hàm: taoBanSaoLuuTruTheoNamToolStripMenuItem_Click
//
// 53. Hàm XoaTepLichSuNeuRong được gọi ở 4 tệp:
//    - Form3_4_ThiDua_CaNhanNamCu, trong hàm: XoaCsdlNam_Click
//    - Form3_5_ThiDua_TapTheNamCu, trong hàm: kryptonButton_XoaThiDuaTapThe_Click
//    - Form4_4_KhenThuong_CaNhanNamCu, trong hàm: DonSauKhiSua
//    - Form4_5_KhenThuong_TapTheNamCu, trong hàm: kryptonButton_XoaKhenThuong_Click, xoaToanBoDuLieu_ToolStripMenuItem_Click
//
// 54. Hàm XuatExcelLichSuCore được gọi ở 1 tệp:
//    - Form3_4_ThiDua_CaNhanNamCu, trong hàm: kryptonButton_XuatData_Click
// HẾT TÓM TẮT MODULE Module_HoTroLuuDataTheoNamCu
using Krypton.Toolkit;
using Microsoft.Data.Sqlite;
using System.Data;
using System.Diagnostics;
namespace PhanMemThiDua2026
{
    // KHU VỰC CÁC CLASS DTO (DATA TRANSFER OBJECT)
    public class FileLichSuDTO
    {
        //TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026
        public int STT { get; set; }
        public string TenHienThi { get; set; } = null!;
        public string DuongDan { get; set; } = null!;
        /// <summary>Nhóm xét theo tuần (Tân binh HOẶC Học viên) - chỉ để rẽ nhánh giao diện/logic.</summary>
        public bool LaTanBinh { get; set; }
        /// <summary>Chế độ của tệp năm cũ (CBCS / Tân binh / Học viên).</summary>
        public CheDoDoiTuong CheDo { get; set; }
        /// <summary>Bảng thi đua cá nhân trong tệp năm cũ: ThiDuaThang_CBCS / ThiDuaThang_TanBinh / ThiDuaThang_HocVien.</summary>
        public string BangThiDua => Module_CheDoDoiTuong.ThiDuaThang(CheDo);
    }
    public class HistoryCBCSDTO
    {
        // Các trường được nạp ngay sau khi tạo đối tượng (đọc CSDL năm cũ) => "= null!" chỉ để báo trình biên dịch, không sinh mã.
        public string ID = null!, HoVaTen = null!, SoHieu = null!, DonVi = null!, TinhTrang = null!;
        public string KQ_TD = null!, KQ_XL_CB = null!, KQ_XL_DV = null!, T12 = null!;
        public string[] Thang = new string[11]; // Thang_1 -> Thang_11
        public string Sau_Thang_Dau_Nam = null!, TongKet_Nam = null!, TS_Loai1 = null!, TS_Loai2 = null!, TS_Loai3 = null!, TS_Loai4 = null!;
        public string GhiChu = null!;
        // Thuộc tính phục vụ thuật toán tìm kiếm và sắp xếp
        public string HoVaTen_Search = null!;
        public int SortPriority;
        public Dictionary<string, string> CotPhatSinh = new Dictionary<string, string>();
    }
    public class HistoryTanBinhDTO
    {
        public string ID = null!, HoVaTen = null!, SoHieu = null!, DonVi = null!, TinhTrang = null!;
        public string TS_Loai1 = null!, TS_Loai2 = null!, TS_Loai3 = null!, TS_Loai4 = null!;
        public string GhiChu = null!;
        // Thuộc tính phục vụ thuật toán tìm kiếm và sắp xếp
        public string HoVaTen_Search = null!;
        public int SortPriority;
        public Dictionary<string, string> DuLieuThang = new Dictionary<string, string>(); // Lưu tuần và kết quả tháng
        public Dictionary<string, string> CotPhatSinh = new Dictionary<string, string>();
    }
    // CLASS CHÍNH: XỬ LÝ LƯU TRỮ VÀ LỊCH SỬ
    internal static class Module_HoTroLuuDataTheoNamCu
    {
        // ===================== DỌN TỆP NĂM CŨ RỖNG (không để rác trong LuuTruThiDua_LichSu) =====================
        /// <summary>
        /// Các bảng DỮ LIỆU THẬT của từng họ tệp lịch sử. Mọi bảng trong danh sách đều trống (hoặc đã bị xóa hẳn) => tệp là rác.
        /// Bảng tổng ThongKe_DuocKhenThuong_* không tính: xóa giấy khen chỉ đặt SoLuong_Khen = 0, dòng vẫn còn.
        /// Tên tệp không thuộc họ nào => null (KHÔNG BAO GIỜ đụng tới).
        /// </summary>
        private static string[]? BangDuLieuCuaTep(string? duongDan)
        {
            string ten = Path.GetFileName(duongDan ?? "");
            if (!ten.EndsWith(".db", StringComparison.OrdinalIgnoreCase)) return null;
            if (ten.StartsWith("KhenThuong_", StringComparison.OrdinalIgnoreCase) && ten.Contains("_Nam", StringComparison.OrdinalIgnoreCase))
            {
                var c = Module_CheDoDoiTuong.TuTenTep(ten);   // KhenThuong_CBCS_ / _TanBinh_ / _HocVien_ : bảng theo chế độ của chính tệp
                return new[] { Module_CheDoDoiTuong.GiayKhen(c), Module_CheDoDoiTuong.KhenThuongTapThe(c) };   // Form4_4_KhenThuong_CaNhanNamCu cá nhân + Form4_5_KhenThuong_TapTheNamCu tập thể
            }
            if (ten.StartsWith("ThiDua_CBCS_Nam", StringComparison.OrdinalIgnoreCase))
                return new[] { Module_CheDoDoiTuong.ThiDuaThang(CheDoDoiTuong.CBCS), Module_CheDoDoiTuong.CBCS_PhanLoaiTapThe };   // Form3_4_ThiDua_CaNhanNamCu cá nhân + Form3_5_ThiDua_TapTheNamCu tập thể
            if (ten.StartsWith("ThiDua_TanBinh_Nam", StringComparison.OrdinalIgnoreCase))
                return new[] { Module_CheDoDoiTuong.ThiDuaThang(CheDoDoiTuong.TanBinh) };
            if (ten.StartsWith("ThiDua_HocVien_Nam", StringComparison.OrdinalIgnoreCase))
                return new[] { Module_CheDoDoiTuong.ThiDuaThang(CheDoDoiTuong.HocVien) };
            return null;
        }
        /// <summary>
        /// Xóa hẳn tệp năm cũ (kèm -wal/-shm/-journal) khi MỌI bảng dữ liệu của nó đều trống / không còn.
        /// An toàn: chỉ tệp nằm đúng trong thư mục lịch sử + đúng họ tên; tệp không mở được (đang khóa, hỏng) thì GIỮ nguyên,
        /// không đoán là rỗng; tệp đang bị nơi khác mở thì Windows từ chối xóa => bỏ qua, lần quét sau thử lại.
        /// Trả về true nếu đã xóa.
        /// </summary>
        public static bool XoaTepLichSuNeuRong(string? duongDan)
        {
            string[]? bang = BangDuLieuCuaTep(duongDan);
            if (bang == null || string.IsNullOrEmpty(duongDan) || !File.Exists(duongDan)) return false;
            // Chỉ tệp nằm ĐÚNG trong thư mục lịch sử, không đi qua junction/symlink (kể cả chính tệp) — xét TRƯỚC mọi thao tác
            try
            {
                string thuMuc = Path.GetFullPath(Module_DanduongGPS.ThuMucLichSuThiDua).TrimEnd(Path.DirectorySeparatorChar);
                string cha = Path.GetDirectoryName(Path.GetFullPath(duongDan))?.TrimEnd(Path.DirectorySeparatorChar) ?? "";
                if (!string.Equals(thuMuc, cha, StringComparison.OrdinalIgnoreCase)) return false;
                if (Module_KhoiTaoCSDL.DiQuaLienKet(duongDan, AppContext.BaseDirectory)) return false;
            }
            catch { return false; }
            // Tệp của bản trước còn tên bảng cũ (ThiDuaThang, ThongKe_GiayKhen...) => đổi tên TRƯỚC khi xét rỗng.
            // Đổi tên có thể thất bại (tệp đang khóa...) mà không báo => bên dưới vẫn xét CẢ tên cũ, không coi "thiếu bảng mới" là trống.
            Module_TenCotKhongDau.ChuanHoaTepNamCu(duongDan);
            string dauVet = Module_BoLocKhenThuong.DauVetTep(duongDan);   // chụp TRƯỚC khi đọc: tệp đổi giữa chừng thì lần sau xét lại
            try
            {
                using (var conn = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(duongDan, chiDoc: true)))
                {
                    conn.Open();
                    foreach (string b in bang.Concat(bang.SelectMany(Module_TenCotKhongDau.CacTenCuCua)))
                    {
                        using var kt = conn.CreateCommand();
                        kt.CommandText = "SELECT name FROM sqlite_master WHERE type='table' AND name=$t COLLATE NOCASE LIMIT 1";
                        kt.Parameters.AddWithValue("$t", b);
                        if (kt.ExecuteScalar() is not string tenThat) continue;      // bảng đã bị xóa hẳn (DROP) = trống
                        using var co = conn.CreateCommand();
                        co.CommandText = $"SELECT EXISTS(SELECT 1 FROM \"{tenThat.Replace("\"", "\"\"")}\" LIMIT 1)";
                        if (Convert.ToInt64(co.ExecuteScalar()) == 1)                // còn dữ liệu => giữ tệp
                        {
                            _tepConDuLieu[duongDan] = dauVet;
                            return false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[XoaTepLichSuNeuRong] Không đọc được {duongDan}: {ex.Message}");
                return false;
            }
            try
            {
                SqliteConnection.ClearAllPools();   // nhả mọi kết nối đang giữ tệp (kể cả kết nối chỉ đọc vừa dùng)
                // Tệp bị ghi/thay trong lúc vừa xét (vd đang lưu năm) => dữ liệu đã xét không còn đúng: không xóa, lần quét sau xét lại
                if (dauVet.Length == 0 || !string.Equals(dauVet, Module_BoLocKhenThuong.DauVetTep(duongDan), StringComparison.Ordinal)) return false;
                File.Delete(duongDan);
                foreach (string duoi in new[] { "-wal", "-shm", "-journal" })
                    if (File.Exists(duongDan + duoi)) File.Delete(duongDan + duoi);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                Debug.WriteLine($"[XoaTepLichSuNeuRong] Chưa xóa được {duongDan}: {ex.Message}");
                return false;
            }
            try
            {
                Module_NhatKy.GhiNhatKy(Module_TaiKhoan.TenTaiKhoan_RAM, "Tự xóa tệp CSDL năm cũ không còn dữ liệu",
                    $"{Path.GetFileName(duongDan)} (mọi bảng dữ liệu đã trống)");
            }
            catch { }
            return true;
        }
        // Tệp đã xét và còn dữ liệu -> dấu vết tệp lúc xét. Các trang năm cũ quét thư mục mỗi lần hiện, trên luồng giao diện:
        // mở từng tệp + dò tên bảng cũ mất 35-100 ms mỗi lượt (đo 06/12/2026). Tệp chưa đổi từ lần xét trước thì bỏ qua.
        private static readonly System.Collections.Concurrent.ConcurrentDictionary<string, string> _tepConDuLieu = new(StringComparer.OrdinalIgnoreCase);
        private static bool DaXetVaChuaDoi(string duongDan)
            => _tepConDuLieu.TryGetValue(duongDan, out string? dv) && dv.Length > 0
               && string.Equals(dv, Module_BoLocKhenThuong.DauVetTep(duongDan), StringComparison.Ordinal);
        /// <summary>Quét cả thư mục lịch sử, xóa mọi tệp năm cũ đã rỗng (rác còn sót từ các bản trước). Trả về số tệp đã xóa.</summary>
        public static int DonRacThuMucLichSu()
        {
            int dem = 0;
            try
            {
                string dir = Module_DanduongGPS.ThuMucLichSuThiDua;
                if (!Directory.Exists(dir)) return 0;
                foreach (string f in Directory.GetFiles(dir, "*.db"))
                    if (!DaXetVaChuaDoi(f) && XoaTepLichSuNeuRong(f)) dem++;
            }
            catch (Exception ex) { Debug.WriteLine("[DonRacThuMucLichSu] " + ex.Message); }
            return dem;
        }
        public static List<FileLichSuDTO> LayDanhSachFileLichSu_KhenThuongCaNhan()
        {
            DonRacThuMucLichSu();   // tệp năm cũ đã rỗng (cả giấy khen + tập thể) thì xóa luôn
            var danhSach = new List<FileLichSuDTO>();
            // Cả 3 chế độ đều có khen thưởng: chỉ liệt kê tệp năm cũ của ĐÚNG chế độ đang chạy
            var cheDo = Module_CheDoDoiTuong.Hien;
            string tienTo = Module_CheDoDoiTuong.TienToTepKhenThuong(cheDo);
            string dir = Module_DanduongGPS.ThuMucLichSuThiDua;
            if (!Directory.Exists(dir)) return danhSach;
            var files = Directory.GetFiles(dir, tienTo + "*.db");
            foreach (var file in files)
            {
                string fileName = Path.GetFileNameWithoutExtension(file);
                string nam = fileName.Replace(tienTo, "", StringComparison.OrdinalIgnoreCase);
                danhSach.Add(new FileLichSuDTO
                {
                    TenHienThi = $"Năm {nam}",
                    DuongDan = file,
                    LaTanBinh = Module_CheDoDoiTuong.LaNhomTuan(cheDo),
                    CheDo = cheDo
                });
            }
            var ketQua = danhSach.OrderByDescending(x => x.TenHienThi).ToList();
            // Đánh số thứ tự sau khi đã sắp xếp năm giảm dần
            for (int i = 0; i < ketQua.Count; i++)
            {
                ketQua[i].STT = i + 1;
            }
            return ketQua;
        }
        public static DataTable LoadDataFromHistoryDB(string dbPath, string tableName)
        {
            DataTable dt = new DataTable();
            if (!File.Exists(dbPath)) return dt;
            try
            {
                using (var cn = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(dbPath, chiDoc: true)))
                {
                    cn.Open();
                    using var cmd = cn.CreateCommand();
                    cmd.CommandText = $"SELECT * FROM [{tableName}]";
                    using var rd = cmd.ExecuteReader();
                    dt.Load(rd);
                }
                string[] secureCols = { "HoVaTen", "SoHieu", "DonVi", "GhiChu" };   // GhiChu: chép nguyên bản mã hóa từ danh sách gốc (csdl2)
                foreach (DataRow row in dt.Rows)
                {
                    foreach (string colName in secureCols)
                    {
                        if (dt.Columns.Contains(colName) && row[colName] != DBNull.Value)
                        {
                            string? value = row[colName].ToString();
                            if (!string.IsNullOrWhiteSpace(value))
                            {
                                try
                                {
                                    string decrypted = Module_BaoMatAES.GiaiMa(value);
                                    row[colName] = string.IsNullOrEmpty(decrypted) ? value : decrypted;
                                }
                                catch
                                {
                                    // Giữ nguyên giá trị gốc
                                }
                            }
                        }
                    }
                }
                Debug.WriteLine($"Load thành công CSDL năm cũ: {dt.Rows.Count} dòng, {dt.Columns.Count} cột.");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Lỗi Load DB Lịch sử: {ex.Message}");
            }
            return dt;
        }
        private static string SafeDecrypt(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return string.Empty;
            try
            {
                string result = Module_BaoMatAES.GiaiMa(input);
                return string.IsNullOrEmpty(result) ? input : result;
            }
            catch { return input; }
        }
        // LÕI HỆ THỐNG: HÀM REVERSE ATTACH & CLONE DDL
        // GIÚP COPY 100% CẤU TRÚC (PRIMARY KEY, AUTOINCREMENT, INDEX) TỪ DB GỐC
        internal static void SaoChepBangVaDuLieuChuanXac(string sourceDbPath, string targetDbPath, string[] tableNames, bool thayBangCu = false,
            Action<SqliteConnection, SqliteTransaction>? truocKhiChot = null)
        {
            // Tệp đích/nguồn của bản trước còn tên bảng cũ (ThiDuaThang...) => đổi tên trước, tránh bảng cũ sót lại giữ chỉ mục trùng tên
            Module_TenCotKhongDau.ChuanHoaTepNamCu(targetDbPath);
            Module_TenCotKhongDau.ChuanHoaTepNamCu(sourceDbPath);
            var schemaStatements = new List<string>();
            var cacBangThucTeCo = new List<string>();
            // BƯỚC 1: Lấy schema gốc (Nguyên văn câu lệnh Create Table, Index, Primary Key, AutoIncrement...)
            using (var cnSource = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(sourceDbPath, pooling: false)))
            {
                cnSource.Open();
                foreach (string tbl in tableNames)
                {
                    using (var cmd = cnSource.CreateCommand())
                    {
                        // Sắp xếp ưu tiên: Tạo Table trước, sau đó mới tạo Index/Trigger
                        cmd.CommandText = @"
                            SELECT sql FROM sqlite_master 
                            WHERE tbl_name = @TenBang AND sql IS NOT NULL 
                            ORDER BY CASE type WHEN 'table' THEN 1 WHEN 'index' THEN 2 WHEN 'trigger' THEN 3 ELSE 4 END ASC;";
                        cmd.Parameters.AddWithValue("@TenBang", tbl);
                        using (var reader = cmd.ExecuteReader())
                        {
                            bool hasTable = false;
                            while (reader.Read())
                            {
                                schemaStatements.Add(reader.GetString(0));
                                hasTable = true;
                            }
                            if (hasTable) cacBangThucTeCo.Add(tbl);
                        }
                    }
                }
            }
            if (cacBangThucTeCo.Count == 0)
                throw new Exception("Không tìm thấy bảng dữ liệu nào trong CSDL nguồn để sao lưu.");
            // BƯỚC 2: Mở CSDL đích (năm cũ), đính kèm CSDL gốc, rồi (xóa bảng cũ) + tạo cấu trúc + bơm dữ liệu TRONG 1 GIAO DỊCH:
            // lỗi ở bất kỳ bước nào => rollback, tệp đích giữ nguyên như trước (quan trọng khi cập nhật lại tệp đã có).
            using (var cnTarget = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(targetDbPath, pooling: false)))
            {
                cnTarget.Open();
                using (var cmd = cnTarget.CreateCommand())
                {
                    cmd.CommandText = "PRAGMA busy_timeout=5000;";
                    cmd.ExecuteNonQuery();
                }
                // ATTACH không chạy được bên trong giao dịch => đính kèm trước
                using (var cmd = cnTarget.CreateCommand())
                {
                    cmd.CommandText = $"ATTACH DATABASE '{sourceDbPath.Replace("'", "''")}' AS DBNguon;";
                    cmd.ExecuteNonQuery();
                }
                try
                {
                    using var tran = cnTarget.BeginTransaction();
                    void Chay(string sql)
                    {
                        using var cmd = cnTarget.CreateCommand();
                        cmd.Transaction = tran;
                        cmd.CommandText = sql;
                        cmd.ExecuteNonQuery();
                    }
                    if (thayBangCu)
                        foreach (string tbl in cacBangThucTeCo) Chay($"DROP TABLE IF EXISTS main.[{tbl}];");   // xóa cả index/trigger đi kèm
                    // Chạy DDL gốc để tái tạo hoàn hảo bảng, ràng buộc và index (tên không kèm tiền tố => tạo trong main)
                    foreach (string sqlCreate in schemaStatements) Chay(sqlCreate);
                    // Bơm toàn bộ dữ liệu
                    foreach (string tbl in cacBangThucTeCo) Chay($"INSERT INTO main.[{tbl}] SELECT * FROM DBNguon.[{tbl}];");
                    truocKhiChot?.Invoke(cnTarget, tran);   // việc phải xong cùng lúc với dữ liệu (lỗi => hoàn tác tất cả)
                    tran.Commit();
                }
                finally
                {
                    // Luôn luôn tháo CSDL gốc ra dù có lỗi hay không (Defensive)
                    if (cnTarget.State == ConnectionState.Open)
                    {
                        try
                        {
                            using var cmd = cnTarget.CreateCommand();
                            cmd.CommandText = "DETACH DATABASE DBNguon;";
                            cmd.ExecuteNonQuery();
                        }
                        catch { }
                    }
                }
            }
        }
        // 3 HÀM LƯU TRỮ ĐƯỢC CẬP NHẬT GỌN GÀNG VÀ CHUẨN XÁC
        /// <summary>Đường dẫn tệp lưu kết quả thi đua của NĂM HỆ THỐNG theo phiên bản đang dùng (ThiDua_CBCS_Nam2026.db...).</summary>
        public static string DuongDanTepThiDuaNamHienTai() => DuongDanTepThiDuaNamHienTai(Module_TaiKhoan.LayPhienBanPhanMem().LayCheDo());
        private static string DuongDanTepThiDuaNamHienTai(CheDoDoiTuong cheDo)
        {
            int nam = Module_HeThong.LayNamHeThong();
            return Path.Combine(Module_DanduongGPS.ThuMucLichSuThiDua, $"ThiDua_{Module_CheDoDoiTuong.MaTep(cheDo)}_Nam{nam}.db");
        }
        /// <summary>
        /// Lưu kết quả thi đua năm (csdl4) sang tệp năm cũ, KÈM cột GhiChu lấy từ danh sách gốc (csdl2) theo Số hiệu.
        /// <paramref name="capNhatTepDaCo"/> = true: tệp đã có thì thay các bảng thi đua trong tệp bằng dữ liệu mới (giữ nguyên tệp).
        /// </summary>
        public static string LuuTruDuLieuThiDuaNam(bool capNhatTepDaCo = false)
        {
            int nam = Module_HeThong.LayNamHeThong();
            // Chốt chế độ MỘT lần: tệp đích, bảng thi đua và bảng gốc lấy Ghi chú (ghép theo Số hiệu) phải cùng một chế độ
            var cheDo = Module_TaiKhoan.LayPhienBanPhanMem().LayCheDo();
            bool laTanBinh = Module_CheDoDoiTuong.LaNhomTuan(cheDo);
            string sourcePath = Module_DanduongGPS.DuongDanCSDL4;
            string thuMucLuu = Module_DanduongGPS.ThuMucLichSuThiDua;
            string targetPath = DuongDanTepThiDuaNamHienTai(cheDo);
            // Kiểm tra CSDL nguồn
            if (!File.Exists(sourcePath))
                throw new FileNotFoundException(
                    "Không tìm thấy cơ sở dữ liệu nguồn (CSDL4).",
                    sourcePath);
            // Đảm bảo thư mục lưu trữ tồn tại
            Directory.CreateDirectory(thuMucLuu);
            // Không ghi đè dữ liệu lưu trữ cũ (trừ khi người dùng chọn cập nhật lại tệp đã có)
            bool tepDaCo = File.Exists(targetPath);
            if (tepDaCo && !capNhatTepDaCo)
                throw new InvalidOperationException(
                    $"Dữ liệu lưu trữ năm {nam} đã tồn tại.");
            string bangThiDua = Module_CheDoDoiTuong.ThiDuaThang(cheDo);
            string[] tablesToBackup = laTanBinh
                ? new[] { bangThiDua }
                : new[] { bangThiDua, Module_CheDoDoiTuong.CBCS_PhanLoaiTapThe };
            try
            {
                // Đọc Ghi chú TRƯỚC khi đụng tới tệp đích, rồi ghi trong CÙNG giao dịch với dữ liệu thi đua
                var ghiChu = DocGhiChuTheoSoHieu(Module_DanduongGPS.DuongDanCSDL2, Module_CheDoDoiTuong.DanhSach(cheDo));
                SaoChepBangVaDuLieuChuanXac(
                    sourcePath,
                    targetPath,
                    tablesToBackup,
                    thayBangCu: tepDaCo,
                    truocKhiChot: (cn, tran) => GhiCotGhiChu(cn, tran, bangThiDua, ghiChu));
                return targetPath;
            }
            catch
            {
                // Xóa file dở dang nếu quá trình sao lưu thất bại (CHỈ tệp vừa tạo; tệp đã có thì giao dịch đã rollback)
                try
                {
                    if (!tepDaCo && File.Exists(targetPath))
                    {
                        SqliteConnection.ClearAllPools();
                        File.Delete(targetPath);
                    }
                }
                catch
                {
                    // Không che mất exception gốc.
                }
                throw;
            }
        }
        /// <summary>
        /// Bảng thi đua của csdl4 KHÔNG có cột Ghi chú: Form3_2_ThiDua_CaNhan hiển thị Ghi chú bằng cách ghép Số hiệu với danh sách gốc (csdl2).
        /// Vì vậy khi lưu năm phải tự thêm cột GhiChu vào tệp năm cũ và chép Ghi chú của từng người (theo Số hiệu) tại thời điểm lưu,
        /// để sau này danh sách gốc có đổi thì tệp năm cũ vẫn giữ đúng ghi chú của năm đó. Giá trị chép NGUYÊN BẢN (đang mã hóa
        /// như trong csdl2), lúc đọc mới giải mã. Số hiệu trùng trong danh sách gốc => lấy dòng đầu (giống Form3_2_ThiDua_CaNhan).
        /// Ô đã có Ghi chú (bảng nguồn sau này có cột GhiChu riêng) thì giữ nguyên, chỉ điền ô trống.
        /// </summary>
        internal static void GhiCotGhiChu(SqliteConnection cn, SqliteTransaction tran, string tenBang, IReadOnlyDictionary<string, string> ghiChuTheoSoHieu)
        {
            // Luôn chỉ rõ main: kết nối này đang đính kèm cả CSDL nguồn có bảng trùng tên
            bool CoCot(string cot)
            {
                using var cmd = new SqliteCommand("SELECT 1 FROM pragma_table_info(@b, 'main') WHERE name = @c COLLATE NOCASE LIMIT 1", cn, tran);
                cmd.Parameters.AddWithValue("@b", tenBang);
                cmd.Parameters.AddWithValue("@c", cot);
                return cmd.ExecuteScalar() != null;
            }
            if (!CoCot("SoHieu")) return;
            var canGhi = new List<(long id, string gc)>();
            bool daCoCot = CoCot("GhiChu");
            using (var cmd = new SqliteCommand(daCoCot
                       ? $"SELECT rowid, SoHieu FROM main.[{tenBang}] WHERE GhiChu IS NULL OR TRIM(GhiChu) = ''"
                       : $"SELECT rowid, SoHieu FROM main.[{tenBang}]", cn, tran))
            using (var rd = cmd.ExecuteReader())
            {
                var tho = new List<(long id, string sh)>();
                while (rd.Read()) tho.Add((rd.GetInt64(0), rd.IsDBNull(1) ? "" : rd.GetValue(1)?.ToString() ?? ""));
                var sh = new string[tho.Count];
                Parallel.For(0, tho.Count, i => sh[i] = SafeDecrypt(tho[i].sh).Trim());
                for (int i = 0; i < tho.Count; i++)
                    if (sh[i].Length > 0 && ghiChuTheoSoHieu.TryGetValue(sh[i], out string? gc) && !string.IsNullOrWhiteSpace(gc))
                        canGhi.Add((tho[i].id, gc));
            }
            if (!daCoCot)
                using (var cmd = new SqliteCommand($"ALTER TABLE main.[{tenBang}] ADD COLUMN GhiChu TEXT", cn, tran)) cmd.ExecuteNonQuery();
            if (canGhi.Count > 0)
            {
                using var upd = new SqliteCommand($"UPDATE main.[{tenBang}] SET GhiChu = @gc WHERE rowid = @id", cn, tran);
                var pGc = upd.Parameters.Add("@gc", SqliteType.Text);
                var pId = upd.Parameters.Add("@id", SqliteType.Integer);
                upd.Prepare();
                foreach (var (id, gc) in canGhi)
                {
                    pGc.Value = gc;
                    pId.Value = id;
                    upd.ExecuteNonQuery();
                }
            }
        }
        /// <summary>Ghi chú của danh sách gốc: Số hiệu (đã giải mã, Trim) -> Ghi chú (nguyên bản, còn mã hóa).</summary>
        private static Dictionary<string, string> DocGhiChuTheoSoHieu(string pathCsdl2, string bangGoc)
        {
            var ghiChuTheoSoHieu = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            if (File.Exists(pathCsdl2))
            {
                var tho = new List<(string sh, string gc)>();
                using (var cn2 = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(pathCsdl2, chiDoc: true)))
                {
                    cn2.Open();
                    if (Module_HeThong.CoCot(cn2, bangGoc, "SoHieu") && Module_HeThong.CoCot(cn2, bangGoc, "GhiChu"))
                    {
                        using var cmd = new SqliteCommand($"SELECT SoHieu, GhiChu FROM [{bangGoc}] ORDER BY rowid", cn2);
                        using var rd = cmd.ExecuteReader();
                        while (rd.Read())
                            tho.Add((rd.IsDBNull(0) ? "" : rd.GetValue(0)?.ToString() ?? "",
                                     rd.IsDBNull(1) ? "" : rd.GetValue(1)?.ToString() ?? ""));
                    }
                }
                var shGiaiMa = new string[tho.Count];
                Parallel.For(0, tho.Count, i => shGiaiMa[i] = SafeDecrypt(tho[i].sh).Trim());
                for (int i = 0; i < tho.Count; i++)
                    if (shGiaiMa[i].Length > 0) ghiChuTheoSoHieu.TryAdd(shGiaiMa[i], tho[i].gc);
            }
            return ghiChuTheoSoHieu;
        }
        public static string LuuTruDuLieuKhenThuongToanDienNam()
        {
            // Cả 3 chế độ: KhenThuong_CBCS_NamX / KhenThuong_TanBinh_NamX / KhenThuong_HocVien_NamX
            var cheDo = Module_TaiKhoan.LayPhienBanPhanMem().LayCheDo();
            int nam = Module_HeThong.LayNamHeThong();
            string fileName = $"{Module_CheDoDoiTuong.TienToTepKhenThuong(cheDo)}{nam}.db";
            string thuMucLuu = Module_DanduongGPS.ThuMucLichSuThiDua;
            string targetPath = Path.Combine(thuMucLuu, fileName);
            if (!File.Exists(Module_DanduongGPS.DuongDanCSDL4))
                throw new FileNotFoundException("Không tìm thấy cơ sở dữ liệu nguồn khen thưởng (CSDL số 4).");
            Directory.CreateDirectory(thuMucLuu);
            bool tepDaCo = File.Exists(targetPath);
            if (tepDaCo)
            {
                System.Windows.Forms.DialogResult result = System.Windows.Forms.MessageBox.Show(
                    $"Dữ liệu khen thưởng tổng hợp năm {nam} đã tồn tại trong thư mục lưu trữ.\nBạn có muốn xóa phiên bản cũ và cập nhật lại bằng dữ liệu mới nhất không?",
                    "Xác nhận ghi đè dữ liệu", System.Windows.Forms.MessageBoxButtons.YesNo, System.Windows.Forms.MessageBoxIcon.Question, System.Windows.Forms.MessageBoxDefaultButton.Button1, System.Windows.Forms.MessageBoxOptions.DefaultDesktopOnly);
                if (result != System.Windows.Forms.DialogResult.Yes) return string.Empty;
                tepDaCo = true;   // KHÔNG xóa trước: thay 3 bảng trong 1 giao dịch => lỗi giữa chừng thì bản cũ còn nguyên
            }
            try
            {
                // CSDL4 cũ có thể chưa có đủ bảng của chế độ này -> tạo (rỗng) trước khi chép
                Module_BangKhenThuong.DamBaoTrongTep(Module_DanduongGPS.DuongDanCSDL4, cheDo);
                string[] cacBangCanSaoLuu = { Module_CheDoDoiTuong.KhenThuongNguoi(cheDo), Module_CheDoDoiTuong.GiayKhen(cheDo), Module_CheDoDoiTuong.KhenThuongTapThe(cheDo) };
                SaoChepBangVaDuLieuChuanXac(Module_DanduongGPS.DuongDanCSDL4, targetPath, cacBangCanSaoLuu, thayBangCu: tepDaCo);
            }
            catch
            {
                SqliteConnection.ClearAllPools();
                if (!tepDaCo) { try { if (File.Exists(targetPath)) File.Delete(targetPath); } catch { } }   // tệp mới tạo dở thì dọn; tệp cũ giữ nguyên
                throw;
            }
            return targetPath;
        }
        // XUẤT EXCEL VÀ CẬP NHẬT TÌNH TRẠNG LỊCH SỬ
        public static void XuatExcelLichSuCore(string targetExcelPath, bool laTanBinh, bool isDataMaxMode, List<ColumnExportMeta> exportCols, List<int> filteredIndexes, DataTable dtSource, List<HistoryCBCSDTO> cacheCBCS,List<HistoryTanBinhDTO> cacheTanBinh, string tenTieuDoan)
        {
            int rowCount = filteredIndexes.Count;
            int colCount = exportCols.Count + 1;
            // Bộ đọc mỗi cột tạo 1 lần (trước đây so sánh chuỗi tên cột qua chuỗi if/else cho TỪNG Ô)
            var layCot = exportCols.Select(c => TaoBoLayCotLichSu(c.Name, laTanBinh, isDataMaxMode, dtSource, cacheCBCS, cacheTanBinh)).ToArray();
            var dongDuLieu = new List<object?[]>(rowCount);
            for (int r = 0; r < rowCount; r++)
            {
                int actualIndex = filteredIndexes[r];
                var d = new object?[colCount];
                d[0] = r + 1;
                for (int c = 0; c < layCot.Length; c++) d[c + 1] = layCot[c](actualIndex);
                dongDuLieu.Add(d);
            }
            using (var wb = new ClosedXML.Excel.XLWorkbook())
            {
                var ws = wb.Worksheets.Add("ThongKeThiDua");
                ws.Cell("A1").Value = "DANH SÁCH";
                ws.Range(1, 1, 1, colCount).Merge().Style.Font.SetBold().Font.SetFontSize(16).Alignment.SetHorizontal(ClosedXML.Excel.XLAlignmentHorizontalValues.Center).Alignment.SetVertical(ClosedXML.Excel.XLAlignmentVerticalValues.Center);
                ws.Cell("A2").Value = laTanBinh ? $"THỐNG KÊ PHÂN LOẠI THI ĐUA CỦA {Module_TaiKhoan.TenTB_InHoa} {tenTieuDoan}" : $"THỐNG KÊ PHÂN LOẠI THI ĐUA CỦA CBCS {tenTieuDoan}";
                ws.Range(2, 1, 2, colCount).Merge().Style.Font.SetBold().Font.SetFontSize(12).Alignment.SetHorizontal(ClosedXML.Excel.XLAlignmentHorizontalValues.Center).Alignment.SetVertical(ClosedXML.Excel.XLAlignmentVerticalValues.Center);
                int excelStartRow = 4;
                var cellStt = ws.Cell(excelStartRow, 1);
                cellStt.Value = "STT";
                cellStt.Style.Font.Bold = true;
                cellStt.Style.Alignment.Horizontal = ClosedXML.Excel.XLAlignmentHorizontalValues.Center;
                cellStt.Style.Fill.BackgroundColor = ClosedXML.Excel.XLColor.LightGray;
                cellStt.Style.Border.OutsideBorder = ClosedXML.Excel.XLBorderStyleValues.Thin;
                ws.Column(1).Width = 5;
                var rangeColA = ws.Range(excelStartRow, 1, rowCount + excelStartRow, 1);
                rangeColA.Style.Alignment.Horizontal = ClosedXML.Excel.XLAlignmentHorizontalValues.Center;
                rangeColA.Style.Alignment.Vertical = ClosedXML.Excel.XLAlignmentVerticalValues.Center;
                int excelCol = 2;
                foreach (var col in exportCols)
                {
                    var cell = ws.Cell(excelStartRow, excelCol);
                    cell.Value = string.IsNullOrWhiteSpace(col.HeaderText) ? col.Name.Replace("_", " ") : col.HeaderText;
                    if (col.HeaderText.Contains("Họ và tên")) ws.Column(excelCol).Width = 30;
                    else if (excelCol == 5) ws.Column(excelCol).Width = 20;
                    else ws.Column(excelCol).Width = 15;
                    cell.Style.Font.Bold = true; cell.Style.Alignment.Horizontal = ClosedXML.Excel.XLAlignmentHorizontalValues.Center; cell.Style.Alignment.Vertical = ClosedXML.Excel.XLAlignmentVerticalValues.Center; cell.Style.Alignment.WrapText = true; cell.Style.Border.OutsideBorder = ClosedXML.Excel.XLBorderStyleValues.Thin;
                    if (laTanBinh && (Module_LichXet.DotCuaCot(Module_CheDoDoiTuong.Hien, col.Name)?.So ?? 0) % 2 == 1) cell.Style.Fill.BackgroundColor = ClosedXML.Excel.XLColor.FromArgb(220, 235, 255);
                    else if (col.Name.StartsWith("TS_Loai")) cell.Style.Fill.BackgroundColor = ClosedXML.Excel.XLColor.FromArgb(230, 250, 230);
                    else cell.Style.Fill.BackgroundColor = ClosedXML.Excel.XLColor.LightGray;
                    excelCol++;
                }
                Module_ExcelAnToan.NapDong(ws, excelStartRow + 1, 1, dongDuLieu);   // nạp 1 lần thay vì gán từng ô
                if (rowCount > 0)
                {
                    var dataRange = ws.Range(excelStartRow + 1, 1, excelStartRow + rowCount, colCount);
                    dataRange.Style.Border.OutsideBorder = ClosedXML.Excel.XLBorderStyleValues.Thin; dataRange.Style.Border.InsideBorder = ClosedXML.Excel.XLBorderStyleValues.Thin; dataRange.Style.Alignment.Vertical = ClosedXML.Excel.XLAlignmentVerticalValues.Center; dataRange.Style.Alignment.Horizontal = ClosedXML.Excel.XLAlignmentHorizontalValues.Center;
                    ws.Range(excelStartRow + 1, 1, excelStartRow + rowCount, 1).Style.Alignment.Horizontal = ClosedXML.Excel.XLAlignmentHorizontalValues.Left;
                    int hoTenColIndex = exportCols.FindIndex(c => c.Name.Equals("HoVaTen", StringComparison.OrdinalIgnoreCase));
                    if (hoTenColIndex >= 0) ws.Range(excelStartRow + 1, hoTenColIndex + 2, excelStartRow + rowCount, hoTenColIndex + 2).Style.Alignment.Horizontal = ClosedXML.Excel.XLAlignmentHorizontalValues.Left;
                }
                int tongDong = rowCount + excelStartRow + 1;
                var totalCell = ws.Cell(tongDong, 1); totalCell.Value = $"Tổng cộng: {rowCount} {Module_HeThong.Tu_dong_chi} ./."; totalCell.Style.Font.SetBold().Font.SetItalic(); ws.Range(tongDong, 1, tongDong, colCount).Merge();
                Module_BanQuyen.DongDauExcel(wb);
                Module_ExcelAnToan.LuuAnToan(wb, targetExcelPath);
            }
        }
        /// <summary>
        /// Tạo 1 hàm đọc giá trị cho 1 cột (theo chỉ số dòng gốc). Quyết định "cột nào lấy trường nào"
        /// chỉ chạy 1 lần cho mỗi cột thay vì lặp lại cho từng ô.
        /// </summary>
        private static Func<int, object?> TaoBoLayCotLichSu(string ten, bool laTanBinh, bool isDataMaxMode, DataTable dtSource,
            List<HistoryCBCSDTO> cacheCBCS, List<HistoryTanBinhDTO> cacheTanBinh)
        {
            if (!isDataMaxMode)
            {
                if (dtSource == null || !dtSource.Columns.Contains(ten)) return _ => "";
                var dv = dtSource.DefaultView;
                return i => dv[i][ten]?.ToString() ?? "";
            }
            if (laTanBinh)
            {
                Func<HistoryTanBinhDTO, string?> f = ten switch
                {
                    "HoVaTen" => x => x.HoVaTen,
                    "SoHieu" => x => x.SoHieu,
                    "DonVi" => x => x.DonVi,
                    "TinhTrang" => x => x.TinhTrang,
                    "GhiChu" => x => x.GhiChu,
                    "TS_Loai1" => x => x.TS_Loai1,
                    "TS_Loai2" => x => x.TS_Loai2,
                    "TS_Loai3" => x => x.TS_Loai3,
                    "TS_Loai4" => x => x.TS_Loai4,
                    _ => x => x.DuLieuThang.TryGetValue(ten, out var v) ? v : (x.CotPhatSinh.TryGetValue(ten, out var p) ? p : "")
                };
                return i => f(cacheTanBinh[i]) ?? "";
            }
            Func<HistoryCBCSDTO, string?> g;
            switch (ten)
            {
                case "HoVaTen": g = x => x.HoVaTen; break;
                case "SoHieu": g = x => x.SoHieu; break;
                case "DonVi": g = x => x.DonVi; break;
                case "TinhTrang": g = x => x.TinhTrang; break;
                case "GhiChu": g = x => x.GhiChu; break;
                case "KQ_ThiDua_Nam_Cu": g = x => x.KQ_TD; break;
                case "KQ_XepLoaiCB_Nam_Cu": g = x => x.KQ_XL_CB; break;
                case "KQ_XepLoaiDangVien_Nam_Cu": g = x => x.KQ_XL_DV; break;
                case "Thang_12_Nam_Cu": g = x => x.T12; break;
                case "Sau_Thang_Dau_Nam": g = x => x.Sau_Thang_Dau_Nam; break;
                case "TongKet_Nam": g = x => x.TongKet_Nam; break;
                case "TS_Loai1": g = x => x.TS_Loai1; break;
                case "TS_Loai2": g = x => x.TS_Loai2; break;
                case "TS_Loai3": g = x => x.TS_Loai3; break;
                case "TS_Loai4": g = x => x.TS_Loai4; break;
                default:
                    if (ten.StartsWith("Thang_") && int.TryParse(ten.Substring(6), out int t))
                        g = x => t >= 1 && t <= x.Thang.Length ? x.Thang[t - 1] : "";   // chặn tràn chỉ số (vd Thang_12)
                    else
                        g = x => x.CotPhatSinh.TryGetValue(ten, out var p) ? p : "";
                    break;
            }
            return i => g(cacheCBCS[i]) ?? "";
        }
        public static void CapNhatTinhTrangThiDuaNamCu(string pathCsdl2, string pathCsdlNamCu)
        {
            if (string.IsNullOrEmpty(pathCsdlNamCu) || !File.Exists(pathCsdlNamCu)) return;
            if (!File.Exists(pathCsdl2)) return;
            // Cả bảng đích lẫn danh sách gốc theo chế độ của CHÍNH TỆP năm cũ, không theo chế độ đang chạy
            var cheDoTep = Module_CheDoDoiTuong.TuTenTep(pathCsdlNamCu);
            string tableDich = Module_CheDoDoiTuong.ThiDuaThang(cheDoTep), bangGoc = Module_CheDoDoiTuong.DanhSach(cheDoTep);
            try
            {
                var hashSoHieuCsdl2 = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                // Danh sách gốc có Số hiệu không giải mã được => chưa kết luận ai đã chuyển công tác (cùng luật Form3_2_ThiDua_CaNhan / Khen thưởng)
                bool gocCoOHong = false;
                using (var cn2 = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(pathCsdl2, chiDoc: true)))
                {
                    cn2.Open();
                    using var cmd = new SqliteCommand($"SELECT SoHieu FROM {bangGoc}", cn2);
                    using var rd = cmd.ExecuteReader();
                    while (rd.Read())
                    {
                        string encSh = rd["SoHieu"]?.ToString() ?? "";
                        if (Module_BaoMatAES.LaOHong(encSh)) { gocCoOHong = true; continue; }
                        string? plainSh = SafeDecrypt(encSh)?.Trim();
                        if (!string.IsNullOrEmpty(plainSh))
                        {
                            hashSoHieuCsdl2.Add(plainSh);
                        }
                    }
                }
                var idDangCongTac = new List<int>();
                var idChuyenCongTac = new List<int>();
                using (var cnNamCu = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(pathCsdlNamCu, chiDoc: true)))
                {
                    cnNamCu.Open();
                    using var cmd = new SqliteCommand($"SELECT ID, SoHieu, TinhTrang FROM [{tableDich}]", cnNamCu);
                    using var rd = cmd.ExecuteReader();
                    while (rd.Read())
                    {
                        int id = Convert.ToInt32(rd["ID"]);
                        string encSh = rd["SoHieu"]?.ToString() ?? "";
                        string? plainSh = SafeDecrypt(encSh)?.Trim();
                        string ttHienTai = rd["TinhTrang"]?.ToString()?.Trim() ?? "";
                        bool tonTaiInCsdl2 = !string.IsNullOrEmpty(plainSh) && hashSoHieuCsdl2.Contains(plainSh);
                        if (tonTaiInCsdl2)
                        {
                            if (ttHienTai != Module_HeThong.TT_DANG_CONG_TAC) idDangCongTac.Add(id);
                        }
                        else if (!gocCoOHong && !Module_BaoMatAES.LaOHong(encSh))   // ô Số hiệu của chính dòng này hỏng: không biết là ai, giữ nguyên
                        {
                            if (ttHienTai != Module_HeThong.TT_CHUYEN_CONG_TAC) idChuyenCongTac.Add(id);
                        }
                    }
                }
                if (idDangCongTac.Count == 0 && idChuyenCongTac.Count == 0) return;
                using (var cnNamCu = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(pathCsdlNamCu)))
                {
                    cnNamCu.Open();
                    using var tran = cnNamCu.BeginTransaction();
                    try
                    {
                        if (idDangCongTac.Count > 0)
                        {
                            using var cmdUpd = new SqliteCommand($"UPDATE [{tableDich}] SET TinhTrang = 'Đang công tác' WHERE ID = @id", cnNamCu, tran);
                            cmdUpd.Parameters.Add("@id", SqliteType.Integer);
                            foreach (int id in idDangCongTac)
                            {
                                cmdUpd.Parameters["@id"].Value = id;
                                cmdUpd.ExecuteNonQuery();
                            }
                        }
                        if (idChuyenCongTac.Count > 0)
                        {
                            using var cmdUpd = new SqliteCommand($"UPDATE [{tableDich}] SET TinhTrang = 'Chuyển công tác' WHERE ID = @id", cnNamCu, tran);
                            cmdUpd.Parameters.Add("@id", SqliteType.Integer);
                            foreach (int id in idChuyenCongTac)
                            {
                                cmdUpd.Parameters["@id"].Value = id;
                                cmdUpd.ExecuteNonQuery();
                            }
                        }
                        tran.Commit();
                    }
                    catch
                    {
                        tran.Rollback();
                        throw;
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Lỗi cập nhật TinhTrang CSDL năm cũ: " + ex.Message);
            }
        }
        public static void CapNhatTinhTrangLichSuTuDanhSachGoc(string pathCsdl2, string pathCsdlNamCu)
        {
            if (string.IsNullOrEmpty(pathCsdlNamCu) || !File.Exists(pathCsdlNamCu)) return;
            if (string.IsNullOrEmpty(pathCsdl2) || !File.Exists(pathCsdl2)) return;
            // Cả bảng đích lẫn danh sách gốc theo chế độ của CHÍNH TỆP năm cũ, không theo chế độ đang chạy
            var cheDoTep = Module_CheDoDoiTuong.TuTenTep(pathCsdlNamCu);
            string tableDich = Module_CheDoDoiTuong.ThiDuaThang(cheDoTep), bangGoc = Module_CheDoDoiTuong.DanhSach(cheDoTep);
            try
            {
                var hashSoHieuCsdl2 = new HashSet<string>(10000, StringComparer.OrdinalIgnoreCase);
                // Danh sách gốc có Số hiệu không giải mã được => chưa kết luận ai đã chuyển công tác (cùng luật Form3_2_ThiDua_CaNhan / Khen thưởng)
                bool gocCoOHong = false;
                using (var cn2 = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(pathCsdl2, chiDoc: true, cacheChung: true)))
                {
                    cn2.Open();
                    using var cmd = new SqliteCommand($"SELECT SoHieu FROM {bangGoc} WHERE SoHieu IS NOT NULL AND SoHieu <> ''", cn2);
                    using var rd = cmd.ExecuteReader();
                    while (rd.Read())
                    {
                        string rawSh = rd.GetString(0);
                        if (Module_BaoMatAES.LaOHong(rawSh)) { gocCoOHong = true; continue; }
                        string plainSh = SafeDecrypt(rawSh);
                        if (!string.IsNullOrWhiteSpace(plainSh))
                        {
                            hashSoHieuCsdl2.Add(plainSh.Trim());
                        }
                    }
                }
                if (hashSoHieuCsdl2.Count == 0) return;
                using (var cnCu = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(pathCsdlNamCu)))
                {
                    cnCu.Open();
                    using (var cmdPragma = new SqliteCommand("PRAGMA synchronous = NORMAL; PRAGMA journal_mode = WAL;", cnCu))
                    {
                        cmdPragma.ExecuteNonQuery();
                    }
                    if (!Module_HeThong.TonTaiBang(cnCu, null, tableDich)) return;
                    var updateQueue = new List<(int id, string ttMoi)>(10000);
                    using (var cmdSelect = new SqliteCommand($"SELECT ID, SoHieu, TinhTrang FROM [{tableDich}]", cnCu))
                    using (var rd = cmdSelect.ExecuteReader())
                    {
                        while (rd.Read())
                        {
                            int id = rd.GetInt32(0);
                            string rawSh = rd.IsDBNull(1) ? "" : rd.GetString(1);
                            string ttCu = rd.IsDBNull(2) ? "" : rd.GetString(2).Trim();
                            string plainSh = SafeDecrypt(rawSh).Trim();
                            string ttMoi = (!string.IsNullOrEmpty(plainSh) && hashSoHieuCsdl2.Contains(plainSh))
                                ? Module_HeThong.TT_DANG_CONG_TAC
                                : Module_HeThong.TT_CHUYEN_CONG_TAC;
                            // Không đủ căn cứ để chuyển sang "Chuyển công tác": gốc có ô hỏng, hoặc ô Số hiệu của chính dòng này hỏng
                            if (ttMoi == Module_HeThong.TT_CHUYEN_CONG_TAC && (gocCoOHong || Module_BaoMatAES.LaOHong(rawSh))) continue;
                            if (!string.Equals(ttCu, ttMoi, StringComparison.OrdinalIgnoreCase))
                            {
                                updateQueue.Add((id, ttMoi));
                            }
                        }
                    }
                    if (updateQueue.Count > 0)
                    {
                        using var tran = cnCu.BeginTransaction();
                        try
                        {
                            using var cmdUpd = new SqliteCommand($"UPDATE [{tableDich}] SET TinhTrang = @tt WHERE ID = @id", cnCu, tran);
                            var pTt = cmdUpd.Parameters.Add("@tt", SqliteType.Text);
                            var pId = cmdUpd.Parameters.Add("@id", SqliteType.Integer);
                            cmdUpd.Prepare();
                            foreach (var item in updateQueue)
                            {
                                pTt.Value = item.ttMoi;
                                pId.Value = item.id;
                                cmdUpd.ExecuteNonQuery();
                            }
                            tran.Commit();
                        }
                        catch
                        {
                            tran.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Lỗi Cốt lõi Đồng Bộ Tình Trạng Lịch Sử: {ex.Message}");
            }
        }
        /// </summary>
        public static bool LaPhienBanCBCS()
        {
            try
            {
                // Cùng nguồn với việc chọn bảng (CheDoHienTai): chưa đặt phiên bản = CBCS. Bản cũ trả false khi chuỗi rỗng
                // => ẩn tính năng CBCS trong khi dữ liệu vẫn đọc/ghi bảng _CBCS (hai nơi hiểu chế độ khác nhau).
                return Module_TaiKhoan.CheDoHienTai == CheDoDoiTuong.CBCS;
            }
            catch
            {
                return false;
            }
        }
        /// <summary>
        /// Có ít nhất 1 tệp thi đua CBCS năm cũ (ThiDua_CBCS_Nam*.db) còn dữ liệu cá nhân để đồng bộ hay không.
        /// Tệp chỉ còn bảng tập thể (bảng cá nhân đã xóa/trống) không tính. Chỉ đọc, không xóa/sửa tệp.
        /// </summary>
        public static bool CoCSDLThiDuaCBCSNamCu()
        {
            try
            {
                string dir = Module_DanduongGPS.ThuMucLichSuThiDua;
                if (!Directory.Exists(dir)) return false;
                string bangThiDua = Module_CheDoDoiTuong.ThiDuaThang(CheDoDoiTuong.CBCS);
                foreach (string file in Directory.EnumerateFiles(dir, "ThiDua_CBCS_Nam*.db"))
                {
                    try
                    {
                        using var cn = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(file, chiDoc: true, pooling: false));
                        cn.Open();
                        string bang = Module_TenCotKhongDau.TenBangCoTrongTep(cn, bangThiDua);   // tệp bản trước còn tên bảng cũ
                        using var cmd = cn.CreateCommand();
                        cmd.CommandText = $"SELECT EXISTS(SELECT 1 FROM [{bang}] LIMIT 1)";
                        if (Convert.ToInt64(cmd.ExecuteScalar()) == 1) return true;
                    }
                    catch (Exception ex)   // tệp không có bảng cá nhân / đang khóa / hỏng => xét tệp kế tiếp
                    {
                        Debug.WriteLine($"[CoCSDLThiDuaCBCSNamCu] {file}: {ex.Message}");
                    }
                }
            }
            catch (Exception ex) { Debug.WriteLine("[CoCSDLThiDuaCBCSNamCu] " + ex.Message); }
            return false;
        }
        /// <summary>Ẩn/hiện menu đồng bộ năm cũ: chỉ hiện ở CBCS VÀ khi có CSDL thi đua năm cũ.</summary>
        public static void CapNhatAnHienMenuDongBo(ToolStripItem menuItem)
        {
            if (menuItem == null) return;
            // Dùng Available thay vì Visible để WinForms ẩn tuyệt đối trên ToolStrip/ContextMenu
            menuItem.Available = LaPhienBanCBCS() && CoCSDLThiDuaCBCSNamCu();
        }
    }
}