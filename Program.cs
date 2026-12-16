///Phiên bản 3 (Tối ưu khởi động: bỏ khôi phục CSDL trùng lặp, đẩy tuần tra/đồng bộ nặng xuống nền)
///Trung Kiên
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
// Mọi DllImport của phần mềm đều là thư viện Windows: chỉ nạp từ System32, không nạp DLL trùng tên bị đặt cạnh exe.
// (Không áp dụng cho SQLite/PDFium: chúng thuộc assembly khác.) Thêm DllImport tới DLL riêng thì phải ghi thuộc tính này tại hàm đó.
[assembly: DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
namespace PhanMemThiDua2026
{
    internal static class Program
    {
        //  HẰNG SỐ & CẤU HÌNH
        private const string DeveloperComputerName = "MEOCAM";
        private const int MaxInstancesOnDeveloper = 3;
        private const int MaxInstancesOnClient = 1;
        private const int ExitOk = 0;
        private const int ExitFatal = 1;
        private const int ExitAlreadyRunning = 2;
        private const int ExitInitFailed = 3;
        private const string AdminContact = "Admin TrungKien: 0975.287.973";
        private const int SlowStartupThresholdMs = 1500;  // ngưỡng ghi log "khởi động chậm" (cả khối lõi)
        private const int SlowStepThresholdMs = 300;      // ngưỡng ghi log từng bước chậm
        private const int BackgroundStartDelayMs = 1500;  // nhường CPU/đĩa cho Form1_1_HeThong_DangNhap dựng xong rồi mới chạy nền
        private const int BackgroundShutdownWaitMs = 3000;
        private const int LogRetentionDays = 30;
        private const int SoMucLaHienThi = 10;             // số tệp/thư mục lạ liệt kê trong cảnh báo sai vị trí
        // Bộ chống "bão lỗi" giao diện: >= 5 lỗi UI trong 5 giây => đóng app an toàn
        private const int UiErrorBurstLimit = 5;
        private const long UiErrorBurstWindowMs = 5000;
        //  TRẠNG THÁI TOÀN CỤC
        private static Mutex? _appMutex;
        private static Task? _backgroundTask;
        private static readonly CancellationTokenSource ShutdownCts = new();
        private static readonly string AppMutexName = BuildMutexName("CORE");
        private static readonly string MsgMutexName = BuildMutexName("MSG");
        // Nhật ký dự phòng nay nằm trong <thư mục phần mềm>\Database\NhatKyNhaPhatTrien (không ghi vào %LOCALAPPDATA% nữa)
        private static int _errorDialogOpen;   // 0/1 - chống chồng hộp thoại lỗi
        private static int _uiErrorCount;      // chỉ truy cập từ UI thread
        private static long _uiErrorWindowStart;
        /// <summary>
        /// MULTICORE JIT (System.Runtime.ProfileOptimization): lần chạy này ghi lại danh sách hàm đã JIT vào
        /// Database\NhatKyNhaPhatTrien\jit-khoidong.profile; từ lần chạy SAU, .NET biên dịch trước các hàm đó trên luồng nền
        /// song song (đúng thứ tự đã dùng), nên lúc dựng form lớn luồng giao diện không còn phải tự JIT.
        /// Đo 22/11/2026 (bản build thường, không ReadyToRun): JIT ~3,4 s/phiên; dựng Form5_2_BaNhat_QuanLy lần đầu riêng JIT ~250 ms,
        /// bấm Sổ vàng lần đầu UI kẹt 428 ms trong đó JIT 215 ms. Bản publish ReadyToRun vẫn có lợi (phần còn phải JIT).
        /// Tệp nằm trong thư mục nhật ký nhà phát triển (đã có trong danh sách trắng, việc dọn dẹp chỉ xóa *.log) - không ghi AppData.
        /// Lỗi bất kỳ => bỏ qua, phần mềm chạy như cũ.
        /// </summary>
        private static void BatJitDaLuong()
        {
            try
            {
                string thuMuc = Module_NhatKyNhaPhatTrien.ThuMuc;
                Directory.CreateDirectory(thuMuc);
                System.Runtime.ProfileOptimization.SetProfileRoot(thuMuc);
                System.Runtime.ProfileOptimization.StartProfile("jit-khoidong.profile");
            }
            catch (Exception ex) { Debug.WriteLine("[JIT đa luồng] " + ex.Message); }
        }
        private static void DatVanHoaOnDinh()
        {
            try
            {
                // Bản sao văn hóa hiện tại (GIỮ tùy chỉnh của người dùng: dấu thập phân, mẫu ngày ngắn...), chỉ cố định 2 ký tự đại diện
                // "/" và ":" trong chuỗi định dạng của mã. Mẫu ngày/giờ của Windows chứa dấu thật dưới dạng chữ nên hiển thị mặc định không đổi.
                var vh = (System.Globalization.CultureInfo)System.Globalization.CultureInfo.CurrentCulture.Clone();
                vh.DateTimeFormat.DateSeparator = "/";
                vh.DateTimeFormat.TimeSeparator = ":";
                System.Globalization.CultureInfo.DefaultThreadCurrentCulture = vh;
                System.Globalization.CultureInfo.CurrentCulture = vh;
            }
            catch (Exception ex) { Debug.WriteLine("[Văn hóa] " + ex.Message); }   // lỗi thì giữ nguyên như cũ
        }
        //  ĐIỂM VÀO
        [STAThread]
        private static int Main()
        {
            // 1. Bẫy lỗi toàn cục phải gắn TRƯỚC mọi thứ khác.
            ConfigureGlobalExceptionHandlers();
            // 1. (b) Máy đặt Regional dấu ngày "-"/"." hoặc dấu giờ "." => chuỗi định dạng "dd/MM/yyyy HH:mm" trong mã bị thay "/" ":"
            //     bằng dấu của máy (cùng phần mềm ghi/hiện ngày khác nhau tùy máy). Cố định 2 dấu này cho mọi luồng; tùy chỉnh khác giữ nguyên.
            DatVanHoaOnDinh();
            // 1a. Bộ nạp e_sqlite3.dll: thiếu/hỏng bản chính thì nạp bản dự phòng (khớp mã băm) tại chỗ. Phải đứng trước MỌI lần dùng SQLite.
            Module_KhoiTaoCSDL.DangKyNapThuVienDuPhong();
            // 2. Nền tảng WinForms (DPI -> visual styles -> font mặc định).
            ConfigureWinForms();
            // 2a. Thư mục chứa phần mềm có tệp/thư mục lạ (vd. tệp .exe bị cắt sang nơi khác) => cảnh báo và dừng.
            //     Phải đứng TRƯỚC mọi bước ghi đĩa để không tạo bất cứ thứ gì ở thư mục sai.
            if (!KiemTraViTriPhanMem())
                return ExitInitFailed;
            // 2aa. Multicore JIT: xem BatJitDaLuong (có ghi đĩa nên đứng sau bước kiểm tra vị trí).
            BatJitDaLuong();
            bool isPrimaryInstance = false;
            try
            {
                // 2b. Được mở lại từ Module_KhoiDongLai (vd. đổi kiểu giao diện): chờ bản cũ thoát hẳn rồi mới giữ khóa / mở CSDL
                Module_KhoiDongLai.ChoTienTrinhCuThoat();
                // 3. Single instance
                isPrimaryInstance = AcquireInstanceLock();
                if (!isPrimaryInstance)
                {
                    ShowSingleInstanceMessage();
                    return ExitAlreadyRunning;
                }
                // 3a. Đang gỡ cài đặt => không mở CSDL trong thư mục đang bị xóa
                if (Module_GoCaiDat.DangGoCaiDat())
                {
                    MessageBox.Show("Phần mềm đang được gỡ cài đặt.\nVui lòng chờ trình gỡ cài đặt hoàn tất.",
                        "PhanMemThiDua2026", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return ExitAlreadyRunning;
                }
                // 3b. ServiceData đang đọc/ghi CSDL => chờ xong mới được mở CSDL
                if (!Module_CapKhoaDichVu.ChoDichVuSaoLuuKhoiPhucXong())
                    return ExitAlreadyRunning;
                // 5. Cảnh báo tỷ lệ màn hình: lỗi ở đây không được phép làm sập app
                RunNonCritical("Kiểm tra tỷ lệ màn hình",
                    () => Module_KhoiDongTrangChu.KiemTraVaCanhBaoTyLeManHinh());
                // 5a. Máy chưa có khóa bảo mật hợp lệ => cửa sổ xin cấp khóa, TRƯỚC mọi thao tác mở CSDL.
                if (!DamBaoCoKhoaBaoMat())
                    return ExitInitFailed;
                // 5aa. Đối chiếu mã 5 tệp dữ liệu với manifest lần trước. PHẢI đứng trước mọi bước mở/khôi phục CSDL.
                RunNonCritical("Đối chiếu manifest CSDL", Module_ManifestCSDL.DoiChieuLucKhoiDong);
                // 5b. Làm nóng song song: nhân CPU còn lại nạp sẵn SQLite/AES/Krypton trong lúc luồng chính khởi tạo CSDL.
                KhoiDongNongSongSong();
                // 6. Hệ thống lõi + CSDL (bắt buộc)
                if (!InitializeCore(out bool thieuTepKhoa))
                {
                    if (thieuTepKhoa) ShowKeyFileFailure();
                    else if (!ShowEnvironmentWarning()) ShowStartupFailure();
                    return ExitInitFailed;
                }
                // 6b. CSDL bị mất/hỏng và đã được tự tạo lại: gộp vào thông báo sau đăng nhập
                //     (riêng csdl1 chứa tài khoản thì phải báo ngay, nếu không người dùng không hiểu vì sao không đăng nhập được)
                ShowDatabaseRecoveryWarning();
                // 6c. Thư mục dữ liệu không ghi được (cài vào Program Files với tài khoản thường...): báo rõ thay vì lỗi khó hiểu về sau
                ShowEnvironmentWarning();
                // 7. Theme/màu menu + bảng nhật ký chạy SONG SONG với việc dựng Form1_1_HeThong_DangNhap (thay vì nối đuôi nhau).
                //    Vẫn chờ xong TRƯỚC Application.Run nên Form1_1_HeThong_DangNhap không bị nháy màu như trước.
                var tacVuSong = new[]
                {
                    Task.Run(() => RunNonCritical("Nạp theme", () => Module_GiaoDien.KhoiDongDocTheme())),
                    Task.Run(() => RunNonCritical("Nạp màu menu chuột phải",
                        () => Module_MenuChuotPhai.KhoiTaoMauTuCSDL(Module_DanduongGPS.DuongDanCSDL2))),
                    Task.Run(() => RunNonCritical("Tạo bảng nhật ký", () =>
                    {
                        Module_NhatKy.TaoBangNhatKy();
                        Module_NhatKy.MaHoaDongDichVuGhi();   // dòng do ServiceData ghi thẳng vào bảng
                    })),
                };
                // 8. Tác vụ nền (tuần tra/đồng bộ CSDL, làm sạch, đồng bộ Hướng dẫn...)
                //    chạy sau khi giao diện đã hiện.
                ScheduleBackgroundMaintenance();
                // 9. Giao diện chính: dựng Form1_1_HeThong_DangNhap trên luồng chính trong lúc các tác vụ ở bước 7 đang chạy nền.
                var form1 = new Form1_1_HeThong_DangNhap();
                form1.Shown += (_, _) => Module_KhoiDongLai.DongManHinhCho();
                // Đo hiệu năng phiên khởi động (Database\NhatKyNhaPhatTrien\hieunang-*.log). new Form1_1_HeThong_DangNhap() đã cài
                // WindowsFormsSynchronizationContext cho luồng này nên đo được độ kẹt UI ngay từ đây. Phiên kết thúc khi bấm Đăng nhập.
                Module_DoHieuNang.BatDau("Khởi động → màn hình đăng nhập");
                Module_DoHieuNang.Moc($"new Form1_1_HeThong_DangNhap() xong - {MsTuLucMoTienTrinh()} ms kể từ lúc mở phần mềm (gồm khởi tạo CSDL)");
                using (Module_DoHieuNang.Doan("Chờ theme/màu menu/bảng nhật ký trước Application.Run"))
                {
                    try { Task.WaitAll(tacVuSong); } catch { /* lỗi từng bước đã được RunNonCritical ghi nhật ký */ }
                }
                Module_DonBoNhoRanh.BatDau();   // trả bớt RAM khi ngừng thao tác (GC nền, không dừng giao diện)
                Application.Run(form1);
                return ExitOk;
            }
            catch (Exception ex)
            {
                HandleFatalError(ex);
                return ExitFatal;
            }
            finally
            {
                // 10. Dọn dẹp luôn chạy, kể cả khi lỗi
                CleanupResources(isPrimaryInstance);
            }
        }
        /// <summary>Số ms từ lúc Windows tạo tiến trình tới giờ (-1 nếu không đọc được). Chỉ dùng cho nhật ký đo.</summary>
        private static long MsTuLucMoTienTrinh()
        {
            try
            {
                using var p = Process.GetCurrentProcess();
                return (long)(DateTime.Now - p.StartTime).TotalMilliseconds;
            }
            catch { return -1; }
        }
        //  LÀM NÓNG SONG SONG
        // Chạy ở thread pool, fire-and-forget; lỗi ở đây không bao giờ ảnh hưởng ứng dụng.
        // Mục đích: những bước "lần đầu" tốn kém (nạp thư viện native SQLite, bcrypt của AES, nạp assembly Krypton,
        // JIT) diễn ra trên các nhân CPU khác, nên khi luồng chính cần tới thì đã sẵn sàng.
        private static void KhoiDongNongSongSong()
        {
            Task.Run(() =>
            {
                try
                {
                    using var cn = new Microsoft.Data.Sqlite.SqliteConnection("Data Source=:memory:");
                    cn.Open();
                    using var cmd = cn.CreateCommand();
                    cmd.CommandText = "SELECT 1";
                    cmd.ExecuteScalar();
                }
                catch { }
            });
            Task.Run(() => { try { Module_BaoMatAES.KhoiDongNong(); } catch { } });
            Task.Run(() =>
            {
                try
                {
                    // Chỉ nạp assembly (không chạy hàm dựng tĩnh, không đụng UI)
                    _ = typeof(Krypton.Toolkit.KryptonButton).Assembly;
                    _ = typeof(BCrypt.Net.BCrypt).Assembly;
                }
                catch { }
            });
        }
        //  KHỞI TẠO
        private static void ConfigureWinForms()
        {
            // Initialize() (sinh theo .csproj) đã gọi EnableVisualStyles +
            // SetCompatibleTextRenderingDefault + font mặc định, nên không gọi lại ở đây.
            // Initialize() cũng đã đặt DPI PerMonitorV2 theo <ApplicationHighDpiMode> trong .csproj (trước mọi cửa sổ) => không gọi SetHighDpiMode lần 2.
            ApplicationConfiguration.Initialize();
            // Chẩn đoán (tắt mặc định): PMTD_KIEM_TRA_LUONG=1 => bắt mọi lần luồng nền chạm control, ghi luong-*.log
            Module_DoHieuNang.BatKiemTraLuongNeuCan();
        }
        // Ghi chú: .GetAwaiter().GetResult() ở đây là BLOCKING có chủ đích. Main() chưa gọi
        // Application.Run nên chưa có WindowsFormsSynchronizationContext -> không deadlock,
        // và giữ nguyên thread STA cho Application.Run(new Form1_1_HeThong_DangNhap()).
        // Đánh đổi: UI chưa hiện cho tới khi bước khôi phục tệp thiếu xong.
        //
        // LƯU Ý: HanhTrinhToiColombiaAsync() đã gọi Module_KhoiTaoCSDL.BinhMinhOSantoriniAsync()
        // bên trong, nên KHÔNG gọi lại ở đây (bản cũ gọi 2 lần => khởi động chậm gấp đôi).
        private static bool InitializeCore(out bool thieuTepKhoa)
        {
            thieuTepKhoa = false;
            var sw = Stopwatch.StartNew();
            try
            {
                Module_DanduongGPS.XinTraLaiThoiGianNapKeyBase64();
                Module_DanduongGPS.LoiChaoTuSiberia();
                // Khóa nằm ở tệp riêng (Module_TepKhoa). Thiếu/hỏng tệp khóa => dừng NGAY, trước mọi thao tác ghi CSDL.
                if (!Module_DanduongGPS.KhoaDaSanSang)
                {
                    thieuTepKhoa = true;
                    WriteFallbackLog("Thiếu tệp khóa", Module_TepKhoa.LoiGanNhat ?? "Không nạp được khóa.");
                    return false;
                }
                // Ô không giải mã được chỉ hiện trống trên lưới => ghi 1 dòng nhật ký mỗi phiên để người dùng biết mà khôi phục
                Module_BaoMatAES.KhiGapOHong = () => Module_NhatKy.GhiNhatKy("SYSTEM", "CẢNH BÁO - Có dữ liệu không giải mã được",
                    "Một hoặc nhiều ô trong CSDL bị hỏng, hoặc được ghi bằng khóa khác / phiên bản phần mềm mới hơn. " +
                    "Phần mềm giữ nguyên các ô này. Nên cập nhật phần mềm hoặc khôi phục từ bản sao lưu gần nhất.");
                Module_DanduongGPS.HanhTrinhToiColombiaAsync().GetAwaiter().GetResult();
                // TaoBangNhatKy đã chuyển sang chạy song song ở Main (bước 7).
                return true;
            }
            catch (Exception ex)
            {
                LogException("Core Init Fatal", ex);
                return false;
            }
            finally
            {
                sw.Stop();
                if (sw.ElapsedMilliseconds > SlowStartupThresholdMs)
                {
                    WriteFallbackLog("Khởi động chậm",
                        $"Khởi tạo hệ thống lõi mất {sw.ElapsedMilliseconds} ms.");
                }
            }
        }
        /// <summary>false = thư mục chứa phần mềm lẫn tệp/thư mục lạ: đã báo người dùng, phần mềm không được chạy tiếp.</summary>
        private static bool KiemTraViTriPhanMem()
        {
            var mucLa = Module_KhoiTaoCSDL.TimMucLaTrongThuMucPhanMem();
            if (mucLa.Count == 0) return true;
            Module_KhoiDongLai.DongManHinhCho();
            Module_HopThoaiViTriSai.Hien(AppContext.BaseDirectory, mucLa.Take(SoMucLaHienThi).ToList(), mucLa.Count, AdminContact);
            return false;
        }
        /// <summary>true = đã có key hợp lệ cho máy này (sẵn có, hoặc vừa cài qua Form_CapKhoa).</summary>
        private static bool DamBaoCoKhoaBaoMat()
        {
            if (Module_TepKhoa.Nap() != null) return true;
            WriteFallbackLog("Cần cấp khóa bảo mật", Module_TepKhoa.LoiGanNhat ?? "Máy chưa có key.");
            Module_KhoiDongLai.DongManHinhCho();
            using var form = new Form_CapKhoa(AdminContact);
            return form.ShowDialog() == DialogResult.OK;
        }
        private static void ShowKeyFileFailure()
        {
            MessageBox.Show(
                Module_TepKhoa.ThongBaoThieuKhoa() + $"\n\nNếu cần hỗ trợ, vui lòng liên hệ {AdminContact}.",
                "Thiếu khóa bảo mật",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        /// <summary>
        /// Báo thư mục dữ liệu không tạo/ghi được (Module_DanduongGPS.KiemTraQuyenGhiThuMucDuLieu). true = đã hiện hộp báo.
        /// Hay gặp nhất: bộ cài đặt vào Program Files, phần mềm chạy bằng tài khoản thường (hoặc chưa "Run as administrator")
        /// => mọi lần lưu CSDL đều lỗi "readonly database" / "Access denied" khó hiểu.
        /// </summary>
        private static bool ShowEnvironmentWarning()
        {
            try
            {
                string? canhBao = Module_DanduongGPS.CanhBaoMoiTruong;
                if (string.IsNullOrEmpty(canhBao) || !canhBao.Contains("thư mục dữ liệu", StringComparison.OrdinalIgnoreCase)) return false;
                HienThongBaoXanh("Cảnh báo quyền ghi", "Cảnh báo quyền ghi", "Phần mềm không ghi được vào thư mục dữ liệu",
                    canhBao + "\n\n" +
                    "Mọi thay đổi (nhập liệu, cài đặt, sao lưu) sẽ KHÔNG lưu được.\n" +
                    "Khắc phục (chọn 1 cách):\n" +
                    "• Cài lại phần mềm vào thư mục ngoài \"Program Files\" (ví dụ D:\\PhanMemThiDua2026), hoặc\n" +
                    "• Nhờ quản trị máy cấp quyền Sửa (Modify) cho thư mục phần mềm, hoặc\n" +
                    "• Bấm chuột phải biểu tượng phần mềm → Run as administrator.\n\n" +
                    $"Nếu cần hỗ trợ, vui lòng liên hệ {AdminContact}.",
                    "Đã hiểu", MessageBoxIcon.Warning);
                return true;
            }
            catch (Exception ex)
            {
                LogException("ShowEnvironmentWarning", ex);
                return false;
            }
        }
        private static void ShowDatabaseRecoveryWarning()
        {
            try
            {
                var canhBao = Module_KhoiTaoCSDL.CanhBaoKhoiPhucCSDL;
                if (canhBao.Count == 0 || Module_ManifestCSDL.DangChayMoiTruongPhatTrien()) return;   // chạy thử trong Visual Studio: không hiện cảnh báo
                if (!canhBao.Any(x => x.StartsWith("csdl1.db", StringComparison.OrdinalIgnoreCase)))
                {
                    Module_ManifestCSDL.ThemCanhBaoKhoiPhuc(canhBao);
                    return;
                }
                HienThongBaoXanh("Cảnh báo dữ liệu", "Cảnh báo dữ liệu", "Tệp cơ sở dữ liệu bị mất hoặc hỏng",
                    "Phần mềm phát hiện tệp cơ sở dữ liệu bị mất hoặc hỏng và đã tự xử lý để có thể khởi động:\n\n" +
                    "• " + string.Join("\n• ", canhBao) + "\n\n" +
                    "Dữ liệu đang hiển thị có thể KHÔNG phải dữ liệu làm việc gần nhất.\n" +
                    "Khắc phục: vào Cài đặt → Khôi phục CSDL và chọn bản sao lưu gần nhất trong danh sách.\n\n" +
                    $"Nếu cần hỗ trợ, vui lòng liên hệ {AdminContact}.",
                    "Đã hiểu", MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                LogException("Hiện cảnh báo khôi phục CSDL", ex);
            }
        }
        private static void ShowStartupFailure()
        {
            HienThongBaoXanh("Thông báo sự cố không hồi đáp", "Sự cố không hồi đáp", "Phần mềm chưa thể khởi động",
                "Tình trạng: Thiếu CSDL khởi động hoặc thư viện hệ thống\n\n" +
                "Lỗi: Không thể kết nối cơ sở dữ liệu hoặc cấu hình không hợp lệ.\n\n" +
                "Khắc phục: Vui lòng đóng phần mềm và mở lại để hệ thống khôi phục lại cấu hình mặc định.\n\n" +
                $"Nếu lỗi vẫn tiếp diễn, vui lòng liên hệ {AdminContact}.",
                "Đóng", MessageBoxIcon.Error);
        }
        /// <summary>Hộp thoại tông xanh lá lúc khởi động; không dựng được (thiếu thư viện/font) thì quay về MessageBox.</summary>
        private static void HienThongBaoXanh(string tieuCuaSo, string tieuDe, string dongPhu, string noiDung,
            string chuNut, MessageBoxIcon bieuTuongDuPhong, int rong = 620)
        {
            Module_KhoiDongLai.DongManHinhCho();
            try
            {
                Module_HopThoaiXanhLa.Hien(null, tieuCuaSo, tieuDe, dongPhu, noiDung, chuNut, rong);
            }
            catch (Exception ex)
            {
                LogException("Dựng hộp thoại: " + tieuCuaSo, ex);
                MessageBox.Show(noiDung, tieuCuaSo, MessageBoxButtons.OK, bieuTuongDuPhong);
            }
        }
        //  TÁC VỤ NỀN
        // Hẹn giờ ở lần Idle đầu tiên (sau khi Form1_1_HeThong_DangNhap đã dựng xong), chờ thêm một nhịp
        // BackgroundStartDelayMs để không tranh CPU/đĩa với Form1_1_HeThong_DangNhap, rồi chạy TUẦN TỰ trong
        // một task duy nhất -> không tranh writer SQLite với Form1_1_HeThong_DangNhap và các bước không giẫm
        // chân nhau. Khi thoát app, token bị hủy nên các bước chưa chạy sẽ được bỏ qua.
        private static void ScheduleBackgroundMaintenance()
        {
            EventHandler? onFirstIdle = null;
            onFirstIdle = (_, _) =>
            {
                Application.Idle -= onFirstIdle;
                _backgroundTask = Task.Run(() => RunBackgroundMaintenanceAsync(ShutdownCts.Token));
            };
            Application.Idle += onFirstIdle;
        }
        private static async Task RunBackgroundMaintenanceAsync(CancellationToken ct)
        {
            try
            {
                await Task.Delay(BackgroundStartDelayMs, ct).ConfigureAwait(false);
                // Việc nặng đã chuyển khỏi đường khởi động: băm SHA-256 kho lõi,
                // đồng bộ 2 chiều thư mục công cụ/hướng dẫn, khóa ReadOnly.
                // YÊU CẦU: Module_KhoiTaoCSDL phải có hàm public static void BaoTriSauKhoiDong().
                RunBackgroundStep(ct, "Tuần tra & đồng bộ CSDL",
                    () => Module_KhoiTaoCSDL.BaoTriSauKhoiDong());
                // Ô csdl1 còn định dạng cũ (nâng cấp phần mềm, vừa khôi phục/chuyển giao CSDL cũ) => chuyển sang v6; đã xong thì chỉ đọc
                RunBackgroundStep(ct, "Nâng cấp mã hóa csdl1",
                    () => Module_BaoMatAES.NangCapCSDL1(Module_DanduongGPS.DuongDanCSDL1));
                RunBackgroundStep(ct, "Xóa bảng nhập tạm còn sót",
                    () => Module_BangNhapTam.XoaConSot(Module_DanduongGPS.DuongDanCSDL2));
                // Sau bước phục hồi CSDL: lối tắt ngoài Desktop theo đúng chế độ + năm đang lưu
                RunBackgroundStep(ct, "Tạo, đặt tên lối tắt Desktop", Module_LoiTatDesktop.CapNhatNgam);
                RunBackgroundStep(ct, "Chính sách làm sạch",
                    () => Module_KhoiTaoCSDL.ChinhSachLamSach());
                RunBackgroundStep(ct, "Biểu tượng thư mục phần mềm", Module_HeThong.CapNhatBieuTuongThuMucPhanMem);
                RunBackgroundStep(ct, "Đồng bộ Hướng dẫn sử dụng", () =>
                {
                    Module_HuongDanSuDung.SyncMasterVersion();
                    Module_HuongDanSuDung.UpdateLocal();
                });
                RunBackgroundStep(ct, "Dọn nhật ký cũ", PruneOldFallbackLogs);
            }
            catch (OperationCanceledException)
            {
                // Ứng dụng đang đóng: bỏ qua các bước còn lại.
            }
            catch (Exception ex)
            {
                LogException("Tác vụ nền thất bại", ex);
            }
        }
        private static void RunBackgroundStep(CancellationToken ct, string stepName, Action action)
        {
            if (ct.IsCancellationRequested) return;
            // Người dùng đang bấm Đăng nhập (BCrypt + dựng Form1_5_HeThong_KhungChinh): nhường CPU/đĩa, xong rồi mới chạy bước kế tiếp.
            using (Module_DoHieuNang.Khoang("Bảo trì nền nhường đăng nhập trước bước: " + stepName))
                Module_UuTienDangNhap.NhuongNen(ct);
            if (ct.IsCancellationRequested) return;
            // Chế độ "nền" của Windows cho riêng luồng này: hạ cả ưu tiên CPU lẫn ưu tiên I/O đĩa/bộ nhớ trong lúc chạy bước
            // (băm SHA-256 kho lõi, đồng bộ thư mục... rất nặng đĩa, nhất là máy có phần mềm diệt virus quét từng lần mở tệp).
            // BEGIN/END phải cùng một luồng -> bước chạy ĐỒNG BỘ giữa hai lệnh, không có await ở giữa.
            bool cheDoNen = false;
            try { cheDoNen = SetThreadPriority(GetCurrentThread(), THREAD_MODE_BACKGROUND_BEGIN); }
            catch { /* không hỗ trợ -> chạy ưu tiên thường như cũ */ }
            try
            {
                using (Module_DoHieuNang.Khoang("Bảo trì nền: " + stepName))
                    RunNonCritical(stepName, action);
            }
            finally
            {
                if (cheDoNen)
                {
                    try { SetThreadPriority(GetCurrentThread(), THREAD_MODE_BACKGROUND_END); }
                    catch { }
                }
            }
        }
        [DllImport("kernel32.dll")]
        private static extern IntPtr GetCurrentThread();
        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool SetThreadPriority(IntPtr hThread, int nPriority);
        private const int THREAD_MODE_BACKGROUND_BEGIN = 0x00010000;
        private const int THREAD_MODE_BACKGROUND_END = 0x00020000;
        // Chạy một bước KHÔNG bắt buộc: lỗi được ghi nhật ký, ứng dụng vẫn chạy tiếp.
        // Bước nào chạy quá SlowStepThresholdMs sẽ được ghi vào file log để dễ tìm điểm nghẽn.
        private static void RunNonCritical(string stepName, Action action)
        {
            long start = Stopwatch.GetTimestamp();
            try
            {
                action();
            }
            catch (Exception ex)
            {
                LogException($"Bước không bắt buộc thất bại: {stepName}", ex);
            }
            finally
            {
                double ms = Stopwatch.GetElapsedTime(start).TotalMilliseconds;
                if (ms > SlowStepThresholdMs)
                    WriteFallbackLog("Bước chạy chậm", $"{stepName}: {ms:F0} ms");
            }
        }
        //  SINGLE INSTANCE
        // Tên mutex xác định (cùng máy -> cùng tên) để các tiến trình nhận ra nhau.
        private static string BuildMutexName(string purpose)
        {
            try
            {
                string raw = $"{Environment.MachineName}|PMTD2026_SALT_SECURE|{purpose}";
                byte[] hash = SHA256.HashData(Encoding.UTF8.GetBytes(raw));
                return @"Local\" + Convert.ToHexString(hash, 0, 16); // 16 byte đầu = 32 ký tự hex
            }
            catch
            {
                return $@"Local\PMTD2026_FB_{purpose}";
            }
        }
        /// <summary>
        /// Máy dev (MEOCAM) cho chạy tối đa 3 instance, máy người dùng chỉ 1.
        /// </summary>
        private static bool AcquireInstanceLock()
        {
            bool isDeveloper = string.Equals(
                Environment.MachineName,
                DeveloperComputerName,
                StringComparison.OrdinalIgnoreCase);
            int maxInstances = isDeveloper ? MaxInstancesOnDeveloper : MaxInstancesOnClient;
            for (int slot = 1; slot <= maxInstances; slot++)
            {
                Mutex? mutex = null;
                try
                {
                    // Tạo mutex KHÔNG sở hữu, rồi xin quyền bằng WaitOne: luôn giữ được
                    // tham chiếu để giải phóng đúng, kể cả khi gặp AbandonedMutexException.
                    mutex = new Mutex(initiallyOwned: false, name: $"{AppMutexName}_Slot{slot}");
                    bool acquired;
                    try
                    {
                        acquired = mutex.WaitOne(0);
                    }
                    catch (AbandonedMutexException)
                    {
                        // Tiến trình giữ slot trước đó đã crash -> quyền sở hữu chuyển sang ta.
                        acquired = true;
                    }
                    if (acquired)
                    {
                        _appMutex = mutex;
                        return true;
                    }
                }
                catch (UnauthorizedAccessException ex)
                {
                    // Slot do tiến trình khác quyền giữ (vd: bản Run as Admin) -> coi như bận.
                    WriteFallbackLog("Không thể truy cập Mutex phiên bản", ex.ToString());
                }
                catch (Exception ex)
                {
                    WriteFallbackLog("Lỗi kiểm soát phiên bản", ex.ToString());
                }
                mutex?.Dispose(); // slot bận, thử slot kế tiếp
            }
            return false;
        }
        // Mutex phụ để nhiều lần bấm mở app không bật chồng nhiều hộp thoại thông báo.
        private static void ShowSingleInstanceMessage()
        {
            using var msgMutex = new Mutex(initiallyOwned: false, name: MsgMutexName);
            bool acquired;
            try
            {
                acquired = msgMutex.WaitOne(0);
            }
            catch (AbandonedMutexException)
            {
                acquired = true;
            }
            if (!acquired) return; // đã có hộp thoại khác đang hiện
            try
            {
                HienThongBaoXanh("Thông báo", "Phần mềm đang chạy", "Không cần mở thêm lần nữa",
                    "Phần mềm hiện đang chạy trong hệ thống.", "Đã hiểu", MessageBoxIcon.Information, rong: 480);
            }
            finally
            {
                msgMutex.ReleaseMutex();
            }
        }
        //  XỬ LÝ LỖI TOÀN CỤC
        private static void ConfigureGlobalExceptionHandlers()
        {
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            // Lỗi trên UI thread
            Application.ThreadException += (_, e) => HandleUiThreadException(e.Exception);
            // Lỗi trên thread nền: CLR sẽ đóng tiến trình sau handler này.
            AppDomain.CurrentDomain.UnhandledException += (_, e) =>
            {
                var ex = e.ExceptionObject as Exception;
                if (LaLoiPostVaoFormDaDong(ex))
                {
                    // Tiếp nối await bị gửi về form đã đóng (thường gặp lúc thoát app): vô hại, chỉ ghi nhật ký.
                    LogException("Cảnh báo (bỏ qua) - tiếp nối async gửi vào form đã đóng", ex);
                    GiuLuongNenKhongCho(e.IsTerminating);
                    return;
                }
                if (Module_ThoatAnToan.DangThoat)
                {
                    // Phần mềm đang chủ động thoát (vd. khởi động lại để áp dụng giao diện): lỗi của tác vụ nền còn dở là vô hại,
                    // tiến trình sắp kết thúc => chỉ ghi nhật ký, không bật hộp thoại chớp nhoáng.
                    LogException("Cảnh báo (bỏ qua) - lỗi luồng nền trong lúc thoát", ex);
                    GiuLuongNenKhongCho(e.IsTerminating);
                    return;
                }
                LogException("Fatal Error", ex);
                ShowErrorDialogOnce("Lỗi Hệ Thống", ex?.Message ?? "Ứng dụng buộc phải đóng.");
            };
            // Task bị bỏ quên không await: ghi log rồi đánh dấu đã quan sát.
            TaskScheduler.UnobservedTaskException += (_, e) =>
            {
                LogException("Unobserved Task Exception", e.Exception);
                e.SetObserved();
            };
        }
        /// <summary>
        /// Chỉ "return" khỏi UnhandledException thì CLR VẪN đánh sập tiến trình (Windows ghi sự cố ".NET Runtime", có máy hiện
        /// hộp báo lỗi). Với lỗi vô hại trên luồng NỀN: giữ luồng đó đứng yên tại đây, tiến trình tự kết thúc bình thường
        /// khi luồng chính thoát (đường thoát dứt khoát còn có chốt chặn tự tắt sau vài giây).
        /// </summary>
        private static void GiuLuongNenKhongCho(bool seKetThucTienTrinh)
        {
            if (seKetThucTienTrinh && Thread.CurrentThread.IsBackground)
                Thread.Sleep(Timeout.Infinite);
        }
        private static bool LaLoiPostVaoFormDaDong(Exception? ex)
            => ex is InvalidOperationException
               && ex.Message.Contains("window handle has been created", StringComparison.OrdinalIgnoreCase)
               && ((ex.StackTrace?.Contains("WindowsFormsSynchronizationContext.Post", StringComparison.Ordinal) ?? false)
                   // Cùng loại lỗi nhưng đi qua đường tiếp nối await khác (nhật ký 23/11/2026 ghi nhầm thành "Fatal Error")
                   || (ex.StackTrace?.Contains("SynchronizationContextAwaitTaskContinuation.PostAction", StringComparison.Ordinal) ?? false));
        private static void HandleUiThreadException(Exception ex)
        {
            LogException("UI Error", ex);
            // Chống vòng lặp lỗi (vd: lỗi trong OnPaint sẽ bắn lại liên tục).
            long now = Environment.TickCount64;
            if (now - _uiErrorWindowStart > UiErrorBurstWindowMs)
            {
                _uiErrorWindowStart = now;
                _uiErrorCount = 0;
            }
            if (++_uiErrorCount >= UiErrorBurstLimit)
            {
                ShowErrorDialogOnce("Lỗi nghiêm trọng",
                    "Phát hiện lỗi giao diện lặp lại liên tục. Ứng dụng sẽ đóng để bảo vệ dữ liệu.");
                try { Module_NhatKy.FlushQueueToDatabase(); } catch { }
                Environment.Exit(ExitFatal);
                return;
            }
            ShowErrorDialogOnce("Lỗi Giao Diện", ex.Message);
        }
        private static void HandleFatalError(Exception ex)
        {
            LogException("Crash", ex);
            try
            {
                MessageBox.Show(
                    "Lỗi nghiêm trọng. Ứng dụng sẽ đóng để bảo vệ dữ liệu.\n\n" +
                    "Chi tiết kỹ thuật đã được ghi lại để hỗ trợ khắc phục.",
                    "Fatal Error", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
            catch { }
        }
        // Chỉ cho phép MỘT hộp thoại lỗi tại một thời điểm.
        private static void ShowErrorDialogOnce(string title, string message)
        {
            if (Interlocked.CompareExchange(ref _errorDialogOpen, 1, 0) != 0)
                return;
            try
            {
                MessageBox.Show(
                    $"Chi tiết lỗi: {message}\n\nThông tin kỹ thuật đã được ghi vào nhật ký.",
                    title, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch { }
            finally
            {
                Interlocked.Exchange(ref _errorDialogOpen, 0);
            }
        }
        //  NHẬT KÝ (2 TẦNG: CSDL + FILE DỰ PHÒNG)
        private static void SafeLog(string user, string action, string note)
        {
            try { Module_NhatKy.GhiNhatKy(user, action, note); } catch { }
        }
        // Ghi cả CSDL (message ngắn) lẫn file dự phòng (stack trace đầy đủ).
        // File dự phòng sống sót cả khi CSDL chưa sẵn sàng hoặc hỏng.
        private static void LogException(string action, Exception? ex)
        {
            WriteFallbackLog(action, ex?.ToString() ?? "Unknown");
            SafeLog("SYSTEM", action, ex?.Message ?? "Unknown");
        }
        private static void WriteFallbackLog(string title, string detail)
            => Module_NhatKyNhaPhatTrien.GhiTep("error",
                $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}] {title}{Environment.NewLine}" +
                $"{detail}{Environment.NewLine}{Environment.NewLine}");
        private static void PruneOldFallbackLogs()
        {
            Module_NhatKyNhaPhatTrien.DonDep(LogRetentionDays);
            Module_NhatKyNhaPhatTrien.ChuyenDuLieuCuTuAppData();
        }
        //  DỌN DẸP & TIỆN ÍCH HỆ THỐNG
        private static void CleanupResources(bool isPrimary)
        {
            // 1. Báo tác vụ nền dừng (bước chưa chạy sẽ bị bỏ qua), rồi chờ bước đang chạy
            //    (nếu có) hoàn tất tối đa vài giây để không bị kill giữa chừng khi ghi CSDL.
            Module_DoHieuNang.KetThuc("thoát phần mềm", dongBo: true);   // phiên đo còn dở (nếu có) vẫn được ghi báo cáo
            try { ShutdownCts.Cancel(); } catch { }
            try { _backgroundTask?.Wait(BackgroundShutdownWaitMs); } catch { }
            // 2. Xả hàng đợi nhật ký xuống CSDL.
            try
            {
                Module_NhatKy.FlushQueueToDatabase();
            }
            catch (Exception ex)
            {
                WriteFallbackLog("Xả nhật ký thất bại", ex.ToString());
            }
            // 2b. Chốt manifest CSDL khi còn giữ mutex (bản mở lại không được đọc CSDL giữa chừng)
            if (isPrimary) Module_ManifestCSDL.ChotKhiThoat();
            // 3. Giải phóng mutex (đúng thread đã sở hữu - Main thread).
            Mutex? mutex = _appMutex;
            _appMutex = null;
            if (mutex is null) return;
            if (isPrimary)
            {
                try { mutex.ReleaseMutex(); } catch { }
            }
            mutex.Dispose();
        }
    }
}
