///TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026
using PdfiumViewer;
using System.Diagnostics;
using System.Runtime.InteropServices;
namespace PhanMemThiDua2026
{
    //TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026
    public partial class Form7_5_CongCu_HuongDanPDF : Form
    {
        // ====== CẤU HÌNH ======
        /// <summary>
        /// Form bị ẩn quá N phút thì giải phóng tài liệu PDF khỏi RAM (hiện lại sẽ tự nạp lại đúng trang đang xem).
        /// 0 = tắt, luôn giữ trong RAM.
        /// </summary>
        private const int TuGiaiPhongSauPhut = 3;
        private PdfViewer pdfViewer = null!;
        private readonly ChanConTroKhiKhongCoTaiLieu _chanConTro;   // giữ tham chiếu suốt đời form (lớp con cửa sổ)
        private readonly Label _lblDangTai;
        /// <summary>
        /// PdfiumViewer 2.13: PdfViewer.Document = null (giải phóng RAM / đóng tài liệu) chỉ xóa trường của PdfViewer,
        /// KHÔNG báo cho PdfRenderer bên trong => renderer vẫn giữ tài liệu ĐÃ Dispose cùng bộ đệm trang. Rê chuột vào khung
        /// xem lúc đó, WM_SETCURSOR làm thư viện tra liên kết của trang chưa tra trên tài liệu đã đóng => NullReferenceException
        /// trong PdfRenderer.GetPageLinks, bật hộp "Lỗi Giao Diện" (nhật ký lỗi 06/12; đã đọc IL thư viện để xác nhận).
        /// Khi PdfViewer không có tài liệu: chỉ đặt con trỏ mặc định, không chuyển thông điệp vào thư viện.
        /// Có tài liệu thì đi qua nguyên vẹn (con trỏ bàn tay trên liên kết vẫn như cũ).
        /// </summary>
        private sealed class ChanConTroKhiKhongCoTaiLieu : NativeWindow
        {
            private const int WM_SETCURSOR = 0x0020;
            private readonly PdfViewer _viewer;
            public ChanConTroKhiKhongCoTaiLieu(PdfViewer viewer)
            {
                _viewer = viewer;
                var renderer = viewer.Renderer;
                renderer.HandleCreated += (_, _) => { if (Handle == IntPtr.Zero) AssignHandle(renderer.Handle); };
                renderer.HandleDestroyed += (_, _) => { if (Handle != IntPtr.Zero) ReleaseHandle(); };
                if (renderer.IsHandleCreated) AssignHandle(renderer.Handle);
            }
            protected override void WndProc(ref Message m)
            {
                if (m.Msg == WM_SETCURSOR && _viewer.Document == null)
                {
                    Cursor.Current = Cursors.Default;
                    m.Result = (IntPtr)1;   // đã xử lý: Windows không tự đặt con trỏ khác
                    return;
                }
                base.WndProc(ref m);
            }
        }
        // Font tạo lười (lần đầu cần mới tạo, trên luồng UI) để gọi static DamBaoPdfium() từ luồng nền
        // không kéo theo việc khởi tạo Font / Module_HeThong.
        private static Font? _fontDangTai;
        private static Font LayFontDangTai()
            => _fontDangTai ??= new Font(Module_HeThong.TenFontHeThong, 12F, FontStyle.Italic);
        // ====== Nạp thư viện PDFium (dùng chung toàn app, thread-safe) ======
        private static readonly Lock _khoaPdfium = new();
        private static bool _daDangKyPdfium = false;
        //private static IntPtr _pdfiumHandle = IntPtr.Zero;
        private static string? _loiPdfium;
        // ====== Trạng thái tài liệu đang mở ======
        private int _loadVersion = 0;               // tăng mỗi lần nạp/đóng -> hủy các lần nạp cũ đang chạy nền
        private string? _pathDangMo;
        private long _kichThuocDangMo;
        private DateTime _ngaySuaDangMo;
        private Task<bool>? _taskDangNap;           // lần nạp đang chạy (gộp các lần gọi trùng cùng 1 tệp)
        private string? _pathDangNap;
        private string? _pathNho;                   // tệp nạp thành công gần nhất (để tự nạp lại sau khi giải phóng RAM)
        private int _trangKhoiPhuc;                 // trang đang xem lúc giải phóng RAM
        private System.Windows.Forms.Timer? _timerGiaiPhong;
        /// <summary>
        /// Đặt true khi form này nằm lồng trong trang khác (vd Form3_14_ThiDua_QuanLyQuyetDinh): nạp lỗi thì chỉ báo ngay trên khung xem,
        /// KHÔNG Close() form và KHÔNG mở bằng ứng dụng ngoài (tệp quyết định có đuôi .bak).
        /// </summary>
        private bool _nhungTrongTrang;
        private ToolStripItem? _nutVuaRong, _nutVuaTrang;
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public bool NhungTrongTrang
        {
            get => _nhungTrongTrang;
            set
            {
                _nhungTrongTrang = value;
                // Khung nhúng hẹp: rút ngắn chữ trên nút cho thanh công cụ không bị tràn
                if (_nutVuaRong != null) _nutVuaRong.Text = value ? "↔ Vừa rộng" : "↔  Vừa chiều rộng";
                if (_nutVuaTrang != null) _nutVuaTrang.Text = value ? "▣ Cả trang" : "▣  Vừa trang";
            }
        }
        public Form7_5_CongCu_HuongDanPDF()
        {
            InitializeComponent();
            Module_BoCucThichUng.TuDongThichUng(this);   // cửa sổ lớn hơn màn hình => thu cỡ + cuộn; trang nhúng có bảng => cuộn khi thấp
            SuspendLayout();
            pdfViewer = new PdfViewer
            {
                Dock = DockStyle.Fill,
                ShowToolbar = true,
                ZoomMode = PdfViewerZoomMode.FitBest    // mở ra là "Vừa trang": thấy trọn một trang
            };
            Controls.Add(pdfViewer);
            pdfViewer.LinkClick += PdfViewer_LinkClick;   // tự xử lý liên kết: thư viện gốc gọi Process.Start(chuỗi) => chạy thẳng tệp .exe / đường mạng
            _chanConTro = new ChanConTroKhiKhongCoTaiLieu(pdfViewer);
            // Nhãn "Đang tải..." phủ lên viewer trong lúc PDF nạp ở luồng nền -> form hiện ra NGAY, không khựng
            _lblDangTai = new Label
            {
                Text = "Đang tải tài liệu hướng dẫn, vui lòng đợi trong giây lát...",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = LayFontDangTai(),
                ForeColor = MauChuPhu,
                BackColor = MauNenTrang,
                Visible = false
            };
            Controls.Add(_lblDangTai);
            _lblDangTai.BringToFront();
            TrangTriGiaoDien();
            ResumeLayout(false);
            FormClosed += (s, e) =>
            {
                _timerGiaiPhong?.Stop();
                _timerGiaiPhong?.Dispose();
                _timerGiaiPhong = null;
                DisposePdf();
                _khoiDem?.Dispose();
                _khoiDem = null;
            };
        }
        // ================= GIAO DIỆN =================
        private static readonly Color MauNenTrang = Color.FromArgb(226, 230, 236);   // nền xám nhạt quanh trang PDF
        private static readonly Color MauThanhCongCu = Color.White;
        private static readonly Color MauVien = Color.FromArgb(218, 222, 229);
        private static readonly Color MauNhan = Color.FromArgb(37, 99, 235);           // xanh nhấn (hover/chọn)
        private static readonly Color MauNhanNhat = Color.FromArgb(232, 240, 254);
        private static readonly Color MauNhanDam = Color.FromArgb(207, 222, 252);
        private static readonly Color MauChuChinh = Color.FromArgb(31, 41, 55);
        private static readonly Color MauChuPhu = Color.FromArgb(100, 116, 139);
        private static readonly Color MauNenMucLuc = Color.FromArgb(248, 250, 252);
        private static Font? _fontGiaoDien, _fontTieuDeMucLuc;
        private static Font LayFontGiaoDien()
            => _fontGiaoDien ??= new Font(Module_HeThong.TenFontHeThong, 10F, FontStyle.Regular);
        private static Font LayFontTieuDeMucLuc()
            => _fontTieuDeMucLuc ??= new Font(Module_HeThong.TenFontHeThong, 10.5F, FontStyle.Bold);
        private ToolStripLabel? _lblTrang, _lblZoom;
        private TreeView? _cayMucLuc;
        // ================= MỤC LỤC TỰ VẼ =================
        // Chỉ 2 màu cho gọn mắt: mục mẹ (cấp 0) xanh dương đậm, mục con xám than.
        private static readonly Color MauMucMe = Color.FromArgb(29, 78, 216);
        private static readonly Color MauMucCon = Color.FromArgb(51, 65, 85);
        // Bút/cọ dựng sẵn 1 lần, dùng chung: vẽ mỗi dòng không cấp phát GDI+ mới (đỡ RAM, đỡ giật khi cuộn/sổ mục)
        private static readonly SolidBrush ButNenMucLuc = new(MauNenMucLuc);
        private static readonly SolidBrush ButNenChon = new(Pha(MauNenMucLuc, MauMucMe, 0.13f));
        private static readonly SolidBrush ButNenHover = new(Pha(MauNenMucLuc, MauMucMe, 0.06f));
        private static readonly SolidBrush ButVachChon = new(MauMucMe);
        private static readonly SolidBrush ButChamCon = new(Pha(MauNenMucLuc, MauMucCon, 0.45f));
        private static readonly Pen ButMuiTenMe = TaoButMuiTen(MauMucMe);
        private static readonly Pen ButMuiTenCon = TaoButMuiTen(Pha(MauNenMucLuc, MauMucCon, 0.7f));
        private static Pen TaoButMuiTen(Color c) => new(c, 1.8f)
        {
            StartCap = System.Drawing.Drawing2D.LineCap.Round,
            EndCap = System.Drawing.Drawing2D.LineCap.Round,
            LineJoin = System.Drawing.Drawing2D.LineJoin.Round
        };
        private readonly Point[] _diemMuiTen = new Point[3];
        // Khối bo góc nền chọn/hover: mọi dòng cùng cỡ -> dựng 1 lần, chỉ dựng lại khi đổi chiều rộng mục lục
        private System.Drawing.Drawing2D.GraphicsPath? _khoiDem;
        private Size _coKhoiDem;
        private static Font? _fontMucMe;
        private static Font LayFontMucMe()
            => _fontMucMe ??= new Font(Module_HeThong.TenFontHeThong, 10F, FontStyle.Bold);
        private TreeNode? _nodeHover;
        private static Color Pha(Color a, Color b, float t)
            => Color.FromArgb((int)(a.R + (b.R - a.R) * t), (int)(a.G + (b.G - a.G) * t), (int)(a.B + (b.B - a.B) * t));
        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);
        private const int TVM_SETEXTENDEDSTYLE = 0x1100 + 44;
        private const int TVS_EX_DOUBLEBUFFER = 0x0004;
        private const int TVS_EX_FADEINOUTEXPANDOS = 0x0040;
        /// <summary>
        /// Đệm kép ngay trong control gốc (hết giật khi sổ/thu mục) + tắt hiệu ứng mờ dần của nút sổ.
        /// </summary>
        private static void BatDemKep(TreeView tv)
        {
            if (!tv.IsHandleCreated) return;
            SendMessage(tv.Handle, TVM_SETEXTENDEDSTYLE,
                (IntPtr)(TVS_EX_DOUBLEBUFFER | TVS_EX_FADEINOUTEXPANDOS), (IntPtr)TVS_EX_DOUBLEBUFFER);
        }
        private void GanVeMucLuc(TreeView tv)
        {
            tv.DrawMode = TreeViewDrawMode.OwnerDrawAll;   // tự vẽ cả dòng: không còn nền xanh hệ thống khi chọn/sổ
            tv.Cursor = Cursors.Hand;
            BatDemKep(tv);
            tv.HandleCreated += (s, e) => BatDemKep(tv);
            tv.DrawNode += VeMucLuc;
            tv.MouseMove += (s, e) =>
            {
                var n = tv.GetNodeAt(e.Location);
                if (ReferenceEquals(n, _nodeHover)) return;
                VeLaiDong(tv, _nodeHover);
                _nodeHover = n;
                VeLaiDong(tv, n);
            };
            tv.MouseLeave += (s, e) =>
            {
                var cu = _nodeHover;
                _nodeHover = null;
                VeLaiDong(tv, cu);
            };
            // Đổi tài liệu / thu gọn nút đang hover -> bỏ tham chiếu cũ
            tv.AfterCollapse += (s, e) => _nodeHover = null;
        }
        private static void VeLaiDong(TreeView tv, TreeNode? n)
        {
            if (n == null || n.TreeView != tv) return;
            var b = n.Bounds;
            if (b.Height > 0) tv.Invalidate(new Rectangle(0, b.Y, tv.ClientSize.Width, b.Height));
        }
        private void VeMucLuc(object? sender, DrawTreeNodeEventArgs e)
        {
            if (sender is not TreeView tv || e.Node == null || e.Bounds.Height <= 0 || e.Bounds.Width <= 0) return;
            var node = e.Node;
            var g = e.Graphics;
            var hang = new Rectangle(0, e.Bounds.Y, tv.ClientSize.Width, e.Bounds.Height);
            bool chon = ReferenceEquals(tv.SelectedNode, node);
            bool hover = !chon && ReferenceEquals(_nodeHover, node);
            bool laMe = node.Level == 0;
            g.FillRectangle(ButNenMucLuc, hang);
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            // ---- Nền chọn / hover: khối bo góc dựng sẵn, có vạch xanh bên trái khi chọn ----
            if (chon || hover)
            {
                var co = new Size(hang.Width - 10, hang.Height - 4);
                if (_khoiDem == null || _coKhoiDem != co)
                {
                    _khoiDem?.Dispose();
                    _khoiDem = KhoiBoGoc(new Rectangle(Point.Empty, co), 6);
                    _coKhoiDem = co;
                }
                var tt = g.Save();
                g.TranslateTransform(hang.X + 4, hang.Y + 2);
                g.FillPath(chon ? ButNenChon : ButNenHover, _khoiDem);
                if (chon) g.FillRectangle(ButVachChon, 0, 5, 3, co.Height - 10);
                g.Restore(tt);
            }
            // ---- Mũi tên sổ/thu (nằm đúng ô nút +/- gốc -> bấm vẫn sổ/thu như cũ) hoặc chấm cho mục lá ----
            int cx = node.Bounds.Left - tv.Indent / 2;
            int cy = hang.Y + hang.Height / 2;
            if (node.Nodes.Count > 0)
            {
                var p = _diemMuiTen;
                if (node.IsExpanded)
                { p[0] = new(cx - 4, cy - 2); p[1] = new(cx, cy + 2); p[2] = new(cx + 4, cy - 2); }
                else
                { p[0] = new(cx - 2, cy - 4); p[1] = new(cx + 2, cy); p[2] = new(cx - 2, cy + 4); }
                g.DrawLines(laMe ? ButMuiTenMe : ButMuiTenCon, p);
            }
            else
            {
                int r = laMe ? 3 : 2;
                g.FillEllipse(laMe ? ButVachChon : ButChamCon, cx - r, cy - r, r * 2, r * 2);
            }
            // ---- Chữ: mục mẹ đậm xanh; mục con xám than (đang chọn thì xanh) ----
            Color mauChu = laMe || chon ? MauMucMe : MauMucCon;
            var vungChu = new Rectangle(node.Bounds.Left + 2, hang.Y, Math.Max(0, hang.Right - node.Bounds.Left - 10), hang.Height);
            TextRenderer.DrawText(g, node.Text, laMe ? LayFontMucMe() : tv.Font, vungChu, mauChu,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine |
                TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }
        private static System.Drawing.Drawing2D.GraphicsPath KhoiBoGoc(Rectangle r, int ban)
        {
            int d = ban * 2;
            var p = new System.Drawing.Drawing2D.GraphicsPath();
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }
        private sealed class BangMauThanhCongCu : ProfessionalColorTable
        {
            public override Color ToolStripGradientBegin => MauThanhCongCu;
            public override Color ToolStripGradientMiddle => MauThanhCongCu;
            public override Color ToolStripGradientEnd => MauThanhCongCu;
            public override Color ToolStripBorder => MauVien;
            public override Color ButtonSelectedHighlight => MauNhanNhat;
            public override Color ButtonSelectedGradientBegin => MauNhanNhat;
            public override Color ButtonSelectedGradientMiddle => MauNhanNhat;
            public override Color ButtonSelectedGradientEnd => MauNhanNhat;
            public override Color ButtonSelectedBorder => MauNhan;
            public override Color ButtonPressedGradientBegin => MauNhanDam;
            public override Color ButtonPressedGradientMiddle => MauNhanDam;
            public override Color ButtonPressedGradientEnd => MauNhanDam;
            public override Color ButtonPressedBorder => MauNhan;
            public override Color SeparatorDark => MauVien;
            public override Color SeparatorLight => MauThanhCongCu;
        }
        /// <summary>Chỉnh thanh công cụ, mục lục, nền trang của PdfViewer: gọn, sáng, tiếng Việt.</summary>
        private void TrangTriGiaoDien()
        {
            try
            {
                BackColor = MauNenTrang;
                var r = pdfViewer.Renderer;
                r.BackColor = MauNenTrang;
                // ---- Thanh công cụ ----
                var ts = pdfViewer.Controls.OfType<ToolStrip>().FirstOrDefault();
                if (ts != null)
                {
                    ts.SuspendLayout();
                    ts.GripStyle = ToolStripGripStyle.Hidden;
                    ts.Renderer = new ToolStripProfessionalRenderer(new BangMauThanhCongCu()) { RoundedEdges = false };
                    ts.BackColor = MauThanhCongCu;
                    ts.Font = LayFontGiaoDien();
                    ts.Padding = new Padding(8, 4, 8, 4);
                    ts.ImageScalingSize = new Size(20, 20);
                    ts.ShowItemToolTips = true;
                    // Nút gốc của PdfiumViewer: [Lưu][In] | [Phóng to][Thu nhỏ] -> tooltip tiếng Việt
                    var nutGoc = ts.Items.OfType<ToolStripButton>().ToList();
                    string[] tip = { "Lưu bản sao tài liệu", "In tài liệu", "Phóng to (Ctrl + lăn chuột)", "Thu nhỏ (Ctrl + lăn chuột)" };
                    for (int i = 0; i < nutGoc.Count && i < tip.Length; i++)
                    {
                        nutGoc[i].ToolTipText = tip[i];
                        nutGoc[i].Margin = new Padding(2, 1, 2, 1);
                    }
                    // Nút [Lưu] gốc mở hộp thoại tiếng Anh, tên tệp trống => ẩn đi, thay bằng nút cùng hình: tên đặt sẵn + nhớ thư mục
                    if (nutGoc.Count > 0)
                    {
                        var luuGoc = nutGoc[0];
                        var nutLuu = new ToolStripButton(luuGoc.Image)
                        {
                            DisplayStyle = ToolStripItemDisplayStyle.Image,
                            ToolTipText = tip[0],
                            AccessibleName = tip[0],
                            Margin = new Padding(2, 1, 2, 1)
                        };
                        nutLuu.Click += (s, e) => LuuBanSaoTaiLieu();
                        luuGoc.Visible = false;
                        ts.Items.Insert(ts.Items.IndexOf(luuGoc), nutLuu);
                    }
                    ts.Items.Add(new ToolStripSeparator());
                    ts.Items.Add(_nutVuaRong = TaoNut("↔  Vừa chiều rộng", "Hiển thị trang vừa khít chiều rộng khung",
                        () => DatCheDoVua(PdfViewerZoomMode.FitWidth)));
                    ts.Items.Add(_nutVuaTrang = TaoNut("▣  Vừa trang", "Hiển thị trọn một trang trong khung",
                        () => DatCheDoVua(PdfViewerZoomMode.FitBest)));
                    ts.Items.Add(new ToolStripSeparator());
                    ts.Items.Add(TaoNut("↺", "Xoay trang đang xem sang trái 90° (chỉ khi xem, không sửa tệp)", () => XoayTrang(-90)));
                    ts.Items.Add(TaoNut("↻", "Xoay trang đang xem sang phải 90° (chỉ khi xem, không sửa tệp)", () => XoayTrang(+90)));
                    ts.Items.Add(new ToolStripSeparator());
                    ts.Items.Add(TaoNut("◀", "Trang trước (Page Up)", () => ChuyenTrang(-1)));
                    _lblTrang = new ToolStripLabel("Trang – / –") { ForeColor = MauChuChinh, Margin = new Padding(6, 1, 6, 1) };
                    ts.Items.Add(_lblTrang);
                    ts.Items.Add(TaoNut("▶", "Trang sau (Page Down)", () => ChuyenTrang(+1)));
                    _lblZoom = new ToolStripLabel("100%")
                    {
                        Alignment = ToolStripItemAlignment.Right,
                        ForeColor = MauChuPhu,
                        ToolTipText = "Mức thu phóng hiện tại"
                    };
                    ts.Items.Add(_lblZoom);
                    ts.ResumeLayout(true);
                }
                // ---- Mục lục (bookmark) bên trái ----
                _splitMucLuc ??= TimSplitContainer(pdfViewer);
                if (_splitMucLuc != null)
                {
                    _splitMucLuc.BackColor = MauVien;   // màu đường chia giữa mục lục và trang
                    _splitMucLuc.SplitterWidth = 1;
                    var p1 = _splitMucLuc.Panel1;
                    p1.BackColor = MauNenMucLuc;
                    _splitMucLuc.Panel2.BackColor = MauNenTrang;
                    _cayMucLuc = p1.Controls.OfType<TreeView>().FirstOrDefault();
                    if (_cayMucLuc != null)
                    {
                        var tv = _cayMucLuc;
                        tv.BorderStyle = BorderStyle.None;
                        tv.BackColor = MauNenMucLuc;
                        tv.ForeColor = MauChuChinh;
                        tv.Font = LayFontGiaoDien();
                        tv.ItemHeight = Math.Max(tv.ItemHeight, (int)(LayFontGiaoDien().Height * 1.9));
                        tv.ShowLines = false;
                        tv.FullRowSelect = true;
                        tv.HideSelection = false;
                        tv.HotTracking = false;   // tự vẽ hover, không gạch chân kiểu mặc định
                        tv.Indent = 20;
                        GanVeMucLuc(tv);
                        var tieuDe = new Label
                        {
                            Text = "MỤC LỤC",
                            Dock = DockStyle.Top,
                            Height = 36,
                            Padding = new Padding(12, 0, 0, 0),
                            TextAlign = ContentAlignment.MiddleLeft,
                            Font = LayFontTieuDeMucLuc(),
                            ForeColor = MauNhan,
                            BackColor = MauNenMucLuc
                        };
                        var dem = new Panel { Dock = DockStyle.Fill, Padding = new Padding(6, 0, 0, 6), BackColor = MauNenMucLuc };
                        p1.SuspendLayout();
                        p1.Controls.Remove(tv);
                        dem.Controls.Add(tv);
                        p1.Controls.Add(dem);
                        p1.Controls.Add(tieuDe);
                        dem.BringToFront();   // Fill dock sau cùng -> chiếm phần còn lại dưới tiêu đề
                        p1.ResumeLayout(true);
                    }
                }
                // ---- Cập nhật "Trang x / y" và mức thu phóng ----
                r.Scroll += (s, e) => CapNhatThanhTrangThai();
                r.ZoomChanged += (s, e) => CapNhatThanhTrangThai();
                r.DisplayRectangleChanged += (s, e) => CapNhatThanhTrangThai();
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[TrangTriGiaoDien] " + ex.Message);   // lỗi trang trí không được chặn việc xem PDF
            }
        }
        /// <summary>Tên tài liệu dùng khi "Lưu bản sao" (không kèm ngày giờ, không đuôi). Để trống => tự chọn theo tài liệu đang mở.</summary>
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public string? TenTaiLieuKhiLuu { get; set; }
        private const string TenHuongDanMacDinh = "Hướng dẫn sử dụng Phần mềm Thi đua 2026";
        /// <summary>Tên đặt sẵn: "&lt;tên tài liệu&gt; - Xuất bản dd-MM-yyyy-HH-mm-ss.pdf" (giờ lúc bấm, bỏ ký tự cấm trong tên tệp).</summary>
        private string TaoTenBanSao()
        {
            string ten = TenTaiLieuKhiLuu ?? "";
            if (string.IsNullOrWhiteSpace(ten))
                ten = NhungTrongTrang && !string.IsNullOrEmpty(_pathDangMo)
                    ? Path.GetFileNameWithoutExtension(_pathDangMo)   // quyết định: tên tệp lưu (bỏ đuôi .bak)
                    : TenHuongDanMacDinh;
            ten = string.Concat(ten.Trim().Select(c => Array.IndexOf(Path.GetInvalidFileNameChars(), c) >= 0 ? '_' : c));
            return $"{ten} - Xuất bản {DateTime.Now:dd-MM-yyyy-HH-mm-ss}.pdf";
        }
        private void LuuBanSaoTaiLieu()
        {
            var doc = pdfViewer.Document;
            if (doc == null) return;
            // Form này thường nằm LỒNG trong khung chính (TopLevel=false): chủ hộp thoại phải là cửa sổ cấp cao nhất,
            // nếu không hộp thoại có thể bị khuất sau khung chính trong khi khung chính đã bị khóa => trông như treo.
            IWin32Window chu = TopLevelControl ?? this;
            using var dlg = new SaveFileDialog
            {
                Title = "Lưu bản sao tài liệu",
                Filter = "Tệp PDF (*.pdf)|*.pdf",
                DefaultExt = "pdf",
                AddExtension = true,
                OverwritePrompt = true,
                FileName = TaoTenBanSao(),
                ClientGuid = Module_HeThong.NhoThuMuc_LuuBanSaoPdf
            };
            if (dlg.ShowDialog(chu) != DialogResult.OK) return;
            try
            {
                doc.Save(dlg.FileName);
                // Lưu xong: mở thư mục chứa tệp và chọn sẵn tệp vừa lưu (KHÔNG mở tệp)
                Module_XuatNhapDuLieuThiDua.MoVaChonTepTrongExplorer(dlg.FileName);
            }
            catch (Exception ex)
            {
                Module_HopThoaiXanhLa.HienLoi(chu, "Không lưu được bản sao tài liệu", ex.Message);
            }
        }
        /// <summary>Trang chứa (Form3_14_ThiDua_QuanLyQuyetDinh) thêm nút riêng vào thanh công cụ, sát mép phải (vd. "Mở rộng khung xem").</summary>
        public ToolStripButton? ThemNutThanhCongCu(string chu, string tip, Action bam)
        {
            var ts = pdfViewer.Controls.OfType<ToolStrip>().FirstOrDefault();
            if (ts == null) return null;
            var nut = TaoNut(chu, tip, bam);
            nut.Alignment = ToolStripItemAlignment.Right;
            ts.Items.Add(nut);
            return nut;
        }
        private static ToolStripButton TaoNut(string chu, string tip, Action bam)
        {
            var b = new ToolStripButton(chu)
            {
                DisplayStyle = ToolStripItemDisplayStyle.Text,
                ToolTipText = tip,
                ForeColor = MauChuChinh,
                Margin = new Padding(2, 1, 2, 1),
                Padding = new Padding(4, 0, 4, 0)
            };
            b.Click += (s, e) => bam();
            return b;
        }
        private void DatCheDoVua(PdfViewerZoomMode cheDo)
        {
            try
            {
                if (pdfViewer.Document == null) return;
                int trang = pdfViewer.Renderer.Page;
                pdfViewer.ZoomMode = cheDo;
                pdfViewer.Renderer.Zoom = 1;   // Zoom = 1 nghĩa là đúng bằng chế độ "vừa" đang chọn
                pdfViewer.Renderer.Page = trang;
            }
            catch (Exception ex) { Debug.WriteLine("[DatCheDoVua] " + ex.Message); }
        }
        // Góc xoay đang áp cho từng trang (0/90/180/270). Chỉ đổi cách hiển thị, không ghi lại vào tệp PDF.
        private readonly Dictionary<int, int> _gocXoay = new();
        private void XoayTrang(int buoc)
        {
            try
            {
                var doc = pdfViewer.Document;
                if (doc == null) return;
                int trang = pdfViewer.Renderer.Page;
                _gocXoay.TryGetValue(trang, out int gocCu);
                int goc = ((gocCu + buoc) % 360 + 360) % 360;
                doc.RotatePage(trang, (PdfRotation)(goc / 90));
                // PdfiumViewer lưu sẵn kích thước trang nên xoay 90° sẽ sai khung: ghi tài liệu đã xoay vào bộ nhớ rồi mở lại (tệp gốc không đổi)
                PdfDocument? moi = null;
                try
                {
                    var dem = new MemoryStream();
                    try
                    {
                        doc.Save(dem);
                        dem.Position = 0;
                        moi = PdfDocument.Load(dem);   // từ đây tài liệu mới giữ và tự giải phóng 'dem'
                    }
                    catch { dem.Dispose(); throw; }
                    var cheDo = pdfViewer.ZoomMode;
                    pdfViewer.Document = moi;
                    moi = null;                        // viewer đã nhận => không giải phóng ở finally
                    _gocXoay[trang] = goc;
                    try { doc.Dispose(); } catch { }
                    pdfViewer.ZoomMode = cheDo;
                    pdfViewer.Renderer.Zoom = 1;
                    pdfViewer.Renderer.Page = trang;
                }
                catch
                {
                    // Lỗi giữa chừng: trả góc cũ cho tài liệu đang xem để nút xoay lần sau tính đúng
                    if (ReferenceEquals(pdfViewer.Document, doc)) { try { doc.RotatePage(trang, (PdfRotation)(gocCu / 90)); } catch { } }
                    throw;
                }
                finally { moi?.Dispose(); }
            }
            catch (Exception ex) { Debug.WriteLine("[XoayTrang] " + ex.Message); }
        }
        private void ChuyenTrang(int buoc)
        {
            try
            {
                var doc = pdfViewer.Document;
                if (doc == null) return;
                pdfViewer.Renderer.Page = Math.Clamp(pdfViewer.Renderer.Page + buoc, 0, doc.PageCount - 1);
                pdfViewer.Renderer.Focus();   // để Page Up/Down, lăn chuột tiếp tục tác dụng lên trang
            }
            catch (Exception ex) { Debug.WriteLine("[ChuyenTrang] " + ex.Message); }
        }
        private int _trangHienThi = -2, _zoomHienThi = -1;
        private void CapNhatThanhTrangThai()
        {
            try
            {
                if (IsDisposed || _lblTrang == null || _lblZoom == null) return;
                var doc = pdfViewer.Document;
                int trang = doc == null ? -1 : pdfViewer.Renderer.Page;
                int zoom = (int)Math.Round(pdfViewer.Renderer.Zoom * 100);
                // Scroll bắn liên tục: chỉ đổi chữ khi giá trị đổi, tránh vẽ lại thanh công cụ vô ích
                if (trang != _trangHienThi)
                {
                    _trangHienThi = trang;
                    _lblTrang.Text = doc == null ? "Trang – / –" : $"Trang {trang + 1} / {doc.PageCount}";
                }
                if (zoom != _zoomHienThi)
                {
                    _zoomHienThi = zoom;
                    _lblZoom.Text = $"{zoom}%";
                }
            }
            catch { }
        }
        /// <summary>
        /// Nạp trước thư viện PDFium (DLL ~vài chục MB, lần nạp đầu là chỗ chậm nhất). Gọi từ luồng nền khi rảnh.
        /// An toàn gọi nhiều lần / từ nhiều luồng.
        /// </summary>
        public static bool DamBaoPdfium()
        {
            lock (_khoaPdfium)
            {
                if (_daDangKyPdfium) return true;
                IntPtr daNap = IntPtr.Zero;
                try
                {
                    // Phần mềm chỉ phát hành x64
                    string pdfPath = Path.Combine(Module_DanduongGPS.ThuMucHuongDan, "pdfium-x64.dll");
                    if (!File.Exists(pdfPath))
                    {
                        _loiPdfium = $"Lỗi bộ cài: Không tìm thấy thư viện PDFium:\n\n{pdfPath}\n\n" +
                                     "Vui lòng kiểm tra lại thư mục HuongDanSuDung.";
                        return false;
                    }
                    // Nạp DLL ngay (nặng nhất) rồi mới đăng ký resolver trả về chính handle này
                    daNap = NativeLibrary.Load(pdfPath);
                    if (!PdfiumViewerHopVoiDll(daNap))
                    {
                        NativeLibrary.Free(daNap);
                        _loiPdfium = "Thư viện PdfiumViewer.dll cạnh phần mềm là bản cũ, không dùng được với pdfium-x64.dll hiện tại.\n\n" +
                                     "Vui lòng cài lại phần mềm (hoặc build lại bản Release).";
                        return false;
                    }
                    IntPtr handle = daNap;
                    NativeLibrary.SetDllImportResolver(
                        typeof(PdfDocument).Assembly,
                        (name, assembly, path) =>
                            string.Equals(name, "pdfium.dll", StringComparison.OrdinalIgnoreCase) ? handle : IntPtr.Zero);
                    //_pdfiumHandle = handle;
                    _daDangKyPdfium = true;
                    _loiPdfium = null;
                    return true;
                }
                catch (Exception ex)
                {
                    _loiPdfium = $"Lỗi nạp thư viện PDFium:\n\n{ex.Message}";
                    // Nạp DLL được mà đăng ký resolver lỗi: trả handle lại, không để rò
                    if (daNap != IntPtr.Zero && !_daDangKyPdfium)
                    {
                        try { NativeLibrary.Free(daNap); } catch { }
                    }
                    return false;
                }
            }
        }
        /// <summary>
        /// PdfiumViewer gốc 2.13 gọi FPDF_AddRef/FPDF_Release (chỉ có ở pdfium bản 2018). Bản vá (ThuVien, 14/12/2026) dùng FPDF_InitLibrary
        /// nên chạy với cả DLL cũ lẫn mới. Ghép PdfiumViewer CHƯA vá với pdfium mới thì finalizer PdfLibrary ném EntryPointNotFound
        /// => tiến trình sập. Chặn trước: nhận biết bản vá qua trường _daKhoiTaoThuVien, nhận biết DLL qua hàm xuất FPDF_AddRef.
        /// </summary>
        private static bool PdfiumViewerHopVoiDll(IntPtr dll)
        {
            var kieu = typeof(PdfDocument).Assembly.GetType("PdfiumViewer.NativeMethods");
            bool daVa = kieu?.GetField("_daKhoiTaoThuVien", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic) != null;
            return daVa || NativeLibrary.TryGetExport(dll, "FPDF_AddRef", out _);
        }
        /// <summary>Nạp sẵn PDFium ở nền, im lặng (Form1_5_HeThong_KhungChinh gọi bằng Task.Run sau khi form chính nạp xong).</summary>
        public static void NapTruocThuVien()
        {
            try { DamBaoPdfium(); }
            catch (Exception ex) { Debug.WriteLine("[NapTruocThuVien] " + ex.Message); }
        }
        /// <summary>
        /// Nạp PDF: DLL + parse tài liệu chạy ở luồng nền, UI luôn mượt. Bỏ qua nếu đang mở đúng tệp này (chưa đổi).
        /// Gọi trùng cùng 1 tệp khi đang nạp thì dùng chung 1 lần nạp (không parse 2 lần).
        /// </summary>
        public async Task<bool> LoadPdfAsync(string path)
        {
            if (IsDisposed) return false;
            if (!File.Exists(path))
            {
                if (NhungTrongTrang)
                {
                    // Nhúng trong trang quản lý quyết định: tệp vừa bị xóa/chuyển ở máy khác => báo tại chỗ, không bật hộp thoại chặn
                    _lblDangTai.Text = "Tệp PDF không còn tồn tại (có thể đã bị xóa hoặc chuyển). Hãy bấm Làm mới.";
                    _lblDangTai.Visible = true;
                    _lblDangTai.BringToFront();
                    return false;
                }
                MessageBox.Show("File PDF không tồn tại.", Module_HeThong.TieuDe_Loi, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            string full = Path.GetFullPath(path);
            var fi = new FileInfo(full);
            // Đã mở đúng tệp này và tệp không đổi -> không nạp lại
            if (pdfViewer.Document != null &&
                string.Equals(_pathDangMo, full, StringComparison.OrdinalIgnoreCase) &&
                _kichThuocDangMo == fi.Length && _ngaySuaDangMo == fi.LastWriteTimeUtc)
            {
                _lblDangTai.Visible = false;
                return true;
            }
            // Đang nạp đúng tệp này rồi -> chờ chung kết quả
            if (_taskDangNap != null && string.Equals(_pathDangNap, full, StringComparison.OrdinalIgnoreCase))
            {
                return await _taskDangNap;
            }
            int ver = ++_loadVersion;
            _pathDangNap = full;
            Task<bool> job = NapAsync(full, fi.Length, fi.LastWriteTimeUtc, ver);
            _taskDangNap = job;
            try
            {
                return await job;
            }
            finally
            {
                if (ReferenceEquals(_taskDangNap, job))
                {
                    _taskDangNap = null;
                    _pathDangNap = null;
                }
            }
        }
        private async Task<bool> NapAsync(string full, long kichThuoc, DateTime ngaySuaUtc, int ver)
        {
            if (NhungTrongTrang) _lblDangTai.Text = "Đang mở quyết định, vui lòng đợi trong giây lát...";
            _lblDangTai.Visible = true;
            _lblDangTai.BringToFront();
            PdfDocument? doc = null;
            try
            {
                doc = await Task.Run(() =>
                {
                    if (!DamBaoPdfium())
                        throw new InvalidOperationException(_loiPdfium ?? "Không nạp được thư viện PDFium.");
                    // FileShare.Delete: tệp đang xem vẫn xóa/đổi tên/di chuyển được (không khóa tệp)
                    var luong = new FileStream(full, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete, 65536, FileOptions.RandomAccess);
                    try { return PdfDocument.Load(luong); }
                    catch { luong.Dispose(); throw; }
                });
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Lỗi load PDF: {ex.Message}");
                if (IsDisposed) return false;
                _lblDangTai.Visible = false;
                if (NhungTrongTrang)
                {
                    _lblDangTai.Text = ex is PdfException { Error: PdfError.PasswordProtected }
                        ? "Tệp PDF này có đặt mật khẩu nên không xem trực tiếp được. Hãy nạp bản không đặt mật khẩu."
                        : "Không mở được tệp PDF này (tệp hỏng hoặc thiếu thư viện PDFium).";
                    _lblDangTai.Visible = true;
                    return false;
                }
                if (!string.IsNullOrEmpty(_loiPdfium))
                    MessageBox.Show(_loiPdfium, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
                // Fallback: Mở bằng ứng dụng mặc định hệ thống
                TaTimThayEm_OpenPdfExternally(full);
                Close();
                return false;
            }
            // Form đã đóng / có lần nạp mới hơn trong lúc chờ -> bỏ kết quả này
            if (IsDisposed || ver != _loadVersion)
            {
                doc.Dispose();
                return false;
            }
            var cu = pdfViewer.Document;
            // Gom việc dựng cây mục lục thành 1 lần vẽ (không vẽ lại sau từng nút)
            _cayMucLuc?.BeginUpdate();
            try { pdfViewer.Document = doc; }   // gán tài liệu mới TRƯỚC rồi mới giải phóng tài liệu cũ
            finally { _cayMucLuc?.EndUpdate(); }
            try { cu?.Dispose(); } catch { }
            _daChinhMucLuc = false;
            _gocXoay.Clear();
            BeginInvoke(new Action(ChinhHienThiBanDau));   // chờ viewer dựng xong mục lục rồi mới chỉnh
            // Nạp lại sau khi giải phóng RAM -> trả về đúng trang đang xem (chỉ khi cùng tệp)
            if (_trangKhoiPhuc > 0 && string.Equals(_pathNho, full, StringComparison.OrdinalIgnoreCase))
            {
                try { pdfViewer.Renderer.Page = _trangKhoiPhuc; } catch { }
            }
            _trangKhoiPhuc = 0;
            _pathDangMo = full;
            _pathNho = full;
            _kichThuocDangMo = kichThuoc;
            _ngaySuaDangMo = ngaySuaUtc;
            _lblDangTai.Visible = false;
            CapNhatThanhTrangThai();
            return true;
        }
        /// <summary>
        /// Liên kết trong PDF (tệp quyết định do người dùng nạp có thể từ nguồn ngoài): chuyển trang trong tài liệu thì để thư viện làm;
        /// liên kết ra ngoài chỉ nhận http/https/mailto, hỏi trước khi mở bằng trình duyệt/ứng dụng mặc định. Mọi kiểu khác (file:, \\máy\chia sẻ, .exe...) bị chặn.
        /// </summary>
        private void PdfViewer_LinkClick(object sender, LinkClickEventArgs e)
        {
            string? chuoi = e.Link?.Uri;
            if (string.IsNullOrWhiteSpace(chuoi)) return;   // liên kết nội bộ (TargetPage): thư viện tự chuyển trang
            e.Handled = true;                                 // không bao giờ để thư viện tự gọi Process.Start
            if (!Uri.TryCreate(chuoi.Trim(), UriKind.Absolute, out Uri? dich) ||
                (dich.Scheme != Uri.UriSchemeHttp && dich.Scheme != Uri.UriSchemeHttps && dich.Scheme != Uri.UriSchemeMailto))
            {
                Module_HopThoaiXanhLa.Hien(this, "Mở liên kết", "Đã chặn liên kết", "Liên kết không phải địa chỉ web",
                    "Liên kết trong tài liệu không phải địa chỉ web (http, https, mailto) nên đã bị chặn để bảo vệ máy tính.\n\n" + RutGon(chuoi), lamNoi: true);
                return;
            }
            if (!Module_HopThoaiXanhLa.HoiDongY(this, "Mở liên kết", "Mở liên kết ngoài?", "Tài liệu muốn mở một địa chỉ bên ngoài",
                    RutGon(dich.AbsoluteUri) + "\n\nChỉ mở nếu bạn tin nguồn của tài liệu này.", chuDongY: "Mở liên kết", chuHuy: "Không mở"))
                return;
            try { Process.Start(new ProcessStartInfo(dich.AbsoluteUri) { UseShellExecute = true }); }
            catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or InvalidOperationException)
            {
                Module_HopThoaiXanhLa.HienLoi(this, "Không mở được liên kết", ex.Message);
            }
        }
        private static string RutGon(string s) => s.Length > 300 ? s[..300] + "..." : s;
        private void TaTimThayEm_OpenPdfExternally(string path)
        {
            try
            {
                Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không thể mở file: {ex.Message}", "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        // ================= GIẢI PHÓNG RAM KHI ẨN LÂU =================
        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
            if (IsDisposed || pdfViewer == null) return;
            if (Visible)
            {
                _timerGiaiPhong?.Stop();
                // Mỗi lần hiện lại đều về "Vừa trang" (và chỉnh độ rộng mục lục nếu chưa chỉnh)
                if (pdfViewer.Document != null)
                    BeginInvoke(new Action(ChinhHienThiBanDau));
                // Hiện lại sau khi đã giải phóng RAM mà chưa ai gọi nạp -> tự nạp lại tệp cũ
                if (pdfViewer.Document == null && _taskDangNap == null
                    && _pathNho != null && File.Exists(_pathNho))
                {
                    _ = LoadPdfAsync(_pathNho);
                }
            }
            else if (TuGiaiPhongSauPhut > 0 && pdfViewer.Document != null)
            {
                _timerGiaiPhong ??= TaoTimerGiaiPhong();
                _timerGiaiPhong.Stop();
                _timerGiaiPhong.Start();
            }
        }
        private System.Windows.Forms.Timer TaoTimerGiaiPhong()
        {
            var t = new System.Windows.Forms.Timer { Interval = TuGiaiPhongSauPhut * 60_000 };
            t.Tick += (s, e) =>
            {
                t.Stop();
                if (!IsDisposed && !Visible && pdfViewer.Document != null)
                {
                    try { _trangKhoiPhuc = pdfViewer.Renderer.Page; } catch { _trangKhoiPhuc = 0; }
                    GiaiPhongTaiLieu(giuDuongDan: true);
                }
            };
            return t;
        }
        // ====== Độ rộng panel Mục lục (bookmark) bên trái ======
        private const double TyLeMucLuc = 0.33;   // 0.33 = 33% chiều rộng form. Muốn rộng hơn thì tăng (vd 0.40)
        private SplitContainer? _splitMucLuc;
        private bool _daChinhMucLuc = false;
        private static SplitContainer? TimSplitContainer(Control goc)
        {
            foreach (Control c in goc.Controls)
            {
                if (c is SplitContainer sc) return sc;
                var con = TimSplitContainer(c);
                if (con != null) return con;
            }
            return null;
        }
        /// <summary>Chỉnh mục lục trước (đổi bề rộng khung trang) rồi mới đưa trang về "Vừa trang".</summary>
        private void ChinhHienThiBanDau()
        {
            if (IsDisposed) return;
            if (!_daChinhMucLuc) DatDoRongMucLuc();
            DatCheDoVua(NhungTrongTrang ? PdfViewerZoomMode.FitWidth : PdfViewerZoomMode.FitBest);
        }
        private void DatDoRongMucLuc()
        {
            try
            {
                if (IsDisposed || pdfViewer == null) return;
                _splitMucLuc ??= TimSplitContainer(pdfViewer);
                var sc = _splitMucLuc;
                if (sc == null || sc.Panel1Collapsed || sc.Width <= 0) return;
                int mong = (int)(sc.Width * TyLeMucLuc);
                int toiDa = sc.Width - sc.Panel2MinSize - sc.SplitterWidth;
                int d = Math.Max(sc.Panel1MinSize, Math.Min(mong, toiDa));
                if (d > 0 && sc.SplitterDistance != d)
                    sc.SplitterDistance = d;
                _daChinhMucLuc = true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[DatDoRongMucLuc] " + ex.Message);
            }
        }
        private void GiaiPhongTaiLieu(bool giuDuongDan)
        {
            _loadVersion++;   // hủy lần nạp nền đang chờ (nếu có)
            _pathDangMo = null;
            if (!giuDuongDan)
            {
                _pathNho = null;
                _trangKhoiPhuc = 0;
            }
            try
            {
                if (!_lblDangTai.IsDisposed) _lblDangTai.Visible = false;
                if (pdfViewer?.Document != null)
                {
                    var doc = pdfViewer.Document;
                    pdfViewer.Document = null;
                    _gocXoay.Clear();
                    doc.Dispose();
                }
                CapNhatThanhTrangThai();
            }
            catch { }
        }
        /// <summary>Đóng hẳn tài liệu và quên đường dẫn (dùng khi đóng form).</summary>
        public void DisposePdf() => GiaiPhongTaiLieu(giuDuongDan: false);
    }
}