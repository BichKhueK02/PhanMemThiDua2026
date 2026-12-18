// TÓM TẮT MODULE Module_BoCucThichUng (tự sinh bằng công cụ quét Roslyn E:\25. TomTatModule, không sửa tay, chạy lại công cụ để cập nhật)
// Khai báo: Module_BoCucThichUng (static class)
// Được dùng ở 26 tệp: 10 form, 16 module.
//    Các form gọi: Form1_1_HeThong_DangNhap, Form2_9_PhanLoai_TrungTen, Form3_2_ThiDua_CaNhan, Form3_4_ThiDua_CaNhanNamCu,
//       Form3_9_ThiDua_TinhPhanLoaiThang, Form3_14_ThiDua_QuanLyQuyetDinh, Form3_15_ThiDua_NapQuyetDinh, Form4_4_KhenThuong_CaNhanNamCu,
//       Form7_5_CongCu_HuongDanPDF, Form7_6_CongCu_MayTinh
//    Các module gọi: Module_BieuTuong, Module_GiaoDien_1_6_HeThong_TrangChu, Module_GiaoDien_1_9_HeThong_NhatKy,
//       Module_GiaoDien_2_2_PhanLoai_DanhSach, Module_GiaoDien_2_3_PhanLoai_NhapCBCS, Module_GiaoDien_3_2_ThiDua_CaNhan,
//       Module_GiaoDien_4_2_KhenThuong_CaNhan, Module_GiaoDien_6_1_CaiDat_TrangChinh, Module_GiaoDien_6_5_CaiDat_ChiHuyKyDuyet,
//       Module_GiaoDien_6_8_CaiDat_TyLeQuyDinhE29, Module_GiaoDien_6_9_CaiDat_TyLeBanChiHuy, Module_GiaoDien_6_11_CaiDat_TyLeXetThiDuaNam,
//       Module_GiaoDien_7_1_CongCu_SucKhoeCSDL, Module_GiaoDien_7_3_CongCu_ChuyenGiaoDuLieu, Module_KhenThuongCaNhanChung, Module_NapKetQuaTuDonVi
//
// 1. Hàm AnCapTrongHang được gọi ở 4 tệp:
//    - Form3_2_ThiDua_CaNhan, trong hàm: CapNhatNhanTheoCheDo
//    - Form3_4_ThiDua_CaNhanNamCu, trong hàm: KhoiTaoBoLocComboBox
//    - Form3_9_ThiDua_TinhPhanLoaiThang, trong hàm: LoadComboboxDonVi
//    - Module_KhenThuongCaNhanChung, trong hàm: ApTinhTrangTheoCheDo
//
// 2. Hàm CanLaiKhiDoiCo được gọi ở 2 tệp:
//    - Module_GiaoDien_1_6_HeThong_TrangChu, trong hàm: ApDung
//    - Module_GiaoDien_6_1_CaiDat_TrangChinh, trong hàm: ApDung
//
// 3. Hàm CotKhongCatChu được gọi ở 1 tệp:
//    - Module_GiaoDien_7_1_CongCu_SucKhoeCSDL, trong hàm: ApDung
//
// 4. Hàm CuonKhiQuaNho được gọi ở 6 tệp:
//    - Module_GiaoDien_1_6_HeThong_TrangChu, trong hàm: ApDung
//    - Module_GiaoDien_1_9_HeThong_NhatKy, trong hàm: ApDung
//    - Module_GiaoDien_2_2_PhanLoai_DanhSach, trong hàm: Chay
//    - Module_GiaoDien_3_2_ThiDua_CaNhan, trong hàm: ApDung
//    - Module_GiaoDien_4_2_KhenThuong_CaNhan, trong hàm: ApDung
//    - Module_GiaoDien_6_1_CaiDat_TrangChinh, trong hàm: ApDung
//
// 5. Hàm DemTieuDeToiThieu được gọi ở 2 tệp:
//    - Module_GiaoDien_2_3_PhanLoai_NhapCBCS, trong hàm: DamBaoDemTieuDe
//    - Module_GiaoDien_7_3_CongCu_ChuyenGiaoDuLieu, trong hàm: DamBaoDemTieuDe
//
// 6. Hàm HeSo được gọi ở 2 tệp:
//    - Module_GiaoDien_1_6_HeThong_TrangChu, trong hàm: CanBoCuc, LaRatHep, LaTrangThap, RongDeNghiTheoDiaDiem
//    - Module_GiaoDien_6_1_CaiDat_TrangChinh, trong hàm: CanBoCuc
//
// 7. Hàm LeTheTheoDpi được gọi ở 2 tệp:
//    - Module_GiaoDien_3_2_ThiDua_CaNhan, trong hàm: ApDung
//    - Module_GiaoDien_4_2_KhenThuong_CaNhan, trong hàm: ApDung
//
// 8. Hàm MotHangNhanVaO được gọi ở 2 tệp:
//    - Module_GiaoDien_3_2_ThiDua_CaNhan, trong hàm: DinhBoLoc
//    - Module_GiaoDien_4_2_KhenThuong_CaNhan, trong hàm: DinhTheChiTiet, DinhTheTimKiem
//
// 9. Hàm NhanTrenO được gọi ở 1 tệp:
//    - Module_GiaoDien_4_2_KhenThuong_CaNhan, trong hàm: DinhTheChiTiet, DinhTheTimKiem
//
// 10. Hàm Px được gọi ở 10 tệp:
//    - Form4_4_KhenThuong_CaNhanNamCu, trong hàm: CauHinhStatusStrip, ThemBoChonNam, ThemChiBaoKetNoi, VungThongBao
//    - Module_GiaoDien_1_6_HeThong_TrangChu, trong hàm: CaoTieuDeBang
//    - Module_GiaoDien_3_2_ThiDua_CaNhan, trong hàm: DinhBoCuc
//    - Module_GiaoDien_4_2_KhenThuong_CaNhan, trong hàm: CaoOHang, DinhBoCuc
//    - Module_GiaoDien_6_1_CaiDat_TrangChinh, trong hàm: CanBoCuc
//    - Module_GiaoDien_6_5_CaiDat_ChiHuyKyDuyet, trong hàm: P
//    - Module_GiaoDien_6_8_CaiDat_TyLeQuyDinhE29, trong hàm: DinhBangNhap
//    - Module_GiaoDien_6_9_CaiDat_TyLeBanChiHuy, trong hàm: DinhBangNhap
//    - Module_GiaoDien_6_11_CaiDat_TyLeXetThiDuaNam, trong hàm: DinhBoCuc
//    - Module_GiaoDien_7_1_CongCu_SucKhoeCSDL, trong hàm: ChinhNen
//
// 11. Hàm RongChuNhan được gọi ở 2 tệp:
//    - Module_GiaoDien_1_6_HeThong_TrangChu, trong hàm: CanBoCuc
//    - Module_GiaoDien_6_1_CaiDat_TrangChinh, trong hàm: CanTabThongSo, CanTabTieuDe
//
// 12. Hàm SuaLeNhanLapONhap được gọi ở 1 tệp:
//    - Module_BieuTuong, trong hàm: ApDung
//
// 13. Hàm TuDongThichUng được gọi ở 8 tệp:
//    - Form1_1_HeThong_DangNhap, trong hàm: khởi tạo
//    - Form2_9_PhanLoai_TrungTen, trong hàm: khởi tạo
//    - Form3_14_ThiDua_QuanLyQuyetDinh, trong hàm: khởi tạo
//    - Form3_15_ThiDua_NapQuyetDinh, trong hàm: khởi tạo
//    - Form7_5_CongCu_HuongDanPDF, trong hàm: khởi tạo
//    - Form7_6_CongCu_MayTinh, trong hàm: khởi tạo
//    - Module_BieuTuong, trong hàm: ApDung
//    - Module_NapKetQuaTuDonVi, trong hàm: khởi tạo
// HẾT TÓM TẮT MODULE Module_BoCucThichUng
namespace PhanMemThiDua2026
{
    // =====================================================================================
    //  BỐ CỤC THÍCH ỨNG DÙNG CHUNG — màn hình lớn / nhỏ / laptop, tỷ lệ 100% / 125% / 150%
    //  CHỈ TRÌNH BÀY, KHÔNG CHỨA LOGIC NGHIỆP VỤ.
    //  Mọi số px truyền vào là px thiết kế (96 DPI).
    // =====================================================================================
    internal static class Module_BoCucThichUng
    {
        public static float HeSo(Control c) => Math.Max(1f, c.DeviceDpi / 96f);
        public static int Px(Control c, float v) => (int)Math.Round(v * HeSo(c));

        // ───────────── Thẻ bo góc tự vẽ tiêu đề (17/12) ─────────────
        // Thẻ vẽ tiêu đề ở y = viTriChu x tỷ lệ, nhưng module đặt Padding.Top bằng px 100% (34/36/46) => ở 150% nội dung đè chân chữ.
        // Trả về Padding.Top tối thiểu cho chữ tiêu đề THẬT ở DPI hiện tại; thẻ chỉ NỚI khi thiếu (giống TheBoGocF4), 100%/125% không đổi.
        public static int DemTieuDeToiThieu(Control the, Font font, float viTriChu, float demDuoi = 4F)
        {
            float k = the.DeviceDpi / 96f;
            return (int)(viTriChu * k) + (int)Math.Ceiling(font.GetHeight(the.DeviceDpi)) + (int)Math.Round(demDuoi * k);
        }

        // ───────────── Lề ô nhập Krypton bị nhân lặp khi tỷ lệ màn hình ≠ 100% (đo 16/12) ─────────────
        // Mỗi lần một khung con trong InitializeComponent gọi ResumeLayout, WinForms co giãn lại cả cây con. Ô nhập Krypton
        // (chiều cao do phông quyết định) không xóa cờ "cần co giãn" => lề bị nhân lại MỖI lượt với cùng hệ số:
        //   125%: lề 2 -> 21 px (dọc); 150%: lề 2 -> 39 px (ngang) / 103 px (dọc) => ô nhập bị lề ép bẹp còn 16 px, mất chữ.
        // Hệ số mỗi lượt = cỡ chữ hiện tại / AutoScaleDimensions thiết kế (7x15, mọi form có ô Krypton). Lề là số nhỏ (0-12)
        // nên suy ngược được: tìm (giá trị thiết kế, số lượt) khớp cả 4 cạnh rồi đặt lại = giá trị thiết kế co giãn ĐÚNG 1 lượt.
        // Không khớp hoặc khớp với 1 lượt (lề đúng) => giữ nguyên. Gọi ngay sau InitializeComponent (Module_BieuTuongNut.ApDung).
        // AutoScaleDimensions lúc chạy đã bằng cỡ hiện tại => suy cỡ thiết kế từ phông form (phông tính bằng pt, không đổi theo DPI):
        //   57 form phông mặc định (Segoe UI 9pt) = 7x15; Form1_4, Form5_4 (Segoe UI 9.5pt) = 7x17; Form1_6 (MS Sans Serif 8.25pt) = 6x13.
        private static SizeF CoThietKe(Form f)
        {
            var p = f.Font;
            if (p.Name.Contains("Sans Serif", StringComparison.OrdinalIgnoreCase)) return new SizeF(6F, 13F);
            return p.SizeInPoints >= 9.4f ? new SizeF(7F, 17F) : new SizeF(7F, 15F);
        }
        public static void SuaLeNhanLapONhap(Form f)
        {
            if (f.AutoScaleMode != AutoScaleMode.Font) return;
            var hienTai = f.CurrentAutoScaleDimensions;
            var coThietKe = CoThietKe(f);
            float fx = hienTai.Width / coThietKe.Width, fy = hienTai.Height / coThietKe.Height;
            if (fx <= 1.01f && fy <= 1.01f) return;   // 100%: không có nhân lặp
            void Duyet(Control goc)
            {
                foreach (Control c in goc.Controls)
                {
                    if (c is Krypton.Toolkit.KryptonTextBox or Krypton.Toolkit.KryptonMaskedTextBox or Krypton.Toolkit.KryptonDateTimePicker
                        or Krypton.Toolkit.KryptonNumericUpDown or Krypton.Toolkit.KryptonComboBox)
                    {
                        var m = c.Margin;
                        if (SuyNguocLe(m, fx, fy, out var dung) && dung != m) c.Margin = dung;
                        continue;   // phần bên trong ô do Krypton tự xếp
                    }
                    if (c.HasChildren) Duyet(c);
                }
            }
            Duyet(f);
        }
        private static int CoGian(int v, float heSo, int soLuot)
        {
            for (int i = 0; i < soLuot; i++) v = (int)Math.Round(v * heSo);   // cùng cách làm tròn với WinForms
            return v;
        }
        // Tìm số lượt nhỏ nhất mà cả 4 cạnh đều có giá trị thiết kế (0-12) cho ra đúng lề đang thấy
        private static bool SuyNguocLe(Padding m, float fx, float fy, out Padding dung)
        {
            dung = m;
            int maxLe = Math.Max(Math.Max(m.Left, m.Right), Math.Max(m.Top, m.Bottom));
            if (maxLe <= 8 * Math.Max(fx, fy) + 1) return false;   // Designer đặt lề ô nhập tối đa 8 px => còn trong khoảng đó thì không đụng
            for (int soLuot = 2; soLuot <= 30; soLuot++)
            {
                if (TimGoc(m.Left, fx, soLuot, out int l) && TimGoc(m.Right, fx, soLuot, out int r)
                    && TimGoc(m.Top, fy, soLuot, out int t) && TimGoc(m.Bottom, fy, soLuot, out int b))
                {
                    dung = new Padding(CoGian(l, fx, 1), CoGian(t, fy, 1), CoGian(r, fx, 1), CoGian(b, fy, 1));
                    return true;
                }
            }
            return false;
        }
        private static bool TimGoc(int thay, float heSo, int soLuot, out int goc)
        {
            for (goc = 0; goc <= 12; goc++) if (CoGian(goc, heSo, soLuot) == thay) return true;
            return false;
        }

        /// <summary>
        /// Bề rộng 1 nhãn cần để chữ nằm trọn trên 1 dòng (gồm lề). Đo thẳng bằng chữ: PreferredWidth của nhãn đang nằm
        /// trong cột hẹp trả về bề rộng ĐÃ RỚT DÒNG.
        /// </summary>
        public static int RongChuNhan(Label l) =>
            TextRenderer.MeasureText(l.Text, l.Font).Width + l.Margin.Horizontal + l.Padding.Horizontal;
        /// <summary>
        /// Trang nhỏ hơn cỡ tối thiểu => hiện thanh cuộn, KHÔNG bóp/cắt nút, nhãn, ô nhập.
        /// Đủ chỗ thì không có thanh cuộn, bố cục co giãn như thường.
        /// </summary>
        public static void CuonKhiQuaNho(Form f, int rongToiThieu, int caoToiThieu)
        {
            void Dat()
            {
                if (f.IsDisposed || f.Width < 200 || f.Height < 150) return;   // đang thu nhỏ / chưa có cỡ thật
                var co = new Size(Px(f, rongToiThieu), Px(f, caoToiThieu));
                // So với cỡ NGOÀI (không đổi khi thanh cuộn hiện/ẩn) => không bật tắt qua lại
                bool thieu = f.Width < co.Width || f.Height < co.Height;
                var moi = thieu ? co : Size.Empty;
                if (f.AutoScroll == thieu && f.AutoScrollMinSize == moi) return;
                if (thieu) { f.AutoScroll = true; f.AutoScrollMinSize = co; }
                else
                {
                    f.AutoScrollPosition = Point.Empty;
                    f.AutoScrollMinSize = Size.Empty;
                    f.AutoScroll = false;
                }
            }
            f.Load += (_, _) => Dat();
            f.SizeChanged += (_, _) => Dat();
            f.DpiChangedAfterParent += (_, _) => Dat();
        }
        /// <summary>
        /// Gọi lại việc canh bố cục mỗi khi trang đổi cỡ / đổi tỷ lệ màn hình / hiện lại. Nhiều sự kiện dồn thành 1 lần,
        /// chạy SAU lượt dàn trang hiện tại (BeginInvoke) nên số đo control đã là số mới.
        /// </summary>
        public static void CanLaiKhiDoiCo(Form f, Action can)
        {
            bool dangCho = false;
            (Size Co, int Dpi) daCanh = default;
            void Chay(bool batBuoc)
            {
                if (f.IsDisposed || f.ClientSize.Width < 200 || f.ClientSize.Height < 150) return;   // đang thu nhỏ / chưa có cỡ thật
                // Chuyển qua lại giữa các trang mà cỡ + tỷ lệ không đổi => không canh lại (giữ chuyển trang mượt)
                if (!batBuoc && daCanh == (f.ClientSize, f.DeviceDpi)) return;
                daCanh = (f.ClientSize, f.DeviceDpi);
                try { can(); }
                catch (Exception ex) { System.Diagnostics.Debug.WriteLine($"[BoCucThichUng] {f.GetType().Name}: {ex.Message}"); }
            }
            void YeuCau(bool batBuoc = false)
            {
                if (dangCho || f.IsDisposed || !f.IsHandleCreated) return;
                dangCho = true;
                f.BeginInvoke(new Action(() => { dangCho = false; Chay(batBuoc); }));
            }
            // Lúc Load canh 2 lần: lần sau chạy khi mọi trình xử lý Load khác (gắn biểu tượng, định dạng bảng...) đã xong
            f.Load += (_, _) => { Chay(true); YeuCau(true); };
            f.SizeChanged += (_, _) => YeuCau();
            f.DpiChangedAfterParent += (_, _) => YeuCau();
            f.VisibleChanged += (_, _) => { if (f.Visible) YeuCau(); };
        }

        /// <summary>
        /// Bảng trên màn hình nhỏ: cột không hẹp hơn nội dung đang hiện (có thanh cuộn ngang thay vì chữ bị "...");
        /// màn hình rộng vẫn chia cột như thường. Canh lại sau mỗi lần nạp dữ liệu.
        /// </summary>
        public static void CotKhongCatChu(DataGridView g, int rongToiDa = 230)
        {
            bool dangCho = false;
            g.DataBindingComplete += (_, _) =>
            {
                if (dangCho || !g.IsHandleCreated) return;
                dangCho = true;
                g.BeginInvoke(new Action(() =>
                {
                    dangCho = false;
                    try
                    {
                        int toiDa = Px(g, rongToiDa);
                        foreach (DataGridViewColumn col in g.Columns)
                            if (col.Visible)
                                col.MinimumWidth = Math.Clamp(col.GetPreferredWidth(DataGridViewAutoSizeColumnMode.DisplayedCells, true), 20, toiDa);
                    }
                    catch (Exception ex) { System.Diagnostics.Debug.WriteLine("[BoCucThichUng] rộng cột: " + ex.Message); }
                }));
            };
        }
        /// <summary>
        /// Lề của mọi thẻ bo góc (vùng tiêu đề thẻ) nhân theo tỷ lệ màn hình: tiêu đề thẻ được VẼ theo DPI, nếu lề giữ px 100%
        /// thì ở 150% tiêu đề đè lên ô nhập. Gọi trong ApDung, SAU khi các thẻ đã được tạo với lề px thiết kế.
        /// </summary>
        public static void LeTheTheoDpi(Form f)
        {
            var goc = new List<(TheBoGocF4 The, Padding Le)>();
            void Duyet(Control c)
            {
                foreach (Control x in c.Controls)
                {
                    if (x is TheBoGocF4 t) goc.Add((t, t.Padding));
                    Duyet(x);
                }
            }
            Duyet(f);
            void Dat()
            {
                var doi = new List<(TheBoGocF4 The, Padding Le)>();
                foreach (var (the, le) in goc)
                {
                    if (the.IsDisposed) continue;
                    var moi = new Padding(Px(f, le.Left), Px(f, le.Top), Px(f, le.Right), Px(f, le.Bottom));
                    if (the.Padding != moi) doi.Add((the, moi));
                }
                if (doi.Count == 0) return;
                Module_TamDungBoCuc.ChayKhongDanTrang(f, () => { foreach (var (the, moi) in doi) the.Padding = moi; });
            }
            f.Load += (_, _) => Dat();
            f.DpiChangedAfterParent += (_, _) => Dat();
        }

        /// <summary>Cặp (nhãn, ô) đang bị ẩn trong một hàng <see cref="MotHangNhanVaO"/> + hàm căn lại hàng đó.</summary>
        private sealed class TrangThaiHang
        {
            public readonly HashSet<Control> NhanAn = new();
            public Action? CanLai;
        }
        private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<TableLayoutPanel, TrangThaiHang> _hang = new();
        /// <summary>
        /// Ẩn / hiện một cặp nhãn + ô trong một hàng lọc / hàng chi tiết (dựng bằng <see cref="MotHangNhanVaO"/>, <see cref="NhanTrenO"/>
        /// hoặc bảng thường): cột của cặp bị ẩn co về 0,
        /// phần chỗ trống chia lại cho các ô còn lại (không để khoảng hở giữa hàng).
        /// Không dùng Control.Visible để dò vì nó trả false cả khi form chưa hiện.
        /// </summary>
        public static void AnCapTrongHang(Label nhan, Control o, bool an)
        {
            nhan.Visible = !an;
            o.Visible = !an;
            if (o.Parent is not TableLayoutPanel t) return;
            // Luôn ghi nhận: nếu hàng được dựng bằng MotHangNhanVaO SAU lúc này thì nó vẫn biết cặp nào đang ẩn
            var tt = _hang.GetValue(t, _ => new TrangThaiHang());
            if (an) tt.NhanAn.Add(nhan); else tt.NhanAn.Remove(nhan);
            if (tt.CanLai != null) { tt.CanLai(); return; }
            // Bảng thường (vd. NhanTrenO: nhãn trên ô cùng cột): co cột của cặp về 0, hiện lại thì trả độ rộng gốc.
            // Cột AutoSize tự co khi control ẩn nên không cần đổi.
            var goc = _rongCotGoc.GetValue(t, _ => new Dictionary<int, float>());
            var cacCot = new HashSet<int> { t.GetColumn(o) };
            if (nhan.Parent == t) cacCot.Add(t.GetColumn(nhan));
            t.SuspendLayout();
            try
            {
                foreach (int cot in cacCot)
                {
                    if (cot < 0 || cot >= t.ColumnStyles.Count) continue;
                    var kieu = t.ColumnStyles[cot];
                    if (kieu.SizeType == SizeType.AutoSize) continue;
                    if (!goc.ContainsKey(cot)) goc[cot] = kieu.Width;
                    float rong = an ? 0F : goc[cot];
                    if (Math.Abs(kieu.Width - rong) > 0.01F) kieu.Width = rong;
                }
            }
            finally { t.ResumeLayout(true); }
        }
        private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<TableLayoutPanel, Dictionary<int, float>> _rongCotGoc = new();
        /// <summary>
        /// Hàng "nhãn | ô | nhãn | ô | ... | nút" giữ NHÃN CÙNG HÀNG VỚI Ô (không đưa nhãn lên trên), nút Cập nhật SÁT MÉP PHẢI.
        /// Cột nhãn tự co theo chữ, cột ô chia theo trọng số nhưng không rộng quá toiDaPx[i] (màn hình rộng: phần dư dồn vào 1 cột đệm
        /// đặt trước nút, nút vẫn nằm sát phải). Màn hình nhỏ: các ô tự co theo tỷ lệ. Cột hiện tại: 2i = nhãn, 2i+1 = ô, cột cuối = nút.
        /// </summary>
        public static void MotHangNhanVaO(TableLayoutPanel t, float[] trongSo, float[] toiDaPx, float rongNutPx)
        {
            var trangThai = _hang.GetValue(t, _ => new TrangThaiHang());
            int cap = (t.ColumnCount - 1) / 2;
            if (cap < 1 || trongSo.Length < cap || toiDaPx.Length < cap) return;
            int cotNut = 2 * cap;
            t.SuspendLayout();
            try
            {
                var nut = t.Controls.Cast<Control>().Where(c => t.GetColumn(c) == cotNut).ToList();
                t.ColumnCount = cotNut + 2;
                foreach (var c in nut)
                {
                    t.SetColumn(c, cotNut + 1);
                    c.Anchor = AnchorStyles.Right;
                    c.Margin = new Padding(0);
                    c.Width = Px(t, rongNutPx);
                }
                t.ColumnStyles.Clear();
                for (int i = 0; i < cap; i++)
                {
                    t.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
                    t.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 60F));
                }
                t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));   // cột đệm: nhận phần dư, đẩy nút sát phải
                t.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, Px(t, rongNutPx)));
                t.RowCount = 1;
                t.RowStyles.Clear();
                t.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            }
            finally { t.ResumeLayout(true); }
            void Can()
            {
                if (t.IsDisposed || t.ClientSize.Width <= 0) return;
                float nhan = 0f;
                var an = new bool[cap];
                for (int i = 0; i < cap; i++)
                {
                    int cotNhan = 2 * i;
                    an[i] = trangThai.NhanAn.Any(l => !l.IsDisposed && l.Parent == t && t.GetColumn(l) == cotNhan);   // nhãn ẩn có thể không được GetControlFromPosition trả về
                    if (!an[i] && t.GetControlFromPosition(cotNhan, 0) is Label lb) nhan += lb.PreferredSize.Width + lb.Margin.Horizontal;
                }
                float con = t.ClientSize.Width - Px(t, rongNutPx) - nhan - Px(t, 8);
                float tong = Enumerable.Range(0, cap).Where(i => !an[i]).Sum(i => trongSo[i]);
                if (tong <= 0f) tong = 1f;
                t.SuspendLayout();
                try
                {
                    float toiThieu = Px(t, 30);
                    var rong = new float[cap];
                    for (int i = 0; i < cap; i++) rong[i] = an[i] ? 0f : Math.Max(toiThieu, Math.Min(con * trongSo[i] / tong, Px(t, toiDaPx[i])));
                    float du = rong.Sum() - con;   // ô tối thiểu làm tổng vượt chỗ có: bớt đều phần trên mức tối thiểu của các ô còn lại
                    if (du > 0)
                    {
                        float coThe = Enumerable.Range(0, cap).Where(i => !an[i]).Sum(i => rong[i] - toiThieu);
                        if (coThe > 0) for (int i = 0; i < cap; i++) if (!an[i]) rong[i] -= du * (rong[i] - toiThieu) / coThe;
                    }
                    for (int i = 0; i < cap; i++)
                    {
                        var kieu = t.ColumnStyles[2 * i + 1];
                        if (kieu.SizeType != SizeType.Absolute || Math.Abs(kieu.Width - rong[i]) > 0.5f) { kieu.SizeType = SizeType.Absolute; kieu.Width = rong[i]; }
                    }
                    var kn = t.ColumnStyles[cotNut + 1];
                    float wn = Px(t, rongNutPx);
                    if (kn.SizeType != SizeType.Absolute || Math.Abs(kn.Width - wn) > 0.5f) { kn.SizeType = SizeType.Absolute; kn.Width = wn; }
                }
                finally { t.ResumeLayout(true); }
            }
            trangThai.CanLai = Can;
            t.SizeChanged += (_, _) => Can();
            t.DpiChangedAfterParent += (_, _) => Can();
            t.HandleCreated += (_, _) => Can();
            if (t.IsHandleCreated) Can();
        }


        /// <summary>
        /// Đổi 1 hàng "nhãn | ô | nhãn | ô | ... | [nút]" thành 2 hàng "NHÃN NẰM TRÊN Ô": mỗi ô được rộng cả cột (gần gấp đôi)
        /// nên không còn combo chỉ hiện "T..." trên màn hình nhỏ. Control, tên, sự kiện giữ nguyên - chỉ đổi vị trí ô lưới.
        /// Cột hiện tại 2i = nhãn thứ i, cột 2i+1 = ô thứ i, cột cuối (nếu có) = nút.
        /// </summary>
        /// <param name="cot">Kiểu + bề rộng từng cột ô (số cột = số cặp nhãn/ô).</param>
        /// <param name="rongCotNut">Bề rộng cột nút cuối (px thiết kế).</param>
        /// <param name="caoNhan">Chiều cao hàng nhãn (px thiết kế).</param>
        public static void NhanTrenO(TableLayoutPanel bang, (SizeType Kieu, float Rong)[] cot, float rongCotNut = 0, float caoNhan = 20F)
        {
            var viTri = bang.Controls.Cast<Control>().Select(c => (C: c, Cot: bang.GetColumn(c))).ToList();
            bang.SuspendLayout();
            try
            {
                if (bang.RowCount < 2) bang.RowCount = 2;
                foreach (var (c, cotCu) in viTri.OrderBy(v => v.Cot))
                {
                    int cap = cotCu / 2;
                    if (cap >= cot.Length)                       // nút cuối hàng
                    {
                        bang.SetCellPosition(c, new TableLayoutPanelCellPosition(cot.Length, 1));
                        continue;
                    }
                    bool laNhan = cotCu % 2 == 0 && c is Label;
                    bang.SetCellPosition(c, new TableLayoutPanelCellPosition(cap, laNhan ? 0 : 1));
                    if (laNhan)
                    {
                        c.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;   // sát ngay trên ô của nó
                        c.Margin = new Padding(1, 0, 6, 1);
                    }
                    else
                    {
                        c.Anchor = AnchorStyles.Left | AnchorStyles.Right;
                        c.Margin = new Padding(0, 2, 10, 2);
                    }
                }
                bang.ColumnStyles.Clear();
                foreach (var (kieu, rong) in cot) bang.ColumnStyles.Add(new ColumnStyle(kieu, rong));
                bool coNut = rongCotNut > 0;
                if (coNut) bang.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, rongCotNut));
                bang.ColumnCount = cot.Length + (coNut ? 1 : 0);
                bang.RowStyles.Clear();
                bang.RowStyles.Add(new RowStyle(SizeType.Absolute, caoNhan));
                bang.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
                bang.RowCount = 2;
            }
            finally { bang.ResumeLayout(false); }
        }
    

        // ───────────── Tự động thích ứng cho MỌI form (gắn từ Module_BieuTuongNut.ApDung) ─────────────
        /// <summary>
        /// Gắn 2 việc, chọn theo cách form được dùng (xét lúc Load, khi đã biết form là trang nhúng hay cửa sổ riêng):
        ///  - Cửa sổ riêng (TopLevel): lớn hơn vùng làm việc của màn hình (laptop 1366x768, tỷ lệ 125/150%) => thu cỡ cho vừa và hiện thanh cuộn,
        ///    không để nút/ô nằm ngoài màn hình.
        ///  - Trang nhúng có bảng dữ liệu: bảng không bị ép còn 0-2 dòng => trang hơi thấp thì hiện thanh cuộn dọc.
        /// Trang đã tự gọi CuonKhiQuaNho thì giữ nguyên (không đè).
        /// </summary>
        public static void TuDongThichUng(Form f, int rongToiThieu = 880, int soDongToiThieu = 4)
        {
            bool cuonCuaToi = false, dangChay = false, dangCho = false;
            (Size Co, int Dpi) daCanh = default;
            void DatCuon(bool bat, Size co)
            {
                if (bat)
                {
                    if (f.AutoScroll && f.AutoScrollMinSize == co) return;
                    f.AutoScroll = true; f.AutoScrollMinSize = co; cuonCuaToi = true;
                }
                else if (cuonCuaToi)
                {
                    f.AutoScrollPosition = Point.Empty;
                    f.AutoScrollMinSize = Size.Empty;
                    f.AutoScroll = false; cuonCuaToi = false;
                }
            }
            void CuaSoRieng()
            {
                if (f.WindowState != FormWindowState.Normal || f.IsDisposed) return;
                var wa = Screen.FromControl(f).WorkingArea;
                if (f.Width <= wa.Width && f.Height <= wa.Height) return;
                var noiDung = f.ClientSize;                       // cỡ nội dung đã thiết kế (đã nhân tỷ lệ)
                int w = Math.Min(f.Width, wa.Width), h = Math.Min(f.Height, wa.Height);
                if (!f.AutoScroll) { f.AutoScroll = true; f.AutoScrollMinSize = noiDung; cuonCuaToi = true; }
                f.Size = new Size(w, h);
                f.Location = new Point(Math.Clamp(f.Left, wa.Left, Math.Max(wa.Left, wa.Right - w)), Math.Clamp(f.Top, wa.Top, Math.Max(wa.Top, wa.Bottom - h)));
            }
            static void TimLuoi(Control goc, List<DataGridView> kq)
            {
                foreach (Control c in goc.Controls)
                {
                    if (c is DataGridView g) { if (g.Visible && g.Width >= 300) kq.Add(g); continue; }
                    if (c.HasChildren) TimLuoi(c, kq);
                }
            }
            void TrangNhung()
            {
                if (f.Width < 200 || f.Height < 150 || !f.Visible) return;
                if (!cuonCuaToi && f.AutoScroll) return;          // trang tự lo phần cuộn
                if (daCanh == (f.Size, f.DeviceDpi)) return;
                daCanh = (f.Size, f.DeviceDpi);
                int rong = Px(f, rongToiThieu), cao = f.Height;   // cao = khung nhìn, không đổi khi thanh cuộn hiện/ẩn
                int hienTai = cuonCuaToi ? Math.Max(cao, f.AutoScrollMinSize.Height) : cao;
                for (int lan = 0; lan < 4; lan++)
                {
                    var ds = new List<DataGridView>();
                    TimLuoi(f, ds);
                    if (ds.Count == 0) break;
                    int thieu = 0, thua = int.MaxValue;
                    foreach (var g in ds)
                    {
                        int can = (g.ColumnHeadersVisible ? g.ColumnHeadersHeight : 0) + soDongToiThieu * g.RowTemplate.Height + Px(f, 20);
                        int d = can - g.Height;
                        if (d > 0) thieu += d;
                        thua = Math.Min(thua, -d);
                    }
                    int moi;
                    if (thieu > 0) moi = hienTai + thieu;
                    else if (hienTai > cao && thua > Px(f, 8)) moi = Math.Max(cao, hienTai - thua);
                    else break;
                    moi = Math.Min(moi, cao * 3);
                    if (moi == hienTai) break;
                    hienTai = moi;
                    DatCuon(hienTai > cao || f.Width < rong, new Size(rong, hienTai));
                    f.PerformLayout();
                }
                if (hienTai > cao || f.Width < rong) DatCuon(true, new Size(rong, Math.Max(hienTai, cao)));
                else DatCuon(false, Size.Empty);
            }
            void Chay()
            {
                if (dangChay || f.IsDisposed || !f.IsHandleCreated) return;
                dangChay = true;
                try
                {
                    if (f.TopLevel) CuaSoRieng();
                    else TrangNhung();
                }
                catch (Exception ex) { System.Diagnostics.Debug.WriteLine($"[BoCucThichUng] {f.GetType().Name}: {ex.Message}"); }
                finally { dangChay = false; }
            }
            void YeuCau()
            {
                if (dangCho || f.IsDisposed || !f.IsHandleCreated) return;
                dangCho = true;
                f.BeginInvoke(new Action(() => { dangCho = false; Chay(); }));
            }
            f.Load += (_, _) => { YeuCau(); };
            f.SizeChanged += (_, _) => { if (!f.TopLevel) YeuCau(); };
            f.DpiChangedAfterParent += (_, _) => { daCanh = default; YeuCau(); };
            f.VisibleChanged += (_, _) => { if (f.Visible) YeuCau(); };
            f.Shown += (_, _) => YeuCau();
        }
    }
}
