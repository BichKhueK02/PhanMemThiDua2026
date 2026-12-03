using System.Diagnostics;
namespace PhanMemThiDua2026
{
    /// <summary>
    /// Nạp trước Form1_05_HeThong_KhungChinh (giao diện chính) trong lúc người dùng còn ở form đăng nhập.
    /// - TẤT CẢ thao tác UI đều chạy trên luồng UI (không tạo Form ở luồng nền).
    /// - Trước khi bấm Đăng nhập: chia nhỏ từng bước, nhường khi người dùng đang gõ (Module_NhuongUI) và khi có "đèn đỏ".
    /// - Khi bấm Đăng nhập: <see cref="DamBaoSanSangAsync"/> bật chế độ TĂNG TỐC (Module_NhuongUI.TangToc) và dựng nốt Form1_05_HeThong_KhungChinh
    ///   NGAY, song song với việc xác thực (BCrypt) đang chạy ở luồng nền => thời gian chờ ~ max(BCrypt, dựng Form1_05_HeThong_KhungChinh) thay vì cộng dồn.
    /// - Mỗi lần chạy có "thế hệ" riêng: lần chạy tăng tốc thay thế mọi lần chạy cũ đang dở (lần cũ tự dừng ở bước kế tiếp),
    ///   nên không bị kẹt chờ "đèn đỏ" / "người dùng rảnh" của lần chạy trước.
    /// - Chỉ làm những việc KHÔNG phụ thuộc người dùng. Dữ liệu theo tài khoản vẫn nạp sau khi đăng nhập (Form1_05_HeThong_KhungChinh_Load).
    /// </summary>
    internal static class Module_GiaoDien_1_05_HeThong_KhungChinh
    {
        private static Form1_05_HeThong_KhungChinh? _form2;
        private static Task? _tacVuNap;
        private static int _theHe;                 // tăng mỗi lần có lần chạy mới -> lần chạy cũ tự dừng
        private static bool _daDung;               // form đã được lấy ra dùng -> dừng các bước nạp trước
        private static volatile bool _sanSang;     // Form1_05_HeThong_KhungChinh + trang chủ đã dựng xong (hiện được ngay)
        /// <summary>Gọi từ luồng UI (vd. Form1_01_HeThong_DangNhap sau khi hiện). An toàn khi gọi nhiều lần.</summary>
        public static Task NapTruocAsync(Func<bool> nguoiDungDaRoi)
        {
            if (_sanSang) return Task.CompletedTask;
            var t = _tacVuNap;
            if (t != null && !t.IsCompleted) return t;
            return _tacVuNap = ChayAsync(nguoiDungDaRoi);
        }
        /// <summary>
        /// Gọi từ luồng UI ngay khi người dùng bấm Đăng nhập (SAU khi đã đẩy việc xác thực xuống luồng nền).
        /// Dựng nốt Form1_05_HeThong_KhungChinh ở chế độ tăng tốc; Task hoàn tất khi sẵn sàng (hoặc bị dừng). Không bao giờ ném lỗi.
        /// </summary>
        public static async Task DamBaoSanSangAsync()
        {
            if (_sanSang || _daDung) return;
            Module_NhuongUI.TangToc = true;
            try
            {
                var t = _tacVuNap = ChayAsync(() => false);   // thế hệ mới: thay thế lần chạy cũ đang chờ nhường
                await t;
            }
            finally
            {
                Module_NhuongUI.TangToc = false;
            }
        }
        /// <summary>
        /// Gọi từ luồng UI sau khi xác thực THÀNH CÔNG, trước khi hiện Form1_05_HeThong_KhungChinh: chỉ chờ Trang chủ (Form1_06_HeThong_TrangChu) sẵn trong kho
        /// (tối đa <paramref name="toiDaMs"/>). Các trang khác nạp tiếp ở nền SAU khi Form1_05_HeThong_KhungChinh đã hiện, không chặn đăng nhập.
        /// Không bao giờ ném lỗi. Trả true nếu Trang chủ đã sẵn.
        /// </summary>
        public static async Task<bool> DamBaoTrangChuAsync(int toiDaMs)
        {
            var f = _form2;
            if (f == null || f.IsDisposed || !_sanSang) return false;   // Form1_05_HeThong_KhungChinh chưa dựng xong: Show() tự lo như cũ
            // Vô hiệu MỌI lượt nạp trước đang chạy (đổi thế hệ => Het() của chúng = true, tự dừng ở bước kế tiếp).
            // Không làm vậy thì lượt nạp lúc người dùng còn gõ, ở chế độ tăng tốc, sẽ đi tiếp sang Form2_01_PhanLoai_DanhSach/Form3_01_ThiDua_CaNhan... NGAY TRONG
            // lúc người dùng đang chờ vào (đo được: new Form2_01_PhanLoai_DanhSach chặn 450 ms). Trang chủ còn dở thì lượt chờ dưới đây làm nốt.
            Interlocked.Increment(ref _theHe);
            try { return await f.DamBaoTrangChuTrongKhoAsync(toiDaMs); }
            catch (Exception ex) { Debug.WriteLine("[Preload] DamBaoTrangChu: " + ex); return false; }
        }
        private static async Task ChayAsync(Func<bool> nguoiDungDaRoi)
        {
            int theHe = Interlocked.Increment(ref _theHe);
            bool Het() => _daDung || theHe != Volatile.Read(ref _theHe) || nguoiDungDaRoi();
            var sw = Stopwatch.StartNew();
            try
            {
                if (!Module_NhuongUI.TangToc)
                {
                    // Cho form đăng nhập hiện ra trước đã (người dùng gõ gì thì ChoRanhAsync bên dưới còn nhường tiếp)
                    await Task.Delay(100);
                    if (Het()) return;
                    await Module_UuTienDangNhap.NhuongAsync();   // vừa bấm Đăng nhập -> chưa dựng gì lúc này
                    if (Het()) return;
                }
                var f = _form2;
                if (f == null || f.IsDisposed)
                {
                    // 1. Nền: nạp danh sách CSDL (không đụng UI)
                    var taskDuLieu = Task.Run(() =>
                    {
                        try { Module_DataLoader.PreloadDanhSach(Module_DanduongGPS.DuongDanCSDL2); return true; }
                        catch (Exception ex) { Debug.WriteLine("[Preload] Module_DataLoader: " + ex.Message); return false; }
                    });
                    // 2. UI: tạo instance Form1_05_HeThong_KhungChinh (trên luồng UI)
                    using (Module_DoHieuNang.Doan("new Form1_05_HeThong_KhungChinh (InitializeComponent)"))
                        f = new Form1_05_HeThong_KhungChinh();
                    f.TacVuPreloadDuLieu = taskDuLieu;
                    _form2 = f;
                    Debug.WriteLine($"[Preload] new Form1_05_HeThong_KhungChinh: {sw.ElapsedMilliseconds} ms");
                    if (!Module_NhuongUI.TangToc)
                    {
                        await Task.Delay(30);
                        if (Het()) return;
                        await Module_UuTienDangNhap.NhuongAsync();
                        if (Het()) return;
                    }
                }
                // 3. UI: handle + trang chủ (+ vẽ thử nếu chưa tăng tốc). Gọi lại nhiều lần vẫn an toàn.
                bool xong;
                using (Module_DoHieuNang.Khoang($"Form1_05_HeThong_KhungChinh nạp trước giao diện (handle + Trang chủ){(Module_NhuongUI.TangToc ? " [tăng tốc]" : "")}"))
                    xong = await f.NapTruocGiaoDienAsync(Het);
                if (xong && theHe == Volatile.Read(ref _theHe)) _sanSang = true;
                Debug.WriteLine($"[Preload] giao diện {(xong ? "sẵn sàng" : "dừng giữa chừng")}: {sw.ElapsedMilliseconds} ms");
                // 4. KHO GIAO DIỆN: người dùng vẫn đang gõ -> nạp tiếp các trang (Trang chủ, Phân loại, Thống kê, Khen thưởng,
                //    Nhật ký, Cài đặt) vào RAM: Load + dữ liệu + vẽ thật 1 lần. Chạy riêng (không giữ Task này) để đăng nhập
                //    không phải chờ; bấm Đăng nhập -> tự đứng chờ ("đèn đỏ"), đăng nhập xong -> dừng, Form1_05_HeThong_KhungChinh làm nốt phần còn lại.
                if (xong && !Module_NhuongUI.TangToc && !Het())
                    _ = f.NapKhoAsync(Het, truocDangNhap: true);
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[Preload] Lỗi: " + ex);
                // Form dở dang -> bỏ đi để lần Lay() sau tạo mới sạch sẽ
                if (!_daDung)
                {
                    try { _form2?.Dispose(); } catch { }
                    _form2 = null;
                    _sanSang = false;
                }
            }
        }
        /// <summary>Lấy Form1_05_HeThong_KhungChinh để hiển thị (dùng bản đã nạp trước nếu có, nếu chưa thì tạo mới). Gọi trên luồng UI.</summary>
        public static Form1_05_HeThong_KhungChinh Lay()
        {
            _daDung = true;
            if (_form2 == null || _form2.IsDisposed)
                _form2 = new Form1_05_HeThong_KhungChinh();
            return _form2;
        }
    }
}