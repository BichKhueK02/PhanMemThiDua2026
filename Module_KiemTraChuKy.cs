using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
namespace PhanMemThiDua2026
{
    /// <summary>
    /// Kiểm tra chữ ký số của tệp bằng chức năng có sẵn của Windows (WinVerifyTrust): đối chiếu cả NỘI DUNG tệp,
    /// chữ ký, chuỗi chứng thư và dấu thời gian. Chỉ đọc, không truy cập mạng.
    /// </summary>
    internal static class Module_KiemTraChuKy
    {
        internal enum TrangThai { HopLe, KhacNguoiPhatHanh, BiSua, ChuaKy, HetHan, ChuaTinCay, KhongHopLe }

        /// <summary>Dấu vân tay chứng thư gốc của nhà phát triển (đổi chứng thư gốc thì sửa ở đây).</summary>
        private const string VAN_TAY_GOC = "6233909F95EBC700DFF60BC788E57EFD037AA133";

        internal static TrangThai KiemTra(string tep)
        {
            uint ma = XacMinh(tep);
            return ma switch
            {
                0 => DungChungThuGoc(tep) ? TrangThai.HopLe : TrangThai.KhacNguoiPhatHanh,
                0x80096010 => TrangThai.BiSua,          // TRUST_E_BAD_DIGEST
                0x800B0100 => TrangThai.ChuaKy,         // TRUST_E_NOSIGNATURE
                0x800B0101 => TrangThai.HetHan,         // CERT_E_EXPIRED
                0x800B0109 or 0x800B010A => TrangThai.ChuaTinCay, // CERT_E_UNTRUSTEDROOT, CERT_E_CHAINING
                _ => TrangThai.KhongHopLe
            };
        }

        /// <summary>Chỉ gọi khi Windows đã tin chữ ký, nên chứng thư gốc chắc chắn có trong kho của máy.</summary>
        private static bool DungChungThuGoc(string tep)
        {
            using var chungThu = new X509Certificate2(X509Certificate.CreateFromSignedFile(tep));
            using var chuoi = new X509Chain();
            chuoi.ChainPolicy.RevocationMode = X509RevocationMode.NoCheck;
            chuoi.Build(chungThu); // chứng thư ký quá hạn vẫn dựng được chuỗi (hạn đã do WinVerifyTrust xét)
            int soMucXich = chuoi.ChainElements.Count;
            return soMucXich > 0 && string.Equals(chuoi.ChainElements[soMucXich - 1].Certificate.Thumbprint,
                VAN_TAY_GOC, StringComparison.OrdinalIgnoreCase);
        }

        private static uint XacMinh(string tep)
        {
            IntPtr duongDan = Marshal.StringToHGlobalUni(tep);
            IntPtr thongTinTep = Marshal.AllocHGlobal(Marshal.SizeOf<WINTRUST_FILE_INFO>());
            try
            {
                Marshal.StructureToPtr(new WINTRUST_FILE_INFO
                {
                    cbStruct = (uint)Marshal.SizeOf<WINTRUST_FILE_INFO>(),
                    pcwszFilePath = duongDan
                }, thongTinTep, false);
                var duLieu = new WINTRUST_DATA
                {
                    cbStruct = (uint)Marshal.SizeOf<WINTRUST_DATA>(),
                    dwUIChoice = KHONG_HIEN_GIAO_DIEN,
                    dwUnionChoice = DOI_TUONG_LA_TEP,
                    pFile = thongTinTep,
                    dwProvFlags = CHI_DUNG_BO_NHO_DEM
                };
                Guid hanhDong = new("00AAC56B-CD44-11d0-8CC2-00C04FC295EE"); // WINTRUST_ACTION_GENERIC_VERIFY_V2
                // dwStateAction = 0: Windows không giữ trạng thái, không cần gọi đóng
                return unchecked((uint)WinVerifyTrust(new IntPtr(-1), ref hanhDong, ref duLieu));
            }
            finally
            {
                Marshal.FreeHGlobal(thongTinTep);
                Marshal.FreeHGlobal(duongDan);
            }
        }

        private const uint KHONG_HIEN_GIAO_DIEN = 2;       // WTD_UI_NONE
        private const uint DOI_TUONG_LA_TEP = 1;           // WTD_CHOICE_FILE
        private const uint CHI_DUNG_BO_NHO_DEM = 0x1000;   // WTD_CACHE_ONLY_URL_RETRIEVAL

        [StructLayout(LayoutKind.Sequential)]
        private struct WINTRUST_FILE_INFO
        {
            public uint cbStruct; public IntPtr pcwszFilePath; public IntPtr hFile; public IntPtr pgKnownSubject;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct WINTRUST_DATA
        {
            public uint cbStruct; public IntPtr pPolicyCallbackData; public IntPtr pSIPClientData; public uint dwUIChoice;
            public uint fdwRevocationChecks; public uint dwUnionChoice; public IntPtr pFile; public uint dwStateAction;
            public IntPtr hWVTStateData; public IntPtr pwszURLReference; public uint dwProvFlags; public uint dwUIContext;
            public IntPtr pSignatureSettings;
        }

        [DllImport("wintrust.dll")]
        private static extern int WinVerifyTrust(IntPtr hwnd, ref Guid pgActionID, ref WINTRUST_DATA pWVTData);
    }
}
