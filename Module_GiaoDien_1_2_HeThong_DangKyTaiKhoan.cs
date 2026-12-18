// TÓM TẮT MODULE Module_GiaoDien_1_2_HeThong_DangKyTaiKhoan (tự sinh bằng công cụ quét Roslyn E:\25. TomTatModule, không sửa tay, chạy lại công cụ để cập nhật)
// Khai báo: Module_GiaoDien_1_2_HeThong_DangKyTaiKhoan (static class)
// Được dùng ở 1 tệp: 1 form.
//    Các form gọi: Form1_2_HeThong_DangKyTaiKhoan
//
// 1. Hàm ApDung được gọi ở 1 tệp:
//    - Form1_2_HeThong_DangKyTaiKhoan, trong hàm: khởi tạo
// HẾT TÓM TẮT MODULE Module_GiaoDien_1_2_HeThong_DangKyTaiKhoan
using System.Diagnostics;
using Krypton.Toolkit;
using Color = System.Drawing.Color;
using Font = System.Drawing.Font;
using static PhanMemThiDua2026.Module_GiaoDienXanhLa;
namespace PhanMemThiDua2026
{
    // =====================================================================================
    //  GIAO DIỆN TÔNG XANH LÁ CHO Form1_2_HeThong_DangKyTaiKhoan — CHỈ TRÌNH BÀY, KHÔNG CÓ LOGIC NGHIỆP VỤ
    //  (mẫu chung: Module_GiaoDienXanhLa.cs). Bố cục: [Ảnh đại diện] [Tài khoản] [Câu hỏi bảo mật] + chân trang.
    //  Không sửa Designer; chuyển nguyên control sang thẻ mới nên kiểm tra, lưu tài khoản, cấp Token giữ nguyên.
    //  Hai ô câu hỏi dùng ô chọn bo tròn OComboWebF12 (ComboBox gốc vẫn là nơi giữ dữ liệu).
    //  Dùng trong Form1_2_HeThong_DangKyTaiKhoan: constructor, sau InitializeComponent():
    //      Module_GiaoDien_1_2_HeThong_DangKyTaiKhoan.ApDung(this, hiện hướng dẫn, hiện giải thích Token);
    // =====================================================================================
    internal static class Module_GiaoDien_1_2_HeThong_DangKyTaiKhoan
    {
        private const int RongForm = 980;
        private const int CaoThe = 286;
        private const int CaoChan = 64;
        private static readonly Font FontCauHoi = new(Module_HeThong.TenFontHeThong, 10.5F);

        public static void ApDung(Form f, Action hienHuongDan, Action hienThongTinToken)
        {
            try { Dung(f, hienHuongDan, hienThongTinToken); }
            catch (Exception ex) { Debug.WriteLine($"[Module_GiaoDien_1_2_HeThong_DangKyTaiKhoan] {ex}"); }   // lỗi trình bày không được làm form không mở
        }

        private static void Dung(Form f, Action hienHuongDan, Action hienThongTinToken)
        {
            var boCucCu = Tim<TableLayoutPanel>(f, "tableLayoutPanel12");
            var anh = Tim<PictureBox>(f, "pictureBox2_AnhDaiDienAdmin");
            var nutAnh = Tim<KryptonButton>(f, "kryptonButton1_ThemAnhDaiDien");
            var chonHien = Tim<CheckBox>(f, "Check_HienMatKhau");
            var nutLuu = Tim<KryptonButton>(f, "btn_Luu");
            var nutThoat = Tim<KryptonButton>(f, "btn_Thoat");
            if (boCucCu == null || anh == null || nutAnh == null || chonHien == null || nutLuu == null || nutThoat == null)
                return;

            f.SuspendLayout();
            try
            {
                // ---------- Thẻ tài khoản ----------
                var theTaiKhoan = new TheXanh("Tài khoản") { TabIndex = 0 };
                var nutToken = new NutBoGoc("?", false);
                nutToken.Click += (_, _) => hienThongTinToken();
                ThemO(f, theTaiKhoan, "Label4", "text_TaiKhoanMoi", 0);
                ThemO(f, theTaiKhoan, "Label3", "text_MatKhauMoi", 1);
                ThemO(f, theTaiKhoan, "Label5", "text_NhapLaiMatKhau", 2);
                ThemO(f, theTaiKhoan, "Label9", "text_Token", 3, nutToken);
                chonHien.Font = FontO;
                chonHien.BackColor = Color.White;
                theTaiKhoan.ThemTuDo(chonHien, t => new Rectangle(t.Px(TheXanh.LeNgang), t.Px(CaoThe - 34),
                    chonHien.PreferredSize.Width, t.Px(24)));

                // ---------- Thẻ câu hỏi bảo mật ----------
                var theCauHoi = new TheXanh("Câu hỏi bảo mật") { TabIndex = 1 };
                ThemCauHoi(f, theCauHoi, "Label7", "ComboBox1_CauHoi1", 0);
                ThemO(f, theCauHoi, "label10", "TextBox1_CauTraLoi1", 1);
                ThemCauHoi(f, theCauHoi, "Label8", "ComboBox2_CauHoi2", 2);
                ThemO(f, theCauHoi, "label11", "TextBox2_CauTraLoi2", 3);

                // ---------- Thẻ ảnh đại diện (giữ nguyên ảnh đang hiện: form lưu ảnh này làm ảnh mặc định) ----------
                var theAnh = new TheXanh("Ảnh đại diện") { TabIndex = 3 };
                anh.BackColor = Color.White;
                theAnh.ThemTuDo(anh, t => new Rectangle((t.Width - t.Px(140)) / 2, t.Px(56), t.Px(140), t.Px(140)));
                KieuNutPhu(nutAnh);
                theAnh.ThemTuDo(nutAnh, t => new Rectangle((t.Width - t.Px(150)) / 2, t.Px(220), t.Px(150), t.Px(38)));

                // ---------- Chân trang ----------
                var nutHuongDan = new NutBoGoc("Hướng dẫn", false) { TabIndex = 6 };
                nutHuongDan.Click += (_, _) => hienHuongDan();
                KieuNutChinh(nutLuu);
                KieuNutPhu(nutThoat);

                var dauTrang = TaoDauTrang(f, "Tạo tài khoản", "Nhập thông tin tài khoản mới của bạn");
                var khung = new KhungXanh(k =>
                {
                    int le = Px(k, 20), khe = Px(k, 12), tren = Px(k, CaoDauTrang + 12), cao = Px(k, CaoThe);
                    dauTrang.SetBounds(0, 0, k.Width, Px(k, CaoDauTrang));
                    int rongAnh = Px(k, 200);
                    int rongThe = (k.Width - 2 * le - 2 * khe - rongAnh) / 2;
                    theAnh.SetBounds(le, tren, rongAnh, cao);
                    theTaiKhoan.SetBounds(le + rongAnh + khe, tren, rongThe, cao);
                    theCauHoi.SetBounds(k.Width - le - rongThe, tren, rongThe, cao);

                    int caoNut = Px(k, 40), y = k.Height - Px(k, CaoChan) + (Px(k, CaoChan) - caoNut) / 2;
                    nutHuongDan.SetBounds(le, y, Px(k, 140), caoNut);
                    nutLuu.SetBounds(k.Width - le - Px(k, 160), y, Px(k, 160), caoNut);
                    nutThoat.SetBounds(nutLuu.Left - Px(k, 10) - Px(k, 120), y, Px(k, 120), caoNut);
                });
                khung.Controls.Add(dauTrang);
                khung.Controls.Add(theAnh);
                khung.Controls.Add(theTaiKhoan);
                khung.Controls.Add(theCauHoi);
                Chuyen(khung, nutLuu);
                Chuyen(khung, nutThoat);
                khung.Controls.Add(nutHuongDan);
                nutLuu.TabIndex = 4;
                nutThoat.TabIndex = 5;

                boCucCu.Visible = false;         // bố cục cũ: ẩn, vẫn giải phóng cùng form
                f.BackColor = Nen;
                f.ClientSize = new Size(Px(f, RongForm), Px(f, CaoDauTrang + 12 + CaoThe + CaoChan));
                f.Controls.Add(khung);
                khung.BringToFront();

                // Gắn ô chọn bo tròn SAU khi ComboBox đã nằm trong thẻ mới
                foreach (var ten in new[] { "ComboBox1_CauHoi1", "ComboBox2_CauHoi2" })
                    if (Tim<ComboBox>(khung, ten) is { } combo)
                        OComboWebF12.Gan(combo, Module_GiaoDienCapKhoa.Xanh, XanhRe, Module_GiaoDienCapKhoa.XanhSam);
            }
            finally
            {
                f.ResumeLayout(true);
            }
        }

        private static void ThemO(Form f, TheXanh the, string tenNhan, string tenO, int hang, Control? nutPhu = null)
        {
            var nhan = Tim<Label>(f, tenNhan);
            var o = Tim<KryptonTextBox>(f, tenO);
            if (nhan == null || o == null) return;
            KieuNhan(nhan);
            KieuONhap(o);
            VienKhiChon(o);
            the.Them(nhan, o, hang, caHang: true, nutPhu: nutPhu);
        }

        private static void ThemCauHoi(Form f, TheXanh the, string tenNhan, string tenCombo, int hang)
        {
            var nhan = Tim<Label>(f, tenNhan);
            var combo = Tim<ComboBox>(f, tenCombo);
            if (nhan == null || combo == null) return;
            KieuNhan(nhan);
            combo.Font = FontCauHoi;
            the.Them(nhan, combo, hang, caHang: true);
        }
    }
}
