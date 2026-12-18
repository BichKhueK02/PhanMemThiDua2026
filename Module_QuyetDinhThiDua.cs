// TÓM TẮT MODULE Module_QuyetDinhThiDua (tự sinh bằng công cụ quét Roslyn E:\25. TomTatModule, không sửa tay, chạy lại công cụ để cập nhật)
// Khai báo: QuyetDinhThiDua (record), Module_QuyetDinhThiDua (partial static class), KhungTheQD (class), KhungVienBoGoc (class), OHienThiBoGoc (class), Module_GiaoDienQuyetDinh (static class), ThanhXanhQD (class)
// Được dùng ở 2 tệp: 2 form.
//    Các form gọi: Form3_14_ThiDua_QuanLyQuyetDinh, Form3_15_ThiDua_NapQuyetDinh
//
// 1. Hàm ChuyenNam được gọi ở 1 tệp:
//    - Form3_14_ThiDua_QuanLyQuyetDinh, trong hàm: DoiNamQuyetDinh
//
// 2. Hàm DinhDangDungLuong được gọi ở 2 tệp:
//    - Form3_14_ThiDua_QuanLyQuyetDinh, trong hàm: ChuMoTa, DatTrangThaiXem, LamMoiAsync
//    - Form3_15_ThiDua_NapQuyetDinh, trong hàm: CapNhatTomTat, TaoMuc
//
// 3. Hàm DoanNam được gọi ở 1 tệp:
//    - Form3_15_ThiDua_NapQuyetDinh, trong hàm: TaoMuc
//
// 4. Hàm DoiNamCaThuMuc được gọi ở 1 tệp:
//    - Form3_14_ThiDua_QuanLyQuyetDinh, trong hàm: DoiNamCaThuMuc
//
// 5. Hàm DoiTen được gọi ở 1 tệp:
//    - Form3_14_ThiDua_QuanLyQuyetDinh, trong hàm: DoiTenQuyetDinh
//
// 6. Lớp KhungTheQD được dùng ở 2 tệp:
//    - Form3_14_ThiDua_QuanLyQuyetDinh, trong hàm: DungGiaoDien, TaoTheThongTin
//    - Form3_15_ThiDua_NapQuyetDinh, trong hàm: DungGiaoDien, DungTheTep
//
// 7. Lớp KhungVienBoGoc được dùng ở 2 tệp:
//    - Form3_14_ThiDua_QuanLyQuyetDinh, trong hàm: DungGiaoDien
//    - Form3_15_ThiDua_NapQuyetDinh, trong hàm: DungTheTep
//
// 8. Hàm KiemTraMoThuAsync được gọi ở 1 tệp:
//    - Form3_15_ThiDua_NapQuyetDinh, trong hàm: KiemTraMucAsync
//
// 9. Hàm KiemTraNhanhAsync được gọi ở 1 tệp:
//    - Form3_15_ThiDua_NapQuyetDinh, trong hàm: KiemTraMucAsync
//
// 10. Hàm LietKe được gọi ở 1 tệp:
//    - Form3_14_ThiDua_QuanLyQuyetDinh, trong hàm: LamMoiAsync
//
// 11. Hàm Module_GiaoDienQuyetDinh.GanCombo được gọi ở 2 tệp:
//    - Form3_14_ThiDua_QuanLyQuyetDinh, trong hàm: DungGiaoDien, HoiNam
//    - Form3_15_ThiDua_NapQuyetDinh, trong hàm: DungGiaoDien
//
// 12. Hàm NapAsync được gọi ở 1 tệp:
//    - Form3_15_ThiDua_NapQuyetDinh, trong hàm: NapAsync
//
// 13. Hàm NgayDep được gọi ở 1 tệp:
//    - Form3_14_ThiDua_QuanLyQuyetDinh, trong hàm: ChuMoTa, DatTrangThaiXem
//
// 14. Lớp QuyetDinhThiDua được dùng ở 2 tệp:
//    - Form3_14_ThiDua_QuanLyQuyetDinh, trong hàm: ChonNutAsync, ChonSauKhiDungAsync, ChuMoTa, DatTrangThaiXem, DoiNamQuyetDinh, DoiTenQuyetDinh,
//         và 9 hàm khác
//    - Form3_15_ThiDua_NapQuyetDinh, trong hàm: KiemTraMucAsync, NapAsync
//
// 15. Thuộc tính QuyetDinhThiDua.DungLuong được dùng ở 1 tệp:
//    - Form3_14_ThiDua_QuanLyQuyetDinh, trong hàm: ChuMoTa, DatTrangThaiXem, LamMoiAsync
//
// 16. Thuộc tính QuyetDinhThiDua.DuongDan được dùng ở 1 tệp:
//    - Form3_14_ThiDua_QuanLyQuyetDinh, trong hàm: ChonNutAsync, DoiNamQuyetDinh, DoiTenQuyetDinh, DungCay, LamMoiAsync, MoHopNap, và 2 hàm khác
//
// 17. Thuộc tính QuyetDinhThiDua.MaSo được dùng ở 1 tệp:
//    - Form3_14_ThiDua_QuanLyQuyetDinh, trong hàm: DatTrangThaiXem
//
// 18. Thuộc tính QuyetDinhThiDua.MayNap được dùng ở 1 tệp:
//    - Form3_14_ThiDua_QuanLyQuyetDinh, trong hàm: ChuMoTa, DatTrangThaiXem
//
// 19. Thuộc tính QuyetDinhThiDua.Nam được dùng ở 2 tệp:
//    - Form3_14_ThiDua_QuanLyQuyetDinh, trong hàm: DatTrangThaiXem, DoiNamCaThuMuc, DoiNamQuyetDinh, DungCay, LamMoiAsync, MoHopNap, và 3 hàm khác
//    - Form3_15_ThiDua_NapQuyetDinh, trong hàm: KiemTraMucAsync
//
// 20. Thuộc tính QuyetDinhThiDua.NgayNap được dùng ở 1 tệp:
//    - Form3_14_ThiDua_QuanLyQuyetDinh, trong hàm: ChuMoTa, DatTrangThaiXem, MoHopNap
//
// 21. Thuộc tính QuyetDinhThiDua.Stt được dùng ở 2 tệp:
//    - Form3_14_ThiDua_QuanLyQuyetDinh, trong hàm: MoHopNap, TenNut
//    - Form3_15_ThiDua_NapQuyetDinh, trong hàm: KiemTraMucAsync, NapAsync
//
// 22. Thuộc tính QuyetDinhThiDua.TaiKhoanNap được dùng ở 1 tệp:
//    - Form3_14_ThiDua_QuanLyQuyetDinh, trong hàm: ChuMoTa
//
// 23. Thuộc tính QuyetDinhThiDua.TenGoc được dùng ở 1 tệp:
//    - Form3_14_ThiDua_QuanLyQuyetDinh, trong hàm: ChonNutAsync, ChuMoTa, DoiTenQuyetDinh, TenNut
//
// 24. Thuộc tính QuyetDinhThiDua.TenHienThi được dùng ở 1 tệp:
//    - Form3_14_ThiDua_QuanLyQuyetDinh, trong hàm: ChonNutAsync, ChuMoTa, DoiTenQuyetDinh, TenNut
//
// 25. Lớp ThanhXanhQD được dùng ở 1 tệp:
//    - Form3_15_ThiDua_NapQuyetDinh, trong hàm: DungTheTep, _tienDo
//
// 26. Thuộc tính ThanhXanhQD.TyLe được dùng ở 1 tệp:
//    - Form3_15_ThiDua_NapQuyetDinh, trong hàm: NapAsync
//
// 27. Hàm TimTrungAsync được gọi ở 1 tệp:
//    - Form3_15_ThiDua_NapQuyetDinh, trong hàm: KiemTraMucAsync
//
// 28. Hàm TinhBamAsync được gọi ở 1 tệp:
//    - Form3_15_ThiDua_NapQuyetDinh, trong hàm: KiemTraMucAsync
//
// 29. Hàm Xoa được gọi ở 1 tệp:
//    - Form3_14_ThiDua_QuanLyQuyetDinh, trong hàm: XoaQuyetDinh
//
// 30. Hàm XoaCaNam được gọi ở 1 tệp:
//    - Form3_14_ThiDua_QuanLyQuyetDinh, trong hàm: XoaCaNam
//
// 31. Hàm XuatTatCaAsync được gọi ở 1 tệp:
//    - Form3_14_ThiDua_QuanLyQuyetDinh, trong hàm: XuatTatCaKho
// HẾT TÓM TẮT MODULE Module_QuyetDinhThiDua
using PdfiumViewer;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.ComponentModel;
using System.Drawing.Drawing2D;
namespace PhanMemThiDua2026
{
    //TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026
    // =====================================================================================================
    //  Quản lý quyết định thi đua các năm (tệp PDF).
    //    LuuTruThiDua_LichSu\QuanLyQuyetDinhThiDua\Nam_20xx\<STT>. QuyetDinh_ThiDua_<Nam>_<MaSo>_<NgayNap>.bak
    //    LuuTruThiDua_LichSu\QuanLyQuyetDinhThiDua\ChiMuc.json   (tên tệp gốc, máy nạp, tài khoản nạp... của từng quyết định)
    //  - Tên tệp lưu mang đủ Năm / STT / Mã số / Ngày nạp: mất ChiMuc.json vẫn dựng lại được cây thư mục.
    //  - Duyệt thư mục chỉ ở mức 1 và 2, không mở tệp nào: danh sách hiện ra tức thì kể cả khi có nhiều quyết định.
    //  - Thư mục con của LuuTruThiDua_LichSu không bị dọn rác (donRacThuMucBaoVe chỉ xét tệp ở mức trên cùng).
    // =====================================================================================================
    internal sealed record QuyetDinhThiDua(
        int Nam, int Stt, string MaSo, string NgayNap, string DuongDan,
        string TenGoc, string MayNap, string TaiKhoanNap, string GioNap, long DungLuong, string Bam = "")
    {
        /// <summary>Tên tệp lưu bỏ đuôi .bak, dùng làm chữ hiển thị trong cây.</summary>
        public string TenHienThi => Path.GetFileNameWithoutExtension(DuongDan);
    }
    internal static partial class Module_QuyetDinhThiDua
    {
        /// <summary>Tệp từ ngưỡng này trở lên bị từ chối.</summary>
        public const long DungLuongToiDa = 100L * 1024 * 1024;
        private const string TenThuMuc = "QuanLyQuyetDinhThiDua";
        private const string TienToNam = "Nam_";
        private const string TenChiMuc = "ChiMuc.json";
        private const string DuoiLuu = ".bak";
        private static readonly Lock _khoa = new();
        [GeneratedRegex(@"^Nam_\d{4}$", RegexOptions.CultureInvariant | RegexOptions.IgnoreCase)]
        private static partial Regex _mauThuMucNam { get; }
        [GeneratedRegex(@"^(?<stt>\d+)\. QuyetDinh_ThiDua_(?<nam>\d{4})_(?<ma>[A-Z0-9]{6})_(?<ngay>\d{8})\.bak$", RegexOptions.CultureInvariant)]
        private static partial Regex _mauTen { get; }
        private sealed class BanGhiChiMuc
        {
            public string Tep { get; set; } = "";        // tên tệp lưu (không kèm thư mục)
            public string TenGoc { get; set; } = "";
            public string MayNap { get; set; } = "";
            public string TaiKhoanNap { get; set; } = "";
            public string GioNap { get; set; } = "";
            public string Bam { get; set; } = "";        // SHA-256 nội dung: phát hiện nạp trùng tệp
        }
        public static string ThuMucGoc => Path.Combine(Module_DanduongGPS.ThuMucLichSuThiDua, TenThuMuc);
        private static string ThuMucNam(int nam) => Path.Combine(ThuMucGoc, TienToNam + nam.ToString("D4", CultureInfo.InvariantCulture));
        // ===================== ĐỌC DANH SÁCH =====================
        /// <summary>Liệt kê toàn bộ quyết định, năm mới trước, STT tăng dần. Chạy được ở luồng nền.</summary>
        public static List<QuyetDinhThiDua> LietKe()
        {
            var kq = new List<QuyetDinhThiDua>();
            try
            {
                string goc = ThuMucGoc;
                if (!Directory.Exists(goc)) return kq;
                Dictionary<string, BanGhiChiMuc> chiMuc = DocChiMuc();
                foreach (string thuMucNam in Directory.EnumerateDirectories(goc, TienToNam + "*"))
                {
                    // Chỉ nhận đúng dạng Nam_20xx (4 chữ số, năm hợp lệ); thư mục tên khác bị bỏ qua hoàn toàn
                    string tenNam = Path.GetFileName(thuMucNam);
                    if (!_mauThuMucNam.IsMatch(tenNam) || !Module_HeThong.LaNamHopLe(int.Parse(tenNam[TienToNam.Length..], CultureInfo.InvariantCulture))) continue;
                    int namThuMuc = int.Parse(tenNam[TienToNam.Length..], CultureInfo.InvariantCulture);
                    foreach (string tep in Directory.EnumerateFiles(thuMucNam, "*" + DuoiLuu))
                    {
                        string ten = Path.GetFileName(tep);
                        var m = _mauTen.Match(ten);
                        if (!m.Success) continue;
                        long dungLuong = 0;
                        try { dungLuong = new FileInfo(tep).Length; } catch { }
                        chiMuc.TryGetValue(ten, out BanGhiChiMuc? b);
                        kq.Add(new QuyetDinhThiDua(
                            namThuMuc,
                            int.Parse(m.Groups["stt"].Value, CultureInfo.InvariantCulture),
                            m.Groups["ma"].Value, m.Groups["ngay"].Value, tep,
                            b?.TenGoc ?? "", b?.MayNap ?? "", b?.TaiKhoanNap ?? "", b?.GioNap ?? "", dungLuong, b?.Bam ?? ""));
                    }
                }
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                System.Diagnostics.Debug.WriteLine("[Module_QuyetDinhThiDua.LietKe] " + ex.Message);
            }
            kq.Sort((a, b) => a.Nam != b.Nam ? b.Nam.CompareTo(a.Nam) : a.Stt.CompareTo(b.Stt));
            return kq;
        }
        /// <summary>
        /// Đọc chỉ mục. deGhi = true (đọc để sửa rồi GHI LẠI): không đọc được tệp (đang bị khóa, mạng chập chờn) thì ném lỗi
        /// thay vì trả bản rỗng, vì ghi bản rỗng sẽ xóa sạch tên gốc / máy nạp / mã băm của mọi quyết định cũ.
        /// Tệp hỏng nội dung: giữ lại một bản sao ".hong-..." rồi mới cho ghi đè.
        /// </summary>
        private static Dictionary<string, BanGhiChiMuc> DocChiMuc(bool deGhi = false)
        {
            var kq = new Dictionary<string, BanGhiChiMuc>(StringComparer.OrdinalIgnoreCase);
            string tep = Path.Combine(ThuMucGoc, TenChiMuc);
            try
            {
                if (!File.Exists(tep)) return kq;
                var ds = JsonSerializer.Deserialize<List<BanGhiChiMuc>>(File.ReadAllText(tep, Encoding.UTF8));
                if (ds != null) foreach (var b in ds) if (!string.IsNullOrEmpty(b.Tep)) kq[b.Tep] = b;
            }
            catch (JsonException ex)
            {
                System.Diagnostics.Debug.WriteLine("[Module_QuyetDinhThiDua.DocChiMuc] " + ex.Message);   // chỉ mục hỏng: vẫn dựng cây từ tên tệp
                if (deGhi) GiuBanChiMucHong(tep);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                System.Diagnostics.Debug.WriteLine("[Module_QuyetDinhThiDua.DocChiMuc] " + ex.Message);
                if (deGhi) throw;   // KHÔNG ghi đè chỉ mục bằng bản rỗng
            }
            return kq;
        }
        private static void GiuBanChiMucHong(string tep)
        {
            try { File.Copy(tep, tep + ".hong-" + DateTime.Now.ToString("yyyyMMdd_HHmmss", CultureInfo.InvariantCulture), overwrite: true); }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                System.Diagnostics.Debug.WriteLine("[Module_QuyetDinhThiDua.GiuBanChiMucHong] " + ex.Message);
            }
        }
        /// <summary>Ghi chỉ mục: ghi tệp tạm cùng thư mục rồi đổi tên, không để lại tệp dở dang khi mất điện.</summary>
        private static void GhiChiMuc(Dictionary<string, BanGhiChiMuc> chiMuc)
        {
            Directory.CreateDirectory(ThuMucGoc);
            string dich = Path.Combine(ThuMucGoc, TenChiMuc);
            // Tên tạm riêng mỗi lượt: hai máy cùng ghi vào thư mục dùng chung không giẫm lên tệp tạm của nhau
            string tam = dich + "." + Guid.NewGuid().ToString("N") + ".tmp";
            try
            {
                File.WriteAllText(tam, JsonSerializer.Serialize(chiMuc.Values.OrderBy(b => b.Tep, StringComparer.OrdinalIgnoreCase).ToList()), new UTF8Encoding(false));
                File.Move(tam, dich, overwrite: true);
            }
            finally
            {
                try { if (File.Exists(tam)) File.Delete(tam); } catch { }
            }
        }
        // ===================== KIỂM TRA TỆP =====================
        /// <summary>Bước nhẹ: đuôi, dung lượng, đầu "%PDF-", cuối "%%EOF". Chỉ đọc vài byte, không mở PDF.</summary>
        public static async Task<string?> KiemTraNhanhAsync(string duongDan, CancellationToken huy = default)
        {
            try
            {
                if (!File.Exists(duongDan)) return "Tệp không tồn tại.";
                if (!string.Equals(Path.GetExtension(duongDan), ".pdf", StringComparison.OrdinalIgnoreCase))
                    return "Chỉ nhận tệp có đuôi .pdf.";
                long dl = new FileInfo(duongDan).Length;
                if (dl <= 0) return "Tệp rỗng (0 byte).";
                if (dl >= DungLuongToiDa) return $"Tệp {DinhDangDungLuong(dl)} quá lớn: chỉ nhận tệp dưới {DinhDangDungLuong(DungLuongToiDa)}.";
                // Đầu tệp "%PDF-" và cuối tệp có "%%EOF" (tệp tải dở/đứt đoạn thường thiếu cuối)
                byte[] dau = new byte[5], cuoi = new byte[1024];
                int docCuoi;
                await using (var fs = new FileStream(duongDan, FileMode.Open, FileAccess.Read, FileShare.Read, 4096, FileOptions.Asynchronous))
                {
                    if (await fs.ReadAsync(dau.AsMemory(0, 5), huy) < 5 || Encoding.ASCII.GetString(dau) != "%PDF-")
                        return "Tệp không phải PDF hợp lệ (sai tiêu đề tệp).";
                    fs.Seek(Math.Max(0, dl - cuoi.Length), SeekOrigin.Begin);
                    docCuoi = await fs.ReadAsync(cuoi.AsMemory(0, cuoi.Length), huy);
                }
                if (Encoding.ASCII.GetString(cuoi, 0, docCuoi).IndexOf("%%EOF", StringComparison.Ordinal) < 0)
                    return "Tệp PDF bị thiếu phần cuối (có thể tải dở hoặc đã hỏng).";
                return null;
            }
            catch (OperationCanceledException) { throw; }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                return "Không đọc được tệp: " + ex.Message;
            }
        }
        /// <summary>Bước nặng: mở thử bằng PDFium ở luồng nền để bắt tệp hỏng cấu trúc, có mật khẩu, 0 trang. Chạy SAU khi đã loại tệp trùng.</summary>
        public static async Task<string?> KiemTraMoThuAsync(string duongDan, CancellationToken huy = default)
        {
            try
            {
                string? loi = await Task.Run(() =>
                {
                    if (!Form7_5_CongCu_HuongDanPDF.DamBaoPdfium()) return null;   // không có PDFium: bỏ qua bước này, đã kiểm tra tiêu đề/đuôi
                    try
                    {
                        // Tự mở luồng (cho phép xóa/đổi tên song song) và tự đóng khi mở thử hỏng:
                        // PdfDocument.Load(đường dẫn) mở bằng File.OpenRead và không đóng lại khi tệp hỏng => khóa tệp nguồn.
                        var luong = new FileStream(duongDan, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete, 65536, FileOptions.RandomAccess);
                        PdfDocument doc;
                        try { doc = PdfDocument.Load(luong); }
                        catch { luong.Dispose(); throw; }
                        using (doc) return doc.PageCount > 0 ? null : "Tệp PDF không có trang nào.";
                    }
                    catch (PdfException ex) when (ex.Error == PdfError.PasswordProtected)
                    {
                        return "Tệp PDF có đặt mật khẩu: hãy nạp bản không đặt mật khẩu để xem được trong phần mềm.";
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine("[KiemTraTep] " + ex.Message);
                        return "Không mở được tệp PDF (tệp hỏng hoặc có đặt mật khẩu).";
                    }
                }, huy);
                return loi;
            }
            catch (OperationCanceledException) { throw; }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                return "Không đọc được tệp: " + ex.Message;
            }
        }
        // ===================== NẠP / XÓA =====================
        /// <summary>
        /// Chép tệp vào Nam_xxxx với tên chuẩn. Đã kiểm tra tệp trước đó (KiemTraTepAsync).
        /// Chép ra tệp tạm .tmp rồi mới đổi tên: không bao giờ để lại tệp .bak dở dang.
        /// </summary>
        public static async Task<QuyetDinhThiDua> NapAsync(int nam, string nguon, string mayNap, string taiKhoanNap, CancellationToken huy = default)
        {
            if (!Module_HeThong.LaNamHopLe(nam)) throw new ArgumentOutOfRangeException(nameof(nam));
            string thuMuc = ThuMucNam(nam);
            Directory.CreateDirectory(thuMuc);
            DateTime bayGio = DateTime.Now;
            string tam = Path.Combine(thuMuc, "nap_" + Guid.NewGuid().ToString("N") + ".tmp");
            try
            {
                string bam;
                using (var bamTinh = IncrementalHash.CreateHash(HashAlgorithmName.SHA256))
                {
                    await using var vao = new FileStream(nguon, FileMode.Open, FileAccess.Read, FileShare.Read, 81920, FileOptions.Asynchronous | FileOptions.SequentialScan);
                    await using var ra = new FileStream(tam, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, FileOptions.Asynchronous);
                    byte[] dem = new byte[81920];
                    int doc;
                    while ((doc = await vao.ReadAsync(dem.AsMemory(), huy)) > 0)
                    {
                        bamTinh.AppendData(dem, 0, doc);
                        await ra.WriteAsync(dem.AsMemory(0, doc), huy);
                    }
                    bam = Convert.ToHexString(bamTinh.GetHashAndReset());
                }
                string ten, dich;
                lock (_khoa)   // cấp STT + mã số và ghi chỉ mục trong một khóa: hai lượt nạp không trùng STT
                {
                    // Khóa chỉ có tác dụng trong một tiến trình: máy khác nạp cùng lúc vào thư mục dùng chung có thể chiếm STT này
                    // => File.Move ném IOException vì tệp đích đã có: cấp lại STT/mã số và thử lại (tối đa 5 lần)
                    for (int lan = 0; ; lan++)
                    {
                        int stt = 1 + LayTatCaStt(thuMuc);
                        string ma = TaoMaSo(thuMuc);
                        ten = $"{stt}. QuyetDinh_ThiDua_{nam:D4}_{ma}_{bayGio:yyyyMMdd}{DuoiLuu}";
                        dich = Path.Combine(thuMuc, ten);
                        try { File.Move(tam, dich); break; }
                        catch (IOException) when (lan < 4 && File.Exists(dich)) { }
                    }
                    try
                    {
                        var chiMuc = DocChiMuc(deGhi: true);
                        chiMuc[ten] = new BanGhiChiMuc
                        {
                            Tep = ten,
                            TenGoc = Path.GetFileName(nguon),
                            MayNap = mayNap,
                            TaiKhoanNap = taiKhoanNap,
                            GioNap = bayGio.ToString("dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture),
                            Bam = bam
                        };
                        GhiChiMuc(chiMuc);
                    }
                    catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
                    {
                        System.Diagnostics.Debug.WriteLine("[NapAsync.GhiChiMuc] " + ex.Message);   // tệp đã vào đúng chỗ; chỉ thiếu thông tin phụ
                    }
                }
                Module_NhatKy.GhiNhatKy(taiKhoanNap, "Nạp quyết định thi đua", $"Năm {nam}: {Path.GetFileName(nguon)} -> {ten}");
                return LietKe().First(q => string.Equals(q.DuongDan, dich, StringComparison.OrdinalIgnoreCase));
            }
            finally
            {
                try { if (File.Exists(tam)) File.Delete(tam); } catch { }   // chỉ xóa tệp tạm do chính lượt nạp này tạo
            }
        }
        /// <summary>Xóa tệp, thử lại vài lần nếu bị giữ ngắn hạn (trình xem vừa nhả, diệt virus đang quét).</summary>
        private static void XoaTepCoThuLai(string tep)
        {
            for (int lan = 0; ; lan++)
            {
                try { if (File.Exists(tep)) File.Delete(tep); return; }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
                {
                    if (lan >= 5) throw new IOException("Tệp đang được chương trình khác sử dụng, vui lòng thử lại sau.", ex);
                    Thread.Sleep(150);
                }
            }
        }
        private static void DiChuyenCoThuLai(string nguon, string dich)
        {
            for (int lan = 0; ; lan++)
            {
                try { File.Move(nguon, dich); return; }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
                {
                    if (lan >= 5) throw new IOException("Tệp đang được chương trình khác sử dụng, vui lòng thử lại sau.", ex);
                    Thread.Sleep(150);
                }
            }
        }
        public static void Xoa(QuyetDinhThiDua qd, string taiKhoan)
        {
            lock (_khoa)
            {
                // Chỉ xóa tệp nằm trong thư mục quản lý quyết định, tên đúng mẫu
                string goc = Path.GetFullPath(ThuMucGoc).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
                string tep = Path.GetFullPath(qd.DuongDan);
                if (!tep.StartsWith(goc, StringComparison.OrdinalIgnoreCase) || !_mauTen.IsMatch(Path.GetFileName(tep)))
                    throw new InvalidOperationException("Tệp không thuộc thư mục quản lý quyết định.");
                XoaTepCoThuLai(tep);
                var chiMuc = DocChiMuc();
                if (chiMuc.Remove(Path.GetFileName(tep)))
                {
                    try { GhiChiMuc(chiMuc); } catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
                }
                try
                {
                    string thuMucNam = Path.GetDirectoryName(tep)!;
                    if (!Directory.EnumerateFileSystemEntries(thuMucNam).Any()) Directory.Delete(thuMucNam);   // năm hết quyết định thì bỏ thư mục
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
            }
            Module_NhatKy.GhiNhatKy(taiKhoan, "Xóa quyết định thi đua", $"Năm {qd.Nam}: {qd.TenHienThi} ({qd.TenGoc})");
        }
        /// <summary>Chuyển quyết định sang năm khác (nạp nhầm năm): đổi thư mục, cấp STT mới ở năm đích, giữ mã số + ngày nạp + thông tin nạp.</summary>
        public static QuyetDinhThiDua ChuyenNam(QuyetDinhThiDua qd, int namMoi, string taiKhoan)
        {
            if (!Module_HeThong.LaNamHopLe(namMoi)) throw new ArgumentOutOfRangeException(nameof(namMoi));
            if (namMoi == qd.Nam) return qd;
            string dich = ChuyenNamLoi(qd, namMoi);
            Module_NhatKy.GhiNhatKy(taiKhoan, "Đổi năm quyết định thi đua", $"{qd.TenHienThi}: năm {qd.Nam} -> {namMoi}");
            return LietKe().First(q => string.Equals(q.DuongDan, dich, StringComparison.OrdinalIgnoreCase));
        }
        /// <summary>Đổi cả một năm sang năm khác (sửa nhầm năm cho nguyên thư mục): chuyển mọi quyết định, STT cấp tiếp ở năm đích. Trả về số quyết định đã chuyển.</summary>
        public static int DoiNamCaThuMuc(int namCu, int namMoi, string taiKhoan)
        {
            if (!Module_HeThong.LaNamHopLe(namMoi)) throw new ArgumentOutOfRangeException(nameof(namMoi));
            if (namCu == namMoi) return 0;
            int dem = 0;
            foreach (var qd in LietKe().Where(q => q.Nam == namCu).OrderBy(q => q.Stt))
            {
                ChuyenNamLoi(qd, namMoi);
                dem++;
            }
            if (dem > 0) Module_NhatKy.GhiNhatKy(taiKhoan, "Đổi năm cả thư mục quyết định thi đua", $"Năm {namCu} -> {namMoi}: {dem} quyết định");
            return dem;
        }
        /// <summary>
        /// Xuất toàn bộ kho quyết định ra thư mục người dùng chọn: tạo thư mục "QuyetDinhThiDua_yyyyMMdd_HHmmss" mới (không ghi đè gì có sẵn),
        /// bên trong chia "Năm 20xx", mỗi quyết định chép thành "&lt;STT&gt;. &lt;tên hiển thị&gt;.pdf". Trả về (thư mục đã tạo, số tệp đã chép).
        /// </summary>
        public static async Task<(string ThuMuc, int SoTep)> XuatTatCaAsync(string thuMucDich, string taiKhoan, IProgress<int>? tienDo = null)
        {
            var ds = LietKe();
            if (ds.Count == 0) throw new InvalidOperationException("Kho chưa có quyết định nào để xuất.");
            string goc = Path.Combine(thuMucDich, "QuyetDinhThiDua_" + DateTime.Now.ToString("yyyyMMdd_HHmmss", CultureInfo.InvariantCulture));
            Directory.CreateDirectory(goc);
            int dem = 0;
            foreach (var qd in ds)
            {
                string thuMucNam = Path.Combine(goc, "Năm " + qd.Nam.ToString("D4", CultureInfo.InvariantCulture));   // bản xuất cho người đọc: tên có dấu
                Directory.CreateDirectory(thuMucNam);
                string ten = qd.TenGoc.Length > 0 ? qd.TenGoc : qd.TenHienThi;
                if (ten.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase)) ten = ten[..^4];
                ten = TenTepAnToan($"{qd.Stt}. {ten}");
                string dich = Path.Combine(thuMucNam, ten + ".pdf");
                for (int i = 2; File.Exists(dich); i++) dich = Path.Combine(thuMucNam, $"{ten} ({i}).pdf");
                await using (var vao = new FileStream(qd.DuongDan, FileMode.Open, FileAccess.Read, FileShare.Read, 81920, FileOptions.Asynchronous | FileOptions.SequentialScan))
                await using (var ra = new FileStream(dich, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, FileOptions.Asynchronous))
                    await vao.CopyToAsync(ra).ConfigureAwait(false);
                dem++;
                tienDo?.Report(dem * 100 / ds.Count);
            }
            Module_NhatKy.GhiNhatKy(taiKhoan, "Xuất kho quyết định thi đua", $"{dem} quyết định -> {goc}");
            return (goc, dem);
        }
        /// <summary>Bỏ ký tự Windows cấm trong tên tệp, cắt độ dài để đường dẫn không quá dài.</summary>
        private static string TenTepAnToan(string ten)
        {
            var sb = new StringBuilder(ten.Length);
            foreach (char c in ten) sb.Append(Array.IndexOf(Path.GetInvalidFileNameChars(), c) >= 0 ? '_' : c);
            string kq = sb.ToString().Trim().TrimEnd('.', ' ');
            if (kq.Length > 120) kq = kq[..120].TrimEnd('.', ' ');
            return kq.Length == 0 ? "QuyetDinh" : kq;
        }
        /// <summary>Xóa mọi quyết định của một năm (cả thư mục năm). Trả về số quyết định đã xóa.</summary>
        public static int XoaCaNam(int nam, string taiKhoan)
        {
            int dem = 0;
            foreach (var qd in LietKe().Where(q => q.Nam == nam)) { Xoa(qd, taiKhoan); dem++; }
            return dem;
        }
        /// <summary>Sửa tên hiển thị của quyết định (ghi vào chỉ mục; tên tệp lưu giữ nguyên để cây thư mục luôn dựng lại được).</summary>
        public static void DoiTen(QuyetDinhThiDua qd, string tenMoi, string taiKhoan)
        {
            tenMoi = tenMoi.Trim();
            if (tenMoi.Length == 0) throw new ArgumentException("Tên không được để trống.");
            if (tenMoi.Length > 150) tenMoi = tenMoi[..150];
            lock (_khoa)
            {
                string ten = Path.GetFileName(qd.DuongDan);
                var chiMuc = DocChiMuc(deGhi: true);   // không đọc được chỉ mục => báo lỗi cho người dùng, không ghi đè bản rỗng
                if (!chiMuc.TryGetValue(ten, out BanGhiChiMuc? b))
                    chiMuc[ten] = b = new BanGhiChiMuc { Tep = ten, MayNap = qd.MayNap, TaiKhoanNap = qd.TaiKhoanNap, GioNap = qd.GioNap, Bam = qd.Bam };
                b.TenGoc = tenMoi;
                GhiChiMuc(chiMuc);
            }
            Module_NhatKy.GhiNhatKy(taiKhoan, "Đổi tên quyết định thi đua", $"Năm {qd.Nam}: \"{qd.TenGoc}\" -> \"{tenMoi}\"");
        }
        private static string ChuyenNamLoi(QuyetDinhThiDua qd, int namMoi)
        {
            string dich;
            lock (_khoa)
            {
                string goc = Path.GetFullPath(ThuMucGoc).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
                string tep = Path.GetFullPath(qd.DuongDan);
                if (!tep.StartsWith(goc, StringComparison.OrdinalIgnoreCase) || !_mauTen.IsMatch(Path.GetFileName(tep)) || !File.Exists(tep))
                    throw new InvalidOperationException("Tệp không thuộc thư mục quản lý quyết định hoặc không còn tồn tại.");
                string thuMucMoi = ThuMucNam(namMoi);
                Directory.CreateDirectory(thuMucMoi);
                int stt = 1 + LayTatCaStt(thuMucMoi);
                string tenMoi = $"{stt}. QuyetDinh_ThiDua_{namMoi:D4}_{qd.MaSo}_{qd.NgayNap}{DuoiLuu}";
                dich = Path.Combine(thuMucMoi, tenMoi);
                DiChuyenCoThuLai(tep, dich);
                try
                {
                    var chiMuc = DocChiMuc(deGhi: true);   // không đọc được => giữ nguyên chỉ mục cũ (tệp đã chuyển đúng chỗ)
                    string tenCu = Path.GetFileName(tep);
                    chiMuc.TryGetValue(tenCu, out BanGhiChiMuc? b);
                    chiMuc.Remove(tenCu);
                    chiMuc[tenMoi] = new BanGhiChiMuc
                    {
                        Tep = tenMoi, TenGoc = b?.TenGoc ?? qd.TenGoc, MayNap = b?.MayNap ?? qd.MayNap,
                        TaiKhoanNap = b?.TaiKhoanNap ?? qd.TaiKhoanNap, GioNap = b?.GioNap ?? qd.GioNap, Bam = b?.Bam ?? qd.Bam
                    };
                    GhiChiMuc(chiMuc);
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
                try
                {
                    string thuMucCu = Path.GetDirectoryName(tep)!;
                    if (!Directory.EnumerateFileSystemEntries(thuMucCu).Any()) Directory.Delete(thuMucCu);
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
            }
            return dich;
        }
        private static int LayTatCaStt(string thuMucNam)
        {
            int max = 0;
            foreach (string tep in Directory.EnumerateFiles(thuMucNam, "*" + DuoiLuu))
            {
                var m = _mauTen.Match(Path.GetFileName(tep));
                if (m.Success && int.TryParse(m.Groups["stt"].Value, NumberStyles.None, CultureInfo.InvariantCulture, out int s) && s > max) max = s;
            }
            return max;
        }
        private static string TaoMaSo(string thuMucNam)
        {
            const string kyTu = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";   // bỏ ký tự dễ nhầm: I O 0 1
            Span<char> s = stackalloc char[6];
            while (true)
            {
                for (int i = 0; i < s.Length; i++) s[i] = kyTu[RandomNumberGenerator.GetInt32(kyTu.Length)];
                string ma = new(s);
                if (!Directory.EnumerateFiles(thuMucNam, $"*_{ma}_*").Any()) return ma;
            }
        }
        // ===================== THÔNG MINH: ĐOÁN NĂM, PHÁT HIỆN TRÙNG =====================
        [GeneratedRegex(@"(?<!\d)(20\d{2})(?!\d)", RegexOptions.CultureInvariant)]
        private static partial Regex _mauNam { get; }
        /// <summary>
        /// Đoán năm của quyết định: ưu tiên tên tệp (vd "2021-1.pdf", "QD năm 2019"), sau đó tên thư mục cha gần nhất
        /// nếu thư mục đó chỉ chứa ĐÚNG MỘT năm (thư mục "NĂM 2020-2021" mơ hồ nên bỏ qua). Không đoán được -> null.
        /// </summary>
        public static int? DoanNam(string duongDan)
        {
            int? Tim(string chu)
            {
                var cacNam = _mauNam.Matches(chu).Select(m => int.Parse(m.Value, CultureInfo.InvariantCulture))
                                    .Where(Module_HeThong.LaNamHopLe).Distinct().ToList();
                return cacNam.Count == 1 ? cacNam[0] : null;
            }
            int? n = Tim(Path.GetFileNameWithoutExtension(duongDan));
            if (n != null) return n;
            string? thuMuc = Path.GetDirectoryName(duongDan);
            for (int i = 0; i < 2 && !string.IsNullOrEmpty(thuMuc); i++, thuMuc = Path.GetDirectoryName(thuMuc))
            {
                n = Tim(Path.GetFileName(thuMuc));
                if (n != null) return n;
            }
            return null;
        }
        public static async Task<string> TinhBamAsync(string duongDan, CancellationToken huy = default)
        {
            await using var fs = new FileStream(duongDan, FileMode.Open, FileAccess.Read, FileShare.Read, 81920, FileOptions.Asynchronous | FileOptions.SequentialScan);
            return Convert.ToHexString(await SHA256.HashDataAsync(fs, huy));
        }
        /// <summary>Quyết định đã nạp có đúng nội dung này chưa (cùng dung lượng rồi mới so băm; tệp cũ chưa có băm thì tính tại chỗ).</summary>
        public static async Task<QuyetDinhThiDua?> TimTrungAsync(string bam, long dungLuong, CancellationToken huy = default)
        {
            QuyetDinhThiDua? thay = null;
            Dictionary<string, string>? bamMoi = null;
            foreach (var q in await Task.Run(LietKe, huy))
            {
                if (q.DungLuong != dungLuong) continue;
                string b = q.Bam;
                if (b.Length == 0)
                {
                    try { b = await TinhBamAsync(q.DuongDan, huy); }
                    catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { continue; }
                    (bamMoi ??= new())[Path.GetFileName(q.DuongDan)] = b;   // nhớ lại: lần sau không phải đọc lại tệp cũ
                }
                if (string.Equals(b, bam, StringComparison.OrdinalIgnoreCase)) { thay = q; break; }
            }
            if (bamMoi != null) LuuBamBoSung(bamMoi);
            return thay;
        }
        private static void LuuBamBoSung(Dictionary<string, string> bamMoi)
        {
            try
            {
                lock (_khoa)
                {
                    var chiMuc = DocChiMuc();
                    bool doi = false;
                    foreach (var (ten, bam) in bamMoi)
                        if (chiMuc.TryGetValue(ten, out var b) && b.Bam.Length == 0) { b.Bam = bam; doi = true; }
                    if (doi) GhiChiMuc(chiMuc);
                }
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }   // chỉ mất phần tăng tốc
        }
        public static string DinhDangDungLuong(long byteSo)
            => byteSo >= 1024 * 1024 ? $"{byteSo / 1048576.0:0.##} MB" : $"{byteSo / 1024} KB";
        /// <summary>"20261206" -> "06/12/2026".</summary>
        public static string NgayDep(string yyyymmdd)
            => DateTime.TryParseExact(yyyymmdd, "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var d)
               ? d.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture) : yyyymmdd;
    }
}

// ════════════════════ Phần gộp từ Module_GiaoDienQuyetDinh.cs (2026-12-09) ════════════════════
namespace PhanMemThiDua2026
{
    //TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026
    // Thành phần giao diện tông xanh lá dùng chung cho Form3_14_ThiDua_QuanLyQuyetDinh và Form3_15_ThiDua_NapQuyetDinh
    // (cùng bảng màu với Module_GiaoDienCapKhoa / Module_GiaoDienXanhLa). Chỉ trình bày, không có logic nghiệp vụ.

    /// <summary>Thẻ trắng bo góc có viền xanh nhạt.</summary>
    [DesignerCategory("Code")]
    internal sealed class KhungTheQD : Panel
    {
        public KhungTheQD()
        {
            BackColor = Color.White;
            DoubleBuffered = true;
            ResizeRedraw = true;
        }
        protected override void OnPaintBackground(PaintEventArgs e)
        {
            e.Graphics.Clear(Parent?.BackColor ?? Module_GiaoDienXanhLa.Nen);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            float k = DeviceDpi / 96f;
            var khung = new RectangleF(0.5f, 0.5f, Width - 2, Height - 2);
            using var duong = Module_GiaoDienCapKhoa.BoGoc(khung, 10 * k);
            using var to = new SolidBrush(Color.White);
            using var but = new Pen(Module_GiaoDienXanhLa.Vien, 1.2f * k);
            e.Graphics.FillPath(to, duong);
            e.Graphics.DrawPath(but, duong);
        }
    }

    /// <summary>Khung viền xanh nhạt bo góc bọc quanh một điều khiển (vd danh sách thả tệp), điều khiển con nằm trong, không viền riêng.</summary>
    [DesignerCategory("Code")]
    internal sealed class KhungVienBoGoc : Panel
    {
        public KhungVienBoGoc()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = Color.White;
        }
        protected override void OnPaintBackground(PaintEventArgs e)
        {
            e.Graphics.Clear(Parent?.BackColor ?? Color.White);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            float k = DeviceDpi / 96f;
            using var duong = Module_GiaoDienCapKhoa.BoGoc(new RectangleF(0.5f, 0.5f, Width - 2, Height - 2), 10 * k);
            using var to = new SolidBrush(Color.White);
            using var but = new Pen(Module_GiaoDienXanhLa.Vien, 1.2f * k);
            e.Graphics.FillPath(to, duong);
            e.Graphics.DrawPath(but, duong);
        }
    }

    /// <summary>Ô chỉ-đọc bo góc (thay TextBox chỉ để hiển thị): viền xanh nhạt, nền xám xanh rất nhạt.</summary>
    [DesignerCategory("Code")]
    internal sealed class OHienThiBoGoc : Control
    {
        public OHienThiBoGoc()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw
                     | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            TabStop = false;
        }
        protected override void OnTextChanged(EventArgs e) { base.OnTextChanged(e); Invalidate(); }
        protected override void OnPaint(PaintEventArgs e)
        {
            if (Width < 8 || Height < 8) return;
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            float k = DeviceDpi / 96f;
            var khung = new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f);
            using (var duong = Module_GiaoDienCapKhoa.BoGoc(khung, 5 * k))
            using (var to = new SolidBrush(Color.FromArgb(243, 248, 245)))
            using (var but = new Pen(Module_GiaoDienXanhLa.Vien, 1f))
            {
                g.FillPath(to, duong);
                g.DrawPath(but, duong);
            }
            TextRenderer.DrawText(g, Text, Font, new Rectangle((int)(9 * k), 0, Width - (int)(14 * k), Height), Module_GiaoDienCapKhoa.Chu,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
        }
    }

    internal static class Module_GiaoDienQuyetDinh
    {
        /// <summary>ComboBox bo góc cùng kiểu các form khác (OComboWebF12), viền/lựa chọn tông xanh lá. Gọi SAU khi combo đã nằm trong khung chứa.</summary>
        public static void GanCombo(ComboBox cb)
            => OComboWebF12.Gan(cb, Module_GiaoDienCapKhoa.Xanh, Module_GiaoDienXanhLa.XanhRe, Module_GiaoDienCapKhoa.XanhSam);
    }

    /// <summary>Thanh tiến độ mảnh, bo tròn, gradient xanh lá.</summary>
    [DesignerCategory("Code")]
    internal sealed class ThanhXanhQD : Control
    {
        private double _tyLe;
        public ThanhXanhQD()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Visible)]
        public double TyLe
        {
            get => _tyLe;
            set { _tyLe = Math.Clamp(value, 0, 1); Invalidate(); }
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(Parent?.BackColor ?? Color.White);
            if (Width < 4 || Height < 4) return;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var nen = new RectangleF(0, 0, Width - 1, Height - 1);
            float ban = nen.Height / 2;
            using (var duong = Module_GiaoDienCapKhoa.BoGoc(nen, ban))
            using (var to = new SolidBrush(Module_GiaoDienXanhLa.XanhRe))
                g.FillPath(to, duong);
            float rong = (float)(nen.Width * _tyLe);
            if (rong < nen.Height) return;
            var dayXanh = new RectangleF(0, 0, rong, nen.Height);
            using var duong2 = Module_GiaoDienCapKhoa.BoGoc(dayXanh, ban);
            using var to2 = new LinearGradientBrush(dayXanh, Module_GiaoDienCapKhoa.XanhDam, Module_GiaoDienCapKhoa.Xanh, 0f);
            g.FillPath(to2, duong2);
        }
    }
}
