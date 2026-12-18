// TÓM TẮT MODULE Module_GiaoDien_3_3_ThiDua_TapThe (tự sinh bằng công cụ quét Roslyn E:\25. TomTatModule, không sửa tay, chạy lại công cụ để cập nhật)
// Khai báo: Module_GiaoDien_3_3_ThiDua_TapThe (static class)
// Được dùng ở 2 tệp: 1 form, 1 module.
//    Các form gọi: Form3_3_ThiDua_TapThe
//    Các module gọi: Module_GiaoDien_3_5_ThiDua_TapTheNamCu
//
// 1. Hàm ApDung được gọi ở 1 tệp:
//    - Form3_3_ThiDua_TapThe, trong hàm: khởi tạo
//
// 2. Hàm BatDoubleBuffer được gọi ở 1 tệp:
//    - Module_GiaoDien_3_5_ThiDua_TapTheNamCu, trong hàm: ApDung
//
// 3. Hàm BoTronCacCombo được gọi ở 1 tệp:
//    - Module_GiaoDien_3_5_ThiDua_TapTheNamCu, trong hàm: ApDung
//
// 4. Hàm BocLuoi được gọi ở 1 tệp:
//    - Module_GiaoDien_3_5_ThiDua_TapTheNamCu, trong hàm: ApDung
//
// 5. Hàm CaoHangTheDuoi được gọi ở 1 tệp:
//    - Module_GiaoDien_3_5_ThiDua_TapTheNamCu, trong hàm: DinhBoCuc
//
// 6. Hàm DinhNhan được gọi ở 1 tệp:
//    - Module_GiaoDien_3_5_ThiDua_TapTheNamCu, trong hàm: DinhTheCapNhat, DinhTheChonNam
//
// 7. Hàm DinhThanhTrangThai được gọi ở 1 tệp:
//    - Module_GiaoDien_3_5_ThiDua_TapTheNamCu, trong hàm: ApDung
//
// 8. Hàm KieuCombo được gọi ở 1 tệp:
//    - Module_GiaoDien_3_5_ThiDua_TapTheNamCu, trong hàm: DinhTheCapNhat, DinhTheChonNam
//
// 9. Biến NutDo được dùng ở 1 tệp:
//    - Module_GiaoDien_3_5_ThiDua_TapTheNamCu, trong hàm: DinhTheDieuHuong
//
// 10. Biến NutTim được dùng ở 1 tệp:
//    - Module_GiaoDien_3_5_ThiDua_TapTheNamCu, trong hàm: DinhTheDieuHuong
//
// 11. Biến NutTimDam được dùng ở 1 tệp:
//    - Module_GiaoDien_3_5_ThiDua_TapTheNamCu, trong hàm: DinhTheCapNhat, DinhTheChonNam
//
// 12. Hàm NutTrongO được gọi ở 1 tệp:
//    - Module_GiaoDien_3_5_ThiDua_TapTheNamCu, trong hàm: DinhTheCapNhat, DinhTheChonNam, DinhTheDieuHuong
//
// 13. Hàm Px được gọi ở 1 tệp:
//    - Module_GiaoDien_3_5_ThiDua_TapTheNamCu, trong hàm: DinhBoCuc, DinhTheCapNhat, DinhTheChonNam
//
// 14. Hàm ThayGroupBoxBangThe được gọi ở 1 tệp:
//    - Module_GiaoDien_3_5_ThiDua_TapTheNamCu, trong hàm: BocCacThe
// HẾT TÓM TẮT MODULE Module_GiaoDien_3_3_ThiDua_TapThe
using System.Diagnostics;
using Color = System.Drawing.Color;
using Font = System.Drawing.Font;
using static PhanMemThiDua2026.Module_GiaoDienChung;
namespace PhanMemThiDua2026
{
    // =====================================================================================
    //  GIAO DIỆN "KIỂU TRANG WEB" CHO Form3_3_ThiDua_TapThe — CHỈ TRÌNH BÀY, KHÔNG CÓ LOGIC NGHIỆP VỤ
    //  Cùng ngôn ngữ thiết kế với Form1_6_HeThong_TrangChu / Form3_2_ThiDua_CaNhan / Form4_2_KhenThuong_CaNhan: nền trang xám nhạt, thẻ trắng bo góc, combo bo tròn,
    //  nút theme tím nhạt (nút "Xóa tất cả" màu đỏ nhạt), bảng có khung bo tròn + tiêu đề tím nhạt có vạch phân cách cột.
    //
    //  KHÔNG ĐỔI CODE GỐC: Form3_3_ThiDua_TapThe chỉ thêm đúng 1 dòng ở CUỐI constructor (sau InitToolTips();):
    //        Module_GiaoDien_3_3_ThiDua_TapThe.ApDung(this);
    //  - Không sửa Designer, không đổi tên/kiểu/sự kiện của control nào; tìm control theo Name.
    //  - Tiêu đề thẻ "1. Cập nhật phân loại/danh hiệu thi đua <tên đơn vị>" do code gốc đổi động (CapNhatTieuDeGroupBox):
    //    GroupBox gốc được giữ lại (không hiển thị) và thẻ mới tự cập nhật theo mỗi khi chữ của nó thay đổi.
    //  - Code gốc chỉnh lưới SAU khi nạp dữ liệu (chiều cao tiêu đề 82, dòng 62, cột Fill); helper không đụng tới các thông số đó,
    //    chỉ áp lại màu tiêu đề/đường kẻ khi cần.
    //  - Dùng lại TheBoGocF4 và OComboWebF4 trong Module_GiaoDien_1_6_HeThong_TrangChu.cs (file đó phải còn trong project).
    //  - Mọi bước bọc try/catch: lỗi trình bày không bao giờ làm form không mở được.
    // =====================================================================================
    internal static class Module_GiaoDien_3_3_ThiDua_TapThe
    {
        // ===================== TÙY CHỌN =====================
        private const int DemKhungBang = 5;   // khoảng đệm giữa khung bo tròn và bảng
        private const int CaoHangThe = 96;    // chiều cao hàng 2 thẻ phía dưới (px thiết kế, được nhân theo DPI)
        // ===================== BẢNG MÀU =====================
        private static readonly Color MauNen = Color.FromArgb(244, 246, 250);
        private static readonly Color MauChuNhan = Color.FromArgb(71, 85, 105);
        private static readonly Color MauChuDuLieu = Color.FromArgb(30, 41, 59);
        private static readonly Color MauVienThe = Color.FromArgb(226, 232, 240);
        private static readonly Color MauTieuDeBang = Color.FromArgb(238, 232, 255);
        private static readonly Color MauChuTieuDeBang = Color.FromArgb(91, 33, 182);
        private static readonly Color MauVachCot = Color.FromArgb(208, 198, 247);
        private static readonly Color MauKeBang = Color.FromArgb(235, 238, 243);
        private static readonly Color MauDongChon = Color.FromArgb(245, 241, 255);
        private static readonly Pen ButVachCot = new Pen(MauVachCot, 1f);
        private static readonly Font FontNhan = new Font(Module_HeThong.TenFontHeThong, 9.5F, FontStyle.Regular, GraphicsUnit.Point);
        private static readonly Font FontO = new Font(Module_HeThong.TenFontHeThong, 10F, FontStyle.Regular, GraphicsUnit.Point);
        private static readonly Font FontNut = new Font(Module_HeThong.TenFontHeThongDam, 9.5F, FontStyle.Regular, GraphicsUnit.Point);
        // Các hàm/màu internal bên dưới được Form3_5_ThiDua_TapTheNamCu (năm cũ) dùng chung để 2 trang trông như một
        internal readonly record struct BoMauNut(Color Nen, Color Hover, Color Down, Color Vien, Color Chu);
        internal static readonly BoMauNut NutTim = new(
            Color.FromArgb(237, 233, 254), Color.FromArgb(221, 214, 254), Color.FromArgb(196, 181, 253),
            Color.FromArgb(196, 181, 253), Color.FromArgb(109, 40, 217));
        internal static readonly BoMauNut NutTimDam = new(
            Color.FromArgb(221, 214, 254), Color.FromArgb(196, 181, 253), Color.FromArgb(167, 139, 250),
            Color.FromArgb(167, 139, 250), Color.FromArgb(91, 33, 182));
        internal static readonly BoMauNut NutDo = new(
            Color.FromArgb(254, 242, 242), Color.FromArgb(254, 226, 226), Color.FromArgb(254, 202, 202),
            Color.FromArgb(252, 165, 165), Color.FromArgb(185, 28, 28));
        // ===================== ĐIỂM VÀO =====================
        public static void ApDung(Form f)
        {
            // Tạm dừng dàn trang CẢ CÂY control: các khung con chỉ dàn 1 lượt lúc xong, không dàn lại sau từng lần gán lề / phông
            Module_TamDungBoCuc.ChayKhongDanTrang(f, () =>
            {
                f.BackColor = MauNen;
                An(() => BatDoubleBuffer(f), "DoubleBuffer");
                An(() => DinhBoCuc(f), "BoCuc");
                An(() => BocCacThe(f), "CacThe");
                An(() => DinhTheCapNhat(f), "TheCapNhat");
                An(() => DinhTheDieuHuong(f), "TheDieuHuong");
                An(() => BoTronCacCombo(f), "Combo");
                An(() => BocLuoi(f), "Luoi");
                An(() => DinhThanhTrangThai(f), "TrangThai");
            });
        }
        private static void An(Action viec, string ten)
        {
            try { viec(); }
            catch (Exception ex) { Debug.WriteLine($"[Module_GiaoDien_3_3_ThiDua_TapThe.{ten}] {ex.Message}"); }
        }
        private static T? Tim<T>(Control goc, string ten) where T : Control
            => goc.Controls.Find(ten, true).OfType<T>().FirstOrDefault();
        internal static int Px(Control c, int v) => (int)Math.Round(v * c.DeviceDpi / 96f);
        /// <summary>Chiều cao hàng thẻ phía dưới (đã nhân DPI) — trang năm cũ dùng đúng số này cho thẳng hàng.</summary>
        internal static int CaoHangTheDuoi(Control c) => Px(c, CaoHangThe);
        // TableLayoutPanel không bật DoubleBuffered mặc định -> chớp nháy khi co giãn; bật 1 lần bằng reflection
        private static void BatDoubleBuffer(Form f) => BatDoubleBuffer(f, "tableLayoutPanel1", "tableLayoutPanel2", "tableLayoutPanel3", "tableLayoutPanel4");
        internal static void BatDoubleBuffer(Form f, params string[] cacBang)
        {
            foreach (var ten in cacBang)
                Module_HeThong.BatDoubleBuffer(Tim<Control>(f, ten));
        }
        // ===================== BỐ CỤC TỔNG =====================
        // Trên: thẻ bảng (co giãn)  |  Dưới: 2 thẻ cạnh nhau (cao cố định)
        private static void DinhBoCuc(Form f)
        {
            var t1 = Tim<TableLayoutPanel>(f, "tableLayoutPanel1");
            if (t1 != null)
            {
                t1.BackColor = MauNen;
                t1.Margin = new Padding(0);
                t1.Padding = new Padding(12, 10, 12, 6);
                t1.RowStyles.Clear();
                t1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
                t1.RowStyles.Add(new RowStyle(SizeType.Absolute, Px(f, CaoHangThe)));
            }
            var t2 = Tim<TableLayoutPanel>(f, "tableLayoutPanel2");
            if (t2 != null)
            {
                t2.BackColor = MauNen;
                t2.Margin = new Padding(0);
                t2.ColumnStyles.Clear();   // bản gốc còn dư 6 cột Absolute 20 không có control
                t2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));
                t2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            }
        }
        // ===================== THẺ =====================
        private static void BocCacThe(Form f)
        {
            var gb1 = Tim<GroupBox>(f, "groupBox1");
            if (gb1 != null) ThayGroupBoxBangThe(gb1, new Padding(0, 6, 6, 0));
            var gb2 = Tim<GroupBox>(f, "groupBox2");
            if (gb2 != null) ThayGroupBoxBangThe(gb2, new Padding(6, 6, 0, 0));
        }
        /// <summary>
        /// Thay GroupBox bằng TheBoGocF4 cùng vị trí, chuyển nguyên các control con sang thẻ.
        /// GroupBox KHÔNG bị hủy: code gốc còn gán groupBox1.Text (tên đơn vị) -> theo dõi TextChanged để thẻ hiện đúng chữ mới.
        /// </summary>
        internal static void ThayGroupBoxBangThe(GroupBox gb, Padding margin)
        {
            var cha = gb.Parent;
            if (cha == null) return;
            var the = new TheBoGocF4
            {
                Name = "the_" + gb.Name,
                Dock = DockStyle.Fill,
                Margin = margin,
                TieuDe = gb.Text,
                Padding = new Padding(12, 36, 12, 8)
            };
            gb.TextChanged += (_, _) =>
            {
                if (the.IsDisposed) return;
                the.TieuDe = gb.Text;
                the.Invalidate();
            };
            cha.SuspendLayout();
            the.SuspendLayout();
            try
            {
                var con = gb.Controls.Cast<Control>().ToArray();
                if (cha is TableLayoutPanel tlp)
                {
                    var vt = tlp.GetPositionFromControl(gb);
                    tlp.Controls.Remove(gb);
                    tlp.Controls.Add(the, vt.Column, vt.Row);
                }
                else
                {
                    cha.Controls.Remove(gb);
                    cha.Controls.Add(the);
                }
                foreach (var c in con)
                {
                    gb.Controls.Remove(c);
                    c.Dock = DockStyle.Fill;
                    the.Controls.Add(c);
                }
            }
            finally
            {
                the.ResumeLayout(false);
                cha.ResumeLayout(true);
            }
        }
        // ===================== THẺ 1: CẬP NHẬT PHÂN LOẠI =====================
        private static void DinhTheCapNhat(Form f)
        {
            // Đơn vị | combo đơn vị | Kỳ | combo kỳ | Loại | combo loại | nút Cập nhật
            var t3 = Tim<TableLayoutPanel>(f, "tableLayoutPanel3");
            if (t3 != null)
            {
                t3.Margin = new Padding(0);
                t3.ColumnStyles.Clear();
                t3.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));          // 0 Đơn vị
                t3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));      // 1 combo đơn vị
                t3.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));          // 2 Kỳ
                t3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33F));      // 3 combo kỳ
                t3.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));          // 4 Loại
                t3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));      // 5 combo loại
                t3.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, Px(f, 130)));   // 6 nút Cập nhật
            }
            DinhNhan(Tim<Label>(f, "label_DonVi"), dauHang: true);      // Đơn vị
            DinhNhan(Tim<Label>(f, "label_DuongDan"));                  // Kỳ
            DinhNhan(Tim<Label>(f, "label1"));                          // Loại
            foreach (var ten in new[] { "comboBox_ChonDonVi", "comboBox1_ChonThangCanXuat", "comboBox1_ChonLoai" })
            {
                var cb = Tim<ComboBox>(f, ten);
                if (cb == null) continue;
                cb.Font = FontO;                         // đặt TRƯỚC khi gắn ô bo tròn (nó chép font của ComboBox)
                cb.Anchor = AnchorStyles.Left | AnchorStyles.Right;
                cb.Margin = new Padding(0);
            }
            NutTrongO(f, "kryptonButton1_CapNhat", NutTimDam, new Padding(14, 0, 0, 0));
        }
        // ===================== THẺ 2: LỆNH ĐIỀU HƯỚNG =====================
        private static void DinhTheDieuHuong(Form f)
        {
            var t4 = Tim<TableLayoutPanel>(f, "tableLayoutPanel4");
            if (t4 != null)
            {
                t4.Margin = new Padding(0);
                t4.ColumnStyles.Clear();
                t4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
                t4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            }
            NutTrongO(f, "kryptonButton1_XoaTatCaDataPhanLoaiTapThe", NutDo, new Padding(0, 0, 6, 0));   // Xóa tất cả
            NutTrongO(f, "kryptonButton_XuatTepExcel", NutTim, new Padding(6, 0, 0, 0));                   // Xuất tệp excel
        }
        // ===================== COMBO BO TRÒN =====================
        internal static void BoTronCacCombo(Form f)
        {
            foreach (var cb in TatCa<ComboBox>(f).ToList())
                if (cb.GetType() == typeof(ComboBox))
                    OComboWebF4.Gan(cb);
        }
        /// <summary>Font chữ ô combo của trang (đặt TRƯỚC BoTronCacCombo: ô bo tròn chép font của ComboBox).</summary>
        internal static void KieuCombo(ComboBox? cb)
        {
            if (cb == null) return;
            cb.Font = FontO;
            cb.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cb.Margin = new Padding(0);
        }
        // ===================== LƯỚI =====================
        private static void BocLuoi(Form f) => BocLuoi(f, "Bảng thống kê phân loại thi đua tập thể");
        internal static void BocLuoi(Form f, string tieuDe)
        {
            var luoi = Tim<DataGridView>(f, "kryptonDataGridView1");
            if (luoi == null || luoi.Parent is not Control cha) return;
            luoi.BorderStyle = BorderStyle.None;
            luoi.Margin = new Padding(0);
            luoi.RowHeadersVisible = false;    // cột đầu đã là tên đơn vị: cột tiêu đề dòng trống là thừa
            var the = new TheBoGocF4
            {
                Name = "the_kryptonDataGridView1",
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 0, 6),
                TieuDe = tieuDe,
                DemKhung = DemKhungBang,
                Padding = new Padding(12 + DemKhungBang, 36 + DemKhungBang, 12 + DemKhungBang, 10 + DemKhungBang),
                LuoiBang = luoi
            };
            cha.SuspendLayout();
            try
            {
                if (cha is TableLayoutPanel tlp)
                {
                    var vt = tlp.GetPositionFromControl(luoi);
                    tlp.Controls.Remove(luoi);
                    tlp.Controls.Add(the, vt.Column, vt.Row);
                }
                else
                {
                    cha.Controls.Remove(luoi);
                    cha.Controls.Add(the);
                }
                the.Controls.Add(luoi);
                luoi.Dock = DockStyle.Fill;
            }
            finally
            {
                cha.ResumeLayout(true);
            }
            _ = new BoDinhDangLuoi(f, luoi, the);
        }
        private sealed class BoDinhDangLuoi
        {
            private readonly DataGridView _luoi;
            private readonly Krypton.Toolkit.KryptonDataGridView? _k;
            private readonly TheBoGocF4 _the;
            private bool _dangDap;
            public BoDinhDangLuoi(Form f, DataGridView luoi, TheBoGocF4 the)
            {
                _luoi = luoi;
                _k = luoi as Krypton.Toolkit.KryptonDataGridView;
                _the = the;
                // Nạp lại dữ liệu (DataSource mới) có thể làm Krypton áp lại palette -> kiểm tra rẻ rồi áp lại nếu cần
                _luoi.ColumnAdded += (_, _) => { if (!DaDungKieu()) DapKieu(); };
                _luoi.Layout += (_, _) => { if (!DaDungKieu()) DapKieu(); };
                _luoi.DataBindingComplete += (_, _) => { if (!DaDungKieu()) DapKieu(); };
                f.Shown += (_, _) => { if (!DaDungKieu()) DapKieu(); };
                _luoi.ColumnHeadersHeightChanged += (_, _) => _the.Invalidate();
                // Vẽ chồng SAU khi lưới tự vẽ xong => không can thiệp cách lưới xếp chữ tiêu đề
                _luoi.Paint += VeTieuDe;
                DapKieu();
            }
            private void DapKieu()
            {
                if (_dangDap || _k == null) return;
                _dangDap = true;
                try
                {
                    StyleKrypton(_k);
                    _the.Invalidate();
                }
                finally { _dangDap = false; }
            }
            private bool DaDungKieu() => _k != null && _k.StateCommon.HeaderColumn.Back.Color1 == MauTieuDeBang;
            private static void StyleKrypton(Krypton.Toolkit.KryptonDataGridView k)
            {
                k.StateCommon.Background.Color1 = Color.White;
                k.StateCommon.DataCell.Back.Color1 = Color.White;
                k.StateCommon.DataCell.Content.Color1 = MauChuDuLieu;
                k.StateCommon.DataCell.Border.Color1 = MauKeBang;
                k.StateCommon.HeaderColumn.Content.Color1 = MauChuTieuDeBang;
                k.StateSelected.DataCell.Back.Color1 = MauDongChon;
                k.StateSelected.DataCell.Back.Color2 = MauDongChon;
                k.StateSelected.DataCell.Content.Color1 = MauChuTieuDeBang;
                TieuDePhang(k.StateCommon.HeaderColumn.Back, k.StateCommon.HeaderColumn.Border);
                TieuDePhang(k.StateTracking.HeaderColumn.Back, k.StateTracking.HeaderColumn.Border);
                TieuDePhang(k.StatePressed.HeaderColumn.Back, k.StatePressed.HeaderColumn.Border);
            }
            private static void TieuDePhang(Krypton.Toolkit.PaletteBack back, Krypton.Toolkit.PaletteBorder vien)
                => Module_GiaoDienChung.TieuDeBangPhang(back, vien, MauTieuDeBang);
            // Vạch kẻ dọc giữa các cột tiêu đề + đường kẻ dưới hàng tiêu đề
            private void VeTieuDe(object? sender, PaintEventArgs e)
            {
                var g = _luoi;
                if (!g.ColumnHeadersVisible || e.ClipRectangle.Top >= g.ColumnHeadersHeight) return;
                try
                {
                    var gr = e.Graphics;
                    foreach (DataGridViewColumn c in g.Columns)
                    {
                        if (!c.Visible) continue;
                        var r = g.GetCellDisplayRectangle(c.Index, -1, false);
                        if (r.Width <= 0 || r.Height <= 0) continue;
                        gr.DrawLine(ButVachCot, r.Right - 1, r.Top, r.Right - 1, r.Bottom - 1);
                    }
                    int y = g.ColumnHeadersHeight - 1;
                    gr.DrawLine(ButVachCot, 0, y, g.ClientSize.Width, y);
                }
                catch (Exception ex)
                {
                    Debug.WriteLine("[Module_GiaoDien_3_3_ThiDua_TapThe.TieuDe] " + ex.Message);
                }
            }
        }
        // ===================== THANH TRẠNG THÁI (ToolStrip) =====================
        // toolStripLabel1: code gốc tự đổi màu chữ theo trạng thái kết nối (xanh/đỏ) -> chỉ đổi font
        private static void DinhThanhTrangThai(Form f) => DinhThanhTrangThai(f, "toolStrip1", "toolStripLabel1");
        /// <summary>Thanh trạng thái phẳng nền trắng; mọi nhãn đổi font + màu chữ (trừ nhãn giữ màu do code gốc tô).</summary>
        internal static void DinhThanhTrangThai(Form f, string tenThanh, string? nhanGiuMau = null)
        {
            var ts = Tim<ToolStrip>(f, tenThanh);
            if (ts == null) return;
            ts.Renderer = new TrangThaiPhang();
            ts.BackColor = Color.White;
            ts.GripStyle = ToolStripGripStyle.Hidden;
            ts.Padding = new Padding(10, 0, 10, 0);
            if (ts is StatusStrip ss) ss.SizingGrip = false;
            foreach (ToolStripItem it in ts.Items)
            {
                it.Font = FontNhan;
                if (it.Name != nhanGiuMau) it.ForeColor = MauChuNhan;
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
                using var p = new Pen(MauVienThe, 1f);
                e.Graphics.DrawLine(p, 0, 0, e.ToolStrip.Width, 0);
            }
        }
        // ===================== TIỆN ÍCH TRÌNH BÀY =====================
        internal static void DinhNhan(Label? lb, bool dauHang = false)
        {
            if (lb == null) return;
            lb.Font = FontNhan;                       // bản gốc: chữ nghiêng đỏ
            lb.ForeColor = MauChuNhan;
            lb.AutoSize = true;
            lb.MaximumSize = Size.Empty;              // không giới hạn bề rộng => không rớt dòng
            lb.TextAlign = ContentAlignment.MiddleLeft;
            lb.UseMnemonic = false;
            lb.Anchor = AnchorStyles.Left;
            lb.Margin = new Padding(dauHang ? 0 : 16, 0, 8, 0);
        }
        internal static void NutTrongO(Form f, string ten, BoMauNut m, Padding margin)
        {
            var b = Tim<Krypton.Toolkit.KryptonButton>(f, ten);
            if (b == null) return;
            KieuNut(b, m);
            b.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            b.Margin = margin;
            b.Height = 34;
        }
        private static void KieuNut(Krypton.Toolkit.KryptonButton b, BoMauNut m)
        {
            Module_GiaoDienChung.KieuNutBoTron(b, (m.Nen, m.Hover, m.Down, m.Vien, m.Chu), FontNut);
            b.Cursor = Cursors.Hand;
        }
    }
}