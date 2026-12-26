//using System.Diagnostics;
//using BangHienThi = PhanMemThiDua2026.Module_TraCuuGanDay.BangHienThi;
//using Color = System.Drawing.Color;
//using Font = System.Drawing.Font;
//namespace PhanMemThiDua2026
//{
//    /// <summary>
//    /// Tra cứu (chỉ xem) thi đua, khen thưởng, xếp loại các năm cũ của 1 CBCS chọn ở Form2_2_PhanLoai_DanhSach, theo Số hiệu.
//    /// Dữ liệu + quy tắc năm: Module_TraCuuGanDay. Đọc mọi tệp 1 lần khi mở; đổi "Thời gian lọc" chỉ dựng lại lưới.
//    /// Là trang phụ nhúng đè lên Form2_2_PhanLoai_DanhSach (Form1_5_HeThong_KhungChinh.HienTrangPhu); đóng thì ẩn, trả dữ liệu và giữ khung trong RAM cho lần sau.
//    /// </summary>
//    public partial class Form2_11_PhanLoai_TraCuuThiDuaGanDay : Form
//    {
//        // Tỷ trọng cột bảng khen thưởng, cùng thứ tự với Module_TraCuuGanDay.CotKhenThuong
//        private static readonly float[] TyTrongKhenThuong = { 70, 120, 105, 100, 125, 175, 95, 100, 95, 95 };
//        private const int DongKhenThuong = 2;          // dòng của thẻ khen thưởng trong tableLayoutPanel1
//        private const int CaoKhenThuongToiThieu = 240; // px thiết kế (96 DPI): màn hình thấp vẫn giữ thẻ đủ xem vài dòng
//        private const int CaoDongKhenThuong = 54;      // px thiết kế: dòng khen thưởng; chừa 1 dòng khi lưới trống
//        private bool _dangHenCanhCao;
//        private readonly List<(string TieuDe, BangHienThi Bang)> _dangHien = new();
//        private readonly Font _fontKhongTimThay;
//        private CancellationTokenSource? _huy;      // lượt tra cứu đang chạy
//        private Module_TraCuuGanDay.KetQua? _ketQua;
//        private string _soHieu = "";
//        private string _hoVaTen = "";
//        private string _donVi = "";
//        private int _namHeThong;

//        /// <summary>Người dùng đóng trang (nút Đóng / Esc) => nơi mở đưa trang Phân loại trở lại.</summary>
//        public event Action? DaDong;

//        public Form2_11_PhanLoai_TraCuuThiDuaGanDay()
//        {
//            InitializeComponent();
//            Module_GoiY.Gan(kryptonButton_XuatData, "Xuất kết quả tra cứu ra tệp Excel");
//            Module_GoiY.Gan(kryptonButton_Dong, "Đóng cửa sổ tra cứu");
//            Module_BieuTuongNut.ApDung(this);   // biểu tượng nút: Hiện đại = tự vẽ, Cổ điển = ảnh gốc nhúng trong exe
//            Module_GiaoDien_2_11_PhanLoai_TraCuuThiDuaGanDay.ApDung(this);   // giao diện kiểu web - chỉ trình bày
//            _fontKhongTimThay = new Font(Module_HeThong.TenFontHeThong, 9F, FontStyle.Italic);
//            comboBox_ThoiGianLoc.SelectedIndex = 0;
//            comboBox_ThoiGianLoc.SelectedIndexChanged += (_, _) => HienKetQua();
//            kryptonButton_XuatData.Enabled = false;
//            // Thẻ khen thưởng cao theo dữ liệu; phần thừa dồn vào dòng đệm cuối thay vì nới thẻ ra, đẩy IV, V xuống đáy
//            tableLayoutPanel1.RowStyles[DongKhenThuong] = new RowStyle(SizeType.Absolute, CaoKhenThuongToiThieu * DeviceDpi / 96f);
//            tableLayoutPanel1.RowCount = 6;
//            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
//            kryptonDataGridView_KhenThuong.ColumnHeadersHeightChanged += (_, _) => HenCanhCaoKhenThuong();
//            kryptonDataGridView_KhenThuong.RowHeightChanged += (_, _) => HenCanhCaoKhenThuong();
//            Disposed += (_, _) =>
//            {
//                _huy?.Cancel();
//                _fontKhongTimThay.Dispose();
//            };
//        }

//        /// <summary>Đổi trang sang CBCS này và tra cứu lại (mỗi lần mở đều đọc mới; tệp không đổi thì chỉ vài mili giây).</summary>
//        public void HienNguoi(string soHieu, string hoVaTen, string donVi)
//        {
//            GiaiPhongDuLieu();
//            _soHieu = soHieu.Trim();
//            _hoVaTen = hoVaTen.Trim();
//            _donVi = donVi.Trim();
//            Text = $"Thông tin thi đua khen thưởng gần đây - {_hoVaTen}";
//            label_HoVaTen.Text = _hoVaTen;
//            label_SoHieu.Text = $"Số hiệu: {_soHieu}";
//            label_DonVi.Text = $"Đơn vị hiện tại: {_donVi}";
//            toolStripStatusLabel1.Text = $"Người khai thác: {Module_TaiKhoan.TenTaiKhoan_RAM}";
//            _ = TraCuuAsync();
//        }

//        public void ChonNutDong()
//        {
//            ActiveControl = kryptonButton_Dong;   // phím bấm không còn rơi xuống lưới Form2_2_PhanLoai_DanhSach nằm phía dưới
//            kryptonButton_Dong.Focus();
//        }

//        /// <summary>
//        /// Ẩn trang và trả dữ liệu; khung giao diện giữ lại trong RAM để lần sau mở ngay.
//        /// <paramref name="veTrangPhanLoai"/> = false: đang chuyển sang trang menu khác.
//        /// </summary>
//        public void DongTrang(bool veTrangPhanLoai = true)
//        {
//            Hide();
//            GiaiPhongDuLieu();
//            if (veTrangPhanLoai) DaDong?.Invoke();
//        }

//        private void GiaiPhongDuLieu()
//        {
//            _huy?.Cancel();
//            _huy = null;
//            _ketQua = null;
//            _dangHien.Clear();
//            foreach (var luoi in CacLuoi()) luoi.Rows.Clear();
//            kryptonButton_XuatData.Enabled = false;
//            UseWaitCursor = false;
//        }

//        private DataGridView[] CacLuoi() => new DataGridView[]
//        {
//            kryptonDataGridView_ThiDua, kryptonDataGridView_KhenThuong,
//            kryptonDataGridView_XepLoaiCanBo, kryptonDataGridView_XepLoaiDangVien
//        };

//        private async Task TraCuuAsync()
//        {
//            using var huy = new CancellationTokenSource();
//            _huy = huy;
//            UseWaitCursor = true;
//            try
//            {
//                _namHeThong = Module_HeThong.LayNamHeThong();
//                var ketQua = await Module_TraCuuGanDay.TraCuuAsync(Module_DanduongGPS.ThuMucLichSuThiDua, _soHieu, huy.Token);
//                if (IsDisposed || _huy != huy) return;   // đã đóng trang hoặc chọn người khác
//                _ketQua = ketQua;
//                HienKetQua();
//                kryptonButton_XuatData.Enabled = true;
//            }
//            catch (OperationCanceledException) { }
//            catch (Exception ex)
//            {
//                Debug.WriteLine("[Form2_11_PhanLoai_TraCuuThiDuaGanDay] tra cứu: " + ex);
//                if (IsDisposed || _huy != huy) return;
//                MessageBox.Show("Không tra cứu được dữ liệu năm cũ.\nChi tiết: " + ex.Message, Module_HeThong.TieuDe_Loi,
//                    MessageBoxButtons.OK, MessageBoxIcon.Error);
//            }
//            finally
//            {
//                if (_huy == huy)
//                {
//                    _huy = null;
//                    if (!IsDisposed) UseWaitCursor = false;
//                }
//            }
//        }

//        private void HienKetQua()
//        {
//            var kq = _ketQua;
//            if (kq == null) return;
//            int soNam = comboBox_ThoiGianLoc.SelectedIndex switch { 1 => 3, 2 => 5, _ => 0 };
//            int[] namThiDua = Module_TraCuuGanDay.ChonNamThiDua(kq, _namHeThong, soNam);
//            int[] namKhen = Module_TraCuuGanDay.ChonNamKhenThuong(kq, _namHeThong, soNam);
//            _dangHien.Clear();
//            string khoangThiDua = KhoangNam(namThiDua), khoangKhen = KhoangNam(namKhen);
//            Them(the_ThiDua, kryptonDataGridView_ThiDua, "II", $"Thông tin thi đua {khoangThiDua}",
//                Module_TraCuuGanDay.BangTheoNam(kq, namThiDua, "Thi đua", d => d.ThiDua));
//            Them(the_KhenThuong, kryptonDataGridView_KhenThuong, "III", $"Thông tin khen thưởng {khoangKhen}",
//                Module_TraCuuGanDay.BangKhenThuong(kq, namKhen));
//            Them(the_XepLoaiCanBo, kryptonDataGridView_XepLoaiCanBo, "IV", $"Thông tin xếp loại cán bộ {khoangThiDua}",
//                Module_TraCuuGanDay.BangTheoNam(kq, namThiDua, "Xếp loại cán bộ", d => d.XepLoaiCanBo));
//            Them(the_XepLoaiDangVien, kryptonDataGridView_XepLoaiDangVien, "V", $"Thông tin xếp loại đảng viên {khoangThiDua}",
//                Module_TraCuuGanDay.BangTheoNam(kq, namThiDua, "Xếp loại đảng viên", d => d.XepLoaiDangVien));
//            BoChonCacLuoi();
//            CanhCaoKhenThuong();

//            // Khoảng năm thực có trên bảng (mảng tăng dần), vd "2018 - 2025"; 1 năm thì "năm 2025"
//            static string KhoangNam(int[] nam) => nam.Length == 0 ? ""
//                : nam[0] == nam[^1] ? $"năm {nam[0]}" : $"{nam[0]} - {nam[^1]}";

//            // Trên màn hình phần I là thông tin CBCS nên bảng bắt đầu từ II; tệp Excel tự đánh số lại từ I
//            void Them(TheBoGocF4 the, DataGridView luoi, string soMuc, string tieuDe, BangHienThi bang)
//            {
//                the.TieuDe = $"{soMuc}. {tieuDe}";
//                DoLenLuoi(luoi, bang, luoi == kryptonDataGridView_KhenThuong);
//                _dangHien.Add((tieuDe, bang));
//            }
//        }

//        private void DoLenLuoi(DataGridView luoi, BangHienThi bang, bool laKhenThuong)
//        {
//            int Px(int v) => (int)Math.Round(v * DeviceDpi / 96.0);
//            luoi.SuspendLayout();
//            try
//            {
//                luoi.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
//                luoi.Rows.Clear();
//                // Dòng khen thưởng cao, thoáng; chữ dài hơn nữa thì dòng tự cao thêm
//                luoi.RowTemplate.MinimumHeight = Px(laKhenThuong ? CaoDongKhenThuong : 28);
//                luoi.RowTemplate.Height = luoi.RowTemplate.MinimumHeight;
//                // Cùng bộ cột như lần trước thì giữ nguyên, chỉ thay dòng
//                bool giuCot = luoi.Columns.Count == bang.Cot.Length
//                    && luoi.Columns.Cast<DataGridViewColumn>().Select(c => c.HeaderText).SequenceEqual(bang.Cot);
//                if (!giuCot) luoi.Columns.Clear();
//                for (int i = 0; !giuCot && i < bang.Cot.Length; i++)
//                {
//                    var cot = new DataGridViewTextBoxColumn
//                    {
//                        Name = "cot" + i,
//                        HeaderText = bang.Cot[i],
//                        SortMode = DataGridViewColumnSortMode.NotSortable,
//                        AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
//                        FillWeight = laKhenThuong ? TyTrongKhenThuong[i] : 100,
//                        MinimumWidth = Px(laKhenThuong ? 88 : 70)
//                    };
//                    cot.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
//                    cot.DefaultCellStyle.WrapMode = laKhenThuong ? DataGridViewTriState.True : DataGridViewTriState.False;
//                    if (i == 0)   // cột tên dòng / năm: rộng cố định, không xuống dòng
//                    {
//                        cot.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
//                        cot.Width = Px(laKhenThuong ? 88 : 180);
//                        cot.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
//                    }
//                    cot.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
//                    luoi.Columns.Add(cot);
//                }
//                for (int r = 0; r < bang.Dong.Count; r++)
//                {
//                    int viTri = luoi.Rows.Add(bang.Dong[r].Cast<object>().ToArray());
//                    for (int c = 0; c < bang.Cot.Length; c++)
//                    {
//                        string? lyDo = bang.LyDo[r][c];
//                        if (lyDo == null) continue;
//                        var o = luoi.Rows[viTri].Cells[c];
//                        o.ToolTipText = lyDo;
//                        o.Style.ForeColor = Color.FromArgb(148, 163, 184);
//                        o.Style.SelectionForeColor = Color.FromArgb(148, 163, 184);
//                        o.Style.Font = _fontKhongTimThay;
//                    }
//                }
//                // Nội dung dài (vd "Về việc") xuống dòng, dòng cao theo chữ
//                if (laKhenThuong) luoi.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
//            }
//            finally
//            {
//                luoi.ResumeLayout();
//            }
//        }

//        private void BoChonCacLuoi()
//        {
//            foreach (var luoi in CacLuoi())
//            {
//                luoi.CurrentCell = null;
//                luoi.ClearSelection();
//            }
//        }

//        private async void kryptonButton_XuatData_Click(object? sender, EventArgs e)
//        {
//            if (_ketQua == null || _dangHien.Count == 0) return;
//            string tenAnToan = string.Concat(_soHieu.Split(Path.GetInvalidFileNameChars()));
//            using var sfd = new SaveFileDialog
//            {
//                ClientGuid = Module_HeThong.NhoThuMuc_TraCuu,
//                Title = "Chọn nơi lưu tệp Excel thông tin thi đua, khen thưởng",
//                Filter = Module_HeThong.BoLoc_Excel,
//                FileName = $"ThongTinThiDuaKhenThuong_{tenAnToan}_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx",
//            };
//            if (sfd.ShowDialog(this) != DialogResult.OK) return;
//            string duongDan = sfd.FileName;
//            // Chốt đúng nội dung đang hiện: người dùng đổi bộ lọc trong lúc ghi cũng không ảnh hưởng tệp
//            var cacPhan = _dangHien.ToList();
//            var thongTin = new[]
//            {
//                $"Họ và tên: {_hoVaTen}     Số hiệu: {_soHieu}     Đơn vị hiện tại: {_donVi}",
//                $"Thời gian lọc: {comboBox_ThoiGianLoc.Text}"
//            };
//            string chuNut = kryptonButton_XuatData.Values.Text;
//            kryptonButton_XuatData.Enabled = false;
//            kryptonButton_XuatData.Values.Text = "Đang tạo...";
//            try
//            {
//                await Task.Run(() => Module_TraCuuGanDay.XuatExcel(duongDan, thongTin, cacPhan));
//                Module_NhatKy.GhiNhatKy(Module_TaiKhoan.TenTaiKhoan_RAM, "Xuất Excel thông tin thi đua khen thưởng gần đây",
//                    $"Tệp: {Path.GetFileName(duongDan)}");
//                Module_XuatNhapDuLieuThiDua.MoVaChonTepTrongExplorer(duongDan);
//            }
//            catch (Exception ex)
//            {
//                Debug.WriteLine("[Form2_11_PhanLoai_TraCuuThiDuaGanDay] xuất Excel: " + ex);
//                MessageBox.Show("Không xuất được tệp Excel.\nChi tiết: " + ex.Message, Module_HeThong.TieuDe_Loi,
//                    MessageBoxButtons.OK, MessageBoxIcon.Error);
//            }
//            finally
//            {
//                if (!IsDisposed)
//                {
//                    kryptonButton_XuatData.Values.Text = chuNut;
//                    kryptonButton_XuatData.Enabled = _ketQua != null;
//                }
//            }
//        }

//        private void kryptonButton_Dong_Click(object? sender, EventArgs e) => DongTrang();

//        private void tableLayoutPanel1_SizeChanged(object? sender, EventArgs e) => CanhCaoKhenThuong();

//        // Dòng/tiêu đề lưới đổi cao liên tiếp (tự dãn theo chữ) => gom lại tính 1 lần
//        private void HenCanhCaoKhenThuong()
//        {
//            if (_dangHenCanhCao || !IsHandleCreated || IsDisposed) return;
//            _dangHenCanhCao = true;
//            BeginInvoke(() =>
//            {
//                _dangHenCanhCao = false;
//                if (!IsDisposed) CanhCaoKhenThuong();
//            });
//        }

//        /// <summary>
//        /// Thẻ khen thưởng cao vừa đủ tiêu đề + các dòng đang có (ít dòng thì thẻ gọn, IV, V nằm ngay dưới).
//        /// Nhiều dòng quá chỗ trống: thẻ lấp chỗ trống và lưới tự cuộn; màn hình thấp: giữ tối thiểu, cả trang cuộn.
//        /// </summary>
//        private void CanhCaoKhenThuong()
//        {
//            var khung = tableLayoutPanel1;
//            var luoi = kryptonDataGridView_KhenThuong;
//            float tiLe = DeviceDpi / 96f;
//            int caoLuoi = luoi.ColumnHeadersHeight + (luoi.Height - luoi.ClientSize.Height) + 2;
//            if (luoi.Rows.Count == 0) caoLuoi += (int)Math.Round(CaoDongKhenThuong * tiLe);
//            foreach (DataGridViewRow dong in luoi.Rows) caoLuoi += dong.Height;
//            float canCao = caoLuoi + the_KhenThuong.Padding.Vertical + the_KhenThuong.Margin.Vertical;
//            float caoCoDinh = khung.Padding.Vertical + khung.RowStyles.Cast<RowStyle>()
//                .Where((d, i) => i != DongKhenThuong && d.SizeType == SizeType.Absolute).Sum(d => d.Height);
//            float conTrong = khung.Height - caoCoDinh;
//            float cao = canCao <= conTrong ? canCao : Math.Max(conTrong, Math.Min(canCao, CaoKhenThuongToiThieu * tiLe));
//            bool cuon = cao > conTrong + 0.5f;
//            var cu = khung.RowStyles[DongKhenThuong];
//            if (cu.SizeType == SizeType.Absolute && Math.Abs(cu.Height - cao) < 1 && khung.AutoScroll == cuon) return;
//            khung.RowStyles[DongKhenThuong] = new RowStyle(SizeType.Absolute, cao);
//            khung.AutoScroll = cuon;
//        }

//        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
//        {
//            if (keyData == Keys.Escape)
//            {
//                DongTrang();
//                return true;
//            }
//            return base.ProcessCmdKey(ref msg, keyData);
//        }
//    }
//}

using System.Diagnostics;
using BangHienThi = PhanMemThiDua2026.Module_TraCuuGanDay.BangHienThi;
using Color = System.Drawing.Color;
using Font = System.Drawing.Font;
namespace PhanMemThiDua2026
{
    /// <summary>
    /// Tra cứu (chỉ xem) thi đua, khen thưởng, xếp loại các năm cũ của 1 CBCS chọn ở Form2_2_PhanLoai_DanhSach, theo Số hiệu.
    /// Dữ liệu + quy tắc năm: Module_TraCuuGanDay. Đọc mọi tệp 1 lần khi mở; đổi "Thời gian lọc" chỉ dựng lại lưới.
    /// Là trang phụ nhúng đè lên Form2_2_PhanLoai_DanhSach (Form1_5_HeThong_KhungChinh.HienTrangPhu); đóng thì ẩn, trả dữ liệu và giữ khung trong RAM cho lần sau.
    /// </summary>
    public partial class Form2_11_PhanLoai_TraCuuThiDuaGanDay : Form
    {
        // Tỷ trọng cột bảng khen thưởng, cùng thứ tự với Module_TraCuuGanDay.CotKhenThuong
        private static readonly float[] TyTrongKhenThuong = { 70, 120, 105, 100, 125, 175, 95, 100, 95, 95 };
        private const int DongKhenThuong = 2;          // dòng của thẻ khen thưởng trong tableLayoutPanel1
        private const int CaoKhenThuongToiThieu = 240; // px thiết kế (96 DPI): màn hình thấp vẫn giữ thẻ đủ xem vài dòng
        private const int CaoDongKhenThuong = 54;      // px thiết kế: dòng khen thưởng; chừa 1 dòng khi lưới trống
        private bool _dangHenCanhCao;
        private readonly List<(string TieuDe, BangHienThi Bang)> _dangHien = new();
        private readonly Font _fontKhongTimThay;
        private CancellationTokenSource? _huy;      // lượt tra cứu đang chạy
        private Module_TraCuuGanDay.KetQua? _ketQua;
        private string _soHieu = "";
        private string _hoVaTen = "";
        private string _donVi = "";
        private int _namHeThong;

        /// <summary>Người dùng đóng trang (nút Đóng / Esc) => nơi mở đưa trang Phân loại trở lại.</summary>
        public event Action? DaDong;

        public Form2_11_PhanLoai_TraCuuThiDuaGanDay()
        {
            InitializeComponent();
            Module_GoiY.Gan(kryptonButton_XuatData, "Xuất kết quả tra cứu ra tệp Excel");
            Module_GoiY.Gan(kryptonButton_Dong, "Đóng cửa sổ tra cứu");
            Module_BieuTuongNut.ApDung(this);   // biểu tượng nút: Hiện đại = tự vẽ, Cổ điển = ảnh gốc nhúng trong exe
            Module_GiaoDien_2_11_PhanLoai_TraCuuThiDuaGanDay.ApDung(this);   // giao diện kiểu web - chỉ trình bày
            _fontKhongTimThay = new Font(Module_HeThong.TenFontHeThong, 9F, FontStyle.Italic);
            comboBox_ThoiGianLoc.SelectedIndex = 0;
            comboBox_ThoiGianLoc.SelectedIndexChanged += (_, _) => HienKetQua();
            kryptonButton_XuatData.Enabled = false;
            // Thẻ khen thưởng cao theo dữ liệu; phần thừa dồn vào dòng đệm cuối thay vì nới thẻ ra, đẩy IV, V xuống đáy
            tableLayoutPanel1.RowStyles[DongKhenThuong] = new RowStyle(SizeType.Absolute, CaoKhenThuongToiThieu * DeviceDpi / 96f);
            tableLayoutPanel1.RowCount = 6;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            // Không nghe RowHeightChanged / ColumnHeadersHeightChanged: tính lại chiều cao làm đổi chính các giá trị đó => dễ lặp vô tận.
            // Chỉ đo lại khi bề rộng cột đổi; sự kiện phát sinh trong lúc đang đo bị bỏ qua (cờ _dangHenCanhCao).
            kryptonDataGridView_KhenThuong.ColumnWidthChanged += (_, _) => HenCanhCaoKhenThuong();
            Disposed += (_, _) =>
            {
                _huy?.Cancel();
                _fontKhongTimThay.Dispose();
            };
        }

        /// <summary>Đổi trang sang CBCS này và tra cứu lại (mỗi lần mở đều đọc mới; tệp không đổi thì chỉ vài mili giây).</summary>
        public void HienNguoi(string soHieu, string hoVaTen, string donVi)
        {
            GiaiPhongDuLieu();
            _soHieu = soHieu.Trim();
            _hoVaTen = hoVaTen.Trim();
            _donVi = donVi.Trim();
            Text = $"Thông tin thi đua khen thưởng gần đây - {_hoVaTen}";
            label_HoVaTen.Text = _hoVaTen;
            label_SoHieu.Text = $"Số hiệu: {_soHieu}";
            label_DonVi.Text = $"Đơn vị hiện tại: {_donVi}";
            toolStripStatusLabel1.Text = $"Người khai thác: {Module_TaiKhoan.TenTaiKhoan_RAM}";
            _ = TraCuuAsync();
        }

        public void ChonNutDong()
        {
            ActiveControl = kryptonButton_Dong;   // phím bấm không còn rơi xuống lưới Form2_2_PhanLoai_DanhSach nằm phía dưới
            kryptonButton_Dong.Focus();
        }

        /// <summary>
        /// Ẩn trang và trả dữ liệu; khung giao diện giữ lại trong RAM để lần sau mở ngay.
        /// <paramref name="veTrangPhanLoai"/> = false: đang chuyển sang trang menu khác.
        /// </summary>
        public void DongTrang(bool veTrangPhanLoai = true)
        {
            Hide();
            GiaiPhongDuLieu();
            if (veTrangPhanLoai) DaDong?.Invoke();
        }

        private void GiaiPhongDuLieu()
        {
            _huy?.Cancel();
            _huy = null;
            _ketQua = null;
            _dangHien.Clear();
            foreach (var luoi in CacLuoi()) luoi.Rows.Clear();
            kryptonButton_XuatData.Enabled = false;
            UseWaitCursor = false;
        }

        private DataGridView[] CacLuoi() => new DataGridView[]
        {
            kryptonDataGridView_ThiDua, kryptonDataGridView_KhenThuong,
            kryptonDataGridView_XepLoaiCanBo, kryptonDataGridView_XepLoaiDangVien
        };

        private async Task TraCuuAsync()
        {
            using var huy = new CancellationTokenSource();
            _huy = huy;
            UseWaitCursor = true;
            try
            {
                _namHeThong = Module_HeThong.LayNamHeThong();
                var ketQua = await Module_TraCuuGanDay.TraCuuAsync(Module_DanduongGPS.ThuMucLichSuThiDua, _soHieu, huy.Token);
                if (IsDisposed || _huy != huy) return;   // đã đóng trang hoặc chọn người khác
                _ketQua = ketQua;
                HienKetQua();
                kryptonButton_XuatData.Enabled = true;
            }
            catch (OperationCanceledException) { }
            catch (Exception ex)
            {
                Debug.WriteLine("[Form2_11_PhanLoai_TraCuuThiDuaGanDay] tra cứu: " + ex);
                if (IsDisposed || _huy != huy) return;
                MessageBox.Show("Không tra cứu được dữ liệu năm cũ.\nChi tiết: " + ex.Message, Module_HeThong.TieuDe_Loi,
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (_huy == huy)
                {
                    _huy = null;
                    if (!IsDisposed) UseWaitCursor = false;
                }
            }
        }

        private void HienKetQua()
        {
            var kq = _ketQua;
            if (kq == null) return;
            int soNam = comboBox_ThoiGianLoc.SelectedIndex switch { 1 => 3, 2 => 5, _ => 0 };
            int[] namThiDua = Module_TraCuuGanDay.ChonNamThiDua(kq, _namHeThong, soNam);
            int[] namKhen = Module_TraCuuGanDay.ChonNamKhenThuong(kq, _namHeThong, soNam);
            _dangHien.Clear();
            string khoangThiDua = KhoangNam(namThiDua), khoangKhen = KhoangNam(namKhen);
            Them(the_ThiDua, kryptonDataGridView_ThiDua, "II", $"Thông tin thi đua {khoangThiDua}",
                Module_TraCuuGanDay.BangTheoNam(kq, namThiDua, "Thi đua", d => d.ThiDua));
            Them(the_KhenThuong, kryptonDataGridView_KhenThuong, "III", $"Thông tin khen thưởng {khoangKhen}",
                Module_TraCuuGanDay.BangKhenThuong(kq, namKhen));
            Them(the_XepLoaiCanBo, kryptonDataGridView_XepLoaiCanBo, "IV", $"Thông tin xếp loại cán bộ {khoangThiDua}",
                Module_TraCuuGanDay.BangTheoNam(kq, namThiDua, "Xếp loại cán bộ", d => d.XepLoaiCanBo));
            Them(the_XepLoaiDangVien, kryptonDataGridView_XepLoaiDangVien, "V", $"Thông tin xếp loại đảng viên {khoangThiDua}",
                Module_TraCuuGanDay.BangTheoNam(kq, namThiDua, "Xếp loại đảng viên", d => d.XepLoaiDangVien));
            BoChonCacLuoi();
            HenCanhCaoKhenThuong();

            // Khoảng năm thực có trên bảng (mảng tăng dần), vd "2018 - 2025"; 1 năm thì "năm 2025"
            static string KhoangNam(int[] nam) => nam.Length == 0 ? ""
                : nam[0] == nam[^1] ? $"năm {nam[0]}" : $"{nam[0]} - {nam[^1]}";

            // Trên màn hình phần I là thông tin CBCS nên bảng bắt đầu từ II; tệp Excel tự đánh số lại từ I
            void Them(TheBoGocF4 the, DataGridView luoi, string soMuc, string tieuDe, BangHienThi bang)
            {
                the.TieuDe = $"{soMuc}. {tieuDe}";
                DoLenLuoi(luoi, bang, luoi == kryptonDataGridView_KhenThuong);
                _dangHien.Add((tieuDe, bang));
            }
        }

        private void DoLenLuoi(DataGridView luoi, BangHienThi bang, bool laKhenThuong)
        {
            int Px(int v) => (int)Math.Round(v * DeviceDpi / 96.0);
            luoi.SuspendLayout();
            try
            {
                luoi.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
                luoi.Rows.Clear();
                // Dòng khen thưởng cao, thoáng; chữ dài hơn nữa thì dòng tự cao thêm
                luoi.RowTemplate.MinimumHeight = Px(laKhenThuong ? CaoDongKhenThuong : 28);
                luoi.RowTemplate.Height = luoi.RowTemplate.MinimumHeight;
                // Cùng bộ cột như lần trước thì giữ nguyên, chỉ thay dòng
                bool giuCot = luoi.Columns.Count == bang.Cot.Length
                    && luoi.Columns.Cast<DataGridViewColumn>().Select(c => c.HeaderText).SequenceEqual(bang.Cot);
                if (!giuCot) luoi.Columns.Clear();
                for (int i = 0; !giuCot && i < bang.Cot.Length; i++)
                {
                    var cot = new DataGridViewTextBoxColumn
                    {
                        Name = "cot" + i,
                        HeaderText = bang.Cot[i],
                        SortMode = DataGridViewColumnSortMode.NotSortable,
                        AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                        FillWeight = laKhenThuong ? TyTrongKhenThuong[i] : 100,
                        MinimumWidth = Px(laKhenThuong ? 88 : 70)
                    };
                    cot.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    cot.DefaultCellStyle.WrapMode = laKhenThuong ? DataGridViewTriState.True : DataGridViewTriState.False;
                    if (i == 0)   // cột tên dòng / năm: rộng cố định, không xuống dòng
                    {
                        cot.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                        cot.Width = Px(laKhenThuong ? 88 : 180);
                        cot.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
                    }
                    cot.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    luoi.Columns.Add(cot);
                }
                for (int r = 0; r < bang.Dong.Count; r++)
                {
                    int viTri = luoi.Rows.Add(bang.Dong[r].Cast<object>().ToArray());
                    for (int c = 0; c < bang.Cot.Length; c++)
                    {
                        string? lyDo = bang.LyDo[r][c];
                        if (lyDo == null) continue;
                        var o = luoi.Rows[viTri].Cells[c];
                        o.ToolTipText = lyDo;
                        o.Style.ForeColor = Color.FromArgb(148, 163, 184);
                        o.Style.SelectionForeColor = Color.FromArgb(148, 163, 184);
                        o.Style.Font = _fontKhongTimThay;
                    }
                }
            }
            finally
            {
                luoi.ResumeLayout();
            }
        }

        private void BoChonCacLuoi()
        {
            foreach (var luoi in CacLuoi())
            {
                luoi.CurrentCell = null;
                luoi.ClearSelection();
            }
        }

        private async void kryptonButton_XuatData_Click(object? sender, EventArgs e)
        {
            if (_ketQua == null || _dangHien.Count == 0) return;
            string tenAnToan = string.Concat(_soHieu.Split(Path.GetInvalidFileNameChars()));
            using var sfd = new SaveFileDialog
            {
                ClientGuid = Module_HeThong.NhoThuMuc_TraCuu,
                Title = "Chọn nơi lưu tệp Excel thông tin thi đua, khen thưởng",
                Filter = Module_HeThong.BoLoc_Excel,
                FileName = $"ThongTinThiDuaKhenThuong_{tenAnToan}_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx",
            };
            if (sfd.ShowDialog(this) != DialogResult.OK) return;
            string duongDan = sfd.FileName;
            // Chốt đúng nội dung đang hiện: người dùng đổi bộ lọc trong lúc ghi cũng không ảnh hưởng tệp
            var cacPhan = _dangHien.ToList();
            var thongTin = new[]
            {
                $"Họ và tên: {_hoVaTen}     Số hiệu: {_soHieu}     Đơn vị hiện tại: {_donVi}",
                $"Thời gian lọc: {comboBox_ThoiGianLoc.Text}"
            };
            string chuNut = kryptonButton_XuatData.Values.Text;
            kryptonButton_XuatData.Enabled = false;
            kryptonButton_XuatData.Values.Text = "Đang tạo...";
            try
            {
                await Task.Run(() => Module_TraCuuGanDay.XuatExcel(duongDan, thongTin, cacPhan));
                Module_NhatKy.GhiNhatKy(Module_TaiKhoan.TenTaiKhoan_RAM, "Xuất Excel thông tin thi đua khen thưởng gần đây",
                    $"Tệp: {Path.GetFileName(duongDan)}");
                Module_XuatNhapDuLieuThiDua.MoVaChonTepTrongExplorer(duongDan);
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[Form2_11_PhanLoai_TraCuuThiDuaGanDay] xuất Excel: " + ex);
                MessageBox.Show("Không xuất được tệp Excel.\nChi tiết: " + ex.Message, Module_HeThong.TieuDe_Loi,
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (!IsDisposed)
                {
                    kryptonButton_XuatData.Values.Text = chuNut;
                    kryptonButton_XuatData.Enabled = _ketQua != null;
                }
            }
        }

        private void kryptonButton_Dong_Click(object? sender, EventArgs e) => DongTrang();

        private void tableLayoutPanel1_SizeChanged(object? sender, EventArgs e) => HenCanhCaoKhenThuong();

        // Gom nhiều thay đổi liên tiếp thành 1 lần đo. Cờ giữ nguyên TRONG LÚC đo nên việc đo không tự gọi lại chính nó.
        private void HenCanhCaoKhenThuong()
        {
            if (_dangHenCanhCao || !IsHandleCreated || IsDisposed) return;
            _dangHenCanhCao = true;
            BeginInvoke(() =>
            {
                try
                {
                    if (IsDisposed) return;
                    bool cuonTruoc = tableLayoutPanel1.AutoScroll;
                    DoLaiKhenThuong();
                    // Thanh cuộn trang vừa hiện/ẩn => bề rộng đổi => đo thêm đúng 1 lần (không lặp tiếp)
                    if (tableLayoutPanel1.AutoScroll != cuonTruoc) DoLaiKhenThuong();
                }
                finally
                {
                    _dangHenCanhCao = false;
                }
            });
        }

        private void DoLaiKhenThuong()
        {
            // Nội dung dài (vd "Về việc") xuống dòng, dòng cao theo chữ
            kryptonDataGridView_KhenThuong.AutoResizeRows(DataGridViewAutoSizeRowsMode.AllCells);
            CanhCaoKhenThuong();
        }

        /// <summary>
        /// Thẻ khen thưởng cao vừa đủ tiêu đề + các dòng đang có (ít dòng thì thẻ gọn, IV, V nằm ngay dưới).
        /// Nhiều dòng quá chỗ trống: thẻ lấp chỗ trống và lưới tự cuộn; màn hình thấp: giữ tối thiểu, cả trang cuộn.
        /// </summary>
        private void CanhCaoKhenThuong()
        {
            var khung = tableLayoutPanel1;
            var luoi = kryptonDataGridView_KhenThuong;
            float tiLe = DeviceDpi / 96f;
            int caoLuoi = luoi.ColumnHeadersHeight + (luoi.Height - luoi.ClientSize.Height) + 2;
            if (luoi.Rows.Count == 0) caoLuoi += (int)Math.Round(CaoDongKhenThuong * tiLe);
            foreach (DataGridViewRow dong in luoi.Rows) caoLuoi += dong.Height;
            float canCao = caoLuoi + the_KhenThuong.Padding.Vertical + the_KhenThuong.Margin.Vertical;
            float caoCoDinh = khung.Padding.Vertical + khung.RowStyles.Cast<RowStyle>()
                .Where((d, i) => i != DongKhenThuong && d.SizeType == SizeType.Absolute).Sum(d => d.Height);
            float conTrong = khung.Height - caoCoDinh;
            float cao = canCao <= conTrong ? canCao : Math.Max(conTrong, Math.Min(canCao, CaoKhenThuongToiThieu * tiLe));
            bool cuon = cao > conTrong + 0.5f;
            var cu = khung.RowStyles[DongKhenThuong];
            if (cu.SizeType == SizeType.Absolute && Math.Abs(cu.Height - cao) < 1 && khung.AutoScroll == cuon) return;
            khung.RowStyles[DongKhenThuong] = new RowStyle(SizeType.Absolute, cao);
            khung.AutoScroll = cuon;
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                DongTrang();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}