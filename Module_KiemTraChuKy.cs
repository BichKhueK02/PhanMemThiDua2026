// TÓM TẮT MODULE Module_KiemTraChuKy (tự sinh bằng công cụ quét Roslyn E:\25. TomTatModule, không sửa tay, chạy lại công cụ để cập nhật)
// Khai báo: Module_KiemTraChuKy (static class)
// Được dùng ở 5 tệp: 2 form, 3 module.
//    Các form gọi: Form_CapKhoa, Form6_13_CaiDat_PhienBanVaLienHe
//    Các module gọi: Module_CapKhoaDichVu, Module_DatabaseBackup, Module_GiaoDien_6_14_CaiDat_GoCaiDat
//
// 1. Hàm KhoaVaKiemTraTepDiKem được gọi ở 3 tệp:
//    - Form_CapKhoa, trong hàm: TaoYeuCauVaCapTuDong
//    - Module_CapKhoaDichVu, trong hàm: KhoiChay
//    - Module_GiaoDien_6_14_CaiDat_GoCaiDat, trong hàm: KhoiChay
//
// 2. Hàm KiemTra được gọi ở 2 tệp:
//    - Form6_13_CaiDat_PhienBanVaLienHe, trong hàm: KiemTraChuKySo
//    - Module_DatabaseBackup, trong hàm: DocChungThu
//
// 3. Kiểu enum TrangThai được dùng ở 2 tệp:
//    - Form6_13_CaiDat_PhienBanVaLienHe, trong hàm: KiemTraChuKySo
//    - Module_DatabaseBackup, trong hàm: DocChungThu
//
// 4. Giá trị TrangThai.BiSua được dùng ở 2 tệp:
//    - Form6_13_CaiDat_PhienBanVaLienHe, trong hàm: KiemTraChuKySo
//    - Module_DatabaseBackup, trong hàm: DocChungThu
//
// 5. Giá trị TrangThai.ChuaKy được dùng ở 2 tệp:
//    - Form6_13_CaiDat_PhienBanVaLienHe, trong hàm: KiemTraChuKySo
//    - Module_DatabaseBackup, trong hàm: DocChungThu
//
// 6. Giá trị TrangThai.ChuaTinCay được dùng ở 2 tệp:
//    - Form6_13_CaiDat_PhienBanVaLienHe, trong hàm: KiemTraChuKySo
//    - Module_DatabaseBackup, trong hàm: DocChungThu
//
// 7. Giá trị TrangThai.DaThuHoi được dùng ở 2 tệp:
//    - Form6_13_CaiDat_PhienBanVaLienHe, trong hàm: KiemTraChuKySo
//    - Module_DatabaseBackup, trong hàm: DocChungThu
//
// 8. Giá trị TrangThai.HetHan được dùng ở 2 tệp:
//    - Form6_13_CaiDat_PhienBanVaLienHe, trong hàm: KiemTraChuKySo
//    - Module_DatabaseBackup, trong hàm: DocChungThu
//
// 9. Giá trị TrangThai.HopLe được dùng ở 2 tệp:
//    - Form6_13_CaiDat_PhienBanVaLienHe, trong hàm: KiemTraChuKySo
//    - Module_DatabaseBackup, trong hàm: DocChungThu
//
// 10. Giá trị TrangThai.KhacNguoiPhatHanh được dùng ở 2 tệp:
//    - Form6_13_CaiDat_PhienBanVaLienHe, trong hàm: KiemTraChuKySo
//    - Module_DatabaseBackup, trong hàm: DocChungThu
// HẾT TÓM TẮT MODULE Module_KiemTraChuKy
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;

namespace PhanMemThiDua2026
{
    /// <summary>
    /// Kiểm tra chữ ký số của tệp, hai lớp độc lập (chỉ đọc, không dùng mạng):
    /// 1) WinVerifyTrust: đối chiếu NỘI DUNG tệp với chữ ký, thuật toán, dấu thời gian.
    /// 2) Tự dựng chuỗi chứng thư tới GỐC ĐÃ GHIM (băm khóa công khai), mục dùng "ký mã", đối chiếu danh sách thu hồi đã cài trên máy.
    /// Lớp 2 không cần gốc nằm trong kho tin cậy của Windows. Lưu ý: tệp tự kiểm tra chính mình chỉ phát hiện được sửa đổi
    /// thông thường; bên kiểm tra độc lập (bộ cài, dịch vụ) mới là rào chắn thật.
    /// </summary>
    internal static class Module_KiemTraChuKy
    {
        internal enum TrangThai { HopLe, KhacNguoiPhatHanh, BiSua, ChuaKy, HetHan, ChuaTinCay, DaThuHoi, KhongHopLe }

        /// <summary>
        /// SHA-256 của khóa công khai các chứng thư gốc được tin (hex). Giá trị lấy từ KhoaKy\GhimKhoaGoc.txt của phần mềm ký số.
        /// Để dự phòng, có thể thêm khóa gốc kế tiếp để bản phát hành mới chấp nhận sẵn.
        /// </summary>
        private static readonly string[] GHIM_KHOA_GOC =
        {
            "E27A1B0CF4C63FE43F2871CA35D48EEEA3764EB8860FD4BA7593285CB9F0A69B"
        };

        internal static TrangThai KiemTra(string tep)
        {
            uint ma = XacMinhNoiDung(tep);
            switch (ma)
            {
                case 0x80096010: return TrangThai.BiSua;       // TRUST_E_BAD_DIGEST
                case 0x800B0100: return TrangThai.ChuaKy;      // TRUST_E_NOSIGNATURE
                case 0:                                        // hợp lệ theo Windows
                case 0x800B0101:                               // CERT_E_EXPIRED (không có dấu thời gian)
                case 0x800B0109:                               // CERT_E_UNTRUSTEDROOT: gốc chưa cài, lớp 2 quyết định
                case 0x800B010A:                               // CERT_E_CHAINING
                    TrangThai chuoi = KiemTraChuoi(tep);
                    if (chuoi != TrangThai.HopLe) return chuoi;
                    return ma == 0x800B0101 ? TrangThai.HetHan : TrangThai.HopLe;
                default: return TrangThai.KhongHopLe;
            }
        }

        /// <summary>
        /// Mở khóa đọc + kiểm tra chữ ký tệp .exe đi kèm (ServiceData, ServiceKey, trình gỡ) TRƯỚC khi chạy / trao khóa cho nó.
        /// Bản phát hành (phần mềm chính mang chữ ký của nhà phát triển): tệp đi kèm cũng phải do nhà phát triển ký và chưa bị sửa.
        /// Bản chưa ký (đang lập trình) thì bỏ qua. Trả null = từ chối, lý do ở <paramref name="loi"/>.
        /// Nơi gọi giữ luồng trả về tới khi Process.Start xong: trong lúc đó không ai thay được tệp vừa kiểm tra.
        /// </summary>
        internal static FileStream? KhoaVaKiemTraTepDiKem(string tep, out string loi)
            => KhoaVaKiemTraTepDiKem(tep, Environment.ProcessPath, out loi);

        internal static FileStream? KhoaVaKiemTraTepDiKem(string tep, string? tepChinh, out string loi)
        {
            loi = "";
            var khoa = new FileStream(tep, FileMode.Open, FileAccess.Read, FileShare.Read);
            try
            {
                if (string.IsNullOrEmpty(tepChinh) || KiemTraChuoi(tepChinh) is not (TrangThai.HopLe or TrangThai.DaThuHoi)) return khoa;
                TrangThai tt = KiemTra(tep);
                // Hết hạn chứng thư: nội dung và người ký vẫn đã được đối chiếu => phần mềm còn dùng được sau nhiều năm
                if (tt is TrangThai.HopLe or TrangThai.HetHan) return khoa;
                // Windows không xét được chữ ký (vd máy cũ thiếu gốc của dấu thời gian): phần mềm chính cũng vậy thì là do máy, không phải do tệp
                if (tt == TrangThai.KhongHopLe && KiemTraChuoi(tep) == TrangThai.HopLe && KiemTra(tepChinh) == TrangThai.KhongHopLe) return khoa;
                loi = "Tệp " + Path.GetFileName(tep) + " " + tt switch
                {
                    TrangThai.BiSua => "đã bị thay đổi sau khi ký số",
                    TrangThai.ChuaKy => "không có chữ ký số",
                    TrangThai.DaThuHoi => "dùng chứng thư đã bị thu hồi",
                    TrangThai.KhacNguoiPhatHanh => "không phải do nhà phát triển phần mềm ký",
                    _ => "có chữ ký số không hợp lệ"
                } + " nên không được chạy.\nHãy chép lại tệp này từ bộ cài gốc.";
                khoa.Dispose();
                return null;
            }
            catch { khoa.Dispose(); throw; }
        }

        private const string OID_KY_MA = "1.3.6.1.5.5.7.3.3";

        private static TrangThai KiemTraChuoi(string tep)
        {
            try
            {
                // SYSLIB0057 (.NET 9+): chưa có API thay thế để lấy chứng thư người ký Authenticode từ tệp exe => giữ nguyên.
#pragma warning disable SYSLIB0057
                using X509Certificate chungThuTho = X509Certificate.CreateFromSignedFile(tep);
#pragma warning restore SYSLIB0057
                using var nguoiKy = X509CertificateLoader.LoadCertificate(chungThuTho.GetRawCertData());   // giải phóng cả bản thô (trước đây rò 1 handle mỗi lần kiểm tra)
                X509Certificate2Collection dinhKem = DocChungThuDinhKem(tep);
                X509Certificate2? goc = null;
                foreach (X509Certificate2 c in dinhKem)
                    if (c.SubjectName.RawData.AsSpan().SequenceEqual(c.IssuerName.RawData)
                        && GHIM_KHOA_GOC.Contains(Convert.ToHexString(SHA256.HashData(c.PublicKey.ExportSubjectPublicKeyInfo())),
                            StringComparer.OrdinalIgnoreCase))
                    { goc = c; break; }
                if (goc == null) return TrangThai.KhacNguoiPhatHanh;

                using var chuoi = new X509Chain();
                chuoi.ChainPolicy.TrustMode = X509ChainTrustMode.CustomRootTrust;
                chuoi.ChainPolicy.CustomTrustStore.Add(goc);
                chuoi.ChainPolicy.ExtraStore.AddRange(dinhKem);
                chuoi.ChainPolicy.ApplicationPolicy.Add(new Oid(OID_KY_MA));
                chuoi.ChainPolicy.RevocationMode = X509RevocationMode.Offline;   // chỉ dùng danh sách thu hồi đã có trên máy
                chuoi.ChainPolicy.RevocationFlag = X509RevocationFlag.EntireChain;
                chuoi.Build(nguoiKy);
                foreach (X509ChainStatus tt in chuoi.ChainStatus)
                {
                    switch (tt.Status)
                    {
                        case X509ChainStatusFlags.NoError:
                        case X509ChainStatusFlags.NotTimeValid:            // thời hạn do WinVerifyTrust xét theo dấu thời gian
                        case X509ChainStatusFlags.RevocationStatusUnknown: // chưa cài danh sách thu hồi: không đủ căn cứ để từ chối
                        case X509ChainStatusFlags.OfflineRevocation:
                            continue;
                        case X509ChainStatusFlags.Revoked:
                            return TrangThai.DaThuHoi;
                        default:
                            return TrangThai.KhacNguoiPhatHanh;
                    }
                }
                int dem = chuoi.ChainElements.Count;
                return dem >= 3 && chuoi.ChainElements[dem - 1].Certificate.Thumbprint == goc.Thumbprint
                    ? TrangThai.HopLe : TrangThai.KhacNguoiPhatHanh;
            }
            catch (CryptographicException) { return TrangThai.KhacNguoiPhatHanh; }
        }

        // ---------- Windows ----------

        /// <summary>Mọi chứng thư nằm trong chữ ký của tệp (người ký, cấp phát, gốc).</summary>
        private static X509Certificate2Collection DocChungThuDinhKem(string tep)
        {
            IntPtr duongDan = Marshal.StringToHGlobalUni(tep);
            IntPtr kho = IntPtr.Zero, thongDiep = IntPtr.Zero;
            try
            {
                if (!CryptQueryObject(1 /*CERT_QUERY_OBJECT_FILE*/, duongDan, 0x400 /*PKCS7_SIGNED_EMBED*/, 14 /*mọi định dạng*/, 0,
                        out _, out _, out _, out kho, out thongDiep, IntPtr.Zero))
                    throw new CryptographicException(Marshal.GetLastWin32Error());
                var ketQua = new X509Certificate2Collection();
                using var khoNet = new X509Store(kho); // X509Store nhân đôi tay cầm, tay cầm gốc đóng ở finally
                foreach (X509Certificate2 c in khoNet.Certificates) ketQua.Add(c);
                return ketQua;
            }
            finally
            {
                if (thongDiep != IntPtr.Zero) CryptMsgClose(thongDiep);
                if (kho != IntPtr.Zero) CertCloseStore(kho, 0);
                Marshal.FreeHGlobal(duongDan);
            }
        }

        private static uint XacMinhNoiDung(string tep)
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
                    dwUIChoice = 2,              // WTD_UI_NONE
                    fdwRevocationChecks = 0,     // WTD_REVOKE_NONE: thu hồi do lớp 2 xét
                    dwUnionChoice = 1,           // WTD_CHOICE_FILE
                    pFile = thongTinTep,
                    dwProvFlags = 0x1000 | 0x10  // WTD_CACHE_ONLY_URL_RETRIEVAL | WTD_REVOCATION_CHECK_NONE: không dùng mạng
                };
                Guid hanhDong = new("00AAC56B-CD44-11d0-8CC2-00C04FC295EE"); // WINTRUST_ACTION_GENERIC_VERIFY_V2
                return unchecked((uint)WinVerifyTrust(new IntPtr(-1), ref hanhDong, ref duLieu));
            }
            finally
            {
                Marshal.FreeHGlobal(thongTinTep);
                Marshal.FreeHGlobal(duongDan);
            }
        }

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

        [DllImport("crypt32.dll", SetLastError = true)]
        private static extern bool CryptQueryObject(uint dwObjectType, IntPtr pvObject, uint dwExpectedContentTypeFlags,
            uint dwExpectedFormatTypeFlags, uint dwFlags, out uint pdwMsgAndCertEncodingType, out uint pdwContentType,
            out uint pdwFormatType, out IntPtr phCertStore, out IntPtr phMsg, IntPtr ppvContext);

        [DllImport("crypt32.dll")]
        private static extern bool CryptMsgClose(IntPtr hCryptMsg);

        [DllImport("crypt32.dll")]
        private static extern bool CertCloseStore(IntPtr hCertStore, uint dwFlags);
    }
}
