// TÓM TẮT MODULE Module_Sidebar (tự sinh bằng công cụ quét Roslyn E:\25. TomTatModule, không sửa tay, chạy lại công cụ để cập nhật)
// Khai báo: Module_SidebarHienDai (static class), Module_SidebarCoDien (static class), Module_TuDongThuGonMenu (static class), Module_NenTreXanh (static class)
// Được dùng ở 3 tệp: 3 form.
//    Các form gọi: Form1_1_HeThong_DangNhap, Form1_5_HeThong_KhungChinh, Form6_1_CaiDat_TrangChinh
//
// 1. Biến Module_SidebarCoDien.ChuThuong được dùng ở 1 tệp:
//    - Form1_5_HeThong_KhungChinh, trong hàm: khởi tạo
//
// 2. Hàm Module_SidebarCoDien.DatTrangThai được gọi ở 1 tệp:
//    - Form1_5_HeThong_KhungChinh, trong hàm: ApplyHighlightColor, ResetKryptonButton
//
// 3. Hàm Module_SidebarCoDien.KhoiTao được gọi ở 1 tệp:
//    - Form1_5_HeThong_KhungChinh, trong hàm: khởi tạo
//
// 4. Lớp Module_SidebarHienDai được dùng ở 1 tệp:
//    - Form1_1_HeThong_DangNhap, trong hàm: khởi tạo
//
// 5. Hàm Module_SidebarHienDai.ApDungChuDe được gọi ở 1 tệp:
//    - Form1_5_HeThong_KhungChinh, trong hàm: ApDungMauMenu
//
// 6. Hàm Module_SidebarHienDai.CapNhatTheoDpi được gọi ở 1 tệp:
//    - Form1_5_HeThong_KhungChinh, trong hàm: DongBoSidebarTheoDpi, KhoiTaoDuLieuNguoiDung
//
// 7. Thuộc tính Module_SidebarHienDai.DanhSachMau được dùng ở 1 tệp:
//    - Form6_1_CaiDat_TrangChinh, trong hàm: ApCauHinhChung
//
// 8. Hàm Module_SidebarHienDai.DatChuDe được gọi ở 1 tệp:
//    - Form1_5_HeThong_KhungChinh, trong hàm: khởi tạo
//
// 9. Hàm Module_SidebarHienDai.DatNguoiDung được gọi ở 1 tệp:
//    - Form1_5_HeThong_KhungChinh, trong hàm: KhoiTaoDuLieuNguoiDung
//
// 10. Hàm Module_SidebarHienDai.DatThuGon được gọi ở 1 tệp:
//    - Form1_5_HeThong_KhungChinh, trong hàm: DoiRongMenuNgay
//
// 11. Hàm Module_SidebarHienDai.DatTrangThai được gọi ở 1 tệp:
//    - Form1_5_HeThong_KhungChinh, trong hàm: ApplyHighlightColor, ResetKryptonButton
//
// 12. Hàm Module_SidebarHienDai.KhoiTao được gọi ở 1 tệp:
//    - Form1_5_HeThong_KhungChinh, trong hàm: khởi tạo
//
// 13. Hàm Module_SidebarHienDai.KhoiTaoThanhTren được gọi ở 1 tệp:
//    - Form1_5_HeThong_KhungChinh, trong hàm: khởi tạo
//
// 14. Hàm Module_SidebarHienDai.MauTieuDe được gọi ở 1 tệp:
//    - Form1_5_HeThong_KhungChinh, trong hàm: TuDongDoiMauLabelTieuDe
//
// 15. Biến Module_SidebarHienDai.NenNoiDung được dùng ở 1 tệp:
//    - Form1_5_HeThong_KhungChinh, trong hàm: khởi tạo
//
// 16. Hàm Module_SidebarHienDai.RongDayDu được gọi ở 1 tệp:
//    - Form1_5_HeThong_KhungChinh, trong hàm: DongBoSidebarTheoDpi, KhoiTaoDuLieuNguoiDung
//
// 17. Hàm Module_SidebarHienDai.RongThuGon được gọi ở 1 tệp:
//    - Form1_5_HeThong_KhungChinh, trong hàm: DongBoSidebarTheoDpi, KhoiTaoDuLieuNguoiDung, khởi tạo
//
// 18. Hàm Module_TuDongThuGonMenu.Doc được gọi ở 1 tệp:
//    - Form1_5_HeThong_KhungChinh, trong hàm: DocThongTinKhoiDongNen
//
// 19. Hàm Module_TuDongThuGonMenu.Ghi được gọi ở 1 tệp:
//    - Form1_5_HeThong_KhungChinh, trong hàm: checkBox1_TuDongAnMenu_CheckedChanged
// HẾT TÓM TẮT MODULE Module_Sidebar
// Tệp gộp (2026-11-30) từ 3 module: Module_SidebarHienDai, Module_SidebarCoDien, Module_TuDongThuGonMenu. Mỗi phần sau phần đầu bắt đầu bằng dòng "═══ Phần gộp từ ...".
using System.Drawing.Drawing2D;
using System.Runtime.CompilerServices;
using Krypton.Toolkit;
using System.Diagnostics;
using Microsoft.Data.Sqlite;
using System.Drawing.Imaging;
namespace PhanMemThiDua2026
{
    /// <summary>
    /// Giao diện chính (Form1_5_HeThong_KhungChinh) kiểu dashboard web hiện đại:
    ///  - Sidebar nền tím than đậm, mục menu dạng viên bo tròn, hover sáng, mục đang chọn tím nổi chữ trắng.
    ///  - Thu gọn = thanh icon hẹp (chỉ còn biểu tượng + chú thích khi rê chuột) thay vì ẩn hẳn.
    ///  - Nút Thoát tách xuống đáy sidebar, có đường kẻ phân cách.
    ///  - Thanh trên trắng, kẻ mảnh phía dưới; tiêu đề trang bên trái; "chip" người dùng có avatar chữ viết tắt bên phải.
    /// Chỉ đổi kiểu hiển thị lúc chạy: KHÔNG đổi tên / thứ tự / sự kiện của control trong Designer.
    /// </summary>
    internal static class Module_SidebarHienDai
    {
        //TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026
        // ===== Bảng màu (đồng bộ tông tím của Trang chủ Form1_6_HeThong_TrangChu) =====
        public static Color Nen = Color.FromArgb(27, 24, 54);              // nền sidebar
        public static Color ChuThuong = Color.FromArgb(190, 184, 228);     // chữ mục thường
        public static Color ChuMo = Color.FromArgb(132, 125, 178);         // chữ phụ (ô "Tự động thu gọn")
        public static Color DuongKe = Color.FromArgb(52, 47, 92);
        public static Color Hover = Color.FromArgb(46, 41, 88);
        public static Color Pressed = Color.FromArgb(58, 52, 108);
        public static Color Active = Color.FromArgb(124, 58, 237);         // viên đang chọn
        public static Color ActiveHover = Color.FromArgb(139, 92, 246);
        public static Color ActivePressed = Color.FromArgb(109, 40, 217);
        public static Color ChuActive = Color.White;
        public static Color ThoatHover = Color.FromArgb(225, 29, 72);
        public static Color ThoatPressed = Color.FromArgb(190, 18, 60);
        // Thanh trên + vùng nội dung
        public static Color NenNoiDung = Color.FromArgb(244, 246, 250);
        public static Color NenThanhTren = Color.White;
        public static Color VienThanhTren = Color.FromArgb(226, 232, 240);
        public static Color ChuTieuDe = Color.FromArgb(30, 41, 59);
        public static Color ChuTieuDeTrangChu = Color.FromArgb(109, 40, 217);
        public static Color ChuPhu = Color.FromArgb(71, 85, 105);
        public static Color NenChip = Color.FromArgb(248, 250, 252);
        public static Color NenNutGhost = Color.White;
        public static Color HoverNutGhost = Color.FromArgb(241, 245, 249);
        // ===== Kích thước (px ở 96 DPI, tự nhân theo DPI màn hình) =====
        public static int ChieuRongSidebar = 188;
        public static int ChieuRongThuGon = 68;
        public static int ChieuCaoNut = 46;         // đã gồm khoảng cách giữa các nút
        public static int KhoangCach = 3;           // mỗi bên (nút cách nhau 2 x giá trị này)
        public static int BanKinhBo = 12;
        public static int ChieuCaoThanhTren = 56;
        private static readonly Font FontThuong = new Font(Module_HeThong.TenFontHeThong, 10f, FontStyle.Regular);
        private static readonly Font FontDam = new Font(Module_HeThong.TenFontHeThongDam, 10f, FontStyle.Regular);
        private static readonly Font FontTieuDe = new Font(Module_HeThong.TenFontHeThongDam, 12.5f, FontStyle.Regular);
        private static readonly Font FontNguoiDung = new Font(Module_HeThong.TenFontHeThong, 9f, FontStyle.Regular);
        private static readonly Font FontNutGhost = new Font(Module_HeThong.TenFontHeThong, 9f, FontStyle.Regular);
        private static readonly Font FontPhu = new Font(Module_HeThong.TenFontHeThong, 8.5f, FontStyle.Regular);
        private sealed class TrangThaiSidebar
        {
            public readonly List<KryptonButton> Nut = new();
            public readonly Dictionary<KryptonButton, string> ChuGoc = new();
            public PictureBox? Logo;
            public CheckBox? TuDongAn;
            public KryptonButton? NutThoat;
            public bool ThuGon;
            public KryptonButton? DangChon;   // mục đang chọn (để tô lại đúng khi đổi bộ màu)
            public int Dpi;                   // DPI đã dùng để đặt kích thước (ApKichThuoc)
            public Bitmap? NenVe;             // nền tự vẽ đang gán cho panel (bộ màu "Tre xanh"), null = nền 1 màu
            public (Size Co, int Dpi, Color Tren) KhoaNenVe;
        }
        private static readonly ConditionalWeakTable<Panel, TrangThaiSidebar> _trangThai = new();
        private static string _vietTat = "";
        /// <summary>Đổi px ở 96 DPI sang px thật theo DPI của control.</summary>
        public static int S(Control c, int v) => (int)Math.Round(v * (c.DeviceDpi / 96f));
        public static int RongThuGon(Control c) => S(c, ChieuRongThuGon);
        // ======================================================================
        //  SIDEBAR
        // ======================================================================
        public static void KhoiTao(Panel panel, PictureBox? logo, CheckBox? tuDongAn, params KryptonButton[] cacNut)
        {
            var tt = _trangThai.GetValue(panel, _ => new TrangThaiSidebar());
            tt.Logo = logo;
            tt.TuDongAn = tuDongAn;
            panel.BackColor = Nen;
            panel.BackgroundImageLayout = ImageLayout.None;
            panel.Width = S(panel, ChieuRongSidebar);
            panel.Padding = new Padding(S(panel, 9), S(panel, 12), S(panel, 9), S(panel, 10));
            if (logo != null)
            {
                // Khung ảnh trên cùng như "logo/brand" của trang web: có khoảng thở phía dưới
                logo.SizeMode = PictureBoxSizeMode.Zoom;
                logo.BackColor = NenCon;
                logo.Cursor = Cursors.Hand;
            }
            if (tuDongAn != null)
            {
                tuDongAn.Tag = Module_GiaoDienBoTron.TheKhongBoGoc;
                tuDongAn.AutoSize = false;
                tuDongAn.Dock = DockStyle.Bottom;
                tuDongAn.Text = "Tự động thu gọn";
                tuDongAn.Font = FontPhu;
                tuDongAn.ForeColor = ChuMo;
                tuDongAn.BackColor = NenCon;
                tuDongAn.Cursor = Cursors.Hand;
            }
            foreach (var b in cacNut)
            {
                if (b == null) continue;
                tt.Nut.Add(b);
                tt.ChuGoc[b] = b.Values.Text;
                // Không cho module bo tròn chung ghi đè kiểu của nút menu
                b.Tag = Module_GiaoDienBoTron.TheKhongBoGoc;
                b.Cursor = Cursors.Hand;
                b.StateCommon.Back.ColorStyle = PaletteColorStyle.Solid;
                // Viền dày cùng màu nền sidebar => tạo khoảng cách quanh viên thuốc, như "margin" trên web
                b.StateCommon.Border.DrawBorders = PaletteDrawBorders.All;
                b.StateCommon.Border.ColorStyle = PaletteColorStyle.Solid;
                DatMauVien(b);
                LamMinGocBo(b);
                if (b.Name.Contains("Thoat", StringComparison.OrdinalIgnoreCase))
                {
                    // Thoát nằm riêng ở đáy sidebar (trên ô "Tự động thu gọn"), như nút Đăng xuất của trang web
                    tt.NutThoat = b;
                    b.Dock = DockStyle.Bottom;
                }
                DatTrangThai(b, false);
            }
            // Kích thước theo DPI (bề cao nút, bo góc, viền, biểu tượng, lề, logo...) - gọi lại khi đổi DPI (CapNhatTheoDpi)
            ApKichThuoc(panel, tt, panel.DeviceDpi);
            // Đường kẻ mảnh phân cách nhóm nút đáy
            panel.Paint += (s, e) =>
            {
                if (tt.NutThoat == null || !tt.NutThoat.Visible) return;
                int y = tt.NutThoat.Top - S(panel, 6);
                int le = S(panel, 14);
                using var but = new Pen(DuongKe, Math.Max(1, S(panel, 1)));
                e.Graphics.DrawLine(but, le, y, panel.Width - le, y);
                // Bộ màu nền sáng: kẻ mảnh mép phải để tách thanh menu khỏi vùng nội dung
                if (NenSang)
                {
                    using var ke = new Pen(Color.FromArgb(226, 232, 240));
                    e.Graphics.DrawLine(ke, panel.Width - 1, 0, panel.Width - 1, panel.Height);
                }
            };
            panel.Resize += (s, e) =>
            {
                CapNhatNenVe(panel, tt);
                panel.Invalidate(tt.NenVe != null);   // nền tự vẽ: các nút trong suốt cũng phải vẽ lại theo
            };
            CapNhatNenVe(panel, tt);
        }
        /// <summary>Khử răng cưa góc bo của viên menu (mặc định Krypton cắt góc bậc thang, thấy rõ trên nền tre).</summary>
        internal static void LamMinGocBo(KryptonButton b)
        {
            b.StateCommon.Back.GraphicsHint = PaletteGraphicsHint.AntiAlias;
            b.StateCommon.Border.GraphicsHint = PaletteGraphicsHint.AntiAlias;
        }
        /// <summary>
        /// Viền dày quanh nút = "margin" giữa các viên menu. Nền 1 màu: viền cùng màu nền. Nền tự vẽ: viền trong suốt
        /// (nút trong suốt để lộ hình phía sau). Gồm cả OverrideDefault để bỏ viền "nút mặc định" của Krypton.
        /// </summary>
        private static void DatMauVien(KryptonButton b)
        {
            Color mau = NenCon;
            foreach (var vien in new[]
            {
                b.StateCommon.Border, b.StateNormal.Border, b.StateTracking.Border, b.StatePressed.Border,
                b.OverrideFocus.Border, b.OverrideDefault.Border
            })
            { vien.Color1 = mau; vien.Color2 = mau; }
        }
        /// <summary>Vẽ lại / gỡ nền tự vẽ của panel theo bộ màu, cỡ panel và DPI hiện tại (không đổi gì thì bỏ qua).</summary>
        private static void CapNhatNenVe(Panel panel, TrangThaiSidebar tt)
        {
            Size co = panel.ClientSize;
            if (_nenTre is not { } tre)
            {
                if (tt.NenVe == null) return;
                panel.BackgroundImage = null;
                tt.NenVe.Dispose();
                tt.NenVe = null;
                tt.KhoaNenVe = default;
                return;
            }
            if (co.Width <= 0 || co.Height <= 0) return;
            int dpi = tt.Dpi > 0 ? tt.Dpi : panel.DeviceDpi;
            var khoa = (co, dpi, tre.Tren);
            if (tt.NenVe != null && tt.KhoaNenVe == khoa) return;
            try
            {
                var moi = Module_NenTreXanh.Ve(co.Width, co.Height, dpi / 96f, tre.Tren, tre.Giua);
                var cu = tt.NenVe;
                panel.BackgroundImage = moi;
                tt.NenVe = moi;
                tt.KhoaNenVe = khoa;
                cu?.Dispose();
            }
            catch (Exception ex) { Debug.WriteLine("[Sidebar] Vẽ nền tre: " + ex.Message); }
        }
        /// <summary>
        /// Đặt mọi kích thước phụ thuộc DPI của sidebar theo DPI HIỆN TẠI của panel. WinForms tự co giãn Size/Padding của control
        /// khi đổi DPI, nhưng KHÔNG co giãn giá trị trong bảng màu Krypton (bo góc, viền, lề chữ) và ảnh biểu tượng đã vẽ sẵn
        /// => trước đây đổi 125% -> 100% (hoặc mở phần mềm khi tỷ lệ vừa đổi mà chưa đăng xuất) các viên menu lệch cỡ.
        /// </summary>
        private static void ApKichThuoc(Panel panel, TrangThaiSidebar tt, int dpi)
        {
            tt.Dpi = dpi;
            int P(int v) => SDpi(dpi, v);
            panel.Padding = tt.ThuGon
                ? new Padding(P(6), P(12), P(6), P(10))
                : new Padding(P(9), P(12), P(9), P(10));
            if (tt.Logo != null)
            {
                tt.Logo.Height = P(98);
                tt.Logo.Padding = new Padding(P(4), 0, P(4), P(14));
            }
            if (tt.TuDongAn != null)
            {
                tt.TuDongAn.Height = P(30);
                tt.TuDongAn.Padding = new Padding(P(12), 0, 0, 0);
            }
            foreach (var b in tt.Nut)
            {
                if (b.IsDisposed) continue;
                b.Height = P(ChieuCaoNut);
                b.StateCommon.Border.Rounding = P(BanKinhBo);
                b.StateCommon.Border.Width = P(KhoangCach);
                DatCanLe(b, tt.ThuGon, dpi);
                // Biểu tượng VẼ (không dùng ảnh): nút Thoát = nút nguồn hồng đỏ, các nút khác cùng màu chữ; rê chuột/chọn => trắng
                Color mauBieuTuong = Module_BieuTuongMenu.MauRieng(Module_BieuTuongMenu.LoaiCuaNut(b));
                if (_nenTre != null) mauBieuTuong = LamDam(mauBieuTuong);   // viên trắng mờ: màu nhạt khó thấy
                Module_BieuTuongMenu.GanBieuTuongVe(b, P(22), mauBieuTuong, Color.White);
                if (!ReferenceEquals(tt.NutThoat, b))
                {
                    // Rê chuột giữ nguyên màu riêng của biểu tượng; chỉ mục ĐANG CHỌN (nền tím) mới chuyển trắng.
                    // Nút Thoát: hover nền đỏ => biểu tượng trắng như cũ.
                    b.Values.ImageStates.ImageTracking = null;
                    b.Values.ImageStates.ImagePressed = null;
                    b.Values.ImageStates.ImageCheckedTracking = null;
                    b.Values.ImageStates.ImageCheckedPressed = null;
                }
                Module_BieuTuongMenu.DatDangChon(b, ReferenceEquals(b, tt.DangChon));
            }
        }
        /// <summary>Form1_5_HeThong_KhungChinh gọi sau khi DPI đổi (kéo sang màn hình khác tỷ lệ / đổi tỷ lệ Windows khi đang chạy).</summary>
        /// <returns>true nếu đã đặt lại (DPI khác lần trước).</returns>
        /// <param name="dpi">DPI mới của Form1_5_HeThong_KhungChinh (DeviceDpi của panel con có thể chưa kịp cập nhật).</param>
        public static bool CapNhatTheoDpi(Panel panel, int dpi)
        {
            if (dpi <= 0 || !_trangThai.TryGetValue(panel, out var tt) || tt.Dpi == dpi) return false;
            panel.SuspendLayout();
            try { ApKichThuoc(panel, tt, dpi); }
            finally { panel.ResumeLayout(true); }
            panel.Invalidate(true);
            return true;
        }
        /// <summary>Bề rộng đầy đủ / thu gọn của sidebar theo DPI cho trước.</summary>
        public static int RongDayDu(int dpi) => SDpi(dpi, ChieuRongSidebar);
        public static int RongThuGon(int dpi) => SDpi(dpi, ChieuRongThuGon);
        private static int SDpi(int dpi, int v) => (int)Math.Round(v * (dpi / 96f));
        // ======================================================================
        //  BỘ MÀU THANH MENU (Form6_1_CaiDat_TrangChinh > Tab 2 > mục 10 "Chọn màu sắc menu hệ thống", kiểu Hiện đại)
        //  "Mặc định" = màu tím than hiện tại. Đổi bộ màu: ApDungChuDe(panel, tên) => tô lại NGAY, không cần khởi động lại.
        // ======================================================================
        private sealed record ChuDeMenu(Color Nen, Color Hover, Color Pressed, Color Active, Color ActiveHover, Color ActivePressed,
                                        Color Chu, Color ChuHover, Color ChuMo, Color Ke, NenTre? Tre = null);
        /// <summary>Bộ màu có nền tự vẽ (Module_NenTreXanh): màu đỉnh + màu giữa panel, và màu viên menu thường (trắng mờ).</summary>
        private sealed record NenTre(Color Tren, Color Giua, Color VienMenu);
        private static NenTre? _nenTre;
        /// <summary>Màu nền của logo, ô "Tự động thu gọn" và viền nút: trong suốt khi panel có nền tự vẽ.</summary>
        private static Color NenCon => _nenTre != null ? Color.Transparent : Nen;
        private static Color LamDam(Color c) => Color.FromArgb(c.R * 58 / 100, c.G * 58 / 100, c.B * 58 / 100);
        // Nền tre: chữ xanh đậm trên viên trắng mờ; mục đang chọn xanh lá đậm chữ trắng. "Nen" = màu đại diện (nền sáng).
        private static ChuDeMenu TaoChuDeTre(Color tren, Color giua) => new(
            Color.FromArgb(244, 250, 244), Color.FromArgb(232, 200, 238, 192), Color.FromArgb(245, 168, 220, 165),
            C(21, 128, 61), C(22, 145, 70), C(17, 104, 50), C(18, 62, 30), C(10, 50, 22), C(46, 105, 56),
            Color.FromArgb(120, 76, 175, 80), new NenTre(tren, giua, Color.FromArgb(172, 255, 255, 255)));
        private static readonly Dictionary<string, ChuDeMenu> BangChuDe = new(StringComparer.OrdinalIgnoreCase)
        {
            ["Mặc định"] = new(C(27, 24, 54), C(46, 41, 88), C(58, 52, 108), C(124, 58, 237), C(139, 92, 246), C(109, 40, 217), C(190, 184, 228), Color.White, C(132, 125, 178), C(52, 47, 92)),
            ["Xanh dương"] = new(C(15, 30, 60), C(30, 52, 96), C(37, 64, 115), C(37, 99, 235), C(59, 130, 246), C(29, 78, 216), C(191, 219, 254), Color.White, C(125, 160, 210), C(37, 56, 92)),
            ["Xanh lá"] = new(C(10, 45, 32), C(20, 70, 50), C(25, 85, 60), C(22, 163, 74), C(34, 197, 94), C(21, 128, 61), C(187, 247, 208), Color.White, C(110, 180, 140), C(25, 70, 50)),
            ["Xanh ngọc"] = new(C(4, 47, 46), C(17, 78, 75), C(19, 94, 90), C(13, 148, 136), C(20, 184, 166), C(15, 118, 110), C(204, 251, 241), Color.White, C(120, 190, 180), C(19, 78, 74)),
            ["Hồng cánh sen"] = new(C(76, 5, 25), C(110, 20, 50), C(130, 24, 60), C(219, 39, 119), C(236, 72, 153), C(190, 24, 93), C(252, 205, 227), Color.White, C(220, 140, 175), C(110, 25, 55)),
            ["Cam hoàng hôn"] = new(C(67, 20, 7), C(100, 40, 15), C(124, 45, 18), C(234, 88, 12), C(249, 115, 22), C(194, 65, 12), C(254, 215, 170), Color.White, C(200, 140, 100), C(100, 40, 18)),
            ["Đỏ đô"] = new(C(69, 10, 10), C(100, 22, 22), C(127, 29, 29), C(220, 38, 38), C(239, 68, 68), C(185, 28, 28), C(254, 202, 202), Color.White, C(200, 130, 130), C(100, 25, 25)),
            ["Đen than"] = new(C(24, 24, 27), C(45, 45, 50), C(63, 63, 70), C(14, 165, 233), C(56, 189, 248), C(2, 132, 199), C(212, 212, 216), Color.White, C(140, 140, 150), C(55, 55, 62)),
            // Nền sáng: chữ tối, rê chuột giữ chữ tối
            ["Tím nhạt"] = new(C(237, 233, 254), C(221, 214, 254), C(196, 181, 253), C(124, 58, 237), C(139, 92, 246), C(109, 40, 217), C(76, 29, 149), C(59, 7, 100), C(124, 100, 200), C(221, 214, 254)),
            ["Xám trắng"] = new(C(241, 245, 249), C(226, 232, 240), C(203, 213, 225), C(51, 65, 85), C(71, 85, 105), C(30, 41, 59), C(51, 65, 85), C(15, 23, 42), C(100, 116, 139), C(226, 232, 240)),
            ["Trắng tinh"] = new(Color.White, C(241, 245, 249), C(226, 232, 240), C(37, 99, 235), C(59, 130, 246), C(29, 78, 216), C(51, 65, 85), C(15, 23, 42), C(100, 116, 139), C(226, 232, 240)),
            // Nền tự vẽ có cây tre: phía trên xanh, chân trắng
            ["Tre xanh"] = TaoChuDeTre(C(67, 160, 71), C(197, 232, 190)),
            ["Tre trời xanh"] = TaoChuDeTre(C(56, 160, 224), C(190, 230, 250)),
        };
        private static Color C(int r, int g, int b) => Color.FromArgb(r, g, b);
        /// <summary>Tên các bộ màu của kiểu Hiện đại (Form6_1_CaiDat_TrangChinh nạp vào ô chọn mục 9). Phần tử đầu = mặc định.</summary>
        public static IReadOnlyList<string> DanhSachMau => BangChuDe.Keys.ToList();
        public static Color ChuHover = Color.White;
        private static bool NenSang => (Nen.R * 299 + Nen.G * 587 + Nen.B * 114) / 1000 > 200;
        /// <summary>Đặt bộ màu (chỉ đổi biến màu, chưa tô lại). Tên lạ/trống => "Mặc định". Gọi TRƯỚC KhoiTao lúc dựng Form1_5_HeThong_KhungChinh.</summary>
        public static void DatChuDe(string? ten)
        {
            if (string.IsNullOrWhiteSpace(ten) || !BangChuDe.TryGetValue(ten.Trim(), out var cd)) cd = BangChuDe["Mặc định"];
            Nen = cd.Nen; Hover = cd.Hover; Pressed = cd.Pressed;
            Active = cd.Active; ActiveHover = cd.ActiveHover; ActivePressed = cd.ActivePressed;
            ChuThuong = cd.Chu; ChuHover = cd.ChuHover; ChuMo = cd.ChuMo; DuongKe = cd.Ke;
            _nenTre = cd.Tre;
        }
        /// <summary>Đổi bộ màu và TÔ LẠI NGAY thanh menu đang hiển thị (nền, logo, ô "Tự động thu gọn", từng nút, mục đang chọn).</summary>
        public static void ApDungChuDe(Panel panel, string? ten)
        {
            DatChuDe(ten);
            if (!_trangThai.TryGetValue(panel, out var tt)) return;
            panel.SuspendLayout();
            try
            {
                panel.BackColor = Nen;
                CapNhatNenVe(panel, tt);
                if (tt.Logo != null) tt.Logo.BackColor = NenCon;
                if (tt.TuDongAn != null) { tt.TuDongAn.BackColor = NenCon; tt.TuDongAn.ForeColor = ChuMo; }
                // Biểu tượng đậm/nhạt theo loại nền => vẽ lại
                ApKichThuoc(panel, tt, tt.Dpi > 0 ? tt.Dpi : panel.DeviceDpi);
                foreach (var b in tt.Nut)
                {
                    if (b.IsDisposed) continue;
                    DatMauVien(b);
                    DatTrangThai(b, ReferenceEquals(b, tt.DangChon));
                }
            }
            finally { panel.ResumeLayout(true); }
            panel.Invalidate(true);
        }
        private static void DatCanLe(KryptonButton b, bool thuGon, int dpi)
        {
            b.StateCommon.Content.Image!.ImageH = thuGon ? PaletteRelativeAlign.Center : PaletteRelativeAlign.Near;
            b.StateCommon.Content.ShortText.TextH = thuGon ? PaletteRelativeAlign.Center : PaletteRelativeAlign.Near;
            b.StateCommon.Content.Padding = thuGon
                ? new Padding(0, -1, 0, -1)
                : new Padding(SDpi(dpi, 12), -1, SDpi(dpi, 6), -1);
        }
        /// <summary>Chuyển sidebar giữa dạng đầy đủ và dạng thanh icon. Gọi TRƯỚC khi đổi bề rộng panel.</summary>
        public static void DatThuGon(Panel panel, bool thuGon)
        {
            if (!_trangThai.TryGetValue(panel, out var tt) || tt.ThuGon == thuGon) return;
            tt.ThuGon = thuGon;
            int dpi = tt.Dpi > 0 ? tt.Dpi : panel.DeviceDpi;
            panel.Padding = thuGon
                ? new Padding(SDpi(dpi, 6), SDpi(dpi, 12), SDpi(dpi, 6), SDpi(dpi, 10))
                : new Padding(SDpi(dpi, 9), SDpi(dpi, 12), SDpi(dpi, 9), SDpi(dpi, 10));
            if (tt.Logo != null) tt.Logo.Visible = !thuGon;
            if (tt.TuDongAn != null) tt.TuDongAn.Visible = !thuGon;
            foreach (var b in tt.Nut)
            {
                if (b.IsDisposed) continue;
                if (!thuGon && tt.ChuGoc.TryGetValue(b, out var chu)) b.Values.Text = chu;
                else if (thuGon)
                {
                    if (!string.IsNullOrEmpty(b.Values.Text)) tt.ChuGoc[b] = b.Values.Text;
                    b.Values.Text = "";
                }
                DatCanLe(b, thuGon, dpi);
                // Chỉ cần gợi ý khi còn mỗi biểu tượng; hiện sang bên phải để không che nút kế dưới
                Module_GoiY.Gan(b, thuGon && tt.ChuGoc.TryGetValue(b, out var ten) ? ten : "", benPhai: true);
            }
            panel.Invalidate();
        }
        public static void DatTrangThai(KryptonButton b, bool dangChon)
        {
            if (b == null || b.IsDisposed) return;
            bool laThoat = b.Name.Contains("Thoat", StringComparison.OrdinalIgnoreCase);
            Color nen = dangChon ? Active : (_nenTre?.VienMenu ?? Nen);
            Color hover = dangChon ? ActiveHover : (laThoat ? ThoatHover : Hover);
            Color nhan = dangChon ? ActivePressed : (laThoat ? ThoatPressed : Pressed);
            Color chu = dangChon ? ChuActive : ChuThuong;
            // Rê chuột: mục đang chọn / nút Thoát (nền đỏ) => chữ trắng; mục thường => màu chữ-khi-rê của bộ màu (nền sáng thì chữ tối)
            Color chuHover = (dangChon || laThoat) ? Color.White : ChuHover;
            if (dangChon && b.Parent is Panel cha && _trangThai.TryGetValue(cha, out var ttCha)) ttCha.DangChon = b;
            b.StateCommon.Back.Color1 = nen;
            b.StateCommon.Back.Color2 = nen;
            b.OverrideDefault.Back.Color1 = nen;
            b.OverrideDefault.Back.Color2 = nen;
            b.OverrideFocus.Back.Color1 = nen;
            b.OverrideFocus.Back.Color2 = nen;
            b.StateTracking.Back.Color1 = hover;
            b.StateTracking.Back.Color2 = hover;
            b.StatePressed.Back.Color1 = nhan;
            b.StatePressed.Back.Color2 = nhan;
            b.StateCommon.Content.ShortText.Color1 = chu;
            b.StateCommon.Content.ShortText.Color2 = chu;
            b.OverrideDefault.Content.ShortText.Color1 = chu;
            b.OverrideDefault.Content.ShortText.Color2 = chu;
            b.OverrideFocus.Content.ShortText.Color1 = chu;
            b.OverrideFocus.Content.ShortText.Color2 = chu;
            b.StateTracking.Content.ShortText.Color1 = chuHover;
            b.StateTracking.Content.ShortText.Color2 = chuHover;
            b.StatePressed.Content.ShortText.Color1 = chuHover;
            b.StatePressed.Content.ShortText.Color2 = chuHover;
            b.StateCommon.Content.ShortText.Font = dangChon ? FontDam : FontThuong;
            Module_BieuTuongMenu.DatDangChon(b, dangChon);   // mục đang chọn: biểu tượng trắng như chữ
            b.Invalidate();
        }
        // ======================================================================
        //  THANH TRÊN
        // ======================================================================
        public static void KhoiTaoThanhTren(Panel panelTop, TableLayoutPanel bang, TableLayoutPanel bangNut,
            KryptonButton nutMenu, PictureBox muiTen, Label tieuDe, Label nguoiDung, PictureBox chungThu, Panel vungNoiDung)
        {
            // Nền panel = màu viền, chừa 1px dưới => đường kẻ mảnh dưới thanh trên (không cần tự vẽ)
            panelTop.Height = S(panelTop, ChieuCaoThanhTren);
            panelTop.BackColor = VienThanhTren;
            panelTop.Padding = new Padding(0, 0, 0, Math.Max(1, S(panelTop, 1)));
            vungNoiDung.BackColor = NenNoiDung;
            bang.SuspendLayout();
            try
            {
                bang.BackColor = NenThanhTren;
                bang.Padding = new Padding(S(bang, 12), 0, S(bang, 18), 0);
                bang.ColumnStyles.Clear();
                bang.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));          // nút thu gọn menu
                bang.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));     // tiêu đề trang
                bang.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));          // chứng thư số
                bang.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));          // chip người dùng
                // Cụm nút thu gọn: bỏ ảnh mũi tên riêng, chỉ còn 1 nút "ghost" gọn gàng
                bangNut.BackColor = NenThanhTren;
                bangNut.AutoSize = true;
                bangNut.AutoSizeMode = AutoSizeMode.GrowAndShrink;
                bangNut.Dock = DockStyle.None;
                bangNut.Anchor = AnchorStyles.Left;
                bangNut.Margin = new Padding(0, 0, S(bang, 14), 0);
                bangNut.ColumnStyles.Clear();
                bangNut.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 0));
                bangNut.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
                muiTen.Visible = false;
                nutMenu.Tag = Module_GiaoDienBoTron.TheKhongBoGoc;
                nutMenu.Anchor = AnchorStyles.Left;
                nutMenu.Size = new Size(S(nutMenu, 128), S(nutMenu, 34));
                nutMenu.Margin = new Padding(0);
                nutMenu.Cursor = Cursors.Hand;
                nutMenu.StateCommon.Back.ColorStyle = PaletteColorStyle.Solid;
                nutMenu.StateCommon.Back.Color1 = NenNutGhost;
                nutMenu.StateCommon.Back.Color2 = NenNutGhost;
                nutMenu.StateTracking.Back.Color1 = HoverNutGhost;
                nutMenu.StateTracking.Back.Color2 = HoverNutGhost;
                nutMenu.StatePressed.Back.Color1 = VienThanhTren;
                nutMenu.StatePressed.Back.Color2 = VienThanhTren;
                nutMenu.StateCommon.Border.DrawBorders = PaletteDrawBorders.All;
                nutMenu.StateCommon.Border.ColorStyle = PaletteColorStyle.Solid;
                nutMenu.StateCommon.Border.Color1 = VienThanhTren;
                nutMenu.StateCommon.Border.Color2 = VienThanhTren;
                nutMenu.StateCommon.Border.Width = 1;
                nutMenu.StateCommon.Border.Rounding = S(nutMenu, 8);
                nutMenu.StateCommon.Content.ShortText.Font = FontNutGhost;
                nutMenu.StateCommon.Content.ShortText.Color1 = ChuPhu;
                nutMenu.StateCommon.Content.ShortText.Color2 = ChuPhu;
                nutMenu.StateCommon.Content.ShortText.TextH = PaletteRelativeAlign.Center;
                // Tiêu đề trang: căn trái, đậm vừa, như tiêu đề trang web
                tieuDe.Anchor = AnchorStyles.Left;
                tieuDe.Font = FontTieuDe;
                tieuDe.ForeColor = ChuTieuDe;
                tieuDe.BackColor = NenThanhTren;
                tieuDe.Margin = new Padding(0);
                // Chứng thư số (ảnh động nhỏ)
                chungThu.Anchor = AnchorStyles.None;
                chungThu.Size = new Size(S(chungThu, 34), S(chungThu, 34));
                Module_BieuTuongMenu.GanBieuTuongChungThu(chungThu);   // vẽ lại đúng cỡ mới
                chungThu.BackColor = NenThanhTren;
                chungThu.Margin = new Padding(S(bang, 8), 0, S(bang, 12), 0);
                chungThu.Cursor = Cursors.Hand;
                // Chip người dùng: nền + avatar do bảng cha vẽ phía sau (nhãn trong suốt)
                nguoiDung.Anchor = AnchorStyles.Right;
                nguoiDung.AutoSize = true;
                nguoiDung.Font = FontNguoiDung;
                nguoiDung.ForeColor = ChuPhu;
                nguoiDung.BackColor = Color.Transparent;
                nguoiDung.Padding = new Padding(S(bang, 40), S(bang, 7), S(bang, 14), S(bang, 7));
                nguoiDung.Margin = new Padding(0);
                nguoiDung.Cursor = Cursors.Hand;
                nguoiDung.SizeChanged += (s, e) => bang.Invalidate();
                nguoiDung.LocationChanged += (s, e) => bang.Invalidate();
                nguoiDung.TextChanged += (s, e) => bang.Invalidate();
                bang.Paint += (s, e) => VeChipNguoiDung(e.Graphics, nguoiDung);
                // Thứ tự cột mới: 0 nút | 1 tiêu đề | 2 chứng thư | 3 người dùng
                bang.SetColumn(bangNut, 0);
                bang.SetColumn(tieuDe, 1);
                bang.SetColumn(chungThu, 2);
                bang.SetColumn(nguoiDung, 3);
            }
            finally { bang.ResumeLayout(true); }
        }
        /// <summary>Màu tiêu đề: Trang chủ tím nhấn, các trang khác chữ đậm trung tính.</summary>
        public static Color MauTieuDe(bool laTrangChu) => laTrangChu ? ChuTieuDeTrangChu : ChuTieuDe;
        /// <summary>Cập nhật chữ viết tắt trên avatar theo tên tài khoản (vd. "Nguyễn Trung Kiên" -> "TK").</summary>
        public static void DatNguoiDung(Label nguoiDung, string? ten)
        {
            _vietTat = TaoVietTat(ten);
            nguoiDung.Parent?.Invalidate();
        }
        internal static string TaoVietTat(string? ten)
        {
            if (string.IsNullOrWhiteSpace(ten)) return "";
            var tu = ten.Split(new[] { ' ', '_', '.', '-' }, StringSplitOptions.RemoveEmptyEntries)
                        .Where(t => char.IsLetterOrDigit(t[0])).ToArray();
            if (tu.Length == 0) return "";
            string kq = tu.Length >= 2
                ? $"{tu[^2][0]}{tu[^1][0]}"
                : tu[0][0].ToString();
            return kq.ToUpperInvariant();
        }
        private static void VeChipNguoiDung(Graphics g, Label nhan)
        {
            if (!nhan.Visible || nhan.Width <= 0 || string.IsNullOrWhiteSpace(nhan.Text) || nhan.Text == "*") return;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var r = new Rectangle(nhan.Left, nhan.Top, nhan.Width - 1, nhan.Height - 1);
            int bk = r.Height / 2;
            using (var duong = TaoHinhBo(r, bk))
            using (var nen = new SolidBrush(NenChip))
            using (var vien = new Pen(VienThanhTren))
            {
                g.FillPath(nen, duong);
                g.DrawPath(vien, duong);
            }
            int d = r.Height - S(nhan, 8);
            var tron = new Rectangle(r.Left + S(nhan, 4), r.Top + (r.Height - d) / 2, d, d);
            using (var to = new LinearGradientBrush(tron, Color.FromArgb(139, 92, 246), Color.FromArgb(91, 33, 182), 45f))
                g.FillEllipse(to, tron);
            string chu = string.IsNullOrEmpty(_vietTat) ? "?" : _vietTat;
            float co = _vietTat.Length > 1 ? 7.5f : 8.5f;
            using var font = new Font(Module_HeThong.TenFontHeThongDam, co, FontStyle.Regular);
            TextRenderer.DrawText(g, chu, font, tron, Color.White,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }
        private static GraphicsPath TaoHinhBo(Rectangle r, int bk)
        {
            var p = new GraphicsPath();
            int d = Math.Max(1, Math.Min(bk * 2, Math.Min(r.Width, r.Height)));
            p.AddArc(r.Left, r.Top, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Top, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.Left, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }
    }
}

// ════════════════════ Phần gộp từ Module_SidebarCoDien.cs (2026-11-30) ════════════════════
namespace PhanMemThiDua2026
{
    /// <summary>
    /// Giao diện "Cổ điển" của Form1_5_HeThong_KhungChinh (chọn ở Form6_1_CaiDat_TrangChinh > Tab 2 > mục 11): menu trái tím lavender, mục menu dạng viên bo tròn,
    /// mục đang chọn là viên tím đậm chữ trắng; thanh trên + ẩn/hiện menu giữ nguyên như Designer.
    /// Đây là bản Module_SidebarHienDai trước đợt làm lại 2026-11-23, giữ NGUYÊN mã gốc (chỉ đổi tên lớp).
    /// Dùng: Module_SidebarCoDien.KhoiTao(PanelLeft, nut1, nut2, ...);
    ///       Module_SidebarCoDien.DatTrangThai(nut, true/false) để bật/tắt mục đang chọn.
    /// </summary>
    internal static class Module_SidebarCoDien
    {
        // ===== Bảng màu: sidebar tím lavender nhạt, mục đang chọn là viên tím đậm chữ trắng =====
        //TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026
        public static Color Nen = Color.FromArgb(150, 120, 235);          // nền sidebar
       // public static Color Nen = Color.FromArgb(232, 226, 253);          // nền sidebar
        public static Color ChuThuong = Color.FromArgb(60, 40, 125);      // chữ mục thường
        public static Color Hover = Color.FromArgb(214, 205, 250);
        public static Color Pressed = Color.FromArgb(197, 185, 245);
        public static Color Active = Color.FromArgb(124, 92, 230);        // viên đang chọn
        public static Color ActiveHover = Color.FromArgb(139, 109, 238);
        public static Color ActivePressed = Color.FromArgb(104, 74, 205);
        public static Color ChuActive = Color.White;
        public static Color ThoatHover = Color.FromArgb(240, 98, 118);
        public static Color ThoatPressed = Color.FromArgb(215, 70, 92);
        public static int ChieuRongSidebar = 172;   // px ở 96 DPI
        public static int ChieuCaoNut = 60;         // đã gồm khoảng cách giữa các nút
        public static int KhoangCach = 5;           // mỗi bên (nút cách nhau 2 x giá trị này)
        public static float BanKinhBo = 16f;
        private static readonly Font FontThuong = new Font(Module_HeThong.TenFontHeThong, 11f, FontStyle.Regular);
        private static readonly Font FontDam = new Font(Module_HeThong.TenFontHeThongDam, 11f, FontStyle.Regular);
        public static void KhoiTao(Panel panel, params KryptonButton[] cacNut)
        {
            panel.BackColor = Nen;
            panel.Width = ChieuRongSidebar;
            foreach (var b in cacNut)
            {
                if (b == null) continue;
                // Không cho module bo tròn chung ghi đè kiểu của nút menu
                b.Tag = Module_GiaoDienBoTron.TheKhongBoGoc;
                b.Height = ChieuCaoNut;
                b.StateCommon.Back.ColorStyle = PaletteColorStyle.Solid;
                // Viền dày cùng màu nền sidebar => tạo khoảng cách quanh viên thuốc, như "margin" trên web
                b.StateCommon.Border.Rounding = BanKinhBo;
                b.StateCommon.Border.Width = KhoangCach;
                Module_SidebarHienDai.LamMinGocBo(b);
                b.StateCommon.Border.Color1 = Nen;
                b.StateCommon.Border.Color2 = Nen;
                b.StateCommon.Content.Padding = new Padding(4, -1, 4, -1);
                b.StateCommon.Content.Image!.ImageH = PaletteRelativeAlign.Near;
                b.StateCommon.Content.ShortText.TextH = PaletteRelativeAlign.Near;
                DatTrangThai(b, false);
            }
        }
        public static void DatTrangThai(KryptonButton b, bool dangChon)
        {
            if (b == null || b.IsDisposed) return;
            bool laThoat = b.Name.Contains("Thoat", StringComparison.OrdinalIgnoreCase);
            Color nen = dangChon ? Active : Nen;
            Color hover = dangChon ? ActiveHover : (laThoat ? ThoatHover : Hover);
            Color nhan = dangChon ? ActivePressed : (laThoat ? ThoatPressed : Pressed);
            Color chu = dangChon ? ChuActive : ChuThuong;
            Color chuHover = (dangChon || laThoat) ? Color.White : ChuThuong;
            b.StateCommon.Back.Color1 = nen;
            b.StateCommon.Back.Color2 = nen;
            b.OverrideDefault.Back.Color1 = nen;
            b.OverrideDefault.Back.Color2 = nen;
            b.StateTracking.Back.Color1 = hover;
            b.StateTracking.Back.Color2 = hover;
            b.StatePressed.Back.Color1 = nhan;
            b.StatePressed.Back.Color2 = nhan;
            b.StateCommon.Content.ShortText.Color1 = chu;
            b.StateCommon.Content.ShortText.Color2 = chu;
            b.OverrideDefault.Content.ShortText.Color1 = chu;
            b.OverrideDefault.Content.ShortText.Color2 = chu;
            b.StateTracking.Content.ShortText.Color1 = chuHover;
            b.StateTracking.Content.ShortText.Color2 = chuHover;
            b.StatePressed.Content.ShortText.Color1 = chuHover;
            b.StatePressed.Content.ShortText.Color2 = chuHover;
            b.StateCommon.Content.ShortText.Font = dangChon ? FontDam : FontThuong;
            Module_BieuTuongMenu.DatDangChon(b, dangChon);   // biểu tượng tự vẽ: mục đang chọn => trắng như chữ
            b.Invalidate();
        }
    }
}

// ════════════════════ Phần gộp từ Module_TuDongThuGonMenu.cs (2026-11-30) ════════════════════
namespace PhanMemThiDua2026
{
    /// <summary>
    /// Lưu lựa chọn ô "Tự động thu gọn" (thanh menu trái Form1_5_HeThong_KhungChinh) vào csdl2, bảng CauHinh_TuDongThuGonMenu (ID = 1).
    /// Không theo chế độ CBCS/Tân binh/Học viên (là cài đặt giao diện, dùng chung). Mọi lỗi đều bỏ qua: mất cài đặt chứ không sập.
    /// </summary>
    internal static class Module_TuDongThuGonMenu
    {
        private const string TaoBangSql =
            "CREATE TABLE IF NOT EXISTS CauHinh_TuDongThuGonMenu(ID INTEGER PRIMARY KEY, TuDongThuGon INTEGER NOT NULL DEFAULT 0);";
        /// <summary>Đọc CHỈ ĐỌC (không tạo bảng). Chưa có bảng / lỗi => false (không tự thu gọn, như trước đây).</summary>
        public static bool Doc()
        {
            try
            {
                string duongDan = Module_DanduongGPS.DuongDanCSDL2;
                if (string.IsNullOrWhiteSpace(duongDan) || !File.Exists(duongDan)) return false;
                using var cn = Module_KetNoiCSDL.MoKetNoi(duongDan, chiDoc: true, thoiGianCho: 5);
                using var cmd = cn.CreateCommand();
                cmd.CommandText = "SELECT TuDongThuGon FROM CauHinh_TuDongThuGonMenu WHERE ID = 1 LIMIT 1;";
                return Convert.ToInt64(cmd.ExecuteScalar() ?? 0L) != 0;
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[TuDongThuGonMenu] Đọc: " + ex.Message);   // vd. CSDL cũ chưa có bảng
                return false;
            }
        }
        /// <summary>Ghi (upsert). Gọi ở luồng nền.</summary>
        public static void Ghi(bool tuDongThuGon)
        {
            try
            {
                string duongDan = Module_DanduongGPS.DuongDanCSDL2;
                if (string.IsNullOrWhiteSpace(duongDan) || !File.Exists(duongDan)) return;
                using var cn = Module_KetNoiCSDL.MoKetNoi(duongDan, khongTaoMoi: true, thoiGianCho: 5);
                using var cmd = cn.CreateCommand();
                cmd.CommandText = TaoBangSql +
                    "INSERT INTO CauHinh_TuDongThuGonMenu (ID, TuDongThuGon) VALUES (1, @v) " +
                    "ON CONFLICT(ID) DO UPDATE SET TuDongThuGon = excluded.TuDongThuGon;";
                cmd.Parameters.Add("@v", SqliteType.Integer).Value = tuDongThuGon ? 1 : 0;
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex) { Debug.WriteLine("[TuDongThuGonMenu] Ghi: " + ex.Message); }
        }
    }
}

// ════════════════════ Phần gộp từ Module_NenTreXanh.cs (2026-12-09) ════════════════════
namespace PhanMemThiDua2026
{
    /// <summary>
    /// Nền "tre xanh" TỰ VẼ bằng GDI+ cho thanh menu trái Form1_5_HeThong_KhungChinh (Form6_1_CaiDat_TrangChinh > Tab 2 > mục 10, kiểu Hiện đại):
    /// phía trên xanh chuyển dần xuống trắng ở chân, bên trái có 4 cây tre có lá. Không dùng tệp ảnh.
    /// Vẽ 1 lần ra Bitmap theo đúng cỡ panel (Module_SidebarHienDai gán làm BackgroundImage), chỉ vẽ lại khi đổi cỡ.
    /// Hình cố định (không dùng số ngẫu nhiên) nên mỗi lần mở đều giống nhau.
    /// </summary>
    internal static class Module_NenTreXanh
    {
        /// <summary>Một cây tre. Mọi số đo là px ở 96 DPI; chiều cao tính theo tỷ lệ chiều cao panel.</summary>
        private readonly record struct CayTre(float XGoc, float Nghieng, float Cao, float Rong, float Dot, int Sac);

        // Thứ tự vẽ: cây phía sau (nhạt, mảnh) trước, cây phía trước (đậm, to) sau
        private static readonly CayTre[] CacCay =
        {
            new(50f, 16f, 0.50f, 6.0f, 46f, 2),
            new(30f, -7f, 0.76f, 7.5f, 58f, 1),
            new(41f,  9f, 0.31f, 5.5f, 38f, 1),
            new(12f,  4f, 0.96f, 10f,  66f, 0),
        };

        // Mỗi sắc: viền tối, thân, vệt sáng, đốt
        private static readonly Color[][] SacThan =
        {
            new[] { C(27, 94, 32),   C(67, 160, 71),   C(174, 213, 129), C(21, 76, 28) },
            new[] { C(46, 125, 50),  C(102, 187, 106), C(197, 225, 165), C(39, 105, 42) },
            new[] { C(85, 139, 47),  C(139, 195, 74),  C(220, 237, 200), C(76, 120, 40) },
        };
        private static readonly Color[][] SacLa =
        {
            new[] { C(27, 110, 40),  C(76, 175, 80) },
            new[] { C(51, 135, 50),  C(129, 199, 90) },
            new[] { C(90, 150, 45),  C(174, 213, 100) },
        };

        // Góc các lá trong 1 chùm (độ; 0 = sang phải, dương = rủ xuống), chiều dài tương ứng
        private static readonly float[][] ChumLa =
        {
            new[] { -28f, 30f,   8f, 38f,  44f, 31f },
            new[] { -50f, 24f,  -8f, 34f,  26f, 36f,  62f, 24f },
            new[] {   2f, 32f,  38f, 28f },
        };

        private static Color C(int r, int g, int b) => Color.FromArgb(r, g, b);

        /// <param name="rong">Bề rộng panel (px thật).</param>
        /// <param name="cao">Chiều cao panel (px thật).</param>
        /// <param name="tiLe">DPI / 96.</param>
        /// <param name="mauTren">Màu đỉnh panel.</param>
        /// <param name="mauGiua">Màu khoảng giữa, trước khi chuyển dần sang trắng ở chân.</param>
        public static Bitmap Ve(int rong, int cao, float tiLe, Color mauTren, Color mauGiua)
        {
            rong = Math.Max(1, rong);
            cao = Math.Max(1, cao);
            var bmp = new Bitmap(rong, cao, PixelFormat.Format32bppPArgb);
            using var g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            VeTroi(g, rong, cao, mauTren, mauGiua);

            // Từ đây vẽ theo đơn vị 96 DPI
            g.ScaleTransform(tiLe, tiLe);
            float r = rong / tiLe, h = cao / tiLe;
            VeDoi(g, r, h);
            for (int i = 0; i < CacCay.Length; i++) VeCayTre(g, CacCay[i], h, i);
            VeCoVaLaRung(g, r, h);
            VeSuongChan(g, r, h);
            return bmp;
        }

        private static void VeTroi(Graphics g, int rong, int cao, Color mauTren, Color mauGiua)
        {
            using var to = new LinearGradientBrush(new Rectangle(0, -1, rong, cao + 2), mauTren, Color.White, LinearGradientMode.Vertical);
            to.InterpolationColors = new ColorBlend
            {
                Colors = new[] { mauTren, mauGiua, Color.FromArgb(250, 253, 250), Color.White },
                Positions = new[] { 0f, 0.46f, 0.86f, 1f },
            };
            g.FillRectangle(to, 0, 0, rong, cao);
        }

        /// <summary>Hai gợn đồi rất nhạt ở chân, tạo chiều sâu trên phần nền trắng.</summary>
        private static void VeDoi(Graphics g, float r, float h)
        {
            void Doi(float cao, Color mau)
            {
                using var p = new GraphicsPath();
                p.AddBezier(0, h - cao, r * 0.35f, h - cao - 22, r * 0.62f, h - cao + 16, r, h - cao * 0.55f);
                p.AddLine(r, h - cao * 0.55f, r, h);
                p.AddLine(r, h, 0, h);
                p.CloseFigure();
                using var to = new SolidBrush(mau);
                g.FillPath(to, p);
            }
            Doi(62, Color.FromArgb(38, 102, 187, 106));
            Doi(30, Color.FromArgb(48, 124, 179, 66));
        }

        private static void VeCayTre(Graphics g, CayTre cay, float h, int soThuTu)
        {
            float day = h + 4;
            float caoCay = h * cay.Cao;
            Color[] sac = SacThan[cay.Sac];
            int soDot = Math.Max(1, (int)Math.Ceiling(caoCay / cay.Dot));

            // Tâm thân tại độ cao t (0 = gốc, 1 = ngọn): hơi cong dần về ngọn
            PointF Tam(float t) => new(cay.XGoc + cay.Nghieng * t * t, day - caoCay * t);
            float RongTai(float t) => cay.Rong * (1f - 0.45f * t);

            var cacMat = new List<PointF>();
            for (int d = 0; d < soDot; d++)
            {
                float t0 = d / (float)soDot, t1 = (d + 1) / (float)soDot;
                PointF a = Tam(t0), b = Tam(t1);
                float wa = RongTai(t0) / 2f, wb = RongTai(t1) / 2f;
                var diem = new[]
                {
                    new PointF(a.X - wa, a.Y - 0.8f), new PointF(b.X - wb, b.Y + 0.8f),
                    new PointF(b.X + wb, b.Y + 0.8f), new PointF(a.X + wa, a.Y - 0.8f),
                };
                // Tô ngang: tối - sáng - thân - tối => thân tròn như hình trụ
                float trai = Math.Min(a.X - wa, b.X - wb), phai = Math.Max(a.X + wa, b.X + wb);
                using (var to = new LinearGradientBrush(new RectangleF(trai - 0.5f, b.Y, phai - trai + 1f, 4f), sac[0], sac[0], LinearGradientMode.Horizontal))
                {
                    to.InterpolationColors = new ColorBlend
                    {
                        Colors = new[] { sac[0], sac[2], sac[1], sac[0] },
                        Positions = new[] { 0f, 0.34f, 0.66f, 1f },
                    };
                    g.FillPolygon(to, diem);
                }
                // Đốt tre: gờ đậm hơi phình + vệt sáng ngay bên dưới
                if (d < soDot - 1)
                {
                    using var go = new Pen(sac[3], 2.2f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
                    g.DrawLine(go, b.X - wb - 0.8f, b.Y, b.X + wb + 0.8f, b.Y);
                    using var sang = new Pen(Color.FromArgb(190, sac[2]), 1f);
                    g.DrawLine(sang, b.X - wb + 0.5f, b.Y + 2f, b.X + wb - 0.5f, b.Y + 2f);
                    cacMat.Add(b);
                }
            }

            // Cành + chùm lá ở các đốt phần trên (so le), thưa dần về gốc
            for (int i = 0; i < cacMat.Count; i++)
            {
                float t = (i + 1) / (float)soDot;
                if (t < 0.34f || (i + soThuTu) % 2 != 0) continue;
                int huong = (i / 2 + soThuTu) % 3 == 0 ? -1 : 1;   // phần lớn vươn sang phải (vào trong panel)
                if (cay.XGoc < 20 && huong < 0 && i % 4 != 0) huong = 1;
                VeChumLa(g, cacMat[i], huong, 9f + (i % 3) * 4f, ChumLa[(i + soThuTu) % ChumLa.Length], cay.Sac, 1.05f - 0.25f * t);
            }
            // Ngọn tre
            PointF ngon = Tam(1f);
            VeChumLa(g, ngon, 1, 5f, ChumLa[1], cay.Sac, 0.85f);
            VeChumLa(g, ngon, -1, 3f, ChumLa[2], cay.Sac, 0.65f);
        }

        private static void VeChumLa(Graphics g, PointF mat, int huong, float daiCanh, float[] la, int sac, float co)
        {
            var dauCanh = new PointF(mat.X + huong * daiCanh, mat.Y - daiCanh * 0.7f);
            using (var canh = new Pen(SacThan[sac][0], 1.2f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                g.DrawBezier(canh, mat, new PointF(mat.X + huong * daiCanh * 0.35f, mat.Y - daiCanh * 0.55f), dauCanh, dauCanh);
            for (int i = 0; i + 1 < la.Length; i += 2)
            {
                float goc = huong > 0 ? la[i] : 180f - la[i];
                VeLa(g, dauCanh, goc, la[i + 1] * co, SacLa[sac][0], SacLa[sac][1]);
            }
        }

        /// <summary>1 lá tre: hình mũi mác thon, 2 nửa đậm/nhạt theo dải màu + gân giữa.</summary>
        private static void VeLa(Graphics g, PointF cuong, float goc, float dai, Color dam, Color nhat, int doDuc = 255)
        {
            if (dai < 3) return;
            var luu = g.Save();
            g.TranslateTransform(cuong.X, cuong.Y);
            g.RotateTransform(goc);
            float rong = dai * 0.19f;
            using (var p = new GraphicsPath())
            {
                p.AddBezier(0, 0, dai * 0.22f, -rong, dai * 0.58f, -rong * 0.85f, dai, dai * 0.05f);
                p.AddBezier(dai, dai * 0.05f, dai * 0.55f, rong * 0.95f, dai * 0.2f, rong * 0.8f, 0, 0);
                p.CloseFigure();
                using var to = new LinearGradientBrush(new RectangleF(-1, -rong - 1, dai + 2, rong * 2 + 2),
                    Color.FromArgb(doDuc, dam), Color.FromArgb(doDuc, nhat), 20f);
                g.FillPath(to, p);
            }
            using (var gan = new Pen(Color.FromArgb(doDuc * 150 / 255, 232, 245, 200), 0.6f))
                g.DrawBezier(gan, 1.5f, 0, dai * 0.35f, -rong * 0.12f, dai * 0.65f, -rong * 0.1f, dai * 0.88f, dai * 0.03f);
            g.Restore(luu);
        }

        /// <summary>Phủ trắng dần ở chân: gốc tre mờ vào nền trắng, chữ ô "Tự động thu gọn" dễ đọc.</summary>
        private static void VeSuongChan(Graphics g, float r, float h)
        {
            const float cao = 58f;
            using var to = new LinearGradientBrush(new RectangleF(0, h - cao - 1, r, cao + 2),
                Color.FromArgb(0, Color.White), Color.White, LinearGradientMode.Vertical);
            to.InterpolationColors = new ColorBlend
            {
                Colors = new[] { Color.FromArgb(0, Color.White), Color.FromArgb(205, Color.White), Color.FromArgb(225, Color.White) },
                Positions = new[] { 0f, 0.55f, 1f },
            };
            g.FillRectangle(to, 0, h - cao, r, cao);
        }
        private static void VeCoVaLaRung(Graphics g, float r, float h)
        {
            // Bụi cỏ che chân tre
            float[] goc = { 3, 16, 33, 47, 58 };
            for (int i = 0; i < goc.Length; i++)
            {
                var chan = new PointF(goc[i], h + 1);
                float cao = 13f + (i * 5) % 9;
                VeLa(g, chan, -118f, cao, SacLa[0][0], SacLa[0][1]);
                VeLa(g, chan, -86f, cao * 1.25f, SacLa[1][0], SacLa[1][1]);
                VeLa(g, chan, -55f, cao * 0.9f, SacLa[2][0], SacLa[2][1]);
            }
            // Vài lá rơi nhạt phía bên phải (chỉ khi panel đủ rộng, tức không ở dạng thu gọn)
            if (r < 120) return;
            VeLa(g, new PointF(r - 52, h * 0.66f), 34f, 20f, SacLa[1][0], SacLa[1][1], 120);
            VeLa(g, new PointF(r - 30, h * 0.755f), 152f, 16f, SacLa[2][0], SacLa[2][1], 130);
            VeLa(g, new PointF(r - 78, h * 0.835f), -18f, 14f, SacLa[0][0], SacLa[0][1], 95);
        }
    }
}
