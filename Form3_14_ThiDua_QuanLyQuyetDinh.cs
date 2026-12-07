using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
namespace PhanMemThiDua2026
{
    //TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026
    // =====================================================================================================
    //  Tra cứu quyết định thi đua (PDF) các năm (tông xanh lá). Nằm trong vỏ Form3_1_ThiDua_Vo (tab "Tra cứu quyết định").
    //    Trái : cây Năm > quyết định (lọc theo năm / từ khóa).   Phải: Form7_5_CongCu_HuongDanPDF lồng vào làm trình xem.
    //  Tối ưu: cây dựng từ liệt kê thư mục ở luồng nền (không mở PDF nào); trình xem PDF chỉ dựng lúc chọn quyết định đầu tiên;
    //  chọn nhanh liên tiếp chỉ nạp tệp cuối (Form7_5_CongCu_HuongDanPDF tự bỏ các lượt nạp cũ) và tự trả RAM khi tab bị ẩn.
    //  Kéo-thả tệp/thư mục PDF vào trang là mở thẳng hộp nạp với các tệp đó.
    // =====================================================================================================
    public partial class Form3_14_ThiDua_QuanLyQuyetDinh : Form
    {
        private static readonly Color MauTieuDeThongTin = Color.FromArgb(29, 78, 216);   // xanh dương cho nhãn thông tin
        private const string MucTatCa = "Tất cả các năm";
        private static readonly Color MauChu = Module_GiaoDienCapKhoa.Chu;
        private static readonly Color MauPhu = Module_GiaoDienCapKhoa.ChuPhu;
        private static readonly Color MauXanh = Module_GiaoDienCapKhoa.XanhDam;
        private static readonly Color MauXanhSam = Module_GiaoDienCapKhoa.XanhSam;
        private static readonly Color MauChon = Color.FromArgb(220, 252, 231);
        private static readonly Color MauHover = Color.FromArgb(240, 253, 244);
        private static readonly Color MauPdf = Color.FromArgb(220, 38, 38);
        private List<QuyetDinhThiDua> _tatCa = new();
        private ComboBox _cboNam = null!;
        private NutBoGoc _btnNap = null!, _btnXoa = null!, _btnDoiNam = null!;
        private TreeView _cay = null!;
        private Panel _khungXem = null!;
        private Label _lblGoiY = null!, _lblDem = null!;
        private Label[] _giaTri = null!;   // các dòng thông tin tệp ở chân cây thư mục
        private Form7_5_CongCu_HuongDanPDF? _trinhXem;
        private TreeNode? _nutHover;
        private Panel _thanhTren = null!, _vienThan = null!;
        private SplitContainer _chia = null!;
        private ToolStripButton? _nutRong;
        private bool _cheDoRong;
        private bool _dangDungCay;
        private int _lanLamMoi;
        private Font _fontNam = null!, _fontNho = null!, _fontPdf = null!;
        public Form3_14_ThiDua_QuanLyQuyetDinh()
        {
            InitializeComponent();
            Module_BoCucThichUng.TuDongThichUng(this);   // cửa sổ lớn hơn màn hình => thu cỡ + cuộn; trang nhúng có bảng => cuộn khi thấp
            DungGiaoDien();
            FormClosed += (s, e) =>
            {
                _trinhXem?.DisposePdf();
                _fontNam.Dispose(); _fontNho.Dispose(); _fontPdf.Dispose();
            };
        }
        private int Px(float v) => Module_GiaoDienXanhLa.Px(this, v);
        // ===================== GIAO DIỆN =====================
        private void DungGiaoDien()
        {
            SuspendLayout();
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Module_GiaoDienXanhLa.Nen;
            ForeColor = MauChu;
            Font = Module_GiaoDienXanhLa.FontO;
            _fontNam = new Font(Module_HeThong.TenFontHeThongDam, 10.5F);
            _fontNho = new Font(Module_HeThong.TenFontHeThong, 9F);
            _fontPdf = new Font(Module_HeThong.TenFontHeThongDam, 6.75F);
            AllowDrop = true;
            DragEnter += KeoVao;
            DragDrop += ThaVao;
            // ---- Thanh trên: tiêu đề + dòng đếm + bộ lọc ----
            var tren = new Panel { Dock = DockStyle.Top, Height = Px(52), Padding = new Padding(Px(12), Px(6), Px(12), Px(6)), BackColor = Module_GiaoDienXanhLa.Nen };
            _thanhTren = tren;
            _lblDem = new Label { Dock = DockStyle.Fill, Margin = new Padding(Px(14), 0, 0, 0), ForeColor = MauPhu, Font = _fontNho, TextAlign = ContentAlignment.MiddleLeft, AutoEllipsis = true };
            var hang = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 6, RowCount = 1, BackColor = Module_GiaoDienXanhLa.Nen };
            hang.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            hang.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, Px(200)));
            hang.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            hang.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, Px(170)));
            hang.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, Px(110)));
            hang.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, Px(90)));
            hang.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            _cboNam = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Anchor = AnchorStyles.Left | AnchorStyles.Right, FlatStyle = FlatStyle.Standard };
            _cboNam.Items.Add(MucTatCa);
            _cboNam.SelectedIndex = 0;
            _cboNam.SelectedIndexChanged += (s, e) => { if (!_dangDungCay) DungCay(); };
            int caoNut = _cboNam.Height + Px(10);   // 3 nút cao hơn ô chọn năm một chút cho dễ bấm
            _btnNap = new NutBoGoc("+  Nạp quyết định", true) { Anchor = AnchorStyles.Left | AnchorStyles.Right, Height = caoNut, Margin = new Padding(Px(10), 0, 0, 0) };
            _btnNap.Click += (s, e) => MoHopNap(null);
            _btnDoiNam = new NutBoGoc("Đổi năm", false) { Anchor = AnchorStyles.Left | AnchorStyles.Right, Height = caoNut, Margin = new Padding(Px(8), 0, 0, 0), Enabled = false };
            _btnDoiNam.Click += (s, e) => DoiNamQuyetDinh();
            _btnXoa = new NutBoGoc("Xóa", false) { Anchor = AnchorStyles.Left | AnchorStyles.Right, Height = caoNut, Margin = new Padding(Px(8), 0, 0, 0), Enabled = false };
            _btnXoa.Click += (s, e) => XoaQuyetDinh();
            hang.Controls.Add(new Label { Text = "Chọn năm:", AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(0, 0, Px(8), 0), ForeColor = MauPhu }, 0, 0);
            hang.Controls.Add(_cboNam, 1, 0);
            hang.Controls.Add(_lblDem, 2, 0);   // dòng đếm nằm ngay bên phải ô lọc năm
            hang.Controls.Add(_btnNap, 3, 0);
            hang.Controls.Add(_btnDoiNam, 4, 0);
            hang.Controls.Add(_btnXoa, 5, 0);
            tren.Controls.Add(hang);
            Module_GiaoDienQuyetDinh.GanCombo(_cboNam);   // bo góc, gắn sau khi đã nằm trong khung
            // ---- Thân: thẻ cây (trái) | thẻ trình xem (phải) ----
            var chia = new SplitContainer
            {
                Dock = DockStyle.Fill, BackColor = Module_GiaoDienXanhLa.Nen, SplitterWidth = Px(8), FixedPanel = FixedPanel.Panel1, Panel1MinSize = Px(190)
            };
            _chia = chia;
            chia.Panel1.BackColor = Module_GiaoDienXanhLa.Nen;
            chia.Panel2.BackColor = Module_GiaoDienXanhLa.Nen;
            var theCay = new KhungTheQD { Dock = DockStyle.Fill, Padding = new Padding(Px(6), Px(10), Px(6), Px(8)) };
            _cay = new TreeView
            {
                Dock = DockStyle.Fill, BorderStyle = BorderStyle.None, ShowLines = false, ShowPlusMinus = false, FullRowSelect = true, HideSelection = false,
                ItemHeight = Px(34), Indent = Px(12), BackColor = Color.White, ShowNodeToolTips = true, DrawMode = TreeViewDrawMode.OwnerDrawAll, Cursor = Cursors.Hand, AllowDrop = true
            };
            _cay.HandleCreated += (s, e) => BatDemKep(_cay);
            _cay.DrawNode += VeNut;
            _cay.AfterSelect += async (s, e) => await ChonNutAsync(e.Node);
            _cay.NodeMouseClick += (s, e) => { if (e.Node.Nodes.Count > 0 && e.Button == MouseButtons.Left) { e.Node.Toggle(); _cay.SelectedNode = null; } };
            _cay.MouseMove += (s, e) =>
            {
                var n = _cay.GetNodeAt(e.Location);
                if (ReferenceEquals(n, _nutHover)) return;
                VeLaiDong(_nutHover); _nutHover = n; VeLaiDong(n);
            };
            _cay.MouseLeave += (s, e) => { var cu = _nutHover; _nutHover = null; VeLaiDong(cu); };
            _cay.AfterExpand += (s, e) => _cay.Invalidate();
            _cay.AfterCollapse += (s, e) => { _nutHover = null; _cay.Invalidate(); };
            _cay.KeyDown += (s, e) => { if (e.KeyCode == Keys.Delete) XoaQuyetDinh(); };
            _cay.DragEnter += KeoVao;
            _cay.DragDrop += ThaVao;
            // Cây nằm trong khung bo tròn riêng ngay dưới tiêu đề thẻ (viền xanh nhạt, lề trong 6 px để góc cây không đè viền)
            var khungCay = new KhungVienBoGoc { Dock = DockStyle.Fill, Padding = new Padding(Px(6), Px(6), Px(4), Px(6)) };
            khungCay.Controls.Add(_cay);
            theCay.Controls.Add(khungCay);
            theCay.Controls.Add(TieuDeThe("1. QUYẾT ĐỊNH"));
            chia.Panel1.Controls.Add(theCay);
            chia.Panel1.Controls.Add(new Panel { Dock = DockStyle.Bottom, Height = Px(10), BackColor = Module_GiaoDienXanhLa.Nen });
            chia.Panel1.Controls.Add(TaoTheThongTin());
            var theXem = new KhungTheQD { Dock = DockStyle.Fill, Padding = new Padding(Px(6), Px(6), Px(6), Px(6)) };   // >= 6 px: góc vuông của trình xem không đè lên góc bo tròn (bán kính 10) của viền thẻ
            _khungXem = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(226, 232, 228), AllowDrop = true };
            _khungXem.DragEnter += KeoVao;
            _khungXem.DragDrop += ThaVao;
            _lblGoiY = new Label
            {
                Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, ForeColor = MauPhu, AllowDrop = true,
                Text = "Chọn một quyết định ở cây bên trái để xem.\n\nCó thể kéo-thả tệp PDF vào đây để nạp thêm."
            };
            _lblGoiY.DragEnter += KeoVao;
            _lblGoiY.DragDrop += ThaVao;
            _khungXem.Controls.Add(_lblGoiY);
            theXem.Controls.Add(_khungXem);
            chia.Panel2.Controls.Add(theXem);
            var vien = new Panel { Dock = DockStyle.Fill, Padding = new Padding(Px(10), Px(0), Px(10), Px(8)), BackColor = Module_GiaoDienXanhLa.Nen };
            _vienThan = vien;
            vien.Controls.Add(chia);
            Controls.Add(vien);
            Controls.Add(tren);
            ResumeLayout(true);
            // Cột cây hẹp (17%, tối đa 235 px): phần còn lại dành cho trang PDF
            chia.SplitterDistance = Math.Max(chia.Panel1MinSize, Math.Min(Px(235), (int)(chia.Width * 0.17)));
        }
        /// <summary>Mở rộng khung xem: ẩn thanh trên + cột cây, trang PDF chiếm gần hết màn hình. Bấm lại (hoặc Esc) để trở về.</summary>
        private void DatCheDoRong(bool bat)
        {
            if (_cheDoRong == bat || IsDisposed) return;
            _cheDoRong = bat;
            SuspendLayout();
            _thanhTren.Visible = !bat;
            _chia.Panel1Collapsed = bat;
            _vienThan.Padding = bat ? new Padding(Px(4), Px(4), Px(4), Px(4)) : new Padding(Px(10), Px(0), Px(10), Px(8));
            ResumeLayout(true);
            if (_nutRong != null)
            {
                _nutRong.Text = bat ? "⛶ Thu gọn" : "⛶ Mở rộng";
                _nutRong.ToolTipText = bat ? "Trở về bố cục có cây thư mục (Esc)" : "Ẩn cây thư mục, dành toàn bộ chỗ cho trang PDF";
            }
        }
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape && _cheDoRong) { DatCheDoRong(false); return true; }
            return base.ProcessCmdKey(ref msg, keyData);
        }
        private static readonly string[] _nhanThongTin = { "Năm", "Mã số", "Ngày nạp", "Máy nạp", "Dung lượng" };
        /// <summary>Thẻ thông tin tệp đang chọn, đặt ngay dưới cây thư mục.</summary>
        private Control TaoTheThongTin()
        {
            var the = new KhungTheQD { Dock = DockStyle.Bottom, Height = Px(14 + 30 + 5 * 22 + 4), Padding = new Padding(Px(6), Px(10), Px(6), Px(8)) };
            var luoi = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = _nhanThongTin.Length, BackColor = Color.White, Padding = new Padding(Px(8), Px(2), Px(8), 0) };
            luoi.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, Px(84)));
            luoi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            _giaTri = new Label[_nhanThongTin.Length];
            for (int i = 0; i < _nhanThongTin.Length; i++)
            {
                luoi.RowStyles.Add(new RowStyle(SizeType.Percent, 100f / _nhanThongTin.Length));
                luoi.Controls.Add(new Label { Text = _nhanThongTin[i] + ":", Dock = DockStyle.Fill, ForeColor = MauTieuDeThongTin, Font = _fontNho, TextAlign = ContentAlignment.MiddleLeft, Margin = Padding.Empty }, 0, i);
                _giaTri[i] = new Label { Dock = DockStyle.Fill, AutoEllipsis = true, ForeColor = MauChu, Font = _fontNho, TextAlign = ContentAlignment.MiddleLeft, Margin = Padding.Empty };
                luoi.Controls.Add(_giaTri[i], 1, i);
            }
            the.Controls.Add(luoi);
            the.Controls.Add(TieuDeThe("2. THÔNG TIN"));
            return the;
        }
        private Label TieuDeThe(string chu) => new()
        {
            Text = chu, Dock = DockStyle.Top, Height = Px(30), AutoEllipsis = true, Padding = new Padding(Px(8), 0, 0, 0), TextAlign = ContentAlignment.MiddleLeft,
            Font = Module_GiaoDienXanhLa.FontTieuDeThe, ForeColor = MauXanh, BackColor = Color.White
        };
        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);
        private static void BatDemKep(TreeView tv)
            => SendMessage(tv.Handle, 0x1100 + 44, (IntPtr)0x0004, (IntPtr)0x0004);   // TVS_EX_DOUBLEBUFFER
        // ===================== VẼ CÂY =====================
        private void VeLaiDong(TreeNode? n)
        {
            if (n == null || n.TreeView != _cay) return;
            var b = n.Bounds;
            if (b.Height > 0) _cay.Invalidate(new Rectangle(0, b.Y, _cay.ClientSize.Width, b.Height));
        }
        private void VeNut(object? sender, DrawTreeNodeEventArgs e)
        {
            var nut = e.Node;
            if (nut == null || e.Bounds.Height <= 0) return;
            var g = e.Graphics;
            var hang = new Rectangle(0, e.Bounds.Y, _cay.ClientSize.Width, e.Bounds.Height);
            bool chon = ReferenceEquals(_cay.SelectedNode, nut);
            bool hover = !chon && ReferenceEquals(_nutHover, nut);
            bool laNam = nut.Level == 0 && nut.Tag == null && nut.Nodes.Count > 0;
            g.FillRectangle(Brushes.White, hang);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            if (chon || hover)
            {
                using var duong = Module_GiaoDienCapKhoa.BoGoc(new RectangleF(Px(4), hang.Y + Px(2), hang.Width - Px(8), hang.Height - Px(4)), Px(6));
                using var to = new SolidBrush(chon ? MauChon : MauHover);
                g.FillPath(to, duong);
                if (chon) using (var vach = new SolidBrush(MauXanh)) g.FillRectangle(vach, Px(4), hang.Y + Px(8), Px(3), hang.Height - Px(16));
            }
            int giuaY = hang.Y + hang.Height / 2;
            if (laNam)
            {
                // mũi tên sổ/thu + tên năm + số lượng
                int cx = Px(18);
                using var but = new Pen(MauXanh, 1.8f * _cay.DeviceDpi / 96f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
                int d = Px(4);
                var diem = nut.IsExpanded
                    ? new[] { new Point(cx - d, giuaY - d / 2), new Point(cx, giuaY + d / 2), new Point(cx + d, giuaY - d / 2) }
                    : new[] { new Point(cx - d / 2, giuaY - d), new Point(cx + d / 2, giuaY), new Point(cx - d / 2, giuaY + d) };
                g.DrawLines(but, diem);
                string ten = nut.Text;
                int vt = ten.IndexOf("  (", StringComparison.Ordinal);
                string chuNam = vt > 0 ? ten[..vt] : ten, chuDem = vt > 0 ? ten[(vt + 2)..] : "";
                var rong = TextRenderer.MeasureText(g, chuNam, _fontNam, Size.Empty, TextFormatFlags.NoPadding);
                int x = Px(34);
                TextRenderer.DrawText(g, chuNam, _fontNam, new Point(x, giuaY - rong.Height / 2), MauXanhSam, TextFormatFlags.NoPadding);
                TextRenderer.DrawText(g, chuDem, _fontNho, new Point(x + rong.Width + Px(6), giuaY - _fontNho.Height / 2), MauPhu, TextFormatFlags.NoPadding);
                return;
            }
            // Dòng quyết định: nhãn PDF + tên tệp
            int xBadge = Px(32), wBadge = Px(28), hBadge = Px(18);
            var kh = new Rectangle(xBadge, giuaY - hBadge / 2, wBadge, hBadge);
            using (var duong = Module_GiaoDienCapKhoa.BoGoc(kh, Px(3)))
            using (var to = new SolidBrush(MauPdf)) g.FillPath(to, duong);
            TextRenderer.DrawText(g, "PDF", _fontPdf, kh, Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            const string ma = "";   // dòng quyết định chỉ hiện tên tệp (mã số xem ở thẻ "Thông tin quyết định")
            int rongMa = ma.Length == 0 ? 0 : TextRenderer.MeasureText(g, ma, _fontNho, Size.Empty, TextFormatFlags.NoPadding).Width + Px(10);
            int xChu = xBadge + wBadge + Px(8);
            var vungChu = new Rectangle(xChu, hang.Y, Math.Max(0, hang.Right - xChu - rongMa - Px(8)), hang.Height);
            TextRenderer.DrawText(g, nut.Text, Font, vungChu, chon ? MauXanhSam : MauChu,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
            if (ma.Length > 0)
                TextRenderer.DrawText(g, ma, _fontNho, new Rectangle(hang.Right - rongMa - Px(6), hang.Y, rongMa, hang.Height), MauPhu,
                    TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
        }
        // ===================== NẠP DANH SÁCH =====================
        /// <summary>Form3_1_ThiDua_Vo gọi mỗi lần mở tab: đọc lại thư mục ở luồng nền rồi dựng cây.</summary>
        public async Task LamMoiAsync(int? chonNam = null, string? chonDuongDan = null)
        {
            if (IsDisposed) return;
            int lan = ++_lanLamMoi;
            List<QuyetDinhThiDua> ds;
            try { ds = await Task.Run(Module_QuyetDinhThiDua.LietKe); }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[Form3_14.LamMoiAsync] " + ex.Message);
                return;
            }
            if (IsDisposed || lan != _lanLamMoi) return;   // có lượt làm mới mới hơn
            _tatCa = ds;
            string? giuNam = chonNam?.ToString() ?? _cboNam.SelectedItem as string;
            _dangDungCay = true;
            try
            {
                _cboNam.BeginUpdate();
                _cboNam.Items.Clear();
                _cboNam.Items.Add(MucTatCa);
                foreach (int nam in ds.Select(q => q.Nam).Distinct()) _cboNam.Items.Add(nam.ToString());
                int vt = giuNam == null ? 0 : _cboNam.Items.IndexOf(giuNam);
                _cboNam.SelectedIndex = vt < 0 ? 0 : vt;
                _cboNam.EndUpdate();
            }
            finally { _dangDungCay = false; }
            int soNam = ds.Select(q => q.Nam).Distinct().Count();
            _lblDem.Text = ds.Count == 0 ? "Chưa có quyết định nào" : $"{ds.Count} quyết định thuộc {soNam} năm · {Module_QuyetDinhThiDua.DinhDangDungLuong(ds.Sum(q => q.DungLuong))}";
            DungCay(chonDuongDan ?? (_cay.SelectedNode?.Tag as QuyetDinhThiDua)?.DuongDan);
            await TuMoTepDauTienAsync();
        }
        /// <summary>Chưa chọn gì (mới mở tab) -> chọn và mở luôn tệp PDF đầu tiên của thư mục năm đầu tiên. Mọi lỗi đều nuốt, không làm hỏng trang.</summary>
        private async Task TuMoTepDauTienAsync()
        {
            try
            {
                if (IsDisposed) return;
                if (_cay.SelectedNode?.Tag is not QuyetDinhThiDua)
                {
                    var dau = _cay.Nodes.Cast<TreeNode>().SelectMany(n => n.Nodes.Cast<TreeNode>()).FirstOrDefault(n => n.Tag is QuyetDinhThiDua);
                    if (dau == null) return;   // chưa có quyết định nào
                    DungCay(((QuyetDinhThiDua)dau.Tag).DuongDan);
                }
                // Đã chọn mà trình xem chưa mở tệp nào thì mở; đang xem sẵn thì giữ nguyên
                if (_cay.SelectedNode?.Tag is QuyetDinhThiDua && (_trinhXem == null || _trinhXem.IsDisposed || !_trinhXem.Visible))
                    await ChonNutAsync(_cay.SelectedNode);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[Form3_14.TuMoTepDauTienAsync] " + ex.Message);
            }
        }
        private static string TenNut(QuyetDinhThiDua q)
            => q.TenGoc.Length > 0
                ? $"{q.Stt}. {(q.TenGoc.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase) ? q.TenGoc[..^4] : q.TenGoc)}"
                : $"{q.Stt}. {q.TenHienThi}";
        /// <summary>Dựng lại cây theo bộ lọc năm + từ khóa. Giữ nguyên quyết định đang chọn nếu còn.</summary>
        private void DungCay(string? chonDuongDan = null)
        {
            if (IsDisposed) return;
            chonDuongDan ??= (_cay.SelectedNode?.Tag as QuyetDinhThiDua)?.DuongDan;
            string? namLoc = _cboNam.SelectedItem as string;
            bool locNam = namLoc != null && namLoc != MucTatCa;
            var hien = _tatCa.Where(q => !locNam || q.Nam.ToString() == namLoc);
            TreeNode? nutChon = null;
            _dangDungCay = true;
            _cay.BeginUpdate();
            try
            {
                _nutHover = null;
                _cay.Nodes.Clear();
                foreach (var nhom in hien.GroupBy(q => q.Nam))
                {
                    var nutNam = new TreeNode($"Năm {nhom.Key}  ({nhom.Count()})");
                    foreach (var qd in nhom)
                    {
                        var nut = new TreeNode(TenNut(qd)) { Tag = qd, ToolTipText = ChuMoTa(qd) };
                        nutNam.Nodes.Add(nut);
                        if (chonDuongDan != null && string.Equals(qd.DuongDan, chonDuongDan, StringComparison.OrdinalIgnoreCase)) nutChon = nut;
                    }
                    _cay.Nodes.Add(nutNam);
                }
                // Lọc năm / từ khóa -> mở hết; xem tất cả -> chỉ mở năm mới nhất cho gọn
                if (locNam) _cay.ExpandAll();
                else if (_cay.Nodes.Count > 0) _cay.Nodes[0].Expand();
                if (nutChon != null) { nutChon.Parent?.Expand(); _cay.SelectedNode = nutChon; nutChon.EnsureVisible(); }
                else _cay.SelectedNode = null;
                if (_cay.Nodes.Count == 0)
                    _cay.Nodes.Add(new TreeNode("Chưa có quyết định. Bấm \"Nạp quyết định\""));
            }
            finally { _cay.EndUpdate(); _dangDungCay = false; }
            DatTrangThaiXem(nutChon?.Tag as QuyetDinhThiDua);
        }
        private static string ChuMoTa(QuyetDinhThiDua q)
            => $"Tên lưu: {q.TenHienThi}\nTệp gốc: {(q.TenGoc.Length == 0 ? "(không rõ)" : q.TenGoc)}\nNạp: {Module_QuyetDinhThiDua.NgayDep(q.NgayNap)}"
             + $"\nTài khoản: {(q.TaiKhoanNap.Length == 0 ? "-" : q.TaiKhoanNap)}   Máy: {(q.MayNap.Length == 0 ? "-" : q.MayNap)}\nDung lượng: {Module_QuyetDinhThiDua.DinhDangDungLuong(q.DungLuong)}";
        private void DatTrangThaiXem(QuyetDinhThiDua? qd)
        {
            _btnXoa.Enabled = _btnDoiNam.Enabled = qd != null;
            if (qd == null)
            {
                foreach (var l in _giaTri) l.Text = "";
                if (_trinhXem != null && !_trinhXem.IsDisposed) { _trinhXem.DisposePdf(); _trinhXem.Hide(); }
                _lblGoiY.Visible = true;
                return;
            }
            string gio = Module_QuyetDinhThiDua.NgayDep(qd.NgayNap);   // chỉ ngày nạp, không ghi giờ phút
            string[] v =
            {
                $"{qd.Nam}", qd.MaSo, gio, qd.MayNap.Length == 0 ? "-" : qd.MayNap, Module_QuyetDinhThiDua.DinhDangDungLuong(qd.DungLuong)
            };
            for (int i = 0; i < v.Length; i++) _giaTri[i].Text = v[i];
        }
        // ===================== XEM PDF =====================
        private async Task ChonNutAsync(TreeNode? nut)
        {
            if (_dangDungCay || IsDisposed) return;
            if (nut?.Tag is not QuyetDinhThiDua qd) { DatTrangThaiXem(null); return; }
            DatTrangThaiXem(qd);
            try
            {
                if (_trinhXem == null || _trinhXem.IsDisposed)
                {
                    _trinhXem = new Form7_5_CongCu_HuongDanPDF
                    {
                        TopLevel = false, FormBorderStyle = FormBorderStyle.None, Dock = DockStyle.Fill, NhungTrongTrang = true, AllowDrop = true
                    };
                    _trinhXem.DragEnter += KeoVao;
                    _trinhXem.DragDrop += ThaVao;
                    _khungXem.Controls.Add(_trinhXem);
                    _nutRong = _trinhXem.ThemNutThanhCongCu("⛶ Mở rộng", "Ẩn cây thư mục, dành toàn bộ chỗ cho trang PDF", () => DatCheDoRong(!_cheDoRong));
                }
                _lblGoiY.Visible = false;
                if (!_trinhXem.Visible) _trinhXem.Show();
                _trinhXem.BringToFront();
                await _trinhXem.LoadPdfAsync(qd.DuongDan);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[Form3_14.ChonNutAsync] " + ex);
                { _lblGoiY.Text = "Không mở được quyết định này: " + ex.Message; _lblGoiY.Visible = true; }
            }
        }
        // ===================== NẠP / XÓA =====================
        private static void KeoVao(object? s, DragEventArgs e)
            => e.Effect = e.Data?.GetDataPresent(DataFormats.FileDrop) == true ? DragDropEffects.Copy : DragDropEffects.None;
        private void ThaVao(object? s, DragEventArgs e)
        {
            if (e.Data?.GetData(DataFormats.FileDrop) is string[] ds && ds.Length > 0)
                BeginInvoke(new Action(() => MoHopNap(ds)));   // thoát khỏi vòng kéo-thả trước khi mở hộp
        }
        private async void MoHopNap(string[]? tepKeoVao)
        {
            int namMacDinh = int.TryParse(_cboNam.SelectedItem as string, out int n) ? n
                           : (_cay.SelectedNode?.Tag as QuyetDinhThiDua)?.Nam ?? Module_HeThong.LayNamHeThong() - 1;
            int soNap; List<int> cacNam;
            using (var dlg = new Form3_15_ThiDua_NapQuyetDinh(namMacDinh))
            {
                if (tepKeoVao != null) dlg.Shown += async (s, e) => await dlg.ThemDuongDanAsync(tepKeoVao);
                dlg.ShowDialog(this);
                soNap = dlg.SoDaNap; cacNam = dlg.CacNamDaNap.ToList();
            }
            if (soNap <= 0 || IsDisposed) return;
            // Chỉ nạp vào 1 năm thì lọc đúng năm đó; nhiều năm thì xem tất cả
            await LamMoiAsync(cacNam.Count == 1 ? cacNam[0] : null, null);
            if (cacNam.Count != 1) { _dangDungCay = true; _cboNam.SelectedIndex = 0; _dangDungCay = false; DungCay(); }
            var moiNhat = _tatCa.Where(q => cacNam.Contains(q.Nam)).OrderByDescending(q => q.NgayNap).ThenByDescending(q => q.Stt).FirstOrDefault();
            if (moiNhat != null) { DungCay(moiNhat.DuongDan); await ChonNutAsync(_cay.SelectedNode); }
        }
        private void DoiNamQuyetDinh()
        {
            if (_cay.SelectedNode?.Tag is not QuyetDinhThiDua qd) return;
            int? namMoi = HoiNam(qd);
            if (namMoi == null || namMoi == qd.Nam) return;
            DialogResult kq;
            using (var xm = new Form1_4_HeThong_XacMinhAdmin())
            {
                xm.TopMost = true;
                xm.StartPosition = FormStartPosition.CenterScreen;
                kq = xm.ShowDialog();
            }
            if (kq != DialogResult.OK) return;
            try
            {
                _trinhXem?.DisposePdf();   // nhả tệp đang mở trước khi di chuyển
                var moi = Module_QuyetDinhThiDua.ChuyenNam(qd, namMoi.Value, Module_TaiKhoan.TenTaiKhoan_RAM ?? "");
                _ = LamMoiAsync(null, moi.DuongDan);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Không đổi được năm:\n" + ex.Message, Module_HeThong.TieuDe_Loi, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        /// <summary>Hộp nhỏ tông xanh chọn năm đích.</summary>
        private int? HoiNam(QuyetDinhThiDua qd)
        {
            using var f = new Form
            {
                Text = "Đổi năm quyết định", StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false, MinimizeBox = false, ShowInTaskbar = false, AutoScaleMode = AutoScaleMode.None,
                BackColor = Module_GiaoDienXanhLa.Nen, Font = Module_GiaoDienXanhLa.FontO, ClientSize = new Size(Px(430), Px(210))
            };
            var cbo = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(Px(20), Px(86)), Width = Px(150) };
            for (int n = Module_HeThong.LayNamHeThong(); n >= Module_HeThong.NAM_NHO_NHAT; n--) cbo.Items.Add(n);
            cbo.SelectedItem = qd.Nam;
            var ok = new NutBoGoc("Đổi năm", true) { Size = new Size(Px(120), Px(34)), Location = new Point(Px(170), Px(150)), DialogResult = DialogResult.OK };
            var huy = new NutBoGoc("Hủy", false) { Size = new Size(Px(100), Px(34)), Location = new Point(Px(300), Px(150)), DialogResult = DialogResult.Cancel };
            f.Controls.Add(new Label
            {
                Text = $"Chuyển \"{TenNut(qd)}\"\nsang năm khác (STT sẽ được cấp lại ở năm mới).", Location = new Point(Px(20), Px(16)), Size = new Size(Px(390), Px(56)), ForeColor = MauChu
            });
            f.Controls.Add(new Label { Text = "Năm đúng của quyết định", Location = new Point(Px(20), Px(66)), AutoSize = true, ForeColor = MauPhu, Font = Module_GiaoDienXanhLa.FontNhan });
            f.Controls.Add(cbo); f.Controls.Add(ok); f.Controls.Add(huy);
            Module_GiaoDienQuyetDinh.GanCombo(cbo);
            f.AcceptButton = ok; f.CancelButton = huy;
            return f.ShowDialog(this) == DialogResult.OK && cbo.SelectedItem is int n2 ? n2 : null;
        }
        private void XoaQuyetDinh()
        {
            if (_cay.SelectedNode?.Tag is not QuyetDinhThiDua qd) return;
            if (MessageBox.Show(this,
                    $"Xóa vĩnh viễn quyết định này?\n\n{qd.TenHienThi}\nTệp gốc: {(qd.TenGoc.Length == 0 ? "(không rõ)" : qd.TenGoc)}\n\nThao tác này không thể khôi phục!",
                    "Xác nhận xóa quyết định", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
            DialogResult kq;
            using (var xm = new Form1_4_HeThong_XacMinhAdmin())
            {
                xm.TopMost = true;
                xm.StartPosition = FormStartPosition.CenterScreen;
                kq = xm.ShowDialog();
            }
            if (kq != DialogResult.OK) return;
            try
            {
                _trinhXem?.DisposePdf();   // nhả tệp đang mở trước khi xóa
                Module_QuyetDinhThiDua.Xoa(qd, Module_TaiKhoan.TenTaiKhoan_RAM ?? "");
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Không xóa được quyết định:\n" + ex.Message, Module_HeThong.TieuDe_Loi, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            _tatCa.RemoveAll(q => string.Equals(q.DuongDan, qd.DuongDan, StringComparison.OrdinalIgnoreCase));
            _ = LamMoiAsync();
        }
    }
}
