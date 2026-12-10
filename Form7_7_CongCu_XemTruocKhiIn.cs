//TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026
using System.Drawing.Printing;
namespace PhanMemThiDua2026
{
    /// <summary>
    /// Xem trước khi in một hoặc nhiều trang tính dựng trong RAM (không tạo tệp). Mở từ ô "Xem tệp" ở Trang chủ;
    /// mục "Tất cả tài liệu" xếp mọi tài liệu nối tiếp nhau, ô "Đến" nhảy tới trang đầu từng tài liệu.
    /// Phần vẽ trang nằm ở Module_GiaoDien_7_7_CongCu_XemTruocKhiIn (MoHinhTrangIn, BoTrangIn, KhungXemTrangIn).
    /// Form chỉ có mã (không có .Designer.cs): DesignerCategory("Code") để Visual Studio mở trình soạn mã thay vì trình thiết kế,
    /// tránh VS tự thêm InitializeComponent() rỗng + tệp .resx.
    /// </summary>
    [System.ComponentModel.DesignerCategory("Code")]
    public partial class Form7_7_CongCu_XemTruocKhiIn : Form
    {
        private static readonly Color MauThanhCongCu = Color.White;
        private static readonly Color MauVien = Color.FromArgb(218, 222, 229);
        private static readonly Color MauNhan = Color.FromArgb(37, 99, 235);
        private static readonly Color MauNhanNhat = Color.FromArgb(232, 240, 254);
        private static readonly Color MauNhanDam = Color.FromArgb(207, 222, 252);
        private static readonly Color MauChuChinh = Color.FromArgb(31, 41, 55);
        private static readonly Color MauChuPhu = Color.FromArgb(100, 116, 139);
        private static readonly float[] MucZoom = { 0.5f, 0.75f, 1f, 1.25f, 1.5f, 2f };
        private readonly BoTrangIn _m;
        private readonly string _tieuDe;
        private readonly KhungXemTrangIn _khung;
        private readonly ToolStripLabel _lblTrang;
        private readonly ToolStripComboBox _cbZoom;
        private readonly ToolStripComboBox? _cbTaiLieu;   // chỉ có khi xem nhiều tài liệu
        private readonly Label _lblTrangThai;
        private bool _dangDatZoom;

        internal Form7_7_CongCu_XemTruocKhiIn(MoHinhTrangIn moHinh, string tieuDe) : this(new BoTrangIn(tieuDe, moHinh), tieuDe) { }
        internal Form7_7_CongCu_XemTruocKhiIn(BoTrangIn moHinh, string tieuDe)
        {
            _m = moHinh;
            _tieuDe = tieuDe;
            SuspendLayout();
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScaleDimensions = new SizeF(96F, 96F);
            Text = "Xem trước khi in - " + tieuDe;
            StartPosition = FormStartPosition.Manual;   // cỡ + vị trí tính ở Load, khi đã biết DPI thật của màn hình
            ShowInTaskbar = false;
            ShowIcon = false;
            MinimizeBox = false;
            KeyPreview = true;
            Font = new Font(Module_HeThong.TenFontHeThong, 10F);
            BackColor = KhungXemTrangIn.MauNen;
            Load += (_, _) =>
            {
                if (!TopLevel) return;   // nhúng trong khung chính: cỡ theo vùng trang (Dock = Fill)
                // Vừa màn hình đang chứa cửa sổ chủ (cỡ đặt trong constructor bị WinForms nhân thêm theo DPI => tràn màn hình ở 125%)
                var man = (Owner != null ? Screen.FromControl(Owner) : Screen.FromPoint(Cursor.Position)).WorkingArea;
                int le = LogicalToDeviceUnits(20);
                MinimumSize = new Size(Math.Min(LogicalToDeviceUnits(640), man.Width), Math.Min(LogicalToDeviceUnits(420), man.Height));
                Size = new Size(Math.Min(man.Width - 2 * le, LogicalToDeviceUnits(1280)), Math.Min(man.Height - 2 * le, LogicalToDeviceUnits(900)));
                Location = new Point(man.Left + (man.Width - Width) / 2, man.Top + (man.Height - Height) / 2);
            };

            _khung = new KhungXemTrangIn { Dock = DockStyle.Fill };
            _khung.DaDoiHienThi += (_, _) => CapNhatThanhTrangThai();

            // ---- Thanh công cụ ----
            var ts = new ToolStrip
            {
                Dock = DockStyle.Fill,
                AutoSize = false,
                GripStyle = ToolStripGripStyle.Hidden,
                Renderer = new ToolStripProfessionalRenderer(new BangMau()) { RoundedEdges = false },
                BackColor = MauThanhCongCu,
                Padding = new Padding(8, 4, 8, 4),
                ShowItemToolTips = false   // gợi ý riêng của ToolStrip bị cắt chữ ở màn hình 125%+ => dùng ToolTip thường (GanGoiY)
            };
            ts.Items.Add(new ToolStripLabel(tieuDe) { ForeColor = MauNhan, Font = new Font(Module_HeThong.TenFontHeThong, 10F, FontStyle.Bold), Margin = new Padding(2, 1, 10, 1) });
            ts.Items.Add(new ToolStripSeparator());
            var nutIn = TaoNut("In tài liệu", "Chọn máy in và in (Ctrl + P)", In);
            nutIn.DisplayStyle = ToolStripItemDisplayStyle.ImageAndText;
            nutIn.ImageScaling = ToolStripItemImageScaling.None;
            nutIn.TextImageRelation = TextImageRelation.ImageBeforeText;
            ts.Items.Add(nutIn);
            Load += (_, _) => nutIn.Image = Module_BieuTuongNut.VeBieuTuong("MayIn", LogicalToDeviceUnits(18), Color.FromArgb(22, 163, 74));
            var nutPdf = TaoNut("Xuất PDF", "Lưu các trang đang xem thành tệp PDF (Ctrl + S)", XuatPdf);
            nutPdf.DisplayStyle = ToolStripItemDisplayStyle.ImageAndText;
            nutPdf.ImageScaling = ToolStripItemImageScaling.None;
            nutPdf.TextImageRelation = TextImageRelation.ImageBeforeText;
            ts.Items.Add(nutPdf);
            Load += (_, _) => nutPdf.Image = Module_BieuTuongNut.VeBieuTuong("Pdf", LogicalToDeviceUnits(18), Color.FromArgb(220, 38, 38));
            GanGoiY(ts);
            ts.Items.Add(new ToolStripSeparator());
            ts.Items.Add(TaoNut("|◀", "Trang đầu (Home)", () => _khung.DenTrang(0)));
            ts.Items.Add(TaoNut("◀", "Trang trước (Page Up)", () => _khung.DenTrang(_khung.TrangHienTai - 1)));
            _lblTrang = new ToolStripLabel("Trang – / –") { ForeColor = MauChuChinh, Margin = new Padding(6, 1, 6, 1) };
            ts.Items.Add(_lblTrang);
            ts.Items.Add(TaoNut("▶", "Trang sau (Page Down)", () => _khung.DenTrang(_khung.TrangHienTai + 1)));
            ts.Items.Add(TaoNut("▶|", "Trang cuối (End)", () => _khung.DenTrang(int.MaxValue)));
            ts.Items.Add(new ToolStripSeparator());
            ts.Items.Add(TaoNut("−", "Thu nhỏ (Ctrl + lăn chuột)", () => _khung.DatZoom(_khung.Zoom / 1.2f)));
            _cbZoom = new ToolStripComboBox { DropDownStyle = ComboBoxStyle.DropDownList, AutoSize = false, Width = 120, FlatStyle = FlatStyle.System };
            _cbZoom.Items.AddRange(new object[] { "Tự động", "Vừa trang", "Vừa chiều rộng" });
            foreach (var z in MucZoom) _cbZoom.Items.Add($"{z * 100:0}%");
            _cbZoom.SelectedIndexChanged += (_, _) => ChonZoom();
            ts.Items.Add(_cbZoom);
            ts.Items.Add(TaoNut("+", "Phóng to (Ctrl + lăn chuột)", () => _khung.DatZoom(_khung.Zoom * 1.2f)));
            if (_m.DanhSach.Count(t => t.MoHinh.SoTrang > 0) > 1)
            {
                // Xem nhiều tài liệu: ô chọn nhảy tới trang đầu của tài liệu; tự đổi theo trang đang xem khi cuộn
                ts.Items.Add(new ToolStripSeparator());
                ts.Items.Add(new ToolStripLabel("Đến") { ForeColor = MauChuChinh, Margin = new Padding(4, 1, 2, 1) });
                _cbTaiLieu = new ToolStripComboBox { DropDownStyle = ComboBoxStyle.DropDownList, AutoSize = false, Width = 220, FlatStyle = FlatStyle.System };
                foreach (var t in _m.DanhSach) _cbTaiLieu.Items.Add(t.MoHinh.SoTrang > 0 ? $"{t.Ten} ({t.MoHinh.SoTrang} trang)" : $"{t.Ten} (trống)");
                _cbTaiLieu.SelectedIndexChanged += (_, _) =>
                {
                    if (_dangDatZoom) return;
                    int k = _cbTaiLieu.SelectedIndex;
                    if (k < 0 || k >= _m.DanhSach.Count || _m.DanhSach[k].MoHinh.SoTrang == 0) { CapNhatThanhTrangThai(); return; }
                    _khung.DenTrang(_m.DanhSach[k].TrangDau);
                    _khung.Focus();
                };
                ts.Items.Add(_cbTaiLieu);
            }

            // ---- Thanh trên: thanh công cụ (trái) + nút Thoát (phải: về trang trước / đóng cửa sổ) ----
            var tren = new Panel { Dock = DockStyle.Top, Height = 46, BackColor = MauThanhCongCu, Padding = new Padding(0, 6, 12, 7) };
            tren.Paint += (_, e) => { using var p = new Pen(MauVien); e.Graphics.DrawLine(p, 0, tren.Height - 1, tren.Width, tren.Height - 1); };
            // Nút Thoát cùng kiểu với "In tài liệu" / "Xuất PDF": nút của thanh công cụ, biểu tượng vẽ + chữ, nằm sát mép phải
            var thoat = TaoNut("Thoát trình xem", "Đóng bản xem, về trang trước (Esc)", Close);
            thoat.DisplayStyle = ToolStripItemDisplayStyle.ImageAndText;
            thoat.ImageScaling = ToolStripItemImageScaling.None;
            thoat.TextImageRelation = TextImageRelation.ImageBeforeText;
            thoat.Alignment = ToolStripItemAlignment.Right;
            thoat.Overflow = ToolStripItemOverflow.Never;   // cửa sổ hẹp: các nút khác vào menu tràn, Thoát luôn hiện
            ts.Items.Add(thoat);
            Load += (_, _) => thoat.Image = Module_BieuTuongNut.VeBieuTuong("RaNgoai", LogicalToDeviceUnits(18), Color.FromArgb(220, 38, 38));
            tren.Controls.Add(ts);

            // ---- Thanh dưới: chỉ còn dòng trạng thái ----
            var duoi = new Panel { Dock = DockStyle.Bottom, Height = 30, BackColor = Color.White, Padding = new Padding(12, 0, 12, 0) };
            duoi.Paint += (_, e) => { using var p = new Pen(MauVien); e.Graphics.DrawLine(p, 0, 0, duoi.Width, 0); };
            _lblTrangThai = new Label { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, ForeColor = MauChuPhu, AutoEllipsis = true };
            duoi.Controls.Add(_lblTrangThai);

            Controls.Add(_khung);
            Controls.Add(duoi);
            Controls.Add(tren);
            ResumeLayout(true);

            // Load chạy cả khi là cửa sổ riêng lẫn khi nhúng trong khung chính (Shown chỉ có ở cửa sổ riêng)
            Load += (_, _) =>
            {
                _khung.MoHinh = _m;
                _cbZoom.SelectedIndex = 0;   // mở ra là "Tự động"
                ChonKhungXem();
            };
            // Mô hình trang thuộc KhoXemTruocKhiIn (giữ để lần sau mở ngay) => trình xem KHÔNG giải phóng
        }
        /// <summary>
        /// Gọi khi trình xem vừa hiện (đã có cỡ thật): tính lại thu phóng "Vừa trang/Vừa chiều rộng" theo cỡ khung, về trang 1,
        /// rồi đưa con trỏ bàn phím vào khung trang (lăn chuột, Page Up/Down, Esc dùng được ngay).
        /// </summary>
        public void ChonKhungXem()
        {
            if (IsDisposed) return;
            if (_khung.Vua != KhungXemTrangIn.CheDoVua.KhongVua) _khung.DatVua(_khung.Vua);
            _khung.DenTrang(0);
            if (_khung.CanFocus) _khung.Focus();
        }
        private void ChonZoom()
        {
            if (_dangDatZoom) return;
            int i = _cbZoom.SelectedIndex;
            if (i == 0) _khung.DatVua(KhungXemTrangIn.CheDoVua.TuDong);
            else if (i == 1) _khung.DatVua(KhungXemTrangIn.CheDoVua.VuaTrang);
            else if (i == 2) _khung.DatVua(KhungXemTrangIn.CheDoVua.VuaRong);
            else if (i >= 3) _khung.DatZoom(MucZoom[i - 3]);
            _khung.Focus();
        }
        private void CapNhatThanhTrangThai()
        {
            int n = _m.SoTrang, hienTai = _khung.TrangHienTai;
            _lblTrang.Text = n == 0 ? "Trang – / –" : $"Trang {hienTai + 1} / {n}";
            var tl = _m.TaiLieuCuaTrang(hienTai);
            var mh = tl?.MoHinh;
            string kho = mh?.KhoGiay switch
            {
                ClosedXML.Excel.XLPaperSize.A3Paper => "A3",
                ClosedXML.Excel.XLPaperSize.A5Paper => "A5",
                ClosedXML.Excel.XLPaperSize.LetterPaper => "Letter",
                ClosedXML.Excel.XLPaperSize.LegalPaper => "Legal",
                _ => "A4"
            };
            string ngang = mh?.Ngang == true ? "nằm ngang" : "đứng";
            // Nhiều tài liệu: cho biết trang đang xem thuộc tài liệu nào và là trang thứ mấy của tài liệu đó
            string taiLieu = _cbTaiLieu != null && tl != null && n > 0
                ? $"{tl.Ten}: trang {hienTai - tl.TrangDau + 1} / {tl.MoHinh.SoTrang}  •  "
                : "";
            _lblTrangThai.Text = $"{taiLieu}Khổ giấy {kho} {ngang}  •  {n} trang  •  Thu phóng {_khung.Zoom * 100:0}%  •  Bản xem trong bộ nhớ, không tạo tệp";
            // Ô thu phóng phản ánh mức hiện tại (Ctrl + lăn chuột / nút +, −)
            _dangDatZoom = true;
            try
            {
                if (_khung.Vua == KhungXemTrangIn.CheDoVua.TuDong) _cbZoom.SelectedIndex = 0;
                else if (_khung.Vua == KhungXemTrangIn.CheDoVua.VuaTrang) _cbZoom.SelectedIndex = 1;
                else if (_khung.Vua == KhungXemTrangIn.CheDoVua.VuaRong) _cbZoom.SelectedIndex = 2;
                else
                {
                    int k = Array.FindIndex(MucZoom, z => Math.Abs(z - _khung.Zoom) < 0.005f);
                    _cbZoom.SelectedIndex = k >= 0 ? k + 3 : -1;   // mức lẻ (Ctrl + lăn chuột): ô trống, % hiện ở thanh dưới
                }
                if (_cbTaiLieu != null && n > 0)
                {
                    int k = _m.ChiSoTaiLieu(hienTai);
                    if (_cbTaiLieu.SelectedIndex != k) _cbTaiLieu.SelectedIndex = k;
                }
            }
            finally { _dangDatZoom = false; }
        }
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.Control | Keys.P: In(); return true;
                case Keys.Control | Keys.S: XuatPdf(); return true;
                case Keys.Escape: Close(); return true;
                case Keys.Control | Keys.Oemplus or Keys.Control | Keys.Add: _khung.DatZoom(_khung.Zoom * 1.2f); return true;
                case Keys.Control | Keys.OemMinus or Keys.Control | Keys.Subtract: _khung.DatZoom(_khung.Zoom / 1.2f); return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
        // ======================= IN =======================
        private void In()
        {
            if (_m.SoTrang == 0) return;
            try
            {
                using var pd = new PrintDocument { DocumentName = _tieuDe };
                if (!pd.PrinterSettings.IsValid || PrinterSettings.InstalledPrinters.Count == 0)
                {
                    Module_HopThoaiXanhLa.HienLoi(this, "Không tìm thấy máy in", "Máy tính chưa cài máy in nào. Hãy cài máy in rồi thử lại.");
                    return;
                }
                using var hop = new PrintDialog
                {
                    Document = pd,
                    UseEXDialog = true,
                    AllowSomePages = true,
                    AllowCurrentPage = true,
                    AllowSelection = false
                };
                pd.PrinterSettings.MinimumPage = 1;
                pd.PrinterSettings.MaximumPage = _m.SoTrang;
                pd.PrinterSettings.FromPage = 1;
                pd.PrinterSettings.ToPage = _m.SoTrang;
                if (hop.ShowDialog(this) != DialogResult.OK) return;
                int dau = 0, cuoi = _m.SoTrang - 1;
                switch (pd.PrinterSettings.PrintRange)
                {
                    case PrintRange.SomePages:
                        dau = Math.Clamp(pd.PrinterSettings.FromPage, 1, _m.SoTrang) - 1;
                        cuoi = Math.Clamp(pd.PrinterSettings.ToPage, dau + 1, _m.SoTrang) - 1;
                        break;
                    case PrintRange.CurrentPage:
                        dau = cuoi = _khung.TrangHienTai;
                        break;
                }
                GanTrang(pd, dau, cuoi);
                Cursor = Cursors.WaitCursor;
                pd.Print();
                Module_ThongBao.ThanhCong($"Đã gửi {cuoi - dau + 1} trang tới máy in.");
            }
            catch (Exception ex)
            {
                Module_HopThoaiXanhLa.HienLoi(this, "Không in được", ex.Message);
            }
            finally { Cursor = Cursors.Default; }
        }
        /// <summary>Gắn việc vẽ trang dau..cuoi (chỉ số trang chung) vào PrintDocument; dùng chung cho In và Xuất PDF.</summary>
        private void GanTrang(PrintDocument pd, int dau, int cuoi)
        {
            int trang = dau;
            // Mỗi trang lấy khổ + hướng giấy của tài liệu chứa nó (xem nhiều tài liệu có thể lẫn ngang/đứng)
            DatKhoGiay(pd.DefaultPageSettings, _m.MoHinhCuaTrang(dau));
            pd.QueryPageSettings += (_, e) => DatKhoGiay(e.PageSettings, _m.MoHinhCuaTrang(trang));
            pd.PrintPage += (_, e) =>
            {
                var g = e.Graphics!;
                g.PageUnit = GraphicsUnit.Point;
                // Gốc tọa độ máy in nằm ở mép vùng in được (lề cứng) => lùi về mép giấy
                g.TranslateTransform(-e.PageSettings.HardMarginX * 0.72f, -e.PageSettings.HardMarginY * 0.72f);
                _m.VeTrang(g, trang);
                trang++;
                e.HasMorePages = trang <= cuoi;
            };
        }
        // ======================= XUẤT PDF =======================
        private bool _dangXuatPdf;
        private CancellationTokenSource? _huyXuatPdf;
        /// <summary>
        /// Lưu MỌI trang đang xem (cả khi xem "Tất cả tài liệu") thành một tệp PDF: ghi thẳng bằng đúng hàm vẽ của bản xem
        /// (GhiPdf, C# thuần) trên luồng nền — không qua máy in ảo, không cần Office, không thêm thư viện. Chữ là chữ thật
        /// (tìm kiếm / chép được), phông TrueType của Windows chỉ nhúng các ký tự đã dùng.
        /// </summary>
        private async void XuatPdf()
        {
            if (_m.SoTrang == 0 || _dangXuatPdf) return;
            string tenGoc = Module_XuatPdfOffice.TenTepHopLe($"{_tieuDe} - {DateTime.Now:yyyyMMdd_HHmmss}");
            string tep;
            using (var hop = new SaveFileDialog
            {
                ClientGuid = Module_HeThong.NhoThuMuc_XemTruocKhiIn,
                Filter = "Tệp PDF (*.pdf)|*.pdf",
                DefaultExt = "pdf",
                AddExtension = true,
                OverwritePrompt = true,
                FileName = tenGoc,   // TenTepHopLe đã gắn sẵn đuôi .pdf
                Title = "Lưu bản xem thành tệp PDF"
            })
            {
                if (hop.ShowDialog(this) != DialogResult.OK) return;
                tep = hop.FileName;
                // Người dùng gõ thêm ".pdf" => bỏ đuôi lặp (vd. "A.pdf.pdf" -> "A.pdf")
                while (tep.EndsWith(".pdf.pdf", StringComparison.OrdinalIgnoreCase)) tep = tep[..^4];
            }
            string chuCu = _lblTrangThai.Text;
            int tong = _m.SoTrang, daGhi = 0, daHien = -1;
            var bo = _m;
            _dangXuatPdf = true;
            _huyXuatPdf = new CancellationTokenSource();
            var huy = _huyXuatPdf.Token;
            var dongHo = System.Diagnostics.Stopwatch.StartNew();
            // Tiến độ: luồng nền chỉ ghi số trang, đồng hồ giao diện đọc 5 lần/giây (không BeginInvoke từng trang)
            using var hen = new System.Windows.Forms.Timer { Interval = 200 };
            hen.Tick += (_, _) =>
            {
                int n = Volatile.Read(ref daGhi);
                if (n == daHien || IsDisposed) return;
                daHien = n;
                _lblTrangThai.Text = $"Đang xuất PDF: {n} / {tong} trang...";
            };
            try
            {
                _lblTrangThai.Text = $"Đang xuất PDF: 0 / {tong} trang...";
                hen.Start();
                await Task.Run(() => bo.XuatPdf(tep, n => Volatile.Write(ref daGhi, n), huy, _tieuDe), huy);
                hen.Stop();
                if (IsDisposed) return;
                _lblTrangThai.Text = chuCu;
                Module_NhatKyNhaPhatTrien.GhiDongNen("info", $"Xuất PDF xem trước ({_tieuDe}): {tong} trang, {dongHo.ElapsedMilliseconds} ms");
                Module_ThongBao.ThanhCong($"Đã xuất {tong} trang ra PDF.");
                if (Module_HopThoaiXanhLa.HoiDongY(this, "Xuất PDF", "Đã xuất tệp PDF", Path.GetFileName(tep),
                        $"Đã lưu {tong} trang vào:\n{tep}\n\nMở thư mục chứa tệp PDF?", "Mở thư mục", "Để sau"))
                {
                    Module_XuatPhanLoai.MoThuMucVaChonTep(tep);   // mở thư mục, chọn sẵn tệp (không mở tệp)
                }
            }
            catch (OperationCanceledException) { }   // trang xem bị đóng giữa chừng: tệp tạm đã xóa, không báo gì
            catch (Exception ex)
            {
                Module_NhatKyNhaPhatTrien.GhiDongNen("error", "Lỗi xuất PDF từ xem trước khi in (" + _tieuDe + ")\n" + ex);
                if (!IsDisposed)
                    Module_HopThoaiXanhLa.HienLoi(this, "Không xuất được tệp PDF",
                        ex is IOException or UnauthorizedAccessException
                            ? "Không ghi được tệp (tệp đang mở ở chương trình khác hoặc thư mục không cho ghi):\n" + ex.Message
                            : ex.Message);
            }
            finally
            {
                hen.Stop();
                _dangXuatPdf = false;
                _huyXuatPdf?.Dispose();
                _huyXuatPdf = null;
                if (!IsDisposed && _lblTrangThai.Text.StartsWith("Đang xuất PDF", StringComparison.Ordinal)) _lblTrangThai.Text = chuCu;
            }
        }
        private static void DatKhoGiay(PageSettings ps, MoHinhTrangIn? m)
        {
            if (m == null) return;
            ps.Landscape = m.Ngang;
            ps.Margins = new Margins(0, 0, 0, 0);
            var loai = m.KhoGiay switch
            {
                ClosedXML.Excel.XLPaperSize.A3Paper => PaperKind.A3,
                ClosedXML.Excel.XLPaperSize.A5Paper => PaperKind.A5,
                ClosedXML.Excel.XLPaperSize.LetterPaper => PaperKind.Letter,
                ClosedXML.Excel.XLPaperSize.LegalPaper => PaperKind.Legal,
                _ => PaperKind.A4
            };
            try
            {
                foreach (PaperSize kho in ps.PrinterSettings.PaperSizes)
                    if (kho.Kind == loai) { ps.PaperSize = kho; break; }
            }
            catch { }
        }
        /// <summary>Gợi ý khi rê chuột lên nút thanh công cụ, bằng ToolTip thường (hiện đủ chữ ở mọi mức DPI).</summary>
        private void GanGoiY(ToolStrip ts)
        {
            var goiY = new ToolTip { InitialDelay = 400, ReshowDelay = 100, AutoPopDelay = 8000 };
            ToolStripItem? dangChi = null;
            ts.MouseMove += (_, e) =>
            {
                var muc = ts.GetItemAt(e.Location);
                if (ReferenceEquals(muc, dangChi)) return;
                dangChi = muc;
                goiY.SetToolTip(ts, muc?.ToolTipText ?? "");
            };
            ts.MouseLeave += (_, _) => { dangChi = null; goiY.SetToolTip(ts, ""); };
            Disposed += (_, _) => { goiY.Dispose(); try { _huyXuatPdf?.Cancel(); } catch (ObjectDisposedException) { } };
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
            b.Click += (_, _) => bam();
            return b;
        }
        private sealed class BangMau : ProfessionalColorTable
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
    }
}
