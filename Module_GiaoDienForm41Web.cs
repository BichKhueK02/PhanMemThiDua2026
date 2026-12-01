using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Reflection;
using Color = System.Drawing.Color;
using Font = System.Drawing.Font;
namespace PhanMemThiDua2026
{
    // =====================================================================================
    //  GIAO DIỆN "KIỂU TRANG WEB" CHO Form41_TyLeBCHD (Tỷ lệ % Ban chỉ huy) — CHỈ TRÌNH BÀY, KHÔNG CÓ LOGIC NGHIỆP VỤ
    //  Cùng ngôn ngữ thiết kế với Form4 / Form10: nền trang xám nhạt, thẻ trắng bo góc có tiêu đề,
    //  bảng nhập có khung bo tròn liền mạch + dải tiêu đề tím nhạt, nút theme tím, ô nhập bo góc viền tím khi đang gõ.
    //
    //  - Lớp static độc lập, không tạo .resx, KHÔNG cần sửa .csproj, KHÔNG sửa Designer.
    //  - Dùng lại TheBoGocF4 (thẻ bo góc) của Module_GiaoDienForm4Web.cs, chỉ dùng các thuộc tính
    //    Name / Dock / Margin / TieuDe / Padding giống hệt Module_GiaoDienForm10Web.
    //  - Tìm control theo Name (không phụ thuộc private) => không đổi tên/kiểu/sự kiện của control nào.
    //  - Mọi bước bọc try/catch: lỗi trình bày không bao giờ làm form không mở được.
    //
    //  Dùng trong Form41_TyLeBCHD:
    //     constructor, ngay SAU InitializeComponent():   Module_GiaoDienForm41Web.ApDung(this);
    //     TextBox_Enter / TextBox_Leave:                  Module_GiaoDienForm41Web.VienFocus(tb, true / false);
    // =====================================================================================
    internal static class Module_GiaoDienForm41Web
    {
        // ---------- Bảng màu / font: lấy đúng giá trị của Form4 / Form10 ----------
        private static readonly Color MauNen = Color.FromArgb(244, 246, 250);
        private static readonly Color MauChuNhan = Color.FromArgb(71, 85, 105);
        private static readonly Color MauChuDam = Color.FromArgb(30, 41, 59);
        private static readonly Color MauVienO = Color.FromArgb(203, 213, 225);
        private static readonly Color MauVienChon = Color.FromArgb(139, 92, 246);
        private static readonly Color MauTieuDeBang = Color.FromArgb(238, 232, 255);
        private static readonly Color MauChuTieuDeBang = Color.FromArgb(75, 20, 130);
        private static readonly Color MauVienBang = Color.FromArgb(221, 214, 254);
        private static readonly Color MauKeDong = Color.FromArgb(235, 238, 243);
        private static readonly Font FontNhan = new Font(Module_HeThong.TenFontHeThong, 9F, FontStyle.Regular, GraphicsUnit.Point);
        private static readonly Font FontNhanBang = new Font(Module_HeThong.TenFontHeThongDam, 9.5F, FontStyle.Regular, GraphicsUnit.Point);
        private static readonly Font FontO = new Font(Module_HeThong.TenFontHeThongDam, 10F, FontStyle.Regular, GraphicsUnit.Point);
        private static readonly Font FontNut = new Font(Module_HeThong.TenFontHeThongDam, 9F, FontStyle.Regular, GraphicsUnit.Point);
        private const int BanKinhBang = 10;        // bán kính góc bo của khung bảng nhập
        private const int CaoDauBang = 44;         // chiều cao hàng tiêu đề của bảng nhập
        private const int CaoChanTrang = 56;       // hàng chứa thông báo + nút Lưu
        private const int CaoTrangThai = 34;       // thanh trạng thái
        // (Nền, Hover, Nhấn, Viền, Chữ) — theme tím của Form4: nút chính (tím đậm một nấc)
        private static readonly (Color Nen, Color Hover, Color Down, Color Vien, Color Chu) NutTimDam =
            (Color.FromArgb(221, 214, 254), Color.FromArgb(196, 181, 253), Color.FromArgb(167, 139, 250), Color.FromArgb(167, 139, 250), Color.FromArgb(91, 33, 182));
        // ===================== ĐIỂM VÀO =====================
        private static void An(Action viec, string ten)
        {
            try { viec(); }
            catch (Exception ex) { Debug.WriteLine($"[Module_GiaoDienForm41Web.{ten}] {ex.Message}"); }
        }
        private static T? Tim<T>(Control goc, string ten) where T : Control
            => goc.Controls.Find(ten, true).OfType<T>().FirstOrDefault();
        // ===================== BỐ CỤC TỔNG =====================
        // Bản gốc: GroupBox (đỏ, in nghiêng) > tableLayoutPanel1 (3 hàng chia theo %) > [bảng nhập | hàng nút | thanh trạng thái].
        // Mới: bảng nhập nằm trong 1 thẻ trắng bo góc (tiêu đề lấy từ chữ của GroupBox); hàng nút + thanh trạng thái nằm dưới thẻ,
        // chiều cao cố định (không còn co giãn theo %). Các control gốc được GIỮ NGUYÊN, chỉ đổi chỗ chứa.
        private static void DinhBoCuc(Form f)
        {
            var gb = Tim<GroupBox>(f, "groupBox_TyLeTheoQuyDinh");
            var t1 = Tim<TableLayoutPanel>(f, "tableLayoutPanel1");
            var luoi = Tim<TableLayoutPanel>(f, "tableLayoutPanel12");
            if (gb == null || t1 == null || luoi == null) return;
            var the = new TheBoGocF4
            {
                Name = "the_tableLayoutPanel12",
                Dock = DockStyle.Fill,
                Margin = new Padding(0),
                TieuDe = gb.Text,
                Padding = new Padding(12, 36, 12, 10)      // 36 = vùng tiêu đề thẻ
            };
            t1.SuspendLayout();
            the.SuspendLayout();
            try
            {
                luoi.Dock = DockStyle.Fill;
                luoi.Margin = new Padding(0);
                the.Controls.Add(luoi);                    // luoi rời khỏi ô (0,0) của t1
                t1.Controls.Add(the, 0, 0);                // thẻ vào đúng ô đó
                t1.BackColor = MauNen;
                t1.Margin = new Padding(0);
                t1.Padding = new Padding(12, 10, 12, 4);
                t1.Dock = DockStyle.Fill;
                t1.RowStyles.Clear();
                t1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
                t1.RowStyles.Add(new RowStyle(SizeType.Absolute, CaoChanTrang));
                t1.RowStyles.Add(new RowStyle(SizeType.Absolute, CaoTrangThai));
                // Đưa bảng bố cục ra khỏi GroupBox rồi bỏ GroupBox rỗng (code của form không dùng field groupBox_TyLeTheoQuyDinh)
                gb.Controls.Remove(t1);
                f.Controls.Add(t1);
                f.Controls.Remove(gb);
                gb.Dispose();
            }
            finally
            {
                the.ResumeLayout(false);
                t1.ResumeLayout(true);
            }
        }
        // ===================== BẢNG NHẬP TỶ LỆ =====================
        // Trong Module_GiaoDienForm41Web.cs
        public static void ApDung(Form f)
        {
            f.SuspendLayout();
            try
            {
                f.BackColor = MauNen;
                An(() => DinhBoCuc(f), "BoCuc");
                An(() => DinhBangNhap(f), "BangNhap");
                An(() => DinhChanTrang(f), "ChanTrang");
                An(() => DinhThanhTrangThai(f), "TrangThai");
                // Tăng chiều rộng form từ 798 lên 838 để cột "Không phân loại" hiển thị thoải mái
                An(() => f.ClientSize = new Size(838, 352), "KichThuoc");
            }
            finally
            {
                f.ResumeLayout(true);
            }
        }
        private static void DinhBangNhap(Form f)
        {
            var luoi = Tim<TableLayoutPanel>(f, "tableLayoutPanel12");
            if (luoi == null) return;
            BatDoubleBuffer(luoi);
            luoi.BackColor = Color.White;
            luoi.CellBorderStyle = TableLayoutPanelCellBorderStyle.None;
            // Hàng 0 = tiêu đề cột (cao cố định); các hàng còn lại chia đều
            luoi.RowStyles.Clear();
            luoi.RowStyles.Add(new RowStyle(SizeType.Absolute, CaoDauBang));
            for (int i = 1; i < luoi.RowCount; i++)
                luoi.RowStyles.Add(new RowStyle(SizeType.Percent, 100F / (luoi.RowCount - 1)));
            // ĐIỀU CHỈNH TỶ LỆ CỘT CHO FORM 41: Dành không gian rộng hơn cho cột cuối cùng
            luoi.ColumnStyles.Clear();
            luoi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 21.0F)); // Cột nhãn tập thể
            luoi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 13.5F)); // Loại 1
            luoi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 13.5F)); // Loại 2
            luoi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 13.5F)); // Loại 3
            luoi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 13.5F)); // Loại 4
            luoi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25.0F)); // Không phân loại (Mở rộng tối đa tránh bị cắt chữ)
            foreach (Control c in luoi.Controls)
            {
                int hang = luoi.GetRow(c);
                int cot = luoi.GetColumn(c);
                switch (c)
                {
                    case Label lb:
                        lb.AutoSize = true;
                        lb.Font = FontNhanBang;
                        lb.BackColor = hang == 0 ? MauTieuDeBang : Color.White;
                        lb.ForeColor = hang == 0 ? MauChuTieuDeBang : MauChuDam;
                        lb.Anchor = cot == 0 ? AnchorStyles.Left : AnchorStyles.None;
                        lb.Margin = cot == 0 ? new Padding(16, 0, 3, 0) : new Padding(3);
                        break;
                    case Krypton.Toolkit.KryptonTextBox tb:
                        tb.Anchor = AnchorStyles.None;
                        tb.Width = 84;
                        tb.Margin = new Padding(3);
                        tb.StateCommon.Back.Color1 = Color.White;
                        KieuOKrypton(tb.StateCommon.Border, tb.StateActive.Border);
                        tb.StateCommon.Content.Font = FontO;
                        tb.StateCommon.Content.Color1 = MauChuDam;
                        break;
                }
            }
            luoi.CellPaint += VeBangNhap;
            luoi.Invalidate();
        }
        // Vẽ dải tiêu đề tím nhạt (bo 2 góc trên), đường kẻ giữa các dòng và khung bo tròn liền mạch quanh bảng.
        // Nền bảng và nền thẻ cùng màu trắng nên 4 góc vuông của bảng không lộ ra ngoài khung bo.
        private static void VeBangNhap(object? sender, TableLayoutCellPaintEventArgs e)
        {
            if (sender is not TableLayoutPanel t) return;
            var g = e.Graphics;
            Rectangle r = e.CellBounds;
            int cuoiCot = t.ColumnCount - 1;
            int cuoiHang = t.RowCount - 1;
            if (e.Row == 0)
            {
                var cu = g.SmoothingMode;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using var duong = HinhDauBang(r, e.Column == 0, e.Column == cuoiCot, BanKinhBang);
                using var nen = new SolidBrush(MauTieuDeBang);
                g.FillPath(nen, duong);
                g.SmoothingMode = cu;
            }
            else if (e.Row < cuoiHang)
            {
                using var ke = new Pen(MauKeDong);
                g.DrawLine(ke, r.Left, r.Bottom - 1, r.Right, r.Bottom - 1);
            }
            // Khung ngoài: vẽ lại sau MỖI ô để chắc chắn nằm trên cùng, không phụ thuộc thứ tự vẽ ô của TableLayoutPanel
            var sm = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var khung = BoGoc(new Rectangle(0, 0, t.ClientSize.Width - 1, t.ClientSize.Height - 1), BanKinhBang))
            using (var but = new Pen(MauVienBang))
                g.DrawPath(but, khung);
            g.SmoothingMode = sm;
        }
        private static GraphicsPath BoGoc(Rectangle r, int bk)
        {
            var p = new GraphicsPath();
            int d = Math.Max(1, bk * 2);
            p.AddArc(r.Left, r.Top, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Top, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.Left, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }
        // Dải tiêu đề: bo góc trên-trái nếu là ô đầu, trên-phải nếu là ô cuối; các ô giữa vuông
        private static GraphicsPath HinhDauBang(Rectangle r, bool boTrai, bool boPhai, int bk)
        {
            var p = new GraphicsPath();
            int d = bk * 2;
            if (boTrai) p.AddArc(r.Left, r.Top, d, d, 180, 90);
            else p.AddLine(r.Left, r.Top, r.Left + 1, r.Top);
            if (boPhai) p.AddArc(r.Right - d, r.Top, d, d, 270, 90);
            else p.AddLine(r.Right - 1, r.Top, r.Right, r.Top);
            p.AddLine(r.Right, r.Bottom, r.Left, r.Bottom);
            p.CloseFigure();
            return p;
        }
        private static void BatDoubleBuffer(Control c)
        {
            try
            {
                typeof(Control).GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic)?.SetValue(c, true);
            }
            catch { /* không quan trọng: chỉ để bớt nháy khi vẽ lại */ }
        }
        // ===================== HÀNG NÚT: THÔNG BÁO + LƯU =====================
        private static void DinhChanTrang(Form f)
        {
            var t2 = Tim<TableLayoutPanel>(f, "tableLayoutPanel2");
            if (t2 != null)
            {
                t2.BackColor = MauNen;
                t2.Margin = new Padding(0);
                t2.ColumnStyles.Clear();
                t2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
                t2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 200F));
            }
            var nut = Tim<Krypton.Toolkit.KryptonButton>(f, "kryptonButton_LuuTyLeBCHE09");
            if (nut != null)
            {
                KieuNut(nut, NutTimDam);
                nut.Anchor = AnchorStyles.Right;
                nut.Size = new Size(184, 34);
                nut.Margin = new Padding(0, 0, 4, 0);
            }
            // Dòng thông báo (chữ + màu do logic của form điền)
            var tb = Tim<Label>(f, "label1_ThongBao");
            if (tb != null)
            {
                tb.Font = FontNhan;
                tb.BackColor = MauNen;
                tb.ForeColor = MauChuNhan;
                tb.Anchor = AnchorStyles.Left;
                tb.Margin = new Padding(6, 0, 6, 0);
                tb.MaximumSize = new Size(560, 0);
            }
        }
        // ===================== THANH TRẠNG THÁI =====================
        private static void DinhThanhTrangThai(Form f)
        {
            var ss = Tim<StatusStrip>(f, "statusStrip1");
            if (ss == null) return;
            ss.BackColor = Color.White;
            ss.ForeColor = MauChuNhan;
            ss.SizingGrip = false;
            ss.Padding = new Padding(10, 0, 10, 0);
            foreach (var ten in new[] { "toolStripStatusLabel1", "toolStripStatusLabel2" })
            {
                var it = ss.Items.Find(ten, false).FirstOrDefault();
                if (it == null) continue;
                it.Font = FontNhan;
                it.ForeColor = MauChuNhan;
            }
        }
        // ===================== ĐƠN VỊ CHỈ HUY + CÁCH TÍNH (control dựng bằng mã) =====================
        private const int CaoTheDonVi = 124;       // thẻ chọn đơn vị + cách tính (gồm 8px khe dưới)
        private const string TieuDeSoLuong = "Tùy chỉnh số lượng Ban chỉ huy đạt từng loại";

        /// <summary>Các control của phần Ban chỉ huy; nạp / lưu / kiểm tra do Form41 làm (đơn vị chọn ở Form20).</summary>
        internal sealed class PhanChiHuy
        {
            public Label LblDonVi = null!;
            public Label LblQuanSo = null!;
            public RadioButton RdoTyLe = null!, RdoSoLuong = null!;
            public readonly Krypton.Toolkit.KryptonTextBox[] TxtSo = new Krypton.Toolkit.KryptonTextBox[3];   // Loại 1, 2, 3
            public Label LblTong = null!;
            internal Control BangTyLe = null!, BangSoLuong = null!;
            internal TheBoGocF4? TheNoiDung;
            internal string TieuDeTyLe = "";
            /// <summary>Chỉ hiện đúng một trong hai bảng nhập.</summary>
            public void HienCachTinh(bool soLuong)
            {
                BangSoLuong.Visible = soLuong;
                BangTyLe.Visible = !soLuong;
                if (TheNoiDung != null) TheNoiDung.TieuDe = soLuong ? TieuDeSoLuong : TieuDeTyLe;
            }
        }

        /// <summary>Gọi SAU ApDung(f): thêm thẻ "đơn vị + cách tính" lên trên và bảng nhập số lượng cạnh bảng tỷ lệ.</summary>
        public static PhanChiHuy ThemPhanChiHuy(Form f)
        {
            var t1 = Tim<TableLayoutPanel>(f, "tableLayoutPanel1") ?? throw new InvalidOperationException("Form41 thiếu tableLayoutPanel1.");
            var luoi = Tim<TableLayoutPanel>(f, "tableLayoutPanel12") ?? throw new InvalidOperationException("Form41 thiếu tableLayoutPanel12.");
            float k = f.DeviceDpi / 96f;
            int S(int v) => (int)Math.Round(v * k);
            var p = new PhanChiHuy { BangTyLe = luoi, TheNoiDung = luoi.Parent as TheBoGocF4 };
            p.TieuDeTyLe = p.TheNoiDung?.TieuDe ?? "";

            Label Nhan(string chu, Font? font = null) => new()
            {
                Text = chu, AutoSize = true, Anchor = AnchorStyles.Left, Font = font ?? FontNhanBang,
                ForeColor = MauChuDam, BackColor = Color.White, Margin = new Padding(S(4), 0, S(6), 0)
            };

            // ---- Thẻ trên: đơn vị + cách tính ----
            var the = new TheBoGocF4
            {
                Name = "the_DonViChiHuy",
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 0, S(8)),
                TieuDe = "Đơn vị Ban chỉ huy và cách tính chỉ tiêu",
                Padding = new Padding(S(12), S(34), S(12), S(6))
            };
            var tren = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 2, BackColor = Color.White, Margin = new Padding(0) };
            tren.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, S(160)));
            tren.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, S(190)));
            tren.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tren.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tren.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));

            p.LblDonVi = Nhan("");
            p.LblDonVi.Name = "label_DonViChiHuy";
            p.LblDonVi.ForeColor = MauChuTieuDeBang;
            p.LblDonVi.UseMnemonic = false;   // tên đơn vị hiện nguyên văn (kể cả dấu &)
            p.LblDonVi.AutoSize = false;
            p.LblDonVi.AutoEllipsis = true;
            p.LblDonVi.TextAlign = ContentAlignment.MiddleLeft;
            p.LblDonVi.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            p.LblDonVi.Height = S(24);
            p.LblQuanSo = Nhan("", FontNhan);

            var chon = new FlowLayoutPanel { AutoSize = true, WrapContents = false, Anchor = AnchorStyles.Left, BackColor = Color.White, Margin = new Padding(0) };
            RadioButton Radio(string ten, string chu) => new()
            {
                Name = ten, Text = chu, AutoSize = true, Font = FontNhan, ForeColor = MauChuDam, BackColor = Color.White,
                Cursor = Cursors.Hand, Margin = new Padding(S(4), 0, S(24), 0)
            };
            p.RdoTyLe = Radio("radioButton_TheoTyLe", "Theo tỷ lệ % quy định");
            p.RdoSoLuong = Radio("radioButton_TuyChinhSoLuong", "Tùy chỉnh số lượng");
            chon.Controls.Add(p.RdoTyLe);
            chon.Controls.Add(p.RdoSoLuong);

            tren.Controls.Add(Nhan("Đơn vị Ban chỉ huy"), 0, 0);
            tren.Controls.Add(p.LblDonVi, 1, 0);
            tren.Controls.Add(p.LblQuanSo, 2, 0);
            tren.Controls.Add(Nhan("Cách tính chỉ tiêu"), 0, 1);
            tren.Controls.Add(chon, 1, 1);
            tren.SetColumnSpan(chon, 2);
            the.Controls.Add(tren);

            // ---- Bảng nhập số lượng (nằm cùng chỗ với bảng tỷ lệ) ----
            var so = new TableLayoutPanel
            {
                Name = "tableLayoutPanel_SoLuong", Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 4,
                BackColor = Color.White, Margin = new Padding(0), Visible = false
            };
            so.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, S(160)));
            so.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, S(110)));
            so.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            for (int i = 0; i < 4; i++) so.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            for (int i = 0; i < 3; i++)
            {
                var o = new Krypton.Toolkit.KryptonTextBox
                {
                    Name = $"textBox_SoLoai{i + 1}", Width = S(90), MaxLength = 4, Anchor = AnchorStyles.Left,
                    TextAlign = HorizontalAlignment.Center, Margin = new Padding(S(3), 0, S(3), 0), TabIndex = i
                };
                o.StateCommon.Back.Color1 = Color.White;
                KieuOKrypton(o.StateCommon.Border, o.StateActive.Border);
                o.StateCommon.Content.Font = FontO;
                o.StateCommon.Content.Color1 = MauChuDam;
                p.TxtSo[i] = o;
                so.Controls.Add(Nhan($"Loại {i + 1}"), 0, i);
                so.Controls.Add(o, 1, i);
                so.Controls.Add(Nhan("đồng chí", FontNhan), 2, i);
            }
            p.LblTong = Nhan("", FontNhan);
            so.Controls.Add(p.LblTong, 0, 3);
            so.SetColumnSpan(p.LblTong, 3);
            p.BangSoLuong = so;
            if (p.TheNoiDung != null) p.TheNoiDung.Controls.Add(so);
            else t1.Controls.Add(so, 0, t1.GetRow(luoi));   // phòng khi thẻ bọc bảng không dựng được

            // ---- Chèn thẻ trên vào hàng đầu của bố cục ----
            t1.SuspendLayout();
            var cacCon = t1.Controls.Cast<Control>().OrderByDescending(c => t1.GetRow(c)).ToList();
            t1.RowCount += 1;
            t1.RowStyles.Insert(0, new RowStyle(SizeType.Absolute, S(CaoTheDonVi)));
            foreach (var c in cacCon) t1.SetRow(c, t1.GetRow(c) + 1);
            t1.Controls.Add(the, 0, 0);
            t1.ResumeLayout(true);
            f.ClientSize = new Size(f.ClientSize.Width, f.ClientSize.Height + S(CaoTheDonVi));
            return p;
        }

        // ===================== Ô NHẬP: VIỀN KHI ĐANG GÕ =====================
        /// <summary>
        /// Viền ô nhập khi vào / rời ô. Gọi từ TextBox_Enter / TextBox_Leave của Form41 để màu viền đồng bộ theme tím
        /// (bản gốc tô xanh dương và đổi góc bo 8 -> 4 nên bị "nhảy" hình).
        /// </summary>
        public static void VienFocus(Krypton.Toolkit.KryptonTextBox tb, bool dangNhap)
        {
            var v = tb.StateCommon.Border;
            v.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.All;
            v.Rounding = 8F;
            v.Width = dangNhap ? 2 : 1;
            Color mau = dangNhap ? MauVienChon : MauVienO;
            v.Color1 = mau;
            v.Color2 = mau;
        }
        // Ô nhập Krypton: nền trắng, viền xám bo góc 8, khi đang gõ viền chuyển tím
        private static void KieuOKrypton(Krypton.Toolkit.PaletteBorder vien, Krypton.Toolkit.PaletteBorder vienActive)
        {
            vien.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.All;
            vien.Color1 = MauVienO; vien.Color2 = MauVienO;
            vien.Rounding = 8F;
            vien.Width = 1;
            vienActive.Color1 = MauVienChon; vienActive.Color2 = MauVienChon;
        }
        private static void KieuNut(Krypton.Toolkit.KryptonButton b, (Color Nen, Color Hover, Color Down, Color Vien, Color Chu) m)
        {
            b.StateCommon.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            b.StateCommon.Border.Rounding = 8F;
            b.StateCommon.Border.Width = 1;
            b.StateCommon.Content.ShortText.Font = FontNut;
            b.StateCommon.Content.ShortText.Color1 = m.Chu;
            b.StateNormal.Back.Color1 = m.Nen; b.StateNormal.Back.Color2 = m.Nen;
            b.StateNormal.Border.Color1 = m.Vien; b.StateNormal.Border.Color2 = m.Vien;
            b.StateNormal.Content.ShortText.Color1 = m.Chu;
            b.StateTracking.Back.Color1 = m.Hover; b.StateTracking.Back.Color2 = m.Hover;
            b.StateTracking.Border.Color1 = m.Vien; b.StateTracking.Border.Color2 = m.Vien;
            b.StateTracking.Border.Rounding = 8F;
            b.StateTracking.Content.ShortText.Color1 = m.Chu;
            b.StatePressed.Back.Color1 = m.Down; b.StatePressed.Back.Color2 = m.Down;
            b.StatePressed.Border.Color1 = m.Vien; b.StatePressed.Border.Color2 = m.Vien;
            b.StatePressed.Content.ShortText.Color1 = m.Chu;
            // Nút đang giữ focus / nút mặc định: ép giống trạng thái thường để không bị chữ trắng trên nền trắng (cách Form4 đã làm)
            foreach (var ov in new[] { b.OverrideFocus, b.OverrideDefault })
            {
                ov.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
                ov.Back.Color1 = m.Nen; ov.Back.Color2 = m.Nen;
                ov.Border.Color1 = m.Vien; ov.Border.Color2 = m.Vien;
                ov.Content.ShortText.Color1 = m.Chu;
            }
            // Nút bị khóa (lúc đang lưu: chữ "Đang lưu..."): tím rất nhạt, chữ tím nhạt vẫn đọc được
            b.StateDisabled.Back.Color1 = Color.FromArgb(245, 243, 255); b.StateDisabled.Back.Color2 = Color.FromArgb(245, 243, 255);
            b.StateDisabled.Border.Color1 = Color.FromArgb(221, 214, 254); b.StateDisabled.Border.Color2 = Color.FromArgb(221, 214, 254);
            b.StateDisabled.Content.ShortText.Color1 = Color.FromArgb(167, 139, 250);
            b.Cursor = Cursors.Hand;
        }
    }
}