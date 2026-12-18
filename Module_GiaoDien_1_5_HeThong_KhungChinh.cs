// TÓM TẮT MODULE Module_GiaoDien_1_5_HeThong_KhungChinh (tự sinh bằng công cụ quét Roslyn E:\25. TomTatModule, không sửa tay, chạy lại công cụ để cập nhật)
// Khai báo: Module_GiaoDien_1_5_HeThong_KhungChinh (static class), Module_HinhAnhTrangChu (static class), LopTruotMenu (class), LopChuyenTrang (class)
// Được dùng ở 4 tệp: 3 form, 1 module.
//    Các form gọi: Form1_1_HeThong_DangNhap, Form1_5_HeThong_KhungChinh, Form6_1_CaiDat_TrangChinh
//    Các module gọi: Module_MenuChuotPhai
//
// 1. Hàm DamBaoSanSangAsync được gọi ở 1 tệp:
//    - Form1_1_HeThong_DangNhap, trong hàm: btn_DangNhap_Click
//
// 2. Hàm DamBaoTrangChuAsync được gọi ở 1 tệp:
//    - Form1_1_HeThong_DangNhap, trong hàm: btn_DangNhap_Click
//
// 3. Hàm Lay được gọi ở 1 tệp:
//    - Form1_1_HeThong_DangNhap, trong hàm: DanhThucFrom2, LinkLabel1_DangKyTaiKhoanMoi_LinkClicked
//
// 4. Lớp LopChuyenTrang được dùng ở 1 tệp:
//    - Form1_5_HeThong_KhungChinh, trong hàm: HienTrangPhu, OpenChildForm, PhuAnhChuyenTrang
//
// 5. Hàm LopChuyenTrang.BatDau được gọi ở 1 tệp:
//    - Form1_5_HeThong_KhungChinh, trong hàm: HienTrangPhu, PhuAnhChuyenTrang
//
// 6. Hàm LopChuyenTrang.ChupVung được gọi ở 1 tệp:
//    - Form1_5_HeThong_KhungChinh, trong hàm: HienTrangPhu, PhuAnhChuyenTrang
//
// 7. Hàm LopChuyenTrang.KetThuc được gọi ở 1 tệp:
//    - Form1_5_HeThong_KhungChinh, trong hàm: HienTrangPhu, OpenChildForm
//
// 8. Hàm LopChuyenTrang.TinhVung được gọi ở 1 tệp:
//    - Form1_5_HeThong_KhungChinh, trong hàm: PhuAnhChuyenTrang
//
// 9. Hàm LopTruotMenu.Chay được gọi ở 1 tệp:
//    - Form1_5_HeThong_KhungChinh, trong hàm: DoiRongMenu
//
// 10. Hàm LopTruotMenu.ChuanBiNen được gọi ở 1 tệp:
//    - Form1_5_HeThong_KhungChinh, trong hàm: khởi tạo
//
// 11. Hàm LopTruotMenu.ChupTuCuaSo được gọi ở 1 tệp:
//    - Module_MenuChuotPhai, trong hàm: TaoNenMo
//
// 12. Biến LopTruotMenu.DangChay được dùng ở 1 tệp:
//    - Form1_5_HeThong_KhungChinh, trong hàm: ChoTruotXongRoiBam, MoMenuPhanMem_Click
//
// 13. Hàm Module_HinhAnhTrangChu.DocCauHinhThoiGian được gọi ở 2 tệp:
//    - Form1_5_HeThong_KhungChinh, trong hàm: KhoiTaoHeThongHinhNenAsync
//    - Form6_1_CaiDat_TrangChinh, trong hàm: Form6_1_CaiDat_TrangChinh_Load, kryptonButton_LuuCauHinh_Click
//
// 14. Hàm Module_HinhAnhTrangChu.LayHinhMacDinh được gọi ở 1 tệp:
//    - Form1_5_HeThong_KhungChinh, trong hàm: KhoiTaoHeThongHinhNenAsync
//
// 15. Hàm Module_HinhAnhTrangChu.LayHinhTiepTheo được gọi ở 1 tệp:
//    - Form1_5_HeThong_KhungChinh, trong hàm: ThucThiDoiAnhNgam
//
// 16. Hàm Module_HinhAnhTrangChu.LuuCauHinhThoiGian được gọi ở 1 tệp:
//    - Form6_1_CaiDat_TrangChinh, trong hàm: kryptonButton_LuuCauHinh_Click
//
// 17. Hàm NapTruocAsync được gọi ở 1 tệp:
//    - Form1_1_HeThong_DangNhap, trong hàm: NapTruocRoiNongBcryptAsync
// HẾT TÓM TẮT MODULE Module_GiaoDien_1_5_HeThong_KhungChinh
using System.Diagnostics;
using Microsoft.Data.Sqlite;
using System.Runtime.InteropServices;
using System.Drawing.Imaging;
namespace PhanMemThiDua2026
{
    /// <summary>
    /// Nạp trước Form1_5_HeThong_KhungChinh (giao diện chính) trong lúc người dùng còn ở form đăng nhập.
    /// - TẤT CẢ thao tác UI đều chạy trên luồng UI (không tạo Form ở luồng nền).
    /// - Trước khi bấm Đăng nhập: chia nhỏ từng bước, nhường khi người dùng đang gõ (Module_NhuongUI) và khi có "đèn đỏ".
    /// - Khi bấm Đăng nhập: <see cref="DamBaoSanSangAsync"/> bật chế độ TĂNG TỐC (Module_NhuongUI.TangToc) và dựng nốt Form1_5_HeThong_KhungChinh
    ///   NGAY, song song với việc xác thực (BCrypt) đang chạy ở luồng nền => thời gian chờ ~ max(BCrypt, dựng Form1_5_HeThong_KhungChinh) thay vì cộng dồn.
    /// - Mỗi lần chạy có "thế hệ" riêng: lần chạy tăng tốc thay thế mọi lần chạy cũ đang dở (lần cũ tự dừng ở bước kế tiếp),
    ///   nên không bị kẹt chờ "đèn đỏ" / "người dùng rảnh" của lần chạy trước.
    /// - Chỉ làm những việc KHÔNG phụ thuộc người dùng. Dữ liệu theo tài khoản vẫn nạp sau khi đăng nhập (Form1_5_HeThong_KhungChinh_Load).
    /// </summary>
    internal static class Module_GiaoDien_1_5_HeThong_KhungChinh
    {
        private static Form1_5_HeThong_KhungChinh? _form2;
        private static Task? _tacVuNap;
        private static int _theHe;                 // tăng mỗi lần có lần chạy mới -> lần chạy cũ tự dừng
        private static bool _daDung;               // form đã được lấy ra dùng -> dừng các bước nạp trước
        private static volatile bool _sanSang;     // Form1_5_HeThong_KhungChinh + trang chủ đã dựng xong (hiện được ngay)
        /// <summary>Gọi từ luồng UI (vd. Form1_1_HeThong_DangNhap sau khi hiện). An toàn khi gọi nhiều lần.</summary>
        public static Task NapTruocAsync(Func<bool> nguoiDungDaRoi)
        {
            if (_sanSang) return Task.CompletedTask;
            var t = _tacVuNap;
            if (t != null && !t.IsCompleted) return t;
            return _tacVuNap = ChayAsync(nguoiDungDaRoi);
        }
        /// <summary>
        /// Gọi từ luồng UI ngay khi người dùng bấm Đăng nhập (SAU khi đã đẩy việc xác thực xuống luồng nền).
        /// Dựng nốt Form1_5_HeThong_KhungChinh ở chế độ tăng tốc; Task hoàn tất khi sẵn sàng (hoặc bị dừng). Không bao giờ ném lỗi.
        /// </summary>
        public static async Task DamBaoSanSangAsync()
        {
            if (_sanSang || _daDung) return;
            Module_NhuongUI.TangToc = true;
            try
            {
                var t = _tacVuNap = ChayAsync(() => false);   // thế hệ mới: thay thế lần chạy cũ đang chờ nhường
                await t;
            }
            finally
            {
                Module_NhuongUI.TangToc = false;
            }
        }
        /// <summary>
        /// Gọi từ luồng UI sau khi xác thực THÀNH CÔNG, trước khi hiện Form1_5_HeThong_KhungChinh: chỉ chờ Trang chủ (Form1_6_HeThong_TrangChu) sẵn trong kho
        /// (tối đa <paramref name="toiDaMs"/>). Các trang khác nạp tiếp ở nền SAU khi Form1_5_HeThong_KhungChinh đã hiện, không chặn đăng nhập.
        /// Không bao giờ ném lỗi. Trả true nếu Trang chủ đã sẵn.
        /// </summary>
        public static async Task<bool> DamBaoTrangChuAsync(int toiDaMs)
        {
            var f = _form2;
            if (f == null || f.IsDisposed || !_sanSang) return false;   // Form1_5_HeThong_KhungChinh chưa dựng xong: Show() tự lo như cũ
            // Vô hiệu MỌI lượt nạp trước đang chạy (đổi thế hệ => Het() của chúng = true, tự dừng ở bước kế tiếp).
            // Không làm vậy thì lượt nạp lúc người dùng còn gõ, ở chế độ tăng tốc, sẽ đi tiếp sang Form2_2_PhanLoai_DanhSach/Form3_2_ThiDua_CaNhan... NGAY TRONG
            // lúc người dùng đang chờ vào (đo được: new Form2_2_PhanLoai_DanhSach chặn 450 ms). Trang chủ còn dở thì lượt chờ dưới đây làm nốt.
            Interlocked.Increment(ref _theHe);
            try { return await f.DamBaoTrangChuTrongKhoAsync(toiDaMs); }
            catch (Exception ex) { Debug.WriteLine("[Preload] DamBaoTrangChu: " + ex); return false; }
        }
        private static async Task ChayAsync(Func<bool> nguoiDungDaRoi)
        {
            int theHe = Interlocked.Increment(ref _theHe);
            bool Het() => _daDung || theHe != Volatile.Read(ref _theHe) || nguoiDungDaRoi();
            var sw = Stopwatch.StartNew();
            try
            {
                if (!Module_NhuongUI.TangToc)
                {
                    // Cho form đăng nhập hiện ra trước đã (người dùng gõ gì thì ChoRanhAsync bên dưới còn nhường tiếp)
                    await Task.Delay(100);
                    if (Het()) return;
                    await Module_UuTienDangNhap.NhuongAsync();   // vừa bấm Đăng nhập -> chưa dựng gì lúc này
                    if (Het()) return;
                }
                var f = _form2;
                if (f == null || f.IsDisposed)
                {
                    // 1. Nền: nạp danh sách CSDL (không đụng UI)
                    var taskDuLieu = Task.Run(() =>
                    {
                        try { Module_DataLoader.PreloadDanhSach(Module_DanduongGPS.DuongDanCSDL2); return true; }
                        catch (Exception ex) { Debug.WriteLine("[Preload] Module_DataLoader: " + ex.Message); return false; }
                    });
                    // 2. UI: tạo instance Form1_5_HeThong_KhungChinh (trên luồng UI)
                    using (Module_DoHieuNang.Doan("new Form1_5_HeThong_KhungChinh (InitializeComponent)"))
                        f = new Form1_5_HeThong_KhungChinh();
                    f.TacVuPreloadDuLieu = taskDuLieu;
                    _form2 = f;
                    Debug.WriteLine($"[Preload] new Form1_5_HeThong_KhungChinh: {sw.ElapsedMilliseconds} ms");
                    if (!Module_NhuongUI.TangToc)
                    {
                        await Task.Delay(30);
                        if (Het()) return;
                        await Module_UuTienDangNhap.NhuongAsync();
                        if (Het()) return;
                    }
                }
                // 3. UI: handle + trang chủ (+ vẽ thử nếu chưa tăng tốc). Gọi lại nhiều lần vẫn an toàn.
                bool xong;
                using (Module_DoHieuNang.Khoang($"Form1_5_HeThong_KhungChinh nạp trước giao diện (handle + Trang chủ){(Module_NhuongUI.TangToc ? " [tăng tốc]" : "")}"))
                    xong = await f.NapTruocGiaoDienAsync(Het);
                if (xong && theHe == Volatile.Read(ref _theHe)) _sanSang = true;
                Debug.WriteLine($"[Preload] giao diện {(xong ? "sẵn sàng" : "dừng giữa chừng")}: {sw.ElapsedMilliseconds} ms");
                // 4. KHO GIAO DIỆN: người dùng vẫn đang gõ -> nạp tiếp các trang (Trang chủ, Phân loại, Thống kê, Khen thưởng,
                //    Nhật ký, Cài đặt) vào RAM: Load + dữ liệu + vẽ thật 1 lần. Chạy riêng (không giữ Task này) để đăng nhập
                //    không phải chờ; bấm Đăng nhập -> tự đứng chờ ("đèn đỏ"), đăng nhập xong -> dừng, Form1_5_HeThong_KhungChinh làm nốt phần còn lại.
                if (xong && !Module_NhuongUI.TangToc && !Het())
                    _ = f.NapKhoAsync(Het, truocDangNhap: true);
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[Preload] Lỗi: " + ex);
                // Form dở dang -> bỏ đi để lần Lay() sau tạo mới sạch sẽ
                if (!_daDung)
                {
                    try { _form2?.Dispose(); } catch { }
                    _form2 = null;
                    _sanSang = false;
                }
            }
        }
        /// <summary>Lấy Form1_5_HeThong_KhungChinh để hiển thị (dùng bản đã nạp trước nếu có, nếu chưa thì tạo mới). Gọi trên luồng UI.</summary>
        public static Form1_5_HeThong_KhungChinh Lay()
        {
            _daDung = true;
            if (_form2 == null || _form2.IsDisposed)
                _form2 = new Form1_5_HeThong_KhungChinh();
            return _form2;
        }
    }
}

// ════════════════════ Phần gộp từ Module_HinhAnhTrangChu.cs (2026-12-09) ════════════════════
namespace PhanMemThiDua2026
{
    public static class Module_HinhAnhTrangChu
    {
        //TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026
        private static int _indexHienTai = 1;
        private static readonly string _csdl2Path = Module_DanduongGPS.DuongDanCSDL2;       
        // 1. TẦNG LOGIC HÌNH ẢNH (CHẠY NGẦM)
        public static Image? LayHinhTiepTheo()
        {
            _indexHienTai++;
            if (_indexHienTai > 5) _indexHienTai = 1; // Vòng lặp liên tục từ 1 -> 5
            return TrichXuatHinhAnToan(_indexHienTai);
        }
        public static Image? LayHinhMacDinh()
        {
            return TrichXuatHinhAnToan(1); // Mặc định luôn lấy hình gốc số 1
        }
        private static Image? TrichXuatHinhAnToan(int index)
        {
            string name = $"desktop_{index}";
            try
            {
                object? resourceObj = Properties.Resources.ResourceManager.GetObject(name);
                if (resourceObj is Image img)
                {
                    // CLONE cực kỳ quan trọng để chống lỗi RAM khi Dispose ở Form1_5_HeThong_KhungChinh
                    return (Image)img.Clone();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[Lỗi trích xuất hình nền]: {ex.Message}");
            }
            return null;
        }   
        // 2. TẦNG TRUY XUẤT CƠ SỞ DỮ LIỆU (CSDL 2)
        public static string DocCauHinhThoiGian()
        {
            try
            {
                using var cn = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(_csdl2Path));
                cn.Open();
                // Đảm bảo bảng luôn tồn tại đúng cấu trúc
                using (var cmdTaoBang = new SqliteCommand(@"
                    CREATE TABLE IF NOT EXISTS ""CaiDat_AnhDaiDien"" (
                        ""ID"" INTEGER NOT NULL,
                        ""HinhAnh"" TEXT,
                        PRIMARY KEY(""ID"" AUTOINCREMENT)
                    );", cn))
                {
                    cmdTaoBang.ExecuteNonQuery();
                }
                // Chỉ đọc duy nhất dòng ID = 1
                using var cmdDoc = new SqliteCommand("SELECT HinhAnh FROM CaiDat_AnhDaiDien WHERE ID = 1", cn);
                var kq = cmdDoc.ExecuteScalar();
                if (kq != null && !string.IsNullOrWhiteSpace(kq.ToString()))
                {
                    return kq.ToString()!;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Lỗi đọc cài đặt hình: {ex.Message}");
            }
            return "Mặc định"; // Nếu lỗi hoặc CSDL rỗng thì trả về cấu hình an toàn
        }
        public static void LuuCauHinhThoiGian(string giaTriDuocChon)
        {
            try
            {
                using var cn = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(_csdl2Path));
                cn.Open();
                // TỐI ƯU HÓA: Dùng UPSERT của SQLite
                // Chỉ dùng đúng 1 câu lệnh để vừa Insert vừa Update ở đúng dòng ID = 1
                using var cmdLuu = new SqliteCommand(@"
                    INSERT INTO CaiDat_AnhDaiDien (ID, HinhAnh) 
                    VALUES (1, @val) 
                    ON CONFLICT(ID) DO UPDATE SET HinhAnh = @val;", cn);
                cmdLuu.Parameters.AddWithValue("@val", giaTriDuocChon);
                cmdLuu.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Lỗi lưu cài đặt hình: {ex.Message}");
            }
        }
    }
}

// ════════════════════ Phần gộp từ Module_HieuUngMuot.cs (2026-12-09) ════════════════════
// Tệp gộp (2026-11-30) từ 2 module: Module_TruotMenuMuot, Module_ChuyenTrangMuot. Mỗi phần sau phần đầu bắt đầu bằng dòng "═══ Phần gộp từ ...".
namespace PhanMemThiDua2026
{
    /// <summary>
    /// Thu gọn / mở rộng menu trái của Form1_5_HeThong_KhungChinh MƯỢT kiểu web (menu trượt ra/vào, nội dung trôi theo).
    /// Vì sao không chỉ đổi PanelLeft.Width dần dần: mỗi lần đổi bề rộng, cả trang con (lưới Krypton...) phải dàn lại + vẽ lại
    /// (đo 23/11: đổi rộng ~75 ms + vẽ ~80 ms) => chạy từng bước còn giật hơn đổi một phát. Cách làm (giống LopChuyenTrang):
    ///  1) chụp vùng menu + nội dung (ảnh TRƯỚC), phủ đúng chỗ bằng cửa sổ "layered" (DWM ghép hình, không nhận chuột/focus)
    ///     và cho luồng riêng bắt đầu trượt NGAY (phản hồi tức thì như web);
    ///  2) cùng lúc luồng giao diện đổi bề rộng thật 1 lần DUY NHẤT + vẽ xong phía sau lớp phủ, rồi chép lại bề mặt cửa sổ
    ///     Form1_5_HeThong_KhungChinh (ảnh SAU, vài ms). Đọc từ chính cửa sổ đó nên không dính lớp phủ (xem ChupTuCuaSo);
    ///  3) mỗi khung (khớp nhịp màn hình bằng DwmFlush): dải menu rộng w(t) + nội dung đặt ngay sau mép menu, w chạy theo
    ///     đường cong Material. Chưa có ảnh SAU thì ghép từ ảnh TRƯỚC (kéo dài nền menu / mép phải nội dung); ảnh SAU về thì
    ///     nội dung dùng ngay bản đã dàn lại, dải menu HÒA DẦN sang (đổi phắt menu giữa chừng làm người dùng thấy "khựng");
    ///  4) khung cuối trùng khít giao diện thật => gỡ lớp phủ (mờ rất ngắn).
    /// Mọi lỗi / điều kiện không chắc chắn (form không active, DPI ảo hóa, vùng ra ngoài màn hình...) => đổi bề rộng tức thì như cũ.
    /// </summary>
    internal sealed class LopTruotMenu : Form
    {
        private const int ThoiGianTruotMs = 260;
        private const int ThoiGianHoaMs = 110;   // hòa từ ảnh ghép tạm sang ảnh SAU khi ảnh sau về tới
        private const int ThoiGianMoMs = 50;
        private const int ToiDaMs = 1500;   // chốt chặn: không bao giờ che giao diện lâu hơn
        /// <summary>Đang có hiệu ứng chạy (Form1_5_HeThong_KhungChinh bỏ qua bấm Thu gọn/Mở rộng liên tiếp trong lúc này).</summary>
        internal static bool DangChay;
        /// <summary>Chẩn đoán (công cụ kiểm thử đọc): thời gian từng bước của lần chạy gần nhất.</summary>
        internal static string DoCuoi = "";
        /// <summary>CHỈ để kiểm thử: khác null => lưu mọi khung ghép (ms kể từ lúc bấm, ảnh).</summary>
        internal static List<(long ms, Bitmap anh)>? KiemThuKhung;
        private readonly Rectangle _vung;
        private readonly int _rongTruoc, _rongSau;
        private IntPtr _dcTruoc, _bmpTruoc, _cuTruoc;   // ảnh TRƯỚC
        private IntPtr _dcSau, _bmpSau, _cuSau;         // ảnh SAU (giao diện thật sau khi đổi bề rộng)
        private IntPtr _dcKhung, _bmpKhung, _cuKhung;   // khung hình đang hiện trên lớp phủ
        private IntPtr _dcTam, _bmpTam, _cuTam;         // khung tạm (ảnh sau) để hòa trộn
        private IntPtr _hwnd;
        private volatile bool _coAnhSau, _huyBo, _luongXong = true;
        private readonly Stopwatch _tuLucBam = Stopwatch.StartNew();
        /// <summary>
        /// Đổi bề rộng menu (thành <paramref name="rongMoi"/>) có hiệu ứng trượt. <paramref name="doiRong"/> (đổi bề rộng thật)
        /// LUÔN được gọi đúng 1 lần, kể cả khi không làm được hiệu ứng.
        /// </summary>
        public static void Chay(Form chu, Control menu, Control noiDung, int rongMoi, Action doiRong)
        {
            LopTruotMenu? lop = null;
            if (!DangChay)
            {
                try { lop = PhuAnhTruoc(chu, menu, noiDung, rongMoi); }
                catch (Exception ex) { Debug.WriteLine("[TruotMenu] phủ: " + ex.Message); lop = null; }
            }
            if (lop == null) { doiRong(); return; }
            var sw = Stopwatch.StartNew();
            try { doiRong(); }
            catch { lop._huyBo = true; lop.Huy(); throw; }
            long msDoi = sw.ElapsedMilliseconds;
            try { lop.ChupAnhSau(chu, menu); }
            catch (Exception ex) { Debug.WriteLine("[TruotMenu] chụp: " + ex.Message); lop._huyBo = true; }
            DoCuoi = $"đổi rộng {msDoi} ms | vẽ + chụp {sw.ElapsedMilliseconds - msDoi} ms | có ảnh sau: {lop._coAnhSau}";
        }
        /// <summary>
        /// Biên dịch sẵn (JIT) mã hiệu ứng ở nền: lần bấm ĐẦU TIÊN không phải chờ biên dịch (cảm giác "nút không nhận").
        /// </summary>
        public static void ChuanBiNen()
        {
            Task.Run(() =>
            {
                try
                {
                    const System.Reflection.BindingFlags bf = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Static |
                        System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.DeclaredOnly;
                    foreach (var m in typeof(LopTruotMenu).GetMethods(bf))
                        if (!m.IsAbstract && !m.ContainsGenericParameters)
                            try { System.Runtime.CompilerServices.RuntimeHelpers.PrepareMethod(m.MethodHandle); } catch { }
                    DuongCong(0.5);
                }
                catch { }
            });
        }
        private static LopTruotMenu? PhuAnhTruoc(Form chu, Control menu, Control noiDung, int rongMoi)
        {
            if (!chu.Visible || chu.WindowState == FormWindowState.Minimized || !chu.IsHandleCreated) return null;
            if (!menu.IsHandleCreated || !noiDung.IsHandleCreated || !menu.Visible) return null;
            if (!ReferenceEquals(Form.ActiveForm, chu)) return null;          // chỉ khi người dùng đang thao tác trên Form1_5_HeThong_KhungChinh
            if (!LopChuyenTrang.ToaDoManHinhTinCay(chu)) return null;         // tọa độ bị ảo hóa DPI => chụp lệch chỗ
            Rectangle rMenu = menu.RectangleToScreen(menu.ClientRectangle);
            Rectangle rNoiDung = noiDung.RectangleToScreen(noiDung.ClientRectangle);
            Rectangle r = Rectangle.Union(rMenu, rNoiDung);
            // Bố cục phải đúng kiểu "menu bên trái, nội dung bên phải" (Dock Left + Fill)
            if (rMenu.Left != r.Left || rMenu.Top != r.Top || rMenu.Height != r.Height) return null;
            if (r.Width < 80 || r.Height < 40 || rongMoi < 0 || rongMoi >= r.Width || rongMoi == menu.Width) return null;
            if (!Screen.FromControl(chu).Bounds.Contains(r)) return null;    // phần ngoài màn hình chụp ra đen
            var lop = new LopTruotMenu(r, menu.Width, rongMoi) { Owner = chu };
            if (!lop.Hien()) { lop.Dispose(); return null; }
            DangChay = true;
            lop._luongXong = false;
            new Thread(lop.LamTruot) { IsBackground = true, Priority = ThreadPriority.Highest, Name = "TruotMenuMuot" }.Start();
            return lop;
        }
        private LopTruotMenu(Rectangle vung, int rongTruoc, int rongSau)
        {
            _vung = vung;
            _rongTruoc = rongTruoc;
            _rongSau = rongSau;
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            Bounds = vung;
        }
        protected override CreateParams CreateParams
        {
            get
            {
                var cp = base.CreateParams;
                // layered | không hiện Alt+Tab | không lấy focus | chuột xuyên qua
                cp.ExStyle |= 0x00080000 | 0x00000080 | 0x08000000 | 0x00000020;
                return cp;
            }
        }
        protected override bool ShowWithoutActivation => true;
        protected override void OnPaintBackground(PaintEventArgs e) { }
        protected override void OnPaint(PaintEventArgs e) { }
        private bool Hien()
        {
            _hwnd = Handle;
            IntPtr man = GetDC(IntPtr.Zero);
            try
            {
                TaoDc(man, _vung.Width, _vung.Height, out _dcTruoc, out _bmpTruoc, out _cuTruoc);
                TaoDc(man, _vung.Width, _vung.Height, out _dcSau, out _bmpSau, out _cuSau);
                TaoDc(man, _vung.Width, _vung.Height, out _dcKhung, out _bmpKhung, out _cuKhung);
                TaoDc(man, _vung.Width, _vung.Height, out _dcTam, out _bmpTam, out _cuTam);
                if (!ChupTuCuaSo(_dcTruoc, Owner!, _vung)) return false;
            }
            finally { ReleaseDC(IntPtr.Zero, man); }
            BitBlt(_dcKhung, 0, 0, _vung.Width, _vung.Height, _dcTruoc, 0, 0, SRCCOPY);
            if (!CapNhat(255)) return false;                        // có hình TRƯỚC khi hiện => không chớp
            ShowWindow(_hwnd, 4 /*SW_SHOWNOACTIVATE*/);
            GetWindowRect(_hwnd, out var thuc);
            if (Rectangle.FromLTRB(thuc.L, thuc.T, thuc.R, thuc.B) != _vung) { ShowWindow(_hwnd, 0); return false; }
            return true;
        }
        /// <summary>Bề rộng thật đã đổi xong phía sau lớp phủ: vẽ xong ngay rồi chép bề mặt cửa sổ (không dính lớp phủ) làm ảnh SAU.</summary>
        private void ChupAnhSau(Form chu, Control menu)
        {
            if (IsDisposed || chu.IsDisposed) { _huyBo = true; return; }
            Rectangle rMenu = menu.RectangleToScreen(menu.ClientRectangle);
            if (menu.Width != _rongSau || rMenu.Left != _vung.Left || rMenu.Top != _vung.Top) { _huyBo = true; return; }
            // Vẽ đồng bộ toàn bộ rồi chờ DWM ghép xong khung đó => màn hình (dưới lớp phủ) đã là giao diện mới
            RedrawWindow(chu.Handle, IntPtr.Zero, IntPtr.Zero, RDW_INVALIDATE | RDW_ERASE | RDW_ALLCHILDREN | RDW_UPDATENOW);
            try { DwmFlush(); } catch { }
            bool ok = ChupTuCuaSo(_dcSau, chu, _vung);
            GdiFlush();
            if (ok) _coAnhSau = true; else _huyBo = true;
        }
        /// <summary>
        /// Chép vùng <paramref name="vung"/> (tọa độ màn hình) từ bề mặt của CHÍNH cửa sổ <paramref name="f"/>. DWM giữ bề mặt riêng cho từng
        /// cửa sổ nên lớp phủ / cửa sổ khác đè lên không lọt vào ảnh. Cố ý KHÔNG chụp màn hình, không PrintWindow, không
        /// SetWindowDisplayAffinity: đó là dấu hiệu phần mềm gián điệp mà trình diệt virus hay bắt.
        /// </summary>
        internal static bool ChupTuCuaSo(IntPtr dcDich, Form f, Rectangle vung)
        {
            Point goc = f.PointToScreen(Point.Empty);
            int x = vung.X - goc.X, y = vung.Y - goc.Y;
            if (x < 0 || y < 0 || x + vung.Width > f.ClientSize.Width || y + vung.Height > f.ClientSize.Height) return false;
            IntPtr dc = GetDC(f.Handle);
            if (dc == IntPtr.Zero) return false;
            try { return BitBlt(dcDich, 0, 0, vung.Width, vung.Height, dc, x, y, SRCCOPY); }
            finally { ReleaseDC(f.Handle, dc); }
        }
        private void LuuKhungKiemThu()
        {
            var ds = KiemThuKhung;
            if (ds == null) return;
            var anh = new Bitmap(_vung.Width, _vung.Height, System.Drawing.Imaging.PixelFormat.Format32bppRgb);
            using (var g = Graphics.FromImage(anh)) { IntPtr d = g.GetHdc(); BitBlt(d, 0, 0, _vung.Width, _vung.Height, _dcKhung, 0, 0, SRCCOPY); g.ReleaseHdc(d); }
            lock (ds) ds.Add((_tuLucBam.ElapsedMilliseconds, anh));
        }
        private void LamTruot()
        {
            var sw = Stopwatch.StartNew();
            try
            {
                bool moRong = _rongSau > _rongTruoc;
                // Thanh menu đang ẩn hẳn (kiểu Cổ điển) thì không có nền menu để kéo dài => chờ ảnh SAU rồi mới trượt
                if (_rongTruoc < 8)
                    while (!_coAnhSau && !_huyBo && !IsDisposed && sw.ElapsedMilliseconds < ToiDaMs) ChoKhungSau();
                // Trượt + chuyển dần ảnh: mép menu chạy theo đường cong chuẩn Material (0.4, 0, 0.2, 1) - khởi động êm, dừng êm.
                // Ảnh SAU về tới (giữa chừng) thì KHÔNG đổi phắt mà hòa dần từ ảnh ghép tạm sang ảnh sau trong ThoiGianHoaMs
                // => không có cú "nhảy" thanh icon -> menu đầy đủ / chữ -> icon. Khung cuối trùng khít giao diện thật.
                var swTruot = Stopwatch.StartNew();
                long tCoSau = -1;
                while (!_huyBo && !IsDisposed && sw.ElapsedMilliseconds < ToiDaMs)
                {
                    long ms = swTruot.ElapsedMilliseconds;
                    double t = Math.Min(1, ms / (double)ThoiGianTruotMs);
                    int w = (int)Math.Round(_rongTruoc + (_rongSau - _rongTruoc) * DuongCong(t));
                    double k = 0;
                    if (_coAnhSau)
                    {
                        if (tCoSau < 0) tCoSau = _rongTruoc < 8 ? -ThoiGianHoaMs : ms;   // đã chờ sẵn ảnh sau => dùng luôn
                        k = Math.Min(1, (ms - tCoSau) / (double)ThoiGianHoaMs);
                    }
                    VeKhung(w, moRong, k);
                    CapNhat(255);
                    LuuKhungKiemThu();
                    if (t >= 1 && k >= 1) break;
                    ChoKhungSau();
                }
                // Khung cuối = giao diện thật => mờ rất nhanh rồi gỡ (chỉ để che nếu giao diện vừa tự đổi gì đó)
                var swMo = Stopwatch.StartNew();
                while (!_huyBo && !IsDisposed && sw.ElapsedMilliseconds < ToiDaMs + ThoiGianMoMs)
                {
                    double t = Math.Min(1, swMo.ElapsedMilliseconds / (double)ThoiGianMoMs);
                    CapNhat((int)(255 * (1 - t)));
                    if (t >= 1) break;
                    ChoKhungSau();
                }
                if (!IsDisposed) CapNhat(0);
            }
            catch { }
            _luongXong = true;
            try { if (!IsDisposed && IsHandleCreated) BeginInvoke(new Action(Huy)); } catch { }
        }
        /// <summary>cubic-bezier(0.4, 0, 0.2, 1) (đường cong "standard" của Material, như transition CSS của các trang web).</summary>
        private static double DuongCong(double x)
        {
            if (x <= 0) return 0;
            if (x >= 1) return 1;
            const double x1 = 0.4, y1 = 0, x2 = 0.2, y2 = 1;
            static double B(double u, double a, double b) => 3 * (1 - u) * (1 - u) * u * a + 3 * (1 - u) * u * u * b + u * u * u;
            double lo = 0, hi = 1, s = x;
            for (int i = 0; i < 24; i++) { s = (lo + hi) / 2; if (B(s, x1, x2) < x) lo = s; else hi = s; }
            return B(s, y1, y2);
        }
        /// <summary>
        /// Ghép 1 khung bề rộng menu w. Nội dung: có ảnh SAU (k &gt; 0) là dùng ngay nội dung đã dàn lại - KHÔNG hòa trộn, vì
        /// 2 bố cục khác nhau chồng lên thành "bóng ma" (nút/cột nhân đôi, đã thử). Dải menu: hòa dần ảnh tạm -> ảnh sau theo
        /// <paramref name="k"/> (chữ mờ dần thành icon / icon thành menu đầy đủ).
        /// </summary>
        private void VeKhung(int w, bool moRong, double k)
        {
            int W = _vung.Width, H = _vung.Height;
            w = Math.Clamp(w, 0, W);
            GhepNoiDung(_dcKhung, w, k > 0);
            if (w > 0)
            {
                if (k >= 1) GhepMenu(_dcKhung, w, moRong, true);
                else
                {
                    GhepMenu(_dcKhung, w, moRong, false);
                    if (k > 0)
                    {
                        GhepMenu(_dcTam, w, moRong, true);
                        var blend = new TronNative { BlendOp = 0, BlendFlags = 0, SourceConstantAlpha = (byte)Math.Clamp((int)(k * 255), 0, 255), AlphaFormat = 0 };
                        GdiAlphaBlend(_dcKhung, 0, 0, w, H, _dcTam, 0, 0, w, H, blend);
                    }
                }
            }
            GdiFlush();
        }
        /// <summary>Dải menu rộng w từ ảnh TRƯỚC hoặc ảnh SAU.</summary>
        private void GhepMenu(IntPtr dich, int w, bool moRong, bool sau)
        {
            int H = _vung.Height;
            IntPtr nguon = sau ? _dcSau : _dcTruoc;
            int rNguon = sau ? _rongSau : _rongTruoc;            // bề rộng menu trong ảnh nguồn
            bool laMenuDayDu = moRong == sau;                    // ảnh nguồn là menu ĐẦY ĐỦ (rộng) hay thanh icon (hẹp)
            if (laMenuDayDu) BitBlt(dich, 0, 0, w, H, nguon, 0, 0, SRCCOPY);   // menu đầy đủ bị cắt / lộ dần theo mép
            else if (rNguon < 8)
            {
                // Menu ẩn hẳn (Cổ điển): không có thanh icon => dùng menu đầy đủ của ảnh kia, cắt theo mép
                BitBlt(dich, 0, 0, w, H, sau ? _dcTruoc : _dcSau, 0, 0, SRCCOPY);
            }
            else
            {
                // Thanh icon + kéo dài nền menu (cột trong phần đệm sát mép phải), giữ đường mép
                int mep = Math.Min(2, rNguon);
                BitBlt(dich, 0, 0, Math.Min(w, rNguon), H, nguon, 0, 0, SRCCOPY);
                if (w > rNguon)
                {
                    StretchBlt(dich, rNguon - mep, 0, w - rNguon, H, nguon, Math.Max(0, rNguon - 4), 0, 1, H, SRCCOPY);
                    BitBlt(dich, w - mep, 0, mep, H, nguon, rNguon - mep, 0, SRCCOPY);
                }
            }
        }
        /// <summary>Nội dung đặt từ mép menu w; thừa thì cắt bên phải, thiếu thì kéo dài cột mép phải.</summary>
        private void GhepNoiDung(IntPtr dich, int w, bool sau)
        {
            int W = _vung.Width, H = _vung.Height;
            int con = W - w;
            if (con <= 0) return;
            IntPtr nguon = sau ? _dcSau : _dcTruoc;
            int rNguon = sau ? _rongSau : _rongTruoc;
            int rongNd = W - rNguon;
            BitBlt(dich, w, 0, Math.Min(con, rongNd), H, nguon, rNguon, 0, SRCCOPY);
            int thieu = con - rongNd;
            if (thieu > 0) StretchBlt(dich, w + rongNd, 0, thieu, H, nguon, W - 1, 0, 1, H, SRCCOPY);
        }
        private static void ChoKhungSau()
        {
            // Khớp nhịp làm tươi màn hình (60/120/144 Hz); DWM không chạy => ngủ ~1 khung
            try { if (DwmFlush() == 0) return; } catch { }
            Thread.Sleep(8);
        }
        private bool CapNhat(int alpha)
        {
            var dst = new DiemNative { X = _vung.X, Y = _vung.Y };
            var size = new CoNative { Cx = _vung.Width, Cy = _vung.Height };
            var src = new DiemNative();
            var blend = new TronNative { BlendOp = 0, BlendFlags = 0, SourceConstantAlpha = (byte)Math.Clamp(alpha, 0, 255), AlphaFormat = 0 };
            return UpdateLayeredWindow(_hwnd, IntPtr.Zero, ref dst, ref size, _dcKhung, ref src, 0, ref blend, 2 /*ULW_ALPHA*/);
        }
        private void Huy()
        {
            if (IsDisposed) return;
            DangChay = false;
            try { Close(); } catch { }
            Dispose();
        }
        protected override void Dispose(bool disposing)
        {
            if (disposing && !_luongXong)
            {
                // Luồng trượt còn chạy (vd. Form1_5_HeThong_KhungChinh đóng giữa chừng): báo dừng và chờ nó xong trước khi xóa DC/ảnh nó đang dùng
                _huyBo = true;
                var sw = Stopwatch.StartNew();
                while (!_luongXong && sw.ElapsedMilliseconds < 500) Thread.Sleep(5);
            }
            if (disposing) DangChay = false;
            if (_luongXong)
            {
                XoaDc(ref _dcTruoc, ref _bmpTruoc, _cuTruoc);
                XoaDc(ref _dcSau, ref _bmpSau, _cuSau);
                XoaDc(ref _dcKhung, ref _bmpKhung, _cuKhung);
                XoaDc(ref _dcTam, ref _bmpTam, _cuTam);
            }
            base.Dispose(disposing);
        }
        private static void TaoDc(IntPtr man, int w, int h, out IntPtr dc, out IntPtr bmp, out IntPtr cu)
        {
            dc = CreateCompatibleDC(man);
            bmp = CreateCompatibleBitmap(man, w, h);
            cu = SelectObject(dc, bmp);
        }
        private static void XoaDc(ref IntPtr dc, ref IntPtr bmp, IntPtr cu)
        {
            if (dc != IntPtr.Zero)
            {
                if (cu != IntPtr.Zero) SelectObject(dc, cu);
                DeleteDC(dc); dc = IntPtr.Zero;
            }
            if (bmp != IntPtr.Zero) { DeleteObject(bmp); bmp = IntPtr.Zero; }
        }
        // ====== Win32 ======
        private const int SRCCOPY = 0x00CC0020;
        private const uint RDW_INVALIDATE = 0x1, RDW_ERASE = 0x4, RDW_ALLCHILDREN = 0x80, RDW_UPDATENOW = 0x100;
        [StructLayout(LayoutKind.Sequential)] private struct DiemNative { public int X, Y; }
        [StructLayout(LayoutKind.Sequential)] private struct CoNative { public int Cx, Cy; }
        [StructLayout(LayoutKind.Sequential)] private struct TronNative { public byte BlendOp, BlendFlags, SourceConstantAlpha, AlphaFormat; }
        [StructLayout(LayoutKind.Sequential)] private struct ChuNhatNative { public int L, T, R, B; }
        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool UpdateLayeredWindow(IntPtr hwnd, IntPtr hdcDst, ref DiemNative pptDst, ref CoNative psize,
            IntPtr hdcSrc, ref DiemNative pprSrc, int crKey, ref TronNative pblend, int dwFlags);
        [DllImport("user32.dll")] private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);
        [DllImport("user32.dll")] private static extern bool GetWindowRect(IntPtr h, out ChuNhatNative r);
        [DllImport("user32.dll")] private static extern IntPtr GetDC(IntPtr hWnd);
        [DllImport("user32.dll")] private static extern int ReleaseDC(IntPtr hWnd, IntPtr hdc);
        [DllImport("user32.dll")] private static extern bool RedrawWindow(IntPtr hWnd, IntPtr lprcUpdate, IntPtr hrgnUpdate, uint flags);
        [DllImport("dwmapi.dll")] private static extern int DwmFlush();
        [DllImport("gdi32.dll")] private static extern IntPtr CreateCompatibleDC(IntPtr hdc);
        [DllImport("gdi32.dll")] private static extern IntPtr CreateCompatibleBitmap(IntPtr hdc, int w, int h);
        [DllImport("gdi32.dll")] private static extern bool DeleteDC(IntPtr hdc);
        [DllImport("gdi32.dll")] private static extern IntPtr SelectObject(IntPtr hdc, IntPtr h);
        [DllImport("gdi32.dll")] private static extern bool DeleteObject(IntPtr h);
        [DllImport("gdi32.dll")] private static extern bool GdiFlush();
        [DllImport("gdi32.dll")]
        private static extern bool GdiAlphaBlend(IntPtr hdcDest, int x, int y, int w, int h, IntPtr hdcSrc, int sx, int sy, int sw, int sh, TronNative blend);
        [DllImport("gdi32.dll")]
        private static extern bool BitBlt(IntPtr hdcDest, int x, int y, int w, int h, IntPtr hdcSrc, int sx, int sy, int rop);
        [DllImport("gdi32.dll")]
        private static extern bool StretchBlt(IntPtr hdcDest, int x, int y, int w, int h, IntPtr hdcSrc, int sx, int sy, int sw, int sh, int rop);
    }
}

// ════════════════════ Phần gộp từ Module_ChuyenTrangMuot.cs (2026-11-30) ════════════════════
namespace PhanMemThiDua2026
{
    /// <summary>
    /// Hiệu ứng chuyển trang mờ dần kiểu web cho Form1_5_HeThong_KhungChinh (kiểu giao diện "Hiện đại").
    /// Vì sao cần: chuyển trang = ẩn trang cũ + hiện trang mới + vẽ lại cả trang (đo 23/11/2026: 50–125 ms, chủ yếu vẽ lưới
    /// Krypton) => người dùng thấy "đứng hình rồi nhảy cóc". Không làm nhanh hơn được nhiều, nhưng có thể CHE đi:
    ///  1) BatDau: chép vùng nội dung đang hiển thị từ chính cửa sổ phần mềm (~vài ms) và phủ lên đúng chỗ bằng 1 cửa sổ "layered"
    ///     (không nhận chuột, không lấy focus, thuộc Form1_5_HeThong_KhungChinh);
    ///  2) trang mới dựng + vẽ PHÍA SAU lớp phủ (không thấy cảnh vẽ dở);
    ///  3) KetThuc: lớp phủ mờ dần ~160 ms (chỉ đổi độ trong suốt bằng UpdateLayeredWindow — DWM ghép hình, gần như không tốn CPU)
    ///     rồi tự hủy. Quá 600 ms (luồng giao diện bận) thì hủy ngay, không bao giờ che trang mới lâu.
    /// Mọi lỗi đều bỏ qua => chuyển trang như cũ.
    /// </summary>
    internal sealed class LopChuyenTrang : Form
    {
        private int ThoiGianMoMs = 160;   // ảnh trang CŨ: mờ 160 ms; ảnh trang ĐÍCH (giống trang thật): mờ ngắn hơn
        private const int ToiDaMs = 600;
        private Bitmap? _anh;   // ảnh của NGƯỜI GỌI (chỉ mượn để tạo HBITMAP, không hủy)
        private readonly System.Windows.Forms.Timer _timer = new() { Interval = 15 };
        private readonly Stopwatch _tong = Stopwatch.StartNew();
        private IntPtr _memDc, _hBmp, _cu;
        // Chẩn đoán (đọc bằng công cụ kiểm thử): số lớp phủ đã tạo / đã hủy, thời điểm hủy gần nhất (ms kể từ lúc tạo)
        internal static int DemTao, DemHuy;
        /// <summary>CHỈ để kiểm thử: tắt hẳn hiệu ứng (so sánh có/không).</summary>
        internal static bool TatDeKiemThu;
        internal static string ViTriCuoi = "";   // chẩn đoán: vị trí mong muốn / thực tế của lớp phủ
        internal static long MsTonTaiCuoi;
        private Rectangle _vung;
        /// <summary>
        /// Vùng màn hình của <paramref name="vungNoiDung"/> nếu được phép phủ/chụp lúc này (form đang hiện, đang được dùng,
        /// tọa độ tin cậy); false nếu không nên. Không chụp gì.
        /// </summary>
        public static bool TinhVung(Control vungNoiDung, out Rectangle vungManHinh)
        {
            vungManHinh = Rectangle.Empty;
            if (TatDeKiemThu) return false;
            try
            {
                var f = vungNoiDung.FindForm();
                if (f == null || !f.Visible || f.WindowState == FormWindowState.Minimized || !vungNoiDung.IsHandleCreated) return false;
                if (!ReferenceEquals(Form.ActiveForm, f)) return false;            // chỉ khi người dùng đang thao tác trên Form1_5_HeThong_KhungChinh
                if (!ToaDoManHinhTinCay(f)) return false;                          // tọa độ bị Windows "ảo hóa DPI" => chụp lệch chỗ
                Rectangle r = vungNoiDung.RectangleToScreen(vungNoiDung.ClientRectangle);
                r.Intersect(Screen.FromControl(f).Bounds);
                if (r.Width < 40 || r.Height < 40) return false;
                vungManHinh = r;
                return true;
            }
            catch (Exception ex) { Debug.WriteLine("[ChuyenTrangMuot] vùng: " + ex.Message); return false; }
        }
        /// <summary>
        /// Chép vùng nội dung đang hiển thị từ chính cửa sổ phần mềm (vài ms, không chụp màn hình). Trả null nếu không nên/không thể
        /// (form ẩn, thu nhỏ, không phải cửa sổ đang được dùng...). Người gọi giữ và tự hủy ảnh.
        /// </summary>
        public static Bitmap? ChupVung(Control vungNoiDung, out Rectangle vungManHinh)
        {
            if (!TinhVung(vungNoiDung, out vungManHinh)) return null;
            try
            {
                var f = vungNoiDung.FindForm()!;
                Rectangle r = vungManHinh;
                vungManHinh = Rectangle.Empty;
                var anh = new Bitmap(r.Width, r.Height, PixelFormat.Format32bppRgb);
                bool ok;
                using (var g = Graphics.FromImage(anh))
                {
                    IntPtr dc = g.GetHdc();
                    try { ok = LopTruotMenu.ChupTuCuaSo(dc, f, r); }
                    finally { g.ReleaseHdc(dc); }
                }
                if (!ok) { anh.Dispose(); return null; }
                vungManHinh = r;
                return anh;
            }
            catch (Exception ex) { Debug.WriteLine("[ChuyenTrangMuot] chụp: " + ex.Message); return null; }
        }
        /// <summary>
        /// Phủ ảnh <paramref name="anh"/> lên đúng vùng màn hình (hiện NGAY, DWM ghép hình — không chờ luồng giao diện).
        /// Lớp phủ chép ảnh sang bộ nhớ riêng => người gọi vẫn giữ/hủy ảnh của mình bình thường.
        /// </summary>
        public static LopChuyenTrang? BatDau(Form chu, Bitmap anh, Rectangle vungManHinh, int thoiGianMoMs = 160)
        {
            try
            {
                if (anh.Width != vungManHinh.Width || anh.Height != vungManHinh.Height) return null;
                var lop = new LopChuyenTrang(anh, vungManHinh) { Owner = chu, ThoiGianMoMs = Math.Clamp(thoiGianMoMs, 40, 400) };
                if (!lop.Hien()) { lop.Dispose(); return null; }
                DemTao++;
                return lop;
            }
            catch (Exception ex) { Debug.WriteLine("[ChuyenTrangMuot] " + ex.Message); return null; }
        }
        private LopChuyenTrang(Bitmap anh, Rectangle vung)
        {
            _anh = anh;
            _vung = vung;
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            Bounds = vung;
            _timer.Tick += (s, e) => BuocMo();
        }
        protected override CreateParams CreateParams
        {
            get
            {
                var cp = base.CreateParams;
                // layered (ghép hình bằng DWM) | không hiện Alt+Tab | không lấy focus | chuột xuyên qua
                cp.ExStyle |= 0x00080000 | 0x00000080 | 0x08000000 | 0x00000020;
                return cp;
            }
        }
        protected override bool ShowWithoutActivation => true;
        protected override void OnPaintBackground(PaintEventArgs e) { }
        protected override void OnPaint(PaintEventArgs e) { }
        private bool Hien()
        {
            _ = Handle;   // tạo cửa sổ (chưa hiện)
            _memDc = CreateCompatibleDC(IntPtr.Zero);
            _hBmp = _anh!.GetHbitmap();
            _cu = SelectObject(_memDc, _hBmp);
            _anh = null;                                            // đã chép sang HBITMAP riêng: không giữ ảnh của người gọi
            if (!CapNhat(255)) return false;                        // có hình TRƯỚC khi hiện => không chớp
            ShowWindow(Handle, 4 /*SW_SHOWNOACTIVATE*/);
            GetWindowRect(Handle, out var thuc);
            var rThuc = Rectangle.FromLTRB(thuc.L, thuc.T, thuc.R, thuc.B);
            ViTriCuoi = $"muốn {_vung} | thực {rThuc} | Bounds {Bounds}";
            // Lớp phủ không nằm ĐÚNG vùng nội dung (lệch DPI giữa các màn hình...) => gỡ ngay: thà chuyển trang thường còn hơn
            // phủ một mảng ảnh lệch chỗ lên thanh menu / nội dung (người dùng thấy menu trái "thòi ra thụt vào").
            if (rThuc != _vung) { ShowWindow(Handle, 0 /*SW_HIDE*/); return false; }
            return true;
        }
        /// <summary>
        /// true khi tọa độ màn hình của form là px THẬT: luồng chạy ở chế độ Per-Monitor và DPI của cửa sổ = DPI màn hình chứa nó.
        /// Sai một trong hai (đổi tỷ lệ 125% -> 100% chưa đăng xuất, exe bị đặt "Override high DPI scaling" trong Compatibility,
        /// cửa sổ đang vắt giữa 2 màn hình khác tỷ lệ) thì Windows co giãn tọa độ => ảnh chụp và lớp phủ lệch khỏi vùng nội dung.
        /// Máy cũ không có các API này => giữ hành vi cũ.
        /// </summary>
        internal static bool ToaDoManHinhTinCay(Form f)
        {
            try
            {
                if (GetAwarenessFromDpiAwarenessContext(GetThreadDpiAwarenessContext()) != 2 /*DPI_AWARENESS_PER_MONITOR_AWARE*/) return false;
                uint dpiCuaSo = GetDpiForWindow(f.Handle);
                IntPtr man = MonitorFromWindow(f.Handle, 2 /*MONITOR_DEFAULTTONEAREST*/);
                if (dpiCuaSo == 0 || man == IntPtr.Zero || GetDpiForMonitor(man, 0 /*MDT_EFFECTIVE_DPI*/, out uint dx, out _) != 0) return true;
                return dx == dpiCuaSo && f.DeviceDpi == (int)dpiCuaSo;
            }
            catch (EntryPointNotFoundException) { return true; }
            catch (DllNotFoundException) { return true; }
        }
        [DllImport("user32.dll")] private static extern IntPtr GetThreadDpiAwarenessContext();
        [DllImport("user32.dll")] private static extern int GetAwarenessFromDpiAwarenessContext(IntPtr ctx);
        [DllImport("user32.dll")] private static extern uint GetDpiForWindow(IntPtr hwnd);
        [DllImport("user32.dll")] private static extern IntPtr MonitorFromWindow(IntPtr hwnd, uint flags);
        [DllImport("shcore.dll")] private static extern int GetDpiForMonitor(IntPtr hmon, int type, out uint dpiX, out uint dpiY);
        private bool CapNhat(int alpha)
        {
            var dst = new DiemNative { X = _vung.X, Y = _vung.Y };
            var size = new CoNative { Cx = _vung.Width, Cy = _vung.Height };
            var src = new DiemNative();
            var blend = new TronNative { BlendOp = 0, BlendFlags = 0, SourceConstantAlpha = (byte)Math.Clamp(alpha, 0, 255), AlphaFormat = 0 };
            IntPtr h = _hwnd != IntPtr.Zero ? _hwnd : Handle;   // luồng làm mờ dùng hwnd đã lưu (không gọi Control.Handle khác luồng)
            return UpdateLayeredWindow(h, IntPtr.Zero, ref dst, ref size, _memDc, ref src, 0, ref blend, 2 /*ULW_ALPHA*/);
        }
        /// <summary>Trang mới đã dựng + vẽ xong phía sau: bắt đầu mờ dần rồi tự hủy.</summary>
        public void KetThuc()
        {
            if (IsDisposed) return;
            if (_tong.ElapsedMilliseconds > ToiDaMs) { Huy(); return; }
            _hwnd = Handle;
            // Làm mờ trên LUỒNG RIÊNG: ngay sau khi chuyển, trang mới thường nạp dữ liệu làm luồng giao diện bận => bộ đếm của
            // luồng giao diện không chạy được và lớp phủ đứng yên che trang mới (đo: tới 1,2 giây). UpdateLayeredWindow chỉ đổi độ
            // trong suốt (không gửi thông điệp vào cửa sổ) nên gọi từ luồng khác được; hủy cửa sổ vẫn chuyển về luồng giao diện.
            var luong = new Thread(LamMoNen) { IsBackground = true, Priority = ThreadPriority.AboveNormal, Name = "ChuyenTrangMuot" };
            luong.Start();
        }
        private IntPtr _hwnd;
        private volatile bool _daMoXong;
        private void LamMoNen()
        {
            var sw = Stopwatch.StartNew();
            try
            {
                while (!IsDisposed)
                {
                    double t = sw.ElapsedMilliseconds / (double)ThoiGianMoMs;
                    if (t >= 1) break;
                    double e = 1 - Math.Pow(1 - t, 2);              // chậm dần cuối
                    CapNhat((int)(255 * (1 - e)));
                    Thread.Sleep(12);
                }
                if (!IsDisposed) CapNhat(0);                        // trong suốt hẳn (vô hình, chuột xuyên qua)
            }
            catch { }
            _daMoXong = true;
            try { if (!IsDisposed && IsHandleCreated) BeginInvoke(new Action(Huy)); } catch { }
        }
        private void BuocMo()
        {
            // (Dự phòng — không dùng nữa: làm mờ chạy ở luồng riêng LamMoNen)
            if (IsDisposed || !_daMoXong) return;
            Huy();
        }
        private void Huy()
        {
            if (IsDisposed) return;
            DemHuy++;
            MsTonTaiCuoi = _tong.ElapsedMilliseconds;
            _timer.Stop();
            try { Close(); } catch { }
            Dispose();
        }
        protected override void Dispose(bool disposing)
        {
            // Luồng làm mờ còn chạy (vd. Form1_5_HeThong_KhungChinh đóng giữa chừng): chờ tối đa ~ThoiGianMoMs để nó xong trước khi xóa DC/ảnh nó đang dùng
            if (disposing && _hwnd != IntPtr.Zero && !_daMoXong)
            {
                var sw = Stopwatch.StartNew();
                while (!_daMoXong && sw.ElapsedMilliseconds < ThoiGianMoMs + 100) Thread.Sleep(5);
            }
            if (disposing)
            {
                _timer.Stop(); _timer.Dispose();
            }
            if (_memDc != IntPtr.Zero)
            {
                if (_cu != IntPtr.Zero) SelectObject(_memDc, _cu);
                DeleteDC(_memDc); _memDc = IntPtr.Zero;
            }
            if (_hBmp != IntPtr.Zero) { DeleteObject(_hBmp); _hBmp = IntPtr.Zero; }
            base.Dispose(disposing);
        }
        // ====== Win32 ======
        [StructLayout(LayoutKind.Sequential)] private struct DiemNative { public int X, Y; }
        [StructLayout(LayoutKind.Sequential)] private struct CoNative { public int Cx, Cy; }
        [StructLayout(LayoutKind.Sequential)] private struct TronNative { public byte BlendOp, BlendFlags, SourceConstantAlpha, AlphaFormat; }
        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool UpdateLayeredWindow(IntPtr hwnd, IntPtr hdcDst, ref DiemNative pptDst, ref CoNative psize,
            IntPtr hdcSrc, ref DiemNative pprSrc, int crKey, ref TronNative pblend, int dwFlags);
        [DllImport("user32.dll")] private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);
        [StructLayout(LayoutKind.Sequential)] private struct ChuNhatNative { public int L, T, R, B; }
        [DllImport("user32.dll")] private static extern bool GetWindowRect(IntPtr h, out ChuNhatNative r);
        [DllImport("gdi32.dll")] private static extern IntPtr CreateCompatibleDC(IntPtr hdc);
        [DllImport("gdi32.dll")] private static extern bool DeleteDC(IntPtr hdc);
        [DllImport("gdi32.dll")] private static extern IntPtr SelectObject(IntPtr hdc, IntPtr h);
        [DllImport("gdi32.dll")] private static extern bool DeleteObject(IntPtr h);
    }
}
