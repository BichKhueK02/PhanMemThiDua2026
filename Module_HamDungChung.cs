// TÓM TẮT MODULE Module_HamDungChung (tự sinh bằng công cụ quét Roslyn E:\25. TomTatModule, không sửa tay, chạy lại công cụ để cập nhật)
// Khai báo: Module_HamDungChung (static class)
// Được dùng ở 21 tệp: 20 form, 1 module.
//    Các form gọi: Form1_6_HeThong_TrangChu, Form1_9_HeThong_NhatKy, Form2_2_PhanLoai_DanhSach, Form2_7_PhanLoai_KiemTraTyLe,
//       Form2_9_PhanLoai_TrungTen, Form3_2_ThiDua_CaNhan, Form3_3_ThiDua_TapThe, Form3_4_ThiDua_CaNhanNamCu, Form3_6_ThiDua_XemTapTheNamCu,
//       Form4_1_KhenThuong_Vo, Form4_3_KhenThuong_TapThe, Form4_5_KhenThuong_TapTheNamCu, Form5_1_BaNhat_Vo, Form5_2_BaNhat_QuanLy,
//       Form5_3_BaNhat_SoVang, Form5_4_BaNhat_TomTatThanhTich, Form6_1_CaiDat_TrangChinh, Form6_2_CaiDat_DanhSachDonVi, Form6_8_CaiDat_TyLeQuyDinhE29,
//       Form6_9_CaiDat_TyLeBanChiHuy
//    Các module gọi: Module_GiaoDien_6_12_CaiDat_BoQuaCanhBaoTyLe
//
// 1. Hàm BatDoubleBufferDeQuy được gọi ở 8 tệp:
//    - Form1_6_HeThong_TrangChu, trong hàm: khởi tạo
//    - Form1_9_HeThong_NhatKy, trong hàm: khởi tạo
//    - Form2_2_PhanLoai_DanhSach, trong hàm: khởi tạo
//    - Form3_2_ThiDua_CaNhan, trong hàm: khởi tạo
//    - Form4_1_KhenThuong_Vo, trong hàm: TaoForm, khởi tạo
//    - Form5_1_BaNhat_Vo, trong hàm: khởi tạo
//    - Form5_2_BaNhat_QuanLy, trong hàm: khởi tạo
//    - Form6_1_CaiDat_TrangChinh, trong hàm: khởi tạo
//
// 2. Hàm BoDauChuThuong được gọi ở 2 tệp:
//    - Form2_9_PhanLoai_TrungTen, trong hàm: BoDau
//    - Module_GiaoDien_6_12_CaiDat_BoQuaCanhBaoTyLe, trong hàm: ChuanHoaTimKiem
//
// 3. Hàm CauHinhThanhPhienBan được gọi ở 2 tệp:
//    - Form6_8_CaiDat_TyLeQuyDinhE29, trong hàm: SetupStatusStrip
//    - Form6_9_CaiDat_TyLeBanChiHuy, trong hàm: SetupStatusStrip
//
// 4. Hàm DanhLaiSoThuTuKhenThuongTapThe được gọi ở 2 tệp:
//    - Form4_3_KhenThuong_TapThe, trong hàm: DanhLaiSoThuTu
//    - Form4_5_KhenThuong_TapTheNamCu, trong hàm: DanhLaiSoThuTu
//
// 5. Hàm DatHienThiAnToan được gọi ở 2 tệp:
//    - Form4_3_KhenThuong_TapThe, trong hàm: CapNhatTrangThaiNutThaoTac, KiemTraHienThiNutCoChu
//    - Form4_5_KhenThuong_TapTheNamCu, trong hàm: CapNhatTrangThaiNutThaoTac, KiemTraHienThiNutCoChu
//
// 6. Hàm DatRongDanhSach được gọi ở 2 tệp:
//    - Form2_2_PhanLoai_DanhSach, trong hàm: CapNhatComboGhiChuTheoBoLocKep
//    - Form3_4_ThiDua_CaNhanNamCu, trong hàm: ApplyFilter
//
// 7. Hàm DinhDangOTienThuong được gọi ở 2 tệp:
//    - Form4_3_KhenThuong_TapThe, trong hàm: kryptonTextBox_TienThuong_TextChanged
//    - Form4_5_KhenThuong_TapTheNamCu, trong hàm: kryptonTextBox_TienThuong_TextChanged
//
// 8. Hàm DoiFont được gọi ở 5 tệp:
//    - Form1_6_HeThong_TrangChu, trong hàm: DieuChinhCoChuLabel11
//    - Form2_7_PhanLoai_KiemTraTyLe, trong hàm: Form2_7_PhanLoai_KiemTraTyLe_Load
//    - Form4_3_KhenThuong_TapThe, trong hàm: ApDungCoChuDaLuu, kryptonButton2_GiamCoChuRichText_Click, kryptonButton2_TangCoChuRichText_Click
//    - Form4_5_KhenThuong_TapTheNamCu, trong hàm: ApDungCoChuDaLuu, kryptonButton2_GiamCoChuRichText_Click, kryptonButton2_TangCoChuRichText_Click
//    - Form5_4_BaNhat_TomTatThanhTich, trong hàm: ApDungCoChuDaLuu, ThayDoiCoChuRichText
//
// 9. Hàm GanSuKienTieuDiem được gọi ở 2 tệp:
//    - Form6_8_CaiDat_TyLeQuyDinhE29, trong hàm: GanDeQuyTextBox
//    - Form6_9_CaiDat_TyLeBanChiHuy, trong hàm: GanDeQuyTextBox
//
// 10. Hàm HienThongBaoCoGio được gọi ở 2 tệp:
//    - Form6_8_CaiDat_TyLeQuyDinhE29, trong hàm: HienThiThongBao
//    - Form6_9_CaiDat_TyLeBanChiHuy, trong hàm: HienThiThongBao
//
// 11. Hàm QuayVeTrangPhanLoai được gọi ở 2 tệp:
//    - Form5_2_BaNhat_QuanLy, trong hàm: kryptonButton1_Thoat_Click
//    - Form5_3_BaNhat_SoVang, trong hàm: kryptonButton1_Thoat_Click
//
// 12. Hàm TaoBangKhenThuongTapThe được gọi ở 2 tệp:
//    - Form4_3_KhenThuong_TapThe, trong hàm: CreateDataTableSchema
//    - Form4_5_KhenThuong_TapTheNamCu, trong hàm: CreateDataTableSchema
//
// 13. Hàm TenCotTheoThang được gọi ở 2 tệp:
//    - Form3_3_ThiDua_TapThe, trong hàm: LayTenCotTheoThang
//    - Form3_6_ThiDua_XemTapTheNamCu, trong hàm: LayTenCotTheoThang
//
// 14. Hàm VeBieuTuongDongHo được gọi ở 1 tệp:
//    - Form6_2_CaiDat_DanhSachDonVi, trong hàm: kryptonDataGridView1_DanhSach_DonVi_CellPainting
// HẾT TÓM TẮT MODULE Module_HamDungChung
using System.Data;
using System.Globalization;
using System.Text;
using Krypton.Toolkit;
using Microsoft.Data.Sqlite;

namespace PhanMemThiDua2026
{
    // HÀM TIỆN ÍCH DÙNG CHUNG giữa nhiều form (trước đây mỗi form chép một bản giống hệt nhau).
    // Không giữ trạng thái: mọi control / bộ đếm giờ của form được truyền vào qua tham số.
    internal static class Module_HamDungChung
    {
        /// <summary>
        /// Gán Font mới cho ô rồi giải phóng Font cũ (đổi cỡ chữ nhiều lần không rò handle GDI).
        /// Chỉ giải phóng khi Font cũ là Font RIÊNG của ô (Designer/nơi gọi tạo): không đụng Font kế thừa từ ô cha/form
        /// (ô chưa gán Font riêng thì c.Font chính là Font của cha) và Font mặc định của hệ thống.
        /// </summary>
        public static void DoiFont(Control c, Font moi)
        {
            Font cu = c.Font;
            bool laFontRieng = !ReferenceEquals(cu, moi)
                && !ReferenceEquals(cu, c.Parent?.Font)
                && !ReferenceEquals(cu, c.FindForm()?.Font)
                && !ReferenceEquals(cu, Control.DefaultFont);
            c.Font = moi;
            if (laFontRieng) cu.Dispose();
        }

        // Giảm chớp khi layout/resize: DoubleBuffered cho container (không đụng RichTextBox/Krypton/ComboBox)
        public static void BatDoubleBufferDeQuy(Control goc)
        {
            foreach (Control c in goc.Controls)
            {
                if (c is TableLayoutPanel || c is GroupBox || c is Panel || c is SplitContainer || c is TabPage)
                    Module_HeThong.BatDoubleBuffer(c);
                BatDoubleBufferDeQuy(c);
            }
        }

        /// <summary>Bỏ dấu tiếng Việt + hạ chữ thường để so khớp khi tìm kiếm.</summary>
        public static string BoDauChuThuong(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            string d = s.Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder(d.Length);
            foreach (char c in d)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark) continue;
                sb.Append(c == 'đ' || c == 'Đ' ? 'd' : char.ToLowerInvariant(c));
            }
            return sb.ToString();
        }

        // Chữ hiển thị trong ô chọn tháng -> tên cột bảng thi đua tập thể
        public static string TenCotTheoThang(object? mucChon)
        {
            if (mucChon == null)
                return string.Empty;
            string thangChon = mucChon.ToString()!;
            return thangChon switch
            {
                "Tháng 12 (Năm cũ)" => "Thang_12_Nam_Cu",
                "Tháng 1" => "Thang_1",
                "Tháng 2" => "Thang_2",
                "Tháng 3" => "Thang_3",
                "Tháng 4" => "Thang_4",
                "Tháng 5" => "Thang_5",
                "6 Tháng đầu năm" => "Sau_Thang_Dau_Nam",
                "Tháng 6" => "Thang_6",
                "Tháng 7" => "Thang_7",
                "Tháng 8" => "Thang_8",
                "Tháng 9" => "Thang_9",
                "Tháng 10" => "Thang_10",
                "Tháng 11" => "Thang_11",
                "Tổng kết năm" => "TongKet_Nam",
                _ => string.Empty
            };
        }

        /// <summary>Mở rộng danh sách thả xuống theo ghi chú dài nhất (tối đa 600 px) để đọc được trọn câu.</summary>
        public static void DatRongDanhSach(ComboBox cb)
        {
            int rong = cb.Width;
            foreach (var it in cb.Items)
                rong = Math.Max(rong, TextRenderer.MeasureText(cb.GetItemText(it), cb.Font).Width + SystemInformation.VerticalScrollBarWidth + 8);
            cb.DropDownWidth = Math.Min(rong, (int)Math.Round(600 * cb.DeviceDpi / 96.0));
        }


        // Ẩn / hiện một nhóm control, bỏ qua control không còn dùng được
        public static void DatHienThiAnToan(bool hien, params Control?[] cacControl)
        {
            foreach (var c in cacControl)
            {
                if (c != null && !c.IsDisposed && !c.Disposing)
                    c.Visible = hien;
            }
        }

        // Chấm phân cách hàng nghìn cho ô tiền thưởng khi đang gõ. xuLy = chính sự kiện TextChanged đang gọi,
        // được tạm gỡ trong lúc ghi lại chữ để không tự gọi lặp.
        public static void DinhDangOTienThuong(KryptonTextBox oTienThuong, EventHandler xuLy)
        {
            if (string.IsNullOrWhiteSpace(oTienThuong.Text)) return;
            oTienThuong.TextChanged -= xuLy;
            try
            {
                int cursorPosition = oTienThuong.Text.Length - oTienThuong.SelectionStart;
                string rawText = oTienThuong.Text.Replace(".", "").Replace(",", "").Trim();
                if (long.TryParse(rawText, out long tienThuong))
                {
                    if (tienThuong < 0) tienThuong = 0;
                    oTienThuong.Text = string.Format("{0:#,##0}", tienThuong).Replace(",", ".");
                    oTienThuong.SelectionStart = Math.Max(0, oTienThuong.Text.Length - cursorPosition);
                }
                else
                {
                    // TỐI ƯU LỌC KÝ TỰ SỐ (KHÔNG DÙNG REGEX)
                    string cleanStr = new string(rawText.Where(char.IsDigit).ToArray());
                    if (long.TryParse(cleanStr, out long cleanedTien))
                    {
                        oTienThuong.Text = string.Format("{0:#,##0}", cleanedTien).Replace(",", ".");
                        oTienThuong.SelectionStart = Math.Max(0, oTienThuong.Text.Length - cursorPosition);
                    }
                    else
                    {
                        oTienThuong.Text = "0";
                        oTienThuong.SelectionStart = oTienThuong.Text.Length;
                    }
                }
            }
            finally
            {
                oTienThuong.TextChanged += xuLy;
            }
        }

        // Cấu trúc bảng hiển thị khen thưởng tập thể (dùng cho năm hiện tại và năm cũ)
        public static DataTable TaoBangKhenThuongTapThe()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("ID", typeof(int));
            dt.Columns.Add("STT", typeof(int));
            dt.Columns.Add("TenTapThe", typeof(string));
            dt.Columns.Add("HinhThuc_KhenThuong", typeof(string));
            dt.Columns.Add("DonVi_CapKhenThuong", typeof(string));
            dt.Columns.Add("SoQuyetDinh", typeof(string));
            dt.Columns.Add("NgayQuyetDinh", typeof(string));
            dt.Columns.Add("NguoiKy", typeof(string));
            dt.Columns.Add("NoiDung_KhenThuong", typeof(string));
            dt.Columns.Add("TienThuong", typeof(long));
            dt.Columns.Add("NgayCapPhat", typeof(string));
            dt.Columns.Add("CanBoCapPhat", typeof(string));
            dt.Columns.Add("NguoiDaiDienNhan", typeof(string));
            dt.Columns.Add("GhiChu", typeof(string));
            return dt;
        }

        // Đánh lại cột STT liên tục 1..n của bảng khen thưởng tập thể (chỉ ghi dòng bị lệch)
        public static async Task DanhLaiSoThuTuKhenThuongTapThe(string connectionString)
        {
            using (var conn = new SqliteConnection(connectionString))
            {
                await conn.OpenAsync();
                // Cú pháp UPDATE - FROM của SQLite xử lý cực nhanh vì nó join bảng ảo chỉ 1 lần.
                string updateQuery = $@"
        WITH RankedData AS (
            SELECT ID, ROW_NUMBER() OVER (ORDER BY STT ASC, ID ASC) AS NewSTT
            FROM {Module_CheDoDoiTuong.BangKhenThuongTapThe}
        )
        UPDATE {Module_CheDoDoiTuong.BangKhenThuongTapThe}
        SET STT = RankedData.NewSTT
        FROM RankedData
        WHERE {Module_CheDoDoiTuong.BangKhenThuongTapThe}.ID = RankedData.ID 
          AND {Module_CheDoDoiTuong.BangKhenThuongTapThe}.STT != RankedData.NewSTT;";
                using (var cmd = new SqliteCommand(updateQuery, conn))
                {
                    await cmd.ExecuteNonQueryAsync();
                }
            }
        }

        // Thanh trạng thái: phiên bản bên trái, ngày cập nhật bên phải
        public static void CauHinhThanhPhienBan(StatusStrip thanh, ToolStripStatusLabel nhanTrai, ToolStripStatusLabel nhanPhai)
        {
            try
            {
                thanh.SizingGrip = false;
                thanh.AutoSize = false;
                nhanTrai.Text = $"Phiên bản: {Module_PhienBan.SoftwareVersion}";
                nhanTrai.Alignment = ToolStripItemAlignment.Left;
                nhanPhai.Text = Module_PhienBan.NgayThangNamCapNhat;
                nhanPhai.Alignment = ToolStripItemAlignment.Right;
                var springLabel = new ToolStripStatusLabel { Spring = true };
                thanh.SuspendLayout();
                thanh.Items.Clear();
                thanh.Items.Add(nhanTrai);
                thanh.Items.Add(springLabel);
                thanh.Items.Add(nhanPhai);
                thanh.ResumeLayout();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Lỗi SetupStatusStrip: " + ex.Message);
            }
        }

        // Hiện thông báo kèm giờ trên nhãn rồi chạy lại đồng hồ tự ẩn
        public static void HienThongBaoCoGio(Label? nhan, System.Windows.Forms.Timer dongHoAn, string noiDung, Color mauChu)
        {
            if (nhan == null) return;
            nhan.AutoSize = true;
            string thoiGian = DateTime.Now.ToString("HH:mm:ss");
            nhan.Text = $"[{thoiGian}] {noiDung}";
            nhan.ForeColor = mauChu;
            nhan.Visible = true;
            nhan.BringToFront();
            nhan.Refresh();
            dongHoAn.Stop();
            dongHoAn.Start();
        }

        // Gắn sự kiện vào / rời tiêu điểm cho mọi KryptonTextBox bên trong control cha
        public static void GanSuKienTieuDiem(Control parent, EventHandler khiVao, EventHandler khiRoi)
        {
            foreach (Control ctrl in parent.Controls)
            {
                if (ctrl is KryptonTextBox tb)
                {
                    tb.Enter += khiVao;
                    tb.Leave += khiRoi;
                }
                if (ctrl.HasChildren)
                    GanSuKienTieuDiem(ctrl, khiVao, khiRoi);
            }
        }

        // Nút Thoát của các trang Ba Nhất: ẩn Form5_1_BaNhat_Vo (giữ trong RAM) và trở về trang phân loại thi đua
        public static void QuayVeTrangPhanLoai()
        {
            // 1. Tìm Form cha (Form1_5_HeThong_KhungChinh)
            var formCha = Application.OpenForms.OfType<Form1_5_HeThong_KhungChinh>().FirstOrDefault();
            if (formCha == null || formCha.IsDisposed) return;
            // 2. Tìm PanelContainer trên Form cha
            if (formCha.Controls.Find("PanelContainer", true).FirstOrDefault() is not Panel panel || panel.IsDisposed) return;
            // 3-4. Form5_1_BaNhat_Vo (tab Ba nhất) nằm trong vỏ Form2_1_PhanLoai_Vo: chuyển về tab 1 (Form2_2_PhanLoai_DanhSach) - Form5_1_BaNhat_Vo chỉ bị ẩn, GIỮ LẠI TRONG RAM
            var form56 = panel.Controls.OfType<Form2_1_PhanLoai_Vo>().FirstOrDefault(f => !f.IsDisposed);
            if (form56 != null)
            {
                form56.Dock = DockStyle.Fill;
                form56.Show();
                form56.BringToFront();
                form56.MoTabXetThiDua();
            }
            // 5. Cập nhật lại tiêu đề hệ thống
            formCha.CapNhatTieuDe("Trang phân loại thi đua");
            if (formCha.Label1 != null)
                formCha.Label1.Text = "Trang phân loại thi đua";
        }

        // Vẽ biểu tượng đồng hồ vào khoảng trống đầu ô cột "ThoiGian" (lưới Đơn vị / Chức vụ)
        public static void VeBieuTuongDongHo(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            if (sender is not DataGridView dgv || e.RowIndex < 0 || e.ColumnIndex < 0 || e.Graphics == null) return;
            if (dgv.Columns[e.ColumnIndex].Name != "ThoiGian" || e.Value == null || string.IsNullOrWhiteSpace(e.Value.ToString())) return;
            // Tự vẽ bằng nét vector (khử răng cưa, theo DPI) thay cho ảnh .ico nhúng: nét mượt ở mọi tỷ lệ, không giữ Bitmap nào trong RAM.
            // KHÔNG đặt e.Handled = true: để Krypton vẽ nền/viền/chữ trước, ta chỉ vẽ chồng biểu tượng lên lề trái (Padding 22px của cột).
            float k = dgv.DeviceDpi / 96f;
            float d = 14f * k;                                                   // đường kính mặt đồng hồ
            float x = e.CellBounds.X + 5f * k, y = e.CellBounds.Y + (e.CellBounds.Height - d) / 2f;
            float cx = x + d / 2f, cy = y + d / 2f, r = d / 2f;
            var g = e.Graphics;
            var cu = g.SmoothingMode;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using (var net = new Pen(Color.FromArgb(109, 40, 217), Math.Max(1.4f, 1.5f * k)) { StartCap = System.Drawing.Drawing2D.LineCap.Round, EndCap = System.Drawing.Drawing2D.LineCap.Round })
            {
                g.DrawEllipse(net, x + net.Width / 2f, y + net.Width / 2f, d - net.Width, d - net.Width);
                g.DrawLine(net, cx, cy, cx, cy - r * 0.55f);                     // kim phút
                g.DrawLine(net, cx, cy, cx + r * 0.42f, cy + r * 0.2f);         // kim giờ
            }
            g.SmoothingMode = cu;
        }
    }
}
