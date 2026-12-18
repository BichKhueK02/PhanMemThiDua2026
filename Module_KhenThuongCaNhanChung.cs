// TÓM TẮT MODULE Module_KhenThuongCaNhanChung (tự sinh bằng công cụ quét Roslyn E:\25. TomTatModule, không sửa tay, chạy lại công cụ để cập nhật)
// Khai báo: Module_KhenThuongCaNhanChung (static class)
// Được dùng ở 2 tệp: 2 form.
//    Các form gọi: Form4_2_KhenThuong_CaNhan, Form4_4_KhenThuong_CaNhanNamCu
//
// 1. Thuộc tính AnTinhTrang được dùng ở 2 tệp:
//    - Form4_2_KhenThuong_CaNhan, trong hàm: GhiFileExcelKhenThuongToanBo, GhiTepThongKeSoLieu
//    - Form4_4_KhenThuong_CaNhanNamCu, trong hàm: GhiTepThongKeSoLieu
//
// 2. Hàm ApTinhTrangTheoCheDo được gọi ở 2 tệp:
//    - Form4_2_KhenThuong_CaNhan, trong hàm: ReloadDuLieu
//    - Form4_4_KhenThuong_CaNhanNamCu, trong hàm: ReloadDuLieu
//
// 3. Hàm BangTonTai được gọi ở 2 tệp:
//    - Form4_2_KhenThuong_CaNhan, trong hàm: TaiDanhSachTuCSDL
//    - Form4_4_KhenThuong_CaNhanNamCu, trong hàm: TaiDanhSachTuCSDL
//
// 4. Hàm DinhDangLuoiDanhSachCBCS được gọi ở 2 tệp:
//    - Form4_2_KhenThuong_CaNhan, trong hàm: DinhDangDataGridHienDai
//    - Form4_4_KhenThuong_CaNhanNamCu, trong hàm: DinhDangDataGridHienDai
//
// 5. Hàm DocChuoi được gọi ở 2 tệp:
//    - Form4_2_KhenThuong_CaNhan, trong hàm: TaiDanhSachTuCSDL
//    - Form4_4_KhenThuong_CaNhanNamCu, trong hàm: TaiDanhSachTuCSDL
//
// 6. Hàm GanText được gọi ở 2 tệp:
//    - Form4_2_KhenThuong_CaNhan, trong hàm: CapNhatThongKeQuanSo
//    - Form4_4_KhenThuong_CaNhanNamCu, trong hàm: CapNhatThongKeQuanSo
//
// 7. Hàm GhiChuHopLe được gọi ở 2 tệp:
//    - Form4_2_KhenThuong_CaNhan, trong hàm: ApDungBoLoc
//    - Form4_4_KhenThuong_CaNhanNamCu, trong hàm: ApDungBoLoc
//
// 8. Hằng LOI_GIAI_MA được dùng ở 2 tệp:
//    - Form4_2_KhenThuong_CaNhan, trong hàm: SafeDecrypt
//    - Form4_4_KhenThuong_CaNhanNamCu, trong hàm: SafeDecrypt
//
// 9. Hàm LayGiaTriLoc được gọi ở 2 tệp:
//    - Form4_2_KhenThuong_CaNhan, trong hàm: ApDungBoLoc
//    - Form4_4_KhenThuong_CaNhanNamCu, trong hàm: ApDungBoLoc
//
// 10. Hàm NapItemsVaKhoiPhuc được gọi ở 2 tệp:
//    - Form4_2_KhenThuong_CaNhan, trong hàm: CapNhatComboBoxTuList
//    - Form4_4_KhenThuong_CaNhanNamCu, trong hàm: CapNhatComboBoxTuList
// HẾT TÓM TẮT MODULE Module_KhenThuongCaNhanChung
using Krypton.Toolkit;
using Microsoft.Data.Sqlite;
using System.Globalization;
namespace PhanMemThiDua2026
{
    /// <summary>
    /// Phần CHUNG của 2 trang khen thưởng cá nhân: Form4_2_KhenThuong_CaNhan (năm hiện tại) và Form4_4_KhenThuong_CaNhanNamCu (năm cũ).
    /// Trước đây mỗi hàm dưới đây được CHÉP Y HỆT trong cả 2 form => sửa một nơi dễ quên nơi kia.
    /// Nay để một chỗ; 2 form gọi qua <c>using static PhanMemThiDua2026.Module_KhenThuongCaNhanChung;</c> nên lời gọi giữ nguyên tên.
    /// Chỉ chứa mã KHÔNG phụ thuộc trạng thái của form (static, nhận control qua tham số). Nội dung từng hàm chép nguyên văn, không đổi hành vi.
    /// </summary>
    internal static class Module_KhenThuongCaNhanChung
    {
        /// <summary>Chuỗi đánh dấu ô giải mã lỗi (SafeDecrypt trả về). Ghi chú mang chuỗi này không được đưa vào combo lọc Ghi chú.</summary>
        internal const string LOI_GIAI_MA = "[LỖI GIẢI MÃ]";
        internal static bool GhiChuHopLe(string s) => s != LOI_GIAI_MA;
        /// <summary>
        /// Tân binh / Học viên: đơn vị chỉ dùng phần mềm trong khóa huấn luyện (vài tháng) rồi giải tán => Tình trạng công tác
        /// không có ý nghĩa, ẩn khỏi lưới, ô lọc, ô chi tiết, thanh trạng thái và tệp Excel xuất ra. Dữ liệu trong CSDL giữ nguyên.
        /// </summary>
        internal static bool AnTinhTrang => Module_CheDoDoiTuong.LaNhomTuan(Module_CheDoDoiTuong.Hien);
        /// <summary>Ẩn / hiện mọi chỗ hiển thị Tình trạng trên trang khen thưởng cá nhân theo chế độ đang chạy.</summary>
        internal static void ApTinhTrangTheoCheDo(DataGridView grid, Label nhanLoc, Control oLoc, Label nhanChiTiet, Control oChiTiet,
            ToolStripItem? trangThaiDang, ToolStripItem? trangThaiChuyen)
        {
            bool an = AnTinhTrang;
            try
            {
                if (grid.Columns["TinhTrang"] is { } cot) cot.Visible = !an;
                Module_BoCucThichUng.AnCapTrongHang(nhanLoc, oLoc, an);
                Module_BoCucThichUng.AnCapTrongHang(nhanChiTiet, oChiTiet, an);
                if (an && oLoc is ComboBox cb && cb.Items.Count > 0 && cb.SelectedIndex != 0) cb.SelectedIndex = 0;   // không còn lọc ngầm
                if (trangThaiDang != null) trangThaiDang.Visible = !an;
                if (trangThaiChuyen != null) trangThaiChuyen.Visible = !an;
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine("[Module_KhenThuongCaNhanChung] Ẩn Tình trạng: " + ex.Message); }
        }
        internal static void NapItemsVaKhoiPhuc(ComboBox cb, List<string> items)
        {
            string luuCu = cb.Text?.Trim() ?? "";
            cb.BeginUpdate();
            try
            {
                cb.Items.Clear();
                cb.Items.Add(Module_HeThong.Tat_Ca);
                if (items.Count > 0) cb.Items.AddRange(items.Cast<object>().ToArray());
                int idx = luuCu.Length > 0 ? cb.FindStringExact(luuCu) : -1;
                cb.SelectedIndex = idx >= 0 ? idx : 0;
            }
            finally
            {
                cb.EndUpdate();
            }
        }
        internal static bool BangTonTai(SqliteConnection conn, string tenBang) => Module_HeThong.TonTaiBang(conn, null, tenBang);
        internal static string LayGiaTriLoc(ComboBox? cb)
        {
            string v = cb?.Text?.Trim() ?? "";
            return string.Equals(v, Module_HeThong.Tat_Ca, StringComparison.Ordinal) ? "" : v;
        }
        internal static string DocChuoi(SqliteDataReader rd, int i) => rd.IsDBNull(i) ? "" : (Convert.ToString(rd.GetValue(i), CultureInfo.InvariantCulture) ?? "");
        // Chỉ gán khi khác -> tránh StatusStrip layout lại vô ích
        internal static void GanText(ToolStripItem? item, string text)
        {
            if (item != null && item.Text != text) item.Text = text;
        }
        /// <summary>
        /// Kiểu lưới + 6 cột của lưới danh sách CBCS (đặt 1 lần khi dựng trang). THỨ TỰ CỘT PHẢI KHỚP các hằng COT_* trong 2 form.
        /// Phần riêng của form (cờ đã định dạng, font đậm dùng chung, đăng ký CellValueNeeded) vẫn ở DinhDangDataGridHienDai của form.
        /// </summary>
        internal static void DinhDangLuoiDanhSachCBCS(KryptonDataGridView grid, Font fontBold)
        {
            Module_HeThong.BatDoubleBuffer(grid);
            grid.EnableHeadersVisualStyles = false;
            grid.BackgroundColor = Color.White;
            grid.StateCommon.Background.Color1 = Color.White;
            grid.StateCommon.DataCell.Back.Color1 = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.StateCommon.DataCell.Border.Color1 = Color.FromArgb(235, 235, 235);
            grid.StateCommon.DataCell.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.All;
            grid.StateCommon.DataCell.Border.Width = 1;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersHeight = grid.Font.Height + 22;
            grid.StateCommon.HeaderColumn.Back.Color1 = Color.FromArgb(180, 210, 240);
            grid.StateCommon.HeaderColumn.Back.Color2 = Color.FromArgb(180, 210, 240);
            grid.StateCommon.HeaderColumn.Content.Color1 = Color.FromArgb(30, 30, 30);
            grid.StateCommon.HeaderColumn.Content.Font = fontBold;
            grid.StateCommon.HeaderColumn.Border.Color1 = Color.FromArgb(150, 180, 210);
            grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grid.StateSelected.DataCell.Back.Color1 = Color.FromArgb(232, 244, 253);
            grid.StateSelected.DataCell.Back.Color2 = Color.FromArgb(232, 244, 253);
            grid.StateSelected.DataCell.Content.Color1 = Color.FromArgb(0, 102, 204);
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            grid.AllowUserToResizeRows = false;
            grid.AllowUserToOrderColumns = false;
            grid.RowTemplate.Height = grid.Font.Height + 14;
            grid.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
            grid.DefaultCellStyle.Padding = new Padding(4, 0, 4, 0);
            grid.ReadOnly = true;
            grid.MultiSelect = true;
            grid.StandardTab = true;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.EditMode = DataGridViewEditMode.EditProgrammatically;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.RowHeadersVisible = true;
            grid.RowHeadersWidth = 50;
            grid.VirtualMode = true;
            if (grid.DataSource != null) grid.DataSource = null;
            if (grid.Columns.Count > 0) grid.Columns.Clear();
            // THỨ TỰ CỘT PHẢI KHỚP các hằng COT_* ở trên
            var cauHinhCot = new[]
            {
            (Ten: "HoVaTen",         TieuDe: Module_HeThong.TieuDeCot.HoVaTen,            Rong: 350, Fill: DataGridViewAutoSizeColumnMode.None, CanLe: DataGridViewContentAlignment.MiddleLeft,   InDam: false, MauChu: Color.Empty),
            (Ten: "SoHieu",          TieuDe: Module_HeThong.TieuDeCot.SoHieu,              Rong: 120, Fill: DataGridViewAutoSizeColumnMode.None, CanLe: DataGridViewContentAlignment.MiddleCenter, InDam: false, MauChu: Color.Empty),
            (Ten: "DonVi",           TieuDe: Module_HeThong.TieuDeCot.DonVi,               Rong: 180, Fill: DataGridViewAutoSizeColumnMode.None, CanLe: DataGridViewContentAlignment.MiddleCenter, InDam: false, MauChu: Color.Empty),
            (Ten: "TinhTrang",       TieuDe: "Tình trạng",           Rong: 160, Fill: DataGridViewAutoSizeColumnMode.None, CanLe: DataGridViewContentAlignment.MiddleCenter, InDam: false, MauChu: Color.Empty),
            (Ten: "SoLuong_Khen",    TieuDe: "Tổng số khen thưởng",  Rong: 180, Fill: DataGridViewAutoSizeColumnMode.None, CanLe: DataGridViewContentAlignment.MiddleCenter, InDam: true,  MauChu: Color.FromArgb(0, 102, 204)),
            (Ten: "GhiChu_DanhSach", TieuDe: Module_HeThong.TieuDeCot.GhiChu,              Rong: 120, Fill: DataGridViewAutoSizeColumnMode.Fill, CanLe: DataGridViewContentAlignment.MiddleLeft,   InDam: false, MauChu: Color.DarkSlateGray)
            };
            foreach (var cot in cauHinhCot)
            {
                var col = new DataGridViewTextBoxColumn
                {
                    Name = cot.Ten,
                    HeaderText = cot.TieuDe,
                    Width = cot.Rong,
                    AutoSizeMode = cot.Fill
                };
                if (cot.Fill == DataGridViewAutoSizeColumnMode.Fill) col.MinimumWidth = cot.Rong;
                col.DefaultCellStyle.Alignment = cot.CanLe;
                if (cot.Ten == "GhiChu_DanhSach") col.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                if (cot.InDam || cot.MauChu != Color.Empty)
                {
                    col.DefaultCellStyle.Font = cot.InDam ? fontBold : grid.Font;
                    if (cot.MauChu != Color.Empty) col.DefaultCellStyle.ForeColor = cot.MauChu;
                }
                grid.Columns.Add(col);
            }
        }
    }
}
