///Phiên bản 1
///TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026
using Krypton.Toolkit;
using Microsoft.Data.Sqlite;
using System.Data;
using System.Diagnostics;
using System.Globalization;
namespace PhanMemThiDua2026
{
    //TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026
    public partial class Form5_3_BaNhat_SoVang : Form
    {
        // ===================== HẰNG / TÀI NGUYÊN DÙNG CHUNG =====================
        private const int GioiHanHienThiThanhTich = 25;   // lưới chỉ hiện 25 ký tự đầu của "Thành tích"
        private const float RichText_MinFontSize = 7f;    // giới hạn + bước đổi cỡ chữ ô "Thành tích" (giống Form5_2_BaNhat_QuanLy)
        private const float RichText_MaxFontSize = 30f;
        private const float RichText_FontStep = 1f;
        // Font tạo 1 lần cho cả chương trình (không rò rỉ GDI handle theo mỗi lần mở form)
        private static readonly Font _fontRegular9 = new Font(Module_HeThong.TenFontHeThong, 9F, FontStyle.Regular);
        private static readonly Font _fontBold9 = new Font(Module_HeThong.TenFontHeThong, 9F, FontStyle.Bold);
        // Tìm PropertyInfo 1 lần (reflection khá tốn nếu gọi lặp lại)
        private static readonly System.Reflection.PropertyInfo? _pDoubleBuffered =
            typeof(Control).GetProperty("DoubleBuffered", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
        // Các cột được phép sửa trên form (SoHieu, PhanLoai chỉ-đọc nên KHÔNG ghi lại, tránh mã hóa lại làm lệch khóa so khớp)
        private static readonly string[] CotSua =
        {
            "HoVaTen", "NamSinh", "QueQuan", "NgayVaoCAND", "CapBac", "ChucVu", "DonVi",
            "GhiChu", "ThanhTich", "ThongBaoTrungDoan", "SoTTTrongSo", "ThangCongNhan"
        };
        // Đường dẫn CSDL luôn đọc mới từ module dẫn đường (không chụp cứng lúc dựng form)
        private static string DuongDanDb => Module_DanduongGPS.DuongDanCSDL2;
        // Tên bảng theo phiên bản phần mềm: chỉ có 2 giá trị cố định => không thể bị chèn SQL.
        // LayPhienBanPhanMem() mở SQLite + giải mã nên chỉ gọi 1 lần cho mỗi lượt nạp, không gọi lại ở mỗi lần đọc.
        private string? _bangSoVang;
        private string TenBangHienTai => _bangSoVang ??= ChonBangSoVang();
        private static string ChonBangSoVang()
        {
            return Module_CheDoDoiTuong.SoVangBaNhat((Module_TaiKhoan.LayPhienBanPhanMem() ?? "").LayCheDo());
        }
        private bool _daKhoiTaoToolTip;
        private bool _daCauHinhGrid;
        private int _cotThanhTich = -1;
        private KryptonButton kryptonButton2_GiamCoChuRichText = null!;   // tạo bằng code (không sửa Designer)
        private KryptonButton kryptonButton2_TangCoChuRichText = null!;
        private Font? _fontRichTuTao;
        private CancellationTokenSource? _ctsLoad;
        // ===================== KHỞI TẠO =====================
        public Form5_3_BaNhat_SoVang()
        {
            InitializeComponent();
            TaoNutCoChu();   // trước biểu tượng + module giao diện: được định kiểu và hiệu chỉnh DPI cùng các nút khác
            Module_BieuTuongNut.ApDung(this);   // biểu tượng nút: Hiện đại = tự vẽ, Cổ điển = ảnh gốc nhúng trong exe
            // Mọi chỉnh sửa giao diện sau InitializeComponent gom vào 1 lượt tạm dừng bố cục cả cây => dàn trang đúng 1 lần
            Module_TamDungBoCuc.ChayKhongDanTrang(this, () =>
            {
                TaoBoLocGhiChu();   // trước module giao diện: module định cột + bo tròn cả combo này
                // Designer add statusStrip1 trước tableLayoutPanel1 (Dock = Fill) nên bảng bị thanh trạng thái đè mất ~26px đáy.
                // Đưa vùng Fill lên trước để WinForms dock thanh trạng thái trước, bảng chiếm phần còn lại.
                tableLayoutPanel1.BringToFront();
                Module_GiaoDien_5_2_3_BaNhat_QuanLyVaSoVang.GanChuMoTimKiem(kryptonTextBox1_TimKiemTheoTen, Module_HeThong.Nhap_Tim_Kiem);   // chữ mờ gốc Windows: rê chuột không giật
                Module_GiaoDien_5_2_3_BaNhat_QuanLyVaSoVang.ApDung(this);
                Module_HeThong.BocBoTronGiaoDien(richTextBox1_ThanhTich);
                Module_GiaoDien_5_2_3_BaNhat_QuanLyVaSoVang.XepBoCucGon(this, 34, 36F, 32F, 32F);   // 5 hàng ô
                foreach (var b in new[] { kryptonButton2_GiamCoChuRichText, kryptonButton2_TangCoChuRichText })
                    Module_BieuTuongNut.TuCoGianBieuTuong(b);   // vẽ biểu tượng chữ nhỏ / chữ to theo tên nút
            });
            Shown += Form5_3_BaNhat_SoVang_Shown;
            Disposed += (s, e) => GiaiPhongTaiNguyen();
            // Bộ lọc: gõ tên thì lọc trễ 150ms (gõ nhanh không giật), đổi đơn vị / ghi chú thì lọc ngay.
            // Mỗi sự kiện chỉ gắn đúng 1 lần ở đây (không gắn lại trong các nút làm mới).
            kryptonTextBox1_TimKiemTheoTen.TextChanged += TimKiemTheoTen_TextChanged;
            comboBox_TimKiemDonVi.SelectedIndexChanged += ComboLoc_SelectedIndexChanged;
            comboBox_LocGhiChu.SelectedIndexChanged += ComboLoc_SelectedIndexChanged;
            // Hiện/ẩn nút Lưu, Xóa theo việc đã chọn người hay chưa
            kryptonTextBox1_SoHieu.TextChanged += (s, e) => CapNhatTrangThaiNut();
            kryptonTextBox1_HoVaTen.TextChanged += (s, e) => CapNhatTrangThaiNut();
            // Hai nút cỡ chữ chỉ hiện khi ô Thành tích có nội dung
            richTextBox1_ThanhTich.TextChanged += (s, e) => KiemTraHienThiNutCoChu();
            // Sự kiện của lưới: gắn 1 lần
            kryptonDataGridView1.CellFormatting += kryptonDataGridView1_CellFormatting;
            kryptonDataGridView1.CellMouseClick += kryptonDataGridView1_CellMouseClick;
            kryptonDataGridView1.CellClick += kryptonDataGridView1_CellClick;
            // Kéo thả tệp Excel vào trang = "Nhập dữ liệu gốc (Tệp excel)" (vẫn hỏi xác minh quản trị như menu)
            _manHinhTrong = new ManHinhChuaCoDuLieu(splitContainer1.Panel2, contextMenuStrip1);
            Module_KeoThaExcel.Gan(this, "để nạp dữ liệu Sổ vàng Ba nhất (.xlsx, .xlsm)",
                () => Visible && !_dangNapExcel, async tep => await NhapTuTepExcelAsync(tep));
        }
        private readonly ManHinhChuaCoDuLieu _manHinhTrong;
        private bool _dangNapExcel;
        // ===================== CỠ CHỮ Ô THÀNH TÍCH =====================
        private void TaoNutCoChu()
        {
            KryptonButton Tao(string ten, int viTri, float buoc)
            {
                var b = new KryptonButton { Name = ten, Size = new Size(38, 30), TabIndex = viTri, Visible = false };
                b.Values.Text = "";
                b.Values.Image = new Bitmap(1, 1);   // ảnh tạm: TuCoGianBieuTuong vẽ đè biểu tượng đúng cỡ
                b.Click += (s, e) => ThayDoiCoChuRichText(buoc);
                tableLayoutPanel9.Controls.Add(b);
                return b;
            }
            kryptonButton2_GiamCoChuRichText = Tao("kryptonButton2_GiamCoChuRichText", 0, -RichText_FontStep);
            kryptonButton2_TangCoChuRichText = Tao("kryptonButton2_TangCoChuRichText", 1, RichText_FontStep);
        }
        private void KiemTraHienThiNutCoChu()
        {
            // Có nội dung (bỏ qua khoảng trắng/xuống dòng thừa) thì mới hiện 2 nút cỡ chữ
            bool coNoiDung = richTextBox1_ThanhTich.TextLength > 0 && !string.IsNullOrWhiteSpace(richTextBox1_ThanhTich.Text);
            kryptonButton2_GiamCoChuRichText.Visible = coNoiDung;
            kryptonButton2_TangCoChuRichText.Visible = coNoiDung;
        }
        private void ThayDoiCoChuRichText(float delta)
        {
            float coMoi = Math.Clamp(richTextBox1_ThanhTich.Font.Size + delta, RichText_MinFontSize, RichText_MaxFontSize);
            if (!DatCoChuRichText(coMoi)) return;
            richTextBox1_ThanhTich.Focus();
            Module_CoChuVanBan.Ghi(Module_CoChuVanBan.KhoaSoVangBaNhat, coMoi);
        }
        /// <summary>Lấy lại cỡ chữ người dùng đã chỉnh lần trước (lưu ở csdl2, bảng CoChuVanBan_HeThong).</summary>
        private void ApDungCoChuDaLuu()
        {
            float? coChu = Module_CoChuVanBan.Doc(Module_CoChuVanBan.KhoaSoVangBaNhat, RichText_MinFontSize, RichText_MaxFontSize);
            if (coChu != null) DatCoChuRichText(coChu.Value);
        }
        private bool DatCoChuRichText(float coChu)
        {
            Font hienTai = richTextBox1_ThanhTich.Font;
            if (Math.Abs(coChu - hienTai.Size) < 0.01f) return false;   // không tạo Font mới nếu không đổi
            var fontMoi = new Font(hienTai.FontFamily, coChu, hienTai.Style, GraphicsUnit.Point);
            var fontCu = _fontRichTuTao;
            richTextBox1_ThanhTich.Font = fontMoi;
            _fontRichTuTao = fontMoi;
            fontCu?.Dispose();    // chỉ giải phóng Font do chính hàm này tạo (Font của Designer có thể đang dùng chung)
            return true;
        }
        private void GiaiPhongTaiNguyen()
        {
            try
            {
                _timerLoc?.Stop();
                _timerLoc?.Dispose();
                _timerLoc = null;
                _ctsLoad?.Cancel();
                _ctsLoad?.Dispose();
                _ctsLoad = null;
                _fontRichTuTao?.Dispose();
                _fontRichTuTao = null;
            }
            catch { /* dọn dẹp best-effort */ }
        }
        /// <summary>true sau khi lưới đã nạp xong dữ liệu thật ít nhất 1 lần (Form5_1_BaNhat_Vo dựa vào đây để biết có cần nạp hay không).</summary>
        public bool DaLoadDuLieu { get; private set; }
        private bool _daChuanBiGiaoDien;
        /// <summary>
        /// Dựng sẵn phần giao diện KHÔNG cần dữ liệu (ô chỉ-đọc, cột + style lưới, menu chuột phải, tooltip).
        /// Form5_1_BaNhat_Vo gọi lúc form còn ẩn (dựng sẵn từng phần lúc rảnh) -> lúc Show thật chỉ còn bố cục. Gọi nhiều lần an toàn.
        /// </summary>
        public void ChuanBiGiaoDienTruoc()
        {
            if (_daChuanBiGiaoDien || IsDisposed) return;
            _daChuanBiGiaoDien = true;
            CauHinhKryptonTextBoxChiDoc(kryptonTextBox1_STT);
            CauHinhKryptonTextBoxChiDoc(kryptonTextBox1_SoHieu);
            CauHinhKryptonTextBoxChiDoc(kryptonTextBox1_PhanLoai);
            kryptonDataGridView1.ContextMenuStrip = contextMenuStrip1;
            kryptonDataGridView1.Dock = DockStyle.Fill;
            CauHinhGridMotLan();            // dựng cột + style 1 lần
            CapNhatTrangThaiNut();
            Module_MenuChuotPhai.TichHopGiaoDien(contextMenuStrip1);
            InitToolTips();
            ApDungCoChuDaLuu();
        }
        private void Form5_3_BaNhat_SoVang_Load(object? sender, EventArgs e)
        {
            try
            {
                ChuanBiGiaoDienTruoc();
                // KHÔNG nạp dữ liệu ở đây: Form5_1_BaNhat_Vo lo việc đó (nền, sau khi trang đã hiện)
            }
            catch (Exception ex) { Debug.WriteLine("[Form5_3_BaNhat_SoVang.Load] " + ex); }
        }
        private void Form5_3_BaNhat_SoVang_Shown(object? sender, EventArgs e) => kryptonTextBox1_TimKiemTheoTen.Focus();
        // ===================== TIỆN ÍCH CSDL =====================
        // Pooling=false: đóng kết nối là nhả hẳn tệp .db (không làm kẹt sao lưu/khôi phục), giống Module_BaNhat.
        private static SqliteConnection MoKetNoi(bool chiDoc)
            => Module_KetNoiCSDL.MoKetNoi(DuongDanDb, chiDoc: chiDoc, khongTaoMoi: !chiDoc, pooling: false);
        private static string SafeGiaiMa(string? cipherText)
        {
            if (string.IsNullOrWhiteSpace(cipherText)) return "";
            try { return Module_BaoMatAES.GiaiMa(cipherText).Trim(); }
            catch { return "[Lỗi giải mã]"; }
        }
        // Sổ vàng đổi chỉ ảnh hưởng cột "Tình trạng" của Form5_2_BaNhat_QuanLy (CSDL đã được CapNhatTinhTrangSoVangAsync cập nhật) -> báo nhẹ:
        // lần quay lại Form5_2_BaNhat_QuanLy chỉ vá đúng cột đó, không đồng bộ + đọc lại + bind lại cả bảng.
        private static void BaoVoBaNhatCanNapLai()
            => Application.OpenForms.OfType<Form5_1_BaNhat_Vo>().FirstOrDefault()?.DanhDauCanLamMoiTinhTrang42();
        // ===================== LƯỚI =====================
        private void CauHinhGridMotLan()
        {
            if (_daCauHinhGrid) return;
            var g = kryptonDataGridView1;
            _pDoubleBuffered?.SetValue(g, true, null);
            g.AutoGenerateColumns = false;
            g.AllowUserToAddRows = false; g.AllowUserToDeleteRows = false;
            g.AllowUserToResizeRows = false; g.AllowUserToOrderColumns = false;
            g.RowHeadersVisible = false; g.ReadOnly = true; g.MultiSelect = false;
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            g.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            g.GridStyles.Style = Krypton.Toolkit.DataGridViewStyle.List;
            g.RowTemplate.Height = 28;
            g.ColumnHeadersHeight = 50;
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            g.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            g.StateCommon.HeaderColumn.Content.Font = _fontBold9;
            g.StateCommon.DataCell.Content.Font = _fontRegular9;
            g.StateCommon.DataCell.Border.Color1 = Color.FromArgb(224, 224, 224);
            g.StateCommon.DataCell.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.All;
            g.StateCommon.DataCell.Border.Width = 1;
            g.StateSelected.DataCell.Back.Color1 = Color.FromArgb(232, 244, 253);
            g.StateSelected.DataCell.Content.Color1 = Color.FromArgb(0, 102, 204);
            var giua = DataGridViewContentAlignment.MiddleCenter;
            var trai = DataGridViewContentAlignment.MiddleLeft;
            // Tinh chỉnh tỷ trọng lần cuối dựa trên ảnh thực tế:
            g.Columns.AddRange(
                Cot("ID", "ID", 30, giua, hien: false),
                Cot("STT", "STT", 35, giua),                 // Giữ gọn gàng
                Cot("HoVaTen", Module_HeThong.TieuDeCot.HoVaTen, 190, trai),       // Đủ thoáng cho tên dài
                Cot("SoHieu", Module_HeThong.TieuDeCot.SoHieu, 70, giua),
                Cot("NamSinh", Module_HeThong.TieuDeCot.NamSinh, 60, giua),
                Cot("QueQuan", Module_HeThong.TieuDeCot.QueQuan, 105, trai),       // Thu gọn bớt vì đang dư khoảng trống
                Cot("NgayVaoCAND", Module_HeThong.TieuDeCot.VaoCAND, 75, giua),
                Cot("CapBac", Module_HeThong.TieuDeCot.CapBac, 60, giua),          // Thu gọn vì cấp bậc ngắn (H1, U2...)
                Cot("ChucVu", Module_HeThong.TieuDeCot.ChucVu, 85, trai),
                Cot("DonVi", Module_HeThong.TieuDeCot.DonVi, 70, giua),
                Cot("PhanLoai", Module_HeThong.TieuDeCot.PhanLoai, 70, giua, hien: false),
                Cot("GhiChu", Module_HeThong.TieuDeCot.GhiChu, 75, trai),          // Thu gọn bớt
                Cot("ThanhTich", "Thành tích", 150, trai),   // thu nhỏ: lưới chỉ hiện 25 ký tự đầu, nhường chỗ cho "Thông báo E"
                Cot("ThongBaoTrungDoan", "Thông báo E", 110, giua, minW: 105), // đủ rộng để tiêu đề không rớt dòng
                Cot("SoTTTrongSo", "Số vào sổ", 70, giua),
                Cot("ThangCongNhan", "Tháng vào sổ", 85, giua));
            _cotThanhTich = g.Columns["ThanhTich"]!.Index;
            _daCauHinhGrid = true;
        }
        // Tạo THẲNG cột Krypton: cột thường bị KryptonDataGridView gỡ + chèn lại từng cột ở mỗi lần gán DataSource
        // (AutoGenerateKryptonColumns) - tốn công và từng làm lưới Form5_2_BaNhat_QuanLy mất cột (xem Form5_2_BaNhat_QuanLy.Cot).
        private static Krypton.Toolkit.KryptonDataGridViewTextBoxColumn Cot(string ten, string tieuDe, int rong,
            DataGridViewContentAlignment canh, bool hien = true, bool fill = true, int minW = 40)
        {
            var c = new Krypton.Toolkit.KryptonDataGridViewTextBoxColumn
            {
                Name = ten,
                DataPropertyName = ten,
                HeaderText = tieuDe,
                SortMode = DataGridViewColumnSortMode.NotSortable,
                ReadOnly = true,
                Visible = hien
            };
            c.DefaultCellStyle.Alignment = canh;
            if (fill) { c.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill; c.FillWeight = rong; c.MinimumWidth = minW; }
            else { c.AutoSizeMode = DataGridViewAutoSizeColumnMode.None; c.Width = rong; }
            return c;
        }
        private void kryptonDataGridView1_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != _cotThanhTich) return;
            if (e.Value is string s && s.Length > GioiHanHienThiThanhTich)
            {
                e.Value = s.Substring(0, GioiHanHienThiThanhTich) + " ...";
                e.FormattingApplied = true;
            }
        }
        private static DataTable TaoSchemaSoVang()
        {
            var dt = new DataTable { Locale = CultureInfo.InvariantCulture };
            dt.Columns.Add("ID", typeof(int));
            dt.Columns.Add("STT", typeof(int));
            foreach (var c in new[] { "HoVaTen", "SoHieu", "NamSinh", "QueQuan", "NgayVaoCAND", "CapBac", "ChucVu",
                                      "DonVi", "PhanLoai", "GhiChu", "ThanhTich", "ThongBaoTrungDoan", "SoTTTrongSo", "ThangCongNhan" })
                dt.Columns.Add(c, typeof(string));
            return dt;
        }
        // Đọc + giải mã ở luồng nền. Dòng đệm của CSDL (ID = -1) không phải người thật nên bỏ qua (khớp cách Module_BaNhat xử lý).
        private static DataTable DocSoVang(string tenBang, CancellationToken token)
        {
            var dt = TaoSchemaSoVang();
            using var cn = MoKetNoi(true);
            using var cmd = cn.CreateCommand();
            cmd.CommandText = $@"SELECT ID, HoVaTen, SoHieu, NamSinh, QueQuan, NgayVaoCAND, CapBac, ChucVu, DonVi,
                                        PhanLoai, GhiChu, ThanhTich, ThongBaoTrungDoan, SoTTTrongSo, ThangCongNhan
                                 FROM [{tenBang}] WHERE ID <> -1 ORDER BY STT ASC, ID ASC";
            using var r = cmd.ExecuteReader();
            var buf = new object[16];
            int stt = 1;
            dt.BeginLoadData();
            try
            {
                while (r.Read())
                {
                    token.ThrowIfCancellationRequested();
                    buf[0] = r.GetInt32(0);
                    buf[1] = stt++;                       // STT hiển thị = thứ tự trong danh sách
                    for (int i = 1; i < 15; i++)
                        buf[i + 1] = r.IsDBNull(i) ? "" : SafeGiaiMa(r.GetString(i));
                    dt.Rows.Add(buf);
                }
            }
            finally { dt.EndLoadData(); }
            ChuanBiCotLoc(dt);   // cột ẩn phục vụ bộ lọc (dựng ở luồng nền, trước khi gắn lưới)
            return dt;
        }
        /// <summary>Nạp lại lưới. Lần gọi mới hơn sẽ hủy lần cũ nên chỉ có kết quả mới nhất được ghi vào lưới.</summary>
        public async Task LoadDuLieuSoVangBaNhatAsync() => await NapLuoiAsync();
        private int _phienBanDaNap;
        /// <summary>Sổ vàng vừa được ghi từ ngoài trang này (nhập Excel ở Form2_2_PhanLoai_DanhSach) -> cần nạp lại.</summary>
        public bool DuLieuDaCu => _phienBanDaNap != Module_DongBoThongTinCBCS.PhienBanBaNhat;
        private async Task<bool> NapLuoiAsync()
        {
            string db = DuongDanDb;
            if (string.IsNullOrWhiteSpace(db) || !File.Exists(db)) return false;
            var cu = _ctsLoad;
            var cts = _ctsLoad = new CancellationTokenSource();
            cu?.Cancel();
            cu?.Dispose();
            var token = cts.Token;
            try
            {
                CauHinhGridMotLan();
                int phienBanNguon = Module_DongBoThongTinCBCS.PhienBanBaNhat;   // chụp TRƯỚC khi đọc
                // Đọc phiên bản + CSDL + giải mã AES: toàn bộ ở luồng nền, UI không bị chặn
                var (bang, dt) = await Task.Run(() =>
                {
                    string b = ChonBangSoVang();
                    return (b, DocSoVang(b, token));
                }, token);
                token.ThrowIfCancellationRequested();
                if (IsDisposed || kryptonDataGridView1.IsDisposed) return false;
                _bangSoVang = bang;
                var g = kryptonDataGridView1;
                TatVe(g);
                try { g.DataSource = dt; }
                finally { BatVe(g); }
                _manHinhTrong.CapNhat(Module_KeoThaExcel.BangTrong(dt),
                    Module_KeoThaExcel.NoiDungChuaCoDuLieu("Sổ vàng Ba nhất", toolStripMenuItem4_NhapDataVaoCSDL.Text ?? ""));
                LamMoiBoLocSauKhiDoiDuLieu();
                _phienBanDaNap = phienBanNguon;
                DaLoadDuLieu = true;
                return true;
            }
            catch (OperationCanceledException) { return false; }   // có lần nạp mới hơn -> bỏ qua im lặng
            catch (Exception ex)
            {
                Debug.WriteLine("Lỗi nạp bảng Sổ vàng: " + ex);
                return false;
            }
        }
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern int SendMessage(IntPtr h, int msg, int w, int l);
        private static void TatVe(Control c) { if (c.IsHandleCreated) SendMessage(c.Handle, 0x000B, 0, 0); }
        private static void BatVe(Control c) { if (c.IsHandleCreated) { SendMessage(c.Handle, 0x000B, 1, 0); c.Invalidate(true); } }
        private static DataRow? TimDong(DataTable dt, int id)
        {
            foreach (DataRow r in dt.Rows)
                if (r["ID"] is int v && v == id) return r;
            return null;
        }
        // ===================== Ô NHẬP / CHỌN DÒNG =====================
        private void CauHinhKryptonTextBoxChiDoc(KryptonTextBox textBox)
        {
            if (textBox == null || textBox.IsDisposed) return;
            textBox.ReadOnly = true;
            textBox.StateCommon.Back.Color1 = Color.LightGreen;
            textBox.StateCommon.Content.Color1 = Color.DarkGreen;
            textBox.StateCommon.Content.Font = _fontRegular9;
        }
        private void kryptonDataGridView1_CellMouseClick(object? sender, DataGridViewCellMouseEventArgs e)
        {
            // Chỉ xử lý chuột phải vào một dòng hợp lệ (chuột trái đã có CellClick)
            if (e.Button != MouseButtons.Right || e.RowIndex < 0) return;
            var g = kryptonDataGridView1;
            if (e.RowIndex >= g.Rows.Count) return;
            try
            {
                g.ClearSelection();
                g.Rows[e.RowIndex].Selected = true;
                if (e.ColumnIndex >= 0 && g.Columns[e.ColumnIndex].Visible)
                    g.CurrentCell = g.Rows[e.RowIndex].Cells[e.ColumnIndex];
            }
            catch (Exception ex) { Debug.WriteLine("[CellMouseClick] " + ex.Message); }
            FillDataToControls(g.Rows[e.RowIndex]);
        }
        private void kryptonDataGridView1_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= kryptonDataGridView1.Rows.Count) return;
            FillDataToControls(kryptonDataGridView1.Rows[e.RowIndex]);
        }
        // Đọc theo nguồn dữ liệu (DataRowView luôn đủ cột kể cả cột ẩn), không đọc từng ô theo tên
        private static string Truong(DataGridViewRow row, string tenCot)
            => row.DataBoundItem is DataRowView v && v.Row.Table.Columns.Contains(tenCot)
                ? v[tenCot]?.ToString() ?? ""
                : "";
        private void FillDataToControls(DataGridViewRow row)
        {
            // Ép RichTextBox về null trước để diệt tận gốc chữ/định dạng cũ
            richTextBox1_ThanhTich.Text = null;
            kryptonTextBox1_STT.Tag = row.DataBoundItem is DataRowView v ? v["ID"] : null;   // ID dùng để lưu/xóa
            kryptonTextBox1_STT.Text = Truong(row, "STT");
            kryptonTextBox1_HoVaTen.Text = Truong(row, "HoVaTen");
            kryptonTextBox1_SoHieu.Text = Truong(row, "SoHieu");
            kryptonTextBox1_NamSinh.Text = Truong(row, "NamSinh");
            kryptonTextBox1_QueQuan.Text = Truong(row, "QueQuan");
            kryptonTextBox1_NgayVaoCAND.Text = Truong(row, "NgayVaoCAND");
            kryptonTextBox1_CapBac.Text = Truong(row, "CapBac");
            kryptonTextBox1_ChucVu.Text = Truong(row, "ChucVu");
            kryptonTextBox1_DonVi.Text = Truong(row, "DonVi");
            kryptonTextBox1_PhanLoai.Text = Truong(row, "PhanLoai");
            kryptonTextBox1_GhiChu.Text = Truong(row, "GhiChu");
            kryptonTextBox1_ThongBaoTrungDoan.Text = Truong(row, "ThongBaoTrungDoan");
            kryptonTextBox1_SoTTTrongSo.Text = Truong(row, "SoTTTrongSo");
            kryptonTextBox1_ThangCongNhan.Text = Truong(row, "ThangCongNhan");
            string thanhTich = Truong(row, "ThanhTich");
            if (thanhTich.Length > 0) richTextBox1_ThanhTich.Text = thanhTich;
        }
        private void ClearTextBoxes()
        {
            kryptonTextBox1_STT.Tag = null;
            kryptonTextBox1_STT.Clear();
            kryptonTextBox1_HoVaTen.Clear();
            kryptonTextBox1_SoHieu.Clear();
            kryptonTextBox1_NamSinh.Clear();
            kryptonTextBox1_QueQuan.Clear();
            kryptonTextBox1_NgayVaoCAND.Clear();
            kryptonTextBox1_CapBac.Clear();
            kryptonTextBox1_ChucVu.Clear();
            kryptonTextBox1_DonVi.Clear();
            kryptonTextBox1_PhanLoai.Clear();
            kryptonTextBox1_GhiChu.Clear();
            richTextBox1_ThanhTich.Clear();
            kryptonTextBox1_ThongBaoTrungDoan.Clear();
            kryptonTextBox1_SoTTTrongSo.Clear();
            kryptonTextBox1_ThangCongNhan.Clear();
        }
        private bool LayIdDangChon(out int id)
        {
            id = 0;
            return kryptonTextBox1_STT.Tag != null
                && int.TryParse(Convert.ToString(kryptonTextBox1_STT.Tag, CultureInfo.InvariantCulture), out id);
        }
        private void CapNhatTrangThaiNut()
        {
            bool coDuLieu = !string.IsNullOrWhiteSpace(kryptonTextBox1_SoHieu.Text) &&
                            !string.IsNullOrWhiteSpace(kryptonTextBox1_HoVaTen.Text);
            if (kryptonButton1_XoaCBCS.Visible != coDuLieu) kryptonButton1_XoaCBCS.Visible = coDuLieu;
            if (kryptonButton_LuuDataSoVang.Visible != coDuLieu) kryptonButton_LuuDataSoVang.Visible = coDuLieu;
        }
        // ===================== THANH TRẠNG THÁI =====================
        private void CapNhatThongKeSoLuong()
        {
            int tong = 0, hienThi = 0; bool dangLoc = false;
            if (kryptonDataGridView1.DataSource is DataTable dt)
            {
                tong = dt.Rows.Count;
                hienThi = dt.DefaultView.Count;
                dangLoc = _dangLoc;
            }
            string dc = Module_HeThong.Tu_dong_chi;
            if (tong == 0)
            {
                toolStripStatusLabel1_ThongBao.ForeColor = Color.Red;
                toolStripStatusLabel1_ThongBao.Text = $"Sổ vàng hiện chưa có {dc} nào đề nghị biểu dương phong trào thi đua \"Ba Nhất\" trong CAND";
            }
            else if (dangLoc)
            {
                toolStripStatusLabel1_ThongBao.ForeColor = Color.Blue;
                toolStripStatusLabel1_ThongBao.Text = $"Tổng quân số: {tong} {dc} | Kết quả tìm kiếm: {hienThi} {dc}";
            }
            else
            {
                toolStripStatusLabel1_ThongBao.ForeColor = Color.DarkBlue;
                toolStripStatusLabel1_ThongBao.Text = $"Tổng cộng: {tong} {dc}";
            }
        }
        // Hiện thông báo tạm rồi tự trả về dòng thống kê MÀ KHÔNG chặn luồng thao tác (bản cũ await Task.Delay làm nút bị khóa thêm).
        // Thông báo mới hơn sẽ vô hiệu hóa lượt trả về của thông báo cũ.
        private int _tokenThongBao;
        private async void ThongBaoTam(string noiDung, int ms = 1500)
        {
            try
            {
                int token = ++_tokenThongBao;
                toolStripStatusLabel1_ThongBao.ForeColor = Color.DarkBlue;
                toolStripStatusLabel1_ThongBao.Text = noiDung;
                await Task.Delay(ms);
                if (token == _tokenThongBao && !IsDisposed) CapNhatThongKeSoLuong();
            }
            catch (Exception ex) { Debug.WriteLine("[ThongBaoTam] " + ex.Message); }
        }
        // ===================== BỘ LỌC =====================
        private bool _dangDatLaiLoc;                       // true khi đang nạp/đặt lại bộ lọc bằng code -> chặn các lượt lọc lẻ tẻ
        private System.Windows.Forms.Timer? _timerLoc;     // debounce ô gõ tên
        private bool _dangLoc;                             // có ít nhất 1 điều kiện lọc (cho thanh trạng thái)
        private const string COT_GHICHU_LOC = "__GhiChuLoc";   // cột ẩn: ghi chú đã gộp khoảng trắng, dùng cho RowFilter
        private Label label_LocGhiChu = null!;
        private ComboBox comboBox_LocGhiChu = null!;
        // Tạo bằng code (không sửa Designer): chèn "Ghi chú | combo" giữa ô Đơn vị và nút làm mới
        private void TaoBoLocGhiChu()
        {
            label_LocGhiChu = new Label
            {
                Name = "label_LocGhiChu",
                Text = Module_HeThong.TieuDeCot.GhiChu,
                AutoSize = true,
                Anchor = AnchorStyles.Left,
                Font = label4.Font,
                ForeColor = label4.ForeColor
            };
            comboBox_LocGhiChu = new ComboBox
            {
                Name = "comboBox_LocGhiChu",
                DropDownStyle = ComboBoxStyle.DropDownList,
                Anchor = AnchorStyles.Left | AnchorStyles.Right,
                TabIndex = 2
            };
            comboBox_LocGhiChu.Items.Add(Module_HeThong.Tat_Ca);
            comboBox_LocGhiChu.SelectedIndex = 0;
            OComboWebF4.NapKhiCanDung(comboBox_LocGhiChu, NapDanhSachGhiChu);   // ô bo tròn
            comboBox_LocGhiChu.DropDown += (s, e) => NapDanhSachGhiChu();       // ô ComboBox gốc
            var t = tableLayoutPanel5;
            t.SuspendLayout();
            t.ColumnCount += 2;
            t.ColumnStyles.Insert(4, new ColumnStyle(SizeType.AutoSize));
            t.ColumnStyles.Insert(5, new ColumnStyle(SizeType.Percent, 18F));
            t.SetColumn(kryptonButton_LamMoiCacOTimKiem, 6);
            t.Controls.Add(label_LocGhiChu, 4, 0);
            t.Controls.Add(comboBox_LocGhiChu, 5, 0);
            t.ResumeLayout(false);
        }
        private HashSet<string>? _conGhiChu;   // ghi chú còn lại theo lượt lọc mới nhất, chưa đưa vào ô chọn
        // Mỗi người có thể mang 1 ghi chú riêng (hàng nghìn mục): sắp xếp + nạp vào ComboBox ở mỗi phím gõ mất ~180 ms
        // => chỉ làm khi người dùng thật sự mở / bấm phím trên ô Ghi chú.
        private void NapDanhSachGhiChu()
        {
            if (_conGhiChu is not { } con || IsDisposed) return;
            _conGhiChu = null;
            var ds = Module_BoLocKhenThuong.SapABC(con.Where(x => x != Module_BoLocKhenThuong.GhiChuTrong));
            if (con.Contains(Module_BoLocKhenThuong.GhiChuTrong)) ds.Insert(0, Module_BoLocKhenThuong.GhiChuTrong);
            bool dangDat = _dangDatLaiLoc;
            _dangDatLaiLoc = true;
            try { Module_BoLocKhenThuong.NapLaiCombo(comboBox_LocGhiChu, ds, Module_HeThong.Tat_Ca); }
            finally { _dangDatLaiLoc = dangDat; }
        }
        // Cột ẩn cho bộ lọc:"họ tên | số hiệu" bỏ dấu + ghi chú đã chuẩn hóa (sửa dòng thì tự cập nhật theo)
        private static void ChuanBiCotLoc(DataTable dt)
        {
            Module_BoLocKhenThuong.DamBaoCotTimKiem(dt, "HoVaTen", "SoHieu");
            var cot = new DataColumn(COT_GHICHU_LOC, typeof(string)) { ColumnMapping = MappingType.Hidden, DefaultValue = "" };
            dt.Columns.Add(cot);
            foreach (DataRow r in dt.Rows) r[cot] = BoLocDanhSach.ChuanGhiChu(r["GhiChu"] as string);
            dt.ColumnChanged += (s, e) =>
            {
                if (e.Column?.ColumnName == "GhiChu") e.Row[cot] = BoLocDanhSach.ChuanGhiChu(e.Row["GhiChu"] as string);
            };
        }
        // Người dùng đổi giá trị lọc -> làm rỗng các ô thông tin (bỏ qua khi code đang nạp/đặt lại bộ lọc)
        private void TimKiemTheoTen_TextChanged(object? s, EventArgs e)
        {
            XoaOThongTinKhiDoiLoc();
            KhoiDongLocTre();
        }
        private void ComboLoc_SelectedIndexChanged(object? s, EventArgs e)
        {
            if (_dangDatLaiLoc) return;
            XoaOThongTinKhiDoiLoc();
            LocDuLieu();
        }
        // Chỉ xóa khi đang hiển thị 1 người: xóa 15 ô Krypton ở MỖI phím gõ là việc thừa
        private void XoaOThongTinKhiDoiLoc()
        {
            if (!_dangDatLaiLoc && kryptonTextBox1_STT.Tag != null) ClearTextBoxes();
        }
        private void KhoiDongLocTre()
        {
            if (_dangDatLaiLoc || IsDisposed) return;
            if (_timerLoc == null)
            {
                _timerLoc = new System.Windows.Forms.Timer { Interval = Module_HenLocThichUng.ChoBanDauMs };
                _timerLoc.Tick += (s, ev) => Module_HenLocThichUng.Chay(_timerLoc, LocDuLieu);   // LocDuLieu tự dừng timer
            }
            _timerLoc.Stop();
            _timerLoc.Start();
        }
        // BỘ LỌC KÉP (Tên / số hiệu + Đơn vị + Ghi chú): 1 lượt duyệt ra kết quả và danh sách còn lại của từng combo
        private void LocDuLieu()
        {
            _timerLoc?.Stop();                              // hủy lượt lọc trễ đang chờ (nếu có)
            if (_dangDatLaiLoc || IsDisposed) return;
            if (kryptonDataGridView1.DataSource is not DataTable dt) return;
            var cotGhiChu = dt.Columns[COT_GHICHU_LOC];
            if (cotGhiChu == null) return;
            // Tên / số hiệu: KHÔNG phân biệt dấu, hoa/thường; nhiều từ thì từ nào cũng phải có
            string ten = kryptonTextBox1_TimKiemTheoTen.Text;
            string donVi = comboBox_TimKiemDonVi.SelectedIndex > 0 ? comboBox_TimKiemDonVi.SelectedItem as string ?? "" : "";
            string ghiChu = Module_BoLocKhenThuong.GiaTriLoc(comboBox_LocGhiChu);
            string[] tu = Module_BoLocKhenThuong.TachTuKhoa(ten);
            var tcDv = new Module_BoLocKhenThuong.TieuChiKep<DataRow>(donVi, r => Module_BoLocKhenThuong.Chuoi(r, "DonVi"), laDonVi: true);
            var tcGc = new Module_BoLocKhenThuong.TieuChiKep<DataRow>(ghiChu,
                r => r[cotGhiChu] is string g && g.Length > 0 ? g : Module_BoLocKhenThuong.GhiChuTrong);
            DataRow[] dong = Module_BoLocKhenThuong.DongConSong(dt);
            List<int> ketQua = Module_BoLocKhenThuong.LocKep(dong,
                tu.Length == 0 ? null : r => Module_BoLocKhenThuong.KhopCotTimKiem(r, tu), tcDv, tcGc);
            // Mỗi combo chỉ còn giá trị có người khớp MỌI bộ lọc khác (giữ giá trị đang chọn)
            _conGhiChu = tcGc.Con;                          // danh sách Ghi chú chỉ nạp khi mở ô (NapDanhSachGhiChu)
            _dangDatLaiLoc = true;
            try
            {
                Module_BoLocKhenThuong.NapLaiCombo(comboBox_TimKiemDonVi,
                    Module_BoLocKhenThuong.SapTheoThuTuChuan(tcDv.Con, Module_DonVi.GetDanhSachDonVi()), Module_HeThong.Tat_Ca);
            }
            finally { _dangDatLaiLoc = false; }
            var dk = new List<string>(3);
            string dkTen = Module_BoLocKhenThuong.DieuKienTimKiem(ten);
            if (dkTen.Length > 0) dk.Add(dkTen);
            if (donVi.Length > 0) dk.Add(Module_DonVi.DieuKienRowFilter(dt, "DonVi", donVi));
            if (ghiChu.Length > 0)
                dk.Add($"[{COT_GHICHU_LOC}] = '{(ghiChu == Module_BoLocKhenThuong.GhiChuTrong ? "" : Module_BoLocKhenThuong.ThoatBang(ghiChu))}'");
            string boLoc = string.Join(" AND ", dk);
            _dangLoc = boLoc.Length > 0;
            ApBoLocVaoLuoi(dt.DefaultView, boLoc, dong, ketQua);
            CapNhatThongKeSoLuong();
        }
        // Lưới đang hiện đúng các dòng cần hiện (gõ thêm chữ nhưng kết quả không đổi...) thì KHÔNG gán lại RowFilter:
        // gán lại là DataView lập chỉ mục + lưới dựng lại + vẽ lại toàn bộ và cuộn về đầu. DataView luôn khớp RowFilter
        // đang gán nên nội dung vẫn đúng dù chuỗi lọc đang giữ là của lượt trước.
        private void ApBoLocVaoLuoi(DataView view, string boLoc, DataRow[] dong, List<int> ketQua)
        {
            if (string.Equals(view.RowFilter, boLoc, StringComparison.Ordinal) || DangHienDung(view, dong, ketQua)) return;
            try { view.RowFilter = boLoc; }
            catch (Exception ex) { Debug.WriteLine("[LOC] " + ex.Message); view.RowFilter = string.Empty; }
        }
        private static bool DangHienDung(DataView view, DataRow[] dong, List<int> ketQua)
        {
            if (view.Count != ketQua.Count) return false;
            for (int i = 0; i < ketQua.Count; i++)
                if (!ReferenceEquals(view[i].Row, dong[ketQua[i]])) return false;
            return true;
        }
        private void DatLaiBoLoc()
        {
            _timerLoc?.Stop();
            _dangDatLaiLoc = true;
            try
            {
                kryptonTextBox1_TimKiemTheoTen.Clear();
                if (comboBox_TimKiemDonVi.Items.Count > 0) comboBox_TimKiemDonVi.SelectedIndex = 0;
                if (comboBox_LocGhiChu.Items.Count > 0) comboBox_LocGhiChu.SelectedIndex = 0;
            }
            finally { _dangDatLaiLoc = false; }
            LocDuLieu();
        }
        // Dựng lại danh sách đơn vị từ dữ liệu hiện có rồi áp lại bộ lọc đúng 1 lần
        private void LamMoiBoLocSauKhiDoiDuLieu()
        {
            CapNhatDanhSachDonVi();
            BoChonGhiChuKhongCon();
            LocDuLieu();
        }
        // Ghi chú đang chọn không còn ai mang (vừa sửa / xóa / nạp lại) -> về "Tất cả", giống cách xử lý ô Đơn vị
        private void BoChonGhiChuKhongCon()
        {
            string chon = Module_BoLocKhenThuong.GiaTriLoc(comboBox_LocGhiChu);
            if (chon.Length == 0 || kryptonDataGridView1.DataSource is not DataTable dt) return;
            string can = chon == Module_BoLocKhenThuong.GhiChuTrong ? "" : chon;
            foreach (DataRow r in dt.Rows)
                if (string.Equals(r[COT_GHICHU_LOC] as string ?? "", can, StringComparison.OrdinalIgnoreCase)) return;
            _dangDatLaiLoc = true;
            try { comboBox_LocGhiChu.SelectedIndex = 0; }
            finally { _dangDatLaiLoc = false; }
        }
        private void CapNhatDanhSachDonVi()
        {
            if (kryptonDataGridView1.DataSource is not DataTable dt) return;
            string? dangChon = comboBox_TimKiemDonVi.SelectedIndex > 0
                ? comboBox_TimKiemDonVi.SelectedItem as string : null;
            var coTrongData = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (DataRow r in dt.Rows)
            {
                string v = (r["DonVi"] as string)?.Trim() ?? "";
                if (v.Length > 0) coTrongData.Add(v);
            }
            _dangDatLaiLoc = true;
            try
            {
                comboBox_TimKiemDonVi.BeginUpdate();
                try
                {
                    comboBox_TimKiemDonVi.Items.Clear();
                    comboBox_TimKiemDonVi.Items.Add(Module_HeThong.Tat_Ca);
                    // Đúng thứ tự của danh sách chuẩn, chỉ giữ đơn vị có dữ liệu
                    // Đơn vị viết lệch (không khớp danh sách chuẩn) vẫn đưa xuống cuối (thứ tự tự nhiên) để không mất khả năng lọc
                    foreach (string dv in Module_DonVi.SapXep(coTrongData)) comboBox_TimKiemDonVi.Items.Add(dv);
                    int vt = dangChon == null ? 0 : comboBox_TimKiemDonVi.Items.Cast<object>().ToList().FindIndex(o => Module_DonVi.CungDonVi(o as string, dangChon));
                    comboBox_TimKiemDonVi.SelectedIndex = vt >= 0 ? vt : 0;
                }
                finally { comboBox_TimKiemDonVi.EndUpdate(); }
            }
            finally { _dangDatLaiLoc = false; }
        }
        private void kryptonButton_LamMoiCacOTimKiem_Click(object? sender, EventArgs e)
        {
            DatLaiBoLoc();
            ClearTextBoxes();
        }
        // ===================== TOOLTIP =====================
        private void InitToolTips()
        {
            if (_daKhoiTaoToolTip) return;
            try
            {
                toolTip1.IsBalloon = true;
                toolTip1.ToolTipTitle = Module_HeThong.Goi_Y_Thao_Tac;
                toolTip1.ToolTipIcon = ToolTipIcon.Info;
                toolTip1.InitialDelay = 300;
                toolTip1.AutoPopDelay = 2500;
                toolTip1.ReshowDelay = 100;
                toolTip1.ShowAlways = true;
                toolTip1.SetToolTip(kryptonButton_LamMoiCacOTimKiem, "Xóa nội dung tìm kiếm và đặt lại các bộ lọc về trạng thái mặc định");
                toolTip1.SetToolTip(kryptonButton_RefershCSDL, "Tải lại toàn bộ dữ liệu mới nhất từ cơ sở dữ liệu và làm mới trang");
                toolTip1.SetToolTip(kryptonButton1_XoaCBCS, "Xóa thông tin cán bộ chiến sĩ đang chọn khỏi danh sách Sổ vàng Ba Nhất");
                toolTip1.SetToolTip(kryptonButton_LuuDataSoVang, "Lưu hoặc cập nhật thông tin dữ liệu Sổ vàng của cán bộ vào cơ sở dữ liệu");
                toolTip1.SetToolTip(kryptonButton1_Thoat, "Trở về Trang quản lý thi đua");
                toolTip1.SetToolTip(kryptonButton2_TangCoChuRichText, "Tăng cỡ chữ");
                toolTip1.SetToolTip(kryptonButton2_GiamCoChuRichText, "Giảm cỡ chữ");
                _daKhoiTaoToolTip = true;
            }
            catch (Exception ex) { Debug.WriteLine("[InitToolTips] " + ex.Message); }
        }
        // ===================== THOÁT TRANG =====================
        private void kryptonButton1_Thoat_Click(object? sender, EventArgs e) => Module_HamDungChung.QuayVeTrangPhanLoai();
        // ===================== LƯU =====================
        // Ghi 1 dòng rồi tự cấp "Số vào sổ" cho các dòng còn trống (kể cả dòng vừa lưu), cùng 1 transaction.
        private static (int soDong, Dictionary<int, string> soDaCap) GhiMotDong(string bang, int id, string[] giaTri)
        {
            using var cn = MoKetNoi(false);
            using var tx = cn.BeginTransaction();
            int soDong;
            using (var cmd = cn.CreateCommand())
            {
                cmd.Transaction = tx;
                cmd.CommandText = $"UPDATE [{bang}] SET {string.Join(", ", CotSua.Select((c, i) => $"{c} = @p{i}"))} WHERE ID = @id";
                for (int i = 0; i < CotSua.Length; i++)
                    cmd.Parameters.AddWithValue($"@p{i}", Module_BaoMatAES.MaHoa(giaTri[i]));
                cmd.Parameters.AddWithValue("@id", id);
                soDong = cmd.ExecuteNonQuery();
            }
            if (soDong == 0) return (0, new Dictionary<int, string>());
            var soDaCap = Module_BaNhat.CapSoVaoSoConThieu(cn, tx, bang);
            tx.Commit();
            return (soDong, soDaCap);
        }
        private async void kryptonButton_LuuDataSoVang_Click(object? sender, EventArgs e)
        {
            if (!LayIdDangChon(out int id))
            {
                MessageBox.Show("Vui lòng chọn một cán bộ trong danh sách trước khi lưu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int soKyTu = richTextBox1_ThanhTich.TextLength;
            if (soKyTu > Module_BaNhat.GioiHanToiDa)
            {
                MessageBox.Show($"Nội dung thành tích hiện có {soKyTu} ký tự,\nvượt quá giới hạn cho phép ({Module_BaNhat.GioiHanToiDa} ký tự).\nVui lòng rút gọn nội dung trước khi lưu.",
                    "Không thể lưu dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                richTextBox1_ThanhTich.Focus();
                return;
            }
            var nut = kryptonButton_LuuDataSoVang;
            string tenGoc = nut.Text;
            nut.Enabled = false;
            nut.Text = "Đang lưu...";
            try
            {
                string bang = TenBangHienTai;
                // Thứ tự khớp CotSua
                string[] giaTri =
                {
                    kryptonTextBox1_HoVaTen.Text.Trim(), kryptonTextBox1_NamSinh.Text.Trim(), kryptonTextBox1_QueQuan.Text.Trim(),
                    kryptonTextBox1_NgayVaoCAND.Text.Trim(), kryptonTextBox1_CapBac.Text.Trim(), kryptonTextBox1_ChucVu.Text.Trim(),
                    kryptonTextBox1_DonVi.Text.Trim(), kryptonTextBox1_GhiChu.Text.Trim(), richTextBox1_ThanhTich.Text.Trim(),
                    kryptonTextBox1_ThongBaoTrungDoan.Text.Trim(), kryptonTextBox1_SoTTTrongSo.Text.Trim(), kryptonTextBox1_ThangCongNhan.Text.Trim()
                };
                var (soDong, soDaCap) = await Task.Run(() => GhiMotDong(bang, id, giaTri));   // mã hóa + ghi ở luồng nền
                if (soDaCap.TryGetValue(id, out string? soMoi))
                {
                    giaTri[Array.IndexOf(CotSua, "SoTTTrongSo")] = soMoi;
                    kryptonTextBox1_SoTTTrongSo.Text = soMoi;
                }
                if (soDong == 0)
                {
                    MessageBox.Show("Không tìm thấy cán bộ cần cập nhật trong Sổ vàng (có thể đã bị xóa).", Module_HeThong.TieuDe_Loi, MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                Module_NhatKy.GhiNhatKy(Module_TaiKhoan.TenTaiKhoan_RAM, $"Sửa thông tin Sổ vàng Ba Nhất ({bang})", $"ID={id} | {giaTri[0]} | Đơn vị: {giaTri[6]}");
                // Cập nhật thẳng dòng nguồn của lưới (không nạp + giải mã lại cả bảng).
                // Số hiệu không bị ghi lại nên chỉ có "Tháng vào sổ" đổi mới làm đổi tình trạng "Đã đề nghị tháng x/xxxx" bên Form5_2_BaNhat_QuanLy.
                string donViCu = "";
                bool doiThang = false;
                if (kryptonDataGridView1.DataSource is DataTable dt && TimDong(dt, id) is DataRow dong)
                {
                    donViCu = dong["DonVi"] as string ?? "";
                    doiThang = !string.Equals((dong["ThangCongNhan"] as string ?? "").Trim(), kryptonTextBox1_ThangCongNhan.Text.Trim(), StringComparison.Ordinal);
                    dong.BeginEdit();
                    for (int i = 0; i < CotSua.Length; i++) dong[CotSua[i]] = giaTri[i];
                    dong.EndEdit();
                    // Các dòng khác vừa được cấp "Số vào sổ" (trước đó còn trống)
                    foreach (var kv in soDaCap)
                        if (kv.Key != id && TimDong(dt, kv.Key) is DataRow khac) khac["SoTTTrongSo"] = kv.Value;
                }
                if (!string.Equals(donViCu, kryptonTextBox1_DonVi.Text.Trim(), StringComparison.OrdinalIgnoreCase))
                    CapNhatDanhSachDonVi();
                BoChonGhiChuKhongCon();
                LocDuLieu();
                if (doiThang)
                {
                    await Module_BaNhat.CapNhatTinhTrangSoVangAsync();   // chỉ ghi những dòng thật sự đổi (1 người)
                    BaoVoBaNhatCanNapLai();                                // Form5_2_BaNhat_QuanLy chỉ vá cột "Tình trạng"
                }
                ThongBaoTam($"Đã lưu thông tin {Module_HeThong.Tu_dong_chi} {giaTri[0]} thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu dữ liệu: " + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                nut.Enabled = true;
                nut.Text = tenGoc;
            }
        }
        // ===================== XÓA 1 NGƯỜI =====================
        // 1 kết nối, 1 transaction, 1 lệnh UPDATE dùng lại cho mọi dòng (bản cũ tạo N SqliteCommand).
        // Dòng đệm ID = -1 (nếu có) không bị đánh lại STT.
        private static void XoaVaDanhLaiSTT(string bang, int idXoa)
        {
            using var cn = MoKetNoi(false);
            using var tx = cn.BeginTransaction();
            using (var del = cn.CreateCommand())
            {
                del.Transaction = tx;
                del.CommandText = $"DELETE FROM [{bang}] WHERE ID = @id";
                del.Parameters.AddWithValue("@id", idXoa);
                del.ExecuteNonQuery();
            }
            var danhSachId = new List<int>();
            using (var sel = cn.CreateCommand())
            {
                sel.Transaction = tx;
                sel.CommandText = $"SELECT ID FROM [{bang}] WHERE ID <> -1 ORDER BY STT ASC, ID ASC";
                using var rd = sel.ExecuteReader();
                while (rd.Read()) danhSachId.Add(rd.GetInt32(0));
            }
            using (var upd = cn.CreateCommand())
            {
                upd.Transaction = tx;
                upd.CommandText = $"UPDATE [{bang}] SET STT = @stt WHERE ID = @id";
                var pStt = upd.Parameters.Add("@stt", SqliteType.Integer);
                var pId = upd.Parameters.Add("@id", SqliteType.Integer);
                for (int i = 0; i < danhSachId.Count; i++)
                {
                    pStt.Value = i + 1;
                    pId.Value = danhSachId[i];
                    upd.ExecuteNonQuery();
                }
            }
            tx.Commit();
        }
        private async void kryptonButton1_XoaCBCS_Click(object? sender, EventArgs e)
        {
            if (!LayIdDangChon(out int idXoa))
            {
                MessageBox.Show("Vui lòng chọn một cán bộ trong danh sách để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string hoTen = kryptonTextBox1_HoVaTen.Text.Trim();
            string msg = $"Bạn có thực sự muốn xóa {Module_HeThong.Tu_dong_chi}:\n\n" +
                         $"Họ và tên: {hoTen}\n" +
                         $"Số hiệu: {kryptonTextBox1_SoHieu.Text.Trim()}\n" +
                         $"Đơn vị: {kryptonTextBox1_DonVi.Text.Trim()}\n\n" +
                         "Hành động này không thể hoàn tác!";
            if (MessageBox.Show(msg, "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            try
            {
                string bang = TenBangHienTai;
                await Task.Run(() => XoaVaDanhLaiSTT(bang, idXoa));   // lỗi giữa chừng => transaction tự rollback
                // Gỡ dòng + đánh lại STT hiển thị ngay trên bộ nhớ, không nạp + giải mã lại cả bảng
                if (kryptonDataGridView1.DataSource is DataTable dt)
                {
                    var g = kryptonDataGridView1;
                    TatVe(g);
                    try
                    {
                        if (TimDong(dt, idXoa) is DataRow dong) dt.Rows.Remove(dong);
                        int stt = 1;
                        foreach (DataRow r in dt.Rows) r["STT"] = stt++;
                    }
                    finally { BatVe(g); }
                }
                ClearTextBoxes();
                LamMoiBoLocSauKhiDoiDuLieu();
                ThongBaoTam($"Đã xóa {Module_HeThong.Tu_dong_chi} {hoTen} thành công!");
                // Người bị xóa khỏi Sổ vàng => cột "Tình trạng" bên Form5_2_BaNhat_QuanLy phải về trống
                await Module_BaNhat.CapNhatTinhTrangSoVangAsync();
                BaoVoBaNhatCanNapLai();
                Module_NhatKy.GhiNhatKy(Module_TaiKhoan.TenTaiKhoan_RAM, $"Xóa và xếp lại STT bảng {bang}: {hoTen}", DateTime.Now.ToString());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thực hiện: " + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        // ===================== LÀM MỚI =====================
        private async void kryptonButton_RefershCSDL_Click(object? sender, EventArgs e)
        {
            var nut = kryptonButton_RefershCSDL;
            if (!nut.Enabled) return;     // chặn bấm liên tục
            string tenGoc = nut.Text;
            nut.Enabled = false;
            nut.Text = "Đang tải...";
            try
            {
                DatLaiBoLoc();                              // ô tìm kiếm + đơn vị về mặc định, lọc đúng 1 lần
                bool ok = await NapLuoiAsync();             // nạp lại từ CSDL (đọc cả phiên bản phần mềm)
                ClearTextBoxes();                           // tránh hiển thị dữ liệu cũ
                if (ok) ThongBaoTam("Đã làm mới dữ liệu từ cơ sở dữ liệu.", 1000);
                else CapNhatThongKeSoLuong();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi làm mới dữ liệu: " + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                nut.Enabled = true;
                nut.Text = tenGoc;
            }
        }
        private void lamMoiHeThong_Click(object? sender, EventArgs e) => kryptonButton_RefershCSDL.PerformClick();
        private void xoaTimKiem_Click(object? sender, EventArgs e) => kryptonButton_LamMoiCacOTimKiem.PerformClick();
        private void toolStripMenuItem_ThoatTrang_Click(object? sender, EventArgs e) => kryptonButton1_Thoat.PerformClick();
        // ===================== XÓA TOÀN BỘ =====================
        private static int DemSoDong(string bang)
        {
            using var cn = MoKetNoi(true);
            using var cmd = cn.CreateCommand();
            cmd.CommandText = $"SELECT COUNT(*) FROM [{bang}] WHERE ID <> -1";
            return Convert.ToInt32(cmd.ExecuteScalar(), CultureInfo.InvariantCulture);
        }
        // Xóa + reset bộ đếm ID trong 1 transaction. Không còn VACUUM: VACUUM viết lại cả tệp .db và khóa độc quyền
        // (làm đứng giao diện nhiều giây), trong khi xóa vài nghìn dòng chữ ngắn không đáng kể về dung lượng.
        private static int XoaTatCa(string bang)
        {
            using var cn = MoKetNoi(false);
            using var tx = cn.BeginTransaction();
            int soDong;
            using (var cmd = cn.CreateCommand())
            {
                cmd.Transaction = tx;
                cmd.CommandText = $"DELETE FROM [{bang}]";
                soDong = cmd.ExecuteNonQuery();
            }
            try
            {
                using var cmd = cn.CreateCommand();
                cmd.Transaction = tx;
                cmd.CommandText = "DELETE FROM sqlite_sequence WHERE name = @n";
                cmd.Parameters.AddWithValue("@n", bang);
                cmd.ExecuteNonQuery();
            }
            catch { /* chưa có sqlite_sequence (bảng chưa từng sinh ID tự tăng) -> bỏ qua, không làm hỏng lệnh xóa */ }
            tx.Commit();
            return soDong;
        }
        private async void toolStripMenuItem_XoaChonTatCa_Click(object? sender, EventArgs e)
        {
            string db = DuongDanDb;
            if (string.IsNullOrWhiteSpace(db) || !File.Exists(db))
            {
                MessageBox.Show("Không tìm thấy tệp cơ sở dữ liệu!", Module_HeThong.TieuDe_Loi, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            try
            {
                string bang = TenBangHienTai;
                int soDongTrongBang = await Task.Run(() => DemSoDong(bang));
                if (soDongTrongBang == 0)
                {
                    MessageBox.Show($"Danh sách Sổ vàng hệ thống [{bang}] hiện đang trống.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                DialogResult kq;
                using (var frm = Form1_4_HeThong_XacMinhAdmin.Lay())
                {
                    frm.TopMost = true;
                    frm.StartPosition = FormStartPosition.CenterScreen;
                    kq = frm.ShowDialog();
                }
                if (kq != DialogResult.OK) return;
                int soDongDaXoa = await Task.Run(() => XoaTatCa(bang));
                Module_NhatKy.GhiNhatKy(
                    Module_TaiKhoan.TenTaiKhoan_RAM,
                    $"Xóa toàn bộ dữ liệu Sổ vàng Ba Nhất bảng [{bang}] ({soDongDaXoa} dòng)",
                    DateTime.Now.ToString(Module_HeThong.DinhDang_NgayGio));
                MessageBox.Show($"Đã xóa thành công {soDongDaXoa} dòng dữ liệu.", "Hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearTextBoxes();
                await NapLuoiAsync();                                  // nạp lại danh sách trống (đồng thời cập nhật thống kê)
                await Module_BaNhat.CapNhatTinhTrangSoVangAsync();     // không còn ai trong Sổ vàng => xóa "Đã đề nghị" bên Form5_2_BaNhat_QuanLy
                BaoVoBaNhatCanNapLai();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi xóa dữ liệu:\n{ex.Message}", "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        // ===================== XUẤT / NHẬP EXCEL =====================
        private static string LamSachTenTep(string s)
        {
            foreach (char c in Path.GetInvalidFileNameChars()) s = s.Replace(c, '_');
            return s;
        }
        private static (string tieuDoan, string trungDoan) DocKyHieuDonVi()
        {
            string tieuDoan = "D2", trungDoan = "E08";    // giá trị mặc định khi CSDL chưa có ký hiệu
            using var cn = MoKetNoi(true);
            using var cmd = cn.CreateCommand();
            cmd.CommandText = "SELECT KyHieu_TieuDoan, KyHieu_TrungDoan FROM KyHieu_DonVi WHERE ID = 1";
            using var rd = cmd.ExecuteReader();
            if (rd.Read())
            {
                string td = SafeGiaiMa(rd.IsDBNull(0) ? null : rd.GetString(0));
                string e = SafeGiaiMa(rd.IsDBNull(1) ? null : rd.GetString(1));
                if (!string.IsNullOrWhiteSpace(td)) tieuDoan = td;
                if (!string.IsNullOrWhiteSpace(e)) trungDoan = e;
            }
            return (tieuDoan, trungDoan);
        }
        private async void ToolStripMenuItem_XuatDanhSach_Click(object? sender, EventArgs e)
        {
            string? textBanDau = ToolStripMenuItem_XuatDanhSach.Text;
            Image? anhBanDau = ToolStripMenuItem_XuatDanhSach.Image;
            try
            {
                // 1. Ký hiệu đơn vị để đặt tên tệp (đọc ở luồng nền)
                var (kyHieuTieuDoan, kyHieuTrungDoan) = await Task.Run(() => DocKyHieuDonVi());
                // 2. Chọn nơi lưu
                using var saveFileDialog = new SaveFileDialog
                {
                    ClientGuid = Module_HeThong.NhoThuMuc_BaNhat,
                    Filter = "Excel Files|*.xlsx",
                    FileName = LamSachTenTep($"SỔ VÀNG BA NHẤT CỦA {kyHieuTieuDoan} {DateTime.Now:yyyyMMdd_HHmm}") + ".xlsx",
                    Title = "Chọn nơi lưu danh sách Sổ Vàng"
                };
                if (saveFileDialog.ShowDialog() != DialogResult.OK) return;
                string filePath = saveFileDialog.FileName;
                // 3. Khóa nút và gọi module (module tự lo màn hình chờ + mở tệp)
                ToolStripMenuItem_XuatDanhSach.Enabled = false;
                ToolStripMenuItem_XuatDanhSach.Text = "Đang xử lý...";
                ToolStripMenuItem_XuatDanhSach.Image = null;
                await Module_BaNhat.XuatDanhSachSoVangToExcelAsync(this, filePath, TenBangHienTai, kyHieuTrungDoan);
                // Module tự báo lỗi nếu có; chỉ ghi nhật ký "thành công" khi tệp thật sự được tạo
                if (File.Exists(filePath))
                {
                    Module_NhatKy.GhiNhatKy(Module_TaiKhoan.TenTaiKhoan_RAM, $"Đã xuất file sổ vàng thành công tại: {filePath}", DateTime.Now.ToString(Module_HeThong.DinhDang_NgayGio));
                    ThongBaoTam($"Đã xuất file sổ vàng thành công tại: {filePath}", 2000);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Lỗi nút xuất sổ vàng: {ex.Message}");
                MessageBox.Show("Lỗi khi xuất file Sổ vàng: " + ex.Message, Module_HeThong.TieuDe_Loi, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                ToolStripMenuItem_XuatDanhSach.Text = textBanDau;
                ToolStripMenuItem_XuatDanhSach.Image = anhBanDau;
                ToolStripMenuItem_XuatDanhSach.Enabled = true;
            }
        }
        private async void toolStripMenuItem4_NhapDataVaoCSDL_Click(object? sender, EventArgs e)
        {
            await NhapTuTepExcelAsync(null);
        }
        // tepKeoTha: tệp đã kéo thả vào trang (khỏi hỏi chọn tệp); null = mở hộp chọn tệp
        private async Task NhapTuTepExcelAsync(string? tepKeoTha)
        {
            if (_dangNapExcel) return;
            _dangNapExcel = true;
            try
            {
                string tep;
                if (tepKeoTha != null) tep = tepKeoTha;
                else
                {
                    using var ofd = new OpenFileDialog
                    {
                        Title = "Chọn tệp Excel Sổ Vàng để nạp (Yêu cầu cấu trúc 15 cột)",
                        Filter = "Excel Files (*.xlsx, *.xlsm)|*.xlsx;*.xlsm",
                        Multiselect = false,
                        CheckFileExists = true,
                        CheckPathExists = true
                    };
                    if (ofd.ShowDialog() != DialogResult.OK) return;
                    tep = ofd.FileName;
                }
                // Sai cấu trúc => từ chối ngay, không hỏi mật khẩu quản trị / không làm các bước sau
                if (!await Module_KeoThaExcel.KiemTraCauTrucAsync(this, tep, Module_BaNhat.KiemTraCauTrucSoVang)) return;
                DialogResult kq;
                using (var frm = Form1_4_HeThong_XacMinhAdmin.Lay())
                {
                    frm.TopMost = true;
                    frm.StartPosition = FormStartPosition.CenterScreen;
                    kq = frm.ShowDialog(this);
                }
                if (kq != DialogResult.OK) return;
                int soDongThanhCong = await Module_BaNhat.NhapDuLieuVaoSoVangTuExcel(this, tep, DuongDanDb);
                if (soDongThanhCong > 0)
                    Module_NhatKy.GhiNhatKy(Module_TaiKhoan.TenTaiKhoan_RAM, $"Nạp Excel Sổ Vàng bảng {TenBangHienTai} ({soDongThanhCong} dòng)", DateTime.Now.ToString());
                await NapLuoiAsync();                                  // đã tự dựng lại đơn vị + bộ lọc + thống kê
                if (soDongThanhCong > 0)
                ThongBaoTam($"Nhập thành công: {soDongThanhCong} {Module_HeThong.Tu_dong_chi} vào Sổ Vàng hệ thống!", 2500);
                string noiDungTB = $"Đã nhập {soDongThanhCong} đ/c vào Sổ Vàng!";
                Module_ThongBao.ThanhCong(noiDungTB);
                await Module_BaNhat.CapNhatTinhTrangSoVangAsync();
                if (soDongThanhCong > 0) BaoVoBaNhatCanNapLai();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi nhập dữ liệu: " + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _dangNapExcel = false;
            }
        }
        private async void toolStripMenuItem_XuatSoVangGoc_Click(object? sender, EventArgs e)
        {
            try
            {
                using var sfd = new SaveFileDialog
                {
                    ClientGuid = Module_HeThong.NhoThuMuc_BaNhat,
                    Filter = "Excel Files|*.xlsx",
                    FileName = $"DanhSach_Goc_SoVangBaNhat_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx",
                    Title = "Chọn nơi lưu file Danh sách gốc Sổ Vàng"
                };
                if (sfd.ShowDialog() != DialogResult.OK) return;
                // Hàm trong Module đã tự lo màn hình chờ và mở tệp nên form rất gọn
                await Module_BaNhat.XuatDuLieuGocSoVangRaExcelAsync(this, sfd.FileName);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xuất file Sổ vàng gốc: " + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
