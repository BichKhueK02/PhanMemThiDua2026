// TÓM TẮT MODULE Module_NhatKy (tự sinh bằng công cụ quét Roslyn E:\25. TomTatModule, không sửa tay, chạy lại công cụ để cập nhật)
// Khai báo: Module_NhatKy (static class)
// Được dùng ở 69 tệp: 51 form, 17 module, 1 tệp khác.
//    Các form gọi: Form1_1_HeThong_DangNhap, Form1_2_HeThong_DangKyTaiKhoan, Form1_3_HeThong_QuenMatKhau, Form1_5_HeThong_KhungChinh,
//       Form1_6_HeThong_TrangChu, Form1_7_HeThong_ThongTinNguoiDung, Form1_8_HeThong_TaiKhoanDaDangKy, Form1_9_HeThong_NhatKy,
//       Form2_2_PhanLoai_DanhSach, Form2_3_PhanLoai_NhapCBCS, Form2_5_PhanLoai_LamMoiKetQua, Form2_6_PhanLoai_XuatSangThongKe,
//       Form2_10_PhanLoai_CBCSTrongDienQuanLy, Form2_11_PhanLoai_TraCuuThiDuaGanDay, Form3_2_ThiDua_CaNhan, Form3_3_ThiDua_TapThe,
//       Form3_4_ThiDua_CaNhanNamCu, Form3_5_ThiDua_TapTheNamCu, Form3_6_ThiDua_XemTapTheNamCu, Form3_7_ThiDua_HoSoCBCS, Form3_8_ThiDua_KetQuaTuan,
//       Form3_9_ThiDua_TinhPhanLoaiThang, Form3_10_ThiDua_XuatExcelTinhToan, Form3_11_ThiDua_XoaDuLieuThang, Form3_12_ThiDua_XoaThongKeNangCao,
//       Form3_13_ThiDua_DongBoNamTruoc, Form4_2_KhenThuong_CaNhan, Form4_3_KhenThuong_TapThe, Form4_4_KhenThuong_CaNhanNamCu,
//       Form4_5_KhenThuong_TapTheNamCu, Form4_6_KhenThuong_ChiTiet, Form5_2_BaNhat_QuanLy, Form5_3_BaNhat_SoVang, Form5_4_BaNhat_TomTatThanhTich,
//       Form6_1_CaiDat_TrangChinh, Form6_2_CaiDat_DanhSachDonVi, Form6_3_CaiDat_DonViTrucThuoc, Form6_5_CaiDat_ChiHuyKyDuyet,
//       Form6_6_CaiDat_TinhThanhPho, Form6_7_CaiDat_LichXet, Form6_8_CaiDat_TyLeQuyDinhE29, Form6_9_CaiDat_TyLeBanChiHuy, Form6_10_CaiDat_TyLeBaNhat,
//       Form6_11_CaiDat_TyLeXetThiDuaNam, Form6_12_CaiDat_BoQuaCanhBaoTyLe, Form6_13_CaiDat_PhienBanVaLienHe, Form6_14_CaiDat_GoCaiDat,
//       Form7_1_CongCu_SucKhoeCSDL, Form7_2_CongCu_CauHinhCSDL, Form7_3_CongCu_ChuyenGiaoDuLieu, Form7_4_CongCu_XuatTepPdf
//    Các module gọi: Module_BaNhat, Module_BaoVeDuLieu, Module_DanduongGPS, Module_GiaoDien_1_9_HeThong_NhatKy, Module_HeThong,
//       Module_HoTroLuuDataTheoNamCu, Module_KhoiTaoCSDL, Module_ManifestCSDL, Module_NapKetQuaTuDonVi, Module_QuyetDinhThiDua,
//       Module_SaoLuuKhoiPhucKhenThuong, Module_ThiDuaTapThe, Module_ThoatAnToan, Module_TrangThaiHeThong, Module_XuatBienBan,
//       Module_XuatNhapDuLieuThiDua, Module_XuatPhanLoai
//    Tệp khác gọi: Program
//    (Module dùng rộng: mỗi mục dưới đây chỉ ghi tên tệp gọi; tìm hàm gọi cụ thể bằng Find All References / Shift+F12.)
// 1. Hàm DamBaoBangTuDongXoa được gọi ở 2 tệp: Form1_9_HeThong_NhatKy, Form6_1_CaiDat_TrangChinh
// 2. Hàm DocNhatKyTho được gọi ở 1 tệp: Form1_9_HeThong_NhatKy
// 3. Hàm DocVaNapStatusLabelNhatKy được gọi ở 1 tệp: Form1_9_HeThong_NhatKy
// 4. Hàm FlushQueueToDatabase được gọi ở 1 tệp: Program
// 5. Hàm GhiNhatKy được gọi ở 67 tệp: Form1_1_HeThong_DangNhap, Form1_2_HeThong_DangKyTaiKhoan, Form1_3_HeThong_QuenMatKhau,
//       Form1_5_HeThong_KhungChinh, Form1_6_HeThong_TrangChu, Form1_7_HeThong_ThongTinNguoiDung, Form1_8_HeThong_TaiKhoanDaDangKy,
//       Form1_9_HeThong_NhatKy, Form2_2_PhanLoai_DanhSach, Form2_3_PhanLoai_NhapCBCS, Form2_5_PhanLoai_LamMoiKetQua, Form2_6_PhanLoai_XuatSangThongKe,
//       Form2_10_PhanLoai_CBCSTrongDienQuanLy, Form2_11_PhanLoai_TraCuuThiDuaGanDay, Form3_2_ThiDua_CaNhan, Form3_3_ThiDua_TapThe,
//       Form3_4_ThiDua_CaNhanNamCu, Form3_5_ThiDua_TapTheNamCu, Form3_6_ThiDua_XemTapTheNamCu, Form3_7_ThiDua_HoSoCBCS, Form3_8_ThiDua_KetQuaTuan,
//       Form3_9_ThiDua_TinhPhanLoaiThang, Form3_10_ThiDua_XuatExcelTinhToan, Form3_11_ThiDua_XoaDuLieuThang, Form3_12_ThiDua_XoaThongKeNangCao,
//       Form3_13_ThiDua_DongBoNamTruoc, Form4_2_KhenThuong_CaNhan, Form4_3_KhenThuong_TapThe, Form4_4_KhenThuong_CaNhanNamCu,
//       Form4_5_KhenThuong_TapTheNamCu, Form4_6_KhenThuong_ChiTiet, Form5_2_BaNhat_QuanLy, Form5_3_BaNhat_SoVang, Form5_4_BaNhat_TomTatThanhTich,
//       Form6_1_CaiDat_TrangChinh, Form6_2_CaiDat_DanhSachDonVi, Form6_3_CaiDat_DonViTrucThuoc, Form6_5_CaiDat_ChiHuyKyDuyet,
//       Form6_6_CaiDat_TinhThanhPho, Form6_7_CaiDat_LichXet, Form6_8_CaiDat_TyLeQuyDinhE29, Form6_9_CaiDat_TyLeBanChiHuy, Form6_10_CaiDat_TyLeBaNhat,
//       Form6_11_CaiDat_TyLeXetThiDuaNam, Form6_12_CaiDat_BoQuaCanhBaoTyLe, Form6_13_CaiDat_PhienBanVaLienHe, Form6_14_CaiDat_GoCaiDat,
//       Form7_1_CongCu_SucKhoeCSDL, Form7_2_CongCu_CauHinhCSDL, Form7_3_CongCu_ChuyenGiaoDuLieu, Form7_4_CongCu_XuatTepPdf, Program, Module_BaNhat,
//       Module_BaoVeDuLieu, Module_DanduongGPS, Module_HeThong, Module_HoTroLuuDataTheoNamCu, Module_KhoiTaoCSDL, Module_ManifestCSDL,
//       Module_NapKetQuaTuDonVi, Module_QuyetDinhThiDua, Module_SaoLuuKhoiPhucKhenThuong, Module_ThiDuaTapThe, Module_TrangThaiHeThong,
//       Module_XuatBienBan, Module_XuatNhapDuLieuThiDua, Module_XuatPhanLoai
// 6. Hàm HienThiHuongDanFormNhatKy được gọi ở 2 tệp: Form1_9_HeThong_NhatKy, Module_GiaoDien_1_9_HeThong_NhatKy
// 7. Hàm MaHoaDongDichVuGhi được gọi ở 1 tệp: Program
// 8. Sự kiện OnNhatKyDaThayDoi được dùng ở 1 tệp: Form1_9_HeThong_NhatKy
// 9. Hàm TaoBangNhatKy được gọi ở 1 tệp: Program
// 10. Hàm XaHetNhatKy được gọi ở 3 tệp: Form1_5_HeThong_KhungChinh, Form6_1_CaiDat_TrangChinh, Module_ThoatAnToan
// 11. Hàm XaVaKhoaNhatKy được gọi ở 1 tệp: Module_ManifestCSDL
// HẾT TÓM TẮT MODULE Module_NhatKy

///Phiên bản 2
//using Microsoft.Data.Sqlite;
//using System.Collections.Concurrent;
//using System.Diagnostics;
//using static PhanMemThiDua2026.Form1_9_HeThong_NhatKy;
//namespace PhanMemThiDua2026
//{
//    internal static class Module_NhatKy
//    {
//        private static readonly ConcurrentQueue<LogItem> _logQueue = new();
//        private static readonly CancellationTokenSource _cts = new();
//        private static int _isFlushing = 0;
//        private const int MAX_BATCH_SIZE = 500;
//        // CSDL bị khóa lâu / hỏng: hàng đợi không được phình mãi, đầy thì bỏ dòng cũ nhất
//        private const int MAX_HANG_DOI = 20_000;
//        private const int NGUONG_CANH_BAO_HANG_DOI = MAX_HANG_DOI * 8 / 10;
//        // Không để mất nhật ký âm thầm: đếm dòng bị bỏ và báo vào error-*.log (mỗi đợt nghẽn/lỗi chỉ báo 1 lần, không gây "bão" nhật ký)
//        private static long _soDongBiBo;
//        private static int _daBaoHangDoiGanDay;
//        private static int _daBaoLoiGhi;
//        // Lô đã lấy khỏi hàng đợi nhưng CHƯA commit được => lượt xả sau ghi lại. Chỉ gán khi đang giữ _isFlushing.
//        private static volatile List<LogItem>? _loChuaGhi;
//        private static bool CoDongChoGhi => _loChuaGhi != null || !_logQueue.IsEmpty;
//        private static long _flushCounter = 0;
//        // 3) MACHINE ID (LƯU VÀO SQLITE, KHÔNG DÙNG FILE)
//        private static readonly Lock _lockMachineId = new();
//        private static string? _cachedMachineId;
//        // 1) CẤU HÌNH CSDL
//        private static string DuongDanCSDL
//        {
//            get
//            {
//                string path = Module_DanduongGPS.DuongDanCSDL3;
//                if (string.IsNullOrWhiteSpace(path))
//                    throw new InvalidOperationException("Chưa cấu hình đường dẫn CSDL nhật ký.");
//                return path;
//            }
//        }
//        // Pooling=false: Dispose = đóng hẳn tệp. Có pool thì csdl3.db (và -wal/-shm) bị giữ khóa suốt phiên, làm sao lưu / khôi phục / VACUUM
//        // báo "tệp đang được sử dụng" trên một số máy (diệt virus, ổ mạng, Windows cũ). Mở lại tệp SQLite chỉ tốn ~1 ms.
//        private static string ConnectionString => new SqliteConnectionStringBuilder
//        {
//            DataSource = DuongDanCSDL,
//            Pooling = false
//        }.ToString();
//        /// <summary>
//        /// Kết nối ghi nhật ký. synchronous / temp_store là thiết lập THEO KẾT NỐI (chỉ journal_mode=WAL lưu trong tệp), nên đặt lại mỗi lần mở:
//        /// mặc định FULL ép ghi đĩa mỗi lô (750 ms). Chỉ hạ NORMAL khi tệp đang ở WAL (an toàn khi mất điện); chế độ khác giữ FULL.
//        /// </summary>
//        private static SqliteConnection MoKetNoiGhi()
//        {
//            var conn = new SqliteConnection(ConnectionString);
//            try
//            {
//                conn.Open();
//                using var cmd = conn.CreateCommand();
//                cmd.CommandText = "PRAGMA journal_mode;";
//                if (string.Equals(cmd.ExecuteScalar() as string, "wal", StringComparison.OrdinalIgnoreCase))
//                {
//                    cmd.CommandText = "PRAGMA synchronous=NORMAL; PRAGMA temp_store=MEMORY;";
//                    cmd.ExecuteNonQuery();
//                }
//                return conn;
//            }
//            catch
//            {
//                conn.Dispose();
//                throw;
//            }
//        }
//        // 2) HÀNG ĐỢI GHI LOG (CHỐNG LAG UI)
//        //Tối ưu hiệu năng
//        private static readonly Lock _lockTaiKhoan = new();
//        private static string? _cachedTaiKhoanAdmin;
//        private static DateTime _lastTaiKhoanRefresh = DateTime.MinValue;
//        private static readonly TimeSpan _taiKhoanCacheTime = TimeSpan.FromMinutes(10);
//        private static int _backgroundWorkerStarted = 0;
//        public static event Action? OnNhatKyDaThayDoi;
//        private struct LogItem
//        {
//            public string ThoiGian;
//            public string TaiKhoan;
//            public string HanhDong;
//            public string GhiChu;
//        }
//        private static string GetMachineID()
//        {
//            if (!string.IsNullOrEmpty(_cachedMachineId))
//                return _cachedMachineId;
//            lock (_lockMachineId)
//            {
//                if (!string.IsNullOrEmpty(_cachedMachineId))
//                    return _cachedMachineId;
//                try
//                {
//                    using var conn = new SqliteConnection(ConnectionString);
//                    conn.Open();
//                    // Đọc từ CSDL
//                    using var cmdGet = conn.CreateCommand();
//                    cmdGet.CommandText = "SELECT Value FROM SystemInfo WHERE Key = 'MACHINE_ID' LIMIT 1;";
//                    var result = cmdGet.ExecuteScalar();
//                    if (result != null && result != DBNull.Value)
//                    {
//                        _cachedMachineId = result.ToString();
//                    }
//                    else
//                    {
//                        // Sinh mới và lưu vào CSDL
//                        _cachedMachineId = Guid.NewGuid().ToString();
//                        using var cmdInsert = conn.CreateCommand();
//                        cmdInsert.CommandText = "INSERT INTO SystemInfo (Key, Value) VALUES ('MACHINE_ID', $Value);";
//                        cmdInsert.Parameters.AddWithValue("$Value", _cachedMachineId);
//                        cmdInsert.ExecuteNonQuery();
//                    }
//                }
//                catch
//                {
//                    // Fallback
//                    _cachedMachineId = Guid.NewGuid().ToString();
//                }
//                return _cachedMachineId!;   // try gán từ CSDL, catch gán Guid mới => luôn có giá trị
//            }
//        }
//        public static void TaoBangNhatKy()
//        {
//            // Tạo thư mục nếu chưa có
//            string dir = Path.GetDirectoryName(DuongDanCSDL) ?? "";
//            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
//            {
//                Directory.CreateDirectory(dir);
//            }
//            using var conn = new SqliteConnection(ConnectionString);
//            conn.Open();
//            // BẬT TỐI ƯU HÓA SQLITE (RẤT QUAN TRỌNG)
//            using var pragma = conn.CreateCommand();
//            pragma.CommandText = @"
//                PRAGMA journal_mode=WAL;
//                PRAGMA synchronous=NORMAL;
//                PRAGMA temp_store=MEMORY;
//                PRAGMA busy_timeout=5000;
//            ";
//            pragma.ExecuteNonQuery();
//            // Tạo bảng SystemInfo và NhatKyUngDung
//            using var cmd = conn.CreateCommand();
//            cmd.CommandText = @"
//                CREATE TABLE IF NOT EXISTS SystemInfo (
//                    Key TEXT PRIMARY KEY,
//                    Value TEXT
//                );
//                CREATE TABLE IF NOT EXISTS NhatKyUngDung (
//                    ID INTEGER PRIMARY KEY AUTOINCREMENT,
//                    ThoiGian TEXT NOT NULL,
//                    TenMay TEXT,
//                    ID_CPU TEXT,
//                    TaiKhoan TEXT,
//                    HanhDong TEXT,
//                    GhiChu TEXT
//                );
//            ";
//            cmd.ExecuteNonQuery();
//            // Khởi chạy tiến trình xả log ngầm
//            if (Interlocked.Exchange(ref _backgroundWorkerStarted, 1) == 0)
//            {
//                Task.Run(() => BackgroundFlushLoop(_cts.Token));
//            }
//        }
//        // 6) RESOLVE TÀI KHOẢN (GIỮ NGUYÊN)
//        private static string ResolveTaiKhoan(string taiKhoan)
//        {
//            if (!string.IsNullOrWhiteSpace(taiKhoan) &&
//                !taiKhoan.Equals("SYSTEM", StringComparison.OrdinalIgnoreCase))
//            {
//                return taiKhoan;
//            }
//            try
//            {
//                lock (_lockTaiKhoan)
//                {
//                    bool needRefresh =
//                        string.IsNullOrWhiteSpace(_cachedTaiKhoanAdmin)
//                        ||
//                        (DateTime.UtcNow - _lastTaiKhoanRefresh) >
//                        _taiKhoanCacheTime;
//                    if (!needRefresh)
//                    {
//                        return _cachedTaiKhoanAdmin!;
//                    }
//                    string dbPath = Module_DanduongGPS.DuongDanCSDL1;
//                    if (!File.Exists(dbPath))
//                    {
//                        return taiKhoan;
//                    }
//                    using var conn = Module_DanduongGPS.MoKetNoiDoc(dbPath);
//                    using var cmd = conn.CreateCommand();
//                    cmd.CommandText = "SELECT TenTaiKhoan FROM Admin WHERE ID = 1 LIMIT 1;";
//                    object? result = cmd.ExecuteScalar();
//                    if (result != null &&
//                        result != DBNull.Value)
//                    {
//                        _cachedTaiKhoanAdmin =
//                            Module_BaoMatAES.GiaiMa_CSDL1(result.ToString() ?? "", OCSDL1.TenTaiKhoan);
//                        _lastTaiKhoanRefresh = DateTime.UtcNow;
//                        return _cachedTaiKhoanAdmin;
//                    }
//                }
//            }
//            catch
//            {
//            }
//            return taiKhoan;
//        }
//        // 7) GHI NHẬT KÝ (ĐẨY VÀO HÀNG ĐỢI)
//        public static void GhiNhatKy(string taiKhoan, string hanhDong, string ghiChu = "")
//        {
//            _logQueue.Enqueue(new LogItem
//            {
//                ThoiGian = DateTime.Now.ToString(Module_HeThong.DinhDang_NgayGio_CSDL, System.Globalization.CultureInfo.InvariantCulture),
//                TaiKhoan = taiKhoan,
//                HanhDong = hanhDong ?? "",   // null làm lệnh INSERT lỗi mãi => kẹt cả lô ghi lại
//                GhiChu = ghiChu ?? ""
//            });
//            int soDongCho = _logQueue.Count;
//            if (soDongCho > NGUONG_CANH_BAO_HANG_DOI && Interlocked.Exchange(ref _daBaoHangDoiGanDay, 1) == 0)
//                Module_NhatKyNhaPhatTrien.GhiDongNen("error",
//                    $"Nhật ký thao tác: hàng đợi gần đầy ({soDongCho}/{MAX_HANG_DOI} dòng chưa ghi được xuống csdl3). Quá {MAX_HANG_DOI} dòng sẽ bỏ dòng cũ nhất.");
//            while (_logQueue.Count > MAX_HANG_DOI && _logQueue.TryDequeue(out _))
//                Interlocked.Increment(ref _soDongBiBo);
//            // Sự kiện OnNhatKyDaThayDoi được báo SAU KHI dòng đã ghi xuống CSDL (xem FlushQueueToDatabase / ThongBaoDaGhi).
//            // Bản cũ báo ngay lúc xếp hàng đợi: Form1_9_HeThong_NhatKy nạp lại toàn bộ khi dòng mới còn CHƯA có trong CSDL.
//        }
//        private static void ThongBaoDaGhi()
//        {
//            try
//            {
//                UIHelper.SafeInvoke(Application.OpenForms["Form1_9_HeThong_NhatKy"], () =>
//                {
//                    OnNhatKyDaThayDoi?.Invoke();
//                });
//            }
//            catch (Exception ex)
//            {
//                Debug.WriteLine($"[ThongBaoDaGhi] {ex.Message}");
//            }
//        }
//        // 8) XẢ LOG XUỐNG CSDL (BACKGROUND)
//        private static async Task BackgroundFlushLoop(CancellationToken token)
//        {
//            while (!token.IsCancellationRequested)
//            {
//                try
//                {
//                    await Task.Delay(750, token); // Nhịp xả log (ngắn hơn để dòng mới hiện trên Form1_9_HeThong_NhatKy nhanh; mỗi lần vẫn gom thành 1 giao dịch)
//                    if (CoDongChoGhi)
//                    {
//                        FlushQueueToDatabase();
//                    }
//                }
//                catch (TaskCanceledException) { break; }
//                catch (Exception ex) { Debug.WriteLine("Lỗi vòng lặp Flush: " + ex); }
//            }
//        }
//        public static void FlushQueueToDatabase()
//        {
//            if (Interlocked.CompareExchange(ref _isFlushing, 1, 0) != 0)
//                return;
//            bool daGhi = false;
//            try
//            {
//                while (CoDongChoGhi)
//                {
//                    var logsToInsert = _loChuaGhi;
//                    if (logsToInsert == null)
//                    {
//                        logsToInsert = new List<LogItem>(MAX_BATCH_SIZE);
//                        while (logsToInsert.Count < MAX_BATCH_SIZE &&
//                               _logQueue.TryDequeue(out var item))
//                        {
//                            logsToInsert.Add(item);
//                        }
//                        if (logsToInsert.Count == 0)
//                            break;
//                        _loChuaGhi = logsToInsert;   // giữ lại tới khi commit xong
//                    }
//                    string currentMachine =
//                        MaHoaAnToan(Environment.MachineName);
//                    string currentCpu =
//                        MaHoaAnToan(GetMachineID());
//                    string resolvedSystemAccount =
//                        ResolveTaiKhoan("SYSTEM");
//                    using var conn = MoKetNoiGhi();
//                    using var transaction =
//                        conn.BeginTransaction();
//                    try
//                    {
//                        using var cmd =
//                            conn.CreateCommand();
//                        cmd.Transaction = transaction;
//                        cmd.CommandText = @"
//INSERT INTO NhatKyUngDung
//(
//    ThoiGian,
//    TenMay,
//    ID_CPU,
//    TaiKhoan,
//    HanhDong,
//    GhiChu
//)
//VALUES
//(
//    $ThoiGian,
//    $TenMay,
//    $ID_CPU,
//    $TaiKhoan,
//    $HanhDong,
//    $GhiChu
//);";
//                        var pThoiGian =
//                            cmd.Parameters.Add("$ThoiGian", SqliteType.Text);
//                        var pTenMay =
//                            cmd.Parameters.Add("$TenMay", SqliteType.Text);
//                        var pIdCpu =
//                            cmd.Parameters.Add("$ID_CPU", SqliteType.Text);
//                        var pTaiKhoan =
//                            cmd.Parameters.Add("$TaiKhoan", SqliteType.Text);
//                        var pHanhDong =
//                            cmd.Parameters.Add("$HanhDong", SqliteType.Text);
//                        var pGhiChu =
//                            cmd.Parameters.Add("$GhiChu", SqliteType.Text);
//                        foreach (var log in logsToInsert)
//                        {
//                            pThoiGian.Value = log.ThoiGian;
//                            pTenMay.Value = currentMachine;
//                            pIdCpu.Value = currentCpu;
//                            string taiKhoanThucTe =
//                                string.IsNullOrWhiteSpace(log.TaiKhoan) ||
//                                log.TaiKhoan.Equals(
//                                    "SYSTEM",
//                                    StringComparison.OrdinalIgnoreCase)
//                                ? resolvedSystemAccount
//                                : log.TaiKhoan;
//                            pTaiKhoan.Value =
//                                MaHoaAnToan(taiKhoanThucTe);
//                            pHanhDong.Value =
//                                MaHoaAnToan(log.HanhDong);
//                            pGhiChu.Value =
//                                MaHoaAnToan(log.GhiChu);
//                            cmd.ExecuteNonQuery();
//                        }
//                        transaction.Commit();
//                        _loChuaGhi = null;
//                        daGhi = true;
//                        BaoCaoSauKhiGhiDuoc();
//                    }
//                    catch
//                    {
//                        try
//                        {
//                            transaction.Rollback();
//                        }
//                        catch
//                        {
//                        }
//                        throw;
//                    }
//                    long currentFlush =
//                        Interlocked.Increment(ref _flushCounter);
//                    if (currentFlush % 500 == 0)
//                    {
//                        CleanupOldLogs();
//                    }
//                }
//                if (daGhi)
//                    ThongBaoDaGhi();
//            }
//            catch (Exception ex)
//            {
//                Debug.WriteLine(
//                    $"[FlushQueueToDatabase] {ex}");
//                // Lỗi lặp lại mỗi 750 ms khi CSDL bị khóa/hỏng: chỉ ghi lần đầu của đợt lỗi
//                if (Interlocked.Exchange(ref _daBaoLoiGhi, 1) == 0)
//                    Module_NhatKyNhaPhatTrien.GhiDong("error",
//                        $"Nhật ký thao tác: không ghi được xuống csdl3 ({_logQueue.Count} dòng đang chờ, sẽ thử lại)\n{ex}");
//            }
//            finally
//            {
//                Interlocked.Exchange(ref _isFlushing, 0);
//            }
//        }
//        private static void BaoCaoSauKhiGhiDuoc()
//        {
//            if (Interlocked.Exchange(ref _daBaoLoiGhi, 0) != 0)
//                Module_NhatKyNhaPhatTrien.GhiDong("error", "Nhật ký thao tác: đã ghi lại được xuống csdl3.");
//            long biBo = Interlocked.Exchange(ref _soDongBiBo, 0);
//            if (biBo > 0)
//                Module_NhatKyNhaPhatTrien.GhiDong("error",
//                    $"Nhật ký thao tác: đã bỏ {biBo} dòng cũ nhất vì hàng đợi vượt {MAX_HANG_DOI} dòng trong lúc không ghi được csdl3.");
//            if (_logQueue.Count < NGUONG_CANH_BAO_HANG_DOI / 2)
//                Interlocked.Exchange(ref _daBaoHangDoiGanDay, 0);
//        }
//        /// <summary>
//        /// Gọi NGAY TRƯỚC khi tiến trình kết thúc (Environment.Exit không chạy khối finally của Program.Main, dòng còn trong
//        /// hàng đợi sẽ mất) hoặc trước khi giao CSDL cho dịch vụ khác: chờ lượt xả ngầm đang chạy dở rồi ghi nốt phần còn lại.
//        /// </summary>
//        public static void XaHetNhatKy(int choToiDaMs = 1000)
//        {
//            var sw = Stopwatch.StartNew();
//            while (Volatile.Read(ref _isFlushing) != 0 && sw.ElapsedMilliseconds < choToiDaMs)
//                Thread.Sleep(10);
//            if (CoDongChoGhi)
//                FlushQueueToDatabase();
//        }
//        /// <summary>
//        /// Chỉ dùng khi tiến trình sắp kết thúc: ghi nốt nhật ký rồi KHÓA hẳn việc ghi, để csdl3 không đổi nữa
//        /// sau khi manifest đã chốt mã.
//        /// </summary>
//        public static void XaVaKhoaNhatKy(int choToiDaMs = 1000)
//        {
//            XaHetNhatKy(choToiDaMs);
//            var sw = Stopwatch.StartNew();
//            while (Interlocked.CompareExchange(ref _isFlushing, 1, 0) != 0 && sw.ElapsedMilliseconds < choToiDaMs)
//                Thread.Sleep(10);
//        }
//        /// <summary>
//        /// ServiceData ghi thẳng vào bảng nhật ký nhưng không có khóa mã hóa: hành động / ghi chú của chúng
//        /// còn là chữ thường. Gọi lúc khởi động để mã hóa tại chỗ như mọi dòng khác (chỉ xét các dòng mới nhất). Không ném lỗi.
//        /// </summary>
//        public static void MaHoaDongDichVuGhi()
//        {
//            try
//            {
//                using var conn = new SqliteConnection(ConnectionString);
//                conn.Open();
//                var ds = new List<(long Id, string HanhDong, string GhiChu)>();
//                using (var cmd = conn.CreateCommand())
//                {
//                    cmd.CommandText = "SELECT ID, HanhDong, GhiChu FROM NhatKyUngDung " +
//                                      "WHERE ID > (SELECT IFNULL(MAX(ID), 0) - 500 FROM NhatKyUngDung) " +
//                                      "AND HanhDong <> '' AND HanhDong NOT LIKE 'AES:%';";
//                    using var rd = cmd.ExecuteReader();
//                    while (rd.Read())
//                        ds.Add((rd.GetInt64(0), DocChuoi(rd, 1), DocChuoi(rd, 2)));
//                }
//                if (ds.Count == 0) return;
//                using var transaction = conn.BeginTransaction();
//                foreach (var d in ds)
//                {
//                    string hanhDong = MaHoaAnToan(d.HanhDong);
//                    string ghiChu = MaHoaAnToan(d.GhiChu);
//                    // Mã hóa lỗi trả chuỗi rỗng => giữ nguyên dòng chữ thường, không được làm mất nội dung
//                    if (hanhDong.Length == 0 || (ghiChu.Length == 0 && !string.IsNullOrWhiteSpace(d.GhiChu))) continue;
//                    using var cmd = conn.CreateCommand();
//                    cmd.Transaction = transaction;
//                    cmd.CommandText = "UPDATE NhatKyUngDung SET HanhDong = $HanhDong, GhiChu = $GhiChu WHERE ID = $ID;";
//                    cmd.Parameters.AddWithValue("$HanhDong", hanhDong);
//                    cmd.Parameters.AddWithValue("$GhiChu", ghiChu);
//                    cmd.Parameters.AddWithValue("$ID", d.Id);
//                    cmd.ExecuteNonQuery();
//                }
//                transaction.Commit();
//            }
//            catch (Exception ex)
//            {
//                Debug.WriteLine($"[MaHoaDongDichVuGhi] {ex.Message}");
//            }
//        }
//        private static void CleanupOldLogs()
//        {
//            try
//            {
//                using var conn = MoKetNoiGhi();
//                using var countCmd =
//                    conn.CreateCommand();
//                countCmd.CommandText =
//                    "SELECT COUNT(*) FROM NhatKyUngDung;";
//                long totalRows =
//                    Convert.ToInt64(
//                        countCmd.ExecuteScalar());
//                if (totalRows <= 50000)
//                    return;
//                using var transaction =
//                    conn.BeginTransaction();
//                using var cmd =
//                    conn.CreateCommand();
//                cmd.Transaction = transaction;
//                cmd.CommandText = @"
//DELETE FROM NhatKyUngDung
//WHERE ID <
//(
//    SELECT MAX(ID) - 50000
//    FROM NhatKyUngDung
//);";
//                int soDongXoa = cmd.ExecuteNonQuery();
//                transaction.Commit();
//                if (soDongXoa > 0)   // chỉ xếp vào hàng đợi, lượt xả sau mới ghi => không đệ quy
//                    GhiNhatKy("SYSTEM", "Tự động dọn nhật ký cũ", $"Xóa {soDongXoa} dòng, giữ lại 50.000 dòng mới nhất");
//            }
//            catch (Exception ex)
//            {
//                Debug.WriteLine(
//                    $"[CleanupOldLogs] {ex}");
//            }
//        }
//        /// <summary>
//        /// Đọc THÔ các dòng nhật ký có ID lớn hơn <paramref name="idLonHon"/>, xếp MỚI NHẤT TRƯỚC. KHÔNG giải mã gì
//        /// (LoadTatCaNhatKy giải mã 5 cột x mọi dòng: việc nặng nhất khi mở Form1_9_HeThong_NhatKy). Cột nào cần hiển thị sẽ được giải mã sau, theo trang.
//        /// Gọi với idLonHon = 0 để đọc toàn bộ; gọi với ID lớn nhất đang có để chỉ lấy các dòng mới.
//        /// </summary>
//        public static List<NhatKyModel> DocNhatKyTho(long idLonHon = 0)
//        {
//            var list = new List<NhatKyModel>(idLonHon > 0 ? 16 : 4096);
//            using var conn = new SqliteConnection(ConnectionString);
//            conn.Open();
//            using var cmd = conn.CreateCommand();
//            cmd.CommandText = "SELECT ID, ThoiGian, TenMay, ID_CPU, TaiKhoan, HanhDong, GhiChu FROM NhatKyUngDung WHERE ID > $id ORDER BY ID DESC;";
//            cmd.Parameters.Add("$id", SqliteType.Integer).Value = idLonHon;
//            using var rd = cmd.ExecuteReader();
//            while (rd.Read())
//            {
//                list.Add(new NhatKyModel
//                {
//                    ID = rd.IsDBNull(0) ? 0 : rd.GetInt64(0),
//                    ThoiGianRaw = DocChuoi(rd, 1),
//                    TenMayRaw = DocChuoi(rd, 2),
//                    ID_CPURaw = DocChuoi(rd, 3),
//                    TaiKhoanRaw = DocChuoi(rd, 4),
//                    HanhDongRaw = DocChuoi(rd, 5),
//                    GhiChuRaw = DocChuoi(rd, 6),
//                    DaGiaiMa = false,
//                    DaGiaiMaBoLoc = false
//                });
//            }
//            return list;
//        }
//        private static string DocChuoi(SqliteDataReader rd, int i) =>
//            rd.IsDBNull(i) ? string.Empty : (Convert.ToString(rd.GetValue(i)) ?? string.Empty);
//        private const string PREFIX_AES_V4 = Module_BaoMatAES.PREFIX_STEALTH_V4; // "AES:v4|"
//        private const string PREFIX_AES_V2 = Module_BaoMatAES.PREFIX_STEALTH_V2; // "AES:v2|"
//        /// <summary>
//        /// Hàm mã hóa an toàn cho Nhật ký (Mặc định dùng V4 - AES-GCM)
//        /// </summary>
//        private static string MaHoaAnToan(string value)
//        {
//            if (string.IsNullOrWhiteSpace(value)) return value;
//            // Tránh mã hóa lặp (nếu đã mã hóa V4 hoặc V2 rồi thì giữ nguyên)
//            if (value.StartsWith(PREFIX_AES_V4, StringComparison.Ordinal) ||
//                value.StartsWith(PREFIX_AES_V2, StringComparison.Ordinal) ||
//                value.StartsWith(Module_BaoMatAES.PREFIX_NHATKY_V5, StringComparison.Ordinal))
//            {
//                return value;
//            }
//            // Module_BaoMatAES.MaHoa_NhatKy đã tự gắn "AES:v4|" ở đầu
//            return Module_BaoMatAES.MaHoa_NhatKy(value);
//        }
//        /// <summary>
//        /// Tạo bảng TuDong_XoaNhatKy (cột: "Chon_GiaiTri", không dấu) nếu chưa có. CSDL cũ có cột "Chọn_GiaiTri" (có dấu)
//        /// hoặc "Chon_GiaTri" (tên sai do bản cũ của Form1_9_HeThong_NhatKy tạo) => đổi tên về "Chon_GiaiTri", giữ nguyên dữ liệu.
//        /// </summary>
//        public static void DamBaoBangTuDongXoa(SqliteConnection cn)
//        {
//            using (var cmd = cn.CreateCommand())
//            {
//                cmd.CommandText = @"CREATE TABLE IF NOT EXISTS TuDong_XoaNhatKy (
//                    ID INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
//                    Chon_GiaiTri TEXT
//                );";
//                cmd.ExecuteNonQuery();
//            }
//            Module_TenCotKhongDau.ChuanHoaCSDL3(cn);
//        }
//        public static void DocVaNapStatusLabelNhatKy()
//        {
//            // Chạy ngầm tác vụ đọc DB để không làm đơ UI của bất kỳ Form nào gọi tới nó
//            Task.Run(() =>
//            {
//                try
//                {
//                    string luaChon = "Không xóa";
//                    // Đảm bảo bảng cấu hình đã được khởi tạo
//                    using var conn = new SqliteConnection(ConnectionString);
//                    conn.Open();
//                    using (var cmdSelect = conn.CreateCommand())
//                    {
//                        cmdSelect.CommandText = "SELECT Chon_GiaiTri FROM TuDong_XoaNhatKy WHERE ID = 1 LIMIT 1;";
//                        var result = cmdSelect.ExecuteScalar();
//                        if (result != null && result != DBNull.Value)
//                            luaChon = result.ToString()!;
//                    }
//                    int soDongTuCsdl = luaChon switch
//                    {
//                        "1000 dòng xóa tự động" => 1000,
//                        "5000 dòng xóa tự động" => 5000,
//                        "10000 dòng xóa tự động" => 10000,
//                        _ => 0
//                    };
//                    // Chuỗi định dạng hiển thị kết quả
//                    string textHienThi = soDongTuCsdl > 0
//                        ? $"Tài khoản: {Module_TaiKhoan.TenTaiKhoan_RAM} | Tự động xóa khi đạt {soDongTuCsdl} dòng"
//                        : $"Tài khoản: {Module_TaiKhoan.TenTaiKhoan_RAM}";
//                    // Tự động dò tìm Form1_9_HeThong_NhatKy trong danh sách các Form đang mở của ứng dụng
//                    // BeginInvoke (KHÔNG chờ): luồng nền chỉ gửi việc cập nhật nhãn sang luồng UI rồi kết thúc. Invoke đồng bộ
//                    // trước đây giữ 1 luồng ThreadPool đứng chờ UI rảnh và có nguy cơ khóa chéo nếu UI đang chờ chính tác vụ này.
//                    var f10 = System.Windows.Forms.Application.OpenForms["Form1_9_HeThong_NhatKy"] as Form1_9_HeThong_NhatKy;
//                    if (f10 != null && f10.IsHandleCreated && !f10.IsDisposed)
//                    {
//                        f10.BeginInvoke(new Action(() =>
//                        {
//                            if (f10.IsDisposed) return;
//                            // Truy cập vào toolStripStatusLabel1 của Form1_9_HeThong_NhatKy thông qua thuộc tính hoặc hàm (Xem hướng dẫn bước 2)
//                            f10.CapNhatVanBanStatusLabel(textHienThi);
//                        }));
//                    }
//                }
//                catch (Exception ex)
//                {
//                    Debug.WriteLine($"[DocVaNapStatusLabelNhatKy] Lỗi: {ex.Message}");
//                }
//            });
//        }
//        public static void HienThiHuongDanFormNhatKy(IWin32Window? chu = null)
//        {
//            string noiDung = string.Join("\n",
//                "1. XEM NHẬT KÝ",
//                "•  Trang ghi lại lịch sử thao tác trong phần mềm: thời gian, tên máy, mã máy, tài khoản, hành động, ghi chú.",
//                "•  Bấm đúp vào một dòng để xem đầy đủ chi tiết của dòng đó.",
//                "",
//                "2. BỘ LỌC",
//                "•  Chọn Máy tính hoặc Tài khoản: danh sách lọc theo mục vừa chọn.",
//                "•  Chọn khoảng \"Từ ngày\" - \"đến\" rồi bấm \"Tiến hành lọc\".",
//                "•  \"Làm mới\" (Khối điều khiển): đưa bộ lọc về mặc định.",
//                "",
//                "3. SẮP XẾP VÀ PHÂN TRANG (cuối bảng)",
//                "•  \"Cũ trước\" / \"Mới trước\": đổi thứ tự theo thời gian.",
//                "•  \"Trở lại\" / \"Tiếp theo\": chuyển trang.",
//                "•  Số dòng/trang: nhập từ 1 đến 1000 (mặc định 500) rồi bấm \"Áp dụng\".",
//                "",
//                "4. MENU CHUỘT PHẢI TRÊN BẢNG",
//                "•  Làm mới trang, xuất tệp Excel nhật ký, chuyển trang, quản lý tài khoản, xóa toàn bộ dữ liệu.",
//                "",
//                "5. PHÍM TẮT",
//                "•  F5: làm mới trang     •  Ctrl + E: xuất Excel     •  Ctrl + T: quản lý tài khoản");
//            Module_HopThoaiXanhLa.Hien(chu, "Hướng dẫn", "Hướng dẫn sử dụng trang Nhật ký",
//                "Theo dõi, lọc và xuất lịch sử thao tác của phần mềm", noiDung, "Đã hiểu", rong: 900);
//        }
//    }
//}

///Phiên bản 3
// TÓM TẮT MODULE Module_NhatKy (tự sinh bằng công cụ quét Roslyn E:\25. TomTatModule, không sửa tay, chạy lại công cụ để cập nhật)
// Khai báo: Module_NhatKy (static class)
// Được dùng ở 69 tệp: 51 form, 17 module, 1 tệp khác.
//    Các form gọi: Form1_1_HeThong_DangNhap, Form1_2_HeThong_DangKyTaiKhoan, Form1_3_HeThong_QuenMatKhau, Form1_5_HeThong_KhungChinh,
//       Form1_6_HeThong_TrangChu, Form1_7_HeThong_ThongTinNguoiDung, Form1_8_HeThong_TaiKhoanDaDangKy, Form1_9_HeThong_NhatKy,
//       Form2_2_PhanLoai_DanhSach, Form2_3_PhanLoai_NhapCBCS, Form2_5_PhanLoai_LamMoiKetQua, Form2_6_PhanLoai_XuatSangThongKe,
//       Form2_10_PhanLoai_CBCSTrongDienQuanLy, Form2_11_PhanLoai_TraCuuThiDuaGanDay, Form3_2_ThiDua_CaNhan, Form3_3_ThiDua_TapThe,
//       Form3_4_ThiDua_CaNhanNamCu, Form3_5_ThiDua_TapTheNamCu, Form3_6_ThiDua_XemTapTheNamCu, Form3_7_ThiDua_HoSoCBCS, Form3_8_ThiDua_KetQuaTuan,
//       Form3_9_ThiDua_TinhPhanLoaiThang, Form3_10_ThiDua_XuatExcelTinhToan, Form3_11_ThiDua_XoaDuLieuThang, Form3_12_ThiDua_XoaThongKeNangCao,
//       Form3_13_ThiDua_DongBoNamTruoc, Form4_2_KhenThuong_CaNhan, Form4_3_KhenThuong_TapThe, Form4_4_KhenThuong_CaNhanNamCu,
//       Form4_5_KhenThuong_TapTheNamCu, Form4_6_KhenThuong_ChiTiet, Form5_2_BaNhat_QuanLy, Form5_3_BaNhat_SoVang, Form5_4_BaNhat_TomTatThanhTich,
//       Form6_1_CaiDat_TrangChinh, Form6_2_CaiDat_DanhSachDonVi, Form6_3_CaiDat_DonViTrucThuoc, Form6_5_CaiDat_ChiHuyKyDuyet,
//       Form6_6_CaiDat_TinhThanhPho, Form6_7_CaiDat_LichXet, Form6_8_CaiDat_TyLeQuyDinhE29, Form6_9_CaiDat_TyLeBanChiHuy, Form6_10_CaiDat_TyLeBaNhat,
//       Form6_11_CaiDat_TyLeXetThiDuaNam, Form6_12_CaiDat_BoQuaCanhBaoTyLe, Form6_13_CaiDat_PhienBanVaLienHe, Form6_14_CaiDat_GoCaiDat,
//       Form7_1_CongCu_SucKhoeCSDL, Form7_2_CongCu_CauHinhCSDL, Form7_3_CongCu_ChuyenGiaoDuLieu, Form7_4_CongCu_XuatTepPdf
//    Các module gọi: Module_BaNhat, Module_BaoVeDuLieu, Module_DanduongGPS, Module_GiaoDien_1_9_HeThong_NhatKy, Module_HeThong,
//       Module_HoTroLuuDataTheoNamCu, Module_KhoiTaoCSDL, Module_ManifestCSDL, Module_NapKetQuaTuDonVi, Module_QuyetDinhThiDua,
//       Module_SaoLuuKhoiPhucKhenThuong, Module_ThiDuaTapThe, Module_ThoatAnToan, Module_TrangThaiHeThong, Module_XuatBienBan,
//       Module_XuatNhapDuLieuThiDua, Module_XuatPhanLoai
//    Tệp khác gọi: Program
//    (Module dùng rộng: mỗi mục dưới đây chỉ ghi tên tệp gọi; tìm hàm gọi cụ thể bằng Find All References / Shift+F12.)
// 1. Hàm DamBaoBangTuDongXoa được gọi ở 2 tệp: Form1_9_HeThong_NhatKy, Form6_1_CaiDat_TrangChinh
// 2. Hàm DocNhatKyTho được gọi ở 1 tệp: Form1_9_HeThong_NhatKy
// 3. Hàm DocVaNapStatusLabelNhatKy được gọi ở 1 tệp: Form1_9_HeThong_NhatKy
// 4. Hàm FlushQueueToDatabase được gọi ở 1 tệp: Program
// 5. Hàm GhiNhatKy được gọi ở 67 tệp: Form1_1_HeThong_DangNhap, Form1_2_HeThong_DangKyTaiKhoan, Form1_3_HeThong_QuenMatKhau,
//       Form1_5_HeThong_KhungChinh, Form1_6_HeThong_TrangChu, Form1_7_HeThong_ThongTinNguoiDung, Form1_8_HeThong_TaiKhoanDaDangKy,
//       Form1_9_HeThong_NhatKy, Form2_2_PhanLoai_DanhSach, Form2_3_PhanLoai_NhapCBCS, Form2_5_PhanLoai_LamMoiKetQua, Form2_6_PhanLoai_XuatSangThongKe,
//       Form2_10_PhanLoai_CBCSTrongDienQuanLy, Form2_11_PhanLoai_TraCuuThiDuaGanDay, Form3_2_ThiDua_CaNhan, Form3_3_ThiDua_TapThe,
//       Form3_4_ThiDua_CaNhanNamCu, Form3_5_ThiDua_TapTheNamCu, Form3_6_ThiDua_XemTapTheNamCu, Form3_7_ThiDua_HoSoCBCS, Form3_8_ThiDua_KetQuaTuan,
//       Form3_9_ThiDua_TinhPhanLoaiThang, Form3_10_ThiDua_XuatExcelTinhToan, Form3_11_ThiDua_XoaDuLieuThang, Form3_12_ThiDua_XoaThongKeNangCao,
//       Form3_13_ThiDua_DongBoNamTruoc, Form4_2_KhenThuong_CaNhan, Form4_3_KhenThuong_TapThe, Form4_4_KhenThuong_CaNhanNamCu,
//       Form4_5_KhenThuong_TapTheNamCu, Form4_6_KhenThuong_ChiTiet, Form5_2_BaNhat_QuanLy, Form5_3_BaNhat_SoVang, Form5_4_BaNhat_TomTatThanhTich,
//       Form6_1_CaiDat_TrangChinh, Form6_2_CaiDat_DanhSachDonVi, Form6_3_CaiDat_DonViTrucThuoc, Form6_5_CaiDat_ChiHuyKyDuyet,
//       Form6_6_CaiDat_TinhThanhPho, Form6_7_CaiDat_LichXet, Form6_8_CaiDat_TyLeQuyDinhE29, Form6_9_CaiDat_TyLeBanChiHuy, Form6_10_CaiDat_TyLeBaNhat,
//       Form6_11_CaiDat_TyLeXetThiDuaNam, Form6_12_CaiDat_BoQuaCanhBaoTyLe, Form6_13_CaiDat_PhienBanVaLienHe, Form6_14_CaiDat_GoCaiDat,
//       Form7_1_CongCu_SucKhoeCSDL, Form7_2_CongCu_CauHinhCSDL, Form7_3_CongCu_ChuyenGiaoDuLieu, Form7_4_CongCu_XuatTepPdf, Program, Module_BaNhat,
//       Module_BaoVeDuLieu, Module_DanduongGPS, Module_HeThong, Module_HoTroLuuDataTheoNamCu, Module_KhoiTaoCSDL, Module_ManifestCSDL,
//       Module_NapKetQuaTuDonVi, Module_QuyetDinhThiDua, Module_SaoLuuKhoiPhucKhenThuong, Module_ThiDuaTapThe, Module_TrangThaiHeThong,
//       Module_XuatBienBan, Module_XuatNhapDuLieuThiDua, Module_XuatPhanLoai
// 6. Hàm HienThiHuongDanFormNhatKy được gọi ở 2 tệp: Form1_9_HeThong_NhatKy, Module_GiaoDien_1_9_HeThong_NhatKy
// 7. Hàm MaHoaDongDichVuGhi được gọi ở 1 tệp: Program
// 8. Sự kiện OnNhatKyDaThayDoi được dùng ở 1 tệp: Form1_9_HeThong_NhatKy
// 9. Hàm TaoBangNhatKy được gọi ở 1 tệp: Program
// 10. Hàm XaHetNhatKy được gọi ở 3 tệp: Form1_5_HeThong_KhungChinh, Form6_1_CaiDat_TrangChinh, Module_ThoatAnToan
// 11. Hàm XaVaKhoaNhatKy được gọi ở 1 tệp: Module_ManifestCSDL
// HẾT TÓM TẮT MODULE Module_NhatKy
using Microsoft.Data.Sqlite;
using System.Collections.Concurrent;
using System.Diagnostics;
using static PhanMemThiDua2026.Form1_9_HeThong_NhatKy;
namespace PhanMemThiDua2026
{
    internal static class Module_NhatKy
    {
        private static readonly ConcurrentQueue<LogItem> _logQueue = new();
        private static readonly CancellationTokenSource _cts = new();
        private static int _isFlushing = 0;
        private const int MAX_BATCH_SIZE = 500;
        // CSDL bị khóa lâu / hỏng: hàng đợi không được phình mãi, đầy thì bỏ dòng cũ nhất
        private const int MAX_HANG_DOI = 20_000;
        private const int NGUONG_CANH_BAO_HANG_DOI = MAX_HANG_DOI * 8 / 10;
        // Không để mất nhật ký âm thầm: đếm dòng bị bỏ và báo vào error-*.log (mỗi đợt nghẽn/lỗi chỉ báo 1 lần, không gây "bão" nhật ký)
        private static long _soDongBiBo;
        private static int _daBaoHangDoiGanDay;
        private static int _daBaoLoiGhi;
        // Lô đã lấy khỏi hàng đợi nhưng CHƯA commit được => lượt xả sau ghi lại. Chỉ gán khi đang giữ _isFlushing.
        private static volatile List<LogItem>? _loChuaGhi;
        private static bool CoDongChoGhi => _loChuaGhi != null || !_logQueue.IsEmpty;
        private static long _flushCounter = 0;
        // 3) MACHINE ID (LƯU VÀO SQLITE, KHÔNG DÙNG FILE)
        private static readonly Lock _lockMachineId = new();
        private static string? _cachedMachineId;
        // 1) CẤU HÌNH CSDL
        private static string DuongDanCSDL
        {
            get
            {
                string path = Module_DanduongGPS.DuongDanCSDL3;
                if (string.IsNullOrWhiteSpace(path))
                    throw new InvalidOperationException("Chưa cấu hình đường dẫn CSDL nhật ký.");
                return path;
            }
        }
        // Pooling=false: Dispose = đóng hẳn tệp. Có pool thì csdl3.db (và -wal/-shm) bị giữ khóa suốt phiên, làm sao lưu / khôi phục / VACUUM
        // báo "tệp đang được sử dụng" trên một số máy (diệt virus, ổ mạng, Windows cũ). Mở lại tệp SQLite chỉ tốn ~1 ms.
        private static string ConnectionString => new SqliteConnectionStringBuilder
        {
            DataSource = DuongDanCSDL,
            Pooling = false
        }.ToString();
        /// <summary>
        /// Kết nối ghi nhật ký. synchronous / temp_store là thiết lập THEO KẾT NỐI (chỉ journal_mode=WAL lưu trong tệp), nên đặt lại mỗi lần mở:
        /// mặc định FULL ép ghi đĩa mỗi lô (750 ms). Chỉ hạ NORMAL khi tệp đang ở WAL (an toàn khi mất điện); chế độ khác giữ FULL.
        /// </summary>
        private static SqliteConnection MoKetNoiGhi()
        {
            var conn = new SqliteConnection(ConnectionString);
            try
            {
                conn.Open();
                using var cmd = conn.CreateCommand();
                cmd.CommandText = "PRAGMA journal_mode;";
                if (string.Equals(cmd.ExecuteScalar() as string, "wal", StringComparison.OrdinalIgnoreCase))
                {
                    cmd.CommandText = "PRAGMA synchronous=NORMAL; PRAGMA temp_store=MEMORY;";
                    cmd.ExecuteNonQuery();
                }
                return conn;
            }
            catch
            {
                conn.Dispose();
                throw;
            }
        }
        // 2) HÀNG ĐỢI GHI LOG (CHỐNG LAG UI)
        //Tối ưu hiệu năng
        private static readonly Lock _lockTaiKhoan = new();
        private static string? _cachedTaiKhoanAdmin;
        private static DateTime _lastTaiKhoanRefresh = DateTime.MinValue;
        private static readonly TimeSpan _taiKhoanCacheTime = TimeSpan.FromMinutes(10);
        private static int _backgroundWorkerStarted = 0;
        public static event Action? OnNhatKyDaThayDoi;
        private struct LogItem
        {
            public string ThoiGian;
            public string TaiKhoan;
            public string HanhDong;
            public string GhiChu;
        }
        private static string GetMachineID()
        {
            if (!string.IsNullOrEmpty(_cachedMachineId))
                return _cachedMachineId;
            lock (_lockMachineId)
            {
                if (!string.IsNullOrEmpty(_cachedMachineId))
                    return _cachedMachineId;
                try
                {
                    using var conn = new SqliteConnection(ConnectionString);
                    conn.Open();
                    // Đọc từ CSDL
                    using var cmdGet = conn.CreateCommand();
                    cmdGet.CommandText = "SELECT Value FROM SystemInfo WHERE Key = 'MACHINE_ID' LIMIT 1;";
                    var result = cmdGet.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                    {
                        _cachedMachineId = result.ToString();
                    }
                    else
                    {
                        // Sinh mới và lưu vào CSDL
                        _cachedMachineId = Guid.NewGuid().ToString();
                        using var cmdInsert = conn.CreateCommand();
                        cmdInsert.CommandText = "INSERT INTO SystemInfo (Key, Value) VALUES ('MACHINE_ID', $Value);";
                        cmdInsert.Parameters.AddWithValue("$Value", _cachedMachineId);
                        cmdInsert.ExecuteNonQuery();
                    }
                }
                catch
                {
                    // Fallback
                    _cachedMachineId = Guid.NewGuid().ToString();
                }
                return _cachedMachineId!;   // try gán từ CSDL, catch gán Guid mới => luôn có giá trị
            }
        }
        public static void TaoBangNhatKy()
        {
            // Tạo thư mục nếu chưa có
            string dir = Path.GetDirectoryName(DuongDanCSDL) ?? "";
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            // BẬT TỐI ƯU HÓA SQLITE (RẤT QUAN TRỌNG)
            using var pragma = conn.CreateCommand();
            pragma.CommandText = @"
                PRAGMA journal_mode=WAL;
                PRAGMA synchronous=NORMAL;
                PRAGMA temp_store=MEMORY;
                PRAGMA busy_timeout=5000;
            ";
            pragma.ExecuteNonQuery();
            // Tạo bảng SystemInfo và NhatKyUngDung
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                CREATE TABLE IF NOT EXISTS SystemInfo (
                    Key TEXT PRIMARY KEY,
                    Value TEXT
                );
                CREATE TABLE IF NOT EXISTS NhatKyUngDung (
                    ID INTEGER PRIMARY KEY AUTOINCREMENT,
                    ThoiGian TEXT NOT NULL,
                    TenMay TEXT,
                    ID_CPU TEXT,
                    TaiKhoan TEXT,
                    HanhDong TEXT,
                    GhiChu TEXT
                );
            ";
            cmd.ExecuteNonQuery();
            // Khởi chạy tiến trình xả log ngầm
            if (Interlocked.Exchange(ref _backgroundWorkerStarted, 1) == 0)
            {
                Task.Run(() => BackgroundFlushLoop(_cts.Token));
            }
        }
        // 6) RESOLVE TÀI KHOẢN (GIỮ NGUYÊN)
        private static string ResolveTaiKhoan(string taiKhoan)
        {
            if (!string.IsNullOrWhiteSpace(taiKhoan) &&
                !taiKhoan.Equals("SYSTEM", StringComparison.OrdinalIgnoreCase))
            {
                return taiKhoan;
            }
            try
            {
                lock (_lockTaiKhoan)
                {
                    bool needRefresh =
                        string.IsNullOrWhiteSpace(_cachedTaiKhoanAdmin)
                        ||
                        (DateTime.UtcNow - _lastTaiKhoanRefresh) >
                        _taiKhoanCacheTime;
                    if (!needRefresh)
                    {
                        return _cachedTaiKhoanAdmin!;
                    }
                    string dbPath = Module_DanduongGPS.DuongDanCSDL1;
                    if (!File.Exists(dbPath))
                    {
                        return taiKhoan;
                    }
                    using var conn = Module_DanduongGPS.MoKetNoiDoc(dbPath);
                    using var cmd = conn.CreateCommand();
                    cmd.CommandText = "SELECT TenTaiKhoan FROM Admin WHERE ID = 1 LIMIT 1;";
                    object? result = cmd.ExecuteScalar();
                    if (result != null &&
                        result != DBNull.Value)
                    {
                        _cachedTaiKhoanAdmin =
                            Module_BaoMatAES.GiaiMa_CSDL1(result.ToString() ?? "", OCSDL1.TenTaiKhoan);
                        _lastTaiKhoanRefresh = DateTime.UtcNow;
                        return _cachedTaiKhoanAdmin;
                    }
                }
            }
            catch
            {
            }
            return taiKhoan;
        }
        // 7) GHI NHẬT KÝ (ĐẨY VÀO HÀNG ĐỢI)
        public static void GhiNhatKy(string taiKhoan, string hanhDong, string ghiChu = "")
        {
            _logQueue.Enqueue(new LogItem
            {
                ThoiGian = DateTime.Now.ToString(Module_HeThong.DinhDang_NgayGio_CSDL, System.Globalization.CultureInfo.InvariantCulture),
                TaiKhoan = taiKhoan,
                HanhDong = hanhDong ?? "",   // null làm lệnh INSERT lỗi mãi => kẹt cả lô ghi lại
                GhiChu = ghiChu ?? ""
            });
            int soDongCho = _logQueue.Count;
            if (soDongCho > NGUONG_CANH_BAO_HANG_DOI && Interlocked.Exchange(ref _daBaoHangDoiGanDay, 1) == 0)
                Module_NhatKyNhaPhatTrien.GhiDongNen("error",
                    $"Nhật ký thao tác: hàng đợi gần đầy ({soDongCho}/{MAX_HANG_DOI} dòng chưa ghi được xuống csdl3). Quá {MAX_HANG_DOI} dòng sẽ bỏ dòng cũ nhất.");
            while (_logQueue.Count > MAX_HANG_DOI && _logQueue.TryDequeue(out _))
                Interlocked.Increment(ref _soDongBiBo);
            // Sự kiện OnNhatKyDaThayDoi được báo SAU KHI dòng đã ghi xuống CSDL (xem FlushQueueToDatabase / ThongBaoDaGhi).
            // Bản cũ báo ngay lúc xếp hàng đợi: Form1_9_HeThong_NhatKy nạp lại toàn bộ khi dòng mới còn CHƯA có trong CSDL.
        }
        private static void ThongBaoDaGhi()
        {
            try
            {
                UIHelper.SafeInvoke(Application.OpenForms["Form1_9_HeThong_NhatKy"], () =>
                {
                    OnNhatKyDaThayDoi?.Invoke();
                });
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ThongBaoDaGhi] {ex.Message}");
            }
        }
        // 8) XẢ LOG XUỐNG CSDL (BACKGROUND)
        private static async Task BackgroundFlushLoop(CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                try
                {
                    await Task.Delay(750, token); // Nhịp xả log (ngắn hơn để dòng mới hiện trên Form1_9_HeThong_NhatKy nhanh; mỗi lần vẫn gom thành 1 giao dịch)
                    if (CoDongChoGhi)
                    {
                        FlushQueueToDatabase();
                    }
                }
                catch (TaskCanceledException) { break; }
                catch (Exception ex) { Debug.WriteLine("Lỗi vòng lặp Flush: " + ex); }
            }
        }
        public static void FlushQueueToDatabase()
        {
            if (Interlocked.CompareExchange(ref _isFlushing, 1, 0) != 0)
                return;
            bool daGhi = false;
            try
            {
                while (CoDongChoGhi)
                {
                    var logsToInsert = _loChuaGhi;
                    if (logsToInsert == null)
                    {
                        logsToInsert = new List<LogItem>(MAX_BATCH_SIZE);
                        while (logsToInsert.Count < MAX_BATCH_SIZE &&
                               _logQueue.TryDequeue(out var item))
                        {
                            logsToInsert.Add(item);
                        }
                        if (logsToInsert.Count == 0)
                            break;
                        _loChuaGhi = logsToInsert;   // giữ lại tới khi commit xong
                    }
                    string currentMachine =
                        MaHoaAnToanCoDem(Environment.MachineName);
                    string currentCpu =
                        MaHoaAnToanCoDem(GetMachineID());
                    string resolvedSystemAccount =
                        ResolveTaiKhoan("SYSTEM");
                    using var conn = MoKetNoiGhi();
                    using var transaction =
                        conn.BeginTransaction();
                    try
                    {
                        using var cmd =
                            conn.CreateCommand();
                        cmd.Transaction = transaction;
                        cmd.CommandText = @"
INSERT INTO NhatKyUngDung
(
    ThoiGian,
    TenMay,
    ID_CPU,
    TaiKhoan,
    HanhDong,
    GhiChu
)
VALUES
(
    $ThoiGian,
    $TenMay,
    $ID_CPU,
    $TaiKhoan,
    $HanhDong,
    $GhiChu
);";
                        var pThoiGian =
                            cmd.Parameters.Add("$ThoiGian", SqliteType.Text);
                        var pTenMay =
                            cmd.Parameters.Add("$TenMay", SqliteType.Text);
                        var pIdCpu =
                            cmd.Parameters.Add("$ID_CPU", SqliteType.Text);
                        var pTaiKhoan =
                            cmd.Parameters.Add("$TaiKhoan", SqliteType.Text);
                        var pHanhDong =
                            cmd.Parameters.Add("$HanhDong", SqliteType.Text);
                        var pGhiChu =
                            cmd.Parameters.Add("$GhiChu", SqliteType.Text);
                        foreach (var log in logsToInsert)
                        {
                            pThoiGian.Value = log.ThoiGian;
                            pTenMay.Value = currentMachine;
                            pIdCpu.Value = currentCpu;
                            string taiKhoanThucTe =
                                string.IsNullOrWhiteSpace(log.TaiKhoan) ||
                                log.TaiKhoan.Equals(
                                    "SYSTEM",
                                    StringComparison.OrdinalIgnoreCase)
                                ? resolvedSystemAccount
                                : log.TaiKhoan;
                            pTaiKhoan.Value =
                                MaHoaAnToanCoDem(taiKhoanThucTe);
                            pHanhDong.Value =
                                MaHoaAnToanCoDem(log.HanhDong);
                            pGhiChu.Value =
                                MaHoaAnToanCoDem(log.GhiChu);
                            cmd.ExecuteNonQuery();
                        }
                        transaction.Commit();
                        _loChuaGhi = null;
                        daGhi = true;
                        BaoCaoSauKhiGhiDuoc();
                    }
                    catch
                    {
                        try
                        {
                            transaction.Rollback();
                        }
                        catch
                        {
                        }
                        throw;
                    }
                    long currentFlush =
                        Interlocked.Increment(ref _flushCounter);
                    if (currentFlush % 500 == 0)
                    {
                        CleanupOldLogs();
                    }
                }
                if (daGhi)
                    ThongBaoDaGhi();
            }
            catch (Exception ex)
            {
                Debug.WriteLine(
                    $"[FlushQueueToDatabase] {ex}");
                // Lỗi lặp lại mỗi 750 ms khi CSDL bị khóa/hỏng: chỉ ghi lần đầu của đợt lỗi
                if (Interlocked.Exchange(ref _daBaoLoiGhi, 1) == 0)
                    Module_NhatKyNhaPhatTrien.GhiDong("error",
                        $"Nhật ký thao tác: không ghi được xuống csdl3 ({_logQueue.Count} dòng đang chờ, sẽ thử lại)\n{ex}");
            }
            finally
            {
                Interlocked.Exchange(ref _isFlushing, 0);
            }
        }
        private static void BaoCaoSauKhiGhiDuoc()
        {
            if (Interlocked.Exchange(ref _daBaoLoiGhi, 0) != 0)
                Module_NhatKyNhaPhatTrien.GhiDong("error", "Nhật ký thao tác: đã ghi lại được xuống csdl3.");
            long biBo = Interlocked.Exchange(ref _soDongBiBo, 0);
            if (biBo > 0)
                Module_NhatKyNhaPhatTrien.GhiDong("error",
                    $"Nhật ký thao tác: đã bỏ {biBo} dòng cũ nhất vì hàng đợi vượt {MAX_HANG_DOI} dòng trong lúc không ghi được csdl3.");
            if (_logQueue.Count < NGUONG_CANH_BAO_HANG_DOI / 2)
                Interlocked.Exchange(ref _daBaoHangDoiGanDay, 0);
        }
        /// <summary>
        /// Gọi NGAY TRƯỚC khi tiến trình kết thúc (Environment.Exit không chạy khối finally của Program.Main, dòng còn trong
        /// hàng đợi sẽ mất) hoặc trước khi giao CSDL cho dịch vụ khác: chờ lượt xả ngầm đang chạy dở rồi ghi nốt phần còn lại.
        /// </summary>
        public static void XaHetNhatKy(int choToiDaMs = 1000)
        {
            var sw = Stopwatch.StartNew();
            while (Volatile.Read(ref _isFlushing) != 0 && sw.ElapsedMilliseconds < choToiDaMs)
                Thread.Sleep(10);
            if (CoDongChoGhi)
                FlushQueueToDatabase();
        }
        /// <summary>
        /// Chỉ dùng khi tiến trình sắp kết thúc: ghi nốt nhật ký rồi KHÓA hẳn việc ghi, để csdl3 không đổi nữa
        /// sau khi manifest đã chốt mã.
        /// </summary>
        public static void XaVaKhoaNhatKy(int choToiDaMs = 1000)
        {
            XaHetNhatKy(choToiDaMs);
            var sw = Stopwatch.StartNew();
            while (Interlocked.CompareExchange(ref _isFlushing, 1, 0) != 0 && sw.ElapsedMilliseconds < choToiDaMs)
                Thread.Sleep(10);
        }
        /// <summary>
        /// ServiceData ghi thẳng vào bảng nhật ký nhưng không có khóa mã hóa: hành động / ghi chú của chúng
        /// còn là chữ thường. Gọi lúc khởi động để mã hóa tại chỗ như mọi dòng khác (chỉ xét các dòng mới nhất). Không ném lỗi.
        /// </summary>
        public static void MaHoaDongDichVuGhi()
        {
            try
            {
                using var conn = new SqliteConnection(ConnectionString);
                conn.Open();
                var ds = new List<(long Id, string HanhDong, string GhiChu)>();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT ID, HanhDong, GhiChu FROM NhatKyUngDung " +
                                      "WHERE ID > (SELECT IFNULL(MAX(ID), 0) - 500 FROM NhatKyUngDung) " +
                                      "AND HanhDong <> '' AND HanhDong NOT LIKE 'AES:%';";
                    using var rd = cmd.ExecuteReader();
                    while (rd.Read())
                        ds.Add((rd.GetInt64(0), DocChuoi(rd, 1), DocChuoi(rd, 2)));
                }
                if (ds.Count == 0) return;
                using var transaction = conn.BeginTransaction();
                foreach (var d in ds)
                {
                    string hanhDong = MaHoaAnToan(d.HanhDong);
                    string ghiChu = MaHoaAnToan(d.GhiChu);
                    // Mã hóa lỗi trả chuỗi rỗng => giữ nguyên dòng chữ thường, không được làm mất nội dung
                    if (hanhDong.Length == 0 || (ghiChu.Length == 0 && !string.IsNullOrWhiteSpace(d.GhiChu))) continue;
                    using var cmd = conn.CreateCommand();
                    cmd.Transaction = transaction;
                    cmd.CommandText = "UPDATE NhatKyUngDung SET HanhDong = $HanhDong, GhiChu = $GhiChu WHERE ID = $ID;";
                    cmd.Parameters.AddWithValue("$HanhDong", hanhDong);
                    cmd.Parameters.AddWithValue("$GhiChu", ghiChu);
                    cmd.Parameters.AddWithValue("$ID", d.Id);
                    cmd.ExecuteNonQuery();
                }
                transaction.Commit();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[MaHoaDongDichVuGhi] {ex.Message}");
            }
        }
        private static void CleanupOldLogs()
        {
            try
            {
                using var conn = MoKetNoiGhi();
                using var countCmd =
                    conn.CreateCommand();
                countCmd.CommandText =
                    "SELECT COUNT(*) FROM NhatKyUngDung;";
                long totalRows =
                    Convert.ToInt64(
                        countCmd.ExecuteScalar());
                if (totalRows <= 50000)
                    return;
                using var transaction =
                    conn.BeginTransaction();
                using var cmd =
                    conn.CreateCommand();
                cmd.Transaction = transaction;
                cmd.CommandText = @"
DELETE FROM NhatKyUngDung
WHERE ID <
(
    SELECT MAX(ID) - 50000
    FROM NhatKyUngDung
);";
                int soDongXoa = cmd.ExecuteNonQuery();
                transaction.Commit();
                if (soDongXoa > 0)   // chỉ xếp vào hàng đợi, lượt xả sau mới ghi => không đệ quy
                    GhiNhatKy("SYSTEM", "Tự động dọn nhật ký cũ", $"Xóa {soDongXoa} dòng, giữ lại 50.000 dòng mới nhất");
            }
            catch (Exception ex)
            {
                Debug.WriteLine(
                    $"[CleanupOldLogs] {ex}");
            }
        }
        /// <summary>
        /// Đọc THÔ các dòng nhật ký có ID lớn hơn <paramref name="idLonHon"/>, xếp MỚI NHẤT TRƯỚC. KHÔNG giải mã gì
        /// (LoadTatCaNhatKy giải mã 5 cột x mọi dòng: việc nặng nhất khi mở Form1_9_HeThong_NhatKy). Cột nào cần hiển thị sẽ được giải mã sau, theo trang.
        /// Gọi với idLonHon = 0 để đọc toàn bộ; gọi với ID lớn nhất đang có để chỉ lấy các dòng mới.
        /// </summary>
        public static List<NhatKyModel> DocNhatKyTho(long idLonHon = 0)
        {
            var list = new List<NhatKyModel>(idLonHon > 0 ? 16 : 4096);
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT ID, ThoiGian, TenMay, ID_CPU, TaiKhoan, HanhDong, GhiChu FROM NhatKyUngDung WHERE ID > $id ORDER BY ID DESC;";
            cmd.Parameters.Add("$id", SqliteType.Integer).Value = idLonHon;
            using var rd = cmd.ExecuteReader();
            while (rd.Read())
            {
                list.Add(new NhatKyModel
                {
                    ID = rd.IsDBNull(0) ? 0 : rd.GetInt64(0),
                    ThoiGianRaw = DocChuoi(rd, 1),
                    TenMayRaw = DocChuoi(rd, 2),
                    ID_CPURaw = DocChuoi(rd, 3),
                    TaiKhoanRaw = DocChuoi(rd, 4),
                    HanhDongRaw = DocChuoi(rd, 5),
                    GhiChuRaw = DocChuoi(rd, 6),
                    DaGiaiMa = false,
                    DaGiaiMaBoLoc = false
                });
            }
            return list;
        }
        private static string DocChuoi(SqliteDataReader rd, int i) =>
            rd.IsDBNull(i) ? string.Empty : (Convert.ToString(rd.GetValue(i)) ?? string.Empty);
        private const string PREFIX_AES_V4 = Module_BaoMatAES.PREFIX_STEALTH_V4; // "AES:v4|"
        private const string PREFIX_AES_V2 = Module_BaoMatAES.PREFIX_STEALTH_V2; // "AES:v2|"
        /// <summary>
        /// Hàm mã hóa an toàn cho Nhật ký (Mặc định dùng V4 - AES-GCM)
        /// </summary>
        private static string MaHoaAnToan(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return value;
            // Tránh mã hóa lặp (nếu đã mã hóa V4 hoặc V2 rồi thì giữ nguyên)
            if (value.StartsWith(PREFIX_AES_V4, StringComparison.Ordinal) ||
                value.StartsWith(PREFIX_AES_V2, StringComparison.Ordinal) ||
                value.StartsWith(Module_BaoMatAES.PREFIX_NHATKY_V5, StringComparison.Ordinal))
            {
                return value;
            }
            // Module_BaoMatAES.MaHoa_NhatKy đã tự gắn "AES:v4|" ở đầu
            return Module_BaoMatAES.MaHoa_NhatKy(value);
        }
        // Mã hóa V5 cho cùng bản rõ luôn ra cùng chuỗi mã (xem Module_BaoMatAES), nên giá trị lặp lại (tài khoản, hành động,
        // tên máy, mã máy...) chỉ mã hóa MỘT lần thay vì mỗi dòng. Chỉ nhớ kết quả KHÁC RỖNG: rỗng là lỗi tạm, lần sau thử lại.
        // Chuỗi dài (ghi chú) không nhớ để tiết kiệm RAM.
        private const int MAX_DEM_MA_HOA_GHI = 4096;
        private const int MAX_DO_DAI_DEM_MA_HOA_GHI = 512;
        private static readonly ConcurrentDictionary<string, string> _demMaHoaGhi =
            new(Environment.ProcessorCount, 512, StringComparer.Ordinal);
        private static int _soDemMaHoaGhi;
        private static string MaHoaAnToanCoDem(string value)
        {
            if (string.IsNullOrWhiteSpace(value) || value.Length > MAX_DO_DAI_DEM_MA_HOA_GHI)
                return MaHoaAnToan(value);
            if (_demMaHoaGhi.TryGetValue(value, out string? daMa))
                return daMa;
            string kq = MaHoaAnToan(value);
            if (kq.Length == 0)
                return kq;
            // Đếm lượt "miss" (không gọi Count mỗi lần: ConcurrentDictionary.Count khóa mọi bucket)
            if (Interlocked.Increment(ref _soDemMaHoaGhi) > MAX_DEM_MA_HOA_GHI)
            {
                _demMaHoaGhi.Clear();
                Interlocked.Exchange(ref _soDemMaHoaGhi, 1);
            }
            _demMaHoaGhi[value] = kq;
            return kq;
        }
        /// <summary>
        /// Tạo bảng TuDong_XoaNhatKy (cột: "Chon_GiaiTri", không dấu) nếu chưa có. CSDL cũ có cột "Chọn_GiaiTri" (có dấu)
        /// hoặc "Chon_GiaTri" (tên sai do bản cũ của Form1_9_HeThong_NhatKy tạo) => đổi tên về "Chon_GiaiTri", giữ nguyên dữ liệu.
        /// </summary>
        public static void DamBaoBangTuDongXoa(SqliteConnection cn)
        {
            using (var cmd = cn.CreateCommand())
            {
                cmd.CommandText = @"CREATE TABLE IF NOT EXISTS TuDong_XoaNhatKy (
                    ID INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    Chon_GiaiTri TEXT
                );";
                cmd.ExecuteNonQuery();
            }
            Module_TenCotKhongDau.ChuanHoaCSDL3(cn);
        }
        public static void DocVaNapStatusLabelNhatKy()
        {
            // Chạy ngầm tác vụ đọc DB để không làm đơ UI của bất kỳ Form nào gọi tới nó
            Task.Run(() =>
            {
                try
                {
                    string luaChon = "Không xóa";
                    // Đảm bảo bảng cấu hình đã được khởi tạo
                    using var conn = new SqliteConnection(ConnectionString);
                    conn.Open();
                    using (var cmdSelect = conn.CreateCommand())
                    {
                        cmdSelect.CommandText = "SELECT Chon_GiaiTri FROM TuDong_XoaNhatKy WHERE ID = 1 LIMIT 1;";
                        var result = cmdSelect.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                            luaChon = result.ToString()!;
                    }
                    int soDongTuCsdl = luaChon switch
                    {
                        "1000 dòng xóa tự động" => 1000,
                        "5000 dòng xóa tự động" => 5000,
                        "10000 dòng xóa tự động" => 10000,
                        _ => 0
                    };
                    // Chuỗi định dạng hiển thị kết quả
                    string textHienThi = soDongTuCsdl > 0
                        ? $"Tài khoản: {Module_TaiKhoan.TenTaiKhoan_RAM} | Tự động xóa khi đạt {soDongTuCsdl} dòng"
                        : $"Tài khoản: {Module_TaiKhoan.TenTaiKhoan_RAM}";
                    // Tự động dò tìm Form1_9_HeThong_NhatKy trong danh sách các Form đang mở của ứng dụng
                    // BeginInvoke (KHÔNG chờ): luồng nền chỉ gửi việc cập nhật nhãn sang luồng UI rồi kết thúc. Invoke đồng bộ
                    // trước đây giữ 1 luồng ThreadPool đứng chờ UI rảnh và có nguy cơ khóa chéo nếu UI đang chờ chính tác vụ này.
                    var f10 = System.Windows.Forms.Application.OpenForms["Form1_9_HeThong_NhatKy"] as Form1_9_HeThong_NhatKy;
                    if (f10 != null && f10.IsHandleCreated && !f10.IsDisposed)
                    {
                        f10.BeginInvoke(new Action(() =>
                        {
                            if (f10.IsDisposed) return;
                            // Truy cập vào toolStripStatusLabel1 của Form1_9_HeThong_NhatKy thông qua thuộc tính hoặc hàm (Xem hướng dẫn bước 2)
                            f10.CapNhatVanBanStatusLabel(textHienThi);
                        }));
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"[DocVaNapStatusLabelNhatKy] Lỗi: {ex.Message}");
                }
            });
        }
        public static void HienThiHuongDanFormNhatKy(IWin32Window? chu = null)
        {
            string noiDung = string.Join("\n",
                "1. XEM NHẬT KÝ",
                "•  Trang ghi lại lịch sử thao tác trong phần mềm: thời gian, tên máy, mã máy, tài khoản, hành động, ghi chú.",
                "•  Bấm đúp vào một dòng để xem đầy đủ chi tiết của dòng đó.",
                "",
                "2. BỘ LỌC",
                "•  Chọn Máy tính hoặc Tài khoản: danh sách lọc theo mục vừa chọn.",
                "•  Chọn khoảng \"Từ ngày\" - \"đến\" rồi bấm \"Tiến hành lọc\".",
                "•  \"Làm mới\" (Khối điều khiển): đưa bộ lọc về mặc định.",
                "",
                "3. SẮP XẾP VÀ PHÂN TRANG (cuối bảng)",
                "•  \"Cũ trước\" / \"Mới trước\": đổi thứ tự theo thời gian.",
                "•  \"Trở lại\" / \"Tiếp theo\": chuyển trang.",
                "•  Số dòng/trang: nhập từ 1 đến 1000 (mặc định 500) rồi bấm \"Áp dụng\".",
                "",
                "4. MENU CHUỘT PHẢI TRÊN BẢNG",
                "•  Làm mới trang, xuất tệp Excel nhật ký, chuyển trang, quản lý tài khoản, xóa toàn bộ dữ liệu.",
                "",
                "5. PHÍM TẮT",
                "•  F5: làm mới trang     •  Ctrl + E: xuất Excel     •  Ctrl + T: quản lý tài khoản");
            Module_HopThoaiXanhLa.Hien(chu, "Hướng dẫn", "Hướng dẫn sử dụng trang Nhật ký",
                "Theo dõi, lọc và xuất lịch sử thao tác của phần mềm", noiDung, "Đã hiểu", rong: 900);
        }
    }
}