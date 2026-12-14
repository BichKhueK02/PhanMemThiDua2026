///Phiên bản 2
///
///TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026
using ClosedXML.Excel;
using Krypton.Toolkit;
using Microsoft.Data.Sqlite;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.Text;
namespace PhanMemThiDua2026
{
    //TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026
    public partial class Form4_4_KhenThuong_CaNhanNamCu : Form, INguonChiTietKhenThuong
    {
        private readonly string _csdl2Path = Module_DanduongGPS.DuongDanCSDL2;
        /// <summary>Tệp khen thưởng năm cũ đang quản lý (KhenThuong_*_NamXXXX.db). Bản sao của Form4_2_KhenThuong_CaNhan nhưng đọc / ghi tệp này thay cho CSDL4.</summary>
        private string _duongDanNamCu = "";
        private string _tenNam = "";
        internal string DuongDanNamCu => _duongDanNamCu;
        internal string TenNam => _tenNam;
        /// <summary>true nếu đã thêm / sửa / xóa giấy khen trong phiên này (DonSauKhiSua báo các trang khác đọc lại tệp).</summary>
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        internal bool DaThayDoi { get; set; }
        // Biến phục vụ chức năng lọc mượt mà (Debounce)
        private System.Windows.Forms.Timer timKiemTimer = null!;
        public bool DaLoadDuLieu { get; private set; } = false; // Đường dẫn CSDL
        // Biến lưu trữ dữ liệu gốc để lọc trên RAM  
        private bool isUpdatingCombo = false;
        [System.Runtime.InteropServices.DllImport("user32.dll", CharSet = System.Runtime.InteropServices.CharSet.Auto)]
        private static extern int SendMessage(IntPtr hWnd, int msg, int wParam, [System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.LPWStr)] string? lParam);
        private const int WM_SETREDRAW = 11;
        // Icon khen thưởng: tự vẽ + cache dùng chung ở Module_IconLuoi (không giải mã ảnh Resources)
        private Task<KetQuaTai>? _taiTruoc;                 // dữ liệu được tải sẵn từ constructor (chạy song song với dựng giao diện)
        private CancellationTokenSource? _ctsTaiTruoc;
        // Đặt class này trong namespace hoặc ngay trong class Form4_4_KhenThuong_CaNhanNamCu
        private Font? _fontBold;
        private bool _gridDaDinhDang;               // định dạng lưới chỉ làm 1 lần
        private bool _canTaiLai;                    // có yêu cầu reload đến trong lúc đang tải
        private Task? _taiHienTai;                  // tác vụ tải đang chạy (gộp các lần gọi chồng)
        private CancellationTokenSource? _ctsTai;   // hủy tải khi form đóng
        // Chỉ số cột cố định (khớp thứ tự cột tạo trong DinhDangDataGridHienDai)
        private const int COT_HOTEN = 0, COT_SOHIEU = 1, COT_DONVI = 2, COT_TINHTRANG = 3, COT_SOLUONG = 4, COT_GHICHU = 5;
        private sealed record KetQuaTai(List<ThongTinKhenThuongCBCS> DanhSach, List<string> DonViChuan, string ChuKy, long SoLanThayDoi, int SoTapThe = 0);
        /// <summary>Số giấy khen cá nhân + khen thưởng tập thể ở lần nạp gần nhất (0 = CSDL chưa có khen thưởng nào: ẩn Sao lưu / Lưu theo năm).</summary>
        /// <summary>Chữ ký CSDL (Module_ChuKyCSDL) chụp TRƯỚC lần đọc dữ liệu đang hiển thị. Form4_6_KhenThuong_ChiTiet so với chữ ký hiện tại
        /// để biết danh sách ID giấy khen lấy từ RAM Form4_4_KhenThuong_CaNhanNamCu còn đúng hay phải quét lại bảng.</summary>
        internal string ChuKyLucTai { get; private set; } = "";
        public class ThongTinKhenThuongCBCS
        {
            public long ID { get; set; }
            public string HoVaTen { get; set; } = null!;
            public string SoHieu { get; set; } = null!;
            public string DonVi { get; set; } = null!;
            public string TinhTrang { get; set; } = null!;
            public int SoLuong_Khen { get; set; }
            public string GhiChu_Khen { get; set; } = null!;
            public string GhiChu_DanhSach { get; set; } = null!;
            public string DanhSachDVKhen_An { get; set; } = null!;
            public string TenTim { get; set; } = "";   // họ tên đã bỏ dấu + chữ thường (dựng 1 lần lúc nạp, chỉ dùng cho ô tìm kiếm)
            public int STT_DanhSach { get; set; } = int.MaxValue; // STT trong CSDL2.DanhSach, dùng để sắp xếp đúng thứ tự danh sách gốc
            public HashSet<string> TapDVKhen { get; set; } = new(StringComparer.OrdinalIgnoreCase);
            /// <summary>ID các dòng ThongKe_GiayKhen của người này (đọc sẵn lúc nạp) -> Form4_6_KhenThuong_ChiTiet khỏi quét + giải mã cả bảng.</summary>
            public long[] IdGiayKhen { get; set; } = Array.Empty<long>();
        }
        private List<ThongTinKhenThuongCBCS> _danhSachGoc = new List<ThongTinKhenThuongCBCS>();
        private List<ThongTinKhenThuongCBCS> _danhSachHienThi = new List<ThongTinKhenThuongCBCS>();
        // PHẦN 2 — COMBOBOX: CHỮA TẠM "BẤM 2-3 LẦN MỚI XỔ"
        // Form4_4_KhenThuong_CaNhanNamCu là form con (TopLevel=false) nằm trong PanelContainer của Form1_5_HeThong_KhungChinh, bị Hide()/Show()
        // qua lại. Nếu cú bấm đầu bị nuốt (focus/activation bị chuyển đi), đoạn này ép combo xổ ra.
        // Gọi ở constructor (đã thêm ở PHẦN 1). Đây là workaround, nguyên nhân gốc cần xem Form1_5_HeThong_KhungChinh/Form4_1_KhenThuong_Vo.
        private void DangKyComboXoLanDau(params ComboBox?[] dsCombo)
        {
            foreach (var cb in dsCombo)
            {
                if (cb == null) continue;
                long lucDong = 0;
                cb.DropDownClosed += (s, e) => lucDong = Environment.TickCount64;
                cb.MouseDown += (s, e) =>
                {
                    if (e.Button != MouseButtons.Left || cb.DroppedDown) return;
                    // Vừa đóng bởi chính cú bấm này (bấm vào combo để thu danh sách) -> không mở lại
                    if (Environment.TickCount64 - lucDong < 250) return;
                    cb.BeginInvoke(new Action(() =>
                    {
                        if (cb.IsDisposed || !cb.IsHandleCreated || cb.DroppedDown) return;
                        if (!cb.Focused) cb.Focus();
                        cb.DroppedDown = true;
                    }));
                };
            }
        }
        // ⭐ KỸ THUẬT GIAO TIẾP CROSS-FORM AN TOÀN VÀ HIỆU SUẤT CAO
        /// <summary>Người có Số hiệu này theo lần nạp mới nhất (Họ tên, Đơn vị, Tình trạng đã đối chiếu Form2_2_PhanLoai_DanhSach). null = không có.
        /// Form4_6_KhenThuong_ChiTiet dùng hàm này thay cho chỉ số dòng: sau khi Form4_4_KhenThuong_CaNhanNamCu nạp lại / lọc, chỉ số dòng có thể trỏ sang người khác.</summary>
        ThongTinNguoiKhenThuong? INguonChiTietKhenThuong.LayThongTinNguoi(string soHieu)
        {
            var n = LayNguoiTheoSoHieu(soHieu);
            return n == null ? null : new ThongTinNguoiKhenThuong(n.HoVaTen, n.DonVi, n.TinhTrang);
        }
        void INguonChiTietKhenThuong.BaoDaThayDoi() { DaThayDoi = true; }
        public ThongTinKhenThuongCBCS? LayNguoiTheoSoHieu(string soHieu)
        {
            var ds = _danhSachGoc;
            if (ds == null || string.IsNullOrWhiteSpace(soHieu)) return null;
            string sh = soHieu.Trim();
            foreach (var x in ds)
                if (Module_DongBoKhenThuong.SoSanhSoHieu.Equals(x.SoHieu, sh)) return x;
            return null;
        }
        public string LayTinhTrangCongTacAnToan(int rowIndex)
        {
            // Kiểm tra tính toàn vẹn của danh sách RAM và Index
            if (_danhSachHienThi == null || rowIndex < 0 || rowIndex >= _danhSachHienThi.Count)
            {
                return "Không xác định";
            }
            // O(1) Access - Trích xuất siêu tốc thẳng từ RAM mà không cần vòng lặp
            return _danhSachHienThi[rowIndex].TinhTrang ?? "Không xác định";
        }
        public Form4_4_KhenThuong_CaNhanNamCu()
        {
            InitializeComponent();
            Module_CheDoDoiTuong.ApNhanTheoCheDo(this);   // nhãn "CBCS" -> "Tân binh"/"Học viên" theo chế độ (trước khi dựng giao diện hiện đại)
            Module_BieuTuongNut.ApDung(this);   // biểu tượng nút: Hiện đại = tự vẽ, Cổ điển = ảnh gốc nhúng trong exe
            ThemBoLocKhenThuong();   // trước DangKyBoLoc + giao diện web
            ThemBoLocGhiChu();       // sau ThemBoLocKhenThuong (nối thêm cột 10-11), trước DangKyBoLoc + giao diện web
            ThemBoChonNam();         // sau ThemBoLocGhiChu (nối thêm cột 12-13), trước giao diện web
            DoubleBuffered = true;
            DangKyBoLoc();
            DangKyComboXoLanDau(comboBox_TimKiemDonVi, comboBox_TinhTrangCongTac, comboBox1_DonViKhenThuong, comboBox_LocKhenThuong, comboBox_LocGhiChu);
            DangKySuKienGrid();
            KhoiTaoTimerTimKiem();
            DangKyHieuUngVienTextBox();
            Module_GiaoDien_4_2_KhenThuong_CaNhan.ApDung(this);   // giao diện kiểu web như Form1_6_HeThong_TrangChu - chỉ đổi trình bày (đây là dòng DUY NHẤT thêm vào code gốc)
            // Màn hình rộng: ô nhập không giãn thưa theo %, phần dư nhường cho lưới (rộng tối đa mỗi cột, px thiết kế)
            CapNhatTieuDeTheoNam();
            ThemChiBaoKetNoi();
            Load += (_, _) => DongBoChieuCaoHang();
            DpiChangedAfterParent += (_, _) => DongBoChieuCaoHang();
            Shown += Form4_4_KhenThuong_CaNhanNamCu_Shown;
            VisibleChanged += Form4_4_KhenThuong_CaNhanNamCu_VisibleChanged_LamMoiNam;
            Disposed += (_, _) => GiaiPhongTaiNguyen();
        }
        // Giải phóng tài nguyên GDI / Timer / tác vụ nền (trước đây Timer, Font không bao giờ được Dispose)
        private void GiaiPhongTaiNguyen()
        {
            try { _ctsTai?.Cancel(); } catch { }
            try { _ctsTaiTruoc?.Cancel(); } catch { }
            // Quan sát lỗi của tác vụ tải sẵn (nếu chưa được dùng) để không phát sinh "unobserved exception"
            _taiTruoc?.ContinueWith(t => { _ = t.Exception; }, TaskContinuationOptions.OnlyOnFaulted);
            _taiTruoc = null; _ctsTaiTruoc = null;
            try { timKiemTimer?.Stop(); timKiemTimer?.Dispose(); } catch { }
            _fontBold?.Dispose(); _fontBold = null;
        }
        // ===================== XUẤT DANH SÁCH CẤP PHÁT (Module_XuatBienBan) =====================
        // ===================== BỘ LỌC "KHEN THƯỞNG" =====================
        internal const string LOC_KT_TAT_CA = Module_HeThong.Tat_Ca, LOC_KT_DA_KHEN = "Đã khen thưởng", LOC_KT_CHUA_KHEN = "Chưa khen thưởng",
                              LOC_KT_TU_2_LAN = "Khen thưởng từ 2 lần trở lên";
        private ComboBox comboBox_LocKhenThuong = null!;
        /// <summary>
        /// Thêm nhãn + combo "Khen thưởng" vào hàng tìm kiếm (cột 8-9, nút làm mới dời sang cột 10). Tạo bằng mã (không sửa Designer)
        /// và PHẢI chạy trước Module_GiaoDien_4_2_KhenThuong_CaNhan.ApDung để combo cũng được bo tròn + định dạng như các combo khác.
        /// </summary>
        private void ThemBoLocKhenThuong()
        {
            var t5 = tableLayoutPanel5;
            var lb = new Label
            {
                Name = "label_LocKhenThuong", Text = "Khen thưởng", AutoSize = true, Anchor = AnchorStyles.Right,
                Font = label5.Font, ForeColor = label5.ForeColor, Margin = label5.Margin
            };
            comboBox_LocKhenThuong = new ComboBox
            {
                Name = "comboBox_LocKhenThuong", DropDownStyle = ComboBoxStyle.DropDownList, FormattingEnabled = true,
                Anchor = AnchorStyles.Left | AnchorStyles.Right, Margin = comboBox_TinhTrangCongTac.Margin,
                Font = comboBox_TinhTrangCongTac.Font, TabIndex = comboBox1_DonViKhenThuong.TabIndex + 1
            };
            comboBox_LocKhenThuong.Items.AddRange(new object[] { LOC_KT_TAT_CA, LOC_KT_DA_KHEN, LOC_KT_CHUA_KHEN, LOC_KT_TU_2_LAN });
            comboBox_LocKhenThuong.SelectedIndex = 0;
            t5.SuspendLayout();
            try
            {
                // Form4_4_KhenThuong_CaNhanNamCu BỎ ô lọc "Đơn vị (khen thưởng)" (thừa, trùng ô Đơn vị): gỡ khỏi bảng, đối tượng vẫn giữ ở "Tất cả"
                // để mã lọc kép bên dưới chạy như cũ mà không lọc theo nó. Cột còn lại: 0-7 = 4 cặp nhãn/ô, 8 = nút.
                t5.Controls.Remove(label2);
                t5.Controls.Remove(comboBox1_DonViKhenThuong);
                comboBox1_DonViKhenThuong.Visible = false;
                t5.ColumnCount = 9;
                t5.ColumnStyles.Clear();
                foreach (float pt in new[] { 6f, 22f, 5f, 18f, 7f, 15f, 8f, 15f })
                    t5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, pt));
                t5.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 56F));
                t5.SetColumn(kryptonButton_LamMoiCacOTimKiem, 8);
                t5.Controls.Add(lb, 6, 0);
                t5.Controls.Add(comboBox_LocKhenThuong, 7, 0);
            }
            finally { t5.ResumeLayout(); }
        }
        // ===================== BỘ LỌC "GHI CHÚ" =====================
        private ComboBox comboBox_LocGhiChu = null!;
        /// <summary>
        /// Thêm nhãn + combo "Ghi chú" (cột 10-11, nút làm mới dời sang cột 12). Giá trị lấy từ cột Ghi chú của lưới (GhiChu_DanhSach),
        /// bỏ trùng, tham gia BỘ LỌC KÉP cùng 2 combo đơn vị. Tạo bằng mã, PHẢI chạy trước Module_GiaoDien_4_2_KhenThuong_CaNhan.ApDung.
        /// </summary>
        private void ThemBoLocGhiChu()
        {
            // Form4_4_KhenThuong_CaNhanNamCu BỎ ô lọc "Ghi chú" khỏi giao diện (lấy chỗ cho ô chọn năm). Đối tượng vẫn tạo nhưng KHÔNG gắn vào bảng bố cục:
            // luôn ở "Tất cả" nên mã lọc / nạp danh sách bên dưới chạy như cũ mà không lọc theo ghi chú.
            comboBox_LocGhiChu = new ComboBox { Name = "comboBox_LocGhiChu", DropDownStyle = ComboBoxStyle.DropDownList, Visible = false };
            comboBox_LocGhiChu.Items.Add(Module_HeThong.Tat_Ca);
            comboBox_LocGhiChu.SelectedIndex = 0;
        }
        private static bool GhiChuHopLe(string s) => s != "[LỖI GIẢI MÃ]";
        /// <summary>Lọc theo số giấy khen. "" (Tất cả) = không lọc.</summary>
        private static bool KhopLocKhenThuong(string loc, int soLuong) => loc switch
        {
            LOC_KT_DA_KHEN => soLuong > 0,
            LOC_KT_CHUA_KHEN => soLuong == 0,
            LOC_KT_TU_2_LAN => soLuong >= 2,
            _ => true
        };
        private void DangKyBoLoc()
        {
            if (comboBox_LocKhenThuong != null)
                comboBox_LocKhenThuong.SelectedIndexChanged += BoLoc_ValueChanged;
            if (comboBox_LocGhiChu != null)
                comboBox_LocGhiChu.SelectedIndexChanged += BoLoc_ValueChanged;
            if (textBox_TimKiemTheoTen != null)
                textBox_TimKiemTheoTen.TextChanged += TextBox_TimKiemTheoTen_TextChanged;
            if (comboBox_TimKiemDonVi != null)
                comboBox_TimKiemDonVi.SelectedIndexChanged += BoLoc_ValueChanged;
            if (comboBox_TinhTrangCongTac != null)
                comboBox_TinhTrangCongTac.SelectedIndexChanged += BoLoc_ValueChanged;
            if (comboBox1_DonViKhenThuong != null)
                comboBox1_DonViKhenThuong.SelectedIndexChanged += BoLoc_ValueChanged;
        }
        /// Đăng ký toàn bộ sự kiện + cấu hình liên quan tới DataGridView chính.
        /// Tách riêng để dễ đọc, dễ bảo trì khi cần thêm/bớt sự kiện của grid.
        private void DangKySuKienGrid()
        {
            var grid = kryptonDataGridView1_DanhSachCBCS;
            if (grid == null) return;
            grid.CellClick += KryptonDataGridView1_DanhSachCBCS_CellClick;
            grid.RowPostPaint += KryptonDataGridView1_DanhSachCBCS_RowPostPaint;
            grid.CellDoubleClick += KryptonDataGridView1_DanhSachCBCS_CellDoubleClick;
            grid.ContextMenuStrip = contextMenuStrip1;
            grid.MouseDown += KryptonDataGridView1_DanhSachCBCS_MouseDown;
            // Đã bỏ dòng "-=" trước "+=" của bản gốc: trong constructor, sự kiện
            // CellPainting CHƯA TỪNG được đăng ký, nên "-=" là code chết, không
            // có tác dụng gì ngoài gây hiểu nhầm khi đọc lại code.
            grid.CellPainting += KryptonDataGridView1_DanhSachCBCS_CellPainting;
        }
        private void KhoiTaoTimerTimKiem()
        {
            timKiemTimer = new System.Windows.Forms.Timer { Interval = Module_HenLocThichUng.ChoBanDauMs };
            timKiemTimer.Tick += TimKiemTimer_Tick;
        }
        // Trong Dispose(bool disposing) của Form, nhớ giải phóng Timer để tránh rò rỉ handle:
        // if (disposing) timKiemTimer?.Dispose();
        private void TextBox_TimKiemTheoTen_TextChanged(object? sender, EventArgs e)
        {
            XoaThongTinKhiDoiBoLoc();
            // Reset lại timer mỗi khi người dùng gõ phím
            if (timKiemTimer != null)
            {
                timKiemTimer.Stop();
                timKiemTimer.Start();
            }
        }
        private void TimKiemTimer_Tick(object? sender, EventArgs e)
        {
            timKiemTimer.Stop();
            Module_HenLocThichUng.Chay(timKiemTimer, ApDungBoLoc);
        }
        // PHẦN 3 — LOAD FORM / TIMER DEBOUNCE
        private async void Form4_4_KhenThuong_CaNhanNamCu_Load(object? sender, EventArgs e)
        {
            // async void: bắt hết lỗi, nếu không một exception sẽ làm sập cả phần mềm
            try
            {
                await NapTruocDuLieuAsync();   // đã nạp sẵn lúc form còn ẩn (Form4_1_KhenThuong_Vo/Form1_5_HeThong_KhungChinh) thì không nạp lại
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[Form4_4_KhenThuong_CaNhanNamCu_Load] " + ex);
            }
        }
        private bool _daKhoiTao;
        private Task? _tacVuNapDau;
        /// <summary>
        /// Khởi tạo + nạp dữ liệu lần đầu đúng 1 lần (gọi nhiều lần trả về cùng một tác vụ). Gọi trên luồng giao diện.
        /// Form4_1_KhenThuong_Vo gọi khi form còn ẩn để lần mở trang Khen thưởng đầu tiên có dữ liệu ngay.
        /// </summary>
        internal Task NapTruocDuLieuAsync()
        {
            if (IsDisposed || Disposing) return Task.CompletedTask;
            if (!_daKhoiTao)
            {
                _daKhoiTao = true;
                using (Module_DoHieuNang.Doan("Form4_4_KhenThuong_CaNhanNamCu: TichHopGiaoDien menu chuột phải")) Module_MenuChuotPhai.TichHopGiaoDien(contextMenuStrip1);
                contextMenuStrip1.Opening += (_, _) =>
                {
                    int dong = kryptonDataGridView1_DanhSachCBCS?.CurrentCell?.RowIndex ?? -1;   // đúng dòng mà mục này sẽ mở
                    capNhatThongTinKhenThuong_ToolStripMenuItem.Text = Module_MenuChuotPhai.NoiHoTen("Cập nhật khen thưởng",
                        _danhSachHienThi != null && dong >= 0 && dong < _danhSachHienThi.Count ? _danhSachHienThi[dong].HoVaTen : null);
                };
                using (Module_DoHieuNang.Doan("Form4_4_KhenThuong_CaNhanNamCu: CauHinhStatusStrip")) CauHinhStatusStrip();
                using (Module_DoHieuNang.Doan("Form4_4_KhenThuong_CaNhanNamCu: LoadComboBoxTinhTrang")) LoadComboBoxTinhTrang();
                KhoaCacTextBox();
                InitToolTips();              // trước đây nằm SAU await -> tooltip chỉ có khi tải xong
                using (Module_DoHieuNang.Doan("Form4_4_KhenThuong_CaNhanNamCu: DinhDangDataGridHienDai")) DinhDangDataGridHienDai();   // 1 lần duy nhất (hàm tự chặn gọi lại)
            }
            return _tacVuNapDau ??= ReloadDuLieu();
        }
        /// <summary>
        /// Form4_1_KhenThuong_Vo dùng cho lần tải đầu của trang: chờ lượt đang chạy (Load vừa khởi động) và chỉ đọc lại khi CSDL đã đổi.
        /// Gọi thẳng ReloadDuLieu() lúc đang tải sẽ đặt cờ "tải thêm vòng nữa" => đọc + giải mã cả bảng 2 lần liền.
        /// Gọi trên luồng giao diện.
        /// </summary>
        private void Form4_4_KhenThuong_CaNhanNamCu_Shown(object? sender, EventArgs e)
        {
            textBox_TimKiemTheoTen.Focus();
            DongBoChieuCaoHang();   // sau khi bố cục xong: ô Krypton có thể đã đổi chiều cao so với lúc Load
        }
        private void InitToolTips()
        {
            // 1. Kiểm tra ToolTip
            if (toolTip1 == null)
                return;
            try
            {
                // 2. Cấu hình chung
                toolTip1.IsBalloon = true;
                toolTip1.ToolTipTitle = Module_HeThong.Goi_Y_Thao_Tac;
                toolTip1.ToolTipIcon = ToolTipIcon.Info;
                // Thời gian chờ trước khi hiển thị
                toolTip1.InitialDelay = 300;
                // Thời gian Tooltip hiển thị
                toolTip1.AutoPopDelay = 2500;
                // Thời gian chờ khi chuyển sang Control khác
                toolTip1.ReshowDelay = 100;
                // Cho phép hiển thị ngay cả khi Form chưa active
                toolTip1.ShowAlways = true;
                // 3. Gán Tooltip cho từng Control
                GanToolTipAnToan(
                    kryptonButton_LamMoiCacOTimKiem,
                    "Làm mới (xóa) bộ lọc tìm kiếm hiện tại");
                GanToolTipAnToan(
                    kryptonButton_GoiFromChiTietKhenThuong,
                    "Xem chi tiết thông tin khen thưởng");
                GanToolTipAnToan(
                    comboBox_LocGhiChu,
                    "Lọc theo Ghi chú (danh sách tự thu hẹp theo các ô lọc khác)");
            }
            catch (ObjectDisposedException)
            {
                // ToolTip hoặc Control đã được giải phóng trong lúc thao tác.
                // Không để chức năng Tooltip ảnh hưởng đến hoạt động chính.
            }
            catch (InvalidOperationException)
            {
                // Trạng thái WinForms không phù hợp để cấu hình Tooltip.
                // Không để chức năng Tooltip làm Form dừng hoạt động.
            }
        }
        // Thiết lập chế độ Chỉ Đọc và đổ màu xanh nhạt nhận diện bị khóa
        private void KhoaCacTextBox()
        {
            var mauXanhNhat = Color.FromArgb(230, 255, 230); // Xanh pastel nhạt dịu mắt
            Krypton.Toolkit.KryptonTextBox[] danhSachKhoa =
            {
                kryptonTextBox1_STT,
                kryptonTextBox1_HoVaTen,
                kryptonTextBox1_SoHieu,
                kryptonTextBox1_DonVi,
                kryptonTextBox1_TinhTrang,
                kryptonTextBox1_SoLuong
            };
            foreach (var ktb in danhSachKhoa)
            {
                if (ktb == null) continue;
                ktb.ReadOnly = true;
                ktb.StateCommon.Back.Color1 = mauXanhNhat;
            }
        }
        private void GanToolTipAnToan(Control control, string noiDung)
            => Module_HamDungChung.GanToolTipAnToan(toolTip1, control, noiDung);
        // Thiết lập chế độ Chỉ Đọc (Không cho phép sửa chữa)
        // HÀM BẢO VỆ DELEGATE (CHỐNG CRASH) 
        private Action SafeAction(Action action)
        {
            return () =>
            {
                if (action == null) return;
                try { action.Invoke(); }
                catch (Exception ex) { System.Diagnostics.Debug.WriteLine("Lỗi thực thi phím tắt: " + ex.Message); }
            };
        }
        private bool SafeExecute(Action action)
        {
            SafeAction(action).Invoke();
            return true;
        }
        // BẮT PHÍM TẮT TRÊN FORM
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            try
            {
                // 1. GỌI MODULE PHÍM TẮT CHUNG 
                if (Module_PhimTat.XuLy(
                    keyData,
                    actionLamMoi: SafeAction(() => lamMoi_ToolStripMenuItem.PerformClick()), // F5
                    actionLuu_TinhToan: SafeAction(() => capNhatThongTinKhenThuong_ToolStripMenuItem.PerformClick()) // Ctrl + S
                ))
                {
                    return true;
                }
                // 2. PHÍM TẮT ĐẶC THÙ RIÊNG CỦA FORM NÀY
                Keys key = keyData & Keys.KeyCode;
                Keys modifier = keyData & Keys.Modifiers;
                if (modifier == Keys.None)
                {
                    switch (key)
                    {
                        case Keys.F4: // F4: Xóa tìm kiếm
                            return SafeExecute(() => xoaTimKiem_ToolStripMenuItem.PerformClick());
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Lỗi phím tắt: " + ex.Message);
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
        private string SafeDecrypt(string? input)
        {
            if (string.IsNullOrWhiteSpace(input)) return "";
            input = input.Trim();
            string decoded = Module_BaoMatAES.GiaiMa(input);
            // Nếu giải mã thành công
            if (!string.IsNullOrEmpty(decoded)) return decoded;
            // Nếu thất bại (trả về rỗng) mà có mác v2| thì báo lỗi
            if (Module_BaoMatAES.LaChuoiMa(input)) return "[LỖI GIẢI MÃ]";
            // Nếu không có mác v2|, có thể là dữ liệu thô cũ
            return input;
        }
        public Task ReloadDuLieu()
        {
            if (IsDisposed || Disposing) return Task.CompletedTask;
            if (_taiHienTai is { IsCompleted: false })
            {
                _canTaiLai = true;
                return _taiHienTai;
            }
            _taiHienTai = ReloadVongLapAsync();
            return _taiHienTai;
        }
        /// Gọi trên luồng UI. Nếu đang tải thì KHÔNG chạy chồng: đánh dấu "cần tải lại" và chờ chính tác vụ đang chạy.
        /// (Trước đây cờ chặn là isUpdatingCombo nên trong lúc await vẫn chạy chồng được.)
        private async Task ReloadVongLapAsync()
        {
            do
            {
                _canTaiLai = false;
                await TaiVaApDungMotLanAsync();
            }
            while (_canTaiLai && !IsDisposed && !Disposing);
        }
        private async Task TaiVaApDungMotLanAsync()
        {
            var cts = new CancellationTokenSource();
            _ctsTai = cts;
            HienTienTrinh(true);
            try
            {
                // Lưới KHÔNG bị đóng băng trong lúc đọc DB (trước đây đóng băng suốt thời gian await)
                // Lần tải đầu: dùng kết quả đã đọc sẵn từ constructor; các lần sau (F5, sau khi xóa...) đọc mới như cũ
                var taiTruoc = _taiTruoc; _taiTruoc = null;
                KetQuaTai kq;
                if (taiTruoc != null)
                {
                    try
                    {
                        kq = await taiTruoc;
                        // Form dựng sẵn rồi mới mở: dữ liệu đã đổi từ lúc tải sẵn (sửa ở Form2_2_PhanLoai_DanhSach...) thì đọc lại
                        if (!string.Equals(kq.ChuKy, Module_BoLocKhenThuong.DauVetTep(_duongDanNamCu), StringComparison.Ordinal))
                            kq = await Task.Run(() => TaiDanhSachTuCSDL(cts.Token), cts.Token);
                    }
                    catch (OperationCanceledException) { throw; }
                    catch (Exception ex)
                    {
                        Debug.WriteLine("[Form4_4_KhenThuong_CaNhanNamCu] Tải sẵn lỗi, đọc lại: " + ex.Message);
                        kq = await Task.Run(() => TaiDanhSachTuCSDL(cts.Token), cts.Token);
                    }
                }
                else
                {
                    kq = await Task.Run(() => TaiDanhSachTuCSDL(cts.Token), cts.Token);
                }
                if (IsDisposed || Disposing || cts.IsCancellationRequested) return;
                using (Module_DoHieuNang.Doan("Form4_4_KhenThuong_CaNhanNamCu: ApDungDuLieuMoi (đổ dữ liệu vào lưới)")) ApDungDuLieuMoi(kq);
            }
            catch (OperationCanceledException) { }
            catch (ObjectDisposedException) { }
            catch (Exception ex)
            {
                Debug.WriteLine("Lỗi tải Form 34: " + ex);
                if (!IsDisposed && !Disposing)
                    MessageBox.Show(this, "Lỗi tải dữ liệu: " + ex.Message, "Lỗi hệ thống",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                HienTienTrinh(false);
                if (ReferenceEquals(_ctsTai, cts)) _ctsTai = null;
                cts.Dispose();
            }
        }
        // Ô trống cùng cỡ, đứng đúng chỗ thanh tiến trình (mép phải) lúc thanh ẩn => hiện / ẩn không làm các nhãn xê dịch
        private ToolStripStatusLabel? _choTrongTienTrinh;
        private void HienTienTrinh(bool hien) { }   // bỏ thanh tiến trình: chỉ báo kết nối (chấm xanh chớp) thay thế
        // Khóa sắp xếp (giống Form3_2_ThiDua_CaNhan): Đơn vị (ưu tiên) -> Đơn vị (chuẩn hóa) -> Đang công tác trước -> STT trong DanhSach -> ID -> vị trí gốc (ổn định)
        private readonly struct KhoaSapXep : IComparable<KhoaSapXep>
        {
            public readonly int Pri;
            public readonly string Dv;
            public readonly int Rank;
            public readonly int Stt;
            public readonly long Id;
            public readonly int Pos;   // vị trí trong danh sách đầu vào
            public KhoaSapXep(int pri, string dv, int rank, int stt, long id, int pos)
            { Pri = pri; Dv = dv; Rank = rank; Stt = stt; Id = id; Pos = pos; }
            public int CompareTo(KhoaSapXep o)
            {
                int c = Pri.CompareTo(o.Pri); if (c != 0) return c;
                c = string.CompareOrdinal(Dv, o.Dv); if (c != 0) return c;
                c = Rank.CompareTo(o.Rank); if (c != 0) return c;
                c = Stt.CompareTo(o.Stt); if (c != 0) return c;
                c = Id.CompareTo(o.Id); if (c != 0) return c;
                return Pos.CompareTo(o.Pos);
            }
        }
        // Bảng có cột này không? (bảng DanhSach cũ có thể chưa có cột STT)
        // Chuẩn hóa tên đơn vị CHỈ để so sánh/sắp xếp (không đổi dữ liệu hiển thị / lưu trữ).
        // Xử lý: Unicode NFC/NFD, khoảng trắng lạ (NBSP...), các loại gạch ngang, khoảng trắng quanh '-' ',' ';', hoa/thường.
        private static string ChuanHoaDonViSoSanh(string? input) => Module_DonVi.KhoaSapXep(input);
        private KetQuaTai TaiDanhSachTuCSDL(CancellationToken ct)
        {
            // KHÁC FORM34: nguồn là TỆP NĂM CŨ (_duongDanNamCu) chứ không phải CSDL4; 2 bảng độc lập nối nhau qua Số hiệu:
            //   bảng người (ThongKe_DuocKhenThuong_*): mỗi người 1 dòng;  bảng giấy khen (ThongKe_GiayKhen_*): mỗi giấy khen 1 dòng.
            // Không đồng bộ / không ghi gì khi nạp. Tình trạng chỉ để hiển thị: Số hiệu còn trong danh sách gốc (Form2_2_PhanLoai_DanhSach) = Đang công tác.
            if (string.IsNullOrEmpty(_duongDanNamCu) || !File.Exists(_duongDanNamCu))
                return new KetQuaTai(new List<ThongTinKhenThuongCBCS>(), new List<string>(), "", 0, 0);   // chưa có tệp năm cũ nào
            string chuKy = Module_BoLocKhenThuong.DauVetTep(_duongDanNamCu);   // chụp TRƯỚC khi đọc
            var conTrongDanhSach = new HashSet<string>(Module_DongBoKhenThuong.SoSanhSoHieu);
            bool coPhanLoai = false;
            if (File.Exists(_csdl2Path))
            {
                try
                {
                    using var cn2 = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(_csdl2Path, chiDoc: true));
                    cn2.Open();
                    using var cmd2 = new SqliteCommand($"SELECT SoHieu FROM {Module_TaiKhoan.BangDanhSach}", cn2);
                    using var rd2 = cmd2.ExecuteReader();
                    while (rd2.Read())
                    {
                        ct.ThrowIfCancellationRequested();
                        string sh2 = Module_DongBoKhenThuong.GiaiMa(DocChuoi(rd2, 0));
                        if (sh2.Length > 0) conTrongDanhSach.Add(sh2);
                    }
                    coPhanLoai = conTrongDanhSach.Count > 0;
                }
                catch (SqliteException ex) { Debug.WriteLine("[Form4_4_KhenThuong_CaNhanNamCu] Không đọc được danh sách gốc: " + ex.Message); }
            }
            using var cn = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(_duongDanNamCu, khongTaoMoi: true));
            cn.Open();
            try { Module_BangKhenThuong.DamBao(cn); }
            catch (SqliteException ex) { Debug.WriteLine("[Form4_4_KhenThuong_CaNhanNamCu] Không bổ sung được cột bảng khen thưởng: " + ex.Message); }
            // Giấy khen: gom theo Số hiệu (số lượng, ID, đơn vị khen) - giống Form4_2_KhenThuong_CaNhan
            var dictDVKhen = new Dictionary<string, HashSet<string>>(Module_DongBoKhenThuong.SoSanhSoHieu);
            var dictIdGK = new Dictionary<string, List<long>>(Module_DongBoKhenThuong.SoSanhSoHieu);
            var tomGiayKhen = new Dictionary<string, (string HoTen, string DonVi, string TinhTrang)>(Module_DongBoKhenThuong.SoSanhSoHieu);
            if (BangTonTai(cn, Module_CheDoDoiTuong.BangGiayKhen))
            {
                using var cmd = new SqliteCommand($"SELECT SoHieu, DonVi_Khen, ID, HoVaTen, DonVi, TinhTrang FROM {Module_CheDoDoiTuong.BangGiayKhen} ORDER BY ID", cn);
                using var rd = cmd.ExecuteReader();
                while (rd.Read())
                {
                    ct.ThrowIfCancellationRequested();
                    string sh = Module_DongBoKhenThuong.GiaiMa(DocChuoi(rd, 0));
                    if (sh.Length == 0) continue;
                    if (!tomGiayKhen.ContainsKey(sh)) tomGiayKhen[sh] = (SafeDecrypt(DocChuoi(rd, 3)), SafeDecrypt(DocChuoi(rd, 4)), DocChuoi(rd, 5).Trim());
                    if (!rd.IsDBNull(2))
                    {
                        if (!dictIdGK.TryGetValue(sh, out var dsId)) dictIdGK[sh] = dsId = new List<long>(2);
                        dsId.Add(Convert.ToInt64(rd.GetValue(2), CultureInfo.InvariantCulture));
                    }
                    string dv = SafeDecrypt(DocChuoi(rd, 1)).Trim();
                    if (dv.Length == 0) continue;
                    if (!dictDVKhen.TryGetValue(sh, out var tap)) dictDVKhen[sh] = tap = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                    tap.Add(dv);
                }
            }
            // Người: bảng người trước, rồi tới người chỉ có giấy khen (bảng người thiếu dòng) -> mọi giấy khen đều có chỗ để sửa
            var list = new List<ThongTinKhenThuongCBCS>(256);
            var daCo = new HashSet<string>(Module_DongBoKhenThuong.SoSanhSoHieu);
            var chuoiChung = new Dictionary<string, string>(StringComparer.Ordinal);
            string DungChung(string s)
            {
                if (s.Length == 0) return s;
                if (chuoiChung.TryGetValue(s, out var c)) return c;
                chuoiChung[s] = s;
                return s;
            }
            void ThemNguoi(long id, string sh, string hoTen, string donVi, string tinhTrangLuu, string ghiChu)
            {
                dictDVKhen.TryGetValue(sh, out var tapDV);
                var dsIdGK = dictIdGK.TryGetValue(sh, out var ids) ? ids.ToArray() : Array.Empty<long>();
                list.Add(new ThongTinKhenThuongCBCS
                {
                    ID = id,
                    HoVaTen = hoTen,
                    TenTim = BoLocDanhSach.ChuanHoaTimKiem(hoTen),
                    SoHieu = sh,
                    DonVi = DungChung(donVi),
                    TinhTrang = coPhanLoai ? (conTrongDanhSach.Contains(sh) ? Module_HeThong.TT_DANG_CONG_TAC : Module_HeThong.TT_CHUYEN_CONG_TAC)
                                        : (tinhTrangLuu.Length > 0 ? tinhTrangLuu : Module_HeThong.TT_CHUYEN_CONG_TAC),
                    SoLuong_Khen = dsIdGK.Length,   // đếm giấy khen thực tế (không tin số lưu sẵn)
                    GhiChu_Khen = ghiChu,
                    GhiChu_DanhSach = ghiChu,
                    STT_DanhSach = int.MaxValue,
                    TapDVKhen = tapDV ?? new HashSet<string>(StringComparer.OrdinalIgnoreCase),
                    IdGiayKhen = dsIdGK,
                    DanhSachDVKhen_An = tapDV != null ? string.Join(", ", tapDV) : ""
                });
            }
            if (BangTonTai(cn, Module_CheDoDoiTuong.BangKhenThuongNguoi))
            {
                using var cmd = new SqliteCommand($"SELECT ID, SoHieu, HoVaTen, DonVi, TinhTrang, GhiChu_Khen FROM {Module_CheDoDoiTuong.BangKhenThuongNguoi} ORDER BY ID", cn);
                using var rd = cmd.ExecuteReader();
                while (rd.Read())
                {
                    ct.ThrowIfCancellationRequested();
                    string sh = Module_DongBoKhenThuong.GiaiMa(DocChuoi(rd, 1));
                    if (sh.Length == 0 || !daCo.Add(sh)) continue;   // Số hiệu trùng: lấy dòng đầu
                    ThemNguoi(rd.IsDBNull(0) ? 0 : Convert.ToInt64(rd.GetValue(0), CultureInfo.InvariantCulture), sh,
                        SafeDecrypt(DocChuoi(rd, 2)), SafeDecrypt(DocChuoi(rd, 3)), DocChuoi(rd, 4).Trim(), SafeDecrypt(DocChuoi(rd, 5)));
                }
            }
            foreach (var kv in tomGiayKhen)
                if (daCo.Add(kv.Key)) ThemNguoi(0, kv.Key, kv.Value.HoTen, kv.Value.DonVi, kv.Value.TinhTrang, "");
            // Sắp xếp giống Form3_2_ThiDua_CaNhan/Form4_2_KhenThuong_CaNhan: Đơn vị (ưu tiên) -> Đơn vị (chuẩn hóa) -> Đang công tác trước -> ID -> vị trí
            var uuTien = new Dictionary<string, int>(Module_DonVi.SoSanhBang);
            foreach (var dv in Module_DonVi.LayDanhSachDonViUuTienArray())
                if (!string.IsNullOrWhiteSpace(dv)) uuTien.TryAdd(dv, uuTien.Count);
            var thongTinDonVi = new Dictionary<string, (int Pri, string Key)>(StringComparer.Ordinal);
            var khoa = new KhoaSapXep[list.Count];
            for (int i = 0; i < khoa.Length; i++)
            {
                var r = list[i];
                string donVi = r.DonVi ?? "";
                if (!thongTinDonVi.TryGetValue(donVi, out var di))
                {
                    di = (uuTien.TryGetValue(donVi, out int pri) ? pri : int.MaxValue, ChuanHoaDonViSoSanh(donVi));
                    thongTinDonVi[donVi] = di;
                }
                int rank = string.Equals((r.TinhTrang ?? "").Trim(), Module_HeThong.TT_DANG_CONG_TAC, StringComparison.OrdinalIgnoreCase) ? 0 : 1;
                khoa[i] = new KhoaSapXep(di.Pri, di.Key, rank, r.STT_DanhSach, r.ID, i);
            }
            Array.Sort(khoa);
            var daSapXep = new List<ThongTinKhenThuongCBCS>(khoa.Length);
            foreach (var k in khoa) daSapXep.Add(list[k.Pos]);
            var donViChuan = Module_DonVi.GetDanhSachDonVi() ?? new List<string>();
            return new KetQuaTai(daSapXep, donViChuan, chuKy, 0, 0);
        }
        //Luồng UI. Đóng băng lưới CHỈ trong đoạn cập nhật ngắn này.</summary>
        private void ApDungDuLieuMoi(KetQuaTai kq)
        {
            var grid = kryptonDataGridView1_DanhSachCBCS;
            if (grid == null || grid.IsDisposed) return;
            _danhSachGoc = kq.DanhSach;
            int soCaNhan = 0;
            foreach (var x in kq.DanhSach) soCaNhan += x.SoLuong_Khen;
            ChuKyLucTai = kq.ChuKy;
            bool dongBang = grid.IsHandleCreated;
            if (dongBang) SendMessage(grid.Handle, WM_SETREDRAW, 0, null);
            try
            {
                DinhDangDataGridHienDai();            // no-op sau lần đầu (không dựng lại cột mỗi lần reload)
                CapNhatComboBoxTuList(kq.DonViChuan);
                ApDungBoLoc();                        // LUÔN áp lại bộ lọc đang chọn -> lưới và combo luôn khớp nhau
            }
            finally
            {
                if (dongBang && grid.IsHandleCreated) SendMessage(grid.Handle, WM_SETREDRAW, 1, null);
                grid.Invalidate();
            }
            DaLoadDuLieu = true;
        }
        private static void NapItemsVaKhoiPhuc(ComboBox cb, List<string> items)
        {
            string luuCu = cb.Text?.Trim() ?? "";
            cb.BeginUpdate();
            try
            {
                cb.Items.Clear();
                cb.Items.Add(Module_HeThong.Tat_Ca);
                if (items.Count > 0) cb.Items.AddRange(items.Cast<object>().ToArray());
                int idx = luuCu.Length > 0 ? cb.FindStringExact(luuCu) : -1;
                cb.SelectedIndex = idx >= 0 ? idx : 0;
            }
            finally
            {
                cb.EndUpdate();
            }
        }
        private static bool BangTonTai(SqliteConnection conn, string tenBang)
        {
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT 1 FROM sqlite_master WHERE type = 'table' AND name = $ten LIMIT 1;";
            cmd.Parameters.AddWithValue("$ten", tenBang);
            return cmd.ExecuteScalar() != null;
        }
        private void ApDungBoLoc()
        {
            if (isUpdatingCombo || IsDisposed || Disposing) return;
            timKiemTimer?.Stop();   // hủy debounce đang chờ -> không lọc lần 2 vô ích
            try
            {
                var goc = _danhSachGoc;
                if (goc == null) return;
                // Tìm tên: KHÔNG phân biệt dấu/hoa thường, nhiều từ thì từ nào cũng phải có ("nguyen van" khớp "Nguyễn Văn An")
                string[] tu = (textBox_TimKiemTheoTen?.Text ?? "").Trim().Length == 0
                    ? Array.Empty<string>()
                    : BoLocDanhSach.ChuanHoaTimKiem(textBox_TimKiemTheoTen!.Text.Trim())
                        .Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
                string dvCongTac = LayGiaTriLoc(comboBox_TimKiemDonVi);
                string tinhTrang = LayGiaTriLoc(comboBox_TinhTrangCongTac);
                string dvKhen = LayGiaTriLoc(comboBox1_DonViKhenThuong);
                string locKhen = LayGiaTriLoc(comboBox_LocKhenThuong);
                string ghiChu = Module_BoLocKhenThuong.GiaTriLoc(comboBox_LocGhiChu);   // theo chỉ số: ghi chú trùng chữ "Tất cả" vẫn lọc được
                var ketQua = new List<ThongTinKhenThuongCBCS>(goc.Count);
                // BỘ LỌC KÉP (1 lượt duyệt): combo Đơn vị chỉ liệt kê đơn vị còn người thỏa MỌI bộ lọc khác, combo Đơn vị khen
                // thưởng / Ghi chú cũng vậy => chọn đơn vị A thì danh sách đơn vị khen chỉ còn nơi đã khen A, và ngược lại.
                var conDonVi = new HashSet<string>(Module_DonVi.SoSanhBang);
                var conDVKhen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                var conGhiChu = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                string khoaDvCongTac = Module_DonVi.GiaTriSoKhop(dvCongTac);
                foreach (var x in goc)
                {
                    if (tinhTrang.Length > 0 &&
                        !string.Equals(x.TinhTrang, tinhTrang, StringComparison.OrdinalIgnoreCase)) continue;
                    if (locKhen.Length > 0 && !KhopLocKhenThuong(locKhen, x.SoLuong_Khen)) continue;
                    if (tu.Length > 0 && !Module_BoLocKhenThuong.KhopTuKhoa(x.TenTim ?? "", tu)) continue;
                    bool okDv = dvCongTac.Length == 0 || string.Equals(Module_DonVi.GiaTriSoKhop(x.DonVi), khoaDvCongTac, StringComparison.Ordinal);
                    // So khớp CHÍNH XÁC theo tập (bản cũ dùng IndexOf nên "Sư đoàn" khớp nhầm "Sư đoàn 10")
                    bool okKhen = dvKhen.Length == 0 || x.TapDVKhen?.Contains(dvKhen) == true;
                    string gc = BoLocDanhSach.ChuanGhiChu(x.GhiChu_DanhSach);
                    bool okGc = ghiChu.Length == 0 || string.Equals(gc, ghiChu, StringComparison.OrdinalIgnoreCase);
                    if (okKhen && okGc && !string.IsNullOrWhiteSpace(x.DonVi)) conDonVi.Add(x.DonVi);
                    if (okDv && okGc && x.TapDVKhen != null) conDVKhen.UnionWith(x.TapDVKhen);
                    if (okDv && okKhen && gc.Length > 0 && GhiChuHopLe(gc)) conGhiChu.Add(gc);
                    if (okDv && okKhen && okGc) ketQua.Add(x);
                }
                CapNhatComboBoLocKep(conDonVi, conDVKhen, conGhiChu);
                // Cùng đúng tập người (cùng thứ tự) như đang hiển thị -> không đụng tới lưới (giữ dòng đang chọn, vị trí cuộn)
                var cu = _danhSachHienThi;
                bool giongHet = cu != null && cu.Count == ketQua.Count;
                if (giongHet)
                {
                    for (int i = 0; i < ketQua.Count; i++)
                        if (!ReferenceEquals(cu![i], ketQua[i])) { giongHet = false; break; }
                }
                var grid = kryptonDataGridView1_DanhSachCBCS;
                if (!giongHet)
                {
                    _danhSachHienThi = ketQua;
                    if (grid != null && !grid.IsDisposed && grid.Columns.Count > 0)
                    {
                        // Tắt vẽ + đổi số dòng theo cách nhanh (RowCount giảm từng dòng là nguyên nhân treo hàng chục giây)
                        // Tập người đã đổi -> bỏ chọn để dòng đang chọn (và thao tác xóa nhiều dòng) không trỏ nhầm người khác
                        using var _ = Module_LuoiAo.TamDungVe(grid);
                        Module_LuoiAo.DatSoDong(grid, ketQua.Count, boChon: true);
                        grid.Invalidate();
                    }
                }
                CapNhatThongKeQuanSo();
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Lỗi lọc: " + ex);
            }
        }
        private void BoLoc_ValueChanged(object? sender, EventArgs e)
        {
            XoaThongTinKhiDoiBoLoc();
            ApDungBoLoc();
        }
        // Người dùng đổi bộ lọc -> xóa trắng các ô thông tin chi tiết và bỏ chọn dòng trên lưới.
        // Bỏ qua lúc phần mềm tự nạp lại danh sách combo (bộ lọc kép, nạp dữ liệu).
        private void XoaThongTinKhiDoiBoLoc()
        {
            if (isUpdatingCombo || IsDisposed || Disposing) return;
            ClearCacTextBoxChiTiet();
            var grid = kryptonDataGridView1_DanhSachCBCS;
            if (grid == null || grid.IsDisposed) return;
            grid.CurrentCell = null;
            grid.ClearSelection();
        }
        private List<string> _dsDonViChuan = new();
        /// <summary>Nạp lại 2 combo đơn vị + combo Ghi chú theo bộ lọc kép (không kích hoạt lọc lại; danh sách không đổi thì không đụng tới combo).</summary>
        private void CapNhatComboBoLocKep(HashSet<string> conDonVi, HashSet<string> conDVKhen, HashSet<string> conGhiChu)
        {
            bool cu = isUpdatingCombo;
            isUpdatingCombo = true;
            try
            {
                Module_BoLocKhenThuong.NapLaiCombo(comboBox_TimKiemDonVi,
                    Module_BoLocKhenThuong.SapTheoThuTuChuan(conDonVi, _dsDonViChuan), Module_HeThong.Tat_Ca);
                Module_BoLocKhenThuong.NapLaiCombo(comboBox1_DonViKhenThuong,
                    Module_BoLocKhenThuong.SapABC(conDVKhen), Module_HeThong.Tat_Ca);
                if (Module_BoLocKhenThuong.NapLaiCombo(comboBox_LocGhiChu, Module_BoLocKhenThuong.SapABC(conGhiChu), Module_HeThong.Tat_Ca))
                    Module_BoLocKhenThuong.DatRongDanhSach(comboBox_LocGhiChu);
            }
            finally { isUpdatingCombo = cu; }
        }
        private static string LayGiaTriLoc(ComboBox? cb)
        {
            string v = cb?.Text?.Trim() ?? "";
            return string.Equals(v, Module_HeThong.Tat_Ca, StringComparison.Ordinal) ? "" : v;
        }
        private static string DocChuoi(SqliteDataReader rd, int i) => rd.IsDBNull(i) ? "" : (Convert.ToString(rd.GetValue(i), CultureInfo.InvariantCulture) ?? "");
        // PHẦN 6 — LƯỚI: ĐỊNH DẠNG MỘT LẦN, VẼ NHANH, CHỌN NHIỀU DÒNG KHÔNG TỐN RAM
        private void DinhDangDataGridHienDai()
        {
            var grid = kryptonDataGridView1_DanhSachCBCS;
            if (grid == null || grid.IsDisposed) return;
            if (_gridDaDinhDang) return;     // Trước đây: mỗi lần reload lại xóa + tạo lại cả 6 cột + đặt lại toàn bộ style
            grid.SuspendLayout();
            try
            {
                _fontBold ??= new Font(grid.Font, FontStyle.Bold);
                typeof(DataGridView).GetProperty("DoubleBuffered",
                        System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
                    ?.SetValue(grid, true, null);
                grid.EnableHeadersVisualStyles = false;
                grid.BackgroundColor = Color.White;
                grid.StateCommon.Background.Color1 = Color.White;
                grid.StateCommon.DataCell.Back.Color1 = Color.White;
                grid.BorderStyle = BorderStyle.None;
                grid.StateCommon.DataCell.Border.Color1 = Color.FromArgb(235, 235, 235);
                grid.StateCommon.DataCell.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.All;
                grid.StateCommon.DataCell.Border.Width = 1;
                grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
                grid.ColumnHeadersHeight = grid.Font.Height + 22;
                grid.StateCommon.HeaderColumn.Back.Color1 = Color.FromArgb(180, 210, 240);
                grid.StateCommon.HeaderColumn.Back.Color2 = Color.FromArgb(180, 210, 240);
                grid.StateCommon.HeaderColumn.Content.Color1 = Color.FromArgb(30, 30, 30);
                grid.StateCommon.HeaderColumn.Content.Font = _fontBold;
                grid.StateCommon.HeaderColumn.Border.Color1 = Color.FromArgb(150, 180, 210);
                grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                grid.StateSelected.DataCell.Back.Color1 = Color.FromArgb(232, 244, 253);
                grid.StateSelected.DataCell.Back.Color2 = Color.FromArgb(232, 244, 253);
                grid.StateSelected.DataCell.Content.Color1 = Color.FromArgb(0, 102, 204);
                grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
                grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
                grid.AllowUserToResizeRows = false;
                grid.AllowUserToOrderColumns = false;
                grid.RowTemplate.Height = grid.Font.Height + 14;
                grid.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
                grid.DefaultCellStyle.Padding = new Padding(4, 0, 4, 0);
                grid.ReadOnly = true;
                grid.MultiSelect = true;
                grid.StandardTab = true;
                grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                grid.EditMode = DataGridViewEditMode.EditProgrammatically;
                grid.AllowUserToAddRows = false;
                grid.AllowUserToDeleteRows = false;
                grid.RowHeadersVisible = true;
                grid.RowHeadersWidth = 50;
                grid.VirtualMode = true;
                if (grid.DataSource != null) grid.DataSource = null;
                if (grid.Columns.Count > 0) grid.Columns.Clear();
                // THỨ TỰ CỘT PHẢI KHỚP các hằng COT_* ở trên
                var cauHinhCot = new[]
                {
            (Ten: "HoVaTen",         TieuDe: Module_HeThong.TieuDeCot.HoVaTen,            Rong: 350, Fill: DataGridViewAutoSizeColumnMode.None, CanLe: DataGridViewContentAlignment.MiddleLeft,   InDam: false, MauChu: Color.Empty),
            (Ten: "SoHieu",          TieuDe: Module_HeThong.TieuDeCot.SoHieu,              Rong: 120, Fill: DataGridViewAutoSizeColumnMode.None, CanLe: DataGridViewContentAlignment.MiddleCenter, InDam: false, MauChu: Color.Empty),
            (Ten: "DonVi",           TieuDe: Module_HeThong.TieuDeCot.DonVi,               Rong: 180, Fill: DataGridViewAutoSizeColumnMode.None, CanLe: DataGridViewContentAlignment.MiddleCenter, InDam: false, MauChu: Color.Empty),
            (Ten: "TinhTrang",       TieuDe: "Tình trạng",           Rong: 160, Fill: DataGridViewAutoSizeColumnMode.None, CanLe: DataGridViewContentAlignment.MiddleCenter, InDam: false, MauChu: Color.Empty),
            (Ten: "SoLuong_Khen",    TieuDe: "Tổng số khen thưởng",  Rong: 180, Fill: DataGridViewAutoSizeColumnMode.None, CanLe: DataGridViewContentAlignment.MiddleCenter, InDam: true,  MauChu: Color.FromArgb(0, 102, 204)),
            (Ten: "GhiChu_DanhSach", TieuDe: Module_HeThong.TieuDeCot.GhiChu,              Rong: 120, Fill: DataGridViewAutoSizeColumnMode.Fill, CanLe: DataGridViewContentAlignment.MiddleLeft,   InDam: false, MauChu: Color.DarkSlateGray)
        };
                foreach (var cot in cauHinhCot)
                {
                    var col = new DataGridViewTextBoxColumn
                    {
                        Name = cot.Ten,
                        HeaderText = cot.TieuDe,
                        Width = cot.Rong,
                        AutoSizeMode = cot.Fill
                    };
                    if (cot.Fill == DataGridViewAutoSizeColumnMode.Fill) col.MinimumWidth = cot.Rong;
                    col.DefaultCellStyle.Alignment = cot.CanLe;
                    if (cot.Ten == "GhiChu_DanhSach") col.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                    if (cot.InDam || cot.MauChu != Color.Empty)
                    {
                        col.DefaultCellStyle.Font = cot.InDam ? _fontBold : grid.Font;
                        if (cot.MauChu != Color.Empty) col.DefaultCellStyle.ForeColor = cot.MauChu;
                    }
                    grid.Columns.Add(col);
                }
                grid.CellValueNeeded -= Grid_CellValueNeeded;
                grid.CellValueNeeded += Grid_CellValueNeeded;
                _gridDaDinhDang = true;
            }
            finally
            {
                grid.ResumeLayout();
            }
        }
        private void Grid_CellValueNeeded(object? sender, DataGridViewCellValueEventArgs e)
        {
            var ds = _danhSachHienThi;
            if (ds == null || (uint)e.RowIndex >= (uint)ds.Count) return;
            var c = ds[e.RowIndex];
            // Switch theo chỉ số cột (bản cũ tra Columns[i].Name rồi so chuỗi cho MỖI ô được vẽ)
            switch (e.ColumnIndex)
            {
                case COT_HOTEN: e.Value = c.HoVaTen; break;
                case COT_SOHIEU: e.Value = c.SoHieu; break;
                case COT_DONVI: e.Value = c.DonVi; break;
                case COT_TINHTRANG: e.Value = c.TinhTrang; break;
                case COT_SOLUONG: e.Value = c.SoLuong_Khen; break;
                case COT_GHICHU: e.Value = c.GhiChu_DanhSach ?? ""; break;
            }
        }
        // 🔥 HÀM TỰ VẼ ICON VÀO CỘT HỌ VÀ TÊN DỰA VÀO ĐIỀU KIỆN SỐ LƯỢNG KHEN THƯỞNG
        // 🔥 HÀM TỰ VẼ ICON VÀ CHỮ - ĐÃ XÓA SẠCH ĐƯỜNG KẺ VIỀN CỦA CỘT
        private void KryptonDataGridView1_DanhSachCBCS_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != COT_HOTEN) return;   // so int thay vì so chuỗi tên cột
            // Chỉ nền + nền bôi đen (KHÔNG Border/Focus => ô có icon không bị vẽ viền riêng)
            e.Paint(e.CellBounds, Module_IconLuoi.PhanNenO);
            string hoVaTen = e.Value?.ToString() ?? "";
            var ds = _danhSachHienThi;
            int soLuongKhen = (ds != null && e.RowIndex < ds.Count) ? ds[e.RowIndex].SoLuong_Khen : 0;
            int paddingLeft = 6, paddingIconText = 6;
            int xIcon = e.CellBounds.X + paddingLeft;
            int textStartX = xIcon;
            if (soLuongKhen > 0)
                textStartX = Module_IconLuoi.VeTrongO(e.Graphics!, Module_IconLuoi.Loai.KhenThuong, e.CellBounds, xIcon,
                                                      Module_IconLuoi.CoTheoDpi(this)) + paddingIconText;
            if (hoVaTen.Length > 0)
            {
                var textBounds = new Rectangle(textStartX, e.CellBounds.Y,
                    Math.Max(0, e.CellBounds.Width - (textStartX - e.CellBounds.X)), e.CellBounds.Height);
                bool dangChon = (e.State & DataGridViewElementStates.Selected) != 0;
                Color mau = dangChon ? e.CellStyle!.SelectionForeColor : e.CellStyle!.ForeColor;
                TextRenderer.DrawText(e.Graphics!, hoVaTen, e.CellStyle!.Font, textBounds, mau,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
            }
            e.Handled = true;
        }
        private void LoadComboBoxTinhTrang()
        {
            if (comboBox_TinhTrangCongTac == null) return;
            bool cu = isUpdatingCombo;
            isUpdatingCombo = true;
            try
            {
                comboBox_TinhTrangCongTac.BeginUpdate();
                comboBox_TinhTrangCongTac.Items.Clear();
                comboBox_TinhTrangCongTac.Items.Add(Module_HeThong.Tat_Ca);
                comboBox_TinhTrangCongTac.Items.Add(Module_HeThong.TT_DANG_CONG_TAC);
                comboBox_TinhTrangCongTac.Items.Add(Module_HeThong.TT_CHUYEN_CONG_TAC);
                comboBox_TinhTrangCongTac.SelectedIndex = 0;
            }
            finally
            {
                comboBox_TinhTrangCongTac.EndUpdate();
                isUpdatingCombo = cu;   // luôn trả cờ, kể cả khi lỗi (trước đây có thể kẹt true mãi)
            }
        }
        private void KryptonDataGridView1_DanhSachCBCS_RowPostPaint(object? sender, DataGridViewRowPostPaintEventArgs e)
        {
            if (sender is not DataGridView grid) return;
            // Bản cũ: new StringFormat() cho MỖI dòng MỖI lần vẽ và không Dispose -> rò rỉ GDI+, giật khi cuộn
            var bounds = new Rectangle(e.RowBounds.Left, e.RowBounds.Top, grid.RowHeadersWidth, e.RowBounds.Height);
            TextRenderer.DrawText(e.Graphics, (e.RowIndex + 1).ToString(CultureInfo.InvariantCulture), grid.Font, bounds,
                SystemColors.ControlText,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }
        // Sự kiện Click vào Grid đổ dữ liệu xuống TextBox
        private void KryptonDataGridView1_DanhSachCBCS_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < _danhSachHienThi.Count)
            {
                var cbcs = _danhSachHienThi[e.RowIndex];
                if (kryptonTextBox1_STT != null) kryptonTextBox1_STT.Text = (e.RowIndex + 1).ToString();
                if (kryptonTextBox1_HoVaTen != null) kryptonTextBox1_HoVaTen.Text = cbcs.HoVaTen;
                if (kryptonTextBox1_SoHieu != null) kryptonTextBox1_SoHieu.Text = cbcs.SoHieu;
                if (kryptonTextBox1_DonVi != null) kryptonTextBox1_DonVi.Text = cbcs.DonVi;
                if (kryptonTextBox1_TinhTrang != null) kryptonTextBox1_TinhTrang.Text = cbcs.TinhTrang;
                if (kryptonTextBox1_SoLuong != null) kryptonTextBox1_SoLuong.Text = cbcs.SoLuong_Khen.ToString();
            }
        }
        /// Hàm đếm và cập nhật thống kê trên StatusStrip dựa vào dữ liệu đang hiển thị trên lưới
        public void CapNhatThongKeQuanSo()
        {
            if (IsDisposed || Disposing) return;
            if (InvokeRequired) { BeginInvoke(new Action(CapNhatThongKeQuanSo)); return; }
            var ds = _danhSachHienThi;
            if (ds == null) return;
            // 1 lượt duy nhất (bản cũ duyệt 4 lượt LINQ)
            int tong = 0, dang = 0, chuyen = 0, duocKhen = 0;
            foreach (var x in ds)
            {
                if (!string.IsNullOrWhiteSpace(x.SoHieu)) tong++;
                if (string.Equals(x.TinhTrang, Module_HeThong.TT_DANG_CONG_TAC, StringComparison.OrdinalIgnoreCase)) dang++;
                else if (string.Equals(x.TinhTrang, Module_HeThong.TT_CHUYEN_CONG_TAC, StringComparison.OrdinalIgnoreCase)) chuyen++;
                if (x.SoLuong_Khen > 0) duocKhen++;
            }
            GanText(toolStripStatusLabel1, $"Tổng cộng: {tong} {Module_HeThong.Tu_dong_chi}");
            GanText(toolStripStatusLabel2, $"{Module_HeThong.TT_DANG_CONG_TAC}: {dang} {Module_HeThong.Tu_dong_chi}");
            GanText(toolStripStatusLabel3, $"{Module_HeThong.TT_CHUYEN_CONG_TAC}: {chuyen} {Module_HeThong.Tu_dong_chi}");
            if (toolStripStatusLabel4 != null)
            {
                if (duocKhen > 0)
                {
                    GanText(toolStripStatusLabel4, $"{Module_CheDoDoiTuong.TenDoiTuongHienTai} đã khen thưởng: {duocKhen} {Module_HeThong.Tu_dong_chi}");
                    if (!toolStripStatusLabel4.Visible) toolStripStatusLabel4.Visible = true;
                }
                else if (toolStripStatusLabel4.Visible)
                {
                    toolStripStatusLabel4.Visible = false;
                }
            }
        }
        // Chỉ gán khi khác -> tránh StatusStrip layout lại vô ích
        private static void GanText(ToolStripItem? item, string text)
        {
            if (item != null && item.Text != text) item.Text = text;
        }
        private void CauHinhStatusStrip()
        {
            // Tất cả mục xếp liền nhau từ trái sang, cách đều (không Spring): chấm kết nối, chữ kết nối, rồi các thống kê
            foreach (var it in new ToolStripStatusLabel?[] { toolStripStatusLabel1, toolStripStatusLabel2, toolStripStatusLabel3, toolStripStatusLabel4 })
            {
                if (it == null) continue;
                it.Spring = false;
                it.TextAlign = ContentAlignment.MiddleLeft;
                it.Margin = new Padding(0, 3, Module_BoCucThichUng.Px(this, 22), 2);
            }
        }
        // Bấm đúp / nút "Quản lý giấy khen": mở Form4_6_KhenThuong_ChiTiet (bản sao Form4_6_KhenThuong_ChiTiet cho tệp năm cũ) của người đang chọn
        private void KryptonDataGridView1_DanhSachCBCS_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                kryptonButton_GoiFromChiTietKhenThuong_Click(sender, e);
            }
        }
        private bool _dangMoChiTiet;
        private const int ChoNapChiTietKhenThuongToiDaMs = 400;
        /// <summary>Form4_1_KhenThuong_Vo hứng: đưa Form4_6_KhenThuong_ChiTiet lên TRONG phần mềm (không mở cửa sổ rời), giống Form4_2_KhenThuong_CaNhan -> Form4_6_KhenThuong_ChiTiet.</summary>
        public event Action<Form, string>? YeuCauLongFormVaoPanel;
        private async void kryptonButton_GoiFromChiTietKhenThuong_Click(object? sender, EventArgs e)
        {
            if (_dangMoChiTiet) return;
            var grid = kryptonDataGridView1_DanhSachCBCS;
            var ds = _danhSachHienThi;
            int rowIndex = grid?.CurrentCell?.RowIndex ?? -1;
            if (ds == null || rowIndex < 0 || rowIndex >= ds.Count || string.IsNullOrWhiteSpace(ds[rowIndex].SoHieu))
            {
                MessageBox.Show(this, "Vui lòng chọn một Cán bộ chiến sĩ từ danh sách trước khi xem chi tiết!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var handler = YeuCauLongFormVaoPanel;
            if (handler == null || string.IsNullOrEmpty(_duongDanNamCu)) return;
            var cb = ds[rowIndex];
            // ID giấy khen đã đọc sẵn chỉ dùng được khi tệp chưa đổi kể từ lần nạp (không thì Form4_6_KhenThuong_ChiTiet tự quét lại bảng)
            long[]? idGiayKhen = string.Equals(ChuKyLucTai, Module_BoLocKhenThuong.DauVetTep(_duongDanNamCu), StringComparison.Ordinal) ? cb.IdGiayKhen : null;
            _dangMoChiTiet = true;
            Form4_6_KhenThuong_ChiTiet? form35 = null;
            try
            {
                // Vào sửa dữ liệu năm cũ: Admin phải xác thực (Form1_4_HeThong_XacMinhAdmin) rồi mới mở, và ghi nhật ký hành động
                using (var xm = Form1_4_HeThong_XacMinhAdmin.Lay(topMost: true))
                    if (xm.ShowDialog(this) != DialogResult.OK) return;
                if (IsDisposed || !Visible) return;
                GhiNhatKyNamCu($"Mở cập nhật khen thưởng năm cũ {_tenNam}: {cb.HoVaTen} (SH: {cb.SoHieu})");
                form35 = Form4_6_KhenThuong_ChiTiet.Muon(_duongDanNamCu, _tenNam);
                form35.DaXacMinh = true;
                var nap = form35.NhanDuLieuTuKhenThuongCaNhan(cb.HoVaTen ?? "", cb.SoHieu, cb.DonVi ?? "", cb.TinhTrang ?? "", this, rowIndex, idGiayKhen);
                await Task.WhenAny(nap, Task.Delay(ChoNapChiTietKhenThuongToiDaMs));   // hiện 1 lần đã đủ giấy khen; quá lâu thì mở trước, dữ liệu vào sau
                if (IsDisposed || form35.IsDisposed || !Visible) { form35.Tra(); return; }   // trong lúc chờ đã sang trang khác
                var hien = form35; form35 = null;   // từ đây Form4_1_KhenThuong_Vo giữ + tự hủy khi đóng
                handler.Invoke(hien, $"Giấy khen cá nhân năm {_tenNam}");
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[Form4_4_KhenThuong_CaNhanNamCu] Mở Form4_6_KhenThuong_ChiTiet: " + ex.Message);
                try { form35?.Tra(); } catch { }
            }
            finally { _dangMoChiTiet = false; }
        }
        private readonly Dictionary<TheBoGocF4, string> _tieuDeGoc = new();
        /// <summary>Thẻ 2, 3, 4: ghép " năm {số năm đang chọn}" vào cuối tiêu đề (sau chữ CBCS / Tân binh / Học viên).</summary>
        private void CapNhatTieuDeTheoNam()
        {
            foreach (var the in new[] { "the_groupBox1_TimKiemThongTinCBCS", "the_groupBox1", "the_kryptonDataGridView1_DanhSachCBCS" })
            {
                if (Controls.Find(the, true).FirstOrDefault() is not TheBoGocF4 c) continue;
                if (!_tieuDeGoc.TryGetValue(c, out string? goc)) _tieuDeGoc[c] = goc = c.TieuDe;
                c.TieuDe = string.IsNullOrEmpty(_tenNam) ? goc : $"{goc} năm {_tenNam}";
                c.Invalidate();
            }
        }
        /// <summary>
        /// Mọi ô trên cùng 1 hàng (ô họ tên, combo, nút Xóa lọc, nút Cập nhật) cao BẰNG NHAU, lấy chuẩn là ô nhập họ tên.
        /// Combo gốc chỉ cao theo cỡ chữ nên chuyển sang OwnerDrawFixed để đặt được chiều cao (hình vẽ thật do ô vẽ tay đảm nhiệm).
        /// </summary>
        private void DongBoChieuCaoHang()
        {
            int h = textBox_TimKiemTheoTen.Height;
            if (h < 20) return;
            foreach (var cb in new[] { comboBox_TimKiemDonVi, comboBox_TinhTrangCongTac, comboBox1_DonViKhenThuong, comboBox_LocKhenThuong, comboBox_ChonCSDLNam })
            {
                if (cb == null || cb.IsDisposed) continue;
                if (cb.DrawMode != DrawMode.OwnerDrawFixed) cb.DrawMode = DrawMode.OwnerDrawFixed;
                for (int lan = 0; lan < 3 && cb.Height != h; lan++)
                    cb.ItemHeight = Math.Max(8, cb.ItemHeight + (h - cb.Height));
            }
            foreach (var nut in new Control[] { kryptonButton_LamMoiCacOTimKiem, kryptonButton_GoiFromChiTietKhenThuong })
                if (nut.Height != h) nut.Height = h;
            foreach (var o in new Control[] { kryptonTextBox1_STT, kryptonTextBox1_HoVaTen, kryptonTextBox1_SoHieu, kryptonTextBox1_DonVi, kryptonTextBox1_TinhTrang, kryptonTextBox1_SoLuong })
                if (o.Height != h) o.Height = h;
        }
        // ===================== CHỈ BÁO KẾT NỐI (thay thanh tiến trình) =====================
        private ToolStripStatusLabel? _chamKetNoi, _chuKetNoi;
        private System.Windows.Forms.Timer? _nhapNhayTimer;
        private bool _chamSang = true;
        private Bitmap? _chamAnhSang, _chamAnhMo, _chamAnhXam;
        private Label? _nhanKhongCoCsdl;
        private static readonly Color XanhLa = Color.FromArgb(22, 163, 74);
        private static Bitmap VeCham(Color mau, int px)
        {
            var bm = new Bitmap(px, px);
            using var g = Graphics.FromImage(bm);
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using var b = new SolidBrush(mau);
            g.FillEllipse(b, 1, 1, px - 3, px - 3);
            return bm;
        }
        /// <summary>
        /// Bỏ thanh tiến trình; bên phải thanh trạng thái hiện chấm tròn xanh lá CHỚP NHÁY (như biểu tượng đang kết nối mạng) và chữ xanh lá
        /// "Đang kết nối CSDL năm {năm}". Không có CSDL năm cũ nào: lưới ẩn, hiện dòng "Hệ thống không phát hiện CSDL năm cũ".
        /// </summary>
        private void ThemChiBaoKetNoi()
        {
            var strip = kryptonStatusStrip1;
            strip.Items.Remove(toolStripProgressBar1_LamMoi);
            if (_choTrongTienTrinh != null) { strip.Items.Remove(_choTrongTienTrinh); _choTrongTienTrinh = null; }
            int px = Math.Max(12, Module_BoCucThichUng.Px(this, 12));
            _chamAnhSang = VeCham(XanhLa, px);
            _chamAnhMo = VeCham(Color.FromArgb(187, 247, 208), px);
            _chamAnhXam = VeCham(Color.FromArgb(156, 163, 175), px);
            _chuKetNoi = new ToolStripStatusLabel { Name = "toolStripStatusLabel_KetNoi", ForeColor = XanhLa, Margin = new Padding(0, 3, Module_BoCucThichUng.Px(this, 22), 2) };
            _chamKetNoi = new ToolStripStatusLabel { Name = "toolStripStatusLabel_Cham", ImageScaling = ToolStripItemImageScaling.None, Image = _chamAnhSang, Margin = new Padding(Module_BoCucThichUng.Px(this, 6), 3, 2, 2) };
            _chuKetNoi.Font = toolStripStatusLabel1.Font;   // cùng kiểu chữ với các nhãn thống kê (chỉ khác màu xanh lá)
            strip.Items.Insert(0, _chuKetNoi);   // đứng đầu thanh: chấm tròn, chữ kết nối, rồi icon người + các thống kê
            strip.Items.Insert(0, _chamKetNoi);
            _nhapNhayTimer = new System.Windows.Forms.Timer { Interval = 650 };
            _nhapNhayTimer.Tick += (_, _) =>
            {
                if (_chamKetNoi == null || string.IsNullOrEmpty(_duongDanNamCu) || !Visible) return;
                _chamSang = !_chamSang;
                _chamKetNoi.Image = _chamSang ? _chamAnhSang : _chamAnhMo;
            };
            _nhapNhayTimer.Start();
            Disposed += (_, _) => { _nhapNhayTimer?.Stop(); _nhapNhayTimer?.Dispose(); _chamAnhSang?.Dispose(); _chamAnhMo?.Dispose(); _chamAnhXam?.Dispose(); };
            // dòng thông báo thay cho lưới khi không có CSDL năm cũ (nằm trong thẻ bảng, cùng chỗ với lưới)
            if (kryptonDataGridView1_DanhSachCBCS.Parent is Control cha)
            {
                _nhanKhongCoCsdl = new Label
                {
                    Name = "label_KhongCoCsdlNamCu", Text = "Hệ thống không phát hiện CSDL năm cũ", TextAlign = ContentAlignment.MiddleCenter,
                    Font = new Font(Module_HeThong.TenFontHeThongDam, 13F, FontStyle.Bold, GraphicsUnit.Point), ForeColor = Color.FromArgb(100, 116, 139),
                    BackColor = Color.White, Visible = false
                };
                cha.Controls.Add(_nhanKhongCoCsdl);
                // Phủ đúng vùng nội dung của thẻ (lưới ẩn không còn được dàn trang nên Bounds của nó bị cũ)
                void Phu() { if (_nhanKhongCoCsdl != null && !_nhanKhongCoCsdl.IsDisposed) _nhanKhongCoCsdl.Bounds = VungThongBao(cha); }
                cha.Layout += (_, _) => Phu();
                cha.SizeChanged += (_, _) => Phu();
                Phu();
                _nhanKhongCoCsdl.BringToFront();
            }
            CapNhatChiBaoKetNoi();
        }
        /// <summary>Cập nhật chỉ báo + ẩn / hiện lưới theo việc có CSDL năm cũ hay không (gọi mỗi khi danh sách năm hoặc năm chọn đổi).</summary>
        private void CapNhatChiBaoKetNoi()
        {
            bool co = !string.IsNullOrEmpty(_duongDanNamCu);
            if (_chuKetNoi != null) _chuKetNoi.Text = co ? $"Đang kết nối CSDL {_tenNam}" : "Không có CSDL năm cũ";
            if (_chuKetNoi != null) _chuKetNoi.ForeColor = co ? XanhLa : Color.FromArgb(100, 116, 139);
            if (_chamKetNoi != null) _chamKetNoi.Image = co ? (_chamSang ? _chamAnhSang : _chamAnhMo) : _chamAnhXam;
            kryptonDataGridView1_DanhSachCBCS.Visible = co;
            // Thẻ bảng vẽ khung + dải tiêu đề theo lưới: không có lưới thì bỏ khung để chỉ còn dòng thông báo
            if (kryptonDataGridView1_DanhSachCBCS.Parent is TheBoGocF4 theBang)
            {
                theBang.LuoiBang = co ? kryptonDataGridView1_DanhSachCBCS : null;
                theBang.Invalidate();
            }
            if (_nhanKhongCoCsdl != null)
            {
                _nhanKhongCoCsdl.Visible = !co;
                if (!co && _nhanKhongCoCsdl.Parent is Control cha) { cha.PerformLayout(); _nhanKhongCoCsdl.Bounds = VungThongBao(cha); _nhanKhongCoCsdl.BringToFront(); cha.Invalidate(true); }
            }
        }
        /// <summary>Vùng dòng thông báo "không có CSDL": phủ kín phần thân thẻ bảng (dưới dải tiêu đề thẻ, chừa mép bo góc).</summary>
        private Rectangle VungThongBao(Control the)
        {
            int le = Module_BoCucThichUng.Px(this, 2), tren = Module_BoCucThichUng.Px(this, 34), duoi = Module_BoCucThichUng.Px(this, 8);
            return new Rectangle(le, tren, Math.Max(10, the.Width - 2 * le), Math.Max(10, the.Height - tren - duoi));
        }
        private static void GhiNhatKyNamCu(string hanhDong)
        {
            try { Module_NhatKy.GhiNhatKy(Module_TaiKhoan.TenTaiKhoan_RAM, hanhDong, $"Thời gian: {DateTime.Now:dd-MM-yyyy HH:mm:ss}"); }
            catch { }
        }
        // ===================== CHỌN CSDL NĂM CŨ =====================
        private ComboBox comboBox_ChonCSDLNam = null!;
        private bool _dangNapDanhSachNam, _daHienLanDau;
        /// <summary>Nhãn + combo chọn tệp năm cũ (cột 12-13 của hàng tìm kiếm; nút làm mới dời sang cột 14). Tạo bằng mã,
        /// PHẢI chạy trước Module_GiaoDien_4_2_KhenThuong_CaNhan.ApDung để combo được bo tròn như các combo khác.</summary>
        private void ThemBoChonNam()
        {
            // Hàng trên: [hình CSDL 3D tím, không viền thẻ] [thẻ 1: chọn năm] [thẻ 2: tìm kiếm]; thẻ "Quản lý" trải cả 3 cột
            var t4 = tableLayoutPanel4;
            comboBox_ChonCSDLNam = new ComboBox
            {
                Name = "comboBox_ChonCSDLNam", DropDownStyle = ComboBoxStyle.DropDownList, FormattingEnabled = true,
                Anchor = AnchorStyles.Left | AnchorStyles.Right, Margin = comboBox_TinhTrangCongTac.Margin,
                Font = comboBox_TinhTrangCongTac.Font, TabIndex = 0, DisplayMember = "TenHienThi"
            };
            var hinh = new PictureBox
            {
                Name = "pictureBox_IconCsdl", Dock = DockStyle.Fill, TabStop = false, BackColor = Color.Transparent,
                Margin = new Padding(0, Module_BoCucThichUng.Px(this, 8), Module_BoCucThichUng.Px(this, 14), Module_BoCucThichUng.Px(this, 13))
            };
            Module_HinhVe.GanHinhCSDL(hinh, tim: true);
            var trong = new TableLayoutPanel { Name = "tableLayoutPanel_ChonNam", Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 1, Margin = new Padding(0) };
            trong.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            trong.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            trong.Controls.Add(comboBox_ChonCSDLNam, 0, 0);
            trong.Padding = new Padding(0, 0, 0, Module_BoCucThichUng.Px(this, 6));   // combo ngang hàng với các ô của thẻ 2
            var the = new GroupBox { Name = "groupBox_ChonNam", Text = "1. Chọn CSDL năm cũ", Dock = DockStyle.Fill };
            the.Controls.Add(trong);
            t4.SuspendLayout();
            try
            {
                t4.ColumnCount = 3;
                t4.SetColumn(groupBox1_TimKiemThongTinCBCS, 2);
                t4.SetColumn(groupBox1, 0);
                t4.SetColumnSpan(groupBox1, 3);
                t4.Controls.Add(hinh, 0, 0);
                t4.Controls.Add(the, 1, 0);
                // đánh số lại các thẻ: 1 Dữ liệu năm cũ, 2 Tìm kiếm, 3 Quản lý, 4 Danh sách
                groupBox1_TimKiemThongTinCBCS.Text = groupBox1_TimKiemThongTinCBCS.Text.Replace("1. ", "2. ");
                groupBox1.Text = groupBox1.Text.Replace("2. ", "3. ");
            }
            finally { t4.ResumeLayout(); }
            NapDanhSachNam();
            // Kiểu tự vẽ mà DongBoChieuCaoHang cần: đặt ngay khi combo chưa có cửa sổ (đổi lúc Load phải tạo lại cả 5 cửa sổ combo)
            foreach (var cb in new[] { comboBox_TimKiemDonVi, comboBox_TinhTrangCongTac, comboBox1_DonViKhenThuong, comboBox_LocKhenThuong, comboBox_ChonCSDLNam })
                if (!cb.IsHandleCreated) cb.DrawMode = DrawMode.OwnerDrawFixed;
            comboBox_ChonCSDLNam.SelectedIndexChanged += ComboBox_ChonCSDLNam_SelectedIndexChanged;
        }
        /// <summary>Quét lại danh sách tệp khen thưởng năm cũ của chế độ đang chạy, giữ năm đang chọn nếu còn.
        /// Trả true nếu tệp đang quản lý đã đổi (phải nạp lại lưới).</summary>
        private bool NapDanhSachNam()
        {
            var ds = Module_HoTroLuuDataTheoNamCu.LayDanhSachFileLichSu_KhenThuongCaNhan();
            int chon = ds.FindIndex(x => string.Equals(x.DuongDan, _duongDanNamCu, StringComparison.OrdinalIgnoreCase));
            if (chon < 0 && ds.Count > 0) chon = 0;
            _dangNapDanhSachNam = true;
            try
            {
                var dangCo = comboBox_ChonCSDLNam.Items.OfType<FileLichSuDTO>().Select(x => (x.DuongDan, x.TenHienThi));
                if (!dangCo.SequenceEqual(ds.Select(x => (x.DuongDan, x.TenHienThi))))   // danh sách năm không đổi thì không dựng lại combo
                {
                    comboBox_ChonCSDLNam.Items.Clear();
                    comboBox_ChonCSDLNam.Items.AddRange(ds.ToArray());
                }
                if (comboBox_ChonCSDLNam.SelectedIndex != chon) comboBox_ChonCSDLNam.SelectedIndex = chon;
            }
            finally { _dangNapDanhSachNam = false; }
            string moi = chon >= 0 ? ds[chon].DuongDan : "";
            bool doi = !string.Equals(moi, _duongDanNamCu, StringComparison.OrdinalIgnoreCase);
            _duongDanNamCu = moi;
            _tenNam = chon >= 0 ? TenNamTuNhan(ds[chon].TenHienThi) : "";
            return doi;
        }
        private static string TenNamTuNhan(string nhan)
        {
            var m = System.Text.RegularExpressions.Regex.Match(nhan ?? "", @"\b(19|20)\d{2}\b");
            return m.Success ? m.Value : (nhan ?? "").Trim();
        }
        /// <summary>Đã sửa giấy khen của tệp: xóa hết giấy khen cuối cùng thì dọn tệp (nếu tập thể cũng trống) + Form4_5_KhenThuong_TapTheNamCu đọc lại tệp.</summary>
        private void DonSauKhiSua(string tep)
        {
            if (!DaThayDoi || string.IsNullOrEmpty(tep)) return;
            DaThayDoi = false;
            Module_HoTroLuuDataTheoNamCu.XoaTepLichSuNeuRong(tep);
            Module_BoLocKhenThuong.BaoKhoNamCuThayDoi(tep);
        }
        private async void ComboBox_ChonCSDLNam_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_dangNapDanhSachNam || comboBox_ChonCSDLNam.SelectedItem is not FileLichSuDTO f) return;
            if (string.Equals(f.DuongDan, _duongDanNamCu, StringComparison.OrdinalIgnoreCase)) return;
            string cu = _duongDanNamCu;
            _duongDanNamCu = f.DuongDan;
            _tenNam = TenNamTuNhan(f.TenHienThi);
            CapNhatTieuDeTheoNam();
            CapNhatChiBaoKetNoi();
            ChuKyLucTai = "";
            try
            {
                DonSauKhiSua(cu);
                GhiNhatKyNamCu($"Chọn dữ liệu khen thưởng năm cũ: năm {_tenNam}");
                ClearCacTextBoxChiTiet();
                DatLaiGiaTriBoLoc();
                await ReloadDuLieu();
            }
            catch (Exception ex) { Debug.WriteLine("[Form4_4_KhenThuong_CaNhanNamCu] Đổi năm: " + ex.Message); }
        }
        /// <summary>Quay lại trang này (từ Form4_6_KhenThuong_ChiTiet hoặc tab khác): dọn tệp đã hết giấy khen, quét lại danh sách năm, tệp đổi thì nạp lại.</summary>
        private async void Form4_4_KhenThuong_CaNhanNamCu_VisibleChanged_LamMoiNam(object? sender, EventArgs e)
        {
            if (!Visible || IsDisposed || Disposing) return;
            if (!_daHienLanDau) { _daHienLanDau = true; return; }   // lần hiện đầu: Load đang nạp rồi
            try
            {
                DonSauKhiSua(_duongDanNamCu);
                bool doiNam = NapDanhSachNam();
                CapNhatTieuDeTheoNam();
                CapNhatChiBaoKetNoi();
                if (doiNam) { ClearCacTextBoxChiTiet(); await ReloadDuLieu(); }
                else if (!string.IsNullOrEmpty(_duongDanNamCu) && !string.Equals(ChuKyLucTai, Module_BoLocKhenThuong.DauVetTep(_duongDanNamCu), StringComparison.Ordinal))
                    await ReloadDuLieu();   // tệp đã đổi (giấy khen vừa sửa) mà lần nạp lại lúc đó chưa xong / bị bỏ: nạp lại, không để lưới trắng
                else ApDungBoLoc();         // dữ liệu còn đúng: chỉ áp lại bộ lọc để lưới và combo luôn khớp nhau
            }
            catch (Exception ex) { Debug.WriteLine("[Form4_4_KhenThuong_CaNhanNamCu] Làm mới danh sách năm: " + ex.Message); }
        }
        private void kryptonButton_LamMoiCacOTimKiem_Click(object? sender, EventArgs e)
        {
            try
            {
                DatLaiGiaTriBoLoc();
                XoaThongTinKhiDoiBoLoc();
                ApDungBoLoc();
                textBox_TimKiemTheoTen?.Focus();
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Lỗi khi xóa bộ lọc: " + ex);
            }
        }
        // Hàm hỗ trợ xóa sạch dữ liệu trên các TextBox chi tiết cho gọn giao diện
        private void ClearCacTextBoxChiTiet()
        {
            if (kryptonTextBox1_STT != null) kryptonTextBox1_STT.Clear();
            if (kryptonTextBox1_HoVaTen != null) kryptonTextBox1_HoVaTen.Clear();
            if (kryptonTextBox1_SoHieu != null) kryptonTextBox1_SoHieu.Clear();
            if (kryptonTextBox1_DonVi != null) kryptonTextBox1_DonVi.Clear();
            if (kryptonTextBox1_TinhTrang != null) kryptonTextBox1_TinhTrang.Clear();
            if (kryptonTextBox1_SoLuong != null) kryptonTextBox1_SoLuong.Clear();
        }
        private async void lamMoi_ToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            // Bản cũ: "sender as Control" luôn null với ToolStripMenuItem -> không khóa được, bấm F5 liên tục chạy chồng
            void DatTrangThai(bool batLai)
            {
                if (sender is ToolStripItem ti) ti.Enabled = batLai;
                else if (sender is Control c) c.Enabled = batLai;
            }
            DatTrangThai(false);
            try
            {
                await ThucHienLamMoiGiaoDienAsync();   // đã bỏ Task.Delay(400) giả lập "đang xử lý"
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Lỗi làm mới: " + ex);
            }
            finally
            {
                DatTrangThai(true);
            }
        }
        // XỬ LÝ CLICK CHUỘT PHẢI TỰ ĐỘNG CHỌN DÒNG
        private void KryptonDataGridView1_DanhSachCBCS_MouseDown(object? sender, MouseEventArgs e)
        {
            // Chỉ xử lý nếu người dùng nhấn chuột phải
            if (e.Button == MouseButtons.Right)
            {
                var grid = sender as DataGridView;
                if (grid == null) return;
                // Xác định tọa độ chuột đang nằm trên Cell nào
                var hit = grid.HitTest(e.X, e.Y);
                // Nếu chuột nằm trên một dòng hợp lệ (bỏ qua Header)
                if (hit.RowIndex >= 0)
                {
                    // Chỉ chọn lại khi chuột phải vào dòng CHƯA được chọn (giống Excel/Explorer)
                    bool daChon = (grid.Rows.GetRowState(hit.RowIndex) & DataGridViewElementStates.Selected) != 0;
                    if (!daChon)
                    {
                        grid.ClearSelection();
                        grid.Rows[hit.RowIndex].Selected = true;
                        grid.CurrentCell = grid.Rows[hit.RowIndex].Cells[hit.ColumnIndex >= 0 ? hit.ColumnIndex : 0];
                    }
                    KryptonDataGridView1_DanhSachCBCS_CellClick(grid, new DataGridViewCellEventArgs(hit.ColumnIndex, hit.RowIndex));
                }
            }
        }
        private void xoaTimKiem_ToolStripMenuItem_Click(object sender, EventArgs e) => kryptonButton_LamMoiCacOTimKiem.PerformClick();
        private void capNhatThongTinKhenThuong_ToolStripMenuItem_Click(object sender, EventArgs e) => kryptonButton_GoiFromChiTietKhenThuong.PerformClick();
        private void DangKyHieuUngVienTextBox()
        {
            // Chỉ đăng ký hiệu ứng cho ô tìm kiếm (ô cho phép nhập liệu)
            var danhSachTextBox = new List<Control>
            {
                textBox_TimKiemTheoTen
            };
            Color mauFocus = Color.FromArgb(0, 120, 215);
            Color mauHover = Color.FromArgb(100, 180, 255);
            Color mauMacDinh = Color.FromArgb(180, 180, 180);
            foreach (var control in danhSachTextBox)
            {
                if (control == null) continue;
                if (control is Krypton.Toolkit.KryptonTextBox kTextbox)
                {
                    kTextbox.StateCommon.Border.Rounding = 3;
                    kTextbox.StateCommon.Border.Width = 1;
                    kTextbox.StateCommon.Border.Color1 = mauMacDinh;
                    kTextbox.MouseEnter += (s, e) =>
                    {
                        if (!kTextbox.Focused)
                        {
                            kTextbox.StateCommon.Border.Color1 = mauHover;
                            kTextbox.StateCommon.Border.Width = 1;
                        }
                    };
                    kTextbox.MouseLeave += (s, e) =>
                    {
                        if (!kTextbox.Focused)
                        {
                            kTextbox.StateCommon.Border.Color1 = mauMacDinh;
                            kTextbox.StateCommon.Border.Width = 1;
                        }
                    };
                    kTextbox.Enter += (s, e) =>
                    {
                        kTextbox.StateCommon.Border.Color1 = mauFocus;
                        kTextbox.StateCommon.Border.Width = 2;
                    };
                    kTextbox.Leave += (s, e) =>
                    {
                        kTextbox.StateCommon.Border.Color1 = mauMacDinh;
                        kTextbox.StateCommon.Border.Width = 1;
                    };
                }
                else if (control is System.Windows.Forms.TextBox stdTextbox)
                {
                    Color nenFocus = Color.FromArgb(240, 248, 255);
                    Color nenMacDinh = Color.White;
                    stdTextbox.Enter += (s, e) => stdTextbox.BackColor = nenFocus;
                    stdTextbox.Leave += (s, e) => stdTextbox.BackColor = nenMacDinh;
                }
            }
        }
        // ===================== XUẤT EXCEL (dựng tệp ở LUỒNG NỀN) =====================
        // Bản cũ dựng workbook + lưu ngay trên luồng giao diện: 6.000 CBCS là đứng hình vài giây. Nay luồng UI chỉ chụp dữ liệu
        // đang hiển thị (danh sách bất biến) + hỏi nơi lưu; dựng/lưu tệp ở luồng nền; chặn bấm chồng khi đang xuất.
        private bool _dangXuatExcel;
        /// <summary>Chạy 1 việc xuất tệp ở luồng nền, có thanh tiến trình + chặn bấm chồng + báo lỗi tệp đang mở.</summary>
        private async Task<bool> ChayXuatNenAsync(Action viec)
        {
            if (_dangXuatExcel) return false;
            _dangXuatExcel = true;
            HienTienTrinh(true);
            UseWaitCursor = true;
            try
            {
                await Task.Run(viec);
                return true;
            }
            catch (IOException ex)
            {
                Module_NhatKy.GhiNhatKy(Module_TaiKhoan.TenTaiKhoan_RAM, "Lỗi xuất tệp thống kê khen thưởng", ex.Message);
                if (!IsDisposed)
                    MessageBox.Show(this, "Không thể lưu tệp:\n" + ex.Message + "\n\nNếu tệp đang mở trong Excel, hãy đóng lại rồi thử lại.",
                        "Lỗi lưu tệp", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                Module_NhatKy.GhiNhatKy(Module_TaiKhoan.TenTaiKhoan_RAM, "Lỗi xuất tệp thống kê khen thưởng", ex.Message);
                if (!IsDisposed)
                    MessageBox.Show(this, "Quá trình xuất dữ liệu gặp lỗi:\n" + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _dangXuatExcel = false;
                UseWaitCursor = false;
                if (!IsDisposed) HienTienTrinh(false);
            }
            return false;
        }
        private void HoiMoTep(string duongDan, string loiNhan)
        {
            if (IsDisposed) return;
            if (MessageBox.Show(this, loiNhan + "\nBạn có muốn mở tệp ngay không?", "Hoàn tất", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try { Process.Start(new ProcessStartInfo { FileName = duongDan, UseShellExecute = true }); }
                catch (Exception ex) { MessageBox.Show(this, "Không mở được tệp: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
            }
        }
        /// <summary>Dựng + lưu tệp "Thống kê số liệu khen thưởng" (mỗi CBCS 1 dòng). Chạy được ở luồng nền.</summary>
        internal static void GhiTepThongKeSoLieu(string filePath, IReadOnlyList<ThongTinKhenThuongCBCS> ds)
        {
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("DS Khen Thuong");
            string[] headers = { "STT", Module_HeThong.TieuDeCot.HoVaTen, Module_HeThong.TieuDeCot.SoHieu, Module_HeThong.TieuDeCot.DonVi, "Tình trạng công tác", "Tổng số lần khen thưởng", Module_HeThong.TieuDeCot.GhiChu };
            for (int i = 0; i < headers.Length; i++) worksheet.Cell(1, i + 1).Value = headers[i];
            var vungTieuDe = worksheet.Range(1, 1, 1, headers.Length);
            vungTieuDe.Style.Font.Bold = true;
            vungTieuDe.Style.Fill.BackgroundColor = XLColor.AliceBlue;
            vungTieuDe.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            Module_ExcelAnToan.KeVien(vungTieuDe);
            // Chiếu DTO trên RAM thành mảng dòng -> nạp 1 lần, kẻ viền 1 lần, tính độ rộng từ dữ liệu (không AdjustToContents)
            var dong = new List<object?[]>(ds.Count);
            int stt = 1;
            foreach (var cbcs in ds)
            {
                if (string.IsNullOrWhiteSpace(cbcs.SoHieu)) continue;
                dong.Add(new object?[] { stt++, cbcs.HoVaTen, cbcs.SoHieu, cbcs.DonVi, cbcs.TinhTrang, cbcs.SoLuong_Khen, cbcs.GhiChu_DanhSach });
            }
            Module_ExcelAnToan.KeVien(Module_ExcelAnToan.NapDong(worksheet, 2, 1, dong));
            Module_ExcelAnToan.DatDoRongCot(worksheet, dong, 1, headers);
            worksheet.SheetView.FreezeRows(1);   // cuộn 6.000 dòng vẫn thấy tiêu đề
            Module_BanQuyen.DongDauExcel(workbook);
            Module_ExcelAnToan.LuuAnToan(workbook, filePath);
        }
        private async void xuatDuLieuRaTepExcel_ToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            var ds = _danhSachHienThi;
            if (ds == null || ds.Count == 0)
            {
                MessageBox.Show(this, "Không có dữ liệu nào để xuất ra Excel!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (_dangXuatExcel) return;
            using var sfd = new SaveFileDialog
            {
                ClientGuid = Module_HeThong.NhoThuMuc_KhenThuongCaNhan,
                Filter = Module_HeThong.BoLoc_Excel,
                Title = "Lưu file Thống kê số liệu khen thưởng",
                FileName = $"ThongKe_SoLieuKhenThuong_{DateTime.Now:ddMMyyyy_HHmm}.xlsx"
            };
            if (sfd.ShowDialog(this) != DialogResult.OK) return;
            string filePath = sfd.FileName;
            if (await ChayXuatNenAsync(() => GhiTepThongKeSoLieu(filePath, ds)))
            {
                Module_NhatKy.GhiNhatKy(Module_TaiKhoan.TenTaiKhoan_RAM, "Xuất Excel thống kê số liệu khen thưởng",
                    $"{ds.Count} {Module_CheDoDoiTuong.TenDoiTuongHienTai} | Tệp: {Path.GetFileName(filePath)}");
                HoiMoTep(filePath, "Xuất dữ liệu thành công!");
            }
        }
        // PHẦN 5 — COMBOBOX ĐƠN VỊ + BỘ LỌC
        private void CapNhatComboBoxTuList(List<string> dsDonViChuan)
        {
            if (IsDisposed || Disposing) return;
            if (comboBox_TimKiemDonVi == null || comboBox1_DonViKhenThuong == null) return;
            _dsDonViChuan = dsDonViChuan;   // thứ tự chuẩn, bộ lọc kép (ApDungBoLoc) dùng lại khi thu hẹp combo
            // KHÔNG return khi danh sách rỗng như bản cũ (sau khi xóa hết, combo vẫn còn đơn vị cũ)
            var goc = _danhSachGoc ?? new List<ThongTinKhenThuongCBCS>();
            // Đơn vị công tác: thứ tự chuẩn từ CSDL trước, đơn vị phát sinh thêm xếp ABC sau
            var thucTe = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var r in goc)
                if (!string.IsNullOrWhiteSpace(r.DonVi)) thucTe.Add(r.DonVi);
            var dsDonVi = new List<string>(thucTe.Count);
            var daThem = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var dv in dsDonViChuan)
                if (thucTe.Contains(dv) && daThem.Add(dv)) dsDonVi.Add(dv);
            var conLai = thucTe.Where(x => !daThem.Contains(x))
                               .OrderBy(x => x, StringComparer.CurrentCultureIgnoreCase);
            dsDonVi.AddRange(conLai);
            // Đơn vị khen: lấy thẳng từ TapDVKhen (không Split(',') nữa -> tên đơn vị có dấu phẩy không bị cắt đôi)
            var tapKhen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var r in goc)
                if (r.TapDVKhen != null)
                    foreach (var dv in r.TapDVKhen) tapKhen.Add(dv);
            var dsKhen = tapKhen.OrderBy(x => x, StringComparer.CurrentCultureIgnoreCase).ToList();
            bool cu = isUpdatingCombo;
            isUpdatingCombo = true;
            try
            {
                NapItemsVaKhoiPhuc(comboBox_TimKiemDonVi, dsDonVi);
                NapItemsVaKhoiPhuc(comboBox1_DonViKhenThuong, dsKhen);
            }
            finally
            {
                isUpdatingCombo = cu;
            }
        }
        //Lọc trên RAM 1 lượt duy nhất, rồi cập nhật lưới + thống kê.</summary>
        //Đặt lại giá trị bộ lọc nhưng KHÔNG kích hoạt lọc (người gọi tự gọi ApDungBoLoc 1 lần).</summary>
        private void DatLaiGiaTriBoLoc()
        {
            bool cu = isUpdatingCombo;
            isUpdatingCombo = true;
            try
            {
                textBox_TimKiemTheoTen?.Clear();
                foreach (var cb in new[] { comboBox_TimKiemDonVi, comboBox_TinhTrangCongTac, comboBox1_DonViKhenThuong, comboBox_LocKhenThuong, comboBox_LocGhiChu })
                    if (cb != null && cb.Items.Count > 0) cb.SelectedIndex = 0;
            }
            finally
            {
                isUpdatingCombo = cu;       // luôn trả cờ
            }
            timKiemTimer?.Stop();           // Clear() vừa kích hoạt TextChanged -> hủy lần lọc thừa
        }
        public async Task ThucHienLamMoiGiaoDienAsync()
        {
            try
            {
                DatLaiGiaTriBoLoc();      // reset cả 3 combo + ô tên, không kích hoạt lọc lẻ
                XoaThongTinKhiDoiBoLoc();
                await ReloadDuLieu();     // tự áp lại bộ lọc đã reset + cập nhật thống kê
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Lỗi làm mới giao diện: {ex.Message}");
            }
        }
    }
}