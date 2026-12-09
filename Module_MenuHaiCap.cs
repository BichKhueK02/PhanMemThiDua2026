using Timer = System.Windows.Forms.Timer;
namespace PhanMemThiDua2026
{
    //TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026
    /// <summary>
    /// Kiểu dáng menu strip 2 cấp dùng chung cho vỏ Thi đua (Form3_1_ThiDua_Vo) và vỏ Khen thưởng (Form4_1_KhenThuong_Vo),
    /// cùng kiểu "tab" như Form2_1_PhanLoai_Vo: mục đang chọn chữ đậm + nền sáng.
    ///   Cấp 1: Năm hiện tại | Năm cũ.   Cấp 2: CBCS | Tập thể (mở cùng loại trang ở nhóm năm đang chọn).
    /// </summary>
    internal static class Module_MenuHaiCap
    {
        private static readonly Font _fontThuong = new("Segoe UI", 12F);
        private static readonly Font _fontDam = new("Segoe UI", 12F, FontStyle.Bold);
        private static readonly Color _mauNenCap1 = Color.FromArgb(192, 192, 255);
        private static readonly Color _mauNenCap2 = Color.FromArgb(214, 214, 255);
        /// <summary>Chữ tên mục menu của các form vỏ: xanh lá đậm (dùng chung cả 4 form vỏ).</summary>
        public static readonly Color MauChuXanhLa = Color.FromArgb(22, 128, 61);
        private static readonly Color _mauTabChon = Color.FromArgb(245, 243, 255);

        /// <summary>Đặt kiểu cho cả 2 thanh theo trang đang xem.</summary>
        public static void DatKieu(ToolStripMenuItem namHienTai, ToolStripMenuItem namCu,
                                   ToolStripMenuItem caNhan, ToolStripMenuItem tapThe,
                                   bool dangNamCu, bool dangTapThe)
        {
            Kieu(namHienTai, !dangNamCu, _mauNenCap1);
            Kieu(namCu, dangNamCu, _mauNenCap1);
            Kieu(caNhan, !dangTapThe, _mauNenCap2);
            Kieu(tapThe, dangTapThe, _mauNenCap2);
        }

        /// <summary>Thanh cấp 2 nhạt hơn cấp 1 để phân biệt 2 cấp.</summary>
        public static void TaoNenCap2(MenuStrip cap2) => cap2.BackColor = _mauNenCap2;

        /// <summary>Mục cấp 1 đứng riêng (vd Tra cứu quyết định): chữ đậm + nền sáng khi đang chọn.</summary>
        public static void DatKieuCap1(ToolStripMenuItem muc, bool chon) => Kieu(muc, chon, _mauNenCap1);

        private static void Kieu(ToolStripMenuItem muc, bool chon, Color mauNen)
        {
            muc.Font = chon ? _fontDam : _fontThuong;
            muc.ForeColor = MauChuXanhLa;
            muc.BackColor = chon ? _mauTabChon : mauNen;
        }
    }
}

// ════════════════════ Phần gộp từ Module_MenuHoverMo.cs (2026-12-09) ════════════════════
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
