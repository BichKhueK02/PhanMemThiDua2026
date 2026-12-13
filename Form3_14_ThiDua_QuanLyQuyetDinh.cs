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
        private NutBoGoc _btnNap = null!;
        private ContextMenuStrip _menu = null!;
        private TreeNode? _nutMenu;   // dòng dưới con trỏ lúc bấm chuột phải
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
                foreach (var h in _hinhMenu.Values) h.Dispose();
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
            var hang = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 1, BackColor = Module_GiaoDienXanhLa.Nen };
            hang.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            hang.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, Px(200)));
            hang.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            hang.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, Px(190)));
            hang.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            _cboNam = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Anchor = AnchorStyles.Left | AnchorStyles.Right, FlatStyle = FlatStyle.Standard };
            _cboNam.Items.Add(MucTatCa);
            _cboNam.SelectedIndex = 0;
            _cboNam.SelectedIndexChanged += (s, e) => { if (!_dangDungCay) DungCay(); };
            int caoNut = _cboNam.Height + Px(10);   // nút cao hơn ô chọn năm một chút cho dễ bấm
            _btnNap = new NutBoGoc("+ Nạp quyết định", true) { Anchor = AnchorStyles.Left | AnchorStyles.Right, Height = caoNut, Margin = new Padding(Px(10), 0, 0, 0) };
            _btnNap.Click += (s, e) => MoHopNap(null);
            hang.Controls.Add(new Label { Text = "Xem năm:", AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(0, 0, Px(8), 0), ForeColor = MauPhu }, 0, 0);
            hang.Controls.Add(_cboNam, 1, 0);
            hang.Controls.Add(_lblDem, 2, 0);   // dòng đếm nằm ngay bên phải ô lọc năm
            hang.Controls.Add(_btnNap, 3, 0);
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
            _cay.AfterSelect += async (s, e) => await ChonSauKhiDungAsync(e.Node);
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
            _cay.KeyDown += (s, e) =>
            {
                if (_cay.SelectedNode?.Tag is not QuyetDinhThiDua qd) return;
                if (e.KeyCode == Keys.Delete) XoaQuyetDinh(qd);
                else if (e.KeyCode == Keys.F2) DoiTenQuyetDinh(qd);
            };
            _menu = new ContextMenuStrip();
            _menu.Opening += MoMenu;
            Module_MenuChuotPhai.TichHopGiaoDien(_menu);   // kiểu menu chung của phần mềm (đăng ký sau MoMenu: mục dựng xong mới áp kiểu)
            _cay.ContextMenuStrip = _menu;
            _cay.MouseDown += (s, e) =>
            {
                _nutMenu = _cay.GetNodeAt(e.Location);
                // bấm chuột phải vào một quyết định thì chọn luôn nó (và mở xem); vào dòng năm thì chỉ nhớ dòng đó, không đổi trang xem
                if (e.Button == MouseButtons.Right && _nutMenu?.Tag is QuyetDinhThiDua) _cay.SelectedNode = _nutMenu;
            };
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
                Text = "Chọn một quyết định ở cây bên trái để xem.\n\nBấm chuột phải vào quyết định hoặc vào năm để đổi tên, đổi năm hay xóa.\nKéo-thả tệp PDF vào đây để nạp thêm."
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
            var tacVu = Task.Run(Module_QuyetDinhThiDua.LietKe);   // đọc thư mục ở nền...
            try
            {
                if (_trinhXem == null && !IsDisposed) { await Task.Yield(); DamBaoTrinhXem(); }   // ...trong lúc luồng giao diện dựng sẵn trình xem PDF
                ds = await tacVu;
            }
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
        private int _lanChon;
        /// <summary>Lướt nhanh qua nhiều quyết định (phím mũi tên): chỉ mở tệp dừng lại cuối cùng, không dựng PDF cho từng dòng lướt qua.</summary>
        private async Task ChonSauKhiDungAsync(TreeNode? nut)
        {
            int lan = ++_lanChon;
            if (_dangDungCay || IsDisposed) return;
            if (nut?.Tag is QuyetDinhThiDua) { DatTrangThaiXem((QuyetDinhThiDua)nut.Tag); await Task.Delay(120); }
            // Chọn bằng chuột phải: đợi menu đóng rồi mới mở PDF, không thì trình xem lấy tiêu điểm làm menu vừa hiện bị tắt
            while (lan == _lanChon && !IsDisposed && _menu.Visible) await Task.Delay(100);
            if (lan != _lanChon || IsDisposed) return;
            await ChonNutAsync(nut);
        }
        /// <summary>Dựng trình xem PDF một lần (việc nặng nhất của lần mở đầu tiên).</summary>
        private Form7_5_CongCu_HuongDanPDF DamBaoTrinhXem()
        {
            if (_trinhXem != null && !_trinhXem.IsDisposed) return _trinhXem;
            _trinhXem = new Form7_5_CongCu_HuongDanPDF
            {
                TopLevel = false, FormBorderStyle = FormBorderStyle.None, Dock = DockStyle.Fill, NhungTrongTrang = true, AllowDrop = true, Visible = false
            };
            _trinhXem.DragEnter += KeoVao;
            _trinhXem.DragDrop += ThaVao;
            _khungXem.Controls.Add(_trinhXem);
            _nutRong = _trinhXem.ThemNutThanhCongCu("⛶ Mở rộng", "Ẩn cây thư mục, dành toàn bộ chỗ cho trang PDF", () => DatCheDoRong(!_cheDoRong));
            return _trinhXem;
        }
        private async Task ChonNutAsync(TreeNode? nut)
        {
            if (_dangDungCay || IsDisposed) return;
            if (nut?.Tag is not QuyetDinhThiDua qd) { DatTrangThaiXem(null); return; }
            DatTrangThaiXem(qd);
            try
            {
                DamBaoTrinhXem();
                _lblGoiY.Visible = false;
                if (!_trinhXem!.Visible) _trinhXem.Show();
                _trinhXem.BringToFront();
                // "Lưu bản sao" đặt sẵn tên theo tên tệp gốc đã nạp (không có thì tên lưu)
                _trinhXem.TenTaiLieuKhiLuu = qd.TenGoc.Length > 0
                    ? (qd.TenGoc.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase) ? qd.TenGoc[..^4] : qd.TenGoc)
                    : qd.TenHienThi;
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
        private async void MoHopNap(string[]? tepKeoVao, int? namChon = null)
        {
            int namMacDinh = namChon ?? (int.TryParse(_cboNam.SelectedItem as string, out int n) ? n
                           : (_cay.SelectedNode?.Tag as QuyetDinhThiDua)?.Nam ?? Module_HeThong.LayNamHeThong() - 1);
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
        // ===================== MENU CHUỘT PHẢI =====================
        private static readonly Color XanhLa = Color.FromArgb(22, 163, 74), Do = Color.FromArgb(220, 38, 38);
        private readonly Dictionary<string, Image> _hinhMenu = new();
        /// <summary>Biểu tượng tự vẽ cho mục menu (cùng bộ với nút/menu khác), tạo một lần rồi dùng lại; thu hồi khi đóng form.</summary>
        private Image Hinh(string loai, Color mau)
        {
            string khoa = loai + mau.ToArgb();
            if (!_hinhMenu.TryGetValue(khoa, out var anh)) _hinhMenu[khoa] = anh = Module_BieuTuongNut.VeBieuTuong(loai, Px(18), mau);
            return anh;
        }
        private void MoMenu(object? s, System.ComponentModel.CancelEventArgs e)
        {
            _menu.Items.Clear();
            var nut = _nutMenu;
            if (nut?.Tag is QuyetDinhThiDua qd)
            {
                ThemMuc("Đổi tên", "ButChi", XanhLa, () => DoiTenQuyetDinh(qd), "F2");
                ThemMuc("Đổi năm", "Lich", XanhLa, () => DoiNamQuyetDinh(qd));
                _menu.Items.Add(new ToolStripSeparator());
                ThemMuc("Xóa", "ThungRac", Do, () => XoaQuyetDinh(qd), "Del");
            }
            else if (nut != null && nut.Level == 0 && nut.Nodes.Count > 0 && nut.Nodes[0].Tag is QuyetDinhThiDua dau)
            {
                int nam = dau.Nam;
                ThemMuc($"Nạp thêm vào năm {nam}", "Cong", XanhLa, () => MoHopNap(null, nam));
                ThemMuc("Đổi sang năm khác", "Lich", XanhLa, () => DoiNamCaThuMuc(nam));
                _menu.Items.Add(new ToolStripSeparator());
                ThemMuc($"Xóa cả năm {nam}", "ThungRac", Do, () => XoaCaNam(nam));
            }
            else ThemMuc("Nạp quyết định", "Cong", XanhLa, () => MoHopNap(null));
            if (_tatCa.Count > 0)
            {
                _menu.Items.Add(new ToolStripSeparator());
                ThemMuc("Xuất tất cả kho quyết định", "Pdf", Do, XuatTatCaKho);
            }
            // Menu rỗng lúc bắt đầu mở thì WinForms đặt sẵn Cancel = true => lần bấm đầu không hiện; mục vừa dựng xong nên cho mở
            e.Cancel = _menu.Items.Count == 0;
        }
        /// <summary>Xuất toàn bộ kho ra thư mục chọn: xác minh Admin trước, rồi chọn nơi lưu, chép ở nền.</summary>
        private async void XuatTatCaKho()
        {
            if (!XacMinhAdmin() || IsDisposed) return;
            string thuMuc;
            using (var dlg = new FolderBrowserDialog
            {
                Description = "Chọn nơi lưu bản xuất toàn bộ kho quyết định thi đua",
                UseDescriptionForTitle = true,
                ShowNewFolderButton = true,
                // Luôn gợi ý Desktop (người dùng yêu cầu), không dùng ClientGuid để khỏi nhảy về thư mục nạp quyết định lần trước
                SelectedPath = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory)
            })
            {
                if (dlg.ShowDialog(this) != DialogResult.OK || string.IsNullOrWhiteSpace(dlg.SelectedPath)) return;
                thuMuc = dlg.SelectedPath;
            }
            var conTro = Cursor;
            Cursor = Cursors.WaitCursor;
            try
            {
                var (daTao, soTep) = await Task.Run(() => Module_QuyetDinhThiDua.XuatTatCaAsync(thuMuc, TaiKhoan));
                if (IsDisposed) return;
                MessageBox.Show(this, $"Đã xuất {soTep} quyết định vào thư mục:\n{daTao}", "Xuất kho quyết định", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Module_XuatNhapDuLieuThiDua.MoVaChonTepTrongExplorer(daTao);   // mở thư mục chứa, chọn sẵn thư mục vừa xuất (không mở vào trong)
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException)
            {
                if (!IsDisposed) BaoLoi("Không xuất được kho quyết định", ex);
            }
            finally { if (!IsDisposed) Cursor = conTro; }
        }
        private void ThemMuc(string chu, string hinh, Color mau, Action viec, string? phim = null)
            => _menu.Items.Add(new ToolStripMenuItem(chu, Hinh(hinh, mau), (a, b) => viec()) { ShortcutKeyDisplayString = phim });
        private bool XacMinhAdmin()
        {
            using var xm = Form1_4_HeThong_XacMinhAdmin.Lay();
            xm.TopMost = true;
            xm.StartPosition = FormStartPosition.CenterScreen;
            return xm.ShowDialog() == DialogResult.OK;
        }
        private static string TaiKhoan => Module_TaiKhoan.TenTaiKhoan_RAM ?? "";
        private void BaoLoi(string viec, Exception ex)
            => MessageBox.Show(this, viec + ":\n" + ex.Message, Module_HeThong.TieuDe_Loi, MessageBoxButtons.OK, MessageBoxIcon.Error);
        private void DoiTenQuyetDinh(QuyetDinhThiDua qd)
        {
            string hienTai = qd.TenGoc.Length > 0 ? (qd.TenGoc.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase) ? qd.TenGoc[..^4] : qd.TenGoc) : qd.TenHienThi;
            string? ten = HoiTen("Đổi tên quyết định", "Tên mới của quyết định (chỉ đổi tên hiển thị, không đổi nội dung PDF)", hienTai);
            if (ten == null || ten.Trim() == hienTai) return;
            try
            {
                Module_QuyetDinhThiDua.DoiTen(qd, ten, TaiKhoan);
                _ = LamMoiAsync(null, qd.DuongDan);
            }
            catch (Exception ex) { BaoLoi("Không đổi được tên", ex); }
        }
        private void DoiNamQuyetDinh(QuyetDinhThiDua qd)
        {
            int? namMoi = HoiNam("Gán lại năm cho quyết định", $"Quyết định \"{TenNut(qd)}\" đang ở năm {qd.Nam}.\nChọn năm ĐÚNG để chuyển nó sang (số thứ tự sẽ được cấp lại ở năm mới).", qd.Nam);
            if (namMoi == null || namMoi == qd.Nam || !XacMinhAdmin()) return;
            try
            {
                _trinhXem?.DisposePdf();   // nhả tệp đang mở trước khi di chuyển
                var moi = Module_QuyetDinhThiDua.ChuyenNam(qd, namMoi.Value, TaiKhoan);
                _ = LamMoiAsync(namMoi.Value, moi.DuongDan);
            }
            catch (Exception ex) { BaoLoi("Không đổi được năm", ex); }
        }
        private void DoiNamCaThuMuc(int nam)
        {
            int soLuong = _tatCa.Count(q => q.Nam == nam);
            int? namMoi = HoiNam($"Đổi cả năm {nam}", $"Chuyển toàn bộ {soLuong} quyết định của năm {nam} sang năm khác.\nNếu năm đích đã có quyết định, các quyết định này được xếp nối tiếp phía sau.", nam);
            if (namMoi == null || namMoi == nam || !XacMinhAdmin()) return;
            try
            {
                _trinhXem?.DisposePdf();
                int dem = Module_QuyetDinhThiDua.DoiNamCaThuMuc(nam, namMoi.Value, TaiKhoan);
                _ = LamMoiAsync(namMoi.Value, null);
                MessageBox.Show(this, $"Đã chuyển {dem} quyết định từ năm {nam} sang năm {namMoi}.", "Đổi năm", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { BaoLoi("Không đổi được năm", ex); _ = LamMoiAsync(); }
        }
        private void XoaCaNam(int nam)
        {
            int soLuong = _tatCa.Count(q => q.Nam == nam);
            if (MessageBox.Show(this, $"Xóa vĩnh viễn TOÀN BỘ {soLuong} quyết định của năm {nam}?\n\nThao tác này không thể khôi phục!",
                    "Xác nhận xóa cả năm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes || !XacMinhAdmin()) return;
            try
            {
                _trinhXem?.DisposePdf();
                Module_QuyetDinhThiDua.XoaCaNam(nam, TaiKhoan);
            }
            catch (Exception ex) { BaoLoi("Không xóa hết được", ex); }
            _ = LamMoiAsync();
        }
        /// <summary>Hộp nhỏ tông xanh chọn năm đích.</summary>
        private int? HoiNam(string tieuDe, string moTa, int namHienTai)
        {
            using var f = new Form
            {
                Text = tieuDe, StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false, MinimizeBox = false, ShowInTaskbar = false, AutoScaleMode = AutoScaleMode.None,
                BackColor = Module_GiaoDienXanhLa.Nen, Font = Module_GiaoDienXanhLa.FontO, ClientSize = new Size(Px(460), Px(230))
            };
            var cbo = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(Px(20), Px(106)), Width = Px(150) };
            for (int n = Module_HeThong.LayNamHeThong(); n >= Module_HeThong.NAM_NHO_NHAT; n--) cbo.Items.Add(n);
            cbo.SelectedItem = namHienTai;
            var ok = new NutBoGoc("Chuyển", true) { Size = new Size(Px(120), Px(34)), Location = new Point(Px(200), Px(172)), DialogResult = DialogResult.OK };
            var huy = new NutBoGoc("Hủy", false) { Size = new Size(Px(100), Px(34)), Location = new Point(Px(330), Px(172)), DialogResult = DialogResult.Cancel };
            f.Controls.Add(new Label { Text = moTa, Location = new Point(Px(20), Px(14)), Size = new Size(Px(420), Px(70)), ForeColor = MauChu });
            f.Controls.Add(new Label { Text = "Năm đúng:", Location = new Point(Px(20), Px(84)), AutoSize = true, ForeColor = MauPhu, Font = Module_GiaoDienXanhLa.FontNhan });
            f.Controls.Add(cbo); f.Controls.Add(ok); f.Controls.Add(huy);
            Module_GiaoDienQuyetDinh.GanCombo(cbo);
            f.AcceptButton = ok; f.CancelButton = huy;
            return f.ShowDialog(this) == DialogResult.OK && cbo.SelectedItem is int n2 ? n2 : null;
        }
        /// <summary>Hộp nhỏ tông xanh nhập một dòng chữ; Hủy trả về null.</summary>
        private string? HoiTen(string tieuDe, string moTa, string hienTai)
        {
            using var f = new Form
            {
                Text = tieuDe, StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false, MinimizeBox = false, ShowInTaskbar = false, AutoScaleMode = AutoScaleMode.None,
                BackColor = Module_GiaoDienXanhLa.Nen, Font = Module_GiaoDienXanhLa.FontO, ClientSize = new Size(Px(560), Px(190))
            };
            var o = new TextBox { Location = new Point(Px(20), Px(66)), Width = Px(520), MaxLength = 150, Text = hienTai };
            var ok = new NutBoGoc("Lưu tên", true) { Size = new Size(Px(120), Px(34)), Location = new Point(Px(300), Px(130)), DialogResult = DialogResult.OK };
            var huy = new NutBoGoc("Hủy", false) { Size = new Size(Px(100), Px(34)), Location = new Point(Px(430), Px(130)), DialogResult = DialogResult.Cancel };
            f.Controls.Add(new Label { Text = moTa, Location = new Point(Px(20), Px(16)), Size = new Size(Px(520), Px(44)), ForeColor = MauChu });
            f.Controls.Add(o); f.Controls.Add(ok); f.Controls.Add(huy);
            f.AcceptButton = ok; f.CancelButton = huy;
            f.Shown += (s, e) => { o.Focus(); o.SelectAll(); };
            return f.ShowDialog(this) == DialogResult.OK && o.Text.Trim().Length > 0 ? o.Text.Trim() : null;
        }
        private void XoaQuyetDinh(QuyetDinhThiDua qd)
        {
            if (MessageBox.Show(this,
                    $"Xóa vĩnh viễn quyết định này?\n\n{TenNut(qd)}\nNăm: {qd.Nam}\n\nThao tác này không thể khôi phục!",
                    "Xác nhận xóa quyết định", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes || !XacMinhAdmin()) return;
            try
            {
                _trinhXem?.DisposePdf();   // nhả tệp đang mở trước khi xóa
                Module_QuyetDinhThiDua.Xoa(qd, TaiKhoan);
            }
            catch (Exception ex)
            {
                BaoLoi("Không xóa được quyết định", ex);
                return;
            }
            _tatCa.RemoveAll(q => string.Equals(q.DuongDan, qd.DuongDan, StringComparison.OrdinalIgnoreCase));
            _ = LamMoiAsync();
        }
    }
}
