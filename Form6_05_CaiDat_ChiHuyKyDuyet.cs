///TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026
using Krypton.Toolkit;
using Microsoft.Data.Sqlite;
using System.Data;
using System.Diagnostics;
namespace PhanMemThiDua2026
{
    //TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026
    public partial class Form6_05_CaiDat_ChiHuyKyDuyet : Form
    {
        private readonly string _csdl2Path = Module_DanduongGPS.DuongDanCSDL2;
        // 1) Ba màu viền của form lấy từ module (hết viền xanh dương)
        private readonly Color _focusColor = Module_GiaoDien_6_05_CaiDat_ChiHuyKyDuyet.MauVienChon;
        private readonly Color _hoverColor = Module_GiaoDien_6_05_CaiDat_ChiHuyKyDuyet.MauVienHover;
        private readonly Color _normalColor = Module_GiaoDien_6_05_CaiDat_ChiHuyKyDuyet.MauVienO;
        private KryptonTextBox[] hovatenTextBoxes = Array.Empty<KryptonTextBox>();
        private KryptonTextBox[] chucvuTextBoxes = Array.Empty<KryptonTextBox>();
        private KryptonTextBox[] tatCaTextBoxes = Array.Empty<KryptonTextBox>();
        private bool dangKiemTra;
        private bool daBaoLoi;
        private static readonly Font _fontGridHeader = new Font(Module_HeThong.TenFontHeThong, 10.5F, FontStyle.Bold);
        private static readonly Font _fontGridCell = new Font(Module_HeThong.TenFontHeThong, 10F, FontStyle.Regular);
        public Form6_05_CaiDat_ChiHuyKyDuyet()
        {
            InitializeComponent();
            Module_BieuTuongNut.ApDung(this);   // biểu tượng nút: Hiện đại = tự vẽ, Cổ điển = ảnh gốc nhúng trong exe
            KhoiTaoTextBox();
            GanSuKien();
            InitToolTips();
            // 2) Cuối constructor, sau InitToolTips();
            Module_GiaoDien_6_05_CaiDat_ChiHuyKyDuyet.ApDung(this);
        }
        private void Form6_05_CaiDat_ChiHuyKyDuyet_Load(object? sender, EventArgs e)
        {
            MaximizeBox = false;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterScreen;
            LoadDuLieu();
            KhoaChucVuNeuTrong();
        }
        private void KhoiTaoTextBox()
        {
            hovatenTextBoxes = new[]
            {
                Text_hovaten1, Text_hovaten2, Text_hovaten3,
                Text_hovaten4, Text_hovaten5, Text_hovaten6
            }.Where(x => x != null).ToArray();
            chucvuTextBoxes = new[]
            {
                Text_chucvu1, Text_chucvu2, Text_chucvu3,
                Text_chucvu4, Text_chucvu5, Text_chucvu6
            }.Where(x => x != null).ToArray();
            tatCaTextBoxes = hovatenTextBoxes
                .Concat(chucvuTextBoxes)
                .ToArray();
        }
        private void GanSuKien()
        {
            foreach (var tb in chucvuTextBoxes)
            {
                tb.TextChanged -= XuLyInHoaChucVu;
                tb.TextChanged += XuLyInHoaChucVu;
            }
            foreach (var tb in hovatenTextBoxes)
            {
                tb.TextChanged -= Hovaten_TextChanged;
                tb.TextChanged += Hovaten_TextChanged;
            }
            InitFocusHighlightChiHuyKyDuyet();
            kryptonButton1_Btn_Capnhat.Click -= kryptonButton1_Btn_Capnhat_Click;
            kryptonButton1_Btn_Capnhat.Click += kryptonButton1_Btn_Capnhat_Click;
        }
        // 🌟 HIỆU ỨNG VIỀN TEXTBOX (UX ENHANCEMENT)
        // 🌟 BỔ SUNG ĐOẠN NÀY: Hàm bắt sự kiện Enter
        private void TextBox_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true; // Ngăn tiếng "Ting" mặc định của Windows
                kryptonButton1_Btn_Capnhat.PerformClick(); // Tự động click nút Cập nhật
            }
        }
        private void TextBox_Enter(object? sender, EventArgs e)
        {
            if (sender is KryptonTextBox tb)
            {
                tb.StateCommon.Border.Width = 2;
                tb.StateCommon.Border.Color1 = _focusColor;
                tb.StateCommon.Border.Color2 = _focusColor;
                tb.Refresh(); // 🚀 Ép vẽ lại ngay lập tức
            }
        }
        private void TextBox_Leave(object? sender, EventArgs e)
        {
            if (sender is KryptonTextBox tb)
            {
                tb.StateCommon.Border.Width = 1;
                tb.StateCommon.Border.Color1 = _normalColor;
                tb.StateCommon.Border.Color2 = _normalColor;
                tb.Refresh();
            }
        }
        private void TextBox_MouseEnter(object? sender, EventArgs e)
        {
            if (sender is KryptonTextBox tb && !tb.Focused) // Chỉ hover khi ô đó chưa được click
            {
                tb.StateCommon.Border.Width = 1;
                tb.StateCommon.Border.Color1 = _hoverColor;
                tb.StateCommon.Border.Color2 = _hoverColor;
                tb.Refresh();
            }
        }
        private void TextBox_MouseLeave(object? sender, EventArgs e)
        {
            if (sender is KryptonTextBox tb && !tb.Focused)
            {
                tb.StateCommon.Border.Width = 1;
                tb.StateCommon.Border.Color1 = _normalColor;
                tb.StateCommon.Border.Color2 = _normalColor;
                tb.Refresh();
            }
        }
        private void LoadDuLieu()
        {
            string csdl = _csdl2Path;
            if (!System.IO.File.Exists(csdl)) return;
            // ⭐ XÁC ĐỊNH BẢNG TỰ ĐỘNG THEO PHIÊN BẢN
            bool laTanBinh = Module_TaiKhoan.LayPhienBanPhanMem().LaCheDoTanBinh();
            string tableChiHuy = Module_CheDoDoiTuong.BangChiHuyD;   // ChiHuyD / _TanBinh / _HocVien
            try
            {
                using var conn = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(csdl));
                conn.Open();
                // 🛡️ BẢO VỆ CSDL: Tự động tạo bảng nếu chưa tồn tại (chống sập khi vừa cài đặt)
                using (var cmdInit = conn.CreateCommand())
                {
                    cmdInit.CommandText = $@"CREATE TABLE IF NOT EXISTS [{tableChiHuy}] (
                                        ID INTEGER NOT NULL,
                                        HoVaTen TEXT NOT NULL,
                                        ChucVu TEXT NOT NULL,
                                        PRIMARY KEY(ID AUTOINCREMENT)
                                    );";
                    cmdInit.ExecuteNonQuery();
                }
                var dtHienThi = new DataTable();
                dtHienThi.Columns.Add("ID", typeof(int));
                dtHienThi.Columns.Add("HoVaTen", typeof(string));
                dtHienThi.Columns.Add("ChucVu", typeof(string));
                using (var cmd = conn.CreateCommand())
                {
                    // Trỏ thẳng vào biến tableChiHuy động
                    cmd.CommandText = $"SELECT ID, HoVaTen, ChucVu FROM [{tableChiHuy}] WHERE ID BETWEEN 1 AND 6 ORDER BY ID";
                    using var reader = cmd.ExecuteReader();
                    int i = 0;
                    while (reader.Read())
                    {
                        int id = reader.GetInt32(0);
                        string hoTen = GiaiMaSafe(reader["HoVaTen"]);
                        string chucVu = GiaiMaSafe(reader["ChucVu"]);
                        dtHienThi.Rows.Add(id, hoTen, chucVu);
                        if (i < hovatenTextBoxes.Length)
                        {
                            hovatenTextBoxes[i].Text = hoTen;
                            chucvuTextBoxes[i].Text = chucVu;
                        }
                        i++;
                    }
                }
                kryptonDataGridView1.DataSource = dtHienThi;
                DinhDangGrid();
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Lỗi LoadDuLieu Form 13: " + ex.Message);
            }
        }
        private async void kryptonButton1_Btn_Capnhat_Click(object? sender, EventArgs e)
        {
            if (!KiemTraHopLe()) return;
            string textBanDau = kryptonButton1_Btn_Capnhat.Values.Text;
            Image? anhBanDau = kryptonButton1_Btn_Capnhat.Values.Image;
            // ⭐ XÁC ĐỊNH BẢNG LƯU DỮ LIỆU
            bool laTanBinh = Module_TaiKhoan.LayPhienBanPhanMem().LaCheDoTanBinh();
            string tableChiHuy = Module_CheDoDoiTuong.BangChiHuyD;   // ChiHuyD / _TanBinh / _HocVien
            try
            {
                kryptonButton1_Btn_Capnhat.Enabled = false;
                kryptonButton1_Btn_Capnhat.Values.Text = "Đang lưu...";
                kryptonButton1_Btn_Capnhat.Values.Image = null;
                label13.Text = "Đang mã hóa và lưu dữ liệu...";
                label13.Visible = true;
                await Task.Delay(100);
                await Task.Run(() =>
                {
                    using var conn = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(_csdl2Path));
                    conn.Open();
                    using var tran = conn.BeginTransaction();
                    try
                    {
                        for (int i = 0; i < hovatenTextBoxes.Length; i++)
                        {
                            string hoTenRaw = hovatenTextBoxes[i].Text.Trim();
                            string chucVuRaw = chucvuTextBoxes[i].Text.Trim();
                            string hoTenMaHoa = string.IsNullOrEmpty(hoTenRaw) ? "" : Module_BaoMatAES.MaHoa(hoTenRaw);
                            string chucVuMaHoa = string.IsNullOrEmpty(chucVuRaw) ? "" : Module_BaoMatAES.MaHoa(chucVuRaw);
                            using var cmd = conn.CreateCommand();
                            cmd.Transaction = tran;
                            // Ghi đè vào đúng bảng đã chọn
                            cmd.CommandText = $"INSERT OR REPLACE INTO [{tableChiHuy}] (ID, HoVaTen, ChucVu) VALUES (@id, @hoten, @chucvu)";
                            cmd.Parameters.AddWithValue("@id", i + 1);
                            cmd.Parameters.AddWithValue("@hoten", hoTenMaHoa);
                            cmd.Parameters.AddWithValue("@chucvu", chucVuMaHoa);
                            cmd.ExecuteNonQuery();
                        }
                        tran.Commit();
                    }
                    catch { tran.Rollback(); throw; }
                });
                label13.ForeColor = Color.DarkGreen;
                label13.Text = "✔ Đã bảo mật và lưu thành công.";
                string danhXung = laTanBinh ? Module_TaiKhoan.TenTB_Hoa : "CBCS";
                Module_NhatKy.GhiNhatKy(Module_TaiKhoan.TenTaiKhoan_RAM, $"Cập nhật lãnh đạo ({danhXung})", "Thành công");
                LoadDuLieu();
            }
            catch (Exception ex)
            {
                label13.ForeColor = Color.Red;
                label13.Text = "Lỗi hệ thống!";
                MessageBox.Show("Lỗi: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                kryptonButton1_Btn_Capnhat.Values.Text = textBanDau;
                kryptonButton1_Btn_Capnhat.Values.Image = anhBanDau;
                kryptonButton1_Btn_Capnhat.Enabled = true;
            }
        }
        private void Hovaten_TextChanged(object? sender, EventArgs e)
        {
            KhoaChucVuNeuTrong();
        }
        private void XuLyInHoaChucVu(object? sender, EventArgs e)
        {
            if (sender is not KryptonTextBox tb) return;
            int pos = tb.SelectionStart;
            string text = tb.Text.ToUpperInvariant();
            if (tb.Text != text)
            {
                tb.Text = text;
                tb.SelectionStart = pos;
            }
        }
        private void KhoaChucVuNeuTrong()
        {
            for (int i = 0; i < hovatenTextBoxes.Length; i++)
            {
                bool dongTruocCoDuLieu =
                    i == 0 || !string.IsNullOrWhiteSpace(hovatenTextBoxes[i - 1].Text);
                hovatenTextBoxes[i].Enabled = dongTruocCoDuLieu;
                chucvuTextBoxes[i].TextChanged -= XuLyInHoaChucVu;
                chucvuTextBoxes[i].Enabled =
                    !string.IsNullOrWhiteSpace(hovatenTextBoxes[i].Text);
                if (!dongTruocCoDuLieu)
                {
                    hovatenTextBoxes[i].Clear();
                    chucvuTextBoxes[i].Clear();
                }
                else if (string.IsNullOrWhiteSpace(hovatenTextBoxes[i].Text))
                {
                    chucvuTextBoxes[i].Clear();
                }
                chucvuTextBoxes[i].TextChanged += XuLyInHoaChucVu;
            }
        }
        private bool KiemTraHopLe()
        {
            if (dangKiemTra) return false;
            dangKiemTra = true;
            daBaoLoi = false;
            for (int i = 0; i < hovatenTextBoxes.Length; i++)
            {
                if (!string.IsNullOrWhiteSpace(hovatenTextBoxes[i].Text) &&
                    string.IsNullOrWhiteSpace(chucvuTextBoxes[i].Text))
                {
                    if (!daBaoLoi)
                    {
                        MessageBox.Show( $"Chức vụ của {Module_HeThong.Tu_Dong_Chi} {hovatenTextBoxes[i].Text} không được để trống!", Module_HeThong.TieuDe_Loi,
                         MessageBoxButtons.OK,
                         MessageBoxIcon.Error);
                        daBaoLoi = true;
                    }
                    dangKiemTra = false;
                    return false;
                }
            }
            dangKiemTra = false;
            return true;
        }
        private void DinhDangGrid()
        {
            var grid = kryptonDataGridView1;
            // 🛑 TỐI ƯU 1: Khóa render trong lúc đang định dạng để chống chớp giật và vỡ khung
            grid.SuspendLayout();
            try
            {
                // ===== CẤU HÌNH CHUNG =====
                grid.Dock = DockStyle.Fill;
                grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                // 🛑 TỐI ƯU 2: Khóa chặt AutoSizeRowsMode về None để bảo vệ tuyệt đối thông số RowTemplate.Height
                grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
                grid.RowHeadersVisible = false;
                grid.AllowUserToAddRows = false;
                grid.AllowUserToResizeRows = false;
                grid.AllowUserToResizeColumns = false;
                grid.AllowUserToOrderColumns = false;
                grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                grid.MultiSelect = false;
                grid.ReadOnly = true;
                grid.EnableHeadersVisualStyles = false;
                // ===== THIẾT KẾ PHẲNG & HIỆN ĐẠI =====
                grid.BackgroundColor = Color.White;
                grid.BorderStyle = BorderStyle.None;
                grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
                grid.GridColor = Color.FromArgb(235, 235, 235);
                // ===== STYLE HEADER =====
                grid.ColumnHeadersHeight = 50;
                grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
                grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
                // Thay dòng: Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
                {
                    Font = _fontGridHeader,
                    Alignment = DataGridViewContentAlignment.MiddleCenter,
                    BackColor = Color.FromArgb(240, 244, 248),
                    ForeColor = Color.FromArgb(40, 40, 40),
                    SelectionBackColor = Color.FromArgb(240, 244, 248)
                };
                // ===== STYLE ROW =====
                grid.RowTemplate.Height = 30; // Chiều cao mục tiêu
                // 🛑 TỐI ƯU 3: Quét và ép lại chiều cao thực tế cho tất cả các dòng hiện có 
                // (Vì đôi khi RowTemplate chỉ ăn vào những dòng được thêm mới sau này)
                foreach (DataGridViewRow row in grid.Rows)
                {
                    row.Height = 30;
                }
                grid.DefaultCellStyle = new DataGridViewCellStyle
                {
                    Font = _fontGridCell,
                    ForeColor = Color.FromArgb(45, 45, 45),
                    Padding = new Padding(5, 0, 5, 0),
                    SelectionBackColor = Color.FromArgb(232, 244, 253),
                    SelectionForeColor = Color.FromArgb(0, 102, 204)
                };
                grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(252, 252, 252);
                // ===== CẤU HÌNH CỘT =====
                CauHinhCot("ID", "STT", 10, DataGridViewContentAlignment.MiddleCenter);
                CauHinhCot("HoVaTen", "Cấp bậc - Họ và tên chỉ huy", 45, DataGridViewContentAlignment.MiddleLeft);
                CauHinhCot("ChucVu", Module_HeThong.TieuDeCot.ChucVu, 45, DataGridViewContentAlignment.MiddleLeft);
                // ===== TẮT SORT =====
                foreach (DataGridViewColumn col in grid.Columns)
                {
                    col.SortMode = DataGridViewColumnSortMode.NotSortable;
                }
                // 3) Cuối khối try của DinhDangGrid(), sau vòng lặp tắt sort
                Module_GiaoDien_6_05_CaiDat_ChiHuyKyDuyet.StyleLuoi(grid);
            }
            finally
            {
                // Mở khóa render
                grid.ResumeLayout();
            }
        }
        private void CauHinhCot(string name, string header, int fillWeight, DataGridViewContentAlignment align)
        {
            if (kryptonDataGridView1.Columns.Contains(name))
            {
                var col = kryptonDataGridView1.Columns[name];
                col.HeaderText = header;
                col.FillWeight = fillWeight;
                col.DefaultCellStyle.Alignment = align;
            }
        }
        private void InitToolTips()
        {
            toolTip1.IsBalloon = true;
            toolTip1.ToolTipTitle = Module_HeThong.Goi_Y_Thao_Tac;
            toolTip1.ToolTipIcon = ToolTipIcon.Info;
            toolTip1.SetToolTip(
                kryptonButton1_Btn_Capnhat,
                "Cập nhật danh sách chỉ huy đơn vị");
        }
        private string GiaiMaSafe(object? value)
        {
            if (value == null || value == DBNull.Value) return string.Empty;
            string input = value.ToString() ?? "";
            if (string.IsNullOrWhiteSpace(input)) return string.Empty;
            try
            {
                string result = Module_BaoMatAES.GiaiMa(input);
                // Nếu giải mã ra rỗng (lỗi định dạng), trả về chính nó (dữ liệu thô cũ)
                return string.IsNullOrEmpty(result) ? input : result;
            }
            catch { return input; }
        }
        // 🛑 BẢO VỆ RAM KHI ĐÓNG FORM (DỌN DẸP SỰ KIỆN)
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            try
            {
                if (tatCaTextBoxes != null)
                {
                    foreach (var tb in tatCaTextBoxes)
                    {
                        if (tb == null || tb.IsDisposed) continue;
                        tb.Enter -= TextBox_Enter;
                        tb.Leave -= TextBox_Leave;
                        tb.MouseEnter -= TextBox_MouseEnter;
                        tb.MouseLeave -= TextBox_MouseLeave;
                        tb.KeyDown -= TextBox_KeyDown; // 🌟 BỔ SUNG DÒNG NÀY
                    }
                }
            }
            catch { }
            base.OnFormClosed(e);
        }
        private void InitFocusHighlightChiHuyKyDuyet()
        {
            foreach (KryptonTextBox tb in tatCaTextBoxes)
            {
                // Viền mặc định
                tb.StateCommon.Border.DrawBorders = PaletteDrawBorders.All;
                tb.StateCommon.Border.Width = 1;
                tb.StateCommon.Border.Color1 = _normalColor;
                tb.StateCommon.Border.Color2 = _normalColor;
                tb.StateCommon.Border.Rounding = 4;
                // Focus
                tb.Enter -= TextBox_Enter;
                tb.Leave -= TextBox_Leave;
                tb.Enter += TextBox_Enter;
                tb.Leave += TextBox_Leave;
                // Hover
                tb.MouseEnter -= TextBox_MouseEnter;
                tb.MouseLeave -= TextBox_MouseLeave;
                tb.MouseEnter += TextBox_MouseEnter;
                tb.MouseLeave += TextBox_MouseLeave;
            }
        }
    }
}
