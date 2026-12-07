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

        /// <summary>
        /// Hàng "nhãn | ô | nhãn | ô | ... | nút" giữ NHÃN CÙNG HÀNG VỚI Ô (không đưa nhãn lên trên), nút Cập nhật SÁT MÉP PHẢI.
        /// Cột nhãn tự co theo chữ, cột ô chia theo trọng số nhưng không rộng quá toiDaPx[i] (màn hình rộng: phần dư dồn vào 1 cột đệm
        /// đặt trước nút, nút vẫn nằm sát phải). Màn hình nhỏ: các ô tự co theo tỷ lệ. Cột hiện tại: 2i = nhãn, 2i+1 = ô, cột cuối = nút.
        /// </summary>
        public static void MotHangNhanVaO(TableLayoutPanel t, float[] trongSo, float[] toiDaPx, float rongNutPx)
        {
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
                for (int i = 0; i < cap; i++)
                    if (t.GetControlFromPosition(2 * i, 0) is Label lb) nhan += lb.PreferredSize.Width + lb.Margin.Horizontal;
                float con = t.ClientSize.Width - Px(t, rongNutPx) - nhan - Px(t, 8);
                float tong = trongSo.Take(cap).Sum();
                t.SuspendLayout();
                try
                {
                    float toiThieu = Px(t, 30);
                    var rong = new float[cap];
                    for (int i = 0; i < cap; i++) rong[i] = Math.Max(toiThieu, Math.Min(con * trongSo[i] / tong, Px(t, toiDaPx[i])));
                    float du = rong.Sum() - con;   // ô tối thiểu làm tổng vượt chỗ có: bớt đều phần trên mức tối thiểu của các ô còn lại
                    if (du > 0)
                    {
                        float coThe = rong.Sum(r => r - toiThieu);
                        if (coThe > 0) for (int i = 0; i < cap; i++) rong[i] -= du * (rong[i] - toiThieu) / coThe;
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
            t.SizeChanged += (_, _) => Can();
            t.DpiChangedAfterParent += (_, _) => Can();
            t.HandleCreated += (_, _) => Can();
            if (t.IsHandleCreated) Can();
        }

        /// <summary>
        /// Màn hình RỘNG: không để các ô nhập giãn theo % đến mức thưa, nhãn cách xa ô (diện tích dành cho lưới). Mỗi cột ô rộng
        /// tối đa toiDaPx[i] (px thiết kế, nhân DPI) nhưng không hẹp hơn chữ nhãn của nó; phần dư dồn vào 1 cột đệm trống đặt sau
        /// cột nút cuối (nút nằm sát ô cuối). Màn hình nhỏ: cột giữ đúng tỷ lệ % cũ nên không đổi gì. Gọi SAU NhanTrenO (mỗi ô 1 cột + cột nút cuối).
        /// </summary>
        public static void GioiHanRongCot(TableLayoutPanel t, float[] toiDaPx, float rongNutPx = 0)
        {
            int n = t.ColumnCount - 1;
            if (n < 1 || toiDaPx.Length < n) return;
            var pct = new float[n];
            var codinh = new float[n];   // cột gốc rộng tuyệt đối (vd. STT): giữ nguyên, không chia theo %
            for (int i = 0; i < n; i++)
            {
                var kg = t.ColumnStyles[i];
                if (kg.SizeType == SizeType.Absolute) codinh[i] = kg.Width;
                else pct[i] = kg.SizeType == SizeType.Percent ? Math.Max(1f, kg.Width) : 1f;
            }
            float tong = Math.Max(1f, pct.Sum());
            var kieuNut = new ColumnStyle(t.ColumnStyles[n].SizeType, t.ColumnStyles[n].Width);
            t.SuspendLayout();
            try
            {
                t.ColumnCount = n + 2;
                t.ColumnStyles.Clear();
                for (int i = 0; i < n; i++) t.ColumnStyles.Add(codinh[i] > 0 ? new ColumnStyle(SizeType.Absolute, codinh[i]) : new ColumnStyle(SizeType.Percent, pct[i]));
                t.ColumnStyles.Add(kieuNut);                                     // nút cuối giữ sát các ô
                t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));   // cột đệm: nhận phần dư
            }
            finally { t.ResumeLayout(true); }
            void Can()
            {
                if (t.IsDisposed || t.ClientSize.Width <= 0) return;
                // Cột nút: đủ rộng cho chính nút (kể cả lề) - kiểu cột gốc có thể hẹp hơn nút (nút bị cắt ở màn hình hẹp)
                float rongNut = kieuNut.SizeType == SizeType.Absolute ? kieuNut.Width : 0f;
                foreach (Control c in t.Controls)
                    if (t.GetColumn(c) == n) rongNut = Math.Max(rongNut, c.Width + c.Margin.Horizontal);
                if (rongNutPx > 0)
                {
                    // Nút được yêu cầu rộng cố định: cột nút đúng cỡ đó, nút lấp đầy cột
                    rongNut = Px(t, rongNutPx);
                    foreach (Control c in t.Controls)
                        if (t.GetColumn(c) == n && c.Anchor != (AnchorStyles.Left | AnchorStyles.Right)) c.Anchor = AnchorStyles.Left | AnchorStyles.Right;
                }
                var kn = t.ColumnStyles[n];
                if (kn.SizeType != SizeType.Absolute || Math.Abs(kn.Width - rongNut) > 0.5f) { kn.SizeType = SizeType.Absolute; kn.Width = rongNut; }
                float con = t.ClientSize.Width - rongNut;
                t.SuspendLayout();
                try
                {
                    float conChia = con - codinh.Sum();
                    for (int i = 0; i < n; i++)
                    {
                        if (codinh[i] > 0) continue;   // cột cố định: giữ nguyên
                        float chia = conChia * pct[i] / tong;
                        float chuNhan = t.GetControlFromPosition(i, 0) is Label lb ? RongChuNhan(lb) * 1.1f + Px(t, 6) : 0f;   // dư chút: đo chữ lệch vài px ở DPI cao
                        float w = Math.Max(chuNhan, Math.Min(chia, Px(t, toiDaPx[i])));
                        var kieu = t.ColumnStyles[i];
                        if (kieu.SizeType != SizeType.Absolute || Math.Abs(kieu.Width - w) > 0.5f)
                        {
                            kieu.SizeType = SizeType.Absolute;
                            kieu.Width = w;
                        }
                    }
                }
                finally { t.ResumeLayout(true); }
            }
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
