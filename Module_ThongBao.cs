// TÓM TẮT MODULE Module_ThongBao (tự sinh bằng công cụ quét Roslyn E:\25. TomTatModule, không sửa tay, chạy lại công cụ để cập nhật)
// Khai báo: DongThongBao (class), Module_ThongBao (static class), Module_ThongBaoHienDai (partial static class)
// Được dùng ở 15 tệp: 10 form, 5 module.
//    Các form gọi: Form1_1_HeThong_DangNhap, Form1_6_HeThong_TrangChu, Form2_5_PhanLoai_LamMoiKetQua, Form3_2_ThiDua_CaNhan,
//       Form3_4_ThiDua_CaNhanNamCu, Form5_3_BaNhat_SoVang, Form6_1_CaiDat_TrangChinh, Form6_6_CaiDat_TinhThanhPho, Form7_4_CongCu_XuatTepPdf,
//       Form7_7_CongCu_XemTruocKhiIn
//    Các module gọi: Module_BaNhat, Module_DataLoader, Module_XuatBienBan, Module_XuatPhanLoai, Module_XuatTongHop
//
// 1. Hàm CapNhatThongTin được gọi ở 1 tệp:
//    - Form1_6_HeThong_TrangChu, trong hàm: kryptonButton_LuuThongTin_Click, kryptonButton_Refresh_Click
//
// 2. Hàm DangXuLy được gọi ở 4 tệp:
//    - Form1_6_HeThong_TrangChu, trong hàm: kryptonButton_ChonDuongDanLuu_Click, kryptonButton_XemTep_Click, kryptonButton_XuatPhieu_Click,
//         kryptonButton_XuatTatCa_Click, kryptonButton_XuatTrinhKy_Click
//    - Module_BaNhat, trong hàm: XuatDanhSachBaNhatToExcelAsync
//    - Module_XuatPhanLoai, trong hàm: BaoLoiTrinhKyTanBinh, HienKetQuaTrinhKyCBCS, HienKetQuaTrinhKyTanBinh
//    - Module_XuatTongHop, trong hàm: GhiBaoCaoTongHop
//
// 3. Hàm GanListBox được gọi ở 1 tệp:
//    - Form1_6_HeThong_TrangChu, trong hàm: Form1_6_HeThong_TrangChu_Shown
//
// 4. Hàm Info được gọi ở 2 tệp:
//    - Form1_6_HeThong_TrangChu, trong hàm: Form1_6_HeThong_TrangChu_Shown
//    - Form3_2_ThiDua_CaNhan, trong hàm: xemThongKeThiDuaTapThe_Click
//
// 5. Hàm Loi được gọi ở 6 tệp:
//    - Form1_1_HeThong_DangNhap, trong hàm: LinkLabel1_DangKyTaiKhoanMoi_LinkClicked, PictureBox1_Click
//    - Form1_6_HeThong_TrangChu, trong hàm: LoadThongTinCheDoXetThiDuaNamAsync, LuuLuaChonMoThuMuc, kryptonButton_LuuThongTin_Click,
//         kryptonButton_MoThuMuc_Click, kryptonButton_Refresh_Click, kryptonButton_XemTep_Click, và 4 hàm khác
//    - Form3_2_ThiDua_CaNhan, trong hàm: kryptonButton_CapNhat_Click
//    - Module_DataLoader, trong hàm: NapDanhSachKhongKhoa
//    - Module_XuatPhanLoai, trong hàm: BaoLoiTrinhKyCBCS, XuatTatCaVaTongHop
//    - Module_XuatTongHop, trong hàm: DocThongTinKy, DocThongTinNgay
//
// 6. Hàm ResetCacheSoDong được gọi ở 1 tệp:
//    - Form6_1_CaiDat_TrangChinh, trong hàm: ApDungCauHinhDaLuu
//
// 7. Hàm ThanhCong được gọi ở 10 tệp:
//    - Form1_6_HeThong_TrangChu, trong hàm: kryptonButton_ChonDuongDanLuu_Click, kryptonButton_KiemTraTLvaQS_Click, kryptonButton_LuuThongTin_Click,
//         kryptonButton_MayTinh_Click, kryptonButton_MoThuMuc_Click, kryptonButton_Refresh_Click, và 2 hàm khác
//    - Form2_5_PhanLoai_LamMoiKetQua, trong hàm: btn_ResetPhanLoai_Click
//    - Form3_2_ThiDua_CaNhan, trong hàm: NhapTuTepExcelAsync, kryptonButton_CapNhat_Click, kryptonButton_XuatData_Click
//    - Form3_4_ThiDua_CaNhanNamCu, trong hàm: kryptonButton_CapNhat_Click
//    - Form5_3_BaNhat_SoVang, trong hàm: NhapTuTepExcelAsync
//    - Form6_6_CaiDat_TinhThanhPho, trong hàm: kryptonButton1_NhapData_Click, kryptonButton1_XuatData_Click
//    - Form7_4_CongCu_XuatTepPdf, trong hàm: XuLyKetQua
//    - Form7_7_CongCu_XemTruocKhiIn, trong hàm: In, XuatPdf
//    - Module_XuatBienBan, trong hàm: HoanTat
//    - Module_XuatPhanLoai, trong hàm: HienKetQuaTatCa, HienKetQuaTrinhKyCBCS, HienKetQuaTrinhKyTanBinh
// HẾT TÓM TẮT MODULE Module_ThongBao
// Tệp gộp (2026-11-30) từ 2 module: Module_ThongBao, Module_ThongBaoHienDai. Mỗi phần sau phần đầu bắt đầu bằng dòng "═══ Phần gộp từ ...".
using Microsoft.Data.Sqlite;
using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Text.RegularExpressions;
namespace PhanMemThiDua2026
{
    internal sealed class DongThongBao
    {
        //TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026
        public string Text { get; }
        public Color Mau { get; }
        // Cờ xác định dòng này là tiêu đề cố định (Ghim), không bị tự động xóa
        public bool LaGhim { get; }
        public DongThongBao(string text, Color mau, bool laGhim = false)
        {
            Text = text;
            Mau = mau;
            LaGhim = laGhim;
        }
        public override string ToString() => Text;
    }
    internal static class Module_ThongBao
    {
        private static ListBox? _listBox;
        private static System.Windows.Forms.Timer? _timer;
        // Biến lưu trữ số lượng tối đa đọc từ CSDL
        private static int _soDongCache = -1;
        // Hàm ĐỌC TỪ CSDL ĐÚNG YÊU CẦU
        private static int LaySoDongToiDa()
        {
            if (_soDongCache > 0) return _soDongCache;
            int val = 25; // Mặc định trong trường hợp xấu nhất
            try
            {
                string csdl2Path = Module_DanduongGPS.DuongDanCSDL2;
                if (!string.IsNullOrWhiteSpace(csdl2Path) && System.IO.File.Exists(csdl2Path))
                {
                    using (var conn = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(csdl2Path, chiDoc: true)))
                    {
                        conn.Open();
                        using (var cmd = conn.CreateCommand())
                        {
                            cmd.CommandText = "SELECT SoLanChoPhepHienThi FROM ThongTin WHERE ID = 1";
                            var result = cmd.ExecuteScalar();
                            if (result != null && result != DBNull.Value)
                            {
                                // Gọi hàm giải mã
                                string giaiMa = Module_BaoMatAES.GiaiMa(result.ToString()).Trim();
                                if (!string.IsNullOrEmpty(giaiMa))
                                {
                                    // Ép sang số nguyên
                                    if (int.TryParse(giaiMa, out int soTuCSDL))
                                    {
                                        val = soTuCSDL;
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch
            {
                // Nếu lỗi, vẫn dùng giá trị mặc định là 25
            }
            // Chốt số (từ 3 đến 30)
            val = Math.Max(3, Math.Min(30, val));
            _soDongCache = val;
            return _soDongCache;
        }
        // Gọi ở Form Cài đặt khi có thay đổi
        // Mở file chứa Module_ThongBao và tìm đến khu vực có ResetCacheSoDong()
        public static void ResetCacheSoDong()
        {
            // Đặt lại biến cache để ép hàm LaySoDongToiDa() đọc lại từ SQLite
            _soDongCache = -1;
            // Gọi lại hàm để đọc ngay lập tức giá trị mới
            int gioiHanMoi = LaySoDongToiDa();
            // TIẾN HÀNH XÓA BỚT DÒNG NẾU ĐANG VƯỢT GIỚI HẠN
            ThucThiUI(() =>
            {
                if (_listBox == null || _listBox.IsDisposed) return;
                // Đếm số dòng không ghim hiện tại
                int soLuongHienTai = _listBox.Items.Cast<DongThongBao>().Count(x => !x.LaGhim);
                // Nếu số lượng hiện tại đang lớn hơn giới hạn mới thiết lập
                if (soLuongHienTai > gioiHanMoi)
                {
                    _listBox.BeginUpdate();
                    // Xóa sạch các dòng cũ (Logic phân trang của bạn)
                    for (int i = _listBox.Items.Count - 1; i >= 0; i--)
                    {
                        if (_listBox.Items[i] is DongThongBao dtb && !dtb.LaGhim)
                        {
                            _listBox.Items.RemoveAt(i);
                        }
                    }
                    _listBox.EndUpdate();
                    // In ra một thông báo xác nhận
                    ThemDong($"Đã áp dụng giới hạn mới: {gioiHanMoi} dòng.", Color.MediumPurple);
                }
            });
        }
        private const int THOI_GIAN_TU_XOA = 30000; // 30 giây
        public static void GanListBox(ListBox listBox)
        {
            if (listBox == null || listBox.IsDisposed) return;
            _listBox = listBox;
            _listBox.DrawMode = DrawMode.OwnerDrawFixed;
            _listBox.DrawItem -= VeDong;
            _listBox.DrawItem += VeDong;
            // Kiểu giao diện "Hiện đại": cách vẽ mới (Module_ThongBaoHienDai) + chiều cao dòng theo DPI
            try { _hienDai = !Module_KieuGiaoDien.LaCoDien(Module_KieuGiaoDien.DangApDung ?? Module_KieuGiaoDien.DocChiDoc()); }
            catch { _hienDai = false; }
            _listBox.ItemHeight = ChieuCaoDong();
            // Xóa sạch ở lần load Form đầu tiên
            _listBox.Items.Clear();
            // Kích hoạt việc đọc CSDL ngay từ đầu
            LaySoDongToiDa();
            KhoiTaoTimer();
            ThucThiUI(async () => await HienThongTinMacDinhAsync());
        }
        public static void CapNhatThongTin()
        {
            ThucThiUI(async () => await HienThongTinMacDinhAsync());
        }
        public static void Info(string s) => ThemDong("✔ " + s, Color.MediumPurple);
        public static void DangXuLy(string s) => ThemDong("⏳ " + s, Color.DarkOrange);
        public static void ThanhCong(string s) => ThemDong("✔ " + s, Color.ForestGreen);
        public static void Loi(string s) => ThemDong("❌ " + s, Color.Red);
        public static void XoaTatCa()
        {
            ThucThiUI(() =>
            {
                if (_listBox == null || _listBox.IsDisposed) return;
                _listBox.BeginUpdate();
                // Duyệt ngược từ dưới lên để xóa các dòng KHÔNG GHIM
                for (int i = _listBox.Items.Count - 1; i >= 0; i--)
                {
                    if (_listBox.Items[i] is DongThongBao dtb && !dtb.LaGhim)
                    {
                        _listBox.Items.RemoveAt(i);
                    }
                }
                _listBox.EndUpdate();
            });
        }
        private static void ThemDong(string text, Color mau)
        {
            ThucThiUI(() =>
            {
                if (_listBox == null || _listBox.IsDisposed) return;
                int gioiHanDong = LaySoDongToiDa();
                // Đếm số lượng thông báo KHÔNG ghim (chỉ đếm phần động)
                int soLuongHienTai = _listBox.Items.Cast<DongThongBao>().Count(x => !x.LaGhim);
                // LOGIC PHÂN TRANG: Xóa sạch dòng cũ nếu đạt ngưỡng, bắt đầu lại chu kỳ mới
                if (soLuongHienTai >= gioiHanDong)
                {
                    _listBox.BeginUpdate();
                    for (int i = _listBox.Items.Count - 1; i >= 0; i--)
                    {
                        if (_listBox.Items[i] is DongThongBao dtb && !dtb.LaGhim)
                        {
                            _listBox.Items.RemoveAt(i);
                        }
                    }
                    _listBox.EndUpdate();
                }
                // Thêm dòng mới
                _listBox.Items.Add(new DongThongBao($"{DateTime.Now:HH:mm:ss} {text}", mau, false));
                // Cuộn xuống cuối
                _listBox.TopIndex = _listBox.Items.Count - 1;
                _listBox.SelectedIndex = _listBox.Items.Count - 1;
                if (_timer != null)
                {
                    _timer.Stop();
                    _timer.Start();
                }
            });
        }
        private static void KhoiTaoTimer()
        {
            if (_timer != null) return;
            _timer = new System.Windows.Forms.Timer
            {
                Interval = THOI_GIAN_TU_XOA
            };
            _timer.Tick += (s, e) =>
            {
                _timer.Stop();
                XoaTatCa();
            };
        }
        /// <summary>Chạy trên luồng nền (không chạm control): 4 dòng ghim thông tin mặc định, đã giải mã.</summary>
        private static List<DongThongBao> DocThongTinMacDinh(string csdlPath)
        {
            var ds = new List<DongThongBao>(4);
            // TỐI ƯU 1: Dùng Pooling=True và Mode=ReadOnly để đọc file SQLite cực nhanh
            string connectionString = Module_KetNoiCSDL.ChuoiKetNoi(csdlPath, chiDoc: true);
            using var conn = new SqliteConnection(connectionString);
            conn.Open();
            // AN TOÀN 1: Kết nối CHỈ ĐỌC nên KHÔNG chạy CREATE TABLE (bảng thiếu => "attempt to write a readonly database",
            // cả khối thông tin bị thay bằng dòng lỗi đỏ). Kiểm tra bảng; chưa có thì bỏ LEFT JOIN, chế độ rơi về "Tháng" như cũ.
            bool coBangCheDo;
            using (var cmdKiemTra = new SqliteCommand(
                "SELECT 1 FROM sqlite_master WHERE type='table' AND name=$ten COLLATE NOCASE LIMIT 1", conn))
            {
                cmdKiemTra.Parameters.AddWithValue("$ten", Module_CheDoDoiTuong.CBCS_CheDoXetNam);
                coBangCheDo = cmdKiemTra.ExecuteScalar() != null;
            }
            // TỐI ƯU 3: Lấy toàn bộ thông tin chỉ qua 1 câu truy vấn LEFT JOIN duy nhất
            string query = coBangCheDo
                ? $@"
                SELECT 
                    t.DiaDiem, t.Ngay, t.Thang, t.Nam, t.ChiHuyD, t.LoaiDeNghi,
                    c.ChoPhepCheDoXetThiDuaNam
                FROM ThongTin t
                LEFT JOIN {Module_CheDoDoiTuong.CBCS_CheDoXetNam} c ON c.ID = 1
                WHERE t.ID = 1 LIMIT 1"
                : @"
                SELECT 
                    t.DiaDiem, t.Ngay, t.Thang, t.Nam, t.ChiHuyD, t.LoaiDeNghi,
                    NULL AS ChoPhepCheDoXetThiDuaNam
                FROM ThongTin t
                WHERE t.ID = 1 LIMIT 1";
            using var cmd = new SqliteCommand(query, conn);
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                // AN TOÀN 2: Giải mã bảo vệ Null-safe
                string diaDiem = Dep(Module_BaoMatAES.GiaiMa(reader["DiaDiem"]?.ToString() ?? ""));
                string ngay = Dep(Module_BaoMatAES.GiaiMa(reader["Ngay"]?.ToString() ?? ""));
                string thang = Dep(Module_BaoMatAES.GiaiMa(reader["Thang"]?.ToString() ?? ""));
                string nam = Dep(Module_BaoMatAES.GiaiMa(reader["Nam"]?.ToString() ?? ""));
                string chiHuyD = Dep(Module_BaoMatAES.GiaiMa(reader["ChiHuyD"]?.ToString() ?? ""));
                string deNghi = Dep(Module_BaoMatAES.GiaiMa(reader["LoaiDeNghi"]?.ToString() ?? ""));
                // Chế độ xét thi đua lưu text thuần, Fallback về "Tháng" nếu chưa có dữ liệu
                string? cheDoThiDua = reader["ChoPhepCheDoXetThiDuaNam"]?.ToString();
                if (string.IsNullOrWhiteSpace(cheDoThiDua))
                {
                    cheDoThiDua = "Tháng";
                }
                // Kiểm tra logic chế độ để đổi tiêu đề tương ứng
                bool isCheDoNam = cheDoThiDua.Equals("Năm", StringComparison.OrdinalIgnoreCase);
                string nhanPhanLoai = isCheDoNam ? "Danh hiệu thi đua tập thể" : "Kết quả phân loại tập thể";
                // Nạp vào danh sách ghim
                ds.Add(new DongThongBao($"  Địa điểm: {diaDiem}, ngày {ngay} tháng {thang} năm {nam}", Color.MediumPurple, true));
                ds.Add(new DongThongBao($"  Chỉ huy duyệt: {chiHuyD}", Color.MediumPurple, true));
                ds.Add(new DongThongBao($"  Chế độ xét thi đua: {cheDoThiDua}", Color.MediumPurple, true));
                ds.Add(new DongThongBao($"  {nhanPhanLoai}: {deNghi}", Color.MediumPurple, true));
            }
            return ds;
        }
        private static async Task HienThongTinMacDinhAsync()
        {
            if (_listBox == null || _listBox.IsDisposed) return;
            DateTime now = DateTime.Now;
            var dsGhimMoi = new List<DongThongBao>();
            try
            {
                string csdlPath = Module_DanduongGPS.DuongDanCSDL2;
                if (string.IsNullOrWhiteSpace(csdlPath) || !File.Exists(csdlPath))
                {
                    return;
                }
                // Đọc SQLite + giải mã AES trên luồng nền: OpenAsync/ExecuteReaderAsync của Microsoft.Data.Sqlite
                // chạy ĐỒNG BỘ trên luồng gọi, nên await thẳng ở đây vẫn khóa luồng giao diện lúc vừa đăng nhập.
                dsGhimMoi.AddRange(await Task.Run(() => DocThongTinMacDinh(csdlPath)));
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Lỗi HienThongTinMacDinh: " + ex.Message);
                dsGhimMoi.Add(new DongThongBao($"Lỗi khi lấy thông tin từ CSDL: {ex.Message}", Color.Red, true));
            }
            dsGhimMoi.Add(new DongThongBao($"  Thời gian đăng nhập: {now:HH:mm:ss dd/MM/yyyy}", Color.Gray, true));
            dsGhimMoi.Add(new DongThongBao(new string('-', 40), Color.Silver, true));
            // CẬP NHẬT GIAO DIỆN LẠI TRÊN UI THREAD (listbox có thể đã hủy trong lúc chờ đọc nền)
            if (_listBox == null || _listBox.IsDisposed) return;
            _listBox.BeginUpdate();
            try
            {
                _listBox.ItemHeight = ChieuCaoDong();
                // Xóa các dòng ghim cũ
                for (int i = _listBox.Items.Count - 1; i >= 0; i--)
                {
                    if (_listBox.Items[i] is DongThongBao dtb && dtb.LaGhim)
                    {
                        _listBox.Items.RemoveAt(i);
                    }
                }
                // Chèn danh sách mới vào đầu ListBox
                for (int i = 0; i < dsGhimMoi.Count; i++)
                {
                    _listBox.Items.Insert(i, dsGhimMoi[i]);
                }
            }
            finally
            {
                _listBox.EndUpdate(); // AN TOÀN 3: Đảm bảo luôn EndUpdate dù có lỗi xảy ra để không đơ ListBox
            }
        }
        private static bool _hienDai;
        private static int ChieuCaoDong() => _hienDai && _listBox != null ? Module_ThongBaoHienDai.ChieuCaoDong(_listBox) : 23;
        private static void VeDong(object? sender, DrawItemEventArgs e)
        {
            if (_listBox == null ||
                _listBox.IsDisposed ||
                e.Index < 0 ||
                e.Index >= _listBox.Items.Count)
            {
                return;
            }
            if (_hienDai)
            {
                try { Module_ThongBaoHienDai.VeDong(_listBox, e); }
                catch (Exception ex) { System.Diagnostics.Debug.WriteLine("[ThongBaoHienDai] " + ex.Message); }
                return;
            }
            bool dangChon = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
            // 1. MÀU NỀN
            Color mauNen;
            if (dangChon)
            {
                // Xanh lá rất nhạt -> nhẹ mắt, hiện đại, không lấn át nội dung
                mauNen = Color.FromArgb(220, 245, 225);
            }
            else
            {
                // Nền bình thường
                mauNen = _listBox.BackColor;
            }
            using (var brushNen = new SolidBrush(mauNen))
            {
                e.Graphics.FillRectangle(brushNen, e.Bounds);
            }
            // 2. VẼ NỘI DUNG
            if (_listBox.Items[e.Index] is DongThongBao item)
            {
                Color mauChu;
                if (dangChon)
                {
                    // Khi chọn -> dùng xanh lá đậm để tương phản tốt
                    mauChu = Color.FromArgb(35, 120, 65);
                }
                else
                {
                    // Bình thường -> giữ nguyên màu từng loại thông báo
                    mauChu = item.Mau;
                }
                using var brushChu = new SolidBrush(mauChu);
                Rectangle r = new Rectangle(
                    e.Bounds.X + 8,
                    e.Bounds.Y,
                    e.Bounds.Width - 8,
                    e.Bounds.Height);
                e.Graphics.DrawString(
                    item.Text,
                    e.Font!,
                    brushChu,
                    r);
            }
            // 3. KHÔNG VẼ KHUNG FOCUS XANH/ĐEN MẶC ĐỊNH
            // Không gọi e.DrawFocusRectangle();
        }
        private static void ThucThiUI(Action action)
        {
            if (_listBox == null || _listBox.IsDisposed) return;
            if (_listBox.InvokeRequired)
                _listBox.Invoke(action);
            else
                action();
        }
        private static string Dep(string s) => string.IsNullOrWhiteSpace(s) ? "          " : s;
    }
}

// ════════════════════ Phần gộp từ Module_ThongBaoHienDai.cs (2026-11-30) ════════════════════
namespace PhanMemThiDua2026
{
    /// <summary>
    /// Cách vẽ danh sách "Thông tin nhanh" (Form1_6_HeThong_TrangChu) ở kiểu giao diện "Hiện đại". Chỉ trình bày: dữ liệu, thứ tự, dòng ghim,
    /// giới hạn số dòng... vẫn do Module_ThongBao quản lý như cũ (kiểu "Cổ điển" giữ nguyên cách vẽ cũ).
    ///  - Dòng ghim "  Nhãn: giá trị"  => chấm màu + nhãn xám + giá trị chữ đậm.
    ///  - Dòng "-----"                 => đường kẻ mảnh.
    ///  - Dòng thông báo "HH:mm:ss ✔ ..." => biểu tượng tròn TỰ VẼ theo loại (không dùng emoji bị vỡ font) + nội dung + giờ mờ bên phải.
    ///  - Chữ vẽ bằng TextRenderer (nền đặc => ClearType sắc nét), chiều cao dòng nhân theo DPI (trước: cố định 23 px nên bị cắt ở 125–150%).
    /// </summary>
    internal static partial class Module_ThongBaoHienDai
    {
        private static readonly Font FontNhan = new Font(Module_HeThong.TenFontHeThong, 9F, FontStyle.Regular);
        private static readonly Font FontGiaTri = new Font(Module_HeThong.TenFontHeThongDam, 9F, FontStyle.Regular);
        private static readonly Font FontNoiDung = new Font(Module_HeThong.TenFontHeThong, 9F, FontStyle.Regular);
        private static readonly Font FontGio = new Font(Module_HeThong.TenFontHeThong, 8.25F, FontStyle.Regular);
        private static readonly Color MauNhan = Color.FromArgb(100, 116, 139);
        private static readonly Color MauGiaTri = Color.FromArgb(15, 23, 42);
        private static readonly Color MauNoiDung = Color.FromArgb(30, 41, 59);
        private static readonly Color MauGio = Color.FromArgb(148, 163, 184);
        private static readonly Color MauKe = Color.FromArgb(226, 232, 240);
        private static readonly Color MauChon = Color.FromArgb(245, 243, 255);
        private static readonly Color MauVienChon = Color.FromArgb(221, 214, 254);
        [GeneratedRegex(@"^(\d{2}:\d{2}:\d{2})\s*")]
        private static partial Regex MauGioDau { get; }
        private const TextFormatFlags CoChu = TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter |
                                              TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding | TextFormatFlags.Left;
        // Dòng gọn (trước 30 px/96 DPI => quá thưa, ít dòng hiện được): 22 px vừa chữ 9pt + biểu tượng 14 px, vẫn nhân theo DPI
        public static int ChieuCaoDong(Control c) => Math.Max(18, (int)Math.Round(22 * c.DeviceDpi / 96f));
        public static void VeDong(ListBox lb, DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= lb.Items.Count) return;
            var g = e.Graphics;
            float k = lb.DeviceDpi / 96f;
            int P(float v) => (int)Math.Round(v * k);
            var r = e.Bounds;
            bool chon = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
            Color nen = lb.BackColor;
            using (var bNen = new SolidBrush(nen)) g.FillRectangle(bNen, r);
            if (lb.Items[e.Index] is not DongThongBao item) return;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            if (chon)
            {
                var o = new Rectangle(r.X + P(4), r.Y + P(1), r.Width - P(8), r.Height - P(2));
                using var p = BoGoc(o, P(6));
                using var bChon = new SolidBrush(MauChon);
                using var vien = new Pen(MauVienChon);
                g.FillPath(bChon, p);
                g.DrawPath(vien, p);
                nen = MauChon;
            }
            string text = item.Text ?? "";
            // ---- Dòng kẻ phân cách ----
            if (text.Length > 0 && text.Trim().All(ch => ch == '-'))
            {
                using var but = new Pen(MauKe, Math.Max(1f, k));
                int y = r.Y + r.Height / 2;
                g.DrawLine(but, r.X + P(12), y, r.Right - P(12), y);
                return;
            }
            int x = r.X + P(12);
            // ---- Dòng ghim: "Nhãn: giá trị" ----
            if (item.LaGhim)
            {
                string t = text.Trim();
                bool loi = item.Mau.ToArgb() == Color.Red.ToArgb();
                Color nhan = loi ? Color.FromArgb(220, 38, 38) : (item.Mau.ToArgb() == Color.Gray.ToArgb() ? Color.FromArgb(148, 163, 184) : Color.FromArgb(124, 58, 237));
                int d = P(6);
                using (var bc = new SolidBrush(nhan)) g.FillEllipse(bc, x, r.Y + (r.Height - d) / 2, d, d);
                x += d + P(10);
                int hai = t.IndexOf(": ", StringComparison.Ordinal);
                var vung = new Rectangle(x, r.Y, r.Right - x - P(10), r.Height);
                if (hai > 0 && !loi)
                {
                    string phanNhan = t.Substring(0, hai + 1) + " ";
                    string giaTri = t.Substring(hai + 2);
                    int rongNhan = TextRenderer.MeasureText(g, phanNhan, FontNhan, new Size(int.MaxValue, r.Height), CoChu).Width;
                    TextRenderer.DrawText(g, phanNhan, FontNhan, vung, MauNhan, nen, CoChu);
                    var vungGt = new Rectangle(vung.X + rongNhan, vung.Y, Math.Max(1, vung.Width - rongNhan), vung.Height);
                    TextRenderer.DrawText(g, giaTri, FontGiaTri, vungGt, MauGiaTri, nen, CoChu);
                }
                else TextRenderer.DrawText(g, t, loi ? FontGiaTri : FontNhan, vung, loi ? nhan : MauNhan, nen, CoChu);
                return;
            }
            // ---- Dòng thông báo: "HH:mm:ss <ký hiệu> nội dung" ----
            string gio = "";
            var m = MauGioDau.Match(text);
            if (m.Success) { gio = m.Groups[1].Value; text = text.Substring(m.Length); }
            text = text.TrimStart('✔', '⏳', '❌', '✅', '⚠', ' ', '️');
            string loai = LoaiTheoMau(item.Mau);
            int dIcon = P(14);
            VeIcon(g, loai, new Rectangle(x, r.Y + (r.Height - dIcon) / 2, dIcon, dIcon));
            x += dIcon + P(8);
            int rongGio = gio.Length > 0 ? TextRenderer.MeasureText(g, gio, FontGio, new Size(int.MaxValue, r.Height), CoChu).Width + P(12) : 0;
            var vungNd = new Rectangle(x, r.Y, Math.Max(1, r.Right - x - rongGio - P(6)), r.Height);
            TextRenderer.DrawText(g, text, FontNoiDung, vungNd, loai == "Loi" ? Color.FromArgb(185, 28, 28) : MauNoiDung, nen, CoChu);
            if (rongGio > 0)
                TextRenderer.DrawText(g, gio, FontGio, new Rectangle(r.Right - rongGio, r.Y, rongGio - P(10), r.Height), MauGio, nen,
                    (CoChu & ~TextFormatFlags.Left) | TextFormatFlags.Right);
        }
        private static string LoaiTheoMau(Color c)
        {
            int a = c.ToArgb();
            if (a == Color.ForestGreen.ToArgb()) return "ThanhCong";
            if (a == Color.Red.ToArgb()) return "Loi";
            if (a == Color.DarkOrange.ToArgb()) return "DangXuLy";
            return "ThongTin";
        }
        private static void VeIcon(Graphics g, string loai, Rectangle o)
        {
            Color mau = loai switch
            {
                "ThanhCong" => Color.FromArgb(22, 163, 74),
                "Loi" => Color.FromArgb(220, 38, 38),
                "DangXuLy" => Color.FromArgb(234, 88, 12),
                _ => Color.FromArgb(124, 58, 237)
            };
            using (var nen = new SolidBrush(Color.FromArgb(36, mau))) g.FillEllipse(nen, o);
            float s = o.Width / 16f;
            float cx = o.X + o.Width / 2f, cy = o.Y + o.Height / 2f;
            using var but = new Pen(mau, Math.Max(1.3f, 1.6f * s)) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
            switch (loai)
            {
                case "ThanhCong":
                    g.DrawLines(but, new PointF[] { new(cx - 3.6f * s, cy + 0.2f * s), new(cx - 1f * s, cy + 2.6f * s), new(cx + 3.8f * s, cy - 2.6f * s) });
                    break;
                case "Loi":
                    g.DrawLine(but, cx - 3f * s, cy - 3f * s, cx + 3f * s, cy + 3f * s);
                    g.DrawLine(but, cx + 3f * s, cy - 3f * s, cx - 3f * s, cy + 3f * s);
                    break;
                case "DangXuLy":
                    g.DrawLines(but, new PointF[] { new(cx, cy - 3.6f * s), new(cx, cy), new(cx + 2.6f * s, cy + 1.6f * s) });
                    break;
                default:
                    g.DrawLine(but, cx, cy - 0.6f * s, cx, cy + 3.4f * s);
                    g.DrawLine(but, cx, cy - 3.4f * s, cx, cy - 3.3f * s);
                    break;
            }
        }
        private static GraphicsPath BoGoc(Rectangle r, int bk)
        {
            var p = new GraphicsPath();
            int d = Math.Max(2, Math.Min(bk * 2, Math.Min(r.Width, r.Height)));
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }
    }
}
