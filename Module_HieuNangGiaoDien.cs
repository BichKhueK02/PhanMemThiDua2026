// TÓM TẮT MODULE Module_HieuNangGiaoDien (tự sinh bằng công cụ quét Roslyn E:\25. TomTatModule, không sửa tay, chạy lại công cụ để cập nhật)
// Khai báo: Module_KhoGiaoDien (static class), FormKho (class), Module_NhuongUI (static class), Module_CauHinhMay (static class), Module_UuTienDangNhap (static class), Module_JitSong (static class), Module_LuoiAo (static class), Module_TamDungBoCuc (static class), Module_ComboNhanh (static class), Module_DonBoNhoRanh (static class)
// Được dùng ở 56 tệp: 19 form, 36 module, 1 tệp khác.
//    Các form gọi: Form_Loading, Form1_1_HeThong_DangNhap, Form1_5_HeThong_KhungChinh, Form1_6_HeThong_TrangChu, Form1_9_HeThong_NhatKy,
//       Form2_2_PhanLoai_DanhSach, Form3_1_ThiDua_Vo, Form3_2_ThiDua_CaNhan, Form3_4_ThiDua_CaNhanNamCu, Form4_1_KhenThuong_Vo,
//       Form4_2_KhenThuong_CaNhan, Form4_3_KhenThuong_TapThe, Form4_4_KhenThuong_CaNhanNamCu, Form4_5_KhenThuong_TapTheNamCu,
//       Form4_6_KhenThuong_ChiTiet, Form5_1_BaNhat_Vo, Form5_2_BaNhat_QuanLy, Form5_3_BaNhat_SoVang, Form6_1_CaiDat_TrangChinh
//    Các module gọi: Module_BieuTuong, Module_BoCucThichUng, Module_GiaoDien_1_1_HeThong_DangNhap, Module_GiaoDien_1_5_HeThong_KhungChinh,
//       Module_GiaoDien_1_6_HeThong_TrangChu, Module_GiaoDien_1_7_HeThong_ThongTinNguoiDung, Module_GiaoDien_1_8_HeThong_TaiKhoanDaDangKy,
//       Module_GiaoDien_1_9_HeThong_NhatKy, Module_GiaoDien_2_2_PhanLoai_DanhSach, Module_GiaoDien_2_6_PhanLoai_XuatSangThongKe,
//       Module_GiaoDien_3_2_ThiDua_CaNhan, Module_GiaoDien_3_3_ThiDua_TapThe, Module_GiaoDien_3_4_ThiDua_CaNhanNamCu,
//       Module_GiaoDien_3_5_ThiDua_TapTheNamCu, Module_GiaoDien_3_8_ThiDua_KetQuaTuan, Module_GiaoDien_3_9_ThiDua_TinhPhanLoaiThang,
//       Module_GiaoDien_4_2_KhenThuong_CaNhan, Module_GiaoDien_4_3_KhenThuong_TapThe, Module_GiaoDien_4_5_KhenThuong_TapTheNamCu,
//       Module_GiaoDien_5_2_3_BaNhat_QuanLyVaSoVang, Module_GiaoDien_6_1_CaiDat_TrangChinh, Module_GiaoDien_6_2_CaiDat_DanhSachDonVi,
//       Module_GiaoDien_6_3_CaiDat_DonViTrucThuoc, Module_GiaoDien_6_5_CaiDat_ChiHuyKyDuyet, Module_GiaoDien_6_6_CaiDat_TinhThanhPho,
//       Module_GiaoDien_6_8_CaiDat_TyLeQuyDinhE29, Module_GiaoDien_6_9_CaiDat_TyLeBanChiHuy, Module_GiaoDien_6_10_CaiDat_TyLeBaNhat,
//       Module_GiaoDien_6_11_CaiDat_TyLeXetThiDuaNam, Module_GiaoDien_6_14_CaiDat_GoCaiDat, Module_GiaoDien_7_3_CongCu_ChuyenGiaoDuLieu,
//       Module_HeThong, Module_HopThoaiXanhLa, Module_HoSoThiDua, Module_ThanhTienTrinh, Module_TyLeDpi
//    Tệp khác gọi: Program
//    (Module dùng rộng: mỗi mục dưới đây chỉ ghi tên tệp gọi; tìm hàm gọi cụ thể bằng Find All References / Shift+F12.)
// 1. Thuộc tính Module_CauHinhMay.MayManh được dùng ở 1 tệp: Form1_5_HeThong_KhungChinh
// 2. Thuộc tính Module_CauHinhMay.MayYeu được dùng ở 1 tệp: Form1_5_HeThong_KhungChinh
// 3. Thuộc tính Module_CauHinhMay.NhipKhungHinhMs được dùng ở 4 tệp: Form_Loading, Module_HeThong, Module_HopThoaiXanhLa, Module_ThanhTienTrinh
// 4. Hàm Module_ComboNhanh.ApDung được gọi ở 1 tệp: Module_BieuTuong
// 5. Hàm Module_DonBoNhoRanh.BatDau được gọi ở 1 tệp: Program
// 6. Hàm Module_JitSong.BatDauNen được gọi ở 1 tệp: Form1_1_HeThong_DangNhap
// 7. Hàm Module_KhoGiaoDien.ChupAnhTrang được gọi ở 1 tệp: Form1_5_HeThong_KhungChinh
// 8. Hàm Module_KhoGiaoDien.DatKichThuoc được gọi ở 1 tệp: Form1_5_HeThong_KhungChinh
// 9. Hàm Module_KhoGiaoDien.DuaVaoKho được gọi ở 3 tệp: Form1_5_HeThong_KhungChinh, Form3_2_ThiDua_CaNhan, Form4_2_KhenThuong_CaNhan
// 10. Hàm Module_KhoGiaoDien.DuaVeVungChua được gọi ở 2 tệp: Form3_1_ThiDua_Vo, Form4_1_KhenThuong_Vo
// 11. Hàm Module_KhoGiaoDien.Huy được gọi ở 1 tệp: Form1_5_HeThong_KhungChinh
// 12. Hàm Module_KhoGiaoDien.LaTrongKho được gọi ở 8 tệp: Form1_5_HeThong_KhungChinh, Form1_6_HeThong_TrangChu, Form1_9_HeThong_NhatKy,
//       Form3_1_ThiDua_Vo, Form3_2_ThiDua_CaNhan, Form4_1_KhenThuong_Vo, Form4_6_KhenThuong_ChiTiet, Form6_1_CaiDat_TrangChinh
// 13. Hàm Module_KhoGiaoDien.LayAnhKho được gọi ở 1 tệp: Form1_5_HeThong_KhungChinh
// 14. Hàm Module_KhoGiaoDien.NapTruocTrangCon được gọi ở 2 tệp: Form3_1_ThiDua_Vo, Form4_1_KhenThuong_Vo
// 15. Hàm Module_KhoGiaoDien.ShowTrongKho được gọi ở 5 tệp: Form1_5_HeThong_KhungChinh, Form3_1_ThiDua_Vo, Form3_2_ThiDua_CaNhan,
//       Form4_1_KhenThuong_Vo, Form4_2_KhenThuong_CaNhan
// 16. Hàm Module_KhoGiaoDien.VeLaiNgay được gọi ở 2 tệp: Form1_5_HeThong_KhungChinh, Form4_1_KhenThuong_Vo
// 17. Hàm Module_KhoGiaoDien.VeNong được gọi ở 3 tệp: Form1_5_HeThong_KhungChinh, Form3_2_ThiDua_CaNhan, Form6_1_CaiDat_TrangChinh
// 18. Hàm Module_KhoGiaoDien.XoaAnhKho được gọi ở 1 tệp: Form1_5_HeThong_KhungChinh
// 19. Hàm Module_LuoiAo.DatSoDong được gọi ở 4 tệp: Form3_2_ThiDua_CaNhan, Form3_4_ThiDua_CaNhanNamCu, Form4_2_KhenThuong_CaNhan,
//       Form4_4_KhenThuong_CaNhanNamCu
// 20. Hàm Module_LuoiAo.TamDungVe được gọi ở 6 tệp: Form3_2_ThiDua_CaNhan, Form3_4_ThiDua_CaNhanNamCu, Form4_2_KhenThuong_CaNhan,
//       Form4_3_KhenThuong_TapThe, Form4_4_KhenThuong_CaNhanNamCu, Form4_5_KhenThuong_TapTheNamCu
// 21. Hàm Module_NhuongUI.BaoKhoChinhXong được gọi ở 1 tệp: Form1_5_HeThong_KhungChinh
// 22. Hàm Module_NhuongUI.ChoKhoChinhXongAsync được gọi ở 5 tệp: Form2_2_PhanLoai_DanhSach, Form3_1_ThiDua_Vo, Form3_2_ThiDua_CaNhan,
//       Form4_1_KhenThuong_Vo, Module_HoSoThiDua
// 23. Hàm Module_NhuongUI.ChoRanhAsync được gọi ở 6 tệp: Form1_5_HeThong_KhungChinh, Form3_1_ThiDua_Vo, Form3_2_ThiDua_CaNhan, Form4_1_KhenThuong_Vo,
//       Form5_1_BaNhat_Vo, Module_HoSoThiDua
// 24. Hàm Module_NhuongUI.GiuLuotChoTrangConAsync được gọi ở 2 tệp: Form3_1_ThiDua_Vo, Form4_1_KhenThuong_Vo
// 25. Hàm Module_NhuongUI.GiuLuotKhiTrangRanhAsync được gọi ở 4 tệp: Form2_2_PhanLoai_DanhSach, Form3_2_ThiDua_CaNhan, Form4_2_KhenThuong_CaNhan,
//       Module_HoSoThiDua
// 26. Hàm Module_NhuongUI.MsKeTuLanThaoTacCuoi được gọi ở 1 tệp: Form5_1_BaNhat_Vo
// 27. Biến Module_NhuongUI.TangToc được dùng ở 3 tệp: Form1_1_HeThong_DangNhap, Form1_5_HeThong_KhungChinh, Module_GiaoDien_1_5_HeThong_KhungChinh
// 28. Hàm Module_NhuongUI.TaoHandleTheoLatAsync được gọi ở 8 tệp: Form1_5_HeThong_KhungChinh, Form3_1_ThiDua_Vo, Form3_2_ThiDua_CaNhan,
//       Form4_1_KhenThuong_Vo, Form4_2_KhenThuong_CaNhan, Form5_1_BaNhat_Vo, Form6_1_CaiDat_TrangChinh, Module_HoSoThiDua
// 29. Hàm Module_TamDungBoCuc.ChayKhongDanTrang được gọi ở 32 tệp: Form5_2_BaNhat_QuanLy, Form5_3_BaNhat_SoVang, Module_BoCucThichUng,
//       Module_GiaoDien_1_1_HeThong_DangNhap, Module_GiaoDien_1_6_HeThong_TrangChu, Module_GiaoDien_1_7_HeThong_ThongTinNguoiDung,
//       Module_GiaoDien_1_8_HeThong_TaiKhoanDaDangKy, Module_GiaoDien_1_9_HeThong_NhatKy, Module_GiaoDien_2_2_PhanLoai_DanhSach,
//       Module_GiaoDien_2_6_PhanLoai_XuatSangThongKe, Module_GiaoDien_3_2_ThiDua_CaNhan, Module_GiaoDien_3_3_ThiDua_TapThe,
//       Module_GiaoDien_3_4_ThiDua_CaNhanNamCu, Module_GiaoDien_3_5_ThiDua_TapTheNamCu, Module_GiaoDien_3_8_ThiDua_KetQuaTuan,
//       Module_GiaoDien_3_9_ThiDua_TinhPhanLoaiThang, Module_GiaoDien_4_2_KhenThuong_CaNhan, Module_GiaoDien_4_3_KhenThuong_TapThe,
//       Module_GiaoDien_4_5_KhenThuong_TapTheNamCu, Module_GiaoDien_5_2_3_BaNhat_QuanLyVaSoVang, Module_GiaoDien_6_1_CaiDat_TrangChinh,
//       Module_GiaoDien_6_2_CaiDat_DanhSachDonVi, Module_GiaoDien_6_3_CaiDat_DonViTrucThuoc, Module_GiaoDien_6_5_CaiDat_ChiHuyKyDuyet,
//       Module_GiaoDien_6_6_CaiDat_TinhThanhPho, Module_GiaoDien_6_8_CaiDat_TyLeQuyDinhE29, Module_GiaoDien_6_9_CaiDat_TyLeBanChiHuy,
//       Module_GiaoDien_6_10_CaiDat_TyLeBaNhat, Module_GiaoDien_6_11_CaiDat_TyLeXetThiDuaNam, Module_GiaoDien_6_14_CaiDat_GoCaiDat,
//       Module_GiaoDien_7_3_CongCu_ChuyenGiaoDuLieu, Module_TyLeDpi
// 30. Hàm Module_UuTienDangNhap.Bat được gọi ở 1 tệp: Form1_1_HeThong_DangNhap
// 31. Hàm Module_UuTienDangNhap.NhuongAsync được gọi ở 2 tệp: Form1_5_HeThong_KhungChinh, Module_GiaoDien_1_5_HeThong_KhungChinh
// 32. Hàm Module_UuTienDangNhap.NhuongNen được gọi ở 1 tệp: Program
// 33. Kiểu PhamViTamDungVe được dùng ở 4 tệp: Form3_2_ThiDua_CaNhan, Form3_4_ThiDua_CaNhanNamCu, Form4_2_KhenThuong_CaNhan,
//       Form4_4_KhenThuong_CaNhanNamCu
// HẾT TÓM TẮT MODULE Module_HieuNangGiaoDien
// Tệp gộp (2026-11-30) từ 6 module: Module_KhoGiaoDien, Module_NhuongUI, Module_UuTienDangNhap, Module_JitSong, Module_LuoiAo, Module_TamDungBoCuc. Mỗi phần sau phần đầu bắt đầu bằng dòng "═══ Phần gộp từ ...".
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Reflection;
using System.Runtime.CompilerServices;
namespace PhanMemThiDua2026
{
    /// <summary>
    /// "KHO GIAO DIỆN TRONG RAM": các trang nặng (Trang chủ, Phân loại, Thống kê, Khen thưởng, Nhật ký, Cài đặt) được dựng,
    /// chạy Load, NẠP DỮ LIỆU và VẼ THẬT một lần ngay từ lúc người dùng còn ở màn hình đăng nhập, trong một cửa sổ chứa ẩn.
    /// Khi đăng nhập / bấm menu, Form1_5_HeThong_KhungChinh chỉ việc "nhấc" trang từ kho sang (đổi cha của cửa sổ, KHÔNG dựng lại, KHÔNG nạp lại).
    ///
    /// Cửa sổ kho:
    ///  - bình thường ẨN hẳn: form con vẫn chạy Load/dàn trang đúng kích thước, nhưng mọi lệnh Focus() đều vô hiệu
    ///    (CanFocus = false) => không bao giờ giật mất con trỏ khỏi ô Mật khẩu;
    ///  - chỉ HIỆN trong tích tắc (đồng bộ, không bơm thông điệp) để vẽ thật một lần: bị "cloak" (DWM giữ ảnh, không đưa lên
    ///    màn hình), nằm ngoài màn hình, kiểu cửa sổ công cụ không kích hoạt, không có nút trên thanh tác vụ.
    /// Lần vẽ thật đầu tiên là lần chậm nhất (Krypton tạo bút vẽ/phông/ảnh đệm, lưới đo cột...) -> làm sẵn ở đây,
    /// lúc hiện cho người dùng chỉ còn là vẽ lại.
    /// </summary>
    internal static class Module_KhoGiaoDien
    {
        private static FormKho? _kho;
        public static FormKho Lay()
        {
            var k = _kho;
            if (k == null || k.IsDisposed)
            {
                k = _kho = new FormKho();
                _ = k.Handle;   // tạo handle (kèm cloak) ngay, cửa sổ vẫn ẩn
                // Trang vào kho được bo góc / tô viền y như khi nằm trong Form1_5_HeThong_KhungChinh (Form1_5_HeThong_KhungChinh áp cho control thêm vào nó; nay trang
                // vào kho trước nên kho phải áp). Mỗi control chỉ xử lý 1 lần, đưa sang Form1_5_HeThong_KhungChinh không xử lý lại.
                Module_GiaoDienBoTron.ApDung(k);
            }
            return k;
        }
        /// <summary>Control có đang nằm trong kho (chưa được đưa ra Form1_5_HeThong_KhungChinh) không.</summary>
        public static bool LaTrongKho(Control? c)
        {
            var k = _kho;
            if (c == null || k == null || k.IsDisposed) return false;
            for (Control? p = c.Parent; p != null; p = p.Parent)
                if (ReferenceEquals(p, k)) return true;
            return false;
        }
        /// <summary>Đưa form con vào kho (chưa Show). Form đã ở chỗ khác (Form1_5_HeThong_KhungChinh) thì không động tới.</summary>
        public static void DuaVaoKho(Form f)
        {
            var k = Lay();
            if (f.TopLevel) f.TopLevel = false;
            if (f.FormBorderStyle != FormBorderStyle.None) f.FormBorderStyle = FormBorderStyle.None;
            if (f.Dock != DockStyle.Fill) f.Dock = DockStyle.Fill;
            if (f.Parent == null) k.Controls.Add(f);
        }
        private static readonly System.Reflection.MethodInfo? _createControlBool =
            typeof(Control).GetMethod("CreateControl",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic,
                null, new[] { typeof(bool) }, null);
        /// <summary>
        /// Show() một form con khi cửa sổ chứa đang ẩn thì WinForms KHÔNG chạy CreateControl -> sự kiện Load không chạy
        /// (Load chỉ chạy khi form "thật sự" hiện). Gọi CreateControl(fIgnoreVisible: true) - đúng đường WinForms dùng nội bộ:
        /// Load chạy đúng 1 lần như bình thường (WinForms tự chặn chạy lại khi form được hiện thật).
        /// </summary>
        public static void ShowTrongKho(Form f)
        {
            f.Show();
            if (f.IsDisposed || !LaTrongKho(f)) return;
            try { _createControlBool?.Invoke(f, new object[] { true }); }
            catch (Exception ex) { Debug.WriteLine("[Kho] CreateControl: " + (ex.InnerException ?? ex).Message); }
        }
        /// <summary>
        /// Trang con của thanh menu hàng 2 (Form3_1/Form4_1): chạy TRƯỚC phần Load (cấu hình lưới, nạp combo, đọc dữ liệu) trong kho ẩn
        /// rồi ẩn lại, đúng cỡ vùng chứa thật. Lần bấm đầu chỉ còn đổi cha + vẽ, như mở lại trang đã từng xem (đo 16/12: máy yếu
        /// giả lập, lần đầu 0,7–1,5 s => mở lại ~0,1–0,2 s). Không Focus được trong kho nên không giật con trỏ của người dùng.
        /// Trả false nếu không làm (form đã hiện / đang nằm ở nơi khác).
        /// </summary>
        public static bool NapTruocTrangCon(Form f, Size coVungChua)
        {
            if (f.IsDisposed || f.Visible) return false;
            var k = Lay();
            if (f.Parent != null && !ReferenceEquals(f.Parent, k)) f.Parent.Controls.Remove(f);
            // Không Dock trong kho (kho rộng hơn vùng chứa): đặt đúng cỡ thật để lúc đưa ra khỏi dàn trang lại
            if (f.Dock != DockStyle.None) f.Dock = DockStyle.None;
            if (coVungChua.Width > 0 && coVungChua.Height > 0) f.Bounds = new Rectangle(Point.Empty, coVungChua);
            if (f.Parent == null) k.Controls.Add(f);
            ShowTrongKho(f);
            if (!f.IsDisposed) f.Hide();   // lần hiện thật đi đúng đường "mở lại trang" (VisibleChanged/làm mới như cũ)
            return !f.IsDisposed;
        }
        /// <summary>Đưa trang con (có thể đang nằm trong kho sau <see cref="NapTruocTrangCon"/>) về vùng chứa thật, Dock Fill. Gọi khi trang còn ẩn.</summary>
        public static void DuaVeVungChua(Form f, Control vungChua)
        {
            if (f.IsDisposed) return;
            if (!ReferenceEquals(f.Parent, vungChua)) vungChua.Controls.Add(f);
            if (f.Dock != DockStyle.Fill) f.Dock = DockStyle.Fill;
        }
        /// <summary>Kích thước vùng chứa trang con (= PanelContainer của Form1_5_HeThong_KhungChinh) để mọi trang được dàn đúng cỡ thật.</summary>
        public static void DatKichThuoc(Size s)
        {
            if (s.Width < 300 || s.Height < 200) return;
            var k = Lay();
            if (k.ClientSize != s) k.ClientSize = s;
        }
        /// <summary>
        /// Vẽ thật 1 lần form con đang nằm trong kho (đồng bộ). Kho chỉ hiện (cloak + ngoài màn hình + không kích hoạt)
        /// trong đúng thời gian vẽ rồi ẩn lại ngay, không có thông điệp nào khác được xử lý xen giữa.
        /// </summary>
        public static void VeNong(Control f)
        {
            var k = _kho;
            if (k == null || k.IsDisposed || !k.IsHandleCreated || !LaTrongKho(f)) return;
            var sw = Stopwatch.StartNew();
            try
            {
                f.BringToFront();
                k.HienTam(true);
                RedrawWindow(k.Handle, IntPtr.Zero, IntPtr.Zero,
                    RDW_INVALIDATE | RDW_ERASE | RDW_FRAME | RDW_ALLCHILDREN | RDW_UPDATENOW);
            }
            catch (Exception ex) { Debug.WriteLine("[Kho] VeNong: " + ex.Message); }
            finally
            {
                try { k.HienTam(false); } catch { }
            }
            Debug.WriteLine($"[Kho] vẽ nóng {f.GetType().Name}: {sw.ElapsedMilliseconds} ms");
        }
        // ===== ẢNH TRANG CHỤP SẴN TRONG KHO (cho LẦN ĐẦU mở trang) =====
        // Form1_5_HeThong_KhungChinh nhớ ảnh của trang lúc RỜI trang đó, nên lần đầu bấm vào một trang chưa có ảnh: người dùng nhìn trang cũ
        // đứng yên ~110 ms (vẽ lại lưới Krypton) rồi mới thấy trang mới. Lúc kho vẽ thật lần đầu, trang đã được vẽ vào bề mặt riêng
        // của cửa sổ kho (DWM giữ bề mặt cả khi cửa sổ bị cloak / nằm ngoài màn hình) => chép lại ngay bằng PrintWindow từ CHÍNH cửa sổ kho
        // (không chụp màn hình). Ảnh chỉ nằm trong RAM, dùng đúng 1 lần (lần đầu mở trang) rồi hủy.
        private static readonly Dictionary<Type, Bitmap> _anhKho = new();
        [DllImport("user32.dll")] private static extern bool PrintWindow(IntPtr hwnd, IntPtr hdc, uint flags);
        /// <summary>
        /// Chụp ảnh trang đang nằm trong kho (đã vẽ thật lần đầu) để lần đầu mở trang hiện ngay. Là một bước RIÊNG của kho
        /// (~100 ms, chờ lúc rảnh), không gộp vào bước vẽ: gộp thì khối việc trên luồng giao diện dài gấp đôi (đo 14/12).
        /// </summary>
        public static void ChupAnhTrang(Control f)
        {
            var k = _kho;
            if (k == null || k.IsDisposed || !k.IsHandleCreated || !LaTrongKho(f)) return;
            try
            {
                f.BringToFront();
                k.HienTam(true);
                LuuAnhKho(k, f);
            }
            catch (Exception ex) { Debug.WriteLine("[Kho] ChupAnhTrang: " + ex.Message); }
            finally
            {
                try { k.HienTam(false); } catch { }
            }
        }
        private static void LuuAnhKho(FormKho k, Control f)
        {
            Bitmap? anh = null;
            try
            {
                Rectangle r = f.Bounds;
                if (r.Width < 40 || r.Height < 40 || r.X < 0 || r.Y < 0 ||
                    r.Right > k.ClientSize.Width || r.Bottom > k.ClientSize.Height) return;
                // Chép từ BỀ MẶT DWM của chính cửa sổ kho (PW_RENDERFULLCONTENT). BitBlt từ DC cửa sổ không dùng được: cửa sổ nằm
                // ngoài màn hình nên DC trả về ảnh đen (đo 14/12).
                using var toanBo = new Bitmap(k.ClientSize.Width, k.ClientSize.Height, System.Drawing.Imaging.PixelFormat.Format32bppRgb);
                bool ok;
                using (var g = Graphics.FromImage(toanBo))
                {
                    IntPtr d = g.GetHdc();
                    try { ok = PrintWindow(k.Handle, d, 1 | 2 /*PW_CLIENTONLY | PW_RENDERFULLCONTENT*/); }
                    finally { g.ReleaseHdc(d); }
                }
                anh = new Bitmap(r.Width, r.Height, System.Drawing.Imaging.PixelFormat.Format32bppRgb);
                using (var g = Graphics.FromImage(anh)) g.DrawImage(toanBo, new Rectangle(0, 0, r.Width, r.Height), r, GraphicsUnit.Pixel);
                if (ok) VaVungDen(anh, f, f);
                // Ảnh trống (một màu: bề mặt chưa có nội dung) thì bỏ: thà giữ hình trang cũ còn hơn chớp một mảng trắng/đen
                if (!ok || LaAnhMotMau(anh) || CoVungDen(anh)) return;
                var loai = f.GetType();
                if (_anhKho.TryGetValue(loai, out var cu)) cu.Dispose();
                _anhKho[loai] = anh;
                anh = null;
            }
            catch (Exception ex) { Debug.WriteLine("[Kho] chụp ảnh trang: " + ex.Message); }
            finally { anh?.Dispose(); }
        }
        // PrintWindow bỏ trống (đen) một số cửa sổ con (thanh thẻ ToolStrip, thanh trạng thái, trang lồng): cho riêng control đó tự vẽ vào đúng chỗ
        private static void VaVungDen(Bitmap anh, Control goc, Control c)
        {
            foreach (Control con in c.Controls)
            {
                if (!con.Visible || con.Width < 4 || con.Height < 4) continue;
                Rectangle r = goc.RectangleToClient(con.RectangleToScreen(con.ClientRectangle));
                r.Intersect(new Rectangle(0, 0, anh.Width, anh.Height));
                if (r.Width < 4 || r.Height < 4) continue;
                if (LaDen(anh.GetPixel(r.X + r.Width / 2, r.Y + r.Height / 2)) && LaDen(anh.GetPixel(r.X + 2, r.Y + 2)))
                {
                    try
                    {
                        using var tam = new Bitmap(con.Width, con.Height, System.Drawing.Imaging.PixelFormat.Format32bppRgb);
                        con.DrawToBitmap(tam, new Rectangle(0, 0, con.Width, con.Height));
                        Rectangle rCon = goc.RectangleToClient(con.RectangleToScreen(new Rectangle(0, 0, con.Width, con.Height)));
                        using var g = Graphics.FromImage(anh);
                        g.DrawImageUnscaled(tam, rCon.Location);
                    }
                    catch (Exception ex) { Debug.WriteLine("[Kho] vá vùng đen: " + ex.Message); }
                }
                else VaVungDen(anh, goc, con);
            }
        }
        private static bool LaDen(Color m) => (m.ToArgb() & 0xFFFFFF) == 0;
        /// <summary>Còn mảng đen (vùng chưa vẽ) đáng kể => không dùng ảnh (giao diện phần mềm không có nền đen thuần).</summary>
        private static bool CoVungDen(Bitmap b)
        {
            int den = 0, tong = 0;
            for (int y = 2; y < b.Height; y += 12)
                for (int x = 2; x < b.Width; x += 12) { tong++; if (LaDen(b.GetPixel(x, y))) den++; }
            return den * 200 > tong;   // > 0,5%
        }
        private static bool LaAnhMotMau(Bitmap b)
        {
            int goc = b.GetPixel(b.Width / 2, b.Height / 2).ToArgb();
            for (int i = 1; i <= 8; i++)
                for (int j = 1; j <= 8; j++)
                    if (b.GetPixel(b.Width * i / 9, b.Height * j / 9).ToArgb() != goc) return false;
            return true;
        }
        /// <summary>Lấy (và nhường quyền giữ) ảnh chụp sẵn của trang <paramref name="loai"/> lúc vẽ trong kho; null nếu không có.</summary>
        public static Bitmap? LayAnhKho(Type loai)
        {
            if (!_anhKho.Remove(loai, out var anh)) return null;
            return anh;
        }
        /// <summary>Bỏ mọi ảnh chụp sẵn (đổi cỡ / đổi năm / đổi chế độ: ảnh không còn đúng).</summary>
        public static void XoaAnhKho()
        {
            foreach (var a in _anhKho.Values) a.Dispose();
            _anhKho.Clear();
        }
        public static void Huy()
        {
            XoaAnhKho();
            var k = Interlocked.Exchange(ref _kho, null);
            if (k == null || k.IsDisposed) return;
            try { k.Dispose(); } catch { }
        }
        // ================= VẼ MƯỢT KHI CHUYỂN TRANG =================
        [DllImport("user32.dll")] private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);
        [DllImport("user32.dll")] private static extern bool RedrawWindow(IntPtr hWnd, IntPtr lprcUpdate, IntPtr hrgnUpdate, uint flags);
        [DllImport("user32.dll", EntryPoint = "GetWindowLongPtrW")] private static extern IntPtr GetWindowLongPtr(IntPtr hWnd, int nIndex);
        [DllImport("user32.dll", EntryPoint = "SetWindowLongPtrW")] private static extern IntPtr SetWindowLongPtr(IntPtr hWnd, int nIndex, IntPtr v);
        private const int WM_SETREDRAW = 0x000B, GWL_EXSTYLE = -20;
        private const long WS_EX_COMPOSITED = 0x02000000L;
        private const uint RDW_INVALIDATE = 0x1, RDW_ERASE = 0x4, RDW_FRAME = 0x400, RDW_ALLCHILDREN = 0x80, RDW_UPDATENOW = 0x100;
        /// <summary>Đặt false nếu thấy lỗi vẽ khi chuyển trang: quay về vẽ lại đồng bộ thường (vẫn nhanh hơn bản cũ).</summary>
        // Đã đo A/B (hieunang-20261122.log, 09:00 và 09:02): vẽ thường KHÔNG nhanh hơn vẽ tổng hợp (cùng ~100–150 ms/trang
        // 1748×940) => giữ vẽ tổng hợp (không xé hình). Chi phí nằm ở bản thân việc vẽ các control Krypton/lưới.
        private const bool DungVeTongHop = true;
        /// <summary>
        /// Bật lại vẽ và vẽ NGAY TOÀN BỘ vùng chứa trong 1 lượt (thay cho Invalidate: vẽ dần từng control theo vòng lặp
        /// thông điệp, xen kẽ với việc nạp dữ liệu -> người dùng thấy trang "vẽ từng mảng").
        /// Trong lượt vẽ này tạm bật WS_EX_COMPOSITED: Windows vẽ cả cây control vào 1 bộ đệm rồi mới đưa lên màn hình
        /// một lần => hết cảnh vẽ dần. Gỡ cờ ngay sau đó (bật thường trực sẽ làm Krypton vẽ lại liên tục).
        /// </summary>
        public static void VeLaiNgay(Control c)
        {
            if (!c.IsHandleCreated || c.IsDisposed) return;
            IntPtr h = c.Handle;
            SendMessage(h, WM_SETREDRAW, (IntPtr)1, IntPtr.Zero);
            long ex = 0;
            bool daThem = false;
            try
            {
                if (DungVeTongHop)
                {
                    ex = GetWindowLongPtr(h, GWL_EXSTYLE).ToInt64();
                    if ((ex & WS_EX_COMPOSITED) == 0)
                    {
                        SetWindowLongPtr(h, GWL_EXSTYLE, (IntPtr)(ex | WS_EX_COMPOSITED));
                        daThem = true;
                    }
                }
                RedrawWindow(h, IntPtr.Zero, IntPtr.Zero, RDW_INVALIDATE | RDW_ERASE | RDW_FRAME | RDW_ALLCHILDREN | RDW_UPDATENOW);
            }
            catch (Exception e) { Debug.WriteLine("[VeLaiNgay] " + e.Message); c.Invalidate(true); }
            finally
            {
                if (daThem)
                {
                    try { SetWindowLongPtr(h, GWL_EXSTYLE, (IntPtr)ex); } catch { }
                }
            }
        }
    }
    /// <summary>Cửa sổ chứa ẩn của kho giao diện. Không bao giờ được kích hoạt, không lên thanh tác vụ, không hiện lên màn hình.</summary>
    internal sealed class FormKho : Form
    {
        [DllImport("dwmapi.dll")] private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int val, int size);
        [DllImport("user32.dll")] private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);
        [DllImport("user32.dll")] private static extern IntPtr SetActiveWindow(IntPtr hWnd);
        [DllImport("user32.dll")] private static extern bool IsWindow(IntPtr hWnd);
        private const int DWMWA_CLOAK = 13, SW_HIDE = 0, SW_SHOWNOACTIVATE = 4;
        private const int WS_EX_TOOLWINDOW = 0x80, WS_EX_NOACTIVATE = 0x08000000;
        private const int WM_ACTIVATE = 0x0006, WM_MOUSEACTIVATE = 0x0021, MA_NOACTIVATE = 3;
        public FormKho()
        {
            Text = "Kho giao diện";
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            Location = new Point(-20000, -20000);   // dù Windows không hỗ trợ cloak cũng không bao giờ lọt vào màn hình
            ClientSize = new Size(1264, 640);
            DoubleBuffered = true;
        }
        protected override bool ShowWithoutActivation => true;
        protected override CreateParams CreateParams
        {
            get
            {
                var cp = base.CreateParams;
                cp.ExStyle |= WS_EX_TOOLWINDOW | WS_EX_NOACTIVATE;
                return cp;
            }
        }
        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            try { int v = 1; DwmSetWindowAttribute(Handle, DWMWA_CLOAK, ref v, sizeof(int)); } catch { }
        }
        /// <summary>Hiện/ẩn ở mức Windows, không kích hoạt.</summary>
        internal void HienTam(bool hien)
        {
            if (!IsHandleCreated) return;
            ShowWindow(Handle, hien ? SW_SHOWNOACTIVATE : SW_HIDE);
        }
        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_MOUSEACTIVATE) { m.Result = (IntPtr)MA_NOACTIVATE; return; }
            if (m.Msg == WM_ACTIVATE && (m.WParam.ToInt64() & 0xFFFF) != 0)
            {
                // Chốt chặn: nếu vì lý do nào đó kho bị kích hoạt, trả ngay quyền kích hoạt cho cửa sổ trước đó (form đăng nhập...)
                IntPtr truoc = m.LParam;
                base.WndProc(ref m);
                if (truoc != IntPtr.Zero && IsWindow(truoc)) SetActiveWindow(truoc);
                Debug.WriteLine("[Kho] bị kích hoạt -> trả lại cửa sổ trước");
                return;
            }
            base.WndProc(ref m);
        }
    }
}

// ════════════════════ Phần gộp từ Module_NhuongUI.cs (2026-11-30) ════════════════════
namespace PhanMemThiDua2026
{
    /// <summary>
    /// Điều phối công việc "nạp trước" trên luồng giao diện sao cho KHÔNG tranh chấp với người dùng.
    ///
    /// Vấn đề gốc: nạp trước Form1_5_HeThong_KhungChinh + 5 trang con bắt buộc chạy trên luồng UI (WinForms không cho dựng Form ở
    /// luồng khác). Nếu chỉ nghỉ 15 ms giữa các bước thì máy gần như bị "bận liên tục" trong vài giây, và
    /// lúc người dùng gõ mật khẩu / bấm Đăng nhập thì chuột-bàn phím phải chờ hết khối đang dựng -> khựng.
    ///
    /// Cách làm: trước MỖI bước nặng, chờ cho đến khi người dùng đã ngừng thao tác một lúc (mặc định 180 ms)
    /// và dọn sạch hàng đợi thông điệp; công việc dài (tạo handle hàng trăm control) được chia lát ~8 ms,
    /// giữa các lát trả lại vòng lặp thông điệp để phím/chuột được xử lý ngay.
    /// </summary>
    internal static class Module_NhuongUI
    {
        [StructLayout(LayoutKind.Sequential)]
        private struct LASTINPUTINFO
        {
            public uint cbSize;
            public uint dwTime;
        }
        [DllImport("user32.dll")]
        private static extern bool GetLastInputInfo(ref LASTINPUTINFO plii);
        /// <summary>
        /// Chế độ TĂNG TỐC: bật khi người dùng đã bấm Đăng nhập. Lúc này người dùng đang CHỜ nên không nhường nữa:
        /// bỏ qua chờ "rảnh tay", chia lát dài hơn và nhường bằng Task.Yield (không chờ đồng hồ ~15 ms của Task.Delay).
        /// Do Module_GiaoDien_1_5_HeThong_KhungChinh bật/tắt; luôn được tắt lại khi việc dựng Form1_5_HeThong_KhungChinh kết thúc.
        /// </summary>
        public static volatile bool TangToc;
        // ---------------- Tín hiệu "kho giao diện chính đã nạp xong" ----------------
        // Các trang con cấp 2 (Form4_1_KhenThuong_Vo dựng sẵn Form4_3_KhenThuong_TapThe/50/51/34, Form3_1_ThiDua_Vo dựng sẵn Form3_3_ThiDua_TapThe/59/46) trước đây chạy SONG SONG với kho
        // chính ngay sau đăng nhập => các khối 200–430 ms chen vào đúng lúc người dùng bắt đầu bấm (đo: hieunang 22/11 09:23).
        // Nay chúng chờ tín hiệu này: kho chính (5 trang hay dùng) xong hẳn rồi mới tới lượt trang con cấp 2.
        private static readonly TaskCompletionSource _khoChinhXong = new(TaskCreationOptions.RunContinuationsAsynchronously);
        /// <summary>Form1_5_HeThong_KhungChinh gọi khi lượt nạp kho chính sau đăng nhập kết thúc (xong hoặc dừng). Gọi nhiều lần an toàn.</summary>
        public static void BaoKhoChinhXong() => _khoChinhXong.TrySetResult();
        /// <summary>
        /// Chờ (không chặn UI) tới khi kho chính nạp xong, tối đa <paramref name="toiDaMs"/> (quá hạn vẫn cho chạy để không bị bỏ đói).
        /// Trả false nếu cần dừng hẳn (form đóng...).
        /// </summary>
        public static async Task<bool> ChoKhoChinhXongAsync(Func<bool> dung, int toiDaMs = 20000, Control? uuTienKhiDangXem = null)
        {
            var t = _khoChinhXong.Task;
            var sw = Stopwatch.StartNew();
            // uuTienKhiDangXem: người dùng ĐANG đứng trên trang cha thì trang con của nó cần hơn các trang kho còn lại
            // (máy yếu: kho chính mất 10–20 s, người dùng bấm menu hàng 2 lúc trang con chưa dựng => khựng ~1 s mỗi trang).
            // Vẫn xếp hàng "lượt nặng" chung nên không chạy chồng với bước kho.
            while (!t.IsCompleted && !dung() && sw.ElapsedMilliseconds < toiDaMs
                   && !(uuTienKhiDangXem != null && DangDuocXem(uuTienKhiDangXem)))
                await Task.WhenAny(t, Task.Delay(250));
            return !dung();
        }
        // ---------------- "Lượt nặng" dùng chung giữa các bộ dựng sẵn ----------------
        // Form4_1_KhenThuong_Vo (Form4_3_KhenThuong_TapThe/50/51/34), Form3_1_ThiDua_Vo (Form3_3_ThiDua_TapThe/59/46) và Form2_2_PhanLoai_DanhSach (Form5_1_BaNhat_Vo -> Form5_2_BaNhat_QuanLy) đều chờ "người dùng rảnh 0,5 s" rồi mới
        // dựng 1 khối nặng => cả 3 cùng thức dậy ở CÙNG một nhịp rảnh và chạy dồn liền nhau. Đo 22/11 12:55: UI kẹt 434 ms
        // (new Form5_2_BaNhat_QuanLy -> new Form4_3_KhenThuong_TapThe -> tạo handle ComboBox -> Form3_1_ThiDua_Vo...). Nay mỗi lúc chỉ 1 bộ được giữ lượt.
        private static readonly SemaphoreSlim _luotNang = new(1, 1);
        /// <summary>
        /// Xếp hàng giữ "lượt nặng" (không chặn UI). Trả null nếu phải dừng hẳn trong lúc chờ. Dispose để nhả lượt.
        /// Giữ lượt rồi mới <see cref="ChoRanhAsync"/>: khối nặng chạy ngay sau khi rảnh, không chạy chồng bộ khác.
        /// </summary>
        public static async Task<IDisposable?> GiuLuotNangAsync(Func<bool> dung, bool uuTien = false)
        {
            // Bộ ưu tiên (trang con menu hàng 2 của trang cha ĐANG xem) xếp trước: bộ thường thấy có bộ ưu tiên đang chờ thì nhường.
            // Đo 16/12: không ưu tiên thì bộ dựng trang hàng 2 chờ lượt ~5,5 s (sau Form4_6, hồ sơ...) - người dùng đã bấm trước đó.
            if (uuTien) Interlocked.Increment(ref _soChoUuTien);
            try
            {
                while (true)
                {
                    if (dung()) return null;
                    if (!uuTien && Volatile.Read(ref _soChoUuTien) > 0) { await Task.Delay(100); continue; }
                    if (await _luotNang.WaitAsync(uuTien ? 50 : 250).ConfigureAwait(true)) break;
                }
                if (dung()) { _luotNang.Release(); return null; }
                return new NhaLuotNang();
            }
            finally { if (uuTien) Interlocked.Decrement(ref _soChoUuTien); }
        }
        private static int _soChoUuTien;
        private sealed class NhaLuotNang : IDisposable
        {
            private int _daNha;
            public void Dispose() { if (Interlocked.Exchange(ref _daNha, 1) == 0) _luotNang.Release(); }
        }
        // ---------------- Chỉ dựng sẵn trang con khi người dùng đã vào trang cha ----------------
        // Đo 30/11 - 01/12 (hieunang, hơn 100 lần đăng nhập): các trang con cấp 2 (Form4_6_KhenThuong_ChiTiet, 49, 51, 59, 46, 55/42, 60, hồ sơ...)
        // trước đây được dựng ngay sau đăng nhập dù người dùng chưa mở trang cha => giao diện đứng thêm nhiều nhịp 150-400 ms
        // (riêng Form4_6_KhenThuong_ChiTiet trung vị ~390 ms). Nay mỗi bộ chờ trang cha thật sự hiện trên Form1_5_HeThong_KhungChinh rồi mới dựng lúc rảnh tay.
        private const int NhipDoTrangMs = 250;
        /// <summary>Trang đang thật sự hiện cho người dùng (không nằm trong kho giao diện, không bị ẩn).</summary>
        public static bool DangDuocXem(Control c)
            => !c.IsDisposed && c.Visible && !Module_KhoGiaoDien.LaTrongKho(c);
        /// <summary>
        /// Chờ (không chặn UI, không giới hạn thời gian) tới khi người dùng đang xem <paramref name="trang"/>.
        /// Trả false khi phải dừng hẳn, hoặc máy cấu hình thấp (không dựng sẵn trang con: mở tới đâu dựng tới đó).
        /// </summary>
        public static async Task<bool> ChoTrangDuocXemAsync(Control trang, Func<bool> dung, bool choMayYeu = false)
        {
            if (Module_CauHinhMay.MayYeu && !choMayYeu) return false;
            while (!dung())
            {
                if (trang.IsDisposed) return false;
                if (DangDuocXem(trang)) return true;
                await Task.Delay(NhipDoTrangMs);
            }
            return false;
        }
        /// <summary>
        /// Giữ "lượt nặng" đúng lúc người dùng ĐANG XEM trang cha và đã ngừng tay <paramref name="ranhMs"/>. Không bao giờ
        /// ép chạy khi đang thao tác: người dùng đứng trên trang mà vẫn gõ / di chuột thì chờ tiếp (bấm tới trang con trước
        /// lúc đó thì trang con được dựng ngay khi bấm, như cũ). Rời trang trong lúc chờ thì nhả lượt, chờ họ quay lại.
        /// Trả null khi phải dừng hẳn (hoặc máy cấu hình thấp). Dispose để nhả lượt.
        /// </summary>
        /// <param name="ranhMs">Trang con ít dùng: giữ mặc định 1,5 s (người dùng đang đọc, không thấy khựng).
        /// Trang con hay mở (chi tiết, hồ sơ, nhập liệu): đặt ngắn hơn.</param>
        /// <param name="choMayYeu">Cho chạy cả trên máy cấu hình thấp (chờ rảnh tay lâu hơn, tối thiểu 0,7 s): dùng cho trang con của
        /// thanh menu hàng 2 - người dùng đang đứng trên trang cha thì gần như chắc chắn sẽ mở chúng.</param>
        public static async Task<IDisposable?> GiuLuotKhiTrangRanhAsync(Control trang, Func<bool> dung, int ranhMs = 1500, bool choMayYeu = false)
        {
            if (choMayYeu && Module_CauHinhMay.MayYeu) ranhMs = Math.Max(ranhMs, 700);
            while (await ChoTrangDuocXemAsync(trang, dung, choMayYeu))
            {
                await Module_UuTienDangNhap.NhuongAsync();
                var luot = await GiuLuotNangAsync(dung, uuTien: choMayYeu);   // trang con menu hàng 2 (choMayYeu) = ưu tiên
                if (luot == null) return null;
                bool giu = false;
                try
                {
                    bool RoiTrang() => dung() || !DangDuocXem(trang);
                    if (!RoiTrang()) giu = await ChoRanhAsync(RoiTrang, ranhMs, int.MaxValue) && !RoiTrang();
                }
                finally { if (!giu) luot.Dispose(); }
                if (giu) return luot;
                await Task.Delay(NhipDoTrangMs);
            }
            return null;
        }
        /// <summary>
        /// Lượt dựng sẵn cho trang con của thanh menu hàng 2 (Form3_1/Form4_1). Khác <see cref="GiuLuotKhiTrangRanhAsync"/>:
        /// KHÔNG chờ người dùng mở trang cha (đo 16/12: chờ thì người dùng đã bấm hàng 2 ngay sau khi trang cha hiện, trang con
        /// chưa kịp dựng). Chỉ chạy khi người dùng rảnh tay (đang xem trang cha: 0,25 s; đang ở trang khác: 0,8 s) và xếp hàng
        /// "lượt nặng" chung; đang xem trang cha thì được ưu tiên. Máy cấu hình thấp: vẫn chỉ dựng khi đang xem trang cha (đỡ RAM).
        /// </summary>
        public static async Task<IDisposable?> GiuLuotChoTrangConAsync(Control trangCha, Func<bool> dung, int ranhMs = 250)
        {
            if (Module_CauHinhMay.MayYeu) return await GiuLuotKhiTrangRanhAsync(trangCha, dung, ranhMs, choMayYeu: true);
            while (!dung() && !trangCha.IsDisposed)
            {
                await Module_UuTienDangNhap.NhuongAsync();
                var luot = await GiuLuotNangAsync(dung, uuTien: DangDuocXem(trangCha));
                if (luot == null) return null;
                bool giu = false;
                try
                {
                    int ranh = DangDuocXem(trangCha) ? ranhMs : Math.Max(ranhMs, 800);
                    await ChoRanhAsync(dung, ranh, 1500);   // không rảnh trong 1,5 s thì nhả lượt cho bộ khác rồi thử lại
                    giu = !dung() && !trangCha.IsDisposed && (TangToc || MsKeTuLanThaoTacCuoi() >= ranh);
                }
                finally { if (!giu) luot.Dispose(); }
                if (giu) return luot;
                await Task.Delay(NhipDoTrangMs);
            }
            return null;
        }
        /// <summary>Số ms kể từ lần cuối người dùng bấm phím / di chuột (toàn hệ thống). Lỗi thì coi như đã rảnh.</summary>
        public static int MsKeTuLanThaoTacCuoi()
        {
            try
            {
                var li = new LASTINPUTINFO { cbSize = (uint)Marshal.SizeOf<LASTINPUTINFO>() };
                if (!GetLastInputInfo(ref li)) return int.MaxValue;
                return (int)unchecked((uint)Environment.TickCount - li.dwTime);
            }
            catch { return int.MaxValue; }
        }
        /// <summary>
        /// Chờ tới lúc người dùng rảnh tay. Trả false nếu cần dừng hẳn (người dùng đã đăng nhập / form đóng).
        /// Chờ tối đa <paramref name="toiDaMs"/>: quá hạn vẫn cho chạy để nạp trước không bị bỏ đói mãi.
        /// </summary>
        public static async Task<bool> ChoRanhAsync(Func<bool> dung, int ranhMs = 180, int toiDaMs = 2000)
        {
            if (TangToc) return !dung();   // người dùng đang chờ đăng nhập: chạy ngay
            var sw = Stopwatch.StartNew();
            while (true)
            {
                if (dung()) return false;
                if (MsKeTuLanThaoTacCuoi() >= ranhMs) break;
                if (sw.ElapsedMilliseconds >= toiDaMs) break;
                await Task.Delay(40);
            }
            // Một nhịp để vòng lặp thông điệp xử lý nốt sự kiện đang chờ trước khi vào khối nặng
            await Task.Delay(1);
            return !dung();
        }
        /// <summary>
        /// Tạo handle cho cả cây control theo từng lát ngắn. Giữa các lát nhường vòng lặp thông điệp.
        /// Trả false nếu bị dừng giữa chừng.
        /// </summary>
        public static async Task<bool> TaoHandleTheoLatAsync(Control goc, Func<bool> dung, int latMs = 8)
        {
            var ngan = new Stack<Control>();
            ngan.Push(goc);
            var sw = Stopwatch.StartNew();
            int soLatYield = 0;
            while (ngan.Count > 0)
            {
                if (dung()) return false;
                var c = ngan.Pop();
                string ten = c.GetType().FullName ?? "";
                if (ten.Contains("WebView2") || ten.Contains("WebBrowser")) continue; // control nặng, để lúc cần mới tạo
                try
                {
                    if (Module_DoHieuNang.DangDo)
                    {
                        using (Module_DoHieuNang.Doan($"tạo handle {c.GetType().Name} '{c.Name}'")) _ = c.Handle;
                    }
                    else _ = c.Handle;
                }
                catch { continue; }
                for (int i = c.Controls.Count - 1; i >= 0; i--) ngan.Push(c.Controls[i]);
                if (TangToc)
                {
                    // Tăng tốc: lát 30 ms, nhường bằng Yield (Task.Delay(1) thực tế chờ ~15 ms mỗi lần => làm chậm gần gấp đôi)
                    if (sw.ElapsedMilliseconds >= 30)
                    {
                        await Task.Yield();
                        sw.Restart();
                    }
                }
                else if (sw.ElapsedMilliseconds >= latMs)
                {
                    // Task.Delay(1) thực tế chờ ~15 ms (độ phân giải đồng hồ Windows) => lát 8 ms làm + 15 ms chờ: gần 2/3 thời gian
                    // ngồi không. Khi người dùng KHÔNG thao tác: nhường bằng Yield (gần như tức thì), cứ ~4 lát mới Delay một lần để
                    // vẽ/timer vẫn chạy. Người dùng vừa gõ/di chuột thì quay lại Delay(1) mỗi lát như cũ (không giật phím).
                    if (MsKeTuLanThaoTacCuoi() >= 300 && ++soLatYield < 4)
                    {
                        await Task.Yield();
                    }
                    else
                    {
                        soLatYield = 0;
                        await Task.Delay(1);   // trả luồng UI cho phím/chuột
                    }
                    sw.Restart();
                }
            }
            return true;
        }
    }
}

// ════════════════════ Phân loại cấu hình máy (2026-12-01) ════════════════════
namespace PhanMemThiDua2026
{
    /// <summary>
    /// Máy cấu hình thấp thì bớt việc nạp sẵn (đỡ tốn RAM, đỡ tranh CPU lúc vừa đăng nhập). Chỉ đọc thông tin do .NET cung cấp.
    /// </summary>
    internal static class Module_CauHinhMay
    {
        private const int SoLuongCpuToiThieu = 2;                        // 1-2 luồng CPU: máy yếu
        private const long RamToiThieu = 4608L * 1024 * 1024;           // máy 4 GB (Windows báo ~3,8 GB) trở xuống: máy yếu
        public static bool MayYeu { get; } = XacDinh();
        /// <summary>
        /// Máy mạnh: từ 4 luồng CPU và từ ~12 GB RAM trở lên (máy 16 GB Windows báo ~15,8 GB). Cho phép giữ thêm bộ đệm
        /// (ảnh nhớ trang...): RAM dư thì dùng cho mượt, máy trung bình giữ như cũ.
        /// </summary>
        public static bool MayManh { get; } = XacDinhMayManh();
        private static bool XacDinhMayManh()
        {
            try
            {
                if (MayYeu || Environment.ProcessorCount < 4) return false;
                return GC.GetGCMemoryInfo().TotalAvailableMemoryBytes >= 12L * 1024 * 1024 * 1024;
            }
            catch { return false; }
        }
        /// <summary>
        /// Chu kỳ Timer cho hiệu ứng tính theo thời gian thật. Đồng hồ hệ thống Windows mặc định nhảy 15,6 ms nên
        /// Interval = 16 thường bị làm tròn lên 2 nhịp (~31 ms, ~32 khung/giây); 15 => ~15,6 ms (~64 khung/giây) như các hiệu ứng khác.
        /// Máy yếu giữ 16 (như cũ) để không tranh CPU với việc thật đang chạy.
        /// </summary>
        public static int NhipKhungHinhMs { get; } = MayYeu ? 16 : 15;
        private static bool XacDinh()
        {
            try
            {
                if (Environment.ProcessorCount <= SoLuongCpuToiThieu) return true;
                long ram = GC.GetGCMemoryInfo().TotalAvailableMemoryBytes;
                return ram > 0 && ram < RamToiThieu;
            }
            catch { return false; }
        }
    }
}

// ════════════════════ Phần gộp từ Module_UuTienDangNhap.cs (2026-11-30) ════════════════════
namespace PhanMemThiDua2026
{
    /// <summary>
    /// "Đèn đỏ" cho mọi việc nền KHÔNG khẩn cấp trong lúc người dùng đang bấm Đăng nhập
    /// (xác thực BCrypt + dựng/hiện Form1_5_HeThong_KhungChinh). Lúc đó:
    ///  - nạp trước Form1_5_HeThong_KhungChinh / các trang con (chạy trên luồng UI) tự dừng ở nhịp kế tiếp,
    ///  - tuần tra CSDL, tường lửa, dọn dẹp... (luồng nền) tự chờ,
    /// để CPU / đĩa / luồng giao diện dành trọn cho việc đăng nhập. Hết đèn đỏ thì các việc đó chạy tiếp.
    /// Chỉ HOÃN, không hủy việc nào; có chốt chặn thời gian nên không bao giờ hoãn vô hạn.
    /// </summary>
    internal static class Module_UuTienDangNhap
    {
        private const int NhipKiemTraMs = 20;
        private const int ToiDaChoMacDinhMs = 15000;   // một việc nền chờ tối đa bấy nhiêu rồi cứ chạy
        private const int ToiDaGiuDenMs = 30000;       // chốt chặn: tự nhả đèn đỏ nếu quên Dispose
        private static int _dem;
        /// <summary>true = đang có người bấm Đăng nhập, việc nền nên nhường.</summary>
        public static bool DangUuTien => Volatile.Read(ref _dem) > 0;
        /// <summary>Bật đèn đỏ. Dispose() để tắt (gọi nhiều lần vẫn an toàn). Tự tắt sau 30 giây nếu quên.</summary>
        public static IDisposable Bat()
        {
            Interlocked.Increment(ref _dem);
            var token = new Token();
            _ = Task.Delay(ToiDaGiuDenMs).ContinueWith(_ => token.Dispose(), TaskScheduler.Default);
            return token;
        }
        /// <summary>Gọi từ LUỒNG NỀN giữa các bước: nếu đang đèn đỏ thì ngủ ngắn cho tới khi hết (hoặc quá hạn).</summary>
        public static void NhuongNen(CancellationToken ct = default, int toiDaMs = ToiDaChoMacDinhMs)
        {
            if (!DangUuTien) return;
            long batDau = Environment.TickCount64;
            while (DangUuTien && !ct.IsCancellationRequested && Environment.TickCount64 - batDau < toiDaMs)
                Thread.Sleep(NhipKiemTraMs);
        }
        /// <summary>
        /// Gọi từ LUỒNG UI giữa các bước nạp trước form: chờ không chặn luồng (Task.Delay) cho tới khi hết đèn đỏ.
        /// Tiếp nối chạy lại trên luồng UI (không ConfigureAwait(false)) vì bước kế tiếp tạo control.
        /// </summary>
        public static async Task NhuongAsync(int toiDaMs = ToiDaChoMacDinhMs)
        {
            if (!DangUuTien) return;
            long batDau = Environment.TickCount64;
            while (DangUuTien && Environment.TickCount64 - batDau < toiDaMs)
                await Task.Delay(NhipKiemTraMs);
        }
        private sealed class Token : IDisposable
        {
            private int _daNha;
            public void Dispose()
            {
                if (Interlocked.Exchange(ref _daNha, 1) == 0)
                    Interlocked.Decrement(ref _dem);
            }
        }
    }
}

// ════════════════════ Phần gộp từ Module_JitSong.cs (2026-11-30) ════════════════════
namespace PhanMemThiDua2026
{
    /// <summary>
    /// JIT SONG SONG: biên dịch trước (JIT) các phương thức của những lớp sắp dùng ở MỘT LUỒNG NỀN ưu tiên thấp,
    /// trong lúc luồng giao diện còn đang hiện form đăng nhập. Lúc dựng Form1_5_HeThong_KhungChinh/Form1_6_HeThong_TrangChu/Form2_2_PhanLoai_DanhSach/... luồng giao diện không còn
    /// phải tự JIT các InitializeComponent khổng lồ (hàng trăm control) nữa.
    ///
    /// - Chỉ BIÊN DỊCH, không chạy phương thức nào, không tạo control nào (an toàn với luồng nền).
    /// - Bỏ qua phương thức generic mở, abstract, P/Invoke, extern. Mọi lỗi đều bị nuốt.
    /// - Duyệt cả lớp lồng nhau (lớp đóng gói của lambda, state machine của async).
    /// - Bật bằng 1 dòng trong constructor Form1_1_HeThong_DangNhap: Module_JitSong.BatDauNen(typeof(...), ...). Muốn tắt: xóa dòng đó.
    /// </summary>
    internal static class Module_JitSong
    {
        private const BindingFlags TatCa =
            BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;
        private static int _daChay;
        public static void BatDauNen(params Type[] cacLoai)
        {
            if (cacLoai.Length == 0 || Environment.ProcessorCount < 2) return;   // 1 nhân: JIT nền chỉ tranh CPU với giao diện
            if (Interlocked.Exchange(ref _daChay, 1) != 0) return;
            try
            {
                new Thread(() => Chay(cacLoai))
                {
                    IsBackground = true,
                    Name = "JitSong",
                    Priority = ThreadPriority.BelowNormal
                }.Start();
            }
            catch { /* không chạy được thì thôi, chương trình vẫn chạy bình thường */ }
        }
        private static void Chay(Type[] cacLoai)
        {
            var sw = Stopwatch.StartNew();
            int tong = 0;
            foreach (var loai in cacLoai)
            {
                try { tong += JitLoai(loai, 0); }
                catch (Exception ex) { Debug.WriteLine($"[JitSong] {loai?.Name}: {ex.Message}"); }
            }
            Debug.WriteLine($"[JitSong] đã JIT {tong} phương thức của {cacLoai.Length} lớp trong {sw.ElapsedMilliseconds} ms (luồng nền)");
        }
        private static int JitLoai(Type loai, int sau)
        {
            if (loai.ContainsGenericParameters || sau > 3) return 0;
            int dem = 0;
            foreach (var c in loai.GetConstructors(TatCa)) dem += Thu(c);
            foreach (var m in loai.GetMethods(TatCa)) dem += Thu(m);
            foreach (var con in loai.GetNestedTypes(BindingFlags.Public | BindingFlags.NonPublic)) dem += JitLoai(con, sau + 1);
            return dem;
        }
private static int Thu(MethodBase m)
    {
        try
        {
            if (m == null || m.IsAbstract || m.ContainsGenericParameters)
                return 0;
            if ((m.Attributes & MethodAttributes.PinvokeImpl) != 0)
                return 0;
            if ((m.GetMethodImplementationFlags() & MethodImplAttributes.InternalCall) != 0)
                return 0;
            RuntimeHelpers.PrepareMethod(m.MethodHandle);
            return 1;
        }
        catch
        {
            return 0;
        }
    }
}
}

// ════════════════════ Phần gộp từ Module_LuoiAo.cs (2026-11-30) ════════════════════
// Tiện ích dùng chung cho lưới ảo (VirtualMode) của Form2_2_PhanLoai_DanhSach / Form3_2_ThiDua_CaNhan / Form4_2_KhenThuong_CaNhan.
//
// Vấn đề: DataGridView.RowCount GIẢM từng dòng một -> mỗi lần bớt 1 dòng lưới lại tính lại bố cục, vùng hiển thị...
// Lọc 6000 người xuống ~3800 người = bớt ~2200 dòng = hàng chục giây (còn tăng dòng thì nhanh). Cách làm đúng:
// thay đổi lớn thì về 0 dòng (xóa 1 phát) rồi đặt lại đúng số dòng cần, và tắt vẽ trong lúc đó.
namespace PhanMemThiDua2026
{
    internal static class Module_LuoiAo
    {
        [DllImport("user32.dll", EntryPoint = "SendMessageW")]
        private static extern IntPtr GuiThongDiep(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);
        private const int WM_SETREDRAW = 0x000B;
        private const int NGUONG_DOI_LON = 64;
        // Đếm lồng nhau theo từng lưới: chỉ bật vẽ lại khi lớp ngoài cùng kết thúc.
        private sealed class BoDem { public int Gia; }
        private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<DataGridView, BoDem> _dem = new();
        public readonly struct PhamViTamDungVe : IDisposable
        {
            private readonly DataGridView? _g;
            internal PhamViTamDungVe(DataGridView? g) { _g = g; }
            public void Dispose()
            {
                var g = _g;
                if (g == null || g.IsDisposed) return;
                var d = _dem.GetOrCreateValue(g);
                if (d.Gia <= 0) return;
                if (--d.Gia != 0) return;
                if (!g.IsHandleCreated) return;
                GuiThongDiep(g.Handle, WM_SETREDRAW, new IntPtr(1), IntPtr.Zero);
                g.Invalidate();
            }
        }
        /// <summary>Tắt vẽ lưới cho tới khi Dispose (dùng với <c>using var _ = Module_LuoiAo.TamDungVe(grid);</c>).</summary>
        public static PhamViTamDungVe TamDungVe(DataGridView? g)
        {
            if (g == null || g.IsDisposed) return new PhamViTamDungVe(null);
            var d = _dem.GetOrCreateValue(g);
            if (d.Gia++ == 0 && g.IsHandleCreated)
                GuiThongDiep(g.Handle, WM_SETREDRAW, IntPtr.Zero, IntPtr.Zero);
            return new PhamViTamDungVe(g);
        }
        /// <summary>
        /// Đặt số dòng cho lưới ảo nhanh. boChon = true: bỏ chọn (dùng khi danh sách hiển thị đã đổi sang tập người khác,
        /// tránh việc dòng đang chọn trỏ nhầm sang người khác).
        /// </summary>
        public static void DatSoDong(DataGridView? g, int soDong, bool boChon)
        {
            if (g == null || g.IsDisposed || g.ColumnCount == 0) return;
            if (soDong < 0) soDong = 0;
            // RowCount = 0 bị WinForms từ chối khi lưới còn cho thêm dòng (mặc định Designer = true; có thể chưa kịp tắt
            // nếu làm mới dữ liệu chạy trước lúc định dạng lưới, vd. vừa chuyển chế độ sang CSDL trống). Lưới ảo ở đây chỉ để xem.
            if (g.AllowUserToAddRows) g.AllowUserToAddRows = false;
            if (boChon)
            {
                try { g.CurrentCell = null; g.ClearSelection(); } catch { /* lưới đang ở trạng thái không cho đổi ô */ }
            }
            int cu = g.RowCount;
            if (cu == soDong) return;
            // Tự đo chiều cao theo nội dung ở lưới ảo = đo cả nghìn dòng -> tắt trong lúc đổi số dòng
            var cheDoHang = g.AutoSizeRowsMode;
            bool tat = cheDoHang != DataGridViewAutoSizeRowsMode.None;
            try
            {
                if (tat) g.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
                if (soDong < cu && cu - soDong > NGUONG_DOI_LON)
                {
                    try { g.CurrentCell = null; } catch { }
                    g.RowCount = 0;           // xóa 1 phát thay vì bớt từng dòng
                    if (soDong > 0) g.RowCount = soDong;
                }
                else
                {
                    g.RowCount = soDong;      // đổi ít dòng: đặt thẳng (giữ vị trí cuộn / dòng đang chọn)
                }
            }
            finally
            {
                if (tat && cheDoHang != DataGridViewAutoSizeRowsMode.AllCells && cheDoHang != DataGridViewAutoSizeRowsMode.AllHeaders)
                    g.AutoSizeRowsMode = cheDoHang;
            }
        }
    }
}

// ════════════════════ Phần gộp từ Module_TamDungBoCuc.cs (2026-11-30) ════════════════════
namespace PhanMemThiDua2026
{
    /// <summary>
    /// Chạy một khối "trang trí giao diện" mà KHÔNG để các khung con tự dàn trang lại sau từng thay đổi.
    ///
    /// Vì sao: f.SuspendLayout() chỉ chặn bố cục của CHÍNH form. Mỗi lần gán Margin / Font / Anchor / RowStyles... cho một
    /// control nằm trong TableLayoutPanel, chính TableLayoutPanel đó vẫn dàn lại ngay (cột AutoSize phải đo lại mọi ô Krypton).
    /// Đo 22/11/2026 (bản Release, đã nóng JIT): Module_GiaoDien_5_2_3_BaNhat_QuanLyVaSoVang.ApDung mất 180–250 ms/lần chỉ vì vậy;
    /// tạm dừng cả cây => ~5 ms, bố cục được dàn ĐÚNG 1 LẦN lúc mở lại.
    /// </summary>
    internal static class Module_TamDungBoCuc
    {
        public static void ChayKhongDanTrang(Control goc, Action viec)
        {
            var ds = new List<Control>(128);
            Gom(goc, ds);                                   // thứ tự trước-sau: cha đứng trước con
            foreach (var c in ds) c.SuspendLayout();
            try { viec(); }
            finally
            {
                // Mở lại TỪ TRÊN XUỐNG: cha dàn trang trước (đặt kích thước cho con, lúc đó con còn tạm dừng nên chỉ ghi nhận),
                // tới lượt con mới dàn 1 lần theo kích thước cuối cùng => không dàn lặp ở tầng dưới.
                // Control mới thêm trong lúc chạy (vd thẻ bo góc bọc ngoài GroupBox) không nằm trong ds: không bị tạm dừng, không sao.
                foreach (var c in ds)
                {
                    if (c.IsDisposed) continue;
                    try { c.ResumeLayout(true); }
                    catch (Exception ex) { System.Diagnostics.Debug.WriteLine("[TamDungBoCuc] " + ex.Message); }
                }
            }
        }
        private static void Gom(Control c, List<Control> ds)
        {
            ds.Add(c);
            foreach (Control con in c.Controls) Gom(con, ds);
        }
    }
    /// <summary>
    /// Ô chọn (ComboBox) tạo nhanh. Với IntegralHeight = true (mặc định), Windows đổi cỡ cửa sổ danh sách thả xuống SAU MỖI MỤC
    /// được thêm. Đo 06/12/2026: ô rỗng 7 ms, 10 mục 31 ms, 60 mục 83 ms; tắt đi còn 10 ms / 15 ms. Mỗi trang có 4-13 ô.
    /// Danh sách thả xuống vẫn cao vừa đủ số mục: WinForms tự tính lại mỗi lần mở (DropDownHeight mặc định + MaxDropDownItems).
    /// </summary>
    internal static class Module_ComboNhanh
    {
        /// <summary>Số dòng Windows vẫn thả khi IntegralHeight bật. Không đặt thì WinForms chỉ thả 8 dòng (đã đo: 186 px thay vì 692 px).</summary>
        private const int SoDongThaToiDa = 30;
        /// <summary>Gọi trong constructor, sau InitializeComponent. Ô đã có cửa sổ thì bỏ qua (đổi lúc đó phải tạo lại cửa sổ).</summary>
        public static void ApDung(Control goc)
        {
            if (goc is ComboBox { IntegralHeight: true, IsHandleCreated: false } cb)
            {
                cb.IntegralHeight = false;
                cb.MaxDropDownItems = SoDongThaToiDa;
            }
            foreach (Control con in goc.Controls) ApDung(con);
        }
    }
}

// ════════════════════ Phần gộp từ Module_DonBoNhoRanh.cs (2026-12-09) ════════════════════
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
