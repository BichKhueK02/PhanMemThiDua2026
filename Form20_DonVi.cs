///TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026
using Microsoft.Data.Sqlite;
using System.Data;
using System.Diagnostics;
namespace PhanMemThiDua2026
{
    //TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026
    public partial class Form20_DonVi : Form
    {
        private readonly string _csdl2Path = Module_DanduongGPS.DuongDanCSDL2;
        private int _selectedID = -1;
        private bool isEditing = false;
        // BỔ SUNG BIẾN NÀY LÊN ĐẦU CLASS (Chuẩn hóa kiểu Image)
        private readonly Image _iconClock = Properties.Resources.clock;
        // Chỉ chế độ CBCS: ô chọn đơn vị Ban chỉ huy (Tân binh / Học viên không có => null)
        private readonly Module_GiaoDienForm20Web.PhanChiHuy? _chiHuy;
        private Dictionary<string, int> _quanSoTheoDonVi = new(Module_DonVi.SoSanhBang);
        private string _donViChiHuyDaLuu = "";
        private int _phienNapChiHuy;
        private bool _dangNapChiHuy, _dangLuuChiHuy;
        public Form20_DonVi()
        {
            InitializeComponent();
            Module_BieuTuongNut.ApDung(this);   // biểu tượng nút: Hiện đại = tự vẽ, Cổ điển = ảnh gốc nhúng trong exe
            Module_GiaoDienForm20Web.ApDung(this);   // Form21: Module_GiaoDienForm21Web.ApDung(this);
            if (!Module_TaiKhoan.LaPhienBanTanBinh())
            {
                _chiHuy = Module_GiaoDienForm20Web.ThemPhanChiHuy(this);
                _chiHuy.CboDonVi.SelectedIndexChanged += CboDonViChiHuy_SelectedIndexChanged;
            }
            Load += Form20_DonVi_Load;
            kryptonDataGridView1_DanhSach_DonVi.CellClick += kryptonDataGridView1_DanhSach_DonVi_CellClick;
            // Đăng ký sự kiện tự vẽ giao diện cho ô
            kryptonDataGridView1_DanhSach_DonVi.CellPainting += kryptonDataGridView1_DanhSach_DonVi_CellPainting;
            InitToolTips();
        }
        private void Form20_DonVi_Load(object? sender, EventArgs e)
        {
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.AcceptButton = kryptonButton1_Them; // ✅ Enter = Thêm
            // ⭐ BỔ SUNG UX: Đổi tên Form để Admin khỏi bị nhầm lẫn
            bool laTanBinh = Module_TaiKhoan.LaPhienBanTanBinh();   // Tân binh hoặc Học viên (bảng đơn vị riêng từng chế độ)
            this.Text = laTanBinh ? $"Quản lý Danh sách Đơn vị (Dành cho {Module_TaiKhoan.TenTB_TieuDe})" : "Quản lý Danh sách Đơn vị";
            TaoBangNeuChuaCo();
            LoadDanhSachDonVi();
            ResetInput();
            textBox_TenDonVi.Focus();
        }
        // ================= ĐƠN VỊ BAN CHỈ HUY (chỉ CBCS) =================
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
                    catch (InvalidOperationException ex) { Debug.WriteLine("[Form20] " + ex.Message); }   // tên đã lưu hỏng: cho chọn lại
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
                    Form41_TyLeBCHD.PhatSuKienThayDoi();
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
            toolTip1.IsBalloon = true;
            toolTip1.ToolTipTitle = Module_HeThong.Goi_Y_Thao_Tac;
            toolTip1.ToolTipIcon = ToolTipIcon.Info;
            var tips = new Dictionary<Control, string>
            {
                { kryptonButton1_Them, "Thêm đơn vị mới" },
                { kryptonButton1_Sua, "Chỉnh sửa ten đơn vị đang chọn" },
                { kryptonButton1_Xoa, "Xóa đơn vị đang chọn" },
                { textBox_TenDonVi, "Nhập tên đơn vị trực thuộc" }
            };
            foreach (var tip in tips)
            {
                if (tip.Key != null) // an toàn khi refactor / ẩn control
                    toolTip1.SetToolTip(tip.Key, tip.Value);
            }
        }
        private void TaoBangNeuChuaCo()
        {
            if (!File.Exists(_csdl2Path)) return;
            using var cn = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(_csdl2Path));
            cn.Open();
            using var cmd = cn.CreateCommand();
            string tenBang = Module_DonVi.LayTenBangDonVi(); // Gọi hàm định tuyến
            cmd.CommandText = $@"
            CREATE TABLE IF NOT EXISTS {tenBang} (
                ID INTEGER PRIMARY KEY AUTOINCREMENT,
                Ten_DonVi TEXT,
                ThoiGian TEXT
            );";
           cmd.ExecuteNonQuery();
        }
        private string TryGiaiMa(object value)
        {
            if (value == null || value == DBNull.Value) return string.Empty;
            string s = value.ToString()!.Trim();
            if (string.IsNullOrWhiteSpace(s)) return string.Empty;
            try
            {
                string decoded = Module_BaoMatAES.GiaiMa(s).Trim();
                return string.IsNullOrEmpty(decoded) ? s : decoded;
            }
            catch
            {
                return s;
            }
        }
        private void LoadDanhSachDonVi(int? selectID = null)
        {
            using var cn = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(_csdl2Path));
            cn.Open();
            using var cmd = cn.CreateCommand();
            string tenBang = Module_DonVi.LayTenBangDonVi(); // Gọi hàm định tuyến
            cmd.CommandText = $"SELECT ID, Ten_DonVi, ThoiGian FROM {tenBang} ORDER BY ID ASC";
            var dt = new DataTable();
            dt.Load(cmd.ExecuteReader());
            // Thêm cột STT
            if (!dt.Columns.Contains("STT"))
                dt.Columns.Add("STT", typeof(string));
            // Tạm thời gỡ DataSource để tăng tốc độ nạp/giải mã (tránh Grid vẽ lại liên tục)
            kryptonDataGridView1_DanhSach_DonVi.DataSource = null;
            int stt = 1;
            foreach (DataRow row in dt.Rows)
            {
                string tenDonVi = TryGiaiMa(row["Ten_DonVi"]);
                row["Ten_DonVi"] = tenDonVi;
                string thoiGian = TryGiaiMa(row["ThoiGian"]);
                // MẸO: Thêm khoảng trắng đầu chuỗi để tự tạo khoảng trống cho Icon (Tránh bị lệch viền Grid)
                if (DateTime.TryParse(thoiGian, out DateTime dtParsed))
                {
                    row["ThoiGian"] = "      " + dtParsed.ToString(Module_HeThong.DinhDang_NgayGio);
                }
                else
                {
                    row["ThoiGian"] = "      " + thoiGian;
                }
                row["STT"] = stt++.ToString();
            }
            // Gán lại DataSource sau khi đã giải mã toàn bộ bảng
            kryptonDataGridView1_DanhSach_DonVi.DataSource = dt;
            // Cập nhật số lượng lên Label ngay tại đây thay vì gọi hàm riêng để đỡ tốn 1 lần truy vấn
            CapNhatLabelTongCongDonVi(dt.Rows.Count);
            // Cấu hình giao diện Grid
            CauHinhGiaoDienGrid(selectID);
            _ = NapDonViChiHuyAsync();
        }
        private void CauHinhGiaoDienGrid(int? selectID)
        {
            if (kryptonDataGridView1_DanhSach_DonVi.Columns.Count == 0) return;
            // ===== IN ĐẬM + CĂN GIỮA TIÊU ĐỀ =====
            var headerStyle = kryptonDataGridView1_DanhSach_DonVi.ColumnHeadersDefaultCellStyle;
            headerStyle.Font = new Font(SystemFonts.MessageBoxFont!.FontFamily, 10f, FontStyle.Bold);
            headerStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            // ===== Fill và chia tỷ lệ thủ công =====
            kryptonDataGridView1_DanhSach_DonVi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            kryptonDataGridView1_DanhSach_DonVi.DefaultCellStyle.Font = new Font(SystemFonts.MessageBoxFont.FontFamily, 9f);
            kryptonDataGridView1_DanhSach_DonVi.Columns["STT"].FillWeight = 20;
            kryptonDataGridView1_DanhSach_DonVi.Columns["Ten_DonVi"].FillWeight = 50;
            kryptonDataGridView1_DanhSach_DonVi.Columns["ThoiGian"].FillWeight = 30;
            kryptonDataGridView1_DanhSach_DonVi.Columns["STT"].HeaderText = "STT";
            kryptonDataGridView1_DanhSach_DonVi.Columns["Ten_DonVi"].HeaderText = "Tên đơn vị";
            kryptonDataGridView1_DanhSach_DonVi.Columns["ThoiGian"].HeaderText = "Thời gian";
            // ===== Ẩn ID và set DisplayIndex =====
            if (kryptonDataGridView1_DanhSach_DonVi.Columns.Contains("ID"))
                kryptonDataGridView1_DanhSach_DonVi.Columns["ID"].Visible = false;
            kryptonDataGridView1_DanhSach_DonVi.Columns["STT"].DisplayIndex = 0;
            kryptonDataGridView1_DanhSach_DonVi.Columns["Ten_DonVi"].DisplayIndex = 1;
            kryptonDataGridView1_DanhSach_DonVi.Columns["ThoiGian"].DisplayIndex = 2;
            kryptonDataGridView1_DanhSach_DonVi.AllowUserToAddRows = false;
            kryptonDataGridView1_DanhSach_DonVi.ReadOnly = true;
            kryptonDataGridView1_DanhSach_DonVi.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            // ===== Chọn dòng =====
            kryptonDataGridView1_DanhSach_DonVi.ClearSelection();
            if (selectID.HasValue)
            {
                foreach (DataGridViewRow row in kryptonDataGridView1_DanhSach_DonVi.Rows)
                {
                    if (row.Cells["ID"].Value != null && Convert.ToInt32(row.Cells["ID"].Value) == selectID.Value)
                    {
                        row.Selected = true;
                        kryptonDataGridView1_DanhSach_DonVi.FirstDisplayedScrollingRowIndex = row.Index;
                        break;
                    }
                }
            }
            else if (kryptonDataGridView1_DanhSach_DonVi.Rows.Count > 0)
            {
                int last = kryptonDataGridView1_DanhSach_DonVi.Rows.Count - 1;
                kryptonDataGridView1_DanhSach_DonVi.Rows[last].Selected = true;
                kryptonDataGridView1_DanhSach_DonVi.FirstDisplayedScrollingRowIndex = last;
            }
        }
        private void kryptonDataGridView1_DanhSach_DonVi_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = kryptonDataGridView1_DanhSach_DonVi.Rows[e.RowIndex];
            _selectedID = Convert.ToInt32(row.Cells["ID"].Value);
            // Xóa đi các khoảng trắng ở đầu đã chèn vào lúc hiển thị trước khi gán lên ô nhập liệu
            string tenDonVi = row.Cells["Ten_DonVi"].Value?.ToString() ?? "";
            textBox_TenDonVi.Text = tenDonVi.Trim();
            textBox_TenDonVi.Focus();
            textBox_TenDonVi.SelectAll();
            kryptonButton1_Sua.Text = "Lưu";
            isEditing = true;
            this.AcceptButton = kryptonButton1_Sua; // ✅ Enter = Lưu
        }
        private void ResetInput()
        {
            _selectedID = -1;
            textBox_TenDonVi.Clear();
            kryptonButton1_Sua.Text = "Sửa";
            isEditing = false;
            this.AcceptButton = kryptonButton1_Them; // ✅ Enter = Thêm
        }
        private async void kryptonButton1_Them_Click(object? sender, EventArgs e)
        {
            if (_dangGhiCSDL) return;   // lần bấm trước còn đang ghi ở nền: bỏ qua (chống thêm trùng do bấm 2 lần)
            string tenDonVi = textBox_TenDonVi.Text.Trim();
            if (string.IsNullOrWhiteSpace(tenDonVi))
            {
                MessageBox.Show(
                    "Chưa nhập tên đơn vị để lưu vào cơ sở dữ liệu!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                textBox_TenDonVi.Focus();
                return;
            }
            string csdlPath = _csdl2Path;
            string tenBang = Module_DonVi.LayTenBangDonVi(); // Gọi hàm định tuyến (lấy trên luồng UI như cũ)
            (int Id, string ThoiGian)? trung;
            _dangGhiCSDL = true;
            try
            {
                // Đọc - kiểm tra trùng - ghi chạy ở LUỒNG NỀN: CSDL đang bận (sao lưu/nén...) thì giao diện không bị "Not Responding"
                trung = await Task.Run(() => ThemDonViDb(csdlPath, tenBang, tenDonVi));
            }
            finally { _dangGhiCSDL = false; }
            if (IsDisposed) return;
            if (trung is { } t)
            {
                MessageBox.Show(
                    $"Đơn vị '{tenDonVi}' (ID {t.Id}) đã được tạo ngày {t.ThoiGian}.\nBạn không thể thêm trùng tên, nhưng có thể sửa tên!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }
            Module_NhatKy.GhiNhatKy(Module_TaiKhoan.TenTaiKhoan_RAM, "Thêm đơn vị", $"Bảng: {tenBang} | Tên: {tenDonVi}");
            // Load lại dữ liệu và chọn dòng cuối
            LoadDanhSachDonVi();
            ResetInput();
        }
        /// <summary>Đang có thao tác Thêm/Sửa/Xóa chạy ở nền (chỉ đọc/ghi trên luồng UI).</summary>
        private bool _dangGhiCSDL;
        /// <summary>
        /// LUỒNG NỀN (không đụng control): kiểm tra trùng tên rồi thêm đơn vị. Trùng => trả (ID, thời gian tạo) của bản ghi
        /// đã có và KHÔNG ghi gì; thêm được => trả null. Logic y hệt bản chạy trên luồng UI trước đây.
        /// </summary>
        private (int Id, string ThoiGian)? ThemDonViDb(string csdlPath, string tenBang, string tenDonVi)
        {
            using var cn = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(csdlPath));
            cn.Open();
            // Kiểm tra tồn tại
            using (var check = cn.CreateCommand())
            {
                check.CommandText = $"SELECT ID, Ten_DonVi, ThoiGian FROM {tenBang}";
                using var reader = check.ExecuteReader();
                while (reader.Read())
                {
                    string existingTen = TryGiaiMa(reader.GetString(1));
                    if (Module_DonVi.CungDonVi(existingTen, tenDonVi))
                        return (reader.GetInt32(0), TryGiaiMa(reader.GetString(2)));
                }
            }
            // Thêm mới
            using var cmd = cn.CreateCommand();
            cmd.CommandText = $"INSERT INTO {tenBang} (Ten_DonVi, ThoiGian) VALUES (@ten, @time)";
            cmd.Parameters.AddWithValue("@ten", Module_BaoMatAES.MaHoa(tenDonVi));
            cmd.Parameters.AddWithValue("@time", Module_BaoMatAES.MaHoa(DateTime.Now.ToString(Module_HeThong.DinhDang_NgayGio_CSDL)));
            cmd.ExecuteNonQuery();
            return null;
        }
        private async void kryptonButton1_Sua_Click(object? sender, EventArgs e)
        {
            if (_dangGhiCSDL) return;
            if (!isEditing || _selectedID < 0)
            {
                MessageBox.Show("Bạn chưa chọn đơn vị để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string tenDonViMoi = textBox_TenDonVi.Text.Trim();
            if (string.IsNullOrWhiteSpace(tenDonViMoi))
            {
                MessageBox.Show("Chưa nhập tên đơn vị!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // Chụp giá trị TRƯỚC khi chạy nền: trong lúc chờ người dùng có thể bấm sang dòng khác (đổi _selectedID)
            int idSua = _selectedID;
            string csdlPath = _csdl2Path;
            string tenBang = Module_DonVi.LayTenBangDonVi(); // Gọi hàm định tuyến
            int? idTrung;
            _dangGhiCSDL = true;
            try { idTrung = await Task.Run(() => SuaDonViDb(csdlPath, tenBang, idSua, tenDonViMoi)); }
            finally { _dangGhiCSDL = false; }
            if (IsDisposed) return;
            if (idTrung is int existingID)
            {
                MessageBox.Show(
                    $"Đơn vị '{tenDonViMoi}' (ID {existingID}) đã tồn tại.\nBạn không thể lưu trùng tên!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }
            Module_NhatKy.GhiNhatKy(Module_TaiKhoan.TenTaiKhoan_RAM, "Sửa đơn vị", $"Bảng: {tenBang} | ID={idSua} | Tên mới: {tenDonViMoi}");
            // Load lại dữ liệu, cập nhật label và reset input
            LoadDanhSachDonVi(idSua);
            ResetInput();
        }
        /// <summary>LUỒNG NỀN: trùng tên với đơn vị khác => trả ID đơn vị đó, KHÔNG ghi; cập nhật được => trả null.</summary>
        private int? SuaDonViDb(string csdlPath, string tenBang, int id, string tenDonViMoi)
        {
            using var cn = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(csdlPath));
            cn.Open();
            // Kiểm tra trùng tên
            using (var check = cn.CreateCommand())
            {
                check.CommandText = $"SELECT ID, Ten_DonVi FROM {tenBang} WHERE ID <> @id";
                check.Parameters.AddWithValue("@id", id);
                using var reader = check.ExecuteReader();
                while (reader.Read())
                {
                    string existingTen = TryGiaiMa(reader.GetString(1));
                    if (Module_DonVi.CungDonVi(existingTen, tenDonViMoi))
                        return reader.GetInt32(0);
                }
            }
            // Cập nhật
            using var cmd = cn.CreateCommand();
            cmd.CommandText = $"UPDATE {tenBang} SET Ten_DonVi=@ten, ThoiGian=@time WHERE ID=@id";
            cmd.Parameters.AddWithValue("@ten", Module_BaoMatAES.MaHoa(tenDonViMoi));
            cmd.Parameters.AddWithValue("@time", Module_BaoMatAES.MaHoa(DateTime.Now.ToString(Module_HeThong.DinhDang_NgayGio_CSDL)));
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
            return null;
        }
        private async void kryptonButton1_Xoa_Click(object? sender, EventArgs e)
        {
            if (_dangGhiCSDL) return;
            if (!isEditing || _selectedID < 0)
            {
                MessageBox.Show("Bạn chưa chọn đơn vị để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int idXoa = _selectedID;
            string tenXoa = textBox_TenDonVi.Text.Trim();
            string csdlPath = _csdl2Path;
            string tenBang = Module_DonVi.LayTenBangDonVi(); // Gọi hàm định tuyến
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
            Module_NhatKy.GhiNhatKy(Module_TaiKhoan.TenTaiKhoan_RAM, "Xóa đơn vị", $"Bảng: {tenBang} | ID={idXoa} | Tên: {tenXoa}");
            if (IsDisposed) return;
            LoadDanhSachDonVi();
            ResetInput();
        }
        private void CapNhatLabelTongCongDonVi(int soLuong)
        {
            try
            {
                // Lấy tên tiểu đoàn từ module
                string tenTieuDoan = Module_TaiKhoan.XacDinhTenTieuDoan();
                if (!string.IsNullOrWhiteSpace(tenTieuDoan))
                {
                    tenTieuDoan = char.ToUpper(tenTieuDoan[0]) + tenTieuDoan.Substring(1).ToLower();
                }
                label_tongCongDonVi.Text = $"Tổng cộng đơn vị trực thuộc {tenTieuDoan}: {soLuong} đơn vị";
            }
            catch
            {
                label_tongCongDonVi.Text = $"Tổng cộng đơn vị trực thuộc: {soLuong} đơn vị";
            }
        }
        // XỬ LÝ VẼ IMAGE ĐỒNG HỒ VÀO CỘT THỜI GIAN (PHIÊN BẢN HOÀN HẢO CHO KRYPTON)
        private void kryptonDataGridView1_DanhSach_DonVi_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            var dgv = sender as DataGridView;
            if (dgv == null) return;
            // Chỉ bắt sự kiện vẽ đối với các hàng dữ liệu thuộc cột "ThoiGian"
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && dgv.Columns[e.ColumnIndex].Name == "ThoiGian")
            {
                // Để Krypton TỰ ĐỘNG VẼ toàn bộ nền, viền và chữ như bình thường.
                // Do ở LoadDanhSachDonVi ta đã thêm "      " (khoảng trắng) vào đầu chuỗi Thời Gian,
                // nên Krypton sẽ tự đẩy chữ sang phải, để lại 1 khoảng trống phía bên trái.
                // Nếu Icon chưa được nạp hoặc không có dữ liệu thì thoát luôn
                if (_iconClock == null || e.Value == null || string.IsNullOrWhiteSpace(e.Value.ToString()))
                    return;
                // TÍNH TOÁN TỌA ĐỘ VÀ ĐÓNG DẤU ICON VÀO KHOẢNG TRỐNG
                int iconSize = 16;
                int paddingLeft = 4; // Căn chỉnh lề trái cho mượt mắt
                int yIcon = e.CellBounds.Y + (e.CellBounds.Height - iconSize) / 2;
                int xIcon = e.CellBounds.X + paddingLeft;
                // In đè cái ảnh lên ô
                e.Graphics!.DrawImage(_iconClock, new Rectangle(xIcon, yIcon, iconSize, iconSize));
                // ⚠️ QUAN TRỌNG TỐI CAO: TUYỆT ĐỐI KHÔNG DÙNG e.Handled = true; TẠI ĐÂY
                // Nếu để e.Handled = true, Krypton sẽ tịt luôn, không vẽ viền 3D/Bo góc nữa gây ra lỗi gạch đứt nét.
                // Để trống, Grid sẽ vẽ giao diện của nó TRƯỚC, rồi ta in Icon TRÙNG LÊN TRÊN. Hai bên hòa thuận!
            }
        }
    }
}