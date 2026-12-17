///TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026
using Microsoft.Data.Sqlite;
using System.Data;
using System.Diagnostics;
namespace PhanMemThiDua2026
{
    //TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026
    /// <summary>
    /// Form DÙNG CHUNG cho "Quản lý danh sách đơn vị" và "Quản lý danh sách chức vụ": 2 danh mục cùng cột ID / Tên / Thời gian,
    /// cùng thao tác Thêm / Sửa / Xóa, cùng giao diện. Chế độ chức vụ do lớp con <see cref="Form6_4_CaiDat_DanhSachChucVu"/> bật
    /// (chỉ vài dòng, không có Designer / resx / module giao diện riêng). Mọi điểm khác nhau gom ở <see cref="LoaiDanhMuc"/>.
    /// </summary>
    public partial class Form6_2_CaiDat_DanhSachDonVi : Form
    {
        /// <summary>Mọi chỗ 2 danh mục khác nhau: bảng, cột, cách so trùng tên, chữ hiển thị.</summary>
        private sealed record LoaiDanhMuc(
            string Noun, string CotTen, Func<string> TenBang, Func<string, string, bool> CungTen,
            string TieuDeTrang, string TieuDeNhap, string TieuDeLuoi, string NhanTen, string TenNutThem,
            string GoiYThem, string GoiYSua, string GoiYXoa, string GoiYO);
        private static readonly LoaiDanhMuc LoaiDonVi = new(
            "đơn vị", "Ten_DonVi", Module_DonVi.LayTenBangDonVi, Module_DonVi.CungDonVi,
            "QUẢN LÝ DANH SÁCH ĐƠN VỊ", "Thêm / sửa đơn vị trực thuộc", "Danh sách đơn vị trực thuộc", "Tên đơn vị", "Thêm đơn vị",
            "Thêm đơn vị mới", "Chỉnh sửa tên đơn vị đang chọn", "Xóa đơn vị đang chọn", "Nhập tên đơn vị trực thuộc");
        private static readonly LoaiDanhMuc LoaiChucVu = new(
            "chức vụ", "Ten_ChucVu", () => "DanhSach_ChucVu", (a, b) => string.Equals(a, b, StringComparison.OrdinalIgnoreCase),
            "QUẢN LÝ DANH SÁCH CHỨC VỤ", "Thêm / sửa chức vụ", "Danh sách chức vụ", "Tên chức vụ", "Thêm chức vụ",
            "Thêm chức vụ CBCS mới trong đơn vị", "Chỉnh sửa chức vụ CBCS đang được chọn", "Xóa chức vụ CBCS đang được chọn", "Nhập tên chức vụ CBCS trong đơn vị");
        private readonly LoaiDanhMuc _loai;
        private bool LaDonVi => ReferenceEquals(_loai, LoaiDonVi);
        private readonly string _csdl2Path = Module_DanduongGPS.DuongDanCSDL2;
        private int _selectedID = -1;
        private bool isEditing = false;
        // Chỉ chế độ đơn vị của CBCS: ô chọn đơn vị Ban chỉ huy (Tân binh / Học viên / chế độ chức vụ không có => null)
        private readonly Module_GiaoDien_6_2_CaiDat_DanhSachDonVi.PhanChiHuy? _chiHuy;
        private Dictionary<string, int> _quanSoTheoDonVi = new(Module_DonVi.SoSanhBang);
        private string _donViChiHuyDaLuu = "";
        private int _phienNapChiHuy;
        private bool _dangNapChiHuy, _dangLuuChiHuy;
        /// <summary>Đang có thao tác Thêm/Sửa/Xóa chạy ở nền (chỉ đọc/ghi trên luồng UI).</summary>
        private bool _dangGhiCSDL;
        public Form6_2_CaiDat_DanhSachDonVi() : this(false) { }
        protected Form6_2_CaiDat_DanhSachDonVi(bool chucVu)
        {
            _loai = chucVu ? LoaiChucVu : LoaiDonVi;
            InitializeComponent();
            Name = GetType().Name;   // biểu tượng nút / hiệu chỉnh DPI tra theo tên lớp thật (đơn vị hay chức vụ)
            label1.Text = _loai.TieuDeTrang;
            label2.Text = _loai.NhanTen;
            kryptonButton1_Them.Values.Text = _loai.TenNutThem;
            Module_BieuTuongNut.ApDung(this);   // biểu tượng nút: Hiện đại = tự vẽ, Cổ điển = ảnh gốc nhúng trong exe
            Module_GiaoDien_6_2_CaiDat_DanhSachDonVi.ApDung(this, _loai.TieuDeNhap, _loai.TieuDeLuoi);
            ShowInTaskbar = false;
            if (LaDonVi && !Module_TaiKhoan.LaPhienBanTanBinh())
            {
                _chiHuy = Module_GiaoDien_6_2_CaiDat_DanhSachDonVi.ThemPhanChiHuy(this);
                _chiHuy.CboDonVi.SelectedIndexChanged += CboDonViChiHuy_SelectedIndexChanged;
            }
            Load += Form6_2_CaiDat_DanhSachDonVi_Load;
            kryptonDataGridView1_DanhSach_DonVi.CellClick += kryptonDataGridView1_DanhSach_DonVi_CellClick;
            kryptonDataGridView1_DanhSach_DonVi.CellPainting += kryptonDataGridView1_DanhSach_DonVi_CellPainting;
            InitToolTips();
        }
        private void Form6_2_CaiDat_DanhSachDonVi_Load(object? sender, EventArgs e)
        {
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.AcceptButton = kryptonButton1_Them; // Enter = Thêm
            if (Owner?.Icon != null) Icon = Owner.Icon;
            bool laTanBinh = Module_TaiKhoan.LaPhienBanTanBinh();   // Tân binh hoặc Học viên (bảng đơn vị riêng từng chế độ)
            Text = !LaDonVi ? "Cập nhật danh sách chức vụ"
                 : laTanBinh ? $"Quản lý Danh sách Đơn vị (Dành cho {Module_TaiKhoan.TenTB_TieuDe})" : "Quản lý Danh sách Đơn vị";
            TaoBangNeuChuaCo();
            LoadDanhSach();
            ResetInput();
            textBox_TenDonVi.Focus();
        }
        // ================= ĐƠN VỊ BAN CHỈ HUY (chỉ CBCS, chỉ chế độ đơn vị) =================
        private async Task NapDonViChiHuyAsync()
        {
            if (_chiHuy == null) return;
            int phien = ++_phienNapChiHuy;   // nhiều lần nạp chồng nhau: chỉ lấy lần mới nhất
            _chiHuy.CboDonVi.Enabled = false;
            try
            {
                string csdlPath = _csdl2Path;
                var (cauHinh, quanSo, khaiBao) = await Task.Run(() =>
                {
                    using var cn = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(csdlPath, chiDoc: true));
                    cn.Open();
                    Module_ChiHuy.CauHinh? ch = null;
                    try { ch = Module_ChiHuy.DocCauHinh(cn); }
                    catch (InvalidOperationException ex) { Debug.WriteLine("[Form6_2_CaiDat_DanhSachDonVi] " + ex.Message); }   // tên đã lưu hỏng: cho chọn lại
                    return (ch, Module_ChiHuy.DemQuanSoTheoDonVi(cn), Module_DonVi.GetDanhSachDonVi(true));
                });
                if (IsDisposed || phien != _phienNapChiHuy) return;
                _quanSoTheoDonVi = quanSo;
                _donViChiHuyDaLuu = cauHinh?.DonVi ?? "";
                // Đơn vị đã khai báo (đúng thứ tự) + đơn vị đang có trong danh sách CBCS + đơn vị đã lưu
                var ds = Module_DonVi.SapXep(khaiBao.Concat(quanSo.Keys));
                if (_donViChiHuyDaLuu.Length > 0 && !ds.Any(d => Module_DonVi.CungDonVi(d, _donViChiHuyDaLuu))) ds.Add(_donViChiHuyDaLuu);
                _dangNapChiHuy = true;   // đổ danh sách không phải người dùng chọn => không lưu
                try
                {
                    _chiHuy.CboDonVi.Items.Clear();
                    _chiHuy.CboDonVi.Items.AddRange(ds.Cast<object>().ToArray());
                    _chiHuy.CboDonVi.SelectedIndex = cauHinh == null ? -1 : ds.FindIndex(d => cauHinh.LaDonViChiHuy(d));
                }
                finally { _dangNapChiHuy = false; }
                CapNhatThongTinChiHuy();
                _chiHuy.CboDonVi.Enabled = true;
            }
            catch (Exception ex)
            {
                if (IsDisposed || phien != _phienNapChiHuy) return;
                MessageBox.Show("Lỗi khi tải đơn vị Ban chỉ huy:\n" + ex.Message, Module_HeThong.TieuDe_Loi, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private string DonViChiHuyDangChon => _chiHuy?.CboDonVi.SelectedIndex >= 0 ? _chiHuy.CboDonVi.SelectedItem?.ToString() ?? "" : "";
        private void CapNhatThongTinChiHuy()
        {
            if (_chiHuy == null) return;
            string donVi = DonViChiHuyDangChon;
            if (donVi.Length == 0)
            {
                _chiHuy.LblQuanSo.Text = "Hãy chọn đơn vị Ban chỉ huy";
                _chiHuy.LblQuanSo.ForeColor = Color.Firebrick;
                return;
            }
            int n = _quanSoTheoDonVi.GetValueOrDefault(donVi);
            _chiHuy.LblQuanSo.Text = n > 0 ? $"Danh sách hiện có {n} đồng chí" : "Chưa có đồng chí nào trong danh sách";
            _chiHuy.LblQuanSo.ForeColor = n > 0 ? Color.DarkGreen : Color.DarkOrange;
        }
        // Người dùng chọn đơn vị => lưu ngay. Không khóa ô trong lúc ghi (tránh chớp, mất focus khi chọn bằng phím):
        // chọn tiếp khi đang ghi thì vòng lặp ghi nốt giá trị mới nhất.
        private async void CboDonViChiHuy_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_chiHuy == null || _dangNapChiHuy || _dangLuuChiHuy) return;
            string csdlPath = _csdl2Path;
            _dangLuuChiHuy = true;
            try
            {
                while (!IsDisposed)
                {
                    string donVi = DonViChiHuyDangChon;
                    if (donVi.Length == 0 || Module_DonVi.CungDonVi(donVi, _donViChiHuyDaLuu)) break;
                    await Task.Run(() =>
                    {
                        using var cn = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(csdlPath));
                        cn.Open();
                        using var tran = cn.BeginTransaction();
                        Module_ChiHuy.GhiDonVi(cn, tran, donVi);
                        tran.Commit();
                    });
                    _donViChiHuyDaLuu = donVi;
                    Module_NhatKy.GhiNhatKy(Module_TaiKhoan.TenTaiKhoan_RAM, "Chọn đơn vị Ban chỉ huy", $"Đơn vị: {donVi}");
                    Form6_9_CaiDat_TyLeBanChiHuy.PhatSuKienThayDoi();
                    if (IsDisposed) return;
                    CapNhatThongTinChiHuy();
                    _chiHuy.LblQuanSo.Text = "✔ Đã lưu. " + _chiHuy.LblQuanSo.Text;
                }
            }
            catch (Exception ex)
            {
                if (IsDisposed) return;
                MessageBox.Show("Không lưu được đơn vị Ban chỉ huy:\n" + ex.Message, Module_HeThong.TieuDe_Loi, MessageBoxButtons.OK, MessageBoxIcon.Error);
                await NapDonViChiHuyAsync();   // trả ô chọn về giá trị đang lưu
            }
            finally { _dangLuuChiHuy = false; }
        }
        private void InitToolTips()
        {
            Module_GoiY.Gan(kryptonButton1_Them, _loai.GoiYThem);
            Module_GoiY.Gan(kryptonButton1_Sua, _loai.GoiYSua);
            Module_GoiY.Gan(kryptonButton1_Xoa, _loai.GoiYXoa);
            Module_GoiY.Gan(textBox_TenDonVi, _loai.GoiYO);
        }
        private void TaoBangNeuChuaCo()
        {
            if (!File.Exists(_csdl2Path)) return;
            using var cn = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(_csdl2Path));
            cn.Open();
            using var cmd = cn.CreateCommand();
            cmd.CommandText = $@"
            CREATE TABLE IF NOT EXISTS {_loai.TenBang()} (
                ID INTEGER PRIMARY KEY AUTOINCREMENT,
                {_loai.CotTen} TEXT,
                ThoiGian TEXT
            );";
            cmd.ExecuteNonQuery();
        }
        // Giải mã an toàn: chuỗi không mã hóa / hỏng thì trả nguyên văn
        private static string TryGiaiMa(object value)
        {
            if (value == null || value == DBNull.Value) return string.Empty;
            string s = value.ToString()!.Trim();
            if (s.Length == 0) return string.Empty;
            try
            {
                string decoded = Module_BaoMatAES.GiaiMa(s).Trim();
                return decoded.Length == 0 ? s : decoded;
            }
            catch
            {
                return s;
            }
        }
        private void LoadDanhSach(int? selectID = null)
        {
            var dt = new DataTable();
            string tenTieuDoan = "";
            using (var cn = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(_csdl2Path)))
            {
                cn.Open();
                using var cmd = cn.CreateCommand();
                cmd.CommandText = $"SELECT ID, {_loai.CotTen} AS Ten, ThoiGian FROM {_loai.TenBang()} ORDER BY ID ASC";
                dt.Load(cmd.ExecuteReader());
                if (!LaDonVi) tenTieuDoan = DocTenTieuDoanTuCSDL(cn);   // chế độ chức vụ: tên tiểu đoàn đọc cùng kết nối, khỏi mở lại
            }
            dt.Columns.Add("STT", typeof(string));
            // Tạm ngắt DataSource để lưới không vẽ lại liên tục khi giải mã
            kryptonDataGridView1_DanhSach_DonVi.DataSource = null;
            int stt = 1;
            foreach (DataRow row in dt.Rows)
            {
                row["Ten"] = TryGiaiMa(row["Ten"]);
                string tg = TryGiaiMa(row["ThoiGian"]);
                row["ThoiGian"] = DateTime.TryParseExact(tg, Module_HeThong.DinhDang_NgayGio_CSDL, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out DateTime dtParsed)
                                 || DateTime.TryParseExact(tg, Module_HeThong.DinhDang_NgayGio_CuDauKhac, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out dtParsed)
                                 || DateTime.TryParse(tg, out dtParsed)
                    ? dtParsed.ToString(Module_HeThong.DinhDang_NgayGio) : tg;
                row["STT"] = stt++.ToString();
            }
            kryptonDataGridView1_DanhSach_DonVi.DataSource = dt;
            CapNhatLabelTongCong(dt.Rows.Count, tenTieuDoan);
            CauHinhGiaoDienGrid(selectID);
            if (LaDonVi) _ = NapDonViChiHuyAsync();
        }
        // Font lưới tạo 1 lần: lưới được định dạng lại sau mỗi lần nạp danh sách
        private static readonly Font _fontTieuDeLuoi = new Font(SystemFonts.MessageBoxFont!.FontFamily, 10f, FontStyle.Bold);
        private static readonly Font _fontOLuoi = new Font(SystemFonts.MessageBoxFont!.FontFamily, 9f);
        private void CauHinhGiaoDienGrid(int? selectID)
        {
            var luoi = kryptonDataGridView1_DanhSach_DonVi;
            if (luoi.Columns.Count == 0) return;
            var headerStyle = luoi.ColumnHeadersDefaultCellStyle;
            headerStyle.Font = _fontTieuDeLuoi;
            headerStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            luoi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            luoi.DefaultCellStyle.Font = _fontOLuoi;
            // Dữ liệu thiếu cột nào thì bỏ qua định dạng cột đó, không báo lỗi
            var cotStt = luoi.Columns["STT"];
            var cotTen = luoi.Columns["Ten"];
            var cotThoiGian = luoi.Columns["ThoiGian"];
            var cotId = luoi.Columns["ID"];
            if (cotStt != null) { cotStt.FillWeight = 20; cotStt.HeaderText = "STT"; }
            if (cotTen != null) { cotTen.FillWeight = 50; cotTen.HeaderText = _loai.NhanTen; }
            if (cotThoiGian != null)
            {
                cotThoiGian.FillWeight = 30;
                cotThoiGian.HeaderText = "Thời gian";
                // Chừa lề trái 22px cho biểu tượng đồng hồ 16px (vẽ ở CellPainting)
                cotThoiGian.DefaultCellStyle.Padding = new Padding(22, 0, 0, 0);
            }
            if (cotId != null) cotId.Visible = false;
            if (cotStt != null) cotStt.DisplayIndex = 0;
            if (cotTen != null) cotTen.DisplayIndex = Math.Min(1, luoi.Columns.Count - 1);
            if (cotThoiGian != null) cotThoiGian.DisplayIndex = Math.Min(2, luoi.Columns.Count - 1);
            luoi.AllowUserToAddRows = false;
            luoi.ReadOnly = true;
            luoi.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            luoi.ClearSelection();
            int chon = -1;
            if (selectID.HasValue)
            {
                if (cotId != null)
                {
                    foreach (DataGridViewRow row in luoi.Rows)
                        if (row.Cells[cotId.Index].Value != null && Convert.ToInt32(row.Cells[cotId.Index].Value) == selectID.Value) { chon = row.Index; break; }
                }
            }
            else chon = luoi.Rows.Count - 1;
            if (chon >= 0)
            {
                luoi.Rows[chon].Selected = true;
                luoi.FirstDisplayedScrollingRowIndex = chon;
            }
        }
        private void kryptonDataGridView1_DanhSach_DonVi_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = kryptonDataGridView1_DanhSach_DonVi.Rows[e.RowIndex];
            _selectedID = Convert.ToInt32(row.Cells["ID"].Value);
            textBox_TenDonVi.Text = row.Cells["Ten"].Value?.ToString() ?? "";
            textBox_TenDonVi.Focus();
            textBox_TenDonVi.SelectAll();
            kryptonButton1_Sua.Text = "Lưu";
            isEditing = true;
            this.AcceptButton = kryptonButton1_Sua; // Enter = Lưu
        }
        private void ResetInput()
        {
            _selectedID = -1;
            textBox_TenDonVi.Clear();
            kryptonButton1_Sua.Text = "Sửa";
            isEditing = false;
            this.AcceptButton = kryptonButton1_Them; // Enter = Thêm
        }
        // Nhật ký: chế độ đơn vị ghi thêm tên bảng (mỗi chế độ CBCS / Tân binh / Học viên một bảng)
        private string ChiTietNhatKy(string tenBang, string phanSau) => LaDonVi ? $"Bảng: {tenBang} | {phanSau}" : phanSau;
        private async void kryptonButton1_Them_Click(object? sender, EventArgs e)
        {
            if (_dangGhiCSDL) return;   // lần bấm trước còn đang ghi ở nền: bỏ qua (chống thêm trùng do bấm 2 lần)
            string ten = textBox_TenDonVi.Text.Trim();
            if (ten.Length == 0)
            {
                MessageBox.Show($"Chưa nhập tên {_loai.Noun} để lưu vào cơ sở dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox_TenDonVi.Focus();
                return;
            }
            string csdlPath = _csdl2Path;
            string tenBang = _loai.TenBang();   // lấy trên luồng UI như cũ
            (int Id, string ThoiGian)? trung;
            _dangGhiCSDL = true;
            try
            {
                // Đọc - kiểm tra trùng - ghi chạy ở LUỒNG NỀN: CSDL đang bận (sao lưu/nén...) thì giao diện không bị "Not Responding"
                trung = await Task.Run(() => ThemDb(csdlPath, tenBang, ten));
            }
            finally { _dangGhiCSDL = false; }
            if (IsDisposed) return;
            if (trung is { } t)
            {
                MessageBox.Show(
                    $"{HoaDau(_loai.Noun)} '{ten}' (ID {t.Id}) đã được tạo ngày {t.ThoiGian}.\nBạn không thể thêm trùng tên, nhưng có thể sửa tên!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Module_NhatKy.GhiNhatKy(Module_TaiKhoan.TenTaiKhoan_RAM, $"Thêm {_loai.Noun}", ChiTietNhatKy(tenBang, $"Tên: {ten}"));
            LoadDanhSach();   // nạp lại và chọn dòng cuối
            ResetInput();
        }
        private static string HoaDau(string s) => char.ToUpper(s[0]) + s.Substring(1);
        /// <summary>
        /// LUỒNG NỀN (không đụng control): kiểm tra trùng tên rồi thêm. Trùng => trả (ID, thời gian tạo) của bản ghi
        /// đã có và KHÔNG ghi gì; thêm được => trả null.
        /// </summary>
        private (int Id, string ThoiGian)? ThemDb(string csdlPath, string tenBang, string ten)
        {
            using var cn = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(csdlPath));
            cn.Open();
            using (var check = cn.CreateCommand())
            {
                check.CommandText = $"SELECT ID, {_loai.CotTen}, ThoiGian FROM {tenBang}";
                using var reader = check.ExecuteReader();
                // GetValue: ô NULL (cột cho phép NULL; dữ liệu cũ / sửa tay) => TryGiaiMa trả "" thay vì GetString ném lỗi làm hỏng cả lần Thêm
                while (reader.Read())
                    if (_loai.CungTen(TryGiaiMa(reader.GetValue(1)), ten))
                        return (reader.GetInt32(0), TryGiaiMa(reader.GetValue(2)));
            }
            using var cmd = cn.CreateCommand();
            cmd.CommandText = $"INSERT INTO {tenBang} ({_loai.CotTen}, ThoiGian) VALUES (@ten, @time)";
            cmd.Parameters.AddWithValue("@ten", Module_BaoMatAES.MaHoa(ten));
            cmd.Parameters.AddWithValue("@time", Module_BaoMatAES.MaHoa(DateTime.Now.ToString(Module_HeThong.DinhDang_NgayGio_CSDL, System.Globalization.CultureInfo.InvariantCulture)));
            cmd.ExecuteNonQuery();
            return null;
        }
        private async void kryptonButton1_Sua_Click(object? sender, EventArgs e)
        {
            if (_dangGhiCSDL) return;
            if (!isEditing || _selectedID < 0)
            {
                MessageBox.Show($"Bạn chưa chọn {_loai.Noun} để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string tenMoi = textBox_TenDonVi.Text.Trim();
            if (tenMoi.Length == 0)
            {
                MessageBox.Show($"Chưa nhập tên {_loai.Noun}!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // Chụp giá trị TRƯỚC khi chạy nền: trong lúc chờ người dùng có thể bấm sang dòng khác (đổi _selectedID)
            int idSua = _selectedID;
            string csdlPath = _csdl2Path;
            string tenBang = _loai.TenBang();
            int? idTrung;
            _dangGhiCSDL = true;
            try { idTrung = await Task.Run(() => SuaDb(csdlPath, tenBang, idSua, tenMoi)); }
            finally { _dangGhiCSDL = false; }
            if (IsDisposed) return;
            if (idTrung is int existingID)
            {
                MessageBox.Show($"{HoaDau(_loai.Noun)} '{tenMoi}' (ID {existingID}) đã tồn tại.\nBạn không thể lưu trùng tên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Module_NhatKy.GhiNhatKy(Module_TaiKhoan.TenTaiKhoan_RAM, $"Sửa {_loai.Noun}", ChiTietNhatKy(tenBang, $"ID={idSua} | Tên mới: {tenMoi}"));
            LoadDanhSach(idSua);
            ResetInput();
        }
        /// <summary>LUỒNG NỀN: trùng tên với bản ghi khác => trả ID bản ghi đó, KHÔNG ghi; cập nhật được => trả null.</summary>
        private int? SuaDb(string csdlPath, string tenBang, int id, string tenMoi)
        {
            using var cn = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(csdlPath));
            cn.Open();
            using (var check = cn.CreateCommand())
            {
                check.CommandText = $"SELECT ID, {_loai.CotTen} FROM {tenBang} WHERE ID <> @id";
                check.Parameters.AddWithValue("@id", id);
                using var reader = check.ExecuteReader();
                while (reader.Read())
                    if (_loai.CungTen(TryGiaiMa(reader.GetValue(1)), tenMoi))   // ô NULL không làm hỏng lần Sửa
                        return reader.GetInt32(0);
            }
            using var cmd = cn.CreateCommand();
            cmd.CommandText = $"UPDATE {tenBang} SET {_loai.CotTen}=@ten, ThoiGian=@time WHERE ID=@id";
            cmd.Parameters.AddWithValue("@ten", Module_BaoMatAES.MaHoa(tenMoi));
            cmd.Parameters.AddWithValue("@time", Module_BaoMatAES.MaHoa(DateTime.Now.ToString(Module_HeThong.DinhDang_NgayGio_CSDL, System.Globalization.CultureInfo.InvariantCulture)));
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
            return null;
        }
        private async void kryptonButton1_Xoa_Click(object? sender, EventArgs e)
        {
            if (_dangGhiCSDL) return;
            if (!isEditing || _selectedID < 0)
            {
                MessageBox.Show($"Bạn chưa chọn {_loai.Noun} để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int idXoa = _selectedID;
            string tenXoa = textBox_TenDonVi.Text.Trim();
            string csdlPath = _csdl2Path;
            string tenBang = _loai.TenBang();
            _dangGhiCSDL = true;
            try
            {
                await Task.Run(() =>
                {
                    using var cn = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(csdlPath));
                    cn.Open();
                    using var cmd = cn.CreateCommand();
                    cmd.CommandText = $"DELETE FROM {tenBang} WHERE ID=@id";
                    cmd.Parameters.AddWithValue("@id", idXoa);
                    cmd.ExecuteNonQuery();
                });
            }
            finally { _dangGhiCSDL = false; }
            Module_NhatKy.GhiNhatKy(Module_TaiKhoan.TenTaiKhoan_RAM, $"Xóa {_loai.Noun}", ChiTietNhatKy(tenBang, $"ID={idXoa} | Tên: {tenXoa}"));
            if (IsDisposed) return;
            LoadDanhSach();
            ResetInput();
        }
        /// <summary>Tên tiểu đoàn mới nhất trong bảng ThongTin (giải mã, viết hoa chữ đầu); lỗi / chưa có => rỗng.</summary>
        private static string DocTenTieuDoanTuCSDL(SqliteConnection cn)
        {
            try
            {
                using var cmd = cn.CreateCommand();
                cmd.CommandText = "SELECT TenTieuDoan FROM ThongTin ORDER BY ID DESC LIMIT 1";
                var kq = cmd.ExecuteScalar();
                if (kq == null || kq == DBNull.Value) return "";
                string raw = Module_BaoMatAES.GiaiMa(kq.ToString()!.Trim());
                return string.IsNullOrWhiteSpace(raw) ? "" : char.ToUpper(raw[0]) + raw.Substring(1).ToLower();
            }
            catch { return ""; }
        }
        private void CapNhatLabelTongCong(int soLuong, string tenTieuDoanDaDoc)
        {
            if (!LaDonVi)
            {
                label_tongCongDonVi.Text = tenTieuDoanDaDoc.Length == 0
                    ? $"Tổng cộng: {soLuong} chức vụ"
                    : $"Tổng cộng chức vụ trong {tenTieuDoanDaDoc}: {soLuong}";
                return;
            }
            try
            {
                string tenTieuDoan = Module_TaiKhoan.XacDinhTenTieuDoan();
                if (!string.IsNullOrWhiteSpace(tenTieuDoan))
                    tenTieuDoan = char.ToUpper(tenTieuDoan[0]) + tenTieuDoan.Substring(1).ToLower();
                label_tongCongDonVi.Text = $"Tổng cộng đơn vị trực thuộc {tenTieuDoan}: {soLuong} đơn vị";
            }
            catch
            {
                label_tongCongDonVi.Text = $"Tổng cộng đơn vị trực thuộc: {soLuong} đơn vị";
            }
        }
        // Vẽ biểu tượng đồng hồ vào cột Thời gian
        private void kryptonDataGridView1_DanhSach_DonVi_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
            => Module_HamDungChung.VeBieuTuongDongHo(sender, e);
    }
}
