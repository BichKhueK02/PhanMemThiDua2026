# Bản đồ tên form

Tên: `Form<Nhóm>_<Số>_<TênNhóm>_<Chức năng>`. Số ngay sau chữ Form là nhóm; `Formx_1_..._Vo` là form vỏ chỉ chứa các tab.
Form mới: lấy số tiếp theo trong nhóm của nó.

## Form1: Hệ thống

| Tên mới | Tên cũ | Chức năng | Mở từ |
|---|---|---|---|
| `Form1_1_HeThong_DangNhap` | `Form1_DangNhap` | Đăng nhập | Mở phần mềm |
| `Form1_2_HeThong_DangKyTaiKhoan` | `Form3_DangKyTaiKhoan` | Đăng ký tài khoản | Đăng nhập > Đăng ký |
| `Form1_3_HeThong_QuenMatKhau` | `Form5_QuenPass` | Quên mật khẩu | Đăng nhập; Cài đặt |
| `Form1_4_HeThong_XacMinhAdmin` | `Form24_XacMinhAdmin` | Xác minh quản trị viên (hộp dùng chung) | Hiện trước thao tác cần quyền |
| `Form1_5_HeThong_KhungChinh` | `Form2_FormCha` | Khung chính, thanh menu | Sau đăng nhập |
| `Form1_6_HeThong_TrangChu` | `Form4_TrangDauTien` | Trang chủ | Menu chính |
| `Form1_7_HeThong_ThongTinNguoiDung` | `Form39_ThongTinNguoiDung` | Thông tin người sử dụng | Khung chính |
| `Form1_8_HeThong_TaiKhoanDaDangKy` | `Form25_ThongKeTaiKhoanDaSuDung` | Tài khoản đã đăng ký sử dụng | Nhật ký |
| `Form1_9_HeThong_NhatKy` | `Form10_NhatKy` | Nhật ký phần mềm | Menu chính |

## Form2: Phân loại

| Tên mới | Tên cũ | Chức năng | Mở từ |
|---|---|---|---|
| `Form2_1_PhanLoai_Vo` | `Form56_QuanLyDuLieuThiDua` | Vỏ trang Phân loại (tab Danh sách, Ba nhất) | Menu chính |
| `Form2_2_PhanLoai_DanhSach` | `Form6_XuLyData` | Trang phân loại thi đua | Vỏ Phân loại |
| `Form2_3_PhanLoai_NhapCBCS` | `Form60_NhapLieuCBCS` | Thêm CBCS vào phần mềm | Danh sách phân loại |
| ~~`Form2_4_PhanLoai_NapKetQuaTuDonVi`~~ (đã bỏ 13/12, nay là cửa sổ dựng bằng mã trong `Module_NapKetQuaTuDonVi`) | `Form19_NapKQPLTuDonVi` | Nạp kết quả phân loại từ đơn vị | Danh sách phân loại |
| `Form2_5_PhanLoai_LamMoiKetQua` | `Form16_LamMoi` | Làm mới phân loại | Danh sách phân loại |
| `Form2_6_PhanLoai_XuatSangThongKe` | `Form17_XuatDataSangTK` | Xuất dữ liệu sang thống kê | Danh sách phân loại |
| `Form2_7_PhanLoai_KiemTraTyLe` | `Form11_KiemTraTyLe` | Kiểm tra tỷ lệ % các đơn vị | Trang chủ |
| `Form2_8_PhanLoai_PhanTichQuanSo` | `Form26_PhanTichQuanSo` | Phân tích thành phần quân số | Danh sách phân loại |
| `Form2_9_PhanLoai_TrungTen` | `Form28_DataTrungTen` | Phân tích dữ liệu trùng tên | Danh sách phân loại |
| `Form2_10_PhanLoai_CBCSTrongDienQuanLy` | `Form29_CBCSTrongDienQuanLy` | CBCS trong diện quản lý | Danh sách phân loại |
| `Form2_11_PhanLoai_TraCuuThiDuaGanDay` | `Form30_ThongTinThiDuaKhenThuongGanDay` | Thi đua, khen thưởng gần đây | Danh sách phân loại |

## Form3: Thi đua

| Tên mới | Tên cũ | Chức năng | Mở từ |
|---|---|---|---|
| `Form3_1_ThiDua_Vo` | `Form53_QuanLyKetQuaThiDua` | Vỏ trang Thi đua (4 tab) | Menu chính |
| `Form3_2_ThiDua_CaNhan` | `Form15_ThongKeThiDua` | Thống kê thi đua cá nhân | Vỏ Thi đua |
| `Form3_3_ThiDua_TapThe` | `Form23_ThongKeThiDuaTapThe` | Thống kê thi đua tập thể | Vỏ Thi đua |
| `Form3_4_ThiDua_CaNhanNamCu` | `Form46_ThongKeThiDuaNamCu` | Thi đua cá nhân năm cũ | Vỏ Thi đua |
| `Form3_5_ThiDua_TapTheNamCu` | `Form59_QuanLyThiDuaTapTheNamCu` | Quản lý thi đua tập thể năm cũ | Vỏ Thi đua |
| `Form3_6_ThiDua_XemTapTheNamCu` | `Form54_ThongKeThiDuaTapTheNamCu` | Xem thi đua tập thể năm cũ | Thi đua cá nhân năm cũ |
| `Form3_7_ThiDua_HoSoCBCS` | `Form22_ChinhSuaDataCBCS` | Hồ sơ thi đua, khen thưởng CBCS | Mở từ lưới danh sách |
| `Form3_8_ThiDua_KetQuaTuan` | `Form62_ChinhSuaDataNhomTuan` | Kết quả thi đua theo tuần | Mở từ lưới danh sách |
| `Form3_9_ThiDua_TinhPhanLoaiThang` | `Form36_TinhPhanLoaiThang` | Tính phân loại thi đua tháng | Thi đua cá nhân |
| `Form3_10_ThiDua_XuatExcelTinhToan` | `Form38_XuatExcelTinhToan` | Xuất tệp Excel tính toán | Tính phân loại tháng |
| `Form3_11_ThiDua_XoaDuLieuThang` | `Form18_XoaDataThang` | Xóa dữ liệu thi đua tháng | Thi đua cá nhân |
| `Form3_12_ThiDua_XoaThongKeNangCao` | `Form37_XoaThongKeNangCao` | Xóa thống kê nâng cao | Thi đua cá nhân |
| `Form3_13_ThiDua_DongBoNamTruoc` | `Form58_DongBoKetQuaThiDuaNamTruocVeNamHienTai` | Đồng bộ kết quả năm trước về năm hiện tại | Thi đua cá nhân |
| `Form3_14_ThiDua_QuanLyQuyetDinh` | (mới 06/12/2026) | Tra cứu quyết định thi đua (PDF) các năm: cây Năm > quyết định, trình xem Form7_5 lồng | Vỏ Thi đua, tab Tra cứu quyết định |
| `Form3_15_ThiDua_NapQuyetDinh` | (mới 06/12/2026) | Nạp quyết định thi đua (hộp nhập liệu, kiểm tra tệp PDF) | Tra cứu quyết định |

## Form4: Khen thưởng

| Tên mới | Tên cũ | Chức năng | Mở từ |
|---|---|---|---|
| `Form4_1_KhenThuong_Vo` | `Form52_QuanLyKhenThuong` | Vỏ trang Khen thưởng (4 tab) | Menu chính |
| `Form4_2_KhenThuong_CaNhan` | `Form34_ThongKeKhenThuong` | Khen thưởng cá nhân | Vỏ Khen thưởng |
| `Form4_3_KhenThuong_TapThe` | `Form49_QuanLyKhenThuongTapThe` | Khen thưởng tập thể | Vỏ Khen thưởng |
| `Form4_4_KhenThuong_CaNhanNamCu` | `Form64_ThongKeKhenThuongNamCu` | Khen thưởng cá nhân năm cũ | Vỏ Khen thưởng |
| `Form4_5_KhenThuong_TapTheNamCu` | `Form51_QuanLyKhenThuongTapTheNamCu` | Khen thưởng tập thể năm cũ | Vỏ Khen thưởng |
| `Form4_6_KhenThuong_ChiTiet` | `Form35_ChiTietKhenThuong` | Chi tiết khen thưởng | Khen thưởng cá nhân (cả năm cũ) |

## Form5: Ba nhất

| Tên mới | Tên cũ | Chức năng | Mở từ |
|---|---|---|---|
| `Form5_1_BaNhat_Vo` | `Form55_QuanLyHeThongThiDuaBaNhat` | Vỏ trang Ba nhất (2 tab) | Vỏ Phân loại |
| `Form5_2_BaNhat_QuanLy` | `Form42_QuanLyThiDuaBaNhat` | Quản lý thi đua Ba nhất | Vỏ Ba nhất |
| `Form5_3_BaNhat_SoVang` | `Form44_SoVangBaNhat` | Sổ vàng Ba nhất | Vỏ Ba nhất |
| `Form5_4_BaNhat_TomTatThanhTich` | `Form43_TomTatThanhTichBaNhat` | Tóm tắt thành tích (Ba nhất, tập thể) | Quản lý Ba nhất; Trang chủ |

## Form6: Cài đặt

| Tên mới | Tên cũ | Chức năng | Mở từ |
|---|---|---|---|
| `Form6_1_CaiDat_TrangChinh` | `Form12_CaiDat` | Trang Cài đặt | Menu chính |
| `Form6_2_CaiDat_DanhSachDonVi` | `Form20_DonVi` | Danh sách đơn vị | Cài đặt |
| `Form6_3_CaiDat_DonViTrucThuoc` | `Form47_DonViTrucThuoc` | Đơn vị trực thuộc | Cài đặt |
| `Form6_4_CaiDat_DanhSachChucVu` | `Form21_ChucVu` | Danh sách chức vụ | Cài đặt |
| `Form6_5_CaiDat_ChiHuyKyDuyet` | `Form13_DSChiHuy` | Chỉ huy ký duyệt | Cài đặt |
| `Form6_6_CaiDat_TinhThanhPho` | `Form57_CapNhatTinhThanhPho` | Tỉnh/Thành phố | Cài đặt |
| `Form6_7_CaiDat_LichXet` | `Form63_CaiDatLichXet` | Lịch xét thi đua | Cài đặt (Tân binh, Học viên) |
| `Form6_8_CaiDat_TyLeQuyDinhE29` | `Form27_TyLeQuyDinhE29` | Tỷ lệ quy định E29 | Cài đặt |
| `Form6_9_CaiDat_TyLeBanChiHuy` | `Form41_TyLeBCHD` | Tỷ lệ % Ban chỉ huy | Cài đặt; Danh sách đơn vị |
| `Form6_10_CaiDat_TyLeBaNhat` | `Form45_TyLeBaNhat` | Tỷ lệ % Ba nhất | Cài đặt |
| `Form6_11_CaiDat_TyLeXetThiDuaNam` | `Form61_TyLeXetThiDuaNam` | Tỷ lệ xét thi đua năm | Cài đặt |
| `Form6_12_CaiDat_BoQuaCanhBaoTyLe` | `Form40_BoQuaDonViCanhBaoTyLe` | Đơn vị không cảnh báo tỷ lệ | Cài đặt |
| `Form6_13_CaiDat_PhienBanVaLienHe` | `Form7_ThongTinAdmin` | Phiên bản và liên hệ | Cài đặt |
| `Form6_14_CaiDat_GoCaiDat` | `Form9_GoCaiDat` | Gỡ cài đặt | Cài đặt |

## Form7: Công cụ

| Tên mới | Tên cũ | Chức năng | Mở từ |
|---|---|---|---|
| `Form7_1_CongCu_SucKhoeCSDL` | `Form33_KiemTraSucKhoeCSDL` | Kiểm tra sức khỏe CSDL | Cài đặt |
| `Form7_2_CongCu_CauHinhCSDL` | `Form8_CauHinhCSDL` | Cấu hình cơ sở dữ liệu | Sức khỏe CSDL |
| `Form7_3_CongCu_ChuyenGiaoDuLieu` | `Form31_ChuyenGiaoDuLieu` | Chuyển giao dữ liệu | Cài đặt |
| `Form7_4_CongCu_XuatTepPdf` | `Form48_XuatTepPdf` | Tạo tệp PDF gửi trình ký | Trang chủ |
| `Form7_5_CongCu_HuongDanPDF` | `Form32_HuongDanPDF` | Hướng dẫn sử dụng (PDF) | Khung chính |
| `Form7_6_CongCu_MayTinh` | `Form14_MayTinh` | Máy tính | Trang chủ |
| `Form7_7_CongCu_XemTruocKhiIn` | (mới 09/12/2026) | Xem trước khi in (Trình ký, Loại 1-4, Không PL, Báo cáo tổng hợp) dựng trong RAM, không tạo tệp | Trang chủ, ô Xem tệp |

Form ngoài bảng (không đánh số): `FormWelcome`, `Form_Loading`, `Form_CapKhoa`.
Module giao diện cùng số: `Module_GiaoDien_<Nhóm>_<Số>_...`.
