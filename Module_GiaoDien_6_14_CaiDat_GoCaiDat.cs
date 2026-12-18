// TÓM TẮT MODULE Module_GiaoDien_6_14_CaiDat_GoCaiDat (tự sinh bằng công cụ quét Roslyn E:\25. TomTatModule, không sửa tay, chạy lại công cụ để cập nhật)
// Khai báo: Module_GiaoDien_6_14_CaiDat_GoCaiDat (static class), Module_GoCaiDat (static class)
// Được dùng ở 3 tệp: 1 form, 1 module, 1 tệp khác.
//    Các form gọi: Form6_14_CaiDat_GoCaiDat
//    Các module gọi: Module_ManifestCSDL
//    Tệp khác gọi: Program
//
// 1. Hàm ApDung được gọi ở 1 tệp:
//    - Form6_14_CaiDat_GoCaiDat, trong hàm: khởi tạo
//
// 2. Hàm Module_GoCaiDat.DangGoCaiDat được gọi ở 2 tệp:
//    - Program, trong hàm: Main
//    - Module_ManifestCSDL, trong hàm: ChotKhiThoat
//
// 3. Hàm Module_GoCaiDat.KhoiChay được gọi ở 1 tệp:
//    - Form6_14_CaiDat_GoCaiDat, trong hàm: Btn_GoCaiDat_Click
// HẾT TÓM TẮT MODULE Module_GiaoDien_6_14_CaiDat_GoCaiDat
using System.Diagnostics;
using Krypton.Toolkit;
using Color = System.Drawing.Color;
using static PhanMemThiDua2026.Module_GiaoDienXanhLa;
using System.Security.Cryptography;
using System.Text;
namespace PhanMemThiDua2026
{
    // =====================================================================================
    //  GIAO DIỆN TÔNG XANH LÁ CHO Form6_14_CaiDat_GoCaiDat — CHỈ TRÌNH BÀY, KHÔNG CÓ LOGIC NGHIỆP VỤ
    //  (mẫu chung: Module_GiaoDienXanhLa.cs). Không sửa Designer; chuyển nguyên control sang thẻ mới nên
    //  xác thực mật khẩu, đếm sai 3 lần và gỡ cài đặt giữ nguyên. Nút "Gỡ cài đặt" giữ màu đỏ.
    //  Dùng trong Form6_14_CaiDat_GoCaiDat: constructor, sau InitializeComponent():   Module_GiaoDien_6_14_CaiDat_GoCaiDat.ApDung(this);
    // =====================================================================================
    internal static class Module_GiaoDien_6_14_CaiDat_GoCaiDat
    {
        private const int RongForm = 460;
        private const int CaoChan = 62;
        private const int CaoNut = 34;
        private const int GianHaiO = 16;      // khoảng cách thêm giữa ô tài khoản và ô mật khẩu
        private const int CaoDongChon = 34;

        public static void ApDung(Form f)
        {
            // Tạm dừng dàn trang cả cây control: chỉ dàn 1 lượt khi xong (đo 16/12: tránh dàn lại sau từng lần gán lề/phông/cột)
            Module_TamDungBoCuc.ChayKhongDanTrang(f, () =>
            {
                try { Dung(f); }
                catch (Exception ex) { Debug.WriteLine($"[Module_GiaoDien_6_14_CaiDat_GoCaiDat] {ex}"); }   // lỗi trình bày không được làm form không mở
            });
        }

        private static void Dung(Form f)
        {
            var theCu = Tim<Panel>(f, "cardPanel");
            var nhanTen = Tim<Label>(f, "label1");
            var nhanMatKhau = Tim<Label>(f, "label2");
            var oTen = Tim<KryptonTextBox>(f, "Text_Admin");
            var oMatKhau = Tim<KryptonTextBox>(f, "Text_Password");
            var chon = Tim<CheckBox>(f, "Chex_HienMatKhau");
            var nutGo = Tim<KryptonButton>(f, "Btn_GoCaiDat");
            var nutHuongDan = Tim<KryptonButton>(f, "kryptonButton_HuongDanToi");
            var nutDong = Tim<KryptonButton>(f, "Btn_Thoat");
            if (theCu == null || nhanTen == null || nhanMatKhau == null || oTen == null || oMatKhau == null
                || chon == null || nutGo == null || nutHuongDan == null || nutDong == null) return;

            f.SuspendLayout();
            try
            {
                var the = new TheXanh("Xác thực tài khoản Admin") { TabIndex = 0, GianHang = GianHaiO };
                KieuNhan(nhanTen);
                KieuNhan(nhanMatKhau);
                KieuONhap(oTen, chiDoc: true);   // tên tài khoản chỉ để xem
                KieuONhap(oMatKhau);
                the.Them(nhanTen, oTen, 0, caHang: true);
                the.Them(nhanMatKhau, oMatKhau, 1, caHang: true);
                int caoThe = the.CaoChuan + CaoDongChon;
                chon.BackColor = Color.White;
                the.ThemTuDo(chon, t => new Rectangle(t.Px(TheXanh.LeNgang), t.Px(caoThe - TheXanh.LeDuoi - 24),
                    chon.PreferredSize.Width, t.Px(22)));
                oMatKhau.TabIndex = 0;           // mở form là gõ mật khẩu ngay
                chon.TabIndex = 1;
                oTen.TabIndex = 2;

                KieuNutNguyHiem(nutGo);
                KieuNutPhu(nutHuongDan);
                KieuNutPhu(nutDong);

                var dauTrang = TaoDauTrang(f, "Gỡ cài đặt phần mềm", "Nhập mật khẩu Admin để xác nhận quyền gỡ");
                var khung = new KhungXanh(k =>
                {
                    int le = Px(k, 20);
                    dauTrang.SetBounds(0, 0, k.Width, Px(k, CaoDauTrang));
                    the.SetBounds(le, Px(k, CaoDauTrang + 12), k.Width - 2 * le, Px(k, caoThe));

                    int caoNut = Px(k, CaoNut), y = k.Height - Px(k, CaoChan) + (Px(k, CaoChan) - caoNut) / 2;
                    int phai = k.Width - le;
                    foreach (var (nut, rong) in new[] { (nutGo, 146), (nutHuongDan, 130), (nutDong, 100) })
                    {
                        phai -= Px(k, rong);
                        nut.SetBounds(phai, y, Px(k, rong), caoNut);
                        phai -= Px(k, 10);
                    }
                });
                khung.Controls.Add(dauTrang);
                khung.Controls.Add(the);
                Chuyen(khung, nutGo);
                Chuyen(khung, nutDong);
                Chuyen(khung, nutHuongDan);
                nutGo.TabIndex = 1;
                nutDong.TabIndex = 2;
                nutHuongDan.TabIndex = 3;

                theCu.Visible = false;           // bố cục cũ: ẩn, vẫn giải phóng cùng form
                f.BackColor = Nen;
                f.ClientSize = new Size(Px(f, RongForm), Px(f, CaoDauTrang + 12 + caoThe + CaoChan));
                f.Controls.Add(khung);
                khung.BringToFront();
            }
            finally
            {
                f.ResumeLayout(true);
            }
        }
    }
}

// ════════════════════ Phần gộp từ Module_GoCaiDat.cs (2026-12-09) ════════════════════
namespace PhanMemThiDua2026
{
    /// <summary>
    /// Phía phần mềm mẹ của quy trình gỡ cài đặt (thay cho Module_BaoMatAES.DuongVaoTraiTimEm + tệp ".uninstall.key").
    ///
    /// Cách làm: chạy Uninstall_PhanMemThiDua2026.exe và ghi 1 DÒNG yêu cầu vào stdin của nó rồi đóng. Không ghi tệp ra đĩa,
    /// không dùng khóa/IV nhúng cứng, không đặt thuộc tính Hidden|System.
    ///
    /// Lưu ý trung thực: dòng yêu cầu chỉ chống gỡ NHẦM (bấm đúp vào exe gỡ cài đặt sẽ bị từ chối). Nó KHÔNG phải ranh giới bảo mật:
    /// điều kiện thật sự là mật khẩu Admin ở Form6_14_CaiDat_GoCaiDat. Vì vậy cố ý không dùng bí mật dùng chung trong exe (loại bí mật đó
    /// ai có exe cũng lấy được, và chuỗi khóa nhúng cứng chính là thứ phần mềm diệt virus hay nghi ngờ).
    ///
    /// Định dạng (khớp Program.DocGoi của Uninstall_PhanMemThiDua2026 2.x):
    ///   PMTDUN3|1|pid|unixGiayUTC|nonceHex|KEEP/ALL|base64(UTF-8 thư mục cài đặt)
    /// </summary>
    internal static class Module_GoCaiDat
    {
        private const string TIEN_TO_GOI = "PMTDUN3";
        private const string TEN_EXE_GO = "Uninstall_PhanMemThiDua2026.exe";
        private const int PHIEN_BAN_TOI_THIEU = 2;   // trình gỡ cài đặt 1.x dùng tệp khóa cũ, không hiểu giao thức này
        /// <summary>
        /// Trình gỡ cài đặt (giai đoạn 1 trong thư mục cài đặt, hoặc giai đoạn 2 chạy từ %TEMP%) đang chạy.
        /// Phần mềm mẹ KHÔNG được khởi động lúc này: nó sẽ mở CSDL trong thư mục đang bị xóa
        /// (vd ServiceData bị trình gỡ yêu cầu đóng và tự mở lại mẹ, hoặc người dùng bấm shortcut).
        /// </summary>
        public static bool DangGoCaiDat()
        {
            try
            {
                Process[] ds = Process.GetProcessesByName(Path.GetFileNameWithoutExtension(TEN_EXE_GO));
                bool co = ds.Length > 0;
                foreach (Process p in ds) p.Dispose();
                return co;
            }
            catch { return false; }
        }
        /// <summary>Dòng yêu cầu giai đoạn 1 (internal để kiểm thử).</summary>
        internal static string TaoGoi(bool giuDuLieu, string thuMucCaiDat)
        {
            string nonce = Convert.ToHexString(RandomNumberGenerator.GetBytes(8));
            string thuMucB64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(thuMucCaiDat));
            return string.Join('|', TIEN_TO_GOI, 1, Environment.ProcessId,
                DateTimeOffset.UtcNow.ToUnixTimeSeconds(), nonce, giuDuLieu ? "KEEP" : "ALL", thuMucB64);
        }
        /// <summary>
        /// Khởi chạy trình gỡ cài đặt. Trả true khi đã bàn giao thành công: nơi gọi PHẢI thoát phần mềm ngay sau đó
        /// (trình gỡ cài đặt sẽ chờ phần mềm đóng, không ép tắt).
        /// </summary>
        public static bool KhoiChay(bool giuDuLieu, out string loi)
        {
            loi = string.Empty;
            try
            {
                string thuMuc = Path.GetFullPath(AppContext.BaseDirectory)
                    .TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
                string exe = Path.Combine(thuMuc, TEN_EXE_GO);
                if (!File.Exists(exe))
                {
                    loi = "Không tìm thấy tệp gỡ cài đặt (" + TEN_EXE_GO + ") trong thư mục phần mềm.";
                    return false;
                }
                FileVersionInfo vi = FileVersionInfo.GetVersionInfo(exe);
                if (vi.FileMajorPart < PHIEN_BAN_TOI_THIEU)
                {
                    loi = "Trình gỡ cài đặt (" + (vi.FileVersion ?? "?") + ") quá cũ, cần phiên bản 2.0 trở lên.\n" +
                          "Hãy cập nhật " + TEN_EXE_GO + " cùng lúc với phần mềm.";
                    return false;
                }
                using FileStream? giuTep = Module_KiemTraChuKy.KhoaVaKiemTraTepDiKem(exe, out loi);
                if (giuTep == null) return false;
                Module_LoiTatDesktop.TraVeTenGoc();   // trình gỡ cài đặt nhận ra lối tắt theo tên gốc
                var psi = new ProcessStartInfo
                {
                    FileName = exe,
                    WorkingDirectory = Path.GetTempPath(),   // không để tiến trình gỡ giữ thư mục cài đặt làm thư mục làm việc
                    UseShellExecute = false,                 // cần để chuyển hướng stdin
                    RedirectStandardInput = true,
                    CreateNoWindow = false                   // cửa sổ gỡ cài đặt hiện bình thường (không chạy ẩn)
                };
                using Process? p = Process.Start(psi);
                if (p == null)
                {
                    loi = "Không khởi chạy được trình gỡ cài đặt.";
                    return false;
                }
                p.StandardInput.WriteLine(TaoGoi(giuDuLieu, thuMuc));
                p.StandardInput.Flush();
                p.StandardInput.Close();
                return true;
            }
            catch (Exception ex)
            {
                loi = ex.Message;
                return false;
            }
        }
    }
}
