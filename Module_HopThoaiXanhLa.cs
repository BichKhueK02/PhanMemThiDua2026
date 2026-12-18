// TÓM TẮT MODULE Module_HopThoaiXanhLa (tự sinh bằng công cụ quét Roslyn E:\25. TomTatModule, không sửa tay, chạy lại công cụ để cập nhật)
// Khai báo: MucLuaChon (record struct), Module_HopThoaiXanhLa (static class), BoGocCuaSo (static class), FormHopThoaiXanh (class), TheVanBan (class), VanBanLamNoi (class), TheLuaChon (class), HopTich (class), ThanhTienTrinh3D (class)
// Được dùng ở 24 tệp: 15 form, 8 module, 1 tệp khác.
//    Các form gọi: Form1_2_HeThong_DangKyTaiKhoan, Form1_3_HeThong_QuenMatKhau, Form1_5_HeThong_KhungChinh, Form2_2_PhanLoai_DanhSach,
//       Form2_3_PhanLoai_NhapCBCS, Form3_2_ThiDua_CaNhan, Form3_4_ThiDua_CaNhanNamCu, Form6_1_CaiDat_TrangChinh, Form6_11_CaiDat_TyLeXetThiDuaNam,
//       Form6_14_CaiDat_GoCaiDat, Form7_1_CongCu_SucKhoeCSDL, Form7_3_CongCu_ChuyenGiaoDuLieu, Form7_4_CongCu_XuatTepPdf, Form7_5_CongCu_HuongDanPDF,
//       Form7_7_CongCu_XemTruocKhiIn
//    Các module gọi: Module_GiaoDien_7_4_CongCu_XuatTepPdf, Module_GiaoDienHopThongTin, Module_HeThong, Module_HopThoaiViTriSai, Module_KeoThaExcel,
//       Module_ManifestCSDL, Module_NapKetQuaTuDonVi, Module_NhatKy
//    Tệp khác gọi: Program
//
// 1. Hàm BoGocCuaSo.BoBangDwm được gọi ở 2 tệp:
//    - Module_GiaoDienHopThongTin, trong hàm: Hien
//    - Module_HopThoaiViTriSai, trong hàm: OnHandleCreated
//
// 2. Hàm BoGocCuaSo.DatRegion được gọi ở 2 tệp:
//    - Module_GiaoDienHopThongTin, trong hàm: Hien
//    - Module_HopThoaiViTriSai, trong hàm: OnHandleCreated, khởi tạo
//
// 3. Hàm BoGocCuaSo.Keo được gọi ở 2 tệp:
//    - Module_GiaoDienHopThongTin, trong hàm: Hien
//    - Module_HopThoaiViTriSai, trong hàm: khởi tạo
//
// 4. Hàm ChonCachVaChay được gọi ở 1 tệp:
//    - Form2_2_PhanLoai_DanhSach, trong hàm: ChayNhapDuLieuTuFileExcelAsync
//
// 5. Hàm FormHopThoaiXanh.DatTienTrinh được gọi ở 1 tệp:
//    - Form2_2_PhanLoai_DanhSach, trong hàm: ChayNhapDuLieuTuFileExcelAsync
//
// 6. Hàm Hien được gọi ở 18 tệp:
//    - Form1_2_HeThong_DangKyTaiKhoan, trong hàm: PictureBox1_Click, pictureBox2_ThongTin_DKTK_Click
//    - Form1_3_HeThong_QuenMatKhau, trong hàm: HienThiThongBaoQuenThongTinKhoiPhuc
//    - Form2_2_PhanLoai_DanhSach, trong hàm: MnuXuatCapPhatCSTD_Click
//    - Form3_2_ThiDua_CaNhan, trong hàm: NhapTuTepExcelAsync
//    - Form3_4_ThiDua_CaNhanNamCu, trong hàm: huongDan_ToolStripMenuItem_Click
//    - Form6_1_CaiDat_TrangChinh, trong hàm: BaoThieu, kryptonButton_ResetDuLieu_Click, pictureBox9_Click
//    - Form6_11_CaiDat_TyLeXetThiDuaNam, trong hàm: TaiDuLieuTyLe
//    - Form6_14_CaiDat_GoCaiDat, trong hàm: kryptonButton_HuongDanToi_Click
//    - Form7_3_CongCu_ChuyenGiaoDuLieu, trong hàm: HienThiKetQuaAsync, kryptonButton1_HuongDanSuDung_Click
//    - Form7_4_CongCu_XuatTepPdf, trong hàm: XuLyKetQua
//    - Form7_5_CongCu_HuongDanPDF, trong hàm: PdfViewer_LinkClick
//    - Program, trong hàm: HienThongBaoXanh
//    - Module_GiaoDien_7_4_CongCu_XuatTepPdf, trong hàm: HienHuongDan
//    - Module_HeThong, trong hàm: BaoNamVuaTuChuyenAsync
//    - Module_KeoThaExcel, trong hàm: KiemTraCauTrucAsync
//    - Module_ManifestCSDL, trong hàm: HienThongBaoSauDangNhap
//    - Module_NapKetQuaTuDonVi, trong hàm: NapAsync, TuChoi, khởi tạo
//    - Module_NhatKy, trong hàm: HienThiHuongDanFormNhatKy
//
// 7. Hàm HienLoi được gọi ở 7 tệp:
//    - Form1_5_HeThong_KhungChinh, trong hàm: PictureBox1_DoubleClick
//    - Form2_2_PhanLoai_DanhSach, trong hàm: MnuXuatCapPhatCSTD_Click
//    - Form2_3_PhanLoai_NhapCBCS, trong hàm: xuatTepMau_ToolStripMenuItem_Click
//    - Form6_1_CaiDat_TrangChinh, trong hàm: BaoLoi
//    - Form7_1_CongCu_SucKhoeCSDL, trong hàm: kryptonButton1_CauhinhCSDL_Click, kryptonButton1_KiemTraTaiNguyenLoi_Click
//    - Form7_5_CongCu_HuongDanPDF, trong hàm: LuuBanSaoTaiLieu, PdfViewer_LinkClick
//    - Form7_7_CongCu_XemTruocKhiIn, trong hàm: In, XuatPdf
//
// 8. Hàm HoiDongY được gọi ở 4 tệp:
//    - Form2_3_PhanLoai_NhapCBCS, trong hàm: xuatTepMau_ToolStripMenuItem_Click
//    - Form6_1_CaiDat_TrangChinh, trong hàm: HoiDongY, checkBox1_ChoPhepDupChuotVaoAnhGoiYssaP_CheckedChanged, kryptonButton_ResetDuLieu_Click
//    - Form7_5_CongCu_HuongDanPDF, trong hàm: PdfViewer_LinkClick
//    - Form7_7_CongCu_XemTruocKhiIn, trong hàm: XuatPdf
//
// 9. Kiểu MucLuaChon được dùng ở 1 tệp:
//    - Form2_2_PhanLoai_DanhSach, trong hàm: ChayNhapDuLieuTuFileExcelAsync
// HẾT TÓM TẮT MODULE Module_HopThoaiXanhLa
using System.ComponentModel;
using System.Drawing.Drawing2D;
using Color = System.Drawing.Color;
using Font = System.Drawing.Font;
namespace PhanMemThiDua2026
{
    // =====================================================================================
    //  HỘP THOẠI TÔNG XANH LÁ (thay MessageBox / TaskDialog ở các chỗ cần trình bày chuyên nghiệp)
    //  - Hien: thông báo 1 nút (cảnh báo, hướng dẫn khắc phục, danh sách dài tự có thanh cuộn).
    //  - HienLoi: báo lỗi, có nút sao chép mã lỗi.
    //  - HoiDongY: hỏi Đồng ý / Hủy bỏ; Enter và Esc đều là HỦY, phải bấm (hoặc Tab sang) mới đồng ý.
    //  - ChonCach: hỏi người dùng chọn 1 trong nhiều cách; mỗi cách là một thẻ (tiêu đề + mô tả), có nút hủy.
    //  Dùng chung dải đầu trang DauTrang, NutBoGoc và bảng màu của Module_GiaoDienCapKhoa / Module_GiaoDienXanhLa.
    //  Kích thước tính theo 96 DPI rồi nhân DeviceDpi. Không ghi đĩa, không dùng tài nguyên ngoài exe.
    // =====================================================================================
    internal readonly record struct MucLuaChon(string Tieu, string MoTa, bool NguyHiem = false);

    internal static class Module_HopThoaiXanhLa
    {
        /// <summary>
        /// Thông báo có 1 nút. Không có chủ sở hữu (trước khi có cửa sổ chính) thì hiện ở giữa màn hình.
        /// <paramref name="chuSaoChep"/>: có thì thêm nút chép nội dung vào bộ nhớ tạm. <paramref name="lamNoi"/>: xem VanBanLamNoi.
        /// </summary>
        public static void Hien(IWin32Window? chu, string tieuCuaSo, string tieuDe, string dongPhu, string noiDung,
            string chuNut = "Đã hiểu", int rong = 620, string? chuSaoChep = null, bool lamNoi = false)
        {
            using var f = new FormHopThoaiXanh(tieuCuaSo, tieuDe, dongPhu, noiDung, Array.Empty<MucLuaChon>(), chuNut, rong: rong,
                chuSaoChep: chuSaoChep, lamNoi: lamNoi);
            // Không có chủ sở hữu (lúc khởi động): cho hiện trên thanh tác vụ để hộp không bị lạc sau cửa sổ khác
            if (chu == null) f.ShowInTaskbar = true;
            f.ShowDialog(chu);
        }

        /// <summary>Báo lỗi: nút Đóng + nút sao chép nội dung lỗi để gửi người hỗ trợ.</summary>
        public static void HienLoi(IWin32Window? chu, string tieuDe, string noiDung)
            => Hien(chu, "Hệ thống ghi nhận sự cố", tieuDe, "Có sự cố xảy ra", noiDung, "Đóng", chuSaoChep: "Sao chép mã lỗi");

        /// <summary>Hỏi Đồng ý / Hủy bỏ. Nút hủy được chọn sẵn nên Enter, Esc, đóng hộp đều trả false.</summary>
        public static bool HoiDongY(IWin32Window? chu, string tieuCuaSo, string tieuDe, string dongPhu, string noiDung,
            string chuDongY = "Đồng ý", string chuHuy = "Hủy bỏ", int rong = 680)
        {
            using var f = new FormHopThoaiXanh(tieuCuaSo, tieuDe, dongPhu, noiDung, Array.Empty<MucLuaChon>(), chuHuy, rong: rong,
                chuDongY: chuDongY, lamNoi: true);
            f.ShowDialog(chu);
            return f.KetQua == 0;
        }

        /// <summary>Trả về chỉ số cách đã chọn; -1 nếu bấm hủy / Esc / đóng hộp.</summary>
        public static int ChonCach(IWin32Window? chu, string tieuCuaSo, string tieuDe, string dongPhu, string noiDung,
            IReadOnlyList<MucLuaChon> cacCach, string chuHuy = "Hủy bỏ")
        {
            using var f = new FormHopThoaiXanh(tieuCuaSo, tieuDe, dongPhu, noiDung, cacCach, chuHuy);
            f.ShowDialog(chu);
            return f.KetQua;
        }

        /// <summary>
        /// Hỏi cách làm + 1 ô tích tùy chọn (mặc định KHÔNG tích), rồi CHẠY việc ngay trong hộp với thanh tiến trình 3D ở dưới cùng.
        /// <paramref name="chay"/>(chỉ số cách, đã tích, hộp) trả true = xong thật: thanh lên 100%, chờ 1 giây rồi tự đóng;
        /// false = dừng/hủy: đóng ngay. Trong lúc chạy hộp không đóng được; hộp con (MessageBox) nên lấy chính hộp làm chủ.
        /// Trả true nếu việc chạy xong.
        /// </summary>
        public static bool ChonCachVaChay(IWin32Window? chu, string tieuCuaSo, string tieuDe, string dongPhu, string noiDung,
            IReadOnlyList<MucLuaChon> cacCach, string chuTick, Func<int, bool, FormHopThoaiXanh, Task<bool>> chay,
            string chuHuy = "Hủy bỏ")
        {
            using var f = new FormHopThoaiXanh(tieuCuaSo, tieuDe, dongPhu, noiDung, cacCach, chuHuy, chuTick, chay);
            f.ShowDialog(chu);
            return f.KetQua >= 0;
        }
    }

    /// <summary>Bo góc cửa sổ không viền: Windows 11 nhờ DWM (mịn, khử răng cưa); bản cũ hơn dùng Region (mép hơi răng cưa).</summary>
    internal static class BoGocCuaSo
    {
        [System.Runtime.InteropServices.DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int value, int size);
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern bool ReleaseCapture();
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, int lParam);

        /// <summary>
        /// true = đã bo bằng DWM (không cần Region). Khi đó tắt viền Windows và bỏ khe viền 1 px
        /// tự chừa (Padding) — giữ lại thì thành 2 viền, dải đầu trang như chưa tô hết.
        /// </summary>
        public static bool BoBangDwm(Form f)
        {
            try
            {
                int kieu = 2;   // DWMWCP_ROUND
                if (Environment.OSVersion.Version.Build < 22000
                    || DwmSetWindowAttribute(f.Handle, 33, ref kieu, sizeof(int)) != 0) return false;
                int khongVien = unchecked((int)0xFFFFFFFE);   // DWMWA_COLOR_NONE: màu xanh tô sát mép, không có viền thứ hai
                if (DwmSetWindowAttribute(f.Handle, 34, ref khongVien, sizeof(int)) == 0) f.Padding = Padding.Empty;
                // Resize lúc đang tạo handle có thể đã cắt Region (bán kính khác DWM) => hở khe ở 4 góc
                if (f.Region is { } cu) { f.Region = null; cu.Dispose(); }
                return true;
            }
            catch (Exception ex) when (ex is DllNotFoundException or EntryPointNotFoundException) { return false; }
        }

        public static void DatRegion(Form f, int banKinh)
        {
            int d = banKinh * 2;
            using var duong = new GraphicsPath();
            duong.AddArc(0, 0, d, d, 180, 90);
            duong.AddArc(f.Width - d, 0, d, d, 270, 90);
            duong.AddArc(f.Width - d, f.Height - d, d, d, 0, 90);
            duong.AddArc(0, f.Height - d, d, d, 90, 90);
            duong.CloseFigure();
            f.Region?.Dispose();
            f.Region = new Region(duong);
        }

        /// <summary>Kéo cả cửa sổ bằng chuột (cửa sổ không còn thanh tiêu đề).</summary>
        public static void Keo(Form f)
        {
            ReleaseCapture();
            SendMessage(f.Handle, 0xA1, 0x2, 0);   // WM_NCLBUTTONDOWN, HTCAPTION
        }
    }

    [DesignerCategory("Code")]
    internal sealed class FormHopThoaiXanh : Form
    {
        private const int LeNgang = 24, KheDoc = 10, CaoChanTrang = 68, CaoChanTrangTienTrinh = 112;
        private readonly List<TheLuaChon> _cacThe = new();
        private readonly Font _fontNoiDung = new(Module_HeThong.TenFontHeThong, 10F);
        private readonly string _noiDung;
        private readonly TheVanBan? _theVan;
        private readonly Panel _chanTrang;
        private readonly NutBoGoc _nutDong;
        private readonly NutBoGoc? _nutBatDau;
        private readonly NutBoGoc? _nutThem;   // "Đồng ý" (bên phải nút hủy) hoặc "Sao chép" (bên trái nút đóng)
        private readonly Panel _than;
        private readonly HopTich? _tick;
        private readonly ThanhTienTrinh3D? _thanh;
        private readonly Label? _nhanBuoc;
        private readonly Func<int, bool, FormHopThoaiXanh, Task<bool>>? _chay;
        private bool _dangChay;
        private bool _boGocBangDwm;
        private int _chiSoChon = -1;

        public int KetQua { get; private set; } = -1;

        /// <summary>Đẩy thanh tiến trình tới <paramref name="phanTram"/> (chỉ tiến, không lùi) kèm tên bước đang làm.</summary>
        public void DatTienTrinh(int phanTram, string buoc)
        {
            if (_thanh == null || IsDisposed) return;
            _thanh.DatMucTieu(phanTram);
            if (_nhanBuoc != null) _nhanBuoc.Text = buoc;
        }

        public FormHopThoaiXanh(string tieuCuaSo, string tieuDe, string dongPhu, string noiDung,
            IReadOnlyList<MucLuaChon> cacCach, string chuNut, string? chuTick = null,
            Func<int, bool, FormHopThoaiXanh, Task<bool>>? chay = null, int rong = 620,
            string? chuDongY = null, string? chuSaoChep = null, bool lamNoi = false)
        {
            _noiDung = noiDung ?? "";
            _chay = chay;
            float k = DeviceDpi / 96f;
            AutoScaleMode = AutoScaleMode.None;
            Text = tieuCuaSo;
            // Không viền Windows: viền 1 px tự vẽ (nền form = màu viền, các khối con dock trong Padding 1 px)
            FormBorderStyle = FormBorderStyle.None;
            Padding = new Padding(1);
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.FromArgb(150, 200, 168);
            KeyPreview = true;
            if (Module_GiaoDienCapKhoa.BieuTuongExe(32) is { } bieuTuong) Icon = bieuTuong;

            var dauTrang = Module_GiaoDienXanhLa.TaoDauTrang(this, tieuDe, dongPhu);
            dauTrang.Dock = DockStyle.Top;
            dauTrang.Height = (int)Math.Round(Module_GiaoDienXanhLa.CaoDauTrang * k);
            dauTrang.MouseDown += (_, e) => { if (e.Button == MouseButtons.Left) BoGocCuaSo.Keo(this); };
            Resize += (_, _) => { if (!_boGocBangDwm && IsHandleCreated) BoGocCuaSo.DatRegion(this, (int)Math.Round(12 * k)); };

            _chanTrang = new Panel
            {
                Dock = DockStyle.Bottom, BackColor = Module_GiaoDienXanhLa.Nen,
                Height = (int)Math.Round((chay != null ? CaoChanTrangTienTrinh : CaoChanTrang) * k)
            };
            _chanTrang.Paint += (_, e) =>
            {
                using var but = new Pen(Module_GiaoDienXanhLa.Vien);
                e.Graphics.DrawLine(but, 0, 0, _chanTrang.Width, 0);
            };
            bool coLuaChon = cacCach.Count > 0;
            _nutDong = new NutBoGoc(chuNut, chinh: !coLuaChon && chuDongY == null);
            int rongNut = TextRenderer.MeasureText(chuNut, _nutDong.Font).Width + (int)Math.Round(48 * k);
            _nutDong.Size = new Size(Math.Max(rongNut, (int)Math.Round((coLuaChon ? 120 : 150) * k)), (int)Math.Round(40 * k));
            _nutDong.Click += (_, _) => { if (!_dangChay) Dong(-1); };
            _chanTrang.Controls.Add(_nutDong);
            if ((chuDongY ?? chuSaoChep) is { } chuThem)
            {
                var nutThem = new NutBoGoc(chuThem, chinh: chuDongY != null);
                nutThem.Size = new Size(Math.Max(TextRenderer.MeasureText(chuThem, nutThem.Font).Width + (int)Math.Round(48 * k),
                    (int)Math.Round(150 * k)), _nutDong.Height);
                if (chuDongY != null) nutThem.Click += (_, _) => Dong(0);
                else nutThem.Click += (_, _) => SaoChepNoiDung(nutThem);
                _chanTrang.Controls.Add(nutThem);
                _nutThem = nutThem;
            }
            if (chay != null)
            {
                _nutBatDau = new NutBoGoc("Bắt đầu", chinh: true);
                _nutBatDau.Size = new Size(Math.Max(TextRenderer.MeasureText("Bắt đầu", _nutBatDau.Font).Width + (int)Math.Round(48 * k),
                    (int)Math.Round(120 * k)), (int)Math.Round(40 * k));
                _nutBatDau.Click += async (_, _) => await BatDauChay(_chiSoChon);
                _chanTrang.Controls.Add(_nutBatDau);
                _nhanBuoc = new Label
                {
                    AutoSize = false, Text = "Sẵn sàng", Font = new Font(Module_HeThong.TenFontHeThong, 9F),
                    ForeColor = Module_GiaoDienCapKhoa.ChuPhu, BackColor = Module_GiaoDienXanhLa.Nen, UseMnemonic = false,
                    Padding = Padding.Empty, Margin = Padding.Empty, TextAlign = ContentAlignment.BottomLeft
                };
                _thanh = new ThanhTienTrinh3D { BackColor = Module_GiaoDienXanhLa.Nen };
                _chanTrang.Controls.Add(_nhanBuoc);
                _chanTrang.Controls.Add(_thanh);
            }
            _chanTrang.Layout += (_, _) =>
            {
                int leN = (int)Math.Round(LeNgang * k);
                if (_thanh == null || _nhanBuoc == null || _nutBatDau == null)
                {
                    int yGiua = (_chanTrang.Height - _nutDong.Height) / 2;
                    NutBoGoc phai = chuDongY != null && _nutThem != null ? _nutThem : _nutDong;
                    NutBoGoc? trai = phai == _nutDong ? _nutThem : _nutDong;
                    phai.Location = new Point(_chanTrang.Width - phai.Width - leN, yGiua);
                    if (trai != null) trai.Location = new Point(phai.Left - (int)Math.Round(12 * k) - trai.Width, yGiua);
                    return;
                }
                // Hàng nút (Hủy bỏ | Bắt đầu) ở trên; cách một khoảng rồi mới tới chữ trạng thái + thanh tiến trình ở dưới cùng
                int rong = _chanTrang.Width - 2 * leN;
                int yNut = (int)Math.Round(12 * k);
                _nutBatDau.Location = new Point(_chanTrang.Width - leN - _nutBatDau.Width, yNut);
                _nutDong.Location = new Point(_nutBatDau.Left - (int)Math.Round(12 * k) - _nutDong.Width, yNut);
                _nhanBuoc.SetBounds(leN, (int)Math.Round(66 * k), rong, (int)Math.Round(16 * k));
                _thanh.SetBounds(leN, (int)Math.Round(84 * k), rong, (int)Math.Round(20 * k));
            };

            _than = new Panel { Dock = DockStyle.Fill, BackColor = Module_GiaoDienXanhLa.Nen };

            // Rộng theo yêu cầu nhưng không vượt 92% màn hình
            int rongClient = Math.Min((int)Math.Round(rong * k), (int)(Screen.FromPoint(Cursor.Position).WorkingArea.Width * 0.92));
            int le = (int)Math.Round(LeNgang * k), khe = (int)Math.Round(KheDoc * k);
            int rongKhoi = rongClient - 2 * le;
            int y = (int)Math.Round(16 * k);
            int caoManHinhToiDa = (int)(Screen.FromPoint(Cursor.Position).WorkingArea.Height * 0.9);
            int caoCoDinh = dauTrang.Height + _chanTrang.Height + 2;

            // Thẻ chọn cách (nếu có): đo trước để biết phần còn lại cho khung văn bản
            int caoCacThe = 0;
            var bangDo = new List<int>();
            foreach (var m in cacCach)
            {
                var the = new TheLuaChon(m, radio: chay != null);
                int cao = the.DoChieuCao(rongKhoi);
                bangDo.Add(cao);
                caoCacThe += cao + khe;
                _cacThe.Add(the);
            }

            if (_noiDung.Length > 0)
            {
                int rongChu = rongKhoi - (int)Math.Round((2 * 4 + 2 * 14) * k);
                var vanBan = lamNoi ? new VanBanLamNoi(_noiDung, _fontNoiDung) : null;
                int caoChu = vanBan?.DoCao(rongChu) ?? TextRenderer.MeasureText(_noiDung, _fontNoiDung, new Size(rongChu, int.MaxValue),
                    TextFormatFlags.WordBreak | TextFormatFlags.NoPadding).Height;
                int caoKhung = caoChu + (int)Math.Round((2 * 4 + 2 * 7 + 4) * k);
                int caoToiDa = caoManHinhToiDa - caoCoDinh - caoCacThe - y - (int)Math.Round(18 * k);
                caoToiDa = Math.Max(caoToiDa, (int)Math.Round(120 * k));
                _theVan = new TheVanBan(_noiDung, _fontNoiDung, k, vanBan) { Bounds = new Rectangle(le, y, rongKhoi, Math.Min(caoKhung, caoToiDa)) };
                _than.Controls.Add(_theVan);
                y += _theVan.Height + (coLuaChon ? (int)Math.Round(14 * k) : 0);
            }
            for (int i = 0; i < _cacThe.Count; i++)
            {
                var the = _cacThe[i];
                the.Bounds = new Rectangle(le, y, rongKhoi, bangDo[i]);
                int chiSo = i;
                if (chay != null) the.Chon += (_, _) => ChonThe(chiSo);   // chọn rồi bấm "Bắt đầu" mới chạy
                else the.Chon += (_, _) => Dong(chiSo);
                _than.Controls.Add(the);
                y += bangDo[i] + khe;
            }
            if (coLuaChon && chuTick != null)
            {
                y += (int)Math.Round(4 * k);
                _tick = new HopTich(chuTick) { Bounds = new Rectangle(le, y, rongKhoi, (int)Math.Round(30 * k)) };
                _than.Controls.Add(_tick);
                y += _tick.Height + khe;
            }
            y += (int)Math.Round(coLuaChon ? 8 * k : 18 * k);

            ClientSize = new Size(rongClient + 2, Math.Min(caoManHinhToiDa, dauTrang.Height + y + _chanTrang.Height + 2));
            Controls.Add(_than);
            Controls.Add(_chanTrang);
            Controls.Add(dauTrang);
            _than.BringToFront();

            CancelButton = _nutDong;
            if (_nutBatDau != null) AcceptButton = _nutBatDau;
            else if (!coLuaChon) AcceptButton = _nutDong;
            if (chay != null && _cacThe.Count > 0) ChonThe(0);
            Shown += (_, _) =>
            {
                if (_cacThe.Count > 0) _cacThe[0].Focus(); else _nutDong.Focus();
            };
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            _boGocBangDwm = BoGocCuaSo.BoBangDwm(this);
            if (!_boGocBangDwm) BoGocCuaSo.DatRegion(this, (int)Math.Round(12 * DeviceDpi / 96f));
        }

        private void ChonThe(int chiSo)
        {
            if (_dangChay) return;
            _chiSoChon = chiSo;
            for (int i = 0; i < _cacThe.Count; i++) _cacThe[i].DuocChon = i == chiSo;
        }

        /// <summary>Khóa hộp, chạy việc người dùng giao, rồi (nếu xong) đẩy thanh lên 100%, chờ 1 giây và tự đóng.</summary>
        private async Task BatDauChay(int chiSo)
        {
            if (_dangChay || _chay == null || chiSo < 0) return;
            _dangChay = true;
            for (int i = 0; i < _cacThe.Count; i++) _cacThe[i].Khoa(noiBat: i == chiSo);
            if (_tick != null) _tick.Enabled = false;
            _nutDong.Visible = false;
            if (_nutBatDau != null) _nutBatDau.Visible = false;
            DatTienTrinh(3, "Đang chuẩn bị...");
            bool xong = false;
            try { xong = await _chay(chiSo, _tick?.DaTich ?? false, this); }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Có sự cố xảy ra trong quá trình xử lý!" + Environment.NewLine + "Chi tiết: " + ex.Message,
                    "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            if (xong && _thanh != null)
            {
                DatTienTrinh(100, "Hoàn tất");
                await _thanh.ChoDayAsync();
                await Task.Delay(1000);
            }
            _dangChay = false;
            if (!IsDisposed) Dong(xong ? chiSo : -1);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (_dangChay) e.Cancel = true;   // đang xử lý dữ liệu: không cho đóng giữa chừng (Esc, Alt+F4)
            base.OnFormClosing(e);
        }

        private void SaoChepNoiDung(NutBoGoc nut)
        {
            try
            {
                Clipboard.SetText(_noiDung.ReplaceLineEndings());
                nut.Text = "Đã sao chép";
            }
            catch (System.Runtime.InteropServices.ExternalException)   // chương trình khác đang giữ bộ nhớ tạm
            {
                nut.Text = "Chưa chép được";
            }
        }

        private void Dong(int chiSo)
        {
            KetQua = chiSo;
            DialogResult = chiSo >= 0 ? DialogResult.OK : DialogResult.Cancel;
            Close();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _fontNoiDung.Dispose();
            base.Dispose(disposing);
        }
    }

    /// <summary>Khung văn bản: thẻ trắng bo góc; nội dung dài hơn khung thì có thanh cuộn.</summary>
    [DesignerCategory("Code")]
    internal sealed class TheVanBan : Panel
    {
        private readonly float _k;

        public TheVanBan(string noiDung, Font font, float k, VanBanLamNoi? vanBan = null)
        {
            _k = k;
            _vanBan = vanBan;
            BackColor = Module_GiaoDienXanhLa.Nen;
            DoubleBuffered = true;
            ResizeRedraw = true;
            int vien = (int)Math.Round(4 * k);
            var trong = new Panel { BackColor = Color.White, AutoScroll = true, Dock = DockStyle.Fill };
            // Chừa lề trong cho nhãn; nhãn rộng bằng vùng trong trừ thanh cuộn dự phòng
            Padding = new Padding(vien);
            Controls.Add(trong);
            _trong = trong;
            _noiDung = noiDung;
            _font = font;
            trong.Layout += (_, _) => DatNhan();
        }

        private readonly Panel _trong;
        private readonly string _noiDung;
        private readonly Font _font;
        private readonly VanBanLamNoi? _vanBan;
        private Label? _nhan;

        private void DatNhan()
        {
            int le = (int)Math.Round(14 * _k), leTren = (int)Math.Round(7 * _k);
            int rong = Math.Max(10, _trong.ClientSize.Width - 2 * le);
            if (_vanBan != null)
            {
                if (_vanBan.Parent == null) _trong.Controls.Add(_vanBan);
                var cuon = _trong.AutoScrollPosition;
                _vanBan.SetBounds(le + cuon.X, leTren + cuon.Y, rong, _vanBan.DoCao(rong));
                return;
            }
            var kt = TextRenderer.MeasureText(_noiDung, _font, new Size(rong, int.MaxValue), TextFormatFlags.WordBreak | TextFormatFlags.NoPadding);
            if (_nhan == null)
            {
                _nhan = new Label
                {
                    AutoSize = false,
                    Text = _noiDung,
                    Font = _font,
                    ForeColor = Module_GiaoDienCapKhoa.Chu,
                    BackColor = Color.White,
                    UseMnemonic = false
                };
                _trong.Controls.Add(_nhan);
            }
            _nhan.SetBounds(le, leTren, rong, kt.Height + (int)Math.Round(4 * _k));
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(Module_GiaoDienXanhLa.Nen);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using var duong = Module_GiaoDienCapKhoa.BoGoc(new RectangleF(0.5f, 0.5f, Width - 2, Height - 2), 10 * _k);
            using var but = new Pen(Module_GiaoDienXanhLa.Vien);
            g.FillPath(Brushes.White, duong);
            g.DrawPath(but, duong);
        }
    }

    /// <summary>
    /// Văn bản tự vẽ từng dòng, làm nổi dòng quan trọng:
    /// "1. Tên mục:" => xanh lá đậm; dòng bắt đầu bằng ⚠ / CẢNH BÁO / Lưu ý => đỏ đậm.
    /// </summary>
    [DesignerCategory("Code")]
    internal sealed class VanBanLamNoi : Control
    {
        private const TextFormatFlags CO_VE = TextFormatFlags.WordBreak | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix;
        private readonly string[] _cacDong;
        private readonly Font _fontThuong;
        private readonly Font _fontDam;

        public VanBanLamNoi(string noiDung, Font fontThuong)
        {
            _cacDong = noiDung.ReplaceLineEndings("\n").Split('\n');
            _fontThuong = fontThuong;
            _fontDam = new Font(Module_HeThong.TenFontHeThongDam, fontThuong.Size);
            BackColor = Color.White;
            TabStop = false;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                     | ControlStyles.ResizeRedraw, true);
            SetStyle(ControlStyles.Selectable, false);
        }

        private (Font Font, Color Mau) Kieu(string dong)
        {
            string s = dong.TrimStart(' ', '•', '-');
            if (s.StartsWith('⚠') || s.StartsWith("CẢNH BÁO", StringComparison.Ordinal)
                || s.StartsWith("Lưu ý", StringComparison.OrdinalIgnoreCase))
                return (_fontDam, Module_GiaoDienCapKhoa.Do);
            if (dong.Length > 2 && char.IsDigit(dong[0]) && dong[1] == '.' && dong.EndsWith(':'))
                return (_fontDam, Module_GiaoDienCapKhoa.XanhDam);
            return (_fontThuong, Module_GiaoDienCapKhoa.Chu);
        }

        private static int CaoDong(string dong, Font font, int rong)
            => TextRenderer.MeasureText(dong.Length == 0 ? " " : dong, font, new Size(rong, int.MaxValue), CO_VE).Height;

        public int DoCao(int rong) => _cacDong.Sum(d => CaoDong(d, Kieu(d).Font, rong));

        protected override void OnPaint(PaintEventArgs e)
        {
            int y = 0;
            foreach (string dong in _cacDong)
            {
                var (font, mau) = Kieu(dong);
                int cao = CaoDong(dong, font, Width);
                if (dong.Length > 0) TextRenderer.DrawText(e.Graphics, dong, font, new Rectangle(0, y, Width, cao), mau, CO_VE);
                y += cao;
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _fontDam.Dispose();
            base.Dispose(disposing);
        }
    }

    /// <summary>Thẻ một cách chọn: tiêu đề đậm, mô tả bên dưới, mũi tên bên phải; rê chuột / bàn phím đều có phản hồi.</summary>
    [DesignerCategory("Code")]
    internal sealed class TheLuaChon : Control
    {
        private readonly MucLuaChon _muc;
        private readonly Font _fontTieu = new(Module_HeThong.TenFontHeThongDam, 10.5F);
        private readonly Font _fontMoTa = new(Module_HeThong.TenFontHeThong, 9.25F);
        private bool _reChuot;
        private bool _dangNhan;
        private bool _khoa;
        private bool _noiBat;

        public event EventHandler? Chon;

        /// <summary>Khóa thẻ (không bấm được). <paramref name="noiBat"/> = thẻ đã được chọn: giữ viền xanh, các thẻ khác mờ đi.</summary>
        public void Khoa(bool noiBat)
        {
            _khoa = true;
            _noiBat = noiBat;
            _reChuot = false;
            _dangNhan = false;
            Cursor = Cursors.Default;
            TabStop = false;
            Invalidate();
        }

        private readonly bool _radio;
        private bool _duocChon;

        /// <summary>Chế độ chọn một (radio): thẻ được chọn có viền đậm + dấu tích tròn; chưa bấm "Bắt đầu" thì chưa làm gì.</summary>
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Visible)]
        public bool DuocChon
        {
            get => _duocChon;
            set { if (_duocChon == value) return; _duocChon = value; Invalidate(); }
        }

        public TheLuaChon(MucLuaChon muc, bool radio = false)
        {
            _muc = muc;
            _radio = radio;
            Cursor = Cursors.Hand;
            TabStop = true;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                     | ControlStyles.Selectable | ControlStyles.ResizeRedraw, true);
        }

        private const int LeTrong = 18, RongMuiTen = 28, LeDocTren = 13;

        /// <summary>Chiều cao thẻ (px thật) khi thẻ rộng <paramref name="rongThe"/> px.</summary>
        public int DoChieuCao(int rongThe)
        {
            float k = DeviceDpi / 96f;
            int rongChu = rongThe - (int)Math.Round((2 * LeTrong + RongMuiTen) * k);
            int cTieu = TextRenderer.MeasureText(_muc.Tieu, _fontTieu, new Size(rongChu, int.MaxValue), TextFormatFlags.WordBreak | TextFormatFlags.NoPadding).Height;
            int cMoTa = TextRenderer.MeasureText(_muc.MoTa, _fontMoTa, new Size(rongChu, int.MaxValue), TextFormatFlags.WordBreak | TextFormatFlags.NoPadding).Height;
            return cTieu + cMoTa + (int)Math.Round((2 * LeDocTren + 4) * k);
        }

        protected override bool IsInputKey(Keys keyData) => (keyData == Keys.Enter && !_radio) || keyData == Keys.Space || base.IsInputKey(keyData);

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (_khoa) { e.Handled = true; return; }
            if (e.KeyCode == Keys.Space || (e.KeyCode == Keys.Enter && !_radio)) { e.Handled = true; Chon?.Invoke(this, EventArgs.Empty); return; }
            base.OnKeyDown(e);
        }

        protected override void OnMouseEnter(EventArgs e) { _reChuot = !_khoa; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _reChuot = false; _dangNhan = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { if (_khoa) return; _dangNhan = true; Focus(); Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e)
        {
            if (_khoa) return;
            bool bamTrung = _dangNhan && ClientRectangle.Contains(e.Location) && e.Button == MouseButtons.Left;
            _dangNhan = false;
            Invalidate();
            base.OnMouseUp(e);
            if (bamTrung) Chon?.Invoke(this, EventArgs.Empty);
        }
        protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
        protected override void OnLostFocus(EventArgs e) { Invalidate(); base.OnLostFocus(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            float k = DeviceDpi / 96f;
            g.Clear(Parent?.BackColor ?? Module_GiaoDienXanhLa.Nen);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Color nhan = _muc.NguyHiem ? Module_GiaoDienCapKhoa.Do : Module_GiaoDienCapKhoa.Xanh;
            Color tieu = _muc.NguyHiem ? Module_GiaoDienCapKhoa.Do : Module_GiaoDienCapKhoa.XanhDam;
            bool noi = _reChuot || Focused || _duocChon;
            Color nen = _dangNhan ? (_muc.NguyHiem ? Color.FromArgb(254, 226, 226) : Color.FromArgb(187, 247, 208))
                : noi ? (_muc.NguyHiem ? Color.FromArgb(254, 242, 242) : Module_GiaoDienCapKhoa.XanhNhat)
                : Color.White;
            Color vien = noi || _dangNhan ? nhan : Module_GiaoDienXanhLa.Vien;
            if (_khoa)
            {
                // Đang chạy: thẻ được chọn nổi bật, thẻ còn lại mờ đi
                nen = _noiBat ? Module_GiaoDienCapKhoa.XanhNhat : Color.FromArgb(246, 248, 247);
                vien = _noiBat ? nhan : Module_GiaoDienXanhLa.Vien;
                if (!_noiBat) { tieu = Color.FromArgb(148, 163, 184); nhan = tieu; }
            }
            var khung = new RectangleF(1, 1, Width - 3, Height - 3);
            using (var duong = Module_GiaoDienCapKhoa.BoGoc(khung, 10 * k))
            using (var to = new SolidBrush(nen))
            using (var but = new Pen(vien, (noi ? 1.6f : 1f) * k))
            {
                g.FillPath(to, duong);
                g.DrawPath(but, duong);
            }
            int le = (int)Math.Round(LeTrong * k);
            int rongChu = Width - (int)Math.Round((2 * LeTrong + RongMuiTen) * k);
            int y = (int)Math.Round(LeDocTren * k);
            var cTieu = TextRenderer.MeasureText(_muc.Tieu, _fontTieu, new Size(rongChu, int.MaxValue), TextFormatFlags.WordBreak | TextFormatFlags.NoPadding);
            TextRenderer.DrawText(g, _muc.Tieu, _fontTieu, new Rectangle(le, y, rongChu, cTieu.Height), tieu,
                TextFormatFlags.WordBreak | TextFormatFlags.NoPadding);
            y += cTieu.Height + (int)Math.Round(4 * k);
            TextRenderer.DrawText(g, _muc.MoTa, _fontMoTa, new Rectangle(le, y, rongChu, Height - y),
                _khoa && !_noiBat ? Color.FromArgb(170, 180, 192) : Module_GiaoDienCapKhoa.ChuPhu,
                TextFormatFlags.WordBreak | TextFormatFlags.NoPadding);
            float cx = Width - (LeTrong + 4) * k, cy = Height / 2f, s = 5 * k;
            if (_radio)
            {
                float r = 9 * k;
                Color mauVong = _duocChon || (_khoa && _noiBat) ? nhan : Color.FromArgb(148, 163, 184);
                using (var vong = new Pen(mauVong, 1.8f * k))
                    g.DrawEllipse(vong, cx - r, cy - r, 2 * r, 2 * r);
                if (_duocChon || (_khoa && _noiBat))
                {
                    using var cham = new SolidBrush(nhan);
                    g.FillEllipse(cham, cx - r * 0.55f, cy - r * 0.55f, r * 1.1f, r * 1.1f);
                }
                return;
            }
            // Mũi tên bên phải
            using var butTen = new Pen(nhan, 2f * k) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
            g.DrawLines(butTen, new[] { new PointF(cx - s * 0.6f, cy - s), new PointF(cx + s * 0.4f, cy), new PointF(cx - s * 0.6f, cy + s) });
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) { _fontTieu.Dispose(); _fontMoTa.Dispose(); }
            base.Dispose(disposing);
        }
    }

    /// <summary>Ô tích bo góc tông xanh lá, bấm hoặc phím cách để đổi; mặc định KHÔNG tích.</summary>
    [DesignerCategory("Code")]
    internal sealed class HopTich : Control
    {
        private readonly string _chu;
        private readonly Font _font = new(Module_HeThong.TenFontHeThong, 10F);
        private bool _reChuot;

        public bool DaTich { get; private set; }

        public HopTich(string chu)
        {
            _chu = chu;
            Cursor = Cursors.Hand;
            TabStop = true;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                     | ControlStyles.Selectable | ControlStyles.ResizeRedraw, true);
        }

        private void Doi() { if (!Enabled) return; DaTich = !DaTich; Invalidate(); }

        protected override bool IsInputKey(Keys keyData) => keyData == Keys.Space || base.IsInputKey(keyData);
        protected override void OnKeyDown(KeyEventArgs e) { if (e.KeyCode == Keys.Space) { e.Handled = true; Doi(); return; } base.OnKeyDown(e); }
        protected override void OnMouseEnter(EventArgs e) { _reChuot = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _reChuot = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (e.Button == MouseButtons.Left && ClientRectangle.Contains(e.Location)) { Focus(); Doi(); }
        }
        protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
        protected override void OnLostFocus(EventArgs e) { Invalidate(); base.OnLostFocus(e); }
        protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            float k = DeviceDpi / 96f;
            g.Clear(Parent?.BackColor ?? Module_GiaoDienXanhLa.Nen);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            float o = 20 * k;
            var hop = new RectangleF(2 * k, (Height - o) / 2, o, o);
            Color xanh = Enabled ? Module_GiaoDienCapKhoa.Xanh : Color.FromArgb(148, 163, 184);
            using (var duong = Module_GiaoDienCapKhoa.BoGoc(hop, 5 * k))
            {
                using var to = new SolidBrush(DaTich ? xanh : Color.White);
                using var but = new Pen(_reChuot || Focused ? xanh : Color.FromArgb(148, 163, 184), 1.6f * k);
                g.FillPath(to, duong);
                g.DrawPath(but, duong);
            }
            if (DaTich)
            {
                using var but = new Pen(Color.White, 2.2f * k) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
                g.DrawLines(but, new[]
                {
                    new PointF(hop.X + o * 0.24f, hop.Y + o * 0.54f),
                    new PointF(hop.X + o * 0.43f, hop.Y + o * 0.72f),
                    new PointF(hop.X + o * 0.78f, hop.Y + o * 0.30f)
                });
            }
            var vung = new Rectangle((int)(hop.Right + 10 * k), 0, Width - (int)(hop.Right + 10 * k), Height);
            TextRenderer.DrawText(g, _chu, _font, vung, Enabled ? Module_GiaoDienCapKhoa.Chu : Color.FromArgb(148, 163, 184),
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _font.Dispose();
            base.Dispose(disposing);
        }
    }

    /// <summary>Thanh tiến trình 3D xanh dương → tím, có chữ %. Giá trị hiển thị chạy mượt tới mức tiêu (không nhảy cóc).</summary>
    [DesignerCategory("Code")]
    internal sealed class ThanhTienTrinh3D : Control
    {
        private readonly System.Windows.Forms.Timer _nhip = new() { Interval = Module_CauHinhMay.NhipKhungHinhMs };
        private readonly Font _font = new(Module_HeThong.TenFontHeThongDam, 9.5F);
        private float _hien;
        private int _mucTieu;
        private long _mocNhip;   // Stopwatch timestamp của nhịp trước

        /// <summary>Bước cũ tính cho mỗi nhịp ~31,25 ms (Interval 16 bị làm tròn 2 nhịp đồng hồ hệ thống): giữ nguyên tốc độ cảm nhận.</summary>
        private const float NhipChuanMs = 31.25f;

        public ThanhTienTrinh3D()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                     | ControlStyles.ResizeRedraw, true);
            _nhip.Tick += (_, _) =>
            {
                if (_hien >= _mucTieu) { _nhip.Stop(); return; }
                // Tính theo thời gian thật (không theo số nhịp): nhịp nhanh/chậm hay UI bận thì tốc độ thanh vẫn như nhau
                long bay = System.Diagnostics.Stopwatch.GetTimestamp();
                float dt = Math.Clamp((float)((bay - _mocNhip) * 1000.0 / System.Diagnostics.Stopwatch.Frequency), 1f, 100f);
                _mocNhip = bay;
                float k = dt / NhipChuanMs;
                float buoc = Math.Max(0.35f * k, (_mucTieu - _hien) * (1f - MathF.Pow(0.92f, k)));
                _hien = Math.Min(_mucTieu, _hien + buoc);
                Invalidate();
            };
        }

        /// <summary>Chỉ tiến, không lùi.</summary>
        public void DatMucTieu(int phanTram)
        {
            _mucTieu = Math.Max(_mucTieu, Math.Clamp(phanTram, 0, 100));
            if (!_nhip.Enabled)
            {
                _mocNhip = System.Diagnostics.Stopwatch.GetTimestamp();
                _nhip.Start();
            }
        }

        /// <summary>Chờ tới khi thanh vẽ xong tới 100%.</summary>
        public async Task ChoDayAsync()
        {
            while (_hien < 100 && !IsDisposed) await Task.Delay(20);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            float k = DeviceDpi / 96f;
            g.Clear(Parent?.BackColor ?? Module_GiaoDienXanhLa.Nen);
            if (Width < 60 || Height < 8) return;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            // Chữ % ở đầu bên phải; thanh mỏng nằm giữa theo chiều dọc, chiếm phần còn lại bên trái
            string chu = ((int)Math.Round(_hien)).ToString() + "%";
            int rongChu = TextRenderer.MeasureText("100%", _font, Size.Empty, TextFormatFlags.NoPadding).Width + (int)(8 * k);
            TextRenderer.DrawText(g, chu, _font, new Rectangle(Width - rongChu, 0, rongChu, Height), Color.FromArgb(91, 33, 182),
                TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            float cao = Math.Min(Height - 2, 12 * k);
            var rong = new RectangleF(0.5f, (Height - cao) / 2f, Width - rongChu - 8 * k, cao);
            float bk = rong.Height / 2f;
            // Rãnh: lõm xuống (tối ở trên, sáng ở dưới) + viền
            using (var duong = Module_GiaoDienCapKhoa.BoGoc(rong, bk))
            {
                using var nenRanh = new LinearGradientBrush(rong, Color.FromArgb(203, 213, 225), Color.FromArgb(241, 245, 249), 90f);
                g.FillPath(nenRanh, duong);
                using var vien = new Pen(Color.FromArgb(148, 163, 184), 1f);
                g.DrawPath(vien, duong);
            }
            float dai = (rong.Width - 3) * Math.Clamp(_hien, 0, 100) / 100f;
            if (dai >= 2)
            {
                var vungDay = new RectangleF(rong.X + 1.5f, rong.Y + 1.5f, Math.Max(dai, rong.Height - 3), rong.Height - 3);
                using var duongDay = Module_GiaoDienCapKhoa.BoGoc(vungDay, vungDay.Height / 2f);
                // Đầu trái tím, đầu phải xanh lá (màu trải theo cả rãnh nên chạy tới đâu lộ màu tới đó)
                var khungMau = new RectangleF(rong.X + 1.5f, rong.Y, Math.Max(rong.Width - 3, 2), rong.Height);
                using (var mau = new LinearGradientBrush(khungMau, Color.FromArgb(124, 58, 237), Color.FromArgb(34, 197, 94), 0f))
                    g.FillPath(mau, duongDay);
                var oldClip = g.Clip;
                g.SetClip(duongDay, CombineMode.Intersect);
                // Mặt bóng nửa trên (nổi khối) và bóng đổ cạnh dưới
                var nuaTren = new RectangleF(vungDay.X, vungDay.Y, vungDay.Width, vungDay.Height * 0.52f);
                using (var bong = new LinearGradientBrush(nuaTren, Color.FromArgb(150, 255, 255, 255), Color.FromArgb(15, 255, 255, 255), 90f))
                    g.FillRectangle(bong, nuaTren);
                var nuaDuoi = new RectangleF(vungDay.X, vungDay.Y + vungDay.Height * 0.62f, vungDay.Width, vungDay.Height * 0.38f);
                using (var toi = new LinearGradientBrush(nuaDuoi, Color.FromArgb(0, 30, 27, 75), Color.FromArgb(80, 30, 27, 75), 90f))
                    g.FillRectangle(toi, nuaDuoi);
                g.Clip = oldClip;
                using var vienDay = new Pen(Color.FromArgb(90, 55, 48, 163), 1f);
                g.DrawPath(vienDay, duongDay);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) { _nhip.Dispose(); _font.Dispose(); }
            base.Dispose(disposing);
        }
    }
}
