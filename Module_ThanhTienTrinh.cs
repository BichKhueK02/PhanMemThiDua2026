// TÓM TẮT MODULE Module_ThanhTienTrinh (tự sinh bằng công cụ quét Roslyn E:\25. TomTatModule, không sửa tay, chạy lại công cụ để cập nhật)
// Khai báo: ThanhTienTrinhMuot (class), ToolStripThanhMuot (class)
// Được dùng ở 9 tệp: 7 form, 2 module.
//    Các form gọi: Form1_6_HeThong_TrangChu, Form2_2_PhanLoai_DanhSach, Form2_9_PhanLoai_TrungTen, Form4_2_KhenThuong_CaNhan, Form5_2_BaNhat_QuanLy,
//       Form7_1_CongCu_SucKhoeCSDL, Form7_4_CongCu_XuatTepPdf
//    Các module gọi: Module_GiaoDien_7_4_CongCu_XuatTepPdf, Module_NapKetQuaTuDonVi
//
// 1. Lớp ThanhTienTrinhMuot được dùng ở 2 tệp:
//    - Form2_2_PhanLoai_DanhSach, trong hàm: KhoiTaoProgressBarLamMoi, _thanhLamMoi
//    - Module_NapKetQuaTuDonVi, trong hàm: _thanh, khởi tạo
//
// 2. Thuộc tính ThanhTienTrinhMuot.GiaTri được dùng ở 2 tệp:
//    - Form2_2_PhanLoai_DanhSach, trong hàm: HienTienTrinh
//    - Module_NapKetQuaTuDonVi, trong hàm: NapAsync
//
// 3. Hàm ThanhTienTrinhMuot.HoanTat được gọi ở 2 tệp:
//    - Form2_2_PhanLoai_DanhSach, trong hàm: NghiTienTrinh
//    - Module_NapKetQuaTuDonVi, trong hàm: NapAsync
//
// 4. Lớp ToolStripThanhMuot được dùng ở 7 tệp:
//    - Form1_6_HeThong_TrangChu, trong hàm: CoDinhThanhTienTrinh, InitializeComponent (Designer), toolStripProgressBar1 (Designer)
//    - Form2_9_PhanLoai_TrungTen, trong hàm: BuildUi, _progress
//    - Form4_2_KhenThuong_CaNhan, trong hàm: HienTienTrinh, InitializeComponent (Designer), toolStripProgressBar1_LamMoi (Designer)
//    - Form5_2_BaNhat_QuanLy, trong hàm: InitializeComponent (Designer), toolStripProgressBar1_LamMoi (Designer)
//    - Form7_1_CongCu_SucKhoeCSDL, trong hàm: InitializeComponent (Designer), toolStripProgressBar1 (Designer)
//    - Form7_4_CongCu_XuatTepPdf, trong hàm: BaoDaXong, BatDauXuat, InitializeComponent (Designer), KetThucXuatAsync, TimerTienTrinh_Tick,
//         toolStripProgressBar1_TienTrinhXuatTep (Designer)
//    - Module_GiaoDien_7_4_CongCu_XuatTepPdf, trong hàm: HoanThienSauLoad, khởi tạo, toolStripProgressBar1_TienTrinhXuatTep
//
// 5. Thuộc tính ToolStripThanhMuot.MarqueeAnimationSpeed được dùng ở 4 tệp:
//    - Form1_6_HeThong_TrangChu, trong hàm: InitializeComponent (Designer)
//    - Form2_9_PhanLoai_TrungTen, trong hàm: BuildUi
//    - Form4_2_KhenThuong_CaNhan, trong hàm: HienTienTrinh
//    - Form7_1_CongCu_SucKhoeCSDL, trong hàm: StartProgressBar, StopProgressBar
//
// 6. Thuộc tính ToolStripThanhMuot.Maximum được dùng ở 2 tệp:
//    - Form1_6_HeThong_TrangChu, trong hàm: CoDinhThanhTienTrinh, InitializeComponent (Designer), Progress_End, Progress_EndAsync, Progress_Step,
//         Progress_StepAsync
//    - Form7_4_CongCu_XuatTepPdf, trong hàm: BaoDaXong, BatDauXuat, KetThucXuatAsync, TimerTienTrinh_Tick
//
// 7. Thuộc tính ToolStripThanhMuot.Minimum được dùng ở 2 tệp:
//    - Form1_6_HeThong_TrangChu, trong hàm: CoDinhThanhTienTrinh, InitializeComponent (Designer), Progress_Step, Progress_StepAsync
//    - Form7_4_CongCu_XuatTepPdf, trong hàm: BatDauXuat
//
// 8. Thuộc tính ToolStripThanhMuot.Style được dùng ở 4 tệp:
//    - Form1_6_HeThong_TrangChu, trong hàm: CoDinhThanhTienTrinh, InitializeComponent (Designer)
//    - Form2_9_PhanLoai_TrungTen, trong hàm: BuildUi
//    - Form4_2_KhenThuong_CaNhan, trong hàm: HienTienTrinh
//    - Form7_1_CongCu_SucKhoeCSDL, trong hàm: StartProgressBar, StopProgressBar
//
// 9. Thuộc tính ToolStripThanhMuot.Value được dùng ở 3 tệp:
//    - Form1_6_HeThong_TrangChu, trong hàm: InitializeComponent (Designer), Progress_End, Progress_EndAsync, Progress_Start, Progress_Step,
//         Progress_StepAsync
//    - Form5_2_BaNhat_QuanLy, trong hàm: DatTienTrinh, kryptonButton_RefershCSDL_Click
//    - Form7_4_CongCu_XuatTepPdf, trong hàm: BaoDaXong, BatDauXuat, KetThucXuatAsync, ReloadGiaoDienVaDuLieu, TimerTienTrinh_Tick
// HẾT TÓM TẮT MODULE Module_ThanhTienTrinh
// Thanh tiến trình DÙNG CHUNG cho mọi thanh trạng thái (StatusStrip): "xx% [thanh xanh bo tròn]".
//  - Tự vẽ GDI+, KHÔNG dùng ProgressBar gốc của Windows (không tạo HWND/animation riêng, không dính hoạt ảnh trễ của Windows).
//  - Giá trị hiển thị chạy MƯỢT tới mục tiêu: bắt đầu nhanh rồi giảm dần (ease-out), không nhảy cóc.
//  - Kiểu Marquee (chưa biết tổng khối lượng): thanh tự "bò" dần tới ~92%, càng gần càng chậm, không bao giờ chạy lùi.
//  - Nhịp vẽ (Timer 16ms) CHỈ chạy khi thanh đang hiện và còn việc để vẽ => lúc rảnh không tốn CPU, không có Timer treo.
//  - ToolStripThanhMuot dùng được thay cho ToolStripProgressBar (cùng Value/Minimum/Maximum/Style/Visible).
using System.ComponentModel;

namespace PhanMemThiDua2026
{
    /// <summary>Control tự vẽ. GiaTri: -1 = rảnh (vẽ trống), 0..100 = mục tiêu; giá trị vẽ ra tự đuổi theo mục tiêu.</summary>
    [DesignerCategory("Code")]
    public sealed class ThanhTienTrinhMuot : Control
    {
        private const float TranChayLienTuc = 92f;
        private const float GiaToc = 650f;         // %/giây²: tăng tốc ĐỀU (nhanh dần đều) từ lúc xuất phát
        private const float TocDoToiDaCoBan = 90f;  // %/giây: trần tốc độ khi mục tiêu còn gần
        private const float HeSoTocDoTheoKhoang = 12f; // trần tốc độ = khoảng cách còn lại * hệ số => mục tiêu càng xa càng chạy nhanh, tới gần thì dịu lại
        private const float TocDoBoLienTuc = 0.28f; // /giây: kiểu Marquee tiến tới trần 92%
        private const long ThoiGianGiuDaMs = 220;   // dừng chưa quá lâu thì giữ vận tốc: bước tiếp theo nối liền, không khựng rồi xuất phát lại
        private static readonly Color MauChu = Color.FromArgb(40, 120, 60);
        private static readonly Color MauNen = Color.FromArgb(214, 226, 208);
        private static readonly Color MauDay = Color.FromArgb(40, 167, 69);
        private System.Windows.Forms.Timer? _nhip;
        private float _hien;          // giá trị đang vẽ
        private float _dich;          // mục tiêu (0..100), -1 = rảnh
        private bool _chayLienTuc;
        private int _rongChu = -1;    // chiều rộng ô chữ "100%", đo 1 lần theo font
        private float _v;             // vận tốc hiện tại (%/giây)
        private long _tDung;          // thời điểm thanh vừa tới đích
        private float _daVe = -1;     // giá trị của lần vẽ gần nhất: chỉ vẽ lại khi thanh dịch được ~nửa điểm ảnh
        private long _moc;            // mốc thời gian (Stopwatch) của nhịp trước => chạy theo thời gian thật, không phụ thuộc Timer giật

        public ThanhTienTrinhMuot()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer
                     | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            SetStyle(ControlStyles.Selectable, false);
            TabStop = false;
            AccessibleRole = AccessibleRole.ProgressBar;
            BackColor = Color.Transparent;
            Size = new Size(160, 26);
            _dich = -1;
            _hien = -1;
        }

        /// <summary>-1 = rảnh; 0..100 = mục tiêu cần đạt (thanh tự chạy mượt tới đó).</summary>
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Visible)]
        public int GiaTri
        {
            get => (int)Math.Round(_dich);
            set
            {
                float moi = Math.Clamp(value, -1, 100);
                if (moi == _dich) return;
                bool tuRanh = _dich < 0;
                _dich = moi;
                // về rảnh / bắt đầu phiên mới / lùi lại / đang ẩn: đặt ngay, không chạy từ giá trị cũ
                if (moi < 0 || tuRanh || moi < _hien || !CoTheChay) { _hien = moi; _v = 0; }
                CapNhatNhip();
                Invalidate();
                _daVe = _hien;
            }
        }

        /// <summary>true = chưa biết tổng khối lượng: tự bò dần tới ~92% (kiểu Marquee), GiaTri được bỏ qua.</summary>
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Visible)]
        public bool ChayLienTuc
        {
            get => _chayLienTuc;
            set
            {
                if (_chayLienTuc == value) return;
                _chayLienTuc = value;
                _dich = _hien = value ? 0 : _dich; _v = 0;
                CapNhatNhip();
                Invalidate();
                _daVe = _hien;
            }
        }

        /// <summary>Chạy nốt tới 100% rồi (sau thoiGianGiuMs) về rảnh. Dùng khi hoàn tất thay cho GiaTri = -1 để không bị cắt ngang.</summary>
        public async void HoanTat(int thoiGianGiuMs = 150)
        {
            if (IsDisposed) return;
            _chayLienTuc = false;
            if (_dich < 0) return;
            _dich = 100;
            if (!CoTheChay) _hien = 100;   // đang ẩn: không có gì để chạy, khỏi chờ
            CapNhatNhip();
            try
            {
                for (int i = 0; i < 60 && _hien < 99.5f && !IsDisposed; i++) await Task.Delay(16);
                if (thoiGianGiuMs > 0) await Task.Delay(thoiGianGiuMs);
                if (!IsDisposed && _dich >= 100) GiaTri = -1;
            }
            catch (ObjectDisposedException) { /* form vừa đóng */ }
        }

        private bool CoTheChay => IsHandleCreated && Visible;

        private void CapNhatNhip()
        {
            bool canChay = CoTheChay && !IsDisposed && (_chayLienTuc ? true : (_dich >= 0 && _hien < _dich));
            if (canChay)
            {
                if (_nhip == null)
                {
                    _nhip = new System.Windows.Forms.Timer { Interval = Module_CauHinhMay.NhipKhungHinhMs };
                    _nhip.Tick += (_, _) => Buoc();
                }
                if (!_nhip.Enabled)
                {
                    _moc = System.Diagnostics.Stopwatch.GetTimestamp();
                    // vừa tới đích chưa lâu mà có mục tiêu mới: giữ vận tốc để chuyển động liền mạch; dừng lâu: xuất phát lại từ 0
                    if ((_moc - _tDung) * 1000 / System.Diagnostics.Stopwatch.Frequency > ThoiGianGiuDaMs) _v = 0;
                    _nhip.Start();
                }
            }
            else if (_nhip != null && _nhip.Enabled) _nhip.Stop();
        }

        private void Buoc()
        {
            long bay = System.Diagnostics.Stopwatch.GetTimestamp();
            float dt = (float)((bay - _moc) / (double)System.Diagnostics.Stopwatch.Frequency);
            _moc = bay;
            dt = Math.Clamp(dt, 0.001f, 0.1f);   // UI bị treo lâu thì không nhảy vọt một phát
            if (_chayLienTuc)
            {
                // tăng tốc đều tới tốc độ bò (chậm dần khi gần trần): không đứng yên, không chạm 100%
                float toc = Math.Max(1.2f, (TranChayLienTuc - _dich) * TocDoBoLienTuc);
                _v = Math.Min(toc, _v + GiaToc * 0.05f * dt);
                _dich = Math.Min(TranChayLienTuc, _dich + _v * dt);
                _hien = _dich;
            }
            else if (_dich < 0 || _hien >= _dich)
            {
                _hien = Math.Max(_hien, _dich);
                _nhip?.Stop();
            }
            else
            {
                // chuyển động nhanh dần đều: v += a*dt; trần tốc độ phụ thuộc khoảng còn lại để tới đích êm, không vượt
                float con = _dich - _hien;
                float tran = Math.Max(TocDoToiDaCoBan, con * HeSoTocDoTheoKhoang);
                _v = Math.Min(tran, _v + GiaToc * dt);
                _hien = Math.Min(_dich, _hien + _v * dt);
                if (_hien >= _dich) { _nhip?.Stop(); _tDung = bay; }
            }
            // chỉ vẽ lại khi thanh dịch được ~nửa điểm ảnh (hoặc tới đích) => ít việc cho GDI+, vẫn mượt
            float nguong = 50f / Math.Max(1, Width);
            if (Math.Abs(_hien - _daVe) >= nguong || _hien == _dich) { _daVe = _hien; Invalidate(); }
        }

        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
            if (Visible)
            {
                _v = 0;
                _hien = _chayLienTuc ? 0 : _dich;   // hiện lại: bắt đầu từ giá trị đã đặt, không bò từ phiên trước
                if (_chayLienTuc) _dich = 0;
                _daVe = _hien;
            }
            CapNhatNhip();
        }

        protected override void OnHandleCreated(EventArgs e) { base.OnHandleCreated(e); CapNhatNhip(); }
        protected override void OnFontChanged(EventArgs e) { _rongChu = -1; base.OnFontChanged(e); }
        protected override void OnDpiChangedAfterParent(EventArgs e) { _rongChu = -1; base.OnDpiChangedAfterParent(e); }

        protected override void OnPaintBackground(PaintEventArgs pevent)
        {
            if (BackColor.A < 255) base.OnPaintBackground(pevent);   // trong suốt: lấy nền của thanh trạng thái
            else pevent.Graphics.Clear(BackColor);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (_hien < 0 && !_chayLienTuc) return;
            if (Width < 30 || Height < 6) return;
            var g = e.Graphics;
            float k = DeviceDpi / 96f;
            int cao = Math.Max(4, Math.Min(Height - 4, (int)Math.Round(8 * k)));
            int y = (Height - cao) / 2;
            int le = (int)Math.Round(4 * k);
            int vi = (int)Math.Round(Math.Clamp(_hien, 0, 100));
            RectangleF nen;
            if (Width >= (int)(70 * k))
            {
                if (_rongChu < 0)
                    _rongChu = TextRenderer.MeasureText("100%", Font, Size.Empty, TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix).Width;
                TextRenderer.DrawText(g, vi + "%", Font, new Rectangle(0, 0, _rongChu, Height), MauChu,
                    TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
                nen = new RectangleF(_rongChu + le, y, Width - _rongChu - le - 2, cao);
            }
            else nen = new RectangleF(1, y, Width - 3, cao);
            if (nen.Width < cao) return;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using (var path = HinhBoGoc(nen))
            using (var bNen = new SolidBrush(MauNen))
                g.FillPath(bNen, path);
            // độ dài thanh tính theo số lẻ (không làm tròn điểm ảnh) => chạy trơn, không giật từng nấc
            float rongDay = nen.Width * Math.Clamp(_hien, 0, 100) / 100f;
            if (rongDay <= 0.5f) return;
            using var bDay = new SolidBrush(MauDay);
            if (rongDay >= cao)
            {
                using var path = HinhBoGoc(new RectangleF(nen.X, nen.Y, rongDay, nen.Height));
                g.FillPath(bDay, path);
            }
            else g.FillEllipse(bDay, nen.X, nen.Y, cao, cao);
        }

        private static System.Drawing.Drawing2D.GraphicsPath HinhBoGoc(RectangleF r)
        {
            var gp = new System.Drawing.Drawing2D.GraphicsPath();
            float d = Math.Max(1f, r.Height);
            gp.AddArc(r.X, r.Y, d, d, 180, 90);
            gp.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            gp.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            gp.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            gp.CloseAllFigures();
            return gp;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && _nhip != null) { _nhip.Stop(); _nhip.Dispose(); _nhip = null; }
            base.Dispose(disposing);
        }
    }

    /// <summary>Phần tử StatusStrip dùng thay ToolStripProgressBar: cùng Value/Minimum/Maximum/Style/Visible, nhưng vẽ theo kiểu chung.</summary>
    [DesignerCategory("Code")]
    [ToolboxItem(false)]
    public sealed class ToolStripThanhMuot : ToolStripControlHost
    {
        private readonly ThanhTienTrinhMuot _thanh;
        private int _min, _max = 100, _giaTri;
        private ProgressBarStyle _kieu = ProgressBarStyle.Continuous;

        public ToolStripThanhMuot() : base(new ThanhTienTrinhMuot())
        {
            _thanh = (ThanhTienTrinhMuot)Control;
            AutoSize = false;
            Size = new Size(100, 16);
        }

        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Visible)]
        public int Minimum { get => _min; set { _min = value; DatLai(); } }
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Visible)]
        public int Maximum { get => _max; set { _max = Math.Max(value, _min + 1); DatLai(); } }

        /// <summary>Trả về giá trị ĐÍCH (không phải giá trị đang vẽ) nên vòng "Value += n" của mã gọi vẫn đúng.</summary>
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Visible)]
        public int Value
        {
            get => _giaTri;
            set { _giaTri = Math.Clamp(value, _min, _max); DatLai(); }
        }

        /// <summary>Marquee = chưa biết tổng khối lượng (tự bò dần); kiểu khác = theo Value.</summary>
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Visible)]
        public ProgressBarStyle Style
        {
            get => _kieu;
            set
            {
                _kieu = value;
                _thanh.ChayLienTuc = value == ProgressBarStyle.Marquee;
                if (value != ProgressBarStyle.Marquee) DatLai();
            }
        }

        /// <summary>Giữ cho tương thích mã cũ; thanh tự chạy nên không cần chỉnh tốc độ.</summary>
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Visible)]
        public int MarqueeAnimationSpeed { get; set; }

        /// <summary>Chạy nốt tới 100% rồi về rảnh (dùng khi hoàn tất, trước khi ẩn).</summary>
        public void HoanTat(int thoiGianGiuMs = 150) => _thanh.HoanTat(thoiGianGiuMs);

        private void DatLai()
        {
            if (_kieu == ProgressBarStyle.Marquee) return;
            _thanh.GiaTri = (int)Math.Round(100.0 * (_giaTri - _min) / Math.Max(1, _max - _min));
        }
    }
}
