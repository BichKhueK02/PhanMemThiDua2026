///Phiên bản 5 - Tối ưu mở form tức thì
///
using Krypton.Toolkit;
using Microsoft.Data.Sqlite;
using System.Data;
using System.Diagnostics;
using System.Reflection;
using System.Text;
namespace PhanMemThiDua2026
{
    //TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026
    public partial class Form2_3_PhanLoai_NhapCBCS : Form
    {
        //  NGUYÊN TẮC THIẾT KẾ PHIÊN BẢN 5
        //  1. Luồng UI chỉ làm việc nhẹ: dựng bố cục sẵn lúc form còn ẩn, gán dữ liệu đã chuẩn bị.
        //  2. Mọi việc nặng (đọc CSDL, giải mã AES, ghi CSDL) chạy NỀN.
        //  3. Dữ liệu lên lưới ngay khi đọc + giải mã xong; việc ghi lại bảng DanhSach_Nhap chạy song song phía sau.
        //  4. Mọi lệnh ghi CSDL đi qua MỘT hàng đợi tuần tự (_chuoiGhiDb) -> không tranh chấp, không chặn UI.
        //  5. Di chuyển lên/xuống cập nhật RAM tức thì (như web), CSDL ghi nền sau.
        //  6. Việc phụ (tooltip, menu chuột phải) hoãn tới sau khi form đã hiện + có dữ liệu.
        private readonly string _csdl2Path = Module_DanduongGPS.DuongDanCSDL2;
        private readonly string _connectionString;
        // Bảng dữ liệu làm việc trong RAM (DefaultView luôn sắp theo STT)
        private DataTable? _dtGoc;
        //private int _currentSelectedID = 0;
        private bool _dangXuLyHuongDan = false;
        private bool _coThayDoiDuLieu = false;
        //private string _ketQuaDongBo = string.Empty;
        // ===== Trạng thái =====
        private bool _daNapXong = false;           // dữ liệu đã lên lưới
        private bool _dangLamMoi = false;          // chống bấm "Làm mới" chồng nhau
        private bool _dangThem = false;            // đang thêm mới (khóa di chuyển / làm mới trong lúc đó)
        private HashSet<string>? _soHieuGocCache;  // Số hiệu (đã giải mã) của bảng DanhSach
        // Chế độ lúc mở form. Bảng nhập tạm được chép từ danh sách của chế độ này nên cũng chỉ được ghi trả về đúng danh sách đó,
        // kể cả khi lượt ghi nền chạy sau lúc người dùng đã đổi chế độ.
        private readonly CheDoDoiTuong _cheDo = Module_CheDoDoiTuong.Hien;
        private string BangGoc => Module_CheDoDoiTuong.DanhSach(_cheDo);
        private Task<HashSet<string>>? _maDaDung;  // mã tạm từng gắn với thi đua, khen thưởng, Ba nhất (chỉ Tân binh / Học viên)
        private System.Windows.Forms.Timer? _timerLoc; // Debounce ô tìm kiếm
        private Task? _taskKhoiTao;                // KhoiTaoAsync chỉ chạy đúng 1 lần
        private bool _luoiDaDinhDang;              // lưới chỉ dựng cột 1 lần
        private bool? _laTanBinhCache;             // phiên bản phần mềm không đổi trong 1 lần mở form
        private static bool? _laTanBinhLanTruoc;   // nhớ giữa các lần mở -> đặt tiêu đề đúng ngay khi hiện
        private bool _viecPhuDaLenLich;
        private Queue<Control>? _hangDoiHandle;
        private bool _daEpBoCuc;
        // ===== Hàng đợi ghi CSDL tuần tự (nền) =====
        private Task _chuoiGhiDb = Task.CompletedTask;
        private volatile bool _bangNhapHong;
        private string _loiBangNhap = string.Empty;
        // ===== Tài nguyên dùng chung giữa các lần mở form (không tạo lại, không rò GDI) =====
        private static Font? _fontChu;
        private static Font? _fontTieuDeBold;
        private static Font? _fontStt;
        private const string SapXepMacDinh = "STT ASC, ID ASC";
        // Bật true để giải mã AES song song CHỈ KHI Module_BaoMatAES.GiaiMa đã được kiểm tra an toàn đa luồng.
        private const bool GIAI_MA_SONG_SONG = false;
        // Đặt true nếu thấy form chớp khi kéo/đổi kích thước (WS_EX_COMPOSITED làm vẽ chậm hơn nhiều với Krypton).
        private static readonly bool BatDoubleBufferToanCay = false;
        private static readonly PropertyInfo? _piDoubleBuffered =
            typeof(Control).GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic);
        protected override CreateParams CreateParams
        {
            get
            {
                var cp = base.CreateParams;
                if (BatDoubleBufferToanCay) cp.ExStyle |= 0x02000000; // WS_EX_COMPOSITED (mặc định TẮT: gây giật với Krypton)
                return cp;
            }
        }
        public Form2_3_PhanLoai_NhapCBCS()
        {
            var swKhoiTao = Stopwatch.StartNew();
            InitializeComponent();
            Module_BieuTuongNut.ApDung(this);   // biểu tượng nút: Hiện đại = tự vẽ, Cổ điển = ảnh gốc nhúng trong exe
            BatDoubleBufferNhapCBCS();
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            _connectionString = Module_KetNoiCSDL.ChuoiKetNoi(_csdl2Path);
            DangKyCacSuKien();
            TaoBoLocGhiChu();   // phải trước module web: module định cột + bo tròn cả combo này
            CuaSo_KhoiTaoStatusStrip();
            DinhDangDataGridViewHienDai();   // dựng cột + giao diện lưới đúng 1 lần ngay từ đầu (lúc form còn ẩn)
            KhoiTaoKeoThaDong();
            Module_GiaoDien_2_3_PhanLoai_NhapCBCS.ApDung(this);   // giao diện kiểu trang web (thẻ bo góc, nút, ô nhập, lưới)
        }
        // ===== Ô lọc Ghi chú (tạo bằng code), đứng bên phải ô Đơn vị =====
        // Tên trường giữ cố định: Module_GiaoDien_2_3_PhanLoai_NhapCBCS lấy theo tên bằng reflection.
        private ComboBox comboBox_LocGhiChu = null!;
        private Label label_LocGhiChu = null!;
        private const string CotGhiChuLoc = "__GhiChuLoc";   // ghi chú đã chuẩn hóa, cột ẩn để RowFilter

        private void TaoBoLocGhiChu()
        {
            var t5 = tableLayoutPanel5;
            label_LocGhiChu = new Label
            {
                Name = "label_LocGhiChu",
                Text = Module_HeThong.TieuDeCot.GhiChu,
                AutoSize = true,
                Anchor = AnchorStyles.Right,
                Font = label4.Font,
                ForeColor = label4.ForeColor,
                Margin = label4.Margin
            };
            comboBox_LocGhiChu = new ComboBox
            {
                Name = "comboBox_LocGhiChu",
                DropDownStyle = ComboBoxStyle.DropDownList,
                FormattingEnabled = true,
                Anchor = AnchorStyles.Left | AnchorStyles.Right,
                Font = comboBox_TimKiemDonVi.Font,
                Margin = comboBox_TimKiemDonVi.Margin,
                TabIndex = comboBox_TimKiemDonVi.TabIndex + 1
            };
            comboBox_LocGhiChu.Items.Add(Module_HeThong.Tat_Ca);
            comboBox_LocGhiChu.SelectedIndex = 0;

            t5.SuspendLayout();
            try
            {
                // [Họ tên | ô | Đơn vị | combo | Ghi chú | combo | nút làm mới]
                t5.ColumnCount = 7;
                while (t5.ColumnStyles.Count < 7) t5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
                t5.SetColumn(kryptonButton_LamMoiCacOTimKiem, 6);
                t5.Controls.Add(label_LocGhiChu, 4, 0);
                t5.Controls.Add(comboBox_LocGhiChu, 5, 0);
            }
            finally { t5.ResumeLayout(false); }
        }

        private static void DamBaoCotGhiChuLoc(DataTable dt)
        {
            if (dt.Columns.Contains(CotGhiChuLoc) || !dt.Columns.Contains("GhiChu")) return;
            var cot = dt.Columns.Add(CotGhiChuLoc, typeof(string));
            cot.ColumnMapping = MappingType.Hidden;
            foreach (DataRow r in dt.Rows)
                r[cot] = BoLocDanhSach.ChuanGhiChu(r["GhiChu"]?.ToString());
        }

        // ===== GHI NGẦM VÀO DANH SÁCH GỐC + LÀM MỚI FORM6 NGAY TRONG RAM =====
        // Mỗi lần thêm / di chuyển: chờ ngưng thao tác một nhịp rồi ghi DanhSach (nền) và nạp lại Form2_2_PhanLoai_DanhSach khi nó còn ẩn.
        // Lúc đóng trang, Form2_2_PhanLoai_DanhSach đã mới sẵn -> không còn cảnh hiện dữ liệu cũ rồi mới tải lại.
        private System.Windows.Forms.Timer? _timerDongBo;
        private bool _form6CanNapLai;
        private Task _luotNapPhanLoai = Task.CompletedTask;
        private bool _dangDong;

        private void DanhDauThayDoi()
        {
            _coThayDoiDuLieu = true;
            if (_timerDongBo == null)
            {
                _timerDongBo = new System.Windows.Forms.Timer { Interval = 800 };
                _timerDongBo.Tick += async (s, e) => await DongBoVaLamMoiPhanLoaiAsync();
            }
            _timerDongBo.Stop();
            _timerDongBo.Start();
        }

        /// <summary>Ghi phần chưa ghi vào danh sách gốc rồi nạp lại Form2_2_PhanLoai_DanhSach. Gọi từ luồng giao diện.</summary>
        private async Task DongBoVaLamMoiPhanLoaiAsync()
        {
            _timerDongBo?.Stop();
            if (_coThayDoiDuLieu && !_bangNhapHong)
            {
                _coThayDoiDuLieu = false;
                try
                {
                    await XepHangGhiDb(() => DongBoDuLieuSangDanhSachGoc());   // sau mọi lệnh ghi bảng nhập đang chờ
                    _form6CanNapLai = true;
                }
                catch (Exception ex)
                {
                    _coThayDoiDuLieu = true;   // để lần sau (hoặc lúc đóng trang) ghi lại
                    MessageBox.Show($"Lỗi tự động đồng bộ dữ liệu:\n{ex.Message}", "Cảnh báo CSDL",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            await NapLaiPhanLoaiNeuCanAsync();
        }

        /// <summary>Nạp lại Form2_2_PhanLoai_DanhSach nếu danh sách gốc đã đổi; các lời gọi chồng nhau xếp nối tiếp.</summary>
        private Task NapLaiPhanLoaiNeuCanAsync()
        {
            var truoc = _luotNapPhanLoai;
            return _luotNapPhanLoai = ChayAsync();

            async Task ChayAsync()
            {
                try
                {
                    await truoc;
                    if (!_form6CanNapLai) return;
                    _form6CanNapLai = false;
                    var frm6 = TimPhanLoaiDangMo();
                    if (frm6 == null)
                    {
                        Module_DataCache.Clear(); // không có Form2_2_PhanLoai_DanhSach thì vẫn phải bỏ cache cũ cho các form khác
                        return;
                    }
                    await frm6.NapLaiSauKhiNhapCBCSDongAsync();
                    frm6.DaLoadDuLieu = true;
                }
                catch (Exception ex)
                {
                    Debug.WriteLine("Lỗi reload Form2_2_PhanLoai_DanhSach từ Form2_3_PhanLoai_NhapCBCS: " + ex.Message);
                }
            }
        }

        //  DOUBLE BUFFER / FONT
        private void BatDoubleBufferNhapCBCS()
        {
            try
            {
                DoubleBuffered = true;
                BatDoubleBufferDeQuyNhapCBCS(this);
            }
            catch { }
        }
        private static void BatDoubleBufferDeQuyNhapCBCS(Control cha)
        {
            foreach (Control c in cha.Controls)
            {
                if (c is TableLayoutPanel || c is GroupBox || c is DataGridView)
                {
                    try { _piDoubleBuffered?.SetValue(c, true); } catch { }
                }
                if (c.HasChildren) BatDoubleBufferDeQuyNhapCBCS(c);
            }
        }
        private static Font LayFontChu() =>
            _fontChu ??= new Font(Module_HeThong.TenFontHeThong, 9.75F, FontStyle.Regular, GraphicsUnit.Point);
        private static Font LayFontTieuDeBold() =>
            _fontTieuDeBold ??= new Font(Module_HeThong.TenFontHeThong, 9.75F, FontStyle.Bold, GraphicsUnit.Point);
        private static Font LayFontStt() =>
            _fontStt ??= new Font(Module_HeThong.TenFontHeThong, 9F, FontStyle.Regular, GraphicsUnit.Point);
        /// <summary>Gom nhóm đăng ký toàn bộ sự kiện của Form</summary>
        private void DangKyCacSuKien()
        {
            Shown -= Form2_3_PhanLoai_NhapCBCS_Shown;
            Shown += Form2_3_PhanLoai_NhapCBCS_Shown;
            FormClosed -= Form2_3_PhanLoai_NhapCBCS_FormClosed;
            FormClosed += Form2_3_PhanLoai_NhapCBCS_FormClosed;
            textBox_SoHieu.KeyPress -= textBox_SoHieu_KeyPress;
            textBox_SoHieu.KeyPress += textBox_SoHieu_KeyPress;
            textBox_SoHieu.Leave -= textBox_SoHieu_Leave;
            textBox_SoHieu.Leave += textBox_SoHieu_Leave;
            kryptonDataGridView1.CellClick -= KryptonDataGridView1_CellClick;
            kryptonDataGridView1.CellClick += KryptonDataGridView1_CellClick;
            kryptonDataGridView1.DataError += (s, ev) => { ev.ThrowException = false; };
        }
        // Yêu mèo cam - Lê Trung Kiên
        private bool KiemTraLaTanBinh()
        {
            return _laTanBinhCache ??= Module_CheDoDoiTuong.LaNhomTuan(_cheDo);
        }
        //  KHỞI TẠO / NẠP DỮ LIỆU
        private async void Form2_3_PhanLoai_NhapCBCS_Load(object sender, EventArgs e)
        {
            try
            {
                // Đã biết phiên bản từ lần mở trước -> đặt tiêu đề đúng ngay, khỏi nhấp nháy chữ mặc định
                if (_laTanBinhLanTruoc is bool b) ApDungNhanTheoPhienBan(b);
                await KhoiTaoAsync();
            }
            catch (Exception ex)
            {
                if (!IsDisposed)
                    MessageBox.Show($"Lỗi khi khởi tạo dữ liệu Form: {ex.Message}", "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        /// <summary>Chuẩn bị dữ liệu + giao diện của form (an toàn khi gọi nhiều lần: chỉ chạy 1 lần).</summary>     
        public Task KhoiTaoAsync() => _taskKhoiTao ??= KhoiTaoNoiBoAsync();
        private sealed class GoiDuLieuKhoiTao
        {
            public DataTable Bang = new DataTable();
            public string[] ChucVu = Array.Empty<string>();
            public string[] DonVi = Array.Empty<string>();
            public bool? LaTanBinh;
            public string? LoiChucVu;
            public Task GhiBangNhap = Task.CompletedTask;
        }
        private async Task KhoiTaoNoiBoAsync()
        {
            try
            {
                var sw = Stopwatch.StartNew();
                toolStripStatusLabel1.Text = "Đang tải dữ liệu...";
                // 1. Việc nặng (đọc, giải mã AES, dựng bảng RAM, khởi động ghi bảng nhập) chạy NỀN
                GoiDuLieuKhoiTao goi = await Task.Run(NapDuLieuNen);
                if (IsDisposed || Disposing) return;
                sw.Restart();
                // 2. Việc nhẹ trên luồng UI
                _chuoiGhiDb = goi.GhiBangNhap;
                _ = goi.GhiBangNhap.ContinueWith(_ =>
                {
                    if (_bangNhapHong && !IsDisposed && IsHandleCreated)
                        BeginInvoke(new Action(() => MessageBox.Show(
                            "Không thể chuẩn bị bảng nhập tạm.\n\nChi tiết: " + _loiBangNhap,
                            "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error)));
                }, CancellationToken.None, TaskContinuationOptions.None, TaskScheduler.Default);
                if (goi.LaTanBinh.HasValue)
                {
                    _laTanBinhCache = goi.LaTanBinh;
                    _laTanBinhLanTruoc = goi.LaTanBinh;
                }
                ApDungNhanTheoPhienBan(KiemTraLaTanBinh());
                DoDuLieuLenCacCombo(goi);
                long tCombo = sw.ElapsedMilliseconds;
                GanDuLieuLenGrid(goi.Bang);
                long tLuoi = sw.ElapsedMilliseconds - tCombo;
                CapNhatThanhTrangThaiStatusStrip(goi.Bang.DefaultView.Count);
                if (!IsHandleCreated) TaoHandleDeQuy(this);
                GanSuKienToanCuc();           // gắn sự kiện lọc SAU CÙNG để lúc nạp không kích hoạt lọc thừa
                _daNapXong = true;
                ApDungBoLoc();                // nạp danh sách cho ô lọc Ghi chú
                ThuLenLichViecPhu();
                if (KiemTraLaTanBinh()) _maDaDung ??= Task.Run(DocMaDaDung);   // đọc sẵn ở nền, không bắt lưới chờ
                if (goi.LoiChucVu != null)
                {
                    MessageBox.Show(
                        $"Không thể tải danh sách chức vụ.\n\nChi tiết: {goi.LoiChucVu}",
                        "Lỗi tải dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            finally
            {
                _daNapXong = true;
            }
        }
        /// <summary>Chạy ở luồng nền: KHÔNG được đụng tới control giao diện.</summary>
        private GoiDuLieuKhoiTao NapDuLieuNen()
        {
            var goi = new GoiDuLieuKhoiTao();
            goi.LaTanBinh = Module_CheDoDoiTuong.LaNhomTuan(_cheDo);
            List<object[]> dong = DocVaGiaiMaDanhSachGoc(out string[] chucVu, out string? loiChucVu);
            goi.ChucVu = chucVu;
            goi.LoiChucVu = loiChucVu;
            try
            {
                goi.DonVi = (Module_DonVi.LayDanhSachDonViUuTienArray() ?? Array.Empty<string>())
                    .Where(s => !string.IsNullOrWhiteSpace(s))
                    .Select(s => s.Trim())
                    .ToArray();
            }
            catch { goi.DonVi = Array.Empty<string>(); }
            goi.Bang = DungBangTuDong(dong);   // lưới nhận dữ liệu NGAY, không chờ ghi CSDL
            goi.GhiBangNhap = Task.Run(() => GhiLaiBangNhap(dong)); // ghi DanhSach_Nhap song song phía sau
            return goi;
        }
        private const string ScriptTaoBangNhap = @"
                CREATE TABLE IF NOT EXISTS ""DanhSach_Nhap"" (
                    ""ID""              INTEGER,
                    ""STT""             INTEGER NOT NULL DEFAULT 0,
                    ""HoVaTen""         TEXT NOT NULL,
                    ""SoHieu""          TEXT NOT NULL,
                    ""NamSinh""         TEXT NOT NULL,
                    ""QueQuan""         TEXT,
                    ""NgayVaoCAND""     TEXT,
                    ""CapBac""          TEXT,
                    ""ChucVu""          TEXT,
                    ""DonVi""           TEXT,
                    ""PhanLoai""        TEXT,
                    ""GhiChu""          TEXT,
                    ""ThuTuSapXep""     INTEGER NOT NULL DEFAULT 0,
                    ""ThoiGianTao""     TEXT NOT NULL,
                    ""ThoiGianCapNhat"" TEXT,
                    PRIMARY KEY(""ID"" AUTOINCREMENT)
                );";
        /// <summary>
        /// Đọc DanhSach + DanhSach_ChucVu bằng MỘT kết nối, giải mã mỗi chuỗi mã hóa khác nhau đúng 1 lần.
        /// Trả về các dòng đã giải mã: [0]=STT(int), [1..10]=HoVaTen,SoHieu,NamSinh,QueQuan,NgayVaoCAND,CapBac,ChucVu,DonVi,PhanLoai,GhiChu
        /// </summary>
        private List<object[]> DocVaGiaiMaDanhSachGoc(out string[] chucVu, out string? loiChucVu)
        {
            const int SoCot = 10;
            chucVu = Array.Empty<string>();
            loiChucVu = null;
            var raw = new List<(int Stt, string[] Cot)>();
            var cvRaw = new List<string>();
            using (var conn = new SqliteConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new SqliteCommand(
                    $"SELECT STT, HoVaTen, SoHieu, NamSinh, QueQuan, NgayVaoCAND, CapBac, ChucVu, DonVi, PhanLoai, GhiChu FROM {BangGoc} ORDER BY STT;", conn))
                using (var rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        int stt = rd.IsDBNull(0) ? 0 : rd.GetInt32(0);
                        var cot = new string[SoCot];
                        for (int i = 0; i < SoCot; i++)
                            cot[i] = rd.IsDBNull(i + 1) ? string.Empty : (Convert.ToString(rd.GetValue(i + 1)) ?? string.Empty);
                        raw.Add((stt, cot));
                    }
                }
                try
                {
                    using var cmdCv = new SqliteCommand("""
                        SELECT Ten_ChucVu
                        FROM DanhSach_ChucVu
                        WHERE Ten_ChucVu IS NOT NULL
                          AND TRIM(Ten_ChucVu) <> ''
                        ORDER BY ID ASC;
                        """, conn);
                    using var rdCv = cmdCv.ExecuteReader();
                    while (rdCv.Read())
                        cvRaw.Add(rdCv.IsDBNull(0) ? string.Empty : (Convert.ToString(rdCv.GetValue(0)) ?? string.Empty));
                }
                catch (Exception ex)
                {
                    loiChucVu = ex.Message;
                }
            }
            // Gom các chuỗi mã hóa KHÁC NHAU -> giải mã mỗi chuỗi 1 lần (cấp bậc, đơn vị, phân loại... lặp rất nhiều)
            var chiSo = new Dictionary<string, int>(1024, StringComparer.Ordinal);
            var dsDuy = new List<string>(1024);
            void Gom(string s)
            {
                if (s.Length > 0 && !chiSo.ContainsKey(s)) { chiSo[s] = dsDuy.Count; dsDuy.Add(s); }
            }
            foreach (var r in raw) foreach (var c in r.Cot) Gom(c);
            foreach (var c in cvRaw) Gom(c);
            var giai = new string[dsDuy.Count];
            if (GIAI_MA_SONG_SONG && dsDuy.Count > 64)
                Parallel.For(0, dsDuy.Count, i => giai[i] = GiaiMaAnToan(dsDuy[i]));
            else
                for (int i = 0; i < dsDuy.Count; i++) giai[i] = GiaiMaAnToan(dsDuy[i]);
            string Map(string s) => s.Length == 0 ? string.Empty : giai[chiSo[s]];
            var ketQua = new List<object[]>(raw.Count);
            var cache = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var r in raw)
            {
                var d = new object[SoCot + 1];
                d[0] = r.Stt;
                for (int i = 0; i < SoCot; i++) d[i + 1] = Map(r.Cot[i]);
                ketQua.Add(d);
                string soHieu = ((string)d[2]).Trim();
                if (soHieu.Length > 0) cache.Add(soHieu);
            }
            _soHieuGocCache = cache;
            var dsCv = new List<string>();
            var daCo = new HashSet<string>(StringComparer.Ordinal);
            foreach (var c in cvRaw)
            {
                string cv = Map(c).Trim();
                if (cv.Length > 0 && daCo.Add(cv)) dsCv.Add(cv);
            }
            chucVu = dsCv.ToArray();
            return ketQua;
        }
        private static DataTable TaoBangRong()
        {
            var dt = new DataTable("DanhSach_Nhap");
            dt.Columns.Add("ID", typeof(long));
            dt.Columns.Add("STT", typeof(long));
            dt.Columns.Add("HoVaTen", typeof(string));
            dt.Columns.Add("SoHieu", typeof(string));
            dt.Columns.Add("NamSinh", typeof(string));
            dt.Columns.Add("QueQuan", typeof(string));
            dt.Columns.Add("NgayVaoCAND", typeof(string));
            dt.Columns.Add("CapBac", typeof(string));
            dt.Columns.Add("ChucVu", typeof(string));
            dt.Columns.Add("DonVi", typeof(string));
            dt.Columns.Add("PhanLoai", typeof(string));
            dt.Columns.Add("GhiChu", typeof(string));
            dt.Columns.Add("ThuTuSapXep", typeof(long));
            dt.Columns.Add("ThoiGianTao", typeof(string));
            dt.Columns.Add("ThoiGianCapNhat", typeof(string));
            return dt;
        }
        /// <summary>Dựng bảng RAM giống hệt bảng DanhSach_Nhap sẽ được ghi (ID = 1..n theo thứ tự STT).</summary>
        private static DataTable DungBangTuDong(List<object[]> dong)
        {
            var dt = TaoBangRong();
            string now = DateTime.Now.ToString(Module_HeThong.DinhDang_NgayGio_CSDL);
            dt.BeginLoadData();
            long id = 0;
            foreach (var d in dong)
            {
                id++;
                long stt = Convert.ToInt64(d[0]);
                dt.Rows.Add(new object?[]
                {
                    id, stt, d[1], d[2], d[3], d[4], d[5], d[6], d[7], d[8], d[9], d[10],
                    stt, now, DBNull.Value
                });
            }
            dt.EndLoadData();
            dt.AcceptChanges();
            return dt;
        }
        /// <summary>Chạy NỀN: xóa + ghi lại bảng DanhSach_Nhap (một transaction). Lỗi được ghi vào cờ _bangNhapHong.</summary>
        private void GhiLaiBangNhap(List<object[]> dong) => Module_BangNhapTam.Chiem(_theBangNhap, () => GhiLaiBangNhapTrongKhoa(dong));
        private readonly object _theBangNhap = new();
        private void GhiLaiBangNhapTrongKhoa(List<object[]> dong)
        {
            try
            {
                using var conn = new SqliteConnection(_connectionString);
                conn.Open();
                using (var cmdTao = new SqliteCommand(ScriptTaoBangNhap, conn)) cmdTao.ExecuteNonQuery();
                using var transaction = conn.BeginTransaction();
                try
                {
                    using (var cmdDelete = new SqliteCommand(
                        "DELETE FROM DanhSach_Nhap; DELETE FROM sqlite_sequence WHERE name='DanhSach_Nhap';",
                        conn, transaction))
                    {
                        cmdDelete.ExecuteNonQuery();
                    }
                    const string insertSql = """
                        INSERT INTO DanhSach_Nhap (
                            ID, STT, HoVaTen, SoHieu, NamSinh, QueQuan, NgayVaoCAND,
                            CapBac, ChucVu, DonVi, PhanLoai, GhiChu, ThuTuSapXep,
                            ThoiGianTao, ThoiGianCapNhat
                        ) VALUES (
                            $ID, $STT, $HoVaTen, $SoHieu, $NamSinh, $QueQuan, $NgayVaoCAND,
                            $CapBac, $ChucVu, $DonVi, $PhanLoai, $GhiChu, $ThuTuSapXep,
                            $ThoiGianTao, $ThoiGianCapNhat
                        );
                        """;
                    using var cmdInsert = new SqliteCommand(insertSql, conn, transaction);
                    var pID = cmdInsert.Parameters.Add("$ID", SqliteType.Integer);
                    var pSTT = cmdInsert.Parameters.Add("$STT", SqliteType.Integer);
                    var pHoVaTen = cmdInsert.Parameters.Add("$HoVaTen", SqliteType.Text);
                    var pSoHieu = cmdInsert.Parameters.Add("$SoHieu", SqliteType.Text);
                    var pNamSinh = cmdInsert.Parameters.Add("$NamSinh", SqliteType.Text);
                    var pQueQuan = cmdInsert.Parameters.Add("$QueQuan", SqliteType.Text);
                    var pNgayVao = cmdInsert.Parameters.Add("$NgayVaoCAND", SqliteType.Text);
                    var pCapBac = cmdInsert.Parameters.Add("$CapBac", SqliteType.Text);
                    var pChucVu = cmdInsert.Parameters.Add("$ChucVu", SqliteType.Text);
                    var pDonVi = cmdInsert.Parameters.Add("$DonVi", SqliteType.Text);
                    var pPhanLoai = cmdInsert.Parameters.Add("$PhanLoai", SqliteType.Text);
                    var pGhiChu = cmdInsert.Parameters.Add("$GhiChu", SqliteType.Text);
                    var pTuTu = cmdInsert.Parameters.Add("$ThuTuSapXep", SqliteType.Integer);
                    var pTao = cmdInsert.Parameters.Add("$ThoiGianTao", SqliteType.Text);
                    var pCapNhat = cmdInsert.Parameters.Add("$ThoiGianCapNhat", SqliteType.Text);
                    pTao.Value = DateTime.Now.ToString(Module_HeThong.DinhDang_NgayGio_CSDL);
                    pCapNhat.Value = DBNull.Value;
                    long id = 0;
                    foreach (object[] d in dong)
                    {
                        id++;
                        pID.Value = id;
                        pSTT.Value = d[0];
                        pHoVaTen.Value = d[1];
                        pSoHieu.Value = d[2];
                        pNamSinh.Value = d[3];
                        pQueQuan.Value = d[4];
                        pNgayVao.Value = d[5];
                        pCapBac.Value = d[6];
                        pChucVu.Value = d[7];
                        pDonVi.Value = d[8];
                        pPhanLoai.Value = d[9];
                        pGhiChu.Value = d[10];
                        pTuTu.Value = d[0];
                        cmdInsert.ExecuteNonQuery();
                    }
                    transaction.Commit();
                }
                catch
                {
                    try { transaction.Rollback(); } catch { }
                    throw;
                }
            }
            catch (Exception ex)
            {
                _loiBangNhap = ex.Message;
                _bangNhapHong = true;
            }
        }
        //  HÀNG ĐỢI GHI CSDL TUẦN TỰ
        /// <summary>Xếp một việc CSDL vào hàng đợi: chạy nền, đúng thứ tự, không bao giờ chồng nhau.</summary>
        private Task<T> XepHangGhiDb<T>(Func<T> viec)
        {
            var truoc = _chuoiGhiDb;
            Task<T> moi = truoc.ContinueWith(_ =>
            {
                if (_bangNhapHong)
                    throw new InvalidOperationException("Bảng nhập tạm chưa sẵn sàng: " + _loiBangNhap);
                return viec();
            }, CancellationToken.None, TaskContinuationOptions.None, TaskScheduler.Default);
            _chuoiGhiDb = moi;
            return moi;
        }
        private void BaoLoiGhiNen(string? thongBao)
        {
            if (IsDisposed || !IsHandleCreated) return;
            BeginInvoke(new Action(async () =>
            {
                try
                {
                    MessageBox.Show($"Lỗi ghi dữ liệu nền:\n{thongBao}\n\nDữ liệu sẽ được nạp lại từ CSDL.",
                        "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    await LoadDuLieuLenGridAsync();
                }
                catch { }
            }));
        }
        //  DỰNG SẴN GIAO DIỆN LÚC ẨN (Form2_2_PhanLoai_DanhSach gọi lúc rảnh)
        public void ChuanBiGiaoDien()
        {
            if (IsDisposed) return;
            if (!IsHandleCreated) TaoHandleDeQuy(this);
            if (!_daEpBoCuc) { _daEpBoCuc = true; EpBoCucTruoc(); }
        }
        /// <summary>
        /// Tạo handle theo từng phần nhỏ (mỗi lần tối đa nganSachMs), cuối cùng ép bố cục chạy sẵn ở kích thước thật.
        /// Trả về true nếu còn việc. Gọi lặp bằng timer lúc rảnh.
        /// </summary>
        public bool ChuanBiGiaoDienTungPhan(int nganSachMs)
        {
            if (IsDisposed) return false;
            if (_hangDoiHandle == null)
            {
                _hangDoiHandle = new Queue<Control>();
                _hangDoiHandle.Enqueue(this);
            }
            var sw = Stopwatch.StartNew();
            while (_hangDoiHandle.Count > 0 && sw.ElapsedMilliseconds < nganSachMs)
            {
                Control c = _hangDoiHandle.Dequeue();
                if (c.IsDisposed) continue;
                try { _ = c.Handle; } catch { continue; }
                for (int i = 0; i < c.Controls.Count; i++) _hangDoiHandle.Enqueue(c.Controls[i]);
            }
            if (_hangDoiHandle.Count > 0) return true;
            if (!_daEpBoCuc)
            {
                _daEpBoCuc = true;
                EpBoCucTruoc();   // một lượt riêng, để lượt này không vượt ngân sách
                return true;
            }
            return false;
        }
        /// <summary>Đặt kích thước = kích thước panel cha rồi chạy bố cục TableLayoutPanel khi form còn ẩn -> lúc Show chỉ còn vẽ.</summary>
        private void EpBoCucTruoc()
        {
            try
            {
                var cha = Parent;
                if (cha != null && !Visible && cha.ClientSize.Width > 0 && cha.ClientSize.Height > 0)
                    ClientSize = cha.ClientSize;
                SuspendLayout();
                ResumeLayout(true);
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[EpBoCucTruoc] " + ex.Message);
            }
        }
        private static void TaoHandleDeQuy(Control goc)
        {
            try { _ = goc.Handle; } catch { return; }
            for (int i = 0; i < goc.Controls.Count; i++) TaoHandleDeQuy(goc.Controls[i]);
        }
        private void Form2_3_PhanLoai_NhapCBCS_Shown(object? sender, EventArgs e)
        {
            textBox_HoVaTen.Focus();
        }
        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
            ThuLenLichViecPhu();
        }
        /// <summary>Việc phụ (tooltip, tích hợp menu chuột phải) làm SAU khi form đã hiện và có dữ liệu để không chen vào khung hình đầu.</summary>
        private void ThuLenLichViecPhu()
        {
            if (_viecPhuDaLenLich || IsDisposed || !IsHandleCreated || !Visible) return;
            _viecPhuDaLenLich = true;
            var tm = new System.Windows.Forms.Timer { Interval = 300 };
            tm.Tick += (s, ev) =>
            {
                tm.Stop();
                tm.Dispose();
                if (IsDisposed) return;
                var sw = Stopwatch.StartNew();
                InitToolTips();
                long tTip = sw.ElapsedMilliseconds;
                try { Module_MenuChuotPhai.TichHopGiaoDien(contextMenuStrip1); }
                catch (Exception ex) { Debug.WriteLine("[MenuChuotPhai] " + ex.Message); }
            };
            tm.Start();
        }
        private void InitToolTips()
        {
            toolTip1.IsBalloon = true;
            toolTip1.ToolTipTitle = Module_HeThong.Goi_Y_Thao_Tac;
            toolTip1.ToolTipIcon = ToolTipIcon.Info;
            toolTip1.InitialDelay = 300;
            toolTip1.AutoPopDelay = 2500;
            toolTip1.ReshowDelay = 100;
            toolTip1.ShowAlways = true;
            var tips = new Dictionary<Control, string>
            {
                { kryptonButton_LamMoiCacOTimKiem, "Làm mới các ô tìm kiếm" },
                { kryptonButton_RefershCSDL, "Làm mới dữ liệu từ CSDL gốc (F5)" },
                { btnThemMoi, "Thêm mới CBCS" },
                { kryptonButton1_DiChuyenDataCBCSLen, "Di chuyển dữ liệu lên (Ctrl+↑) - hoặc kéo thả dòng trên lưới" },
                { kryptonButton1_DiChuyenDataCBCSXuong, "Di chuyển dữ liệu xuống (Ctrl+↓) - hoặc kéo thả dòng trên lưới" },
                { kryptonButton1_DongForm, "Đóng trang này và tự động đồng bộ dữ liệu vào Trang dữ liệu (Esc)" }
            };
            foreach (var tip in tips)
            {
                if (tip.Key != null && !tip.Key.IsDisposed) toolTip1.SetToolTip(tip.Key, tip.Value);
            }
        }
        private void CuaSo_KhoiTaoStatusStrip()
        {
            toolStripStatusLabel1.Spring = false;
            toolStripStatusLabel1.Alignment = ToolStripItemAlignment.Left;
            toolStripStatusLabel1.TextAlign = ContentAlignment.MiddleLeft;
            toolStripStatusLabel1.ImageAlign = ContentAlignment.MiddleLeft;
            toolStripStatusLabel1.TextImageRelation = TextImageRelation.ImageBeforeText;
        }
        private void CapNhatThanhTrangThaiStatusStrip(int tongQuanSo, string noiDungNutPhai = "Thêm danh sách hàng loạt (Excel)")
        {
            try
            {
                toolStripStatusLabel1.Text = $"Tổng cộng: {tongQuanSo:N0} đồng chí   •   Kéo thả dòng để sắp xếp thứ tự";
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[STATUS_STRIP_ERR] {ex.Message}");
            }
        }
        //  LƯỚI DỮ LIỆU
        private DataTable DocDanhSachNhap()
        {
            var dt = new DataTable();
            using var conn = new SqliteConnection(_connectionString);
            conn.Open();
            using var cmd = new SqliteCommand("SELECT * FROM DanhSach_Nhap ORDER BY STT ASC;", conn);
            using var reader = cmd.ExecuteReader();
            dt.Load(reader);
            Module_BoLocKhenThuong.DamBaoCotTimKiem(dt, "HoVaTen", "SoHieu");   // cột ẩn tìm kiếm không dấu (dựng ở luồng nền)
            return dt;
        }
        // Khai báo cột 1 lần duy nhất (AutoGenerateColumns = false)
        private static readonly (string Name, string Header, int Width, bool Center, bool Visible, bool Fill)[] CotLuoi =
        {
            ("ID",              "ID",        0,   false, false, false),
            ("STT",             "STT",       0,   false, false, false),
            ("HoVaTen",         Module_HeThong.TieuDeCot.HoVaTen, 210, false, true,  false),
            ("SoHieu",          Module_HeThong.TieuDeCot.SoHieu,   105, true,  true,  false),
            ("NamSinh",         Module_HeThong.TieuDeCot.NamSinh,  95,  true,  true,  false),
            ("QueQuan",         Module_HeThong.TieuDeCot.QueQuan,  250, false, true,  false),
            ("NgayVaoCAND",     Module_HeThong.TieuDeCot.VaoCAND,  125, true,  true,  false),
            ("CapBac",          Module_HeThong.TieuDeCot.CapBac,   95,  true,  true,  false),
            ("ChucVu",          Module_HeThong.TieuDeCot.ChucVu,   105, true,  true,  false),
            ("DonVi",           Module_HeThong.TieuDeCot.DonVi,    110, true,  true,  false),
            ("PhanLoai",        Module_HeThong.TieuDeCot.PhanLoai, 110, true,  true,  false),
            ("GhiChu",          Module_HeThong.TieuDeCot.GhiChu,   0,   false, true,  true),
            ("ThuTuSapXep",     "ThuTuSapXep", 0, false, false, false),
            ("ThoiGianTao",     "ThoiGianTao", 0, false, false, false),
            ("ThoiGianCapNhat", "ThoiGianCapNhat", 0, false, false, false)
        };
        /// <summary>Gán DataTable lên lưới (luồng UI). Cột đã khai báo sẵn nên chỉ đổi nguồn dữ liệu.</summary>
        private void GanDuLieuLenGrid(DataTable dt)
        {
            var dgv = kryptonDataGridView1;
            if (dgv == null || dgv.IsDisposed) return;
            DinhDangDataGridViewHienDai(); // chỉ chạy lần đầu
            // Bảo đảm cột ẩn tìm kiếm không dấu TRƯỚC khi gắn lưới (bảng dựng từ luồng khác chưa có thì dựng ở đây)
            if (!dt.Columns.Contains(Module_BoLocKhenThuong.COT_TIM_KIEM))
                Module_BoLocKhenThuong.DamBaoCotTimKiem(dt, "HoVaTen", "SoHieu");
            DamBaoCotGhiChuLoc(dt);
            _dtGoc = dt;
            try { dt.DefaultView.Sort = SapXepMacDinh; }
            catch (Exception ex) { Debug.WriteLine("[SORT_ERR] " + ex.Message); }
            dgv.SuspendLayout();
            try { dgv.DataSource = dt; }
            finally { dgv.ResumeLayout(); }
            // Nếu đang có điều kiện lọc (sau Thêm mới / Làm mới) -> áp lại cho khớp
            if (_daNapXong) ApDungBoLoc();
        }
        private async Task LoadDuLieuLenGridAsync()
        {
            var dgv = kryptonDataGridView1;
            if (dgv == null || dgv.IsDisposed) return;
            try
            {
                DataTable dt = await XepHangGhiDb(() => DocDanhSachNhap()); // đọc nền, sau mọi lệnh ghi đang chờ
                if (IsDisposed || Disposing) return;
                GanDuLieuLenGrid(dt);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải dữ liệu lên bảng:\n{ex.Message}", "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void GanSuKienToanCuc()
        {
            kryptonDataGridView1.RowPostPaint -= KryptonDataGridView1_RowPostPaint;
            kryptonDataGridView1.RowPostPaint += KryptonDataGridView1_RowPostPaint;
            // Ô gõ tìm kiếm: debounce 150ms để không lọc/vẽ lại lưới theo từng phím
            if (_timerLoc == null)
            {
                _timerLoc = new System.Windows.Forms.Timer { Interval = 150 };
                _timerLoc.Tick += (s, ev) => ApDungBoLoc();
            }
            textBox_TimKiemTheoTen.TextChanged -= KhoiDongLocTre;
            textBox_TimKiemTheoTen.TextChanged += KhoiDongLocTre;
            comboBox_TimKiemDonVi.SelectedIndexChanged -= ThucHienLocKep;
            comboBox_TimKiemDonVi.SelectedIndexChanged += ThucHienLocKep;
            comboBox_LocGhiChu.SelectedIndexChanged -= ThucHienLocKep;
            comboBox_LocGhiChu.SelectedIndexChanged += ThucHienLocKep;
        }
        private IReadOnlyList<string> _thuTuDonViLoc = Array.Empty<string>();   // thứ tự gốc của combo Đơn vị lọc
        private bool _dangDatLaiLoc;   // đang đặt lại / nạp combo lọc bằng code -> không bắn lọc lẻ tẻ
        private void KhoiDongLocTre(object? sender, EventArgs e)
        {
            if (_timerLoc == null || _dangDatLaiLoc) return;
            _timerLoc.Stop();
            _timerLoc.Start();
        }
        /// <summary>Vẽ Số Thứ Tự ảo lên Row Header (tự nhảy 1,2,3... kể cả khi lọc).</summary>
        private void KryptonDataGridView1_RowPostPaint(object? sender, DataGridViewRowPostPaintEventArgs e)
        {
            if (sender is not DataGridView dgv) return;
            Rectangle headerBounds = new Rectangle(e.RowBounds.Left, e.RowBounds.Top, dgv.RowHeadersWidth, e.RowBounds.Height);
            TextRenderer.DrawText(e.Graphics, (e.RowIndex + 1).ToString(), LayFontStt(), headerBounds, SystemColors.ControlText,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
        }
        private void ThucHienLocKep(object? sender, EventArgs? e) { if (!_dangDatLaiLoc) ApDungBoLoc(); }
        /// <summary>Lọc kết hợp Tên/Số hiệu (không phân biệt hoa thường) và Đơn vị bằng RowFilter của DataView.</summary>
        private void ApDungBoLoc()
        {
            _timerLoc?.Stop();
            var dt = _dtGoc;
            if (dt == null) return;
            string tuKhoa = textBox_TimKiemTheoTen.Text.Trim();
            if (tuKhoa == "Nhập tìm kiếm...") tuKhoa = string.Empty;
            string donViDuocChon = comboBox_TimKiemDonVi.SelectedIndex > 0 ? comboBox_TimKiemDonVi.SelectedItem?.ToString() ?? "" : "";
            if (donViDuocChon == "Tất cả") donViDuocChon = "";
            var dieuKien = new List<string>(2);
            bool coCotTim = dt.Columns.Contains(Module_BoLocKhenThuong.COT_TIM_KIEM);
            if (coCotTim)
            {
                // Họ tên / số hiệu KHÔNG phân biệt dấu, hoa/thường; nhiều từ thì từ nào cũng phải có
                string dk = Module_BoLocKhenThuong.DieuKienTimKiem(tuKhoa);
                if (dk.Length > 0) dieuKien.Add(dk);
            }
            else if (tuKhoa.Length > 0)
            {
                string an = EscapeLikeRowFilter(tuKhoa.Replace("'", "''"));
                dieuKien.Add($"(HoVaTen LIKE '%{an}%' OR SoHieu LIKE '%{an}%')");
            }
            if (donViDuocChon.Length > 0)
                dieuKien.Add(Module_DonVi.DieuKienRowFilter(dt, "DonVi", donViDuocChon));
            string ghiChu = Module_BoLocKhenThuong.GiaTriLoc(comboBox_LocGhiChu);
            bool coCotGhiChu = dt.Columns.Contains(CotGhiChuLoc);
            if (coCotGhiChu && ghiChu.Length > 0)
                dieuKien.Add($"{CotGhiChuLoc} = '{ghiChu.Replace("'", "''")}'");

            string filter = string.Join(" AND ", dieuKien);
            // BỘ LỌC KÉP: Đơn vị <-> Ghi chú thu hẹp lẫn nhau, chỉ còn giá trị có người khớp ô tìm kiếm (giữ thứ tự gốc + giá trị đang chọn)
            if (coCotTim && coCotGhiChu)
            {
                string[] tu = Module_BoLocKhenThuong.TachTuKhoa(tuKhoa);
                var tcDv = new Module_BoLocKhenThuong.TieuChiKep<DataRow>(donViDuocChon, r => Module_BoLocKhenThuong.Chuoi(r, "DonVi"), laDonVi: true);
                var tcGc = new Module_BoLocKhenThuong.TieuChiKep<DataRow>(ghiChu, r => Module_BoLocKhenThuong.Chuoi(r, CotGhiChuLoc));
                Module_BoLocKhenThuong.LocKep(Module_BoLocKhenThuong.DongConSong(dt),
                    tu.Length == 0 ? null : r => Module_BoLocKhenThuong.KhopCotTimKiem(r, tu), tcDv, tcGc);
                _dangDatLaiLoc = true;
                try
                {
                    Module_BoLocKhenThuong.NapLaiCombo(comboBox_TimKiemDonVi,
                        Module_BoLocKhenThuong.SapTheoThuTuChuan(tcDv.Con, _thuTuDonViLoc), "Tất cả");
                    if (Module_BoLocKhenThuong.NapLaiCombo(comboBox_LocGhiChu,
                            Module_BoLocKhenThuong.SapABC(tcGc.Con), Module_HeThong.Tat_Ca))
                        Module_BoLocKhenThuong.DatRongDanhSach(comboBox_LocGhiChu);
                }
                finally { _dangDatLaiLoc = false; }
            }
            var view = dt.DefaultView;
            try
            {
                if (!string.Equals(view.RowFilter, filter, StringComparison.Ordinal))
                    view.RowFilter = filter;
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[LOC_ERR] " + ex.Message);
                view.RowFilter = string.Empty;
            }
            CapNhatThanhTrangThaiStatusStrip(view.Count);
        }
        private static string EscapeLikeRowFilter(string s)
        {
            if (string.IsNullOrEmpty(s)) return s;
            var sb = new StringBuilder(s.Length + 8);
            foreach (char ch in s)
            {
                if (ch == '*' || ch == '%' || ch == '[' || ch == ']') sb.Append('[').Append(ch).Append(']');
                else sb.Append(ch);
            }
            return sb.ToString();
        }
        private void kryptonButton_LamMoiCacOTimKiem_Click(object sender, EventArgs e)
        {
            _timerLoc?.Stop();
            _dangDatLaiLoc = true;   // đặt lại 2 ô mà không bắn lọc lẻ tẻ (bản cũ lọc 3 lần: theo ô tên, combo, rồi lần cuối)
            try
            {
                textBox_TimKiemTheoTen.Text = string.Empty;
                if (comboBox_TimKiemDonVi.Items.Count > 0) comboBox_TimKiemDonVi.SelectedIndex = 0; // "Tất cả"
                if (comboBox_LocGhiChu.Items.Count > 0) comboBox_LocGhiChu.SelectedIndex = 0;
            }
            finally { _dangDatLaiLoc = false; }
            ApDungBoLoc();
        }
        /// <summary>Làm mới: nạp lại bảng nhập từ CSDL (sau mọi lệnh ghi đang chờ), khôi phục ô tìm kiếm.</summary>
        private async void kryptonButton_RefershCSDL_Click(object sender, EventArgs e)
        {
            if (!_daNapXong || _dangLamMoi || _dangThem) return;
            _dangLamMoi = true;
            try
            {
                DataTable dt = await XepHangGhiDb(() => DocDanhSachNhap());
                if (IsDisposed || Disposing) return;
                textBox_TimKiemTheoTen.Text = string.Empty;
                if (comboBox_TimKiemDonVi.Items.Count > 0) comboBox_TimKiemDonVi.SelectedIndex = 0;
                if (comboBox_LocGhiChu.Items.Count > 0) comboBox_LocGhiChu.SelectedIndex = 0;
                GanDuLieuLenGrid(dt);
                toolStripStatusLabel1.Text = "Làm mới dữ liệu thành công.";
                await Task.Delay(200);
                if (IsDisposed || Disposing) return;
                CapNhatThanhTrangThaiStatusStrip(dt.DefaultView.Count);
            }
            catch (Exception ex)
            {
                if (IsDisposed) return;
                toolStripStatusLabel1.Text = "Làm mới dữ liệu thất bại.";
                MessageBox.Show($"Không thể làm mới dữ liệu: {ex.Message}", "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _dangLamMoi = false;
            }
        }
        //  COMBO
        private void DoDuLieuLenCacCombo(GoiDuLieuKhoiTao goi)
        {
            string[] dsDonVi = goi.DonVi;
            _thuTuDonViLoc = dsDonVi;
            NapCombo(comboBox_TimKiemDonVi, "Tất cả", dsDonVi, boTrung: false);
            CauHinhAnToanComboBox(comboBox_ChucVu);
            NapCombo(comboBox_ChucVu, "", goi.ChucVu, boTrung: true);
            CauHinhAnToanComboBox(comboBox_PhanLoai);
            NapCombo(comboBox_PhanLoai, "",
                new[]
                {
                    Module_HeThong.Loai_1,
                    Module_HeThong.Loai_2,
                    Module_HeThong.Loai_3,
                    Module_HeThong.Loai_4,
                    Module_HeThong.PL_KHONG_PL
                }.Where(s => !string.IsNullOrWhiteSpace(s)).Select(s => s.Trim()),
                boTrung: true);
            comboBox_DonVi.AutoCompleteMode = AutoCompleteMode.None;
            comboBox_DonVi.AutoCompleteSource = AutoCompleteSource.None;
            NapCombo(comboBox_DonVi, "", dsDonVi, boTrung: true);
        }
        private static void NapCombo(ComboBox cbo, string mucDau, IEnumerable<string> ds, bool boTrung)
        {
            if (cbo == null) return;
            cbo.BeginUpdate();
            try
            {
                cbo.Items.Clear();
                cbo.Items.Add(mucDau);
                var daCo = boTrung ? new HashSet<string>(StringComparer.Ordinal) { mucDau } : null;
                foreach (string s in ds)
                {
                    if (daCo == null || daCo.Add(s)) cbo.Items.Add(s);
                }
                cbo.SelectedIndex = 0;
            }
            finally
            {
                cbo.EndUpdate();
            }
        }
        private void CauHinhAnToanComboBox(ComboBox cbo)
        {
            if (cbo == null) return;
            cbo.DropDownStyle = ComboBoxStyle.DropDownList;
            cbo.AutoCompleteMode = AutoCompleteMode.None;
            cbo.AutoCompleteSource = AutoCompleteSource.None;
        }
        //  SỐ HIỆU
        private void textBox_SoHieu_KeyPress(object? sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == ' ' || e.KeyChar == '-') e.Handled = true;
        }
        private void textBox_SoHieu_Leave(object? sender, EventArgs e)
        {
            if (!_daNapXong) return;
            string soHieuNhap = textBox_SoHieu.Text.Trim();
            // CHẾ ĐỘ 1: TÂN BINH
            if (KiemTraLaTanBinh())
            {
                if (string.IsNullOrWhiteSpace(soHieuNhap))
                {
                    textBox_SoHieu.Text = SinhSoHieuTanBinhTiepTheo();
                    return;
                }
                // Mã tạm theo chế độ: Tân binh TB00001, Học viên HV00001 ("5" -> TB00005; mã "ID....." của dữ liệu cũ giữ nguyên)
                soHieuNhap = Module_CheDoDoiTuong.ChuanHoaMaTam(_cheDo, soHieuNhap);
                textBox_SoHieu.Text = soHieuNhap;
                bool isTrungCSDL2 = false;
                if (_soHieuGocCache != null)
                {
                    isTrungCSDL2 = _soHieuGocCache.Contains(soHieuNhap);
                }
                else
                {
                    try
                    {
                        using var conn = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(Module_DanduongGPS.DuongDanCSDL2));
                        conn.Open();
                        using var cmd = conn.CreateCommand();
                        cmd.CommandText = $"SELECT SoHieu FROM {BangGoc} WHERE SoHieu IS NOT NULL AND SoHieu <> ''";
                        using var rd = cmd.ExecuteReader();
                        while (rd.Read())
                        {
                            string shGiaiMa = Module_BaoMatAES.GiaiMa(rd.GetString(0));
                            if (string.Equals(shGiaiMa, soHieuNhap, StringComparison.OrdinalIgnoreCase)) { isTrungCSDL2 = true; break; }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi kiểm tra dữ liệu CSDL2: " + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
                if (isTrungCSDL2)
                {
                    MessageBox.Show($"Mã [{soHieuNhap}] đã tồn tại trong cơ sở dữ liệu! Hệ thống sẽ tự động cấp mã tạm mới.",
                                    "Cảnh báo trùng ID", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    textBox_SoHieu.Text = SinhSoHieuTanBinhTiepTheo();
                    textBox_SoHieu.Focus();
                }
                return;
            }
            // CHẾ ĐỘ 2: CBCS (kiểm tra trên RAM)
            soHieuNhap = ChuoiSoHieuChuan(textBox_SoHieu.Text);
            textBox_SoHieu.Text = soHieuNhap;
            if (string.IsNullOrWhiteSpace(soHieuNhap)) return;
            var dt = _dtGoc;
            if (dt != null && dt.Rows.Count > 0)
            {
                bool isTrung = false;
                foreach (DataRow row in dt.Rows)
                {
                    if (string.Equals(ChuoiSoHieuChuan(row["SoHieu"]?.ToString() ?? string.Empty), soHieuNhap, StringComparison.OrdinalIgnoreCase))
                    { isTrung = true; break; }
                }
                if (!isTrung) SetComboBoxPhanLoaiMacDinh(Module_HeThong.Loai_2);
            }
            else
            {
                SetComboBoxPhanLoaiMacDinh(Module_HeThong.Loai_2);
            }
        }
        private void SetComboBoxPhanLoaiMacDinh(string giaTriMacDinh)
        {
            if (comboBox_PhanLoai == null) return;
            if (comboBox_PhanLoai.Items.Contains(giaTriMacDinh))
            {
                comboBox_PhanLoai.SelectedItem = giaTriMacDinh;
            }
            else
            {
                int index = comboBox_PhanLoai.FindStringExact(giaTriMacDinh);
                if (index != -1) comboBox_PhanLoai.SelectedIndex = index;
                else comboBox_PhanLoai.Text = giaTriMacDinh;
            }
        }
        private string ChuoiSoHieuChuan(string input)
        {
            if (string.IsNullOrEmpty(input)) return string.Empty;
            return input.Replace(" ", "").Replace("-", "").Trim();
        }
        /// <summary>
        /// Mã của người đã xóa khỏi danh sách nhưng còn kết quả thi đua, giấy khen, Ba nhất. Cấp lại mã đó cho người mới thì
        /// người mới nhận luôn kết quả của người cũ (mọi trang nối với nhau bằng Số hiệu). Cùng luật với nạp Excel.
        /// </summary>
        private HashSet<string> DocMaDaDung()
        {
            using var cn2 = new SqliteConnection(_connectionString);
            cn2.Open();
            return Module_XuatNhapDuLieuThiDua.DocSoHieuDaDung(cn2, null, _cheDo)
                .Select(x => x.SoHieu.Trim()).Where(s => s.Length > 0).ToHashSet(StringComparer.OrdinalIgnoreCase);
        }
        private HashSet<string> LayMaDaDung()
        {
            if (!KiemTraLaTanBinh()) return new HashSet<string>();
            // Lượt đọc nền lỗi (CSDL đang khóa) thì đọc lại 1 lần
            for (int lan = 0; lan < 2; lan++)
            {
                try { return (_maDaDung ??= Task.Run(DocMaDaDung)).GetAwaiter().GetResult(); }
                catch (Exception ex)
                {
                    _maDaDung = null;
                    Debug.WriteLine("[Form2_3_PhanLoai_NhapCBCS] Đọc mã đã dùng: " + ex.Message);
                }
            }
            return new HashSet<string>();
        }
        /// <summary>
        /// Sinh mã ID tân binh tiếp theo. Mặc định dò trên RAM (tập số hiệu gốc + bảng đang làm việc) -> không đụng CSDL.
        /// Nếu truyền connectionString riêng hoặc dữ liệu chưa nạp thì dùng đường CSDL như bản cũ.
        /// </summary>
        public string SinhSoHieuTanBinhTiepTheo(string? connectionStringForm = null)
        {
            var soHieuDaTonTai = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            bool dungRam = string.IsNullOrWhiteSpace(connectionStringForm) && _soHieuGocCache != null && _dtGoc != null;
            if (dungRam)
            {
                soHieuDaTonTai.UnionWith(_soHieuGocCache!);
                foreach (DataRow r in _dtGoc!.Rows)
                {
                    string sh = r["SoHieu"]?.ToString()?.Trim() ?? string.Empty;
                    if (sh.Length > 0) soHieuDaTonTai.Add(sh);
                }
            }
            else
            {
                string connString = string.IsNullOrWhiteSpace(connectionStringForm) ? _connectionString : connectionStringForm;
                if (_soHieuGocCache != null)
                {
                    soHieuDaTonTai.UnionWith(_soHieuGocCache);
                }
                else
                {
                    try
                    {
                        using var conn2 = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(Module_DanduongGPS.DuongDanCSDL2));
                        conn2.Open();
                        using var cmd = conn2.CreateCommand();
                        cmd.CommandText = $"SELECT SoHieu FROM {BangGoc} WHERE SoHieu IS NOT NULL AND SoHieu <> ''";
                        using var rd = cmd.ExecuteReader();
                        while (rd.Read())
                        {
                            string shGiaiMa = Module_BaoMatAES.GiaiMa(rd.GetString(0));
                            if (!string.IsNullOrWhiteSpace(shGiaiMa)) soHieuDaTonTai.Add(shGiaiMa.Trim());
                        }
                    }
                    catch { }
                }
                try
                {
                    using var connNhap = new SqliteConnection(connString);
                    connNhap.Open();
                    using var cmd = connNhap.CreateCommand();
                    cmd.CommandText = "SELECT SoHieu FROM DanhSach_Nhap WHERE SoHieu IS NOT NULL AND SoHieu <> ''";
                    using var rd = cmd.ExecuteReader();
                    while (rd.Read())
                    {
                        string sh = rd.GetString(0);
                        if (!string.IsNullOrWhiteSpace(sh)) soHieuDaTonTai.Add(sh.Trim());
                    }
                }
                catch { }
            }
            soHieuDaTonTai.UnionWith(LayMaDaDung());
            int chiSo = 1;
            string maMoi;
            do
            {
                maMoi = Module_CheDoDoiTuong.TaoMaTam(_cheDo, chiSo);   // TB00001 / HV00001
                chiSo++;
            }
            while (soHieuDaTonTai.Contains(maMoi));
            return maMoi;
        }
        //  FORM <-> DTO
        private CanBoDTO LayDuLieuTuForm()
        {
            return new CanBoDTO
            {
                HoVaTen = textBox_HoVaTen.Text.Trim(),
                SoHieu = textBox_SoHieu.Text.Trim(),
                NamSinh = textBox_NamSinh.Text.Trim(),
                QueQuan = textBox_QueQuan.Text.Trim(),
                NgayVaoCAND = textBox_NgayVaoCAND.Text.Trim(),
                CapBac = textBox_CapBac.Text.Trim(),
                ChucVu = comboBox_ChucVu.SelectedItem?.ToString()?.Trim() ?? comboBox_ChucVu.Text.Trim(),
                DonVi = comboBox_DonVi.SelectedItem?.ToString()?.Trim() ?? comboBox_DonVi.Text.Trim(),
                PhanLoai = comboBox_PhanLoai.SelectedItem?.ToString()?.Trim() ?? comboBox_PhanLoai.Text.Trim(),
                GhiChu = textBox_GhiChu.Text.Trim()
            };
        }
        private void SetComboBoxValue(ComboBox cbo, string value)
        {
            if (cbo == null) return;
            int index = cbo.FindStringExact(value);
            cbo.SelectedIndex = index >= 0 ? index : 0;
        }
        private void XoaTrangCacControl()
        {
            //_currentSelectedID = 0;
            textBox_HoVaTen.Text = string.Empty;
            textBox_SoHieu.Text = string.Empty;
            textBox_NamSinh.Text = string.Empty;
            textBox_QueQuan.Text = string.Empty;
            textBox_NgayVaoCAND.Text = string.Empty;
            textBox_CapBac.Text = string.Empty;
            textBox_GhiChu.Text = string.Empty;
            if (comboBox_ChucVu.Items.Count > 0) comboBox_ChucVu.SelectedIndex = 0;
            if (comboBox_DonVi.Items.Count > 0) comboBox_DonVi.SelectedIndex = 0;
            if (comboBox_PhanLoai.Items.Count > 0) comboBox_PhanLoai.SelectedIndex = 0;
            textBox_HoVaTen.Focus();
        }
        //  DI CHUYỂN LÊN / XUỐNG: cập nhật RAM tức thì, ghi CSDL nền theo hàng đợi
        private void kryptonButton1_DiChuyenDataCBCSLen_Click(object sender, EventArgs e) => DiChuyenDongHienTai(-1);
        private void kryptonButton1_DiChuyenDataCBCSXuong_Click(object sender, EventArgs e) => DiChuyenDongHienTai(+1);
        private void DiChuyenDongHienTai(int huong)
        {
            if (!_daNapXong || _dtGoc == null || _dangThem || _dangDong || _dangLamMoi) return;
            if (_bangNhapHong)
            {
                MessageBox.Show("Bảng nhập tạm chưa sẵn sàng: " + _loiBangNhap, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            try
            {
                var dgv = kryptonDataGridView1;
                if (dgv.CurrentRow == null || dgv.CurrentRow.IsNewRow) return;
                int currentIndex = dgv.CurrentRow.Index;
                int otherIndex = currentIndex + huong;
                if (otherIndex < 0 || otherIndex >= dgv.Rows.Count) return;
                if (dgv.Rows[currentIndex].DataBoundItem is not DataRowView drvCurrent ||
                    dgv.Rows[otherIndex].DataBoundItem is not DataRowView drvOther)
                    return;
                int currentID = Convert.ToInt32(drvCurrent["ID"]);
                int currentSTT = Convert.ToInt32(drvCurrent["STT"]);
                int otherID = Convert.ToInt32(drvOther["ID"]);
                int otherSTT = Convert.ToInt32(drvOther["STT"]);
                DanhDauThayDoi();
                // 1. RAM trước -> lưới nhảy dòng ngay lập tức
                DatSTTTrongRam(drvCurrent.Row, otherSTT);
                DatSTTTrongRam(drvOther.Row, currentSTT);
                var view = _dtGoc.DefaultView;
                if (!string.Equals(view.Sort, SapXepMacDinh, StringComparison.OrdinalIgnoreCase))
                    view.Sort = SapXepMacDinh;
                // 2. CSDL ghi nền, tuần tự sau mọi lệnh trước đó; lỗi -> báo + nạp lại
                XepHangGhiNen(() =>
                {
                    CapNhatSTTCSDL(new[] { (currentID, otherSTT), (otherID, currentSTT) });
                    Module_NhatKy.GhiNhatKy(Module_TaiKhoan.TenTaiKhoan_RAM, $"Di chuyển thứ tự CBCS {(huong < 0 ? "lên" : "xuống")}",
                        $"ID={currentID}: STT {currentSTT} -> {otherSTT} (đổi chỗ với ID={otherID})");
                });
                // 3. Đặt lại con trỏ vào dòng vừa di chuyển
                BeginInvoke(new Action(() => DatLaiViTriChonTheoID(currentID)));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi di chuyển dữ liệu {(huong < 0 ? "lên" : "xuống")}:\n{ex.Message}",
                    "Lỗi giao diện", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private static void DatSTTTrongRam(DataRow row, int stt)
        {
            row.BeginEdit();
            foreach (string tenCot in new[] { "STT", "ThuTuSapXep" })
            {
                var cot = row.Table.Columns[tenCot];
                if (cot != null) row[cot] = Convert.ChangeType(stt, cot.DataType);
            }
            row.EndEdit();   // chỉ 1 lần sắp xếp lại thay vì 2
        }
        /// <summary>Chạy NỀN. Ném ngoại lệ khi lỗi (hàng đợi sẽ báo).</summary>
        private void CapNhatSTTCSDL(IReadOnlyList<(int Id, int Stt)> ds)
        {
            using var conn = new SqliteConnection(_connectionString);
            conn.Open();
            using var trans = conn.BeginTransaction();
            try
            {
                const string query = @"
            UPDATE DanhSach_Nhap
            SET STT = $STT, ThuTuSapXep = $STT
            WHERE ID = $ID;";
                using var cmd = new SqliteCommand(query, conn, trans);
                var pStt = cmd.Parameters.Add("$STT", SqliteType.Integer);
                var pId = cmd.Parameters.Add("$ID", SqliteType.Integer);
                foreach (var (id, stt) in ds)
                {
                    pStt.Value = stt;
                    pId.Value = id;
                    cmd.ExecuteNonQuery();
                }
                trans.Commit();
            }
            catch
            {
                try { trans.Rollback(); } catch { }
                throw;
            }
        }
        /// <summary>
        /// Vị trí trên lưới của dòng đầu tiên thỏa điều kiện (-1 = không thấy). Dò trên DataView mà lưới đang gắn:
        /// duyệt kryptonDataGridView1.Rows[i] làm lưới dựng đối tượng cho TỪNG dòng đi qua (10.000 người: chậm, tốn RAM).
        /// </summary>
        private int TimViTriTrenLuoi(Func<DataRowView, bool> khop)
        {
            var view = _dtGoc?.DefaultView;
            if (view == null) return -1;
            int soDong = Math.Min(view.Count, kryptonDataGridView1.RowCount);
            for (int i = 0; i < soDong; i++)
                if (khop(view[i])) return i;
            return -1;
        }
        private void DatLaiViTriChonTheoID(int id)
        {
            if (kryptonDataGridView1 == null || kryptonDataGridView1.IsDisposed || kryptonDataGridView1.RowCount == 0
                || _dtGoc?.Columns.Contains("ID") != true)
                return;
            int targetIndex = TimViTriTrenLuoi(drv => Convert.ToInt32(drv["ID"]) == id);
            if (targetIndex < 0) return;
            kryptonDataGridView1.ClearSelection();
            DataGridViewRow row = kryptonDataGridView1.Rows[targetIndex];
            row.Selected = true;
            DataGridViewColumn? firstVisibleColumn = kryptonDataGridView1.Columns
                .Cast<DataGridViewColumn>()
                .FirstOrDefault(c => c.Visible && c.Index >= 0);
            if (firstVisibleColumn == null) return;
            DataGridViewCell cell = row.Cells[firstVisibleColumn.Index];
            if (cell.OwningRow == null || cell.OwningRow.IsNewRow || !firstVisibleColumn.Visible) return;
            kryptonDataGridView1.CurrentCell = cell;
        }
        //  KÉO THẢ DÒNG: thả lên nửa trên / nửa dưới của một dòng = chèn trước / sau dòng đó, lưu ngay như 2 nút di chuyển
        private const string DinhDangKeoDong = "PMTD.Form2_3_PhanLoai_NhapCBCS.IdDong";
        private Rectangle _vungChuaKeo = Rectangle.Empty;  // chuột ra khỏi vùng này mới tính là kéo (không phải bấm)
        private int _idDongKeo;
        private int _yVachChen = -1;
        private long _lanCuonKeo;
        private void KhoiTaoKeoThaDong()
        {
            var dgv = kryptonDataGridView1;
            dgv.AllowDrop = true;
            dgv.MouseDown += Luoi_MouseDown_Keo;
            dgv.MouseMove += Luoi_MouseMove_Keo;
            dgv.MouseUp += (s, e) => _vungChuaKeo = Rectangle.Empty;
            dgv.DragOver += Luoi_DragOver;
            dgv.DragLeave += (s, e) => DatVachChen(-1);
            dgv.DragDrop += Luoi_DragDrop;
            dgv.Paint += Luoi_Paint_VachChen;
        }
        private bool DuocSapXep => _daNapXong && !_dangThem && !_dangLamMoi && !_bangNhapHong && _dtGoc != null;
        private void Luoi_MouseDown_Keo(object? sender, MouseEventArgs e)
        {
            _vungChuaKeo = Rectangle.Empty;
            if (e.Button != MouseButtons.Left || !DuocSapXep) return;
            int dong = kryptonDataGridView1.HitTest(e.X, e.Y).RowIndex;
            if (dong < 0 || kryptonDataGridView1.Rows[dong].DataBoundItem is not DataRowView drv) return;
            _idDongKeo = Convert.ToInt32(drv["ID"]);
            Size co = SystemInformation.DragSize;
            _vungChuaKeo = new Rectangle(new Point(e.X - co.Width / 2, e.Y - co.Height / 2), co);
        }
        private void Luoi_MouseMove_Keo(object? sender, MouseEventArgs e)
        {
            if ((e.Button & MouseButtons.Left) == 0 || _vungChuaKeo.IsEmpty || _vungChuaKeo.Contains(e.Location)) return;
            _vungChuaKeo = Rectangle.Empty;
            try { kryptonDataGridView1.DoDragDrop(new DataObject(DinhDangKeoDong, _idDongKeo), DragDropEffects.Move); }
            finally { DatVachChen(-1); }
        }
        // Dòng đích dưới con trỏ, chèn sau hay trước, và tọa độ vạch chỉ chỗ chèn (-1 = không thả được)
        private (int Dong, bool ChenSau, int Y) ViTriTha(DragEventArgs e)
        {
            var dgv = kryptonDataGridView1;
            Point p = dgv.PointToClient(new Point(e.X, e.Y));
            int dong = dgv.HitTest(p.X, p.Y).RowIndex;
            bool duoiDongCuoi = false;
            if (dong < 0 && dgv.RowCount > 0)
            {
                Rectangle cuoi = dgv.GetRowDisplayRectangle(dgv.RowCount - 1, false);
                duoiDongCuoi = cuoi.Height > 0 && p.Y >= cuoi.Bottom;
                if (duoiDongCuoi) dong = dgv.RowCount - 1;
            }
            if (dong < 0) return (-1, false, -1);
            Rectangle o = dgv.GetRowDisplayRectangle(dong, false);
            bool sau = duoiDongCuoi || p.Y > o.Top + o.Height / 2;
            return (dong, sau, sau ? o.Bottom - 1 : o.Top);
        }
        private void Luoi_DragOver(object? sender, DragEventArgs e)
        {
            if (!DuocSapXep || e.Data?.GetDataPresent(DinhDangKeoDong) != true)
            {
                e.Effect = DragDropEffects.None;
                return;
            }
            e.Effect = DragDropEffects.Move;
            CuonKhiKeoSatMep(e);
            DatVachChen(ViTriTha(e).Y);
        }
        private void CuonKhiKeoSatMep(DragEventArgs e)
        {
            var dgv = kryptonDataGridView1;
            if (dgv.RowCount == 0 || Environment.TickCount64 - _lanCuonKeo < 60) return;
            int y = dgv.PointToClient(new Point(e.X, e.Y)).Y;
            int mep = dgv.RowTemplate.Height;
            int huong = y < dgv.ColumnHeadersHeight + mep ? -1 : y > dgv.ClientSize.Height - mep ? 1 : 0;
            if (huong == 0) return;
            int dau = dgv.FirstDisplayedScrollingRowIndex;
            if (dau < 0) return;
            _lanCuonKeo = Environment.TickCount64;
            try { dgv.FirstDisplayedScrollingRowIndex = Math.Clamp(dau + huong, 0, dgv.RowCount - 1); } catch { }
        }
        private void DatVachChen(int y)
        {
            if (_yVachChen == y) return;
            _yVachChen = y;
            kryptonDataGridView1.Invalidate();
        }
        private void Luoi_Paint_VachChen(object? sender, PaintEventArgs e)
        {
            if (_yVachChen < 0) return;
            using var but = new Pen(Color.FromArgb(22, 163, 74), LogicalToDeviceUnits(3));
            e.Graphics.DrawLine(but, 0, _yVachChen, kryptonDataGridView1.ClientSize.Width, _yVachChen);
        }
        private void Luoi_DragDrop(object? sender, DragEventArgs e)
        {
            var viTri = ViTriTha(e);
            DatVachChen(-1);
            if (!DuocSapXep || viTri.Dong < 0 || e.Data?.GetData(DinhDangKeoDong) is not int idKeo) return;
            if (kryptonDataGridView1.Rows[viTri.Dong].DataBoundItem is not DataRowView drvDich) return;
            try { ChuyenDongDen(idKeo, Convert.ToInt32(drvDich["ID"]), viTri.ChenSau); }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi kéo thả dòng:\n{ex.Message}", "Lỗi giao diện", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        /// <summary>
        /// Đưa một người tới trước / sau người khác theo thứ tự CHUNG (đang lọc cũng đúng), đánh lại STT 1..n,
        /// chỉ ghi những dòng đổi số. RAM trước, CSDL ghi nền theo hàng đợi.
        /// </summary>
        private void ChuyenDongDen(int idKeo, int idDich, bool chenSau)
        {
            if (_dtGoc == null || idKeo == idDich) return;
            var thuTu = _dtGoc.Rows.Cast<DataRow>()
                .OrderBy(r => Convert.ToInt64(r["STT"])).ThenBy(r => Convert.ToInt64(r["ID"]))
                .ToList();
            DataRow? keo = thuTu.Find(r => Convert.ToInt32(r["ID"]) == idKeo);
            if (keo == null) return;
            int viTriCu = thuTu.IndexOf(keo);
            thuTu.RemoveAt(viTriCu);
            int viTriMoi = thuTu.FindIndex(r => Convert.ToInt32(r["ID"]) == idDich);
            if (viTriMoi < 0) return;
            if (chenSau) viTriMoi++;
            if (viTriMoi == viTriCu) return;   // thả đúng chỗ cũ
            thuTu.Insert(viTriMoi, keo);
            var doi = new List<(DataRow Dong, int Id, int Stt)>();
            for (int i = 0; i < thuTu.Count; i++)
                if (Convert.ToInt64(thuTu[i]["STT"]) != i + 1)
                    doi.Add((thuTu[i], Convert.ToInt32(thuTu[i]["ID"]), i + 1));
            DanhDauThayDoi();
            var dgv = kryptonDataGridView1;
            int dongDau = dgv.FirstDisplayedScrollingRowIndex;
            var view = _dtGoc.DefaultView;
            view.Sort = string.Empty;   // tắt sắp xếp trong lúc đổi hàng loạt, bật lại 1 lần
            try { foreach (var d in doi) DatSTTTrongRam(d.Dong, d.Stt); }
            finally { view.Sort = SapXepMacDinh; }
            var ghi = doi.Select(d => (d.Id, d.Stt)).ToList();
            string hoTen = keo["HoVaTen"]?.ToString() ?? string.Empty;
            XepHangGhiNen(() =>
            {
                CapNhatSTTCSDL(ghi);
                Module_NhatKy.GhiNhatKy(Module_TaiKhoan.TenTaiKhoan_RAM, "Kéo thả sắp xếp thứ tự CBCS",
                    $"ID={idKeo} ({hoTen}): vị trí {viTriCu + 1} -> {viTriMoi + 1}");
            });
            BeginInvoke(new Action(() =>
            {
                if (dongDau >= 0 && dongDau < dgv.RowCount)
                    try { dgv.FirstDisplayedScrollingRowIndex = dongDau; } catch { }
                DatLaiViTriChonTheoID(idKeo);
            }));
        }
        private void XepHangGhiNen(Action viec)
        {
            _ = XepHangGhiDb(() => { viec(); return 0; })
                .ContinueWith(t => BaoLoiGhiNen(t.Exception?.GetBaseException().Message),
                    CancellationToken.None, TaskContinuationOptions.OnlyOnFaulted, TaskScheduler.Default);
        }
        //  PHÍM TẮT (khớp chữ hiển thị trên menu chuột phải)
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            ToolStripMenuItem? muc = keyData switch
            {
                Keys.Control | Keys.D => xoaTimKiem_ToolStripMenuItem,
                Keys.F5 => lamMoiTrang_ToolStripMenuItem,
                Keys.Control | Keys.Up => diChuyenLen_ToolStripMenuItem,
                Keys.Control | Keys.Down => diChuyenXuong_ToolStripMenuItem,
                Keys.Control | Keys.O => nhapDuLieuTuTepExcel_ToolStripMenuItem,
                Keys.Control | Keys.E => xuatTepMau_ToolStripMenuItem,
                Keys.Escape when !DangXoDanhSach(this) => dongFrom_ToolStripMenuItem,
                _ => null
            };
            if (muc == null) return base.ProcessCmdKey(ref msg, keyData);
            muc.PerformClick();
            return true;
        }
        // Esc khi đang xổ danh sách chọn thì để ComboBox tự đóng, không đóng trang
        private static bool DangXoDanhSach(Control cha)
        {
            foreach (Control c in cha.Controls)
                if (c is ComboBox { DroppedDown: true } || DangXoDanhSach(c)) return true;
            return false;
        }
        private void DinhDangDataGridViewHienDai()
        {
            if (_luoiDaDinhDang) return;   // chỉ định dạng đúng 1 lần
            var dgv = kryptonDataGridView1;
            if (dgv == null) return;
            _luoiDaDinhDang = true;
            dgv.SuspendLayout();
            try
            {
                dgv.AutoGenerateColumns = false;
                dgv.AllowUserToAddRows = false;
                dgv.AllowUserToDeleteRows = false;
                dgv.AllowUserToOrderColumns = false;
                dgv.AllowUserToResizeColumns = false;
                dgv.AllowUserToResizeRows = false;
                dgv.ReadOnly = true;
                dgv.RowHeadersVisible = true;
                dgv.RowHeadersWidth = 50;
                dgv.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
                dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgv.MultiSelect = false;
                Font fontChuDung = LayFontChu();
                Font fontTieuDeBold = LayFontTieuDeBold();
                int fontHeight = fontChuDung.Height;
                dgv.Font = fontChuDung;
                dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
                dgv.ColumnHeadersHeight = (int)(fontHeight * 3.5);
                dgv.RowTemplate.Height = (int)(fontHeight * 1.8);
                dgv.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
                dgv.EnableHeadersVisualStyles = false;
                dgv.BorderStyle = BorderStyle.None;
                dgv.BackgroundColor = Color.White;
                dgv.GridColor = Color.FromArgb(235, 235, 235);
                dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
                dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
                dgv.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
                var cell = dgv.DefaultCellStyle;
                cell.Font = fontChuDung;
                cell.BackColor = Color.White;
                cell.ForeColor = Color.FromArgb(30, 30, 30);
                cell.SelectionBackColor = Color.FromArgb(232, 244, 253);
                cell.SelectionForeColor = Color.FromArgb(0, 102, 204);
                cell.Padding = new Padding(3, 0, 3, 0);
                cell.WrapMode = DataGridViewTriState.False;
                var head = dgv.ColumnHeadersDefaultCellStyle;
                head.Font = fontTieuDeBold;
                head.BackColor = Color.FromArgb(180, 210, 240);
                head.ForeColor = Color.FromArgb(30, 30, 30);
                head.SelectionBackColor = head.BackColor;
                head.SelectionForeColor = head.ForeColor;
                head.WrapMode = DataGridViewTriState.True;
                head.Alignment = DataGridViewContentAlignment.MiddleCenter;
                var rowHead = dgv.RowHeadersDefaultCellStyle;
                rowHead.BackColor = Color.FromArgb(240, 245, 250);
                rowHead.ForeColor = Color.FromArgb(30, 30, 30);
                rowHead.SelectionBackColor = rowHead.BackColor;
                rowHead.SelectionForeColor = rowHead.ForeColor;
                dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
                dgv.Columns.Clear();
                var cacCot = new DataGridViewColumn[CotLuoi.Length];
                for (int i = 0; i < CotLuoi.Length; i++)
                {
                    var d = CotLuoi[i];
                    var col = new DataGridViewTextBoxColumn
                    {
                        Name = d.Name,
                        DataPropertyName = d.Name,
                        HeaderText = d.Header,
                        Visible = d.Visible,
                        ReadOnly = true,
                        SortMode = DataGridViewColumnSortMode.NotSortable
                    };
                    if (d.Visible)
                    {
                        if (d.Fill)
                        {
                            col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                            col.MinimumWidth = 120;
                        }
                        else
                        {
                            col.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                            col.Width = d.Width;
                        }
                        if (d.Center) col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    }
                    cacCot[i] = col;
                }
                dgv.Columns.AddRange(cacCot);
            }
            finally
            {
                dgv.ResumeLayout();
            }
        }
        private void ChonDongVuaThemTheoSoHieu(string soHieu)
        {
            if (string.IsNullOrWhiteSpace(soHieu) || kryptonDataGridView1.RowCount == 0) return;
            string targetSoHieu = soHieu.Trim();
            int viTri = TimViTriTrenLuoi(drv =>
                string.Equals(drv["SoHieu"]?.ToString()?.Trim(), targetSoHieu, StringComparison.OrdinalIgnoreCase));
            if (viTri < 0) return;
            DataGridViewRow row = kryptonDataGridView1.Rows[viTri];
            kryptonDataGridView1.ClearSelection();
            row.Selected = true;
            foreach (DataGridViewColumn col in kryptonDataGridView1.Columns)
            {
                if (col.Visible)
                {
                    kryptonDataGridView1.CurrentCell = row.Cells[col.Index];
                    break;
                }
            }
            try { kryptonDataGridView1.FirstDisplayedScrollingRowIndex = row.Index; } catch { }
        }
        //  ĐÓNG FORM / ĐỒNG BỘ
        private async void kryptonButton1_DongForm_Click(object sender, EventArgs e)
        {
            if (_dangDong || _dangThem) return;   // đang thêm dở: đợi xong để không bỏ sót người vừa nhập
            _dangDong = true;

            Module_NhatKy.GhiNhatKy(
                Module_TaiKhoan.TenTaiKhoan_RAM ?? "Admin",
                "Đóng form nhập liệu cán bộ chiến sĩ và tự động đồng bộ dữ liệu từ DanhSach_Nhap vào DanhSach",
                $"Vào lúc {DateTime.Now:HH:mm:ss}");

            // Ghi + làm mới Form2_2_PhanLoai_DanhSach XONG rồi mới chuyển trang (thường đã xong sẵn từ lần đồng bộ ngầm)
            if (_coThayDoiDuLieu || _form6CanNapLai || !_luotNapPhanLoai.IsCompleted || !_chuoiGhiDb.IsCompleted)
            {
                toolStripStatusLabel1.Text = "Đang cập nhật danh sách...";
                UseWaitCursor = true;
                try { await DongBoVaLamMoiPhanLoaiAsync(); }
                finally { UseWaitCursor = false; }
            }
            if (!IsDisposed) this.Close();
        }
        private bool HienThiFormAo_XacNhan(string tieuDe, string noiDung)
        {
            string noiDungChuan = noiDung.Replace("\n", Environment.NewLine);
            bool ketQuaDongY = false;
            using (var formAo = new FormAoBase())
            {
                formAo.Text = "Xác nhận thao tác";
                formAo.Size = new System.Drawing.Size(1000, 500);
                formAo.FormBorderStyle = FormBorderStyle.FixedDialog;
                formAo.MaximizeBox = false; formAo.MinimizeBox = false; formAo.ShowIcon = false;
                formAo.ShowInTaskbar = false;
                var panelTop = new Krypton.Toolkit.KryptonPanel { Dock = DockStyle.Top, Height = 70, Padding = new Padding(30, 25, 20, 5) };
                panelTop.StateCommon.Color1 = System.Drawing.Color.White;
                var lblTitle = new Krypton.Toolkit.KryptonLabel { Text = tieuDe.ToUpper(), Dock = DockStyle.Fill, AutoSize = false };
                lblTitle.StateCommon.ShortText.Font = new System.Drawing.Font(Module_HeThong.TenFontHeThong, 13F, System.Drawing.FontStyle.Bold);
                lblTitle.StateCommon.ShortText.Color1 = System.Drawing.Color.FromArgb(0, 82, 155);
                panelTop.Controls.Add(lblTitle);
                var separator = new Label { Height = 1, Dock = DockStyle.Top, BackColor = System.Drawing.Color.FromArgb(200, 220, 240), Margin = new Padding(0, 5, 0, 10) };
                var panelContent = new Krypton.Toolkit.KryptonPanel { Dock = DockStyle.Fill, Padding = new Padding(25, 15, 30, 20) };
                panelContent.StateCommon.Color1 = System.Drawing.Color.White;
                var picIcon = new PictureBox { Image = System.Drawing.SystemIcons.Question.ToBitmap(), SizeMode = PictureBoxSizeMode.CenterImage, Size = new System.Drawing.Size(50, 50), Location = new System.Drawing.Point(25, 15) };
                var txtContent = new Krypton.Toolkit.KryptonTextBox
                {
                    Text = noiDungChuan,
                    ReadOnly = true,
                    Multiline = true,
                    WordWrap = true,
                    ScrollBars = ScrollBars.Vertical,
                    Location = new System.Drawing.Point(90, 15),
                    Width = formAo.Width - 130,
                    Height = panelContent.Height - 35,
                    Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
                };
                txtContent.StateCommon.Back.Color1 = System.Drawing.Color.White;
                txtContent.StateCommon.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.None;
                txtContent.StateCommon.Content.Font = new System.Drawing.Font(Module_HeThong.TenFontHeThong, 11.5F, System.Drawing.FontStyle.Regular);
                txtContent.StateCommon.Content.Color1 = System.Drawing.Color.FromArgb(40, 40, 40);
                txtContent.StateCommon.Content.Padding = new Padding(0);
                var panelBottom = new Panel { Dock = DockStyle.Bottom, Height = 75, BackColor = System.Drawing.Color.WhiteSmoke };
                var btnNo = new Krypton.Toolkit.KryptonButton { Text = "Hủy bỏ", Width = 140, Height = 42, DialogResult = DialogResult.No };
                btnNo.StateCommon.Content.ShortText.Font = new System.Drawing.Font(Module_HeThong.TenFontHeThong, 10.5F, System.Drawing.FontStyle.Bold);
                btnNo.StateCommon.Border.Rounding = 6;
                btnNo.Click += (s, ev) => ketQuaDongY = false;
                var btnYes = new Krypton.Toolkit.KryptonButton { Text = "Đồng ý", Width = 140, Height = 42, DialogResult = DialogResult.Yes };
                btnYes.StateCommon.Content.ShortText.Font = new System.Drawing.Font(Module_HeThong.TenFontHeThong, 10.5F, System.Drawing.FontStyle.Bold);
                btnYes.StateCommon.Border.Rounding = 6;
                btnYes.Click += (s, ev) => ketQuaDongY = true;
                int totalWidth = btnYes.Width + 20 + btnNo.Width;
                int startX = (formAo.Width - totalWidth) / 2;
                btnYes.Location = new System.Drawing.Point(startX, 16);
                btnNo.Location = new System.Drawing.Point(startX + btnYes.Width + 20, 16);
                panelBottom.Controls.Add(btnYes); panelBottom.Controls.Add(btnNo);
                panelContent.Controls.Add(picIcon); panelContent.Controls.Add(txtContent); panelContent.Controls.Add(separator);
                txtContent.BringToFront(); picIcon.BringToFront(); separator.SendToBack();
                formAo.Controls.Add(panelContent); formAo.Controls.Add(panelTop); formAo.Controls.Add(panelBottom);
                formAo.AcceptButton = btnYes; formAo.CancelButton = btnNo;
                formAo.Shown += (s, ev) => btnNo.Focus();
                formAo.ShowDialog(this);
            }
            return ketQuaDongY;
        }
        /// <summary>Form ảo hiển thị lỗi hệ thống (đỏ thẫm) kèm nút Copy lỗi.</summary>
        private void HienThiFormAo_Loi(string tieuDe, string noiDungLoi)
        {
            string noiDungChuan = noiDungLoi.Replace("\n", Environment.NewLine);
            using (var formAo = new FormAoBase())
            {
                formAo.Text = "Hệ thống ghi nhận sự cố";
                formAo.Size = new System.Drawing.Size(950, 560);
                formAo.FormBorderStyle = FormBorderStyle.FixedDialog;
                formAo.MaximizeBox = false; formAo.MinimizeBox = false; formAo.ShowIcon = false;
                formAo.ShowInTaskbar = false;
                var panelTop = new Krypton.Toolkit.KryptonPanel { Dock = DockStyle.Top, Height = 65, Padding = new Padding(25, 20, 20, 5) };
                panelTop.StateCommon.Color1 = System.Drawing.Color.White;
                var lblTitle = new Krypton.Toolkit.KryptonLabel { Text = tieuDe.ToUpper(), Dock = DockStyle.Fill, AutoSize = false };
                lblTitle.StateCommon.ShortText.Font = new System.Drawing.Font(Module_HeThong.TenFontHeThong, 12F, System.Drawing.FontStyle.Bold);
                lblTitle.StateCommon.ShortText.Color1 = System.Drawing.Color.FromArgb(198, 40, 40);
                panelTop.Controls.Add(lblTitle);
                var separator = new Label { Height = 1, Dock = DockStyle.Top, BackColor = System.Drawing.Color.FromArgb(240, 200, 200), Margin = new Padding(0, 5, 0, 10) };
                var panelContent = new Krypton.Toolkit.KryptonPanel { Dock = DockStyle.Fill, Padding = new Padding(20, 15, 25, 20) };
                panelContent.StateCommon.Color1 = System.Drawing.Color.White;
                var picIcon = new PictureBox { Image = System.Drawing.SystemIcons.Error.ToBitmap(), SizeMode = PictureBoxSizeMode.CenterImage, Size = new System.Drawing.Size(50, 50), Location = new System.Drawing.Point(20, 15) };
                var txtContent = new Krypton.Toolkit.KryptonTextBox
                {
                    Text = noiDungChuan,
                    ReadOnly = true,
                    Multiline = true,
                    WordWrap = true,
                    ScrollBars = ScrollBars.Vertical,
                    Location = new System.Drawing.Point(80, 15),
                    Width = formAo.Width - 110,
                    Height = panelContent.Height - 35,
                    Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
                };
                txtContent.StateCommon.Back.Color1 = System.Drawing.Color.White;
                txtContent.StateCommon.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.None;
                txtContent.StateCommon.Content.Font = new System.Drawing.Font(Module_HeThong.TenFontHeThong, 10.5F, System.Drawing.FontStyle.Regular);
                txtContent.StateCommon.Content.Color1 = System.Drawing.Color.FromArgb(40, 40, 40);
                txtContent.StateCommon.Content.Padding = new Padding(0);
                var panelBottom = new Panel { Dock = DockStyle.Bottom, Height = 60, BackColor = System.Drawing.Color.WhiteSmoke };
                var btnCopy = new Krypton.Toolkit.KryptonButton { Text = "Sao chép mã lỗi", Width = 160, Height = 35 };
                btnCopy.StateCommon.Content.ShortText.Font = new System.Drawing.Font(Module_HeThong.TenFontHeThong, 9.5F, System.Drawing.FontStyle.Bold);
                btnCopy.Click += (s, ev) => { try { Clipboard.SetText(noiDungChuan); MessageBox.Show(formAo, "Đã sao chép mã lỗi.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information); } catch { } };
                var btnClose = new Krypton.Toolkit.KryptonButton { Text = "Đóng", Width = 100, Height = 35, DialogResult = DialogResult.OK };
                btnClose.StateCommon.Content.ShortText.Font = new System.Drawing.Font(Module_HeThong.TenFontHeThong, 9.5F, System.Drawing.FontStyle.Bold);
                int totalWidth = btnCopy.Width + 15 + btnClose.Width;
                int startX = (formAo.Width - totalWidth) / 2;
                btnCopy.Location = new System.Drawing.Point(startX, 12);
                btnClose.Location = new System.Drawing.Point(startX + btnCopy.Width + 15, 12);
                panelBottom.Controls.Add(btnCopy); panelBottom.Controls.Add(btnClose);
                panelContent.Controls.Add(picIcon); panelContent.Controls.Add(txtContent); panelContent.Controls.Add(separator);
                txtContent.BringToFront(); picIcon.BringToFront(); separator.SendToBack();
                formAo.Controls.Add(panelContent); formAo.Controls.Add(panelTop); formAo.Controls.Add(panelBottom);
                formAo.AcceptButton = btnClose; formAo.CancelButton = btnClose;
                formAo.Shown += (s, ev) => btnClose.Focus();
                Debug.WriteLine($"[ERR_UI] {tieuDe} - {noiDungChuan}");
                formAo.ShowDialog(this);
            }
        }
        private string MaHoaAnToan(string plainText)
        {
            // Không mã hóa được thì để lỗi nổi lên (giao dịch hoàn tác): không bao giờ ghi chữ thường vào danh sách gốc
            return string.IsNullOrEmpty(plainText) ? string.Empty : Module_BaoMatAES.MaHoa(plainText);
        }
        private string GiaiMaAnToan(object cipherObject)
        {
            if (cipherObject == null || cipherObject == DBNull.Value) return string.Empty;
            string cipherText = cipherObject.ToString() ?? string.Empty;
            if (string.IsNullOrEmpty(cipherText)) return string.Empty;
            try { return Module_BaoMatAES.GiaiMa(cipherText); }
            catch { return cipherText; }   // dữ liệu thô chưa mã hóa
        }
        /// <summary>
        /// Đồng bộ ngược từ DanhSach_Nhap sang DanhSach gốc:
        /// - Đối chiếu theo Số hiệu: đã có thì cập nhật STT/ThuTuSapXep, chưa có thì thêm mới (mã hóa AES).
        /// </summary>
        private void xoaTimKiem_ToolStripMenuItem_Click(object sender, EventArgs e)
            => kryptonButton_LamMoiCacOTimKiem.PerformClick();
        private void lamMoiTrang_ToolStripMenuItem_Click(object sender, EventArgs e)
            => kryptonButton_RefershCSDL.PerformClick();
        private void diChuyenLen_ToolStripMenuItem_Click(object sender, EventArgs e)
            => kryptonButton1_DiChuyenDataCBCSLen.PerformClick();
        private void diChuyenXuong_ToolStripMenuItem_Click(object sender, EventArgs e)
            => kryptonButton1_DiChuyenDataCBCSXuong.PerformClick();
        private void dongFrom_ToolStripMenuItem_Click(object sender, EventArgs e)
            => kryptonButton1_DongForm.PerformClick();
        private void xuatTepMau_ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_dangXuLyHuongDan || !_daNapXong || _dtGoc == null) return;
            _dangXuLyHuongDan = true;
            try
            {
                string msg = "QUY TRÌNH THÊM DỮ LIỆU TỪ TỆP EXCEL:\n\n" +
                             "  1. Xuất tệp Excel mẫu từ hệ thống.\n" +
                             "  2. Nhập thông tin vào tệp Excel vừa xuất.\n" +
                             "  3. Tải tệp đó ngược lại vào phần mềm.\n\n" +
                             "💡 Mẹo thao tác: Nhấn chuột phải vào lưới danh sách → Chọn \"Nhập kết quả phân loại từ đơn vị\".\n\n" +
                             $" {Module_HeThong.Tu_dong_chi} có muốn bắt đầu bằng việc xuất tệp Excel mẫu ngay bây giờ không?";
                if (!HienThiFormAo_XacNhan("HƯỚNG DẪN THÊM DỮ LIỆU", msg)) return;
                Module_XuatNhapDuLieuThiDua.ThucThiXuatExcel(this, true, _dtGoc);
                Module_NhatKy.GhiNhatKy(Module_TaiKhoan.TenTaiKhoan_RAM, "Thêm dữ liệu cán bộ", $"Vào lúc {DateTime.Now:HH:mm:ss}");
            }
            catch (Exception ex)
            {
                HienThiFormAo_Loi("LỖI HỆ THỐNG", $"Đã xảy ra sự cố trong quá trình hướng dẫn:\n{ex.Message}");
            }
            finally
            {
                _dangXuLyHuongDan = false;
            }
        }
        private bool _tuDongNhapExcelSauKhiDongForm;
        private void nhapDuLieuTuTepExcel_ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _tuDongNhapExcelSauKhiDongForm = true;
            kryptonButton1_DongForm.PerformClick();
        }
        private static string KhoaNguoi(string? hoTen, string? namSinh, string? donVi)
            => $"{hoTen?.Trim()}\u0001{namSinh?.Trim()}\u0001{donVi?.Trim()}";

        // [2] THAY THẾ NGUYÊN HÀM: DongBoDuLieuSangDanhSachGoc
        //     Khác bản cũ đúng 2 chỗ (có đánh dấu ★):
        //     ★ Khóa Số hiệu được Trim ở cả 2 phía (cũ: chỉ Trim phía DanhSach_Nhap -> lệch 1 khoảng trắng là
        //       bị coi là "người mới" -> chèn trùng, STT cũ giữ nguyên -> thứ tự sai và lưu vào CSDL)
        //     ★ Cuối transaction đánh lại STT liên tục 1..n (STT ASC, ID ASC) -> không bao giờ còn STT trùng/hở
        // -------------------------------------------------------------------------------------
        private bool DongBoDuLieuSangDanhSachGoc()
        {
            using var conn = new SqliteConnection(_connectionString);
            conn.Open();
            using var transaction = conn.BeginTransaction();
            try
            {
                HashSet<string> cotDanhSach = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                using (var cmd = new SqliteCommand($"PRAGMA table_info({BangGoc});", conn, transaction))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string? tenCot = reader["name"]?.ToString();
                        if (!string.IsNullOrWhiteSpace(tenCot)) cotDanhSach.Add(tenCot);
                    }
                }
                if (cotDanhSach.Count == 0)
                    throw new InvalidOperationException("Không tìm thấy bảng DanhSach hoặc bảng DanhSach không có cột.");
                if (!cotDanhSach.Contains("ThuTuSapXep"))
                {
                    using (var cmdAdd = new SqliteCommand($"ALTER TABLE {BangGoc} ADD COLUMN ThuTuSapXep INTEGER NOT NULL DEFAULT 0;", conn, transaction))
                        cmdAdd.ExecuteNonQuery();
                    cotDanhSach.Add("ThuTuSapXep");
                }
                DataTable dtNhap = new DataTable();
                using (var cmd = new SqliteCommand("SELECT * FROM DanhSach_Nhap ORDER BY STT ASC;", conn, transaction))
                using (var reader = cmd.ExecuteReader())
                {
                    dtNhap.Load(reader);
                }
                if (dtNhap.Rows.Count == 0)
                {
                    transaction.Commit();
                    //_ketQuaDongBo = $"Đã nạp {dtNhap.Rows.Count} CBCS từ DanhSach_Nhap vào DanhSach";
                    return true;
                }
                HashSet<string> cotDanhSachNhap = new HashSet<string>(
                    dtNhap.Columns.Cast<DataColumn>().Select(c => c.ColumnName),
                    StringComparer.OrdinalIgnoreCase);
                List<string> danhSachCotDongBo = cotDanhSach
                    .Where(c => !c.Equals("ID", StringComparison.OrdinalIgnoreCase) && cotDanhSachNhap.Contains(c))
                    .ToList();
                Dictionary<string, long> mapSoHieuToIdGoc = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);
                // Người KHÔNG có Số hiệu: nhận theo Họ tên + Năm sinh + Đơn vị, nếu không mỗi lần đồng bộ lại chèn thêm 1 bản
                var idKhongSoHieu = new Dictionary<string, Queue<long>>(StringComparer.OrdinalIgnoreCase);
                if (cotDanhSach.Contains("ID") && cotDanhSach.Contains("SoHieu"))
                {
                    using var cmdSelectGoc = new SqliteCommand($"SELECT ID, SoHieu, HoVaTen, NamSinh, DonVi FROM {BangGoc} ORDER BY STT, ID;", conn, transaction);
                    using var readerGoc = cmdSelectGoc.ExecuteReader();
                    while (readerGoc.Read())
                    {
                        if (readerGoc["ID"] == DBNull.Value) continue;
                        long id = Convert.ToInt64(readerGoc["ID"]);
                        // ★ Trim khóa phía DanhSach
                        string soHieuGoc = GiaiMaAnToan(readerGoc["SoHieu"]?.ToString() ?? string.Empty).Trim();
                        if (!string.IsNullOrWhiteSpace(soHieuGoc) && !mapSoHieuToIdGoc.ContainsKey(soHieuGoc))
                            mapSoHieuToIdGoc[soHieuGoc] = id;
                        else if (string.IsNullOrWhiteSpace(soHieuGoc))
                        {
                            string khoa = KhoaNguoi(GiaiMaAnToan(readerGoc["HoVaTen"]), GiaiMaAnToan(readerGoc["NamSinh"]), GiaiMaAnToan(readerGoc["DonVi"]));
                            if (!idKhongSoHieu.TryGetValue(khoa, out var hangDoi)) idKhongSoHieu[khoa] = hangDoi = new Queue<long>();
                            hangDoi.Enqueue(id);
                        }
                    }
                }
                string updateSql = $@"
UPDATE {BangGoc}
SET STT = $STT,
    ThuTuSapXep = $STT
WHERE ID = $ID;";
                string insertColumns = string.Join(", ", danhSachCotDongBo.Select(c => $"\"{c}\""));
                string insertValues = string.Join(", ", danhSachCotDongBo.Select(c => $"${c}"));
                string insertSql = $"INSERT INTO {BangGoc} ({insertColumns}) VALUES ({insertValues});";
                using var cmdUpdate = new SqliteCommand(updateSql, conn, transaction);
                cmdUpdate.Parameters.Add("$STT", SqliteType.Integer);
                cmdUpdate.Parameters.Add("$ID", SqliteType.Integer);
                using var cmdInsert = new SqliteCommand(insertSql, conn, transaction);
                foreach (string tenCot in danhSachCotDongBo)
                    cmdInsert.Parameters.Add($"${tenCot}", SqliteType.Text);
                foreach (DataRow rowNhap in dtNhap.Rows)
                {
                    string soHieuPlain = rowNhap.Table.Columns.Contains("SoHieu") && rowNhap["SoHieu"] != DBNull.Value
                        ? rowNhap["SoHieu"]?.ToString()?.Trim() ?? string.Empty
                        : string.Empty;
                    int sttThucTe = 0;
                    if (rowNhap.Table.Columns.Contains("STT") && rowNhap["STT"] != DBNull.Value)
                        int.TryParse(rowNhap["STT"].ToString(), out sttThucTe);
                    long existingId = 0;
                    bool daTonTai = !string.IsNullOrWhiteSpace(soHieuPlain) && mapSoHieuToIdGoc.TryGetValue(soHieuPlain, out existingId);
                    if (!daTonTai && soHieuPlain.Length == 0
                        && idKhongSoHieu.TryGetValue(KhoaNguoi(rowNhap["HoVaTen"].ToString(), rowNhap["NamSinh"].ToString(), rowNhap["DonVi"].ToString()), out var cho)
                        && cho.Count > 0)
                    {
                        existingId = cho.Dequeue();
                        daTonTai = true;
                    }
                    if (daTonTai)
                    {
                        cmdUpdate.Parameters["$STT"].Value = sttThucTe;
                        cmdUpdate.Parameters["$ID"].Value = existingId;
                        cmdUpdate.ExecuteNonQuery();
                    }
                    else
                    {
                        foreach (string tenCot in danhSachCotDongBo)
                        {
                            object giaTri = DBNull.Value;
                            if (rowNhap.Table.Columns.Contains(tenCot) && rowNhap[tenCot] != DBNull.Value)
                            {
                                if (tenCot.Equals("STT", StringComparison.OrdinalIgnoreCase) ||
                                    tenCot.Equals("ThuTuSapXep", StringComparison.OrdinalIgnoreCase))
                                {
                                    giaTri = sttThucTe;
                                }
                                else
                                {
                                    giaTri = MaHoaAnToan(rowNhap[tenCot]?.ToString() ?? string.Empty);
                                }
                            }
                            cmdInsert.Parameters[$"${tenCot}"].Value = giaTri;
                        }
                        cmdInsert.ExecuteNonQuery();
                    }
                }
                // ★ Đánh lại STT liên tục trong CÙNG transaction (an toàn nếu còn dòng lệch/trùng STT từ trước)
                string chuanHoaSttSql = $@"
WITH Ranked AS (
    SELECT ID, ROW_NUMBER() OVER (ORDER BY STT ASC, ID ASC) AS NewSTT
    FROM {BangGoc}
)
UPDATE {BangGoc}
SET STT = (SELECT NewSTT FROM Ranked WHERE Ranked.ID = {BangGoc}.ID),
    ThuTuSapXep = (SELECT NewSTT FROM Ranked WHERE Ranked.ID = {BangGoc}.ID);";
                using (var cmdChuanHoa = new SqliteCommand(chuanHoaSttSql, conn, transaction))
                    cmdChuanHoa.ExecuteNonQuery();
                transaction.Commit();
                //_ketQuaDongBo = $"Đã nạp {dtNhap.Rows.Count} CBCS từ DanhSach_Nhap vào DanhSach";
                return true;
            }
            catch
            {
                try { transaction.Rollback(); } catch { }
                throw;
            }
        }
        // -------------------------------------------------------------------------------------
        // [1] THAY THẾ NGUYÊN HÀM: Form2_3_PhanLoai_NhapCBCS_FormClosed
        //     - Ghi DanhSach_Nhap -> DanhSach chạy NỀN (không đứng UI)
        //     - Luôn xóa Module_DataCache sau khi ghi (trước đây không xóa -> Form2_2_PhanLoai_DanhSach nạp lại bản cache cũ)
        //     - Chỉ MỘT nơi nạp lại Form2_2_PhanLoai_DanhSach (trước đây Form2_3_PhanLoai_NhapCBCS và Form2_2_PhanLoai_DanhSach cùng nạp, chạy chồng nhau)
        // -------------------------------------------------------------------------------------
        /// <summary>
        /// Người dùng rời trang (bấm menu khác / thoát phần mềm) khi trang nhập liệu còn mở: ghi ngay những gì đã thêm /
        /// sắp xếp vào danh sách gốc rồi nơi gọi mới đóng form. Trước đây form nằm lại phía dưới với bản sao cũ: người vừa
        /// thêm không hiện ở trang nào, và lần đóng sau đó có thể chèn lại người đã xóa ở trang Phân loại.
        /// Ghi đồng bộ (các việc trong hàng đợi ghi không gọi ngược giao diện). false = chưa ghi được, đã báo lỗi.
        /// </summary>
        internal bool GhiDuLieuTruocKhiRoiTrang()
        {
            _timerDongBo?.Stop();
            if (_bangNhapHong) return true;
            // Không còn gì chưa ghi và không có lượt ghi ngầm đang chạy
            if (!_coThayDoiDuLieu && !_dangThem && _chuoiGhiDb.IsCompleted) return true;
            try
            {
                Cursor.Current = Cursors.WaitCursor;
                try { _chuoiGhiDb.GetAwaiter().GetResult(); } catch { /* lỗi ghi nền đã được báo riêng */ }
                if (_coThayDoiDuLieu || _dangThem)
                {
                    DongBoDuLieuSangDanhSachGoc();
                    _form6CanNapLai = true;
                }
                _coThayDoiDuLieu = false;   // FormClosed không ghi lần nữa
                Module_NhatKy.GhiNhatKy(
                    Module_TaiKhoan.TenTaiKhoan_RAM ?? "Admin",
                    "Rời trang nhập liệu: tự động đồng bộ dữ liệu từ DanhSach_Nhap vào DanhSach",
                    $"Vào lúc {DateTime.Now:HH:mm:ss}");
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Chưa ghi được dữ liệu vừa nhập vào danh sách:\n{ex.Message}", "Cảnh báo CSDL",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            finally { Cursor.Current = Cursors.Default; }
        }
        private async void Form2_3_PhanLoai_NhapCBCS_FormClosed(object? sender, FormClosedEventArgs e)
        {
            if (_timerLoc != null)
            {
                _timerLoc.Stop();
                _timerLoc.Dispose();
                _timerLoc = null;
            }
            _timerDongBo?.Stop();
            _timerDongBo?.Dispose();
            _timerDongBo = null;

            var formCha = Application.OpenForms.OfType<Form1_5_HeThong_KhungChinh>().FirstOrDefault();
            if (formCha != null) formCha.CapNhatTieuDe("Trang phân loại thi đua");
            bool yeuCauNhapExcel = _tuDongNhapExcelSauKhiDongForm;
            _tuDongNhapExcelSauKhiDongForm = false;
            // 1. Ghi phần còn lại (nếu đóng bằng đường khác nút Đóng) và 2. nạp lại Form2_2_PhanLoai_DanhSach nếu danh sách đã đổi.
            //    Không đổi gì thì không đụng tới Form2_2_PhanLoai_DanhSach: giữ nguyên dòng đang chọn, vị trí cuộn.
            await DongBoVaLamMoiPhanLoaiAsync();
            // Đã ghi hết sang danh sách gốc (có mã hóa): xóa bản chữ thường. Chưa ghi được thì giữ lại.
            if (!_coThayDoiDuLieu)
            {
                string csdl2 = Module_DanduongGPS.DuongDanCSDL2;
                _ = _chuoiGhiDb.ContinueWith(_ => Module_BangNhapTam.XoaKhiDongForm(csdl2, _theBangNhap), TaskScheduler.Default);
            }
            var frm6 = TimPhanLoaiDangMo();

            // 3. Có yêu cầu nhập Excel -> làm sau khi Form2_2_PhanLoai_DanhSach đã nạp xong (không cần Task.Delay đoán giờ nữa)
            if (yeuCauNhapExcel && frm6 != null && !frm6.IsDisposed && frm6.IsHandleCreated)
            {
                try
                {
                    frm6.YeuCauNhapDuLieuTuFileExcel();
                }
                catch (Exception ex)
                {
                    Debug.WriteLine("Lỗi yêu cầu Form2_2_PhanLoai_DanhSach nhập Excel: " + ex);
                }
            }
        }
        //  NHÃN THEO PHIÊN BẢN
        //private void CapNhatLabelTheoPhienBan() => ApDungNhanTheoPhienBan(KiemTraLaTanBinh());
        private void ApDungNhanTheoPhienBan(bool laTanBinh)
        {
            try
            {
                string doiTuongThuong = laTanBinh ? Module_TaiKhoan.TenTB_Thuong : "CBCS";
                groupBox1_TimKiemThongTinCBCS.Text = $"1. Tìm kiếm thông tin {doiTuongThuong}";
                groupBox3_ThongTinCBCS.Text = $"3. Nhập dữ liệu để thêm mới thông tin {doiTuongThuong}";
                groupBox1.Text = $"4. Danh sách thông tin {doiTuongThuong}";
                textBox_SoHieu.ReadOnly = false;
                textBox_SoHieu.Enabled = true;
                Color mauNen = laTanBinh ? Color.FromArgb(198, 239, 206) : Color.White;
                if (textBox_SoHieu is Krypton.Toolkit.KryptonTextBox kSoHieu)
                    kSoHieu.StateCommon.Back.Color1 = mauNen;
                else
                    textBox_SoHieu.BackColor = mauNen;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật giao diện theo phiên bản:\n" + ex.Message, Module_HeThong.TieuDe_Loi, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        //  CLICK DÒNG -> ĐỔ LÊN Ô NHẬP
        private void KryptonDataGridView1_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = kryptonDataGridView1.Rows[e.RowIndex];
            if (row.DataBoundItem is not DataRowView drv) return;
            var dto = new CanBoDTO
            {
                ID = drv["ID"] != DBNull.Value ? Convert.ToInt32(drv["ID"]) : 0,
                HoVaTen = drv["HoVaTen"]?.ToString() ?? "",
                SoHieu = drv["SoHieu"]?.ToString() ?? "",
                NamSinh = drv["NamSinh"]?.ToString() ?? "",
                QueQuan = drv["QueQuan"]?.ToString() ?? "",
                NgayVaoCAND = drv["NgayVaoCAND"]?.ToString() ?? "",
                CapBac = drv["CapBac"]?.ToString() ?? "",
                ChucVu = drv["ChucVu"]?.ToString() ?? "",
                DonVi = drv["DonVi"]?.ToString() ?? "",
                PhanLoai = drv["PhanLoai"]?.ToString() ?? "",
                GhiChu = drv["GhiChu"]?.ToString() ?? ""
            };
            //_currentSelectedID = dto.ID;
            textBox_HoVaTen.Text = dto.HoVaTen;
            textBox_SoHieu.Text = dto.SoHieu;
            textBox_NamSinh.Text = dto.NamSinh;
            textBox_QueQuan.Text = dto.QueQuan;
            textBox_NgayVaoCAND.Text = dto.NgayVaoCAND;
            textBox_CapBac.Text = dto.CapBac;
            textBox_GhiChu.Text = dto.GhiChu;
            SetComboBoxValue(comboBox_ChucVu, dto.ChucVu);
            SetComboBoxValue(comboBox_DonVi, dto.DonVi);
            SetComboBoxValue(comboBox_PhanLoai, dto.PhanLoai);
            // Tân binh: khóa ô Số hiệu để bảo vệ mã ID cấp phát
            textBox_SoHieu.ReadOnly = KiemTraLaTanBinh();
        }
        //  THÊM MỚI
        private sealed class KetQuaThem
        {
            public string? CanhBao;
            public bool FocusHoTen;
        }
        private async void btnThemMoi_Click(object sender, EventArgs e)
        {
            if (!_daNapXong || _dangThem || _dangDong || _dtGoc == null) return;
            bool laTanBinh = KiemTraLaTanBinh();
            // Tân binh: LUÔN cấp ID mới (dò trên RAM, tức thì)
            if (laTanBinh) textBox_SoHieu.Text = SinhSoHieuTanBinhTiepTheo();
            var dto = LayDuLieuTuForm();
            if (string.IsNullOrWhiteSpace(dto.HoVaTen))
            {
                MessageBox.Show($"Vui lòng nhập Họ và tên {(laTanBinh ? Module_TaiKhoan.TenTB_Thuong : "CBCS")} cần thêm mới!",
                                "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox_HoVaTen.Focus();
                return;
            }
            if (!laTanBinh && string.IsNullOrWhiteSpace(dto.SoHieu))
            {
                MessageBox.Show("Vui lòng nhập Số hiệu CAND!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox_SoHieu.Focus();
                return;
            }
            _dangThem = true;
            try
            {
                toolStripStatusLabel1.Text = "Đang thêm dữ liệu...";
                // Toàn bộ thao tác CSDL chạy NỀN trong hàng đợi -> giao diện không đứng
                KetQuaThem kq = await XepHangGhiDb(() => ThemMoiTrongCSDL(dto, laTanBinh));
                if (IsDisposed || Disposing) return;
                if (kq.CanhBao != null)
                {
                    MessageBox.Show(kq.CanhBao, "Trùng dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    if (kq.FocusHoTen) textBox_HoVaTen.Focus(); else textBox_SoHieu.Focus();
                    CapNhatThanhTrangThaiStatusStrip(_dtGoc?.DefaultView.Count ?? 0);
                    return;
                }
                DanhDauThayDoi();
                await LoadDuLieuLenGridAsync();
                if (IsDisposed || Disposing) return;
                if (!laTanBinh)
                {
                    ChonDongVuaThemTheoSoHieu(dto.SoHieu);
                }
                else if (_dtGoc != null && _dtGoc.Rows.Count > 0)
                {
                    long maxId = _dtGoc.AsEnumerable().Max(r => Convert.ToInt64(r["ID"]));
                    DatLaiViTriChonTheoID((int)maxId);
                }
                XoaTrangCacControl();
                string noiDungThongBao = $"Thêm dữ liệu {(laTanBinh ? Module_TaiKhoan.TenTB_Thuong : "cán bộ")} thành công: {dto.HoVaTen}";
                toolStripStatusLabel1.Text = noiDungThongBao;
                Module_NhatKy.GhiNhatKy(
                    Module_TaiKhoan.TenTaiKhoan_RAM ?? "Admin",
                    $"Thêm dữ liệu {(laTanBinh ? Module_TaiKhoan.TenTB_Thuong : "cán bộ")}",
                    $"{noiDungThongBao} lúc {DateTime.Now:HH:mm:ss}");
                await Task.Delay(1500);
                if (IsDisposed || Disposing) return;
                CapNhatThanhTrangThaiStatusStrip(_dtGoc?.DefaultView.Count ?? 0);
            }
            catch (Exception ex)
            {
                Module_NhatKy.GhiNhatKy(
                    Module_TaiKhoan.TenTaiKhoan_RAM ?? "Admin",
                    $"Thêm dữ liệu {(laTanBinh ? Module_TaiKhoan.TenTB_Thuong : "cán bộ chiến sĩ")} bị lỗi: " + ex.Message,
                    $"Vào lúc {DateTime.Now:HH:mm:ss}");
                MessageBox.Show($"Lỗi khi lưu dữ liệu: {ex.Message}", "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _dangThem = false;
            }
        }
        /// <summary>Chạy NỀN. Kiểm tra trùng -> dồn STT -> chèn -> đánh lại STT liên tục (một transaction).</summary>
        private KetQuaThem ThemMoiTrongCSDL(CanBoDTO dto, bool laTanBinh)
        {
            using var conn = new SqliteConnection(_connectionString);
            conn.Open();
            using var transaction = conn.BeginTransaction();
            if (!laTanBinh)
            {
                const string checkQuery = @"
                SELECT COUNT(1) 
                FROM DanhSach_Nhap 
                WHERE TRIM(SoHieu) = TRIM($SoHieu) COLLATE NOCASE;";   // "h40769" và "H40769" là một người, đúng như lúc ghi về danh sách gốc
                using var checkCmd = new SqliteCommand(checkQuery, conn, transaction);
                checkCmd.Parameters.AddWithValue("$SoHieu", dto.SoHieu.Trim());
                if (Convert.ToInt64(checkCmd.ExecuteScalar()) > 0)
                    return new KetQuaThem { CanhBao = $"Số hiệu CAND [{dto.SoHieu}] đã tồn tại!" };
            }
            else
            {
                const string checkTBQuery = @"
                SELECT COUNT(1) 
                FROM DanhSach_Nhap 
                WHERE TRIM(HoVaTen) = TRIM($HoVaTen) 
                  AND TRIM(NamSinh) = TRIM($NamSinh) 
                  AND TRIM(DonVi) = TRIM($DonVi);";
                using var checkTBCmd = new SqliteCommand(checkTBQuery, conn, transaction);
                checkTBCmd.Parameters.AddWithValue("$HoVaTen", dto.HoVaTen.Trim());
                checkTBCmd.Parameters.AddWithValue("$NamSinh", (dto.NamSinh ?? "").Trim());
                checkTBCmd.Parameters.AddWithValue("$DonVi", (dto.DonVi ?? "").Trim());
                if (Convert.ToInt64(checkTBCmd.ExecuteScalar()) > 0)
                    return new KetQuaThem
                    {
                        CanhBao = $"{Module_TaiKhoan.TenTB_Hoa} [{dto.HoVaTen}] thuộc đơn vị [{dto.DonVi}] đã tồn tại trong danh sách!",
                        FocusHoTen = true
                    };
            }
            // STT lớn nhất của đơn vị đó (+1); đơn vị chưa có ai -> cuối danh sách
            string tenDonVi = (dto.DonVi ?? "").Trim();
            int targetSTT;
            const string maxSttDonViQuery = @"
            SELECT MAX(STT) 
            FROM DanhSach_Nhap 
            WHERE TRIM(DonVi) = TRIM($DonVi);";
            using (var maxCmd = new SqliteCommand(maxSttDonViQuery, conn, transaction))
            {
                maxCmd.Parameters.AddWithValue("$DonVi", tenDonVi);
                object? result = maxCmd.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                {
                    targetSTT = Convert.ToInt32(result) + 1;
                }
                else
                {
                    using var maxAllCmd = new SqliteCommand("SELECT IFNULL(MAX(STT), 0) + 1 FROM DanhSach_Nhap;", conn, transaction);
                    targetSTT = Convert.ToInt32(maxAllCmd.ExecuteScalar());
                }
            }
            const string shiftQuery = @"
            UPDATE DanhSach_Nhap 
            SET STT = STT + 1, 
                ThuTuSapXep = ThuTuSapXep + 1 
            WHERE STT >= $TargetSTT;";
            using (var shiftCmd = new SqliteCommand(shiftQuery, conn, transaction))
            {
                shiftCmd.Parameters.AddWithValue("$TargetSTT", targetSTT);
                shiftCmd.ExecuteNonQuery();
            }
            const string insertQuery = @"
            INSERT INTO DanhSach_Nhap (
                STT, HoVaTen, SoHieu, NamSinh, QueQuan, NgayVaoCAND,
                CapBac, ChucVu, DonVi, PhanLoai, GhiChu, ThuTuSapXep, ThoiGianTao
            ) 
            VALUES (
                $STT, $HoVaTen, $SoHieu, $NamSinh, $QueQuan, $NgayVaoCAND,
                $CapBac, $ChucVu, $DonVi, $PhanLoai, $GhiChu, $STT, $ThoiGianTao
            );";
            using (var cmd = new SqliteCommand(insertQuery, conn, transaction))
            {
                cmd.Parameters.AddWithValue("$STT", targetSTT);
                cmd.Parameters.AddWithValue("$HoVaTen", dto.HoVaTen ?? "");
                cmd.Parameters.AddWithValue("$SoHieu", dto.SoHieu ?? "");
                cmd.Parameters.AddWithValue("$NamSinh", dto.NamSinh ?? "");
                cmd.Parameters.AddWithValue("$QueQuan", dto.QueQuan ?? "");
                cmd.Parameters.AddWithValue("$NgayVaoCAND", dto.NgayVaoCAND ?? "");
                cmd.Parameters.AddWithValue("$CapBac", dto.CapBac ?? "");
                cmd.Parameters.AddWithValue("$ChucVu", dto.ChucVu ?? "");
                cmd.Parameters.AddWithValue("$DonVi", dto.DonVi ?? "");
                cmd.Parameters.AddWithValue("$PhanLoai", dto.PhanLoai ?? "");
                cmd.Parameters.AddWithValue("$GhiChu", dto.GhiChu ?? "");
                cmd.Parameters.AddWithValue("$ThoiGianTao", DateTime.Now.ToString(Module_HeThong.DinhDang_NgayGio_CSDL));
                cmd.ExecuteNonQuery();
            }
            const string reindexSttQuery = @"
            WITH Ranked AS (
                SELECT ROWID, ROW_NUMBER() OVER (ORDER BY STT ASC) AS NewSTT 
                FROM DanhSach_Nhap
            )
            UPDATE DanhSach_Nhap 
            SET STT = (SELECT NewSTT FROM Ranked WHERE Ranked.ROWID = DanhSach_Nhap.ROWID), 
                ThuTuSapXep = (SELECT NewSTT FROM Ranked WHERE Ranked.ROWID = DanhSach_Nhap.ROWID);";
            using (var reindexCmd = new SqliteCommand(reindexSttQuery, conn, transaction))
            {
                reindexCmd.ExecuteNonQuery();
            }
            transaction.Commit();
            return new KetQuaThem();
        }
        // [3] HÀM MỚI (thêm vào class Form2_3_PhanLoai_NhapCBCS): tìm đúng Form2_2_PhanLoai_DanhSach đang dùng
        // -------------------------------------------------------------------------------------
        private static Form2_2_PhanLoai_DanhSach? TimPhanLoaiDangMo()
        {
            var f = Form2_2_PhanLoai_DanhSach.Instance;
            if (f != null && !f.IsDisposed) return f;
            return Application.OpenForms.OfType<Form2_2_PhanLoai_DanhSach>().FirstOrDefault(x => !x.IsDisposed);
        }
    } //Ngoài luồng
    /// <summary>DataGridView thường đã bật double-buffer: vẽ/cuộn nhanh hơn nhiều so với KryptonDataGridView.</summary>
    public class LuoiDuLieuNhe : DataGridView
    {
        public LuoiDuLieuNhe()
        {
            DoubleBuffered = true;
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint, true);
        }
    }
    public class CanBoDTO
    {
        public int ID { get; set; }
        public int STT { get; set; }
        public string HoVaTen { get; set; } = string.Empty;
        public string SoHieu { get; set; } = string.Empty;
        public string NamSinh { get; set; } = string.Empty;
        public string QueQuan { get; set; } = string.Empty;
        public string NgayVaoCAND { get; set; } = string.Empty;
        public string CapBac { get; set; } = string.Empty;
        public string ChucVu { get; set; } = string.Empty;
        public string DonVi { get; set; } = string.Empty;
        public string PhanLoai { get; set; } = string.Empty;
        public string GhiChu { get; set; } = string.Empty;
        public int ThuTuSapXep { get; set; }
    }
}
/////Phiên bản 5 - Tối ưu mở form tức thì
/////