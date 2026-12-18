// TÓM TẮT MODULE Module_XacThucAdmin (tự sinh bằng công cụ quét Roslyn E:\25. TomTatModule, không sửa tay, chạy lại công cụ để cập nhật)
// Khai báo: Module_XacThucAdmin (static class)
// Được dùng ở 1 tệp: 1 form.
//    Các form gọi: Form7_2_CongCu_CauHinhCSDL
//
// 1. Hàm DocTenAdmin được gọi ở 1 tệp:
//    - Form7_2_CongCu_CauHinhCSDL, trong hàm: Form7_2_CongCu_CauHinhCSDL_Load
//
// 2. Kiểu enum KetQua được dùng ở 1 tệp:
//    - Form7_2_CongCu_CauHinhCSDL, trong hàm: btn_DangNhap_Click
//
// 3. Giá trị KetQua.SaiThongTin được dùng ở 1 tệp:
//    - Form7_2_CongCu_CauHinhCSDL, trong hàm: btn_DangNhap_Click
//
// 4. Giá trị KetQua.ThanhCong được dùng ở 1 tệp:
//    - Form7_2_CongCu_CauHinhCSDL, trong hàm: btn_DangNhap_Click
//
// 5. Hàm XacThuc được gọi ở 1 tệp:
//    - Form7_2_CongCu_CauHinhCSDL, trong hàm: btn_DangNhap_Click
// HẾT TÓM TẮT MODULE Module_XacThucAdmin
///TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026
using System.Data;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
namespace PhanMemThiDua2026
{
    /// <summary>
    /// Đọc và xác thực tài khoản Admin (csdl1.db, bảng Admin, ID = 1) cho Form7_2_CongCu_CauHinhCSDL và Form6_14_CaiDat_GoCaiDat.
    /// Trước đây mỗi form tự viết 1 bản (và 2 bản lệch nhau); gom về 1 nơi để quy tắc bảo mật chỉ có một chỗ sửa.
    ///
    /// QUY ƯỚC: mọi hàm ở đây chạy ĐỒNG BỘ và nặng I/O (SQLite + AES) nên PHẢI gọi từ luồng nền:
    ///     var kq = await Task.Run(() => Module_XacThucAdmin.XacThuc(ten, matKhau));
    /// </summary>
    internal static class Module_XacThucAdmin
    {
        internal enum KetQua
        {
            ThanhCong,
            SaiThongTin,
            /// <summary>Không đọc/giải mã được tài khoản (thiếu CSDL, thiếu khóa, dữ liệu hỏng). KHÔNG tính là gõ sai mật khẩu.</summary>
            KhongDocDuocCSDL
        }
        private const string SQL_DOC_ADMIN = "SELECT TenTaiKhoan, MatKhau FROM Admin WHERE ID = 1 LIMIT 1";
        /// <summary>MatKhauLaBcrypt: ô MatKhau là chuỗi băm BCrypt của CSDL cũ ($2a$/$2b$/$2y$), phải so bằng BCrypt.Verify, không so chuỗi.</summary>
        private readonly record struct TaiKhoan(string? Ten, string? MatKhau, bool MatKhauLaBcrypt);
        /// <summary>Tên Admin đã giải mã; null nếu không đọc được.</summary>
        public static string? DocTenAdmin()
        {
            TaiKhoan? tk = DocTaiKhoan();
            if (tk is null) return null;
            string? ten = tk.Value.Ten;
            return string.IsNullOrWhiteSpace(ten) ? null : ten;
        }
        /// <summary>
        /// tenNhap = null: chỉ kiểm tra mật khẩu (Form6_14_CaiDat_GoCaiDat). Tên so sánh không phân biệt hoa/thường, mật khẩu phân biệt.
        /// TenChuan là tên đúng như trong CSDL (không phải chuỗi người dùng gõ) để gán cho phiên làm việc.
        /// </summary>
        public static (KetQua Kq, string TenChuan) XacThuc(string? tenNhap, string? matKhauNhap)
        {
            if (string.IsNullOrEmpty(matKhauNhap)) return (KetQua.SaiThongTin, string.Empty);
            TaiKhoan? tk = DocTaiKhoan();
            if (tk is null) return (KetQua.KhongDocDuocCSDL, string.Empty);
            string? ten = tk.Value.Ten;
            string? matKhau = tk.Value.MatKhau;
            // Không giải mã được thì từ chối và báo lỗi dữ liệu, không "đoán" bằng cách so với chính chuỗi mã hóa
            if (string.IsNullOrWhiteSpace(ten) || string.IsNullOrEmpty(matKhau))
                return (KetQua.KhongDocDuocCSDL, string.Empty);
            // Tính đủ cả 2 điều kiện rồi mới kết luận: không để thời gian trả lời lộ ra "tên đúng, mật khẩu sai"
            bool tenDung = tenNhap is null || string.Equals(ten, tenNhap.Trim(), StringComparison.OrdinalIgnoreCase);
            // Ô BCrypt (CSDL cũ): so bằng Verify như Form1_1. Trước đây chuỗi băm bị coi là "mật khẩu văn bản thuần"
            // nên mật khẩu thật bị từ chối, còn chép nguyên chuỗi băm từ tệp .db thì lại qua được
            bool matKhauDung = tk.Value.MatKhauLaBcrypt
                ? BcryptKhop(matKhau, matKhauNhap)
                : BangNhauHangThoiGian(matKhau, matKhauNhap);
            return tenDung && matKhauDung ? (KetQua.ThanhCong, ten) : (KetQua.SaiThongTin, string.Empty);
        }
        private static TaiKhoan? DocTaiKhoan()
        {
            try
            {
                // Đọc đường dẫn tại thời điểm dùng (không giữ ở trường readonly): sau khi khôi phục CSDL đường dẫn có thể đổi
                string path = Module_DanduongGPS.DuongDanCSDL1;
                if (string.IsNullOrWhiteSpace(path) || !File.Exists(path)) return null;
                // Thiếu khóa thì GiaiMa trả "" - phải dừng ở đây (đóng cửa), không được rơi sang so sánh với bản mã
                Module_DanduongGPS.DamBaoKhoaDaNap();
                if (!Module_DanduongGPS.KhoaDaSanSang) return null;
                string? tenRaw, matKhauRaw;
                // MoKetNoiDoc: Pooling=false (đóng là nhả tệp, không chặn sao lưu/gỡ cài đặt), không tự tạo tệp rỗng khi thiếu CSDL
                using (var conn = Module_DanduongGPS.MoKetNoiDoc(path))
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = SQL_DOC_ADMIN;
                    using var rd = cmd.ExecuteReader(CommandBehavior.SingleRow);
                    if (!rd.Read()) return null;
                    tenRaw = rd.IsDBNull(0) ? null : rd.GetString(0);
                    matKhauRaw = rd.IsDBNull(1) ? null : rd.GetString(1);
                }
                string? matKhau = GiaiMaHoacVanBan(matKhauRaw, OCSDL1.MatKhau);
                // Chỉ coi là BCrypt khi ô thô chưa giải mã được (GiaiMaHoacVanBan trả lại nguyên văn) và mang tiền tố BCrypt
                bool laBcrypt = matKhau is not null && string.Equals(matKhau, matKhauRaw?.Trim(), StringComparison.Ordinal) && LaBcrypt(matKhau);
                return new TaiKhoan(GiaiMaHoacVanBan(tenRaw, OCSDL1.TenTaiKhoan), matKhau, laBcrypt);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[Module_XacThucAdmin] Không đọc được tài khoản Admin: {ex.Message}");
                return null;
            }
        }
        /// <summary>
        /// Giải mã AES; CSDL cũ chưa mã hóa (văn bản thuần) thì dùng nguyên văn.
        /// Chuỗi mang tiền tố "v2|"/"v5|"/"v6|" chắc chắn là bản mã: nếu giải mã hỏng thì trả null thay vì coi chính bản mã là mật khẩu
        /// (bản cũ cho phép gõ đúng chuỗi "v2|..." chép từ tệp .db để vượt qua xác thực).
        /// </summary>
        private static string? GiaiMaHoacVanBan(string? raw, OCSDL1 o)
        {
            if (string.IsNullOrWhiteSpace(raw)) return null;
            raw = raw.Trim();
            string giaiMa = Module_BaoMatAES.GiaiMa_CSDL1(raw, o);
            if (!string.IsNullOrEmpty(giaiMa)) return giaiMa;
            return Module_BaoMatAES.LaChuoiMa(raw) ? null : raw;
        }
        private static bool LaBcrypt(string s)
            => s.StartsWith("$2a$", StringComparison.Ordinal) ||
               s.StartsWith("$2b$", StringComparison.Ordinal) ||
               s.StartsWith("$2y$", StringComparison.Ordinal);
        /// <summary>Giống Form1_1.BcryptKhop: thử bản đã Trim trước, rồi bản nguyên gốc nếu khác. Chuỗi băm sai định dạng => không khớp.</summary>
        private static bool BcryptKhop(string hash, string matKhauNhap)
        {
            try
            {
                string daTrim = matKhauNhap.Trim();
                if (BCrypt.Net.BCrypt.Verify(daTrim, hash)) return true;
                return !string.Equals(daTrim, matKhauNhap, StringComparison.Ordinal)
                       && BCrypt.Net.BCrypt.Verify(matKhauNhap, hash);
            }
            catch
            {
                return false;
            }
        }
        /// <summary>So sánh thời gian cố định, băm trước để độ dài mật khẩu cũng không lộ ra.</summary>
        private static bool BangNhauHangThoiGian(string a, string b)
        {
            Span<byte> ha = stackalloc byte[32];
            Span<byte> hb = stackalloc byte[32];
            SHA256.HashData(Encoding.UTF8.GetBytes(a), ha);
            SHA256.HashData(Encoding.UTF8.GetBytes(b), hb);
            return CryptographicOperations.FixedTimeEquals(ha, hb);
        }
    }
}