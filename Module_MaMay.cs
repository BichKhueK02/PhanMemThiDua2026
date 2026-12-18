// TÓM TẮT MODULE Module_MaMay (tự sinh bằng công cụ quét Roslyn E:\25. TomTatModule, không sửa tay, chạy lại công cụ để cập nhật)
// Khai báo: Module_MaMay (static class)
// Được dùng ở 3 tệp: 1 form, 2 module.
//    Các form gọi: Form_CapKhoa
//    Các module gọi: Module_DinhDangKhoa, Module_TepKhoa
//
// 1. Hàm LayVanTay được gọi ở 2 tệp:
//    - Form_CapKhoa, trong hàm: DonTepDeNghi, GhiTepDeNghi, LayMaMay
//    - Module_TepKhoa, trong hàm: CaiKey, Nap
//
// 2. Hàm MaHienThi được gọi ở 2 tệp:
//    - Form_CapKhoa, trong hàm: LayMaMay
//    - Module_DinhDangKhoa, trong hàm: MoKey, TaoKey
// HẾT TÓM TẮT MODULE Module_MaMay
#nullable enable
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
namespace PhanMemThiDua2026
{
    /// <summary>
    /// MÃ MÁY — dùng để gắn tệp khóa với đúng một máy. Gồm TÊN MÁY + SỐ SÊ-RI của ổ đĩa cài Windows.
    /// Cố ý chỉ dùng cách đơn giản, vô hại: không đọc Registry, không đọc bảng phần cứng (SMBIOS), không WMI,
    /// không cần quyền quản trị, không ghi gì vào hệ thống (tránh bị phần mềm diệt virus nghi ngờ).
    /// Đổi tên máy, format / thay ổ đĩa cài Windows => mã máy đổi => phải xin cấp lại key.
    /// Tệp này được dự án công cụ cấp key biên dịch chung: sửa công thức là mọi key đã cấp hết hiệu lực.
    /// </summary>
    internal static class Module_MaMay
    {
        // Chỉ đọc thông tin ổ đĩa (cùng hàm mà lệnh "vol" của Windows dùng); .NET không có thuộc tính sẵn cho số sê-ri.
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GetVolumeInformationW(string duongDanGoc, StringBuilder? tenO, int doDaiTenO,
            out uint soSeri, out uint doDaiTenToiDa, out uint co, StringBuilder? heTep, int doDaiHeTep);

        // PBKDF2 làm việc dò ngược mã máy tốn công; chỉ tính 1 lần cho mỗi phiên.
        private const int SO_VONG = 100_000;
        private static byte[]? _vanTay;

        /// <summary>32 byte đặc trưng của máy. Đọc không được thì NÉM LỖI.</summary>
        public static byte[] LayVanTay()
        {
            if (_vanTay != null) return (byte[])_vanTay.Clone();
            string oHeThong = Path.GetPathRoot(Environment.SystemDirectory) ?? @"C:\";
            if (!GetVolumeInformationW(oHeThong, null, 0, out uint soSeri, out _, out _, null, 0))
                throw new InvalidOperationException("Không đọc được mã ổ đĩa của máy.");
            _vanTay = TinhVanTay(Environment.MachineName, soSeri);
            return (byte[])_vanTay.Clone();
        }

        internal static byte[] TinhVanTay(string tenMay, uint soSeriO) => Rfc2898DeriveBytes.Pbkdf2(
            Encoding.UTF8.GetBytes(tenMay.Trim().ToUpperInvariant() + "\n" + soSeriO.ToString("X8")),
            Encoding.ASCII.GetBytes("PMTD2026|VANTAY|2"), SO_VONG, HashAlgorithmName.SHA256, 32);

        /// <summary>Mã ngắn để người dùng đọc / đối chiếu qua điện thoại. Suy một chiều từ vân tay, không dùng để giải mã.</summary>
        public static string MaHienThi(byte[] vanTay)
        {
            byte[] nhan = Encoding.ASCII.GetBytes("PMTD2026|MAHIENTHI|1");
            byte[] gop = new byte[nhan.Length + vanTay.Length];
            nhan.CopyTo(gop, 0);
            vanTay.CopyTo(gop, nhan.Length);
            string h = Convert.ToHexString(SHA256.HashData(gop), 0, 8);
            return h[..4] + "-" + h.Substring(4, 4) + "-" + h.Substring(8, 4) + "-" + h.Substring(12, 4);
        }
    }
}
