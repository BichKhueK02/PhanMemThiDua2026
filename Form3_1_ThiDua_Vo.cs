namespace PhanMemThiDua2026
{
    //TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026
    public partial class Form3_1_ThiDua_Vo : Form
    {
        // ================= CẤU HÌNH =================
        /// <summary>
        /// Chuyển tab mà dữ liệu form đó vừa tải trong vòng N giây thì KHÔNG tải lại.
        /// Đặt 0 = luôn tải lại (nhưng tải ngầm, không chặn giao diện).
        /// </summary>
        /// <summary>Tạo sẵn các form con còn lại vào RAM sau khi trang đầu đã hiện xong.</summary>
        private const bool NapTruocNen = true;
        private static int _namHeThong => Module_HeThong.LayNamHeThong();   // đọc lúc dùng: đổi năm ở Cài đặt có hiệu lực ngay
        // 🟢 [RAM CACHE]: giữ Instance các Form con đã khởi tạo
        private readonly Dictionary<Type, Form> _subFormCache = new();
        private readonly Dictionary<Type, long> _lanTaiCuoi = new();   // Environment.TickCount64 lần tải xong gần nhất
        private readonly Dictionary<Type, Task> _dangTai = new();      // mỗi form chỉ được tải 1 lần tại 1 thời điểm
        private readonly HashSet<Type> _canTaiLai = new();             // có yêu cầu tải lại khi đang tải dở
        private Form? _activeSubForm;
        private bool _isClosing;
        private bool _daNapTruocNen;
        public bool DaLoadDuLieu { get; private set; }
        public Form3_1_ThiDua_Vo()
        {
            InitializeComponent();
            Module_MenuHoverMo.Gan(menuStrip1, menuStrip2);
            menuStrip1.ImageScalingSize = new Size(22, 22);
            traCuuQuyetDinh_ToolStripMenuItem.Image = Module_BieuTuongTabDuLieu.VeCuonSach(28);
            traCuuQuyetDinh_ToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.SizeToFit;
            Module_MenuHaiCap.DatKieu(quanLyThiDuaNamHienTai_ToolStripMenuItem, quanLyThiDuaNamCu_ToolStripMenuItem, quanLyThiDuaCBCS_ToolStripMenuItem, quanLyThiDuaTapThe_ToolStripMenuItem, false, false);
            Module_MenuHaiCap.ApDungKieuWeb(menuStrip1, menuStrip2);   // tab kiểu web, bỏ các vạch "|"
            Module_BieuTuongNut.ApDung(this);   // biểu tượng nút: Hiện đại = tự vẽ, Cổ điển = ảnh gốc nhúng trong exe
            // Chống giật nháy cho Form cha & Panel chứa
            DoubleBuffered = true;
            typeof(Panel).GetProperty("DoubleBuffered",
                    System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
                ?.SetValue(panelContent, true, null);
            // Trang con nạp trước còn nằm trong kho (chưa từng mở) không phải con của form này: Dispose form cha (đổi chế độ chỉ Dispose,
            // không qua OnFormClosing) không dọn tới => tự hủy ở đây để không nằm lại trong RAM.
            Disposed += (s, e) =>
            {
                foreach (var f in _subFormCache.Values.ToList())
                    if (!f.IsDisposed && Module_KhoGiaoDien.LaTrongKho(f)) { try { f.Dispose(); } catch { } }
            };
        }
        private async void Form3_1_ThiDua_Vo_Load(object? sender, EventArgs e)
        {
            // 1. Lắng nghe sự kiện từ Module_TaiKhoan
            Module_TaiKhoan.OnPhienBanThayDoi += OnPhienBanThayDoiHandler;
            // 2. Cập nhật giao diện lần đầu
            CapNhatGiaoDienTheoPhienBan();
            // 3. Tiêu đề năm hệ thống
            CapNhatNhanNam();
            if (_activeSubForm == null)
            {
                string tieuDeMacDinh = $"Thống kê kết quả phân loại thi đua \"VÌ ANTQ\" năm {_namHeThong}";
                await MoFormAsync<Form3_2_ThiDua_CaNhan>(tieuDeMacDinh);
            }
            // 4. Trang đầu đã xong -> mới nạp dần các trang còn lại (không tranh UI với trang đầu)
            if (NapTruocNen) _ = NapTruocCacFormConAsync();
        }
        // ================= PRELOAD AN TOÀN (gọi từ Form1_5_HeThong_KhungChinh khi Form3_1_ThiDua_Vo còn ẩn, trên luồng UI) =================
        ///// <summary>
        ///// Tạo sẵn trang thống kê (Form3_2_ThiDua_CaNhan) vào RAM cache + tạo handle cho các control con.
        ///// KHÔNG Show, KHÔNG đọc dữ liệu: Form3_2_ThiDua_CaNhan_Load và ReloadData vẫn chạy ở lần mở thật.
        ///// </summary>
        /// <summary>
        /// Nạp dần các form con còn lại, mỗi lần 1 form và nghỉ giữa các lần
        /// để giao diện không bị đứng. Lần bấm menu đầu tiên sẽ không còn phải chờ dựng form.
        /// </summary>
        private async Task NapTruocCacFormConAsync()
        {
            if (_daNapTruocNen) return;
            _daNapTruocNen = true;
            try
            {
                await Task.Delay(300); // để trang đầu hiện hẳn và người dùng có thể thao tác
                bool Dung() => _isClosing || IsDisposed;
                // Kho giao diện chính (5 trang hay dùng) nạp xong rồi mới tới lượt các trang con này: không chen vào lúc vừa đăng nhập
                if (!await Module_NhuongUI.ChoKhoChinhXongAsync(Dung, uuTienKhiDangXem: this)) return;
                var cacBuoc = new List<Func<Task>>();
                if (Module_HoTroLuuDataTheoNamCu.LaPhienBanCBCS())
                    cacBuoc.Add(() => DungVaNapTruocAsync<Form3_3_ThiDua_TapThe>(Dung));
                cacBuoc.Add(() => DungVaNapTruocAsync<Form3_4_ThiDua_CaNhanNamCu>(Dung));
                if (Module_HoTroLuuDataTheoNamCu.LaPhienBanCBCS())
                    cacBuoc.Add(() => DungVaNapTruocAsync<Form3_5_ThiDua_TapTheNamCu>(Dung));
                foreach (var buoc in cacBuoc)
                {
                    if (Dung()) return;
                    // Khối new + InitializeComponent (tới ~240 ms) không chia nhỏ được: chỉ làm khi người dùng đang ở trang
                    // Thống kê và rời tay 0,25 s; xếp hàng chung "lượt nặng" với các bộ dựng sẵn khác
                    using var luot = await Module_NhuongUI.GiuLuotChoTrangConAsync(this, Dung, ranhMs: 250);
                    if (luot == null) return;
                    try { await buoc(); }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine("[Form3_1_ThiDua_Vo.NapTruocNen] " + ex.Message);
                    }
                    await Task.Delay(60);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[Form3_1_ThiDua_Vo.NapTruocNen] " + ex.Message);
            }
        }
        ///// <summary>
        ///// Gọi từ Form1_5_HeThong_KhungChinh khi Form3_1_ThiDua_Vo còn ẩn (sau đăng nhập, lúc người dùng rảnh): dựng Form3_2_ThiDua_CaNhan + nạp sẵn DỮ LIỆU.
        ///// Lần bấm "Thống kê" đầu tiên hiện ngay bảng đã có dữ liệu, không phải chờ nạp. Gọi trên luồng giao diện.
        ///// </summary>
        /// <summary>
        /// Form1_5_HeThong_KhungChinh gọi khi Form3_1_ThiDua_Vo còn trong kho, TRƯỚC khi Show: dựng sẵn trang thống kê (Form3_2_ThiDua_CaNhan) + handle chia lát + khởi tạo lưới.
        /// Không làm bước này thì Form3_1_ThiDua_Vo_Load dựng và Show Form3_2_ThiDua_CaNhan trong một mạch => giao diện đứng hình gần nửa giây.
        /// </summary>
        public async Task DungSanTrangDauAsync(Func<bool> dung)
        {
            bool Dung() => dung() || _isClosing || IsDisposed;
            if (Dung()) return;
            await TaoSanAsync<Form3_2_ThiDua_CaNhan>(Dung);
            if (!await Module_NhuongUI.ChoRanhAsync(Dung, ranhMs: 150, toiDaMs: 2000) && Dung()) return;
            if (LayHoacTaoForm<Form3_2_ThiDua_CaNhan>() is Form3_2_ThiDua_CaNhan f15 && !f15.Visible)
            {
                using (Module_DoHieuNang.Doan("Form3_1_ThiDua_Vo dựng sẵn: Form3_2_ThiDua_CaNhan khởi tạo lưới")) f15.KhoiTaoMotLan();
            }
        }
        /// <summary>
        /// Dựng sẵn 1 trang con (chưa Show). Tạo handle CHIA LÁT thay vì cả cây một mạch (bản cũ chặn UI hàng trăm ms mỗi trang).
        /// Trang được mở giữa chừng (Visible) thì dừng chia lát: Show tự tạo nốt phần còn lại.
        /// </summary>
        private async Task TaoSanAsync<T>(Func<bool> dung) where T : Form, new()
        {
            Form f;
            using (Module_DoHieuNang.Doan($"Form3_1_ThiDua_Vo dựng sẵn: {typeof(T).Name} (new + InitializeComponent)")) f = LayHoacTaoForm<T>();
            if (!f.IsHandleCreated)
                await Module_NhuongUI.TaoHandleTheoLatAsync(f, () => dung() || f.IsDisposed || f.Visible);
        }
        /// <summary>
        /// Trang con của menu hàng 2: dựng sẵn (handle chia lát) rồi chạy trước Load trong kho ẩn (Module_KhoGiaoDien.NapTruocTrangCon).
        /// Lần bấm đầu chỉ còn đổi cha + vẽ. Trang đã từng hiện / đang hiện thì bỏ qua.
        /// </summary>
        private async Task DungVaNapTruocAsync<T>(Func<bool> dung) where T : Form, new()
        {
            Type t = typeof(T);
            bool daCo = _subFormCache.TryGetValue(t, out Form? cu) && cu != null && !cu.IsDisposed;
            if (daCo && (cu!.Visible || _daNapTruocKho.Contains(t) || _lanTaiCuoi.ContainsKey(t))) return;
            await TaoSanAsync<T>(dung);
            if (!_subFormCache.TryGetValue(t, out Form? f) || f == null) return;
            bool ConAn() => !f.IsDisposed && !f.Visible && f.IsHandleCreated && !ReferenceEquals(f, _activeSubForm) && !_lanTaiCuoi.ContainsKey(t);
            if (!ConAn()) return;
            if (!await Module_NhuongUI.ChoRanhAsync(() => dung() || !ConAn(), ranhMs: 150, toiDaMs: 2000) || !ConAn()) return;
            // Chữ ký chụp TRƯỚC khi Load đọc dữ liệu: CSDL / tệp năm cũ đổi sau đó thì lần mở thật tự đọc lại
            _chuKyLanTai[t] = ChuKyDuLieu();
            _lanTaiCuoi[t] = Environment.TickCount64;
            _daNapTruocKho.Add(t);
            using (Module_DoHieuNang.Doan($"Form3_1_ThiDua_Vo dựng sẵn: {t.Name} chạy trước Load trong kho"))
                Module_KhoGiaoDien.NapTruocTrangCon(f, panelContent.ClientSize);
        }
        private readonly HashSet<Type> _daNapTruocKho = new();
        /// <summary>Lấy form từ RAM cache, chưa có thì tạo mới (chưa Show).</summary>
        private Form LayHoacTaoForm<T>() where T : Form, new()
        {
            Type typeT = typeof(T);
            if (_subFormCache.TryGetValue(typeT, out Form? da) && da != null && !da.IsDisposed)
                return da;
            var f = new T
            {
                TopLevel = false,
                FormBorderStyle = FormBorderStyle.None,
                Dock = DockStyle.Fill
            };
            // Form ẩn không được Dock dàn trang: đặt sẵn đúng cỡ để lúc hiện khỏi bố trí lại lần 2
            if (panelContent.ClientSize.Width > 0 && panelContent.ClientSize.Height > 0) f.Bounds = panelContent.ClientRectangle;
            panelContent.Controls.Add(f);   // chưa Show -> vẫn ẩn
            _subFormCache[typeT] = f;
            return f;
        }
        // ================= PHIÊN BẢN =================
        private void OnPhienBanThayDoiHandler(object? sender, EventArgs e)
        {
            if (_isClosing || IsDisposed || !IsHandleCreated) return;
            if (InvokeRequired)
                BeginInvoke(new Action(CapNhatGiaoDienTheoPhienBan));
            else
                CapNhatGiaoDienTheoPhienBan();
        }
        /// <summary>Chữ menu theo năm hệ thống (Form1_5_HeThong_KhungChinh gọi lại khi đổi năm ở Cài đặt).</summary>
        internal void CapNhatNhanNam() => quanLyThiDuaNamHienTai_ToolStripMenuItem.Text = $"Quản lý thi đua năm {_namHeThong}";
        /// <summary>Ẩn/hiện menu tập thể theo phiên bản hiện tại.</summary>
        private void CapNhatGiaoDienTheoPhienBan()
        {
            bool laCBCS = Module_HoTroLuuDataTheoNamCu.LaPhienBanCBCS();
            // Vỏ này không bị hủy khi đổi chế độ => đặt lại chữ mỗi lần (Designer: "Thi đua CBCS")
            quanLyThiDuaCBCS_ToolStripMenuItem.Text = laCBCS ? "Thi đua CBCS" : $"Thi đua {Module_TaiKhoan.TenTB_Thuong}";
            quanLyThiDuaTapThe_ToolStripMenuItem.Available = laCBCS;
            traCuuQuyetDinh_ToolStripMenuItem.Available = laCBCS;   // quyết định thi đua chỉ dùng cho CBCS
            // Đang mở trang tập thể / tra cứu quyết định (chỉ CBCS) mà đổi sang Tân binh / Học viên => đưa về trang thống kê cá nhân
            if (!laCBCS && _activeSubForm is Form3_3_ThiDua_TapThe or Form3_5_ThiDua_TapTheNamCu or Form3_14_ThiDua_QuanLyQuyetDinh)
                _ = MoFormAsync<Form3_2_ThiDua_CaNhan>($"Thống kê kết quả phân loại thi đua \"VÌ ANTQ\" năm {_namHeThong}");
        }
        // ================= ĐÓNG FORM & DỌN RAM =================
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            // Có form/handler khác huỷ việc đóng -> KHÔNG được dọn dẹp, giữ nguyên trạng thái
            if (e.Cancel) return;
            _isClosing = true;
            Module_TaiKhoan.OnPhienBanThayDoi -= OnPhienBanThayDoiHandler;
            _activeSubForm = null;
            foreach (var subForm in _subFormCache.Values.ToList())
            {
                try
                {
                    if (subForm.IsDisposed) continue;
                    if (!panelContent.IsDisposed && panelContent.Controls.Contains(subForm))
                        panelContent.Controls.Remove(subForm);
                    subForm.Close();
                    subForm.Dispose();
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("[Form3_1_ThiDua_Vo.Dispose con] " + ex.Message);
                }
            }
            _subFormCache.Clear();
            _lanTaiCuoi.Clear();
            _canTaiLai.Clear();
        }
        // ================= CHUYỂN FORM CON =================
        /// <summary>
        /// Chuyển form: HIỆN NGAY từ RAM (đồng bộ, không await), sau đó mới tải dữ liệu ngầm.
        /// Bấm lại đúng tab đang mở = làm mới dữ liệu tab đó.
        /// </summary>
        private async Task MoFormAsync<T>(string tieuDeForm) where T : Form, new()
        {
            if (_isClosing || IsDisposed) return;
            Form target;
            bool dangMoSan = _activeSubForm != null && !_activeSubForm.IsDisposed
                             && _activeSubForm.GetType() == typeof(T);
            try
            {
                target = dangMoSan ? _activeSubForm! : ChuyenSang<T>(tieuDeForm);
            }
            catch (Exception ex)
            {
                DaLoadDuLieu = false;
                System.Diagnostics.Debug.WriteLine($"[Lỗi mở Form con]: {ex.Message}");
                MessageBox.Show($"Lỗi khi mở giao diện:\n{ex.Message}", "Lỗi hệ thống",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            // Form đã hiện trên màn hình, giờ mới tải dữ liệu (không giữ khoá, không chặn chuyển tab khác)
            await TaiDuLieuAsync(target, ep: dangMoSan);
        }
        /// <summary>Phần đồng bộ: gỡ form cũ, hiện form mới, vẽ ngay.</summary>
        private Form ChuyenSang<T>(string tieuDeForm) where T : Form, new()
        {
            Form target = LayHoacTaoForm<T>();
            Module_KhoGiaoDien.DuaVeVungChua(target, panelContent);   // trang đã chạy trước Load trong kho: đổi cha (đang ẩn, chưa vẽ)
            Form? formCu = (_activeSubForm != null && !_activeSubForm.IsDisposed) ? _activeSubForm : null;
            Module_HeThong.TamDungVe(panelContent);   // khóa vẽ: trang mới + ẩn trang cũ hiện ra trong 1 lượt, không chớp
            panelContent.SuspendLayout();
            try
            {
                _activeSubForm = target;
                CapNhatKieuMenu(typeof(T));
                target.BringToFront();
                Module_KhoGiaoDien.ShowTrongKho(target);   // = Show(); nằm trong kho ẩn thì vẫn chạy Load
                // Ẩn form cũ SAU khi form mới đã hiện (tránh 1 khung hình nền trống, không Dispose)
                if (formCu != null && formCu != target) formCu.Hide();
            }
            finally
            {
                panelContent.ResumeLayout(true);   // chỉ layout 1 lần
                Module_HeThong.TiepTucVe(panelContent);
            }
            CapNhatTieuDeFormChinh(tieuDeForm);
            target.Update();   // vẽ ngay trước khi bắt đầu tải dữ liệu
            return target;
        }
        // ================= TẢI DỮ LIỆU =================
        private Task TaiDuLieuAsync(Form form, bool ep)
        {
            Type t = form.GetType();
            // Đang tải dở: không chạy song song 2 lần trên cùng 1 form (tránh hỏng lưới/dữ liệu)
            if (_dangTai.TryGetValue(t, out Task? dangChay))
            {
                if (ep) _canTaiLai.Add(t);   // tải xong sẽ tải thêm 1 vòng nữa
                return dangChay;
            }
            // Dữ liệu còn tươi (vừa tải, hoặc CSDL không đổi kể từ lần tải trước) -> khỏi tải lại
            // Chỉ coi là "tươi" khi CSDL KHÔNG đổi (so chữ ký, < 1 ms). Bản cũ còn coi "vừa tải < 10 giây" là tươi dù CSDL đã đổi:
            // xóa/sửa ở Form2_2_PhanLoai_DanhSach rồi quay lại Form3_2_ThiDua_CaNhan ngay thì vẫn thấy tình trạng cũ (Form4_1_KhenThuong_Vo đã sửa tương tự).
            if (!ep && _lanTaiCuoi.TryGetValue(t, out long truoc) && DuLieuChuaDoi(t, truoc))
            {
                if (form == _activeSubForm) DaLoadDuLieu = true;
                return Task.CompletedTask;
            }
            Task job = ChayTaiAsync(form, t);
            if (!job.IsCompleted) _dangTai[t] = job;
            return job;
        }
        private async Task ChayTaiAsync(Form form, Type t)
        {
            bool loi = false;
            if (form == _activeSubForm) DaLoadDuLieu = false;
            try
            {
                do
                {
                    _canTaiLai.Remove(t);
                    Form3_2_ThiDua_CaNhan.NK($"Form3_1_ThiDua_Vo: tải {t.Name} BẮT ĐẦU");
                    await GoiReloadAsync(form);
                    Form3_2_ThiDua_CaNhan.NK($"Form3_1_ThiDua_Vo: tải {t.Name} XONG");
                    _lanTaiCuoi[t] = Environment.TickCount64;
                    _chuKyLanTai[t] = ChuKyDuLieu();   // chụp SAU khi tải (bản thân lần tải có thể đồng bộ/ghi CSDL)
                }
                while (_canTaiLai.Contains(t) && !_isClosing && !form.IsDisposed);
            }
            catch (Exception ex)
            {
                loi = true;
                Form3_2_ThiDua_CaNhan.NK($"Form3_1_ThiDua_Vo: tải {t.Name} LỖI: {ex}");
                _lanTaiCuoi.Remove(t);
                System.Diagnostics.Debug.WriteLine($"[Lỗi tải dữ liệu {t.Name}]: {ex.Message}");
                if (!_isClosing && !IsDisposed)
                {
                    MessageBox.Show($"Lỗi tải lại dữ liệu:\n{ex.Message}", "Lỗi hệ thống",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            finally
            {
                _canTaiLai.Remove(t);
                _dangTai.Remove(t);
                if (!_isClosing && form == _activeSubForm) DaLoadDuLieu = !loi;
            }
        }
        private readonly Dictionary<Type, string> _chuKyLanTai = new();
        private bool DuLieuChuaDoi(Type t, long lanTai) => Module_HeThong.DuLieuChuaDoi(_chuKyLanTai, t, lanTai, ChuKyDuLieu);
        /// <summary>
        /// Chữ ký csdl1/2/4 + các tệp năm cũ (LuuTruThiDua_LichSu\*.db kèm -wal). Form3_4_ThiDua_CaNhanNamCu xóa/sửa bảng trong tệp năm cũ không chạm
        /// csdl nào => trước đây Form3_5_ThiDua_TapTheNamCu (cùng tệp, bảng tập thể) bị coi là "còn tươi" và không tự nạp lại khi quay về.
        /// </summary>
        private static string ChuKyDuLieu()
        {
            var sb = new System.Text.StringBuilder(Module_ChuKyCSDL.Lay());
            try
            {
                string dir = Module_DanduongGPS.ThuMucLichSuThiDua;
                if (Directory.Exists(dir))
                    foreach (string f in Directory.GetFiles(dir, "*.db").OrderBy(x => x, StringComparer.OrdinalIgnoreCase))
                        sb.Append('|').Append(Path.GetFileName(f)).Append(':').Append(Module_BoLocKhenThuong.DauVetTep(f));
            }
            catch { sb.Append("|?"); }
            return sb.ToString();
        }
        /// <summary>Đang có lượt tải nào của tab đang mở thì chờ lượt đó; chưa tải / dữ liệu cũ thì tải. Không bao giờ tải chồng.</summary>
        public Task DamBaoDaTaiAsync()
        {
            if (_isClosing || IsDisposed || _activeSubForm == null || _activeSubForm.IsDisposed) return Task.CompletedTask;
            return TaiDuLieuAsync(_activeSubForm, ep: false);
        }
        /// <summary>Mỗi form con có hàm reload riêng - gom về 1 chỗ.</summary>
        private static Task GoiReloadAsync(Form f) => f switch
        {
            Form3_2_ThiDua_CaNhan f15 => f15.ReloadData(),
            Form3_5_ThiDua_TapTheNamCu f59 => f59.ReloadDataAsync(),
            Form3_14_ThiDua_QuanLyQuyetDinh f14 => f14.LamMoiAsync(),
            // Form3_3_ThiDua_TapThe, Form3_4_ThiDua_CaNhanNamCu: giữ nguyên như cũ (không reload ở đây)
            _ => Task.CompletedTask
        };
        /// <summary>
        /// Gọi từ bên ngoài khi dữ liệu thay đổi: tải lại ngay tab đang mở,
        /// các tab khác tự làm mới ở lần mở kế tiếp.
        /// </summary>
        public async Task ReloadDuLieu()
        {
            if (_isClosing || IsDisposed) return;
            _lanTaiCuoi.Clear();
            if (_activeSubForm != null && !_activeSubForm.IsDisposed)
            {
                await TaiDuLieuAsync(_activeSubForm, ep: true);
            }
        }
        private void CapNhatTieuDeFormChinh(string tieuDe)
        {
            if (_isClosing) return;
            // đang nạp sẵn trong kho / đang ẩn (đổi chế độ ở Cài đặt): không đổi tiêu đề trang người dùng đang xem
            if (!Visible || Module_KhoGiaoDien.LaTrongKho(this)) return;
            var frmChinh = Application.OpenForms.OfType<Form1_5_HeThong_KhungChinh>().FirstOrDefault();
            if (frmChinh != null && !frmChinh.IsDisposed)
            {
                frmChinh.CapNhatTieuDe(tieuDe);
            }
        }
        // ================= MENU 2 CẤP =================
        // Cấp 1: Năm hiện tại | Năm cũ.  Cấp 2: CBCS | Tập thể.  Bấm cấp 1 = mở cùng loại trang (CBCS/Tập thể) ở nhóm năm kia.
        private bool _dangNamCu;
        private bool _dangTapThe;
        /// <summary>Đặt kiểu "tab" cho 2 thanh theo trang vừa mở.</summary>
        private void CapNhatKieuMenu(Type t)
        {
            bool laTraCuu = t == typeof(Form3_14_ThiDua_QuanLyQuyetDinh);
            menuStrip2.Visible = !laTraCuu;   // tab tra cứu quyết định không có cấp 2
            if (laTraCuu)
            {
                Module_MenuHaiCap.DatKieuCap1(quanLyThiDuaNamHienTai_ToolStripMenuItem, false);
                Module_MenuHaiCap.DatKieuCap1(quanLyThiDuaNamCu_ToolStripMenuItem, false);
                Module_MenuHaiCap.DatKieuCap1(traCuuQuyetDinh_ToolStripMenuItem, true);
                return;   // giữ nguyên _dangNamCu/_dangTapThe để bấm lại cấp 1 mở đúng loại trang trước đó
            }
            Module_MenuHaiCap.DatKieuCap1(traCuuQuyetDinh_ToolStripMenuItem, false);
            _dangNamCu = t == typeof(Form3_4_ThiDua_CaNhanNamCu) || t == typeof(Form3_5_ThiDua_TapTheNamCu);
            _dangTapThe = t == typeof(Form3_3_ThiDua_TapThe) || t == typeof(Form3_5_ThiDua_TapTheNamCu);
            Module_MenuHaiCap.DatKieu(quanLyThiDuaNamHienTai_ToolStripMenuItem, quanLyThiDuaNamCu_ToolStripMenuItem,
                quanLyThiDuaCBCS_ToolStripMenuItem, quanLyThiDuaTapThe_ToolStripMenuItem, _dangNamCu, _dangTapThe);
        }
        private Task MoTrangAsync(bool namCu, bool tapThe)
        {
            if (_isClosing) return Task.CompletedTask;
            if (tapThe && !Module_HoTroLuuDataTheoNamCu.LaPhienBanCBCS()) tapThe = false;   // tập thể chỉ có ở phiên bản CBCS
            if (!namCu)
            {
                return tapThe
                    ? MoFormAsync<Form3_3_ThiDua_TapThe>($"Trang thống kê kết quả phân loại thi đua tập thể phong trào \"VÌ ANTQ\" năm {_namHeThong}")
                    : MoFormAsync<Form3_2_ThiDua_CaNhan>($"Trang thống kê kết quả phân loại thi đua CBCS phong trào \"VÌ ANTQ\" năm {_namHeThong}");
            }
            return tapThe
                ? MoFormAsync<Form3_5_ThiDua_TapTheNamCu>("Trang thống kê kết quả phân loại thi đua tập thể năm cũ")
                : MoFormAsync<Form3_4_ThiDua_CaNhanNamCu>("Trang thống kê kết quả phân loại thi đua CBCS năm cũ");
        }
        private async void traCuuQuyetDinh_ToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            if (_isClosing) return;
            await MoFormAsync<Form3_14_ThiDua_QuanLyQuyetDinh>("Tra cứu quyết định thi đua các năm");
        }
        private async void quanLyThiDuaNamHienTai_ToolStripMenuItem_Click(object? sender, EventArgs e) => await MoTrangAsync(false, _dangTapThe);
        private async void quanLyThiDuaNamCu_ToolStripMenuItem_Click(object? sender, EventArgs e) => await MoTrangAsync(true, _dangTapThe);
        private async void quanLyThiDuaCBCS_ToolStripMenuItem_Click(object? sender, EventArgs e) => await MoTrangAsync(_dangNamCu, false);
        private async void quanLyThiDuaTapThe_ToolStripMenuItem_Click(object? sender, EventArgs e) => await MoTrangAsync(_dangNamCu, true);
    }
}
