// TÓM TẮT MODULE Module_GiaoDien_3_2_ThiDua_CaNhan (tự sinh bằng công cụ quét Roslyn E:\25. TomTatModule, không sửa tay, chạy lại công cụ để cập nhật)
// Khai báo: Module_GiaoDien_3_2_ThiDua_CaNhan (static class), Module_VanTayDuLieu (static class)
// Được dùng ở 1 tệp: 1 form.
//    Các form gọi: Form3_2_ThiDua_CaNhan
//
// 1. Hàm ApDung được gọi ở 1 tệp:
//    - Form3_2_ThiDua_CaNhan, trong hàm: khởi tạo
//
// 2. Hàm Module_VanTayDuLieu.CuaTruyVan được gọi ở 1 tệp:
//    - Form3_2_ThiDua_CaNhan, trong hàm: TinhVanTay
//
// 3. Hàm Module_VanTayDuLieu.Tron được gọi ở 1 tệp:
//    - Form3_2_ThiDua_CaNhan, trong hàm: TinhVanTay
//
// 4. Hàm Module_VanTayDuLieu.TronChuoi được gọi ở 1 tệp:
//    - Form3_2_ThiDua_CaNhan, trong hàm: TinhVanTay
// HẾT TÓM TẮT MODULE Module_GiaoDien_3_2_ThiDua_CaNhan
using System.Diagnostics;
using Color = System.Drawing.Color;
using Font = System.Drawing.Font;
using static PhanMemThiDua2026.Module_GiaoDienChung;
using Microsoft.Data.Sqlite;
using SQLitePCL;
using System.Runtime.InteropServices;
namespace PhanMemThiDua2026
{
    // =====================================================================================
    //  GIAO DIỆN "KIỂU TRANG WEB" CHO Form3_2_ThiDua_CaNhan — CHỈ TRÌNH BÀY, KHÔNG CÓ LOGIC NGHIỆP VỤ
    //  Cùng ngôn ngữ thiết kế với Form1_6_HeThong_TrangChu / Form1_9_HeThong_NhatKy / Form1_8_HeThong_TaiKhoanDaDangKy / Form5_2_BaNhat_QuanLy / Form5_3_BaNhat_SoVang: nền trang xám nhạt, thẻ trắng bo góc + thanh nhấn
    //  ở tiêu đề, combo bo tròn, nút theme tím nhạt, bảng có khung bo tròn liền mạch + tiêu đề tím nhạt có vạch phân cách cột.
    //
    //  KHÔNG ĐỔI CODE GỐC: Form3_2_ThiDua_CaNhan chỉ thêm đúng 1 dòng trong constructor, ngay sau InitializeComponent() và TRƯỚC dòng chụp
    //  _mauChuTrangThai:
    //        Module_GiaoDien_3_2_ThiDua_CaNhan.ApDung(this);
    //  - Không sửa Designer, không đổi tên/kiểu/sự kiện của control nào; tìm control theo Name.
    //  - Code gốc định dạng lưới LÚC CHẠY (DinhDangKhungLuoi tạo lại style tiêu đề/dòng khi dựng cột). Lớp BoDinhDangLuoi
    //    không sửa hàm đó mà lắng nghe các sự kiện đổi style của lưới và áp lại màu ngay sau đó (có chốt chống lặp).
    //    Độ rộng cột, chiều cao tiêu đề (85px), font, màu nhấn từng cột (Tổng loại, Tuần/Tháng...) vẫn do code gốc quyết định.
    //  - Dùng lại lớp thẻ TheBoGocF4 và ô combo bo tròn OComboWebF4 trong Module_GiaoDien_1_6_HeThong_TrangChu.cs (file đó phải còn trong project).
    //  - Mọi bước bọc try/catch: lỗi trình bày không bao giờ làm form không mở được.
    //  - Muốn đổi diện mạo: chỉnh khối "BẢNG MÀU" và "TÙY CHỌN" ngay bên dưới.
    // =====================================================================================
    internal static class Module_GiaoDien_3_2_ThiDua_CaNhan
    {
        // ===================== TÙY CHỌN =====================
        // true = khung bảng có dòng tiêu đề "3. Bảng thống kê kết quả thi đua"; false = khung gọn, tiêu đề cột sát mép như lưới Form5_2_BaNhat_QuanLy/44
        private const bool HienTieuDeBang = false;
        // true = dòng dưới con trỏ chuột được tô nhẹ (kiểu bảng trên web)
        private const bool HieuUngRoDong = true;
        private const int CaoHangThe = 78;          // chiều cao hàng thẻ phía trên (Tìm kiếm | Khối điều khiển)
        private const int RongTheDieuKhien = 304;   // chiều rộng cố định của thẻ "Khối điều khiển"
        private const int RongToiThieu = 880, CaoToiThieu = 400;   // trang nhỏ hơn => hiện thanh cuộn thay vì cắt ô/nút
        private const int CaoDongBang = 36;         // chiều cao dòng dữ liệu (bản gốc 32; 36 như lưới Form5_2_BaNhat_QuanLy/44)
        private const int DemKhungBang = 5;         // khoảng đệm giữa khung bo tròn và bảng (px thiết kế)
        // ===================== BẢNG MÀU =====================
        // --- Trang và chữ ---
        private static readonly Color MauNen = Color.FromArgb(244, 246, 250);          // nền trang
        private static readonly Color MauChuNhan = Color.FromArgb(71, 85, 105);        // nhãn, chữ thanh trạng thái
        private static readonly Color MauVienO = Color.FromArgb(203, 213, 225);        // viền ô nhập
        private static readonly Color MauVienChon = Color.FromArgb(139, 92, 246);      // viền ô nhập khi đang gõ
        private static readonly Color MauVienTrangThai = Color.FromArgb(226, 232, 240);
        // --- Bảng ---
        private static readonly Color MauTieuDeBang = Color.FromArgb(238, 232, 255);   // nền tiêu đề cột
        private static readonly Color MauChuTieuDeBang = Color.FromArgb(91, 33, 182);  // chữ tiêu đề cột
        private static readonly Color MauVachCot = Color.FromArgb(208, 198, 247);      // vạch phân cách cột tiêu đề (tím nhạt)
        private static readonly Color MauNenHangSTT = Color.FromArgb(250, 248, 255);   // nền cột số thứ tự
        private static readonly Color MauChuSTT = Color.FromArgb(100, 116, 139);       // số thứ tự
        private static readonly Color MauChuBang = Color.FromArgb(51, 65, 85);         // chữ nội dung ô
        private static readonly Color MauKeBang = Color.FromArgb(235, 238, 243);       // đường kẻ giữa các dòng
        private static readonly Color MauChonDong = Color.FromArgb(239, 246, 255);     // nền dòng đang chọn
        private static readonly Color MauChuChon = Color.FromArgb(29, 78, 216);        // chữ dòng đang chọn
        private static readonly Color MauRoDong = Color.FromArgb(22, 109, 40, 217);    // lớp phủ mờ khi rê chuột qua dòng (có alpha)
        // --- Công cụ vẽ dùng chung (tạo 1 lần cho cả chương trình) ---
        private static readonly Pen ButVachCot = new Pen(MauVachCot, 1f);
        private static readonly SolidBrush CoRoDong = new SolidBrush(MauRoDong);
        private static readonly Font FontNhan = new Font(Module_HeThong.TenFontHeThong, 9F, FontStyle.Regular, GraphicsUnit.Point);
        private static readonly Font FontO = new Font(Module_HeThong.TenFontHeThong, 10F, FontStyle.Regular, GraphicsUnit.Point);
        private static readonly Font FontNut = new Font(Module_HeThong.TenFontHeThongDam, 9F, FontStyle.Regular, GraphicsUnit.Point);
        // Bộ màu một nút: nền thường / rê chuột / nhấn / viền / chữ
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
            // Không để các khung con tự dàn trang lại sau từng thay đổi: bố cục chỉ dàn 1 lần lúc kết thúc
            Module_TamDungBoCuc.ChayKhongDanTrang(f, () =>
            {
                f.BackColor = MauNen;
                An(() => DinhBoCuc(f), "BoCuc");
                An(() => BocCacThe(f), "CacThe");
                An(() => DinhBoLoc(f), "BoLoc");
                An(() => DinhKhoiDieuKhien(f), "KhoiDieuKhien");
                An(() => BoTronCacCombo(f), "Combo");
                An(() => BocLuoi(f), "Luoi");
                An(() => DinhThanhTrangThai(f), "TrangThai");
                An(() => Module_BoCucThichUng.LeTheTheoDpi(f), "LeThe");
                An(() => Module_BoCucThichUng.CuonKhiQuaNho(f, RongToiThieu, CaoToiThieu), "Cuon");
            });
        }
        private static void An(Action viec, string ten)
        {
            try { viec(); }
            catch (Exception ex) { Debug.WriteLine($"[Module_GiaoDien_3_2_ThiDua_CaNhan.{ten}] {ex.Message}"); }
        }
        private static T? Tim<T>(Control goc, string ten) where T : Control
            => goc.Controls.Find(ten, true).OfType<T>().FirstOrDefault();
        // ===================== BỐ CỤC TỔNG =====================
        private static void DinhBoCuc(Form f)
        {
            // Hàng 0 = nội dung (ăn hết), hàng 1 = thanh trạng thái cao cố định (bản gốc chia 96% / 4% nên cao thấp theo cửa sổ)
            var goc = Tim<TableLayoutPanel>(f, "tableLayoutPanel1");
            if (goc != null)
            {
                goc.BackColor = MauNen;
                goc.Padding = new Padding(12, 10, 12, 4);
                goc.RowStyles.Clear();
                goc.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
                goc.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            }
            // splitContainer1: hàng thẻ phía trên | thẻ bảng
            var sc1 = Tim<SplitContainer>(f, "splitContainer1");
            if (sc1 != null)
            {
                KhoaChiaVung(sc1, FixedPanel.Panel1);
                try { sc1.SplitterDistance = CaoHangThe; } catch (ArgumentException) { }
            }
            // splitContainer2: thẻ Tìm kiếm (co giãn) | thẻ Khối điều khiển (rộng cố định)
            var sc2 = Tim<SplitContainer>(f, "splitContainer2");
            if (sc2 != null)
            {
                KhoaChiaVung(sc2, FixedPanel.Panel2);
                // Bề rộng thẻ nhân tỷ lệ màn hình (16/12: ở 150% nút "Xuất dữ liệu" bị cắt chữ); khung chia dọc không được Module_TyLeDpi nhân
                try { sc2.SplitterDistance = Math.Max(300, sc2.Width - sc2.SplitterWidth - Module_BoCucThichUng.Px(sc2, RongTheDieuKhien)); } catch (ArgumentException) { }
            }
        }
        // Trang web không có thanh kéo chia vùng: cố định, nền cùng màu trang, khe hở 10px giữa các thẻ
        private static void KhoaChiaVung(SplitContainer sc, FixedPanel codinh)
        {
            sc.BackColor = MauNen;
            sc.Panel1.BackColor = MauNen;
            sc.Panel2.BackColor = MauNen;
            sc.Margin = new Padding(0);
            sc.IsSplitterFixed = true;
            sc.FixedPanel = codinh;
            try { sc.SplitterWidth = 10; } catch (ArgumentException) { }
        }
        // ===================== THẺ =====================
        private static void BocCacThe(Form f)
        {
            foreach (var ten in new[] { "groupBox1", "groupBox2" })
            {
                var gb = Tim<GroupBox>(f, ten);
                if (gb != null) ThayGroupBoxBangThe(gb);
            }
        }
        /// <summary>
        /// Thay GroupBox (tiêu đề đỏ nghiêng) bằng TheBoGocF4 cùng vị trí. Chuyển nguyên các control con (kèm mọi sự kiện/logic)
        /// sang thẻ rồi bỏ GroupBox rỗng; code gốc không dùng tới các field groupBox*.
        /// </summary>
        private static void ThayGroupBoxBangThe(GroupBox gb)
        {
            var cha = gb.Parent;
            if (cha == null) return;
            var the = new TheBoGocF4
            {
                Name = "the_" + gb.Name,
                Dock = DockStyle.Fill,
                Margin = new Padding(0),
                TieuDe = gb.Text,
                Padding = new Padding(12, 34, 12, 6)   // 34 = vùng tiêu đề thẻ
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
                gb.Dispose();
            }
            finally
            {
                the.ResumeLayout(false);
                cha.ResumeLayout(true);
            }
        }
        // ===================== THẺ 1: TÌM KIẾM THÔNG TIN CBCS =====================
        private static void DinhBoLoc(Form f)
        {
            // Nhãn bên trái ô, cùng 1 hàng: Họ và tên | Đơn vị | Tình trạng | Ghi chú | nút làm mới (thẻ thấp, nhường chỗ cho bảng)
            var t5 = Tim<TableLayoutPanel>(f, "tableLayoutPanel5");
            if (t5 != null) t5.Margin = new Padding(0);
            DinhNhan(Tim<Label>(f, "label3"), dauHang: true);   // Họ và tên
            DinhNhan(Tim<Label>(f, "label4"));                  // Đơn vị
            DinhNhan(Tim<Label>(f, "label1"));                  // Tình trạng
            DinhNhan(Tim<Label>(f, "label2"));                  // Ghi chú
            // Ô tìm tên: code gốc dùng chính Text + ForeColor xám làm chữ gợi ý nên KHÔNG đụng tới màu/font chữ, chỉ đổi khung
            var o = Tim<Krypton.Toolkit.KryptonTextBox>(f, "textBox_TimKiemTheoTen");
            if (o != null)
            {
                o.Anchor = AnchorStyles.Left | AnchorStyles.Right;
                o.Margin = new Padding(0);
                o.StateCommon.Back.Color1 = Color.White;
                KieuVienO(o.StateCommon.Border, o.StateActive.Border);
            }
            foreach (var ten in new[] { "comboBox_TimKiemDonVi", "comboBox1_TinhTrang", "comboBox1_GhiChu" })
            {
                var cb = Tim<ComboBox>(f, ten);
                if (cb == null) continue;
                cb.Font = FontO;                         // phải đặt TRƯỚC khi gắn ô bo tròn (nó chép font của ComboBox)
                cb.Anchor = AnchorStyles.Left | AnchorStyles.Right;
                cb.Margin = new Padding(0);
            }
            // Nút làm mới các ô tìm kiếm: chỉ có biểu tượng -> nút vuông nhỏ, bo góc
            var lamMoi = Tim<Krypton.Toolkit.KryptonButton>(f, "kryptonButton_LamMoiCacOTimKiem");
            if (lamMoi != null)
            {
                KieuNut(lamMoi, NutTim);
                lamMoi.Anchor = AnchorStyles.None;
                lamMoi.Margin = new Padding(0);
                lamMoi.Size = new Size(40, 32);
            }
            if (t5 != null)
                Module_BoCucThichUng.MotHangNhanVaO(t5, new[] { 34F, 22F, 20F, 24F }, new[] { 320F, 260F, 200F, 240F }, rongNutPx: 40F);
        }
        // ===================== THẺ 2: KHỐI ĐIỀU KHIỂN =====================
        private static void DinhKhoiDieuKhien(Form f)
        {
            var t3 = Tim<TableLayoutPanel>(f, "tableLayoutPanel3");
            if (t3 != null)
            {
                t3.Margin = new Padding(0);
                t3.ColumnStyles.Clear();   // bản gốc còn dư 1 kiểu cột Absolute 20 không có cột thật
                t3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
                t3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            }
            NutTrongO(f, "kryptonButton_CapNhat", NutTimDam, new Padding(0, 0, 6, 0));   // Đồng bộ
            NutTrongO(f, "kryptonButton_XuatData", NutTim, new Padding(6, 0, 0, 0));      // Xuất dữ liệu
        }
        // ===================== COMBO BO TRÒN (dùng OComboWebF4 của Form1_6_HeThong_TrangChu) =====================
        private static void BoTronCacCombo(Form f)
        {
            foreach (var cb in TatCa<ComboBox>(f).ToList())   // ToList: Gan thêm control vào thẻ trong lúc duyệt
                if (cb.GetType() == typeof(ComboBox))
                    OComboWebF4.Gan(cb);
        }
        // ===================== LƯỚI =====================
        // Bảng nằm gọn trong 1 thẻ có KHUNG BO TRÒN liền mạch (không cắt góc bằng Region): thẻ vẽ khung + dải tiêu đề cùng màu tiêu đề bảng.
        private static void BocLuoi(Form f)
        {
            var luoi = Tim<DataGridView>(f, "kryptonDataGridView1");
            if (luoi == null || luoi.Parent is not Control cha) return;
            luoi.BorderStyle = BorderStyle.None;
            luoi.Margin = new Padding(0);
            var the = new TheBoGocF4
            {
                Name = "the_kryptonDataGridView1",
                Dock = DockStyle.Fill,
                TieuDe = HienTieuDeBang ? "3. Bảng thống kê kết quả thi đua" : "",
                DemKhung = DemKhungBang,
                Padding = HienTieuDeBang
                    ? new Padding(12 + DemKhungBang, 36 + DemKhungBang, 12 + DemKhungBang, 10 + DemKhungBang)
                    : new Padding(10 + DemKhungBang),
                LuoiBang = luoi
            };
            cha.SuspendLayout();
            try
            {
                cha.Controls.Remove(luoi);
                cha.Controls.Add(the);
                the.Controls.Add(luoi);
                luoi.Dock = DockStyle.Fill;
            }
            finally
            {
                cha.ResumeLayout(true);
            }
            _ = new BoDinhDangLuoi(luoi, the);   // tự gắn sự kiện vào lưới; không cần giữ tham chiếu (lưới giữ qua các sự kiện)
        }
        /// <summary>
        /// Áp màu/kiểu mới lên lưới và GIỮ nó sau mỗi lần code gốc định dạng lại; vẽ nhãn "STT", vạch phân cách cột tiêu đề
        /// và hiệu ứng rê chuột theo dòng. Chỉ đụng tới phần trình bày, không đọc hay ghi dữ liệu của lưới.
        /// </summary>
        private sealed class BoDinhDangLuoi
        {
            private readonly DataGridView _luoi;
            private readonly TheBoGocF4 _the;
            private bool _dangDap;        // chốt chống lặp: chính việc đặt màu cũng phát sự kiện đổi style
            private bool _kryptonXong;    // phần Krypton chỉ cần đặt 1 lần
            private int _dongRo = -1;     // dòng đang bị rê chuột
            public BoDinhDangLuoi(DataGridView luoi, TheBoGocF4 the)
            {
                _luoi = luoi;
                _the = the;
                _luoi.ColumnHeadersDefaultCellStyleChanged += (_, _) => DapKieu();
                _luoi.DefaultCellStyleChanged += (_, _) => DapKieu();
                _luoi.AlternatingRowsDefaultCellStyleChanged += (_, _) => DapKieu();
                _luoi.RowHeadersDefaultCellStyleChanged += (_, _) => DapKieu();
                _luoi.ColumnHeadersHeightChanged += (_, _) => _the.Invalidate();
                // Chốt cuối: code gốc kết thúc DinhDangKhungLuoi bằng ResumeLayout() -> sự kiện Layout; chỉ áp lại khi bị ghi đè
                _luoi.Layout += (_, _) => { if (!DaDungKieu()) DapKieu(); };
                // Vẽ chồng SAU khi lưới đã tự vẽ xong => không can thiệp vào cách lưới xếp chữ tiêu đề nhiều dòng
                _luoi.Paint += VeTieuDe;
                if (HieuUngRoDong)
                {
                    _luoi.CellMouseEnter += (_, e) => DatDongRo(e.RowIndex);
                    _luoi.MouseLeave += (_, _) => DatDongRo(-1);
                    _luoi.Scroll += (_, _) => DatDongRo(-1);   // cuộn bằng bánh xe: chuột đứng yên nhưng dòng dưới chuột đã đổi
                    _luoi.RowPostPaint += VeLopRoDong;
                }
                DapKieu();
            }
            private void DapKieu()
            {
                if (_dangDap) return;
                _dangDap = true;
                try
                {
                    var h = _luoi.ColumnHeadersDefaultCellStyle;
                    h.BackColor = MauTieuDeBang;
                    h.ForeColor = MauChuTieuDeBang;
                    h.SelectionBackColor = MauTieuDeBang;
                    h.SelectionForeColor = MauChuTieuDeBang;
                    _luoi.GridColor = MauKeBang;
                    _luoi.DefaultCellStyle.ForeColor = MauChuBang;
                    _luoi.DefaultCellStyle.SelectionBackColor = MauChonDong;
                    _luoi.DefaultCellStyle.SelectionForeColor = MauChuChon;
                    _luoi.AlternatingRowsDefaultCellStyle.BackColor = Color.White;   // bản gốc 252,252,252: không tô vạch xen kẽ như Form1_6_HeThong_TrangChu
                    _luoi.RowHeadersDefaultCellStyle.BackColor = MauNenHangSTT;
                    _luoi.RowHeadersDefaultCellStyle.ForeColor = MauChuSTT;          // số thứ tự do RowPostPaint của form vẽ bằng màu này
                    _luoi.RowTemplate.Height = CaoDongBang;                          // đặt SAU khi code gốc đặt 32, và trước khi các dòng được tạo
                    if (!_kryptonXong && _luoi is Krypton.Toolkit.KryptonDataGridView k)
                    {
                        _kryptonXong = true;
                        StyleKrypton(k);
                    }
                    _the.Invalidate();   // dải tiêu đề của thẻ đọc màu này lúc vẽ
                }
                finally { _dangDap = false; }
            }
            private bool DaDungKieu() =>
                _luoi.ColumnHeadersDefaultCellStyle.BackColor == MauTieuDeBang &&
                _luoi.DefaultCellStyle.SelectionBackColor == MauChonDong &&
                _luoi.AlternatingRowsDefaultCellStyle.BackColor == Color.White &&
                _luoi.RowTemplate.Height == CaoDongBang;
            // Phần Krypton của lưới: tiêu đề phẳng, đường kẻ nhạt. Chỉ đặt 1 lần (code gốc không đụng tới các state này).
            private static void StyleKrypton(Krypton.Toolkit.KryptonDataGridView k)
            {
                k.GridStyles.Style = Krypton.Toolkit.DataGridViewStyle.List;
                k.StateCommon.Background.Color1 = Color.White;
                k.StateCommon.HeaderColumn.Content.Color1 = MauChuTieuDeBang;
                k.StateCommon.DataCell.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.All;
                k.StateCommon.DataCell.Border.Color1 = MauKeBang;
                k.StateCommon.DataCell.Border.Width = 1;
                k.StateCommon.DataCell.Content.Color1 = MauChuBang;
                k.StateCommon.HeaderRow.Back.Color1 = MauNenHangSTT;
                k.StateCommon.HeaderRow.Back.Color2 = MauNenHangSTT;
                k.StateCommon.HeaderRow.Border.Color1 = Color.FromArgb(237, 233, 254);
                k.StateSelected.DataCell.Back.Color1 = MauChonDong;
                k.StateSelected.DataCell.Back.Color2 = MauChonDong;
                k.StateSelected.DataCell.Content.Color1 = MauChuChon;
                // Hàng tiêu đề: nền phẳng + viền cùng màu nền => khung bo tròn + tiêu đề hợp thành 1 đường viền liền mạch
                TieuDePhang(k.StateCommon.HeaderColumn.Back, k.StateCommon.HeaderColumn.Border);
                TieuDePhang(k.StateTracking.HeaderColumn.Back, k.StateTracking.HeaderColumn.Border);
                TieuDePhang(k.StatePressed.HeaderColumn.Back, k.StatePressed.HeaderColumn.Border);
            }
            private static void TieuDePhang(Krypton.Toolkit.PaletteBack back, Krypton.Toolkit.PaletteBorder vien)
                => Module_GiaoDienChung.TieuDeBangPhang(back, vien, MauTieuDeBang);
            // Nhãn "STT" ở ô góc + vạch kẻ dọc giữa các cột tiêu đề + đường kẻ dưới hàng tiêu đề.
            // Chỉ chạy khi vùng cần vẽ chạm hàng tiêu đề (cuộn dọc không đụng tới) và chỉ duyệt các cột đang hiện.
            private void VeTieuDe(object? sender, PaintEventArgs e)
            {
                var g = _luoi;
                if (!g.ColumnHeadersVisible || e.ClipRectangle.Top >= g.ColumnHeadersHeight) return;
                try
                {
                    var gr = e.Graphics;
                    if (g.RowHeadersVisible)
                    {
                        var goc = g.GetCellDisplayRectangle(-1, -1, false);   // ô góc, phía trên cột số thứ tự
                        if (goc.Width > 0 && goc.Height > 0)
                        {
                            var font = g.ColumnHeadersDefaultCellStyle.Font ?? g.Font;
                            TextRenderer.DrawText(gr, "STT", font, goc, MauChuTieuDeBang,
                                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                                TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
                            gr.DrawLine(ButVachCot, goc.Right - 1, goc.Top, goc.Right - 1, goc.Bottom - 1);
                        }
                    }
                    foreach (DataGridViewColumn c in g.Columns)
                    {
                        if (!c.Visible) continue;
                        var r = g.GetCellDisplayRectangle(c.Index, -1, false);   // false: giữ mép phải thật kể cả khi cột bị cuộn lấp một phần
                        if (r.Width <= 0 || r.Height <= 0) continue;              // cột đang nằm ngoài vùng nhìn thấy
                        gr.DrawLine(ButVachCot, r.Right - 1, r.Top, r.Right - 1, r.Bottom - 1);
                    }
                    int y = g.ColumnHeadersHeight - 1;
                    gr.DrawLine(ButVachCot, 0, y, g.ClientSize.Width, y);
                }
                catch (Exception ex)
                {
                    Debug.WriteLine("[Module_GiaoDien_3_2_ThiDua_CaNhan.TieuDe] " + ex.Message);   // lỗi vẽ thêm: bỏ qua, lưới vẫn hiển thị bình thường
                }
            }
            // ----- Hiệu ứng rê chuột theo dòng -----
            private void DatDongRo(int dong)
            {
                if (dong == _dongRo) return;
                int cu = _dongRo;
                _dongRo = dong;
                if (cu >= 0 && cu < _luoi.RowCount) _luoi.InvalidateRow(cu);
                if (dong >= 0 && dong < _luoi.RowCount) _luoi.InvalidateRow(dong);
            }
            // Phủ lớp màu mờ lên cả dòng (kể cả cột có nền xanh riêng); dòng đang chọn giữ nguyên màu chọn.
            // GetRowState không làm "bung" dòng dùng chung nên an toàn với lưới VirtualMode nhiều dòng.
            private void VeLopRoDong(object? sender, DataGridViewRowPostPaintEventArgs e)
            {
                if (e.RowIndex != _dongRo) return;
                if ((_luoi.Rows.GetRowState(e.RowIndex) & DataGridViewElementStates.Selected) != 0) return;
                e.Graphics.FillRectangle(CoRoDong, e.RowBounds);
            }
        }
        // ===================== THANH TRẠNG THÁI =====================
        private static void DinhThanhTrangThai(Form f)
        {
            var ss = Tim<StatusStrip>(f, "statusStrip1");
            if (ss == null) return;
            ss.Renderer = new TrangThaiPhang();   // phẳng: nền trắng + viền 1px, không gradient của renderer mặc định
            ss.BackColor = Color.White;           // bản gốc: xanh lá nhạt
            ss.ForeColor = MauChuNhan;
            ss.SizingGrip = false;
            ss.Padding = new Padding(10, 0, 10, 0);
            ss.Margin = new Padding(0, 6, 0, 0);   // chừa khe giữa thẻ bảng và thanh trạng thái
            // Chỉ đặt màu khởi đầu: code gốc còn tự đổi màu nhãn 1 theo trạng thái (xanh lá khi xong) rồi trả về màu đã chụp ở constructor
            foreach (var ten in new[] { "toolStripStatusLabel1", "toolStripStatusLabel2" })
            {
                var it = ss.Items.Find(ten, false).FirstOrDefault();
                if (it != null) { it.Font = FontNhan; it.ForeColor = MauChuNhan; }
            }
        }
        // Thanh trạng thái phẳng (chỉ vẽ nền + viền); không đụng tới nhãn, thanh tiến trình hay logic của form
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
                e.Graphics.DrawRectangle(p, 0, 0, e.ToolStrip.Width - 1, e.ToolStrip.Height - 1);
            }
        }
        // ===================== TIỆN ÍCH TRÌNH BÀY =====================
        private static void DinhNhan(Label? lb, bool dauHang = false)
        {
            if (lb == null) return;
            lb.Font = FontNhan;                       // bản gốc: chữ nghiêng xanh đậm
            lb.ForeColor = MauChuNhan;
            lb.AutoSize = true;                       // rộng đúng bằng chữ, đi cùng cột AutoSize
            lb.MaximumSize = Size.Empty;              // không giới hạn bề rộng => không tự xuống dòng
            lb.TextAlign = ContentAlignment.MiddleLeft;
            lb.UseMnemonic = false;
            lb.Anchor = AnchorStyles.Left;
            lb.Margin = new Padding(dauHang ? 0 : 10, 0, 6, 0);
        }
        // Viền ô nhập Krypton: xám bo góc 8, khi đang gõ chuyển tím (cùng màu viền combo đang chọn)
        private static void KieuVienO(Krypton.Toolkit.PaletteBorder vien, Krypton.Toolkit.PaletteBorder vienActive)
            => Module_GiaoDienChung.KieuVienOBoTron(vien, vienActive, MauVienO, MauVienChon);
        private static void NutTrongO(Form f, string ten, BoMauNut m, Padding margin)
        {
            var b = Tim<Krypton.Toolkit.KryptonButton>(f, ten);
            if (b == null) return;
            KieuNut(b, m);
            b.Anchor = AnchorStyles.Left | AnchorStyles.Right;   // nút lấp đầy chiều ngang ô, cao đều 32
            b.Margin = margin;
            b.Height = 32;
        }
        private static void KieuNut(Krypton.Toolkit.KryptonButton b, BoMauNut m)
        {
            Module_GiaoDienChung.KieuNutBoTron(b, (m.Nen, m.Hover, m.Down, m.Vien, m.Chu), FontNut);
            b.Cursor = Cursors.Hand;
        }
    }
}

// ════════════════════ Phần gộp từ Module_VanTayDuLieu.cs (2026-12-09) ════════════════════
//TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026
namespace PhanMemThiDua2026
{
    /// <summary>
    /// "Vân tay" 64 bit của NỘI DUNG một truy vấn: đọc thẳng byte trong SQLite, không tạo chuỗi, không giải mã.
    /// Dùng để trang đang giữ dữ liệu trong RAM biết có cần nạp lại không (rẻ hơn nạp lại hàng chục lần).
    /// Khác Module_ChuKyCSDL (theo thuộc tính tệp): ghi vào bảng không liên quan KHÔNG làm đổi vân tay.
    /// </summary>
    internal static class Module_VanTayDuLieu
    {
        public const ulong KhoiDau = 14695981039346656037UL;
        private const ulong HeSo = 1099511628211UL;
        public static ulong Tron(ulong h, ulong giaTri)
        {
            h = (h ^ giaTri) * HeSo;
            return h ^ (h >> 29);
        }
        private static ulong TronByte(ulong h, ReadOnlySpan<byte> dl)
        {
            h = Tron(h, (ulong)dl.Length);
            var tu = MemoryMarshal.Cast<byte, ulong>(dl);
            for (int i = 0; i < tu.Length; i++) h = Tron(h, tu[i]);
            ulong duoi = 0;
            for (int i = tu.Length * sizeof(ulong); i < dl.Length; i++) duoi = (duoi << 8) | dl[i];
            return Tron(h, duoi);
        }
        public static ulong TronChuoi(ulong h, string? s) => TronByte(h, MemoryMarshal.AsBytes((s ?? "").AsSpan()));
        /// <summary>Vân tay của toàn bộ kết quả (tên cột + kiểu + giá trị từng ô). Lỗi đọc CSDL thì ném ra cho nơi gọi.</summary>
        public static ulong CuaTruyVan(string duongDan, string sql)
        {
            using var cn = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(duongDan));
            cn.Open();
            using var cmd = new SqliteCommand(sql, cn);
            using var rd = cmd.ExecuteReader();
            var lenh = rd.Handle!;
            int soCot = rd.FieldCount;
            ulong h = KhoiDau;
            for (int c = 0; c < soCot; c++) h = TronChuoi(h, rd.GetName(c));
            ulong soDong = 0;
            while (rd.Read())
            {
                for (int c = 0; c < soCot; c++)
                {
                    int kieu = raw.sqlite3_column_type(lenh, c);
                    h = Tron(h, (ulong)kieu);
                    if (kieu != raw.SQLITE_NULL) h = TronByte(h, raw.sqlite3_column_blob(lenh, c));
                }
                soDong++;
            }
            return Tron(h, soDong);
        }
    }
}
