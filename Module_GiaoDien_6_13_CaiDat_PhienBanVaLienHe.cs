// TÓM TẮT MODULE Module_GiaoDien_6_13_CaiDat_PhienBanVaLienHe (tự sinh bằng công cụ quét Roslyn E:\25. TomTatModule, không sửa tay, chạy lại công cụ để cập nhật)
// Khai báo: Module_GiaoDien_6_13_CaiDat_PhienBanVaLienHe (static class)
// Được dùng ở 1 tệp: 1 form.
//    Các form gọi: Form6_13_CaiDat_PhienBanVaLienHe
//
// 1. Hàm ApDung được gọi ở 1 tệp:
//    - Form6_13_CaiDat_PhienBanVaLienHe, trong hàm: khởi tạo
// HẾT TÓM TẮT MODULE Module_GiaoDien_6_13_CaiDat_PhienBanVaLienHe
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing.Drawing2D;
using Krypton.Toolkit;
using Color = System.Drawing.Color;
using static PhanMemThiDua2026.Module_GiaoDienXanhLa;
namespace PhanMemThiDua2026
{
    // =====================================================================================
    //  GIAO DIỆN TÔNG XANH LÁ CHO Form6_13_CaiDat_PhienBanVaLienHe — CHỈ TRÌNH BÀY, KHÔNG CÓ LOGIC NGHIỆP VỤ
    //  Dải đầu trang, nút chuyển thẻ bo tròn, thẻ trắng, ô bo góc (mẫu chung: Module_GiaoDienXanhLa.cs).
    //  - Lớp static độc lập, không tạo .resx, KHÔNG sửa Designer.
    //  - Chuyển NGUYÊN control của Designer (tìm theo Name) sang thẻ mới => sự kiện, nạp dữ liệu, kiểm tra chữ ký số
    //    của Form6_13_CaiDat_PhienBanVaLienHe giữ nguyên. Ô nhập vẫn nằm trong tabPage1/tabPage2 nên InitFocusHighlight vẫn chạy.
    //  Dùng trong Form6_13_CaiDat_PhienBanVaLienHe: constructor, sau InitializeComponent():   Module_GiaoDien_6_13_CaiDat_PhienBanVaLienHe.ApDung(this);
    // =====================================================================================
    internal static class Module_GiaoDien_6_13_CaiDat_PhienBanVaLienHe
    {
        private const int RongForm = 760;
        private const int CaoThanhThe = 52;
        private const int CaoNoiDung = 438;
        private const int CaoChan = 60;

        /// <summary>Một ô trong thẻ: nhãn nằm trên, ô nhập nằm dưới.</summary>
        private readonly record struct O(string Nhan, string ONhap, int Hang, int Cot, bool CaHang = false, bool Cao = false);

        public static void ApDung(Form f)
        {
            try { Dung(f); }
            catch (Exception ex) { Debug.WriteLine($"[Module_GiaoDien_6_13_CaiDat_PhienBanVaLienHe] {ex}"); }   // lỗi trình bày không được làm form không mở
        }

        private static void Dung(Form f)
        {
            var tab = Tim<TabControl>(f, "tabControl1");
            var trangNhom = Tim<TabPage>(f, "tabPage2");
            var trangChuKy = Tim<TabPage>(f, "tabPage1");
            var nutDong = Tim<KryptonButton>(f, "kryptonButton1_Dong");
            if (tab == null || trangNhom == null || trangChuKy == null || nutDong == null) return;

            f.SuspendLayout();
            try
            {
                var noiDungNhom = DungTrang(trangNhom, "TableLayoutPanel3",
                    DungThe(f, "Phần mềm và người phát triển",
                        new O("Label2", "Text_nguoiviet", 0, 0), new O("Label3", "kryptonTextBox3", 0, 1),
                        new O("Label5", "kryptonTextBox4", 1, 0), new O("label4", "textBox_PhienBanPhanMem", 1, 1),
                        new O("label16", "kryptonTextBox5", 2, 0), new O("label8", "textBox_ThongTinNgayCapNhat", 2, 1),
                        new O("label17", "kryptonTextBox7_XemMaNguon", 3, 0, CaHang: true)),
                    DungThe(f, "Cám ơn sự giúp đỡ của",
                        new O("label7", "kryptonTextBox1", 0, 0), new O("label6", "kryptonTextBox2", 0, 1),
                        new O("label1", "kryptonTextBox6", 1, 0), new O("label18", "kryptonTextBox7", 1, 1)));

                var noiDungChuKy = DungTrang(trangChuKy, "tableLayoutPanel5",
                    DungThe(f, "Phần mềm",
                        new O("label9", "textBox_TenPhanMem", 0, 0), new O("label10", "textBox_PhienBan", 0, 1)),
                    DungThe(f, "Chứng thư và chữ ký số",
                        new O("label12", "textBox_ChuKySo", 0, 0), new O("label13", "textBox_ThoiGianKy", 0, 1),
                        new O("label15", "textBox_DauVanTayDienTu", 1, 0, CaHang: true),
                        new O("label11", "textBox_TrangThai", 2, 0, CaHang: true),
                        new O("label14", "textBox_KetLuan", 3, 0, CaHang: true, Cao: true)));

                // Form6_13_CaiDat_PhienBanVaLienHe đổi ForeColor theo kết quả kiểm tra; ô Krypton chỉ vẽ theo StateCommon nên chuyển màu sang đó
                foreach (var ten in new[] { "textBox_TrangThai", "textBox_KetLuan" })
                    if (Tim<KryptonTextBox>(noiDungChuKy, ten) is { } oMau)
                        oMau.ForeColorChanged += (_, _) => oMau.StateCommon.Content.Color1 = oMau.ForeColor;
                if (Tim<KryptonTextBox>(noiDungNhom, "kryptonTextBox7_XemMaNguon") is { } oNguon)
                    oNguon.StateCommon.Content.Color1 = Module_GiaoDienCapKhoa.XanhDam;

                var dauTrang = TaoDauTrang(f, "Thông tin và liên hệ", Module_PhienBan.TenPhanMem);
                KieuNutChinh(nutDong);
                var khung = DungKhung(dauTrang, tab, nutDong, trangNhom, trangChuKy);

                f.BackColor = Nen;
                f.ClientSize = new Size(Px(f, RongForm), Px(f, CaoDauTrang + CaoThanhThe + CaoNoiDung + CaoChan));
                f.Controls.Add(khung);
                f.CancelButton = nutDong;                // phím Esc = Đóng
            }
            finally
            {
                f.ResumeLayout(true);
            }
        }

        // Ẩn bố cục cũ (giữ trong cây control để vẫn được giải phóng cùng form) rồi đặt các thẻ mới vào trang
        private static TrangF7 DungTrang(TabPage trang, string tenBoCucCu, params TheXanh[] cacThe)
        {
            if (Tim<Control>(trang, tenBoCucCu) is { } cu) cu.Visible = false;
            trang.UseVisualStyleBackColor = false;
            trang.BackColor = Nen;
            trang.Padding = new Padding(0);
            trang.Margin = new Padding(0);
            var noiDung = new TrangF7 { Dock = DockStyle.Fill, BackColor = Nen };
            noiDung.Controls.AddRange(cacThe);
            trang.Controls.Add(noiDung);
            noiDung.BringToFront();
            return noiDung;
        }

        private static TheXanh DungThe(Form f, string tieuDe, params O[] cacO)
        {
            var the = new TheXanh(tieuDe);
            foreach (var o in cacO)
            {
                var nhan = Tim<Label>(f, o.Nhan);
                var oNhap = Tim<KryptonTextBox>(f, o.ONhap);
                if (nhan == null || oNhap == null) continue;
                KieuNhan(nhan);
                KieuONhap(oNhap, chiDoc: true, nhieuDong: o.Cao);   // chỉ để xem và sao chép
                oNhap.Text = oNhap.Text.Trim();
                the.Them(nhan, oNhap, o.Hang, o.Cot, o.CaHang, o.Cao);
            }
            return the;
        }

        // ===================== KHUNG TỔNG: đầu trang | nút chuyển thẻ | nội dung | chân trang =====================
        private static KhungXanh DungKhung(Control dauTrang, TabControl tab, Control nutDong, params TabPage[] cacTrang)
        {
            tab.Dock = DockStyle.None;
            tab.Appearance = TabAppearance.FlatButtons;
            tab.SizeMode = TabSizeMode.Fixed;
            tab.ItemSize = new Size(0, 1);
            tab.TabStop = false;
            var vungThe = new Panel();     // cắt bỏ phần viền xám + đầu thẻ gốc của TabControl

            var nutThe = cacTrang.Select((trang, i) =>
            {
                var nut = new NutTheF7(trang.Text, trang) { TabIndex = i };
                nut.Click += (_, _) => tab.SelectedTab = trang;
                return nut;
            }).ToArray();
            void DanhDau() { foreach (var n in nutThe) n.Chon(tab.SelectedTab == n.Trang); }
            tab.SelectedIndexChanged += (_, _) => DanhDau();

            var khung = new KhungXanh(k =>
            {
                int cao = Px(k, CaoDauTrang);
                dauTrang.SetBounds(0, 0, k.Width, cao);

                int rongNut = Px(k, 220), khe = Px(k, 10), x = Px(k, 20);
                foreach (var n in nutThe)
                {
                    n.SetBounds(x, cao + Px(k, 12), rongNut, Px(k, 36));
                    x += rongNut + khe;
                }

                int tren = cao + Px(k, CaoThanhThe);
                vungThe.SetBounds(0, tren, k.Width, Math.Max(0, k.Height - tren - Px(k, CaoChan)));
                // Đặt TabControl rộng hơn khung chứa đúng bằng phần viền của nó
                Rectangle trong = tab.DisplayRectangle;
                tab.SetBounds(-trong.X, -trong.Y,
                    vungThe.Width + (tab.Width - trong.Width), vungThe.Height + (tab.Height - trong.Height));

                int rongDong = Px(k, 160), caoDong = Px(k, 38);
                nutDong.SetBounds((k.Width - rongDong) / 2, k.Height - Px(k, CaoChan) + (Px(k, CaoChan) - caoDong) / 2,
                    rongDong, caoDong);
            });
            khung.Controls.Add(dauTrang);
            khung.Controls.AddRange(nutThe);
            Chuyen(vungThe, tab);
            khung.Controls.Add(vungThe);
            Chuyen(khung, nutDong);
            DanhDau();
            return khung;
        }

        // ===================== NÚT CHUYỂN THẺ =====================
        [DesignerCategory("Code")]
        private sealed class NutTheF7 : Button
        {
            private bool _dangChon, _reChuot;
            public TabPage Trang { get; }

            public NutTheF7(string chu, TabPage trang)
            {
                Text = chu;
                Trang = trang;
                Font = FontNut;
                Cursor = Cursors.Hand;
                SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                         | ControlStyles.ResizeRedraw, true);
            }

            public void Chon(bool dangChon)
            {
                _dangChon = dangChon;
                Invalidate();
            }

            protected override void OnMouseEnter(EventArgs e) { _reChuot = true; Invalidate(); base.OnMouseEnter(e); }
            protected override void OnMouseLeave(EventArgs e) { _reChuot = false; Invalidate(); base.OnMouseLeave(e); }

            protected override void OnPaint(PaintEventArgs e)
            {
                var g = e.Graphics;
                g.Clear(Parent?.BackColor ?? Nen);
                g.SmoothingMode = SmoothingMode.AntiAlias;
                Color nen = _dangChon ? Module_GiaoDienCapKhoa.Xanh : _reChuot ? XanhRe : Color.White;
                Color vien = _dangChon ? nen : Vien;
                using (var duong = Module_GiaoDienCapKhoa.BoGoc(new RectangleF(1, 1, Width - 3, Height - 3), Px(this, 11)))
                using (var to = new SolidBrush(nen))
                using (var but = new Pen(vien, 1.2f * DeviceDpi / 96f))
                {
                    g.FillPath(to, duong);
                    g.DrawPath(but, duong);
                }
                if (Focused && ShowFocusCues)
                    ControlPaint.DrawFocusRectangle(g, Rectangle.Inflate(ClientRectangle, -Px(this, 8), -Px(this, 6)));
                TextRenderer.DrawText(g, Text, Font, ClientRectangle,
                    _dangChon ? Color.White : Module_GiaoDienCapKhoa.XanhDam,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine
                    | TextFormatFlags.NoPrefix);
            }
        }

        // ===================== TRANG: xếp các thẻ từ trên xuống =====================
        [DesignerCategory("Code")]
        private sealed class TrangF7 : Panel
        {
            protected override void OnLayout(LayoutEventArgs e)
            {
                base.OnLayout(e);
                int le = Px(this, 20), y = Px(this, 6);
                foreach (var the in Controls.OfType<TheXanh>())
                {
                    int cao = Px(this, the.CaoChuan);
                    the.SetBounds(le, y, Width - 2 * le, cao);
                    y += cao + Px(this, 10);
                }
            }
        }
    }
}
