// TÓM TẮT MODULE Module_TokenCSDL (tự sinh bằng công cụ quét Roslyn E:\25. TomTatModule, không sửa tay, chạy lại công cụ để cập nhật)
// Khai báo: Module_TokenCSDL (static class)
// Được dùng ở 2 tệp: 2 module.
//    Các module gọi: Module_DanduongGPS, Module_ExcelAnToan
//
// 1. Hàm LayDauVanTay được gọi ở 2 tệp:
//    - Module_DanduongGPS, trong hàm: LayThongTinPhienBanVaToken
//    - Module_ExcelAnToan, trong hàm: DocTokenAnToan
// HẾT TÓM TẮT MODULE Module_TokenCSDL
// Token của tài khoản Admin: chỉ còn phục vụ hiển thị "dấu vân tay Token".
// (Cơ chế ký chữ ký Token vào từng CSDL đã bỏ ngày 2026-12-01, thay bằng Module_ManifestCSDL.)
using System.Security.Cryptography;
using System.Text;
namespace PhanMemThiDua2026
{
    internal static class Module_TokenCSDL
    {
        // Giữ nguyên nhãn cũ để dấu vân tay hiển thị không đổi
        private const string NHAN_KHOA = "PMTD2026|TOKEN-CSDL|v2";
        private static byte[] TaoKhoa(string tokenGoc)
        {
            byte[] khoaPhu = Module_BaoMatAES.TaoKhoaPhu(NHAN_KHOA);
            try { return HMACSHA256.HashData(khoaPhu, Encoding.UTF8.GetBytes(tokenGoc)); }
            finally { CryptographicOperations.ZeroMemory(khoaPhu); }
        }
        /// <summary>Token gốc (đã giải mã) của Admin trong CSDL1. "" nếu chưa đăng ký hoặc không giải mã được.</summary>
        private static string DocTokenAdmin()
        {
            string path = Module_DanduongGPS.DuongDanCSDL1;
            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path)) return string.Empty;
            using var conn = Module_KetNoiCSDL.MoKetNoi(path, chiDoc: true, pooling: false, thoiGianCho: 10);
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT Token FROM Admin WHERE ID=1";
            object? v = cmd.ExecuteScalar();
            if (v == null || v == DBNull.Value) return string.Empty;
            // KHÔNG rơi về chuỗi thô khi giải mã lỗi: chuỗi mã của bộ khóa khác không phải Token hợp lệ.
            return Module_BaoMatAES.GiaiMa_CSDL1(Convert.ToString(v) ?? string.Empty, OCSDL1.Token);
        }
        /// <summary>
        /// Dấu vân tay ngắn của Token (dạng "A3F9-12C0") để hiển thị/hỗ trợ kỹ thuật, KHÔNG suy ngược ra Token.
        /// Trả "" nếu chưa thiết lập hoặc không đọc được.
        /// </summary>
        public static string LayDauVanTay()
        {
            try
            {
                string token = DocTokenAdmin();
                if (string.IsNullOrWhiteSpace(token)) return string.Empty;
                byte[] k = TaoKhoa(token);
                try
                {
                    byte[] h = SHA256.HashData(k);
                    string hex = Convert.ToHexString(h, 0, 4);
                    return hex.Substring(0, 4) + "-" + hex.Substring(4, 4);
                }
                finally { CryptographicOperations.ZeroMemory(k); }
            }
            catch { return string.Empty; }
        }
    }
}
