// TÓM TẮT MODULE Module_GiaoDien_1_7_HeThong_ThongTinNguoiDung (tự sinh bằng công cụ quét Roslyn E:\25. TomTatModule, không sửa tay, chạy lại công cụ để cập nhật)
// Khai báo: Module_GiaoDien_1_7_HeThong_ThongTinNguoiDung (static class)
// Được dùng ở 1 tệp: 1 form.
//    Các form gọi: Form1_7_HeThong_ThongTinNguoiDung
//
// 1. Hàm ApDung được gọi ở 1 tệp:
//    - Form1_7_HeThong_ThongTinNguoiDung, trong hàm: khởi tạo
// HẾT TÓM TẮT MODULE Module_GiaoDien_1_7_HeThong_ThongTinNguoiDung
using System.Diagnostics;
using Krypton.Toolkit;
using Color = System.Drawing.Color;
using static PhanMemThiDua2026.Module_GiaoDienXanhLa;
namespace PhanMemThiDua2026
{
    // =====================================================================================
    //  GIAO DIỆN TÔNG XANH LÁ CHO Form1_7_HeThong_ThongTinNguoiDung — CHỈ TRÌNH BÀY, KHÔNG CÓ LOGIC NGHIỆP VỤ
    //  (mẫu chung: Module_GiaoDienXanhLa.cs). Bố cục: dải đầu trang | [Ảnh đại diện] [Phiên đăng nhập] | nút Đóng.
    //  Không sửa Designer; chuyển nguyên control sang thẻ mới nên nạp thông tin, nạp ảnh, ẩn khi đóng giữ nguyên.
    //  Dùng trong Form1_7_HeThong_ThongTinNguoiDung: constructor, sau InitializeComponent():   Module_GiaoDien_1_7_HeThong_ThongTinNguoiDung.ApDung(this);
    // =====================================================================================
    internal static class Module_GiaoDien_1_7_HeThong_ThongTinNguoiDung
    {
        private const int RongForm = 760;
        private const int CaoThe = TheXanh.CaoTieuDe + TheXanh.LeDuoi + 4 * TheXanh.CaoHang;
        private const int CaoChan = 64;

        public static void ApDung(Form f)
        {
            // Tạm dừng dàn trang cả cây control: chỉ dàn 1 lượt khi xong (đo 16/12: tránh dàn lại sau từng lần gán lề/phông/cột)
            Module_TamDungBoCuc.ChayKhongDanTrang(f, () =>
            {
                try { Dung(f); }
                catch (Exception ex) { Debug.WriteLine($"[Module_GiaoDien_1_7_HeThong_ThongTinNguoiDung] {ex}"); }   // lỗi trình bày không được làm form không mở
            });
        }

        private static void Dung(Form f)
        {
            var boCucCu = Tim<Panel>(f, "cardPanel");
            var anh = Tim<PictureBox>(f, "pictureBox2_AnhDaiDienAdmin");
            var nutDong = Tim<KryptonButton>(f, "kryptonButton1_DongFrom");
            if (boCucCu == null || anh == null || nutDong == null) return;

            f.SuspendLayout();
            try
            {
                f.AutoScaleMode = AutoScaleMode.None;   // kích thước bên dưới đã tính theo DPI, không co giãn thêm lần nữa

                // ---------- Thẻ phiên đăng nhập ----------
                var thePhien = new TheXanh("Phiên đăng nhập") { TabIndex = 1 };
                ThemO(f, thePhien, "label9", "textBox_TenTaiKhoan", 0, cot: 0);
                ThemO(f, thePhien, "label12", "textBox_TenMayTinh", 0, cot: 1);
                ThemO(f, thePhien, "label13", "textBox_TenUserWindows", 1);
                ThemO(f, thePhien, "label10", "textBox_ThoiGianDangNhap", 2);
                ThemO(f, thePhien, "label15", "textbox_SeriaMay", 3);

                // ---------- Thẻ ảnh đại diện ----------
                var theAnh = new TheXanh("Ảnh đại diện") { TabIndex = 2 };
                anh.BackColor = Color.White;
                theAnh.ThemTuDo(anh, t => new Rectangle((t.Width - t.Px(140)) / 2, t.Px(74), t.Px(140), t.Px(140)));

                KieuNutChinh(nutDong);
                var dauTrang = TaoDauTrang(f, "Thông tin người sử dụng", "Chi tiết phiên đăng nhập hiện tại");
                var khung = new KhungXanh(k =>
                {
                    int le = Px(k, 20), khe = Px(k, 12), tren = Px(k, CaoDauTrang + 12), cao = Px(k, CaoThe);
                    dauTrang.SetBounds(0, 0, k.Width, Px(k, CaoDauTrang));
                    int rongAnh = Px(k, 200);
                    theAnh.SetBounds(le, tren, rongAnh, cao);
                    thePhien.SetBounds(le + rongAnh + khe, tren, k.Width - 2 * le - rongAnh - khe, cao);

                    int rongDong = Px(k, 160), caoDong = Px(k, 40);
                    nutDong.SetBounds((k.Width - rongDong) / 2, k.Height - Px(k, CaoChan) + (Px(k, CaoChan) - caoDong) / 2,
                        rongDong, caoDong);
                });
                khung.Controls.Add(dauTrang);
                khung.Controls.Add(theAnh);
                khung.Controls.Add(thePhien);
                Chuyen(khung, nutDong);
                nutDong.TabIndex = 0;

                boCucCu.Visible = false;         // bố cục cũ: ẩn, vẫn giải phóng cùng form
                f.BackColor = Nen;
                f.ClientSize = new Size(Px(f, RongForm), Px(f, CaoDauTrang + 12 + CaoThe + CaoChan));
                f.Controls.Add(khung);
                khung.BringToFront();
            }
            finally
            {
                f.ResumeLayout(true);
            }
        }

        private static void ThemO(Form f, TheXanh the, string tenNhan, string tenO, int hang, int? cot = null)
        {
            var nhan = Tim<Label>(f, tenNhan);
            var o = Tim<KryptonTextBox>(f, tenO);
            if (nhan == null || o == null) return;
            KieuNhan(nhan);
            KieuONhap(o, chiDoc: true);   // chỉ để xem và sao chép
            VienKhiChon(o);
            the.Them(nhan, o, hang, cot ?? 0, caHang: cot == null);
        }
    }
}
