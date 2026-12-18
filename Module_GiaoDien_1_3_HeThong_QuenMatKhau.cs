// TÓM TẮT MODULE Module_GiaoDien_1_3_HeThong_QuenMatKhau (tự sinh bằng công cụ quét Roslyn E:\25. TomTatModule, không sửa tay, chạy lại công cụ để cập nhật)
// Khai báo: Module_GiaoDien_1_3_HeThong_QuenMatKhau (static class)
// Được dùng ở 1 tệp: 1 form.
//    Các form gọi: Form1_3_HeThong_QuenMatKhau
//
// 1. Hàm ApDung được gọi ở 1 tệp:
//    - Form1_3_HeThong_QuenMatKhau, trong hàm: khởi tạo
// HẾT TÓM TẮT MODULE Module_GiaoDien_1_3_HeThong_QuenMatKhau
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing.Drawing2D;
using Krypton.Toolkit;
using Color = System.Drawing.Color;
using Font = System.Drawing.Font;
using static PhanMemThiDua2026.Module_GiaoDienXanhLa;
namespace PhanMemThiDua2026
{
    // =====================================================================================
    //  GIAO DIỆN TÔNG XANH LÁ CHO Form1_3_HeThong_QuenMatKhau — CHỈ TRÌNH BÀY, KHÔNG CÓ LOGIC NGHIỆP VỤ
    //  (mẫu chung: Module_GiaoDienXanhLa.cs). Bố cục: dải đầu trang | [Ảnh đại diện] [Câu hỏi bảo mật]
    //  | [Thông tin khôi phục] | chân trang.
    //  Không sửa Designer; chuyển nguyên control sang thẻ mới nên xác minh, đếm lần sai, nạp ảnh giữ nguyên.
    //  Hai ô câu hỏi dùng ô chọn bo tròn OComboWebF12 (ComboBox gốc vẫn là nơi giữ dữ liệu).
    //  Dùng trong Form1_3_HeThong_QuenMatKhau: constructor, sau InitializeComponent():
    //      Module_GiaoDien_1_3_HeThong_QuenMatKhau.ApDung(this, hiện hướng dẫn);
    // =====================================================================================
    internal static class Module_GiaoDien_1_3_HeThong_QuenMatKhau
    {
        private const int RongForm = 760;
        private const int CaoTheCauHoi = TheXanh.CaoTieuDe + TheXanh.LeDuoi + 4 * TheXanh.CaoHang;
        private const int CaoTheKetQua = TheXanh.CaoTieuDe + TheXanh.LeDuoi + TheXanh.CaoHang;
        private const int CaoO = 28;
        private const int CaoChan = 64;
        private static readonly Font FontCauHoi = new(Module_HeThong.TenFontHeThong, 10.5F);

        public static void ApDung(Form f, Action hienHuongDan)
        {
            try { Dung(f, hienHuongDan); }
            catch (Exception ex) { Debug.WriteLine($"[Module_GiaoDien_1_3_HeThong_QuenMatKhau] {ex}"); }   // lỗi trình bày không được làm form không mở
        }

        private static void Dung(Form f, Action hienHuongDan)
        {
            var boCucCu = Tim<Panel>(f, "pnlRoot");
            var thanhCu = Tim<StatusStrip>(f, "statusStrip1");
            var anh = Tim<PictureBox>(f, "PictureBox2");
            var nutKiemTra = Tim<KryptonButton>(f, "Btn_KiemTra");
            var nutThoat = Tim<KryptonButton>(f, "Btn_Thoat");
            if (boCucCu == null || thanhCu == null || anh == null || nutKiemTra == null || nutThoat == null) return;

            f.SuspendLayout();
            try
            {
                // ---------- Thẻ câu hỏi bảo mật ----------
                var theCauHoi = new TheXanh("Câu hỏi bảo mật") { TabIndex = 0 };
                ThemCauHoi(f, theCauHoi, "lblCauHoi1", "ComboBox1_CauHoi1", 0);
                ThemO(f, theCauHoi, new Label { Text = "Câu trả lời 1" }, "TextBox1_TraLoi1", 1);
                ThemCauHoi(f, theCauHoi, "lblCauHoi2", "ComboBox2_CauHoi2", 2);
                ThemO(f, theCauHoi, new Label { Text = "Câu trả lời 2" }, "TextBox2_TraLoi2", 3);

                // ---------- Thẻ ảnh đại diện (bấm ảnh để xem hướng dẫn liên hệ) ----------
                var theAnh = new TheXanh("Ảnh đại diện") { TabIndex = 1 };
                anh.BackColor = Color.White;
                theAnh.ThemTuDo(anh, t => new Rectangle((t.Width - t.Px(140)) / 2, t.Px(52), t.Px(140), t.Px(140)));
                var goiY = new Label
                {
                    Text = "Cần hỗ trợ?\nNhấn vào ảnh để\nxem hướng dẫn.",
                    AutoSize = false,
                    Font = FontNhan,
                    ForeColor = Module_GiaoDienCapKhoa.ChuPhu,
                    BackColor = Color.White,
                    TextAlign = ContentAlignment.MiddleCenter,
                };
                theAnh.ThemTuDo(goiY, t => new Rectangle(t.Px(8), t.Px(196), t.Width - t.Px(16), t.Px(52)));

                // ---------- Thẻ kết quả ----------
                var theKetQua = new TheXanh("Thông tin khôi phục") { TabIndex = 2 };
                ThemO(f, theKetQua, Tim<Label>(f, "lblTaiKhoan"), "Text_TenTaiKhoan", 0, cot: 0, chiDoc: true);
                ThemO(f, theKetQua, Tim<Label>(f, "lblMatKhau"), "Text_MatKhauLayLai", 0, cot: 1, chiDoc: true);

                // ---------- Chân trang ----------
                var nutHuongDan = new NutBoGoc("Hướng dẫn tôi", false) { TabIndex = 5 };
                nutHuongDan.Click += (_, _) => hienHuongDan();
                foreach (var nut in new[] { nutKiemTra, nutThoat }) nut.MinimumSize = Size.Empty;
                KieuNutChinh(nutKiemTra);
                KieuNutPhu(nutThoat);

                var dauTrang = TaoDauTrang(f, "Quên mật khẩu",
                    $"{Module_PhienBan.TenPhanMem} • Phiên bản {Module_PhienBan.SoftwareVersion}");
                var khung = new KhungXanh(k =>
                {
                    int le = Px(k, 20), khe = Px(k, 12), tren = Px(k, CaoDauTrang + 12), cao = Px(k, CaoTheCauHoi);
                    dauTrang.SetBounds(0, 0, k.Width, Px(k, CaoDauTrang));
                    int rongAnh = Px(k, 200);
                    theAnh.SetBounds(le, tren, rongAnh, cao);
                    theCauHoi.SetBounds(le + rongAnh + khe, tren, k.Width - 2 * le - rongAnh - khe, cao);
                    theKetQua.SetBounds(le, tren + cao + Px(k, 10), k.Width - 2 * le, Px(k, CaoTheKetQua));

                    int caoNut = Px(k, 40), y = k.Height - Px(k, CaoChan) + (Px(k, CaoChan) - caoNut) / 2;
                    nutHuongDan.SetBounds(le, y, Px(k, 150), caoNut);
                    nutKiemTra.SetBounds(k.Width - le - Px(k, 160), y, Px(k, 160), caoNut);
                    nutThoat.SetBounds(nutKiemTra.Left - Px(k, 10) - Px(k, 120), y, Px(k, 120), caoNut);
                });
                khung.Controls.Add(dauTrang);
                khung.Controls.Add(theAnh);
                khung.Controls.Add(theCauHoi);
                khung.Controls.Add(theKetQua);
                Chuyen(khung, nutKiemTra);
                Chuyen(khung, nutThoat);
                khung.Controls.Add(nutHuongDan);
                nutKiemTra.TabIndex = 3;
                nutThoat.TabIndex = 4;

                boCucCu.Visible = false;         // bố cục cũ: ẩn, vẫn giải phóng cùng form
                thanhCu.Visible = false;
                f.FormBorderStyle = FormBorderStyle.FixedSingle;   // có thanh tiêu đề như Form6_13_CaiDat_PhienBanVaLienHe
                if (Module_GiaoDienCapKhoa.BieuTuongExe(32) is { } bieuTuong) f.Icon = bieuTuong;
                f.BackColor = Nen;
                f.ClientSize = new Size(Px(f, RongForm),
                    Px(f, CaoDauTrang + 12 + CaoTheCauHoi + 10 + CaoTheKetQua + CaoChan));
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

        private static void ThemO(Form f, TheXanh the, Label? nhan, string tenO, int hang, int? cot = null, bool chiDoc = false)
        {
            var o = Tim<TextBox>(f, tenO);
            if (nhan == null || o == null) return;
            KieuNhan(nhan);
            var khungO = new OBoXanhF5(o, chiDoc ? Module_GiaoDienCapKhoa.XanhNhat : Color.White) { Height = Px(f, CaoO) };
            the.Them(nhan, khungO, hang, cot ?? 0, caHang: cot == null);
        }

        private static void ThemCauHoi(Form f, TheXanh the, string tenNhan, string tenCombo, int hang)
        {
            var nhan = Tim<Label>(f, tenNhan);
            var combo = Tim<ComboBox>(f, tenCombo);
            if (nhan == null || combo == null) return;
            KieuNhan(nhan);
            combo.Font = FontCauHoi;
            combo.BackColor = Color.White;
            the.Them(nhan, combo, hang, caHang: true);
        }

        // ===================== KHUNG BO GÓC QUANH TextBox: viền xanh khi đang chọn (ô chỉ đọc giữ viền nhạt) =====================
        [DesignerCategory("Code")]
        private sealed class OBoXanhF5 : Panel
        {
            private readonly TextBox _o;
            private readonly Color _nen;

            public OBoXanhF5(TextBox o, Color nen)
            {
                _o = o;
                _nen = nen;
                BackColor = Color.White;
                Cursor = Cursors.IBeam;
                DoubleBuffered = true;
                ResizeRedraw = true;
                Chuyen(this, o);
                o.BorderStyle = BorderStyle.None;
                o.Font = FontO;
                o.ForeColor = Module_GiaoDienCapKhoa.Chu;
                o.BackColor = nen;               // đặt rõ màu để ô chỉ đọc không bị Windows tô xám
                o.Enter += (_, _) => Invalidate();
                o.Leave += (_, _) => Invalidate();
            }

            protected override void OnLayout(LayoutEventArgs e)
            {
                base.OnLayout(e);
                int le = Module_GiaoDienXanhLa.Px(this, 9);
                _o.SetBounds(le, Math.Max(0, (Height - _o.Height) / 2), Math.Max(1, Width - 2 * le), _o.Height);
            }

            protected override void OnMouseDown(MouseEventArgs e)
            {
                base.OnMouseDown(e);
                _o.Focus();
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                if (Width < 16 || Height < 12) return;
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                Color vien = _o.Focused && !_o.ReadOnly ? Module_GiaoDienCapKhoa.Xanh : Vien;
                using var duong = Module_GiaoDienCapKhoa.BoGoc(new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f),
                    Module_GiaoDienXanhLa.Px(this, 6));
                using var to = new SolidBrush(_nen);
                using var but = new Pen(vien);
                g.FillPath(to, duong);
                g.DrawPath(but, duong);
            }
        }
    }
}
