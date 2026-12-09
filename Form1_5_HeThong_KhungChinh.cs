///Phiên bản 2
using Krypton.Toolkit;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.InteropServices;
using static UIHelper;
namespace PhanMemThiDua2026
{
    //TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026
    public partial class Form1_5_HeThong_KhungChinh : Form
    {
        private readonly string _csdl2Path = Module_DanduongGPS.DuongDanCSDL2;
        private Form? _currentChild;
        private DateTime _lastClick = DateTime.MinValue;
        private SemaphoreSlim _huongDanLock = new(1, 1);
        private System.Windows.Forms.Timer timerTuDongAnMenu = null!;
        //private KryptonButton prevButton, currentButton, nextButton;
        private int sidebarWidth;    // chiều rộng ban đầu, sẽ lấy lúc Form Load
        private int sidebarMinWidth = 0;
        private int _switching = 0;
        private bool sidebarExpanded = true;
        private bool isLoaded = false; // xác định Form đã hoàn tất Load
        private bool _loadExecuted = false;
        private bool _isClosing = false;
        private static bool _daMoWelcome = false;
        private static int _soLanMoThongTinChungThu = 0; // tối đa 3 lần/phiên
        private bool AllowSwitch()
        {
            var now = DateTime.Now;
            if ((now - _lastClick).TotalMilliseconds < 250)
                return false;
            _lastClick = now;
            return true;
        }
        // Tạm dừng/bật lại việc vẽ của 1 control: gom cả đợt layout + vẽ thành 1 lần, hết cảnh "vẽ dần từng mảng"
        // ===== HIỆN FORM2 "MỘT PHÁT LÀ XONG" (cloak đến khi dựng + vẽ xong) =====
        // Trước đây Form1_5_HeThong_KhungChinh.Show() hiện ngay rồi mới dựng/vẽ dần (Form1_5_HeThong_KhungChinh_Load, trang chủ Form1_6_HeThong_TrangChu, bố cục khi phóng to)
        // -> người dùng thấy giao diện "vẽ từng mảng" + khựng. Giờ: cửa sổ vẫn Show bình thường (nên vẫn dựng và vẽ
        // đầy đủ vào bề mặt của DWM) nhưng bị "cloak" (ẩn khỏi màn hình). Khi đã nạp xong thì bỏ cloak: hiện nguyên vẹn.
        // Không dùng Opacity (đổi Opacity có thể tạo lại handle cả cây control). Windows không hỗ trợ cloak -> bỏ qua, chạy như cũ.
        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);
        private const int DWMWA_CLOAK = 13;
        private const int CLOAK_TOI_THIEU_MS = 180;   // đủ để khung hình đầu được vẽ xong
        private const int CLOAK_TOI_DA_MS = 2200;     // chốt chặn: luôn hiện dù có chuyện gì
        private bool _daCloak, _daHienXong;
        private System.Windows.Forms.Timer? _timerHien;
        private Stopwatch? _swHien;
        private Action? _sauKhiHien;
        /// <summary>Chạy hành động khi Form1_5_HeThong_KhungChinh đã hiện thật sự (vd. Form1_1_HeThong_DangNhap chỉ ẩn đi lúc này để không bị khoảng trống).</summary>
        public void SauKhiHienXong(Action hanhDong)
        {
            if (_daCloak) _sauKhiHien += hanhDong;
            else hanhDong();
        }
        /// <summary>true khi cửa sổ đã Show nhưng còn bị ẩn để dựng giao diện.</summary>
        internal bool DangAnChoHien => _daCloak;
        protected override void SetVisibleCore(bool value)
        {
            bool lanDau = value && !_daHienXong && !_daCloak && !DesignMode;
            if (lanDau) BatCloak();
            base.SetVisibleCore(value);
            if (lanDau && _daCloak) BatDauChoHien();
        }
        private void BatCloak()
        {
            try
            {
                IntPtr h = Handle;
                int v = 1;
                if (DwmSetWindowAttribute(h, DWMWA_CLOAK, ref v, sizeof(int)) == 0) _daCloak = true;
            }
            catch { _daCloak = false; }
        }
        private void BatDauChoHien()
        {
            _swHien = Stopwatch.StartNew();
            _timerHien = new System.Windows.Forms.Timer { Interval = 30 };
            _timerHien.Tick += (s, e) =>
            {
                long ms = _swHien!.ElapsedMilliseconds;
                // Sẵn sàng: Form1_5_HeThong_KhungChinh_Load xong (isLoaded) + khung hình đầu đã có thời gian vẽ, hoặc hết hạn chốt chặn
                if ((isLoaded && ms >= CLOAK_TOI_THIEU_MS) || ms >= CLOAK_TOI_DA_MS) GoCloak();
            };
            _timerHien.Start();
        }
        [DllImport("user32.dll")]
        private static extern bool RedrawWindow(IntPtr hWnd, IntPtr lprcUpdate, IntPtr hrgnUpdate, uint flags);
        private const uint RDW_INVALIDATE = 0x1, RDW_ERASE = 0x4, RDW_ALLCHILDREN = 0x80, RDW_UPDATENOW = 0x100;
        /// <summary>
        /// Gọi NGAY khi Form1_5_HeThong_KhungChinh_Load xong: vẽ đồng bộ toàn bộ cây control (1 khung hình hoàn chỉnh) rồi gỡ cloak luôn.
        /// Trước đây chỉ timer 30 ms gỡ cloak, mà WM_TIMER là thông điệp ưu tiên THẤP NHẤT (chỉ chạy khi hàng đợi trống):
        /// trang chủ (Form1_6_HeThong_TrangChu) nạp dữ liệu liên tục đẩy việc vào luồng giao diện -> timer bị "bỏ đói" ~0,5–1 giây,
        /// Form1_5_HeThong_KhungChinh xong rồi mà vẫn bị ẩn, form đăng nhập xoay tiếp. Timer vẫn giữ làm chốt chặn.
        /// </summary>
        private void HienNgayKhiSanSang()
        {
            if (!_daCloak || !IsHandleCreated || IsDisposed) return;
            try { RedrawWindow(Handle, IntPtr.Zero, IntPtr.Zero, RDW_INVALIDATE | RDW_ERASE | RDW_ALLCHILDREN | RDW_UPDATENOW); }
            catch { }
            GoCloak();
        }
        private void GoCloak()
        {
            var t = _timerHien; _timerHien = null;
            if (t != null) { t.Stop(); t.Dispose(); }
            if (!_daCloak) return;
            _daCloak = false;
            _daHienXong = true;
            try
            {
                if (IsHandleCreated)
                {
                    int v = 0;
                    DwmSetWindowAttribute(Handle, DWMWA_CLOAK, ref v, sizeof(int));
                }
            }
            catch { }
            var cb = _sauKhiHien; _sauKhiHien = null;
            try { cb?.Invoke(); } catch (Exception ex) { Debug.WriteLine("[Form1_5_HeThong_KhungChinh] SauKhiHienXong: " + ex.Message); }
        }
        protected override void OnHandleDestroyed(EventArgs e)
        {
            if (_daCloak && !IsDisposed && Disposing) { var t = _timerHien; _timerHien = null; t?.Stop(); t?.Dispose(); }
            base.OnHandleDestroyed(e);
        }
        // ===== ĐỔI DPI (vd. 125% -> 100%, kéo sang màn hình khác tỷ lệ) =====
        // sidebarWidth/sidebarMinWidth là số px chụp lúc Load: sau khi đổi DPI mà không tính lại thì bấm "Thu gọn/Mở rộng"
        // hay tự động thu gọn đặt menu về bề rộng của DPI cũ => thanh menu trái "thòi ra thụt vào" sai cỡ.
        protected override void OnDpiChanged(DpiChangedEventArgs e)
        {
            int cu = e.DeviceDpiOld, moi = e.DeviceDpiNew;
            base.OnDpiChanged(e);
            if (cu <= 0 || moi <= 0 || cu == moi || !IsHandleCreated) return;
            // Chờ WinForms co giãn xong toàn bộ control con (DeviceDpi của PanelLeft cập nhật sau OnDpiChanged)
            try { BeginInvoke(new Action(() => DongBoSidebarTheoDpi(cu, moi))); } catch (InvalidOperationException) { }
        }
        private void DongBoSidebarTheoDpi(int dpiCu, int dpiMoi)
        {
            if (IsDisposed || _isClosing) return;
            try
            {
                XoaAnhNhoTrang();   // ảnh nhớ chụp ở DPI cũ: không dùng lại
                if (_giaoDienCoDien)
                {
                    if (dpiCu > 0 && dpiMoi > 0 && dpiCu != dpiMoi)
                    {
                        sidebarWidth = (int)Math.Round(sidebarWidth * dpiMoi / (double)dpiCu);
                        sidebarMinWidth = (int)Math.Round(sidebarMinWidth * dpiMoi / (double)dpiCu);
                    }
                }
                else
                {
                    Module_SidebarHienDai.CapNhatTheoDpi(PanelLeft, DeviceDpi);
                    sidebarWidth = Module_SidebarHienDai.RongDayDu(DeviceDpi);
                    sidebarMinWidth = Module_SidebarHienDai.RongThuGon(DeviceDpi);
                }
                int rongDung = sidebarExpanded ? sidebarWidth : sidebarMinWidth;
                if (rongDung > 0 && PanelLeft.Width != rongDung)
                {
                    SuspendLayout();
                    try { PanelLeft.Width = rongDung; }
                    finally { ResumeLayout(true); }
                }
            }
            catch (Exception ex) { Debug.WriteLine("[Form1_5_HeThong_KhungChinh] Đồng bộ DPI sidebar: " + ex.Message); }
        }
        public Form1_5_HeThong_KhungChinh()
        {
            InitializeComponent();
            // Biểu tượng chứng thư số VẼ bằng GDI+ (thay ảnh GIF động 1,7 MB trước đây: hết giải mã ảnh lớn lúc dựng Form1_5_HeThong_KhungChinh)
            Module_BieuTuongMenu.GanBieuTuongChungThu(pictureBox3);
            ApplyPerformanceTuning();
            // 🎨 BO TRÒN GIAO DIỆN: áp cho form cha và tự động cho mọi form con (kể cả control tạo sau)
            // Sidebar kiểu web hiện đại (viên thuốc bo tròn, hover sáng, mục đang chọn màu trắng)
            // Kiểu giao diện người dùng chọn ở Form6_1_CaiDat_TrangChinh (Tab 2, mục 10) - đọc 1 lần lúc dựng, lỗi => "Hiện đại"
            _giaoDienCoDien = Module_KieuGiaoDien.LaCoDien(Module_KieuGiaoDien.DocTuCSDL2());
            Module_KieuGiaoDien.DangApDung = _giaoDienCoDien ? Module_KieuGiaoDien.CoDien : Module_KieuGiaoDien.HienDai;
            if (_giaoDienCoDien)
            {
                // "Cổ điển": menu trái tím lavender + thanh trên như Designer, ẩn menu là ẩn hẳn (bản trước 2026-11-23)
                Module_SidebarCoDien.KhoiTao(PanelLeft,
                kryptonButton1_Trangchu, kryptonButton1_XuLyData, kryptonButton1_CaiDatPhanMem,
                kryptonButton1_NhatKyPhanMem, kryptonButton1_ThongKe, kryptonButton1_KhenThuong,
                kryptonButton1_HuongDan, kryptonButton1_ThoatHeThong);
                checkBox1_TuDongAnMenu.ForeColor = Module_SidebarCoDien.ChuThuong;
                // Biểu tượng tự vẽ (ảnh gốc đã bỏ khỏi exe): màu chữ tím đậm của sidebar cổ điển, mục đang chọn => trắng
                Module_BieuTuongMenu.GanBieuTuongVeCoDien((int)Math.Round(24 * DeviceDpi / 96f), Module_SidebarCoDien.ChuThuong,
                kryptonButton1_Trangchu, kryptonButton1_XuLyData, kryptonButton1_CaiDatPhanMem,
                kryptonButton1_NhatKyPhanMem, kryptonButton1_ThongKe, kryptonButton1_KhenThuong,
                kryptonButton1_HuongDan, kryptonButton1_ThoatHeThong);
            }
            else
            {
                // Bộ màu thanh menu (Form6_1_CaiDat_TrangChinh > mục 9) - đọc lại từ csdl2 (chỉ đọc, rất nhanh) phòng khi bản nạp nền lúc khởi động chưa xong
                try { Module_MenuChuotPhai.KhoiTaoMauTuCSDL(Module_DanduongGPS.DuongDanCSDL2); } catch { }
                Module_SidebarHienDai.DatChuDe(Module_MenuChuotPhai.MauHienTai);
                Module_SidebarHienDai.KhoiTao(PanelLeft, PictureBox1, checkBox1_TuDongAnMenu,
                kryptonButton1_Trangchu, kryptonButton1_XuLyData, kryptonButton1_CaiDatPhanMem,
                kryptonButton1_NhatKyPhanMem, kryptonButton1_ThongKe, kryptonButton1_KhenThuong,
                kryptonButton1_HuongDan, kryptonButton1_ThoatHeThong);
                // Thanh trên kiểu web: nền trắng, kẻ mảnh, tiêu đề trái, chip người dùng có avatar bên phải
                Module_SidebarHienDai.KhoiTaoThanhTren(PanelTop, TableLayoutPanel1, TableLayoutPanel2,
                    kryptonButton1_MoMenuPhanMem, PictureBox2, Label1, Label2, pictureBox3, PanelContainer);
                BackColor = Module_SidebarHienDai.NenNoiDung;
                sidebarMinWidth = Module_SidebarHienDai.RongThuGon(PanelLeft);   // thu gọn = thanh icon, không ẩn hẳn
            }
            kryptonButton1_MoMenuPhanMem.Text = ChuNutThuGon;
            LopTruotMenu.ChuanBiNen();   // biên dịch sẵn hiệu ứng trượt menu ở nền: lần bấm đầu không bị trễ
            Module_GiaoDienBoTron.ApDung(this);
            // === THÊM ĐOẠN CODE NÀY ĐỂ HIỂN THỊ ICON TASKBAR ===
            // 🌟 ĐĂNG KÝ SỰ KIỆN: Cứ mỗi khi chữ của Label1 bị đổi, lập tức chạy hàm kiểm tra màu
            Label1.TextChanged += (s, e) => TuDongDoiMauLabelTieuDe();
            try
            {
                // Sử dụng lại icon ic_PhanMem có sẵn trong Resources của bạn
                using (var ms = new System.IO.MemoryStream(Properties.Resources.ic_PhanMem))
                {
                    this.Icon = new Icon(ms); // Gán icon cho Form 2
                }
            }
            catch (Exception)
            {
                // Bỏ qua nếu lỗi để không làm crash phần mềm
            }
            // Gọi hàm tô màu cho nút mặc định ngay khi khởi tạo
            // Thay 'btnTrangChu' bằng (Name) thực tế của nút trang chủ của bạn
            HighlightNavButton(kryptonButton1_Trangchu);
            this.WindowState = FormWindowState.Maximized;
            this.Text = "Phần mềm thi đua năm " + Module_HeThong.LayNamHeThong();
            this.KeyPreview = true; // bắt phím
            checkBox1_TuDongAnMenu.CheckedChanged -= checkBox1_TuDongAnMenu_CheckedChanged;
            checkBox1_TuDongAnMenu.CheckedChanged += checkBox1_TuDongAnMenu_CheckedChanged;
            Module_ThoatAnToan.KichHoatESC(this);
            try
            {
                kryptonButton1_HuongDan.Click -= kryptonButton1_HuongDan_Click;
                kryptonButton1_HuongDan.Click += kryptonButton1_HuongDan_Click;
            }
            catch
            {
            }
            this.Load += Form1_5_HeThong_KhungChinh_Load;
            this.Shown += Form1_5_HeThong_KhungChinh_Shown;
            this.FormClosing += Form1_5_HeThong_KhungChinh_FormClosing;
            PanelLeft.Dock = DockStyle.Left;
            PanelContainer.Dock = DockStyle.Fill;
            this.Controls.SetChildIndex(PanelContainer, 0);
            this.Controls.SetChildIndex(PanelLeft, 1);
            InitToolTips_GioiThieuVaMenu();
        }
        private async void Form1_5_HeThong_KhungChinh_Load(object? sender, EventArgs e)
        {
            try
            {
                using (Module_DoHieuNang.Khoang("Form1_5_HeThong_KhungChinh_Load (tổng, có await)"))
                    await Form1_5_HeThong_KhungChinh_LoadCore();
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
            }
        }
        private async Task Form1_5_HeThong_KhungChinh_LoadCore()
        {
            if (_loadExecuted) return;
            _loadExecuted = true;
            var sw = Stopwatch.StartNew();
            // 1. ĐỌC CSDL Ở LUỒNG NỀN: trước đây NapTaiKhoan + LayNamHeThong + LayPhienBan (3 lần mở SQLite + giải mã AES)
            //    chạy thẳng trên luồng giao diện lúc Show -> form đăng nhập đứng hình trước khi Form1_5_HeThong_KhungChinh kịp hiện.
            var tacVuDoc = Interlocked.Exchange(ref _tacVuThongTinKhoiDong, null);
            if (tacVuDoc == null || Environment.TickCount64 - _tickThongTinKhoiDong > 15000)
                tacVuDoc = Task.Run(DocThongTinKhoiDongNen);
            var (nam, phienBan) = await tacVuDoc;
            if (IsDisposed) return;
            Debug.WriteLine($"[Form1_5_HeThong_KhungChinh_Load] đọc CSDL nền: {sw.ElapsedMilliseconds} ms");
            // 2. KHỞI TẠO DỮ LIỆU NGƯỜI DÙNG (tài khoản đã nạp ở bước 1)
            using (Module_DoHieuNang.Doan("Form1_5_HeThong_KhungChinh_Load: KhoiTaoDuLieuNguoiDung"))
                KhoiTaoDuLieuNguoiDung(daNapTaiKhoan: true);
            // 3. KHỞI TẠO GIAO DIỆN
            using (Module_DoHieuNang.Doan("Form1_5_HeThong_KhungChinh_Load: KhoiTaoGiaoDien"))
                KhoiTaoGiaoDien(nam, phienBan);
            // 4. THIẾT LẬP TRẠNG THÁI MENU
            checkBox1_TuDongAnMenu.Checked = AppRuntime.TuDongAnMenu;
            // 5. KHỞI TẠO TIMER VÀ EVENT
            KhoiTaoTimerTuDongAnMenu();
            DangKySuKienTuDongAnMenu();
            if (checkBox1_TuDongAnMenu.Checked) ThuGonNgayKhiMo();   // đã lưu "Tự động thu gọn" => mở lên là menu đã thu gọn sẵn
            _ = Task.Run(EnsureSuKienThoatTonTai);   // CREATE TABLE + INSERT: không cần chặn luồng UI lúc mở form
            FormClosed += (s, ev) => Module_KhoGiaoDien.Huy();   // dọn kho giao diện (các trang chưa từng mở) khi thoát
            // 6. CẬP NHẬT UI BAN ĐẦU
            CapNhatMuiTenGiaoDien();
            // 7. ĐÁNH DẤU KHỞI TẠO HOÀN TẤT -> lớp "cloak" được gỡ ngay, form đăng nhập nhường chỗ.
            //    (Trước đây bước này còn CHỜ nạp xong danh sách CSDL; nếu người dùng đăng nhập sớm thì cloak
            //     chờ tới 2,2 giây trong lúc form đăng nhập đứng yên -> cảm giác "khựng một lúc mới vào được".)
            isLoaded = true;
            Debug.WriteLine($"[Form1_5_HeThong_KhungChinh_Load] sẵn sàng hiện: {sw.ElapsedMilliseconds} ms");
            // Vẽ 1 khung hoàn chỉnh + gỡ cloak ngay, không chờ timer. BẮT BUỘC qua BeginInvoke: dữ liệu đọc trước có thể đã xong
            // nên Form1_5_HeThong_KhungChinh_Load chạy trọn NGAY TRONG Show() khi cửa sổ chưa thật sự hiển thị -> RedrawWindow không vẽ được gì,
            // Form1_5_HeThong_KhungChinh hiện ra rồi mới vẽ dần từng mảng. BeginInvoke chạy ngay sau khi Show() xong (vẫn trước WM_TIMER).
            try { BeginInvoke(new Action(HienNgayKhiSanSang)); }
            catch (InvalidOperationException) { }
            // 8. VIỆC NỀN, KHÔNG CHẶN VIỆC HIỆN FORM
            _ = Task.Run(Form7_5_CongCu_HuongDanPDF.NapTruocThuVien);   // PDFium: lần mở Hướng dẫn đầu tiên không bị khựng
            _ = HoanTatPreloadDuLieuAsync();                    // danh sách CSDL (Module_DataLoader)
            SauKhiHienXong(() => _ = NapTruocTrangConSauKhiHienAsync());   // các trang nặng: dựng khi đã hiện + người dùng rảnh
        }
        private static Task<(int Nam, string PhienBan)>? _tacVuThongTinKhoiDong;
        /// <summary>
        /// Form1_1_HeThong_DangNhap gọi ngay khi xác thực THÀNH CÔNG (trước khi chờ dựng xong Form1_5_HeThong_KhungChinh): đọc trước các thông tin Form1_5_HeThong_KhungChinh_Load cần
        /// ở luồng nền, để lúc Show không còn phải chờ 3 lần mở SQLite nữa. Chỉ dùng cho lần Form1_5_HeThong_KhungChinh_Load kế tiếp.
        /// </summary>
        internal static void BatDauDocThongTinKhoiDong()
        {
            // Đăng nhập lại khi Form1_5_HeThong_KhungChinh đã Load (Form1_5_HeThong_KhungChinh_Load không chạy nữa) -> bản đọc trước bị bỏ dở; bản cũ quá 15 giây thì đọc lại
            if (_tacVuThongTinKhoiDong != null && Environment.TickCount64 - _tickThongTinKhoiDong < 15000) return;
            _tickThongTinKhoiDong = Environment.TickCount64;
            _tacVuThongTinKhoiDong = Task.Run(DocThongTinKhoiDongNen);
        }
        private static long _tickThongTinKhoiDong;
        /// <summary>Chạy ở luồng nền: các lần đọc CSDL mà Form1_5_HeThong_KhungChinh_Load cần (mỗi hàm tự mở/đóng kết nối riêng, an toàn đa luồng).</summary>
        private static (int Nam, string PhienBan) DocThongTinKhoiDongNen()
        {
            try { Module_TaiKhoan.NapTaiKhoanTuCSDL(); }
            catch (Exception ex) { Debug.WriteLine("[Form1_5_HeThong_KhungChinh_Load] NapTaiKhoan: " + ex.Message); }
            Module_HeThong.TuDongChuyenNamMoi();   // sang năm mới: đổi "Năm hiện tại" trước khi trang chính đọc năm
            int nam = Module_HeThong.LayNamHeThong();
            string phienBan = "";
            try { phienBan = Module_TaiKhoan.LayPhienBanPhanMem() ?? ""; }
            catch (Exception ex) { Debug.WriteLine("[Form1_5_HeThong_KhungChinh_Load] LayPhienBan: " + ex.Message); }
            AppRuntime.TuDongAnMenu = Module_TuDongThuGonMenu.Doc();   // ô "Tự động thu gọn" đã lưu trong csdl2
            return (nam, phienBan);
        }
        /// <summary>Chờ (không chặn UI) việc nạp danh sách CSDL xong; nếu chưa có ai nạp thì nạp ở nền.</summary>
        private async Task HoanTatPreloadDuLieuAsync()
        {
            bool daCoDuLieu = false;
            if (TacVuPreloadDuLieu != null)
            {
                try { daCoDuLieu = await TacVuPreloadDuLieu; }
                catch (Exception ex) { Debug.WriteLine(ex); }
            }
            if (!daCoDuLieu)
            {
                await Task.Run(() =>
                {
                    try { Module_DataLoader.PreloadDanhSach(_csdl2Path); }
                    catch (Exception ex) { Debug.WriteLine(ex); }
                });
            }
        }
        private void Form1_5_HeThong_KhungChinh_Shown(object? sender, EventArgs e)
        {
            // Quét ĐỆ QUY thư mục chuyển giao trên Desktop + đọc JSON + đối chiếu csdl3 ở LUỒNG NỀN.
            // Trước đây chạy thẳng trên luồng giao diện, đúng lúc Form1_5_HeThong_KhungChinh còn "cloak" -> timer gỡ cloak bị hoãn theo,
            // con trỏ chờ ở form đăng nhập xoay thêm. Hàm không đụng UI (thông báo đã tự BeginInvoke về luồng giao diện).
            _ = Task.Run(() =>
            {
                if (IsDisposed || _isClosing) return;
                Module_HeThong.ThongBaoHelper.KiemTraThuMucChuyenGiaoDesktop(this);
            });
            // Thu gọn CSDL định kỳ: tối thiểu 6 tháng / lần, chạy nền sau vài phút (đường dẫn đọc lúc chạy, không đọc lúc này)
            Module_BaoVeDuLieu.LenLichThuGonDinhKy(() => new[]
            {
                Module_DanduongGPS.DuongDanCSDL1, Module_DanduongGPS.DuongDanCSDL2,
                Module_DanduongGPS.DuongDanCSDL3, Module_DanduongGPS.DuongDanCSDL4
            });
        }
        // 🌟 BƯỚC 1: Khai báo biến đệm (Cache) lưu trữ năm ở ngoài hàm
        // 🌟 BƯỚC 2: Cập nhật lại hàm xử lý
        private void TuDongDoiMauLabelTieuDe()
        {
            if (Label1 == null) return;
            // Chuỗi gốc làm mốc so sánh (LayNamHeThong có bộ đệm)
            string chuoiTrangChu = $"PHẦN MỀM THI ĐUA NĂM {Module_HeThong.LayNamHeThong()}";
            // TỐI ƯU GIAO DIỆN: So sánh chuỗi và chỉ gán màu khi màu thực sự bị lệch (Chống chớp nháy màn hình)
            bool laTrangChu = Label1.Text.Trim().Equals(chuoiTrangChu, StringComparison.OrdinalIgnoreCase);
            Color mau = _giaoDienCoDien
                ? (laTrangChu ? Color.Green : Color.Blue)   // "Cổ điển": màu tiêu đề như bản gốc
                : Module_SidebarHienDai.MauTieuDe(laTrangChu);
            if (Label1.ForeColor != mau)
                Label1.ForeColor = mau;
        }
        public void KhoiTaoDuLieuNguoiDung(bool daNapTaiKhoan = false)
        {
            if (!daNapTaiKhoan) Module_TaiKhoan.NapTaiKhoanTuCSDL();   // Form1_5_HeThong_KhungChinh_Load đã nạp ở luồng nền thì bỏ qua
            if (!_giaoDienCoDien && sidebarWidth == 0 && IsHandleCreated && Module_SidebarHienDai.CapNhatTheoDpi(PanelLeft, DeviceDpi))
            {
                // Form1_5_HeThong_KhungChinh dựng ở DPI khác DPI màn hình thật (vd. vừa đổi tỷ lệ Windows mà chưa đăng xuất): đặt lại cỡ menu theo DPI thật
                sidebarMinWidth = Module_SidebarHienDai.RongThuGon(DeviceDpi);
                if (sidebarExpanded) PanelLeft.Width = Module_SidebarHienDai.RongDayDu(DeviceDpi);
            }
            sidebarWidth = PanelLeft.Width;
            string ten = SessionInfo.TenTaiKhoan;
            DateTime thoiGian = SessionInfo.ThoiGianDangNhap;
            if (!_giaoDienCoDien) Module_SidebarHienDai.DatNguoiDung(Label2, ten);
            if (string.IsNullOrWhiteSpace(ten))
            {
                Label2.Text = "Xin chào!";
                return;
            }
            // Nếu thời gian không hợp lệ thì dùng DateTime.Now
            if (thoiGian == default)
                thoiGian = DateTime.Now;
            bool laNgayChan = (thoiGian.Day & 1) == 0; // nhanh hơn %
            Label2.Text = laNgayChan
                ? $"Đăng nhập bởi: {ten} vào lúc {thoiGian:HH:mm dd/MM/yyyy}"
                : $"Xin chào! {ten} bạn truy cập lúc {thoiGian:HH:mm dd/MM/yyyy}";
            // 🚀 KHỞI ĐỘNG HỆ THỐNG QUẢN LÝ HÌNH ẢNH TRANG CHỦ THEO CSDL
            KhoiTaoHeThongHinhNenAsync();
        }
        // BỘ NÃO QUẢN LÝ HÌNH ẢNH TRANG CHỦ (CÁ NHÂN HÓA UX THEO CSDL2)
        private System.Windows.Forms.Timer? _timerHinhNen;
        public async void KhoiTaoHeThongHinhNenAsync()
        {
            try
            {
                // 1. Đọc cấu hình từ CSDL (Chạy ngầm không block UI)
                string cheDo = await Task.Run(() => Module_HinhAnhTrangChu.DocCauHinhThoiGian());
                // 2. Nếu là Mặc định -> Tắt Timer, lấy hình cố định
                if (cheDo == "Mặc định")
                {
                    _timerHinhNen?.Stop();
                    Image? hinhMacDinh = await Task.Run(() => Module_HinhAnhTrangChu.LayHinhMacDinh());
                    CapNhatPictureBoxNgayLapTuc(hinhMacDinh);
                    return;
                }
                // 3. Nếu có đổi hình -> Xác định Timer
                int ms = 15000; // Khởi tạo gốc là 15 giây
                if (cheDo == "30 giây") ms = 30000;
                else if (cheDo == "1 phút") ms = 60000;
                // Khởi tạo Timer nếu chưa có
                if (_timerHinhNen == null)
                {
                    _timerHinhNen = new System.Windows.Forms.Timer();
                    _timerHinhNen.Tick += (s, e) => ThucThiDoiAnhNgam();
                }
                _timerHinhNen.Interval = ms;
                _timerHinhNen.Start();
                // Ép lấy ảnh 1 lần ngay lập tức để không bị trống màn hình lúc chờ nhịp Timer đầu
                ThucThiDoiAnhNgam();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Lỗi khởi tạo hệ thống hình: {ex.Message}");
            }
        }
        // Tách việc xử lý nền
        private int _isChangingImage = 0;
        private async void ThucThiDoiAnhNgam()
        {
            if (Interlocked.Exchange(ref _isChangingImage, 1) == 1)
                return;
            try
            {
                var hinhMoi = await Task.Run(() => Module_HinhAnhTrangChu.LayHinhTiepTheo());
                CapNhatPictureBoxNgayLapTuc(hinhMoi);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
            }
            finally
            {
                Interlocked.Exchange(ref _isChangingImage, 0);
            }
        }
        // Tách việc xử lý UI (Chống rác RAM)
        private void CapNhatPictureBoxNgayLapTuc(Image? hinhMoi)
        {
            UIHelper.SafeInvoke(this, () =>
            {
                if (hinhMoi != null && PictureBox1 != null && !PictureBox1.IsDisposed)
                {
                    // Lấy hình cũ ra để chờ dọn dẹp
                    Image? hinhCu = PictureBox1.Image;
                    // Gắn hình mới vào và ép vẽ ngay lập tức
                    PictureBox1.Image = hinhMoi;
                    PictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
                    // 🛑 Kỹ thuật chống tràn RAM
                    if (hinhCu != null && !ReferenceEquals(hinhCu, hinhMoi))
                    {
                        hinhCu.Dispose();
                    }
                }
            });
        }
        private void KhoiTaoGiaoDien(int namHienTai, string phienBan)
        {
            OpenChildForm<Form1_6_HeThong_TrangChu>(
                $"PHẦN MỀM THI ĐUA NĂM {namHienTai}");
            // Khen thưởng có ở CẢ 3 chế độ (CBCS / Tân binh / Học viên - mỗi chế độ bộ bảng riêng) => nút luôn hiện
            try
            {
                if (kryptonButton1_KhenThuong != null)
                {
                    kryptonButton1_KhenThuong.Visible = true;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Lỗi kiểm tra phiên bản để ẩn nút Khen thưởng: {ex.Message}");
            }
        }
        private void CapNhatMuiTenGiaoDien()
        {
            UIHelper.SafeInvoke(this, () =>
            {
                if (PictureBox2 == null || PictureBox2.IsDisposed) return;
                // Xác định hình ảnh mới từ Resources
                Image hinhMoi = sidebarExpanded
                    ? Properties.Resources.SangTrai
                    : Properties.Resources.SangPhai;
                // Cấu hình chuẩn hiển thị
                PictureBox2.Image = hinhMoi;
                // 🛠️ ĐỔI THÀNH ZOOM: Thu phóng ảnh vừa vặn trọn vẹn vào khung mà không bị méo (giữ nguyên tỷ lệ)
                PictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            });
        }
        private void KhoiTaoTimerTuDongAnMenu()
        {
            if (timerTuDongAnMenu != null) return;
            timerTuDongAnMenu = new System.Windows.Forms.Timer
            {
                Interval = 3000
            };
            timerTuDongAnMenu.Tick += TimerTuDongAnMenu_Tick;
        }
        private void DangKySuKienTuDongAnMenu()
        {
            this.MouseMove -= Form_MouseMove;
            this.KeyDown -= Form_KeyDown;
            PanelContainer.MouseMove -= PanelContainer_MouseMove;
            this.MouseMove += Form_MouseMove;
            this.KeyDown += Form_KeyDown;
            PanelContainer.MouseMove += PanelContainer_MouseMove;
        }
        private void Form_MouseMove(object? sender, MouseEventArgs e)
        {
            ResetTuDongAnMenu();
        }
        private void Form_KeyDown(object? sender, KeyEventArgs e)
        {
            ResetTuDongAnMenu();
        }
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            try
            {
                if (Module_PhimTat.ChuyenVaoTrangDangXem(ref msg, keyData, PanelContainer)) return true;
            }
            catch (Exception ex) { Debug.WriteLine("[Form1_5_HeThong_KhungChinh] Chuyển phím tắt: " + ex.Message); }
            return base.ProcessCmdKey(ref msg, keyData);
        }
        private void PanelContainer_MouseMove(object? sender, MouseEventArgs e)
        {
            ResetTuDongAnMenu();
        }
        private void InitToolTips_GioiThieuVaMenu()
        {
            var toolTip_GT = new System.Windows.Forms.ToolTip
            {
                IsBalloon = true,
                ToolTipTitle = Module_HeThong.Goi_Y_Thao_Tac,
                ToolTipIcon = ToolTipIcon.Info,
                // UX: nhẹ – nhanh – không gây phiền
                InitialDelay = 200,
                AutoPopDelay = 1500,
                ReshowDelay = 100,
                ShowAlways = true
            };
            var tips = new Dictionary<System.Windows.Forms.Control, string>
    {
        { pictureBox3, "Xem giới thiệu về chứng thư số và chữ ký số" }
    };
            foreach (var tip in tips)
            {
                if (tip.Key != null)
                    toolTip_GT.SetToolTip(tip.Key, tip.Value);
            }
        }
        private void TimerTuDongAnMenu_Tick(object? sender, EventArgs e)
        {
            if (_isClosing) return;
            timerTuDongAnMenu?.Stop();
            if (sidebarExpanded && PanelLeft.IsHandleCreated)
                AnMenu();
        }
        private long _lastResetAnMenuTick;
        private void ResetTuDongAnMenu()
        {
            if (!checkBox1_TuDongAnMenu.Checked) return;
            if (timerTuDongAnMenu == null) return;
            // MouseMove bắn hàng trăm lần/giây: không Stop/Start timer (SetTimer/KillTimer) mỗi lần
            long now = Environment.TickCount64;
            if (timerTuDongAnMenu.Enabled && now - _lastResetAnMenuTick < 300) return;
            _lastResetAnMenuTick = now;
            timerTuDongAnMenu.Stop();
            timerTuDongAnMenu.Start();
        }
        private bool _giaoDienCoDien;   // true = kiểu "Cổ điển" (xem Module_KieuGiaoDien)
        // ===== CHUYỂN TRANG TỨC THÌ (Hiện đại): ẢNH NHỚ CỦA TỪNG TRANG =====
        // Mỗi lần rời 1 trang: lưu ảnh vùng nội dung của trang đó. Lần sau bấm vào trang ấy: ảnh hiện NGAY (lớp phủ layered,
        // DWM ghép hình - không chờ luồng giao diện) trong khi trang thật được dựng/vẽ phía sau, rồi thay vào bằng nhịp mờ ngắn.
        // => người dùng thấy trang mới "ra ngay" như web thay vì đứng hình 70–180 ms (vẽ lại lưới Krypton) rồi mới hiện.
        // Ảnh chỉ dùng khi cùng kích thước vùng nội dung (đổi cỡ cửa sổ / thu gọn menu => tự bỏ qua, dùng ảnh trang cũ).
        private readonly Dictionary<Type, Bitmap> _anhNhoTrang = new();
        private const int SoAnhNhoToiDa = 8;   // ~6 MB/ảnh ở 1920x1080 => tối đa ~50 MB
        private LopChuyenTrang? PhuAnhChuyenTrang(Type trangCu, Type trangDich)
        {
            var anhCu = LopChuyenTrang.ChupVung(PanelContainer, out var vung);
            if (anhCu == null) return null;
            // Lưu ảnh trang đang rời đi (thay ảnh cũ của nó)
            if (_anhNhoTrang.TryGetValue(trangCu, out var cu)) cu.Dispose();
            _anhNhoTrang[trangCu] = anhCu;
            if (_anhNhoTrang.Count > SoAnhNhoToiDa)
                foreach (var k in _anhNhoTrang.Keys.Where(k => k != trangCu && k != trangDich).Take(_anhNhoTrang.Count - SoAnhNhoToiDa).ToList())
                { _anhNhoTrang[k].Dispose(); _anhNhoTrang.Remove(k); }
            // Có ảnh trang đích đúng kích thước => hiện ngay trang đích; không thì giữ hình trang cũ (che cảnh vẽ dở)
            // Nhịp mờ NGẮN: mờ dài (160 ms) làm trang cũ và trang mới chồng lên nhau như "bóng ma" - người dùng thấy khựng,
            // không mượt (chụp từng khung 23/11: trang mới đã vẽ xong mà vẫn còn bóng trang cũ thêm ~160 ms).
            if (_anhNhoTrang.TryGetValue(trangDich, out var anhDich) && anhDich.Size == anhCu.Size)
                return LopChuyenTrang.BatDau(this, anhDich, vung, thoiGianMoMs: 60);
            return LopChuyenTrang.BatDau(this, anhCu, vung, thoiGianMoMs: 80);
        }
        /// <summary>Bỏ toàn bộ ảnh nhớ trang (dữ liệu/bố cục các trang vừa đổi lớn, vd. đổi phiên bản).</summary>
        private void XoaAnhNhoTrang()
        {
            foreach (var a in _anhNhoTrang.Values) a.Dispose();
            _anhNhoTrang.Clear();
        }
        /// <summary>Form6_1_CaiDat_TrangChinh gọi sau khi lưu "Chọn màu sắc menu hệ thống": kiểu Hiện đại tô lại thanh menu trái NGAY (Cổ điển: không đổi).</summary>
        public void ApDungMauMenu(string? tenMau)
        {
            if (_giaoDienCoDien || IsDisposed) return;
            // Gọi thẳng khi đang ở luồng giao diện (SafeInvoke bỏ qua nếu form chưa có handle); luồng khác => chuyển về luồng giao diện
            if (InvokeRequired) { try { BeginInvoke(new Action(() => ApDungMauMenu(tenMau))); } catch (InvalidOperationException) { } return; }
            Module_SidebarHienDai.ApDungChuDe(PanelLeft, tenMau);
        }
        /// <summary>Form6_1_CaiDat_TrangChinh gọi sau khi lưu "Tự động xóa nhật ký": trang Nhật ký đã nạp thì áp ngưỡng mới ngay.</summary>
        public void ApDungTuDongXoaNhatKy()
        {
            if (_forms.TryGetValue(typeof(Form1_9_HeThong_NhatKy), out var f) && f is Form1_9_HeThong_NhatKy nhatKy && !nhatKy.IsDisposed)
                nhatKy.ApDungCauHinhTuDongXoa();
        }
        /// <summary>
        /// Form6_1_CaiDat_TrangChinh gọi sau khi lưu "Năm hiện tại" khác năm đang dùng: mọi trang đã dựng đổi theo ngay trong phiên này.
        /// Các trang còn lại đọc Module_HeThong.LayNamHeThong() lúc dùng nên không cần báo.
        /// </summary>
        public void ApDungNamHeThongMoi(int nam)
        {
            if (IsDisposed) return;
            Text = "Phần mềm thi đua năm " + nam;
            XoaAnhNhoTrang();                 // ảnh nhớ của các trang còn ghi năm cũ
            Module_LichXet.BaoThayDoi();      // lịch tuần/tháng tính theo năm: Form3_2_ThiDua_CaNhan nạp lại cột (hủy Form3_9_ThiDua_TinhPhanLoaiThang), Form3_8_ThiDua_KetQuaTuan dựng lại
            Module_HoSoThiDua.Huy();          // Form3_7_ThiDua_HoSoCBCS/Form3_8_ThiDua_KetQuaTuan giữ trong RAM có nhãn theo năm
            // Khen thưởng (Form4_1_KhenThuong_Vo + trang con) ghi năm vào menu, tiêu đề, ô Ghi chú => dựng lại ở lần mở sau
            if (_forms.TryGetValue(typeof(Form4_1_KhenThuong_Vo), out var khenThuong) && khenThuong != _currentChild)
            {
                khenThuong.Dispose();
                _forms.TryRemove(typeof(Form4_1_KhenThuong_Vo), out _);
            }
            if (_forms.TryGetValue(typeof(Form3_1_ThiDua_Vo), out var f) && f is Form3_1_ThiDua_Vo thongKe && !thongKe.IsDisposed)
                thongKe.CapNhatNhanNam();
        }
        private string ChuNutThuGon => _giaoDienCoDien ? "Ẩn menu" : "≡   Thu gọn menu";
        private string ChuNutMoRong => _giaoDienCoDien ? "Hiện menu" : "≡   Mở rộng menu";
        private void AnMenu()
        {
            // Đổi chữ nút + mũi tên và VẼ NGAY trước khi đổi bề rộng (đổi rộng + vẽ lại trang mất ~0,2 s): bấm là thấy nút phản hồi
            sidebarExpanded = false;
            kryptonButton1_MoMenuPhanMem.Text = ChuNutMoRong;
            CapNhatMuiTenGiaoDien();
            VeNgayNutMenu();
            DoiRongMenu(sidebarMinWidth);
        }
        /// <summary>
        /// Mở Form1_5_HeThong_KhungChinh khi ô "Tự động thu gọn" đã tích: thu gọn menu NGAY lúc dựng (form còn ẩn/cloak) — không hiệu ứng trượt,
        /// không chờ 3 giây => người dùng thấy ngay menu dạng thanh icon.
        /// </summary>
        private void ThuGonNgayKhiMo()
        {
            try
            {
                if (!sidebarExpanded) return;
                if (sidebarWidth <= 0) sidebarWidth = PanelLeft.Width;   // giữ bề rộng đầy đủ để lúc mở lại menu
                sidebarExpanded = false;
                kryptonButton1_MoMenuPhanMem.Text = ChuNutMoRong;
                CapNhatMuiTenGiaoDien();
                DoiRongMenuNgay(sidebarMinWidth);
            }
            catch (Exception ex) { Debug.WriteLine("[Form1_5_HeThong_KhungChinh] Thu gọn menu khi mở: " + ex.Message); }
        }
        private void HienMenu()
        {
            sidebarExpanded = true;
            kryptonButton1_MoMenuPhanMem.Text = ChuNutThuGon;
            CapNhatMuiTenGiaoDien();
            VeNgayNutMenu();
            DoiRongMenu(sidebarWidth);
        }
        private void VeNgayNutMenu()
        {
            try { kryptonButton1_MoMenuPhanMem.Update(); PictureBox2.Update(); } catch { }
        }
        // Bấm Thu gọn/Mở rộng khi menu đang trượt: không bỏ qua (người dùng tưởng nút "không nhận") mà ghi nhận, trượt xong làm tiếp
        private System.Windows.Forms.Timer? _timerBamMenuCho;
        private int _soBamMenuCho;
        private void ChoTruotXongRoiBam()
        {
            _soBamMenuCho = (_soBamMenuCho + 1) % 2;   // bấm 2 lần trong lúc trượt = về như cũ
            if (_timerBamMenuCho == null)
            {
                _timerBamMenuCho = new System.Windows.Forms.Timer { Interval = 15 };
                _timerBamMenuCho.Tick += (s, e) =>
                {
                    if (LopTruotMenu.DangChay) return;
                    _timerBamMenuCho!.Stop();
                    if (_soBamMenuCho == 0 || _isClosing || IsDisposed) { _soBamMenuCho = 0; return; }
                    _soBamMenuCho = 0;
                    DoiTrangThaiMenu();
                };
            }
            _timerBamMenuCho.Start();
        }
        private void DoiTrangThaiMenu()
        {
            if (sidebarExpanded) AnMenu();
            else HienMenu();
        }
        private readonly ConcurrentDictionary<Type, Form> _forms = new();
        /// <summary>
        /// Hiện một trang phụ (vd. Form3_9_ThiDua_TinhPhanLoaiThang mở từ Form3_2_ThiDua_CaNhan) đè lên trang đang xem trong PanelContainer, vẽ 1 lần như khi chuyển trang:
        /// phủ ảnh trang cũ (Hiện đại), dựng + vẽ trang phụ phía sau rồi mờ dần. Không đổi trang hiện hành của menu.
        /// </summary>
        public void HienTrangPhu(Form trang)
        {
            LopChuyenTrang? lop = null;
            try
            {
                if (!_giaoDienCoDien && _daHienXong && !_daCloak)
                {
                    using var anh = LopChuyenTrang.ChupVung(PanelContainer, out var vung);
                    if (anh != null) lop = LopChuyenTrang.BatDau(this, anh, vung, thoiGianMoMs: 80);
                }
                PanelContainer.SuspendLayout();
                Module_HeThong.TamDungVe(PanelContainer);
                try
                {
                    PanelContainer.Controls.Add(trang);
                    trang.BringToFront();
                    trang.Show();
                }
                finally
                {
                    PanelContainer.ResumeLayout(true);
                    Module_KhoGiaoDien.VeLaiNgay(PanelContainer);
                }
            }
            finally { lop?.KetThuc(); }
        }
        public void OpenChildForm<T>(string title = "") where T : Form, new()
        {
            if (_isClosing || IsDisposed) return;
            if (Interlocked.Exchange(ref _switching, 1) == 1)
                return; // chống spam click
            LopChuyenTrang? lopChuyen = null;
            try
            {
                if (InvokeRequired)
                {
                    BeginInvoke(new Action(() => OpenChildForm<T>(title)));
                    return;
                }
                var type = typeof(T);
                if (_currentChild != null &&
     !_currentChild.IsDisposed &&
     _currentChild.GetType() == type)
                {
                    // Bấm lại đúng trang đang xem trong lúc trang tra cứu gần đây đang đè lên => đóng trang đè
                    if (type == typeof(Form2_1_PhanLoai_Vo)) TrangTraCuuGanDayDangMo()?.DongTrang();
                    return;
                }
                if (!DongTrangNhapLieuDangMo()) return;   // chưa ghi được dữ liệu vừa nhập => ở lại trang nhập liệu
                // Mỗi lần chuyển trang (khi không có phiên đo nào đang chạy) mở một phiên đo ngắn 3 s: đo cả phần đồng bộ lúc bấm
                // lẫn các việc chạy tiếp sau đó (Load/dữ liệu/vẽ) -> biết chính xác vì sao "đơ khi chuyển trang".
                if (!Module_DoHieuNang.DangDo) Module_DoHieuNang.BatDau($"Chuyển trang {type.Name}", toiDaMs: 3000);
                using var _do = !Module_DoHieuNang.DangDo ? null : Module_DoHieuNang.Doan($"Mở trang {type.Name}" +
                    (_forms.TryGetValue(type, out var coSan) && !coSan.IsDisposed
                        ? (Module_KhoGiaoDien.LaTrongKho(coSan) ? " (lấy từ kho)" : " (đã mở trước đó)")
                        : " (CHƯA có trong kho - dựng mới)"));
                // Hiện đại: phủ ảnh trang cũ, trang mới dựng + vẽ phía sau, rồi mờ dần (xem LopChuyenTrang). Chỉ khi Form1_5_HeThong_KhungChinh đã hiện
                // xong (không phải lúc khởi động còn "cloak") và đang có trang để chuyển đi.
                if (!_giaoDienCoDien && _daHienXong && !_daCloak && _currentChild != null && !_currentChild.IsDisposed)
                    lopChuyen = PhuAnhChuyenTrang(_currentChild.GetType(), type);
                if (!_forms.TryGetValue(type, out var form) || form.IsDisposed)
                    _forms[type] = form = new T();
                var formCu = _currentChild;
                PanelContainer.SuspendLayout();
                Module_HeThong.TamDungVe(PanelContainer);   // chặn vẽ dần: layout form con xong mới vẽ 1 lần duy nhất
                try
                {
                    if (form.TopLevel) form.TopLevel = false;
                    if (form.FormBorderStyle != FormBorderStyle.None) form.FormBorderStyle = FormBorderStyle.None;
                    if (form.Dock != DockStyle.Fill) form.Dock = DockStyle.Fill;
                    if (!PanelContainer.Controls.Contains(form))
                    {
                        // trang dựng sẵn trong KHO: chỉ đổi cha cửa sổ, không dựng/nạp lại
                        using (Module_DoHieuNang.Doan($"  {type.Name}: đổi cha (kho -> PanelContainer)")) PanelContainer.Controls.Add(form);
                    }
                    form.BringToFront();   // đưa lên trên TRƯỚC khi Show: tránh layout/vẽ 2 lần như trước (Show rồi mới BringToFront)
                    // Trang Phân loại mở lần đầu mà chưa dựng sẵn xong: đặt đúng cỡ + tạo cửa sổ con trước khi Show
                    if (form is Form2_1_PhanLoai_Vo f56)
                        using (Module_DoHieuNang.Doan($"  {type.Name}: chuẩn bị trước Show")) f56.ChuanBiHienLanDau(PanelContainer.ClientRectangle);
                    else if (form is Form6_1_CaiDat_TrangChinh f12)
                        using (Module_DoHieuNang.Doan($"  {type.Name}: chuẩn bị trước Show")) f12.ChuanBiHienLanDau(PanelContainer.ClientRectangle);
                    using (Module_DoHieuNang.Doan($"  {type.Name}: Show")) form.Show();
                    using (Module_DoHieuNang.Doan($"  {formCu?.GetType().Name}: Hide trang cũ")) formCu?.Hide();        // phủ form mới rồi mới ẩn form cũ -> không bị chớp nền
                    TrangTraCuuGanDayDangMo()?.DongTrang(veTrangPhanLoai: false);   // sang trang khác: ẩn trang đè, trả dữ liệu
                    _currentChild = form;
                }
                finally
                {
                    using (Module_DoHieuNang.Doan($"  {type.Name}: ResumeLayout (dàn trang)")) PanelContainer.ResumeLayout(true);
                    // LUÔN bật lại vẽ, kể cả khi lỗi. Vẽ NGAY cả trang trong 1 lượt (đệm tổng hợp) thay vì để vẽ dần từng control.
                    using (Module_DoHieuNang.Doan($"  {type.Name}: vẽ lại cả trang (VeLaiNgay)")) Module_KhoGiaoDien.VeLaiNgay(PanelContainer);
                }
                if (!string.IsNullOrWhiteSpace(title))
                    Label1.Text = title;
                Module_DoHieuNang.DoChiPhiVe(form);   // chẩn đoán (chỉ khi PMTD_DO_VE=1)
            }
            finally
            {
                lopChuyen?.KetThuc();   // trang mới đã vẽ xong phía sau => lớp phủ mờ dần (kể cả khi có lỗi)
                Interlocked.Exchange(ref _switching, 0);
            }
        }
        private Form2_11_PhanLoai_TraCuuThiDuaGanDay? TrangTraCuuGanDayDangMo() =>
            PanelContainer.Controls.OfType<Form2_11_PhanLoai_TraCuuThiDuaGanDay>().FirstOrDefault(f => f.Visible && !f.IsDisposed);
        /// <summary>
        /// Trang nhập liệu (Form2_3_PhanLoai_NhapCBCS) nằm đè lên trang Phân loại. Chuyển sang trang khác thì ghi dữ liệu vào danh sách gốc
        /// rồi đóng hẳn, để trang sắp mở đọc được ngay. false = chưa ghi được, không chuyển trang.
        /// </summary>
        private bool DongTrangNhapLieuDangMo()
        {
            var f60 = PanelContainer.Controls.OfType<Form2_3_PhanLoai_NhapCBCS>().FirstOrDefault(f => f.Visible && !f.IsDisposed);
            if (f60 == null) return true;
            if (!f60.GhiDuLieuTruocKhiRoiTrang()) return false;
            f60.Close();   // Form2_2_PhanLoai_DanhSach hiện lại và nạp lại danh sách (FormClosed của Form2_3_PhanLoai_NhapCBCS)
            return true;
        }
        private void MoMenuPhanMem_Click(object? sender, EventArgs e)
        {
            ResetTuDongAnMenu();
            if (LopTruotMenu.DangChay) { ChoTruotXongRoiBam(); return; }   // đang trượt (~0,3 s): trượt xong làm tiếp
            DoiTrangThaiMenu();
        }
        // 1. Thêm từ khóa 'async' vào chữ ký của sự kiện
        private async void Btn_Trangchu_Click(object? sender, EventArgs e)
        {
            DongToanBoHuongDanSuDung(); //
            if (!AllowSwitch()) return;
            //ClosePdfIfOpen(); // 🔹 add ở đây
            // Gọi hàm đổi màu và truyền nút hiện tại vào
            HighlightNavButton((KryptonButton)sender!);
            // BẮT ĐẦU CODE GỐC
            // 🔹 Nếu Form7_3_CongCu_ChuyenGiaoDuLieu đang mở, giải phóng PDF trước
            //if (_currentChild is Form7_5_CongCu_HuongDanPDF pdfForm)
            //{
            //    pdfForm.DisposePdf();   // giải phóng file PDF
            //    pdfForm.Hide();         // ẩn form
            //    _currentChild = null;   // clear current child
            //}
            int namHienTai = Module_HeThong.LayNamHeThong();
            OpenChildForm<Form1_6_HeThong_TrangChu>(
                $"PHẦN MỀM THI ĐUA NĂM {namHienTai}");
            // 🔹 Load lại dữ liệu (ĐÃ NÂNG CẤP CHUẨN ASYNC)
            if (_forms.TryGetValue(typeof(Form1_6_HeThong_TrangChu), out var f))
            {
                if (f is Form1_6_HeThong_TrangChu frm)
                {
                    try
                    {
                        // Bỏ qua nếu Form1_6_HeThong_TrangChu đang reload (VisibleChanged vừa kích hoạt) hoặc dữ liệu KHÔNG đổi kể từ lần nạp trước:
                        // quay về Trang chủ hiện ngay dữ liệu đang có, không "load lại từ đầu" mỗi lần bấm.
                        if (!frm.DangReload && frm.CanNapLaiKhiQuayLai())
                            await frm.ReloadDuLieuAsync();
                    }
                    catch (Exception ex)
                    {
                        // 3. Bắt buộc phải có try-catch trong async void để chống Crash toàn hệ thống
                        Debug.WriteLine("Lỗi khi gọi ReloadDuLieuAsync từ Form1_5_HeThong_KhungChinh: " + ex.Message);
                    }
                }
            }
        }
        private void kryptonButton1_CaiDatPhanMem_Click(object? sender, EventArgs e)
        {
            DongToanBoHuongDanSuDung(); //
            if (!AllowSwitch()) return;
            //ClosePdfIfOpen(); // 🔹 add ở đây
            // Gọi hàm đổi màu và truyền nút hiện tại vào
            HighlightNavButton((KryptonButton)sender!);
            OpenChildForm<Form6_1_CaiDat_TrangChinh>("Trang Cài đặt");
        }
        private void Label2_Click(object? sender, EventArgs e)
        {
            try
            {
                Form1_7_HeThong_ThongTinNguoiDung form =
                    Form1_7_HeThong_ThongTinNguoiDung.GetInstance();
                if (form.WindowState == FormWindowState.Minimized)
                {
                    form.WindowState = FormWindowState.Normal;
                }
                if (!form.Visible)
                {
                    form.Show(this);
                }
                form.BringToFront();
                form.Activate();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[Form1_5_HeThong_KhungChinh] Lỗi mở Form1_7_HeThong_ThongTinNguoiDung: {ex}");
                MessageBox.Show(
                    "Không thể mở thông tin người dùng.\n\n" +
                    ex.Message,
                    "UI Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }
        //private bool _tuDongAnMenu;
        private void checkBox1_TuDongAnMenu_CheckedChanged(
    object? sender,
    EventArgs e)
        {
            if (!isLoaded)
                return;
            // lưu RAM
            AppRuntime.TuDongAnMenu =
                checkBox1_TuDongAnMenu.Checked;
            // lưu csdl2 (luồng nền) => lần mở phần mềm sau giữ nguyên lựa chọn
            bool giaTriLuu = AppRuntime.TuDongAnMenu;
            _ = Task.Run(() => Module_TuDongThuGonMenu.Ghi(giaTriLuu));
            if (AppRuntime.TuDongAnMenu)
            {
                ResetTuDongAnMenu();
            }
            else
            {
                timerTuDongAnMenu?.Stop();
            }
        }
        private async void kryptonButton_ThongKe_Click(object? sender, EventArgs e)
        {
            DongToanBoHuongDanSuDung();
            if (!AllowSwitch())
                return;
            HighlightNavButton(kryptonButton1_ThongKe);
            string tieuDeForm = $"Trang Quản lý kết quả thi đua năm {Module_HeThong.LayNamHeThong()}";
            try
            {
                OpenChildForm<Form3_1_ThiDua_Vo>(tieuDeForm);
                // Form3_1_ThiDua_Vo tự tải dữ liệu khi hiện (hoặc đã nạp sẵn lúc ẩn). Ở đây chỉ CHỜ lượt tải đang chạy / tải nếu thật sự
                // chưa có. Bản cũ gọi thêm ReloadDuLieu (ép tải lại) + LamMoiDuLieuAsync => lần mở đầu tải Form3_2_ThiDua_CaNhan tới 2-3 lần.
                // Luôn gọi: chỉ nạp lại khi CSDL đã đổi (vd. xóa CBCS / giấy khen ở Form4_2_KhenThuong_CaNhan) - không đổi thì về ngay
                if (_currentChild is Form3_1_ThiDua_Vo frm)
                    await frm.DamBaoDaTaiAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi khởi tạo trang Quản lý Thi đua: " + ex.Message,
                    Module_HeThong.TieuDe_Loi,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        private async void Btn_XuLyData_Click(object? sender, EventArgs e)
        {
            DongToanBoHuongDanSuDung();
            if (!AllowSwitch()) return;
            HighlightNavButton((KryptonButton)sender!);
            OpenChildForm<Form2_1_PhanLoai_Vo>("Trang phân loại thi đua");
            if (_currentChild is Form2_1_PhanLoai_Vo frm)
            {
                // Form2_2_PhanLoai_DanhSach nạp dữ liệu lần đầu đúng 1 lần (đã nạp sẵn lúc ẩn, hoặc Form2_2_PhanLoai_DanhSach_Load vừa bắt đầu nạp): chỉ chờ lượt đó.
                // Bản cũ gọi thêm ReloadDuLieu ở đây => lần mở đầu tiên nạp toàn bộ danh sách 2 lần liên tiếp.
                if (!frm.DaLoadDuLieu)
                {
                    try
                    {
                        await frm.NapTruocDuLieuAsync();
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine("Lỗi load Form2_2_PhanLoai_DanhSach: " + ex.Message);
                    }
                }
            }
        }
        private async void kryptonButton_NhatKyPhanMem_Click(object? sender, EventArgs e)
        {
            DongToanBoHuongDanSuDung();
            if (!AllowSwitch()) return;
            HighlightNavButton(kryptonButton1_NhatKyPhanMem);
            OpenChildForm<Form1_9_HeThong_NhatKy>("Trang Nhật ký phần mềm");
            if (_currentChild is Form1_9_HeThong_NhatKy frm)
            {
                // Form1_9_HeThong_NhatKy TỰ nạp dữ liệu (đã nạp sẵn lúc khởi động; chưa kịp thì nạp khi hiện) và tự nạp thêm dòng mới mỗi lần hiện lại.
                // Bản cũ ở đây gọi ReloadDuLieuAsync lần nữa, trùng với lần nạp của Form1_9_HeThong_NhatKy_Shown => nạp 2-3 lần mỗi lần bấm.
                try
                {
                    await frm.DamBaoDaNapAsync();
                }
                catch (Exception ex)
                {
                    Debug.WriteLine("Lỗi load Form1_9_HeThong_NhatKy: " + ex.Message);
                }
            }
            Module_NhatKy.GhiNhatKy(SessionInfo.TenTaiKhoan, "Mở trang nhật ký phần mềm", "Người dùng mở form nhật ký từ Trang chủ");
        }
        //private void kryptonButton_ThoatPhanMem_Click(object? sender, EventArgs e)
        //{
            //this.Close(); // Form cha đóng → app tự thoát
        //}
        private void EnsureSuKienThoatTonTai()
        {
            try
            {
                using var cn = new Microsoft.Data.Sqlite.SqliteConnection(
                    Module_KetNoiCSDL.ChuoiKetNoi(_csdl2Path));
                cn.Open();
                using var cmdCreate = cn.CreateCommand();
                cmdCreate.CommandText = @"
        CREATE TABLE IF NOT EXISTS SuKien_ThoatPhanMem (
            ID INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
            SuKien_DuocChon TEXT
        );";
                cmdCreate.ExecuteNonQuery();
                Module_TenCotKhongDau.ChuanHoaCSDL2(cn);   // CSDL cũ: cột có dấu "SuKien_DuọcChon" -> "SuKien_DuocChon"
                using var cmdCheck = cn.CreateCommand();
                cmdCheck.CommandText =
                    "SELECT COUNT(*) FROM SuKien_ThoatPhanMem WHERE ID = 1";
                long count = (long)cmdCheck.ExecuteScalar()!;
                if (count == 0)
                {
                    using var cmdInsert = cn.CreateCommand();
                    string maHoa = Module_BaoMatAES.MaHoa("Thoát ngay");
                    cmdInsert.CommandText =
                        "INSERT INTO SuKien_ThoatPhanMem (SuKien_DuocChon) VALUES (@v)";
                    cmdInsert.Parameters.AddWithValue("@v", maHoa);
                    cmdInsert.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[EnsureSuKienThoatTonTai] {ex.Message}");
            }
        }
        private void Form1_5_HeThong_KhungChinh_FormClosing(object? sender, FormClosingEventArgs e)
        {
            DongToanBoHuongDanSuDung(giaiPhong: true);   // thoát Form1_5_HeThong_KhungChinh: đóng hẳn PDF, trả bộ nhớ PDFium
            // Nếu đang trong tiến trình đóng rồi thì bỏ qua
            if (_isClosing) return;
            try
            {
                // Trang nhập liệu còn mở / bị che: ghi dữ liệu vừa nhập trước khi thoát (lỗi đã báo, vẫn cho thoát)
                foreach (var f60 in PanelContainer.Controls.OfType<Form2_3_PhanLoai_NhapCBCS>().Where(f => !f.IsDisposed).ToList())
                    f60.GhiDuLieuTruocKhiRoiTrang();
                string suKien = LoadSuKienThoat();
                // TRƯỜNG HỢP 1: QUAY VỀ FORM LOGIN
                if (suKien == "Trở về form đăng nhập")
                {
                    e.Cancel = true; // Chặn sự kiện đóng Form1_5_HeThong_KhungChinh hiện tại
                    this.Hide();
                    var login = new Form1_1_HeThong_DangNhap
                    {
                        StartPosition = FormStartPosition.CenterScreen
                    };
                    login.FormClosed += (s, args) =>
                    {
                        try { Module_NhatKy.XaHetNhatKy(); } catch { }
                        Environment.Exit(0); // App tắt hoàn toàn nếu tắt Login
                    };
                    login.Show();
                    return;
                }
                // TRƯỜNG HỢP 2: THOÁT HOÀN TOÀN HỆ THỐNG
                _isClosing = true;
                Module_ThoatAnToan.DangThoat = true;   // lỗi vô hại của tác vụ nền lúc thoát: chỉ ghi nhật ký, không bật hộp thoại
                Module_HuongDanSuDung.DongCuaSoHuongDanKhiThoat();   // đóng cửa sổ hướng dẫn web do phần mềm mở
                // 1. Dọn dẹp Timer
                if (timerTuDongAnMenu != null)
                {
                    timerTuDongAnMenu.Stop();
                    timerTuDongAnMenu.Dispose();
                }
                _timerBamMenuCho?.Stop();
                _timerBamMenuCho?.Dispose();
                _timerBamMenuCho = null;
                // 👇 Bổ sung dọn dẹp Timer Hình Nền
                if (_timerHinhNen != null)
                {
                    _timerHinhNen.Stop();
                    _timerHinhNen.Dispose();
                }
                // 2. Dọn dẹp Form con đang hiển thị
                if (_currentChild != null && !_currentChild.IsDisposed)
                {
                    _currentChild.Dispose();
                    _currentChild = null;
                }
                // 3. 🔥 CHUẨN KỸ SƯ: Giải phóng triệt để UI Handles trong Cache
                foreach (var form in _forms.Values)
                {
                    if (form != null && !form.IsDisposed)
                    {
                        form.Dispose();
                    }
                }
                _forms.Clear();
                // 4. Giải phóng đối tượng đa luồng (Tránh leak Semaphore)
                _huongDanLock?.Dispose();
                // 6. Đóng tiến trình an toàn và trả mã 0 (Thành công) cho OS
                try { Module_NhatKy.XaHetNhatKy(); } catch { }
                Environment.Exit(0);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Lỗi nghiêm trọng khi đóng Form: {ex}");
                // Trả mã 1 để báo cho Hệ điều hành biết là App thoát do bị lỗi
                Environment.Exit(1);
            }
        }
        private string LoadSuKienThoat()
        {
            try
            {
                using var cn = new Microsoft.Data.Sqlite.SqliteConnection(
                    Module_KetNoiCSDL.ChuoiKetNoi(_csdl2Path));
                cn.Open();
                using var cmd = cn.CreateCommand();
                cmd.CommandText =
                    "SELECT SuKien_DuocChon FROM SuKien_ThoatPhanMem WHERE ID = 1";
                var result = cmd.ExecuteScalar();
                if (result != null && !string.IsNullOrWhiteSpace(result.ToString()))
                {
                    return Module_BaoMatAES.GiaiMa(result.ToString());
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
            }
            return "Thoát ngay"; // fallback an toàn
        }
        private void PictureBox1_DoubleClick(object? sender, EventArgs e)
        {
            // CHỈ CHO PHÉP MỞ 1 LẦN
            if (_daMoWelcome)
                return;
            try
            {
                _daMoWelcome = true; // Đánh dấu trước để chống double-click liên tiếp
                using (var frm = new FormWelcome())
                {
                    frm.StartPosition = FormStartPosition.CenterScreen;
                    frm.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                HienThiFormAo_Loi(
                    "LỖI KHỞI ĐỘNG MÀN HÌNH CHÀO",
                    $"Hệ thống không thể mở màn hình chào.\nChi tiết kỹ thuật:\n{ex.Message}");
            }
        }
        private int _isProcessing = 0; // Thêm biến này vào Form1_5_HeThong_KhungChinh
        private async void pictureBox3_Click(object? sender, EventArgs e)
        {
            // Kiểm tra nhanh: Nếu đang xử lý hoặc đã mở rồi thì thoát
            if (Interlocked.CompareExchange(ref _isProcessing, 1, 0) != 0)
                return;
            if (_soLanMoThongTinChungThu >= 3)
            {
                Interlocked.Exchange(ref _isProcessing, 0);
                return;
            }
            try
            {
                pictureBox3.UseWaitCursor = true;
                if (await Module_DatabaseBackup.HienThiThongTinChungThuAsync(this))
                    _soLanMoThongTinChungThu++;
            }
            catch (Exception ex)
            {
                if (!IsDisposed) Module_DatabaseBackup.HienThiLoi(ex.Message, this);
            }
            finally
            {
                if (!IsDisposed) pictureBox3.UseWaitCursor = false;
                // Reset lại sau khi xong
                Interlocked.Exchange(ref _isProcessing, 0);
            }
        }
        private void HienThiFormAo_Loi(string tieuDe, string noiDungLoi)
        {
            // Tiêu chuẩn hóa ký tự xuống dòng để đảm bảo không bị lỗi font trên TextBox
            string noiDungChuan = noiDungLoi.Replace("\n", Environment.NewLine);
            using (var formAo = new Krypton.Toolkit.KryptonForm())
            {
                formAo.Text = "Hệ thống ghi nhận sự cố";
                formAo.Size = new System.Drawing.Size(550, 320); // Kích thước rộng hơn để chứa Icon
                formAo.StartPosition = FormStartPosition.CenterParent;
                formAo.FormBorderStyle = FormBorderStyle.FixedDialog;
                formAo.MaximizeBox = false;
                formAo.MinimizeBox = false;
                formAo.ShowIcon = false;
                // --- 1. PANEL TIÊU ĐỀ (Đỏ Thẫm) ---
                var panelTop = new Krypton.Toolkit.KryptonPanel
                {
                    Dock = DockStyle.Top,
                    Height = 65,
                    Padding = new Padding(25, 20, 20, 5)
                };
                panelTop.StateCommon.Color1 = System.Drawing.Color.White;
                var lblTitle = new Krypton.Toolkit.KryptonLabel
                {
                    Text = tieuDe.ToUpper(),
                    Dock = DockStyle.Fill,
                    AutoSize = false
                };
                // Sử dụng màu Đỏ Thẫm (Crimson Red) để báo hiệu sự cố chuyên nghiệp
                lblTitle.StateCommon.ShortText.Font = new System.Drawing.Font(Module_HeThong.TenFontHeThong, 12F, System.Drawing.FontStyle.Bold);
                lblTitle.StateCommon.ShortText.Color1 = System.Drawing.Color.FromArgb(198, 40, 40);
                // --- 2. ĐƯỜNG KẺ NGANG (Separator) ---
                var separator = new System.Windows.Forms.Label
                {
                    Height = 1,
                    Dock = DockStyle.Top,
                    BackColor = System.Drawing.Color.FromArgb(240, 200, 200), // Kẻ ngang màu hồng nhạt
                    Margin = new Padding(0, 5, 0, 10)
                };
                // --- 3. PANEL NỘI DUNG CHÍNH (Chứa Icon và Text) ---
                var panelContent = new Krypton.Toolkit.KryptonPanel
                {
                    Dock = DockStyle.Fill,
                    Padding = new Padding(20, 15, 25, 20)
                };
                panelContent.StateCommon.Color1 = System.Drawing.Color.White;
                // Thêm Icon Lỗi mặc định của Windows
                var picIcon = new PictureBox
                {
                    Image = System.Drawing.SystemIcons.Error.ToBitmap(),
                    SizeMode = PictureBoxSizeMode.CenterImage,
                    Size = new System.Drawing.Size(50, 50),
                    Location = new System.Drawing.Point(20, 15) // Neo bên trái
                };
                var txtContent = new Krypton.Toolkit.KryptonTextBox
                {
                    Text = noiDungChuan,
                    ReadOnly = true,
                    Multiline = true,
                    WordWrap = true,
                    ScrollBars = ScrollBars.Vertical,
                    // Neo TextBox bên phải Icon
                    Location = new System.Drawing.Point(80, 15),
                    Width = formAo.Width - 110,
                    Height = panelContent.Height - 35,
                    Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
                };
                // 🔴 ĐIỂM SÁNG: TextBox Tàng Hình! Giống y hệt Label nhưng có thể bôi đen mã lỗi
                txtContent.StateCommon.Back.Color1 = System.Drawing.Color.White;
                txtContent.StateCommon.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.None;
                txtContent.StateCommon.Content.Font = new System.Drawing.Font(Module_HeThong.TenFontHeThong, 10.5F, System.Drawing.FontStyle.Regular);
                txtContent.StateCommon.Content.Color1 = System.Drawing.Color.FromArgb(40, 40, 40);
                txtContent.StateCommon.Content.Padding = new Padding(0);
                // --- 4. PANEL NÚT BẤM ---
                var panelBottom = new Panel
                {
                    Dock = DockStyle.Bottom,
                    Height = 60,
                    BackColor = System.Drawing.Color.WhiteSmoke
                };
                // Nút Sao chép thông minh
                var btnCopy = new Krypton.Toolkit.KryptonButton
                {
                    Text = "Sao chép chi tiết lỗi",
                    Width = 160,
                    Height = 35
                };
                btnCopy.StateCommon.Content.ShortText.Font = new System.Drawing.Font(Module_HeThong.TenFontHeThong, 9.5F, System.Drawing.FontStyle.Bold);
                btnCopy.Click += (s, ev) =>
                {
                    try
                    {
                        Clipboard.SetText(noiDungChuan);
                        MessageBox.Show(formAo, "Đã sao chép mã lỗi.\nVui lòng gửi nội dung này cho bộ phận kỹ thuật (Admin: TrungKien) để được hỗ trợ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch { }
                };
                var btnClose = new Krypton.Toolkit.KryptonButton
                {
                    Text = "Đóng",
                    Width = 100,
                    Height = 35,
                    DialogResult = DialogResult.OK
                };
                btnClose.StateCommon.Content.ShortText.Font = new System.Drawing.Font(Module_HeThong.TenFontHeThong, 9.5F, System.Drawing.FontStyle.Bold);
                // Căn giữa cụm 2 nút bấm
                int totalWidth = btnCopy.Width + 15 + btnClose.Width;
                int startX = (formAo.Width - totalWidth) / 2;
                btnCopy.Location = new System.Drawing.Point(startX, 12);
                btnClose.Location = new System.Drawing.Point(startX + btnCopy.Width + 15, 12);
                panelBottom.Controls.Add(btnCopy);
                panelBottom.Controls.Add(btnClose);
                // --- 5. RÁP LAYER ---
                panelContent.Controls.Add(picIcon);
                panelContent.Controls.Add(txtContent);
                panelContent.Controls.Add(separator);
                panelTop.Controls.Add(lblTitle);
                txtContent.BringToFront();
                picIcon.BringToFront();
                separator.SendToBack();
                formAo.Controls.Add(panelContent);
                formAo.Controls.Add(panelTop);
                formAo.Controls.Add(panelBottom);
                formAo.AcceptButton = btnClose;
                formAo.CancelButton = btnClose;
                formAo.Shown += (s, ev) => btnClose.Focus();
                // Ghi Log ngầm hệ thống
                System.Diagnostics.Debug.WriteLine($"[ERR_UI] {tieuDe} - {noiDungChuan}");
                formAo.ShowDialog(this);
            }
        }
        public void CapNhatGiaoDienTheoPhienBan()
        {
            UIHelper.SafeInvoke(this, () =>
            {
                // 1. Kiểm tra lại phiên bản mới nhất
                // 1b. Bảng gốc đổi (DanhSach <-> DanhSachTanBinh): bỏ bộ đệm phiên bản + dữ liệu danh sách cũ trong RAM
                Module_TaiKhoan.XoaBoDemPhienBan();
                XoaAnhNhoTrang();   // các trang dữ liệu sắp dựng lại theo phiên bản mới => ảnh nhớ cũ không còn đúng
                Module_DataCache.Clear();
                Module_HoSoThiDua.Huy();   // Form3_7_ThiDua_HoSoCBCS/Form3_8_ThiDua_KetQuaTuan giữ trong RAM: dựng lại theo chế độ mới
                // 2. Ẩn/Hiện nút Khen thưởng
                if (kryptonButton1_KhenThuong != null)
                {
                    kryptonButton1_KhenThuong.Visible = true;   // khen thưởng có ở cả 3 chế độ
                }
                // 3. QUAN TRỌNG: Đóng các Form dữ liệu cũ đang mở để tránh ghi nhầm dữ liệu
                // Xóa chúng khỏi bộ nhớ Cache (_forms) để khi click lại Menu, chúng sẽ tự tạo mới 100%
                var danhSachFormCanDong = new[] {
                    typeof(Form2_1_PhanLoai_Vo),   // vỏ chứa Form2_2_PhanLoai_DanhSach + Form5_1_BaNhat_Vo (Ba nhất)
                    typeof(Form3_2_ThiDua_CaNhan),
                    typeof(Form4_2_KhenThuong_CaNhan),
                    typeof(Form4_1_KhenThuong_Vo)   // khung chứa khen thưởng (giữ Form4_2_KhenThuong_CaNhan/35/49/50/51 của chế độ cũ trong RAM)
                };
                bool formHienTaiBiDong = false;
                foreach (var type in danhSachFormCanDong)
                {
                    if (_forms.TryGetValue(type, out var formToClose))
                    {
                        // Kiểm tra xem form sắp bị tiêu diệt có trùng với form đang hiển thị không
                        if (_currentChild == formToClose)
                        {
                            formHienTaiBiDong = true;
                        }
                        formToClose?.Dispose(); // Tiêu diệt Form cũ
                        _forms.TryRemove(type, out _);    // Xóa khỏi bộ nhớ đệm
                    }
                }
                // 3b. Form2_3_PhanLoai_NhapCBCS (nhập liệu) được Form2_2_PhanLoai_DanhSach dựng sẵn và nằm ẩn trong PanelContainer, không thuộc _forms:
                // hủy bản đang ẩn để lần mở sau dựng lại đúng phiên bản mới (tiêu đề + bảng DanhSach/DanhSachTanBinh)
                try
                {
                    var panelChua = Controls.Find("PanelContainer", true).FirstOrDefault();
                    if (panelChua != null)
                    {
                        // Form5_1_BaNhat_Vo (Ba Nhất: Form5_2_BaNhat_QuanLy/43/44) cũng do Form2_2_PhanLoai_DanhSach tạo trong PanelContainer -> bảng BaNhat/SoVang/TomTat theo phiên bản cũ.
                        // Form2_8_PhanLoai_PhanTichQuanSo/28/29 mở từ Form2_2_PhanLoai_DanhSach rồi bị trang khác che vẫn còn Visible = true => hủy cả khi "đang hiện", nếu không
                        // lần mở sau vẫn là danh sách của chế độ cũ.
                        var canHuy = panelChua.Controls.OfType<Form>()
                            .Where(f => (f is Form2_3_PhanLoai_NhapCBCS && !f.Visible) || f is Form5_1_BaNhat_Vo
                                        || f is Form2_8_PhanLoai_PhanTichQuanSo || f is Form2_9_PhanLoai_TrungTen || f is Form2_10_PhanLoai_CBCSTrongDienQuanLy
                                        || f is Form2_11_PhanLoai_TraCuuThiDuaGanDay)
                            .ToList();
                        foreach (var f in canHuy)
                        {
                            panelChua.Controls.Remove(f);
                            f.Dispose();
                        }
                    }
                }
                catch (Exception ex) { Debug.WriteLine("[Form1_5_HeThong_KhungChinh] Hủy Form2_3_PhanLoai_NhapCBCS/Form5_1_BaNhat_Vo dựng sẵn: " + ex.Message); }
                // 4. CHỈ chuyển về Trang chủ (Form 4) nếu cái Form đang hiển thị vừa bị tiêu diệt.
                // Vì bạn đang đứng ở Form 12 (Cài đặt) -> Form 12 không nằm trong danh sách tiêu diệt 
                // -> formHienTaiBiDong = false -> Sẽ KHÔNG bị nhảy trang nữa!
                if (formHienTaiBiDong)
                {
                    Btn_Trangchu_Click(kryptonButton1_Trangchu, EventArgs.Empty);
                }
            });
        }
        /// <summary>
        /// Đổi chế độ đã hủy các trang dữ liệu: dựng sẵn lại theo chế độ mới lúc người dùng rảnh tay (như sau đăng nhập),
        /// nếu không lần bấm đầu tiên vào mỗi trang phải dựng từ đầu. Trang Cài đặt gọi SAU KHI các hộp hỏi đã đóng: gọi sớm hơn thì
        /// việc dựng trang làm khựng hộp hỏi, và trang có thể được dựng trước khi danh sách đơn vị mới được lưu.
        /// </summary>
        internal async Task NapLaiKhoSauDoiCheDoAsync()
        {
            try
            {
                // Chờ lượt đang chạy dừng hẳn rồi mới xóa dấu "đã nạp": lượt đó có thể vừa đánh dấu chính trang vừa bị hủy
                while (_tacVuKho is { IsCompleted: false } dangChay) { try { await dangChay; } catch { } }
                if (IsDisposed || _isClosing) return;
                _daNapKho.RemoveWhere(t => !_forms.TryGetValue(t, out var f) || f.IsDisposed);
                await NapKhoAsync(() => false, truocDangNhap: false);
            }
            catch (Exception ex) { Debug.WriteLine("[Kho] Nạp lại sau khi đổi chế độ: " + ex.Message); }
        }
        private async void kryptonButton1_KhenThuong_Click(object? sender, EventArgs e)
        {
            DongToanBoHuongDanSuDung();
            if (!AllowSwitch()) return;
            // Gọi hàm đổi màu và truyền nút hiện tại vào
            HighlightNavButton((KryptonButton)sender!);
            // BẮT ĐẦU CODE ĐÃ ĐỔI SANG Form4_1_KhenThuong_Vo
            // Tên Form: Quản lý khen thưởng CBCS / Tân binh / Học viên + năm hệ thống
            string tieuDeForm = $"Trang Quản lý khen thưởng {Module_CheDoDoiTuong.TenDoiTuongHienTai} năm " +
                                Module_HeThong.LayNamHeThong();
            OpenChildForm<Form4_1_KhenThuong_Vo>(tieuDeForm);
            if (_currentChild is Form4_1_KhenThuong_Vo frm)
            {
                // Không ép tải lại: DamBaoDaTaiAsync chỉ nạp khi CSDL đã đổi kể từ lần nạp trước (so chữ ký tệp, < 1 ms).
                // Bản cũ chỉ gọi khi !DaLoadDuLieu => nạp 1 lần rồi thôi: thêm/xóa ở Form3_2_ThiDua_CaNhan, Form2_2_PhanLoai_DanhSach... quay lại Form4_2_KhenThuong_CaNhan vẫn dữ liệu cũ.
                await frm.DamBaoDaTaiAsync();
            }
        }
        private void kryptonButton1_ThoatHeThong_Click(object? sender, EventArgs e)
        {
            DongToanBoHuongDanSuDung(); //
            Close();
        }
        private KryptonButton? _currentButton = null;
        private void HighlightNavButton(KryptonButton? clickedButton)
        {
            // 1. Guard Clause: Kiểm tra an toàn, ngăn chặn lỗi Null Reference hoặc control đã bị hủy
            if (clickedButton == null || clickedButton.IsDisposed) return;
            // 2. Tối ưu UX/Performance: Nếu click lại chính nút đang được chọn -> Bỏ qua (không làm gì cả)
            if (_currentButton == clickedButton) return;
            // 3. Tắt màu nút cũ (nếu có và chưa bị hủy)
            if (_currentButton != null && !_currentButton.IsDisposed)
            {
                ResetKryptonButton(_currentButton);
            }
            // 4. Cập nhật trạng thái nút hiện tại thành nút vừa click
            _currentButton = clickedButton;
            // 5. Gọi hàm tô màu cho nút mới
            ApplyHighlightColor(_currentButton);
            // 6. VẼ NGAY thanh menu (vài ms) trước khi luồng giao diện bận dựng trang mới (~100 ms). Trước đây mục được chọn chỉ
            //    sáng lên SAU khi trang mới hiện => nội dung đổi trước, menu đổi sau, nhìn như thanh menu "giật/thụt" theo sau.
            try { if (PanelLeft.IsHandleCreated && PanelLeft.Visible) PanelLeft.Update(); } catch { }
        }
        private async void kryptonButton1_HuongDan_Click(object? sender, EventArgs e)
        {
            Label1.Text = "Đang chuẩn bị tài liệu hướng dẫn...";
            try
            {
                string cheDo = await Task.Run(() => Module_HuongDanSuDung.LayCheDoXemHuongDan());   // đọc CSDL ở luồng nền
                // PDF MODE
                if (cheDo == "Chế độ pdf")
                {
                    if (!await _huongDanLock.WaitAsync(0))
                    {
                        Module_NhatKy.GhiNhatKy(
                            taiKhoan: Module_TaiKhoan.TenTaiKhoan_RAM,
                            hanhDong: "Mở Hướng dẫn (PDF) thất bại",
                            ghiChu: "Hệ thống đang bận xử lý tài liệu khác."
                        );
                        MessageBox.Show("Tài liệu đang được xử lý, vui lòng đợi.", "Thông báo");
                        return;
                    }
                    try
                    {
                        string pdfPath = await Task.Run(() => Module_HuongDanSuDung.TimFileHuongDanPdf());   // tìm/chuẩn bị tệp ở luồng nền
                        if (string.IsNullOrWhiteSpace(pdfPath))
                        {
                            Module_NhatKy.GhiNhatKy(
                                taiKhoan: Module_TaiKhoan.TenTaiKhoan_RAM,
                                hanhDong: "Mở Hướng dẫn (PDF) thất bại",
                                ghiChu: "Lỗi: Không tìm thấy tệp PDF hướng dẫn trong cơ sở dữ liệu."
                            );
                            MessageBox.Show("Không tìm thấy tài liệu PDF.", "Thông báo");
                            return;
                        }
                        var existingPdf = PanelContainer.Controls.OfType<Form7_5_CongCu_HuongDanPDF>().FirstOrDefault();
                        // REUSE EXISTING FORM
                        if (existingPdf != null && !existingPdf.IsDisposed)
                        {
                            var formTruoc = _currentChild;
                            Module_HeThong.TamDungVe(PanelContainer);
                            try
                            {
                                existingPdf.Show();
                                existingPdf.BringToFront();
                                if (formTruoc != null && !ReferenceEquals(formTruoc, existingPdf)) formTruoc.Hide();
                                _currentChild = existingPdf;
                            }
                            finally { Module_HeThong.TiepTucVe(PanelContainer); }
                            HighlightNavButton(kryptonButton1_HuongDan);
                            await existingPdf.LoadPdfAsync(pdfPath);   // tệp nạp ở luồng nền; nếu đã nạp đúng tệp này thì tức thì
                            GhiNhatKyNen("Chuyển tab Hướng dẫn (PDF)", "Người dùng tái sử dụng form pdf đã mở.");
                            return;
                        }
                        // CREATE NEW FORM
                        Form7_5_CongCu_HuongDanPDF pdf = new()
                        {
                            TopLevel = false,
                            FormBorderStyle = FormBorderStyle.None,
                            Dock = DockStyle.Fill,
                            Text = "Hướng dẫn sử dụng"
                        };
                        pdf.FormClosed += (s, ev) =>
                        {
                            if (PanelContainer.IsDisposed) return;
                            if (_currentChild == pdf) _currentChild = null;
                            var defaultForm = PanelContainer.Controls.OfType<Form1_6_HeThong_TrangChu>().FirstOrDefault();
                            if (defaultForm != null && !defaultForm.IsDisposed)
                            {
                                defaultForm.Show();
                                defaultForm.BringToFront();
                                _currentChild = defaultForm;
                            }
                        };
                        var formTruoc2 = _currentChild;
                        Module_HeThong.TamDungVe(PanelContainer);
                        try
                        {
                            PanelContainer.Controls.Add(pdf);
                            pdf.Show();            // hiện form (kèm nhãn "Đang mở...") NGAY, rồi mới nạp tệp
                            pdf.BringToFront();
                            formTruoc2?.Hide();
                            _currentChild = pdf;
                        }
                        finally { Module_HeThong.TiepTucVe(PanelContainer); }
                        HighlightNavButton(kryptonButton1_HuongDan);
                        await pdf.LoadPdfAsync(pdfPath);   // PdfDocument.Load chạy ở luồng nền -> UI không đứng
                        if (!pdf.IsDisposed)
                            GhiNhatKyNen("Mở Hướng dẫn (PDF) thành công", "Khởi tạo và mở tài liệu PDF thành công từ Form1_5_HeThong_KhungChinh.");
                    }
                    finally
                    {
                        _huongDanLock.Release();
                    }
                    return;
                }
                // WEB MODE
                bool opened = await Task.Run(() =>
                {
                    return Module_HuongDanSuDung.MoHuongDanBangWeb();
                });
                if (!opened)
                {
                    Module_NhatKy.GhiNhatKy(
                        taiKhoan: Module_TaiKhoan.TenTaiKhoan_RAM,
                        hanhDong: "Mở Hướng dẫn (Web) thất bại",
                        ghiChu: "Không thể đồng bộ hoặc khởi chạy trình duyệt web."
                    );
                    MessageBox.Show("Không thể mở hướng dẫn web.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    Module_NhatKy.GhiNhatKy(
                        taiKhoan: Module_TaiKhoan.TenTaiKhoan_RAM,
                        hanhDong: "Mở Hướng dẫn (Web) thành công",
                        ghiChu: "Hiển thị tài liệu bằng trình duyệt web thành công."
                    );
                }
            }
            catch (Exception ex)
            {
                Module_NhatKy.GhiNhatKy(
                    taiKhoan: Module_TaiKhoan.TenTaiKhoan_RAM,
                    hanhDong: "Lỗi ngoại lệ: Mở Hướng dẫn sử dụng",
                    ghiChu: $"Lỗi: {ex.Message}"
                );
                MessageBox.Show(ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Label1.Text = "Trang Hướng dẫn sử dụng Phần mềm Thi đua 2026";
            }
        }
        // Ghi nhật ký ở luồng nền: không để thao tác ghi CSDL chặn giao diện lúc mở hướng dẫn
        private static void GhiNhatKyNen(string hanhDong, string ghiChu)
        {
            string tk = Module_TaiKhoan.TenTaiKhoan_RAM;
            _ = Task.Run(() =>
            {
                try { Module_NhatKy.GhiNhatKy(taiKhoan: tk, hanhDong: hanhDong, ghiChu: ghiChu); }
                catch (Exception ex) { Debug.WriteLine("[GhiNhatKyNen] " + ex.Message); }
            });
        }
        public void CapNhatTieuDe(string text)
        {
            // Cập nhật text cho Label1
            Label1.Text = text;
        }
        /// <summary>
        /// Rời trang Hướng dẫn. Mặc định KHÔNG hủy form PDF: OpenChildForm sẽ ẩn nó như mọi trang khác,
        /// quay lại là hiện ngay đúng trang đang đọc (không parse lại tệp, không dựng lại viewer/mục lục).
        /// Form7_5_CongCu_HuongDanPDF tự giải phóng tài liệu khỏi RAM sau khi bị ẩn quá TuGiaiPhongSauPhut phút.
        /// giaiPhong = true (thoát phần mềm): đóng hẳn.
        /// </summary>
        private void DongToanBoHuongDanSuDung(bool giaiPhong = false)
        {
            // Dừng ngay nếu form hiện tại KHÔNG PHẢI là Form Hướng Dẫn (khỏi quét Panel ở các nút Tab khác)
            if (!(_currentChild is Form7_5_CongCu_HuongDanPDF)) return;
            try
            {
                Module_HuongDanSuDung.DongHuongDan();
                if (!giaiPhong) return;
                var pdf = PanelContainer.Controls.OfType<Form7_5_CongCu_HuongDanPDF>().FirstOrDefault();
                if (pdf != null && !pdf.IsDisposed)
                {
                    pdf.Close();
                    pdf.Dispose();
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[FORM2 CLOSE ALL ERROR] " + ex.Message);
            }
        }
        private void ApplyHighlightColor(KryptonButton btn)
        {
            if (btn == null || btn.IsDisposed) return;
            // Mục đang chọn: viên tím nổi (xem Module_SidebarHienDai / Module_SidebarCoDien)
            if (_giaoDienCoDien) Module_SidebarCoDien.DatTrangThai(btn, true);
            else Module_SidebarHienDai.DatTrangThai(btn, true);
        }
        private void ResetKryptonButton(KryptonButton btn)
        {
            if (btn == null || btn.IsDisposed) return;
            if (_giaoDienCoDien) Module_SidebarCoDien.DatTrangThai(btn, false);
            else Module_SidebarHienDai.DatTrangThai(btn, false);
        }
        // ================= PRELOAD AN TOÀN (gọi từ Module_GiaoDien_1_5_HeThong_KhungChinh, trên luồng UI) =================
        internal Task<bool>? TacVuPreloadDuLieu;
        private const bool NapTruocFormConTrangChu = true;  // đặt false nếu Form1_6_HeThong_TrangChu có đọc dữ liệu theo tài khoản ngay trong constructor
        private const bool NapTruocFormConDuLieu = true;     // tạo sẵn trang Dữ liệu (Form2_2_PhanLoai_DanhSach) - trang nặng nhất
        private const bool NapTruocFormConCaiDat = true;     // tạo sẵn trang Cài đặt (Form6_1_CaiDat_TrangChinh) - nhiều tab, nhiều control
        private const bool NapTruocFormConThongKe = true;    // tạo sẵn trang Thống kê (Form3_1_ThiDua_Vo -> Form3_2_ThiDua_CaNhan)
        private const bool NapTruocFormConNhatKy = true;     // tạo sẵn trang Nhật ký (Form1_9_HeThong_NhatKy)
        private const bool NapTruocFormConKhenThuong = true; // tạo sẵn trang Khen thưởng (Form4_1_KhenThuong_Vo -> Form4_2_KhenThuong_CaNhan) + dữ liệu
        private const bool NapTruocVeThuGiaoDien = true;    // vẽ thử vào bitmap để "làm nóng" Krypton/font/ảnh
        /// <summary>
        /// Trả true khi dựng xong toàn bộ (handle + trang chủ [+ vẽ thử]); false nếu bị dừng giữa chừng (bị thay thế / đã hiện / đóng).
        /// Có thể gọi lại nhiều lần: mọi bước đều idempotent (handle đã tạo, trang con đã có trong _forms thì bỏ qua).
        /// </summary>
        internal async Task<bool> NapTruocGiaoDienAsync(Func<bool> huy)
        {
            bool Dung() => huy() || IsDisposed || Visible;
            if (Dung()) return false;
            var sw = Stopwatch.StartNew();
            // Mỗi bước nặng chỉ chạy khi người dùng đã ngừng gõ/bấm một lúc (Module_NhuongUI) -> không còn
            // cảnh bấm Đăng nhập trúng đúng khối đang dựng form. Việc dài được chia lát ~8 ms.
            // Ngược lại, khi người dùng ĐÃ bấm Đăng nhập (Module_NhuongUI.TangToc) thì không nhường nữa: việc dựng này chạy
            // SONG SONG với BCrypt ở luồng nền, thay vì đợi BCrypt xong rồi mới dựng Form1_5_HeThong_KhungChinh trong lúc người dùng ngồi chờ.
            async Task<bool> Nhuong()
            {
                if (!Module_NhuongUI.TangToc) await Module_UuTienDangNhap.NhuongAsync();
                // Chờ rảnh tối đa 0,45 s/bước (trước: 2 s rồi 0,8 s). Di chuột tới nút Đăng nhập cũng tính là "đang thao tác",
                // nên chờ lâu mỗi bước thì việc nạp trước thường CHƯA xong lúc bấm -> phải dựng nốt trong lúc người dùng chờ
                // (nhật ký đo: chưa xong ~1,2 s, đã xong ~0,25 s từ lúc bấm tới lúc vào giao diện chính).
                return await Module_NhuongUI.ChoRanhAsync(Dung, ranhMs: 120, toiDaMs: 450);
            }
            // B1: tạo handle cửa sổ + toàn bộ control con (form vẫn ẩn, Form1_5_HeThong_KhungChinh_Load CHƯA chạy)
            if (!await Nhuong()) return false;
            _ = Handle;
            if (!await Module_NhuongUI.TaoHandleTheoLatAsync(this, Dung)) return false;
            Debug.WriteLine($"[Preload] handle Form1_5_HeThong_KhungChinh: {sw.ElapsedMilliseconds} ms");
            // B2: tạo sẵn trang chủ (Form1_6_HeThong_TrangChu), cho vào cache _forms để OpenChildForm dùng lại
            Form? trangChu = null;
            if (NapTruocFormConTrangChu)
            {
                if (!await Nhuong()) return false;
                try
                {
                    trangChu = await NapTruocFormConAsync<Form1_6_HeThong_TrangChu>(Dung);
                    if (trangChu is Form1_6_HeThong_TrangChu f4 && !Dung()) f4.NapTruocGiaoDien();
                }
                catch (Exception ex) { Debug.WriteLine("[Preload] Form1_6_HeThong_TrangChu: " + ex.Message); }
                if (Dung()) return false;
            }
            Debug.WriteLine($"[Preload] Form1_6_HeThong_TrangChu: {sw.ElapsedMilliseconds} ms");
            // (Các trang nặng: Dữ liệu / Thống kê / Cài đặt / Nhật ký được dựng SAU khi Form1_5_HeThong_KhungChinh đã hiện: NapTruocTrangConSauKhiHienAsync.)
            // B3: vẽ thử (làm nóng GDI+/Krypton/font/ảnh). Bỏ qua ở chế độ tăng tốc: việc vẽ đầu tiên vẫn diễn ra trong lúc
            // Form1_5_HeThong_KhungChinh còn "cloak" (xem CLOAK_TOI_THIEU_MS), nên không cần cộng thêm vào thời gian người dùng đang chờ.
            if (NapTruocVeThuGiaoDien && !Module_NhuongUI.TangToc)
            {
                if (!await Nhuong()) return false;
                VeThu(this);
                // (Trang chủ không vẽ thử ở đây nữa: kho giao diện sẽ Show + nạp dữ liệu + vẽ thật trang chủ ngay sau bước này.)
            }
            Debug.WriteLine($"[Preload] xong: {sw.ElapsedMilliseconds} ms");
            return !Dung();
        }
        // ================= KHO GIAO DIỆN TRONG RAM (xem Module_KhoGiaoDien) =================
        private bool _daNapTruocTrangCon;
        private Task? _tacVuKho;
        private readonly HashSet<Type> _daNapKho = new();
        /// <summary>
        /// Chạy SAU khi Form1_5_HeThong_KhungChinh đã hiện (gọi từ Form1_5_HeThong_KhungChinh_Load qua SauKhiHienXong): làm nốt các trang mà lúc ở màn hình đăng nhập
        /// chưa kịp nạp vào kho (người dùng đăng nhập nhanh). Mỗi bước chờ "đèn đỏ" + "người dùng rảnh".
        /// </summary>
        internal async Task NapTruocTrangConSauKhiHienAsync()
        {
            if (_daNapTruocTrangCon) return;
            _daNapTruocTrangCon = true;
            try { await NapTruocTrangConSauKhiHienCoreAsync(); }
            finally
            {
                // Đo riêng chặng tiếp theo (trang con cấp 2 dựng sẵn ở nền) để biết nó còn làm UI đứng hình không
                Module_DoHieuNang.BatDau("Sau kho chính: dựng sẵn trang con cấp 2 (Form4_1_KhenThuong_Vo/Form3_1_ThiDua_Vo)", toiDaMs: 10000);
                Module_NhuongUI.BaoKhoChinhXong();   // dù xong hay dừng: mở đường cho trang con cấp 2 (Form4_1_KhenThuong_Vo/Form3_1_ThiDua_Vo)
            }
        }
        private async Task NapTruocTrangConSauKhiHienCoreAsync()
        {
            bool Dung() => IsDisposed || _isClosing;
            var sw = Stopwatch.StartNew();
            // Chờ trang chủ (Form1_6_HeThong_TrangChu) nạp xong lần đầu (tối đa 6 giây): không chen việc nặng vào giữa lúc trang chủ đang nạp
            if (_forms.TryGetValue(typeof(Form1_6_HeThong_TrangChu), out var f4o) && f4o is Form1_6_HeThong_TrangChu f4)
            {
                using var _do = Module_DoHieuNang.Khoang("Sau đăng nhập: chờ Trang chủ nạp xong trước khi nạp các trang nền");
                while (!Dung() && sw.ElapsedMilliseconds < 6000 &&
                       (f4.DangReload || f4.ThoiDiemReloadCuoiUtc == DateTime.MinValue))
                    await Task.Delay(100);
            }
            if (Dung()) return;
            // Kích thước thật của vùng chứa đã biết: kho dàn lại các trang còn trong kho theo đúng cỡ này
            Module_KhoGiaoDien.DatKichThuoc(PanelContainer.ClientSize);
            await NapKhoAsync(Dung, truocDangNhap: false);
            // Form xác minh quản trị dùng nhiều nơi: dựng sẵn 1 bản trong RAM (Form1_4_HeThong_XacMinhAdmin.Lay lấy ngay, Dispose chỉ cất lại)
            if (!Dung() && await Module_NhuongUI.ChoRanhAsync(Dung, ranhMs: 300, toiDaMs: 3000)) Form1_4_HeThong_XacMinhAdmin.DungSan();
            Form1_1_HeThong_DangNhap.GhiDongNhatKyDo($"Kho giao diện sau đăng nhập xong sau {sw.ElapsedMilliseconds} ms (đã có: {string.Join(", ", _daNapKho.Select(t => t.Name.Split('_')[0]))})");
            Module_DoHieuNang.KetThuc("đã nạp xong các trang nền sau đăng nhập");
        }
        /// <summary>
        /// Nạp các trang vào kho: dựng → Show trong kho ẩn (Load chạy, dữ liệu nạp) → vẽ thật 1 lần → ẩn, chờ được gọi ra.
        /// Gọi trước đăng nhập (Module_GiaoDien_1_5_HeThong_KhungChinh, lúc người dùng còn gõ) và sau đăng nhập (làm nốt). Các lần gọi nối đuôi
        /// nhau, không chạy chồng; trang nào đã xong / đã được mở trên Form1_5_HeThong_KhungChinh thì bỏ qua.
        /// </summary>
        internal Task NapKhoAsync(Func<bool> huy, bool truocDangNhap)
        {
            var truocDo = _tacVuKho;
            return _tacVuKho = ChayKhoAsync(truocDo, huy, truocDangNhap);
        }
        private async Task ChayKhoAsync(Task? truocDo, Func<bool> huy, bool truocDangNhap)
        {
            if (truocDo != null) { try { await truocDo; } catch { } }
            bool Dung() => huy() || IsDisposed || _isClosing;
            if (Dung()) return;
            var sw = Stopwatch.StartNew();
            var moc = new System.Text.StringBuilder(truocDangNhap ? "Kho giao diện (lúc đăng nhập): " : "Kho giao diện (sau đăng nhập): ");
            async Task<bool> Nhuong(bool uuTien = false)
            {
                // Đang bấm Đăng nhập -> đứng chờ, nhường hết cho đăng nhập. NGOẠI TRỪ chế độ tăng tốc: lúc đó chính đăng nhập
                // đang CHỜ kho nạp xong Trang chủ (DamBaoTrangChuTrongKhoAsync) -> không được đứng chờ đèn đỏ của chính mình.
                if (!Module_NhuongUI.TangToc) await Module_UuTienDangNhap.NhuongAsync();
                // Sau đăng nhập các trang chính không còn được nạp sẵn trước khi vào, nên phải kịp xong trước khi người dùng
                // bấm tới: chờ rảnh tay ngắn (120 ms) và mỗi bước chờ tối đa 600 ms (trước: 180 ms / 2 s), mỗi bước vẫn chia lát.
                return truocDangNhap
                    ? await Module_NhuongUI.ChoRanhAsync(Dung, ranhMs: 120, toiDaMs: 450)
                    // Sau đăng nhập: chỉ dựng trang nền khi người dùng đã RẢNH TAY ≥ 0,3 s (chờ tối đa 3 s). Trước đây 0,12 s / 0,6 s
                    // => đang bấm chuyển trang vẫn bị chen việc dựng form 150–450 ms (đo 23/11: 10 lần đứng, tổng ~2 s trong 5 s đầu).
                    // Trang ưu tiên (Phân loại): chờ tối đa 0,6 s, nếu không người dùng bấm tới trước khi dựng xong (đo 30/11).
                    // Trang không ưu tiên (Khen thưởng, Nhật ký): chờ người dùng ngừng tay 0,5 s, tối đa 8 s (trước 0,3 s / 3 s
                    // => người đang thao tác liên tục vẫn bị chen khối dựng trang). Bấm tới sớm thì OpenChildForm dựng ngay.
                    : await Module_NhuongUI.ChoRanhAsync(Dung, ranhMs: uuTien ? 120 : 500, toiDaMs: uuTien ? 600 : 8000);
            }
            try
            {
                if (truocDangNhap) Module_KhoGiaoDien.DatKichThuoc(UocLuongCoVungChua());
                // Thứ tự = thứ tự người dùng hay mở. Trang chủ trước tiên: đăng nhập xong là hiện ngay từ kho.
                if (NapTruocFormConTrangChu && !await BuocKho<Form1_6_HeThong_TrangChu>(f => ChoDieuKien(
                        () => f.ThoiDiemReloadCuoiUtc != DateTime.MinValue && !f.DangReload, Dung))) return;
                moc.Append($"Form1_6_HeThong_TrangChu {sw.ElapsedMilliseconds}");
                // Trang Phân loại hay được bấm ngay sau đăng nhập: ưu tiên (chờ rảnh ngắn) và tách phần khởi tạo + nạp dữ liệu
                // ra trước bước Load, để không dồn thành 1 khối lớn trên luồng giao diện.
                if (NapTruocFormConDuLieu && !await BuocKho<Form2_1_PhanLoai_Vo>(f => f.NapTruocDuLieuAsync(),
                    truocKhiShow: f => { _ = f.NapTruocDuLieuAsync(); return Task.CompletedTask; }, uuTien: true)) return;
                moc.Append($", Form2_2_PhanLoai_DanhSach {sw.ElapsedMilliseconds}");
                // Trang Cài đặt nhẹ (~0,5 s) nên nạp ngay sau trang Phân loại: trước đây xếp cuối, sau đăng nhập 10-30 s mới
                // tới lượt => bấm sớm phải dựng mới, khựng ~0,4 s.
                if (NapTruocFormConCaiDat && !await BuocKho<Form6_1_CaiDat_TrangChinh>(async f =>
                    {
                        await ChoDieuKien(() => f.DaNapXong, Dung);
                        if (!Dung()) f.LamNongTabThietLap();
                    }, uuTien: true)) return;
                moc.Append($", Form6_1_CaiDat_TrangChinh {sw.ElapsedMilliseconds}");
                if (NapTruocFormConThongKe && !await BuocKho<Form3_1_ThiDua_Vo>(f => f.DamBaoDaTaiAsync(),
                    truocKhiShow: f => f.DungSanTrangDauAsync(() => Dung() || !Module_KhoGiaoDien.LaTrongKho(f)), uuTien: true)) return;
                moc.Append($", Form3_2_ThiDua_CaNhan {sw.ElapsedMilliseconds}");
                // Máy cấu hình thấp: hai trang ít dùng hơn (Khen thưởng, Nhật ký) không nạp sẵn, bấm tới mới dựng.
                if (NapTruocFormConKhenThuong && !Module_CauHinhMay.MayYeu)   // khen thưởng có ở cả 3 chế độ
                {
                    if (!await BuocKho<Form4_1_KhenThuong_Vo>(f => f.ChoTrangDauNapXongAsync(),
                        truocKhiShow: f => f.DungSanTrangDauAsync(() => Dung() || !Module_KhoGiaoDien.LaTrongKho(f)))) return;
                    moc.Append($", Form4_2_KhenThuong_CaNhan {sw.ElapsedMilliseconds}");
                }
                if (NapTruocFormConNhatKy && !Module_CauHinhMay.MayYeu)
                {
                    if (!await BuocKho<Form1_9_HeThong_NhatKy>(f => f.NapTruocDuLieuAsync())) return;
                    moc.Append($", Form1_9_HeThong_NhatKy {sw.ElapsedMilliseconds}");
                }
            }
            catch (Exception ex) { Debug.WriteLine("[Kho] " + ex); }
            finally
            {
                Debug.WriteLine("[Kho] " + moc);
                Form1_1_HeThong_DangNhap.GhiDongNhatKyDo(moc + " ms");
            }
            // Một bước: false = phải dừng hẳn (đăng nhập xong / đóng form), true = đi tiếp
            async Task<bool> BuocKho<T>(Func<T, Task> choDuLieu, Func<T, Task>? truocKhiShow = null, bool uuTien = false) where T : Form, new()
            {
                var type = typeof(T);
                if (_daNapKho.Contains(type)) return true;
                if (_forms.TryGetValue(type, out var da) && !da.IsDisposed && !Module_KhoGiaoDien.LaTrongKho(da))
                {
                    _daNapKho.Add(type);   // người dùng đã mở trang này trên Form1_5_HeThong_KhungChinh -> không cần kho nữa
                    return true;
                }
                string ten = type.Name;   // tên cho nhật ký đo hiệu năng (Module_DoHieuNang)
                using var _doTong = Module_DoHieuNang.Khoang($"Kho {ten}: TỔNG bước kho{(Module_NhuongUI.TangToc ? " [tăng tốc]" : "")}");
                // Thời gian ĐỨNG CHỜ (nhường người dùng / đèn đỏ) được đo riêng: phân biệt "chậm vì làm" với "chậm vì chờ"
                async Task<bool> NhuongCoDo(string buoc)
                {
                    using (Module_DoHieuNang.Khoang($"Kho {ten}: đứng chờ nhường trước {buoc}"))
                        return await Nhuong(uuTien);
                }
                if (!await NhuongCoDo("dựng")) return false;
                T? f;
                using (Module_DoHieuNang.Khoang($"Kho {ten}: dựng (new + tạo handle theo lát)"))
                    f = await NapTruocFormConAsync<T>(Dung);
                if (f == null || f.IsDisposed) return !Dung();
                if (!Module_KhoGiaoDien.LaTrongKho(f)) { _daNapKho.Add(type); return true; }
                if (Dung()) return false;
                if (truocKhiShow != null)
                {
                    // Phần nặng của Load được dựng trước, mỗi khối đợi lúc rảnh
                    if (!await NhuongCoDo("dựng trang con")) return false;
                    if (!Module_KhoGiaoDien.LaTrongKho(f)) { _daNapKho.Add(type); return true; }
                    try { await truocKhiShow(f); }
                    catch (Exception ex) { Debug.WriteLine("[Kho] Dựng trang con: " + ex.Message); }
                    if (Dung()) return false;
                }
                if (!await NhuongCoDo("Load")) return false;
                if (!Module_KhoGiaoDien.LaTrongKho(f)) { _daNapKho.Add(type); return true; }
                // Show TRONG KHO (kho đang ẩn): Load chạy + bắt đầu nạp dữ liệu, dàn trang theo đúng cỡ thật,
                // mọi lệnh Focus() trong Load/Shown đều vô hiệu -> không giật con trỏ khỏi ô mật khẩu.
                using (Module_DoHieuNang.Doan($"Kho {ten}: ShowTrongKho (phần đồng bộ của Load)"))
                    Module_KhoGiaoDien.ShowTrongKho(f);
                using (Module_DoHieuNang.Khoang($"Kho {ten}: chờ dữ liệu nạp xong"))
                    await ChoToiDa(choDuLieu(f), Dung);
                if (Dung()) return false;
                if (!Module_KhoGiaoDien.LaTrongKho(f)) { _daNapKho.Add(type); return true; }
                // Vẽ thật 1 lần (lần vẽ đầu là lần chậm nhất) rồi ẩn đi, chờ được gọi ra.
                if (!await NhuongCoDo("vẽ")) return false;
                if (!Module_KhoGiaoDien.LaTrongKho(f)) { _daNapKho.Add(type); return true; }
                using (Module_DoHieuNang.Doan($"Kho {ten}: vẽ thật lần đầu"))
                    Module_KhoGiaoDien.VeNong(f);
                if (Module_KhoGiaoDien.LaTrongKho(f) && !ReferenceEquals(f, _currentChild)) f.Hide();
                _daNapKho.Add(type);
                return true;
            }
        }
        /// <summary>
        /// Gọi từ form đăng nhập (luồng UI) SAU khi xác thực thành công, TRƯỚC khi hiện Form1_5_HeThong_KhungChinh, ở chế độ tăng tốc.
        /// CHỈ bảo đảm Trang chủ (Form1_6_HeThong_TrangChu) đã nằm sẵn trong kho (dựng + Load + dữ liệu + vẽ thật 1 lần) để khung hình đầu tiên
        /// của Form1_5_HeThong_KhungChinh đã đầy đủ. Các trang khác (Phân loại, Thống kê, Khen thưởng, Nhật ký, Cài đặt) KHÔNG chặn đăng nhập nữa:
        /// chúng được nạp tiếp ở nền sau khi Form1_5_HeThong_KhungChinh đã hiện (<see cref="NapTruocTrangConSauKhiHienAsync"/>); người dùng bấm
        /// trang nào chưa có trong kho thì OpenChildForm dựng ngay trang đó (trang đang nằm dở trong kho được "nhấc" ra luôn).
        /// Trước đây phải chờ đủ 5 trang (đo được 1,5–2,6 s ngồi nhìn % trên nút Đăng nhập).
        /// Quá <paramref name="toiDaMs"/> thì thôi chờ: Form1_5_HeThong_KhungChinh vẫn hiện, Trang chủ được Form1_5_HeThong_KhungChinh_Load lo nốt như cũ.
        /// Không bao giờ ném lỗi. Trả true nếu Trang chủ đã sẵn trong kho.
        /// </summary>
        internal async Task<bool> DamBaoTrangChuTrongKhoAsync(int toiDaMs)
        {
            if (IsDisposed || _isClosing || !NapTruocFormConTrangChu) return false;
            var loaiTrangChu = typeof(Form1_6_HeThong_TrangChu);
            bool DaXong() => _daNapKho.Contains(loaiTrangChu);
            if (DaXong()) return true;   // đã nạp sẵn lúc người dùng còn gõ mật khẩu: vào ngay
            bool tangTocCu = Module_NhuongUI.TangToc;
            var sw = Stopwatch.StartNew();
            try
            {
                // BẬT TĂNG TỐC TRƯỚC KHI gọi NapKhoAsync: hàm này chạy ĐỒNG BỘ tới lệnh await đầu tiên (Nhuong) - nếu lúc đó
                // TangToc còn false thì bước kho sẽ đứng chờ "đèn đỏ" của CHÍNH lần đăng nhập này (đo được: 3,9 s chờ không).
                Module_NhuongUI.TangToc = true;
                // Lượt kho riêng, nối đuôi lượt đang chạy (nếu có) và TỰ DỪNG ngay sau Trang chủ: không kéo theo các trang khác
                // vào lúc người dùng đang chờ (chúng được làm sau khi Form1_5_HeThong_KhungChinh hiện, ở chế độ nhường người dùng).
                Task chay = NapKhoAsync(DaXong, truocDangNhap: true);
                while (!DaXong() && !chay.IsCompleted && !IsDisposed && !_isClosing && sw.ElapsedMilliseconds < toiDaMs)
                {
                    Module_NhuongUI.TangToc = true;   // giữ tăng tốc suốt lượt chờ (lượt dựng Form1_5_HeThong_KhungChinh song song có thể vừa tắt nó)
                    await Task.WhenAny(chay, Task.Delay(30));
                }
            }
            catch (Exception ex) { Debug.WriteLine("[Kho] DamBaoTrangChu: " + ex); }
            finally { Module_NhuongUI.TangToc = tangTocCu; }
            bool xong = DaXong();
            Form1_1_HeThong_DangNhap.GhiDongNhatKyDo($"Chờ Trang chủ trước khi vào: {sw.ElapsedMilliseconds} ms ({(xong ? "đã sẵn" : "chưa xong - Form1_5_HeThong_KhungChinh nạp nốt sau khi hiện")})");
            return xong;
        }
        /// <summary>Ước lượng cỡ PanelContainer khi Form1_5_HeThong_KhungChinh phóng to (trước đăng nhập Form1_5_HeThong_KhungChinh chưa hiện nên chưa biết cỡ thật).</summary>
        private Size UocLuongCoVungChua()
        {
            try
            {
                Rectangle wa = (Screen.PrimaryScreen ?? Screen.AllScreens[0]).WorkingArea;
                int dW = Math.Max(0, ClientSize.Width - PanelContainer.Width);    // menu trái
                int dH = Math.Max(0, ClientSize.Height - PanelContainer.Height);  // thanh tiêu đề trong form
                return new Size(wa.Width - dW, wa.Height - SystemInformation.CaptionHeight - dH);
            }
            catch { return PanelContainer.ClientSize; }
        }
        private static async Task ChoDieuKien(Func<bool> xong, Func<bool> dung)
        {
            while (!xong() && !dung()) await Task.Delay(100);
        }
        /// <summary>Chờ một lượt nạp, tối đa vài giây (quá hạn thì để nó chạy tiếp ở nền); dừng chờ ngay khi cần dừng.</summary>
        private static async Task ChoToiDa(Task t, Func<bool>? dung = null, int toiDaMs = 15000)
        {
            try
            {
                var sw = Stopwatch.StartNew();
                while (!t.IsCompleted && sw.ElapsedMilliseconds < toiDaMs && !(dung?.Invoke() ?? false))
                    await Task.WhenAny(t, Task.Delay(100));
            }
            catch (Exception ex) { Debug.WriteLine("[Kho] " + ex.Message); }
        }
        private async Task<T?> NapTruocFormConAsync<T>(Func<bool> dung) where T : Form, new()
        {
            var type = typeof(T);
            if (_forms.TryGetValue(type, out var da) && !da.IsDisposed) return (T)da;
            T f;
            using (Module_DoHieuNang.Doan($"new {type.Name} (InitializeComponent)"))
                f = new T();                 // khối không chia nhỏ được (InitializeComponent) - đã được chờ lúc rảnh
            _forms[type] = f;
            // Vào KHO (chưa Show -> Load chưa chạy). OpenChildForm sẽ "nhấc" sang PanelContainer khi cần hiện.
            Module_KhoGiaoDien.DuaVaoKho(f);
            // Dừng chia lát khi trang đã được đưa ra Form1_5_HeThong_KhungChinh (Show lo phần còn lại) hoặc bị hủy
            await Module_NhuongUI.TaoHandleTheoLatAsync(f, () => dung() || f.IsDisposed || !Module_KhoGiaoDien.LaTrongKho(f));
            return f;
        }
        private static void VeThu(Control c)
        {
            try
            {
                int w = Math.Max(1, c.Width), h = Math.Max(1, c.Height);
                using var bmp = new Bitmap(w, h);
                c.DrawToBitmap(bmp, new Rectangle(0, 0, w, h));
            }
            catch (Exception ex) { Debug.WriteLine("[Preload] VeThu: " + ex.Message); }
        }
        /// <summary>
        /// Gọi ngay trước khi hiện Form1_5_HeThong_KhungChinh sau đăng nhập.
        /// Lần đầu: không cần làm gì (Form1_5_HeThong_KhungChinh_Load chạy lúc Show và đọc SessionInfo mới nhất).
        /// Đăng nhập lại (Form1_5_HeThong_KhungChinh đã chạy Load): nạp lại thông tin người dùng và về trang chủ.
        /// </summary>
        public void ApDungPhienDangNhap()
        {
            if (IsDisposed) return;
            _ = Module_HeThong.BaoNamVuaTuChuyenAsync(this);
            Module_ManifestCSDL.HienThongBaoSauDangNhap(this);   // chờ trang chính hiện xong rồi mới báo
            if (!_loadExecuted) return;
            int rongMenuTruoc = sidebarWidth;
            KhoiTaoDuLieuNguoiDung();
            if (!sidebarExpanded && rongMenuTruoc > 0) sidebarWidth = rongMenuTruoc; // tránh ghi đè bằng 0 khi menu đang ẩn
            Btn_Trangchu_Click(kryptonButton1_Trangchu, EventArgs.Empty);
        }
        // ================= TỐI ƯU HIỂN THỊ (chống chớp) =================
        // Lưu ý: KHÔNG dùng WS_EX_COMPOSITED / UserPaint cho form chứa Krypton + form con,
        // vì nó khiến cả cây control bị vẽ lại liên tục -> nhấp nháy, nhức mắt.
        private void ApplyPerformanceTuning()
        {
            DoubleBuffered = true;
            EnableDoubleBuffer(PanelLeft);
            EnableDoubleBuffer(PanelTop);
            EnableDoubleBuffer(PanelContainer);
            EnableDoubleBuffer(TableLayoutPanel1);
            EnableDoubleBuffer(TableLayoutPanel2);
        }
        private static void EnableDoubleBuffer(Control c)
        {
            typeof(Control).GetProperty("DoubleBuffered",
                BindingFlags.Instance | BindingFlags.NonPublic)?.SetValue(c, true);
        }
        /// <summary>Ẩn/hiện menu trái có hiệu ứng trượt kiểu web (LopTruotMenu); không làm được hiệu ứng => đổi tức thì.</summary>
        private void DoiRongMenu(int rongMoi)
        {
            if (PanelLeft.Width == rongMoi) return;
            if (!_daCloak && !_isClosing && Visible)
                LopTruotMenu.Chay(this, PanelLeft, PanelContainer, rongMoi, () => DoiRongMenuNgay(rongMoi));
            else
                DoiRongMenuNgay(rongMoi);
        }
        /// <summary>Đổi bề rộng menu trái thật: gom thành 1 lần layout thay vì nhiều lần.</summary>
        private void DoiRongMenuNgay(int rongMoi)
        {
            if (PanelLeft.Width == rongMoi) return;
            SuspendLayout();
            Module_HeThong.TamDungVe(PanelContainer);   // đổi bề rộng menu làm form con layout lại toàn bộ: chỉ vẽ 1 lần sau khi xong
            try
            {
                // Hẹp hơn bề rộng đầy đủ => sidebar thành thanh icon (ẩn chữ, logo, ô tự động thu gọn)
                Module_SidebarHienDai.DatThuGon(PanelLeft, sidebarWidth > 0 && rongMoi < sidebarWidth);
                PanelLeft.Width = rongMoi;
            }
            finally { ResumeLayout(true); Module_HeThong.TiepTucVe(PanelContainer); }
        }
    }
}
public static class UIHelper
{
    public static void SafeInvoke(Control? ctrl, Action action)
    {
        if (ctrl == null) return;
        if (ctrl.IsDisposed) return;
        if (!ctrl.IsHandleCreated) return;
        try
        {
            if (ctrl.InvokeRequired)
                ctrl.BeginInvoke(action);
            else
                action();
        }
        catch
        {
        }
    }
    internal static class AppRuntime
    {
        // cache RAM
        public static bool TuDongAnMenu = false;
    }
}
