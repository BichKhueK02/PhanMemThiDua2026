// TÓM TẮT MODULE Module_DanduongGPS (tự sinh bằng công cụ quét Roslyn E:\25. TomTatModule, không sửa tay, chạy lại công cụ để cập nhật)
// Khai báo: Module_DanduongGPS (static class), Module_TaiKhoan (static class)
// Được dùng ở 106 tệp: 59 form, 46 module, 1 tệp khác.
//    Các form gọi: Form1_1_HeThong_DangNhap, Form1_2_HeThong_DangKyTaiKhoan, Form1_3_HeThong_QuenMatKhau, Form1_4_HeThong_XacMinhAdmin,
//       Form1_5_HeThong_KhungChinh, Form1_6_HeThong_TrangChu, Form1_7_HeThong_ThongTinNguoiDung, Form1_8_HeThong_TaiKhoanDaDangKy,
//       Form1_9_HeThong_NhatKy, Form2_2_PhanLoai_DanhSach, Form2_3_PhanLoai_NhapCBCS, Form2_5_PhanLoai_LamMoiKetQua, Form2_6_PhanLoai_XuatSangThongKe,
//       Form2_7_PhanLoai_KiemTraTyLe, Form2_8_PhanLoai_PhanTichQuanSo, Form2_9_PhanLoai_TrungTen, Form2_10_PhanLoai_CBCSTrongDienQuanLy,
//       Form2_11_PhanLoai_TraCuuThiDuaGanDay, Form3_1_ThiDua_Vo, Form3_2_ThiDua_CaNhan, Form3_3_ThiDua_TapThe, Form3_4_ThiDua_CaNhanNamCu,
//       Form3_5_ThiDua_TapTheNamCu, Form3_6_ThiDua_XemTapTheNamCu, Form3_7_ThiDua_HoSoCBCS, Form3_8_ThiDua_KetQuaTuan,
//       Form3_9_ThiDua_TinhPhanLoaiThang, Form3_10_ThiDua_XuatExcelTinhToan, Form3_11_ThiDua_XoaDuLieuThang, Form3_12_ThiDua_XoaThongKeNangCao,
//       Form3_13_ThiDua_DongBoNamTruoc, Form3_14_ThiDua_QuanLyQuyetDinh, Form3_15_ThiDua_NapQuyetDinh, Form4_1_KhenThuong_Vo,
//       Form4_2_KhenThuong_CaNhan, Form4_3_KhenThuong_TapThe, Form4_4_KhenThuong_CaNhanNamCu, Form4_5_KhenThuong_TapTheNamCu,
//       Form4_6_KhenThuong_ChiTiet, Form5_2_BaNhat_QuanLy, Form5_3_BaNhat_SoVang, Form5_4_BaNhat_TomTatThanhTich, Form6_1_CaiDat_TrangChinh,
//       Form6_2_CaiDat_DanhSachDonVi, Form6_3_CaiDat_DonViTrucThuoc, Form6_5_CaiDat_ChiHuyKyDuyet, Form6_6_CaiDat_TinhThanhPho,
//       Form6_7_CaiDat_LichXet, Form6_8_CaiDat_TyLeQuyDinhE29, Form6_9_CaiDat_TyLeBanChiHuy, Form6_10_CaiDat_TyLeBaNhat,
//       Form6_11_CaiDat_TyLeXetThiDuaNam, Form6_12_CaiDat_BoQuaCanhBaoTyLe, Form6_14_CaiDat_GoCaiDat, Form7_1_CongCu_SucKhoeCSDL,
//       Form7_2_CongCu_CauHinhCSDL, Form7_3_CongCu_ChuyenGiaoDuLieu, Form7_4_CongCu_XuatTepPdf, Form7_5_CongCu_HuongDanPDF
//    Các module gọi: Module_BaNhat, Module_BaoMatAES, Module_CapKhoaDichVu, Module_CheDoDoiTuong, Module_ChiHuy, Module_ChuyenGiaoDuLieu,
//       Module_ChuyenGiaoThuMucLuuTru, Module_CoChuVanBan, Module_DamBaoCauTruc, Module_DataLoader, Module_DongBo, Module_DonVi, Module_ExcelAnToan,
//       Module_GiaoDien_1_1_HeThong_DangNhap, Module_GiaoDien_1_5_HeThong_KhungChinh, Module_GiaoDien_1_6_HeThong_TrangChu,
//       Module_GiaoDien_6_8_CaiDat_TyLeQuyDinhE29, Module_GiaoDien_7_4_CongCu_XuatTepPdf, Module_GiaoDien_7_7_CongCu_XemTruocKhiIn, Module_HeThong,
//       Module_HoSoThiDua, Module_HoTroLuuDataTheoNamCu, Module_HuongDanSuDung, Module_KetNoiCSDL, Module_KhoiTaoCSDL, Module_KieuGiaoDien,
//       Module_KieuIcon, Module_LichXet, Module_LoiTatDesktop, Module_ManifestCSDL, Module_NapKetQuaTuDonVi, Module_NhatKy, Module_QuyetDinhThiDua,
//       Module_SaoLuuKhoiPhucKhenThuong, Module_Sidebar, Module_TenCotKhongDau, Module_ThiDuaTapThe, Module_ThongBao, Module_TokenCSDL,
//       Module_TrangThaiHeThong, Module_XacThucAdmin, Module_XuatBienBan, Module_XuatNhapDuLieuThiDua, Module_XuatPhanLoai, Module_XuatPhieu,
//       Module_XuatTongHop
//    Tệp khác gọi: Program
//    (Module dùng rộng: mỗi mục dưới đây chỉ ghi tên tệp gọi; tìm hàm gọi cụ thể bằng Find All References / Shift+F12.)
// 1. Biến AvatarLock được dùng ở 1 tệp: Form1_7_HeThong_ThongTinNguoiDung
// 2. Biến CachedAvatarAdmin được dùng ở 1 tệp: Form1_7_HeThong_ThongTinNguoiDung
// 3. Thuộc tính CanhBaoMoiTruong được dùng ở 1 tệp: Program
// 4. Hàm DamBaoKhoaDaNap được gọi ở 4 tệp: Form6_1_CaiDat_TrangChinh, Module_KhoiTaoCSDL, Module_ManifestCSDL, Module_XacThucAdmin
// 5. Thuộc tính DuongDanCSDL1 được dùng ở 16 tệp: Form1_1_HeThong_DangNhap, Form1_2_HeThong_DangKyTaiKhoan, Form1_3_HeThong_QuenMatKhau,
//       Form1_4_HeThong_XacMinhAdmin, Form1_5_HeThong_KhungChinh, Form1_7_HeThong_ThongTinNguoiDung, Form6_14_CaiDat_GoCaiDat,
//       Form7_1_CongCu_SucKhoeCSDL, Program, Module_BaoMatAES, Module_DamBaoCauTruc, Module_GiaoDien_1_1_HeThong_DangNhap, Module_KetNoiCSDL,
//       Module_NhatKy, Module_TokenCSDL, Module_XacThucAdmin
// 6. Thuộc tính DuongDanCSDL2 được dùng ở 63 tệp: Form1_1_HeThong_DangNhap, Form1_4_HeThong_XacMinhAdmin, Form1_5_HeThong_KhungChinh,
//       Form1_6_HeThong_TrangChu, Form2_2_PhanLoai_DanhSach, Form2_3_PhanLoai_NhapCBCS, Form2_5_PhanLoai_LamMoiKetQua,
//       Form2_6_PhanLoai_XuatSangThongKe, Form2_7_PhanLoai_KiemTraTyLe, Form2_8_PhanLoai_PhanTichQuanSo, Form2_9_PhanLoai_TrungTen,
//       Form2_10_PhanLoai_CBCSTrongDienQuanLy, Form3_2_ThiDua_CaNhan, Form3_3_ThiDua_TapThe, Form3_4_ThiDua_CaNhanNamCu, Form3_5_ThiDua_TapTheNamCu,
//       Form3_6_ThiDua_XemTapTheNamCu, Form3_9_ThiDua_TinhPhanLoaiThang, Form3_10_ThiDua_XuatExcelTinhToan, Form4_2_KhenThuong_CaNhan,
//       Form4_4_KhenThuong_CaNhanNamCu, Form5_2_BaNhat_QuanLy, Form5_3_BaNhat_SoVang, Form5_4_BaNhat_TomTatThanhTich, Form6_1_CaiDat_TrangChinh,
//       Form6_2_CaiDat_DanhSachDonVi, Form6_3_CaiDat_DonViTrucThuoc, Form6_5_CaiDat_ChiHuyKyDuyet, Form6_6_CaiDat_TinhThanhPho,
//       Form6_8_CaiDat_TyLeQuyDinhE29, Form6_9_CaiDat_TyLeBanChiHuy, Form6_10_CaiDat_TyLeBaNhat, Form6_11_CaiDat_TyLeXetThiDuaNam,
//       Form6_12_CaiDat_BoQuaCanhBaoTyLe, Form7_1_CongCu_SucKhoeCSDL, Form7_4_CongCu_XuatTepPdf, Program, Module_BaNhat, Module_ChiHuy,
//       Module_CoChuVanBan, Module_DamBaoCauTruc, Module_DongBo, Module_DonVi, Module_GiaoDien_1_5_HeThong_KhungChinh,
//       Module_GiaoDien_1_6_HeThong_TrangChu, Module_GiaoDien_6_8_CaiDat_TyLeQuyDinhE29, Module_HeThong, Module_HoTroLuuDataTheoNamCu,
//       Module_HuongDanSuDung, Module_KetNoiCSDL, Module_KhoiTaoCSDL, Module_KieuGiaoDien, Module_KieuIcon, Module_LichXet, Module_NapKetQuaTuDonVi,
//       Module_Sidebar, Module_TenCotKhongDau, Module_ThongBao, Module_XuatBienBan, Module_XuatNhapDuLieuThiDua, Module_XuatPhanLoai,
//       Module_XuatPhieu, Module_XuatTongHop
// 7. Thuộc tính DuongDanCSDL3 được dùng ở 10 tệp: Form1_5_HeThong_KhungChinh, Form1_8_HeThong_TaiKhoanDaDangKy, Form1_9_HeThong_NhatKy,
//       Form6_1_CaiDat_TrangChinh, Form7_1_CongCu_SucKhoeCSDL, Module_ChuyenGiaoDuLieu, Module_DamBaoCauTruc, Module_KhoiTaoCSDL, Module_NhatKy,
//       Module_TenCotKhongDau
// 8. Thuộc tính DuongDanCSDL4 được dùng ở 29 tệp: Form1_5_HeThong_KhungChinh, Form2_6_PhanLoai_XuatSangThongKe, Form3_2_ThiDua_CaNhan,
//       Form3_3_ThiDua_TapThe, Form3_7_ThiDua_HoSoCBCS, Form3_8_ThiDua_KetQuaTuan, Form3_9_ThiDua_TinhPhanLoaiThang, Form3_11_ThiDua_XoaDuLieuThang,
//       Form3_12_ThiDua_XoaThongKeNangCao, Form3_13_ThiDua_DongBoNamTruoc, Form4_2_KhenThuong_CaNhan, Form4_3_KhenThuong_TapThe,
//       Form4_6_KhenThuong_ChiTiet, Form6_7_CaiDat_LichXet, Form7_1_CongCu_SucKhoeCSDL, Module_DamBaoCauTruc, Module_DongBo, Module_HoSoThiDua,
//       Module_HoTroLuuDataTheoNamCu, Module_KetNoiCSDL, Module_KhoiTaoCSDL, Module_SaoLuuKhoiPhucKhenThuong, Module_TenCotKhongDau,
//       Module_ThiDuaTapThe, Module_XuatBienBan, Module_XuatNhapDuLieuThiDua, Module_XuatPhanLoai, Module_XuatPhieu, Module_XuatTongHop
// 9. Thuộc tính DuongDanCSDL4ex được dùng ở 8 tệp: Form5_2_BaNhat_QuanLy, Form6_1_CaiDat_TrangChinh, Form7_1_CongCu_SucKhoeCSDL, Module_BaNhat,
//       Module_GiaoDien_7_7_CongCu_XemTruocKhiIn, Module_XuatBienBan, Module_XuatPhanLoai, Module_XuatPhieu
// 10. Thuộc tính DuongDanDBBrowserSQLite được dùng ở 1 tệp: Form7_2_CongCu_CauHinhCSDL
// 11. Hàm HanhTrinhToiColombiaAsync được gọi ở 1 tệp: Program
// 12. Thuộc tính KhoaDaSanSang được dùng ở 7 tệp: Form6_1_CaiDat_TrangChinh, Program, Module_BaoMatAES, Module_CapKhoaDichVu, Module_KhoiTaoCSDL,
//       Module_ManifestCSDL, Module_XacThucAdmin
// 13. Hàm KiemTraTrangThaiSanSangCuaHeThongCSDL được gọi ở 1 tệp: Module_TrangThaiHeThong
// 14. Hàm LoiChaoTuSiberia được gọi ở 1 tệp: Program
// 15. Thuộc tính LoiQuyenGhiThuMuc được dùng ở 1 tệp: Program
// 16. Hàm MoKetNoiDoc được gọi ở 7 tệp: Form2_2_PhanLoai_DanhSach, Form2_6_PhanLoai_XuatSangThongKe, Form3_2_ThiDua_CaNhan, Form7_4_CongCu_XuatTepPdf,
//       Module_BaoMatAES, Module_NhatKy, Module_XacThucAdmin
// 17. Lớp Module_DanduongGPS được dùng ở 1 tệp: Form1_6_HeThong_TrangChu
// 18. Thuộc tính Module_TaiKhoan.BANG_DANHSACH_CBCS được dùng ở 1 tệp: Module_XuatNhapDuLieuThiDua
// 19. Thuộc tính Module_TaiKhoan.BangDanhSach được dùng ở 17 tệp: Form1_6_HeThong_TrangChu, Form2_2_PhanLoai_DanhSach, Form2_5_PhanLoai_LamMoiKetQua,
//       Form2_8_PhanLoai_PhanTichQuanSo, Form2_9_PhanLoai_TrungTen, Form2_10_PhanLoai_CBCSTrongDienQuanLy, Form3_2_ThiDua_CaNhan,
//       Form3_9_ThiDua_TinhPhanLoaiThang, Form3_10_ThiDua_XuatExcelTinhToan, Form4_2_KhenThuong_CaNhan, Form4_4_KhenThuong_CaNhanNamCu,
//       Form5_2_BaNhat_QuanLy, Module_BaNhat, Module_DataLoader, Module_NapKetQuaTuDonVi, Module_XuatBienBan, Module_XuatPhanLoai
// 20. Thuộc tính Module_TaiKhoan.CheDoHienTai được dùng ở 2 tệp: Module_CheDoDoiTuong, Module_HoTroLuuDataTheoNamCu
// 21. Hàm Module_TaiKhoan.LaPhienBanHocVien được gọi ở 2 tệp: Form2_2_PhanLoai_DanhSach, Module_XuatNhapDuLieuThiDua
// 22. Hàm Module_TaiKhoan.LaPhienBanTanBinh được gọi ở 8 tệp: Form1_6_HeThong_TrangChu, Form2_2_PhanLoai_DanhSach, Form6_1_CaiDat_TrangChinh,
//       Form6_2_CaiDat_DanhSachDonVi, Form6_8_CaiDat_TyLeQuyDinhE29, Module_HeThong, Module_XuatBienBan, Module_XuatPhieu
// 23. Hàm Module_TaiKhoan.LayPhienBanPhanMem được gọi ở 23 tệp: Form1_1_HeThong_DangNhap, Form1_4_HeThong_XacMinhAdmin, Form1_5_HeThong_KhungChinh,
//       Form1_6_HeThong_TrangChu, Form2_2_PhanLoai_DanhSach, Form2_7_PhanLoai_KiemTraTyLe, Form2_9_PhanLoai_TrungTen, Form3_2_ThiDua_CaNhan,
//       Form3_4_ThiDua_CaNhanNamCu, Form3_11_ThiDua_XoaDuLieuThang, Form3_12_ThiDua_XoaThongKeNangCao, Form5_2_BaNhat_QuanLy, Form5_3_BaNhat_SoVang,
//       Form5_4_BaNhat_TomTatThanhTich, Form6_5_CaiDat_ChiHuyKyDuyet, Module_BaNhat, Module_ExcelAnToan, Module_GiaoDien_7_7_CongCu_XemTruocKhiIn,
//       Module_HeThong, Module_HoTroLuuDataTheoNamCu, Module_LoiTatDesktop, Module_XuatNhapDuLieuThiDua, Module_XuatPhanLoai
// 24. Hàm Module_TaiKhoan.LayThongTinPhienBanVaToken được gọi ở 2 tệp: Form1_1_HeThong_DangNhap, Form6_1_CaiDat_TrangChinh
// 25. Hàm Module_TaiKhoan.NapTaiKhoanTuCSDL được gọi ở 2 tệp: Form1_5_HeThong_KhungChinh, Form1_9_HeThong_NhatKy
// 26. Sự kiện Module_TaiKhoan.OnPhienBanThayDoi được dùng ở 4 tệp: Form1_6_HeThong_TrangChu, Form3_1_ThiDua_Vo, Form3_2_ThiDua_CaNhan,
//       Form4_1_KhenThuong_Vo
// 27. Thuộc tính Module_TaiKhoan.TenTB_Hoa được dùng ở 9 tệp: Form1_6_HeThong_TrangChu, Form2_2_PhanLoai_DanhSach, Form2_3_PhanLoai_NhapCBCS,
//       Form3_2_ThiDua_CaNhan, Form3_4_ThiDua_CaNhanNamCu, Form6_5_CaiDat_ChiHuyKyDuyet, Module_ExcelAnToan, Module_XuatNhapDuLieuThiDua,
//       Module_XuatPhanLoai
// 28. Thuộc tính Module_TaiKhoan.TenTB_InHoa được dùng ở 5 tệp: Form2_9_PhanLoai_TrungTen, Form3_2_ThiDua_CaNhan, Form6_8_CaiDat_TyLeQuyDinhE29,
//       Module_HoTroLuuDataTheoNamCu, Module_XuatPhanLoai
// 29. Thuộc tính Module_TaiKhoan.TenTB_Thuong được dùng ở 7 tệp: Form2_2_PhanLoai_DanhSach, Form2_3_PhanLoai_NhapCBCS, Form2_9_PhanLoai_TrungTen,
//       Form3_1_ThiDua_Vo, Form3_2_ThiDua_CaNhan, Form3_12_ThiDua_XoaThongKeNangCao, Module_XuatNhapDuLieuThiDua
// 30. Thuộc tính Module_TaiKhoan.TenTB_TieuDe được dùng ở 2 tệp: Form3_2_ThiDua_CaNhan, Form6_2_CaiDat_DanhSachDonVi
// 31. Biến Module_TaiKhoan.TenTaiKhoan_RAM được dùng ở 65 tệp: Form1_2_HeThong_DangKyTaiKhoan, Form1_5_HeThong_KhungChinh, Form1_6_HeThong_TrangChu,
//       Form1_7_HeThong_ThongTinNguoiDung, Form1_8_HeThong_TaiKhoanDaDangKy, Form1_9_HeThong_NhatKy, Form2_2_PhanLoai_DanhSach,
//       Form2_3_PhanLoai_NhapCBCS, Form2_5_PhanLoai_LamMoiKetQua, Form2_6_PhanLoai_XuatSangThongKe, Form2_10_PhanLoai_CBCSTrongDienQuanLy,
//       Form2_11_PhanLoai_TraCuuThiDuaGanDay, Form3_2_ThiDua_CaNhan, Form3_3_ThiDua_TapThe, Form3_4_ThiDua_CaNhanNamCu, Form3_5_ThiDua_TapTheNamCu,
//       Form3_6_ThiDua_XemTapTheNamCu, Form3_7_ThiDua_HoSoCBCS, Form3_8_ThiDua_KetQuaTuan, Form3_9_ThiDua_TinhPhanLoaiThang,
//       Form3_10_ThiDua_XuatExcelTinhToan, Form3_11_ThiDua_XoaDuLieuThang, Form3_12_ThiDua_XoaThongKeNangCao, Form3_13_ThiDua_DongBoNamTruoc,
//       Form3_14_ThiDua_QuanLyQuyetDinh, Form3_15_ThiDua_NapQuyetDinh, Form4_2_KhenThuong_CaNhan, Form4_3_KhenThuong_TapThe,
//       Form4_4_KhenThuong_CaNhanNamCu, Form4_5_KhenThuong_TapTheNamCu, Form4_6_KhenThuong_ChiTiet, Form5_2_BaNhat_QuanLy, Form5_3_BaNhat_SoVang,
//       Form5_4_BaNhat_TomTatThanhTich, Form6_1_CaiDat_TrangChinh, Form6_2_CaiDat_DanhSachDonVi, Form6_3_CaiDat_DonViTrucThuoc,
//       Form6_5_CaiDat_ChiHuyKyDuyet, Form6_6_CaiDat_TinhThanhPho, Form6_7_CaiDat_LichXet, Form6_8_CaiDat_TyLeQuyDinhE29,
//       Form6_9_CaiDat_TyLeBanChiHuy, Form6_10_CaiDat_TyLeBaNhat, Form6_11_CaiDat_TyLeXetThiDuaNam, Form6_12_CaiDat_BoQuaCanhBaoTyLe,
//       Form7_1_CongCu_SucKhoeCSDL, Form7_2_CongCu_CauHinhCSDL, Form7_3_CongCu_ChuyenGiaoDuLieu, Form7_4_CongCu_XuatTepPdf, Module_BaNhat,
//       Module_ExcelAnToan, Module_GiaoDien_1_6_HeThong_TrangChu, Module_GiaoDien_7_4_CongCu_XuatTepPdf, Module_HeThong, Module_HoTroLuuDataTheoNamCu,
//       Module_KhoiTaoCSDL, Module_ManifestCSDL, Module_NapKetQuaTuDonVi, Module_NhatKy, Module_SaoLuuKhoiPhucKhenThuong, Module_ThiDuaTapThe,
//       Module_TrangThaiHeThong, Module_XuatBienBan, Module_XuatNhapDuLieuThiDua, Module_XuatPhanLoai
// 32. Hàm Module_TaiKhoan.ThongBaoPhienBanThayDoi được gọi ở 1 tệp: Form6_1_CaiDat_TrangChinh
// 33. Hàm Module_TaiKhoan.XacDinhTenTieuDoan được gọi ở 2 tệp: Form2_8_PhanLoai_PhanTichQuanSo, Form6_2_CaiDat_DanhSachDonVi
// 34. Hàm Module_TaiKhoan.XoaBoDemPhienBan được gọi ở 2 tệp: Form1_5_HeThong_KhungChinh, Form6_1_CaiDat_TrangChinh
// 35. Biến OnDatabaseChanged được dùng ở 2 tệp: Form1_6_HeThong_TrangChu, Form2_2_PhanLoai_DanhSach
// 36. Hằng TenFileDBBrowserSQLite được dùng ở 1 tệp: Form7_2_CongCu_CauHinhCSDL
// 37. Hằng TenThuMucCongCuQuanLyCSDL được dùng ở 1 tệp: Form7_2_CongCu_CauHinhCSDL
// 38. Thuộc tính ThuMucBackupCongCuQuanLyCSDL được dùng ở 1 tệp: Form7_2_CongCu_CauHinhCSDL
// 39. Biến ThuMucCoSoDuLieu được dùng ở 6 tệp: Form1_6_HeThong_TrangChu, Form7_1_CongCu_SucKhoeCSDL, Module_ChuyenGiaoThuMucLuuTru, Module_HeThong,
//       Module_KhoiTaoCSDL, Module_ManifestCSDL
// 40. Thuộc tính ThuMucCongCuQuanLyCSDL được dùng ở 1 tệp: Form7_2_CongCu_CauHinhCSDL
// 41. Thuộc tính ThuMucDatabaseBackup được dùng ở 1 tệp: Module_HeThong
// 42. Thuộc tính ThuMucHuongDan được dùng ở 1 tệp: Form7_5_CongCu_HuongDanPDF
// 43. Thuộc tính ThuMucLichSuThiDua được dùng ở 12 tệp: Form2_11_PhanLoai_TraCuuThiDuaGanDay, Form3_1_ThiDua_Vo, Form3_4_ThiDua_CaNhanNamCu,
//       Form3_5_ThiDua_TapTheNamCu, Form3_13_ThiDua_DongBoNamTruoc, Form6_1_CaiDat_TrangChinh, Module_ChuyenGiaoThuMucLuuTru,
//       Module_HoTroLuuDataTheoNamCu, Module_KhoiTaoCSDL, Module_ManifestCSDL, Module_QuyetDinhThiDua, Module_TenCotKhongDau
// 44. Biến ToiCanChuIVMeoCam1 được dùng ở 1 tệp: Module_BaoMatAES
// 45. Biến ToiCanChuIVMeoCam2 được dùng ở 1 tệp: Module_BaoMatAES
// 46. Biến ToiYeuMeoCam1 được dùng ở 2 tệp: Module_BaoMatAES, Module_KhoiTaoCSDL
// 47. Biến ToiYeuMeoCam2 được dùng ở 1 tệp: Module_BaoMatAES
// 48. Hàm XinTraLaiThoiGianNapKeyBase64 được gọi ở 1 tệp: Program
// 49. Hàm XoaCacheAvatarToanCuc được gọi ở 2 tệp: Form1_2_HeThong_DangKyTaiKhoan, Form1_7_HeThong_ThongTinNguoiDung
// HẾT TÓM TẮT MODULE Module_DanduongGPS
///Phiên bản 3 – ổn định dài hạn: nạp khóa an toàn đa luồng, không cấp phát khi giải mã ma trận, mở SQLite không khóa tệp, ghi tệp nguyên tử
///
using Microsoft.Data.Sqlite;
using System.Diagnostics;
using System.Globalization;
namespace PhanMemThiDua2026
{
    internal static class Module_DanduongGPS
    {
        // Lê Trung Kiên -  Yêu mèo cam
        // ===================== TÊN / ĐƯỜNG DẪN (tính 1 lần, không Path.Combine lặp lại mỗi lần truy cập) =====================
        public const string TenThuMucCongCuQuanLyCSDL = "CongCuQuanLyCSDL";
        public const string TenFileDBBrowserSQLite = "DB Browser for SQLite.exe";
        private const string TEN_THU_MUC_HUONG_DAN = "HuongDanSuDung";
        private const string TEN_FILE_HUONG_DAN_INDEX = "HuongDanSuDung.html";
        private const string TEN_THU_MUC_BACKUP = "Database Backup";
        private const string HAU_TO_TAM = ".tmp";
        // LƯU Ý THỨ TỰ: static field/property khởi tạo theo đúng thứ tự khai báo, ThuMucCoSoDuLieu phải đứng trước các đường dẫn dẫn xuất.
        public static readonly string ThuMucCoSoDuLieu = Path.Combine(AppContext.BaseDirectory, "Database");
        // Đường dẫn toàn cục của thư mục lịch sử thi đua năm
        public static string ThuMucLichSuThiDua { get; } = Path.Combine(ThuMucCoSoDuLieu, "LuuTruThiDua_LichSu");
        public static string ThuMucHuongDan { get; } = Path.Combine(ThuMucCoSoDuLieu, TEN_THU_MUC_HUONG_DAN);
        public static string FileHuongDanIndex { get; } = Path.Combine(ThuMucHuongDan, TEN_FILE_HUONG_DAN_INDEX);
        public static string ThuMucCongCuQuanLyCSDL { get; } = Path.Combine(ThuMucCoSoDuLieu, TenThuMucCongCuQuanLyCSDL);
        public static string ThuMucDatabaseBackup { get; } = Path.Combine(AppContext.BaseDirectory, TEN_THU_MUC_BACKUP);
        public static string ThuMucBackupCongCuQuanLyCSDL { get; } = Path.Combine(ThuMucDatabaseBackup, TenThuMucCongCuQuanLyCSDL);
        public static string DuongDanDBBrowserSQLite { get; } = Path.Combine(ThuMucCongCuQuanLyCSDL, TenFileDBBrowserSQLite);
        public static string DuongDanCSDL1 { get; private set; } = string.Empty;
        public static string DuongDanCSDL2 { get; private set; } = string.Empty;
        public static string DuongDanCSDL3 { get; private set; } = string.Empty;
        public static string DuongDanCSDL4 { get; private set; } = string.Empty;
        public static string DuongDanCSDL4ex { get; private set; } = string.Empty;
        /// <summary>Cảnh báo môi trường (vd: thư mục dữ liệu không ghi được). Null nếu không có vấn đề. Giao diện có thể hiển thị để chẩn đoán.</summary>
        public static string? CanhBaoMoiTruong { get; private set; }
        /// <summary>Thư mục dữ liệu không tạo/ghi được (Program.ShowEnvironmentWarning dựa vào cờ này, không dò câu chữ).</summary>
        public static bool LoiQuyenGhiThuMuc { get; private set; }
        /// <summary>Nối thêm cảnh báo (nhiều sự cố cùng lúc thì giữ đủ, không ghi đè).</summary>
        private static void ThemCanhBao(string noiDung) =>
            CanhBaoMoiTruong = string.IsNullOrEmpty(CanhBaoMoiTruong) ? noiDung : CanhBaoMoiTruong + "\n" + noiDung;
        // ===================== KHÓA MÃ HÓA =====================
        // volatile: 4 trường *_KeyMaHoa được đọc không khóa ở nhiều luồng (double-checked locking). Trên ARM64 (Windows on ARM)
        // nếu thiếu volatile, luồng khác có thể thấy "cờ hiệu" đã gán nhưng các khóa còn lại chưa hiển thị.
        public static volatile string ToiCanChuIVMeoCam1_KeyMaHoa = string.Empty;
        public static volatile string ToiCanChuIVMeoCam2_KeyMaHoa = string.Empty;
        public static volatile string ToiYeuMeoCam1_KeyMaHoa = string.Empty;
        public static volatile string ToiYeuMeoCam2_KeyMaHoa = string.Empty;
        public static string ToiCanChuIVMeoCam1 = string.Empty;
        public static string ToiCanChuIVMeoCam2 = string.Empty;
        public static string ToiYeuMeoCam1 = string.Empty;
        public static string ToiYeuMeoCam2 = string.Empty;
        public static Action? OnDatabaseChanged;
        private static readonly Lock _lock = new();
        // KHÓA KHÔNG CÒN NẰM TRONG .EXE: 4 thành phần khóa được đọc từ key cấp riêng cho máy này
        // (Module_TepKhoa: Database\KhoaBaoMat\PhanMemThiDua2026.pmtdkey + bản dự phòng trong "Database Backup").
        // Giá trị trong tệp giữ nguyên khóa cũ => dữ liệu cũ, bản sao lưu, ServiceData không bị ảnh hưởng.
        private static string Base64Utf8(string s) => Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(s));
        public static void XinTraLaiThoiGianNapKeyBase64()
        {
            if (!string.IsNullOrEmpty(ToiCanChuIVMeoCam1_KeyMaHoa)) return;
            lock (_lock)
            {
                if (!string.IsNullOrEmpty(ToiCanChuIVMeoCam1_KeyMaHoa)) return;
                try
                {
                    var bo = Module_TepKhoa.Nap()
                        ?? throw new InvalidOperationException(Module_TepKhoa.LoiGanNhat ?? "Không nạp được tệp khóa");
                    // Giữ đúng dạng trung gian cũ (Base64) để LoiChaoTuSiberia() giải ra y hệt giá trị trước đây
                    string k1 = Base64Utf8(bo.IV1);
                    string k2 = Base64Utf8(bo.IV2);
                    string k3 = Base64Utf8(bo.Khoa1);
                    string k4 = Base64Utf8(bo.Khoa2);
                    if (string.IsNullOrEmpty(k1) || string.IsNullOrEmpty(k2) ||
                        string.IsNullOrEmpty(k3) || string.IsNullOrEmpty(k4))
                    {
                        throw new InvalidOperationException("Key giải mã bị lỗi");
                    }
                    // CHỈ GÁN KHI DỮ LIỆU ĐÃ OK. Bản gốc gán k1 (chính là "cờ hiệu" mà các luồng khác kiểm tra để thoát sớm) ĐẦU TIÊN
                    // nên luồng khác có thể thấy k1 đã có và dùng k2..k4 còn rỗng. Nay gán k1 CUỐI CÙNG.
                    ToiCanChuIVMeoCam2_KeyMaHoa = k2;
                    ToiYeuMeoCam1_KeyMaHoa = k3;
                    ToiYeuMeoCam2_KeyMaHoa = k4;
                    ToiCanChuIVMeoCam1_KeyMaHoa = k1;
                }
                catch (Exception ex)
                {
                    Debug.WriteLine("[Lỗi KEY]: " + ex.Message);
                    // FAIL SAFE: xóa cờ hiệu trước
                    ToiCanChuIVMeoCam1_KeyMaHoa = string.Empty;
                    ToiCanChuIVMeoCam2_KeyMaHoa = string.Empty;
                    ToiYeuMeoCam1_KeyMaHoa = string.Empty;
                    ToiYeuMeoCam2_KeyMaHoa = string.Empty;
                }
            }
        }
        public static void LoiChaoTuSiberia()
        {
            lock (_lock)
            {
                // Bản gốc chỉ kiểm tra khóa số 1; nay kiểm tra đủ 4 khóa trước khi giải
                string k1 = ToiCanChuIVMeoCam1_KeyMaHoa, k2 = ToiCanChuIVMeoCam2_KeyMaHoa;
                string k3 = ToiYeuMeoCam1_KeyMaHoa, k4 = ToiYeuMeoCam2_KeyMaHoa;
                if (string.IsNullOrEmpty(k1) || string.IsNullOrEmpty(k2) ||
                    string.IsNullOrEmpty(k3) || string.IsNullOrEmpty(k4))
                    return;
                try
                {
                    // Tính đủ 4 giá trị vào biến cục bộ rồi mới gán: không để lại trạng thái "nửa vời"
                    string a = Module_BaoMatAES.XuanVeOHokkaido(k1).Trim();
                    string b = Module_BaoMatAES.XuanVeOHokkaido(k2).Trim();
                    string c = Module_BaoMatAES.XuanVeOHokkaido(k3).Trim();
                    string d = Module_BaoMatAES.XuanVeOHokkaido(k4).Trim();
                    ToiCanChuIVMeoCam1 = a;
                    ToiCanChuIVMeoCam2 = b;
                    ToiYeuMeoCam1 = c;
                    ToiYeuMeoCam2 = d;
                }
                catch (Exception ex)
                {
                    Debug.WriteLine("[Lỗi nạp khóa gốc]: " + ex.Message);
                    ToiCanChuIVMeoCam1 = ToiCanChuIVMeoCam2 = ToiYeuMeoCam1 = ToiYeuMeoCam2 = string.Empty;
                }
            }
        }
        /// <summary>true khi cả 4 khóa gốc đã được nạp. Nơi dùng khóa để mã hóa/giải mã tệp nên kiểm tra trước khi chạy.</summary>
        public static bool KhoaDaSanSang =>
            !string.IsNullOrEmpty(ToiCanChuIVMeoCam1) && !string.IsNullOrEmpty(ToiCanChuIVMeoCam2) &&
            !string.IsNullOrEmpty(ToiYeuMeoCam1) && !string.IsNullOrEmpty(ToiYeuMeoCam2);
        /// <summary>Nạp khóa nếu chưa nạp (idempotent, an toàn đa luồng, gọi nhiều lần không sao).</summary>
        public static void DamBaoKhoaDaNap()
        {
            if (KhoaDaSanSang) return;
            XinTraLaiThoiGianNapKeyBase64();
            LoiChaoTuSiberia();
        }
        // ===================== TIỆN ÍCH SQLITE DÙNG CHUNG =====================
        /// <summary>
        /// Mở kết nối đọc ngắn hạn tới CSDL SQLite.
        /// - Mode=ReadWrite (KHÔNG Create): tệp bị mất giữa lúc kiểm tra và lúc mở sẽ báo lỗi thay vì âm thầm tạo ra tệp .db rỗng 0 byte.
        /// - Pooling=false: Dispose là đóng hẳn tệp. Mặc định Microsoft.Data.Sqlite giữ kết nối trong pool nên tệp .db vẫn bị khóa,
        ///   khiến thao tác sao lưu / khôi phục / ghi đè tệp CSDL báo "tệp đang được sử dụng".
        /// </summary>
        internal static SqliteConnection MoKetNoiDoc(string dbPath)
            => Module_KetNoiCSDL.MoKetNoi(dbPath, khongTaoMoi: true, pooling: false);
        // ===================== THƯ MỤC HƯỚNG DẪN =====================
        public static void DamBaoThuMucHuongDan() => Directory.CreateDirectory(ThuMucHuongDan);   // idempotent, không cần kiểm tra Exists
        public static void DamBaoHuongDanIndex()
        {
            Directory.CreateDirectory(ThuMucHuongDan);
            // Tệp 0 byte (do mất điện lúc chép) coi như chưa có — bản gốc chỉ File.Exists nên tệp rỗng tồn tại mãi
            if (CoDuLieu(FileHuongDanIndex))
                return;
            string fileGoc = Path.Combine(ThuMucDatabaseBackup, TEN_THU_MUC_HUONG_DAN, TEN_FILE_HUONG_DAN_INDEX);
            if (!File.Exists(fileGoc))
            {
                Debug.WriteLine("Không tìm thấy file hướng dẫn gốc!");
                return;
            }
            SaoChepAnToan(fileGoc, FileHuongDanIndex);
        }
        /// <summary>Chép qua tệp tạm rồi Move thay thế: ngắt giữa chừng không để lại tệp đích rỗng/cụt.</summary>
        private static void SaoChepAnToan(string nguon, string dich)
        {
            string tam = dich + HAU_TO_TAM;
            try
            {
                XoaTepBestEffort(tam);
                File.Copy(nguon, tam, true);
                ThaoGoReadOnly(tam);        // tệp nguồn trong Database Backup bị gắn ReadOnly, bản chép thừa hưởng thuộc tính đó
                ThaoGoReadOnly(dich);
                File.Move(tam, dich, true);
            }
            finally
            {
                XoaTepBestEffort(tam);
            }
        }
        private static void ThaoGoReadOnly(string path)
        {
            try
            {
                if (File.Exists(path))
                {
                    var attr = File.GetAttributes(path);
                    if ((attr & FileAttributes.ReadOnly) != 0)
                        File.SetAttributes(path, attr & ~FileAttributes.ReadOnly);
                }
            }
            catch { }
        }
        private static void XoaTepBestEffort(string path)
        {
            try
            {
                if (File.Exists(path))
                {
                    ThaoGoReadOnly(path);
                    File.Delete(path);
                }
            }
            catch { }
        }
        // ===================== CACHE AVATAR TOÀN CỤC =====================
        public static Image? CachedAvatarAdmin = null;
        public static readonly Lock AvatarLock = new();
        public static void XoaCacheAvatarToanCuc()
        {
            lock (AvatarLock)
            {
                CachedAvatarAdmin?.Dispose();
                CachedAvatarAdmin = null;
            }
        }
        // ===================== HÀNH TRÌNH KHỞI ĐỘNG =====================
        public static async Task HanhTrinhToiColombiaAsync()
        {
            TaoThuMucNeuChuaCo();
            KiemTraQuyenGhiThuMucDuLieu();
            // Khóa phải sẵn sàng TRƯỚC khi khôi phục CSDL: Module_KhoiTaoCSDL dựng khóa AES từ ToiYeuMeoCam1.
            // Khóa rỗng sẽ giải mã ra tệp rác. Idempotent nên không ảnh hưởng nếu nơi khác đã nạp rồi.
            DamBaoKhoaDaNap();
            if (!KhoaDaSanSang)
            {
                ThemCanhBao("Không nạp được khóa mã hóa hệ thống.");
                // DỪNG tại đây: khôi phục/đồng bộ CSDL bằng khóa rỗng sẽ tạo ra tệp không giải mã được.
                return;
            }
            // ConfigureAwait(false): phần việc còn lại (kiểm tra tệp, chép hướng dẫn, ghi nhật ký SQLite) là I/O đĩa,
            // không được chạy lại trên luồng giao diện vì sẽ gây khựng trên máy ổ HDD/cấu hình yếu.
            await Module_KhoiTaoCSDL.BinhMinhOSantoriniAsync().ConfigureAwait(false);
            NapLaiDuongDan();
            try
            {
                DamBaoThuMucHuongDan();
                DamBaoHuongDanIndex();
            }
            catch (Exception ex)
            {
                // Bản gốc để lỗi chép tệp hướng dẫn làm sập cả hành trình khởi động
                Debug.WriteLine("[HanhTrinh] Lỗi chuẩn bị hướng dẫn: " + ex.Message);
            }
            try
            {
                if (KiemTraTrangThaiSanSangCuaHeThongCSDL())
                {
                    var cau = ChonCauNhatKyKhoiDong();
                    Module_NhatKy.GhiNhatKy(
                        taiKhoan: string.IsNullOrWhiteSpace(Module_TaiKhoan.TenTaiKhoan_RAM) ? "System (Quyền cao nhất)" : Module_TaiKhoan.TenTaiKhoan_RAM,
                        hanhDong: cau.HanhDong,
                        ghiChu: cau.GhiChu
                    );
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
            }
        }
        /// <summary>Xác định lại đường dẫn các CSDL (rỗng nếu tệp không có dữ liệu). Gọi lại sau khi khôi phục/ghi đè tệp CSDL trong lúc chương trình đang chạy.</summary>
        public static void NapLaiDuongDan()
        {
            DuongDanCSDL1 = ConDuongToLua("csdl1.db");
            DuongDanCSDL2 = ConDuongToLua("csdl2.db");
            DuongDanCSDL3 = ConDuongToLua("csdl3.db");
            DuongDanCSDL4 = ConDuongToLua("csdl4.db");
            DuongDanCSDL4ex = ConDuongToLua("csdlex.xlsx");
            // CSDL cũ (bản dự phòng gốc, bản sao lưu, khôi phục...) còn tên cột có dấu => đổi về tên không dấu trước khi dùng
            Module_TenCotKhongDau.ChuanHoaTatCa();
            // Rồi mới tạo bảng còn thiếu (CSDL bản cũ): phải sau bước đổi tên để bảng mới trống không chặn dữ liệu cũ
            Module_DamBaoCauTruc.DamBaoTatCa();
        }
        // ===================== NHẬT KÝ KHỞI ĐỘNG =====================
        private static readonly (string HanhDong, string GhiChu)[] _cauNhatKyKhoiDong =
        {
            ("Khởi tạo dữ liệu thành công!", "Kết luận: Dữ liệu đã được xác nhận và sẵn sàng sử dụng."),
            ("Hoàn tất kiểm tra hệ thống!", "Kết luận: Các thành phần cần thiết đã đáp ứng yêu cầu."),
            ("Xác nhận môi trường hoạt động!", "Kết luận: Sẵn sàng khởi động"),
            ("Thiết lập phiên làm việc thành công!", "Kết luận: Các bước chuẩn bị ban đầu đã hoàn tất."),
            ("Hoàn tất xác thực dữ liệu!", "Kết luận: Quyền truy cập được kiểm tra theo cấu hình hiện hành."),
            ("Khởi tạo chức năng nghiệp vụ!", "Kết luận: Hệ thống đã chuyển sang trạng thái hoạt động."),
            ("Hoàn thành quy trình khởi động!", "Kết luận: Phần mềm sẵn sàng tiếp nhận thao tác người dùng.")
        };
        // "Túi xáo trộn": chọn ngẫu nhiên không lặp cho đến khi dùng hết cả 7 câu (thay cho LINQ + nối chuỗi + HashSet mỗi lần gọi).
        private static readonly Lock _khoaNhatKy = new();
        private static int[]? _thuTuNhatKy;
        private static int _viTriNhatKy;
        private static int _cuoiCungNhatKy = -1;
        private static (string HanhDong, string GhiChu) ChonCauNhatKyKhoiDong()
        {
            lock (_khoaNhatKy)
            {
                int n = _cauNhatKyKhoiDong.Length;
                if (_thuTuNhatKy == null || _viTriNhatKy >= n)
                {
                    var thuTu = _thuTuNhatKy ??= new int[n];
                    for (int i = 0; i < n; i++) thuTu[i] = i;
                    for (int i = n - 1; i > 0; i--)   // Fisher–Yates
                    {
                        int j = Random.Shared.Next(i + 1);
                        (thuTu[i], thuTu[j]) = (thuTu[j], thuTu[i]);
                    }
                    // Không để câu đầu của vòng mới trùng câu cuối của vòng trước
                    if (n > 1 && thuTu[0] == _cuoiCungNhatKy)
                        (thuTu[0], thuTu[1]) = (thuTu[1], thuTu[0]);
                    _viTriNhatKy = 0;
                }
                int chon = _thuTuNhatKy[_viTriNhatKy++];
                _cuoiCungNhatKy = chon;
                return _cauNhatKyKhoiDong[chon];
            }
        }
        // ===================== THƯ MỤC / TỆP =====================
        private static void TaoThuMucNeuChuaCo()
        {
            try
            {
                Directory.CreateDirectory(ThuMucCoSoDuLieu);     // idempotent
                Directory.CreateDirectory(ThuMucLichSuThiDua);
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[TaoThuMucNeuChuaCo] " + ex.Message);
                LoiQuyenGhiThuMuc = true;
                ThemCanhBao("Không tạo được thư mục dữ liệu: " + ex.Message);
            }
        }
        /// <summary>
        /// Phần mềm lưu dữ liệu cạnh tệp chạy. Nếu cài vào nơi chỉ đọc (vd Program Files với người dùng thường) mọi thao tác ghi sẽ lỗi khó hiểu;
        /// thử ghi 1 tệp tạm tự xóa để phát hiện sớm và ghi lại cảnh báo rõ ràng.
        /// </summary>
        private static void KiemTraQuyenGhiThuMucDuLieu()
        {
            try
            {
                string thu = Path.Combine(ThuMucCoSoDuLieu, ".probe_" + Guid.NewGuid().ToString("N"));
                using (new FileStream(thu, FileMode.CreateNew, FileAccess.Write, FileShare.None, 1, FileOptions.DeleteOnClose)) { }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[KiemTraQuyenGhi] " + ex.Message);
                LoiQuyenGhiThuMuc = true;
                ThemCanhBao("Thư mục dữ liệu không có quyền ghi: " + ThuMucCoSoDuLieu);
            }
        }
        /// <summary>Tệp tồn tại và khác 0 byte.</summary>
        private static bool CoDuLieu(string path)
        {
            try
            {
                if (string.IsNullOrEmpty(path)) return false;
                var fi = new FileInfo(path);
                return fi.Exists && fi.Length > 0;
            }
            catch
            {
                return false;
            }
        }
        private static string ConDuongToLua(string tenFile)
        {
            string path = Path.Combine(ThuMucCoSoDuLieu, tenFile);
            return CoDuLieu(path) ? path : string.Empty;   // tệp 0 byte coi như chưa có (nhất quán với Module_KhoiTaoCSDL)
        }
        public static bool KiemTraTrangThaiSanSangCuaHeThongCSDL()
        {
            return
                CoDuLieu(DuongDanCSDL1) &&
                CoDuLieu(DuongDanCSDL2) &&
                CoDuLieu(DuongDanCSDL3) &&
                CoDuLieu(DuongDanCSDL4);
        }
    }
    internal static class Module_TaiKhoan
    {
        public static string TenTaiKhoan_RAM = string.Empty;
        /// <summary>Giải mã không bao giờ ném lỗi / không bao giờ trả null.</summary>
        private static string GiaiMaAnToan(string? giaTri)
        {
            if (string.IsNullOrWhiteSpace(giaTri)) return string.Empty;
            try { return Module_BaoMatAES.GiaiMa(giaTri) ?? string.Empty; }
            catch { return string.Empty; }
        }
        public static bool NapTaiKhoanTuCSDL(int id = 1)
        {
            string ten = string.Empty;
            try
            {
                string dbPath = Module_DanduongGPS.DuongDanCSDL1;
                if (!string.IsNullOrWhiteSpace(dbPath))
                {
                    using var conn = Module_DanduongGPS.MoKetNoiDoc(dbPath);
                    using var cmd = conn.CreateCommand();
                    cmd.CommandText = "SELECT TenTaiKhoan FROM Admin WHERE ID = @id LIMIT 1";
                    cmd.Parameters.Add("@id", SqliteType.Integer).Value = id;
                    using var rd = cmd.ExecuteReader(System.Data.CommandBehavior.SingleRow);
                    if (rd.Read())
                        ten = Module_BaoMatAES.GiaiMa_CSDL1(rd.IsDBNull(0) ? null : rd.GetString(0), OCSDL1.TenTaiKhoan);
                }
            }
            catch
            {
                ten = string.Empty;
            }
            // Giải mã thất bại (sai khóa/dữ liệu hỏng) trả "" => coi là chưa nạp được. Mật khẩu KHÔNG nạp vào RAM: không nơi nào cần.
            bool ok = !string.IsNullOrWhiteSpace(ten);
            TenTaiKhoan_RAM = ok ? ten : string.Empty;
            return ok;
        }
        public static string LayThongTinPhienBanVaToken()
        {
            try
            {
                string phienBan = Module_PhienBan.SoftwareVersion;
                string ngayCapNhat = Module_PhienBan.NgayThangNamCapNhat;
                string tokenGiaiMa;
                string csdlPath = Module_DanduongGPS.DuongDanCSDL1;
                if (!string.IsNullOrEmpty(csdlPath) && File.Exists(csdlPath))
                {
                    // Chỉ hiển thị DẤU VÂN TAY (vd "A3F9-12C0"), không còn hiện chuỗi Token đã mã hóa:
                    // chuỗi đó giải mã được bằng chính phần mềm nên lộ ra màn hình đăng nhập là lộ Token gốc.
                    string dauVanTay = Module_TokenCSDL.LayDauVanTay();
                    tokenGiaiMa = string.IsNullOrEmpty(dauVanTay) ? "Chưa thiết lập Token" : dauVanTay;
                }
                else { tokenGiaiMa = "Không tìm thấy cơ sở dữ liệu"; }
                return "THÔNG TIN PHẦN MỀM\n\n" +
                       $"Ngày khởi công: 07/11/2025\n" +
                       $"Môi trường phát triển: Visual Studio 2022 + Visual Studio 2026\n" +
                       $"Admin - Nhóm phát triển: TrungKien\n" +
                       $"Phiên bản hiện tại số: {phienBan}\n" +
                       $"Ngày cập nhật: {ngayCapNhat}\n\n" +
                       "Bảo mật:\n" +
                       "- Dữ liệu được mã hóa khi lưu trữ.\n" +
                       "- Hệ thống hoạt động nội bộ.\n\n" +
                       $"Token hệ thống: {tokenGiaiMa}";
            }
            catch { return "Không thể lấy thông tin phần mềm."; }
        }
        // Chuỗi phiên bản đọc được gần nhất (theo đường dẫn CSDL2), dùng khi một lần đọc bị lỗi.
        private static volatile Tuple<string, string>? _phienBanDocDuoc;
        /// <summary>
        /// Chuỗi phiên bản ("" = chưa đặt => CBCS). Một lần đọc lỗi (CSDL đang khóa, đang được thay tệp...) trả giá trị đọc được
        /// gần nhất: trả "" thì phần mềm đang chạy Tân binh / Học viên sẽ đọc và ghi nhầm sang bảng CBCS.
        /// </summary>
        public static string LayPhienBanPhanMem() => LayPhienBanPhanMem(out _);
        private static string LayPhienBanPhanMem(out bool docDuoc)
        {
            string db = Module_DanduongGPS.DuongDanCSDL2 ?? "";
            string? moi = DocPhienBan(db);
            docDuoc = moi != null;
            if (moi != null)
            {
                _phienBanDocDuoc = Tuple.Create(db, moi);
                return moi;
            }
            var cu = _phienBanDocDuoc;
            return cu != null && string.Equals(cu.Item1, db, StringComparison.OrdinalIgnoreCase) ? cu.Item2 : "";
        }
        /// <summary>null = không đọc được (khác với "" = đọc được nhưng chưa đặt phiên bản).</summary>
        private static string? DocPhienBan(string db)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(db) || !File.Exists(db)) return null;
                using var cn = Module_DanduongGPS.MoKetNoiDoc(db);
                using var cmd = cn.CreateCommand();
                // Ưu tiên dòng ID = 1 (dòng trang Cài đặt đọc/ghi); CSDL cũ không có dòng đó thì vẫn lấy dòng đang có (không tự về CBCS)
                cmd.CommandText = "SELECT DoiTuong FROM PhienBan_DoiTuong ORDER BY (ID = 1) DESC, ID LIMIT 1";
                object? result = cmd.ExecuteScalar();
                if (result == null || result == DBNull.Value) return "";
                string chuoi = (Convert.ToString(result, CultureInfo.InvariantCulture) ?? "").Trim();
                if (chuoi.Length == 0) return "";
                // Chữ rõ (không mã hóa) thì dùng nguyên văn - cùng cách trang Cài đặt hiển thị, để 2 nơi không báo 2 chế độ khác nhau
                string doiTuong = GiaiMaAnToan(chuoi).Trim();
                if (doiTuong.Length == 0 && !Module_BaoMatAES.LaChuoiMa(chuoi)) doiTuong = chuoi;
                if (doiTuong.Length == 0 && Module_BaoMatAES.LaChuoiMa(chuoi)) return null;   // có dữ liệu nhưng không giải mã được
                if (doiTuong.Equals(Module_CheDoDoiTuong.TEN_TANBINH, StringComparison.OrdinalIgnoreCase))
                    return "Phần mềm: " + Module_CheDoDoiTuong.TEN_TANBINH;
                if (doiTuong.Equals(Module_CheDoDoiTuong.TEN_HOCVIEN, StringComparison.OrdinalIgnoreCase))
                    return "Phần mềm: " + Module_CheDoDoiTuong.TEN_HOCVIEN;
                if (doiTuong.Equals(Module_CheDoDoiTuong.TEN_CBCS, StringComparison.OrdinalIgnoreCase))
                    return "Phần mềm: " + Module_CheDoDoiTuong.TEN_CBCS;
                return "";
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[LayPhienBanPhanMem] " + ex.Message);
                return null;
            }
        }
        // ===================== CHẾ ĐỘ ĐỐI TƯỢNG + BẢNG DANH SÁCH =====================
        // CBCS -> DanhSach_CBCS, Tân binh -> DanhSach_TanBinh, Học viên -> DanhSach_HocVien (tên bảng: Module_CheDoDoiTuong).
        public static string BANG_DANHSACH_CBCS => Module_CheDoDoiTuong.DanhSach(CheDoDoiTuong.CBCS);
        // Bộ đệm theo đường dẫn CSDL2: tránh đọc + giải mã PhienBan_DoiTuong ở mỗi câu truy vấn.
        // Tự làm mới khi đổi CSDL2 hoặc khi phát sự kiện đổi phiên bản (ThongBaoPhienBanThayDoi / ThongBaoDoiTuongPhanMemThayDoi).
        // Thêm hạn 5 giây: khôi phục / chuyển giao CSDL ghi đè tệp cùng đường dẫn vẫn tự nhận đúng phiên bản mới.
        private static volatile Tuple<string, CheDoDoiTuong, long>? _cacheCheDo;
        private const long HAN_BO_DEM_PHIEN_BAN_MS = 5000;
        private static int _lanXoaBoDemPhienBan;
        /// <summary>Chế độ đang chạy: CBCS / Tân binh / Học viên (có bộ đệm). Lần đầu gặp chế độ nào thì tự tạo đủ bảng của chế độ đó.</summary>
        public static CheDoDoiTuong CheDoHienTai
        {
            get
            {
                string db = Module_DanduongGPS.DuongDanCSDL2 ?? "";
                long now = Environment.TickCount64;
                var c = _cacheCheDo;
                if (c != null && now - c.Item3 < HAN_BO_DEM_PHIEN_BAN_MS && string.Equals(c.Item1, db, StringComparison.OrdinalIgnoreCase)) return c.Item2;
                int lanXoa = Volatile.Read(ref _lanXoaBoDemPhienBan);
                var cheDo = Module_CheDoDoiTuong.TuChuoi(LayPhienBanPhanMem(out bool docDuoc));
                Module_CheDoDoiTuong.DamBaoBang(cheDo, db, Module_DanduongGPS.DuongDanCSDL4);
                // Không nhớ kết quả của lần đọc lỗi, cũng không nhớ kết quả đọc TRƯỚC lúc người dùng đổi chế độ
                // (luồng nền đọc chậm sẽ ghi chế độ cũ đè lên bộ đệm vừa xóa).
                if (docDuoc)
                {
                    var moi = Tuple.Create(db, cheDo, now);
                    _cacheCheDo = moi;
                    if (lanXoa != Volatile.Read(ref _lanXoaBoDemPhienBan)) Interlocked.CompareExchange(ref _cacheCheDo, null, moi);
                }
                return cheDo;
            }
        }
        /// <summary>
        /// Nhóm "xét theo tuần" (Tân binh HOẶC Học viên): dùng chung logic nghiệp vụ, KHÔNG dùng để chọn tên bảng
        /// (tên bảng luôn lấy qua Module_CheDoDoiTuong).
        /// </summary>
        public static bool LaPhienBanTanBinh() => CheDoHienTai != CheDoDoiTuong.CBCS;
        /// <summary>Đúng chế độ Học viên.</summary>
        public static bool LaPhienBanHocVien() => CheDoHienTai == CheDoDoiTuong.HocVien;
        /// <summary>"tân binh" hoặc "học viên" (chữ thường) theo phiên bản đang chạy.</summary>
        public static string TenTB_Thuong => LaPhienBanHocVien() ? "học viên" : "tân binh";
        /// <summary>"Tân binh" hoặc "Học viên".</summary>
        public static string TenTB_Hoa => LaPhienBanHocVien() ? "Học viên" : "Tân binh";
        /// <summary>"Tân Binh" hoặc "Học Viên".</summary>
        public static string TenTB_TieuDe => LaPhienBanHocVien() ? "Học Viên" : "Tân Binh";
        /// <summary>"TÂN BINH" hoặc "HỌC VIÊN".</summary>
        public static string TenTB_InHoa => LaPhienBanHocVien() ? "HỌC VIÊN" : "TÂN BINH";
        /// <summary>Tên bảng danh sách gốc trong CSDL2 ứng với chế độ đang chạy: DanhSach_CBCS / DanhSach_TanBinh / DanhSach_HocVien.</summary>
        public static string BangDanhSach => Module_CheDoDoiTuong.DanhSach(CheDoHienTai);
        /// <summary>Xóa bộ đệm phiên bản (gọi sau khi ghi PhienBan_DoiTuong hoặc đổi CSDL).</summary>
        public static void XoaBoDemPhienBan()
        {
            Interlocked.Increment(ref _lanXoaBoDemPhienBan);
            _cacheCheDo = null;
        }
        public static string XacDinhTenTieuDoan()
        {
            const string KHONG_XAC_DINH = "Không xác định";
            string dbPath = Module_DanduongGPS.DuongDanCSDL2;
            if (string.IsNullOrWhiteSpace(dbPath) || !File.Exists(dbPath)) return KHONG_XAC_DINH;
            try
            {
                using var conn = Module_DanduongGPS.MoKetNoiDoc(dbPath);
                using var cmd = conn.CreateCommand();
                cmd.CommandText = "SELECT TenTieuDoan FROM ThongTin WHERE ID=1";
                var result = cmd.ExecuteScalar();
                string raw = (Convert.ToString(result, CultureInfo.InvariantCulture) ?? "").Trim();
                if (raw.Length == 0) return KHONG_XAC_DINH;
                // GiaiMa KHÔNG ném lỗi mà trả "" khi thất bại, nên khối catch của bản gốc không bao giờ chạy:
                // dữ liệu cũ dạng chữ thường bị trả về rỗng. Nay: giải mã được thì dùng; thất bại thì chữ thường dùng tiếp,
                // còn chuỗi mã hóa "v2|..." thì coi là không xác định (không in chuỗi mã lên giao diện).
                string dec = GiaiMaAnToan(raw).Trim();
                if (dec.Length > 0) return dec;
                return Module_BaoMatAES.LaChuoiMa(raw) ? KHONG_XAC_DINH : raw;
            }
            catch { return KHONG_XAC_DINH; }
        }
        // ===================== SỰ KIỆN =====================
        public static event EventHandler? OnPhienBanThayDoi;
        // Một người nghe ném lỗi không được làm các người nghe còn lại (hoặc nơi phát sự kiện) bị sập
        public static void ThongBaoPhienBanThayDoi()
        {
            XoaBoDemPhienBan();
            var h = OnPhienBanThayDoi;
            if (h == null) return;
            foreach (Delegate d in h.GetInvocationList())
            {
                try { ((EventHandler)d)(null, EventArgs.Empty); }
                catch (Exception ex) { Debug.WriteLine("[OnPhienBanThayDoi] " + ex.Message); }
            }
        }
    }
}