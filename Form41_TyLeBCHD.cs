///TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026
using Krypton.Toolkit;
using Microsoft.Data.Sqlite;
namespace PhanMemThiDua2026
{
    //TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026
    public partial class Form41_TyLeBCHD : Form
    {
        private readonly string _csdl2Path = Module_DanduongGPS.DuongDanCSDL2;
        public static event Action? OnQuyDinhBCHChanged;
        private CancellationTokenSource? _ctsLuuDuLieu;
        private static readonly object _logLock = new object();
        private System.Windows.Forms.Timer _timerThongBao;
        public Dictionary<string, string[]> DeNghiBCHMapping { get; private set; }
            = new Dictionary<string, string[]>();
        private KryptonTextBox?[,] _txtGrid = new KryptonTextBox?[4, 5];
        private readonly Module_GiaoDienForm41Web.PhanChiHuy _chiHuy;   // đơn vị chỉ huy (chỉ xem) + cách tính
        private string _donViDaLuu = "";   // đơn vị chọn ở Form20; lưu lại nguyên giá trị này
        private int _quanSoChiHuy;
        /// <summary>Báo cài đặt Ban chỉ huy đã đổi (Form20 đổi đơn vị, form này đổi cách tính) để Trang chủ tính lại.</summary>
        internal static void PhatSuKienThayDoi() => OnQuyDinhBCHChanged?.Invoke();
        private void InitTextBoxGrid()
        {
            _txtGrid = new KryptonTextBox?[4, 5]
            {
                { textBox_A1, textBox_B1, textBox_C1, textBox_D1, textBox_E1 },
                { textBox_A2, textBox_B2, textBox_C2, textBox_D2, textBox_E2 },
                { textBox_A3, textBox_B3, textBox_C3, textBox_D3, textBox_E3 },
                {
                    this.Controls.Find("textBox_A4", true).FirstOrDefault() as KryptonTextBox,
                    this.Controls.Find("textBox_B4", true).FirstOrDefault() as KryptonTextBox,
                    this.Controls.Find("textBox_C4", true).FirstOrDefault() as KryptonTextBox,
                    this.Controls.Find("textBox_D4", true).FirstOrDefault() as KryptonTextBox,
                    this.Controls.Find("textBox_E4", true).FirstOrDefault() as KryptonTextBox
                }
            };
        }
        public Form41_TyLeBCHD()
        {
            InitializeComponent();
            Module_BieuTuongNut.ApDung(this);   // biểu tượng nút: Hiện đại = tự vẽ, Cổ điển = ảnh gốc nhúng trong exe
            Module_GiaoDienForm41Web.ApDung(this);
            _chiHuy = Module_GiaoDienForm41Web.ThemPhanChiHuy(this);
            Text = "Cài đặt Ban chỉ huy";
            kryptonButton_LuuTyLeBCHE09.Values.Text = "Lưu cài đặt";
            GanSuKienChiHuy();
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            this.ShowInTaskbar = false;
            if (label1_ThongBao != null)
            {
                label1_ThongBao.Visible = false;
            }
            _timerThongBao = new System.Windows.Forms.Timer();
            _timerThongBao.Interval = 3000;
            _timerThongBao.Tick += _timerThongBao_Tick;
        }
        private void _timerThongBao_Tick(object? sender, EventArgs e)
        {
            _timerThongBao.Stop();
            if (label1_ThongBao != null)
            {
                label1_ThongBao.Visible = false;
            }
        }
        private void HienThiThongBao(string noiDung, Color mauChu)
        {
            if (label1_ThongBao == null) return;
            label1_ThongBao.AutoSize = true;
            string thoiGian = DateTime.Now.ToString("HH:mm:ss");
            label1_ThongBao.Text = $"[{thoiGian}] {noiDung}";
            label1_ThongBao.ForeColor = mauChu;
            label1_ThongBao.Visible = true;
            label1_ThongBao.BringToFront();
            label1_ThongBao.Refresh();
            _timerThongBao.Stop();
            _timerThongBao.Start();
        }
        private async void Form41_TyLeBCHD_Load(object? sender, EventArgs e)
        {
            InitTextBoxGrid();
            GanSuKienFocusTextBox();
            InitToolTips();
            SetupStatusStrip();
            kryptonButton_LuuTyLeBCHE09.Enabled = false;   // nạp xong mới cho lưu, tránh ghi đè bằng ô trống
            await LoadQuyDinhTyLeBCHAsync();
            bool daNap = await LoadCauHinhChiHuyAsync();
            if (!IsDisposed && !Disposing) kryptonButton_LuuTyLeBCHE09.Enabled = daNap;
        }
        private void GanSuKienChiHuy()
        {
            _chiHuy.RdoTyLe.Checked = true;
            _chiHuy.RdoSoLuong.CheckedChanged += (_, _) => _chiHuy.HienCachTinh(_chiHuy.RdoSoLuong.Checked);
            foreach (var o in _chiHuy.TxtSo)
            {
                o.TextChanged += (_, _) => CapNhatTongSoLuong();
                o.KeyPress += (_, e) => e.Handled = !char.IsControl(e.KeyChar) && !char.IsAsciiDigit(e.KeyChar);
            }
        }
        // Đơn vị đã chọn ở Form20 + quân số của đơn vị đó trong danh sách CBCS
        private async Task<bool> LoadCauHinhChiHuyAsync()
        {
            try
            {
                var (cauHinh, quanSo) = await Task.Run(() =>
                {
                    using var conn = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(_csdl2Path, chiDoc: true));
                    conn.Open();
                    var ch = Module_ChiHuy.DocCauHinh(conn);
                    int n = Module_ChiHuy.DemQuanSoTheoDonVi(conn).Where(x => ch.LaDonViChiHuy(x.Key)).Sum(x => x.Value);
                    return (ch, n);
                });
                if (IsDisposed || Disposing) return false;
                _donViDaLuu = cauHinh.DonVi;
                _quanSoChiHuy = quanSo;
                int[] so = { cauHinh.SoLoai1, cauHinh.SoLoai2, cauHinh.SoLoai3 };
                bool daCoSo = so.Sum() > 0;
                for (int i = 0; i < so.Length; i++) _chiHuy.TxtSo[i].Text = daCoSo ? so[i].ToString() : "";
                bool soLuong = cauHinh.Cach == Module_ChiHuy.CachTinh.SoLuong;
                _chiHuy.RdoSoLuong.Checked = soLuong;
                _chiHuy.RdoTyLe.Checked = !soLuong;
                _chiHuy.HienCachTinh(soLuong);
                _chiHuy.LblDonVi.Text = cauHinh.TenDonVi;
                CapNhatThongTinQuanSo();
                return true;
            }
            catch (Exception ex)
            {
                if (!IsDisposed && !Disposing)
                    MessageBox.Show("Lỗi khi tải cài đặt đơn vị Ban chỉ huy:\n" + ex.Message, Module_HeThong.TieuDe_Loi, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
        private void CapNhatThongTinQuanSo()
        {
            int n = _quanSoChiHuy;
            _chiHuy.LblQuanSo.Text = (n > 0 ? $"{n} đồng chí" : "Chưa có ai") + " (đổi ở Danh sách đơn vị)";
            _chiHuy.LblQuanSo.ForeColor = n > 0 ? Color.DarkGreen : Color.DarkOrange;
            CapNhatTongSoLuong();
        }
        private void CapNhatTongSoLuong()
        {
            int tong = _chiHuy.TxtSo.Sum(o => int.TryParse(o.Text.Trim(), out int v) ? Math.Max(0, v) : 0);
            int n = _quanSoChiHuy;
            bool vuot = tong > n;
            _chiHuy.LblTong.Text = $"Tổng: {tong} / {n} đồng chí" + (vuot ? " (vượt quân số, sẽ không xuất được trình ký)" : "");
            _chiHuy.LblTong.ForeColor = vuot ? Color.Firebrick : Color.DimGray;
        }
        /// <summary>Kiểm tra dữ liệu trên form; null = chưa hợp lệ hoặc người dùng không muốn lưu (đã báo lý do).</summary>
        private Module_ChiHuy.CauHinh? LayCauHinhTuForm()
        {
            static Module_ChiHuy.CauHinh? Bao(string noiDung)
            {
                MessageBox.Show(noiDung, "Cài đặt Ban chỉ huy", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }
            bool soLuong = _chiHuy.RdoSoLuong.Checked;
            var so = new int[3];
            for (int i = 0; i < so.Length; i++)
            {
                string chu = _chiHuy.TxtSo[i].Text.Trim();
                if (chu.Length == 0) continue;   // để trống = 0 đồng chí
                if (!int.TryParse(chu, out so[i]) || so[i] < 0)
                {
                    if (soLuong) return Bao($"Số lượng Loại {i + 1} phải là số nguyên từ 0 trở lên.");
                    so[i] = 0;
                }
            }
            if (soLuong)
            {
                int tong = so.Sum();
                if (tong == 0) return Bao("Vui lòng nhập số lượng Ban chỉ huy đạt Loại 1, Loại 2, Loại 3.");
                if (tong > _quanSoChiHuy && MessageBox.Show(
                        $"Tổng số đã nhập là {tong} đồng chí, lớn hơn quân số đơn vị trong danh sách ({_quanSoChiHuy} đồng chí).\n" +
                        "Khi xuất trình ký, phần mềm sẽ từ chối cho đến khi tổng số không vượt quân số.\n\nBạn vẫn muốn lưu?",
                        "Cài đặt Ban chỉ huy", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return null;
            }
            return new Module_ChiHuy.CauHinh
            {
                DonVi = _donViDaLuu,
                Cach = soLuong ? Module_ChiHuy.CachTinh.SoLuong : Module_ChiHuy.CachTinh.TyLe,
                SoLoai1 = so[0],
                SoLoai2 = so[1],
                SoLoai3 = so[2]
            };
        }
        private void SetupStatusStrip()
        {
            try
            {
                statusStrip1.SizingGrip = false;
                statusStrip1.AutoSize = false;
                toolStripStatusLabel1.Text = $"Phiên bản: {Module_PhienBan.SoftwareVersion}";
                toolStripStatusLabel1.Alignment = ToolStripItemAlignment.Left;
                toolStripStatusLabel2.Text = Module_PhienBan.NgayThangNamCapNhat;
                toolStripStatusLabel2.Alignment = ToolStripItemAlignment.Right;
                var springLabel = new ToolStripStatusLabel { Spring = true };
                statusStrip1.SuspendLayout();
                statusStrip1.Items.Clear();
                statusStrip1.Items.Add(toolStripStatusLabel1);
                statusStrip1.Items.Add(springLabel);
                statusStrip1.Items.Add(toolStripStatusLabel2);
                statusStrip1.ResumeLayout();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Lỗi SetupStatusStrip: " + ex.Message);
            }
        }
        private void InitToolTips()
        {
            toolTip1.IsBalloon = true;
            toolTip1.ToolTipTitle = Module_HeThong.Thao_Tac;
            toolTip1.ToolTipIcon = ToolTipIcon.Info;
            if (kryptonButton_LuuTyLeBCHE09 != null)
            {
                toolTip1.SetToolTip(kryptonButton_LuuTyLeBCHE09, "Lưu cách tính chỉ tiêu Ban chỉ huy");
            }
        }  
        // LOAD DỮ LIỆU: Bỏ hoàn toàn ký tự % khi nạp lên giao diện TextBox
        private async Task LoadQuyDinhTyLeBCHAsync()
        {
            if (string.IsNullOrWhiteSpace(_csdl2Path) || !File.Exists(_csdl2Path)) return;
            try
            {
                using var conn = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(_csdl2Path));
                await conn.OpenAsync();
                DeNghiBCHMapping.Clear();
                int rows = _txtGrid.GetLength(0);
                int cols = _txtGrid.GetLength(1);
                for (int id = 1; id <= rows; id++)
                {
                    string[] values = new string[cols];
                    using var cmd = conn.CreateCommand();
                    cmd.CommandText = @"SELECT Loai_1, Loai_2, Loai_3, Loai_4, Khong_PL 
                                        FROM QuyDinhTyLe_BCH_CBCS WHERE ID=@id";
                    cmd.Parameters.AddWithValue("@id", id);
                    using var reader = await cmd.ExecuteReaderAsync();
                    if (await reader.ReadAsync())
                    {
                        for (int i = 0; i < cols; i++)
                        {
                            // Đọc chuỗi và loại bỏ ký tự % ngay lập tức nếu CSDL lỡ có lưu trước đó
                            string val = reader.IsDBNull(i) ? "0" : reader.GetString(i).Replace("%", "").Trim();
                            values[i] = val;
                            if (_txtGrid[id - 1, i] != null)
                            {
                                _txtGrid[id - 1, i]!.Text = val;
                            }
                        }
                    }
                    DeNghiBCHMapping[$"Loại {id}"] = values;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu tỷ lệ BCH!", Module_HeThong.TieuDe_Loi, MessageBoxButtons.OK, MessageBoxIcon.Error);
                Console.WriteLine(ex);
            }
        }
        // SAVE DỮ LIỆU: Lưu số thuần túy vào TEXT CSDL (Không chèn thêm đuôi %)
        private async Task SaveQuyDinhTyLeBCHAsync(Module_ChiHuy.CauHinh cauHinh, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(_csdl2Path) || !File.Exists(_csdl2Path)) return;
            using var conn = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(_csdl2Path));
            await conn.OpenAsync(ct);
            using var tran = conn.BeginTransaction();
            try
            {
                int rows = _txtGrid.GetLength(0);
                int cols = _txtGrid.GetLength(1);
                var tempMapping = new Dictionary<string, string[]>();
                using var cmd = conn.CreateCommand();
                cmd.Transaction = tran;
                cmd.CommandText = @"UPDATE QuyDinhTyLe_BCH_CBCS 
                                    SET Loai_1=@l1, Loai_2=@l2, Loai_3=@l3, Loai_4=@l4, Khong_PL=@kpl
                                    WHERE ID=@id";
                cmd.Parameters.Add("@l1", SqliteType.Text);
                cmd.Parameters.Add("@l2", SqliteType.Text);
                cmd.Parameters.Add("@l3", SqliteType.Text);
                cmd.Parameters.Add("@l4", SqliteType.Text);
                cmd.Parameters.Add("@kpl", SqliteType.Text);
                cmd.Parameters.Add("@id", SqliteType.Integer);
                const int COL_LOAI1 = 0;
                const int COL_LOAI2 = 1;
                const int COL_LOAI3 = 2;
                const int COL_LOAI4 = 3;
                const int COL_KHONGPL = 4;
                for (int id = 1; id <= rows; id++)
                {
                    ct.ThrowIfCancellationRequested();
                    string[] values = new string[cols];
                    for (int i = 0; i < cols; i++)
                    {
                        // Lấy chuỗi thô người dùng nhập, xóa sạch mọi ký tự % nếu họ vô tình gõ vào
                        string txtVal = _txtGrid[id - 1, i]?.Text?.Replace("%", "").Trim() ?? "0";
                        // Giới hạn giá trị nhập an toàn từ 0 đến 100
                        if (int.TryParse(txtVal, out int num))
                        {
                            txtVal = Math.Clamp(num, 0, 100).ToString();
                        }
                        else
                        {
                            txtVal = "0"; // Mặc định về 0 nếu nhập chữ lỗi
                        }
                        values[i] = txtVal;
                    }
                    cmd.Parameters["@l1"].Value = values[COL_LOAI1];
                    cmd.Parameters["@l2"].Value = values[COL_LOAI2];
                    cmd.Parameters["@l3"].Value = values[COL_LOAI3];
                    cmd.Parameters["@l4"].Value = values[COL_LOAI4];
                    cmd.Parameters["@kpl"].Value = values[COL_KHONGPL];
                    cmd.Parameters["@id"].Value = id;
                    await cmd.ExecuteNonQueryAsync(ct);
                    tempMapping[$"Loại {id}"] = values;
                }
                Module_ChiHuy.GhiCauHinh(conn, tran, cauHinh);   // cùng một giao dịch với bảng tỷ lệ
                tran.Commit();
                DeNghiBCHMapping = tempMapping;
            }
            catch (OperationCanceledException)
            {
                tran.Rollback();
            }
            catch (Exception ex)
            {
                tran.Rollback();
                string logPath = Path.Combine(Application.StartupPath, "LoiHeThong.txt");
                string noiDungLoi = $"[{DateTime.Now:dd/MM/yyyy HH:mm:ss}] Lỗi lưu cấu hình BCH Form41: {ex.Message}{Environment.NewLine}";
                try
                {
                    lock (_logLock)
                    {
                        File.AppendAllText(logPath, noiDungLoi);
                    }
                }
                catch { }
                throw;
            }
        }
        private async void kryptonButton_LuuTyLeBCHE09_Click(object? sender, EventArgs e)
        {
            if (!kryptonButton_LuuTyLeBCHE09.Enabled || IsDisposed || Disposing)
                return;
            var cauHinh = LayCauHinhTuForm();
            if (cauHinh == null) return;
            // Hủy và dọn dẹp CancellationTokenSource cũ nếu có
            _ctsLuuDuLieu?.Cancel();
            _ctsLuuDuLieu?.Dispose();
            _ctsLuuDuLieu = new CancellationTokenSource();
            var token = _ctsLuuDuLieu.Token;
            string textBanDau = kryptonButton_LuuTyLeBCHE09.Values.Text;
            Image? anhBanDau = kryptonButton_LuuTyLeBCHE09.Values.Image;
            try
            {
                // 1. Cập nhật trạng thái nút (Khóa tương tác chống bấm đúp)
                kryptonButton_LuuTyLeBCHE09.Enabled = false;
                kryptonButton_LuuTyLeBCHE09.Values.Text = "Đang lưu...";
                kryptonButton_LuuTyLeBCHE09.Values.Image = null;
                HienThiThongBao("Hệ thống đang lưu cài đặt Ban chỉ huy...", Color.Black);
                // 2. Thực thi lưu CSDL bất đồng bộ
                await SaveQuyDinhTyLeBCHAsync(cauHinh, token);
                token.ThrowIfCancellationRequested();
                if (IsDisposed || Disposing)
                    return;
                // 3. Phát Event thông báo thay đổi dữ liệu
                PhatSuKienThayDoi();
                const string thongBaoThanhCong = "Đã lưu cài đặt Ban chỉ huy thành công!";
                HienThiThongBao("✔ " + thongBaoThanhCong, Color.DarkGreen);
                // 4. Ghi Nhật ký hệ thống (Audit Log)
                Module_NhatKy.GhiNhatKy(Module_TaiKhoan.TenTaiKhoan_RAM, thongBaoThanhCong, $"Thành công. Thời gian: {DateTime.Now:dd-MM-yyyy HH:mm:ss}");
                // 5. Trì hoãn 300ms để người dùng kịp nhìn thông báo thành công trước khi đóng Form
                await Task.Delay(300, token);
                if (!IsDisposed && !Disposing)
                {
                    Close();
                }
            }
            catch (OperationCanceledException)
            {
                // Tác vụ bị hủy chủ động — Không xử lý lỗi UI
            }
            catch (Exception ex)
            {
                if (IsDisposed || Disposing)
                    return;
                HienThiThongBao("✘ Lỗi lưu cài đặt Ban chỉ huy!", Color.Red);
                MessageBox.Show(
                    $"Đã xảy ra lỗi khi lưu dữ liệu vào CSDL:\n\n{ex.Message}",
                    "Lỗi hệ thống",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                // Restore trạng thái nút bấm nếu Form chưa bị đóng (Trường hợp lưu thất bại)
                if (!IsDisposed && !Disposing && kryptonButton_LuuTyLeBCHE09 != null && !kryptonButton_LuuTyLeBCHE09.IsDisposed)
                {
                    kryptonButton_LuuTyLeBCHE09.Values.Text = textBanDau;
                    kryptonButton_LuuTyLeBCHE09.Values.Image = anhBanDau;
                    kryptonButton_LuuTyLeBCHE09.Enabled = true;
                }
            }
        }
        private void TextBox_Enter(object? sender, EventArgs e)
        {
            if (sender is not KryptonTextBox tb) return;
            Module_GiaoDienForm41Web.VienFocus(tb, true);
        }
        private void TextBox_Leave(object? sender, EventArgs e)
        {
            if (sender is not KryptonTextBox tb) return;
            Module_GiaoDienForm41Web.VienFocus(tb, false);
        }
        private void GanSuKienFocusTextBox()
        {
            foreach (Control ctrl in this.Controls)
            {
                GanDeQuyTextBox(ctrl);
            }
        }
        private void GanDeQuyTextBox(Control parent)
        {
            foreach (Control ctrl in parent.Controls)
            {
                if (ctrl is KryptonTextBox tb)
                {
                    tb.Enter += TextBox_Enter;
                    tb.Leave += TextBox_Leave;
                }
                if (ctrl.HasChildren)
                    GanDeQuyTextBox(ctrl);
            }
        }
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _ctsLuuDuLieu?.Cancel();
            _ctsLuuDuLieu?.Dispose();
            _timerThongBao?.Stop();
            _timerThongBao?.Dispose();
            base.OnFormClosed(e);
        }
    }
}
