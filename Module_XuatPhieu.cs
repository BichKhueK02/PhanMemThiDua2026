// TÓM TẮT MODULE Module_XuatPhieu (tự sinh bằng công cụ quét Roslyn E:\25. TomTatModule, không sửa tay, chạy lại công cụ để cập nhật)
// Khai báo: Module_XuatPhieu (static class)
// Được dùng ở 2 tệp: 1 form, 1 module.
//    Các form gọi: Form1_6_HeThong_TrangChu
//    Các module gọi: Module_XuatBienBan
//
// 1. Lớp DauPhieu được dùng ở 1 tệp:
//    - Module_XuatBienBan, trong hàm: DocThongTinDau
//
// 2. Thuộc tính DauPhieu.BanHanh được dùng ở 1 tệp:
//    - Module_XuatBienBan, trong hàm: DocThongTinDau
//
// 3. Thuộc tính DauPhieu.ChuQuan được dùng ở 1 tệp:
//    - Module_XuatBienBan, trong hàm: DocThongTinDau
//
// 4. Thuộc tính DauPhieu.ChuQuanDong1 được dùng ở 1 tệp:
//    - Module_XuatBienBan, trong hàm: DocThongTinDau
//
// 5. Thuộc tính DauPhieu.DiaDiem được dùng ở 1 tệp:
//    - Module_XuatBienBan, trong hàm: DocThongTinDau
//
// 6. Thuộc tính DauPhieu.Nam được dùng ở 1 tệp:
//    - Module_XuatBienBan, trong hàm: DocThongTinDau
//
// 7. Thuộc tính DauPhieu.ThangNgay được dùng ở 1 tệp:
//    - Module_XuatBienBan, trong hàm: DocThongTinDau
//
// 8. Hàm DemTepExcel được gọi ở 1 tệp:
//    - Module_XuatBienBan, trong hàm: ChonTepLuu
//
// 9. Hàm DocDauPhieu được gọi ở 1 tệp:
//    - Module_XuatBienBan, trong hàm: DocThongTinDau
//
// 10. Hàm GiaiMaO được gọi ở 1 tệp:
//    - Module_XuatBienBan, trong hàm: DocCanBoLapDanhSach, DocThongTinDau, DocThuMucXuat
//
// 11. Lớp KetQua được dùng ở 1 tệp:
//    - Form1_6_HeThong_TrangChu, trong hàm: kryptonButton_XuatPhieu_Click
//
// 12. Thuộc tính KetQua.CacPhieu được dùng ở 1 tệp:
//    - Form1_6_HeThong_TrangChu, trong hàm: kryptonButton_XuatPhieu_Click
//
// 13. Thuộc tính KetQua.FilePath được dùng ở 1 tệp:
//    - Form1_6_HeThong_TrangChu, trong hàm: kryptonButton_XuatPhieu_Click
//
// 14. Thuộc tính KetQua.LuuY được dùng ở 1 tệp:
//    - Form1_6_HeThong_TrangChu, trong hàm: kryptonButton_XuatPhieu_Click
//
// 15. Hàm LayNamSinh được gọi ở 1 tệp:
//    - Module_XuatBienBan, trong hàm: DocCapPhatCSTD, DocGiayKhen
//
// 16. Hàm MoChiDoc được gọi ở 1 tệp:
//    - Module_XuatBienBan, trong hàm: DocCapPhatCSTD, DocGiayKhen, DocThongTinDau, DocThuMucXuat, Xuat
//
// 17. Hàm NapMau được gọi ở 1 tệp:
//    - Module_XuatBienBan, trong hàm: Xuat
//
// 18. Hàm ThayTrongO được gọi ở 1 tệp:
//    - Module_XuatBienBan, trong hàm: GhiNamTieuDe
//
// 19. Hàm Tho được gọi ở 1 tệp:
//    - Module_XuatBienBan, trong hàm: DocCapPhatCSTD, DocTheoSoHieu, DocThongTinDau
//
// 20. Biến ValueTuple.SoNguoi được dùng ở 1 tệp:
//    - Form1_6_HeThong_TrangChu, trong hàm: kryptonButton_XuatPhieu_Click
//
// 21. Biến ValueTuple.TenPhieu được dùng ở 1 tệp:
//    - Form1_6_HeThong_TrangChu, trong hàm: kryptonButton_XuatPhieu_Click
//
// 22. Hàm Xuat được gọi ở 1 tệp:
//    - Form1_6_HeThong_TrangChu, trong hàm: kryptonButton_XuatPhieu_Click
// HẾT TÓM TẮT MODULE Module_XuatPhieu
//TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026
// Xuất PHIẾU BIỂU QUYẾT (chỉ chế độ CBCS) từ 6 sheet mẫu trong csdlex.xlsx:
//  - Xét THÁNG: PHIEU_THANG_BCH (toàn bộ chỉ huy), nhân thành 4 / 3 / 2 phiếu bằng nhau trên 1 trang A4 để cắt
//               => "N. PHIẾU BIỂU QUYẾT THÁNG xx NĂM xxxx - HHmmss_ddMMyyyy.xlsx"
//  - Xét NĂM  : chỉ huy  Loại 1 -> PHIEU_NAM_TD_BCH, Loại 2 -> PHIEU_NAM_TT_BCH
//               CBCS     Loại 1 -> PHEU_NAM_TD_CBCS, Loại 2 -> PHIEU_NAM_TT_CBCS, Loại 3 -> PHIEU_NAM_HT_CBCS
//               => "N. PHIẾU BẦU NĂM xxxx - HHmmss_ddMMyyyy.xlsx"
//    (N = số tệp Excel đang có trong thư mục lưu + 1)
// Đơn vị chỉ huy lấy từ Module_ChiHuy (chọn ở Form6_2_CaiDat_DanhSachDonVi); "Số tháng loại 1" lấy từ TS_Loai1 của bảng thi đua (CSDL4).
// Bố cục tệp (4 #region): điều phối + dựng phiếu, kiểu dữ liệu, đọc + giải mã, ghi tệp xlsx.
using ClosedXML.Excel;
using Microsoft.Data.Sqlite;
using System.Collections.Concurrent;
using System.Globalization;
using System.IO.Compression;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
namespace PhanMemThiDua2026
{
    internal static class Module_XuatPhieu
    {
        #region 1. ĐIỀU PHỐI + DỰNG PHIẾU
        // ===================== TÊN SHEET TRONG TỆP MẪU (giữ đúng như tệp, kể cả "PHEU_NAM_TD_CBCS") =====================
        public const string SheetThangBCH = "PHIEU_THANG_BCH";
        public const string SheetNamTDBCH = "PHIEU_NAM_TD_BCH";
        public const string SheetNamTTBCH = "PHIEU_NAM_TT_BCH";
        public const string SheetNamTDCBCS = "PHEU_NAM_TD_CBCS";
        public const string SheetNamTTCBCS = "PHIEU_NAM_TT_CBCS";
        public const string SheetNamHTCBCS = "PHIEU_NAM_HT_CBCS";

        // Dòng đầu trang cần đủ cao cho 4 dòng quốc hiệu + ngày tháng (một số sheet mẫu để thấp hơn => che mất ngày tháng)
        private const double CaoDongDauTrang = 77.25;
        private const double CaoMotDongChu = 17;   // điểm in, chữ cỡ 13
        private const string KhoangTrongNgay = "          ";   // chừa chỗ ghi tay ngày

        // Khổ A4 và bố cục phiếu cắt (đơn vị: điểm in, 72 điểm = 1 inch)
        private const double CaoA4 = 841.89;
        private const double LeTrenPhieuCat = 18;     // cũng là khoảng trắng phía trên mỗi phiếu sau khi cắt
        private const double LeDuoiPhieuCat = 14;
        private const double LeNgangPhieuCat = 18;
        private const double DuPhong = 4;             // chênh lệch làm tròn giữa Excel và máy in

        // ===================== CHIA NGƯỜI VÀO PHIẾU (không đọc CSDL - kiểm thử được) =====================
        public static PhanChia ChiaPhieu(IEnumerable<MucPhanLoai> danhSach, Func<string, bool> laChiHuy, IEnumerable<string> donViHopLe, bool cheDoNam)
        {
            var kq = new PhanChia();
            var hopLe = new HashSet<string>(donViHopLe, Module_DonVi.SoSanhBang);
            void Them(string sheet, int chiSo)
            {
                if (!kq.TheoSheet.TryGetValue(sheet, out var ds)) kq.TheoSheet[sheet] = ds = new List<int>();
                ds.Add(chiSo);
            }
            foreach (var n in danhSach.OrderBy(x => x.Stt))   // OrderBy ổn định: trùng / thiếu STT giữ thứ tự danh sách
            {
                bool chiHuy = laChiHuy(n.DonVi);
                if (!cheDoNam)
                {
                    if (chiHuy) Them(SheetThangBCH, n.ChiSo);
                    continue;
                }
                string loai = (n.PhanLoai ?? "").Trim().Normalize(NormalizationForm.FormC);
                bool Là(string l) => loai.Equals(l, StringComparison.OrdinalIgnoreCase);
                string? sheet =
                    Là(Module_HeThong.Loai_1) ? (chiHuy ? SheetNamTDBCH : SheetNamTDCBCS) :
                    Là(Module_HeThong.Loai_2) ? (chiHuy ? SheetNamTTBCH : SheetNamTTCBCS) :
                    Là(Module_HeThong.Loai_3) ? (chiHuy ? null : SheetNamHTCBCS) : null;
                if (sheet == null) continue;
                if (!chiHuy && !hopLe.Contains(n.DonVi)) { kq.SoNgoaiDanhSachDonVi++; continue; }
                Them(sheet, n.ChiSo);
            }
            return kq;
        }

        /// <summary>"N. TÊN PHIẾU - giờPhútGiây_NgàyThángNăm.xlsx".</summary>
        public static string TenTepXuat(bool cheDoNam, string thang, string nam, int soThuTu, DateTime thoiDiem)
        {
            string xx = int.TryParse(thang, NumberStyles.Integer, CultureInfo.InvariantCulture, out int t) ? t.ToString("00", CultureInfo.InvariantCulture) : thang;
            string ten = cheDoNam ? $"PHIẾU BẦU NĂM {nam}" : $"PHIẾU BIỂU QUYẾT THÁNG {xx} NĂM {nam}";
            return $"{soThuTu}. {ten} - {thoiDiem.ToString("HHmmss_ddMMyyyy", CultureInfo.InvariantCulture)}.xlsx";
        }

        /// <summary>Số tệp Excel đang có ngay trong thư mục (bỏ tệp khóa "~$..." do Excel tạo khi đang mở và tệp tạm ẩn).</summary>
        public static int DemTepExcel(string thuMuc) =>
            !Directory.Exists(thuMuc) ? 0 : Directory.EnumerateFiles(thuMuc).Count(f =>
            {
                string ten = Path.GetFileName(f);
                return Path.GetExtension(ten).ToLowerInvariant() is ".xlsx" or ".xlsm" or ".xls"
                       && !ten.StartsWith("~$", StringComparison.Ordinal) && !ten.StartsWith('.');
            });

        /// <summary>"TIỂU ĐOÀN 2" -> "Tiểu đoàn 2"; giữ nguyên chữ viết tắt (CSCĐ, CAND...) và tên đã viết thường sẵn.</summary>
        public static string VietThuongTenDonVi(string ten)
        {
            ten = (ten ?? "").Trim();
            if (ten.Length == 0 || ten != ten.ToUpperInvariant()) return ten;
            var tu = ten.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < tu.Length; i++)
            {
                string khongDau = tu[i].Normalize(NormalizationForm.FormD);
                bool vietTat = tu[i] == "CAND" || khongDau.IndexOfAny(new[] { 'A', 'E', 'I', 'O', 'U', 'Y' }) < 0;
                if (vietTat) continue;
                string thuong = tu[i].ToLowerInvariant();
                tu[i] = i == 0 ? char.ToUpperInvariant(thuong[0]) + thuong.Substring(1) : thuong;
            }
            return string.Join(' ', tu);
        }

        // "05/03/1980" -> "1980" (phiếu chỉ ghi năm sinh); dạng khác giữ nguyên
        public static string LayNamSinh(string giaTri)
        {
            var m = Regex.Match((giaTri ?? "").Trim(), @"^\d{1,2}[/\-.]\d{1,2}[/\-.](\d{4})$");
            return m.Success ? m.Groups[1].Value : (giaTri ?? "").Trim();
        }

        /// <summary>Số phiếu bằng nhau xếp được trên 1 trang A4 (4, 3, 2); 1 = phiếu quá dài, in như danh sách thường.</summary>
        public static int ChonSoPhieuTrenTrang(double caoMotPhieu)
        {
            for (int k = 4; k >= 2; k--)
                if (caoMotPhieu <= CaoA4 / k - LeTrenPhieuCat - LeDuoiPhieuCat - DuPhong) return k;
            return 1;
        }

        // ===================== XUẤT =====================
        /// <summary>Đọc CSDL, dựng tệp phiếu và lưu vào <paramref name="thuMucLuu"/>. Lỗi / không có ai => ném ngoại lệ có thông báo.</summary>
        public static KetQua Xuat(string thuMucLuu, bool cheDoNam, string[] donViHopLe)
        {
            if (Module_TaiKhoan.LaPhienBanTanBinh()) throw new InvalidOperationException("Xuất phiếu chỉ dùng cho chế độ CBCS.");
            if (string.IsNullOrWhiteSpace(thuMucLuu)) throw new InvalidOperationException("Bạn chưa chọn thư mục lưu!");
            string fileMau = Module_DanduongGPS.DuongDanCSDL4ex;
            if (string.IsNullOrWhiteSpace(fileMau) || !File.Exists(fileMau)) throw new FileNotFoundException("Không tìm thấy file mẫu Excel!", fileMau);

            DauPhieu dau;
            DongTho[] ds;
            Module_ChiHuy.CauHinh chiHuy;
            using (var conn = MoChiDoc(Module_DanduongGPS.DuongDanCSDL2))
            {
                dau = DocDauPhieu(conn);
                ds = DocDanhSach(conn);
                chiHuy = Module_ChiHuy.DocCauHinh(conn);
            }
            if (ds.Length == 0) throw new InvalidOperationException("SDL không có dữ liệu để xuất!");
            if (dau.Nam.Length == 0) throw new InvalidOperationException("Chưa khai báo năm ở Trang chủ (nhập Ngày/Tháng/Năm rồi bấm Lưu thông tin).");

            // Bước 1: chỉ giải mã cột quyết định ai lên phiếu nào (xét tháng không cần Phân loại)
            string[] donVi = GiaiMaCot(ds, d => d.DonVi);
            string[] phanLoai = cheDoNam ? GiaiMaCot(ds, d => d.PhanLoai) : new string[ds.Length];
            var chia = ChiaPhieu(Enumerable.Range(0, ds.Length).Select(i => new MucPhanLoai(i, ds[i].Stt, donVi[i], phanLoai[i])),
                                 chiHuy.LaDonViChiHuy, donViHopLe, cheDoNam);
            if (chia.TheoSheet.Count == 0)
                throw new InvalidOperationException(cheDoNam
                    ? "Không có CBCS nào thuộc diện lên phiếu (Loại 1, Loại 2, Loại 3)."
                    : $"Đơn vị chỉ huy \"{chiHuy.TenDonVi}\" không có {Module_HeThong.Tu_dong_chi} nào trong danh sách.\nVào Cài đặt > Danh sách đơn vị để chọn đúng đơn vị.");

            var soThang = chia.TheoSheet.TryGetValue(SheetNamTDCBCS, out var dsTD)
                ? DocSoThangLoai1(ds, donVi, dsTD)
                : new Dictionary<int, int>();

            Directory.CreateDirectory(thuMucLuu);
            string fileDich = TenKhongTrung(thuMucLuu,
                TenTepXuat(cheDoNam, dau.ThangXet, dau.Nam, DemTepExcel(thuMucLuu) + 1, DateTime.Now));
            var kq = new KetQua { FilePath = fileDich };

            // Bước 2: dựng "khung" bằng ClosedXML; dữ liệu phiếu năm được đổ khi nén tệp
            using var luongMau = NapMau(fileMau);
            using var wb = new XLWorkbook(luongMau);
            string[] thuTu = cheDoNam
                ? new[] { SheetNamTDBCH, SheetNamTTBCH, SheetNamTDCBCS, SheetNamTTCBCS, SheetNamHTCBCS }
                : new[] { SheetThangBCH };
            var canDung = thuTu.Where(chia.TheoSheet.ContainsKey).ToList();
            var thieu = canDung.Where(s => !wb.Worksheets.Contains(s)).ToList();
            if (thieu.Count > 0) throw new InvalidOperationException("Tệp mẫu Excel thiếu sheet: " + string.Join(", ", thieu));
            foreach (var s in wb.Worksheets.Where(s => !canDung.Contains(s.Name)).ToList())
                wb.Worksheets.Delete(s.Name);

            var cacBang = new Dictionary<string, BangPhieu>(StringComparer.Ordinal);
            foreach (string ten in canDung)
            {
                var ws = wb.Worksheet(ten);
                var dong = TaoDongPhieu(ds, chia.TheoSheet[ten], soThang);
                if (ten == SheetThangBCH)
                {
                    GhiTieuDeThang(ws, dau);
                    GhiPhieuThang(ws, dong);
                }
                else
                {
                    GhiDauTrangNam(ws, dau);
                    var bang = ChuanBiBang(ws, dong);
                    DatTrangInDanhSach(ws, bang.DongTieuDe);
                    // ClosedXML làm mất chế độ xem Page Layout của mẫu khi lưu => đặt lại, mở ra ở đầu trang
                    ws.SheetView.View = XLSheetViewOptions.PageLayout;
                    ws.SheetView.TopLeftCellAddress = ws.Cell("A1").Address;
                    GachChanGhiChu(ws);
                    cacBang[ten] = bang;
                }
                kq.CacPhieu.Add((TenHienThi(ten), dong.Length));
            }

            if (chia.SoNgoaiDanhSachDonVi > 0)
                kq.LuuY.Add($"{chia.SoNgoaiDanhSachDonVi} {Module_HeThong.Tu_dong_chi} không lên phiếu vì đơn vị không có trong danh sách đơn vị đã khai báo.");
            if (dsTD != null)
            {
                int chuaCo = dsTD.Count(i => !soThang.ContainsKey(i));
                if (chuaCo > 0)
                    kq.LuuY.Add($"{chuaCo} {Module_HeThong.Tu_dong_chi} chưa có trong thống kê thi đua nên cột \"Số tháng loại 1\" để trống.");
            }

            var dauTien = wb.Worksheet(canDung[0]);
            foreach (var s in wb.Worksheets) { s.TabSelected = false; s.TabActive = false; }
            dauTien.TabSelected = true;
            dauTien.TabActive = true;
            Module_BanQuyen.DongDauExcel(wb);

            using var khung = new MemoryStream();
            wb.SaveAs(khung);
            if (Module_ExcelAnToan.XuatVaoRam != null)
            {
                // Công cụ kiểm thử giao diện đang tắt xuất ra đĩa: dựng trọn tệp trong RAM
                using var trongRam = new MemoryStream();
                HoanThienTep(khung, trongRam, fileMau, canDung, cacBang);
                if (Module_ExcelAnToan.ThuXuatVaoRam(fileDich, trongRam)) return kq;
            }
            // Ghi ra tệp tạm rồi mới đặt tên chính thức: không bao giờ để lại tệp dở dang
            string tam = Path.Combine(thuMucLuu, $".phieu.{Guid.NewGuid():N}.tmp.xlsx");
            try
            {
                HoanThienTep(khung, tam, fileMau, canDung, cacBang);
                File.Move(tam, fileDich);
            }
            finally
            {
                try { if (File.Exists(tam)) File.Delete(tam); }
                catch (IOException) { }
                catch (UnauthorizedAccessException) { }
            }
            return kq;
        }

        private static string TenHienThi(string sheet) => sheet switch
        {
            SheetThangBCH => "Phiếu tháng - Ban chỉ huy",
            SheetNamTDBCH => "Phiếu CSTĐ - Ban chỉ huy",
            SheetNamTTBCH => "Phiếu CSTT - Ban chỉ huy",
            SheetNamTDCBCS => "Phiếu CSTĐ - CBCS",
            SheetNamTTCBCS => "Phiếu CSTT - CBCS",
            SheetNamHTCBCS => "Phiếu HTNV - CBCS",
            _ => sheet
        };

        // Không bao giờ ghi đè phiếu đã có (người dùng có thể đã chỉnh sửa): thêm (2), (3)...
        private static string TenKhongTrung(string thuMuc, string tenTep)
        {
            string duongDan = Path.Combine(thuMuc, tenTep);
            for (int i = 2; File.Exists(duongDan); i++)
                duongDan = Path.Combine(thuMuc, $"{Path.GetFileNameWithoutExtension(tenTep)} ({i}){Path.GetExtension(tenTep)}");
            return duongDan;
        }

        // ===================== ĐẦU PHIẾU =====================
        private static void GhiTieuDeThang(IXLWorksheet ws, DauPhieu d) =>
            ThayTrongO(ws.Cell("A2"), @"tháng\s*\d+\s*/\s*\d{4}", $"tháng {d.ThangXet}/{d.Nam}");

        private static void GhiDauTrangNam(IXLWorksheet ws, DauPhieu d)
        {
            // A1: cơ quan chủ quản (chữ thường nét) + cơ quan ban hành (đậm)
            var a1 = ws.Cell("A1");
            a1.Value = "";
            var rt = a1.GetRichText();
            rt.ClearText();
            string chuQuan = string.Join("\n", new[] { d.ChuQuanDong1, d.ChuQuan }.Where(s => s.Length > 0));
            void Them(string chu, bool dam) =>
                rt.AddText(chu).SetFontName(Module_HeThong.Font_Times_New_Roman).SetFontSize(13).SetBold(dam)
                  .SetFontColor(XLColor.Black);   // có sheet mẫu để ô này chữ đỏ
            if (chuQuan.Length > 0) Them(chuQuan, false);
            if (d.BanHanh.Length > 0)
            {
                Them((chuQuan.Length > 0 ? "\n" : "") + d.BanHanh, true);
                // Gạch chân một phần tên cơ quan ban hành, cùng cách tính với ô A2 của tờ trình (sheet DE XUAT)
                var (batDau, doDai) = Module_XuatPhanLoai.ViTriGachChan(d.BanHanh.Length);
                GachChanDung(a1, a1.GetRichText().Text.Length - d.BanHanh.Length + batDau, doDai);
            }
            // C1: dòng "Địa điểm, ngày ... tháng ... năm ..."
            string diaDiem = d.DiaDiem.Length > 0 ? d.DiaDiem : "............";
            ThayTrongO(ws.Cell("C1"), @"[^\n]*ngày[^\n]*tháng[^\n]*năm[^\n]*",
                $"{diaDiem}, ngày{KhoangTrongNgay}tháng {(d.ThangNgay.Length > 0 ? d.ThangNgay : KhoangTrongNgay)} năm {d.Nam}");
            // A4: "BCH <cơ quan ban hành>" (chỉ phiếu chỉ huy có) + năm xét
            string banHanh = VietThuongTenDonVi(d.BanHanh);
            if (banHanh.Length > 0)
                ThayTrongO(ws.Cell("A4"), @"BCH [^\n]*?(?=\s+trong phong trào)", "BCH " + banHanh);
            ThayTrongO(ws.Cell("A4"), @"\b20\d{2}\b(?![^\n]*\bBCH\b)", d.Nam);

            using var doChu = new BoDoChu();
            double rong = ws.Column(1).Width + ws.Column(2).Width;   // ô gộp A1:B1
            int soDong = chuQuan.Split('\n').Where(s => s.Length > 0).Sum(s => doChu.SoDong(s, rong, 13, false))
                         + (d.BanHanh.Length > 0 ? doChu.SoDong(d.BanHanh, rong, 13, true) : 0);
            ws.Row(1).Height = Math.Max(ws.Row(1).Height, Math.Max(CaoDongDauTrang, soDong * CaoMotDongChu + 8));
        }

        // Trong dòng ghi chú cuối phiếu chỉ gạch chân đúng 2 chữ "Ghi chú"
        private static void GachChanGhiChu(IXLWorksheet ws)
        {
            const string chu = "Ghi chú";
            var o = ws.Column(1).CellsUsed().LastOrDefault(c => c.GetString().TrimStart().StartsWith(chu, StringComparison.OrdinalIgnoreCase));
            if (o != null) GachChanDung(o, o.GetString().IndexOf(chu, StringComparison.OrdinalIgnoreCase), chu.Length);
        }

        /// <summary>Gạch chân (Ctrl + U) đúng đoạn ký tự chỉ định, phần còn lại bỏ gạch; giữ nguyên các định dạng khác.</summary>
        private static void GachChanDung(IXLCell o, int batDau, int doDai)
        {
            var doan = o.GetRichText().Select(r => (Chu: r.Text, r.Bold, r.Italic, r.FontSize, r.FontName, r.FontColor)).ToList();
            o.Style.Font.Underline = XLFontUnderlineValues.None;   // mẫu gạch chân cả ô: đoạn không ghi định dạng sẽ bị gạch theo
            var rt = o.GetRichText();
            rt.ClearText();
            int dauDoan = 0, ketThuc = batDau + doDai;
            foreach (var d in doan)
            {
                // Cắt đoạn tại 2 mép của phần cần gạch
                int n = d.Chu.Length;
                int a = Math.Clamp(batDau - dauDoan, 0, n), b = Math.Clamp(ketThuc - dauDoan, 0, n);
                foreach (var (tu, den, gach) in new[] { (0, a, false), (a, b, true), (b, n, false) })
                {
                    if (den <= tu) continue;
                    var r = rt.AddText(d.Chu.Substring(tu, den - tu));
                    r.Bold = d.Bold; r.Italic = d.Italic; r.FontSize = d.FontSize; r.FontName = d.FontName; r.FontColor = d.FontColor;
                    r.Underline = gach ? XLFontUnderlineValues.Single : XLFontUnderlineValues.None;
                }
                dauDoan += n;
            }
        }

        /// <summary>Thay đoạn khớp mẫu trong ô, GIỮ định dạng từng đoạn chữ (kể cả khi đoạn khớp bị tách làm nhiều đoạn định dạng).</summary>
        internal static void ThayTrongO(IXLCell o, string mau, string moi)
        {
            var rx = new Regex(mau, RegexOptions.IgnoreCase);
            if (!o.HasRichText)
            {
                string cu = o.GetString();
                if (rx.IsMatch(cu)) o.Value = rx.Replace(cu, _ => moi);
                return;
            }
            var rt = o.GetRichText();
            var doan = rt.Select(r => (Chu: r.Text, r.Bold, r.Italic, r.Underline, r.FontSize, r.FontName, r.FontColor)).ToList();
            string toanBo = string.Concat(doan.Select(x => x.Chu));
            var khop = rx.Matches(toanBo);
            if (khop.Count == 0) return;
            var chu = doan.Select(x => new StringBuilder()).ToArray();
            int viTri = 0, k = 0;
            for (int i = 0; i < doan.Count; i++)
            {
                foreach (char c in doan[i].Chu)
                {
                    while (k < khop.Count && viTri >= khop[k].Index + khop[k].Length) k++;
                    if (k < khop.Count && viTri >= khop[k].Index)
                    {
                        if (viTri == khop[k].Index) chu[i].Append(moi);   // chữ mới nhận định dạng của ký tự đầu đoạn khớp
                    }
                    else chu[i].Append(c);
                    viTri++;
                }
            }
            rt.ClearText();
            for (int i = 0; i < doan.Count; i++)
            {
                if (chu[i].Length == 0) continue;
                var d = doan[i];
                var r = rt.AddText(chu[i].ToString());
                r.Bold = d.Bold; r.Italic = d.Italic; r.Underline = d.Underline;
                r.FontSize = d.FontSize; r.FontName = d.FontName; r.FontColor = d.FontColor;
            }
        }

        // ===================== BẢNG DANH SÁCH =====================
        /// <summary>
        /// Chuẩn bị bảng trên sheet mẫu: bỏ các dòng ví dụ thừa, chỉ giữ 1 DÒNG MẪU (trống, đã định dạng) để nhân theo dữ liệu.
        /// Cột nhận biết theo chữ ở dòng tiêu đề bảng.
        /// </summary>
        internal static BangPhieu ChuanBiBang(IXLWorksheet ws, IReadOnlyList<DongPhieu> dong, bool tenMotDong = false)
        {
            var oTieuDe = ws.Column(1).CellsUsed().FirstOrDefault(c => c.GetString().Trim() is "TT" or "STT")
                ?? throw new InvalidOperationException($"Sheet '{ws.Name}' trong tệp mẫu không có dòng tiêu đề bảng (ô \"TT\"/\"STT\" ở cột A).");
            int dongTieuDe = oTieuDe.Address.RowNumber, dongMau = dongTieuDe + 1;
            // Vùng dòng ví dụ: liên tiếp từ sau tiêu đề đến dòng trống hoặc dòng "Ghi chú"
            int cuoi = dongTieuDe;
            while (true)
            {
                string a = ws.Cell(cuoi + 1, 1).GetString().Trim();
                if (a.Length == 0 || a.StartsWith("Ghi chú", StringComparison.OrdinalIgnoreCase)) break;
                cuoi++;
            }
            if (cuoi < dongMau) throw new InvalidOperationException($"Sheet '{ws.Name}' trong tệp mẫu phải có ít nhất 1 dòng ví dụ ngay dưới tiêu đề bảng.");
            ws.AutoFilter.Clear();
            double cao = ws.Row(dongMau).Height;
            if (cuoi > dongMau) ws.Rows(dongMau + 1, cuoi).Delete();

            int soCot = 1;
            while (!ws.Cell(dongTieuDe, soCot + 1).IsEmpty()) soCot++;
            var cot = new CotPhieu[soCot];
            for (int c = 1; c <= soCot; c++)
            {
                string tieuDe = ws.Cell(dongTieuDe, c).GetString().Replace('\n', ' ').ToLowerInvariant();
                var loai = c == 1 ? LoaiCot.SoThuTu
                    : tieuDe.Contains("họ và tên") ? LoaiCot.HoTen
                    : tieuDe.Contains("số tháng") ? LoaiCot.SoThang
                    : tieuDe.Contains("sinh") ? LoaiCot.NamSinh
                    : tieuDe.Contains("chức vụ") ? LoaiCot.ChucVu
                    : LoaiCot.BieuQuyet;
                var o = ws.Cell(dongMau, c);
                o.Clear(XLClearOptions.Contents);
                if (loai is LoaiCot.SoThuTu or LoaiCot.NamSinh or LoaiCot.SoThang)
                    o.Style.NumberFormat.NumberFormatId = 0;   // mẫu có ô để định dạng ngày => năm sinh hiện sai
                // Chữ dài: xuống dòng (chiều cao dòng tính theo nội dung); riêng họ tên trên phiếu cắt thì thu nhỏ cho vừa 1 dòng
                bool xuongDong = loai == LoaiCot.ChucVu || (loai == LoaiCot.HoTen && !tenMotDong);
                if (loai is LoaiCot.HoTen or LoaiCot.ChucVu)
                {
                    o.Style.Alignment.ShrinkToFit = !xuongDong;
                    o.Style.Alignment.WrapText = xuongDong;
                }
                cot[c - 1] = new CotPhieu(loai, ws.Column(c).Width, o.Style.Font.FontSize, xuongDong);
            }
            var vien = ws.Range(dongTieuDe, 1, dongMau, soCot).Style;
            vien.Border.OutsideBorder = XLBorderStyleValues.Thin;
            vien.Border.InsideBorder = XLBorderStyleValues.Thin;
            return new BangPhieu(dongTieuDe, dongMau, cao, cot, dong);
        }

        // In danh sách dài: lặp lại tiêu đề bảng ở mọi trang, ép vừa 1 trang giấy A4 theo chiều ngang
        private static void DatTrangInDanhSach(IXLWorksheet ws, int dongTieuDe)
        {
            ws.PageSetup.PaperSize = XLPaperSize.A4Paper;
            ws.PageSetup.SetRowsToRepeatAtTop(dongTieuDe, dongTieuDe);
            ws.PageSetup.FitToPages(1, 0);
            double le = Math.Max(0.25, Math.Max(ws.PageSetup.Margins.Left, ws.PageSetup.Margins.Right));
            ws.PageSetup.Margins.Left = ws.PageSetup.Margins.Right = le;   // mẫu để lề phải 0 => máy in cắt mất viền bảng
        }

        // ===================== PHIẾU THÁNG: NHÂN BẢN ĐỂ CẮT =====================
        /// <summary>Điền phiếu tháng (ít người, ghi bằng ClosedXML) rồi nhân thành nhiều phiếu bằng nhau trên trang A4.</summary>
        internal static void GhiPhieuThang(IXLWorksheet ws, IReadOnlyList<DongPhieu> dong)
        {
            var bang = ChuanBiBang(ws, dong, tenMotDong: true);
            int n = dong.Count, soCot = bang.Cot.Length;
            if (n > 1) ws.Row(bang.DongMau).InsertRowsBelow(n - 1);
            using (var doChu = new BoDoChu())
            {
                for (int c = 1; c <= soCot; c++)
                {
                    ws.Range(bang.DongMau, c, bang.DongMau + n - 1, c).Style = ws.Cell(bang.DongMau, c).Style;
                    for (int i = 0; i < n; i++)
                        ws.Cell(bang.DongMau + i, c).Value = GiaTriO(bang.Cot[c - 1].Loai, dong[i], i) switch
                        {
                            int so => so,
                            string chu => chu,
                            _ => Blank.Value
                        };
                }
                var vien = ws.Range(bang.DongTieuDe, 1, bang.DongMau + n - 1, soCot).Style;
                vien.Border.OutsideBorder = XLBorderStyleValues.Thin;
                vien.Border.InsideBorder = XLBorderStyleValues.Thin;
                for (int i = 0; i < n; i++) ws.Row(bang.DongMau + i).Height = ChieuCaoDong(doChu, bang, dong[i]);
            }
            GachChanGhiChu(ws);
            NhanBanDeCat(ws, bang.DongTieuDe, soCot);
        }

        /// <summary>
        /// Xếp 4 / 3 / 2 bản của phiếu lên 1 trang A4: mỗi bản chiếm đúng 1 phần bằng nhau của tờ giấy, giữa 2 bản là đường
        /// đứt nét để cắt. Phiếu quá dài thì in một bản như danh sách thường.
        /// Vùng in cao đúng bằng phần in được của trang và đặt "vừa 1 trang": Excel / máy in thường dựng dòng cao hơn
        /// khai báo vài phần trăm, tự co lại thì đường cắt vẫn nằm đúng 1/4, 1/3, 1/2 tờ giấy.
        /// </summary>
        private static void NhanBanDeCat(IXLWorksheet ws, int dongTieuDe, int soCot)
        {
            int cuoi = ws.LastRowUsed()!.RowNumber();   // dòng "Ghi chú"
            var cao = Enumerable.Range(1, cuoi).Select(r => ws.Row(r).Height).ToArray();
            double caoPhieu = cao.Sum();
            int soBan = ChonSoPhieuTrenTrang(caoPhieu);
            if (soBan < 2) { DatTrangInDanhSach(ws, dongTieuDe); return; }

            var phieu = ws.Range(1, 1, cuoi, soCot);
            ws.Range(cuoi, 1, cuoi, soCot).Style.Border.BottomBorder = XLBorderStyleValues.None;   // chỉ còn đường cắt
            double motPhan = CaoA4 / soBan, dinh = 0;   // toạ độ tính từ lề trên
            for (int i = 0; i < soBan; i++)
            {
                int dau = 1 + i * (cuoi + 2);
                if (i > 0) phieu.CopyTo(ws.Cell(dau, 1));
                for (int r = 0; r < cuoi; r++) ws.Row(dau + r).Height = cao[r];
                if (i == soBan - 1)
                {
                    // Bản cuối: chừa trắng đến hết trang để nó cũng cao bằng các bản trên
                    ws.Row(dau + cuoi).Height = LamTronDiemAnh(CaoA4 - LeTrenPhieuCat - LeDuoiPhieuCat) - dinh - caoPhieu;
                    break;
                }
                // Đường cắt nằm đúng mép phần giấy: (i+1)/soBan chiều cao trang
                double mepCat = LamTronDiemAnh((i + 1) * motPhan - LeTrenPhieuCat);
                ws.Row(dau + cuoi).Height = mepCat - dinh - caoPhieu;
                ws.Range(dau + cuoi, 1, dau + cuoi, soCot).Style.Border.BottomBorder = XLBorderStyleValues.Dashed;
                ws.Row(dau + cuoi + 1).Height = LeTrenPhieuCat;
                dinh = mepCat + LeTrenPhieuCat;
            }
            int dongCuoi = soBan * (cuoi + 2) - 1;

            var trang = ws.PageSetup;
            trang.PaperSize = XLPaperSize.A4Paper;
            trang.PageOrientation = XLPageOrientation.Portrait;
            trang.Margins.Top = LeTrenPhieuCat / 72;
            trang.Margins.Bottom = LeDuoiPhieuCat / 72;
            trang.Margins.Left = trang.Margins.Right = LeNgangPhieuCat / 72;
            trang.Margins.Header = trang.Margins.Footer = 0;
            trang.CenterHorizontally = true;
            trang.PrintAreas.Clear();
            trang.PrintAreas.Add(1, 1, dongCuoi, soCot);
            trang.FitToPages(1, 1);
        }

        // Excel làm tròn chiều cao dòng theo điểm ảnh (0,75 điểm): làm tròn trước để sai số không cộng dồn
        private static double LamTronDiemAnh(double diem) => Math.Floor(diem / 0.75) * 0.75;

        // ===================== ĐO CHỮ =====================
        private static double ChieuCaoDong(BoDoChu doChu, BangPhieu bang, DongPhieu d)
        {
            double cao = bang.CaoDong;
            foreach (var c in bang.Cot)
            {
                if (!c.XuongDong) continue;
                int dong = doChu.SoDong(c.Loai == LoaiCot.HoTen ? d.HoVaTen : d.ChucVu, c.RongCot, c.CoChu, false);
                if (dong > 1) cao = Math.Max(cao, Math.Ceiling((dong * c.CoChu * 1.25 + 3) / 0.75) * 0.75);
            }
            return cao;
        }

        /// <summary>Số dòng một đoạn chữ Times New Roman chiếm trong ô rộng <c>rongCot</c> (đơn vị cột Excel).</summary>
        private sealed class BoDoChu : IDisposable
        {
            private Bitmap? _anh;
            private Graphics? _g;
            private readonly Dictionary<(double, bool), System.Drawing.Font> _phong = new();
            private readonly Dictionary<(string, double, double, bool), int> _daDo = new();

            public int SoDong(string chu, double rongCot, double coChu, bool dam)
            {
                if (string.IsNullOrEmpty(chu)) return 1;
                double rong = rongCot * 7;                         // điểm ảnh ở 96 DPI
                double coAnh = coChu * 96 / 72;
                if (chu.Length * coAnh * 0.62 <= rong) return 1;   // chắc chắn đủ chỗ: khỏi đo
                if (_daDo.TryGetValue((chu, rongCot, coChu, dam), out int kq)) return kq;
                _anh ??= new Bitmap(1, 1);
                _g ??= Graphics.FromImage(_anh);
                if (!_phong.TryGetValue((coChu, dam), out var phong))
                    _phong[(coChu, dam)] = phong = new System.Drawing.Font(Module_HeThong.Font_Times_New_Roman, (float)coAnh,
                        dam ? System.Drawing.FontStyle.Bold : System.Drawing.FontStyle.Regular, GraphicsUnit.Pixel);
                float dai = _g.MeasureString(chu, phong, int.MaxValue, StringFormat.GenericTypographic).Width;
                return _daDo[(chu, rongCot, coChu, dam)] = Math.Max(1, (int)Math.Ceiling(dai / rong));
            }

            public void Dispose()
            {
                foreach (var f in _phong.Values) f.Dispose();
                _g?.Dispose();
                _anh?.Dispose();
            }
        }
        #endregion

        #region 2. KIỂU DỮ LIỆU (DTO)
        // Các lớp DTO của chức năng Xuất phiếu: mỗi bước chỉ mang đúng dữ liệu bước đó cần.
        /// <summary>Một dòng danh sách đọc từ CSDL, CÒN MÃ HÓA: chỉ giải mã cột nào, người nào thật sự cần.</summary>
        private readonly record struct DongTho(int Stt, string HoVaTen, string SoHieu, string NamSinh, string ChucVu, string DonVi, string PhanLoai);

        /// <summary>Thông tin đủ để quyết định một người lên phiếu nào. <paramref name="ChiSo"/> là vị trí trong danh sách.</summary>
        public readonly record struct MucPhanLoai(int ChiSo, int Stt, string DonVi, string PhanLoai);

        /// <summary>Một dòng in trên phiếu (bản rõ).</summary>
        public sealed record DongPhieu(string HoVaTen, string NamSinh, string ChucVu, int? SoThangLoai1);

        /// <summary>Thông tin đầu phiếu (bản rõ).</summary>
        public sealed record DauPhieu(string ChuQuanDong1, string ChuQuan, string BanHanh, string DiaDiem, string ThangNgay, string ThangXet, string Nam);

        public sealed class PhanChia
        {
            /// <summary>Tên sheet -> vị trí (trong danh sách) của những người lên phiếu, đã xếp theo STT. Chỉ chứa sheet có người.</summary>
            public Dictionary<string, List<int>> TheoSheet { get; } = new(StringComparer.Ordinal);
            /// <summary>CBCS thuộc diện lên phiếu nhưng đơn vị không có trong danh sách khai báo.</summary>
            public int SoNgoaiDanhSachDonVi { get; set; }
        }

        public sealed class KetQua
        {
            public string FilePath { get; init; } = "";
            /// <summary>(tên phiếu, số người) theo thứ tự sheet trong tệp.</summary>
            public List<(string TenPhieu, int SoNguoi)> CacPhieu { get; } = new();
            public List<string> LuuY { get; } = new();
        }

        /// <summary>Nội dung của một cột trên bảng phiếu (nhận biết theo chữ ở dòng tiêu đề của mẫu).</summary>
        internal enum LoaiCot { SoThuTu, HoTen, NamSinh, ChucVu, SoThang, BieuQuyet }

        /// <summary>Một cột của bảng: nội dung, bề rộng, cỡ chữ và chữ dài có xuống dòng không (để tính chiều cao dòng).</summary>
        internal readonly record struct CotPhieu(LoaiCot Loai, double RongCot, double CoChu, bool XuongDong);

        /// <summary>Bảng trên một sheet: dòng mẫu đã định dạng sẵn, các cột và dữ liệu cần đổ vào.</summary>
        internal sealed record BangPhieu(int DongTieuDe, int DongMau, double CaoDong, CotPhieu[] Cot, IReadOnlyList<DongPhieu> Dong);
        #endregion

        #region 3. ĐỌC DỮ LIỆU
        // Đọc dữ liệu cho chức năng Xuất phiếu: SQLite đọc tuần tự, giải mã SONG SONG và chỉ những ô cần dùng.
        private static ParallelOptions SongSong => new() { MaxDegreeOfParallelism = Math.Max(1, Environment.ProcessorCount - 1) };

        internal static SqliteConnection MoChiDoc(string duongDan)
        {
            if (string.IsNullOrWhiteSpace(duongDan) || !File.Exists(duongDan))
                throw new FileNotFoundException("Không tìm thấy cơ sở dữ liệu của phần mềm.", duongDan);
            var conn = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(duongDan, chiDoc: true));
            try { conn.Open(); return conn; }
            catch { conn.Dispose(); throw; }
        }

        internal static string Tho(SqliteDataReader rd, int i) =>
            rd.IsDBNull(i) ? "" : Convert.ToString(rd.GetValue(i), CultureInfo.InvariantCulture) ?? "";

        // Không lưu vào bộ đệm giải mã (mỗi ô chỉ đọc 1 lần, tránh đẩy dữ liệu lưới ra khỏi bộ đệm).
        // Dữ liệu cũ chưa mã hóa giữ nguyên; giải mã lỗi thì để trống, không in bản mã lên phiếu.
        internal static string GiaiMaO(string tho)
        {
            if (string.IsNullOrWhiteSpace(tho)) return "";
            string kq = Module_BaoMatAES.GiaiMaKhongLuuDem(tho);
            if (kq.Length > 0) return kq.Trim();
            return Module_BaoMatAES.LaChuoiMa(tho) ? "" : tho.Trim();
        }

        private static string[] GiaiMaCot(DongTho[] ds, Func<DongTho, string> cot)
        {
            var kq = new string[ds.Length];
            Parallel.For(0, ds.Length, SongSong, i => kq[i] = GiaiMaO(cot(ds[i])));
            return kq;
        }

        internal static DauPhieu DocDauPhieu(SqliteConnection conn)
        {
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT textBox1_TenTrungDoanDong1, TenTrungDoan, TenTieuDoan, DiaDiem, Thang, Nam FROM ThongTin WHERE ID = 1";
            using var rd = cmd.ExecuteReader();
            if (!rd.Read()) throw new InvalidOperationException("Chưa khai báo thông tin đơn vị.");
            string O(int i) => GiaiMaO(Tho(rd, i));
            string thang = O(4);
            if (int.TryParse(thang, NumberStyles.Integer, CultureInfo.InvariantCulture, out int t) && t < 3)
                thang = t.ToString("00", CultureInfo.InvariantCulture);   // tháng 1, 2 ghi 01, 02
            return new DauPhieu(O(0), O(1), O(2), O(3), thang, Module_XuatPhanLoai.LayThangHeThong(), O(5));
        }

        // Giữ thứ tự ID để ghép với bảng thi đua cho đúng người khi trùng Số hiệu
        private static DongTho[] DocDanhSach(SqliteConnection conn)
        {
            using var cmd = conn.CreateCommand();
            cmd.CommandText = $"SELECT STT, HoVaTen, SoHieu, NamSinh, ChucVu, DonVi, PhanLoai FROM [{Module_CheDoDoiTuong.DanhSach(CheDoDoiTuong.CBCS)}] ORDER BY ID";
            using var rd = cmd.ExecuteReader();
            var ds = new List<DongTho>(1024);
            while (rd.Read())
            {
                int stt = int.TryParse(Tho(rd, 0), NumberStyles.Integer, CultureInfo.InvariantCulture, out int s) ? s : int.MaxValue;
                ds.Add(new DongTho(stt, Tho(rd, 1), Tho(rd, 2), Tho(rd, 3), Tho(rd, 4), Tho(rd, 5), Tho(rd, 6)));
            }
            return ds.ToArray();
        }

        /// <summary>
        /// TS_Loai1 của những người trong <paramref name="canLay"/> (vị trí trong danh sách), ghép một-một như Form3_2_ThiDua_CaNhan/Form2_6_PhanLoai_XuatSangThongKe.
        /// Chỉ giải mã thêm Họ tên của các dòng cùng khóa với người cần lấy; ai không có trong bảng thi đua thì không có trong kết quả.
        /// </summary>
        private static Dictionary<int, int> DocSoThangLoai1(DongTho[] ds, string[] donVi, IReadOnlyList<int> canLay)
        {
            var thiDua = new List<(string Ht, string Sh, string Dv, string SoThang)>(ds.Length);
            using (var conn = MoChiDoc(Module_DanduongGPS.DuongDanCSDL4))
            {
                using var cmd = conn.CreateCommand();
                cmd.CommandText = $"SELECT HoVaTen, SoHieu, DonVi, TS_Loai1 FROM [{Module_CheDoDoiTuong.ThiDuaThang(CheDoDoiTuong.CBCS)}] ORDER BY ID";
                using var rd = cmd.ExecuteReader();
                while (rd.Read()) thiDua.Add((Tho(rd, 0), Tho(rd, 1), Tho(rd, 2), Tho(rd, 3)));
            }

            // Khóa ghép: Số hiệu; chưa có Số hiệu thì Họ tên + Đơn vị (quy tắc Module_DongBoThiDua)
            var khoaDS = new string[ds.Length];
            Parallel.For(0, ds.Length, SongSong, i =>
            {
                string sh = GiaiMaO(ds[i].SoHieu);
                khoaDS[i] = Module_DongBoThiDua.TaoKey(sh.Length > 0 ? "" : GiaiMaO(ds[i].HoVaTen), sh, donVi[i]);
            });
            var canKhoa = new HashSet<string>(canLay.Select(i => khoaDS[i]), StringComparer.Ordinal);

            var nguonChiSo = Enumerable.Range(0, ds.Length).Where(i => canKhoa.Contains(khoaDS[i])).ToArray();
            var nguon = new Module_DongBoThiDua.Nguoi[nguonChiSo.Length];
            Parallel.For(0, nguon.Length, SongSong, j =>
            {
                int i = nguonChiSo[j];
                nguon[j] = new Module_DongBoThiDua.Nguoi(GiaiMaO(ds[i].HoVaTen), GiaiMaO(ds[i].SoHieu), donVi[i]);
            });

            var dichTam = new (Module_DongBoThiDua.Nguoi Nguoi, int SoThang)?[thiDua.Count];
            Parallel.For(0, thiDua.Count, SongSong, j =>
            {
                var (htTho, shTho, dvTho, soTho) = thiDua[j];
                string sh = GiaiMaO(shTho);
                string ht = sh.Length > 0 ? "" : GiaiMaO(htTho), dv = sh.Length > 0 ? "" : GiaiMaO(dvTho);
                if (!canKhoa.Contains(Module_DongBoThiDua.TaoKey(ht, sh, dv))) return;
                if (sh.Length > 0) ht = GiaiMaO(htTho);
                int so = int.TryParse(GiaiMaO(soTho), NumberStyles.Integer, CultureInfo.InvariantCulture, out int n) ? n : 0;
                dichTam[j] = (new Module_DongBoThiDua.Nguoi(ht, sh, dv), so);
            });
            var dich = dichTam.Where(x => x.HasValue).Select(x => x!.Value).ToList();   // vẫn theo thứ tự ID

            int[] ghep = Module_DongBoThiDua.GhepMotMot(nguon, dich.ConvertAll(x => x.Nguoi), out _);
            var can = new HashSet<int>(canLay);
            var kq = new Dictionary<int, int>(canLay.Count);
            for (int j = 0; j < ghep.Length; j++)
                if (ghep[j] >= 0 && can.Contains(nguonChiSo[j])) kq[nguonChiSo[j]] = dich[ghep[j]].SoThang;
            return kq;
        }

        /// <summary>Giải mã Họ tên / Năm sinh / Chức vụ của đúng những người lên phiếu (chức vụ trùng nhau dùng chung 1 chuỗi).</summary>
        private static DongPhieu[] TaoDongPhieu(DongTho[] ds, IReadOnlyList<int> chon, IReadOnlyDictionary<int, int> soThang)
        {
            var chucVu = new ConcurrentDictionary<string, string>(StringComparer.Ordinal);
            var kq = new DongPhieu[chon.Count];
            Parallel.For(0, chon.Count, SongSong, j =>
            {
                int i = chon[j];
                string cv = GiaiMaO(ds[i].ChucVu);
                kq[j] = new DongPhieu(GiaiMaO(ds[i].HoVaTen), LayNamSinh(GiaiMaO(ds[i].NamSinh)), chucVu.GetOrAdd(cv, cv),
                                      soThang.TryGetValue(i, out int so) ? so : null);
            });
            return kq;
        }
        #endregion

        #region 4. GHI TỆP XLSX
        // Ghi tệp phiếu: ClosedXML chỉ dựng "khung" (đầu phiếu + 1 dòng mẫu); hàng nghìn dòng dữ liệu được ghi THẲNG vào XML
        // của sheet khi nén tệp (streaming) nên không phải giữ hàng chục nghìn ô trong RAM.
        private const int CotCuoiGiuLai = 10;   // phiếu chỉ dùng vài cột đầu (A..H)
        private const string DanhDauDuLieu = "DONG_DU_LIEU";
        private const string LoaiHinhVe = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/drawing";
        private static readonly XNamespace NsBang = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";
        private static readonly XNamespace NsGoi = "http://schemas.openxmlformats.org/package/2006/relationships";
        private static readonly XNamespace NsQuanHe = "http://schemas.openxmlformats.org/officeDocument/2006/relationships";
        private static readonly XNamespace NsHinh = "http://schemas.openxmlformats.org/drawingml/2006/spreadsheetDrawing";

        // ===================== NẠP TỆP MẪU =====================
        /// <summary>
        /// Nạp tệp mẫu vào RAM (tệp đang mở trong Excel vẫn đọc được) và bỏ định dạng gán cho CẢ HÀNG / cột xa trước khi
        /// ClosedXML đọc: mẫu định dạng tới cột XFD nên mỗi dòng chèn thêm bị sinh 16.384 ô (tệp hàng trăm MB, xuất vài phút).
        /// </summary>
        internal static MemoryStream NapMau(string fileMau, int cotCuoiGiuLai = CotCuoiGiuLai)
        {
            var ms = new MemoryStream();
            using (var fs = new FileStream(fileMau, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                fs.CopyTo(ms);
            using (var zip = new ZipArchive(ms, ZipArchiveMode.Update, leaveOpen: true))
            {
                foreach (var muc in zip.Entries.Where(e => e.FullName.StartsWith("xl/worksheets/", StringComparison.Ordinal)
                                                           && e.FullName.EndsWith(".xml", StringComparison.Ordinal)).ToList())
                {
                    var xml = DocXml(muc);
                    if (!GonDinhDang(xml, cotCuoiGiuLai)) continue;
                    using var luong = muc.Open();
                    luong.SetLength(0);
                    xml.Save(luong, System.Xml.Linq.SaveOptions.DisableFormatting);
                }
            }
            ms.Position = 0;
            return ms;
        }

        private static bool GonDinhDang(XDocument xml, int cotCuoiGiuLai)
        {
            bool coSua = false;
            foreach (var cot in xml.Descendants(NsBang + "col").ToList())
            {
                if ((int?)cot.Attribute("min") > cotCuoiGiuLai) { cot.Remove(); coSua = true; }
                else if ((int?)cot.Attribute("max") > cotCuoiGiuLai) { cot.SetAttributeValue("max", cotCuoiGiuLai); coSua = true; }
            }
            foreach (var hang in xml.Descendants(NsBang + "row").Where(r => r.Attribute("s") != null || r.Attribute("customFormat") != null))
            {
                hang.SetAttributeValue("s", null);
                hang.SetAttributeValue("customFormat", null);
                coSua = true;
            }
            return coSua;
        }

        // ===================== TIỆN ÍCH GÓI XLSX =====================
        private static XDocument DocXml(ZipArchiveEntry muc)
        {
            using var luong = muc.Open();
            return XDocument.Load(luong, System.Xml.Linq.LoadOptions.PreserveWhitespace);
        }

        private static void ThemXml(ZipArchive zip, string ten, XDocument xml)
        {
            using var luong = zip.CreateEntry(ten, CompressionLevel.Fastest).Open();
            xml.Save(luong, System.Xml.Linq.SaveOptions.DisableFormatting);
        }

        private static string DuongDanRels(string phan)
        {
            int i = phan.LastIndexOf('/');
            return $"{phan[..i]}/_rels/{phan[(i + 1)..]}.rels";
        }

        // Target trong .rels: tuyệt đối ("/xl/...") hoặc tương đối so với thư mục của phần chứa nó
        private static string GiaiDuongDan(string phanGoc, string dich) =>
            new Uri(new Uri("http://goi/" + phanGoc), dich).AbsolutePath.TrimStart('/');

        private static Dictionary<string, string> PhanCuaCacSheet(ZipArchive zip)
        {
            const string wb = "xl/workbook.xml";
            var rels = DocXml(zip.GetEntry(DuongDanRels(wb))!).Root!.Elements(NsGoi + "Relationship")
                .ToDictionary(r => (string)r.Attribute("Id")!, r => GiaiDuongDan(wb, (string)r.Attribute("Target")!));
            return DocXml(zip.GetEntry(wb)!).Descendants(NsBang + "sheet")
                .ToDictionary(s => (string)s.Attribute("name")!, s => rels[(string)s.Attribute(NsQuanHe + "id")!], StringComparer.Ordinal);
        }

        /// <summary>
        /// Đường kẻ BÊN PHẢI (dưới tiêu ngữ) của một sheet mẫu, null nếu không có. Đường vẽ bên trái của mẫu bị bỏ:
        /// tên cơ quan ban hành gạch chân bằng định dạng chữ (Ctrl + U) nên luôn nằm đúng dưới chữ.
        /// </summary>
        private static XDocument? DocDuongKe(ZipArchive mau, string phan)
        {
            var rels = mau.GetEntry(DuongDanRels(phan));
            if (rels == null) return null;
            string? dich = (string?)DocXml(rels).Root!.Elements(NsGoi + "Relationship")
                .FirstOrDefault(r => (string?)r.Attribute("Type") == LoaiHinhVe)?.Attribute("Target");
            if (dich == null) return null;
            var hinh = DocXml(mau.GetEntry(GiaiDuongDan(phan, dich))!);
            // Chỉ giữ đường kẻ bắt đầu từ cột C trở đi (ảnh / biểu đồ còn cần tệp liên kết đi kèm)
            hinh.Root!.Elements().Where(a => a.Element(NsHinh + "cxnSp") == null
                                             || (int?)a.Element(NsHinh + "from")?.Element(NsHinh + "col") < 2).Remove();
            return hinh.Root.HasElements ? hinh : null;
        }

        // ===================== HOÀN THIỆN TỆP (một lượt: dòng dữ liệu + đường kẻ) =====================
        /// <summary>
        /// Chép gói "khung" sang <paramref name="tepRa"/>, trong đó: đổ dữ liệu của từng bảng trong <paramref name="cacBang"/>
        /// vào sheet tương ứng, và gắn lại đường kẻ dưới tiêu ngữ của tệp mẫu (ClosedXML bỏ mất hình vẽ).
        /// </summary>
        internal static void HoanThienTep(Stream khung, string tepRa, string fileMau, IReadOnlyList<string> cacSheet,
                                          IReadOnlyDictionary<string, BangPhieu> cacBang)
        {
            using var tep = new FileStream(tepRa, FileMode.CreateNew, FileAccess.Write, FileShare.None, 1 << 16);
            HoanThienTep(khung, tep, fileMau, cacSheet, cacBang);
            tep.Flush(true);
        }
        /// <summary>Như trên nhưng ghi vào luồng <paramref name="tep"/> (tệp hoặc MemoryStream; luồng không bị đóng).</summary>
        internal static void HoanThienTep(Stream khung, Stream tep, string fileMau, IReadOnlyList<string> cacSheet,
                                          IReadOnlyDictionary<string, BangPhieu> cacBang)
        {
            khung.Position = 0;
            using var vao = new ZipArchive(khung, ZipArchiveMode.Read, leaveOpen: true);
            var phanVao = PhanCuaCacSheet(vao);

            var hinhTheoPhan = new Dictionary<string, (string Ten, XDocument Xml)>(StringComparer.Ordinal);
            using (var luongMau = new FileStream(fileMau, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            using (var mau = new ZipArchive(luongMau, ZipArchiveMode.Read))
            {
                var phanMau = PhanCuaCacSheet(mau);
                foreach (string sheet in cacSheet)
                    if (DocDuongKe(mau, phanMau[sheet]) is XDocument hinh)
                        hinhTheoPhan[phanVao[sheet]] = ($"xl/drawings/drawing_phieu{hinhTheoPhan.Count + 1}.xml", hinh);
            }
            var bangTheoPhan = cacBang.ToDictionary(x => phanVao[x.Key], x => x.Value, StringComparer.Ordinal);
            var relsTheoTen = hinhTheoPhan.ToDictionary(x => DuongDanRels(x.Key), x => x.Value.Ten, StringComparer.Ordinal);

            const string ma = "rIdDuongGach";
            XElement QuanHeHinh(string tenHinh) => new(NsGoi + "Relationship",
                new XAttribute("Id", ma), new XAttribute("Type", LoaiHinhVe), new XAttribute("Target", "/" + tenHinh));

            using (var ra = new ZipArchive(tep, ZipArchiveMode.Create, leaveOpen: true))
            {
                foreach (var muc in vao.Entries)
                {
                    string ten = muc.FullName;
                    if (ten == "[Content_Types].xml" && hinhTheoPhan.Count > 0)
                    {
                        var kieu = DocXml(muc);
                        foreach (var h in hinhTheoPhan.Values)
                            kieu.Root!.Add(new XElement(kieu.Root.Name.Namespace + "Override", new XAttribute("PartName", "/" + h.Ten),
                                new XAttribute("ContentType", "application/vnd.openxmlformats-officedocument.drawing+xml")));
                        ThemXml(ra, ten, kieu);
                    }
                    else if (relsTheoTen.Remove(ten, out string? tenHinh))
                    {
                        var rels = DocXml(muc);
                        rels.Root!.Add(QuanHeHinh(tenHinh));
                        ThemXml(ra, ten, rels);
                    }
                    else if (hinhTheoPhan.ContainsKey(ten) || bangTheoPhan.ContainsKey(ten))
                    {
                        var xml = DocXml(muc);
                        if (hinhTheoPhan.ContainsKey(ten)) ThemTheHinhVe(xml, ma);
                        if (bangTheoPhan.TryGetValue(ten, out var bang))
                        {
                            using var luong = ra.CreateEntry(ten, CompressionLevel.Fastest).Open();
                            GhiSheetCoDuLieu(xml, luong, bang);
                        }
                        else ThemXml(ra, ten, xml);
                    }
                    else
                    {
                        using var nguon = muc.Open();
                        using var dich = ra.CreateEntry(ten, CompressionLevel.Fastest).Open();
                        nguon.CopyTo(dich);
                    }
                }
                foreach (var (tenRels, tenHinh) in relsTheoTen)   // sheet chưa có tệp quan hệ
                    ThemXml(ra, tenRels, new XDocument(new XElement(NsGoi + "Relationships", QuanHeHinh(tenHinh))));
                foreach (var h in hinhTheoPhan.Values) ThemXml(ra, h.Ten, h.Xml);
            }
            tep.Flush();
        }

        // Chuẩn OOXML quy định thứ tự phần tử trong sheet: <drawing> đứng trước các phần tử sau
        private static void ThemTheHinhVe(XDocument sheet, string ma)
        {
            if (sheet.Root!.Element(NsBang + "drawing") != null) return;
            string[] dungSau = { "legacyDrawing", "legacyDrawingHF", "drawingHF", "picture", "oleObjects", "controls", "webPublishItems", "tableParts", "extLst" };
            var phanTu = new XElement(NsBang + "drawing", new XAttribute(NsQuanHe + "id", ma));
            var truoc = sheet.Root.Elements().FirstOrDefault(e => e.Name.Namespace == NsBang && dungSau.Contains(e.Name.LocalName));
            if (truoc != null) truoc.AddBeforeSelf(phanTu); else sheet.Root.Add(phanTu);
        }

        // ===================== ĐỔ DỮ LIỆU THẲNG VÀO XML CỦA SHEET =====================
        private static void GhiSheetCoDuLieu(XDocument xml, Stream ra, BangPhieu bang)
        {
            var goc = xml.Root!;
            var duLieu = goc.Element(NsBang + "sheetData")!;
            var cacHang = duLieu.Elements(NsBang + "row").ToList();
            var hangMau = cacHang.FirstOrDefault(r => (int)r.Attribute("r")! == bang.DongMau)
                ?? throw new InvalidOperationException("Không tìm thấy dòng mẫu của bảng phiếu.");
            int them = bang.Dong.Count - 1;

            // Mọi thứ nằm dưới dòng mẫu (ghi chú, ô gộp, ngắt trang) dời xuống đúng số dòng thêm vào
            foreach (var hang in cacHang.Where(r => (int)r.Attribute("r")! > bang.DongMau))
            {
                int moi = (int)hang.Attribute("r")! + them;
                hang.SetAttributeValue("r", moi);
                foreach (var o in hang.Elements(NsBang + "c"))
                    o.SetAttributeValue("r", ChuCot((string)o.Attribute("r")!) + moi.ToString(CultureInfo.InvariantCulture));
            }
            foreach (var gop in goc.Descendants(NsBang + "mergeCell"))
                gop.SetAttributeValue("ref", DoiVung((string)gop.Attribute("ref")!, bang.DongMau, them));
            if (goc.Element(NsBang + "dimension") is XElement kichThuoc)
                kichThuoc.SetAttributeValue("ref", DoiVung((string)kichThuoc.Attribute("ref")!, bang.DongMau - 1, them));
            foreach (var ngat in goc.Elements(NsBang + "rowBreaks").Elements(NsBang + "brk"))
                if ((int?)ngat.Attribute("id") > bang.DongMau) ngat.SetAttributeValue("id", (int)ngat.Attribute("id")! + them);

            var kieuCot = hangMau.Elements(NsBang + "c")
                .Select(o => (Cot: SoCot(ChuCot((string)o.Attribute("r")!)), Kieu: (string?)o.Attribute("s")))
                .ToDictionary(x => x.Cot, x => x.Kieu);
            string tienTo = goc.GetPrefixOfNamespace(NsBang) is { Length: > 0 } p ? p + ":" : "";
            hangMau.ReplaceWith(new XComment(DanhDauDuLieu));
            string khung = xml.ToString(System.Xml.Linq.SaveOptions.DisableFormatting);
            int cat = khung.IndexOf($"<!--{DanhDauDuLieu}-->", StringComparison.Ordinal);

            using var w = new StreamWriter(ra, new UTF8Encoding(false), 1 << 16, leaveOpen: true);
            w.Write("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>");
            w.Write(khung.AsSpan(0, cat));
            int soCot = Math.Max(bang.Cot.Length, kieuCot.Count == 0 ? 0 : kieuCot.Keys.Max());
            var chuCot = Enumerable.Range(1, soCot).Select(TenCot).ToArray();
            using var doChu = new BoDoChu();
            for (int i = 0; i < bang.Dong.Count; i++)
            {
                var dong = bang.Dong[i];
                int r = bang.DongMau + i;
                string cao = ChieuCaoDong(doChu, bang, dong).ToString(CultureInfo.InvariantCulture);
                w.Write($"<{tienTo}row r=\"{r}\" ht=\"{cao}\" customHeight=\"1\">");
                for (int c = 1; c <= soCot; c++)
                {
                    bool coKieu = kieuCot.TryGetValue(c, out string? s);
                    if (c > bang.Cot.Length && !coKieu) continue;
                    w.Write($"<{tienTo}c r=\"{chuCot[c - 1]}{r}\"");
                    if (s != null) w.Write($" s=\"{s}\"");
                    object? giaTri = c <= bang.Cot.Length ? GiaTriO(bang.Cot[c - 1].Loai, dong, i) : null;
                    switch (giaTri)
                    {
                        case int so:
                            w.Write($"><{tienTo}v>{so.ToString(CultureInfo.InvariantCulture)}</{tienTo}v></{tienTo}c>");
                            break;
                        case string { Length: > 0 } chu:
                            w.Write($" t=\"inlineStr\"><{tienTo}is><{tienTo}t xml:space=\"preserve\">");
                            GhiChuXml(w, chu);
                            w.Write($"</{tienTo}t></{tienTo}is></{tienTo}c>");
                            break;
                        default:
                            w.Write("/>");
                            break;
                    }
                }
                w.Write($"</{tienTo}row>");
            }
            w.Write(khung.AsSpan(cat + DanhDauDuLieu.Length + 7));
        }

        /// <summary>Giá trị một ô: số (int), chữ (string) hoặc null = để trống.</summary>
        private static object? GiaTriO(LoaiCot loai, DongPhieu d, int viTri) => loai switch
        {
            LoaiCot.SoThuTu => viTri + 1,
            LoaiCot.HoTen => d.HoVaTen,
            LoaiCot.NamSinh => int.TryParse(d.NamSinh, NumberStyles.None, CultureInfo.InvariantCulture, out int n) ? n : d.NamSinh,
            LoaiCot.ChucVu => d.ChucVu,
            LoaiCot.SoThang => d.SoThangLoai1,
            _ => null
        };

        // Ký tự điều khiển không hợp lệ trong XML làm Excel báo tệp hỏng => bỏ
        private static void GhiChuXml(TextWriter w, string chu)
        {
            for (int i = 0; i < chu.Length; i++)
            {
                char c = chu[i];
                if (c == '&') w.Write("&amp;");
                else if (c == '<') w.Write("&lt;");
                else if (c == '>') w.Write("&gt;");
                else if (XmlConvert.IsXmlChar(c)) w.Write(c);
                else if (i + 1 < chu.Length && char.IsSurrogatePair(c, chu[i + 1])) { w.Write(c); w.Write(chu[++i]); }
            }
        }

        private static string ChuCot(string diaChi) => diaChi.TrimEnd('0', '1', '2', '3', '4', '5', '6', '7', '8', '9');
        private static int SoCot(string chu) => chu.Aggregate(0, (so, c) => so * 26 + (c - 'A' + 1));
        private static string TenCot(int so) => so <= 26 ? ((char)('A' + so - 1)).ToString() : TenCot((so - 1) / 26) + TenCot((so - 1) % 26 + 1);

        // "A12:F12" -> dời những đầu mút nằm dưới dòng mốc
        private static string DoiVung(string vung, int sauDong, int them) => string.Join(':', vung.Split(':').Select(o =>
        {
            string cot = ChuCot(o);
            int dong = int.Parse(o.AsSpan(cot.Length), NumberStyles.None, CultureInfo.InvariantCulture);
            return cot + (dong > sauDong ? dong + them : dong).ToString(CultureInfo.InvariantCulture);
        }));
        #endregion
    }
}
