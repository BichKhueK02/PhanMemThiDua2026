// TÓM TẮT MODULE Module_ExcelAnToan (tự sinh bằng công cụ quét Roslyn E:\25. TomTatModule, không sửa tay, chạy lại công cụ để cập nhật)
// Khai báo: Module_ExcelAnToan (static class), Module_BanQuyen (static class)
// Được dùng ở 27 tệp: 15 form, 12 module.
//    Các form gọi: Form1_8_HeThong_TaiKhoanDaDangKy, Form1_9_HeThong_NhatKy, Form2_2_PhanLoai_DanhSach, Form2_10_PhanLoai_CBCSTrongDienQuanLy,
//       Form3_2_ThiDua_CaNhan, Form3_3_ThiDua_TapThe, Form3_5_ThiDua_TapTheNamCu, Form3_6_ThiDua_XemTapTheNamCu, Form3_10_ThiDua_XuatExcelTinhToan,
//       Form4_2_KhenThuong_CaNhan, Form4_3_KhenThuong_TapThe, Form4_4_KhenThuong_CaNhanNamCu, Form4_5_KhenThuong_TapTheNamCu, Form5_2_BaNhat_QuanLy,
//       Form6_6_CaiDat_TinhThanhPho
//    Các module gọi: Module_BaNhat, Module_GiaoDien_2_11_PhanLoai_TraCuuThiDuaGanDay, Module_GiaoDien_7_4_CongCu_XuatTepPdf,
//       Module_GiaoDien_7_7_CongCu_XemTruocKhiIn, Module_HoTroLuuDataTheoNamCu, Module_KeoThaExcel, Module_NapKetQuaTuDonVi,
//       Module_SaoLuuKhoiPhucKhenThuong, Module_XuatBienBan, Module_XuatNhapDuLieuThiDua, Module_XuatPhanLoai, Module_XuatPhieu
//
// 1. Hàm ApKieuKhoi được gọi ở 1 tệp:
//    - Module_XuatPhanLoai, trong hàm: DinhDangKhoiDuLieu, GhiSheetCBCS, GhiSheetTanBinh
//
// 2. Hàm DatDoRongCot được gọi ở 5 tệp:
//    - Form1_8_HeThong_TaiKhoanDaDangKy, trong hàm: XuatExcelCore
//    - Form1_9_HeThong_NhatKy, trong hàm: xuatNhatKy_ToolStripMenuItem_Click
//    - Form3_2_ThiDua_CaNhan, trong hàm: GhiSheetPhanLoaiTapThe
//    - Form4_2_KhenThuong_CaNhan, trong hàm: GhiFileExcelKhenThuongToanBo, GhiTepThongKeSoLieu
//    - Form4_4_KhenThuong_CaNhanNamCu, trong hàm: GhiTepThongKeSoLieu
//
// 3. Hàm KeVien được gọi ở 6 tệp:
//    - Form1_8_HeThong_TaiKhoanDaDangKy, trong hàm: XuatExcelCore
//    - Form3_2_ThiDua_CaNhan, trong hàm: GhiSheetPhanLoaiTapThe
//    - Form3_10_ThiDua_XuatExcelTinhToan, trong hàm: XuatExcel
//    - Form4_2_KhenThuong_CaNhan, trong hàm: GhiTepThongKeDonVi, GhiTepThongKeSoLieu
//    - Form4_4_KhenThuong_CaNhanNamCu, trong hàm: GhiTepThongKeSoLieu
//    - Form5_2_BaNhat_QuanLy, trong hàm: toolStripMenuItem_ToTrinhBaNhat_Click
//
// 4. Hàm KiemTraCoTheGhi được gọi ở 2 tệp:
//    - Form1_8_HeThong_TaiKhoanDaDangKy, trong hàm: XuatExcelCore
//    - Form4_2_KhenThuong_CaNhan, trong hàm: GhiTepThongKeDonViTxt
//
// 5. Hàm KiemTraGoiDoc được gọi ở 8 tệp:
//    - Form2_2_PhanLoai_DanhSach, trong hàm: ChayNhapDuLieuTuFileExcelAsync
//    - Form3_2_ThiDua_CaNhan, trong hàm: NhapTuTepExcelAsync
//    - Form6_6_CaiDat_TinhThanhPho, trong hàm: kryptonButton1_NhapData_Click
//    - Module_BaNhat, trong hàm: KiemTraKichThuocTep
//    - Module_GiaoDien_7_4_CongCu_XuatTepPdf, trong hàm: LietKeTenSheet
//    - Module_KeoThaExcel, trong hàm: KiemTraCauTrucAsync
//    - Module_NapKetQuaTuDonVi, trong hàm: DocExcel
//    - Module_SaoLuuKhoiPhucKhenThuong, trong hàm: DocTepSaoLuu
//
// 6. Hàm LamNongLuu được gọi ở 1 tệp:
//    - Module_GiaoDien_7_7_CongCu_XemTruocKhiIn, trong hàm: Dung
//
// 7. Hàm LuuAnToan được gọi ở 21 tệp:
//    - Form1_8_HeThong_TaiKhoanDaDangKy, trong hàm: XuatExcelCore
//    - Form1_9_HeThong_NhatKy, trong hàm: xuatNhatKy_ToolStripMenuItem_Click
//    - Form2_10_PhanLoai_CBCSTrongDienQuanLy, trong hàm: ExportExcelToPath
//    - Form3_2_ThiDua_CaNhan, trong hàm: kryptonButton_XuatData_Click
//    - Form3_3_ThiDua_TapThe, trong hàm: kryptonButton_XuatTepExcel_Click
//    - Form3_5_ThiDua_TapTheNamCu, trong hàm: XuatTepExcel
//    - Form3_6_ThiDua_XemTapTheNamCu, trong hàm: kryptonButton_XuatTepExcel_Click
//    - Form3_10_ThiDua_XuatExcelTinhToan, trong hàm: XuatExcel
//    - Form4_2_KhenThuong_CaNhan, trong hàm: GhiFileExcelKhenThuongToanBo, GhiTepThongKeDonVi, GhiTepThongKeSoLieu
//    - Form4_3_KhenThuong_TapThe, trong hàm: xuatDuLieuRaTepExcel_ToolStripMenuItem_Click
//    - Form4_4_KhenThuong_CaNhanNamCu, trong hàm: GhiTepThongKeSoLieu
//    - Form4_5_KhenThuong_TapTheNamCu, trong hàm: xuatDuLieuRaTepExcel_ToolStripMenuItem_Click
//    - Form5_2_BaNhat_QuanLy, trong hàm: toolStripMenuItem_ToTrinhBaNhat_Click
//    - Form6_6_CaiDat_TinhThanhPho, trong hàm: kryptonButton1_XuatData_Click
//    - Module_BaNhat, trong hàm: LuuTepAnToan
//    - Module_GiaoDien_2_11_PhanLoai_TraCuuThiDuaGanDay, trong hàm: XuatExcel
//    - Module_HoTroLuuDataTheoNamCu, trong hàm: XuatExcelLichSuCore
//    - Module_SaoLuuKhoiPhucKhenThuong, trong hàm: GhiTepSaoLuu
//    - Module_XuatBienBan, trong hàm: Xuat
//    - Module_XuatNhapDuLieuThiDua, trong hàm: LuuAnToan
//    - Module_XuatPhanLoai, trong hàm: LuuAnToan
//
// 8. Hàm Module_BanQuyen.DongDauExcel được gọi ở 21 tệp:
//    - Form1_8_HeThong_TaiKhoanDaDangKy, trong hàm: XuatExcelCore
//    - Form1_9_HeThong_NhatKy, trong hàm: xuatNhatKy_ToolStripMenuItem_Click
//    - Form2_10_PhanLoai_CBCSTrongDienQuanLy, trong hàm: ExportExcelToPath
//    - Form3_2_ThiDua_CaNhan, trong hàm: kryptonButton_XuatData_Click
//    - Form3_3_ThiDua_TapThe, trong hàm: kryptonButton_XuatTepExcel_Click
//    - Form3_5_ThiDua_TapTheNamCu, trong hàm: XuatTepExcel
//    - Form3_6_ThiDua_XemTapTheNamCu, trong hàm: kryptonButton_XuatTepExcel_Click
//    - Form3_10_ThiDua_XuatExcelTinhToan, trong hàm: XuatExcel
//    - Form4_2_KhenThuong_CaNhan, trong hàm: GhiFileExcelKhenThuongToanBo, GhiTepThongKeDonVi, GhiTepThongKeSoLieu
//    - Form4_3_KhenThuong_TapThe, trong hàm: xuatDuLieuRaTepExcel_ToolStripMenuItem_Click
//    - Form4_4_KhenThuong_CaNhanNamCu, trong hàm: GhiTepThongKeSoLieu
//    - Form4_5_KhenThuong_TapTheNamCu, trong hàm: xuatDuLieuRaTepExcel_ToolStripMenuItem_Click
//    - Form6_6_CaiDat_TinhThanhPho, trong hàm: kryptonButton1_XuatData_Click
//    - Module_BaNhat, trong hàm: XuatDanhSachBaNhatToExcelAsync, XuatDanhSachSoVangToExcelAsync, XuatDuLieuGocSoVangRaExcelAsync,
//         XuatDuLieuRaTepExcelTuCSDL_ToiUu
//    - Module_GiaoDien_2_11_PhanLoai_TraCuuThiDuaGanDay, trong hàm: XuatExcel
//    - Module_HoTroLuuDataTheoNamCu, trong hàm: XuatExcelLichSuCore
//    - Module_SaoLuuKhoiPhucKhenThuong, trong hàm: GhiTepSaoLuu
//    - Module_XuatBienBan, trong hàm: Xuat
//    - Module_XuatNhapDuLieuThiDua, trong hàm: XuatTongHop
//    - Module_XuatPhanLoai, trong hàm: TaoFileTatCaCore, TaoTrinhKyCBCSCore, TaoTrinhKyTanBinhCore
//    - Module_XuatPhieu, trong hàm: Xuat
//
// 9. Hàm NapDong được gọi ở 8 tệp:
//    - Form1_8_HeThong_TaiKhoanDaDangKy, trong hàm: XuatExcelCore
//    - Form3_2_ThiDua_CaNhan, trong hàm: GhiSheetPhanLoaiTapThe
//    - Form4_2_KhenThuong_CaNhan, trong hàm: GhiFileExcelKhenThuongToanBo, GhiTepThongKeDonVi, GhiTepThongKeSoLieu
//    - Form4_4_KhenThuong_CaNhanNamCu, trong hàm: GhiTepThongKeSoLieu
//    - Form5_2_BaNhat_QuanLy, trong hàm: toolStripMenuItem_ToTrinhBaNhat_Click
//    - Module_GiaoDien_2_11_PhanLoai_TraCuuThiDuaGanDay, trong hàm: XuatExcel
//    - Module_HoTroLuuDataTheoNamCu, trong hàm: XuatExcelLichSuCore
//    - Module_XuatPhanLoai, trong hàm: GhiSheetCBCS, TaoTrinhKyCBCSCore, TaoTrinhKyTanBinhCore
//
// 10. Hàm NapDongLuoi được gọi ở 2 tệp:
//    - Form3_10_ThiDua_XuatExcelTinhToan, trong hàm: XuatExcel
//    - Module_XuatNhapDuLieuThiDua, trong hàm: DocDanhSachVaoSheet
//
// 11. Hàm ThuXuatVaoRam được gọi ở 1 tệp:
//    - Module_XuatPhieu, trong hàm: Xuat
//
// 12. Hàm TuCoDongNhanh được gọi ở 1 tệp:
//    - Module_XuatPhanLoai, trong hàm: TaoTrinhKyCBCSCore, TaoTrinhKyTanBinhCore
//
// 13. Hàm VienManh được gọi ở 1 tệp:
//    - Module_XuatPhanLoai, trong hàm: DinhDangKhoiDuLieu, GhiSheetCBCS, GhiSheetTanBinh
//
// 14. Biến XuatVaoRam được dùng ở 2 tệp:
//    - Form6_6_CaiDat_TinhThanhPho, trong hàm: kryptonButton1_XuatData_Click
//    - Module_XuatPhieu, trong hàm: Xuat
// HẾT TÓM TẮT MODULE Module_ExcelAnToan
// Tệp gộp (2026-11-30) từ 2 module: Module_ExcelAnToan, Module_BanQuyen. Mỗi phần sau phần đầu bắt đầu bằng dòng "═══ Phần gộp từ ...".
using ClosedXML.Excel;
using System.IO.Compression;
//TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026
// Tiện ích xuất Excel dùng chung (ClosedXML):
//  - LuuAnToan: ghi ra tệp tạm cùng thư mục -> kiểm tra gói XLSX -> thay thế nguyên tử. Lỗi giữa chừng
//    (mất điện, diệt virus khóa tệp, tệp đang mở trong Excel) không bao giờ để lại tệp đích cụt/hỏng.
//  - KiemTraCoTheGhi: phát hiện sớm tệp đích đang mở trong Excel TRƯỚC khi tốn công dựng workbook.
//  - NapDong / DongTuMang: nạp dữ liệu bằng InsertData 1 lần (thay vì gán từng ô .Value).
//  - DatDoRongCot: tính độ rộng cột theo độ dài chuỗi (thay AdjustToContents đo từng ô bằng GDI, rất chậm).
namespace PhanMemThiDua2026
{
    internal static class Module_ExcelAnToan
    {
        private static readonly Lock _khoaLuu = new();
        private const int HR_SHARING_VIOLATION = unchecked((int)0x80070020);
        private const int HR_LOCK_VIOLATION = unchecked((int)0x80070021);
        // ===================== LƯU TỆP AN TOÀN =====================
        /// <summary>
        /// Lưu workbook an toàn: tệp tạm duy nhất cùng thư mục, ép ghi xuống đĩa, xác minh cấu trúc XLSX,
        /// rồi thay thế tệp đích (giữ nguyên tệp cũ nếu bất kỳ bước nào thất bại).
        /// </summary>
        public static void LuuAnToan(XLWorkbook wb, string fileDich)
        {
            ArgumentNullException.ThrowIfNull(wb);
            ArgumentException.ThrowIfNullOrWhiteSpace(fileDich);
            string dich = Path.GetFullPath(fileDich);
            string duoi = Path.GetExtension(dich);
            if (string.IsNullOrEmpty(duoi)) { duoi = ".xlsx"; dich += duoi; }
            string thuMuc = Path.GetDirectoryName(dich)
                ?? throw new IOException("Không xác định được thư mục lưu Excel.");
            lock (_khoaLuu)
            {
                if (XuatVaoRam != null)
                {
                    var trongRam = new MemoryStream();   // không Dispose: xem chú thích MemoryStream bên dưới
                    wb.SaveAs(trongRam);
                    if (ThuXuatVaoRam(dich, trongRam)) return;
                }
                Directory.CreateDirectory(thuMuc);
                KiemTraCoTheGhi(dich);
                // Giữ đúng phần mở rộng (.xlsx/.xlsm) vì ClosedXML chọn định dạng theo đuôi tệp
                string tam = Path.Combine(thuMuc, $".{Path.GetFileNameWithoutExtension(dich)}.{Guid.NewGuid():N}.tmp{duoi}");
                try
                {
                    // Ghi vào MemoryStream rồi mới xuống đĩa:
                    //  (1) ClosedXML không từ chối đuôi tệp riêng (vd tệp sao lưu .pmtd...);
                    //  (2) sau SaveAs, ClosedXML giữ tham chiếu tới đích lần trước để làm nguồn cho lần lưu sau. Nếu đích là
                    //      tệp tạm (đã đổi tên) hay FileStream (đã đóng) thì lần lưu thứ 2 sẽ lỗi. MemoryStream không Dispose
                    //      -> luôn còn sống cùng workbook, GC tự thu hồi khi workbook bị giải phóng.
                    var bo = new MemoryStream();
                    wb.SaveAs(bo);
                    using (var fs = new FileStream(tam, FileMode.CreateNew, FileAccess.Write, FileShare.None, 1 << 16))
                    {
                        bo.Position = 0;
                        bo.CopyTo(fs);
                        fs.Flush(true);
                    }
                    XacMinhGoiXlsx(tam);
                    ThayThe(tam, dich);
                }
                finally
                {
                    try { if (File.Exists(tam)) File.Delete(tam); }
                    catch (IOException) { }
                    catch (UnauthorizedAccessException) { }
                }
            }
        }
        // ===================== XUẤT VÀO RAM (chỉ cho công cụ kiểm thử giao diện) =====================
        /// <summary>
        /// null (luôn luôn, khi người dùng chạy phần mềm) = ghi tệp xuống đĩa như bình thường.
        /// Chỉ công cụ kiểm thử giao diện (E:\20. KiemThuGiaoDien_PhanMemThiDua2026) gán qua reflection khi BỎ tích
        /// "Xuất tệp ra đĩa": khi đó tệp Excel xuất qua <see cref="LuuAnToan"/> và phiếu (Module_XuatPhieu) được dựng
        /// đầy đủ + kiểm tra cấu trúc XLSX TRONG RAM rồi giao cho hàm này (đường dẫn đích, nội dung), không ghi đĩa.
        /// </summary>
        internal static Action<string, byte[]>? XuatVaoRam;
        /// <summary>Đang bật xuất vào RAM => kiểm tra gói rồi giao nội dung cho <see cref="XuatVaoRam"/>, trả true (nơi gọi bỏ bước ghi đĩa).</summary>
        internal static bool ThuXuatVaoRam(string fileDich, MemoryStream noiDung)
        {
            var nhan = XuatVaoRam;
            if (nhan == null) return false;
            noiDung.Position = 0;
            using (var zip = new ZipArchive(noiDung, ZipArchiveMode.Read, leaveOpen: true))
            {
                var wbXml = zip.GetEntry("xl/workbook.xml");
                if (zip.GetEntry("[Content_Types].xml") is null || wbXml is null)
                    throw new InvalidDataException("Tệp Excel dựng trong RAM không có cấu trúc XLSX hợp lệ.");
                using var s = wbXml.Open();
                s.CopyTo(Stream.Null);
            }
            nhan(Path.GetFullPath(fileDich), noiDung.ToArray());
            return true;
        }
        private static int _daLamNongLuu;
        /// <summary>
        /// Lưu thử MỘT lần mỗi phiên một sổ tính tí hon vào RAM (đủ các loại phần tử tệp xuất có: kiểu chữ, viền, nền, ô gộp,
        /// chữ định dạng riêng, công thức, ngắt trang, trang ẩn) để .NET biên dịch sẵn đường lưu của ClosedXML ở nền.
        /// Lần bấm Xuất đầu tiên đỡ ~0,5 s biên dịch + nạp phông để đo cột. Không ghi đĩa; lỗi bỏ qua.
        /// </summary>
        public static void LamNongLuu()
        {
            if (Interlocked.Exchange(ref _daLamNongLuu, 1) != 0) return;
            try
            {
                using var wb = new XLWorkbook();
                var ws = wb.AddWorksheet("A");
                var o = ws.Cell(1, 1);
                o.Value = "Thử";
                o.Style.Font.FontName = "Times New Roman";
                o.Style.Font.Bold = true;
                o.Style.Alignment.WrapText = true;
                o.Style.Fill.BackgroundColor = XLColor.LightGray;
                o.Style.NumberFormat.Format = "@";
                VienManh(o.Style);
                ws.Range(2, 1, 2, 3).Merge().Value = "Gộp";
                ws.Cell(3, 1).GetRichText().AddText("Chữ ").SetBold().AddText("riêng").SetUnderline();
                ws.Cell(4, 1).Value = 1;
                ws.Cell(4, 2).FormulaA1 = "=A4*2";
                ws.Row(1).Height = 20;
                ws.Column(1).Width = 12;
                // Nạp sẵn bộ đo phông của ClosedXML (lần đầu mỗi phiên phải đọc phông hệ thống) cho các nơi còn dùng AdjustToContents
                ws.Cell(1, 5).Value = "Đo cỡ chữ";
                ws.Column(5).AdjustToContents();
                ws.PageSetup.AddHorizontalPageBreak(2);
                wb.AddWorksheet("B").Visibility = XLWorksheetVisibility.Hidden;
                wb.SaveAs(new MemoryStream());
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine("[LamNongLuu] " + ex.Message); }
        }
        /// <summary>
        /// Ném IOException có thông báo dễ hiểu nếu tệp đích đang bị chương trình khác (thường là Excel) mở.
        /// Gọi trước khi dựng workbook để người dùng không phải chờ xong mới biết lỗi.
        /// </summary>
        public static void KiemTraCoTheGhi(string fileDich)
        {
            if (string.IsNullOrWhiteSpace(fileDich) || !File.Exists(fileDich)) return;
            try
            {
                using var fs = new FileStream(fileDich, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
            }
            catch (IOException ex) when (LaLoiKhoaTep(ex))
            {
                throw new IOException(ThongBaoTepDangMo(fileDich), ex);
            }
            catch (UnauthorizedAccessException ex)
            {
                throw new IOException($"Không có quyền ghi tệp '{Path.GetFileName(fileDich)}' (tệp chỉ đọc hoặc thư mục bị khóa).", ex);
            }
        }
        // ===================== KIỂM TRA TỆP ĐẦU VÀO (đọc) =====================
        /// <summary>Tổng dung lượng SAU GIẢI NÉN tối đa của một tệp xlsx nhập vào. Danh sách 10.000 người chỉ khoảng 15-40 MB.</summary>
        public const long GiaiNenToiDaBytes = 250L * 1024 * 1024;
        /// <summary>
        /// Kiểm tra nhanh tệp xlsx người dùng chọn TRƯỚC khi đưa vào ClosedXML: đúng gói ZIP, có workbook.xml, tổng dung lượng giải nén
        /// không vượt giới hạn (dung lượng nén trên đĩa không phản ánh RAM thật khi mở). Chỉ đọc danh mục ZIP, không giải nén.
        /// Trả null nếu hợp lệ, ngược lại là thông báo lỗi tiếng Việt.
        /// </summary>
        public static string? KiemTraGoiDoc(string tep)
        {
            try
            {
                // Mở chia sẻ ghi/xóa: tệp đang mở trong Excel/WPS vẫn kiểm được (ZipFile.OpenRead chỉ chia sẻ đọc => báo khóa nhầm)
                using var fs = new FileStream(tep, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
                using var zip = new ZipArchive(fs, ZipArchiveMode.Read);
                if (zip.GetEntry("xl/workbook.xml") is null)
                    return "Tệp không phải sổ làm việc Excel hợp lệ (.xlsx/.xlsm).";
                long tong = 0;
                foreach (var e in zip.Entries)
                {
                    tong += e.Length;
                    if (tong > GiaiNenToiDaBytes)
                        return $"Tệp Excel có dữ liệu bên trong quá lớn (hơn {GiaiNenToiDaBytes / 1048576} MB sau khi giải nén). Hệ thống từ chối nạp để bảo vệ bộ nhớ.";
                }
                return null;
            }
            catch (InvalidDataException) { return "Tệp Excel bị hỏng hoặc không đúng định dạng .xlsx."; }
            catch (IOException ex) { return "Không đọc được tệp Excel: " + ex.Message; }
            catch (UnauthorizedAccessException) { return "Không có quyền đọc tệp Excel."; }
        }
        private static void XacMinhGoiXlsx(string tep)
        {
            using (var fs = new FileStream(tep, FileMode.Open, FileAccess.ReadWrite, FileShare.Read))
            {
                if (fs.Length == 0) throw new InvalidDataException("Tệp Excel tạm rỗng.");
                fs.Flush(true);   // ép ghi xuống đĩa trước khi thay thế
            }
            using var zip = ZipFile.OpenRead(tep);   // tệp cụt/hỏng sẽ ném InvalidDataException tại đây
            var wbXml = zip.GetEntry("xl/workbook.xml");
            if (zip.GetEntry("[Content_Types].xml") is null || wbXml is null)
                throw new InvalidDataException("Tệp Excel tạm không có cấu trúc XLSX hợp lệ.");
            using var s = wbXml.Open();
            s.CopyTo(Stream.Null);   // đọc thử để chắc chắn giải nén được
        }
        private static void ThayThe(string tam, string dich)
        {
            try
            {
                if (!File.Exists(dich)) { File.Move(tam, dich); return; }
                try
                {
                    File.Replace(tam, dich, null);   // nguyên tử trên NTFS, giữ thuộc tính/ACL của tệp đích
                }
                catch (PlatformNotSupportedException) { File.Move(tam, dich, overwrite: true); }
                catch (IOException ex) when (!LaLoiKhoaTep(ex))
                {
                    // Một số ổ mạng/USB FAT32 không hỗ trợ ReplaceFile -> dùng Move đè
                    File.Move(tam, dich, overwrite: true);
                }
            }
            catch (IOException ex) when (LaLoiKhoaTep(ex))
            {
                throw new IOException(ThongBaoTepDangMo(dich), ex);
            }
            catch (UnauthorizedAccessException ex)
            {
                throw new IOException($"Không có quyền ghi đè tệp '{Path.GetFileName(dich)}'. Tệp có thể đang mở hoặc ở chế độ chỉ đọc.", ex);
            }
        }
        private static bool LaLoiKhoaTep(IOException ex) => ex.HResult is HR_SHARING_VIOLATION or HR_LOCK_VIOLATION;
        private static string ThongBaoTepDangMo(string tep) =>
            $"Tệp '{Path.GetFileName(tep)}' đang được mở bởi chương trình khác (thường là Excel). Hãy đóng tệp rồi xuất lại.";
        // ===================== NẠP DỮ LIỆU NHANH =====================
        /// <summary>Chuỗi rỗng -> null để ô Excel thật sự trống (không phải ô chứa chuỗi rỗng).</summary>
        public static object? ChuanHoa(object? v) => v is string s && s.Length == 0 ? null : (v is DBNull ? null : v);
        /// <summary>
        /// Nạp toàn bộ các dòng vào trang tính bằng 1 lệnh InsertData (nhanh hơn gán từng ô nhiều lần).
        /// Trả về vùng dữ liệu vừa ghi (null nếu không có dòng nào).
        /// </summary>
        public static IXLRange? NapDong(IXLWorksheet ws, int hangDau, int cotDau, IReadOnlyList<object?[]> dong)
        {
            if (dong.Count == 0) return null;
            int soCot = 0;
            for (int i = 0; i < dong.Count; i++) if (dong[i].Length > soCot) soCot = dong[i].Length;
            for (int i = 0; i < dong.Count; i++)
            {
                var d = dong[i];
                for (int c = 0; c < d.Length; c++) d[c] = ChuanHoa(d[c]);
            }
            ws.Cell(hangDau, cotDau).InsertData(dong);
            return ws.Range(hangDau, cotDau, hangDau + dong.Count - 1, cotDau + Math.Max(soCot, 1) - 1);
        }
        // ===================== ĐỊNH DẠNG KHỐI LỚN NHANH =====================
        private static readonly System.Reflection.PropertyInfo? PpKieuGocO =
            typeof(XLWorkbook).Assembly.GetType("ClosedXML.Excel.XLCell")?
                .GetProperty("StyleValue", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
        /// <summary>
        /// Áp cùng một thay đổi kiểu cho mọi ô của khối [r1..r2] x [c1..c2] — kết quả y hệt gán qua Range(...).Style.
        /// range.Style của ClosedXML duyệt lại TOÀN khối cho MỖI thuộc tính gán (10.000 dòng x 7 thuộc tính ~ 0,5 giây);
        /// ở đây ô cùng kiểu gốc chỉ tính kiểu mới 1 lần rồi chép (~20 ms). Viền: gán đủ 4 cạnh trong <paramref name="doi"/>
        /// (= OutsideBorder + InsideBorder của cả khối). Không đọc được kiểu gốc (ClosedXML đổi cấu trúc) thì quay về cách cũ.
        /// </summary>
        public static void ApKieuKhoi(IXLWorksheet ws, int r1, int c1, int r2, int c2, Action<IXLStyle> doi)
        {
            if (r2 < r1 || c2 < c1) return;
            if (PpKieuGocO == null) { doi(ws.Range(r1, c1, r2, c2).Style); return; }
            var daTinh = new Dictionary<object, IXLStyle>(ReferenceEqualityComparer.Instance);
            for (int r = r1; r <= r2; r++)
                for (int c = c1; c <= c2; c++)
                {
                    var o = ws.Cell(r, c);
                    var goc = PpKieuGocO.GetValue(o);
                    if (goc == null) { doi(o.Style); continue; }
                    if (daTinh.TryGetValue(goc, out var moi)) { o.Style = moi; continue; }
                    doi(o.Style);                // ô đầu tiên của nhóm: đổi thật, các ô sau chép kiểu của nó
                    daTinh[goc] = o.Style;
                }
        }
        /// <summary>Viền mảnh đủ 4 cạnh mọi ô (dùng trong ApKieuKhoi thay OutsideBorder + InsideBorder).</summary>
        public static void VienManh(IXLStyle st)
        {
            st.Border.TopBorder = XLBorderStyleValues.Thin;
            st.Border.BottomBorder = XLBorderStyleValues.Thin;
            st.Border.LeftBorder = XLBorderStyleValues.Thin;
            st.Border.RightBorder = XLBorderStyleValues.Thin;
        }
        /// <summary>
        /// Tự co chiều cao dòng [tu..den] — kết quả y hệt Rows(tu, den).AdjustToContents().
        /// AdjustToContents đo chữ từng ô bằng GDI (10.000 dòng ~ 0,8 giây). Chiều cao tự co của một dòng chỉ phụ thuộc kiểu các ô +
        /// số dòng chữ (ô không xuống dòng) hoặc nguyên văn chữ (ô xuống dòng: cùng cột => cùng độ rộng), nên các dòng cùng "chữ ký"
        /// chỉ đo 1 dòng đại diện rồi chép chiều cao. Dòng có ô gộp/chữ định dạng riêng/công thức/co chữ/xoay chữ vẫn đo riêng.
        /// </summary>
        public static void TuCoDongNhanh(IXLWorksheet ws, int tu, int den)
        {
            if (den < tu) return;
            var dongGop = new HashSet<int>();
            foreach (var g in ws.MergedRanges)
            {
                int a = g.RangeAddress.FirstAddress.RowNumber, b = g.RangeAddress.LastAddress.RowNumber;
                if (b < tu || a > den) continue;
                for (int r = Math.Max(a, tu); r <= Math.Min(b, den); r++) dongGop.Add(r);
            }
            // Chữ ký từng dòng: duyệt ô MỘT lần cho cả vùng (CellsUsed theo từng dòng chậm gấp ~5 lần)
            int soDong = den - tu + 1;
            var chuKy = new System.Text.StringBuilder?[soDong];
            var rieng = new bool[soDong];
            var theoKieu = new Dictionary<object, int>(ReferenceEqualityComparer.Instance);   // kiểu gốc -> mã
            var maPhong = new Dictionary<string, int>(StringComparer.Ordinal);                 // phông -> mã
            foreach (var o in ws.Range(tu, 1, den, XLHelper.MaxColumnNumber).CellsUsed(XLCellsUsedOptions.All))
            {
                int i = o.Address.RowNumber - tu;
                if (rieng[i]) continue;
                int maKieu = o.HasRichText || o.HasFormula ? DoRieng : MaKieuChieuCao(o, theoKieu, maPhong);
                if (maKieu == DoRieng) { rieng[i] = true; continue; }
                var v = o.Value;
                string chu = v.IsText ? v.GetText() : "";
                var sb = (chuKy[i] ??= new System.Text.StringBuilder(64));
                sb.Append(o.Address.ColumnNumber).Append(':').Append(v.IsBlank || (v.IsText && chu.Length == 0) ? '-' : '+').Append(maKieu).Append('/');
                if ((maKieu & CoXuongDong) != 0)
                    sb.Append(v.IsText ? chu.Length : -1).Append('"').Append(v.IsText ? chu : o.GetFormattedString());   // độ dài trước => không lẫn ranh giới
                else
                {
                    int soDongChu = 1;
                    foreach (char ch in chu) if (ch == '\n') soDongChu++;
                    sb.Append(soDongChu);
                }
                sb.Append(';');
            }
            var daiDien = new Dictionary<string, double>(StringComparer.Ordinal);
            for (int r = tu; r <= den; r++)
            {
                int i = r - tu;
                var dong = ws.Row(r);
                if (rieng[i] || dongGop.Contains(r)) { dong.AdjustToContents(); continue; }
                var fd = dong.Style.Font;   // dòng không có ô nào: chiều cao theo phông của dòng
                string khoa = fd.FontName + "/" + fd.FontSize.ToString(System.Globalization.CultureInfo.InvariantCulture) + "|" + chuKy[i];
                if (daiDien.TryGetValue(khoa, out double cao)) { dong.Height = cao; continue; }
                dong.AdjustToContents();
                daiDien[khoa] = dong.Height;
            }
        }
        private const int DoRieng = -1, CoXuongDong = 1 << 24;
        /// <summary>
        /// Mã nhóm kiểu của ô cho chữ ký chiều cao. Ô không xuống dòng: cùng phông (tên, cỡ, đậm, nghiêng, gạch chân, chỉ số trên/dưới) cùng mã.
        /// Ô xuống dòng: mã riêng cho từng kiểu gốc (thụt lề/căn lề cũng ảnh hưởng chỗ ngắt dòng) + cờ CoXuongDong.
        /// DoRieng = co chữ/xoay chữ, hoặc xuống dòng mà không đọc được kiểu gốc. Kiểu gốc ClosedXML dùng chung giữa các ô giống nhau nên mỗi kiểu chỉ xét 1 lần.
        /// </summary>
        private static int MaKieuChieuCao(IXLCell o, Dictionary<object, int> theoKieu, Dictionary<string, int> maPhong)
        {
            object? goc = PpKieuGocO?.GetValue(o);
            if (goc != null && theoKieu.TryGetValue(goc, out int ma)) return ma;
            var s = o.Style;
            var al = s.Alignment;
            if (al.ShrinkToFit || al.TextRotation != 0) ma = DoRieng;
            else if (al.WrapText) ma = goc == null ? DoRieng : (theoKieu.Count + 1) | CoXuongDong;
            else
            {
                var f = s.Font;
                string ten = $"{f.FontName}/{f.FontSize}/{f.Bold}{f.Italic}{f.Underline}{f.VerticalAlignment}";
                if (!maPhong.TryGetValue(ten, out ma)) maPhong[ten] = ma = maPhong.Count + 1;
            }
            if (goc != null) theoKieu[goc] = ma;
            return ma;
        }
        /// <summary>
        /// Nạp dãy dòng LƯỜI (stream thẳng từ DataReader/DataView) bằng 1 lệnh InsertData, không tạo List trung gian.
        /// Dãy rỗng thì không ghi gì. Trả về true nếu có ít nhất 1 dòng.
        /// </summary>
        public static bool NapDongLuoi(IXLWorksheet ws, int hangDau, int cotDau, IEnumerable<object?[]> dong)
        {
            using var it = dong.GetEnumerator();
            if (!it.MoveNext()) return false;
            ws.Cell(hangDau, cotDau).InsertData(TiepTuc(it));
            return true;
            static IEnumerable<object?[]> TiepTuc(IEnumerator<object?[]> e)
            {
                do
                {
                    var d = e.Current;
                    for (int c = 0; c < d.Length; c++) d[c] = ChuanHoa(d[c]);
                    yield return d;
                } while (e.MoveNext());
            }
        }
        // ===================== ĐỘ RỘNG CỘT =====================
        /// <summary>
        /// Đặt độ rộng cột theo độ dài nội dung dài nhất (tiêu đề + dữ liệu). Thay thế AdjustToContents
        /// (đo từng ô bằng GDI, chậm và chiếm RAM với hàng nghìn dòng). Chỉ quét tối đa <paramref name="soDongMau"/> dòng.
        /// </summary>
        public static void DatDoRongCot(IXLWorksheet ws, IReadOnlyList<object?[]> dong, int cotDau = 1,
            IReadOnlyList<string?>? tieuDe = null, double toiThieu = 6, double toiDa = 60, int soDongMau = 5000)
        {
            int soCot = tieuDe?.Count ?? 0;
            int n = Math.Min(dong.Count, soDongMau);
            for (int i = 0; i < n; i++) if (dong[i].Length > soCot) soCot = dong[i].Length;
            for (int c = 0; c < soCot; c++)
            {
                int maxLen = 0;
                if (tieuDe != null && c < tieuDe.Count && tieuDe[c] is string td)
                    foreach (var phan in td.Split('\n')) if (phan.Length > maxLen) maxLen = phan.Length;
                for (int r = 0; r < n; r++)
                {
                    var d = dong[r];
                    if (c >= d.Length || d[c] is null) continue;
                    int len = d[c] is string s ? s.Length : Convert.ToString(d[c])?.Length ?? 0;
                    if (len > maxLen) maxLen = len;
                }
                ws.Column(cotDau + c).Width = Math.Clamp(maxLen * 1.15 + 2, toiThieu, toiDa);
            }
        }
        /// <summary>Kẻ viền mảnh trong + ngoài cho cả vùng bằng 1 lần đặt style (thay vì đặt viền từng ô).</summary>
        public static void KeVien(IXLRange? vung)
        {
            if (vung is null) return;
            vung.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            vung.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
        }
    }
}

// ════════════════════ Phần gộp từ Module_BanQuyen.cs (2026-11-30) ════════════════════
namespace PhanMemThiDua2026
{
    public static class Module_BanQuyen
    {
        //TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026
        private const string SheetName = "THONG_TIN";
        private static readonly string[] TieuDe =
        {
            "Tên phần mềm",
            "Phiên bản",
            "Ngày cập nhật",
            "Người phát triển",
            "Máy tính tạo tệp",
            "Ngày tháng năm tạo tệp",
            "Tên tài khoản tạo tệp",
            "Token",
            "Phiên bản" // ⭐ Thêm tiêu đề cho hàng 9
        };
        // Hàm đóng dấu thuộc tính (Metadata) bằng chữ không dấu
        public static void DongDauMetadata(XLWorkbook workbook)
        {
            if (workbook == null) return;
            try
            {
                string tenUser = string.IsNullOrWhiteSpace(Module_TaiKhoan.TenTaiKhoan_RAM)
                                 ? "He thong"
                                 : Module_TaiKhoan.TenTaiKhoan_RAM;
                // 1. Nhóm thông tin mô tả (Description)
                workbook.Properties.Title = "Bao cao du lieu thi dua";
                workbook.Properties.Subject = "Phan mem Thi dua 2026";
                workbook.Properties.Keywords = "thi dua, bao cao, ba nhat, phong trao";
                workbook.Properties.Category = "Ho tro Cong tac thi dua";
                workbook.Properties.Comments = "Ban quyen thuoc TrungKien-0975287973";
                // 2. Nhóm nguồn gốc (Origin)
                workbook.Properties.Author = Module_PhienBan.TenPhanMem;
                workbook.Properties.LastModifiedBy = tenUser;
                workbook.Properties.Company = "D2-E09";
                workbook.Properties.Manager = "@TrungKien";
                // 3. Nhóm nội dung (Content)
                workbook.Properties.Status = "Luu hanh noi bo";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Loi dong dau Metadata: " + ex.Message);
            }
        }
        public static void DongDauExcel(XLWorkbook workbook)
        {
            if (workbook == null) return;
            try
            {
                // GỌI HÀM ĐÓNG DẤU METADATA Ở ĐÚNG VỊ TRÍ NÀY
                DongDauMetadata(workbook);
                if (workbook.Worksheets.Contains(SheetName))
                {
                    workbook.Worksheet(SheetName).Delete();
                }
                var ws = workbook.Worksheets.Add(SheetName);
                ws.SetTabColor(XLColor.FromArgb(146, 208, 80));
                ws.Visibility = XLWorksheetVisibility.Hidden;
                ws.ShowGridLines = false;
                string token = DocTokenAnToan();
                string machineName = "Unknown";
                try { machineName = Environment.MachineName; } catch { }
                // Đóng dấu phiên bản bằng AES để chống can thiệp file Excel
                string phienBanHienTai = Module_TaiKhoan.LayPhienBanPhanMem() ?? "";
                bool laTanBinh = phienBanHienTai.LaCheDoTanBinh();
                string textPhienBan = laTanBinh ? $"Phần mềm dành cho {Module_TaiKhoan.TenTB_Hoa}" : "Phần mềm dành cho CBCS";
                string[] giaTri =
                {
                    "Phần mềm Thi đua 2026",
                    Module_PhienBan.SoftwareVersion ?? "",
                    Module_PhienBan.NgayThangNamHeThong ?? "",
                    Module_PhienBan.NguoiPhatTrienPhanMem ?? "",
                    machineName,
                    DateTime.Now.ToString(Module_HeThong.DinhDang_NgayGio_Gach),
                    string.IsNullOrWhiteSpace(Module_TaiKhoan.TenTaiKhoan_RAM) ? "System" : Module_TaiKhoan.TenTaiKhoan_RAM,
                    token,
                    Module_BaoMatAES.MaHoa(textPhienBan) // ⭐ Mã hóa ô B9
                };
                for (int i = 0; i < TieuDe.Length; i++)
                {
                    int row = i + 1;
                    ws.Cell(row, 1).Value = TieuDe[i];
                    ws.Cell(row, 2).Value = giaTri[i];
                }
                ws.Cell("B6").Style.NumberFormat.Format = "@";
                // Mở rộng vùng định dạng xuống dòng 9
                var usedRange = ws.Range("A1:B9");
                usedRange.Style.Font.FontName = "Calibri";
                usedRange.Style.Font.FontSize = 11;
                usedRange.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                usedRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                usedRange.Style.Alignment.WrapText = false;
                usedRange.Style.Fill.BackgroundColor = XLColor.FromArgb(220, 255, 220);
                var rangeA = ws.Range("A1:A9");
                rangeA.Style.Font.Bold = true;
                rangeA.Style.Fill.BackgroundColor = XLColor.FromArgb(146, 208, 80);
                var rangeB = ws.Range("B1:B9");
                rangeB.Style.Fill.BackgroundColor = XLColor.FromArgb(180, 198, 231);
                ws.Column(1).Width = 32;
                ws.Column(2).Width = 100;
                for (int i = 1; i <= 9; i++) ws.Row(i).Height = 22;
                ws.Cell("A1").SetActive();
            }
            catch { }
        }
        // Chỉ nhúng DẤU VÂN TAY Token vào Excel (đủ để đối chiếu nguồn gốc tệp), không nhúng chuỗi Token đã mã hóa
        // vì ai có phần mềm cũng giải mã được chuỗi đó ra Token gốc.
        private static string DocTokenAnToan()
        {
            try { return Module_TokenCSDL.LayDauVanTay(); }
            catch { return ""; }
        }
    }
}
