// TÓM TẮT MODULE Module_XuatNhapDuLieuThiDua (tự sinh bằng công cụ quét Roslyn E:\25. TomTatModule, không sửa tay, chạy lại công cụ để cập nhật)
// Khai báo: CBCSModel (class), Module_XuatNhapDuLieuThiDua (static class)
// Được dùng ở 19 tệp: 17 form, 2 module.
//    Các form gọi: Form1_9_HeThong_NhatKy, Form2_2_PhanLoai_DanhSach, Form2_3_PhanLoai_NhapCBCS, Form2_10_PhanLoai_CBCSTrongDienQuanLy,
//       Form2_11_PhanLoai_TraCuuThiDuaGanDay, Form3_2_ThiDua_CaNhan, Form3_3_ThiDua_TapThe, Form3_4_ThiDua_CaNhanNamCu, Form3_5_ThiDua_TapTheNamCu,
//       Form3_6_ThiDua_XemTapTheNamCu, Form3_10_ThiDua_XuatExcelTinhToan, Form3_14_ThiDua_QuanLyQuyetDinh, Form4_2_KhenThuong_CaNhan,
//       Form4_3_KhenThuong_TapThe, Form4_5_KhenThuong_TapTheNamCu, Form6_6_CaiDat_TinhThanhPho, Form7_5_CongCu_HuongDanPDF
//    Các module gọi: Module_SaoLuuKhoiPhucKhenThuong, Module_XuatBienBan
//
// 1. Hàm DocSoHieuDaDung được gọi ở 1 tệp:
//    - Form2_3_PhanLoai_NhapCBCS, trong hàm: DocMaDaDung
//
// 2. Hàm KiemTraSoHieuTepThiDua được gọi ở 1 tệp:
//    - Form3_2_ThiDua_CaNhan, trong hàm: NhapTuTepExcelAsync
//
// 3. Hàm KiemTraVaNapDuLieuTapTheAsync được gọi ở 1 tệp:
//    - Form3_2_ThiDua_CaNhan, trong hàm: NhapTuTepExcelAsync
//
// 4. Hàm MoVaChonTepTrongExplorer được gọi ở 17 tệp:
//    - Form1_9_HeThong_NhatKy, trong hàm: xuatNhatKy_ToolStripMenuItem_Click
//    - Form2_10_PhanLoai_CBCSTrongDienQuanLy, trong hàm: xuatDuLieu_ToolStripMenuItem_Click
//    - Form2_11_PhanLoai_TraCuuThiDuaGanDay, trong hàm: kryptonButton_XuatData_Click
//    - Form3_2_ThiDua_CaNhan, trong hàm: kryptonButton_XuatData_Click
//    - Form3_3_ThiDua_TapThe, trong hàm: kryptonButton_XuatTepExcel_Click
//    - Form3_4_ThiDua_CaNhanNamCu, trong hàm: kryptonButton_XuatData_Click
//    - Form3_5_ThiDua_TapTheNamCu, trong hàm: XuatTepExcel
//    - Form3_6_ThiDua_XemTapTheNamCu, trong hàm: kryptonButton_XuatTepExcel_Click
//    - Form3_10_ThiDua_XuatExcelTinhToan, trong hàm: kryptonButton_TaoTepExcel_Click
//    - Form3_14_ThiDua_QuanLyQuyetDinh, trong hàm: XuatTatCaKho
//    - Form4_2_KhenThuong_CaNhan, trong hàm: toolStripMenuItem_XuatToanBoDanhSachRaTepExcel_Click
//    - Form4_3_KhenThuong_TapThe, trong hàm: xuatDuLieuRaTepExcel_ToolStripMenuItem_Click
//    - Form4_5_KhenThuong_TapTheNamCu, trong hàm: xuatDuLieuRaTepExcel_ToolStripMenuItem_Click
//    - Form6_6_CaiDat_TinhThanhPho, trong hàm: kryptonButton1_XuatData_Click
//    - Form7_5_CongCu_HuongDanPDF, trong hàm: LuuBanSaoTaiLieu
//    - Module_SaoLuuKhoiPhucKhenThuong, trong hàm: saoLuuToanBoDuLieuKhenThuong_toolStripMenuItem_Click
//    - Module_XuatBienBan, trong hàm: HoanTat
//
// 5. Hàm NhapDanhSachExcel được gọi ở 1 tệp:
//    - Form2_2_PhanLoai_DanhSach, trong hàm: ChayNhapDuLieuTuFileExcelAsync
//
// 6. Hàm ThucThiXuatExcel được gọi ở 2 tệp:
//    - Form2_2_PhanLoai_DanhSach, trong hàm: xuatDuLieuThiDuaRaTepExcel_ToolStripMenuItem_Click
//    - Form2_3_PhanLoai_NhapCBCS, trong hàm: xuatTepMau_ToolStripMenuItem_Click
//
// 7. Biến ValueTuple.SoHieu được dùng ở 1 tệp:
//    - Form2_3_PhanLoai_NhapCBCS, trong hàm: DocMaDaDung
// HẾT TÓM TẮT MODULE Module_XuatNhapDuLieuThiDua
///Phiên bản 2 (Đang test)
/// Hỗ trợ form6 nhập và xuất dữ liệu thi đua CBCS / Tân binh ra Excel, nhập từ Excel vào CSDL2.
using ClosedXML.Excel;
using ExcelDataReader;
using Microsoft.Data.Sqlite;
using System.Data;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
namespace PhanMemThiDua2026
{
    // Mô hình dữ liệu 1 dòng CBCS / Tân binh (thay cho string[]).
    // TrungKien - https://github.com/BichKhueK02/PhanMemThiDua2026
    public class CBCSModel
    {
        public int STT { get; set; }
        /// <summary>Số dòng gốc trong Excel (dòng 1 = tiêu đề). Dùng để báo lỗi trùng đúng vị trí.</summary>
        public int DongExcel { get; set; }
        public string HoVaTen { get; set; } = "";
        public string SoHieu { get; set; } = "";
        public string NamSinh { get; set; } = "";
        public string QueQuan { get; set; } = "";
        public string NgayVaoCAND { get; set; } = "";
        public string CapBac { get; set; } = "";
        public string ChucVu { get; set; } = "";
        public string DonVi { get; set; } = "";
        public string PhanLoai { get; set; } = "";
        public string GhiChu { get; set; } = "";
        // Ràng buộc hợp lệ: bắt buộc phải có Họ tên
        public bool IsValid => !string.IsNullOrWhiteSpace(HoVaTen);
    }
    internal static class Module_XuatNhapDuLieuThiDua
    {
        // HẰNG SỐ & CẤU HÌNH DÙNG CHUNG (khai báo 1 lần, không cấp phát lại mỗi lần gọi)
        private const string SheetCBCS = "DSCBCS_PhanMemThiDua2026";
        private const string SheetTanBinh = "DSTanBinh_PhanMemThiDua2026";
        private const string SheetHocVien = "DSHocVien_PhanMemThiDua2026";
        /// <summary>Sheet danh sách của nhóm xét theo tuần: Tân binh / Học viên (mỗi chế độ 1 sheet riêng).</summary>
        private static string SheetNhomTuan => Module_TaiKhoan.LaPhienBanHocVien() ? SheetHocVien : SheetTanBinh;
        private const string SheetTapThe = "ThongKe_PhanLoaiTapThe";   // tên sheet Excel giữ nguyên (tệp xuất cũ vẫn nạp được)
        private const string BangTapThe = Module_CheDoDoiTuong.CBCS_PhanLoaiTapThe;
        private const int SoDongVungMau = 4; // vùng mẫu A2:K5
        private static readonly string[] TieuDe =
            { "STT", Module_HeThong.TieuDeCot.HoVaTen, Module_HeThong.TieuDeCot.SoHieu, Module_HeThong.TieuDeCot.NamSinh, Module_HeThong.TieuDeCot.QueQuan, "Ngày vào CAND", Module_HeThong.TieuDeCot.CapBac, Module_HeThong.TieuDeCot.ChucVu, Module_HeThong.TieuDeCot.DonVi, Module_HeThong.TieuDeCot.PhanLoai, Module_HeThong.TieuDeCot.GhiChu };
        // Độ rộng cố định: bỏ AdjustToContents (đo từng ô bằng GDI -> điểm nghẽn lớn nhất khi xuất hàng ngàn dòng)
        private static readonly double[] DoRongCot = { 7, 30, 14, 11, 34, 16, 10, 20, 24, 16, 30 };
        // Các cột căn trái (1-based): Họ tên, Quê quán, Ghi chú. Các cột còn lại căn giữa.
        private static readonly int[] CotCanTrai = { 2, 5, 11 };
        private static readonly string[] TenThamSo =
            { "$HoVaTen", "$SoHieu", "$NamSinh", "$QueQuan", "$NgayVaoCAND", "$CapBac", "$ChucVu", "$DonVi", "$PhanLoai", "$GhiChu" };
        private static string SqlDocDanhSach(string bang) =>
            $"SELECT STT, HoVaTen, SoHieu, NamSinh, QueQuan, NgayVaoCAND, CapBac, ChucVu, DonVi, PhanLoai, GhiChu FROM [{bang}] ORDER BY STT ASC";
        private static string SqlChenDanhSach(string bang) =>
            $"INSERT INTO {bang} (STT, HoVaTen, SoHieu, NamSinh, QueQuan, NgayVaoCAND, CapBac, ChucVu, DonVi, PhanLoai, GhiChu) " +
            "VALUES ($STT, $HoVaTen, $SoHieu, $NamSinh, $QueQuan, $NgayVaoCAND, $CapBac, $ChucVu, $DonVi, $PhanLoai, $GhiChu)";
        static Module_XuatNhapDuLieuThiDua()
        {
            // Chỉ cần 1 lần cho cả vòng đời ứng dụng (ExcelDataReader đọc .xls cần code page)
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        }
        private static string Csdl2Path => Module_DanduongGPS.DuongDanCSDL2;
        private static string ThoiGianHienTai() =>
            DateTime.Now.ToString(Module_HeThong.DinhDang_NgayGio, CultureInfo.InvariantCulture);
        // MỞ THƯ MỤC & CHỌN TỆP TRONG EXPLORER
        [DllImport("shell32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        private static extern IntPtr ILCreateFromPathW(string pszPath);
        [DllImport("shell32.dll", ExactSpelling = true)]
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        private static extern int SHOpenFolderAndSelectItems(IntPtr pidlFolder, uint cidl, IntPtr apidl, uint dwFlags);
        [DllImport("shell32.dll", ExactSpelling = true)]
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        private static extern void ILFree(IntPtr pidlList);
        /// <summary>Mở thư mục chứa rồi chọn sẵn (không mở) tệp hoặc thư mục con đó; nằm trên Desktop thì mở Desktop.</summary>
        public static void MoVaChonTepTrongExplorer(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath) || (!File.Exists(filePath) && !Directory.Exists(filePath))) return;
            IntPtr pidl = ILCreateFromPathW(filePath);
            if (pidl == IntPtr.Zero)
            {
                MoExplorerDuPhong(filePath);
                return;
            }
            try
            {
                // HRESULT != 0 (S_OK) -> dùng đường dự phòng thay vì im lặng thất bại
                if (SHOpenFolderAndSelectItems(pidl, 0, IntPtr.Zero, 0) != 0)
                    MoExplorerDuPhong(filePath);
            }
            finally { ILFree(pidl); }
        }
        private static void MoExplorerDuPhong(string filePath)
        {
            try
            {
                System.Diagnostics.Process.Start(
                    new System.Diagnostics.ProcessStartInfo(Module_HeThong.DuongDanExplorer, $"/select,\"{filePath}\"") { UseShellExecute = false });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Không mở được Explorer: " + ex.Message);
            }
        }
        // XUẤT EXCEL TỔNG HỢP (điểm vào chính từ UI)
        public static void ThucThiXuatExcel(Form ownerForm, bool epXuatFileMau, DataTable? dtDanhSachGoc)
        {
            bool laTanBinh = false;
            int soLuong = 0;
            try
            {
                laTanBinh = LaPhienBanTanBinh();
                // Lấy số lượng trực tiếp từ RAM (dtDanhSachGoc), không đụng DB
                if (!epXuatFileMau && dtDanhSachGoc != null)
                    soLuong = DemSoDongHopLe(dtDanhSachGoc);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Không xác định được phiên bản/số lượng: " + ex.Message);
                laTanBinh = false;
                soLuong = 0;
            }
            bool chiXuatMau = epXuatFileMau || soLuong == 0;
            string thoiGian = DateTime.Now.ToString("ddMMyyyy_HHmmss", CultureInfo.InvariantCulture);
            string tenTep = chiXuatMau
                ? $"Mau_DanhSach_TongHop ({(laTanBinh ? (Module_TaiKhoan.LaPhienBanHocVien() ? "Hoc Vien" : "Tan Binh") : "CBCS")})_{thoiGian}.xlsx"
                : $"DanhSach_TongHop ({soLuong} {(laTanBinh ? Module_TaiKhoan.TenTB_Thuong : "CBCS")})_{thoiGian}.xlsx";
            // Chỉ cho lưu .xlsx: ClosedXML luôn ghi định dạng xlsx, đặt đuôi .xlsm sẽ khiến Excel từ chối mở.
            using var sfd = new SaveFileDialog
            {
                ClientGuid = Module_HeThong.NhoThuMuc_DanhSachCBCS,
                Filter = Module_HeThong.BoLoc_Excel,
                DefaultExt = "xlsx",
                AddExtension = true,
                OverwritePrompt = true,
                FileName = tenTep
            };
            if (sfd.ShowDialog(ownerForm) != DialogResult.OK) return;
            string filePath = sfd.FileName;
            Exception? loi = ChayNenVoiLoading(ownerForm, "Đang giải mã và tạo tệp Excel...",
                () => XuatTongHop(filePath, laTanBinh, chiXuatMau, epXuatFileMau));
            if (loi != null)
            {
                string thongBao = loi is IOException
                    ? "Không ghi được tệp. Hãy đóng tệp nếu đang mở trong Excel rồi thử lại.\n\n" + loi.Message
                    : loi.Message;
                MessageBox.Show(ownerForm, "Lỗi: " + thongBao, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                MoVaChonTepTrongExplorer(filePath); // mở đúng 1 lần, trên luồng UI (STA)
            }
        }
        /// <summary>Dựng toàn bộ workbook trong RAM -> lưu ĐÚNG 1 LẦN (trước đây: lưu, mở lại, lưu lần 2).</summary>
        private static void XuatTongHop(string filePath, bool laTanBinh, bool chiXuatMau, bool epXuatFileMau)
        {
            // Đọc xong ThongTin và đóng kết nối TRƯỚC khi dựng Excel -> không giữ khóa đọc SQLite suốt quá trình xuất
            var thongTin = DocThongTinBaoCao();
            using var wb = TaoWorkbookDanhSach(laTanBinh, chiXuatMau, out int soDong);
            ThemSheetBaoCaoTongHop(wb, thongTin);
            if (!wb.Worksheets.Contains("DS_BaNhat"))
                wb.Worksheets.Add("DS_BaNhat").TabColor = XLColor.Gold;
            Module_BaNhat.XuatDuLieuVaoBangQuanLyBaNhat(wb, Csdl2Path, epXuatFileMau);
            Module_BanQuyen.DongDauExcel(wb);
            LuuAnToan(wb, filePath);
            string nhomDoiTuong = laTanBinh ? Module_TaiKhoan.TenTB_Hoa : "CBCS";
            Module_NhatKy.GhiNhatKy(
                taiKhoan: Module_TaiKhoan.TenTaiKhoan_RAM,
                hanhDong: $"Xuất danh sách tổng hợp thi đua {nhomDoiTuong} ({(chiXuatMau ? 0 : soDong)} dòng) ra tệp Excel",
                ghiChu: ThoiGianHienTai());
        }
        private static bool LaPhienBanTanBinh() =>
            (Module_TaiKhoan.LayPhienBanPhanMem() ?? "").LaCheDoTanBinh();
        private static int DemSoDongHopLe(DataTable dt)
        {
            if (!dt.Columns.Contains("HoVaTen")) return 0;
            int dem = 0;
            foreach (DataRow r in dt.Rows)
            {
                if (r.RowState == DataRowState.Deleted) continue; // đọc dòng đã xóa sẽ ném exception
                if (!string.IsNullOrWhiteSpace(Convert.ToString(r["HoVaTen"], CultureInfo.InvariantCulture))) dem++;
            }
            return dem;
        }
        // HIỂN THỊ LOADING + CHẠY NỀN (dùng chung, an toàn)
        private static Exception? ChayNenVoiLoading(Form owner, string thongBao, Action congViec)
        {
            Exception? loi = null;
            bool dangChay = true;
            using var fLoad = new Form_Loading(thongBao);
            // Chặn người dùng đóng form loading (Alt+F4...) khi tác vụ nền chưa xong,
            // tránh mở Explorer / báo "thành công" trong lúc tệp còn đang ghi dở.
            fLoad.FormClosing += (_, e) => { if (dangChay) e.Cancel = true; };
            fLoad.Shown += async (_, _) =>
            {
                try { await Task.Run(congViec); }
                catch (Exception ex) { loi = ex; }
                finally
                {
                    dangChay = false; // phần tiếp theo chạy lại trên luồng UI (SynchronizationContext)
                    if (!fLoad.IsDisposed) fLoad.DialogResult = DialogResult.OK;
                }
            };
            fLoad.ShowDialog(owner);
            return loi;
        }
        // DỰNG WORKBOOK DANH SÁCH (1 hàm duy nhất cho CBCS + Tân binh + File mẫu)
        private static XLWorkbook TaoWorkbookDanhSach(bool laTanBinh, bool chiXuatMau, out int soDong)
        {
            soDong = 0;
            var wb = new XLWorkbook();
            try
            {
                var ws = wb.Worksheets.Add(laTanBinh ? SheetNhomTuan : SheetCBCS);
                if (laTanBinh) ws.TabColor = XLColor.DarkGreen;
                int fontSize = laTanBinh ? 14 : 13;
                // Đặt font cho cả sheet TRƯỚC khi ghi ô -> không phải duyệt lại từng ô đã tạo
                ws.Style.Font.FontName = Module_HeThong.Font_Times_New_Roman;
                ws.Style.Font.FontSize = fontSize;
                GhiTieuDe(ws);
                // Stream thẳng từ DB -> giải mã -> ghi ô, không qua List<CBCSModel> trung gian
                if (!chiXuatMau) soDong = DocDanhSachVaoSheet(ws, tienToSoHieu: !laTanBinh, bang: laTanBinh ? Module_CheDoDoiTuong.BangDanhSach : Module_TaiKhoan.BANG_DANHSACH_CBCS);
                if (soDong > 0) DinhDangVungDuLieu(ws, soDong);
                else TaoDuLieuMauVungData(ws, laTanBinh, fontSize);
                DatDoRongCot(ws);
                // Cột Số hiệu dạng Text (cả dòng người dùng gõ thêm): gõ 092912 không bị Excel đổi thành 92912
                ws.Column(3).Style.NumberFormat.Format = "@";
                return wb;
            }
            catch
            {
                wb.Dispose();
                throw;
            }
        }
        private static void GhiTieuDe(IXLWorksheet ws)
        {
            for (int c = 0; c < TieuDe.Length; c++) ws.Cell(1, c + 1).Value = TieuDe[c];
            var h = ws.Range(1, 1, 1, TieuDe.Length);
            h.Style.Font.Bold = true;
            h.Style.Fill.BackgroundColor = XLColor.LightBlue;
            h.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            h.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
            h.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            h.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
            h.Style.Border.OutsideBorderColor = XLColor.Black;
        }
        private static int DocDanhSachVaoSheet(IXLWorksheet ws, bool tienToSoHieu, string bang)
        {
            int soDong = 0;
            using var conn = MoKetNoi(Csdl2Path);
            using var cmd = TaoLenh(conn, null, SqlDocDanhSach(bang));
            using var rd = cmd.ExecuteReader();
            // Stream DB -> giải mã -> dòng (lười) -> InsertData 1 lần: không gán từng ô, không List trung gian
            IEnumerable<object?[]> CacDong()
            {
                while (rd.Read())
                {
                    soDong++;
                    yield return DocDong(rd, soDong, tienToSoHieu);
                }
            }
            Module_ExcelAnToan.NapDongLuoi(ws, 2, 1, CacDong());
            return soDong;
        }
        private static object?[] DocDong(SqliteDataReader rd, int thuTu, bool tienToSoHieu)
        {
            int stt = rd.IsDBNull(0) ? thuTu : rd.GetInt32(0);
            return new object?[]
            {
                "'" + stt,                                    // giữ dạng văn bản
                GiaiMaO(rd, 1),
                (tienToSoHieu ? "'" : "") + GiaiMaO(rd, 2),
                "'" + GiaiMaO(rd, 3),
                GiaiMaO(rd, 4),
                "'" + GiaiMaO(rd, 5),
                GiaiMaO(rd, 6),
                GiaiMaO(rd, 7),
                GiaiMaO(rd, 8),
                GiaiMaO(rd, 9),
                GiaiMaO(rd, 10),
            };
        }
        /// <summary>Ô dữ liệu cũ chưa mã hóa giữ nguyên văn (không để mất Số hiệu khi xuất / nạp lại).</summary>
        private static string GiaiMaO(SqliteDataReader rd, int i)
        {
            if (rd.IsDBNull(i)) return "";
            string tho = rd.GetString(i);
            string ro = Module_BaoMatAES.GiaiMa(tho);
            return ro.Length > 0 || Module_BaoMatAES.LaChuoiMa(tho) ? ro : tho;
        }
        private static void DinhDangVungDuLieu(IXLWorksheet ws, int soDong)
        {
            int cuoi = soDong + 1;
            var vung = ws.Range(2, 1, cuoi, TieuDe.Length);
            vung.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            vung.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
            vung.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            vung.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
            foreach (int c in CotCanTrai)
                ws.Range(2, c, cuoi, c).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
        }
        private static void DatDoRongCot(IXLWorksheet ws)
        {
            for (int c = 0; c < DoRongCot.Length; c++) ws.Column(c + 1).Width = DoRongCot[c];
        }
        // Đổ dữ liệu mẫu + định dạng vùng A2:K5 (dùng cho file mẫu / DB trống)
        private static void TaoDuLieuMauVungData(IXLWorksheet ws, bool laTanBinh, int fontSize)
        {
            string nam = Module_HeThong.LayNamHeThong().ToString(CultureInfo.InvariantCulture);
            string[][] mau = laTanBinh
                ? new[]
                {
                    new[] { "1", "Nguyễn Văn A (Mẫu)", "(Bỏ trống)", "1996", "Hòa Thuận, An Giang", "'02/" + nam, "B2", "CS", "C1, DHL1", $"{Module_HeThong.Loai_1}", "Đảng viên DB" },
                    new[] { "2", "Nguyễn Văn B (Mẫu)", "(Bỏ trống)", "1996", "Hòa Thuận, An Giang", "'02/" + nam, "B2", "CS", "C2, DHL1", $"{Module_HeThong.Loai_2}", "Đảng viên DB" },
                    new[] { "3", "Nguyễn Văn C (Mẫu)", "(Bỏ trống)", "1996", "Hòa Thuận, An Giang", "'02/" + nam, "B2", "CS", "C3, DHL1", $"{Module_HeThong.Loai_3}", "" }
                }
                : new[]
                {
                    new[] { "1", "Nguyễn Văn A (Mẫu)", "'123456", "1996", "Hòa Thuận, An Giang", "'02/2016", "U2", "Cán bộ", "TTM,D2", $"{Module_HeThong.Loai_1}", "Đảng viên DB" },
                    new[] { "2", "Nguyễn Văn B (Mẫu)", "'123789", "1997", "Hòa Thuận, An Giang", "'02/2017", "U2", "Cán bộ", "TCT,D2", $"{Module_HeThong.Loai_2}", "Rớt CAK" }
                };
            for (int i = 0; i < mau.Length; i++)
                for (int j = 0; j < mau[i].Length; j++)
                    ws.Cell(i + 2, j + 1).Value = mau[i][j];
            var vung = ws.Range(2, 1, 1 + SoDongVungMau, TieuDe.Length);
            vung.Style.Font.FontName = Module_HeThong.Font_Times_New_Roman;
            vung.Style.Font.FontSize = fontSize;
            vung.Style.Font.FontColor = XLColor.Blue;
            vung.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
            vung.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            vung.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            vung.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
            foreach (int c in CotCanTrai)
                ws.Range(2, c, 1 + SoDongVungMau, c).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
        }
        // SHEET ẨN "BAO_CAO_TONG_HOP"
        /// <summary>
        /// Dòng ThongTin ID = 1, giữ nguyên bản mã (dữ liệu mật, không giải mã): chuỗi tóm tắt,
        /// Cơ quan ban hành (Form6_1_CaiDat_TrangChinh) và Phân loại đề nghị (com_DeNghi ở Form1_6_HeThong_TrangChu)
        /// và Tháng đề nghị (Form1_6_HeThong_TrangChu). Chưa có dòng nào => null.
        /// </summary>
        private static (string TomTat, string TenDonVi, string PhanLoaiDeNghi, string Thang)? DocThongTinBaoCao()
        {
            using var conn = MoKetNoi(Csdl2Path);
            using var cmd = TaoLenh(conn, null, "SELECT TomTatGhiChu, TenTieuDoan, LoaiDeNghi, Thang FROM ThongTin WHERE ID = 1");
            using var rd = cmd.ExecuteReader();
            if (!rd.Read()) return null;
            string Doc(int i) => rd.IsDBNull(i) ? "" : rd.GetString(i);
            // B1 giữ bản mã; B2..B4 ghi chữ rõ (người dùng muốn tự kiểm tra) nên giải mã ở đây
            static string Ro(string v) => Module_BaoMatAES.LaChuoiMa(v) ? Module_BaoMatAES.GiaiMa(v).Trim() : v.Trim();
            return (Doc(0), Ro(Doc(1)), Ro(Doc(2)), Ro(Doc(3)));
        }
        /// <summary>B1 = tóm tắt (Form2_2_PhanLoai_DanhSach đọc lại khi nạp), B2 = tên đơn vị, B3 = phân loại đề nghị, B4 = tháng đề nghị
        /// (Form2_2_PhanLoai_DanhSach/Module_NapKetQuaTuDonVi đọc lại B2..B4 để ghi thi đua tập thể); B1 là chuỗi mã hóa, B2..B4 là chữ rõ.</summary>
        private static void ThemSheetBaoCaoTongHop(XLWorkbook wb, (string TomTat, string TenDonVi, string PhanLoaiDeNghi, string Thang)? thongTin)
        {
            var ws = wb.Worksheets.Add("BAO_CAO_TONG_HOP");
            ws.Visibility = XLWorksheetVisibility.Hidden;
            ws.TabColor = XLColor.FromArgb(220, 255, 220);
            ws.Column("A").Width = 20;
            ws.Column("B").Width = 160;
            ws.Cell("A1").Value = "Chuỗi mã hóa";
            ws.Cell("A2").Value = "Tên đơn vị";
            ws.Cell("A3").Value = "Phân loại đề nghị";
            ws.Cell("A4").Value = "Tháng đề nghị";
            if (thongTin is { } tt)
            {
                ws.Cell("B1").Value = Module_BaoMatAES.MaHoaGiaCo(tt.TomTat);
                // Chữ rõ: Cơ quan ban hành (Form6_1_CaiDat_TrangChinh), phân loại đề nghị, tháng đề nghị
                ws.Cell("B2").Value = tt.TenDonVi;
                ws.Cell("B3").Value = tt.PhanLoaiDeNghi;
                ws.Cell("B4").Value = tt.Thang;
                ws.Row(1).Height = 190;
                ws.Rows(2, 4).Height = 48;
            }
            ws.Range("A1:A4").Style.Font.Bold = true;
            var vung = ws.Range("A1:B4");
            vung.Style.Fill.BackgroundColor = XLColor.FromArgb(220, 255, 220);
            vung.Style.Alignment.WrapText = true;
            vung.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            vung.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
        }
        /// <summary>Ghi ra tệp tạm cùng thư mục rồi đổi tên: lỗi giữa chừng không để lại tệp Excel hỏng/cụt.</summary>
        private static void LuuAnToan(XLWorkbook wb, string filePath) => Module_ExcelAnToan.LuuAnToan(wb, filePath);
        // NHẬP EXCEL (4 hàm cũ -> 1 bộ đọc streaming + 1 bộ ghi CSDL)
        /// <summary>
        /// Nhập danh sách từ Excel (luật: Module_SoHieuKhiNhap). Đọc và kiểm tra cả tệp trước, dòng lỗi bị từ chối (DongLoi).
        /// KHÔNG ghi gì khi không còn dòng hợp lệ, hoặc có cảnh báo mà <paramref name="dongYCanhBao"/> = false
        /// (hỏi người dùng rồi gọi lại với true).
        /// </summary>
        public static Module_SoHieuKhiNhap.KetQua NhapDanhSachExcel(string excelPath, CachNapExcel cach, bool dongYCanhBao)
        {
            // Chốt chế độ MỘT lần: sheet đọc (mỗi chế độ 1 tên sheet), luật Số hiệu và bảng ghi phải cùng một chế độ
            var cheDo = Module_CheDoDoiTuong.Hien;
            bool laNhomTuan = Module_CheDoDoiTuong.LaNhomTuan(cheDo);
            string sheet = cheDo switch { CheDoDoiTuong.HocVien => SheetHocVien, CheDoDoiTuong.TanBinh => SheetTanBinh, _ => SheetCBCS };
            var data = DocDanhSachTuExcel(excelPath, sheet, out int soDongKhongTen);
            var kq = GhiVaoCsdl(data, cheDo, cach, dongYCanhBao);
            kq.SoDongKhongTen = soDongKhongTen;
            if (kq.SoDongNap > 0 && (dongYCanhBao || kq.CanhBao.Count == 0))
                GhiNhatKyNhap(cach, kq.SoDongNap, excelPath, laNhomTuan ? Module_TaiKhoan.TenTB_Hoa : "CBCS");
            return kq;
        }
        /// <summary>
        /// Đọc streaming đúng 1 sheet bằng ExcelDataReader: không nạp cả workbook (ClosedXML) và không
        /// nạp mọi sheet vào DataSet. Mở tệp với FileShare.ReadWrite để đọc được cả khi tệp đang mở trong Excel.
        /// </summary>
        private static List<CBCSModel> DocDanhSachTuExcel(string excelPath, string tenSheet, out int soDongKhongTen)
        {
            soDongKhongTen = 0;
            if (string.IsNullOrWhiteSpace(excelPath) || !File.Exists(excelPath))
                throw new FileNotFoundException("Đường dẫn Excel không hợp lệ!", excelPath);
            var data = new List<CBCSModel>();
            bool timThay = false;
            using (var stream = MoTepDoc(excelPath))
            using (var reader = ExcelReaderFactory.CreateReader(stream))
            {
                do
                {
                    if (!string.Equals(reader.Name, tenSheet, StringComparison.OrdinalIgnoreCase)) continue;
                    timThay = true;
                    int dong = 0;
                    while (reader.Read())
                    {
                        dong++;
                        if (dong == 1)
                        {
                            KiemTraTieuDeCot(reader);   // cột bị chèn / xóa => Số hiệu sẽ lấy nhầm cột
                            continue;
                        }
                        var m = new CBCSModel
                        {
                            DongExcel = dong,
                            HoVaTen = DocO(reader, 1),
                            SoHieu = DocOSoHieu(reader, 2),
                            NamSinh = DocO(reader, 3, boDauNhay: true),
                            QueQuan = DocO(reader, 4),
                            NgayVaoCAND = DocO(reader, 5, boDauNhay: true),
                            CapBac = DocO(reader, 6),
                            ChucVu = DocO(reader, 7),
                            DonVi = DocO(reader, 8),
                            PhanLoai = DocO(reader, 9),
                            GhiChu = DocO(reader, 10)
                        };
                        if (m.IsValid) data.Add(m);
                        // Có dữ liệu mà thiếu Họ tên: bỏ qua, chỉ đếm (dòng trống / chỉ có STT không tính)
                        else if (Enumerable.Range(2, TieuDe.Length - 2).Any(c => DocO(reader, c).Length > 0)) soDongKhongTen++;
                    }
                    break; // đã đọc xong sheet cần thiết, bỏ qua các sheet còn lại
                } while (reader.NextResult());
            }
            if (!timThay) throw new InvalidDataException($"Không tìm thấy Sheet '{tenSheet}' trong tệp Excel.");
            if (data.Count == 0) throw new InvalidDataException("Tệp Excel không có dữ liệu hợp lệ!");
            return data;
        }
        private static void KiemTraTieuDeCot(IExcelDataReader rd)
        {
            for (int c = 1; c <= 2; c++)   // cột B = Họ và tên, cột C = Số hiệu
            {
                string co = DocO(rd, c);
                if (!string.Equals(Module_DongBoThiDua.ChuanHoa(co), Module_DongBoThiDua.ChuanHoa(TieuDe[c]), StringComparison.Ordinal))
                    throw new InvalidDataException($"Cấu trúc tệp Excel không đúng: cột {(char)('A' + c)} đang là \"{co}\", phải là \"{TieuDe[c]}\".\nVui lòng không chèn, xóa hoặc đổi thứ tự cột của tệp mẫu.");
            }
        }
        private static FileStream MoTepDoc(string path) =>
            new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete, 81920, FileOptions.SequentialScan);
        /// <summary>Số hiệu đúng như nhìn thấy trong Excel: ô kiểu số định dạng "000000" hiện 092912 thì đọc 092912.</summary>
        private static string DocOSoHieu(IExcelDataReader rd, int i)
        {
            if (i < rd.FieldCount && rd.GetValue(i) is double so)
            {
                string dang = rd.GetNumberFormatString(i) ?? "";
                if (dang.Length > 0 && dang.All(c => c == '0')) return so.ToString(dang, CultureInfo.InvariantCulture);
            }
            return DocO(rd, i);
        }
        private static string DocO(IExcelDataReader rd, int i, bool boDauNhay = false)
        {
            if (i >= rd.FieldCount) return ""; // dòng ngắn hơn 11 cột -> không vỡ IndexOutOfRange
            object? v = rd.GetValue(i);
            if (v == null || v is DBNull) return "";
            string s = v switch
            {
                string str => str,
                DateTime d => d.TimeOfDay == TimeSpan.Zero
                    ? d.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)
                    : d.ToString(Module_HeThong.DinhDang_NgayGio_Gach, CultureInfo.InvariantCulture),
                _ => Convert.ToString(v, CultureInfo.InvariantCulture) ?? ""
            };
            s = s.Trim();
            return boDauNhay ? s.Trim('\'') : s;
        }
        // GHI CSDL: xóa cũ + nạp mới nằm TRONG CÙNG 1 TRANSACTION
        private static Module_SoHieuKhiNhap.KetQua GhiVaoCsdl(List<CBCSModel> data, CheDoDoiTuong cheDo, CachNapExcel cach, bool dongYCanhBao)
        {
            // cheDo do nơi gọi chụp 1 lần: đọc, xóa và nạp luôn cùng một bảng
            string bang = Module_CheDoDoiTuong.DanhSach(cheDo);
            using var conn = MoKetNoi(Csdl2Path);
            using var tran = conn.BeginTransaction(); // thoát không Commit => tự Rollback, dữ liệu cũ còn nguyên
            // Quyết định từng dòng TRƯỚC khi xóa/ghi
            var cu = DocDanhSachCu(conn, tran, bang, out int soOHong);
            // Ô Số hiệu không giải mã được = không biết người đó mang số nào: so khớp sẽ coi như "chưa có số"
            // => cấp mã tạm mới đè lên (mất liên kết thi đua/khen thưởng) hoặc nạp trùng người. Dừng, không đoán.
            if (soOHong > 0 && cach != CachNapExcel.XoaHetRoiNap)
                throw new InvalidDataException(
                    $"Danh sách hiện có {soOHong:N0} dòng có Số hiệu không giải mã được (ô bị hỏng).\n" +
                    "Để tránh cấp trùng hoặc ghi đè Số hiệu, phần mềm chưa nạp tệp này.\n" +
                    "Hãy sửa các dòng đó ở trang Phân loại, hoặc chọn cách nạp \"Xóa hết rồi nạp\".");
            var kq = Module_SoHieuKhiNhap.PhanTich(cheDo,
                data.ConvertAll(m => new Module_SoHieuKhiNhap.DongNhap(m.DongExcel, m.HoVaTen, m.SoHieu, m.NamSinh, m.QueQuan, m.DonVi)),
                cu, DocSoHieuDaDung(conn, tran, cheDo), cach);
            if (kq.SoDongNap == 0 || (kq.CanhBao.Count > 0 && !dongYCanhBao)) return kq;
            if (cach == CachNapExcel.ChiCapNhat)
            {
                for (int i = 0; i < data.Count; i++)
                    if (!kq.BoQua[i]) CapNhatNguoi(conn, tran, bang, kq.CapNhatCho[i]!.Id, data[i], kq.SoHieu[i]);
                tran.Commit();
                return kq;
            }
            if (cach == CachNapExcel.XoaHetRoiNap)
            {
                using var cmdDel = TaoLenh(conn, tran, $"DELETE FROM {bang}");
                cmdDel.ExecuteNonQuery();
            }
            // STT nối tiếp theo MAX(STT) (đúng cả khi STT đang có khoảng trống sau các lần xóa)
            int stt = cach == CachNapExcel.XoaHetRoiNap ? 1 : LaySttTiepTheo(conn, tran, bang);
            using var cmd = TaoLenh(conn, tran, SqlChenDanhSach(bang));
            var pSTT = cmd.Parameters.Add("$STT", SqliteType.Integer);
            var pg = new SqliteParameter[TenThamSo.Length];
            for (int k = 0; k < pg.Length; k++) pg[k] = cmd.Parameters.Add(TenThamSo[k], SqliteType.Text);
            for (int i = 0; i < data.Count; i++)
            {
                if (kq.BoQua[i]) continue;
                var giaTri = GiaTriCot(data[i], kq.SoHieu[i]);
                pSTT.Value = stt++;
                for (int k = 0; k < pg.Length; k++) pg[k].Value = Module_BaoMatAES.MaHoa(giaTri[k]);
                cmd.ExecuteNonQuery();
            }
            tran.Commit();
            return kq;
        }
        /// <summary>Giá trị 1 dòng theo đúng thứ tự <see cref="TenThamSo"/>.</summary>
        private static string[] GiaTriCot(CBCSModel m, string soHieu) =>
            new[] { m.HoVaTen, soHieu, m.NamSinh, m.QueQuan, m.NgayVaoCAND, m.CapBac, m.ChucVu, m.DonVi, m.PhanLoai, m.GhiChu };
        /// <summary>
        /// "Chỉ cập nhật": ô trống trong tệp giữ giá trị đang có. <paramref name="soHieuCap"/> rỗng => KHÔNG ghi cột Số hiệu
        /// (chỉ khác rỗng khi cấp mã cho người đang chưa có số).
        /// </summary>
        private static void CapNhatNguoi(SqliteConnection conn, SqliteTransaction tran, string bang, int id, CBCSModel m, string soHieuCap)
        {
            var giaTri = GiaTriCot(m, soHieuCap);
            using var cmd = TaoLenh(conn, tran, "");
            var dat = new List<string>();
            for (int k = 0; k < giaTri.Length; k++)
            {
                if (giaTri[k].Length == 0) continue;
                dat.Add($"{TenThamSo[k][1..]} = {TenThamSo[k]}");   // "$HoVaTen" -> cột HoVaTen
                cmd.Parameters.AddWithValue(TenThamSo[k], Module_BaoMatAES.MaHoa(giaTri[k]));
            }
            cmd.CommandText = $"UPDATE {bang} SET {string.Join(", ", dat)} WHERE ID = $id";
            cmd.Parameters.AddWithValue("$id", id);
            cmd.ExecuteNonQuery();
        }
        private static int LaySttTiepTheo(SqliteConnection conn, SqliteTransaction tran, string bang)
        {
            using var cmd = TaoLenh(conn, tran, $"SELECT MAX(STT) FROM {bang}");
            object? kq = cmd.ExecuteScalar();
            return kq is null or DBNull ? 1 : Convert.ToInt32(kq, CultureInfo.InvariantCulture) + 1;
        }
        private static List<Module_SoHieuKhiNhap.NguoiCu> DocDanhSachCu(SqliteConnection conn, SqliteTransaction tran, string bang, out int soOHong)
        {
            soOHong = 0;
            var ds = new List<Module_SoHieuKhiNhap.NguoiCu>();
            using var cmd = TaoLenh(conn, tran, $"SELECT HoVaTen, SoHieu, NamSinh, QueQuan, DonVi, ID FROM {bang} ORDER BY STT ASC");
            using var rd = cmd.ExecuteReader();
            while (rd.Read())
            {
                if (!rd.IsDBNull(1) && Module_BaoMatAES.LaOHong(rd.GetString(1))) soOHong++;
                ds.Add(new(GiaiMaO(rd, 0), GiaiMaO(rd, 1), GiaiMaO(rd, 2), GiaiMaO(rd, 3), GiaiMaO(rd, 4), rd.GetInt32(5)));
            }
            return ds;
        }
        /// <summary>
        /// Nạp Excel thi đua cá nhân ở CHẾ ĐỘ TƯƠNG THÍCH (tệp mất dấu phiên bản / tiêu đề ở dòng 1 => không biết tệp của chế độ nào).
        /// Thao tác nạp XÓA HẾT bảng thi đua rồi ghi lại, nên phải chặn tệp của chế độ khác trước khi ghi:
        ///  1. có Số hiệu đúng mẫu mã tạm của chế độ khác (đang ở Học viên mà tệp có "TB00012", đang ở CBCS mà tệp có "HV00003");
        ///  2. danh sách của chế độ đang chạy có người mà KHÔNG Số hiệu nào trong tệp khớp (tệp của bộ dữ liệu khác).
        /// Ném <see cref="InvalidDataException"/> kèm lời giải thích; hợp lệ thì không làm gì.
        /// </summary>
        internal static void KiemTraSoHieuTepThiDua(IEnumerable<string?> soHieuTrongTep, CheDoDoiTuong cheDo, string csdl2Path)
        {
            var tep = new List<string>();
            foreach (string? o in soHieuTrongTep)
            {
                string s = (o ?? "").Trim();
                if (s.Length > 0 && Module_BaoMatAES.LaChuoiMa(s))
                {
                    try { s = Module_BaoMatAES.GiaiMa(s).Trim(); } catch (Exception) { s = ""; }
                }
                if (s.Length > 0) tep.Add(s);
            }
            if (tep.Count == 0) return;
            string tenCheDo = Module_CheDoDoiTuong.TenDoiTuong(cheDo);
            foreach (CheDoDoiTuong khac in Enum.GetValues<CheDoDoiTuong>())
            {
                if (khac == cheDo) continue;
                string? sai = tep.FirstOrDefault(s => Module_CheDoDoiTuong.LaMaTamDungMau(khac, s));
                if (sai != null)
                    throw new InvalidDataException($"Tệp Excel này có Số hiệu \"{sai}\" là mã của chế độ {Module_CheDoDoiTuong.TenDoiTuong(khac)}, " +
                        $"trong khi phần mềm đang ở chế độ {tenCheDo}.\n\nChưa nạp tệp này (nạp sẽ xóa dữ liệu thi đua {tenCheDo} hiện có).");
            }
            var goc = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            using (var cn = Module_KetNoiCSDL.MoKetNoi(csdl2Path, chiDoc: true, khongTaoMoi: true))
            using (var cmd = cn.CreateCommand())
            {
                cmd.CommandText = $"SELECT SoHieu FROM [{Module_CheDoDoiTuong.DanhSach(cheDo)}]";
                using var rd = cmd.ExecuteReader();
                while (rd.Read())
                {
                    if (rd.IsDBNull(0)) continue;
                    string tho = rd.GetString(0);
                    if (Module_BaoMatAES.LaOHong(tho)) continue;
                    string s = Module_BaoMatAES.GiaiMa(tho).Trim();
                    if (s.Length > 0) goc.Add(s);
                }
            }
            if (goc.Count > 0 && !tep.Any(goc.Contains))
                throw new InvalidDataException($"Không Số hiệu nào trong tệp Excel khớp với danh sách {tenCheDo} hiện có ({goc.Count} người).\n" +
                    $"Tệp này có thể thuộc chế độ khác hoặc khóa trước.\n\nChưa nạp tệp này (nạp sẽ xóa dữ liệu thi đua {tenCheDo} hiện có).");
        }
        /// <summary>
        /// Số hiệu đang gắn với dữ liệu ở nơi khác (Ba nhất, Sổ vàng, thi đua, khen thưởng) của chế độ này: không được cấp cho
        /// người khác. Bảng chưa có thì bỏ qua; đọc lỗi thì ném ra (dừng nạp, không đoán).
        /// </summary>
        internal static List<(string SoHieu, string HoVaTen)> DocSoHieuDaDung(SqliteConnection cn2, SqliteTransaction? tran2, CheDoDoiTuong cheDo)
        {
            var ds = new List<(string, string)>();
            void Doc(SqliteConnection cn, SqliteTransaction? tran, string bang)
            {
                if (!Module_HeThong.TonTaiBang(cn, tran, bang)) return;
                using var cmd = TaoLenh(cn, tran, $"SELECT SoHieu, HoVaTen FROM \"{bang}\"");
                using var rd = cmd.ExecuteReader();
                while (rd.Read()) ds.Add((GiaiMaO(rd, 0), GiaiMaO(rd, 1)));
            }
            Doc(cn2, tran2, Module_CheDoDoiTuong.BaNhat(cheDo));
            Doc(cn2, tran2, Module_CheDoDoiTuong.SoVangBaNhat(cheDo));
            string csdl4 = Module_DanduongGPS.DuongDanCSDL4;
            if (File.Exists(csdl4))
            {
                using var cn4 = MoKetNoi(csdl4);
                Doc(cn4, null, Module_CheDoDoiTuong.ThiDuaThang(cheDo));
                Doc(cn4, null, Module_CheDoDoiTuong.KhenThuongNguoi(cheDo));
                Doc(cn4, null, Module_CheDoDoiTuong.GiayKhen(cheDo));
            }
            return ds;
        }
        // TIỆN ÍCH SQLITE
        /// <summary>Mode=ReadWrite: sai đường dẫn sẽ báo lỗi thay vì lặng lẽ tạo ra 1 CSDL rỗng mới.</summary>
        private static SqliteConnection MoKetNoi(string duongDanCsdl)
        {
            var csb = new SqliteConnectionStringBuilder { DataSource = duongDanCsdl, Mode = SqliteOpenMode.ReadWrite };
            var conn = new SqliteConnection(csb.ToString());
            try
            {
                conn.Open();
                return conn;
            }
            catch
            {
                conn.Dispose();
                throw;
            }
        }
        private static SqliteCommand TaoLenh(SqliteConnection conn, SqliteTransaction? tran, string sql)
        {
            var cmd = conn.CreateCommand();
            cmd.CommandText = sql;
            cmd.Transaction = tran;
            return cmd;
        }
        private static void GhiNhatKyNhap(CachNapExcel cach, int soLuong, string path, string doiTuong)
        {
            string viec = cach switch
            {
                CachNapExcel.ChiCapNhat => "Cập nhật",
                CachNapExcel.NapThem => "Nạp thêm",
                _ => "Xóa hết rồi nạp"
            };
            Module_NhatKy.GhiNhatKy(
                taiKhoan: Module_TaiKhoan.TenTaiKhoan_RAM,
                hanhDong: $"{viec} danh sách {soLuong} {doiTuong} từ file {Path.GetFileName(path)}",
                ghiChu: $"Thời gian: {ThoiGianHienTai()}");
        }
        // NẠP DỮ LIỆU THI ĐUA TẬP THỂ
        private sealed class DuLieuTapThe
        {
            public List<string> TenCot { get; } = new();
            public List<int> ChiSoCot { get; } = new();
            public List<string?[]> Dong { get; } = new();
        }
        public static async Task KiemTraVaNapDuLieuTapTheAsync(string filePath, string csdl4Path, IWin32Window? owner = null)
        {
            // 1. Quét tệp ở luồng nền (trước đây new XLWorkbook chạy ngay trên UI -> đơ giao diện)
            DuLieuTapThe? du;
            try
            {
                du = await Task.Run(() => DocSheetTapThe(filePath));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Lỗi đọc sheet tập thể: " + ex.Message);
                return;
            }
            // 2. Không có sheet / không có dữ liệu -> thoát lặng lẽ
            if (du == null) return;
            // 3. Chỉ hỏi khi tệp thực sự có dữ liệu tập thể
            var traLoi = MessageBox.Show(
                owner,
                "Phát hiện dữ liệu 'Thống kê phân loại tập thể' trong file Excel.\n\nBạn có muốn nạp dữ liệu thi đua tập thể này vào hệ thống không?",
                "Xác nhận nạp dữ liệu Tập thể",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (traLoi != DialogResult.Yes) return;
            // 4. Ghi CSDL ở luồng nền; thông báo lỗi hiển thị trên luồng UI
            List<string> boQua;
            try
            {
                boQua = await Task.Run(() => GhiTapThe(csdl4Path, du));
            }
            catch (Exception ex)
            {
                MessageBox.Show(owner, "Lỗi khi nạp dữ liệu tập thể vào CSDL:\n" + ex.Message, Module_HeThong.TieuDe_Loi, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (boQua.Count > 0)
                MessageBox.Show(owner, "Các đơn vị sau trong tệp không khớp đơn vị nào đã khai báo nên KHÔNG được nạp:\n\n"
                    + string.Join("\n", boQua.Take(15).Select(x => "• " + x)) + (boQua.Count > 15 ? $"\n... và {boQua.Count - 15} đơn vị khác" : "")
                    + "\n\n(Đã đối chiếu tên và ký hiệu trong \"Danh sách các đơn vị trực thuộc\".)",
                    "Thi đua tập thể", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            // Ghi nhật ký nằm NGOÀI khối ghi CSDL: lỗi nhật ký không còn bị nhầm thành lỗi nạp dữ liệu
            try
            {
                Module_NhatKy.GhiNhatKy(
                    taiKhoan: Module_TaiKhoan.TenTaiKhoan_RAM,
                    hanhDong: "Nạp dữ liệu thi đua tập thể thành công",
                    ghiChu: ThoiGianHienTai());
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Lỗi ghi nhật ký tập thể: " + ex.Message);
            }
        }
        private static DuLieuTapThe? DocSheetTapThe(string filePath)
        {
            if (!File.Exists(filePath)) return null;
            using var stream = MoTepDoc(filePath);
            using var reader = ExcelReaderFactory.CreateReader(stream);
            do
            {
                if (!string.Equals(reader.Name, SheetTapThe, StringComparison.OrdinalIgnoreCase)) continue;
                var kq = new DuLieuTapThe();
                if (!reader.Read()) return null; // sheet rỗng
                // Dòng đầu = tiêu đề (không còn cố định "dòng 2" như trước)
                for (int i = 0; i < reader.FieldCount; i++)
                {
                    string ten = DocO(reader, i);
                    if (ten.Length == 0) continue;
                    kq.TenCot.Add(ten);
                    kq.ChiSoCot.Add(i);
                }
                if (kq.TenCot.Count == 0) return null;
                while (reader.Read())
                {
                    var giaTri = new string?[kq.TenCot.Count];
                    bool coDuLieu = false;
                    for (int k = 0; k < giaTri.Length; k++)
                    {
                        string v = DocO(reader, kq.ChiSoCot[k]);
                        if (v.Length == 0) continue;
                        giaTri[k] = v;
                        coDuLieu = true;
                    }
                    if (coDuLieu) kq.Dong.Add(giaTri); // bỏ dòng trống (trước đây chèn cả dòng NULL)
                }
                return kq.Dong.Count > 0 ? kq : null;
            } while (reader.NextResult());
            return null;
        }
        /// <summary>Trả về tên các đơn vị trong tệp không khớp đơn vị đã khai báo (bị bỏ qua).</summary>
        private static List<string> GhiTapThe(string csdl4Path, DuLieuTapThe du) => GhiTapTheVoi(csdl4Path, du, null);
        /// <param name="doiChieu">Tên trong tệp -> tên đơn vị đã khai báo (null = không khớp). null = đối chiếu theo csdl2 hiện hành.</param>
        private static List<string> GhiTapTheVoi(string csdl4Path, DuLieuTapThe du, Func<string, string?>? doiChieu)
        {
            using var conn = MoKetNoi(csdl4Path);
            Module_ThiDuaTapThe.DamBaoBang(conn);
            // CHỐNG SQL INJECTION: tên cột lấy từ tiêu đề Excel (dữ liệu bên ngoài) -> chỉ chấp nhận
            // tên cột có thật trong bảng, và luôn đặt trong dấu nháy kép.
            var cotHopLe = DocTenCotBang(conn, BangTapThe);
            if (cotHopLe.Count == 0)
                throw new InvalidDataException($"Không tìm thấy bảng '{BangTapThe}' trong CSDL.");
            var cotSql = new List<string>(du.TenCot.Count);
            var chiSo = new List<int>(du.TenCot.Count);   // vị trí trong dòng của từng cột sẽ ghi
            int viTriDonVi = -1;
            var khongHopLe = new List<string>();
            var daGap = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            for (int k = 0; k < du.TenCot.Count; k++)
            {
                string ten = du.TenCot[k];
                if (!cotHopLe.TryGetValue(ten, out string? chuan)) { khongHopLe.Add(ten); continue; }
                if (!daGap.Add(chuan)) throw new InvalidDataException($"Tiêu đề cột bị trùng: {ten}");
                if (chuan.Equals("ID", StringComparison.OrdinalIgnoreCase)) continue; // ID do phần mềm cấp theo đơn vị
                if (chuan.Equals(Module_ThiDuaTapThe.CotDonVi, StringComparison.OrdinalIgnoreCase)) viTriDonVi = k;
                cotSql.Add("\"" + chuan.Replace("\"", "\"\"") + "\"");
                chiSo.Add(k);
            }
            if (khongHopLe.Count > 0)
                throw new InvalidDataException("Tệp Excel có cột không khớp với CSDL: " + string.Join(", ", khongHopLe));
            if (cotSql.Count == 0) throw new InvalidDataException("Tệp Excel không có cột kết quả thi đua tập thể.");
            var dsThamSo = new string[cotSql.Count];
            for (int k = 0; k < dsThamSo.Length; k++) dsThamSo[k] = "$p" + k;
            using var tran = conn.BeginTransaction(); // lỗi giữa chừng => tự Rollback khi thoát khối
            // Tệp có cột DonVi = bản chụp đầy đủ => thay toàn bộ. Tệp cũ (chỉ đơn vị cấp trên) => chỉ thay dòng ID = 1.
            if (viTriDonVi >= 0)
            {
                using var xoa = TaoLenh(conn, tran, $"DELETE FROM \"{BangTapThe}\"");
                xoa.ExecuteNonQuery();
            }
            // ID = NULL => SQLite tự cấp số mới cho đơn vị trực thuộc
            using var cmd = TaoLenh(conn, tran,
                $"INSERT OR REPLACE INTO \"{BangTapThe}\" (ID, {string.Join(", ", cotSql)}) VALUES ($id, {string.Join(", ", dsThamSo)})");
            var pId = cmd.Parameters.Add("$id", SqliteType.Integer);
            var ps = new SqliteParameter[dsThamSo.Length];
            for (int k = 0; k < ps.Length; k++) ps[k] = cmd.Parameters.Add(dsThamSo[k], SqliteType.Text);
            string TenDonViCua(string?[] d) => viTriDonVi >= 0 ? (d[viTriDonVi] ?? "").Trim() : "";
            var donViDaGhi = new HashSet<string>(Module_DonVi.SoSanhBang);
            var boQua = new List<string>();
            // Tên đơn vị trong tệp phải quy về đúng tên đã khai báo (ví dụ "ĐẠI ĐỘI 1" => "C1,D2"), không thì bỏ qua: tránh sinh thêm đơn vị lạ
            if (viTriDonVi >= 0 && doiChieu == null)
            {
                var (tenChinh, khaiBao, bangTen) = Module_ThiDuaTapThe.LayBoDoiChieu(Csdl2Path);
                doiChieu = ten => Module_ThiDuaTapThe.TimDonVi(ten, tenChinh, khaiBao, bangTen);
            }
            // 1 command + tham số tạo 1 lần, chỉ đổi Value theo từng dòng (trước đây: tạo command + AddWithValue mỗi dòng)
            // Đơn vị cấp trên (không có tên đơn vị) ghi TRƯỚC để giữ ID = 1
            foreach (var dong in du.Dong.OrderBy(d => TenDonViCua(d).Length > 0))
            {
                string tenTrongTep = TenDonViCua(dong);
                string? donVi = tenTrongTep.Length == 0 ? "" : doiChieu!(tenTrongTep);
                if (donVi == null) { if (!boQua.Contains(tenTrongTep)) boQua.Add(tenTrongTep); continue; }
                if (!donViDaGhi.Add(donVi)) continue; // trùng đơn vị: giữ dòng đầu
                pId.Value = donVi.Length == 0 ? Module_ThiDuaTapThe.IdDonViChinh : DBNull.Value;
                for (int k = 0; k < ps.Length; k++)
                {
                    string? v = dong[chiSo[k]];
                    ps[k].Value = v == null ? DBNull.Value : Module_BaoMatAES.MaHoa(v); // 🔒 mã hóa AES
                }
                cmd.ExecuteNonQuery();
            }
            tran.Commit();
            Module_ThiDuaTapThe.DamBaoBang(conn);   // tệp không có dòng đơn vị cấp trên: tạo lại dòng ID = 1 trống
            return boQua;
        }
        private static Dictionary<string, string> DocTenCotBang(SqliteConnection conn, string tenBang)
        {
            var kq = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            using var cmd = TaoLenh(conn, null, $"PRAGMA table_info(\"{tenBang}\")"); // tenBang là hằng nội bộ
            using var rd = cmd.ExecuteReader();
            while (rd.Read())
            {
                string ten = rd.GetString(1);
                kq[ten] = ten;
            }
            return kq;
        }
    }
}