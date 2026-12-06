using Timer = System.Windows.Forms.Timer;

namespace PhanMemThiDua2026
{
    //TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026
    /// <summary>
    /// Rê chuột lên mục cấp 1 của MenuStrip trong các form vỏ (Form2_1/3_1/4_1/5_1) thì tự mở mục đó, không cần bấm.
    /// Chống khựng: chờ ~140 ms mà chuột vẫn nằm trên mục mới mở (lướt ngang qua không kích hoạt);
    /// mục đang chọn (chữ đậm) bỏ qua; mỗi lần rê chỉ mở 1 lần, phải rời mục rồi vào lại mới mở tiếp;
    /// sau khi mở nghỉ ~350 ms để trang kịp dựng; chỉ chạy khi cửa sổ đang hoạt động và không có phím chuột đang giữ.
    /// Dùng 1 Timer cho mỗi thanh menu, không cấp phát thêm khi rê chuột.
    /// </summary>
    internal static class Module_MenuHoverMo
    {
        private const int ChoRe_ms = 140;
        private const int NghiSauKhiMo_ms = 350;

        public static void Gan(params MenuStrip[] thanh)
        {
            foreach (var t in thanh) if (t != null) GanMot(t);
        }

        private static void GanMot(MenuStrip thanh)
        {
            var timer = new Timer { Interval = ChoRe_ms };
            ToolStripItem? dangCho = null;
            ToolStripItem? daMo = null;       // mục vừa mở: chưa rời thì không mở lại
            long khoaDen = 0;

            timer.Tick += (s, e) =>
            {
                timer.Stop();
                var muc = dangCho;
                dangCho = null;
                if (muc == null || muc.IsDisposed || !muc.Selected && !muc.Pressed && !muc.Bounds.Contains(thanh.PointToClient(Cursor.Position))) return;
                if (!muc.Enabled || !muc.Visible || muc.Font.Bold) return;
                var form = thanh.FindForm();
                if (form == null || form.IsDisposed || !form.Visible || Form.ActiveForm == null) return;
                if (Control.MouseButtons != MouseButtons.None) return;
                if (Environment.TickCount64 < khoaDen) return;
                daMo = muc;
                khoaDen = Environment.TickCount64 + NghiSauKhiMo_ms;
                // Để thanh menu vẽ xong nền "đang rê" rồi mới mở trang: tránh cảm giác đứng hình ở khung đầu
                if (muc is ToolStripMenuItem mi && thanh.IsHandleCreated)
                    thanh.BeginInvoke(new Action(() => { if (!mi.IsDisposed && !mi.Font.Bold) mi.PerformClick(); }));
            };

            void Vao(object? s, EventArgs e)
            {
                if (s is not ToolStripMenuItem mi || mi.Text == "|" || mi.Font.Bold || ReferenceEquals(mi, daMo)) return;
                dangCho = mi;
                timer.Stop();
                timer.Start();
            }
            void Ra(object? s, EventArgs e)
            {
                if (ReferenceEquals(s, dangCho)) { dangCho = null; timer.Stop(); }
                if (ReferenceEquals(s, daMo)) daMo = null;
            }

            foreach (ToolStripItem it in thanh.Items)
            {
                if (it is not ToolStripMenuItem) continue;
                it.MouseEnter += Vao;
                it.MouseLeave += Ra;
            }
            thanh.Disposed += (s, e) => timer.Dispose();
        }
    }
}
