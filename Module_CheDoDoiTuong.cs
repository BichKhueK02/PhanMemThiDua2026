// TÓM TẮT MODULE Module_CheDoDoiTuong (tự sinh bằng công cụ quét Roslyn E:\25. TomTatModule, không sửa tay, chạy lại công cụ để cập nhật)
// Khai báo: CheDoDoiTuong (enum), Module_CheDoDoiTuong (partial static class), Module_DoiTuongPhanMem (static class)
// Được dùng ở 72 tệp: 39 form, 33 module.
//    Các form gọi: Form1_1_HeThong_DangNhap, Form1_4_HeThong_XacMinhAdmin, Form1_5_HeThong_KhungChinh, Form1_6_HeThong_TrangChu,
//       Form2_2_PhanLoai_DanhSach, Form2_3_PhanLoai_NhapCBCS, Form2_5_PhanLoai_LamMoiKetQua, Form2_6_PhanLoai_XuatSangThongKe,
//       Form2_7_PhanLoai_KiemTraTyLe, Form2_9_PhanLoai_TrungTen, Form2_10_PhanLoai_CBCSTrongDienQuanLy, Form3_2_ThiDua_CaNhan, Form3_3_ThiDua_TapThe,
//       Form3_4_ThiDua_CaNhanNamCu, Form3_5_ThiDua_TapTheNamCu, Form3_6_ThiDua_XemTapTheNamCu, Form3_7_ThiDua_HoSoCBCS, Form3_8_ThiDua_KetQuaTuan,
//       Form3_9_ThiDua_TinhPhanLoaiThang, Form3_11_ThiDua_XoaDuLieuThang, Form3_12_ThiDua_XoaThongKeNangCao, Form3_13_ThiDua_DongBoNamTruoc,
//       Form4_1_KhenThuong_Vo, Form4_2_KhenThuong_CaNhan, Form4_3_KhenThuong_TapThe, Form4_4_KhenThuong_CaNhanNamCu, Form4_5_KhenThuong_TapTheNamCu,
//       Form4_6_KhenThuong_ChiTiet, Form5_2_BaNhat_QuanLy, Form5_3_BaNhat_SoVang, Form5_4_BaNhat_TomTatThanhTich, Form6_1_CaiDat_TrangChinh,
//       Form6_5_CaiDat_ChiHuyKyDuyet, Form6_7_CaiDat_LichXet, Form6_8_CaiDat_TyLeQuyDinhE29, Form6_9_CaiDat_TyLeBanChiHuy, Form6_10_CaiDat_TyLeBaNhat,
//       Form6_11_CaiDat_TyLeXetThiDuaNam, Form6_12_CaiDat_BoQuaCanhBaoTyLe
//    Các module gọi: Module_BangKhenThuong, Module_BaNhat, Module_ChiHuy, Module_DamBaoCauTruc, Module_DanduongGPS, Module_DongBo, Module_DonVi,
//       Module_ExcelAnToan, Module_GiaoDien_2_11_PhanLoai_TraCuuThiDuaGanDay, Module_GiaoDien_4_2_KhenThuong_CaNhan,
//       Module_GiaoDien_6_8_CaiDat_TyLeQuyDinhE29, Module_GiaoDien_7_7_CongCu_XemTruocKhiIn, Module_HamDungChung, Module_HeThong, Module_HoSoThiDua,
//       Module_HoTroLuuDataTheoNamCu, Module_KhenThuongCaNhanChung, Module_KhoiTaoCSDL, Module_LichXet, Module_LoiTatDesktop, Module_NapKetQuaTuDonVi,
//       Module_SaoLuuKhoiPhucKhenThuong, Module_SoHieuKhiNhap, Module_TenCotKhongDau, Module_ThiDuaTapThe, Module_ThongBao, Module_ThongKeQuanSo,
//       Module_TyLeBang2, Module_XuatBienBan, Module_XuatNhapDuLieuThiDua, Module_XuatPhanLoai, Module_XuatPhieu, Module_XuatTongHop
//    (Module dùng rộng: mỗi mục dưới đây chỉ ghi tên tệp gọi; tìm hàm gọi cụ thể bằng Find All References / Shift+F12.)
// 1. Hàm ApNhanTheoCheDo được gọi ở 11 tệp: Form2_2_PhanLoai_DanhSach, Form2_10_PhanLoai_CBCSTrongDienQuanLy, Form4_1_KhenThuong_Vo,
//       Form4_2_KhenThuong_CaNhan, Form4_3_KhenThuong_TapThe, Form4_4_KhenThuong_CaNhanNamCu, Form4_5_KhenThuong_TapTheNamCu,
//       Form4_6_KhenThuong_ChiTiet, Form5_2_BaNhat_QuanLy, Form5_3_BaNhat_SoVang, Form6_12_CaiDat_BoQuaCanhBaoTyLe
// 2. Hàm BaNhat được gọi ở 5 tệp: Form5_2_BaNhat_QuanLy, Module_BaNhat, Module_DongBo, Module_KhoiTaoCSDL, Module_XuatNhapDuLieuThiDua
// 3. Thuộc tính BangBoQuaCanhBao được dùng ở 2 tệp: Form1_6_HeThong_TrangChu, Form6_12_CaiDat_BoQuaCanhBaoTyLe
// 4. Thuộc tính BangChiHuyD được dùng ở 6 tệp: Form1_6_HeThong_TrangChu, Form6_5_CaiDat_ChiHuyKyDuyet, Module_BaNhat, Module_XuatBienBan,
//       Module_XuatPhanLoai, Module_XuatTongHop
// 5. Thuộc tính BangChonLoaiBaoCao được dùng ở 4 tệp: Form1_6_HeThong_TrangChu, Module_BaNhat, Module_XuatPhanLoai, Module_XuatTongHop
// 6. Thuộc tính BangDanhSach được dùng ở 1 tệp: Module_XuatNhapDuLieuThiDua
// 7. Biến BangDoiTenCSDL2 được dùng ở 1 tệp: Module_TenCotKhongDau
// 8. Biến BangDoiTenCSDL4 được dùng ở 1 tệp: Module_TenCotKhongDau
// 9. Thuộc tính BangDonVi được dùng ở 1 tệp: Module_DonVi
// 10. Thuộc tính BangGiayKhen được dùng ở 6 tệp: Form4_2_KhenThuong_CaNhan, Form4_4_KhenThuong_CaNhanNamCu, Form4_6_KhenThuong_ChiTiet,
//       Module_SaoLuuKhoiPhucKhenThuong, Module_XuatBienBan, Module_XuatTongHop
// 11. Thuộc tính BangKhenThuongNguoi được dùng ở 4 tệp: Form4_2_KhenThuong_CaNhan, Form4_4_KhenThuong_CaNhanNamCu, Form4_6_KhenThuong_ChiTiet,
//       Module_SaoLuuKhoiPhucKhenThuong
// 12. Thuộc tính BangKhenThuongTapThe được dùng ở 6 tệp: Form4_2_KhenThuong_CaNhan, Form4_3_KhenThuong_TapThe, Form4_5_KhenThuong_TapTheNamCu,
//       Module_HamDungChung, Module_SaoLuuKhoiPhucKhenThuong, Module_XuatTongHop
// 13. Thuộc tính BangQuyDinhTyLe được dùng ở 3 tệp: Form2_7_PhanLoai_KiemTraTyLe, Form6_8_CaiDat_TyLeQuyDinhE29,
//       Module_GiaoDien_6_8_CaiDat_TyLeQuyDinhE29
// 14. Thuộc tính BangQuyDinhTyLeBaNhat được dùng ở 3 tệp: Form5_2_BaNhat_QuanLy, Form6_10_CaiDat_TyLeBaNhat, Module_BaNhat
// 15. Thuộc tính BangThiDuaThang được dùng ở 4 tệp: Form3_2_ThiDua_CaNhan, Form3_9_ThiDua_TinhPhanLoaiThang, Form3_11_ThiDua_XoaDuLieuThang,
//       Module_HoSoThiDua
// 16. Biến BangThuaCSDL2 được dùng ở 2 tệp: Module_DamBaoCauTruc, Module_TenCotKhongDau
// 17. Hàm BoQuaCanhBao được gọi ở 1 tệp: Module_KhoiTaoCSDL
// 18. Hằng CBCS_CauHinhChiHuy được dùng ở 2 tệp: Module_ChiHuy, Module_KhoiTaoCSDL
// 19. Hằng CBCS_CheDoXetNam được dùng ở 4 tệp: Form1_6_HeThong_TrangChu, Form2_2_PhanLoai_DanhSach, Module_HeThong, Module_ThongBao
// 20. Hằng CBCS_PhanLoaiTapThe được dùng ở 8 tệp: Form2_6_PhanLoai_XuatSangThongKe, Form3_2_ThiDua_CaNhan, Form3_3_ThiDua_TapThe,
//       Form3_5_ThiDua_TapTheNamCu, Form3_6_ThiDua_XemTapTheNamCu, Module_HoTroLuuDataTheoNamCu, Module_ThiDuaTapThe, Module_XuatNhapDuLieuThiDua
// 21. Hằng CBCS_QuyDinhTyLeBCH được dùng ở 3 tệp: Form6_9_CaiDat_TyLeBanChiHuy, Module_ChiHuy, Module_KhoiTaoCSDL
// 22. Hằng CBCS_QuyDinhTyLeXetNam được dùng ở 4 tệp: Form1_6_HeThong_TrangChu, Form2_7_PhanLoai_KiemTraTyLe, Form6_11_CaiDat_TyLeXetThiDuaNam,
//       Module_KhoiTaoCSDL
// 23. Hàm CauHinhLichXet được gọi ở 1 tệp: Module_LichXet
// 24. Kiểu enum CheDoDoiTuong được dùng ở 27 tệp: Form1_6_HeThong_TrangChu, Form2_3_PhanLoai_NhapCBCS, Form2_6_PhanLoai_XuatSangThongKe,
//       Form3_2_ThiDua_CaNhan, Form3_4_ThiDua_CaNhanNamCu, Form3_8_ThiDua_KetQuaTuan, Form4_2_KhenThuong_CaNhan, Form5_2_BaNhat_QuanLy,
//       Form6_7_CaiDat_LichXet, Form6_8_CaiDat_TyLeQuyDinhE29, Module_BangKhenThuong, Module_BaNhat, Module_DamBaoCauTruc, Module_DanduongGPS,
//       Module_DongBo, Module_GiaoDien_6_8_CaiDat_TyLeQuyDinhE29, Module_HoSoThiDua, Module_HoTroLuuDataTheoNamCu, Module_KhoiTaoCSDL, Module_LichXet,
//       Module_LoiTatDesktop, Module_NapKetQuaTuDonVi, Module_SoHieuKhiNhap, Module_ThongKeQuanSo, Module_TyLeBang2, Module_XuatBienBan,
//       Module_XuatNhapDuLieuThiDua
// 25. Giá trị CheDoDoiTuong.CBCS được dùng ở 16 tệp: Form3_2_ThiDua_CaNhan, Form3_7_ThiDua_HoSoCBCS, Form3_11_ThiDua_XoaDuLieuThang,
//       Form3_13_ThiDua_DongBoNamTruoc, Module_ChiHuy, Module_DamBaoCauTruc, Module_DanduongGPS, Module_DonVi,
//       Module_GiaoDien_2_11_PhanLoai_TraCuuThiDuaGanDay, Module_GiaoDien_6_8_CaiDat_TyLeQuyDinhE29, Module_HoTroLuuDataTheoNamCu, Module_KhoiTaoCSDL,
//       Module_NapKetQuaTuDonVi, Module_XuatBienBan, Module_XuatPhanLoai, Module_XuatPhieu
// 26. Giá trị CheDoDoiTuong.HocVien được dùng ở 11 tệp: Form3_8_ThiDua_KetQuaTuan, Form6_1_CaiDat_TrangChinh, Form6_7_CaiDat_LichXet,
//       Module_DanduongGPS, Module_HoTroLuuDataTheoNamCu, Module_KhoiTaoCSDL, Module_LichXet, Module_NapKetQuaTuDonVi,
//       Module_SaoLuuKhoiPhucKhenThuong, Module_SoHieuKhiNhap, Module_XuatNhapDuLieuThiDua
// 27. Giá trị CheDoDoiTuong.TanBinh được dùng ở 10 tệp: Form3_4_ThiDua_CaNhanNamCu, Form3_8_ThiDua_KetQuaTuan, Form6_1_CaiDat_TrangChinh,
//       Form6_7_CaiDat_LichXet, Module_HoTroLuuDataTheoNamCu, Module_KhoiTaoCSDL, Module_NapKetQuaTuDonVi, Module_SaoLuuKhoiPhucKhenThuong,
//       Module_SoHieuKhiNhap, Module_XuatNhapDuLieuThiDua
// 28. Hàm ChiTieuSoLuong được gọi ở 2 tệp: Module_GiaoDien_6_8_CaiDat_TyLeQuyDinhE29, Module_KhoiTaoCSDL
// 29. Hàm ChonLoaiBaoCao được gọi ở 1 tệp: Form2_6_PhanLoai_XuatSangThongKe
// 30. Hàm ChuanHoaMaTam được gọi ở 2 tệp: Form2_3_PhanLoai_NhapCBCS, Module_NapKetQuaTuDonVi
// 31. Hàm DamBaoBang được gọi ở 2 tệp: Module_DamBaoCauTruc, Module_DanduongGPS
// 32. Hàm DamBaoBangCBCS được gọi ở 1 tệp: Module_DamBaoCauTruc
// 33. Hàm DanhSach được gọi ở 14 tệp: Form2_3_PhanLoai_NhapCBCS, Form2_6_PhanLoai_XuatSangThongKe, Form3_2_ThiDua_CaNhan, Form4_2_KhenThuong_CaNhan,
//       Form5_2_BaNhat_QuanLy, Module_BaNhat, Module_DanduongGPS, Module_DongBo, Module_HoTroLuuDataTheoNamCu, Module_KhoiTaoCSDL,
//       Module_ThongKeQuanSo, Module_XuatBienBan, Module_XuatNhapDuLieuThiDua, Module_XuatPhieu
// 34. Hàm DdlBoQuaCanhBao được gọi ở 1 tệp: Form6_12_CaiDat_BoQuaCanhBaoTyLe
// 35. Hàm DoiChuCBCS được gọi ở 6 tệp: Form1_5_HeThong_KhungChinh, Form2_2_PhanLoai_DanhSach, Form2_5_PhanLoai_LamMoiKetQua, Form3_2_ThiDua_CaNhan,
//       Form4_6_KhenThuong_ChiTiet, Form5_2_BaNhat_QuanLy
// 36. Hàm DonVi được gọi ở 2 tệp: Module_DonVi, Module_KhoiTaoCSDL
// 37. Hàm GiayKhen được gọi ở 5 tệp: Form4_2_KhenThuong_CaNhan, Module_BangKhenThuong, Module_GiaoDien_2_11_PhanLoai_TraCuuThiDuaGanDay,
//       Module_HoTroLuuDataTheoNamCu, Module_XuatNhapDuLieuThiDua
// 38. Thuộc tính Hien được dùng ở 25 tệp: Form1_6_HeThong_TrangChu, Form2_3_PhanLoai_NhapCBCS, Form2_6_PhanLoai_XuatSangThongKe,
//       Form3_2_ThiDua_CaNhan, Form3_4_ThiDua_CaNhanNamCu, Form3_7_ThiDua_HoSoCBCS, Form3_9_ThiDua_TinhPhanLoaiThang, Form3_11_ThiDua_XoaDuLieuThang,
//       Form4_2_KhenThuong_CaNhan, Form5_2_BaNhat_QuanLy, Form6_7_CaiDat_LichXet, Form6_8_CaiDat_TyLeQuyDinhE29, Module_BangKhenThuong, Module_BaNhat,
//       Module_DongBo, Module_GiaoDien_6_8_CaiDat_TyLeQuyDinhE29, Module_HoSoThiDua, Module_HoTroLuuDataTheoNamCu, Module_KhenThuongCaNhanChung,
//       Module_LichXet, Module_NapKetQuaTuDonVi, Module_SaoLuuKhoiPhucKhenThuong, Module_TyLeBang2, Module_XuatBienBan, Module_XuatNhapDuLieuThiDua
// 39. Hàm KhenThuongNguoi được gọi ở 4 tệp: Module_BangKhenThuong, Module_DongBo, Module_HoTroLuuDataTheoNamCu, Module_XuatNhapDuLieuThiDua
// 40. Hàm KhenThuongTapThe được gọi ở 2 tệp: Module_BangKhenThuong, Module_HoTroLuuDataTheoNamCu
// 41. Hàm LaMaTam được gọi ở 2 tệp: Module_NapKetQuaTuDonVi, Module_XuatBienBan
// 42. Hàm LaMaTamDungMau được gọi ở 1 tệp: Module_XuatNhapDuLieuThiDua
// 43. Hàm LaNhomTuan được gọi ở 13 tệp: Form2_3_PhanLoai_NhapCBCS, Form2_6_PhanLoai_XuatSangThongKe, Form3_2_ThiDua_CaNhan,
//       Form3_4_ThiDua_CaNhanNamCu, Form3_7_ThiDua_HoSoCBCS, Form6_7_CaiDat_LichXet, Module_HoSoThiDua, Module_HoTroLuuDataTheoNamCu,
//       Module_KhenThuongCaNhanChung, Module_LichXet, Module_NapKetQuaTuDonVi, Module_SoHieuKhiNhap, Module_XuatNhapDuLieuThiDua
// 44. Hàm MaTep được gọi ở 3 tệp: Form3_2_ThiDua_CaNhan, Form3_4_ThiDua_CaNhanNamCu, Module_HoTroLuuDataTheoNamCu
// 45. Hàm Module_DoiTuongPhanMem.LaCheDoHocVien được gọi ở 1 tệp: Form6_1_CaiDat_TrangChinh
// 46. Hàm Module_DoiTuongPhanMem.LaCheDoTanBinh được gọi ở 16 tệp: Form1_1_HeThong_DangNhap, Form1_4_HeThong_XacMinhAdmin, Form1_6_HeThong_TrangChu,
//       Form2_2_PhanLoai_DanhSach, Form2_7_PhanLoai_KiemTraTyLe, Form2_9_PhanLoai_TrungTen, Form3_2_ThiDua_CaNhan, Form3_11_ThiDua_XoaDuLieuThang,
//       Form3_12_ThiDua_XoaThongKeNangCao, Form6_1_CaiDat_TrangChinh, Form6_5_CaiDat_ChiHuyKyDuyet, Module_ExcelAnToan,
//       Module_GiaoDien_7_7_CongCu_XemTruocKhiIn, Module_HeThong, Module_XuatNhapDuLieuThiDua, Module_XuatPhanLoai
// 47. Hàm Module_DoiTuongPhanMem.LayCheDo được gọi ở 8 tệp: Form1_1_HeThong_DangNhap, Form3_2_ThiDua_CaNhan, Form3_4_ThiDua_CaNhanNamCu,
//       Form3_12_ThiDua_XoaThongKeNangCao, Form5_2_BaNhat_QuanLy, Form5_3_BaNhat_SoVang, Form5_4_BaNhat_TomTatThanhTich, Module_HoTroLuuDataTheoNamCu
// 48. Hàm QuyDinhTyLe được gọi ở 1 tệp: Module_KhoiTaoCSDL
// 49. Hàm QuyDinhTyLeBaNhat được gọi ở 1 tệp: Module_KhoiTaoCSDL
// 50. Hàm SoVangBaNhat được gọi ở 5 tệp: Form5_2_BaNhat_QuanLy, Form5_3_BaNhat_SoVang, Module_BaNhat, Module_KhoiTaoCSDL, Module_XuatNhapDuLieuThiDua
// 51. Hằng TEN_CBCS được dùng ở 2 tệp: Form6_1_CaiDat_TrangChinh, Module_DanduongGPS
// 52. Hằng TEN_HOCVIEN được dùng ở 2 tệp: Form6_1_CaiDat_TrangChinh, Module_DanduongGPS
// 53. Hằng TEN_TANBINH được dùng ở 2 tệp: Form6_1_CaiDat_TrangChinh, Module_DanduongGPS
// 54. Hàm TaoMaTam được gọi ở 2 tệp: Form2_3_PhanLoai_NhapCBCS, Module_SoHieuKhiNhap
// 55. Biến TatCaBangSoVang được dùng ở 1 tệp: Module_BaNhat
// 56. Hàm TenDoiTuong được gọi ở 5 tệp: Form1_1_HeThong_DangNhap, Form2_6_PhanLoai_XuatSangThongKe, Form4_2_KhenThuong_CaNhan, Module_LoiTatDesktop,
//       Module_XuatNhapDuLieuThiDua
// 57. Thuộc tính TenDoiTuongHienTai được dùng ở 10 tệp: Form1_5_HeThong_KhungChinh, Form2_2_PhanLoai_DanhSach, Form4_1_KhenThuong_Vo,
//       Form4_2_KhenThuong_CaNhan, Form4_4_KhenThuong_CaNhanNamCu, Form6_12_CaiDat_BoQuaCanhBaoTyLe, Module_GiaoDien_4_2_KhenThuong_CaNhan,
//       Module_GiaoDien_6_8_CaiDat_TyLeQuyDinhE29, Module_SaoLuuKhoiPhucKhenThuong, Module_XuatBienBan
// 58. Hàm ThiDuaThang được gọi ở 16 tệp: Form2_6_PhanLoai_XuatSangThongKe, Form3_2_ThiDua_CaNhan, Form3_4_ThiDua_CaNhanNamCu, Form3_7_ThiDua_HoSoCBCS,
//       Form3_8_ThiDua_KetQuaTuan, Form3_11_ThiDua_XoaDuLieuThang, Form3_12_ThiDua_XoaThongKeNangCao, Form3_13_ThiDua_DongBoNamTruoc,
//       Form6_7_CaiDat_LichXet, Module_DamBaoCauTruc, Module_DongBo, Module_GiaoDien_2_11_PhanLoai_TraCuuThiDuaGanDay, Module_HoTroLuuDataTheoNamCu,
//       Module_XuatNhapDuLieuThiDua, Module_XuatPhanLoai, Module_XuatPhieu
// 59. Hàm TienToTepKhenThuong được gọi ở 1 tệp: Module_HoTroLuuDataTheoNamCu
// 60. Hàm TomTatBaNhat được gọi ở 3 tệp: Form5_4_BaNhat_TomTatThanhTich, Module_BaNhat, Module_KhoiTaoCSDL
// 61. Hàm TuChuoi được gọi ở 3 tệp: Module_BaNhat, Module_DanduongGPS, Module_LoiTatDesktop
// 62. Hàm TuTenTep được gọi ở 2 tệp: Form3_4_ThiDua_CaNhanNamCu, Module_HoTroLuuDataTheoNamCu
// HẾT TÓM TẮT MODULE Module_CheDoDoiTuong
// Tệp gộp (2026-11-30) từ 2 module: Module_CheDoDoiTuong, Module_DoiTuongPhanMem. Mỗi phần sau phần đầu bắt đầu bằng dòng "═══ Phần gộp từ ...".
using Microsoft.Data.Sqlite;
using System.Diagnostics;
namespace PhanMemThiDua2026
{
    /// <summary>Ba chế độ đối tượng của phần mềm (PhienBan_DoiTuong trong CSDL2).</summary>
    public enum CheDoDoiTuong { CBCS, TanBinh, HocVien }

    /// <summary>
    /// NƠI DUY NHẤT quyết định tên bảng theo chế độ. Mỗi chế độ có bộ bảng RIÊNG, cùng một mẫu "TênGốc_HậuTố":
    ///   CBCS     : hậu tố _CBCS    (DanhSach_CBCS, ThiDuaThang_CBCS, ThongKe_GiayKhen_CBCS, ...).
    ///   Tân binh : hậu tố _TanBinh (DanhSach_TanBinh, ThiDuaThang_TanBinh, ...).
    ///   Học viên : hậu tố _HocVien (DanhSach_HocVien, ThiDuaThang_HocVien, ...).
    /// CSDL / tệp năm cũ / gói chuyển giao của bản trước mang tên cũ (DanhSach, DanhSachTanBinh, ThongKeCBCS_DuocKhenThuong...)
    /// => tự đổi sang tên mới theo BangDoiTenCSDL2 / BangDoiTenCSDL4 (Module_TenCotKhongDau).
    /// Học viên và Tân binh dùng CHUNG LOGIC nghiệp vụ (xét theo tuần/tháng 2-6, không BCH, không xét năm,
    /// không thống kê thi đua tập thể) nên LaPhienBanTanBinh()/LaCheDoTanBinh() vẫn trả true cho cả hai;
    /// chỉ DỮ LIỆU là tách riêng. Không bao giờ viết cứng "..._TanBinh" ở form/module: luôn gọi qua đây.
    /// </summary>
    internal static partial class Module_CheDoDoiTuong
    {
        public const string TEN_CBCS = "Phiên bản dành cho CBCS";
        public const string TEN_TANBINH = "Phiên bản dành cho tân binh";
        public const string TEN_HOCVIEN = "Phiên bản dành cho học viên";

        /// <summary>Nhận chế độ từ chuỗi phiên bản (có thể có tiền tố "Phần mềm: ").</summary>
        public static CheDoDoiTuong TuChuoi(string? phienBan)
        {
            if (string.IsNullOrEmpty(phienBan)) return CheDoDoiTuong.CBCS;
            if (phienBan.Contains("học viên", StringComparison.OrdinalIgnoreCase)) return CheDoDoiTuong.HocVien;
            if (phienBan.Contains("tân binh", StringComparison.OrdinalIgnoreCase)) return CheDoDoiTuong.TanBinh;
            return CheDoDoiTuong.CBCS;
        }

        /// <summary>Chế độ đang chạy (dùng chung bộ đệm 5 giây của Module_TaiKhoan).</summary>
        public static CheDoDoiTuong Hien => Module_TaiKhoan.CheDoHienTai;

        // ===================== TÊN BẢNG =====================
        // CSDL2
        public static string DanhSach(CheDoDoiTuong c) => Chon(c, "DanhSach_CBCS", "DanhSach_TanBinh", "DanhSach_HocVien");
        public static string ChiHuyD(CheDoDoiTuong c) => Chon(c, "ChiHuyD_CBCS", "ChiHuyD_TanBinh", "ChiHuyD_HocVien");
        public static string DonVi(CheDoDoiTuong c) => Chon(c, "DanhSach_DonVi_CBCS", "DanhSach_DonVi_TanBinh", "DanhSach_DonVi_HocVien");
        public static string QuyDinhTyLe(CheDoDoiTuong c) => Chon(c, "QuyDinhTyLe_CBCS", "QuyDinhTyLe_TanBinh", "QuyDinhTyLe_HocVien");
        /// <summary>Tỷ lệ % biểu dương Ba nhất: mỗi chế độ MỘT bảng riêng, độc lập (cột TyLe mã hóa, ID=1).</summary>
        public static string QuyDinhTyLeBaNhat(CheDoDoiTuong c) => Chon(c, "QuyDinhTyLe_BaNhat_CBCS", "QuyDinhTyLe_BaNhat_TanBinh", "QuyDinhTyLe_BaNhat_HocVien");
        public static string BaNhat(CheDoDoiTuong c) => Chon(c, "DanhSachBaNhat_CBCS", "DanhSachBaNhat_TanBinh", "DanhSachBaNhat_HocVien");
        public static string SoVangBaNhat(CheDoDoiTuong c) => Chon(c, "DanhSach_SoVangBaNhat_CBCS", "DanhSach_SoVangBaNhat_TanBinh", "DanhSach_SoVangBaNhat_HocVien");
        public static string TomTatBaNhat(CheDoDoiTuong c) => Chon(c, "TomTatThanhTichBaNhat_CBCS", "TomTatThanhTichBaNhat_TanBinh", "TomTatThanhTichBaNhat_HocVien");
        /// <summary>Đơn vị được bỏ qua cảnh báo tỷ lệ ở Bảng 1 Trang chủ (Form6_12_CaiDat_BoQuaCanhBaoTyLe) - cả 3 chế độ, mỗi chế độ danh sách riêng.</summary>
        public static string BoQuaCanhBao(CheDoDoiTuong c) => Chon(c, "ChonDonVi_DeBoQuaCanhBao_CBCS", "ChonDonVi_DeBoQuaCanhBao_TanBinh", "ChonDonVi_DeBoQuaCanhBao_HocVien");
        /// <summary>Loại báo cáo Tháng/Tuần - CHỈ Tân binh, Học viên (CBCS luôn báo cáo theo tháng => null, không có bảng).</summary>
        public static string? ChonLoaiBaoCao(CheDoDoiTuong c) => c == CheDoDoiTuong.CBCS ? null : Chon(c, "", "ChonLoaiBaoCao_TanBinh", "ChonLoaiBaoCao_HocVien");

        // Bảng CHỈ chế độ CBCS dùng (Tân binh/Học viên không có BCH, không xét năm, không thống kê tập thể) - vẫn mang hậu tố _CBCS.
        /// <summary>csdl2: tỷ lệ quy định Ban chỉ huy (Form6_9_CaiDat_TyLeBanChiHuy).</summary>
        public const string CBCS_QuyDinhTyLeBCH = "QuyDinhTyLe_BCH_CBCS";
        /// <summary>csdl2: đơn vị Ban chỉ huy + cách tính chỉ tiêu (Form6_2_CaiDat_DanhSachDonVi + Form6_9_CaiDat_TyLeBanChiHuy, Module_ChiHuy).</summary>
        public const string CBCS_CauHinhChiHuy = "CauHinh_BCH_CBCS";
        /// <summary>csdl2: tỷ lệ xét thi đua năm (Form6_11_CaiDat_TyLeXetThiDuaNam).</summary>
        public const string CBCS_QuyDinhTyLeXetNam = "QuyDinhTyLe_XetThiDuaNam_CBCS";
        /// <summary>csdl2: chế độ xét thi đua "Tháng"/"Năm".</summary>
        public const string CBCS_CheDoXetNam = "CheDo_XetThiDuaNam_CBCS";
        /// <summary>csdl4 + tệp ThiDua_CBCS_Nam*.db: phân loại thi đua tập thể (Form3_3_ThiDua_TapThe/54/59).</summary>
        public const string CBCS_PhanLoaiTapThe = "ThongKe_PhanLoaiTapThe_CBCS";
        // CSDL4 (và tệp lưu trữ năm cũ)
        /// <summary>Cấu hình lịch xét nhóm tuần (csdl2) - chỉ Tân binh / Học viên; CBCS trả "".</summary>
        public static string CauHinhLichXet(CheDoDoiTuong c) => Chon(c, "", "CauHinhLichXet_TanBinh", "CauHinhLichXet_HocVien");
        /// <summary>Cách tính chỉ tiêu (csdl2, 1 dòng ID = 1): theo tỷ lệ % hay số lượng cụ thể (Form6_8_CaiDat_TyLeQuyDinhE29, Module_ChiTieuSoLuong) - chỉ Tân binh / Học viên; CBCS trả "".</summary>
        public static string ChiTieuSoLuong(CheDoDoiTuong c) => Chon(c, "", "ChiTieuSoLuong_TanBinh", "ChiTieuSoLuong_HocVien");
        public static string ThiDuaThang(CheDoDoiTuong c) => Chon(c, "ThiDuaThang_CBCS", "ThiDuaThang_TanBinh", "ThiDuaThang_HocVien");

        // CSDL4 + tệp năm cũ KhenThuong_*_Nam*.db: KHEN THƯỞNG (cả 3 chế độ đều có, mỗi chế độ bộ bảng riêng)
        public static string KhenThuongNguoi(CheDoDoiTuong c) => Chon(c, "ThongKe_DuocKhenThuong_CBCS", "ThongKe_DuocKhenThuong_TanBinh", "ThongKe_DuocKhenThuong_HocVien");
        public static string GiayKhen(CheDoDoiTuong c) => Chon(c, "ThongKe_GiayKhen_CBCS", "ThongKe_GiayKhen_TanBinh", "ThongKe_GiayKhen_HocVien");
        public static string KhenThuongTapThe(CheDoDoiTuong c) => Chon(c, "ThongKe_KhenThuongTapThe_CBCS", "ThongKe_KhenThuongTapThe_TanBinh", "ThongKe_KhenThuongTapThe_HocVien");
        /// <summary>Tiền tố tệp khen thưởng năm cũ: KhenThuong_CBCS_Nam / KhenThuong_TanBinh_Nam / KhenThuong_HocVien_Nam.</summary>
        public static string TienToTepKhenThuong(CheDoDoiTuong c) => $"KhenThuong_{MaTep(c)}_Nam";

        // Theo chế độ đang chạy
        public static string BangKhenThuongNguoi => KhenThuongNguoi(Hien);
        public static string BangGiayKhen => GiayKhen(Hien);
        public static string BangKhenThuongTapThe => KhenThuongTapThe(Hien);
        /// <summary>Tên đối tượng hiển thị: "CBCS" / "Tân binh" / "Học viên".</summary>
        public static string TenDoiTuong(CheDoDoiTuong c) => Chon(c, "CBCS", "Tân binh", "Học viên");
        public static string TenDoiTuongHienTai => TenDoiTuong(Hien);

        // ===================== NHÃN GIAO DIỆN THEO CHẾ ĐỘ =====================
        // Chữ "CBCS" đứng riêng (không dính chữ/số/_ : "DanhSachCBCS", "ThongKeCBCS_" giữ nguyên)
        [System.Text.RegularExpressions.GeneratedRegex(@"(?<![\p{L}\p{N}_])CBCS(?![\p{L}\p{N}_])", System.Text.RegularExpressions.RegexOptions.CultureInvariant)]
        private static partial System.Text.RegularExpressions.Regex _chuCBCS { get; }
        /// <summary>Đổi chữ "CBCS" trong nhãn thành "Tân binh"/"Học viên" theo chế độ đang chạy (CBCS: giữ nguyên).</summary>
        public static string DoiChuCBCS(string? s)
        {
            if (string.IsNullOrEmpty(s)) return s ?? "";
            var c = Hien;
            return c == CheDoDoiTuong.CBCS ? s : _chuCBCS.Replace(s, TenDoiTuong(c));
        }
        /// <summary>
        /// Đổi nhãn do Designer sinh (Text, mục menu, tiêu đề cột lưới) của cả cây control theo chế độ đang chạy.
        /// Gọi NGAY SAU InitializeComponent (trước khi giao diện hiện đại chép tiêu đề GroupBox sang thẻ).
        /// Không sửa tệp Designer; form bị hủy và dựng lại khi đổi chế độ nên không cần khôi phục chữ cũ.
        /// </summary>
        public static void ApNhanTheoCheDo(Control goc)
        {
            if (goc == null || Hien == CheDoDoiTuong.CBCS) return;
            void DoiItem(ToolStripItem it)
            {
                it.Text = DoiChuCBCS(it.Text);
                if (!string.IsNullOrEmpty(it.ToolTipText)) it.ToolTipText = DoiChuCBCS(it.ToolTipText);
                if (it is ToolStripDropDownItem dd) foreach (ToolStripItem con in dd.DropDownItems) DoiItem(con);
            }
            void Duyet(Control c)
            {
                if (!string.IsNullOrEmpty(c.Text)) c.Text = DoiChuCBCS(c.Text);
                if (c is ToolStrip ts) foreach (ToolStripItem it in ts.Items) DoiItem(it);
                if (c.ContextMenuStrip != null) foreach (ToolStripItem it in c.ContextMenuStrip.Items) DoiItem(it);
                if (c is DataGridView g) foreach (DataGridViewColumn col in g.Columns) col.HeaderText = DoiChuCBCS(col.HeaderText);
                foreach (Control con in c.Controls) Duyet(con);
            }
            Duyet(goc);
        }
        public static string BangDanhSach => DanhSach(Hien);
        public static string BangChiHuyD => ChiHuyD(Hien);
        public static string BangDonVi => DonVi(Hien);
        public static string BangQuyDinhTyLe => QuyDinhTyLe(Hien);
        public static string BangQuyDinhTyLeBaNhat => QuyDinhTyLeBaNhat(Hien);
        public static string BangBoQuaCanhBao => BoQuaCanhBao(Hien);
        public static string? BangChonLoaiBaoCao => ChonLoaiBaoCao(Hien);
        public static string BangThiDuaThang => ThiDuaThang(Hien);

        /// <summary>Tất cả bảng Sổ vàng Ba nhất hợp lệ (chống chèn tên bảng lạ).</summary>
        public static readonly string[] TatCaBangSoVang =
            { SoVangBaNhat(CheDoDoiTuong.CBCS), SoVangBaNhat(CheDoDoiTuong.TanBinh), SoVangBaNhat(CheDoDoiTuong.HocVien) };

        // ===================== TÊN BẢNG CŨ (bản trước 2026-11-23) -> TÊN MỚI =====================
        // Không xóa dòng nào ở đây: CSDL cũ vẫn có thể quay lại qua dự phòng gốc, sao lưu, khôi phục, chuyển giao.
        /// <summary>CSDL2: (tên cũ, tên mới).</summary>
        public static readonly (string Cu, string Moi)[] BangDoiTenCSDL2 =
        {
            ("DanhSach_DonVi", DonVi(CheDoDoiTuong.CBCS)),
            ("DanhSach", DanhSach(CheDoDoiTuong.CBCS)),
            ("DanhSachTanBinh", DanhSach(CheDoDoiTuong.TanBinh)),
            ("DanhSachHocVien", DanhSach(CheDoDoiTuong.HocVien)),
            ("ChiHuyD", ChiHuyD(CheDoDoiTuong.CBCS)),
            ("QuyDinhTyLe", QuyDinhTyLe(CheDoDoiTuong.CBCS)),
            ("QuyDinhTyLe_BaNhat", QuyDinhTyLeBaNhat(CheDoDoiTuong.CBCS)),   // bảng dùng chung cũ -> của CBCS; Tân binh/Học viên tạo riêng, trống
            ("DanhSachBaNhat", BaNhat(CheDoDoiTuong.CBCS)),
            ("DanhSach_SoVangBaNhat", SoVangBaNhat(CheDoDoiTuong.CBCS)),
            ("DanhSachTanBinh_SoVangBaNhat", SoVangBaNhat(CheDoDoiTuong.TanBinh)),
            ("DanhSachHocVien_SoVangBaNhat", SoVangBaNhat(CheDoDoiTuong.HocVien)),
            ("ChonDonVi_DeBoQuaCanhBao", BoQuaCanhBao(CheDoDoiTuong.CBCS)),
            // 2026-11-24: bảng chỉ CBCS thêm hậu tố; bảng dùng chung nhưng dữ liệu theo chế độ tách riêng
            ("QuyDinhTyLeBCH", CBCS_QuyDinhTyLeBCH),
            ("QuyDinhTyLe_XetThiDuaNam", CBCS_QuyDinhTyLeXetNam),
            ("CheDo_XetThiDuaNam", CBCS_CheDoXetNam),
            ("ChonLoaiBaoCao", ChonLoaiBaoCao(CheDoDoiTuong.TanBinh)!), // chỉ Tân binh/Học viên dùng; Học viên tạo mới
        };
        /// <summary>
        /// CSDL2: bảng KHÔNG CÒN DÙNG — Module_DamBaoCauTruc xóa khi gặp (CSDL cũ, sao lưu, khôi phục, chuyển giao).
        /// 2026-12-09: quân số Bảng 1 Trang chủ đếm trên RAM (Module_ThongKeQuanSo), không lưu CSDL nữa.
        /// </summary>
        public static readonly string[] BangThuaCSDL2 =
            { "QuanSoThiDuaD2", "QuanSoThiDuaD2_CBCS", "QuanSoThiDuaD2_TanBinh", "QuanSoThiDuaD2_HocVien" };
        /// <summary>CSDL4 + tệp năm cũ (ThiDua_*_Nam*.db, KhenThuong_*_Nam*.db): (tên cũ, tên mới).</summary>
        public static readonly (string Cu, string Moi)[] BangDoiTenCSDL4 =
        {
            ("ThiDuaThang", ThiDuaThang(CheDoDoiTuong.CBCS)),
            ("ThongKeCBCS_DuocKhenThuong", KhenThuongNguoi(CheDoDoiTuong.CBCS)),
            ("ThongKeTanBinh_DuocKhenThuong", KhenThuongNguoi(CheDoDoiTuong.TanBinh)),
            ("ThongKeHocVien_DuocKhenThuong", KhenThuongNguoi(CheDoDoiTuong.HocVien)),
            ("ThongKe_GiayKhen", GiayKhen(CheDoDoiTuong.CBCS)),
            ("ThongKe_KhenThuongTapThe", KhenThuongTapThe(CheDoDoiTuong.CBCS)),
            ("ThongKe_PhanLoaiTapThe", CBCS_PhanLoaiTapThe),
        };

        // ===================== TỆP LƯU TRỮ NĂM CŨ =====================
        /// <summary>"CBCS" / "TanBinh" / "HocVien" - dùng trong tên tệp ThiDua_{x}_Nam{nam}.db.</summary>
        public static string MaTep(CheDoDoiTuong c) => Chon(c, "CBCS", "TanBinh", "HocVien");
        /// <summary>Nhận chế độ từ tên tệp năm cũ (ThiDua_HocVien_Nam2025.db ...). Tệp không rõ => CBCS.</summary>
        public static CheDoDoiTuong TuTenTep(string? tenTep)
        {
            // Chỉ xét TÊN tệp (không xét thư mục): ThiDua_HocVien_Nam2025.db, KhenThuong_TanBinh_Nam2025.db...
            string t = Path.GetFileName(tenTep ?? "");
            if (t.Contains("HocVien", StringComparison.OrdinalIgnoreCase)) return CheDoDoiTuong.HocVien;
            if (t.Contains("TanBinh", StringComparison.OrdinalIgnoreCase)) return CheDoDoiTuong.TanBinh;
            return CheDoDoiTuong.CBCS;
        }
        /// <summary>Chế độ có xét theo tuần (Tân binh, Học viên) hay theo tháng/năm (CBCS).</summary>
        public static bool LaNhomTuan(CheDoDoiTuong c) => c != CheDoDoiTuong.CBCS;

        // ===================== MÃ TẠM (người chưa có Số hiệu) =====================
        /// <summary>Tiền tố mã tạm phần mềm tự cấp: Tân binh "TB", Học viên "HV". CBCS dùng Số hiệu thật => "".</summary>
        public static string TienToMaTam(CheDoDoiTuong c) => Chon(c, "", "TB", "HV");
        public static string TienToMaTam() => TienToMaTam(Hien);
        /// <summary>Mã tạm thứ n: TB00001, HV00001...</summary>
        public static string TaoMaTam(CheDoDoiTuong c, int n) => $"{TienToMaTam(c)}{n:D5}";
        /// <summary>Chuỗi có phải mã tạm của chế độ này không (không phân biệt hoa/thường; nhận cả mã "ID....." của dữ liệu cũ).</summary>
        public static bool LaMaTam(CheDoDoiTuong c, string? soHieu)
        {
            if (string.IsNullOrWhiteSpace(soHieu) || c == CheDoDoiTuong.CBCS) return false;
            string s = soHieu.Trim();
            return s.StartsWith(TienToMaTam(c), StringComparison.OrdinalIgnoreCase)
                || s.StartsWith("ID", StringComparison.OrdinalIgnoreCase);
        }
        /// <summary>
        /// Đúng mẫu mã tạm phần mềm cấp cho chế độ <paramref name="c"/> (tiền tố + chỉ chữ số, vd. "HV00012"). Chặt hơn
        /// <see cref="LaMaTam"/> (không nhận "ID...") để nhận ra dữ liệu của chế độ KHÁC lẫn vào. CBCS không có mã tạm => false.
        /// </summary>
        public static bool LaMaTamDungMau(CheDoDoiTuong c, string? soHieu)
        {
            if (c == CheDoDoiTuong.CBCS || string.IsNullOrWhiteSpace(soHieu)) return false;
            string s = soHieu.Trim(), tt = TienToMaTam(c);
            // >= 5 chữ số như mã phần mềm cấp (TB00001): Số hiệu CBCS thật 6 ký tự kiểu "TB1234" không bị coi là mã tạm
            return s.Length >= tt.Length + 5 && s.StartsWith(tt, StringComparison.OrdinalIgnoreCase) && s.Skip(tt.Length).All(char.IsAsciiDigit);
        }
        /// <summary>Chuẩn hóa mã người dùng gõ: "5" -> "TB00005"; "tb5" -> "TB00005"; mã cũ "ID00005" giữ nguyên.</summary>
        public static string ChuanHoaMaTam(CheDoDoiTuong c, string? nhap)
        {
            string s = (nhap ?? "").Trim();
            if (s.Length == 0 || c == CheDoDoiTuong.CBCS) return s;
            string tt = TienToMaTam(c);
            if (s.StartsWith("ID", StringComparison.OrdinalIgnoreCase)) return s.ToUpperInvariant();
            string phanSo = s.StartsWith(tt, StringComparison.OrdinalIgnoreCase) ? s.Substring(tt.Length) : s;
            return int.TryParse(phanSo, out int n) && n > 0 ? TaoMaTam(c, n) : tt + phanSo;
        }

        private static string Chon(CheDoDoiTuong c, string cbcs, string tanBinh, string hocVien) => c switch
        {
            CheDoDoiTuong.TanBinh => tanBinh,
            CheDoDoiTuong.HocVien => hocVien,
            _ => cbcs
        };

        // ===================== TẠO BẢNG =====================
        // Bảng của Tân binh / Học viên cùng cấu trúc; CBCS đã có sẵn trong CSDL mẫu (đổi tên từ bảng cũ) nên không tạo ở đây.
        // Chỉ mục STT đi cùng lệnh tạo bảng: cột số nguyên không mã hóa, được dò khi sửa/xóa một người và xếp khi nạp lưới.
        // Đo 10.000 người: tìm/xóa theo STT 6 → dưới 0,1 ms, đọc cả bảng theo STT 60 → 38 ms; nạp 10.000 dòng thêm ~20 ms.
        private static string DdlDanhSach(string ten) => $@"CREATE TABLE IF NOT EXISTS ""{ten}"" (
    ""ID"" INTEGER NOT NULL, ""STT"" INTEGER NOT NULL, ""HoVaTen"" TEXT NOT NULL, ""SoHieu"" TEXT NOT NULL,
    ""NamSinh"" TEXT NOT NULL, ""QueQuan"" TEXT, ""NgayVaoCAND"" TEXT, ""CapBac"" TEXT, ""ChucVu"" TEXT,
    ""DonVi"" TEXT, ""PhanLoai"" TEXT, ""GhiChu"" TEXT, ""ThuTuSapXep"" INTEGER NOT NULL DEFAULT 0,
    PRIMARY KEY(""ID"" AUTOINCREMENT));
CREATE INDEX IF NOT EXISTS ""idx_STT_{ten}"" ON ""{ten}"" (""STT"");";
        private static string DdlChiHuy(string ten) => $@"CREATE TABLE IF NOT EXISTS ""{ten}"" (
    ""ID"" INTEGER NOT NULL, ""HoVaTen"" TEXT NOT NULL, ""ChucVu"" TEXT NOT NULL, PRIMARY KEY(""ID"" AUTOINCREMENT));";
        private static string DdlDonVi(string ten) => $@"CREATE TABLE IF NOT EXISTS ""{ten}"" (
    ""ID"" INTEGER NOT NULL, ""Ten_DonVi"" TEXT, ""ThoiGian"" TEXT, PRIMARY KEY(""ID"" AUTOINCREMENT));";
        private static string DdlQuyDinhTyLe(string ten) => $@"CREATE TABLE IF NOT EXISTS ""{ten}"" (
    ID INTEGER NOT NULL, TenLoaiTapThe TEXT, Loai_1 TEXT, Loai_2 TEXT, Loai_3 TEXT, Loai_4 TEXT, Khong_PL TEXT,
    PRIMARY KEY(ID AUTOINCREMENT));
INSERT OR IGNORE INTO ""{ten}"" (ID, TenLoaiTapThe, Loai_1, Loai_2, Loai_3, Loai_4, Khong_PL) VALUES
    (1, 'Loại 1', '0', '0', '0', '0', '0'), (2, 'Loại 2', '0', '0', '0', '0', '0'), (3, 'Loại 3', '0', '0', '0', '0', '0');";
        private static string DdlBaNhat(string ten) => $@"CREATE TABLE IF NOT EXISTS ""{ten}"" (
    ""ID"" INTEGER NOT NULL, ""STT"" INTEGER NOT NULL, ""HoVaTen"" TEXT NOT NULL, ""SoHieu"" TEXT NOT NULL,
    ""NamSinh"" TEXT NOT NULL, ""QueQuan"" TEXT, ""NgayVaoCAND"" TEXT, ""CapBac"" TEXT, ""ChucVu"" TEXT,
    ""DonVi"" TEXT, ""PhanLoai"" TEXT, ""GhiChu"" TEXT, ""DeNghi"" TEXT, ""ThanhTich"" TEXT, ""TinhTrang"" TEXT,
    PRIMARY KEY(""ID"" AUTOINCREMENT));";
        private static string DdlSoVang(string ten) => $@"CREATE TABLE IF NOT EXISTS ""{ten}"" (
    ""ID"" INTEGER NOT NULL, ""STT"" INTEGER NOT NULL, ""HoVaTen"" TEXT NOT NULL, ""SoHieu"" TEXT NOT NULL,
    ""NamSinh"" TEXT NOT NULL, ""QueQuan"" TEXT, ""NgayVaoCAND"" TEXT, ""CapBac"" TEXT, ""ChucVu"" TEXT,
    ""DonVi"" TEXT, ""PhanLoai"" TEXT, ""GhiChu"" TEXT, ""ThanhTich"" TEXT, ""ThongBaoTrungDoan"" TEXT,
    ""SoTTTrongSo"" TEXT, ""ThangCongNhan"" TEXT, PRIMARY KEY(""ID"" AUTOINCREMENT));";
        /// <summary>Bảng đơn vị bỏ qua cảnh báo tỷ lệ (cùng lược đồ bảng CBCS Form6_12_CaiDat_BoQuaCanhBaoTyLe xưa nay vẫn tạo).</summary>
        public static string DdlBoQuaCanhBao(string ten) => $@"CREATE TABLE IF NOT EXISTS ""{ten}"" (
    ""ID"" INTEGER NOT NULL, ""Ten_DonViBoQuaCanhBaoTyLe"" TEXT, PRIMARY KEY(""ID"" AUTOINCREMENT));";
        private static string DdlChonLoaiBaoCao(string ten) => $@"CREATE TABLE IF NOT EXISTS ""{ten}"" (
    ""ID"" INTEGER NOT NULL, ""ChonLoaiBaoCao"" TEXT NOT NULL, ""ChonTuan"" TEXT NOT NULL, PRIMARY KEY(""ID"" AUTOINCREMENT));";
        private static string DdlTomTat(string ten) => $@"CREATE TABLE IF NOT EXISTS ""{ten}"" (
    ""ID"" INTEGER NOT NULL, ""NoiDung"" TEXT, PRIMARY KEY(""ID"" AUTOINCREMENT));";
        /// <summary>Bảng thi đua nhóm tuần (Tân binh / Học viên): lược đồ theo Module_LichXet.</summary>
        public static string DdlThiDuaThangNhomTuan(string ten) => Module_LichXet.DdlThiDuaThang(ten);

        private static readonly HashSet<string> _daDamBao = new(StringComparer.OrdinalIgnoreCase);
        /// <summary>
        /// Bảo đảm đủ bộ bảng của chế độ <paramref name="c"/> (Tân binh/Học viên) trong CSDL2 và CSDL4.
        /// Mỗi tệp + chế độ chỉ chạy 1 lần mỗi phiên; lỗi (CSDL đang khóa) thì lần sau thử lại. CBCS: không làm gì.
        /// </summary>
        public static void DamBaoBang(CheDoDoiTuong c, string? csdl2, string? csdl4)
        {
            // Khen thưởng: cả 3 chế độ (CSDL cũ có thể thiếu bảng/cột khen thưởng, kể cả của CBCS)
            Module_BangKhenThuong.DamBaoTrongTep(csdl4, c);
            // Đơn vị bỏ qua cảnh báo tỷ lệ: cả 3 chế độ (CSDL cũ chưa có bảng của Tân binh/Học viên)
            DamBaoMotTep(c, csdl2, "2bq", new[] { DdlBoQuaCanhBao(BoQuaCanhBao(c)) });
            if (c == CheDoDoiTuong.CBCS) return;
            DamBaoMotTep(c, csdl2, "2", new[]
            {
                DdlDanhSach(DanhSach(c)), DdlChiHuy(ChiHuyD(c)), DdlDonVi(DonVi(c)), DdlQuyDinhTyLe(QuyDinhTyLe(c)),
                DdlBaNhat(BaNhat(c)), DdlSoVang(SoVangBaNhat(c)), DdlTomTat(TomTatBaNhat(c)),
                // Tỷ lệ Ba nhất: chỉ tạo bảng, KHÔNG gieo dòng (CBCS không tạo ở đây để bảng cũ còn đổi tên được; xem BangDoiTenCSDL2)
                $@"CREATE TABLE IF NOT EXISTS ""{QuyDinhTyLeBaNhat(c)}"" (ID INTEGER PRIMARY KEY, TyLe TEXT NOT NULL)",
                DdlChonLoaiBaoCao(ChonLoaiBaoCao(c)!),
                Module_ChiTieuSoLuong.Ddl(c),
            });
            // Bảng thi đua 6 đợt (lược đồ cũ của Tân binh tự nâng cấp) + bảng cấu hình lịch xét (Module_LichXet)
            DamBaoMotTep(c, csdl4, "4", new[] { DdlThiDuaThangNhomTuan(ThiDuaThang(c)) },
                (cn, tran) => Module_LichXet.NangCapBang(cn, tran, ThiDuaThang(c)));
            DamBaoMotTep(c, csdl2, "2lx", new[] { Module_LichXet.DdlCauHinh(c) },
                (cn, tran) => Module_LichXet.BoSungCotCauHinh(cn, tran, c));
        }
        /// <summary>
        /// Bộ bảng CSDL2 của chế độ CBCS (CSDL bản cũ có thể thiếu). Chỉ gọi sau khi đã đổi tên bảng cũ (Module_TenCotKhongDau.ChuanHoaTatCa),
        /// vì bảng mới trống sẽ bị DoiTenBang xóa đi để nhường chỗ cho bảng cũ có dữ liệu.
        /// </summary>
        internal static void DamBaoBangCBCS(string? csdl2)
        {
            var c = CheDoDoiTuong.CBCS;
            DamBaoMotTep(c, csdl2, "2cbcs", new[]
            {
                DdlDanhSach(DanhSach(c)), DdlChiHuy(ChiHuyD(c)), DdlDonVi(DonVi(c)), DdlQuyDinhTyLe(QuyDinhTyLe(c)),
                DdlBaNhat(BaNhat(c)), DdlSoVang(SoVangBaNhat(c)), DdlTomTat(TomTatBaNhat(c)),
                $@"CREATE TABLE IF NOT EXISTS ""{QuyDinhTyLeBaNhat(c)}"" (ID INTEGER PRIMARY KEY, TyLe TEXT NOT NULL)",
            });
        }
        private static void DamBaoMotTep(CheDoDoiTuong c, string? db, string loai, string[] lenh,
            Action<SqliteConnection, SqliteTransaction>? sauKhiTao = null)
        {
            if (string.IsNullOrWhiteSpace(db) || !File.Exists(db)) return;
            string khoa = c + "|" + loai + "|" + db;
            lock (_daDamBao)
            {
                if (_daDamBao.Contains(khoa)) return;
                try
                {
                    using var cn = new SqliteConnection(new SqliteConnectionStringBuilder { DataSource = db, DefaultTimeout = 10 }.ToString());
                    cn.Open();
                    using var tran = cn.BeginTransaction();
                    // Bảng có sẵn từ bản cũ thiếu cột mới => thêm cột. Không có bước nâng cấp lược đồ thì thêm TRƯỚC,
                    // để lệnh gieo dòng mặc định (INSERT ... cột mới) không lỗi làm hủy cả lô; có bước nâng cấp
                    // (Module_LichXet.NangCapBang dò lược đồ cũ theo cột) thì thêm SAU để dữ liệu cũ kịp chuyển sang.
                    if (sauKhiTao == null) Module_DamBaoCauTruc.BoSungCotThieu(cn, tran, lenh, c + "/" + loai, null);
                    foreach (string sql in lenh)
                    {
                        using var cmd = cn.CreateCommand();
                        cmd.Transaction = tran;
                        cmd.CommandText = sql;
                        cmd.ExecuteNonQuery();
                    }
                    if (sauKhiTao != null)
                    {
                        sauKhiTao(cn, tran);
                        Module_DamBaoCauTruc.BoSungCotThieu(cn, tran, lenh, c + "/" + loai, null);
                    }
                    tran.Commit();
                    _daDamBao.Add(khoa);
                }
                catch (Exception ex) { Debug.WriteLine($"[Module_CheDoDoiTuong.DamBaoBang {c}/{loai}] " + ex.Message); }
            }
        }
        /// <summary>Quên trạng thái "đã bảo đảm" (gọi khi khôi phục/chuyển giao ghi đè tệp CSDL).</summary>
        public static void XoaBoDemDamBao()
        {
            lock (_daDamBao) _daDamBao.Clear();
            Module_LichXet.XoaBoDem();
            Module_ChiTieuSoLuong.XoaBoDem();
            Module_BangKhenThuong.XoaBoDem();
            Module_ThongKeQuanSo.XoaBoDem();
        }
    }
}

// ════════════════════ Phần gộp từ Module_DoiTuongPhanMem.cs (2026-11-30) ════════════════════
namespace PhanMemThiDua2026
{
    /// <summary>
    /// Nhận diện chế độ phần mềm từ chuỗi phiên bản (PhienBan_DoiTuong).
    /// "Học viên" dùng chung LOGIC với "Tân binh" (xét theo tuần) nhưng có BỘ BẢNG RIÊNG (_HocVien).
    /// LaCheDoTanBinh() chỉ để rẽ nhánh logic; tên bảng luôn lấy qua Module_CheDoDoiTuong.
    /// </summary>
    internal static class Module_DoiTuongPhanMem
    {
        /// <summary>Chế độ (CBCS / Tân binh / Học viên) của chuỗi phiên bản.</summary>
        public static CheDoDoiTuong LayCheDo(this string? phienBan) => Module_CheDoDoiTuong.TuChuoi(phienBan);
        /// <summary>Chuỗi phiên bản thuộc nhóm xét theo tuần (Tân binh HOẶC Học viên).</summary>
        public static bool LaCheDoTanBinh(this string? phienBan)
            => !string.IsNullOrEmpty(phienBan) &&
               (phienBan.Contains("tân binh", StringComparison.OrdinalIgnoreCase) ||
                phienBan.Contains("học viên", StringComparison.OrdinalIgnoreCase));
        /// <summary>Chuỗi phiên bản là Học viên.</summary>
        public static bool LaCheDoHocVien(this string? phienBan)
            => !string.IsNullOrEmpty(phienBan) &&
               phienBan.Contains("học viên", StringComparison.OrdinalIgnoreCase);
    }
}
