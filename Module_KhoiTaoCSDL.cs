// TÓM TẮT MODULE Module_KhoiTaoCSDL (tự sinh bằng công cụ quét Roslyn E:\25. TomTatModule, không sửa tay, chạy lại công cụ để cập nhật)
// Khai báo: Module_KhoiTaoCSDL (static class)
// Được dùng ở 11 tệp: 4 form, 6 module, 1 tệp khác.
//    Các form gọi: Form1_2_HeThong_DangKyTaiKhoan, Form1_3_HeThong_QuenMatKhau, Form6_1_CaiDat_TrangChinh, Form7_1_CongCu_SucKhoeCSDL
//    Các module gọi: Module_DanduongGPS, Module_HeThong, Module_HoTroLuuDataTheoNamCu, Module_ManifestCSDL, Module_NhatKyNhaPhatTrien,
//       Module_TenCotKhongDau
//    Tệp khác gọi: Program
//
// 1. Hàm BaoTriSauKhoiDong được gọi ở 1 tệp:
//    - Program, trong hàm: RunBackgroundMaintenanceAsync
//
// 2. Hàm BinhMinhOSantoriniAsync được gọi ở 1 tệp:
//    - Module_DanduongGPS, trong hàm: HanhTrinhToiColombiaAsync
//
// 3. Thuộc tính CanhBaoKhoiPhucCSDL được dùng ở 1 tệp:
//    - Program, trong hàm: ShowDatabaseRecoveryWarning
//
// 4. Hàm ChinhSachLamSach được gọi ở 1 tệp:
//    - Program, trong hàm: RunBackgroundMaintenanceAsync
//
// 5. Hàm DangKyNapThuVienDuPhong được gọi ở 1 tệp:
//    - Program, trong hàm: Main
//
// 6. Biến DanhSachCauHoiNhom1 được dùng ở 2 tệp:
//    - Form1_2_HeThong_DangKyTaiKhoan, trong hàm: InitCauHoiVaFocus_DangKy
//    - Form1_3_HeThong_QuenMatKhau, trong hàm: InitCauHoiVaFocus
//
// 7. Biến DanhSachCauHoiNhom2 được dùng ở 2 tệp:
//    - Form1_2_HeThong_DangKyTaiKhoan, trong hàm: InitCauHoiVaFocus_DangKy
//    - Form1_3_HeThong_QuenMatKhau, trong hàm: InitCauHoiVaFocus
//
// 8. Biến DanhSachDataTheoThuTu được dùng ở 1 tệp:
//    - Form7_1_CongCu_SucKhoeCSDL, trong hàm: kryptonButton1_KiemTraTaiNguyenLoi_Click
//
// 9. Hàm DatLaiVeTrangThaiDongGoi được gọi ở 1 tệp:
//    - Form6_1_CaiDat_TrangChinh, trong hàm: kryptonButton_ResetDuLieu_Click
//
// 10. Hàm DiQuaLienKet được gọi ở 3 tệp:
//    - Module_HoTroLuuDataTheoNamCu, trong hàm: XoaTepLichSuNeuRong
//    - Module_NhatKyNhaPhatTrien, trong hàm: DonDep
//    - Module_TenCotKhongDau, trong hàm: ChuanHoaThuMucLichSu
//
// 11. Lớp KetQuaDatLai được dùng ở 1 tệp:
//    - Form6_1_CaiDat_TrangChinh, trong hàm: kryptonButton_ResetDuLieu_Click
//
// 12. Thuộc tính KetQuaDatLai.DaLam được dùng ở 1 tệp:
//    - Form6_1_CaiDat_TrangChinh, trong hàm: kryptonButton_ResetDuLieu_Click
//
// 13. Thuộc tính KetQuaDatLai.Loi được dùng ở 1 tệp:
//    - Form6_1_CaiDat_TrangChinh, trong hàm: kryptonButton_ResetDuLieu_Click
//
// 14. Hàm LaMoiTruongPhatTrien được gọi ở 2 tệp:
//    - Module_HeThong, trong hàm: CapNhatBieuTuongThuMucPhanMem
//    - Module_ManifestCSDL, trong hàm: DangChayMoiTruongPhatTrien
//
// 15. Hàm NapDuLieuCauHoiBaoMat được gọi ở 2 tệp:
//    - Form1_2_HeThong_DangKyTaiKhoan, trong hàm: InitCauHoiVaFocus_DangKy
//    - Form1_3_HeThong_QuenMatKhau, trong hàm: InitCauHoiVaFocus
//
// 16. Hàm TimMucLaTrongThuMucPhanMem được gọi ở 1 tệp:
//    - Program, trong hàm: KiemTraViTriPhanMem
// HẾT TÓM TẮT MODULE Module_KhoiTaoCSDL
///Phiên bản 2
///
//TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026
using Microsoft.Data.Sqlite;
using System.Collections;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
namespace PhanMemThiDua2026
{
    public static class Module_KhoiTaoCSDL
    {
        // ===================== HẰNG SỐ / CẤU HÌNH =====================
        private const string THU_MUC_CONG_CU = "CongCuQuanLyCSDL";
        private const string THU_MUC_HUONG_DAN = "HuongDanSuDung";
        private const string THU_MUC_REPOSITORY = "CoreDatabaseRepository";
        private const string THU_MUC_BACKUP = "Database Backup";
        // Thư mục dự phòng thứ 3 của bản cũ (cs1..cs4, csex mã hóa) — ĐÃ BỎ: khởi động sẽ xóa nếu còn sót
        private const string THU_MUC_WINDOW_CU = "window-x64";
        private const string THU_MUC_DATABASE = "Database";
        private const string THU_MUC_BAN_SAO_LUU = "Bansaoluu";
        private const string THU_MUC_LUUTRUTHIDUA_LICHSU = "LuuTruThiDua_LichSu";
        private const string TEN_NHAT_KY_LAM_SACH = "NhatKy_LamSach.txt";
        private const string TEN_TAI_KHOAN_HE_THONG = "System (Quyền cao nhất)";
        private const string HAU_TO_TAM = ".tmp";
        private const string HAU_TO_SYNCBAK = ".syncbak";   // chỉ còn để nhận diện rác của phiên bản cũ
        // Tệp bản sao lưu do ServiceData tạo trong Database\Bansaoluu: Backup_*.bak (mới) và Backup_*.pmtd (đời cũ, vẫn đọc được)
        private const string TIEN_TO_BAN_SAO_LUU = "Backup_";
        private static readonly string[] DuoiBanSaoLuuHopLe = { ".bak", ".pmtd" };
        private const int SO_LUOT_DONG_BO_TOI_DA = 3;
        private const int MAX_LOI_GHI_NHAT_KY = 50;          // chặn nhật ký phình to khi lỗi hàng loạt
        // true : thư mục CoreDatabaseRepository chỉ do TuanTraVaPhucHoiCoreRepository quản lý (chính sách "không tự ý ghi đè khi lệch SHA-256"),
        //        không để đồng bộ "bản mới hơn thắng" ghi đè lên.
        private const bool DONG_BO_BO_QUA_CORE_REPOSITORY = true;
        // Dung sai thời gian khi so sánh LastWriteTime (FAT/exFAT/chia sẻ mạng có độ phân giải 2 giây)
        private static readonly TimeSpan DungSaiThoiGian = TimeSpan.FromSeconds(2);
        // Tuần tự hóa MỌI thao tác bảo trì ghi/xóa tệp (khởi tạo, tuần tra, dọn rác) để không giẫm chân nhau:
        // trước đây dọn rác có thể xóa tệp .tmp đang ghi dở của khởi tạo, hoặc 2 luồng ghi cùng 1 tệp.
        private static readonly Lock _khoaBaoTri = new();
        private static readonly string[] ThuMucDongBo = { THU_MUC_CONG_CU, THU_MUC_HUONG_DAN };
        private readonly record struct TaiNguyenCSDL(string Backup, string Db);
        private static readonly TaiNguyenCSDL[] DanhSachTaiNguyen =
        {
            new("cs1.bak", "csdl1.db"),
            new("cs2.bak", "csdl2.db"),
            new("cs3.bak", "csdl3.db"),
            new("cs4.bak", "csdl4.db"),
            new("csex.bak", "csdlex.xlsx")
        };
        // Kho lõi CoreDatabaseRepository (2 vùng: Database\CongCuQuanLyCSDL\... và Database Backup\CongCuQuanLyCSDL\...).
        // 15/12/2026: mọi tệp mang ĐÚNG tên và đuôi thật. Bỏ tên giả không đuôi data1-5/data9: tệp PE không đuôi (data9) rồi tự chép
        // thành e_sqlite3.dll cạnh exe là đúng mẫu "thả DLL" mà phần mềm diệt virus theo dõi. Thiếu/hỏng bản chính thì nạp thẳng
        // bản dự phòng (tên thật e_sqlite3.dll) tại chỗ sau khi khớp mã băm SHA-256 ghi sẵn lúc build (DangKyNapThuVienDuPhong),
        // rồi chép đúng tệp đó (đã khớp băm, không đổi tên) ra cạnh exe cho lần khởi động sau (GhiNhatKyNeuDungThuVienDuPhong). Bản sao CSDL xuất xưởng (ServiceData > Khôi phục dữ liệu gốc chép ra) giữ nguyên nội dung.
        // Tên KHÔNG bắt đầu bằng "csdl" để không lẫn với các chỗ dò CSDL thật theo tên (LaTepHongGiuLai, kiểm tra thư mục chuyển giao).
        internal const string TEN_THU_VIEN_SQLITE = "e_sqlite3.dll";
        internal static readonly string[] DanhSachDataTheoThuTu =
        {
            "BanGoc_CSDL1.db", "BanGoc_CSDL2.db", "BanGoc_CSDL3.db", "BanGoc_CSDL4.db", "BanGoc_CSDLEx.xlsx", TEN_THU_VIEN_SQLITE
        };
        private static readonly HashSet<string> DanhSachDataHopLe =
            new(DanhSachDataTheoThuTu, StringComparer.OrdinalIgnoreCase);
        // Tên cũ (trước 15/12/2026) -> tên mới. Chỉ là tệp DỮ LIỆU (SQLite/xlsx), đổi tên 1 lần tại chỗ trong kho lõi khi nâng cấp.
        // data9 (DLL không đuôi) KHÔNG đổi tên thành .dll: bản dự phòng mới được sao từ bản chính đã khớp mã băm, data9 bị dọn như tệp lạ.
        // data6/7/8/10/11/12 (thư viện của bản trước .NET 10) cũng bị dọn như tệp lạ.
        private static readonly (string Cu, string Moi)[] TenCuKhoLoi =
        {
            ("data1", "BanGoc_CSDL1.db"), ("data2", "BanGoc_CSDL2.db"), ("data3", "BanGoc_CSDL3.db"),
            ("data4", "BanGoc_CSDL4.db"), ("data5", "BanGoc_CSDLEx.xlsx")
        };
        // Danh sách trắng của chính sách làm sạch (tạo 1 lần, không dựng lại mỗi lần gọi)
        private static readonly HashSet<string> AllowFilesBackup = new(StringComparer.OrdinalIgnoreCase)
            { "cs1.bak", "cs2.bak", "cs3.bak", "cs4.bak", "csex.bak", TEN_NHAT_KY_LAM_SACH, Module_HeThong.TEN_TEP_BIEU_TUONG_THU_MUC };
        // Module_TepKhoa.TEN_THU_MUC ("KhoaBaoMat"): tệp khóa bảo mật — thiếu tên này thì chính sách làm sạch xóa mất khóa
        private static readonly HashSet<string> AllowDirsBackup = new(StringComparer.OrdinalIgnoreCase)
            { THU_MUC_CONG_CU, THU_MUC_HUONG_DAN, Module_TepKhoa.TEN_THU_MUC };
        private static readonly HashSet<string> AllowFilesDatabase = new(StringComparer.OrdinalIgnoreCase)
            { "csdl1.db", "csdl2.db", "csdl3.db", "csdl4.db", "csdlex.xlsx", TEN_NHAT_KY_LAM_SACH, Module_HeThong.TEN_TEP_BIEU_TUONG_THU_MUC,
              Module_ManifestCSDL.TEN_TEP };   // manifest cũ ở Database\: giữ để Module_ManifestCSDL kịp chuyển sang NhatKyNhaPhatTrien (bản mới nằm trong thư mục đó)
        private static readonly HashSet<string> AllowDirsDatabase = new(StringComparer.OrdinalIgnoreCase)
            { THU_MUC_BAN_SAO_LUU, THU_MUC_CONG_CU, THU_MUC_HUONG_DAN, THU_MUC_LUUTRUTHIDUA_LICHSU, Module_TepKhoa.TEN_THU_MUC,
              Module_NhatKyNhaPhatTrien.TEN_THU_MUC };   // nhật ký nhà phát triển + tệp tạm: thiếu tên này thì bị dọn mất
        private static readonly HashSet<string> AllowFilesBanSaoLuu = new(StringComparer.OrdinalIgnoreCase)
            { TEN_NHAT_KY_LAM_SACH, "GiayPhepCapQuyen_ServiceRestore.dat", "GiayPhepCapQuyen_ServiceBackup.dat", Module_HeThong.TEN_TEP_BIEU_TUONG_THU_MUC };
        // ===================== TIỆN ÍCH CHUNG =====================
        private static string ChuanHoaDuongDan(string path) =>
            Path.GetFullPath(path).TrimEnd('\\', '/') + Path.DirectorySeparatorChar;
        private static void ThaoGoQuyenReadOnly(string path)
        {
            if (File.Exists(path))
            {
                try
                {
                    FileAttributes attr = File.GetAttributes(path);
                    if ((attr & FileAttributes.ReadOnly) == FileAttributes.ReadOnly)
                        File.SetAttributes(path, attr & ~FileAttributes.ReadOnly);
                }
                catch { }
            }
        }
        private static void DatReadOnly(string path)
        {
            try
            {
                // Chỉ ghi thuộc tính khi thật sự khác: tránh I/O + quét diệt virus mỗi lần mở app
                var attr = File.GetAttributes(path);
                if (attr != FileAttributes.ReadOnly)
                    File.SetAttributes(path, FileAttributes.ReadOnly);
            }
            catch { /* tệp không tồn tại / không đủ quyền: bỏ qua như bản cũ */ }
        }
        private static void XoaTepBestEffort(string path)
        {
            try
            {
                if (File.Exists(path))
                {
                    ThaoGoQuyenReadOnly(path);
                    File.Delete(path);
                }
            }
            catch { /* dọn tệp tạm, best-effort */ }
        }
        // File phải tồn tại và khác 0 byte mới coi là hợp lệ.
        private static bool FileCoDuLieuHopLe(string filePath)
        {
            try
            {
                return File.Exists(filePath) && new FileInfo(filePath).Length > 0;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[FileCoDuLieuHopLe] Không thể kiểm tra '{filePath}': {ex.Message}");
                return false;
            }
        }
        private static string TinhSHA256(string filePath)
        {
            try
            {
                using var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read, 81920, FileOptions.SequentialScan);
                return Convert.ToHexString(SHA256.HashData(stream));   // không cấp phát đối tượng SHA256 mỗi lần
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[TinhSHA256] Không thể tính SHA-256 '{filePath}': {ex.Message}");
                return string.Empty;
            }
        }
        internal static bool LaMoiTruongPhatTrien()
        {
            string currentExePath = AppDomain.CurrentDomain.BaseDirectory;
            return currentExePath.Contains(@"\bin\Debug\", StringComparison.OrdinalIgnoreCase) ||
                   currentExePath.Contains(@"\bin\Release\", StringComparison.OrdinalIgnoreCase);
        }
        /// <summary>
        /// Chốt chặn an toàn trước khi XÓA: phải là thư mục CON của thư mục cài đặt (thư mục dữ liệu cũng nằm trong đó)
        /// và không đi qua junction/symlink nào. Đường dẫn đúng về mặt chữ chưa đủ: "Database" là junction thì tệp bị xóa
        /// nằm ở thư mục đích, ngoài phần mềm.
        /// </summary>
        private static bool LaThuMucAnToanDeDon(string dirPath) => LaThuMucAnToanDeDon(dirPath, AppContext.BaseDirectory);
        /// <summary>Bản nhận thư mục cài đặt (để kiểm thử).</summary>
        internal static bool LaThuMucAnToanDeDon(string dirPath, string thuMucCaiDat)
        {
            try
            {
                string d = ChuanHoaDuongDan(dirPath), goc = ChuanHoaDuongDan(thuMucCaiDat);
                return d.Length > goc.Length && d.StartsWith(goc, StringComparison.OrdinalIgnoreCase) && !DiQuaLienKet(d, goc);
            }
            catch
            {
                return false;
            }
        }
        /// <summary>
        /// true nếu thư mục, hoặc một cấp cha bên dưới <paramref name="goc"/>, là junction/symlink. Không xét chính thư mục gốc:
        /// người dùng đặt cả phần mềm sau một liên kết thì mọi thứ bên trong vẫn là của phần mềm.
        /// Không đọc được thuộc tính => true (không chắc chắn thì không đụng tới).
        /// </summary>
        internal static bool DiQuaLienKet(string thuMuc, string goc)
        {
            string gocChuan = ChuanHoaDuongDan(goc);
            for (string? d = Path.GetFullPath(thuMuc).TrimEnd('\\', '/');
                 d != null && ChuanHoaDuongDan(d).Length > gocChuan.Length;
                 d = Path.GetDirectoryName(d))
            {
                try
                {
                    if ((File.GetAttributes(d) & FileAttributes.ReparsePoint) == 0) continue;
                    Debug.WriteLine($"[DiQuaLienKet] '{d}' là liên kết thư mục");
                    return true;
                }
                catch (Exception ex) when (ex is FileNotFoundException or DirectoryNotFoundException) { }   // chưa tạo: không phải liên kết
                catch { return true; }
            }
            return false;
        }
        /// <summary>
        /// Tệp bản sao lưu hợp lệ: tên bắt đầu "Backup_" và đuôi CHÍNH XÁC là .bak hoặc .pmtd (đời cũ).
        /// So đuôi bằng Path.GetExtension nên "Backup_x.bakx" hoặc "Backup_x.bak.tmp" (tệp dở dang) KHÔNG được coi là hợp lệ.
        /// </summary>
        private static bool LaTepBanSaoLuuHopLe(FileInfo fi)
        {
            if (!fi.Name.StartsWith(TIEN_TO_BAN_SAO_LUU, StringComparison.OrdinalIgnoreCase)) return false;
            string duoi = fi.Extension;
            foreach (string d in DuoiBanSaoLuuHopLe)
                if (duoi.Equals(d, StringComparison.OrdinalIgnoreCase)) return true;
            return false;
        }
        /// <summary>Tệp phụ của SQLite: WAL / SHM / rollback journal. Xóa các tệp này khi DB đang ghi sẽ làm hỏng CSDL.</summary>
        private static bool LaTepPhuSQLite(string extension) =>
            extension.EndsWith("-wal", StringComparison.OrdinalIgnoreCase) ||
            extension.EndsWith("-shm", StringComparison.OrdinalIgnoreCase) ||
            extension.EndsWith("-journal", StringComparison.OrdinalIgnoreCase);
        // ===================== GHI TỆP NGUYÊN TỬ =====================
        /// <summary>
        /// Sao chép qua tệp tạm cùng thư mục: Flush xuống đĩa → kiểm tra dung lượng → Move thay thế.
        /// Mất điện / bị ngắt giữa chừng thì tệp đích cũ còn nguyên (không bao giờ để lại tệp rỗng/cụt).
        /// </summary>
        private static void SaoChepAnToan(string nguon, string dich, bool giuThuocTinhVaThoiGian)
        {
            string tam = dich + HAU_TO_TAM;
            try
            {
                XoaTepBestEffort(tam);
                const int bufferSize = 81920;
                long dungLuong;
                using (var s = new FileStream(nguon, FileMode.Open, FileAccess.Read, FileShare.ReadWrite, bufferSize, FileOptions.SequentialScan))
                using (var t = new FileStream(tam, FileMode.Create, FileAccess.Write, FileShare.None, bufferSize, FileOptions.WriteThrough))
                {
                    dungLuong = s.Length;
                    s.CopyTo(t, bufferSize);
                    t.Flush(true);
                }
                if (new FileInfo(tam).Length != dungLuong)
                    throw new IOException($"Sao chép không đủ dung lượng: '{nguon}'.");
                if (giuThuocTinhVaThoiGian)
                {
                    File.SetLastWriteTimeUtc(tam, File.GetLastWriteTimeUtc(nguon));   // đặt thời gian TRƯỚC khi gắn ReadOnly
                    var thuocTinh = File.GetAttributes(nguon) &
                        (FileAttributes.ReadOnly | FileAttributes.Hidden | FileAttributes.System | FileAttributes.Archive);
                    File.SetAttributes(tam, thuocTinh == 0 ? FileAttributes.Normal : thuocTinh);
                }
                else
                {
                    File.SetAttributes(tam, FileAttributes.Normal);
                }
                ThaoGoQuyenReadOnly(dich);
                File.Move(tam, dich, true);
            }
            finally
            {
                XoaTepBestEffort(tam);
            }
        }
        /// <summary>Cho phép 1 hàm khác (giải mã/mã hóa CSDL) ghi ra tệp tạm, kiểm tra rồi mới thay thế tệp đích.</summary>
        private static void GhiAnToan(string dich, Action<string> taoTep)
        {
            string tam = dich + HAU_TO_TAM;
            try
            {
                XoaTepBestEffort(tam);
                taoTep(tam);
                if (!FileCoDuLieuHopLe(tam))
                    throw new IOException($"Tệp tạm rỗng hoặc không được tạo: '{tam}'.");
                ThaoGoQuyenReadOnly(dich);
                File.Move(tam, dich, true);
            }
            finally
            {
                XoaTepBestEffort(tam);
            }
        }
        // ===================== KHỞI ĐỘNG =====================
        // KHỞI ĐỘNG BẤT ĐỒNG BỘ: không gây đơ ứng dụng trên máy cấu hình yếu
        // LƯU Ý: nơi gọi phải await xong hàm này TRƯỚC khi mở bất kỳ CSDL nào, vì hàm có thể đang khôi phục chính các tệp CSDL đó.
        internal static async Task BinhMinhOSantoriniAsync()
        {
            await Task.Run(() =>
            {
                try
                {
                    BinhMinhOSantoriniCore();
                }
                catch (Exception ex)
                {
                    Debug.WriteLine("Lỗi nghiêm trọng khi khởi tạo CSDL: " + ex.Message);
                    try { Module_NhatKy.GhiNhatKy(TEN_TAI_KHOAN_HE_THONG, "LỖI - Khởi tạo CSDL", ex.Message); } catch { }
                }
            });
        }
        private static void BinhMinhOSantoriniCore()
        {
            lock (_khoaBaoTri)
            {
                // 1. Chỉ khôi phục các tệp Core Repository bị thiếu,
                // không thực hiện kiểm tra toàn vẹn và băm SHA-256.
                TuanTraVaPhucHoiCoreRepository(kiemTraToanVen: false);
                // 2. Thư viện SQLite: thiếu bản chính thì DangKyNapThuVienDuPhong (Program.Main) đã nạp bản dự phòng tại chỗ;
                //    ở đây chép bản dự phòng (khớp mã băm) ra cạnh exe cho lần khởi động sau + ghi nhật ký.
                GhiNhatKyNeuDungThuVienDuPhong();
                string srcDir = Path.Combine(AppContext.BaseDirectory, THU_MUC_BACKUP);
                string dbDir = Module_DanduongGPS.ThuMucCoSoDuLieu;
                Directory.CreateDirectory(srcDir);
                XoaThuMucWindowCu();
                Directory.CreateDirectory(dbDir);
                var loi = new List<string>();
                byte[]? key = null;
                try
                {
                    // Chưa nạp được tệp khóa => KHÔNG khôi phục/mã hóa lại CSDL (khóa rỗng sẽ sinh tệp không giải mã được).
                    if (!Module_DanduongGPS.KhoaDaSanSang)
                    {
                        Debug.WriteLine("[KhoiTaoCSDL] Bỏ qua khôi phục CSDL: chưa nạp được tệp khóa.");
                        return;
                    }
                    key = Module_BaoMatAES.HoaVanNoTrenDuongRaChienDich256v1(
                        Module_DanduongGPS.ToiYeuMeoCam1);
                    _laCaiDatMoi = LaLanChayDauTien(dbDir);
                    foreach (var res in DanhSachTaiNguyen)
                    {
                        // Mỗi tài nguyên tự xử lý lỗi độc lập.
                        // Một tệp lỗi không làm gián đoạn các tệp còn lại.
                        try
                        {
                            KhoiPhucMotTaiNguyen(
                                res,
                                srcDir,
                                dbDir,
                                key);
                        }
                        catch (Exception ex)
                        {
                            string m = $"[LỖI KHÔI PHỤC] {res.Db}: {ex.Message}";
                            Debug.WriteLine(m);
                            loi.Add(m);
                        }
                    }
                }
                finally
                {
                    // Xóa khóa khỏi RAM sau khi hoàn tất xử lý.
                    if (key != null)
                        CryptographicOperations.ZeroMemory(key);
                }
                // 3. Ghi nhật ký nếu có tài nguyên khôi phục thất bại.
                if (loi.Count > 0)
                {
                    try
                    {
                        Module_NhatKy.GhiNhatKy(
                            TEN_TAI_KHOAN_HE_THONG,
                            "LỖI - Khôi phục CSDL khi khởi động",
                            string.Join("\r\n", loi));
                    }
                    catch
                    {
                        // Không để lỗi ghi nhật ký chặn quá trình khởi động.
                    }
                }
                // 4. Ghi nhật ký các tệp CSDL đã bị tạo lại / đổi tên (người dùng cần biết để khôi phục từ bản sao lưu).
                var canhBao = CanhBaoKhoiPhucCSDL;
                if (canhBao.Count > 0)
                {
                    try
                    {
                        Module_NhatKy.GhiNhatKy(TEN_TAI_KHOAN_HE_THONG, "CẢNH BÁO - Tự khôi phục CSDL khi khởi động",
                            string.Join("\r\n", canhBao));
                    }
                    catch { }
                }
                // Không đồng bộ thư mục công cụ và hướng dẫn.
                // Không khóa ReadOnly các tệp trong thư mục Backup.
            }
        }
        public static void BaoTriSauKhoiDong()
        {
            lock (_khoaBaoTri)   // lock có tính reentrant nên gọi lồng an toàn
            {
                TuanTraVaPhucHoiCoreRepository(kiemTraToanVen: true);
                string srcDir = Path.Combine(AppContext.BaseDirectory, THU_MUC_BACKUP);
                string dbDir = Module_DanduongGPS.ThuMucCoSoDuLieu;
                DongBoThuMucHeThong(srcDir, dbDir);
                foreach (var folder in ThuMucDongBo)
                {
                    string path = Path.Combine(srcDir, folder);
                    if (!Directory.Exists(path) || DiQuaLienKet(path, AppContext.BaseDirectory)) continue;
                    // Không đi xuyên junction/symlink: tránh đặt ReadOnly lên tệp nằm ngoài phần mềm
                    var khongTheoLienKet = new EnumerationOptions { RecurseSubdirectories = true, AttributesToSkip = FileAttributes.ReparsePoint };
                    foreach (var file in Directory.EnumerateFiles(path, "*", khongTheoLienKet))
                    {
                        try
                        {
                            var a = File.GetAttributes(file);
                            if ((a & FileAttributes.ReadOnly) == 0)          // chỉ ghi khi cần
                                File.SetAttributes(file, a | FileAttributes.ReadOnly);
                        }
                        catch { }
                    }
                }
            }
        }
        // Xóa thư mục "window-x64" của bản cũ (tệp bên trong đặt ReadOnly nên phải gỡ trước). Lỗi thì để lần khởi động sau.
        private static void XoaThuMucWindowCu()
        {
            if (LaMoiTruongPhatTrien()) return;   // đang lập trình/chạy từ Visual Studio: không xóa gì
            try
            {
                string thuMuc = Path.Combine(AppContext.BaseDirectory, THU_MUC_WINDOW_CU);
                if (!Directory.Exists(thuMuc)) return;
                if ((new DirectoryInfo(thuMuc).Attributes & FileAttributes.ReparsePoint) != 0) return;
                RemoveReadOnlyRecursive(thuMuc);
                Directory.Delete(thuMuc, true);
                Debug.WriteLine("[KhoiTaoCSDL] Đã xóa thư mục cũ " + THU_MUC_WINDOW_CU);
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[KhoiTaoCSDL] Chưa xóa được " + THU_MUC_WINDOW_CU + ": " + ex.Message);
            }
        }
        private static void KhoiPhucMotTaiNguyen(TaiNguyenCSDL res, string srcDir, string dbDir, byte[] key)
        {
            string pBackup = Path.Combine(srcDir, res.Backup);
            string pDb = Path.Combine(dbDir, res.Db);
            // Tệp 0 byte (do mất điện lúc ghi) coi như mất — bản gốc chỉ kiểm tra File.Exists nên tệp rỗng tồn tại vĩnh viễn
            bool b = FileCoDuLieuHopLe(pBackup);
            bool d = FileCoDuLieuHopLe(pDb);
            // Tệp CSDL có dung lượng nhưng phần đầu tệp sai định dạng (ghi đè dở, virus, sửa tay...) => coi như hỏng.
            // KHÔNG xóa: đổi tên giữ lại để còn cứu dữ liệu, rồi khôi phục như trường hợp mất tệp.
            if (d && !DauTepCSDLHopLe(pDb))
            {
                string giuLai = GiuLaiTepHongKemTepPhu(pDb);
                GhiCanhBaoKhoiPhuc($"{res.Db}: tệp bị hỏng (sai định dạng), đã đổi tên giữ lại thành \"{Path.GetFileName(giuLai)}\".", luonBao: true);
                d = false;
            }
            if (!d && b)
            {
                // Tệp -wal/-shm/-journal còn sót của CSDL cũ: để nguyên cạnh tệp CSDL mới thì SQLite sẽ áp nhật ký cũ lên
                // CSDL mới => hỏng dữ liệu. Đổi tên giữ lại trước khi tạo lại tệp.
                GiuLaiTepPhuMoCoi(pDb);
            }
            if (b) // Backup là nguồn sạch nhất
            {
                if (!d)
                {
                    GhiAnToan(pDb, tam => Module_BaoMatAES.GiaiMaCSDL(pBackup, tam, key));
                    GhiCanhBaoKhoiPhuc($"{res.Db}: bị mất/hỏng, đã tạo lại từ bản dự phòng gốc trong \"Database Backup\" (dữ liệu gốc, KHÔNG phải dữ liệu đang làm việc gần nhất).");
                }
            }
            else if (d) // Backup mất
            {
                GhiAnToan(pBackup, tam => Module_BaoMatAES.MaHoaCSDL(pDb, tam, key));
            }
            else
            {
                GhiCanhBaoKhoiPhuc($"{res.Db}: bị mất ở cả 2 nơi (Database, Database Backup), không thể tự khôi phục.", luonBao: true);
            }
            // Bảo vệ các tệp đã đồng bộ
            DatReadOnly(pBackup);
        }
        // ===================== ĐẶT LẠI DỮ LIỆU VỀ TRẠNG THÁI ĐÓNG GÓI =====================
        // Nút "Đặt lại dữ liệu" ở Form6_1_CaiDat_TrangChinh. Không có bản CSDL "sạch" nào để chép đè (cả Database Backup lẫn bản
        // triển khai đều mang dữ liệu thử) nên xóa CÓ CHỌN LỌC theo từng bảng:
        //  - XÓA: dữ liệu nghiệp vụ 3 chế độ (danh sách người, Ba nhất/Sổ vàng, thi đua tháng, khen thưởng, thống kê = toàn bộ csdl4),
        //         danh mục đơn vị (đơn vị, đơn vị trực thuộc, đơn vị bỏ qua cảnh báo, ký hiệu, đơn vị ban hành tờ trình), tiêu đề văn bản,
        //         cán bộ lập danh sách, nhật ký ứng dụng (csdl3), toàn bộ LuuTruThiDua_LichSu (năm cũ + kho quyết định).
        //  - TỶ LỆ: về 0 (người dùng tự nhập lại), ghi đúng kiểu ô đang lưu (mã hóa / chữ thường) vì nơi đọc mỗi bảng một kiểu.
        //  - GIỮ: bản sao lưu Database\Bansaoluu (CẤM xóa), tài khoản + khóa (csdl1, KhoaBaoMat), chức vụ, chỉ huy, tỉnh/thành phố, giao diện, năm/tháng hệ thống, mẫu csdlex.
        //  - Cuối cùng làm mới bản gốc "Database Backup" từ CSDL đã sạch (không thì CSDL mất/hỏng sẽ được tạo lại bằng dữ liệu thử cũ).
        // Nơi gọi PHẢI khởi động lại phần mềm ngay sau đó (mọi trang đang giữ dữ liệu cũ trong RAM).
        internal sealed class KetQuaDatLai
        {
            public List<string> DaLam { get; } = new();
            public List<string> Loi { get; } = new();
        }
        private static readonly CheDoDoiTuong[] Ba_CheDo = { CheDoDoiTuong.CBCS, CheDoDoiTuong.TanBinh, CheDoDoiTuong.HocVien };
        private static readonly string[] CotTyLeLoai = { "Loai_1", "Loai_2", "Loai_3", "Loai_4", "Khong_PL" };
        private static readonly string[] CotSoLoai = { "SoLoai1", "SoLoai2", "SoLoai3" };
        /// <summary>csdl2 - bảng danh sách: xóa mọi dòng, ID đếm lại từ 1.</summary>
        private static IEnumerable<string> BangXoaHetCSDL2()
        {
            foreach (var c in Ba_CheDo)
            {
                yield return Module_CheDoDoiTuong.DanhSach(c);
                yield return Module_CheDoDoiTuong.BaNhat(c);
                yield return Module_CheDoDoiTuong.SoVangBaNhat(c);
                yield return Module_CheDoDoiTuong.DonVi(c);
                yield return Module_CheDoDoiTuong.BoQuaCanhBao(c);
            }
            yield return "DanhSach_Nhap";
            yield return "DanhSachDonVi_CapTrucThuoc";
        }
        /// <summary>csdl2 - bảng cấu hình 1 dòng: GIỮ dòng (nhiều nơi ghi bằng UPDATE ... WHERE ID = 1), chỉ xóa trắng ô.</summary>
        private static IEnumerable<(string Bang, string[] Cot)> OXoaTrangCSDL2()
        {
            yield return ("ThongTin", new[] { "TenTrungDoan", "TenTieuDoan", "textBox1_TenTrungDoanDong1", "KyHieuBaoCao" });
            yield return ("KyHieu_DonVi", new[] { "KyHieu_TrungDoan", "KyHieu_TieuDoan" });
            yield return ("DanhSach_DonViBanHanhToTrinh", new[] { "TenDonVi" });
            yield return (Module_XuatBienBan.BangCanBoLapDanhSach, new[] { "HoVaTen" });
            yield return (Module_CheDoDoiTuong.CBCS_CauHinhChiHuy, new[] { "DonViChiHuy" });   // đơn vị BCH đã bị xóa cùng danh sách đơn vị
            foreach (var c in Ba_CheDo) yield return (Module_CheDoDoiTuong.TomTatBaNhat(c), new[] { "NoiDung" });
        }
        /// <summary>csdl2 - ô tỷ lệ (chữ) về "0".</summary>
        private static IEnumerable<(string Bang, string[] Cot)> OTyLeVe0()
        {
            foreach (var c in Ba_CheDo)
            {
                yield return (Module_CheDoDoiTuong.QuyDinhTyLe(c), CotTyLeLoai);
                yield return (Module_CheDoDoiTuong.QuyDinhTyLeBaNhat(c), new[] { "TyLe" });
            }
            yield return (Module_CheDoDoiTuong.CBCS_QuyDinhTyLeBCH, CotTyLeLoai);
            yield return (Module_CheDoDoiTuong.CBCS_QuyDinhTyLeXetNam, new[] { "TyLe_CSTD", "TyLe_CSTT", "TyLe_HTNV" });
            yield return ("ThongTin", new[] { "PTLoai1", "PTLoai2", "PTLoai3" });
        }
        /// <summary>csdl2 - ô số lượng chỉ tiêu (số nguyên) về 0.</summary>
        private static IEnumerable<string> BangSoLuongVe0()
        {
            yield return Module_CheDoDoiTuong.CBCS_CauHinhChiHuy;
            yield return Module_CheDoDoiTuong.ChiTieuSoLuong(CheDoDoiTuong.TanBinh);
            yield return Module_CheDoDoiTuong.ChiTieuSoLuong(CheDoDoiTuong.HocVien);
        }
        /// <summary>csdl3 - nhật ký ứng dụng + lịch sử nạp bản sao lưu.</summary>
        private static readonly string[] BangXoaHetCSDL3 = { "NhatKyUngDung", "LichSuNapDuLieu" };
        /// <summary>
        /// Đặt lại dữ liệu. Chạy ĐỒNG BỘ, nặng I/O: gọi từ luồng nền. Mỗi bước tự bắt lỗi (một bước hỏng không chặn bước sau),
        /// riêng bước xóa trong từng CSDL nằm trọn 1 giao dịch: lỗi giữa chừng thì CSDL đó giữ nguyên.
        /// </summary>
        internal static KetQuaDatLai DatLaiVeTrangThaiDongGoi(Action<string>? baoTienDo = null)
        {
            var kq = new KetQuaDatLai();
            void Buoc(string ten, Action viec)
            {
                baoTienDo?.Invoke(ten);
                try { viec(); }
                catch (Exception ex)
                {
                    kq.Loi.Add($"{ten}: {ex.Message}");
                    Debug.WriteLine($"[DatLai] {ten}: {ex}");
                }
            }
            lock (_khoaBaoTri)
            {
                SqliteConnection.ClearAllPools();   // nhả kết nối các trang đang giữ trong pool
                Buoc("Xóa dữ liệu nghiệp vụ, danh mục đơn vị, đưa tỷ lệ về 0 (csdl2)", () => DatLaiCSDL2(Module_DanduongGPS.DuongDanCSDL2, kq));
                Buoc("Xóa thi đua tháng, khen thưởng, thống kê (csdl4)", () => XoaHetMoiBang(Module_DanduongGPS.DuongDanCSDL4, null, kq, "csdl4"));
                Buoc("Xóa nhật ký ứng dụng (csdl3)", () => XoaHetMoiBang(Module_DanduongGPS.DuongDanCSDL3, BangXoaHetCSDL3, kq, "csdl3"));
                SqliteConnection.ClearAllPools();
                Buoc("Xóa lịch sử năm cũ (LuuTruThiDua_LichSu)", () => XoaNoiDungThuMuc(Module_DanduongGPS.ThuMucLichSuThiDua, null, kq));
                // CẤM xóa Database\Bansaoluu (Backup_*.bak/.pmtd): đó là đường lui duy nhất nếu reset nhầm.
                Buoc("Làm mới bản gốc trong Database Backup", () => LamMoiBanGoc(kq));
            }
            return kq;
        }
        private static SqliteConnection MoGhi(string path)
        {
            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
                throw new FileNotFoundException("Không tìm thấy tệp CSDL.", path);
            var cn = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(path, khongTaoMoi: true, pooling: false, thoiGianCho: 15));
            cn.Open();
            return cn;
        }
        private static HashSet<string> TenBang(SqliteConnection cn, SqliteTransaction? tran)
        {
            var ds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            using var cmd = cn.CreateCommand();
            cmd.Transaction = tran;
            cmd.CommandText = "SELECT name FROM sqlite_master WHERE type = 'table' AND name NOT LIKE 'sqlite_%'";
            using var rd = cmd.ExecuteReader();
            while (rd.Read()) ds.Add(rd.GetString(0));
            return ds;
        }
        private static HashSet<string> TenCot(SqliteConnection cn, SqliteTransaction? tran, string bang)
        {
            var ds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            using var cmd = cn.CreateCommand();
            cmd.Transaction = tran;
            cmd.CommandText = $"SELECT name FROM pragma_table_info('{bang.Replace("'", "''")}')";
            using var rd = cmd.ExecuteReader();
            while (rd.Read()) ds.Add(rd.GetString(0));
            return ds;
        }
        private static int ThucThi(SqliteConnection cn, SqliteTransaction tran, string sql, params (string Ten, object? GiaTri)[] thamSo)
        {
            using var cmd = cn.CreateCommand();
            cmd.Transaction = tran;
            cmd.CommandText = sql;
            foreach (var (ten, giaTri) in thamSo) cmd.Parameters.AddWithValue(ten, giaTri ?? DBNull.Value);
            return cmd.ExecuteNonQuery();
        }
        /// <summary>Xóa mọi dòng của bảng (ID của bảng AUTOINCREMENT đếm lại từ 1). Trả số dòng đã xóa.</summary>
        private static int XoaHetBang(SqliteConnection cn, SqliteTransaction tran, HashSet<string> coBang, string bang)
        {
            if (!coBang.Contains(bang)) return 0;
            int n = ThucThi(cn, tran, $"DELETE FROM \"{bang}\"");
            if (CoBangSequence(cn, tran))   // chỉ có khi tệp có bảng AUTOINCREMENT
                ThucThi(cn, tran, "DELETE FROM sqlite_sequence WHERE name = @t", ("@t", bang));
            return n;
        }
        private static bool CoBangSequence(SqliteConnection cn, SqliteTransaction tran)
        {
            using var cmd = cn.CreateCommand();
            cmd.Transaction = tran;
            cmd.CommandText = "SELECT 1 FROM sqlite_master WHERE type = 'table' AND name = 'sqlite_sequence'";
            return cmd.ExecuteScalar() != null;
        }
        private static void DatLaiCSDL2(string path, KetQuaDatLai kq)
        {
            using var cn = MoGhi(path);
            using (var tran = cn.BeginTransaction())
            {
                var coBang = TenBang(cn, tran);
                long dong = 0;
                foreach (string bang in BangXoaHetCSDL2()) dong += XoaHetBang(cn, tran, coBang, bang);
                kq.DaLam.Add($"csdl2: đã xóa {dong:N0} dòng (danh sách người, Ba nhất, Sổ vàng, đơn vị).");
                foreach (var (bang, cot) in OXoaTrangCSDL2())
                {
                    if (!coBang.Contains(bang)) continue;
                    var coCot = TenCot(cn, tran, bang);
                    var dat = cot.Where(coCot.Contains).Select(c => $"\"{c}\" = ''").ToList();
                    if (dat.Count > 0) ThucThi(cn, tran, $"UPDATE \"{bang}\" SET {string.Join(", ", dat)}");
                }
                kq.DaLam.Add("csdl2: đã xóa trắng tiêu đề văn bản, ký hiệu đơn vị, cán bộ lập danh sách, tóm tắt thành tích.");
                int soO = 0;
                foreach (var (bang, cot) in OTyLeVe0()) soO += DuaTyLeVe0(cn, tran, coBang, bang, cot);
                foreach (string bang in BangSoLuongVe0())
                {
                    if (!coBang.Contains(bang)) continue;
                    var coCot = TenCot(cn, tran, bang);
                    var dat = CotSoLoai.Where(coCot.Contains).Select(c => $"\"{c}\" = 0").ToList();
                    if (dat.Count > 0) soO += ThucThi(cn, tran, $"UPDATE \"{bang}\" SET {string.Join(", ", dat)}") * dat.Count;
                }
                kq.DaLam.Add($"csdl2: đã đưa {soO} ô tỷ lệ / số lượng chỉ tiêu về 0.");
                tran.Commit();
            }
            ChotTep(cn, "Đặt lại dữ liệu (csdl2)");
        }
        /// <summary>
        /// Ô tỷ lệ về 0, GIỮ kiểu lưu của từng ô: ô đang là bản mã => ghi MaHoa("0"); ô chữ thường => "0"; ô NULL giữ NULL.
        /// (Bảng QuyDinhTyLe_* lưu chữ thường, bảng Ba nhất / ThongTin lưu bản mã; GiaiMa đọc chữ thường ra rỗng nên không ghi lẫn được.)
        /// </summary>
        private static int DuaTyLeVe0(SqliteConnection cn, SqliteTransaction tran, HashSet<string> coBang, string bang, string[] cot)
        {
            if (!coBang.Contains(bang)) return 0;
            var coCot = TenCot(cn, tran, bang);
            var cotCo = cot.Where(coCot.Contains).ToArray();
            if (cotCo.Length == 0) return 0;
            var oCanGhi = new List<(long RowId, string Cot, string GiaTri)>();
            using (var cmd = cn.CreateCommand())
            {
                cmd.Transaction = tran;
                cmd.CommandText = $"SELECT rowid, {string.Join(", ", cotCo.Select(c => $"\"{c}\""))} FROM \"{bang}\"";
                using var rd = cmd.ExecuteReader();
                string? maHoa0 = null;
                while (rd.Read())
                {
                    long rowId = rd.GetInt64(0);
                    for (int i = 0; i < cotCo.Length; i++)
                    {
                        if (rd.IsDBNull(i + 1)) continue;
                        string cu = Convert.ToString(rd.GetValue(i + 1)) ?? "";
                        string moi = Module_BaoMatAES.LaChuoiMa(cu) ? (maHoa0 ??= Module_BaoMatAES.MaHoa("0")) : "0";
                        oCanGhi.Add((rowId, cotCo[i], moi));
                    }
                }
            }
            foreach (var (rowId, c, giaTri) in oCanGhi)
                ThucThi(cn, tran, $"UPDATE \"{bang}\" SET \"{c}\" = @v WHERE rowid = @r", ("@v", giaTri), ("@r", rowId));
            return oCanGhi.Count;
        }
        /// <summary>Xóa mọi dòng của các bảng đã chỉ định (null = MỌI bảng trong tệp).</summary>
        private static void XoaHetMoiBang(string path, string[]? chiCacBang, KetQuaDatLai kq, string nhan)
        {
            using var cn = MoGhi(path);
            using (var tran = cn.BeginTransaction())
            {
                var coBang = TenBang(cn, tran);
                long dong = 0;
                foreach (string bang in chiCacBang ?? coBang.ToArray()) dong += XoaHetBang(cn, tran, coBang, bang);
                tran.Commit();
                kq.DaLam.Add($"{nhan}: đã xóa {dong:N0} dòng.");
            }
            ChotTep(cn, $"Đặt lại dữ liệu ({nhan})");
        }
        /// <summary>Sau Commit: thu gọn tệp (không bắt buộc) + gộp WAL vào tệp .db để bản gốc mã hóa từ tệp này là đầy đủ.</summary>
        private static void ChotTep(SqliteConnection cn, string ngucanh)
        {
            Module_HeThong.ThuGonKhongBatBuoc(cn, ngucanh);
            try
            {
                using var cmd = cn.CreateCommand();
                cmd.CommandText = "PRAGMA wal_checkpoint(TRUNCATE);";   // CSDL không ở WAL: lệnh vô hại
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex) { Debug.WriteLine($"[DatLai] {ngucanh} - gộp WAL: {ex.Message}"); }
        }
        /// <summary>
        /// Xóa tệp + thư mục con bên trong <paramref name="thuMuc"/> (giữ chính thư mục và tệp biểu tượng desktop.ini).
        /// <paramref name="chiTep"/> != null: chỉ xóa tệp ở mức trên cùng thỏa điều kiện, không đụng thư mục con.
        /// Không đi xuyên junction/symlink, chỉ xóa bên trong thư mục cài đặt.
        /// </summary>
        private static void XoaNoiDungThuMuc(string thuMuc, Func<FileInfo, bool>? chiTep, KetQuaDatLai kq)
        {
            var d = new DirectoryInfo(thuMuc);
            if (!d.Exists) return;
            if (!LaThuMucAnToanDeDon(thuMuc))
                throw new IOException($"Bỏ qua \"{d.Name}\": thư mục nằm ngoài phần mềm hoặc là liên kết thư mục.");
            int tep = 0, thuMucCon = 0;
            var loi = new List<string>();
            foreach (var fi in d.EnumerateFiles())
            {
                if (fi.Name.Equals(Module_HeThong.TEN_TEP_BIEU_TUONG_THU_MUC, StringComparison.OrdinalIgnoreCase)) continue;
                if (chiTep != null && !chiTep(fi)) continue;
                try { ThaoGoQuyenReadOnly(fi.FullName); fi.Delete(); tep++; }
                catch (Exception ex) { loi.Add($"{fi.Name}: {ex.Message}"); }
            }
            if (chiTep == null)
            {
                foreach (var con in d.EnumerateDirectories())
                {
                    try
                    {
                        if ((con.Attributes & FileAttributes.ReparsePoint) != 0) { con.Delete(); thuMucCon++; continue; }   // chỉ gỡ liên kết, không xóa đích
                        RemoveReadOnlyRecursive(con.FullName);
                        con.Delete(true);
                        thuMucCon++;
                    }
                    catch (Exception ex) { loi.Add($"{con.Name}\\: {ex.Message}"); }
                }
            }
            kq.DaLam.Add($"{d.Name}: đã xóa {tep} tệp" + (thuMucCon > 0 ? $", {thuMucCon} thư mục con." : "."));
            if (loi.Count > 0) throw new IOException($"{loi.Count} mục chưa xóa được (đang mở?): " + string.Join("; ", loi.Take(5)));
        }
        /// <summary>Mã hóa lại cs1..cs4, csex.bak từ CSDL hiện tại (đã sạch) - cùng cách KhoiPhucMotTaiNguyen tạo bản gốc khi thiếu.</summary>
        private static void LamMoiBanGoc(KetQuaDatLai kq)
        {
            Module_DanduongGPS.DamBaoKhoaDaNap();
            if (!Module_DanduongGPS.KhoaDaSanSang) throw new InvalidOperationException("Chưa nạp được tệp khóa bảo mật.");
            string srcDir = Path.Combine(AppContext.BaseDirectory, THU_MUC_BACKUP);
            string dbDir = Module_DanduongGPS.ThuMucCoSoDuLieu;
            if (!LaThuMucAnToanDeDon(srcDir)) throw new IOException("Thư mục Database Backup nằm ngoài phần mềm hoặc là liên kết thư mục.");
            Directory.CreateDirectory(srcDir);
            byte[] key = Module_BaoMatAES.HoaVanNoTrenDuongRaChienDich256v1(Module_DanduongGPS.ToiYeuMeoCam1);
            try
            {
                int n = 0;
                foreach (var res in DanhSachTaiNguyen)
                {
                    string pDb = Path.Combine(dbDir, res.Db), pBackup = Path.Combine(srcDir, res.Backup);
                    if (!FileCoDuLieuHopLe(pDb) || !DauTepCSDLHopLe(pDb)) continue;   // tệp lỗi: giữ bản gốc cũ, không chép lỗi sang
                    GhiAnToan(pBackup, tam => Module_BaoMatAES.MaHoaCSDL(pDb, tam, key));
                    DatReadOnly(pBackup);
                    n++;
                }
                kq.DaLam.Add($"Database Backup: đã làm mới {n} tệp bản gốc.");
            }
            finally { CryptographicOperations.ZeroMemory(key); }
        }
        // ===================== CẢNH BÁO KHÔI PHỤC CSDL =====================
        // Trước đây khi csdl*.db bị mất/hỏng, phần mềm âm thầm tạo lại từ bản gốc: người dùng thấy dữ liệu "biến mất"
        // mà không biết lý do và không biết còn bản sao lưu trong Database\Bansaoluu để khôi phục.
        private static readonly List<string> _canhBaoKhoiPhuc = new();
        /// <summary>Các tệp CSDL đã bị tự tạo lại/đổi tên trong lần khởi động này (rỗng = bình thường).</summary>
        public static IReadOnlyList<string> CanhBaoKhoiPhucCSDL
        {
            get { lock (_canhBaoKhoiPhuc) return _canhBaoKhoiPhuc.ToArray(); }
        }
        private static bool _laCaiDatMoi;
        private static void GhiCanhBaoKhoiPhuc(string noiDung, bool luonBao = false)
        {
            Debug.WriteLine("[KhoiPhucCSDL] " + noiDung);
            // Lần chạy đầu sau khi cài: tạo CSDL từ bản gốc là việc bình thường, không báo động
            if (_laCaiDatMoi && !luonBao) return;
            lock (_canhBaoKhoiPhuc) _canhBaoKhoiPhuc.Add(noiDung);
        }
        /// <summary>Cài mới = thư mục Database chưa có tệp CSDL nào có dữ liệu và chưa có bản sao lưu nào.</summary>
        private static bool LaLanChayDauTien(string dbDir)
        {
            try
            {
                foreach (var r in DanhSachTaiNguyen)
                    if (FileCoDuLieuHopLe(Path.Combine(dbDir, r.Db))) return false;
                string bsl = Path.Combine(dbDir, THU_MUC_BAN_SAO_LUU);
                if (Directory.Exists(bsl))
                    foreach (string f in Directory.EnumerateFiles(bsl, TIEN_TO_BAN_SAO_LUU + "*"))
                        if (LaTepBanSaoLuuHopLe(new FileInfo(f))) return false;
                return true;
            }
            catch { return false; }
        }
        /// <summary>Tệp CSDL hỏng đã được đổi tên giữ lại (vd "csdl2.db.hong-20261121-093000", "csdl2.db-wal.hong-...").</summary>
        private static bool LaTepHongGiuLai(string name) =>
            name.StartsWith("csdl", StringComparison.OrdinalIgnoreCase) &&
            (name.Contains(".hong-", StringComparison.OrdinalIgnoreCase) ||
             // Bản CSDL cũ ServiceData dời sang *.pmtd_old lúc khôi phục: còn sót nghĩa là dịch vụ chưa trả lại được (có thể là
             // bản dữ liệu duy nhất) => giữ lại; ServiceData tự xóa ở lần khôi phục kế tiếp
             name.EndsWith(".pmtd_old", StringComparison.OrdinalIgnoreCase));
        /// <summary>Kiểm tra chữ ký đầu tệp: SQLite ("SQLite format 3\0") với .db, ZIP ("PK\x03\x04") với .xlsx.
        /// Không đọc được (đang bị khóa...) thì coi là hợp lệ để không bao giờ đụng nhầm vào tệp tốt.</summary>
        private static bool DauTepCSDLHopLe(string path)
        {
            try
            {
                byte[] mau = path.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase)
                    ? new byte[] { 0x50, 0x4B, 0x03, 0x04 }
                    : Encoding.ASCII.GetBytes("SQLite format 3\0");
                byte[] dau = new byte[mau.Length];
                using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
                {
                    int doc = 0;
                    while (doc < dau.Length)
                    {
                        int n = fs.Read(dau, doc, dau.Length - doc);
                        if (n <= 0) break;
                        doc += n;
                    }
                    if (doc < dau.Length) return false;
                }
                return dau.AsSpan().SequenceEqual(mau);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[DauTepCSDLHopLe] Không đọc được '{path}': {ex.Message}");
                return true;
            }
        }
        private static string HauToHong() => ".hong-" + DateTime.Now.ToString("yyyyMMdd-HHmmss");
        /// <summary>Đổi tên tệp CSDL hỏng (kèm -wal/-shm/-journal) để giữ lại; trả về đường dẫn mới của tệp chính.</summary>
        private static string GiuLaiTepHongKemTepPhu(string pDb)
        {
            string hauTo = HauToHong();
            string moi = pDb + hauTo;
            ThaoGoQuyenReadOnly(pDb);
            File.Move(pDb, moi, true);
            foreach (string phu in new[] { "-wal", "-shm", "-journal" })
            {
                string p = pDb + phu;
                if (!File.Exists(p)) continue;
                try { ThaoGoQuyenReadOnly(p); File.Move(p, p + hauTo, true); }
                catch (Exception ex) { Debug.WriteLine($"[GiuLaiTepHong] {p}: {ex.Message}"); }
            }
            return moi;
        }
        /// <summary>Tệp CSDL chính đã mất nhưng còn tệp phụ của SQLite: đổi tên giữ lại (không xóa) trước khi tạo CSDL mới.</summary>
        private static void GiuLaiTepPhuMoCoi(string pDb)
        {
            string hauTo = HauToHong();
            foreach (string phu in new[] { "-wal", "-shm", "-journal" })
            {
                string p = pDb + phu;
                if (!File.Exists(p)) continue;
                try
                {
                    ThaoGoQuyenReadOnly(p);
                    if (new FileInfo(p).Length == 0) File.Delete(p);   // tệp phụ rỗng: không có gì để giữ
                    else File.Move(p, p + hauTo, true);
                }
                catch (Exception ex) { Debug.WriteLine($"[GiuLaiTepPhuMoCoi] {p}: {ex.Message}"); }
            }
        }
        // ===================== THƯ VIỆN SQLITE: NẠP BẢN DỰ PHÒNG TẠI CHỖ =====================
        // Bản chính e_sqlite3.dll nằm cạnh exe (bản publish) hoặc runtimes\win-x64\native (chạy từ bin). Thiếu/hỏng bản chính thì
        // nạp THẲNG bản dự phòng trong kho lõi (không chép, không đổi tên, không cần khởi động lại), chỉ khi tệp đó khớp mã băm
        // SHA-256 do MSBuild ghi vào exe lúc build (AssemblyMetadata "MaBamSqlite", xem .csproj): bản bị tráo/hỏng thì không nạp.
        private const string KHOA_MA_BAM_SQLITE = "MaBamSqlite";
        private static readonly Lazy<string> _maBamSqlite = new(DocMaBamSqlite);
        private static volatile string? _thuVienDuPhongDangDung;   // khác null = lượt chạy này đang dùng bản dự phòng
        [ThreadStatic] private static bool _dangNapThuVien;           // chặn gọi lồng khi NativeLibrary.TryLoad quay lại bộ nạp
        // Bộ nạp được gọi lại cho TỪNG hàm P/Invoke lần đầu dùng. Sau khi bản dự phòng đã nạp và được chép ra cạnh exe, lần gọi sau
        // sẽ tìm thấy tệp mới => nạp THÊM một bản SQLite thứ hai (khác đường dẫn) vào cùng tiến trình, con trỏ của bản này đưa sang
        // bản kia => sập (0xC0000409). Vì vậy giữ handle của lần nạp đầu và luôn trả lại đúng handle đó.
        private static IntPtr _hThuVienSqlite;
        private static readonly object _khoaNapThuVien = new();
        private const string TEN_TAI_NGUYEN_SQLITE_NHUNG = "ThuVienDuPhong.e_sqlite3.dll";   // LogicalName trong .csproj
        private static string DocMaBamSqlite()
        {
            try
            {
                foreach (var a in typeof(Module_KhoiTaoCSDL).Assembly.GetCustomAttributes(typeof(System.Reflection.AssemblyMetadataAttribute), false))
                    if (a is System.Reflection.AssemblyMetadataAttribute m && m.Key == KHOA_MA_BAM_SQLITE && !string.IsNullOrWhiteSpace(m.Value))
                        return m.Value.Trim();
            }
            catch (Exception ex) { Debug.WriteLine("[MaBamSqlite] " + ex.Message); }
            return string.Empty;
        }
        private static bool KhopMaBamSqlite(string path)
        {
            string chuan = _maBamSqlite.Value;
            return chuan.Length > 0 && FileCoDuLieuHopLe(path) &&
                   string.Equals(TinhSHA256(path), chuan, StringComparison.OrdinalIgnoreCase);
        }
        private static string ThuVienDuPhongTrongDatabase() =>
            Path.Combine(AppContext.BaseDirectory, THU_MUC_DATABASE, THU_MUC_CONG_CU, THU_MUC_REPOSITORY, TEN_THU_VIEN_SQLITE);
        private static string ThuVienDuPhongTrongBackup() =>
            Path.Combine(AppContext.BaseDirectory, THU_MUC_BACKUP, THU_MUC_CONG_CU, THU_MUC_REPOSITORY, TEN_THU_VIEN_SQLITE);
        /// <summary>Gọi ĐẦU TIÊN trong Program.Main, trước mọi lần dùng SQLite (kể cả luồng làm nóng).</summary>
        internal static void DangKyNapThuVienDuPhong()
        {
            try
            {
                NativeLibrary.SetDllImportResolver(typeof(SQLitePCL.SQLite3Provider_e_sqlite3).Assembly, NapThuVienSqlite);
            }
            catch (Exception ex) { Debug.WriteLine("[DangKyNapThuVienDuPhong] " + ex.Message); }
        }
        private static IntPtr NapThuVienSqlite(string ten, System.Reflection.Assembly asm, DllImportSearchPath? duongTim)
        {
            if (_dangNapThuVien ||
                !(ten.Equals("e_sqlite3", StringComparison.OrdinalIgnoreCase) || ten.Equals(TEN_THU_VIEN_SQLITE, StringComparison.OrdinalIgnoreCase)))
                return IntPtr.Zero;   // để runtime tự nạp như bình thường
            IntPtr daNap = _hThuVienSqlite;
            if (daNap != IntPtr.Zero) return daNap;
            _dangNapThuVien = true;
            try
            {
                lock (_khoaNapThuVien)
                {
                    if (_hThuVienSqlite != IntPtr.Zero) return _hThuVienSqlite;
                    // 1. Cách nạp bình thường (bản chính): y hệt trước đây, không tính mã băm => không chậm thêm
                    if (NativeLibrary.TryLoad(ten, asm, duongTim, out IntPtr h)) return _hThuVienSqlite = h;
                    // 2. Bản chính thiếu/hỏng: nạp bản dự phòng tại chỗ nếu khớp mã băm
                    foreach (string p in new[] { ThuVienDuPhongTrongDatabase(), ThuVienDuPhongTrongBackup() })
                    {
                        if (KhopMaBamSqlite(p) && NativeLibrary.TryLoad(p, out h))
                        {
                            _thuVienDuPhongDangDung = p;
                            return _hThuVienSqlite = h;
                        }
                    }
                    // 3. Cả 2 kho cũng thiếu/hỏng: ghi bản nhúng trong exe vào kho rồi nạp
                    string? tuBanNhung = GhiThuVienTuBanNhung();
                    if (tuBanNhung != null && NativeLibrary.TryLoad(tuBanNhung, out h))
                    {
                        _thuVienDuPhongDangDung = tuBanNhung;
                        return _hThuVienSqlite = h;
                    }
                }
            }
            catch (Exception ex) { Debug.WriteLine("[NapThuVienSqlite] " + ex.Message); }
            finally { _dangNapThuVien = false; }
            return IntPtr.Zero;
        }
        /// <summary>
        /// Bản cứu cuối: e_sqlite3.dll nhúng trong exe lúc build (.csproj, target NhungSqliteDuPhong). Chỉ ghi khi nội dung nhúng
        /// khớp mã băm, ghi thẳng vào kho Database\CongCuQuanLyCSDL\CoreDatabaseRepository (không tệp tạm, không đổi tên), kiểm
        /// lại mã băm sau khi ghi. Chỉ ghi khi thư mục Database đã có sẵn: exe bị đặt sai chỗ (không có Database) thì không tạo gì.
        /// Trả về đường dẫn tệp đã ghi, hoặc null.
        /// </summary>
        private static string? GhiThuVienTuBanNhung()
        {
            try
            {
                string chuan = _maBamSqlite.Value;
                if (chuan.Length == 0) return null;
                string thuMucDatabase = Path.Combine(AppContext.BaseDirectory, THU_MUC_DATABASE);
                if (!Directory.Exists(thuMucDatabase)) return null;
                byte[] duLieu;
                using (Stream? s = typeof(Module_KhoiTaoCSDL).Assembly.GetManifestResourceStream(TEN_TAI_NGUYEN_SQLITE_NHUNG))
                {
                    if (s == null) return null;
                    using var ms = new MemoryStream();
                    s.CopyTo(ms);
                    duLieu = ms.ToArray();
                }
                if (!string.Equals(Convert.ToHexString(SHA256.HashData(duLieu)), chuan, StringComparison.OrdinalIgnoreCase)) return null;
                string dich = ThuVienDuPhongTrongDatabase();
                Directory.CreateDirectory(Path.GetDirectoryName(dich)!);
                if (File.Exists(dich)) { ThaoGoQuyenReadOnly(dich); File.Delete(dich); }   // bản hỏng (đã không khớp băm ở bước 2)
                File.WriteAllBytes(dich, duLieu);
                if (!KhopMaBamSqlite(dich)) { XoaTepBestEffort(dich); return null; }
                DatReadOnly(dich);
                return dich;
            }
            catch (Exception ex) { Debug.WriteLine("[GhiThuVienTuBanNhung] " + ex.Message); return null; }
        }
        /// <summary>
        /// Lượt này phải chạy bằng bản dự phòng (bản chính cạnh exe thiếu/hỏng) => CHÉP bản dự phòng ra cạnh exe để từ lần khởi động
        /// sau chạy lại bằng bản chính. Lượt hiện tại vẫn chạy tiếp bằng bản dự phòng đã nạp (không cần khởi động lại).
        /// Chỉ chép từ tệp tên thật e_sqlite3.dll đã khớp mã băm, chép thẳng (không tệp tạm, không đổi tên), kiểm lại mã băm sau khi
        /// chép; sai thì xóa. Không ghi được (thiếu quyền, phần mềm diệt virus chặn) thì chỉ ghi nhật ký, phần mềm vẫn chạy.
        /// Môi trường phát triển (bản chính nằm ở runtimes\win-x64\native) không đi vào đây vì bản chính nạp được bình thường.
        /// </summary>
        private static void GhiNhatKyNeuDungThuVienDuPhong()
        {
            try
            {
                // Bảo đảm SQLite đã được nạp (luồng làm nóng có thể chưa chạy tới) rồi mới xem đang dùng bản nào
                using (var cn = new SqliteConnection("Data Source=:memory:")) cn.Open();
                string? p = _thuVienDuPhongDangDung;
                if (p == null) return;
                string dich = Path.Combine(AppContext.BaseDirectory, TEN_THU_VIEN_SQLITE);
                string ketQua;
                try
                {
                    if (KhopMaBamSqlite(dich))
                        ketQua = "Tệp cạnh phần mềm đã đúng mã băm, không chép lại.";
                    else
                    {
                        if (File.Exists(dich)) { ThaoGoQuyenReadOnly(dich); File.Delete(dich); }   // bản hỏng: nạp không được nên không bị giữ
                        File.Copy(p, dich);
                        File.SetAttributes(dich, FileAttributes.Normal);   // bỏ thuộc tính Chỉ đọc kế thừa từ kho dự phòng
                        if (!KhopMaBamSqlite(dich))
                        {
                            XoaTepBestEffort(dich);
                            throw new IOException("Bản vừa chép không khớp mã băm.");
                        }
                        ketQua = $"Đã tự chép lại bản dự phòng ra '{dich}' (đã khớp mã băm). Từ lần khởi động sau phần mềm dùng lại bản chính.";
                    }
                }
                catch (Exception ex)
                {
                    ketQua = $"Không chép lại được ra '{dich}': {ex.Message}. Hãy chép lại bộ cài phần mềm (giữ nguyên thư mục Database); " +
                             "nếu phần mềm diệt virus đã xóa/chặn tệp này, hãy kiểm tra lại cảnh báo của nó.";
                }
                Module_NhatKy.GhiNhatKy(TEN_TAI_KHOAN_HE_THONG, "CẢNH BÁO - Thiếu thư viện " + TEN_THU_VIEN_SQLITE,
                    $"Tệp {TEN_THU_VIEN_SQLITE} cạnh phần mềm bị thiếu hoặc hỏng. Lượt này chạy bằng bản dự phòng đã kiểm mã băm: {p}. " + ketQua);
            }
            catch (Exception ex) { Debug.WriteLine("[GhiNhatKyNeuDungThuVienDuPhong] " + ex.Message); }
        }
        /// <summary>
        /// Giữ 2 bản dự phòng e_sqlite3.dll trong kho lõi luôn khớp mã băm: thiếu/lệch (vd vừa nâng phiên bản SQLite) thì SAO từ
        /// bản đang khớp mã băm (bản chính hoặc bản dự phòng còn lại). Chỉ chép VÀO kho dữ liệu, không bao giờ ra cạnh exe;
        /// chép thẳng bằng File.Copy (không qua tệp tạm rồi đổi tên) và kiểm lại mã băm sau khi chép.
        /// </summary>
        private static void KiemTraThuVienDuPhong(string dirDatabase, string dirBackup, KetQuaTuanTra kq, bool kiemTraToanVen)
        {
            if (_maBamSqlite.Value.Length == 0) return;   // bản build không có mã băm: không đụng tới
            string[] cacBanChinh =
            {
                Path.Combine(AppContext.BaseDirectory, TEN_THU_VIEN_SQLITE),
                Path.Combine(AppContext.BaseDirectory, "runtimes", "win-x64", "native", TEN_THU_VIEN_SQLITE)
            };
            string[] cacBanDuPhong = { Path.Combine(dirDatabase, TEN_THU_VIEN_SQLITE), Path.Combine(dirBackup, TEN_THU_VIEN_SQLITE) };
            // Lúc khởi động (không kiểm toàn vẹn): 2 bản dự phòng còn và cùng cỡ với bản chính => bỏ qua, không băm (khởi động nhanh)
            if (!kiemTraToanVen)
            {
                string? chinh = Array.Find(cacBanChinh, FileCoDuLieuHopLe);
                if (chinh != null)
                {
                    long co = new FileInfo(chinh).Length;
                    if (Array.TrueForAll(cacBanDuPhong, p => FileCoDuLieuHopLe(p) && new FileInfo(p).Length == co)) return;
                }
            }
            string? nguon = null;
            foreach (string p in cacBanChinh.Concat(cacBanDuPhong))
                if (KhopMaBamSqlite(p)) { nguon = p; break; }
            if (nguon == null)
            {
                kq.CanhBao++;
                kq.ChiTiet.Add($"[CẢNH BÁO ĐỎ] Không còn bản {TEN_THU_VIEN_SQLITE} nào khớp mã băm (cả bản chính và 2 bản dự phòng). Hãy chép lại bộ cài.");
                return;
            }
            foreach (string dich in cacBanDuPhong)
            {
                if (string.Equals(dich, nguon, StringComparison.OrdinalIgnoreCase) || KhopMaBamSqlite(dich)) continue;
                try
                {
                    if (File.Exists(dich))
                    {
                        kq.TepHong++;
                        ThaoGoQuyenReadOnly(dich);
                        File.Delete(dich);
                    }
                    File.Copy(nguon, dich);
                    if (!KhopMaBamSqlite(dich))
                    {
                        XoaTepBestEffort(dich);
                        throw new IOException("Bản vừa chép không khớp mã băm.");
                    }
                    DatReadOnly(dich);
                    kq.TepDuocCuu++;
                    kq.ChiTiet.Add($"[KHÔI PHỤC] Bản dự phòng {TEN_THU_VIEN_SQLITE} được sao từ '{nguon}' → '{dich}' (đã khớp mã băm).");
                }
                catch (Exception ex)
                {
                    kq.ChiTiet.Add($"[LỖI KHÔI PHỤC] Không tạo được bản dự phòng '{dich}': {ex.Message}");
                    Debug.WriteLine($"[KiemTraThuVienDuPhong] {dich}: {ex.Message}");
                }
            }
        }
        /// <summary>Nâng cấp 1 lần: tệp dữ liệu tên cũ không đuôi (data1-5) -> tên mới có đuôi thật, tại chỗ trong cùng thư mục.</summary>
        private static void ChuyenTenCuKhoLoi(string thuMuc, string tenVung, KetQuaTuanTra kq)
        {
            foreach (var (cu, moi) in TenCuKhoLoi)
            {
                string pCu = Path.Combine(thuMuc, cu), pMoi = Path.Combine(thuMuc, moi);
                if (!FileCoDuLieuHopLe(pCu) || FileCoDuLieuHopLe(pMoi)) continue;   // đã có bản tên mới: tên cũ bị dọn như tệp lạ
                try
                {
                    ThaoGoQuyenReadOnly(pCu);
                    ThaoGoQuyenReadOnly(pMoi);
                    File.Move(pCu, pMoi, true);
                    DatReadOnly(pMoi);
                    kq.ChiTiet.Add($"[NÂNG CẤP] '{cu}' → '{moi}' tại vùng {tenVung}.");
                }
                catch (Exception ex)
                {
                    kq.ChiTiet.Add($"[LỖI NÂNG CẤP] Không đổi được '{cu}' → '{moi}' tại vùng {tenVung}: {ex.Message}");
                }
            }
        }
        /// <summary>Tên cũ chưa chuyển được sang tên mới (bản tên mới chưa có) => KHÔNG được dọn như tệp lạ, kẻo mất bản xuất xưởng.</summary>
        private static bool LaTenCuChuaChuyen(string thuMuc, string tenTep)
        {
            foreach (var (cu, moi) in TenCuKhoLoi)
                if (cu.Equals(tenTep, StringComparison.OrdinalIgnoreCase))
                    return !FileCoDuLieuHopLe(Path.Combine(thuMuc, moi));
            return false;
        }
        // ===================== ĐỒNG BỘ THƯ MỤC CÔNG CỤ & HƯỚNG DẪN =====================
        private sealed class KetQuaDongBo
        {
            private readonly List<string> _chiTiet = new();
            public int SoLoi { get; private set; }
            public IReadOnlyList<string> ChiTiet => _chiTiet;
            public void Loi(string message)
            {
                SoLoi++;
                if (_chiTiet.Count < MAX_LOI_GHI_NHAT_KY) _chiTiet.Add(message);
                Debug.WriteLine(message);
            }
            public void DatLai()
            {
                SoLoi = 0;
                _chiTiet.Clear();
            }
        }
        private static void DongBoThuMucHeThong(string srcDir, string dbDir)
        {
            var kq = new KetQuaDongBo();
            // 1 lượt đồng bộ 2 chiều là đủ để hội tụ; chỉ lặp lại (tự chữa) khi còn lỗi — bản gốc luôn chạy đủ 3 lượt duyệt toàn bộ cây thư mục
            for (int luot = 1; luot <= SO_LUOT_DONG_BO_TOI_DA; luot++)
            {
                kq.DatLai();
                foreach (string folder in ThuMucDongBo)
                {
                    string a = Path.Combine(srcDir, folder);
                    string b = Path.Combine(dbDir, folder);
                    try
                    {
                        Directory.CreateDirectory(a);
                        Directory.CreateDirectory(b);
                    }
                    catch (Exception ex)
                    {
                        kq.Loi($"[ERROR DIR] {folder} | {ex.Message}");
                        continue;
                    }
                    // Một bên là liên kết ra ngoài phần mềm: không chép tệp lạ vào, không ghi đè tệp bên đó
                    if (DiQuaLienKet(a, AppContext.BaseDirectory) || DiQuaLienKet(b, AppContext.BaseDirectory)) continue;
                    SyncFolder(a, b, kq);
                    SyncFolder(b, a, kq);
                }
                if (kq.SoLoi == 0) break;
            }
            // Kiểm tra cấu trúc: cả 2 vùng đều không có thư mục lõi là bất thường nghiêm trọng
            bool coThuMucLoi = false;
            foreach (string folder in ThuMucDongBo)
            {
                if (Directory.Exists(Path.Combine(srcDir, folder)) || Directory.Exists(Path.Combine(dbDir, folder)))
                    coThuMucLoi = true;
            }
            if (!coThuMucLoi)
                kq.Loi("[CRITICAL WARNING] CẢ 2 VÙNG DATABASE VÀ BACKUP KHÔNG TỒN TẠI THƯ MỤC CORE (CongCuQuanLyCSDL / HuongDanSuDung)");
            // Nhật ký bản gốc chỉ nằm trong RAM rồi bị bỏ; nay nếu còn lỗi thì ghi 1 dòng tóm tắt để chẩn đoán tại hiện trường
            if (kq.SoLoi > 0)
            {
                try
                {
                    Module_NhatKy.GhiNhatKy(TEN_TAI_KHOAN_HE_THONG, "Đồng bộ thư mục hệ thống (Tự động)",
                        $"Còn {kq.SoLoi} lỗi sau {SO_LUOT_DONG_BO_TOI_DA} lượt thử.\r\n" + string.Join("\r\n", kq.ChiTiet));
                }
                catch { }
            }
        }
        private static bool LaTepTamDongBo(string name) =>
            name.EndsWith(HAU_TO_TAM, StringComparison.OrdinalIgnoreCase) ||
            name.EndsWith(HAU_TO_SYNCBAK, StringComparison.OrdinalIgnoreCase);
        /// <summary>
        /// Quy tắc "bản mới hơn thắng". Bản gốc có thêm điều kiện "khác kích thước thì chép" KHÔNG xét thời gian,
        /// khiến bản CŨ ở chiều A→B ghi đè bản MỚI ở B. Nay: khác kích thước chỉ có giá trị khi thời gian xấp xỉ bằng nhau.
        /// </summary>
        private static bool CanSaoChep(FileInfo nguon, FileInfo dich)
        {
            if (!dich.Exists) return true;
            if (nguon.Length == 0 && dich.Length > 0) return false;   // không bao giờ ghi đè bản có dữ liệu bằng bản rỗng
            if (dich.Length == 0 && nguon.Length > 0) return true;    // tệp đích rỗng/cụt luôn được thay
            TimeSpan chenhLech = nguon.LastWriteTimeUtc - dich.LastWriteTimeUtc;
            if (chenhLech > DungSaiThoiGian) return true;             // nguồn mới hơn
            if (chenhLech < -DungSaiThoiGian) return false;           // đích mới hơn: giữ nguyên
            return nguon.Length != dich.Length;                       // cùng thời điểm nhưng khác dung lượng
        }
        private static void SyncFolder(string src, string dst, KetQuaDongBo kq)
        {
            try
            {
                if (!Directory.Exists(src)) return;
                Directory.CreateDirectory(dst);
                foreach (string file in Directory.EnumerateFiles(src))
                {
                    string name = Path.GetFileName(file);
                    // Không đồng bộ tệp tạm/rác còn sót (bản gốc từng chép cả .tmp/.syncbak sang vùng kia)
                    if (LaTepTamDongBo(name)) continue;
                    string target = Path.Combine(dst, name);
                    try
                    {
                        if (CanSaoChep(new FileInfo(file), new FileInfo(target)))
                            SaoChepAnToan(file, target, true);   // ghi nguyên tử; đã bỏ bước .syncbak thừa (Move đã thay thế nguyên tử)
                    }
                    catch (Exception ex)
                    {
                        kq.Loi($"[ERROR FILE] {file} | {ex.Message}");
                    }
                }
                foreach (string dir in Directory.EnumerateDirectories(src))
                {
                    string name = Path.GetFileName(dir);
                    // Kho lõi do TuanTraVaPhucHoiCoreRepository quản lý riêng
                    if (DONG_BO_BO_QUA_CORE_REPOSITORY &&
                        name.Equals(THU_MUC_REPOSITORY, StringComparison.OrdinalIgnoreCase))
                        continue;
                    // Chống vòng lặp vô hạn do junction/symlink
                    try
                    {
                        if ((File.GetAttributes(dir) & FileAttributes.ReparsePoint) != 0) continue;
                    }
                    catch { continue; }
                    SyncFolder(dir, Path.Combine(dst, name), kq);
                }
            }
            catch (Exception ex)
            {
                kq.Loi($"[ERROR DIR] {src} | {ex.Message}");
            }
        }
        // ===================== DỌN RÁC =====================
        /// <summary>
        /// Làm sạch thư mục: chỉ giữ các tệp thuộc họ CSDL SQLite (.db, .sqlite và tệp phụ -wal/-shm/-journal).
        /// Mọi tệp khác bị xóa. Chỉ chạy ở môi trường triển khai và chỉ với thư mục nằm trong vùng của phần mềm.
        /// </summary>
        public static void donRacThuMucBaoVe(string folderPath)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(folderPath) || !Directory.Exists(folderPath))
                    return;
                // Trước đây hàm này KHÔNG có chốt chặn môi trường phát triển và đường dẫn như các hàm dọn dẹp khác
                if (LaMoiTruongPhatTrien() || !LaThuMucAnToanDeDon(folderPath))
                {
                    Debug.WriteLine($"[donRacThuMucBaoVe] Bỏ qua (môi trường phát triển hoặc ngoài vùng an toàn): {folderPath}");
                    return;
                }
                foreach (string filePath in Directory.EnumerateFiles(folderPath, "*", SearchOption.TopDirectoryOnly).ToArray())
                {
                    var fi = new FileInfo(filePath);
                    bool isDbFile = fi.Extension.Equals(".db", StringComparison.OrdinalIgnoreCase) ||
                                    fi.Extension.Equals(".sqlite", StringComparison.OrdinalIgnoreCase) ||
                                    LaTepPhuSQLite(fi.Extension);   // thêm -journal: xóa khi đang ghi sẽ hỏng CSDL
                    if (isDbFile) continue;
                    if (fi.Name.Equals(Module_HeThong.TEN_TEP_BIEU_TUONG_THU_MUC, StringComparison.OrdinalIgnoreCase)) continue;
                    try
                    {
                        fi.Attributes = FileAttributes.Normal;
                        fi.Delete();
                        Debug.WriteLine($"[ĐÃ XÓA TỆP RÁC]: {fi.Name}");
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine($"[LỖI XÓA TỆP RÁC {fi.Name}]: {ex.Message}");
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[LỖI QUÉT THƯ MỤC DỌN RÁC]: {ex.Message}");
            }
        }
        public static void ChinhSachLamSach()
        {
            lock (_khoaBaoTri)
            {
                try
                {
                    string baseDir = ChuanHoaDuongDan(AppContext.BaseDirectory);
                    // 1. Database Backup
                    DonDepVungQuanLy(Path.Combine(baseDir, THU_MUC_BACKUP), AllowFilesBackup, AllowDirsBackup, false, false);
                    // 2. Database
                    string dir2 = Path.GetFullPath(string.IsNullOrWhiteSpace(Module_DanduongGPS.ThuMucCoSoDuLieu)
                        ? Path.Combine(baseDir, THU_MUC_DATABASE)
                        : Module_DanduongGPS.ThuMucCoSoDuLieu);
                    DonDepVungQuanLy(dir2, AllowFilesDatabase, AllowDirsDatabase, false, true);
                    // 3. Database\Bansaoluu — suy ra từ thư mục dữ liệu thực (bản gốc cố định baseDir\Database nên lệch khi ThuMucCoSoDuLieu khác)
                    DonDepVungQuanLy(Path.Combine(dir2, THU_MUC_BAN_SAO_LUU), AllowFilesBanSaoLuu, null, true, false);
                    // 4. Lịch sử thi đua (chỉ giữ họ *.db)
                    donRacThuMucBaoVe(Module_DanduongGPS.ThuMucLichSuThiDua);
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"[ChinhSachLamSach] {ex.Message}");
                }
            }
        }
        private static void DonDepVungQuanLy(string dirPath, HashSet<string>? allowedFiles, HashSet<string>? allowedDirs, bool deleteSubDirs, bool isSQLiteZone)
        {
            // Chặn hủy diệt file khi đang lập trình/test code
            if (LaMoiTruongPhatTrien() || string.IsNullOrWhiteSpace(dirPath))
                return;
            string currentDir;
            try
            {
                currentDir = ChuanHoaDuongDan(dirPath);
            }
            catch
            {
                return; // ký tự đường dẫn không hợp lệ
            }
            // Chốt chặn: chỉ dọn trong vùng của phần mềm, không bao giờ gốc ổ đĩa
            if (!LaThuMucAnToanDeDon(currentDir))
            {
                Debug.WriteLine($"[DonDepVungQuanLy] Từ chối dọn thư mục ngoài vùng an toàn: {currentDir}");
                return;
            }
            if (!Directory.Exists(currentDir))
            {
                try { Directory.CreateDirectory(currentDir); } catch { return; }
            }
            var chiTiet = new List<string>();
            int fCount = 0, dCount = 0;
            string tenTaiKhoan = Module_TaiKhoan.TenTaiKhoan_RAM;
            bool laVungBanSaoLuu = currentDir.Contains(THU_MUC_BAN_SAO_LUU, StringComparison.OrdinalIgnoreCase);
            // XỬ LÝ TỆP
            try
            {
                foreach (string file in Directory.GetFiles(currentDir))
                {
                    var fi = new FileInfo(file);
                    if (fi.Name.Equals(TEN_NHAT_KY_LAM_SACH, StringComparison.OrdinalIgnoreCase)) continue;
                    // SQLite zone: giữ WAL / SHM / rollback journal (thêm -journal: chế độ journal mặc định của SQLite)
                    if (isSQLiteZone && LaTepPhuSQLite(fi.Extension)) continue;
                    // Tệp CSDL hỏng do phần mềm đổi tên giữ lại để cứu dữ liệu: không được dọn
                    if (isSQLiteZone && LaTepHongGiuLai(fi.Name)) continue;
                    // Backup zone
                    if (laVungBanSaoLuu && LaTepBanSaoLuuHopLe(fi))   // Backup_*.bak (mới) và Backup_*.pmtd (đời cũ)
                        continue;
                    // Danh sách trắng (O(1))
                    if (allowedFiles != null && allowedFiles.Contains(fi.Name)) continue;
                    long kichThuoc = fi.Length;
                    try
                    {
                        fi.Attributes = FileAttributes.Normal;
                        fi.Delete();
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine($"[DonDepVungQuanLy] Không thể xóa '{fi.Name}': {ex.Message}");
                        continue;
                    }
                    fi.Refresh();
                    if (!fi.Exists)
                    {
                        fCount++;
                        chiTiet.Add($"[TỆP] {fi.Name} | Dung lượng: {FormatSize(kichThuoc)} | Thư mục: {currentDir}");
                        Module_NhatKy.GhiNhatKy(
                            taiKhoan: tenTaiKhoan,
                            hanhDong: "Xóa file hệ thống (Auto Clean)",
                            ghiChu: $"=== Thông tin xóa file ==={Environment.NewLine}" +
                                   $"Thư mục xử lý  : {currentDir}{Environment.NewLine}" +
                                   $"Tên tệp        : {fi.Name}{Environment.NewLine}" +
                                   $"Dung lượng     : {FormatSize(kichThuoc)}{Environment.NewLine}" +
                                   $"Loại hành động : Xóa tự động do hệ thống phát hiện file không hợp lệ{Environment.NewLine}" +
                                   $"Thời gian      : {DateTime.Now:dd-MM-yyyy HH:mm:ss}"
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[Lỗi quét file]: {ex.Message}");
            }
            // XỬ LÝ THƯ MỤC
            try
            {
                foreach (string dir in Directory.GetDirectories(currentDir))
                {
                    var di = new DirectoryInfo(dir);
                    if (deleteSubDirs || allowedDirs == null || !allowedDirs.Contains(di.Name))
                    {
                        try
                        {
                            // Junction/symlink: chỉ gỡ chính liên kết, không đụng vào nội dung thư mục đích
                            bool laLienKet = (di.Attributes & FileAttributes.ReparsePoint) != 0;
                            long folderSize = laLienKet ? 0 : GetDirSize(di);
                            if (!laLienKet) RemoveReadOnlyRecursive(di.FullName);
                            di.Delete(!laLienKet);
                            di.Refresh();
                            if (!di.Exists)
                            {
                                dCount++;
                                chiTiet.Add($"[Đã xóa Thư mục]: {di.Name}");
                                Module_NhatKy.GhiNhatKy(
                                    taiKhoan: tenTaiKhoan,
                                    hanhDong: "Xóa thư mục hệ thống (Auto Clean)",
                                    ghiChu: $"Thông tin xóa thư mục {Environment.NewLine}" +
                                           $"Thư mục cha   : {currentDir}{Environment.NewLine}" +
                                           $"Tên thư mục   : {di.Name}{Environment.NewLine}" +
                                           $"Dung lượng    : {FormatSize(folderSize)}{Environment.NewLine}" +
                                           $"Loại thao tác : Xóa toàn bộ thư mục không hợp lệ{Environment.NewLine}" +
                                           $"Thời gian     : {DateTime.Now:dd-MM-yyyy HH:mm:ss}"
                                );
                            }
                        }
                        catch { chiTiet.Add($"[Lỗi Thư mục]: {di.Name}"); }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[Lỗi quét thư mục]: {ex.Message}");
            }
            // Báo cáo tổng hợp nếu có biến động
            if (fCount > 0 || dCount > 0)
            {
                try
                {
                    GhiDeNhatKy(Path.Combine(currentDir, TEN_NHAT_KY_LAM_SACH), TaoNoiDungBaoCao(fCount, dCount, 0, chiTiet));
                }
                catch { /* bỏ qua lỗi ghi nhật ký cục bộ nếu thư mục bị khóa */ }
            }
        }
        // ===================== TƯỜNG LỬA BẢO VỆ HỆ THỐNG =====================
        // Thư mục chứa phần mềm CHỈ ĐƯỢC KIỂM TRA, KHÔNG XÓA: người dùng lỡ cắt tệp .exe sang Desktop, Downloads... thì việc
        // dọn "tệp lạ" ở đó sẽ hủy dữ liệu cá nhân. Có mục lạ => Program.Main hiện cảnh báo và không cho phần mềm chạy.
        // (Việc dọn tệp lạ bên trong "Database" và "Database Backup" vẫn do ChinhSachLamSach đảm nhiệm.)
        // DANH SÁCH TRẮNG: khi nâng phiên bản .NET hoặc đổi cách publish/đóng gói (thêm tệp ở thư mục gốc)
        // PHẢI cập nhật các danh sách dưới đây, nếu không phần mềm sẽ từ chối khởi động.
        private static readonly HashSet<string> ThuMucGocHopLe = new(StringComparer.OrdinalIgnoreCase)
        {
            THU_MUC_DATABASE, THU_MUC_BACKUP,
            // Thư mục của bản cũ: vị trí tệp khóa cũ, nơi lưu sao lưu tự động cũ, kho dự phòng cũ
            Module_TepKhoa.TEN_THU_MUC, "CSDL_Backups", THU_MUC_WINDOW_CU,
            // Thư mục tạm của ServiceData (khôi phục từ bản sao lưu / khôi phục dữ liệu gốc). Bình thường dịch vụ tự xóa và dọn lại
            // ở lần khôi phục sau; còn sót (antivirus giữ tệp, mất điện) thì không được chặn phần mềm khởi động sau khi khôi phục.
            THU_MUC_DATABASE + "_Temp", THU_MUC_DATABASE + "_TempGoc"
        };
        private static readonly HashSet<string> TepGocHopLe = new(StringComparer.OrdinalIgnoreCase)
        {
            // *_cor3.dll + PhanMemThiDua2026.dll.config: tệp của bản publish .NET 8 cũ. Bản .NET 10 không sinh ra, nhưng máy nâng cấp
            // từ bản cũ còn giữ => vẫn phải nằm trong danh sách trắng để không bị coi là tệp lạ (chặn khởi động).
            "D3DCompiler_47_cor3.dll", "e_sqlite3.dll", "PenImc_cor3.dll", "PhanMemThiDua2026.dll.config",
            "PhanMemThiDua2026.exe", "PresentationNative_cor3.dll", "ServiceData.exe",
            // 2 dịch vụ cũ (đã gộp thành ServiceData.exe): còn nằm lại sau khi cập nhật thì không bị coi là tệp lạ
            "ServiceBackup.exe", "ServiceRestore.exe", "Uninstall_PhanMemThiDua2026.exe", "vcruntime140_cor3.dll",
            "wpfgfx_cor3.dll", TEN_NHAT_KY_LAM_SACH, Module_HeThong.TEN_TEP_BIEU_TUONG_THU_MUC,
            // Công cụ cấp khóa người cấp đặt cạnh phần mềm
            Module_DinhDangKhoa.TEN_EXE_CAP_KEY,
            // Biểu tượng lối tắt do bộ cài đặt chép kèm
            "icon.ico",
            // Tệp gỡ lỗi đi kèm bản publish
            "PhanMemThiDua2026.pdb", "ServiceData.pdb", "ServiceBackup.pdb", "ServiceRestore.pdb", "Uninstall_PhanMemThiDua2026.pdb",
            // Nhật ký lỗi do chính phần mềm ghi cạnh tệp .exe
            "LoiHeThong.txt", "giaodien-form57.log"
        };
        // Tệp khóa và tệp yêu cầu cấp khóa: người dùng có thể chép vào đây để chọn ở cửa sổ cấp khóa
        private static readonly string[] DuoiTepGocHopLe =
            { Path.GetExtension(Module_DinhDangKhoa.TEN_TEP_KHOA), Module_DinhDangKhoa.DUOI_TEP_DE_NGHI };
        private static bool LaTepGocHopLe(string ten)
        {
            if (TepGocHopLe.Contains(ten)) return true;
            string duoi = Path.GetExtension(ten);
            if (DuoiTepGocHopLe.Contains(duoi, StringComparer.OrdinalIgnoreCase)) return true;
            // Trình gỡ do bộ cài đặt (Inno Setup) tạo: unins000.exe / .dat / .msg
            if (ten.StartsWith("unins0", StringComparison.OrdinalIgnoreCase) &&
                (duoi.Equals(".exe", StringComparison.OrdinalIgnoreCase) || duoi.Equals(".dat", StringComparison.OrdinalIgnoreCase) ||
                 duoi.Equals(".msg", StringComparison.OrdinalIgnoreCase)))
                return true;
            // Tệp tạm còn sót khi khôi phục thư viện bị ngắt giữa chừng (vd "e_sqlite3.dll.tmp")
            return duoi.Equals(HAU_TO_TAM, StringComparison.OrdinalIgnoreCase) &&
                   TepGocHopLe.Contains(Path.GetFileNameWithoutExtension(ten));
        }
        /// <summary>
        /// Liệt kê tệp/thư mục KHÔNG thuộc phần mềm nằm cùng thư mục với tệp .exe (rỗng = hợp lệ). Chỉ đọc, không ghi/xóa gì.
        /// Bỏ qua mục vừa Ẩn vừa Hệ thống (Thumbs.db...): người dùng không nhìn thấy nên không thể tự di chuyển.
        /// Môi trường phát triển (bin\Debug, bin\Release) và lỗi không đọc được thư mục: coi là hợp lệ.
        /// </summary>
        public static List<string> TimMucLaTrongThuMucPhanMem()
        {
            var ketQua = new List<string>();
            if (LaMoiTruongPhatTrien()) return ketQua;
            const FileAttributes anHeThong = FileAttributes.Hidden | FileAttributes.System;
            try
            {
                var goc = new DirectoryInfo(AppContext.BaseDirectory);
                foreach (DirectoryInfo d in goc.EnumerateDirectories())
                {
                    if (ThuMucGocHopLe.Contains(d.Name) || (d.Attributes & anHeThong) == anHeThong) continue;
                    ketQua.Add($"[Thư mục] {d.Name}");
                }
                foreach (FileInfo f in goc.EnumerateFiles())
                {
                    if (LaTepGocHopLe(f.Name) || (f.Attributes & anHeThong) == anHeThong) continue;
                    ketQua.Add($"[Tệp] {f.Name}");
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[TimMucLaTrongThuMucPhanMem] {ex.Message}");
            }
            return ketQua;
        }
        // ===================== BÁO CÁO / NHẬT KÝ =====================
        private static string TaoNoiDungBaoCao(int files, int dirs, int errs, List<string> chiTiet)
        {
            string tenTaiKhoan = string.IsNullOrWhiteSpace(Module_TaiKhoan.TenTaiKhoan_RAM) ? "System (Quyền cao nhất)" : Module_TaiKhoan.TenTaiKhoan_RAM;
            DateTime bayGio = DateTime.Now;   // lấy 1 lần: ngày và giờ không lệch nhau khi qua nửa đêm
            var sb = new StringBuilder(1024);
            sb.AppendLine();
            sb.AppendLine("[BÁO CÁO DỌN DẸP HỆ THỐNG - PHẦN MỀM THI ĐUA 2026]");
            sb.AppendLine("-------------------------------------------------------------");
            sb.AppendLine($"Tên phần mềm        : PhanMemThiDua2026");
            sb.AppendLine($"Phiên bản           : {Module_PhienBan.SoftwareVersion}");
            sb.AppendLine($"Cập nhật ngày       : {Module_PhienBan.NgayThangNamHeThong}");
            sb.AppendLine($"Người phát triển    : {Module_PhienBan.NguoiPhatTrienPhanMem}");
            sb.AppendLine($"Tên tài khoản       : {tenTaiKhoan}");
            sb.AppendLine($"Máy tính            : {Environment.MachineName}");
            sb.AppendLine($"Thời gian thực hiện : ngày {bayGio:dd/MM/yyyy}, giờ {bayGio:HH:mm:ss}");
            sb.AppendLine($"Người thực hiện     : System (Quyền cao nhất)");
            sb.AppendLine($"Trạng thái          : Đã dọn dẹp và tối ưu thành công");
            sb.AppendLine("-------------------------------------------------------------");
            if (files > 0 || dirs > 0 || errs > 0)
            {
                sb.AppendLine("KẾT QUẢ TỔNG HỢP:");
                sb.AppendLine($"- Tệp tin đã xóa   : {files:D2}");
                sb.AppendLine($"- Thư mục đã xóa   : {dirs:D2}");
                sb.AppendLine($"- Lỗi phát sinh    : {errs:D2}");
                sb.AppendLine($"- Lý do            : Đây là thư mục thuộc quyền quản lý");
                sb.AppendLine($"                     và bảo vệ của phần mềm");
                sb.AppendLine($"                     PhanMemThiDua2026.");
                sb.AppendLine($"                     Hệ thống đã tự động loại bỏ");
                sb.AppendLine($"                     các tệp/thư mục không liên quan.");
            }
            else
            {
                sb.AppendLine("KẾT QUẢ TỔNG HỢP:");
                sb.AppendLine("Hệ thống ổn định, không phát hiện");
                sb.AppendLine("tệp hoặc thư mục bất thường.");
            }
            sb.AppendLine("-------------------------------------------------------------");
            sb.AppendLine("CHI TIẾT THỰC HIỆN:");
            foreach (string item in chiTiet) sb.AppendLine(item);
            sb.AppendLine("-------------------------------------------------------------");
            sb.AppendLine("Ghi chú: Đây là hoạt động dọn dẹp và bảo trì tệp dữ liệu");
            sb.AppendLine("nội bộ do Phần mềm Thi đua 2026 tự động thực hiện độc lập.");
            sb.AppendLine("Quy trình này diễn ra an toàn, hoàn toàn giới hạn trong phạm");
            sb.AppendLine("vi thư mục ứng dụng và không can thiệp hay tác động đến hệ");
            sb.AppendLine("thống hệ điều hành của máy tính.");
            sb.AppendLine("-------------------------------------------------------------");
            return sb.ToString();
        }
        private static long GetDirSize(DirectoryInfo d)
        {
            long size = 0;
            try
            {
                foreach (FileInfo fi in d.GetFiles()) size += fi.Length;
                foreach (DirectoryInfo di in d.GetDirectories())
                {
                    if ((di.Attributes & FileAttributes.ReparsePoint) != 0) continue;
                    size += GetDirSize(di);
                }
            }
            catch (Exception ex) { Debug.WriteLine(ex.Message); }
            return size;
        }
        private static string FormatSize(long bytes)
        {
            if (bytes < 1024) return $"{bytes} B";
            if (bytes < 1024 * 1024) return $"{(bytes / 1024.0):F1} KB";
            if (bytes < 1024L * 1024 * 1024) return $"{(bytes / (1024.0 * 1024.0)):F1} MB";
            return $"{(bytes / (1024.0 * 1024.0 * 1024.0)):F1} GB";
        }
        private static void GhiDeNhatKy(string logPath, string logContent)
        {
            for (int i = 0; i < 3; i++)
            {
                try
                {
                    string? dir = Path.GetDirectoryName(logPath);
                    if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);
                    if (File.Exists(logPath)) File.SetAttributes(logPath, FileAttributes.Normal);
                    File.WriteAllText(logPath, logContent, Encoding.UTF8);
                    return;
                }
                catch (Exception ex)
                {
                    if (i == 2) Debug.WriteLine($"[GhiDeNhatKy] Không thể ghi log '{logPath}' sau 3 lần thử: {ex.Message}");
                    else Thread.Sleep(200);   // không ngủ thừa sau lần thử cuối
                }
            }
        }
        private static void RemoveReadOnlyRecursive(string folder)
        {
            try
            {
                // Không đi xuyên junction/symlink: tránh đổi thuộc tính tệp nằm ngoài vùng của phần mềm
                var khongTheoLienKet = new EnumerationOptions { RecurseSubdirectories = true, AttributesToSkip = FileAttributes.ReparsePoint };
                foreach (string file in Directory.EnumerateFiles(folder, "*", khongTheoLienKet))
                {
                    try { File.SetAttributes(file, FileAttributes.Normal); } catch { }
                }
                foreach (string dir in Directory.EnumerateDirectories(folder, "*", khongTheoLienKet))
                {
                    try { new DirectoryInfo(dir).Attributes = FileAttributes.Normal; } catch { }
                }
                new DirectoryInfo(folder).Attributes = FileAttributes.Normal;
            }
            catch { }
        }
        // ===================== QUẢN LÝ COMBOBOX CÂU HỎI BẢO MẬT =====================
        public static readonly string[] DanhSachCauHoiNhom1 = {
            "Họ và tên của bạn?", "Bạn sinh ra ở Tỉnh/Thành phố nào?", "Món ăn yêu thích nhất của bạn là gì?",
            "Tên trường THPT của bạn?", "Tên thú cưng bạn yêu thích?", "Tên cô người bạn yêu đầu tiên?",
            "Tên bộ phim mà bạn yêu thích nhất?", "Công việc đầu tiên bạn làm để kiếm ra tiền?",
            "Nghề nghiệp mơ ước của bạn khi còn nhỏ là gì?", "Bạn đã từng đi du lịch nước ngoài chưa?"
        };
        public static readonly string[] DanhSachCauHoiNhom2 = {
            "Tên con vật yêu thích của bạn?", "Giới tính của bạn là Nam hay nữ?", "Bạn vào CAND ngày tháng năm nào?",
            "Món quà sinh nhật đầu tiên bạn nhận được là gì?", "Bạn có thích chơi game không?",
            "Bạn thích đội bóng hoặc câu lạc bộ thể thao nào?", "Bài hát mà bạn nghe đi nghe lại nhiều nhất thời học sinh là gì?",
            "Bạn biết bơi lội không?", "Tên con mèo của bạn là gì?", "Bạn có biết ngôn ngữ lập trình Visual Basic không?",
            "Bạn có biết ngôn ngữ lập trình JavaScript không?"
        };
        /// <summary>Cấu hình của 1 nhóm ô chọn (lưu trong Tag): danh sách câu hỏi gốc + các ô cùng nhóm. Dùng chung cho ComboBox và KryptonComboBox.</summary>
        private sealed class NhomCauHoi
        {
            public NhomCauHoi(string[] danhSachGoc, Control?[] cacO)
            {
                DanhSachGoc = danhSachGoc;
                CacO = cacO;
            }
            public string[] DanhSachGoc { get; }
            public Control?[] CacO { get; }
        }
        // KryptonComboBox KHÔNG kế thừa System.Windows.Forms.ComboBox: bản gốc kiểm tra "sender is ComboBox" và Tag kiểu
        // Tuple<string[], ComboBox[]> nên với KryptonComboBox chức năng "ẩn câu hỏi đã chọn" không bao giờ hoạt động.
        private static IList? LayItems(Control c) => c switch
        {
            ComboBox cb => cb.Items,
            Krypton.Toolkit.KryptonComboBox k => k.Items,
            _ => null
        };
        private static object? LayMucDangChon(Control c) => c switch
        {
            ComboBox cb => cb.SelectedItem,
            Krypton.Toolkit.KryptonComboBox k => k.SelectedItem,
            _ => null
        };
        private static void BatDauCapNhat(Control c)
        {
            if (c is ComboBox cb) cb.BeginUpdate();
            else if (c is Krypton.Toolkit.KryptonComboBox k) k.BeginUpdate();
        }
        private static void KetThucCapNhat(Control c)
        {
            if (c is ComboBox cb) cb.EndUpdate();
            else if (c is Krypton.Toolkit.KryptonComboBox k) k.EndUpdate();
        }
        private static void DatChuaChon(Control c)
        {
            if (c is ComboBox cb) cb.SelectedIndex = -1;
            else if (c is Krypton.Toolkit.KryptonComboBox k) k.SelectedIndex = -1;
        }
        private static void DangKySuKien(Control c, bool dangKy)
        {
            switch (c)
            {
                case ComboBox cb:
                    if (dangKy) cb.SelectedIndexChanged += ComboBox_SelectedIndexChanged;
                    else cb.SelectedIndexChanged -= ComboBox_SelectedIndexChanged;
                    break;
                case Krypton.Toolkit.KryptonComboBox k:
                    if (dangKy) k.SelectedIndexChanged += ComboBox_SelectedIndexChanged;
                    else k.SelectedIndexChanged -= ComboBox_SelectedIndexChanged;
                    break;
            }
        }
        private static void ComboBox_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (sender is not Control changed || changed.Tag is not NhomCauHoi nhom) return;
            if (!changed.ContainsFocus) return;   // chống kích hoạt lặp vòng lặp khi code tự đổi lựa chọn
            CapNhatDanhSachHienThi(nhom);
        }
        private static void CapNhatDanhSachHienThi(NhomCauHoi nhom)
        {
            var daChon = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var c in nhom.CacO)
            {
                if (c != null && LayMucDangChon(c) != null && !string.IsNullOrWhiteSpace(c.Text))
                    daChon.Add(c.Text);
            }
            foreach (var c in nhom.CacO)
            {
                if (c == null) continue;
                var items = LayItems(c);
                if (items == null) continue;
                DangKySuKien(c, false);
                try
                {
                    string hienTai = c.Text;
                    BatDauCapNhat(c);
                    try
                    {
                        items.Clear();
                        foreach (string cauHoi in nhom.DanhSachGoc)
                        {
                            if (!daChon.Contains(cauHoi) || cauHoi.Equals(hienTai, StringComparison.OrdinalIgnoreCase))
                                items.Add(cauHoi);
                        }
                        if (!string.IsNullOrEmpty(hienTai)) c.Text = hienTai;
                    }
                    finally
                    {
                        KetThucCapNhat(c);
                    }
                }
                finally
                {
                    DangKySuKien(c, true);   // luôn gắn lại sự kiện, kể cả khi có lỗi (bản gốc để mất sự kiện nếu ném ngoại lệ)
                }
            }
        }
        private static void NapDuLieuCore(string[]? danhSachCauHoi, Control?[]? cacO)
        {
            if (cacO == null || cacO.Length == 0 || danhSachCauHoi == null) return;
            var nhom = new NhomCauHoi(danhSachCauHoi, cacO);
            foreach (var c in cacO)
            {
                if (c == null) continue;
                var items = LayItems(c);
                if (items == null) continue;
                DangKySuKien(c, false);
                BatDauCapNhat(c);
                try
                {
                    items.Clear();
                    foreach (string cauHoi in danhSachCauHoi) items.Add(cauHoi);
                    DatChuaChon(c);
                }
                finally
                {
                    KetThucCapNhat(c);
                }
                c.Tag = nhom;
                DangKySuKien(c, true);
            }
        }
        // 1. Dành cho ComboBox truyền thống (WinForms mặc định)
        public static void NapDuLieuCauHoiBaoMat(string[] danhSachCauHoi, params ComboBox[] comboBoxes) =>
            NapDuLieuCore(danhSachCauHoi, comboBoxes);
        // ===================== TUẦN TRA & KHÔI PHỤC CHÉO CORE REPOSITORY =====================
        private sealed class KetQuaTuanTra
        {
            public int TepBiXoa;
            public int TepDuocCuu;
            public int TepHong;      // tệp tồn tại nhưng 0 byte (bản gốc khai báo biến này nhưng không bao giờ tăng → luôn báo 0)
            public int CanhBao;
            public readonly List<string> ChiTiet = new();
        }
        public static void TuanTraVaPhucHoiCoreRepository(bool kiemTraToanVen = true)
        {
            lock (_khoaBaoTri)
            {
                try
                {
                    string baseDir = AppContext.BaseDirectory;
                    // 2 vùng chứa repository
                    string dirDatabase = Path.Combine(
                        Module_DanduongGPS.ThuMucCoSoDuLieu,
                        THU_MUC_CONG_CU,
                        THU_MUC_REPOSITORY);
                    string dirBackup = Path.Combine(
                        baseDir,
                        THU_MUC_BACKUP,
                        THU_MUC_CONG_CU,
                        THU_MUC_REPOSITORY);
                    Directory.CreateDirectory(dirDatabase);
                    Directory.CreateDirectory(dirBackup);
                    var kq = new KetQuaTuanTra();
                    // BƯỚC 0: Nâng cấp tên cũ không đuôi (data1-5) sang tên thật - PHẢI trước bước dọn tệp lạ
                    ChuyenTenCuKhoLoi(dirDatabase, "Database Gốc", kq);
                    ChuyenTenCuKhoLoi(dirBackup, "Database Backup", kq);
                    // BƯỚC 1: Tiêu diệt tệp lạ
                    TieuDietTepLa(dirDatabase, "Database Gốc", kq);
                    TieuDietTepLa(dirBackup, "Database Backup", kq);
                    // BƯỚC 2: Thư viện SQLite dự phòng: chuẩn là mã băm ghi lúc build (không dùng luật "lệch thì không ghi đè" của tệp dữ liệu)
                    KiemTraThuVienDuPhong(dirDatabase, dirBackup, kq, kiemTraToanVen);
                    // BƯỚC 3: Khôi phục chéo + kiểm tra toàn vẹn (nếu được yêu cầu) cho các tệp dữ liệu
                    foreach (string fileName in DanhSachDataTheoThuTu)
                    {
                        if (fileName.Equals(TEN_THU_VIEN_SQLITE, StringComparison.OrdinalIgnoreCase)) continue;
                        KiemTraMotTep(
                            fileName,
                            dirDatabase,
                            dirBackup,
                            kq,
                            kiemTraToanVen);
                    }
                    // BƯỚC 4: Ghi nhật ký
                    GhiNhatKyTuanTra(kq);
                }
                catch (Exception ex)
                {
                    Debug.WriteLine("[Lỗi Tuần tra Core Repository]: " + ex);
                }
            }
        }
        private static void TieuDietTepLa(string thuMucPath, string tenVung, KetQuaTuanTra kq)
        {
            if (LaMoiTruongPhatTrien()) return;   // đang lập trình/chạy từ Visual Studio: không xóa gì
            foreach (string filePath in Directory.GetFiles(thuMucPath))
            {
                string fileName = Path.GetFileName(filePath);
                if (DanhSachDataHopLe.Contains(fileName)) continue;   // file hợp lệ → giữ nguyên
                if (LaTenCuChuaChuyen(thuMucPath, fileName)) continue;   // bản xuất xưởng tên cũ chưa đổi được tên: giữ lại
                try
                {
                    ThaoGoQuyenReadOnly(filePath);
                    File.Delete(filePath);
                    kq.TepBiXoa++;
                    kq.ChiTiet.Add($"[TIÊU DIỆT] Đã xóa tệp lạ '{fileName}' tại vùng {tenVung}.");
                }
                catch (Exception ex)
                {
                    kq.ChiTiet.Add($"[LỖI XÓA] Không thể xóa tệp lạ '{fileName}' tại {tenVung}: {ex.Message}");
                    Debug.WriteLine($"[TuanTraCoreRepository] Lỗi xóa {fileName}: {ex.Message}");
                }
            }
        }
        private static void KiemTraMotTep(string fileName, string dirDatabase, string dirBackup, KetQuaTuanTra kq, bool kiemTraToanVen)
        {
            string fileInDB = Path.Combine(dirDatabase, fileName);
            string fileInBackup = Path.Combine(dirBackup, fileName);
            // File tồn tại nhưng 0 byte → coi như không hợp lệ
            bool existsInDB = FileCoDuLieuHopLe(fileInDB);
            bool existsInBackup = FileCoDuLieuHopLe(fileInBackup);
            // TH1: BACKUP CÒN - DATABASE MẤT/HỎNG
            if (!existsInDB && existsInBackup)
            {
                if (File.Exists(fileInDB)) kq.TepHong++;
                try
                {
                    // Ghi nguyên tử + gỡ ReadOnly của tệp đích rỗng: bản gốc File.Copy(..., true) đè lên tệp ReadOnly 0 byte sẽ ném
                    // UnauthorizedAccessException → tệp lõi không bao giờ tự phục hồi được.
                    SaoChepAnToan(fileInBackup, fileInDB, false);
                    File.SetAttributes(fileInDB, FileAttributes.ReadOnly);
                    kq.TepDuocCuu++;
                    kq.ChiTiet.Add($"[KHÔI PHỤC] '{fileName}' được phục hồi từ Backup → Database Gốc.");
                }
                catch (Exception ex)
                {
                    kq.ChiTiet.Add($"[LỖI KHÔI PHỤC] Không thể phục hồi '{fileName}' từ Backup → Database: {ex.Message}");
                    Debug.WriteLine($"[TuanTraCoreRepository] Lỗi copy {fileName}: {ex.Message}");
                }
                return;
            }
            // TH2: DATABASE CÒN - BACKUP MẤT/HỎNG
            if (existsInDB && !existsInBackup)
            {
                if (File.Exists(fileInBackup)) kq.TepHong++;
                try
                {
                    SaoChepAnToan(fileInDB, fileInBackup, false);
                    File.SetAttributes(fileInBackup, FileAttributes.ReadOnly);
                    kq.TepDuocCuu++;
                    kq.ChiTiet.Add($"[KHÔI PHỤC] '{fileName}' được sao lưu lại từ Database → Backup.");
                }
                catch (Exception ex)
                {
                    kq.ChiTiet.Add($"[LỖI KHÔI PHỤC] Không thể sao lưu '{fileName}' từ Database → Backup: {ex.Message}");
                    Debug.WriteLine($"[TuanTraCoreRepository] Lỗi copy {fileName}: {ex.Message}");
                }
                return;
            }
            // TH3: CẢ HAI ĐỀU MẤT/HỎNG
            if (!existsInDB && !existsInBackup)
            {
                if (File.Exists(fileInDB)) kq.TepHong++;
                if (File.Exists(fileInBackup)) kq.TepHong++;
                kq.CanhBao++;
                kq.ChiTiet.Add($"[CẢNH BÁO ĐỎ] Tệp cốt lõi '{fileName}' không tồn tại hoặc đã bị hỏng ở cả 2 vùng.");
                Debug.WriteLine($"[TuanTraCoreRepository] CẢNH BÁO ĐỎ: {fileName}");
                return;
            }
            // THÊM DÒNG NÀY: Nếu không yêu cầu kiểm tra toàn vẹn thì dừng lại luôn, tránh băm SHA-256 lúc khởi động
            if (!kiemTraToanVen) return;
            // TH4: CẢ HAI ĐỀU TỒN TẠI → KIỂM TRA TOÀN VẸN
            try
            {
                var infoDB = new FileInfo(fileInDB);
                var infoBackup = new FileInfo(fileInBackup);
                // 4A. Kích thước khác nhau — không tự ý ghi đè vì chưa biết bên nào đúng
                if (infoDB.Length != infoBackup.Length)
                {
                    kq.ChiTiet.Add(
                        $"[CẢNH BÁO TOÀN VẸN] '{fileName}' có kích thước khác nhau " +
                        $"giữa Database ({infoDB.Length:N0} byte) và Backup ({infoBackup.Length:N0} byte).");
                    kq.CanhBao++;
                    return;
                }
                // 4B. Cùng kích thước → so sánh SHA-256
                string hashDB = TinhSHA256(fileInDB);
                string hashBackup = TinhSHA256(fileInBackup);
                if (string.IsNullOrEmpty(hashDB) || string.IsNullOrEmpty(hashBackup))
                {
                    kq.CanhBao++;
                    kq.ChiTiet.Add($"[CẢNH BÁO TOÀN VẸN] Không thể xác định SHA-256 của '{fileName}'.");
                    return;
                }
                // 4C. Hash giống → toàn vẹn
                if (string.Equals(hashDB, hashBackup, StringComparison.OrdinalIgnoreCase)) return;
                // 4D. Hash khác → dữ liệu đã lệch
                kq.CanhBao++;
                kq.ChiTiet.Add(
                    $"[CẢNH BÁO TOÀN VẸN] Hash SHA-256 của '{fileName}' khác nhau giữa Database và Backup. " +
                    $"Hệ thống KHÔNG tự ý ghi đè để tránh mất dữ liệu.");
                Debug.WriteLine($"[TuanTraCoreRepository] Hash không khớp: {fileName}");
            }
            catch (Exception ex)
            {
                kq.CanhBao++;
                kq.ChiTiet.Add($"[LỖI KIỂM TRA TOÀN VẸN] '{fileName}': {ex.Message}");
                Debug.WriteLine($"[TuanTraCoreRepository] Lỗi integrity {fileName}: {ex}");
            }
        }
        private static void GhiNhatKyTuanTra(KetQuaTuanTra kq)
        {
            if (kq.TepBiXoa == 0 && kq.TepDuocCuu == 0 && kq.TepHong == 0 && kq.CanhBao == 0) return;
            string ghiChu =
                $"Hệ thống đã tiêu diệt {kq.TepBiXoa} tệp lạ, " +
                $"khôi phục {kq.TepDuocCuu} tệp, " +
                $"phát hiện {kq.TepHong} tệp có dấu hiệu không hợp lệ " +
                $"và {kq.CanhBao} cảnh báo toàn vẹn.\r\n" +
                $"Chi tiết:\r\n" +
                string.Join("\r\n", kq.ChiTiet);
            try
            {
                Module_NhatKy.GhiNhatKy(TEN_TAI_KHOAN_HE_THONG, "Bảo vệ Core Repository (Tự động)", ghiChu);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[TuanTraCoreRepository] Không thể ghi nhật ký: {ex.Message}");
            }
        }
    }
}