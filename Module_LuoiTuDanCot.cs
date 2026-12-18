// TÓM TẮT MODULE Module_LuoiTuDanCot (tự sinh bằng công cụ quét Roslyn E:\25. TomTatModule, không sửa tay, chạy lại công cụ để cập nhật)
// Khai báo: Module_LuoiTuDanCot (static class)
// Được dùng ở 2 tệp: 1 form, 1 module.
//    Các form gọi: Form2_2_PhanLoai_DanhSach
//    Các module gọi: Module_BieuTuong
//
// 1. Hàm Ap được gọi ở 1 tệp:
//    - Form2_2_PhanLoai_DanhSach, trong hàm: CanChinhBang
//
// 2. Hàm GanChoForm được gọi ở 1 tệp:
//    - Module_BieuTuong, trong hàm: ApDung
// HẾT TÓM TẮT MODULE Module_LuoiTuDanCot
using System.Runtime.CompilerServices;

namespace PhanMemThiDua2026
{
    //TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026
    /// <summary>
    /// Tự dãn độ rộng cột "Đơn vị" của mọi lưới theo chuỗi dài nhất đang có, để tên đơn vị không bị cắt.
    /// Tên đơn vị do người dùng đặt nên dài ngắn không biết trước: mỗi lần dữ liệu đổi, chỉ đo vài chuỗi DÀI NHẤT
    /// (chọn theo số ký tự, O(n) rẻ) bằng TextRenderer rồi đặt độ rộng. Chỉ đổi FillWeight (lưới Fill) hoặc Width (lưới khác),
    /// không đổi dữ liệu, không ghi gì ra ngoài. Mỗi cột trần 45% bề ngang lưới để không đẩy các cột còn lại ra khỏi màn hình.
    /// Tên còn dài hơn trần đó thì CHỈ dòng ấy xuống dòng và cao thêm (không cắt chữ); dòng ngắn giữ nguyên chiều cao.
    /// </summary>
    internal static class Module_LuoiTuDanCot
    {
        private const int SoChuoiDai = 4;          // đo vài chuỗi dài nhất (độ rộng không tỉ lệ tuyệt đối với số ký tự)
        private const int LeTrongO = 24;           // lề ô + viền + dự phòng (ở 96 DPI)
        private const double TranTheoLuoi = 0.45;

        private static readonly ConditionalWeakTable<DataGridView, object> DaGan = new();
        private static readonly ConditionalWeakTable<DataGridViewColumn, TrongSo> TrongSoGoc = new();
        private static readonly ConditionalWeakTable<DataGridViewRow, object> DongDaXuongDong = new();   // dòng do module này làm cao

        /// <summary>Gắn cho mọi lưới đang có trong form (gọi từ TuDongThichUng; lưới tạo muộn được bắt khi form Load/Shown).</summary>
        public static void GanChoForm(Form f)
        {
            void Quet() { if (!f.IsDisposed) QuetLuoi(f); }
            f.Load += (_, _) => Quet();
            f.Shown += (_, _) => Quet();
            f.ControlAdded += (_, e) => { if (e.Control != null) QuetLuoi(e.Control); };
        }

        private static void QuetLuoi(Control goc)
        {
            if (goc is DataGridView g) { Gan(g); return; }
            foreach (Control c in goc.Controls) QuetLuoi(c);
            goc.ControlAdded -= KhiThemDieuKhien; goc.ControlAdded += KhiThemDieuKhien;
        }
        private static void KhiThemDieuKhien(object? s, ControlEventArgs e) { if (e.Control != null) QuetLuoi(e.Control); }

        private static void Gan(DataGridView g)
        {
            if (DaGan.TryGetValue(g, out _)) return;
            DaGan.Add(g, new object());
            bool cho = false;
            void YeuCau()
            {
                if (cho || g.IsDisposed || !g.IsHandleCreated) return;
                cho = true;
                g.BeginInvoke(new Action(() => { cho = false; if (!g.IsDisposed) Ap(g); }));
            }
            g.DataBindingComplete += (_, _) => { if (g.Visible && g.IsHandleCreated && !g.IsDisposed) Ap(g); else YeuCau(); };   // ngay lúc nạp xong, trước lần vẽ kế => không thấy lưới nhảy
            g.RowsAdded += (_, _) => YeuCau();
            g.RowsRemoved += (_, _) => YeuCau();
            g.CellValueChanged += (_, _) => YeuCau();
            g.ColumnAdded += (_, _) => YeuCau();
            g.SizeChanged += (_, _) => YeuCau();
            g.VisibleChanged += (_, _) => { if (g.Visible) YeuCau(); };
            g.HandleCreated += (_, _) => YeuCau();
            if (g.IsHandleCreated) YeuCau();
            // Tiêu đề cột rớt nhiều dòng (cột hẹp, tỷ lệ 150%) => nới hàng tiêu đề cho đủ (16/12). Hoãn + gộp như trên.
            bool choTieuDe = false;
            void YeuCauTieuDe()
            {
                if (choTieuDe || g.IsDisposed || !g.IsHandleCreated) return;
                choTieuDe = true;
                g.BeginInvoke(new Action(() => { choTieuDe = false; NoiTieuDe(g); }));
            }
            g.ColumnWidthChanged += (_, _) => YeuCauTieuDe();
            g.ColumnHeadersHeightChanged += (_, _) => YeuCauTieuDe();
            g.ColumnAdded += (_, _) => YeuCauTieuDe();
            g.DataBindingComplete += (_, _) => YeuCauTieuDe();
            g.VisibleChanged += (_, _) => { if (g.Visible) YeuCauTieuDe(); };
            g.HandleCreated += (_, _) => YeuCauTieuDe();
            if (g.IsHandleCreated) YeuCauTieuDe();
        }

        /// <summary>
        /// Hàng tiêu đề cột đủ cao cho tiêu đề DÀI NHẤT khi đã xuống dòng theo bề rộng cột (đo bằng phông tiêu đề thật).
        /// Chỉ NỚI lên, không bao giờ hạ thấp cái form đã đặt; tối đa 4 dòng chữ. Lưới AutoSize tiêu đề tự lo => bỏ qua.
        /// </summary>
        public static void NoiTieuDe(DataGridView g)
        {
            try
            {
                if (g.IsDisposed || !g.Visible || !g.ColumnHeadersVisible || g.Width < 100
                    || g.ColumnHeadersHeightSizeMode == DataGridViewColumnHeadersHeightSizeMode.AutoSize) return;
                // Phông kiểu ô (form hay đặt đậm ở đây) và phông Krypton: đo bằng cả hai, lấy kết quả lớn hơn
                var cacFont = new List<Font> { g.ColumnHeadersDefaultCellStyle.Font ?? g.Font };
                Padding dem = g.ColumnHeadersDefaultCellStyle.Padding;
                if (g is Krypton.Toolkit.KryptonDataGridView kg)
                {
                    var nd = kg.StateCommon.HeaderColumn.Content;
                    if (nd.GetContentShortTextFont(Krypton.Toolkit.PaletteState.Normal) is { } fk) cacFont.Add(fk);
                    var p = nd.Padding;
                    dem = new Padding(Math.Max(0, p.Left), Math.Max(0, p.Top), Math.Max(0, p.Right), Math.Max(0, p.Bottom));
                }
                float k = g.DeviceDpi / 96f;
                int du = (int)Math.Round(8 * k);   // viền + dự phòng
                const TextFormatFlags Co = TextFormatFlags.WordBreak | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix;
                int can = 0;
                foreach (DataGridViewColumn c in g.Columns)
                {
                    if (!c.Visible || string.IsNullOrEmpty(c.HeaderText)) continue;
                    int rong = Math.Max(1, c.Width - dem.Horizontal - du);
                    foreach (var font in cacFont)
                        can = Math.Max(can, Math.Min(TextRenderer.MeasureText(c.HeaderText, font, new Size(rong, int.MaxValue), Co).Height, font.Height * 4));
                }
                if (can == 0) return;
                can += dem.Vertical + du;
                if (can > g.ColumnHeadersHeight) g.ColumnHeadersHeight = can;
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine("[LuoiTuDanCot] tiêu đề " + g.Name + ": " + ex.Message); }
        }

        private sealed class TrongSo { public float Goc, DaDat; public int MinGoc = -1, MinDaDat; }
        private static readonly ConditionalWeakTable<DataGridView, string> ChuKyLanTruoc = new();   // dấu vết lần áp trước: không đổi thì khỏi làm lại (đỡ vẽ lại)

        /// <summary>Đọc giá trị ô KHÔNG làm dòng bị "tách riêng" (lưới nhiều nghìn dòng giữ nguyên dòng dùng chung => nhanh, nhẹ RAM).</summary>
        /// <summary>
        /// Các dòng cần đọc. Lưới thường: tất cả (đọc thẳng từ nguồn, không tốn). Lưới VirtualMode: đọc một ô là "tách" dòng + gọi CellValueNeeded,
        /// với hàng nghìn dòng rất chậm/nặng => chỉ lấy mẫu (đầu danh sách + rải đều); khi xuống dòng chỉ xét các dòng đang hiện.
        /// </summary>
        private static IEnumerable<int> DongCanDoc(DataGridView g, bool choXuongDong)
        {
            int n = g.Rows.Count;
            if (!g.VirtualMode)
            {
                for (int i = 0; i < n; i++) if (i != g.NewRowIndex) yield return i;
                yield break;
            }
            if (choXuongDong)
            {
                int dau = Math.Max(0, g.FirstDisplayedScrollingRowIndex), cuoi = Math.Min(n, dau + g.DisplayedRowCount(true) + 1);
                for (int i = dau; i < cuoi; i++) yield return i;
                yield break;
            }
            const int Dau = 200, Rai = 200;
            for (int i = 0; i < Math.Min(n, Dau); i++) yield return i;
            if (n > Dau) { int buoc = Math.Max(1, (n - Dau) / Rai); for (int i = Dau; i < n; i += buoc) yield return i; }
        }

        private static Func<int, string?> TaoDoc(DataGridView g, int cot)
        {
            try
            {
                // Lưới gắn nguồn dữ liệu: đọc thẳng từ nguồn (không động tới dòng của lưới), tra cột MỘT lần rồi đọc theo chỉ số
                string ten = g.Columns[cot].DataPropertyName;
                if (!string.IsNullOrEmpty(ten) && g.DataSource != null)
                {
                    System.Collections.IList? ds = g.DataSource switch
                    {
                        BindingSource bs => bs.List,
                        System.ComponentModel.IListSource ls => ls.GetList(),
                        System.Collections.IList l => l,
                        _ => null
                    };
                    if (ds is System.Data.DataView dv && dv.Table != null && dv.Table.Columns.Contains(ten))
                    {
                        var dc = dv.Table.Columns[ten]!;
                        return i => i < dv.Count ? dv[i].Row[dc]?.ToString() : null;
                    }
                    if (ds != null && ds.Count > 0 && ds[0] != null && ds[0] is not System.Data.DataRowView)
                    {
                        var tt = System.ComponentModel.TypeDescriptor.GetProperties(ds[0]!)[ten];
                        if (tt != null) return i => i < ds.Count && ds[i] != null ? tt.GetValue(ds[i]!)?.ToString() : null;
                    }
                }
            }
            catch { }
            return i => { try { return g.Rows[i].Cells[cot].Value?.ToString(); } catch { return null; } };   // không nguồn: đọc ô như thường
        }

        /// <summary>
        /// Cột chứa tên đơn vị: tiêu đề/tên cột nói về đơn vị/tập thể, HOẶC phần lớn ô trùng tên đơn vị người dùng đã khai báo
        /// (cột tên khác như "Tên tập thể", "Trực thuộc"... vẫn nhận ra; tên đơn vị đổi theo chế độ CBCS/Tân binh/Học viên vẫn đúng).
        /// </summary>
        private static bool LaCotDonVi(DataGridView g, DataGridViewColumn c, HashSet<string> tenDonVi)
        {
            string ten = (c.Name ?? "") + "|" + (c.DataPropertyName ?? "");
            if (ten.Contains("DonVi", StringComparison.OrdinalIgnoreCase) || ten.Contains("TapThe", StringComparison.OrdinalIgnoreCase)) return true;
            string tieuDe = c.HeaderText ?? "";
            if (tieuDe.Contains("đơn vị", StringComparison.OrdinalIgnoreCase) || tieuDe.Contains("tập thể", StringComparison.OrdinalIgnoreCase)) return true;
            if (tenDonVi.Count == 0 || c is DataGridViewButtonColumn || c is DataGridViewCheckBoxColumn || c is DataGridViewImageColumn) return false;
            var doc = TaoDoc(g, c.Index);
            int coGiaTri = 0, trung = 0, buoc = Math.Max(1, g.Rows.Count / 60);
            for (int r = 0; r < g.Rows.Count && coGiaTri < 60; r += buoc)
            {
                string t = (doc(r) ?? "").Trim();
                if (t.Length == 0) continue;
                coGiaTri++;
                if (tenDonVi.Contains(t)) trung++;
            }
            return coGiaTri >= 1 && trung * 10 >= coGiaTri * 6;   // từ 60% ô là tên đơn vị
        }

        private static HashSet<string> LayTenDonVi()
        {
            try { return new HashSet<string>(Module_DonVi.GetDanhSachDonVi(), StringComparer.Ordinal); }
            catch { return new HashSet<string>(); }
        }

        /// <summary>Đo và đặt độ rộng các cột Đơn vị của một lưới (gọi trực tiếp được nếu cần).</summary>
        public static void Ap(DataGridView g)
        {
            if (g.IsDisposed || !g.Visible || g.Width < 100) return;
            var cacCot = new List<DataGridViewColumn>();
            var tenDonVi = LayTenDonVi();
            foreach (DataGridViewColumn c in g.Columns) if (c.Visible && LaCotDonVi(g, c, tenDonVi)) cacCot.Add(c);
            if (cacCot.Count == 0) return;

            Font font = g.DefaultCellStyle.Font ?? g.Font;
            if (g is Krypton.Toolkit.KryptonDataGridView kg)
                font = kg.StateCommon.DataCell.Content.GetContentShortTextFont(Krypton.Toolkit.PaletteState.Normal) ?? font;
            const TextFormatFlags Co = TextFormatFlags.NoPadding | TextFormatFlags.SingleLine;
            int le = (int)Math.Round(LeTrongO * g.DeviceDpi / 96.0);
            int tran = Math.Max(120, (int)(g.ClientSize.Width * TranTheoLuoi));

            var tinhDo = new List<(DataGridViewColumn Cot, double RongMotKyTu)>();
            g.SuspendLayout();
            try
            {
                foreach (var c in cacCot)
                {
                    // Cột tự chia (Fill ở mức lưới hoặc mức cột) hay cột rộng cố định; các kiểu AllCells/DisplayedCells... đã tự vừa chữ => bỏ qua
                    bool laFill = c.AutoSizeMode == DataGridViewAutoSizeColumnMode.Fill
                        || (c.AutoSizeMode == DataGridViewAutoSizeColumnMode.NotSet && g.AutoSizeColumnsMode == DataGridViewAutoSizeColumnsMode.Fill);
                    bool coDinh = !laFill && (c.AutoSizeMode == DataGridViewAutoSizeColumnMode.None
                        || (c.AutoSizeMode == DataGridViewAutoSizeColumnMode.NotSet && g.AutoSizeColumnsMode == DataGridViewAutoSizeColumnsMode.None));
                    if (!laFill && !coDinh) continue;

                    // Chọn vài chuỗi dài nhất theo số ký tự rồi mới đo (tránh đo cả nghìn dòng)
                    var doc = TaoDoc(g, c.Index);
                    // Tên đơn vị lặp rất nhiều => gom chuỗi KHÁC NHAU rồi lấy vài chuỗi dài nhất để đo
                    var khacNhau = new HashSet<string>(StringComparer.Ordinal);
                    foreach (int ri in DongCanDoc(g, false))
                    {
                        string? s = doc(ri);
                        if (!string.IsNullOrEmpty(s)) khacNhau.Add(s);
                    }
                    var dai = khacNhau.OrderByDescending(x => x.Length).Take(SoChuoiDai).ToList();
                    int rong = 0;
                    foreach (string s in dai) rong = Math.Max(rong, TextRenderer.MeasureText(s, font, Size.Empty, Co).Width);
                    int can = rong == 0 ? 0 : Math.Min(rong + le, tran);
                    if (rong > 0) tinhDo.Add((c, rong / (double)Math.Max(1, dai[0].Length)));

                    // Giá trị "gốc" = cái nơi khác (form) đặt; chỉ nới lên trên đó, nơi khác đặt lại thì lấy làm gốc mới
                    var tt = TrongSoGoc.GetValue(c, k => new TrongSo { Goc = laFill ? k.FillWeight : k.Width, DaDat = laFill ? k.FillWeight : k.Width });
                    float hienTai = laFill ? c.FillWeight : c.Width;
                    if (Math.Abs(hienTai - tt.DaDat) > 0.01f) tt.Goc = hienTai;
                    if (laFill)
                    {
                        // Lưới Fill của WinForms chia lệch (cột cuối bị bóp) khi chỉ dùng MinimumWidth => chỉ đặt FillWeight cho cột này
                        // sao cho phần chia theo tỷ lệ ra đúng độ rộng cần, các cột khác giữ nguyên tỷ trọng của chúng.
                        float khac = 0; int codinhKhac = 0;
                        foreach (DataGridViewColumn o in g.Columns)
                        {
                            if (!o.Visible || o == c) continue;
                            bool oFill = o.AutoSizeMode == DataGridViewAutoSizeColumnMode.Fill
                                || (o.AutoSizeMode == DataGridViewAutoSizeColumnMode.NotSet && g.AutoSizeColumnsMode == DataGridViewAutoSizeColumnsMode.Fill);
                            if (!oFill) codinhKhac += o.Width;
                            else if (!cacCot.Contains(o)) khac += o.FillWeight;
                        }
                        int dungDuoc = g.ClientSize.Width - (g.RowHeadersVisible ? g.RowHeadersWidth : 0) - codinhKhac;
                        float moi = can > 0 && khac > 0 && dungDuoc > can + 40 ? Math.Max(tt.Goc, khac * can / (dungDuoc - can)) : tt.Goc;
                        moi = Math.Max(1f, moi);
                        if (Math.Abs(c.FillWeight - moi) > 0.01f) c.FillWeight = moi;   // không đổi thì không đụng (đỡ bố trí lại/vẽ lại)
                        tt.DaDat = c.FillWeight;
                        // Tỷ trọng đã đúng nhưng các cột khác chạm MinimumWidth riêng của chúng thì phần chia vẫn lệch => chặn dưới cho chính cột này
                        if (tt.MinGoc < 0 || c.MinimumWidth != tt.MinDaDat) tt.MinGoc = c.MinimumWidth;
                        tt.MinDaDat = can > 0 && dungDuoc > can + 40 ? Math.Max(tt.MinGoc, can) : tt.MinGoc;
                        if (c.MinimumWidth != tt.MinDaDat) c.MinimumWidth = tt.MinDaDat;
                    }
                    else
                    {
                        int moi = (int)Math.Max(tt.Goc, can);
                        if (c.Width != moi) c.Width = moi;
                        tt.DaDat = c.Width;
                    }
                }
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine($"[LuoiTuDanCot] {ex.Message}"); }
            finally { g.ResumeLayout(); }

            // Độ rộng thật của cột (lưới Fill chỉ chốt sau khi bố trí) => dòng nào vẫn dài hơn thì xuống dòng
            if (g.AutoSizeRowsMode != DataGridViewAutoSizeRowsMode.None) return;   // lưới đã tự lo chiều cao dòng
            try
            {
                g.PerformLayout();
                string dau = (g.VirtualMode ? g.FirstDisplayedScrollingRowIndex + "v" : "") + g.Rows.Count + "|" + g.ClientSize.Width + "|" + g.DeviceDpi + "|" + string.Join(",", cacCot.Select(x => x.Width + ":" + (tinhDo.FirstOrDefault(t => t.Cot == x).RongMotKyTu)));
                if (ChuKyLanTruoc.TryGetValue(g, out var cu) && cu == dau) return;   // không có gì đổi => không làm lại, không vẽ lại
                ChuKyLanTruoc.Remove(g); ChuKyLanTruoc.Add(g, dau);
                XuongDongDongDai(g, cacCot, tinhDo, font, le);
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine($"[LuoiTuDanCot/xuong dong] {ex.Message}"); }
        }

        private static void XuongDongDongDai(DataGridView g, List<DataGridViewColumn> cacCot, List<(DataGridViewColumn Cot, double RongMotKyTu)> tinhDo, Font font, int le)
        {
            const TextFormatFlags Co = TextFormatFlags.NoPadding | TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl;
            int caoMau = g.RowTemplate.Height;
            int le2 = Math.Max(6, caoMau - font.Height);                  // phần đệm trên+dưới của một dòng thường
            var doc = cacCot.ToDictionary(c => c, c => TaoDoc(g, c.Index));
            var vua1Dong = new Dictionary<(string, int), bool>();          // (chuỗi, độ rộng ô) => vừa 1 dòng? (tên đơn vị lặp nhiều)
            var dem = new Dictionary<DataGridViewColumn, int>();
            foreach (var (cot, kt) in tinhDo) dem[cot] = (int)Math.Max(1, (cot.Width - le) / Math.Max(1.0, kt * 1.3));   // dưới số ký tự chắc chắn vừa

            g.SuspendLayout();
            try
            {
                foreach (int ri in DongCanDoc(g, true))
                {
                    var dong = g.Rows.SharedRow(ri);
                    bool daTach = dong.Index >= 0;                        // dòng đã tách riêng (do module này hoặc nơi khác)
                    int can = 0;
                    bool coXuong = false;
                    foreach (var c in cacCot)
                    {
                        if (!dem.TryGetValue(c, out int chac)) continue;
                        string? t = doc[c](ri);
                        if (string.IsNullOrEmpty(t) || t.Length <= chac) continue;       // chắc chắn vừa 1 dòng, khỏi đo
                        int rongCo = Math.Max(20, c.Width - le);
                        if (!vua1Dong.TryGetValue((t, rongCo), out bool vua))
                            vua1Dong[(t, rongCo)] = vua = TextRenderer.MeasureText(t, font, Size.Empty, TextFormatFlags.NoPadding | TextFormatFlags.SingleLine).Width <= rongCo;
                        if (vua) continue;
                        int caoChu = TextRenderer.MeasureText(t, font, new Size(rongCo, 0), Co).Height;
                        can = Math.Max(can, caoChu + le2);
                        coXuong = true;
                    }
                    if (!coXuong && !daTach) continue;                    // phần lớn dòng: không đụng tới (giữ dòng dùng chung)
                    var r = g.Rows[ri];                                   // chỉ tới đây mới tách dòng
                    bool daCo = DongDaXuongDong.TryGetValue(r, out _);
                    if (coXuong && (can > r.Height || (daCo && can != r.Height)))
                    {
                        foreach (var c in cacCot)
                        {
                            string? t = doc[c](ri);
                            if (!string.IsNullOrEmpty(t) && dem.TryGetValue(c, out int chac) && t.Length > chac) r.Cells[c.Index].Style.WrapMode = DataGridViewTriState.True;
                        }
                        r.Height = can;
                        if (!daCo) DongDaXuongDong.Add(r, new object());
                    }
                    else if (!coXuong && daCo)
                    {
                        foreach (var c in cacCot) r.Cells[c.Index].Style.WrapMode = DataGridViewTriState.NotSet;
                        r.Height = caoMau;
                        DongDaXuongDong.Remove(r);
                    }
                }
            }
            finally { g.ResumeLayout(); }
        }
    }
}
