///TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026
using Krypton.Toolkit;
using Microsoft.Data.Sqlite;
using System.Data;
using System.Diagnostics;
using System.Text;
namespace PhanMemThiDua2026
{
    //TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026
    public partial class Form3_9_ThiDua_TinhPhanLoaiThang : KryptonForm
    {
        private readonly string _csdl2Path = Module_DanduongGPS.DuongDanCSDL2;
        private DataTable _dtGoc;
        private DataTable _dtXuLy;
        private DataView _dvHienThi;
        private bool _isTanBinh;
        private Dictionary<string, string> _mapCotThoiGian = new Dictionary<string, string>();
        private List<string> _danhSachThoiGianGoc = new List<string>();
        // 3. Cờ trạng thái đa luồng
        private bool _isUpdatingCombos = false;
        private bool _isCalculating = false;
        // 4. Tài nguyên UI
        // 🔥 GIA CỐ: Token hủy tiến trình ngầm (Chống Crash)
        private CancellationTokenSource _ctsLoadNgam = null!;
        private readonly Lock _dataLock = new();
        private CancellationTokenSource _ctsFilter = null!;
        // HÀM KHỞI TẠO DUY NHẤT (ĐÃ CHUẨN HÓA)
        public Form3_9_ThiDua_TinhPhanLoaiThang(DataTable dtTruyenTuThiDuaCaNhan, bool laTanBinh)
        {
            InitializeComponent();
            Module_GoiY.Gan(kryptonButton_LamMoiDuLieu, "Tải lại dữ liệu từ CSDL");
            Module_BieuTuongNut.ApDung(this);   // biểu tượng nút: Hiện đại = tự vẽ, Cổ điển = ảnh gốc nhúng trong exe
            TaoBoLocGhiChu();   // tạo trước module giao diện để được định dạng cùng các ô lọc khác
            Module_GiaoDien_3_9_ThiDua_TinhPhanLoaiThang.ApDung(this);   // giao diện kiểu web, chỉ ở kiểu "Hiện đại" (Cổ điển giữ nguyên)
            _isTanBinh = laTanBinh;
            // ✅ Nhận null an toàn — Form3_9_ThiDua_TinhPhanLoaiThang sẽ tự load từ DB trong Load event
            if (dtTruyenTuThiDuaCaNhan != null && dtTruyenTuThiDuaCaNhan.Rows.Count > 0)
            {
                _dtGoc = dtTruyenTuThiDuaCaNhan;
                _dtXuLy = _dtGoc.Copy();
            }
            else
            {
                // Tạo DataTable rỗng đúng cấu trúc — Load event sẽ fill dữ liệu vào
                _dtGoc = new DataTable();
                _dtXuLy = new DataTable();
            }
            ThemCotXuLy(_dtXuLy);
            _dvHienThi = new DataView(_dtXuLy);
            // Gắn sự kiện (Load đã gắn trong Designer: gắn thêm ở đây thì Load chạy 2 lần)
            this.FormClosing += Form3_9_ThiDua_TinhPhanLoaiThang_FormClosing;
            kryptonDataGridView1.CellDoubleClick += KryptonDataGridView1_CellDoubleClick;
            kryptonDataGridView1.CellPainting += KryptonDataGridView1_CellPainting;
            // Đăng ký sự kiện tô màu động cho các ô
            kryptonDataGridView1.CellFormatting -= KryptonDataGridView1_CellFormatting;
            kryptonDataGridView1.CellFormatting += KryptonDataGridView1_CellFormatting;
            combobox_GiaTriTuanThang_1.SelectedIndexChanged += ComboboxThoiGian_Changed;
            combobox_GiaTriTuanThang_2.SelectedIndexChanged += ComboboxThoiGian_Changed;
            combobox_GiaTriTuanThang_3.SelectedIndexChanged += ComboboxThoiGian_Changed;
            combobox_GiaTriTuanThang_4.SelectedIndexChanged += ComboboxThoiGian_Changed;
            textBox_TimKiemTheoTen.TextChanged += BoLoc_Changed;
            comboBox_TimKiemDonVi.SelectedIndexChanged += BoLoc_Changed;
            comboBox_XepLoaiThiDua.SelectedIndexChanged += BoLoc_Changed;
            comboBox_TimKiemTinhTrang.SelectedIndexChanged += BoLoc_Changed;
            comboBox_LocGhiChu.SelectedIndexChanged += BoLoc_Changed;
            Module_GiaoDien_5_2_3_BaNhat_QuanLyVaSoVang.GanChuMoTimKiem(textBox_TimKiemTheoTen, Module_HeThong.Nhap_Tim_Kiem);
            ThietLapToolTip();
        }
        // ===================== BỘ LỌC GHI CHÚ (tạo bằng code, không sửa Designer) =====================
        private const string COT_GHICHU_LOC = "__GhiChuLoc";            // cột ẩn: ghi chú đã gộp khoảng trắng, dùng cho RowFilter
        private const string GHICHU_TRONG = Module_BoLocKhenThuong.GhiChuTrong;   // mục đặc biệt: lọc các dòng chưa có ghi chú
        private Label label_LocGhiChu = null!;
        private ComboBox comboBox_LocGhiChu = null!;
        private void TaoBoLocGhiChu()
        {
            label_LocGhiChu = new Label
            {
                Name = "label_LocGhiChu",
                Text = Module_HeThong.TieuDeCot.GhiChu,
                AutoSize = true,
                Anchor = AnchorStyles.Right,
                Font = label5.Font,
                ForeColor = label5.ForeColor,
                TabIndex = 33
            };
            comboBox_LocGhiChu = new ComboBox
            {
                Name = "comboBox_LocGhiChu",
                DropDownStyle = ComboBoxStyle.DropDownList,
                Anchor = AnchorStyles.Left | AnchorStyles.Right,
                TabIndex = 34
            };
            var t = tableLayoutPanel5;
            t.SuspendLayout();
            // Chèn 2 cột ngay sau "Xếp loại", dời 2 nút sang phải
            t.ColumnCount += 2;
            t.ColumnStyles.Insert(9, new ColumnStyle(SizeType.AutoSize));
            t.ColumnStyles.Insert(10, new ColumnStyle(SizeType.Percent, 12F));
            t.SetColumn(kryptonButton1_Dong, 12);
            t.SetColumn(kryptonButton_LamMoiCacOTimKiem, 11);
            t.Controls.Add(label_LocGhiChu, 9, 0);
            t.Controls.Add(comboBox_LocGhiChu, 10, 0);
            t.ResumeLayout(false);
        }
        private static void DamBaoCotGhiChuLoc(DataTable dt)
        {
            if (!dt.Columns.Contains(COT_GHICHU_LOC))
            {
                dt.Columns.Add(new DataColumn(COT_GHICHU_LOC, typeof(string)) { ColumnMapping = MappingType.Hidden, DefaultValue = "" });
                // Ghi chú được nạp ngầm sau => cột lọc tự cập nhật theo
                dt.ColumnChanged += (s, e) =>
                {
                    if (e.Column?.ColumnName == "GhiChu")
                        e.Row[COT_GHICHU_LOC] = BoLocDanhSach.ChuanGhiChu(e.Row["GhiChu"] as string);
                };
            }
            if (!dt.Columns.Contains("GhiChu")) return;
            foreach (DataRow r in dt.Rows)
                if (r.RowState != DataRowState.Deleted)
                {
                    string moi = BoLocDanhSach.ChuanGhiChu(r["GhiChu"] as string);
                    // Không đổi thì không ghi: mỗi lần ghi, DataTable tạo thêm 1 bản ghi đủ mọi cột cho dòng đó
                    if (!string.Equals(r[COT_GHICHU_LOC] as string, moi, StringComparison.Ordinal)) r[COT_GHICHU_LOC] = moi;
                }
        }
        // Các cột chỉ Form3_9_ThiDua_TinhPhanLoaiThang dùng: kết quả tính + cột ẩn phục vụ lọc. Gọi trước khi tạo DataView / gắn lưới.
        private static void ThemCotXuLy(DataTable dt)
        {
            if (!dt.Columns.Contains("KetQuaTinhToan")) dt.Columns.Add("KetQuaTinhToan", typeof(string));
            if (!dt.Columns.Contains("IsLoai1")) dt.Columns.Add("IsLoai1", typeof(bool));
            if (!dt.Columns.Contains("GhiChu")) dt.Columns.Add("GhiChu", typeof(string));
            Module_BoLocKhenThuong.DamBaoCotTimKiem(dt, "HoVaTen", "SoHieu");   // cột ẩn tìm kiếm không dấu
            DamBaoCotGhiChuLoc(dt);
        }
        // ===================== GIỮ FORM TRONG RAM (Form3_2_ThiDua_CaNhan mở lại tức thì) =====================
        /// <summary>true: nút "Đóng" chỉ ẩn form, lần mở sau dùng lại nguyên trạng (Form3_2_ThiDua_CaNhan quyết định khi nào hủy).</summary>
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public bool GiuTrongRAM { get; set; }
        public bool LaTanBinh => _isTanBinh;
        private bool _daDungLuoi;   // Load đã dựng xong lưới + danh sách lọc
        /// <summary>
        /// Dữ liệu Form3_2_ThiDua_CaNhan vừa đổi: thay bảng, GIỮ 4 mốc tuần/tháng và các ô lọc đang chọn; kết quả tính cũ bị xóa.
        /// Chỉ dùng khi cấu trúc cột không đổi (đổi cột / đổi chế độ thì Form3_2_ThiDua_CaNhan dựng form mới).
        /// </summary>
        public void CapNhatDuLieu(DataTable bangMoi)
        {
            _ctsLoadNgam?.Cancel();
            _ctsFilter?.Cancel();
            var bangCu = _dtXuLy;
            var viewCu = _dvHienThi;
            _dtGoc = bangMoi;
            var xuLy = bangMoi.Copy();
            ThemCotXuLy(xuLy);
            lock (_dataLock)
            {
                _dtXuLy = xuLy;
                _dvHienThi = new DataView(xuLy);
            }
            if (_daDungLuoi)
            {
                kryptonDataGridView1.DataSource = _dvHienThi;
                _thuTuDonVi = DanhSachDonViTrongBang();
                ApDungBoLoc();
            }
            viewCu?.Dispose();
            bangCu?.Dispose();
        }
        /// <summary>Đọc lại Ghi chú từ CSDL2 ở luồng nền (gọi mỗi lần mở lại form).</summary>
        public void DongBoGhiChu() => _ = KichHoatLoadGhiChuAnToanAsync();
        private async void Form3_9_ThiDua_TinhPhanLoaiThang_Load(object? sender, EventArgs e)
        {
            _isUpdatingCombos = true;
            Module_MenuChuotPhai.TichHopGiaoDien(contextMenuStrip1);
            // Nếu không có dữ liệu từ Form3_2_ThiDua_CaNhan → tự load từ DB
            // KichHoatLoadDuLieuTuDbAsync() tạo DataTable mới trên background
            // rồi gán vào _dtXuLy/_dvHienThi trên UI thread → KHÔNG race condition
            if (_dtXuLy == null || _dtXuLy.Rows.Count == 0)
            {
                this.Enabled = false;
                await KichHoatLoadDuLieuTuDbAsync(); // Xem hàm đã sửa ở trả lời trước
                this.Enabled = true;
            }
            KhoiTaoMapThoiGian();
            LoadComboboxThoiGian();
            LoadComboboxDonVi();
            CauHinhLuoiGiaoDien();
            CauHinhUI_StatusStrip();
            _isUpdatingCombos = false;
            ApDungBoLoc();   // nạp danh sách Ghi chú + cập nhật thanh trạng thái
            _daDungLuoi = true;
            await KichHoatLoadGhiChuAnToanAsync();
            // 1. Tích hợp giao diện xanh lá phẳng Classic từ module dùng chung (Đã tối ưu)
            Module_MenuChuotPhai.TichHopGiaoDien(contextMenuStrip1);
        }
        private void Form3_9_ThiDua_TinhPhanLoaiThang_FormClosing(object? sender, FormClosingEventArgs e)
        {
            _ctsLoadNgam?.Cancel();
            kryptonDataGridView1.DataSource = null;
            _dvHienThi?.Dispose();
            _dtXuLy?.Dispose();
            _ctsFilter?.Cancel();
            _ctsFilter?.Dispose();
            _ctsLoadNgam?.Dispose();
        }
        // TẢI DỮ LIỆU NGẦM THREAD-SAFE (CHỐNG CRASH)
        private async Task KichHoatLoadGhiChuAnToanAsync()
        {
            _ctsLoadNgam?.Cancel();
            _ctsLoadNgam = new CancellationTokenSource();
            var token = _ctsLoadNgam.Token;
            try
            {
                await LoadDuLieuGhiChuNgamAsync(token);
            }
            catch (OperationCanceledException)
            {
                Debug.WriteLine("Tiến trình tải ghi chú đã bị hủy an toàn.");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Lỗi nghiêm trọng khi tải ghi chú: {ex.Message}");
            }
        }
        private async Task KichHoatLoadDuLieuTuDbAsync()
        {
            string dbPath = Module_DanduongGPS.DuongDanCSDL4;
            if (!File.Exists(dbPath))
                return;
            string tableName =
                Module_CheDoDoiTuong.BangThiDuaThang;   // ThiDuaThang / _TanBinh / _HocVien
            DataTable temp = new DataTable();
            await Task.Run(() =>
            {
                using var conn =
                    new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(dbPath, chiDoc: true));
                conn.Open();
                using var cmd =
              new SqliteCommand($"SELECT * FROM {tableName}", conn);
                using var reader = cmd.ExecuteReader();
                temp.Load(reader);
                foreach (DataRow r in temp.Rows)
                {
                    r["HoVaTen"] = SafeDecrypt(r["HoVaTen"]);
                    r["SoHieu"] = SafeDecrypt(r["SoHieu"]);
                    r["DonVi"] = SafeDecrypt(r["DonVi"]);
                }
            });
            if (IsDisposed)
                return;
            _dtGoc = temp.Copy();   // bản gốc để "Làm mới" (F5) khôi phục, nếu không F5 sẽ làm trống bảng
            _dtXuLy = temp;
            ThemCotXuLy(_dtXuLy);
            _dvHienThi = new DataView(_dtXuLy);
            // Không gắn lưới ở đây: cột chưa dựng, lưới sẽ tự sinh đủ mọi cột CSDL. CauHinhLuoiGiaoDien gắn sau.
        }
        private async Task LoadDuLieuGhiChuNgamAsync(CancellationToken token)
        {
            if (_dtXuLy == null || _dtXuLy.Rows.Count == 0)
                return;
            int rowCount;
            string[] snapshotSoHieu;
            lock (_dataLock)
            {
                rowCount = _dtXuLy.Rows.Count;
                int idxSoHieu = _dtXuLy.Columns["SoHieu"]!.Ordinal;
                snapshotSoHieu = new string[rowCount];
                for (int i = 0; i < rowCount; i++)
                {
                    snapshotSoHieu[i] =
                        (_dtXuLy.Rows[i][idxSoHieu]?.ToString() ?? "").Trim();   // khóa ghép Ghi chú: Số hiệu đã Trim
                }
            }
            string[] resultGhiChu = new string[rowCount];
            await Task.Run(() =>
            {
                token.ThrowIfCancellationRequested();
                var hashSoHieu =
                    new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (string sh in snapshotSoHieu)
                {
                    if (!string.IsNullOrWhiteSpace(sh))
                        hashSoHieu.Add(sh);
                }
                var dictGhiChu =
                    new Dictionary<string, string>(
                        hashSoHieu.Count,
                        StringComparer.OrdinalIgnoreCase);
                if (File.Exists(_csdl2Path))
                {
                    using var conn = new SqliteConnection(
                        Module_KetNoiCSDL.ChuoiKetNoi(_csdl2Path, chiDoc: true));
                    conn.Open();
                    using var cmd = new SqliteCommand(
                        $"SELECT SoHieu, GhiChu FROM {Module_TaiKhoan.BangDanhSach} ORDER BY rowid",   // trùng Số hiệu: "dòng đầu" phải cố định
                        conn);
                    using var rd = cmd.ExecuteReader();
                    while (rd.Read())
                    {
                        token.ThrowIfCancellationRequested();
                        try
                        {
                            string sh = SafeDecrypt(rd["SoHieu"]).Trim();
                            // Số hiệu trùng trong danh sách gốc: lấy dòng ĐẦU (cùng quy tắc Form3_2_ThiDua_CaNhan / lưu năm cũ)
                            if (!string.IsNullOrEmpty(sh)
                                && hashSoHieu.Contains(sh)
                                && !dictGhiChu.ContainsKey(sh))
                            {
                                dictGhiChu[sh] =
                                    SafeDecrypt(rd["GhiChu"]);
                            }
                        }
                        catch (Exception ex)
                        {
                            Debug.WriteLine(ex.Message);
                        }
                    }
                }
                Parallel.For(
                    0,
                    rowCount,
                    new ParallelOptions
                    {
                        CancellationToken = token
                    },
                    i =>
                    {
                        string sh = snapshotSoHieu[i];
                        resultGhiChu[i] =
                            (!string.IsNullOrEmpty(sh)
                            && dictGhiChu.TryGetValue(sh, out string? gc))
                            ? gc
                            : "";
                    });
            }, token);
            if (token.IsCancellationRequested ||
                IsDisposed)
            {
                return;
            }
            if (InvokeRequired)
            {
                await InvokeAsync(() =>
                {
                    GhiDuLieuGhiChuVaoBang(resultGhiChu);
                });
            }
            else
            {
                GhiDuLieuGhiChuVaoBang(resultGhiChu);
            }
        }
        private static readonly Color COLOR_L1_BACK = Color.FromArgb(200, 255, 200);
        private static readonly Color COLOR_L1_FORE = Color.DarkGreen;
        private static readonly Color COLOR_L2_BACK = Color.FromArgb(255, 255, 200);
        private static readonly Color COLOR_L2_FORE = Color.DarkGoldenrod;
        private static readonly Color COLOR_L34_BACK = Color.FromArgb(255, 200, 200);
        private static readonly Color COLOR_L34_FORE = Color.DarkRed;
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        private void KryptonDataGridView1_CellFormatting(
            object? sender,
            DataGridViewCellFormattingEventArgs e)
        {
            // ===== VALIDATION CỰC KỸ =====
            if (sender is not DataGridView dgv)
                return;
            if (e.RowIndex < 0 ||
                e.RowIndex >= dgv.Rows.Count)
            {
                return;
            }
            // Không xử lý dòng NewRow
            DataGridViewRow row = dgv.Rows[e.RowIndex];
            if (row.IsNewRow)
                return;
            // ===== TÌM CỘT KẾT QUẢ AN TOÀN =====
            if (!dgv.Columns.Contains("KetQuaPhanLoai"))
                return;
            DataGridViewCell cellKetQua =
                row.Cells["KetQuaPhanLoai"];
            if (cellKetQua == null)
                return;
            object rawValue = cellKetQua.Value;
            if (rawValue == null ||
                rawValue == DBNull.Value)
            {
                return;
            }
            // Không dùng Trim để tránh alloc string liên tục
            string? ketQua = rawValue.ToString();
            if (string.IsNullOrEmpty(ketQua))
                return;
            // ===== CHỌN MÀU =====
            Color backColor;
            Color foreColor;
            switch (ketQua)
            {
                case Module_HeThong.Loai_1:
                    {
                        backColor = COLOR_L1_BACK;
                        foreColor = COLOR_L1_FORE;
                        break;
                    }
                case Module_HeThong.Loai_2:
                    {
                        backColor = COLOR_L2_BACK;
                        foreColor = COLOR_L2_FORE;
                        break;
                    }
                case Module_HeThong.Loai_3:
                case Module_HeThong.Loai_4:
                    {
                        backColor = COLOR_L34_BACK;
                        foreColor = COLOR_L34_FORE;
                        break;
                    }
                default:
                    return;
            }
            // ===== KHÔNG GHI ĐÈ MÀU SELECT CỦA HỆ THỐNG =====
            DataGridViewElementStates state =
                dgv.Rows[e.RowIndex].State;
            bool isSelected =
                (state & DataGridViewElementStates.Selected)
                == DataGridViewElementStates.Selected;
            if (!isSelected)
            {
                e.CellStyle!.BackColor = backColor;
                e.CellStyle.ForeColor = foreColor;
            }
            else
            {
                // Chỉ đổi màu chữ khi selected
                e.CellStyle!.SelectionForeColor = foreColor;
            }
        }
        /// <summary>
        /// Ghi hàng loạt vào _dtXuLy khi lưới đã tháo khỏi bảng: lưới đang hiện phản ứng với TỪNG ô vừa ghi (đo 6.000 dòng: ~12 giây đơ, tháo ra ~0,1 giây).
        /// Gắn lại xong trả về đúng vị trí cuộn và các dòng đang chọn.
        /// </summary>
        private void GhiKhiThaoLuoi(Action ghi)
        {
            var g = kryptonDataGridView1;
            if (g.IsDisposed || g.DataSource == null) { ghi(); return; }
            int dongDau = g.FirstDisplayedScrollingRowIndex;
            int dongHienTai = g.CurrentCell?.RowIndex ?? -1, cotHienTai = g.CurrentCell?.ColumnIndex ?? -1;
            DataRow? Dong(int i) => i >= 0 && i < _dvHienThi.Count ? _dvHienThi[i].Row : null;
            DataRow? rowHienTai = Dong(dongHienTai);
            var dangChon = new HashSet<DataRow>();
            foreach (DataGridViewRow r in g.SelectedRows)
                if (Dong(r.Index) is DataRow d) dangChon.Add(d);
            g.DataSource = null;
            try { ghi(); }
            finally
            {
                g.DataSource = _dvHienThi;
                // Bộ lọc có thể làm danh sách hiển thị đổi sau khi ghi => tìm lại theo chính dòng dữ liệu, không theo số thứ tự cũ
                if (rowHienTai != null && !ReferenceEquals(Dong(dongHienTai), rowHienTai)) dongHienTai = -1;
                if (dongHienTai >= 0 && cotHienTai >= 0 && g.Columns[cotHienTai].Visible) g.CurrentCell = g[cotHienTai, dongHienTai];
                g.ClearSelection();
                if (dangChon.Count > 0)
                    for (int i = 0; i < _dvHienThi.Count && i < g.Rows.Count; i++)
                        if (dangChon.Contains(_dvHienThi[i].Row)) g.Rows[i].Selected = true;
                if (dongDau >= 0 && dongDau < g.Rows.Count) g.FirstDisplayedScrollingRowIndex = dongDau;
            }
        }
        private void GhiDuLieuGhiChuVaoBang(string[] resultGhiChu)
        {
            if (_dtXuLy == null || IsDisposed)
                return;
            lock (_dataLock)
            {
                int idxGhiChu = _dtXuLy.Columns["GhiChu"]!.Ordinal;
                int rowCount = Math.Min(_dtXuLy.Rows.Count, resultGhiChu.Length);
                var canGhi = new List<int>();
                for (int i = 0; i < rowCount; i++)
                {
                    DataRow row = _dtXuLy.Rows[i];
                    if (row.RowState == DataRowState.Deleted) continue;
                    if (!string.Equals(row[idxGhiChu]?.ToString() ?? "", resultGhiChu[i] ?? "", StringComparison.Ordinal)) canGhi.Add(i);
                }
                if (canGhi.Count == 0) return;   // ghi chú đã đúng (thường gặp): khỏi tháo lưới, lọc + vẽ lại
                GhiKhiThaoLuoi(() =>
                {
                    _dtXuLy.BeginLoadData();
                    try { foreach (int i in canGhi) _dtXuLy.Rows[i][idxGhiChu] = resultGhiChu[i] ?? ""; }
                    finally { _dtXuLy.EndLoadData(); }
                });
            }
            kryptonDataGridView1.Refresh();
            ApDungBoLoc();   // Ghi chú vừa đổi: nạp lại danh sách lọc + thanh trạng thái
        }
        private Task InvokeAsync(Action action)
        {
            var tcs = new TaskCompletionSource<bool>();
            if (IsDisposed || !IsHandleCreated)
            {
                tcs.TrySetCanceled();
                return tcs.Task;
            }
            BeginInvoke(new Action(() =>
            {
                try
                {
                    action();
                    tcs.SetResult(true);
                }
                catch (Exception ex)
                {
                    tcs.SetException(ex);
                }
            }));
            return tcs.Task;
        }
        // Stub để dùng trong try (không cần implement gì)
        // Lê Trung Kiên -  Yêu mèo cam
        //private void OnColumnChanged_SuppressNotify(object? s, DataColumnChangeEventArgs e) { }
        private string SafeDecrypt(object? value)
        {
            if (value == null || value == DBNull.Value) return "";
            string s = value.ToString()?.Trim() ?? "";
            if (string.IsNullOrWhiteSpace(s)) return "";
            string decrypted = Module_BaoMatAES.GiaiMa(s);
            return string.IsNullOrEmpty(decrypted) ? s : decrypted;
        }
        private async void kryptonButton1_TinhToan_Click(object sender, EventArgs e)
        {
            var combos = new[] { combobox_GiaTriTuanThang_1.Text, combobox_GiaTriTuanThang_2.Text,
                                 combobox_GiaTriTuanThang_3.Text, combobox_GiaTriTuanThang_4.Text };
            if (combos.Any(string.IsNullOrWhiteSpace))
            {
                MessageBox.Show("Vui lòng chọn đủ 4 giá trị thời gian!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DataTable bang = _dtXuLy;   // cố định bảng của lượt tính: dữ liệu có thể được thay trong lúc chờ luồng nền
            if (bang == null || bang.Rows.Count == 0) return;
            if (_isCalculating) return;
            string textBanDau = kryptonButton1_TinhToan.Values.Text;
            Image? anhBanDau = kryptonButton1_TinhToan.Values.Image;
            try
            {
                _isCalculating = true;
                kryptonButton1_TinhToan.Enabled = false;
                kryptonButton1_TinhToan.Values.Text = "Đang xử lý...";
                kryptonButton1_TinhToan.Values.Image = null;
                int rowCount = bang.Rows.Count;
                string[] dbCols = combos.Select(v => _mapCotThoiGian[v]).ToArray();
                int idxC1 = bang.Columns[dbCols[0]]!.Ordinal;
                int idxC2 = bang.Columns[dbCols[1]]!.Ordinal;
                int idxC3 = bang.Columns[dbCols[2]]!.Ordinal;
                int idxC4 = bang.Columns[dbCols[3]]!.Ordinal;
                int idxHoTen = bang.Columns["HoVaTen"]!.Ordinal;
                string[] resultKetQua = new string[rowCount];
                bool[] resultIsLoai1 = new bool[rowCount];
                await Task.Run(() =>
                {
                    var partitioner = System.Collections.Concurrent.Partitioner.Create(0, rowCount);
                    Parallel.ForEach(partitioner, range =>
                    {
                        for (int i = range.Item1; i < range.Item2; i++)
                        {
                            DataRow row = bang.Rows[i];
                            if (row.RowState == DataRowState.Deleted || string.IsNullOrWhiteSpace(row[idxHoTen] as string))
                                continue;
                            string? t1 = row[idxC1] as string;
                            string? t2 = row[idxC2] as string;
                            string? t3 = row[idxC3] as string;
                            string? t4 = row[idxC4] as string;
                            string res = TinhLogicPhanLoaiMDK_Fast(t1, t2, t3, t4);
                            resultKetQua[i] = res;
                            resultIsLoai1[i] = (res == Module_HeThong.Loai_1);
                        }
                    });
                });
                // Form đã đóng hoặc dữ liệu vừa được thay: kết quả này thuộc bảng cũ, không ghi vào bảng mới
                if (IsDisposed || !ReferenceEquals(bang, _dtXuLy)) return;
                GhiKhiThaoLuoi(() =>
                {
                    try
                    {
                        bang.BeginLoadData();
                        for (int i = 0; i < rowCount; i++)
                        {
                            if (resultKetQua[i] != null)
                            {
                                DataRow row = bang.Rows[i];
                                row["KetQuaTinhToan"] = resultKetQua[i];
                                row["IsLoai1"] = resultIsLoai1[i];
                            }
                        }
                    }
                    finally
                    {
                        bang.EndLoadData();
                    }
                });
                CapNhatThongKeStatus();
                _ = Task.Run(() =>
                {
                    try
                    {
                        Module_NhatKy.GhiNhatKy(Module_TaiKhoan.TenTaiKhoan_RAM, "Tính toán phân loại", $"Dựa trên: [{combos[0]}], [{combos[1]}], [{combos[2]}], [{combos[3]}]. Quân số: {rowCount}.");
                    }
                    catch { }
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thuật toán hệ thống: " + ex.Message, "Lỗi Nghiêm Trọng", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (kryptonDataGridView1.DataSource == null && !this.IsDisposed)
                    kryptonDataGridView1.DataSource = _dvHienThi;
                kryptonButton1_TinhToan.Values.Text = textBanDau;
                kryptonButton1_TinhToan.Values.Image = anhBanDau;
                kryptonButton1_TinhToan.Enabled = true;
                _isCalculating = false;
            }
        }
        // Quy tắc nghiệp vụ đã tách sang Module_QuyTacPhanLoai (có kiểm thử tự động, đối chiếu với bản gốc).
        private static string TinhLogicPhanLoaiMDK_Fast(string? t1, string? t2, string? t3, string? t4)
            => Module_QuyTacPhanLoai.PhanLoaiThangTu4Tuan(t1, t2, t3, t4);
        // UI & FILTER
        private async void lamMoi_ToolStripMenuItem_Click(object? sender, EventArgs e) => await LamMoiDuLieuAsync();
        private async void kryptonButton_LamMoiDuLieu_Click(object? sender, EventArgs e) => await LamMoiDuLieuAsync();
        /// <summary>Chép lại dữ liệu gốc (bỏ kết quả đã tính), đưa 4 ô tuần/tháng về trống và các ô lọc về mặc định.</summary>
        private async Task LamMoiDuLieuAsync()
        {
            // Chưa dựng xong lưới, hoặc đang tính (luồng nền còn đọc _dtXuLy) thì không thay bảng
            if (!_daDungLuoi || _isCalculating) return;
            _ctsFilter?.Cancel();
            _isUpdatingCombos = true;
            _ctsLoadNgam?.Cancel();
            kryptonDataGridView1.DataSource = null;
            _dvHienThi?.Dispose();
            _dtXuLy?.Dispose();
            _dtXuLy = _dtGoc.Copy();
            ThemCotXuLy(_dtXuLy);
            _dvHienThi = new DataView(_dtXuLy);
            combobox_GiaTriTuanThang_1.Text = "";
            combobox_GiaTriTuanThang_2.Text = "";
            combobox_GiaTriTuanThang_3.Text = "";
            combobox_GiaTriTuanThang_4.Text = "";
            textBox_TimKiemTheoTen.Text = "";
            if (comboBox_TimKiemDonVi.Items.Count > 0) comboBox_TimKiemDonVi.SelectedIndex = 0;
            if (comboBox_XepLoaiThiDua.Items.Count > 0) comboBox_XepLoaiThiDua.SelectedIndex = 0;
            if (comboBox_TimKiemTinhTrang.Items.Count > 0) comboBox_TimKiemTinhTrang.SelectedIndex = 0;
            if (comboBox_LocGhiChu.Items.Count > 0) comboBox_LocGhiChu.SelectedIndex = 0;
            _isUpdatingCombos = false;
            kryptonDataGridView1.DataSource = _dvHienThi;
            ComboboxThoiGian_Changed(null, EventArgs.Empty);
            BoLoc_Changed(null, EventArgs.Empty);
            CapNhatThongKeStatus();
            await KichHoatLoadGhiChuAnToanAsync();
        }
        private void KhoiTaoMapThoiGian()
        {
            _mapCotThoiGian.Clear();
            _danhSachThoiGianGoc.Clear();
            if (_isTanBinh)
            {
                // Tân binh / Học viên: mốc theo lịch xét (Module_LichXet), đã đúng thứ tự thời gian
                foreach (var kv in Module_LichXet.DanhSachChon(Module_CheDoDoiTuong.Hien))
                {
                    if (!_dtXuLy.Columns.Contains(kv.Value)) continue;
                    _mapCotThoiGian[kv.Key] = kv.Value;
                    _danhSachThoiGianGoc.Add(kv.Key);
                }
                return;
            }
            foreach (DataColumn col in _dtXuLy.Columns)
            {
                string name = col.ColumnName;
                if (string.IsNullOrWhiteSpace(name)) continue;
                if (_isTanBinh)
                {
                    if (name.Equals("Thang_2", StringComparison.OrdinalIgnoreCase) ||
                       (name.StartsWith("Tuan_", StringComparison.OrdinalIgnoreCase) && name.EndsWith("_T6", StringComparison.OrdinalIgnoreCase)))
                    {
                        continue;
                    }
                }
                if (name.StartsWith("Tuan_") || name.StartsWith("Thang_"))
                {
                    string tenHienThi = name;
                    if (name.StartsWith("Tuan_"))
                    {
                        string[] p = name.Split('_');
                        if (p.Length == 3)
                        {
                            tenHienThi = $"Tuần {p[1]} Tháng {p[2].Replace("T", "")}";
                        }
                    }
                    else if (name.StartsWith("Thang_"))
                    {
                        string[] p = name.Split('_');
                        if (p.Length >= 2)
                        {
                            tenHienThi = $"Tháng {p[1]}";
                        }
                    }
                    _mapCotThoiGian[tenHienThi] = name;
                    if (!_danhSachThoiGianGoc.Contains(tenHienThi))
                    {
                        _danhSachThoiGianGoc.Add(tenHienThi);
                    }
                }
            }
            _danhSachThoiGianGoc = _danhSachThoiGianGoc.OrderBy(item =>
            {
                int thang = 0;
                int tuan = 0;
                string[] parts = item.Split(' ');
                if (item.StartsWith("Tuần") && parts.Length >= 4)
                {
                    int.TryParse(parts[1], out tuan);
                    int.TryParse(parts[3], out thang);
                }
                else if (item.StartsWith("Tháng") && parts.Length >= 2)
                {
                    int thangKetQua = 0;
                    int.TryParse(parts[1], out thangKetQua);
                    thang = thangKetQua - 1;
                    tuan = 5;
                }
                return (thang * 10) + tuan;
            }).ToList();
        }
        private void LoadComboboxThoiGian()
        {
            _isUpdatingCombos = true;
            ComboBox[] combos = { combobox_GiaTriTuanThang_1, combobox_GiaTriTuanThang_2, combobox_GiaTriTuanThang_3, combobox_GiaTriTuanThang_4 };
            foreach (var cb in combos)
            {
                cb.BeginUpdate();
                cb.Items.Clear();
                cb.Items.Add("");
                cb.Items.AddRange(_danhSachThoiGianGoc.ToArray());
                cb.EndUpdate();
            }
            _isUpdatingCombos = false;
        }
        private void ComboboxThoiGian_Changed(object? sender, EventArgs e)
        {
            if (_isUpdatingCombos) return;
            _isUpdatingCombos = true;
            string v1 = combobox_GiaTriTuanThang_1.Text;
            string v2 = combobox_GiaTriTuanThang_2.Text;
            string v3 = combobox_GiaTriTuanThang_3.Text;
            string v4 = combobox_GiaTriTuanThang_4.Text;
            List<string> daChon = new List<string> { v1, v2, v3, v4 }.Where(x => !string.IsNullOrEmpty(x)).ToList();
            void RefreshCombo(ComboBox cb, string valCuaNo)
            {
                cb.BeginUpdate();
                cb.Items.Clear();
                cb.Items.Add("");
                foreach (string item in _danhSachThoiGianGoc)
                {
                    if (!daChon.Contains(item) || item == valCuaNo)
                    {
                        cb.Items.Add(item);
                    }
                }
                cb.Text = valCuaNo;
                cb.EndUpdate();
            }
            RefreshCombo(combobox_GiaTriTuanThang_1, v1);
            RefreshCombo(combobox_GiaTriTuanThang_2, v2);
            RefreshCombo(combobox_GiaTriTuanThang_3, v3);
            RefreshCombo(combobox_GiaTriTuanThang_4, v4);
            _isUpdatingCombos = false;
            MapComboboxToGrid();
        }
        private void MapComboboxToGrid()
        {
            void SetGridColumn(string comboValue, string colNameGrid)
            {
                var col = kryptonDataGridView1.Columns[colNameGrid];
                if (string.IsNullOrEmpty(comboValue))
                {
                    col.HeaderText = "Chưa chọn";
                    col.DataPropertyName = "";
                }
                else
                {
                    col.HeaderText = comboValue;
                    col.DataPropertyName = _mapCotThoiGian[comboValue];
                }
            }
            SetGridColumn(combobox_GiaTriTuanThang_1.Text, "CotGiaTri1");
            SetGridColumn(combobox_GiaTriTuanThang_2.Text, "CotGiaTri2");
            SetGridColumn(combobox_GiaTriTuanThang_3.Text, "CotGiaTri3");
            SetGridColumn(combobox_GiaTriTuanThang_4.Text, "CotGiaTri4");
        }
        private void CauHinhLuoiGiaoDien()
        {
            var dgv = kryptonDataGridView1;
            // 1. Khóa vẽ để tránh nhấp nháy và lỗi đồng bộ
            dgv.SuspendLayout();
            try
            {
                // 2. Tối ưu hiệu năng render (bật DoubleBuffered)
                typeof(DataGridView).GetProperty("DoubleBuffered",
                    System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
                    ?.SetValue(dgv, true, null);
                dgv.AutoGenerateColumns = false;
                dgv.Columns.Clear();
                dgv.AllowUserToAddRows = false;
                dgv.ReadOnly = true;
                dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgv.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
                dgv.RowTemplate.Height = 30;
                dgv.RowHeadersVisible = false;
                dgv.EnableHeadersVisualStyles = false;
                // Định dạng Header chuyên nghiệp
                dgv.ColumnHeadersDefaultCellStyle.Font = new Font(Module_HeThong.TenFontHeThong, 9f, FontStyle.Bold);
                dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgv.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
                dgv.ColumnHeadersHeight = 55;
                dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
                // 3. Định nghĩa các cột
                AddColumn(dgv, "STT", "STT", 45, DataGridViewContentAlignment.MiddleCenter);
                AddColumn(dgv, "HoVaTen", Module_HeThong.TieuDeCot.HoVaTen, 220, DataGridViewContentAlignment.MiddleLeft, "HoVaTen");
                AddColumn(dgv, "SoHieu", Module_HeThong.TieuDeCot.SoHieu, 60, DataGridViewContentAlignment.MiddleCenter, "SoHieu");
                AddColumn(dgv, "DonVi", Module_HeThong.TieuDeCot.DonVi, 60, DataGridViewContentAlignment.MiddleCenter, "DonVi");
                AddColumn(dgv, "TinhTrang", "Tình trạng", 60, DataGridViewContentAlignment.MiddleCenter, "TinhTrang");
                if (_isTanBinh) dgv.Columns["TinhTrang"]!.Visible = false;   // TB/HV: không theo dõi tình trạng công tác
                for (int i = 1; i <= 4; i++)
                {
                    AddColumn(dgv, $"CotGiaTri{i}", $"Giá trị {i}", 60, DataGridViewContentAlignment.MiddleCenter);
                }
                AddColumn(dgv, "KetQuaPhanLoai", "Kết quả", 90, DataGridViewContentAlignment.MiddleCenter, "KetQuaTinhToan");
                AddColumn(dgv, "colGhiChu", Module_HeThong.TieuDeCot.GhiChu, 150, DataGridViewContentAlignment.MiddleLeft, "GhiChu");
                // 4. 🔥 GIẢI PHÁP CHO FORM TRẮNG: Gán DataSource sau khi đã cấu hình xong cấu trúc
                if (_dvHienThi != null)
                {
                    dgv.DataSource = _dvHienThi;
                }
                dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            finally
            {
                dgv.ResumeLayout();
            }
        }
        // Hàm bổ trợ để code ngắn gọn, an toàn, tránh lỗi copy-paste
        private void AddColumn(DataGridView dgv, string name, string header, int weight, DataGridViewContentAlignment align, string dataProp = "")
        {
            var col = new DataGridViewTextBoxColumn
            {
                Name = name,
                HeaderText = header,
                DataPropertyName = dataProp,
                FillWeight = weight
            };
            col.DefaultCellStyle.Alignment = align;
            dgv.Columns.Add(col);
        }
        private void KryptonDataGridView1_CellPainting(
      object? sender,
      DataGridViewCellPaintingEventArgs e)
        {
            try
            {
                // VALIDATION
                if (sender is not DataGridView dgv)
                    return;
                if (e.RowIndex < 0 ||
                    e.ColumnIndex < 0)
                {
                    return;
                }
                if (e.RowIndex >= dgv.Rows.Count ||
                    e.ColumnIndex >= dgv.Columns.Count)
                {
                    return;
                }
                DataGridViewColumn column =
                    dgv.Columns[e.ColumnIndex];
                if (!column.Visible)
                    return;
                string colName = column.Name;
                bool isSelected =
                    (e.State & DataGridViewElementStates.Selected) != 0;
                // CỘT STT
                if (colName == "STT")
                {
                    // KHÔNG VẼ BORDER NỮA
                    // Để DataGridView tự render border mặc định
                    e.Paint(
                        e.CellBounds,
                        DataGridViewPaintParts.Background |
                        DataGridViewPaintParts.SelectionBackground);
                    string sttText =
                        (e.RowIndex + 1).ToString();
                    Color textColor =
                        isSelected
                        ? e.CellStyle!.SelectionForeColor
                        : e.CellStyle!.ForeColor;
                    TextRenderer.DrawText(
                        e.Graphics!,
                        sttText,
                        e.CellStyle.Font,
                        e.CellBounds,
                        textColor,
                        TextFormatFlags.HorizontalCenter |
                        TextFormatFlags.VerticalCenter |
                        TextFormatFlags.EndEllipsis |
                        TextFormatFlags.NoPadding);
                    e.Handled = true;
                    return;
                }
                // CỘT HỌ VÀ TÊN
                if (colName == "HoVaTen")
                {
                    if (dgv.Rows[e.RowIndex].DataBoundItem
                        is not DataRowView drv)
                    {
                        return;
                    }
                    bool isLoai1 =
                        drv.Row.Table.Columns.Contains("IsLoai1") &&
                        drv.Row.Field<bool?>("IsLoai1") == true;
                    // Không phải loại 1
                    if (!isLoai1)
                        return;
                    // VẼ NỀN + BORDER
                    // KHÔNG VẼ TEXT MẶC ĐỊNH
                    e.Paint(
                        e.CellBounds,
                        DataGridViewPaintParts.Background |
                        //DataGridViewPaintParts.Border |
                        DataGridViewPaintParts.SelectionBackground);
                    // ICON ngôi sao tự vẽ + cache dùng chung (Module_IconLuoi)
                    const int paddingLeft = 6;
                    const int paddingText = 6;
                    int xIcon =
                        e.CellBounds.X + paddingLeft;
                    int matPhaiIcon = Module_IconLuoi.VeTrongO(e.Graphics!, Module_IconLuoi.Loai.Sao, e.CellBounds, xIcon,
                                                              Module_IconLuoi.CoTheoDpi(dgv));
                    // TEXT
                    string hoTen =
                        drv.Row.Field<string>("HoVaTen") ?? "";
                    if (!string.IsNullOrWhiteSpace(hoTen))
                    {
                        int textX =
                            matPhaiIcon + paddingText;
                        Rectangle textBounds =
                            new Rectangle(
                                textX,
                                e.CellBounds.Y,
                                e.CellBounds.Width - (textX - e.CellBounds.X),
                                e.CellBounds.Height);
                        Color textColor =
                            isSelected
                            ? e.CellStyle!.SelectionForeColor
                            : e.CellStyle!.ForeColor;
                        TextRenderer.DrawText(
                            e.Graphics!,
                            hoTen,
                            e.CellStyle.Font,
                            textBounds,
                            textColor,
                            TextFormatFlags.Left |
                            TextFormatFlags.VerticalCenter |
                            TextFormatFlags.EndEllipsis |
                            TextFormatFlags.NoPadding);
                    }
                    e.Handled = true;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(
                    $"CellPainting Error: {ex}");
            }
        }
        private void ThietLapToolTip()
        {
            if (toolTip1 != null)
            {
                Module_GoiY.Gan(kryptonButton1_TinhToan, "Bắt đầu tính toán phân loại thi đua (Loại 1, 2, 3, 4)\ndựa trên 4 mốc thời gian Tuần/Tháng mà " + Module_HeThong.Tu_dong_chi + " đã chọn.");
                Module_GoiY.Gan(kryptonButton_LamMoiCacOTimKiem, "Xóa bỏ các điều kiện tìm kiếm hiện tại để hiển thị lại toàn bộ quân số.");
                Module_GoiY.Gan(kryptonButton1_Dong, "Đóng cửa sổ làm việc này và quay trở về màn hình trước đó.");
            }
        }
        private void KryptonDataGridView1_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || kryptonDataGridView1.Rows[e.RowIndex].DataBoundItem is not DataRowView rv)
                return;
            try
            {
                string Get(string col) => rv.Row.Table.Columns.Contains(col) ? rv[col]?.ToString()?.Trim() ?? "" : "";
                string Fix(string v) => string.IsNullOrWhiteSpace(v) ? "0" : v;
                string hoTen = Get("HoVaTen").ToUpper();
                string donVi = Get("DonVi");
                string soHieu = Get("SoHieu");
                StringBuilder sb = new StringBuilder();
                sb.AppendLine($"Họ và tên: {hoTen}");
                sb.AppendLine($"Số hiệu: {soHieu}  |  Đơn vị: {donVi}");
                bool coDuLieuLogic = false;
                foreach (var dot in Module_LichXet.LichXet(Module_CheDoDoiTuong.Hien))
                {
                    bool coDuLieuThangNay = false;
                    StringBuilder sbThang = new StringBuilder();
                    for (int w = 1; w <= dot.CotTuan.Length; w++)
                    {
                        string val = Get(dot.CotTuan[w - 1]);
                        if (!string.IsNullOrWhiteSpace(val))
                        {
                            sbThang.AppendLine($"  + {Module_LichXet.NhanTuan(dot, w)}: Loại {val}");
                            coDuLieuThangNay = true;
                        }
                    }
                    string kq = Get(dot.CotKetQua);
                    if (!string.IsNullOrWhiteSpace(kq))
                    {
                        sbThang.AppendLine($"  => Kết quả thi đua {Module_LichXet.NhanThang(dot.ThangKetQua, dot.NamKetQua)}: Loại {kq.ToUpper()}");
                        coDuLieuThangNay = true;
                    }
                    if (coDuLieuThangNay)
                    {
                        sb.Append(sbThang.ToString());
                        coDuLieuLogic = true;
                    }
                }
                if (!coDuLieuLogic)
                {
                    sb.AppendLine("Chưa có dữ liệu đánh giá tuần hoặc kết quả tháng.");
                }
                sb.AppendLine("TỔNG CỘNG CHỈ TIÊU:");
                sb.AppendLine($" - {Module_HeThong.Loai_1}: {Fix(Get("TS_Loai1"))} lần");
                sb.AppendLine($" - {Module_HeThong.Loai_2}: {Fix(Get("TS_Loai2"))} lần");
                sb.AppendLine($" - {Module_HeThong.Loai_3}: {Fix(Get("TS_Loai3"))} lần");
                sb.AppendLine($" - {Module_HeThong.Loai_4}: {Fix(Get("TS_Loai4"))} lần");
                MessageBox.Show(sb.ToString(), "Chi tiết hồ sơ thi đua", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Lỗi hiển thị chi tiết: {ex.Message}");
            }
        }
        private void kryptonButton1_Dong_Click(object? sender, EventArgs e)
        {
            if (!GiuTrongRAM) { Close(); return; }
            toolTip1?.Hide(this);
            Hide();   // trang bên dưới (Thống kê) hiện lại; form + dữ liệu giữ trong RAM cho lần mở sau
        }
        private void UpdateLabels(int tongSo, int l1, int l2, int l3, int l4)
        {
            toolStripStatusLabel1.Text =
                $"Tổng quân số: {tongSo} {Module_HeThong.Tu_Dong_Chi}";
            toolStripStatusLabel2.Visible = l1 > 0;
            toolStripStatusLabel2.Text =
                $"{Module_HeThong.Loai_1}: {l1} {Module_HeThong.Tu_Dong_Chi}";
            toolStripStatusLabel3.Visible = l2 > 0;
            toolStripStatusLabel3.Text =
                $"{Module_HeThong.Loai_2}: {l2} {Module_HeThong.Tu_Dong_Chi}";
            toolStripStatusLabel4.Visible = l3 > 0;
            toolStripStatusLabel4.Text =
                $"{Module_HeThong.Loai_3}: {l3} {Module_HeThong.Tu_Dong_Chi}";
            toolStripStatusLabel5.Visible = l4 > 0;
            toolStripStatusLabel5.Text =
                $"{Module_HeThong.Loai_4}: {l4} {Module_HeThong.Tu_Dong_Chi}";
        }
        private void CauHinhUI_StatusStrip()
        {
            var danhSachLabels = new[] {
                toolStripStatusLabel1,
                toolStripStatusLabel2,
                toolStripStatusLabel3,
                toolStripStatusLabel4,
                toolStripStatusLabel5
            };
            foreach (var lbl in danhSachLabels)
            {
                if (lbl != null)
                {
                    lbl.Font = new Font(lbl.Font, FontStyle.Regular);
                    lbl.Spring = true;
                    lbl.TextAlign = ContentAlignment.MiddleCenter;
                }
            }
            Module_GiaoDien_3_9_ThiDua_TinhPhanLoaiThang.CanTraiThanhTrangThai(statusStrip1);   // chỉ tác dụng ở kiểu "Hiện đại"
        }
        private void LoadComboboxDonVi()
        {
            comboBox_TimKiemDonVi.Items.Clear();
            comboBox_TimKiemDonVi.Items.Add(Module_HeThong.Tat_Ca);
            _thuTuDonVi = DanhSachDonViTrongBang();
            foreach (var dv in _thuTuDonVi) comboBox_TimKiemDonVi.Items.Add(dv);
            comboBox_TimKiemDonVi.SelectedIndex = 0;
            comboBox_XepLoaiThiDua.Items.Clear();
            comboBox_XepLoaiThiDua.Items.AddRange(new string[] { Module_HeThong.Tat_Ca, Module_HeThong.Loai_1, Module_HeThong.Loai_2, Module_HeThong.Loai_3, Module_HeThong.Loai_4 });
            comboBox_XepLoaiThiDua.SelectedIndex = 0;
            comboBox_TimKiemTinhTrang.Items.Clear();
            comboBox_TimKiemTinhTrang.Items.AddRange(new string[] { Module_HeThong.Tat_Ca, Module_HeThong.TT_DANG_CONG_TAC, Module_HeThong.TT_CHUYEN_CONG_TAC });
            comboBox_TimKiemTinhTrang.SelectedIndex = 0;
            // Tân binh / Học viên: không theo dõi tình trạng công tác (khóa huấn luyện ngắn rồi giải tán) => ẩn ô lọc + cột
            Module_BoCucThichUng.AnCapTrongHang(label1, comboBox_TimKiemTinhTrang, _isTanBinh);
            comboBox_LocGhiChu.Items.Clear();
            comboBox_LocGhiChu.Items.Add(Module_HeThong.Tat_Ca);   // danh sách ghi chú do ApDungBoLoc nạp
            comboBox_LocGhiChu.SelectedIndex = 0;
        }
        private List<string> _thuTuDonVi = new();
        private List<string> DanhSachDonViTrongBang()
            => _dtXuLy.AsEnumerable().Select(r => r.Field<string>("DonVi")).Where(x => !string.IsNullOrEmpty(x))
                      .Distinct().OrderBy(x => x).Select(x => x!.Trim()).ToList();
        // Ô gõ tên: chờ 200 ms sau phím cuối mới lọc. Chọn combo: lọc ngay (bản cũ chờ 300 ms cho cả combo => cảm giác ì).
        private async void BoLoc_Changed(object? sender, EventArgs e)
        {
            if (_isUpdatingCombos || _dvHienThi == null) return;
            _ctsFilter?.Cancel();
            _ctsFilter = new CancellationTokenSource();
            var token = _ctsFilter.Token;
            try
            {
                if (ReferenceEquals(sender, textBox_TimKiemTheoTen)) await Task.Delay(200, token);
                token.ThrowIfCancellationRequested();
                ApDungBoLoc();
            }
            catch (OperationCanceledException) { }
            catch (Exception ex) { Debug.WriteLine("Lỗi Filter: " + ex.Message); }
        }
        private static string GiaTriCombo(ComboBox cb)
        {
            string v = cb.SelectedIndex > 0 ? (cb.SelectedItem?.ToString() ?? "") : (cb.SelectedIndex < 0 ? cb.Text : "");
            v = v.Trim();
            return v == Module_HeThong.Tat_Ca ? "" : v;
        }
        private void ApDungBoLoc()
        {
            if (_dvHienThi == null || IsDisposed) return;
            string ten = textBox_TimKiemTheoTen.Text;
            string dv = GiaTriCombo(comboBox_TimKiemDonVi);
            string loai = GiaTriCombo(comboBox_XepLoaiThiDua);
            string tinhTrang = GiaTriCombo(comboBox_TimKiemTinhTrang);
            string ghiChu = GiaTriCombo(comboBox_LocGhiChu);
            string filter = BuildFilterString(ten, dv, loai, tinhTrang, ghiChu);
            // BỘ LỌC KÉP: combo Đơn vị / Ghi chú chỉ còn giá trị có người khớp MỌI bộ lọc khác (giữ giá trị đang chọn)
            if (_dtXuLy != null)
            {
                string[] tu = Module_BoLocKhenThuong.TachTuKhoa(ten);
                var tcDv = new Module_BoLocKhenThuong.TieuChiKep<DataRow>(dv, r => Module_BoLocKhenThuong.Chuoi(r, "DonVi"), laDonVi: true);
                var tcGc = new Module_BoLocKhenThuong.TieuChiKep<DataRow>(ghiChu, r =>
                {
                    string g = Module_BoLocKhenThuong.Chuoi(r, COT_GHICHU_LOC);
                    return g.Length == 0 ? GHICHU_TRONG : g;
                });
                DataRow[] dong;
                lock (_dataLock) dong = Module_BoLocKhenThuong.DongConSong(_dtXuLy);
                Module_BoLocKhenThuong.LocKep(dong, r =>
                    (loai.Length == 0 || string.Equals(Module_BoLocKhenThuong.Chuoi(r, "KetQuaTinhToan"), loai, StringComparison.OrdinalIgnoreCase))
                    && (tinhTrang.Length == 0 || string.Equals(Module_BoLocKhenThuong.Chuoi(r, "TinhTrang"), tinhTrang, StringComparison.OrdinalIgnoreCase))
                    && Module_BoLocKhenThuong.KhopCotTimKiem(r, tu), tcDv, tcGc);
                var dsGhiChu = Module_BoLocKhenThuong.SapABC(tcGc.Con.Where(x => x != GHICHU_TRONG));
                if (tcGc.Con.Contains(GHICHU_TRONG)) dsGhiChu.Insert(0, GHICHU_TRONG);
                _isUpdatingCombos = true;
                try
                {
                    Module_BoLocKhenThuong.NapLaiCombo(comboBox_TimKiemDonVi,
                        Module_BoLocKhenThuong.SapTheoThuTuChuan(tcDv.Con, _thuTuDonVi), Module_HeThong.Tat_Ca);
                    if (Module_BoLocKhenThuong.NapLaiCombo(comboBox_LocGhiChu, dsGhiChu, Module_HeThong.Tat_Ca))
                        Module_BoLocKhenThuong.DatRongDanhSach(comboBox_LocGhiChu);
                }
                finally { _isUpdatingCombos = false; }
            }
            if (string.Equals(_dvHienThi.RowFilter ?? "", filter, StringComparison.Ordinal)) { CapNhatThongKeStatus(); return; }
            // GIA CỐ: Tạm dừng đồng bộ của BindingContext để Grid không "nhìn" thấy thay đổi
            var cm = kryptonDataGridView1.DataSource != null ? BindingContext?[kryptonDataGridView1.DataSource] : null;
            cm?.SuspendBinding();
            try
            {
                lock (_dataLock) _dvHienThi.RowFilter = filter;
            }
            finally { cm?.ResumeBinding(); }
            CapNhatThongKeStatus();
        }
        private string BuildFilterString(string ten, string dv, string loai, string tinhTrang, string ghiChu)
        {
            var dk = new List<string>(5);
            // Tên / số hiệu: KHÔNG phân biệt dấu, hoa/thường; nhiều từ thì từ nào cũng phải có
            if (_dtXuLy != null && _dtXuLy.Columns.Contains(Module_BoLocKhenThuong.COT_TIM_KIEM))
            {
                string t = Module_BoLocKhenThuong.DieuKienTimKiem(ten);
                if (t.Length > 0) dk.Add(t);
            }
            else if (ten.Trim().Length > 0) dk.Add($"HoVaTen LIKE '%{Module_BoLocKhenThuong.ThoatLike(ten.Trim())}%'");
            // So sánh "=" chỉ thoát nháy đơn (bản cũ thoát cả [ ] * % như LIKE nên đơn vị có dấu ngoặc vuông không bao giờ khớp)
            if (dv.Length > 0) dk.Add(Module_DonVi.DieuKienRowFilter("DonVi", dv));
            if (loai.Length > 0) dk.Add($"KetQuaTinhToan = '{Module_BoLocKhenThuong.ThoatBang(loai)}'");
            if (tinhTrang.Length > 0) dk.Add($"TinhTrang = '{Module_BoLocKhenThuong.ThoatBang(tinhTrang)}'");
            if (ghiChu.Length > 0)
                dk.Add($"[{COT_GHICHU_LOC}] = '{(ghiChu == GHICHU_TRONG ? "" : Module_BoLocKhenThuong.ThoatBang(ghiChu))}'");
            return string.Join(" AND ", dk);
        }
        private void CapNhatThongKeStatus()
        {
            if (this.IsDisposed || _dvHienThi == null) return;
            // Lấy dữ liệu an toàn ra một List để đếm, không duyệt trực tiếp DataView
            List<string> ketQuaList = new List<string>();
            lock (_dataLock) // Đảm bảo đồng bộ với BoLoc_Changed
            {
                try
                {
                    foreach (DataRowView rowView in _dvHienThi)
                    {
                        // Chỉ lấy những dòng không bị xóa/ẩn
                        if (rowView.Row.RowState == DataRowState.Deleted) continue;
                        string? hoTen = rowView["HoVaTen"]?.ToString();
                        if (string.IsNullOrWhiteSpace(hoTen)) continue;
                        ketQuaList.Add(rowView["KetQuaTinhToan"]?.ToString()?.Trim() ?? "");
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine("Lỗi khi đọc DataView: " + ex.Message);
                    return;
                }
            }
            // Đếm trên List đã copy (hoàn toàn an toàn)
            int tongSo = ketQuaList.Count;
            int loai1 = ketQuaList.Count(k => k == Module_HeThong.Loai_1);
            int loai2 = ketQuaList.Count(k => k == Module_HeThong.Loai_2);
            int loai3 = ketQuaList.Count(k => k == Module_HeThong.Loai_3);
            int loai4 = ketQuaList.Count(k => k == Module_HeThong.Loai_4);
            // Cập nhật UI
            if (this.InvokeRequired)
                this.Invoke(new Action(() => UpdateLabels(tongSo, loai1, loai2, loai3, loai4)));
            else
                UpdateLabels(tongSo, loai1, loai2, loai3, loai4);
        }
        private void kryptonButton_LamMoiCacOTimKiem_Click(object? sender, EventArgs e)
        {
            _ctsFilter?.Cancel();
            _isUpdatingCombos = true;   // đặt lại 4 ô mà không bắn 4 lượt lọc lẻ tẻ
            try
            {
                textBox_TimKiemTheoTen.Text = "";
                if (comboBox_TimKiemDonVi.Items.Count > 0) comboBox_TimKiemDonVi.SelectedIndex = 0;
                if (comboBox_XepLoaiThiDua.Items.Count > 0) comboBox_XepLoaiThiDua.SelectedIndex = 0;
                if (comboBox_TimKiemTinhTrang.Items.Count > 0) comboBox_TimKiemTinhTrang.SelectedIndex = 0;
                if (comboBox_LocGhiChu.Items.Count > 0) comboBox_LocGhiChu.SelectedIndex = 0;
            }
            finally { _isUpdatingCombos = false; }
            ApDungBoLoc();
        }
        private void troVeThongKe_ToolStripMenuItem_Click(object? sender, EventArgs e) => kryptonButton1_Dong.PerformClick();
        private void xuatDuLieu_ToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            if (_dvHienThi == null || _dvHienThi.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để xuất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            bool coDuLieuThucTe = false;
            foreach (DataRowView drv in _dvHienThi)
            {
                string? hoTen = drv["HoVaTen"]?.ToString();
                if (!string.IsNullOrWhiteSpace(hoTen))
                {
                    coDuLieuThucTe = true;
                    break;
                }
            }
            if (!coDuLieuThucTe)
            {
                MessageBox.Show("Không có dữ liệu hợp lệ để xuất (danh sách trống)!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (_isCalculating)
            {
                MessageBox.Show("Hệ thống đang tính toán, vui lòng đợi trong giây lát!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string h1 = combobox_GiaTriTuanThang_1.Text;
            string h2 = combobox_GiaTriTuanThang_2.Text;
            string h3 = combobox_GiaTriTuanThang_3.Text;
            string h4 = combobox_GiaTriTuanThang_4.Text;
            if (string.IsNullOrEmpty(h1) || string.IsNullOrEmpty(h2) || string.IsNullOrEmpty(h3) || string.IsNullOrEmpty(h4))
            {
                var result = MessageBox.Show(
                  $"{Module_HeThong.Tu_Dong_Chi} chưa chọn đủ giá trị thi đua (Tuần - Tháng) để đưa vào xuất báo cáo.\n\n" +
                  $"{Module_HeThong.Tu_Dong_Chi} có muốn tiếp tục mở giao diện xuất tệp không?",
                  "Xác nhận",
                  MessageBoxButtons.YesNo,
                  MessageBoxIcon.Question);
                if (result == DialogResult.No) return;
                if (string.IsNullOrEmpty(h1)) h1 = "Kết quả Tuần 1";
                if (string.IsNullOrEmpty(h2)) h2 = "Kết quả Tuần 2";
                if (string.IsNullOrEmpty(h3)) h3 = "Kết quả Tuần 3";
                if (string.IsNullOrEmpty(h4)) h4 = "Kết quả Tuần 4";
            }
            using var f = new Form3_10_ThiDua_XuatExcelTinhToan(_dvHienThi, _mapCotThoiGian, h1, h2, h3, h4);
            f.ShowDialog();
        }
    }
}