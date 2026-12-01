using System.Runtime.CompilerServices;
using PhanMemThiDua2026;

namespace PhanMemThiDua2026.Tests
{
    /// <summary>
    /// Kiểm thử mã hóa bằng khóa GIẢ, nạp thẳng vào bộ nhớ trước mọi bài kiểm thử: bản build không còn chép khóa thật,
    /// và kiểm thử không cần máy được cấp key.
    /// </summary>
    internal static class Module_KhoaGiaKiemThu
    {
        [ModuleInitializer]
        internal static void NapKhoaGia()
        {
            Module_DanduongGPS.ToiCanChuIVMeoCam1 = "iv-gia-1";
            Module_DanduongGPS.ToiCanChuIVMeoCam2 = "iv-gia-2";
            Module_DanduongGPS.ToiYeuMeoCam1 = "khoa-gia-kiem-thu-1";
            Module_DanduongGPS.ToiYeuMeoCam2 = "khoa-gia-kiem-thu-2";
            // Cờ "đã nạp": để các lời gọi nạp khóa trong mã không đi đọc tệp key
            Module_DanduongGPS.ToiCanChuIVMeoCam2_KeyMaHoa = "gia";
            Module_DanduongGPS.ToiYeuMeoCam1_KeyMaHoa = "gia";
            Module_DanduongGPS.ToiYeuMeoCam2_KeyMaHoa = "gia";
            Module_DanduongGPS.ToiCanChuIVMeoCam1_KeyMaHoa = "gia";
        }
    }
}
