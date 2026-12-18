// TÓM TẮT MODULE Module_BoLoc (tự sinh bằng công cụ quét Roslyn E:\25. TomTatModule, không sửa tay, chạy lại công cụ để cập nhật)
// Khai báo: Module_BoLocKhenThuong (static class), BoLocDanhSach (class)
// Được dùng ở 19 tệp: 15 form, 4 module.
//    Các form gọi: Form1_9_HeThong_NhatKy, Form2_2_PhanLoai_DanhSach, Form2_3_PhanLoai_NhapCBCS, Form2_10_PhanLoai_CBCSTrongDienQuanLy,
//       Form3_1_ThiDua_Vo, Form3_2_ThiDua_CaNhan, Form3_4_ThiDua_CaNhanNamCu, Form3_9_ThiDua_TinhPhanLoaiThang, Form4_2_KhenThuong_CaNhan,
//       Form4_3_KhenThuong_TapThe, Form4_4_KhenThuong_CaNhanNamCu, Form4_5_KhenThuong_TapTheNamCu, Form4_6_KhenThuong_ChiTiet, Form5_2_BaNhat_QuanLy,
//       Form5_3_BaNhat_SoVang
//    Các module gọi: Module_GiaoDien_4_2_KhenThuong_CaNhan, Module_GiaoDien_4_3_KhenThuong_TapThe, Module_GiaoDien_4_5_KhenThuong_TapTheNamCu,
//       Module_HoTroLuuDataTheoNamCu
//
// 1. Lớp BoLocDanhSach được dùng ở 1 tệp:
//    - Form2_2_PhanLoai_DanhSach, trong hàm: ApDungBoLoc, BoLoc, _boLoc
//
// 2. Hàm BoLocDanhSach.CapNhatDong được gọi ở 1 tệp:
//    - Form2_2_PhanLoai_DanhSach, trong hàm: CapNhatDongTaiCho, GanPhanLoaiChoCacDongDaChonAsync
//
// 3. Hàm BoLocDanhSach.ChuanGhiChu được gọi ở 6 tệp:
//    - Form2_3_PhanLoai_NhapCBCS, trong hàm: DamBaoCotGhiChuLoc
//    - Form3_9_ThiDua_TinhPhanLoaiThang, trong hàm: DamBaoCotGhiChuLoc
//    - Form4_2_KhenThuong_CaNhan, trong hàm: ApDungBoLoc
//    - Form4_3_KhenThuong_TapThe, trong hàm: LoadDataToGridAsync
//    - Form4_4_KhenThuong_CaNhanNamCu, trong hàm: ApDungBoLoc
//    - Form5_3_BaNhat_SoVang, trong hàm: ChuanBiCotLoc
//
// 4. Hàm BoLocDanhSach.ChuanHoaTimKiem được gọi ở 6 tệp:
//    - Form2_10_PhanLoai_CBCSTrongDienQuanLy, trong hàm: DocDanhSach
//    - Form3_2_ThiDua_CaNhan, trong hàm: ApplyFilter_Standard, CapNhatBoDemDataMax, CapNhatDongCheDoThuong, DocDataMaxCBCS, DocDataMaxTanBinh,
//         DocGoiThuong, và 1 hàm khác
//    - Form3_4_ThiDua_CaNhanNamCu, trong hàm: DocGoiLichSu, LayTimKiemChuan
//    - Form4_2_KhenThuong_CaNhan, trong hàm: ApDungBoLoc, TaiDanhSachTuCSDL
//    - Form4_3_KhenThuong_TapThe, trong hàm: DocToanBoBang
//    - Form4_4_KhenThuong_CaNhanNamCu, trong hàm: ApDungBoLoc, TaiDanhSachTuCSDL
//
// 5. Hàm BoLocDanhSach.CungTap được gọi ở 1 tệp:
//    - Form2_2_PhanLoai_DanhSach, trong hàm: ApDungBoLoc, GanPhanLoaiChoCacDongDaChonAsync
//
// 6. Hàm BoLocDanhSach.Loc được gọi ở 1 tệp:
//    - Form2_2_PhanLoai_DanhSach, trong hàm: ApDungBoLoc
//
// 7. Thuộc tính BoLocDanhSach.SoDong được dùng ở 1 tệp:
//    - Form2_2_PhanLoai_DanhSach, trong hàm: ApDungBoLoc
//
// 8. Hàm BoLocDanhSach.TaoTu được gọi ở 1 tệp:
//    - Form2_2_PhanLoai_DanhSach, trong hàm: ApDungBoLoc, ReloadDuLieuNoiBo
//
// 9. Hàm BoLocDanhSach.ViTriCuaNguon được gọi ở 1 tệp:
//    - Form2_2_PhanLoai_DanhSach, trong hàm: TimViTriTrongLuoi
//
// 10. Hàm Module_BoLocKhenThuong.BaoKhoNamCuThayDoi được gọi ở 3 tệp:
//    - Form4_2_KhenThuong_CaNhan, trong hàm: toolStripMenuItem_LuuKetQuaThiDuaTheoNam_Click
//    - Form4_4_KhenThuong_CaNhanNamCu, trong hàm: DonSauKhiSua
//    - Form4_5_KhenThuong_TapTheNamCu, trong hàm: kryptonButton_XoaKhenThuong_Click, xoaToanBoDuLieu_ToolStripMenuItem_Click
//
// 11. Hằng Module_BoLocKhenThuong.COT_TIM_KIEM được dùng ở 3 tệp:
//    - Form2_3_PhanLoai_NhapCBCS, trong hàm: ApDungBoLoc, GanDuLieuLenGrid
//    - Form3_9_ThiDua_TinhPhanLoaiThang, trong hàm: BuildFilterString
//    - Form5_2_BaNhat_QuanLy, trong hàm: ThucHienLocDuLieu
//
// 12. Hàm Module_BoLocKhenThuong.Chuoi được gọi ở 4 tệp:
//    - Form2_3_PhanLoai_NhapCBCS, trong hàm: ApDungBoLoc
//    - Form3_9_ThiDua_TinhPhanLoaiThang, trong hàm: ApDungBoLoc
//    - Form5_2_BaNhat_QuanLy, trong hàm: CapNhatComboBoLocKep
//    - Form5_3_BaNhat_SoVang, trong hàm: LocDuLieu
//
// 13. Hàm Module_BoLocKhenThuong.CoDuLieuBang được gọi ở 2 tệp:
//    - Form3_4_ThiDua_CaNhanNamCu, trong hàm: LoadDanhSachFileLichSu
//    - Form4_5_KhenThuong_TapTheNamCu, trong hàm: DongBoDanhSachNamMotLuotAsync
//
// 14. Hàm Module_BoLocKhenThuong.CungChiSo được gọi ở 2 tệp:
//    - Form3_4_ThiDua_CaNhanNamCu, trong hàm: ApplyFilter
//    - Form4_3_KhenThuong_TapThe, trong hàm: GanLuoi
//
// 15. Hàm Module_BoLocKhenThuong.DamBaoCotTimKiem được gọi ở 4 tệp:
//    - Form2_3_PhanLoai_NhapCBCS, trong hàm: DocDanhSachNhap, GanDuLieuLenGrid
//    - Form3_9_ThiDua_TinhPhanLoaiThang, trong hàm: ThemCotXuLy
//    - Form5_2_BaNhat_QuanLy, trong hàm: DocBangBaNhat
//    - Form5_3_BaNhat_SoVang, trong hàm: ChuanBiCotLoc
//
// 16. Hàm Module_BoLocKhenThuong.DatRongDanhSach được gọi ở 5 tệp:
//    - Form2_3_PhanLoai_NhapCBCS, trong hàm: ApDungBoLoc
//    - Form3_9_ThiDua_TinhPhanLoaiThang, trong hàm: ApDungBoLoc
//    - Form4_2_KhenThuong_CaNhan, trong hàm: CapNhatComboBoLocKep
//    - Form4_3_KhenThuong_TapThe, trong hàm: LoadDataToGridAsync
//    - Form4_4_KhenThuong_CaNhanNamCu, trong hàm: CapNhatComboBoLocKep
//
// 17. Hàm Module_BoLocKhenThuong.DauVetTep được gọi ở 4 tệp:
//    - Form3_1_ThiDua_Vo, trong hàm: ChuKyDuLieu
//    - Form4_4_KhenThuong_CaNhanNamCu, trong hàm: Form4_4_KhenThuong_CaNhanNamCu_VisibleChanged_LamMoiNam, TaiDanhSachTuCSDL, TaiVaApDungMotLanAsync,
//         kryptonButton_GoiFromChiTietKhenThuong_Click
//    - Form4_5_KhenThuong_TapTheNamCu, trong hàm: BuildGlobalCacheAsync, DongBoDanhSachNamMotLuotAsync
//    - Module_HoTroLuuDataTheoNamCu, trong hàm: DaXetVaChuaDoi, XoaTepLichSuNeuRong
//
// 18. Hàm Module_BoLocKhenThuong.DieuKienTimKiem được gọi ở 4 tệp:
//    - Form2_3_PhanLoai_NhapCBCS, trong hàm: ApDungBoLoc
//    - Form3_9_ThiDua_TinhPhanLoaiThang, trong hàm: BuildFilterString
//    - Form5_2_BaNhat_QuanLy, trong hàm: ThucHienLocDuLieu
//    - Form5_3_BaNhat_SoVang, trong hàm: LocDuLieu
//
// 19. Hàm Module_BoLocKhenThuong.DongConSong được gọi ở 4 tệp:
//    - Form2_3_PhanLoai_NhapCBCS, trong hàm: ApDungBoLoc
//    - Form3_9_ThiDua_TinhPhanLoaiThang, trong hàm: ApDungBoLoc
//    - Form5_2_BaNhat_QuanLy, trong hàm: CapNhatComboBoLocKep
//    - Form5_3_BaNhat_SoVang, trong hàm: LocDuLieu
//
// 20. Hằng Module_BoLocKhenThuong.GhiChuTrong được dùng ở 2 tệp:
//    - Form3_9_ThiDua_TinhPhanLoaiThang, trong hàm: GHICHU_TRONG
//    - Form5_3_BaNhat_SoVang, trong hàm: BoChonGhiChuKhongCon, LocDuLieu, NapDanhSachGhiChu
//
// 21. Hàm Module_BoLocKhenThuong.GiaTriLoc được gọi ở 8 tệp:
//    - Form2_2_PhanLoai_DanhSach, trong hàm: ApDungBoLoc
//    - Form2_3_PhanLoai_NhapCBCS, trong hàm: ApDungBoLoc
//    - Form3_4_ThiDua_CaNhanNamCu, trong hàm: ApplyFilter
//    - Form4_2_KhenThuong_CaNhan, trong hàm: ApDungBoLoc
//    - Form4_3_KhenThuong_TapThe, trong hàm: LoadDataToGridAsync
//    - Form4_4_KhenThuong_CaNhanNamCu, trong hàm: ApDungBoLoc
//    - Form4_5_KhenThuong_TapTheNamCu, trong hàm: LoadDataToGridAsync, VeKhongLocNeuKhongCon
//    - Form5_3_BaNhat_SoVang, trong hàm: BoChonGhiChuKhongCon, LocDuLieu
//
// 22. Sự kiện Module_BoLocKhenThuong.KhoNamCuThayDoi được dùng ở 1 tệp:
//    - Form4_5_KhenThuong_TapTheNamCu, trong hàm: khởi tạo
//
// 23. Hàm Module_BoLocKhenThuong.KhopCotTimKiem được gọi ở 4 tệp:
//    - Form2_3_PhanLoai_NhapCBCS, trong hàm: ApDungBoLoc
//    - Form3_9_ThiDua_TinhPhanLoaiThang, trong hàm: ApDungBoLoc
//    - Form5_2_BaNhat_QuanLy, trong hàm: CapNhatComboBoLocKep
//    - Form5_3_BaNhat_SoVang, trong hàm: LocDuLieu
//
// 24. Hàm Module_BoLocKhenThuong.KhopTuKhoa được gọi ở 5 tệp:
//    - Form2_10_PhanLoai_CBCSTrongDienQuanLy, trong hàm: ApplyFilter_Virtual
//    - Form3_4_ThiDua_CaNhanNamCu, trong hàm: ApplyFilter
//    - Form4_2_KhenThuong_CaNhan, trong hàm: ApDungBoLoc
//    - Form4_3_KhenThuong_TapThe, trong hàm: LoadDataToGridAsync
//    - Form4_4_KhenThuong_CaNhanNamCu, trong hàm: ApDungBoLoc
//
// 25. Hàm Module_BoLocKhenThuong.LocKep được gọi ở 6 tệp:
//    - Form2_3_PhanLoai_NhapCBCS, trong hàm: ApDungBoLoc
//    - Form2_10_PhanLoai_CBCSTrongDienQuanLy, trong hàm: ApplyFilter_Virtual
//    - Form3_9_ThiDua_TinhPhanLoaiThang, trong hàm: ApDungBoLoc
//    - Form4_3_KhenThuong_TapThe, trong hàm: LoadDataToGridAsync
//    - Form5_2_BaNhat_QuanLy, trong hàm: CapNhatComboBoLocKep
//    - Form5_3_BaNhat_SoVang, trong hàm: LocDuLieu
//
// 26. Hàm Module_BoLocKhenThuong.NapLaiCombo được gọi ở 13 tệp:
//    - Form1_9_HeThong_NhatKy, trong hàm: CapNhatComboBoLocKep
//    - Form2_2_PhanLoai_DanhSach, trong hàm: CapNhatComboDonViTheoBoLocKep, CapNhatComboGhiChuTheoBoLocKep
//    - Form2_3_PhanLoai_NhapCBCS, trong hàm: ApDungBoLoc
//    - Form2_10_PhanLoai_CBCSTrongDienQuanLy, trong hàm: ApplyFilter_Virtual
//    - Form3_2_ThiDua_CaNhan, trong hàm: CapNhatComboBoLocKep
//    - Form3_4_ThiDua_CaNhanNamCu, trong hàm: ApplyFilter
//    - Form3_9_ThiDua_TinhPhanLoaiThang, trong hàm: ApDungBoLoc
//    - Form4_2_KhenThuong_CaNhan, trong hàm: CapNhatComboBoLocKep
//    - Form4_3_KhenThuong_TapThe, trong hàm: LoadDataToGridAsync
//    - Form4_4_KhenThuong_CaNhanNamCu, trong hàm: CapNhatComboBoLocKep
//    - Form4_5_KhenThuong_TapTheNamCu, trong hàm: LoadDataToGridAsync
//    - Form5_2_BaNhat_QuanLy, trong hàm: CapNhatComboBoLocKep
//    - Form5_3_BaNhat_SoVang, trong hàm: LocDuLieu, NapDanhSachGhiChu
//
// 27. Hàm Module_BoLocKhenThuong.Px được gọi ở 1 tệp:
//    - Form4_6_KhenThuong_ChiTiet, trong hàm: DinhDangLuoi
//
// 28. Hằng Module_BoLocKhenThuong.RongNut được dùng ở 1 tệp:
//    - Module_GiaoDien_4_2_KhenThuong_CaNhan, trong hàm: DinhTheChiTiet
//
// 29. Hàm Module_BoLocKhenThuong.SapABC được gọi ở 13 tệp:
//    - Form1_9_HeThong_NhatKy, trong hàm: CapNhatComboBoLocKep
//    - Form2_2_PhanLoai_DanhSach, trong hàm: CapNhatComboGhiChuTheoBoLocKep
//    - Form2_3_PhanLoai_NhapCBCS, trong hàm: ApDungBoLoc
//    - Form2_10_PhanLoai_CBCSTrongDienQuanLy, trong hàm: ApplyFilter_Virtual
//    - Form3_2_ThiDua_CaNhan, trong hàm: CapNhatComboBoLocKep
//    - Form3_4_ThiDua_CaNhanNamCu, trong hàm: ApplyFilter
//    - Form3_9_ThiDua_TinhPhanLoaiThang, trong hàm: ApDungBoLoc
//    - Form4_2_KhenThuong_CaNhan, trong hàm: CapNhatComboBoLocKep
//    - Form4_3_KhenThuong_TapThe, trong hàm: LoadDataToGridAsync
//    - Form4_4_KhenThuong_CaNhanNamCu, trong hàm: CapNhatComboBoLocKep
//    - Form4_5_KhenThuong_TapTheNamCu, trong hàm: LoadDataToGridAsync
//    - Form5_2_BaNhat_QuanLy, trong hàm: CapNhatComboBoLocKep
//    - Form5_3_BaNhat_SoVang, trong hàm: NapDanhSachGhiChu
//
// 30. Hàm Module_BoLocKhenThuong.SapTheoThuTuChuan được gọi ở 9 tệp:
//    - Form2_2_PhanLoai_DanhSach, trong hàm: CapNhatComboDonViTheoBoLocKep
//    - Form2_3_PhanLoai_NhapCBCS, trong hàm: ApDungBoLoc
//    - Form2_10_PhanLoai_CBCSTrongDienQuanLy, trong hàm: ApplyFilter_Virtual
//    - Form3_4_ThiDua_CaNhanNamCu, trong hàm: ApplyFilter
//    - Form3_9_ThiDua_TinhPhanLoaiThang, trong hàm: ApDungBoLoc
//    - Form4_2_KhenThuong_CaNhan, trong hàm: CapNhatComboBoLocKep
//    - Form4_4_KhenThuong_CaNhanNamCu, trong hàm: CapNhatComboBoLocKep
//    - Form5_2_BaNhat_QuanLy, trong hàm: CapNhatComboBoLocKep
//    - Form5_3_BaNhat_SoVang, trong hàm: LocDuLieu
//
// 31. Hàm Module_BoLocKhenThuong.TachTuKhoa được gọi ở 7 tệp:
//    - Form2_3_PhanLoai_NhapCBCS, trong hàm: ApDungBoLoc
//    - Form2_10_PhanLoai_CBCSTrongDienQuanLy, trong hàm: ApplyFilter_Virtual
//    - Form3_4_ThiDua_CaNhanNamCu, trong hàm: ApplyFilter
//    - Form3_9_ThiDua_TinhPhanLoaiThang, trong hàm: ApDungBoLoc
//    - Form4_3_KhenThuong_TapThe, trong hàm: LoadDataToGridAsync
//    - Form5_2_BaNhat_QuanLy, trong hàm: ThucHienLocDuLieu
//    - Form5_3_BaNhat_SoVang, trong hàm: LocDuLieu
//
// 32. Hàm Module_BoLocKhenThuong.ThoatBang được gọi ở 2 tệp:
//    - Form3_9_ThiDua_TinhPhanLoaiThang, trong hàm: BuildFilterString
//    - Form5_3_BaNhat_SoVang, trong hàm: LocDuLieu
//
// 33. Hàm Module_BoLocKhenThuong.ThoatLike được gọi ở 1 tệp:
//    - Form3_9_ThiDua_TinhPhanLoaiThang, trong hàm: BuildFilterString
//
// 34. Hàm Module_BoLocKhenThuong.XepNutThaoTacGon được gọi ở 2 tệp:
//    - Module_GiaoDien_4_3_KhenThuong_TapThe, trong hàm: DinhNutThaoTac
//    - Module_GiaoDien_4_5_KhenThuong_TapTheNamCu, trong hàm: DinhNutThaoTac
//
// 35. Lớp TieuChiKep được dùng ở 6 tệp:
//    - Form2_3_PhanLoai_NhapCBCS, trong hàm: ApDungBoLoc
//    - Form2_10_PhanLoai_CBCSTrongDienQuanLy, trong hàm: ApplyFilter_Virtual
//    - Form3_9_ThiDua_TinhPhanLoaiThang, trong hàm: ApDungBoLoc
//    - Form4_3_KhenThuong_TapThe, trong hàm: LoadDataToGridAsync
//    - Form5_2_BaNhat_QuanLy, trong hàm: CapNhatComboBoLocKep
//    - Form5_3_BaNhat_SoVang, trong hàm: LocDuLieu
//
// 36. Thuộc tính TieuChiKep.Con được dùng ở 6 tệp:
//    - Form2_3_PhanLoai_NhapCBCS, trong hàm: ApDungBoLoc
//    - Form2_10_PhanLoai_CBCSTrongDienQuanLy, trong hàm: ApplyFilter_Virtual
//    - Form3_9_ThiDua_TinhPhanLoaiThang, trong hàm: ApDungBoLoc
//    - Form4_3_KhenThuong_TapThe, trong hàm: LoadDataToGridAsync
//    - Form5_2_BaNhat_QuanLy, trong hàm: CapNhatComboBoLocKep
//    - Form5_3_BaNhat_SoVang, trong hàm: LocDuLieu
// HẾT TÓM TẮT MODULE Module_BoLoc
// Tệp gộp (2026-11-30) từ 2 module: Module_BoLocKhenThuong, Module_LocDanhSach. Mỗi phần sau phần đầu bắt đầu bằng dòng "═══ Phần gộp từ ...".
using Krypton.Toolkit;
using System.Data;
using System.Globalization;
using System.Text;
namespace PhanMemThiDua2026
{
    /// <summary>
    /// Phần dùng chung của các trang khen thưởng (Form4_2_KhenThuong_CaNhan, Form4_3_KhenThuong_TapThe, Form4_4_KhenThuong_CaNhanNamCu, Form4_5_KhenThuong_TapTheNamCu) — riêng BỘ LỌC KÉP nay dùng cho mọi trang có
    /// nhiều ô lọc (Form2_2_PhanLoai_DanhSach, 10, 15, 29, 36, 42, 44, 46, 60): lõi <see cref="LocKep{T}"/> + cột ẩn tìm kiếm không dấu cho lưới RowFilter.
    ///  1. BỘ LỌC KÉP: mỗi combo chỉ liệt kê giá trị còn xuất hiện trong các dòng thỏa MỌI bộ lọc KHÁC (lọc theo đơn vị thì combo
    ///     hình thức/đơn vị khen chỉ còn những gì đơn vị đó có, và ngược lại) => không bao giờ chọn ra tổ hợp rỗng vô lý.
    ///     Giá trị đang chọn luôn được giữ trong danh sách (không tự đổi lựa chọn của người dùng). Danh sách không đổi thì không nạp lại.
    ///  2. Nút thao tác GỌN: bề ngang cố định theo DPI thay vì kéo giãn theo cả thẻ.
    ///  3. Tín hiệu "kho CSDL năm cũ đã đổi" để Form4_5_KhenThuong_TapTheNamCu (tập thể; Form4_4_KhenThuong_CaNhanNamCu thì tự quét lại khi hiện trang) — cùng đọc tệp KhenThuong_CBCS_Nam*.db —
    ///     luôn khớp nhau khi một tệp/bảng năm cũ bị xóa hoặc ghi đè.
    /// </summary>
    internal static class Module_BoLocKhenThuong
    {
        // ===================== 1. BỘ LỌC KÉP =====================
        /// <summary>
        /// Nạp lại Items của combo DropDownList: mục 0 = <paramref name="mucTatCa"/>, sau đó là <paramref name="giaTri"/> theo đúng thứ tự.
        /// Giữ nguyên giá trị đang chọn (thêm vào nếu không còn trong danh sách). Trả về true nếu đã nạp lại.
        /// Người gọi tự chặn sự kiện SelectedIndexChanged (cờ hoặc gỡ handler) trong lúc gọi.
        /// </summary>
        public static bool NapLaiCombo(ComboBox? cb, IReadOnlyList<string> giaTri, string mucTatCa)
        {
            if (cb == null || cb.IsDisposed) return false;
            string dangChon = cb.SelectedIndex > 0 ? (cb.GetItemText(cb.SelectedItem) ?? "") : "";
            var moi = new List<string>(giaTri.Count + 2) { mucTatCa };
            bool coDangChon = dangChon.Length == 0;
            foreach (var g in giaTri)
            {
                moi.Add(g);
                if (!coDangChon && Module_DonVi.CungDonVi(g, dangChon)) coDangChon = true;
            }
            if (!coDangChon) moi.Add(dangChon);   // giữ lựa chọn của người dùng dù tổ hợp hiện tại không còn dòng nào
            if (GiongNhau(cb, moi)) return false;
            cb.BeginUpdate();
            try
            {
                cb.Items.Clear();
                cb.Items.AddRange(moi.Cast<object>().ToArray());
                int idx = 0;
                if (dangChon.Length > 0)
                    for (int i = 1; i < moi.Count; i++)
                        if (Module_DonVi.CungDonVi(moi[i], dangChon)) { idx = i; break; }
                cb.SelectedIndex = idx;
            }
            finally { cb.EndUpdate(); }
            return true;
        }
        private static bool GiongNhau(ComboBox cb, List<string> moi)
        {
            if (cb.Items.Count != moi.Count) return false;
            for (int i = 0; i < moi.Count; i++)
                if (!string.Equals(cb.GetItemText(cb.Items[i]), moi[i], StringComparison.Ordinal)) return false;
            return true;
        }
        /// <summary>Mục đặc biệt của combo lọc Ghi chú: lọc các dòng chưa có ghi chú (Form3_9_ThiDua_TinhPhanLoaiThang, Form5_3_BaNhat_SoVang).</summary>
        public const string GhiChuTrong = "(Không có ghi chú)";
        /// <summary>Mở rộng danh sách thả xuống theo mục dài nhất (tối đa 600 px theo DPI) để đọc trọn câu ghi chú dài.</summary>
        public static void DatRongDanhSach(ComboBox? cb)
        {
            if (cb == null || cb.IsDisposed) return;
            int rong = cb.Width;
            foreach (var it in cb.Items)
                rong = Math.Max(rong, TextRenderer.MeasureText(cb.GetItemText(it), cb.Font).Width + SystemInformation.VerticalScrollBarWidth + 8);
            cb.DropDownWidth = Math.Min(rong, Px(cb, 600));
        }
        /// <summary>Giá trị lọc của combo: mục 0 ("Tất cả" / "") = không lọc => "".</summary>
        public static string GiaTriLoc(ComboBox? cb)
        {
            if (cb == null || cb.SelectedIndex <= 0) return "";
            return (cb.GetItemText(cb.SelectedItem) ?? "").Trim();
        }
        /// <summary>Tách từ khóa tìm tên: bỏ dấu, chữ thường, nhiều từ thì từ nào cũng phải có ("nguyen van" khớp "Nguyễn Văn An").</summary>
        public static string[] TachTuKhoa(string? s)
        {
            if (string.IsNullOrWhiteSpace(s)) return Array.Empty<string>();
            return BoLocDanhSach.ChuanHoaTimKiem(s.Trim()).Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        }
        public static bool KhopTuKhoa(string tenDaChuanHoa, string[] tu)
        {
            for (int i = 0; i < tu.Length; i++)
                if (tenDaChuanHoa.IndexOf(tu[i], StringComparison.Ordinal) < 0) return false;
            return true;
        }
        /// <summary>
        /// Sắp xếp đơn vị: đơn vị đã khai báo đứng trước (đúng thứ tự cán bộ quy định, hiện bằng tên đã khai báo), còn lại xếp tự nhiên.
        /// Tên đơn vị so khớp CHÍNH XÁC (chuỗi nguyên văn).
        /// </summary>
        public static List<string> SapTheoThuTuChuan(IEnumerable<string> tap, IReadOnlyList<string>? thuTuChuan)
        {
            if (thuTuChuan == null) return SapABC(tap);
            return Module_DonVi.TaoBangThuTu(thuTuChuan).SapXep(tap);
        }
        public static List<string> SapABC(IEnumerable<string> tap)
        {
            var con = new HashSet<string>(tap.Where(s => !string.IsNullOrWhiteSpace(s)), StringComparer.OrdinalIgnoreCase);
            return con.OrderBy(x => x, StringComparer.CurrentCultureIgnoreCase).ToList();
        }
        /// <summary>Một combo tham gia BỘ LỌC KÉP: giá trị đang chọn ("" = không lọc) + cách đọc giá trị của 1 dòng.</summary>
        public sealed class TieuChiKep<T>
        {
            /// <param name="laDonVi">true: cột tên đơn vị — so khớp chuỗi tên CHÍNH XÁC (nguyên văn, đã Trim).</param>
            public TieuChiKep(string giaTri, Func<T, string?> lay, Func<string, bool>? hopLe = null, bool laDonVi = false)
            {
                GiaTri = (giaTri ?? "").Trim();
                Lay = lay;
                HopLe = hopLe;
                _laDonVi = laDonVi;
                _khoaGiaTri = laDonVi ? Module_DonVi.GiaTriSoKhop(GiaTri) : "";
                Con = new HashSet<string>(laDonVi ? Module_DonVi.SoSanhBang : StringComparer.OrdinalIgnoreCase);
            }
            private readonly bool _laDonVi;
            private readonly string _khoaGiaTri;
            public string GiaTri { get; }
            public Func<T, string?> Lay { get; }
            public Func<string, bool>? HopLe { get; }
            /// <summary>Kết quả: các giá trị còn xuất hiện trong những dòng thỏa MỌI bộ lọc KHÁC (danh sách mới của combo này).</summary>
            public HashSet<string> Con { get; }
            internal bool Khop(string v) => GiaTri.Length == 0 || (_laDonVi
                ? string.Equals(Module_DonVi.GiaTriSoKhop(v), _khoaGiaTri, StringComparison.Ordinal)
                : string.Equals(v, GiaTri, StringComparison.OrdinalIgnoreCase));
        }
        /// <summary>
        /// Lọc + dựng BỘ LỌC KÉP trong 1 lượt duyệt: trả về chỉ số các dòng thỏa <paramref name="dieuKienChung"/> (tên, tình trạng...)
        /// và MỌI combo; đồng thời mỗi <see cref="TieuChiKep{T}.Con"/> nhận các giá trị còn có trong dòng thỏa mọi điều kiện còn lại.
        /// Dòng trượt đúng 1 combo chỉ góp giá trị cho combo đó; trượt từ 2 combo trở lên thì bỏ hẳn. Giá trị so khớp chính xác
        /// (không phân biệt hoa/thường, đã Trim): chọn "Sư đoàn" không ra lẫn "Sư đoàn 10".
        /// </summary>
        public static List<int> LocKep<T>(IReadOnlyList<T> ds, Func<T, bool>? dieuKienChung, params TieuChiKep<T>[] tieuChi)
        {
            int n = ds.Count, m = tieuChi.Length;
            var kq = new List<int>(n);
            var giaTri = new string[m];
            for (int i = 0; i < n; i++)
            {
                T x = ds[i];
                if (dieuKienChung != null && !dieuKienChung(x)) continue;
                int truot = -1, soTruot = 0;
                for (int k = 0; k < m; k++)
                {
                    string v = (tieuChi[k].Lay(x) ?? "").Trim();
                    giaTri[k] = v;
                    if (!tieuChi[k].Khop(v)) { soTruot++; truot = k; if (soTruot > 1) break; }
                }
                if (soTruot > 1) continue;
                for (int k = 0; k < m; k++)
                {
                    if (soTruot == 1 && k != truot) continue;
                    var tc = tieuChi[k];
                    string v = giaTri[k];
                    if (v.Length > 0 && (tc.HopLe == null || tc.HopLe(v))) tc.Con.Add(v);
                }
                if (soTruot == 0) kq.Add(i);
            }
            return kq;
        }
        // ---------- Dùng cho các lưới gắn thẳng DataTable + DataView.RowFilter (Form3_9_ThiDua_TinhPhanLoaiThang, Form5_2_BaNhat_QuanLy, Form5_3_BaNhat_SoVang, Form2_3_PhanLoai_NhapCBCS) ----------
        /// <summary>Cột ẩn chứa chuỗi tìm kiếm đã bỏ dấu + chữ thường (ColumnMapping = Hidden, lưới đặt AutoGenerateColumns = false).</summary>
        public const string COT_TIM_KIEM = "__TimKiem";
        private const string KHOA_MOC_TIM_KIEM = "__TimKiem_Nguon";
        /// <summary>
        /// Bảo đảm bảng có cột <see cref="COT_TIM_KIEM"/> = ghép các cột nguồn (bỏ dấu, chữ thường, cách nhau "|") và điền cho mọi dòng.
        /// Gắn 1 lần cho mỗi bảng: sửa ô nguồn / thêm dòng mới thì cột tìm kiếm tự cập nhật theo. Dòng đang Unchanged vẫn giữ Unchanged.
        /// Gọi TRƯỚC khi gắn bảng vào lưới (luồng nền được, khi bảng chưa dùng chung) để không bắn sự kiện đổi dòng lên lưới.
        /// </summary>
        public static void DamBaoCotTimKiem(System.Data.DataTable dt, params string[] cotNguon)
        {
            if (dt == null) return;
            if (!dt.Columns.Contains(COT_TIM_KIEM))
                dt.Columns.Add(new System.Data.DataColumn(COT_TIM_KIEM, typeof(string))
                { ColumnMapping = System.Data.MappingType.Hidden, DefaultValue = "" });
            int oTim = dt.Columns.IndexOf(COT_TIM_KIEM);
            int[] nguon = cotNguon.Select(c => dt.Columns.IndexOf(c)).Where(i => i >= 0).ToArray();
            foreach (System.Data.DataRow r in dt.Rows)
            {
                if (r.RowState == System.Data.DataRowState.Deleted || r.RowState == System.Data.DataRowState.Detached) continue;
                string v = ChuoiTimKiem(r, nguon);
                if (r[oTim] is string cu && string.Equals(cu, v, StringComparison.Ordinal)) continue;
                bool giuNguyen = r.RowState == System.Data.DataRowState.Unchanged;
                r[oTim] = v;
                if (giuNguyen) r.AcceptChanges();
            }
            if (dt.ExtendedProperties.ContainsKey(KHOA_MOC_TIM_KIEM)) { dt.ExtendedProperties[KHOA_MOC_TIM_KIEM] = nguon; return; }
            dt.ExtendedProperties[KHOA_MOC_TIM_KIEM] = nguon;
            dt.ColumnChanged += (s, e) =>
            {
                if (s is not System.Data.DataTable b || e.Column == null || e.Column.ColumnName == COT_TIM_KIEM) return;
                if (b.ExtendedProperties[KHOA_MOC_TIM_KIEM] is not int[] ng || Array.IndexOf(ng, e.Column.Ordinal) < 0) return;
                GhiChuoiTimKiem(e.Row, ng);
            };
            dt.RowChanged += (s, e) =>
            {
                if (e.Action != System.Data.DataRowAction.Add || s is not System.Data.DataTable b) return;
                if (b.ExtendedProperties[KHOA_MOC_TIM_KIEM] is int[] ng) GhiChuoiTimKiem(e.Row, ng);
            };
        }
        private static void GhiChuoiTimKiem(System.Data.DataRow r, int[] nguon)
        {
            if (r.RowState == System.Data.DataRowState.Deleted || r.RowState == System.Data.DataRowState.Detached) return;
            string v = ChuoiTimKiem(r, nguon);
            if (r[COT_TIM_KIEM] is string cu && string.Equals(cu, v, StringComparison.Ordinal)) return;
            r[COT_TIM_KIEM] = v;
        }
        private static string ChuoiTimKiem(System.Data.DataRow r, int[] nguon)
        {
            if (nguon.Length == 1) return BoLocDanhSach.ChuanHoaTimKiem(r[nguon[0]] as string ?? r[nguon[0]]?.ToString());
            var sb = new System.Text.StringBuilder();
            foreach (int o in nguon)
            {
                if (sb.Length > 0) sb.Append('|');
                sb.Append(BoLocDanhSach.ChuanHoaTimKiem(r[o] as string ?? r[o]?.ToString()));
            }
            return sb.ToString();
        }
        /// <summary>Điều kiện RowFilter "mỗi từ khóa (bỏ dấu) đều có mặt" trên cột tìm kiếm; rỗng = không lọc theo tên.</summary>
        public static string DieuKienTimKiem(string? tuKhoa)
        {
            var tu = TachTuKhoa(tuKhoa);
            if (tu.Length == 0) return "";
            return string.Join(" AND ", tu.Select(t => $"[{COT_TIM_KIEM}] LIKE '%{ThoatLike(t)}%'"));
        }
        /// <summary>Thoát chuỗi cho mẫu LIKE của RowFilter: nháy đơn + các ký tự đại diện * % [ ].</summary>
        public static string ThoatLike(string s)
        {
            var sb = new System.Text.StringBuilder(s.Length + 8);
            foreach (char ch in s)
            {
                if (ch == '\'') sb.Append("''");
                else if (ch is '*' or '%' or '[' or ']') sb.Append('[').Append(ch).Append(']');
                else sb.Append(ch);
            }
            return sb.ToString();
        }
        /// <summary>Thoát chuỗi cho phép so sánh "=" của RowFilter (chỉ nhân đôi nháy đơn, KHÔNG thoát ký tự LIKE).</summary>
        public static string ThoatBang(string s) => (s ?? "").Replace("'", "''");
        /// <summary>Dòng có khớp mọi từ khóa trên cột tìm kiếm không (cùng ngữ nghĩa với <see cref="DieuKienTimKiem"/>).</summary>
        public static bool KhopCotTimKiem(System.Data.DataRow r, string[] tu)
            => tu.Length == 0 || KhopTuKhoa(r[COT_TIM_KIEM] as string ?? "", tu);
        /// <summary>Chụp các dòng còn sống của bảng thành mảng (để chạy <see cref="LocKep{T}"/>).</summary>
        public static System.Data.DataRow[] DongConSong(System.Data.DataTable dt)
        {
            var kq = new List<System.Data.DataRow>(dt.Rows.Count);
            foreach (System.Data.DataRow r in dt.Rows)
                if (r.RowState != System.Data.DataRowState.Deleted && r.RowState != System.Data.DataRowState.Detached) kq.Add(r);
            return kq.ToArray();
        }
        /// <summary>Đọc chuỗi (đã Trim) của 1 cột, null/DBNull/không có cột = "".</summary>
        public static string Chuoi(System.Data.DataRow r, string cot)
        {
            var c = r.Table.Columns[cot];
            if (c == null) return "";
            object v = r[c];
            return v == null || v == DBNull.Value ? "" : (v as string ?? v.ToString() ?? "").Trim();
        }
        /// <summary>Hai danh sách chỉ số có giống hệt nhau (cùng thứ tự)?</summary>
        public static bool CungChiSo(IReadOnlyList<int>? a, IReadOnlyList<int>? b)
        {
            if (a == null || b == null || a.Count != b.Count) return false;
            for (int i = 0; i < a.Count; i++) if (a[i] != b[i]) return false;
            return true;
        }
        // ===================== 2. NÚT GỌN =====================
        /// <summary>Bề ngang chuẩn của nút có chữ + biểu tượng trên các trang khen thưởng (px thiết kế, nhân DPI ở nơi dùng).</summary>
        public const int RongNut = 116;
        public const int CaoNut = 34;
        public static int Px(Control c, int v) => (int)Math.Round(v * c.DeviceDpi / 96.0);
        /// <summary>
        /// Xếp khối nút của Form4_3_KhenThuong_TapThe/Form4_5_KhenThuong_TapTheNamCu thành MỘT hàng: [Giảm cỡ chữ][Tăng cỡ chữ] ... khoảng trống ... [Thêm][Sửa][Xóa].
        /// Bản cũ 2 hàng (cỡ chữ ở trên, 3 nút ở dưới, chia 3 cột 33%) và hàng nút chiếm 38% thẻ. Nay hàng nút cao cố định,
        /// phần còn lại của thẻ (tableLayoutPanel8) dành hết cho ô soạn thảo Nội dung khen thưởng.
        /// </summary>
        public static void XepNutThaoTacGon(TableLayoutPanel? t9, Control? them, Control? sua, Control? xoa, Control? giam, Control? tang)
        {
            if (t9 == null) return;
            int w = Px(t9, RongNut + 8);   // + khe giữa 2 nút
            int wCoChu = Px(t9, 44 + 6);   // nút cỡ chữ chỉ có biểu tượng
            int cao = Px(t9, CaoNut + 6);
            t9.SuspendLayout();
            try
            {
                t9.ColumnCount = 6;
                t9.ColumnStyles.Clear();
                t9.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, wCoChu));   // 0 giảm cỡ chữ
                t9.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, wCoChu));   // 1 tăng cỡ chữ
                t9.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));      // 2 khoảng trống
                for (int i = 0; i < 3; i++) t9.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, w));   // 3-5 Thêm/Sửa/Xóa
                t9.RowCount = 1;
                t9.RowStyles.Clear();
                t9.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
                DatO(t9, giam, 0, 0);
                DatO(t9, tang, 1, 0);
                DatO(t9, them, 3, 0);
                DatO(t9, sua, 4, 0);
                DatO(t9, xoa, 5, 0);
                foreach (var b in new[] { them, sua, xoa })
                {
                    if (b == null) continue;
                    b.Anchor = AnchorStyles.Left | AnchorStyles.Right;
                    b.Margin = new Padding(Px(t9, 4), 0, Px(t9, 4), 0);
                    b.Height = Px(t9, CaoNut);
                }
                foreach (var b in new[] { giam, tang })
                {
                    if (b == null) continue;
                    b.Anchor = AnchorStyles.Left;
                    b.Margin = new Padding(0, 0, Px(t9, 6), 0);
                    b.Size = new Size(Px(t9, 44), Px(t9, CaoNut));
                }
            }
            finally { t9.ResumeLayout(true); }
            // Thẻ chứa (tableLayoutPanel8): hàng nút cao cố định, hàng ô soạn thảo co giãn chiếm phần còn lại
            if (t9.Parent is TableLayoutPanel t8)
            {
                int hangNut = t8.GetRow(t9);
                if (hangNut < 0) return;
                t8.SuspendLayout();
                try
                {
                    while (t8.RowStyles.Count < t8.RowCount) t8.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
                    for (int i = 0; i < t8.RowStyles.Count; i++)
                        t8.RowStyles[i] = i == hangNut ? new RowStyle(SizeType.Absolute, cao + t9.Margin.Vertical)
                                                       : new RowStyle(SizeType.Percent, 100F);
                }
                finally { t8.ResumeLayout(true); }
            }
        }
        private static void DatO(TableLayoutPanel t, Control? c, int cot, int hang)
        {
            if (c == null || c.Parent != t) return;
            t.SetCellPosition(c, new TableLayoutPanelCellPosition(cot, hang));
        }
        // ===================== 3. KHO CSDL NĂM CŨ =====================
        /// <summary>
        /// Bắn khi một tệp KhenThuong_CBCS_Nam*.db được tạo / ghi đè / xóa dữ liệu (bảng giấy khen hoặc bảng tập thể).
        /// Tham số = đường dẫn tệp bị đổi (rỗng = không rõ, quét lại tất cả). Luôn bắn trên luồng giao diện.
        /// </summary>
        public static event Action<string>? KhoNamCuThayDoi;
        public static void BaoKhoNamCuThayDoi(string duongDan = "")
        {
            try { KhoNamCuThayDoi?.Invoke(duongDan ?? ""); }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine("[Module_BoLocKhenThuong.KhoNamCu] " + ex.Message); }
        }
        /// <summary>
        /// Tệp năm cũ còn bảng <paramref name="tenBang"/> và bảng đó còn ít nhất 1 dòng? Dùng để ẨN năm khỏi combo chọn CSDL khi dữ liệu
        /// của trang đó đã bị xóa hết: Form4_4_KhenThuong_CaNhanNamCu xét bảng giấy khen, Form4_5_KhenThuong_TapTheNamCu xét bảng tập thể (ThongKe_GiayKhen_* / ThongKe_KhenThuongTapThe_*).
        /// Tệp của bản trước còn tên bảng cũ vẫn đọc được (TenBangCoTrongTep). Tệp lỗi / khóa = không có.
        /// </summary>
        public static bool CoDuLieuBang(string? duongDan, string tenBang)
        {
            if (string.IsNullOrEmpty(duongDan) || !File.Exists(duongDan)) return false;
            string dauVet = DauVetTep(duongDan);
            if (dauVet.Length > 0 && _coDuLieu.TryGetValue((duongDan, tenBang), out var nho) && nho.DauVet == dauVet) return nho.Co;
            bool? co = DocCoDuLieuBang(duongDan, tenBang);
            if (co.HasValue) _coDuLieu[(duongDan, tenBang)] = (dauVet, co.Value);   // đọc lỗi / tệp đang khóa: không nhớ, lần sau đọc lại
            return co ?? false;
        }
        private static readonly System.Collections.Concurrent.ConcurrentDictionary<(string Tep, string Bang), (string DauVet, bool Co)> _coDuLieu = new();
        private static bool? DocCoDuLieuBang(string duongDan, string tenBang)
        {
            try
            {
                using var conn = new Microsoft.Data.Sqlite.SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(duongDan, chiDoc: true));
                conn.Open();
                tenBang = Module_TenCotKhongDau.TenBangCoTrongTep(conn, tenBang);
                if (!Module_HeThong.TonTaiBang(conn, null, tenBang)) return false;
                using var dem = conn.CreateCommand();
                dem.CommandText = $"SELECT EXISTS(SELECT 1 FROM \"{tenBang}\" LIMIT 1)";   // dừng ở dòng đầu, không đếm cả bảng
                return Convert.ToInt64(dem.ExecuteScalar()) == 1;
            }
            catch { return null; }
        }
        /// <summary>Dấu vết tệp (thời điểm ghi + kích thước, gồm cả tệp -wal): đổi = phải đọc lại, không đổi = dùng dữ liệu đang có trên RAM.</summary>
        public static string DauVetTep(string? duongDan)
        {
            if (string.IsNullOrEmpty(duongDan)) return "";
            try
            {
                var fi = new FileInfo(duongDan);
                if (!fi.Exists) return "";
                var wal = new FileInfo(duongDan + "-wal");
                return $"{fi.LastWriteTimeUtc.Ticks}:{fi.Length}:{(wal.Exists ? wal.LastWriteTimeUtc.Ticks + ":" + wal.Length : "-")}";
            }
            catch { return ""; }
        }
    }
}

// ════════════════════ Phần gộp từ Module_LocDanhSach.cs (2026-11-30) ════════════════════
// Bộ lọc danh sách CBCS cho Form2_2_PhanLoai_DanhSach (chạy trên mảng chuỗi đã chuẩn hóa sẵn, KHÔNG dùng DataView.RowFilter).
//
// Vì sao nhanh:
//  - Chuẩn hóa (bỏ dấu, chữ thường) chỉ làm 1 lần khi nạp dữ liệu (ở luồng nền), không làm lại ở mỗi lần lọc.
//  - Mỗi lần lọc chỉ là 1 vòng for trên mảng chuỗi (so sánh Ordinal) -> ~vài mili-giây cho hàng chục nghìn dòng,
//    thay cho trình phân tích biểu thức của DataTable (Convert + LIKE '%..%' so sánh theo văn hóa) phải dựng lại chỉ mục.
//  - Kết quả là mảng chỉ số dòng (int[]) -> lưới ảo đọc thẳng DataTable.Rows[chỉ số], không cần DataView.
//
// Ngữ nghĩa giữ nguyên bản cũ: Họ tên chứa từ khóa; Đơn vị bằng đúng; Phân loại bằng/chứa; "Không PL" gồm rỗng.
// Nâng cấp: tìm tên KHÔNG phân biệt dấu/hoa thường ("nguyen van a" khớp "Nguyễn Văn A"), nhiều từ => mỗi từ đều phải có mặt;
// gõ số hiệu cũng ra; tùy chọn gom tập đơn vị còn người thỏa các điều kiện khác (bộ lọc kép cho combo Đơn vị).
namespace PhanMemThiDua2026
{
    internal sealed class BoLocDanhSach
    {
        private readonly string[] _ten;       // Họ tên đã bỏ dấu + chữ thường (chỉ để tìm kiếm)
        private readonly string[] _donVi;     // Đơn vị (đã Trim)
        private readonly string[] _khoaDonVi; // Đơn vị dùng để so khớp (chuỗi nguyên văn, đã Trim)
        private readonly string[] _phanLoai;  // Phân loại (đã Trim)
        private readonly string[] _ghiChu;    // Ghi chú đã gộp khoảng trắng (ChuanGhiChu) - so khớp không phân biệt hoa thường
        private readonly bool[] _dongAo;      // Họ tên rỗng = dòng đệm ảo cuối bảng
        private readonly int _oHoTen, _oDonVi, _oPhanLoai, _oSoHieu, _oGhiChu;
        private readonly Func<string, string>? _giaiMa; // cột Số hiệu + Ghi chú trong bảng còn mã hóa (chỉ giải mã khi vẽ ô)
        private BoLocDanhSach(int n, int oH, int oD, int oP, int oS, int oG, Func<string, string>? giaiMa)
        {
            _giaiMa = giaiMa;
            _ghiChu = new string[n];
            _ten = new string[n];
            _donVi = new string[n];
            _khoaDonVi = new string[n];
            _phanLoai = new string[n];
            _dongAo = new bool[n];
            _oHoTen = oH; _oDonVi = oD; _oPhanLoai = oP; _oSoHieu = oS; _oGhiChu = oG;
        }
        public int SoDong => _ten.Length;
        /// <summary>Dựng chỉ mục từ bảng (an toàn gọi ở luồng nền khi bảng chưa dùng chung).</summary>
        /// <param name="giaiMa">Hàm giải mã cột Số hiệu và Ghi chú (null = 2 cột đã là chữ thường).</param>
        public static BoLocDanhSach TaoTu(DataTable dt, Func<string, string>? giaiMa = null)
        {
            int n = dt.Rows.Count;
            var bo = new BoLocDanhSach(n, dt.Columns.IndexOf("HoVaTen"), dt.Columns.IndexOf("DonVi"), dt.Columns.IndexOf("PhanLoai"),
                                       dt.Columns.IndexOf("SoHieu"), dt.Columns.IndexOf("GhiChu"), giaiMa);
            for (int i = 0; i < n; i++) bo.GhiDong(dt.Rows[i], i);
            return bo;
        }
        /// <summary>Làm tươi 1 dòng sau khi sửa tại chỗ (không dựng lại cả bảng).</summary>
        public void CapNhatDong(DataTable dt, int viTri)
        {
            if ((uint)viTri >= (uint)_ten.Length || viTri >= dt.Rows.Count) return;
            GhiDong(dt.Rows[viTri], viTri);
        }
        private void GhiDong(DataRow r, int i)
        {
            string ten = Doc(r, _oHoTen);
            _dongAo[i] = ten.Length == 0 || string.IsNullOrWhiteSpace(ten);
            // "họ tên|số hiệu" đã bỏ dấu: ô tìm kiếm gõ tên hay số hiệu đều ra ("|" chặn khớp vắt ngang 2 trường)
            string soHieu = Doc(r, _oSoHieu);
            if (_giaiMa != null && soHieu.Length > 0) soHieu = _giaiMa(soHieu);   // so khớp trên bản rõ, không phải chuỗi mã
            soHieu = soHieu.Trim();
            _ten[i] = soHieu.Length == 0 ? ChuanHoaTimKiem(ten) : ChuanHoaTimKiem(ten) + "|" + ChuanHoaTimKiem(soHieu);
            _donVi[i] = Doc(r, _oDonVi).Trim();
            _khoaDonVi[i] = Module_DonVi.GiaTriSoKhop(_donVi[i]);
            _phanLoai[i] = Doc(r, _oPhanLoai).Trim();
            string gc = Doc(r, _oGhiChu);
            if (_giaiMa != null && gc.Length > 0) gc = _giaiMa(gc);
            _ghiChu[i] = ChuanGhiChu(gc);
        }
        /// <summary>Ghi chú để so khớp/hiển thị trong combo lọc: gộp xuống dòng, tab, nhiều dấu cách thành 1 dấu cách.</summary>
        public static string ChuanGhiChu(string? gc)
        {
            if (string.IsNullOrEmpty(gc)) return string.Empty;
            bool canGop = false;
            for (int i = 0; i < gc.Length; i++)
            {
                char c = gc[i];
                if (c == '\r' || c == '\n' || c == '\t' || (c == ' ' && i + 1 < gc.Length && gc[i + 1] == ' ')) { canGop = true; break; }
            }
            if (!canGop) return gc.Trim();
            return string.Join(' ', gc.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
        }
        private static string Doc(DataRow r, int ord)
        {
            if (ord < 0) return string.Empty;
            object v = r[ord];
            if (v == DBNull.Value || v == null) return string.Empty;
            return v as string ?? Convert.ToString(v, CultureInfo.InvariantCulture) ?? string.Empty;
        }
        /// <summary>Bỏ dấu tiếng Việt, đ->d, chữ thường. Chuỗi toàn ASCII đi đường tắt.</summary>
        public static string ChuanHoaTimKiem(string? s)
        {
            if (string.IsNullOrEmpty(s)) return string.Empty;
            bool ascii = true;
            foreach (char c in s) { if (c > 127) { ascii = false; break; } }
            if (ascii) return s.ToLowerInvariant();
            string d = s.Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder(d.Length);
            foreach (char c in d)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark) continue;
                if (c == 'đ' || c == 'Đ') { sb.Append('d'); continue; }
                sb.Append(char.ToLowerInvariant(c));
            }
            return sb.ToString();
        }
        /// <summary>
        /// Trả về danh sách chỉ số dòng (tăng dần) khớp mọi điều kiện, hoặc null nếu KHÔNG có điều kiện nào (= mọi dòng).
        /// Khi có điều kiện, dòng đệm ảo (họ tên rỗng) luôn bị loại.
        /// </summary>
        /// <param name="tuKhoaTen">Từ khóa tìm theo tên (rỗng = bỏ qua).</param>
        /// <param name="donVi">Đơn vị cần khớp đúng (null/rỗng = bỏ qua).</param>
        /// <param name="phanLoai">Giá trị phân loại trong CSDL cần khớp (null/rỗng = bỏ qua).</param>
        /// <param name="laKhongPL">true = lọc người chưa phân loại (rỗng hoặc nằm trong tenKhongPL).</param>
        /// <param name="conDonVi">BỘ LỌC KÉP (tùy chọn): nhận các đơn vị còn người thỏa mọi điều kiện khác (bỏ qua điều kiện đơn vị).</param>
        /// <param name="ghiChu">Ghi chú cần khớp đúng (đã ChuanGhiChu, không phân biệt hoa thường; null/rỗng = bỏ qua).</param>
        /// <param name="conGhiChu">BỘ LỌC KÉP (tùy chọn): nhận các ghi chú (khác rỗng) còn người thỏa mọi điều kiện khác (bỏ qua điều kiện ghi chú).</param>
        public int[]? Loc(string? tuKhoaTen, string? donVi, string? phanLoai, bool laKhongPL, string[] tenKhongPL,
                          HashSet<string>? conDonVi = null, string? ghiChu = null, HashSet<string>? conGhiChu = null)
        {
            string[] tu = TachTu(tuKhoaTen);
            string dv = (donVi ?? string.Empty).Trim();
            string khoaDv = Module_DonVi.GiaTriSoKhop(dv);
            string pl = (phanLoai ?? string.Empty).Trim();
            string gc = ChuanGhiChu(ghiChu);
            bool coTen = tu.Length > 0, coDv = dv.Length > 0, coPl = laKhongPL || pl.Length > 0, coGc = gc.Length > 0;
            bool gom = conDonVi != null || conGhiChu != null;
            if (!coTen && !coDv && !coPl && !coGc && !gom) return null;
            int n = _ten.Length;
            var kq = new int[n];
            int dem = 0;
            for (int i = 0; i < n; i++)
            {
                if (_dongAo[i]) continue;
                bool okDv = !coDv || string.Equals(_khoaDonVi[i], khoaDv, StringComparison.Ordinal);
                bool okGc = !coGc || string.Equals(_ghiChu[i], gc, StringComparison.OrdinalIgnoreCase);
                // Lệch cả 2 (hoặc lệch 1 mà không cần gom cho combo kia) => bỏ sớm
                if (!okDv && (!okGc || conDonVi == null)) continue;
                if (!okGc && (!okDv || conGhiChu == null)) continue;
                if (coPl)
                {
                    string p = _phanLoai[i];
                    if (laKhongPL)
                    {
                        if (p.Length != 0 && !TrongDanhSach(p, tenKhongPL)) continue;
                    }
                    else if (!string.Equals(p, pl, StringComparison.OrdinalIgnoreCase)
                             && p.IndexOf(pl, StringComparison.OrdinalIgnoreCase) < 0) continue;
                }
                if (coTen)
                {
                    string ten = _ten[i];
                    bool khop = true;
                    for (int t = 0; t < tu.Length; t++)
                    {
                        if (ten.IndexOf(tu[t], StringComparison.Ordinal) < 0) { khop = false; break; }
                    }
                    if (!khop) continue;
                }
                if (okGc && conDonVi != null && _donVi[i].Length > 0) conDonVi.Add(_donVi[i]);
                if (okDv && conGhiChu != null && _ghiChu[i].Length > 0) conGhiChu.Add(_ghiChu[i]);
                if (!okDv || !okGc) continue;
                kq[dem++] = i;
            }
            if (!coTen && !coDv && !coPl && !coGc) return null;   // chỉ đi gom đơn vị: không có điều kiện nào => mọi dòng
            if (dem == n) return null;     // lọc xong vẫn đủ mọi dòng (hiếm) -> dùng đường nhanh không ánh xạ
            return kq.AsSpan(0, dem).ToArray();
        }
        private static bool TrongDanhSach(string p, string[] ds)
        {
            for (int k = 0; k < ds.Length; k++)
                if (string.Equals(p, ds[k], StringComparison.OrdinalIgnoreCase)) return true;
            return false;
        }
        private static string[] TachTu(string? s)
        {
            if (string.IsNullOrWhiteSpace(s)) return Array.Empty<string>();
            return ChuanHoaTimKiem(s).Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        }
        /// <summary>2 kết quả lọc có cùng tập dòng không? (null = mọi dòng của bảng có tong dòng).</summary>
        public static bool CungTap(int[]? a, int[]? b, int tongDong)
        {
            int la = a?.Length ?? tongDong, lb = b?.Length ?? tongDong;
            if (la != lb) return false;
            if (a == null || b == null) return true; // 1 bên là "mọi dòng", cùng độ dài => trùng nhau
            return a.AsSpan().SequenceEqual(b);
        }
        /// <summary>Vị trí (trong kết quả lọc) của dòng nguồn có chỉ số nguon; -1 nếu bị lọc mất.</summary>
        public static int ViTriCuaNguon(int[]? hienThi, int nguon, int tongDong)
        {
            if (hienThi == null) return (uint)nguon < (uint)tongDong ? nguon : -1;
            int k = Array.BinarySearch(hienThi, nguon);
            return k >= 0 ? k : -1;
        }
    }
}
