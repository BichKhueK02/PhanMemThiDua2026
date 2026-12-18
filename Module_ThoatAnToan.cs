// TÓM TẮT MODULE Module_ThoatAnToan (tự sinh bằng công cụ quét Roslyn E:\25. TomTatModule, không sửa tay, chạy lại công cụ để cập nhật)
// Khai báo: Module_ThoatAnToan (static class)
// Được dùng ở 10 tệp: 7 form, 2 module, 1 tệp khác.
//    Các form gọi: Form1_4_HeThong_XacMinhAdmin, Form1_5_HeThong_KhungChinh, Form2_2_PhanLoai_DanhSach, Form3_2_ThiDua_CaNhan,
//       Form6_1_CaiDat_TrangChinh, Form6_14_CaiDat_GoCaiDat, Form7_2_CongCu_CauHinhCSDL
//    Các module gọi: Module_HoSoThiDua, Module_KhoiDongLai
//    Tệp khác gọi: Program
//
// 1. Biến DangThoat được dùng ở 4 tệp:
//    - Form1_5_HeThong_KhungChinh, trong hàm: Form1_5_HeThong_KhungChinh_FormClosing
//    - Form3_2_ThiDua_CaNhan, trong hàm: DungSanTinhPhanLoaiThangAsync
//    - Program, trong hàm: ConfigureGlobalExceptionHandlers
//    - Module_HoSoThiDua, trong hàm: DungSanAsync, LamNongGiaiMaSoHieu, XuLyDong
//
// 2. Hàm KichHoatESC được gọi ở 2 tệp:
//    - Form1_5_HeThong_KhungChinh, trong hàm: khởi tạo
//    - Form2_2_PhanLoai_DanhSach, trong hàm: Form2_2_PhanLoai_DanhSach_Show
//
// 3. Hàm ThoatDutKhoat được gọi ở 5 tệp:
//    - Form1_4_HeThong_XacMinhAdmin, trong hàm: btn_XacThuc_Click
//    - Form6_1_CaiDat_TrangChinh, trong hàm: kryptonButton1_Khoiphuc_Click, kryptonButton1_SaoLuu_Click, quenMatKhauAd_ToolStripMenuItem_Click
//    - Form6_14_CaiDat_GoCaiDat, trong hàm: Btn_GoCaiDat_Click
//    - Form7_2_CongCu_CauHinhCSDL, trong hàm: btn_DangNhap_Click
//    - Module_KhoiDongLai, trong hàm: KhoiDongLaiPhanMem
// HẾT TÓM TẮT MODULE Module_ThoatAnToan
///Phiên bản 3 – ESC hỏi thoát (KeyDown của Form), không rò rỉ Form,
///đóng đủ mọi Form, không bị FormClosing chặn, luôn có chốt chặn cuối cùng (tự kết thúc tiến trình)
///
using System.Diagnostics;
namespace PhanMemThiDua2026
{
    public static class Module_ThoatAnToan
    {
        //TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026
        // ===================== NGUYÊN TẮC THIẾT KẾ =====================
        // ESC (KeyDown của Form) -> MessageBox có chủ sở hữu -> ThoatKhanCap(): dọn nhật ký có giới hạn thời gian -> Environment.Exit,
        // kèm "chốt chặn" (luồng riêng) tự kết thúc tiến trình sau vài giây nếu mọi thứ vẫn kẹt (ProcessExit/finalizer treo...).
        // 2026-12-02: BỎ luồng giám sát dò phím ESC khi treo (GetAsyncKeyState + GetForegroundWindow là dấu hiệu quen thuộc của keylogger,
        // dễ bị Kaspersky/Bkav/Windows Defender nhận nhầm là mã độc khi đóng gói Portable). Khi giao diện treo thật, dùng hộp thoại
        // "Not Responding" của chính Windows (có nút đóng chương trình).
        private const string TIEU_DE = "Thoát khẩn cấp";
        private const string NOI_DUNG = "Bạn có muốn thoát phần mềm ngay bây giờ?";
        private const int THOI_GIAN_CHO_KHAN_CAP_MS = 3000; // quá hạn này mà chưa thoát được -> tự kết thúc tiến trình
        private const int THOI_GIAN_CHO_THONG_THUONG_MS = 10000;
        private const int THOI_GIAN_XA_LOG_MS = 1800;
        // 0/1 – khóa không cho hiện 2 hộp hỏi cùng lúc (từ cả 2 đường) và không phụ thuộc luồng
        private static int _dangHoi;
        private static int _uiThreadId;                           // luồng giao diện (gán ở lần KichHoatESC đầu tiên, luôn gọi từ luồng giao diện)
        private static volatile SynchronizationContext? _uiContext;
        // ===================== ĐĂNG KÝ ESC CHO FORM =====================
        /// <summary>Kích hoạt ESC cho Form. Gọi từ luồng giao diện (thường trong constructor hoặc Load). Gọi lặp lại nhiều lần vẫn an toàn.</summary>
        public static void KichHoatESC(Form frm)
        {
            if (frm == null || frm.IsDisposed) return;
            if (_uiThreadId == 0)
            {
                _uiThreadId = Environment.CurrentManagedThreadId;
                _uiContext = SynchronizationContext.Current;
            }
            else
            {
                _uiContext ??= SynchronizationContext.Current;
            }
            frm.KeyPreview = true; // Form nhận phím trước các control con
            // "-=" rồi "+=" cùng 1 delegate tĩnh: không bao giờ bị đăng ký đôi, không cần bảng theo dõi (bản cũ giữ Form trong HashSet mãi mãi)
            frm.KeyDown -= FrmKeyDown;
            frm.KeyDown += FrmKeyDown;
        }
        // ===================== ĐƯỜNG 1: GIAO DIỆN CÒN SỐNG =====================
        private static void FrmKeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Escape) return;
            // Đã xử lý ở đây: ESC không "chảy" tiếp xuống control con (vd. tự đóng hộp thoại phía sau khi người dùng chỉ định bấm "Không")
            e.Handled = true;
            e.SuppressKeyPress = true;
            if (Interlocked.CompareExchange(ref _dangHoi, 1, 0) != 0) return;   // đang có 1 hộp hỏi rồi
            bool thoat;
            try
            {
                // Có chủ sở hữu (Form hiện tại): hộp thoại luôn nằm trên cùng, không bị lọt ra sau cửa sổ khác như bản cũ
                thoat = MessageBox.Show(sender as IWin32Window, NOI_DUNG, TIEU_DE,
                            MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes;
            }
            catch
            {
                thoat = true;   // như bản gốc: không hiện được hộp thoại -> vẫn thoát
            }
            finally
            {
                Interlocked.Exchange(ref _dangHoi, 0);
            }
            if (thoat) ThoatKhanCap();
        }
        /// <summary>Thoát khẩn cấp: cố đóng Form nhưng KHÔNG để Form nào chặn được; tối đa ~3 giây là tiến trình kết thúc.</summary>
        public static void ThoatKhanCap() => ThoatCore(khanCap: true, dongForm: true);
        /// <summary>
        /// Thoát DỨT KHOÁT, không đi qua Application.Exit() và FormClosing. Dùng khi phần mềm BẮT BUỘC phải tắt:
        ///  - đã bàn giao cho ServiceData / trình gỡ cài đặt (chúng cần phần mềm mẹ nhả tệp CSDL);
        ///  - chính sách bảo mật (nhập sai mật khẩu quá số lần).
        /// LÝ DO: Application.Exit() duyệt Application.OpenForms và gọi FormClosing của từng Form; Form1_5_HeThong_KhungChinh lại Dispose
        /// các Form con trong FormClosing => "Collection was modified; enumeration operation may not execute" (InvalidOperationException),
        /// phần mềm KHÔNG thoát. Ngoài ra nếu Cài đặt chọn "Trở về form đăng nhập", Form1_5_HeThong_KhungChinh hủy lệnh đóng và mở lại Form đăng nhập.
        /// Ở đây: ẩn mọi cửa sổ (không đổi danh sách Form), ghi nốt nhật ký (có giới hạn thời gian), rồi Environment.Exit —
        /// đúng như nhánh "thoát hoàn toàn" của Form1_5_HeThong_KhungChinh vẫn làm. Có chốt chặn ~3 giây tự kết thúc tiến trình nếu bước nào kẹt.
        /// </summary>
        public static void ThoatDutKhoat()
        {
            DatDongHoKetThuc(THOI_GIAN_CHO_KHAN_CAP_MS);
            try
            {
                var ds = new Form[Application.OpenForms.Count];  // sao chép trước rồi mới thao tác
                for (int i = 0; i < ds.Length; i++) ds[i] = Application.OpenForms[i]!;
                foreach (var f in ds)
                {
                    // Chỉ ẩn cửa sổ gốc: ẩn lẻ từng trang con trước cửa sổ chứa nó làm màn hình giật (trang biến mất, khung còn lại)
                    try { if (f != null && !f.IsDisposed && f.TopLevel && f.Visible) f.Hide(); } catch { }
                }
            }
            catch { }
            XaLogToiDa();
            Environment.Exit(0);
        }
        private static void ThoatCore(bool khanCap, bool dongForm)
        {
            // Chốt chặn đặt TRƯỚC mọi thứ khác: dù bước nào bên dưới kẹt thì tiến trình vẫn tự kết thúc
            DatDongHoKetThuc(khanCap ? THOI_GIAN_CHO_KHAN_CAP_MS : THOI_GIAN_CHO_THONG_THUONG_MS);
            if (dongForm)
            {
                bool trenLuongGiaoDien = _uiThreadId == 0 || Environment.CurrentManagedThreadId == _uiThreadId;
                if (trenLuongGiaoDien)
                {
                    DongTatCaForm();
                }
                else if (!khanCap && _uiContext is { } ctx)
                {
                    // Gọi từ luồng khác: đóng Form phải làm trên luồng giao diện (không chờ, vì có thể giao diện đang bận)
                    ctx.Post(static _ =>
                    {
                        DongTatCaForm();
                        XaLogToiDa();
                        Application.Exit();
                    }, null);
                    return;
                }
            }
            XaLogToiDa();
            if (khanCap) Environment.Exit(0);
            else Application.Exit();
        }
        private static void DongTatCaForm()
        {
            // Bản cũ lặp thẳng trên Application.OpenForms: Close() làm bộ sưu tập thay đổi -> InvalidOperationException,
            // bị "catch {}" nuốt mất nên chỉ Form đầu tiên được đóng. Sao chép ra mảng trước, đóng từ Form mở sau cùng trở về trước.
            Form[] ds;
            try
            {
                ds = new Form[Application.OpenForms.Count];
                for (int i = 0; i < ds.Length; i++) ds[i] = Application.OpenForms[i]!;
            }
            catch
            {
                return;
            }
            for (int i = ds.Length - 1; i >= 0; i--)
            {
                try
                {
                    Form f = ds[i];
                    if (f != null && !f.IsDisposed) f.Close();
                }
                catch { /* 1 Form lỗi khi đóng không được cản các Form còn lại */ }
            }
        }
        /// <summary>Ghi nốt nhật ký còn trong hàng đợi, có giới hạn thời gian (đĩa chậm/treo cũng không giữ được việc thoát).</summary>
        private static void XaLogToiDa()
        {
            try
            {
                Task.Run(() =>
                {
                    Module_NhatKy.XaHetNhatKy();          // nhật ký người dùng (bảng NhatKyUngDung) còn trong hàng đợi
                    Module_BaoVeDuLieu.FlushFinalLogs();  // nhật ký kỹ thuật (tệp)
                }).Wait(THOI_GIAN_XA_LOG_MS);
            }
            catch { }
        }
        /// <summary>
        /// true khi phần mềm đang CHỦ ĐỘNG thoát (ThoatDutKhoat / ThoatKhanCap / thoát thường, Form1_5_HeThong_KhungChinh thoát hẳn).
        /// Lúc này các tác vụ nền còn dở (await gửi về form đã hủy...) có thể ném lỗi vô hại:
        /// bộ bẫy lỗi toàn cục (Program) chỉ ghi nhật ký, KHÔNG bật hộp thoại (trước đây hộp "Lỗi Hệ Thống" chớp lên rồi biến mất).
        /// </summary>
        public static volatile bool DangThoat;
        private static void DatDongHoKetThuc(int mili)
        {
            DangThoat = true;
            try
            {
                new Thread(() =>
                {
                    try
                    {
                        Thread.Sleep(mili);
                        using var p = Process.GetCurrentProcess();
                        p.Kill();   // TerminateProcess: kết thúc ngay kể cả khi ProcessExit/finalizer/FormClosing đang kẹt
                    }
                    catch { }
                })
                { IsBackground = true, Name = "ThoatAnToan.ChotChan" }.Start();
            }
            catch { }
        }
    }
}