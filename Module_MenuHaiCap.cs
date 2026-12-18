// TÓM TẮT MODULE Module_MenuHaiCap (tự sinh bằng công cụ quét Roslyn E:\25. TomTatModule, không sửa tay, chạy lại công cụ để cập nhật)
// Khai báo: Module_MenuHaiCap (static class), Module_MenuHoverMo (static class)
// Được dùng ở 4 tệp: 4 form.
//    Các form gọi: Form2_1_PhanLoai_Vo, Form3_1_ThiDua_Vo, Form4_1_KhenThuong_Vo, Form5_1_BaNhat_Vo
//
// 1. Hàm ApDungKieuWeb được gọi ở 4 tệp:
//    - Form2_1_PhanLoai_Vo, trong hàm: khởi tạo
//    - Form3_1_ThiDua_Vo, trong hàm: khởi tạo
//    - Form4_1_KhenThuong_Vo, trong hàm: khởi tạo
//    - Form5_1_BaNhat_Vo, trong hàm: khởi tạo
//
// 2. Hàm DatKieu được gọi ở 2 tệp:
//    - Form3_1_ThiDua_Vo, trong hàm: CapNhatKieuMenu, khởi tạo
//    - Form4_1_KhenThuong_Vo, trong hàm: CapNhatKieuMenu
//
// 3. Hàm DatKieuCap1 được gọi ở 3 tệp:
//    - Form2_1_PhanLoai_Vo, trong hàm: CapNhatNhanTab
//    - Form3_1_ThiDua_Vo, trong hàm: CapNhatKieuMenu
//    - Form5_1_BaNhat_Vo, trong hàm: DatKieuMuc
//
// 4. Hàm Module_MenuHoverMo.Gan được gọi ở 4 tệp:
//    - Form2_1_PhanLoai_Vo, trong hàm: khởi tạo
//    - Form3_1_ThiDua_Vo, trong hàm: khởi tạo
//    - Form4_1_KhenThuong_Vo, trong hàm: khởi tạo
//    - Form5_1_BaNhat_Vo, trong hàm: khởi tạo
// HẾT TÓM TẮT MODULE Module_MenuHaiCap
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
        /// <summary>Chữ tab đang chọn / đang rê chuột: xanh lá đậm (dùng chung cả 4 form vỏ).</summary>
        public static readonly Color MauChuXanhLa = Color.FromArgb(22, 128, 61);
        private static readonly Color _mauChuThuong = Color.FromArgb(71, 85, 105);   // tab chưa chọn: xám đá, như thanh tab trang web
        private static readonly Color _nenCap1 = Color.White;
        private static readonly Color _nenCap2 = Color.FromArgb(247, 250, 248);
        private static readonly Color _vienThanh = Color.FromArgb(226, 232, 240);
        private static readonly Color _nenRe = Color.FromArgb(241, 245, 249);
        private static readonly Color _nenTabChon = Color.FromArgb(240, 253, 244);
        private static readonly Color _nenNutChon = Color.FromArgb(220, 252, 231);
        private static readonly Color _vienNutChon = Color.FromArgb(134, 239, 172);
        private static readonly BoVeTabWeb _veCap1 = new(false);
        private static readonly BoVeTabWeb _veCap2 = new(true);

        /// <summary>Đặt kiểu cho cả 2 thanh theo trang đang xem.</summary>
        public static void DatKieu(ToolStripMenuItem namHienTai, ToolStripMenuItem namCu,
                                   ToolStripMenuItem caNhan, ToolStripMenuItem tapThe,
                                   bool dangNamCu, bool dangTapThe)
        {
            Kieu(namHienTai, !dangNamCu);
            Kieu(namCu, dangNamCu);
            Kieu(caNhan, !dangTapThe);
            Kieu(tapThe, dangTapThe);
            DatNhanCha(caNhan.Owner, dangNamCu ? "Năm cũ" : "Năm hiện tại");
        }

        private const string TagNhanCha = "NhanCha";
        private static readonly Font _fontNhan = new("Segoe UI", 10.5F);
        private static readonly Color _mauNhan = Color.FromArgb(148, 163, 184);   // xám nhạt: chỉ để biết đang ở nhóm nào, không bấm được

        /// <summary>
        /// Nhãn mờ đầu thanh cấp 2 (vd "Năm cũ ›") cho người dùng biết các nút CBCS | Tập thể đang lọc trong nhóm nào.
        /// Thanh cấp 2 đứng yên sát trái, không dịch theo tab cấp 1: vị trí nút luôn cố định, dễ nhớ tay.
        /// </summary>
        private static void DatNhanCha(ToolStrip? cap2, string nhom)
        {
            if (cap2 == null || cap2.IsDisposed) return;
            ToolStripLabel? nhan = null;
            foreach (ToolStripItem it in cap2.Items)
                if (it is ToolStripLabel l && Equals(l.Tag, TagNhanCha)) { nhan = l; break; }
            if (nhan == null)
            {
                nhan = new ToolStripLabel { Tag = TagNhanCha, Font = _fontNhan, ForeColor = _mauNhan };
                KieuNhan(nhan, cap2.DeviceDpi / 96f);
                cap2.Items.Insert(0, nhan);
            }
            nhan.Text = nhom + "  ›";
        }

        // Lề trái nhãn = lề chữ của tab cấp 1 phía trên: chữ nhãn thẳng hàng chữ tab đầu tiên
        private static void KieuNhan(ToolStripLabel nhan, float s)
        {
            int P(int v) => (int)Math.Round(v * s);
            nhan.Padding = new Padding(P(14), 0, P(4), 0);
            nhan.Margin = new Padding(0, 0, P(4), 0);
        }

        /// <summary>Mục đứng riêng (vd Tra cứu quyết định, tab Ba nhất): chữ đậm + gạch chân/nền khi đang chọn.</summary>
        public static void DatKieuCap1(ToolStripMenuItem muc, bool chon) => Kieu(muc, chon);

        // Mục đang chọn được nhận biết bằng chữ đậm (bộ vẽ và Module_MenuHoverMo cùng dựa vào đó)
        private static void Kieu(ToolStripMenuItem muc, bool chon)
        {
            muc.Font = chon ? _fontDam : _fontThuong;
            muc.ForeColor = chon ? MauChuXanhLa : _mauChuThuong;
        }

        /// <summary>
        /// Đổi thanh menu của form vỏ sang kiểu tab web: bỏ các mục "|" ngăn cách, cấp 1 là tab gạch chân,
        /// cấp 2 là nút bo tròn (pill). Chỉ đổi cách vẽ + khoảng cách, không đụng sự kiện bấm của mục menu.
        /// </summary>
        public static void ApDungKieuWeb(MenuStrip? cap1, MenuStrip? cap2 = null)
        {
            if (cap1 != null) KieuThanh(cap1, false);
            if (cap2 != null) KieuThanh(cap2, true);
        }

        private static void KieuThanh(MenuStrip t, bool cap2)
        {
            float s = t.DeviceDpi / 96f;
            int P(int v) => (int)Math.Round(v * s);
            t.SuspendLayout();
            try
            {
                t.Renderer = cap2 ? _veCap2 : _veCap1;
                t.BackColor = cap2 ? _nenCap2 : _nenCap1;
                t.Padding = cap2 ? new Padding(P(10), P(3), P(10), P(3)) : new Padding(P(10), P(2), P(10), 0);
                foreach (ToolStripItem it in t.Items)
                {
                    if (it.Text == "|") { it.Available = false; continue; }   // vạch "|" cũ: thay bằng khoảng cách giữa các tab
                    if (it is ToolStripLabel nhan && Equals(nhan.Tag, TagNhanCha)) { KieuNhan(nhan, s); continue; }
                    it.Padding = cap2 ? new Padding(P(12), P(1), P(12), P(1)) : new Padding(P(14), P(3), P(14), P(5));
                    it.Margin = cap2 ? new Padding(0, 0, P(6), 0) : new Padding(0, 0, P(4), 0);
                }
            }
            finally { t.ResumeLayout(true); }
        }

        /// <summary>Vẽ thanh menu form vỏ kiểu tab web. Mục đang chọn = mục có chữ đậm.</summary>
        private sealed class BoVeTabWeb : ToolStripProfessionalRenderer
        {
            private readonly bool _cap2;
            public BoVeTabWeb(bool cap2) { _cap2 = cap2; RoundedEdges = false; }

            protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
            {
                using var b = new SolidBrush(_cap2 ? _nenCap2 : _nenCap1);
                e.Graphics.FillRectangle(b, e.AffectedBounds);
            }

            // Một đường kẻ mảnh dưới đáy thanh (tab chọn đè gạch chân xanh lên đường này)
            protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
            {
                Rectangle r = e.ToolStrip.ClientRectangle;
                using var p = new Pen(_vienThanh);
                e.Graphics.DrawLine(p, r.Left, r.Bottom - 1, r.Right, r.Bottom - 1);
            }

            protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
            {
                var it = e.Item;
                bool chon = it.Font.Bold;
                bool re = it.Enabled && (it.Selected || it.Pressed);
                if (!chon && !re) return;
                var g = e.Graphics;
                float s = (it.Owner?.DeviceDpi ?? 96) / 96f;
                var r = new RectangleF(0, 0, it.Width, it.Height);
                var cu = g.SmoothingMode;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                try
                {
                    if (_cap2)
                    {
                        // Nút bo tròn: chọn = nền xanh nhạt + viền xanh; rê chuột = nền xám nhạt
                        var rr = new RectangleF(r.X + 0.5f, r.Y + 0.5f, r.Width - 1.5f, r.Height - 1.5f);
                        using var path = Module_HinhVe.BoGocBanKinhThuc(rr, Math.Min(rr.Height / 2f, 14f * s));
                        using var b = new SolidBrush(chon ? _nenNutChon : _nenRe);
                        g.FillPath(b, path);
                        if (chon) { using var p = new Pen(_vienNutChon, Math.Max(1f, s)); g.DrawPath(p, path); }
                        return;
                    }
                    // Tab: nền nhạt bo góc trên + (khi chọn) gạch chân xanh 3 px sát đáy thanh
                    float bk = 6f * s;
                    var nen = new RectangleF(r.X, r.Y + 2f * s, r.Width, r.Height - 2f * s + bk);
                    var trangThai = g.Save();
                    g.IntersectClip(r);   // cắt bỏ 2 góc bo dưới: tab chỉ bo góc trên
                    using (var path = Module_HinhVe.BoGocBanKinhThuc(nen, bk))
                    using (var b = new SolidBrush(chon ? _nenTabChon : _nenRe))
                        g.FillPath(b, path);
                    g.Restore(trangThai);
                    if (chon)
                    {
                        float day = Math.Max(2f, 3f * s);
                        using var path = Module_HinhVe.BoGocBanKinhThuc(new RectangleF(r.X + 4f * s, r.Bottom - day, r.Width - 8f * s, day), day / 2f);
                        using var b = new SolidBrush(MauChuXanhLa);
                        g.FillPath(b, path);
                    }
                }
                finally { g.SmoothingMode = cu; }
            }

            protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
            {
                if (e.Item is ToolStripLabel && Equals(e.Item.Tag, TagNhanCha))
                {
                    e.TextColor = _mauNhan;
                    base.OnRenderItemText(e);
                    return;
                }
                bool re = e.Item.Enabled && (e.Item.Selected || e.Item.Pressed);
                e.TextColor = e.Item.Font.Bold || re ? MauChuXanhLa : _mauChuThuong;
                base.OnRenderItemText(e);
            }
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
