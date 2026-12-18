// TÓM TẮT MODULE Module_HenLocThichUng (tự sinh bằng công cụ quét Roslyn E:\25. TomTatModule, không sửa tay, chạy lại công cụ để cập nhật)
// Khai báo: Module_HenLocThichUng (static class)
// Được dùng ở 10 tệp: 10 form.
//    Các form gọi: Form2_2_PhanLoai_DanhSach, Form2_3_PhanLoai_NhapCBCS, Form2_9_PhanLoai_TrungTen, Form2_10_PhanLoai_CBCSTrongDienQuanLy,
//       Form3_2_ThiDua_CaNhan, Form3_4_ThiDua_CaNhanNamCu, Form4_2_KhenThuong_CaNhan, Form4_4_KhenThuong_CaNhanNamCu, Form5_2_BaNhat_QuanLy,
//       Form5_3_BaNhat_SoVang
//
// 1. Hàm Chay được gọi ở 9 tệp:
//    - Form2_2_PhanLoai_DanhSach, trong hàm: TimerLocDuLieu_Tick
//    - Form2_3_PhanLoai_NhapCBCS, trong hàm: GanSuKienToanCuc
//    - Form2_9_PhanLoai_TrungTen, trong hàm: khởi tạo
//    - Form2_10_PhanLoai_CBCSTrongDienQuanLy, trong hàm: SearchTimer_Tick
//    - Form3_4_ThiDua_CaNhanNamCu, trong hàm: Form3_4_ThiDua_CaNhanNamCu_Load
//    - Form4_2_KhenThuong_CaNhan, trong hàm: TimKiemTimer_Tick
//    - Form4_4_KhenThuong_CaNhanNamCu, trong hàm: TimKiemTimer_Tick
//    - Form5_2_BaNhat_QuanLy, trong hàm: KhoiDongLocTre
//    - Form5_3_BaNhat_SoVang, trong hàm: KhoiDongLocTre
//
// 2. Hàm ChayAsync được gọi ở 1 tệp:
//    - Form3_2_ThiDua_CaNhan, trong hàm: DinhDangDataGirdView_HienThi
//
// 3. Hằng ChoBanDauMs được dùng ở 10 tệp:
//    - Form2_2_PhanLoai_DanhSach, trong hàm: khởi tạo
//    - Form2_3_PhanLoai_NhapCBCS, trong hàm: GanSuKienToanCuc
//    - Form2_9_PhanLoai_TrungTen, trong hàm: _searchTimer
//    - Form2_10_PhanLoai_CBCSTrongDienQuanLy, trong hàm: InitSearchTimer
//    - Form3_2_ThiDua_CaNhan, trong hàm: DinhDangDataGirdView_HienThi
//    - Form3_4_ThiDua_CaNhanNamCu, trong hàm: Form3_4_ThiDua_CaNhanNamCu_Load
//    - Form4_2_KhenThuong_CaNhan, trong hàm: KhoiTaoTimerTimKiem
//    - Form4_4_KhenThuong_CaNhanNamCu, trong hàm: KhoiTaoTimerTimKiem
//    - Form5_2_BaNhat_QuanLy, trong hàm: KhoiDongLocTre
//    - Form5_3_BaNhat_SoVang, trong hàm: KhoiDongLocTre
// HẾT TÓM TẮT MODULE Module_HenLocThichUng
///Phiên bản 1 – Hẹn lọc khi gõ ô tìm kiếm, tự chỉnh thời gian chờ theo thời gian lọc + vẽ lại lưới đo thật trên máy
///
using System.Diagnostics;
namespace PhanMemThiDua2026
{
    /// <summary>
    /// Hẹn lọc khi gõ ô tìm kiếm (thay cho thời gian chờ cố định 150–300 ms sau phím cuối).
    /// Mỗi lần lọc đo thời gian từ lúc bắt đầu lọc tới lúc luồng giao diện RẢNH trở lại (Application.Idle: đã vẽ lại lưới xong),
    /// rồi đặt thời gian chờ cho lần gõ sau = thời gian đó + 40 ms, trong khoảng 60–250 ms (chờ lâu hơn một lượt lọc là đủ để
    /// không lọc chồng khi gõ nhanh; ×3 như bản đề xuất ban đầu làm trang 10.000 người (lọc + vẽ ~64 ms) chờ 250 ms, chậm hơn bản cũ):
    ///   • lọc + vẽ nhanh (lưới ảo, vài chục ms) => chờ ~60–110 ms: gõ tới đâu lưới lọc tới đó, như ô tìm kiếm trên web;
    ///   • máy yếu / dữ liệu lớn => chờ dài dần tới 250 ms, không lọc lại sau từng phím (không bao giờ chậm hơn bản cũ).
    /// Không đổi kết quả lọc, chỉ đổi lúc gọi. Mọi hàm chạy trên luồng giao diện (Tick của System.Windows.Forms.Timer).
    /// </summary>
    internal static class Module_HenLocThichUng
    {
        /// <summary>Thời gian chờ lần gõ đầu tiên (chưa đo được lần lọc nào).</summary>
        internal const int ChoBanDauMs = 80;
        private const int ChoToiThieuMs = 60;
        private const int ChoToiDaMs = 250;
        /// <summary>Chạy hàm lọc đồng bộ, đo (lọc + vẽ lại) rồi đặt thời gian chờ cho lần gõ sau.</summary>
        internal static void Chay(System.Windows.Forms.Timer? hen, Action loc)
        {
            long batDau = Stopwatch.GetTimestamp();
            try { loc(); }
            finally { DoKhiRanh(hen, batDau); }
        }
        /// <summary>Bản cho hàm lọc bất đồng bộ (lọc ở luồng nền rồi về lưới).</summary>
        internal static async Task ChayAsync(System.Windows.Forms.Timer? hen, Func<Task> loc)
        {
            long batDau = Stopwatch.GetTimestamp();
            try { await loc(); }
            finally { DoKhiRanh(hen, batDau); }
        }
        // Application.Idle chỉ bắn khi hàng đợi thông điệp đã hết, kể cả WM_PAINT => thời gian đo gồm cả lần vẽ lại lưới sau khi lọc
        private static void DoKhiRanh(System.Windows.Forms.Timer? hen, long batDau)
        {
            if (hen == null) return;
            EventHandler? xuLy = null;
            xuLy = (s, e) =>
            {
                Application.Idle -= xuLy;
                DatCho(hen, Stopwatch.GetElapsedTime(batDau).TotalMilliseconds);
            };
            Application.Idle += xuLy;
        }
        private static void DatCho(System.Windows.Forms.Timer hen, double ms)
        {
            try
            {
                int cho = (int)Math.Clamp(ms + 40, ChoToiThieuMs, ChoToiDaMs);
                Module_DoHieuNang.Moc($"Hẹn lọc: lọc + vẽ {ms:0} ms, đang chờ {hen.Interval} ms -> lần gõ sau chờ {cho} ms");
                // Đổi Interval lúc timer đang chạy sẽ đếm lại từ đầu: chỉ đổi khi đã dừng (người dùng chưa gõ tiếp) và lệch đáng kể
                if (!hen.Enabled && Math.Abs(hen.Interval - cho) >= 10) hen.Interval = cho;
            }
            catch (ObjectDisposedException) { }
        }
    }
}
