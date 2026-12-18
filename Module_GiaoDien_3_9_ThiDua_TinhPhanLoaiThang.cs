// TÓM TẮT MODULE Module_GiaoDien_3_9_ThiDua_TinhPhanLoaiThang (tự sinh bằng công cụ quét Roslyn E:\25. TomTatModule, không sửa tay, chạy lại công cụ để cập nhật)
// Khai báo: Module_GiaoDien_3_9_ThiDua_TinhPhanLoaiThang (static class), Module_QuyTacPhanLoai (static class)
// Được dùng ở 1 tệp: 1 form.
//    Các form gọi: Form3_9_ThiDua_TinhPhanLoaiThang
//
// 1. Hàm ApDung được gọi ở 1 tệp:
//    - Form3_9_ThiDua_TinhPhanLoaiThang, trong hàm: khởi tạo
//
// 2. Hàm CanTraiThanhTrangThai được gọi ở 1 tệp:
//    - Form3_9_ThiDua_TinhPhanLoaiThang, trong hàm: CauHinhUI_StatusStrip
//
// 3. Hàm Module_QuyTacPhanLoai.PhanLoaiThangTu4Tuan được gọi ở 1 tệp:
//    - Form3_9_ThiDua_TinhPhanLoaiThang, trong hàm: TinhLogicPhanLoaiMDK_Fast
// HẾT TÓM TẮT MODULE Module_GiaoDien_3_9_ThiDua_TinhPhanLoaiThang
using System.Diagnostics;
using Color = System.Drawing.Color;
using Font = System.Drawing.Font;
using static PhanMemThiDua2026.Module_GiaoDienChung;
namespace PhanMemThiDua2026
{
    // =====================================================================================
    //  GIAO DIỆN "KIỂU TRANG WEB" CHO Form3_9_ThiDua_TinhPhanLoaiThang — CHỈ TRÌNH BÀY, KHÔNG CÓ LOGIC NGHIỆP VỤ
    //  Cùng ngôn ngữ thiết kế với Form3_2_ThiDua_CaNhan: nền trang xám nhạt, thẻ trắng bo góc, combo bo tròn, nút theme tím,
    //  bảng có khung bo tròn liền mạch + tiêu đề tím nhạt, thanh trạng thái phẳng.
    //
    //  - CHỈ áp dụng khi phần mềm chạy kiểu giao diện "Hiện đại"; kiểu "Cổ điển" giữ nguyên như Designer.
    //  - Không sửa Designer/.resx, không đổi tên/kiểu/sự kiện của control nào; tìm control theo Name.
    //  - Màu theo xếp loại (CellFormatting) và ngôi sao Loại 1 (CellPainting) vẫn do Form3_9_ThiDua_TinhPhanLoaiThang quyết định.
    //  - Dùng lại TheBoGocF4 và OComboWebF4 trong Module_GiaoDien_1_6_HeThong_TrangChu.cs (file đó phải còn trong project).
    //  - Mọi bước bọc try/catch: lỗi trình bày không bao giờ làm form không mở được.
    //
    //  Dùng trong Form3_9_ThiDua_TinhPhanLoaiThang: constructor, sau Module_BieuTuongNut.ApDung(this):   Module_GiaoDien_3_9_ThiDua_TinhPhanLoaiThang.ApDung(this);
    // =====================================================================================
    internal static class Module_GiaoDien_3_9_ThiDua_TinhPhanLoaiThang
    {
        // ===================== TÙY CHỌN (px ở 100%, tự nhân theo DPI) =====================
        private const int CaoThe = 80;              // chiều cao mỗi thẻ phía trên
        private const int KheThe = 8;               // khe giữa các thẻ
        private const int CaoDongBang = 34;         // chiều cao dòng dữ liệu
        private const int DemKhungBang = 5;         // khoảng đệm giữa khung bo tròn và bảng
        private const int RongCotNutLamMoi = 56;
        private const int RongCotNutDong = 112;
        // Tỷ lệ chia bề rộng các cột của bảng
        private static readonly (string Cot, float TyLe)[] TyLeCot =
        {
            ("STT", 40), ("HoVaTen", 190), ("SoHieu", 80), ("DonVi", 80), ("TinhTrang", 110),
            ("CotGiaTri1", 90), ("CotGiaTri2", 90), ("CotGiaTri3", 90), ("CotGiaTri4", 90),
            ("KetQuaPhanLoai", 75), ("colGhiChu", 120)
        };
        // ===================== BẢNG MÀU =====================
        private static readonly Color MauNen =Color.FromArgb(244, 246, 250);
        private static readonly Color MauChuNhan = Color.FromArgb(71, 85, 105);
        private static readonly Color MauVienO = Color.FromArgb(203, 213, 225);
        private static readonly Color MauVienChon = Color.FromArgb(139, 92, 246);
        private static readonly Color MauVienTrangThai = Color.FromArgb(226, 232, 240);
        private static readonly Color MauTieuDeBang = Color.FromArgb(238, 232, 255);
        private static readonly Color MauChuTieuDeBang = Color.FromArgb(91, 33, 182);
        private static readonly Color MauVachCot = Color.FromArgb(208, 198, 247);
        private static readonly Color MauChuBang = Color.FromArgb(51, 65, 85);
        private static readonly Color MauKeBang = Color.FromArgb(235, 238, 243);
        private static readonly Color MauChonDong = Color.FromArgb(239, 246, 255);
        private static readonly Color MauChuChon = Color.FromArgb(29, 78, 216);
        private static readonly Color MauRoDong = Color.FromArgb(22, 109, 40, 217);
        // --- Công cụ vẽ dùng chung ---
        private static readonly Pen ButVachCot = new Pen(MauVachCot, 1f);
        private static readonly Pen ButKeBang = new Pen(MauKeBang, 1f);
        private static readonly SolidBrush CoRoDong = new SolidBrush(MauRoDong);
        private static readonly Font FontNhan = new Font(Module_HeThong.TenFontHeThong, 9F, FontStyle.Regular, GraphicsUnit.Point);
        private static readonly Font FontO = new Font(Module_HeThong.TenFontHeThong, 10F, FontStyle.Regular, GraphicsUnit.Point);
        private static readonly Font FontNut = new Font(Module_HeThong.TenFontHeThongDam, 9F, FontStyle.Regular, GraphicsUnit.Point);
        private readonly record struct BoMauNut(Color Nen, Color Hover, Color Down, Color Vien, Color Chu);
        private static readonly BoMauNut NutTim = new(
            Color.FromArgb(237, 233, 254), Color.FromArgb(221, 214, 254), Color.FromArgb(196, 181, 253),
            Color.FromArgb(196, 181, 253), Color.FromArgb(109, 40, 217));
        private static readonly BoMauNut NutTimDam = new(
            Color.FromArgb(221, 214, 254), Color.FromArgb(196, 181, 253), Color.FromArgb(167, 139, 250),
            Color.FromArgb(167, 139, 250), Color.FromArgb(91, 33, 182));
        // ===================== ĐIỂM VÀO =====================
        public static void ApDung(Form f)
        {
            try
            {
                if (Module_KieuGiaoDien.LaCoDien(Module_KieuGiaoDien.DangApDung ?? Module_KieuGiaoDien.DocChiDoc()))
                    return;   // Cổ điển: giữ nguyên giao diện gốc
            }
            catch (Exception ex) { Debug.WriteLine("[Module_GiaoDien_3_9_ThiDua_TinhPhanLoaiThang.KieuGiaoDien] " + ex.Message); }
            float k = Math.Max(1f, f.DeviceDpi / 96f);
            Module_TamDungBoCuc.ChayKhongDanTrang(f, () =>
            {
                f.BackColor = MauNen;
                An(() => DinhBoCuc(f, k), "BoCuc");
                An(() => BocCacThe(f, k), "CacThe");
                An(() => DinhTheTimKiem(f, k), "TimKiem");
                An(() => DinhTheTinhToan(f, k), "TinhToan");
                An(() => BoTronCacCombo(f), "Combo");
                An(() => BocLuoi(f, k), "Luoi");
                An(() => DinhThanhTrangThai(f), "TrangThai");
            });
        }
        private static void An(Action viec, string ten)
        {
            try { viec(); }
            catch (Exception ex) { Debug.WriteLine($"[Module_GiaoDien_3_9_ThiDua_TinhPhanLoaiThang.{ten}] {ex.Message}"); }
        }
        private static T? Tim<T>(Control goc, string ten) where T : Control
            => goc.Controls.Find(ten, true).OfType<T>().FirstOrDefault();
        private static int Px(int v, float k) => (int)Math.Round(v * k);
        // ===================== BỐ CỤC TỔNG =====================
        private static void DinhBoCuc(Form f, float k)
        {
            // Hàng 0 = 2 thẻ cao cố định (bản gốc chia theo %), hàng 1 = bảng (ăn hết phần còn lại)
            var goc = Tim<TableLayoutPanel>(f, "tableLayoutPanel1");
            if (goc != null)
            {
                goc.BackColor = MauNen;
                goc.Padding = new Padding(Px(12, k), Px(10, k), Px(12, k), Px(8, k));
                goc.RowStyles.Clear();
                goc.RowStyles.Add(new RowStyle(SizeType.Absolute, Px(2 * (CaoThe + KheThe), k)));
                goc.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            }
            var tren = Tim<TableLayoutPanel>(f, "tableLayoutPanel3");
            if (tren != null)
            {
                tren.BackColor = MauNen;
                tren.Margin = new Padding(0);
                tren.RowStyles.Clear();
                tren.RowStyles.Add(new RowStyle(SizeType.Absolute, Px(CaoThe + KheThe, k)));
                tren.RowStyles.Add(new RowStyle(SizeType.Absolute, Px(CaoThe + KheThe, k)));
            }
        }
        // ===================== THẺ (thay GroupBox tiêu đề đỏ nghiêng) =====================
        private static void BocCacThe(Form f, float k)
        {
            foreach (var ten in new[] { "groupBox2", "groupBox5" })
            {
                var gb = Tim<GroupBox>(f, ten);
                if (gb?.Parent is not TableLayoutPanel cha) continue;
                var the = new TheBoGocF4
                {
                    Name = "the_" + gb.Name,
                    Dock = DockStyle.Fill,
                    Margin = new Padding(0, 0, 0, Px(KheThe, k)),
                    TieuDe = gb.Text,
                    Padding = new Padding(Px(12, k), Px(32, k), Px(12, k), Px(6, k))
                };
                cha.SuspendLayout();
                the.SuspendLayout();
                try
                {
                    var con = gb.Controls.Cast<Control>().ToArray();
                    var vt = cha.GetPositionFromControl(gb);
                    cha.Controls.Remove(gb);
                    cha.Controls.Add(the, vt.Column, vt.Row);
                    foreach (var c in con)
                    {
                        gb.Controls.Remove(c);
                        c.Dock = DockStyle.Fill;
                        c.Margin = new Padding(0);
                        the.Controls.Add(c);
                    }
                    gb.Dispose();   // GroupBox rỗng: code của form không dùng tới
                }
                finally
                {
                    the.ResumeLayout(false);
                    cha.ResumeLayout(true);
                }
            }
        }
        // ===================== THẺ 1: TÌM KIẾM =====================
        private static void DinhTheTimKiem(Form f, float k)
        {
            // [ẩn] | Họ và tên | ô tên | Tình trạng | combo | Đơn vị | combo | Xếp loại | combo | Ghi chú | combo | làm mới | Đóng
            var t = Tim<TableLayoutPanel>(f, "tableLayoutPanel5");
            if (t != null)
            {
                t.BackColor = Color.White;
                t.ColumnStyles.Clear();
                t.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 0F));             // hình minh họa (ẩn)
                foreach (var tyLe in new[] { 24F, 19F, 19F, 18F, 20F })   // ô tên, tình trạng, đơn vị, xếp loại, ghi chú
                {
                    t.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
                    t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, tyLe));
                }
                t.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, Px(RongCotNutLamMoi, k)));
                t.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, Px(RongCotNutDong, k)));
            }
            var hinh = Tim<PictureBox>(f, "pictureBox3");
            if (hinh != null) { hinh.Visible = false; hinh.Margin = new Padding(0); }
            DinhNhan(Tim<Label>(f, "label3"), k, dauHang: true);   // Họ và tên
            DinhNhan(Tim<Label>(f, "label1"), k, khe: 12);         // Tình trạng
            DinhNhan(Tim<Label>(f, "label4"), k, khe: 12);         // Đơn vị
            DinhNhan(Tim<Label>(f, "label5"), k, khe: 12);         // Xếp loại
            DinhNhan(Tim<Label>(f, "label_LocGhiChu"), k, khe: 12);// Ghi chú
            var o = Tim<Krypton.Toolkit.KryptonTextBox>(f, "textBox_TimKiemTheoTen");
            if (o != null)
            {
                o.Anchor = AnchorStyles.Left | AnchorStyles.Right;
                o.Margin = new Padding(0);
                o.StateCommon.Back.Color1 = Color.White;
                o.StateCommon.Content.Font = FontO;
                var vien = o.StateCommon.Border;
                vien.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.All;
                vien.Color1 = MauVienO; vien.Color2 = MauVienO;
                vien.Rounding = 8F;
                vien.Width = 1;
                o.StateActive.Border.Color1 = MauVienChon; o.StateActive.Border.Color2 = MauVienChon;
            }
            foreach (var ten in new[] { "comboBox_TimKiemTinhTrang", "comboBox_TimKiemDonVi", "comboBox_XepLoaiThiDua", "comboBox_LocGhiChu" })
                DinhCombo(Tim<ComboBox>(f, ten));
            DinhNut(f, "kryptonButton_LamMoiCacOTimKiem", NutTim, new Size(Px(40, k), Px(32, k)), AnchorStyles.None);
            DinhNut(f, "kryptonButton1_Dong", NutTim, new Size(Px(104, k), Px(32, k)), AnchorStyles.Right);
        }
        // ===================== THẺ 2: CHỌN TUẦN/THÁNG + TÍNH PHÂN LOẠI =====================
        private static void DinhTheTinhToan(Form f, float k)
        {
            // (Giá trị n | combo) x 4 | Tính phân loại | Làm mới
            var t = Tim<TableLayoutPanel>(f, "tableLayoutPanel7");
            if (t != null)
            {
                t.BackColor = Color.White;
                t.ColumnStyles.Clear();
                for (int i = 0; i < 4; i++)
                {
                    t.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
                    t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
                }
                t.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, Px(RongCotNutLamMoi + RongCotNutDong, k)));   // Tính phân loại
                t.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, Px(RongCotNutDong, k)));   // Làm mới: thẳng hàng nút Đóng
            }
            DinhNhan(Tim<Label>(f, "label17"), k, dauHang: true);
            DinhNhan(Tim<Label>(f, "label16"), k);
            DinhNhan(Tim<Label>(f, "label15"), k);
            var nhan4 = Tim<Label>(f, "label14");
            if (nhan4 != null) nhan4.Text = "Giá trị 4";   // Designer ghi trùng "Giá trị 3" cho ô thứ tư
            DinhNhan(nhan4, k);
            for (int i = 1; i <= 4; i++)
                DinhCombo(Tim<ComboBox>(f, "combobox_GiaTriTuanThang_" + i));
            DinhNut(f, "kryptonButton1_TinhToan", NutTimDam, new Size(Px(160, k), Px(32, k)), AnchorStyles.Right);
            DinhNut(f, "kryptonButton_LamMoiDuLieu", NutTim, new Size(Px(104, k), Px(32, k)), AnchorStyles.Right);
        }
        // ===================== COMBO BO TRÒN (dùng OComboWebF4 của Form1_6_HeThong_TrangChu) =====================
        private static void DinhCombo(ComboBox? cb)
        {
            if (cb == null) return;
            cb.Font = FontO;                         // phải đặt TRƯỚC khi gắn ô bo tròn (nó chép font của ComboBox)
            cb.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cb.Margin = new Padding(0);
        }
        private static void BoTronCacCombo(Form f)
        {
            foreach (var cb in TatCa<ComboBox>(f).ToList())   // ToList: Gan thêm control vào thẻ trong lúc duyệt
                if (cb.GetType() == typeof(ComboBox))
                    OComboWebF4.Gan(cb);
        }
        // ===================== LƯỚI =====================
        private static void BocLuoi(Form f, float k)
        {
            var luoi = Tim<DataGridView>(f, "kryptonDataGridView1");
            if (luoi?.Parent is not TableLayoutPanel cha) return;
            int gap = Px(DemKhungBang, k);
            var the = new TheBoGocF4
            {
                Name = "the_kryptonDataGridView1",
                Dock = DockStyle.Fill,
                Margin = new Padding(0),
                TieuDe = "",
                DemKhung = DemKhungBang,   // TheBoGocF4 tự nhân DPI
                Padding = new Padding(Px(10, k) + gap),
                LuoiBang = luoi
            };
            cha.SuspendLayout();
            try
            {
                var vt = cha.GetPositionFromControl(luoi);
                cha.Controls.Remove(luoi);
                cha.Controls.Add(the, vt.Column, vt.Row);
                the.Controls.Add(luoi);
                luoi.Dock = DockStyle.Fill;
                luoi.Margin = new Padding(0);
                luoi.BorderStyle = BorderStyle.None;
            }
            finally
            {
                cha.ResumeLayout(true);
            }
            _ = new BoDinhDangLuoi(luoi, the, Px(CaoDongBang, k));   // lưới giữ tham chiếu qua các sự kiện
        }
        /// <summary>
        /// Áp màu/kiểu mới lên lưới và GIỮ nó sau khi Form3_9_ThiDua_TinhPhanLoaiThang định dạng lại lúc Load (CauHinhLuoiGiaoDien).
        /// Chỉ đụng tới phần trình bày, không đọc hay ghi dữ liệu của lưới.
        /// </summary>
        private sealed class BoDinhDangLuoi
        {
            private readonly DataGridView _luoi;
            private readonly TheBoGocF4 _the;
            private readonly int _caoDong;
            private bool _dangDap;        // chốt chống lặp: chính việc đặt màu cũng phát sự kiện đổi style
            private int _dongRo = -1;     // dòng đang bị rê chuột
            public BoDinhDangLuoi(DataGridView luoi, TheBoGocF4 the, int caoDong)
            {
                _luoi = luoi;
                _the = the;
                _caoDong = caoDong;
                if (_luoi is Krypton.Toolkit.KryptonDataGridView kg) StyleKrypton(kg);
                _luoi.ColumnHeadersDefaultCellStyleChanged += (_, _) => DapKieu();
                _luoi.DefaultCellStyleChanged += (_, _) => DapKieu();
                _luoi.ColumnHeadersHeightChanged += (_, _) => _the.Invalidate();
                _luoi.Layout += (_, _) => { if (!DaDungKieu()) DapKieu(); DatTyLeCot(); };
                _luoi.Paint += VeTieuDe;
                _luoi.CellMouseEnter += (_, e) => DatDongRo(e.RowIndex);
                _luoi.MouseLeave += (_, _) => DatDongRo(-1);
                _luoi.Scroll += (_, _) => DatDongRo(-1);
                _luoi.RowPostPaint += VeSauDong;
                DapKieu();
            }
            private void DapKieu()
            {
                if (_dangDap) return;
                _dangDap = true;
                try
                {
                    _luoi.BackgroundColor = Color.White;
                    _luoi.EnableHeadersVisualStyles = false;
                    _luoi.CellBorderStyle = DataGridViewCellBorderStyle.Single;
                    _luoi.GridColor = MauKeBang;
                    var h = _luoi.ColumnHeadersDefaultCellStyle;
                    h.BackColor = MauTieuDeBang;
                    h.ForeColor = MauChuTieuDeBang;
                    h.SelectionBackColor = MauTieuDeBang;
                    h.SelectionForeColor = MauChuTieuDeBang;
                    _luoi.DefaultCellStyle.ForeColor = MauChuBang;
                    _luoi.DefaultCellStyle.SelectionBackColor = MauChonDong;
                    _luoi.DefaultCellStyle.SelectionForeColor = MauChuChon;
                    _luoi.RowTemplate.Height = _caoDong;   // đặt SAU khi Form3_9_ThiDua_TinhPhanLoaiThang đặt 30, trước khi các dòng được tạo
                    _the.Invalidate();                     // dải tiêu đề của thẻ đọc màu này lúc vẽ
                }
                finally { _dangDap = false; }
            }
            // Form3_9_ThiDua_TinhPhanLoaiThang dựng cột lúc Load nhưng lưới chia đều bề rộng => họ tên bị cắt chữ; đặt lại tỷ lệ sau khi dựng xong
            private void DatTyLeCot()
            {
                if (_dangDap || _luoi.AutoSizeColumnsMode != DataGridViewAutoSizeColumnsMode.Fill) return;
                _dangDap = true;
                try
                {
                    foreach (var (ten, tyLe) in TyLeCot)
                        if (_luoi.Columns[ten] is { } cot && Math.Abs(cot.FillWeight - tyLe) > 0.5f)
                            cot.FillWeight = tyLe;
                }
                catch (Exception ex) { Debug.WriteLine("[Module_GiaoDien_3_9_ThiDua_TinhPhanLoaiThang.TyLeCot] " + ex.Message); }
                finally { _dangDap = false; }
            }
            private bool DaDungKieu() =>
                _luoi.ColumnHeadersDefaultCellStyle.BackColor == MauTieuDeBang &&
                _luoi.DefaultCellStyle.SelectionBackColor == MauChonDong &&
                _luoi.RowTemplate.Height == _caoDong;
            private static void StyleKrypton(Krypton.Toolkit.KryptonDataGridView k)
            {
                k.GridStyles.Style = Krypton.Toolkit.DataGridViewStyle.List;
                k.StateCommon.Background.Color1 = Color.White;
                k.StateCommon.HeaderColumn.Content.Color1 = MauChuTieuDeBang;
                k.StateCommon.DataCell.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.All;
                k.StateCommon.DataCell.Border.Color1 = MauKeBang;
                k.StateCommon.DataCell.Border.Width = 1;
                k.StateCommon.DataCell.Content.Color1 = MauChuBang;
                k.StateSelected.DataCell.Back.Color1 = MauChonDong;
                k.StateSelected.DataCell.Back.Color2 = MauChonDong;
                k.StateSelected.DataCell.Content.Color1 = MauChuChon;
                TieuDePhang(k.StateCommon.HeaderColumn.Back, k.StateCommon.HeaderColumn.Border);
                TieuDePhang(k.StateTracking.HeaderColumn.Back, k.StateTracking.HeaderColumn.Border);
                TieuDePhang(k.StatePressed.HeaderColumn.Back, k.StatePressed.HeaderColumn.Border);
            }
            private static void TieuDePhang(Krypton.Toolkit.PaletteBack back, Krypton.Toolkit.PaletteBorder vien)
                => Module_GiaoDienChung.TieuDeBangPhang(back, vien, MauTieuDeBang);
            // Vạch kẻ dọc giữa các cột tiêu đề + đường kẻ dưới hàng tiêu đề (vẽ chồng sau khi lưới tự vẽ xong)
            private void VeTieuDe(object? sender, PaintEventArgs e)
            {
                var g = _luoi;
                if (!g.ColumnHeadersVisible || e.ClipRectangle.Top >= g.ColumnHeadersHeight) return;
                try
                {
                    foreach (DataGridViewColumn c in g.Columns)
                    {
                        if (!c.Visible) continue;
                        var r = g.GetCellDisplayRectangle(c.Index, -1, false);
                        if (r.Width <= 0 || r.Height <= 0) continue;
                        e.Graphics.DrawLine(ButVachCot, r.Right - 1, r.Top, r.Right - 1, r.Bottom - 1);
                    }
                    int y = g.ColumnHeadersHeight - 1;
                    e.Graphics.DrawLine(ButVachCot, 0, y, g.ClientSize.Width, y);
                }
                catch (Exception ex) { Debug.WriteLine("[Module_GiaoDien_3_9_ThiDua_TinhPhanLoaiThang.TieuDe] " + ex.Message); }
            }
            private void DatDongRo(int dong)
            {
                if (dong == _dongRo) return;
                int cu = _dongRo;
                _dongRo = dong;
                if (cu >= 0 && cu < _luoi.RowCount) _luoi.InvalidateRow(cu);
                if (dong >= 0 && dong < _luoi.RowCount) _luoi.InvalidateRow(dong);
            }
            private void VeSauDong(object? sender, DataGridViewRowPostPaintEventArgs e)
            {
                try
                {
                    // CellPainting của Form3_9_ThiDua_TinhPhanLoaiThang tự vẽ cột STT / Họ tên mà bỏ đường kẻ => kẻ bù cho liền mạch với các cột khác
                    foreach (var ten in new[] { "STT", "HoVaTen" })
                    {
                        if (_luoi.Columns[ten] is not { Visible: true } cot) continue;
                        var r = _luoi.GetCellDisplayRectangle(cot.Index, e.RowIndex, false);
                        if (r.Width <= 0 || r.Height <= 0) continue;
                        e.Graphics.DrawLine(ButKeBang, r.Left, r.Bottom - 1, r.Right - 1, r.Bottom - 1);
                        e.Graphics.DrawLine(ButKeBang, r.Right - 1, r.Top, r.Right - 1, r.Bottom - 1);
                    }
                    // Hiệu ứng rê chuột theo dòng; dòng đang chọn giữ nguyên màu chọn
                    if (e.RowIndex != _dongRo) return;
                    if ((_luoi.Rows.GetRowState(e.RowIndex) & DataGridViewElementStates.Selected) != 0) return;
                    e.Graphics.FillRectangle(CoRoDong, e.RowBounds);
                }
                catch (Exception ex) { Debug.WriteLine("[Module_GiaoDien_3_9_ThiDua_TinhPhanLoaiThang.Dong] " + ex.Message); }
            }
        }
        // ===================== THANH TRẠNG THÁI =====================
        private static void DinhThanhTrangThai(Form f)
        {
            var ss = Tim<StatusStrip>(f, "statusStrip1");
            if (ss == null) return;
            ss.Renderer = new TrangThaiPhang();
            ss.BackColor = Color.White;
            ss.ForeColor = MauChuNhan;
            ss.SizingGrip = false;
            // Nhãn 1 = tổng quân số, nhãn 2..5 = Loại 1..4 (cùng tông màu chữ với màu tô dòng trên bảng)
            var mau = new[] { MauChuNhan, Color.FromArgb(21, 128, 61), Color.FromArgb(161, 98, 7), Color.FromArgb(185, 28, 28), Color.FromArgb(185, 28, 28) };
            for (int i = 0; i < mau.Length; i++)
            {
                var it = ss.Items.Find("toolStripStatusLabel" + (i + 1), false).FirstOrDefault();
                if (it != null) { it.Font = FontNhan; it.ForeColor = mau[i]; }
            }
            // Nhãn tổng quân số: hình minh họa người
            var tong = ss.Items.Find("toolStripStatusLabel1", false).FirstOrDefault();
            if (tong != null)
                tong.Image = Module_BieuTuongNut.VeMinhHoa("NguoiDung", ss.ImageScalingSize.Height);
        }
        /// <summary>
        /// Các nhãn xếp liền nhau từ mép TRÁI (Form3_9_ThiDua_TinhPhanLoaiThang mặc định giãn đều + căn giữa). Gọi sau CauHinhUI_StatusStrip;
        /// chỉ tác dụng khi giao diện web đang áp dụng.
        /// </summary>
        public static void CanTraiThanhTrangThai(StatusStrip ss)
        {
            if (ss.Renderer is not TrangThaiPhang) return;
            float k = Math.Max(1f, ss.DeviceDpi / 96f);
            ss.Padding = new Padding(Px(10, k), 0, 0, 0);
            foreach (var nhan in ss.Items.OfType<ToolStripStatusLabel>())
            {
                nhan.Spring = false;
                nhan.TextAlign = ContentAlignment.MiddleLeft;
                nhan.ImageAlign = ContentAlignment.MiddleLeft;
                nhan.Margin = new Padding(0, 3, Px(24, k), 2);
            }
        }
        private sealed class TrangThaiPhang : ToolStripProfessionalRenderer
        {
            public TrangThaiPhang() { RoundedEdges = false; }
            protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
            {
                using var b = new SolidBrush(Color.White);
                e.Graphics.FillRectangle(b, e.AffectedBounds);
            }
            protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
            {
                using var p = new Pen(MauVienTrangThai, 1f);
                e.Graphics.DrawLine(p, 0, 0, e.ToolStrip.Width, 0);
            }
        }
        // ===================== TIỆN ÍCH TRÌNH BÀY =====================
        private static void DinhNhan(Label? lb, float k, bool dauHang = false, int khe = 16)
        {
            if (lb == null) return;
            lb.Font = FontNhan;                       // bản gốc: chữ nghiêng xanh đậm
            lb.ForeColor = MauChuNhan;
            lb.AutoSize = true;
            lb.MaximumSize = Size.Empty;
            lb.TextAlign = ContentAlignment.MiddleLeft;
            lb.UseMnemonic = false;
            lb.Anchor = AnchorStyles.Left;
            lb.Margin = new Padding(dauHang ? 0 : Px(khe, k), 0, Px(khe / 2, k), 0);
        }
        private static void DinhNut(Form f, string ten, BoMauNut m, Size co, AnchorStyles neo)
        {
            var b = Tim<Krypton.Toolkit.KryptonButton>(f, ten);
            if (b == null) return;
            b.StateCommon.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            b.StateCommon.Border.Rounding = 8F;
            b.StateCommon.Border.Width = 1;
            b.StateCommon.Content.ShortText.Font = FontNut;
            b.StateCommon.Content.ShortText.Color1 = m.Chu;
            b.StateNormal.Back.Color1 = m.Nen; b.StateNormal.Back.Color2 = m.Nen;
            b.StateNormal.Border.Color1 = m.Vien; b.StateNormal.Border.Color2 = m.Vien;
            b.StateNormal.Content.ShortText.Color1 = m.Chu;
            b.StateTracking.Back.Color1 = m.Hover; b.StateTracking.Back.Color2 = m.Hover;
            b.StateTracking.Border.Color1 = m.Vien; b.StateTracking.Border.Color2 = m.Vien;
            b.StateTracking.Border.Rounding = 8F;
            b.StateTracking.Content.ShortText.Color1 = m.Chu;
            b.StatePressed.Back.Color1 = m.Down; b.StatePressed.Back.Color2 = m.Down;
            b.StatePressed.Border.Color1 = m.Vien; b.StatePressed.Border.Color2 = m.Vien;
            b.StatePressed.Content.ShortText.Color1 = m.Chu;
            foreach (var ov in new[] { b.OverrideFocus, b.OverrideDefault })
            {
                ov.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
                ov.Back.Color1 = m.Nen; ov.Back.Color2 = m.Nen;
                ov.Border.Color1 = m.Vien; ov.Border.Color2 = m.Vien;
                ov.Content.ShortText.Color1 = m.Chu;
            }
            // Nút bị khóa (đang tính toán): tím rất nhạt, chữ tím nhạt vẫn đọc được
            b.StateDisabled.Back.Color1 = Color.FromArgb(245, 243, 255); b.StateDisabled.Back.Color2 = Color.FromArgb(245, 243, 255);
            b.StateDisabled.Border.Color1 = Color.FromArgb(221, 214, 254); b.StateDisabled.Border.Color2 = Color.FromArgb(221, 214, 254);
            b.StateDisabled.Content.ShortText.Color1 = Color.FromArgb(167, 139, 250);
            b.Cursor = Cursors.Hand;
            b.Anchor = neo;
            b.Margin = new Padding(0);
            b.Size = co;
        }
    }
}

// ════════════════════ Phần gộp từ Module_QuyTacPhanLoai.cs (2026-12-09) ════════════════════
namespace PhanMemThiDua2026
{
    /// <summary>
    /// Quy tắc nghiệp vụ phân loại thi đua, TÁCH KHỎI FORM để dùng chung và kiểm thử tự động được
    /// (không phụ thuộc giao diện, CSDL hay khóa mã hóa: chỉ nhận chuỗi, trả chuỗi).
    /// </summary>
    internal static class Module_QuyTacPhanLoai
    {
        /// <summary>
        /// Phân loại THÁNG từ kết quả 4 tuần (chuyển nguyên văn từ Form3_9_ThiDua_TinhPhanLoaiThang.TinhLogicPhanLoaiMDK_Fast).
        /// Mỗi ô tuần lấy CHỮ SỐ ĐẦU TIÊN xuất hiện ("Loại 2" -> 2); ô rỗng / không có số 1-4 bị bỏ qua.
        /// <list type="bullet">
        /// <item>Không tuần nào hợp lệ                         => Loại 4</item>
        /// <item>≥ 2 tuần Loại 1, không có Loại 3 / Loại 4      => Loại 1</item>
        /// <item>≥ 2 tuần Loại 1-2, không có Loại 3 / Loại 4    => Loại 2</item>
        /// <item>≥ 2 tuần Loại 1-3, không có Loại 4             => Loại 3</item>
        /// <item>Còn lại                                        => Loại 4</item>
        /// </list>
        /// Chạy cho từng dòng của bảng lớn: không cấp phát bộ nhớ (không LINQ, không closure).
        /// </summary>
        public static string PhanLoaiThangTu4Tuan(string? tuan1, string? tuan2, string? tuan3, string? tuan4)
        {
            int l1 = 0, l2 = 0, l3 = 0, l4 = 0;
            Dem(tuan1, ref l1, ref l2, ref l3, ref l4);
            Dem(tuan2, ref l1, ref l2, ref l3, ref l4);
            Dem(tuan3, ref l1, ref l2, ref l3, ref l4);
            Dem(tuan4, ref l1, ref l2, ref l3, ref l4);
            int hopLe = l1 + l2 + l3 + l4;
            if (hopLe == 0) return Module_HeThong.Loai_4;
            if (l1 >= 2 && l3 == 0 && l4 == 0) return Module_HeThong.Loai_1;
            if ((l1 + l2) >= 2 && l3 == 0 && l4 == 0) return Module_HeThong.Loai_2;
            if ((l1 + l2 + l3) >= 2 && l4 == 0) return Module_HeThong.Loai_3;
            return Module_HeThong.Loai_4;
        }
        /// <summary>
        /// Lấy chữ số ĐẦU TIÊN (char.IsDigit, như bản gốc dùng FirstOrDefault(char.IsDigit)) và cộng vào bộ đếm tương ứng.
        /// Chữ số đầu tiên không thuộc 1-4 (vd "0", "5") => ô đó không được tính, giống bản gốc.
        /// </summary>
        private static void Dem(string? s, ref int l1, ref int l2, ref int l3, ref int l4)
        {
            if (string.IsNullOrWhiteSpace(s)) return;
            foreach (char c in s)
            {
                if (!char.IsDigit(c)) continue;
                switch (c)
                {
                    case '1': l1++; break;
                    case '2': l2++; break;
                    case '3': l3++; break;
                    case '4': l4++; break;
                }
                return;   // chỉ xét chữ số đầu tiên
            }
        }
    }
}
