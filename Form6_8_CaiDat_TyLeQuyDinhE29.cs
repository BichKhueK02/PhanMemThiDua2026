///TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026
using Krypton.Toolkit;
using Microsoft.Data.Sqlite;
using System.Data;          // Cho CommandBehavior
using System.Diagnostics;   // Cho Debug.WriteLine
namespace PhanMemThiDua2026
{
    //TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026
    public partial class Form6_8_CaiDat_TyLeQuyDinhE29 : Form
    {
        private readonly string _csdl2Path = Module_DanduongGPS.DuongDanCSDL2;
        //private readonly Color _focusColor = Color.FromArgb(0, 120, 215); // xanh chuẩn Win
        //private readonly Color _normalColor = Color.FromArgb(200, 200, 200);
        public static event Action? OnQuyDinhChanged;
        // 1. Thêm biến Timer để quản lý thông báo
        private CancellationTokenSource? _ctsLuuDuLieu;
        private static readonly object _logLock = new object(); // Dùng cho việc khóa file log
        private System.Windows.Forms.Timer _timerThongBao;
        public Dictionary<string, int[]> DeNghiMapping { get; private set; }
            = new Dictionary<string, int[]>();
        private KryptonTextBox[,] _txtGrid = null!;
        // Chế độ lúc mở form (form bị hủy và dựng lại khi đổi chế độ)
        private readonly CheDoDoiTuong _cheDo = Module_CheDoDoiTuong.Hien;
        // Chỉ Tân binh / Học viên: chọn cách tính + bảng nhập số lượng (null ở CBCS)
        private readonly Module_GiaoDien_6_8_CaiDat_TyLeQuyDinhE29.PhanSoLuong? _soLuong;
        private int _quanSoXet = -1;   // tổng quân số trừ Loại 4, Không PL (-1 = chưa đếm được)
        private void GanSuKienSoLuong()
        {
            if (_soLuong == null) return;
            _soLuong.RdoTyLe.Checked = true;
            _soLuong.HienCachTinh(false);
            _soLuong.RdoSoLuong.CheckedChanged += (_, _) => _soLuong.HienCachTinh(_soLuong.RdoSoLuong.Checked);
            foreach (var o in _soLuong.TxtSo)
            {
                o.TextChanged += (_, _) => CapNhatTongSoLuong();
                o.KeyPress += (_, e) => e.Handled = !char.IsControl(e.KeyChar) && !char.IsAsciiDigit(e.KeyChar);
            }
        }
        /// <summary>Nạp cách tính đã lưu + quân số xét hiện tại. false = lỗi (đã báo), không cho lưu để tránh ghi đè.</summary>
        private async Task<bool> NapCachTinhAsync()
        {
            if (_soLuong == null) return true;
            try
            {
                var cheDo = _cheDo;
                string db = _csdl2Path;
                var (ch, quanSo) = await Task.Run(() =>
                {
                    using var conn = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(db, chiDoc: true));
                    conn.Open();
                    var c = Module_ChiTieuSoLuong.Doc(conn, cheDo);
                    int n = -1;
                    try
                    {
                        var anh = Module_ThongKeQuanSo.Lay(conn, db, cheDo);
                        n = anh.DonVi.Count > 0 ? Math.Max(0, anh.Tong.TongQS - anh.Tong.Loai4 - anh.Tong.KhongPL) : 0;
                    }
                    catch (Exception ex) { Debug.WriteLine("[Form6_8] Đếm quân số: " + ex.Message); }
                    return (c, n);
                });
                if (IsDisposed || Disposing) return false;
                _quanSoXet = quanSo;
                int[] so = { ch.SoLoai1, ch.SoLoai2, ch.SoLoai3 };
                bool daCoSo = ch.Tong > 0;
                for (int i = 0; i < so.Length; i++) _soLuong.TxtSo[i].Text = daCoSo ? so[i].ToString() : "";
                _soLuong.RdoSoLuong.Checked = ch.TheoSoLuong;
                _soLuong.RdoTyLe.Checked = !ch.TheoSoLuong;
                _soLuong.HienCachTinh(ch.TheoSoLuong);
                CapNhatTongSoLuong();
                return true;
            }
            catch (Exception ex)
            {
                if (!IsDisposed && !Disposing)
                    MessageBox.Show("Lỗi khi tải cách tính chỉ tiêu:\n" + ex.Message, Module_HeThong.TieuDe_Loi, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
        private void CapNhatTongSoLuong()
        {
            if (_soLuong == null) return;
            int tong = _soLuong.TxtSo.Sum(o => int.TryParse(o.Text.Trim(), out int v) ? Math.Max(0, v) : 0);
            int n = _quanSoXet;
            bool lech = n >= 0 && tong != n;
            _soLuong.LblTong.Text = n < 0
                ? $"Tổng: {tong} đồng chí"
                : $"Tổng: {tong} / {n} đồng chí đủ điều kiện xét (tổng quân số trừ {Module_HeThong.Loai_4}, {Module_HeThong.PL_KHONG_PL})" +
                  (lech ? (tong > n ? " - đang vượt" : " - đang thiếu") : "");
            _soLuong.LblTong.ForeColor = lech ? Color.DarkOrange : Color.DimGray;
        }
        /// <summary>Cách tính trên form; null = chưa hợp lệ hoặc người dùng không muốn lưu (đã báo lý do). CBCS => default (không ghi).</summary>
        private Module_ChiTieuSoLuong.CauHinh? LayCachTinhTuForm()
        {
            if (_soLuong == null) return default(Module_ChiTieuSoLuong.CauHinh);
            const string tieuDe = "Cách tính chỉ tiêu";
            bool soLuong = _soLuong.RdoSoLuong.Checked;
            var so = new int[3];
            for (int i = 0; i < so.Length; i++)
            {
                string chu = _soLuong.TxtSo[i].Text.Trim();
                if (chu.Length == 0) continue;   // để trống = 0 đồng chí
                if (!int.TryParse(chu, out so[i]) || so[i] < 0)
                {
                    if (!soLuong) { so[i] = 0; continue; }
                    MessageBox.Show($"Số lượng dòng {i + 1} phải là số nguyên từ 0 trở lên.", tieuDe, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return null;
                }
            }
            if (soLuong)
            {
                int tong = so.Sum();
                if (tong == 0)
                {
                    MessageBox.Show($"Vui lòng nhập số lượng {Module_HeThong.Loai_1}, {Module_HeThong.Loai_2}, {Module_HeThong.Loai_3}.", tieuDe, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return null;
                }
                // Lệch quân số chỉ cảnh báo (danh sách có thể chưa nhập xong), không chặn
                if (_quanSoXet >= 0 && tong != _quanSoXet && MessageBox.Show(
                        $"Tổng số đã nhập là {tong} đồng chí, trong khi danh sách hiện có {_quanSoXet} đồng chí đủ điều kiện xét " +
                        $"(tổng quân số trừ {Module_HeThong.Loai_4}, {Module_HeThong.PL_KHONG_PL}).\n\n" +
                        "Trang chủ sẽ báo \"Chưa đạt\" cho đến khi số phân loại khớp chỉ tiêu.\n\nBạn vẫn muốn lưu?",
                        tieuDe, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return null;
            }
            return new Module_ChiTieuSoLuong.CauHinh(soLuong, so[0], so[1], so[2]);
        }
        private void InitTextBoxGrid()
        {
            // Cấu trúc: _txtGrid[row, column]
            _txtGrid = new KryptonTextBox[3, 5]
            {
        { textBox_A1, textBox_B1, textBox_C1, textBox_D1, textBox_E1 },
        { textBox_A2, textBox_B2, textBox_C2, textBox_D2, textBox_E2 },
        { textBox_A3, textBox_B3, textBox_C3, textBox_D3, textBox_E3 }
            };
        }
        public Form6_8_CaiDat_TyLeQuyDinhE29()
        {
            InitializeComponent();
            Module_BieuTuongNut.ApDung(this);   // biểu tượng nút: Hiện đại = tự vẽ, Cổ điển = ảnh gốc nhúng trong exe
            Module_GiaoDien_6_8_CaiDat_TyLeQuyDinhE29.ApDung(this);
            // Tân binh / Học viên: chọn tính chỉ tiêu theo tỷ lệ % hoặc theo số lượng cụ thể (CBCS giữ nguyên chỉ có tỷ lệ %)
            if (Module_ChiTieuSoLuong.CoLuaChon(_cheDo))
            {
                _soLuong = Module_GiaoDien_6_8_CaiDat_TyLeQuyDinhE29.ThemPhanSoLuong(this);
                GanSuKienSoLuong();
            }
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            this.ShowInTaskbar = false;
            // 2. Cấu hình Label và Timer ban đầu
            if (label1_ThongBao != null)
            {
                label1_ThongBao.Visible = false; // Ẩn label lúc mới mở
            }
            _timerThongBao = new System.Windows.Forms.Timer();
            _timerThongBao.Interval = 3000; // Hiển thị trong 3 giây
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
        // ĐÃ NÂNG CẤP: Thêm tham số Color để hỗ trợ hiện nhiều loại thông báo
        private void HienThiThongBao(string noiDung, Color mauChu)
            => Module_HamDungChung.HienThongBaoCoGio(label1_ThongBao, _timerThongBao, noiDung, mauChu);
        private async void Form6_8_CaiDat_TyLeQuyDinhE29_Load(object? sender, EventArgs e)
        {
            InitTextBoxGrid(); // khởi tạo mảng TextBox trước
            if (_soLuong != null) kryptonButton_LuuTyLeBCHE09.Enabled = false;   // nạp xong cách tính mới cho lưu, tránh ghi đè bằng ô trống
            await LoadQuyDinhTyLeAsync(); // gọi hàm async
            if (_soLuong != null)
            {
                bool daNap = await NapCachTinhAsync();
                if (IsDisposed || Disposing) return;
                kryptonButton_LuuTyLeBCHE09.Enabled = daNap;
            }
            GanSuKienFocusTextBox();
            DoiTenGroupBox();
            _soLuong?.HienCachTinh(_soLuong.RdoSoLuong.Checked);   // DoiTenGroupBox vừa đặt lại tiêu đề thẻ
            InitToolTips();
            SetupStatusStrip();
        }
        // Nhớ gọi hàm này trong Constructor (Public Form...) ngay dưới InitializeComponent()
        private void SetupStatusStrip()
            => Module_HamDungChung.CauHinhThanhPhienBan(statusStrip1, toolStripStatusLabel1, toolStripStatusLabel2);
        private void InitToolTips()
        {
            // Cấu hình chung
            toolTip1.IsBalloon = true;
            toolTip1.ToolTipTitle = Module_HeThong.Thao_Tac;
            toolTip1.ToolTipIcon = ToolTipIcon.Info;
            // Gán ToolTip
            if (kryptonButton_LuuTyLeBCHE09 != null)
            {
                toolTip1.SetToolTip(kryptonButton_LuuTyLeBCHE09, "Lưu quy định tỷ lệ vào cơ sở dữ liệu");
            }
        }
        // THÊM: BIẾN ĐỂ XÁC ĐỊNH BẢNG THEO CHẾ ĐỘ (TÂN BINH / CBCS)    
        private string TenBangHienTai
        {
            get
            {
                return Module_CheDoDoiTuong.BangQuyDinhTyLe;   // QuyDinhTyLe / _TanBinh / _HocVien
            }
        }
        private static readonly string[] CotDuLieuTyLe = { "Loai_1", "Loai_2", "Loai_3", "Loai_4", "Khong_PL" };
        private static readonly System.Text.RegularExpressions.Regex QuyTacTenBangHopLe =
            new(@"^[A-Za-z0-9_]+$", System.Text.RegularExpressions.RegexOptions.Compiled);
        /// <summary>
        /// Tải quy định tỷ lệ phân loại tập thể từ CSDL2 lên lưới nhập liệu (_txtGrid).
        /// Tự động khởi tạo bảng + dữ liệu mặc định nếu chưa tồn tại.
        /// An toàn giao dịch (transaction), chống SQL Injection, và tối ưu 1 lần truy vấn duy nhất.
        /// </summary>
        private async Task LoadQuyDinhTyLeAsync(CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(_csdl2Path) || !File.Exists(_csdl2Path))
                return;
            string tableName = TenBangHienTai;
            // ⭐ CHỐNG SQL INJECTION QUA TÊN BẢNG (tên bảng không thể tham số hóa trong SQL)
            if (!QuyTacTenBangHopLe.IsMatch(tableName))
            {
                Debug.WriteLine($"[LoadQuyDinhTyLeAsync] Tên bảng không hợp lệ: '{tableName}'");
                MessageBox.Show("Tên bảng dữ liệu không hợp lệ, không thể tải quy định tỷ lệ.",
                    "Lỗi cấu hình", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (_txtGrid == null || _txtGrid.GetLength(1) != CotDuLieuTyLe.Length)
            {
                Debug.WriteLine("[LoadQuyDinhTyLeAsync] Lưới _txtGrid chưa khởi tạo hoặc sai số cột.");
                return;
            }
            try
            {
                await using var conn = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(_csdl2Path));
                await conn.OpenAsync(cancellationToken);
                // 🌟 GỘP TẠO BẢNG + ĐỌC DỮ LIỆU TRONG 1 TRANSACTION DUY NHẤT
                // -> Đảm bảo tính toàn vẹn: nếu lỗi giữa chừng, không để lại trạng thái nửa vời
                await using var transaction = (SqliteTransaction)await conn.BeginTransactionAsync(cancellationToken);
                try
                {
                    await TaoBangQuyDinhTyLeNeuChuaCoAsync(conn, transaction, tableName, cancellationToken);
                    int soHang = _txtGrid.GetLength(0);
                    var duLieuDoc = await DocDuLieuTyLeAsync(conn, transaction, tableName, soHang, cancellationToken);
                    await transaction.CommitAsync(cancellationToken);
                    // ⭐ CHỈ CẬP NHẬT UI SAU KHI ĐỌC + COMMIT THÀNH CÔNG HOÀN TOÀN
                    ApDungDuLieuTyLeLenGiaoDien(duLieuDoc, soHang);
                }
                catch
                {
                    await transaction.RollbackAsync(cancellationToken);
                    throw;
                }
            }
            catch (OperationCanceledException)
            {
                Debug.WriteLine("[LoadQuyDinhTyLeAsync] Thao tác bị hủy.");
            }
            catch (SqliteException sqlEx)
            {
                Debug.WriteLine("[LoadQuyDinhTyLeAsync] Lỗi SQLite: " + sqlEx);
                MessageBox.Show("Lỗi truy vấn cơ sở dữ liệu tỷ lệ!\n" + sqlEx.Message,
                    "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[LoadQuyDinhTyLeAsync] Lỗi không xác định: " + ex);
                MessageBox.Show("Lỗi khi load dữ liệu tỷ lệ!\n" + ex.Message,
                    Module_HeThong.TieuDe_Loi, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        /// <summary>
        /// Tạo bảng quy định tỷ lệ nếu chưa tồn tại, và chèn 3 dòng mặc định (bỏ qua nếu đã có).
        /// Dùng tham số hóa hoàn toàn cho phần giá trị để tránh lỗi cú pháp / SQL Injection.
        /// </summary>
        private static async Task TaoBangQuyDinhTyLeNeuChuaCoAsync(
            SqliteConnection conn, SqliteTransaction transaction, string tableName, CancellationToken cancellationToken)
        {
            using var cmdCreate = conn.CreateCommand();
            cmdCreate.Transaction = transaction;
            cmdCreate.CommandText = $@"
CREATE TABLE IF NOT EXISTS [{tableName}] (
    ID INTEGER NOT NULL,
    TenLoaiTapThe TEXT,
    Loai_1 TEXT,
    Loai_2 TEXT,
    Loai_3 TEXT,
    Loai_4 TEXT,
    Khong_PL TEXT,
    PRIMARY KEY(ID AUTOINCREMENT)
);
INSERT OR IGNORE INTO [{tableName}] (ID, TenLoaiTapThe, Loai_1, Loai_2, Loai_3, Loai_4, Khong_PL)
VALUES
(1, @tenLoai1, '0', '0', '0', '0', '0'),
(2, @tenLoai2, '0', '0', '0', '0', '0'),
(3, @tenLoai3, '0', '0', '0', '0', '0');";
            cmdCreate.Parameters.AddWithValue("@tenLoai1", Module_HeThong.Loai_1);
            cmdCreate.Parameters.AddWithValue("@tenLoai2", Module_HeThong.Loai_2);
            cmdCreate.Parameters.AddWithValue("@tenLoai3", Module_HeThong.Loai_3);
            await cmdCreate.ExecuteNonQueryAsync(cancellationToken);
        }
        /// <summary>
        /// Đọc toàn bộ dữ liệu tỷ lệ cho các ID từ 1..soHang bằng DUY NHẤT 1 câu truy vấn
        /// (tránh vấn đề N+1 query gây chậm khi soHang lớn).
        /// Dùng tên cột (GetOrdinal) thay vì vị trí số, tránh lỗi ngầm nếu đổi thứ tự SELECT sau này.
        /// </summary>
        /// <returns>Dictionary: ID -> mảng giá trị theo đúng thứ tự CotDuLieuTyLe.</returns>
        private static async Task<Dictionary<int, int[]>> DocDuLieuTyLeAsync(
            SqliteConnection conn, SqliteTransaction transaction, string tableName, int soHang,
            CancellationToken cancellationToken)
        {
            var ketQua = new Dictionary<int, int[]>(soHang);
            using var cmd = conn.CreateCommand();
            cmd.Transaction = transaction;
            cmd.CommandText = $@"
SELECT ID, Loai_1, Loai_2, Loai_3, Loai_4, Khong_PL
FROM [{tableName}]
WHERE ID BETWEEN 1 AND @soHang";
            cmd.Parameters.AddWithValue("@soHang", soHang);
            using var reader = await cmd.ExecuteReaderAsync(CommandBehavior.SequentialAccess, cancellationToken);
            int idxId = reader.GetOrdinal("ID");
            int[] idxCot = CotDuLieuTyLe.Select(reader.GetOrdinal).ToArray();
            while (await reader.ReadAsync(cancellationToken))
            {
                int id = reader.GetInt32(idxId);
                var values = new int[CotDuLieuTyLe.Length];
                for (int i = 0; i < idxCot.Length; i++)
                {
                    string valStr = reader.IsDBNull(idxCot[i]) ? "0" : reader.GetString(idxCot[i]);
                    values[i] = int.TryParse(valStr, out int parsed) ? parsed : 0;
                }
                ketQua[id] = values;
            }
            return ketQua;
        }
        /// <summary>
        /// Ghi dữ liệu đã đọc lên lưới _txtGrid và cập nhật DeNghiMapping.
        /// Với các ID không có trong CSDL (dữ liệu thiếu), điền mặc định toàn 0 để tránh lỗi NullReference.
        /// </summary>
        private void ApDungDuLieuTyLeLenGiaoDien(Dictionary<int, int[]> duLieuDoc, int soHang)
        {
            DeNghiMapping.Clear();
            for (int id = 1; id <= soHang; id++)
            {
                int[] values = duLieuDoc.TryGetValue(id, out var gia_tri)
                    ? gia_tri
                    : new int[CotDuLieuTyLe.Length]; // Mặc định toàn 0 nếu thiếu dòng dữ liệu
                for (int i = 0; i < values.Length; i++)
                {
                    _txtGrid[id - 1, i].Text = values[i].ToString();
                }
                DeNghiMapping[$"Loại {id}"] = values;
            }
        }
        /// Hàm Save dữ liệu từ TextBox về SQLite, chuẩn async + transaction + tối ưu
        // Truyền CancellationToken vào hàm
        private async Task SaveQuyDinhTyLeAsync(Module_ChiTieuSoLuong.CauHinh cachTinh, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(_csdl2Path) || !File.Exists(_csdl2Path)) return;
            using var conn = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(_csdl2Path));
            await conn.OpenAsync(ct);
            using var tran = conn.BeginTransaction();
            try
            {
                int rows = _txtGrid.GetLength(0);
                int cols = _txtGrid.GetLength(1);
                string tableName = TenBangHienTai;
                var tempMapping = new Dictionary<string, int[]>();
                using var cmd = conn.CreateCommand();
                cmd.Transaction = tran;
                cmd.CommandText = $@"UPDATE [{tableName}] 
                            SET Loai_1=@l1, Loai_2=@l2, Loai_3=@l3,
                                Loai_4=@l4, Khong_PL=@kpl
                            WHERE ID=@id";
                // Sử dụng SqliteType.Text để đồng bộ 100% với cấu trúc bảng SQLite 
                cmd.Parameters.Add("@l1", SqliteType.Text);
                cmd.Parameters.Add("@l2", SqliteType.Text);
                cmd.Parameters.Add("@l3", SqliteType.Text);
                cmd.Parameters.Add("@l4", SqliteType.Text);
                cmd.Parameters.Add("@kpl", SqliteType.Text);
                cmd.Parameters.Add("@id", SqliteType.Integer);
                const int COL_LOAI1 = 0, COL_LOAI2 = 1, COL_LOAI3 = 2, COL_LOAI4 = 3, COL_KHONGPL = 4;
                for (int id = 1; id <= rows; id++)
                {
                    ct.ThrowIfCancellationRequested();
                    int[] values = new int[cols];
                    for (int i = 0; i < cols; i++)
                    {
                        if (int.TryParse(_txtGrid[id - 1, i].Text, out int val))
                        {
                            values[i] = Math.Clamp(val, 0, 100);
                        }
                        else
                        {
                            values[i] = 0;
                        }
                    }
                    // Ép kiểu chuỗi để tương thích với Type "TEXT" trong Database
                    cmd.Parameters["@l1"].Value = values[COL_LOAI1].ToString();
                    cmd.Parameters["@l2"].Value = values[COL_LOAI2].ToString();
                    cmd.Parameters["@l3"].Value = values[COL_LOAI3].ToString();
                    cmd.Parameters["@l4"].Value = values[COL_LOAI4].ToString();
                    cmd.Parameters["@kpl"].Value = values[COL_KHONGPL].ToString();
                    cmd.Parameters["@id"].Value = id;
                    await cmd.ExecuteNonQueryAsync(ct);
                    tempMapping[$"Loại {id}"] = values;
                }
                // Cách tính (Tân binh / Học viên) cùng một giao dịch với bảng tỷ lệ; bảng tỷ lệ vẫn giữ để đổi lại về % không mất số
                if (_soLuong != null) Module_ChiTieuSoLuong.Ghi(conn, tran, _cheDo, cachTinh);
                tran.Commit();
                Module_ChiTieuSoLuong.XoaBoDem();
                DeNghiMapping = tempMapping;
            }
            catch (OperationCanceledException)
            {
                tran.Rollback();
            }
            catch (Exception ex)
            {
                tran.Rollback();
                string logPath = Path.Combine(Application.StartupPath, "LoiHeThong.txt");
                string noiDungLoi = $"[{DateTime.Now:dd/MM/yyyy HH:mm:ss}] Lỗi lưu E29: {ex.Message}{Environment.NewLine}{ex.StackTrace}{Environment.NewLine}";
                try
                {
                    lock (_logLock)
                    {
                        File.AppendAllText(logPath, noiDungLoi);
                    }
                }
                catch { /* Bỏ qua nếu mất quyền truy cập file */ }
                throw;
            }
        }
        private async void kryptonButton_LuuTyLeBCHE09_Click(object? sender, EventArgs e)
        {
            if (!kryptonButton_LuuTyLeBCHE09.Enabled || IsDisposed || Disposing)
                return;
            if (LayCachTinhTuForm() is not { } cachTinh) return;
            // Hủy và dọn dẹp CancellationTokenSource cũ nếu có
            _ctsLuuDuLieu?.Cancel();
            _ctsLuuDuLieu?.Dispose();
            _ctsLuuDuLieu = new CancellationTokenSource();
            var token = _ctsLuuDuLieu.Token;
            string textBanDau = kryptonButton_LuuTyLeBCHE09.Values.Text;
            Image? anhBanDau = kryptonButton_LuuTyLeBCHE09.Values.Image;
            try
            {
                // 1. Cập nhật Trạng thái UI (Lock Control)
                kryptonButton_LuuTyLeBCHE09.Enabled = false;
                kryptonButton_LuuTyLeBCHE09.Values.Text = "Đang lưu...";
                kryptonButton_LuuTyLeBCHE09.Values.Image = null;
                HienThiThongBao("Hệ thống đang thực hiện lưu quy định tỷ lệ...", Color.Black);
                // 2. Thực thi Lưu CSDL bất đồng bộ
                await SaveQuyDinhTyLeAsync(cachTinh, token);
                token.ThrowIfCancellationRequested();
                if (IsDisposed || Disposing)
                    return;
                // 3. Cập nhật Memory Cache & Phát Event hệ thống
                Module_QuyDinhTyLe.ReloadData();
                OnQuyDinhChanged?.Invoke();
                string thongBao = cachTinh.TheoSoLuong ? "✔ Đã lưu chỉ tiêu theo số lượng cụ thể!" : "✔ Đã lưu quy định tỷ lệ thành công!";
                HienThiThongBao(thongBao, Color.DarkGreen);
                Module_NhatKy.GhiNhatKy(
                 taiKhoan: Module_TaiKhoan.TenTaiKhoan_RAM,
                 hanhDong: thongBao,
                 ghiChu: _soLuong == null ? "Thành công"
                       : cachTinh.TheoSoLuong ? $"Thành công. Số lượng: {Module_HeThong.Loai_1} {cachTinh.SoLoai1}, {Module_HeThong.Loai_2} {cachTinh.SoLoai2}, {Module_HeThong.Loai_3} {cachTinh.SoLoai3}"
                       : "Thành công. Cách tính: theo tỷ lệ %");
                // 5. Delay 300ms trải nghiệm người dùng (UX) trước khi đóng Form
                await Task.Delay(300, token);
                if (!IsDisposed && !Disposing)
                {
                    Close();
                }
            }
            catch (OperationCanceledException)
            {
                // Luồng bị hủy chủ động - Không xử lý UI Exception
            }
            catch (Exception ex)
            {
                if (IsDisposed || Disposing)
                    return;
                HienThiThongBao("✘ Lỗi lưu quy định tỷ lệ!", Color.Red);
                MessageBox.Show(
                    $"Đã xảy ra lỗi khi lưu dữ liệu vào CSDL:\n\n{ex.Message}",
                    "Lỗi hệ thống",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                // Khôi phục trạng thái Nút bấm nếu Form vẫn còn sống (Trường hợp lưu lỗi)
                if (!IsDisposed && !Disposing && kryptonButton_LuuTyLeBCHE09 != null && !kryptonButton_LuuTyLeBCHE09.IsDisposed)
                {
                    kryptonButton_LuuTyLeBCHE09.Values.Text = textBanDau;
                    kryptonButton_LuuTyLeBCHE09.Values.Image = anhBanDau;
                    kryptonButton_LuuTyLeBCHE09.Enabled = true;
                }
            }
        }
        private void DoiTenGroupBox()
        {
            try
            {
                using var conn = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(_csdl2Path));
                conn.Open();
                string sql = @"SELECT TenTrungDoan, textBox1_TenTrungDoanDong1 
                       FROM ThongTin LIMIT 1";
                using var cmd = new SqliteCommand(sql, conn);
                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    string tenTrungDoan = Module_BaoMatAES.GiaiMa(reader["TenTrungDoan"]?.ToString() ?? "");
                    string dong1 = Module_BaoMatAES.GiaiMa(reader["textBox1_TenTrungDoanDong1"]?.ToString() ?? "");
                    string tenDayDu = $"{dong1} {tenTrungDoan}".Trim();
                    //groupBox_TyLeTheoQuyDinh.Text = $"{tenDayDu} QUY ĐỊNH";
                    groupBox_TyLeTheoQuyDinh.Text =
    Module_TaiKhoan.LaPhienBanTanBinh()
        ? $"{tenDayDu} QUY ĐỊNH - TỶ LỆ THI ĐUA {Module_TaiKhoan.TenTB_InHoa}"
        : $"{tenDayDu} QUY ĐỊNH";
                }
                // định dạng chữ
                groupBox_TyLeTheoQuyDinh.ForeColor = Color.Red;
                groupBox_TyLeTheoQuyDinh.Font = new Font(
                    groupBox_TyLeTheoQuyDinh.Font,
                    FontStyle.Bold | FontStyle.Italic
                );
            }
            catch
            {
                groupBox_TyLeTheoQuyDinh.Text = "* Tỷ lệ theo quy định";
            }
        }
        private void TextBox_Enter(object? sender, EventArgs e)
        {
            if (sender is not KryptonTextBox tb) return;
            Module_GiaoDien_6_8_CaiDat_TyLeQuyDinhE29.VienFocus(tb, true);
        }
        private void TextBox_Leave(object? sender, EventArgs e)
        {
            if (sender is not KryptonTextBox tb) return;
            Module_GiaoDien_6_8_CaiDat_TyLeQuyDinhE29.VienFocus(tb, false);
        }
        private void GanSuKienFocusTextBox()
        {
            foreach (Control ctrl in this.Controls)
            {
                GanDeQuyTextBox(ctrl);
            }
        }
        private void GanDeQuyTextBox(Control parent) => Module_HamDungChung.GanSuKienTieuDiem(parent, TextBox_Enter, TextBox_Leave);
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            // Báo hiệu hủy mọi Task đang chạy dùng token này
            _ctsLuuDuLieu?.Cancel();
            _ctsLuuDuLieu?.Dispose();
            _timerThongBao?.Stop();
            _timerThongBao?.Dispose();
            base.OnFormClosed(e);
        }
    }
}