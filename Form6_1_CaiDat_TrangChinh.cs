///TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026
using Krypton.Toolkit;
using Microsoft.Data.Sqlite;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Text;
using static PhanMemThiDua2026.Module_HamDungChung;
namespace PhanMemThiDua2026
{
    //TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026
    public partial class Form6_1_CaiDat_TrangChinh : Form
    {
        //private bool _dataChanged = false;
        private bool _isLoading = true;
        private readonly string _csdl2Path = Module_DanduongGPS.DuongDanCSDL2;
        private readonly string _csdl3Path = Module_DanduongGPS.DuongDanCSDL3;
        //private const int MAX_TOMTAT = 850;
        //private const int ABSOLUTE_MAX = 2000; // Giới hạn tuyệt đối ký tự cấm lưu Meo cam chia sẽ
        private bool _hasLoaded = false;
        //private const float FONT_DEFAULT = 14f;
        //private float _currentFontSize = FONT_DEFAULT;
        //private Font? _dynamicRichTextFont;
        private string _doiTuongBanDau = string.Empty; // "3. Chế độ sử dụng" đang áp dụng trong phiên (khác bản vừa lưu => đổi chế độ)
        private Task<DuLieuKhoiTao>? _tacVuDocTruoc;   // đọc CSDL sớm khi trang được mở lúc chưa nạp sẵn (ChuanBiHienLanDau)
        private bool _daChuanBi;
        private int _namDangApDung;                    // "Năm hiện tại" các trang đang dùng (khác bản vừa lưu => báo đổi năm)
        // 🔥 BIẾN CACHE FONT TĨNH (Tối ưu RAM & GDI+ handle cho toàn bộ Form ảo và thông báo)
        private static readonly Font _fontTitle125Bold = new Font(Module_HeThong.TenFontHeThong, 12.5F, FontStyle.Bold);
        private static readonly Font _fontTitle10Bold = new Font(Module_HeThong.TenFontHeThong, 10F, FontStyle.Bold);
        private static readonly Font _fontContent115 = new Font(Module_HeThong.TenFontHeThong, 11.5F, FontStyle.Regular);
        private static readonly Font _fontContent115B = new Font(Module_HeThong.TenFontHeThong, 11.5F, FontStyle.Bold);
        private static readonly Font _fontContent105 = new Font(Module_HeThong.TenFontHeThong, 10.5F, FontStyle.Regular);
        private static readonly Font _fontBtnBold = new Font(Module_HeThong.TenFontHeThong, 9.5F, FontStyle.Bold);
        //private Dictionary<KryptonButton, System.Windows.Forms.Label> _menuMap;
        //private Color _defaultLabelColor;
        // Biến dùng để chống lỗi ẩn nhầm thông báo nếu người dùng bấm Lưu liên tục
        private int _thongBaoCounter = 0;
        private int _statusLabelCounter = 0; // Chống ẩn nhầm nếu kích hoạt tác vụ liên tiếp
        // ⭐ KHO TỪ ĐIỂN ĐỒNG BỘ 2 CHIỀU (Tên <--> Ký hiệu)
        private Dictionary<string, string> _dictTenToKyHieu = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        private Dictionary<string, string> _dictKyHieuToTen = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        // ⭐ CỜ CHỐNG LẶP VÔ TẬN (StackOverflow) KHI 2 COMBOBOX TỰ KÍCH HOẠT LẪN NHAU
        private bool _isSyncingComboBoxes = false;
        private bool _daKhoiTaoToolTip = false; // chống gọi lặp lãng phí RAM
        private readonly Color _focusColor = Color.FromArgb(0, 120, 215);
        private readonly Dictionary<Control, Color> _originalBorderColors = new();
        //private static bool _pragmaInitialized = false;
        private sealed class CauHinhData
        {
            // Tab 1
            public string TenTrungDoan { get; set; } = "";
            public string TenTieuDoan { get; set; } = "";
            public string DoiTuongPhanMem { get; set; } = "";
            public string TenTrungDoanDong1 { get; set; } = "";
            public string KyHieuBaoCao { get; set; } = "";
            public string KyHieuTrungDoan { get; set; } = "";
            public string KyHieuTieuDoan { get; set; } = "";
            public string NamHeThong { get; set; } = "";
            // Tab 2 & Cài đặt hệ thống
            public string SoLanChoPhepHienThi { get; set; } = "";
            public string ChoPhepGoiYMatKhau { get; set; } = "";
            public string ChoPhepDupChuotVaoAnh { get; set; } = "";
            public string SuKienThoatPhanMem { get; set; } = "";
            public string TuDongXoaNhatKy { get; set; } = "";
            public string CheDoXemHuongDan { get; set; } = "";
            public string ThoiGianThayDoiAnh { get; set; } = "";
            public string MauSacMenu { get; set; } = "";
            public string KieuGiaoDien { get; set; } = Module_KieuGiaoDien.MacDinh;   // Form1_5_HeThong_KhungChinh: "Hiện đại" / "Cổ điển"
            public string KieuIcon { get; set; } = Module_KieuIcon.MacDinh;
        }
        private sealed class DuLieuKhoiTao
        {
            // csdl3
            // csdl3
            public string TuDongXoa = "Không xóa";
            // csdl2 – bảng DanhSachDonVi_CapTrucThuoc (đã giải mã, đã Trim, đã có dự phòng như gốc)
            public bool CoBangDonVi;
            public readonly List<(string Ten, string KyHieu)> DonVi = new();
            // csdl2 – LoadTatCaCauHinhTuCSDL2
            public bool CoCauHinh;
            public int? Nam;
            public string CheDoXem = "Chế độ web";
            public string MauMenu = "Mặc định";
            public string KieuGiaoDien = Module_KieuGiaoDien.MacDinh;
            public string KieuIcon = Module_KieuIcon.MacDinh;
            public string? SuKienThoat;          // null = DB không có -> chọn dòng đầu
            public string KyHieuTrungDoan = "";
            public string KyHieuTieuDoan = "";
            // csdl2 – LoadFromSQLite
            public bool CoThongTin;
            public string TenTD = "", TenTieuD = "", SoLan = "", GoiYPass = "", GoiYAnh = "",
                          TenTDDong1 = "", KyHieuBC = "", DoiTuong = "";
            // csdl2 – Load_DonViBanHanhToTrinh
            public bool CoDonViBanHanh;
            public string DonViBanHanh = "";
        }
        private CauHinhData CaptureUIData()
        {
            return new CauHinhData
            {
                TenTrungDoan = textBox_TrungDoanCSCD.Text?.Trim() ?? "",
                TenTieuDoan = comboBox_TenTieuDoan.Text?.Trim() ?? "",
                DoiTuongPhanMem = comboBox_DoiTuongPhanMem.Text?.Trim() ?? "",
                TenTrungDoanDong1 = textBox1_TenTrungDoanDong1.Text?.Trim() ?? "",
                KyHieuBaoCao = textBox1_KyHieuBaoCao.Text?.Trim() ?? "",
                // Thêm các trường chống phân mảnh giao dịch
                KyHieuTrungDoan = comboBox_KyHieu_TenTrungDoan.Text?.Trim() ?? "",
                KyHieuTieuDoan = comboBox_KyHieu_TenTieuDoan.Text?.Trim() ?? "",
                NamHeThong = comboBox1_NamHienTai.Text?.Trim() ?? "",
                SoLanChoPhepHienThi = comboBox_SoLuongDongChoPhepHienThi.Text?.Trim() ?? "",
                ChoPhepGoiYMatKhau = checkBox1_ChoPhepGoiYTenTaiKhoan.Checked ? "TRUE" : "FALSE",
                ChoPhepDupChuotVaoAnh = checkBox1_ChoPhepDupChuotVaoAnhGoiYssaP.Checked ? "TRUE" : "FALSE",
                SuKienThoatPhanMem = comboBox1_ChonSuKienThoat.Text?.Trim() ?? "Thoát ngay",
                TuDongXoaNhatKy = comboBox1_TuDongXoaNhatKy.Text?.Trim() ?? "Không xóa",
                CheDoXemHuongDan = comboBox1_XemHuongDanSuDung.Text?.Trim() ?? "Chế độ web",
                ThoiGianThayDoiAnh = comboBox1_ThoiGianThayDoiAnh?.Text?.Trim() ?? "Mặc định",
                MauSacMenu = comboBox_MauSacMenu?.Text?.Trim() ?? "Mặc định",
                KieuGiaoDien = Module_KieuGiaoDien.ChuanHoa(comboBox_KieuGiaoDien?.Text),
                KieuIcon = Module_KieuIcon.ChuanHoa(comboBox_KieuIcon?.Text)
            };
        }
        public Form6_1_CaiDat_TrangChinh()
        {
            InitializeComponent();
            Module_BieuTuongNut.ApDung(this);   // biểu tượng nút: Hiện đại = tự vẽ, Cổ điển = ảnh gốc nhúng trong exe
            BatDoubleBufferDeQuy(this);   // giảm chớp khi layout/resize các TableLayoutPanel/GroupBox lồng nhau
            Module_GiaoDien_6_1_CaiDat_TrangChinh.ApDung(this);   // giao diện kiểu web (Module_GiaoDien_6_1_CaiDat_TrangChinh.cs, gồm cả phần vẽ tab TabWeb) - chỉ trình bày
            // Biểu tượng nút + bánh răng đầu trang: Hiện đại = tự vẽ (bỏ GIF động); Cổ điển = ảnh gốc nhúng trong exe
            Module_BieuTuongCaiDat.ApDung(this);
            // Đã bỏ this.UpdateStyles(): không có lệnh SetStyle nào đi trước nên gọi nó chỉ tốn thêm
            // một lượt gửi WM_STYLECHANGED / vẽ lại toàn form.
        }
        // ------------------------------- 3. FORM LOAD ------------------------------------------
        // ------------------------------- 3. FORM LOAD ------------------------------------------
        /// <summary>Form6_1_CaiDat_TrangChinh_Load đã đổ xong dữ liệu (kho giao diện chờ cờ này trước khi vẽ nóng).</summary>
        public bool DaNapXong => _hasLoaded;
        /// <summary>
        /// Form1_5_HeThong_KhungChinh gọi ngay TRƯỚC lần Show đầu tiên khi trang chưa kịp nạp sẵn: đọc CSDL song song, đặt đúng cỡ vùng chứa và tạo
        /// sẵn cửa sổ của các control đang thấy khi form còn ẩn (không dàn trang 2 lần, không hiện ô trống rồi mới điền chữ).
        /// </summary>
        internal void ChuanBiHienLanDau(Rectangle vungChua)
        {
            if (_daChuanBi || _hasLoaded || IsDisposed) return;
            _daChuanBi = true;
            _tacVuDocTruoc = Task.Run(DocDuLieuKhoiTao);
            if (vungChua.Width > 0 && vungChua.Height > 0) Bounds = vungChua;
            TaoHandlePhanDangThay(this);
            try { _tacVuDocTruoc.Wait(200); }   // thường đã xong; quá hạn thì Form6_1_CaiDat_TrangChinh_Load chờ tiếp ở nền như thường
            catch (AggregateException ex) { Debug.WriteLine("[Form6_1_CaiDat_TrangChinh] Đọc trước: " + ex.Message); }
        }
        // Chỉ tab đang chọn: control của 3 tab còn lại tạo khi người dùng mở tới
        private static void TaoHandlePhanDangThay(Control goc)
        {
            _ = goc.Handle;
            foreach (Control con in goc.Controls)
            {
                if (con is TabPage trang && goc is TabControl tc && tc.SelectedTab != trang) continue;
                TaoHandlePhanDangThay(con);
            }
        }
        /// <summary>
        /// Form1_5_HeThong_KhungChinh gọi khi trang còn nằm trong kho: dàn + vẽ sẵn tab "Thiết lập thông số phần mềm" để lần chuyển sang đầu tiên
        /// không phải chờ.
        /// </summary>
        internal void LamNongTabThietLap()
        {
            if (!_hasLoaded || IsDisposed || tabControl1.SelectedIndex != 0 || !Module_KhoGiaoDien.LaTrongKho(this)) return;
            try
            {
                tabControl1.SelectedTab = tabPage2;
                Module_KhoGiaoDien.VeNong(this);
            }
            finally { tabControl1.SelectedIndex = 0; }
        }
        private async void Form6_1_CaiDat_TrangChinh_Load(object? sender, EventArgs e)
        {
            if (_hasLoaded) return;
            _isLoading = true;
            if (label1_ThongBaoThanhCong != null)
                label1_ThongBaoThanhCong.Visible = false;
            if (toolStripStatusLabel1 != null)
            {
                toolStripStatusLabel1.Text = string.Empty;
                toolStripStatusLabel1.Visible = false;
            }
#if DEBUG
    var sw = Stopwatch.StartNew();
#endif
            // ---- (A) Phần giao diện nhẹ, KHÔNG đụng CSDL: làm ngay trên UI ----
            InitToolTips();
            Module_ComboWebF12.ApDung(this);   // ô chọn kiểu web: bo góc, không nhấp nháy, không tự bôi xanh
            LoadComboBoxCauHinh();
            comboBox1_TuDongXoaNhatKy.Items.Clear();
            comboBox1_TuDongXoaNhatKy.Items.AddRange(new object[]
            {
        "Không xóa",
        "1000 dòng xóa tự động",
        "5000 dòng xóa tự động",
        "10000 dòng xóa tự động"
            });
            // ---- (B) Toàn bộ I/O + giải mã AES: chạy NGẦM, UI vẫn vẽ & phản hồi bình thường ----
            // Mở khi chưa nạp sẵn: ChuanBiHienLanDau đã đọc trước và thường đã xong => chạy tiếp NGAY trong Show,
            // trang hiện ra đã đủ chữ (không còn cảnh hiện ô trống rồi mới điền).
            DuLieuKhoiTao d = await (_tacVuDocTruoc ?? Task.Run(DocDuLieuKhoiTao));
            _tacVuDocTruoc = null;
            if (IsDisposed) return;
#if DEBUG
    Debug.WriteLine($"[Form6_1_CaiDat_TrangChinh] Đọc CSDL ngầm xong sau {sw.ElapsedMilliseconds} ms");
#endif
            // ---- (C) Đổ dữ liệu lên giao diện – ĐÚNG THỨ TỰ của code gốc ----
            comboBox1_TuDongXoaNhatKy.SelectedItem = d.TuDongXoa;   // gốc: LoadComboBoxTuDongXoa
            ApDanhSachKyHieuChung(d);                               // gốc: NapDanhSachKyHieuChung
            ApDanhSachDonViVaKyHieu(d);                             // gốc: LoadDanhSachDonViVaKyHieu
            ApCauHinhChung(d);                                      // gốc: LoadTatCaCauHinhTuCSDL2
            InitFocusHighlightCaiDat();
            if (d.CoDonViBanHanh)                                   // gốc: Load_DonViBanHanhToTrinh
                kryptonTextBox1_DonViBanHanhToTrinh.Text = d.DonViBanHanh;
            if (comboBox1_ThoiGianThayDoiAnh != null)
            {
                if (comboBox1_ThoiGianThayDoiAnh.Items.Count == 0)
                    comboBox1_ThoiGianThayDoiAnh.Items.AddRange(["Mặc định", "15 giây", "30 giây", "1 phút"]);
                comboBox1_ThoiGianThayDoiAnh.Text = Module_HinhAnhTrangChu.DocCauHinhThoiGian();
            }
            GanSuKien();
            ApThongTinTuCSDL(d);                                    // gốc: LoadFromSQLite (phải sau GanSuKien)
            BeginInvoke(() =>
            {
                if (kryptonButton_LuuThongTin?.CanFocus == true)
                    kryptonButton_LuuThongTin.Focus();
                comboBox_KyHieu_TenTrungDoan.SelectionLength = 0;
                comboBox_KyHieu_TenTieuDoan.SelectionLength = 0;
                if (comboBox_TenTieuDoan != null) comboBox_TenTieuDoan.SelectionLength = 0;
                if (comboBox1_NamHienTai != null) comboBox1_NamHienTai.SelectionLength = 0;
            });
            _isLoading = false;
            _hasLoaded = true;
            // Mở lúc chưa nạp sẵn: tạo dần cửa sổ của tab 2 sau khi trang đã hiện, để lần chuyển sang không phải chờ
            if (_daChuanBi)
                BeginInvoke(() => _ = Module_NhuongUI.TaoHandleTheoLatAsync(tabPage2,
                    () => IsDisposed || tabControl1.SelectedTab == tabPage2));
#if DEBUG
    Debug.WriteLine($"[Form6_1_CaiDat_TrangChinh] Load xong tổng cộng {sw.ElapsedMilliseconds} ms");
#endif
        }
        /// <summary>
        ///        private async void Form6_1_CaiDat_TrangChinh_Load(object? sender, EventArgs e)
        /// </summary>
        /// <returns></returns>
        //        {
        //            if (_hasLoaded) return;
        //            _isLoading = true;
        //            if (label1_ThongBaoThanhCong != null)
        //                label1_ThongBaoThanhCong.Visible = false;
        //            if (toolStripStatusLabel1 != null)
        //            {
        //                toolStripStatusLabel1.Text = string.Empty;
        //                toolStripStatusLabel1.Visible = false;
        //            }
        //#if DEBUG
        //    var sw = Stopwatch.StartNew();
        //#endif
        //            // ---- (A) Phần giao diện nhẹ, KHÔNG đụng CSDL: làm ngay trên UI ----
        //            InitToolTips();
        //            LoadComboBoxCauHinh();
        //            comboBox1_TuDongXoaNhatKy.Items.Clear();
        //            comboBox1_TuDongXoaNhatKy.Items.AddRange(new object[]
        //            {
        //        "Không xóa",
        //        "1000 dòng xóa tự động",
        //        "5000 dòng xóa tự động",
        //        "10000 dòng xóa tự động"
        //            });
        //            NapDanhSachNam();
        //            // ---- (B) Toàn bộ I/O + giải mã AES: chạy NGẦM, UI vẫn vẽ & phản hồi bình thường ----
        //            DuLieuKhoiTao d = await Task.Run(DocDuLieuKhoiTao);
        //            if (IsDisposed) return;
        //#if DEBUG
        //    Debug.WriteLine($"[Form6_1_CaiDat_TrangChinh] Đọc CSDL ngầm xong sau {sw.ElapsedMilliseconds} ms");
        //#endif
        //            // ---- (C) Đổ dữ liệu lên giao diện – ĐÚNG THỨ TỰ của code gốc ----
        //            comboBox1_TuDongXoaNhatKy.SelectedItem = d.TuDongXoa;   // gốc: LoadComboBoxTuDongXoa
        //            ApDanhSachKyHieuChung(d);                               // gốc: NapDanhSachKyHieuChung
        //            ApDanhSachDonViVaKyHieu(d);                             // gốc: LoadDanhSachDonViVaKyHieu
        //            ApCauHinhChung(d);                                      // gốc: LoadTatCaCauHinhTuCSDL2
        //            InitFocusHighlightCaiDat();
        //            ApThongTinTuCSDL(d);                                    // gốc: LoadFromSQLite
        //            if (d.CoDonViBanHanh)                                   // gốc: Load_DonViBanHanhToTrinh
        //                kryptonTextBox1_DonViBanHanhToTrinh.Text = d.DonViBanHanh;
        //            if (comboBox1_ThoiGianThayDoiAnh != null)
        //            {
        //                if (comboBox1_ThoiGianThayDoiAnh.Items.Count == 0)
        //                    comboBox1_ThoiGianThayDoiAnh.Items.AddRange(["Mặc định", "15 giây", "30 giây", "1 phút"]);
        //                comboBox1_ThoiGianThayDoiAnh.Text = Module_HinhAnhTrangChu.DocCauHinhThoiGian();
        //            }
        //            GanSuKien();
        //            BeginInvoke(() =>
        //            {
        //                if (kryptonButton_LuuThongTin?.CanFocus == true)
        //                    kryptonButton_LuuThongTin.Focus();
        //                comboBox_KyHieu_TenTrungDoan.SelectionLength = 0;
        //                comboBox_KyHieu_TenTieuDoan.SelectionLength = 0;
        //                if (comboBox_TenTieuDoan != null) comboBox_TenTieuDoan.SelectionLength = 0;
        //                if (comboBox1_NamHienTai != null) comboBox1_NamHienTai.SelectionLength = 0;
        //            });
        //            _isLoading = false;
        //            _hasLoaded = true;
        //#if DEBUG
        //    Debug.WriteLine($"[Form6_1_CaiDat_TrangChinh] Load xong tổng cộng {sw.ElapsedMilliseconds} ms");
        //#endif
        //        }
        // ------------------------------- 4. ĐỌC NGẦM (KHÔNG ĐỤNG CONTROL NÀO) -------------------
        private DuLieuKhoiTao DocDuLieuKhoiTao()
        {
            var d = new DuLieuKhoiTao();
            Module_DonVi.KhoiTao();                     // gốc gọi đầu Form6_1_CaiDat_TrangChinh_Load; nơi khác đã gọi trong Task.Run
            d.TuDongXoa = LoadTuDongXoaTuCSDL();        // csdl3, hàm gốc đã tự try/catch
            string csdl2Path = _csdl2Path;
            if (string.IsNullOrWhiteSpace(csdl2Path) || !File.Exists(csdl2Path))
                return d;
            try
            {
                // MỘT kết nối duy nhất thay cho ~6 kết nối tuần tự của code gốc
                using var cn = new SqliteConnection(BuildConnectionString(csdl2Path));
                cn.Open();
                ApplySQLitePragma(cn);
                //_pragmaInitialized = true;
                DocDonVi(cn, d);
                DocCauHinhChung(cn, d);
                DocThongTin(cn, d);
                DocDonViBanHanh(cn, d);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[DocDuLieuKhoiTao] Lỗi: {ex.Message}");
            }
            return d;
        }
        private static void DocDonVi(SqliteConnection cn, DuLieuKhoiTao d)
        {
            try
            {
                using (var cmdCheck = cn.CreateCommand())
                {
                    cmdCheck.CommandText = "SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name='DanhSachDonVi_CapTrucThuoc'";
                    if (Convert.ToInt64(cmdCheck.ExecuteScalar()) == 0) return;
                }
                d.CoBangDonVi = true;
                using var cmd = cn.CreateCommand();
                cmd.CommandText = "SELECT TenDonVi, KyHieu FROM DanhSachDonVi_CapTrucThuoc ORDER BY STT ASC, ID ASC";
                using var rd = cmd.ExecuteReader();
                while (rd.Read())
                {
                    string rawTen = rd.IsDBNull(0) ? "" : rd.GetString(0);
                    string rawKyHieu = rd.IsDBNull(1) ? "" : rd.GetString(1);
                    string tenDec = SafeDecrypt(rawTen).Trim();
                    if (string.IsNullOrEmpty(tenDec)) tenDec = rawTen.Trim();
                    string kyHieuDec = SafeDecrypt(rawKyHieu).Trim();
                    if (string.IsNullOrEmpty(kyHieuDec)) kyHieuDec = rawKyHieu.Trim();
                    d.DonVi.Add((tenDec, kyHieuDec));
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[DocDonVi] Lỗi: {ex.Message}");
            }
        }
        private static void DocCauHinhChung(SqliteConnection cn, DuLieuKhoiTao d)
        {
            try
            {
                using (var cmdInit = cn.CreateCommand())
                {
                    cmdInit.CommandText = @"
                CREATE TABLE IF NOT EXISTS CheDo_XemHuongDan(ID INTEGER PRIMARY KEY, CheDoXem_HuongDanSD TEXT);
                INSERT OR IGNORE INTO CheDo_XemHuongDan (ID, CheDoXem_HuongDanSD) VALUES (1, 'Chế độ web');
                CREATE TABLE IF NOT EXISTS MauSacMenuHeThong(ID INTEGER PRIMARY KEY, MauSacNguoiDungChon TEXT);
                INSERT OR IGNORE INTO MauSacMenuHeThong (ID, MauSacNguoiDungChon) VALUES (1, 'Mặc định');
                CREATE TABLE IF NOT EXISTS SuKien_ThoatPhanMem(ID INTEGER PRIMARY KEY AUTOINCREMENT, SuKien_DuocChon TEXT);
                CREATE TABLE IF NOT EXISTS KyHieu_DonVi(ID INTEGER PRIMARY KEY AUTOINCREMENT, KyHieu_TrungDoan TEXT, KyHieu_TieuDoan TEXT);
                INSERT OR IGNORE INTO KyHieu_DonVi (ID, KyHieu_TrungDoan, KyHieu_TieuDoan) VALUES (1, '', '');
            ";
                    cmdInit.ExecuteNonQuery();
                }
                Module_HeThong.DamBaoBangNamHeThong(cn);
                Module_TenCotKhongDau.ChuanHoaCSDL2(cn);   // CSDL cũ: cột có dấu "SuKien_DuọcChon" -> "SuKien_DuocChon"
                using var cmd = cn.CreateCommand();
                cmd.CommandText = @"
                SELECT
                    (SELECT NAM FROM NamHeThong WHERE ID = 1) AS NamHienTai,
                    (SELECT CheDoXem_HuongDanSD FROM CheDo_XemHuongDan WHERE ID = 1) AS CheDoXem,
                    (SELECT MauSacNguoiDungChon FROM MauSacMenuHeThong WHERE ID = 1) AS MauMenu,
                    (SELECT SuKien_DuocChon FROM SuKien_ThoatPhanMem WHERE ID = 1) AS SuKienThoat,
                    (SELECT KyHieu_TrungDoan FROM KyHieu_DonVi WHERE ID = 1) AS KHTR,
                    (SELECT KyHieu_TieuDoan FROM KyHieu_DonVi WHERE ID = 1) AS KHTD;
            ";
                using var reader = cmd.ExecuteReader();
                if (!reader.Read()) return;
                d.CoCauHinh = true;
                if (!reader.IsDBNull(0) && Module_HeThong.ThuDocNam(reader[0], out int nam)) d.Nam = nam;
                d.CheDoXem = reader.IsDBNull(1) ? "Chế độ web" : reader[1].ToString()!;
                d.MauMenu = reader.IsDBNull(2) ? "Mặc định" : reader[2].ToString()!;
                d.SuKienThoat = reader.IsDBNull(3) ? null : Module_BaoMatAES.GiaiMa(reader[3].ToString());
                d.KyHieuTrungDoan = reader.IsDBNull(4) ? "" : SafeDecrypt(reader[4]);
                d.KyHieuTieuDoan = reader.IsDBNull(5) ? "" : SafeDecrypt(reader[5]);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[DocCauHinhChung] Lỗi: {ex.Message}");
            }
            // Kiểu giao diện Form1_5_HeThong_KhungChinh (bảng KieuGiaoDien_HeThong - tự tạo nếu chưa có); đọc riêng để lỗi ở đây không ảnh hưởng cấu hình khác
            try { d.KieuGiaoDien = Module_KieuGiaoDien.Doc(cn); }
            catch (Exception ex) { Debug.WriteLine($"[DocCauHinhChung] Kiểu giao diện: {ex.Message}"); }
            d.KieuIcon = Module_KieuIcon.HienTai;
        }
        private static void DocThongTin(SqliteConnection cn, DuLieuKhoiTao d)
        {
            try
            {
                using (var cmd = cn.CreateCommand())
                {
                    cmd.CommandText = "SELECT * FROM ThongTin WHERE ID = 1 LIMIT 1;";
                    using var reader = cmd.ExecuteReader();
                    if (!reader.Read()) return;
                    d.TenTD = SafeDecrypt(reader["TenTrungDoan"]);
                    d.TenTieuD = SafeDecrypt(reader["TenTieuDoan"]);
                    d.SoLan = SafeDecrypt(reader["SoLanChoPhepHienThi"]);
                    d.GoiYPass = SafeDecrypt(reader["ChoPhepGoiYMatKhau"]);
                    d.GoiYAnh = SafeDecrypt(reader["ChoPhepDupChuotVaoAnh_GoiYMatKhau"]);
                    d.TenTDDong1 = SafeDecrypt(reader["textBox1_TenTrungDoanDong1"]);
                    d.KyHieuBC = SafeDecrypt(reader["KyHieuBaoCao"]);
                }
                using (var cmd2 = cn.CreateCommand())
                {
                    cmd2.CommandText = "SELECT DoiTuong FROM PhienBan_DoiTuong WHERE ID=1";
                    var dt = cmd2.ExecuteScalar();
                    d.DoiTuong = dt != null ? SafeDecrypt(dt) : "";
                }
                d.CoThongTin = true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[LOAD_ERROR] {ex.Message}");
            }
        }
        private static void DocDonViBanHanh(SqliteConnection cn, DuLieuKhoiTao d)
        {
            try
            {
                long count;
                using (var checkCmd = cn.CreateCommand())
                {
                    checkCmd.CommandText = "SELECT count(*) FROM sqlite_master WHERE type='table' AND name='DanhSach_DonViBanHanhToTrinh';";
                    count = (long)checkCmd.ExecuteScalar()!;
                }
                if (count == 0)
                {
                    using var createCmd = cn.CreateCommand();
                    createCmd.CommandText = @"
            CREATE TABLE ""DanhSach_DonViBanHanhToTrinh"" (
                ""ID"" INTEGER NOT NULL,
                ""TenDonVi"" TEXT,
                PRIMARY KEY(""ID"" AUTOINCREMENT)
            );";
                    createCmd.ExecuteNonQuery();
                }
                // Gốc: Load_DonViBanHanhToTrinh()
                object? result;
                using (var cmd = cn.CreateCommand())
                {
                    cmd.CommandText = "SELECT TenDonVi FROM DanhSach_DonViBanHanhToTrinh WHERE ID = 1;";
                    result = cmd.ExecuteScalar();
                }
                string text = string.Empty;
                if (result != null && result != DBNull.Value)
                {
                    string? rawValue = result.ToString();
                    if (!string.IsNullOrWhiteSpace(rawValue))
                    {
                        try { text = Module_BaoMatAES.GiaiMa(rawValue); }
                        catch { text = rawValue; }      // dữ liệu cũ là text thuần
                    }
                }
                d.DonViBanHanh = text;
                d.CoDonViBanHanh = true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[DocDonViBanHanh] Lỗi: {ex.Message}");
            }
        }
        private void Form6_1_CaiDat_TrangChinh_Shown(object? sender, EventArgs e)
        {
            kryptonButton_CapNhatDanhSachChiHuyD.AutoSize = false;
            if (kryptonButton_LuuThongTin?.CanFocus == true)
                kryptonButton_LuuThongTin.Focus();
            else
                this.ActiveControl = null;
        }
        // --- HÀM 1: Chỉ đọc dữ liệu phục vụ Tab 1 (Chạy cực nhanh) ---
                //// Đọc cấu hình phần mềm, màu sắc menu, số dòng... cho Tab 2
                //// Đổ dữ liệu lên các Control của Tab 2 một cách an toàn thông qua BeginInvoke
        private void GanSuKien()
        {
            textBox_TrungDoanCSCD.TextChanged += OnDataChanged;
            comboBox_TenTieuDoan.TextChanged += OnDataChanged;
            comboBox_SoLuongDongChoPhepHienThi.TextChanged += OnDataChanged;
            // ✅ THÊM DÒNG NÀY
            comboBox_DoiTuongPhanMem.TextChanged += comboBox_DoiTuongPhanMem_TextChanged;
            // 👉 Đăng ký sự kiện đổi Tab tại đây (Thay 'tabControl1' bằng tên chuẩn xác trên Form của bạn)
            tabControl1.SelectedIndexChanged += tabControl1_SelectedIndexChanged;
        }
        private void InitFocusHighlightCaiDat()
        {
            KryptonTextBox[] textBoxes =
            {
        textBox1_TenTrungDoanDong1,
        textBox_TrungDoanCSCD,
        textBox1_KyHieuBaoCao,
        kryptonTextBox1_DonViBanHanhToTrinh
    };
            foreach (KryptonTextBox textBox in textBoxes)
            {
                textBox.GotFocus -= Form6_1_CaiDat_TrangChinh_ControlGotFocus;
                textBox.LostFocus -= Form6_1_CaiDat_TrangChinh_ControlLostFocus;
                textBox.GotFocus += Form6_1_CaiDat_TrangChinh_ControlGotFocus;
                textBox.LostFocus += Form6_1_CaiDat_TrangChinh_ControlLostFocus;
                if (!_originalBorderColors.ContainsKey(textBox))
                    _originalBorderColors[textBox] = textBox.StateCommon.Border.Color1;
            }
        }
        // ------------------------------- 6. HIỆU ỨNG FOCUS Ô NHẬP ------------------------------
        // Refresh() = vẽ lại ĐỒNG BỘ ngay lập tức (Invalidate + Update) -> khựng nhẹ mỗi lần Tab/click.
        // Invalidate() chỉ đánh dấu vùng cần vẽ, Windows gộp và vẽ ở nhịp kế tiếp -> kết quả nhìn như nhau.
        private void Form6_1_CaiDat_TrangChinh_ControlGotFocus(object? sender, EventArgs e)
        {
            if (sender is not KryptonTextBox textBox)
                return;
            textBox.StateCommon.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.All;
            textBox.StateCommon.Border.Color1 = _focusColor;
            textBox.StateCommon.Border.Color2 = _focusColor;
            textBox.StateCommon.Border.Width = 2;
            textBox.Invalidate();
        }
        private void Form6_1_CaiDat_TrangChinh_ControlLostFocus(object? sender, EventArgs e)
        {
            if (sender is not KryptonTextBox textBox)
                return;
            if (_originalBorderColors.TryGetValue(textBox, out Color originalColor))
            {
                textBox.StateCommon.Border.Color1 = originalColor;
                textBox.StateCommon.Border.Color2 = originalColor;
            }
            textBox.StateCommon.Border.Width = 1;
            textBox.Invalidate();
        }
                //// Đảm bảo cấu trúc các bảng phụ tồn tại trước khi đọc
                //// ĐỌC CHUNG 1 LƯỢT DỮ LIỆU
                //using (var cmd = cn.CreateCommand())
                //{
                    //// Nạp tĩnh màu sắc Menu
                    //if (comboBox_MauSacMenu.Items.Count == 0)
                        //comboBox_MauSacMenu.Items.AddRange(new object[] { "Mặc định", "Xanh lá", "Xanh dương", "Xám trắng" });
                    //// Nạp tĩnh Sự kiện thoát
                        //// Set Năm
                        //if (!reader.IsDBNull(0) && int.TryParse(reader[0].ToString(), out int nam))
                            //comboBox1_NamHienTai.SelectedItem = nam;
                        //// Set Hướng dẫn
                        //string cheDo = reader.IsDBNull(1) ? "Chế độ web" : reader[1].ToString();
                        //comboBox1_XemHuongDanSuDung.SelectedItem = comboBox1_XemHuongDanSuDung.Items.Contains(cheDo) ? cheDo : "Chế độ web";
                        //// Set Màu
                        //string mau = reader.IsDBNull(2) ? "Mặc định" : reader[2].ToString();
                        //comboBox_MauSacMenu.SelectedItem = comboBox_MauSacMenu.Items.Contains(mau) ? mau : "Mặc định";
                        //// Set Sự kiện thoát
                        //if (!reader.IsDBNull(3))
                            //comboBox1_ChonSuKienThoat.Text = Module_BaoMatAES.GiaiMa(reader[3].ToString());
                        //else
                            //comboBox1_ChonSuKienThoat.SelectedIndex = 0;
                        //// Set Ký hiệu
        private void OnDataChanged(object? sender, EventArgs e)
        {
            if (_isLoading) return;
            //_dataChanged = true;
        }
        private void InitToolTips()
        {
            // Chống gọi lại nhiều lần không cần thiết
            if (_daKhoiTaoToolTip) return;
            // ⭐ SỬA Ở ĐÂY: Chỉ kiểm tra null, bỏ kiểm tra IsDisposed vì ToolTip không hỗ trợ
            if (toolTip1 == null)
                return;
            try
            {
                // ================= CẤU HÌNH CHUNG =================
                toolTip1.IsBalloon = true;
                toolTip1.ToolTipTitle = Module_HeThong.Goi_Y_Thao_Tac;
                toolTip1.ToolTipIcon = ToolTipIcon.Info;
                // ================= DANH SÁCH TOOLTIP =================
                // Dùng mảng tuple thay vì Dictionary:
                // - Không có overhead hashing/bucket của Dictionary
                // - Không bị crash toàn bộ nếu 1 phần tử có Control = null
                (Control? control, string noiDung)[] danhSachToolTip = new (Control?, string)[]
                {
                    (kryptonButton_LuuThongTin,                    "Lưu thông tin chỉnh sửa"),
                    (kryptonButton1_CapNhatDanhSachDonVi,           "Cập nhật danh sách đơn vị"),
                    (kryptonButton1_CapNhatChucVu,                  "Cập nhật danh sách chức vụ"),
                    (kryptonButton_CapNhatDanhSachChiHuyD,          "Cập nhật danh sách chỉ huy ký duyệt"),
                    (kryptonButton1_SaoLuu,                         "Sao lưu dữ liệu hệ thống"),
                    (kryptonButton1_Khoiphuc,                       "Khôi phục dữ liệu từ bản sao lưu"),
                    (kryptonButton_LuuCauHinh,                      "Lưu cấu hình"),
                    (kryptonButton1_CaiDatFileExcel,                "Căn chỉnh in ấn tệp excel"),
                    (kryptonButton2_ChuyenGiaoDuLieu,                "Chuyển giao dữ liệu khi chuyển sang phiên bản phần mềm mới"),
                    (kryptonButton1_BoQuaKiemTraTyLeDoViDacBiet,     "Chọn đơn vị có thể bỏ qua việc tính tỷ lệ % ở Bảng 3 - Trang chủ"),
                    (kryptonButton_CapNhat,                          "Cập nhật danh sách đơn vị trực thuộc"),
                    (kryptonButton_TyLePhanTramBaNhat,               "Cập nhật tỷ lệ % của phong trào thi đua Ba Nhất"),
                    (kryptonButton1_CaiDatTyLePhanTramBCH,           "Cài đặt chỉ tiêu Ban chỉ huy (tỷ lệ % hoặc số lượng)"),
                    (kryptonButton1_CaiDatTyLePhanTramE29,           "Cập nhật tỷ lệ % của CBCS"),
                    (kryptonButton1_TyLePhanTramXetThiDuaNam,        "Cập nhật tỷ lệ % của CBCS xét thi đua năm")
                };
                // ================= GÁN TOOLTIP AN TOÀN =================
                int soLoi = 0;
                foreach (var (control, noiDung) in danhSachToolTip)
                {
                    // Bỏ qua an toàn nếu control chưa tồn tại (null) — không còn nguy cơ crash cả khối
                    if (control == null)
                    {
                        soLoi++;
                        continue;
                    }
                    try
                    {
                        // Control bình thường thì vẫn có IsDisposed nên check ở đây là chuẩn xác
                        if (control.IsDisposed)
                            continue;
                        toolTip1.SetToolTip(control, noiDung);
                    }
                    catch
                    {
                        // Không cho 1 control lỗi làm sập toàn bộ vòng lặp gán tooltip
                        soLoi++;
                    }
                }
#if DEBUG
                // Cảnh báo cho lập trình viên biết ngay trong lúc phát triển nếu có control bị thiếu/null
                if (soLoi > 0)
                    System.Diagnostics.Debug.WriteLine($"[InitToolTips] Có {soLoi} control không gán được tooltip (null hoặc lỗi).");
#endif
                _daKhoiTaoToolTip = true;
            }
            catch (Exception ex)
            {
                // Chặn crash toàn hệ thống UI và xuất log nếu cần
                System.Diagnostics.Debug.WriteLine($"[Lỗi InitToolTips]: {ex.Message}");
            }
        }
        private async void HienThongBaoStatus(string noiDung, Color? mauChu = null, int delayMs = 400)
        {
            if (toolStripStatusLabel1 == null) return;
            // Chốt danh tính phiên kích hoạt bằng Interlocked để thread-safe
            int currentSession = Interlocked.Increment(ref _statusLabelCounter);
            // Cấu hình UI và hiển thị
            toolStripStatusLabel1.ForeColor = mauChu ?? Color.FromArgb(40, 40, 40);
            toolStripStatusLabel1.Text = noiDung;
            toolStripStatusLabel1.Visible = true;
            // Đếm ngược luồng chạy ngầm không gây đóng băng UI
            await Task.Delay(delayMs);
            // Kiểm tra chốt chặn: Nếu trong lúc chờ, không có hàm nào khác đè lên thì mới ẩn
            if (currentSession == _statusLabelCounter && toolStripStatusLabel1 != null)
            {
                toolStripStatusLabel1.Text = string.Empty;
                toolStripStatusLabel1.Visible = false;
            }
        }
            //// BỔ SUNG: Chặn đứng lỗi nếu _menuMap chưa được khởi tạo
        private void LuuTuDongXoaVaoCSDL(string luaChon)
        {
            try
            {
                using var cn = new SqliteConnection(new SqliteConnectionStringBuilder { DataSource = _csdl3Path, Pooling = false }.ToString());
                cn.Open();
                Module_NhatKy.DamBaoBangTuDongXoa(cn);   // tạo bảng + đổi tên cột cũ (có dấu / sai tên) về "Chon_GiaiTri"
                using var cmdUpdate = cn.CreateCommand();
                cmdUpdate.CommandText = "UPDATE TuDong_XoaNhatKy SET Chon_GiaiTri=@luaChon WHERE ID=1";
                cmdUpdate.Parameters.AddWithValue("@luaChon", luaChon);
                int rowsAffected = cmdUpdate.ExecuteNonQuery();
                if (rowsAffected == 0)
                {
                    using var cmdInsert = cn.CreateCommand();
                    cmdInsert.CommandText = "INSERT INTO TuDong_XoaNhatKy (Chon_GiaiTri) VALUES (@luaChon)";
                    cmdInsert.Parameters.AddWithValue("@luaChon", luaChon);
                    cmdInsert.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[LuuTuDongXoaVaoCSDL] Lỗi: {ex.Message}");
            }
        }
        private string LoadTuDongXoaTuCSDL()
        {
            string luaChon = "Không xóa";
            try
            {
                using var cn = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(_csdl3Path));
                cn.Open();
                using var cmd = cn.CreateCommand();
                cmd.CommandText = "SELECT Chon_GiaiTri FROM TuDong_XoaNhatKy WHERE ID=1";
                var result = cmd.ExecuteScalar();
                if (result != null)
                    luaChon = result.ToString()!;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[LoadTuDongXoaTuCSDL] Lỗi: {ex.Message}");
            }
            return luaChon;
        }
        private void CheckBox1_ChoPhepGoiYTenTaiKhoan_CheckedChanged(object? sender, EventArgs e)
        {
            if (_isLoading) return;
            //_dataChanged = true;
            checkBox1_ChoPhepGoiYTenTaiKhoan.ForeColor =
                checkBox1_ChoPhepGoiYTenTaiKhoan.Checked ? Color.Green : Color.Red;
        }
        //Hỗ trợ lưu cấu hình xem hướng dẫn sử dụng vào SQLite
        private static void ApplySQLitePragma(SqliteConnection cn)
        {
            using var cmd = cn.CreateCommand();
            cmd.CommandText = @"
PRAGMA journal_mode=WAL;
PRAGMA synchronous=NORMAL;
PRAGMA foreign_keys=ON;
PRAGMA temp_store=MEMORY;
PRAGMA busy_timeout=15000;
";
            cmd.ExecuteNonQuery();
        }
        private string BuildConnectionString(string dbPath)
        {
            return new SqliteConnectionStringBuilder
            {
                DataSource = dbPath,
                Mode = SqliteOpenMode.ReadWriteCreate,
                Pooling = true,
                Cache = SqliteCacheMode.Private,
                DefaultTimeout = 15
            }.ToString();
        }
        public void LoadFromSQLite()
        {
            if (!File.Exists(_csdl2Path)) return;
            _isLoading = true;
            try
            {
                using var cn = new SqliteConnection(BuildConnectionString(_csdl2Path));
                cn.Open();
                ApplySQLitePragma(cn);
                //_pragmaInitialized = true;
                using var cmd = cn.CreateCommand();
                cmd.CommandText = "SELECT * FROM ThongTin WHERE ID = 1 LIMIT 1;";
                using var reader = cmd.ExecuteReader();
                if (!reader.Read()) return;
                // 1. Đọc dữ liệu từ DB ra biến tạm (Đã bổ sung thuộc tính SoLan)
                var data = new
                {
                    TenTD = SafeDecrypt(reader["TenTrungDoan"]),
                    TenTieuD = SafeDecrypt(reader["TenTieuDoan"]),
                    SoLan = SafeDecrypt(reader["SoLanChoPhepHienThi"]), // ĐÃ BỔ SUNG Ở ĐÂY
                    GoiYPass = SafeDecrypt(reader["ChoPhepGoiYMatKhau"]),
                    GoiYAnh = SafeDecrypt(reader["ChoPhepDupChuotVaoAnh_GoiYMatKhau"]),
                    // ⭐ ĐỌC RA TỪ CSDL
                    TenTDDong1 = SafeDecrypt(reader["textBox1_TenTrungDoanDong1"]),
                    KyHieuBC = SafeDecrypt(reader["KyHieuBaoCao"])
                };
                // Load Đối tượng (từ bảng PhienBan_DoiTuong)
                string doiTuong = string.Empty;
                using (var cmd2 = cn.CreateCommand())
                {
                    cmd2.CommandText = "SELECT DoiTuong FROM PhienBan_DoiTuong WHERE ID=1";
                    var dt = cmd2.ExecuteScalar();
                    doiTuong = dt != null ? SafeDecrypt(dt) : "";
                }
                // 2. Cập nhật UI an toàn
                if (IsDisposed || !IsHandleCreated) return;
                BeginInvoke(new Action(() =>
                {
                    if (IsDisposed) return;
                    // 1. TẠM GỠ SỰ KIỆN (Chặn việc nạp dữ liệu kích hoạt false trigger)
                    comboBox_DoiTuongPhanMem.TextChanged -= comboBox_DoiTuongPhanMem_TextChanged;
                    comboBox_SoLuongDongChoPhepHienThi.TextChanged -= OnDataChanged;
                    checkBox1_ChoPhepGoiYTenTaiKhoan.CheckedChanged -= CheckBox1_ChoPhepGoiYTenTaiKhoan_CheckedChanged;
                    checkBox1_ChoPhepDupChuotVaoAnhGoiYssaP.CheckedChanged -= checkBox1_ChoPhepDupChuotVaoAnhGoiYssaP_CheckedChanged;
                    // 2. GÁN DỮ LIỆU
                    textBox_TrungDoanCSCD.Text = data.TenTD;
                    comboBox_TenTieuDoan.Text = data.TenTieuD;
                    // ⭐ GÁN LÊN GIAO DIỆN
                    if (textBox1_TenTrungDoanDong1 != null) textBox1_TenTrungDoanDong1.Text = data.TenTDDong1;
                    if (textBox1_KyHieuBaoCao != null) textBox1_KyHieuBaoCao.Text = data.KyHieuBC;
                    // Xử lý đối tượng phần mềm an toàn
                    comboBox_DoiTuongPhanMem.Text = doiTuong;
                    _doiTuongBanDau = doiTuong; // Đảm bảo gán biến gốc ngay lập tức
                                                // 👉 CHÈN DÒNG NÀY VÀO ĐÂY: Cập nhật chữ trên nút lúc mở Form
                    CapNhatTenNutCaiDatTyLe();
                    if (!string.IsNullOrEmpty(data.SoLan))
                    {
                        if (comboBox_SoLuongDongChoPhepHienThi.Items.Contains(data.SoLan))
                            comboBox_SoLuongDongChoPhepHienThi.SelectedItem = data.SoLan;
                        else
                            comboBox_SoLuongDongChoPhepHienThi.Text = data.SoLan;
                    }
                    checkBox1_ChoPhepGoiYTenTaiKhoan.Checked = data.GoiYPass == "TRUE";
                    checkBox1_ChoPhepGoiYTenTaiKhoan.ForeColor = checkBox1_ChoPhepGoiYTenTaiKhoan.Checked ? Color.Green : Color.Red;
                    checkBox1_ChoPhepDupChuotVaoAnhGoiYssaP.Checked = data.GoiYAnh == "TRUE";
                    checkBox1_ChoPhepDupChuotVaoAnhGoiYssaP.ForeColor = checkBox1_ChoPhepDupChuotVaoAnhGoiYssaP.Checked ? Color.Green : Color.Red;
                    //_dataChanged = false;
                    // 3. MỞ LẠI SỰ KIỆN SAU KHI DỮ LIỆU ĐÃ ĐỊNH HÌNH
                    comboBox_DoiTuongPhanMem.TextChanged += comboBox_DoiTuongPhanMem_TextChanged;
                    comboBox_SoLuongDongChoPhepHienThi.TextChanged += OnDataChanged;
                    checkBox1_ChoPhepGoiYTenTaiKhoan.CheckedChanged += CheckBox1_ChoPhepGoiYTenTaiKhoan_CheckedChanged;
                    checkBox1_ChoPhepDupChuotVaoAnhGoiYssaP.CheckedChanged += checkBox1_ChoPhepDupChuotVaoAnhGoiYssaP_CheckedChanged;
                }));
                LoadKyHieuDonVi(cn);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[LOAD_ERROR] {ex.Message}");
            }
            finally
            {
                _isLoading = false;
            }
        }
        private void checkBox1_ChoPhepDupChuotVaoAnhGoiYssaP_CheckedChanged(object? sender, EventArgs e)
        {
            if (_isLoading) return; // Chặn không báo lỗi khi Form đang tự động load dữ liệu
            //_dataChanged = true;
            // Nếu người dùng vừa TICK chọn (bật tính năng)
            if (checkBox1_ChoPhepDupChuotVaoAnhGoiYssaP.Checked)
            {
                string thongBao = "Tùy vào môi trường sử dụng, bạn có chắc chắn tin cậy máy tính này\n" +
                    "để cho phép hiển thị mật khẩu khi đúp chuột vào Lô gô Cảnh sát cơ động không?\n\n" +
                    "CẢNH BÁO: Tính năng này có nguy cơ làm lộ mật khẩu nếu\n" +
                    "có người khác sử dụng chung máy tính.";
                // Gọi Form ảo xác nhận bảo mật với RichText
                bool rs = HienThiFormAo_XacNhanBaoMat("CẢNH BÁO BẢO MẬT", thongBao);
                if (!rs) // Nếu người dùng chọn Không/Hủy
                {
                    // Tạm thời ngắt sự kiện để code tự động bỏ tick mà không bị lặp vòng lặp
                    checkBox1_ChoPhepDupChuotVaoAnhGoiYssaP.CheckedChanged -= checkBox1_ChoPhepDupChuotVaoAnhGoiYssaP_CheckedChanged;
                    checkBox1_ChoPhepDupChuotVaoAnhGoiYssaP.Checked = false; // Ép trở lại trạng thái Tắt
                    checkBox1_ChoPhepDupChuotVaoAnhGoiYssaP.CheckedChanged += checkBox1_ChoPhepDupChuotVaoAnhGoiYssaP_CheckedChanged;
                }
            }
            // Cập nhật lại màu sắc Xanh/Đỏ của CheckBox
            checkBox1_ChoPhepDupChuotVaoAnhGoiYssaP.ForeColor = checkBox1_ChoPhepDupChuotVaoAnhGoiYssaP.Checked ? Color.Green : Color.Red;
        }
        #region FORM ẢO XÁC NHẬN BẢO MẬT (RICH TEXT)
        /// Dựng Form ảo chuyên hiển thị Cảnh báo bảo mật.  
        private bool HienThiFormAo_XacNhanBaoMat(string tieuDe, string noiDung)
        {
            bool dongY = false;
            using (var formAo = new FormAoBase())
            {
                formAo.Text = "Xác nhận bảo mật";
                formAo.Size = new System.Drawing.Size(800, 480);
                formAo.FormBorderStyle = FormBorderStyle.FixedDialog;
                formAo.MaximizeBox = false; formAo.MinimizeBox = false; formAo.ShowIcon = false;
                formAo.ShowInTaskbar = false;
                // --- 1. PANEL TIÊU ĐỀ ---
                var panelTop = new Krypton.Toolkit.KryptonPanel { Dock = DockStyle.Top, Height = 65, Padding = new Padding(25, 20, 20, 5) };
                panelTop.StateCommon.Color1 = System.Drawing.Color.White;
                var lblTitle = new Krypton.Toolkit.KryptonLabel { Text = tieuDe.ToUpper(), Dock = DockStyle.Fill, AutoSize = false };
                lblTitle.StateCommon.ShortText.Font = _fontTitle125Bold;
                lblTitle.StateCommon.ShortText.Color1 = System.Drawing.Color.FromArgb(198, 40, 40); // Tiêu đề Đỏ cảnh báo
                panelTop.Controls.Add(lblTitle);
                var separator = new Label { Height = 1, Dock = DockStyle.Top, BackColor = System.Drawing.Color.FromArgb(240, 200, 200), Margin = new Padding(0, 5, 0, 10) };
                // --- 2. PANEL NỘI DUNG (RICH TEXT BOX) ---
                var panelContent = new Krypton.Toolkit.KryptonPanel { Dock = DockStyle.Fill, Padding = new Padding(25, 15, 30, 20) };
                panelContent.StateCommon.Color1 = System.Drawing.Color.White;
                var picIcon = new PictureBox { Image = System.Drawing.SystemIcons.Warning.ToBitmap(), SizeMode = PictureBoxSizeMode.CenterImage, Size = new System.Drawing.Size(50, 50), Location = new System.Drawing.Point(25, 15) };
                // Sử dụng RichTextBox thay vì TextBox để cho phép tô màu nhiều loại trong cùng 1 câu
                var rtbContent = new Krypton.Toolkit.KryptonRichTextBox
                {
                    Text = noiDung.Replace("\n", Environment.NewLine),
                    ReadOnly = true,
                    WordWrap = true,
                    ScrollBars = RichTextBoxScrollBars.Vertical,
                    Location = new System.Drawing.Point(90, 15),
                    Width = formAo.Width - 130,
                    Height = panelContent.Height - 35,
                    Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
                };
                rtbContent.StateCommon.Back.Color1 = System.Drawing.Color.White;
                rtbContent.StateCommon.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.None;
                // Font gốc
                Font defaultFont = _fontContent115;
                Font boldFont = _fontContent115B;
                rtbContent.Font = defaultFont;
                rtbContent.ForeColor = System.Drawing.Color.FromArgb(40, 40, 40);
                // ĐỘNG CƠ TÔ MÀU CHỮ THÔNG MINH
                Action<string, Color, Font> HighlightText = (word, color, font) =>
                {
                    int startIndex = 0;
                    while (startIndex < rtbContent.TextLength)
                    {
                        int wordStartIndex = rtbContent.Text.IndexOf(word, startIndex, StringComparison.OrdinalIgnoreCase);
                        if (wordStartIndex != -1)
                        {
                            rtbContent.SelectionStart = wordStartIndex;
                            rtbContent.SelectionLength = word.Length;
                            rtbContent.SelectionColor = color;
                            rtbContent.SelectionFont = font;
                            startIndex = wordStartIndex + word.Length;
                        }
                        else break;
                    }
                };
                // --- GỌI CÁC TỪ KHÓA CẦN NHẤN MẠNH ---
                HighlightText("tin cậy", System.Drawing.Color.FromArgb(34, 139, 34), boldFont); // Xanh lá
                HighlightText("CẢNH BÁO:", System.Drawing.Color.FromArgb(198, 40, 40), boldFont); // Đỏ đậm
                HighlightText("lộ mật khẩu", System.Drawing.Color.FromArgb(198, 40, 40), boldFont); // Đỏ đậm
                HighlightText("hiển thị mật khẩu", System.Drawing.Color.FromArgb(211, 84, 0), boldFont); // Cam đậm
                // Xóa vết bôi đen
                rtbContent.SelectionStart = 0;
                rtbContent.SelectionLength = 0;
                // --- 3. PANEL NÚT ---
                var panelBottom = new Panel { Dock = DockStyle.Bottom, Height = 75, BackColor = System.Drawing.Color.WhiteSmoke };
                var btnYes = new Krypton.Toolkit.KryptonButton { Text = "Vẫn bật", Width = 140, Height = 42, DialogResult = DialogResult.Yes };
                btnYes.StateCommon.Content.ShortText.Font = _fontBtnBold;
                btnYes.StateCommon.Border.Rounding = 6;
                btnYes.Click += (s, ev) => dongY = true;
                var btnNo = new Krypton.Toolkit.KryptonButton { Text = "Hủy bỏ", Width = 140, Height = 42, DialogResult = DialogResult.No };
                btnNo.StateCommon.Content.ShortText.Font = _fontBtnBold;
                btnNo.StateCommon.Border.Rounding = 6;
                btnNo.Click += (s, ev) => dongY = false;
                int totalWidth = btnYes.Width + 20 + btnNo.Width;
                int startX = (formAo.Width - totalWidth) / 2;
                btnYes.Location = new System.Drawing.Point(startX, 16);
                btnNo.Location = new System.Drawing.Point(startX + btnYes.Width + 20, 16);
                panelBottom.Controls.Add(btnYes);
                panelBottom.Controls.Add(btnNo);
                panelContent.Controls.Add(picIcon);
                panelContent.Controls.Add(rtbContent);
                panelContent.Controls.Add(separator);
                rtbContent.BringToFront(); picIcon.BringToFront(); separator.SendToBack();
                formAo.Controls.Add(panelContent);
                formAo.Controls.Add(panelTop);
                formAo.Controls.Add(panelBottom);
                // An toàn tuyệt đối: Nhấn phím Enter hoặc Esc đều mặc định là "Hủy bỏ"
                formAo.AcceptButton = btnNo;
                formAo.CancelButton = btnNo;
                formAo.Shown += (s, ev) => btnNo.Focus(); // Bắt chuột tự focus vào nút Hủy Bỏ
                formAo.ShowDialog(this);
            }
            return dongY;
        }
        #endregion
        private readonly SemaphoreSlim _sqliteLock = new SemaphoreSlim(1, 1);
        private async Task<string> SaveToSQLiteAsync()
        {
            if (IsDisposed)
                return "Form đã đóng.";
            await _sqliteLock.WaitAsync();
            try
            {
                if (IsDisposed)
                    return "Form đã đóng.";
                var uiData = CaptureUIData();
                // SQLite là IO sync → KHÔNG cần Task.Run
                return SaveToSQLiteCore(uiData);
            }
            finally
            {
                _sqliteLock.Release();
            }
        }
        private string SaveToSQLiteCore(CauHinhData uiData)
        {
            if (uiData == null)
                return "Dữ liệu không hợp lệ.";
            Directory.CreateDirectory(
                Path.GetDirectoryName(_csdl2Path)!);
            // MỞ 1 KẾT NỐI DUY NHẤT
            using var cn =
                new SqliteConnection(
                    BuildConnectionString(_csdl2Path));
            cn.Open();
            ApplySQLitePragma(cn);
            using var tran = cn.BeginTransaction();
            try
            {
                // BỔ SUNG: BẢO ĐẢM BẢNG ĐƠN VỊ BAN HÀNH TỜ TRÌNH ĐÃ TỒN TẠI
                using (var cmdInit = cn.CreateCommand())
                {
                    cmdInit.Transaction = tran;
                    cmdInit.CommandText = @"
                CREATE TABLE IF NOT EXISTS ""DanhSach_DonViBanHanhToTrinh"" (
                    ""ID"" INTEGER NOT NULL,
                    ""TenDonVi"" TEXT,
                    PRIMARY KEY(""ID"" AUTOINCREMENT)
                );";
                    cmdInit.ExecuteNonQuery();
                }
                using (var cmd = cn.CreateCommand())
                {
                    cmd.Transaction = tran;
                    cmd.CommandText = @"INSERT INTO ThongTin(ID, TenTrungDoan, TenTieuDoan, SoLanChoPhepHienThi, ChoPhepGoiYMatKhau, ChoPhepDupChuotVaoAnh_GoiYMatKhau, textBox1_TenTrungDoanDong1, KyHieuBaoCao) VALUES(1, @TenTrungDoan, @TenTieuDoan, @SoLan, @GoiYPass, @GoiYAnh, @TenTDDong1, @KyHieuBC) ON CONFLICT(ID) DO UPDATE SET TenTrungDoan = excluded.TenTrungDoan, TenTieuDoan = excluded.TenTieuDoan, SoLanChoPhepHienThi = CASE WHEN excluded.SoLanChoPhepHienThi = '' THEN ThongTin.SoLanChoPhepHienThi ELSE excluded.SoLanChoPhepHienThi END, ChoPhepGoiYMatKhau = excluded.ChoPhepGoiYMatKhau, ChoPhepDupChuotVaoAnh_GoiYMatKhau = excluded.ChoPhepDupChuotVaoAnh_GoiYMatKhau, textBox1_TenTrungDoanDong1 = excluded.textBox1_TenTrungDoanDong1, KyHieuBaoCao = excluded.KyHieuBaoCao;";
                    cmd.Parameters.AddWithValue("@TenTrungDoan", SafeEncrypt(uiData.TenTrungDoan));
                    cmd.Parameters.AddWithValue("@TenTieuDoan", SafeEncrypt(uiData.TenTieuDoan));
                    cmd.Parameters.AddWithValue("@SoLan", SafeEncrypt(uiData.SoLanChoPhepHienThi));
                    cmd.Parameters.AddWithValue("@GoiYPass", SafeEncrypt(uiData.ChoPhepGoiYMatKhau));
                    cmd.Parameters.AddWithValue("@GoiYAnh", SafeEncrypt(uiData.ChoPhepDupChuotVaoAnh));
                    cmd.Parameters.AddWithValue("@TenTDDong1", SafeEncrypt(uiData.TenTrungDoanDong1));
                    cmd.Parameters.AddWithValue("@KyHieuBC", SafeEncrypt(uiData.KyHieuBaoCao));
                    cmd.ExecuteNonQuery();
                }
                // 2. GOM NHÓM CÁC BẢNG CẤU HÌNH NHỎ VÀO CHUNG GIAO DỊCH
                using (var cmdBatch = cn.CreateCommand())
                {
                    cmdBatch.Transaction = tran;
                    StringBuilder sqlBatch = new StringBuilder();
                    // Đối tượng phần mềm
                    sqlBatch.AppendLine("INSERT INTO PhienBan_DoiTuong (ID, DoiTuong) VALUES (1, @DoiTuong) ON CONFLICT(ID) DO UPDATE SET DoiTuong = excluded.DoiTuong;");
                    cmdBatch.Parameters.AddWithValue("@DoiTuong", SafeEncrypt(uiData.DoiTuongPhanMem));
                    // Ký hiệu đơn vị
                    sqlBatch.AppendLine("UPDATE KyHieu_DonVi SET KyHieu_TrungDoan = @k1, KyHieu_TieuDoan = @k2 WHERE ID = 1;");
                    cmdBatch.Parameters.AddWithValue("@k1", SafeEncrypt(uiData.KyHieuTrungDoan));
                    cmdBatch.Parameters.AddWithValue("@k2", SafeEncrypt(uiData.KyHieuTieuDoan));
                    // Chế độ xem hướng dẫn
                    sqlBatch.AppendLine("UPDATE CheDo_XemHuongDan SET CheDoXem_HuongDanSD = @cheDo WHERE ID = 1;");
                    cmdBatch.Parameters.AddWithValue("@cheDo", uiData.CheDoXemHuongDan);
                    // Sự kiện thoát
                    sqlBatch.AppendLine("UPDATE SuKien_ThoatPhanMem SET SuKien_DuocChon = @suKien WHERE ID = 1;");
                    cmdBatch.Parameters.AddWithValue("@suKien", Module_BaoMatAES.MaHoa(uiData.SuKienThoatPhanMem));
                    // Màu sắc Menu
                    sqlBatch.AppendLine("INSERT INTO MauSacMenuHeThong (ID, MauSacNguoiDungChon) VALUES (1, @mauMenu) ON CONFLICT(ID) DO UPDATE SET MauSacNguoiDungChon = excluded.MauSacNguoiDungChon;");
                    cmdBatch.Parameters.AddWithValue("@mauMenu", uiData.MauSacMenu);
                    // BỔ SUNG: LƯU ĐƠN VỊ BAN HÀNH TỜ TRÌNH (ID = 1, CÓ MÃ HÓA AES)
                    sqlBatch.AppendLine("INSERT INTO DanhSach_DonViBanHanhToTrinh (ID, TenDonVi) VALUES (1, @TenDonViBanHanh) ON CONFLICT(ID) DO UPDATE SET TenDonVi = excluded.TenDonVi;");
                    // Lấy dữ liệu từ TextBox và thực hiện mã hóa AES
                    string textGoc = kryptonTextBox1_DonViBanHanhToTrinh.Text ?? string.Empty;
                    string textDaMaHoa = Module_BaoMatAES.MaHoa(textGoc);
                    cmdBatch.Parameters.AddWithValue("@TenDonViBanHanh", textDaMaHoa);
                    cmdBatch.CommandText = sqlBatch.ToString();
                    cmdBatch.ExecuteNonQuery();
                }
                // Kiểu giao diện Form1_5_HeThong_KhungChinh - cùng giao dịch (bảng KieuGiaoDien_HeThong tự tạo nếu chưa có)
                Module_KieuGiaoDien.Ghi(cn, tran, uiData.KieuGiaoDien);
                Module_KieuIcon.Ghi(cn, tran, uiData.KieuIcon);
                // Năm hệ thống - cùng giao dịch (giá trị đã được KiemTraNamTruocKhiLuu chặn từ trước)
                bool coNam = Module_HeThong.ThuDocNam(uiData.NamHeThong, out int namLuu);
                if (coNam) Module_HeThong.GhiNamHeThong(cn, tran, namLuu);
                // 3. COMMIT
                tran.Commit();
                if (coNam) Module_HeThong.NhoNamHeThongVuaLuu(namLuu);
                CheckpointSQLite(cn);
                // Cập nhật RAM tĩnh lập tức để hệ thống khác nhận diện
                Module_MenuChuotPhai.MauHienTai = uiData.MauSacMenu;
                Module_LoiTatDesktop.CapNhatNgam();   // đổi chế độ / năm => đổi tên lối tắt ngoài Desktop
                return "Lưu cấu hình thành công!";
            }
            catch (SqliteException ex)
            {
                try
                {
                    tran?.Rollback();
                }
                catch
                {
                }
                return $"SQLite Error: {ex.Message}";
            }
            catch (Exception ex)
            {
                try
                {
                    tran?.Rollback();
                }
                catch
                {
                }
                return $"System Error: {ex.Message}";
            }
        }
        private async void kryptonButton_LuuThongTin_Click(object? sender, EventArgs e)
        {
            if (!KiemTraNamTruocKhiLuu()) return;
            string textBanDau = kryptonButton_LuuThongTin.Values.Text;
            Image? anhBanDau = kryptonButton_LuuThongTin.Values.Image;
            bool hoiApDungGiaoDien = false;
            try
            {
                kryptonButton_LuuThongTin.Enabled = false;
                kryptonButton_LuuThongTin.Values.Text = "Đang lưu...";
                kryptonButton_LuuThongTin.Values.Image = null;
                if (label1_ThongBaoThanhCong != null)
                {
                    label1_ThongBaoThanhCong.Visible = true;
                    label1_ThongBaoThanhCong.ForeColor = Color.Black;
                    label1_ThongBaoThanhCong.Text = "Đang ghi dữ liệu vào hệ thống...";
                }
                await Task.Delay(50); // Nhịp nghỉ UX
                string doiTuongMoi = comboBox_DoiTuongPhanMem.Text?.Trim() ?? "";
                bool daLuu = false;
                // Duy nhất CSDL3 vẫn lưu riêng để tránh lock file
                if (!string.IsNullOrWhiteSpace(comboBox1_TuDongXoaNhatKy.Text))
                    LuuTuDongXoaVaoCSDL(comboBox1_TuDongXoaNhatKy.Text.Trim());
                // 🚀 GỌI HÀM LƯU TỜ TRÌNH TẠI ĐÂY
                //Luu_DonViBanHanhToTrinh(kryptonTextBox1_DonViBanHanhToTrinh.Text);
                // 🚀 TẤT CẢ CÁC BẢNG TRONG CSDL2 ĐƯỢC GOM GỌN VÀO HÀM NÀY
                string thongBao = await SaveToSQLiteAsync();
                if (thongBao.Contains("thành công", StringComparison.OrdinalIgnoreCase))
                {
                    daLuu = true;
                    Module_NhatKy.GhiNhatKy(Module_TaiKhoan.TenTaiKhoan_RAM, "Lưu thông tin cài đặt đơn vị",
                        $"Tự động xóa nhật ký: {comboBox1_TuDongXoaNhatKy.Text.Trim()}");
                    if (label1_ThongBaoThanhCong != null)
                    {
                        label1_ThongBaoThanhCong.ForeColor = Color.DarkGreen;
                        label1_ThongBaoThanhCong.Text = "✔ Đã lưu thành công lúc " + DateTime.Now.ToString("HH:mm:ss");
                    }
                }
                else
                {
                    Module_NhatKy.GhiNhatKy(Module_TaiKhoan.TenTaiKhoan_RAM, "Lỗi lưu thông tin cài đặt đơn vị", thongBao);
                    if (label1_ThongBaoThanhCong != null)
                    {
                        label1_ThongBaoThanhCong.ForeColor = Color.Red;
                        label1_ThongBaoThanhCong.Text = "✘ Lưu thất bại!";
                    }
                    MessageBox.Show(thongBao, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                Module_HeThong.LayNamHeThong();
                Module_HeThong.LayTenDonViChuan(lamMoiTuCSDL: true);
                AnThongBaoSauDelay(20000);
                // Nút này cũng ghi toàn bộ tab 2 xuống CSDL => phải áp dụng ngay như "Lưu cấu hình"
                if (daLuu)
                {
                    ApDungCauHinhDaLuu(doiTuongMoi);
                    hoiApDungGiaoDien = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi phát sinh: " + ex.Message, Module_HeThong.TieuDe_Loi, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                kryptonButton_LuuThongTin.Values.Text = textBanDau;
                kryptonButton_LuuThongTin.Values.Image = anhBanDau;
                kryptonButton_LuuThongTin.Enabled = true;
            }
            if (hoiApDungGiaoDien && !IsDisposed)
            {
                Module_KieuIcon.ApDungNgay(comboBox_KieuIcon.Text);
                HoiDongPhanMemDeApDungGiaoDien();
            }
        }
        /// <summary>
        /// Gọi sau MỖI lần lưu thành công ("Lưu thông tin" và "Lưu cấu hình" đều ghi cả tab 1 + tab 2): báo cho những nơi đang
        /// giữ giá trị cũ áp dụng ngay trong phiên này. Các giá trị còn lại của tab 2 được đọc thẳng CSDL lúc dùng (gợi ý tên
        /// tài khoản / mật khẩu: Form1_1_HeThong_DangNhap; sự kiện thoát, chế độ xem hướng dẫn: Form1_5_HeThong_KhungChinh) nên không cần báo.
        /// </summary>
        private void ApDungCauHinhDaLuu(string doiTuongMoi)
        {
            Module_TaiKhoan.XoaBoDemPhienBan(); // PhienBan_DoiTuong vừa ghi -> bảng DanhSach/DanhSachTanBinh chọn lại ngay
            var formCha = Application.OpenForms.OfType<Form1_5_HeThong_KhungChinh>().FirstOrDefault();
            formCha?.ApDungMauMenu(comboBox_MauSacMenu.Text?.Trim());   // 9. Hiện đại: thanh menu trái đổi màu ngay
            formCha?.ApDungTuDongXoaNhatKy();                           // 5. trang Nhật ký đang giữ ngưỡng cũ
            Module_DonVi.KhoiTao();
            Module_ThongBao.ResetCacheSoDong();                         // 6. số dòng thông báo Trang chủ
            CapNhatTenNutCaiDatTyLe();
            // "Năm hiện tại" (tab 1)
            int namMoi = Module_HeThong.LayNamHeThong();
            if (namMoi != _namDangApDung)
            {
                Module_NhatKy.GhiNhatKy(Module_TaiKhoan.TenTaiKhoan_RAM, "Đổi năm hệ thống", $"{_namDangApDung} -> {namMoi}");
                _namDangApDung = namMoi;
                formCha?.ApDungNamHeThongMoi(namMoi);
            }
            if (string.Equals(doiTuongMoi, _doiTuongBanDau, StringComparison.Ordinal)) return;
            // 3. Đổi chế độ sử dụng
            _doiTuongBanDau = doiTuongMoi;
            Module_NhatKy.GhiNhatKy(Module_TaiKhoan.TenTaiKhoan_RAM, "Đổi đối tượng phần mềm", $"Chuyển đổi chế độ: {doiTuongMoi}");
            // Cửa sổ "Đơn vị đặc biệt" còn mở đang hiện danh sách của chế độ cũ (còn thay đổi chưa lưu thì nó tự hỏi)
            Application.OpenForms.OfType<Form6_12_CaiDat_BoQuaCanhBaoTyLe>().FirstOrDefault()?.Close();
            formCha?.CapNhatGiaoDienTheoPhienBan();
            Module_TaiKhoan.ThongBaoPhienBanThayDoi();
            var result = MessageBox.Show("Đã đổi đối tượng phần mềm thành công.\nBạn có muốn cập nhật danh sách đơn vị trực thuộc ngay không?", "Cập nhật danh sách", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes) FormManager.OpenModal<Form6_2_CaiDat_DanhSachDonVi>(this);
        }
        private async void kryptonButton_LuuCauHinh_Click(object? sender, EventArgs e)
        {
            string textBanDau = kryptonButton_LuuCauHinh.Values.Text;
            Image? anhBanDau = kryptonButton_LuuCauHinh.Values.Image;
            if (string.IsNullOrWhiteSpace(comboBox_SoLuongDongChoPhepHienThi.Text))
            {
                MessageBox.Show("Bạn chưa chọn số lượng dòng!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                comboBox_SoLuongDongChoPhepHienThi.Focus();
                return;
            }
            if (!KiemTraNamTruocKhiLuu()) return;
            // Các biến cần cho xử lý ngoài CSDL2
            string tuDongXoa = comboBox1_TuDongXoaNhatKy.Text?.Trim() ?? "";
            string thoiGianAnh = comboBox1_ThoiGianThayDoiAnh?.Text?.Trim() ?? "";
            string doiTuongMoi = comboBox_DoiTuongPhanMem.Text?.Trim() ?? "";
            kryptonButton_LuuCauHinh.Enabled = false;
            kryptonButton_LuuCauHinh.Values.Text = "Đang lưu...";
            kryptonButton_LuuCauHinh.Values.Image = null;
            bool hoiApDungGiaoDien = false;
            try
            {
                bool doiThoiGianAnh = false;
                // Xử lý các logic râu ria ngoài CSDL2
                await Task.Run(() =>
                {
                    if (!string.IsNullOrWhiteSpace(tuDongXoa))
                        LuuTuDongXoaVaoCSDL(tuDongXoa);
                    if (!string.IsNullOrWhiteSpace(thoiGianAnh))
                    {
                        doiThoiGianAnh = Module_HinhAnhTrangChu.DocCauHinhThoiGian() != thoiGianAnh;
                        Module_HinhAnhTrangChu.LuuCauHinhThoiGian(thoiGianAnh);
                    }
                });
                // 🚀 Cốt lõi: Cả hàm lưu được thu gọn vào đây
                string ketQua = await SaveToSQLiteAsync();
                if (ketQua.Contains("thành công", StringComparison.OrdinalIgnoreCase))
                {
                    HienThongBaoStatus("✔ Đã lưu cấu hình thành công!", Color.DarkGreen, 2000);
                    Module_NhatKy.GhiNhatKy(Module_TaiKhoan.TenTaiKhoan_RAM, "Lưu cấu hình phần mềm",
                        $"Tự động xóa nhật ký: {tuDongXoa} | Thời gian đổi ảnh: {thoiGianAnh} | Đối tượng: {doiTuongMoi}");
                    // 8. Chỉ khởi tạo lại khi đổi thời gian: gọi mỗi lần lưu làm ảnh trên thanh menu nhảy sang ảnh khác
                    if (doiThoiGianAnh) Application.OpenForms.OfType<Form1_5_HeThong_KhungChinh>().FirstOrDefault()?.KhoiTaoHeThongHinhNenAsync();
                    ApDungCauHinhDaLuu(doiTuongMoi);
                    hoiApDungGiaoDien = true;
                }
                else
                {
                    HienThongBaoStatus("✘ Lỗi lưu cấu hình!", Color.Red, 3000);
                    MessageBox.Show(ketQua, "Lỗi cơ sở dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[Lỗi kryptonButton_LuuCauHinh_Click] {ex}");
                try
                {
                    Module_NhatKy.GhiNhatKy(
                        Module_TaiKhoan.TenTaiKhoan_RAM,
                        "Lỗi nghiêm trọng khi lưu cấu hình",
                        ex.Message);
                }
                catch { }
                HienThongBaoStatus("✘ Lỗi hệ thống!", Color.Red, 3000);
                MessageBox.Show(
                    "Lỗi hệ thống: " + ex.Message,
                    Module_HeThong.TieuDe_Loi,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                kryptonButton_LuuCauHinh.Values.Text = textBanDau;
                kryptonButton_LuuCauHinh.Values.Image = anhBanDau;
                kryptonButton_LuuCauHinh.Enabled = true;
            }
            // Cuối cùng (sau mọi bước khác của lần lưu): đổi kiểu giao diện => hỏi đóng phần mềm để áp dụng.
            // Đặt SAU finally để nút đã trở lại bình thường (trước đây kẹt chữ "Đang lưu..." suốt lúc hộp hỏi đang mở).
            if (hoiApDungGiaoDien && !IsDisposed)
            {
                Module_KieuIcon.ApDungNgay(comboBox_KieuIcon.Text);
                HoiDongPhanMemDeApDungGiaoDien();
            }
        }
        // 🌟 HÀM MỚI: ĐẾM NGƯỢC VÀ ẨN THÔNG BÁO CỰC KỲ AN TOÀN
        private async void AnThongBaoSauDelay(int delayMs)
        {
            // Tăng biến đếm mỗi lần gọi để chốt danh tính cho phiên bấm này
            int currentCounter = Interlocked.Increment(ref _thongBaoCounter);
            // Chờ ngầm 20 giây mà không làm treo ứng dụng
            await Task.Delay(delayMs);
            // Chốt chặn: Chỉ ẩn đi nếu trong 20s qua người dùng KHÔNG bấm nút Lưu thêm lần nào nữa
            if (currentCounter == _thongBaoCounter && label1_ThongBaoThanhCong != null)
            {
                label1_ThongBaoThanhCong.Visible = false;
            }
        }
        private void CheckpointSQLite(SqliteConnection cn)
        {
            try
            {
                using var cmd = cn.CreateCommand();
                cmd.CommandText =
                    "PRAGMA wal_checkpoint(TRUNCATE);";
                cmd.ExecuteNonQuery();
            }
            catch
            {
                // Không cho checkpoint làm crash hệ thống
            }
        }
        private static string SafeEncrypt(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return "";
            var result = Module_BaoMatAES.MaHoa(value);
            return string.IsNullOrWhiteSpace(result)
                ? ""
                : result;
        }
        private static string SafeDecrypt(object input)
        {
            // 1. Kiểm tra sớm đầu vào: Nếu null hoặc rỗng thì trả về ngay
            string value = input?.ToString() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(value))
            {
                return string.Empty;
            }
            // 2. Thực hiện giải mã trong khối Try-Catch an toàn
            try
            {
                return Module_BaoMatAES.GiaiMaNhanDang(value);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[DECRYPT_ERROR] {ex}");
                // optional: log file production
                File.AppendAllText("crypto_error.log",
                    $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | {ex}\n");
                return string.Empty;
            }
        }
        private void comboBox_DoiTuongPhanMem_TextChanged(object? sender, EventArgs e)
        {
            if (_isLoading) return; // chặn khi load dữ liệu
            // Mới CHỌN, chưa lưu: chỉ đổi chữ các nút ngay trên trang này. Báo toàn phần mềm sau khi đã ghi CSDL
            // (ApDungCauHinhDaLuu) - báo ở đây thì các trang nạp lại đúng dữ liệu của chế độ cũ.
            CapNhatTenNutCaiDatTyLe();
        }
        //Nút o trang 2
        private void LoadComboBoxCauHinh()
        {
            if (comboBox_SoLuongDongChoPhepHienThi.Items.Count > 0) return;   // đã nạp rồi thì thôi
            var ds = new object[28];
            for (int i = 3; i <= 30; i++) ds[i - 3] = i.ToString("D2");
            comboBox_SoLuongDongChoPhepHienThi.Items.AddRange(ds);
        }
        //public static void LuuSuKienThoat(string luaChon)
        //{
            //string dbPath = Module_DanduongGPS.DuongDanCSDL2;
            //using var cn = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(dbPath));
            //cn.Open();
            //// Mã hóa giá trị trước khi lưu
            //string luaChonMaHoa = Module_BaoMatAES.MaHoa(luaChon);
            //// Update ID = 1 nếu có
            //using var cmdUpdate = cn.CreateCommand();
            //cmdUpdate.CommandText = "UPDATE SuKien_ThoatPhanMem SET SuKien_DuocChon = @luaChon WHERE ID = 1";
            //cmdUpdate.Parameters.AddWithValue("@luaChon", luaChonMaHoa);
            //int rowsAffected = cmdUpdate.ExecuteNonQuery();
            //// Nếu chưa có record với ID = 1 → insert mới (SQLite tự gán ID)
            //// 1️⃣ Tạo bảng nếu chưa tồn tại
            //// 2️⃣ Kiểm tra xem record ID = 1 có tồn tại không
                    //// Nếu không tồn tại → tạo record mới với giá trị mặc định "Thoát ngay" đã mã hóa
            //// 3️⃣ Lấy giá trị SuKien_DuocChon từ ID = 1
            //using var cmdLoad = cn.CreateCommand();
            //cmdLoad.CommandText = "SELECT SuKien_DuocChon FROM SuKien_ThoatPhanMem WHERE ID = 1";
            //var result = cmdLoad.ExecuteScalar();
            //// 4️⃣ Nếu null (không thể xảy ra) → trả về mặc định
            //if (result == null)
                //return "Thoát ngay";
            //// 5️⃣ Giải mã và trả về
            //return Module_BaoMatAES.GiaiMa(result.ToString());
        //}
        private bool KiemTraDayDuCSDL(out string thongBaoThieu)
        {
            thongBaoThieu = string.Empty;
            string thuMucDatabase = Path.Combine(AppContext.BaseDirectory, "Database");
            string[] tepBatBuoc = { "csdl1.db", "csdl2.db", "csdl3.db", "csdl4.db" };
            if (!Directory.Exists(thuMucDatabase)) { thongBaoThieu = "Không tìm thấy thư mục Database."; return false; }
            var danhSachThieu = new StringBuilder();
            foreach (var tep in tepBatBuoc) if (!File.Exists(Path.Combine(thuMucDatabase, tep))) danhSachThieu.AppendLine("- " + tep);
            if (danhSachThieu.Length > 0) { thongBaoThieu = "Hiện CSDL đang thiếu các tệp:\n\n" + danhSachThieu; return false; }
            return true;
        }
        /// <summary>
        /// Gợi ý: năm có tệp lưu trữ trong CSDL, năm đang cài, năm theo đồng hồ máy, năm liền trước / liền sau.
        /// Vẫn gõ tay được năm khác (KiemTraNamTruocKhiLuu chặn giá trị sai).
        /// </summary>
        private void NapDanhSachNam(int namChon)
        {
            int namMay = Module_HeThong.NamDuPhong();
            var cacNam = new SortedSet<int> { namChon - 1, namChon, namChon + 1, namMay - 1, namMay, namMay + 1 };
            try
            {
                string thuMuc = Module_DanduongGPS.ThuMucLichSuThiDua;
                if (Directory.Exists(thuMuc))
                    foreach (string tep in Directory.EnumerateFiles(thuMuc, "*_Nam*.db"))
                    {
                        string ten = Path.GetFileNameWithoutExtension(tep);
                        if (Module_HeThong.ThuDocNam(ten[(ten.LastIndexOf("_Nam", StringComparison.OrdinalIgnoreCase) + 4)..], out int nam))
                            cacNam.Add(nam);
                    }
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { Debug.WriteLine(ex.Message); }
            comboBox1_NamHienTai.BeginUpdate();
            comboBox1_NamHienTai.Items.Clear();
            comboBox1_NamHienTai.Items.AddRange(cacNam.Where(Module_HeThong.LaNamHopLe).Cast<object>().ToArray());
            comboBox1_NamHienTai.SelectedItem = namChon;
            comboBox1_NamHienTai.EndUpdate();
        }
        /// <summary>Ô "Năm hiện tại" cho gõ tay: chặn lưu giá trị sai (trước đây bị bỏ qua âm thầm hoặc ghi năm vô lý).</summary>
        private bool KiemTraNamTruocKhiLuu()
        {
            if (Module_HeThong.ThuDocNam(comboBox1_NamHienTai.Text, out _)) return true;
            tabControl1.SelectedTab = tabPage1;
            MessageBox.Show(this,
                $"Năm hiện tại \"{comboBox1_NamHienTai.Text}\" không hợp lệ.\nVui lòng nhập năm từ {Module_HeThong.NAM_NHO_NHAT} đến {Module_HeThong.NAM_LON_NHAT}.",
                "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            comboBox1_NamHienTai.Focus();
            return false;
        }
        private void thongTin_ToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            try
            {
                // Lấy chuỗi thông tin từ Module hệ thống
                string thongTin = Module_TaiKhoan.LayThongTinPhienBanVaToken();
                // Gọi Form ảo DataGrid chuyên dụng
                HienThiFormAo_ThongTinPhanMem_Luoi("Phiên bản và bản quyền", thongTin);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[Lỗi hiển thị thông tin phần mềm] {ex.Message}");
            }
        }
        private void HienThiFormAo_ThongTinPhanMem_Luoi(string tieuDe, string rawData)
            => Module_GiaoDienHopThongTin.HienPhienBan(this, tieuDe, rawData);   // giao diện xanh lá
        private bool FileDangMo(string path)
        {
            try
            {
                using (FileStream fs = new FileStream(
                    path,
                    FileMode.Open,
                    FileAccess.Read,
                    FileShare.None))
                {
                }
                return false;
            }
            catch (IOException)
            {
                return true;
            }
        }
        private void MoFileExcel()
        {
            try
            {
                string path = Module_DanduongGPS.DuongDanCSDL4ex;
                // = CHECK PATH =
                if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
                {
                    MessageBox.Show(
                        "Không tìm thấy tệp Excel!",
                        Module_HeThong.TieuDe_Loi,
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }
                // = CHECK FILE ĐANG MỞ =
                // KHÔNG tắt Excel thay người dùng: Excel có thể đang mở sổ tính khác chưa lưu (tắt cưỡng bức làm mất dữ liệu).
                // Nhờ người dùng tự lưu và đóng tệp này, rồi kiểm tra lại.
                while (FileDangMo(path))
                {
                    var rs = MessageBox.Show(
                        "Tệp Excel đang được mở (thường do Excel đang giữ tệp).\n\n" +
                        "Hãy LƯU và ĐÓNG tệp này trong Excel, sau đó bấm \"Thử lại\".\n" +
                        "Bấm \"Hủy\" nếu không muốn mở.",
                        "Thông báo",
                        MessageBoxButtons.RetryCancel,
                        MessageBoxIcon.Information);
                    if (rs != DialogResult.Retry)
                        return;
                }
                Process.Start(new ProcessStartInfo { FileName = path, UseShellExecute = true });
                Module_NhatKy.GhiNhatKy(Module_TaiKhoan.TenTaiKhoan_RAM, "Mở file Excel cấu hình", $"File: {Path.GetFileName(path)} | {DateTime.Now:dd-MM-yyyy HH:mm:ss}");
            }
            catch (Win32Exception)
            {
                MessageBox.Show("Không có ứng dụng mở file Excel (.xlsx).", "Thiếu phần mềm", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể mở tệp Excel\n" + ex.Message, Module_HeThong.TieuDe_Loi, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        public static class FormManager
        {
            public static void OpenModal<T>(Form parent)
                where T : Form, new()
            {
                if (parent == null || parent.IsDisposed)
                    return;
                try
                {
                    using (T child = new T())
                    {
                        child.StartPosition = FormStartPosition.CenterParent;
                        child.ShowInTaskbar = false;
                        child.FormBorderStyle = FormBorderStyle.FixedDialog;
                        child.MinimizeBox = false;
                        child.MaximizeBox = false;
                        child.ShowDialog(parent);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Không thể mở cửa sổ.\nChi tiết: " + ex.Message,
                        "Lỗi hệ thống",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }
        // Khai báo biến cấp class để theo dõi Form, tránh việc phải quét (query) UI liên tục
        private Form7_1_CongCu_SucKhoeCSDL? _form33CSDL = null;
        private bool _daNhungFormCauHinhVaoTab = false;
        private void tabControl1_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_isLoading) return;
            // ⭐ MỚI: TỰ ĐỘNG LOAD FORM KHI BẤM VÀO TAB "CƠ SỞ DỮ LIỆU"
            if (tabControl1.SelectedTab == tabPage3)
            {
                if (_form33CSDL == null || _form33CSDL.IsDisposed)
                {
                    tabPage3.Controls.Add(new Label
                    {
                        Name = "lblDangTaiCSDL",
                        Text = "Đang tải dữ liệu kiểm tra...",
                        AutoSize = true,
                        Location = new Point(20, 20),
                        ForeColor = Color.Blue,
                        Font = new Font(Module_HeThong.TenFontHeThong, 11F, FontStyle.Italic)
                    });
                    tabPage3.Update();   // vẽ ngay dòng chữ này trước khi dựng form nặng
                }
                BeginInvoke(new Action(TuDongNhungFormKiemTraCSDL));   // dựng form sau khi tab đã hiển thị
            }
            // CŨ: XỬ LÝ CHO TAB PAGE 4 (Giữ nguyên logic của anh)
            if (tabControl1.SelectedTab == tabPage4)
            {
                if (!_daNhungFormCauHinhVaoTab)
                {
                    try
                    {
                        // Tạm dừng vẽ UI để nhúng Form không bị chớp giật
                        tabPage4.SuspendLayout();
                        // Gọi hàm nhúng chuyên dụng
                        Module_TrangThaiHeThong.NhungFormVaoTabPage(tabPage4);
                        _daNhungFormCauHinhVaoTab = true; // Đánh dấu đã load
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine("Lỗi nhúng form cấu hình: " + ex.Message);
                    }
                    finally
                    {
                        // Cho phép vẽ lại
                        tabPage4.ResumeLayout();
                    }
                }
            }
        }
        private void LoadKyHieuDonVi(SqliteConnection cn)
        {
            try
            {
                using (var cmdTaoBang = cn.CreateCommand())
                {
                    cmdTaoBang.CommandText = @"
                CREATE TABLE IF NOT EXISTS KyHieu_DonVi (
                    ID INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    KyHieu_TrungDoan TEXT,
                    KyHieu_TieuDoan TEXT
                );";
                    cmdTaoBang.ExecuteNonQuery();
                }
                // ⭐ Đảm bảo luôn có dòng ID=1 (Trống cũng được) để UPSERT phía sau hoạt động trơn tru
                using (var cmdInit = cn.CreateCommand())
                {
                    cmdInit.CommandText = "INSERT OR IGNORE INTO KyHieu_DonVi (ID, KyHieu_TrungDoan, KyHieu_TieuDoan) VALUES (1, '', '');";
                    cmdInit.ExecuteNonQuery();
                }
                using (var cmd = cn.CreateCommand())
                {
                    cmd.CommandText = "SELECT KyHieu_TrungDoan, KyHieu_TieuDoan FROM KyHieu_DonVi WHERE ID = 1";
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            // Lấy ra và giải mã AES ngay lập tức
                            comboBox_KyHieu_TenTrungDoan.Text = SafeDecrypt(reader["KyHieu_TrungDoan"]);
                            comboBox_KyHieu_TenTieuDoan.Text = SafeDecrypt(reader["KyHieu_TieuDoan"]);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Lỗi LoadKyHieuDonVi: {ex.Message}");
            }
        }
        // ------------------------------- 5. ĐỔ LÊN GIAO DIỆN (CHẠY TRÊN UI, KHÔNG I/O) -----------
        private void ApDanhSachKyHieuChung(DuLieuKhoiTao d)
        {
            if (comboBox_KyHieu_TenTrungDoan == null) return;
            try
            {
                comboBox_KyHieu_TenTrungDoan.BeginUpdate();
                string giaTriKyHieuCu = comboBox_KyHieu_TenTrungDoan.Text;
                comboBox_KyHieu_TenTrungDoan.Items.Clear();
                string[] danhSachKyHieuCung = { "E01", "E02", "E03", "E04", "E05", "E06", "E07", "E08", "E09", "E10" };
                var daCo = new HashSet<string>(danhSachKyHieuCung);
                comboBox_KyHieu_TenTrungDoan.Items.AddRange(danhSachKyHieuCung);
                foreach (var (_, kyHieuDec) in d.DonVi)
                {
                    if (!string.IsNullOrWhiteSpace(kyHieuDec) && daCo.Add(kyHieuDec))
                        comboBox_KyHieu_TenTrungDoan.Items.Add(kyHieuDec);
                }
                if (!string.IsNullOrWhiteSpace(giaTriKyHieuCu))
                {
                    if (!comboBox_KyHieu_TenTrungDoan.Items.Contains(giaTriKyHieuCu))
                        comboBox_KyHieu_TenTrungDoan.Items.Add(giaTriKyHieuCu);
                    comboBox_KyHieu_TenTrungDoan.Text = giaTriKyHieuCu;
                }
                else
                {
                    comboBox_KyHieu_TenTrungDoan.SelectedIndex = -1;
                    comboBox_KyHieu_TenTrungDoan.Text = string.Empty;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[ApDanhSachKyHieuChung Error]: " + ex.Message);
            }
            finally
            {
                comboBox_KyHieu_TenTrungDoan.EndUpdate();
            }
        }
        private void ApDanhSachDonViVaKyHieu(DuLieuKhoiTao d)
        {
            if (comboBox_TenTieuDoan == null || comboBox_KyHieu_TenTieuDoan == null) return;
            string csdl2Path = _csdl2Path;
            if (string.IsNullOrWhiteSpace(csdl2Path) || !File.Exists(csdl2Path)) return;
            try
            {
                comboBox_TenTieuDoan.BeginUpdate();
                comboBox_KyHieu_TenTieuDoan.BeginUpdate();
                comboBox_TenTieuDoan.SelectedIndexChanged -= ComboBox_TenTieuDoan_SelectedIndexChanged;
                comboBox_KyHieu_TenTieuDoan.SelectedIndexChanged -= ComboBox_KyHieu_TenTieuDoan_SelectedIndexChanged;
                string giaTriTenCu = comboBox_TenTieuDoan.Text;
                string giaTriKyHieuCu = comboBox_KyHieu_TenTieuDoan.Text;
                comboBox_TenTieuDoan.Items.Clear();
                comboBox_KyHieu_TenTieuDoan.Items.Clear();
                _dictTenToKyHieu.Clear();
                _dictKyHieuToTen.Clear();
                if (!d.CoBangDonVi)
                {
                    // Giữ đúng hành vi gốc (return sớm, chưa cắm lại sự kiện)
                    comboBox_TenTieuDoan.Text = giaTriTenCu;
                    comboBox_KyHieu_TenTieuDoan.Text = giaTriKyHieuCu;
                    return;
                }
                var daCoTen = new HashSet<string>();
                var daCoKyHieu = new HashSet<string>();
                foreach (var (tenDec, kyHieuDec) in d.DonVi)
                {
                    if (!string.IsNullOrWhiteSpace(tenDec) && daCoTen.Add(tenDec))
                        comboBox_TenTieuDoan.Items.Add(tenDec);
                    if (!string.IsNullOrWhiteSpace(kyHieuDec) && daCoKyHieu.Add(kyHieuDec))
                        comboBox_KyHieu_TenTieuDoan.Items.Add(kyHieuDec);
                    if (!string.IsNullOrWhiteSpace(tenDec) && !string.IsNullOrWhiteSpace(kyHieuDec))
                    {
                        _dictTenToKyHieu[tenDec] = kyHieuDec;
                        if (!_dictKyHieuToTen.ContainsKey(kyHieuDec))
                            _dictKyHieuToTen[kyHieuDec] = tenDec;
                    }
                }
                if (!string.IsNullOrWhiteSpace(giaTriTenCu) && comboBox_TenTieuDoan.Items.Contains(giaTriTenCu))
                    comboBox_TenTieuDoan.Text = giaTriTenCu;
                else if (comboBox_TenTieuDoan.Items.Count > 0)
                    comboBox_TenTieuDoan.SelectedIndex = 0;
                if (!string.IsNullOrWhiteSpace(giaTriKyHieuCu) && comboBox_KyHieu_TenTieuDoan.Items.Contains(giaTriKyHieuCu))
                    comboBox_KyHieu_TenTieuDoan.Text = giaTriKyHieuCu;
                else if (comboBox_KyHieu_TenTieuDoan.Items.Count > 0)
                    comboBox_KyHieu_TenTieuDoan.SelectedIndex = 0;
                comboBox_TenTieuDoan.SelectedIndexChanged += ComboBox_TenTieuDoan_SelectedIndexChanged;
                comboBox_KyHieu_TenTieuDoan.SelectedIndexChanged += ComboBox_KyHieu_TenTieuDoan_SelectedIndexChanged;
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[ApDanhSachDonViVaKyHieu Error]: " + ex.Message);
            }
            finally
            {
                comboBox_TenTieuDoan.EndUpdate();
                comboBox_KyHieu_TenTieuDoan.EndUpdate();
            }
        }
        private string? _kieuGiaoDienDaHoi;   // kiểu đã hỏi và người dùng chọn "Không" -> lưu lại cùng kiểu không hỏi lặp
        /// <summary>
        /// Kiểu giao diện vừa lưu khác kiểu Form1_5_HeThong_KhungChinh đang dùng (Form1_5_HeThong_KhungChinh chỉ dựng giao diện 1 lần lúc khởi động) => hỏi người dùng:
        ///  - Có   : đóng hẳn phần mềm rồi TỰ MỞ LẠI (Module_KhoiDongLai; dữ liệu đã lưu + commit xong trước khi hỏi).
        ///  - Không: tiếp tục làm việc với giao diện hiện tại; giao diện mới tự áp dụng ở lần mở phần mềm sau.
        /// </summary>
        private void HoiDongPhanMemDeApDungGiaoDien()
        {
            string kieuMoi = Module_KieuGiaoDien.ChuanHoa(comboBox_KieuGiaoDien.Text);
            string? dangDung = Module_KieuGiaoDien.DangApDung;
            if (dangDung == null || dangDung == kieuMoi) { _kieuGiaoDienDaHoi = null; return; }
            if (_kieuGiaoDienDaHoi == kieuMoi) return;
            Module_NhatKy.GhiNhatKy(Module_TaiKhoan.TenTaiKhoan_RAM, "Đổi kiểu giao diện", $"{dangDung} -> {kieuMoi}");
            var traLoi = MessageBox.Show(this,
                $"Đã lưu giao diện \"{kieuMoi}\".\nKhởi động lại để áp dụng ngay? (Chọn Không để áp dụng lần sau.)",
                "Áp dụng giao diện mới",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);
            if (traLoi != DialogResult.Yes)
            {
                _kieuGiaoDienDaHoi = kieuMoi;
                HienThongBaoStatus($"Giao diện \"{kieuMoi}\" sẽ áp dụng ở lần mở phần mềm sau.", Color.DarkGreen, 3000);
                return;
            }
            Module_NhatKy.GhiNhatKy(Module_TaiKhoan.TenTaiKhoan_RAM, "Khởi động lại để áp dụng giao diện", $"Giao diện mới: {kieuMoi}");
            try { Module_HuongDanSuDung.DongCuaSoHuongDanKhiThoat(); } catch { }   // như nhánh thoát của Form1_5_HeThong_KhungChinh
            // Mở bản mới (chờ bản này thoát hẳn mới khởi động) rồi thoát dứt khoát: không đi qua FormClosing của Form1_5_HeThong_KhungChinh
            // (chế độ "Trở về form đăng nhập" sẽ chặn việc đóng), ghi nốt nhật ký rồi kết thúc tiến trình
            Module_KhoiDongLai.KhoiDongLaiPhanMem();
        }
        private void ApCauHinhChung(DuLieuKhoiTao d)
        {
            // Gốc nạp tĩnh 2 combo này ngay cả khi chưa đọc được dữ liệu -> giữ nguyên
            // Bổ sung màu còn thiếu (kể cả khi Designer chỉ có danh sách cũ 4 màu)
            if (!Module_KieuGiaoDien.LaCoDien(Module_KieuGiaoDien.DangApDung ?? Module_KieuGiaoDien.DocChiDoc()))
            {
                // Kiểu Hiện đại: đủ bộ màu của thanh menu trái (gồm 6 màu cũ + màu mới), "Mặc định" = màu tím than hiện tại
                comboBox_MauSacMenu.BeginUpdate();
                try
                {
                    comboBox_MauSacMenu.Items.Clear();
                    foreach (string mau in Module_SidebarHienDai.DanhSachMau) comboBox_MauSacMenu.Items.Add(mau);
                }
                finally { comboBox_MauSacMenu.EndUpdate(); }
            }
            else
                foreach (string mau in new[] { "Mặc định", "Xanh lá", "Xanh dương", "Xám trắng", "Hồng cánh sen", "Tím nhạt" })
                    if (!comboBox_MauSacMenu.Items.Contains(mau)) comboBox_MauSacMenu.Items.Add(mau);
            if (comboBox1_ChonSuKienThoat.Items.Count == 0)
                comboBox1_ChonSuKienThoat.Items.AddRange(new object[] { "Thoát ngay", "Đóng về khay hệ thống" });
            foreach (string kieu in Module_KieuGiaoDien.DanhSach)
                if (!comboBox_KieuGiaoDien.Items.Contains(kieu)) comboBox_KieuGiaoDien.Items.Add(kieu);
            comboBox_KieuGiaoDien.SelectedItem = Module_KieuGiaoDien.ChuanHoa(d.KieuGiaoDien);
            if (comboBox_KieuIcon.Items.Count == 0) comboBox_KieuIcon.Items.AddRange(Module_KieuIcon.DanhSach);
            comboBox_KieuIcon.SelectedItem = Module_KieuIcon.ChuanHoa(d.KieuIcon);
            // Đọc cấu hình lỗi vẫn phải chọn đúng năm đang dùng, nếu không bấm Lưu sẽ đè bằng năm của đồng hồ máy
            _namDangApDung = d.Nam ?? Module_HeThong.LayNamHeThong();
            NapDanhSachNam(_namDangApDung);
            if (!d.CoCauHinh) return;
            comboBox1_XemHuongDanSuDung.SelectedItem =
                comboBox1_XemHuongDanSuDung.Items.Contains(d.CheDoXem) ? d.CheDoXem : "Chế độ web";
            comboBox_MauSacMenu.SelectedItem =
                comboBox_MauSacMenu.Items.Contains(d.MauMenu) ? d.MauMenu : "Mặc định";
            if (d.SuKienThoat != null)
                comboBox1_ChonSuKienThoat.Text = d.SuKienThoat;
            else
                comboBox1_ChonSuKienThoat.SelectedIndex = 0;
            // (Gốc LoadKyHieuDonVi trong LoadFromSQLite đọc lại đúng 2 giá trị này -> chỉ gán 1 lần)
            comboBox_KyHieu_TenTrungDoan.Text = d.KyHieuTrungDoan;
            comboBox_KyHieu_TenTieuDoan.Text = d.KyHieuTieuDoan;
        }
        private void ApThongTinTuCSDL(DuLieuKhoiTao d)
        {
            // Tương đương LoadFromSQLite(): _isLoading = true ... finally _isLoading = false
            _isLoading = true;
            try
            {
                if (!d.CoThongTin) return;
                if (IsDisposed || !IsHandleCreated) return;
                // Gán NGAY (trước đây qua BeginInvoke nên trang vẽ xong rồi các ô tab 1/2 mới hiện chữ)
                comboBox_DoiTuongPhanMem.TextChanged -= comboBox_DoiTuongPhanMem_TextChanged;
                comboBox_SoLuongDongChoPhepHienThi.TextChanged -= OnDataChanged;
                checkBox1_ChoPhepGoiYTenTaiKhoan.CheckedChanged -= CheckBox1_ChoPhepGoiYTenTaiKhoan_CheckedChanged;
                checkBox1_ChoPhepDupChuotVaoAnhGoiYssaP.CheckedChanged -= checkBox1_ChoPhepDupChuotVaoAnhGoiYssaP_CheckedChanged;
                textBox_TrungDoanCSCD.Text = d.TenTD;
                comboBox_TenTieuDoan.Text = d.TenTieuD;
                if (textBox1_TenTrungDoanDong1 != null) textBox1_TenTrungDoanDong1.Text = d.TenTDDong1;
                if (textBox1_KyHieuBaoCao != null) textBox1_KyHieuBaoCao.Text = d.KyHieuBC;
                comboBox_DoiTuongPhanMem.Text = d.DoiTuong;
                _doiTuongBanDau = d.DoiTuong;
                CapNhatTenNutCaiDatTyLe();
                if (!string.IsNullOrEmpty(d.SoLan))
                {
                    if (comboBox_SoLuongDongChoPhepHienThi.Items.Contains(d.SoLan))
                        comboBox_SoLuongDongChoPhepHienThi.SelectedItem = d.SoLan;
                    else
                        comboBox_SoLuongDongChoPhepHienThi.Text = d.SoLan;
                }
                checkBox1_ChoPhepGoiYTenTaiKhoan.Checked = d.GoiYPass == "TRUE";
                checkBox1_ChoPhepGoiYTenTaiKhoan.ForeColor = checkBox1_ChoPhepGoiYTenTaiKhoan.Checked ? Color.Green : Color.Red;
                checkBox1_ChoPhepDupChuotVaoAnhGoiYssaP.Checked = d.GoiYAnh == "TRUE";
                checkBox1_ChoPhepDupChuotVaoAnhGoiYssaP.ForeColor = checkBox1_ChoPhepDupChuotVaoAnhGoiYssaP.Checked ? Color.Green : Color.Red;
                //_dataChanged = false;
                comboBox_DoiTuongPhanMem.TextChanged += comboBox_DoiTuongPhanMem_TextChanged;
                comboBox_SoLuongDongChoPhepHienThi.TextChanged += OnDataChanged;
                checkBox1_ChoPhepGoiYTenTaiKhoan.CheckedChanged += CheckBox1_ChoPhepGoiYTenTaiKhoan_CheckedChanged;
                checkBox1_ChoPhepDupChuotVaoAnhGoiYssaP.CheckedChanged += checkBox1_ChoPhepDupChuotVaoAnhGoiYssaP_CheckedChanged;
            }
            finally
            {
                _isLoading = false;
            }
        }
        private static Form1_3_HeThong_QuenMatKhau? _cachedQuenMatKhau;
        private void quenMatKhauAd_ToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            // 2. Kiểm tra nếu Form chưa từng mở, hoặc đã lỡ bị Hủy (Dispose) thì mới tạo mới
            if (_cachedQuenMatKhau == null || _cachedQuenMatKhau.IsDisposed)
            {
                _cachedQuenMatKhau = new Form1_3_HeThong_QuenMatKhau();
                _cachedQuenMatKhau.StartPosition = FormStartPosition.CenterParent;
            }
            // 3. Gọi Form lên (Không dùng 'using' nữa để Form sống sót sau khi đóng)
            DialogResult result = _cachedQuenMatKhau.ShowDialog(this);
            // 4. Xử lý kịch bản bảo mật
            if (result == DialogResult.Abort)
            {
                Module_ThoatAnToan.ThoatDutKhoat(); // Thoát khẩn cấp nếu sai quá 3 lần (Application.Exit có thể lỗi/bị Form1_5_HeThong_KhungChinh chặn)
            }
        }
        // ===== Giảm chớp: bật DoubleBuffered cho container (không đụng TabControl/Krypton/ComboBox) =====
        private void TuDongNhungFormKiemTraCSDL()
        {
            try
            {
                if (_form33CSDL == null || _form33CSDL.IsDisposed)
                {
                    tabPage3.SuspendLayout();
                    _form33CSDL = new Form7_1_CongCu_SucKhoeCSDL
                    {
                        Text = "Kiểm tra cơ sở dữ liệu",
                        TopLevel = false,
                        FormBorderStyle = FormBorderStyle.None,
                        Dock = DockStyle.Fill
                    };
                    _form33CSDL.FormClosed += (s, ev) =>
                    {
                        if (_form33CSDL != null)
                        {
                            if (tabPage3.Controls.Contains(_form33CSDL))
                                tabPage3.Controls.Remove(_form33CSDL);
                            _form33CSDL.Dispose();
                            _form33CSDL = null;
                        }
                    };
                    tabPage3.Controls.Add(_form33CSDL);
                    tabPage3.ResumeLayout();
                }
                if (!_form33CSDL.Visible)
                    _form33CSDL.Show();
                _form33CSDL.BringToFront();
                // Xóa nhãn "Đang tải..." sau khi form đã nhúng xong
                Control? lbl = tabPage3.Controls["lblDangTaiCSDL"];
                if (lbl != null)
                {
                    tabPage3.Controls.Remove(lbl);
                    lbl.Dispose();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Không thể tải giao diện kiểm tra cơ sở dữ liệu.\nChi tiết: {ex.Message}",
                    "Lỗi hệ thống",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        //private void ToiUuControl(Control control)
        //{
            //if (control == null) return;
            //control.SuspendLayout();
            //// Bật DoubleBuffer cho mọi control
        #region CÁC SỰ KIỆN GIAO DIỆN (EVENTS)
        private void kryptonButton1_CaiDatFileExcel_Click(object sender, EventArgs e)
        {
            try
            {
                string msg =
                    "Do mỗi máy tính có tỷ lệ màn hình và độ phân giải khác nhau, việc định dạng\n" +
                    "trang in Excel có thể bị tràn hoặc hiển thị chưa phù hợp.\n\n" +
                    "Chức năng này cho phép Quản trị viên điều chỉnh kích thước trang của các\n" +
                    "Sheet nhằm tối ưu hiển thị cho từng thiết bị.\n\n" +
                    "⚠️ LƯU Ý QUAN TRỌNG:\n" +
                    "  • Chỉ thay đổi kích thước trang (Page Setup / Scale).\n" +
                    "  • Tuyệt đối KHÔNG chỉnh sửa nội dung dữ liệu bên trong.\n" +
                    "  • Việc thay đổi nội dung sai quy cách có thể gây sai lệch hệ thống.\n\n" +
                    "Hệ thống sẽ yêu cầu xác thực quyền Admin.\n" +
                    $"{Module_HeThong.Tu_Dong_Chi} có muốn tiếp tục không?";
                if (!HienThiFormAo_XacNhan(
                    "CẤU HÌNH HIỂN THỊ EXCEL",
                    msg))
                {
                    return;
                }
                using (var frm = new Form1_4_HeThong_XacMinhAdmin())
                {
                    frm.StartPosition = FormStartPosition.CenterParent;
                    if (frm.ShowDialog(this) == DialogResult.OK)
                    {
                        MoFileExcel();
                    }
                }
            }
            catch (Exception ex)
            {
                HienThiFormAo_Loi(
                    "LỖI MỞ EXCEL",
                    ex.Message);
            }
        }
        #endregion
        #region FORM ẢO ENTERPRISE TỐI ƯU HIỆU SUẤT
        private FormAoBase TaoFormAoCoBan(
            string titleText,
            Size formSize)
        {
            var formAo = new FormAoBase
            {
                Text = titleText,
                Size = formSize,
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                ShowIcon = false,
                ShowInTaskbar = false,
                KeyPreview = true,
                TopMost = true
            };
            formAo.SuspendLayout();
            return formAo;
        }
        private KryptonPanel TaoPanelTop(
            string tieuDe,
            Color mauChu)
        {
            var panelTop = new KryptonPanel
            {
                Dock = DockStyle.Top,
                Height = 65,
                Padding = new Padding(25, 20, 20, 5)
            };
            panelTop.StateCommon.Color1 = Color.White;
            var lblTitle = new KryptonLabel
            {
                Text = tieuDe.ToUpper(),
                Dock = DockStyle.Fill,
                AutoSize = false
            };
            lblTitle.StateCommon.ShortText.Font =
                _fontTitle10Bold;
            lblTitle.StateCommon.ShortText.Color1 = mauChu;
            panelTop.Controls.Add(lblTitle);
            return panelTop;
        }
        private KryptonPanel TaoPanelNoiDung()
        {
            var panelContent = new KryptonPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20, 15, 25, 20)
            };
            panelContent.StateCommon.Color1 = Color.White;
            return panelContent;
        }
        private KryptonTextBox TaoTextNoiDung(
            string noiDung,
            Point location,
            Size size)
        {
            var txtContent = new KryptonTextBox
            {
                Text = noiDung,
                ReadOnly = true,
                Multiline = true,
                WordWrap = true,
                ScrollBars = ScrollBars.Vertical,
                Location = location,
                Size = size,
                Anchor = AnchorStyles.Top |
                         AnchorStyles.Bottom |
                         AnchorStyles.Left |
                         AnchorStyles.Right,
                TabStop = false
            };
            txtContent.StateCommon.Back.Color1 = Color.White;
            txtContent.StateCommon.Border.DrawBorders =
                PaletteDrawBorders.None;
            txtContent.StateCommon.Content.Font =
                _fontContent105;
            txtContent.StateCommon.Content.Color1 =
                Color.FromArgb(40, 40, 40);
            txtContent.StateCommon.Content.Padding =
                new Padding(0);
            return txtContent;
        }
        private PictureBox TaoIcon(
            Bitmap bmp,
            Point location)
        {
            return new PictureBox
            {
                Image = bmp,
                SizeMode = PictureBoxSizeMode.CenterImage,
                Size = new Size(50, 50),
                Location = location
            };
        }
        private Panel TaoPanelBottom(int height = 60)
        {
            return new Panel
            {
                Dock = DockStyle.Bottom,
                Height = height,
                BackColor = Color.WhiteSmoke
            };
        }
        private KryptonButton TaoButton(
            string text,
            Size size,
            DialogResult result)
        {
            var btn = new KryptonButton
            {
                Text = text,
                Size = size,
                DialogResult = result
            };
            btn.StateCommon.Content.ShortText.Font =
                _fontBtnBold;
            btn.StateCommon.Border.Rounding = 6;
            return btn;
        }
        private void HienThiFormAo_ThongTin(
            string tieuDe,
            string noiDung)
        {
            string nd = noiDung.Replace("\n", Environment.NewLine);
            using (var formAo = TaoFormAoCoBan(
                "Thông báo hệ thống",
                new Size(740, 420)))
            {
                var panelTop = TaoPanelTop(
                    tieuDe,
                    Color.FromArgb(0, 82, 155));
                var panelContent = TaoPanelNoiDung();
                var picIcon = TaoIcon(
                    SystemIcons.Information.ToBitmap(),
                    new Point(20, 15));
                var txtContent = TaoTextNoiDung(
                    nd,
                    new Point(80, 15),
                    new Size(620, 300));
                var panelBottom = TaoPanelBottom();
                var btnClose = TaoButton(
                    "Đã hiểu",
                    new Size(120, 35),
                    DialogResult.OK);
                btnClose.Location =
                    new Point((formAo.Width - btnClose.Width) / 2, 12);
                panelBottom.Controls.Add(btnClose);
                panelContent.Controls.Add(picIcon);
                panelContent.Controls.Add(txtContent);
                formAo.Controls.Add(panelContent);
                formAo.Controls.Add(panelTop);
                formAo.Controls.Add(panelBottom);
                formAo.AcceptButton = btnClose;
                formAo.CancelButton = btnClose;
                formAo.ResumeLayout(false);
                formAo.Shown += (s, e) =>
                {
                    btnClose.Focus();
                };
                formAo.ShowDialog(this);
            }
        }
        private bool HienThiFormAo_XacNhan(
            string tieuDe,
            string noiDung)
        {
            string nd = noiDung.Replace("\n", Environment.NewLine);
            bool dongY = false;
            using (var formAo = TaoFormAoCoBan(
                "Xác nhận thao tác",
                new Size(850, 620)))
            {
                var panelTop = TaoPanelTop(
                    tieuDe,
                    Color.FromArgb(0, 82, 155));
                var panelContent = TaoPanelNoiDung();
                var picIcon = TaoIcon(
                    SystemIcons.Question.ToBitmap(),
                    new Point(25, 15));
                var txtContent = TaoTextNoiDung(
                    nd,
                    new Point(90, 15),
                    new Size(700, 470));
                var panelBottom = TaoPanelBottom(75);
                var btnYes = TaoButton(
                    "Đồng ý",
                    new Size(140, 42),
                    DialogResult.Yes);
                var btnNo = TaoButton(
                    "Hủy bỏ",
                    new Size(140, 42),
                    DialogResult.No);
                btnYes.Click += (s, e) => dongY = true;
                btnNo.Click += (s, e) => dongY = false;
                int totalWidth = btnYes.Width + 20 + btnNo.Width;
                int startX = (formAo.Width - totalWidth) / 2;
                btnYes.Location = new Point(startX, 16);
                btnNo.Location = new Point(
                    startX + btnYes.Width + 20,
                    16);
                panelBottom.Controls.Add(btnYes);
                panelBottom.Controls.Add(btnNo);
                panelContent.Controls.Add(picIcon);
                panelContent.Controls.Add(txtContent);
                formAo.Controls.Add(panelContent);
                formAo.Controls.Add(panelTop);
                formAo.Controls.Add(panelBottom);
                formAo.AcceptButton = btnYes;
                formAo.CancelButton = btnNo;
                formAo.ResumeLayout(false);
                formAo.Shown += (s, e) =>
                {
                    btnNo.Focus();
                };
                formAo.ShowDialog(this);
            }
            return dongY;
        }
        private void HienThiFormAo_CanhBao(
            string tieuDe,
            string noiDung)
        {
            string nd = noiDung.Replace("\n", Environment.NewLine);
            using (var formAo = TaoFormAoCoBan(
                "Lưu ý thao tác",
                new Size(800, 360)))
            {
                var panelTop = TaoPanelTop(
                    tieuDe,
                    Color.FromArgb(211, 84, 0));
                var panelContent = TaoPanelNoiDung();
                var picIcon = TaoIcon(
                    SystemIcons.Warning.ToBitmap(),
                    new Point(20, 10));
                var txtContent = TaoTextNoiDung(
                    nd,
                    new Point(80, 15),
                    new Size(660, 220));
                var panelBottom = TaoPanelBottom();
                var btnClose = TaoButton(
                    "Quay lại",
                    new Size(120, 35),
                    DialogResult.OK);
                btnClose.Location =
                    new Point((formAo.Width - btnClose.Width) / 2, 12);
                panelBottom.Controls.Add(btnClose);
                panelContent.Controls.Add(picIcon);
                panelContent.Controls.Add(txtContent);
                formAo.Controls.Add(panelContent);
                formAo.Controls.Add(panelTop);
                formAo.Controls.Add(panelBottom);
                formAo.AcceptButton = btnClose;
                formAo.CancelButton = btnClose;
                formAo.ResumeLayout(false);
                formAo.Shown += (s, e) =>
                {
                    btnClose.Focus();
                };
                formAo.ShowDialog(this);
            }
        }
        private void HienThiFormAo_Loi(
            string tieuDe,
            string noiDungLoi)
        {
            string nd = noiDungLoi.Replace("\n", Environment.NewLine);
            using (var formAo = TaoFormAoCoBan(
                "Hệ thống ghi nhận sự cố",
                new Size(550, 320)))
            {
                var panelTop = TaoPanelTop(
                    tieuDe,
                    Color.FromArgb(198, 40, 40));
                var panelContent = TaoPanelNoiDung();
                var picIcon = TaoIcon(
                    SystemIcons.Error.ToBitmap(),
                    new Point(20, 15));
                var txtContent = TaoTextNoiDung(
                    nd,
                    new Point(80, 15),
                    new Size(400, 170));
                var panelBottom = TaoPanelBottom();
                var btnCopy = TaoButton(
                    "Sao chép mã lỗi",
                    new Size(160, 35),
                    DialogResult.None);
                var btnClose = TaoButton(
                    "Đóng",
                    new Size(100, 35),
                    DialogResult.OK);
                btnCopy.Click += (s, e) =>
                {
                    try
                    {
                        Clipboard.SetText(nd);
                        MessageBox.Show(
                            formAo,
                            "Đã sao chép mã lỗi.",
                            "Thông báo",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                    catch
                    {
                    }
                };
                int totalWidth = btnCopy.Width + 15 + btnClose.Width;
                int startX = (formAo.Width - totalWidth) / 2;
                btnCopy.Location = new Point(startX, 12);
                btnClose.Location = new Point(
                    startX + btnCopy.Width + 15,
                    12);
                panelBottom.Controls.Add(btnCopy);
                panelBottom.Controls.Add(btnClose);
                panelContent.Controls.Add(picIcon);
                panelContent.Controls.Add(txtContent);
                formAo.Controls.Add(panelContent);
                formAo.Controls.Add(panelTop);
                formAo.Controls.Add(panelBottom);
                formAo.AcceptButton = btnClose;
                formAo.CancelButton = btnClose;
                formAo.ResumeLayout(false);
                formAo.Shown += (s, e) =>
                {
                    btnClose.Focus();
                };
                System.Diagnostics.Debug.WriteLine(
                    $"[ERR_UI] {tieuDe} - {nd}");
                formAo.ShowDialog(this);
            }
        }
        #endregion
        //private void HienThiFormAo_ThongBaoNgan(string tieuDe, string noiDung)
        //{
            //string nd = noiDung.Replace("\n", Environment.NewLine);
            //// Sử dụng size nhỏ gọn 450 x 220
            //using (var formAo = TaoFormAoCoBan("Thông báo hệ thống", new Size(530, 310)))
            //{
                //var panelTop = TaoPanelTop(tieuDe, Color.FromArgb(0, 82, 155));
                //var panelContent = TaoPanelNoiDung();
                //var picIcon = TaoIcon(SystemIcons.Information.ToBitmap(), new Point(20, 15));
                //// Khung chữ cũng thu nhỏ lại và đặt đúng tọa độ
        private void kryptonButton1_CapNhatDanhSachDonVi_Click(object? sender, EventArgs e) => FormManager.OpenModal<Form6_2_CaiDat_DanhSachDonVi>(this);
        private void kryptonButton1_CaiDatTyLePhanTramE29_Click(object? sender, EventArgs e) => FormManager.OpenModal<Form6_8_CaiDat_TyLeQuyDinhE29>(this);
        private void kryptonButton1_CapNhatChucVu_Click(object? sender, EventArgs e) => FormManager.OpenModal<Form6_4_CaiDat_DanhSachChucVu>(this);
        private void kryptonButton_CapNhatDanhSachChiHuyD_Click(object? sender, EventArgs e) => FormManager.OpenModal<Form6_5_CaiDat_ChiHuyKyDuyet>(this);
        // Tân binh / Học viên: nút "Tỷ lệ xét năm" (chỉ CBCS) được dùng làm nút "Lịch xét" (Form6_7_CaiDat_LichXet)
        private void kryptonButton1_TyLePhanTramXetThiDuaNam_Click(object sender, EventArgs e)
        {
            string pb = comboBox_DoiTuongPhanMem.Text.Trim();
            if (pb.LaCheDoTanBinh())
            {
                // Tân binh / Học viên: lịch xét theo tuần (tháng bắt đầu, số tháng) - Form6_7_CaiDat_LichXet
                using var f = new Form6_7_CaiDat_LichXet(pb.LaCheDoHocVien() ? CheDoDoiTuong.HocVien : CheDoDoiTuong.TanBinh);
                f.ShowDialog(this);
            }
            else FormManager.OpenModal<Form6_11_CaiDat_TyLeXetThiDuaNam>(this);
        }
        private void kryptonButton1_CaiDatTyLePhanTramBCH_Click(object? sender, EventArgs e)
        {
            if (Module_TaiKhoan.LaPhienBanTanBinh()) return; // Tân binh không xét BCH
            FormManager.OpenModal<Form6_9_CaiDat_TyLeBanChiHuy>(this);
        }
        private void kryptonButton_TyLePhanTramBaNhat_Click(object? sender, EventArgs e) => FormManager.OpenModal<Form6_10_CaiDat_TyLeBaNhat>(this);
        private void kryptonButton_CapNhat_Click(object? sender, EventArgs e) { FormManager.OpenModal<Form6_3_CaiDat_DonViTrucThuoc>(this); LoadDanhSachDonViVaKyHieu(); }
        private void taoTaiKhoan_ToolStripMenuItem_Click(object? sender, EventArgs e) => FormManager.OpenModal<Form1_2_HeThong_DangKyTaiKhoan>(this);
        private void kryptonButton1_CapNhatTinhThanhPho_Click(object? sender, EventArgs e) => FormManager.OpenModal<Form6_6_CaiDat_TinhThanhPho>(this);
        private void goCaiDat_ToolStripMenuItem_Click(object? sender, EventArgs e) => FormManager.OpenModal<Form6_14_CaiDat_GoCaiDat>(this);
        private void chuKySo_ToolStripMenuItem_Click(object? sender, EventArgs e) => FormManager.OpenModal<Form6_13_CaiDat_PhienBanVaLienHe>(this);
        // ⭐ HÀM DÙNG CHUNG MỞ FORM CACHE RAM
        /// <summary>
        /// Chuẩn bị TRƯỚC khi trao quyền cho ServiceBackup / ServiceRestore (KHÔNG đụng tới khóa hay định dạng của dịch vụ):
        ///  1) Khóa hệ thống phải nạp xong. Nếu chưa, LayKhoaHeThongDungChung sẽ rơi về khóa dự phòng cứng
        ///     => bản sao lưu tạo ra không khôi phục được ở máy bình thường. Thà dừng và báo lỗi còn hơn.
        ///  2) csdl2/csdl3 chạy chế độ WAL: dữ liệu mới nhất có thể còn nằm trong tệp "-wal", mà dịch vụ chỉ chép tệp .db.
        ///     Gộp WAL vào .db (checkpoint TRUNCATE) và đóng mọi kết nối trong pool để tệp .db trên đĩa đầy đủ, nhất quán,
        ///     kể cả khi phần mềm mẹ thoát chậm hoặc bị buộc dừng.
        /// </summary>
        private bool ChuanBiTruocKhiGoiDichVu(string thuMucDatabase, out string loi)
        {
            loi = "";
            Module_DanduongGPS.DamBaoKhoaDaNap();
            if (!Module_DanduongGPS.KhoaDaSanSang)
            {
                loi = "Chưa nạp được tệp khóa bảo mật của phần mềm.\n\n" +
                      "Không thể cấp quyền cho dịch vụ sao lưu/khôi phục vì bản sao lưu tạo ra sẽ không mở lại được.\n" +
                      "Vui lòng kiểm tra thư mục Database\\KhoaBaoMat rồi khởi động lại phần mềm.";
                return false;
            }
            try { SqliteConnection.ClearAllPools(); } catch { }
            foreach (string ten in new[] { "csdl1.db", "csdl2.db", "csdl3.db", "csdl4.db" })
            {
                string path = Path.Combine(thuMucDatabase, ten);
                if (!File.Exists(path)) continue;
                try
                {
                    string cs = new SqliteConnectionStringBuilder
                    {
                        DataSource = path,
                        Mode = SqliteOpenMode.ReadWrite,      // không tự tạo tệp rỗng
                        Pooling = false,                       // đóng là nhả hẳn tệp
                        DefaultTimeout = 5
                    }.ToString();
                    using var cn = new SqliteConnection(cs);
                    cn.Open();
                    using var cmd = cn.CreateCommand();
                    cmd.CommandText = "PRAGMA busy_timeout=5000; PRAGMA wal_checkpoint(TRUNCATE);";   // CSDL không ở WAL: lệnh vô hại
                    cmd.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    // Không chặn: lần thoát bình thường của phần mềm vẫn tự gộp WAL. Chỉ ghi lại để tra cứu.
                    Debug.WriteLine($"[ChuanBiDichVu] Không gộp được WAL của {ten}: {ex.Message}");
                }
            }
            try { SqliteConnection.ClearAllPools(); } catch { }
            return true;
        }
        private void kryptonButton1_SaoLuu_Click(object? sender, EventArgs e)
        {
            try
            {
                const string tieuDe = "SAO LƯU DỮ LIỆU HỆ THỐNG";
                string noiDung = "Hệ thống sẽ thực hiện sao lưu toàn bộ cơ sở dữ liệu hiện tại.\n\n" +
                    "Trong quá trình này:\n" +
                    "  • Phần mềm sẽ tự động đóng tạm thời.\n" +
                    "  • Chương trình sao lưu riêng sẽ được kích hoạt.\n" +
                    "  • Dữ liệu hiện tại sẽ được bảo toàn trước khi xử lý.\n\n" +
                    "⚠️ LƯU Ý:\n" +
                    "  • Không tắt máy tính trong quá trình sao lưu.\n" +
                    "  • Không chạy nhiều phiên bản phần mềm cùng lúc.\n" +
                    "  • Đảm bảo ổ đĩa còn đủ dung lượng.\n\n" +
                    $"{Module_HeThong.Tu_Dong_Chi} có muốn tiếp tục không?";
                if (!HienThiFormAo_XacNhan(tieuDe, noiDung)) return;
                string thuMucDatabase = Path.Combine(AppContext.BaseDirectory, "Database");
                if (!Directory.Exists(thuMucDatabase))
                {
                    HienThiFormAo_CanhBao("KHÔNG TÌM THẤY DỮ LIỆU", "Hệ thống không tìm thấy thư mục Database.\n\nVui lòng kiểm tra lại cấu trúc cài đặt.");
                    return;
                }
                string[] dsBatBuoc = { "csdl1.db", "csdl2.db", "csdl3.db", "csdl4.db", "csdlex.xlsx" };
                var dsThieu = dsBatBuoc.Where(f => !File.Exists(Path.Combine(thuMucDatabase, f))).ToList();
                if (dsThieu.Count > 0)
                {
                    HienThiFormAo_CanhBao("CƠ SỞ DỮ LIỆU KHÔNG ĐẦY ĐỦ", "Hệ thống phát hiện thiếu các tệp dữ liệu sau:\n\n- " +
                        string.Join("\n- ", dsThieu) + "\n\nVui lòng kiểm tra lại bộ cài hoặc dữ liệu hệ thống.");
                    return;
                }
                string exeSaoLuu = Path.Combine(AppContext.BaseDirectory, "ServiceData.exe");
                if (!File.Exists(exeSaoLuu))
                {
                    HienThiFormAo_Loi("KHÔNG TÌM THẤY DỊCH VỤ SAO LƯU", "Hệ thống không tìm thấy tệp:\n\nServiceData.exe\n\nVui lòng kiểm tra lại thư mục cài đặt.");
                    return;
                }
                Module_NhatKy.GhiNhatKy(Module_TaiKhoan.TenTaiKhoan_RAM, "Sao lưu dữ liệu hệ thống", "Khởi chạy ServiceData (sao lưu), phần mềm tự đóng");
                try { Module_NhatKy.XaHetNhatKy(); } catch { }   // ghi ngay xuống CSDL3 TRƯỚC khi checkpoint và giao tệp cho dịch vụ
                if (!ChuanBiTruocKhiGoiDichVu(thuMucDatabase, out string loiChuanBi))
                {
                    HienThiFormAo_Loi("CHƯA SẴN SÀNG SAO LƯU", loiChuanBi);
                    return;
                }
                // Mẹ cấp khóa -> mở ServiceBackup và trao khóa qua stdin (không ghi đĩa), xong là xóa khóa trong RAM mẹ
                if (!Module_CapKhoaDichVu.KhoiChay(exeSaoLuu, laKhoiPhuc: false, out string loiKhoiChay))
                {
                    HienThiFormAo_Loi("KHÔNG KHỞI CHẠY ĐƯỢC DỊCH VỤ SAO LƯU", loiKhoiChay);
                    return;
                }
                Module_ManifestCSDL.BaoTruocDichVu(laKhoiPhuc: false);
                Module_ThoatAnToan.ThoatDutKhoat();   // dịch vụ đã nhận khóa: mẹ phải tắt hẳn để nhả tệp CSDL (Application.Exit lỗi "Collection was modified" do Form1_5_HeThong_KhungChinh hủy Form con)
            }
            catch (Exception ex)
            {
                HienThiFormAo_Loi("LỖI SAO LƯU DỮ LIỆU", ex.Message);
                System.Diagnostics.Debug.WriteLine($"[BACKUP_ERROR] {ex}");
            }
        }
        private void kryptonButton1_Khoiphuc_Click(object? sender, EventArgs e)
        {
            try
            {
                const string tieuDe = "KHÔI PHỤC DỮ LIỆU HỆ THỐNG";
                string noiDung = "Hệ thống sẽ tiến hành khôi phục dữ liệu từ bản sao lưu.\n\n" +
                    "Trong quá trình này:\n" +
                    "  • Phần mềm hiện tại sẽ tự động đóng.\n" +
                    "  • Dịch vụ khôi phục dữ liệu sẽ được kích hoạt.\n" +
                    "  • Dữ liệu hiện tại có thể bị ghi đè.\n\n" +
                    "⚠️ LƯU Ý QUAN TRỌNG:\n" +
                    "  • Không tắt máy tính giữa quá trình xử lý.\n" +
                    "  • Chỉ khôi phục từ nguồn dữ liệu tin cậy.\n" +
                    "  • Nên sao lưu dữ liệu hiện tại trước khi tiếp tục.\n\n" +
                    $"{Module_HeThong.Tu_Dong_Chi} có muốn tiếp tục không?";
                if (!HienThiFormAo_XacNhan(tieuDe, noiDung)) return;
                if (!KiemTraDayDuCSDL(out string thongBaoThieu))
                {
                    HienThiFormAo_CanhBao("CƠ SỞ DỮ LIỆU KHÔNG HỢP LỆ", thongBaoThieu);
                    return;
                }
                string exeKhoiPhuc = Path.Combine(AppContext.BaseDirectory, "ServiceData.exe");
                if (!File.Exists(exeKhoiPhuc))
                {
                    HienThiFormAo_Loi("KHÔNG TÌM THẤY DỊCH VỤ KHÔI PHỤC", "Hệ thống không tìm thấy tệp:\n\nServiceData.exe\n\nVui lòng kiểm tra lại thư mục cài đặt.");
                    return;
                }
                Module_NhatKy.GhiNhatKy(Module_TaiKhoan.TenTaiKhoan_RAM, "Khôi phục dữ liệu hệ thống", "Khởi chạy ServiceData (khôi phục), phần mềm tự đóng");
                try { Module_NhatKy.XaHetNhatKy(); } catch { }   // ghi ngay xuống CSDL3 TRƯỚC khi checkpoint và giao tệp cho dịch vụ
                if (!ChuanBiTruocKhiGoiDichVu(Path.Combine(AppContext.BaseDirectory, "Database"), out string loiChuanBi))
                {
                    HienThiFormAo_Loi("CHƯA SẴN SÀNG KHÔI PHỤC", loiChuanBi);
                    return;
                }
                // laKhoiPhuc: true => mẹ trao thêm khóa v1 cũ để còn mở được các bản .pmtd đời cũ
                if (!Module_CapKhoaDichVu.KhoiChay(exeKhoiPhuc, laKhoiPhuc: true, out string loiKhoiChay))
                {
                    HienThiFormAo_Loi("KHÔNG KHỞI CHẠY ĐƯỢC DỊCH VỤ KHÔI PHỤC", loiKhoiChay);
                    return;
                }
                Module_ManifestCSDL.BaoTruocDichVu(laKhoiPhuc: true);
                Module_ThoatAnToan.ThoatDutKhoat();   // dịch vụ khôi phục sẽ GHI ĐÈ CSDL: mẹ phải tắt hẳn (Application.Exit lỗi "Collection was modified" do Form1_5_HeThong_KhungChinh hủy Form con)
            }
            catch (Exception ex)
            {
                HienThiFormAo_Loi("LỖI KHÔI PHỤC DỮ LIỆU", ex.Message);
                System.Diagnostics.Debug.WriteLine($"[RESTORE_ERROR] {ex}");
            }
        }
        private void kryptonButton2_ChuyenGiaoDuLieu_Click(object? sender, EventArgs e)
        {
            try
            {
                var formCha = Application.OpenForms.OfType<Form1_5_HeThong_KhungChinh>().FirstOrDefault();
                if (formCha == null) return;
                formCha.OpenChildForm<Form7_3_CongCu_ChuyenGiaoDuLieu>("Chuyển giao dữ liệu");
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
                MessageBox.Show("Không thể mở trang Chuyển giao dữ liệu.\n" + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void kryptonButton1_BoQuaKiemTraTyLeDoViDacBiet_Click(object? sender, EventArgs e)
        {
            try
            {
                // Kiểm tra xem Form6_12_CaiDat_BoQuaCanhBaoTyLe đã được khởi tạo trong bộ nhớ RAM chưa
                var form40 = Application.OpenForms.OfType<Form6_12_CaiDat_BoQuaCanhBaoTyLe>().FirstOrDefault();
                if (form40 == null)
                {
                    // Trường hợp 1: Form chưa mở -> Tiến hành tạo mới và hiển thị
                    form40 = new Form6_12_CaiDat_BoQuaCanhBaoTyLe();
                    form40.Show();
                }
                else
                {
                    // Trường hợp 2: Form đã mở sẵn ở đâu đó dưới nền -> Khôi phục và đẩy lên trên cùng
                    if (form40.WindowState == FormWindowState.Minimized)
                    {
                        form40.WindowState = FormWindowState.Normal;
                    }
                    form40.BringToFront();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Lỗi khi gọi Form6_12_CaiDat_BoQuaCanhBaoTyLe: {ex.Message}");
            }
        }
        private void LoadDanhSachDonViVaKyHieu()
        {
            if (comboBox_TenTieuDoan == null || comboBox_KyHieu_TenTieuDoan == null) return;
            string csdl2Path = _csdl2Path;
            if (string.IsNullOrWhiteSpace(csdl2Path) || !File.Exists(csdl2Path)) return;
            try
            {
                comboBox_TenTieuDoan.BeginUpdate();
                comboBox_KyHieu_TenTieuDoan.BeginUpdate();
                // Gỡ sự kiện tạm thời để tránh việc trigger tự động khi đang nạp code
                comboBox_TenTieuDoan.SelectedIndexChanged -= ComboBox_TenTieuDoan_SelectedIndexChanged;
                comboBox_KyHieu_TenTieuDoan.SelectedIndexChanged -= ComboBox_KyHieu_TenTieuDoan_SelectedIndexChanged;
                string giaTriTenCu = comboBox_TenTieuDoan.Text;
                string giaTriKyHieuCu = comboBox_KyHieu_TenTieuDoan.Text;
                comboBox_TenTieuDoan.Items.Clear();
                comboBox_KyHieu_TenTieuDoan.Items.Clear();
                // Xóa từ điển cũ chuẩn bị nạp mới
                _dictTenToKyHieu.Clear();
                _dictKyHieuToTen.Clear();
                using var conn = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(csdl2Path, chiDoc: true));
                conn.Open();
                string sqlCheck = "SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name='DanhSachDonVi_CapTrucThuoc'";
                using (var cmdCheck = new SqliteCommand(sqlCheck, conn))
                {
                    if (Convert.ToInt64(cmdCheck.ExecuteScalar()) == 0)
                    {
                        comboBox_TenTieuDoan.Text = giaTriTenCu;
                        comboBox_KyHieu_TenTieuDoan.Text = giaTriKyHieuCu;
                        return;
                    }
                }
                string sql = "SELECT TenDonVi, KyHieu FROM DanhSachDonVi_CapTrucThuoc ORDER BY STT ASC, ID ASC";
                using var cmd = new SqliteCommand(sql, conn);
                using var rd = cmd.ExecuteReader();
                while (rd.Read())
                {
                    string rawTen = rd.IsDBNull(0) ? "" : rd.GetString(0);
                    string rawKyHieu = rd.IsDBNull(1) ? "" : rd.GetString(1);
                    string tenDec = SafeDecrypt(rawTen).Trim();
                    if (string.IsNullOrEmpty(tenDec)) tenDec = rawTen.Trim();
                    string kyHieuDec = SafeDecrypt(rawKyHieu).Trim();
                    if (string.IsNullOrEmpty(kyHieuDec)) kyHieuDec = rawKyHieu.Trim();
                    // 1. Nạp Tên Đơn vị
                    if (!string.IsNullOrWhiteSpace(tenDec))
                    {
                        if (!comboBox_TenTieuDoan.Items.Contains(tenDec))
                            comboBox_TenTieuDoan.Items.Add(tenDec);
                    }
                    // 2. Nạp Ký hiệu
                    if (!string.IsNullOrWhiteSpace(kyHieuDec))
                    {
                        if (!comboBox_KyHieu_TenTieuDoan.Items.Contains(kyHieuDec))
                            comboBox_KyHieu_TenTieuDoan.Items.Add(kyHieuDec);
                    }
                    // 3. Xây dựng bộ Từ điển liên kết 2 chiều
                    if (!string.IsNullOrWhiteSpace(tenDec) && !string.IsNullOrWhiteSpace(kyHieuDec))
                    {
                        _dictTenToKyHieu[tenDec] = kyHieuDec;
                        // Ánh xạ KyHieu -> Ten (Ưu tiên nạp đơn vị đầu tiên nếu có nhiều đơn vị trùng 1 ký hiệu)
                        if (!_dictKyHieuToTen.ContainsKey(kyHieuDec))
                        {
                            _dictKyHieuToTen[kyHieuDec] = tenDec;
                        }
                    }
                }
                // Phục hồi giá trị cũ
                if (!string.IsNullOrWhiteSpace(giaTriTenCu) && comboBox_TenTieuDoan.Items.Contains(giaTriTenCu))
                    comboBox_TenTieuDoan.Text = giaTriTenCu;
                else if (comboBox_TenTieuDoan.Items.Count > 0)
                    comboBox_TenTieuDoan.SelectedIndex = 0;
                if (!string.IsNullOrWhiteSpace(giaTriKyHieuCu) && comboBox_KyHieu_TenTieuDoan.Items.Contains(giaTriKyHieuCu))
                    comboBox_KyHieu_TenTieuDoan.Text = giaTriKyHieuCu;
                else if (comboBox_KyHieu_TenTieuDoan.Items.Count > 0)
                    comboBox_KyHieu_TenTieuDoan.SelectedIndex = 0;
                // Cắm lại sự kiện liên kết hai chiều sau khi nạp xong dữ liệu
                comboBox_TenTieuDoan.SelectedIndexChanged += ComboBox_TenTieuDoan_SelectedIndexChanged;
                comboBox_KyHieu_TenTieuDoan.SelectedIndexChanged += ComboBox_KyHieu_TenTieuDoan_SelectedIndexChanged;
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[LoadDanhSachDonViVaKyHieu Error]: " + ex.Message);
            }
            finally
            {
                comboBox_TenTieuDoan.EndUpdate();
                comboBox_KyHieu_TenTieuDoan.EndUpdate();
            }
        }
        // Sự kiện: Khi người dùng chọn Tên Đơn Vị -> Tự động nhảy Ký Hiệu
        private void ComboBox_TenTieuDoan_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_isSyncingComboBoxes) return; // Đang đồng bộ thì thoát, không cho chạy vòng lặp
            string tenDangChon = comboBox_TenTieuDoan.Text.Trim();
            // Tra cứu Tên để lấy Ký Hiệu tương ứng trong RAM
            if (_dictTenToKyHieu.TryGetValue(tenDangChon, out string? kyHieuTuongUng))
            {
                _isSyncingComboBoxes = true; // Bật cờ chặn
                comboBox_KyHieu_TenTieuDoan.Text = kyHieuTuongUng; // Gán chéo giá trị
                _isSyncingComboBoxes = false; // Tắt cờ chặn
            }
        }
        // Sự kiện: Khi người dùng chọn Ký Hiệu -> Tự động nhảy Tên Đơn Vị
        private void ComboBox_KyHieu_TenTieuDoan_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_isSyncingComboBoxes) return; // Đang đồng bộ thì thoát, không cho chạy vòng lặp
            string kyHieuDangChon = comboBox_KyHieu_TenTieuDoan.Text.Trim();
            // Tra cứu Ký Hiệu để lấy Tên tương ứng trong RAM
            if (_dictKyHieuToTen.TryGetValue(kyHieuDangChon, out string? tenTuongUng))
            {
                _isSyncingComboBoxes = true; // Bật cờ chặn
                comboBox_TenTieuDoan.Text = tenTuongUng; // Gán chéo giá trị
                _isSyncingComboBoxes = false; // Tắt cờ chặn
            }
        }
        private string? _chuNutXetNamGoc;   // chữ gốc của nút "Tỷ lệ xét năm" (đổi thành "Lịch xét ..." ở chế độ Tân binh / Học viên)
        // 🌟 HÀM MỚI: Tự động đổi tên nút cài đặt tỷ lệ theo phiên bản
        private void CapNhatTenNutCaiDatTyLe()
        {
            if (kryptonButton1_CaiDatTyLePhanTramE29 == null) return;
            // Lấy phiên bản đang chọn trên giao diện
            string phienBan = comboBox_DoiTuongPhanMem.Text.Trim();
            // Xác định có phải phiên bản Tân binh hay không
            bool laTanBinh = phienBan.LaCheDoTanBinh();
            // Cập nhật tên nút theo phiên bản
            kryptonButton1_CaiDatTyLePhanTramE29.Values.Text = laTanBinh
                ? (phienBan.LaCheDoHocVien() ? "Tỷ lệ % Học viên" : "Tỷ lệ % Tân binh")
                : "Tỷ lệ % CBCS";
            // Nút "Đơn vị đặc biệt" (bỏ qua cảnh báo tỷ lệ - Form6_12_CaiDat_BoQuaCanhBaoTyLe): có ở CẢ 3 chế độ, mỗi chế độ danh sách riêng
            if (kryptonButton1_BoQuaKiemTraTyLeDoViDacBiet != null)
            {
                kryptonButton1_BoQuaKiemTraTyLeDoViDacBiet.Visible = true;
            }
            // Tự động ẩn/hiện nút "Bỏ qua kiểm tra tỷ lệ"
            if (kryptonButton1_TyLePhanTramXetThiDuaNam != null)
            {
                _chuNutXetNamGoc ??= kryptonButton1_TyLePhanTramXetThiDuaNam.Values.Text;
                kryptonButton1_TyLePhanTramXetThiDuaNam.Values.Text = laTanBinh
                    ? (phienBan.LaCheDoHocVien() ? "Lịch xét học viên" : "Lịch xét tân binh")
                    : _chuNutXetNamGoc;
                kryptonButton1_TyLePhanTramXetThiDuaNam.Visible = true;   // CBCS: tỷ lệ xét năm; Tân binh / Học viên: lịch xét
            }
            // Tân binh không xét BCH và không có đơn vị BCH -> ẩn nút "Tỷ lệ % BCH"
            if (kryptonButton1_CaiDatTyLePhanTramBCH != null)
            {
                kryptonButton1_CaiDatTyLePhanTramBCH.Visible = !laTanBinh;
            }
        }
                //// 1. Kiểm tra bảng tồn tại, nếu có rồi thì thoát ngay
                //// 2. Tạo bảng nếu chưa có
        private void pictureBox9_Click(object? sender, EventArgs e)
        {
            try
            {
                if (comboBox1_NamHienTai == null) { HienThiFormAo_Loi("LỖI HỆ THỐNG", "Không tìm thấy ô chọn năm hệ thống."); return; }
                if (string.IsNullOrWhiteSpace(comboBox1_NamHienTai.Text)) { HienThiFormAo_CanhBao("THIẾU THÔNG TIN", $"{Module_HeThong.Tu_Dong_Chi} vui lòng chọn năm hệ thống trước khi sử dụng."); comboBox1_NamHienTai.Focus(); return; }
                if (!int.TryParse(comboBox1_NamHienTai.Text.Trim(), out int namHeThong)) { HienThiFormAo_CanhBao("DỮ LIỆU KHÔNG HỢP LỆ", $"Giá trị [{comboBox1_NamHienTai.Text}] không phải là một năm hợp lệ."); comboBox1_NamHienTai.Focus(); return; }
                string message = $"Năm hệ thống hiện tại: {namHeThong}\n\n" +
                                 $"  • Đây là năm được sử dụng chung cho toàn bộ phần mềm.\n" +
                                 $"  • Đồng chí chỉ cần cài đặt một lần để đảm bảo dữ liệu đồng bộ.\n\n" +
                                 $"Lưu ý: Nếu máy tính bị sai ngày giờ (do cạn pin CMOS), đồng chí\n" +
                                 $"có thể chủ động chỉnh lại năm tại đây để hệ thống kết xuất chuẩn xác.";
                HienThiFormAo_ThongTin("THÔNG TIN NĂM HỆ THỐNG", message);
            }
            catch (Exception ex) { HienThiFormAo_Loi("LỖI XỬ LÝ", $"Đã xảy ra lỗi trong quá trình kiểm tra năm hệ thống:\n{ex.Message}"); }
        }
        //TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026
    }
}//Ngoài luồng