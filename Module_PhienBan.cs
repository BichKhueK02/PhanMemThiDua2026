// TÓM TẮT MODULE Module_PhienBan (tự sinh bằng công cụ quét Roslyn E:\25. TomTatModule, không sửa tay, chạy lại công cụ để cập nhật)
// Khai báo: Module_PhienBan (static class)
// Được dùng ở 19 tệp: 8 form, 11 module.
//    Các form gọi: Form_CapKhoa, Form1_1_HeThong_DangNhap, Form1_6_HeThong_TrangChu, Form1_8_HeThong_TaiKhoanDaDangKy,
//       Form2_6_PhanLoai_XuatSangThongKe, Form3_3_ThiDua_TapThe, Form6_13_CaiDat_PhienBanVaLienHe, Form7_1_CongCu_SucKhoeCSDL
//    Các module gọi: Module_ChuyenGiaoDuLieu, Module_DanduongGPS, Module_ExcelAnToan, Module_GiaoDien_1_3_HeThong_QuenMatKhau,
//       Module_GiaoDien_6_13_CaiDat_PhienBanVaLienHe, Module_GiaoDienHopThongTin, Module_HamDungChung, Module_HeThong, Module_HuongDanSuDung,
//       Module_KhoiTaoCSDL, Module_TrangThaiHeThong
//
// 1. Hàm GetBuildNumber được gọi ở 1 tệp:
//    - Module_ChuyenGiaoDuLieu, trong hàm: TaoFileMetadataChuan
//
// 2. Hàm GetFullVersion được gọi ở 1 tệp:
//    - Form2_6_PhanLoai_XuatSangThongKe, trong hàm: Form2_6_PhanLoai_XuatSangThongKe_Load
//
// 3. Hằng NgayThangNam được dùng ở 1 tệp:
//    - Form7_1_CongCu_SucKhoeCSDL, trong hàm: Form7_1_CongCu_SucKhoeCSDL_Load
//
// 4. Hằng NgayThangNamCapNhat được dùng ở 5 tệp:
//    - Form1_8_HeThong_TaiKhoanDaDangKy, trong hàm: SetupStatusStrip
//    - Form3_3_ThiDua_TapThe, trong hàm: HienThiPhienBan
//    - Form6_13_CaiDat_PhienBanVaLienHe, trong hàm: Form6_13_CaiDat_PhienBanVaLienHe_Load
//    - Module_DanduongGPS, trong hàm: LayThongTinPhienBanVaToken
//    - Module_HamDungChung, trong hàm: CauHinhThanhPhienBan
//
// 5. Hằng NgayThangNamHeThong được dùng ở 5 tệp:
//    - Module_ChuyenGiaoDuLieu, trong hàm: TaoFileMetadataChuan
//    - Module_ExcelAnToan, trong hàm: DongDauExcel
//    - Module_HeThong, trong hàm: _namPhatHanh
//    - Module_HuongDanSuDung, trong hàm: BuildManifest
//    - Module_KhoiTaoCSDL, trong hàm: TaoNoiDungBaoCao
//
// 6. Hằng NguoiPhatTrienPhanMem được dùng ở 4 tệp:
//    - Module_ChuyenGiaoDuLieu, trong hàm: TaoFileMetadataChuan
//    - Module_ExcelAnToan, trong hàm: DongDauExcel
//    - Module_HuongDanSuDung, trong hàm: BuildManifest
//    - Module_KhoiTaoCSDL, trong hàm: TaoNoiDungBaoCao
//
// 7. Biến SoftwareVersion được dùng ở 16 tệp:
//    - Form_CapKhoa, trong hàm: GhiTepDeNghi
//    - Form1_1_HeThong_DangNhap, trong hàm: Form1_1_HeThong_DangNhap_Load
//    - Form1_6_HeThong_TrangChu, trong hàm: CapNhatThongBaoPhanMemAsync
//    - Form1_8_HeThong_TaiKhoanDaDangKy, trong hàm: SetupStatusStrip
//    - Form3_3_ThiDua_TapThe, trong hàm: HienThiPhienBan
//    - Form6_13_CaiDat_PhienBanVaLienHe, trong hàm: Form6_13_CaiDat_PhienBanVaLienHe_Load, HienThiThongTinChuKySo
//    - Form7_1_CongCu_SucKhoeCSDL, trong hàm: Form7_1_CongCu_SucKhoeCSDL_Load
//    - Module_ChuyenGiaoDuLieu, trong hàm: TaoFileMetadataChuan
//    - Module_DanduongGPS, trong hàm: LayThongTinPhienBanVaToken
//    - Module_ExcelAnToan, trong hàm: DongDauExcel
//    - Module_GiaoDien_1_3_HeThong_QuenMatKhau, trong hàm: Dung
//    - Module_GiaoDienHopThongTin, trong hàm: HienPhienBan
//    - Module_HamDungChung, trong hàm: CauHinhThanhPhienBan
//    - Module_HuongDanSuDung, trong hàm: BuildManifest
//    - Module_KhoiTaoCSDL, trong hàm: TaoNoiDungBaoCao
//    - Module_TrangThaiHeThong, trong hàm: LayPhienBanPhanMem
//
// 8. Hằng TenPhanMem được dùng ở 5 tệp:
//    - Form6_13_CaiDat_PhienBanVaLienHe, trong hàm: HienThiThongTinChuKySo
//    - Module_ExcelAnToan, trong hàm: DongDauMetadata
//    - Module_GiaoDien_1_3_HeThong_QuenMatKhau, trong hàm: Dung
//    - Module_GiaoDien_6_13_CaiDat_PhienBanVaLienHe, trong hàm: Dung
//    - Module_GiaoDienHopThongTin, trong hàm: HienPhienBan, HienTrangThaiCsdl
// HẾT TÓM TẮT MODULE Module_PhienBan
using System.Reflection;
namespace PhanMemThiDua2026
{
    internal static class Module_PhienBan
    {
        // ================= VERSION =================
        // Đọc từ FileVersion của exe (khai báo DUY NHẤT trong PhanMemThiDua2026.csproj). Trước đây là hằng số gõ tay
        // nên lệch với thông tin tệp (giao diện 1.2.336.0, Properties của exe 1.2.323.0).
        public static readonly string SoftwareVersion =
            typeof(Module_PhienBan).Assembly.GetCustomAttribute<AssemblyFileVersionAttribute>()?.Version
            ?? typeof(Module_PhienBan).Assembly.GetName().Version?.ToString()
            ?? "1.3.382.0";
        // ================= DATE (GIỮ NGUYÊN CHUỖI GỐC) =================
        public const string NgayThangNamHeThong = "22/11/2026";
        public const string NgayThangNamCapNhat = "Cập nhật lần cuối ngày " + NgayThangNamHeThong;
        public const string NguoiPhatTrienPhanMem = "TrungKien";
        public const string TenPhanMem = "PhanMemThiDua2026";
        public const string NgayThangNam = NgayThangNamHeThong;
        // ================= TIỆN ÍCH PHIÊN BẢN =================
        public static string GetFullVersion()
        {
            return SoftwareVersion;
        }
        //TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026
        public static int GetBuildNumber()
        {
            if (Version.TryParse(SoftwareVersion, out var ver))
            {
                return ver.Build;
            }
            return -1;
        }
    }
}