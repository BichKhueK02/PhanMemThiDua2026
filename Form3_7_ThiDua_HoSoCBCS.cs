///TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026
using Microsoft.Data.Sqlite;
using System.Diagnostics;
using System.Runtime.InteropServices; // Thêm để dùng SendMessage
namespace PhanMemThiDua2026
{
    //TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026
    public partial class Form3_7_ThiDua_HoSoCBCS : Form, IHoSoDungLai
    {
        // ===== DÙNG LẠI (Module_HoSoThiDua): bấm đóng chỉ ẩn; mỗi lần mở gọi NapHoSo =====
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public bool DungLai { get; set; }
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public bool DangDungSan { get; set; }
        protected override bool ShowWithoutActivation => DangDungSan || base.ShowWithoutActivation;
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // Đang sửa tệp năm cũ: nhả tay cầm tệp (pool) khi đóng/ẩn để màn hình khác còn xóa/dọn tệp được
            if (_namTepCu > 0) SqliteConnection.ClearAllPools();
            if (Module_HoSoThiDua.XuLyDong(this, e)) return;
            base.OnFormClosing(e);
        }
        /// <summary>
        /// Nạp hồ sơ mới vào form đang giữ trong RAM (đồng bộ: đọc + giải mã chỉ vài ms) để form hiện ra đã đủ dữ liệu.
        /// <paramref name="id"/> &gt; 0: tìm theo ID (Form3_2_ThiDua_CaNhan sửa); ngược lại tìm theo Số hiệu (Form2_2_PhanLoai_DanhSach xem).
        /// </summary>
        internal void NapHoSo(int id, string soHieu, string hoTen, string donVi, string tinhTrang, bool chiXem,
            string? tepNamCu = null, int namTep = 0)
        {
            // Form dùng chung cho mọi nơi gọi: MỖI lần nạp phải đặt lại nguồn dữ liệu (mặc định = CSDL năm hiện tại)
            DatTepNamCu(string.IsNullOrEmpty(tepNamCu) || namTep <= 0 ? Module_DanduongGPS.DuongDanCSDL4 : tepNamCu,
                        string.IsNullOrEmpty(tepNamCu) ? 0 : namTep);
            ID_CBCS = id > 0 ? id : -1;
            SoHieu = soHieu ?? "";
            HoVaTen = hoTen ?? "";
            DonVi = donVi ?? "";
            TinhTrang = tinhTrang ?? "";
            IsViewOnly = chiXem;
            DialogResult = DialogResult.None;
            Text = $"Hồ sơ thi đua - {HoVaTen}";
            SuspendLayout();
            try
            {
                BindHeaderInformation();
                CapNhatNhanNamVaTinhTrang();
                XoaTrangComboBox(this);
                MoKhoaGiaoDienNhapLieu(this);
                NapDuLieu();
                ApplyViewOnlyMode();
            }
            finally { ResumeLayout(true); }
        }
        private void MoKhoaGiaoDienNhapLieu(Control parent) => DatKhoaOChon(parent, true);
        /// <summary>Khóa / mở mọi ô chọn. Ô chọn trên màn hình là OChonNhe (ComboBox thật nằm trong nó khi đã dùng tới).</summary>
        private static void DatKhoaOChon(Control parent, bool choSua)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is Module_GiaoDien_3_7_ThiDua_HoSoCBCS.OChonNhe or ComboBox) c.Enabled = choSua;
                else if (c.HasChildren) DatKhoaOChon(c, choSua);
            }
        }
        /// <summary>Tiêu đề nhóm, nhãn tháng theo năm hệ thống và dòng tình trạng công tác.</summary>
        private void CapNhatNhanNamVaTinhTrang()
        {
            var namHienTai = NamHienTaiHienThi;
            var namThiDuaTruoc = namHienTai - 1;
            groupBox1_ThongTinNamCu.Text = $"1. Thông tin thi đua năm cũ (Năm {namThiDuaTruoc})";
            groupBox2_ThongTinThiDuaKhenThuongNamHienTai.Text = $"2. Thông tin kết quả xét thi đua năm {namHienTai}";
            if (!string.IsNullOrWhiteSpace(TinhTrang) &&
                TinhTrang.Equals(Module_HeThong.TT_CHUYEN_CONG_TAC, StringComparison.OrdinalIgnoreCase))
            {
                toolStripLabel1.Text = $"Tình trạng công tác: {TinhTrang} - Đơn vị công tác cũ là {LayTenDonViHienThi(DonVi)}";
            }
            else
            {
                toolStripLabel1.Text = $"Tình trạng công tác: {TinhTrang}";
            }
            label_Thang_12_NamCu.Text = $"Tháng 12/{namThiDuaTruoc}";
            for (int i = 1; i <= 11; i++)
            {
                var labelMonth = Controls.Find($"label_Thang_{i}", true);
                if (labelMonth.Length > 0)
                    labelMonth[0].Text = $"Tháng {i}/{namHienTai}";
            }
        }
        /// <summary>Bản đồng bộ của LoadDataAsync (dùng khi nạp trước lúc Show).</summary>
        private void NapDuLieu()
        {
            try
            {
                using var cn = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(_csdl4Path));
                cn.Open();
                if (ID_CBCS > 0)
                {
                    using var cmd = new SqliteCommand($"SELECT * FROM [{BANG_THIDUA}] WHERE ID = @id", cn);
                    cmd.Parameters.AddWithValue("@id", ID_CBCS);
                    using var reader = cmd.ExecuteReader();
                    if (reader.Read()) DoDuLieuVaoComboBox(reader);
                }
                else if (!string.IsNullOrEmpty(SoHieu))
                {
                    using var cmd = new SqliteCommand($"SELECT * FROM [{BANG_THIDUA}]", cn);
                    using var reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        string dbSoHieu = GiaiMaSafe(reader["SoHieu"]?.ToString()).Trim();
                        if (string.Equals(dbSoHieu, SoHieu, StringComparison.OrdinalIgnoreCase))
                        {
                            ID_CBCS = Convert.ToInt32(reader["ID"]);
                            DoDuLieuVaoComboBox(reader);
                            return;
                        }
                    }
                    MessageBox.Show($"Chưa có kết quả thi đua của {Module_HeThong.Tu_dong_chi} mang Số hiệu: {SoHieu} trong cơ sở dữ liệu.", "Chưa có dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi Database: " + ex.Message, Module_HeThong.TieuDe_Loi, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        // Mặc định: CSDL năm hiện tại. Chế độ "tệp năm cũ" (Form3_4_ThiDua_CaNhanNamCu): trỏ sang tệp ThiDua_CBCS_Nam<N>.db, cùng cấu trúc bảng
        private string _csdl4Path = Module_DanduongGPS.DuongDanCSDL4;
        private int _namTepCu;   // > 0: đang sửa tệp năm cũ N (cột *_Nam_Cu = năm N-1, các tháng = năm N)
        /// <summary>Đặt nguồn dữ liệu: tệp năm cũ (namTep &gt; 0) hoặc CSDL năm hiện tại (namTep = 0).</summary>
        internal void DatTepNamCu(string duongDanTep, int namTep)
        {
            _csdl4Path = duongDanTep;
            _namTepCu = namTep;
        }
        private int NamHienTaiHienThi => _namTepCu > 0 ? _namTepCu : Module_HeThong.LayNamHeThong();
        // Form chỉnh sửa dữ liệu CBCS: luôn bảng thi đua của CBCS (ThiDuaThang_CBCS)
        private static string BANG_THIDUA => Module_CheDoDoiTuong.ThiDuaThang(CheDoDoiTuong.CBCS);
        // CÁC PROPERTIES GỐC CỦA BẠN
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public int ID_CBCS { get; set; } = -1; // Cố tình gán -1 để hàm LoadData biết đường rẽ nhánh tìm theo Số Hiệu
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public string HoVaTen { get; set; } = "";
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public string SoHieu { get; set; } = "";
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public string TinhTrang { get; set; } = "";
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public string DonVi { get; set; } = "";
        // 👇 BỔ SUNG CỜ ẨN NÚT CHO TÍNH NĂNG CHỈ XEM TỪ FORM 6
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public bool IsViewOnly { get; set; } = false;
        // KỸ THUẬT NGƯNG VẼ ĐỒ HỌA (CHỐNG GIẬT)
        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, Int32 wMsg, bool wParam, Int32 lParam);
        private const int WM_SETREDRAW = 11;
        public Form3_7_ThiDua_HoSoCBCS()
        {
            this.StartPosition = FormStartPosition.CenterScreen;
            this.ShowInTaskbar = false;
            InitializeComponent();
            Module_GoiY.Gan(kryptonButton1_CapNhat, "Lưu thông tin hồ sơ đã chỉnh sửa");
            Module_GiaoDien_3_7_ThiDua_HoSoCBCS.ApDung(this);
            Module_BieuTuongNut.ApDung(this);   // biểu tượng nút: Hiện đại = tự vẽ, Cổ điển = ảnh gốc nhúng trong exe
            // Module_BieuTuongNut vẽ lại ảnh nút lúc Load theo tên control ("CapNhat" => bút chì) => vẽ lại theo chữ hiện tại
            Load += (_, _) => Module_BieuTuongNut.VeLaiTheoChu(kryptonButton1_CapNhat);
            // ⭐ Bật DoubleBuffered để Form vẽ mượt hơn
            this.DoubleBuffered = true;
            // ⭐ SỬA LỖI Ở ĐÂY: Kết nối sự kiện Load để Form nhận lệnh in dữ liệu lên Label
           // this.Load += Form3_7_ThiDua_HoSoCBCS_Load;
            // Chuyển toàn bộ logic nặng sang sự kiện Shown
            this.Shown += Form3_7_ThiDua_HoSoCBCS_Shown;
        }
        // Sự kiện Load giờ chỉ làm những việc KHÔNG tốn thời gian
        private void Form3_7_ThiDua_HoSoCBCS_Load(object? sender, EventArgs e)
        {
            if (DungLai)
            {
                // Dữ liệu đã do NapHoSo đổ sẵn (hoặc form đang được dựng sẵn ngoài màn hình): không Refresh đồng bộ
                SetupFormAppearance();
                return;
            }
            // ⭐ Kỹ thuật ngưng vẽ đồ họa để tối ưu tốc độ hiển thị
            SendMessage(this.Handle, WM_SETREDRAW, false, 0);
            try
            {
                // 1. Cấu hình thuộc tính Form (UI Metadata)
                SetupFormAppearance();
                // 2. Đồng bộ dữ liệu lên nhãn hiển thị (Data Binding)
                BindHeaderInformation();
                // 3. Xử lý trạng thái công tác (Business Logic hiển thị)
                SetStatusDisplay();
                // 4. Kiểm tra quyền hạn và chế độ xem (Authorization/Mode)
                ApplyViewOnlyMode();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[Form3_7_ThiDua_HoSoCBCS Load Error] {ex.Message}");
            }
            finally
            {
                // ⭐ Bật lại vẽ đồ họa và làm mới Form
                SendMessage(this.Handle, WM_SETREDRAW, true, 0);
                this.Refresh();
            }
        }
        /// <summary>
        /// Thiết lập ngoại hình và cấu hình cơ bản cho Form
        /// </summary>
        private void SetupFormAppearance()
        {
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.AcceptButton = kryptonButton1_CapNhat;
            // Tránh việc DialogResult tự đóng form khi dùng Krypton
            try { kryptonButton1_CapNhat.DialogResult = DialogResult.None; } catch { }
        }
        /// <summary>
        /// Gán thông tin Họ tên, Số hiệu lên tiêu đề
        /// </summary>
        private void BindHeaderInformation()
        {
            label1_ID_HoVaTen.Text = $"{Module_HeThong.Tu_Dong_Chi}: {this.HoVaTen}";
            //label_ID_SoHieu.Text = $"Số hiệu CAND: {this.SoHieu}";
            label_ID_SoHieu.Text = this.SoHieu;
        }
        /// <summary>
        /// Thiết lập logic hiển thị trạng thái công tác (Mặc định: Đang công tác) Module_HeThong.TT_DANG_CONG_TAC
        /// </summary>
        private void SetStatusDisplay()
        {
            // Logic: Nếu là "Chuyển công tác" Module_HeThong.TT_CHUYEN_CONG_TAC thì hiện thông tin đơn vị cũ, ngược lại mặc định là Đang công tác
            if (!string.IsNullOrWhiteSpace(TinhTrang) &&
                TinhTrang.Equals(Module_HeThong.TT_CHUYEN_CONG_TAC, StringComparison.OrdinalIgnoreCase))
            {
                toolStripLabel1.Text = $"Tình trạng công tác: {TinhTrang} - Đơn vị công tác cũ là {LayTenDonViHienThi(DonVi)}";
            }
            else
            {
                // ⭐ Đáp ứng yêu cầu: Luôn hiển thị Module_HeThong.TT_DANG_CONG_TAC khi mở từ danh sách Form 6
                toolStripLabel1.Text = $"Tình trạng: " + Module_HeThong.TT_DANG_CONG_TAC;
            }
        }
        /// <summary>
        /// Áp dụng chế độ chỉ xem nếu được gọi từ Form 6
        /// </summary>
        private void ApplyViewOnlyMode()
        {
            if (this.IsViewOnly)
            {
                KhoaGiaoDienNhapLieu(this);
                kryptonButton1_CapNhat.Values.Text = "Đóng";
                Module_GoiY.Gan(kryptonButton1_CapNhat, "Đóng hồ sơ (chế độ chỉ xem)");
            }
            else
            {
                kryptonButton1_CapNhat.Values.Text = "Cập nhật";
                Module_GoiY.Gan(kryptonButton1_CapNhat, "Lưu thông tin hồ sơ đã chỉnh sửa");
            }
            Module_BieuTuongNut.VeLaiTheoChu(kryptonButton1_CapNhat);   // "Đóng" = dấu X, "Cập nhật" = bút chì
            kryptonButton1_CapNhat.Visible = true;
            kryptonButton1_CapNhat.Enabled = true;   // phòng trường hợp bị khóa nhầm
            kryptonButton1_CapNhat.BringToFront();
            kryptonButton1_CapNhat.Invalidate();
        }
        // 👇 HÀM BỔ SUNG ĐỂ FORM 6 "BƠM" DỮ LIỆU MỚI VÀO RAM 
        public async void CapNhatDuLieuMoi(string soHieu, string hoTen, string donVi, string tinhTrang)
        {
            // 1. Cập nhật Properties
            ID_CBCS = -1; // Reset để ép hàm Load quét tìm theo Số hiệu
            SoHieu = soHieu;
            HoVaTen = hoTen;
            DonVi = donVi;
            TinhTrang = tinhTrang;
            // 2. Cập nhật Text cơ bản trên Form
            label1_ID_HoVaTen.Text = HoVaTen;
            //label_ID_SoHieu.Text = "Số hiệu CAND: " + SoHieu;
            //this.Text = $"Hồ sơ thi đua - {HoVaTen}";// SỬA LẠI DÒNG DƯỚI ĐÂY: Bỏ chữ "Số hiệu CAND: " đi
            label_ID_SoHieu.Text = SoHieu;
            this.Text = $"Hồ sơ thi đua - {HoVaTen}";
            if (!string.IsNullOrWhiteSpace(TinhTrang) &&
                TinhTrang.Equals(Module_HeThong.TT_CHUYEN_CONG_TAC, StringComparison.OrdinalIgnoreCase))
            {
                toolStripLabel1.Text = $"Tình trạng công tác: {TinhTrang} - Đơn vị công tác cũ là {LayTenDonViHienThi(DonVi)}";
            }
            else
            {
                toolStripLabel1.Text = $"Tình trạng công tác: {TinhTrang}";
            }
            // 3. Tẩy trắng ComboBox cũ
            XoaTrangComboBox(this);
            // 4. Tải lại Data mới
            await LoadDataAsync();
            ApplyViewOnlyMode();
        }
        // CÁC HÀM TIỆN ÍCH HỖ TRỢ XỬ LÝ GIAO DIỆN HÀNG LOẠT
        private void KhoaGiaoDienNhapLieu(Control parent) => DatKhoaOChon(parent, false);
        private void XoaTrangComboBox(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is Module_GiaoDien_3_7_ThiDua_HoSoCBCS.OChonNhe o) o.Goc.Text = "";
                else if (c is ComboBox cb) cb.Text = "";
                else if (c.HasChildren) XoaTrangComboBox(c);
            }
        }
        // Hàm giải mã an toàn dùng chung cho toàn bộ Form
        public static string GiaiMaSafe(string? input)
        {
            if (string.IsNullOrWhiteSpace(input)) return "";
            try
            {
                string result = Module_BaoMatAES.GiaiMa(input);
                return string.IsNullOrWhiteSpace(result) ? input : result;
            }
            catch { return input; }
        }
        // ⭐ TỐI ƯU 1: Xử lý dữ liệu nặng ở đây. Form đã hiện lên màn hình rồi mới nạp
        private async void Form3_7_ThiDua_HoSoCBCS_Shown(object? sender, EventArgs e)
        {
            if (DungLai) return;   // NapHoSo đã nạp trước khi Show
            try
            {
                // Cho Windows 1 nhịp nghỉ nhỏ xíu (10ms) để nó vẽ xong cái vỏ Form
                await Task.Delay(10);
                // Dừng toàn bộ việc vẽ lại các thành phần con để nạp dữ liệu 1 lượt
                SendMessage(this.Handle, WM_SETREDRAW, false, 0);
                var namHienTai = NamHienTaiHienThi;
                var namThiDuaTruoc = namHienTai - 1;
                groupBox1_ThongTinNamCu.Text = $"1. Thông tin thi đua năm cũ (Năm {namThiDuaTruoc})";
                groupBox2_ThongTinThiDuaKhenThuongNamHienTai.Text = $"2. Thông tin kết quả xét thi đua năm {namHienTai}";
                if (!string.IsNullOrWhiteSpace(TinhTrang) &&
                    TinhTrang.Equals(Module_HeThong.TT_CHUYEN_CONG_TAC, StringComparison.OrdinalIgnoreCase))
                {
                    toolStripLabel1.Text = $"Tình trạng công tác: {TinhTrang} - Đơn vị công tác cũ là {LayTenDonViHienThi(DonVi)}";
                }
                else
                {
                    toolStripLabel1.Text = $"Tình trạng công tác: {TinhTrang}";
                }
                label_Thang_12_NamCu.Text = $"Tháng 12/{namThiDuaTruoc}";
                for (int i = 1; i <= 11; i++)
                {
                    var labelMonth = Controls.Find($"label_Thang_{i}", true);
                    if (labelMonth.Length > 0)
                        labelMonth[0].Text = $"Tháng {i}/{namHienTai}";
                }
                // ⭐ TỐI ƯU 2: Tải CSDL ngầm
                await LoadDataAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khởi tạo giao diện: " + ex.Message);
            }
            finally
            {
                // Cho phép Windows vẽ lại Form. Lúc này tất cả Control đã có đầy đủ data.
                SendMessage(this.Handle, WM_SETREDRAW, true, 0);
                // Áp dụng lại SAU khi đã bật vẽ để nút chắc chắn hiện
                ApplyViewOnlyMode();
                this.Refresh();
            }
        }
        private async Task LoadDataAsync()
        {
            try
            {
                using (var cn = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(_csdl4Path)))
                {
                    await cn.OpenAsync();
                    // NHÁNH 1: SỬA TỪ FORM CŨ (Đã có ID)
                    if (ID_CBCS > 0)
                    {
                        using (var cmd = new SqliteCommand($"SELECT * FROM [{BANG_THIDUA}] WHERE ID = @id", cn))
                        {
                            cmd.Parameters.AddWithValue("@id", ID_CBCS);
                            using (var reader = await cmd.ExecuteReaderAsync())
                            {
                                if (await reader.ReadAsync())
                                {
                                    DoDuLieuVaoComboBox(reader);
                                }
                            }
                        }
                    }
                    // NHÁNH 2: XEM TỪ FORM 6 (Quét tìm theo Số Hiệu)
                    else if (!string.IsNullOrEmpty(SoHieu))
                    {
                        using (var cmd = new SqliteCommand($"SELECT * FROM [{BANG_THIDUA}]", cn))
                        {
                            using (var reader = await cmd.ExecuteReaderAsync())
                            {
                                bool found = false;
                                while (await reader.ReadAsync())
                                {
                                    string dbSoHieu = GiaiMaSafe(reader["SoHieu"]?.ToString()).Trim();
                                    if (string.Equals(dbSoHieu, SoHieu, StringComparison.OrdinalIgnoreCase))
                                    {
                                        ID_CBCS = Convert.ToInt32(reader["ID"]); // Cất ID chuẩn vào túi
                                        DoDuLieuVaoComboBox(reader);
                                        found = true;
                                        break;
                                    }
                                }
                                if (!found)
                                {
                                    MessageBox.Show($"Chưa có kết quả thi đua của {Module_HeThong.Tu_dong_chi} mang Số hiệu: {SoHieu} trong cơ sở dữ liệu.", "Chưa có dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi Database: " + ex.Message, Module_HeThong.TieuDe_Loi, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        // Tách riêng hàm đổ dữ liệu để dùng chung cho cả 2 nhánh
        private void DoDuLieuVaoComboBox(SqliteDataReader reader)
        {
            comboBox_KQXepLoaiCBCS.Text = reader["KQ_XepLoaiCB_Nam_Cu"]?.ToString() ?? "";
            comboBox_QKXepLoaiThiDua.Text = reader["KQ_ThiDua_Nam_Cu"]?.ToString() ?? "";
            comboBox_KQXepLoaiDangVien.Text = reader["KQ_XepLoaiDangVien_Nam_Cu"]?.ToString() ?? "";
            var mapThang = new Dictionary<string, ComboBox>
            {
                { "Thang_12_Nam_Cu", comboBox_KQPhanLoaiThang_12_NamCu },
                { "Thang_1", comboBox_KQPhanLoaiThang_1 },
                { "Thang_2", comboBox_KQPhanLoaiThang_2 },
                { "Thang_3", comboBox_KQPhanLoaiThang_3 },
                { "Thang_4", comboBox_KQPhanLoaiThang_4 },
                { "Thang_5", comboBox_KQPhanLoaiThang_5 },
                { "Sau_Thang_Dau_Nam", comboBox_KQPhanLoai6_Thang_Dau_Nam },
                { "Thang_6", comboBox_KQPhanLoaiThang_6 },
                { "Thang_7", comboBox_KQPhanLoaiThang_7 },
                { "Thang_8", comboBox_KQPhanLoaiThang_8 },
                { "Thang_9", comboBox_KQPhanLoaiThang_9 },
                { "Thang_10", comboBox_KQPhanLoaiThang_10 },
                { "Thang_11", comboBox_KQPhanLoaiThang_11 },
                { "TongKet_Nam", comboBox_KQPhanLoaiTongKet_Nam }
            };
            foreach (var item in mapThang)
            {
                item.Value.Text = reader[item.Key]?.ToString() ?? "";
            }
        }
        // GIỮ NGUYÊN HOÀN TOÀN CÁC HÀM BÊN DƯỚI CỦA BẠN
        private void kryptonButton1_CapNhat_Click(object? sender, EventArgs e)
        {
            // Chế độ chỉ xem (từ Form 6): nút chỉ có tác dụng đóng form
            if (this.IsViewOnly)
            {
                this.Close();
                return;
            }
        try { 
            using var cn = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(_csdl4Path));
                cn.Open();
                using (var cmdCheck = new SqliteCommand($"SELECT 1 FROM [{BANG_THIDUA}] WHERE ID = @id LIMIT 1", cn))
                {
                    cmdCheck.Parameters.AddWithValue("@id", ID_CBCS);
                    if (cmdCheck.ExecuteScalar() == null)
                    {
                        MessageBox.Show("Không tìm thấy ID cần cập nhật!");
                        return;
                    }
                }
                using var cmd = new SqliteCommand($@"
                UPDATE [{BANG_THIDUA}] SET
                    [KQ_XepLoaiCB_Nam_Cu] = @cbcs,
                    [KQ_ThiDua_Nam_Cu] = @td,
                    [KQ_XepLoaiDangVien_Nam_Cu] = @dangvien,
                    [Thang_12_Nam_Cu] = @t12,
                    [Thang_1] = @t1,
                    [Thang_2] = @t2,
                    [Thang_3] = @t3,
                    [Thang_4] = @t4,
                    [Thang_5] = @t5,
                    [Sau_Thang_Dau_Nam] = @sauThang,
                    [Thang_6] = @t6,
                    [Thang_7] = @t7,
                    [Thang_8] = @t8,
                    [Thang_9] = @t9,
                    [Thang_10] = @t10,
                    [Thang_11] = @t11,
                    [TongKet_Nam] = @tongket{(_namTepCu > 0 ? ",\n                    [TS_Loai1] = @L1, [TS_Loai2] = @L2, [TS_Loai3] = @L3, [TS_Loai4] = @L4" : "")}
                WHERE ID = @id
                ", cn);
                var comboValues = new[]
                {
                    comboBox_KQXepLoaiCBCS.Text,
                    comboBox_QKXepLoaiThiDua.Text,
                    comboBox_KQXepLoaiDangVien.Text,
                    comboBox_KQPhanLoaiThang_12_NamCu.Text,
                    comboBox_KQPhanLoaiThang_1.Text,
                    comboBox_KQPhanLoaiThang_2.Text,
                    comboBox_KQPhanLoaiThang_3.Text,
                    comboBox_KQPhanLoaiThang_4.Text,
                    comboBox_KQPhanLoaiThang_5.Text,
                    comboBox_KQPhanLoai6_Thang_Dau_Nam.Text,
                    comboBox_KQPhanLoaiThang_6.Text,
                    comboBox_KQPhanLoaiThang_7.Text,
                    comboBox_KQPhanLoaiThang_8.Text,
                    comboBox_KQPhanLoaiThang_9.Text,
                    comboBox_KQPhanLoaiThang_10.Text,
                    comboBox_KQPhanLoaiThang_11.Text,
                    comboBox_KQPhanLoaiTongKet_Nam.Text
                };
                string[] paramNames =
                {
                    "@cbcs", "@td", "@dangvien",
                    "@t12", "@t1", "@t2", "@t3", "@t4", "@t5", "@sauThang",
                    "@t6", "@t7", "@t8", "@t9", "@t10", "@t11", "@tongket"
                };
                for (int i = 0; i < paramNames.Length; i++)
                {
                    cmd.Parameters.AddWithValue(paramNames[i], comboValues[i]);
                }
                cmd.Parameters.AddWithValue("@id", ID_CBCS);
                if (_namTepCu > 0)
                {
                    // Tệp năm cũ: tính lại Tổng loại 1..4 như Form3_2_ThiDua_CaNhan (đếm chữ số 1..4 trên Tháng 12 năm cũ + T1..T11 + "6 tháng",
                    // KHÔNG tính cột 6 tháng đầu năm và Tổng kết năm). Rỗng khi bằng 0.
                    int[] dem = new int[5];
                    for (int i = 0; i < comboValues.Length; i++)
                    {
                        if (i < 3 || paramNames[i] == "@sauThang" || paramNames[i] == "@tongket") continue;
                        foreach (char ch in comboValues[i] ?? "")
                            if (ch >= '1' && ch <= '4') dem[ch - '0']++;
                    }
                    for (int k = 1; k <= 4; k++)
                        cmd.Parameters.AddWithValue("@L" + k, dem[k] == 0 ? "" : dem[k].ToString());
                }
                int rows = cmd.ExecuteNonQuery();
                if (rows > 0)
                {
                    Module_NhatKy.GhiNhatKy(Module_TaiKhoan.TenTaiKhoan_RAM, "Sửa kết quả thi đua CBCS",
                        $"ID={ID_CBCS} | {HoVaTen} | Số hiệu: {SoHieu} | Đơn vị: {DonVi}");
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Không có dữ liệu nào được cập nhật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật dữ liệu: " + ex.Message);
            }
        }
        private string LayTenDonViHienThi(string donVi)
        {
            if (string.IsNullOrWhiteSpace(donVi))
                return "";
            var ch = Module_ChiHuy.DocCauHinhHienTai();
            if (!ch.LaDonViChiHuy(donVi)) return donVi;
            // Đơn vị mặc định "BCH" giữ nhãn cũ; đơn vị khác đã chọn ở Form6_2_CaiDat_DanhSachDonVi thì hiện đúng tên đó
            return ch.DonVi.Length == 0 ? "Tiểu đoàn 2 (Ban Chỉ huy D)" : ch.TenDonVi;
        }
    }
}