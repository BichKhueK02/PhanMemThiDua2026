// TÓM TẮT MODULE Module_KieuGiaoDien (tự sinh bằng công cụ quét Roslyn E:\25. TomTatModule, không sửa tay, chạy lại công cụ để cập nhật)
// Khai báo: Module_KieuGiaoDien (static class), Module_GiaoDien (static class)
// Được dùng ở 10 tệp: 6 form, 3 module, 1 tệp khác.
//    Các form gọi: Form_Loading, Form1_1_HeThong_DangNhap, Form1_4_HeThong_XacMinhAdmin, Form1_5_HeThong_KhungChinh, Form6_1_CaiDat_TrangChinh,
//       Form7_6_CongCu_MayTinh
//    Các module gọi: Module_BieuTuong, Module_GiaoDien_3_9_ThiDua_TinhPhanLoaiThang, Module_ThongBao
//    Tệp khác gọi: Program
//
// 1. Hàm ChuanHoa được gọi ở 1 tệp:
//    - Form6_1_CaiDat_TrangChinh, trong hàm: ApCauHinhChung, CaptureUIData, HoiDongPhanMemDeApDungGiaoDien
//
// 2. Hằng CoDien được dùng ở 1 tệp:
//    - Form1_5_HeThong_KhungChinh, trong hàm: khởi tạo
//
// 3. Thuộc tính DangApDung được dùng ở 9 tệp:
//    - Form_Loading, trong hàm: khởi tạo
//    - Form1_1_HeThong_DangNhap, trong hàm: khởi tạo
//    - Form1_4_HeThong_XacMinhAdmin, trong hàm: _hienDai
//    - Form1_5_HeThong_KhungChinh, trong hàm: khởi tạo
//    - Form6_1_CaiDat_TrangChinh, trong hàm: ApCauHinhChung, HoiDongPhanMemDeApDungGiaoDien
//    - Form7_6_CongCu_MayTinh, trong hàm: InitializeForm
//    - Module_BieuTuong, trong hàm: ApDung
//    - Module_GiaoDien_3_9_ThiDua_TinhPhanLoaiThang, trong hàm: ApDung
//    - Module_ThongBao, trong hàm: GanListBox
//
// 4. Biến DanhSach được dùng ở 1 tệp:
//    - Form6_1_CaiDat_TrangChinh, trong hàm: ApCauHinhChung
//
// 5. Hàm Doc được gọi ở 1 tệp:
//    - Form6_1_CaiDat_TrangChinh, trong hàm: DocCauHinhChung
//
// 6. Hàm DocChiDoc được gọi ở 8 tệp:
//    - Form_Loading, trong hàm: khởi tạo
//    - Form1_1_HeThong_DangNhap, trong hàm: khởi tạo
//    - Form1_4_HeThong_XacMinhAdmin, trong hàm: _hienDai
//    - Form6_1_CaiDat_TrangChinh, trong hàm: ApCauHinhChung
//    - Form7_6_CongCu_MayTinh, trong hàm: InitializeForm
//    - Module_BieuTuong, trong hàm: ApDung
//    - Module_GiaoDien_3_9_ThiDua_TinhPhanLoaiThang, trong hàm: ApDung
//    - Module_ThongBao, trong hàm: GanListBox
//
// 7. Hàm DocTuCSDL2 được gọi ở 1 tệp:
//    - Form1_5_HeThong_KhungChinh, trong hàm: khởi tạo
//
// 8. Hàm Ghi được gọi ở 1 tệp:
//    - Form6_1_CaiDat_TrangChinh, trong hàm: SaveToSQLiteCore
//
// 9. Hằng HienDai được dùng ở 1 tệp:
//    - Form1_5_HeThong_KhungChinh, trong hàm: khởi tạo
//
// 10. Hàm LaCoDien được gọi ở 9 tệp:
//    - Form_Loading, trong hàm: khởi tạo
//    - Form1_1_HeThong_DangNhap, trong hàm: khởi tạo
//    - Form1_4_HeThong_XacMinhAdmin, trong hàm: _hienDai
//    - Form1_5_HeThong_KhungChinh, trong hàm: khởi tạo
//    - Form6_1_CaiDat_TrangChinh, trong hàm: ApCauHinhChung
//    - Form7_6_CongCu_MayTinh, trong hàm: InitializeForm
//    - Module_BieuTuong, trong hàm: ApDung
//    - Module_GiaoDien_3_9_ThiDua_TinhPhanLoaiThang, trong hàm: ApDung
//    - Module_ThongBao, trong hàm: GanListBox
//
// 11. Hằng MacDinh được dùng ở 1 tệp:
//    - Form6_1_CaiDat_TrangChinh, trong hàm: KieuGiaoDien
//
// 12. Hàm Module_GiaoDien.KhoiDongDocTheme được gọi ở 1 tệp:
//    - Program, trong hàm: Main
// HẾT TÓM TẮT MODULE Module_KieuGiaoDien
// Tệp gộp (2026-11-30) từ 2 module: Module_KieuGiaoDien, Module_GiaoDien. Mỗi phần sau phần đầu bắt đầu bằng dòng "═══ Phần gộp từ ...".
using System.Diagnostics;
using Microsoft.Data.Sqlite;
namespace PhanMemThiDua2026
{
    /// <summary>
    /// Kiểu giao diện của khung chính Form1_5_HeThong_KhungChinh: "Hiện đại" (Module_SidebarHienDai) hoặc "Cổ điển" (Module_SidebarCoDien).
    /// Người dùng chọn ở Form6_1_CaiDat_TrangChinh > Tab 2 "Thiết lập thông số phần mềm" > mục 10; giá trị lưu ở csdl2.db, bảng KieuGiaoDien_HeThong (ID = 1).
    /// Form1_5_HeThong_KhungChinh đọc 1 lần lúc dựng (constructor) => đổi kiểu sẽ có hiệu lực khi mở lại phần mềm.
    /// Mọi lỗi đọc/ghi đều không ném ra ngoài: đọc lỗi => dùng mặc định "Hiện đại".
    /// </summary>
    internal static class Module_KieuGiaoDien
    {
        public const string HienDai = "Hiện đại";
        public const string CoDien = "Cổ điển";
        public static readonly string[] DanhSach = { HienDai, CoDien };
        public const string MacDinh = HienDai;
        private const string SqlTaoBang = @"
            CREATE TABLE IF NOT EXISTS KieuGiaoDien_HeThong(ID INTEGER PRIMARY KEY, KieuGiaoDien TEXT);
            INSERT OR IGNORE INTO KieuGiaoDien_HeThong (ID, KieuGiaoDien) VALUES (1, 'Hiện đại');";
        /// <summary>Kiểu mà Form1_5_HeThong_KhungChinh đang dùng (đặt lúc Form1_5_HeThong_KhungChinh dựng). null = Form1_5_HeThong_KhungChinh chưa dựng.</summary>
        public static string? DangApDung { get; set; }
        /// <summary>Chuẩn hóa giá trị đọc từ CSDL / giao diện về 1 trong 2 kiểu hợp lệ.</summary>
        public static string ChuanHoa(string? giaTri)
        {
            string s = (giaTri ?? "").Trim();
            return string.Equals(s, CoDien, StringComparison.OrdinalIgnoreCase) ? CoDien : HienDai;
        }
        public static bool LaCoDien(string? giaTri) => ChuanHoa(giaTri) == CoDien;
        /// <summary>Tạo bảng (nếu chưa có) + dòng mặc định ID = 1 trên kết nối đang mở (có thể kèm giao dịch).</summary>
        public static void TaoBang(SqliteConnection cn, SqliteTransaction? tran = null)
        {
            using var cmd = cn.CreateCommand();
            cmd.Transaction = tran;
            cmd.CommandText = SqlTaoBang;
            cmd.ExecuteNonQuery();
        }
        /// <summary>Đọc trên kết nối đang mở (bảng phải có sẵn hoặc sẽ được tạo).</summary>
        public static string Doc(SqliteConnection cn)
        {
            TaoBang(cn);
            using var cmd = cn.CreateCommand();
            cmd.CommandText = "SELECT KieuGiaoDien FROM KieuGiaoDien_HeThong WHERE ID = 1 LIMIT 1;";
            return ChuanHoa(cmd.ExecuteScalar()?.ToString());
        }
        /// <summary>Tự mở csdl2 và đọc. Không ném lỗi; lỗi => "Hiện đại".</summary>
        public static string DocTuCSDL2()
        {
            try
            {
                string duongDan = Module_DanduongGPS.DuongDanCSDL2;
                if (string.IsNullOrWhiteSpace(duongDan) || !File.Exists(duongDan)) return MacDinh;
                using var cn = Module_KetNoiCSDL.MoKetNoi(duongDan, khongTaoMoi: true, thoiGianCho: 5);
                return Doc(cn);
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[KieuGiaoDien] Đọc: " + ex.Message);
                return MacDinh;
            }
        }
        /// <summary>
        /// Đọc CHỈ ĐỌC (không tạo bảng, không ghi gì) — dùng lúc khởi động màn hình đăng nhập.
        /// Chưa có bảng / lỗi => "Hiện đại".
        /// </summary>
        public static string DocChiDoc()
        {
            try
            {
                string duongDan = Module_DanduongGPS.DuongDanCSDL2;
                if (string.IsNullOrWhiteSpace(duongDan) || !File.Exists(duongDan)) return MacDinh;
                using var cn = Module_KetNoiCSDL.MoKetNoi(duongDan, chiDoc: true, thoiGianCho: 5);
                using var cmd = cn.CreateCommand();
                cmd.CommandText = "SELECT KieuGiaoDien FROM KieuGiaoDien_HeThong WHERE ID = 1 LIMIT 1;";
                return ChuanHoa(cmd.ExecuteScalar()?.ToString());
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[KieuGiaoDien] Đọc chỉ đọc: " + ex.Message);   // vd. chưa có bảng
                return MacDinh;
            }
        }
        /// <summary>Ghi giá trị (upsert) trong giao dịch có sẵn của Form6_1_CaiDat_TrangChinh.</summary>
        public static void Ghi(SqliteConnection cn, SqliteTransaction? tran, string? kieu)
        {
            TaoBang(cn, tran);
            using var cmd = cn.CreateCommand();
            cmd.Transaction = tran;
            cmd.CommandText = "INSERT INTO KieuGiaoDien_HeThong (ID, KieuGiaoDien) VALUES (1, @kieu) " +
                              "ON CONFLICT(ID) DO UPDATE SET KieuGiaoDien = excluded.KieuGiaoDien;";
            cmd.Parameters.AddWithValue("@kieu", ChuanHoa(kieu));
            cmd.ExecuteNonQuery();
        }
    }
}

// ════════════════════ Phần gộp từ Module_GiaoDien.cs (2026-11-30) ════════════════════
///Phiene bản 2
///
namespace PhanMemThiDua2026
{
    public static class Module_GiaoDien
    {
        // Lưu màu hiện tại trong RAM
        public static Color MauNenMenu { get; set; } = Color.FromArgb(240, 252, 240);
        public static Color MauLeIcon { get; set; } = Color.FromArgb(215, 240, 215);
        public static Color MauHover { get; set; } = Color.FromArgb(200, 235, 200);
        /// <summary>
        /// 🚀 HÀM GỌI KHI KHỞI ĐỘNG PHẦN MỀM: Đọc cấu hình màu từ CSDL lên RAM
        /// </summary>
        public static void KhoiDongDocTheme()
        {
            try
            {
                string csdl2Path = Module_DanduongGPS.DuongDanCSDL2;
                if (!string.IsNullOrWhiteSpace(csdl2Path) && System.IO.File.Exists(csdl2Path))
                {
                    // Mở CHỈ ĐỌC: không tạo bảng / không ghi mỗi lần khởi động (bảng do ApDungTheme tạo khi người dùng đổi màu).
                    using var cn = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(csdl2Path, chiDoc: true));
                    cn.Open();
                    using var cmdRead = cn.CreateCommand();
                    cmdRead.CommandText = "SELECT MauSacNguoiDungChon FROM MauSacMenuHeThong WHERE ID = 1";
                    object? result;
                    try { result = cmdRead.ExecuteScalar(); }
                    catch (SqliteException) { result = null; }   // chưa có bảng → giữ màu mặc định
                    if (result != null && result != DBNull.Value)
                    {
                        string tenMau = result.ToString()!.Trim();
                        // Ánh xạ ngược lại giá trị màu trong RAM dựa theo tên đã lưu
                        // (Bạn có thể điều chỉnh lại các mã màu cho khớp với các lựa chọn thực tế của bạn)
                        switch (tenMau)
                        {
                            case "Xanh lá":
                                MauNenMenu = Color.FromArgb(240, 252, 240);
                                MauLeIcon = Color.FromArgb(215, 240, 215);
                                MauHover = Color.FromArgb(200, 235, 200);
                                break;
                            case "Xanh dương":
                                MauNenMenu = Color.FromArgb(240, 248, 255);
                                MauLeIcon = Color.FromArgb(210, 230, 250);
                                MauHover = Color.FromArgb(185, 215, 245);
                                break;
                            case "Xám trắng":
                                MauNenMenu = Color.FromArgb(245, 245, 245);
                                MauLeIcon = Color.FromArgb(230, 230, 230);
                                MauHover = Color.FromArgb(210, 210, 210);
                                break;
                            case "Hồng cánh sen":
                                MauNenMenu = Color.FromArgb(253, 236, 245);
                                MauLeIcon = Color.FromArgb(250, 214, 233);
                                MauHover = Color.FromArgb(248, 187, 217);
                                break;
                            case "Tím nhạt":
                                MauNenMenu = Color.FromArgb(243, 238, 255);
                                MauLeIcon = Color.FromArgb(228, 218, 252);
                                MauHover = Color.FromArgb(214, 198, 250);
                                break;
                            default:
                                // Giữ nguyên mặc định hoặc xử lý tùy ý
                                break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[Lỗi đọc theme từ CSDL]: {ex.Message}");
            }
        }
    }
}
