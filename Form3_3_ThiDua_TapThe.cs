///TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026
using ClosedXML.Excel;
using Krypton.Toolkit;
using Microsoft.Data.Sqlite;
using System.Data;
namespace PhanMemThiDua2026
{
    //TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026
    public partial class Form3_3_ThiDua_TapThe : Form
    {
        private readonly string _csdl2Path = Module_DanduongGPS.DuongDanCSDL2;
        private readonly string _csdl4Path = Module_DanduongGPS.DuongDanCSDL4;
        // 🌟 4 biến hằng số danh hiệu thi đua dùng chung toàn Form
        public const string DanhHieu_Loai1 = Module_HeThong.XLDV_DVQT; // "TĐ"
        public const string DanhHieu_Loai2 = Module_HeThong.XLDV_DVTT; // "ĐVTT"
        public const string DanhHieu_Loai3 = Module_HeThong.XLDV_HTNV; // "HTNV"
        public const string DanhHieu_Loai4 = Module_HeThong.XLDV_KHTNV; // "KHTNV"
        private static readonly Font _fontHeaderBangThongKe = new Font(Module_HeThong.TenFontHeThong, 10F, FontStyle.Bold);
        public Form3_3_ThiDua_TapThe()
        {
            this.StartPosition = FormStartPosition.CenterScreen;
            this.ShowInTaskbar = false;
            InitializeComponent();
            TaoOChonDonVi();   // trước giao diện web: ô chọn đơn vị cũng được bo tròn
            Module_BieuTuongNut.ApDung(this);   // biểu tượng nút: Hiện đại = tự vẽ, Cổ điển = ảnh gốc nhúng trong exe
            Module_GiaoDien_3_3_ThiDua_TapThe.ApDung(this);
            comboBox1_ChonThangCanXuat.SelectedIndexChanged += comboBox1_ChonThangCanXuat_SelectedIndexChanged;
            _comboDonVi.SelectedIndexChanged += (_, _) => { if (!_dangDongBo) { ChonDongTrenLuoi(); HienGiaTriDangLuu(); } };
            kryptonDataGridView1.CellClick += kryptonDataGridView1_CellClick;
            // Đăng ký sự kiện lắng nghe khi tên đơn vị thay đổi từ Module_HeThong
            Module_HeThong.SuKienThayDoiTenDonVi += CapNhatTieuDeGroupBox;
            // Đổi chế độ chỉ Dispose() form giữ trong RAM, OnFormClosed không chạy => hủy đăng ký cả ở đây
            Disposed += (_, _) => Module_HeThong.SuKienThayDoiTenDonVi -= CapNhatTieuDeGroupBox;
            InitToolTips();
        }
        private void Form3_3_ThiDua_TapThe_Load(object? sender, EventArgs e)
        {
            this.CenterToScreen();
            this.MaximizeBox = false;
            Font fontThuong = new Font(Module_HeThong.TenFontHeThong, 10F, FontStyle.Regular);
            CapNhatTieuDeGroupBox();
            comboBox1_ChonThangCanXuat.Font = fontThuong;
            comboBox1_ChonLoai.Font = fontThuong;
            _comboDonVi.Font = fontThuong;
            try
            {
                DamBaoBangThongKeTonTai();
                LoadBangThongKe();
                ChinhTieuDeBangThongKe();
                DatTieuDeForm();
            }
            catch (Exception ex)
            {
                KryptonMessageBox.Show(
                    "Không thể khởi tạo dữ liệu.\n" + ex.Message,
                    "Lỗi hệ thống",
                    KryptonMessageBoxButtons.OK,
                    KryptonMessageBoxIcon.Error);
            }
            CapNhatTrangThaiKetNoi();
            HienThiPhienBan();
            ChonThangHienTaiTuDong();
            _daNap = true;
        }
        /// <summary>Form được Form3_1_ThiDua_Vo giữ lại trong RAM: mỗi lần hiện lại thì nạp lại (đơn vị / kết quả có thể vừa đổi ở nơi khác).</summary>
        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
            if (!Visible || !_daNap) return;
            try
            {
                // CSDL chưa đổi từ lần nạp trước (gồm cả lần hiện đầu, Load vừa nạp xong) thì bảng trên lưới vẫn đúng: không dựng lại cột + dòng
                if (_chuKyDaNap != Module_ChuKyCSDL.Lay()) LoadBangThongKe();
                ChinhTieuDeBangThongKe();   // luôn áp lại: lưới tự sinh lại dòng lúc tạo cửa sổ làm mất kiểu chữ đậm của dòng đầu
                HienGiaTriDangLuu();
                DatTieuDeForm();
                CapNhatTieuDeGroupBox();   // tên đơn vị đọc từ bộ đệm (rẻ): khung "1. Cập nhật..." khớp tiêu đề form
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[Form3_3_ThiDua_TapThe.NapLai] " + ex.Message);
            }
        }
        // ===================== CHỌN ĐƠN VỊ =====================
        private const string CotKhoaDonVi = "KhoaDonVi";   // cột ẩn: tên đơn vị trực thuộc, "" = đơn vị cấp trên
        private const string CotTenDonVi = "TenDonVi";
        private readonly ComboBox _comboDonVi = new()
        {
            Name = "comboBox_ChonDonVi",
            DropDownStyle = ComboBoxStyle.DropDownList,
            DropDownWidth = 280,
            Anchor = AnchorStyles.Left | AnchorStyles.Right
        };
        private bool _daNap;
        private bool _dangDongBo;
        private sealed record MucDonVi(string Khoa, string Ten)
        {
            public override string ToString() => Ten;
        }
        // Thêm "Đơn vị" vào đầu hàng nhập (không sửa Designer): Đơn vị | Kỳ | Loại | Cập nhật
        private void TaoOChonDonVi()
        {
            var nhan = new Label { Name = "label_DonVi", Text = Module_HeThong.TieuDeCot.DonVi, AutoSize = true, Anchor = AnchorStyles.Right };
            tableLayoutPanel3.SuspendLayout();
            tableLayoutPanel3.ColumnCount = 7;
            // dời từ phải sang trái để không đè ô nhau
            tableLayoutPanel3.SetColumn(kryptonButton1_CapNhat, 6);
            tableLayoutPanel3.SetColumn(comboBox1_ChonLoai, 5);
            tableLayoutPanel3.SetColumn(label1, 4);
            tableLayoutPanel3.SetColumn(comboBox1_ChonThangCanXuat, 3);
            tableLayoutPanel3.SetColumn(label_DuongDan, 2);
            tableLayoutPanel3.Controls.Add(nhan, 0, 0);
            tableLayoutPanel3.Controls.Add(_comboDonVi, 1, 0);
            label_DuongDan.Text = "Kỳ";
            label1.Text = "Loại";
            tableLayoutPanel3.ResumeLayout(true);
        }
        private string KhoaDonViDangChon => (_comboDonVi.SelectedItem as MucDonVi)?.Khoa ?? "";
        private void kryptonDataGridView1_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            var luoi = kryptonDataGridView1;
            string khoa = luoi.Rows[e.RowIndex].Cells[CotKhoaDonVi].Value?.ToString() ?? "";
            _dangDongBo = true;
            try
            {
                _comboDonVi.SelectedItem = _comboDonVi.Items.Cast<MucDonVi>().FirstOrDefault(m => m.Khoa == khoa);
                // Bấm vào ô của kỳ nào thì chọn sẵn kỳ đó
                if (_headerMapBangThongKe.TryGetValue(luoi.Columns[e.ColumnIndex].Name, out var ky))
                    comboBox1_ChonThangCanXuat.SelectedItem = ky;
            }
            finally { _dangDongBo = false; }
            HienGiaTriDangLuu();
        }
        private DataGridViewRow? DongDangChon()
        {
            string khoa = KhoaDonViDangChon;
            if (!kryptonDataGridView1.Columns.Contains(CotKhoaDonVi)) return null;
            return kryptonDataGridView1.Rows.Cast<DataGridViewRow>()
                .FirstOrDefault(r => (r.Cells[CotKhoaDonVi].Value?.ToString() ?? "") == khoa);
        }
        private void ChonDongTrenLuoi()
        {
            var dong = DongDangChon();
            if (dong == null) return;
            string cot = LayTenCotTheoThang();
            if (!kryptonDataGridView1.Columns.Contains(cot)) cot = CotTenDonVi;
            kryptonDataGridView1.CurrentCell = dong.Cells[cot];
        }
        /// <summary>Ô "Loại" hiện đúng kết quả đang lưu của đơn vị + kỳ đang chọn (trống nếu chưa có).</summary>
        private void HienGiaTriDangLuu()
        {
            if (comboBox1_ChonLoai.Items.Count == 0) return;
            string cot = LayTenCotTheoThang();
            var dong = DongDangChon();
            string giaTri = dong != null && kryptonDataGridView1.Columns.Contains(cot)
                ? dong.Cells[cot].Value?.ToString() ?? ""
                : "";
            comboBox1_ChonLoai.SelectedIndex = Math.Max(0, comboBox1_ChonLoai.Items.IndexOf(giaTri));
        }
        private void CapNhatTieuDeGroupBox()
        {
            if (IsDisposed) return;
            string tenDonVi = Module_HeThong.LayTenDonViChuan();
            groupBox1.Text = string.IsNullOrWhiteSpace(tenDonVi)
                ? "1. Cập nhật phân loại/danh hiệu thi đua"
                : $"1. Cập nhật phân loại/danh hiệu thi đua {tenDonVi}";
        }
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            Module_HeThong.SuKienThayDoiTenDonVi -= CapNhatTieuDeGroupBox;
            base.OnFormClosed(e);
        }
        private void InitToolTips()
        {
            toolTip1.IsBalloon = true;
            toolTip1.ToolTipTitle = Module_HeThong.Goi_Y_Thao_Tac;
            toolTip1.ToolTipIcon = ToolTipIcon.Info;
            // Thời gian hiển thị – UX dễ chịu
            toolTip1.InitialDelay = 300;
            toolTip1.AutoPopDelay = 2000;
            toolTip1.ReshowDelay = 100;
            toolTip1.ShowAlways = true;
            var tips = new Dictionary<Control, string>{
        { _comboDonVi, "Chọn đơn vị cần cập nhật (hoặc bấm trực tiếp vào bảng)" },
        { comboBox1_ChonThangCanXuat, "Chọn tháng cần thống kê thi đua" },
        { comboBox1_ChonLoai, "Chọn loại thống kê thi đua tập thể" },
        { kryptonButton1_CapNhat, "Cập nhật và đồng bộ dữ liệu thống kê" },
        { kryptonButton_XuatTepExcel, "Xuất kết quả thống kê ra tệp Excel" },
        { kryptonButton1_XoaTatCaDataPhanLoaiTapThe, "Xóa tất cả dữ liệu trong bảng" }
    };
            foreach (var tip in tips)
            {
                if (tip.Key != null) // an toàn khi ẩn / refactor control
                    toolTip1.SetToolTip(tip.Key, tip.Value);
            }
        }
        private void comboBox1_ChonThangCanXuat_SelectedIndexChanged(object? sender, EventArgs e)
        {
            // Luôn xóa sạch items cũ để nạp bộ danh mục mới
            comboBox1_ChonLoai.Items.Clear();
            if (comboBox1_ChonThangCanXuat.SelectedItem == null)
                return;
            string thangChon = comboBox1_ChonThangCanXuat.SelectedItem.ToString() ?? string.Empty;
            if (thangChon.Equals("Tổng kết năm", StringComparison.OrdinalIgnoreCase))
            {
                // Nạp danh hiệu thi đua tổng kết năm
                comboBox1_ChonLoai.Items.AddRange(new object[]
                {
            "",
            DanhHieu_Loai1,            // Module_HeThong.XLDV_DVQT
            DanhHieu_Loai2,            // Module_HeThong.XLDV_DVTT
            DanhHieu_Loai3,            // Module_HeThong.XLDV_HTNV
            DanhHieu_Loai4,            // Module_HeThong.XLDV_KHTNV
            Module_HeThong.PL_KHONG_PL
                });
            }
            else
            {
                // Nạp phân loại tháng/định kỳ thông thường
                comboBox1_ChonLoai.Items.AddRange(new object[]
                {
            "",
            Module_HeThong.Loai_1,
            Module_HeThong.Loai_2,
            Module_HeThong.Loai_3,
            Module_HeThong.Loai_4,
            Module_HeThong.PL_KHONG_PL
                });
            }
            // Hiện sẵn kết quả đang lưu (chưa có thì mục trống)
            if (!_dangDongBo)
            {
                ChonDongTrenLuoi();
                HienGiaTriDangLuu();
            }
        }
        //private void kryptonButton_Dong_Click(object? sender, EventArgs e)
        //{
            //this.Close();
        //}
        private void CapNhatTrangThaiKetNoi()
        {
            try
            {
                using var cn = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(_csdl4Path));
                cn.Open();
                toolStripLabel1.Text = "Đang kết nối Cơ sở dữ liệu 4";
                toolStripLabel1.ForeColor = Color.DarkGreen;
            }
            catch
            {
                toolStripLabel1.Text = "Mất kết nối Cơ sở dữ liệu 4";
                toolStripLabel1.ForeColor = Color.Red;
            }
        }
        private void HienThiPhienBan()
        {
            toolStripLabel2.Alignment = ToolStripItemAlignment.Right;
            toolStripLabel2.Text =
                $"Phiên bản phần mềm {Module_PhienBan.SoftwareVersion} {Module_PhienBan.NgayThangNamCapNhat}";
        }
        // Tên cột CSDL -> tiêu đề (trùng chữ với các mục của combo chọn kỳ)
        private static readonly IReadOnlyDictionary<string, string> _headerMapBangThongKe =
            Module_ThiDuaTapThe.CacKy.ToDictionary(k => k.Cot, k => k.TieuDe);
        private void ChinhTieuDeBangThongKe()
        {
            var dgv = kryptonDataGridView1;
            if (dgv == null || dgv.IsDisposed) return;
            dgv.SuspendLayout();
            try
            {
                // --- Header ---
                dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
                dgv.ColumnHeadersHeight = 78;
                dgv.EnableHeadersVisualStyles = false;
                dgv.AllowUserToResizeColumns = false;
                dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                if (_fontHeaderBangThongKe != null)
                    dgv.ColumnHeadersDefaultCellStyle.Font = _fontHeaderBangThongKe;
                // --- Chiều cao dòng ---
                // Set RowTemplate TRƯỚC khi bind DataSource để áp dụng cho mọi dòng mới sinh ra,
                // tránh phải foreach toàn bộ Rows (rất chậm với databound grid nhiều dòng).
                const int rowHeight = 36;
                dgv.RowTemplate.Height = rowHeight;
                // Chỉ set lại height cho các dòng ĐÃ tồn tại nếu thật sự cần
                // (ví dụ hàm này gọi SAU khi đã có data). Bỏ qua nếu gọi trước khi bind.
                if (dgv.Rows.Count > 0 && dgv.RowCount < 2000) // ngưỡng an toàn, tránh treo UI với data quá lớn
                {
                    foreach (DataGridViewRow row in dgv.Rows)
                        if (row.Height != rowHeight)
                            row.Height = rowHeight;
                }
                // --- Đổi tên cột + căn giữa + fill ---
                foreach (DataGridViewColumn col in dgv.Columns)
                {
                    if (_headerMapBangThongKe.TryGetValue(col.Name, out var text))
                        col.HeaderText = text;
                    col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    col.SortMode = DataGridViewColumnSortMode.NotSortable;   // giữ đơn vị cấp trên ở đầu, đúng thứ tự khai báo
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    if (col.Name == CotKhoaDonVi) col.Visible = false;
                    if (col.Name == CotTenDonVi)
                    {
                        col.HeaderText = Module_HeThong.TieuDeCot.DonVi;
                        col.FillWeight = 260;
                        col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                    }
                }
                if (dgv.Rows.Count > 0)   // dòng đơn vị cấp trên: in đậm, nền khác
                {
                    dgv.Rows[0].DefaultCellStyle.Font = _fontHeaderBangThongKe;
                    dgv.Rows[0].DefaultCellStyle.BackColor = Color.FromArgb(240, 253, 244);
                }
            }
            finally
            {
                dgv.ResumeLayout(performLayout: true);
            }
        }
        private string _chuKyDaNap = "";
        private void LoadBangThongKe()
        {
            string chuKy = Module_ChuKyCSDL.Lay();   // chụp trước khi đọc
            _chuKyDaNap = "";                        // đọc lỗi giữa chừng => lần hiện sau nạp lại
            var luoi = kryptonDataGridView1;
            int dongDau = luoi.Rows.Count > 0 ? luoi.FirstDisplayedScrollingRowIndex : -1;
            string khoaDangChon = KhoaDonViDangChon;
            luoi.DataSource = null;
            string dbPath = _csdl4Path;
            if (!File.Exists(dbPath)) return;
            var cacDong = Module_ThiDuaTapThe.DocDongHienThi(dbPath, _csdl2Path, kemDonViKhongKhaiBao: false);
            DataTable dt = new();
            dt.Columns.Add(CotKhoaDonVi);
            dt.Columns.Add(CotTenDonVi);
            foreach (var ky in Module_ThiDuaTapThe.CacKy) dt.Columns.Add(ky.Cot);
            _dangDongBo = true;
            try
            {
                _comboDonVi.Items.Clear();
                foreach (var d in cacDong)
                {
                    dt.Rows.Add(new object[] { d.Khoa, d.Ten }.Concat(d.GiaTri).ToArray());
                    _comboDonVi.Items.Add(new MucDonVi(d.Khoa, d.Ten));
                }
                _comboDonVi.SelectedItem = _comboDonVi.Items.Cast<MucDonVi>().FirstOrDefault(m => m.Khoa == khoaDangChon)
                                           ?? _comboDonVi.Items[0];
            }
            finally { _dangDongBo = false; }
            luoi.ReadOnly = true;
            luoi.AllowUserToAddRows = false;
            luoi.AllowUserToDeleteRows = false;
            luoi.AllowUserToResizeRows = false;
            luoi.MultiSelect = false;
            luoi.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            luoi.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;   // khóa trước khi sinh cột: khỏi đo lại tiêu đề từng cột
            luoi.DataSource = dt;
            if (luoi.Columns.Contains(CotKhoaDonVi)) luoi.Columns[CotKhoaDonVi]!.Visible = false;
            if (dongDau >= 0 && dongDau < luoi.Rows.Count) luoi.FirstDisplayedScrollingRowIndex = dongDau;
            ChonDongTrenLuoi();
            _chuKyDaNap = chuKy;
        }
        private void DatTieuDeForm()
        {
            string ten = LayTenTieuDoan();
            if (string.IsNullOrWhiteSpace(ten))
                ten = "ĐƠN VỊ";
            int nam = Module_HeThong.LayNamHeThong();
            this.Text = $"Thống kê phân loại thi đua tập thể - {ten} - Năm {nam}";
        }
        private string LayTenTieuDoan()
        {
            try
            {
                using var cn = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(_csdl2Path));
                cn.Open();
                using var cmd = cn.CreateCommand();
                cmd.CommandText = "SELECT TenTieuDoan FROM ThongTin WHERE ID = 1";
                var kq = cmd.ExecuteScalar();
                if (kq != null && kq != DBNull.Value)
                    return Module_BaoMatAES.GiaiMa(kq.ToString()!);
            }
            catch
            {
                // tránh crash UI
            }
            return string.Empty;
        }
        private string LayTenCotTheoThang() => Module_HamDungChung.TenCotTheoThang(comboBox1_ChonThangCanXuat.SelectedItem);
        private string LayGiaTriLoai()
        {
            if (comboBox1_ChonLoai.SelectedItem == null)
                return string.Empty; // Chưa chọn → không xử lý
            string giaTriChon = comboBox1_ChonLoai.SelectedItem.ToString()!;
            if (string.IsNullOrWhiteSpace(giaTriChon))
                return string.Empty;
            // Kiểm tra tính hợp lệ của giá trị (chấp nhận cả 2 bộ danh hiệu)
            if (giaTriChon == Module_HeThong.Loai_1 ||
                giaTriChon == Module_HeThong.Loai_2 ||
                giaTriChon == Module_HeThong.Loai_3 ||
                giaTriChon == Module_HeThong.Loai_4 ||
                giaTriChon == DanhHieu_Loai1 ||
                giaTriChon == DanhHieu_Loai2 ||
                giaTriChon == DanhHieu_Loai3 ||
                giaTriChon == DanhHieu_Loai4 ||
                giaTriChon == Module_HeThong.PL_KHONG_PL)
            {
                return giaTriChon;
            }
            return string.Empty; // Giá trị không hợp lệ
        }
        private void DamBaoBangThongKeTonTai()
        {
            using var connection = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(_csdl4Path));
            connection.Open();
            Module_ThiDuaTapThe.DamBaoBang(connection);
        }
        private void kryptonButton_XuatTepExcel_Click(object? sender, EventArgs e)
        {
            // ================== 1. KIỂM TRA AN TOÀN ==================
            if (kryptonDataGridView1 == null ||
                kryptonDataGridView1.Columns.Count == 0 ||
                kryptonDataGridView1.Rows.Cast<DataGridViewRow>().All(r => r.IsNewRow))
            {
                KryptonMessageBox.Show(
                    "Không có dữ liệu hợp lệ để xuất Excel.",
                    "Thông báo",
                    KryptonMessageBoxButtons.OK,
                    KryptonMessageBoxIcon.Warning);
                return;
            }
            // ================== 2. THÔNG TIN CƠ BẢN ==================
            string tenDonVi = LayTenTieuDoan();
            if (string.IsNullOrWhiteSpace(tenDonVi))
                tenDonVi = "ĐƠN VỊ";
            string tenHienThi =
                char.ToUpperInvariant(tenDonVi[0]) +
                tenDonVi.Substring(1).ToLowerInvariant();
            int nam = Module_HeThong.LayNamHeThong();
            string tenFile =
                $"BẢNG THỐNG KÊ PHÂN LOẠI THI ĐUA TẬP THỂ {tenDonVi} NĂM {nam}_{DateTime.Now:HHmmss}.xlsx";
            using SaveFileDialog sfd = new()
            {
                ClientGuid = Module_HeThong.NhoThuMuc_ThiDuaTapThe,
                FileName = tenFile,
                Filter = "Excel (*.xlsx)|*.xlsx",
                AddExtension = true,
                OverwritePrompt = false
            };
            if (sfd.ShowDialog() != DialogResult.OK)
                return;
            try
            {
                using var wb = new ClosedXML.Excel.XLWorkbook();
                var ws = wb.Worksheets.Add("ThongKe");
                // ================== 3. MAP NGHIỆP VỤ (DUY NHẤT 1 CHỖ) ==================
                var mapTongKetNam = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase){
                    [Module_HeThong.Loai_1] = DanhHieu_Loai1,
                    [Module_HeThong.Loai_2] = DanhHieu_Loai2,
                    [Module_HeThong.Loai_3] = DanhHieu_Loai3,
                    [Module_HeThong.Loai_4] = DanhHieu_Loai4,
                    [Module_HeThong.PL_KHONG_PL] = string.Empty
                };
                // ================== 4. TÍNH TOÁN CỘT ==================
                var cacKy = Module_ThiDuaTapThe.CacKy;
                int soCotExcel = cacKy.Count + 1;
                string cotCuoi = XLHelper.GetColumnLetterFromNumber(soCotExcel);
                // ================== 5. TIÊU ĐỀ ==================
                var titleRange = ws.Range($"A1:{cotCuoi}1");
                titleRange.Merge();
                titleRange.Value = $"KẾT QUẢ PHÂN LOẠI TẬP THỂ {tenDonVi} NĂM {nam}";
                titleRange.Style.Font.Bold = true;
                titleRange.Style.Font.FontName = Module_HeThong.Font_Times_New_Roman;
                titleRange.Style.Font.FontSize = 14;
                titleRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                titleRange.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                // ================== 6. HEADER ==================
                ws.Cell(3, 1).Value = Module_HeThong.TieuDeCot.DonVi;
                for (int i = 0; i < cacKy.Count; i++)
                    ws.Cell(3, i + 2).Value = cacKy[i].TieuDe;
                var headerRange = ws.Range($"A3:{cotCuoi}3");
                headerRange.Style.Font.Bold = true;
                headerRange.Style.Font.FontName = Module_HeThong.Font_Times_New_Roman;
                headerRange.Style.Font.FontSize = 14;
                headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                headerRange.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                headerRange.Style.Fill.BackgroundColor = XLColor.FromArgb(217, 234, 211);
                // ================== 7. DỮ LIỆU: ĐƠN VỊ CẤP TRÊN + MỖI ĐƠN VỊ TRỰC THUỘC 1 DÒNG ==================
                int dong = 3;
                foreach (DataGridViewRow rowNguon in kryptonDataGridView1.Rows)
                {
                    if (rowNguon.IsNewRow) continue;
                    dong++;
                    bool laDonViChinh = string.IsNullOrEmpty(rowNguon.Cells[CotKhoaDonVi].Value?.ToString());
                    // Tên đơn vị trực thuộc ghi rõ như trên bảng
                    ws.Cell(dong, 1).Value = laDonViChinh ? tenHienThi : rowNguon.Cells[CotTenDonVi].Value?.ToString() ?? "";
                    if (laDonViChinh) ws.Cell(dong, 1).Style.Font.Bold = true;
                    for (int i = 0; i < cacKy.Count; i++)
                    {
                        string giaTriGoc = rowNguon.Cells[cacKy[i].Cot].Value?.ToString()?.Trim() ?? string.Empty;
                        string giaTriXuat =
                            cacKy[i].Cot == "TongKet_Nam" && mapTongKetNam.TryGetValue(giaTriGoc, out string? danhHieu)
                                ? danhHieu
                                : giaTriGoc;
                        var cell = ws.Cell(dong, i + 2);
                        cell.Value = giaTriXuat;
                        // Tô màu theo danh hiệu
                        if (giaTriXuat is DanhHieu_Loai1 or DanhHieu_Loai2)
                        {
                            cell.Style.Font.Bold = true;
                            cell.Style.Font.FontColor = XLColor.DarkGreen;
                        }
                        else if (giaTriXuat == DanhHieu_Loai4)
                        {
                            cell.Style.Font.Bold = true;
                            cell.Style.Font.FontColor = XLColor.DarkRed;
                        }
                    }
                    ws.Row(dong).Height = 36;
                }
                // ================== 8. CĂN GIỮA ==================
                var vungDuLieu = ws.Range($"A4:{cotCuoi}{dong}");
                vungDuLieu.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                vungDuLieu.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                vungDuLieu.Style.Alignment.WrapText = true;
                // ================== 9. ĐỊNH DẠNG CHUNG ==================
                var allRange = ws.Range($"A1:{cotCuoi}{dong}");
                allRange.Style.Font.FontName = Module_HeThong.Font_Times_New_Roman;
                allRange.Style.Font.FontSize = 14;
                allRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                ws.Range($"A3:{cotCuoi}{dong}").Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                ws.Columns($"A:{cotCuoi}").AdjustToContents();
                Module_BanQuyen.DongDauExcel(wb);
                // ================== 10. LƯU FILE ==================
                Module_ExcelAnToan.LuuAnToan(wb, sfd.FileName);
                Module_NhatKy.GhiNhatKy(
                     Module_TaiKhoan.TenTaiKhoan_RAM,
                     "Xuất dữ liệu Excel",
                     $"Xuất Excel thành công | {DateTime.Now:dd-MM-yyyy HH:mm:ss}");
                if (File.Exists(sfd.FileName))
                {
                    Module_XuatNhapDuLieuThiDua.MoVaChonTepTrongExplorer(sfd.FileName);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể xuất Excel.\nChi tiết: " + ex.Message,
                    Module_HeThong.TieuDe_Loi,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        private void kryptonButton1_CapNhat_Click(object? sender, EventArgs e)
        {
            string tenCot = LayTenCotTheoThang();
            string giaTri = LayGiaTriLoai();
            if (string.IsNullOrEmpty(tenCot))
            {
                MessageBox.Show("Chưa chọn tháng.");
                return;
            }
            if (comboBox1_ChonLoai.SelectedItem == null)
            {
                MessageBox.Show("Chưa chọn loại phân loại.");
                return;
            }
            if (_comboDonVi.SelectedItem is not MucDonVi donVi)
            {
                MessageBox.Show("Chưa chọn đơn vị.");
                return;
            }
            using (var cn = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(_csdl4Path)))
            {
                cn.Open();
                Module_ThiDuaTapThe.Ghi(cn, donVi.Khoa, tenCot, giaTri);
            }
            Module_NhatKy.GhiNhatKy(Module_TaiKhoan.TenTaiKhoan_RAM, "Cập nhật thi đua tập thể", $"Đơn vị: {donVi.Ten} | Cột: {tenCot} = {giaTri}");
            LoadBangThongKe();
            ChinhTieuDeBangThongKe();
            HienGiaTriDangLuu();
            CapNhatTrangThaiKetNoi();
            HienThiPhienBan();
        }
        private void ChonThangHienTaiTuDong()
        {
            // Lấy tháng hiện tại của hệ thống (1 -> 12)
            int thangHienTai = DateTime.Now.Month;
            string tenThangCanTim = $"Tháng {thangHienTai}";
            // Tìm index của "Tháng X" trong comboBox1_ChonThangCanXuat
            for (int i = 0; i < comboBox1_ChonThangCanXuat.Items.Count; i++)
            {
                string itemText = comboBox1_ChonThangCanXuat.Items[i]?.ToString() ?? string.Empty;
                if (itemText.Equals(tenThangCanTim, StringComparison.OrdinalIgnoreCase))
                {
                    comboBox1_ChonThangCanXuat.SelectedIndex = i;
                    return;
                }
            }
        }
        private void kryptonButton1_XoaTatCaDataPhanLoaiTapThe_Click(object? sender, EventArgs e)
        {
            // 1. Xác minh quyền Admin
            using (Form1_4_HeThong_XacMinhAdmin frmXacMinh = Form1_4_HeThong_XacMinhAdmin.Lay())
            {
                frmXacMinh.TopMost = true;
                frmXacMinh.StartPosition = FormStartPosition.CenterScreen;
                if (frmXacMinh.ShowDialog() != DialogResult.OK)
                    return;
            }
            // 2. Xác nhận lần cuối trước khi xóa
            DialogResult confirm = MessageBox.Show(
                "Bạn có chắc chắn muốn XÓA TOÀN BỘ dữ liệu phân loại thi đua tập thể không?\n\n" +
                "Toàn bộ dữ liệu hiện tại sẽ bị xóa và không thể hoàn tác.",
                "Xác nhận xóa toàn bộ dữ liệu",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);
            if (confirm != DialogResult.Yes)
                return;
            try
            {
                // 3. Kiểm tra CSDL
                string dbPath = _csdl4Path;
                if (string.IsNullOrWhiteSpace(dbPath))
                {
                    MessageBox.Show(
                        "Đường dẫn CSDL không hợp lệ!",
                        Module_HeThong.TieuDe_Loi,
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }
                if (!File.Exists(dbPath))
                {
                    MessageBox.Show(
                        "Không tìm thấy tệp CSDL!\n\n" + dbPath,
                        Module_HeThong.TieuDe_Loi,
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }
                // 4. Xóa dữ liệu và tạo lại bản ghi ID = 1
                using (var cn = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(dbPath)))
                {
                    cn.Open();
                    using var transaction = cn.BeginTransaction();
                    try
                    {
                        // Xóa toàn bộ dữ liệu
                        using (var cmdDelete = new SqliteCommand(
                            $"DELETE FROM {Module_CheDoDoiTuong.CBCS_PhanLoaiTapThe}",
                            cn,
                            transaction))
                        {
                            cmdDelete.ExecuteNonQuery();
                        }
                        // Tạo lại bản ghi gốc ID = 1
                        using (var cmdInsert = new SqliteCommand(
                            $"INSERT INTO {Module_CheDoDoiTuong.CBCS_PhanLoaiTapThe} (ID) VALUES (1)",
                            cn,
                            transaction))
                        {
                            cmdInsert.ExecuteNonQuery();
                        }
                        // Hoàn tất transaction
                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
                // 5. Tải lại giao diện
                LoadBangThongKe();
                ChinhTieuDeBangThongKe();
                // 6. Ghi nhật ký
                Module_NhatKy.GhiNhatKy(
                    Module_TaiKhoan.TenTaiKhoan_RAM,
                    "Xóa dữ liệu thi đua tập thể",
                    $"Xóa toàn bộ dữ liệu bảng ThongKe_PhanLoaiTapThe_CBCS và tạo lại ID=1 | " +
                    $"{DateTime.Now:dd-MM-yyyy HH:mm:ss}");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi khi xóa dữ liệu tập thể:\n\n" + ex.Message,
                    Module_HeThong.TieuDe_Loi,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}