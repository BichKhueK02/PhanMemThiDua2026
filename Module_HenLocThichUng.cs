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
