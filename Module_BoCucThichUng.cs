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
                foreach (var (the, le) in goc)
                {
                    if (the.IsDisposed) continue;
                    var moi = new Padding(Px(f, le.Left), Px(f, le.Top), Px(f, le.Right), Px(f, le.Bottom));
                    if (the.Padding != moi) the.Padding = moi;
                }
            }
            f.Load += (_, _) => Dat();
            f.DpiChangedAfterParent += (_, _) => Dat();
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
    }
}
