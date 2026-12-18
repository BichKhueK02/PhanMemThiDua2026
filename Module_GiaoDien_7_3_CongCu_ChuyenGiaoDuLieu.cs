// TÓM TẮT MODULE Module_GiaoDien_7_3_CongCu_ChuyenGiaoDuLieu (tự sinh bằng công cụ quét Roslyn E:\25. TomTatModule, không sửa tay, chạy lại công cụ để cập nhật)
// Khai báo: Module_GiaoDien_7_3_CongCu_ChuyenGiaoDuLieu (class), TrangThaiTienTrinh (enum), Module_ChuyenGiaoDuLieuWebProgressBar (class)
// Được dùng ở 1 tệp: 1 form.
//    Các form gọi: Form7_3_CongCu_ChuyenGiaoDuLieu
//
// 1. Hàm ApDung được gọi ở 1 tệp:
//    - Form7_3_CongCu_ChuyenGiaoDuLieu, trong hàm: khởi tạo
//
// 2. Lớp Module_ChuyenGiaoDuLieuWebProgressBar được dùng ở 1 tệp:
//    - Form7_3_CongCu_ChuyenGiaoDuLieu, trong hàm: InitializeComponent (Designer), prb_TienTrinhChuyenGiao (Designer)
//
// 3. Hàm Module_ChuyenGiaoDuLieuWebProgressBar.BaoTienDo được gọi ở 1 tệp:
//    - Form7_3_CongCu_ChuyenGiaoDuLieu, trong hàm: ChayCacBuocAsync
//
// 4. Hàm Module_ChuyenGiaoDuLieuWebProgressBar.BatDau được gọi ở 1 tệp:
//    - Form7_3_CongCu_ChuyenGiaoDuLieu, trong hàm: ChayCacBuocAsync, HienThanhTienTrinh
//
// 5. Hàm Module_ChuyenGiaoDuLieuWebProgressBar.DatLai được gọi ở 1 tệp:
//    - Form7_3_CongCu_ChuyenGiaoDuLieu, trong hàm: AnThanhTienTrinhSauKhiXongAsync, GiaiPhongTaiNguonForm
//
// 6. Hàm Module_ChuyenGiaoDuLieuWebProgressBar.HoanTat được gọi ở 1 tệp:
//    - Form7_3_CongCu_ChuyenGiaoDuLieu, trong hàm: BaoLoiHeThongAsync, HienThiKetQuaAsync, ThucThiTacVuAsync
//
// 7. Kiểu enum TrangThaiTienTrinh được dùng ở 1 tệp:
//    - Form7_3_CongCu_ChuyenGiaoDuLieu, trong hàm: HienThiKetQuaAsync
//
// 8. Giá trị TrangThaiTienTrinh.CanhBao được dùng ở 1 tệp:
//    - Form7_3_CongCu_ChuyenGiaoDuLieu, trong hàm: HienThiKetQuaAsync, ThucThiTacVuAsync
//
// 9. Giá trị TrangThaiTienTrinh.Loi được dùng ở 1 tệp:
//    - Form7_3_CongCu_ChuyenGiaoDuLieu, trong hàm: BaoLoiHeThongAsync
//
// 10. Giá trị TrangThaiTienTrinh.ThanhCong được dùng ở 1 tệp:
//    - Form7_3_CongCu_ChuyenGiaoDuLieu, trong hàm: HienThiKetQuaAsync
// HẾT TÓM TẮT MODULE Module_GiaoDien_7_3_CongCu_ChuyenGiaoDuLieu
// Tệp gộp (2026-11-30) từ 2 module: Module_GiaoDien_7_3_CongCu_ChuyenGiaoDuLieu, Module_ChuyenGiaoDuLieuWebProgressBar. Mỗi phần sau phần đầu bắt đầu bằng dòng "═══ Phần gộp từ ...".
using System.Drawing.Drawing2D;
using System.Reflection;
using Color = System.Drawing.Color;
using Font = System.Drawing.Font;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing.Text;
using static PhanMemThiDua2026.Module_HinhVe;
///Phiên bản 2 - ẩn viền bo tròn dưới tiêu đề cấu trúc CSDL, bỏ màu nền 2 ô tùy chọn
namespace PhanMemThiDua2026
{
    // =====================================================================================
    //  GIAO DIỆN "KIỂU TRANG WEB" CỦA Form7_3_CongCu_ChuyenGiaoDuLieu — CHỈ TRÌNH BÀY, KHÔNG CHỨA LOGIC NGHIỆP VỤ
    //  Module độc lập (không phải partial của form) => Visual Studio không sinh thêm file .resx.
    //
    //  Cách dùng: trong constructor Form7_3_CongCu_ChuyenGiaoDuLieu, thêm 1 dòng SAU CÙNG:
    //        Module_GiaoDien_7_3_CongCu_ChuyenGiaoDuLieu.ApDung(this);
    //  - Control (private trong Designer) được lấy theo TÊN bằng reflection => không sửa Designer, tên, kiểu, sự kiện nào.
    //  - Lỗi trình bày không bao giờ làm form không mở được (bọc try/catch).
    //  - Bật double-buffer cho các bảng/danh sách để mở form và đổi kích thước mượt, không nhấp nháy.
    //  - Mọi kích thước (px) viết theo đơn vị thiết kế 96 DPI.
    // =====================================================================================
    internal sealed class Module_GiaoDien_7_3_CongCu_ChuyenGiaoDuLieu
    {
        /// <summary>true = đổi 2 ComboBox sang ô sổ xuống bo tròn (OComboWebF4 trong Module_GiaoDien_1_6_HeThong_TrangChu.cs, giống Form2_2_PhanLoai_DanhSach).
        /// Mặc định tắt vì danh sách mục của 2 ComboBox này bị code form xóa/thêm liên tục; bật lên nếu bạn đã thử và thấy ổn.</summary>
        private const bool DungComboBoTron = false;
        private readonly Form _f;
        // ---------- Control lấy theo tên (cùng tên với Designer) ----------
        private readonly TableLayoutPanel tableLayoutPanel1, tableLayoutPanel2, tableLayoutPanel3, tableLayoutPanel4,
            tableLayoutPanel5, tableLayoutPanel6, tableLayoutPanel7, tableLayoutPanel8, tableLayoutPanel9;
        private readonly PictureBox pictureBox1;
        private readonly Label label1, label2, label3, lbl_TrangThaiHoatDong, label1_TieuDeCauTrucCSDLDangDuocChon;
        private readonly CheckBox chk_BackupTruocKhiChuyen, chk_XoaDuLieuCu, checkBox1_ChonTatCaCacCSDL, checkBox1_ChonTatCaCacCSDLDeNap;
        private readonly ComboBox cbo_ChonCSDL_Nguon, comboBox1_CSDLDeNapVao;
        private readonly CheckedListBox checkedListBox1_clb_DanhSachBang;
        private readonly RichTextBox richTextBox1_ThongTinDatabaseDuocChon;
        private readonly Control prb_TienTrinhChuyenGiao;
        private readonly Krypton.Toolkit.KryptonButton kryptonButton_Dong, kryptonButton1_HuongDanSuDung,
            btn_QuetTimKiem, btn_XuatDuLieuJson, btn_NhapDuLieuJson, kryptonButton2_MoThuMuc;
        public static void ApDung(Form f)
        {
            // Tạm dừng dàn trang cả cây control: chỉ dàn 1 lượt khi xong (đo 16/12: tránh dàn lại sau từng lần gán lề/phông/cột)
            Module_TamDungBoCuc.ChayKhongDanTrang(f, () =>
            {
                try { new Module_GiaoDien_7_3_CongCu_ChuyenGiaoDuLieu(f).Chay(); }
                catch (Exception ex) { System.Diagnostics.Debug.WriteLine("[Module_GiaoDien_7_3_CongCu_ChuyenGiaoDuLieu] " + ex.Message); }
            });
        }
        private Module_GiaoDien_7_3_CongCu_ChuyenGiaoDuLieu(Form f)
        {
            _f = f;
            tableLayoutPanel1 = Lay<TableLayoutPanel>("tableLayoutPanel1");
            tableLayoutPanel2 = Lay<TableLayoutPanel>("tableLayoutPanel2");
            tableLayoutPanel3 = Lay<TableLayoutPanel>("tableLayoutPanel3");
            tableLayoutPanel4 = Lay<TableLayoutPanel>("tableLayoutPanel4");
            tableLayoutPanel5 = Lay<TableLayoutPanel>("tableLayoutPanel5");
            tableLayoutPanel6 = Lay<TableLayoutPanel>("tableLayoutPanel6");
            tableLayoutPanel7 = Lay<TableLayoutPanel>("tableLayoutPanel7");
            tableLayoutPanel8 = Lay<TableLayoutPanel>("tableLayoutPanel8");
            tableLayoutPanel9 = Lay<TableLayoutPanel>("tableLayoutPanel9");
            pictureBox1 = Lay<PictureBox>("pictureBox1");
            label1 = Lay<Label>("label1");
            label2 = Lay<Label>("label2");
            label3 = Lay<Label>("label3");
            lbl_TrangThaiHoatDong = Lay<Label>("lbl_TrangThaiHoatDong");
            label1_TieuDeCauTrucCSDLDangDuocChon = Lay<Label>("label1_TieuDeCauTrucCSDLDangDuocChon");
            chk_BackupTruocKhiChuyen = Lay<CheckBox>("chk_BackupTruocKhiChuyen");
            chk_XoaDuLieuCu = Lay<CheckBox>("chk_XoaDuLieuCu");
            checkBox1_ChonTatCaCacCSDL = Lay<CheckBox>("checkBox1_ChonTatCaCacCSDL");
            checkBox1_ChonTatCaCacCSDLDeNap = Lay<CheckBox>("checkBox1_ChonTatCaCacCSDLDeNap");
            cbo_ChonCSDL_Nguon = Lay<ComboBox>("cbo_ChonCSDL_Nguon");
            comboBox1_CSDLDeNapVao = Lay<ComboBox>("comboBox1_CSDLDeNapVao");
            checkedListBox1_clb_DanhSachBang = Lay<CheckedListBox>("checkedListBox1_clb_DanhSachBang");
            richTextBox1_ThongTinDatabaseDuocChon = Lay<RichTextBox>("richTextBox1_ThongTinDatabaseDuocChon");
            prb_TienTrinhChuyenGiao = Lay<Control>("prb_TienTrinhChuyenGiao");
            kryptonButton_Dong = Lay<Krypton.Toolkit.KryptonButton>("kryptonButton_Dong");
            kryptonButton1_HuongDanSuDung = Lay<Krypton.Toolkit.KryptonButton>("kryptonButton1_HuongDanSuDung");
            btn_QuetTimKiem = Lay<Krypton.Toolkit.KryptonButton>("btn_QuetTimKiem");
            btn_XuatDuLieuJson = Lay<Krypton.Toolkit.KryptonButton>("btn_XuatDuLieuJson");
            btn_NhapDuLieuJson = Lay<Krypton.Toolkit.KryptonButton>("btn_NhapDuLieuJson");
            kryptonButton2_MoThuMuc = Lay<Krypton.Toolkit.KryptonButton>("kryptonButton2_MoThuMuc");
        }
        private T Lay<T>(string ten) where T : class
        {
            var fi = _f.GetType().GetField(ten, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public)
                     ?? throw new MissingFieldException(_f.GetType().Name, ten);
            return (T)fi.GetValue(_f)!;
        }
        // ---------- BẢNG MÀU (cùng tông Slate + Blue với Form2_2_PhanLoai_DanhSach) ----------
        private static readonly Color MauNen = Color.FromArgb(244, 246, 250);
        private static readonly Color MauVienThe = Color.FromArgb(226, 232, 240);
        private static readonly Color MauChuDam = Color.FromArgb(30, 41, 59);
        private static readonly Color MauChuNhan = Color.FromArgb(71, 85, 105);
        private static readonly Color MauChuPhu = Color.FromArgb(100, 116, 139);
        private static readonly Color MauChinh = Color.FromArgb(37, 99, 235);
        private static readonly Color GradientDau = Color.FromArgb(79, 70, 229);
        private static readonly Color GradientCuoi = Color.FromArgb(124, 58, 237);
        private static readonly Font FontTieuDeThe = new(Module_HeThong.TenFontHeThongDam, 9.5F, FontStyle.Regular, GraphicsUnit.Point);
        private static readonly Font FontTieuDeLon = new(Module_HeThong.TenFontHeThongDam, 16F, FontStyle.Regular, GraphicsUnit.Point);
        private static readonly Font FontNhan = new(Module_HeThong.TenFontHeThong, 9F, FontStyle.Regular, GraphicsUnit.Point);
        private static readonly Font FontNhap = new(Module_HeThong.TenFontHeThong, 9.5F, FontStyle.Regular, GraphicsUnit.Point);
        private static readonly Font FontNut = new(Module_HeThong.TenFontHeThongDam, 9F, FontStyle.Regular, GraphicsUnit.Point);
        private static readonly Font FontNoiDung = new(Module_HeThong.TenFontHeThong, 10F, FontStyle.Regular, GraphicsUnit.Point);
        // Bộ màu nút: (Nền, Hover, Nhấn, Viền, Chữ)
        private static readonly (Color Nen, Color Hover, Color Down, Color Vien, Color Chu) NutChinh =
            (Color.FromArgb(37, 99, 235), Color.FromArgb(29, 78, 216), Color.FromArgb(30, 64, 175), Color.FromArgb(37, 99, 235), Color.White);
        private static readonly (Color Nen, Color Hover, Color Down, Color Vien, Color Chu) NutXanhLa =
            (Color.FromArgb(22, 163, 74), Color.FromArgb(21, 128, 61), Color.FromArgb(22, 101, 52), Color.FromArgb(22, 163, 74), Color.White);
        private static readonly (Color Nen, Color Hover, Color Down, Color Vien, Color Chu) NutXanhNhat =
            (Color.FromArgb(239, 246, 255), Color.FromArgb(219, 234, 254), Color.FromArgb(191, 219, 254), Color.FromArgb(191, 219, 254), Color.FromArgb(29, 78, 216));
        private static readonly (Color Nen, Color Hover, Color Down, Color Vien, Color Chu) NutVien =
            (Color.White, Color.FromArgb(248, 250, 252), Color.FromArgb(241, 245, 249), Color.FromArgb(203, 213, 225), Color.FromArgb(51, 65, 85));
        // =====================================================================================
        //  ÁP DỤNG GIAO DIỆN
        // =====================================================================================
        private void Chay()
        {
            _f.SuspendLayout();
            try
            {
                _f.BackColor = MauNen;
                Module_HeThong.BatDoubleBuffer(_f);
                DinhBoCucTong();
                DinhHeader();
                DinhKhoiThan();
                DinhKhoiDieuKhien();
                // Bọc thẻ SAU CÙNG (sau khi đã chỉnh từng control) để giảm số lần bố trí lại
                BocThe(tableLayoutPanel3, new Padding(0, 0, 0, 12), new Padding(18, 0, 18, 0), header: true);
                BocThe(tableLayoutPanel7, new Padding(0, 0, 8, 12), new Padding(14, 10, 14, 12));
                BocThe(richTextBox1_ThongTinDatabaseDuocChon, new Padding(8, 0, 0, 12), new Padding(14, 38, 14, 12),
                    tieuDe: "THÔNG TIN CƠ SỞ DỮ LIỆU");
                BocThe(tableLayoutPanel2, new Padding(0), new Padding(14, 38, 14, 10), tieuDe: "XUẤT / NHẬP DỮ LIỆU");
                foreach (var t in new[] { tableLayoutPanel1, tableLayoutPanel2, tableLayoutPanel3, tableLayoutPanel4, tableLayoutPanel5,
                                          tableLayoutPanel6, tableLayoutPanel7, tableLayoutPanel8, tableLayoutPanel9 })
                    Module_HeThong.BatDoubleBuffer(t);
                Module_HeThong.BatDoubleBuffer(checkedListBox1_clb_DanhSachBang);
            }
            finally
            {
                _f.ResumeLayout(true);
            }
        }
        // ---------- Bố cục tổng: header cố định, thân co giãn, chân cố định ----------
        private void DinhBoCucTong()
        {
            tableLayoutPanel1.BackColor = MauNen;
            tableLayoutPanel1.Padding = new Padding(16, 12, 16, 12);
            tableLayoutPanel1.RowStyles.Clear();
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 76F));   // header
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));   // thân: danh sách + thông tin
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 214F));  // chân: điều khiển + tiến trình
            tableLayoutPanel5.Margin = new Padding(0);
            tableLayoutPanel5.ColumnStyles.Clear();
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
        }
        // ---------- Header chuyển màu: logo | tiêu đề | nút Đóng ----------
        private void DinhHeader()
        {
            tableLayoutPanel3.BackColor = Color.Transparent; // để lộ nền gradient của thẻ bọc
            tableLayoutPanel3.Margin = new Padding(0);
            tableLayoutPanel3.ColumnStyles.Clear();
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 64F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;   // giữ đúng tỉ lệ ảnh (trước đây kéo giãn làm méo)
            pictureBox1.Margin = new Padding(0, 12, 12, 12);
            pictureBox1.BackColor = Color.Transparent;
            label1.Anchor = AnchorStyles.Left;
            label1.Font = FontTieuDeLon;
            label1.ForeColor = Color.White;
            label1.BackColor = Color.Transparent;
            label1.Margin = new Padding(0);
            KieuNut(kryptonButton_Dong, NutVien);
            CanNut(kryptonButton_Dong, new Padding(0));
        }
        // ---------- Thân: danh sách bảng + RichTextBox thông tin ----------
        private void DinhKhoiThan()
        {
            tableLayoutPanel7.Margin = new Padding(0);
            tableLayoutPanel7.BackColor = Color.White;
            tableLayoutPanel7.RowStyles.Clear();
            tableLayoutPanel7.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tableLayoutPanel7.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            label1_TieuDeCauTrucCSDLDangDuocChon.Anchor = AnchorStyles.Left;
            label1_TieuDeCauTrucCSDLDangDuocChon.Font = FontTieuDeThe;
            label1_TieuDeCauTrucCSDLDangDuocChon.ForeColor = MauChuDam;
            label1_TieuDeCauTrucCSDLDangDuocChon.Margin = new Padding(0);
            var clb = checkedListBox1_clb_DanhSachBang;
            clb.Dock = DockStyle.Fill;
            clb.Margin = new Padding(0);
            clb.BorderStyle = BorderStyle.None;
            clb.IntegralHeight = false;
            clb.BackColor = Color.White;
            clb.ForeColor = MauChuDam;
            clb.Font = FontNoiDung;
            GoVienBoTron(clb);   // viền bo tròn của module bo góc chạy sát dưới tiêu đề nên trông như một đường kẻ thừa
            var rtb = richTextBox1_ThongTinDatabaseDuocChon;
            rtb.BorderStyle = BorderStyle.None;
            rtb.BackColor = Color.White;
            rtb.ForeColor = MauChuDam;
            rtb.Font = FontNoiDung;
            rtb.Margin = new Padding(0);
        }
        // ---------- Chân: 3 hàng điều khiển + thanh tiến trình ----------
        private void DinhKhoiDieuKhien()
        {
            tableLayoutPanel2.Margin = new Padding(0);
            tableLayoutPanel2.RowStyles.Clear();
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            tableLayoutPanel4.Margin = new Padding(0);
            tableLayoutPanel4.ColumnStyles.Clear();
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));          // nhãn / tùy chọn
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));     // ô chọn
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 170F));    // nút chính
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 170F));    // nút phụ
            tableLayoutPanel6.Margin = new Padding(0);
            tableLayoutPanel8.Margin = new Padding(0);
            tableLayoutPanel9.Margin = new Padding(0);
            DinhNhanPhai(label2);
            DinhNhanPhai(label3);
            // Hai tùy chọn: KHÔNG dùng màu nền (trước đây nền xanh nhạt khi bật, hồng nhạt khi tắt do nơi khác đặt) -> luôn trong suốt,
            // chỉ chỉnh font/khoảng đệm. Màu chữ giữ nguyên.
            foreach (var c in new[] { chk_BackupTruocKhiChuyen, chk_XoaDuLieuCu })
            {
                c.Font = FontNhan;
                c.Padding = new Padding(6, 2, 6, 2);
                c.Cursor = Cursors.Hand;
                KhoaNenTrongSuot(c);
            }
            foreach (var c in new[] { checkBox1_ChonTatCaCacCSDL, checkBox1_ChonTatCaCacCSDLDeNap })
            {
                c.Font = FontNhan;
                c.ForeColor = MauChuNhan;
                c.Cursor = Cursors.Hand;
            }
            DinhCombo(cbo_ChonCSDL_Nguon);
            DinhCombo(comboBox1_CSDLDeNapVao);
            if (DungComboBoTron)
            {
                foreach (var cb in new[] { cbo_ChonCSDL_Nguon, comboBox1_CSDLDeNapVao })
                    if (cb.Parent != null) OComboWebF4.Gan(cb);
            }
            lbl_TrangThaiHoatDong.Font = FontNhan;
            lbl_TrangThaiHoatDong.ForeColor = MauChuPhu;
            prb_TienTrinhChuyenGiao.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            prb_TienTrinhChuyenGiao.Margin = new Padding(0);
            KieuNut(btn_XuatDuLieuJson, NutChinh);
            KieuNut(btn_NhapDuLieuJson, NutXanhLa);
            KieuNut(btn_QuetTimKiem, NutXanhNhat);
            KieuNut(kryptonButton2_MoThuMuc, NutVien);
            KieuNut(kryptonButton1_HuongDanSuDung, NutVien);
            CanNut(btn_XuatDuLieuJson, new Padding(8, 0, 4, 0));
            CanNut(btn_NhapDuLieuJson, new Padding(8, 0, 4, 0));
            CanNut(btn_QuetTimKiem, new Padding(4, 0, 0, 0));
            CanNut(kryptonButton2_MoThuMuc, new Padding(4, 0, 0, 0));
            CanNut(kryptonButton1_HuongDanSuDung, new Padding(4, 0, 0, 0));
        }
        // =====================================================================================
        //  TIỆN ÍCH TRÌNH BÀY
        // =====================================================================================
        /// <summary>
        /// Gỡ viền bo tròn mà Module_GiaoDienBoTron vẽ quanh danh sách/ô văn bản (nét 2,5px do control CHA vẽ sát mép ngoài).
        /// - Đặt Tag = "KhongBoGoc": có tác dụng nếu module bo góc xử lý control này SAU lúc này.
        /// - Nếu module bo góc đã xử lý TRƯỚC: gỡ control khỏi danh sách viền của control cha (reflection, có try/catch nên
        ///   không làm form lỗi nếu module đó đổi cấu trúc nội bộ) rồi vẽ lại vùng quanh control.
        /// </summary>
        private static void GoVienBoTron(Control c)
        {
            c.Tag = Module_GiaoDienBoTron.TheKhongBoGoc;
            try
            {
                Control? cha = c.Parent;
                if (cha == null) return;
                var truong = typeof(Module_GiaoDienBoTron).GetField("_vienCon", BindingFlags.NonPublic | BindingFlags.Static);
                if (truong?.GetValue(null) is System.Runtime.CompilerServices.ConditionalWeakTable<Control, List<Control>> bang
                    && bang.TryGetValue(cha, out List<Control>? danhSach)
                    && danhSach.Remove(c))
                {
                    cha.Invalidate(Rectangle.Inflate(c.Bounds, 8, 8));
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[GoVienBoTron] " + ex.Message);
            }
        }
        /// <summary>
        /// Nền ô tích luôn trong suốt (thấy màu của thẻ phía sau). Code nơi khác đổi BackColor (vd: xanh khi bật / hồng khi tắt)
        /// sẽ bị đặt lại ngay: không cần biết nơi đó nằm ở đâu.
        /// </summary>
        private static void KhoaNenTrongSuot(CheckBox c)
        {
            c.BackColor = Color.Transparent;
            c.BackColorChanged += (s, e) =>
            {
                if (c.BackColor.A != 0) c.BackColor = Color.Transparent;   // đặt về trong suốt sẽ không kích hoạt lại vòng lặp
            };
        }
        private static void DinhNhanPhai(Label lb)
        {
            lb.Font = FontNhan;
            lb.ForeColor = MauChuNhan;
            lb.Anchor = AnchorStyles.Right;
            lb.Margin = new Padding(0, 0, 10, 0);
        }
        private static void DinhCombo(ComboBox c)
        {
            c.FlatStyle = FlatStyle.Flat;
            c.Font = FontNhap;
            c.ForeColor = MauChuDam;
            c.BackColor = Color.White;
            c.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            c.Margin = new Padding(0, 3, 0, 3);
        }
        private static void CanNut(Krypton.Toolkit.KryptonButton b, Padding margin)
        {
            b.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            b.Margin = margin;
            b.Height = 34;
        }
        private static void KieuNut(Krypton.Toolkit.KryptonButton b,
            (Color Nen, Color Hover, Color Down, Color Vien, Color Chu) m)
        {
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
            // Trạng thái có FOCUS: nếu không đặt, Krypton rơi về nền trắng của theme -> chữ trắng trên nền trắng
            foreach (var ov in new[] { b.OverrideFocus, b.OverrideDefault })
            {
                ov.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
                ov.Back.Color1 = m.Nen; ov.Back.Color2 = m.Nen;
                ov.Border.Color1 = m.Vien; ov.Border.Color2 = m.Vien;
                ov.Border.Rounding = 8F;
                ov.Border.Width = 1;
                ov.Content.ShortText.Color1 = m.Chu;
                ov.Content.ShortText.Color2 = m.Chu;
            }
            // Vô hiệu hóa (khi đang quét/xử lý): xám nhạt, vẫn đọc được chữ
            b.StateDisabled.Back.Color1 = Color.FromArgb(241, 245, 249); b.StateDisabled.Back.Color2 = Color.FromArgb(241, 245, 249);
            b.StateDisabled.Border.Color1 = MauVienThe; b.StateDisabled.Border.Color2 = MauVienThe;
            b.StateDisabled.Content.ShortText.Color1 = Color.FromArgb(148, 163, 184);
        }
        /// <summary>Thay control trong ô lưới bằng một thẻ bo góc chứa chính control đó (giữ nguyên mọi sự kiện/logic).</summary>
        private static void BocThe(Control noiDung, Padding margin, Padding padding, string tieuDe = "", bool header = false)
        {
            var cha = noiDung.Parent;
            if (cha == null) return;
            var the = new TheF31
            {
                Dock = DockStyle.Fill,
                Margin = margin,
                Padding = padding,
                TieuDe = tieuDe,
                LaHeader = header
            };
            cha.SuspendLayout();
            try
            {
                if (cha is TableLayoutPanel tlp)
                {
                    var vt = tlp.GetPositionFromControl(noiDung);
                    tlp.Controls.Remove(noiDung);
                    tlp.Controls.Add(the, vt.Column, vt.Row);
                }
                else
                {
                    cha.Controls.Remove(noiDung);
                    cha.Controls.Add(the);
                }
                the.Controls.Add(noiDung);
                noiDung.Dock = DockStyle.Fill;
                noiDung.Margin = new Padding(0);
            }
            finally
            {
                cha.ResumeLayout(true);
            }
        }
        // =====================================================================================
        //  LỚP PHỤ TRỢ TRÌNH BÀY
        // =====================================================================================
        /// <summary>Thẻ bo góc: nền trắng + viền mảnh + tiêu đề có thanh nhấn xanh; hoặc header chuyển màu (LaHeader).</summary>
        internal sealed class TheF31 : Panel
        {
            private string _tieuDe = "";
            [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Visible)]
            public string TieuDe
            {
                get => _tieuDe;
                set { _tieuDe = value ?? ""; DamBaoDemTieuDe(); Invalidate(); }
            }
            [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Visible)]
            public bool LaHeader { get; set; }
            // 17/12: Padding.Top do module đặt px 100% (34) mà tiêu đề vẽ ở y = 11 x tỷ lệ => ở 150% nội dung đè chân chữ. Chỉ NỚI khi thiếu.
            private void DamBaoDemTieuDe()
            {
                if (_tieuDe.Length == 0 || LaHeader) return;
                int can = Module_BoCucThichUng.DemTieuDeToiThieu(this, FontTieuDeThe, 11F);
                if (Padding.Top < can) Padding = new Padding(Padding.Left, can, Padding.Right, Padding.Bottom);
            }
            protected override void OnPaddingChanged(EventArgs e)
            {
                DamBaoDemTieuDe();   // đặt lại Padding => gọi lại đúng 1 lần, lần sau đã đủ nên dừng
                base.OnPaddingChanged(e);
            }
            protected override void OnDpiChangedAfterParent(EventArgs e)
            {
                base.OnDpiChangedAfterParent(e);
                DamBaoDemTieuDe();
            }
            public TheF31()
            {
                SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                         ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
                BackColor = Color.White;
            }
            protected override void OnPaintBackground(PaintEventArgs e) =>
                e.Graphics.Clear(Parent?.BackColor ?? MauNen);
            protected override void OnPaint(PaintEventArgs e)
            {
                if (Width < 4 || Height < 4) return;
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                float k = DeviceDpi / 96f;
                var r = new Rectangle(0, 0, Width - 1, Height - 1);
                using var path = TaoDuongBoGoc(r, (int)((LaHeader ? 24 : 20) * k)); // bán kính 12 / 10
                if (LaHeader)
                {
                    using var br = new LinearGradientBrush(ClientRectangle, GradientDau, GradientCuoi, 20f);
                    g.FillPath(br, path);
                    return;
                }
                using var nen = new SolidBrush(Color.White);
                using var vien = new Pen(MauVienThe);
                g.FillPath(nen, path);
                g.DrawPath(vien, path);
                if (_tieuDe.Length > 0)
                {
                    int x = (int)(16 * k), w = Math.Max(3, (int)(3 * k));
                    using (var bar = new SolidBrush(MauChinh))
                        g.FillRectangle(bar, x, (int)(13 * k), w, (int)(14 * k));
                    TextRenderer.DrawText(g, _tieuDe, FontTieuDeThe, new Point(x + w + (int)(7 * k), (int)(11 * k)), MauChuDam,
                        TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix | TextFormatFlags.Left | TextFormatFlags.SingleLine);
                }
            }
        }
    }
}

// ════════════════════ Phần gộp từ Module_ChuyenGiaoDuLieuWebProgressBar.cs (2026-11-30) ════════════════════
namespace PhanMemThiDua2026
{
    public enum TrangThaiTienTrinh
    {
        DangChay,
        ThanhCong,
        CanhBao,
        Loi
    }
    /// <summary>
    /// Thanh tiến trình phong cách web: dạng viên thuốc (pill), gradient, vệt sáng chạy (shimmer),
    /// chữ đổi màu theo vùng đã chạy. Tự vẽ bằng GDI+, hoạt ảnh tính theo thời gian thực
    /// nên mượt và không phụ thuộc tốc độ khung hình.
    /// Mọi phương thức công khai đều an toàn khi gọi từ luồng nền.
    /// </summary>
    [DefaultProperty(nameof(Value))]
    [DesignerCategory("Code")]
    public sealed class Module_ChuyenGiaoDuLieuWebProgressBar : Control
    {
        // ===== Tham số hoạt ảnh =====
        private const int KHOANG_TICK_MS = 16;                 // ~60 FPS
        private const float HE_SO_BAT_KIP = 9f;                // càng lớn càng bắt kịp mục tiêu nhanh
        private const float HE_SO_BO_CHAM = 0.45f;             // tốc độ "bò" chậm tới trần khi đang xử lý
        private const float CHU_KY_SHIMMER_GIAY = 1.6f;
        private const float CHU_KY_KHONG_XAC_DINH_GIAY = 1.5f;
        private const float DO_RONG_KHONG_XAC_DINH = 0.38f;    // tỉ lệ chiều rộng thanh trượt
        // ===== Bảng màu (phong cách Tailwind) =====
        private static readonly Color MauChuToi = Color.FromArgb(55, 65, 81);
        private static readonly Color MauChuSang = Color.White;
        private static readonly Color MauVien = Color.FromArgb(40, 0, 0, 0);
        private readonly System.Windows.Forms.Timer _timer;
        private readonly Stopwatch _dongHo = Stopwatch.StartNew();
        private readonly StringFormat _sfTrai;
        private readonly StringFormat _sfPhai;
        private Font? _fontDam;
        private Color _mauNen = Color.FromArgb(229, 231, 235);
        private float _hienThi;      // giá trị đang vẽ (0..100)
        private float _mucTieu;      // giá trị cần đạt
        private float _tran;         // trần để "bò" chậm khi bước hiện tại chưa xong
        private float _phaseShimmer; // 0..1
        private float _phaseKxd;     // 0..1
        private double _thoiDiemTruoc;
        private bool _dangChay;
        private bool _khongXacDinh;
        private bool _hienPhanTram = true;
        private string _chuThich = string.Empty;
        private TrangThaiTienTrinh _trangThai = TrangThaiTienTrinh.DangChay;
        public Module_ChuyenGiaoDuLieuWebProgressBar()
        {
            SetStyle(ControlStyles.UserPaint
                     | ControlStyles.AllPaintingInWmPaint
                     | ControlStyles.OptimizedDoubleBuffer
                     | ControlStyles.ResizeRedraw, true);
            SetStyle(ControlStyles.Selectable, false);
            TabStop = false;
            AccessibleRole = AccessibleRole.ProgressBar;
            _sfTrai = new StringFormat(StringFormatFlags.NoWrap)
            {
                Alignment = StringAlignment.Near,
                LineAlignment = StringAlignment.Center,
                Trimming = StringTrimming.EllipsisCharacter
            };
            _sfPhai = new StringFormat(StringFormatFlags.NoWrap)
            {
                Alignment = StringAlignment.Far,
                LineAlignment = StringAlignment.Center,
                Trimming = StringTrimming.None
            };
            _timer = new System.Windows.Forms.Timer { Interval = KHOANG_TICK_MS };
            _timer.Tick += Timer_Tick;
        }
        protected override Size DefaultSize => new(300, 24);
        // ===== Thuộc tính (hiển thị trong Designer) =====
        /// <summary>Giá trị 0..100. Dùng BaoTienDo() nếu muốn kèm trần "bò" và chú thích.</summary>
        [Category("Behavior"), DefaultValue(0)]
        public int Value
        {
            get => (int)Math.Round(_mucTieu);
            set => BaoTienDo(value);
        }
        [Category("Appearance"), DefaultValue(true)]
        public bool HienPhanTram
        {
            get => _hienPhanTram;
            set { _hienPhanTram = value; Invalidate(); }
        }
        [Category("Appearance"), DefaultValue(typeof(Color), "229, 231, 235")]
        public Color MauNen
        {
            get => _mauNen;
            set { _mauNen = value; Invalidate(); }
        }
        // ===== API điều khiển =====
        /// <summary>Bắt đầu một phiên mới (về 0%). khongXacDinh = thanh trượt qua lại khi chưa biết tổng khối lượng.</summary>
        public void BatDau(bool khongXacDinh = false)
        {
            if (InvokeRequired) { BeginInvoke(new Action(() => BatDau(khongXacDinh))); return; }
            _hienThi = _mucTieu = _tran = 0f;
            _phaseShimmer = _phaseKxd = 0f;
            _khongXacDinh = khongXacDinh;
            _trangThai = TrangThaiTienTrinh.DangChay;
            _chuThich = string.Empty;
            _dangChay = true;
            KhoiDongTimer();
            Invalidate();
        }
        /// <summary>
        /// Báo tiến độ. phanTram là mục tiêu thật; tiemCanDen (nếu có) là trần để thanh tự "bò" chậm
        /// trong lúc bước hiện tại chưa xong, giúp thanh không bao giờ đứng yên.
        /// </summary>
        public void BaoTienDo(float phanTram, float? tiemCanDen = null, string? chuThich = null)
        {
            if (InvokeRequired) { BeginInvoke(new Action(() => BaoTienDo(phanTram, tiemCanDen, chuThich))); return; }
            _khongXacDinh = false;
            _mucTieu = Math.Max(_mucTieu, Math.Clamp(phanTram, 0f, 100f));
            _tran = Math.Clamp(tiemCanDen ?? _mucTieu, _mucTieu, 100f);
            if (chuThich != null) _chuThich = chuThich;
            KhoiDongTimer();
            Invalidate();
        }
        /// <summary>Kết thúc phiên: đổi màu theo trạng thái, dừng vệt sáng. ThanhCong luôn chạy tới 100%.</summary>
        public void HoanTat(TrangThaiTienTrinh trangThai, bool chayDen100 = true, string? chuThich = null)
        {
            if (InvokeRequired) { BeginInvoke(new Action(() => HoanTat(trangThai, chayDen100, chuThich))); return; }
            _dangChay = false;
            _khongXacDinh = false;
            _trangThai = trangThai;
            if (trangThai == TrangThaiTienTrinh.ThanhCong || chayDen100) _mucTieu = 100f;
            _tran = _mucTieu;
            if (chuThich != null) _chuThich = chuThich;
            KhoiDongTimer();
            Invalidate();
        }
        /// <summary>Đưa về trạng thái ban đầu (0%, màu mặc định, dừng timer).</summary>
        public void DatLai()
        {
            if (InvokeRequired) { BeginInvoke(new Action(DatLai)); return; }
            _hienThi = _mucTieu = _tran = 0f;
            _dangChay = false;
            _khongXacDinh = false;
            _trangThai = TrangThaiTienTrinh.DangChay;
            _chuThich = string.Empty;
            _timer.Stop();
            Invalidate();
        }
        // ===== Timer & vòng đời =====
        private bool DangThietKe =>
            LicenseManager.UsageMode == LicenseUsageMode.Designtime || DesignMode;
        private void KhoiDongTimer()
        {
            if (DangThietKe || IsDisposed || !IsHandleCreated || !Visible || _timer.Enabled) return;
            _thoiDiemTruoc = _dongHo.Elapsed.TotalSeconds;
            _timer.Start();
        }
        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            if (_dangChay || Math.Abs(_mucTieu - _hienThi) > 0.02f) KhoiDongTimer();
        }
        protected override void OnHandleDestroyed(EventArgs e)
        {
            _timer.Stop();
            base.OnHandleDestroyed(e);
        }
        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
            if (Visible)
            {
                if (_dangChay || Math.Abs(_mucTieu - _hienThi) > 0.02f) KhoiDongTimer();
            }
            else
            {
                _timer.Stop();
            }
        }
        protected override void OnFontChanged(EventArgs e)
        {
            _fontDam?.Dispose();
            _fontDam = null;
            base.OnFontChanged(e);
        }
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _timer.Stop();
                _timer.Tick -= Timer_Tick;
                _timer.Dispose();
                _fontDam?.Dispose();
                _sfTrai.Dispose();
                _sfPhai.Dispose();
            }
            base.Dispose(disposing);
        }
        private void Timer_Tick(object? sender, EventArgs e)
        {
            double bayGio = _dongHo.Elapsed.TotalSeconds;
            float dt = (float)Math.Min(bayGio - _thoiDiemTruoc, 0.1); // chặn nhảy vọt khi UI bị treo ngắn
            _thoiDiemTruoc = bayGio;
            float chenhLech = _mucTieu - _hienThi;
            if (chenhLech > 0.02f)
            {
                // Bắt kịp mục tiêu kiểu ease-out, độc lập FPS
                _hienThi += chenhLech * (1f - MathF.Exp(-HE_SO_BAT_KIP * dt));
            }
            else if (_dangChay && !_khongXacDinh && _tran - _hienThi > 0.05f)
            {
                // Đã chạm mục tiêu nhưng bước hiện tại chưa xong: bò chậm về phía trần
                _hienThi += (_tran - _hienThi) * (1f - MathF.Exp(-HE_SO_BO_CHAM * dt));
            }
            else if (!_dangChay)
            {
                _hienThi = Math.Max(_hienThi, _mucTieu);
            }
            if (_dangChay)
            {
                _phaseShimmer = (_phaseShimmer + dt / CHU_KY_SHIMMER_GIAY) % 1f;
                _phaseKxd = (_phaseKxd + dt / CHU_KY_KHONG_XAC_DINH_GIAY) % 1f;
            }
            Invalidate();
            // Dừng timer khi không còn gì chuyển động -> 0% CPU lúc rảnh
            if (!_dangChay && _mucTieu - _hienThi <= 0.02f)
            {
                _hienThi = _mucTieu;
                _timer.Stop();
            }
        }
        // ===== Vẽ =====
        private Font FontDam => _fontDam ??= new Font(Font, FontStyle.Bold);
        private static (Color Dau, Color Cuoi) MauTheoTrangThai(TrangThaiTienTrinh t) => t switch
        {
            TrangThaiTienTrinh.ThanhCong => (Color.FromArgb(74, 222, 128), Color.FromArgb(22, 163, 74)),
            TrangThaiTienTrinh.CanhBao => (Color.FromArgb(251, 191, 36), Color.FromArgb(245, 158, 11)),
            TrangThaiTienTrinh.Loi => (Color.FromArgb(248, 113, 113), Color.FromArgb(220, 38, 38)),
            _ => (Color.FromArgb(129, 140, 248), Color.FromArgb(59, 130, 246))
        };
        /// <summary>Hình viên thuốc: hai đầu bán nguyệt. Yêu cầu rộng >= cao.</summary>
        private static GraphicsPath VienThuoc(RectangleF rc)
        {
            var path = new GraphicsPath();
            float d = rc.Height;
            if (d <= 0f || rc.Width < d)
            {
                path.AddRectangle(rc);
                return path;
            }
            path.AddArc(rc.X, rc.Y, d, d, 90, 180);
            path.AddArc(rc.Right - d, rc.Y, d, d, 270, 180);
            path.CloseFigure();
            return path;
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(BackColor);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            var rc = new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f);
            if (rc.Width < rc.Height || rc.Height < 4f) return;
            float pct = Math.Clamp(_hienThi, 0f, 100f);
            bool kxd = _khongXacDinh && _dangChay;
            // 1) Vùng đã chạy
            RectangleF vungChay;
            if (kxd)
            {
                float w = rc.Width * DO_RONG_KHONG_XAC_DINH;
                float t = 0.5f - 0.5f * MathF.Cos(MathF.PI * _phaseKxd); // ease-in-out
                vungChay = new RectangleF(rc.X - w + (rc.Width + w) * t, rc.Y, w, rc.Height);
            }
            else
            {
                float w = rc.Width * pct / 100f;
                vungChay = new RectangleF(rc.X, rc.Y, w, rc.Height);
            }
            bool coVungChay = vungChay.Width > 0.5f;
            // Vùng quá hẹp vẫn giữ hình viên thuốc: đẩy sang trái, phần thừa bị cắt bởi nền
            RectangleF vungVe = vungChay;
            if (coVungChay && vungVe.Width < rc.Height)
                vungVe = new RectangleF(vungChay.Right - rc.Height, rc.Y, rc.Height, rc.Height);
            using GraphicsPath nen = VienThuoc(rc);
            using GraphicsPath? chay = coVungChay ? VienThuoc(vungVe) : null;
            // 2) Nền + viền mảnh
            using (var coNen = new SolidBrush(_mauNen))
                g.FillPath(coNen, nen);
            if (chay != null)
            {
                g.SetClip(nen, CombineMode.Replace);
                var (mauDau, mauCuoi) = MauTheoTrangThai(_trangThai);
                using (var gradient = new LinearGradientBrush(vungVe, mauDau, mauCuoi, LinearGradientMode.Horizontal))
                    g.FillPath(gradient, chay);
                g.SetClip(chay, CombineMode.Replace);
                // Lớp bóng mờ nửa trên cho cảm giác "nổi"
                using (var bong = new SolidBrush(Color.FromArgb(34, 255, 255, 255)))
                    g.FillRectangle(bong, vungVe.X, vungVe.Y, vungVe.Width, vungVe.Height / 2f);
                // Vệt sáng chạy qua khi đang xử lý
                if (_dangChay && !kxd && vungVe.Width > 12f)
                {
                    float bandW = Math.Max(rc.Height * 2.5f, vungVe.Width * 0.35f);
                    float x = vungVe.X - bandW + (vungVe.Width + bandW) * _phaseShimmer;
                    var bandRc = new RectangleF(x, vungVe.Y, bandW, vungVe.Height);
                    using var shimmer = new LinearGradientBrush(bandRc, Color.Transparent, Color.Transparent, LinearGradientMode.Horizontal)
                    {
                        InterpolationColors = new ColorBlend(3)
                        {
                            Colors = new[]
                            {
                                Color.FromArgb(0, 255, 255, 255),
                                Color.FromArgb(110, 255, 255, 255),
                                Color.FromArgb(0, 255, 255, 255)
                            },
                            Positions = new[] { 0f, 0.5f, 1f }
                        }
                    };
                    g.FillRectangle(shimmer, bandRc);
                }
                g.ResetClip();
            }
            using (var butVien = new Pen(MauVien, 1f))
                g.DrawPath(butVien, nen);
            // 3) Chữ: tối trên nền xám, trắng trên vùng đã chạy
            string chuPhai = _hienPhanTram && !kxd ? $"{(int)MathF.Floor(pct)}%" : string.Empty;
            if (_chuThich.Length == 0 && chuPhai.Length == 0) return;
            float le = rc.Height / 2f;
            var vungChu = new RectangleF(rc.X + le, rc.Y, rc.Width - le * 2f, rc.Height);
            // 3a) Chữ tối: chỉ phần nằm ngoài vùng đã chạy
            using (var vungToi = new Region(nen))
            {
                if (chay != null) vungToi.Exclude(chay);
                g.SetClip(vungToi, CombineMode.Replace);
                VeChu(g, _chuThich, chuPhai, vungChu, MauChuToi);
            }
            // 3b) Chữ trắng: chỉ phần nằm trong vùng đã chạy (và trong nền)
            if (chay != null)
            {
                g.SetClip(nen, CombineMode.Replace);
                g.SetClip(chay, CombineMode.Intersect);
                VeChu(g, _chuThich, chuPhai, vungChu, MauChuSang);
            }
            g.ResetClip();
        }
        private void VeChu(Graphics g, string chuTrai, string chuPhai, RectangleF vung, Color mau)
        {
            using var co = new SolidBrush(mau);
            if (chuTrai.Length > 0) g.DrawString(chuTrai, Font, co, vung, _sfTrai);
            if (chuPhai.Length > 0) g.DrawString(chuPhai, FontDam, co, vung, _sfPhai);
        }
    }
}
