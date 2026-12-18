// TÓM TẮT MODULE Module_KetNoiCSDL (tự sinh bằng công cụ quét Roslyn E:\25. TomTatModule, không sửa tay, chạy lại công cụ để cập nhật)
// Khai báo: Module_KetNoiCSDL (static class), Module_ChuKyCSDL (static class)
// Được dùng ở 83 tệp: 45 form, 38 module.
//    Các form gọi: Form1_1_HeThong_DangNhap, Form1_2_HeThong_DangKyTaiKhoan, Form1_3_HeThong_QuenMatKhau, Form1_4_HeThong_XacMinhAdmin,
//       Form1_5_HeThong_KhungChinh, Form1_6_HeThong_TrangChu, Form1_7_HeThong_ThongTinNguoiDung, Form2_2_PhanLoai_DanhSach, Form2_3_PhanLoai_NhapCBCS,
//       Form2_5_PhanLoai_LamMoiKetQua, Form2_7_PhanLoai_KiemTraTyLe, Form2_8_PhanLoai_PhanTichQuanSo, Form2_10_PhanLoai_CBCSTrongDienQuanLy,
//       Form3_1_ThiDua_Vo, Form3_2_ThiDua_CaNhan, Form3_3_ThiDua_TapThe, Form3_4_ThiDua_CaNhanNamCu, Form3_5_ThiDua_TapTheNamCu,
//       Form3_6_ThiDua_XemTapTheNamCu, Form3_7_ThiDua_HoSoCBCS, Form3_8_ThiDua_KetQuaTuan, Form3_9_ThiDua_TinhPhanLoaiThang,
//       Form3_10_ThiDua_XuatExcelTinhToan, Form3_11_ThiDua_XoaDuLieuThang, Form3_12_ThiDua_XoaThongKeNangCao, Form3_13_ThiDua_DongBoNamTruoc,
//       Form4_1_KhenThuong_Vo, Form4_2_KhenThuong_CaNhan, Form4_3_KhenThuong_TapThe, Form4_4_KhenThuong_CaNhanNamCu, Form4_5_KhenThuong_TapTheNamCu,
//       Form4_6_KhenThuong_ChiTiet, Form5_2_BaNhat_QuanLy, Form5_3_BaNhat_SoVang, Form5_4_BaNhat_TomTatThanhTich, Form6_1_CaiDat_TrangChinh,
//       Form6_2_CaiDat_DanhSachDonVi, Form6_3_CaiDat_DonViTrucThuoc, Form6_5_CaiDat_ChiHuyKyDuyet, Form6_7_CaiDat_LichXet,
//       Form6_8_CaiDat_TyLeQuyDinhE29, Form6_9_CaiDat_TyLeBanChiHuy, Form6_10_CaiDat_TyLeBaNhat, Form6_14_CaiDat_GoCaiDat, Form7_1_CongCu_SucKhoeCSDL
//    Các module gọi: Module_BaNhat, Module_BaoMatAES, Module_BoLoc, Module_ChiHuy, Module_CoChuVanBan, Module_DamBaoCauTruc, Module_DanduongGPS,
//       Module_DataLoader, Module_DongBo, Module_DonVi, Module_GiaoDien_1_1_HeThong_DangNhap, Module_GiaoDien_1_5_HeThong_KhungChinh,
//       Module_GiaoDien_1_6_HeThong_TrangChu, Module_GiaoDien_2_3_PhanLoai_NhapCBCS, Module_GiaoDien_2_11_PhanLoai_TraCuuThiDuaGanDay,
//       Module_GiaoDien_3_2_ThiDua_CaNhan, Module_GiaoDien_6_8_CaiDat_TyLeQuyDinhE29, Module_GiaoDien_7_7_CongCu_XemTruocKhiIn, Module_HeThong,
//       Module_HoSoThiDua, Module_HoTroLuuDataTheoNamCu, Module_KhoiTaoCSDL, Module_KieuGiaoDien, Module_KieuIcon, Module_LichXet,
//       Module_ManifestCSDL, Module_MenuChuotPhai, Module_NapKetQuaTuDonVi, Module_SaoLuuKhoiPhucKhenThuong, Module_Sidebar, Module_TenCotKhongDau,
//       Module_ThiDuaTapThe, Module_ThongBao, Module_ThongKeQuanSo, Module_TokenCSDL, Module_XuatBienBan, Module_XuatNhapDuLieuThiDua,
//       Module_XuatPhieu
//    (Module dùng rộng: mỗi mục dưới đây chỉ ghi tên tệp gọi; tìm hàm gọi cụ thể bằng Find All References / Shift+F12.)
// 1. Hàm ChuoiKetNoi được gọi ở 62 tệp: Form1_1_HeThong_DangNhap, Form1_2_HeThong_DangKyTaiKhoan, Form1_3_HeThong_QuenMatKhau,
//       Form1_4_HeThong_XacMinhAdmin, Form1_5_HeThong_KhungChinh, Form1_6_HeThong_TrangChu, Form1_7_HeThong_ThongTinNguoiDung,
//       Form2_2_PhanLoai_DanhSach, Form2_3_PhanLoai_NhapCBCS, Form2_5_PhanLoai_LamMoiKetQua, Form2_7_PhanLoai_KiemTraTyLe,
//       Form2_8_PhanLoai_PhanTichQuanSo, Form2_10_PhanLoai_CBCSTrongDienQuanLy, Form3_2_ThiDua_CaNhan, Form3_3_ThiDua_TapThe,
//       Form3_4_ThiDua_CaNhanNamCu, Form3_5_ThiDua_TapTheNamCu, Form3_6_ThiDua_XemTapTheNamCu, Form3_7_ThiDua_HoSoCBCS, Form3_8_ThiDua_KetQuaTuan,
//       Form3_9_ThiDua_TinhPhanLoaiThang, Form3_10_ThiDua_XuatExcelTinhToan, Form3_11_ThiDua_XoaDuLieuThang, Form3_12_ThiDua_XoaThongKeNangCao,
//       Form4_2_KhenThuong_CaNhan, Form4_3_KhenThuong_TapThe, Form4_4_KhenThuong_CaNhanNamCu, Form4_5_KhenThuong_TapTheNamCu,
//       Form4_6_KhenThuong_ChiTiet, Form5_4_BaNhat_TomTatThanhTich, Form6_1_CaiDat_TrangChinh, Form6_2_CaiDat_DanhSachDonVi,
//       Form6_3_CaiDat_DonViTrucThuoc, Form6_5_CaiDat_ChiHuyKyDuyet, Form6_7_CaiDat_LichXet, Form6_8_CaiDat_TyLeQuyDinhE29,
//       Form6_9_CaiDat_TyLeBanChiHuy, Form6_10_CaiDat_TyLeBaNhat, Form6_14_CaiDat_GoCaiDat, Form7_1_CongCu_SucKhoeCSDL, Module_BoLoc, Module_ChiHuy,
//       Module_DataLoader, Module_DonVi, Module_GiaoDien_1_5_HeThong_KhungChinh, Module_GiaoDien_1_6_HeThong_TrangChu,
//       Module_GiaoDien_2_11_PhanLoai_TraCuuThiDuaGanDay, Module_GiaoDien_3_2_ThiDua_CaNhan, Module_GiaoDien_6_8_CaiDat_TyLeQuyDinhE29,
//       Module_HeThong, Module_HoSoThiDua, Module_HoTroLuuDataTheoNamCu, Module_KhoiTaoCSDL, Module_KieuGiaoDien, Module_LichXet,
//       Module_MenuChuotPhai, Module_NapKetQuaTuDonVi, Module_SaoLuuKhoiPhucKhenThuong, Module_ThiDuaTapThe, Module_ThongBao, Module_XuatBienBan,
//       Module_XuatPhieu
// 2. Hàm MoKetNoi được gọi ở 20 tệp: Form3_4_ThiDua_CaNhanNamCu, Form3_13_ThiDua_DongBoNamTruoc, Form5_2_BaNhat_QuanLy, Form5_3_BaNhat_SoVang,
//       Module_BaNhat, Module_BaoMatAES, Module_CoChuVanBan, Module_DamBaoCauTruc, Module_DanduongGPS, Module_DongBo,
//       Module_GiaoDien_1_1_HeThong_DangNhap, Module_GiaoDien_2_3_PhanLoai_NhapCBCS, Module_KieuGiaoDien, Module_KieuIcon, Module_ManifestCSDL,
//       Module_Sidebar, Module_TenCotKhongDau, Module_ThongKeQuanSo, Module_TokenCSDL, Module_XuatNhapDuLieuThiDua
// 3. Lớp Module_ChuKyCSDL được dùng ở 1 tệp: Module_DataLoader
// 4. Hàm Module_ChuKyCSDL.DanhDauThayDoi được gọi ở 5 tệp: Form1_6_HeThong_TrangChu, Form4_2_KhenThuong_CaNhan, Form6_1_CaiDat_TrangChinh,
//       Module_DataLoader, Module_SaoLuuKhoiPhucKhenThuong
// 5. Hàm Module_ChuKyCSDL.Lay được gọi ở 9 tệp: Form1_6_HeThong_TrangChu, Form2_10_PhanLoai_CBCSTrongDienQuanLy, Form3_1_ThiDua_Vo,
//       Form3_2_ThiDua_CaNhan, Form3_3_ThiDua_TapThe, Form4_1_KhenThuong_Vo, Form4_2_KhenThuong_CaNhan, Form4_6_KhenThuong_ChiTiet,
//       Module_GiaoDien_7_7_CongCu_XemTruocKhiIn
// 6. Thuộc tính Module_ChuKyCSDL.SoLanThayDoi được dùng ở 2 tệp: Form3_2_ThiDua_CaNhan, Form4_2_KhenThuong_CaNhan
// HẾT TÓM TẮT MODULE Module_KetNoiCSDL
// Tệp gộp (2026-11-30) từ 2 module: Module_KetNoiCSDL, Module_ChuKyCSDL. Mỗi phần sau phần đầu bắt đầu bằng dòng "═══ Phần gộp từ ...".
using Microsoft.Data.Sqlite;
namespace PhanMemThiDua2026
{
    /// <summary>
    /// Tạo chuỗi kết nối SQLite DÙNG CHUNG cho toàn phần mềm.
    ///
    /// Vì sao không ghép tay $"Data Source={duongDan}":
    ///   đường dẫn chứa dấu ';' (thư mục lưu trữ do người dùng chọn, tệp CSDL năm cũ...) làm chuỗi ghép tay vỡ ngay
    ///   ("Format of the initialization string does not conform to specification") => không mở được CSDL.
    ///   SqliteConnectionStringBuilder tự đặt dấu nháy cho giá trị, đọc lại đúng đường dẫn gốc.
    ///
    /// CAM KẾT GIỮ NGUYÊN HÀNH VI: tham số nào để mặc định thì KHÔNG được ghi vào chuỗi, nên kết quả tương đương 1:1
    /// với chuỗi thô "Data Source=..." (Mode=ReadWriteCreate, Pooling=True, Default Timeout=30, Cache=Default).
    /// Chỉ khác ở chỗ đường dẫn được đóng nháy an toàn.
    /// </summary>
    internal static class Module_KetNoiCSDL
    {
        /// <param name="duongDan">Đường dẫn tệp .db (giữ nguyên như nơi gọi truyền vào, không chuẩn hóa).</param>
        /// <param name="chiDoc">true => Mode=ReadOnly.</param>
        /// <param name="khongTaoMoi">true => Mode=ReadWrite (tệp không tồn tại thì báo lỗi, không tạo tệp rỗng). Bỏ qua khi chiDoc=true.</param>
        /// <param name="pooling">false => đóng kết nối là nhả hẳn tệp (cần cho sao lưu / khôi phục / di chuyển tệp).</param>
        /// <param name="thoiGianCho">Default Timeout (giây): thời gian chờ khi CSDL đang bận.</param>
        /// <param name="cacheChung">true => Cache=Shared.</param>
        public static string ChuoiKetNoi(
            string? duongDan,
            bool chiDoc = false,
            bool khongTaoMoi = false,
            bool pooling = true,
            int thoiGianCho = 30,
            bool cacheChung = false)
        {
            var sb = new SqliteConnectionStringBuilder { DataSource = duongDan ?? string.Empty };
            if (chiDoc) sb.Mode = SqliteOpenMode.ReadOnly;
            else if (khongTaoMoi) sb.Mode = SqliteOpenMode.ReadWrite;
            if (!pooling) sb.Pooling = false;
            if (thoiGianCho != 30) sb.DefaultTimeout = thoiGianCho;
            if (cacheChung) sb.Cache = SqliteCacheMode.Shared;
            return sb.ToString();
        }
        /// <summary>
        /// Tạo + MỞ kết nối (tham số như <see cref="ChuoiKetNoi"/>). Mở thất bại => Dispose ngay rồi ném lại lỗi,
        /// không để rò handle tệp (giữ khóa tệp .db làm kẹt sao lưu / khôi phục).
        /// </summary>
        public static SqliteConnection MoKetNoi(
            string? duongDan,
            bool chiDoc = false,
            bool khongTaoMoi = false,
            bool pooling = true,
            int thoiGianCho = 30,
            bool cacheChung = false)
        {
            var cn = new SqliteConnection(ChuoiKetNoi(duongDan, chiDoc, khongTaoMoi, pooling, thoiGianCho, cacheChung));
            try
            {
                cn.Open();
                return cn;
            }
            catch
            {
                cn.Dispose();
                throw;
            }
        }
    }
}

// ════════════════════ Phần gộp từ Module_ChuKyCSDL.cs (2026-11-30) ════════════════════
namespace PhanMemThiDua2026
{
    /// <summary>
    /// "Chữ ký" rẻ tiền của dữ liệu: dùng để biết từ lần nạp trước tới giờ dữ liệu CÓ THAY ĐỔI hay không,
    /// nhờ đó mở lại một trang (Trang chủ, Thống kê, Khen thưởng...) mà dữ liệu không đổi thì hiện ngay, KHÔNG nạp lại.
    /// Gồm:
    ///  - bộ đếm thay đổi trong phần mềm (Module_DataCache.Clear, ...);
    ///  - kích thước + thời điểm ghi cuối của CSDL1/2/4 và tệp -wal của chúng (SQLite chế độ WAL ghi vào tệp -wal).
    /// CSDL3 (nhật ký) cố ý KHÔNG tính: ghi nhật ký diễn ra liên tục, không ảnh hưởng dữ liệu các trang này.
    /// Chỉ đọc thuộc tính tệp (vài syscall, &lt; 1 ms), an toàn gọi trên luồng giao diện.
    /// </summary>
    internal static class Module_ChuKyCSDL
    {
        private static long _demThayDoi;
        /// <summary>Gọi khi phần mềm vừa ghi/thay dữ liệu (để chắc chắn lần mở trang kế tiếp sẽ nạp lại).</summary>
        public static void DanhDauThayDoi() => Interlocked.Increment(ref _demThayDoi);
        /// <summary>Số lần phần mềm đã báo đổi dữ liệu (không tính thuộc tính tệp).</summary>
        public static long SoLanThayDoi => Interlocked.Read(ref _demThayDoi);
        public static string Lay()
        {
            var sb = new System.Text.StringBuilder(160);
            sb.Append(Interlocked.Read(ref _demThayDoi));
            ThemTep(sb, Module_DanduongGPS.DuongDanCSDL1);
            ThemTep(sb, Module_DanduongGPS.DuongDanCSDL2);
            ThemTep(sb, Module_DanduongGPS.DuongDanCSDL4);
            return sb.ToString();
        }
        private static void ThemTep(System.Text.StringBuilder sb, string? path)
        {
            if (string.IsNullOrWhiteSpace(path)) return;
            ThemMotTep(sb, path);
            ThemMotTep(sb, path + "-wal");
        }
        private static void ThemMotTep(System.Text.StringBuilder sb, string path)
        {
            try
            {
                var fi = new FileInfo(path);
                sb.Append('|');
                if (!fi.Exists) { sb.Append('-'); return; }
                sb.Append(fi.Length).Append(':').Append(fi.LastWriteTimeUtc.Ticks);
            }
            catch { sb.Append("|?"); }
        }
    }
}
