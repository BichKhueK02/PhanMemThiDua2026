// TÓM TẮT MODULE Module_LoiTatDesktop (tự sinh bằng công cụ quét Roslyn E:\25. TomTatModule, không sửa tay, chạy lại công cụ để cập nhật)
// Khai báo: Module_LoiTatDesktop (static class)
// Được dùng ở 5 tệp: 1 form, 3 module, 1 tệp khác.
//    Các form gọi: Form6_1_CaiDat_TrangChinh
//    Các module gọi: Module_GiaoDien_6_14_CaiDat_GoCaiDat, Module_HeThong, Module_ManifestCSDL
//    Tệp khác gọi: Program
//
// 1. Hàm CapNhatNgam được gọi ở 3 tệp:
//    - Form6_1_CaiDat_TrangChinh, trong hàm: SaveToSQLiteCore
//    - Program, trong hàm: RunBackgroundMaintenanceAsync
//    - Module_HeThong, trong hàm: TuDongChuyenNamMoi
//
// 2. Hàm NamTrongDuAn được gọi ở 1 tệp:
//    - Module_ManifestCSDL, trong hàm: DangChayTrongDuAn
//
// 3. Hàm TraVeTenGoc được gọi ở 1 tệp:
//    - Module_GiaoDien_6_14_CaiDat_GoCaiDat, trong hàm: KhoiChay
// HẾT TÓM TẮT MODULE Module_LoiTatDesktop
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
namespace PhanMemThiDua2026
{
    /// <summary>
    /// Lối tắt (shortcut) ngoài Desktop tự tạo và tự đổi tên theo chế độ + năm lưu trong phần mềm:
    /// "Thi đua CBCS 2026" / "Thi đua Tân binh 2026" / "Thi đua Học viên 2026".
    /// Chỉ đụng lối tắt trỏ đúng tới tệp .exe đang chạy: không xóa, không ghi đè.
    /// Chỉ TẠO khi cả Desktop riêng lẫn Desktop chung chưa có lối tắt nào trỏ tới exe, và chỉ tạo ở Desktop riêng.
    /// Desktop chung (Public) chỉ Admin được sửa => không đủ quyền thì bỏ qua êm.
    /// Bản chạy từ Visual Studio / thư mục dự án thì không tạo, không đổi tên; chạy từ thư mục Temp thì không tạo.
    /// An toàn với phần mềm diệt virus: chỉ dùng IShellLinkW của Windows (WScript.Shell còn không mở được tên có "đ", "ọ"...),
    /// không PowerShell/cmd/script, không Registry, không thư mục Startup, không xin quyền Admin, lối tắt không có tham số.
    /// </summary>
    internal static class Module_LoiTatDesktop
    {
        private const string TIEN_TO_TEN = "Thi đua ";
        /// <summary>Tên do bộ cài đặt đặt; trình gỡ cài đặt nhận ra lối tắt của phần mềm theo tên này.</summary>
        private const string TEN_GOC = "PhanMemThiDua2026";
        private static readonly Lock _khoa = new();

        public static string TenLoiTat(CheDoDoiTuong c, int nam) => $"{TIEN_TO_TEN}{Module_CheDoDoiTuong.TenDoiTuong(c)} {nam}";

        /// <summary>Gọi sau khi khởi động và sau khi lưu Cài đặt. Chạy trên luồng STA riêng, không chặn giao diện.</summary>
        public static void CapNhatNgam()
        {
            var luong = new Thread(CapNhat) { IsBackground = true, Name = "CapNhatLoiTatDesktop" };
            luong.SetApartmentState(ApartmentState.STA);
            luong.Start();
        }

        private static void CapNhat()
        {
            try
            {
                lock (_khoa)
                {
                    string? exe = TepExeDangChay();
                    if (exe == null) return;
                    // Đọc thẳng CSDL (không qua bộ đệm). Không đọc được (hoặc máy mới chưa lưu Cài đặt) thì giữ nguyên tên,
                    // tránh đổi nhầm về CBCS; lối tắt tạo mới khi đó mang tên gốc, lần sau đổi tên.
                    string phienBan = Module_TaiKhoan.LayPhienBanPhanMem();
                    string ten = TEN_GOC;
                    if (phienBan.Length > 0)
                    {
                        ten = TenLoiTat(Module_CheDoDoiTuong.TuChuoi(phienBan), Module_HeThong.LayNamHeThong());
                        foreach (string thuMuc in CacThuMucDesktop()) DoiTenTrongThuMuc(thuMuc, exe, ten);
                    }
                    if (!NamTrongThuMuc(exe, Path.GetTempPath()))   // chạy thẳng từ tệp nén: đường dẫn sẽ mất
                        TaoNeuChuaCo(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), CacThuMucDesktop(), exe, ten);
                }
            }
            catch (Exception ex) { Debug.WriteLine("[Module_LoiTatDesktop.CapNhat] " + ex.Message); }
        }

        /// <summary>
        /// Gọi trước khi chạy trình gỡ cài đặt: đưa lối tắt về tên gốc để trình gỡ nhận ra và xóa được.
        /// </summary>
        public static void TraVeTenGoc()
        {
            try
            {
                lock (_khoa)
                {
                    string? exe = TepExeDangChay();
                    if (exe == null) return;
                    foreach (string thuMuc in CacThuMucDesktop()) TraVeTenGocTrongThuMuc(thuMuc, exe);
                }
            }
            catch (Exception ex) { Debug.WriteLine("[Module_LoiTatDesktop.TraVeTenGoc] " + ex.Message); }
        }

        /// <summary>
        /// Đổi MỘT lối tắt trỏ tới <paramref name="tepExe"/> thành <paramref name="tenMoi"/>.
        /// Đã có tệp trùng tên mới (của mình hoặc của bản cài khác) thì giữ nguyên.
        /// </summary>
        internal static void DoiTenTrongThuMuc(string thuMuc, string tepExe, string tenMoi)
        {
            string dich = Path.Combine(thuMuc, tenMoi + ".lnk");
            if (File.Exists(dich)) return;
            // Ưu tiên: lối tắt phần mềm đã đặt tên lần trước -> lối tắt tên gốc của bộ cài -> lối tắt người dùng tự đặt
            string? chon = TimLoiTat(thuMuc, tepExe)
                .OrderBy(f => LaTenTuDat(f) ? 0 : Path.GetFileName(f).StartsWith(TEN_GOC, StringComparison.OrdinalIgnoreCase) ? 1 : 2)
                .ThenBy(f => f, StringComparer.OrdinalIgnoreCase)
                .FirstOrDefault();
            if (chon != null) DoiTen(chon, dich);
        }

        internal static void TraVeTenGocTrongThuMuc(string thuMuc, string tepExe)
        {
            foreach (string tep in TimLoiTat(thuMuc, tepExe).Where(LaTenTuDat).ToList())
                DoiTen(tep, DuongDanChuaDung(thuMuc, TEN_GOC));
        }

        /// <summary>
        /// Tạo lối tắt tới <paramref name="tepExe"/> trong <paramref name="thuMucTao"/> nếu chưa thư mục nào trong
        /// <paramref name="thuMucKiemTra"/> có lối tắt trỏ tới nó. Trùng tên với lối tắt khác thì thêm " (2)", không ghi đè.
        /// </summary>
        internal static void TaoNeuChuaCo(string thuMucTao, IEnumerable<string> thuMucKiemTra, string tepExe, string ten)
        {
            if (string.IsNullOrWhiteSpace(thuMucTao) || !Directory.Exists(thuMucTao) || !File.Exists(tepExe)) return;
            if (thuMucKiemTra.Append(thuMucTao).Any(t => TimLoiTat(t, tepExe).Count > 0)) return;
            TaoLoiTat(DuongDanChuaDung(thuMucTao, ten), Path.GetFullPath(tepExe));
        }

        private static string DuongDanChuaDung(string thuMuc, string ten)
        {
            string kq = Path.Combine(thuMuc, ten + ".lnk");
            for (int i = 2; File.Exists(kq); i++) kq = Path.Combine(thuMuc, $"{ten} ({i}).lnk");
            return kq;
        }

        private static void TaoLoiTat(string tepLnk, string tepExe)
        {
            object? lienKet = null;
            try
            {
                lienKet = new ShellLink();
                var shell = (IShellLinkW)lienKet;
                shell.SetPath(tepExe);
                shell.SetWorkingDirectory(Path.GetDirectoryName(tepExe)!);
                ((IPersistFile)lienKet).Save(tepLnk, true);   // biểu tượng mặc định lấy từ chính tệp .exe
            }
            catch (Exception ex)
            {
                // Ví dụ Windows/diệt virus bảo vệ Desktop: bỏ qua êm, không thử cách khác.
                Debug.WriteLine($"[Module_LoiTatDesktop.TaoLoiTat] {tepLnk}: {ex.Message}");
            }
            finally
            {
                if (lienKet != null) Marshal.FinalReleaseComObject(lienKet);
            }
        }

        /// <summary>Đường dẫn đích của một lối tắt; "" nếu không đọc được.</summary>
        internal static string DocDich(string tepLnk)
        {
            object? lienKet = null;
            try
            {
                lienKet = new ShellLink();
                ((IPersistFile)lienKet).Load(tepLnk, 0);
                var kq = new StringBuilder(1024);
                ((IShellLinkW)lienKet).GetPath(kq, kq.Capacity, IntPtr.Zero, 0);
                return kq.ToString();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[Module_LoiTatDesktop.DocDich] {tepLnk}: {ex.Message}");
                return "";
            }
            finally
            {
                if (lienKet != null) Marshal.FinalReleaseComObject(lienKet);
            }
        }

        private static List<string> TimLoiTat(string thuMuc, string tepExe)
        {
            var kq = new List<string>();
            if (string.IsNullOrWhiteSpace(thuMuc) || !Directory.Exists(thuMuc)) return kq;
            string exe = Path.GetFullPath(tepExe);
            foreach (string tep in Directory.GetFiles(thuMuc, "*.lnk"))
            {
                if (string.Equals(DocDich(tep), exe, StringComparison.OrdinalIgnoreCase)) kq.Add(tep);
            }
            return kq;
        }

        private static bool LaTenTuDat(string tep) =>
            Path.GetFileName(tep).StartsWith(TIEN_TO_TEN, StringComparison.OrdinalIgnoreCase);

        private static void DoiTen(string cu, string moi)
        {
            try { File.Move(cu, moi); }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                Debug.WriteLine($"[Module_LoiTatDesktop.DoiTen] {cu}: {ex.Message}");
            }
        }

        private static IEnumerable<string> CacThuMucDesktop() => new[]
        {
            Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),
            Environment.GetFolderPath(Environment.SpecialFolder.CommonDesktopDirectory),
        };

        /// <summary>
        /// Tệp .exe của phần mềm; null (không đụng lối tắt nào) khi đang ở môi trường phát triển
        /// hoặc chạy nhờ tiến trình khác (dotnet, testhost).
        /// </summary>
        private static string? TepExeDangChay()
        {
            string? exe = Environment.ProcessPath;
            string? tenPhanMem = typeof(Module_LoiTatDesktop).Assembly.GetName().Name;
            if (exe == null || !string.Equals(Path.GetFileNameWithoutExtension(exe), tenPhanMem, StringComparison.OrdinalIgnoreCase))
                return null;
            return Debugger.IsAttached || NamTrongDuAn(exe) ? null : exe;
        }

        /// <summary>Exe nằm dưới thư mục có tệp dự án (bin\Release, bin\Debug...) => bản chạy từ Visual Studio.</summary>
        internal static bool NamTrongDuAn(string tepExe)
        {
            for (var thuMuc = new FileInfo(tepExe).Directory; thuMuc != null; thuMuc = thuMuc.Parent)
            {
                if (File.Exists(Path.Combine(thuMuc.FullName, TEN_GOC + ".csproj"))) return true;
            }
            return false;
        }

        internal static bool NamTrongThuMuc(string tep, string thuMuc) =>
            Path.GetFullPath(tep).StartsWith(Path.TrimEndingDirectorySeparator(Path.GetFullPath(thuMuc)) + Path.DirectorySeparatorChar,
                StringComparison.OrdinalIgnoreCase);

        [ComImport, Guid("00021401-0000-0000-C000-000000000046")]
        private class ShellLink { }

        // Phải khai đủ và đúng THỨ TỰ bảng hàm IShellLinkW tới SetPath; các hàm "Bo..." chỉ giữ chỗ, không được gọi.
        [ComImport, Guid("000214F9-0000-0000-C000-000000000046"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IShellLinkW
        {
            void GetPath([Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder pszFile, int cch, IntPtr pfd, uint fFlags);
            void Bo_GetIDList();
            void Bo_SetIDList();
            void Bo_GetDescription();
            void Bo_SetDescription();
            void Bo_GetWorkingDirectory();
            void SetWorkingDirectory([MarshalAs(UnmanagedType.LPWStr)] string pszDir);
            void Bo_GetArguments();
            void Bo_SetArguments();
            void Bo_GetHotkey();
            void Bo_SetHotkey();
            void Bo_GetShowCmd();
            void Bo_SetShowCmd();
            void Bo_GetIconLocation();
            void Bo_SetIconLocation();
            void Bo_SetRelativePath();
            void Bo_Resolve();
            void SetPath([MarshalAs(UnmanagedType.LPWStr)] string pszFile);
        }
    }
}
