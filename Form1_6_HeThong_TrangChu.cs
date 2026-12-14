///TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026
using Krypton.Toolkit;
using Microsoft.Data.Sqlite;
using System.Collections.Concurrent;
using System.Data;
using System.Diagnostics;
using System.Globalization;   // thêm vào đầu file
using System.Runtime.InteropServices;
using System.Text;
namespace PhanMemThiDua2026
{
    //TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026
    public partial class Form1_6_HeThong_TrangChu : Form
    {
        private readonly string _csdl2Path = Module_DanduongGPS.DuongDanCSDL2;
        private Form7_6_CongCu_MayTinh? formTinhToan;
        private Panel? piePanel;
        //private int highlightedSlice = -1;
        private Dictionary<string, int> pieData = new Dictionary<string, int>();
        // (MỚI v4) Lát biểu đồ theo quy tắc Bảng 2: diện tích KHÔNG chồng lấn + chú thích dạng "a/b = x%" (xem VeBieuDoTuBang2)
        private IReadOnlyList<LatBieuDo>? _latBieuDo;
        // ⭐ THÊM 3 BIẾN NÀY ĐỂ LƯU TRỮ SỐ LIỆU CHI TIẾT CHO BIỂU ĐỒ
        private int phanTramLoai1 = 0;
        private int phanTramLoai2 = 0;
        private int phanTramLoai3 = 0;
        // Tân binh / Học viên: chỉ tiêu theo số lượng cụ thể (Form6_8_CaiDat_TyLeQuyDinhE29). TheoSoLuong = false => dùng tỷ lệ % như cũ.
        private Module_ChiTieuSoLuong.CauHinh _chiTieuSoLuong;
        private int _cacheCounter = 0; // Đếm siêu nhẹ thay vì dùng .Count
                                       // private int _isClearingCache = 0;
        private bool isComboBoxInitDone = false;
        private bool _allowLoadBang2 = true;
        private readonly Icon _appIcon = null!;
        // Icon "Đạt/Chưa đạt" của Bảng 2: tự vẽ + cache dùng chung (Module_IconLuoi), không giải mã ảnh Resources lúc dựng form                                                                         // private Dictionary<string, string> _dictChiHuyD = new Dictionary<string, string>();
        private Font? _cachedGridFont;
        private Font? _cachedGridFontBold;
        private Font? _cachedGrid2HeaderFont;
        private int _cachedTongBCH = -1; // -1 nghĩa là chưa đếm
        private Module_ChiHuy.CauHinh _cauHinhChiHuy = new();   // đọc lại mỗi lần tính Bảng 1
        private string? _textGocNutMayTinh = null;
        private Image? _anhGocNutMayTinh = null;
        // Khai báo Dictionary hỗ trợ tìm kiếm không phân biệt chữ hoa/chữ thường
        //private Dictionary<string, string> _dictChiHuyD = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        private Form7_4_CongCu_XuatTepPdf _form48 = null!; // giữ sống suốt vòng đời form cha
        private string? _textGocNutXuatPdf = null;
        private Image? _anhGocNutXuatPdf = null;
        private bool _hasLoaded = false; // Cờ bảo hiểm chặn chạy trùng lặp hàm Load             
        private bool _daKhoiTaoToolTip = false;
        private string? _textGocNutKiemTra = null;
        private Image? _anhGocNutKiemTra = null;
        private Form2_7_PhanLoai_KiemTraTyLe form11 = null!;
        private string? _textGocNutTomTatThanhTich;
        private bool _dangMoMayTinh = false;
        private bool _dangMoKiemTraTyLe = false;
        //Nhóm API để gọi mở thư mục bằng File Explorer
        //  PHẦN THÊM MỚI: TỐI ƯU RAM 
        [DllImport("user32.dll")]
        private static extern bool SetForegroundWindow(IntPtr hWnd);
        [DllImport("user32.dll")]
        private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);
        [DllImport("user32.dll")]
        private static extern bool IsIconic(IntPtr hWnd);
        private const int SW_RESTORE = 9;
        //public void ResetCacheBCH()
        //{
            //_cachedTongBCH = -1;
        //}
        public Form1_6_HeThong_TrangChu()
        {
            InitializeComponent();
            TaoNutXuatPhieu();   // TRƯỚC 2 module giao diện: để nút mới có cùng biểu tượng + kiểu với các nút xuất khác
            TaoHangXemTep();     // TRƯỚC module giao diện: ô chọn được bo góc + kiểu chữ như các ô khác
            Module_BieuTuongNut.ApDung(this);   // biểu tượng nút: Hiện đại = tự vẽ, Cổ điển = ảnh gốc nhúng trong exe
            Module_HeThong.BocBoTronGiaoDien(listBox1);
            Module_GiaoDien_1_6_HeThong_TrangChu.ApDung(this);
            CoDinhThanhTienTrinh();   // gọi SAU ApDung (ApDung đổi padding/font statusStrip)
            Module_HeThong.BatDoubleBuffer(kryptonDataGridView1);
            Module_HeThong.BatDoubleBuffer(kryptonDataGridView2);
            BatDoubleBufferDeQuy(this);   // TableLayoutPanel/GroupBox/SplitContainer/Panel: giảm chớp khi layout + resize
            try
            {
                using (var ms = new System.IO.MemoryStream(Properties.Resources.ic_PhanMem))
                {
                    _appIcon = new Icon(ms);
                }
                this.Icon = _appIcon; // Gán icon cho Form
            }
            catch (Exception)
            {
                // Nếu lỗi, sử dụng icon mặc định của hệ thống để không crash app
            }
            Shown += Form1_6_HeThong_TrangChu_Shown;
            // (Load đã được đăng ký trong Designer -> bỏ đăng ký trùng)
            // ⭐ Trước đây 2 handler này được viết nhưng KHÔNG được nối -> reload khi hiện lại & dọn dẹp không bao giờ chạy
            VisibleChanged += Form1_6_HeThong_TrangChu_VisibleChanged;
            FormClosed += (_, _) => DonDep();
            Disposed += (_, _) => DonDep();   // chỉ Dispose() thì FormClosed không chạy
            InitToolTips();
            com_DeNghi.SelectedIndexChanged += Com_DeNghi_SelectedIndexChanged;
            comboBox1_ChonLoaiBaoCao.SelectedIndexChanged -= comboBox1_ChonLoaiBaoCao_SelectedIndexChanged;
            comboBox1_ChonLoaiBaoCao.SelectedIndexChanged += comboBox1_ChonLoaiBaoCao_SelectedIndexChanged;
            // ĐÚNG: Tên_Control.Tên_Sự_Kiện [+=/-=] Tên_Hàm_Xử_Lý
            comboBox1_CheDoXetThiDua.SelectedIndexChanged -= comboBox1_CheDoXetThiDua_SelectedIndexChanged;
            comboBox1_CheDoXetThiDua.SelectedIndexChanged += comboBox1_CheDoXetThiDua_SelectedIndexChanged;
            if (kryptonDataGridView2 != null)
            {
                kryptonDataGridView2.CellPainting += KryptonDataGridView2_CellPainting;
            }
            // XÓA BEGININVOKE ĐI. CHẠY TRỰC TIẾP NHƯ THẾ NÀY:
            comboBox_DiaDiem.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            comboBox_DiaDiem.AutoCompleteSource = AutoCompleteSource.ListItems;
        }
        private async void Form1_6_HeThong_TrangChu_Load(object? sender, EventArgs e)
        {
            if (_hasLoaded) return;
            _hasLoaded = true;
            try
            {
                // 1. Đăng ký sự kiện trước
                Module_DanduongGPS.OnDatabaseChanged -= SuKien_DatabaseChanged;
                Module_DanduongGPS.OnDatabaseChanged += SuKien_DatabaseChanged;
                Module_TaiKhoan.OnPhienBanThayDoi -= SuKien_PhienBanThayDoi;
                Module_TaiKhoan.OnPhienBanThayDoi += SuKien_PhienBanThayDoi;
                Form6_9_CaiDat_TyLeBanChiHuy.OnQuyDinhBCHChanged -= SuKien_DatabaseChanged;
                Form6_9_CaiDat_TyLeBanChiHuy.OnQuyDinhBCHChanged += SuKien_DatabaseChanged;
                label11.TextChanged += (s, ev) => DieuChinhCoChuLabel11();
                // 2. Nạp cấu hình và dữ liệu nhẹ
                using (Module_DoHieuNang.Doan("Form1_6_HeThong_TrangChu_Load: LoadSettings")) LoadSettings();
                // E29 + "đảm bảo bảng" đọc/ghi SQLite ở LUỒNG NỀN, chạy song song với việc đọc checkbox.
                // Trước đây LoadE29 (mở CSDL2 2 lần + giao dịch ghi CREATE/INSERT) chạy đồng bộ ngay đây, trên luồng giao diện,
                // nằm gọn trong Form1_5_HeThong_KhungChinh_Load -> chặn Form1_5_HeThong_KhungChinh hiện sau khi bấm Đăng nhập. Microsoft.Data.Sqlite không có I/O
                // bất đồng bộ thật (OpenAsync/ExecuteAsync chạy đồng bộ trên luồng gọi) nên phải đẩy bằng Task.Run.
                // (Form1_6_HeThong_TrangChu không có textBox_A1..E3 nên phần gán TextBox của LoadE29 vốn không làm gì ở đây.)
                var tacVuE29 = Task.Run(Module_QuyDinhTyLe.DocE29);
                var tacVuBang = Task.Run(async () =>
                {
                    using var conn = TaoKetNoiCSDL2(readOnly: false);
                    await conn.OpenAsync();
                    await TaoBangCheDoXetThiDuaNamNeuChuaCoAsync(conn, null!);
                });
                // (Đã bỏ 3 lệnh GetLoaiTapThe -> loai1/loai2/loai3 không bao giờ được đọc)
                // Đọc checkbox ở luồng nền: Form hiện ra ngay thay vì chờ SQLite đồng bộ
                using (Module_DoHieuNang.Khoang("Form1_6_HeThong_TrangChu_Load: đọc checkbox tự chọn ngày tháng")) await LoadCheckBoxTuDongChonNgayThangAsync();
                if (IsDisposed || Disposing) return;
                using (Module_DoHieuNang.Khoang("Form1_6_HeThong_TrangChu_Load: chờ đọc E29")) Module_QuyDinhTyLe.ApDungE29(await tacVuE29);
                if (IsDisposed || Disposing) return;
                // 3. Đảm bảo CSDL sẵn sàng
                using (Module_DoHieuNang.Khoang("Form1_6_HeThong_TrangChu_Load: chờ đảm bảo bảng CheDoXetThiDuaNam (GHI CSDL2)")) await tacVuBang;
                if (IsDisposed || Disposing) return;
                // 4. Nạp dữ liệu chính cuối cùng
                using (Module_DoHieuNang.Khoang("Form1_6_HeThong_TrangChu_Load: ReloadDuLieuAsync (TỔNG)")) await ReloadDuLieuAsync();
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Lỗi trong Form1_6_HeThong_TrangChu_Load: " + ex.Message);
            }
        }
        private SqliteConnection TaoKetNoiCSDL2(bool readOnly = false)
        {
            string path = _csdl2Path;
            if (string.IsNullOrWhiteSpace(path)) throw new InvalidOperationException("Đường dẫn CSDL2 chưa được cấu hình.");
            path = Path.GetFullPath(path);
            if (!File.Exists(path)) throw new FileNotFoundException("Không tìm thấy CSDL2.", path);
            var builder = new SqliteConnectionStringBuilder
            {
                DataSource = path,
                Mode = readOnly ? SqliteOpenMode.ReadOnly : SqliteOpenMode.ReadWrite,
                Pooling = true,
                DefaultTimeout = 10
            };
            return new SqliteConnection(builder.ConnectionString);
        }
        private void Com_DeNghi_SelectedIndexChanged(object? sender, EventArgs e)
        {
            LoadQuyDinhTheoDeNghi();
        }
        private void CapNhatLabelPhanTram()
        {
            // 1. Xác định nhãn hiển thị tương ứng (Nếu là Năm thì dùng CSTĐ, CSTT; nếu Tháng dùng Loại 1, Loại 2)
            bool isAnhXa = Module_HeThong.IsKichHoatAnhXa();
            string nhanLoai1 = isAnhXa ? Module_HeThong.PL_CSTD : Module_HeThong.Loai_1;
            string nhanLoai2 = isAnhXa ? Module_HeThong.PL_CSTT : Module_HeThong.Loai_2;
            string nhanLoai3 = isAnhXa ? Module_HeThong.PL_HTNV : Module_HeThong.Loai_3;
            var sl = _chiTieuSoLuong;
            label__PhanTramLoai1.Text = sl.TheoSoLuong ? $"{nhanLoai1}: {sl.SoLoai1} đ/c" : $"{nhanLoai1}: {phanTramLoai1}%";
            label__PhanTramLoai2.Text = sl.TheoSoLuong ? $"{nhanLoai2}: {sl.SoLoai2} đ/c" : $"{nhanLoai2}: {phanTramLoai2}%";
            label__PhanTramLoai3.Text = sl.TheoSoLuong ? $"{nhanLoai3}: {sl.SoLoai3} đ/c" : $"{nhanLoai3}: {phanTramLoai3}%";
            // 2. Xác định màu sắc theo giá trị đang chọn trên com_DeNghi
            Color mau;
            string textDeNghi = com_DeNghi.Text.Trim();
            switch (textDeNghi)
            {
                case Module_HeThong.Loai_1:
                case Module_HeThong.XLDV_DVQT: mau = Color.Green; break;
                case Module_HeThong.Loai_2:
                case Module_HeThong.XLDV_DVTT: mau = Color.Purple; break;
                case Module_HeThong.Loai_3:
                case Module_HeThong.Loai_4:
                case Module_HeThong.XLDV_HTNV:
                case Module_HeThong.XLDV_KHTNV:
                case "Không phân loại":
                case Module_HeThong.PL_KHONG_PL:
                default: mau = Color.Red; break;
            }
            if (sl.TheoSoLuong) mau = Color.FromArgb(91, 33, 182);   // số lượng chung, không phụ thuộc đề nghị tập thể
            // 3. Áp dụng màu
            label__PhanTramLoai1.ForeColor = mau;
            label__PhanTramLoai2.ForeColor = mau;
            label__PhanTramLoai3.ForeColor = mau;
        }
        private void SetDeNghiVaTinhTyLe()
        {
            Com_DeNghi_SelectedIndexChanged(com_DeNghi, EventArgs.Empty);
        }
        private bool _isSaving = false;
        private async void kryptonButton_LuuThongTin_Click(object? sender, EventArgs e)
        {
            // LỚP VỎ UX: LƯU TRẠNG THÁI GỐC CỦA NÚT
            // Chặn ngay lập tức trước khi chạy bất kỳ Task Async nào
            if (_isSaving) return;
            _isSaving = true;
            string textBanDau = kryptonButton_LuuThongTin.Values.Text;
            Image? anhBanDau = kryptonButton_LuuThongTin.Values.Image;
            try
            {
                // THIẾT LẬP TRẠNG THÁI "ĐANG LƯU"
                kryptonButton_LuuThongTin.Enabled = false;
                kryptonButton_LuuThongTin.Values.Text = "Đang lưu...";
                kryptonButton_LuuThongTin.Values.Image = null;
                // Nhịp nghỉ 100ms để giao diện vẽ lại chữ "Đang lưu..."
                await Task.Delay(100);
                // BẮT ĐẦU: 100% CODE GỐC CỦA BẠN (ĐÃ NÂNG CẤP LÊN ASYNC)
                Progress_Start();
                try
                {
                    //  1. Kiểm tra dữ liệu 
                    if (string.IsNullOrWhiteSpace(comboBox_DiaDiem.Text) ||
                        string.IsNullOrWhiteSpace(comboBox_Ngay.Text) ||
                        string.IsNullOrWhiteSpace(comboBox_Thang.Text) ||
                        string.IsNullOrWhiteSpace(comboBox_Nam.Text) ||
                        string.IsNullOrWhiteSpace(comboBox_ChiHuyD.Text) ||
                        string.IsNullOrWhiteSpace(com_DeNghi.Text))
                    {
                        Progress_End();
                        Module_ThongBao.Loi("Chưa khai báo đầy đủ thông tin trên Form!");
                        return;
                    }
                    // Bỏ điều kiện <= 0 hoặc đảm bảo biến đã được cập nhật trước khi lưu
                    // (Ví dụ: cho phép lưu nếu tỷ lệ >= 0)
                    if (phanTramLoai1 < 0 || phanTramLoai2 < 0 || phanTramLoai3 < 0)
                    {
                        Progress_End();
                        Module_ThongBao.Loi("Tỷ lệ phần trăm không hợp lệ!");
                        return;
                    }
                    Progress_Step(10);
                    string csdlPath = _csdl2Path;
                    using (var conn = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(csdlPath)))
                    {
                        // ⭐ NÂNG CẤP BẤT ĐỒNG BỘ: OpenAsync
                        await conn.OpenAsync();
                        using (var tran = conn.BeginTransaction())
                        {
                            try
                            {
                                Progress_Step(15);
                                //  2. Chuẩn bị dữ liệu 
                                bool laTanBinh = Module_TaiKhoan.LayPhienBanPhanMem().LaCheDoTanBinh();
                                string diaDiem = Module_BaoMatAES.MaHoa(comboBox_DiaDiem.Text);
                                string ngay = Module_BaoMatAES.MaHoa(comboBox_Ngay.Text);
                                string thang = Module_BaoMatAES.MaHoa(comboBox_Thang.Text);
                                string nam = Module_BaoMatAES.MaHoa(comboBox_Nam.Text);
                                string chiHuyD = Module_BaoMatAES.MaHoa(comboBox_ChiHuyD.Text);
                                string deNghi = Module_BaoMatAES.MaHoa(com_DeNghi.Text);
                                string ptLoai1 = Module_BaoMatAES.MaHoa(phanTramLoai1.ToString());
                                string ptLoai2 = Module_BaoMatAES.MaHoa(phanTramLoai2.ToString());
                                string ptLoai3 = Module_BaoMatAES.MaHoa(phanTramLoai3.ToString());
                                string loaiBaoCaoRaw = comboBox1_ChonLoaiBaoCao.Text.Trim();
                                string chonTuanRaw = "";
                                if (loaiBaoCaoRaw.Equals("Tuần", StringComparison.OrdinalIgnoreCase))
                                {
                                    chonTuanRaw = comboBox2_ChonSoTuan.Text.Trim();
                                }
                                string loaiBaoCao = Module_BaoMatAES.MaHoa(loaiBaoCaoRaw);
                                string chonTuan = Module_BaoMatAES.MaHoa(chonTuanRaw);
                                // 🟢 CHỈ LẤY GIÁ TRỊ COMBOBOX NẾU LÀ CBCS (!laTanBinh)
                                string cheDoXetThiDua = !laTanBinh
                                    ? (string.IsNullOrWhiteSpace(comboBox1_CheDoXetThiDua.Text) ? "Tháng" : comboBox1_CheDoXetThiDua.Text.Trim())
                                    : "Tháng";
                                Progress_Step(20);
                                //  3. UPSERT bảng loại báo cáo (CHỈ Tân binh / Học viên, mỗi chế độ bảng riêng; CBCS không có)
                                string? bangLoaiBaoCao = Module_CheDoDoiTuong.BangChonLoaiBaoCao;
                                if (bangLoaiBaoCao != null)
                                using (var cmd = new SqliteCommand($@"
                                    INSERT INTO ""{bangLoaiBaoCao}"" (ID, ChonLoaiBaoCao, ChonTuan)
                                    VALUES (1,@Loai,@Tuan)
                                    ON CONFLICT(ID)
                                    DO UPDATE SET
                                    ChonLoaiBaoCao=@Loai,
                                    ChonTuan=@Tuan
                                    ", conn, tran))
                                {
                                    cmd.Parameters.Add("@Loai", SqliteType.Text).Value = loaiBaoCao;
                                    cmd.Parameters.AddWithValue("@Tuan", chonTuan);
                                    await cmd.ExecuteNonQueryAsync();
                                }
                                // 🟢 CHỈ LƯU BẢNG CheDo_XetThiDuaNam_CBCS KHI LÀ CBCS (!laTanBinh)
                                if (!laTanBinh)
                                {
                                    using (var cmdCheDo = new SqliteCommand($@"
                                        INSERT INTO {Module_CheDoDoiTuong.CBCS_CheDoXetNam} (ID, ChoPhepCheDoXetThiDuaNam)
                                        VALUES (1, @CheDo)
                                        ON CONFLICT(ID)
                                        DO UPDATE SET ChoPhepCheDoXetThiDuaNam = @CheDo
                                        ", conn, tran))
                                    {
                                        cmdCheDo.Parameters.Add("@CheDo", SqliteType.Text).Value = cheDoXetThiDua;
                                        await cmdCheDo.ExecuteNonQueryAsync();
                                    }
                                }// 🟢 CẬP NHẬT CHUẨN: Gọi Module_HeThong để đồng bộ Cache RAM + Bắn Event
                                 // 🟢 CẮT ĐOẠN SQL THỦ CÔNG CŨ VÀ THAY BẰNG DÒNG NÀY:
                                if (!laTanBinh)
                                {
                                    // Truyền trực tiếp conn và tran của nút Lưu vào để ghi chung 1 Transaction
                                    await Module_HeThong.LuuCheDoXetThiDuaNamAsync(cheDoXetThiDua, conn, tran);
                                }
                                Progress_Step(20);
                                //  3.5 UPSERT bảng ThangHeThong 
                                bool isTanBinh = Module_TaiKhoan.LayPhienBanPhanMem()
                                    .LaCheDoTanBinh();
                                string thangHTRaw = isTanBinh
                                    ? comboBox2_ChonSoThang.Text.Trim()
                                    : comboBox_Thang.Text.Trim();
                                // 🚀 Validate chặt
                                if (!int.TryParse(thangHTRaw, out int soThang) || soThang < 1 || soThang > 12)
                                {
                                    throw new Exception("Tháng không hợp lệ (1-12)");
                                }
                                // 🚀 Format chuẩn
                                string thangFormat = soThang.ToString("D2");
                                using (var cmdThang = new SqliteCommand(@"
                                INSERT INTO ThangHeThong (ID, Thang)
                                VALUES (1, @Thang)
                                ON CONFLICT(ID)
                                DO UPDATE SET Thang = @Thang
                                ", conn, tran))
                                {
                                    cmdThang.Parameters.Add("@Thang", SqliteType.Text).Value = thangFormat;
                                    // ⭐ NÂNG CẤP BẤT ĐỒNG BỘ: ExecuteNonQueryAsync
                                    await cmdThang.ExecuteNonQueryAsync();
                                }
                                //  4. UPSERT bảng ThongTin 
                                using (var cmd = new SqliteCommand(@"
                                    INSERT INTO ThongTin
                                    (ID,DiaDiem,Ngay,Thang,Nam,ChiHuyD,LoaiDeNghi,PTLoai1,PTLoai2,PTLoai3)
                                    VALUES
                                    (1,@DiaDiem,@Ngay,@Thang,@Nam,@ChiHuyD,@LoaiDeNghi,@PTLoai1,@PTLoai2,@PTLoai3)
                                    ON CONFLICT(ID)
                                    DO UPDATE SET
                                    DiaDiem=@DiaDiem,
                                    Ngay=@Ngay,
                                    Thang=@Thang,
                                    Nam=@Nam,
                                    ChiHuyD=@ChiHuyD,
                                    LoaiDeNghi=@LoaiDeNghi,
                                    PTLoai1=@PTLoai1,
                                    PTLoai2=@PTLoai2,
                                    PTLoai3=@PTLoai3
                                    ", conn, tran))
                                {
                                    cmd.Parameters.AddWithValue("@DiaDiem", diaDiem);
                                    cmd.Parameters.AddWithValue("@Ngay", ngay);
                                    cmd.Parameters.AddWithValue("@Thang", thang);
                                    cmd.Parameters.AddWithValue("@Nam", nam);
                                    cmd.Parameters.AddWithValue("@ChiHuyD", chiHuyD);
                                    cmd.Parameters.AddWithValue("@LoaiDeNghi", deNghi);
                                    cmd.Parameters.AddWithValue("@PTLoai1", ptLoai1);
                                    cmd.Parameters.AddWithValue("@PTLoai2", ptLoai2);
                                    cmd.Parameters.AddWithValue("@PTLoai3", ptLoai3);
                                    // ⭐ NÂNG CẤP BẤT ĐỒNG BỘ: ExecuteNonQueryAsync
                                    await cmd.ExecuteNonQueryAsync();
                                }
                                Progress_Step(20);
                                //  5. Commit transaction 
                                // ⭐ NÂNG CẤP BẤT ĐỒNG BỘ: CommitAsync
                                await tran.CommitAsync();
                                // 🟢 [BỔ SUNG CỐT LÕI]: Cập nhật lại Cache RAM & Bắn sự kiện cho toàn hệ thống
                                Module_HeThong.LayCheDoXetThiDuaNam(lamMoiTuCSDL: true); // Force đọc lại Chế độ
                                Module_HeThong.ThongBaoThayDoiThoiGian(); // Thông báo Tháng/Năm đã thay đổi!
                                Module_HeThong.ThongBaoThayDoiThoiGianFrom4(); // Thông báo Tháng/Năm đã thay đổi!                         
                            }
                            catch
                            {
                                // ⭐ NÂNG CẤP BẤT ĐỒNG BỘ: RollbackAsync
                                await tran.RollbackAsync();
                                throw;
                            }
                        }
                    }
                    //  6. Sau khi lưu 
                    if (KiemTraCoDuLieuDanhSach())
                    {
                        await Bang2_Async();
                    }
                    else
                    {
                        // Nếu không có dữ liệu thì chủ động xóa trắng grid
                        LamTrongLuoi(kryptonDataGridView2);
                    }
                    Progress_Step(15);
                    Module_ThongBao.ThanhCong("Đã lưu thông tin vào CSDL!");
                    Module_NhatKy.GhiNhatKy(taiKhoan: Module_TaiKhoan.TenTaiKhoan_RAM, hanhDong: "Lưu thông tin khai báo thành công vào CSDL", ghiChu: $"Thời gian: {SessionInfo.ThoiGianDangNhap:dd-MM-yyyy HH:mm:ss}");
                    Progress_End();
                    // Cập nhật ListBox ngay lập tức
                    Module_ThongBao.CapNhatThongTin();
                }
                catch (Exception ex)
                {
                    Progress_End();
                    Module_NhatKy.GhiNhatKy(Module_TaiKhoan.TenTaiKhoan_RAM, "Lỗi lưu thông tin khai báo vào CSDL", ex.Message);
                    Module_ThongBao.Loi("Lỗi khi lưu thông tin vào CSDL:\n" + ex.Message);
                }
            }
            finally
            {
                // LỚP VỎ UX: KHÔI PHỤC LẠI TRẠNG THÁI NÚT DÙ THÀNH CÔNG HAY THẤT BẠI
                kryptonButton_LuuThongTin.Values.Text = textBanDau;
                kryptonButton_LuuThongTin.Values.Image = anhBanDau;
                kryptonButton_LuuThongTin.Enabled = true;
                _isSaving = false; // Mở khóa sau khi hoàn tất hoàn toàn
            }
        }
        //private void Form1_6_HeThong_TrangChu_FormClosed(object? sender, FormClosedEventArgs e)
        //{
            //// 1. Hủy đăng ký sự kiện tùy chỉnh hệ thống để tránh Memory Leak
            //Module_HeThong.SuKienThayDoiDanhSachPhanLoai -= OnPhanLoaiThayDoi;
            //// 2. Dọn dẹp Timer / CancellationToken (nếu có trong Form1_6_HeThong_TrangChu)
            //// if (timerReload != null)
            //// {
            ////     timerReload.Stop();
            ////     timerReload.Dispose();
            ////     timerReload = null;
            //// }
            //// 3. Đặt Instance về null nếu bạn dùng Singleton pattern
            //// Instance = null;
        //}
        private bool KiemTraCoDuLieuDanhSach()
        {
            string dbPath = _csdl2Path;
            if (string.IsNullOrWhiteSpace(dbPath) || !File.Exists(dbPath)) return false;
            try
            {
                // Chỉ mở ReadOnly để quét cực nhanh
                using var conn = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(dbPath, chiDoc: true));
                conn.Open();
                // Trả về 1 nếu có ít nhất 1 dòng, trả về 0 nếu bảng trống
                using var cmd = new SqliteCommand($"SELECT EXISTS(SELECT 1 FROM {Module_TaiKhoan.BangDanhSach} LIMIT 1);", conn);
                return Convert.ToInt32(cmd.ExecuteScalar()) == 1;
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Lỗi kiểm tra Data: " + ex.Message);
                return false;
            }
        }
        private async void Form1_6_HeThong_TrangChu_Shown(object? sender, EventArgs e)
        {
            try
            {
                await Task.Delay(150);
                if (this.IsDisposed || !this.IsHandleCreated) return;
                this.BeginInvoke(new Action(() =>
                {
                    try
                    {
                        if (this.IsDisposed) return;
                        datChieuCaoNut();
                        AnIDGrid(kryptonDataGridView1);
                        KhoiTaoPieChart();
                        Module_ThongBao.GanListBox(listBox1);
                        Module_ThongBao.Info("Trang chủ đã sẵn sàng");
                        // ĐÃ BỎ: LoadDiaDiemAsync() và cấu hình AutoComplete ở đây.
                        // ReloadDuLieuAsync đã gọi LoadDiaDiemAsync (cùng sửa ComboBox này) -> chạy 2 lần song song
                        // gây tranh chấp + đọc DB thừa. Trạng thái cuối của ComboBox vẫn là DropDownList/None như cũ.
                        this.ActiveControl = null;
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine("Lỗi xử lý UI trong BeginInvoke: " + ex.Message);
                    }
                }));
                await Task.Delay(2500);
                if (this.IsDisposed || !this.IsHandleCreated) return;
                // Trang chủ được dựng + nạp sẵn trong kho giao diện từ lúc còn ở màn hình đăng nhập:
                // chỉ chào mừng khi trang đã thật sự hiện trên giao diện chính (sau đăng nhập).
                while (!this.IsDisposed && (!this.Visible || Module_KhoGiaoDien.LaTrongKho(this)))
                    await Task.Delay(400);
                if (this.IsDisposed) return;
                Module_Welcome.ShowWelcomeIfNeeded();
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Lỗi luồng trong Form1_6_HeThong_TrangChu_Shown: " + ex.Message);
            }
        }
        private bool _walDaBat = false;
        private AnhQuanSo? _anhQuanSo;   // ảnh chụp quân số đang hiển thị ở Bảng 1 (Module_ThongKeQuanSo, chỉ trên RAM)
        private bool _bang1EventsWired = false;
        private async Task Bang1_Async()
        {
            string csdl2Path = _csdl2Path;
            if (string.IsNullOrWhiteSpace(csdl2Path) || !File.Exists(csdl2Path))
            {
                Debug.WriteLine("Không tìm thấy CSDL phụ.");
                return;
            }
            try
            {
                // Gọi trên UI thread như cũ (không rõ Module_DonVi có an toàn đa luồng không)
                string[] donViUuTien = Module_DonVi.LayDanhSachDonViUuTienArray()
                    .Select(d => (d ?? string.Empty).Trim()).ToArray();
                var cheDo = Module_CheDoDoiTuong.Hien;   // chốt chế độ 1 lần cho cả lượt
                // Toàn bộ phần nặng ở luồng nền
                var kq = await Task.Run(() => QuetVaTinhBang1(csdl2Path, cheDo, donViUuTien));
                // Về UI thread: chỉ gán kết quả
                _dsDonViBoQuaCanhBao = kq.BoQua;
                _cachedTongBCH = kq.TongBCH;
                _cauHinhChiHuy = kq.ChiHuy;
                _anhQuanSo = kq.Anh;
                if (comboBox_XemTep != null) NapMucXemTep();   // Loại 4/Không PL có hay không tùy quân số mới
                // Biểu đồ tròn KHÔNG lấy số ở đây nữa: Bang2_Async (chạy ngay sau) vẽ biểu đồ từ đúng kết quả Bảng 2 (VeBieuDoTuBang2)
                using (Module_DoHieuNang.Doan("Form1_6_HeThong_TrangChu Bảng 1: đổ lưới HienThiBang1Grid")) HienThiBang1Grid(kq.Bang);
            }
            catch (SqliteException sqlEx)
            {
                MessageBox.Show("Lỗi cơ sở dữ liệu SQLite:\n" + sqlEx.Message, "SQLite", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, Module_HeThong.TieuDe_Loi, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private (DataTable Bang, AnhQuanSo Anh, int TongBCH, HashSet<string> BoQua, Module_ChiHuy.CauHinh ChiHuy)
    QuetVaTinhBang1(string csdl2Path, CheDoDoiTuong cheDo, string[] donViUuTien)
        {
            var boQua = new HashSet<string>(Module_DonVi.SoSanhBang);
            bool laTanBinhQuet = Module_TaiKhoan.LaPhienBanTanBinh();
            using var conn = TaoKetNoiCSDL2(readOnly: false);
            conn.Open();
            if (!_walDaBat)
            {
                using var pragma = conn.CreateCommand();
                pragma.CommandText = "PRAGMA journal_mode = WAL;";
                pragma.ExecuteNonQuery();
                _walDaBat = true;
            }
            // Đơn vị bỏ qua cảnh báo (Form6_12_CaiDat_BoQuaCanhBaoTyLe): cả 3 chế độ, mỗi chế độ danh sách riêng (ChonDonVi_DeBoQuaCanhBao[_TanBinh|_HocVien]).
            // CSDL cũ chưa từng mở Form6_12_CaiDat_BoQuaCanhBaoTyLe thì chưa có bảng => coi như không bỏ qua đơn vị nào.
            string bangBoQua = Module_CheDoDoiTuong.BangBoQuaCanhBao;
            bool coBangBoQua;
            using (var kt = new SqliteCommand("SELECT 1 FROM sqlite_master WHERE type='table' AND name=$t LIMIT 1", conn))
            {
                kt.Parameters.AddWithValue("$t", bangBoQua);
                coBangBoQua = kt.ExecuteScalar() != null;
            }
            if (coBangBoQua)
            {
                using var cmd = new SqliteCommand($@"SELECT Ten_DonViBoQuaCanhBaoTyLe FROM ""{bangBoQua}""", conn);
                using var rd = cmd.ExecuteReader();
                while (rd.Read())
                {
                    string ten = rd.IsDBNull(0) ? "" : (rd.GetString(0) ?? "").Trim();
                    if (ten.Length > 0) boQua.Add(ten);
                }
            }
            var chiHuy = laTanBinhQuet ? new Module_ChiHuy.CauHinh() : Module_ChiHuy.DocCauHinh(conn);
            // Quân số đếm trên RAM qua module dùng chung: luôn đọc lại CSDL, nội dung không đổi thì không giải mã lại.
            // KHÔNG ghi gì vào CSDL: bảng QuanSoThiDuaD2_* đã ngừng dùng; Bảng 2 lấy tổng từ chính ảnh chụp này.
            var anh = Module_ThongKeQuanSo.Lay(conn, csdl2Path, cheDo);
            int tongBCH = 0;
            if (!laTanBinhQuet)   // Tân binh không có đơn vị BCH
                foreach (var r in anh.DonVi)
                    if (chiHuy.LaDonViChiHuy(r.DonVi)) tongBCH += r.TongQS;
            if (anh.SoKhongDonVi > 0 || anh.SoDonViHong > 0 || anh.SoPhanLoaiHong > 0 || anh.PhanLoaiLa.Count > 0)
                Debug.WriteLine($"[Bảng 1] Ngoài bảng: {anh.SoKhongDonVi} người thiếu đơn vị, {anh.SoDonViHong} ô đơn vị hỏng; " +
                                $"tính vào Không PL: {anh.SoPhanLoaiHong} ô phân loại hỏng, {anh.PhanLoaiLa.Values.Sum()} giá trị lạ.");
            return (Module_ThongKeQuanSo.TaoBang1(anh, donViUuTien), anh, tongBCH, boQua, chiHuy);
        }
        /// <summary>
        /// Bỏ hết dữ liệu của một bảng (danh sách trống). Lưới WinForms mất hết cột trong lúc trang đang ẩn thì giữ chỉ số cột cũ,
        /// rồi văng "Index was out of range" mỗi lần đổi bề rộng (thu gọn menu...). Tắt hàng tiêu đề thì lưới không dò theo chỉ số đó nữa;
        /// lúc nạp dữ liệu bật lại.
        /// </summary>
        private static void LamTrongLuoi(DataGridView g)
        {
            g.ColumnHeadersVisible = false;
            g.DataSource = null;
        }
        private void HienThiBang1Grid(DataTable dt)
        {
            var dgv = kryptonDataGridView1;
            dgv.SuspendLayout();
            try
            {
                var cu = dgv.DataSource as DataTable;
                dgv.DataSource = null;
                cu?.Dispose();
                dgv.DataSource = dt;
                dgv.ColumnHeadersVisible = true;
                XayDungOrdinalBang1(dt);   // ordinal cột cho CellFormatting (thay tra tên chuỗi từng ô)
                dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                // 🌟 CẤU HÌNH MÀU TIÊU ĐỀ BẢNG 1 (Nền tím nhạt, chữ tím đậm)
                dgv.EnableHeadersVisualStyles = false;
                dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(238, 232, 255); // Nền tiêu đề tím nhạt
                dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(75, 20, 130);    // Chữ tiêu đề màu tím đậm
                dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgv.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgv.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
                var coGiaTri = new bool[dt.Columns.Count];
                foreach (DataRow r in dt.Rows)
                    for (int c = 0; c < coGiaTri.Length; c++)
                    {
                        if (coGiaTri[c]) continue;
                        string s = Convert.ToString(r[c])?.Trim() ?? "";
                        if (s.Length > 0 && s != "0" && s != "0%") coGiaTri[c] = true;
                    }
                foreach (DataGridViewColumn col in dgv.Columns)
                {
                    col.SortMode = DataGridViewColumnSortMode.NotSortable;
                    if (col.Name == "DonVi") col.HeaderText = Module_HeThong.TieuDeCot.DonVi;
                    else if (col.Name == "TongQS") col.HeaderText = "Quân số";
                    int idx = dt.Columns.IndexOf(col.Name);
                    col.Visible = idx >= 0 && coGiaTri[idx];
                }
                AnhXaGiaoDienThiDua();
                if (!_bang1EventsWired)
                {
                    dgv.RowPostPaint -= KryptonDataGridView1_RowPostPaint;
                    dgv.RowPostPaint += KryptonDataGridView1_RowPostPaint;
                    dgv.CellFormatting -= KhaoSatTyLePhanTramCacDonVi;
                    dgv.CellFormatting += KhaoSatTyLePhanTramCacDonVi;
                    dgv.CellClick -= KryptonDataGridView1_CellClick_HienThiThongBao;
                    dgv.CellClick += KryptonDataGridView1_CellClick_HienThiThongBao;
                    _bang1EventsWired = true;
                }
                AutoFitFont_DataGridView(dgv);
                if (_cachedGridFontBold != null)
                    dgv.ColumnHeadersDefaultCellStyle.Font = _cachedGridFontBold;
                dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
                UocLuongDoRongCacCotNhanh(dgv, dt);
            }
            finally
            {
                dgv.ResumeLayout();
            }
        }
        private void UocLuongDoRongCacCotNhanh(DataGridView dgv, DataTable dt)
        {
            var fontHeader = dgv.ColumnHeadersDefaultCellStyle.Font ?? dgv.Font;
            var fontCell = dgv.DefaultCellStyle.Font ?? dgv.Font;
            foreach (DataGridViewColumn col in dgv.Columns)
            {
                if (!col.Visible) continue;
                int maxWidth = TextRenderer.MeasureText(col.HeaderText, fontHeader).Width;
                int idx = dt.Columns.IndexOf(col.Name);
                if (idx >= 0)
                {
                    string dai = "";
                    foreach (DataRow r in dt.Rows)
                    {
                        string s = Convert.ToString(r[idx]) ?? "";
                        if (s.Length > dai.Length) dai = s;
                    }
                    if (dai.Length > 0)
                        maxWidth = Math.Max(maxWidth, TextRenderer.MeasureText(dai, fontCell).Width);
                }
                int width = Math.Min(Math.Max(maxWidth + 20, 30), 200);
                float heSo = col.Name switch
                {
                    "TongQS" or "Loai_1" or "Loai_2" or "Loai_3" or "Loai_4" or "Khong_PL" => 2f,
                    _ => 1.5f
                };
                col.FillWeight = width * heSo;
            }
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
        // Dòng tổng luôn là dòng CUỐI của Bảng 1 (Module_ThongKeQuanSo.TaoBang1) — nhận theo vị trí, không theo tên,
        // để đơn vị người dùng đặt tên trùng "Tổng cộng" không bị coi là dòng tổng.
        private bool LaDongTongBang1(DataTable? dt, int rowIndex) =>
            dt != null && dt.Rows.Count > 0 && rowIndex == dt.Rows.Count - 1;
        // Chưa có quân số: công bố Bảng 2 bằng 0 NHƯNG kèm tỷ lệ % thật, để Module_TyLeBang2.Hien đếm lại đúng khi danh sách có người.
        private void CongBoBang2Rong() =>
            Module_TyLeBang2.CongBo(TinhBang2(0, 0, 0, 0, 0, 0), _csdl2Path);
        /// <summary>
        /// Bảng 2 theo cách tính đang cài: Tân binh / Học viên chọn "số lượng cụ thể" thì dùng đúng số đã nhập,
        /// còn lại tính từ tỷ lệ % (công thức giữ nguyên).
        /// </summary>
        private KetQuaBang2 TinhBang2(int tongQS, int loai1, int loai2, int loai3, int loai4, int khongPL)
        {
            var sl = _chiTieuSoLuong;
            if (sl.TheoSoLuong)
                return Module_TyLeBang2.TinhTheoSoLuong(tongQS, loai1, loai2, loai3, loai4, khongPL, sl.SoLoai1, sl.SoLoai2, sl.SoLoai3);
            return Module_TyLeBang2.Tinh(tongQS, loai1, loai2, loai3, loai4, khongPL,
                                         phanTramLoai1 <= 0 ? 0 : phanTramLoai1, phanTramLoai2 <= 0 ? 0 : phanTramLoai2)
                   with { TyLeLoai3 = phanTramLoai3 <= 0 ? 0 : phanTramLoai3 };
        }
        private async Task Bang2_Async()
        {
            if (!_allowLoadBang2)
            {
                _allowLoadBang2 = true;
                return;
            }
            if (string.IsNullOrWhiteSpace(_csdl2Path) || !File.Exists(_csdl2Path))
                return;
            string csdl2Path = _csdl2Path;
            try
            {
                string kyHieuTrungDoan = "E09";
                // ⭐ TÍNH TRỰC TIẾP TRÊN RAM: không còn ghi bảng TyLe vào CSDL rồi SELECT lại để đổ lên lưới.
                // Tổng lấy từ ảnh chụp quân số của Bảng 1 (RAM). Chưa có (Bảng 1 chưa chạy) => đếm qua module dùng chung, không đọc bảng QuanSo cũ.
                var cheDo = Module_CheDoDoiTuong.Hien;
                CapNhatChiTieuSoLuong(cheDo);
                var anh = _anhQuanSo is { } a && a.CheDo == cheDo ? a
                        : await Task.Run(() => Module_ThongKeQuanSo.Lay(csdl2Path, cheDo));
                DongQuanSo? tong = anh.DonVi.Count > 0 ? anh.Tong : null;
                using var connection = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(csdl2Path));
                await connection.OpenAsync();
                try
                {
                    using var cmdKyHieu = new SqliteCommand("SELECT KyHieu_TrungDoan FROM KyHieu_DonVi WHERE ID = 1 LIMIT 1", connection);
                    var result = await cmdKyHieu.ExecuteScalarAsync();
                    if (result != null && result != DBNull.Value)
                    {
                        string giaiMa = GiaiMaAnToan(result.ToString());
                        if (!string.IsNullOrWhiteSpace(giaiMa))
                            kyHieuTrungDoan = giaiMa.Trim();
                    }
                }
                catch (Exception ex) { Debug.WriteLine("Lỗi đọc KyHieu: " + ex.Message); }
                if (tong == null)
                {
                    CongBoBang2Rong();   // (v4) chưa có quân số => báo cáo Excel ghi 0, không đọc nhầm số cũ
                    VeBieuDoTuBang2(null);
                    LamTrongLuoi(kryptonDataGridView2);
                    _allowLoadBang2 = false;
                    return;
                }
                _allowLoadBang2 = true;
                // (v4) TÍNH QUA 1 HÀM DUY NHẤT (Module_TyLeBang2.Tinh, công thức giữ nguyên; hoặc số lượng cụ thể) rồi CÔNG BỐ kết quả:
                // Module_XuatTongHop ghi sheet "BAO_CAO_TONG_HOP" đúng từ đối tượng này => Excel luôn khớp Bảng 2 đang hiển thị.
                var kqBang2 = TinhBang2(tong.TongQS, tong.Loai1, tong.Loai2, tong.Loai3, tong.Loai4, tong.KhongPL);
                Module_TyLeBang2.CongBo(kqBang2, csdl2Path);
                VeBieuDoTuBang2(kqBang2);   // biểu đồ tròn dùng đúng số "KQ Hiện tại" của Bảng 2 này
                // Dựng đủ 6 dòng bằng hàm dùng chung (Xuất trình ký dùng đúng bảng này cho khối "Ghi chú"), rồi lọc để hiển thị.
                // (v5) Bảng gọn: CHỈ HIỆN DÒNG CÓ PHÁT SINH.
                //  • "Tổng quân số" (ID 1) luôn hiện vì mang kết luận chung của cả bảng.
                //  • Loại 1..4 / Không PL hiện khi KQ Hiện tại > 0 hoặc KQ Cần đạt > 0 (Loại 1-3 còn chỉ tiêu mà chưa có ai vẫn hiện để báo "Đang thiếu").
                //  • ID giữ nguyên 1..6 (CellPainting / AnhXaGiaoDienThiDua dựa vào ID); STT đầu dòng do RowPostPaint đánh lại 1,2,3... liên tục.
                DataTable dt = Module_TyLeBang2.TaoBangTyLe(kqBang2);
                for (int i = dt.Rows.Count - 1; i > 0; i--)
                    if (Convert.ToInt32(dt.Rows[i]["KQ Hien tai"]) <= 0 && Convert.ToInt32(dt.Rows[i]["KQ Can dat"]) <= 0) dt.Rows.RemoveAt(i);
                dt.AcceptChanges();
                kryptonDataGridView2.SuspendLayout();
                var dtCuBang2 = kryptonDataGridView2.DataSource as DataTable;
                kryptonDataGridView2.DataSource = dt;
                kryptonDataGridView2.ColumnHeadersVisible = true;
                dtCuBang2?.Dispose();
                AnhXaGiaoDienThiDua(); //Ánh xạ giao diện thi đua
                AutoFitFont_DataGridView(kryptonDataGridView2);
                if (kryptonDataGridView2.Columns.Contains("ID")) kryptonDataGridView2.Columns["ID"].Visible = false;
                kryptonDataGridView2.RowHeadersVisible = true;
                kryptonDataGridView2.RowHeadersWidth = 60;
                kryptonDataGridView2.AllowUserToAddRows = false;
                kryptonDataGridView2.AllowUserToDeleteRows = false;
                kryptonDataGridView2.ReadOnly = true;
                kryptonDataGridView2.SelectionMode = DataGridViewSelectionMode.CellSelect;
                kryptonDataGridView2.MultiSelect = false;
                kryptonDataGridView2.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                kryptonDataGridView2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                void SetColumn(string colName, string headerText, float fillWeight)
                {
                    if (kryptonDataGridView2.Columns.Contains(colName))
                    {
                        var col = kryptonDataGridView2.Columns[colName];
                        col.HeaderText = headerText;
                        col.FillWeight = fillWeight;
                        col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                        col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    }
                }
                SetColumn("Thong tin", "Thông tin", 15);
                SetColumn("KQ Hien tai", "KQ Hiện tại", 13);
                SetColumn("KQ Can dat", "KQ Cần đạt", 13);
                SetColumn("KQ Gui E29", $"KQ Gửi {kyHieuTrungDoan}", 26);   // "7999/9999 = 80,00%" không bị cắt
                SetColumn("Ket luan", "Kết luận", 33);
                // 🌟 CẤU HÌNH MÀU TIÊU ĐỀ BẢNG 2 (Nền tím nhạt, chữ tím đậm)
                kryptonDataGridView2.EnableHeadersVisualStyles = false;
                kryptonDataGridView2.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(238, 232, 255); // Nền tiêu đề tím nhạt
                kryptonDataGridView2.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(75, 20, 130);    // Chữ tiêu đề màu tím đậm
                float baseSize = kryptonDataGridView2.Font.Size;
                if (_cachedGridFont != null) baseSize = _cachedGridFont.Size;
                kryptonDataGridView2.EnableHeadersVisualStyles = false;
                if (_cachedGrid2HeaderFont == null || Math.Abs(_cachedGrid2HeaderFont.Size - baseSize) > 0.1f)
                {
                    _cachedGrid2HeaderFont?.Dispose();
                    _cachedGrid2HeaderFont = new Font(Module_HeThong.TenFontHeThong, baseSize, FontStyle.Bold);
                }
                kryptonDataGridView2.ColumnHeadersDefaultCellStyle.Font = _cachedGrid2HeaderFont;
                //Mèo Cam
                kryptonDataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
                foreach (DataGridViewColumn col in kryptonDataGridView2.Columns) col.SortMode = DataGridViewColumnSortMode.NotSortable;
                kryptonDataGridView2.ResumeLayout();
                kryptonDataGridView2.RowPostPaint -= KryptonDataGridView2_RowPostPaint;
                kryptonDataGridView2.RowPostPaint += KryptonDataGridView2_RowPostPaint;
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Bang2 ERROR: " + ex.Message);
            }
        }
        private void AnhXaGiaoDienThiDua()
        {
            // 🌟 SỬA TẠI ĐÂY: Gọi hàm LayCheDoXetThiDuaNam() hoặc IsCheDoXetThiDuaNam()
            var (tenL1, tenL2, tenL3, tenL4, tenKPL) = LayTenPhanLoaiHienThi();
            // 1. Ánh xạ Header cho Bảng 1
            if (kryptonDataGridView1?.DataSource != null)
            {
                var colMap1 = new Dictionary<string, string>
        {
            { "Loai_1", tenL1 },
            { "Loai_2", tenL2 },
            { "Loai_3", tenL3 },
            { "Loai_4", tenL4 },
            { "Khong_PL", tenKPL },
            { "PhanTramLoai_1", $"% {tenL1}" },
            { "PhanTramLoai_2", $"% {tenL2}" },
            { "PhanTramLoai_3", $"% {tenL3}" },
            { "PhanTramLoai_4", $"% {tenL4}" },
            { "PhanTramKhong_PL", $"% {tenKPL}" }
        };
                foreach (DataGridViewColumn col in kryptonDataGridView1.Columns)
                {
                    if (colMap1.TryGetValue(col.Name, out string? headerText))
                    {
                        col.HeaderText = headerText;
                    }
                }
            }
            // 2. Ánh xạ dữ liệu hiển thị cột "Thông tin" cho Bảng 2
            if (kryptonDataGridView2?.DataSource != null && kryptonDataGridView2.Columns.Contains("Thong tin"))
            {
                var rowTextMap = new Dictionary<int, string>
        {
            { 2, tenL1 },
            { 3, tenL2 },
            { 4, tenL3 },
            { 5, tenL4 },
            { 6, tenKPL }
        };
                foreach (DataGridViewRow row in kryptonDataGridView2.Rows)
                {
                    if (row.IsNewRow) continue;
                    if (row.Cells["ID"].Value != null && int.TryParse(row.Cells["ID"].Value.ToString(), out int id))
                    {
                        if (rowTextMap.TryGetValue(id, out string? textHienThi))
                        {
                            row.Cells["Thong tin"].Value = textHienThi;
                        }
                    }
                }
            }
        }
        // CellFormatting chạy cho TỪNG Ô, mỗi lần vẽ. Bản gốc: dgv.Rows[i] (làm dòng mất trạng thái shared),
        // 7x Columns.Contains(tên) + 8x Cells["tên"]. Bản mới: đọc thẳng DataRow bằng ordinal đã tính sẵn.
        private void KhaoSatTyLePhanTramCacDonVi(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (sender is not DataGridView dgv || e.RowIndex < 0 || e.ColumnIndex < 0) return;
            var dt = _dtBang1;
            if (dt == null || !ReferenceEquals(dgv.DataSource, dt)) return;
            if (_b1DonVi < 0 || _b1TongQS < 0 || _b1L1 < 0 || _b1L2 < 0 || _b1L3 < 0 || _b1L4 < 0 || _b1Kpl < 0) return;
            if ((uint)e.RowIndex >= (uint)dt.Rows.Count) return;
            DataRow dr = dt.Rows[e.RowIndex];
            string donViName = dr[_b1DonVi]?.ToString() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(donViName)) return;
            if (_chiTieuSoLuong.TheoSoLuong) return;   // số lượng là chỉ tiêu cả cơ quan: không đánh giá từng đơn vị (chỉ Bảng 2)
            // GetRowState không làm "unshare" dòng như dgv.Rows[i].Selected
            bool dangChon = (dgv.Rows.GetRowState(e.RowIndex) & DataGridViewElementStates.Selected) == DataGridViewElementStates.Selected;
            if (LaDongTongBang1(dt, e.RowIndex) ||
                _dsDonViBoQuaCanhBao.Contains(donViName.Trim()))
            {
                e.CellStyle!.ForeColor = dangChon ? e.CellStyle!.SelectionForeColor : Color.FromArgb(0, 128, 0);
                e.CellStyle.Font = dgv.Font;
                return;
            }
            try
            {
                int tongQS = Convert.ToInt32(dr[_b1TongQS]);
                int l1 = Convert.ToInt32(dr[_b1L1]);
                int l2 = Convert.ToInt32(dr[_b1L2]);
                int l3 = Convert.ToInt32(dr[_b1L3]);
                int l4 = Convert.ToInt32(dr[_b1L4]);
                int kpl = Convert.ToInt32(dr[_b1Kpl]);
                if (tongQS <= 0) return;
                int kqCanDat_L1 = 0, kqCanDat_L2_Thuan = 0, kqCanDat_L3 = 0;
                if (!LaTanBinh() && _cauHinhChiHuy.LaDonViChiHuy(donViName)) // Tân binh không xét BCH
                {
                    // Cùng chỉ tiêu với tờ trình (tỷ lệ % hoặc số lượng cài ở Form6_9_CaiDat_TyLeBanChiHuy)
                    var ct = _cauHinhChiHuy.TinhChiTieu(tongQS, com_DeNghi.Text);
                    if (ct.Tong == 0) return;   // đề nghị này không đặt chỉ tiêu => không tô màu
                    kqCanDat_L1 = ct.Loai1;
                    kqCanDat_L2_Thuan = ct.Loai2;
                    kqCanDat_L3 = ct.Loai3;
                }
                else
                {
                    int duDieuKien = Math.Max(0, tongQS - l4 - kpl);
                    int kqCanDat_L2_Tong = (int)Math.Floor(duDieuKien * (phanTramLoai2 / 100.0));
                    kqCanDat_L3 = duDieuKien - kqCanDat_L2_Tong;
                    kqCanDat_L1 = Math.Min((int)Math.Floor(kqCanDat_L2_Tong * (phanTramLoai1 / 100.0)), kqCanDat_L2_Tong);
                    kqCanDat_L2_Thuan = kqCanDat_L2_Tong - kqCanDat_L1;
                }
                bool datChuan = l1 >= kqCanDat_L1 && l2 >= kqCanDat_L2_Thuan && l3 >= kqCanDat_L3;
                e.CellStyle!.ForeColor = dangChon
                    ? e.CellStyle.SelectionForeColor
                    : (datChuan ? Color.FromArgb(0, 128, 0) : Color.FromArgb(255, 0, 0));
                e.CellStyle.Font = (!datChuan && !LaTanBinh() && _cachedGridFontBold != null) ? _cachedGridFontBold : dgv.Font;
 // Tân binh: chỉ đổi màu, không in đậm
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[Lỗi khảo sát tỷ lệ Grid] " + ex.Message);
            }
        }
        private void KryptonDataGridView1_CellClick_HienThiThongBao(
        object? sender,
        DataGridViewCellEventArgs e)
        {
            if (sender is not DataGridView dgv ||
                e.RowIndex < 0 ||
                e.ColumnIndex < 0)
            {
                return;
            }
            // Kiểm tra cột bắt buộc
            if (!dgv.Columns.Contains("DonVi"))
                return;
            try
            {
                // Lấy dòng hiện tại một lần -> tránh truy cập dgv.Rows[e.RowIndex] lặp lại
                DataGridViewRow row = dgv.Rows[e.RowIndex];
                string donViName =
                    row.Cells["DonVi"].Value?.ToString()?.Trim()
                    ?? string.Empty;
                if (string.IsNullOrWhiteSpace(donViName) ||
                    LaDongTongBang1(dgv.DataSource as DataTable, e.RowIndex))
                {
                    return;
                }
                // Đơn vị người dùng đã chọn bỏ qua cảnh báo (Form6_12_CaiDat_BoQuaCanhBaoTyLe): không tô đỏ và cũng KHÔNG bật thông báo khi bấm vào
                if (_dsDonViBoQuaCanhBao.Contains(donViName)) return;
                // Chỉ tiêu theo số lượng là của cả cơ quan => không có chỉ tiêu riêng từng đơn vị để đối chiếu
                if (_chiTieuSoLuong.TheoSoLuong) return;
                // 1. LẤY DỮ LIỆU
                int tongQS = Convert.ToInt32(row.Cells["TongQS"].Value ?? 0);
                int l1 = Convert.ToInt32(row.Cells[Module_HeThong.COL_LOAI_1].Value ?? 0);
                int l2 = Convert.ToInt32(row.Cells[Module_HeThong.COL_LOAI_2].Value ?? 0);
                int l3 = Convert.ToInt32(row.Cells[Module_HeThong.COL_LOAI_3].Value ?? 0);
                int l4 = Convert.ToInt32(row.Cells[Module_HeThong.COL_LOAI_4].Value ?? 0);
                int kpl = Convert.ToInt32(row.Cells["Khong_PL"].Value ?? 0);
                if (tongQS <= 0) return;
                // 2. KHỞI TẠO CHỈ TIÊU CẦN ĐẠT
                int kqCanDat_L1 = 0;
                int kqCanDat_L2_Thuan = 0;
                int kqCanDat_L3 = 0;
                int duDieuKien = Math.Max(0, tongQS - l4 - kpl);
                // 3. XÁC ĐỊNH CHỈ TIÊU
                bool laChiHuy = !LaTanBinh() && _cauHinhChiHuy.LaDonViChiHuy(donViName); // Tân binh không xét BCH
                if (laChiHuy)
                {
                    int bchQS =
                        _cachedTongBCH > 0
                            ? _cachedTongBCH
                            : tongQS;
                    var ct = _cauHinhChiHuy.TinhChiTieu(bchQS, com_DeNghi.Text);
                    if (ct.Tong == 0)
                    {
                        MessageBox.Show(
                            $"Đơn vị: {donViName}\n" +
                            $"Tổng quân số: {tongQS}\n\n" +
                            "Đề nghị phân loại tập thể hiện tại chưa đặt chỉ tiêu cho Ban chỉ huy nên không xét.\n" +
                            "Kiểm tra đề nghị tập thể hoặc Cài đặt > Tỷ lệ % BCH.",
                            "Thông tin",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                        return;
                    }
                    kqCanDat_L1 = ct.Loai1;
                    kqCanDat_L2_Thuan = ct.Loai2;
                    kqCanDat_L3 = ct.Loai3;
                }
                else
                {
                    // ĐƠN VỊ THÔNG THƯỜNG
                    double rateL1 = phanTramLoai1 / 100.0;
                    double rateL2 = phanTramLoai2 / 100.0;
                    int kqCanDat_L2_Tong =
                        (int)Math.Floor(duDieuKien * rateL2);
                    kqCanDat_L3 =
                        duDieuKien - kqCanDat_L2_Tong;
                    kqCanDat_L1 =
                        (int)Math.Floor(kqCanDat_L2_Tong * rateL1);
                    // Rào chắn an toàn
                    if (kqCanDat_L1 > kqCanDat_L2_Tong)
                        kqCanDat_L1 = kqCanDat_L2_Tong;
                    kqCanDat_L2_Thuan =
                        kqCanDat_L2_Tong - kqCanDat_L1;
                }
                // 4. ĐỐI CHIẾU KẾT QUẢ
                bool isLoai1HopLe = l1 >= kqCanDat_L1;
                bool isLoai2HopLe = l2 >= kqCanDat_L2_Thuan;
                bool isLoai3HopLe = l3 >= kqCanDat_L3;
                bool isDonViDatChuan =
                    isLoai1HopLe &&
                    isLoai2HopLe &&
                    isLoai3HopLe;
                // 5. TẠO NỘI DUNG THÔNG BÁO
                var sb = new StringBuilder();
                sb.AppendLine($"Đơn vị: {donViName.ToUpperInvariant()}");
                sb.AppendLine(new string('-', 40));
                sb.AppendLine(
                    $"  Tổng quân số : {tongQS} {Module_HeThong.Tu_dong_chi}");
                sb.AppendLine(
                    $"  {Module_HeThong.Loai_1,-10}: {l1} {Module_HeThong.Tu_dong_chi}");
                sb.AppendLine(
                    $"  {Module_HeThong.Loai_2,-10}: {l2} {Module_HeThong.Tu_dong_chi}");
                sb.AppendLine(
                    $"  {Module_HeThong.Loai_3,-10}: {l3} {Module_HeThong.Tu_dong_chi}");
                sb.AppendLine(
                    $"  {Module_HeThong.Loai_4,-10}: {l4} {Module_HeThong.Tu_dong_chi}");
                sb.AppendLine(
                    $"  {Module_HeThong.PL_KHONG_PL,-10}: {kpl} {Module_HeThong.Tu_dong_chi}");
                sb.AppendLine(new string('-', 40));
                // 6. QUÂN SỐ ĐỦ ĐIỀU KIỆN
                if (!laChiHuy)
                {
                    sb.AppendLine(
                        $"  Quân số đủ điều kiện xét: " +
                        $"{duDieuKien} {Module_HeThong.Tu_dong_chi}");
                    sb.AppendLine();
                }
                // 7. ĐỐI CHIẾU CHỈ TIÊU
                sb.AppendLine(" Đối chiếu chỉ tiêu quy định:");
                sb.AppendLine(
                    $"  {Module_HeThong.Loai_1} (Cần {kqCanDat_L1}):\t" +
                    $"{(isLoai1HopLe ? "Đạt" : "Chưa đạt")}");
                sb.AppendLine(
                    $"  {Module_HeThong.Loai_2} (Cần {kqCanDat_L2_Thuan}):\t" +
                    $"{(isLoai2HopLe ? "Đạt" : "Chưa đạt")}");
                sb.AppendLine(
                    $"  {Module_HeThong.Loai_3} (Cần {kqCanDat_L3}):\t" +
                    $"{(isLoai3HopLe ? "Đạt" : "Chưa đạt")}");
                sb.AppendLine(new string('-', 40));
                // 8. KẾT LUẬN
                sb.AppendLine(
                    $" Kết luận: " +
                    $"{(isDonViDatChuan
                        ? "Đạt tỷ lệ quy định"
                        : "Chưa đạt tỷ lệ quy định")}");
                // 9. HƯỚNG DẪN ĐIỀU CHỈNH
                if (!isDonViDatChuan ||
                    l1 != kqCanDat_L1 ||
                    l2 != kqCanDat_L2_Thuan ||
                    l3 != kqCanDat_L3 ||
                    l4 > 0 ||
                    kpl > 0)
                {
                    sb.AppendLine();
                    sb.AppendLine("Hướng dẫn điều chỉnh để đạt chuẩn:");
                    if (l1 != kqCanDat_L1)
                    {
                        sb.AppendLine(
                            $"  - {Module_HeThong.Loai_1} đang " +
                            $"{(l1 > kqCanDat_L1 ? "thừa" : "thiếu")} " +
                            $"{Math.Abs(l1 - kqCanDat_L1)} " +
                            $"{Module_HeThong.Tu_dong_chi}.");
                    }
                    if (l2 != kqCanDat_L2_Thuan)
                    {
                        sb.AppendLine(
                            $"  - {Module_HeThong.Loai_2} đang " +
                            $"{(l2 > kqCanDat_L2_Thuan ? "thừa" : "thiếu")} " +
                            $"{Math.Abs(l2 - kqCanDat_L2_Thuan)} " +
                            $"{Module_HeThong.Tu_dong_chi}.");
                    }
                    if (l3 != kqCanDat_L3)
                    {
                        sb.AppendLine(
                            $"  - {Module_HeThong.Loai_3} đang " +
                            $"{(l3 > kqCanDat_L3 ? "thừa" : "thiếu")} " +
                            $"{Math.Abs(l3 - kqCanDat_L3)} " +
                            $"{Module_HeThong.Tu_dong_chi}.");
                    }
                    if (l4 > 0)
                    {
                        sb.AppendLine(
                            $"  - Chú ý: Đang có {l4} " +
                            $"{Module_HeThong.Tu_dong_chi} " +
                            $"xếp {Module_HeThong.Loai_4}.");
                    }
                    if (kpl > 0)
                    {
                        sb.AppendLine(
                            $"  - Chú ý: Đang có {kpl} " +
                            $"{Module_HeThong.Tu_dong_chi} " +
                            $"{Module_HeThong.PL_KHONG_PL}.");
                    }
                }
                // 10. HIỂN THỊ
                MessageBox.Show(
                    sb.ToString(),
                    "Phân tích chỉ tiêu thi đua",
                    MessageBoxButtons.OK,
                    isDonViDatChuan
                        ? MessageBoxIcon.Information
                        : MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(
                    $"Lỗi hiển thị thông báo Click Bảng 1: {ex}");
            }
        }
        private void KryptonDataGridView2_RowPostPaint(object? sender, DataGridViewRowPostPaintEventArgs e)
        {
            try
            {
                if (sender is not DataGridView dgv) return;
                string rowNumber = (e.RowIndex + 1).ToString();
                Rectangle rect = new Rectangle(e.RowBounds.Left, e.RowBounds.Top, dgv.RowHeadersWidth, e.RowBounds.Height);
                bool isSelected = dgv.Rows[e.RowIndex].Selected;
                Color textColor = isSelected ? dgv.RowHeadersDefaultCellStyle.SelectionForeColor : dgv.RowHeadersDefaultCellStyle.ForeColor;
                TextRenderer.DrawText(e.Graphics, rowNumber, dgv.Font, rect, textColor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"RowPostPaint Error: {ex.Message}");
            }
        }
        private string SafeDecrypt(object? val)
        {
            if (val == null || val == DBNull.Value) return "";
            string s = val.ToString() ?? "";
            if (string.IsNullOrWhiteSpace(s)) return "";
            if (_uiDecryptCache.TryGetValue(s, out string? cached))
                return cached;
            string finalVal;
            try
            {
                string dec = Module_BaoMatAES.GiaiMa(s);
                finalVal = string.IsNullOrEmpty(dec) ? s.Trim() : dec;
            }
            catch
            {
                finalVal = s.Trim();
            }
            // Đầy thì xóa sạch (O(1) công sức, không cần tìm "mục cũ nhất")
            if (Volatile.Read(ref _cacheCounter) >= 3000)
            {
                _uiDecryptCache.Clear();
                Interlocked.Exchange(ref _cacheCounter, 0);
            }
            if (_uiDecryptCache.TryAdd(s, finalVal))
                Interlocked.Increment(ref _cacheCounter);
            return finalVal;
        }
        private void AutoFitFont_DataGridView(DataGridView dgv)
        {
            if (dgv == null || dgv.Rows.Count == 0) return;
            dgv.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            int visibleRows = Math.Max(1, dgv.DisplayedRowCount(false));
            int gridHeight = dgv.ClientSize.Height;
            float estimatedRowHeight = (float)gridHeight / visibleRows;
            float fontSize = Math.Clamp(estimatedRowHeight * 0.40f, 8f, 10f);
            if (_cachedGridFont == null || Math.Abs(_cachedGridFont.Size - fontSize) > 0.1f)
            {
                _cachedGridFont?.Dispose();
                _cachedGridFontBold?.Dispose(); // 👈 Dọn dẹp font in đậm cũ
                // 🟢 Cố định ép font chữ là FontStyle.Regular (chữ thường)
                _cachedGridFont = new Font(Module_HeThong.TenFontHeThong, fontSize, FontStyle.Regular);
                // 🟢 TẠO SẴN 1 FONT IN ĐẬM BỎ VÀO CACHE ĐỂ DÙNG CHUNG (Cực kỳ tối ưu RAM)
                _cachedGridFontBold = new Font(Module_HeThong.TenFontHeThong, fontSize, FontStyle.Bold);
            }
            // 🔥 SỬA CHỮA QUAN TRỌNG TẠI ĐÂY:
            // Gán tường minh Font chữ thường cho Toàn bộ Bảng, và cho Cột (Cells)
            dgv.Font = _cachedGridFont;
            dgv.DefaultCellStyle.Font = _cachedGridFont;
            dgv.RowsDefaultCellStyle.Font = _cachedGridFont;
            dgv.RowTemplate.Height = TextRenderer.MeasureText("A", _cachedGridFont).Height + 6;
        }
        public async Task LoadDiaDiemAsync()
        {
            if (string.IsNullOrWhiteSpace(_csdl2Path) || !File.Exists(_csdl2Path)) { return; }
            if (comboBox_DiaDiem == null || comboBox_DiaDiem.IsDisposed || comboBox_DiaDiem.Disposing) { return; }
            comboBox_DiaDiem.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox_DiaDiem.AutoCompleteMode = AutoCompleteMode.None;
            comboBox_DiaDiem.AutoCompleteSource = AutoCompleteSource.None;
            comboBox_DiaDiem.TabStop = false;
            comboBox_DiaDiem.Enabled = false;
            try
            {
                // Đọc SQLite + giải mã trên luồng nền: OpenAsync/ExecuteReaderAsync của Microsoft.Data.Sqlite chạy ĐỒNG BỘ
                // trên luồng gọi, nên "await" thẳng trên luồng giao diện vẫn khóa giao diện suốt thời gian đọc.
                var (danhSachDiaDiem, diaDiemDaLuu) = await Task.Run(() => DocDiaDiem());
                if (IsDisposed || Disposing || comboBox_DiaDiem.IsDisposed || comboBox_DiaDiem.Disposing) { return; }
                comboBox_DiaDiem.BeginUpdate();
                try
                {
                    comboBox_DiaDiem.Items.Clear();
                    if (danhSachDiaDiem.Count > 0) { comboBox_DiaDiem.Items.AddRange(danhSachDiaDiem.ToArray()); }
                    int index = -1;
                    if (!string.IsNullOrWhiteSpace(diaDiemDaLuu))
                    {
                        index = danhSachDiaDiem.FindIndex(x => string.Equals(x, diaDiemDaLuu, StringComparison.OrdinalIgnoreCase));
                    }
                    if (index >= 0) { comboBox_DiaDiem.SelectedIndex = index; }
                    else if (comboBox_DiaDiem.Items.Count > 0) { comboBox_DiaDiem.SelectedIndex = 0; }
                    else { comboBox_DiaDiem.SelectedIndex = -1; }
                }
                finally { comboBox_DiaDiem.EndUpdate(); }
            }
            catch (OperationCanceledException) { }
            catch (Exception ex) { Debug.WriteLine($"LoadDiaDiemAsync: {ex}"); }
            finally
            {
                if (comboBox_DiaDiem != null && !comboBox_DiaDiem.IsDisposed && !comboBox_DiaDiem.Disposing)
                {
                    comboBox_DiaDiem.Enabled = true;
                    comboBox_DiaDiem.DropDownStyle = ComboBoxStyle.DropDownList;
                    comboBox_DiaDiem.AutoCompleteMode = AutoCompleteMode.None;
                    comboBox_DiaDiem.AutoCompleteSource = AutoCompleteSource.None;
                }
            }
        }
        /// <summary>Chạy trên luồng nền (không chạm control): danh sách tỉnh/thành + địa điểm đã lưu (đã giải mã).</summary>
        private (List<string> DanhSach, string? DaLuu) DocDiaDiem()
        {
            var danhSachDiaDiem = new List<string>();
            string? diaDiemDaLuu = null;
            using (var conn = TaoKetNoiCSDL2(true))
            {
                conn.Open();
                const string sqlDiaDiem = """
            SELECT DISTINCT TenTinhVaThanhPho
            FROM TinhVaThanhPho
            WHERE TenTinhVaThanhPho IS NOT NULL
              AND TRIM(TenTinhVaThanhPho) <> ''
            ORDER BY TenTinhVaThanhPho COLLATE NOCASE ASC;
            """;
                using (var cmd = new SqliteCommand(sqlDiaDiem, conn))
                using (var rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        if (rd.IsDBNull(0)) continue;
                        string ten = rd.GetString(0).Trim();
                        if (!string.IsNullOrWhiteSpace(ten)) { danhSachDiaDiem.Add(ten); }
                    }
                }
                const string sqlDiaDiemDaLuu = """
            SELECT DiaDiem
            FROM ThongTin
            WHERE ID = 1
            LIMIT 1;
            """;
                using (var cmd = new SqliteCommand(sqlDiaDiemDaLuu, conn))
                {
                    object? value = cmd.ExecuteScalar();
                    if (value != null && value != DBNull.Value)
                    {
                        string chuoiMaHoa = value.ToString() ?? string.Empty;
                        if (!string.IsNullOrWhiteSpace(chuoiMaHoa))
                        {
                            try
                            {
                                diaDiemDaLuu = Module_BaoMatAES.GiaiMa(chuoiMaHoa)?.Trim();
                            }
                            catch (Exception ex)
                            {
                                Debug.WriteLine("LoadDiaDiemAsync - " + $"Giải mã DiaDiem thất bại: {ex.Message}");
                                diaDiemDaLuu = null;
                            }
                        }
                    }
                }
            }
            return (danhSachDiaDiem, diaDiemDaLuu);
        }
        private async Task LoadThongTinAsync()
        {
            try
            {
                // 1. Kiểm tra phiên bản ngay từ đầu
                bool laTanBinh = Module_TaiKhoan.LayPhienBanPhanMem().LaCheDoTanBinh();
                // Khai báo biến hứng dữ liệu
                string? chiHuyD = null, loaiDeNghi = null, chexMoiThuMuc = null;
                string? ngay = null, thang = null, nam = null;
                string? loaiBaoCao = null, chonTuan = null;
                string? thangHeThongRaw = null;
                // 2. Xây dựng SQL động: CBCS không JOIN lấy B.ChonLoaiBaoCao, B.ChonTuan (bảng loại báo cáo chỉ có ở Tân binh / Học viên)
                string? bangLoaiBaoCao = Module_CheDoDoiTuong.BangChonLoaiBaoCao;   // đọc trạng thái chế độ trên luồng giao diện
                bool docLoaiBaoCao = laTanBinh && bangLoaiBaoCao != null;
                // Đọc + giải mã trên luồng nền (Microsoft.Data.Sqlite không có I/O bất đồng bộ thật)
                await Task.Run(() =>
                {
                    using var conn = TaoKetNoiCSDL2(true);
                    conn.Open();
                    string sqlMain = docLoaiBaoCao
                        ? $@"SELECT T.ChiHuyD, T.LoaiDeNghi, T.Chex_MoiThuMucXuat, 
                           T.Ngay, T.Thang, T.Nam, B.ChonLoaiBaoCao, B.ChonTuan 
                    FROM ThongTin T 
                    LEFT JOIN ""{bangLoaiBaoCao}"" B ON B.ID = 1 
                    WHERE T.ID = 1 LIMIT 1"
                        : @"SELECT T.ChiHuyD, T.LoaiDeNghi, T.Chex_MoiThuMucXuat, 
                           T.Ngay, T.Thang, T.Nam 
                    FROM ThongTin T 
                    WHERE T.ID = 1 LIMIT 1";
                    using (var cmd = new SqliteCommand(sqlMain, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            chiHuyD = SafeDecrypt(reader["ChiHuyD"]);
                            loaiDeNghi = SafeDecrypt(reader["LoaiDeNghi"]);
                            chexMoiThuMuc = SafeDecrypt(reader["Chex_MoiThuMucXuat"]);
                            ngay = SafeDecrypt(reader["Ngay"]);
                            thang = SafeDecrypt(reader["Thang"]);
                            nam = SafeDecrypt(reader["Nam"]);
                            // CHỈ đọc thông tin Báo cáo nếu là TÂN BINH / HỌC VIÊN
                            if (docLoaiBaoCao)
                            {
                                loaiBaoCao = SafeDecrypt(reader["ChonLoaiBaoCao"]);
                                chonTuan = SafeDecrypt(reader["ChonTuan"]);
                            }
                        }
                    }
                    // 3. Xử lý ThangHeThong: CHỈ thực hiện đối với TÂN BINH.
                    // Kết nối CHỈ ĐỌC: không chạy CREATE TABLE ở đây (bảng thiếu => "attempt to write a readonly database"
                    // làm hỏng cả lần nạp, các ô Chỉ huy/Đề nghị/Ngày tháng không được gán). Bảng do Module_DamBaoCauTruc tạo;
                    // thiếu bảng thì coi như chưa có số tháng, giống kết quả của bảng rỗng trước đây.
                    if (laTanBinh)
                    {
                        const string sqlThang = "SELECT Thang FROM ThangHeThong WHERE ID = 1 LIMIT 1";
                        try
                        {
                            using var cmdThang = new SqliteCommand(sqlThang, conn);
                            var resThang = cmdThang.ExecuteScalar();
                            if (resThang != null && resThang != DBNull.Value)
                            {
                                thangHeThongRaw = resThang.ToString()!.Trim();
                            }
                        }
                        catch (SqliteException ex)
                        {
                            Debug.WriteLine($"LoadThongTinAsync: chưa đọc được ThangHeThong ({ex.Message})");
                        }
                    }
                });
                if (IsDisposed || Disposing) return;
                // --- CẬP NHẬT GIAO DIỆN (UI) ---
                // 4. Các Control chung (Cả Tân Binh và CBCS đều dùng)
                comboBox_ChiHuyD.Text = chiHuyD;
                com_DeNghi.Text = loaiDeNghi;
                Check_MoThuMuc.Checked = string.Equals(chexMoiThuMuc, "TRUE", StringComparison.OrdinalIgnoreCase);
                if (!checkBox1_TuDongChonNgayThang.Checked)
                {
                    comboBox_Ngay.Text = ngay;
                    comboBox_Thang.Text = thang;
                    comboBox_Nam.Text = nam;
                }
                // 5. Phân nhánh UI triệt để cho 3 ComboBox báo cáo
                if (!laTanBinh)
                {
                    //CHẾ ĐỘ CBCS ==
                    // Ẩn hoàn toàn khỏi giao diện
                    comboBox2_ChonSoThang.Visible = false;
                    comboBox1_ChonLoaiBaoCao.Visible = false;
                    comboBox2_ChonSoTuan.Visible = false;
                    // Đảm bảo không khóa nhầm hoặc trigger sự kiện dư thừa
                    comboBox1_ChonLoaiBaoCao.Enabled = false;
                }
                else
                {
                    //CHẾ ĐỘ TÂN BINH ==
                    // Hiện các Control
                    comboBox2_ChonSoThang.Visible = true;
                    comboBox1_ChonLoaiBaoCao.Visible = true;
                    comboBox1_ChonLoaiBaoCao.Enabled = true;
                    // Load giá trị Số tháng
                    if (!string.IsNullOrEmpty(thangHeThongRaw))
                    {
                        if (int.TryParse(thangHeThongRaw, out int soThang))
                        {
                            bool matchFound = false;
                            foreach (var item in comboBox2_ChonSoThang.Items)
                            {
                                if (int.TryParse(item.ToString(), out int val) && val == soThang)
                                {
                                    comboBox2_ChonSoThang.SelectedItem = item;
                                    matchFound = true;
                                    break;
                                }
                            }
                            if (!matchFound) comboBox2_ChonSoThang.Text = soThang.ToString();
                        }
                        else
                        {
                            comboBox2_ChonSoThang.Text = thangHeThongRaw;
                        }
                    }
                    // Load Loại Báo Cáo & Số Tuần
                    SetComboBoxValue(comboBox1_ChonLoaiBaoCao, loaiBaoCao);
                    SetComboBoxValue(comboBox2_ChonSoTuan, chonTuan);
                    // Cập nhật hiển thị ẩn/hiện com_ChonSoTuan theo loại báo cáo vừa chọn (Tháng vs Tuần)
                    CapNhatTrangThaiTuan();
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Lỗi LoadThongTin Form 4: {ex.Message}");
            }
        }
        /// <summary>
        /// Hàm bổ trợ gán giá trị an toàn cho ComboBox
        /// </summary>
        private void SetComboBoxValue(ComboBox cb, string? value)
        {
            if (cb == null || string.IsNullOrEmpty(value)) return;
            int index = cb.FindStringExact(value);
            if (index >= 0)
            {
                cb.SelectedIndex = index;
            }
            else
            {
                cb.Text = value; // Fallback nếu chuỗi từ DB không có sẵn trong Items
            }
        }
        private void CauHoiGiaoDien_PhienBan(bool laTanBinh)
        {
            Module_GiaoDien_1_6_HeThong_TrangChu.HienNutXuatPhieu(this, !laTanBinh);
            if (laTanBinh)
            {
                // 🟢 CHẾ ĐỘ TÂN BINH: Mở ra cho phép thao tác
                if (label4 != null) label4.Visible = true;
                comboBox1_ChonLoaiBaoCao.Visible = true;
                comboBox1_ChonLoaiBaoCao.Enabled = true;
                // ⭐ TÂN BINH: Mở phần chọn số tháng
                if (label2_LabelThang != null) label2_LabelThang.Visible = true;
                if (comboBox2_ChonSoThang != null) comboBox2_ChonSoThang.Visible = true;
                // Gọi hàm này để nó tự tính toán ẩn/hiện "Tuần" 
                // dựa trên giá trị đang chọn trong comboBox1
                CapNhatTrangThaiTuan();
            }
            else
            {
                // 🔴 CHẾ ĐỘ CBCS: Đóng lại, ẩn mình hoàn toàn
                if (label4 != null) label4.Visible = false;
                comboBox1_ChonLoaiBaoCao.Visible = false;
                // Ẩn luôn các phần liên quan đến "Tuần"
                if (label2_ChonTuan != null) label2_ChonTuan.Visible = false;
                if (comboBox2_ChonSoTuan != null) comboBox2_ChonSoTuan.Visible = false;
                // ⭐ CBCS: Ẩn phần chọn số tháng cho giao diện gọn
                if (label2_LabelThang != null) label2_LabelThang.Visible = false;
                if (comboBox2_ChonSoThang != null) comboBox2_ChonSoThang.Visible = false;
                // Mặc định giá trị ngầm là "Tháng" để các hàm Xuất file 
                // ở phía sau vẫn chạy đúng logic cho CBCS
                comboBox1_ChonLoaiBaoCao.Text = "Tháng";
            }
        }
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            // Việc tính tỷ lệ sẽ do ThucHienReloadAsync -> SetDeNghiVaTinhTyLe làm ngay sau đó,
            // nên tạm gỡ handler để không đọc Module/DB hai lần trên UI thread lúc form đang mở.
            com_DeNghi.SelectedIndexChanged -= Com_DeNghi_SelectedIndexChanged;
            try
            {
                LoadComboBoxDeNghi();
                if (com_DeNghi.SelectedIndex == -1 && com_DeNghi.Items.Count > 0)
                    com_DeNghi.SelectedIndex = 0;
            }
            finally
            {
                com_DeNghi.SelectedIndexChanged -= Com_DeNghi_SelectedIndexChanged;
                com_DeNghi.SelectedIndexChanged += Com_DeNghi_SelectedIndexChanged;
            }
            Form6_8_CaiDat_TyLeQuyDinhE29.OnQuyDinhChanged += ReloadQuyDinh;
        }
        private void ReloadQuyDinh()
        {
            if (InvokeRequired)
            {
                Invoke(new Action(ReloadQuyDinh));
                return;
            }
            LoadQuyDinhTheoDeNghi(); // 🔥 GỌI TRỰC TIẾP
            // Đổi tỷ lệ / cách tính (tỷ lệ % <-> số lượng) => Bảng 2 + báo cáo phải theo ngay, không chờ lần nạp lại sau
            _ = TinhLaiBang2SauKhiDoiQuyDinhAsync();
        }
        private async Task TinhLaiBang2SauKhiDoiQuyDinhAsync()
        {
            try
            {
                if (IsDisposed || Disposing || !KiemTraCoDuLieuDanhSach()) return;
                _allowLoadBang2 = true;
                await Bang2_Async();
            }
            catch (Exception ex) { Debug.WriteLine("[ReloadQuyDinh] " + ex.Message); }
        }
        private void CapNhatTrangThaiTuan()
        {
            if (comboBox1_ChonLoaiBaoCao.SelectedItem == null)
                return;
            bool laTuan = comboBox1_ChonLoaiBaoCao.Text
                .Equals("Tuần", StringComparison.OrdinalIgnoreCase);
            // Hiện / Ẩn control
            label2_ChonTuan.Visible = laTuan;
            comboBox2_ChonSoTuan.Visible = laTuan;
            if (!laTuan)
            {
                comboBox2_ChonSoTuan.SelectedIndex = -1;
                return;
            }
            // == GỢI Ý TUẦN THEO NGÀY ==
            if (string.IsNullOrWhiteSpace(comboBox2_ChonSoTuan.Text))
            {
                int day = DateTime.Now.Day;
                int tuan =
                    day <= 7 ? 1 :
                    day <= 14 ? 2 :
                    day <= 21 ? 3 : 4;
                string goiY = $"Tuần {tuan}";
                if (comboBox2_ChonSoTuan.Items.Contains(goiY))
                    comboBox2_ChonSoTuan.SelectedItem = goiY;
            }
        }
        private void comboBox1_ChonLoaiBaoCao_SelectedIndexChanged(object? sender, EventArgs e)
        {
            CapNhatTrangThaiTuan();
        }
        // 🌟 TỐI ƯU HIỆU SUẤT: Cờ chặn chống gọi hàm lặp lại gây tốn CPU
            //// Set trạng thái, màu, chỉ chọn item (không xóa thêm)
                //// Khi thiết lập StatusStrip
                //toolStripStatusLabel2.Spring = true;      // chiếm phần còn lại
                //toolStripStatusLabel2.TextAlign = ContentAlignment.MiddleRight;
                //// Hiển thị ở toolStripStatusLabel2, căn phải
        private void LuuLuaChonMoThuMuc()
        {
            string csdlPath = _csdl2Path;
            if (string.IsNullOrWhiteSpace(csdlPath) || !File.Exists(csdlPath)) return;
            try
            {
                using var conn = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(csdlPath));
                conn.Open();
                // Mã hóa dữ liệu
                string chex = Module_BaoMatAES.MaHoa(Check_MoThuMuc.Checked ? "TRUE" : "FALSE");
                // Đảm bảo bản ghi ID=1 tồn tại
                using (var cmdCheck = new SqliteCommand("SELECT COUNT(*) FROM ThongTin WHERE ID = 1", conn))
                {
                    long count = (long)cmdCheck.ExecuteScalar()!;
                    if (count == 0)
                    {
                        using var cmdInsert = new SqliteCommand("INSERT INTO ThongTin (ID) VALUES (1)", conn);
                        cmdInsert.ExecuteNonQuery();
                    }
                }
                // Update
                using var cmdUpdate = new SqliteCommand(@"
UPDATE ThongTin SET
    Chex_MoiThuMucXuat = @Chex_MoiThuMucXuat
WHERE ID = 1", conn);
                cmdUpdate.Parameters.AddWithValue("@Chex_MoiThuMucXuat", chex);
                cmdUpdate.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Module_ThongBao.Loi("Lỗi lưu lựa chọn mở thư mục: " + ex.Message);
            }
        }
        private void CapNhatMauCheckMoThuMuc() => Check_MoThuMuc.ForeColor = Check_MoThuMuc.Checked ? Color.Green : Color.Red;
        private void Check_MoThuMuc_CheckedChanged(object? sender, EventArgs e)
        {
            CapNhatMauCheckMoThuMuc();
            LuuLuaChonMoThuMuc();
        }
        private void LoadSettings() => CapNhatMauCheckMoThuMuc();
        private void ChuanHoaVaGanDeNghi(string rawDeNghi, bool isCheDoNam)
        {
            if (string.IsNullOrWhiteSpace(rawDeNghi))
            {
                if (com_DeNghi.Items.Count > 0) com_DeNghi.SelectedIndex = 0;
                return;
            }
            string targetVal = rawDeNghi.Trim();
            if (isCheDoNam)
            {
                // Ánh xạ sang chuẩn Năm (ĐVQT, ĐVTT, HTNV, KHTNV, Không PL)
                targetVal = targetVal.ToUpperInvariant() switch
                {
                    "LOẠI 1" or "LOAI 1" or Module_HeThong.Loai_1 => Module_HeThong.XLDV_DVQT,
                    "LOẠI 2" or "LOAI 2" or Module_HeThong.Loai_2 => Module_HeThong.XLDV_DVTT,
                    "LOẠI 3" or "LOAI 3" or Module_HeThong.Loai_3 => Module_HeThong.XLDV_HTNV,
                    "LOẠI 4" or "LOAI 4" or Module_HeThong.Loai_4 => Module_HeThong.XLDV_KHTNV,
                    _ => Module_HeThong.PL_KHONG_PL
                };
            }
            else
            {
                // Ánh xạ sang chuẩn Tháng (Loại 1, Loại 2, Loại 3, Loại 4, Không PL)
                targetVal = targetVal.ToUpperInvariant() switch
                {
                    "ĐVQT" or "DVQT" or Module_HeThong.XLDV_DVQT => Module_HeThong.Loai_1,
                    "ĐVTT" or "DVTT" or Module_HeThong.XLDV_DVTT => Module_HeThong.Loai_2,
                    "HTNV" or Module_HeThong.XLDV_HTNV => Module_HeThong.Loai_3,
                    "KHTNV" or Module_HeThong.XLDV_KHTNV => Module_HeThong.Loai_4,
                    _ => Module_HeThong.PL_KHONG_PL
                };
            }
            int idx = com_DeNghi.FindStringExact(targetVal);
            if (idx >= 0)
            {
                com_DeNghi.SelectedIndex = idx;
            }
            else
            {
                com_DeNghi.Text = targetVal;
            }
        }
        public void LoadComboBoxDeNghi()
        {
            bool laTanBinh = LaTanBinh();
            bool isCheDoNam = comboBox1_CheDoXetThiDua.Text.Trim().Equals("Năm", StringComparison.OrdinalIgnoreCase);
            bool isKichHoatAnhXa = !laTanBinh && isCheDoNam;
            // Lưu lại giá trị hiện tại để tiến hành ánh xạ
            string currentValue = com_DeNghi.Text?.Trim() ?? string.Empty;
            string[] itemsMoi = isKichHoatAnhXa
                ? new string[] { Module_HeThong.XLDV_DVQT, Module_HeThong.XLDV_DVTT, Module_HeThong.XLDV_HTNV, Module_HeThong.XLDV_KHTNV, Module_HeThong.PL_KHONG_PL }
                : new string[] { Module_HeThong.Loai_1, Module_HeThong.Loai_2, Module_HeThong.Loai_3, Module_HeThong.Loai_4, Module_HeThong.PL_KHONG_PL };
            com_DeNghi.BeginUpdate();
            try
            {
                com_DeNghi.Items.Clear();
                com_DeNghi.Items.AddRange(itemsMoi);
                // Ánh xạ giá trị cũ sang tập item mới của chế độ tương ứng
                ChuanHoaVaGanDeNghi(currentValue, isKichHoatAnhXa);
            }
            finally
            {
                com_DeNghi.EndUpdate();
            }
        }
        private void InitToolTips()
        {
            // Chống gọi lại nhiều lần không cần thiết
            if (_daKhoiTaoToolTip) return;
            // An toàn từ gốc: Kiểm tra ToolTip có tồn tại không
            if (toolTip1 == null) return;
            try
            {
                //CẤU HÌNH CHUNG ==
                toolTip1.IsBalloon = true;
                toolTip1.ToolTipTitle = Module_HeThong.Goi_Y_Thao_Tac;
                toolTip1.ToolTipIcon = ToolTipIcon.Info;
                // UX: phản hồi nhanh – không gây khó chịu
                toolTip1.InitialDelay = 300;
                toolTip1.AutoPopDelay = 2500;
                toolTip1.ReshowDelay = 100;
                toolTip1.ShowAlways = true;
                // 🌟 TỐI ƯU CẤU TRÚC RAM: Dùng mảng ValueTuple thay cho Dictionary
                // Triệt tiêu chi phí băm (Hashing Overhead) và dọn sạch Heap Allocation.
                (Control? control, string noiDung)[] danhSachToolTip = new (Control?, string)[]
                {
 //LƯU / KIỂM TRA ==
                    (kryptonButton_LuuThongTin,        "Lưu toàn bộ thông tin đã nhập"),
                    (kryptonButton_Refresh,            "Làm mới dữ liệu và nhập lại từ đầu"),
                    (kryptonButton_KiemTraTLvaQS,      "Kiểm tra quân số và tỷ lệ theo dữ liệu hiện có"),
                    (kryptonButton_MayTinh,            "Mở công cụ máy tính hỗ trợ tính toán nhanh"),
 //XUẤT TỆP ==
                    (kryptonButton_ChonDuongDanLuu,    "Chọn đường dẫn để lưu tệp xuất ra"),
                    (Check_MoThuMuc,                   "Tự động mở thư mục chứa tệp sau khi xuất"),
                    (kryptonButton_XuatPhieu,          "Xuất phiếu biểu quyết"),
                    (kryptonButton_XuatTrinhKy,        "Xuất tệp trình ký theo mẫu quy định"),
                    (kryptonButton_XuatTatCa,          "Xuất toàn bộ dữ liệu ra các tệp Excel"),
                    (kryptonButton_MoThuMuc,           "Mở thư mục chứa các tệp đã xuất"),
                    (kryptonButton1_TomTatThanhTich,           "Mở form Tóm tắt tổng hợp thành tích tập thể"),
                    (kryptonButton1_XuatTepPdf,        "Xuất tệp *.pdf để gửi lên phần mềm QLVB ĐHTN")
                };
                // 🌟 XỬ LÝ LỖI PHÂN MẢNH (ISOLATED EXCEPTION)
                int soLoi = 0;
                foreach (var (control, noiDung) in danhSachToolTip)
                {
                    // Bỏ qua an toàn nếu control chưa kịp render hoặc bị null
                    if (control == null)
                    {
                        soLoi++;
                        continue;
                    }
                    try
                    {
                        // Kiểm tra vòng đời của Control trước khi gán API
                        if (control.IsDisposed) continue;
                        toolTip1.SetToolTip(control, noiDung);
                    }
                    catch
                    {
                        // Bẫy lỗi cục bộ: Lỗi ở 1 nút không làm sập vòng lặp gán của các nút khác
                        soLoi++;
                    }
                }
                //if DEBUG
                // Hệ thống cảnh báo nội bộ dành riêng cho Lập trình viên (Không hiện ở bản Release)
                if (soLoi > 0)
                    System.Diagnostics.Debug.WriteLine($"[InitToolTips] Hệ thống bỏ qua {soLoi} control do chưa khởi tạo hoặc bị null.");
                //endif
                // Đánh dấu hoàn tất để khóa cổng
                _daKhoiTaoToolTip = true;
            }
            catch (Exception ex)
            {
                // Bắt lỗi tổng và in ra Output để Lập trình viên theo dõi
                System.Diagnostics.Debug.WriteLine($"[Lỗi nghiêm trọng tại InitToolTips]: {ex.Message}");
            }
        }
        // Chạy ở FormClosed/Disposed (không phải FormClosing: tránh giải phóng tài nguyên khi việc đóng bị hủy).
        private void DonDep()
        {
            Module_DanduongGPS.OnDatabaseChanged -= SuKien_DatabaseChanged;
            Module_TaiKhoan.OnPhienBanThayDoi -= SuKien_PhienBanThayDoi;
            Form6_9_CaiDat_TyLeBanChiHuy.OnQuyDinhBCHChanged -= SuKien_DatabaseChanged;
            Form6_8_CaiDat_TyLeQuyDinhE29.OnQuyDinhChanged -= ReloadQuyDinh;
            _uiDecryptCache.Clear();
            if (formTinhToan != null && !formTinhToan.IsDisposed) formTinhToan.Dispose();
            if (form11 != null && !form11.IsDisposed) form11.Dispose();
        }
        // Form đang ẩn (Form2_2_PhanLoai_DanhSach/Form khác đang hiện trong PanelContainer) thì KHÔNG reload ngay:
        // trước đây mỗi lần Form2_2_PhanLoai_DanhSach thêm/xóa/lưu dữ liệu, Form1_6_HeThong_TrangChu vẫn chạy full 8 truy vấn + vẽ lại 2 lưới trên UI thread
        // -> chính là chỗ gây giật Form2_2_PhanLoai_DanhSach. Giờ chỉ đánh dấu, reload khi Form1_6_HeThong_TrangChu hiện lại (Form1_6_HeThong_TrangChu_VisibleChanged).
        // Form6_1_CaiDat_TrangChinh đổi "4. Chế độ sử dụng" (CBCS / Tân binh / Học viên): bảng nguồn, tỷ lệ quy định, BCH... đều đổi theo chế độ.
        // Trước đây Form1_6_HeThong_TrangChu không nghe sự kiện này, chỉ dựa vào chữ ký tệp CSDL khi quay về Trang chủ (tệp đang mở có thể chưa
        // cập nhật thời gian/kích thước) => Bảng 1 / Bảng 2 giữ tỷ lệ % của chế độ cũ. Nay: bỏ mọi bộ đệm theo chế độ và nạp lại.
        private void SuKien_PhienBanThayDoi(object? sender, EventArgs e)
        {
            if (!this.IsHandleCreated || this.IsDisposed) return;
            this.BeginInvoke(new Action(async () =>
            {
                if (this.IsDisposed) return;
                if (form11 != null && !form11.IsDisposed) form11.Close();   // cửa sổ kiểm tra tỷ lệ còn mở là của chế độ cũ
                _laTanBinhCached = null;
                _anhQuanSo = null;   // ảnh chụp quân số thuộc chế độ cũ
                _cachedTongBCH = -1;
                Module_ChuKyCSDL.DanhDauThayDoi();   // CanNapLaiKhiQuayLai chắc chắn trả true
                if (!this.Visible)
                {
                    _canReloadKhiHienThi = true;
                    return;
                }
                try { await ReloadDuLieuAsync(); }
                catch (Exception ex) { Debug.WriteLine("[Form1_6_HeThong_TrangChu] reload khi đổi chế độ: " + ex.Message); }
            }));
        }
        private void SuKien_DatabaseChanged()
        {
            if (this.IsHandleCreated && !this.IsDisposed)
            {
                this.BeginInvoke(new Action(async () =>
                {
                    if (this.IsDisposed) return;
                    if (!this.Visible)
                    {
                        _canReloadKhiHienThi = true;
                        return;
                    }
                    await ReloadDuLieuAsync();
                }));
            }
        }
        private void KryptonDataGridView2_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            // 1. Guard Clauses (Kiểm tra an toàn và thoát sớm)
            if (sender is not DataGridView dgv) return;
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            if (dgv.Columns[e.ColumnIndex].Name != "Ket luan") return;
            // Chỉ xử lý dòng có STT (ID) = 1
            var sttCell = dgv.Rows[e.RowIndex].Cells["ID"].Value?.ToString();
            if (sttCell != "1") return;
            string noiDung = e.Value?.ToString() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(noiDung)) return;
            // 2. Xác định trạng thái, Icon và Màu sắc mặc định
            bool isChuaDat = noiDung.IndexOf("Chưa đạt", StringComparison.OrdinalIgnoreCase) >= 0;
            bool isDaDat = noiDung.StartsWith("Đạt ", StringComparison.OrdinalIgnoreCase);   // "Đạt tỷ lệ..." hoặc "Đạt chỉ tiêu số lượng"
            Module_IconLuoi.Loai? iconToDraw = null;
            Color textColor = e.CellStyle!.ForeColor;
            if (isChuaDat)
            {
                iconToDraw = Module_IconLuoi.Loai.ChuaDat;
                textColor = Color.Red;
            }
            else if (isDaDat)
            {
                iconToDraw = Module_IconLuoi.Loai.Dat;
                textColor = Color.DarkGreen;
            }
            // Nếu không thỏa điều kiện nào, nhả lại cho DataGridView tự vẽ và thoát
            if (iconToDraw == null) return;   // không Handled -> DataGridView tự vẽ 1 lần (trước: PaintContent + vẽ mặc định = vẽ chữ 2 lần)
            // 3. Bắt đầu vẽ: chỉ nền + nền bôi đen (KHÔNG Border/Focus => ô có icon không bị vẽ viền riêng)
            e.Paint(e.CellBounds, Module_IconLuoi.PhanNenO);
            // Đổi màu chữ thành trắng nếu dòng đang được bôi đen (chọn)
            if ((e.State & DataGridViewElementStates.Selected) == DataGridViewElementStates.Selected)
            {
                textColor = e.CellStyle.SelectionForeColor;
            }
            // 4. Các hằng số kích thước
            int ICON_SIZE = Math.Min(Module_IconLuoi.CoTheoDpi(dgv), Math.Max(8, e.CellBounds.Height - 4));
            const int PADDING_ICON_TEXT = 6;
            // 5. Tính toán tọa độ và vẽ (dùng font cache, KHÔNG new Font mỗi ô)
            Font boldFont = _cachedGridFontBold ?? e.CellStyle.Font;
            int textWidth = TextRenderer.MeasureText(e.Graphics!, noiDung, boldFont).Width;
            int totalContentWidth = ICON_SIZE + PADDING_ICON_TEXT + textWidth;
            int xIcon = e.CellBounds.X + Math.Max(0, (e.CellBounds.Width - totalContentWidth) / 2);
            Module_IconLuoi.VeTrongO(e.Graphics!, iconToDraw.Value, e.CellBounds, xIcon, ICON_SIZE);
            int textStartX = xIcon + ICON_SIZE + PADDING_ICON_TEXT;
            Rectangle textBounds = new Rectangle(
                textStartX,
                e.CellBounds.Y,
                Math.Max(0, e.CellBounds.Width - (textStartX - e.CellBounds.X)),
                e.CellBounds.Height);
            TextFormatFlags flags = TextFormatFlags.VerticalCenter | TextFormatFlags.Left |
                                    TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding;
            TextRenderer.DrawText(e.Graphics!, noiDung, boldFont, textBounds, textColor, flags);
            // 6. Khóa sự kiện: Báo cho hệ thống biết ta đã tự tay vẽ xong, không cần vẽ đè văn bản gốc lên nữa
            e.Handled = true;
        }
        private readonly SemaphoreSlim _reloadLock = new SemaphoreSlim(1, 1);
        // Form1_5_HeThong_KhungChinh dùng để tránh gọi reload trùng lặp
        public bool DangReload => _reloadLock.CurrentCount == 0;
        public DateTime ThoiDiemReloadCuoiUtc { get; private set; } = DateTime.MinValue;
        private readonly ConcurrentDictionary<string, string> _uiDecryptCache = new(StringComparer.Ordinal);
        private void KryptonDataGridView1_RowPostPaint(object? sender, DataGridViewRowPostPaintEventArgs e)
        {
            var grid = sender as DataGridView;
            if (grid == null || grid.Font == null) return;
            string rowIdx = (e.RowIndex + 1).ToString();
            Rectangle headerBounds = new Rectangle(
                e.RowBounds.Left,
                e.RowBounds.Top,
                grid.RowHeadersWidth,
                e.RowBounds.Height);
            // Tuyệt đối KHÔNG DÙNG new Font() ở đây. Dùng luôn grid.Font
            // Dùng TextRenderer siêu tốc của Windows Core thay cho Graphics.DrawString
            TextFormatFlags flags = TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter | TextFormatFlags.NoPadding;
            TextRenderer.DrawText(e.Graphics, rowIdx, grid.Font, headerBounds, Color.Black, flags);
        }
        private HashSet<string> _dsDonViBoQuaCanhBao = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        private void DieuChinhCoChuLabel11()
        {
            // Bỏ qua nếu label chưa được khởi tạo hoặc đang rỗng
            if (label11 == null || string.IsNullOrWhiteSpace(label11.Text)) return;
            string duongDan = label11.Text.Trim();
            float coChuMoi = label11.Font.Size; // Lấy cỡ chữ hiện tại làm gốc
            // 🌟 ƯU TIÊN 1: Nếu đường dẫn dài từ 70 ký tự trở lên -> Ép về cỡ 8 để chống tràn
            if (duongDan.Length >= 70)
            {
                coChuMoi = 8f;
            }
            // 🌟 ƯU TIÊN 2: Nếu kết thúc bằng chữ "Desktop" (Không phân biệt hoa/thường) -> Phóng to cỡ 10
            else if (duongDan.EndsWith("Desktop", StringComparison.OrdinalIgnoreCase))
            {
                coChuMoi = 10f;
            }
            else
            {
                // (Tùy chọn) Bạn có thể set cỡ chữ mặc định ở đây cho các trường hợp còn lại
                // coChuMoi = 9f; 
            }
            // TỐI ƯU HIỆU NĂNG: Chỉ khởi tạo lại đối tượng Font khi cỡ chữ thực sự có thay đổi
            if (label11.Font.Size != coChuMoi)
            {
                // Giữ nguyên kiểu chữ (FontFamily) và định dạng (Style: Bold, Italic...) hiện có
                Module_HamDungChung.DoiFont(label11, new Font(label11.Font.FontFamily, coChuMoi, label11.Font.Style));
            }
        }
        private void GanNgayThangNamVaoCombobox(bool khoaCombobox)
        {
            if (comboBox_Ngay == null || comboBox_Thang == null || comboBox_Nam == null)
                return;
            DateTime now = DateTime.Now;
            int namHeThong = Module_HeThong.LayNamHeThong();
            // Khởi tạo 1 lần duy nhất
            if (!isComboBoxInitDone)
            {
                comboBox_Ngay.Items.Clear();
                comboBox_Thang.Items.Clear();
                comboBox_Nam.Items.Clear();
                for (int i = 1; i <= 31; i++)
                    comboBox_Ngay.Items.Add(i.ToString("D2"));
                // 🌟 SỬA TẠI ĐÂY: Thêm logic định dạng tháng cho Combobox
                for (int i = 1; i <= 12; i++)
                {
                    // Tháng 1, 2 hiển thị "01", "02". Tháng 3 đến 12 hiển thị "3", "4"... "12"
                    string hienThiThang = (i == 1 || i == 2) ? i.ToString("D2") : i.ToString();
                    comboBox_Thang.Items.Add(hienThiThang);
                }
                for (int i = namHeThong - 1; i <= namHeThong + 10; i++)
                    comboBox_Nam.Items.Add(i.ToString());
                isComboBoxInitDone = true;
            }
            // Gán giá trị hiện tại theo đúng quy luật mới
            comboBox_Ngay.SelectedItem = now.Day.ToString("D2");
            // Gán tháng hiện tại cho khớp với danh sách item vừa nạp
            comboBox_Thang.SelectedItem = (now.Month == 1 || now.Month == 2) ? now.Month.ToString("D2") : now.Month.ToString();
            comboBox_Nam.SelectedItem = namHeThong.ToString();
            // Enable / Disable đồng bộ
            bool enable = !khoaCombobox;
            comboBox_Ngay.Enabled = enable;
            comboBox_Thang.Enabled = enable;
            comboBox_Nam.Enabled = enable;
        }
        private void checkBox1_TuDongChonNgayThang_CheckedChanged(object? sender, EventArgs e)
        {
            bool isChecked = checkBox1_TuDongChonNgayThang.Checked;
            // Set combobox
            GanNgayThangNamVaoCombobox(isChecked);
            // Set màu
            checkBox1_TuDongChonNgayThang.ForeColor = isChecked ? Color.Green : Color.Red;
            // Lưu vào CSDL
            try
            {
                string csdlPath = _csdl2Path;
                if (!string.IsNullOrWhiteSpace(csdlPath) && File.Exists(csdlPath))
                {
                    using var conn = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(csdlPath));
                    conn.Open();
                    using var cmd = new SqliteCommand(
                        "UPDATE ThongTin SET TuDongGanNgayThangNamHienTai = @val WHERE ID = 1", conn);
                    cmd.Parameters.AddWithValue("@val", Module_BaoMatAES.MaHoa(isChecked ? "TRUE" : "FALSE"));
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                ThongBao("Lỗi lưu trạng thái tự động ngày/tháng/năm: " + ex.Message);
            }
        }
        private void CoDinhThanhTienTrinh()
        {
            // Khóa cứng kích thước thanh tiến trình: ToolStripProgressBar mặc định AutoSize = true nên khi
            // Visible đổi (Progress_Start/Progress_End) hoặc statusStrip layout lại, thanh bị giãn to ra.
            var pb = toolStripProgressBar1;
            pb.AutoSize = false;
            pb.Size = new Size(120, 16);
            pb.Margin = new Padding(4, 5, 4, 5);
            pb.Minimum = 0;
            pb.Maximum = 100;
            pb.Style = ProgressBarStyle.Continuous;
            // Bật double buffer cho StatusStrip để hết nhấp nháy
            typeof(Control).GetProperty("DoubleBuffered",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
                ?.SetValue(statusStrip1, true);
        }
        private void Progress_Step(int value)
        {
            if (IsDisposed || Disposing) return;
            int newValue = toolStripProgressBar1.Value + value;
            if (newValue > toolStripProgressBar1.Maximum)
                newValue = toolStripProgressBar1.Maximum;
            if (newValue < toolStripProgressBar1.Minimum)
                newValue = toolStripProgressBar1.Minimum;
            toolStripProgressBar1.Value = newValue;
        }
        private void Progress_Start()
        {
            if (IsDisposed || Disposing) return;
            toolStripProgressBar1.Value = 0;
            toolStripProgressBar1.Visible = true;   // kích thước đã khóa nên không còn giãn
        }
        private void Progress_End()
        {
            if (IsDisposed || Disposing) return;
            toolStripProgressBar1.Value = toolStripProgressBar1.Maximum;
            toolStripProgressBar1.Visible = false;
        }
        private async Task Progress_StepAsync(int value)
        {
            if (IsDisposed || Disposing) return;
            int target = Math.Clamp(toolStripProgressBar1.Value + value,
                                    toolStripProgressBar1.Minimum, toolStripProgressBar1.Maximum);
            while (!IsDisposed && !Disposing && toolStripProgressBar1.Value < target)
            {
                toolStripProgressBar1.Value = Math.Min(toolStripProgressBar1.Value + 2, target);
                await Task.Delay(15);   // 15ms khớp nhịp timer Windows, 5ms không nhanh hơn mà chỉ tốn CPU
            }
        }
        private async Task Progress_EndAsync()
        {
            if (IsDisposed || Disposing) return;
            int current = 0;
            int max = 100;
            Action getValues = () =>
            {
                current = toolStripProgressBar1.Value;
                max = toolStripProgressBar1.Maximum;
            };
            if (InvokeRequired) Invoke(getValues); else getValues();
            if (current < max)
            {
                await Progress_StepAsync(max - current);
            }
            // ⭐ ÉP XUNG: Giảm thời gian khựng lại lúc đạt 100% từ 200ms xuống 50ms
            await Task.Delay(50);
            Action closeProgress = () =>
            {
                toolStripProgressBar1.Visible = false;
                toolStripProgressBar1.Value = 0;
            };
            if (InvokeRequired) Invoke(closeProgress); else closeProgress();
        }
        private void datChieuCaoNut()
        {
            int h = comboBox_DiaDiem.PreferredSize.Height;
            Krypton.Toolkit.KryptonButton[] buttons =
            {
                kryptonButton_Refresh,
                kryptonButton_KiemTraTLvaQS,
                kryptonButton_MayTinh,
                kryptonButton_XuatPhieu,
                kryptonButton_XuatTrinhKy,
                kryptonButton_XuatTatCa,
                kryptonButton_LuuThongTin,
                kryptonButton_ChonDuongDanLuu,
                kryptonButton_MoThuMuc,
                kryptonButton1_TomTatThanhTich,
                kryptonButton1_XuatTepPdf // 🌟 BỔ SUNG THÊM NÚT NÀY VÀO ĐÂY ĐỂ ĐỒNG BỘ CHIỀU CAO
            };
            foreach (var btn in buttons)
                btn.Height = h + 3;
        }
        private void ThongBao(string message)
        {
            if (this.InvokeRequired) // 'this' là Form
            {
                this.Invoke(new Action(() => toolStripStatusLabel1.Text = message));
            }
            else
            {
                toolStripStatusLabel1.Text = message;
            }
        }
        private class ComboItem
        {
            public int ID { get; set; }
            public string Text { get; set; } = null!;
            public override string ToString() => Text;
        }
        private void tabPage2_Click(object? sender, EventArgs e)
        {
            piePanel?.Invalidate();
        }
            //// =========================================================
            //// 1. FONT
            //// =========================================================
            //_pieFont ??= new Font(
            //// =========================================================
            //// 2. CHỈ LẤY 4 NHÓM DỮ LIỆU
            ////    Loại 2, Loại 3, Loại 4, Không phân loại
            ////    Không vẽ Loại 1
            //// =========================================================
            //// =========================================================
            //// 3. KIỂM TRA DỮ LIỆU
            //// =========================================================
            //// =========================================================
            //// 4. XÁC ĐỊNH KÍCH THƯỚC BIỂU ĐỒ
            //// =========================================================
            //// =========================================================
            //// 5. VẼ CÁC MIẾNG BÁNH
            //// =========================================================
                //// -----------------------------------------------------
                //// Tách nhẹ miếng bánh đang được chọn
                //// -----------------------------------------------------
                //// -----------------------------------------------------
                //// Đổ bóng
                //// -----------------------------------------------------
                //// -----------------------------------------------------
                //// Gradient màu miếng bánh
                //// -----------------------------------------------------
                //// -----------------------------------------------------
                //// Viền miếng bánh
                //// -----------------------------------------------------
                //// -----------------------------------------------------
                //// Nhãn bên trong miếng bánh
                //// -----------------------------------------------------
                //// -----------------------------------------------------
                //// Cập nhật góc bắt đầu miếng bánh tiếp theo
                //// -----------------------------------------------------
                //startAngle += sweepAngle;
            //}
            //// =========================================================
            //// 6. VẼ CHÚ THÍCH
            //// =========================================================
            //Rectangle legendRect = new Rectangle(
            //// Cấu hình font và vị trí
            //int x = bounds.Left + 10;
            //int y = bounds.Top + 10;
            //int lineHeight = 26;
            //// Font chữ thường và in đậm cho Tổng
            //using Font fontThuong = new Font(Module_HeThong.TenFontHeThong, 9f, FontStyle.Regular);
            //using Font fontDam = new Font(Module_HeThong.TenFontHeThong, 9f, FontStyle.Bold);
            //// 1. Vẽ Tổng cộng
            //g.DrawString("Tổng cộng", fontDam, Brushes.Black, x, y);
            //g.DrawString(_pieTongQuanSo.ToString("N0"), fontDam, Brushes.Black, x + 120, y);
            //y += lineHeight + 5;
            //// 2. Vẽ Loại 1 (Không có trong Pie nhưng có trong ghi chú)
            //// Format: Loại 1: 960/4800 (20.00%)
            //double ptLoai1 = _pieChiTietLoai2_Tong > 0 ? (_pieChiTietLoai1 * 100.0 / _pieChiTietLoai2_Tong) : 0;
            //string textLoai1 = $"{Module_HeThong.Loai_1}: {_pieChiTietLoai1}/{_pieChiTietLoai2_Tong} ({ptLoai1:0.00}%)";
            //g.DrawString(textLoai1, fontThuong, Brushes.Black, x, y);
            //y += lineHeight;
            //// 3. Vẽ Loại 2 (Đã gộp Loại 1)
            //// Format: Loại 2: 4800/6000 (80.00%)
            //double ptLoai2 = _pieTongQuanSo > 0 ? (_pieChiTietLoai2_Tong * 100.0 / _pieTongQuanSo) : 0;
            //string textLoai2 = $"{Module_HeThong.Loai_2}: {_pieChiTietLoai2_Tong}/{_pieTongQuanSo} ({ptLoai2:0.00}%)";
            //g.DrawString(textLoai2, fontThuong, Brushes.Black, x, y);
            //y += lineHeight;
            //// 4. Vẽ Loại 3
            //// Format: Loại 3: 1200/6000 (20.00%)
            //int valLoai3 = pieData.ContainsKey(Module_HeThong.Loai_3) ? pieData[Module_HeThong.Loai_3] : 0;
            //double ptLoai3 = _pieTongQuanSo > 0 ? (valLoai3 * 100.0 / _pieTongQuanSo) : 0;
            //string textLoai3 = $"{Module_HeThong.Loai_3}: {valLoai3}/{_pieTongQuanSo} ({ptLoai3:0.00}%)";
            //g.DrawString(textLoai3, fontThuong, Brushes.Black, x, y);
            //y += lineHeight;
            //// 5. Vẽ Loại 4 (Nếu có)
            //// 6. Vẽ Không PL (Nếu có)
        /// <summary>
        /// NGUỒN DUY NHẤT của biểu đồ tròn: lấy ĐÚNG số "KQ Hiện tại" của Bảng 2 vừa tính (<see cref="KetQuaBang2"/>, Bang2_Async gọi
        /// ngay sau Module_TyLeBang2.CongBo) => biểu đồ không tự quét CSDL riêng, luôn khớp Bảng 2 đang hiển thị.
        /// Cách tính % của lát giữ nguyên (Module_TyLeBang2.DungLatBieuDo); chỉ nhãn + ghi chú đổi theo chế độ Tháng/Năm giống cột "Thông tin" Bảng 2.
        /// kq == null => xóa trắng biểu đồ. Chỉ gọi trên luồng UI.
        /// </summary>
        private void VeBieuDoTuBang2(KetQuaBang2? kq)
        {
            if (kq == null || kq.TongQS <= 0)
            {
                pieData = new Dictionary<string, int>();
                _latBieuDo = null;
            }
            else
            {
                var (tenL1, tenL2, tenL3, tenL4, tenKPL) = LayTenPhanLoaiHienThi();
                pieData = new Dictionary<string, int>
                {
                    { tenL1, kq.Loai1 },
                    { tenL2, kq.Loai2 },
                    { tenL3, kq.Loai3 },
                    { tenL4, kq.Loai4 },
                    { tenKPL, kq.KhongPL }
                };
                _latBieuDo = Module_TyLeBang2.DungLatBieuDo(kq.Loai1, kq.Loai2, kq.Loai3, kq.Loai4, kq.KhongPL,
                    tenL1, tenL2, tenL3, tenL4, tenKPL);
                if (piePanel is BieuDoTron3D bd) bd.GhiChuChuThich = $"{tenL2} gồm cả {tenL1} · % {tenL1} tính trên {tenL2}";
            }
            if (piePanel != null && !piePanel.IsDisposed) piePanel.Invalidate();
        }
        /// <summary>Tên 5 nhóm phân loại đang hiển thị (Tháng: Loại 1..4; Năm: CSTĐ/CSTT/HTNV/KHTNV) — dùng chung cho Bảng 1, Bảng 2, biểu đồ.</summary>
        private static (string L1, string L2, string L3, string L4, string Kpl) LayTenPhanLoaiHienThi()
        {
            bool laXetNam = Module_HeThong.IsCheDoXetThiDuaNam();
            return laXetNam
                ? (Module_HeThong.PL_CSTD, Module_HeThong.PL_CSTT, Module_HeThong.PL_HTNV, Module_HeThong.PL_KHTNV, Module_HeThong.PL_KHONG_PL)
                : (Module_HeThong.Loai_1, Module_HeThong.Loai_2, Module_HeThong.Loai_3, Module_HeThong.Loai_4, Module_HeThong.PL_KHONG_PL);
        }
        /// <summary>
        /// Form khác gọi (qua Module_BieuDoTronTrangChu) sau khi dữ liệu CBCS đổi: tính lại Bảng 1 -> Bảng 2 (một lần quét CSDL),
        /// biểu đồ vẽ từ Bảng 2 => bảng và biểu đồ cùng đổi, không bao giờ lệch nhau. Chờ lượt sau lần nạp lại đang chạy (nếu có).
        /// </summary>
        public async Task RefreshPieChartAsync()
        {
            if (string.IsNullOrWhiteSpace(_csdl2Path) || IsDisposed || Disposing) return;
            await _reloadLock.WaitAsync();
            try
            {
                if (IsDisposed || Disposing) return;
                if (await Task.Run(KiemTraCoDuLieuDanhSach))
                {
                    if (IsDisposed || Disposing) return;
                    await Bang1_Async();
                    if (IsDisposed || Disposing) return;
                    _allowLoadBang2 = true;
                    await Bang2_Async();
                }
                else
                {
                    CongBoBang2Rong();
                    VeBieuDoTuBang2(null);
                    LamTrongLuoi(kryptonDataGridView1);
                    LamTrongLuoi(kryptonDataGridView2);
                }
            }
            finally
            {
                _reloadLock.Release();
            }
        }
        private void KhoiTaoPieChart()
        {
            if (piePanel != null) return;
            // Biểu đồ tròn 3D tự vẽ (Module_BieuDoTron3D.cs): lấy số liệu từ pieData, tự chạy hiệu ứng khi pieData đổi
            piePanel = new BieuDoTron3D
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                NguonDuLieu = () => pieData,
                NguonLat = () => _latBieuDo,                         // (v4) ưu tiên lát theo quy tắc Bảng 2
                GhiChuChuThich = Module_TyLeBang2.GhiChuChuThich
            };
            pieChart.Controls.Clear();
            pieChart.Controls.Add(piePanel);
            VeBieuDoTuBang2(Module_TyLeBang2.DaTinhGanNhat);   // Bảng 2 có thể đã tính xong trước khi biểu đồ được tạo
        }
        //Thuật toán khác
        private void kryptonButton_MayTinh_Click(object sender, EventArgs e)
        {
            if (_dangMoMayTinh) return;          // đang mở -> bỏ qua click
            _dangMoMayTinh = true;
            var nut = kryptonButton_MayTinh;
            _textGocNutMayTinh ??= nut.Values.Text;   // lưu text + icon gốc đúng 1 lần
            _anhGocNutMayTinh ??= nut.Values.Image;
            void KhoiPhucNut()
            {
                if (IsDisposed || !IsHandleCreated) return;
                nut.Values.Text = _textGocNutMayTinh;
                nut.Values.Image = _anhGocNutMayTinh;
                nut.Enabled = true;
                _dangMoMayTinh = false;
            }
            nut.Enabled = false;
            nut.Values.Text = "Đang mở...";
            try
            {
                if (formTinhToan == null || formTinhToan.IsDisposed)
                {
                    formTinhToan = new Form7_6_CongCu_MayTinh { Owner = this, ShowInTaskbar = false };
                    formTinhToan.FormClosed += (s, ev) => KhoiPhucNut();
                }
                if (!formTinhToan.Visible) formTinhToan.Show();
                formTinhToan.Activate();
                Module_ThongBao.ThanhCong("Gọi máy tính cơ bản");
            }
            catch (Exception ex)
            {
                KhoiPhucNut();
                MessageBox.Show($"Không thể mở máy tính.\n\nChi tiết: {ex.Message}",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        // ⭐ NÂNG CẤP END: Cho trượt nốt phần còn lại tới 100% rồi mới đóng
        //endregion
        private async void kryptonButton_Refresh_Click(object? sender, EventArgs e)
        {
            string textBanDau = kryptonButton_Refresh.Values.Text;
            Image? anhBanDau = kryptonButton_Refresh.Values.Image;
            try
            {
                // 1. KHÓA GIAO DIỆN & BẮT ĐẦU PROGRESS BAR
                kryptonButton_Refresh.Enabled = false;
                kryptonButton_Refresh.Values.Text = "Đang xử lý...";
                kryptonButton_Refresh.Values.Image = null;
                Progress_Start();
                await Task.Delay(100); // Nhường nhịp cho UI render mượt
                // 2. RESET DỮ LIỆU RAM
                await Progress_StepAsync(5);
                Module_TaiKhoan.TenTaiKhoan_RAM = string.Empty;
                // 3. RESET ĐƯỜNG DẪN CSDL RAM
                await Progress_StepAsync(5);
                string[] propNames = { "DuongDanCSDL1", "DuongDanCSDL2", "DuongDanCSDL3", "DuongDanCSDL4", "DuongDanCSDL4ex" };
                foreach (string p in propNames)
                {
                    try
                    {
                        var prop = typeof(Module_DanduongGPS).GetProperty(p);
                        if (prop != null && prop.CanWrite) prop.SetValue(null, string.Empty);
                    }
                    catch { }
                }
                await Progress_StepAsync(5);
                // ⭐ 4. TẠO CSDL TRÊN LUỒNG NGẦM (GIẢI PHÓNG UI THREAD)
                string databaseFolder = Path.Combine(AppContext.BaseDirectory, "Database");
                Directory.CreateDirectory(databaseFolder);
                string[] csdlFiles = { "csdl1.db", "csdl2.db", "csdl3.db", "csdl4.db", "csdlex.xlsx" };
                // Ném toàn bộ tác vụ ổ cứng vào Background Thread để Progress Bar không bị giật
                await Task.Run(() =>
                {
                    foreach (string file in csdlFiles)
                    {
                        try
                        {
                            string duongDan = Path.Combine(databaseFolder, file);
                            if (File.Exists(duongDan)) continue;
                            if (file.EndsWith(".db", StringComparison.OrdinalIgnoreCase))
                            {
                                var builder = new SqliteConnectionStringBuilder
                                {
                                    DataSource = duongDan,
                                    Mode = SqliteOpenMode.ReadWriteCreate,
                                    Pooling = true
                                };
                                using (var conn = new SqliteConnection(builder.ToString()))
                                {
                                    conn.Open();
                                    using (var cmd = conn.CreateCommand())
                                    {
                                        // Chỉ ghi tệp SQLite rỗng hợp lệ - KHÔNG tạo bảng "DanhSach" rác (csdl2 sẽ bị đổi tên thành DanhSach_CBCS thiếu cột)
                                        cmd.CommandText = "CREATE TABLE __pmtd_khoitao (x); DROP TABLE __pmtd_khoitao;";
                                        cmd.CommandTimeout = 15;
                                        cmd.ExecuteNonQuery();
                                    }
                                }
                            }
                            else if (file.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase))
                            {
                                using (var wb = new ClosedXML.Excel.XLWorkbook())
                                {
                                    wb.AddWorksheet("Sheet1");
                                    wb.SaveAs(duongDan);
                                }
                            }
                        }
                        catch (Exception exFile)
                        {
                            Debug.WriteLine($"Lỗi tạo file [{file}]: {exFile.Message}");
                        }
                    }
                });
                await Progress_StepAsync(15);
                // 5. CẬP NHẬT LẠI ĐƯỜNG DẪN HỆ THỐNG
                string[] fileNames = { "csdl1.db", "csdl2.db", "csdl3.db", "csdl4.db", "csdlex.xlsx" };
                for (int i = 0; i < propNames.Length; i++)
                {
                    try
                    {
                        var prop = typeof(Module_DanduongGPS).GetProperty(propNames[i]);
                        if (prop != null && prop.CanWrite)
                        {
                            string fullPath = Path.Combine(Module_DanduongGPS.ThuMucCoSoDuLieu, fileNames[i]);
                            prop.SetValue(null, fullPath);
                        }
                    }
                    catch { }
                }
                await Progress_StepAsync(10);
                // 6. RESET CONTROL FORM
                foreach (Control ctrl in this.Controls)
                {
                    try
                    {
                        if (ctrl is System.Windows.Forms.ComboBox cb) cb.SelectedIndex = -1;
                        else if (ctrl is System.Windows.Forms.TextBox tb) tb.Clear();
                        else if (ctrl is System.Windows.Forms.CheckBox ck) ck.Checked = false;
                    }
                    catch { }
                }
                // 7. HOÀN TẤT & ĐÓNG GIAO DIỆN CHỜ
                await Progress_EndAsync();
                ThongBao("Phần mềm đã được làm mới thành công!");
                Module_ThongBao.ThanhCong($"Đã làm mới trang chủ!");
                await Task.Delay(200);
                try { Module_ThongBao.CapNhatThongTin(); } catch { }
            }
            catch (Exception ex)
            {
                Module_ThongBao.Loi("Lỗi khi làm mới phần mềm:\n" + ex.Message);
            }
            finally
            {
                if (!IsDisposed && !Disposing)
                {
                    Progress_End();   // luôn đóng thanh tiến trình, kể cả khi lỗi
                    kryptonButton_Refresh.Values.Text = textBanDau;
                    kryptonButton_Refresh.Values.Image = anhBanDau;
                    kryptonButton_Refresh.Enabled = true;
                    Module_TrangThaiHeThong.CapNhatStatusCSDL(statusStrip1, toolStripStatusLabel1);
                }
            }
        }
        private async Task TaoBangCheDoXetThiDuaNamNeuChuaCoAsync(SqliteConnection conn, SqliteTransaction tran)
        {
            // BƯỚC 1: Kiểm tra xem bảng đã tồn tại trong SQLite master chưa
            string sqlCheck = $"SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name='{Module_CheDoDoiTuong.CBCS_CheDoXetNam}';";
            using (var cmdCheck = new SqliteCommand(sqlCheck, conn, tran))
            {
                var result = await cmdCheck.ExecuteScalarAsync();
                long count = (result != null && result != DBNull.Value) ? Convert.ToInt64(result) : 0;
                // Nếu bảng ĐÃ TỒN TẠI -> Thoát ngay lập tức, không thực hiện lệnh tạo bảng nữa
                if (count > 0)
                {
                    return;
                }
            }
            // BƯỚC 2: Nếu BẢNG CHƯA TỒN TẠI -> Mới chạy lệnh tạo bảng
            string sqlCreate = $@"
        CREATE TABLE IF NOT EXISTS ""{Module_CheDoDoiTuong.CBCS_CheDoXetNam}"" (
            ""ID"" INTEGER NOT NULL,
            ""ChoPhepCheDoXetThiDuaNam"" TEXT,
            PRIMARY KEY(""ID"")
        );";
            using (var cmdCreate = new SqliteCommand(sqlCreate, conn, tran))
            {
                await cmdCreate.ExecuteNonQueryAsync();
            }
        }
        private async Task LoadThongTinCheDoXetThiDuaNamAsync()
        {
            string csdlPath = _csdl2Path;
            try
            {
                // Đọc trên luồng nền (Microsoft.Data.Sqlite: OpenAsync/ExecuteScalarAsync chạy đồng bộ trên luồng gọi).
                // null = bảng chưa có hoặc chưa có dữ liệu => "Tháng" như trước.
                string? daLuu = await Task.Run(() =>
                {
                    using var conn = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(csdlPath));
                    conn.Open();
                    // 1. Kiểm tra xem bảng CheDo_XetThiDuaNam_CBCS đã tồn tại hay chưa
                    string sqlCheckTable = $"SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name='{Module_CheDoDoiTuong.CBCS_CheDoXetNam}';";
                    using (var cmdCheck = new SqliteCommand(sqlCheckTable, conn))
                    {
                        var result = cmdCheck.ExecuteScalar();
                        long count = (result != null && result != DBNull.Value) ? Convert.ToInt64(result) : 0;
                        if (count <= 0) return null;
                    }
                    // 2. BẢNG ĐÃ TỒN TẠI -> ĐỌC DỮ LIỆU
                    string sqlRead = $"SELECT ChoPhepCheDoXetThiDuaNam FROM {Module_CheDoDoiTuong.CBCS_CheDoXetNam} WHERE ID = 1;";
                    using var cmdRead = new SqliteCommand(sqlRead, conn);
                    var giaTri = cmdRead.ExecuteScalar();
                    return (giaTri != null && giaTri != DBNull.Value && !string.IsNullOrWhiteSpace(giaTri.ToString())) ? giaTri.ToString() : null;
                });
                if (IsDisposed || Disposing || comboBox1_CheDoXetThiDua.IsDisposed) return;
                // Có giá trị đã lưu thì nạp; bảng chưa có / chưa có dòng dữ liệu -> mặc định "Tháng"
                comboBox1_CheDoXetThiDua.Text = daLuu ?? "Tháng";
            }
            catch (Exception ex)
            {
                Module_ThongBao.Loi("Lỗi khi tải thông tin chế độ xét thi đua:\n" + ex.Message);
            }
        }
        private bool KiemTraVaToMauDuongDan(Label lbl)
        {
            if (string.IsNullOrWhiteSpace(lbl.Text) || lbl.Text == "Chọn đường dẫn lưu")
            {
                lbl.ForeColor = Color.Red; // tô màu đỏ nếu chưa chọn
                return false;
            }
            lbl.ForeColor = Color.FromArgb(85, 107, 47); // xanh rêu nếu đã chọn
            return true;
        }
        // Nút "Xuất phiếu" tạo bằng code (không sửa Designer), nằm bên trái nút "Xuất trình họp". Chỉ dùng cho chế độ CBCS.
        private Krypton.Toolkit.KryptonButton kryptonButton_XuatPhieu = null!;

        private void TaoNutXuatPhieu()
        {
            kryptonButton_XuatPhieu = new Krypton.Toolkit.KryptonButton
            {
                Name = "kryptonButton_XuatPhieu",
                Anchor = kryptonButton_XuatTrinhKy.Anchor,
                Margin = kryptonButton_XuatTrinhKy.Margin,
                Size = kryptonButton_XuatTrinhKy.Size,
                TabIndex = 0
            };
            kryptonButton_XuatPhieu.StateCommon.Border.Rounding = 4F;
            kryptonButton_XuatPhieu.Values.Text = "Xuất phiếu";
            kryptonButton_XuatPhieu.Click += kryptonButton_XuatPhieu_Click;

            var t = tableLayoutPanel12;
            t.SuspendLayout();
            t.ColumnCount = 4;
            t.ColumnStyles.Clear();
            for (int i = 0; i < 4; i++) t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            // Dời nút ngoài cùng bên phải trước để không trùng ô
            t.SetColumn(kryptonButton1_XuatTepPdf, 3);
            t.SetColumn(kryptonButton_XuatTatCa, 2);
            t.SetColumn(kryptonButton_XuatTrinhKy, 1);
            t.Controls.Add(kryptonButton_XuatPhieu, 0, 0);
            kryptonButton_XuatTrinhKy.TabIndex = 1;
            kryptonButton_XuatTatCa.TabIndex = 2;
            kryptonButton1_XuatTepPdf.TabIndex = 3;
            t.ResumeLayout(false);
        }

        // ===================== HÀNG "XEM TỆP": xem trước khi in, không tạo tệp =====================
        // Tạo bằng code (không sửa Designer), nằm TRÊN hàng nút Xuất phiếu / Xuất trình họp / Xuất tất cả.
        private Label label_XemTep = null!;
        private ComboBox comboBox_XemTep = null!;
        private Krypton.Toolkit.KryptonButton kryptonButton_XemTep = null!;
        private const string XemTep_GoiY = "— Chọn tệp để xem trước khi in —";
        private const string XemTep_BaoCaoTongHop = "Báo cáo tổng hợp";
        private const string XemTep_KhongXet = "Không xét";
        private const string XemTep_TatCa = "Tất cả tài liệu";
        private const string XemTep_TrinhKy = "Danh sách trình ký";   // sheet DE XUAT, dựng như nút "Xuất trình ký" (bản riêng trong KhoXemTruocKhiIn)   // xem mọi tài liệu trong ô nối tiếp nhau, khỏi chọn từng tệp
        private void TaoHangXemTep()
        {
            label_XemTep = new Label
            {
                Name = "label_XemTep",
                Text = "Xem tệp minh họa",
                AutoSize = true,
                Anchor = AnchorStyles.Left,
                Margin = new Padding(0, 0, 10, 0)
            };
            comboBox_XemTep = new ComboBox
            {
                Name = "comboBox_XemTep",
                DropDownStyle = ComboBoxStyle.DropDownList,
                Anchor = AnchorStyles.Left | AnchorStyles.Right,
                Margin = new Padding(0, 3, 0, 3),
                IntegralHeight = false,
                MaxDropDownItems = 12
            };
            NapMucXemTep();
            // Ô được vẽ bo tròn (OComboWebF4): danh sách sổ xuống là cửa sổ riêng, sự kiện DropDown gốc không chạy => nạp mục qua NapKhiCanDung
            OComboWebF4.NapKhiCanDung(comboBox_XemTep, () => { NapMucXemTep(); KhoXemTruocKhiIn.DungSan(false); KhoXemTruocKhiIn.DungSan(true); });   // mục theo chế độ xét Năm/Tháng
            kryptonButton_XemTep = new Krypton.Toolkit.KryptonButton
            {
                Name = "kryptonButton_XemTep",
                Anchor = kryptonButton1_XuatTepPdf.Anchor,
                Margin = new Padding(0),
                Size = kryptonButton1_XuatTepPdf.Size,
                TabIndex = 1
            };
            kryptonButton_XemTep.StateCommon.Border.Rounding = 4F;
            kryptonButton_XemTep.Values.Text = "Xem";
            kryptonButton_XemTep.Click += kryptonButton_XemTep_Click;
            // Nút tạo bằng mã bị co giãn DPI thêm một lần => luôn giữ cao bằng nút "Xuất tệp (*.pdf)" ngay bên dưới
            void CaoBangNutDuoi(object? s, EventArgs e)
            {
                if (kryptonButton_XemTep.Height != kryptonButton1_XuatTepPdf.Height) kryptonButton_XemTep.Height = kryptonButton1_XuatTepPdf.Height;
            }
            kryptonButton_XemTep.SizeChanged += CaoBangNutDuoi;
            kryptonButton1_XuatTepPdf.SizeChanged += CaoBangNutDuoi;
            // Biểu tượng máy in + kính lúp (xanh dương), vẽ lại đúng cỡ mỗi khi nút đổi chiều cao
            kryptonButton_XemTep.Values.Image = Module_BieuTuongNut.VeBieuTuong("XemIn", 18, Color.FromArgb(37, 99, 235));
            Module_BieuTuongNut.TuCoGianBieuTuong(kryptonButton_XemTep);
            // [Xem tệp | ô chọn] chiếm 3 cột, nút "Xem" ở cột 4: thẳng hàng với nút "Xuất tệp (*.pdf)" bên dưới
            var oChon = new TableLayoutPanel { Dock = DockStyle.Fill, Margin = new Padding(0, 0, 8, 0), ColumnCount = 2, RowCount = 1 };
            oChon.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            oChon.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            oChon.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            oChon.Controls.Add(label_XemTep, 0, 0);
            oChon.Controls.Add(comboBox_XemTep, 1, 0);
            var hang = new TableLayoutPanel
            {
                Name = "tableLayoutPanel_XemTep",
                Dock = DockStyle.Fill,
                Margin = new Padding(0),
                ColumnCount = 4,
                RowCount = 1
            };
            for (int i = 0; i < 4; i++) hang.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            hang.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            hang.Controls.Add(oChon, 0, 0);
            hang.SetColumnSpan(oChon, 3);
            hang.Controls.Add(kryptonButton_XemTep, 3, 0);
            // Thẻ "Lệnh": 3 hàng -> 4 hàng [đường dẫn] [Xem tệp] [nút xuất] [nút tiện ích]
            var t = tableLayoutPanel6;
            t.SuspendLayout();
            t.RowCount = 4;
            t.RowStyles.Clear();
            for (int i = 0; i < 4; i++) t.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            t.SetRow(tableLayoutPanel7, 3);   // dời hàng dưới cùng trước để không trùng ô
            t.SetRow(tableLayoutPanel12, 2);
            t.Controls.Add(hang, 0, 1);
            t.ResumeLayout(false);
        }
        private void NapMucXemTep()
        {
            // CSDL lưu "Loại 1..4" ở cả 2 chế độ (Năm chỉ đổi tên hiển thị) => KHTNV = Loại 4, Không xét = Không PL.
            // Loại 4/KHTNV và Không PL/Không xét chỉ hiện khi danh sách có người thuộc nhóm đó.
            var cheDo = Module_CheDoDoiTuong.Hien;
            var tong = _anhQuanSo is { } a && a.CheDo == cheDo ? a.Tong : null;
            bool coLoai4 = tong is { Loai4: > 0 }, coKhongPL = tong is { KhongPL: > 0 };
            List<string> muc;
            if (Module_HeThong.IsCheDoXetThiDuaNam())
            {
                muc = new List<string> { XemTep_GoiY, XemTep_TatCa, XemTep_TrinhKy, Module_HeThong.PL_CSTD, Module_HeThong.PL_CSTT, Module_HeThong.PL_HTNV };
                if (coLoai4) muc.Add(Module_HeThong.PL_KHTNV);
                if (coKhongPL) muc.Add(XemTep_KhongXet);
                muc.Add(XemTep_BaoCaoTongHop);   // sheet BAOCAOTONGHOP_NAM (TenSheetBaoCaoTongHop theo chế độ)
            }
            else
            {
                muc = new List<string> { XemTep_GoiY, XemTep_TatCa, XemTep_TrinhKy, Module_HeThong.Loai_1, Module_HeThong.Loai_2, Module_HeThong.Loai_3 };
                if (coLoai4) muc.Add(Module_HeThong.Loai_4);
                if (coKhongPL) muc.Add(Module_HeThong.PL_KHONG_PL);
                muc.Add(XemTep_BaoCaoTongHop);
            }
            if (comboBox_XemTep.Items.Cast<string>().SequenceEqual(muc)) { if (comboBox_XemTep.SelectedIndex < 0) comboBox_XemTep.SelectedIndex = 0; return; }
            comboBox_XemTep.BeginUpdate();
            comboBox_XemTep.Items.Clear();
            comboBox_XemTep.Items.AddRange(muc.ToArray());
            comboBox_XemTep.SelectedIndex = 0;
            comboBox_XemTep.EndUpdate();
        }
        /// <summary>
        /// Nút "Xem": dựng tệp đang chọn trong RAM (y như khi xuất) rồi mở trình xem in NGAY TRONG khung chính (đè lên Trang chủ).
        /// Không ghi tệp nào xuống đĩa. Trình xem có nút Thoát để quay lại Trang chủ.
        /// </summary>
        private async void kryptonButton_XemTep_Click(object? sender, EventArgs e)
        {
            string muc = comboBox_XemTep.SelectedItem as string ?? "";
            if (muc.Length == 0 || muc == XemTep_GoiY)
            {
                Module_ThongBao.DangXuLy("Hãy chọn tệp cần xem trong ô \"Xem tệp minh họa\".");
                if (!OComboWebF4.MoDanhSachCua(comboBox_XemTep)) comboBox_XemTep.Focus();   // danh sách bo tròn, không bung danh sách vuông gốc
                return;
            }
            // "Tất cả tài liệu" = mọi mục còn lại của ô chọn, đúng thứ tự trong ô
            var dsMuc = muc == XemTep_TatCa
                ? comboBox_XemTep.Items.Cast<string>().Where(x => x != XemTep_GoiY && x != XemTep_TatCa).ToList()
                : new List<string> { muc };
            // Chế độ năm hiển thị CSTĐ/CSTT/HTNV/KHTNV/Không xét nhưng sheet trong tệp vẫn là LOAI_1..4/KHONG_PL
            static string TenSheetXemTep(string m) => m switch
            {
                XemTep_TrinhKy => "DE XUAT",
                XemTep_BaoCaoTongHop => Module_XuatPhanLoai.TenSheetBaoCaoTongHop(),
                Module_HeThong.PL_CSTD => Module_XuatPhanLoai.GetTenSheet(Module_HeThong.Loai_1),
                Module_HeThong.PL_CSTT => Module_XuatPhanLoai.GetTenSheet(Module_HeThong.Loai_2),
                Module_HeThong.PL_HTNV => Module_XuatPhanLoai.GetTenSheet(Module_HeThong.Loai_3),
                Module_HeThong.PL_KHTNV => Module_XuatPhanLoai.GetTenSheet(Module_HeThong.Loai_4),
                _ => Module_XuatPhanLoai.GetTenSheet(m)   // Loại 1..4; "Không PL"/"Không xét" => KHONG_PL
            };
            // Bản xem đã DỰNG SẴN ở nền (KhoXemTruocKhiIn) => mở ngay; chưa xong thì chờ phần còn lại.
            // Trình ký là bản dựng riêng (sheet DE XUAT); các loại + báo cáo tổng hợp chung một bản. Cần bản nào thì lấy bản đó, chạy song song.
            bool canTrinhKy = dsMuc.Contains(XemTep_TrinhKy), canTatCa = dsMuc.Any(x => x != XemTep_TrinhKy);
            var viecTK = canTrinhKy ? KhoXemTruocKhiIn.Lay(true, nguoiDungCho: true) : null;
            var viecTC = canTatCa ? KhoXemTruocKhiIn.Lay(false, nguoiDungCho: true) : null;
            var viec = Task.WhenAll(new[] { viecTK, viecTC }.Where(v => v != null).Select(v => v!));
            Form_Loading? frmLoad = null;
            try
            {
                if (!viec.IsCompleted)
                {
                    comboBox_XemTep.Enabled = false;
                    kryptonButton_XemTep.Enabled = false;
                    this.Enabled = false;
                    frmLoad = new Form_Loading($"Đang dựng bản xem trước \"{muc}\", vui lòng đợi...");
                    frmLoad.Show(this);
                }
                try { await viec; } catch { /* xét lỗi từng bản ngay dưới */ }
                frmLoad?.Close();
                this.Enabled = true;
                var kqTC = viecTC != null ? await viecTC : null;   // lỗi bản chính => ném ra, báo như trước
                KhoXemTruocKhiIn.KetQua? kqTK = null;
                if (viecTK != null)
                {
                    if (!viecTK.IsFaulted || dsMuc.Count == 1) kqTK = await viecTK;   // xem riêng trình ký: lỗi thì báo
                    else Module_NhatKyNhaPhatTrien.GhiDongNen("error", "Lỗi dựng bản xem Danh sách trình ký (bỏ qua trong Tất cả)\n" + viecTK.Exception);
                }
                if (kqTC?.ThongBao != null) { Module_ThongBao.DangXuLy(kqTC.ThongBao); return; }
                // Trình ký không có dữ liệu: xem riêng thì báo lý do; trong "Tất cả" thì bỏ qua, vẫn xem các tài liệu còn lại
                if (kqTK?.ThongBao != null && dsMuc.Count == 1) { Module_ThongBao.DangXuLy(kqTK.ThongBao); return; }
                var bo = new BoTrangIn();
                foreach (var m in dsMuc)
                {
                    var nguon = m == XemTep_TrinhKy ? (kqTK?.ThongBao == null ? kqTK : null) : kqTC;
                    if (nguon != null && nguon.TheoSheet.TryGetValue(TenSheetXemTep(m), out var moHinh)) bo.Them(m, moHinh);
                }
                if (bo.DanhSach.Count == 0)
                {
                    Module_ThongBao.DangXuLy(kqTK?.ThongBao ?? $"Không có dữ liệu \"{muc}\" để xem.");
                    return;
                }
                MoTrinhXemTrongKhungChinh(new Form7_7_CongCu_XemTruocKhiIn(bo, muc), muc);
            }
            catch (Exception ex)
            {
                Module_NhatKy.GhiNhatKy(Module_TaiKhoan.TenTaiKhoan_RAM, "Lỗi xem trước khi in", $"{muc}: {ex.Message}");
                Module_NhatKyNhaPhatTrien.GhiDongNen("error", "Lỗi xem trước khi in (" + muc + ")\n" + ex);
                Module_ThongBao.Loi("Lỗi khi dựng bản xem trước:\n" + ex.Message);
            }
            finally
            {
                frmLoad?.Dispose();
                this.Enabled = true;
                comboBox_XemTep.Enabled = kryptonButton_XemTep.Enabled = kryptonButton_XuatTatCa.Enabled;
            }
        }
        /// <summary>
        /// Dựng sẵn bản xem ở nền sau khi Trang chủ có dữ liệu (trễ 0,8 s, gộp nhiều lần gọi): người dùng bấm "Xem" là mở ngay.
        /// Dữ liệu không đổi thì kho đã có sẵn, không dựng lại.
        /// </summary>
        private System.Windows.Forms.Timer? _henDungSan;
        private void HenDungSanXemTruoc()
        {
            if (IsDisposed) return;
            if (_henDungSan == null)
            {
                _henDungSan = new System.Windows.Forms.Timer { Interval = 800 };
                _henDungSan.Tick += (_, _) =>
                {
                    _henDungSan!.Stop();
                    if (IsDisposed || !kryptonButton_XemTep.Enabled) return;
                    KhoXemTruocKhiIn.DungSan(trinhKy: false);
                    KhoXemTruocKhiIn.DungSan(trinhKy: true);    // mục "Danh sách trình ký" (dựng song song, khóa riêng)
                };
                Disposed += (_, _) => _henDungSan?.Dispose();
            }
            _henDungSan.Stop();
            _henDungSan.Start();
        }
        /// <summary>Đặt trình xem in đè lên Trang chủ trong vùng trang của khung chính; Thoát thì quay lại Trang chủ.</summary>
        private void MoTrinhXemTrongKhungChinh(Form7_7_CongCu_XemTruocKhiIn xem, string muc)
        {
            var khung = Application.OpenForms.OfType<Form1_5_HeThong_KhungChinh>().FirstOrDefault(f => !f.IsDisposed);
            if (khung == null)
            {
                // Không có khung chính (chạy riêng Trang chủ): mở thành cửa sổ
                using (xem) xem.ShowDialog(this);
                return;
            }
            khung.DongTrinhXemIn();   // chỉ một trình xem tại một thời điểm
            xem.TopLevel = false;
            xem.FormBorderStyle = FormBorderStyle.None;
            xem.Dock = DockStyle.Fill;
            xem.FormClosed += (_, _) =>
            {
                if (IsDisposed || khung.IsDisposed) return;
                khung.CapNhatTieuDe($"PHẦN MỀM THI ĐUA NĂM {Module_HeThong.LayNamHeThong()}");
                if (Visible) kryptonButton_XemTep.Focus();
            };
            khung.HienTrangPhu(xem);
            khung.CapNhatTieuDe("Xem file trước khi xuất tệp và in - " + muc);
            xem.ChonKhungXem();
        }

        // Xuất theo chế độ xét Tháng / Năm đã lưu ở Trang chủ, lưu thẳng vào thư mục người dùng đã chọn.
        private async void kryptonButton_XuatPhieu_Click(object? sender, EventArgs e)
        {
            if (LaTanBinh()) return;
            string textBanDau = kryptonButton_XuatPhieu.Values.Text;
            Image? anhBanDau = kryptonButton_XuatPhieu.Values.Image;
            Form_Loading frmLoad = new Form_Loading("Đang tạo phiếu biểu quyết, vui lòng đợi...");
            try
            {
                kryptonButton_XuatPhieu.Enabled = false;
                kryptonButton_XuatPhieu.Values.Text = "Đang xử lý...";
                kryptonButton_XuatPhieu.Values.Image = null;
                await Task.Delay(100);
                string duongDanLuu = label11.Text?.Trim() ?? "";
                if (duongDanLuu.Length == 0 || duongDanLuu.Equals("Chọn đường dẫn lưu", StringComparison.OrdinalIgnoreCase))
                {
                    label11.ForeColor = Color.Red;
                    Module_ThongBao.DangXuLy("Bạn chưa chọn thư mục lưu!");
                    return;
                }
                if (!Directory.Exists(duongDanLuu))
                {
                    label11.ForeColor = Color.Red;
                    Module_ThongBao.Loi("Đường dẫn lưu trong cài đặt không hợp lệ!");
                    return;
                }
                bool cheDoNam = Module_HeThong.IsCheDoXetThiDuaNam();
                string[] donVi = Module_DonVi.LayDanhSachDonViUuTienArray().Where(x => !string.IsNullOrWhiteSpace(x)).ToArray();
                this.Enabled = false;
                frmLoad.Show(this);
                var kq = await Task.Run(() => Module_XuatPhieu.Xuat(duongDanLuu, cheDoNam, donVi));
                frmLoad.Close();
                this.Enabled = true;
                Module_XuatPhanLoai.LastFilePath = Module_XuatPhanLoai.LinkDanTep = kq.FilePath;
                Module_NhatKy.GhiNhatKy(Module_TaiKhoan.TenTaiKhoan_RAM, "Xuất phiếu biểu quyết thành công!",
                    $"Tệp: {Path.GetFileName(kq.FilePath)}\r\n" + string.Join("\r\n", kq.CacPhieu.Select(p => $"{p.TenPhieu}: {p.SoNguoi}")));
                if (Check_MoThuMuc.Checked) Module_XuatPhanLoai.MoThuMucVaChonTep(kq.FilePath);
                Module_ThongBao.ThanhCong($"Đã xuất \"{Path.GetFileName(kq.FilePath)}\".");
                if (kq.LuuY.Count > 0)
                    MessageBox.Show(this, "Đã xuất phiếu. Lưu ý:\n\n- " + string.Join("\n- ", kq.LuuY),
                        "Xuất phiếu", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                frmLoad.Close();
                this.Enabled = true;
                Module_NhatKy.GhiNhatKy(Module_TaiKhoan.TenTaiKhoan_RAM, "Lỗi xuất phiếu biểu quyết", ex.Message);
                Module_ThongBao.Loi("Lỗi khi xuất phiếu:\n" + ex.Message);
                MessageBox.Show(this, ex.Message, "Xuất phiếu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                frmLoad.Dispose();
                this.Enabled = true;
                this.Focus();
                kryptonButton_XuatPhieu.Values.Text = textBanDau;
                kryptonButton_XuatPhieu.Values.Image = anhBanDau;
                kryptonButton_XuatPhieu.Enabled = true;
            }
        }

        private async void kryptonButton_XuatTrinhKy_Click(object? sender, EventArgs e)
        {
            string textBanDau = kryptonButton_XuatTrinhKy.Values.Text;
            Image? anhBanDau = kryptonButton_XuatTrinhKy.Values.Image;
            // THÊM: Gọi Form_Loading
            Form_Loading frmLoad = new Form_Loading("Đang tạo danh sách trình ký, vui lòng đợi...");
            try
            {
                kryptonButton_XuatTrinhKy.Enabled = false;
                kryptonButton_XuatTrinhKy.Values.Text = "Đang xử lý...";
                kryptonButton_XuatTrinhKy.Values.Image = null;
                kryptonButton_XuatTrinhKy.Update();   // vẽ ngay chữ "Đang xử lý..." (thay cho chờ cứng 100 ms)
                // BẮT ĐẦU CODE GỐC (Kiểm tra điều kiện trên luồng chính)
                string? duongDanLuu = label11.Text?.Trim();
                if (string.IsNullOrWhiteSpace(duongDanLuu) || duongDanLuu.Equals("Chọn đường dẫn lưu", StringComparison.OrdinalIgnoreCase))
                {
                    label11.ForeColor = Color.Red;
                    Module_ThongBao.DangXuLy("Chưa chọn đường dẫn xuất tệp!");
                    return;
                }
                if (duongDanLuu.Contains(": "))
                {
                    int pos = duongDanLuu.IndexOf(": ");
                    duongDanLuu = duongDanLuu.Substring(pos + 2).Trim();
                }
                if (string.IsNullOrWhiteSpace(duongDanLuu))
                {
                    label11.ForeColor = Color.Red;
                    Module_ThongBao.DangXuLy("Chưa chọn thư mục lưu!");
                    return;
                }
                if (!Directory.Exists(duongDanLuu))
                {
                    label11.ForeColor = Color.DarkOrange;
                    try
                    {
                        Directory.CreateDirectory(duongDanLuu);
                    }
                    catch
                    {
                        label11.ForeColor = Color.Red;
                        Module_ThongBao.Loi("Không thể tạo thư mục lưu!");
                        return;
                    }
                }
                label11.ForeColor = Color.DarkGreen;
                bool laTanBinh = false;
                try
                {
                    string phienBan = Module_TaiKhoan.LayPhienBanPhanMem();
                    if (!string.IsNullOrWhiteSpace(phienBan))
                    {
                        laTanBinh = phienBan.LaCheDoTanBinh();
                    }
                }
                catch
                {
                    laTanBinh = false;
                }
                bool xoaXinYKien = false;
                bool daXuat = true;
                if (laTanBinh)
                {
                    xoaXinYKien = MessageBox.Show(
                        "Bạn có muốn xóa nội dung cột \"Xin ý kiến\" trước khi xuất không?",
                        "Xác nhận",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question
                    ) == DialogResult.Yes;
                }
                // THÊM: Hiện loading và đẩy code xử lý nặng xuống Task.Run
                this.Enabled = false;
                frmLoad.Show(this);
                await Task.Run(() =>
                {
                    if (laTanBinh)
                    {
                        Module_XuatPhanLoai.XuatTrinhKyTanBinh(duongDanLuu, xoaXinYKien);
                    }
                    else
                    {
                        daXuat = Module_XuatPhanLoai.XuatTrinhKyCBCS(duongDanLuu);
                    }
                });
                if (!daXuat) return;   // lý do đã báo trong lúc xuất, không ghi nhật ký "thành công"
                // Chạy tiếp phần code gốc sau khi xuất xong
                Module_NhatKy.GhiNhatKy(
                    taiKhoan: Module_TaiKhoan.TenTaiKhoan_RAM,
                    hanhDong: laTanBinh
                        ? $"Xuất danh sách trình ký {Module_TaiKhoan.TenTB_Hoa} thành công!"
                        : "Xuất danh sách trình ký CBCS thành công!",
                    ghiChu: $"Thời gian: {SessionInfo.ThoiGianDangNhap:dd-MM-yyyy HH:mm:ss}"
                );
                // KẾT THÚC CODE GỐC
            }
            catch (Exception ex)
            {
                label11.ForeColor = Color.Red;
                Module_NhatKy.GhiNhatKy(Module_TaiKhoan.TenTaiKhoan_RAM, "Lỗi xuất danh sách trình ký", ex.Message);
                Module_ThongBao.Loi("Lỗi khi xuất trình ký:\n" + ex.Message);
            }
            finally
            {
                // THÊM: Tắt loading
                frmLoad.Close();
                this.Enabled = true;
                this.Focus();
                kryptonButton_XuatTrinhKy.Values.Text = textBanDau;
                kryptonButton_XuatTrinhKy.Values.Image = anhBanDau;
                kryptonButton_XuatTrinhKy.Enabled = true;
            }
        }
        private async void kryptonButton_XuatTatCa_Click(object? sender, EventArgs e)
        {
            string textBanDau = kryptonButton_XuatTatCa.Values.Text;
            Image? anhBanDau = kryptonButton_XuatTatCa.Values.Image;
            Form_Loading frmLoad = new Form_Loading("Đang xuất toàn bộ dữ liệu Excel...");
            try
            {
                kryptonButton_XuatTatCa.Enabled = false;
                kryptonButton_XuatTatCa.Values.Text = "Đang xử lý...";
                kryptonButton_XuatTatCa.Values.Image = null;
                kryptonButton_XuatTatCa.Update();   // vẽ ngay chữ "Đang xử lý..." (thay cho chờ cứng 100 ms)
                if (string.IsNullOrWhiteSpace(label11.Text) || label11.Text == "Chọn đường dẫn lưu")
                {
                    Module_ThongBao.DangXuLy("Bạn chưa chọn thư mục lưu!");
                    return;
                }
                string duongDanGoc = (label11.Text == "Chọn đường dẫn lưu") ? "" : label11.Text;
                if (string.IsNullOrWhiteSpace(duongDanGoc) || !Directory.Exists(duongDanGoc))
                {
                    Module_ThongBao.Loi("Đường dẫn lưu trong cài đặt không hợp lệ!");
                    return;
                }
                Module_XuatPhanLoai.LinkDanTep = "";   // tránh xem nhầm tệp cũ nếu xuất lỗi
                this.Enabled = false;
                frmLoad.Show(this);
                await Task.Run(() =>
                {
                    bool laXetNam = Module_HeThong.IsCheDoXetThiDuaNam();
                    string thangHT = Module_XuatPhanLoai.LayThangHeThong();
                    string tenThuMuc = laXetNam
                        ? $"DANH SÁCH PHÂN LOẠI THI ĐUA NĂM {DateTime.Now:yyyy}"
                        : $"DANH SÁCH PHÂN LOẠI THI ĐUA THÁNG {thangHT} NĂM {DateTime.Now:yyyy}";
                    string fullThuMuc = Path.Combine(duongDanGoc, tenThuMuc);
                    Directory.CreateDirectory(fullThuMuc);
                    Module_HeThong.GanIconThuMuc(fullThuMuc);
                    int sttFile = Directory.GetFiles(fullThuMuc, "*.xlsx").Length + 1;
                    string fileName = $"{sttFile}. DANH SÁCH TẤT CẢ PHÂN LOẠI - {DateTime.Now:yyyyMMdd-HHmmss}.xlsx";
                    string fileXuat = Path.Combine(fullThuMuc, fileName);
                    // Danh sách + Báo cáo tổng hợp: 1 lần mở mẫu, 1 lần lưu. Lỗi đã báo trong lúc xuất => không mở thư mục, không ghi "thành công".
                    if (!Module_XuatPhanLoai.XuatTatCaVaTongHop(fileXuat)) return;
                    try
                    {
                        string csdlPath = _csdl2Path;
                        bool moThuMuc = false;
                        using (var conn = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(csdlPath)))
                        {
                            conn.Open();
                            using var cmd = new SqliteCommand("SELECT Chex_MoiThuMucXuat FROM ThongTin WHERE ID = 1", conn);
                            object? result = cmd.ExecuteScalar();
                            if (result != null && result != DBNull.Value)
                            {
                                string giaiMa = Module_BaoMatAES.GiaiMa(result.ToString()).ToUpper();
                                moThuMuc = giaiMa == "TRUE";
                            }
                        }
                        if (moThuMuc && File.Exists(fileXuat))
                        {
                            this.Invoke(new Action(() => Module_XuatPhanLoai.MoThuMucVaChonTep(fileXuat)));
                        }
                    }
                    catch (Exception ex)
                    {
                        this.Invoke(new Action(() => Module_ThongBao.Loi("Lỗi khi kiểm tra thư mục mở tự động:\n" + ex.Message)));
                    }
                    Module_NhatKy.GhiNhatKy(
                        taiKhoan: Module_TaiKhoan.TenTaiKhoan_RAM,
                        hanhDong: "Xuất danh sách tất cả phân loại thành công!",
                        ghiChu: $"Thời gian: {SessionInfo.ThoiGianDangNhap:dd-MM-yyyy HH:mm:ss}"
                    );
                });
            }
            catch (Exception ex)
            {
                Module_NhatKy.GhiNhatKy(Module_TaiKhoan.TenTaiKhoan_RAM, "Lỗi xuất danh sách tất cả phân loại", ex.Message);
                Module_ThongBao.Loi("Lỗi xuất dữ liệu tất cả phân loại:\n" + ex.Message);
            }
            finally
            {
                frmLoad.Close();
                this.Enabled = true;
                this.Focus();
                kryptonButton_XuatTatCa.Values.Text = textBanDau;
                kryptonButton_XuatTatCa.Values.Image = anhBanDau;
                kryptonButton_XuatTatCa.Enabled = true;
            }
        }
        private void label11_Click(object? sender, EventArgs e)
        {
            try
            {
                // 1. Lấy đường dẫn từ chính label11
                string? duongDan = label11.Text?.Trim();
                // 2. Kiểm tra lỏng: chưa cấu hình hoặc đang là placeholder
                if (string.IsNullOrWhiteSpace(duongDan) || duongDan == "Chọn đường dẫn lưu")
                {
                    KiemTraVaToMauDuongDan(label11);
                    MessageBox.Show("Bạn chưa cấu hình thư mục lưu tệp xuất!", "Lưu ý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                // 3. Kiểm tra thư mục có thực sự tồn tại trên máy không
                if (!Directory.Exists(duongDan))
                {
                    MessageBox.Show("Thư mục này không tồn tại hoặc đã bị xóa/di chuyển ra khỏi máy tính!",
                                    "Không tìm thấy thư mục", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                // 4. Kiểm tra xem đã có cửa sổ Explorer mở sẵn thư mục này chưa (tiết kiệm RAM)
                if (KichHoatCuaSoExplorerDaMo(duongDan))
                {
                    Module_ThongBao.ThanhCong("Đã kích hoạt cửa sổ có sẵn (tiết kiệm RAM)!");
                    return;
                }
                // 5. Không có cửa sổ nào đang mở -> mở mới bằng tiến trình chuẩn của Windows
                Process.Start(new ProcessStartInfo()
                {
                    FileName = duongDan,
                    UseShellExecute = true,
                    Verb = "open"
                });
                Module_ThongBao.ThanhCong("Mở thư mục thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể mở thư mục. Lỗi hệ điều hành:\n" + ex.Message, Module_HeThong.TieuDe_Loi, MessageBoxButtons.OK, MessageBoxIcon.Error);
                Module_ThongBao.Loi("Mở thư mục thất bại!");
            }
        }
        /// <summary>
        /// Dò trong các cửa sổ Explorer đang mở dưới nền (RAM),
        /// nếu có cửa sổ nào đang trỏ đúng thư mục -> kích hoạt nó lên.
        /// Trả về true nếu tìm thấy và đã kích hoạt thành công.
        /// </summary>
        private bool KichHoatCuaSoExplorerDaMo(string duongDanCanMo)
        {
            try
            {
                Type? shellAppType = Type.GetTypeFromProgID("Shell.Application");
                if (shellAppType == null) return false;
                dynamic shellApp = Activator.CreateInstance(shellAppType)!;
                dynamic cacCuaSo = shellApp.Windows();
                string targetPath = duongDanCanMo.TrimEnd('\\');
                foreach (dynamic cuaSo in cacCuaSo)
                {
                    try
                    {
                        string ten = cuaSo.Name; // "Windows Explorer" / "File Explorer"
                        if (ten != "Windows Explorer" && ten != "File Explorer")
                            continue; // bỏ qua cửa sổ trình duyệt (IE/Edge cũ dùng chung COM này)
                        string url = cuaSo.LocationURL;
                        if (string.IsNullOrEmpty(url)) continue;
                        string localPath = new Uri(url).LocalPath.TrimEnd('\\');
                        if (string.Equals(localPath, targetPath, StringComparison.OrdinalIgnoreCase))
                        {
                            IntPtr hWnd = new IntPtr((long)cuaSo.HWND);
                            if (IsIconic(hWnd))
                                ShowWindow(hWnd, SW_RESTORE); // nếu đang thu nhỏ -> phục hồi
                            SetForegroundWindow(hWnd); // đưa lên trên cùng
                            return true;
                        }
                    }
                    catch
                    {
                        // Bỏ qua từng cửa sổ lỗi (không cho 1 cửa sổ hỏng làm sập cả vòng lặp)
                        continue;
                    }
                }
            }
            catch
            {
                // Nếu COM Shell.Application lỗi (hiếm) -> coi như không tìm thấy,
                // để logic bên dưới tự mở mới, không văng lỗi ra ngoài UI
            }
            return false;
        }
        //  HẾT PHẦN THÊM MỚI 
        private void kryptonButton_MoThuMuc_Click(object? sender, EventArgs e)
        {
            try
            {
                string? basePath = label11.Text?.Trim();
                if (string.IsNullOrWhiteSpace(basePath) || basePath == "Chọn đường dẫn lưu")
                {
                    KiemTraVaToMauDuongDan(label11);
                    MessageBox.Show("Bạn chưa cấu hình thư mục lưu tệp xuất!", "Lưu ý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                //ƯU TIÊN 1: MỞ + CHỌN ĐÚNG TỆP VỪA XUẤT GẦN NHẤT ==
                // Nếu người dùng vừa bấm "Xuất tất cả" hoặc "Xuất phiếu" trước đó,
                // Module_XuatPhanLoai.LinkDanTep đã lưu sẵn đường dẫn tệp chính xác.
                string tepGanNhat = Module_XuatPhanLoai.LinkDanTep;
                if (!string.IsNullOrWhiteSpace(tepGanNhat) && File.Exists(tepGanNhat))
                {
                    string? thuMucChuaTep = Path.GetDirectoryName(tepGanNhat);
                    // Vẫn kiểm tra tiết kiệm RAM: nếu thư mục chứa tệp đó đã mở sẵn -> chỉ kích hoạt
                    if (KichHoatCuaSoExplorerDaMo(thuMucChuaTep!))
                    {
                        Module_ThongBao.ThanhCong("Đã kích hoạt cửa sổ có sẵn (tiết kiệm RAM)!");
                        return;
                    }
                    // Chưa mở -> mở mới và tự động chọn (bôi đen) đúng tệp vừa xuất
                    Module_XuatPhanLoai.MoThuMucVaChonTep(tepGanNhat);
                    Module_ThongBao.ThanhCong("Mở thư mục thành công!");
                    return;
                }
                //ƯU TIÊN 2: DỰ ĐOÁN THƯ MỤC (Nếu chưa từng xuất trong phiên này) ==
                bool laXetNam = Module_HeThong.IsCheDoXetThiDuaNam();
                string thangHT = Module_XuatPhanLoai.LayThangHeThong();
                string folderName = laXetNam
                    ? $"DANH SÁCH PHÂN LOẠI THI ĐUA NĂM {DateTime.Now:yyyy}"
                    : $"DANH SÁCH PHÂN LOẠI THI ĐUA THÁNG {thangHT} NĂM {DateTime.Now:yyyy}";
                string fullPath = Path.Combine(basePath, folderName);
                string thuMucCanMo;
                if (Directory.Exists(fullPath))
                    thuMucCanMo = fullPath;
                else if (Directory.Exists(basePath))
                    thuMucCanMo = basePath;
                else
                {
                    MessageBox.Show("Thư mục này không tồn tại hoặc đã bị xóa/di chuyển ra khỏi máy tính!",
                                    "Không tìm thấy thư mục", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                // Kiểm tra tiết kiệm RAM trước khi tạo tiến trình mới
                if (KichHoatCuaSoExplorerDaMo(thuMucCanMo))
                {
                    Module_ThongBao.ThanhCong("Đã kích hoạt cửa sổ có sẵn (tiết kiệm RAM)!");
                    return;
                }
                Process.Start(new ProcessStartInfo()
                {
                    FileName = thuMucCanMo,
                    UseShellExecute = true,
                    Verb = "open"
                });
                Module_ThongBao.ThanhCong("Mở thư mục thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể mở thư mục. Lỗi hệ điều hành:\n" + ex.Message, Module_HeThong.TieuDe_Loi, MessageBoxButtons.OK, MessageBoxIcon.Error);
                Module_ThongBao.Loi("Mở thư mục thất bại!");
            }
        }
        private string GiaiMaAnToan(string? raw)
        {
            if (string.IsNullOrWhiteSpace(raw))
                return string.Empty;
            try
            {
                string giaiMa = Module_BaoMatAES.GiaiMa(raw);
                // 🔥 Fail-safe: nếu giải mã lỗi trả về rỗng → fallback về raw
                return string.IsNullOrWhiteSpace(giaiMa) ? raw.Trim() : giaiMa;
            }
            catch
            {
                // 🔥 Không bao giờ để crash UI
                return raw.Trim();
            }
        }
        private void AnIDGrid(DataGridView dgv)
        {
            foreach (DataGridViewColumn col in dgv.Columns)
                if (string.Equals(col.Name, "ID", StringComparison.OrdinalIgnoreCase))
                    col.Visible = false;
        }
        private void kryptonButton_ChonDuongDanLuu_Click(object? sender, EventArgs e)
        {
            try
            {
                string csdl2Path = _csdl2Path;
                if (string.IsNullOrWhiteSpace(csdl2Path) || !File.Exists(csdl2Path))
                {
                    Module_ThongBao.DangXuLy("CSDL phụ không tồn tại.");
                    return;
                }
                string duongDanCu = Module_XuatPhanLoai.GetLinkLuuDuongDanTepXuat(true);
                using var fbd = new FolderBrowserDialog
                {
                    Description = "Chọn thư mục để lưu file Excel",
                    ShowNewFolderButton = true,
                    SelectedPath = !string.IsNullOrWhiteSpace(duongDanCu) && Directory.Exists(duongDanCu)
                        ? duongDanCu
                        : Environment.GetFolderPath(Environment.SpecialFolder.Desktop)
                };
                if (fbd.ShowDialog() != DialogResult.OK)
                    return;
                string duongDanMoi = fbd.SelectedPath;
                if (!Directory.Exists(duongDanMoi))
                {
                    Module_ThongBao.DangXuLy("Thư mục không hợp lệ.");
                    return;
                }
                // KHÔNG GÁN ICON Ở ĐÂY để giữ nguyên thư mục gốc của người dùng
                using var conn = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(csdl2Path));
                conn.Open();
                using var tran = conn.BeginTransaction();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.Transaction = tran;
                    cmd.CommandText =
                        @"INSERT INTO ThongTin (ID, ChonDuongDanXuatTep)
                  VALUES (1, @path)
                  ON CONFLICT(ID)
                  DO UPDATE SET ChonDuongDanXuatTep = excluded.ChonDuongDanXuatTep;";
                    cmd.Parameters.AddWithValue("@path", Module_BaoMatAES.MaHoa(duongDanMoi));
                    cmd.ExecuteNonQuery();
                }
                tran.Commit();
                // Update UI
                label11.Text = duongDanMoi;
                label11.ForeColor = Color.FromArgb(85, 107, 47);
                Module_NhatKy.GhiNhatKy(Module_TaiKhoan.TenTaiKhoan_RAM, "Đổi thư mục lưu tệp xuất", $"Thư mục: {duongDanMoi}");
                Module_ThongBao.ThanhCong("Đã lưu thư mục thành công.");
            }
            catch (Exception ex)
            {
                Module_ThongBao.DangXuLy("Lỗi: " + ex.Message);
            }
        }
        private void KiemTraDuLieuDanhSachVaKhoaNut(bool coDuLieu)
        {
            kryptonButton_XuatPhieu.Enabled = coDuLieu;
            kryptonButton_XuatTrinhKy.Enabled = coDuLieu;
            kryptonButton_XuatTatCa.Enabled = coDuLieu;
            comboBox_XemTep.Enabled = coDuLieu;
            kryptonButton_XemTep.Enabled = coDuLieu;
            if (coDuLieu) HenDungSanXemTruoc();
            Color mau = coDuLieu ? Color.Black : Color.Gray;
            kryptonButton_XuatPhieu.StateCommon.Content.ShortText.Color1 = mau;
            kryptonButton_XuatTrinhKy.StateCommon.Content.ShortText.Color1 = mau;
            kryptonButton_XuatTatCa.StateCommon.Content.ShortText.Color1 = mau;
            if (!coDuLieu)
                ThongBao("Chưa có dữ liệu danh sách. Các tính năng xuất tệp bị vô hiệu hóa.");
        }
        private void kryptonButton1_XuatTepPdf_Click(object? sender, EventArgs e)
        {
            if (_textGocNutXuatPdf == null)
            {
                _textGocNutXuatPdf = kryptonButton1_XuatTepPdf.Values.Text;
                _anhGocNutXuatPdf = kryptonButton1_XuatTepPdf.Values.Image;
            }
            kryptonButton1_XuatTepPdf.Enabled = false;
            kryptonButton1_XuatTepPdf.Values.Text = "Đang mở...";
            try
            {
                // Chỉ tạo mới nếu chưa có hoặc đã bị Dispose trước đó
                if (_form48 == null || _form48.IsDisposed)
                {
                    _form48 = new Form7_4_CongCu_XuatTepPdf();
                    _form48.ShowInTaskbar = false;
                    _form48.StartPosition = FormStartPosition.CenterParent;
                }
                // 🌟 BÍ QUYẾT Ở ĐÂY: Ép Form 48 làm mới toàn bộ trước khi hiện lên
                _form48.ReloadGiaoDienVaDuLieu();
                _form48.ShowDialog(this); // vẫn modal, vẫn phải chờ đóng
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Đã xảy ra lỗi khi mở form xuất PDF: {ex.Message}",
                    Module_HeThong.TieuDe_Loi, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                kryptonButton1_XuatTepPdf.Values.Text = _textGocNutXuatPdf;
                kryptonButton1_XuatTepPdf.Values.Image = _anhGocNutXuatPdf;
                kryptonButton1_XuatTepPdf.Enabled = true;
            }
        }
        // Query gốc: SELECT T.*, B.ChonLoaiBaoCao, B.ChonTuan, H.Thang ... (kéo cả cột TomTatGhiChu có thể rất lớn
        // và 2 LEFT JOIN mà hàm không hề đọc). Chỉ lấy đúng cột được dùng.
        // Đồng thời bỏ _dictChiHuyD (chỉ ghi, không bao giờ đọc) và cột ChucVu giải mã vô ích.
        /// <summary>Kết quả đọc nền của <see cref="LoadDuLieuCauHinhTongHopAsync"/> (đã giải mã, đã kiểm tra thư mục).</summary>
        private sealed record CauHinhTongHop(List<ComboItem> ChiHuyItems, string ChiHuyD, string LoaiDeNghi, string Chex,
            string Ngay, string Thang, string Nam, string DiaDiem, string DuongDanLuu, bool CoThuMucLuu);
        private async Task LoadDuLieuCauHinhTongHopAsync()
        {
            if (string.IsNullOrWhiteSpace(_csdl2Path) || !File.Exists(_csdl2Path)) return;
            bool laTanBinh = LaTanBinh();
            string tableChiHuy = Module_CheDoDoiTuong.BangChiHuyD;   // ChiHuyD / _TanBinh / _HocVien
            // SQLite + giải mã AES + Directory.Exists (ổ mạng/USB đã rút có thể treo vài giây) chạy trên luồng nền.
            // Lỗi đọc vẫn ném ra cho ThucHienReloadAsync như trước.
            var dl = await Task.Run(() => DocCauHinhTongHop(tableChiHuy));
            if (dl == null || IsDisposed || Disposing) return;
            var chiHuyItems = dl.ChiHuyItems;
            comboBox_ChiHuyD.BeginUpdate();
            try
            {
                comboBox_ChiHuyD.DataSource = chiHuyItems;
                comboBox_ChiHuyD.DisplayMember = "Text";
                comboBox_ChiHuyD.ValueMember = "ID";
                string savedChiHuy = dl.ChiHuyD.Trim();
                var match = chiHuyItems.FirstOrDefault(x => string.Equals(x.Text, savedChiHuy, StringComparison.OrdinalIgnoreCase));
                if (match != null) comboBox_ChiHuyD.SelectedValue = match.ID;
                else if (chiHuyItems.Count > 0) comboBox_ChiHuyD.SelectedIndex = 0;
            }
            finally
            {
                comboBox_ChiHuyD.EndUpdate();   // gốc: không EndUpdate nếu có exception giữa chừng
            }
            com_DeNghi.Text = dl.LoaiDeNghi;
            string chex = dl.Chex.ToUpper();
            Check_MoThuMuc.Checked = (chex == "TRUE");
            Check_MoThuMuc.ForeColor = Check_MoThuMuc.Checked ? Color.Green : Color.Red;
            if (!checkBox1_TuDongChonNgayThang.Checked)
            {
                comboBox_Ngay.Text = dl.Ngay;
                comboBox_Thang.Text = dl.Thang;
                comboBox_Nam.Text = dl.Nam;
            }
            string diaDiemDaLuu = dl.DiaDiem.Trim();
            if (!string.IsNullOrWhiteSpace(diaDiemDaLuu))
            {
                if (!comboBox_DiaDiem.Items.Contains(diaDiemDaLuu)) comboBox_DiaDiem.Items.Add(diaDiemDaLuu);
                comboBox_DiaDiem.Text = diaDiemDaLuu;
            }
            if (dl.CoThuMucLuu)
            {
                label11.Text = dl.DuongDanLuu;
                label11.ForeColor = Color.DarkGreen;
            }
            else
            {
                label11.Text = "Chưa chọn đường dẫn xuất tệp";
                label11.ForeColor = Color.Gray;
            }
        }
        /// <summary>Chạy trên luồng nền (không chạm control). null = ThongTin chưa có dòng ID = 1 (giữ nguyên giao diện như trước).</summary>
        private CauHinhTongHop? DocCauHinhTongHop(string tableChiHuy)
        {
            var chiHuyItems = new List<ComboItem>();
            using var conn = TaoKetNoiCSDL2(true);
            conn.Open();
            // 1. Đọc Chỉ Huy
            using (var cmdCH = new SqliteCommand($"SELECT ID, HoVaTen FROM [{tableChiHuy}] WHERE HoVaTen IS NOT NULL ORDER BY ID ASC", conn))
            using (var rdCH = cmdCH.ExecuteReader())
            {
                while (rdCH.Read())
                {
                    int id = rdCH.GetInt32(0);
                    string hoTen = SafeDecrypt(rdCH["HoVaTen"]);
                    if (string.IsNullOrWhiteSpace(hoTen)) continue;
                    chiHuyItems.Add(new ComboItem { ID = id, Text = hoTen.Trim() });
                }
            }
            // 2. Chỉ các cột thật sự dùng
            const string sqlThongTin = @"
        SELECT ChiHuyD, LoaiDeNghi, Chex_MoiThuMucXuat,
               Ngay, Thang, Nam, DiaDiem, ChonDuongDanXuatTep
        FROM ThongTin
        WHERE ID = 1 LIMIT 1";
            using var cmdTT = new SqliteCommand(sqlThongTin, conn);
            using var rdTT = cmdTT.ExecuteReader();
            if (!rdTT.Read()) return null;
            string duongDanLuu = SafeDecrypt(rdTT["ChonDuongDanXuatTep"]);
            bool coThuMuc = !string.IsNullOrWhiteSpace(duongDanLuu) && Directory.Exists(duongDanLuu);
            return new CauHinhTongHop(chiHuyItems,
                SafeDecrypt(rdTT["ChiHuyD"]), SafeDecrypt(rdTT["LoaiDeNghi"]), SafeDecrypt(rdTT["Chex_MoiThuMucXuat"]),
                SafeDecrypt(rdTT["Ngay"]), SafeDecrypt(rdTT["Thang"]), SafeDecrypt(rdTT["Nam"]),
                SafeDecrypt(rdTT["DiaDiem"]), duongDanLuu, coThuMuc);
        }
        private async void kryptonButton1_TomTatThanhTich_Click(object sender, EventArgs e)
        {
            // 1. LƯU TRẠNG THÁI GỐC CỦA NÚT
            if (_textGocNutTomTatThanhTich == null) _textGocNutTomTatThanhTich = kryptonButton1_TomTatThanhTich.Text;
            // 2. KIỂM TRA FORM56 ĐÃ ĐƯỢC MỞ CHƯA
            Form? frm = Application.OpenForms[Form5_4_BaNhat_TomTatThanhTich.TenFormTapThe];
            if (frm != null)
            {
                // Form đã mở → kích hoạt lại
                if (frm.WindowState == FormWindowState.Minimized) frm.WindowState = FormWindowState.Normal;
                frm.Activate();
                frm.Focus();
                return;
            }
            // 3. KHÓA NÚT + ĐỔI TÊN TẠM THỜI
            kryptonButton1_TomTatThanhTich.Enabled = false;
            kryptonButton1_TomTatThanhTich.Text = "Đang mở...";
            try
            {
                // 4. THÔNG BÁO TRẠNG THÁI NGAY LẬP TỨC
                ThongBao("Đang mở trang báo cáo tóm tắt kết quả thi đua tập thể " + "phong trào Vì ANTQ...");
                toolStripStatusLabel1?.Owner?.Invalidate();
                toolStripStatusLabel1?.Owner?.Update();
                // 5. TẠO FORM56
                using var newForm = new Form5_4_BaNhat_TomTatThanhTich(Form5_4_BaNhat_TomTatThanhTich.KieuTomTat.TapThe) { ShowInTaskbar = false, StartPosition = FormStartPosition.CenterScreen };
                // 6. MỞ MODAL
                newForm.ShowDialog(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Đã xảy ra lỗi khi mở trang tóm tắt thành tích:\n\n" + ex.Message, Module_HeThong.TieuDe_Loi, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // 7. LUÔN KHÔI PHỤC NÚT
                if (!IsDisposed && !Disposing && kryptonButton1_TomTatThanhTich != null && !kryptonButton1_TomTatThanhTich.IsDisposed)
                {
                    kryptonButton1_TomTatThanhTich.Text = _textGocNutTomTatThanhTich ?? "Thành tích";
                    kryptonButton1_TomTatThanhTich.Enabled = true;
                }
                // 8. CẬP NHẬT LẠI STATUS CSDL
                Module_TrangThaiHeThong.CapNhatStatusCSDL(statusStrip1, toolStripStatusLabel1);
            }
        }
        // ===== Giảm chớp / vẽ lại: bật DoubleBuffered cho toàn bộ container (không đụng TabControl/Krypton) =====
        private static void BatDoubleBufferDeQuy(Control goc)
        {
            foreach (Control c in goc.Controls)
            {
                if (c is TableLayoutPanel || c is GroupBox || c is Panel || c is SplitContainer || c is TabPage)
                    Module_HeThong.BatDoubleBuffer(c);   // SplitContainer.Controls gồm cả 2 SplitterPanel (là Panel) nên đệ quy phủ hết
                BatDoubleBufferDeQuy(c);
            }
        }
        /// <summary>
        /// Gọi từ Module_GiaoDien_1_5_HeThong_KhungChinh khi form còn ẩn (trước đăng nhập): dựng sẵn phần giao diện không phụ thuộc dữ liệu.
        /// Không đọc CSDL, không hiện hộp thoại.
        /// </summary>
        public void NapTruocGiaoDien()
        {
            if (IsDisposed) return;
            try { KhoiTaoPieChart(); }   // đã có guard "if (piePanel != null) return;"
            catch (Exception ex) { Debug.WriteLine("[Form1_6_HeThong_TrangChu.NapTruoc] " + ex.Message); }
        }
        private volatile bool _canReloadLai = false;
        public async Task ReloadDuLieuAsync()
        {
            if (!await _reloadLock.WaitAsync(0))
            {
                _canReloadLai = true;   // đang bận -> chạy lại sau khi xong
                return;
            }
            try
            {
                do
                {
                    _canReloadLai = false;
                    await ThucHienReloadAsync();
                }
                while (_canReloadLai && !IsDisposed && !Disposing);
                _chuKyDuLieu = Module_ChuKyCSDL.Lay();   // chụp SAU khi nạp xong (bản thân lần nạp có thể ghi CSDL)
            }
            finally
            {
                _reloadLock.Release();
            }
        }
        private string? _chuKyDuLieu;
        /// <summary>Quá thời gian này thì vẫn làm mới khi quay lại Trang chủ (phòng trường hợp thay đổi không đổi thuộc tính tệp).</summary>
        private const int TuoiDuLieuToiDaPhut = 10;
        /// <summary>
        /// Form1_5_HeThong_KhungChinh hỏi khi người dùng bấm Trang chủ: chỉ nạp lại khi dữ liệu đã đổi kể từ lần nạp trước (hoặc đã quá cũ).
        /// Trước đây cứ quá 5 giây là nạp lại toàn bộ -> mỗi lần quay về Trang chủ đều thấy trang "load lại từ đầu".
        /// </summary>
        public bool CanNapLaiKhiQuayLai()
        {
            if (ThoiDiemReloadCuoiUtc == DateTime.MinValue || _chuKyDuLieu == null) return true;
            if ((DateTime.UtcNow - ThoiDiemReloadCuoiUtc).TotalMinutes >= TuoiDuLieuToiDaPhut) return true;
            return !string.Equals(_chuKyDuLieu, Module_ChuKyCSDL.Lay(), StringComparison.Ordinal);
        }
        private async Task ThucHienReloadAsync()
        {
            if (IsDisposed || Disposing) return;
            _laTanBinhCached = null;   // làm mới cache phiên bản đúng 1 lần mỗi lần reload
            this.SuspendLayout();
            toolStripProgressBar1.Visible = true;
            Check_MoThuMuc.CheckedChanged -= Check_MoThuMuc_CheckedChanged;
            checkBox1_TuDongChonNgayThang.CheckedChanged -= checkBox1_TuDongChonNgayThang_CheckedChanged;
            com_DeNghi.SelectedIndexChanged -= Com_DeNghi_SelectedIndexChanged;
            comboBox1_ChonLoaiBaoCao.SelectedIndexChanged -= comboBox1_ChonLoaiBaoCao_SelectedIndexChanged;
            comboBox1_CheDoXetThiDua.SelectedIndexChanged -= comboBox1_CheDoXetThiDua_SelectedIndexChanged;
            try
            {
                bool laTanBinh = LaTanBinh();
                using (Module_DoHieuNang.Khoang("Form1_6_HeThong_TrangChu Reload: thông báo phần mềm")) await CapNhatThongBaoPhanMemAsync();   // trước: mở SQLite đồng bộ trên UI thread
                if (IsDisposed || Disposing) return;
                // 1. CHẾ ĐỘ THÁNG/NĂM (CBCS)
                if (!laTanBinh)
                {
                    using (Module_DoHieuNang.Khoang("Form1_6_HeThong_TrangChu Reload: thông tin chế độ xét năm")) await LoadThongTinCheDoXetThiDuaNamAsync();
                    if (IsDisposed || Disposing) return;
                    using (Module_DoHieuNang.Doan("Form1_6_HeThong_TrangChu Reload: LayCheDoXetThiDuaNam (đồng bộ)")) Module_HeThong.LayCheDoXetThiDuaNam(lamMoiTuCSDL: true);
                }
                // 2. DANH SÁCH ĐỀ NGHỊ + CẤU HÌNH + TỶ LỆ
                using (Module_DoHieuNang.Doan("Form1_6_HeThong_TrangChu Reload: LoadComboBoxDeNghi")) LoadComboBoxDeNghi();
                using (Module_DoHieuNang.Khoang("Form1_6_HeThong_TrangChu Reload: cấu hình tổng hợp")) await LoadDuLieuCauHinhTongHopAsync();
                if (IsDisposed || Disposing) return;
                using (Module_DoHieuNang.Doan("Form1_6_HeThong_TrangChu Reload: SetDeNghiVaTinhTyLe")) SetDeNghiVaTinhTyLe();
                // 3. BẢNG 1 + BẢNG 2
                bool coDuLieu = await Task.Run(KiemTraCoDuLieuDanhSach);   // trước: chạy đồng bộ trên UI thread
                if (IsDisposed || Disposing) return;
                if (coDuLieu)
                {
                    using (Module_DoHieuNang.Khoang("Form1_6_HeThong_TrangChu Reload: Bảng 1 (tổng)")) await Bang1_Async();
                    if (IsDisposed || Disposing) return;
                    _allowLoadBang2 = true;
                    await Task.Yield();
                    using (Module_DoHieuNang.Khoang("Form1_6_HeThong_TrangChu Reload: Bảng 2 (tổng)")) await Bang2_Async();
                }
                else
                {
                    CongBoBang2Rong();   // (v4) không có quân số => báo cáo Excel ghi 0
                    VeBieuDoTuBang2(null);
                    LamTrongLuoi(kryptonDataGridView1);
                    LamTrongLuoi(kryptonDataGridView2);
                }
                if (IsDisposed || Disposing) return;
                // 4. CÁC TÁC VỤ CÒN LẠI
                using (Module_DoHieuNang.Doan("Form1_6_HeThong_TrangChu Reload: NapLinkLuuDuongDanTepXuat")) Module_XuatPhanLoai.NapLinkLuuDuongDanTepXuat();
                KiemTraDuLieuDanhSachVaKhoaNut(coDuLieu);
                CauHoiGiaoDien_PhienBan(laTanBinh);
                using (Module_DoHieuNang.Khoang("Form1_6_HeThong_TrangChu Reload: địa điểm")) await LoadDiaDiemAsync();
                using (Module_DoHieuNang.Khoang("Form1_6_HeThong_TrangChu Reload: thông tin")) await LoadThongTinAsync();
                if (IsDisposed || Disposing) return;
                // 5. HIỆN/ẨN CONTROL CHẾ ĐỘ THI ĐUA
                if (comboBox1_CheDoXetThiDua != null)
                    comboBox1_CheDoXetThiDua.Visible = !laTanBinh;
                if (label1_CheDoXetThiDuaTanBinh != null)
                    label1_CheDoXetThiDuaTanBinh.Visible = !laTanBinh;
                using (Module_DoHieuNang.Doan("Form1_6_HeThong_TrangChu Reload: CapNhatStatusCSDL")) Module_TrangThaiHeThong.CapNhatStatusCSDL(statusStrip1, toolStripStatusLabel1);
            }
            catch (Exception ex)
            {
                Debug.WriteLine("ReloadDuLieu lỗi: " + ex.Message);
            }
            finally
            {
                ThoiDiemReloadCuoiUtc = DateTime.UtcNow;
                if (!IsDisposed)
                {
                    Check_MoThuMuc.CheckedChanged -= Check_MoThuMuc_CheckedChanged;
                    Check_MoThuMuc.CheckedChanged += Check_MoThuMuc_CheckedChanged;
                    checkBox1_TuDongChonNgayThang.CheckedChanged -= checkBox1_TuDongChonNgayThang_CheckedChanged;
                    checkBox1_TuDongChonNgayThang.CheckedChanged += checkBox1_TuDongChonNgayThang_CheckedChanged;
                    com_DeNghi.SelectedIndexChanged -= Com_DeNghi_SelectedIndexChanged;
                    com_DeNghi.SelectedIndexChanged += Com_DeNghi_SelectedIndexChanged;
                    comboBox1_ChonLoaiBaoCao.SelectedIndexChanged -= comboBox1_ChonLoaiBaoCao_SelectedIndexChanged;
                    comboBox1_ChonLoaiBaoCao.SelectedIndexChanged += comboBox1_ChonLoaiBaoCao_SelectedIndexChanged;
                    comboBox1_CheDoXetThiDua.SelectedIndexChanged -= comboBox1_CheDoXetThiDua_SelectedIndexChanged;
                    comboBox1_CheDoXetThiDua.SelectedIndexChanged += comboBox1_CheDoXetThiDua_SelectedIndexChanged;
                    toolStripProgressBar1.Visible = false;
                    using (Module_DoHieuNang.Doan("Form1_6_HeThong_TrangChu Reload: ResumeLayout (dàn trang)")) this.ResumeLayout(true);
                }
            }
        }
        // CBCS + chế độ "Năm" -> dùng bảng QuyDinhTyLe_XetThiDuaNam_CBCS
        private bool LaCheDoNamCBCS()
        {
            return !LaTanBinh() &&
                   string.Equals(comboBox1_CheDoXetThiDua.Text?.Trim(), "Năm", StringComparison.OrdinalIgnoreCase);
        }
        // Trả về { CSTĐ, CSTT, HTNV } tương ứng { phanTramLoai1, 2, 3 }; null nếu không đọc được
        private int[]? DocTyLeXetThiDuaNam()
        {
            try
            {
                using var conn = TaoKetNoiCSDL2(readOnly: true);
                conn.Open();
                using var cmd = new SqliteCommand(
                    $"SELECT TyLe_CSTD, TyLe_CSTT, TyLe_HTNV FROM {Module_CheDoDoiTuong.CBCS_QuyDinhTyLeXetNam} ORDER BY ID LIMIT 1;", conn);
                using var rd = cmd.ExecuteReader();
                if (!rd.Read()) return null;
                // SafeDecrypt: nếu cột đang mã hóa AES thì giải mã, nếu là chữ thường thì giữ nguyên
                return new[]
                {
            ParseTyLe(SafeDecrypt(rd.GetValue(0))),
            ParseTyLe(SafeDecrypt(rd.GetValue(1))),
            ParseTyLe(SafeDecrypt(rd.GetValue(2)))
        };
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[DocTyLeXetThiDuaNam] " + ex.Message);
                return null;
            }
        }
        private static int ParseTyLe(string? s)
        {
            if (string.IsNullOrWhiteSpace(s)) return 0;
            s = s.Replace("%", "").Trim();
            if (double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out double d) ||
                double.TryParse(s, NumberStyles.Float, CultureInfo.CurrentCulture, out d))
                return (int)Math.Round(d);
            return 0;
        }
        private void LoadQuyDinhTheoDeNghi()
        {
            string? selectedText = com_DeNghi.SelectedItem?.ToString()?.Trim();
            string? key = selectedText switch
            {
                Module_HeThong.Loai_1 or Module_HeThong.XLDV_DVQT => "Loai1_TapThe",
                Module_HeThong.Loai_2 or Module_HeThong.XLDV_DVTT => "Loai2_TapThe",
                Module_HeThong.Loai_3 or Module_HeThong.XLDV_HTNV => "Loai3_TapThe",
                Module_HeThong.Loai_4 or Module_HeThong.XLDV_KHTNV => "Loai4_TapThe",
                "Không phân loại" or Module_HeThong.PL_KHONG_PL => "KhongPL_TapThe",
                _ => null
            };
            int[] values;
            if (key != null && LaCheDoNamCBCS() && key != "Loai4_TapThe" && key != "KhongPL_TapThe")
            {
                // CHẾ ĐỘ NĂM: lấy từ bảng QuyDinhTyLe_XetThiDuaNam_CBCS
                var tyLeNam = DocTyLeXetThiDuaNam();
                if (tyLeNam == null)
                {
                    ThongBao("Không đọc được bảng QuyDinhTyLe_XetThiDuaNam_CBCS. Tỷ lệ Năm đang để 0.");
                    tyLeNam = new[] { 0, 0, 0 };
                }
                values = tyLeNam;
            }
            else
            {
                // CHẾ ĐỘ THÁNG (hoặc KHTNV / Không PL): giữ nguyên cách cũ
                values = key != null ? Module_QuyDinhTyLe.GetLoaiTapThe(key) : new[] { 0, 0, 0 };
            }
            phanTramLoai1 = values.ElementAtOrDefault(0);
            phanTramLoai2 = values.ElementAtOrDefault(1);
            phanTramLoai3 = values.ElementAtOrDefault(2);
            CapNhatChiTieuSoLuong(Module_CheDoDoiTuong.Hien);
            CapNhatLabelPhanTram();
        }
        /// <summary>Đọc lại cách tính chỉ tiêu (bộ đệm của Module_ChiTieuSoLuong); đổi thì vẽ lại Bảng 1 (bật/tắt tô màu từng đơn vị).</summary>
        private void CapNhatChiTieuSoLuong(CheDoDoiTuong cheDo)
        {
            var moi = Module_ChiTieuSoLuong.Doc(cheDo);
            if (moi == _chiTieuSoLuong) return;
            _chiTieuSoLuong = moi;
            CapNhatLabelPhanTram();
            kryptonDataGridView1?.Invalidate();
        }
        private async void comboBox1_CheDoXetThiDua_SelectedIndexChanged(object? sender, EventArgs e)
        {
            try
            {
                string val = comboBox1_CheDoXetThiDua.Text?.Trim() ?? "";
                bool laNamTruoc = Module_HeThong.IsCheDoXetThiDuaNam();
                Module_HeThong.LuuCheDoXetThiDuaNam(val);
                if (laNamTruoc != Module_HeThong.IsCheDoXetThiDuaNam())   // chỉ ghi khi thật sự đổi (nạp combo lúc mở form cũng kích hoạt sự kiện này)
                    Module_NhatKy.GhiNhatKy(Module_TaiKhoan.TenTaiKhoan_RAM, "Đổi chế độ xét thi đua", $"Chế độ: {val}");
                LoadComboBoxDeNghi();           // Đổi danh sách đề nghị theo Tháng/Năm
                if (comboBox_XemTep != null) NapMucXemTep();   // ô Xem tệp minh họa: mục theo Tháng/Năm
                LoadQuyDinhTheoDeNghi();        // Nạp lại tỷ lệ theo bảng tương ứng
                AnhXaGiaoDienThiDua();          // Ánh xạ lại tiêu đề cột, giao diện[cite: 4]
                kryptonDataGridView1.Invalidate();
                _allowLoadBang2 = true;
                if (KiemTraCoDuLieuDanhSach())
                {
                    await Bang2_Async();
                }
                else
                {
                    LamTrongLuoi(kryptonDataGridView2);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[CheDoXetThiDua_Changed] " + ex.Message);
            }
        }
        private void kryptonButton_KiemTraTLvaQS_Click(object? sender, EventArgs e)
        {
            if (_dangMoKiemTraTyLe) return;
            _dangMoKiemTraTyLe = true;
            kryptonButton_KiemTraTLvaQS.Enabled = false;
            try
            {
                if (_textGocNutKiemTra == null)
                {
                    _textGocNutKiemTra = kryptonButton_KiemTraTLvaQS.Values.Text;
                    _anhGocNutKiemTra = kryptonButton_KiemTraTLvaQS.Values.Image;
                }
                kryptonButton_KiemTraTLvaQS.Values.Text = "Đang xử lý...";
                // 📌 Lấy giá trị chế độ xét thi đua hiện tại từ ComboBox
                string? cheDoHienTai = comboBox1_CheDoXetThiDua?.Text?.Trim();
                if (string.IsNullOrWhiteSpace(cheDoHienTai))
                {
                    cheDoHienTai = "Tháng";
                }
                if (form11 == null || form11.IsDisposed)
                {
                    // Truyền giá trị qua Constructor khi tạo mới
                    form11 = new Form2_7_PhanLoai_KiemTraTyLe(cheDoHienTai)
                    {
                        Owner = this,
                        ShowInTaskbar = false
                    };
                    form11.FormClosed += (s, ev) =>
                    {
                        if (!this.IsDisposed && this.IsHandleCreated)
                        {
                            kryptonButton_KiemTraTLvaQS.Values.Text = _textGocNutKiemTra;
                            kryptonButton_KiemTraTLvaQS.Values.Image = _anhGocNutKiemTra;
                            kryptonButton_KiemTraTLvaQS.Enabled = true;
                            _dangMoKiemTraTyLe = false;
                        }
                    };
                }
                else
                {
                    // 📌 Nếu Form2_7_PhanLoai_KiemTraTyLe đã mở sẵn, gọi phương thức hoặc gán Property để cập nhật lại dữ liệu/biến
                    form11.CapNhatCheDoXet(cheDoHienTai);
                    // Hoặc nếu dùng Property: form11.CheDoXetTruyenVao = cheDoHienTai;
                }
                if (!form11.Visible) form11.Show();
                form11.Activate();
                Module_ThongBao.ThanhCong("Gọi trang kiểm tra tỷ lệ %");
            }
            catch (Exception ex)
            {
                _dangMoKiemTraTyLe = false;
                kryptonButton_KiemTraTLvaQS.Enabled = true;
                if (!this.IsDisposed && this.IsHandleCreated)
                {
                    kryptonButton_KiemTraTLvaQS.Values.Text = _textGocNutKiemTra;
                    kryptonButton_KiemTraTLvaQS.Values.Image = _anhGocNutKiemTra;
                }
                MessageBox.Show($"Không thể mở trang kiểm tra tỷ lệ.\n\nChi tiết: {ex.Message}",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        //  Form1_6_HeThong_TrangChu - CÁC HÀM ĐÃ TỐI ƯU (giữ nguyên luồng logic gốc)
        //  Thay các hàm cùng tên trong class; thêm field/hàm MỚI ở phần BỔ SUNG.
        //  Hàm không có trong file này giữ nguyên.
        // BỔ SUNG 1: FIELD MỚI
        private bool? _laTanBinhCached;                 // cache phiên bản (làm mới mỗi lần reload)
        private DataTable? _dtBang1;                    // bảng đang bind vào kryptonDataGridView1
        private int _b1DonVi = -1, _b1TongQS = -1, _b1L1 = -1, _b1L2 = -1, _b1L3 = -1, _b1L4 = -1, _b1Kpl = -1;
        private bool _canReloadKhiHienThi = false;      // DB đổi lúc Form1_6_HeThong_TrangChu đang ẩn -> reload khi hiện lại
        // BỔ SUNG 2: THÊM 1 DÒNG VÀO CONSTRUCTOR (cạnh "Shown += Form1_6_HeThong_TrangChu_Shown;")
        //     this.VisibleChanged += Form1_6_HeThong_TrangChu_VisibleChanged;
        // BỔ SUNG 3: HÀM MỚI
        // Cache kết quả "có phải Tân binh" (trước đây gọi LayPhienBanPhanMem() ~6 lần mỗi reload)
        private bool LaTanBinh()
        {
            if (_laTanBinhCached.HasValue) return _laTanBinhCached.Value;
            bool v = Module_TaiKhoan.LayPhienBanPhanMem().LaCheDoTanBinh();
            _laTanBinhCached = v;
            return v;
        }
        private void XayDungOrdinalBang1(DataTable dt)
        {
            _dtBang1 = dt;
            _b1DonVi = dt.Columns.IndexOf("DonVi");
            _b1TongQS = dt.Columns.IndexOf("TongQS");
            _b1L1 = dt.Columns.IndexOf("Loai_1");
            _b1L2 = dt.Columns.IndexOf("Loai_2");
            _b1L3 = dt.Columns.IndexOf("Loai_3");
            _b1L4 = dt.Columns.IndexOf("Loai_4");
            _b1Kpl = dt.Columns.IndexOf("Khong_PL");
        }
        private async void Form1_6_HeThong_TrangChu_VisibleChanged(object? sender, EventArgs e)
        {
            if (!Visible || !_canReloadKhiHienThi || IsDisposed || Disposing || !_hasLoaded) return;
            _canReloadKhiHienThi = false;
            try { await ReloadDuLieuAsync(); }
            catch (Exception ex) { Debug.WriteLine("VisibleChanged reload lỗi: " + ex.Message); }
        }
        // Đọc chuỗi mã hóa ở luồng nền (chỉ SQLite), GIẢI MÃ ở UI thread -> không đụng AES đa luồng
        private async Task LoadCheckBoxTuDongChonNgayThangAsync()
        {
            bool isChecked = false;
            string csdlPath = _csdl2Path;
            try
            {
                if (!string.IsNullOrWhiteSpace(csdlPath) && File.Exists(csdlPath))
                {
                    string? raw = await Task.Run(() =>
                    {
                        using var conn = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(csdlPath));
                        conn.Open();
                        using var cmd = new SqliteCommand("SELECT TuDongGanNgayThangNamHienTai FROM ThongTin WHERE ID = 1", conn);
                        return cmd.ExecuteScalar()?.ToString();
                    });
                    if (!string.IsNullOrWhiteSpace(raw))
                    {
                        string? giaiMa = Module_BaoMatAES.GiaiMa(raw)?.Trim().ToUpper();
                        isChecked = giaiMa == "TRUE";
                    }
                }
            }
            catch
            {
                isChecked = false;
            }
            if (IsDisposed || Disposing) return;
            checkBox1_TuDongChonNgayThang.Checked = isChecked;
            checkBox1_TuDongChonNgayThang.ForeColor = isChecked ? Color.Green : Color.Red;
            GanNgayThangNamVaoCombobox(isChecked);
        }
        private async Task CapNhatThongBaoPhanMemAsync()
        {
            try
            {
                string fileCSDL2 = _csdl2Path;
                if (!File.Exists(fileCSDL2)) return;
                string? chuoiMaHoa = await Task.Run(() =>
                {
                    using var cn = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(fileCSDL2));
                    cn.Open();
                    using var cmd = cn.CreateCommand();
                    cmd.CommandText = "SELECT DoiTuong FROM PhienBan_DoiTuong WHERE ID = 1";
                    return cmd.ExecuteScalar()?.ToString();
                });
                string doiTuong = "";
                if (!string.IsNullOrWhiteSpace(chuoiMaHoa))
                    doiTuong = Module_BaoMatAES.GiaiMa(chuoiMaHoa);
                if (IsDisposed || Disposing) return;
                toolStripStatusLabel2.Spring = true;
                toolStripStatusLabel2.TextAlign = ContentAlignment.MiddleRight;
                toolStripStatusLabel2.Text = $"Phần mềm: {doiTuong} - Phiên bản " + Module_PhienBan.SoftwareVersion;
                toolStripStatusLabel2.TextAlign = ContentAlignment.MiddleRight;
            }
            catch
            {
                if (!IsDisposed) toolStripStatusLabel2.Text = "Phần mềm: (không xác định)";
            }
        }
    }
}
