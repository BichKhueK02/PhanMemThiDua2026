// TÓM TẮT MODULE Module_GiaoDien_7_4_CongCu_XuatTepPdf (tự sinh bằng công cụ quét Roslyn E:\25. TomTatModule, không sửa tay, chạy lại công cụ để cập nhật)
// Khai báo: Module_GiaoDien_7_4_CongCu_XuatTepPdf (class), MucXuatPdf (record struct), ThongTinThayThe (record struct), KetQuaXuatPdf (class), LoiNguoiDungException (class), LoiDongCoException (class), Module_XuatPdfOffice (static class)
// Được dùng ở 2 tệp: 2 form.
//    Các form gọi: Form7_4_CongCu_XuatTepPdf, Form7_7_CongCu_XemTruocKhiIn
//
// 1. Hàm ApDung được gọi ở 1 tệp:
//    - Form7_4_CongCu_XuatTepPdf, trong hàm: khởi tạo
//
// 2. Lớp KetQuaXuatPdf được dùng ở 1 tệp:
//    - Form7_4_CongCu_XuatTepPdf, trong hàm: XuLyKetQua, kryptonButton_XuatTepPdf_Click
//
// 3. Thuộc tính KetQuaXuatPdf.DaTao được dùng ở 1 tệp:
//    - Form7_4_CongCu_XuatTepPdf, trong hàm: XuLyKetQua
//
// 4. Thuộc tính KetQuaXuatPdf.FileCuoi được dùng ở 1 tệp:
//    - Form7_4_CongCu_XuatTepPdf, trong hàm: XuLyKetQua
//
// 5. Thuộc tính KetQuaXuatPdf.LyDoKhongDungOffice được dùng ở 1 tệp:
//    - Form7_4_CongCu_XuatTepPdf, trong hàm: XuLyKetQua
//
// 6. Thuộc tính KetQuaXuatPdf.SheetCoHinh được dùng ở 1 tệp:
//    - Form7_4_CongCu_XuatTepPdf, trong hàm: XuLyKetQua
//
// 7. Thuộc tính KetQuaXuatPdf.SoTepBoVe được dùng ở 1 tệp:
//    - Form7_4_CongCu_XuatTepPdf, trong hàm: XuLyKetQua
//
// 8. Thuộc tính KetQuaXuatPdf.TenDongCo được dùng ở 1 tệp:
//    - Form7_4_CongCu_XuatTepPdf, trong hàm: XuLyKetQua
//
// 9. Thuộc tính KetQuaXuatPdf.ThatBai được dùng ở 1 tệp:
//    - Form7_4_CongCu_XuatTepPdf, trong hàm: XuLyKetQua
//
// 10. Lớp LoiNguoiDungException được dùng ở 1 tệp:
//    - Form7_4_CongCu_XuatTepPdf, trong hàm: kryptonButton_XuatTepPdf_Click
//
// 11. Hàm Module_XuatPdfOffice.LietKeTenSheet được gọi ở 1 tệp:
//    - Form7_4_CongCu_XuatTepPdf, trong hàm: PhanTichVaAnhXaSheetTuExcelAsync
//
// 12. Hàm Module_XuatPdfOffice.TenTepHopLe được gọi ở 1 tệp:
//    - Form7_7_CongCu_XemTruocKhiIn, trong hàm: XuatPdf
//
// 13. Hàm Module_XuatPdfOffice.XuatAsync được gọi ở 1 tệp:
//    - Form7_4_CongCu_XuatTepPdf, trong hàm: kryptonButton_XuatTepPdf_Click
//
// 14. Kiểu MucXuatPdf được dùng ở 1 tệp:
//    - Form7_4_CongCu_XuatTepPdf, trong hàm: kryptonButton_XuatTepPdf_Click
//
// 15. Kiểu ThongTinThayThe được dùng ở 1 tệp:
//    - Form7_4_CongCu_XuatTepPdf, trong hàm: DocThongTinThayThe, kryptonButton_XuatTepPdf_Click
//
// 16. Biến ValueTuple.Loi được dùng ở 1 tệp:
//    - Form7_4_CongCu_XuatTepPdf, trong hàm: XuLyKetQua
//
// 17. Biến ValueTuple.Sheet được dùng ở 1 tệp:
//    - Form7_4_CongCu_XuatTepPdf, trong hàm: XuLyKetQua
// HẾT TÓM TẮT MODULE Module_GiaoDien_7_4_CongCu_XuatTepPdf
using System.Drawing.Drawing2D;
using System.Reflection;
///Phiên bản 1
using Color = System.Drawing.Color;
using Font = System.Drawing.Font;
using static PhanMemThiDua2026.Module_HinhVe;
using ClosedXML.Excel;
using Microsoft.CSharp.RuntimeBinder;
using System.Diagnostics;
using System.Runtime.InteropServices;
namespace PhanMemThiDua2026
{
    // =====================================================================================
    //  GIAO DIỆN "KIỂU TRANG WEB" CỦA Form7_4_CongCu_XuatTepPdf  —  CHỈ TRÌNH BÀY, KHÔNG CHỨA LOGIC NGHIỆP VỤ
    //  DẠNG MODULE ĐỘC LẬP (không partial) => Visual Studio không sinh file .resx đi kèm.
    //
    //  Cách dùng: cuối constructor Form7_4_CongCu_XuatTepPdf có sẵn dòng
    //        Module_GiaoDien_7_4_CongCu_XuatTepPdf.ApDung(this);
    //  - Control của form được lấy theo TÊN bằng reflection → không phải sửa Designer / tên / sự kiện.
    //  - Màu chữ trạng thái của 2 nhãn đường dẫn (đỏ = chưa chọn, xanh = đã chọn) và của "Chọn tất cả" do code form điều khiển, giữ nguyên.
    //  - Lỗi trình bày không bao giờ làm form không mở được (bọc try/catch).
    //  - Mọi kích thước (px) viết theo đơn vị thiết kế 96 DPI, quy đổi bằng LogicalToDeviceUnits.
    // =====================================================================================
    internal sealed class Module_GiaoDien_7_4_CongCu_XuatTepPdf
    {
        private readonly Form _f;
        private readonly TableLayoutPanel tableLayoutPanel1, tableLayoutPanel2, tableLayoutPanel3, tableLayoutPanel4;
        private readonly Krypton.Toolkit.KryptonButton kryptonButton_XuatTepPdf, kryptonButton1_ChonDuongDanLuuTepPdf, kryptonButton1_ChonDuongDanTepExcel;
        private readonly CheckBox checkBox1_ChonTatCa;
        private readonly PictureBox pictureBox1, pictureBox2;
        private readonly Label label2, label3, label_DuongDanExcel, label_DuongDanPdf;
        private readonly StatusStrip statusStrip1;
        private readonly ToolStripThanhMuot toolStripProgressBar1_TienTrinhXuatTep;
        private readonly ToolStripStatusLabel toolStripStatusLabel1_TongCongTepPdf, toolStripStatusLabel1_DangLoad, toolStripStatusLabel1_GioiThieu;
        private readonly GroupBox groupBox1;
        private readonly CheckedListBox checkedListBox1_LietKeTenCacSheet;
        public static void ApDung(Form f)
        {
            try { new Module_GiaoDien_7_4_CongCu_XuatTepPdf(f).Chay(); }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine("[Module_GiaoDien_7_4_CongCu_XuatTepPdf] " + ex.Message); }
        }
        private Module_GiaoDien_7_4_CongCu_XuatTepPdf(Form f)
        {
            _f = f;
            tableLayoutPanel1 = Lay<TableLayoutPanel>("tableLayoutPanel1");
            tableLayoutPanel2 = Lay<TableLayoutPanel>("tableLayoutPanel2");
            tableLayoutPanel3 = Lay<TableLayoutPanel>("tableLayoutPanel3");
            tableLayoutPanel4 = Lay<TableLayoutPanel>("tableLayoutPanel4");
            kryptonButton_XuatTepPdf = Lay<Krypton.Toolkit.KryptonButton>("kryptonButton_XuatTepPdf");
            kryptonButton1_ChonDuongDanLuuTepPdf = Lay<Krypton.Toolkit.KryptonButton>("kryptonButton1_ChonDuongDanLuuTepPdf");
            kryptonButton1_ChonDuongDanTepExcel = Lay<Krypton.Toolkit.KryptonButton>("kryptonButton1_ChonDuongDanTepExcel");
            checkBox1_ChonTatCa = Lay<CheckBox>("checkBox1_ChonTatCa");
            pictureBox1 = Lay<PictureBox>("pictureBox1");
            pictureBox2 = Lay<PictureBox>("pictureBox2");
            label2 = Lay<Label>("label2");
            label3 = Lay<Label>("label3");
            label_DuongDanExcel = Lay<Label>("label_DuongDanExcel");
            label_DuongDanPdf = Lay<Label>("label_DuongDanPdf");
            statusStrip1 = Lay<StatusStrip>("statusStrip1");
            toolStripProgressBar1_TienTrinhXuatTep = Lay<ToolStripThanhMuot>("toolStripProgressBar1_TienTrinhXuatTep");
            toolStripStatusLabel1_TongCongTepPdf = Lay<ToolStripStatusLabel>("toolStripStatusLabel1_TongCongTepPdf");
            toolStripStatusLabel1_DangLoad = Lay<ToolStripStatusLabel>("toolStripStatusLabel1_DangLoad");
            toolStripStatusLabel1_GioiThieu = Lay<ToolStripStatusLabel>("toolStripStatusLabel1_GioiThieu");
            groupBox1 = Lay<GroupBox>("groupBox1");
            checkedListBox1_LietKeTenCacSheet = Lay<CheckedListBox>("checkedListBox1_LietKeTenCacSheet");
        }
        private T Lay<T>(string ten) where T : class
        {
            var fi = _f.GetType().GetField(ten, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public)
                     ?? throw new MissingFieldException(_f.GetType().Name, ten);
            return (T)fi.GetValue(_f)!;
        }
        // ---------- Bảng màu / font ----------
        private static readonly Color MauNenTrang = Color.FromArgb(244, 246, 250);
        private static readonly Color MauVienThe = Color.FromArgb(226, 232, 240);
        private static readonly Color MauChuDam = Color.FromArgb(30, 41, 59);
        private static readonly Color MauChuNhan = Color.FromArgb(71, 85, 105);
        private static readonly Color MauChinh = Color.FromArgb(37, 99, 235);
        private static readonly Font FontTieuDeThe = new Font(Module_HeThong.TenFontHeThongDam, 9.5F, FontStyle.Regular, GraphicsUnit.Point);
        private static readonly Font FontNhanDam = new Font(Module_HeThong.TenFontHeThongDam, 10F, FontStyle.Regular, GraphicsUnit.Point);
        private static readonly Font FontDuongDan = new Font(Module_HeThong.TenFontHeThong, 9F, FontStyle.Regular, GraphicsUnit.Point);
        private static readonly Font FontDanhSach = new Font(Module_HeThong.TenFontHeThong, 10F, FontStyle.Regular, GraphicsUnit.Point);
        private static readonly Font FontNut = new Font(Module_HeThong.TenFontHeThongDam, 10.5F, FontStyle.Bold, GraphicsUnit.Point);
        private static readonly Font FontTrangThai = new Font(Module_HeThong.TenFontHeThong, 9F, FontStyle.Regular, GraphicsUnit.Point);
        private static readonly (Color Nen, Color Hover, Color Down, Color Vien, Color Chu) NutVien =
            (Color.White, Color.FromArgb(248, 250, 252), Color.FromArgb(241, 245, 249), Color.FromArgb(203, 213, 225), Color.FromArgb(51, 65, 85));
        private int Px(int v) => _f.LogicalToDeviceUnits(v);
        // =====================================================================================
        //  ĐIỂM VÀO
        // =====================================================================================
        private void Chay()
        {
            _f.SuspendLayout();
            try
            {
                _f.BackColor = MauNenTrang;
                DinhBoCucTong();
                DinhTheDuongDan(tableLayoutPanel4, pictureBox1, label2, kryptonButton1_ChonDuongDanTepExcel, label_DuongDanExcel, new Padding(16, 14, 16, 4));
                DinhTheDuongDan(tableLayoutPanel2, pictureBox2, label3, kryptonButton1_ChonDuongDanLuuTepPdf, label_DuongDanPdf, new Padding(16, 4, 16, 4));
                DinhTheDanhSach();
                DinhThanhHanhDong();
                DinhThanhTrangThai();
            }
            finally { _f.ResumeLayout(true); }
            // Form7_4_CongCu_XuatTepPdf_Load đặt lại kích thước thanh tiến trình → áp dụng lại SAU Load (đăng ký sau nên chạy sau)
            _f.Load += (_, _) => HoanThienSauLoad();
        }
        private void DinhBoCucTong()
        {
            var t = tableLayoutPanel1;
            t.BackColor = MauNenTrang;
            t.Padding = Padding.Empty;
            t.RowStyles.Clear();
            t.RowStyles.Add(new RowStyle(SizeType.Absolute, Px(74)));    // thẻ chọn Excel (14 + 56 + 4)
            t.RowStyles.Add(new RowStyle(SizeType.Absolute, Px(64)));    // thẻ chọn thư mục (4 + 56 + 4)
            t.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));       // thẻ danh sách sheet
            t.RowStyles.Add(new RowStyle(SizeType.Absolute, Px(64)));    // thanh hành động
            t.RowStyles.Add(new RowStyle(SizeType.Absolute, Px(31)));    // thanh trạng thái
        }
        // ---------- Thẻ đường dẫn (Excel nguồn / thư mục lưu) ----------
        private void DinhTheDuongDan(TableLayoutPanel noiDung, PictureBox anh, Label tieuDe,
            Krypton.Toolkit.KryptonButton nut, Label duongDan, Padding leThe)
        {
            BocThe(noiDung, leThe, new Padding(12, 6, 12, 6));
            noiDung.BackColor = Color.White;
            noiDung.Margin = Padding.Empty;
            noiDung.ColumnStyles.Clear();
            noiDung.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, Px(52)));
            noiDung.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            noiDung.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, Px(56)));
            noiDung.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            noiDung.RowStyles.Clear();
            noiDung.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            anh.Anchor = AnchorStyles.Left;
            anh.SizeMode = PictureBoxSizeMode.Zoom;
            anh.Size = new Size(Px(36), Px(36));
            anh.Margin = new Padding(Px(4), 0, Px(8), 0);
            tieuDe.Font = FontNhanDam;
            tieuDe.ForeColor = MauChuDam;
            tieuDe.Anchor = AnchorStyles.Left;
            tieuDe.AutoSize = true;
            tieuDe.Margin = new Padding(0, 0, Px(12), 0);
            nut.Anchor = AnchorStyles.None;
            nut.Size = new Size(Px(42), Px(34));
            nut.Margin = Padding.Empty;
            nut.Cursor = Cursors.Hand;
            KieuNut(nut, FontNut, NutVien);
            // Ô hiển thị đường dẫn: không tô nền (theo nền trắng của thẻ), tự cắt "…" khi dài (xem đủ bằng tooltip)
            duongDan.AutoSize = false;
            duongDan.AutoEllipsis = true;
            duongDan.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            duongDan.Height = Px(34);
            duongDan.TextAlign = ContentAlignment.MiddleLeft;
            duongDan.Font = FontDuongDan;
            duongDan.Padding = new Padding(Px(10), 0, Px(10), 0);
            duongDan.Margin = new Padding(Px(8), 0, 0, 0);
            duongDan.Cursor = Cursors.Hand;
        }
        // ---------- Thẻ danh sách sheet: thay GroupBox bằng thẻ có tiêu đề ----------
        private void DinhTheDanhSach()
        {
            var clb = checkedListBox1_LietKeTenCacSheet;
            clb.BorderStyle = BorderStyle.None;
            clb.BackColor = Color.White;
            clb.Font = FontDanhSach;
            clb.IntegralHeight = false;
            BocTheTieuDe(groupBox1, clb, new Padding(16, 4, 16, 4));
            VeKhiDanhSachTrong.Gan(clb);   // chưa có sheet nào => vẽ hình tệp PDF + lời nhắc chọn tệp Excel
        }
        // ---------- Thanh hành động: [Chọn tất cả]          [Hướng dẫn tạo tệp PDF] [Tạo tệp (*.pdf)] ----------
        private void DinhThanhHanhDong()
        {
            var t = tableLayoutPanel3;
            t.BackColor = MauNenTrang;
            t.Margin = new Padding(Px(16), 0, Px(16), 0);
            t.ColumnCount = 3;
            t.ColumnStyles.Clear();
            t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            t.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, Px(240)));
            t.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, Px(256)));
            t.RowStyles.Clear();
            t.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            checkBox1_ChonTatCa.Font = FontNhanDam;       // màu chữ đỏ/xanh do form điều khiển
            checkBox1_ChonTatCa.Anchor = AnchorStyles.Left;
            checkBox1_ChonTatCa.Margin = new Padding(Px(6), 0, 0, 0);
            checkBox1_ChonTatCa.Cursor = Cursors.Hand;
            var b = kryptonButton_XuatTepPdf;
            b.Anchor = AnchorStyles.Right;
            b.Size = new Size(Px(248), Px(40));
            b.Margin = Padding.Empty;
            b.Cursor = Cursors.Hand;
            // Màu xanh lá của nút (Designer) giữ nguyên; chỉ bổ sung trạng thái vô hiệu hóa cho dễ nhận biết
            b.StateDisabled.Back.Color1 = Color.FromArgb(241, 245, 249); b.StateDisabled.Back.Color2 = Color.FromArgb(241, 245, 249);
            b.StateDisabled.Border.Color1 = Color.FromArgb(226, 232, 240); b.StateDisabled.Border.Color2 = Color.FromArgb(226, 232, 240);
            b.StateDisabled.Border.Rounding = 8F;
            b.StateDisabled.Content.ShortText.Color1 = Color.FromArgb(148, 163, 184);
            t.SetColumn(b, 2);
            var huongDan = new Krypton.Toolkit.KryptonButton
            {
                Name = "kryptonButton_HuongDanPdf",
                Anchor = AnchorStyles.Right,
                Size = new Size(Px(232), Px(40)),
                Margin = Padding.Empty,
                Cursor = Cursors.Hand,
                TabIndex = b.TabIndex + 1
            };
            huongDan.Values.Text = "Hướng dẫn tạo tệp PDF";
            KieuNut(huongDan, FontNut, NutVien);
            huongDan.Values.Image = Module_BieuTuongNut.VeBieuTuong("HoiCham", Px(18), Color.FromArgb(124, 58, 237));
            huongDan.Click += (_, _) => HienHuongDan();
            t.Controls.Add(huongDan, 1, 0);
        }
        // ---------- Hộp hướng dẫn ----------
        private void HienHuongDan()
        {
            const string noiDung =
                "1. TẠO TỆP PDF NGAY TRONG PHẦN MỀM:\n" +
                "• Bước 1: Bấm nút chọn tệp Excel (hoặc kéo thả tệp *.xlsx, *.xlsm vào danh sách).\n" +
                "• Bước 2: Kiểm tra thư mục lưu (mặc định là thư mục chứa tệp Excel), tích chọn các sheet cần xuất.\n" +
                "• Bước 3: Bấm 'Tạo tệp (*.pdf)'. Mỗi sheet thành một tệp PDF, tên tệp của các bảng biểu theo quy định được đặt sẵn.\n\n" +
                "2. TƯƠNG THÍCH VỚI CÁC PHẦN MỀM VĂN PHÒNG (OFFICE):\n" +
                "• Bảng biểu do phần mềm xuất ra được tạo PDF trực tiếp, không cần mở Office nên rất nhanh.\n" +
                "• Sheet khác (hoặc tệp có hình vẽ) dùng lần lượt Microsoft Excel → WPS Spreadsheets → LibreOffice.\n" +
                "• Máy không có Office: phần mềm vẫn tự vẽ tệp PDF (không vẽ hình ảnh, biểu đồ); tệp Excel tự soạn cần kiểm tra lại kỹ.\n" +
                "• Trước khi xuất nên lưu và đóng Excel / WPS đang mở.\n" +
                "• Nếu Office vừa cài: mở lên một lần, hoàn tất kích hoạt bản quyền và đóng các hộp thoại khởi động.\n" +
                "• Đóng tệp PDF cũ đang mở (Foxit, Chrome...) và chọn thư mục lưu có đường dẫn ngắn, ví dụ Desktop.\n\n" +
                "3. TỰ LƯU PDF BẰNG OFFICE (khi phần mềm không xuất được):\n" +
                "• Microsoft Excel: mở tệp, chọn sheet → File → Save As (Lưu dưới dạng) → chọn kiểu PDF → Save.\n" +
                "• WPS Spreadsheets: mở tệp, chọn sheet → Menu → Export to PDF (Xuất ra PDF).\n" +
                "• LibreOffice Calc: mở tệp → File → Export As → Export as PDF, chọn phạm vi cần xuất.\n\n" +
                "4. GỬI BÁO CÁO VÀO PHẦN MỀM ĐHVB (v3):\n" +
                "• Bước 1: Tạo đủ tệp PDF của các bảng biểu cần báo cáo (mục 1).\n" +
                "• Bước 2: Mở từng tệp, kiểm tra nội dung, ngày tháng, số ký hiệu và ngắt trang.\n" +
                "• Bước 3: Trên phần mềm ĐHVB (v3), đính kèm các tệp PDF trong thư mục lưu vào văn bản báo cáo rồi gửi theo quy trình của đơn vị.\n" +
                "Lưu ý: chỉ gửi tệp sau khi đã kiểm tra lại; sửa số liệu trong Excel thì phải tạo lại tệp PDF.";
            Module_HopThoaiXanhLa.Hien(_f, "Hướng dẫn tạo tệp PDF", "Hướng dẫn tạo tệp PDF",
                "Xuất bằng các phần mềm văn phòng và gửi báo cáo vào ĐHVB (v3)", noiDung, rong: 1040, lamNoi: true);
        }
        private void DinhThanhTrangThai()
        {
            var s = statusStrip1;
            s.BackColor = Color.White;
            s.ForeColor = MauChuNhan;
            s.SizingGrip = false;
            s.Padding = new Padding(Px(10), 0, Px(10), 0);
            s.Paint += (_, e) =>
            {
                using var p = new Pen(MauVienThe);
                e.Graphics.DrawLine(p, 0, 0, s.Width, 0);
            };
            foreach (var lbl in new[] { toolStripStatusLabel1_TongCongTepPdf, toolStripStatusLabel1_DangLoad, toolStripStatusLabel1_GioiThieu })
                lbl.Font = FontTrangThai;
            toolStripStatusLabel1_GioiThieu.LinkColor = MauChinh;
            toolStripStatusLabel1_GioiThieu.ActiveLinkColor = Color.FromArgb(29, 78, 216);
            toolStripStatusLabel1_GioiThieu.VisitedLinkColor = MauChinh;
        }
        private void HoanThienSauLoad()
        {
            // 1. KIỂM TRA TRẠNG THÁI FORM
            if (_f == null || _f.IsDisposed || _f.Disposing)
                return;
            if (!_f.IsHandleCreated)
                return;
            // 2. CẤU HÌNH THANH TIẾN TRÌNH
            var pb = toolStripProgressBar1_TienTrinhXuatTep;
            if (pb != null && !pb.IsDisposed)
            {
                pb.AutoSize = false;
                pb.Size = new Size(
                    Px(200),
                    Px(12));
                pb.Margin = new Padding(
                    Px(2),
                    Px(5),
                    Px(10),
                    Px(5));
            }
            // 3. KHÔNG THAY ĐỔI KÍCH THƯỚC KHI FORM ĐANG MAXIMIZED
            if (_f.WindowState == FormWindowState.Maximized ||
                _f.WindowState == FormWindowState.Minimized)
            {
                return;
            }
            // 4. XÁC ĐỊNH KÍCH THƯỚC TỐI THIỂU CHO BỐ CỤC
            Size kichThuocHienTai = _f.ClientSize;
            Size kichThuocToiThieu = new Size(
                Px(960),
                Px(600));
            Size kichThuocMoi = new Size(
                Math.Max(kichThuocHienTai.Width, kichThuocToiThieu.Width),
                Math.Max(kichThuocHienTai.Height, kichThuocToiThieu.Height));
            // 5. CHỈ THAY ĐỔI KHI THỰC SỰ CẦN THIẾT
            if (kichThuocMoi == kichThuocHienTai)
                return;
            // 6. XÁC ĐỊNH MÀN HÌNH ĐANG HIỂN THỊ FORM
            Rectangle vungManHinh = Screen.FromControl(_f).WorkingArea;
            // 7. CẬP NHẬT KÍCH THƯỚC FORM
            _f.ClientSize = kichThuocMoi;
            // 8. CĂN GIỮA FORM TRONG VÙNG HIỂN THỊ
            int x = vungManHinh.Left +
                    (vungManHinh.Width - _f.Width) / 2;
            int y = vungManHinh.Top +
                    (vungManHinh.Height - _f.Height) / 2;
            // 9. ĐẢM BẢO FORM KHÔNG VƯỢT QUÁ MÀN HÌNH
            x = Math.Max(vungManHinh.Left,
                Math.Min(x, vungManHinh.Right - _f.Width));
            y = Math.Max(vungManHinh.Top,
                Math.Min(y, vungManHinh.Bottom - _f.Height));
            _f.Location = new Point(x, y);
        }
        // =====================================================================================
        //  TIỆN ÍCH TRÌNH BÀY
        // =====================================================================================
        /// <summary>Bọc một control (nằm trong ô TableLayoutPanel) vào thẻ trắng bo góc, không tiêu đề.</summary>
        private static void BocThe(Control noiDung, Padding leThe, Padding demTrong)
        {
            var cha = noiDung.Parent;
            if (cha == null) return;
            var the = new TheBoGocF48 { Dock = DockStyle.Fill, Margin = leThe, Padding = demTrong };
            cha.SuspendLayout();
            try
            {
                if (cha is TableLayoutPanel tlp)
                {
                    var vt = tlp.GetPositionFromControl(noiDung);
                    tlp.Controls.Remove(noiDung);
                    tlp.Controls.Add(the, vt.Column, vt.Row);
                }
                else { cha.Controls.Remove(noiDung); cha.Controls.Add(the); }
                the.Controls.Add(noiDung);
                noiDung.Dock = DockStyle.Fill;
            }
            finally { cha.ResumeLayout(true); }
        }
        /// <summary>Thay GroupBox bằng thẻ có thanh nhấn + tiêu đề; GroupBox được giữ (ẩn) để mã gán .Text vẫn chạy.</summary>
        private void BocTheTieuDe(GroupBox gb, Control noiDung, Padding leThe)
        {
            var cha = gb.Parent;
            if (cha == null) return;
            var the = new TheBoGocF48
            {
                Dock = DockStyle.Fill,
                Margin = leThe,
                TieuDe = gb.Text,
                Padding = new Padding(Px(12), Px(34), Px(12), Px(10))
            };
            cha.SuspendLayout();
            try
            {
                if (cha is TableLayoutPanel tlp)
                {
                    var vt = tlp.GetPositionFromControl(gb);
                    tlp.Controls.Remove(gb);
                    tlp.Controls.Add(the, vt.Column, vt.Row);
                }
                else { cha.Controls.Remove(gb); cha.Controls.Add(the); }
                gb.Visible = false;
                gb.Dock = DockStyle.None;
                the.Controls.Add(noiDung);
                noiDung.Dock = DockStyle.Fill;
                the.Controls.Add(gb);
                gb.TextChanged += (_, _) => the.TieuDe = gb.Text;
            }
            finally { cha.ResumeLayout(true); }
        }
        /// <summary>
        /// Danh sách sheet đang trống (chưa chọn tệp Excel): vẽ hình biểu tượng tệp PDF + lời nhắc ở giữa.
        /// ListBox không có sự kiện Paint => móc WM_PAINT, để ListBox vẽ xong rồi mới vẽ thêm lên trên. Có sheet thì không vẽ gì.
        /// </summary>
        private sealed class VeKhiDanhSachTrong : NativeWindow
        {
            private const int WM_PAINT = 0x000F;
            private static readonly Font FontTieuDe = new Font(Module_HeThong.TenFontHeThongDam, 11F, FontStyle.Regular, GraphicsUnit.Point);
            private static readonly Font FontGoiY = new Font(Module_HeThong.TenFontHeThong, 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            private readonly CheckedListBox _o;
            private VeKhiDanhSachTrong(CheckedListBox o) { _o = o; }
            public static void Gan(CheckedListBox o)
            {
                var v = new VeKhiDanhSachTrong(o);
                void Moc()
                {
                    if (o.IsDisposed || !o.IsHandleCreated || v.Handle == o.Handle) return;
                    if (v.Handle != IntPtr.Zero) v.ReleaseHandle();
                    v.AssignHandle(o.Handle);
                }
                Moc();
                o.HandleCreated += (_, __) => Moc();   // NativeWindow tự nhả khi handle bị hủy (WM_NCDESTROY)
                o.Resize += (_, __) => { if (o.Items.Count == 0) o.Invalidate(); };   // hình nằm giữa => đổi cỡ phải vẽ lại cả vùng
                o.EnabledChanged += (_, __) => o.Invalidate();
                // Đang kéo tệp Excel hợp lệ qua danh sách => viền nét đứt xanh. Form đăng ký DragEnter trước (constructor) nên e.Effect đã có kết quả kiểm tra.
                void DatKeo(bool keo) { if (v._dangKeo == keo) return; v._dangKeo = keo; o.Invalidate(); }
                o.DragEnter += (_, e) => DatKeo(e.Effect != DragDropEffects.None);
                o.DragLeave += (_, __) => DatKeo(false);
                o.DragDrop += (_, __) => DatKeo(false);
            }
            private bool _dangKeo;
            protected override void WndProc(ref Message m)
            {
                base.WndProc(ref m);
                if (m.Msg != WM_PAINT || _o.IsDisposed || (_o.Items.Count > 0 && !_dangKeo)) return;
                try
                {
                    using var g = Graphics.FromHwnd(m.HWnd);
                    var rc = _o.ClientRectangle;
                    if (_dangKeo)
                    {
                        // Có sheet rồi: phủ trắng để báo "thả vào là thay tệp", không vẽ chồng lên tên sheet
                        if (_o.Items.Count > 0) g.Clear(Color.White);
                        VeVienKeoTha(g, rc, _o);
                    }
                    Ve(g, rc, _o, _dangKeo);
                }
                catch { /* chỉ là hình minh họa: lỗi vẽ không được làm hỏng danh sách */ }
            }
            private static void VeVienKeoTha(Graphics g, Rectangle rc, Control o)
            {
                int le = o.LogicalToDeviceUnits(4);
                var r = Rectangle.Inflate(rc, -le, -le);
                if (r.Width < 10 || r.Height < 10) return;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using var nen = new SolidBrush(Color.FromArgb(239, 246, 255));
                using var vien = new Pen(MauChinh, Math.Max(1.5f, o.LogicalToDeviceUnits(2))) { DashStyle = DashStyle.Dash };
                using var p = BoGocBanKinh(r, o.LogicalToDeviceUnits(10));
                g.FillPath(nen, p);
                g.DrawPath(vien, p);
            }
            private static void Ve(Graphics g, Rectangle rc, Control o, bool dangKeo)
            {
                if (rc.Width < 40 || rc.Height < 40) return;
                int Px(int v) => o.LogicalToDeviceUnits(v);
                int cao1 = TextRenderer.MeasureText(g, "Ag", FontTieuDe).Height;
                int cao2 = TextRenderer.MeasureText(g, "Ag", FontGoiY).Height;
                // Cỡ hình co theo chỗ trống (danh sách thấp ở DPI lớn vẫn đủ chỗ cho chữ); quá thấp thì chỉ vẽ hình
                int caoHinh = Math.Min(Px(84), rc.Height - cao1 - cao2 - Px(24));
                bool coChu = caoHinh >= Px(36);
                if (!coChu) caoHinh = Math.Min(Px(84), rc.Height - Px(8));
                if (caoHinh < Px(24)) return;
                int rongHinh = caoHinh * 3 / 4;
                int tong = caoHinh + (coChu ? Px(12) + cao1 + Px(4) + cao2 : 0);
                int y0 = rc.Top + (rc.Height - tong) / 2;
                var hinh = new Rectangle(rc.Left + (rc.Width - rongHinh) / 2, y0, rongHinh, caoHinh);
                g.SmoothingMode = SmoothingMode.AntiAlias;
                VeHinhTepPdf(g, hinh, o.Enabled);
                if (!coChu) return;
                var mau1 = dangKeo ? MauChinh : o.Enabled ? Color.FromArgb(51, 65, 85) : Color.FromArgb(148, 163, 184);
                var mau2 = Color.FromArgb(148, 163, 184);
                const TextFormatFlags canGiua = TextFormatFlags.HorizontalCenter | TextFormatFlags.Top | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis;
                bool coTep = o is ListBox lb && lb.Items.Count > 0;
                string tieuDe = !dangKeo ? "Chưa có tệp Excel nào" : coTep ? "Thả tệp vào đây để thay tệp Excel hiện tại" : "Thả tệp vào đây";
                string goiY = dangKeo ? "Các sheet của tệp sẽ hiện tại đây để tạo tệp (*.pdf)"
                                      : "Bấm nút chọn tệp Excel ở trên hoặc kéo thả tệp (*.xlsx, *.xlsm) vào đây";
                int y = hinh.Bottom + Px(12);
                TextRenderer.DrawText(g, tieuDe, FontTieuDe, new Rectangle(rc.Left, y, rc.Width, cao1), mau1, canGiua);
                y += cao1 + Px(4);
                TextRenderer.DrawText(g, goiY, FontGoiY,
                    new Rectangle(rc.Left + Px(8), y, Math.Max(10, rc.Width - Px(16)), cao2), mau2, canGiua);
            }
            /// <summary>Tờ giấy gấp góc trên-phải, vài dòng chữ mờ, dải đỏ chữ "PDF" thò ra mép trái.</summary>
            private static void VeHinhTepPdf(Graphics g, Rectangle r, bool sang)
            {
                float w = r.Width, h = r.Height, x = r.Left, y = r.Top;
                float gap = w * 0.30f;          // cạnh góc gấp
                float bk = Math.Max(2f, w * 0.08f);
                var mauVien = sang ? Color.FromArgb(203, 213, 225) : Color.FromArgb(226, 232, 240);
                var mauDo = sang ? Color.FromArgb(220, 38, 38) : Color.FromArgb(252, 165, 165);
                float net = Math.Max(1.2f, w / 40f);
                // Bóng mờ phía dưới
                using (var bong = new SolidBrush(Color.FromArgb(18, 15, 23, 42)))
                    g.FillEllipse(bong, x + w * 0.1f, y + h - h * 0.02f, w * 0.8f, h * 0.06f);
                // Thân tờ giấy (góc trên-phải cắt chéo)
                using (var p = new GraphicsPath())
                {
                    p.AddArc(x, y, bk * 2, bk * 2, 180, 90);
                    p.AddLine(x + bk, y, x + w - gap, y);
                    p.AddLine(x + w - gap, y, x + w, y + gap);
                    p.AddArc(x + w - bk * 2, y + h - bk * 2, bk * 2, bk * 2, 0, 90);
                    p.AddArc(x, y + h - bk * 2, bk * 2, bk * 2, 90, 90);
                    p.CloseFigure();
                    using var nen = new SolidBrush(Color.White);
                    using var vien = new Pen(mauVien, net);
                    g.FillPath(nen, p);
                    g.DrawPath(vien, p);
                }
                // Góc gấp
                using (var p = new GraphicsPath())
                {
                    p.AddLine(x + w - gap, y, x + w - gap, y + gap - bk * 0.6f);
                    p.AddLine(x + w - gap + bk * 0.6f, y + gap, x + w, y + gap);
                    p.CloseFigure();
                    using var nen = new SolidBrush(Color.FromArgb(241, 245, 249));
                    using var vien = new Pen(mauVien, net) { LineJoin = LineJoin.Round };
                    g.FillPath(nen, p);
                    g.DrawPath(vien, p);
                }
                // Vài dòng chữ mờ trên trang
                using (var but = new Pen(Color.FromArgb(226, 232, 240), Math.Max(1.5f, h * 0.035f)) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                {
                    float le = w * 0.18f;
                    g.DrawLine(but, x + le, y + h * 0.22f, x + w - gap - w * 0.08f, y + h * 0.22f);
                    g.DrawLine(but, x + le, y + h * 0.34f, x + w - le, y + h * 0.34f);
                    g.DrawLine(but, x + le, y + h * 0.46f, x + w - le * 1.8f, y + h * 0.46f);
                }
                // Dải đỏ chữ PDF thò ra mép trái
                var dai = new RectangleF(x - w * 0.14f, y + h * 0.58f, w * 0.92f, h * 0.24f);
                using (var p = BoGocBanKinhThuc(dai, Math.Max(2f, dai.Height * 0.22f)))
                using (var nen = new SolidBrush(mauDo))
                    g.FillPath(nen, p);
                using var font = new Font(Module_HeThong.TenFontHeThongDam, Math.Max(6f, dai.Height * 0.62f), FontStyle.Bold, GraphicsUnit.Pixel);
                using var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                var tr = g.TextRenderingHint;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
                g.DrawString("PDF", font, Brushes.White, dai, sf);
                g.TextRenderingHint = tr;
            }
        }
        private static void KieuNut(Krypton.Toolkit.KryptonButton b, Font font,
            (Color Nen, Color Hover, Color Down, Color Vien, Color Chu) m)
        {
            b.StateCommon.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            b.StateCommon.Border.Rounding = 8F;
            b.StateCommon.Border.Width = 1;
            b.StateCommon.Content.ShortText.Font = font;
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
            b.StateDisabled.Back.Color1 = Color.FromArgb(241, 245, 249); b.StateDisabled.Back.Color2 = Color.FromArgb(241, 245, 249);
            b.StateDisabled.Border.Color1 = Color.FromArgb(226, 232, 240); b.StateDisabled.Border.Color2 = Color.FromArgb(226, 232, 240);
            b.StateDisabled.Content.ShortText.Color1 = Color.FromArgb(148, 163, 184);
        }
        // =====================================================================================
        //  LỚP PHỤ TRỢ: THẺ TRẮNG BO GÓC
        // =====================================================================================
        internal sealed class TheBoGocF48 : Panel
        {
            private string _tieuDe = "";
            [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Visible)]
            public string TieuDe
            {
                get => _tieuDe;
                set { _tieuDe = value ?? ""; Invalidate(); }
            }
            public TheBoGocF48()
            {
                SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
                BackColor = Color.White;
            }
            protected override void OnPaintBackground(PaintEventArgs e) =>
                e.Graphics.Clear(Parent?.BackColor ?? MauNenTrang);
            protected override void OnPaint(PaintEventArgs e)
            {
                if (Width < 4 || Height < 4) return;
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                int d = (int)(20 * DeviceDpi / 96f);
                var r = new Rectangle(0, 0, Width - 1, Height - 1);
                using var path = TaoDuongBoGoc(r, d);
                using var b = new SolidBrush(Color.White);
                using var p = new Pen(MauVienThe);
                g.FillPath(b, path);
                g.DrawPath(p, path);
                if (_tieuDe.Length > 0)
                {
                    float k = DeviceDpi / 96f;
                    int x = (int)(14 * k), w = Math.Max(3, (int)(3 * k));
                    using (var bar = new SolidBrush(MauChinh))
                        g.FillRectangle(bar, x, (int)(12 * k), w, (int)(14 * k));
                    TextRenderer.DrawText(g, _tieuDe, FontTieuDeThe, new Point(x + w + (int)(7 * k), (int)(10 * k)), MauChuDam,
                        TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix | TextFormatFlags.Left | TextFormatFlags.SingleLine);
                }
            }
        }
    }
}

// ════════════════════ Phần gộp từ Module_XuatPdfOffice.cs (2026-12-09) ════════════════════
namespace PhanMemThiDua2026
{
    // =====================================================================================
    //  ĐỘNG CƠ XUẤT PDF TỪ EXCEL — TÁCH KHỎI GIAO DIỆN (Form7_4_CongCu_XuatTepPdf chỉ gọi, không chứa logic xuất)
    //
    //  Sheet biểu mẫu của phần mềm (tệp không có hình vẽ): BỘ VẼ CỦA PHẦN MỀM trước — nhanh hơn ~10 lần, không mở Office
    //  (không có hộp tiến trình của Excel, không COM, không chạy tiến trình ngoài).
    //  Sheet khác / tệp có hình vẽ / bộ vẽ lỗi:  Microsoft Excel → WPS Spreadsheets → LibreOffice → bộ vẽ (phương án cuối).
    //  Bộ vẽ (ClosedXML + MoHinhTrangIn, như "Xem trước khi in") KHÔNG vẽ hình ảnh / biểu đồ.
    //  - Mỗi động cơ chỉ xuất những sheet CHƯA xong; sheet đã xong ở động cơ trước không làm lại.
    //  - Lỗi "của người dùng" (đường dẫn quá dài, tệp PDF đang mở, không có quyền ghi...) dừng ngay,
    //    KHÔNG chuyển động cơ (bản cũ chuyển sang LibreOffice rồi ghi đè âm thầm).
    //  - Không bao giờ đụng vào tệp gốc: mọi động cơ làm việc trên BẢN SAO TẠM (đọc được cả khi tệp đang mở trong Excel/WPS).
    //  - COM chạy trên luồng STA riêng (chuẩn của Office); giám sát thời gian bằng đồng hồ canh, chỉ tiêu diệt tiến trình
    //    MÀ CHÍNH PHẦN MỀM KHỞI TẠO (không bao giờ kill Excel/WPS đang mở của người dùng).
    //  - Mọi PDF xuất ra thư mục tạm rồi mới chuyển vào đích: không để lại tệp cụt/rỗng ở thư mục đích.
    // =====================================================================================
    //TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026
    internal readonly record struct MucXuatPdf(string TenSheet, string TenPdf);
    internal readonly record struct ThongTinThayThe(string DiaDiemThangNam, string TextKemTheo, int LenDau, int LenGiua);
    internal sealed class KetQuaXuatPdf
    {
        public List<string> DaTao { get; } = new();
        public List<(string Sheet, string Loi)> ThatBai { get; } = new();
        public string? FileCuoi { get; set; }
        public string TenDongCo { get; set; } = "";
        public int SoTepBoVe { get; set; }                       // số tệp do bộ vẽ của phần mềm tạo (máy không dùng được Office)
        public List<string> SheetCoHinh { get; } = new();        // trong số đó, sheet có hình ảnh (bộ vẽ bỏ qua hình)
        public List<string> LyDoKhongDungOffice { get; } = new(); // vì sao Excel/WPS/LibreOffice không xuất được (báo + ghi nhật ký)
    }
    /// <summary>Lỗi do điều kiện của người dùng (cần họ xử lý): dừng hẳn, không thử động cơ khác.</summary>
    internal sealed class LoiNguoiDungException : Exception
    {
        public LoiNguoiDungException(string message) : base(message) { }
    }
    /// <summary>Động cơ này không dùng được (chưa cài, treo, từ chối PDF...): thử động cơ kế tiếp.</summary>
    internal sealed class LoiDongCoException : Exception
    {
        public LoiDongCoException(string message) : base(message) { }
    }
    internal static class Module_XuatPdfOffice
    {
        private const int GioiHanDuongDan = 250;                 // an toàn dưới MAX_PATH = 260
        private const int ThoiGianToiDaMoiSheetCom = 90_000;     // ms
        private const int ThoiGianToiDaMoiSheetLibre = 120_000;  // ms (máy yếu / lần chạy đầu tạo hồ sơ)
        private static readonly string[] ProgIdCom = { "Excel.Application", "Ket.Application", "ET.Application" };
        private const string TieuDeTep = "Ban quyen thuoc PhanMemThiDua2026";
        private const string TacGiaTep = "TrungKien_0975287973";
        private const string GhiChuTep = "Tep tin duoc xuat tu he thong";
        [DllImport("user32.dll", SetLastError = true)]
        private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);
        // =====================================================================================
        //  1) TIỆN ÍCH CÔNG KHAI
        // =====================================================================================
        /// <summary>Tên tệp PDF hợp lệ trên Windows (bỏ ký tự cấm, thêm .pdf, bỏ khoảng trắng/dấu chấm cuối).</summary>
        public static string TenTepHopLe(string ten)
        {
            string s = ten ?? "";
            foreach (char c in Path.GetInvalidFileNameChars()) s = s.Replace(c.ToString(), "");
            s = s.Trim();
            if (!s.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase)) s += ".pdf";
            return s;
        }
        /// <summary>Liệt kê tên sheet (bỏ THONG_TIN). Đọc bằng luồng chia sẻ nên tệp đang mở trong Excel/WPS vẫn đọc được. Chạy ở luồng nền.</summary>
        public static List<string> LietKeTenSheet(string excelPath)
        {
            try
            {
                if (Module_ExcelAnToan.KiemTraGoiDoc(excelPath) is string loiGoi) throw new InvalidDataException(loiGoi);
                using var fs = new FileStream(excelPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
                using var wb = new XLWorkbook(fs);
                var ds = new List<string>();
                foreach (var ws in wb.Worksheets)
                {
                    if (ws.Name.Equals("THONG_TIN", StringComparison.OrdinalIgnoreCase)) continue;
                    ds.Add(ws.Name);
                }
                if (ds.Count == 0) throw new InvalidDataException("Tệp Excel này không có sheet dữ liệu nào hợp lệ!");
                return ds;
            }
            catch (InvalidDataException) { throw; }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                throw new IOException("Không đọc được tệp Excel (đang bị khóa hoặc không đủ quyền): " + ex.Message, ex);
            }
        }
        public static string? TimLibreOffice()
        {
            string portable = Path.Combine(AppContext.BaseDirectory, "LibreOffice", "program", "soffice.exe");
            if (File.Exists(portable)) return portable;
            foreach (var goc in new[]
            {
                Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
                Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),
            })
            {
                if (string.IsNullOrEmpty(goc)) continue;
                string p = Path.Combine(goc, "LibreOffice", "program", "soffice.exe");
                if (File.Exists(p)) return p;
            }
            return null;
        }
        // =====================================================================================
        //  2) ĐIỂM VÀO
        // =====================================================================================
        /// <param name="baoDaXong">Gọi (từ luồng nền) mỗi khi xong thêm 1 tệp; tham số = tổng số tệp đã xong.</param>
        public static async Task<KetQuaXuatPdf> XuatAsync(
            string excelGoc, string thuMucDich, IReadOnlyList<MucXuatPdf> danhSach,
            ThongTinThayThe tt, Action<int>? baoDaXong, CancellationToken ct = default)
        {
            var p = new PhienXuat { TT = tt, Bao = baoDaXong, Ct = ct };
            p.Muc.AddRange(KiemTraTruocKhiXuat(thuMucDich, danhSach));
            // Thư mục làm việc trong Database\NhatKyNhaPhatTrien\TepTam thay cho %TEMP% (= AppData\Local\Temp)
            string thuMucLamViec = Path.Combine(Module_NhatKyNhaPhatTrien.ThuMucTam, "PMTD_Xuat_" + Guid.NewGuid().ToString("N"));
            try
            {
                Directory.CreateDirectory(thuMucLamViec);
                p.ThuMucTam = thuMucLamViec;
                p.BanSao = TaoBanSao(excelGoc, thuMucLamViec);
                var nhatKyDongCo = p.NhatKyDongCo;   // dùng chung với các động cơ (lỗi từng sheet cũng ghi vào)
                // Đường nhanh: biểu mẫu của phần mềm tự vẽ, không cần Office
                if (!CoHinhVe(p.BanSao))
                {
                    try { await Task.Run(() => XuatBangBoVe(p, chiBieuMau: true), ct).ConfigureAwait(false); }
                    catch (LoiNguoiDungException) { throw; }
                    catch (OperationCanceledException) { throw; }
                    catch (Exception ex) { Debug.WriteLine("[XuatPdf] Đường nhanh dừng, chuyển Office: " + ex.Message); }
                }
                foreach (string progId in ProgIdCom)
                {
                    if (!p.ConLai.Any()) break;
                    ct.ThrowIfCancellationRequested();
                    try
                    {
                        await ChayStaAsync(() => XuatBangCom(progId, p)).ConfigureAwait(false);
                    }
                    catch (LoiNguoiDungException) { throw; }
                    catch (OperationCanceledException) { throw; }
                    catch (Exception ex)
                    {
                        p.GhiNhatKyDongCo($"{TenDongCo(progId)}: {ex.Message}");
                        Debug.WriteLine($"[XuatPdf] Động cơ {progId} dừng: {ex.Message}");
                    }
                }
                if (p.ConLai.Any())
                {
                    string? libre = TimLibreOffice();
                    if (libre == null)
                    {
                        p.GhiNhatKyDongCo("LibreOffice: không tìm thấy.");
                    }
                    else
                    {
                        try
                        {
                            await Task.Run(() => XuatBangLibreOffice(libre, p), ct).ConfigureAwait(false);
                        }
                        catch (LoiNguoiDungException) { throw; }
                        catch (OperationCanceledException) { throw; }
                        catch (Exception ex)
                        {
                            p.GhiNhatKyDongCo($"LibreOffice: {ex.Message}");
                            Debug.WriteLine("[XuatPdf] LibreOffice dừng: " + ex.Message);
                        }
                    }
                }
                // Phương án cuối: không cần Office — bộ vẽ trang in của phần mềm
                if (p.ConLai.Any())
                {
                    try { await Task.Run(() => XuatBangBoVe(p, chiBieuMau: false), ct).ConfigureAwait(false); }
                    catch (LoiNguoiDungException) { throw; }
                    catch (OperationCanceledException) { throw; }
                    catch (Exception ex)
                    {
                        p.GhiNhatKyDongCo($"Bộ vẽ của phần mềm: {ex.Message}");
                        Debug.WriteLine("[XuatPdf] Bộ vẽ dừng: " + ex.Message);
                    }
                }
                // Không động cơ nào xuất được dù chỉ 1 tệp, và cũng không có lỗi theo từng sheet → báo rõ nguyên nhân
                if (p.DaTao.Count == 0 && p.Loi.Count == 0)
                {
                    throw new Exception(
                        "Không thể tạo tệp PDF (đã thử Microsoft Excel, WPS, LibreOffice và bộ vẽ của phần mềm).\n" +
                        string.Join("\n", nhatKyDongCo.Select(x => "• " + x)));
                }
                var kq = new KetQuaXuatPdf { FileCuoi = p.FileCuoi, TenDongCo = p.TenDongCoDung ?? "" };
                kq.DaTao.AddRange(p.DaTao);
                kq.SoTepBoVe = p.SoTepBoVe;
                kq.SheetCoHinh.AddRange(p.SheetCoHinh);
                if (p.SoTepBoVe > 0) kq.LyDoKhongDungOffice.AddRange(nhatKyDongCo.Distinct());
                foreach (var m in p.Muc)
                {
                    if (p.Xong.Contains(m.Muc.TenSheet)) continue;
                    p.Loi.TryGetValue(m.Muc.TenSheet, out string? loi);
                    kq.ThatBai.Add((m.Muc.TenSheet, loi ?? "Không có động cơ nào xuất được sheet này."));
                }
                return kq;
            }
            finally
            {
                try { if (Directory.Exists(thuMucLamViec)) Directory.Delete(thuMucLamViec, true); }
                catch (Exception ex) { Debug.WriteLine("[XuatPdf] Không dọn được thư mục tạm: " + ex.Message); }
            }
        }
        // =====================================================================================
        //  3) KIỂM TRA TRƯỚC KHI XUẤT (gom TẤT CẢ vấn đề rồi báo 1 lần)
        // =====================================================================================
        private static List<(MucXuatPdf Muc, string Dich)> KiemTraTruocKhiXuat(string thuMucDich, IReadOnlyList<MucXuatPdf> ds)
        {
            if (ds.Count == 0) throw new LoiNguoiDungException("Vui lòng tích chọn ít nhất 1 sheet để xuất tệp *.pdf.");
            if (!Directory.Exists(thuMucDich)) throw new LoiNguoiDungException("Thư mục đích để lưu tệp *.pdf không tồn tại.");
            try
            {
                string probe = Path.Combine(thuMucDich, ".pmtd_" + Guid.NewGuid().ToString("N"));
                using (new FileStream(probe, FileMode.CreateNew, FileAccess.Write, FileShare.None, 1, FileOptions.DeleteOnClose)) { }
            }
            catch (UnauthorizedAccessException)
            {
                throw new LoiNguoiDungException("Hệ thống không có quyền ghi dữ liệu vào thư mục này (Bị từ chối truy cập).\n" +
                    "Vui lòng chọn thư mục khác (Ví dụ: Desktop, Documents) hoặc chạy phần mềm bằng quyền Quản trị viên.");
            }
            catch (Exception ex)
            {
                throw new LoiNguoiDungException("Thư mục đích đang bị lỗi hoặc không thể truy cập:\n" + ex.Message);
            }
            var ketQua = new List<(MucXuatPdf, string)>();
            var daDung = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var tooLong = new List<string>();
            var trung = new List<string>();
            var biKhoa = new List<string>();
            foreach (var m in ds)
            {
                string ten = TenTepHopLe(m.TenPdf);
                string dich = Path.Combine(thuMucDich, ten);
                if (dich.Length >= GioiHanDuongDan) { tooLong.Add($"{ten} ({dich.Length} ký tự)"); continue; }
                if (!daDung.Add(dich)) { trung.Add(ten); continue; }
                if (File.Exists(dich))
                {
                    try { using var fs = new FileStream(dich, FileMode.Open, FileAccess.Write, FileShare.None); }
                    catch (IOException) { biKhoa.Add(ten); }
                    catch (UnauthorizedAccessException) { biKhoa.Add(ten + " (chỉ đọc / bị từ chối truy cập)"); }
                }
                ketQua.Add((m, dich));
            }
            var loi = new List<string>();
            if (tooLong.Count > 0) loi.Add("Đường dẫn quá dài — hãy chọn thư mục lưu ngắn hơn (VD: Desktop):\n  • " + string.Join("\n  • ", tooLong));
            if (trung.Count > 0) loi.Add("Có các sheet cùng ra một tên tệp (sẽ ghi đè lẫn nhau):\n  • " + string.Join("\n  • ", trung));
            if (biKhoa.Count > 0) loi.Add("Các tệp PDF sau đang được mở bằng phần mềm khác (Foxit, Chrome...) — hãy đóng rồi xuất lại:\n  • " + string.Join("\n  • ", biKhoa));
            if (loi.Count > 0) throw new LoiNguoiDungException(string.Join("\n\n", loi));
            return ketQua;
        }
        private static string TaoBanSao(string nguon, string thuMuc)
        {
            string dich = Path.Combine(thuMuc, "nguon" + Path.GetExtension(nguon));
            try
            {
                using var src = new FileStream(nguon, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
                using var dst = new FileStream(dich, FileMode.CreateNew, FileAccess.Write, FileShare.None);
                src.CopyTo(dst);
                return dich;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                throw new LoiNguoiDungException("Không đọc được tệp Excel nguồn (đang bị khóa hoặc không đủ quyền):\n" + ex.Message);
            }
        }
        // =====================================================================================
        //  4) TRẠNG THÁI MỘT PHIÊN XUẤT (dùng chung giữa các động cơ)
        // =====================================================================================
        private sealed class PhienXuat
        {
            public string BanSao = "";
            public string ThuMucTam = "";
            public ThongTinThayThe TT;
            public Action<int>? Bao;
            public CancellationToken Ct;
            public readonly List<(MucXuatPdf Muc, string Dich)> Muc = new();
            public readonly HashSet<string> Xong = new(StringComparer.OrdinalIgnoreCase);
            public readonly Dictionary<string, string> Loi = new(StringComparer.OrdinalIgnoreCase);
            public readonly List<string> DaTao = new();
            public string? FileCuoi;
            public string? TenDongCoDung;
            public int SoTepBoVe;
            public readonly List<string> SheetCoHinh = new();
            public readonly List<string> NhatKyDongCo = new();   // lý do từng động cơ không xuất được (kể cả lỗi từng sheet)
            private readonly Lock _khoa = new();
            public void GhiNhatKyDongCo(string dong) { lock (_khoa) NhatKyDongCo.Add(dong); }
            public IEnumerable<(MucXuatPdf Muc, string Dich)> ConLai
            {
                get { lock (_khoa) return Muc.Where(m => !Xong.Contains(m.Muc.TenSheet)).ToList(); }
            }
            public void DanhDauXong(MucXuatPdf m, string dich, string dongCo)
            {
                int tong;
                lock (_khoa)
                {
                    Xong.Add(m.TenSheet);
                    Loi.Remove(m.TenSheet);
                    DaTao.Add(dich);
                    FileCuoi = dich;
                    TenDongCoDung ??= dongCo;
                    tong = Xong.Count;
                }
                try { Bao?.Invoke(tong); } catch { /* giao diện đã đóng: bỏ qua */ }
            }
            public void GhiLoi(string sheet, string loi) { lock (_khoa) Loi[sheet] = loi; }
        }
        private static Task ChayStaAsync(Action viec)
        {
            var tcs = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            var t = new Thread(() =>
            {
                // Excel/WPS đang bận (vừa khởi động, đang tính công thức, đang mở tệp...) sẽ TỪ CHỐI lệnh COM
                // (RPC_E_CALL_REJECTED / "Call was rejected by callee") => trước đây có lúc Excel bị bỏ qua và
                // tệp phải xuất bằng bộ vẽ. Bộ lọc thông điệp OLE (cách Microsoft khuyến nghị) tự gọi lại sau 100 ms.
                bool coBoLoc = BoLocGoiLaiCom.DangKy();
                try { viec(); tcs.SetResult(); }
                catch (Exception ex) { tcs.SetException(ex); }
                finally { if (coBoLoc) BoLocGoiLaiCom.Huy(); }
            })
            { IsBackground = true, Name = "XuatPdf-COM" };
            t.SetApartmentState(ApartmentState.STA);
            t.Start();
            return tcs.Task;
        }
        /// <summary>IOleMessageFilter cho luồng STA điều khiển Excel/WPS: lệnh bị từ chối vì máy chủ bận thì gọi lại (tối đa 60 giây).</summary>
        private sealed class BoLocGoiLaiCom : IBoLocThongDiepOle
        {
            private const int ServerCallIsHandled = 0;
            private const int ServerCallRetryLater = 2;
            private const int PendingMsgWaitDefProcess = 2;
            private const int ThoiGianGoiLaiToiDaMs = 60_000;
            [DllImport("ole32.dll")]
            private static extern int CoRegisterMessageFilter(IBoLocThongDiepOle? boLocMoi, out IBoLocThongDiepOle? boLocCu);
            public static bool DangKy()
            {
                try { return CoRegisterMessageFilter(new BoLocGoiLaiCom(), out _) == 0; }
                catch (Exception ex) { Debug.WriteLine("[XuatPdf] Không đăng ký được bộ lọc COM: " + ex.Message); return false; }
            }
            public static void Huy()
            {
                try { CoRegisterMessageFilter(null, out _); } catch { }
            }
            int IBoLocThongDiepOle.HandleInComingCall(int loaiGoi, IntPtr nguoiGoi, int soTick, IntPtr thongTin) => ServerCallIsHandled;
            int IBoLocThongDiepOle.RetryRejectedCall(IntPtr mayChu, int soTick, int loaiTuChoi)
                => loaiTuChoi == ServerCallRetryLater && soTick < ThoiGianGoiLaiToiDaMs ? 100 : -1;   // 100 ms rồi gọi lại; -1 = bỏ
            int IBoLocThongDiepOle.MessagePending(IntPtr mayChu, int soTick, int loaiCho) => PendingMsgWaitDefProcess;
        }
        [ComImport, Guid("00000016-0000-0000-C000-000000000046"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IBoLocThongDiepOle
        {
            [PreserveSig] int HandleInComingCall(int loaiGoi, IntPtr nguoiGoi, int soTick, IntPtr thongTin);
            [PreserveSig] int RetryRejectedCall(IntPtr mayChu, int soTick, int loaiTuChoi);
            [PreserveSig] int MessagePending(IntPtr mayChu, int soTick, int loaiCho);
        }
        private static string TenDongCo(string progId) => progId switch
        {
            "Excel.Application" => "Microsoft Excel",
            "Ket.Application" or "ET.Application" => "WPS Spreadsheets",
            _ => progId
        };
        // =====================================================================================
        //  5) ĐỘNG CƠ COM: MICROSOFT EXCEL / WPS  (chạy trên luồng STA)
        // =====================================================================================
        private static void XuatBangCom(string progId, PhienXuat p)
        {
            Type? loai = Type.GetTypeFromProgID(progId);
            if (loai == null) throw new LoiDongCoException("chưa được cài đặt.");
            var pidTruoc = LayPidUngDungVanPhong();
            object? app = null, wbs = null, wb = null;
            int pid = 0;
            bool nenQuit = true;
            try
            {
                app = Activator.CreateInstance(loai) ?? throw new LoiDongCoException("không khởi tạo được tiến trình.");
                dynamic a = app;
                pid = TimPid(a, pidTruoc);
                // Dùng chung phiên của người dùng: tuyệt đối không Quit/đổi cấu hình/kill phiên đó
                if (pid > 0 && pidTruoc.Contains(pid))
                {
                    nenQuit = false;
                    throw new LoiDongCoException("đang dùng chung phiên đang mở của người dùng, bỏ qua để không ảnh hưởng dữ liệu của bạn.");
                }
                KiemTraSanSang(a, pid, pidTruoc);
                Thu(() => a.Visible = false);
                Thu(() => a.DisplayAlerts = false);
                Thu(() => a.ScreenUpdating = false);
                Thu(() => a.EnableEvents = false);
                Thu(() => a.AskToUpdateLinks = false);
                Thu(() => a.AutomationSecurity = 3);   // msoAutomationSecurityForceDisable: KHÔNG chạy macro của tệp .xlsm
                wbs = a.Workbooks;
                try { wb = ((dynamic)wbs).Open(p.BanSao, 0, true); }   // UpdateLinks=0, ReadOnly=true
                catch (COMException ex) { throw new LoiDongCoException("không mở được tệp: " + ex.Message); }
                dynamic w = wb!;
                DatThuocTinh(wb!, "Title", TieuDeTep);
                DatThuocTinh(wb!, "Author", TacGiaTep);
                DatThuocTinh(wb!, "Comments", GhiChuTep);
                DatThuocTinh(wb!, "Company", "Admin: " + Module_TaiKhoan.TenTaiKhoan_RAM);
                foreach (var (muc, dich) in p.ConLai)
                {
                    p.Ct.ThrowIfCancellationRequested();
                    object? sheetsObj = null, sheet = null;
                    try
                    {
                        sheetsObj = w.Worksheets;
                        sheet = ((dynamic)sheetsObj).Item(muc.TenSheet);
                        // Sheet ẩn (Hidden/VeryHidden): ExportAsFixedFormat báo "Value does not fall within the expected range"
                        // => trước đây rơi xuống bộ vẽ + hộp "Cần kiểm tra lại". Đây là BẢN SAO TẠM, đóng không lưu: cho hiện rồi xuất.
                        try { if ((int)((dynamic)sheet).Visible != -1) ((dynamic)sheet).Visible = -1; }   // xlSheetVisible
                        catch (Exception ex) { Debug.WriteLine($"[XuatPdf] Không hiện được sheet ẩn {muc.TenSheet}: {ex.Message}"); }   // sổ khóa cấu trúc: để như cũ
                        ApDungDinhDangCom((dynamic)sheet, muc.TenSheet, p.TT);
                        string tam = Path.Combine(p.ThuMucTam, Guid.NewGuid().ToString("N") + ".pdf");
                        bool hetGio = false;
                        using var canh = new System.Threading.Timer(_ =>
                        {
                            hetGio = true;
                            TieuDietNeuLaCuaToi(pid, pidTruoc);
                        }, null, ThoiGianToiDaMoiSheetCom, Timeout.Infinite);
                        try
                        {
                            // Tham số: Type=0(PDF), Filename, Quality=0(Standard), IncludeDocProperties=true, IgnorePrintAreas=false, From, To, OpenAfterPublish=false
                            ((dynamic)sheet).ExportAsFixedFormat(0, tam, 0, true, false, Type.Missing, Type.Missing, false);
                        }
                        catch (COMException ce)
                        {
                            if (hetGio) throw new LoiDongCoException($"bị treo quá {ThoiGianToiDaMoiSheetCom / 1000} giây khi xuất '{muc.TenSheet}' (có thể do hộp thoại ẩn), đã dừng tiến trình.");
                            if (ce.ErrorCode == -2146827284 || ce.ErrorCode == -2146827285)
                                throw new LoiDongCoException("phiên bản Office này không hỗ trợ xuất PDF trực tiếp hoặc đang ở chế độ giới hạn chức năng.");
                            if (DongCoDaChet(ce.HResult)) throw new LoiDongCoException("tiến trình bị đóng giữa chừng.");
                            throw;
                        }
                        finally { canh.Change(Timeout.Infinite, Timeout.Infinite); }
                        HoanTatTep(tam, dich, p, muc, TenDongCo(progId));
                    }
                    catch (OperationCanceledException) { throw; }
                    catch (LoiDongCoException) { throw; }
                    catch (Exception ex)
                    {
                        p.GhiLoi(muc.TenSheet, ex.Message);   // lỗi riêng 1 sheet: ghi nhận, làm tiếp sheet khác
                        p.GhiNhatKyDongCo($"{TenDongCo(progId)} (sheet {muc.TenSheet}): {ex.Message}");
                        Debug.WriteLine($"[XuatPdf/{progId}] sheet {muc.TenSheet}: {ex.Message}");
                    }
                    finally
                    {
                        Tha(sheet);
                        Tha(sheetsObj);
                    }
                }
            }
            finally
            {
                if (wb != null) { try { ((dynamic)wb).Close(false); } catch { } Tha(wb); }
                Tha(wbs);
                if (app != null)
                {
                    if (nenQuit) { try { ((dynamic)app).Quit(); } catch { } }
                    Tha(app);
                }
                GC.Collect(); GC.WaitForPendingFinalizers();
                GC.Collect(); GC.WaitForPendingFinalizers();
                if (nenQuit) DamBaoThoat(pid, pidTruoc);
            }
        }
        /// <summary>Điền địa điểm / ngày tháng / dòng "Kèm theo" vào các sheet biểu mẫu (dùng cho LibreOffice và bộ vẽ).</summary>
        private static void DienThongTin(XLWorkbook wb, ThongTinThayThe tt)
        {
            foreach (var ws in wb.Worksheets)
            {
                var o = OTheoSheet(ws.Name);
                if (o == null) continue;
                try
                {
                    ws.Cell(o.Value.DiaDiem).Value = tt.DiaDiemThangNam;
                    ws.Cell(o.Value.KemTheo).Value = tt.TextKemTheo;
                    ws.Cell(o.Value.KemTheo).GetRichText().Substring(tt.LenDau, tt.LenGiua).SetUnderline();
                }
                catch (Exception ex) { Debug.WriteLine($"[XuatPdf] Định dạng (ClosedXML) {ws.Name}: {ex.Message}"); }
            }
        }
        // =====================================================================================
        //  7) BỘ VẼ CỦA PHẦN MỀM (không cần Office): đọc cả tệp bằng ClosedXML rồi tự ghi PDF từng sheet
        // =====================================================================================
        // chiBieuMau = true: đường nhanh, chỉ các sheet đã đối chiếu khớp bản in Excel; false: phương án cuối, mọi sheet còn lại
        private static void XuatBangBoVe(PhienXuat p, bool chiBieuMau)
        {
            var canLam = p.ConLai.Where(m => !chiBieuMau || SheetVeNhanh.Contains(m.Muc.TenSheet)).ToList();
            if (canLam.Count == 0) return;
            using var wb = new XLWorkbook(p.BanSao);   // giữ nguyên cả tệp nên công thức tham chiếu sheet khác vẫn tính được
            DienThongTin(wb, p.TT);
            foreach (var (muc, dich) in canLam)
            {
                p.Ct.ThrowIfCancellationRequested();
                try
                {
                    var ws = wb.Worksheet(muc.TenSheet);
                    using var moHinh = MoHinhTrangIn.Dung(ws);
                    string tam = Path.Combine(p.ThuMucTam, Guid.NewGuid().ToString("N") + ".pdf");
                    new BoTrangIn(muc.TenSheet, moHinh).XuatPdf(tam, huy: p.Ct, tieuDe: TieuDeTep, tacGia: TacGiaTep);
                    bool coHinh = ws.Pictures.Count > 0;
                    HoanTatTep(tam, dich, p, muc, "Bộ vẽ của phần mềm");
                    if (!chiBieuMau)   // chỉ nhắc kiểm tra lại khi phải dùng bộ vẽ làm phương án cuối
                    {
                        p.SoTepBoVe++;
                        if (coHinh) p.SheetCoHinh.Add(muc.TenSheet);
                    }
                }
                catch (OperationCanceledException) { throw; }
                catch (Exception ex)
                {
                    p.GhiLoi(muc.TenSheet, ex.Message);
                    Debug.WriteLine($"[XuatPdf/BoVe] sheet {muc.TenSheet}: {ex.Message}");
                }
            }
        }
        // Sheet Ba nhất chưa đối chiếu với bản in Excel nên vẫn ưu tiên Office
        private static readonly HashSet<string> SheetVeNhanh = new(StringComparer.OrdinalIgnoreCase)
        { "LOAI_1", "LOAI_2", "LOAI_3", "LOAI_4", "KHONG_PL", "BAO CAO TONG HOP", "BAOCAOTONGHOP_NAM", "DE XUAT" };
        /// <summary>Tệp .xlsx có hình vẽ / ảnh / biểu đồ (bộ vẽ không vẽ được). Đọc không được cũng coi là có, để Office xử lý.</summary>
        private static bool CoHinhVe(string tepExcel)
        {
            try
            {
                using var zip = System.IO.Compression.ZipFile.OpenRead(tepExcel);
                return zip.Entries.Any(e => e.FullName.StartsWith("xl/drawings/", StringComparison.OrdinalIgnoreCase)
                    || e.FullName.StartsWith("xl/charts/", StringComparison.OrdinalIgnoreCase)
                    || e.FullName.StartsWith("xl/media/", StringComparison.OrdinalIgnoreCase));
            }
            catch (Exception ex) when (ex is IOException or InvalidDataException) { return true; }
        }
        private static void HoanTatTep(string tam, string dich, PhienXuat p, MucXuatPdf muc, string tenDongCo)
        {
            var fi = new FileInfo(tam);
            if (!fi.Exists || fi.Length == 0)
                throw new LoiDongCoException($"báo thành công nhưng tệp PDF của '{muc.TenSheet}' bị trống hoặc không được tạo.");
            File.Move(tam, dich, true);
            p.DanhDauXong(muc, dich, tenDongCo);
        }
        private static (string DiaDiem, string KemTheo)? OTheoSheet(string tenSheet)
        {
            switch (tenSheet.ToUpperInvariant())
            {
                case "LOAI_1": case "LOAI_2": case "LOAI_3": case "LOAI_4": case "KHONG_PL": return ("E4", "A7");
                case "BAO CAO TONG HOP": case "BC_BANHAT": return ("H4", "A7");
                case "DS_BANHAT": return ("F3", "A6");
                default: return null;
            }
        }
        //TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026
        private static void ApDungDinhDangCom(dynamic sheet, string tenSheet, ThongTinThayThe tt)
        {
            var o = OTheoSheet(tenSheet);
            if (o == null) return;
            object? r1 = null, r2 = null;
            try
            {
                r1 = sheet.Range[o.Value.DiaDiem];
                ((dynamic)r1).Value = tt.DiaDiemThangNam;
                r2 = sheet.Range[o.Value.KemTheo];
                ((dynamic)r2).Value = tt.TextKemTheo;
                try { ((dynamic)r2).Characters[tt.LenDau + 1, tt.LenGiua].Font.Underline = 2; }   // xlUnderlineStyleSingle
                catch { /* định dạng chữ bị giới hạn: bỏ qua, nội dung vẫn đúng */ }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[XuatPdf] Định dạng sheet {tenSheet} thất bại: {ex.Message}");
            }
            finally { Tha(r1); Tha(r2); }
        }
        private static void DatThuocTinh(object wb, string ten, string giaTri)
        {
            object? props = null, prop = null;
            try
            {
                props = wb.GetType().InvokeMember("BuiltinDocumentProperties", BindingFlags.GetProperty, null, wb, null);
                prop = props!.GetType().InvokeMember("Item", BindingFlags.GetProperty, null, props, new object[] { ten });
                prop!.GetType().InvokeMember("Value", BindingFlags.SetProperty, null, prop, new object[] { giaTri });
            }
            catch (Exception ex) { Debug.WriteLine($"[XuatPdf] Không đặt được thuộc tính {ten}: {ex.Message}"); }
            finally { Tha(prop); Tha(props); }
        }
        private static void KiemTraSanSang(dynamic a, int pid, HashSet<int> pidTruoc)
        {
            try
            {
                bool ready = a.Ready;
                if (!ready)
                {
                    TieuDietNeuLaCuaToi(pid, pidTruoc);
                    throw new LoiDongCoException("bị kẹt ở hộp thoại khởi động (kích hoạt bản quyền / chế độ an toàn).");
                }
            }
            catch (RuntimeBinderException) { /* WPS không có thuộc tính Ready: coi như sẵn sàng */ }
            catch (COMException)
            {
                TieuDietNeuLaCuaToi(pid, pidTruoc);
                throw new LoiDongCoException("từ chối kết nối COM vì đang hiện hộp thoại (có thể là kích hoạt bản quyền).");
            }
        }
        private static bool DongCoDaChet(int hr) =>
            hr == unchecked((int)0x800706BA) ||   // RPC server unavailable
            hr == unchecked((int)0x800706BE) ||   // RPC call failed
            hr == unchecked((int)0x80010108) ||   // RPC_E_DISCONNECTED
            hr == unchecked((int)0x800706BF);     // remote procedure call failed and did not execute
        private static void Thu(Action f) { try { f(); } catch { /* thuộc tính không có ở WPS/phiên bản này */ } }
        private static void Tha(object? o)
        {
            try { if (o != null && Marshal.IsComObject(o)) Marshal.FinalReleaseComObject(o); } catch { }
        }
        // ---------- quản lý tiến trình: chỉ đụng tiến trình do chính mình tạo ----------
        private static readonly string[] TenTienTrinhVanPhong = { "EXCEL", "et", "wps", "wpsoffice" };
        private static HashSet<int> LayPidUngDungVanPhong()
        {
            var kq = new HashSet<int>();
            foreach (var ten in TenTienTrinhVanPhong)
            {
                try { foreach (var pr in Process.GetProcessesByName(ten)) { kq.Add(pr.Id); pr.Dispose(); } }
                catch { }
            }
            return kq;
        }
        private static int TimPid(dynamic a, HashSet<int> truoc)
        {
            try
            {
                int hwnd = Convert.ToInt32((object)a.Hwnd);
                if (hwnd != 0 && GetWindowThreadProcessId((IntPtr)hwnd, out uint pid) != 0 && pid > 0) return (int)pid;
            }
            catch { }
            // Dự phòng (WPS không có Hwnd): tiến trình văn phòng MỚI xuất hiện; chỉ nhận khi duy nhất
            try
            {
                var moi = LayPidUngDungVanPhong().Where(x => !truoc.Contains(x)).ToList();
                if (moi.Count == 1) return moi[0];
            }
            catch { }
            return 0;
        }
        private static void TieuDietNeuLaCuaToi(int pid, HashSet<int> truoc)
        {
            if (pid <= 0 || truoc.Contains(pid)) return;
            try { using var pr = Process.GetProcessById(pid); pr.Kill(true); } catch { }
        }
        private static void DamBaoThoat(int pid, HashSet<int> truoc)
        {
            if (pid <= 0 || truoc.Contains(pid)) return;
            try
            {
                using var pr = Process.GetProcessById(pid);
                if (!pr.WaitForExit(3000)) pr.Kill(true);   // Quit() không kết thúc tiến trình → diệt tiến trình ma
            }
            catch { /* đã thoát */ }
        }
        // =====================================================================================
        //  6) ĐỘNG CƠ LIBREOFFICE (chạy nền, hồ sơ riêng → không đụng LibreOffice của người dùng)
        // =====================================================================================
        private static void XuatBangLibreOffice(string soffice, PhienXuat p)
        {
            string hoSo = Path.Combine(p.ThuMucTam, "lo_profile");
            string thuMucRa = Path.Combine(p.ThuMucTam, "lo_out");
            Directory.CreateDirectory(thuMucRa);
            using var wbGoc = new XLWorkbook(p.BanSao);
            DienThongTin(wbGoc, p.TT);
            foreach (var (muc, dich) in p.ConLai)
            {
                p.Ct.ThrowIfCancellationRequested();
                string tempXlsx = Path.Combine(p.ThuMucTam, Guid.NewGuid().ToString("N") + ".xlsx");
                try
                {
                    using (var tempWb = new XLWorkbook())
                    {
                        wbGoc.Worksheet(muc.TenSheet).CopyTo(tempWb, muc.TenSheet);
                        tempWb.Properties.Title = TieuDeTep;
                        tempWb.Properties.Author = TacGiaTep;
                        tempWb.Properties.Comments = GhiChuTep;
                        tempWb.Properties.Company = "Admin: " + Module_TaiKhoan.TenTaiKhoan_RAM;
                        tempWb.SaveAs(tempXlsx);
                    }
                    var psi = new ProcessStartInfo
                    {
                        FileName = soffice,
                        UseShellExecute = false,
                        CreateNoWindow = true,
                        WindowStyle = ProcessWindowStyle.Hidden
                    };
                    // ArgumentList: tự xử lý dấu ngoặc kép / khoảng trắng / dấu '\' cuối đường dẫn (bản cũ dùng chuỗi nối tay dễ hỏng)
                    psi.ArgumentList.Add("-env:UserInstallation=" + new Uri(hoSo + Path.DirectorySeparatorChar).AbsoluteUri.TrimEnd('/'));
                    foreach (var s in new[] { "--headless", "--invisible", "--nologo", "--nodefault", "--norestore", "--nofirststartwizard" })
                        psi.ArgumentList.Add(s);
                    psi.ArgumentList.Add("--convert-to"); psi.ArgumentList.Add("pdf");
                    psi.ArgumentList.Add("--outdir"); psi.ArgumentList.Add(thuMucRa);
                    psi.ArgumentList.Add(tempXlsx);
                    using (var pr = Process.Start(psi) ?? throw new Exception("Không khởi động được LibreOffice."))
                    {
                        var dongHo = Stopwatch.StartNew();
                        while (!pr.WaitForExit(250))
                        {
                            if (p.Ct.IsCancellationRequested || dongHo.ElapsedMilliseconds > ThoiGianToiDaMoiSheetLibre)
                            {
                                try { if (!pr.HasExited) pr.Kill(true); } catch { }
                                p.Ct.ThrowIfCancellationRequested();
                                throw new TimeoutException($"LibreOffice bị treo quá {ThoiGianToiDaMoiSheetLibre / 1000} giây ở sheet '{muc.TenSheet}', đã dừng.");
                            }
                        }
                        if (pr.ExitCode != 0) throw new Exception($"LibreOffice từ chối kết xuất (mã lỗi {pr.ExitCode}).");
                    }
                    //TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026
                    string ra = Path.Combine(thuMucRa, Path.GetFileNameWithoutExtension(tempXlsx) + ".pdf");
                    HoanTatTep(ra, dich, p, muc, "LibreOffice");
                }
                catch (OperationCanceledException) { throw; }
                catch (Exception ex)
                {
                    p.GhiLoi(muc.TenSheet, ex.Message);
                    Debug.WriteLine($"[XuatPdf/LibreOffice] sheet {muc.TenSheet}: {ex.Message}");
                }
                finally
                {
                    try { if (File.Exists(tempXlsx)) File.Delete(tempXlsx); } catch { }
                }
            }
        }
    }
}
