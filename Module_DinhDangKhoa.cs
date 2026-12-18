// TÓM TẮT MODULE Module_DinhDangKhoa (tự sinh bằng công cụ quét Roslyn E:\25. TomTatModule, không sửa tay, chạy lại công cụ để cập nhật)
// Khai báo: BoKhoaGoc (record), DeNghiCapKey (record), ThongTinKey (record), TrangThaiKey (enum), KetQuaMoKey (record), Module_DinhDangKhoa (static class)
// Được dùng ở 4 tệp: 1 form, 3 module.
//    Các form gọi: Form_CapKhoa
//    Các module gọi: Module_DanduongGPS, Module_KhoiTaoCSDL, Module_TepKhoa
//
// 1. Hàm BoChiDoc được gọi ở 2 tệp:
//    - Form_CapKhoa, trong hàm: DonTepDeNghi
//    - Module_TepKhoa, trong hàm: XoaKhoaThoDaThayThe, XoaTepDaCai
//
// 2. Lớp BoKhoaGoc được dùng ở 2 tệp:
//    - Module_DanduongGPS, trong hàm: XinTraLaiThoiGianNapKeyBase64
//    - Module_TepKhoa, trong hàm: LaKhoaGocChapNhan, Nap, TuPhucHoi, XoaKhoaThoDaThayThe, XoaTepDaCai, _khoaDaDoiChieu
//
// 3. Thuộc tính BoKhoaGoc.IV1 được dùng ở 1 tệp:
//    - Module_DanduongGPS, trong hàm: XinTraLaiThoiGianNapKeyBase64
//
// 4. Thuộc tính BoKhoaGoc.IV2 được dùng ở 1 tệp:
//    - Module_DanduongGPS, trong hàm: XinTraLaiThoiGianNapKeyBase64
//
// 5. Thuộc tính BoKhoaGoc.Khoa1 được dùng ở 1 tệp:
//    - Module_DanduongGPS, trong hàm: XinTraLaiThoiGianNapKeyBase64
//
// 6. Thuộc tính BoKhoaGoc.Khoa2 được dùng ở 1 tệp:
//    - Module_DanduongGPS, trong hàm: XinTraLaiThoiGianNapKeyBase64
//
// 7. Hằng DUOI_TEP_DE_NGHI được dùng ở 2 tệp:
//    - Form_CapKhoa, trong hàm: TaoYeuCau
//    - Module_KhoiTaoCSDL, trong hàm: DuoiTepGocHopLe
//
// 8. Lớp DeNghiCapKey được dùng ở 1 tệp:
//    - Form_CapKhoa, trong hàm: DonTepDeNghi, GhiTepDeNghi
//
// 9. Thuộc tính DeNghiCapKey.VanTay được dùng ở 1 tệp:
//    - Form_CapKhoa, trong hàm: DonTepDeNghi
//
// 10. Hàm DocDeNghi được gọi ở 1 tệp:
//    - Form_CapKhoa, trong hàm: DonTepDeNghi
//
// 11. Hàm DocKhoaTho được gọi ở 1 tệp:
//    - Module_TepKhoa, trong hàm: XoaKhoaThoDaThayThe
//
// 12. Hàm DocTepVanBan được gọi ở 2 tệp:
//    - Form_CapKhoa, trong hàm: DonTepDeNghi
//    - Module_TepKhoa, trong hàm: DocKey, XoaKhoaThoDaThayThe
//
// 13. Hàm GhiNguyenTu được gọi ở 2 tệp:
//    - Form_CapKhoa, trong hàm: GhiTepDeNghi
//    - Module_TepKhoa, trong hàm: CaiKey, TuPhucHoi
//
// 14. Lớp KetQuaMoKey được dùng ở 1 tệp:
//    - Module_TepKhoa, trong hàm: DocKey
//
// 15. Thuộc tính KetQuaMoKey.Khoa được dùng ở 1 tệp:
//    - Module_TepKhoa, trong hàm: CaiKey, DocKey, Nap, TuPhucHoi, XoaTepDaCai
//
// 16. Thuộc tính KetQuaMoKey.ThongBao được dùng ở 1 tệp:
//    - Module_TepKhoa, trong hàm: CaiKey, Nap
//
// 17. Thuộc tính KetQuaMoKey.ThongTin được dùng ở 1 tệp:
//    - Module_TepKhoa, trong hàm: DocKey
//
// 18. Hàm LaDungKhoaGoc được gọi ở 1 tệp:
//    - Module_TepKhoa, trong hàm: LaKhoaGocChapNhan
//
// 19. Hàm MoKey được gọi ở 1 tệp:
//    - Module_TepKhoa, trong hàm: DocKey
//
// 20. Hằng TEN_EXE_CAP_KEY được dùng ở 2 tệp:
//    - Form_CapKhoa, trong hàm: DuongDanServiceKey, HienHuongDan, TaoYeuCauVaCapTuDong, khởi tạo
//    - Module_KhoiTaoCSDL, trong hàm: TepGocHopLe
//
// 21. Hằng TEN_TEP_DE_NGHI được dùng ở 1 tệp:
//    - Form_CapKhoa, trong hàm: DonTepDeNghi, HienHuongDan, TaoYeuCau, TaoYeuCauVaCapTuDong, khởi tạo
//
// 22. Hằng TEN_TEP_KHOA được dùng ở 3 tệp:
//    - Form_CapKhoa, trong hàm: HienHuongDan, khởi tạo
//    - Module_KhoiTaoCSDL, trong hàm: DuoiTepGocHopLe
//    - Module_TepKhoa, trong hàm: TEN_TEP
//
// 23. Hằng THAM_SO_TU_DONG được dùng ở 1 tệp:
//    - Form_CapKhoa, trong hàm: TaoYeuCauVaCapTuDong
//
// 24. Hàm TaoDeNghi được gọi ở 1 tệp:
//    - Form_CapKhoa, trong hàm: GhiTepDeNghi
//
// 25. Giá trị TrangThaiKey.Hong được dùng ở 1 tệp:
//    - Module_TepKhoa, trong hàm: DocKey
// HẾT TÓM TẮT MODULE Module_DinhDangKhoa
#nullable enable
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
namespace PhanMemThiDua2026
{
    /// <summary>KHÓA GỐC của dữ liệu (4 thành phần). KHÔNG BAO GIỜ đổi giá trị: mọi CSDL cũ được mã hóa bằng bộ này.</summary>
    internal sealed record BoKhoaGoc(string IV1, string IV2, string Khoa1, string Khoa2)
    {
        public override string ToString() => "BoKhoaGoc(***)";   // không để lọt khóa vào nhật ký
    }
    /// <summary>Nội dung tệp DeNghiCapKey.pmtdreq. VanTay = base64 của Module_MaMay.LayVanTay().</summary>
    internal sealed record DeNghiCapKey(string TenMay, string TaiKhoan, string VanTay, string TaoLuc, string PhienBan);
    internal sealed record ThongTinKey(string TenMay, string MaMay, string CapLuc);
    internal enum TrangThaiKey { HopLe, KhacMay, KeyKieuCu, Hong }
    internal sealed record KetQuaMoKey(TrangThaiKey TrangThai, BoKhoaGoc? Khoa, ThongTinKey? ThongTin, string ThongBao);

    /// <summary>
    /// ĐỊNH DẠNG TỆP KHÓA THEO MÁY — dùng chung cho phần mềm thi đua và công cụ cấp key (ServiceKey biên dịch liên kết
    /// tệp này, nên chỉ sửa ở đây).
    ///
    /// TỆP KEY CẤP PHÁT (PhanMemThiDua2026.pmtdkey), 2 lớp AES-256-GCM:
    ///   Lớp 1 (khóa ứng dụng)            : tên máy, mã máy hiển thị, ngày cấp, lớp 2. Chỉ để báo "key này của máy nào".
    ///   Lớp 2 (khóa ứng dụng + vân tay)  : KHÓA GỐC. Máy khác không có đúng vân tay thì không giải được.
    /// Muối và nonce sinh ngẫu nhiên mỗi lần => cùng một khóa, cùng một máy, chuỗi mã vẫn KHÁC NHAU.
    ///
    /// TỆP KHÓA GỐC kiểu cũ ("PMTD-KEYFILE|1", không gắn máy): phần mềm KHÔNG chạy bằng tệp này nữa;
    /// khóa gốc trong đó đã được mã hóa thành "kho khóa gốc" nhúng sẵn trong công cụ cấp key.
    /// </summary>
    internal static class Module_DinhDangKhoa
    {
        public const string TEN_TEP_KHOA = "PhanMemThiDua2026.pmtdkey";
        public const string DUOI_TEP_DE_NGHI = ".pmtdreq";
        public const string TEN_TEP_DE_NGHI = "DeNghiCapKey" + DUOI_TEP_DE_NGHI;
        public const string TEN_EXE_CAP_KEY = "ServiceKey.exe";
        public const string TEN_TEP_KHO = "KhoaGocCapKey.pmtdkho";
        // Chế độ TỰ ĐỘNG: phần mềm thi đua mở ServiceKey.exe kèm tham số này + thư mục phần mềm; ServiceKey đọc yêu cầu ở
        // <thư mục>\Database\KhoaBaoMat, cấp khóa vào Database và Database Backup (cùng thư mục con KhoaBaoMat) rồi tự đóng.
        public const string THAM_SO_TU_DONG = "--tu-dong";
        public const string TEN_THU_MUC_KHOA = "KhoaBaoMat";
        public const string TEN_THU_MUC_DATABASE = "Database";
        public const string TEN_THU_MUC_DATABASE_BACKUP = "Database Backup";
        private const string DAU_KEY_THO = "PMTD-KEYFILE|1";
        private const string DAU_KEY_MAY = "PMTD-KHOAMAY|2";
        private const string DAU_LOP_TRONG = "PMTD-KHOAMAY|2|LOP2";
        private const string DAU_DE_NGHI = "PMTD-DENGHI|2";
        private const string DAU_KHO = "PMTD-KHOGOC|1";
        private const string TEN_TAI_NGUYEN_KIEM_TRA = "KiemTraKhoaGoc.txt";
        private const int KICH_THUOC_TOI_DA = 64 * 1024;
        private const int SO_VONG_KHO = 600_000;
        private const int SO_VONG_KIEM_TRA = 600_000;
        public const int DO_DAI_MAT_KHAU_TOI_THIEU = 4;   // mật khẩu mặc định của công cụ cấp khóa là 4 số
        // Khóa lớp ngoài của phần mềm. KHÔNG phải khóa dữ liệu (khóa dữ liệu không nằm trong exe).
        private static readonly byte[] KhoaUngDung = Convert.FromBase64String("GexYDH+zDgLLc7yXDjNZIRqvzHnr/dwhdwxAVh1XfF0=");

        private sealed record Lop1(string TenMay, string MaMay, string CapLuc, string Lop2);
        private sealed record Lop2(string IV1, string IV2, string Khoa1, string Khoa2, string MaMay);

        // ===================== ĐỀ NGHỊ CẤP KEY =====================
        public static string TaoDeNghi(DeNghiCapKey dn) =>
            DongGoi(DAU_DE_NGHI, Niem(KhoaUngDung, DAU_DE_NGHI, JsonSerializer.SerializeToUtf8Bytes(dn)));

        public static DeNghiCapKey DocDeNghi(string vanBan)
        {
            if (!TachGoi(vanBan, DAU_DE_NGHI, out byte[] goi))
                throw new InvalidDataException("Đây không phải tệp yêu cầu cấp khóa (" + TEN_TEP_DE_NGHI + ").");
            byte[] ro = Mo(KhoaUngDung, DAU_DE_NGHI, goi)
                        ?? throw new InvalidDataException("Tệp yêu cầu cấp khóa bị sửa hoặc hỏng.");
            var dn = JsonSerializer.Deserialize<DeNghiCapKey>(ro);
            if (dn == null || string.IsNullOrWhiteSpace(dn.VanTay) || Convert.FromBase64String(dn.VanTay).Length != 32)
                throw new InvalidDataException("Tệp yêu cầu cấp khóa thiếu mã máy.");
            return dn;
        }

        // ===================== CẤP VÀ MỞ KEY =====================
        public static string TaoKey(BoKhoaGoc khoa, byte[] vanTay, string tenMay)
        {
            string maMay = Module_MaMay.MaHienThi(vanTay);
            byte[] trong = JsonSerializer.SerializeToUtf8Bytes(new Lop2(khoa.IV1, khoa.IV2, khoa.Khoa1, khoa.Khoa2, maMay));
            byte[] khoaMay = GhepKhoaMay(vanTay);
            try
            {
                var ngoai = new Lop1(tenMay, maMay, DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss", CultureInfo.InvariantCulture),
                    Convert.ToBase64String(Niem(khoaMay, DAU_LOP_TRONG, trong)));
                return DongGoi(DAU_KEY_MAY, Niem(KhoaUngDung, DAU_KEY_MAY, JsonSerializer.SerializeToUtf8Bytes(ngoai)));
            }
            finally
            {
                CryptographicOperations.ZeroMemory(trong);
                CryptographicOperations.ZeroMemory(khoaMay);
            }
        }

        public static KetQuaMoKey MoKey(string vanBan, byte[] vanTayMay)
        {
            static KetQuaMoKey Loi(TrangThaiKey t, string tb, ThongTinKey? tt = null) => new(t, null, tt, tb);
            try
            {
                if (LaKhoaTho(vanBan))
                    return Loi(TrangThaiKey.KeyKieuCu, "Tệp khóa kiểu cũ (không gắn với máy), cần được cấp khóa mới.");
                if (!TachGoi(vanBan, DAU_KEY_MAY, out byte[] goi))
                    return Loi(TrangThaiKey.Hong, "Tệp không đúng định dạng khóa.");
                byte[]? ro = Mo(KhoaUngDung, DAU_KEY_MAY, goi);
                var ngoai = ro == null ? null : JsonSerializer.Deserialize<Lop1>(ro);
                if (ngoai == null) return Loi(TrangThaiKey.Hong, "Tệp khóa bị sửa hoặc hỏng.");
                var tt = new ThongTinKey(ngoai.TenMay, ngoai.MaMay, ngoai.CapLuc);
                string maMayNay = Module_MaMay.MaHienThi(vanTayMay);
                if (!string.Equals(ngoai.MaMay, maMayNay, StringComparison.Ordinal))
                    return Loi(TrangThaiKey.KhacMay,
                        $"Khóa này cấp cho máy \"{ngoai.TenMay}\" (mã {ngoai.MaMay}), không dùng được trên máy này (mã {maMayNay}).", tt);
                byte[] khoaMay = GhepKhoaMay(vanTayMay);
                byte[]? trong;
                try { trong = Mo(khoaMay, DAU_LOP_TRONG, Convert.FromBase64String(ngoai.Lop2)); }
                finally { CryptographicOperations.ZeroMemory(khoaMay); }
                if (trong == null) return Loi(TrangThaiKey.Hong, "Không giải mã được khóa trong tệp (tệp bị sửa hoặc của máy khác).", tt);
                var l2 = JsonSerializer.Deserialize<Lop2>(trong);
                CryptographicOperations.ZeroMemory(trong);
                if (l2 == null || l2.MaMay != maMayNay || string.IsNullOrEmpty(l2.IV1) || string.IsNullOrEmpty(l2.IV2)
                    || string.IsNullOrEmpty(l2.Khoa1) || string.IsNullOrEmpty(l2.Khoa2))
                    return Loi(TrangThaiKey.Hong, "Nội dung tệp khóa không hợp lệ.", tt);
                return new KetQuaMoKey(TrangThaiKey.HopLe, new BoKhoaGoc(l2.IV1, l2.IV2, l2.Khoa1, l2.Khoa2), tt,
                    $"Khóa hợp lệ cho máy này (cấp cho \"{ngoai.TenMay}\" lúc {ngoai.CapLuc}).");
            }
            catch (Exception ex) when (ex is FormatException or JsonException or ArgumentException)
            {
                return Loi(TrangThaiKey.Hong, "Tệp khóa bị sửa hoặc hỏng.");
            }
        }

        // ===================== TỆP KHÓA GỐC KIỂU CŨ =====================
        public static bool LaKhoaTho(string vanBan) =>
            vanBan.TrimStart('﻿', ' ', '\r', '\n').StartsWith(DAU_KEY_THO, StringComparison.Ordinal);

        /// <summary>Đọc tệp 3 dòng: dấu | b64(IV1)|b64(IV2)|b64(Khoa1)|b64(Khoa2) | hex16(SHA256(dòng1 + "\n" + dòng2)).</summary>
        public static bool DocKhoaTho(string vanBan, out BoKhoaGoc? bo, out string loi)
        {
            bo = null;
            loi = "";
            try
            {
                string[] dong = vanBan.TrimStart('﻿').Split('\n').Select(s => s.Trim()).Where(s => s.Length > 0).ToArray();
                if (dong.Length < 3 || dong[0] != DAU_KEY_THO) { loi = "sai định dạng"; return false; }
                string kiemTra = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(dong[0] + "\n" + dong[1])), 0, 16);
                if (!string.Equals(kiemTra, dong[2], StringComparison.OrdinalIgnoreCase))
                { loi = "sai mã kiểm tra (tệp bị sửa hoặc hỏng)"; return false; }
                string[] phan = dong[1].Split('|');
                if (phan.Length != 4) { loi = "thiếu thành phần khóa"; return false; }
                var v = new string[4];
                for (int i = 0; i < 4; i++)
                {
                    v[i] = Encoding.UTF8.GetString(Convert.FromBase64String(phan[i])).Trim();
                    if (v[i].Length == 0) { loi = "thành phần khóa rỗng"; return false; }
                }
                bo = new BoKhoaGoc(v[0], v[1], v[2], v[3]);
                return true;
            }
            catch (FormatException ex) { loi = ex.Message; return false; }
        }

        // ===================== KHO KHÓA GỐC (chỉ công cụ cấp key dùng) =====================
        public static string TaoKho(BoKhoaGoc khoa, string matKhau)
        {
            if (matKhau.Length < DO_DAI_MAT_KHAU_TOI_THIEU)
                throw new ArgumentException($"Mật khẩu phải từ {DO_DAI_MAT_KHAU_TOI_THIEU} ký tự.");
            byte[] muoi = RandomNumberGenerator.GetBytes(16);
            byte[] k = Rfc2898DeriveBytes.Pbkdf2(matKhau, muoi, SO_VONG_KHO, HashAlgorithmName.SHA256, 32);
            byte[] ro = JsonSerializer.SerializeToUtf8Bytes(khoa);
            try { return DongGoi(DAU_KHO, muoi.Concat(Niem(k, DAU_KHO, ro)).ToArray()); }
            finally
            {
                CryptographicOperations.ZeroMemory(k);
                CryptographicOperations.ZeroMemory(ro);
            }
        }

        public static BoKhoaGoc MoKho(string vanBan, string matKhau)
        {
            if (!TachGoi(vanBan, DAU_KHO, out byte[] goi) || goi.Length <= 16)
                throw new InvalidDataException("Đây không phải tệp kho khóa gốc (" + TEN_TEP_KHO + ").");
            byte[] k = Rfc2898DeriveBytes.Pbkdf2(matKhau, goi.AsSpan(0, 16), SO_VONG_KHO, HashAlgorithmName.SHA256, 32);
            byte[]? ro;
            try { ro = Mo(k, DAU_KHO, goi.AsSpan(16).ToArray()); }
            finally { CryptographicOperations.ZeroMemory(k); }
            if (ro == null) throw new InvalidDataException("Sai mật khẩu, hoặc tệp kho khóa gốc bị hỏng.");
            var bo = JsonSerializer.Deserialize<BoKhoaGoc>(ro);
            CryptographicOperations.ZeroMemory(ro);
            return bo ?? throw new InvalidDataException("Kho khóa gốc rỗng.");
        }

        // ===================== KIỂM TRA ĐÚNG KHÓA GỐC =====================
        /// <summary>Dấu kiểm tra một chiều (PBKDF2 chậm) của khóa gốc — không suy ngược ra khóa.</summary>
        public static string TinhDauKiemTraKhoaGoc(BoKhoaGoc bo) => Convert.ToHexString(Rfc2898DeriveBytes.Pbkdf2(
            Encoding.UTF8.GetBytes(bo.IV1 + "\n" + bo.IV2 + "\n" + bo.Khoa1 + "\n" + bo.Khoa2),
            Encoding.ASCII.GetBytes("PMTD2026|KHOAGOC|1"), SO_VONG_KIEM_TRA, HashAlgorithmName.SHA256, 16));

        /// <summary>
        /// So với dấu kiểm tra nhúng lúc build (KhoaBaoMat\KiemTraKhoaGoc.txt, không đưa lên git).
        /// null = bản build không nhúng dấu nên không kiểm tra được.
        /// </summary>
        public static bool? LaDungKhoaGoc(BoKhoaGoc bo)
        {
            using Stream? s = typeof(Module_DinhDangKhoa).Assembly.GetManifestResourceStream(TEN_TAI_NGUYEN_KIEM_TRA);
            if (s == null) return null;
            using var r = new StreamReader(s);
            return string.Equals(r.ReadToEnd().Trim(), TinhDauKiemTraKhoaGoc(bo), StringComparison.OrdinalIgnoreCase);
        }

        // ===================== TỆP =====================
        public static string DocTepVanBan(string path)
        {
            using var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
            if (fs.Length == 0) throw new InvalidDataException("Tệp rỗng.");
            if (fs.Length > KICH_THUOC_TOI_DA) throw new InvalidDataException("Tệp quá lớn.");
            using var r = new StreamReader(fs, Encoding.UTF8);
            return r.ReadToEnd();
        }

        /// <summary>Ghi qua tệp tạm rồi thay thế (mất điện giữa chừng không để lại tệp cụt); bỏ qua thuộc tính chỉ đọc cũ.</summary>
        public static void GhiNguyenTu(string dich, string noiDung)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(dich))!);
            string tam = dich + ".tmp";
            try
            {
                BoChiDoc(tam);
                File.WriteAllText(tam, noiDung, new UTF8Encoding(false));
                BoChiDoc(dich);
                File.Move(tam, dich, true);
            }
            finally
            {
                try { if (File.Exists(tam)) { BoChiDoc(tam); File.Delete(tam); } } catch { }
            }
        }

        public static void BoChiDoc(string path)
        {
            if (!File.Exists(path)) return;
            var a = File.GetAttributes(path);
            if ((a & FileAttributes.ReadOnly) != 0) File.SetAttributes(path, a & ~FileAttributes.ReadOnly);
        }

        // ===================== PHONG BÌ AES-GCM =====================
        private static byte[] GhepKhoaMay(byte[] vanTay) => KhoaUngDung.Concat(vanTay).ToArray();

        /// <summary>Kết quả: muối16 | nonce12 | bản mã | tag16. Khóa AES = HKDF(nguyên liệu, muối, nhãn).</summary>
        private static byte[] Niem(byte[] nguyenLieu, string nhan, byte[] ro)
        {
            byte[] goi = new byte[16 + 12 + ro.Length + 16];
            RandomNumberGenerator.Fill(goi.AsSpan(0, 28));
            byte[] nhanByte = Encoding.ASCII.GetBytes(nhan);
            byte[] k = HKDF.DeriveKey(HashAlgorithmName.SHA256, nguyenLieu, 32, goi.AsSpan(0, 16).ToArray(), nhanByte);
            try
            {
                using var gcm = new AesGcm(k, 16);
                gcm.Encrypt(goi.AsSpan(16, 12), ro, goi.AsSpan(28, ro.Length), goi.AsSpan(28 + ro.Length), nhanByte);
                return goi;
            }
            finally { CryptographicOperations.ZeroMemory(k); }
        }

        /// <summary>null nếu sai khóa hoặc dữ liệu bị sửa.</summary>
        private static byte[]? Mo(byte[] nguyenLieu, string nhan, byte[] goi)
        {
            if (goi.Length < 44) return null;
            int n = goi.Length - 44;
            byte[] nhanByte = Encoding.ASCII.GetBytes(nhan);
            byte[] k = HKDF.DeriveKey(HashAlgorithmName.SHA256, nguyenLieu, 32, goi.AsSpan(0, 16).ToArray(), nhanByte);
            try
            {
                byte[] ro = new byte[n];
                using var gcm = new AesGcm(k, 16);
                gcm.Decrypt(goi.AsSpan(16, 12), goi.AsSpan(28, n), goi.AsSpan(28 + n), ro, nhanByte);
                return ro;
            }
            catch (CryptographicException) { return null; }
            finally { CryptographicOperations.ZeroMemory(k); }
        }

        /// <summary>Dòng 1 = dấu định dạng, phần sau = base64 ngắt dòng 76 ký tự.</summary>
        internal static string DongGoi(string dau, byte[] goi) =>
            dau + "\r\n" + Convert.ToBase64String(goi, Base64FormattingOptions.InsertLineBreaks) + "\r\n";

        internal static bool TachGoi(string vanBan, string dau, out byte[] goi)
        {
            goi = Array.Empty<byte>();
            string[] dong = vanBan.TrimStart('﻿').Split('\n').Select(s => s.Trim()).Where(s => s.Length > 0).ToArray();
            if (dong.Length < 2 || dong[0] != dau) return false;
            try { goi = Convert.FromBase64String(string.Concat(dong.Skip(1))); return true; }
            catch (FormatException) { return false; }
        }
    }
}
