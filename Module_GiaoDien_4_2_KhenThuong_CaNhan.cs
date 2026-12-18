// TÓM TẮT MODULE Module_GiaoDien_4_2_KhenThuong_CaNhan (tự sinh bằng công cụ quét Roslyn E:\25. TomTatModule, không sửa tay, chạy lại công cụ để cập nhật)
// Khai báo: Module_GiaoDien_4_2_KhenThuong_CaNhan (static class), ThongTinNguoiKhenThuong (record struct), INguonChiTietKhenThuong (interface)
// Được dùng ở 3 tệp: 3 form.
//    Các form gọi: Form4_2_KhenThuong_CaNhan, Form4_4_KhenThuong_CaNhanNamCu, Form4_6_KhenThuong_ChiTiet
//
// 1. Hàm ApDung được gọi ở 2 tệp:
//    - Form4_2_KhenThuong_CaNhan, trong hàm: khởi tạo
//    - Form4_4_KhenThuong_CaNhanNamCu, trong hàm: khởi tạo
//
// 2. Giao diện INguonChiTietKhenThuong được dùng ở 3 tệp:
//    - Form4_2_KhenThuong_CaNhan, trong hàm: (khai báo Form4_2_KhenThuong_CaNhan), BaoDaThayDoi, LayThongTinNguoi
//    - Form4_4_KhenThuong_CaNhanNamCu, trong hàm: (khai báo Form4_4_KhenThuong_CaNhanNamCu), BaoDaThayDoi, LayThongTinNguoi
//    - Form4_6_KhenThuong_ChiTiet, trong hàm: BaoNguonDaDoiAsync, NapLaiThongTinNguoiAsync, NhanDuLieuTuKhenThuongCaNhan, _form34Nguon
//
// 3. Hàm INguonChiTietKhenThuong.BaoDaThayDoi được gọi ở 1 tệp:
//    - Form4_6_KhenThuong_ChiTiet, trong hàm: BaoNguonDaDoiAsync
//
// 4. Thuộc tính INguonChiTietKhenThuong.IsDisposed được dùng ở 1 tệp:
//    - Form4_6_KhenThuong_ChiTiet, trong hàm: BaoNguonDaDoiAsync, CapNhatTinhTrangTuKhenThuongCaNhan, NapLaiThongTinNguoiAsync
//
// 5. Hàm INguonChiTietKhenThuong.LayThongTinNguoi được gọi ở 1 tệp:
//    - Form4_6_KhenThuong_ChiTiet, trong hàm: CapNhatTinhTrangTuKhenThuongCaNhan
//
// 6. Hàm INguonChiTietKhenThuong.ReloadDuLieu được gọi ở 1 tệp:
//    - Form4_6_KhenThuong_ChiTiet, trong hàm: BaoNguonDaDoiAsync, NapLaiThongTinNguoiAsync
//
// 7. Kiểu ThongTinNguoiKhenThuong được dùng ở 3 tệp:
//    - Form4_2_KhenThuong_CaNhan, trong hàm: LayThongTinNguoi
//    - Form4_4_KhenThuong_CaNhanNamCu, trong hàm: LayThongTinNguoi
//    - Form4_6_KhenThuong_ChiTiet, trong hàm: CapNhatTinhTrangTuKhenThuongCaNhan
//
// 8. Thuộc tính ThongTinNguoiKhenThuong.DonVi được dùng ở 1 tệp:
//    - Form4_6_KhenThuong_ChiTiet, trong hàm: CapNhatTinhTrangTuKhenThuongCaNhan
//
// 9. Thuộc tính ThongTinNguoiKhenThuong.HoVaTen được dùng ở 1 tệp:
//    - Form4_6_KhenThuong_ChiTiet, trong hàm: CapNhatTinhTrangTuKhenThuongCaNhan
//
// 10. Thuộc tính ThongTinNguoiKhenThuong.TinhTrang được dùng ở 1 tệp:
//    - Form4_6_KhenThuong_ChiTiet, trong hàm: CapNhatTinhTrangTuKhenThuongCaNhan
// HẾT TÓM TẮT MODULE Module_GiaoDien_4_2_KhenThuong_CaNhan
using System.Diagnostics;
using Color = System.Drawing.Color;
using Font = System.Drawing.Font;
using static PhanMemThiDua2026.Module_GiaoDienChung;
namespace PhanMemThiDua2026
{
    // =====================================================================================
    //  GIAO DIỆN "KIỂU TRANG WEB" CHO Form4_2_KhenThuong_CaNhan — CHỈ TRÌNH BÀY, KHÔNG CÓ LOGIC NGHIỆP VỤ
    //  Cùng ngôn ngữ thiết kế với Form1_6_HeThong_TrangChu / Form1_9_HeThong_NhatKy / Form3_2_ThiDua_CaNhan / Form1_8_HeThong_TaiKhoanDaDangKy: nền trang xám nhạt, thẻ trắng bo góc + thanh nhấn xanh ở tiêu đề,
    //  combo bo tròn, nút theme tím nhạt, bảng có khung bo tròn liền mạch + tiêu đề tím nhạt có nhãn "STT" và vạch phân cách cột.
    //
    //  KHÔNG ĐỔI CODE GỐC: Form4_2_KhenThuong_CaNhan chỉ thêm đúng 1 dòng ở CUỐI constructor (sau DangKyHieuUngVienTextBox();):
    //        Module_GiaoDien_4_2_KhenThuong_CaNhan.ApDung(this);
    //  Đặt ở cuối vì code gốc đặt lại góc bo của ô tìm kiếm trong DangKyHieuUngVienTextBox(); chạy sau thì kiểu mới mới thắng.
    //  - Không sửa Designer, không đổi tên/kiểu/sự kiện của control nào; tìm control theo Name.
    //  - Code gốc tự định dạng LƯỚI trong Load (DinhDangDataGridHienDai: tiêu đề xanh dương, tạo cột). Lớp BoDinhDangLuoi không sửa
    //    hàm đó mà áp lại màu tiêu đề ngay sau khi cột được thêm / lưới layout xong (có chốt chống lặp). Cột, độ rộng, font, màu chữ
    //    từng cột, icon khen thưởng cạnh họ tên và màu chọn dòng vẫn do code gốc quyết định.
    //  - Dùng lại lớp thẻ TheBoGocF4 và ô combo bo tròn OComboWebF4 trong Module_GiaoDien_1_6_HeThong_TrangChu.cs (file đó phải còn trong project).
    //  - Mọi bước bọc try/catch: lỗi trình bày không bao giờ làm form không mở được.
    //  - Muốn đổi diện mạo: chỉnh khối "TÙY CHỌN" và "BẢNG MÀU" ngay bên dưới.
    // =====================================================================================
    internal static class Module_GiaoDien_4_2_KhenThuong_CaNhan
    {
        // ===================== TÙY CHỌN =====================
        // true = khung bảng có dòng tiêu đề "3. Danh sách thống kê khen thưởng CBCS"
        private const bool HienTieuDeBang = true;
        // true = dòng dưới con trỏ chuột được tô nhẹ (kiểu bảng trên web)
        private const bool HieuUngRoDong = true;
        private const int DemKhungBang = 5;         // khoảng đệm giữa khung bo tròn và bảng (px thiết kế)
        private const int CaoHangThe = 202;         // chiều cao khối 2 thẻ xếp dọc phía trên (mỗi thẻ ~96px + khe 10px)
        private const int RongToiThieu = 880, CaoToiThieu = 470;   // trang nhỏ hơn => hiện thanh cuộn thay vì cắt ô/nút
        // ===================== BẢNG MÀU =====================
        // --- Trang và chữ ---
        private static readonly Color MauNen = Color.FromArgb(244, 246, 250);          // nền trang
        private static readonly Color MauChuNhan = Color.FromArgb(71, 85, 105);        // nhãn, chữ thanh trạng thái
        private static readonly Color MauVienO = Color.FromArgb(203, 213, 225);        // viền ô nhập
        private static readonly Color MauVienChon = Color.FromArgb(139, 92, 246);      // viền ô nhập khi đang gõ
        private static readonly Color MauVienThe = Color.FromArgb(226, 232, 240);      // đường kẻ trên thanh trạng thái
        // --- Bảng ---
        private static readonly Color MauTieuDeBang = Color.FromArgb(238, 232, 255);   // nền tiêu đề cột
        private static readonly Color MauChuTieuDeBang = Color.FromArgb(91, 33, 182);  // chữ tiêu đề cột
        private static readonly Color MauVachCot = Color.FromArgb(208, 198, 247);      // vạch phân cách cột tiêu đề (tím nhạt)
        private static readonly Color MauNenHangSTT = Color.FromArgb(250, 248, 255);   // nền cột số thứ tự
        private static readonly Color MauKeBang = Color.FromArgb(235, 238, 243);       // đường kẻ giữa các dòng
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
            // Tạm dừng dàn trang CẢ CÂY control: các khung con chỉ dàn 1 lượt lúc xong, không dàn lại sau từng lần gán lề / phông
            Module_TamDungBoCuc.ChayKhongDanTrang(f, () =>
            {
                f.BackColor = MauNen;
                An(() => DinhBoCuc(f), "BoCuc");
                An(() => BocCacThe(f), "CacThe");
                An(() => DinhTheTimKiem(f), "TheTimKiem");
                An(() => DinhTheChiTiet(f), "TheChiTiet");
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
            catch (Exception ex) { Debug.WriteLine($"[Module_GiaoDien_4_2_KhenThuong_CaNhan.{ten}] {ex.Message}"); }
        }
        private static T? Tim<T>(Control goc, string ten) where T : Control
            => goc.Controls.Find(ten, true).OfType<T>().FirstOrDefault();
        // ===================== BỐ CỤC TỔNG =====================
        private static void DinhBoCuc(Form f)
        {
            var goc = Tim<TableLayoutPanel>(f, "tableLayoutPanel1");
            if (goc != null)
            {
                goc.BackColor = MauNen;
                goc.Margin = new Padding(0);
                goc.Padding = new Padding(12, 10, 12, 6);
                goc.RowStyles.Clear();   // bản gốc còn dư 1 kiểu hàng Absolute 20 không có hàng thật
                goc.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            }
            // splitContainer1: khối 2 thẻ phía trên | thẻ bảng
            var sc = Tim<SplitContainer>(f, "splitContainer1");
            if (sc != null)
            {
                sc.BackColor = MauNen;
                sc.Panel1.BackColor = MauNen;
                sc.Panel2.BackColor = MauNen;
                sc.Margin = new Padding(0);
                sc.IsSplitterFixed = true;              // trang web không có thanh kéo chia vùng
                sc.FixedPanel = FixedPanel.Panel1;      // đổi cỡ cửa sổ chỉ co giãn thẻ bảng
                try { sc.SplitterWidth = 10; } catch (ArgumentException) { }
                try { sc.SplitterDistance = CaoHangThe; } catch (ArgumentException) { }
                // Chiều cao khối 2 thẻ phải nhân theo DPI (mặc định 202px chỉ đủ ở 100%: ở 125% / 150% ô nhập bị cắt, lưới đè lên thẻ)
                void CanChieuCaoThe()
                {
                    if (sc.IsDisposed) return;
                    int can = Module_BoCucThichUng.Px(f, CaoHangThe);
                    try { if (sc.SplitterDistance != can) sc.SplitterDistance = can; } catch (ArgumentException) { }
                }
                f.Load += (_, _) => CanChieuCaoThe();
                f.DpiChangedAfterParent += (_, _) => CanChieuCaoThe();
            }
            // Hai thẻ xếp dọc: chia đôi chiều cao, khe 10px ở giữa
            var t4 = Tim<TableLayoutPanel>(f, "tableLayoutPanel4");
            if (t4 != null)
            {
                t4.BackColor = MauNen;
                t4.Margin = new Padding(0);
                t4.ColumnStyles.Clear();
                if (Tim<GroupBox>(f, "groupBox_ChonNam") != null)
                {
                    // Form4_4_KhenThuong_CaNhanNamCu: hình CSDL + thẻ chọn CSDL năm cũ (rộng cố định theo DPI) + thẻ tìm kiếm; thẻ quản lý trải 3 cột
                    t4.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, Module_BoCucThichUng.Px(f, 88)));
                    t4.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, Module_BoCucThichUng.Px(f, 250)));
                    t4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
                }
                else t4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
                t4.RowStyles.Clear();
                t4.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
                t4.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            }
        }
        // ===================== THẺ =====================
        private static void BocCacThe(Form f)
        {
            var gb1 = Tim<GroupBox>(f, "groupBox1_TimKiemThongTinCBCS");
            if (gb1 != null) ThayGroupBoxBangThe(gb1, new Padding(0, 0, 0, 5));
            var gb2 = Tim<GroupBox>(f, "groupBox1");
            if (gb2 != null) ThayGroupBoxBangThe(gb2, new Padding(0, 5, 0, 0));
            var gbNam = Tim<GroupBox>(f, "groupBox_ChonNam");
            if (gbNam != null)
                ThayGroupBoxBangThe(gbNam, new Padding(0, 0, 10, 5));
        }
        /// <summary>
        /// Thay GroupBox (tiêu đề đỏ nghiêng) bằng TheBoGocF4 cùng vị trí. Chuyển nguyên các control con (kèm mọi sự kiện/logic)
        /// sang thẻ rồi bỏ GroupBox rỗng; code gốc không dùng tới các field GroupBox này.
        /// </summary>
        private static void ThayGroupBoxBangThe(GroupBox gb, Padding margin)
        {
            var cha = gb.Parent;
            if (cha == null) return;
            var the = new TheBoGocF4
            {
                Name = "the_" + gb.Name,
                Dock = DockStyle.Fill,
                Margin = margin,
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
                    int span = tlp.GetColumnSpan(gb);
                    tlp.Controls.Remove(gb);
                    tlp.Controls.Add(the, vt.Column, vt.Row);
                    if (span > 1) tlp.SetColumnSpan(the, span);   // thẻ trải nhiều cột giữ nguyên bề rộng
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
        private static void DinhTheTimKiem(Form f)
        {
            // Nhãn nằm trên ô: Họ và tên | Đơn vị | Tình trạng | Đơn vị (khen thưởng) | Khen thưởng | Ghi chú | nút làm mới
            // (trước đây nhãn đứng cạnh ô => màn hình nhỏ / 125-150% combo chỉ còn hiện "T...")
            var t5 = Tim<TableLayoutPanel>(f, "tableLayoutPanel5");
            if (t5 != null) t5.Margin = new Padding(0);
            DinhNhan(Tim<Label>(f, "label3"), dauHang: true);   // Họ và tên
            DinhNhan(Tim<Label>(f, "label4"));                  // Đơn vị
            DinhNhan(Tim<Label>(f, "label5"));                  // Tình trạng
            DinhNhan(Tim<Label>(f, "label2"));                  // Đơn vị (khen thưởng)
            DinhNhan(Tim<Label>(f, "label_LocKhenThuong"));     // Khen thưởng (Đã / Chưa)
            DinhNhan(Tim<Label>(f, "label_LocGhiChu"));         // Ghi chú (lọc)
            var o = Tim<Krypton.Toolkit.KryptonTextBox>(f, "textBox_TimKiemTheoTen");
            if (o != null)
            {
                o.Anchor = AnchorStyles.Left | AnchorStyles.Right;
                o.Margin = new Padding(0);
                o.StateCommon.Back.Color1 = Color.White;
                KieuVienO(o.StateCommon.Border, o.StateActive.Border);
            }
            foreach (var ten in new[] { "comboBox_TimKiemDonVi", "comboBox_TinhTrangCongTac", "comboBox1_DonViKhenThuong", "comboBox_LocKhenThuong", "comboBox_LocGhiChu", "comboBox_ChonCSDLNam" })
            {
                var cb = Tim<ComboBox>(f, ten);
                if (cb == null) continue;
                cb.Font = FontO;                         // phải đặt TRƯỚC khi gắn ô bo tròn (nó chép font của ComboBox)
                cb.Anchor = AnchorStyles.Left | AnchorStyles.Right;
                cb.Margin = new Padding(0);
            }
            // Nút làm mới các ô tìm kiếm: chỉ có biểu tượng -> nút nhỏ bo góc
            var lamMoi = Tim<Krypton.Toolkit.KryptonButton>(f, "kryptonButton_LamMoiCacOTimKiem");
            if (lamMoi != null)
            {
                KieuNut(lamMoi, NutTim);
                lamMoi.Anchor = AnchorStyles.None;
                lamMoi.Margin = new Padding(0);
                lamMoi.Size = new Size(40, CaoOHang(f));
            }
            // Ô tìm theo tên cao đúng bằng combo cùng hàng, để nút và các ô thẳng hàng
            if (Tim<Krypton.Toolkit.KryptonTextBox>(f, "textBox_TimKiemTheoTen") is { } oTen) { int h = CaoOHang(f); oTen.MinimumSize = new Size(0, h); oTen.MaximumSize = new Size(0, h); }
            if (t5 != null)
            {
                // Form4_2_KhenThuong_CaNhan tự thêm bộ lọc "Khen thưởng" (cột 8-9) và "Ghi chú" (cột 10-11): số ô = số cặp nhãn/ô đang có
                if (Tim<ComboBox>(f, "comboBox_ChonCSDLNam") != null)
                {
                    // Form4_4_KhenThuong_CaNhanNamCu: nhãn CÙNG HÀNG với ô (Họ và tên | Đơn vị | Tình trạng | Khen thưởng | nút xóa lọc sát phải)
                    var xoa = Tim<Krypton.Toolkit.KryptonButton>(f, "kryptonButton_LamMoiCacOTimKiem");
                    if (xoa != null) xoa.Height = CaoOHang(f);
                    Module_BoCucThichUng.MotHangNhanVaO(t5, new[] { 24f, 14f, 18f, 18f }, new[] { 300f, 170f, 190f, 190f }, 60F);
                    return;
                }
                int soO = Math.Max(1, (t5.ColumnCount - 1) / 2);
                var cot = new (SizeType, float)[soO];
                for (int i = 0; i < soO; i++) cot[i] = (SizeType.Percent, i == 0 ? 22F : i == 3 ? 18F : 15F);
                Module_BoCucThichUng.NhanTrenO(t5, cot, rongCotNut: 52F, caoNhan: 18F);
            }
        }
        // ===================== THẺ 2: QUẢN LÝ THÀNH TÍCH KHEN THƯỞNG CBCS =====================
        private static void DinhTheChiTiet(Form f)
        {
            // Nhãn nằm trên ô: STT | Họ và tên | Số hiệu | Đơn vị | Tình trạng | Số lượng khen thưởng | nút Cập nhật
            var t8 = Tim<TableLayoutPanel>(f, "tableLayoutPanel8");
            if (t8 != null) t8.Margin = new Padding(0);
            DinhNhan(Tim<Label>(f, "label6"), dauHang: true);   // STT
            DinhNhan(Tim<Label>(f, "label7"));                  // Họ và tên
            DinhNhan(Tim<Label>(f, "label8"));                  // Số hiệu
            DinhNhan(Tim<Label>(f, "label9"));                  // Đơn vị
            DinhNhan(Tim<Label>(f, "label10"));                 // Tình trạng
            DinhNhan(Tim<Label>(f, "label1"));                  // Số lượng khen thưởng
            // 6 ô hiển thị thông tin dòng đang chọn: code gốc khóa chỉ-đọc và tô nền xanh nhạt nhận diện -> KHÔNG đụng tới nền, chỉ đổi khung
            foreach (var ten in new[] { "kryptonTextBox1_STT", "kryptonTextBox1_HoVaTen", "kryptonTextBox1_SoHieu",
                                        "kryptonTextBox1_DonVi", "kryptonTextBox1_TinhTrang", "kryptonTextBox1_SoLuong" })
            {
                var ktb = Tim<Krypton.Toolkit.KryptonTextBox>(f, ten);
                if (ktb == null) continue;
                ktb.Anchor = AnchorStyles.Left | AnchorStyles.Right;
                ktb.Margin = new Padding(0);
                KieuVienO(ktb.StateCommon.Border, ktb.StateActive.Border);
            }
            NutTrongO(f, "kryptonButton_GoiFromChiTietKhenThuong", NutTimDam, new Padding(0), CaoOHang(f));   // Cập nhật
            if (t8 != null && Tim<ComboBox>(f, "comboBox_ChonCSDLNam") != null)
            {
                // Form4_4_KhenThuong_CaNhanNamCu: nhãn CÙNG HÀNG với ô, nút Cập nhật sát mép phải, ô không giãn thưa ở màn hình rộng
                var nutCapNhat = Tim<Krypton.Toolkit.KryptonButton>(f, "kryptonButton_GoiFromChiTietKhenThuong");
                if (nutCapNhat != null) nutCapNhat.Height = CaoOHang(f);
                Module_BoCucThichUng.MotHangNhanVaO(t8, new[] { 6f, 26f, 13f, 22f, 14f, 8f }, new[] { 70f, 330f, 150f, 240f, 170f, 110f }, 112F);
            }
            else if (t8 != null)
                Module_BoCucThichUng.NhanTrenO(t8, new (SizeType, float)[]
                {
                    (SizeType.Absolute, 70F), (SizeType.Percent, 30F), (SizeType.Percent, 17F), (SizeType.Percent, 17F),
                    (SizeType.Percent, 21F), (SizeType.Absolute, 160F)
                }, rongCotNut: Module_BoLocKhenThuong.RongNut + 4, caoNhan: 18F);
        }
        // ===================== COMBO BO TRÒN (dùng OComboWebF4 của Form1_6_HeThong_TrangChu) =====================
        // Combo gốc vẫn tồn tại + hoạt động (chỉ bị ẩn hình): mọi sự kiện SelectedIndexChanged / DataSource của code gốc chạy như cũ.
        // Cách này cũng tránh luôn lỗi "bấm 2-3 lần mới xổ" mà code gốc đang chữa tạm (DangKyComboXoLanDau) vì danh sách xổ là của ô mới.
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
            var luoi = Tim<DataGridView>(f, "kryptonDataGridView1_DanhSachCBCS");
            if (luoi == null || luoi.Parent is not Control cha) return;
            luoi.BorderStyle = BorderStyle.None;
            luoi.Margin = new Padding(0);
            var the = new TheBoGocF4
            {
                Name = "the_kryptonDataGridView1_DanhSachCBCS",
                Dock = DockStyle.Fill,
                TieuDe = HienTieuDeBang ? $"{(f.Controls.Find("comboBox_ChonCSDLNam", true).Length > 0 ? 4 : 3)}. Danh sách thống kê khen thưởng {Module_CheDoDoiTuong.TenDoiTuongHienTai}" : "",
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
            _ = new BoDinhDangLuoi(f, luoi, the);   // tự gắn sự kiện vào lưới/form; không cần giữ tham chiếu
        }
        /// <summary>
        /// Áp màu tiêu đề mới lên lưới Krypton và GIỮ nó sau khi code gốc định dạng lưới trong Load; vẽ nhãn "STT" ở ô góc,
        /// vạch phân cách cột tiêu đề và hiệu ứng rê chuột theo dòng. Chỉ đụng tới phần trình bày, không đọc hay ghi dữ liệu của lưới.
        /// </summary>
        private sealed class BoDinhDangLuoi
        {
            private readonly DataGridView _luoi;
            private readonly Krypton.Toolkit.KryptonDataGridView? _k;
            private readonly TheBoGocF4 _the;
            private bool _dangDap;        // chốt chống lặp
            private int _dongRo = -1;     // dòng đang bị rê chuột
            public BoDinhDangLuoi(Form f, DataGridView luoi, TheBoGocF4 the)
            {
                _luoi = luoi;
                _k = luoi as Krypton.Toolkit.KryptonDataGridView;
                _the = the;
                // Code gốc (Load -> DinhDangDataGridHienDai) đặt màu tiêu đề xanh dương rồi mới thêm cột và ResumeLayout:
                // áp lại ở cả 3 mốc đó là đủ để màu mới luôn là màu cuối cùng.
                _luoi.ColumnAdded += (_, _) => { if (!DaDungKieu()) DapKieu(); };
                _luoi.Layout += (_, _) => { if (!DaDungKieu()) DapKieu(); };
                f.Shown += (_, _) => { if (!DaDungKieu()) DapKieu(); };
                _luoi.ColumnHeadersHeightChanged += (_, _) => _the.Invalidate();
                // Vẽ chồng SAU khi lưới đã tự vẽ xong => không can thiệp vào cách lưới xếp chữ tiêu đề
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
                if (_dangDap || _k == null) return;
                _dangDap = true;
                try
                {
                    StyleKrypton(_k);
                    _the.Invalidate();   // dải tiêu đề của thẻ đọc màu này lúc vẽ
                }
                finally { _dangDap = false; }
            }
            private bool DaDungKieu() => _k != null && _k.StateCommon.HeaderColumn.Back.Color1 == MauTieuDeBang;
            // Phần tiêu đề + đường kẻ của lưới (Krypton). Selection, font, màu chữ từng cột do code gốc đặt nên không đụng tới.
            private static void StyleKrypton(Krypton.Toolkit.KryptonDataGridView k)
            {
                k.StateCommon.HeaderColumn.Content.Color1 = MauChuTieuDeBang;
                k.StateCommon.DataCell.Border.Color1 = MauKeBang;
                k.StateCommon.HeaderRow.Back.Color1 = MauNenHangSTT;
                k.StateCommon.HeaderRow.Back.Color2 = MauNenHangSTT;
                k.StateCommon.HeaderRow.Border.Color1 = Color.FromArgb(237, 233, 254);
                // Hàng tiêu đề: nền phẳng + viền cùng màu nền => khung bo tròn + tiêu đề hợp thành 1 đường viền liền mạch
                TieuDePhang(k.StateCommon.HeaderColumn.Back, k.StateCommon.HeaderColumn.Border);
                TieuDePhang(k.StateTracking.HeaderColumn.Back, k.StateTracking.HeaderColumn.Border);   // rê chuột lên tiêu đề cũng không đổi sang chuyển sắc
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
                            // Font tiêu đề do code gốc đặt trong Krypton (đậm); thiếu thì dùng font của lưới
                            var font = _k?.StateCommon.HeaderColumn.Content.Font ?? g.ColumnHeadersDefaultCellStyle.Font ?? g.Font;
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
                    Debug.WriteLine("[Module_GiaoDien_4_2_KhenThuong_CaNhan.TieuDe] " + ex.Message);   // lỗi vẽ thêm: bỏ qua, lưới vẫn hiển thị bình thường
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
            // Phủ lớp màu mờ lên cả dòng; dòng đang chọn giữ nguyên màu chọn.
            // GetRowState không làm "bung" dòng dùng chung nên an toàn với lưới VirtualMode nhiều dòng.
            private void VeLopRoDong(object? sender, DataGridViewRowPostPaintEventArgs e)
            {
                if (e.RowIndex != _dongRo) return;
                if ((_luoi.Rows.GetRowState(e.RowIndex) & DataGridViewElementStates.Selected) != 0) return;
                e.Graphics.FillRectangle(CoRoDong, e.RowBounds);
            }
        }
        // ===================== THANH TRẠNG THÁI (KryptonStatusStrip) =====================
        // KryptonStatusStrip vẽ theo theme Krypton (chuyển sắc) nên đặt BackColor không đủ: gán renderer phẳng riêng cho riêng thanh này.
        private static void DinhThanhTrangThai(Form f)
        {
            var ss = Tim<StatusStrip>(f, "kryptonStatusStrip1");
            if (ss == null) return;
            ss.Renderer = new TrangThaiPhang();
            ss.BackColor = Color.White;
            ss.ForeColor = MauChuNhan;
            ss.SizingGrip = false;
            ss.Padding = new Padding(10, 0, 10, 0);
            // Chỉ đổi font/màu chữ: Spring, căn lề, hiện/ẩn từng nhãn do code gốc điều khiển
            foreach (var ten in new[] { "toolStripStatusLabel1", "toolStripStatusLabel2", "toolStripStatusLabel3", "toolStripStatusLabel4" })
            {
                var it = ss.Items.Find(ten, false).FirstOrDefault();
                if (it != null) { it.Font = FontNhan; it.ForeColor = MauChuNhan; }
            }
        }
        /// <summary>Thanh trạng thái phẳng: nền trắng + 1 đường kẻ phía trên, không gradient, không đổ bóng.</summary>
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
                e.Graphics.DrawLine(p, 0, 0, e.ToolStrip.Width, 0);   // chỉ 1 đường kẻ phía trên, ngăn với phần nội dung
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
            lb.Margin = new Padding(dauHang ? 0 : 14, 0, 8, 0);
        }
        // Viền ô nhập Krypton: xám bo góc 8, khi đang gõ chuyển tím (cùng màu viền combo đang chọn)
        private static void KieuVienO(Krypton.Toolkit.PaletteBorder vien, Krypton.Toolkit.PaletteBorder vienActive)
            => Module_GiaoDienChung.KieuVienOBoTron(vien, vienActive, MauVienO, MauVienChon);
        /// <summary>Chiều cao 1 ô nhập / combo của hàng bộ lọc (theo chữ 10pt): nút Xóa tìm kiếm + Cập nhật cao đúng bằng số này.</summary>
        private static int CaoOHang(Form f)
        {
            int cao = 0;
            foreach (var ten in new[] { "comboBox_TimKiemDonVi", "comboBox_TinhTrangCongTac" })
                if (Tim<ComboBox>(f, ten) is { } cb) cao = Math.Max(cao, cb.PreferredHeight);
            return Math.Max(cao, Module_BoCucThichUng.Px(f, 29));   // combo đo lúc này có thể thấp hơn lúc hiện hẳn (27 so với 29)
        }
        private static void NutTrongO(Form f, string ten, BoMauNut m, Padding margin, int cao = 32)
        {
            var b = Tim<Krypton.Toolkit.KryptonButton>(f, ten);
            if (b == null) return;
            KieuNut(b, m);
            b.Anchor = AnchorStyles.Left | AnchorStyles.Right;   // nút lấp đầy chiều ngang ô, cao đều 32
            b.Margin = margin;
            b.Height = cao;
        }
        private static void KieuNut(Krypton.Toolkit.KryptonButton b, BoMauNut m)
        {
            Module_GiaoDienChung.KieuNutBoTron(b, (m.Nen, m.Hover, m.Down, m.Vien, m.Chu), FontNut);
            b.Cursor = Cursors.Hand;
        }
    }
}

// ════════════════════ Phần gộp từ Module_NguonChiTietKhenThuong.cs (2026-12-09) ════════════════════
///TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026
namespace PhanMemThiDua2026
{
    /// <summary>Họ tên / Đơn vị / Tình trạng mới nhất của 1 người theo trang nguồn (đã đối chiếu Form2_2_PhanLoai_DanhSach).</summary>
    public readonly record struct ThongTinNguoiKhenThuong(string? HoVaTen, string? DonVi, string? TinhTrang);

    /// <summary>
    /// Trang danh sách mở Form4_6_KhenThuong_ChiTiet (Form4_2_KhenThuong_CaNhan = khen thưởng hiện hành, Form4_4_KhenThuong_CaNhanNamCu = tệp năm cũ): Form4_6_KhenThuong_ChiTiet chỉ cần 3 việc này
    /// nên 2 trang dùng chung 1 Form4_6_KhenThuong_ChiTiet, không còn bản sao riêng cho năm cũ.
    /// </summary>
    public interface INguonChiTietKhenThuong
    {
        bool IsDisposed { get; }
        ThongTinNguoiKhenThuong? LayThongTinNguoi(string soHieu);
        Task ReloadDuLieu();
        /// <summary>Form4_6_KhenThuong_ChiTiet đã ghi giấy khen vào tệp: trang nguồn đánh dấu để các trang khác đọc lại tệp.</summary>
        void BaoDaThayDoi();
    }
}
