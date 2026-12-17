///TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026
using ClosedXML.Excel;
using Microsoft.Data.Sqlite;
using System.Data;
using System.Diagnostics;
namespace PhanMemThiDua2026
{
    //TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026
    public partial class Form3_10_ThiDua_XuatExcelTinhToan : Form
    {
        // ===================== DTO =====================
        /// <summary>Một người trong danh sách xuất: bản chụp từ lưới, không còn dính tới DataView.</summary>
        private sealed record DongXuat(string HoTen, string SoHieu, string DonVi,
            string Cot1, string Cot2, string Cot3, string Cot4, string KetQua);

        /// <summary>Mọi thứ luồng nền cần để dựng tệp (luồng nền không chạm vào control hay DataView).</summary>
        private sealed record YeuCauXuat(string DuongDan, string TenDonVi, string[] TieuDeCot, DongXuat[] Dong);

        private const string KhongPhanLoai = "Không phân loại";

        // Chỉ mượn của Form3_9 (không Dispose); bỏ tham chiếu khi form đóng.
        private DataView? _dvHienThi;
        private Dictionary<string, string>? _mapCotThoiGian;
        private readonly string[] _tieuDeTuan = { "", "", "", "" };
        private string _tenDonVi = "";
        private CancellationTokenSource? _cts;   // khác null = đang xuất

        public Form3_10_ThiDua_XuatExcelTinhToan()
        {
            InitializeComponent();
            Module_GoiY.Gan(kryptonButton1_ChonDuongDan, "Chọn thư mục lưu tệp");
            Module_GoiY.Gan(kryptonButton_TaoTepExcel, "Tạo tệp Excel theo đường dẫn đã chọn");
            Module_GiaoDienXanhLa.KieuNutChinh(kryptonButton_TaoTepExcel);
            Module_GiaoDienXanhLa.KieuNutPhu(kryptonButton1_ChonDuongDan);
            Module_BieuTuongNut.ApDung(this);   // biểu tượng nút: Hiện đại = tự vẽ, Cổ điển = ảnh gốc nhúng trong exe
        }
        public Form3_10_ThiDua_XuatExcelTinhToan(DataView dvHienThi, Dictionary<string, string> mapCotThoiGian, string h1, string h2, string h3, string h4)
            : this()
        {
            _dvHienThi = dvHienThi;
            _mapCotThoiGian = mapCotThoiGian;
            _tieuDeTuan = new[] { h1, h2, h3, h4 };
        }
        private void Form3_10_ThiDua_XuatExcelTinhToan_Load(object? sender, EventArgs e)
        {
            _tenDonVi = LayTenDonViTuCSDL();
            DatDuongDan(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), TenTepMacDinh()));
            ToMauLuaChon();
        }
        private string TenTepMacDinh()
        {
            string donVi = _tenDonVi.Length == 0 ? "" : " - " + string.Join("_", _tenDonVi.Split(Path.GetInvalidFileNameChars()));
            return $"{TieuDeThongKe()}{donVi}.xlsx";
        }
        private static string TieuDeThongKe()
            => $"THỐNG KÊ PHÂN LOẠI THI ĐUA THÁNG {DateTime.Now.Month} NĂM {Module_HeThong.NamCuaHomNay()}";

        // Đường dẫn đang chọn nằm ở label_DuongDan; tooltip cho xem đủ khi nhãn bị rút gọn "..."
        private void DatDuongDan(string duongDan)
        {
            label_DuongDan.Text = duongDan;
            toolTip1.SetToolTip(label_DuongDan, duongDan);
        }
        private void RadioThuTu_CheckedChanged(object? sender, EventArgs e) => ToMauLuaChon();
        private void ToMauLuaChon()
        {
            foreach (var r in new[] { radioButton1_XuatTheoThuTuTrongBienChe, radioButton1_XuatTheoPhanLoaiTangDan })
                r.ForeColor = r.Checked ? Module_GiaoDienCapKhoa.XanhDam : Module_GiaoDienCapKhoa.Chu;
        }
        private void kryptonButton1_ChonDuongDan_Click(object? sender, EventArgs e)
        {
            using var sfd = new SaveFileDialog
            {
                ClientGuid = Module_HeThong.NhoThuMuc_ThiDuaCaNhan,
                Title = "Chọn nơi lưu file Excel thống kê",
                Filter = Module_HeThong.BoLoc_Excel,
                FileName = TenTepMacDinh(),
            };
            if (sfd.ShowDialog(this) == DialogResult.OK) DatDuongDan(sfd.FileName);
        }
        private async void kryptonButton_TaoTepExcel_Click(object? sender, EventArgs e)
        {
            if (_cts != null) return;   // đang xuất
            // Chữ mặc định "Chưa chọn tệp" không phải đường dẫn đầy đủ => cũng bị chặn
            if (!Path.IsPathFullyQualified(label_DuongDan.Text))
            {
                MessageBox.Show($"{Module_HeThong.Tu_dong_chi} vui lòng chọn đường dẫn trước khi xuất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using var cts = new CancellationTokenSource();
            _cts = cts;
            string chuNut = kryptonButton_TaoTepExcel.Text;
            kryptonButton_TaoTepExcel.Text = "Đang xử lý...";
            this.Enabled = false;
            using var frmLoad = new Form_Loading("Đang xuất dữ liệu Excel...");
            bool xong = false;
            try
            {
                frmLoad.Show(this);
                // Chụp dữ liệu trên luồng giao diện (DataView không an toàn đa luồng)
                DongXuat[] dong = ChupDanhSach(radioButton1_XuatTheoPhanLoaiTangDan.Checked);
                if (dong.Length == 0)
                {
                    MessageBox.Show("Không có dữ liệu hợp lệ để xuất (danh sách trống)!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                string[] tieuDeCot = { "STT", Module_HeThong.TieuDeCot.HoVaTen, Module_HeThong.TieuDeCot.SoHieu, Module_HeThong.TieuDeCot.DonVi,
                    _tieuDeTuan[0], _tieuDeTuan[1], _tieuDeTuan[2], _tieuDeTuan[3], "Kết quả", Module_HeThong.TieuDeCot.GhiChu };
                var yc = new YeuCauXuat(Path.GetFullPath(label_DuongDan.Text), _tenDonVi, tieuDeCot, dong);
                var token = cts.Token;
                await Task.Run(() => XuatExcel(yc, token), token);
                xong = true;
                Module_NhatKy.GhiNhatKy(Module_TaiKhoan.TenTaiKhoan_RAM, "Xuất Excel kết quả tính toán phân loại",
                    $"{dong.Length} dòng | Tệp: {Path.GetFileName(yc.DuongDan)}");
                try
                {
                    Module_XuatNhapDuLieuThiDua.MoVaChonTepTrongExplorer(yc.DuongDan);
                }
                catch (Exception ex)
                {
                    LogError("Lỗi mở thư mục bằng Shell API", ex);
                }
            }
            catch (OperationCanceledException) { }
            catch (Exception ex)
            {
                LogError("Lỗi Click Xuất Excel", ex);
                Module_NhatKy.GhiNhatKy(Module_TaiKhoan.TenTaiKhoan_RAM, "Lỗi xuất Excel kết quả tính toán phân loại", ex.Message);
                MessageBox.Show($"Lỗi xuất dữ liệu: {ex.Message}", Module_HeThong.TieuDe_Loi, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _cts = null;
                frmLoad.Close();
                if (!IsDisposed)
                {
                    this.Enabled = true;
                    kryptonButton_TaoTepExcel.Text = chuNut;
                }
            }
            // Đóng sau khi _cts đã trả về null, nếu không OnFormClosing sẽ chặn
            if (xong && !IsDisposed)
            {
                DialogResult = DialogResult.OK;
                Close();
            }
        }
        // ===================== CHỤP DỮ LIỆU =====================
        private DongXuat[] ChupDanhSach(bool xepTheoPhanLoai)
        {
            var view = _dvHienThi;
            if (view?.Table == null) return Array.Empty<DongXuat>();
            DataColumnCollection cot = view.Table.Columns;
            // Tên cột của 4 tuần; tiêu đề không gắn với cột nào (hoặc cột không còn) thì để trống
            var cotTuan = new string?[4];
            for (int i = 0; i < 4; i++)
            {
                if (_mapCotThoiGian != null && _mapCotThoiGian.TryGetValue(_tieuDeTuan[i], out string? ten) && cot.Contains(ten))
                    cotTuan[i] = ten;
            }
            var ds = new List<DongXuat>(view.Count);
            foreach (DataRowView drv in view)
            {
                string hoTen = Doc(drv, "HoVaTen");
                if (string.IsNullOrWhiteSpace(hoTen)) continue;
                string ketQua = Doc(drv, "KetQuaTinhToan").Trim();
                ds.Add(new DongXuat(hoTen, Doc(drv, "SoHieu"), Doc(drv, "DonVi"),
                    Doc(drv, cotTuan[0]), Doc(drv, cotTuan[1]), Doc(drv, cotTuan[2]), Doc(drv, cotTuan[3]),
                    ketQua.Length == 0 ? KhongPhanLoai : ketQua));
            }
            // OrderBy giữ nguyên thứ tự biên chế trong cùng một loại
            return xepTheoPhanLoai ? ds.OrderBy(d => MucDoUuTienPhanLoai(d.KetQua)).ToArray() : ds.ToArray();

            static string Doc(DataRowView drv, string? tenCot) => tenCot == null ? "" : drv[tenCot]?.ToString() ?? "";
        }
        // ===================== GHI CHÚ =====================
        /// <summary>Chỉ giải mã ghi chú của những người có trong danh sách xuất.</summary>
        private static Dictionary<string, string> DocGhiChu(DongXuat[] dong, CancellationToken token)
        {
            var ketQua = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            string dbPath = Module_DanduongGPS.DuongDanCSDL2;
            if (!File.Exists(dbPath)) return ketQua;
            var canTim = new HashSet<string>(dong.Select(d => d.SoHieu.Trim()).Where(s => s.Length > 0), StringComparer.OrdinalIgnoreCase);
            using var conn = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(dbPath, chiDoc: true, cacheChung: true, thoiGianCho: 15));
            conn.Open();
            using var cmd = new SqliteCommand($"SELECT SoHieu, GhiChu FROM {Module_TaiKhoan.BangDanhSach} WHERE LENGTH(TRIM(IFNULL(GhiChu, ''))) > 0", conn);
            using var rd = cmd.ExecuteReader();
            while (rd.Read())
            {
                token.ThrowIfCancellationRequested();
                string soHieu = SafeDecrypt(rd.GetValue(0)).Trim();
                // Số hiệu trùng trong danh sách gốc: lấy dòng ĐẦU (cùng quy tắc Form3_2_ThiDua_CaNhan / Form3_9_ThiDua_TinhPhanLoaiThang)
                if (canTim.Contains(soHieu)) ketQua.TryAdd(soHieu, SafeDecrypt(rd.GetValue(1)));
            }
            return ketQua;
        }
        // ===================== DỰNG TỆP EXCEL (luồng nền) =====================
        private static void XuatExcel(YeuCauXuat yc, CancellationToken token)
        {
            Dictionary<string, string> dictGhiChu = DocGhiChu(yc.Dong, token);
            token.ThrowIfCancellationRequested();
            using var wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("ThongKe");
            var title1 = ws.Range("A1:J1").Merge();
            title1.Value = "DANH SÁCH";
            title1.Style.Font.Bold = true;
            title1.Style.Font.FontSize = 16;
            title1.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            var title2 = ws.Range("A2:J2").Merge();
            string suffixDonVi = !string.IsNullOrEmpty(yc.TenDonVi) ? $" - {yc.TenDonVi.ToUpperInvariant()}" : "";
            title2.Value = TieuDeThongKe() + suffixDonVi;
            title2.Style.Font.Bold = true;
            title2.Style.Font.FontSize = 13;
            title2.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            ws.Row(4).Height = 31.8;
            for (int i = 0; i < yc.TieuDeCot.Length; i++) ws.Cell(4, i + 1).Value = yc.TieuDeCot[i];
            var vungTieuDe = ws.Range(4, 1, 4, yc.TieuDeCot.Length);
            vungTieuDe.Style.Font.Bold = true;
            vungTieuDe.Style.Fill.BackgroundColor = XLColor.LightGray;
            vungTieuDe.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            vungTieuDe.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
            Module_ExcelAnToan.KeVien(vungTieuDe);
            // BƯỚC B: CHIẾU DTO -> DÒNG (lười) và nạp 1 lần bằng InsertData.
            int stt = 1;
            IEnumerable<object?[]> ChieuDong()
            {
                foreach (var item in yc.Dong)
                {
                    token.ThrowIfCancellationRequested();
                    string ghiChu = dictGhiChu.TryGetValue(item.SoHieu.Trim(), out string? gc) ? gc : "";
                    yield return new object?[] { stt++, item.HoTen, item.SoHieu, item.DonVi, item.Cot1, item.Cot2, item.Cot3, item.Cot4, item.KetQua, ghiChu };
                }
            }
            Module_ExcelAnToan.NapDongLuoi(ws, 5, 1, ChieuDong());
            int rowIndex = 5 + (stt - 1);
            // ĐỊNH DẠNG TỔNG THỂ DỮ LIỆU
            if (stt > 1)
            {
                var dataRange = ws.Range(5, 1, rowIndex - 1, 10);
                dataRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                dataRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                ws.Range(5, 3, rowIndex - 1, 9).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Range(5, 3, rowIndex - 1, 9).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
            }
            var totalRange = ws.Range(rowIndex, 1, rowIndex, 10).Merge();
            totalRange.Value = $"Tổng cộng: {yc.Dong.Length} {Module_HeThong.Tu_dong_chi}/.";
            totalRange.Style.Font.Bold = true;
            totalRange.Style.Font.Italic = true;
            totalRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
            // CHIỀU RỘNG TĨNH (Tối ưu CPU)
            ws.Column(1).Width = 6;
            ws.Column(2).Width = 24;
            ws.Column(3).Width = 15;
            ws.Column(4).Width = 26;
            ws.Column(5).Width = 15;
            ws.Column(6).Width = 15;
            ws.Column(7).Width = 15;
            ws.Column(8).Width = 15;
            ws.Column(9).Width = 22;
            ws.Column(10).Width = 26;
            Module_BanQuyen.DongDauExcel(wb);
            // BƯỚC C: GHI TỆP TẠM RỒI THAY THẾ (không để lại tệp hỏng); lỗi do nơi gọi ghi nhận.
            token.ThrowIfCancellationRequested();
            Module_ExcelAnToan.LuuAnToan(wb, yc.DuongDan);
        }
        // ===================== TIỆN ÍCH =====================
        private static string LayTenDonViTuCSDL()
        {
            string dbPath = Module_DanduongGPS.DuongDanCSDL2;
            if (!File.Exists(dbPath)) return "";
            try
            {
                using var connInfo = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(dbPath, chiDoc: true, cacheChung: true));
                connInfo.Open();
                using var cmdInfo = new SqliteCommand("SELECT TenTieuDoan FROM ThongTin LIMIT 1", connInfo);
                return SafeDecrypt(cmdInfo.ExecuteScalar()).Trim();
            }
            catch (Exception ex)
            {
                LogError("Lỗi lấy tên Đơn vị", ex);
                return "";
            }
        }
        private static int MucDoUuTienPhanLoai(string ketQua)
        {
            if (string.IsNullOrWhiteSpace(ketQua) || ketQua.Equals("Không phân loại", StringComparison.OrdinalIgnoreCase)) return 5;
            if (ketQua.Contains(Module_HeThong.Loai_1, StringComparison.OrdinalIgnoreCase)) return 1;
            if (ketQua.Contains(Module_HeThong.Loai_2, StringComparison.OrdinalIgnoreCase)) return 2;
            if (ketQua.Contains(Module_HeThong.Loai_3, StringComparison.OrdinalIgnoreCase)) return 3;
            if (ketQua.Contains(Module_HeThong.Loai_4, StringComparison.OrdinalIgnoreCase)) return 4;
            return 5;
        }
        private static string SafeDecrypt(object? value)
        {
            if (value == null || value == DBNull.Value) return "";
            string rawValue = value.ToString() ?? "";
            if (string.IsNullOrWhiteSpace(rawValue)) return "";
            try { return Module_BaoMatAES.GiaiMa(rawValue) ?? ""; }
            catch (Exception ex) { LogError("Lỗi AES", ex); return ""; }
        }
        private static void LogError(string context, Exception ex)
        {
            try { Debug.WriteLine($"[{DateTime.Now:HH:mm:ss}] [ERROR] {context}: {ex.Message}"); } catch { }
        }
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // Đang ghi tệp: yêu cầu hủy và giữ form lại cho tới khi tác vụ nền dừng hẳn.
            // Tắt máy / thoát cả phần mềm thì không giữ.
            if (_cts != null)
            {
                _cts.Cancel();
                if (e.CloseReason == CloseReason.UserClosing) e.Cancel = true;
            }
            base.OnFormClosing(e);
        }
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _dvHienThi = null;
            _mapCotThoiGian = null;
            base.OnFormClosed(e);
        }
    }
}
