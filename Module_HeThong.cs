// TÓM TẮT MODULE Module_HeThong (tự sinh bằng công cụ quét Roslyn E:\25. TomTatModule, không sửa tay, chạy lại công cụ để cập nhật)
// Khai báo: Module_HeThong (static class)
// Được dùng ở 141 tệp: 62 form, 78 module, 1 tệp khác.
//    Các form gọi: Form_Loading, Form1_1_HeThong_DangNhap, Form1_2_HeThong_DangKyTaiKhoan, Form1_3_HeThong_QuenMatKhau, Form1_4_HeThong_XacMinhAdmin,
//       Form1_5_HeThong_KhungChinh, Form1_6_HeThong_TrangChu, Form1_8_HeThong_TaiKhoanDaDangKy, Form1_9_HeThong_NhatKy, Form2_1_PhanLoai_Vo,
//       Form2_2_PhanLoai_DanhSach, Form2_3_PhanLoai_NhapCBCS, Form2_5_PhanLoai_LamMoiKetQua, Form2_6_PhanLoai_XuatSangThongKe,
//       Form2_7_PhanLoai_KiemTraTyLe, Form2_8_PhanLoai_PhanTichQuanSo, Form2_9_PhanLoai_TrungTen, Form2_10_PhanLoai_CBCSTrongDienQuanLy,
//       Form2_11_PhanLoai_TraCuuThiDuaGanDay, Form3_1_ThiDua_Vo, Form3_2_ThiDua_CaNhan, Form3_3_ThiDua_TapThe, Form3_4_ThiDua_CaNhanNamCu,
//       Form3_5_ThiDua_TapTheNamCu, Form3_6_ThiDua_XemTapTheNamCu, Form3_7_ThiDua_HoSoCBCS, Form3_8_ThiDua_KetQuaTuan,
//       Form3_9_ThiDua_TinhPhanLoaiThang, Form3_10_ThiDua_XuatExcelTinhToan, Form3_11_ThiDua_XoaDuLieuThang, Form3_12_ThiDua_XoaThongKeNangCao,
//       Form3_13_ThiDua_DongBoNamTruoc, Form3_14_ThiDua_QuanLyQuyetDinh, Form3_15_ThiDua_NapQuyetDinh, Form4_1_KhenThuong_Vo,
//       Form4_2_KhenThuong_CaNhan, Form4_3_KhenThuong_TapThe, Form4_4_KhenThuong_CaNhanNamCu, Form4_5_KhenThuong_TapTheNamCu,
//       Form4_6_KhenThuong_ChiTiet, Form5_1_BaNhat_Vo, Form5_2_BaNhat_QuanLy, Form5_3_BaNhat_SoVang, Form5_4_BaNhat_TomTatThanhTich,
//       Form6_1_CaiDat_TrangChinh, Form6_2_CaiDat_DanhSachDonVi, Form6_3_CaiDat_DonViTrucThuoc, Form6_5_CaiDat_ChiHuyKyDuyet,
//       Form6_6_CaiDat_TinhThanhPho, Form6_7_CaiDat_LichXet, Form6_8_CaiDat_TyLeQuyDinhE29, Form6_9_CaiDat_TyLeBanChiHuy,
//       Form6_11_CaiDat_TyLeXetThiDuaNam, Form6_12_CaiDat_BoQuaCanhBaoTyLe, Form6_14_CaiDat_GoCaiDat, Form7_1_CongCu_SucKhoeCSDL,
//       Form7_2_CongCu_CauHinhCSDL, Form7_3_CongCu_ChuyenGiaoDuLieu, Form7_4_CongCu_XuatTepPdf, Form7_5_CongCu_HuongDanPDF,
//       Form7_7_CongCu_XemTruocKhiIn, FormWelcome
//    Các module gọi: Module_BangKhenThuong, Module_BaNhat, Module_BaoVeDuLieu, Module_BieuDoTron3D, Module_BieuTuong, Module_BoLoc, Module_ChiHuy,
//       Module_ChuyenGiaoDuLieu, Module_ChuyenGiaoThuMucLuuTru, Module_DatabaseBackup, Module_DongBo, Module_ExcelAnToan,
//       Module_GiaoDien_1_1_HeThong_DangNhap, Module_GiaoDien_1_2_HeThong_DangKyTaiKhoan, Module_GiaoDien_1_3_HeThong_QuenMatKhau,
//       Module_GiaoDien_1_4_HeThong_XacMinhAdmin, Module_GiaoDien_1_6_HeThong_TrangChu, Module_GiaoDien_1_8_HeThong_TaiKhoanDaDangKy,
//       Module_GiaoDien_1_9_HeThong_NhatKy, Module_GiaoDien_2_2_PhanLoai_DanhSach, Module_GiaoDien_2_3_PhanLoai_NhapCBCS,
//       Module_GiaoDien_2_5_PhanLoai_LamMoiKetQua, Module_GiaoDien_2_6_PhanLoai_XuatSangThongKe, Module_GiaoDien_2_8_PhanLoai_PhanTichQuanSo,
//       Module_GiaoDien_2_10_PhanLoai_CBCSTrongDienQuanLy, Module_GiaoDien_2_11_PhanLoai_TraCuuThiDuaGanDay, Module_GiaoDien_3_2_ThiDua_CaNhan,
//       Module_GiaoDien_3_3_ThiDua_TapThe, Module_GiaoDien_3_4_ThiDua_CaNhanNamCu, Module_GiaoDien_3_7_ThiDua_HoSoCBCS,
//       Module_GiaoDien_3_9_ThiDua_TinhPhanLoaiThang, Module_GiaoDien_4_2_KhenThuong_CaNhan, Module_GiaoDien_4_3_KhenThuong_TapThe,
//       Module_GiaoDien_4_5_KhenThuong_TapTheNamCu, Module_GiaoDien_5_2_3_BaNhat_QuanLyVaSoVang, Module_GiaoDien_6_1_CaiDat_TrangChinh,
//       Module_GiaoDien_6_2_CaiDat_DanhSachDonVi, Module_GiaoDien_6_3_CaiDat_DonViTrucThuoc, Module_GiaoDien_6_5_CaiDat_ChiHuyKyDuyet,
//       Module_GiaoDien_6_6_CaiDat_TinhThanhPho, Module_GiaoDien_6_8_CaiDat_TyLeQuyDinhE29, Module_GiaoDien_6_9_CaiDat_TyLeBanChiHuy,
//       Module_GiaoDien_6_10_CaiDat_TyLeBaNhat, Module_GiaoDien_6_11_CaiDat_TyLeXetThiDuaNam, Module_GiaoDien_6_12_CaiDat_BoQuaCanhBaoTyLe,
//       Module_GiaoDien_7_1_CongCu_SucKhoeCSDL, Module_GiaoDien_7_3_CongCu_ChuyenGiaoDuLieu, Module_GiaoDien_7_4_CongCu_XuatTepPdf,
//       Module_GiaoDien_7_7_CongCu_XemTruocKhiIn, Module_GiaoDienBoTron, Module_GiaoDienHopThongTin, Module_GiaoDienXanhLa, Module_GoiY,
//       Module_HamDungChung, Module_HopThoaiViTriSai, Module_HopThoaiXanhLa, Module_HoTroLuuDataTheoNamCu, Module_KeoThaExcel,
//       Module_KhenThuongCaNhanChung, Module_KhoiTaoCSDL, Module_LichXet, Module_LoiTatDesktop, Module_ManifestCSDL, Module_MenuChuotPhai,
//       Module_NapKetQuaTuDonVi, Module_NhatKy, Module_QuyetDinhThiDua, Module_SaoLuuKhoiPhucKhenThuong, Module_Sidebar, Module_ThiDuaTapThe,
//       Module_ThongBao, Module_TrangThaiHeThong, Module_TyLeBang2, Module_XuatBienBan, Module_XuatNhapDuLieuThiDua, Module_XuatPhanLoai,
//       Module_XuatPhieu, Module_XuatTongHop
//    Tệp khác gọi: Program
//    (Module dùng rộng: mỗi mục dưới đây chỉ ghi tên tệp gọi; tìm hàm gọi cụ thể bằng Find All References / Shift+F12.)
// 1. Hàm BaoNamVuaTuChuyenAsync được gọi ở 1 tệp: Form1_5_HeThong_KhungChinh
// 2. Hàm BatDoubleBuffer được gọi ở 33 tệp: Form1_1_HeThong_DangNhap, Form1_4_HeThong_XacMinhAdmin, Form1_5_HeThong_KhungChinh,
//       Form1_6_HeThong_TrangChu, Form1_9_HeThong_NhatKy, Form2_3_PhanLoai_NhapCBCS, Form2_8_PhanLoai_PhanTichQuanSo, Form2_9_PhanLoai_TrungTen,
//       Form2_10_PhanLoai_CBCSTrongDienQuanLy, Form3_1_ThiDua_Vo, Form3_2_ThiDua_CaNhan, Form3_4_ThiDua_CaNhanNamCu, Form3_5_ThiDua_TapTheNamCu,
//       Form3_8_ThiDua_KetQuaTuan, Form3_9_ThiDua_TinhPhanLoaiThang, Form3_15_ThiDua_NapQuyetDinh, Form5_2_BaNhat_QuanLy, Form5_3_BaNhat_SoVang,
//       Form6_3_CaiDat_DonViTrucThuoc, Form7_1_CongCu_SucKhoeCSDL, Module_GiaoDien_1_4_HeThong_XacMinhAdmin,
//       Module_GiaoDien_2_6_PhanLoai_XuatSangThongKe, Module_GiaoDien_3_3_ThiDua_TapThe, Module_GiaoDien_3_4_ThiDua_CaNhanNamCu,
//       Module_GiaoDien_3_7_ThiDua_HoSoCBCS, Module_GiaoDien_4_3_KhenThuong_TapThe, Module_GiaoDien_4_5_KhenThuong_TapTheNamCu,
//       Module_GiaoDien_6_8_CaiDat_TyLeQuyDinhE29, Module_GiaoDien_6_9_CaiDat_TyLeBanChiHuy, Module_GiaoDien_7_3_CongCu_ChuyenGiaoDuLieu,
//       Module_GiaoDienBoTron, Module_HamDungChung, Module_KhenThuongCaNhanChung
// 3. Hằng BoLoc_Excel được dùng ở 14 tệp: Form1_8_HeThong_TaiKhoanDaDangKy, Form2_10_PhanLoai_CBCSTrongDienQuanLy,
//       Form2_11_PhanLoai_TraCuuThiDuaGanDay, Form3_2_ThiDua_CaNhan, Form3_4_ThiDua_CaNhanNamCu, Form3_5_ThiDua_TapTheNamCu,
//       Form3_10_ThiDua_XuatExcelTinhToan, Form4_2_KhenThuong_CaNhan, Form4_3_KhenThuong_TapThe, Form4_4_KhenThuong_CaNhanNamCu,
//       Form4_5_KhenThuong_TapTheNamCu, Form6_6_CaiDat_TinhThanhPho, Module_XuatBienBan, Module_XuatNhapDuLieuThiDua
// 4. Hàm BocBoTronGiaoDien được gọi ở 7 tệp: Form1_6_HeThong_TrangChu, Form2_7_PhanLoai_KiemTraTyLe, Form4_3_KhenThuong_TapThe,
//       Form4_5_KhenThuong_TapTheNamCu, Form5_2_BaNhat_QuanLy, Form5_3_BaNhat_SoVang, Form7_4_CongCu_XuatTepPdf
// 5. Hằng COL_LOAI_1 được dùng ở 2 tệp: Form1_6_HeThong_TrangChu, Form2_7_PhanLoai_KiemTraTyLe
// 6. Hằng COL_LOAI_2 được dùng ở 2 tệp: Form1_6_HeThong_TrangChu, Form2_7_PhanLoai_KiemTraTyLe
// 7. Hằng COL_LOAI_3 được dùng ở 2 tệp: Form1_6_HeThong_TrangChu, Form2_7_PhanLoai_KiemTraTyLe
// 8. Hằng COL_LOAI_4 được dùng ở 2 tệp: Form1_6_HeThong_TrangChu, Form2_7_PhanLoai_KiemTraTyLe
// 9. Hàm CapNhatBieuTuongThuMucPhanMem được gọi ở 1 tệp: Program
// 10. Hằng Chien_Sy_Nghia_Vu được dùng ở 2 tệp: Form2_8_PhanLoai_PhanTichQuanSo, Module_GiaoDien_2_8_PhanLoai_PhanTichQuanSo
// 11. Hàm CoCot được gọi ở 3 tệp: Form2_6_PhanLoai_XuatSangThongKe, Form4_2_KhenThuong_CaNhan, Module_HoTroLuuDataTheoNamCu
// 12. Hàm DamBaoBangNamHeThong được gọi ở 1 tệp: Form6_1_CaiDat_TrangChinh
// 13. Biến DanhSach_PhanLoai_TatCa được dùng ở 1 tệp: Form3_4_ThiDua_CaNhanNamCu
// 14. Hằng DinhDang_NgayGio được dùng ở 14 tệp: Form1_2_HeThong_DangKyTaiKhoan, Form1_8_HeThong_TaiKhoanDaDangKy, Form1_9_HeThong_NhatKy,
//       Form2_2_PhanLoai_DanhSach, Form3_2_ThiDua_CaNhan, Form3_5_ThiDua_TapTheNamCu, Form5_3_BaNhat_SoVang, Form6_2_CaiDat_DanhSachDonVi,
//       Form6_6_CaiDat_TinhThanhPho, Form7_3_CongCu_ChuyenGiaoDuLieu, Module_ChuyenGiaoDuLieu, Module_ChuyenGiaoThuMucLuuTru, Module_ManifestCSDL,
//       Module_XuatNhapDuLieuThiDua
// 15. Hằng DinhDang_NgayGio_CSDL được dùng ở 6 tệp: Form1_9_HeThong_NhatKy, Form2_3_PhanLoai_NhapCBCS, Form6_2_CaiDat_DanhSachDonVi,
//       Form6_6_CaiDat_TinhThanhPho, Module_BaoVeDuLieu, Module_NhatKy
// 16. Biến DinhDang_NgayGio_CuDauKhac được dùng ở 4 tệp: Form1_8_HeThong_TaiKhoanDaDangKy, Form1_9_HeThong_NhatKy, Form6_2_CaiDat_DanhSachDonVi,
//       Form6_6_CaiDat_TinhThanhPho
// 17. Hằng DinhDang_NgayGio_Gach được dùng ở 6 tệp: Form1_8_HeThong_TaiKhoanDaDangKy, Form1_9_HeThong_NhatKy, Form7_1_CongCu_SucKhoeCSDL,
//       Module_DatabaseBackup, Module_ExcelAnToan, Module_XuatNhapDuLieuThiDua
// 18. Hàm DuLieuChuaDoi được gọi ở 2 tệp: Form3_1_ThiDua_Vo, Form4_1_KhenThuong_Vo
// 19. Thuộc tính DuongDanExplorer được dùng ở 3 tệp: Form7_3_CongCu_ChuyenGiaoDuLieu, Module_BaNhat, Module_XuatNhapDuLieuThiDua
// 20. Hằng Font_Times_New_Roman được dùng ở 15 tệp: Form2_10_PhanLoai_CBCSTrongDienQuanLy, Form3_3_ThiDua_TapThe, Form3_5_ThiDua_TapTheNamCu,
//       Form3_6_ThiDua_XemTapTheNamCu, Form4_2_KhenThuong_CaNhan, Form4_3_KhenThuong_TapThe, Form4_5_KhenThuong_TapTheNamCu, Form5_2_BaNhat_QuanLy,
//       Form6_6_CaiDat_TinhThanhPho, Module_BaNhat, Module_XuatBienBan, Module_XuatNhapDuLieuThiDua, Module_XuatPhanLoai, Module_XuatPhieu,
//       Module_XuatTongHop
// 21. Hàm GanIconThuMuc được gọi ở 3 tệp: Form1_6_HeThong_TrangChu, Form7_3_CongCu_ChuyenGiaoDuLieu, Module_XuatPhanLoai
// 22. Hàm GhiNamHeThong được gọi ở 1 tệp: Form6_1_CaiDat_TrangChinh
// 23. Hằng Goi_Y_Thao_Tac được dùng ở 2 tệp: Form7_4_CongCu_XuatTepPdf, Module_GoiY
// 24. Hằng Ha_Sy_Quan được dùng ở 2 tệp: Form2_8_PhanLoai_PhanTichQuanSo, Module_GiaoDien_2_8_PhanLoai_PhanTichQuanSo
// 25. Hàm IsCheDoXetThiDuaNam được gọi ở 6 tệp: Form1_6_HeThong_TrangChu, Form2_1_PhanLoai_Vo, Module_GiaoDien_7_7_CongCu_XemTruocKhiIn,
//       Module_ThiDuaTapThe, Module_XuatPhanLoai, Module_XuatTongHop
// 26. Hàm IsKichHoatAnhXa được gọi ở 2 tệp: Form1_6_HeThong_TrangChu, Form2_2_PhanLoai_DanhSach
// 27. Hàm LaNamHopLe được gọi ở 2 tệp: Form6_1_CaiDat_TrangChinh, Module_QuyetDinhThiDua
// 28. Hàm LayCheDoXetThiDuaNam được gọi ở 1 tệp: Form1_6_HeThong_TrangChu
// 29. Hàm LayNamHeThong được gọi ở 22 tệp: Form1_1_HeThong_DangNhap, Form1_5_HeThong_KhungChinh, Form1_6_HeThong_TrangChu, Form1_9_HeThong_NhatKy,
//       Form2_11_PhanLoai_TraCuuThiDuaGanDay, Form3_1_ThiDua_Vo, Form3_2_ThiDua_CaNhan, Form3_3_ThiDua_TapThe, Form3_4_ThiDua_CaNhanNamCu,
//       Form3_7_ThiDua_HoSoCBCS, Form3_14_ThiDua_QuanLyQuyetDinh, Form3_15_ThiDua_NapQuyetDinh, Form4_1_KhenThuong_Vo, Form4_2_KhenThuong_CaNhan,
//       Form5_1_BaNhat_Vo, Form6_1_CaiDat_TrangChinh, Form6_7_CaiDat_LichXet, Module_BangKhenThuong, Module_HoTroLuuDataTheoNamCu, Module_LichXet,
//       Module_LoiTatDesktop, Module_XuatNhapDuLieuThiDua
// 30. Hàm LayTenDonViChuan được gọi ở 2 tệp: Form3_3_ThiDua_TapThe, Form6_1_CaiDat_TrangChinh
// 31. Hàm LayThongTinThoiGianAsync được gọi ở 1 tệp: Form5_4_BaNhat_TomTatThanhTich
// 32. Hằng Loai_1 được dùng ở 27 tệp: Form1_6_HeThong_TrangChu, Form2_2_PhanLoai_DanhSach, Form2_3_PhanLoai_NhapCBCS, Form2_5_PhanLoai_LamMoiKetQua,
//       Form2_6_PhanLoai_XuatSangThongKe, Form2_7_PhanLoai_KiemTraTyLe, Form2_10_PhanLoai_CBCSTrongDienQuanLy, Form3_2_ThiDua_CaNhan,
//       Form3_3_ThiDua_TapThe, Form3_4_ThiDua_CaNhanNamCu, Form3_5_ThiDua_TapTheNamCu, Form3_6_ThiDua_XemTapTheNamCu, Form3_8_ThiDua_KetQuaTuan,
//       Form3_9_ThiDua_TinhPhanLoaiThang, Form3_10_ThiDua_XuatExcelTinhToan, Form5_2_BaNhat_QuanLy, Form6_8_CaiDat_TyLeQuyDinhE29,
//       Module_GiaoDien_2_2_PhanLoai_DanhSach, Module_GiaoDien_3_9_ThiDua_TinhPhanLoaiThang, Module_GiaoDien_6_8_CaiDat_TyLeQuyDinhE29,
//       Module_NapKetQuaTuDonVi, Module_ThiDuaTapThe, Module_TyLeBang2, Module_XuatBienBan, Module_XuatNhapDuLieuThiDua, Module_XuatPhanLoai,
//       Module_XuatPhieu
// 33. Hằng Loai_2 được dùng ở 25 tệp: Form1_6_HeThong_TrangChu, Form2_2_PhanLoai_DanhSach, Form2_3_PhanLoai_NhapCBCS, Form2_5_PhanLoai_LamMoiKetQua,
//       Form2_6_PhanLoai_XuatSangThongKe, Form2_7_PhanLoai_KiemTraTyLe, Form2_10_PhanLoai_CBCSTrongDienQuanLy, Form3_2_ThiDua_CaNhan,
//       Form3_3_ThiDua_TapThe, Form3_4_ThiDua_CaNhanNamCu, Form3_5_ThiDua_TapTheNamCu, Form3_6_ThiDua_XemTapTheNamCu, Form3_8_ThiDua_KetQuaTuan,
//       Form3_9_ThiDua_TinhPhanLoaiThang, Form3_10_ThiDua_XuatExcelTinhToan, Form6_8_CaiDat_TyLeQuyDinhE29, Module_GiaoDien_2_2_PhanLoai_DanhSach,
//       Module_GiaoDien_3_9_ThiDua_TinhPhanLoaiThang, Module_GiaoDien_6_8_CaiDat_TyLeQuyDinhE29, Module_NapKetQuaTuDonVi, Module_ThiDuaTapThe,
//       Module_TyLeBang2, Module_XuatNhapDuLieuThiDua, Module_XuatPhanLoai, Module_XuatPhieu
// 34. Hằng Loai_3 được dùng ở 25 tệp: Form1_6_HeThong_TrangChu, Form2_2_PhanLoai_DanhSach, Form2_3_PhanLoai_NhapCBCS, Form2_5_PhanLoai_LamMoiKetQua,
//       Form2_6_PhanLoai_XuatSangThongKe, Form2_7_PhanLoai_KiemTraTyLe, Form2_10_PhanLoai_CBCSTrongDienQuanLy, Form3_2_ThiDua_CaNhan,
//       Form3_3_ThiDua_TapThe, Form3_4_ThiDua_CaNhanNamCu, Form3_5_ThiDua_TapTheNamCu, Form3_6_ThiDua_XemTapTheNamCu, Form3_8_ThiDua_KetQuaTuan,
//       Form3_9_ThiDua_TinhPhanLoaiThang, Form3_10_ThiDua_XuatExcelTinhToan, Form6_8_CaiDat_TyLeQuyDinhE29, Module_GiaoDien_2_2_PhanLoai_DanhSach,
//       Module_GiaoDien_3_9_ThiDua_TinhPhanLoaiThang, Module_GiaoDien_6_8_CaiDat_TyLeQuyDinhE29, Module_NapKetQuaTuDonVi, Module_ThiDuaTapThe,
//       Module_TyLeBang2, Module_XuatNhapDuLieuThiDua, Module_XuatPhanLoai, Module_XuatPhieu
// 35. Hằng Loai_4 được dùng ở 22 tệp: Form1_6_HeThong_TrangChu, Form2_2_PhanLoai_DanhSach, Form2_3_PhanLoai_NhapCBCS, Form2_5_PhanLoai_LamMoiKetQua,
//       Form2_6_PhanLoai_XuatSangThongKe, Form2_7_PhanLoai_KiemTraTyLe, Form2_10_PhanLoai_CBCSTrongDienQuanLy, Form3_2_ThiDua_CaNhan,
//       Form3_3_ThiDua_TapThe, Form3_4_ThiDua_CaNhanNamCu, Form3_5_ThiDua_TapTheNamCu, Form3_6_ThiDua_XemTapTheNamCu, Form3_8_ThiDua_KetQuaTuan,
//       Form3_9_ThiDua_TinhPhanLoaiThang, Form3_10_ThiDua_XuatExcelTinhToan, Form6_8_CaiDat_TyLeQuyDinhE29, Module_GiaoDien_2_2_PhanLoai_DanhSach,
//       Module_GiaoDien_3_9_ThiDua_TinhPhanLoaiThang, Module_NapKetQuaTuDonVi, Module_ThiDuaTapThe, Module_TyLeBang2, Module_XuatPhanLoai
// 36. Hàm LuuCheDoXetThiDuaNam được gọi ở 1 tệp: Form1_6_HeThong_TrangChu
// 37. Hàm LuuCheDoXetThiDuaNamAsync được gọi ở 1 tệp: Form1_6_HeThong_TrangChu
// 38. Hàm MoHoacDuaLenTruoc được gọi ở 1 tệp: Form7_1_CongCu_SucKhoeCSDL
// 39. Hằng NAM_LON_NHAT được dùng ở 1 tệp: Form6_1_CaiDat_TrangChinh
// 40. Hằng NAM_NHO_NHAT được dùng ở 3 tệp: Form3_14_ThiDua_QuanLyQuyetDinh, Form3_15_ThiDua_NapQuyetDinh, Form6_1_CaiDat_TrangChinh
// 41. Hàm NamCuaHomNay được gọi ở 2 tệp: Form2_10_PhanLoai_CBCSTrongDienQuanLy, Form3_10_ThiDua_XuatExcelTinhToan
// 42. Hàm NamDuPhong được gọi ở 2 tệp: Form6_1_CaiDat_TrangChinh, Module_LichXet
// 43. Hằng Ngay_Thang_Nam được dùng ở 1 tệp: Form1_9_HeThong_NhatKy
// 44. Hằng Nhap_Tim_Kiem được dùng ở 7 tệp: Form2_2_PhanLoai_DanhSach, Form3_2_ThiDua_CaNhan, Form3_4_ThiDua_CaNhanNamCu,
//       Form3_9_ThiDua_TinhPhanLoaiThang, Form5_2_BaNhat_QuanLy, Form5_3_BaNhat_SoVang, Module_GiaoDien_2_10_PhanLoai_CBCSTrongDienQuanLy
// 45. Hàm NhoNamHeThongVuaLuu được gọi ở 1 tệp: Form6_1_CaiDat_TrangChinh
// 46. Biến NhoThuMuc_BaNhat được dùng ở 3 tệp: Form5_2_BaNhat_QuanLy, Form5_3_BaNhat_SoVang, Module_BaNhat
// 47. Biến NhoThuMuc_DanhSachCBCS được dùng ở 2 tệp: Form2_10_PhanLoai_CBCSTrongDienQuanLy, Module_XuatNhapDuLieuThiDua
// 48. Biến NhoThuMuc_KhenThuongCaNhan được dùng ở 2 tệp: Form4_2_KhenThuong_CaNhan, Form4_4_KhenThuong_CaNhanNamCu
// 49. Biến NhoThuMuc_KhenThuongTapThe được dùng ở 2 tệp: Form4_3_KhenThuong_TapThe, Form4_5_KhenThuong_TapTheNamCu
// 50. Biến NhoThuMuc_LuuBanSaoPdf được dùng ở 1 tệp: Form7_5_CongCu_HuongDanPDF
// 51. Biến NhoThuMuc_NhatKy được dùng ở 1 tệp: Form1_9_HeThong_NhatKy
// 52. Biến NhoThuMuc_QuyetDinhThiDua được dùng ở 1 tệp: Form3_15_ThiDua_NapQuyetDinh
// 53. Biến NhoThuMuc_TaiKhoan được dùng ở 1 tệp: Form1_8_HeThong_TaiKhoanDaDangKy
// 54. Biến NhoThuMuc_ThiDuaCaNhan được dùng ở 3 tệp: Form3_2_ThiDua_CaNhan, Form3_4_ThiDua_CaNhanNamCu, Form3_10_ThiDua_XuatExcelTinhToan
// 55. Biến NhoThuMuc_ThiDuaTapThe được dùng ở 3 tệp: Form3_3_ThiDua_TapThe, Form3_5_ThiDua_TapTheNamCu, Form3_6_ThiDua_XemTapTheNamCu
// 56. Biến NhoThuMuc_TinhThanhPho được dùng ở 1 tệp: Form6_6_CaiDat_TinhThanhPho
// 57. Biến NhoThuMuc_TraCuu được dùng ở 1 tệp: Form2_11_PhanLoai_TraCuuThiDuaGanDay
// 58. Biến NhoThuMuc_XemTruocKhiIn được dùng ở 1 tệp: Form7_7_CongCu_XemTruocKhiIn
// 59. Sự kiện OnThoiGianChanged được dùng ở 1 tệp: Form5_4_BaNhat_TomTatThanhTich
// 60. Hằng PL_CSTD được dùng ở 7 tệp: Form1_6_HeThong_TrangChu, Form2_2_PhanLoai_DanhSach, Form2_6_PhanLoai_XuatSangThongKe,
//       Form3_13_ThiDua_DongBoNamTruoc, Module_GiaoDien_2_2_PhanLoai_DanhSach, Module_XuatBienBan, Module_XuatPhanLoai
// 61. Hằng PL_CSTT được dùng ở 6 tệp: Form1_6_HeThong_TrangChu, Form2_2_PhanLoai_DanhSach, Form2_6_PhanLoai_XuatSangThongKe,
//       Form3_13_ThiDua_DongBoNamTruoc, Module_GiaoDien_2_2_PhanLoai_DanhSach, Module_XuatPhanLoai
// 62. Hằng PL_HTNV được dùng ở 6 tệp: Form1_6_HeThong_TrangChu, Form2_2_PhanLoai_DanhSach, Form2_6_PhanLoai_XuatSangThongKe,
//       Form3_13_ThiDua_DongBoNamTruoc, Module_GiaoDien_2_2_PhanLoai_DanhSach, Module_XuatPhanLoai
// 63. Hằng PL_KHONG_PL được dùng ở 14 tệp: Form1_6_HeThong_TrangChu, Form2_2_PhanLoai_DanhSach, Form2_3_PhanLoai_NhapCBCS,
//       Form2_5_PhanLoai_LamMoiKetQua, Form2_10_PhanLoai_CBCSTrongDienQuanLy, Form3_3_ThiDua_TapThe, Form3_5_ThiDua_TapTheNamCu,
//       Form3_6_ThiDua_XemTapTheNamCu, Form6_8_CaiDat_TyLeQuyDinhE29, Module_GiaoDien_2_2_PhanLoai_DanhSach, Module_NapKetQuaTuDonVi,
//       Module_ThiDuaTapThe, Module_TyLeBang2, Module_XuatPhanLoai
// 64. Hằng PL_KHTNV được dùng ở 6 tệp: Form1_6_HeThong_TrangChu, Form2_2_PhanLoai_DanhSach, Form2_6_PhanLoai_XuatSangThongKe,
//       Form3_13_ThiDua_DongBoNamTruoc, Module_GiaoDien_2_2_PhanLoai_DanhSach, Module_XuatPhanLoai
// 65. Sự kiện SuKienThayDoiCheDoXetThiDua được dùng ở 2 tệp: Form2_1_PhanLoai_Vo, Form2_2_PhanLoai_DanhSach
// 66. Sự kiện SuKienThayDoiTenDonVi được dùng ở 1 tệp: Form3_3_ThiDua_TapThe
// 67. Sự kiện SuKienThayDoiThoiGianHeThong được dùng ở 1 tệp: Form2_2_PhanLoai_DanhSach
// 68. Hằng Sy_Quan được dùng ở 2 tệp: Form2_8_PhanLoai_PhanTichQuanSo, Module_GiaoDien_2_8_PhanLoai_PhanTichQuanSo
// 69. Hằng TEN_TEP_BIEU_TUONG_THU_MUC được dùng ở 2 tệp: Form7_1_CongCu_SucKhoeCSDL, Module_KhoiTaoCSDL
// 70. Hằng TT_CHUYEN_CONG_TAC được dùng ở 8 tệp: Form3_2_ThiDua_CaNhan, Form3_7_ThiDua_HoSoCBCS, Form3_9_ThiDua_TinhPhanLoaiThang,
//       Form4_2_KhenThuong_CaNhan, Form4_4_KhenThuong_CaNhanNamCu, Module_DongBo, Module_HoTroLuuDataTheoNamCu, Module_XuatBienBan
// 71. Hằng TT_DANG_CONG_TAC được dùng ở 10 tệp: Form2_2_PhanLoai_DanhSach, Form2_6_PhanLoai_XuatSangThongKe, Form3_2_ThiDua_CaNhan,
//       Form3_7_ThiDua_HoSoCBCS, Form3_9_ThiDua_TinhPhanLoaiThang, Form4_2_KhenThuong_CaNhan, Form4_4_KhenThuong_CaNhanNamCu,
//       Form4_6_KhenThuong_ChiTiet, Module_DongBo, Module_HoTroLuuDataTheoNamCu
// 72. Hàm TamDungVe được gọi ở 7 tệp: Form1_5_HeThong_KhungChinh, Form3_1_ThiDua_Vo, Form4_1_KhenThuong_Vo, Form5_1_BaNhat_Vo, Form5_2_BaNhat_QuanLy,
//       Form7_3_CongCu_ChuyenGiaoDuLieu, Module_ChuyenGiaoDuLieu
// 73. Hằng Tat_Ca được dùng ở 13 tệp: Form1_9_HeThong_NhatKy, Form2_2_PhanLoai_DanhSach, Form2_3_PhanLoai_NhapCBCS,
//       Form2_10_PhanLoai_CBCSTrongDienQuanLy, Form3_2_ThiDua_CaNhan, Form3_4_ThiDua_CaNhanNamCu, Form3_9_ThiDua_TinhPhanLoaiThang,
//       Form4_2_KhenThuong_CaNhan, Form4_4_KhenThuong_CaNhanNamCu, Form5_3_BaNhat_SoVang, Form7_3_CongCu_ChuyenGiaoDuLieu,
//       Module_GiaoDien_2_2_PhanLoai_DanhSach, Module_KhenThuongCaNhanChung
// 74. Hằng TenFontHeThong được dùng ở 75 tệp: Form_Loading, Form1_6_HeThong_TrangChu, Form1_8_HeThong_TaiKhoanDaDangKy, Form1_9_HeThong_NhatKy,
//       Form2_3_PhanLoai_NhapCBCS, Form2_8_PhanLoai_PhanTichQuanSo, Form2_9_PhanLoai_TrungTen, Form2_10_PhanLoai_CBCSTrongDienQuanLy,
//       Form2_11_PhanLoai_TraCuuThiDuaGanDay, Form3_2_ThiDua_CaNhan, Form3_3_ThiDua_TapThe, Form3_4_ThiDua_CaNhanNamCu, Form3_5_ThiDua_TapTheNamCu,
//       Form3_6_ThiDua_XemTapTheNamCu, Form3_9_ThiDua_TinhPhanLoaiThang, Form3_14_ThiDua_QuanLyQuyetDinh, Form4_3_KhenThuong_TapThe,
//       Form4_5_KhenThuong_TapTheNamCu, Form4_6_KhenThuong_ChiTiet, Form5_1_BaNhat_Vo, Form5_2_BaNhat_QuanLy, Form5_3_BaNhat_SoVang,
//       Form6_1_CaiDat_TrangChinh, Form6_3_CaiDat_DonViTrucThuoc, Form6_5_CaiDat_ChiHuyKyDuyet, Form7_5_CongCu_HuongDanPDF,
//       Form7_7_CongCu_XemTruocKhiIn, Module_BieuDoTron3D, Module_DatabaseBackup, Module_GiaoDien_1_1_HeThong_DangNhap,
//       Module_GiaoDien_1_2_HeThong_DangKyTaiKhoan, Module_GiaoDien_1_3_HeThong_QuenMatKhau, Module_GiaoDien_1_4_HeThong_XacMinhAdmin,
//       Module_GiaoDien_1_6_HeThong_TrangChu, Module_GiaoDien_1_8_HeThong_TaiKhoanDaDangKy, Module_GiaoDien_1_9_HeThong_NhatKy,
//       Module_GiaoDien_2_2_PhanLoai_DanhSach, Module_GiaoDien_2_3_PhanLoai_NhapCBCS, Module_GiaoDien_2_5_PhanLoai_LamMoiKetQua,
//       Module_GiaoDien_2_6_PhanLoai_XuatSangThongKe, Module_GiaoDien_2_8_PhanLoai_PhanTichQuanSo, Module_GiaoDien_2_10_PhanLoai_CBCSTrongDienQuanLy,
//       Module_GiaoDien_2_11_PhanLoai_TraCuuThiDuaGanDay, Module_GiaoDien_3_2_ThiDua_CaNhan, Module_GiaoDien_3_3_ThiDua_TapThe,
//       Module_GiaoDien_3_4_ThiDua_CaNhanNamCu, Module_GiaoDien_3_9_ThiDua_TinhPhanLoaiThang, Module_GiaoDien_4_2_KhenThuong_CaNhan,
//       Module_GiaoDien_4_3_KhenThuong_TapThe, Module_GiaoDien_4_5_KhenThuong_TapTheNamCu, Module_GiaoDien_5_2_3_BaNhat_QuanLyVaSoVang,
//       Module_GiaoDien_6_1_CaiDat_TrangChinh, Module_GiaoDien_6_2_CaiDat_DanhSachDonVi, Module_GiaoDien_6_3_CaiDat_DonViTrucThuoc,
//       Module_GiaoDien_6_5_CaiDat_ChiHuyKyDuyet, Module_GiaoDien_6_6_CaiDat_TinhThanhPho, Module_GiaoDien_6_8_CaiDat_TyLeQuyDinhE29,
//       Module_GiaoDien_6_9_CaiDat_TyLeBanChiHuy, Module_GiaoDien_6_10_CaiDat_TyLeBaNhat, Module_GiaoDien_6_11_CaiDat_TyLeXetThiDuaNam,
//       Module_GiaoDien_6_12_CaiDat_BoQuaCanhBaoTyLe, Module_GiaoDien_7_1_CongCu_SucKhoeCSDL, Module_GiaoDien_7_3_CongCu_ChuyenGiaoDuLieu,
//       Module_GiaoDien_7_4_CongCu_XuatTepPdf, Module_GiaoDienHopThongTin, Module_GiaoDienXanhLa, Module_GoiY, Module_HopThoaiViTriSai,
//       Module_HopThoaiXanhLa, Module_KeoThaExcel, Module_MenuChuotPhai, Module_NapKetQuaTuDonVi, Module_Sidebar, Module_ThongBao,
//       Module_TrangThaiHeThong
// 75. Hằng TenFontHeThongDam được dùng ở 45 tệp: Form_Loading, Form2_9_PhanLoai_TrungTen, Form3_14_ThiDua_QuanLyQuyetDinh,
//       Form4_4_KhenThuong_CaNhanNamCu, FormWelcome, Module_BieuTuong, Module_GiaoDien_1_1_HeThong_DangNhap, Module_GiaoDien_1_4_HeThong_XacMinhAdmin,
//       Module_GiaoDien_1_6_HeThong_TrangChu, Module_GiaoDien_1_8_HeThong_TaiKhoanDaDangKy, Module_GiaoDien_1_9_HeThong_NhatKy,
//       Module_GiaoDien_2_2_PhanLoai_DanhSach, Module_GiaoDien_2_3_PhanLoai_NhapCBCS, Module_GiaoDien_2_5_PhanLoai_LamMoiKetQua,
//       Module_GiaoDien_2_6_PhanLoai_XuatSangThongKe, Module_GiaoDien_2_8_PhanLoai_PhanTichQuanSo, Module_GiaoDien_2_10_PhanLoai_CBCSTrongDienQuanLy,
//       Module_GiaoDien_2_11_PhanLoai_TraCuuThiDuaGanDay, Module_GiaoDien_3_2_ThiDua_CaNhan, Module_GiaoDien_3_3_ThiDua_TapThe,
//       Module_GiaoDien_3_4_ThiDua_CaNhanNamCu, Module_GiaoDien_3_9_ThiDua_TinhPhanLoaiThang, Module_GiaoDien_4_2_KhenThuong_CaNhan,
//       Module_GiaoDien_4_3_KhenThuong_TapThe, Module_GiaoDien_4_5_KhenThuong_TapTheNamCu, Module_GiaoDien_5_2_3_BaNhat_QuanLyVaSoVang,
//       Module_GiaoDien_6_1_CaiDat_TrangChinh, Module_GiaoDien_6_2_CaiDat_DanhSachDonVi, Module_GiaoDien_6_3_CaiDat_DonViTrucThuoc,
//       Module_GiaoDien_6_5_CaiDat_ChiHuyKyDuyet, Module_GiaoDien_6_6_CaiDat_TinhThanhPho, Module_GiaoDien_6_8_CaiDat_TyLeQuyDinhE29,
//       Module_GiaoDien_6_9_CaiDat_TyLeBanChiHuy, Module_GiaoDien_6_10_CaiDat_TyLeBaNhat, Module_GiaoDien_6_11_CaiDat_TyLeXetThiDuaNam,
//       Module_GiaoDien_7_3_CongCu_ChuyenGiaoDuLieu, Module_GiaoDien_7_4_CongCu_XuatTepPdf, Module_GiaoDienHopThongTin, Module_GiaoDienXanhLa,
//       Module_HopThoaiViTriSai, Module_HopThoaiXanhLa, Module_KeoThaExcel, Module_NapKetQuaTuDonVi, Module_Sidebar, Module_ThongBao
// 76. Hàm ThongBaoDaDoiCheDoXetThiDua được gọi ở 1 tệp: Form1_6_HeThong_TrangChu
// 77. Lớp ThongBaoHelper được dùng ở 1 tệp: Form1_5_HeThong_KhungChinh
// 78. Hàm ThongBaoHelper.KiemTraThuMucChuyenGiaoDesktop được gọi ở 1 tệp: Form1_5_HeThong_KhungChinh
// 79. Hàm ThongBaoThayDoiThoiGian được gọi ở 1 tệp: Form1_6_HeThong_TrangChu
// 80. Hàm ThongBaoThayDoiThoiGianFrom4 được gọi ở 1 tệp: Form1_6_HeThong_TrangChu
// 81. Hàm ThuDocNam được gọi ở 1 tệp: Form6_1_CaiDat_TrangChinh
// 82. Hàm ThuGonKhongBatBuoc được gọi ở 7 tệp: Form1_9_HeThong_NhatKy, Form3_2_ThiDua_CaNhan, Form3_4_ThiDua_CaNhanNamCu, Form3_5_ThiDua_TapTheNamCu,
//       Form3_12_ThiDua_XoaThongKeNangCao, Form4_2_KhenThuong_CaNhan, Module_KhoiTaoCSDL
// 83. Hàm TiepTucVe được gọi ở 7 tệp: Form1_5_HeThong_KhungChinh, Form3_1_ThiDua_Vo, Form4_1_KhenThuong_Vo, Form5_1_BaNhat_Vo, Form5_2_BaNhat_QuanLy,
//       Form7_3_CongCu_ChuyenGiaoDuLieu, Module_ChuyenGiaoDuLieu
// 84. Lớp TieuDeCot được dùng ở 25 tệp: Form1_6_HeThong_TrangChu, Form1_9_HeThong_NhatKy, Form2_2_PhanLoai_DanhSach, Form2_3_PhanLoai_NhapCBCS,
//       Form2_8_PhanLoai_PhanTichQuanSo, Form2_9_PhanLoai_TrungTen, Form2_10_PhanLoai_CBCSTrongDienQuanLy, Form3_2_ThiDua_CaNhan,
//       Form3_3_ThiDua_TapThe, Form3_4_ThiDua_CaNhanNamCu, Form3_5_ThiDua_TapTheNamCu, Form3_6_ThiDua_XemTapTheNamCu,
//       Form3_9_ThiDua_TinhPhanLoaiThang, Form3_10_ThiDua_XuatExcelTinhToan, Form4_2_KhenThuong_CaNhan, Form4_3_KhenThuong_TapThe,
//       Form4_4_KhenThuong_CaNhanNamCu, Form4_5_KhenThuong_TapTheNamCu, Form4_6_KhenThuong_ChiTiet, Form5_2_BaNhat_QuanLy, Form5_3_BaNhat_SoVang,
//       Form6_5_CaiDat_ChiHuyKyDuyet, Module_BaNhat, Module_KhenThuongCaNhanChung, Module_XuatNhapDuLieuThiDua
// 85. Hằng TieuDeCot.CapBac được dùng ở 9 tệp: Form2_2_PhanLoai_DanhSach, Form2_3_PhanLoai_NhapCBCS, Form2_9_PhanLoai_TrungTen,
//       Form2_10_PhanLoai_CBCSTrongDienQuanLy, Form4_2_KhenThuong_CaNhan, Form5_2_BaNhat_QuanLy, Form5_3_BaNhat_SoVang, Module_BaNhat,
//       Module_XuatNhapDuLieuThiDua
// 86. Hằng TieuDeCot.ChucVu được dùng ở 9 tệp: Form2_2_PhanLoai_DanhSach, Form2_3_PhanLoai_NhapCBCS, Form2_10_PhanLoai_CBCSTrongDienQuanLy,
//       Form4_2_KhenThuong_CaNhan, Form5_2_BaNhat_QuanLy, Form5_3_BaNhat_SoVang, Form6_5_CaiDat_ChiHuyKyDuyet, Module_BaNhat,
//       Module_XuatNhapDuLieuThiDua
// 87. Hằng TieuDeCot.DonVi được dùng ở 20 tệp: Form1_6_HeThong_TrangChu, Form2_2_PhanLoai_DanhSach, Form2_3_PhanLoai_NhapCBCS,
//       Form2_8_PhanLoai_PhanTichQuanSo, Form2_9_PhanLoai_TrungTen, Form2_10_PhanLoai_CBCSTrongDienQuanLy, Form3_2_ThiDua_CaNhan,
//       Form3_3_ThiDua_TapThe, Form3_4_ThiDua_CaNhanNamCu, Form3_5_ThiDua_TapTheNamCu, Form3_6_ThiDua_XemTapTheNamCu,
//       Form3_9_ThiDua_TinhPhanLoaiThang, Form3_10_ThiDua_XuatExcelTinhToan, Form4_2_KhenThuong_CaNhan, Form4_4_KhenThuong_CaNhanNamCu,
//       Form5_2_BaNhat_QuanLy, Form5_3_BaNhat_SoVang, Module_BaNhat, Module_KhenThuongCaNhanChung, Module_XuatNhapDuLieuThiDua
// 88. Hằng TieuDeCot.GhiChu được dùng ở 19 tệp: Form1_9_HeThong_NhatKy, Form2_2_PhanLoai_DanhSach, Form2_3_PhanLoai_NhapCBCS,
//       Form2_9_PhanLoai_TrungTen, Form2_10_PhanLoai_CBCSTrongDienQuanLy, Form3_2_ThiDua_CaNhan, Form3_4_ThiDua_CaNhanNamCu,
//       Form3_9_ThiDua_TinhPhanLoaiThang, Form3_10_ThiDua_XuatExcelTinhToan, Form4_2_KhenThuong_CaNhan, Form4_3_KhenThuong_TapThe,
//       Form4_4_KhenThuong_CaNhanNamCu, Form4_5_KhenThuong_TapTheNamCu, Form4_6_KhenThuong_ChiTiet, Form5_2_BaNhat_QuanLy, Form5_3_BaNhat_SoVang,
//       Module_BaNhat, Module_KhenThuongCaNhanChung, Module_XuatNhapDuLieuThiDua
// 89. Hằng TieuDeCot.HoVaTen được dùng ở 15 tệp: Form2_2_PhanLoai_DanhSach, Form2_3_PhanLoai_NhapCBCS, Form2_9_PhanLoai_TrungTen,
//       Form2_10_PhanLoai_CBCSTrongDienQuanLy, Form3_2_ThiDua_CaNhan, Form3_4_ThiDua_CaNhanNamCu, Form3_9_ThiDua_TinhPhanLoaiThang,
//       Form3_10_ThiDua_XuatExcelTinhToan, Form4_2_KhenThuong_CaNhan, Form4_4_KhenThuong_CaNhanNamCu, Form5_2_BaNhat_QuanLy, Form5_3_BaNhat_SoVang,
//       Module_BaNhat, Module_KhenThuongCaNhanChung, Module_XuatNhapDuLieuThiDua
// 90. Hằng TieuDeCot.NamSinh được dùng ở 9 tệp: Form2_2_PhanLoai_DanhSach, Form2_3_PhanLoai_NhapCBCS, Form2_9_PhanLoai_TrungTen,
//       Form2_10_PhanLoai_CBCSTrongDienQuanLy, Form4_2_KhenThuong_CaNhan, Form5_2_BaNhat_QuanLy, Form5_3_BaNhat_SoVang, Module_BaNhat,
//       Module_XuatNhapDuLieuThiDua
// 91. Hằng TieuDeCot.PhanLoai được dùng ở 7 tệp: Form2_2_PhanLoai_DanhSach, Form2_3_PhanLoai_NhapCBCS, Form2_10_PhanLoai_CBCSTrongDienQuanLy,
//       Form5_2_BaNhat_QuanLy, Form5_3_BaNhat_SoVang, Module_BaNhat, Module_XuatNhapDuLieuThiDua
// 92. Hằng TieuDeCot.QueQuan được dùng ở 8 tệp: Form2_2_PhanLoai_DanhSach, Form2_3_PhanLoai_NhapCBCS, Form2_10_PhanLoai_CBCSTrongDienQuanLy,
//       Form4_2_KhenThuong_CaNhan, Form5_2_BaNhat_QuanLy, Form5_3_BaNhat_SoVang, Module_BaNhat, Module_XuatNhapDuLieuThiDua
// 93. Hằng TieuDeCot.SoHieu được dùng ở 15 tệp: Form2_2_PhanLoai_DanhSach, Form2_3_PhanLoai_NhapCBCS, Form2_9_PhanLoai_TrungTen,
//       Form2_10_PhanLoai_CBCSTrongDienQuanLy, Form3_2_ThiDua_CaNhan, Form3_4_ThiDua_CaNhanNamCu, Form3_9_ThiDua_TinhPhanLoaiThang,
//       Form3_10_ThiDua_XuatExcelTinhToan, Form4_2_KhenThuong_CaNhan, Form4_4_KhenThuong_CaNhanNamCu, Form5_2_BaNhat_QuanLy, Form5_3_BaNhat_SoVang,
//       Module_BaNhat, Module_KhenThuongCaNhanChung, Module_XuatNhapDuLieuThiDua
// 94. Hằng TieuDeCot.VaoCAND được dùng ở 5 tệp: Form2_2_PhanLoai_DanhSach, Form2_3_PhanLoai_NhapCBCS, Form2_10_PhanLoai_CBCSTrongDienQuanLy,
//       Form5_2_BaNhat_QuanLy, Form5_3_BaNhat_SoVang
// 95. Hằng TieuDe_Loi được dùng ở 51 tệp: Form1_2_HeThong_DangKyTaiKhoan, Form1_3_HeThong_QuenMatKhau, Form1_5_HeThong_KhungChinh,
//       Form1_6_HeThong_TrangChu, Form1_8_HeThong_TaiKhoanDaDangKy, Form1_9_HeThong_NhatKy, Form2_2_PhanLoai_DanhSach, Form2_3_PhanLoai_NhapCBCS,
//       Form2_5_PhanLoai_LamMoiKetQua, Form2_6_PhanLoai_XuatSangThongKe, Form2_7_PhanLoai_KiemTraTyLe, Form2_10_PhanLoai_CBCSTrongDienQuanLy,
//       Form2_11_PhanLoai_TraCuuThiDuaGanDay, Form3_2_ThiDua_CaNhan, Form3_3_ThiDua_TapThe, Form3_4_ThiDua_CaNhanNamCu, Form3_5_ThiDua_TapTheNamCu,
//       Form3_6_ThiDua_XemTapTheNamCu, Form3_7_ThiDua_HoSoCBCS, Form3_8_ThiDua_KetQuaTuan, Form3_10_ThiDua_XuatExcelTinhToan,
//       Form3_11_ThiDua_XoaDuLieuThang, Form3_12_ThiDua_XoaThongKeNangCao, Form3_13_ThiDua_DongBoNamTruoc, Form3_14_ThiDua_QuanLyQuyetDinh,
//       Form4_1_KhenThuong_Vo, Form4_2_KhenThuong_CaNhan, Form4_3_KhenThuong_TapThe, Form4_5_KhenThuong_TapTheNamCu, Form4_6_KhenThuong_ChiTiet,
//       Form5_2_BaNhat_QuanLy, Form5_3_BaNhat_SoVang, Form6_1_CaiDat_TrangChinh, Form6_2_CaiDat_DanhSachDonVi, Form6_3_CaiDat_DonViTrucThuoc,
//       Form6_5_CaiDat_ChiHuyKyDuyet, Form6_6_CaiDat_TinhThanhPho, Form6_7_CaiDat_LichXet, Form6_8_CaiDat_TyLeQuyDinhE29,
//       Form6_9_CaiDat_TyLeBanChiHuy, Form6_11_CaiDat_TyLeXetThiDuaNam, Form6_12_CaiDat_BoQuaCanhBaoTyLe, Form6_14_CaiDat_GoCaiDat,
//       Form7_2_CongCu_CauHinhCSDL, Form7_4_CongCu_XuatTepPdf, Form7_5_CongCu_HuongDanPDF, Module_BaNhat, Module_SaoLuuKhoiPhucKhenThuong,
//       Module_TrangThaiHeThong, Module_XuatNhapDuLieuThiDua, Module_XuatPhanLoai
// 96. Hàm TonTaiBang được gọi ở 13 tệp: Form1_6_HeThong_TrangChu, Form4_2_KhenThuong_CaNhan, Module_BaNhat, Module_BoLoc, Module_ChiHuy,
//       Module_DongBo, Module_GiaoDien_6_8_CaiDat_TyLeQuyDinhE29, Module_HoTroLuuDataTheoNamCu, Module_KhenThuongCaNhanChung,
//       Module_SaoLuuKhoiPhucKhenThuong, Module_XuatBienBan, Module_XuatNhapDuLieuThiDua, Module_XuatTongHop
// 97. Hàm TuDongChuyenNamMoi được gọi ở 1 tệp: Form1_5_HeThong_KhungChinh
// 98. Hằng Tu_Dong_Chi được dùng ở 7 tệp: Form2_7_PhanLoai_KiemTraTyLe, Form3_7_ThiDua_HoSoCBCS, Form3_9_ThiDua_TinhPhanLoaiThang,
//       Form4_6_KhenThuong_ChiTiet, Form6_1_CaiDat_TrangChinh, Form6_5_CaiDat_ChiHuyKyDuyet, Module_BaNhat
// 99. Hằng Tu_dong_chi được dùng ở 24 tệp: Form1_3_HeThong_QuenMatKhau, Form1_6_HeThong_TrangChu, Form2_2_PhanLoai_DanhSach,
//       Form2_3_PhanLoai_NhapCBCS, Form2_8_PhanLoai_PhanTichQuanSo, Form2_9_PhanLoai_TrungTen, Form2_10_PhanLoai_CBCSTrongDienQuanLy,
//       Form3_2_ThiDua_CaNhan, Form3_4_ThiDua_CaNhanNamCu, Form3_7_ThiDua_HoSoCBCS, Form3_9_ThiDua_TinhPhanLoaiThang,
//       Form3_10_ThiDua_XuatExcelTinhToan, Form3_12_ThiDua_XoaThongKeNangCao, Form4_2_KhenThuong_CaNhan, Form4_4_KhenThuong_CaNhanNamCu,
//       Form5_2_BaNhat_QuanLy, Form5_3_BaNhat_SoVang, Module_BaNhat, Module_HoTroLuuDataTheoNamCu, Module_NapKetQuaTuDonVi, Module_TyLeBang2,
//       Module_XuatBienBan, Module_XuatPhanLoai, Module_XuatPhieu
// 100. Hằng XLDV_DVQT được dùng ở 6 tệp: Form1_6_HeThong_TrangChu, Form2_6_PhanLoai_XuatSangThongKe, Form3_3_ThiDua_TapThe,
//       Form3_6_ThiDua_XemTapTheNamCu, Module_ChiHuy, Module_ThiDuaTapThe
// 101. Hằng XLDV_DVTT được dùng ở 6 tệp: Form1_6_HeThong_TrangChu, Form2_6_PhanLoai_XuatSangThongKe, Form3_3_ThiDua_TapThe,
//       Form3_6_ThiDua_XemTapTheNamCu, Module_ChiHuy, Module_ThiDuaTapThe
// 102. Hằng XLDV_HTNV được dùng ở 6 tệp: Form1_6_HeThong_TrangChu, Form2_6_PhanLoai_XuatSangThongKe, Form3_3_ThiDua_TapThe,
//       Form3_6_ThiDua_XemTapTheNamCu, Module_ChiHuy, Module_ThiDuaTapThe
// 103. Hằng XLDV_KHONG_XET được dùng ở 2 tệp: Form2_6_PhanLoai_XuatSangThongKe, Form3_6_ThiDua_XemTapTheNamCu
// 104. Hằng XLDV_KHTNV được dùng ở 6 tệp: Form1_6_HeThong_TrangChu, Form2_6_PhanLoai_XuatSangThongKe, Form3_3_ThiDua_TapThe,
//       Form3_6_ThiDua_XemTapTheNamCu, Module_ChiHuy, Module_ThiDuaTapThe
// HẾT TÓM TẮT MODULE Module_HeThong
using Microsoft.Data.Sqlite;
using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
namespace PhanMemThiDua2026
{
    internal static class Module_HeThong
    {
        // 1. Dùng chung Font cho toàn hệ thống
        //TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026
        public const string TenFontHeThong = "Segoe UI";
        public const string Font_Times_New_Roman = "Times New Roman";
        public const string TT_DANG_CONG_TAC = "Đang công tác";
        public const string TT_CHUYEN_CONG_TAC = "Chuyển công tác";
        public const string Tu_Dong_Chi = "Đồng chí";
        public const string Tu_dong_chi = "đồng chí";
        public const string Goi_Y_Thao_Tac = "Gợi ý thao tác";
        public const string PL_CSTD = "CSTĐ";
        public const string PL_CSTT = "CSTT";
        public const string PL_HTNV = "HTNV";
        public const string PL_KHTNV = "KHTNV";
        public const string PL_KHONG_PL = "Không PL";
        public const string Loai_1 = "Loại 1";
        public const string Loai_2 = "Loại 2";
        public const string Loai_3 = "Loại 3";
        public const string Loai_4 = "Loại 4";
        // Tên cột thực tế trong SQLite
        public const string COL_LOAI_1 = "Loai_1";
        public const string COL_LOAI_2 = "Loai_2";
        public const string COL_LOAI_3 = "Loai_3";
        public const string COL_LOAI_4 = "Loai_4";
        public const string Tat_Ca = "Tất cả";
        //Nhóm xếp loại đơn vị
        public const string XLDV_DVQT = "ĐVQT";
        public const string XLDV_DVTT = "ĐVTT";
        public const string XLDV_HTNV = "HTNV";
        public const string XLDV_KHTNV = "KHTNV";
        public const string XLDV_KHONG_XET = "Không PL";
        public const string Nhap_Tim_Kiem = "Nhập tìm kiếm";
        public const string Sy_Quan = "Sỹ quan";
        public const string Ha_Sy_Quan = "Hạ sỹ quan";
        public const string Chien_Sy_Nghia_Vu = "Chiến sĩ nghĩa vụ";
        public const string Ngay_Thang_Nam = "dd/MM/yyyy";
        // ===== Hằng dùng chung (gom chuỗi lặp; const => IL giống hệt khi viết chuỗi trực tiếp) =====
        public const string TenFontHeThongDam = "Segoe UI Semibold";
        public const string TieuDe_Loi = "Lỗi";                                // Tiêu đề hộp thông báo lỗi
        public const string DinhDang_NgayGio = "dd-MM-yyyy HH:mm:ss";          // Hiển thị / nhật ký
        public const string DinhDang_NgayGio_Gach = "dd/MM/yyyy HH:mm:ss";
        // Định dạng thời gian GHI VÀO CSDL (đã mã hóa) - dữ liệu cũ đọc lại theo đúng mẫu này => KHÔNG ĐỔI GIÁ TRỊ
        public const string DinhDang_NgayGio_CSDL = "yyyy-MM-dd HH:mm:ss";
        /// <summary>
        /// Mẫu ngày giờ với dấu giờ "." / dấu ngày "-" "." : dữ liệu CŨ ghi trước khi Program.DatVanHoaOnDinh cố định "/" ":"
        /// trên máy đặt Regional khác (vd giờ "17.30.00"). Chỉ dùng để ĐỌC lại (TryParseExact + InvariantCulture), không dùng để ghi.
        /// </summary>
        public static readonly string[] DinhDang_NgayGio_CuDauKhac =
            { "yyyy-MM-dd HH.mm.ss", "dd-MM-yyyy HH.mm.ss", "dd/MM/yyyy HH.mm.ss", "dd.MM.yyyy HH:mm:ss", "dd.MM.yyyy HH.mm.ss" };
        public const string BoLoc_Excel = "Excel Workbook (*.xlsx)|*.xlsx";
        // Mã để Windows nhớ riêng thư mục xuất của từng nhóm chức năng (FileDialog.ClientGuid).
        // Giữ nguyên giá trị: đổi mã là mất thư mục đã nhớ. Hộp thoại dùng mã này KHÔNG gán InitialDirectory/SelectedPath.
        public static readonly Guid NhoThuMuc_ThiDuaCaNhan = new("e45ad569-4dbf-42a7-b850-1c51126b4eb0");
        public static readonly Guid NhoThuMuc_ThiDuaTapThe = new("2d9b979c-8d75-41de-8c31-764c444f56d5");
        public static readonly Guid NhoThuMuc_KhenThuongCaNhan = new("d2d4ea3a-a8ab-45fc-a57d-8cb8060e4251");
        public static readonly Guid NhoThuMuc_KhenThuongTapThe = new("fa81ee8a-645f-499b-bf1d-6e277f7d6c14");
        public static readonly Guid NhoThuMuc_BaNhat = new("fefdf9f2-a365-4f17-8010-d0f7b2b24c23");
        public static readonly Guid NhoThuMuc_NhatKy = new("6c6bad03-675f-481f-a587-450c4fa296ce");
        public static readonly Guid NhoThuMuc_TaiKhoan = new("b5bdfaff-0eda-46cd-a113-63c8bc700c27");
        public static readonly Guid NhoThuMuc_DanhSachCBCS = new("1ac8c00e-8a07-49ba-a4ff-150e0752c12a");
        public static readonly Guid NhoThuMuc_TraCuu = new("3c05b236-da27-4543-a0c3-4da213339297");
        public static readonly Guid NhoThuMuc_XemTruocKhiIn = new("c43bbd06-6df5-4fbc-8eae-9984901500a6");   // Xuất PDF từ trình xem trước khi in
        public static readonly Guid NhoThuMuc_LuuBanSaoPdf = new("eb0391a4-97b7-4c1a-8d51-2f7519eb98ff");   // "Lưu bản sao tài liệu" ở trình xem PDF (Form7_5)
        public static readonly Guid NhoThuMuc_QuyetDinhThiDua = new("8f0c2a6e-5b1d-4c7a-9e3b-6a4d1f2c7b90");
        public static readonly Guid NhoThuMuc_TinhThanhPho = new("3569dbd3-83c9-415c-b1dd-de1b0098d037");
        /// <summary>Tiêu đề cột hiển thị trên lưới / xuất Excel.
        /// ⚠ Tệp Excel xuất ra được nạp lại bằng cách dò đúng chữ tiêu đề (Module_NapKetQuaTuDonVi, Module_BaNhat) => KHÔNG ĐỔI GIÁ TRỊ.</summary>
        public static class TieuDeCot
        {
            public const string HoVaTen = "Họ và tên";
            public const string SoHieu = "Số hiệu";
            public const string NamSinh = "Năm sinh";
            public const string QueQuan = "Quê quán";
            public const string VaoCAND = "Vào CAND";
            public const string CapBac = "Cấp bậc";
            public const string ChucVu = "Chức vụ";
            public const string DonVi = "Đơn vị";
            public const string PhanLoai = "Phân loại";
            public const string GhiChu = "Ghi chú";
        }
        private const int ID_NAM_HE_THONG = 1;
        private static string DbPath => Module_DanduongGPS.DuongDanCSDL2;
        // Mảng có thêm "Tất cả" (Dành cho Form3_4_ThiDua_CaNhanNamCu - Bộ lọc tìm kiếm)
        public static readonly object[] DanhSach_PhanLoai_TatCa = {
            "Tất cả", PL_CSTD, PL_CSTT, PL_HTNV, PL_KHTNV, PL_KHONG_PL
        };
        /// <summary>Đường dẫn đầy đủ của Explorer: chỉ ghi "explorer.exe" thì Windows tìm trong thư mục phần mềm trước (có thể gặp tệp giả).</summary>
        internal static string DuongDanExplorer => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "explorer.exe");
        // WINDOWS SHELL API VÀ QUẢN LÝ GDI HANDLE
        [DllImport("shell32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern void SHChangeNotify(int wEventId, uint uFlags, IntPtr dwItem1, IntPtr dwItem2);
        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool DestroyIcon(IntPtr hIcon);
        // Lê Trung Kiên -  Yêu mèo cam 
        private const int SHCNE_ASSOCCHANGED = 0x08000000;
        private const uint SHCNF_IDLIST = 0x0000;
        /// <summary>
        /// Wrapper đóng gói lời gọi API Windows Explorer để dễ quản lý và bắt lỗi
        /// </summary>
        private static void LamMoiExplorer()
        {
            try
            {
                SHChangeNotify(SHCNE_ASSOCCHANGED, SHCNF_IDLIST, IntPtr.Zero, IntPtr.Zero);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[Lỗi Shell API]: {ex.Message}");
            }
        }
        // GÁN ICON TÙY BIẾN TỪ RESOURCES VÀO THƯ MỤC XUẤT FILE       
        public static void GanIconThuMuc(string folderPath)
        {
            if (string.IsNullOrWhiteSpace(folderPath) || !Directory.Exists(folderPath))
                return;
            IntPtr hIcon = IntPtr.Zero;
            try
            {
                string iconPath = Path.Combine(folderPath, "IconThuMuc.ico");
                string iniPath = Path.Combine(folderPath, "desktop.ini");
                // 1. Trích xuất file IconThuMuc.ico từ Resources
                if (!File.Exists(iconPath))
                {
                    object resObj = Properties.Resources.IconThuMuc;
                    if (resObj is Icon ico)
                    {
                        using var fs = new FileStream(iconPath, FileMode.Create, FileAccess.Write, FileShare.None);
                        ico.Save(fs);
                    }
                    else if (resObj is byte[] bytes)
                    {
                        File.WriteAllBytes(iconPath, bytes);
                    }
                    else if (resObj is Bitmap bmp)
                    {
                        // Kiểm soát vòng đời HICON chuẩn kỹ sư, tránh rò rỉ GDI
                        hIcon = bmp.GetHicon();
                        using var tempIcon = Icon.FromHandle(hIcon);
                        using var fs = new FileStream(iconPath, FileMode.Create, FileAccess.Write, FileShare.None);
                        tempIcon.Save(fs);
                    }
                    if (File.Exists(iconPath))
                        File.SetAttributes(iconPath, FileAttributes.Hidden | FileAttributes.System);
                }
                // 2. Tạo/ghi đè desktop.ini an toàn (Dùng ASCII để tránh xung đột Encoding Locale)
                if (File.Exists(iniPath))
                    File.SetAttributes(iniPath, FileAttributes.Normal);
                string iniContent = "[.ShellClassInfo]\r\n" +
                                    "IconResource=IconThuMuc.ico,0\r\n" +
                                    "[ViewState]\r\n" +
                                    "Mode=\r\n" +
                                    "Vid=\r\n" +
                                    "FolderType=Generic\r\n";
                File.WriteAllText(iniPath, iniContent, Encoding.ASCII);
                File.SetAttributes(iniPath, FileAttributes.Hidden | FileAttributes.System);
                // 3. Gán cờ ReadOnly cho thư mục để Windows tiến hành đọc desktop.ini
                var folderInfo = new DirectoryInfo(folderPath);
                folderInfo.Attributes |= FileAttributes.ReadOnly;
                // 4. Báo hiệu Explorer cập nhật giao diện
                LamMoiExplorer();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[Lỗi gán icon thư mục]: {ex.Message}");
            }
            finally
            {
                // Giải phóng dứt điểm handle native nếu có sử dụng
                if (hIcon != IntPtr.Zero)
                    DestroyIcon(hIcon);
            }
        }
        // BIỂU TƯỢNG WINDOWS CHO CÁC THƯ MỤC CỦA PHẦN MỀM (chỉ ở bản đã đóng gói)
        // "desktop.ini" phải nằm trong danh sách trắng của Module_KhoiTaoCSDL, nếu không chính sách tự dọn sẽ xóa mất.
        // Dùng mã tài nguyên (số âm) thay vì số thứ tự: mã giữ ổn định hơn giữa các bản Windows.
        public const string TEN_TEP_BIEU_TUONG_THU_MUC = "desktop.ini";
        private const int ICON_NGOI_SAO_VANG = -44;     // SHELL32.dll, số thứ tự 43
        private const int ICON_KHIEN_XANH = -275;       // SHELL32.dll, số thứ tự 166
        private const int ICON_TEP_THU_VIEN = -154;     // SHELL32.dll, số thứ tự 72: hình tệp thư viện .dll, để người tò mò bỏ qua
        private static readonly string[] ThuMucConDatabase =
        {
            "Bansaoluu", "CongCuQuanLyCSDL", "HuongDanSuDung", Module_TepKhoa.TEN_THU_MUC,
            "LuuTruThiDua_LichSu", Module_NhatKyNhaPhatTrien.TEN_THU_MUC
        };
        private static readonly string[] ThuMucConDatabaseBackup = { "CongCuQuanLyCSDL", "HuongDanSuDung", Module_TepKhoa.TEN_THU_MUC };
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool WritePrivateProfileString(string muc, string khoa, string? giaTri, string duongDanTep);
        [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
        private static extern uint ExtractIconEx(string tep, int maBieuTuong, IntPtr[] iconLon, IntPtr[]? iconNho, uint soLuong);
        private const string TIEN_TO_BIEU_TUONG = @"%SystemRoot%\System32\SHELL32.dll,";
        /// <summary>Gán biểu tượng cho các thư mục của phần mềm. Chỉ là trang trí: KHÔNG BAO GIỜ ném lỗi ra ngoài.</summary>
        public static void CapNhatBieuTuongThuMucPhanMem()
        {
            try
            {
                if (Module_KhoiTaoCSDL.LaMoiTruongPhatTrien()) return;
                bool coThayDoi = false;
                if (!LaThuMucCuaWindows(AppContext.BaseDirectory))
                    coThayDoi |= DatBieuTuongWindows(AppContext.BaseDirectory, ICON_NGOI_SAO_VANG);
                coThayDoi |= DatBieuTuongWindows(Module_DanduongGPS.ThuMucCoSoDuLieu, ICON_KHIEN_XANH);
                coThayDoi |= DatBieuTuongWindows(Module_DanduongGPS.ThuMucDatabaseBackup, ICON_TEP_THU_VIEN);
                // Thư mục con chưa được tạo thì bỏ qua, lần mở sau sẽ gán
                foreach (string ten in ThuMucConDatabase)
                    coThayDoi |= DatBieuTuongWindows(Path.Combine(Module_DanduongGPS.ThuMucCoSoDuLieu, ten), ICON_TEP_THU_VIEN);
                foreach (string ten in ThuMucConDatabaseBackup)
                    coThayDoi |= DatBieuTuongWindows(Path.Combine(Module_DanduongGPS.ThuMucDatabaseBackup, ten), ICON_TEP_THU_VIEN);
                // Chỉ làm mới Explorer khi thật sự có thay đổi (lần chạy đầu sau khi cài), tránh Desktop bị nháy mỗi lần mở
                if (coThayDoi) LamMoiExplorer();
            }
            catch (Exception ex)
            {
                GhiLoiBieuTuong("Không cập nhật được biểu tượng thư mục", ex.Message);
            }
        }
        /// <summary>Phần mềm bị đặt thẳng ở gốc ổ đĩa, Desktop, Documents, Downloads...: không đổi biểu tượng các nơi này.</summary>
        private static bool LaThuMucCuaWindows(string thuMuc)
        {
            static string Chuan(string? p) => (p ?? string.Empty).TrimEnd('\\', '/');
            string can = Chuan(thuMuc);
            if (can.Equals(Chuan(Path.GetPathRoot(thuMuc)), StringComparison.OrdinalIgnoreCase)) return true;
            string hoSo = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            string[] cacNoi =
            {
                hoSo, Path.Combine(hoSo, "Downloads"),
                Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),
                Environment.GetFolderPath(Environment.SpecialFolder.CommonDesktopDirectory),
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
                Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),
                Environment.GetFolderPath(Environment.SpecialFolder.Windows)
            };
            return cacNoi.Any(n => can.Equals(Chuan(n), StringComparison.OrdinalIgnoreCase));
        }
        /// <summary>
        /// Gán biểu tượng có sẵn trong SHELL32.dll cho thư mục. Đã đúng thì không ghi gì. Trả về true nếu cần làm mới Explorer.
        /// Windows không có biểu tượng đó, hoặc lỗi khi đang ghi => trả thư mục về biểu tượng mặc định.
        /// </summary>
        private static bool DatBieuTuongWindows(string thuMuc, int maBieuTuong)
        {
            bool daGhi = false;   // true ngay trước thao tác ghi đầu tiên
            try
            {
                var thongTin = new DirectoryInfo(thuMuc);
                if (!thongTin.Exists) return false;
                if (!CoBieuTuongHeThong(maBieuTuong))
                {
                    GhiLoiBieuTuong(thuMuc, $"Windows này không có biểu tượng {maBieuTuong}, dùng biểu tượng mặc định.");
                    return TraBieuTuongMacDinh(thuMuc);
                }
                string tepIni = Path.Combine(thuMuc, TEN_TEP_BIEU_TUONG_THU_MUC);
                string bieuTuong = TIEN_TO_BIEU_TUONG + maBieuTuong.ToString(CultureInfo.InvariantCulture);
                string dongBieuTuong = "IconResource=" + bieuTuong;
                if (!File.Exists(tepIni))
                {
                    daGhi = true;
                    File.WriteAllText(tepIni,
                        "[.ShellClassInfo]\r\n" + dongBieuTuong + "\r\n" +
                        "[ViewState]\r\nMode=\r\nVid=\r\nFolderType=Generic\r\n",
                        Encoding.ASCII);
                }
                // Chỉ so dòng biểu tượng: Explorer có thể tự thêm/sửa mục [ViewState] khi người dùng đổi kiểu xem
                else if (!File.ReadLines(tepIni).Any(d => d.Trim().Equals(dongBieuTuong, StringComparison.OrdinalIgnoreCase)))
                {
                    daGhi = true;
                    File.SetAttributes(tepIni, FileAttributes.Normal);   // tệp chỉ đọc không sửa được
                    // Chỉ thay đúng khóa biểu tượng, giữ nguyên mục khác (HuongDanSuDung có sẵn [LocalizedFileNames])
                    if (!WritePrivateProfileString(".ShellClassInfo", "IconResource", bieuTuong, tepIni))
                        throw new IOException($"Không ghi được '{tepIni}' (mã lỗi {Marshal.GetLastWin32Error()}).");
                }
                const FileAttributes anHeThong = FileAttributes.Hidden | FileAttributes.System;
                FileAttributes thuocTinh = File.GetAttributes(tepIni);
                if ((thuocTinh & anHeThong) != anHeThong)
                {
                    daGhi = true;
                    File.SetAttributes(tepIni, thuocTinh | anHeThong);
                }
                // Windows chỉ đọc desktop.ini khi thư mục có cờ Chỉ đọc (không ngăn việc ghi tệp bên trong)
                if ((thongTin.Attributes & FileAttributes.ReadOnly) == 0)
                {
                    daGhi = true;
                    thongTin.Attributes |= FileAttributes.ReadOnly;
                }
                return daGhi;
            }
            catch (Exception ex)
            {
                GhiLoiBieuTuong(thuMuc, ex.Message);
                // Lỗi khi CHƯA ghi gì (vd tệp đang bị khóa lúc đọc): giữ nguyên hiện trạng, lần mở sau kiểm tra lại.
                if (daGhi) TraBieuTuongMacDinh(thuMuc);
                return false;   // không làm mới Explorer: máy lỗi cố định sẽ bị nháy Desktop mỗi lần mở
            }
        }
        private static bool CoBieuTuongHeThong(int maBieuTuong)
        {
            var icon = new IntPtr[1];
            ExtractIconEx(Path.Combine(Environment.SystemDirectory, "SHELL32.dll"), maBieuTuong, icon, null, 1);
            if (icon[0] == IntPtr.Zero) return false;
            DestroyIcon(icon[0]);
            return true;
        }
        /// <summary>
        /// Đưa thư mục về biểu tượng mặc định của Windows. Chỉ gỡ phần do phần mềm đặt, mục khác trong desktop.ini giữ nguyên.
        /// Không ném lỗi. Trả về true nếu có thay đổi.
        /// </summary>
        private static bool TraBieuTuongMacDinh(string thuMuc)
        {
            bool coThayDoi = false;
            // 1. Gỡ cờ Chỉ đọc TRƯỚC: Windows bỏ qua desktop.ini ngay, kể cả khi bước 2 không sửa được tệp
            try
            {
                var thongTin = new DirectoryInfo(thuMuc);
                if (thongTin.Exists && (thongTin.Attributes & FileAttributes.ReadOnly) != 0)
                {
                    thongTin.Attributes &= ~FileAttributes.ReadOnly;
                    coThayDoi = true;
                }
            }
            catch (Exception ex) { GhiLoiBieuTuong(thuMuc, "Không gỡ được cờ Chỉ đọc: " + ex.Message); }
            // 2. Xóa desktop.ini do phần mềm tạo; tệp có nội dung khác thì chỉ gỡ khóa biểu tượng
            try
            {
                string tepIni = Path.Combine(thuMuc, TEN_TEP_BIEU_TUONG_THU_MUC);
                if (!File.Exists(tepIni)) return coThayDoi;
                string[] cacDong = File.ReadAllLines(tepIni).Select(d => d.Trim()).Where(d => d.Length > 0).ToArray();
                bool LaDongBieuTuong(string d) => d.StartsWith("IconResource=" + TIEN_TO_BIEU_TUONG, StringComparison.OrdinalIgnoreCase);
                if (cacDong.Length > 0 && !cacDong.Any(LaDongBieuTuong)) return coThayDoi;   // không phải phần mềm đặt
                string[] dongCuaMau = { "[.ShellClassInfo]", "[ViewState]", "Mode=", "Vid=", "FolderType=Generic" };
                File.SetAttributes(tepIni, FileAttributes.Normal);
                if (cacDong.All(d => LaDongBieuTuong(d) || dongCuaMau.Contains(d, StringComparer.OrdinalIgnoreCase)))
                    File.Delete(tepIni);
                else
                    WritePrivateProfileString(".ShellClassInfo", "IconResource", null, tepIni);   // giá trị null = xóa khóa
                coThayDoi = true;
            }
            catch (Exception ex) { GhiLoiBieuTuong(thuMuc, "Không gỡ được desktop.ini: " + ex.Message); }
            return coThayDoi;
        }
        // Ghi vào Database\NhatKyNhaPhatTrien\error-*.log để tra được trên máy người dùng (hàm ghi không bao giờ ném lỗi)
        private static void GhiLoiBieuTuong(string noi, string noiDung) =>
            Module_NhatKyNhaPhatTrien.GhiDong("error", $"Biểu tượng thư mục | {noi} | {noiDung}");
        // ============================ NĂM HỆ THỐNG ("Năm hiện tại" ở Cài đặt > tab 1) ============================
        // Nguồn duy nhất: csdl2, bảng NamHeThong (ID = 1). Đồng hồ máy chỉ là phương án dự phòng và phải qua NamDuPhong():
        // máy cũ hết pin CMOS thường tự nhảy về năm cũ.
        public const int NAM_NHO_NHAT = 2000;
        public const int NAM_LON_NHAT = 2100;
        private const long HAN_BO_DEM_NAM_MS = 5000;   // khôi phục / chuyển giao CSDL ghi đè tệp cùng đường dẫn vẫn tự nhận
        private const int CHO_DOC_NAM_GIAY = 3;        // hàm chạy trên luồng giao diện: không chờ CSDL bận tới 30 giây
        private static volatile Tuple<string, int, long>? _boDemNam;   // (đường dẫn csdl2, năm, lúc đọc)
        private static readonly int _namPhatHanh =
            DateTime.TryParseExact(Module_PhienBan.NgayThangNamHeThong, "dd/MM/yyyy", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out DateTime ngayPhatHanh) ? ngayPhatHanh.Year : 2026;

        public static bool LaNamHopLe(int nam) => nam >= NAM_NHO_NHAT && nam <= NAM_LON_NHAT;

        /// <summary>Đọc 1 năm từ giá trị CSDL / ô nhập. false nếu trống, không phải số hoặc ngoài khoảng hợp lệ.</summary>
        public static bool ThuDocNam(object? giaTri, out int nam) =>
            int.TryParse(Convert.ToString(giaTri, CultureInfo.InvariantCulture)?.Trim(), NumberStyles.None,
                CultureInfo.InvariantCulture, out nam) && LaNamHopLe(nam);

        /// <summary>Phần mềm không thể chạy trước năm nó được phát hành: đồng hồ máy lùi / vượt khoảng => lấy năm phát hành.</summary>
        internal static int ChonNamDuPhong(int namMay, int namPhatHanh) =>
            LaNamHopLe(namMay) && namMay >= namPhatHanh ? namMay : namPhatHanh;

        /// <summary>Năm dùng khi CSDL chưa có / không đọc được năm hệ thống.</summary>
        public static int NamDuPhong() => ChonNamDuPhong(DateTime.Now.Year, _namPhatHanh);

        /// <summary>
        /// Năm đi kèm "tháng hôm nay" (tiêu đề, tên tệp lấy theo ngày xuất): theo đồng hồ máy; đồng hồ sai rõ ràng
        /// (trước năm phát hành) thì theo năm hệ thống người dùng đã cài.
        /// </summary>
        public static int NamCuaHomNay()
        {
            int namMay = DateTime.Now.Year;
            return LaNamHopLe(namMay) && namMay >= _namPhatHanh ? namMay : LayNamHeThong();
        }

        // 1. Lấy năm hệ thống
        /// <summary>
        /// Năm hệ thống (bộ đệm 5 giây, an toàn đa luồng, không bao giờ ném lỗi). Đọc lỗi (CSDL đang bận, đang khôi phục)
        /// thì giữ năm đúng đọc được gần nhất; chưa từng đọc được thì dùng <see cref="NamDuPhong"/>.
        /// </summary>
        public static int LayNamHeThong()
        {
            string duongDan = DbPath ?? string.Empty;
            long luc = Environment.TickCount64;
            var boDem = _boDemNam;
            bool cungCsdl = boDem != null && string.Equals(boDem.Item1, duongDan, StringComparison.OrdinalIgnoreCase);
            if (cungCsdl && luc - boDem!.Item3 < HAN_BO_DEM_NAM_MS) return boDem.Item2;
            int nam = DocNamTuCSDL(duongDan) ?? (cungCsdl ? boDem!.Item2 : NamDuPhong());
            // Nhớ cả giá trị dự phòng: CSDL đang khóa thì không bắt giao diện chờ lại ở mỗi lần gọi
            _boDemNam = Tuple.Create(duongDan, nam, Environment.TickCount64);
            return nam;
        }

        /// <summary>null nếu thiếu tệp / bảng / dòng, giá trị không hợp lệ hoặc không mở được CSDL.</summary>
        internal static int? DocNamTuCSDL(string duongDan)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(duongDan) || !File.Exists(duongDan)) return null;
                using var conn = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(duongDan, khongTaoMoi: true, thoiGianCho: CHO_DOC_NAM_GIAY));
                conn.Open();
                using var cmd = conn.CreateCommand();
                cmd.CommandText = "SELECT NAM FROM NamHeThong WHERE ID = @id LIMIT 1;";
                cmd.Parameters.AddWithValue("@id", ID_NAM_HE_THONG);
                return ThuDocNam(cmd.ExecuteScalar(), out int nam) ? nam : null;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[Lỗi CSDL - LayNamHeThong]: {ex.Message}");
                return null;
            }
        }

        /// <summary>Tạo bảng NamHeThong và dòng ID = 1 nếu chưa có (không đè giá trị đã cài).</summary>
        public static void DamBaoBangNamHeThong(SqliteConnection conn, SqliteTransaction? tran = null)
        {
            using var cmd = conn.CreateCommand();
            cmd.Transaction = tran;
            cmd.CommandText = "CREATE TABLE IF NOT EXISTS NamHeThong(ID INTEGER PRIMARY KEY, NAM INTEGER);" +
                              "INSERT OR IGNORE INTO NamHeThong (ID, NAM) VALUES (@id, @nam);";
            cmd.Parameters.AddWithValue("@id", ID_NAM_HE_THONG);
            cmd.Parameters.AddWithValue("@nam", NamDuPhong());
            cmd.ExecuteNonQuery();
        }

        /// <summary>Ghi năm hệ thống (thiếu bảng / dòng thì tạo). Sau khi commit gọi <see cref="NhoNamHeThongVuaLuu"/>.</summary>
        public static void GhiNamHeThong(SqliteConnection conn, SqliteTransaction? tran, int nam)
        {
            if (!LaNamHopLe(nam)) throw new ArgumentOutOfRangeException(nameof(nam), nam, "Năm hệ thống không hợp lệ.");
            DamBaoBangNamHeThong(conn, tran);
            using var cmd = conn.CreateCommand();
            cmd.Transaction = tran;
            cmd.CommandText = "UPDATE NamHeThong SET NAM = @nam WHERE ID = @id;";
            cmd.Parameters.AddWithValue("@id", ID_NAM_HE_THONG);
            cmd.Parameters.AddWithValue("@nam", nam);
            cmd.ExecuteNonQuery();
        }

        /// <summary>Đưa năm vừa ghi (đã commit) vào bộ đệm: mọi nơi gọi LayNamHeThong thấy giá trị mới ngay.</summary>
        public static void NhoNamHeThongVuaLuu(int nam) =>
            _boDemNam = Tuple.Create(DbPath ?? string.Empty, nam, Environment.TickCount64);

        // ---- Tự chuyển "Năm hiện tại" khi sang năm mới ----
        // Bảng NamHeThong_TuDong nhớ năm (theo đồng hồ máy) đã xét, nên mỗi năm mới chỉ chuyển 1 lần:
        // người dùng chỉnh lại năm trong Cài đặt thì phần mềm không tự đè nữa.
        private const int NAM_CACH_TOI_DA = 2;   // lệch xa hơn: nhiều khả năng đồng hồ máy sai
        private static Tuple<int, int>? _namVuaTuChuyen;   // (năm cũ, năm mới) chờ báo sau đăng nhập

        /// <summary>Năm cần chuyển sang; null = giữ nguyên.</summary>
        internal static int? TinhNamTuChuyen(int namDangCai, int namDaXet, int namMay) =>
            LaNamHopLe(namMay) && namMay >= _namPhatHanh && namMay > namDaXet && namMay > namDangCai
            && namMay - namDangCai <= NAM_CACH_TOI_DA ? namMay : null;

        /// <summary>Gọi khi khởi động (luồng nền), trước lần đọc năm đầu tiên của trang chính. Không ném lỗi.</summary>
        public static void TuDongChuyenNamMoi()
        {
            try
            {
                string duongDan = DbPath ?? string.Empty;
                if (DocNamTuCSDL(duongDan) is not int namCu) return;
                int namMay = DateTime.Now.Year;
                if (!LaNamHopLe(namMay) || namMay < _namPhatHanh) return;

                using var conn = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(duongDan, khongTaoMoi: true, thoiGianCho: CHO_DOC_NAM_GIAY));
                conn.Open();
                using var tran = conn.BeginTransaction();
                using var cmd = conn.CreateCommand();
                cmd.Transaction = tran;
                cmd.CommandText = "CREATE TABLE IF NOT EXISTS NamHeThong_TuDong(ID INTEGER PRIMARY KEY, NamDaXet INTEGER);" +
                                  "SELECT NamDaXet FROM NamHeThong_TuDong WHERE ID = 1;";
                // Chưa từng xét (bản trước chưa có tính năng): coi như đã xét tới năm đang cài
                int namDaXet = ThuDocNam(cmd.ExecuteScalar(), out int n) ? n : namCu;
                int? namMoi = TinhNamTuChuyen(namCu, namDaXet, namMay);
                if (namMoi is int moi) GhiNamHeThong(conn, tran, moi);
                cmd.CommandText = "INSERT OR REPLACE INTO NamHeThong_TuDong (ID, NamDaXet) VALUES (1, @n);";
                cmd.Parameters.AddWithValue("@n", Math.Max(namDaXet, namMay));
                cmd.ExecuteNonQuery();
                tran.Commit();
                if (namMoi is not int daChuyen) return;
                NhoNamHeThongVuaLuu(daChuyen);
                _namVuaTuChuyen = Tuple.Create(namCu, daChuyen);
                Module_LoiTatDesktop.CapNhatNgam();
            }
            catch (Exception ex) { Debug.WriteLine("[TuDongChuyenNamMoi] " + ex.Message); }
        }

        /// <summary>Báo 1 lần (trên luồng giao diện) nếu lúc khởi động vừa tự chuyển năm.</summary>
        public static async Task BaoNamVuaTuChuyenAsync(Form1_5_HeThong_KhungChinh form)
        {
            if (Interlocked.Exchange(ref _namVuaTuChuyen, null) is not { } doi) return;
            for (int i = 0; i < 100; i++)
            {
                await Task.Delay(200);
                if (form.IsDisposed) return;
                if (form.Visible && !form.DangAnChoHien) break;
            }
            if (form.IsDisposed || !form.Visible) return;
            Module_NhatKy.GhiNhatKy(Module_TaiKhoan.TenTaiKhoan_RAM, "Tự động chuyển năm hệ thống", $"{doi.Item1} -> {doi.Item2}");
            Module_HopThoaiXanhLa.Hien(form, "Thông báo", "Chào năm mới " + doi.Item2, "Phần mềm đã tự cập nhật \"Năm hiện tại\"",
                $"\"Năm hiện tại\" đã được chuyển từ {doi.Item1} sang {doi.Item2} theo ngày giờ của máy.\n\n" +
                $"Nếu bạn còn đang tổng kết, lưu trữ dữ liệu của năm {doi.Item1}, hãy vào Cài đặt chọn lại {doi.Item1} và bấm lưu. " +
                "Phần mềm sẽ giữ đúng năm bạn đã chọn, không tự đổi lại.");
        }

        /// <summary>
        /// ============================ QUẢN LÝ TÊN ĐƠN VỊ HIỆN TẠI =========================
        /// </summary>
        public static string TenDonViHienTai { get; private set; } = string.Empty;
        public static event Action? SuKienThayDoiTenDonVi;
        public static string LayTenDonViChuan(bool lamMoiTuCSDL = false)
        {
            // Nếu đã có trong RAM và không yêu cầu đọc lại từ CSDL -> Trả về luôn
            if (!lamMoiTuCSDL && !string.IsNullOrEmpty(TenDonViHienTai))
                return TenDonViHienTai;
            string dbPath = Module_DanduongGPS.DuongDanCSDL2;
            if (string.IsNullOrWhiteSpace(dbPath) || !File.Exists(dbPath))
                return string.Empty;
            string tenMoi = string.Empty;
            try
            {
                using var cn = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(dbPath, chiDoc: true));
                cn.Open();
                using var cmd = cn.CreateCommand();
                cmd.CommandText = "SELECT TenTieuDoan FROM ThongTin ORDER BY ID ASC LIMIT 1";
                var result = cmd.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                {
                    string rawText = result.ToString()!;
                    string? tenDonViGiaiMa;
                    try { tenDonViGiaiMa = Module_BaoMatAES.GiaiMa(rawText); }
                    catch { tenDonViGiaiMa = rawText; }
                    // Chuẩn hóa: "TIỂU ĐOÀN 2" -> "Tiểu đoàn 2"
                    var vi = new CultureInfo("vi-VN");
                    string lower = (tenDonViGiaiMa ?? string.Empty).Trim().ToLower(vi);
                    if (lower.Length > 0)
                        tenMoi = char.ToUpper(lower[0], vi) + lower.Substring(1);
                }
            }
            catch
            {
                // CSDL bận / đang khôi phục: giữ tên đang có, lần gọi sau đọc lại
                return TenDonViHienTai;
            }
            // Không đổi: không báo (trước đây mỗi lần Lưu đều bắn sự kiện, form nghe vẽ lại thừa)
            if (string.Equals(TenDonViHienTai, tenMoi, StringComparison.Ordinal))
                return tenMoi;
            // Kể cả khi tên bị xóa trống: bộ đệm về rỗng (trước đây giữ tên cũ tới lần mở phần mềm sau)
            TenDonViHienTai = tenMoi;
            SuKienThayDoiTenDonVi?.Invoke();
            return tenMoi;
        }
        //============= Ánh xạ tên phân loại chuẩn sang tên cột SQLite =================
        // QUẢN LÝ BẢNG CheDo_XetThiDuaNam_CBCS ("Tháng" / "Năm")
        // 1. Cache lưu giá trị trong RAM để truy vấn siêu nhanh
        private static string _cheDoXetThiDuaNamCache = string.Empty;
        /// <summary>
        /// Sự kiện phát ra toàn hệ thống khi Chế độ xét thi đua bị thay đổi.
        /// Tất cả các Form đang mở có thể đăng ký sự kiện này để tự động cập nhật lại UI.
        /// </summary>
        public static event Action? SuKienThayDoiCheDoXetThiDua;
        /// <summary>
        /// HÀM 1: Đọc giá trị từ CSDL2 (ID = 1, cột ChoPhepCheDoXetThiDuaNam).
        /// Trả về "Năm" hoặc "Tháng" (văn bản thuần không mã hóa).
        /// </summary>
        /// <param name="lamMoiTuCSDL">True: Buộc đọc lại từ CSDL2; False: Lấy từ RAM Cache</param>
        public static string LayCheDoXetThiDuaNam(bool lamMoiTuCSDL = false)
        {
            // Tân binh chỉ xét theo tuần/tháng: không để cờ "Năm" của CBCS (vẫn lưu trong CSDL) áp sang
            if (Module_TaiKhoan.LaPhienBanTanBinh()) return "Tháng";
            if (!lamMoiTuCSDL && !string.IsNullOrEmpty(_cheDoXetThiDuaNamCache))
                return _cheDoXetThiDuaNamCache;
            string dbPath = Module_DanduongGPS.DuongDanCSDL2;
            if (string.IsNullOrWhiteSpace(dbPath) || !File.Exists(dbPath))
            {
                _cheDoXetThiDuaNamCache = "Tháng";
                return _cheDoXetThiDuaNamCache;
            }
            try
            {
                using var conn = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(dbPath));
                conn.Open();
                using var cmd = conn.CreateCommand();
                cmd.CommandText = $"SELECT ChoPhepCheDoXetThiDuaNam FROM {Module_CheDoDoiTuong.CBCS_CheDoXetNam} WHERE ID = 1 LIMIT 1;";
                object? result = cmd.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                {
                    string val = result.ToString()?.Trim() ?? "";
                    if (val.Equals("Năm", StringComparison.OrdinalIgnoreCase))
                        _cheDoXetThiDuaNamCache = "Năm";
                    else
                        _cheDoXetThiDuaNamCache = "Tháng";
                }
                else
                {
                    _cheDoXetThiDuaNamCache = "Tháng";
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[Lỗi CSDL - LayCheDoXetThiDuaNam]: {ex.Message}");
                _cheDoXetThiDuaNamCache = "Tháng";
            }
            return _cheDoXetThiDuaNamCache;
        }
        /// <summary>
        /// HÀM 2: Kiểm tra nhanh xem hệ thống có đang ở Chế độ xét thi đua "Năm" hay không.
        /// </summary>
        public static bool IsCheDoXetThiDuaNam(bool lamMoiTuCSDL = false)
        {
            return LayCheDoXetThiDuaNam(lamMoiTuCSDL).Equals("Năm", StringComparison.OrdinalIgnoreCase);
        }
        /// <summary>
        /// HÀM 3: Dành cho Form1_6_HeThong_TrangChu (hoặc Form Cấu hình) gọi khi người dùng bấm LƯU.
        /// Ghi trực tiếp text thuần "Năm" hoặc "Tháng" vào ID = 1, cập nhật Cache và phát Event toàn hệ thống.
        /// </summary>
        /// <param name="giaTri">Truyền vào "Năm" hoặc "Tháng"</param>
        public static bool LuuCheDoXetThiDuaNam(string giaTri)
        {
            string dbPath = Module_DanduongGPS.DuongDanCSDL2;
            if (string.IsNullOrWhiteSpace(dbPath) || !File.Exists(dbPath))
                return false;
            // Chuẩn hóa chuỗi lưu trữ
            string valToSave = giaTri?.Trim().Equals("Năm", StringComparison.OrdinalIgnoreCase) == true ? "Năm" : "Tháng";
            try
            {
                using var conn = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(dbPath));
                conn.Open();
                // 1. Tạo bảng nếu chưa tồn tại
                using (var cmdCreateTable = conn.CreateCommand())
                {
                    cmdCreateTable.CommandText = $@"
                        CREATE TABLE IF NOT EXISTS {Module_CheDoDoiTuong.CBCS_CheDoXetNam} (
                            ID INTEGER NOT NULL PRIMARY KEY,
                            ChoPhepCheDoXetThiDuaNam TEXT
                        );";
                    cmdCreateTable.ExecuteNonQuery();
                }
                // 2. Ghi đè/Chèn dữ liệu text thuần tại ID = 1
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = $@"
                        INSERT OR REPLACE INTO {Module_CheDoDoiTuong.CBCS_CheDoXetNam} (ID, ChoPhepCheDoXetThiDuaNam)
                        VALUES (1, @val);";
                    cmd.Parameters.AddWithValue("@val", valToSave);
                    cmd.ExecuteNonQuery();
                }
                // 3. Cập nhật lại RAM Cache ngay lập tức
                bool daDoi = !string.Equals(_cheDoXetThiDuaNamCache, valToSave, StringComparison.Ordinal);
                _cheDoXetThiDuaNamCache = valToSave;
                // 4. Chỉ báo khi giá trị thật sự đổi: báo thừa => Form2_2_PhanLoai_DanhSach nạp lại toàn bộ danh sách
                if (daDoi) SuKienThayDoiCheDoXetThiDua?.Invoke();
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[Lỗi CSDL - LuuCheDoXetThiDuaNam]: {ex.Message}");
                return false;
            }
        }
        /// <summary>
        /// HÀM 4: Kiểm tra xem có kích hoạt chế độ Ánh xạ hay không.
        /// Điều kiện: Không phải phiên bản "Tân binh" (tức phiên bản CBCS) VÀ Chế độ = "Năm".
        /// </summary>
        public static bool IsKichHoatAnhXa(bool lamMoiTuCSDL = false)
        {
            bool laTanBinh = Module_TaiKhoan.LayPhienBanPhanMem().LaCheDoTanBinh();
            bool isCBCS = !laTanBinh;
            return isCBCS && IsCheDoXetThiDuaNam(lamMoiTuCSDL);
        }
        public static async Task<bool> LuuCheDoXetThiDuaNamAsync(string giaTri, SqliteConnection? conn = null, SqliteTransaction? tran = null)
        {
            string valToSave = giaTri?.Trim().Equals("Năm", StringComparison.OrdinalIgnoreCase) == true ? "Năm" : "Tháng";
            try
            {
                bool isExternalConn = conn != null;
                try
                {
                    if (!isExternalConn)
                    {
                        string dbPath = Module_DanduongGPS.DuongDanCSDL2;
                        if (string.IsNullOrWhiteSpace(dbPath) || !File.Exists(dbPath)) return false;
                        conn = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(dbPath));
                        await conn.OpenAsync();
                    }
                    using (var cmd = conn!.CreateCommand())
                    {
                        if (tran != null) cmd.Transaction = tran;
                        cmd.CommandText = $@"
                INSERT OR REPLACE INTO {Module_CheDoDoiTuong.CBCS_CheDoXetNam} (ID, ChoPhepCheDoXetThiDuaNam)
                VALUES (1, @val);";
                        cmd.Parameters.AddWithValue("@val", valToSave);
                        await cmd.ExecuteNonQueryAsync();
                    }
                }
                finally
                {
                    // Lỗi khi mở/ghi (vd. CSDL đang khóa) vẫn đóng kết nối tự mở; kết nối nơi gọi truyền vào thì không đụng
                    if (!isExternalConn) conn?.Dispose();
                }
                // Ghi trong giao dịch của nơi gọi (CHƯA commit): không đụng bộ đệm, không báo. Form khác nghe sự kiện mà đọc
                // CSDL lúc này vẫn thấy giá trị CŨ; giao dịch bị hủy thì bộ đệm sai. Nơi gọi commit xong tự đọc lại + báo.
                if (tran != null) return true;
                bool daDoi = !string.Equals(_cheDoXetThiDuaNamCache, valToSave, StringComparison.Ordinal);
                _cheDoXetThiDuaNamCache = valToSave;
                if (daDoi) SuKienThayDoiCheDoXetThiDua?.Invoke();
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[Lỗi CSDL - LuuCheDoXetThiDuaNamAsync]: {ex.Message}");
                return false;
            }
        }
        /// <summary>
        /// Sự kiện phát ra toàn hệ thống khi Tháng/Năm hoặc Thông tin cấu hình bị thay đổi
        /// </summary>
        public static event Action? SuKienThayDoiThoiGianHeThong;
        /// <summary>
        /// Hàm phát thông báo làm mới thời gian hệ thống và xóa Cache dữ liệu chung
        /// </summary>
        public static void ThongBaoThayDoiThoiGian()
        {
            // 1. Xóa Cache dữ liệu cũ nếu ứng dụng có dùng Module_DataCache
            // Module_DataCache.Clear(); // Bỏ comment nếu project bạn có Module_DataCache.Clear() hoặc Module_DataCache.IsLoaded = false;
            // 2. Bắn sự kiện cho các Form đang mở (Form2_2_PhanLoai_DanhSach, FormMain,...) reload
            SuKienThayDoiThoiGianHeThong?.Invoke();
        }
        /// <summary>Báo chế độ xét thi đua (Tháng/Năm) vừa đổi. Gọi SAU khi giao dịch ghi đã commit.</summary>
        public static void ThongBaoDaDoiCheDoXetThiDua() => SuKienThayDoiCheDoXetThiDua?.Invoke();
        /// <summary>
        /// Mở Form dạng tự do (Modeless) CHỐNG TRÙNG LẶP.
        /// Nếu RAM đã có Form -> Kéo lên trên cùng. Chưa có -> Mở mới.
        /// Dành cho Dashboard lớn, Bảng dữ liệu dài cần theo dõi liên tục.
        /// </summary>
        public static void MoHoacDuaLenTruoc<T>(Form? parent = null) where T : Form, new()
        {
            if (parent != null && !parent.IsDisposed && parent.InvokeRequired)
            {
                parent.Invoke(new Action(() => MoHoacDuaLenTruoc<T>(parent)));
                return;
            }
            // 1. Quét RAM xem Form đã mở chưa (chụp snapshot để không lỗi nếu danh sách đổi giữa chừng)
            foreach (Form frm in Application.OpenForms.Cast<Form>().ToArray())
            {
                if (frm is T && !frm.IsDisposed)
                {
                    try
                    {
                        if (!frm.Visible) frm.Show();   // form đang bị Hide() thì hiện lại
                        if (frm.WindowState == FormWindowState.Minimized)
                        {
                            frm.WindowState = FormWindowState.Normal;
                        }
                        frm.BringToFront();
                        frm.Activate();   // Activate đã bao gồm focus, bỏ Focus() thừa
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine("[MoHoacDuaLenTruoc] " + ex.Message);
                    }
                    return; // Đã tìm thấy thì thoát hàm ngay, KHÔNG tạo mới.
                }
            }
            // 2. Quét hết RAM không thấy -> Khởi tạo mới 1 lần duy nhất
            T? newForm = null;
            try
            {
                newForm = new T();
                newForm.StartPosition = FormStartPosition.CenterScreen;
                if (parent != null && !parent.IsDisposed)
                {
                    newForm.Show(parent);
                }
                else
                {
                    newForm.Show();
                }
            }
            catch (Exception ex)
            {
                newForm?.Dispose();   // tạo dở dang thì giải phóng luôn, không để rò handle
                MessageBox.Show(
                    "Không thể khởi tạo giao diện.\nChi tiết: " + ex.Message,
                    "Lỗi hệ thống",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        // Sự kiện báo hiệu toàn hệ thống khi có thay đổi dữ liệu
        public static event EventHandler? OnThoiGianChanged;
        public static void ThongBaoThayDoiThoiGianFrom4()
        {
            OnThoiGianChanged?.Invoke(null, EventArgs.Empty);
        }
        /// Đọc thông tin Chế độ, Tháng, Năm từ CSDL2
        public static async Task<(string cheDo, string thang, string nam)> LayThongTinThoiGianAsync(string csdlPath)
        {
            string cheDo = "Tháng";
            string thang = "";
            // 1. Năm hệ thống (đã kiểm tra hợp lệ, có dự phòng)
            string nam = (DocNamTuCSDL(csdlPath) ?? NamDuPhong()).ToString(CultureInfo.InvariantCulture);
            using (var conn = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(csdlPath)))
            {
                await conn.OpenAsync();
                // 2. Đọc Chế độ xét thi đua (Bảng CheDo_XetThiDuaNam_CBCS - Không mã hóa)
                using (var cmdCheDo = new SqliteCommand($"SELECT ChoPhepCheDoXetThiDuaNam FROM {Module_CheDoDoiTuong.CBCS_CheDoXetNam} WHERE ID = 1", conn))
                {
                    var valCheDo = await cmdCheDo.ExecuteScalarAsync();
                    if (valCheDo != null && valCheDo != DBNull.Value)
                    {
                        cheDo = valCheDo.ToString() ?? "Tháng";
                    }
                }
                // 3. Nếu là chế độ "Tháng" -> Đọc & Giải mã Tháng từ Bảng ThongTin (Có mã hóa AES)
                if (cheDo.Equals("Tháng", StringComparison.OrdinalIgnoreCase))
                {
                    using (var cmdThang = new SqliteCommand("SELECT Thang FROM ThongTin WHERE ID = 1", conn))
                    {
                        var valThang = await cmdThang.ExecuteScalarAsync();
                        if (valThang != null && valThang != DBNull.Value)
                        {
                            string thangMaHoa = valThang.ToString() ?? "";
                            // GIẢI MÃ AES
                            thang = Module_BaoMatAES.GiaiMa(thangMaHoa);
                        }
                    }
                }
            }
            return (cheDo, thang, nam);
        }
        public static void BocBoTronGiaoDien(Control c, int radius = 12)
        {
            var parent = c.Parent;
            if (parent == null) return;
            var host = new RoundedPanel
            {
                Radius = radius,
                Bounds = c.Bounds,
                Anchor = c.Anchor,
                Dock = c.Dock,
                Margin = c.Margin,
                TabIndex = c.TabIndex
            };
            int idx = parent.Controls.GetChildIndex(c);
            parent.SuspendLayout();
            parent.Controls.Remove(c);
            // Bỏ viền vuông của control gốc
            if (c is RichTextBox rtb) rtb.BorderStyle = BorderStyle.None;
            if (c is ListBox lb) lb.BorderStyle = BorderStyle.None;
            c.BackColor = host.FillColor;
            c.Dock = DockStyle.Fill;
            host.Controls.Add(c);
            parent.Controls.Add(host);
            parent.Controls.SetChildIndex(host, idx);
            parent.ResumeLayout();
        }
        ///Lắng nghe và phát hiện thư mục Database-PhanMemThiDua2026 ngoài Desktop
        ///
        /// 
        public static partial class ThongBaoHelper   // đổi tên theo class hiện tại của bạn
        {
            private static void HienThiThongBaoGocDuoiPhai(Form1_5_HeThong_KhungChinh formCha)
            {
                var popup = new ThongBaoPopup(
                    "Phát hiện dữ liệu chuyển giao",
                    "Phát hiện thư mục dữ liệu \"Database-PhanMemThiDua2026\" trên Desktop. Bạn có muốn nạp dữ liệu này vào hệ thống ngay không?",
                    formCha.DeviceDpi / 96f);
                // Căn sát góc dưới bên phải của màn hình đang chứa form cha
                popup.DatViTriGocDuoiPhai(Screen.FromControl(formCha).WorkingArea, 16);
                popup.NapNgay += (s, e) =>
                {
                    popup.Close();
                    formCha.OpenChildForm<Form6_1_CaiDat_TrangChinh>("Trang Cài đặt");
                    formCha.OpenChildForm<Form7_3_CongCu_ChuyenGiaoDuLieu>("Trang Chuyển giao dữ liệu");
                };
                popup.Show(formCha);
            }
            // ===================== Helper bo góc =====================
            private static GraphicsPath RoundedRect(Rectangle r, int radius) => Module_HinhVe.BoGocBanKinh(r, radius);
            // ===================== Nút bo tròn =====================
            private class RoundedButton : Control
            {
                private bool _hover;
                [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Visible)]
                public bool Primary { get; set; }
                [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Visible)]
                public int Radius { get; set; } = 10;
                public RoundedButton()
                {
                    SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                             ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                             ControlStyles.SupportsTransparentBackColor, true);
                    Cursor = Cursors.Hand;
                    Font = new Font(Module_HeThong.TenFontHeThongDam, 9.5F);
                    BackColor = Color.Transparent;
                }
                protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
                protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }
                protected override void OnPaint(PaintEventArgs e)
                {
                    var g = e.Graphics;
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
                    Color fill, border, text;
                    if (Primary)
                    {
                        fill = _hover ? Color.FromArgb(67, 56, 202) : Color.FromArgb(79, 70, 229); // indigo
                        border = fill;
                        text = Color.White;
                    }
                    else
                    {
                        fill = _hover ? Color.FromArgb(243, 244, 246) : Color.White;
                        border = Color.FromArgb(209, 213, 219);
                        text = Color.FromArgb(55, 65, 81);
                    }
                    var rect = new Rectangle(0, 0, Width - 1, Height - 1);
                    using (var path = RoundedRect(rect, Radius))
                    using (var b = new SolidBrush(fill))
                    using (var p = new Pen(border))
                    {
                        g.FillPath(b, path);
                        g.DrawPath(p, path);
                    }
                    TextRenderer.DrawText(g, Text, Font, rect, text,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                }
            }
            // ===================== Popup =====================
            private class ThongBaoPopup : Form
            {
                // ===== Win32: cửa sổ layered (alpha từng pixel) để có bóng mềm + bo góc mượt =====
                private const int WS_EX_LAYERED = 0x80000;
                private const int WS_EX_TOOLWINDOW = 0x80;
                private const int WS_EX_NOACTIVATE = 0x08000000;
                private const int ULW_ALPHA = 0x02;
                private const byte AC_SRC_OVER = 0x00;
                private const byte AC_SRC_ALPHA = 0x01;
                [StructLayout(LayoutKind.Sequential)] private struct POINT { public int x, y; }
                [StructLayout(LayoutKind.Sequential)] private struct SIZE { public int cx, cy; }
                [StructLayout(LayoutKind.Sequential, Pack = 1)]
                private struct BLENDFUNCTION { public byte BlendOp, BlendFlags, SourceConstantAlpha, AlphaFormat; }
                [DllImport("user32.dll", SetLastError = true)]
                private static extern bool UpdateLayeredWindow(IntPtr hwnd, IntPtr hdcDst, ref POINT pptDst, ref SIZE psize,
                    IntPtr hdcSrc, ref POINT pptSrc, int crKey, ref BLENDFUNCTION pblend, int dwFlags);
                [DllImport("user32.dll")] private static extern IntPtr GetDC(IntPtr hWnd);
                [DllImport("user32.dll")] private static extern int ReleaseDC(IntPtr hWnd, IntPtr hDC);
                [DllImport("gdi32.dll")] private static extern IntPtr CreateCompatibleDC(IntPtr hDC);
                [DllImport("gdi32.dll")] private static extern bool DeleteDC(IntPtr hdc);
                [DllImport("gdi32.dll")] private static extern IntPtr SelectObject(IntPtr hDC, IntPtr hObject);
                [DllImport("gdi32.dll")] private static extern bool DeleteObject(IntPtr hObject);
                // ===== Cấu hình =====
                private const int TongMs = 10000;   // thời gian tự đóng (ms). Rê chuột vào thẻ thì tạm dừng
                private const int AnimMs = 220;     // thời gian hiệu ứng trượt vào
                private enum Hit { None, Ok, Cancel, Close }
                public event EventHandler? NapNgay;
                private readonly float _s;          // hệ số DPI
                private readonly int _m;            // lề trong suốt quanh thẻ để chứa bóng đổ
                private readonly string _tieuDe, _noiDung;
                private const string ChuOk = "Nạp ngay";
                private const string ChuHuy = "Để sau";
                private readonly Font _fTitle, _fMsg, _fBtn;
                private readonly StringFormat _sf, _sfCenter;
                private readonly Rectangle _rcCard, _rcIcon, _rcClose, _rcOk, _rcCancel;
                private readonly RectangleF _rcTitle, _rcMsg;
                private readonly Bitmap _shadow, _canvas;
                private readonly Graphics _g;
                private readonly System.Windows.Forms.Timer _timer = new System.Windows.Forms.Timer { Interval = Module_CauHinhMay.NhipKhungHinhMs };
                private readonly Stopwatch _sw = new Stopwatch();
                private long _lastMs;
                private double _elapsed;            // ms đã đếm ngược (không tính lúc rê chuột vào)
                private double _anim;               // ms hiệu ứng vào
                private bool _dirty = true;
                private int _lastBar = -1;
                private bool _trongCard;
                private Hit _hit = Hit.None;
                private int _baseTop;
                private int S(int v) => (int)Math.Round(v * _s);
                public ThongBaoPopup(string tieuDe, string noiDung, float dpiScale)
                {
                    _s = Math.Max(1f, dpiScale);
                    _tieuDe = tieuDe;
                    _noiDung = noiDung;
                    AutoScaleMode = AutoScaleMode.None;
                    FormBorderStyle = FormBorderStyle.None;
                    StartPosition = FormStartPosition.Manual;
                    ShowInTaskbar = false;
                    TopMost = true;
                    _fTitle = new Font(Module_HeThong.TenFontHeThongDam, S(15), FontStyle.Regular, GraphicsUnit.Pixel);
                    _fMsg = new Font(Module_HeThong.TenFontHeThong, S(13), FontStyle.Regular, GraphicsUnit.Pixel);
                    _fBtn = new Font(Module_HeThong.TenFontHeThongDam, S(13), FontStyle.Regular, GraphicsUnit.Pixel);
                    _sf = new StringFormat(StringFormat.GenericTypographic);
                    _sf.FormatFlags &= ~StringFormatFlags.LineLimit;
                    _sfCenter = new StringFormat(_sf) { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                    // ---------- Đo chữ để tính bố cục ----------
                    int cardW = S(400), pad = S(20), icon = S(40), gap = S(14);
                    int textX = pad + icon + gap;
                    float titleW = cardW - textX - S(48);   // chừa chỗ cho nút ✕
                    float msgW = cardW - textX - pad;
                    SizeF sT, sM, sOk, sCancel;
                    using (var tmp = new Bitmap(1, 1))
                    using (var gm = Graphics.FromImage(tmp))
                    {
                        gm.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
                        sT = gm.MeasureString(tieuDe, _fTitle, new SizeF(titleW, 10000), _sf);
                        sM = gm.MeasureString(noiDung, _fMsg, new SizeF(msgW, 10000), _sf);
                        sOk = gm.MeasureString(ChuOk, _fBtn, 1000, _sf);
                        sCancel = gm.MeasureString(ChuHuy, _fBtn, 1000, _sf);
                    }
                    int hTitle = (int)Math.Ceiling(sT.Height) + S(2);
                    int hMsg = (int)Math.Ceiling(sM.Height) + S(4);
                    int yTitle = S(18);
                    int yMsg = yTitle + hTitle + S(4);
                    int yBtn = yMsg + hMsg + S(16);
                    int btnH = S(36);
                    int cardH = yBtn + btnH + S(20);
                    _m = S(28);
                    int winW = cardW + 2 * _m;
                    int winH = cardH + 2 * _m;
                    _rcCard = new Rectangle(_m, _m, cardW, cardH);
                    _rcIcon = new Rectangle(_m + pad, _m + pad, icon, icon);
                    _rcTitle = new RectangleF(_m + textX, _m + yTitle, titleW, hTitle);
                    _rcMsg = new RectangleF(_m + textX, _m + yMsg, msgW, hMsg);
                    _rcClose = new Rectangle(_m + cardW - S(12) - S(28), _m + S(12), S(28), S(28));
                    int wOk = Math.Max(S(96), (int)Math.Ceiling(sOk.Width) + S(36));
                    int wCancel = Math.Max(S(80), (int)Math.Ceiling(sCancel.Width) + S(36));
                    _rcOk = new Rectangle(_m + textX, _m + yBtn, wOk, btnH);
                    _rcCancel = new Rectangle(_rcOk.Right + S(10), _m + yBtn, wCancel, btnH);
                    Size = new Size(winW, winH);
                    // ---------- Bitmap vẽ + bóng đổ (vẽ bóng một lần) ----------
                    _canvas = new Bitmap(winW, winH, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
                    _g = Graphics.FromImage(_canvas);
                    _g.SmoothingMode = SmoothingMode.AntiAlias;
                    _g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
                    _shadow = new Bitmap(winW, winH, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
                    using (var gs = Graphics.FromImage(_shadow))
                    {
                        gs.SmoothingMode = SmoothingMode.AntiAlias;
                        int blur = S(14), dy = S(4);
                        using var sb = new SolidBrush(Color.FromArgb(3, 15, 23, 42));
                        for (int i = blur; i >= 1; i--)
                        {
                            var r = new Rectangle(_rcCard.X - i, _rcCard.Y - i + dy, _rcCard.Width + 2 * i, _rcCard.Height + 2 * i);
                            using var path = RoundedRect(r, S(14) + i);
                            gs.FillPath(sb, path);
                        }
                    }
                    _timer.Tick += OnTick;
                }
                // Đặt popup sát góc dưới bên phải vùng làm việc (le = khoảng cách tới mép, tính theo pixel thiết kế)
                public void DatViTriGocDuoiPhai(Rectangle workingArea, int le)
                {
                    int left = workingArea.Right - S(le) - Width + _m;
                    _baseTop = workingArea.Bottom - S(le) - Height + _m;
                    Location = new Point(left, _baseTop + S(20));   // bắt đầu thấp hơn để trượt lên
                }
                // ===== Cửa sổ không cướp focus, không hiện ở Alt+Tab =====
                protected override bool ShowWithoutActivation => true;
                protected override CreateParams CreateParams
                {
                    get
                    {
                        var cp = base.CreateParams;
                        cp.ExStyle |= WS_EX_LAYERED | WS_EX_TOOLWINDOW | WS_EX_NOACTIVATE;
                        return cp;
                    }
                }
                protected override void OnPaintBackground(PaintEventArgs e) { }   // vẽ hoàn toàn bằng layered window
                protected override void OnShown(EventArgs e)
                {
                    base.OnShown(e);
                    _sw.Start();
                    _timer.Start();
                }
                // ===== Vòng lặp: hiệu ứng vào + đếm ngược =====
                private void OnTick(object? sender, EventArgs e)
                {
                    if (!IsHandleCreated || IsDisposed) return;
                    long now = _sw.ElapsedMilliseconds;
                    int dt = (int)(now - _lastMs);
                    _lastMs = now;
                    bool animating = _anim < AnimMs;
                    if (animating) { _anim = Math.Min(AnimMs, _anim + dt); _dirty = true; }
                    if (!_trongCard) _elapsed += dt;
                    if (_elapsed >= TongMs) { Close(); return; }
                    int bar = (int)(_rcCard.Width * (1.0 - _elapsed / TongMs));
                    if (bar != _lastBar) { _lastBar = bar; _dirty = true; }
                    if (!_dirty) return;
                    _dirty = false;
                    double t = Math.Min(1.0, _anim / AnimMs);
                    double ease = 1 - Math.Pow(1 - t, 3);             // ease-out cubic
                    Top = _baseTop + (int)((1 - ease) * S(20));
                    Render();
                    Push((byte)Math.Round(255 * ease));
                }
                // ===== Vẽ giao diện =====
                private void Render()
                {
                    var g = _g;
                    g.Clear(Color.Transparent);
                    g.DrawImageUnscaled(_shadow, 0, 0);
                    // --- Thẻ trắng + thanh đếm ngược ở đáy (cắt theo bo góc) ---
                    using (var card = RoundedRect(_rcCard, S(14)))
                    {
                        g.FillPath(Brushes.White, card);
                        int barW = (int)(_rcCard.Width * (1.0 - Math.Min(1.0, _elapsed / TongMs)));
                        if (barW > 0)
                        {
                            var st = g.Save();
                            g.SetClip(card, CombineMode.Replace);
                            using var bb = new SolidBrush(Color.FromArgb(99, 102, 241));
                            g.FillRectangle(bb, _rcCard.X, _rcCard.Bottom - S(3), barW, S(3));
                            g.Restore(st);
                        }
                    }
                    using (var border = RoundedRect(new Rectangle(_rcCard.X, _rcCard.Y, _rcCard.Width - 1, _rcCard.Height - 1), S(14)))
                    using (var penB = new Pen(Color.FromArgb(226, 232, 240)))
                        g.DrawPath(penB, border);
                    // --- Ô icon bo vuông + biểu tượng "tải xuống" ---
                    using (var path = RoundedRect(_rcIcon, S(12)))
                    using (var b = new SolidBrush(Color.FromArgb(238, 242, 255)))
                        g.FillPath(b, path);
                    using (var pen = new Pen(Color.FromArgb(79, 70, 229), 2f * _s)
                    { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round })
                    {
                        float ix = _rcIcon.X, iy = _rcIcon.Y, u = _s;
                        PointF P(float x, float y) => new PointF(ix + x * u, iy + y * u);
                        g.DrawLine(pen, P(20, 11), P(20, 24));
                        g.DrawLines(pen, new[] { P(14.5f, 18.5f), P(20, 24), P(25.5f, 18.5f) });
                        g.DrawLines(pen, new[] { P(12, 26), P(12, 29), P(28, 29), P(28, 26) });
                    }
                    // --- Tiêu đề + nội dung ---
                    using (var bTitle = new SolidBrush(Color.FromArgb(15, 23, 42)))
                        g.DrawString(_tieuDe, _fTitle, bTitle, _rcTitle, _sf);
                    using (var bMsg = new SolidBrush(Color.FromArgb(100, 116, 139)))
                        g.DrawString(_noiDung, _fMsg, bMsg, _rcMsg, _sf);
                    // --- Nút đóng ---
                    bool hClose = _hit == Hit.Close;
                    if (hClose)
                        using (var bh = new SolidBrush(Color.FromArgb(241, 245, 249)))
                            g.FillEllipse(bh, _rcClose);
                    using (var penX = new Pen(hClose ? Color.FromArgb(51, 65, 85) : Color.FromArgb(148, 163, 184), 1.6f * _s)
                    { StartCap = LineCap.Round, EndCap = LineCap.Round })
                    {
                        float cx = _rcClose.X + _rcClose.Width / 2f, cy = _rcClose.Y + _rcClose.Height / 2f, d = 4.5f * _s;
                        g.DrawLine(penX, cx - d, cy - d, cx + d, cy + d);
                        g.DrawLine(penX, cx - d, cy + d, cx + d, cy - d);
                    }
                    // --- Nút chính "Nạp ngay" ---
                    using (var path = RoundedRect(_rcOk, S(10)))
                    using (var b = new SolidBrush(_hit == Hit.Ok ? Color.FromArgb(67, 56, 202) : Color.FromArgb(79, 70, 229)))
                        g.FillPath(b, path);
                    g.DrawString(ChuOk, _fBtn, Brushes.White, _rcOk, _sfCenter);
                    // --- Nút phụ "Để sau" ---
                    using (var path = RoundedRect(new Rectangle(_rcCancel.X, _rcCancel.Y, _rcCancel.Width - 1, _rcCancel.Height - 1), S(10)))
                    using (var b = new SolidBrush(_hit == Hit.Cancel ? Color.FromArgb(248, 250, 252) : Color.White))
                    using (var penC = new Pen(Color.FromArgb(226, 232, 240)))
                    {
                        g.FillPath(b, path);
                        g.DrawPath(penC, path);
                    }
                    using (var bt = new SolidBrush(Color.FromArgb(51, 65, 85)))
                        g.DrawString(ChuHuy, _fBtn, bt, _rcCancel, _sfCenter);
                }
                // ===== Đẩy bitmap lên cửa sổ layered =====
                private void Push(byte alpha)
                {
                    IntPtr screenDc = GetDC(IntPtr.Zero);
                    IntPtr memDc = CreateCompatibleDC(screenDc);
                    IntPtr hBmp = IntPtr.Zero, old = IntPtr.Zero;
                    try
                    {
                        hBmp = _canvas.GetHbitmap(Color.FromArgb(0));
                        old = SelectObject(memDc, hBmp);
                        var size = new SIZE { cx = _canvas.Width, cy = _canvas.Height };
                        var src = new POINT { x = 0, y = 0 };
                        var dst = new POINT { x = Left, y = Top };
                        var blend = new BLENDFUNCTION
                        {
                            BlendOp = AC_SRC_OVER,
                            BlendFlags = 0,
                            SourceConstantAlpha = alpha,
                            AlphaFormat = AC_SRC_ALPHA
                        };
                        UpdateLayeredWindow(Handle, screenDc, ref dst, ref size, memDc, ref src, 0, ref blend, ULW_ALPHA);
                    }
                    finally
                    {
                        if (old != IntPtr.Zero) SelectObject(memDc, old);
                        if (hBmp != IntPtr.Zero) DeleteObject(hBmp);
                        DeleteDC(memDc);
                        ReleaseDC(IntPtr.Zero, screenDc);
                    }
                }
                // ===== Chuột =====
                private Hit HitTest(Point p) =>
                    _rcClose.Contains(p) ? Hit.Close :
                    _rcOk.Contains(p) ? Hit.Ok :
                    _rcCancel.Contains(p) ? Hit.Cancel : Hit.None;
                protected override void OnMouseMove(MouseEventArgs e)
                {
                    base.OnMouseMove(e);
                    var h = HitTest(e.Location);
                    bool inside = _rcCard.Contains(e.Location);
                    if (h != _hit || inside != _trongCard) { _hit = h; _trongCard = inside; _dirty = true; }
                    Cursor = h == Hit.None ? Cursors.Default : Cursors.Hand;
                }
                protected override void OnMouseLeave(EventArgs e)
                {
                    base.OnMouseLeave(e);
                    _hit = Hit.None;
                    _trongCard = false;
                    _dirty = true;
                }
                protected override void OnMouseClick(MouseEventArgs e)
                {
                    base.OnMouseClick(e);
                    if (e.Button != MouseButtons.Left) return;
                    switch (HitTest(e.Location))
                    {
                        case Hit.Ok: NapNgay?.Invoke(this, EventArgs.Empty); break;
                        case Hit.Cancel:
                        case Hit.Close: Close(); break;
                    }
                }
                protected override void OnFormClosed(FormClosedEventArgs e)
                {
                    _timer.Stop();
                    _timer.Dispose();
                    _g.Dispose();
                    _canvas.Dispose();
                    _shadow.Dispose();
                    _fTitle.Dispose();
                    _fMsg.Dispose();
                    _fBtn.Dispose();
                    _sf.Dispose();
                    _sfCenter.Dispose();
                    base.OnFormClosed(e);
                }
            }
            /// <summary>
            /// Kiểm tra thư mục Database-PhanMemThiDua2026 trên Desktop
            /// </summary>
            /// 
            /// <summary>
            /// Lắng nghe và phát hiện thư mục Database-PhanMemThiDua2026 ngoài Desktop (đã kiểm tra nội dung thông minh)
            /// </summary>
            /// <summary>
            /// Kiểm tra thư mục Database-PhanMemThiDua2026 trên Desktop và xác thực nội dung bên trong
            /// </summary>
            /// <summary>
            /// Kiểm tra thư mục Database-PhanMemThiDua2026 trên Desktop và đối chiếu phiên bản thông minh qua CSDL3
            /// </summary>
            public static void KiemTraThuMucChuyenGiaoDesktop(Form1_5_HeThong_KhungChinh formCha)
            {
                try
                {
                    string tenThuMuc = "Database-PhanMemThiDua2026";
                    // 1. Lấy tất cả các đường dẫn Desktop có thể có (Bao gồm cả OneDrive Desktop)
                    string desktopStandard = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                    string desktopUserProfile = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Desktop");
                    string desktopOneDrive = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "OneDrive", "Desktop");
                    string targetFolder = "";
                    string path1 = Path.Combine(desktopStandard, tenThuMuc);
                    string path2 = Path.Combine(desktopUserProfile, tenThuMuc);
                    string path3 = Path.Combine(desktopOneDrive, tenThuMuc);
                    // Xác định chính xác thư mục tồn tại thực tế
                    if (Directory.Exists(path1) && KiemTraThuMucHopLe(path1))
                        targetFolder = path1;
                    else if (Directory.Exists(path2) && KiemTraThuMucHopLe(path2))
                        targetFolder = path2;
                    else if (Directory.Exists(path3) && KiemTraThuMucHopLe(path3))
                        targetFolder = path3;
                    // 2. ĐIỀU KIỆN MỚI: Chỉ khi tìm thấy thư mục hợp lệ VÀ có phiên bản mới chưa nạp (kiểm tra qua csdl3)
                    if (!string.IsNullOrEmpty(targetFolder))
                    {
                        // Gọi hàm CanHienThiThongBaoChuyenGiao() từ Module_ChuyenGiaoDuLieu để đối chiếu tệp JSON với csdl3
                        if (Module_ChuyenGiaoDuLieu.CanHienThiThongBaoChuyenGiao())
                        {
                            // Đảm bảo chạy trên Thread giao diện (UI Thread)
                            formCha.BeginInvoke(new Action(() =>
                            {
                                HienThiThongBaoGocDuoiPhai(formCha);
                            }));
                        }
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"[Lỗi KiemTraThuMucDesktop]: {ex.Message}");
                }
            }
            /// <summary>
            /// Hàm phụ trợ: Kiểm tra thư mục mẹ có rỗng không và có chứa ít nhất 1 trong các tệp/thư mục csdl1, csdl2, csdl3, csdl4 hay không
            /// </summary>
            private static bool KiemTraThuMucHopLe(string folderPath)
            {
                try
                {
                    if (!Directory.Exists(folderPath)) return false;
                    // Sử dụng AllDirectories thay vì AllFiles
                    string[] subDirs = Directory.GetDirectories(folderPath, "*", SearchOption.AllDirectories);
                    string[] allFiles = Directory.GetFiles(folderPath, "*.*", SearchOption.AllDirectories);
                    // Nếu thư mục mẹ hoàn toàn rỗng -> Không thông báo
                    if (subDirs.Length == 0 && allFiles.Length == 0) return false;
                    // Danh sách các định danh CSDL chuẩn của hệ thống
                    string[] targetDbNames = { "csdl1", "csdl2", "csdl3", "csdl4" };
                    bool coChuaDuLieuHopLe = false;
                    // Kiểm tra xem có thư mục con hoặc tệp tin nào mang tên csdl1, csdl2, csdl3, csdl4 không
                    foreach (string name in targetDbNames)
                    {
                        // Kiểm tra xem có thư mục con tên csdl1, csdl2... không
                        bool matchDir = Array.Exists(subDirs, d => Path.GetFileName(d).Equals(name, StringComparison.OrdinalIgnoreCase));
                        // Kiểm tra xem có tệp tin tên csdl1.db / csdl1.json / ... không
                        bool matchFile = Array.Exists(allFiles, f => Path.GetFileNameWithoutExtension(f).Equals(name, StringComparison.OrdinalIgnoreCase));
                        if (matchDir || matchFile)
                        {
                            coChuaDuLieuHopLe = true;
                            break; // Chỉ cần phát hiện ít nhất 1 tệp/thư mục cơ sở dữ liệu hợp lệ là đủ điều kiện báo hiệu
                        }
                    }
                    return coChuaDuLieuHopLe;
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"[Lỗi kiểm tra nội dung thư mục chuyển giao]: {ex.Message}");
                    return false;
                }
            }
        }

        // ===================== HÀM DÙNG CHUNG (giao diện + CSDL) =====================
        // Trước đây nhiều form/module tự chép 1 bản giống hệt nhau. Mọi hàm ở đây KHÔNG giữ trạng thái.

        private static readonly System.Reflection.PropertyInfo? _pDoubleBuffered =
            typeof(Control).GetProperty("DoubleBuffered", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);

        /// <summary>Bật DoubleBuffered cho control (thuộc tính này không public). Lỗi thì bỏ qua: chỉ để bớt nháy khi vẽ lại.</summary>
        public static void BatDoubleBuffer(Control? c)
        {
            if (c == null) return;
            try { _pDoubleBuffered?.SetValue(c, true); }
            catch { /* không quan trọng */ }
        }

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);
        private const int WM_SETREDRAW = 0x000B;

        /// <summary>Tạm ngừng VẼ control (gom cả đợt layout + vẽ thành 1 lần). PHẢI gọi <see cref="TiepTucVe"/> trong finally.</summary>
        public static void TamDungVe(Control c)
        {
            if (c.IsHandleCreated) SendMessage(c.Handle, WM_SETREDRAW, IntPtr.Zero, IntPtr.Zero);
        }

        /// <summary>Bật lại việc vẽ và vẽ lại control (kể cả control con) đúng 1 lần.</summary>
        public static void TiepTucVe(Control c)
        {
            if (!c.IsHandleCreated) return;
            SendMessage(c.Handle, WM_SETREDRAW, (IntPtr)1, IntPtr.Zero);
            c.Invalidate(true);
        }

        /// <summary>Bảng có tồn tại trong CSDL không (đọc sqlite_master, tên bảng truyền bằng tham số).</summary>
        public static bool TonTaiBang(SqliteConnection conn, SqliteTransaction? tran, string tenBang)
        {
            using var cmd = conn.CreateCommand();
            cmd.Transaction = tran;
            cmd.CommandText = "SELECT 1 FROM sqlite_master WHERE type = 'table' AND name = $ten LIMIT 1;";
            cmd.Parameters.AddWithValue("$ten", tenBang);
            return cmd.ExecuteScalar() != null;
        }

        /// <summary>Bảng có cột này không (không phân biệt hoa/thường). Bảng không tồn tại => false.</summary>
        public static bool CoCot(SqliteConnection conn, string tenBang, string tenCot)
        {
            using var cmd = new SqliteCommand("SELECT 1 FROM pragma_table_info(@b) WHERE name = @c COLLATE NOCASE LIMIT 1", conn);
            cmd.Parameters.AddWithValue("@b", tenBang);
            cmd.Parameters.AddWithValue("@c", tenCot);
            return cmd.ExecuteScalar() != null;
        }

        /// <summary>Dữ liệu một trang con vẫn coi là "tươi" tối đa bao lâu khi CSDL không đổi (sau đó vẫn làm mới cho an toàn).</summary>
        public const int TuoiDuLieuKhongDoiToiDaPhut = 10;

        /// <summary>
        /// Dữ liệu trang con chưa đổi kể từ lần tải trước: chưa quá TuoiDuLieuKhongDoiToiDaPhut và chữ ký lúc tải bằng chữ ký hiện tại.
        /// Dùng chung cho vỏ Thi đua (Form3_1) và Khen thưởng (Form4_1). Chữ ký hiện tại chỉ tính khi còn trong thời hạn.
        /// </summary>
        public static bool DuLieuChuaDoi(Dictionary<Type, string> chuKyLanTai, Type t, long lanTai, Func<string> chuKyHienTai)
            => Environment.TickCount64 - lanTai < TuoiDuLieuKhongDoiToiDaPhut * 60_000L
               && chuKyLanTai.TryGetValue(t, out string? ck)
               && string.Equals(ck, chuKyHienTai(), StringComparison.Ordinal);

        /// <summary>
        /// VACUUM sau khi thao tác chính ĐÃ Commit xong: chỉ là bước thu gọn tệp, không bắt buộc.
        /// Lỗi ở bước này (CSDL đang có kết nối khác đọc, ổ đầy...) KHÔNG được làm thao tác chính bị báo thất bại:
        /// ghi nhật ký nhà phát triển rồi bỏ qua; SQLite tự hoàn tác VACUUM dở dang, dữ liệu không đổi.
        /// Bỏ qua luôn khi ổ đĩa không đủ chỗ (VACUUM tại chỗ cần ~2 lần cỡ tệp: bản tạm + nhật ký WAL).
        /// </summary>
        /// <returns>true nếu đã thu gọn.</returns>
        public static bool ThuGonKhongBatBuoc(SqliteConnection conn, string ngucanh)
        {
            try
            {
                string tep = conn.DataSource;
                if (!string.IsNullOrEmpty(tep) && File.Exists(tep))
                {
                    long can = new FileInfo(tep).Length * 2 + 50L * 1024 * 1024;
                    string? goc = Path.GetPathRoot(Path.GetFullPath(tep));
                    if (!string.IsNullOrEmpty(goc) && !goc.StartsWith(@"\\", StringComparison.Ordinal)
                        && new DriveInfo(goc).AvailableFreeSpace < can)
                    {
                        Module_NhatKyNhaPhatTrien.GhiDong("error", $"{ngucanh}: bỏ qua VACUUM vì ổ {goc} không đủ chỗ trống.");
                        return false;
                    }
                }
                using var cmd = conn.CreateCommand();
                cmd.CommandText = "VACUUM;";
                cmd.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                Module_NhatKyNhaPhatTrien.GhiDong("error", $"{ngucanh}: VACUUM lỗi (bỏ qua, dữ liệu đã lưu): {ex.Message}");
                return false;
            }
        }
    }
}
