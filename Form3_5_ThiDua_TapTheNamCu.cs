using Krypton.Toolkit;
///TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026
using ClosedXML.Excel;
using Microsoft.Data.Sqlite;
using System.Data;
namespace PhanMemThiDua2026
{
    //TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026
    // Bố cục cùng kiểu Form3_3_ThiDua_TapThe (thi đua tập thể năm hiện tại): bảng ở giữa, dưới là thẻ
    // "Cập nhật phân loại/danh hiệu thi đua" (Đơn vị | Kỳ | Loại | Cập nhật) + thẻ "Lệnh điều hướng"; thêm thẻ chọn năm ở trên.
    public partial class Form3_5_ThiDua_TapTheNamCu : Form
    {
        private readonly string _thuMucLichSuPath = Module_DanduongGPS.ThuMucLichSuThiDua;
        public Form3_5_ThiDua_TapTheNamCu()
        {
            InitializeComponent();
            Module_HinhVe.GanHinhCSDL(pictureBox1, tim: false);
            DinhMenuChuotPhai();                // trước ApDung: mục "Làm mới" mới thêm cũng được gắn biểu tượng
            Module_BieuTuongNut.ApDung(this);   // biểu tượng nút: Hiện đại = tự vẽ, Cổ điển = ảnh gốc nhúng trong exe
            Module_GiaoDien_3_5_ThiDua_TapTheNamCu.ApDung(this);   // giao diện kiểu web, cùng mẫu Form3_3_ThiDua_TapThe - chỉ đổi trình bày
            // Đổi ô đang chọn (bấm chuột hoặc phím mũi tên) => đổi đơn vị + kỳ đang thao tác
            this.kryptonDataGridView1.CurrentCellChanged += (_, _) => DongBoTheoOChon();
            // Chọn đơn vị ở ô => tô đúng ô trên bảng + hiện kết quả đang lưu
            this.comboBox_ChonDonVi.SelectedIndexChanged += (_, _) => { if (!_dangDongBo) { ChonOTrenLuoi(); HienGiaTriDangLuu(); } };
        }
        private async void Form3_5_ThiDua_TapTheNamCu_Load(object? sender, EventArgs e)
        {
            this.SuspendLayout();
            try
            {
                // 1. Khởi tạo cấu hình Giao diện & Control
                KhoiTaoComboBoxThangVaPhanLoai();
                InitToolTips();
                Module_MenuChuotPhai.TichHopGiaoDien(contextMenuStrip1);
                DinhDangGiaoDienDataGridTongKetThang(kryptonDataGridView1);
                // 2. Tải danh sách CSDL bất đồng bộ
                await TaiDanhSachCoSoDuLieuNamCuAsync();
                // 3. Chủ động gọi load dữ liệu dòng đầu tiên
                if (comboBox1_ChonCscdThiDuaTapTheNamCu.SelectedItem is NamThiDuaTapTheItem itemChon)
                {
                    TaiDuLieuVaoDataGridView(itemChon.DuongDanCSDL);
                }
                // 🌟 Cập nhật số lượng dòng SAU KHI đã nạp dữ liệu vào DataGridView thành công
                CapNhatSoLuongDongDataGrid();
                // 4. Đăng ký sự kiện SelectedIndexChanged SAU CÙNG
                this.comboBox1_ChonCscdThiDuaTapTheNamCu.SelectedIndexChanged -= comboBox1_ChonCscdThiDuaTapTheNamCu_SelectedIndexChanged;
                this.comboBox1_ChonCscdThiDuaTapTheNamCu.SelectedIndexChanged += comboBox1_ChonCscdThiDuaTapTheNamCu_SelectedIndexChanged;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[Lỗi Load Form3_5_ThiDua_TapTheNamCu]: {ex.Message}");
            }
            finally
            {
                this.ResumeLayout(true);
            }
        }
        /// <summary>
        /// Menu chuột phải (không sửa Designer): ẩn "Xóa toàn bộ dữ liệu" (đã có nút Xóa trên form),
        /// thêm "Làm mới" lên đầu = bấm nút Làm mới.
        /// </summary>
        private void DinhMenuChuotPhai()
        {
            xoaToanBoDuLieu_ToolStripMenuItem.Available = false;
            xoaTimKiem_ToolStripMenuItem.Available = false;     // form không có ô tìm kiếm
            xuatDuLieuRaTepExcel_ToolStripMenuItem.Text = "Xuất tệp Excel";
            xuatDuLieuRaTepExcel_ToolStripMenuItem.ShortcutKeyDisplayString = "Ctrl+E";
            xuatDuLieuRaTepExcel_ToolStripMenuItem.Click += (_, _) => XuatTepExcel();
            var lamMoi = new ToolStripMenuItem { Name = "lamMoi_ToolStripMenuItem", Text = "Làm mới", ShortcutKeyDisplayString = "F5" };
            lamMoi.Click += (_, _) => kryptonButton1_LamMoi.PerformClick();
            contextMenuStrip1.Items.Insert(0, lamMoi);   // gắn vào menu TRƯỚC để lấy đúng cỡ ảnh của menu (ImageScalingSize)
            Module_BieuTuongNut.GanBieuTuongChoMucThem(this, lamMoi);
        }
        // Phím tắt đồng bộ phần mềm: F5 Làm mới, Ctrl+E Xuất tệp Excel (bắt ở đây, menu chỉ hiện chữ phím tắt)
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            try
            {
                if (Module_PhimTat.XuLy(
                    keyData,
                    actionLamMoi: () => kryptonButton1_LamMoi.PerformClick(),                     // F5
                    actionXuatExcel: () => xuatDuLieuRaTepExcel_ToolStripMenuItem.PerformClick())) // Ctrl+E
                {
                    return true;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Lỗi phím tắt Form3_5_ThiDua_TapTheNamCu: " + ex.Message);
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
        // ===================== XUẤT TỆP EXCEL (cùng mẫu Form3_3_ThiDua_TapThe - thi đua tập thể năm hiện tại) =====================
        private static string LayTenTieuDoan()
        {
            try
            {
                using var cn = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(Module_DanduongGPS.DuongDanCSDL2, chiDoc: true));
                cn.Open();
                using var cmd = cn.CreateCommand();
                cmd.CommandText = "SELECT TenTieuDoan FROM ThongTin WHERE ID = 1";
                var kq = cmd.ExecuteScalar();
                if (kq != null && kq != DBNull.Value)
                {
                    string chuoi = kq.ToString()!.Trim();
                    string giaiMa = Module_BaoMatAES.GiaiMa(chuoi);
                    return string.IsNullOrEmpty(giaiMa) ? chuoi : giaiMa;
                }
            }
            catch { }
            return string.Empty;
        }
        private void XuatTepExcel()
        {
            // 1. Kiểm tra: đã chọn năm + lưới có dòng dữ liệu
            if (comboBox1_ChonCscdThiDuaTapTheNamCu.SelectedItem is not NamThiDuaTapTheItem itemChon)
            {
                MessageBox.Show("Vui lòng chọn năm cần xuất dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var cacKy = Module_ThiDuaTapThe.CacKy;
            var cacDong = kryptonDataGridView1.Rows.Cast<DataGridViewRow>().Where(r => !r.IsNewRow).ToList();
            if (!kryptonDataGridView1.Visible || !kryptonDataGridView1.Columns.Contains(CotKhoaDonVi) || cacDong.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu hợp lệ để xuất Excel.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // 2. Thông tin cơ bản
            string tenDonVi = LayTenTieuDoan();
            if (string.IsNullOrWhiteSpace(tenDonVi)) tenDonVi = "ĐƠN VỊ";
            string tenHienThi = char.ToUpperInvariant(tenDonVi[0]) + tenDonVi.Substring(1).ToLowerInvariant();
            string nam = itemChon.TenHienThi;   // năm của tệp năm cũ đang chọn (không phải năm hệ thống)
            string tenFile = $"BẢNG THỐNG KÊ PHÂN LOẠI THI ĐUA TẬP THỂ {tenDonVi} NĂM {nam}_{DateTime.Now:HHmmss}.xlsx";
            foreach (char c in Path.GetInvalidFileNameChars()) tenFile = tenFile.Replace(c, '_');
            using SaveFileDialog sfd = new()
            {
                ClientGuid = Module_HeThong.NhoThuMuc_ThiDuaTapThe,
                FileName = tenFile,
                Filter = Module_HeThong.BoLoc_Excel,
                AddExtension = true,
                OverwritePrompt = true
            };
            if (sfd.ShowDialog() != DialogResult.OK) return;
            try
            {
                Cursor.Current = Cursors.WaitCursor;
                using var wb = new XLWorkbook();
                var ws = wb.Worksheets.Add("ThongKe");
                // Tổng kết năm lưu mức phân loại (Loại 1..4) thì đổi sang danh hiệu; đã là danh hiệu thì giữ nguyên
                var mapTongKetNam = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                {
                    [Module_HeThong.Loai_1] = Form3_3_ThiDua_TapThe.DanhHieu_Loai1,
                    [Module_HeThong.Loai_2] = Form3_3_ThiDua_TapThe.DanhHieu_Loai2,
                    [Module_HeThong.Loai_3] = Form3_3_ThiDua_TapThe.DanhHieu_Loai3,
                    [Module_HeThong.Loai_4] = Form3_3_ThiDua_TapThe.DanhHieu_Loai4,
                    [Module_HeThong.PL_KHONG_PL] = string.Empty
                };
                int soCotExcel = cacKy.Count + 1;
                string cotCuoi = XLHelper.GetColumnLetterFromNumber(soCotExcel);
                // Tiêu đề
                var titleRange = ws.Range($"A1:{cotCuoi}1");
                titleRange.Merge();
                titleRange.Value = $"KẾT QUẢ PHÂN LOẠI TẬP THỂ {tenDonVi} NĂM {nam}";
                titleRange.Style.Font.Bold = true;
                titleRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                titleRange.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                // Hàng tiêu đề cột
                ws.Cell(3, 1).Value = Module_HeThong.TieuDeCot.DonVi;
                for (int i = 0; i < cacKy.Count; i++)
                    ws.Cell(3, i + 2).Value = cacKy[i].TieuDe;
                var headerRange = ws.Range($"A3:{cotCuoi}3");
                headerRange.Style.Font.Bold = true;
                headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                headerRange.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                headerRange.Style.Fill.BackgroundColor = XLColor.FromArgb(217, 234, 211);
                // Dữ liệu: đơn vị cấp trên + mỗi đơn vị trực thuộc 1 dòng
                int dong = 3;
                foreach (var rowNguon in cacDong)
                {
                    dong++;
                    bool laDonViChinh = string.IsNullOrEmpty(rowNguon.Cells[CotKhoaDonVi].Value?.ToString());
                    ws.Cell(dong, 1).Value = laDonViChinh ? tenHienThi : rowNguon.Cells[CotTenDonVi].Value?.ToString() ?? "";
                    if (laDonViChinh) ws.Cell(dong, 1).Style.Font.Bold = true;
                    for (int i = 0; i < cacKy.Count; i++)
                    {
                        string giaTriGoc = rowNguon.Cells[cacKy[i].Cot].Value?.ToString()?.Trim() ?? string.Empty;
                        bool laTongKetNam = cacKy[i].Cot == "TongKet_Nam";
                        string giaTriXuat = laTongKetNam && mapTongKetNam.TryGetValue(giaTriGoc, out string? danhHieu) ? danhHieu : giaTriGoc;
                        var cell = ws.Cell(dong, i + 2);
                        cell.Value = giaTriXuat;
                        if (giaTriXuat is Form3_3_ThiDua_TapThe.DanhHieu_Loai1 or Form3_3_ThiDua_TapThe.DanhHieu_Loai2)
                        {
                            cell.Style.Font.Bold = true;
                            cell.Style.Font.FontColor = XLColor.DarkGreen;
                        }
                        else if (giaTriXuat == Form3_3_ThiDua_TapThe.DanhHieu_Loai4)
                        {
                            cell.Style.Font.Bold = true;
                            cell.Style.Font.FontColor = XLColor.DarkRed;
                        }
                    }
                    ws.Row(dong).Height = 36;
                }
                var vungDuLieu = ws.Range($"A4:{cotCuoi}{dong}");
                vungDuLieu.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                vungDuLieu.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                vungDuLieu.Style.Alignment.WrapText = true;
                // Định dạng chung
                var allRange = ws.Range($"A1:{cotCuoi}{dong}");
                allRange.Style.Font.FontName = Module_HeThong.Font_Times_New_Roman;
                allRange.Style.Font.FontSize = 14;
                allRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                ws.Range($"A3:{cotCuoi}{dong}").Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                ws.Columns($"A:{cotCuoi}").AdjustToContents();
                Module_BanQuyen.DongDauExcel(wb);
                Module_ExcelAnToan.LuuAnToan(wb, sfd.FileName);
                Module_NhatKy.GhiNhatKy(Module_TaiKhoan.TenTaiKhoan_RAM, "Xuất dữ liệu Excel",
                    $"Xuất kết quả thi đua tập thể năm {nam} | {Path.GetFileName(sfd.FileName)}");
                if (File.Exists(sfd.FileName)) Module_XuatNhapDuLieuThiDua.MoVaChonTepTrongExplorer(sfd.FileName);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể xuất Excel.\nChi tiết: " + ex.Message, Module_HeThong.TieuDe_Loi, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { Cursor.Current = Cursors.Default; }
        }
        private void kryptonButton_XuatTepExcel_Click(object? sender, EventArgs e) => XuatTepExcel();
        private void InitToolTips()
        {
            if (toolTip1 == null) return;
            try
            {
                toolTip1.IsBalloon = true;
                toolTip1.ToolTipTitle = Module_HeThong.Goi_Y_Thao_Tac;
                toolTip1.ToolTipIcon = ToolTipIcon.Info;
                toolTip1.InitialDelay = 300;
                toolTip1.AutoPopDelay = 2500;
                toolTip1.ReshowDelay = 100;
                toolTip1.ShowAlways = true;
                (Control? control, string noiDung)[] danhSachToolTip =
                {
                    (comboBox1_ChonCscdThiDuaTapTheNamCu, "Chọn năm cần xem / cập nhật"),
                    (comboBox_ChonDonVi, "Chọn đơn vị cần cập nhật (hoặc bấm trực tiếp vào bảng)"),
                    (comboBox1_ChonThang, "Chọn kỳ (tháng / 6 tháng / tổng kết năm) cần cập nhật"),
                    (comboBox_ChonPhanLoai, "Chọn phân loại / danh hiệu thi đua"),
                    (kryptonButton_CapNhatThiDuaTapTheNamCu, "Cập nhật thông tin thi đua tập thể năm cũ"),
                    (kryptonButton1_LamMoi, "Kiểm tra và kết nối lại CSDL, làm tươi lại giao diện"),
                    (kryptonButton_XoaThiDuaTapThe, "Xóa toàn bộ thi đua tập thể của năm đang chọn"),
                    (kryptonButton_XuatTepExcel, "Xuất kết quả thi đua tập thể năm đang chọn ra tệp Excel")
                };
                foreach (var (control, noiDung) in danhSachToolTip)
                {
                    GanToolTipAnToan(control, noiDung);
                }
            }
            catch (Exception ex) when (ex is ObjectDisposedException || ex is InvalidOperationException)
            {
                // Bỏ qua lỗi giao diện Tooltip không đáng có
            }
        }
        private void GanToolTipAnToan(Control? control, string noiDung)
        {
            if (control == null || control.IsDisposed || control.Disposing || string.IsNullOrWhiteSpace(noiDung) || toolTip1 == null)
                return;
            try
            {
                toolTip1.SetToolTip(control, noiDung);
            }
            catch (Exception ex) when (ex is ObjectDisposedException || ex is InvalidOperationException)
            {
                // Ignore
            }
        }
        /// <summary>
        /// Hàm Reload dữ liệu public dùng để các Form khác (như Form3_1_ThiDua_Vo) gọi khi Form3_5_ThiDua_TapTheNamCu đang nằm trên RAM 
        /// nhằm làm tươi toàn bộ CSDL năm cũ và giao diện.
        /// </summary>
        public async Task ReloadDataAsync()
        {
            // Kiểm tra an toàn xem Form hoặc Control đã bị Hủy (Disposed) chưa
            if (this.IsDisposed || !this.IsHandleCreated) return;
            // Đảm bảo thao tác UI luôn chạy đúng trên Thread chính (UI Thread)
            if (this.InvokeRequired)
            {
                // Invoke trả về Task của lần chạy trên luồng giao diện => nơi gọi chờ đến khi nạp xong thật (không phải async void)
                await (Task)this.Invoke(new Func<Task>(ReloadDataAsync));
                return;
            }
            this.SuspendLayout();
            try
            {
                Cursor.Current = Cursors.WaitCursor;
                // 1-2. Xóa dữ liệu cũ trên DataGridView để chuẩn bị nạp lại
                kryptonDataGridView1.DataSource = null;
                // 3. Quét và tải lại danh sách các file CSDL năm cũ trong thư mục
                await TaiDanhSachCoSoDuLieuNamCuAsync();
                // 4. Nếu ComboBox có dữ liệu năm cũ, tự động tải bảng ghi của item đang được chọn
                if (comboBox1_ChonCscdThiDuaTapTheNamCu.SelectedItem is NamThiDuaTapTheItem itemChon)
                {
                    TaiDuLieuVaoDataGridView(itemChon.DuongDanCSDL);
                }
                // 5. Áp dụng lại định dạng UI DataGridView
                DinhDangGiaoDienDataGridTongKetThang(kryptonDataGridView1);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[Lỗi Reload Form3_5_ThiDua_TapTheNamCu]: {ex.Message}");
            }
            finally
            {
                Cursor.Current = Cursors.Default;
                this.ResumeLayout(true);
            }
        }
        // ===================== ĐƠN VỊ ĐANG CHỌN (cùng cách Form3_3_ThiDua_TapThe) =====================
        private const string CotKhoaDonVi = "KhoaDonVi";   // cột ẩn: tên đơn vị lưu trong CSDL, "" = đơn vị cấp trên
        private const string CotTenDonVi = "TenDonVi";
        private bool _dangNapLuoi;
        private bool _dangDongBo;   // đang đồng bộ combo <-> bảng: không xử lý sự kiện vòng lại
        private sealed record MucDonVi(string Khoa, string Ten)
        {
            public override string ToString() => Ten;
        }
        private string _khoaDonViDangChon => (comboBox_ChonDonVi.SelectedItem as MucDonVi)?.Khoa ?? "";
        private void DongBoTheoOChon()
        {
            var o = kryptonDataGridView1.CurrentCell;
            if (_dangNapLuoi || _dangDongBo) return;
            if (o == null || !kryptonDataGridView1.Columns.Contains(CotKhoaDonVi)) return;
            string khoa = o.OwningRow?.Cells[CotKhoaDonVi].Value?.ToString() ?? "";
            _dangDongBo = true;
            try
            {
                comboBox_ChonDonVi.SelectedItem = comboBox_ChonDonVi.Items.Cast<MucDonVi>().FirstOrDefault(m => m.Khoa == khoa);
                // Chọn ô của kỳ nào thì chọn sẵn kỳ đó
                var ky = Module_ThiDuaTapThe.CacKy.FirstOrDefault(k => k.Cot == o.OwningColumn?.Name);
                if (ky.TieuDe != null && !Equals(comboBox1_ChonThang.SelectedItem, ky.TieuDe))
                    comboBox1_ChonThang.SelectedItem = ky.TieuDe;
            }
            finally { _dangDongBo = false; }
            HienGiaTriDangLuu();
        }
        private DataGridViewRow? DongDangChon()
        {
            if (!kryptonDataGridView1.Columns.Contains(CotKhoaDonVi)) return null;
            string khoa = _khoaDonViDangChon;
            return kryptonDataGridView1.Rows.Cast<DataGridViewRow>()
                .FirstOrDefault(r => (r.Cells[CotKhoaDonVi].Value?.ToString() ?? "") == khoa);
        }
        /// <summary>Nạp lại ô chọn đơn vị theo bảng vừa đọc, giữ đơn vị đang chọn nếu năm mới vẫn có (không thì về đơn vị cấp trên).</summary>
        private void NapDanhSachDonVi(IEnumerable<(string Khoa, string Ten)> cacDonVi)
        {
            string khoaCu = _khoaDonViDangChon;
            _dangDongBo = true;
            try
            {
                comboBox_ChonDonVi.BeginUpdate();
                comboBox_ChonDonVi.Items.Clear();
                foreach (var (khoa, ten) in cacDonVi) comboBox_ChonDonVi.Items.Add(new MucDonVi(khoa, ten));
                comboBox_ChonDonVi.EndUpdate();
                if (comboBox_ChonDonVi.Items.Count > 0)
                    comboBox_ChonDonVi.SelectedItem = comboBox_ChonDonVi.Items.Cast<MucDonVi>().FirstOrDefault(m => m.Khoa == khoaCu)
                                                     ?? comboBox_ChonDonVi.Items[0];
            }
            finally { _dangDongBo = false; }
        }
        private void XoaDanhSachDonVi()
        {
            _dangDongBo = true;
            try { comboBox_ChonDonVi.Items.Clear(); }
            finally { _dangDongBo = false; }
        }
        /// <summary>Tiêu đề thẻ cập nhật ghi rõ năm đang thao tác.</summary>
        private void CapNhatTieuDeTheCapNhat()
        {
            string nam = (comboBox1_ChonCscdThiDuaTapTheNamCu.SelectedItem as NamThiDuaTapTheItem)?.TenHienThi ?? "";
            groupBox1.Text = nam.Length == 0
                ? "2. Cập nhật phân loại/danh hiệu thi đua"
                : $"2. Cập nhật phân loại/danh hiệu thi đua năm {nam}";
        }
        private void ChonOTrenLuoi()
        {
            var dong = DongDangChon();
            if (dong == null) return;
            string cot = LayTenCotTheoThang();
            if (!kryptonDataGridView1.Columns.Contains(cot)) cot = CotTenDonVi;
            bool cu = _dangDongBo;
            _dangDongBo = true;   // ô đổi do chính combo: không đồng bộ ngược lại
            try { kryptonDataGridView1.CurrentCell = dong.Cells[cot]; }
            finally { _dangDongBo = cu; }
        }
        /// <summary>Ô phân loại hiện đúng kết quả đang lưu của đơn vị + kỳ đang chọn (trống nếu chưa có).</summary>
        private void HienGiaTriDangLuu()
        {
            if (comboBox_ChonPhanLoai.Items.Count == 0) return;
            string cot = LayTenCotTheoThang();
            var dong = DongDangChon();
            string giaTri = dong != null && kryptonDataGridView1.Columns.Contains(cot)
                ? dong.Cells[cot].Value?.ToString() ?? ""
                : "";
            comboBox_ChonPhanLoai.SelectedIndex = Math.Max(0, comboBox_ChonPhanLoai.Items.IndexOf(giaTri));
        }
        private void comboBox1_ChonCscdThiDuaTapTheNamCu_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (comboBox1_ChonCscdThiDuaTapTheNamCu.SelectedItem is NamThiDuaTapTheItem itemChon)
            {
                TaiDuLieuVaoDataGridView(itemChon.DuongDanCSDL);
            }
        }
        private void comboBox1_ChonThang_SelectedIndexChanged(object? sender, EventArgs e)
        {
            // Xóa sạch dữ liệu phân loại cũ
            comboBox_ChonPhanLoai.Items.Clear();
            if (comboBox1_ChonThang.SelectedItem == null)
                return;
            string thangChon = comboBox1_ChonThang.SelectedItem.ToString() ?? string.Empty;
            // Thêm tùy chọn rỗng lên đầu tiên
            comboBox_ChonPhanLoai.Items.Add(string.Empty);
            // Nếu chọn mốc "Tổng kết năm" -> Load 5 Danh hiệu thi đua năm
            if (thangChon.Equals("Tổng kết năm", StringComparison.OrdinalIgnoreCase))
            {
                comboBox_ChonPhanLoai.Items.AddRange(new object[]
                {
            Form3_3_ThiDua_TapThe.DanhHieu_Loai1, // "ĐVQT"
            Form3_3_ThiDua_TapThe.DanhHieu_Loai2, // "ĐVTT"
            Form3_3_ThiDua_TapThe.DanhHieu_Loai3, // "HTNV"
            Form3_3_ThiDua_TapThe.DanhHieu_Loai4, // "KHTNV"
            Module_HeThong.PL_KHONG_PL                 // "Không PL"
                });
            }
            // Ngược lại các tháng thông thường -> Load 5 Mức phân loại tháng
            else
            {
                comboBox_ChonPhanLoai.Items.AddRange(new object[]
                {
            Module_HeThong.Loai_1,
            Module_HeThong.Loai_2,
            Module_HeThong.Loai_3,
            Module_HeThong.Loai_4,
            Module_HeThong.PL_KHONG_PL
                });
            }
            // Hiện sẵn kết quả đang lưu (chưa có thì mục trống); đổi do bấm bảng thì DongBoTheoOChon tự làm
            if (!_dangDongBo)
            {
                ChonOTrenLuoi();
                HienGiaTriDangLuu();
            }
        }
        private bool KiemTraCoBangThongKeTapThe(string duongDanCSDLCu)
        {
            try
            {
                using var cn = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(duongDanCSDLCu, chiDoc: true));
                cn.Open();
                using var cmd = cn.CreateCommand();
                cmd.CommandText = $@"
                    SELECT COUNT(*)
                    FROM sqlite_master 
                    WHERE type = 'table' AND name = '{Module_CheDoDoiTuong.CBCS_PhanLoaiTapThe}';";
                long count = (long)(cmd.ExecuteScalar() ?? 0);
                return count > 0;
            }
            catch
            {
                return false;
            }
        }
        private void kryptonButton_CapNhatThiDuaTapTheNamCu_Click(object? sender, EventArgs e)
        {
            if (comboBox1_ChonCscdThiDuaTapTheNamCu.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn cơ sở dữ liệu năm cũ trước khi cập nhật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using (Form1_4_HeThong_XacMinhAdmin frmXacMinh = Form1_4_HeThong_XacMinhAdmin.Lay())
            {
                frmXacMinh.TopMost = true;
                frmXacMinh.StartPosition = FormStartPosition.CenterScreen;
                if (frmXacMinh.ShowDialog() != DialogResult.OK)
                {
                    return;
                }
            }
            LuuDuLieuLichSu();
        }
        private async void LuuDuLieuLichSu()
        {
            // 1. Kiểm tra ComboBox CSDL Năm cũ
            if (comboBox1_ChonCscdThiDuaTapTheNamCu.SelectedItem is not NamThiDuaTapTheItem itemChon)
            {
                MessageBox.Show("Vui lòng chọn cơ sở dữ liệu năm cũ trước khi cập nhật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // 2. Kiểm tra ComboBox Tháng
            string tenCot = LayTenCotTheoThang();
            if (string.IsNullOrEmpty(tenCot))
            {
                MessageBox.Show("Vui lòng chọn Tháng cần cập nhật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // 3. Kiểm tra ComboBox Phân loại
            if (comboBox_ChonPhanLoai.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn Loại phân loại thi đua!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string giaTriLoai = comboBox_ChonPhanLoai.SelectedItem.ToString() ?? string.Empty;
            if (comboBox_ChonDonVi.SelectedItem is not MucDonVi mucDonVi)
            {
                MessageBox.Show("Vui lòng chọn đơn vị cần cập nhật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string donVi = mucDonVi.Khoa;
            string tenDonVi = mucDonVi.Ten;
            kryptonButton_CapNhatThiDuaTapTheNamCu.Enabled = false;   // đang ghi ở luồng nền: không cho bấm lặp
            try
            {
                string duongDanCSDLCu = itemChon.DuongDanCSDL;
                // Ghi ở luồng nền: tệp bận thì giao diện không đứng trong lúc chờ.
                // Tệp năm cũ phải có sẵn: bị xóa/di chuyển giữa chừng thì báo lỗi, không tạo tệp rỗng; bận thì chờ tối đa 5 giây
                await Task.Run(() =>
                {
                    using var cn = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(duongDanCSDLCu, khongTaoMoi: true, thoiGianCho: 5));
                    cn.Open();
                    Module_ThiDuaTapThe.BoSungCotDonVi(cn);   // tệp năm cũ lưu từ bản trước chưa có cột đơn vị
                    Module_ThiDuaTapThe.Ghi(cn, donVi, tenCot, giaTriLoai);
                });
                if (IsDisposed) return;
                // Nạp lại dữ liệu lên DataGridView (hoặc UI)
                TaiDuLieuVaoDataGridView(duongDanCSDLCu);
                Module_NhatKy.GhiNhatKy(
                    Module_TaiKhoan.TenTaiKhoan_RAM,
                    $"Cập nhật dữ liệu thi đua tập thể [{tenDonVi} - {comboBox1_ChonThang.Text}: {giaTriLoai}] năm {itemChon.TenHienThi} thành công!",
                    DateTime.Now.ToString(Module_HeThong.DinhDang_NgayGio)
                );
                //MessageBox.Show($"Cập nhật kết quả [{giaTriLoai}] cho [{comboBox1_ChonThang.Text}] năm {itemChon.TenHienThi} thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                // 🌟 Cập nhật thông báo lên ToolStripStatusLabel3 -> Delay 200ms -> Đếm số dòng DataGrid
                string msg = $"Cập nhật dữ liệu thi đua {comboBox1_ChonThang.Text} của năm {itemChon.TenHienThi} thành công!";
                await HienThiThongBaoTamThoiAsync(msg, 200);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Có lỗi xảy ra khi lưu CSDL:\n" + ex.Message, "Lỗi Hệ Thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (!IsDisposed) kryptonButton_CapNhatThiDuaTapTheNamCu.Enabled = true;
            }
        }
        /// <summary>
        /// Cập nhật hiển thị số lượng bản ghi/dòng dữ liệu trên DataGridView
        /// </summary>
        private void CapNhatSoLuongDongDataGrid()
        {
            int soDong = kryptonDataGridView1.Rows.Cast<DataGridViewRow>()
                            .Count(r => !r.IsNewRow); // Loại trừ dòng thêm mới (nếu có)
            toolStripStatusLabel3_ThongBao.Text = $"Tổng số đơn vị: {soDong}";
        }
        /// <summary>
        /// Hiển thị thông báo tạm thời, sau đó chờ 200ms rồi khôi phục lại số dòng trên DataGridView
        /// </summary>
        private async Task HienThiThongBaoTamThoiAsync(string noiDungThongBao, int miliGiayDelay = 200)
        {
            // 1. Hiển thị thông báo tác vụ thành công
            toolStripStatusLabel3_ThongBao.Text = noiDungThongBao;
            // 2. Tạm dừng bất đồng bộ mà không gây treo/đơ giao diện (UI)
            await Task.Delay(miliGiayDelay);
            // 3. Gọi lại hàm đếm dòng dữ liệu
            CapNhatSoLuongDongDataGrid();
        }
        /// <summary>
        /// Hàm trợ giúp ánh xạ từ ComboBox Tháng sang tên cột trong CSDL SQLite
        /// </summary>
        private string LayTenCotTheoThang()
        {
            if (comboBox1_ChonThang.SelectedItem == null)
                return string.Empty;
            string thangChon = comboBox1_ChonThang.SelectedItem.ToString()!;
            return thangChon switch
            {
                "Tháng 12 (Năm cũ)" => "Thang_12_Nam_Cu",
                "Tháng 1" => "Thang_1",
                "Tháng 2" => "Thang_2",
                "Tháng 3" => "Thang_3",
                "Tháng 4" => "Thang_4",
                "Tháng 5" => "Thang_5",
                "6 Tháng đầu năm" => "Sau_Thang_Dau_Nam",
                "Tháng 6" => "Thang_6",
                "Tháng 7" => "Thang_7",
                "Tháng 8" => "Thang_8",
                "Tháng 9" => "Thang_9",
                "Tháng 10" => "Thang_10",
                "Tháng 11" => "Thang_11",
                "Tổng kết năm" => "TongKet_Nam",
                _ => string.Empty
            };
        }
        private void TaiDuLieuVaoDataGridView(string duongDanCSDLCu)
        {
            CapNhatTieuDeTheCapNhat();
            if (string.IsNullOrEmpty(duongDanCSDLCu) || !File.Exists(duongDanCSDLCu))
            {
                HienThiTrangThaiKhongCoDuLieu();
                return;
            }
            try
            {
                var cacDong = Module_ThiDuaTapThe.DocDongHienThi(duongDanCSDLCu, Module_DanduongGPS.DuongDanCSDL2);
                DataTable dt = new DataTable();
                dt.Columns.Add(CotKhoaDonVi);
                dt.Columns.Add(CotTenDonVi);
                foreach (var ky in Module_ThiDuaTapThe.CacKy) dt.Columns.Add(ky.Cot);
                foreach (var d in cacDong)
                    dt.Rows.Add(new object[] { d.Khoa, d.Ten }.Concat(d.GiaTri).ToArray());
                _dangNapLuoi = true;
                try
                {
                    kryptonDataGridView1.DataSource = dt;
                    SetDataGridViewVisible(dt.Rows.Count > 0);
                    DoiTenCotChuyenNghiep(kryptonDataGridView1);
                }
                finally { _dangNapLuoi = false; }
                // Đơn vị đang chọn không có trong tệp này => về đơn vị cấp trên
                NapDanhSachDonVi(cacDong.Select(d => (d.Khoa, d.Ten)));
                ChonOTrenLuoi();
                HienGiaTriDangLuu();
            }
            catch (Exception ex)
            {
                HienThiTrangThaiKhongCoDuLieu();
                MessageBox.Show($"Lỗi khi tải dữ liệu CSDL lên bảng: {ex.Message}", "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        // Font lưới dùng chung: hàm định dạng chạy lại mỗi lần làm mới nên không tạo font mới ở trong hàm
        // Cùng thông số bảng Form3_3_ThiDua_TapThe (tiêu đề 10 đậm, cao 78, dòng 36) để 2 trang giống nhau
        private static readonly Font _fontTieuDeLuoi = new Font(Module_HeThong.TenFontHeThong, 10F, FontStyle.Bold);
        private void DinhDangGiaoDienDataGridTongKetThang(KryptonDataGridView dgv)
        {
            if (dgv == null) return;
            typeof(DataGridView).GetProperty("DoubleBuffered", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
                ?.SetValue(dgv, true, null);
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.AllowUserToOrderColumns = false;
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.ReadOnly = true;
            dgv.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.RowTemplate.Height = 36;
            foreach (DataGridViewRow dong in dgv.Rows) dong.Height = 36;   // dòng đã nạp không ăn theo RowTemplate mới
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.ColumnHeadersHeight = 78;
            dgv.EnableHeadersVisualStyles = false;
            dgv.AllowUserToResizeColumns = false;
            dgv.ColumnHeadersDefaultCellStyle.Font = _fontTieuDeLuoi;
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            // Màu tiêu đề / đường kẻ / dòng chọn do module giao diện chung (Module_GiaoDien_3_3_ThiDua_TapThe) đặt
            if (dgv.Columns.Count == 0) return;
            foreach (DataGridViewColumn col in dgv.Columns)
                col.SortMode = DataGridViewColumnSortMode.NotSortable;
            if (dgv.Columns[CotKhoaDonVi] != null)
                dgv.Columns[CotKhoaDonVi]!.Visible = false;
        }
        private void DoiTenCotChuyenNghiep(KryptonDataGridView dgv)
        {
            if (dgv.Columns.Count == 0) return;
            dgv.SuspendLayout();
            try
            {
                if (dgv.Columns.Contains(CotKhoaDonVi))
                    dgv.Columns[CotKhoaDonVi]!.Visible = false;
                var mapTenCot = new Dictionary<string, string>
                {
                    { "Thang_12_Nam_Cu", "Tháng 12 (Năm cũ)" },
                    { "Thang_1", "Tháng 1" },
                    { "Thang_2", "Tháng 2" },
                    { "Thang_3", "Tháng 3" },
                    { "Thang_4", "Tháng 4" },
                    { "Thang_5", "Tháng 5" },
                    { "Sau_Thang_Dau_Nam", "6 Tháng đầu năm" },
                    { "Thang_6", "Tháng 6" },
                    { "Thang_7", "Tháng 7" },
                    { "Thang_8", "Tháng 8" },
                    { "Thang_9", "Tháng 9" },
                    { "Thang_10", "Tháng 10" },
                    { "Thang_11", "Tháng 11" },
                    { "TongKet_Nam", "Tổng kết năm" }
                };
                foreach (var kvp in mapTenCot)
                {
                    if (dgv.Columns.Contains(kvp.Key))
                    {
                        var col = dgv.Columns[kvp.Key];
                        col.HeaderText = kvp.Value;
                        col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                        col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                        col.SortMode = DataGridViewColumnSortMode.NotSortable;
                    }
                }
                if (dgv.Columns.Contains(CotTenDonVi))
                {
                    var col = dgv.Columns[CotTenDonVi]!;
                    col.HeaderText = Module_HeThong.TieuDeCot.DonVi;
                    col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                    col.FillWeight = 260;
                    col.SortMode = DataGridViewColumnSortMode.NotSortable;
                }
                if (dgv.Rows.Count > 0)   // dòng đơn vị cấp trên: in đậm, nền khác (như Form3_3_ThiDua_TapThe)
                {
                    dgv.Rows[0].DefaultCellStyle.Font = _fontTieuDeLuoi;
                    dgv.Rows[0].DefaultCellStyle.BackColor = Color.FromArgb(240, 253, 244);
                }
                foreach (DataGridViewRow dong in dgv.Rows) dong.Height = 36;
                dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            finally
            {
                dgv.ResumeLayout();
            }
        }
        private async Task TaiDanhSachCoSoDuLieuNamCuAsync()
        {
            comboBox1_ChonCscdThiDuaTapTheNamCu.BeginUpdate();
            comboBox1_ChonCscdThiDuaTapTheNamCu.Items.Clear();
            try
            {
                if (Directory.Exists(_thuMucLichSuPath))
                {
                    List<NamThiDuaTapTheItem> danhSachHople = await Task.Run(() =>
                    {
                        Module_HoTroLuuDataTheoNamCu.DonRacThuMucLichSu();   // dọn tệp năm cũ đã trống hết dữ liệu
                        var dsResult = new List<NamThiDuaTapTheItem>();
                        string[] cacFile = Directory.GetFiles(_thuMucLichSuPath, "ThiDua_CBCS_Nam*.db");
                        foreach (string file in cacFile)
                        {
                            if (KiemTraCoBangThongKeTapThe(file))
                            {
                                string tenFile = Path.GetFileName(file);
                                string tenNam = tenFile.Replace("ThiDua_CBCS_Nam", "").Replace(".db", "");
                                dsResult.Add(new NamThiDuaTapTheItem
                                {
                                    TenHienThi = tenNam,
                                    TenFileGoc = tenFile,
                                    DuongDanCSDL = file
                                });
                            }
                        }
                        return dsResult.OrderBy(x => x.TenHienThi).ToList();
                    });
                    foreach (var item in danhSachHople)
                    {
                        comboBox1_ChonCscdThiDuaTapTheNamCu.Items.Add(item);
                    }
                    if (comboBox1_ChonCscdThiDuaTapTheNamCu.Items.Count > 0)
                    {
                        comboBox1_ChonCscdThiDuaTapTheNamCu.SelectedIndex = 0;
                    }
                }
                else
                {
                    Directory.CreateDirectory(_thuMucLichSuPath);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[Lỗi nạp danh sách CSDL năm cũ]: {ex.Message}");
            }
            finally
            {
                comboBox1_ChonCscdThiDuaTapTheNamCu.EndUpdate();
            }
            // Không tìm thấy tệp CSDL nào (hoặc thư mục chưa tồn tại) -> ẩn lưới và hiện thông báo
            if (comboBox1_ChonCscdThiDuaTapTheNamCu.Items.Count == 0)
            {
                HienThiTrangThaiKhongCoDuLieu();
            }
        }
        private async void kryptonButton1_LamMoi_Click(object? sender, EventArgs e)
        {
            try
            {
                Cursor.Current = Cursors.WaitCursor;
                await TaiDanhSachCoSoDuLieuNamCuAsync();
                if (comboBox1_ChonCscdThiDuaTapTheNamCu.SelectedItem is NamThiDuaTapTheItem itemChon)
                {
                    TaiDuLieuVaoDataGridView(itemChon.DuongDanCSDL);
                }
                DinhDangGiaoDienDataGridTongKetThang(kryptonDataGridView1);
                // 🌟 Thông báo làm mới thành công -> Delay 200ms -> Hiện lại số dòng DataGrid
                await HienThiThongBaoTamThoiAsync("Làm mới danh sách dữ liệu thành công!", 200);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải lại dữ liệu: {ex.Message}", "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor.Current = Cursors.Default;
            }
        }
        private async void kryptonButton_XoaThiDuaTapThe_Click(object? sender, EventArgs e)
        {
            if (comboBox1_ChonCscdThiDuaTapTheNamCu.SelectedItem is not NamThiDuaTapTheItem itemChon)
            {
                MessageBox.Show("Vui lòng chọn cơ sở dữ liệu năm cũ trước khi thực hiện xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // Không hỏi lại bằng hộp thoại: bước xác minh mật khẩu Admin ngay sau đây đã là bước xác nhận
            using (Form1_4_HeThong_XacMinhAdmin frmXacMinh = Form1_4_HeThong_XacMinhAdmin.Lay())
            {
                frmXacMinh.TopMost = true;
                frmXacMinh.StartPosition = FormStartPosition.CenterScreen;
                if (frmXacMinh.ShowDialog() != DialogResult.OK) return;
            }
            try
            {
                string duongDanCSDLCu = itemChon.DuongDanCSDL;
                using (var cn = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(duongDanCSDLCu, khongTaoMoi: true, thoiGianCho: 5)))
                {
                    cn.Open();
                    using (var cmd = cn.CreateCommand())
                    {
                        cmd.CommandText = $@"DROP TABLE IF EXISTS ""{Module_CheDoDoiTuong.CBCS_PhanLoaiTapThe}"";";
                        cmd.ExecuteNonQuery();
                    }
                    // Bảng đã xóa xong: thu gọn tệp là tùy chọn, lỗi không làm việc xóa bị báo thất bại
                    Module_HeThong.ThuGonKhongBatBuoc(cn, "Xóa thi đua tập thể năm cũ");
                }
                Module_NhatKy.GhiNhatKy(
                    Module_TaiKhoan.TenTaiKhoan_RAM,
                    $"Xóa bảng thi đua tập thể năm {itemChon.TenHienThi} thành công!",
                    DateTime.Now.ToString(Module_HeThong.DinhDang_NgayGio)
                );
                // Dọn dẹp DataGridView & ẩn vùng lưới trống
                HienThiTrangThaiKhongCoDuLieu();
                // Bảng thi đua cá nhân (ThiDuaThang) của năm này cũng trống => tệp chỉ còn là rác: xóa hẳn khỏi thư mục lịch sử.
                // Danh sách năm quét lại (năm vừa xóa bảng tập thể luôn biến khỏi combo vì không còn bảng ThongKe_PhanLoaiTapThe_CBCS).
                Module_HoTroLuuDataTheoNamCu.XoaTepLichSuNeuRong(duongDanCSDLCu);
                await TaiDanhSachCoSoDuLieuNamCuAsync();
                // 🌟 Thông báo xóa thành công -> Delay 200ms -> Đếm lại số dòng DataGrid (bằng 0)
                await HienThiThongBaoTamThoiAsync($"Đã xóa toàn bộ dữ liệu bảng thi đua tập thể năm {itemChon.TenHienThi} thành công!", 200);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Có lỗi xảy ra khi xóa dữ liệu CSDL:\n{ex.Message}", "Lỗi Hệ Thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void KhoiTaoComboBoxThangVaPhanLoai()
        {
            Font fontThuong = new Font(this.Font.FontFamily, 9.5F, FontStyle.Regular);
            this.comboBox1_ChonThang.Font = fontThuong;
            this.comboBox_ChonPhanLoai.Font = fontThuong;
            // Đăng ký sự kiện chuyển đổi tháng
            this.comboBox1_ChonThang.SelectedIndexChanged -= comboBox1_ChonThang_SelectedIndexChanged;
            this.comboBox1_ChonThang.SelectedIndexChanged += comboBox1_ChonThang_SelectedIndexChanged;
            // Nạp danh sách 14 mốc thời gian
            NapDanhSachThang();
            // Tự động chọn Tháng hiện tại
            ChonThangHienTai();
        }
        private void NapDanhSachThang()
        {
            comboBox1_ChonThang.Items.Clear();
            comboBox1_ChonThang.Items.AddRange(new object[]
            {
        "Tháng 12 (Năm cũ)",
        "Tháng 1",
        "Tháng 2",
        "Tháng 3",
        "Tháng 4",
        "Tháng 5",
        "6 Tháng đầu năm",
        "Tháng 6",
        "Tháng 7",
        "Tháng 8",
        "Tháng 9",
        "Tháng 10",
        "Tháng 11",
        "Tổng kết năm"
            });
        }
        /// <summary>
        /// Tự động chọn đúng tháng hiện tại trên hệ thống
        /// </summary>
        private void ChonThangHienTai()
        {
            if (comboBox1_ChonThang.Items.Count == 0) return;
            int thangHienTai = DateTime.Now.Month;
            string tenThangTimKiem = $"Tháng {thangHienTai}";
            int index = -1;
            for (int i = 0; i < comboBox1_ChonThang.Items.Count; i++)
            {
                string itemText = comboBox1_ChonThang.Items[i]?.ToString() ?? "";
                if (itemText.Equals(tenThangTimKiem, StringComparison.OrdinalIgnoreCase))
                {
                    index = i;
                    break;
                }
            }
            comboBox1_ChonThang.SelectedIndex = index >= 0 ? index : 0;
        }
        private const string ThongBaoKhongCoDuLieu = "Không tìm thấy tệp lưu trữ CSDL thi đua năm cũ";
        //private bool _isGridHidden = false;
        private Label? _lblKhongCoDuLieu;
        private Label TaoLabelKhongCoDuLieu()
        {
            var lbl = new Label
            {
                Name = "label_KhongCoDuLieu",
                Text = ThongBaoKhongCoDuLieu,
                AutoSize = false,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.FromArgb(100, 100, 100),
                BackColor = Color.Transparent,
                Visible = false
            };
            var font = new Font(Module_HeThong.TenFontHeThong ?? Module_HeThong.TenFontHeThong, 11F, FontStyle.Italic);
            lbl.Font = font;
            lbl.Disposed += (_, _) => font.Dispose();
            return lbl;
        }
        /// <summary>
        /// true  : hiện DataGridView, ẩn thông báo.
        /// false : ẩn DataGridView và hiện thông báo "Không tìm thấy tệp lưu trữ CSDL thi đua năm cũ" ngay tại vị trí lưới.
        /// </summary>
        private void SetDataGridViewVisible(bool visible)
        {
            if (kryptonDataGridView1 == null) return;
            var parent = kryptonDataGridView1.Parent;
            if (parent == null) return;
            parent.SuspendLayout();
            try
            {
                // Tạo Label 1 lần duy nhất, đặt cùng ô (cell) với DataGridView
                if (_lblKhongCoDuLieu == null || _lblKhongCoDuLieu.IsDisposed)
                {
                    _lblKhongCoDuLieu = TaoLabelKhongCoDuLieu();
                    if (parent is TableLayoutPanel tlp)
                    {
                        var pos = tlp.GetPositionFromControl(kryptonDataGridView1);
                        tlp.Controls.Add(_lblKhongCoDuLieu, pos.Column, pos.Row);
                        tlp.SetColumnSpan(_lblKhongCoDuLieu, tlp.GetColumnSpan(kryptonDataGridView1));
                        tlp.SetRowSpan(_lblKhongCoDuLieu, tlp.GetRowSpan(kryptonDataGridView1));
                    }
                    else
                    {
                        parent.Controls.Add(_lblKhongCoDuLieu);
                    }
                }
                // Luôn tắt control cũ trước rồi mới bật control mới để không bị chiếm chung 1 ô
                if (visible)
                {
                    _lblKhongCoDuLieu.Visible = false;
                    kryptonDataGridView1.Visible = true;
                }
                else
                {
                    kryptonDataGridView1.Visible = false;
                    _lblKhongCoDuLieu.Visible = true;
                    _lblKhongCoDuLieu.BringToFront();
                }
            }
            finally
            {
                parent.ResumeLayout(true);
            }
            //_isGridHidden = !visible;
        }
        /// <summary>
        /// Xóa sạch lưới + danh sách đơn vị và hiện thông báo không có dữ liệu.
        /// </summary>
        private void HienThiTrangThaiKhongCoDuLieu()
        {
            kryptonDataGridView1.DataSource = null;
            XoaDanhSachDonVi();
            SetDataGridViewVisible(false);
            CapNhatTieuDeTheCapNhat();
        }

  
        //private void ToggleDataGridView()
        //{
        //SetDataGridViewVisible(_isGridHidden);
        //}
    }
    public class NamThiDuaTapTheItem
    {
        public string TenHienThi { get; set; } = string.Empty;
        public string TenFileGoc { get; set; } = string.Empty;
        public string DuongDanCSDL { get; set; } = string.Empty;
        // Hàm này rất quan trọng để ComboBox tự động hiển thị tên thay vì hiển thị kiểu dữ liệu
        public override string ToString()
        {
            return TenHienThi;
        }
    }
}
/////TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026
