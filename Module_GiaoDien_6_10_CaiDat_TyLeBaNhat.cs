// TÓM TẮT MODULE Module_GiaoDien_6_10_CaiDat_TyLeBaNhat (tự sinh bằng công cụ quét Roslyn E:\25. TomTatModule, không sửa tay, chạy lại công cụ để cập nhật)
// Khai báo: Module_GiaoDien_6_10_CaiDat_TyLeBaNhat (static class)
// Được dùng ở 1 tệp: 1 form.
//    Các form gọi: Form6_10_CaiDat_TyLeBaNhat
//
// 1. Hàm ApDung được gọi ở 1 tệp:
//    - Form6_10_CaiDat_TyLeBaNhat, trong hàm: khởi tạo
// HẾT TÓM TẮT MODULE Module_GiaoDien_6_10_CaiDat_TyLeBaNhat
using System.Diagnostics;
using Color = System.Drawing.Color;
using Font = System.Drawing.Font;
namespace PhanMemThiDua2026
{
    // =====================================================================================
    //  GIAO DIỆN "KIỂU TRANG WEB" CHO Form6_10_CaiDat_TyLeBaNhat (Cài đặt tỷ lệ % biểu dương thi đua Ba nhất) — CHỈ TRÌNH BÀY, KHÔNG CÓ LOGIC NGHIỆP VỤ
    //  Cùng ngôn ngữ thiết kế với Form1_6_HeThong_TrangChu / Form1_9_HeThong_NhatKy: nền trang xám nhạt, thẻ trắng bo góc có tiêu đề,
    //  ô nhập bo góc viền tím khi đang gõ, nút theme tím.
    //
    //  - Lớp static độc lập, không tạo .resx, KHÔNG cần sửa .csproj, KHÔNG sửa Designer.
    //  - Dùng lại TheBoGocF4 (thẻ bo góc) của Module_GiaoDien_1_6_HeThong_TrangChu.cs, chỉ dùng các thuộc tính
    //    Name / Dock / Margin / TieuDe / Padding giống hệt Module_GiaoDien_1_9_HeThong_NhatKy.
    //  - Tìm control theo Name (không phụ thuộc private) => không đổi tên/kiểu/sự kiện của control nào.
    //  - Mọi bước bọc try/catch: lỗi trình bày không bao giờ làm form không mở được.
    //
    //  Dùng trong Form6_10_CaiDat_TyLeBaNhat:
    //     constructor, ngay SAU InitializeComponent():   Module_GiaoDien_6_10_CaiDat_TyLeBaNhat.ApDung(this);
    // =====================================================================================
    internal static class Module_GiaoDien_6_10_CaiDat_TyLeBaNhat
    {
        // ---------- Bảng màu / font: lấy đúng giá trị của Form1_6_HeThong_TrangChu / Form1_9_HeThong_NhatKy ----------
        private static readonly Color MauNen = Color.FromArgb(244, 246, 250);
        private static readonly Color MauChuNhan = Color.FromArgb(71, 85, 105);
        private static readonly Color MauChuDam = Color.FromArgb(30, 41, 59);
        private static readonly Color MauVienO = Color.FromArgb(203, 213, 225);
        private static readonly Color MauVienChon = Color.FromArgb(139, 92, 246);
        private static readonly Font FontNhan = new Font(Module_HeThong.TenFontHeThong, 9.5F, FontStyle.Regular, GraphicsUnit.Point);
        private static readonly Font FontO = new Font(Module_HeThong.TenFontHeThongDam, 10F, FontStyle.Regular, GraphicsUnit.Point);
        private static readonly Font FontNut = new Font(Module_HeThong.TenFontHeThongDam, 9F, FontStyle.Regular, GraphicsUnit.Point);
        // (Nền, Hover, Nhấn, Viền, Chữ) — theme tím của Form1_6_HeThong_TrangChu: nút chính (tím đậm một nấc)
        private static readonly (Color Nen, Color Hover, Color Down, Color Vien, Color Chu) NutTimDam =
            (Color.FromArgb(221, 214, 254), Color.FromArgb(196, 181, 253), Color.FromArgb(167, 139, 250), Color.FromArgb(167, 139, 250), Color.FromArgb(91, 33, 182));
        // ===================== ĐIỂM VÀO =====================
        public static void ApDung(Form f)
        {
            // Tạm dừng dàn trang cả cây control: chỉ dàn 1 lượt khi xong (đo 16/12: tránh dàn lại sau từng lần gán lề/phông/cột)
            Module_TamDungBoCuc.ChayKhongDanTrang(f, () =>
            {
                f.SuspendLayout();
                try
                {
                    f.BackColor = MauNen;
                    An(() => DinhBoCuc(f), "BoCuc");
                    An(() => BocCacThe(f), "CacThe");
                    An(() => DinhHangNhap(f), "HangNhap");
                    An(() => DinhNutLuu(f), "NutLuu");
                    An(() => ThemTheBieuDo(f), "BieuDo");
                }
                finally
                {
                    f.ResumeLayout(true);
                }
            });
        }
        private static void An(Action viec, string ten)
        {
            try { viec(); }
            catch (Exception ex) { Debug.WriteLine($"[Module_GiaoDien_6_10_CaiDat_TyLeBaNhat.{ten}] {ex.Message}"); }
        }
        private static T? Tim<T>(Control goc, string ten) where T : Control
            => goc.Controls.Find(ten, true).OfType<T>().FirstOrDefault();
        // ===================== BỐ CỤC TỔNG =====================
        // Bản gốc: tableLayoutPanel6 chia 27% | 73% theo cỡ cửa sổ. Mới: cột ảnh cố định, cột nhập ăn hết phần còn lại,
        // mỗi cột là 1 thẻ trắng bo góc nằm trên nền trang xám nhạt.
        private static void DinhBoCuc(Form f)
        {
            var t6 = Tim<TableLayoutPanel>(f, "tableLayoutPanel6");
            if (t6 != null)
            {
                t6.BackColor = MauNen;
                t6.Margin = new Padding(0);
                t6.Padding = new Padding(12, 10, 12, 10);
                t6.ColumnStyles.Clear();
                // Chia theo %, không dùng px cứng => đúng ở mọi mức DPI (100/125/150%)
                t6.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 41F));
                t6.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 59F));
            }
            // Bảng chứa "hàng nhập" + nút Lưu: hàng nhập cao cố định, nút Lưu lấy phần còn lại
            var t1 = Tim<TableLayoutPanel>(f, "tableLayoutPanel1");
            if (t1 != null)
            {
                t1.BackColor = Color.White;
                t1.Margin = new Padding(0);
                t1.ColumnStyles.Clear();
                t1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
                t1.RowStyles.Clear();
                t1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));   // hàng nhập dính đáy nửa trên, nút dính đỉnh nửa dưới => hai thứ ôm sát nhau ở giữa thẻ
                t1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            }
        }
        // ===================== THẺ =====================
        private static void BocCacThe(Form f)
        {
            // Khối nhập tỷ lệ + nút Lưu -> thẻ có tiêu đề
            var t1 = Tim<TableLayoutPanel>(f, "tableLayoutPanel1");
            if (t1 != null)
            {
                var the = ThayBangThe(t1, "Tỷ lệ % biểu dương thi đua Ba nhất", new Padding(12, 36, 12, 10));   // 36 = vùng tiêu đề thẻ
                if (the != null)
                {
                    t1.Dock = DockStyle.Fill;
                    t1.Margin = new Padding(0);
                }
            }
        }
        /// <summary>
        /// Thay 1 control nằm trong ô TableLayoutPanel bằng TheBoGocF4 (thẻ trắng bo góc của Form1_6_HeThong_TrangChu) đúng ô đó,
        /// rồi đặt chính control đó vào thẻ (không đổi tên, không đổi sự kiện).
        /// </summary>
        private static TheBoGocF4? ThayBangThe(Control nguon, string tieuDe, Padding padding)
        {
            if (nguon.Parent is not TableLayoutPanel cha) return null;
            var vt = cha.GetPositionFromControl(nguon);
            int spanCot = cha.GetColumnSpan(nguon), spanHang = cha.GetRowSpan(nguon);
            bool cotCuoi = vt.Column + spanCot >= cha.ColumnCount;
            var the = new TheBoGocF4
            {
                Name = "the_" + nguon.Name,
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, cotCuoi ? 0 : 10, 0),   // khe 10px giữa các thẻ trong hàng
                TieuDe = tieuDe,
                Padding = padding
            };
            cha.SuspendLayout();
            the.SuspendLayout();
            try
            {
                cha.Controls.Remove(nguon);
                cha.Controls.Add(the, vt.Column, vt.Row);
                the.Controls.Add(nguon);
                if (spanCot > 1) cha.SetColumnSpan(the, spanCot);
                if (spanHang > 1) cha.SetRowSpan(the, spanHang);
            }
            finally
            {
                the.ResumeLayout(false);
                cha.ResumeLayout(true);
            }
            return the;
        }
        // ===================== HÀNG NHẬP: "Đặt tỷ lệ" | ô số | "%/ Số lượng Loại 1" =====================
        private static void DinhHangNhap(Form f)
        {
            var t2 = Tim<TableLayoutPanel>(f, "tableLayoutPanel2");
            if (t2 != null)
            {
                t2.BackColor = Color.White;
                t2.Margin = new Padding(0);
                t2.ColumnStyles.Clear();
                t2.Dock = DockStyle.None;
                t2.Anchor = AnchorStyles.Bottom;               // cụm "nhãn | ô số | đơn vị" tự co theo chữ và nằm giữa thẻ
                t2.AutoSize = true;
                t2.AutoSizeMode = AutoSizeMode.GrowAndShrink;
                t2.RowStyles.Clear();
                t2.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                t2.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
                t2.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
                t2.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            }
            DinhNhan(Tim<Label>(f, "label2_ChonTep"), true);    // Đặt tỷ lệ
            DinhNhan(Tim<Label>(f, "label1"), false);           // %/ Số lượng Loại 1
            var o = Tim<Krypton.Toolkit.KryptonTextBox>(f, "textBoxKrypton_TyLePhanTramBaNhat");
            if (o != null)
            {
                o.Anchor = AnchorStyles.None;
                o.AutoSize = false;
                o.Width = o.LogicalToDeviceUnits(64);
                o.Margin = new Padding(6, 3, 0, 3);
                o.StateCommon.Back.Color1 = Color.White;
                KieuOKrypton(o.StateCommon.Border, o.StateActive.Border);
                o.StateCommon.Content.Font = FontO;
                o.StateCommon.Content.Color1 = MauChuDam;
            }
        }
        private static void DinhNhan(Label? lb, bool dauHang)
        {
            if (lb == null) return;
            lb.Font = FontNhan;
            lb.ForeColor = MauChuNhan;
            lb.Anchor = AnchorStyles.Left;
            lb.Margin = new Padding(dauHang ? 0 : 8, 0, dauHang ? 2 : 0, 0);
        }
        // ===================== THẺ BIỂU ĐỒ TRÒN 3D (bên phải) =====================
        // Minh họa tổng 100%: phần "Ba nhất" = số đang nhập, phần còn lại = 100 - số đó. Cập nhật ngay khi gõ.
        private static void ThemTheBieuDo(Form f)
        {
            var t6 = Tim<TableLayoutPanel>(f, "tableLayoutPanel6");
            var o = Tim<Krypton.Toolkit.KryptonTextBox>(f, "textBoxKrypton_TyLePhanTramBaNhat");
            if (t6 == null || o == null) return;
            // Dùng lại biểu đồ tròn 3D dùng chung (Module_BieuDoTron3D): màu 0 = xanh lá, 5 = tím
            IReadOnlyList<LatBieuDo> lat = Array.Empty<LatBieuDo>();
            var bd = new BieuDoTron3D { Name = "bieuDoTron3D_TyLe", Dock = DockStyle.Fill, NguonLat = () => lat, ChuThichGon = true };
            var the = new TheBoGocF4
            {
                Name = "the_bieuDoTron3D_TyLe",
                Dock = DockStyle.Fill,
                Margin = new Padding(0),
                TieuDe = "Minh họa tỷ lệ (tổng 100%)",
                Padding = new Padding(4, 32, 4, 4)
            };
            the.Controls.Add(bd);
            t6.Controls.Add(the, 1, 0);
            void Nap()
            {
                int v = int.TryParse(o.Text.Trim(), out int x) ? Math.Clamp(x, 0, 100) : 0;
                lat = new[]
                {
                    new LatBieuDo("Ba nhất", v, v + "%", v + "%", 0),
                    new LatBieuDo("Còn lại", 100 - v, (100 - v) + "%", (100 - v) + "%", 5),
                };
                bd.Invalidate();
            }
            o.TextChanged += (_, _) => Nap();
            Nap();
        }
        // ===================== NÚT LƯU =====================
        private static void DinhNutLuu(Form f)
        {
            var b = Tim<Krypton.Toolkit.KryptonButton>(f, "btnLuu");
            if (b == null) return;
            KieuNut(b, NutTimDam);
            b.Anchor = AnchorStyles.Top;               // nút vừa phải, nằm giữa thẻ
            b.Size = new Size(b.LogicalToDeviceUnits(150), b.LogicalToDeviceUnits(34));
            b.Margin = new Padding(0, 12, 0, 0);
        }
        // Ô nhập Krypton: nền trắng, viền xám bo góc 8, khi đang gõ viền chuyển tím
        private static void KieuOKrypton(Krypton.Toolkit.PaletteBorder vien, Krypton.Toolkit.PaletteBorder vienActive)
            => Module_GiaoDienChung.KieuVienOBoTron(vien, vienActive, MauVienO, MauVienChon);
        private static void KieuNut(Krypton.Toolkit.KryptonButton b, (Color Nen, Color Hover, Color Down, Color Vien, Color Chu) m)
        {
            Module_GiaoDienChung.KieuNutBoTron(b, m, FontNut);
            b.Cursor = Cursors.Hand;
        }
    }
}