using System.Data;
using System.Globalization;
using System.Reflection;
using System.Text;
using Krypton.Toolkit;
using Microsoft.Data.Sqlite;

namespace PhanMemThiDua2026
{
    // HÀM TIỆN ÍCH DÙNG CHUNG giữa nhiều form (trước đây mỗi form chép một bản giống hệt nhau).
    // Không giữ trạng thái: mọi control / bộ đếm giờ của form được truyền vào qua tham số.
    internal static class Module_HamDungChung
    {
        private static readonly PropertyInfo? _pDoubleBuffered =
            typeof(Control).GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic);

        // Giảm chớp khi layout/resize: DoubleBuffered cho container (không đụng RichTextBox/Krypton/ComboBox)
        public static void BatDoubleBufferDeQuy(Control goc)
        {
            foreach (Control c in goc.Controls)
            {
                if (c is TableLayoutPanel || c is GroupBox || c is Panel || c is SplitContainer || c is TabPage)
                    _pDoubleBuffered?.SetValue(c, true);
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

        // Gán gợi ý cho 1 control; control hoặc ToolTip đã giải phóng thì bỏ qua êm
        public static void GanToolTipAnToan(ToolTip? toolTip, Control control, string noiDung)
        {
            // 1. Control không tồn tại
            if (control == null)
                return;
            // 2. Control đã được giải phóng hoặc đang giải phóng
            if (control.IsDisposed || control.Disposing)
                return;
            // 3. Nội dung Tooltip không hợp lệ
            if (string.IsNullOrWhiteSpace(noiDung))
                return;
            // 4. ToolTip chưa được khởi tạo
            if (toolTip == null)
                return;
            try
            {
                // 5. Gán Tooltip
                toolTip.SetToolTip(control, noiDung);
            }
            catch (ObjectDisposedException)
            {
                // Control đã bị giải phóng đúng thời điểm thao tác.
            }
            catch (InvalidOperationException)
            {
                // Control đang ở trạng thái không phù hợp.
            }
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

        // Nút Thoát của các trang Ba Nhất: ẩn Form55 (giữ trong RAM) và trở về trang phân loại thi đua
        public static void QuayVeTrangPhanLoai()
        {
            // 1. Tìm Form cha (Form2_FormCha)
            var formCha = Application.OpenForms.OfType<Form2_FormCha>().FirstOrDefault();
            if (formCha == null || formCha.IsDisposed) return;
            // 2. Tìm PanelContainer trên Form cha
            if (formCha.Controls.Find("PanelContainer", true).FirstOrDefault() is not Panel panel || panel.IsDisposed) return;
            // 3. Ẩn Form55 đi thay vì Close/Dispose để GIỮ LẠI TRONG RAM
            var form55 = panel.Controls.OfType<Form55_QuanLyHeThongThiDuaBaNhat>().FirstOrDefault();
            if (form55 != null && !form55.IsDisposed)
                form55.Hide();
            // 4. Tìm Form6_XuLyData và hiển thị lại lên trước
            var form6 = panel.Controls.OfType<Form6_XuLyData>().FirstOrDefault();
            if (form6 != null && !form6.IsDisposed)
            {
                form6.Dock = DockStyle.Fill;
                form6.Show();
                form6.BringToFront();
            }
            // 5. Cập nhật lại tiêu đề hệ thống
            formCha.CapNhatTieuDe("Trang phân loại thi đua");
            if (formCha.Label1 != null)
                formCha.Label1.Text = "Trang phân loại thi đua";
        }

        // Vẽ biểu tượng đồng hồ vào khoảng trống đầu ô cột "ThoiGian" (lưới Đơn vị / Chức vụ)
        public static void VeBieuTuongDongHo(object? sender, DataGridViewCellPaintingEventArgs e, Image? bieuTuong)
        {
            var dgv = sender as DataGridView;
            if (dgv == null) return;
            // Chỉ bắt sự kiện vẽ đối với các hàng dữ liệu thuộc cột "ThoiGian"
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && dgv.Columns[e.ColumnIndex].Name == "ThoiGian")
            {
                // Để Krypton TỰ ĐỘNG VẼ toàn bộ nền, viền và chữ như bình thường.
                // Do ở LoadDanhSachDonVi ta đã thêm "      " (khoảng trắng) vào đầu chuỗi Thời Gian,
                // nên Krypton sẽ tự đẩy chữ sang phải, để lại 1 khoảng trống phía bên trái.
                // Nếu Icon chưa được nạp hoặc không có dữ liệu thì thoát luôn
                if (bieuTuong == null || e.Value == null || string.IsNullOrWhiteSpace(e.Value.ToString()))
                    return;
                // TÍNH TOÁN TỌA ĐỘ VÀ ĐÓNG DẤU ICON VÀO KHOẢNG TRỐNG
                int iconSize = 16;
                int paddingLeft = 4; // Căn chỉnh lề trái cho mượt mắt
                int yIcon = e.CellBounds.Y + (e.CellBounds.Height - iconSize) / 2;
                int xIcon = e.CellBounds.X + paddingLeft;
                // In đè cái ảnh lên ô
                e.Graphics!.DrawImage(bieuTuong, new Rectangle(xIcon, yIcon, iconSize, iconSize));
                // ⚠️ QUAN TRỌNG TỐI CAO: TUYỆT ĐỐI KHÔNG DÙNG e.Handled = true; TẠI ĐÂY
                // Nếu để e.Handled = true, Krypton sẽ tịt luôn, không vẽ viền 3D/Bo góc nữa gây ra lỗi gạch đứt nét.
                // Để trống, Grid sẽ vẽ giao diện của nó TRƯỚC, rồi ta in Icon TRÙNG LÊN TRÊN. Hai bên hòa thuận!
            }
        }
    }
}
