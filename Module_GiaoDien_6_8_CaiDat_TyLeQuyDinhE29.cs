// TÓM TẮT MODULE Module_GiaoDien_6_8_CaiDat_TyLeQuyDinhE29 (tự sinh bằng công cụ quét Roslyn E:\25. TomTatModule, không sửa tay, chạy lại công cụ để cập nhật)
// Khai báo: Module_GiaoDien_6_8_CaiDat_TyLeQuyDinhE29 (static class), Module_QuyDinhTyLe (static class), Module_ChiTieuSoLuong (static class)
// Được dùng ở 3 tệp: 2 form, 1 module.
//    Các form gọi: Form1_6_HeThong_TrangChu, Form6_8_CaiDat_TyLeQuyDinhE29
//    Các module gọi: Module_CheDoDoiTuong
//
// 1. Hàm ApDung được gọi ở 1 tệp:
//    - Form6_8_CaiDat_TyLeQuyDinhE29, trong hàm: khởi tạo
//
// 2. Kiểu CauHinh được dùng ở 2 tệp:
//    - Form1_6_HeThong_TrangChu, trong hàm: CapNhatChiTieuSoLuong, CapNhatLabelPhanTram, TinhBang2, _chiTieuSoLuong
//    - Form6_8_CaiDat_TyLeQuyDinhE29, trong hàm: LayCachTinhTuForm, NapCachTinhAsync, SaveQuyDinhTyLeAsync
//
// 3. Thuộc tính CauHinh.SoLoai1 được dùng ở 2 tệp:
//    - Form1_6_HeThong_TrangChu, trong hàm: CapNhatLabelPhanTram, TinhBang2
//    - Form6_8_CaiDat_TyLeQuyDinhE29, trong hàm: NapCachTinhAsync, kryptonButton_LuuTyLeBCHE09_Click
//
// 4. Thuộc tính CauHinh.SoLoai2 được dùng ở 2 tệp:
//    - Form1_6_HeThong_TrangChu, trong hàm: CapNhatLabelPhanTram, TinhBang2
//    - Form6_8_CaiDat_TyLeQuyDinhE29, trong hàm: NapCachTinhAsync, kryptonButton_LuuTyLeBCHE09_Click
//
// 5. Thuộc tính CauHinh.SoLoai3 được dùng ở 2 tệp:
//    - Form1_6_HeThong_TrangChu, trong hàm: CapNhatLabelPhanTram, TinhBang2
//    - Form6_8_CaiDat_TyLeQuyDinhE29, trong hàm: NapCachTinhAsync, kryptonButton_LuuTyLeBCHE09_Click
//
// 6. Thuộc tính CauHinh.TheoSoLuong được dùng ở 2 tệp:
//    - Form1_6_HeThong_TrangChu, trong hàm: CapNhatLabelPhanTram, KhaoSatTyLePhanTramCacDonVi, KryptonDataGridView1_CellClick_HienThiThongBao,
//         TinhBang2
//    - Form6_8_CaiDat_TyLeQuyDinhE29, trong hàm: NapCachTinhAsync, kryptonButton_LuuTyLeBCHE09_Click
//
// 7. Thuộc tính CauHinh.Tong được dùng ở 1 tệp:
//    - Form6_8_CaiDat_TyLeQuyDinhE29, trong hàm: NapCachTinhAsync
//
// 8. Hàm Module_ChiTieuSoLuong.CoLuaChon được gọi ở 1 tệp:
//    - Form6_8_CaiDat_TyLeQuyDinhE29, trong hàm: khởi tạo
//
// 9. Hàm Module_ChiTieuSoLuong.Ddl được gọi ở 1 tệp:
//    - Module_CheDoDoiTuong, trong hàm: DamBaoBang
//
// 10. Hàm Module_ChiTieuSoLuong.Doc được gọi ở 2 tệp:
//    - Form1_6_HeThong_TrangChu, trong hàm: CapNhatChiTieuSoLuong
//    - Form6_8_CaiDat_TyLeQuyDinhE29, trong hàm: NapCachTinhAsync
//
// 11. Hàm Module_ChiTieuSoLuong.Ghi được gọi ở 1 tệp:
//    - Form6_8_CaiDat_TyLeQuyDinhE29, trong hàm: SaveQuyDinhTyLeAsync
//
// 12. Hàm Module_ChiTieuSoLuong.XoaBoDem được gọi ở 2 tệp:
//    - Form6_8_CaiDat_TyLeQuyDinhE29, trong hàm: SaveQuyDinhTyLeAsync
//    - Module_CheDoDoiTuong, trong hàm: XoaBoDemDamBao
//
// 13. Hàm Module_QuyDinhTyLe.ApDungE29 được gọi ở 1 tệp:
//    - Form1_6_HeThong_TrangChu, trong hàm: Form1_6_HeThong_TrangChu_Load
//
// 14. Hàm Module_QuyDinhTyLe.DocE29 được gọi ở 1 tệp:
//    - Form1_6_HeThong_TrangChu, trong hàm: Form1_6_HeThong_TrangChu_Load
//
// 15. Hàm Module_QuyDinhTyLe.GetLoaiTapThe được gọi ở 1 tệp:
//    - Form1_6_HeThong_TrangChu, trong hàm: LoadQuyDinhTheoDeNghi
//
// 16. Hàm Module_QuyDinhTyLe.ReloadData được gọi ở 1 tệp:
//    - Form6_8_CaiDat_TyLeQuyDinhE29, trong hàm: kryptonButton_LuuTyLeBCHE09_Click
//
// 17. Lớp PhanSoLuong được dùng ở 1 tệp:
//    - Form6_8_CaiDat_TyLeQuyDinhE29, trong hàm: _soLuong
//
// 18. Hàm PhanSoLuong.HienCachTinh được gọi ở 1 tệp:
//    - Form6_8_CaiDat_TyLeQuyDinhE29, trong hàm: Form6_8_CaiDat_TyLeQuyDinhE29_Load, GanSuKienSoLuong, NapCachTinhAsync
//
// 19. Biến PhanSoLuong.LblTong được dùng ở 1 tệp:
//    - Form6_8_CaiDat_TyLeQuyDinhE29, trong hàm: CapNhatTongSoLuong
//
// 20. Biến PhanSoLuong.RdoSoLuong được dùng ở 1 tệp:
//    - Form6_8_CaiDat_TyLeQuyDinhE29, trong hàm: Form6_8_CaiDat_TyLeQuyDinhE29_Load, GanSuKienSoLuong, LayCachTinhTuForm, NapCachTinhAsync
//
// 21. Biến PhanSoLuong.RdoTyLe được dùng ở 1 tệp:
//    - Form6_8_CaiDat_TyLeQuyDinhE29, trong hàm: GanSuKienSoLuong, NapCachTinhAsync
//
// 22. Biến PhanSoLuong.TxtSo được dùng ở 1 tệp:
//    - Form6_8_CaiDat_TyLeQuyDinhE29, trong hàm: CapNhatTongSoLuong, GanSuKienSoLuong, LayCachTinhTuForm, NapCachTinhAsync
//
// 23. Hàm ThemPhanSoLuong được gọi ở 1 tệp:
//    - Form6_8_CaiDat_TyLeQuyDinhE29, trong hàm: khởi tạo
//
// 24. Hàm VienFocus được gọi ở 1 tệp:
//    - Form6_8_CaiDat_TyLeQuyDinhE29, trong hàm: TextBox_Enter, TextBox_Leave
// HẾT TÓM TẮT MODULE Module_GiaoDien_6_8_CaiDat_TyLeQuyDinhE29
using System.Diagnostics;
using Color = System.Drawing.Color;
using Font = System.Drawing.Font;
using Microsoft.Data.Sqlite;
namespace PhanMemThiDua2026
{
    // =====================================================================================
    //  GIAO DIỆN "KIỂU TRANG WEB" CHO Form6_8_CaiDat_TyLeQuyDinhE29 (Cập nhật tỷ lệ theo quy định) — CHỈ TRÌNH BÀY, KHÔNG CÓ LOGIC NGHIỆP VỤ
    //  Cùng ngôn ngữ thiết kế với Form1_6_HeThong_TrangChu / Form1_9_HeThong_NhatKy / Form6_9_CaiDat_TyLeBanChiHuy: nền trang xám nhạt, thẻ trắng bo góc có tiêu đề,
    //  bảng nhập có khung bo tròn liền mạch + dải tiêu đề tím nhạt, nút theme tím, ô nhập bo góc viền tím khi đang gõ.
    //
    //  - Lớp static độc lập, không tạo .resx, KHÔNG cần sửa .csproj, KHÔNG sửa Designer.
    //  - Dùng lại TheBoGocF4 (thẻ bo góc) của Module_GiaoDien_1_6_HeThong_TrangChu.cs, chỉ dùng các thuộc tính
    //    Name / Dock / Margin / TieuDe / Padding giống hệt Module_GiaoDien_1_9_HeThong_NhatKy.
    //  - Tìm control theo Name (không phụ thuộc private) => không đổi tên/kiểu/sự kiện của control nào.
    //  - Mọi bước bọc try/catch: lỗi trình bày không bao giờ làm form không mở được.
    //
    //  LƯU Ý RIÊNG CỦA Form6_8_CaiDat_TyLeQuyDinhE29: DoiTenGroupBox() (chạy trong Load, sau khi nạp CSDL) vẫn ghi tên trung đoàn vào
    //  groupBox_TyLeTheoQuyDinh.Text. Vì vậy module KHÔNG xóa GroupBox: chỉ gỡ nó khỏi form (không hiển thị) và
    //  theo dõi sự kiện TextChanged để chép chữ đó lên tiêu đề của thẻ => không phải sửa DoiTenGroupBox.
    //
    //  Dùng trong Form6_8_CaiDat_TyLeQuyDinhE29:
    //     constructor, ngay SAU InitializeComponent():   Module_GiaoDien_6_8_CaiDat_TyLeQuyDinhE29.ApDung(this);
    //     TextBox_Enter / TextBox_Leave:                  Module_GiaoDien_6_8_CaiDat_TyLeQuyDinhE29.VienFocus(tb, true / false);
    // =====================================================================================
    internal static class Module_GiaoDien_6_8_CaiDat_TyLeQuyDinhE29
    {
        // ---------- Bảng màu / font: lấy đúng giá trị của Form1_6_HeThong_TrangChu / Form1_9_HeThong_NhatKy ----------
        private static readonly Color MauNen = Color.FromArgb(244, 246, 250);
        private static readonly Color MauChuNhan = Color.FromArgb(71, 85, 105);
        private static readonly Color MauChuDam = Color.FromArgb(30, 41, 59);
        private static readonly Color MauVienO = Color.FromArgb(203, 213, 225);
        private static readonly Color MauVienChon = Color.FromArgb(139, 92, 246);
        private static readonly Color MauTieuDeBang = Color.FromArgb(238, 232, 255);
        private static readonly Color MauChuTieuDeBang = Color.FromArgb(75, 20, 130);
        private static readonly Color MauVienBang = Color.FromArgb(221, 214, 254);
        private static readonly Color MauKeDong = Color.FromArgb(235, 238, 243);
        private static readonly Font FontNhan = new Font(Module_HeThong.TenFontHeThong, 9F, FontStyle.Regular, GraphicsUnit.Point);
        private static readonly Font FontNhanBang = new Font(Module_HeThong.TenFontHeThongDam, 9.5F, FontStyle.Regular, GraphicsUnit.Point);
        private static readonly Font FontO = new Font(Module_HeThong.TenFontHeThongDam, 10F, FontStyle.Regular, GraphicsUnit.Point);
        private static readonly Font FontNut = new Font(Module_HeThong.TenFontHeThongDam, 9F, FontStyle.Regular, GraphicsUnit.Point);
        private const int BanKinhBang = 10;        // bán kính góc bo của khung bảng nhập
        private const int CaoDauBang = 44;         // chiều cao hàng tiêu đề của bảng nhập
        private const int CaoChanTrang = 56;       // hàng chứa thông báo + nút Lưu
        private const int CaoTrangThai = 34;       // thanh trạng thái
        // Tiêu đề thẻ lúc mới mở (trước khi DoiTenGroupBox điền tên trung đoàn); bản gốc hiện chữ thiết kế "Ten groupbox"
        private const string TieuDeMacDinh = "Tỷ lệ theo quy định";
        // (Nền, Hover, Nhấn, Viền, Chữ) — theme tím của Form1_6_HeThong_TrangChu: nút chính (tím đậm một nấc)
        private static readonly (Color Nen, Color Hover, Color Down, Color Vien, Color Chu) NutTimDam =
            (Color.FromArgb(221, 214, 254), Color.FromArgb(196, 181, 253), Color.FromArgb(167, 139, 250), Color.FromArgb(167, 139, 250), Color.FromArgb(91, 33, 182));
        // ===================== ĐIỂM VÀO =====================
        // Trong Module_GiaoDien_6_8_CaiDat_TyLeQuyDinhE29.cs
        public static void ApDung(Form f)
        {
            // 17/12: chụp trước khi module đặt px 100%; HieuChinh ngay sau (TRƯỚC ThemPhanSoLuong - phần đó tự nhân DPI) => không nhân 2 lần
            var chupDpi = Module_TyLeDpi.Chup(f);
            // Tạm dừng dàn trang cả cây control: chỉ dàn 1 lượt khi xong (đo 16/12: tránh dàn lại sau từng lần gán lề/phông/cột)
            Module_TamDungBoCuc.ChayKhongDanTrang(f, () =>
            {
                f.SuspendLayout();
                try
                {
                    f.BackColor = MauNen;
                    An(() => DinhBoCuc(f), "BoCuc");
                    An(() => DinhBangNhap(f), "BangNhap");
                    An(() => DinhChanTrang(f), "ChanTrang");
                    An(() => DinhThanhTrangThai(f), "TrangThai");
                    // Tăng chiều rộng form từ 830 lên 870 để cột cuối có không gian thoải mái
                    An(() => f.ClientSize = new Size(870, 352), "KichThuoc");
                }
                finally
                {
                    f.ResumeLayout(true);
                }
            });
            Module_TyLeDpi.HieuChinh(f, chupDpi);   // 125%/150%: hàng/cột/nút/lưới/ClientSize/nhãn đặt bằng px 100% => nhân DPI; 100% không đổi
        }
        private static void DinhBangNhap(Form f)
        {
            var luoi = Tim<TableLayoutPanel>(f, "tableLayoutPanel12");
            if (luoi == null) return;
            Module_HeThong.BatDoubleBuffer(luoi);
            luoi.BackColor = Color.White;
            luoi.CellBorderStyle = TableLayoutPanelCellBorderStyle.None;
            // Hàng 0 = tiêu đề cột (cao cố định); các hàng còn lại chia đều
            luoi.RowStyles.Clear();
            luoi.RowStyles.Add(new RowStyle(SizeType.Absolute, CaoDauBang));
            for (int i = 1; i < luoi.RowCount; i++)
                luoi.RowStyles.Add(new RowStyle(SizeType.Percent, 100F / (luoi.RowCount - 1)));
            // ĐIỀU CHỈNH TỶ LỆ CỘT: Cột 0 (nhãn) 22%, các cột Loại 1-4 mỗi cột 13.5%, cột cuối (Không phân loại) 22%
            luoi.ColumnStyles.Clear();
            luoi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22.0F)); // Cột nhãn tập thể/cá nhân
            luoi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 13.5F)); // Loại 1
            luoi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 13.5F)); // Loại 2
            luoi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 13.5F)); // Loại 3
            luoi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 13.5F)); // Loại 4
            luoi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 24.0F)); // Không phân loại (Kéo rộng ra)
            foreach (Control c in luoi.Controls)
            {
                int hang = luoi.GetRow(c);
                int cot = luoi.GetColumn(c);
                switch (c)
                {
                    case Label lb:
                        lb.AutoSize = true;
                        lb.Font = FontNhanBang;
                        lb.BackColor = hang == 0 ? MauTieuDeBang : Color.White;
                        lb.ForeColor = hang == 0 ? MauChuTieuDeBang : MauChuDam;
                        lb.Anchor = cot == 0 ? AnchorStyles.Left : AnchorStyles.None;
                        lb.Margin = cot == 0 ? new Padding(16, 0, 3, 0) : new Padding(3);
                        break;
                    case Krypton.Toolkit.KryptonTextBox tb:
                        tb.Anchor = AnchorStyles.None;
                        tb.Width = Module_BoCucThichUng.Px(f, 84);   // ô nhập không nằm trong bản chụp DPI => nhân trực tiếp
                        tb.Margin = new Padding(3);
                        tb.StateCommon.Back.Color1 = Color.White;
                        KieuOKrypton(tb.StateCommon.Border, tb.StateActive.Border);
                        tb.StateCommon.Content.Font = FontO;
                        tb.StateCommon.Content.Color1 = MauChuDam;
                        break;
                }
            }
            luoi.CellPaint += VeBangNhap;
            luoi.Invalidate();
        }
        private static void An(Action viec, string ten)
        {
            try { viec(); }
            catch (Exception ex) { Debug.WriteLine($"[Module_GiaoDien_6_8_CaiDat_TyLeQuyDinhE29.{ten}] {ex.Message}"); }
        }
        private static T? Tim<T>(Control goc, string ten) where T : Control
            => goc.Controls.Find(ten, true).OfType<T>().FirstOrDefault();
        // ===================== BỐ CỤC TỔNG =====================
        // Bản gốc: Form > [GroupBox (đỏ, in nghiêng) > tableLayoutPanel1 (3 hàng chia theo %, hàng 3 trống) | statusStrip1 dock đáy].
        // Mới: bảng nhập nằm trong 1 thẻ trắng bo góc (tiêu đề = chữ của GroupBox); hàng nút nằm dưới thẻ;
        // thanh trạng thái vào đúng hàng 3 còn trống của tableLayoutPanel1. Cả 3 hàng có chiều cao cố định / ăn hết,
        // không còn co giãn theo %. Các control gốc được GIỮ NGUYÊN, chỉ đổi chỗ chứa.
        private static void DinhBoCuc(Form f)
        {
            var gb = Tim<GroupBox>(f, "groupBox_TyLeTheoQuyDinh");
            var t1 = Tim<TableLayoutPanel>(f, "tableLayoutPanel1");
            var luoi = Tim<TableLayoutPanel>(f, "tableLayoutPanel12");
            var ss = Tim<StatusStrip>(f, "statusStrip1");
            if (gb == null || t1 == null || luoi == null || ss == null) return;
            var the = new TheBoGocF4
            {
                Name = "the_tableLayoutPanel12",
                Dock = DockStyle.Fill,
                Margin = new Padding(0),
                TieuDe = TieuDeMacDinh,
                Padding = new Padding(12, 36, 12, 10)      // 36 = vùng tiêu đề thẻ
            };
            t1.SuspendLayout();
            the.SuspendLayout();
            try
            {
                luoi.Dock = DockStyle.Fill;
                luoi.Margin = new Padding(0);
                the.Controls.Add(luoi);                    // luoi rời khỏi ô (0,0) của t1
                t1.Controls.Add(the, 0, 0);                // thẻ vào đúng ô đó
                ss.Dock = DockStyle.Fill;
                ss.Margin = new Padding(0);
                t1.Controls.Add(ss, 0, 2);                 // thanh trạng thái rời form, vào hàng 3 của t1
                t1.BackColor = MauNen;
                t1.Margin = new Padding(0);
                t1.Padding = new Padding(12, 10, 12, 4);
                t1.Dock = DockStyle.Fill;
                t1.RowStyles.Clear();
                t1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
                t1.RowStyles.Add(new RowStyle(SizeType.Absolute, CaoChanTrang));
                t1.RowStyles.Add(new RowStyle(SizeType.Absolute, CaoTrangThai));
                // Gỡ GroupBox khỏi form nhưng KHÔNG hủy: DoiTenGroupBox() còn ghi Text / ForeColor / Font vào nó.
                // Mỗi lần Text đổi thì chép lên tiêu đề thẻ.
                gb.Controls.Remove(t1);
                f.Controls.Add(t1);
                f.Controls.Remove(gb);
                gb.TextChanged += (s, e) =>
                {
                    the.TieuDe = gb.Text;
                    the.Invalidate();
                };
                f.Disposed += (s, e) => gb.Dispose();      // GroupBox không còn cha => tự hủy cùng form
            }
            finally
            {
                the.ResumeLayout(false);
                t1.ResumeLayout(true);
            }
        }
        // ===================== BẢNG NHẬP TỶ LỆ =====================
        // Vẽ dải tiêu đề tím nhạt (bo 2 góc trên), đường kẻ giữa các dòng và khung bo tròn liền mạch quanh bảng.
        // Nền bảng và nền thẻ cùng màu trắng nên 4 góc vuông của bảng không lộ ra ngoài khung bo.
        private static void VeBangNhap(object? sender, TableLayoutCellPaintEventArgs e)
            => Module_GiaoDienChung.VeKhungBangNhap(sender, e, BanKinhBang, MauTieuDeBang, MauKeDong, MauVienBang);
        // ===================== HÀNG NÚT: THÔNG BÁO + LƯU =====================
        private static void DinhChanTrang(Form f)
        {
            var t2 = Tim<TableLayoutPanel>(f, "tableLayoutPanel2");
            if (t2 != null)
            {
                t2.BackColor = MauNen;
                t2.Margin = new Padding(0);
                t2.ColumnStyles.Clear();
                t2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
                t2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 200F));
            }
            var nut = Tim<Krypton.Toolkit.KryptonButton>(f, "kryptonButton_LuuTyLeBCHE09");
            if (nut != null)
            {
                KieuNut(nut, NutTimDam);
                nut.Anchor = AnchorStyles.Right;
                nut.Size = new Size(184, 34);
                nut.Margin = new Padding(0, 0, 4, 0);
            }
            // Dòng thông báo (chữ + màu do logic của form điền)
            var tb = Tim<Label>(f, "label1_ThongBao");
            if (tb != null)
            {
                tb.Font = FontNhan;
                tb.BackColor = MauNen;
                tb.ForeColor = MauChuNhan;
                tb.Anchor = AnchorStyles.Left;
                tb.Margin = new Padding(6, 0, 6, 0);
                tb.MaximumSize = new Size(600, 0);
            }
        }
        // ===================== THANH TRẠNG THÁI =====================
        private static void DinhThanhTrangThai(Form f)
        {
            var ss = Tim<StatusStrip>(f, "statusStrip1");
            if (ss == null) return;
            ss.BackColor = Color.White;
            ss.ForeColor = MauChuNhan;
            ss.SizingGrip = false;
            ss.Padding = new Padding(10, 0, 10, 0);
            foreach (var ten in new[] { "toolStripStatusLabel1", "toolStripStatusLabel2" })
            {
                var it = ss.Items.Find(ten, false).FirstOrDefault();
                if (it == null) continue;
                it.Font = FontNhan;
                it.ForeColor = MauChuNhan;
            }
        }
        // ===================== CÁCH TÍNH CHỈ TIÊU (chỉ Tân binh / Học viên, control dựng bằng mã) =====================
        private const int CaoTheCachTinh = 84;     // thẻ chọn cách tính (gồm 8px khe dưới)

        /// <summary>Các control chọn cách tính + bảng nhập số lượng; nạp / lưu / kiểm tra do Form6_8_CaiDat_TyLeQuyDinhE29 làm.</summary>
        internal sealed class PhanSoLuong
        {
            public RadioButton RdoTyLe = null!, RdoSoLuong = null!;
            public readonly Krypton.Toolkit.KryptonTextBox[] TxtSo = new Krypton.Toolkit.KryptonTextBox[3];   // Loại 1, Loại 2 riêng, Loại 3
            public Label LblTong = null!;
            internal Control BangTyLe = null!, BangSoLuong = null!;
            internal TheBoGocF4? TheBang;
            private string? _tieuDeTyLe;
            private string TieuDeSoLuong => $"CHỈ TIÊU THEO SỐ LƯỢNG CỤ THỂ - THI ĐUA {Module_CheDoDoiTuong.TenDoiTuongHienTai.ToUpperInvariant()}";
            /// <summary>Chỉ hiện đúng một trong hai bảng nhập; tiêu đề thẻ theo cách tính. Gọi lại sau khi form đặt tiêu đề (DoiTenGroupBox).</summary>
            public void HienCachTinh(bool soLuong)
            {
                BangSoLuong.Visible = soLuong;
                BangTyLe.Visible = !soLuong;
                if (TheBang == null) return;
                if (TheBang.TieuDe != TieuDeSoLuong) _tieuDeTyLe = TheBang.TieuDe;   // nhớ tiêu đề bảng tỷ lệ (tên đơn vị + QUY ĐỊNH)
                TheBang.TieuDe = soLuong ? TieuDeSoLuong : _tieuDeTyLe ?? TheBang.TieuDe;
                TheBang.Invalidate();
            }
        }

        /// <summary>Gọi SAU ApDung(f): thêm thẻ "cách tính chỉ tiêu" lên trên và bảng nhập số lượng cùng chỗ với bảng tỷ lệ.</summary>
        public static PhanSoLuong ThemPhanSoLuong(Form f)
        {
            var t1 = Tim<TableLayoutPanel>(f, "tableLayoutPanel1") ?? throw new InvalidOperationException("Form6_8_CaiDat_TyLeQuyDinhE29 thiếu tableLayoutPanel1.");
            var luoi = Tim<TableLayoutPanel>(f, "tableLayoutPanel12") ?? throw new InvalidOperationException("Form6_8_CaiDat_TyLeQuyDinhE29 thiếu tableLayoutPanel12.");
            float k = f.DeviceDpi / 96f;
            int S(int v) => (int)Math.Round(v * k);
            var p = new PhanSoLuong { BangTyLe = luoi };
            Label Nhan(string chu, Font? font = null) => new()
            {
                Text = chu, AutoSize = true, Anchor = AnchorStyles.Left, Font = font ?? FontNhanBang,
                ForeColor = MauChuDam, BackColor = Color.White, Margin = new Padding(S(4), 0, S(6), 0)
            };

            // ---- Thẻ trên: cách tính ----
            var the = new TheBoGocF4
            {
                Name = "the_CachTinhChiTieu",
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 0, S(8)),
                TieuDe = "Cách tính chỉ tiêu phân loại",
                Padding = new Padding(S(12), S(34), S(12), S(6))
            };
            var tren = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, BackColor = Color.White, Margin = new Padding(0) };
            tren.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, S(160)));
            tren.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tren.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            var chon = new FlowLayoutPanel { AutoSize = true, WrapContents = false, Anchor = AnchorStyles.Left, BackColor = Color.White, Margin = new Padding(0) };
            RadioButton Radio(string ten, string chu) => new()
            {
                Name = ten, Text = chu, AutoSize = true, Font = FontNhan, ForeColor = MauChuDam, BackColor = Color.White,
                Cursor = Cursors.Hand, Margin = new Padding(S(4), 0, S(24), 0)
            };
            p.RdoTyLe = Radio("radioButton_TheoTyLe", "Theo tỷ lệ % quy định");
            p.RdoSoLuong = Radio("radioButton_TheoSoLuong", "Theo số lượng cụ thể (chung cả đơn vị)");
            chon.Controls.Add(p.RdoTyLe);
            chon.Controls.Add(p.RdoSoLuong);
            tren.Controls.Add(Nhan("Cách tính chỉ tiêu"), 0, 0);
            tren.Controls.Add(chon, 1, 0);
            the.Controls.Add(tren);

            // ---- Bảng nhập số lượng (nằm cùng thẻ với bảng tỷ lệ) ----
            var so = new TableLayoutPanel
            {
                Name = "tableLayoutPanel_SoLuong", Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 4,
                BackColor = Color.White, Margin = new Padding(0), Visible = false
            };
            so.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, S(230)));
            so.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, S(110)));
            so.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            for (int i = 0; i < 4; i++) so.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            string[] nhan = { Module_HeThong.Loai_1, $"{Module_HeThong.Loai_2} (không gồm {Module_HeThong.Loai_1})", Module_HeThong.Loai_3 };
            for (int i = 0; i < 3; i++)
            {
                var o = new Krypton.Toolkit.KryptonTextBox
                {
                    Name = $"textBox_SoLoai{i + 1}", Width = S(90), MaxLength = 5, Anchor = AnchorStyles.Left,
                    TextAlign = HorizontalAlignment.Center, Margin = new Padding(S(3), 0, S(3), 0), TabIndex = i
                };
                o.StateCommon.Back.Color1 = Color.White;
                KieuOKrypton(o.StateCommon.Border, o.StateActive.Border);
                o.StateCommon.Content.Font = FontO;
                o.StateCommon.Content.Color1 = MauChuDam;
                p.TxtSo[i] = o;
                so.Controls.Add(Nhan(nhan[i]), 0, i);
                so.Controls.Add(o, 1, i);
                so.Controls.Add(Nhan("đồng chí", FontNhan), 2, i);
            }
            p.LblTong = Nhan("", FontNhan);
            so.Controls.Add(p.LblTong, 0, 3);
            so.SetColumnSpan(p.LblTong, 3);
            p.BangSoLuong = so;
            if (luoi.Parent is TheBoGocF4 theBang) { theBang.Controls.Add(so); p.TheBang = theBang; }
            else t1.Controls.Add(so, 0, t1.GetRow(luoi));   // phòng khi thẻ bọc bảng không dựng được

            // ---- Chèn thẻ trên vào hàng đầu của bố cục ----
            t1.SuspendLayout();
            var cacCon = t1.Controls.Cast<Control>().OrderByDescending(c => t1.GetRow(c)).ToList();
            t1.RowCount += 1;
            t1.RowStyles.Insert(0, new RowStyle(SizeType.Absolute, S(CaoTheCachTinh)));
            foreach (var c in cacCon) t1.SetRow(c, t1.GetRow(c) + 1);
            t1.Controls.Add(the, 0, 0);
            t1.ResumeLayout(true);
            f.ClientSize = new Size(f.ClientSize.Width, f.ClientSize.Height + S(CaoTheCachTinh));
            return p;
        }

        // ===================== Ô NHẬP: VIỀN KHI ĐANG GÕ =====================
        /// <summary>
        /// Viền ô nhập khi vào / rời ô. Gọi từ TextBox_Enter / TextBox_Leave của Form6_8_CaiDat_TyLeQuyDinhE29 để màu viền đồng bộ theme tím
        /// (bản gốc tô xanh dương và đổi góc bo 8 -> 4 nên bị "nhảy" hình).
        /// </summary>
        public static void VienFocus(Krypton.Toolkit.KryptonTextBox tb, bool dangNhap)
        {
            var v = tb.StateCommon.Border;
            v.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.All;
            v.Rounding = 8F;
            v.Width = dangNhap ? 2 : 1;
            Color mau = dangNhap ? MauVienChon : MauVienO;
            v.Color1 = mau;
            v.Color2 = mau;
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

// ════════════════════ Phần gộp từ Module_QuyDinhTyLe.cs (2026-12-09) ════════════════════
namespace PhanMemThiDua2026
{
    internal static class Module_QuyDinhTyLe
    {
        // BIẾN TOÀN CỤC – FORM4 DÙNG TRỰC TIẾP
        //TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026
        public static Dictionary<string, int[]> DeNghiMapping { get; private set; }
            = new Dictionary<string, int[]>();
        private static readonly int[] IDS = { 1, 2, 3 };
        // Bảng mà DeNghiMapping đang chứa số liệu. Mỗi chế độ (CBCS / Tân binh / Học viên) có bảng tỷ lệ riêng:
        // đổi chế độ ở Form6_1_CaiDat_TrangChinh => tên bảng khác => GetLoaiTapThe tự đọc lại (trước đây giữ mãi số của chế độ lúc mở Form1_6_HeThong_TrangChu).
        private static volatile string? _bangDangNap;
        // LOAD E29: CSDL → TextBox Form6_1_CaiDat_TrangChinh + Dictionary
        // HÀM TRỢ GIÚP ĐỂ LẤY TÊN BẢNG LINH HOẠT
        private static string TenBangHienTai => Module_CheDoDoiTuong.BangQuyDinhTyLe;   // QuyDinhTyLe / _TanBinh / _HocVien
        /// <summary>Kết quả đọc E29 (không chứa control nào: tạo được ở luồng nền).</summary>
        internal sealed class KetQuaE29
        {
            public required Dictionary<string, int[]> Mapping { get; init; }
            public required bool[] CoDong { get; init; }
            public string? TenBang { get; init; }
        }
        /// <summary>Gán kết quả E29 cho DeNghiMapping (thay nguyên bảng 1 lần: nơi đọc không bao giờ thấy bảng đang dở).</summary>
        public static void ApDungE29(KetQuaE29? kq)
        {
            if (kq == null) return;
            DeNghiMapping = kq.Mapping;
            _bangDangNap = kq.TenBang;
        }
        /// <summary>
        /// Phần CSDL của LoadE29, KHÔNG đụng giao diện -> gọi được trong Task.Run.
        /// Form1_6_HeThong_TrangChu gọi hàm này ở luồng nền: trước đây LoadE29 chạy ngay trong Form1_6_HeThong_TrangChu_Load trên luồng giao diện
        /// (mở SQLite 2 lần + 1 giao dịch GHI CREATE/INSERT + 15 lần Controls.Find đệ quy không tìm thấy gì)
        /// đúng lúc Form1_5_HeThong_KhungChinh đang chờ hiện sau khi bấm Đăng nhập.
        /// </summary>
        public static KetQuaE29? DocE29()
        {
            string csdlPath = Module_DanduongGPS.DuongDanCSDL2;
            if (string.IsNullOrWhiteSpace(csdlPath)) return null;
            bool[] coDong = new bool[IDS.Length];
            int[] loai1 = new int[3];
            int[] loai2 = new int[3];
            int[] loai3 = new int[3];
            int[] loai4 = new int[3];
            int[] khongPL = new int[3];
            // Dùng Mode=ReadWriteCreate để cho phép tự động tạo bảng nếu chưa có
            using var conn = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(csdlPath));
            conn.Open();
            string tableName = TenBangHienTai;
            // Đảm bảo bảng luôn tồn tại trước khi đọc (Chống lỗi văng phần mềm)
            using (var cmdCreate = conn.CreateCommand())
            {
                cmdCreate.CommandText = $@"
                CREATE TABLE IF NOT EXISTS [{tableName}] (
                    ID INTEGER NOT NULL,
                    TenLoaiTapThe TEXT,
                    Loai_1 TEXT,
                    Loai_2 TEXT,
                    Loai_3 TEXT,
                    Loai_4 TEXT,
                    Khong_PL TEXT,
                    PRIMARY KEY(ID AUTOINCREMENT)
                );
                INSERT OR IGNORE INTO [{tableName}] (ID, TenLoaiTapThe, Loai_1, Loai_2, Loai_3, Loai_4, Khong_PL) 
                VALUES 
                (1, 'Loại 1', '0', '0', '0', '0', '0'),
                (2, 'Loại 2', '0', '0', '0', '0', '0'),
                (3, 'Loại 3', '0', '0', '0', '0', '0');";
                cmdCreate.ExecuteNonQuery();
            }
            for (int row = 0; row < IDS.Length; row++)
            {
                int id = IDS[row];
                using var cmd = conn.CreateCommand();
                cmd.CommandText = $@"SELECT Loai_1,Loai_2,Loai_3,Loai_4,Khong_PL 
                            FROM [{tableName}] WHERE ID=@id";
                cmd.Parameters.AddWithValue("@id", id);
                using var rd = cmd.ExecuteReader();
                if (!rd.Read()) continue;
                loai1[row] = int.TryParse(rd["Loai_1"]?.ToString(), out int v1) ? v1 : 0;
                loai2[row] = int.TryParse(rd["Loai_2"]?.ToString(), out int v2) ? v2 : 0;
                loai3[row] = int.TryParse(rd["Loai_3"]?.ToString(), out int v3) ? v3 : 0;
                loai4[row] = int.TryParse(rd["Loai_4"]?.ToString(), out int v4) ? v4 : 0;
                khongPL[row] = int.TryParse(rd["Khong_PL"]?.ToString(), out int v5) ? v5 : 0;
                coDong[row] = true;
            }
            return new KetQuaE29
            {
                CoDong = coDong,
                TenBang = tableName,
                Mapping = new Dictionary<string, int[]>
                {
                    ["Loai1_TapThe"] = loai1,
                    ["Loai2_TapThe"] = loai2,
                    ["Loai3_TapThe"] = loai3,
                    ["Loai4_TapThe"] = loai4,
                    ["KhongPL_TapThe"] = khongPL,
                }
            };
        }
        public static void ReloadData()
        {
            string csdlPath = Module_DanduongGPS.DuongDanCSDL2;
            if (string.IsNullOrWhiteSpace(csdlPath)) return;
            int[] loai1 = new int[3];
            int[] loai2 = new int[3];
            int[] loai3 = new int[3];
            int[] loai4 = new int[3];
            int[] khongPL = new int[3];
            using var conn = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(csdlPath));
            conn.Open();
            string tableName = TenBangHienTai;
            using (var cmdCreate = conn.CreateCommand())
            {
                cmdCreate.CommandText = $@"
                CREATE TABLE IF NOT EXISTS [{tableName}] (
                    ID INTEGER NOT NULL,
                    TenLoaiTapThe TEXT,
                    Loai_1 TEXT,
                    Loai_2 TEXT,
                    Loai_3 TEXT,
                    Loai_4 TEXT,
                    Khong_PL TEXT,
                    PRIMARY KEY(ID AUTOINCREMENT)
                );
                INSERT OR IGNORE INTO [{tableName}] (ID, TenLoaiTapThe, Loai_1, Loai_2, Loai_3, Loai_4, Khong_PL) 
                VALUES 
                (1, 'Loại 1', '0', '0', '0', '0', '0'),
                (2, 'Loại 2', '0', '0', '0', '0', '0'),
                (3, 'Loại 3', '0', '0', '0', '0', '0');";
                cmdCreate.ExecuteNonQuery();
            }
            for (int row = 0; row < 3; row++)
            {
                int id = row + 1;
                using var cmd = conn.CreateCommand();
                cmd.CommandText = $@"SELECT Loai_1,Loai_2,Loai_3,Loai_4,Khong_PL 
                            FROM [{tableName}] WHERE ID=@id";
                cmd.Parameters.AddWithValue("@id", id);
                using var rd = cmd.ExecuteReader();
                if (!rd.Read()) continue;
                loai1[row] = int.TryParse(rd["Loai_1"]?.ToString(), out int v1) ? v1 : 0;
                loai2[row] = int.TryParse(rd["Loai_2"]?.ToString(), out int v2) ? v2 : 0;
                loai3[row] = int.TryParse(rd["Loai_3"]?.ToString(), out int v3) ? v3 : 0;
                loai4[row] = int.TryParse(rd["Loai_4"]?.ToString(), out int v4) ? v4 : 0;
                khongPL[row] = int.TryParse(rd["Khong_PL"]?.ToString(), out int v5) ? v5 : 0;
            }
            // Thay nguyên bảng 1 lần (không Clear rồi điền dần: nơi đọc không thấy bảng rỗng / đang dở)
            DeNghiMapping = new Dictionary<string, int[]>
            {
                ["Loai1_TapThe"] = loai1,
                ["Loai2_TapThe"] = loai2,
                ["Loai3_TapThe"] = loai3,
                ["Loai4_TapThe"] = loai4,
                ["KhongPL_TapThe"] = khongPL,
            };
            _bangDangNap = tableName;
        }
        public static int[] GetLoaiTapThe(string key)
                {
                    if (DeNghiMapping.Count == 0 ||
                        !string.Equals(_bangDangNap, TenBangHienTai, StringComparison.Ordinal))
                        ReloadData();
                    return DeNghiMapping.TryGetValue(key, out var v)
                        ? v
                        : new int[] { 0, 0, 0, 0, 0 };
                }
    }

    /// <summary>
    /// CÁCH TÍNH CHỈ TIÊU của Tân binh / Học viên (chọn 1 trong 2 ở Form6_8_CaiDat_TyLeQuyDinhE29):
    ///   Theo tỷ lệ %       : như cũ (bảng QuyDinhTyLe_* theo đề nghị tập thể, Module_TyLeBang2.Tinh).
    ///   Theo số lượng cụ thể: MỘT bộ số chung cho cả cơ quan, không phụ thuộc đề nghị tập thể;
    ///                         Loại 2 là Loại 2 RIÊNG (không gồm Loại 1) => Loại 1 + Loại 2 + Loại 3 = số người xét.
    /// CBCS luôn theo tỷ lệ % (không có bảng). Số lượng là chỉ tiêu toàn cơ quan nên Bảng 1 Trang chủ không đối chiếu từng đơn vị.
    /// </summary>
    internal static class Module_ChiTieuSoLuong
    {
        private const string CachTyLe = "TyLe";
        private const string CachSoLuong = "SoLuong";
        public readonly record struct CauHinh(bool TheoSoLuong, int SoLoai1, int SoLoai2, int SoLoai3)
        {
            public int Tong => SoLoai1 + SoLoai2 + SoLoai3;
        }
        /// <summary>Chế độ có lựa chọn số lượng hay không (chỉ Tân binh, Học viên).</summary>
        public static bool CoLuaChon(CheDoDoiTuong c) => c != CheDoDoiTuong.CBCS;
        public static string Ddl(CheDoDoiTuong c) => $@"CREATE TABLE IF NOT EXISTS ""{Module_CheDoDoiTuong.ChiTieuSoLuong(c)}"" (
    ""ID"" INTEGER NOT NULL, ""CachTinh"" TEXT NOT NULL DEFAULT '{CachTyLe}',
    ""SoLoai1"" INTEGER NOT NULL DEFAULT 0, ""SoLoai2"" INTEGER NOT NULL DEFAULT 0, ""SoLoai3"" INTEGER NOT NULL DEFAULT 0,
    PRIMARY KEY(""ID""));";

        private static readonly Dictionary<CheDoDoiTuong, CauHinh> _boDem = new();
        /// <summary>Cài đặt của chế độ đang chạy (có bộ đệm).</summary>
        public static CauHinh Hien => Doc(Module_CheDoDoiTuong.Hien);
        /// <summary>Cài đặt của chế độ <paramref name="c"/> (có bộ đệm). Chưa cài / không đọc được / CBCS => theo tỷ lệ %.</summary>
        public static CauHinh Doc(CheDoDoiTuong c)
        {
            if (!CoLuaChon(c)) return default;
            lock (_boDem) if (_boDem.TryGetValue(c, out var bd)) return bd;
            CauHinh kq = default;
            try
            {
                string db = Module_DanduongGPS.DuongDanCSDL2;
                if (!string.IsNullOrWhiteSpace(db) && File.Exists(db))
                {
                    using var cn = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(db, chiDoc: true));
                    cn.Open();
                    kq = Doc(cn, c);
                }
            }
            catch (Exception ex) { Debug.WriteLine("[Module_ChiTieuSoLuong] Đọc (dùng tỷ lệ %): " + ex.Message); }
            lock (_boDem) _boDem[c] = kq;
            return kq;
        }
        /// <summary>Đọc thẳng từ kết nối (không bộ đệm). Bảng chưa có => theo tỷ lệ %.</summary>
        public static CauHinh Doc(SqliteConnection cn, CheDoDoiTuong c)
        {
            if (!CoLuaChon(c)) return default;
            string bang = Module_CheDoDoiTuong.ChiTieuSoLuong(c);
            if (!Module_HeThong.TonTaiBang(cn, null, bang)) return default;
            using var cmd = cn.CreateCommand();
            cmd.CommandText = $@"SELECT CachTinh, SoLoai1, SoLoai2, SoLoai3 FROM ""{bang}"" WHERE ID = 1";
            using var rd = cmd.ExecuteReader();
            if (!rd.Read()) return default;
            int So(int i) => rd.IsDBNull(i) ? 0 : Math.Max(0, Convert.ToInt32(rd.GetValue(i), System.Globalization.CultureInfo.InvariantCulture));
            string cach = rd.IsDBNull(0) ? "" : rd.GetString(0).Trim();
            return new CauHinh(cach == CachSoLuong, So(1), So(2), So(3));
        }
        /// <summary>Ghi trong giao dịch của nơi gọi (tạo bảng nếu thiếu). Gọi <see cref="XoaBoDem"/> sau khi Commit.</summary>
        public static void Ghi(SqliteConnection cn, SqliteTransaction tran, CheDoDoiTuong c, CauHinh ch)
        {
            if (!CoLuaChon(c)) throw new InvalidOperationException("CBCS chỉ tính chỉ tiêu theo tỷ lệ %.");
            using var cmd = cn.CreateCommand();
            cmd.Transaction = tran;
            cmd.CommandText = Ddl(c) + $@"
INSERT INTO ""{Module_CheDoDoiTuong.ChiTieuSoLuong(c)}"" (ID, CachTinh, SoLoai1, SoLoai2, SoLoai3) VALUES (1, @cach, @l1, @l2, @l3)
ON CONFLICT(ID) DO UPDATE SET CachTinh = excluded.CachTinh, SoLoai1 = excluded.SoLoai1, SoLoai2 = excluded.SoLoai2, SoLoai3 = excluded.SoLoai3;";
            cmd.Parameters.AddWithValue("@cach", ch.TheoSoLuong ? CachSoLuong : CachTyLe);
            cmd.Parameters.AddWithValue("@l1", Math.Max(0, ch.SoLoai1));
            cmd.Parameters.AddWithValue("@l2", Math.Max(0, ch.SoLoai2));
            cmd.Parameters.AddWithValue("@l3", Math.Max(0, ch.SoLoai3));
            cmd.ExecuteNonQuery();
        }
        public static void XoaBoDem()
        {
            lock (_boDem) _boDem.Clear();
        }
    }
}
