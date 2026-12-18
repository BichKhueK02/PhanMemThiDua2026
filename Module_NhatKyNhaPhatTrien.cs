// TÓM TẮT MODULE Module_NhatKyNhaPhatTrien (tự sinh bằng công cụ quét Roslyn E:\25. TomTatModule, không sửa tay, chạy lại công cụ để cập nhật)
// Khai báo: Module_NhatKyNhaPhatTrien (static class)
// Được dùng ở 16 tệp: 7 form, 8 module, 1 tệp khác.
//    Các form gọi: Form1_1_HeThong_DangNhap, Form1_6_HeThong_TrangChu, Form3_2_ThiDua_CaNhan, Form6_8_CaiDat_TyLeQuyDinhE29,
//       Form6_9_CaiDat_TyLeBanChiHuy, Form7_1_CongCu_SucKhoeCSDL, Form7_7_CongCu_XemTruocKhiIn
//    Các module gọi: Module_BaoMatAES, Module_BaoVeDuLieu, Module_DoHieuNang, Module_GiaoDien_7_4_CongCu_XuatTepPdf, Module_HeThong,
//       Module_KhoiTaoCSDL, Module_ManifestCSDL, Module_NhatKy
//    Tệp khác gọi: Program
//
// 1. Hàm ChuyenDuLieuCuTuAppData được gọi ở 1 tệp:
//    - Program, trong hàm: PruneOldFallbackLogs
//
// 2. Hàm DonDep được gọi ở 1 tệp:
//    - Program, trong hàm: PruneOldFallbackLogs
//
// 3. Hàm GhiDong được gọi ở 4 tệp:
//    - Form3_2_ThiDua_CaNhan, trong hàm: NK
//    - Module_DoHieuNang, trong hàm: BatKiemTraLuongNeuCan
//    - Module_HeThong, trong hàm: GhiLoiBieuTuong, ThuGonKhongBatBuoc
//    - Module_NhatKy, trong hàm: BaoCaoSauKhiGhiDuoc, FlushQueueToDatabase
//
// 4. Hàm GhiDongNen được gọi ở 6 tệp:
//    - Form1_1_HeThong_DangNhap, trong hàm: GhiDongNhatKyDo
//    - Form1_6_HeThong_TrangChu, trong hàm: kryptonButton_XemTep_Click
//    - Form6_8_CaiDat_TyLeQuyDinhE29, trong hàm: SaveQuyDinhTyLeAsync
//    - Form6_9_CaiDat_TyLeBanChiHuy, trong hàm: SaveQuyDinhTyLeBCHAsync
//    - Form7_7_CongCu_XemTruocKhiIn, trong hàm: XuatPdf
//    - Module_NhatKy, trong hàm: GhiNhatKy
//
// 5. Hàm GhiTep được gọi ở 4 tệp:
//    - Program, trong hàm: WriteFallbackLog
//    - Module_BaoMatAES, trong hàm: GhiLoiMaHoa
//    - Module_DoHieuNang, trong hàm: DoChiPhiVe, GhiBaoCao
//    - Module_ManifestCSDL, trong hàm: ChotKhiThoat
//
// 6. Hằng TEN_THU_MUC được dùng ở 2 tệp:
//    - Module_HeThong, trong hàm: ThuMucConDatabase
//    - Module_KhoiTaoCSDL, trong hàm: AllowDirsDatabase
//
// 7. Hàm TaoThuMucTam được gọi ở 2 tệp:
//    - Form7_1_CongCu_SucKhoeCSDL, trong hàm: ThuGonCacCSDLAsync
//    - Module_BaoVeDuLieu, trong hàm: ThuGonDinhKy, ThucHienFullVacuum
//
// 8. Thuộc tính ThuMuc được dùng ở 3 tệp:
//    - Program, trong hàm: BatJitDaLuong
//    - Module_BaoVeDuLieu, trong hàm: ChuyenNhatKyCuNeuCan, DuongDanLichThuGon, DuongDanNhatKy, FlushFinalLogs, GhiMocThuGon, XaRaFileAsync
//    - Module_ManifestCSDL, trong hàm: ChuyenManifestCu, DuongDanManifest, Ghi
//
// 9. Thuộc tính ThuMucTam được dùng ở 1 tệp:
//    - Module_GiaoDien_7_4_CongCu_XuatTepPdf, trong hàm: XuatAsync
// HẾT TÓM TẮT MODULE Module_NhatKyNhaPhatTrien
///Phiên bản 1 – nơi DUY NHẤT phần mềm ghi tệp nhật ký kỹ thuật / tệp tạm (không ghi vào %APPDATA%, %LOCALAPPDATA%, %TEMP%)
///
using System.Diagnostics;
using System.Text;
namespace PhanMemThiDua2026
{
    /// <summary>
    /// Thư mục nhật ký nhà phát triển: &lt;thư mục phần mềm&gt;\Database\NhatKyNhaPhatTrien
    ///   • *.log        : nhật ký lỗi dự phòng (error-*), đo hiệu năng đăng nhập (dangnhap-*)...
    ///   • TepTam\...   : thư mục làm việc tạm (xuất PDF...), tự xóa khi xong, sót lại thì dọn ở lần khởi động sau.
    /// Lý do: phần mềm diệt virus hay chấm điểm "đáng ngờ" cho ứng dụng tự ghi tệp vào AppData/Temp;
    /// gom mọi thứ về thư mục của chính phần mềm vừa an toàn, vừa dễ chẩn đoán (chép nguyên thư mục là đủ).
    /// LƯU Ý: TEN_THU_MUC PHẢI có trong danh sách trắng AllowDirsDatabase (Module_KhoiTaoCSDL), nếu không chính sách làm sạch sẽ xóa.
    /// Module này KHÔNG phụ thuộc module khác (an toàn để gọi từ bẫy lỗi toàn cục, kể cả khi CSDL/khóa chưa nạp được).
    /// </summary>
    internal static class Module_NhatKyNhaPhatTrien
    {
        public const string TEN_THU_MUC = "NhatKyNhaPhatTrien";
        private const string TEN_THU_MUC_TAM = "TepTam";
        private const long KICH_THUOC_TOI_DA_MOI_TEP = 5L * 1024 * 1024;   // 5 MB/tệp/ngày: chặn "bão lỗi" làm đầy ổ đĩa
        private static readonly TimeSpan TuoiToiDaTepTam = TimeSpan.FromHours(12);
        internal const int SoNgayGiuNhatKyChanDoan = 7;                    // hieunang/form15... sinh vài MB mỗi ngày dùng nhiều
        internal const long TongDungLuongToiDa = 15L * 1024 * 1024;        // trần tổng dung lượng *.log
        // Tự tính từ AppContext.BaseDirectory (giống Module_DanduongGPS.ThuMucCoSoDuLieu) để không kích hoạt khởi tạo tĩnh của module khác
        public static string ThuMuc { get; } = Path.Combine(AppContext.BaseDirectory, "Database", TEN_THU_MUC);
        public static string ThuMucTam { get; } = Path.Combine(ThuMuc, TEN_THU_MUC_TAM);
        private static readonly Lock _khoaGhi = new();
        private static readonly UTF8Encoding Utf8KhongBom = new(false);
        /// <summary>Ghi nguyên văn (đồng bộ) vào &lt;tiền tố&gt;-yyyyMMdd.log. Không bao giờ ném lỗi.</summary>
        public static void GhiTep(string tienTo, string noiDung)
        {
            try
            {
                lock (_khoaGhi)
                {
                    Directory.CreateDirectory(ThuMuc);
                    string file = Path.Combine(ThuMuc, $"{tienTo}-{DateTime.Now:yyyyMMdd}.log");
                    var fi = new FileInfo(file);
                    if (fi.Exists && fi.Length >= KICH_THUOC_TOI_DA_MOI_TEP) return;
                    File.AppendAllText(file, noiDung, Utf8KhongBom);
                }
            }
            catch (Exception ex) { Debug.WriteLine("[NhatKyNhaPhatTrien] Không ghi được: " + ex.Message); }
        }
        /// <summary>Ghi 1 dòng có dấu thời gian.</summary>
        public static void GhiDong(string tienTo, string noiDung) =>
            GhiTep(tienTo, $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}] {noiDung}{Environment.NewLine}");
        /// <summary>Ghi 1 dòng ở luồng nền (dùng cho đo hiệu năng trên luồng giao diện).</summary>
        public static void GhiDongNen(string tienTo, string noiDung) => _ = Task.Run(() => GhiDong(tienTo, noiDung));
        /// <summary>Tạo thư mục làm việc tạm duy nhất trong Database\NhatKyNhaPhatTrien\TepTam (thay cho %TEMP%).</summary>
        public static string TaoThuMucTam(string tienTo)
        {
            string dir = Path.Combine(ThuMucTam, tienTo + "_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(dir);
            return dir;
        }
        /// <summary>
        /// Dọn thư mục nhật ký. Chạy ở luồng nền, không bao giờ ném lỗi:
        ///   1. Xóa *.log quá hạn: nhật ký lỗi giữ <paramref name="soNgayGiuNhatKyLoi"/> ngày, nhật ký chẩn đoán
        ///      (hieunang, form15, dangnhap, uitest...) chỉ giữ <see cref="SoNgayGiuNhatKyChanDoan"/> ngày;
        ///   2. Còn vượt <see cref="TongDungLuongToiDa"/> thì xóa tiếp từ tệp cũ nhất (chẩn đoán trước, lỗi sau),
        ///      chừa lại các tệp vừa ghi trong hôm nay;
        ///   3. Xóa tệp/thư mục tạm bị sót (app tắt đột ngột).
        /// Chỉ đụng tới *.log và TepTam: jit-khoidong.profile, BaoTri_NhatKy.txt (tự xoay vòng), LichThuGonCSDL.txt được giữ nguyên.
        /// </summary>
        public static void DonDep(int soNgayGiuNhatKyLoi)
        {
            if (Module_KhoiTaoCSDL.DiQuaLienKet(ThuMuc, AppContext.BaseDirectory)) return;   // junction: *.log bên kia không phải của phần mềm
            DonDep(ThuMuc, soNgayGiuNhatKyLoi, DateTime.Now);
        }
        /// <summary>Bản nhận thư mục và thời điểm hiện tại (để kiểm thử).</summary>
        internal static void DonDep(string thuMuc, int soNgayGiuNhatKyLoi, DateTime bayGio)
        {
            try
            {
                var goc = new DirectoryInfo(thuMuc);
                if (!goc.Exists) return;
                DonNhatKy(goc, soNgayGiuNhatKyLoi, bayGio);
                DonTepTam(new DirectoryInfo(Path.Combine(thuMuc, TEN_THU_MUC_TAM)), bayGio);
            }
            catch (Exception ex) { Debug.WriteLine("[NhatKyNhaPhatTrien] Không dọn được: " + ex.Message); }
        }
        private static void DonNhatKy(DirectoryInfo goc, int soNgayGiuNhatKyLoi, DateTime bayGio)
        {
            DateTime nguongLoi = bayGio.AddDays(-soNgayGiuNhatKyLoi);
            DateTime nguongChanDoan = bayGio.AddDays(-SoNgayGiuNhatKyChanDoan);
            var conLai = new List<(FileInfo Tep, bool LaLoi, long KichThuoc)>();
            long tong = 0;
            foreach (FileInfo tep in goc.EnumerateFiles("*.log").ToList())
            {
                try
                {
                    bool laLoi = LaNhatKyLoi(tep.Name);
                    long kichThuoc = tep.Length;
                    if (tep.LastWriteTime < (laLoi ? nguongLoi : nguongChanDoan))
                    {
                        if (ThuXoa(tep)) continue;
                    }
                    conLai.Add((tep, laLoi, kichThuoc));
                    tong += kichThuoc;
                }
                catch { /* tệp vừa biến mất / không đọc được: bỏ qua */ }
            }
            if (tong <= TongDungLuongToiDa) return;
            foreach (var muc in conLai.Where(m => m.Tep.LastWriteTime.Date < bayGio.Date)
                                      .OrderBy(m => m.LaLoi).ThenBy(m => m.Tep.LastWriteTime))
            {
                if (tong <= TongDungLuongToiDa) break;
                if (ThuXoa(muc.Tep)) tong -= muc.KichThuoc;
            }
        }
        private static void DonTepTam(DirectoryInfo thuMucTam, DateTime bayGio)
        {
            if (!thuMucTam.Exists || (thuMucTam.Attributes & FileAttributes.ReparsePoint) != 0) return;
            DateTime nguong = bayGio - TuoiToiDaTepTam;
            foreach (FileSystemInfo muc in thuMucTam.EnumerateFileSystemInfos().ToList())
            {
                try
                {
                    if ((muc.Attributes & FileAttributes.ReparsePoint) != 0) continue;   // không đi theo liên kết ra ngoài
                    if (muc.LastWriteTime >= nguong) continue;
                    if (muc is DirectoryInfo thuMucCon) thuMucCon.Delete(true);
                    else muc.Delete();
                }
                catch { /* tệp còn bị khóa: để lần sau */ }
            }
        }
        private static bool LaNhatKyLoi(string tenTep) =>
            tenTep.StartsWith("error-", StringComparison.OrdinalIgnoreCase) ||
            tenTep.StartsWith("appdata-cu-error-", StringComparison.OrdinalIgnoreCase);
        private static bool ThuXoa(FileInfo tep)
        {
            try { tep.Delete(); return true; }
            catch { return false; }   // đang bị khóa / chỉ đọc: để lần sau
        }
        /// <summary>
        /// Một lần duy nhất: chuyển nhật ký cũ từ %LOCALAPPDATA%\PhanMemThiDua2026 (phiên bản trước) về thư mục mới rồi xóa thư mục cũ,
        /// để máy người dùng không còn dấu vết phần mềm trong AppData. Chạy ở luồng nền, lỗi thì bỏ qua.
        /// </summary>
        public static void ChuyenDuLieuCuTuAppData()
        {
            try
            {
                string cu = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "PhanMemThiDua2026");
                if (!Directory.Exists(cu)) return;
                var diCu = new DirectoryInfo(cu);
                if ((diCu.Attributes & FileAttributes.ReparsePoint) != 0) return;
                string logsCu = Path.Combine(cu, "Logs");
                if (Directory.Exists(logsCu))
                {
                    Directory.CreateDirectory(ThuMuc);
                    foreach (string file in Directory.EnumerateFiles(logsCu, "*.log"))
                    {
                        try
                        {
                            string dich = Path.Combine(ThuMuc, "appdata-cu-" + Path.GetFileName(file));
                            if (!File.Exists(dich)) File.Move(file, dich);
                        }
                        catch { }
                    }
                }
                // Thư mục cũ chỉ chứa Logs + HuongDanSuDung (bản sao đã bỏ từ lâu) -> xóa toàn bộ
                diCu.Delete(true);
            }
            catch (Exception ex) { Debug.WriteLine("[NhatKyNhaPhatTrien] Không dọn được AppData cũ: " + ex.Message); }
        }
    }
}
