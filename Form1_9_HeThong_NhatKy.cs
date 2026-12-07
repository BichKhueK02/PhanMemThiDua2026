///Phiên bản 2
using ClosedXML.Excel;
using Krypton.Toolkit;
using Microsoft.Data.Sqlite;
using System.Collections.Concurrent;
using System.Data;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using static PhanMemThiDua2026.Module_HamDungChung;
namespace PhanMemThiDua2026
{
    //TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026
    public partial class Form1_9_HeThong_NhatKy : Form
    {
        // Thêm biến này vào Form2_2_PhanLoai_DanhSach, Form1_9_HeThong_NhatKy, Form3_2_ThiDua_CaNhan
        public bool DaLoadDuLieu { get; set; } = false;
        // Lê Trung Kiên -  Yêu mèo cam
        private readonly string _csdl3Path = Module_DanduongGPS.DuongDanCSDL3;
        private const int PAGE_SIZE_DEFAULT = 500;
        private const int PAGE_SIZE_MIN = 1;
        private const int PAGE_SIZE_MAX = 1000;
        private int _pageSize = PAGE_SIZE_DEFAULT;
        private int _currentPage = 1;
        private int _totalPages = 1;
        private bool _daCaiDatCot = false;
        private int _soDongDaXoaTuDong = 0;
        private bool _sortAsc = false;
        // Icon cột Hành động: tự vẽ + cache dùng chung ở Module_IconLuoi (không giải mã ảnh Resources, không co ảnh mỗi lần vẽ ô)
        // 🔥 BIẾN CACHE FONT TĨNH (Tối ưu RAM & Handle GDI+, dùng chung biến tên Font từ Module_HeThong)
        private static readonly Font _fontGridHeader = new Font(Module_HeThong.TenFontHeThong, 9F, FontStyle.Bold);
        private static readonly Font _fontGridCell = new Font(Module_HeThong.TenFontHeThong, 9F, FontStyle.Regular);
        private static readonly Font _fontStatus = new Font(Module_HeThong.TenFontHeThong, 9F, FontStyle.Regular);
        // Đổi các biến toàn cục DataTable thành List
        private List<NhatKyModel> _listFull = new List<NhatKyModel>();
        private List<NhatKyModel> _listFiltered = new List<NhatKyModel>();
        private List<NhatKyModel> _listCurrentPage = new List<NhatKyModel>();
        private bool _isPaging = false;
        private DateTime? _filterTuNgay = null;
        private DateTime? _filterDenNgay = null;
        private string _filterTaiKhoan = Module_HeThong.Tat_Ca;
        private string _filterMayTinh = Module_HeThong.Tat_Ca; // Mặc định là Module_HeThong.Tat_Ca
        // Thêm biến này ở khu vực khai báo biến đầu class
        private string _chuoiTuDongXoa = "";
        private bool _dangLamMoiBoLoc = false; // Chặn bấm dồn dập / re-entry
        // Form đã hoàn tất quá trình khởi tạo ban đầu
        private bool _daKhoiTaoHoanTat = false;
        // Đang chương trình nạp lại ComboBox
        private bool _dangNapComboBox = false;
        // Đang thực hiện thao tác lọc
        private bool _dangLocDuLieu = false;
        private bool _isInit = false;
        private int _reloadDangChay = 0;
        private string? _localIP;
        private static readonly object _localIpLock = new();
        // THÊM
        private bool _reloadChoXuLy = false;
        // Pooling=false: đóng hẳn tệp khi Dispose (xem ghi chú ở Module_NhatKy.ConnectionString)
        private static SqliteConnection TaoKetNoiNhatKy(string duongDan) =>
            new SqliteConnection(new SqliteConnectionStringBuilder { DataSource = duongDan, Pooling = false }.ToString());
        // ===== NẠP DỮ LIỆU NHANH (nạp thô, giải mã theo trang, nạp sẵn lúc Form1_5_HeThong_KhungChinh khởi động) =====
        private Task? _tacVuNapDau;                  // nạp lần đầu: chạy đúng 1 lần, dùng chung cho "nạp sẵn" (Form1_5_HeThong_KhungChinh) và lúc form hiện
        private bool _daNapDau;                      // đã đổ dữ liệu lần đầu lên lưới
        private long _idLonNhat;                     // ID lớn nhất đang có trong RAM (để chỉ nạp thêm dòng mới)
        private int _dangCapNhatDongMoi;             // chốt chống chạy chồng của nạp dòng mới
        private bool _canChayLaiDongMoi;
        private int _baoTriNenDaChay;                // bảo trì CSDL nhật ký: 1 lần mỗi lần mở chương trình
        private int _phienNap;                       // tăng mỗi lần đổ dữ liệu -> bỏ kết quả giải mã nền của lần cũ
        private static readonly string[] _cacDinhDangNgay = { "dd-MM-yyyy HH:mm:ss", Module_HeThong.DinhDang_NgayGio_Gach, Module_HeThong.DinhDang_NgayGio_CSDL, "dd-MM-yyyy", Module_HeThong.Ngay_Thang_Nam, "M/d/yyyy h:mm:ss tt" };
        public Form1_9_HeThong_NhatKy()
        {
            InitializeComponent();
            Module_BieuTuongNut.ApDung(this);   // biểu tượng nút: Hiện đại = tự vẽ, Cổ điển = ảnh gốc nhúng trong exe
            Module_GiaoDien_1_9_HeThong_NhatKy.ApDung(this);   // giao diện kiểu web như Form1_6_HeThong_TrangChu (thẻ, combo bo tròn, nút tím, khung lưới) - chỉ đổi trình bày
            BatDoubleBufferDeQuy(this);   // chỉ tinh chỉnh hiển thị: giảm chớp khi layout/resize các khối lồng nhau
            // BẬT DOUBLE BUFFERING NGAY TẠI ĐÂY
            EnableDoubleBuffered(kryptonDataGridView1);
            this.Load += Form1_9_HeThong_NhatKy_Load;
            this.Shown += Form1_9_HeThong_NhatKy_Shown;
            this.KeyPreview = true; // THÊM DÒNG NÀY
            // GẮN MENU CHUỘT PHẢI VÀO DATAGRIDVIEW Ở ĐÂY NÈ
            kryptonDataGridView1.ContextMenuStrip = contextMenuStrip1;
            InitToolTips();
            textBox_SoDongHienThi.KeyDown -= textBox_SoDongHienThi_KeyDown;
            textBox_SoDongHienThi.KeyDown += textBox_SoDongHienThi_KeyDown;
            kryptonButton_TiepTheo.Click -= kryptonButton_TiepTheo_Click;
            kryptonButton_TiepTheo.Click += kryptonButton_TiepTheo_Click;
            kryptonButton_TroLai.Click -= kryptonButton_TroLai_Click;
            kryptonButton_TroLai.Click += kryptonButton_TroLai_Click;
            kryptonButton_ApDungSoTrang.Click -= kryptonButton_ApDungSoTrang_Click;
            kryptonButton_ApDungSoTrang.Click += kryptonButton_ApDungSoTrang_Click;
            comboBox_LocTaiKhoan.SelectedIndexChanged -= comboBox_LocTaiKhoan_SelectedIndexChanged;
            comboBox_LocTaiKhoan.SelectedIndexChanged += comboBox_LocTaiKhoan_SelectedIndexChanged;
            comboBox1_MayTinh.SelectedIndexChanged -= comboBox1_MayTinh_SelectedIndexChanged;
            comboBox1_MayTinh.SelectedIndexChanged += comboBox1_MayTinh_SelectedIndexChanged;
            radioButton1_TuAZ.CheckedChanged -= RadioSapXep_CheckedChanged;
            radioButton1_TuAZ.CheckedChanged += RadioSapXep_CheckedChanged;
            radioButton1_TuZA.CheckedChanged -= RadioSapXep_CheckedChanged;
            radioButton1_TuZA.CheckedChanged += RadioSapXep_CheckedChanged;
            // ⭐ THÊM 2 DÒNG NÀY ĐỂ NÚT LỌC HOẠT ĐỘNG:
            kryptonButton1_LocTheoNgayThangNam.Click -= kryptonButton1_LocTheoNgayThangNam_Click;
            kryptonButton1_LocTheoNgayThangNam.Click += kryptonButton1_LocTheoNgayThangNam_Click;
            kryptonButton1_LamMoiBoLoc.Click -= kryptonButton1_LamMoiBoLoc_Click;
            kryptonButton1_LamMoiBoLoc.Click += kryptonButton1_LamMoiBoLoc_Click;
            // Đăng ký sự kiện tự vẽ bảng
            kryptonDataGridView1.CellPainting -= KryptonDataGridView1_CellPainting;
            kryptonDataGridView1.CellPainting += KryptonDataGridView1_CellPainting;
            // 
            // SỰ KIỆN DOUBLE CLICK DATAGRID - MỞ CHI TIẾT NHẬT KÝ
            // 
            kryptonDataGridView1.CellDoubleClick -= KryptonDataGridView1_CellDoubleClick;
            kryptonDataGridView1.CellDoubleClick += KryptonDataGridView1_CellDoubleClick;
            // 1. Đăng ký sự kiện lắng nghe khi CSDL Nhật ký thay đổi
            Module_NhatKy.OnNhatKyDaThayDoi += Form1_9_HeThong_NhatKy_OnNhatKyDaThayDoi;
            // Thêm vào constructor Form1_9_HeThong_NhatKy()
            this.Activated += Form1_9_HeThong_NhatKy_Activated;
            this.VisibleChanged += Form1_9_HeThong_NhatKy_VisibleChanged;   // chuyển tab về Nhật ký: chỉ nạp thêm các dòng mới
            // 2. Đăng ký sự kiện FormClosed để gỡ bỏ lắng nghe khi đóng Form
            this.FormClosed += Form1_9_HeThong_NhatKy_FormClosed;
            // Form nhúng (TopLevel=false) có thể bị Dispose mà không qua FormClosed -> sự kiện static sẽ giữ form trong RAM mãi.
            this.Disposed += (s, ev) =>
            {
                Module_NhatKy.OnNhatKyDaThayDoi -= Form1_9_HeThong_NhatKy_OnNhatKyDaThayDoi;
                _toolTipPhanTrang?.Dispose();
                _toolTipPhanTrang = null;
            };
        }
        private void Form1_9_HeThong_NhatKy_Load(object? sender, EventArgs e)
        {
            KhoiTaoGiaoDienMotLan();
        }
        // Dựng giao diện + cột lưới: idempotent. Được gọi từ Load HOẶC từ bước nạp sẵn dữ liệu (form chưa hiện),
        // nên lưới đã đầy dữ liệu ngay khi người dùng bấm mở trang.
        private void KhoiTaoGiaoDienMotLan()
        {
            if (_isInit) return;
            _isInit = true;
            Module_MenuChuotPhai.TichHopGiaoDien(contextMenuStrip1);
            // CẤU HÌNH DATE TIME PICKER
            kryptonDateTimePicker1_NgayThangNamBatDau.Format = DateTimePickerFormat.Custom;
            kryptonDateTimePicker1_NgayThangNamBatDau.CustomFormat = Module_HeThong.Ngay_Thang_Nam;
            kryptonDateTimePicker1_NgayThangNamKetThuc.Format = DateTimePickerFormat.Custom;
            kryptonDateTimePicker1_NgayThangNamKetThuc.CustomFormat = Module_HeThong.Ngay_Thang_Nam;
            // Ngày bắt đầu = hôm nay - 1 tháng, ngày kết thúc = hôm nay
            DateTime ngayHienTai = DateTime.Today;
            kryptonDateTimePicker1_NgayThangNamBatDau.Value = ngayHienTai.AddMonths(-1);
            kryptonDateTimePicker1_NgayThangNamKetThuc.Value = ngayHienTai;
            textBox_SoDongHienThi.Text = PAGE_SIZE_DEFAULT.ToString();
            CauHinhCangDeuStatusStrip();
            CaiDatCot();
            kryptonDataGridView1.VirtualMode = true;
            kryptonDataGridView1.CellValueNeeded -= KryptonDataGridView1_CellValueNeeded;
            kryptonDataGridView1.CellValueNeeded += KryptonDataGridView1_CellValueNeeded;
            toolStripStatusLabel1.Text = $"Tài khoản: {Module_TaiKhoan.TenTaiKhoan_RAM}";
        }
        private async void Form1_9_HeThong_NhatKy_Shown(object? sender, EventArgs e)
        {
            try
            {
                // Nếu Form1_5_HeThong_KhungChinh đã nạp sẵn thì tác vụ này đã xong: lưới đã có dữ liệu, không làm gì thêm
                await DamBaoDaNapAsync();
                if (!_daNapDau && !IsDisposed)
                    await DamBaoDaNapAsync();          // lần nạp sẵn thất bại: thử lại 1 lần khi hiện
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[Form1_9_HeThong_NhatKy_Shown] {ex}");
            }
        }
        /// <summary>Form1_5_HeThong_KhungChinh gọi khi nạp sẵn các trang (form còn ẩn): đọc CSDL ở luồng nền, đổ lên lưới trên luồng giao diện.</summary>
        internal Task NapTruocDuLieuAsync() => DamBaoDaNapAsync();
        /// <summary>Nạp dữ liệu lần đầu đúng 1 lần (gọi nhiều lần trả về cùng một tác vụ). Phải gọi từ luồng giao diện.</summary>
        public Task DamBaoDaNapAsync()
        {
            if (IsDisposed) return Task.CompletedTask;
            if (IsHandleCreated && InvokeRequired)
                return (Task)Invoke(new Func<Task>(DamBaoDaNapAsync));
            return _tacVuNapDau ??= NapDauAsync();
        }
        private async Task NapDauAsync()
        {
            try
            {
                using (Module_DoHieuNang.Doan("Form1_9_HeThong_NhatKy: KhoiTaoGiaoDienMotLan")) KhoiTaoGiaoDienMotLan();
                var duLieu = await Task.Run(() => DocThoTuNen());
                if (IsDisposed) return;
                using (Module_DoHieuNang.Doan("Form1_9_HeThong_NhatKy: AplyDuLieuTho (đổ dữ liệu + trang đầu)")) AplyDuLieuTho(duLieu);
                _daKhoiTaoHoanTat = true;
                BaoTriNenMotLan();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[Form1_9_HeThong_NhatKy.NapDau] {ex}");
                _tacVuNapDau = null;               // cho phép thử lại ở lần gọi sau
            }
        }
        // Luồng nền: chuẩn bị bảng + đọc THÔ toàn bộ dòng (KHÔNG giải mã - việc nặng nhất của bản cũ)
        private List<NhatKyModel> DocThoTuNen()
        {
            var tacIp = Task.Run(() => { try { GetLocalIP(); } catch { } });   // dò IP song song với việc đọc CSDL
            try { using var cnXoa = TaoKetNoiNhatKy(_csdl3Path); cnXoa.Open(); Module_NhatKy.DamBaoBangTuDongXoa(cnXoa); } catch (Exception ex) { Debug.WriteLine($"[Form1_9_HeThong_NhatKy] Bảng tự động xóa: {ex.Message}"); }
            try { Module_TaiKhoan.NapTaiKhoanTuCSDL(); } catch (Exception ex) { Debug.WriteLine($"[Form1_9_HeThong_NhatKy] Nạp tài khoản: {ex.Message}"); }
            List<NhatKyModel> ds;
            try
            {
                ds = Module_NhatKy.DocNhatKyTho(0);
            }
            catch (SqliteException)
            {
                // Bảng nhật ký chưa có: tạo rồi đọc lại
                KiemTraVaTaoBangNhatKyAsync(_csdl3Path).GetAwaiter().GetResult();
                ds = Module_NhatKy.DocNhatKyTho(0);
            }
            tacIp.Wait();
            return ds;
        }
        // Đổ dữ liệu thô lên lưới NGAY (mặc định: mới nhất trước, chưa cần giải mã gì), rồi giải mã cột lọc ở nền
        private void AplyDuLieuTho(List<NhatKyModel> ds)
        {
            int phien = ++_phienNap;
            _listFull = ds;
            long max = 0;
            foreach (var x in ds) if (x.ID > max) max = x.ID;
            _idLonNhat = max;
            Interlocked.Increment(ref _filterVersion);       // hủy mọi lần lọc đang chạy trên dữ liệu cũ
            DatLaiBoLocVeMacDinh();                          // _sortAsc = false: mới nhất trước = đúng thứ tự CSDL trả về
            _listFiltered = new List<NhatKyModel>(ds);
            _currentPage = 1;
            kryptonDataGridView1.RowCount = 0;
            LoadPageAsync();
            Cursor = Cursors.Default;
            _daNapDau = true;
            DaLoadDuLieu = true;
            GiaiMaNenRoiNapComboAsync(phien);
        }
        // Giải mã Tên máy / Tài khoản / Ngày cho bộ lọc ở luồng nền, xong mới nạp 2 combobox (lưới đã hiện từ trước đó)
        private async void GiaiMaNenRoiNapComboAsync(int phien)
        {
            try
            {
                var ds = _listFull;
                await Task.Run(() => GiaiMaNenSongSong(ds, () => IsDisposed || phien != _phienNap));
                if (IsDisposed || phien != _phienNap) return;
                _dangNapComboBox = true;
                try { using (Module_DoHieuNang.Doan("Form1_9_HeThong_NhatKy: LoadComboBoxTaiKhoan")) LoadComboBoxTaiKhoan(); }
                finally { _dangNapComboBox = false; }
                using (Module_DoHieuNang.Doan("Form1_9_HeThong_NhatKy: LoadComboBoxMayTinh")) LoadComboBoxMayTinh();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[Form1_9_HeThong_NhatKy.GiaiMaNen] {ex.Message}");
            }
        }
        // Bảo trì CSDL nhật ký (tự động xóa / VACUUM) chạy nền, chậm lại vài giây và chỉ 1 lần: không nằm trên đường mở form
        private void BaoTriNenMotLan()
        {
            if (Interlocked.Exchange(ref _baoTriNenDaChay, 1) == 1) return;
            _ = Task.Run(() => ApDungTuDongXoaNenAsync(2500));
        }
        /// <summary>
        /// Form1_5_HeThong_KhungChinh gọi sau khi Form6_1_CaiDat_TrangChinh lưu cấu hình: áp "Tự động xóa nhật ký" mới ngay (ngưỡng xóa + chữ trên thanh trạng thái).
        /// Chưa nạp lần nào thì thôi: lần nạp đầu đọc thẳng giá trị mới.
        /// </summary>
        internal void ApDungCauHinhTuDongXoa()
        {
            if (IsDisposed || !_daNapDau) return;
            _ = Task.Run(() => ApDungTuDongXoaNenAsync(0));
        }
        private async Task ApDungTuDongXoaNenAsync(int treMs)
        {
            try
            {
                if (treMs > 0) await Task.Delay(treMs);
                if (IsDisposed) return;
                await TuDongXoaNhatKyNeuCanAsync();
                CapNhatStatusLabelTuDongXoaNgam();
                if (_soDongDaXoaTuDong > 0 && !IsDisposed && IsHandleCreated)
                    BeginInvoke(new Action(() => { _ = ReloadDuLieuAsync(); }));   // RAM còn các dòng vừa bị xóa: nạp lại 1 lần
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[Form1_9_HeThong_NhatKy.BaoTriNen] {ex.Message}");
            }
        }
        private void Form1_9_HeThong_NhatKy_FormClosed(object? sender, FormClosedEventArgs e)
        {
            // 2. Hủy đăng ký khi đóng Form để giải phóng tài nguyên
            Module_NhatKy.OnNhatKyDaThayDoi -= Form1_9_HeThong_NhatKy_OnNhatKyDaThayDoi;
        }
        private bool _needsReloadOnVisible = false;
        // CSDL nhật ký vừa có dòng mới (Module_NhatKy báo SAU khi đã ghi xuống đĩa).
        // Bản cũ nạp lại TOÀN BỘ (giải mã hàng chục nghìn ô) + đặt lại bộ lọc cho MỖI dòng nhật ký; nay chỉ đọc các dòng mới hơn.
        private void Form1_9_HeThong_NhatKy_OnNhatKyDaThayDoi()
        {
            if (IsDisposed) return;
            if (InvokeRequired)
            {
                if (IsHandleCreated)
                {
                    try { BeginInvoke(new Action(Form1_9_HeThong_NhatKy_OnNhatKyDaThayDoi)); } catch (InvalidOperationException) { }
                }
                return;
            }
            if (!_daNapDau) return;                  // lần nạp đầu sẽ lấy luôn các dòng này
            if (Visible)
                _ = CapNhatDongMoiAsync();
            else
                _needsReloadOnVisible = true;
        }
        private void Form1_9_HeThong_NhatKy_Activated(object? sender, EventArgs e)
        {
            if (_needsReloadOnVisible && _daNapDau)
            {
                _needsReloadOnVisible = false;
                _ = CapNhatDongMoiAsync();
            }
        }
        private void Form1_9_HeThong_NhatKy_VisibleChanged(object? sender, EventArgs e)
        {
            if (!Visible) return;
            // Trang được nạp sẵn từ lúc CHƯA đăng nhập (kho giao diện) -> nhãn tài khoản cần lấy theo phiên hiện tại
            if (!Module_KhoGiaoDien.LaTrongKho(this)) CapNhatHienThiTaiKhoanLabel();
            if (!_daNapDau) return;
            _needsReloadOnVisible = false;
            _ = CapNhatDongMoiAsync();
        }
        // Đọc các dòng có ID lớn hơn ID đang có, chèn lên đầu danh sách RAM, lọc lại âm thầm (giữ nguyên trang + bộ lọc đang chọn)
        private async Task CapNhatDongMoiAsync()
        {
            if (IsDisposed || !_daNapDau) return;
            if (Volatile.Read(ref _reloadDangChay) == 1) return;        // đang nạp đầy đủ: nó sẽ lấy luôn dòng mới
            if (Interlocked.Exchange(ref _dangCapNhatDongMoi, 1) == 1)
            {
                _canChayLaiDongMoi = true;
                return;
            }
            try
            {
                do
                {
                    _canChayLaiDongMoi = false;
                    long idCu = _idLonNhat;
                    var moi = await Task.Run(() => Module_NhatKy.DocNhatKyTho(idCu));
                    if (IsDisposed) return;
                    if (idCu != _idLonNhat) { _canChayLaiDongMoi = true; continue; }   // có lần nạp đầy đủ chen vào
                    if (moi.Count == 0) continue;
                    await Task.Run(() => GiaiMaNenSongSong(moi));
                    if (IsDisposed || idCu != _idLonNhat) { _canChayLaiDongMoi = !IsDisposed; continue; }
                    _listFull.InsertRange(0, moi);                       // moi đã xếp mới nhất trước
                    long max = _idLonNhat;
                    foreach (var x in moi) if (x.ID > max) max = x.ID;
                    _idLonNhat = max;
                    BoSungComboNeuMoi(comboBox_LocTaiKhoan, moi.Select(x => x.TaiKhoan));
                    BoSungComboNeuMoi(comboBox1_MayTinh, moi.Select(x => x.TenMay));
                    await ThucThiBoLocToanDienAsync(imLang: true);
                }
                while (_canChayLaiDongMoi && !IsDisposed);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[Form1_9_HeThong_NhatKy.CapNhatDongMoi] {ex.Message}");
            }
            finally
            {
                Interlocked.Exchange(ref _dangCapNhatDongMoi, 0);
            }
        }
        private static void BoSungComboNeuMoi(ComboBox cb, IEnumerable<string?> giaTri)
        {
            if (cb == null || cb.IsDisposed || cb.Items.Count == 0) return;     // combobox chưa được nạp: để lần nạp nền làm
            foreach (var g in giaTri)
            {
                if (string.IsNullOrWhiteSpace(g)) continue;
                string t = g.Trim();
                bool co = false;
                foreach (var it in cb.Items)
                {
                    if (string.Equals(it?.ToString(), t, StringComparison.OrdinalIgnoreCase)) { co = true; break; }
                }
                if (!co) cb.Items.Add(t);
            }
        }
        // 🔴 Đảm bảo hủy đăng ký khi đóng Form để tránh rò rỉ bộ nhớ (Memory Leak)
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            Module_NhatKy.OnNhatKyDaThayDoi -= Form1_9_HeThong_NhatKy_OnNhatKyDaThayDoi;
            base.OnFormClosed(e);
        }
        //public void ThemNhatKyTucThoi(NhatKyModel itemMoi)
        //{
            //if (itemMoi == null) return;
            //UIHelper.SafeInvoke(this, () =>
            //{
                //// 1. Giải mã và gán thuộc tính ngay cho bản ghi mới
                //itemMoi.ThoiGian = GiaiMaAnToan(itemMoi.ThoiGianRaw);
                //itemMoi.TaiKhoan = GiaiMaAnToan(itemMoi.TaiKhoanRaw);
                //itemMoi.TenMay = GiaiMaAnToan(itemMoi.TenMayRaw);
                //itemMoi.DaGiaiMaBoLoc = true;
                //// Chuẩn hóa DateTime để bộ lọc ngày nhận diện được ngay
                //// 2. Thêm vào đầu danh sách RAM
                //_listFull.Insert(0, itemMoi);
                //// 3. Tải lại bộ lọc và vẽ lại Grid
                //ThucThiBoLocToanDienAsync();
            //});
        //}
        private async Task KiemTraVaTaoBangNhatKyAsync(string csdl3Path)
        {
            // 1. Kiểm tra đường dẫn file CSDL
            if (string.IsNullOrWhiteSpace(csdl3Path)) return;
            try
            {
                // Nếu thư mục chứa file CSDL chưa tồn tại thì tạo mới thư mục
                string? folder = Path.GetDirectoryName(csdl3Path);
                if (!string.IsNullOrEmpty(folder) && !Directory.Exists(folder))
                {
                    Directory.CreateDirectory(folder);
                }
                // 2. Chuỗi kết nối tới file database
                using var conn = TaoKetNoiNhatKy(csdl3Path);
                await conn.OpenAsync();
                // 🔥 TỐI ƯU: Bật chế độ WAL để Form Nhật ký đọc ghi siêu tốc, chống lock DB
                using (var cmdWal = new SqliteCommand("PRAGMA journal_mode=WAL;", conn))
                {
                    await cmdWal.ExecuteNonQueryAsync();
                }
                // 3. Sử dụng từ khóa IF NOT EXISTS để SQLite tự kiểm tra và tạo nếu chưa có
                string query = @"
        CREATE TABLE IF NOT EXISTS ""NhatKyUngDung"" (
            ""ID""        INTEGER NOT NULL,
            ""ThoiGian""  TEXT,
            ""TenMay""    TEXT,
            ""ID_CPU""    TEXT,
            ""TaiKhoan""  TEXT,
            ""HanhDong""  TEXT,
            ""GhiChu""    TEXT,
            PRIMARY KEY(""ID"" AUTOINCREMENT)
        );";
                using var cmd = new SqliteCommand(query, conn);
                await cmd.ExecuteNonQueryAsync();
            }
            catch (Exception ex)
            {
                // Theo dõi lỗi an toàn trong cửa sổ Output (Debug) khi dev phần mềm
                System.Diagnostics.Debug.WriteLine($"[LỖI KHỞI TẠO DB NHẬT KÝ]: {ex.Message}");
            }
        }
        private void KryptonDataGridView1_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;
            if (_listCurrentPage == null || e.RowIndex >= _listCurrentPage.Count)
                return;
            try
            {
                NhatKyModel data = _listCurrentPage[e.RowIndex];
                if (data == null)
                    return;
                if (!data.DaGiaiMaBoLoc)
                {
                    data.ThoiGian = GiaiMaAnToan(data.ThoiGianRaw);
                    data.TaiKhoan = GiaiMaAnToan(data.TaiKhoanRaw);
                    data.DaGiaiMaBoLoc = true;
                }
                if (!data.DaGiaiMa)
                {
                    data.TenMay = GiaiMaAnToan(data.TenMayRaw);
                    data.IP = GetLocalIP();
                    data.ID_CPU = GiaiMaAnToan(data.ID_CPURaw);
                    data.HanhDong = GiaiMaAnToan(data.HanhDongRaw);
                    data.GhiChu = GiaiMaAnToan(data.GhiChuRaw);
                    data.DaGiaiMa = true;
                }
                HienThiFormAo_ChiTietNhatKy(data);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[Form1_9_HeThong_NhatKy] Lỗi mở chi tiết nhật ký: {ex}");
                MessageBox.Show(
                    "Không thể mở thông tin chi tiết nhật ký.\n\n" + ex.Message,
                    "Lỗi giao diện",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        private void HienThiFormAo_ChiTietNhatKy(NhatKyModel data)
        {
            if (data == null)
                return;
            Color mauNen = Color.White;
            Color mauNhan = Color.FromArgb(245, 243, 255);
            Color mauFooter = Color.FromArgb(248, 249, 250);
            Color mauHanhDong = Color.FromArgb(109, 40, 217);
            Color mauGhiChu = Color.FromArgb(80, 80, 80);
            using (var formAo = new FormAoBase())
            {
                formAo.Text = "Chi tiết nhật ký phần mềm";
                formAo.Size = new System.Drawing.Size(620, 560);
                formAo.FormBorderStyle = FormBorderStyle.FixedDialog;
                formAo.MaximizeBox = false;
                formAo.MinimizeBox = false;
                formAo.ShowIcon = false;
                formAo.ShowInTaskbar = false;
                formAo.StartPosition = FormStartPosition.CenterParent;
                formAo.BackColor = mauNen;
                var panelBottom = new Panel
                {
                    Dock = DockStyle.Bottom,
                    Height = 60,
                    BackColor = mauFooter
                };
                var btnClose = new KryptonButton
                {
                    Text = "Đóng",
                    Width = 120,
                    Height = 38,
                    DialogResult = DialogResult.OK,
                    Anchor = AnchorStyles.None
                };
                btnClose.StateCommon.Content.ShortText.Font = _fontGridHeader;
                btnClose.StateCommon.Border.Rounding = 5;
                Module_GiaoDien_1_9_HeThong_NhatKy.KieuNutChinh(btnClose);   // nút tím như các nút khác của trang
                btnClose.Location = new Point((formAo.ClientSize.Width - btnClose.Width) / 2, 11);
                panelBottom.Controls.Add(btnClose);
                var panelContent = new KryptonPanel
                {
                    Dock = DockStyle.Fill,
                    Padding = new Padding(20, 20, 20, 10)
                };
                panelContent.StateCommon.Color1 = mauNen;
                var grid = new KryptonDataGridView
                {
                    Dock = DockStyle.Fill,
                    ReadOnly = true,
                    AllowUserToAddRows = false,
                    AllowUserToDeleteRows = false,
                    AllowUserToResizeRows = false,
                    AllowUserToResizeColumns = false,
                    RowHeadersVisible = false,
                    ColumnHeadersVisible = false,
                    SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                    MultiSelect = false,
                    BackgroundColor = mauNen,
                    BorderStyle = BorderStyle.None,
                    AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells,
                    AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None
                };
                grid.GridStyles.Style = DataGridViewStyle.List;
                grid.StateCommon.Background.Color1 = mauNen;
                grid.StateCommon.DataCell.Content.Font = _fontGridCell;
                grid.RowTemplate.MinimumHeight = 42;
                grid.Columns.Add("Ten", "Thông tin");
                var cotTen = grid.Columns[0];
                cotTen.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                cotTen.Width = 210;
                cotTen.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                cotTen.DefaultCellStyle.Font = _fontGridHeader;
                cotTen.DefaultCellStyle.BackColor = mauNhan;
                cotTen.DefaultCellStyle.Padding = new Padding(15, 8, 10, 8);
                grid.Columns.Add("GiaTri", "Nội dung");
                var cotGiaTri = grid.Columns[1];
                cotGiaTri.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                cotGiaTri.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                cotGiaTri.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                cotGiaTri.DefaultCellStyle.Padding = new Padding(10, 8, 15, 8);
                int ThemDong(string ten, string giaTri, Color? mauGiaTri = null, Font? fontGiaTri = null)
                {
                    int rowIndex = grid.Rows.Add(
                        string.IsNullOrWhiteSpace(ten) ? "" : ten.Trim(),
                        string.IsNullOrWhiteSpace(giaTri) ? "—" : giaTri.Trim());
                    var rowData = grid.Rows[rowIndex];
                    if (mauGiaTri.HasValue)
                        rowData.Cells[1].Style.ForeColor = mauGiaTri.Value;
                    if (fontGiaTri != null)
                        rowData.Cells[1].Style.Font = fontGiaTri;
                    return rowIndex;
                }
                ThemDong("ID", data.ID.ToString("N0"));
                ThemDong("Thời gian", data.ThoiGian);
                ThemDong("Tên máy", data.TenMay);
                ThemDong("IP Address", data.IP);
                ThemDong("ID My Computer", data.ID_CPU);
                ThemDong("Tài khoản", data.TaiKhoan, Color.Green, _fontGridHeader);
                ThemDong("Hành động", data.HanhDong, mauHanhDong, _fontGridHeader);
                ThemDong(Module_HeThong.TieuDeCot.GhiChu, data.GhiChu, mauGhiChu);
                panelContent.Controls.Add(grid);
                formAo.Controls.Add(panelContent);
                formAo.Controls.Add(panelBottom);
                formAo.AcceptButton = btnClose;
                formAo.CancelButton = btnClose;
                formAo.Shown += (s, e) =>
                {
                    grid.ClearSelection();
                    if (grid.Rows.Count > 0)
                        grid.FirstDisplayedScrollingRowIndex = 0;
                    btnClose.Focus();
                };
                formAo.ShowDialog(this);
            }
        }
        private void CapNhatStatusLabelTuDongXoaNgam()
        {
            try
            {
                string luaChon = "Không xóa";
                using (var cn = TaoKetNoiNhatKy(_csdl3Path))
                {
                    cn.Open();
                    using var cmdSelect = cn.CreateCommand();
                    cmdSelect.CommandText = "SELECT Chon_GiaiTri FROM TuDong_XoaNhatKy WHERE ID = 1";
                    var result = cmdSelect.ExecuteScalar();
                    if (result != null && result != DBNull.Value) luaChon = result.ToString()!;
                }
                int soDongTuCsdl = luaChon switch
                {
                    "1000 dòng xóa tự động" => 1000,
                    "5000 dòng xóa tự động" => 5000,
                    "10000 dòng xóa tự động" => 10000,
                    _ => 0
                };
                // ⭐ LƯU THÔNG TIN XÓA NGẦM VÀ GỌI HÀM CẬP NHẬT CHUNG
                _chuoiTuDongXoa = soDongTuCsdl > 0 ? $" | Tự động xóa khi đạt {soDongTuCsdl} dòng" : "";
                CapNhatHienThiTaiKhoanLabel();
            }
            catch { }
        }
        // Thêm hàm này vào trong class Form1_9_HeThong_NhatKy
        private void CapNhatHienThiTaiKhoanLabel()
        {
            // Xác định đang xem tất cả hay xem một người cụ thể
            bool laTatCa = string.IsNullOrWhiteSpace(_filterTaiKhoan) || _filterTaiKhoan == Module_HeThong.Tat_Ca;
            string tenHienThi = laTatCa ? Module_TaiKhoan.TenTaiKhoan_RAM : _filterTaiKhoan;
            string tienTo = laTatCa ? "Tài khoản: " : "Đang lọc dữ liệu của: ";
            if (this.IsHandleCreated && !this.IsDisposed)
            {
                this.BeginInvoke(new Action(() =>
                {
                    // Nối 3 mảnh: Tiền tố + Tên + Hậu tố tự động xóa
                    toolStripStatusLabel1.Text = $"{tienTo}{tenHienThi}{_chuoiTuDongXoa}";
                }));
            }
        }
        // ===== Giảm chớp: DoubleBuffered cho container (không đụng Krypton/ComboBox/StatusStrip) =====
        private void EnableDoubleBuffered(Control control)
        {
            typeof(Control).InvokeMember("DoubleBuffered",
                System.Reflection.BindingFlags.SetProperty |
                System.Reflection.BindingFlags.Instance |
                System.Reflection.BindingFlags.NonPublic,
                null, control, new object[] { true });
        }
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            // 1. BẢO VỆ HIỆU SUẤT & CHỐNG CRASH
            if (_isPaging)
            {
                if (keyData == Keys.Escape) this.Close();
                return true;
            }
            // 2. GỌI MODULE PHÍM TẮT DÙNG CHUNG
            bool daXuLyPhimTat = Module_PhimTat.XuLy(
                keyData: keyData,
                actionLamMoi: () => lamMoi_ToolStripMenuItem.PerformClick(),
                actionXuatExcel: () => xuatNhatKy_ToolStripMenuItem.PerformClick(),
                actionXoa: () => xoaToanBoDuLieu_ToolStripMenuItem.PerformClick()
            );
            if (daXuLyPhimTat) return true;
            // BỔ SUNG: KIỂM TRA TRẠNG THÁI FOCUS CỦA CONTROL (ACTIVE CONTROL)
            // Lấy control đang được focus hiện tại
            Control? activeCtrl = this.ActiveControl;
            // Nếu bạn dùng Krypton, ActiveControl đôi khi là KryptonTextBox bọc bên ngoài một TextBox thực sự.
            bool dangNhapLieu = activeCtrl is TextBoxBase ||
                                activeCtrl is ComboBox ||
                                (activeCtrl != null && activeCtrl.GetType().Name.Contains("TextBox"));
            bool dangThaoTacGrid = activeCtrl is DataGridView ||
                                   (activeCtrl != null && activeCtrl.GetType().Name.Contains("DataGridView"));
            // 3. XỬ LÝ PHÍM TẮT ĐẶC THÙ RIÊNG CỦA FORM 10
            switch (keyData)
            {
                // 🔹 Ctrl + T -> Mở Form thống kê tài khoản (Phím này không đụng chạm TextBox nên cứ chạy bình thường)
                case Keys.Control | Keys.T:
                    thongKeTaiKhoanDaTungSuDungToolStripMenuItem.PerformClick();
                    return true;
                // 🔹 Phím Mũi tên Phải hoặc PageDown
                case Keys.Right:
                case Keys.PageDown:
                    // Nếu đang gõ chữ hoặc đang xem Grid -> Nhả phím ra cho Control tự xử lý
                    if (dangNhapLieu || dangThaoTacGrid)
                        return base.ProcessCmdKey(ref msg, keyData);
                    trangTiepTheo_ToolStripMenuItem.PerformClick();
                    return true;
                // 🔹 Phím Mũi tên Trái hoặc PageUp
                case Keys.Left:
                case Keys.PageUp:
                    // Nếu đang gõ chữ hoặc đang xem Grid -> Nhả phím ra cho Control tự xử lý
                    if (dangNhapLieu || dangThaoTacGrid)
                        return base.ProcessCmdKey(ref msg, keyData);
                    trangTroLai_ToolStripMenuItem.PerformClick();
                    return true;
            }
            // 4. TRẢ LẠI CHO WINDOWS
            return base.ProcessCmdKey(ref msg, keyData);
        }
        private void ThietLapKhoangNgayMacDinh()
        {
            // 
            // ⭐ KHOẢNG NGÀY MẶC ĐỊNH
            // Ngày bắt đầu = hôm nay - 1 tháng
            // Ngày kết thúc = hôm nay
            // 
            DateTime ngayHienTai = DateTime.Today;
            kryptonDateTimePicker1_NgayThangNamBatDau.Value =
                ngayHienTai.AddMonths(-1);
            kryptonDateTimePicker1_NgayThangNamKetThuc.Value =
                ngayHienTai;
        }
                        //// Giải mã dữ liệu phục vụ bộ lọc
                        //item.ThoiGian = GiaiMaAnToan(item.ThoiGianRaw);
                        //item.TaiKhoan = GiaiMaAnToan(item.TaiKhoanRaw);
                        //item.TenMay = GiaiMaAnToan(item.TenMayRaw);
                        //// Chuẩn hóa ngày để lọc nhanh
                //// CHỈ COPY THÔ VÀO RAM, TUYỆT ĐỐI KHÔNG GIẢI MÃ Ở ĐÂY!
        private void CaiDatCot()
        {
            var dgv = kryptonDataGridView1;
            if (_daCaiDatCot || dgv == null || dgv.IsDisposed)
                return;
            dgv.SuspendLayout();
            try
            {
                // 1. Áp dụng chuẩn Web Design (Khoảng trắng, Màu sắc, Viền phẳng)
                CauHinhStyleWeb(dgv);
                // 2. Cấu hình DataGridView cơ bản (Chống nhấp nháy, Ẩn header trái...)
                CauHinhGridCoBan(dgv);
                // 3. Xóa và tạo cột (Giữ nguyên FillWeight gốc của bạn)
                dgv.Columns.Clear();
                TaoCot(dgv);
                _daCaiDatCot = true;
            }
            finally
            {
                dgv.ResumeLayout(true);
            }
        }
        // 🌟 Giao diện lưới đồng bộ với Form1_6_HeThong_TrangChu: tiêu đề tím nhạt phẳng, đường kẻ nhạt (xem Module_GiaoDien_1_9_HeThong_NhatKy.StyleLuoi)
        private void CauHinhStyleWeb(DataGridView dgv)
        {
            Module_GiaoDien_1_9_HeThong_NhatKy.StyleLuoi(dgv);
        }
        private void CauHinhGridCoBan(DataGridView dgv)
        {
            dgv.AutoGenerateColumns = false;
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.MultiSelect = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.RowHeadersVisible = false;
            dgv.EnableHeadersVisualStyles = false;
            dgv.ScrollBars = ScrollBars.Both;
            dgv.BorderStyle = BorderStyle.None;
        }
        private void TaoCot(DataGridView dgv)
        {
            if (dgv == null || dgv.IsDisposed) return;
            // 1. TẠO CÁC CỘT
            AddCol(dgv, "ID", "STT", 65);
            AddCol(dgv, "ThoiGian", "Thời gian", 12);
            AddCol(dgv, "TenMay", "Tên máy", 12);
            AddCol(dgv, "IP", "IP Address", 10);
            AddCol(dgv, "ID_CPU", "ID My Computer", 18);
            AddCol(dgv, "TaiKhoan", "Tài khoản", 12);
            AddCol(dgv, "HanhDong", "Hành động", 17, DataGridViewContentAlignment.MiddleLeft);
            AddCol(dgv, "GhiChu", Module_HeThong.TieuDeCot.GhiChu, 24, DataGridViewContentAlignment.MiddleLeft);
            // 2. CỘT PHỤ DÙNG CHO LOGIC / ICON
            var colIcon = new DataGridViewTextBoxColumn { Name = "IconType", HeaderText = "IconType", Visible = false, ReadOnly = true, SortMode = DataGridViewColumnSortMode.NotSortable };
            dgv.Columns.Add(colIcon);
            // 3. CẤU HÌNH KÍCH THƯỚC
            foreach (DataGridViewColumn col in dgv.Columns)
            {
                if (!col.Visible) continue;
                // Không cho DataGridView tự đo nội dung.
                // Tránh AutoSize gây tốn CPU khi có nhiều dòng.
                col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
            // 4. CỘT STT: KÍCH THƯỚC CỐ ĐỊNH
            if (dgv.Columns["ID"] is DataGridViewColumn colID)
            {
                colID.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                colID.Width = 65;
                colID.MinimumWidth = 65;
                colID.Resizable = DataGridViewTriState.False;
            }
            // 5. GIỚI HẠN ĐỘ RỘNG MỘT SỐ CỘT
            DatagridSetWidth(dgv, "ThoiGian", 150, 180);   // đủ hiện trọn ngày giờ
            DatagridSetWidth(dgv, "TenMay", 100, 180);
            DatagridSetWidth(dgv, "IP", 115, 160);
            DatagridSetWidth(dgv, "ID_CPU", 140, 260);
            DatagridSetWidth(dgv, "TaiKhoan", 100, 180);
            DatagridSetWidth(dgv, "HanhDong", 140, 280);
            DatagridSetWidth(dgv, "GhiChu", 180, 400);
        }
        private static void DatagridSetWidth(DataGridView dgv, string columnName, int minimumWidth, int maximumWidth)
        {
            if (dgv.Columns[columnName] is not DataGridViewColumn col)
                return;
            col.MinimumWidth = dgv.LogicalToDeviceUnits(minimumWidth);   // px thiết kế -> px thật (125% / 150%)
            col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            // FillWeight kiểm soát tỷ lệ chiếm không gian.
            col.FillWeight = Math.Max(1, maximumWidth);
        }
        private void AddCol(DataGridView dgv, string name, string header, float fillWeight, DataGridViewContentAlignment align = DataGridViewContentAlignment.MiddleCenter)
        {
            var col = new DataGridViewTextBoxColumn
            {
                Name = name,
                HeaderText = header,
                SortMode = DataGridViewColumnSortMode.NotSortable,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = align },
                FillWeight = fillWeight
            };
            dgv.Columns.Add(col);
        }
                //// 🔥 CHỈ GIẢI MÃ 2 CỘT QUAN TRỌNG ĐỂ PHỤC VỤ CHỨC NĂNG LỌC (Filter)
                //// Thay vì dùng Parallel (dễ đụng chạm), ta có thể dùng vòng lặp thường hoặc Partitioner để kiểm soát số luồng.
                //// Tối ưu nhất là dùng AsParallel().WithDegreeOfParallelism()
                //int maxThreads = Environment.ProcessorCount / 2;
                //if (maxThreads < 1) maxThreads = 1;
                //listRaw.AsParallel().WithDegreeOfParallelism(maxThreads).ForAll(item =>
                //{
                    //// Chỉ giải mã Thời gian và Tài khoản
        /// <summary>
        /// Lấy địa chỉ IPv4 nội bộ (LAN) đang được hệ điều hành sử dụng để định tuyến ra mạng.
        /// Ưu tiên kỹ thuật UDP-socket (chuẩn xác nhất), có fallback sang DNS nếu thất bại.
        /// Kết quả được cache lại sau lần gọi đầu tiên thành công.
        /// </summary>
        private string GetLocalIP()
        {
            // Đọc nhanh nếu đã cache (double-checked locking, tránh race-condition khi đa luồng)
            if (!string.IsNullOrEmpty(_localIP)) return _localIP;
            lock (_localIpLock)
            {
                if (!string.IsNullOrEmpty(_localIP)) return _localIP;
                _localIP = TryGetIPViaSocket()
                           ?? TryGetIPViaDns()
                           ?? "127.0.0.1";
                return _localIP;
            }
        }
        /// <summary>
        /// Cách 1 (ưu tiên): Mở UDP socket "giả" tới một IP ngoài (không gửi gói tin thật,
        /// không cần Internet) để hệ điều hành tự động chọn đúng NIC/IP dùng để định tuyến.
        /// Đây là cách đáng tin cậy nhất, tránh nhầm với IP ảo (VPN, Hyper-V, VMware...).
        /// </summary>
        private string? TryGetIPViaSocket()
        {
            try
            {
                using var socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
                // 8.8.8.8:65530 chỉ dùng để "Connect" ảo (UDP không bắt tay thật),
                // mục đích duy nhất là buộc OS chọn route/interface phù hợp.
                socket.Connect("8.8.8.8", 65530);
                if (socket.LocalEndPoint is IPEndPoint endPoint &&
                    !IPAddress.IsLoopback(endPoint.Address))
                {
                    return endPoint.Address.ToString();
                }
            }
            catch
            {
                // Không có mạng, bị chặn firewall, hoặc môi trường sandbox không cho mở socket.
                // Bỏ qua để rơi xuống phương án dự phòng (fallback).
            }
            return null;
        }
        /// <summary>
        /// Cách 2 (dự phòng): Duyệt danh sách IP từ tên máy qua DNS, loại bỏ các IP không
        /// hợp lệ cho mạng LAN thực (loopback, APIPA 169.254.x.x).
        /// </summary>
        private string? TryGetIPViaDns()
        {
            try
            {
                var host = Dns.GetHostEntry(Dns.GetHostName());
                return host.AddressList
                    .Where(ip => ip.AddressFamily == AddressFamily.InterNetwork)
                    .Where(ip => !IPAddress.IsLoopback(ip))
                    .Select(ip => ip.ToString())
                    .FirstOrDefault(ip => !ip.StartsWith("169.254."));
            }
            catch
            {
                // Không resolve được hostname (hiếm gặp, thường do cấu hình mạng bất thường).
            }
            return null;
        }
        private void KryptonDataGridView1_CellValueNeeded(object? sender, DataGridViewCellValueEventArgs e)
        {
            if (_listCurrentPage == null || e.RowIndex < 0) return;
            if (e.RowIndex >= _listCurrentPage.Count)
            {
                e.Value = ""; // Dòng trống
                return;
            }
            var item = _listCurrentPage[e.RowIndex];
            // Đảm bảo 2 cột lọc được giải mã nếu luồng ngầm chạy chưa kịp tới dòng này
            if (!item.DaGiaiMaBoLoc)
            {
                item.ThoiGian = GiaiMaAnToan(item.ThoiGianRaw);
                item.TaiKhoan = GiaiMaAnToan(item.TaiKhoanRaw);
                item.DaGiaiMaBoLoc = true;
            }
            // Giải mã các cột còn lại để vẽ
            if (!item.DaGiaiMa)
            {
                item.TenMay = GiaiMaAnToan(item.TenMayRaw);
                item.IP = GetLocalIP();
                item.ID_CPU = GiaiMaAnToan(item.ID_CPURaw);
                item.HanhDong = GiaiMaAnToan(item.HanhDongRaw);
                item.GhiChu = GiaiMaAnToan(item.GhiChuRaw);
                string hd = item.HanhDong ?? "";
                if (hd.Contains("Đăng nhập")) item.IconType = 1;
                else if (hd.Contains("Dữ liệu") || hd.Contains("CSDL")) item.IconType = 2;
                else if (hd.Contains("Lưu") || hd.Contains("Thêm") || hd.Contains("Cập nhật")) item.IconType = 3;
                else if (hd.Contains("Xuất")) item.IconType = 4;
                else if (hd.Contains("Trợ giúp")) item.IconType = 5;
                else if (hd.Contains("Xóa")) item.IconType = 6;
                else if (hd.Contains("Cảnh báo") || hd.Contains("Lỗi")) item.IconType = 7;
                else item.IconType = 0;
                item.DaGiaiMa = true;
            }
            switch (e.ColumnIndex)
            {
                case 0: e.Value = item.ID; break;
                case 1: e.Value = item.ThoiGian; break;
                case 2: e.Value = item.TenMay; break;
                case 3: e.Value = item.IP; break;
                case 4: e.Value = item.ID_CPU; break;
                case 5: e.Value = item.TaiKhoan; break;
                case 6: e.Value = item.HanhDong; break;
                case 7: e.Value = item.GhiChu; break;
                case 8: e.Value = item.IconType; break;
            }
        }
        private System.Windows.Forms.ToolTip? _toolTipPhanTrang;
        private void InitToolTips()
        {
            _toolTipPhanTrang?.Dispose();
            var toolTip_PhanTrang = _toolTipPhanTrang = new System.Windows.Forms.ToolTip
            {
                IsBalloon = true,
                ToolTipTitle = "Nhật ký phần mềm",
                ToolTipIcon = ToolTipIcon.Info,
                InitialDelay = 200,
                AutoPopDelay = 1200,
                ReshowDelay = 100,
                ShowAlways = true
            };
            var tips = new Dictionary<System.Windows.Forms.Control, string>
            {
                { kryptonButton_ApDungSoTrang, "Áp dụng số trang hiển thị" },
                { kryptonButton_TroLai, "Quay lại trang trước" },
                { kryptonButton_TiepTheo, "Chuyển sang trang tiếp theo" },
                { kryptonButton1_LocTheoNgayThangNam, "Lọc theo ngày tháng năm" },
                { kryptonButton1_LamMoiBoLoc, "Đặt lại bộ lọc" },
                { comboBox_LocTaiKhoan, "Chọn tài khoản đã từng đăng nhập sử dụng" }
            };
            foreach (var tip in tips)
            {
                if (tip.Key != null)
                    toolTip_PhanTrang.SetToolTip(tip.Key, tip.Value);
            }
        }
        //private int _totalRecords = 0;     // Tổng số dòng dữ liệu trong Database
        private bool _isApplyingPage = false; // Cờ chặn click đúp ở cấp độ form
        private async void kryptonButton_TiepTheo_Click(object? sender, EventArgs e)
        {
            // 1. CHẶN CLICK ĐÚP VÀ KIỂM TRA ĐIỀU KIỆN
            if (_isPaging || _currentPage >= _totalPages) return;
            await ChuyenTrangThucThi(1); // +1 là tiến lên
        }
        private async void kryptonButton_TroLai_Click(object? sender, EventArgs e)
        {
            // 1. CHẶN CLICK ĐÚP VÀ KIỂM TRA ĐIỀU KIỆN
            if (_isPaging || _currentPage <= 1) return;
            await ChuyenTrangThucThi(-1); // -1 là lùi lại
        }
        // Hàm cốt lõi xử lý hiệu ứng UI và Logic khi chuyển trang
        // 2 SỰ KIỆN TỪ MENU CHUỘT PHẢI
        private void trangTiepTheo_ToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            if (kryptonButton_TiepTheo.Enabled) // Đảm bảo nút đang bật thì mới cho click
            {
                kryptonButton_TiepTheo.PerformClick();
            }
        }
        private void trangTroLai_ToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            if (kryptonButton_TroLai.Enabled)
            {
                kryptonButton_TroLai.PerformClick();
            }
        }
        private int _chiSoCotHanhDong = -2; // -2: chưa tra, -1: không có cột
        private int LayChiSoCotHanhDong(DataGridView dgv)
        {
            if (_chiSoCotHanhDong == -2)
            {
                var c = dgv.Columns["HanhDong"];
                _chiSoCotHanhDong = c != null ? c.Index : -1;
            }
            return _chiSoCotHanhDong;
        }
        private void KryptonDataGridView1_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            var dgv = sender as DataGridView;
            if (dgv == null) return;
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && e.ColumnIndex == LayChiSoCotHanhDong(dgv))
            {
                // ⭐ BÍ QUYẾT: CHỈ VẼ NỀN (TỪ CHỐI VẼ BORDER ĐỂ ĐỒNG BỘ 100% TOÀN BẢNG)
                var paintParts = DataGridViewPaintParts.Background | DataGridViewPaintParts.SelectionBackground;
                // Xử lý dòng trống dưới cùng (nếu có)
                if (_listCurrentPage != null && e.RowIndex == _listCurrentPage.Count)
                {
                    e.Paint(e.CellBounds, paintParts);
                    e.Handled = true;
                    return;
                }
                // 1. TÔ NỀN SẠCH SẼ
                e.Paint(e.CellBounds, paintParts);
                // KHÔNG CÒN DRAWLINE TỰ TẠO NỮA, MỌI THỨ SẼ PHẲNG TỰ NHIÊN
                // 2. LOGIC VẼ ICON VÀ TEXT GỐC CỦA BẠN ĐƯỢC BẢO TOÀN
                string hanhDongText = e.Value?.ToString() ?? "";
                // Lấy IconType trực tiếp từ model (đã giải mã khi CellValueNeeded nạp ô Hành động),
                // khỏi tra cột/ô theo tên chuỗi và khỏi kích hoạt CellValueNeeded lần nữa cho mỗi ô vẽ.
                int iconType = 0;
                if (_listCurrentPage != null && e.RowIndex < _listCurrentPage.Count)
                    iconType = _listCurrentPage[e.RowIndex].IconType;
                Module_IconLuoi.Loai iconToDraw = iconType switch
                {
                    1 => Module_IconLuoi.Loai.DangNhap,
                    2 => Module_IconLuoi.Loai.CSDL,
                    3 => Module_IconLuoi.Loai.Luu,
                    4 => Module_IconLuoi.Loai.Xuat,
                    5 => Module_IconLuoi.Loai.TroGiup,
                    6 => Module_IconLuoi.Loai.Xoa,
                    7 => Module_IconLuoi.Loai.CanhBao,
                    _ => Module_IconLuoi.Loai.MacDinh
                };
                int paddingLeft = 6;
                int paddingIconText = 6;
                int xIcon = e.CellBounds.X + paddingLeft;
                int matPhaiIcon = Module_IconLuoi.VeTrongO(e.Graphics!, iconToDraw, e.CellBounds, xIcon, Module_IconLuoi.CoTheoDpi(dgv));
                if (!string.IsNullOrEmpty(hanhDongText))
                {
                    int textStartX = matPhaiIcon + paddingIconText;
                    Rectangle textBounds = new Rectangle(textStartX, e.CellBounds.Y, e.CellBounds.Width - (textStartX - e.CellBounds.X), e.CellBounds.Height);
                    Color textColor = (e.State & DataGridViewElementStates.Selected) == DataGridViewElementStates.Selected
                                      ? e.CellStyle!.SelectionForeColor
                                      : e.CellStyle!.ForeColor;
                    TextFormatFlags flags = TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding;
                    TextRenderer.DrawText(e.Graphics!, hanhDongText, e.CellStyle!.Font, textBounds, textColor, flags);
                }
                e.Handled = true;
            }
        }
        private void LoadComboBoxTaiKhoan()
        {
            comboBox_LocTaiKhoan.Items.Clear();
            comboBox_LocTaiKhoan.Items.Add(Module_HeThong.Tat_Ca);
            _dsTaiKhoanDay = Array.Empty<string>();
            // 🔥 TỐI ƯU 4: Không chọc CSDL nữa, lấy luôn data từ RAM đã giải mã
            if (_listFull != null && _listFull.Count > 0)
            {
                var danhSachDaLoc = _listFull
                    .Select(x => x.TaiKhoan)
                    .Where(tk => !string.IsNullOrWhiteSpace(tk))
                    .Distinct(StringComparer.OrdinalIgnoreCase) // Distinct loại bỏ trùng lặp siêu tốc
                    .OrderBy(x => x)
                    .ToArray();
                _dsTaiKhoanDay = danhSachDaLoc;
                comboBox_LocTaiKhoan.Items.AddRange(danhSachDaLoc);
            }
            if (comboBox_LocTaiKhoan.Items.Count > 0)
            {
                comboBox_LocTaiKhoan.SelectedIndex = 0;
            }
        }
        private void RadioSapXep_CheckedChanged(object? sender, EventArgs e)
        {
            if (!((RadioButton)sender!).Checked) return;
            // 🔥 ANH THÊM DÒNG NÀY VÀO ĐỂ BÁO CHO BỘ NÃO TRUNG TÂM BIẾT NHÉ:
            _sortAsc = radioButton1_TuAZ.Checked;
            CapNhatMauRadioSapXep();
            CapNhatTrangThaiSapXep();
            _ = ThucThiBoLocToanDienAsync(); // chủ đích không chờ: hàm tự bắt lỗi + tự hủy lượt cũ theo _filterVersion
        }
        private async void textBox_SoDongHienThi_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                try
                {
                    await ApDungSoTrang();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi áp dụng số trang: {ex.Message}");
                }
            }
        }
        private async Task HienThiCanhBaoSoTrang()
        {
            Color origBack = textBox_SoDongHienThi.StateCommon.Back.Color1;
            Color origFore = textBox_SoDongHienThi.StateCommon.Content.Color1;
            textBox_SoDongHienThi.StateCommon.Back.Color1 = Color.LightPink;
            textBox_SoDongHienThi.StateCommon.Content.Color1 = Color.DarkRed;
            kryptonButton_ApDungSoTrang.StateCommon.Back.Color1 = Color.LightCoral;
            kryptonButton_ApDungSoTrang.StateCommon.Content.ShortText.Color1 = Color.White;
            await Task.Delay(700);
            textBox_SoDongHienThi.StateCommon.Back.Color1 = origBack;
            textBox_SoDongHienThi.StateCommon.Content.Color1 = origFore;
            kryptonButton_ApDungSoTrang.StateCommon.Back.Color1 = Color.Empty;
            kryptonButton_ApDungSoTrang.StateCommon.Content.ShortText.Color1 = Color.Empty;
            textBox_SoDongHienThi.Text = PAGE_SIZE_DEFAULT.ToString();
        }
        private async Task HienThiThanhCongSoTrang()
        {
            Color origTxtBack = textBox_SoDongHienThi.BackColor;
            Color origTxtFore = textBox_SoDongHienThi.ForeColor;
            Color origBtnBack = kryptonButton_ApDungSoTrang.BackColor;
            Color origBtnFore = kryptonButton_ApDungSoTrang.ForeColor;
            textBox_SoDongHienThi.BackColor = Color.LightGreen;
            textBox_SoDongHienThi.ForeColor = Color.DarkGreen;
            kryptonButton_ApDungSoTrang.BackColor = Color.LightGreen;
            kryptonButton_ApDungSoTrang.ForeColor = Color.DarkGreen;
            await Task.Delay(700);
            textBox_SoDongHienThi.BackColor = origTxtBack;
            textBox_SoDongHienThi.ForeColor = origTxtFore;
            kryptonButton_ApDungSoTrang.BackColor = origBtnBack;
            kryptonButton_ApDungSoTrang.ForeColor = origBtnFore;
        }
        private async void xuatNhatKy_ToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            // 1. Chỉ xuất danh sách đã được lọc (hiển thị trên lưới)
            if (_listFiltered == null || _listFiltered.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu nhật ký để xuất.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using var sfd = new SaveFileDialog
            {
                ClientGuid = Module_HeThong.NhoThuMuc_NhatKy,
                Title = "Chọn nơi lưu file Excel",
                // Filter = "Excel Workbook (*.xlsx)|*.xlsx",
                Filter = "Excel Files (*.xlsx, *.xlsm)|*.xlsx;*.xlsm",
                FileName = $"NhatKyHoatDong_PhanMemThiDua2026_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx",
                AddExtension = true,
                DefaultExt = "xlsx"
            };
            if (sfd.ShowDialog() != DialogResult.OK) return;
            string fullPath = sfd.FileName;
            try
            {
                this.Cursor = Cursors.WaitCursor;
                toolStripStatusLabel2.Text = "Đang xử lý dữ liệu xuất...";
                // Copy list ra để tránh xung đột luồng UI
                var listExport = _listFiltered.ToList();
                string currentIP = GetLocalIP();
                // 2. GIẢI MÃ ĐA LUỒNG BẢO VỆ MÁY YẾU (Khóa 50% CPU)
                await Task.Run(() =>
                {
                    var options = new ParallelOptions { MaxDegreeOfParallelism = Math.Max(1, Environment.ProcessorCount / 2) };
                    Parallel.ForEach(listExport, options, item =>
                    {
                        if (!item.DaGiaiMa)
                        {
                            item.ThoiGian = GiaiMaAnToan(item.ThoiGianRaw);
                            item.TenMay = GiaiMaAnToan(item.TenMayRaw);
                            item.IP = currentIP;
                            item.ID_CPU = GiaiMaAnToan(item.ID_CPURaw);
                            item.TaiKhoan = GiaiMaAnToan(item.TaiKhoanRaw);
                            item.HanhDong = GiaiMaAnToan(item.HanhDongRaw);
                            item.GhiChu = GiaiMaAnToan(item.GhiChuRaw);
                            item.DaGiaiMa = true;
                        }
                    });
                });
                toolStripStatusLabel2.Text = "Đang ghi file Excel...";
                // 3. XUẤT EXCEL SIÊU TỐC VỚI CLOSEDXML (InsertData 1 chạm)
                await Task.Run(() =>
                {
                    using var wb = new XLWorkbook();
                    var ws = wb.Worksheets.Add("Nhật ký phần mềm");
                    // --- Vẽ Header ---
                    ws.Cell(1, 1).Value = "THỐNG KÊ";
                    ws.Range(1, 1, 1, 8).Merge().Style.Font.SetBold().Font.SetFontSize(14).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                    ws.Cell(2, 1).Value = $"NHẬT KÝ HOẠT ĐỘNG PHẦN MỀM THI ĐUA NĂM {Module_HeThong.LayNamHeThong()}";
                    ws.Range(2, 1, 2, 8).Merge().Style.Font.SetBold().Font.SetFontSize(14).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                    // --- Vẽ Tiêu đề cột ---
                    string[] headers = { "ID", "Thời gian", "Tên máy", "IP Address", "ID CPU", "Tài khoản", "Hành động", Module_HeThong.TieuDeCot.GhiChu };
                    for (int i = 0; i < headers.Length; i++)
                    {
                        var cell = ws.Cell(4, i + 1);
                        cell.Value = headers[i];
                        cell.Style.Font.Bold = true;
                        cell.Style.Fill.BackgroundColor = XLColor.LightGray;
                        cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    }
                    // --- ĐỔ DỮ LIỆU 1 CHẠM (Không dùng vòng lặp for) ---
                    var dataToInsert = listExport.Select(x => new object?[] { x.ID, x.ThoiGian, x.TenMay, x.IP, x.ID_CPU, x.TaiKhoan, x.HanhDong, x.GhiChu }).ToList();
                    ws.Cell(5, 1).InsertData(dataToInsert);
                    // --- ĐỊNH DẠNG KHUNG 1 LẦN DUY NHẤT CHO TOÀN BỘ BẢNG ---
                    var tableRange = ws.Range(4, 1, listExport.Count + 4, 8);
                    tableRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    tableRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                    tableRange.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    // Canh trái riêng cho các cột ID, Tài khoản, Hành động, Ghi chú
                    ws.Range(5, 1, listExport.Count + 4, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                    ws.Range(5, 6, listExport.Count + 4, 8).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                    // --- Dòng Tổng cộng ---
                    int tongCongRow = listExport.Count + 5;
                    ws.Cell(tongCongRow, 1).Value = $"Tổng cộng: {listExport.Count} hành động./.";
                    ws.Range(tongCongRow, 1, tongCongRow, 8).Merge().Style.Font.SetBold().Font.SetItalic().Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                    // Căn chỉnh độ rộng cột
                    Module_ExcelAnToan.DatDoRongCot(ws, dataToInsert, 1, headers);   // tính từ RAM, thay AdjustToContents (rất chậm với nhật ký lớn)
                    Module_BanQuyen.DongDauExcel(wb);
                    Module_ExcelAnToan.LuuAnToan(wb, fullPath);
                });
                Module_NhatKy.GhiNhatKy(Module_TaiKhoan.TenTaiKhoan_RAM, "Xuất Excel nhật ký phần mềm",
                    $"{listExport.Count} dòng | Tệp: {Path.GetFileName(fullPath)}");
                Module_XuatNhapDuLieuThiDua.MoVaChonTepTrongExplorer(fullPath);
            }
            catch (Exception ex)
            {
                Module_NhatKy.GhiNhatKy(Module_TaiKhoan.TenTaiKhoan_RAM, "Lỗi xuất Excel nhật ký phần mềm", ex.Message);
                MessageBox.Show($"Lỗi khi xuất tệp Excel: {ex.Message}", Module_HeThong.TieuDe_Loi, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Cursor = Cursors.Default;
                toolStripStatusLabel2.Text = $"Tổng: {_listFiltered.Count:N0} hành động";
                toolStripStatusLabel2.ForeColor = Color.Black;
            }
        }
        private static string GiaiMaAnToan(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return value;
            try
            {
                string result = string.Empty;
                // Swich / If theo tiền tố thực tế hiển thị trên GridView
                if (value.StartsWith(Module_BaoMatAES.PREFIX_STEALTH_V4, StringComparison.Ordinal) ||
                    value.StartsWith(Module_BaoMatAES.PREFIX_NHATKY_V5, StringComparison.Ordinal))
                {
                    // Truyền nguyên chuỗi "AES:v4|..." vào vì GiaiMa_NhatKy tự bóc tách
                    result = Module_BaoMatAES.GiaiMa_NhatKy(value);
                }
                else if (value.StartsWith(Module_BaoMatAES.PREFIX_STEALTH_V2, StringComparison.Ordinal))
                {
                    // Nếu hàm GiaiMa cũ không tự bóc "AES:v2|", ta cắt trước khi truyền
                    string payloadOnly = value.Substring(Module_BaoMatAES.PREFIX_STEALTH_V2.Length);
                    result = Module_BaoMatAES.GiaiMa(payloadOnly);
                }
                else
                {
                    // Dữ liệu thô chưa mã hóa -> Giữ nguyên
                    return value;
                }
                // Nếu giải mã thành công thì trả về kết quả, nếu lỗi trả về chuỗi mã hóa gốc
                return string.IsNullOrEmpty(result) ? value : result;
            }
            catch
            {
                return value;
            }
        }
        // 1. HÀM TỰ ĐỘNG XÓA (Đã sửa lỗi tên cột và chuỗi Tiếng Việt)  
        // Hàm công khai giúp Module bên ngoài nạp text vào thanh trạng thái một cách an toàn
        public void CapNhatVanBanStatusLabel(string vanBan)
        {
            if (toolStripStatusLabel1 != null)
            {
                toolStripStatusLabel1.Text = vanBan;
            }
        }
        // 1. HÀM TỰ ĐỘNG XÓA (Đã tối ưu lại bằng 1 câu lệnh SQLite duy nhất)
        private async Task TuDongXoaNhatKyNeuCanAsync()
        {
            try
            {
                _soDongDaXoaTuDong = 0;
                if (string.IsNullOrWhiteSpace(_csdl3Path) || !File.Exists(_csdl3Path)) return;
                string luaChon = "Không xóa";
                using (var cn = TaoKetNoiNhatKy(_csdl3Path))
                {
                    await cn.OpenAsync();
                    Module_NhatKy.DamBaoBangTuDongXoa(cn);
                    using var cmd = cn.CreateCommand();
                    // Cột thật (Form6_1_CaiDat_TrangChinh ghi) là "Chon_GiaiTri" (DamBaoBangTuDongXoa vừa đổi tên cột cũ có dấu / sai tên về tên này).
                    cmd.CommandText = "SELECT Chon_GiaiTri FROM TuDong_XoaNhatKy WHERE ID = 1 LIMIT 1;";
                    var result = await cmd.ExecuteScalarAsync();
                    if (result != null && result != DBNull.Value) luaChon = result.ToString()!;
                }
                if (luaChon == "Không xóa")
                {
                    await Module_BaoVeDuLieu.KiemTraVaVaccumTheoSoDongAsync(Module_DanduongGPS.DuongDanCSDL3);
                    return;
                }
                int nguong = luaChon switch
                {
                    "1000 dòng xóa tự động" => 1000,
                    "5000 dòng xóa tự động" => 5000,
                    "10000 dòng xóa tự động" => 10000,
                    _ => 0
                };
                if (nguong > 0)
                {
                    // Gọi hàm thực thi SQL trực tiếp, bỏ qua bước đếm dòng
                    int daXoa = await Task.Run(() => ThucHienXoaVaGiuLai(nguong));
                    _soDongDaXoaTuDong = daXoa;
                    if (daXoa > 0)
                    {
                        Debug.WriteLine($"[TuDongXoa] Đã dọn dẹp {daXoa} dòng nhật ký cũ.");
                        Module_NhatKy.GhiNhatKy(Module_TaiKhoan.TenTaiKhoan_RAM, "Tự động xóa nhật ký cũ",
                            $"Đã xóa {daXoa} dòng (giữ lại {nguong} dòng mới nhất)");
                    }
                }
                await Module_BaoVeDuLieu.KiemTraVaVaccumTheoSoDongAsync(Module_DanduongGPS.DuongDanCSDL3);
            }
            catch (Exception ex) { Debug.WriteLine($"[TuDongXoa] Lỗi: {ex.Message}"); }
        }
        // Hàm lõi xử lý xóa gọn gàng bằng SQLite (Lấy đúng tên bảng NhatKyUngDung)
        private int ThucHienXoaVaGiuLai(int soDongMuonGiu)
        {
            try
            {
                using var cn = TaoKetNoiNhatKy(_csdl3Path);
                cn.Open();
                using var tran = cn.BeginTransaction();
                using var cmd = cn.CreateCommand();
                cmd.Transaction = tran;
                // Câu lệnh "Thần thánh": Xóa tất cả, ngoại trừ [soDongMuonGiu] dòng mới nhất
                cmd.CommandText = @"
            DELETE FROM NhatKyUngDung
            WHERE ID NOT IN (
                SELECT ID FROM NhatKyUngDung
                ORDER BY ID DESC
                LIMIT @Nguong
            );";
                cmd.Parameters.AddWithValue("@Nguong", soDongMuonGiu);
                int deleted = cmd.ExecuteNonQuery();
                tran.Commit();
                return deleted;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ThucHienXoaVaGiuLai] Lỗi: {ex.Message}");
                return 0;
            }
        }
        private void thongKeTaiKhoanDaTungSuDungToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            var formCha = Application.OpenForms.OfType<Form1_5_HeThong_KhungChinh>().FirstOrDefault();
            if (formCha == null) return;
            var f = Application.OpenForms.OfType<Form1_8_HeThong_TaiKhoanDaDangKy>().FirstOrDefault();
            if (f == null)
            {
                f = new Form1_8_HeThong_TaiKhoanDaDangKy
                {
                    TopLevel = false,
                    FormBorderStyle = FormBorderStyle.None,
                    Dock = DockStyle.Fill
                };
                var panel = formCha.Controls.Find("PanelContainer", true).FirstOrDefault() as Panel;
                if (panel == null) return;
                panel.Controls.Add(f);
                f.Show();
                f.BringToFront();
            }
            else
            {
                f.BringToFront();
                // 🔥 GỌI HÀM NẠP LẠI DỮ LIỆU KHI FORM ĐÃ TỒN TẠI (Ép forceReload = true)
                // Lưu ý: Cần đổi từ khoá private -> public cho hàm LoadDuLieuTaiKhoanDaSuDungAsync ở Form1_8_HeThong_TaiKhoanDaDangKy
                _ = f.LoadDuLieuTaiKhoanDaSuDungAsync(true);
            }
        }
        private async void xoaToanBoDuLieu_ToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            string dbPath = _csdl3Path;
            if (string.IsNullOrWhiteSpace(dbPath) || !File.Exists(dbPath))
            {
                MessageBox.Show("Không tìm thấy csdl3.db!", Module_HeThong.TieuDe_Loi, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            using (Form1_4_HeThong_XacMinhAdmin frm = Form1_4_HeThong_XacMinhAdmin.Lay())
            {
                frm.TopMost = true;
                frm.StartPosition = FormStartPosition.CenterScreen;
                if (frm.ShowDialog() != DialogResult.OK) return;
            }
            // ⭐ SỬA Ở ĐÂY: Dọn dẹp List thay vì DataTable
            if (_listFull != null)
            {
                _listFull.Clear();
                _listFiltered?.Clear();
                _listCurrentPage?.Clear();
                kryptonDataGridView1.RowCount = 0;
                kryptonDataGridView1.Refresh();
            }
            int soDongDaXoa = 0;
            toolStripStatusLabel2.Text = "Đang xóa dữ liệu...";
            toolStripStatusLabel2.ForeColor = Color.Orange;
            this.Cursor = Cursors.WaitCursor;
            try
            {
                await Task.Run(() =>
                {
                    using (var conn = TaoKetNoiNhatKy(dbPath))
                    {
                        conn.Open();
                        using (var cmd = conn.CreateCommand())
                        {
                            cmd.CommandText = "PRAGMA foreign_keys = OFF;";
                            cmd.ExecuteNonQuery();
                        }
                        using (var tran = conn.BeginTransaction())
                        using (var cmd = conn.CreateCommand())
                        {
                            cmd.Transaction = tran;
                            cmd.CommandText = "DELETE FROM NhatKyUngDung;";
                            soDongDaXoa = cmd.ExecuteNonQuery();
                            cmd.CommandText = "DELETE FROM sqlite_sequence WHERE name='NhatKyUngDung';";
                            cmd.ExecuteNonQuery();
                            tran.Commit();
                        }
                        using (var cmd = conn.CreateCommand())
                        {
                            cmd.CommandText = "VACUUM;";
                            cmd.ExecuteNonQuery();
                        }
                    }
                });
                Module_NhatKy.GhiNhatKy(
                    Module_TaiKhoan.TenTaiKhoan_RAM,
                    $"Xóa toàn bộ nhật ký hệ thống chứa ({soDongDaXoa} hành động)",
                    DateTime.Now.ToString(Module_HeThong.DinhDang_NgayGio)
                );
                MessageBox.Show($"Đã xóa {soDongDaXoa} dòng dữ liệu.", "Hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Information);
                // Gọi lại tải dữ liệu
                await ReloadDuLieuAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi xóa dữ liệu:\n{ex.Message}", Module_HeThong.TieuDe_Loi, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Cursor = Cursors.Default;
                toolStripStatusLabel2.ForeColor = Color.Black;
            }
        }
        private void CauHinhCangDeuStatusStrip()
        {
            if (IsDisposed || !IsHandleCreated || statusStrip1 == null)
                return;
            if (InvokeRequired)
            {
                BeginInvoke(CauHinhCangDeuStatusStrip);
                return;
            }
            try
            {
                statusStrip1.SuspendLayout();
                statusStrip1.LayoutStyle = ToolStripLayoutStyle.HorizontalStackWithOverflow;
                statusStrip1.GripStyle = ToolStripGripStyle.Hidden;
                if (toolStripStatusLabel1 != null)
                {
                    toolStripStatusLabel1.Spring = true;
                    toolStripStatusLabel1.TextAlign = ContentAlignment.MiddleLeft;
                    toolStripStatusLabel1.BorderSides = ToolStripStatusLabelBorderSides.None;
                    toolStripStatusLabel1.Margin = new Padding(5, 3, 0, 2);
                }
                if (toolStripStatusLabel4 != null)
                {
                    toolStripStatusLabel4.Spring = false;
                    toolStripStatusLabel4.TextAlign = ContentAlignment.MiddleCenter;
                    toolStripStatusLabel4.BorderSides = ToolStripStatusLabelBorderSides.None;
                    toolStripStatusLabel4.Margin = new Padding(0, 3, 10, 2);
                }
                if (toolStripStatusLabel2 != null)
                {
                    toolStripStatusLabel2.Spring = false;
                    toolStripStatusLabel2.TextAlign = ContentAlignment.MiddleCenter;
                    toolStripStatusLabel2.BorderSides = ToolStripStatusLabelBorderSides.None;
                    toolStripStatusLabel2.Margin = new Padding(10, 3, 0, 2);
                }
                if (toolStripStatusLabel3 != null)
                {
                    toolStripStatusLabel3.Spring = true;
                    toolStripStatusLabel3.TextAlign = ContentAlignment.MiddleRight;
                    toolStripStatusLabel3.BorderSides = ToolStripStatusLabelBorderSides.None;
                    toolStripStatusLabel3.Margin = new Padding(0, 3, 5, 2);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[CauHinhStatusStrip] {ex.Message}");
            }
            finally
            {
                statusStrip1.ResumeLayout(true);
            }
        }
        private void CapNhatMauRadioSapXep()
        {
            Module_GiaoDien_1_9_HeThong_NhatKy.CapNhatRadio(radioButton1_TuAZ);
            Module_GiaoDien_1_9_HeThong_NhatKy.CapNhatRadio(radioButton1_TuZA);
        }
        private void CapNhatTrangThaiSapXep()
        {
            if (toolStripStatusLabel3 == null || statusStrip1 == null) return;
            toolStripStatusLabel3.Visible = true;
            toolStripStatusLabel3.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripStatusLabel3.Spring = true;
            if (statusStrip1.LayoutStyle != ToolStripLayoutStyle.HorizontalStackWithOverflow)
                statusStrip1.LayoutStyle = ToolStripLayoutStyle.HorizontalStackWithOverflow;
            toolStripStatusLabel3.Text = radioButton1_TuAZ.Checked
                ? "             Sắp xếp: Cũ nhất trước (A → Z)"
                : radioButton1_TuZA.Checked
                    ? "             Sắp xếp: Mới nhất trước (Z → A)"
                    : "             Sắp xếp: Chưa rõ";
            if (toolStripStatusLabel3.Font != _fontStatus)
                toolStripStatusLabel3.Font = _fontStatus;
            toolStripStatusLabel3.TextAlign = ContentAlignment.MiddleRight;
            statusStrip1.PerformLayout();
        }
        private void thongTinNguoiDung_toolstrip_Click(object? sender, EventArgs e)
        {
            try
            {
                var frm = Form1_7_HeThong_ThongTinNguoiDung.GetInstance();
                // 🛡️ Handle chưa tạo
                if (!frm.IsHandleCreated)
                {
                    frm.CreateControl();
                }
                // 🚀 Nếu đang minimize -> khôi phục
                if (frm.WindowState == FormWindowState.Minimized)
                {
                    frm.WindowState = FormWindowState.Normal;
                }
                // 🚀 Nếu đang ẩn -> hiện lại
                if (!frm.Visible)
                {
                    frm.Show();
                }
                // 🌟 Đưa lên trước
                frm.BringToFront();
                frm.Activate();
                frm.Focus();
            }
            catch (ObjectDisposedException)
            {
                try
                {
                    var frm = Form1_7_HeThong_ThongTinNguoiDung.GetInstance();
                    frm.Show();
                    frm.Activate();
                }
                catch { }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ThongTinNguoiDung] {ex}");
            }
        }
        private void kryptonButton1_LocTheoNgayThangNam_Click(object? sender, EventArgs e)
        {
            DateTime tuNgay = kryptonDateTimePicker1_NgayThangNamBatDau.Value.Date;
            DateTime denNgay = kryptonDateTimePicker1_NgayThangNamKetThuc.Value.Date;
            if (tuNgay > denNgay)
            {
                MessageBox.Show("Ngày bắt đầu không được lớn hơn ngày kết thúc!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            _filterTuNgay = tuNgay;
            _filterDenNgay = denNgay;
            // Chỉ cần gọi đầu não trung tâm, nó sẽ tự xử lý luồng phụ và cập nhật UI mượt mà
            _ = ThucThiBoLocToanDienAsync(); // chủ đích không chờ: hàm tự bắt lỗi + tự hủy lượt cũ theo _filterVersion
        }
        private void comboBox_LocTaiKhoan_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_dangNapComboBox) return;
            if (!_daKhoiTaoHoanTat) return;
            if (_dangLocDuLieu) return;
            string taiKhoanMoi = comboBox_LocTaiKhoan.SelectedItem?.ToString() ?? Module_HeThong.Tat_Ca;
            if (string.Equals(_filterTaiKhoan, taiKhoanMoi, StringComparison.OrdinalIgnoreCase)) return;
            _filterTaiKhoan = taiKhoanMoi;
            _currentPage = 1;
            CapNhatHienThiTaiKhoanLabel();
            _ = ThucThiBoLocToanDienAsync(); // chủ đích không chờ: hàm tự bắt lỗi + tự hủy lượt cũ theo _filterVersion
        }
        private void comboBox1_MayTinh_SelectedIndexChanged(object? sender, EventArgs e)
        {
            // 🛡️ Không xử lý trong lúc chương trình tự nạp ComboBox
            if (_dangNapComboBox) return;
            // 🛡️ Không xử lý khi Form chưa khởi tạo xong
            if (!_daKhoiTaoHoanTat) return;
            // 🛡️ Không cho re-entry
            if (_dangLocDuLieu) return;
            string mayTinhMoi = comboBox1_MayTinh.SelectedItem?.ToString() ?? Module_HeThong.Tat_Ca;
            // Không thay đổi thực sự -> bỏ qua
            if (string.Equals(_filterMayTinh, mayTinhMoi, StringComparison.OrdinalIgnoreCase)) return;
            _filterMayTinh = mayTinhMoi;
            _currentPage = 1;
            bool laTatCa = _filterMayTinh == Module_HeThong.Tat_Ca;
            toolStripStatusLabel3.Text = laTatCa ? "Sắp xếp: " + (_sortAsc ? "Cũ nhất trước (A → Z)" : "Mới nhất trước (Z → A)") : $"Đang lọc máy tính: {_filterMayTinh}";
            _ = ThucThiBoLocToanDienAsync(); // chủ đích không chờ: hàm tự bắt lỗi + tự hủy lượt cũ theo _filterVersion
        }
        private void LoadComboBoxMayTinh()
        {
            if (comboBox1_MayTinh == null ||
                comboBox1_MayTinh.IsDisposed)
                return;
            if (_dangNapComboBox)
                return;
            _dangNapComboBox = true;
            try
            {
                comboBox1_MayTinh.SelectedIndexChanged -=
                    comboBox1_MayTinh_SelectedIndexChanged;
                comboBox1_MayTinh.BeginUpdate();
                comboBox1_MayTinh.Items.Clear();
                _dsMayTinhDay = Array.Empty<string>();
                // Luôn có Module_HeThong.Tat_Ca
                comboBox1_MayTinh.Items.Add(Module_HeThong.Tat_Ca);
                if (_listFull != null && _listFull.Count > 0)
                {
                    var danhSachMay = _listFull
                        .Select(x => x.TenMay)
                        .Where(x => !string.IsNullOrWhiteSpace(x))
                        .Select(x => x.Trim())
                        .Distinct(StringComparer.OrdinalIgnoreCase)
                        .OrderBy(x => x, StringComparer.OrdinalIgnoreCase)
                        .ToList();
                    Debug.WriteLine(
                        $"[Form1_9_HeThong_NhatKy] _listFull = {_listFull.Count:N0} dòng");
                    Debug.WriteLine(
                        $"[Form1_9_HeThong_NhatKy] Tên máy tìm được = {danhSachMay.Count:N0}");
                    foreach (var may in danhSachMay)
                    {
                        Debug.WriteLine(
                            $"[Form1_9_HeThong_NhatKy] Máy: [{may}]");
                    }
                    _dsMayTinhDay = danhSachMay.ToArray();
                    if (danhSachMay.Count > 0)
                    {
                        comboBox1_MayTinh.Items.AddRange(
                            danhSachMay.Cast<object>().ToArray());
                    }
                }
                else
                {
                    Debug.WriteLine(
                        "[Form1_9_HeThong_NhatKy] _listFull đang rỗng khi LoadComboBoxMayTinh()");
                }
                comboBox1_MayTinh.SelectedIndex = 0;
                _filterMayTinh = Module_HeThong.Tat_Ca;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(
                    $"[LoadComboBoxMayTinh] {ex}");
            }
            finally
            {
                comboBox1_MayTinh.EndUpdate();
                comboBox1_MayTinh.SelectedIndexChanged +=
                    comboBox1_MayTinh_SelectedIndexChanged;
                _dangNapComboBox = false;
            }
        }
        private async void pictureBox1_Click(object? sender, EventArgs e)
        {
            // Gọi hàm giới thiệu từ Module_NhatKy
            Module_NhatKy.HienThiHuongDanFormNhatKy(this);
        }
        private int _filterVersion = 0;
        private void CapNhatTrangThaiNutPhanTrang()
        {
            if (IsDisposed || !IsHandleCreated) return;
            kryptonButton_TroLai.Enabled = !_isPaging && _currentPage > 1;
            kryptonButton_TiepTheo.Enabled = !_isPaging && _currentPage < _totalPages;
        }
        private void CapNhatPhanTrang()
        {
            _totalPages = (_listFiltered == null || _listFiltered.Count == 0)
                ? 1
                : Math.Max(1, (int)Math.Ceiling(_listFiltered.Count / (double)_pageSize));
            _currentPage = Math.Clamp(_currentPage, 1, _totalPages);
        }
        // Điểm duy nhất vẽ lại 1 trang + đồng bộ nút. Mọi luồng đều đi qua đây.
        private Task LoadPageAsync()
        {
            if (IsDisposed) return Task.CompletedTask;
            CapNhatPhanTrang(); // luôn tính lại tổng trang, tránh _currentPage lệch
            if (_listFiltered == null || _listFiltered.Count == 0)
            {
                _listCurrentPage = new List<NhatKyModel>();
                kryptonDataGridView1.RowCount = 0;
                label_Trang.Text = "Trang 0/0";
                toolStripStatusLabel2.Text = "Trang 0/0";
                toolStripStatusLabel4.Text = "Không tìm thấy dữ liệu phù hợp";
                CapNhatTrangThaiNutPhanTrang();
                return Task.CompletedTask;
            }
            int start = Math.Max(0, (_currentPage - 1) * _pageSize);
            int count = Math.Max(0, Math.Min(_pageSize, _listFiltered.Count - start));
            _listCurrentPage = _listFiltered.GetRange(start, count);
            kryptonDataGridView1.RowCount = _listCurrentPage.Count + 1; // +1 dòng trống cuối như thiết kế cũ
            kryptonDataGridView1.Invalidate();
            label_Trang.Text = $"Trang {_currentPage}/{_totalPages}";
            toolStripStatusLabel2.Text = $"Trang {_currentPage}/{_totalPages}";
            toolStripStatusLabel4.Text = $"             Tổng: {_listFiltered.Count:N0} hành động";
            CapNhatTrangThaiNutPhanTrang();
            return Task.CompletedTask;
        }
        private async Task ChuyenTrangThucThi(int step)
        {
            if (_isPaging) return;
            string textTiep = kryptonButton_TiepTheo.Values.Text;
            string textLui = kryptonButton_TroLai.Values.Text;
            try
            {
                _isPaging = true;
                kryptonButton_TiepTheo.Enabled = false;
                kryptonButton_TroLai.Enabled = false;
                kryptonButton_ApDungSoTrang.Enabled = false;
                toolStripStatusLabel2.Text = "Đang chuyển trang...";
                toolStripStatusLabel2.ForeColor = Color.Blue;
                if (step > 0) kryptonButton_TiepTheo.Values.Text = "...";
                else kryptonButton_TroLai.Values.Text = "...";
                await Task.Delay(100); // nhịp UX
                if (IsDisposed) return;
                _currentPage = Math.Clamp(_currentPage + step, 1, _totalPages); // chỉ cộng 1 lần
                await LoadPageAsync();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ChuyenTrang] {ex}");
                MessageBox.Show($"Lỗi khi chuyển trang: {ex.Message}", "Lỗi hệ thống",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isPaging = false; // hạ cờ TRƯỚC khi sync nút
                if (!IsDisposed)
                {
                    kryptonButton_TiepTheo.Values.Text = textTiep;
                    kryptonButton_TroLai.Values.Text = textLui;
                    kryptonButton_ApDungSoTrang.Enabled = true;
                    toolStripStatusLabel2.ForeColor = Color.Black;
                    CapNhatTrangThaiNutPhanTrang();
                }
            }
        }
        private async Task ApDungSoTrang()
        {
            if (_isApplyingPage || _isPaging) return; // cờ nằm TRONG hàm, nên Enter và nút đều được chặn
            _isApplyingPage = true;
            try
            {
                if (!int.TryParse(textBox_SoDongHienThi.Text.Trim(), out int size)
                    || size < PAGE_SIZE_MIN || size > PAGE_SIZE_MAX)
                {
                    await HienThiCanhBaoSoTrang();
                    size = PAGE_SIZE_DEFAULT;
                    textBox_SoDongHienThi.Text = size.ToString();
                }
                _pageSize = size;
                _currentPage = 1;
                await LoadPageAsync();
                await HienThiThanhCongSoTrang();
            }
            finally
            {
                _isApplyingPage = false;
            }
        }
        private async void kryptonButton_ApDungSoTrang_Click(object? sender, EventArgs e)
        {
            if (_isApplyingPage || _isPaging) return;
            string textBanDau = kryptonButton_ApDungSoTrang.Values.Text;
            Image? anhBanDau = kryptonButton_ApDungSoTrang.Values.Image;
            try
            {
                kryptonButton_ApDungSoTrang.Enabled = false;
                kryptonButton_ApDungSoTrang.Values.Text = "Đang tải...";
                kryptonButton_ApDungSoTrang.Values.Image = null;
                await ApDungSoTrang();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải trang: " + ex.Message, Module_HeThong.TieuDe_Loi,
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (!IsDisposed)
                {
                    kryptonButton_ApDungSoTrang.Values.Text = textBanDau;
                    kryptonButton_ApDungSoTrang.Values.Image = anhBanDau;
                    kryptonButton_ApDungSoTrang.Enabled = true;
                }
            }
        }
        // imLang = true: lọc lại âm thầm (có dòng nhật ký mới) - giữ nguyên trang đang xem, không đổi con trỏ / thanh trạng thái / hiệu ứng
        private async Task ThucThiBoLocToanDienAsync(bool imLang = false)
        {
            if (IsDisposed || !IsHandleCreated) return;
            int version = Interlocked.Increment(ref _filterVersion);
            // Chụp snapshot + tham số trên UI thread
            var snapshot = _listFull.ToList();
            string tk = _filterTaiKhoan;
            string mt = _filterMayTinh;
            bool asc = _sortAsc;
            DateTime? tuNgay = _filterTuNgay;
            DateTime? denNgay = _filterDenNgay;
            bool locTK = !string.IsNullOrWhiteSpace(tk) &&
                         !string.Equals(tk, Module_HeThong.Tat_Ca, StringComparison.OrdinalIgnoreCase);
            bool locMT = !string.IsNullOrWhiteSpace(mt) &&
                         !string.Equals(mt, Module_HeThong.Tat_Ca, StringComparison.OrdinalIgnoreCase);
            bool coLoc = locTK || locMT || tuNgay.HasValue || denNgay.HasValue;
            try
            {
                if (!imLang)
                {
                    Cursor = Cursors.WaitCursor;
                    kryptonButton_TroLai.Enabled = false;   // khóa nút trong lúc lọc
                    kryptonButton_TiepTheo.Enabled = false;
                    toolStripStatusLabel2.Text = "Đang xử lý dữ liệu...";
                    toolStripStatusLabel2.ForeColor = Color.Blue;
                }
                HashSet<string>? conTK = null, conMT = null;   // BỘ LỌC KÉP: giá trị còn lại của 2 combo
                var ketQua = await Task.Run(() =>
                {
                    if (!coLoc)
                        return asc ? snapshot.OrderBy(x => x.ID).ToList() : snapshot.OrderByDescending(x => x.ID).ToList();
                    GiaiMaNenSongSong(snapshot);        // chỉ giải mã khi thật sự cần lọc (đa số lần mở form không cần)
                    var tkCon = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                    var mtCon = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                    var tam = new List<NhatKyModel>(snapshot.Count);
                    bool locNgay = tuNgay.HasValue || denNgay.HasValue;
                    foreach (var x in snapshot)
                    {
                        if (locNgay)
                        {
                            if (!x.ThoiGianParsed.HasValue) continue;
                            var d = x.ThoiGianParsed.Value;
                            if (tuNgay.HasValue && d < tuNgay.Value.Date) continue;
                            if (denNgay.HasValue && d > denNgay.Value.Date) continue;
                        }
                        string tenMay = x.TenMay?.Trim() ?? "";
                        bool okTK = !locTK || string.Equals(x.TaiKhoan, tk, StringComparison.OrdinalIgnoreCase);
                        // Tên máy so khớp sau khi Trim (combo liệt kê tên đã Trim nên bản cũ lọc ra rỗng nếu CSDL còn khoảng trắng thừa)
                        bool okMT = !locMT || string.Equals(tenMay, mt, StringComparison.OrdinalIgnoreCase);
                        if (okMT && !string.IsNullOrWhiteSpace(x.TaiKhoan)) tkCon.Add(x.TaiKhoan);
                        if (okTK && tenMay.Length > 0) mtCon.Add(tenMay);
                        if (okTK && okMT) tam.Add(x);
                    }
                    conTK = tkCon; conMT = mtCon;
                    return asc ? tam.OrderBy(x => x.ID).ToList() : tam.OrderByDescending(x => x.ID).ToList();
                });
                // Có lần lọc mới hơn đã được kích hoạt -> bỏ kết quả cũ
                if (version != Volatile.Read(ref _filterVersion) || IsDisposed) return;
                CapNhatComboBoLocKep(conTK, conMT);
                _listFiltered = ketQua;
                if (!imLang)
                {
                    _currentPage = 1;
                    kryptonDataGridView1.RowCount = 0;
                }
                await LoadPageAsync(); // tự tính lại tổng trang và sync nút
                if (!imLang)
                    _ = HieuUngKetQuaLoc(ketQua.Count, version); // không giữ khóa 900ms
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[Lỗi bộ lọc] {ex}");
                if (!IsDisposed && !imLang)
                {
                    toolStripStatusLabel2.Text = "Lỗi khi lọc dữ liệu!";
                    toolStripStatusLabel2.ForeColor = Color.Red;
                }
            }
            finally
            {
                // Chỉ lần lọc mới nhất mới dọn dẹp trạng thái
                if (!imLang && version == Volatile.Read(ref _filterVersion) && !IsDisposed)
                {
                    Cursor = Cursors.Default;
                    CapNhatTrangThaiNutPhanTrang();
                }
            }
        }
        private string[] _dsTaiKhoanDay = Array.Empty<string>(), _dsMayTinhDay = Array.Empty<string>();
        /// <summary>
        /// Combo Tài khoản chỉ còn tài khoản có nhật ký trên máy + khoảng ngày đang chọn, combo Máy tính chỉ còn máy mà tài khoản
        /// đang chọn đã dùng (null = không lọc gì => trả lại danh sách đầy đủ). Giữ giá trị đang chọn, không bắn lọc lại.
        /// </summary>
        private void CapNhatComboBoLocKep(HashSet<string>? conTK, HashSet<string>? conMT)
        {
            if (IsDisposed) return;
            bool cu = _dangNapComboBox;
            _dangNapComboBox = true;
            try
            {
                if (comboBox_LocTaiKhoan.Items.Count > 0)
                    Module_BoLocKhenThuong.NapLaiCombo(comboBox_LocTaiKhoan,
                        conTK == null ? _dsTaiKhoanDay : Module_BoLocKhenThuong.SapABC(conTK), Module_HeThong.Tat_Ca);
                if (comboBox1_MayTinh.Items.Count > 0)
                    Module_BoLocKhenThuong.NapLaiCombo(comboBox1_MayTinh,
                        conMT == null ? _dsMayTinhDay : Module_BoLocKhenThuong.SapABC(conMT), Module_HeThong.Tat_Ca);
            }
            catch (Exception ex) { Debug.WriteLine("[Form1_9_HeThong_NhatKy.BoLocKep] " + ex.Message); }
            finally { _dangNapComboBox = cu; }
        }
        private async Task HieuUngKetQuaLoc(int soDongPhuHop, int version)
        {
            if (IsDisposed) return;
            bool coDuLieu = soDongPhuHop > 0;
            Color mau = coDuLieu ? Color.FromArgb(0, 140, 60) : Color.OrangeRed;
            toolStripStatusLabel2.Text = coDuLieu
                ? $"Đã lọc xong: {soDongPhuHop:N0} dòng phù hợp"
                : "⚠ Không có dòng nào phù hợp với bộ lọc";
            toolStripStatusLabel2.ForeColor = mau;
            toolStripStatusLabel4.ForeColor = mau;
            await Task.Delay(900);
            // Có lần lọc khác chen vào -> để lần đó tự phục hồi
            if (IsDisposed || version != Volatile.Read(ref _filterVersion)) return;
            toolStripStatusLabel2.Text = $"Trang {_currentPage}/{_totalPages}";
            toolStripStatusLabel2.ForeColor = Color.Black; // màu cố định, không "nhớ" màu cũ
            toolStripStatusLabel4.ForeColor = Color.Black;
        }
        //private static void GiaiMaChoBoLoc(NhatKyModel item) => GiaiMaChoBoLoc(item, null);
        // memo: cùng một chuỗi mã hóa (Tên máy / ID máy trong cùng một đợt ghi) chỉ giải mã 1 lần
        private static string GiaiMaCoNho(string raw, ConcurrentDictionary<string, string>? memo)
        {
            if (memo == null || string.IsNullOrEmpty(raw)) return GiaiMaAnToan(raw);
            return memo.GetOrAdd(raw, static r => GiaiMaAnToan(r));
        }
        private static void GiaiMaChoBoLoc(NhatKyModel item, ConcurrentDictionary<string, string>? memo)
        {
            if (item.DaGiaiMaBoLoc) return;
            item.ThoiGian = GiaiMaCoNho(item.ThoiGianRaw, memo);
            item.TaiKhoan = GiaiMaCoNho(item.TaiKhoanRaw, memo);
            item.TenMay = GiaiMaCoNho(item.TenMayRaw, memo);
            string? tg = item.ThoiGian?.Trim();
            if (DateTime.TryParseExact(tg, _cacDinhDangNgay,
                    System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None, out DateTime dt))
                item.ThoiGianParsed = dt.Date;
            else if (DateTime.TryParse(tg, out DateTime dt2))
                item.ThoiGianParsed = dt2.Date;
            item.DaGiaiMaBoLoc = true;
        }
        // Giải mã 3 cột phục vụ lọc cho cả danh sách (song song, bỏ qua dòng đã giải mã). Chỉ gọi ở luồng nền.
        private static void GiaiMaNenSongSong(List<NhatKyModel> ds, Func<bool>? huy = null)
        {
            if (ds == null || ds.Count == 0) return;
            var memo = new ConcurrentDictionary<string, string>(StringComparer.Ordinal);
            // Máy yếu / ít nhân: chỉ dùng tối đa một nửa số nhân để UI và các tiến trình khác vẫn mượt
            var po = new ParallelOptions { MaxDegreeOfParallelism = Math.Max(1, Environment.ProcessorCount / 2) };
            // Chia lô 512 dòng: dừng được ngay giữa chừng khi form đóng / có đợt nạp mới hơn (không giải mã nốt vô ích)
            Parallel.ForEach(Partitioner.Create(0, ds.Count, 512), po, (khoang, trangThai) =>
            {
                if (huy != null && huy()) { trangThai.Stop(); return; }
                for (int i = khoang.Item1; i < khoang.Item2; i++)
                    GiaiMaChoBoLoc(ds[i], memo);
            });
        }
        // Chạy ở luồng nền: đọc THÔ (không giải mã). Cột nào cần hiển thị sẽ giải mã theo trang (CellValueNeeded).
        private List<NhatKyModel> TaiVaGiaiMaNhatKy()
        {
            try
            {
                return Module_NhatKy.DocNhatKyTho(0);
            }
            catch (SqliteException)
            {
                KiemTraVaTaoBangNhatKyAsync(_csdl3Path).GetAwaiter().GetResult();
                return Module_NhatKy.DocNhatKyTho(0);
            }
        }
        public async Task ReloadDuLieuAsync()
        {
            if (IsDisposed || !IsHandleCreated) return;
            // Gọi từ luồng khác -> chuyển về UI thread (không chờ kết quả)
            if (InvokeRequired)
            {
                BeginInvoke(new Action(() => _ = ReloadDuLieuAsync()));
                return;
            }
            // Đang reload -> đánh dấu cần chạy lại 1 lần nữa, KHÔNG làm mất yêu cầu
            if (Interlocked.Exchange(ref _reloadDangChay, 1) == 1)
            {
                _reloadChoXuLy = true;
                return;
            }
            try
            {
                do
                {
                    _reloadChoXuLy = false;
                    await ThucHienReloadMotLanAsync();
                }
                while (_reloadChoXuLy && !IsDisposed);
            }
            finally
            {
                Interlocked.Exchange(ref _reloadDangChay, 0);
                if (!IsDisposed)
                {
                    Cursor = Cursors.Default;
                    CapNhatTrangThaiNutPhanTrang();
                }
            }
        }
        private async Task ThucHienReloadMotLanAsync()
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                toolStripStatusLabel2.Text = "Đang tải dữ liệu nhật ký...";
                toolStripStatusLabel2.ForeColor = Color.Blue;
                // Đọc thô ở luồng nền (bản cũ: bảo trì CSDL + giải mã mọi ô ngay trong lúc người dùng chờ)
                var duLieuMoi = await Task.Run(() => TaiVaGiaiMaNhatKy());
                if (IsDisposed) return;
                AplyDuLieuTho(duLieuMoi);
                _daKhoiTaoHoanTat = true;
                toolStripStatusLabel2.ForeColor = Color.Black;
                Module_NhatKy.DocVaNapStatusLabelNhatKy();
                BaoTriNenMotLan();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ReloadDuLieuAsync] {ex}");
                if (!IsDisposed)
                    MessageBox.Show($"Lỗi load dữ liệu nhật ký:\n{ex.Message}", "Lỗi hệ thống",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        // Một chỗ duy nhất reset trạng thái bộ lọc + UI. Dùng cờ _dangNapComboBox
        // để các handler bỏ qua, không cần gỡ/gắn event thủ công nữa.
        private void DatLaiBoLocVeMacDinh()
        {
            bool cu = _dangNapComboBox;
            _dangNapComboBox = true;
            try
            {
                _filterTuNgay = null;
                _filterDenNgay = null;
                _filterTaiKhoan = Module_HeThong.Tat_Ca;
                _filterMayTinh = Module_HeThong.Tat_Ca;
                _sortAsc = false; // Z → A: mới nhất trước
                if (comboBox_LocTaiKhoan.Items.Count > 0) comboBox_LocTaiKhoan.SelectedIndex = 0;
                if (comboBox1_MayTinh.Items.Count > 0) comboBox1_MayTinh.SelectedIndex = 0;
                radioButton1_TuAZ.Checked = false;
                radioButton1_TuZA.Checked = true;
                ThietLapKhoangNgayMacDinh();
            }
            finally
            {
                _dangNapComboBox = cu;
            }
            CapNhatMauRadioSapXep();
            CapNhatTrangThaiSapXep();
            CapNhatHienThiTaiKhoanLabel();
        }
        private async void lamMoi_ToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            try
            {
                // Reload tự reset bộ lọc, tự chống chạy chồng
                await ReloadDuLieuAsync();
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Lỗi làm mới: " + ex.Message);
                if (!IsDisposed)
                {
                    toolStripStatusLabel2.Text = "Lỗi khi làm mới dữ liệu!";
                    toolStripStatusLabel2.ForeColor = Color.Red;
                }
            }
        }
        private async void kryptonButton1_LamMoiBoLoc_Click(object? sender, EventArgs e)
        {
            if (_dangLamMoiBoLoc || Volatile.Read(ref _reloadDangChay) == 1) return;
            _dangLamMoiBoLoc = true;
            try
            {
                kryptonButton1_LamMoiBoLoc.Enabled = false;
                DatLaiBoLocVeMacDinh();
                await ThucThiBoLocToanDienAsync();
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Lỗi làm mới bộ lọc: " + ex.Message);
                MessageBox.Show($"Lỗi khi đặt lại bộ lọc: {ex.Message}", Module_HeThong.TieuDe_Loi,
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (!IsDisposed) kryptonButton1_LamMoiBoLoc.Enabled = true;
                _dangLamMoiBoLoc = false;
            }
        }
        public class NhatKyModel
        {
            public long ID { get; set; }
            public string ThoiGianRaw { get; set; } = null!;
            public string TenMayRaw { get; set; } = null!;
            public string ID_CPURaw { get; set; } = null!;
            public string TaiKhoanRaw { get; set; } = null!;
            public string HanhDongRaw { get; set; } = null!;
            public string GhiChuRaw { get; set; } = null!;
            public string ThoiGian { get; set; } = null!;
            public string TenMay { get; set; } = null!;
            public string IP { get; set; } = null!;
            public string ID_CPU { get; set; } = null!;
            public string TaiKhoan { get; set; } = null!;
            public string HanhDong { get; set; } = null!;
            public string GhiChu { get; set; } = null!;
            public int IconType { get; set; }
            public bool DaGiaiMa { get; set; } = false;
            public bool DaGiaiMaBoLoc { get; set; } = false; // THÊM CỜ NÀY
            public DateTime? ThoiGianParsed { get; set; }
        }
    }
}
