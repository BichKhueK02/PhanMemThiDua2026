using System.Diagnostics;
using Krypton.Toolkit;
using Color = System.Drawing.Color;
using static PhanMemThiDua2026.Module_GiaoDienXanhLa;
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
            try { Dung(f); }
            catch (Exception ex) { Debug.WriteLine($"[Module_GiaoDien_6_14_CaiDat_GoCaiDat] {ex}"); }   // lỗi trình bày không được làm form không mở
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
