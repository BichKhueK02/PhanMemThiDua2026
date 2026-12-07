namespace PhanMemThiDua2026
{
    //TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026
    /// <summary>
    /// Hộp nhập liệu + nạp quyết định thi đua (PDF) vào LuuTruThiDua_LichSu\QuanLyQuyetDinhThiDua\Nam_xxxx (tông xanh lá).
    /// Thông minh:
    ///   - Chọn nhiều tệp, cả thư mục (quét thư mục con), hoặc kéo-thả tệp/thư mục vào hộp.
    ///   - Tự đoán năm từ tên tệp / tên thư mục; tệp nào không đoán được thì dùng "Năm mặc định". Đổi năm từng tệp được.
    ///   - Kiểm tra từng tệp (đuôi, &lt; 100 MB, đầu/cuối PDF, mở thử bằng PDFium) và bỏ qua tệp TRÙNG nội dung (so SHA-256)
    ///     với quyết định đã nạp hoặc với tệp khác đang chọn.
    /// </summary>
    public partial class Form3_15_ThiDua_NapQuyetDinh : Form
    {
        private enum TrangThai { DangKiemTra, HopLe, Trung, Loi, DaNap }
        private sealed class MucTep
        {
            public string DuongDan = "";
            public long DungLuong;
            public int? NamRieng;            // null = chưa đoán được -> dùng năm mặc định
            public bool NamTuNhan;           // năm do phần mềm đoán từ tên tệp/thư mục
            public string Bam = "";
            public TrangThai TrangThai;
            public string GhiChu = "";
            public ListViewItem Dong = null!;
        }
        private static readonly Color MauChu = Module_GiaoDienCapKhoa.Chu;
        private static readonly Color MauPhu = Module_GiaoDienCapKhoa.ChuPhu;
        private static readonly Color MauTot = Module_GiaoDienCapKhoa.XanhDam;
        private static readonly Color MauLoi = Module_GiaoDienCapKhoa.Do;
        private static readonly Color MauTrung = Module_GiaoDienCapKhoa.Cam;
        private const int SoTepToiDaMotLan = 500;
        private readonly int _namMacDinh;
        private readonly List<MucTep> _cacTep = new();
        private readonly HashSet<string> _duongDanDaCo = new(StringComparer.OrdinalIgnoreCase);   // tra trùng đường dẫn O(1) khi thêm hàng trăm tệp
        private readonly CancellationTokenSource _huy = new();
        private readonly SemaphoreSlim _gioiHanKiemTra = new(2);   // kiểm tra tệp nặng: tối đa 2 tệp cùng lúc, UI không bị tranh CPU/đĩa
        private readonly HashSet<int> _cacNamDaNap = new();
        private ComboBox _cboNam = null!;
        private ListView _lvTep = null!;
        private NutBoGoc _btnNap = null!, _btnDong = null!, _btnChonTep = null!, _btnChonThuMuc = null!, _btnBo = null!;
        private ThanhXanhQD _tienDo = null!;
        private Label _lblTomTat = null!, _lblGoiY = null!;
        private bool _dangNap;
        /// <summary>Số tệp đã nạp thành công trong lần mở hộp này.</summary>
        public int SoDaNap { get; private set; }
        /// <summary>Các năm đã nạp thêm (để trang quản lý lọc/chọn đúng nhánh).</summary>
        public IReadOnlyCollection<int> CacNamDaNap => _cacNamDaNap;
        public Form3_15_ThiDua_NapQuyetDinh(int namMacDinh)
        {
            InitializeComponent();
            Module_BoCucThichUng.TuDongThichUng(this);   // cửa sổ lớn hơn màn hình => thu cỡ + cuộn; trang nhúng có bảng => cuộn khi thấp
            _namMacDinh = namMacDinh;
            DungGiaoDien();
            FormClosing += (s, e) =>
            {
                if (_dangNap) { e.Cancel = true; return; }   // đang chép tệp: không cho đóng giữa chừng
                _huy.Cancel();
            };
            FormClosed += (s, e) => { _huy.Dispose(); _gioiHanKiemTra.Dispose(); foreach (var h in _hinhMenu.Values) h.Dispose(); };
        }
        private int Px(float v) => Module_GiaoDienXanhLa.Px(this, v);
        // ===================== GIAO DIỆN =====================
        private void DungGiaoDien()
        {
            SuspendLayout();
            AutoScaleMode = AutoScaleMode.None;
            Text = "Nạp quyết định thi đua";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false; MinimizeBox = false; ShowInTaskbar = false;
            Font = Module_GiaoDienXanhLa.FontO;
            BackColor = Module_GiaoDienXanhLa.Nen;
            ForeColor = MauChu;
            ClientSize = new Size(Px(920), Px(640));
            AllowDrop = true;
            DragEnter += KeoVao;
            DragDrop += ThaVao;
            // ---- Thân ----
            var than = new Panel { Dock = DockStyle.Fill, BackColor = Module_GiaoDienXanhLa.Nen, Padding = new Padding(Px(18), Px(14), Px(18), Px(6)) };
            // Thẻ 1: thông tin lượt nạp
            var the1 = new KhungTheQD { Dock = DockStyle.Top, Height = Px(112), Padding = new Padding(Px(18), Px(10), Px(18), Px(8)) };
            the1.Controls.Add(BangThongTin());
            the1.Controls.Add(TieuDeThe("1. Năm của các quyết định"));
            // Thẻ 2: tệp
            var the2 = new KhungTheQD { Dock = DockStyle.Fill, Padding = new Padding(Px(18), Px(12), Px(18), Px(12)) };
            DungTheTep(the2);
            than.Controls.Add(the2);
            than.Controls.Add(new Panel { Dock = DockStyle.Top, Height = Px(12), BackColor = Module_GiaoDienXanhLa.Nen });
            than.Controls.Add(the1);
            // ---- Chân: Nạp / Đóng ----
            var chan = new Panel { Dock = DockStyle.Bottom, Height = Px(66), BackColor = Module_GiaoDienXanhLa.Nen, Padding = new Padding(Px(18), Px(8), Px(18), Px(14)) };
            _btnDong = new NutBoGoc("Đóng", false) { Size = new Size(Px(110), Px(42)), Dock = DockStyle.Right, DialogResult = DialogResult.Cancel };
            _btnNap = new NutBoGoc("Nạp quyết định", true) { Size = new Size(Px(190), Px(42)), Dock = DockStyle.Right, Enabled = false };
            _btnNap.Click += async (s, e) => await NapAsync();
            CancelButton = _btnDong;
            chan.Controls.Add(_btnDong);
            chan.Controls.Add(new Panel { Dock = DockStyle.Right, Width = Px(10), BackColor = Module_GiaoDienXanhLa.Nen });
            chan.Controls.Add(_btnNap);
            // ---- Đầu trang xanh ----
            var dau = Module_GiaoDienXanhLa.TaoDauTrang(this, "Nạp quyết định thi đua",
                "Chọn năm, thêm tệp PDF (hoặc cả thư mục) rồi bấm Nạp. Tệp nào sai năm thì bấm chuột phải để đổi");
            dau.Dock = DockStyle.Top;
            dau.Height = Px(Module_GiaoDienXanhLa.CaoDauTrang);
            Controls.Add(than);
            Controls.Add(chan);
            Controls.Add(dau);
            ResumeLayout(true);
            Module_GiaoDienQuyetDinh.GanCombo(_cboNam);
                        CapNhatTomTat();
        }
        private Label TieuDeThe(string chu) => new()
        {
            Text = chu, Dock = DockStyle.Top, Height = Px(30), ForeColor = Module_GiaoDienCapKhoa.XanhDam,
            Font = Module_GiaoDienXanhLa.FontTieuDeThe, TextAlign = ContentAlignment.MiddleLeft, BackColor = Color.White
        };
        private Label Nhan(string chu) => new()
        {
            Text = chu, Dock = DockStyle.Fill, Font = Module_GiaoDienXanhLa.FontNhan, ForeColor = MauPhu,
            TextAlign = ContentAlignment.BottomLeft, BackColor = Color.White, Margin = new Padding(0, Px(2), 0, Px(2))
        };
        private Control BangThongTin()
        {
            var luoi = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, BackColor = Color.White };
            luoi.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, Px(260)));
            luoi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            luoi.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            var ben = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
            var nhan = new Label { Text = "Các quyết định này thuộc năm:", Dock = DockStyle.Top, Height = Px(26), Font = Module_GiaoDienXanhLa.FontNhan, ForeColor = MauPhu, BackColor = Color.White, TextAlign = ContentAlignment.BottomLeft };
            _cboNam = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Top, FlatStyle = FlatStyle.Standard };
            int namHt = Module_HeThong.LayNamHeThong();
            for (int n = namHt; n >= Module_HeThong.NAM_NHO_NHAT; n--) _cboNam.Items.Add(n);
            _cboNam.SelectedItem = _namMacDinh >= Module_HeThong.NAM_NHO_NHAT && _namMacDinh <= namHt ? _namMacDinh : Math.Max(Module_HeThong.NAM_NHO_NHAT, namHt - 1);
            _cboNam.SelectedIndexChanged += (s, e) => { CapNhatCotNam(); CapNhatTomTat(); };
            ben.Controls.Add(_cboNam);
            ben.Controls.Add(nhan);
            var goiY = new Label
            {
                Dock = DockStyle.Fill, ForeColor = MauPhu, BackColor = Color.White, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(Px(18), 0, 0, 0),
                Text = "• Tệp có ghi năm trong tên (hoặc nằm trong thư mục có tên năm) sẽ tự nhận năm đó.\n• Tệp còn lại lấy năm ở ô bên trái.\n• Chọn tệp trong danh sách rồi bấm chuột phải để đổi năm riêng."
            };
            luoi.Controls.Add(ben, 0, 0);
            luoi.Controls.Add(goiY, 1, 0);
            return luoi;
        }
        private void DungTheTep(KhungTheQD the)
        {
            // Đáy thẻ: tóm tắt + tiến độ
            var day = new Panel { Dock = DockStyle.Bottom, Height = Px(52), BackColor = Color.White };
            _tienDo = new ThanhXanhQD { Dock = DockStyle.Bottom, Height = Px(8), Visible = false };
            _lblTomTat = new Label { Dock = DockStyle.Fill, ForeColor = MauPhu, TextAlign = ContentAlignment.MiddleLeft, BackColor = Color.White };
            day.Controls.Add(_lblTomTat);
            day.Controls.Add(_tienDo);
            // Hàng nút
            var hang = new FlowLayoutPanel { Dock = DockStyle.Top, Height = Px(54), WrapContents = false, BackColor = Color.White, Padding = new Padding(0, Px(4), 0, 0) };
            int caoNut = _cboNam.Height + Px(10);   // nút cao hơn ô chọn năm cho dễ bấm
            _btnChonTep = new NutBoGoc("Chọn tệp PDF", true) { Size = new Size(Px(160), caoNut), Margin = new Padding(0, 0, Px(8), 0) };
            _btnChonThuMuc = new NutBoGoc("Chọn thư mục", false) { Size = new Size(Px(160), caoNut), Margin = new Padding(0, 0, Px(8), 0) };
            _btnBo = new NutBoGoc("Bỏ khỏi danh sách", false) { Size = new Size(Px(190), caoNut), Margin = new Padding(0) };
            _btnChonTep.Click += (s, e) => ChonTep();
            _btnChonThuMuc.Click += (s, e) => ChonThuMuc();
            _btnBo.Click += (s, e) => BoTepChon();
            hang.Controls.AddRange(new Control[] { _btnChonTep, _btnChonThuMuc, _btnBo });
            // Danh sách
            _lvTep = new ListView
            {
                Dock = DockStyle.Fill, View = View.Details, FullRowSelect = true, HideSelection = false, MultiSelect = true,
                BorderStyle = BorderStyle.None, HeaderStyle = ColumnHeaderStyle.Nonclickable, AllowDrop = true,
                BackColor = Color.White, GridLines = false
            };
            typeof(ListView).GetProperty("DoubleBuffered", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)?.SetValue(_lvTep, true);   // hết chớp khi cập nhật hàng loạt
            _lvTep.Columns.Add("Tên tệp", Px(250));
            _lvTep.Columns.Add("Năm", Px(150));
            _lvTep.Columns.Add("Dung lượng", Px(90), HorizontalAlignment.Right);
            _lvTep.Columns.Add("Kết quả kiểm tra", Px(250));
            _lvTep.KeyDown += (s, e) => { if (e.KeyCode == Keys.Delete) BoTepChon(); };
            var menu = new ContextMenuStrip();
            menu.Opening += (s, e) => DungMenuNam(menu, e);
            Module_MenuChuotPhai.TichHopGiaoDien(menu);   // kiểu menu chung của phần mềm
            _lvTep.ContextMenuStrip = menu;
            _lvTep.DragEnter += KeoVao;
            _lvTep.DragDrop += ThaVao;
            _lvTep.SizeChanged += (s, e) => CoGianCot();
            _lblGoiY = new Label
            {
                Text = "Kéo-thả tệp PDF hoặc thư mục vào đây,\nhoặc bấm \"Chọn tệp PDF\" / \"Chọn thư mục\"",
                ForeColor = MauPhu, TextAlign = ContentAlignment.MiddleCenter, Dock = DockStyle.Fill, BackColor = Color.White, AllowDrop = true
            };
            _lblGoiY.DragEnter += KeoVao;
            _lblGoiY.DragDrop += ThaVao;
            _lvTep.Controls.Add(_lblGoiY);
            var khungDs = new KhungVienBoGoc { Dock = DockStyle.Fill, Padding = new Padding(Px(4)) };
            khungDs.Controls.Add(_lvTep);
            the.Controls.Add(khungDs);
            the.Controls.Add(day);
            the.Controls.Add(hang);
            the.Controls.Add(TieuDeThe("2. Danh sách tệp PDF"));
            CapNhatTomTat();
        }
        /// <summary>Cột "Kết quả" co giãn theo bề rộng danh sách, tên tệp lấy phần còn lại.</summary>
        private void CoGianCot()
        {
            if (_lvTep.Columns.Count < 4 || _lvTep.ClientSize.Width < Px(400)) return;
            int rongKhac = _lvTep.Columns[1].Width + _lvTep.Columns[2].Width + Px(18);
            int con = _lvTep.ClientSize.Width - rongKhac;
            _lvTep.Columns[0].Width = (int)(con * 0.42);
            _lvTep.Columns[3].Width = con - _lvTep.Columns[0].Width;
        }
        // ===================== CHỌN / THẢ TỆP =====================
        private void ChonTep()
        {
            using var dlg = new OpenFileDialog
            {
                Title = "Chọn tệp quyết định thi đua (PDF)",
                Filter = "Tệp PDF (*.pdf)|*.pdf",
                Multiselect = true,
                CheckFileExists = true,
                ClientGuid = Module_HeThong.NhoThuMuc_QuyetDinhThiDua
            };
            if (dlg.ShowDialog(this) != DialogResult.OK) return;
            _ = ThemDuongDanAsync(dlg.FileNames);
        }
        private void ChonThuMuc()
        {
            using var dlg = new FolderBrowserDialog
            {
                Description = "Chọn thư mục chứa các quyết định (tự quét cả thư mục con)",
                UseDescriptionForTitle = true,
                ShowNewFolderButton = false
            };
            if (dlg.ShowDialog(this) != DialogResult.OK) return;
            _ = ThemDuongDanAsync(new[] { dlg.SelectedPath });
        }
        private static void KeoVao(object? s, DragEventArgs e)
            => e.Effect = e.Data?.GetDataPresent(DataFormats.FileDrop) == true ? DragDropEffects.Copy : DragDropEffects.None;
        private void ThaVao(object? s, DragEventArgs e)
        {
            if (e.Data?.GetData(DataFormats.FileDrop) is string[] ds) _ = ThemDuongDanAsync(ds);
        }
        /// <summary>Nhận tệp và/hoặc thư mục (quét đệ quy *.pdf). Gọi được từ trang quản lý khi kéo-thả vào đó.</summary>
        public async Task ThemDuongDanAsync(IEnumerable<string> duongDan)
        {
            if (_dangNap || IsDisposed) return;
            var cacTep = await Task.Run(() => MoRongDuongDan(duongDan));
            if (IsDisposed) return;
            int boQua = 0;
            if (cacTep.Count > SoTepToiDaMotLan) { boQua = cacTep.Count - SoTepToiDaMotLan; cacTep = cacTep.Take(SoTepToiDaMotLan).ToList(); }
            _lvTep.BeginUpdate();
            var moi = new List<MucTep>();
            foreach (string tep in cacTep)
            {
                var muc = TaoMuc(tep);
                if (muc != null) moi.Add(muc);
            }
            _lvTep.EndUpdate();
            _lblGoiY.Visible = _cacTep.Count == 0;
            CapNhatTomTat();
            if (boQua > 0)
                MessageBox.Show(this, $"Mỗi lần chỉ nạp tối đa {SoTepToiDaMotLan} tệp. Đã bỏ {boQua} tệp cuối, hãy nạp thêm ở lượt sau.",
                    "Quá nhiều tệp", MessageBoxButtons.OK, MessageBoxIcon.Information);
            await Task.WhenAll(moi.Select(KiemTraMucAsync));
        }
        private static List<string> MoRongDuongDan(IEnumerable<string> cacDuongDan)
        {
            var kq = new List<string>();
            foreach (string d in cacDuongDan)
            {
                try
                {
                    if (Directory.Exists(d))
                        kq.AddRange(Directory.EnumerateFiles(d, "*.pdf", new EnumerationOptions { RecurseSubdirectories = true, IgnoreInaccessible = true, AttributesToSkip = FileAttributes.ReparsePoint | FileAttributes.System })
                                             .OrderBy(x => x, StringComparer.OrdinalIgnoreCase));
                    else if (File.Exists(d)) kq.Add(d);
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
            }
            return kq;
        }
        private MucTep? TaoMuc(string duongDan)
        {
            string full = Path.GetFullPath(duongDan);
            if (!_duongDanDaCo.Add(full)) return null;
            long dl = 0;
            try { dl = new FileInfo(full).Length; } catch { }
            int? nam = Module_QuyetDinhThiDua.DoanNam(full);
            if (nam > Module_HeThong.LayNamHeThong()) nam = null;
            var muc = new MucTep { DuongDan = full, DungLuong = dl, NamRieng = nam, NamTuNhan = nam != null, TrangThai = TrangThai.DangKiemTra, GhiChu = "Đang kiểm tra" };
            muc.Dong = new ListViewItem(new[] { Path.GetFileName(full), "", Module_QuyetDinhThiDua.DinhDangDungLuong(dl), muc.GhiChu }) { Tag = muc, ForeColor = MauPhu };
            _cacTep.Add(muc);
            _lvTep.Items.Add(muc.Dong);
            CapNhatDongNam(muc);
            return muc;
        }
        private int NamCuaMuc(MucTep m) => m.NamRieng ?? (_cboNam.SelectedItem is int n ? n : 0);
        private void CapNhatDongNam(MucTep m)
            => m.Dong.SubItems[1].Text = m.NamRieng == null ? $"{NamCuaMuc(m)}  (theo năm chung)" : m.NamTuNhan ? $"{m.NamRieng}  (tự nhận từ tên)" : $"{m.NamRieng}  (đã sửa)";
        private void CapNhatCotNam()
        {
            foreach (var m in _cacTep) if (m.NamRieng == null) CapNhatDongNam(m);
        }
        // ===================== KIỂM TRA TỆP =====================
        private async Task KiemTraMucAsync(MucTep muc)
        {
            try
            {
                await _gioiHanKiemTra.WaitAsync(_huy.Token);
                try
                {
                    // Nhẹ -> nặng: kiểm tra nhanh -> băm + so trùng (bỏ ngay tệp trùng) -> mở thử bằng PDFium (nặng nhất, chỉ cho tệp còn lại)
                    string? loi = await Module_QuyetDinhThiDua.KiemTraNhanhAsync(muc.DuongDan, _huy.Token);
                    if (IsDisposed || !_cacTep.Contains(muc)) return;
                    if (loi != null) { DatTrangThai(muc, TrangThai.Loi, loi); return; }
                    muc.Bam = await Module_QuyetDinhThiDua.TinhBamAsync(muc.DuongDan, _huy.Token);
                    var daNap = await Module_QuyetDinhThiDua.TimTrungAsync(muc.Bam, muc.DungLuong, _huy.Token);
                    if (IsDisposed || !_cacTep.Contains(muc)) return;
                    if (daNap != null) { DatTrangThai(muc, TrangThai.Trung, $"Đã nạp (năm {daNap.Nam}, STT {daNap.Stt}) - bỏ qua"); return; }
                    var truoc = _cacTep.TakeWhile(t => t != muc).FirstOrDefault(t => t.Bam.Length > 0 && t.Bam == muc.Bam && t.TrangThai is TrangThai.HopLe or TrangThai.DaNap);
                    if (truoc != null) { DatTrangThai(muc, TrangThai.Trung, $"Trùng tệp \"{Path.GetFileName(truoc.DuongDan)}\" - bỏ qua"); return; }
                    loi = await Module_QuyetDinhThiDua.KiemTraMoThuAsync(muc.DuongDan, _huy.Token);
                    if (IsDisposed || !_cacTep.Contains(muc)) return;
                    DatTrangThai(muc, loi == null ? TrangThai.HopLe : TrangThai.Loi, loi ?? "Hợp lệ");
                }
                finally { _gioiHanKiemTra.Release(); }
            }
            catch (OperationCanceledException) { }
            catch (ObjectDisposedException) { }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[Form3_15.KiemTraMucAsync] " + ex);
                if (!IsDisposed && _cacTep.Contains(muc)) DatTrangThai(muc, TrangThai.Loi, "Không kiểm tra được: " + ex.Message);
            }
        }
        private void DatTrangThai(MucTep muc, TrangThai tt, string chu)
        {
            muc.TrangThai = tt;
            muc.GhiChu = chu;
            muc.Dong.SubItems[3].Text = chu;
            muc.Dong.ForeColor = tt switch { TrangThai.HopLe or TrangThai.DaNap => MauTot, TrangThai.Loi => MauLoi, TrangThai.Trung => MauTrung, _ => MauPhu };
            CapNhatTomTat();
        }
        private void BoTepChon()
        {
            if (_dangNap) return;
            foreach (ListViewItem it in _lvTep.SelectedItems.Cast<ListViewItem>().ToList())
            {
                if (it.Tag is MucTep m) { _cacTep.Remove(m); _duongDanDaCo.Remove(m.DuongDan); }
                _lvTep.Items.Remove(it);
            }
            _lblGoiY.Visible = _cacTep.Count == 0;
            CapNhatTomTat();
        }
        /// <summary>Menu chuột phải: đổi năm cho các tệp đang chọn / bỏ khỏi danh sách.</summary>
        private void DungMenuNam(ContextMenuStrip menu, System.ComponentModel.CancelEventArgs e)
        {
            menu.Items.Clear();
            if (_dangNap || _lvTep.SelectedItems.Count == 0) { e.Cancel = true; return; }
            int soTep = _lvTep.SelectedItems.Count;
            var nam = new ToolStripMenuItem(soTep == 1 ? "Đổi năm" : $"Đổi năm cho {soTep} tệp") { Image = Hinh("Lich", Color.FromArgb(22, 163, 74)) };
            for (int n = Module_HeThong.LayNamHeThong(); n >= Module_HeThong.NAM_NHO_NHAT; n--)
            {
                int namChon = n;
                nam.DropDownItems.Add($"Năm {n}", null, (a, b) => DatNamTepChon(namChon));
            }
            menu.Items.Add(nam);
            menu.Items.Add($"Dùng năm chung ({_cboNam.SelectedItem})", Hinh("Lich", Color.FromArgb(100, 116, 139)), (a, b) => DatNamTepChon(null));
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(new ToolStripMenuItem("Bỏ khỏi danh sách", Hinh("DongX", Color.FromArgb(220, 38, 38)), (a, b) => BoTepChon()) { ShortcutKeyDisplayString = "Del" });
        }
        private readonly Dictionary<string, Image> _hinhMenu = new();
        /// <summary>Biểu tượng tự vẽ cho mục menu (cùng bộ với nút/menu khác), tạo một lần rồi dùng lại; thu hồi khi đóng form.</summary>
        private Image Hinh(string loai, Color mau)
        {
            string khoa = loai + mau.ToArgb();
            if (!_hinhMenu.TryGetValue(khoa, out var anh)) _hinhMenu[khoa] = anh = Module_BieuTuongNut.VeBieuTuong(loai, Px(18), mau);
            return anh;
        }
        private void DatNamTepChon(int? nam)
        {
            if (_dangNap) return;
            foreach (ListViewItem it in _lvTep.SelectedItems)
                if (it.Tag is MucTep m && m.TrangThai != TrangThai.DaNap) { m.NamRieng = nam; m.NamTuNhan = false; CapNhatDongNam(m); }
            CapNhatTomTat();
        }
        private void CapNhatTomTat()
        {
            if (_lblTomTat == null || _btnNap == null) return;
            int hopLe = _cacTep.Count(t => t.TrangThai == TrangThai.HopLe);
            int trung = _cacTep.Count(t => t.TrangThai == TrangThai.Trung);
            int loi = _cacTep.Count(t => t.TrangThai == TrangThai.Loi);
            int dangKt = _cacTep.Count(t => t.TrangThai == TrangThai.DangKiemTra);
            int daNap = _cacTep.Count(t => t.TrangThai == TrangThai.DaNap);
            long dl = _cacTep.Where(t => t.TrangThai == TrangThai.HopLe).Sum(t => t.DungLuong);
            _btnNap.Enabled = !_dangNap && dangKt == 0 && hopLe > 0;
            _btnNap.Text = hopLe > 1 ? $"Nạp {hopLe} quyết định" : "Nạp quyết định";
            if (_dangNap) return;
            if (_cacTep.Count == 0)
            {
                _lblTomTat.ForeColor = MauPhu;
                _lblTomTat.Text = "Chỉ nhận tệp .pdf dưới 100 MB. Tệp nạp xong được đổi tên chuẩn và lưu vào thư mục năm tương ứng.";
                return;
            }
            var phan = new List<string>();
            if (dangKt > 0) phan.Add($"đang kiểm tra {dangKt} tệp");
            if (hopLe > 0) phan.Add($"{hopLe} hợp lệ ({Module_QuyetDinhThiDua.DinhDangDungLuong(dl)})");
            if (trung > 0) phan.Add($"{trung} trùng (bỏ qua)");
            if (loi > 0) phan.Add($"{loi} lỗi");
            if (daNap > 0) phan.Add($"{daNap} đã nạp");
            _lblTomTat.ForeColor = loi > 0 ? MauLoi : MauPhu;
            _lblTomTat.Text = $"{_cacTep.Count} tệp: " + string.Join(" · ", phan);
        }
        // ===================== NẠP =====================
        private async Task NapAsync()
        {
            if (_dangNap) return;
            var ds = _cacTep.Where(t => t.TrangThai == TrangThai.HopLe).ToList();
            if (ds.Count == 0) return;
            _dangNap = true;
            SetDieuKhien(false);
            _tienDo.Visible = true; _tienDo.TyLe = 0;
            string may = Environment.MachineName, taiKhoan = Module_TaiKhoan.TenTaiKhoan_RAM ?? "";   // ghi vào chỉ mục + nhật ký, không cần ô nhập
            int xong = 0, hong = 0;
            var bamDaNap = new HashSet<string>();
            try
            {
                foreach (var muc in ds)
                {
                    _lblTomTat.ForeColor = MauPhu;
                    _lblTomTat.Text = $"Đang nạp {xong + hong + 1}/{ds.Count}: {Path.GetFileName(muc.DuongDan)}";
                    if (!bamDaNap.Add(muc.Bam))   // 2 tệp giống hệt cùng được kiểm tra song song: giữ tệp đầu
                    {
                        DatTrangThai(muc, TrangThai.Trung, "Trùng tệp vừa nạp - bỏ qua");
                        xong++;
                        _tienDo.TyLe = (double)(xong + hong) / ds.Count;
                        continue;
                    }
                    try
                    {
                        int nam = NamCuaMuc(muc);
                        var qd = await Module_QuyetDinhThiDua.NapAsync(nam, muc.DuongDan, may, taiKhoan);
                        _cacNamDaNap.Add(nam);
                        DatTrangThai(muc, TrangThai.DaNap, $"Đã nạp: năm {nam}, STT {qd.Stt}");
                        xong++;
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine("[Form3_15.NapAsync] " + ex);
                        DatTrangThai(muc, TrangThai.Loi, "Nạp lỗi: " + ex.Message);
                        hong++;
                    }
                    _tienDo.TyLe = (double)(xong + hong) / ds.Count;
                }
            }
            finally
            {
                _dangNap = false;
                SetDieuKhien(true);
                _tienDo.Visible = false;
                SoDaNap += xong;
                CapNhatTomTat();
                _lblTomTat.ForeColor = hong == 0 ? MauTot : MauLoi;
                _lblTomTat.Text = (hong == 0 ? $"Đã nạp {xong} quyết định." : $"Đã nạp {xong} tệp, {hong} tệp lỗi (xem cột kết quả).") + "  " + _lblTomTat.Text;
            }
        }
        private void SetDieuKhien(bool bat)
        {
            _btnChonTep.Enabled = _btnChonThuMuc.Enabled = _btnBo.Enabled = _btnDong.Enabled = bat;
            _cboNam.Enabled = _lvTep.Enabled = bat;
            if (!bat) _btnNap.Enabled = false;
        }
    }
}
