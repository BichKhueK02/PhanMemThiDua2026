// TÓM TẮT MODULE Module_GiaoDien_6_5_CaiDat_ChiHuyKyDuyet (tự sinh bằng công cụ quét Roslyn E:\25. TomTatModule, không sửa tay, chạy lại công cụ để cập nhật)
// Khai báo: Module_GiaoDien_6_5_CaiDat_ChiHuyKyDuyet (static class)
// Được dùng ở 1 tệp: 1 form.
//    Các form gọi: Form6_5_CaiDat_ChiHuyKyDuyet
//
// 1. Hàm ApDung được gọi ở 1 tệp:
//    - Form6_5_CaiDat_ChiHuyKyDuyet, trong hàm: khởi tạo
//
// 2. Biến MauVienChon được dùng ở 1 tệp:
//    - Form6_5_CaiDat_ChiHuyKyDuyet, trong hàm: _focusColor
//
// 3. Biến MauVienHover được dùng ở 1 tệp:
//    - Form6_5_CaiDat_ChiHuyKyDuyet, trong hàm: _hoverColor
//
// 4. Biến MauVienO được dùng ở 1 tệp:
//    - Form6_5_CaiDat_ChiHuyKyDuyet, trong hàm: _normalColor
//
// 5. Hàm StyleLuoi được gọi ở 1 tệp:
//    - Form6_5_CaiDat_ChiHuyKyDuyet, trong hàm: DinhDangGrid
// HẾT TÓM TẮT MODULE Module_GiaoDien_6_5_CaiDat_ChiHuyKyDuyet
using System.Diagnostics;
using Color = System.Drawing.Color;
using Font = System.Drawing.Font;
using static PhanMemThiDua2026.Module_GiaoDienChung;
namespace PhanMemThiDua2026
{
    // =====================================================================================
    //  GIAO DIỆN "KIỂU TRANG WEB" CHO Form6_5_CaiDat_ChiHuyKyDuyet (Danh sách chỉ huy đơn vị) — CHỈ TRÌNH BÀY, KHÔNG CÓ LOGIC NGHIỆP VỤ
    //  Cùng ngôn ngữ thiết kế với Form1_6_HeThong_TrangChu (Module_GiaoDien_1_6_HeThong_TrangChu): nền trang xám nhạt, thẻ trắng bo góc có tiêu đề,
    //  nút theme tím nhạt, ô nhập bo góc viền tím khi đang gõ, bảng có khung bo tròn liền mạch + tiêu đề tím nhạt.
    //
    //  - Lớp static độc lập, không tạo .resx, KHÔNG cần sửa .csproj, KHÔNG sửa Designer.
    //  - Dùng lại TheBoGocF4 (thẻ bo góc) của Module_GiaoDien_1_6_HeThong_TrangChu.cs, chỉ dùng các thuộc tính
    //    Name / Dock / Margin / TieuDe / Padding / DemKhung / LuoiBang giống hệt Module_GiaoDien_1_9_HeThong_NhatKy.
    //  - Tìm control theo Name (không phụ thuộc private) => không đổi tên/kiểu/sự kiện của control nào
    //    (khóa/mở ô theo từng dòng, in hoa chức vụ, Enter = Cập nhật... vẫn do form gốc xử lý).
    //  - Mọi bước bọc try/catch: lỗi trình bày không bao giờ làm form không mở được.
    //
    //  Dùng trong Form6_5_CaiDat_ChiHuyKyDuyet:
    //     CUỐI constructor (sau InitToolTips()):   Module_GiaoDien_6_5_CaiDat_ChiHuyKyDuyet.ApDung(this);
    //     DinhDangGrid(), cuối khối try:           Module_GiaoDien_6_5_CaiDat_ChiHuyKyDuyet.StyleLuoi(grid);
    //     3 màu viền ô nhập (_focusColor / _hoverColor / _normalColor) lấy từ module để đồng bộ theme tím.
    // =====================================================================================
    internal static class Module_GiaoDien_6_5_CaiDat_ChiHuyKyDuyet
    {
        // ---------- Màu viền ô nhập: Form6_5_CaiDat_ChiHuyKyDuyet tự đổi viền khi focus / hover / rời ô nên lấy chung từ đây ----------
        public static readonly Color MauVienO = Color.FromArgb(203, 213, 225);        // viền thường
        public static readonly Color MauVienChon = Color.FromArgb(139, 92, 246);      // đang gõ (tím)
        public static readonly Color MauVienHover = Color.FromArgb(196, 181, 253);    // rê chuột (tím nhạt)
        // ---------- Bảng màu / font: lấy đúng giá trị của Form1_6_HeThong_TrangChu / Form1_9_HeThong_NhatKy ----------
        private static readonly Color MauNen = Color.FromArgb(244, 246, 250);
        private static readonly Color MauChuNhan = Color.FromArgb(71, 85, 105);
        private static readonly Color MauChuDam = Color.FromArgb(30, 41, 59);
        private static readonly Color MauTieuDeBang = Color.FromArgb(238, 232, 255);
        private static readonly Color MauChuTieuDeBang = Color.FromArgb(75, 20, 130);
        private static readonly Font FontNhan = new Font(Module_HeThong.TenFontHeThong, 9F, FontStyle.Regular, GraphicsUnit.Point);
        private static readonly Font FontNhanDam = new Font(Module_HeThong.TenFontHeThongDam, 9F, FontStyle.Regular, GraphicsUnit.Point);
        private static readonly Font FontO = new Font(Module_HeThong.TenFontHeThong, 10F, FontStyle.Regular, GraphicsUnit.Point);
        private static readonly Font FontNut = new Font(Module_HeThong.TenFontHeThongDam, 9F, FontStyle.Regular, GraphicsUnit.Point);
        // Font lưới: giữ đúng font hệ thống mà Form6_5_CaiDat_ChiHuyKyDuyet / Form1_9_HeThong_NhatKy vẫn dùng cho lưới
        private static readonly Font FontLuoiTieuDe = new Font(Module_HeThong.TenFontHeThong, 9F, FontStyle.Bold);
        private static readonly Font FontLuoiO = new Font(Module_HeThong.TenFontHeThong, 9F, FontStyle.Regular);
        // Khoảng đệm giữa khung bo tròn và bảng (px thiết kế): đủ để 4 góc vuông của bảng nằm lọt trong cung bo
        private const int DemKhungBang = 5;
        private const int CaoTheNhap = 340;         // thẻ nhập 6 dòng (mỗi dòng ~49px cho thoáng) + khe 10px phía dưới
        private const int CaoChanTrang = 52;        // hàng thông báo + nút Cập nhật
        private const int CaoDauBang = 42;          // tiêu đề cột của lưới
        private const int CaoDongBang = 30;         // mỗi dòng của lưới (6 dòng chỉ huy)
        // (Nền, Hover, Nhấn, Viền, Chữ) — theme tím nhạt của Form1_6_HeThong_TrangChu: nút chính (tím đậm một nấc)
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
                    An(() => BocTheNhap(f), "TheNhap");
                    An(() => DinhBangNhap(f), "BangNhap");
                    An(() => DinhChanTrang(f), "ChanTrang");
                    An(() => BocLuoi(f), "KhungLuoi");
                    An(() =>
                    {
                        var luoi = Tim<DataGridView>(f, "kryptonDataGridView1");
                        if (luoi != null) StyleLuoi(luoi);
                    }, "StyleLuoi");
                    An(() =>
                    {
                        // Cỡ thiết kế 860x704 nhân tỷ lệ; màn hình thấp (150% trên 1080p) => vừa vùng làm việc, bảng phía trên tự co
                        var wa = Screen.FromControl(f).WorkingArea;
                        f.ClientSize = new Size(Math.Min(P(f, 860), wa.Width - P(f, 40)), Math.Min(P(f, 704), wa.Height - P(f, 60)));
                    }, "KichThuoc");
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
            catch (Exception ex) { Debug.WriteLine($"[Module_GiaoDien_6_5_CaiDat_ChiHuyKyDuyet.{ten}] {ex.Message}"); }
        }
        private static T? Tim<T>(Control goc, string ten) where T : Control
            => goc.Controls.Find(ten, true).OfType<T>().FirstOrDefault();
        // Mọi số px trong module là px thiết kế (100%) => nhân theo tỷ lệ màn hình (16/12: ở 150% nhãn "n. Đồng chí" bị rớt dòng,
        // tiêu đề thẻ đè lên ô nhập vì thẻ tự vẽ tiêu đề theo DPI còn khoảng đệm 36px thì không)
        private static int P(Control c, int v) => Module_BoCucThichUng.Px(c, v);
        private static Padding P(Control c, int trai, int tren, int phai, int duoi) => new(P(c, trai), P(c, tren), P(c, phai), P(c, duoi));
        // ===================== BỐ CỤC TỔNG =====================
        // Bản gốc: 3 hàng chia theo % (lưới 40% | nhập 50% | nút 10%) nên cao thấp theo cửa sổ.
        // Mới: thẻ nhập + hàng nút cao cố định, thẻ lưới ăn hết phần còn lại.
        private static void DinhBoCuc(Form f)
        {
            var t1 = Tim<TableLayoutPanel>(f, "TableLayoutPanel1");
            if (t1 == null) return;
            t1.BackColor = MauNen;
            t1.Margin = new Padding(0);
            t1.Padding = P(f, 12, 10, 12, 10);
            t1.RowStyles.Clear();
            t1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            t1.RowStyles.Add(new RowStyle(SizeType.Absolute, P(f, CaoTheNhap)));
            t1.RowStyles.Add(new RowStyle(SizeType.Absolute, P(f, CaoChanTrang)));
        }
        // ===================== THẺ NHẬP LIỆU =====================
        private static void BocTheNhap(Form f)
        {
            var t2 = Tim<TableLayoutPanel>(f, "TableLayoutPanel2");
            if (t2 == null) return;
            var the = ThayBangThe(t2, "Cập nhật thông tin chỉ huy", P(f, 12, 36, 12, 10), P(f, 0, 0, 0, 10));   // 36 = vùng tiêu đề thẻ
            if (the == null) return;
            t2.Dock = DockStyle.Fill;
            t2.Margin = new Padding(0);
            t2.BackColor = Color.White;
        }
        // ===================== NỘI DUNG THẺ NHẬP: 6 DÒNG "n. Đồng chí | Họ tên | Chức vụ | Chức vụ" =====================
        private static void DinhBangNhap(Form f)
        {
            var t2 = Tim<TableLayoutPanel>(f, "TableLayoutPanel2");
            if (t2 == null) return;
            // Cột nhãn cố định -> 6 dòng thẳng cột; cột nhập chia 55 : 45 (họ tên dài hơn chức vụ)
            t2.ColumnStyles.Clear();
            // Cột nhãn: đủ chỗ cho chữ dài nhất trên 1 dòng (phông thật, gồm lề) - không bao giờ hẹp hơn bản thiết kế
            int rongNhan(int cot, Font font, int le) => t2.Controls.OfType<Label>().Where(l => t2.GetColumn(l) == cot)
                .Select(l => TextRenderer.MeasureText(l.Text, font).Width + le + P(f, 4)).DefaultIfEmpty(0).Max();
            t2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, Math.Max(P(f, 96), rongNhan(0, FontNhanDam, P(f, 6)))));     // "n. Đồng chí"
            t2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));      // họ tên
            t2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, Math.Max(P(f, 80), rongNhan(2, FontNhan, P(f, 18)))));     // "Chức vụ"
            t2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));      // chức vụ
            t2.RowStyles.Clear();
            for (int i = 0; i < t2.RowCount; i++)
                t2.RowStyles.Add(new RowStyle(SizeType.Percent, 100F / t2.RowCount));
            foreach (Control c in t2.Controls)
            {
                int cot = t2.GetColumn(c);
                switch (c)
                {
                    case Label lb:
                        lb.AutoSize = true;
                        lb.Anchor = AnchorStyles.Left;
                        if (cot == 0)       // "n. Đồng chí": nhãn đầu hàng, đậm hơn
                        {
                            lb.Font = FontNhanDam;
                            lb.ForeColor = MauChuDam;
                            lb.Margin = P(f, 0, 0, 6, 0);
                        }
                        else                // "Chức vụ"
                        {
                            lb.Font = FontNhan;
                            lb.ForeColor = MauChuNhan;
                            lb.Margin = P(f, 12, 0, 6, 0);
                        }
                        break;
                    case Krypton.Toolkit.KryptonTextBox tb:
                        tb.Anchor = AnchorStyles.Left | AnchorStyles.Right;
                        tb.Margin = P(f, 0, 7, 0, 7);   // khe dọc giữa các ô ~14px (trước 6px)
                        tb.StateCommon.Back.Color1 = Color.White;
                        KieuOKrypton(tb.StateCommon.Border, tb.StateActive.Border);
                        tb.StateCommon.Content.Font = FontO;
                        tb.StateCommon.Content.Color1 = MauChuDam;
                        // Form6_5_CaiDat_ChiHuyKyDuyet khóa ô của dòng sau khi dòng trước còn trống: ô bị khóa phải nhìn rõ là "đang khóa"
                        tb.StateDisabled.Back.Color1 = Color.FromArgb(248, 250, 252);
                        tb.StateDisabled.Border.Color1 = Color.FromArgb(226, 232, 240);
                        tb.StateDisabled.Border.Color2 = Color.FromArgb(226, 232, 240);
                        tb.StateDisabled.Content.Color1 = Color.FromArgb(148, 163, 184);
                        break;
                }
            }
        }
        // ===================== HÀNG THÔNG BÁO + NÚT CẬP NHẬT =====================
        private static void DinhChanTrang(Form f)
        {
            var t8 = Tim<TableLayoutPanel>(f, "tableLayoutPanel8");
            if (t8 != null)
            {
                t8.BackColor = MauNen;
                t8.Margin = new Padding(0);
                t8.ColumnStyles.Clear();
                t8.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
                t8.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, P(f, 200)));
            }
            var nut = Tim<Krypton.Toolkit.KryptonButton>(f, "kryptonButton1_Btn_Capnhat");
            if (nut != null)
            {
                KieuNut(nut, NutTimDam);
                nut.Anchor = AnchorStyles.Right;
                nut.Size = new Size(P(f, 184), P(f, 34));
                nut.Margin = P(f, 0, 0, 4, 0);
            }
            // Dòng thông báo (chữ + màu do logic của form điền: đang lưu / thành công / lỗi)
            var tb = Tim<Label>(f, "label13");
            if (tb != null)
            {
                tb.Font = FontNhan;
                tb.BackColor = MauNen;
                tb.ForeColor = MauChuNhan;
                tb.Anchor = AnchorStyles.Left;
                tb.Margin = P(f, 6, 0, 6, 0);
            }
        }
        // ===================== LƯỚI =====================
        // Bảng nằm gọn trong 1 thẻ có KHUNG BO TRÒN liền mạch (không cắt góc bằng Region): thẻ vẽ khung + dải tiêu đề cùng màu tiêu đề bảng.
        private static void BocLuoi(Form f)
        {
            var luoi = Tim<DataGridView>(f, "kryptonDataGridView1");
            if (luoi == null || luoi.Parent is not Control cha) return;
            luoi.BorderStyle = BorderStyle.None;
            luoi.Margin = new Padding(0);
            const int gap = DemKhungBang;
            var the = new TheBoGocF4
            {
                Name = "the_kryptonDataGridView1",
                Dock = DockStyle.Fill,
                Margin = P(f, 0, 0, 0, 10),        // khe 10px giữa thẻ lưới và thẻ nhập
                TieuDe = "Danh sách chỉ huy hiện tại",
                DemKhung = gap,
                Padding = P(f, 12 + gap, 36 + gap, 12 + gap, 10 + gap),
                LuoiBang = luoi
            };
            cha.SuspendLayout();
            try
            {
                if (cha is TableLayoutPanel t)
                {
                    var vt = t.GetPositionFromControl(luoi);   // giữ đúng ô (cột, hàng) của lưới
                    t.Controls.Remove(luoi);
                    t.Controls.Add(the, vt.Column, vt.Row);
                }
                else
                {
                    cha.Controls.Remove(luoi);
                    cha.Controls.Add(the);
                }
                the.Controls.Add(luoi);
                luoi.Dock = DockStyle.Fill;
                // Form6_5_CaiDat_ChiHuyKyDuyet.DinhDangGrid đặt chiều cao / màu tiêu đề bảng lúc chạy -> thẻ vẽ lại để dải tiêu đề luôn khớp màu
                luoi.ColumnHeadersHeightChanged += (s, e) => the.Invalidate();
                luoi.ColumnHeadersDefaultCellStyleChanged += (s, e) => the.Invalidate();
                luoi.DataBindingComplete += (s, e) => the.Invalidate();
            }
            finally
            {
                cha.ResumeLayout(true);
            }
        }
        /// <summary>
        /// Style lưới giống 2 bảng của Form1_6_HeThong_TrangChu: tiêu đề tím nhạt PHẲNG (Krypton mặc định vẽ chuyển sắc + viền hở ở ô đầu),
        /// chữ tiêu đề tím đậm, đường kẻ dòng nhạt, dòng chọn nền xanh rất nhạt.
        /// Chỉ đổi MÀU / KÍCH THƯỚC; cột, FillWeight, HeaderText, căn lề... vẫn do Form6_5_CaiDat_ChiHuyKyDuyet.DinhDangGrid quyết định.
        /// Phải gọi ở CUỐI DinhDangGrid (hàm đó đặt lại màu tiêu đề / dòng mỗi lần nạp dữ liệu).
        /// </summary>
        public static void StyleLuoi(DataGridView dgv)
        {
            int caoDong = Math.Max(P(dgv, CaoDongBang), dgv.Font.Height + P(dgv, 10));
            dgv.RowTemplate.Height = caoDong;
            foreach (DataGridViewRow row in dgv.Rows) row.Height = caoDong;   // dòng đã nạp không ăn theo RowTemplate mới
            dgv.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            dgv.AllowUserToResizeRows = false;
            dgv.ColumnHeadersHeight = P(dgv, CaoDauBang);
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            dgv.GridColor = Color.FromArgb(235, 238, 243);
            dgv.RowsDefaultCellStyle.BackColor = Color.White;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.White;
            dgv.DefaultCellStyle.ForeColor = MauChuDam;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(239, 246, 255);
            dgv.DefaultCellStyle.SelectionForeColor = MauChuDam;
            dgv.BackgroundColor = Color.White;       // vùng trống dưới dòng cuối: trắng liền với thẻ, không lộ nền xám
            dgv.Margin = new Padding(0);
            dgv.ColumnHeadersDefaultCellStyle.BackColor = MauTieuDeBang;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = MauChuTieuDeBang;
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = MauTieuDeBang;
            dgv.ColumnHeadersDefaultCellStyle.SelectionForeColor = MauChuTieuDeBang;
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            if (dgv is not Krypton.Toolkit.KryptonDataGridView k) return;
            k.GridStyles.Style = Krypton.Toolkit.DataGridViewStyle.List;
            k.StateCommon.Background.Color1 = Color.White;
            k.StateCommon.HeaderColumn.Content.Padding = P(dgv, 6, 8, 6, 8);
            k.StateCommon.HeaderColumn.Content.Font = FontLuoiTieuDe;
            k.StateCommon.HeaderColumn.Content.Color1 = MauChuTieuDeBang;
            k.StateCommon.DataCell.Content.Font = FontLuoiO;
            k.StateCommon.DataCell.Content.Color1 = MauChuDam;
            k.StateCommon.DataCell.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.All;
            k.StateCommon.DataCell.Border.Color1 = Color.FromArgb(235, 238, 243);
            k.StateCommon.DataCell.Border.Width = 1;
            k.StateCommon.HeaderRow.Back.Color1 = Color.FromArgb(250, 248, 255);
            k.StateCommon.HeaderRow.Back.Color2 = Color.FromArgb(250, 248, 255);
            k.StateCommon.HeaderRow.Border.Color1 = Color.FromArgb(237, 233, 254);
            k.StateSelected.DataCell.Back.Color1 = Color.FromArgb(239, 246, 255);
            k.StateSelected.DataCell.Back.Color2 = Color.FromArgb(239, 246, 255);
            k.StateSelected.DataCell.Content.Color1 = MauChuDam;
            // Hàng tiêu đề: nền phẳng + viền cùng màu nền => khung bo tròn + tiêu đề hợp thành 1 đường viền liền mạch
            TieuDePhang(k.StateCommon.HeaderColumn.Back, k.StateCommon.HeaderColumn.Border);
            TieuDePhang(k.StateTracking.HeaderColumn.Back, k.StateTracking.HeaderColumn.Border);   // rê chuột lên tiêu đề cũng không đổi sang chuyển sắc
            TieuDePhang(k.StatePressed.HeaderColumn.Back, k.StatePressed.HeaderColumn.Border);
        }
        private static void TieuDePhang(Krypton.Toolkit.PaletteBack back, Krypton.Toolkit.PaletteBorder vien)
            => Module_GiaoDienChung.TieuDeBangPhang(back, vien, MauTieuDeBang);
        // ===================== TIỆN ÍCH TRÌNH BÀY =====================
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