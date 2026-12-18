// TÓM TẮT MODULE Module_MenuChuotPhai (tự sinh bằng công cụ quét Roslyn E:\25. TomTatModule, không sửa tay, chạy lại công cụ để cập nhật)
// Khai báo: Module_MenuChuotPhai (static class)
// Được dùng ở 23 tệp: 21 form, 1 module, 1 tệp khác.
//    Các form gọi: Form1_5_HeThong_KhungChinh, Form1_8_HeThong_TaiKhoanDaDangKy, Form1_9_HeThong_NhatKy, Form2_2_PhanLoai_DanhSach,
//       Form2_3_PhanLoai_NhapCBCS, Form2_9_PhanLoai_TrungTen, Form2_10_PhanLoai_CBCSTrongDienQuanLy, Form3_2_ThiDua_CaNhan,
//       Form3_4_ThiDua_CaNhanNamCu, Form3_5_ThiDua_TapTheNamCu, Form3_9_ThiDua_TinhPhanLoaiThang, Form3_14_ThiDua_QuanLyQuyetDinh,
//       Form3_15_ThiDua_NapQuyetDinh, Form4_2_KhenThuong_CaNhan, Form4_3_KhenThuong_TapThe, Form4_4_KhenThuong_CaNhanNamCu,
//       Form4_5_KhenThuong_TapTheNamCu, Form5_2_BaNhat_QuanLy, Form5_3_BaNhat_SoVang, Form6_1_CaiDat_TrangChinh, Form7_1_CongCu_SucKhoeCSDL
//    Các module gọi: Module_GoiY
//    Tệp khác gọi: Program
//
// 1. Lớp CuaSoBong được dùng ở 1 tệp:
//    - Module_GoiY, trong hàm: Hien, TatThe, _the
//
// 2. Hàm CuaSoBong.Dispose được gọi ở 1 tệp:
//    - Module_GoiY, trong hàm: TatThe
//
// 3. Hàm CuaSoBong.Hien được gọi ở 1 tệp:
//    - Module_GoiY, trong hàm: Hien
//
// 4. Hàm KhoiTaoMauTuCSDL được gọi ở 2 tệp:
//    - Form1_5_HeThong_KhungChinh, trong hàm: khởi tạo
//    - Program, trong hàm: Main
//
// 5. Thuộc tính MauHienTai được dùng ở 2 tệp:
//    - Form1_5_HeThong_KhungChinh, trong hàm: khởi tạo
//    - Form6_1_CaiDat_TrangChinh, trong hàm: SaveToSQLiteCore
//
// 6. Hàm NoiHoTen được gọi ở 3 tệp:
//    - Form3_2_ThiDua_CaNhan, trong hàm: CapNhatMenuSuaThongTin, CapNhatMenuXoaDuLieu
//    - Form4_2_KhenThuong_CaNhan, trong hàm: ContextMenuStrip1_Opening_XoaNhieu
//    - Form4_4_KhenThuong_CaNhanNamCu, trong hàm: NapTruocDuLieuAsync
//
// 7. Hàm TichHopGiaoDien được gọi ở 19 tệp:
//    - Form1_8_HeThong_TaiKhoanDaDangKy, trong hàm: khởi tạo
//    - Form1_9_HeThong_NhatKy, trong hàm: KhoiTaoGiaoDienMotLan
//    - Form2_2_PhanLoai_DanhSach, trong hàm: KhoiTaoMotLan
//    - Form2_3_PhanLoai_NhapCBCS, trong hàm: ThuLenLichViecPhu
//    - Form2_9_PhanLoai_TrungTen, trong hàm: Form2_9_PhanLoai_TrungTen_Load
//    - Form2_10_PhanLoai_CBCSTrongDienQuanLy, trong hàm: Form2_10_PhanLoai_CBCSTrongDienQuanLy_Load
//    - Form3_2_ThiDua_CaNhan, trong hàm: KhoiTaoMotLan
//    - Form3_4_ThiDua_CaNhanNamCu, trong hàm: Form3_4_ThiDua_CaNhanNamCu_Load
//    - Form3_5_ThiDua_TapTheNamCu, trong hàm: Form3_5_ThiDua_TapTheNamCu_Load
//    - Form3_9_ThiDua_TinhPhanLoaiThang, trong hàm: Form3_9_ThiDua_TinhPhanLoaiThang_Load
//    - Form3_14_ThiDua_QuanLyQuyetDinh, trong hàm: DungGiaoDien
//    - Form3_15_ThiDua_NapQuyetDinh, trong hàm: DungTheTep
//    - Form4_2_KhenThuong_CaNhan, trong hàm: NapTruocDuLieuAsync
//    - Form4_3_KhenThuong_TapThe, trong hàm: Form4_3_KhenThuong_TapThe_QuanLyThiDuaTapThe_Load
//    - Form4_4_KhenThuong_CaNhanNamCu, trong hàm: NapTruocDuLieuAsync
//    - Form4_5_KhenThuong_TapTheNamCu, trong hàm: Form4_5_KhenThuong_TapTheNamCu_Load
//    - Form5_2_BaNhat_QuanLy, trong hàm: ChuanBiGiaoDienTruoc
//    - Form5_3_BaNhat_SoVang, trong hàm: ChuanBiGiaoDienTruoc
//    - Form7_1_CongCu_SucKhoeCSDL, trong hàm: Form7_1_CongCu_SucKhoeCSDL_Load
// HẾT TÓM TẮT MODULE Module_MenuChuotPhai
///PHIÊN BẢN 5 - SỬA LỖI NỀN ĐEN KHI MENU MỞ QUÁ LÂU (BÓNG ĐỔ / KÍNH MỜ)
///
using Microsoft.Data.Sqlite;
using Microsoft.Win32;
using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
//TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026
namespace PhanMemThiDua2026
{
    /// <summary>
    /// ContextMenuStrip phong cách hiện đại (flat, bo góc, hover bo tròn, hiện ngay, nền kính mờ).
    /// Cách dùng giữ nguyên: Module_MenuChuotPhai.TichHopGiaoDien(contextMenuStrip1);
    ///
    /// BẢN 3 (thêm so với bản 2):
    ///  - 2 chủ đề mới "Kính tối" và "Kính sáng": nền menu là ẢNH CHỤP phần màn hình phía sau menu,
    ///    được làm mờ + phủ màu (giống acrylic của Edge/Windows 11). Chụp 1 lần lúc mở, giải phóng khi đóng.
    ///  - Chữ phím tắt (Ctrl+R, Ctrl+S...) được làm mờ hơn chữ chính cho mọi chủ đề.
    ///  - BÓNG ĐỔ mềm quanh menu (ánh sáng chiếu từ trên-trái nên bóng lệch xuống dưới-phải), vẽ bằng 1 cửa sổ
    ///    phụ trong suốt nằm ngay dưới menu, tạo khi menu mở và hủy khi menu đóng (không tốn RAM khi không dùng).
    ///  - API công khai không đổi (MenuTheme chỉ thêm tham số tùy chọn doMo).
    ///
    /// BẢN 5 (sửa lỗi "nền đen" khi để phần mềm lâu mà menu vẫn đang mở):
    ///  - Bóng đổ là 1 cửa sổ layered riêng, lớn hơn menu và nằm ra ngoài Desktop. Sau khi tắt màn hình / khóa máy /
    ///    ngủ / đổi cấu hình màn hình, Windows có thể làm mất ảnh của cửa sổ này -> hiện 1 khung ĐEN quanh menu.
    ///  - Giờ menu đang mở sẽ được GIÁM SÁT: tự đóng (và hủy bóng + ảnh nền) khi khóa máy, đăng xuất, ngủ/thức dậy,
    ///    đổi cấu hình màn hình, hoặc khi người dùng không thao tác quá TuDongDongSauGiay giây.
    ///  - Bóng đổ tự ẩn khi nhận WM_DISPLAYCHANGE; dọn dẹp cả khi menu bị ẩn/hủy mà không có sự kiện Closed.
    ///  - Hien() báo lỗi đúng khi UpdateLayeredWindow thất bại (không để cửa sổ bóng trống nằm lại).
    ///  - Chỉ đăng ký SystemEvents + Timer khi CÓ menu đang mở, menu đóng hết là gỡ ngay (không rò rỉ, không tốn tài nguyên).
    ///
    /// BẢN 6 (bấm là hiện ngay):
    ///  - Bỏ hiệu ứng mờ dần (nó làm menu rõ hẳn chậm thêm khoảng 130ms).
    ///  - Menu được vẽ TRƯỚC, bóng đổ tạo sau; ảnh bóng được giữ lại để dùng lại khi menu mở lại cùng kích thước.
    ///  - Tạo kiểu sẵn ngay lúc tích hợp; nếu nơi khác (lưới Krypton) đổi Renderer thì tự áp lại, không phụ thuộc thứ tự gọi.
    /// </summary>
    internal static class Module_MenuChuotPhai
    {
        // Cache tên màu đang chọn trên RAM để tránh đọc ổ cứng liên tục khi mở menu
        public static string MauHienTai { get; set; } = "Mặc định";
        // ===== Tuỳ chỉnh nhanh =====
        private const int BanKinhBoGoc = 10;     // bo góc khung menu
        private const int BanKinhHover = 6;      // bo góc ô hover
        private const int HeSoLamMo = 8;         // thu nhỏ ảnh nền 1/8 rồi phóng lại: số càng lớn càng mờ (nên 6 - 12)
                                                 // ===== Bóng đổ (đơn vị px ở 96 DPI, tự nhân theo DPI màn hình) =====
        private const int BanKinhBong = 8;
        private const int LechBongX = -4;
        private const int LechBongY = 8;
        private const int DoDamBong = 50;
        private const int DoDamVien = 24;
        private const int LeBong = 24;
        private const int SoAnhBongGiuLai = 4;   // mỗi ảnh khoảng 1 MB; đủ cho vài menu hay mở
        /// <summary>
        /// Tắt/bật nền kính mờ của chủ đề "Kính tối"/"Kính sáng". Tắt thì các chủ đề này tự dùng nền đặc.
        /// Mặc định theo cài đặt Windows (tắt khi Remote Desktop / tắt UI effects để máy yếu không bị chậm).
        /// </summary>
        public static bool BatNenMo { get; set; } =
            SystemInformation.UIEffectsEnabled && !SystemInformation.TerminalServerSession;
        /// <summary>
        /// Tắt/bật bóng đổ quanh menu. Mặc định theo cài đặt Windows (tắt khi Remote Desktop / tắt UI effects).
        /// </summary>
        public static bool BatBongDo { get; set; } =
            SystemInformation.UIEffectsEnabled && !SystemInformation.TerminalServerSession;
        /// <summary>
        /// Menu bị bỏ quên (người dùng không gõ phím/không di chuột) quá số giây này sẽ tự đóng. 0 = tắt.
        /// Tự đóng giúp tránh khung đen do Windows mất ảnh cửa sổ bóng sau khi màn hình tắt/khóa máy.
        /// </summary>
        public static int TuDongDongSauGiay { get; set; } = 120;
        private const int ChuKyGiamSatMs = 5000;   // chu kỳ kiểm tra menu bị bỏ quên (chỉ chạy khi có menu đang mở)
        private static readonly Font FontMenu = new Font(Module_HeThong.TenFontHeThong, 10f, FontStyle.Regular);
        private static readonly Padding PaddingItem = new Padding(6, 6, 6, 6); // item cao thoáng hơn
        // ===== Trạng thái gắn kèm từng dropdown (thay cho _daGan + closure + Timer riêng) =====
        private sealed class TrangThai
        {
            public bool DaGanHieuUng, DaGanStyle;
            public int RgnW = -1, RgnH = -1;            // kích thước đã bo góc gần nhất
            public Bitmap? Nen;                         // ảnh nền mờ của lần mở hiện tại (null = dùng nền đặc)
            public CuaSoBong? Bong;                     // cửa sổ bóng đổ của lần mở hiện tại
        }
        private static readonly ConditionalWeakTable<ToolStripDropDown, TrangThai> _trangThai = new();
        private static readonly ConditionalWeakTable<ToolStripDropDown, TrangThai>.CreateValueCallback _taoTrangThai = _ => new TrangThai();
        private static TrangThai LayTrangThai(ToolStripDropDown dd) => _trangThai.GetValue(dd, _taoTrangThai);
        /// <summary>Chữ mục menu kèm họ tên người đang chọn; "&" được nhân đôi để không thành phím tắt.</summary>
        public static string NoiHoTen(string chu, string? hoTen) =>
            string.IsNullOrWhiteSpace(hoTen) ? chu : $"{chu} {hoTen.Trim().Replace("&", "&&")}";
        public static void TichHopGiaoDien(ContextMenuStrip menu)
        {
            if (menu == null) return;
            GanHieuUng(menu);
            var tt = LayTrangThai(menu);
            if (tt.DaGanStyle) return;                  // gọi 2 lần không bị gắn trùng sự kiện
            tt.DaGanStyle = true;
            menu.Opening += Menu_OpeningStyle;
            AreStyle(menu, LayGoiChuDe(MauHienTai));    // tạo kiểu sẵn -> lần mở đầu tiên đỡ phải làm
            menu.RendererChanged += Menu_DoiRenderer;
        }
        private static void Menu_OpeningStyle(object? sender, CancelEventArgs e)
        {
            if (e.Cancel || sender is not ToolStripDropDown dd) return;
            AreStyle(dd, LayGoiChuDe(MauHienTai));
        }
        // Lưới Krypton đổi Renderer của menu trong sự kiện Opening của nó. Nếu sự kiện đó chạy SAU Menu_OpeningStyle
        // (lưới được gán menu sau khi tích hợp) thì áp lại kiểu ngay, tránh menu góc vuông.
        private static void Menu_DoiRenderer(object? sender, EventArgs e)
        {
            if (sender is not ToolStripDropDown dd) return;
            GoiChuDe goi = LayGoiChuDe(MauHienTai);
            if (!ReferenceEquals(dd.Renderer, goi.Renderer)) AreStyle(dd, goi);
        }
        // Tự động đọc màu đã lưu từ CSDL2 khi khởi động phần mềm
        public static void KhoiTaoMauTuCSDL(string csdl2Path)
        {
            try
            {
                if (!System.IO.File.Exists(csdl2Path)) return;
                // Pooling=False: không giữ lại kết nối trong pool => không khóa tệp csdl2.db sau khi đọc xong
                using var conn = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(csdl2Path, chiDoc: true, pooling: false));
                conn.Open();
                using var cmd = conn.CreateCommand();
                cmd.CommandText = "SELECT MauSacNguoiDungChon FROM MauSacMenuHeThong WHERE ID = 1 LIMIT 1;";
                var result = cmd.ExecuteScalar();
                if (result != null && !string.IsNullOrWhiteSpace(result.ToString()))
                {
                    MauHienTai = result.ToString()!.Trim();
                }
            }
            catch { MauHienTai = "Mặc định"; }
        }
        // PHẢI có đủ mọi tên trong Module_SidebarHienDai.DanhSachMau (ô "Chọn màu sắc menu hệ thống" ở Form6_1_CaiDat_TrangChinh);
        // thêm màu mới cho thanh menu trái thì thêm cả ở đây và ở TaoChuDe, nếu không menu chuột phải rơi về "Mặc định".
        private static int ChiSoChuDe(string? tenMau) => tenMau switch
        {
            "Xanh lá" => 1,
            "Xanh dương" => 2,
            "Xám trắng" => 3,
            "Tối" => 4,
            "Kính tối" => 5,
            "Kính sáng" => 6,
            "Hồng cánh sen" => 7,
            "Tím nhạt" => 8,
            "Xanh ngọc" => 9,
            "Cam hoàng hôn" => 10,
            "Đỏ đô" => 11,
            "Đen than" => 12,
            "Trắng tinh" => 13,
            "Tre xanh" => 1,          // cùng tông Xanh lá
            "Tre trời xanh" => 2,     // cùng tông Xanh dương
            _ => 0,    // "Mặc định" hoặc giá trị trống
        };
        private static MenuTheme TaoChuDe(int chiSo)
        {
            return chiSo switch
            {
                1 => new MenuTheme(
                    back: Color.FromArgb(232, 247, 236), hover: Color.FromArgb(165, 224, 184),
                    border: Color.FromArgb(110, 190, 140), text: Color.FromArgb(14, 64, 34),
                    disabled: Color.FromArgb(120, 160, 135), separator: Color.FromArgb(190, 228, 203),
                    accent: Color.FromArgb(22, 163, 74)),
                2 => new MenuTheme(
                    back: Color.FromArgb(232, 242, 255), hover: Color.FromArgb(162, 200, 250),
                    border: Color.FromArgb(110, 160, 230), text: Color.FromArgb(12, 40, 90),
                    disabled: Color.FromArgb(125, 150, 190), separator: Color.FromArgb(190, 213, 246),
                    accent: Color.FromArgb(37, 99, 235)),
                3 => new MenuTheme(
                    back: Color.FromArgb(245, 246, 248), hover: Color.FromArgb(214, 218, 226),
                    border: Color.FromArgb(190, 195, 205), text: Color.FromArgb(30, 34, 42),
                    disabled: Color.FromArgb(150, 155, 165), separator: Color.FromArgb(218, 222, 229),
                    accent: Color.FromArgb(71, 85, 105)),
                4 => new MenuTheme(
                    back: Color.FromArgb(24, 26, 33), hover: Color.FromArgb(60, 68, 92),
                    border: Color.FromArgb(70, 76, 96), text: Color.FromArgb(235, 237, 242),
                    disabled: Color.FromArgb(115, 120, 132), separator: Color.FromArgb(50, 54, 66),
                    accent: Color.FromArgb(122, 162, 255)),
                // KÍNH TỐI: giống menu Edge trong ảnh mẫu. doMo = độ đặc của lớp phủ màu (0-255):
                // càng nhỏ càng thấy rõ nền phía sau, càng lớn càng tối/đặc.
                5 => new MenuTheme(
                    back: Color.FromArgb(32, 32, 32), hover: Color.FromArgb(36, 255, 255, 255),
                    border: Color.FromArgb(60, 255, 255, 255), text: Color.FromArgb(245, 245, 245),
                    disabled: Color.FromArgb(120, 120, 120), separator: Color.FromArgb(34, 255, 255, 255),
                    accent: Color.FromArgb(96, 165, 250), doMo: 215),
                // KÍNH SÁNG: bản sáng của acrylic Windows 11
                6 => new MenuTheme(
                    back: Color.FromArgb(250, 250, 252), hover: Color.FromArgb(26, 0, 0, 0),
                    border: Color.FromArgb(46, 0, 0, 0), text: Color.FromArgb(28, 28, 32),
                    disabled: Color.FromArgb(150, 150, 158), separator: Color.FromArgb(26, 0, 0, 0),
                    accent: Color.FromArgb(37, 99, 235), doMo: 205),
                // HỒNG CÁNH SEN: nền hồng phấn nhạt, hover hồng sen, chữ đỏ mận đậm
                7 => new MenuTheme(
                    back: Color.FromArgb(253, 236, 245), hover: Color.FromArgb(248, 187, 217),
                    border: Color.FromArgb(232, 140, 186), text: Color.FromArgb(100, 14, 60),
                    disabled: Color.FromArgb(185, 140, 165), separator: Color.FromArgb(245, 205, 226),
                    accent: Color.FromArgb(219, 39, 119)),
                // TÍM NHẠT: nền oải hương nhạt, hover tím lavender, chữ tím than đậm
                8 => new MenuTheme(
                    back: Color.FromArgb(243, 238, 255), hover: Color.FromArgb(214, 198, 250),
                    border: Color.FromArgb(175, 150, 230), text: Color.FromArgb(46, 22, 96),
                    disabled: Color.FromArgb(150, 140, 180), separator: Color.FromArgb(222, 211, 248),
                    accent: Color.FromArgb(124, 58, 237)),
                // XANH NGỌC: nền ngọc nhạt, hover xanh ngọc, chữ xanh cổ vịt đậm
                9 => new MenuTheme(
                    back: Color.FromArgb(230, 250, 246), hover: Color.FromArgb(153, 234, 222),
                    border: Color.FromArgb(94, 196, 184), text: Color.FromArgb(10, 66, 62),
                    disabled: Color.FromArgb(115, 160, 155), separator: Color.FromArgb(186, 232, 224),
                    accent: Color.FromArgb(13, 148, 136)),
                // CAM HOÀNG HÔN: nền cam đào nhạt, hover cam, chữ nâu đất đậm
                10 => new MenuTheme(
                    back: Color.FromArgb(255, 241, 230), hover: Color.FromArgb(253, 202, 160),
                    border: Color.FromArgb(240, 160, 105), text: Color.FromArgb(105, 40, 8),
                    disabled: Color.FromArgb(185, 145, 120), separator: Color.FromArgb(250, 214, 188),
                    accent: Color.FromArgb(234, 88, 12)),
                // ĐỎ ĐÔ: nền đỏ phớt, hover đỏ nhạt, chữ đỏ đô
                11 => new MenuTheme(
                    back: Color.FromArgb(254, 236, 234), hover: Color.FromArgb(250, 184, 180),
                    border: Color.FromArgb(220, 112, 108), text: Color.FromArgb(105, 16, 16),
                    disabled: Color.FromArgb(185, 135, 133), separator: Color.FromArgb(246, 204, 200),
                    accent: Color.FromArgb(185, 28, 28)),
                // ĐEN THAN: nền than, hover xám than, chữ trắng ngà (cùng tông thanh menu trái)
                12 => new MenuTheme(
                    back: Color.FromArgb(32, 32, 36), hover: Color.FromArgb(63, 63, 70),
                    border: Color.FromArgb(82, 82, 91), text: Color.FromArgb(236, 236, 240),
                    disabled: Color.FromArgb(120, 120, 128), separator: Color.FromArgb(58, 58, 64),
                    accent: Color.FromArgb(14, 165, 233)),
                // TRẮNG TINH: nền trắng, hover xanh xám rất nhạt, chữ than đậm
                13 => new MenuTheme(
                    back: Color.White, hover: Color.FromArgb(228, 236, 247),
                    border: Color.FromArgb(203, 213, 225), text: Color.FromArgb(30, 41, 59),
                    disabled: Color.FromArgb(148, 163, 184), separator: Color.FromArgb(226, 232, 240),
                    accent: Color.FromArgb(37, 99, 235)),
                // Mặc định: vàng hổ phách ấm
                _ => new MenuTheme(
                    back: Color.FromArgb(255, 248, 225), hover: Color.FromArgb(255, 224, 130),
                    border: Color.FromArgb(240, 200, 100), text: Color.FromArgb(74, 52, 0),
                    disabled: Color.FromArgb(180, 160, 110), separator: Color.FromArgb(245, 225, 160),
                    accent: Color.FromArgb(245, 158, 11)),
            };
        }
        // Mỗi chủ đề chỉ có đúng 1 bộ (MenuTheme + Renderer) trong suốt vòng đời ứng dụng (tối đa 14 bộ, vài GDI object nhỏ).
        private sealed class GoiChuDe
        {
            public readonly MenuTheme Theme;
            public readonly ModernMenuRenderer Renderer;
            public GoiChuDe(MenuTheme t) { Theme = t; Renderer = new ModernMenuRenderer(t); }
        }
        private static readonly GoiChuDe?[] _goiChuDe = new GoiChuDe?[14];
        private static GoiChuDe LayGoiChuDe(string? tenMau)
        {
            int i = ChiSoChuDe(tenMau);
            return _goiChuDe[i] ??= new GoiChuDe(TaoChuDe(i));
        }
        // Trộn 2 màu: tyLeA = phần của màu a (0..1). Dùng để làm mờ chữ phím tắt.
        private static Color Tron(Color a, Color b, double tyLeA)
        {
            int Mix(int x, int y) => (int)(x * tyLeA + y * (1.0 - tyLeA) + 0.5);
            return Color.FromArgb(Mix(a.R, b.R), Mix(a.G, b.G), Mix(a.B, b.B));
        }
        //  ÁP STYLE
        // Chỉ gán khi khác giá trị hiện tại => mở menu lần 2 trở đi gần như không tốn gì.
        private static void AreStyle(ToolStripDropDown dd, GoiChuDe goi)
        {
            MenuTheme theme = goi.Theme;
            if (!ReferenceEquals(dd.Renderer, goi.Renderer)) dd.Renderer = goi.Renderer; // (không gán RenderMode trước: tránh tạo renderer thừa)
            if (!ReferenceEquals(dd.Font, FontMenu)) dd.Font = FontMenu;
            if (dd.BackColor != theme.Back) dd.BackColor = theme.Back;
            bool coAnh = false;
            var items = dd.Items;
            for (int i = 0; i < items.Count; i++)
            {
                ToolStripItem item = items[i];
                if (item is ToolStripSeparator) continue;
                if (item.Padding != PaddingItem) item.Padding = PaddingItem;
                Color mau = item.Enabled ? theme.Text : theme.Disabled;
                if (item.ForeColor != mau) item.ForeColor = mau;
                if (item is ToolStripMenuItem mi)
                {
                    if (mi.Image != null) coAnh = true;
                    if (mi.HasDropDownItems)
                    {
                        GanHieuUng(mi.DropDown);
                        AreStyle(mi.DropDown, goi); // đệ quy cho submenu
                    }
                }
            }
            if (dd is ToolStripDropDownMenu ddm)
            {
                if (ddm.ShowCheckMargin) ddm.ShowCheckMargin = false;
                if (ddm.ShowImageMargin != coAnh) ddm.ShowImageMargin = coAnh;
            }
        }
        //  HIỆU ỨNG: bo góc + nền mờ + bóng đổ
        private static void GanHieuUng(ToolStripDropDown dd)
        {
            var tt = LayTrangThai(dd);
            if (tt.DaGanHieuUng) return;                // mỗi dropdown chỉ gắn 1 lần
            tt.DaGanHieuUng = true;
            // Bóng mặc định của Windows (CS_DROPSHADOW) là hình chữ nhật, không theo góc bo -> tắt để dùng bóng riêng
            if (BatBongDo && dd.DropShadowEnabled) dd.DropShadowEnabled = false;
            dd.Opening += HieuUng_Opening;
            dd.Opened += HieuUng_Opened;
            dd.Closed += HieuUng_Closed;
            dd.VisibleChanged += HieuUng_VisibleChanged;   // menu bị ẩn mà không có Closed -> vẫn dọn
            dd.Disposed += HieuUng_Disposed;
        }
        // Chủ đề hiện tại có dùng nền kính mờ và tính năng đang bật không
        private static bool CanNenMo() => BatNenMo && LayGoiChuDe(MauHienTai).Theme.DoMo > 0;
        private static void HieuUng_Opening(object? sender, CancelEventArgs e)
        {
            if (e.Cancel || sender is not ToolStripDropDown dd) return;
            GiaiPhongNen(LayTrangThai(dd));
            // Chỉ chủ đề kính mới cần menu TRONG SUỐT lúc chụp màn hình (nếu không ảnh chụp dính luôn chính menu).
            // Chủ đề khác giữ nguyên độ đặc -> cửa sổ hiện ra ngay.
            double doMo = CanNenMo() ? 0.0 : 1.0;
            if (dd.Opacity != doMo) dd.Opacity = doMo;
        }
        private static void HieuUng_Opened(object? sender, EventArgs e)
        {
            if (sender is not ToolStripDropDown dd) return;
            CapNhatBoGoc(dd);
            if (CanNenMo()) TaoNenMo(dd, LayGoiChuDe(MauHienTai).Theme);   // chụp + làm mờ khi menu còn trong suốt
            if (dd.Opacity < 1.0) dd.Opacity = 1.0;
            dd.Update();                                                    // vẽ menu NGAY, bóng đổ làm sau
            if (BatBongDo) HienBong(dd);                                    // sau khi chụp nền để ảnh chụp không dính bóng
            DangKyGiamSat(dd);                                              // theo dõi để dọn bóng/nền khi menu bị bỏ quên
        }
        private static void HieuUng_Closed(object? sender, ToolStripDropDownClosedEventArgs e)
        {
            if (sender is ToolStripDropDown dd) DonDep(dd);
        }
        private static void HieuUng_VisibleChanged(object? sender, EventArgs e)
        {
            if (sender is ToolStripDropDown dd && !dd.Visible) DonDep(dd);
        }
        private static void HieuUng_Disposed(object? sender, EventArgs e)
        {
            if (sender is ToolStripDropDown dd) DonDep(dd);
        }
        // Dọn toàn bộ tài nguyên của 1 lần mở menu. An toàn khi gọi nhiều lần (idempotent).
        private static void DonDep(ToolStripDropDown dd)
        {
            HuyGiamSat(dd);
            var tt = LayTrangThai(dd);
            GiaiPhongNen(tt);                           // trả RAM ngay khi menu đóng
            HuyBong(tt);                                // hủy cửa sổ bóng -> không thể còn khung đen sót lại
            try { if (!dd.IsDisposed && dd.Opacity < 1.0) dd.Opacity = 1.0; } catch { }
        }
        private static void GiaiPhongNen(TrangThai tt)
        {
            Bitmap? n = tt.Nen;
            tt.Nen = null;
            n?.Dispose();
        }
        // Chép phần form chủ ngay phía sau menu từ bề mặt của CHÍNH form (LopTruotMenu.ChupTuCuaSo) -> thu nhỏ rồi phóng lại (làm mờ)
        // -> phủ màu của chủ đề. Cố ý KHÔNG chụp màn hình (CopyFromScreen là hành vi trình diệt virus hay soi).
        // Menu tràn ra ngoài vùng client của form chủ / không tìm được form chủ => giữ nền đặc như khi chụp lỗi.
        // Chi phí: vài ms, 2 bitmap tạm cỡ menu (~0,5 MB), bitmap nhỏ được hủy ngay, bitmap nền hủy khi menu đóng.
        private static void TaoNenMo(ToolStripDropDown dd, MenuTheme theme)
        {
            var tt = LayTrangThai(dd);
            GiaiPhongNen(tt);
            int w = dd.Width, h = dd.Height;
            if (w < 8 || h < 8) return;
            Form? chu = LayFormChu(dd);
            if (chu == null || chu.IsDisposed || !chu.IsHandleCreated) return;
            Bitmap? nen = null, nho = null;
            try
            {
                // 32bppRgb: BitBlt ghi đủ điểm ảnh đục, không lo kênh alpha = 0
                nen = new Bitmap(w, h, PixelFormat.Format32bppRgb);
                bool daChup;
                using (var g = Graphics.FromImage(nen))
                {
                    IntPtr hdc = g.GetHdc();
                    try { daChup = LopTruotMenu.ChupTuCuaSo(hdc, chu, new Rectangle(dd.Left, dd.Top, w, h)); }
                    finally { g.ReleaseHdc(hdc); }
                }
                if (!daChup) return;                               // finally sẽ hủy nen => renderer dùng nền đặc
                int nw = Math.Max(1, w / HeSoLamMo), nh = Math.Max(1, h / HeSoLamMo);
                nho = new Bitmap(nw, nh, PixelFormat.Format32bppPArgb);
                using (var g = Graphics.FromImage(nho))
                {
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                    g.DrawImage(nen, new Rectangle(0, 0, nw, nh), 0, 0, w, h, GraphicsUnit.Pixel);
                }
                using (var g = Graphics.FromImage(nen))
                using (var ia = new ImageAttributes())
                {
                    ia.SetWrapMode(WrapMode.TileFlipXY);          // tránh viền sáng/tối ở mép khi phóng lại
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                    g.DrawImage(nho, new Rectangle(0, 0, w, h), 0, 0, nw, nh, GraphicsUnit.Pixel, ia);
                    using var phuMau = new SolidBrush(Color.FromArgb(theme.DoMo, theme.Back));
                    g.FillRectangle(phuMau, 0, 0, w, h);
                }
                tt.Nen = nen;
                nen = null;                                        // quyền sở hữu đã chuyển cho TrangThai
                dd.Invalidate();
            }
            catch
            {
                // Không chép được -> renderer tự dùng nền đặc, menu vẫn dùng bình thường
            }
            finally
            {
                nho?.Dispose();
                nen?.Dispose();
            }
        }
        // Form cửa sổ chính chứa menu: ContextMenuStrip -> form của SourceControl; menu con -> lần lên menu gốc.
        // Lấy form CẤP CAO NHẤT (trang nhúng TopLevel=false nằm trong khung chính) để vùng chép rộng nhất.
        private static Form? LayFormChu(ToolStripDropDown dd)
        {
            ToolStrip? goc = dd;
            while (goc is ToolStripDropDown con && con.OwnerItem?.Owner is ToolStrip cha) goc = cha;
            Form? f = goc is ContextMenuStrip cms && cms.SourceControl?.FindForm() is Form f1 ? f1 : goc?.FindForm();
            f ??= Form.ActiveForm;
            return (f?.TopLevelControl as Form) ?? f;
        }
        //  GIÁM SÁT MENU ĐANG MỞ (chống nền đen khi để menu mở quá lâu)
        private static readonly List<ToolStripDropDown> _dangMo = new(4);
        private static System.Windows.Forms.Timer? _timerGiamSat;
        private static SynchronizationContext? _ctxGiaoDien;      // để đưa sự kiện hệ thống (luồng khác) về luồng giao diện
        private static bool _daDangKySuKien;
        private static readonly SendOrPostCallback _dongTatCaCb = _ => DongTatCaMenu();
        private static void DangKyGiamSat(ToolStripDropDown dd)
        {
            if (!_dangMo.Contains(dd)) _dangMo.Add(dd);
            if (_timerGiamSat == null)
            {
                _timerGiamSat = new System.Windows.Forms.Timer { Interval = ChuKyGiamSatMs };
                _timerGiamSat.Tick += GiamSat_Tick;
            }
            if (!_timerGiamSat.Enabled) _timerGiamSat.Start();
            if (_daDangKySuKien) return;
            _ctxGiaoDien = SynchronizationContext.Current;
            try
            {
                SystemEvents.SessionSwitch += SuKien_Phien;
                SystemEvents.PowerModeChanged += SuKien_Nguon;
                SystemEvents.DisplaySettingsChanged += SuKien_ManHinh;
                _daDangKySuKien = true;
            }
            catch { HuySuKienHeThong(); }
        }
        private static void HuyGiamSat(ToolStripDropDown dd)
        {
            _dangMo.Remove(dd);
            if (_dangMo.Count == 0) NgungGiamSat();
        }
        // Hết menu đang mở -> dừng timer và gỡ sự kiện tĩnh của hệ thống (tránh rò rỉ, không tốn tài nguyên lúc rảnh)
        private static void NgungGiamSat()
        {
            _timerGiamSat?.Stop();
            HuySuKienHeThong();
        }
        private static void HuySuKienHeThong()
        {
            try
            {
                SystemEvents.SessionSwitch -= SuKien_Phien;
                SystemEvents.PowerModeChanged -= SuKien_Nguon;
                SystemEvents.DisplaySettingsChanged -= SuKien_ManHinh;
            }
            catch { }
            _daDangKySuKien = false;
        }
        // Các sự kiện SystemEvents chạy ở luồng khác -> chỉ Post về luồng giao diện, không đụng vào control ở đây
        private static void SuKien_Phien(object? sender, SessionSwitchEventArgs e) => _ctxGiaoDien?.Post(_dongTatCaCb, null);
        private static void SuKien_ManHinh(object? sender, EventArgs e) => _ctxGiaoDien?.Post(_dongTatCaCb, null);
        private static void SuKien_Nguon(object? sender, PowerModeChangedEventArgs e)
        {
            if (e.Mode == PowerModes.Suspend || e.Mode == PowerModes.Resume) _ctxGiaoDien?.Post(_dongTatCaCb, null);
        }
        private static void GiamSat_Tick(object? sender, EventArgs e)
        {
            // Dọn menu đã bị ẩn/hủy mà không báo
            for (int i = _dangMo.Count - 1; i >= 0; i--)
            {
                var dd = _dangMo[i];
                if (dd.IsDisposed || !dd.Visible) DonDep(dd);
            }
            if (_dangMo.Count == 0) { NgungGiamSat(); return; }
            int gioiHan = TuDongDongSauGiay;
            if (gioiHan > 0 && ThoiGianKhongThaoTacMs() >= gioiHan * 1000L) DongTatCaMenu();
        }
        // Thời gian từ lần gõ phím/di chuột gần nhất trên toàn hệ thống (ms)
        private static long ThoiGianKhongThaoTacMs()
        {
            var li = new Nat.LASTINPUTINFO { cbSize = (uint)Marshal.SizeOf<Nat.LASTINPUTINFO>() };
            if (!Nat.GetLastInputInfo(ref li)) return 0;
            return unchecked((uint)Environment.TickCount - li.dwTime);   // đúng cả khi bộ đếm tick quay vòng
        }
        private static void DongTatCaMenu()
        {
            if (_dangMo.Count == 0) return;
            var ds = _dangMo.ToArray();                  // Close() sẽ làm _dangMo thay đổi qua DonDep
            foreach (var dd in ds) DongMenuGoc(dd);
            foreach (var dd in ds) if (_dangMo.Contains(dd)) DonDep(dd);   // phòng khi Close không phát sự kiện
        }
        // Đóng menu gốc (kéo theo các submenu)
        private static void DongMenuGoc(ToolStripDropDown dd)
        {
            try
            {
                if (dd.IsDisposed) return;
                ToolStripDropDown goc = dd;
                while (goc.OwnerItem?.Owner is ToolStripDropDown cha) goc = cha;
                if (goc.Visible) goc.Close(ToolStripDropDownCloseReason.AppFocusChange);
            }
            catch { }
        }
        //  BÓNG ĐỔ
        // Bóng là 1 cửa sổ phụ trong suốt, xuyên chuột, nằm ngay DƯỚI menu trong thứ tự z, vẽ bằng ảnh có alpha.
        // Ảnh bóng được vẽ ở độ phân giải 1/3 rồi phóng lại => viền mềm tự nhiên mà gần như không tốn CPU (~1ms).
        private static void HienBong(ToolStripDropDown dd)
        {
            var tt = LayTrangThai(dd);
            HuyBong(tt);
            try
            {
                float dpi = Math.Max(1f, dd.DeviceDpi / 96f);
                int le = (int)Math.Ceiling(LeBong * dpi);
                Bitmap anh = LayAnhBong(dd.Width, dd.Height, le, dpi);   // ảnh thuộc bộ nhớ đệm: KHÔNG hủy ở đây
                var cs = new CuaSoBong();
                tt.Bong = cs;                                    // gán trước để lỗi giữa chừng vẫn được dọn
                cs.Hien(anh, new Point(dd.Left - le, dd.Top - le), dd.Handle);
            }
            catch
            {
                HuyBong(tt);                                     // lỗi -> menu vẫn dùng bình thường, chỉ không có bóng
            }
        }
        private static void HuyBong(TrangThai tt)
        {
            CuaSoBong? b = tt.Bong;
            tt.Bong = null;
            b?.Dispose();
        }
        // Vẽ ảnh bóng tốn khoảng 5ms -> giữ vài ảnh dùng gần nhất (mục vừa dùng nằm cuối danh sách).
        // Chỉ gọi trên luồng giao diện.
        private static readonly List<((int W, int H, int Le) Khoa, Bitmap Anh)> _anhBong = new(SoAnhBongGiuLai);
        private static Bitmap LayAnhBong(int mw, int mh, int le, float dpi)
        {
            var khoa = (mw, mh, le);                             // le tính theo DPI nên đổi tỷ lệ màn hình là khóa khác
            for (int i = _anhBong.Count - 1; i >= 0; i--)
            {
                var muc = _anhBong[i];
                if (muc.Khoa != khoa) continue;
                if (i != _anhBong.Count - 1) { _anhBong.RemoveAt(i); _anhBong.Add(muc); }
                return muc.Anh;
            }
            Bitmap anh = TaoAnhBong(mw, mh, le, dpi);
            if (_anhBong.Count >= SoAnhBongGiuLai) { _anhBong[0].Anh.Dispose(); _anhBong.RemoveAt(0); }
            _anhBong.Add((khoa, anh));
            return anh;
        }
        private static Bitmap TaoAnhBong(int mw, int mh, int le, float dpi)
        {
            const int K = 3;
            int W = mw + 2 * le, H = mh + 2 * le;
            int sw = Math.Max(1, (W + K - 1) / K), sh = Math.Max(1, (H + K - 1) / K);
            float bk = BanKinhBoGoc * dpi;
            using var nho = new Bitmap(sw, sh, PixelFormat.Format32bppPArgb);
            using (var g = Graphics.FromImage(nho))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                g.ScaleTransform(1f / K, 1f / K);
                // Bóng chính: lệch trái và xuống dưới.
                VeBong(g,
                    new RectangleF(le + LechBongX * dpi, le + LechBongY * dpi, mw, mh),
                    BanKinhBong * dpi, DoDamBong, 9, bk);
                // Bóng viền mỏng, giảm độ đậm để cạnh trên và phải nhẹ hơn.
                VeBong(g,
                    new RectangleF(le - 1 * dpi, le + 2 * dpi, mw, mh),
                    2 * dpi, DoDamVien, 4, bk);
            }
            var kq = new Bitmap(W, H, PixelFormat.Format32bppArgb);
            try
            {
                using var g = Graphics.FromImage(kq);
                using var ia = new ImageAttributes();
                ia.SetWrapMode(WrapMode.TileFlipXY);
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                g.DrawImage(nho, new Rectangle(0, 0, W, H), 0, 0, sw, sh, GraphicsUnit.Pixel, ia);
                return kq;
            }
            catch
            {
                kq.Dispose();
                throw;
            }
        }
        // Xếp chồng nhiều lớp bo góc mỏng, lớp ngoài to hơn lớp trong => độ đậm giảm dần ra ngoài (giống bóng mờ Gaussian).
        // Công thức alpha từng lớp để khi chồng hết soLop lớp thì đạt đúng alphaToiDa ở sát mép.
        private static void VeBong(Graphics g, RectangleF r, float banKinh, int alphaToiDa, int soLop, float bkGoc)
        {
            int a = (int)Math.Round(255.0 * (1.0 - Math.Pow(1.0 - alphaToiDa / 255.0, 1.0 / soLop)));
            if (a < 1) a = 1;
            using var br = new SolidBrush(Color.FromArgb(a, 0, 0, 0));
            for (int j = 0; j < soLop; j++)
            {
                float mo = banKinh * (1f - (float)j / soLop);
                RectangleF rr = RectangleF.Inflate(r, mo, mo);
                using var path = RoundRectF(rr, bkGoc + mo);
                g.FillPath(br, path);
            }
        }
        private static GraphicsPath RoundRectF(RectangleF r, float radius)
        {
            float d = Math.Max(1f, Math.Min(radius * 2f, Math.Min(r.Width, r.Height)));
            var p = new GraphicsPath();
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }
        // Cửa sổ bóng: layered + transparent (xuyên chuột) + noactivate + toolwindow (không hiện trên taskbar/Alt+Tab).
        internal sealed class CuaSoBong : NativeWindow, IDisposable
        {
            private const int WS_POPUP = unchecked((int)0x80000000);
            private const int WS_EX_TOPMOST = 0x00000008, WS_EX_TRANSPARENT = 0x00000020, WS_EX_TOOLWINDOW = 0x00000080,
                              WS_EX_LAYERED = 0x00080000, WS_EX_NOACTIVATE = 0x08000000;
            private const int WM_NCHITTEST = 0x0084, WM_MOUSEACTIVATE = 0x0021, WM_DISPLAYCHANGE = 0x007E;
            private const uint SWP_NOACTIVATE = 0x0010, SWP_SHOWWINDOW = 0x0040;
            private const int ULW_ALPHA = 0x00000002;
            public CuaSoBong()
            {
                CreateHandle(new CreateParams
                {
                    ClassName = "Static",
                    Style = WS_POPUP,
                    ExStyle = WS_EX_TOPMOST | WS_EX_TRANSPARENT | WS_EX_TOOLWINDOW | WS_EX_LAYERED | WS_EX_NOACTIVATE,
                    X = 0,
                    Y = 0,
                    Width = 1,
                    Height = 1
                });
            }
            protected override void WndProc(ref Message m)
            {
                if (m.Msg == WM_NCHITTEST) { m.Result = (IntPtr)(-1); return; }      // HTTRANSPARENT: chuột đi xuyên qua
                if (m.Msg == WM_MOUSEACTIVATE) { m.Result = (IntPtr)3; return; }     // MA_NOACTIVATE
                if (m.Msg == WM_DISPLAYCHANGE) Nat.ShowWindow(Handle, 0);            // màn hình đổi/thức dậy: ẩn bóng, tránh khung đen
                base.WndProc(ref m);
            }
            public void Hien(Bitmap anh, Point viTri, IntPtr duoiCuaSo)
            {
                IntPtr dcMan = Nat.GetDC(IntPtr.Zero);
                if (dcMan == IntPtr.Zero) throw new InvalidOperationException("Không lấy được DC màn hình.");
                IntPtr dcBo = Nat.CreateCompatibleDC(dcMan);
                IntPtr hBmp = IntPtr.Zero, cu = IntPtr.Zero;
                try
                {
                    if (dcBo == IntPtr.Zero) throw new InvalidOperationException("Không tạo được DC bộ nhớ.");
                    hBmp = anh.GetHbitmap(Color.FromArgb(0));
                    cu = Nat.SelectObject(dcBo, hBmp);
                    var kichThuoc = new Nat.SIZE { CX = anh.Width, CY = anh.Height };
                    var nguon = new Nat.POINT();
                    var dich = new Nat.POINT { X = viTri.X, Y = viTri.Y };
                    var blend = new Nat.BLENDFUNCTION { BlendOp = 0, BlendFlags = 0, SourceConstantAlpha = 255, AlphaFormat = 1 };
                    if (!Nat.UpdateLayeredWindow(Handle, dcMan, ref dich, ref kichThuoc, dcBo, ref nguon, 0, ref blend, ULW_ALPHA))
                        throw new Win32Exception(Marshal.GetLastWin32Error());   // lỗi -> HienBong sẽ hủy cửa sổ bóng
                    // Đặt ngay DƯỚI menu trong thứ tự z, không giành focus
                    Nat.SetWindowPos(Handle, duoiCuaSo, viTri.X, viTri.Y, anh.Width, anh.Height, SWP_NOACTIVATE | SWP_SHOWWINDOW);
                }
                finally
                {
                    if (cu != IntPtr.Zero) Nat.SelectObject(dcBo, cu);
                    if (hBmp != IntPtr.Zero) Nat.DeleteObject(hBmp);
                    Nat.DeleteDC(dcBo);
                    Nat.ReleaseDC(IntPtr.Zero, dcMan);
                }
            }
            public void Dispose()
            {
                if (Handle != IntPtr.Zero) DestroyHandle();
            }
        }
        private static class Nat
        {
            [StructLayout(LayoutKind.Sequential)] public struct POINT { public int X, Y; }
            [StructLayout(LayoutKind.Sequential)] public struct SIZE { public int CX, CY; }
            [StructLayout(LayoutKind.Sequential, Pack = 1)]
            public struct BLENDFUNCTION { public byte BlendOp, BlendFlags, SourceConstantAlpha, AlphaFormat; }
            [DllImport("user32.dll", SetLastError = true)]
            public static extern bool UpdateLayeredWindow(IntPtr hwnd, IntPtr hdcDst, ref POINT pptDst, ref SIZE psize,
                IntPtr hdcSrc, ref POINT pptSrc, int crKey, ref BLENDFUNCTION pblend, int dwFlags);
            [DllImport("user32.dll", SetLastError = true)]
            public static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);
            [StructLayout(LayoutKind.Sequential)] public struct LASTINPUTINFO { public uint cbSize; public uint dwTime; }
            [DllImport("user32.dll")] public static extern bool GetLastInputInfo(ref LASTINPUTINFO plii);
            [DllImport("user32.dll")] public static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);
            [DllImport("user32.dll")] public static extern IntPtr GetDC(IntPtr hWnd);
            [DllImport("user32.dll")] public static extern int ReleaseDC(IntPtr hWnd, IntPtr hDC);
            [DllImport("gdi32.dll")] public static extern IntPtr CreateCompatibleDC(IntPtr hDC);
            [DllImport("gdi32.dll")] public static extern bool DeleteDC(IntPtr hdc);
            [DllImport("gdi32.dll")] public static extern IntPtr SelectObject(IntPtr hDC, IntPtr hObject);
            [DllImport("gdi32.dll")] public static extern bool DeleteObject(IntPtr hObject);
        }
        // Bo góc khung menu: chỉ tạo lại Region khi kích thước đổi (menu mở lại cùng kích thước => bỏ qua)
        private static void CapNhatBoGoc(ToolStripDropDown dd)
        {
            var tt = LayTrangThai(dd);
            int w = dd.Width, h = dd.Height;
            if (w == tt.RgnW && h == tt.RgnH && dd.Region != null) return;
            try
            {
                using var path = RoundRect(new Rectangle(0, 0, w, h), BanKinhBoGoc);
                var old = dd.Region;
                dd.Region = new Region(path);
                old?.Dispose();
                tt.RgnW = w; tt.RgnH = h;
            }
            catch { }
        }
        internal static GraphicsPath RoundRect(Rectangle r, int radius) => Module_HinhVe.BoGocBanKinh(r, radius);
        //  RENDERER HIỆN ĐẠI
        // Được tạo 1 lần cho mỗi chủ đề và dùng chung mọi menu => giữ sẵn Brush/Pen/Path, không tạo lại khi vẽ.
        private sealed class ModernMenuRenderer : ToolStripProfessionalRenderer
        {
            private readonly MenuTheme _t;
            private readonly SolidBrush _brBack, _brHover, _brAccent;
            private readonly Pen _penBorder, _penSep, _penTick;
            private readonly Color _mauPhimTat;               // màu chữ phím tắt: mờ hơn chữ chính
            private GraphicsPath? _pathBorder;                 // khung menu (cache theo kích thước)
            private int _bw = -1, _bh = -1;
            private GraphicsPath? _pathHover;                  // ô hover (cache theo kích thước item)
            private int _hw = -1, _hh = -1;
            public ModernMenuRenderer(MenuTheme t) : base(new ThemeColorTable(t))
            {
                _t = t;
                RoundedEdges = false;
                _brBack = new SolidBrush(Color.FromArgb(255, t.Back));
                _brHover = new SolidBrush(t.Hover);            // Hover có thể có alpha (chủ đề kính) -> tự hòa vào nền
                _brAccent = new SolidBrush(t.Accent);
                _penBorder = new Pen(t.Border, 1f);
                _penSep = new Pen(t.Separator, 1f);
                _penTick = new Pen(Color.White, 2f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
                _mauPhimTat = Tron(t.Text, t.Back, 0.6);
            }
            protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
            {
                // Nền kính mờ: vẽ ảnh đã chụp + làm mờ (chỉ khi còn khớp kích thước menu)
                if (e.ToolStrip is ToolStripDropDown dd)
                {
                    Bitmap? nen = LayTrangThai(dd).Nen;
                    if (nen != null && nen.Width == dd.Width && nen.Height == dd.Height)
                    {
                        Rectangle r = e.AffectedBounds;
                        e.Graphics.DrawImage(nen, r, r.X, r.Y, r.Width, r.Height, GraphicsUnit.Pixel);
                        return;
                    }
                }
                e.Graphics.FillRectangle(_brBack, e.AffectedBounds);
            }
            protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
            {
                if (e.ToolStrip is not ToolStripDropDown) { base.OnRenderToolStripBorder(e); return; }
                int w = e.ToolStrip.Width - 1, h = e.ToolStrip.Height - 1;
                if (_pathBorder == null || w != _bw || h != _bh)
                {
                    _pathBorder?.Dispose();
                    _pathBorder = RoundRect(new Rectangle(0, 0, w, h), BanKinhBoGoc);
                    _bw = w; _bh = h;
                }
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.DrawPath(_penBorder, _pathBorder);
            }
            // Bỏ cột lề icon kiểu cũ -> phẳng, hiện đại
            protected override void OnRenderImageMargin(ToolStripRenderEventArgs e) { }
            protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
            {
                if (!e.Item.IsOnDropDown) { base.OnRenderMenuItemBackground(e); return; }
                if (!e.Item.Selected || !e.Item.Enabled) return;
                int w = e.Item.Width - 10, h = e.Item.Height - 4;
                if (_pathHover == null || w != _hw || h != _hh)
                {
                    _pathHover?.Dispose();
                    _pathHover = RoundRect(new Rectangle(5, 2, w, h), BanKinhHover);
                    _hw = w; _hh = h;
                }
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.FillPath(_brHover, _pathHover);
            }
            protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e)
            {
                int y = e.Item.Height / 2;
                e.Graphics.DrawLine(_penSep, 14, y, e.Item.Width - 14, y);
            }
            // Text vẽ ra không phải chữ chính mà là chữ phím tắt (Ctrl+R...)?
            private static bool LaChuPhimTat(ToolStripItemTextRenderEventArgs e) =>
                e.Item is ToolStripMenuItem mi
                && mi.ShowShortcutKeys
                && (mi.ShortcutKeys != Keys.None || !string.IsNullOrEmpty(mi.ShortcutKeyDisplayString))
                && e.Text != mi.Text;
            protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
            {
                Color mau = e.Item.Enabled ? _t.Text : _t.Disabled;
                if (e.Item.Enabled && LaChuPhimTat(e)) mau = _mauPhimTat;   // phím tắt mờ hơn, kiểu Edge
                e.TextColor = mau;
                e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
                // Căn giữa chữ (cả chữ chính lẫn phím tắt) theo CHIỀU CAO CẢ Ô,
                // giữ nguyên X/Width mà WinForms đã tính -> thẳng hàng với icon
                if (e.Item.IsOnDropDown)
                {
                    Rectangle r = e.TextRectangle;
                    e.TextRectangle = new Rectangle(r.X, 0, r.Width, e.Item.Height);
                    e.TextFormat = (e.TextFormat & ~TextFormatFlags.Bottom)
                                   | TextFormatFlags.VerticalCenter
                                   | TextFormatFlags.SingleLine;
                }
                base.OnRenderItemText(e);
            }
            // Icon cũng căn giữa theo chiều cao cả ô (cùng trục với chữ)
            protected override void OnRenderItemImage(ToolStripItemImageRenderEventArgs e)
            {
                if (e.Item.IsOnDropDown && e.Image != null)
                {
                    Rectangle r = e.ImageRectangle;
                    r.Y = (e.Item.Height - r.Height) / 2;
                    base.OnRenderItemImage(new ToolStripItemImageRenderEventArgs(e.Graphics, e.Item, e.Image, r));
                    return;
                }
                base.OnRenderItemImage(e);
            }
            protected override void OnRenderArrow(ToolStripArrowRenderEventArgs e)
            {
                e.ArrowColor = e.Item!.Enabled ? _t.Text : _t.Disabled;
                base.OnRenderArrow(e);
            }
            protected override void OnRenderItemCheck(ToolStripItemImageRenderEventArgs e)
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                var r = e.ImageRectangle;
                r.Inflate(2, 2);
                using (var path = RoundRect(r, 4))
                    g.FillPath(_brAccent, path);
                g.DrawLines(_penTick, new[]
                {
                    new Point(r.Left + r.Width / 4, r.Top + r.Height / 2),
                    new Point(r.Left + r.Width * 2 / 5, r.Bottom - r.Height / 3),
                    new Point(r.Right - r.Width / 4, r.Top + r.Height / 3)
                });
            }
        }
        //  MODEL MÀU + BẢNG MÀU (tương thích ProfessionalColorTable)
        public sealed class MenuTheme
        {
            public Color Back, Hover, Border, Text, Disabled, Separator, Accent;
            /// <summary>Độ đặc lớp phủ màu trên nền kính mờ (0 = không dùng kính mờ, 255 = đặc hoàn toàn).</summary>
            public int DoMo;
            public MenuTheme(Color back, Color hover, Color border, Color text,
                             Color disabled, Color separator, Color accent, int doMo = 0)
            {
                Back = back; Hover = hover; Border = border; Text = text;
                Disabled = disabled; Separator = separator; Accent = accent;
                DoMo = Math.Clamp(doMo, 0, 255);
            }
        }
        private sealed class ThemeColorTable : ProfessionalColorTable
        {
            private readonly MenuTheme _t;
            public ThemeColorTable(MenuTheme t) { _t = t; UseSystemColors = false; }
            public override Color ImageMarginGradientBegin => _t.Back;
            public override Color ImageMarginGradientMiddle => _t.Back;
            public override Color ImageMarginGradientEnd => _t.Back;
            public override Color ToolStripDropDownBackground => _t.Back;
            public override Color MenuBorder => _t.Border;
            public override Color MenuItemSelected => _t.Hover;
            public override Color MenuItemSelectedGradientBegin => _t.Hover;
            public override Color MenuItemSelectedGradientEnd => _t.Hover;
            public override Color MenuItemBorder => _t.Hover;
            public override Color SeparatorDark => _t.Separator;
            public override Color SeparatorLight => _t.Back;
        }
    }
}