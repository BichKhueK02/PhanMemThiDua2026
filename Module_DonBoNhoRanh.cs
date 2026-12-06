using System.Diagnostics;

namespace PhanMemThiDua2026
{
    /// <summary>
    /// Trả bớt RAM khi người dùng ngừng thao tác: đo chạy thật cho thấy vùng nhớ quản lý có thể phình tới ~450 MB trong khi dữ liệu còn sống chỉ ~160 MB
    /// (rác chờ thế hệ 2 dọn). Khi RAM quản lý tăng thêm &gt; 150 MB so với lần dọn trước VÀ người dùng đã ngừng bấm phím/chuột ≥ 20 s,
    /// chạy 1 lượt GC thế hệ 2 CHẠY NỀN (blocking:false) - không dừng luồng giao diện, không nén, không đụng lúc đang thao tác.
    /// Chỉ dùng API .NET chuẩn (GC.Collect), không P/Invoke, không ghi đĩa.
    /// </summary>
    internal static class Module_DonBoNhoRanh
    {
        private const long NguongTangByte = 150L * 1024 * 1024;
        private const long NguongRanhMs = 20_000;
        private const int ChuKyKiemTraMs = 15_000;

        private static System.Windows.Forms.Timer? _nhip;
        private static long _lanBamCuoi = Environment.TickCount64;
        private static long _coSoByte;
        private static bool _daCaiBoLoc;

        /// <summary>Bắt tay vào việc theo dõi (gọi 1 lần trên luồng giao diện, ngay trước Application.Run).</summary>
        public static void BatDau()
        {
            if (_nhip != null) return;
            if (!_daCaiBoLoc) { Application.AddMessageFilter(new BoLocThaoTac()); _daCaiBoLoc = true; }
            _coSoByte = GC.GetTotalMemory(false);
            _nhip = new System.Windows.Forms.Timer { Interval = ChuKyKiemTraMs };
            _nhip.Tick += (_, _) => KiemTra();
            _nhip.Start();
        }

        private static void KiemTra()
        {
            try
            {
                if (Environment.TickCount64 - _lanBamCuoi < NguongRanhMs) return;
                long hien = GC.GetTotalMemory(false);
                if (hien - _coSoByte < NguongTangByte) return;
                GC.Collect(2, GCCollectionMode.Forced, blocking: false);
                // Lấy mốc mới sau khi lượt nền kịp chạy (không chờ ở đây để khỏi chặn giao diện)
                Task.Delay(5000).ContinueWith(_ => _coSoByte = GC.GetTotalMemory(false), TaskScheduler.Default);
            }
            catch { /* việc tối ưu phụ: lỗi thì bỏ qua */ }
        }

        private sealed class BoLocThaoTac : IMessageFilter
        {
            public bool PreFilterMessage(ref Message m)
            {
                // WM_KEYDOWN, WM_LBUTTONDOWN, WM_RBUTTONDOWN, WM_MOUSEWHEEL
                if (m.Msg == 0x0100 || m.Msg == 0x0201 || m.Msg == 0x0204 || m.Msg == 0x020A) _lanBamCuoi = Environment.TickCount64;
                return false;
            }
        }
    }
}
