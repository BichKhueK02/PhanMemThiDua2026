// Tệp gộp (2026-11-30) từ 2 module: Module_TruotMenuMuot, Module_ChuyenTrangMuot. Mỗi phần sau phần đầu bắt đầu bằng dòng "═══ Phần gộp từ ...".
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Drawing.Imaging;
namespace PhanMemThiDua2026
{
    /// <summary>
    /// Thu gọn / mở rộng menu trái của Form1_05_HeThong_KhungChinh MƯỢT kiểu web (menu trượt ra/vào, nội dung trôi theo).
    /// Vì sao không chỉ đổi PanelLeft.Width dần dần: mỗi lần đổi bề rộng, cả trang con (lưới Krypton...) phải dàn lại + vẽ lại
    /// (đo 23/11: đổi rộng ~75 ms + vẽ ~80 ms) => chạy từng bước còn giật hơn đổi một phát. Cách làm (giống LopChuyenTrang):
    ///  1) chụp vùng menu + nội dung (ảnh TRƯỚC), phủ đúng chỗ bằng cửa sổ "layered" (DWM ghép hình, không nhận chuột/focus)
    ///     và cho luồng riêng bắt đầu trượt NGAY (phản hồi tức thì như web);
    ///  2) cùng lúc luồng giao diện đổi bề rộng thật 1 lần DUY NHẤT + vẽ xong phía sau lớp phủ, rồi chụp lại màn hình (ảnh SAU).
    ///     Lớp phủ đặt WDA_EXCLUDEFROMCAPTURE (Win10 2004+) => chụp màn hình bỏ qua nó, lấy được giao diện thật nằm dưới (vài ms).
    ///     (Không kèm CAPTUREBLT vẫn chụp dính cửa sổ layered trên Win11 - đã thử.) Máy cũ: PrintWindow (~100 ms, vẽ lại cả cửa sổ);
    ///  3) mỗi khung (khớp nhịp màn hình bằng DwmFlush): dải menu rộng w(t) + nội dung đặt ngay sau mép menu, w chạy theo
    ///     đường cong Material. Chưa có ảnh SAU thì ghép từ ảnh TRƯỚC (kéo dài nền menu / mép phải nội dung); ảnh SAU về thì
    ///     nội dung dùng ngay bản đã dàn lại, dải menu HÒA DẦN sang (đổi phắt menu giữa chừng làm người dùng thấy "khựng");
    ///  4) khung cuối trùng khít giao diện thật => gỡ lớp phủ (mờ rất ngắn).
    /// Mọi lỗi / điều kiện không chắc chắn (form không active, DPI ảo hóa, vùng ra ngoài màn hình...) => đổi bề rộng tức thì như cũ.
    /// </summary>
    internal sealed class LopTruotMenu : Form
    {
        private const int ThoiGianTruotMs = 260;
        private const int ThoiGianHoaMs = 110;   // hòa từ ảnh ghép tạm sang ảnh SAU khi ảnh sau về tới
        private const int ThoiGianMoMs = 50;
        private const int ToiDaMs = 1500;   // chốt chặn: không bao giờ che giao diện lâu hơn
        /// <summary>Đang có hiệu ứng chạy (Form1_05_HeThong_KhungChinh bỏ qua bấm Thu gọn/Mở rộng liên tiếp trong lúc này).</summary>
        internal static bool DangChay;
        /// <summary>Chẩn đoán (công cụ kiểm thử đọc): thời gian từng bước của lần chạy gần nhất.</summary>
        internal static string DoCuoi = "";
        /// <summary>CHỈ để kiểm thử: khác null => lưu mọi khung ghép (ms kể từ lúc bấm, ảnh) - lớp phủ không có trong ảnh chụp màn hình.</summary>
        internal static List<(long ms, Bitmap anh)>? KiemThuKhung;
        private readonly Rectangle _vung;
        private readonly int _rongTruoc, _rongSau;
        private IntPtr _dcTruoc, _bmpTruoc, _cuTruoc;   // ảnh TRƯỚC
        private IntPtr _dcSau, _bmpSau, _cuSau;         // ảnh SAU (giao diện thật sau khi đổi bề rộng)
        private IntPtr _dcKhung, _bmpKhung, _cuKhung;   // khung hình đang hiện trên lớp phủ
        private IntPtr _dcTam, _bmpTam, _cuTam;         // khung tạm (ảnh sau) để hòa trộn
        private IntPtr _hwnd;
        private volatile bool _coAnhSau, _huyBo, _luongXong = true;
        private bool _anKhoiChup;   // lớp phủ đã được loại khỏi ảnh chụp màn hình (WDA_EXCLUDEFROMCAPTURE)
        private readonly Stopwatch _tuLucBam = Stopwatch.StartNew();
        /// <summary>
        /// Đổi bề rộng menu (thành <paramref name="rongMoi"/>) có hiệu ứng trượt. <paramref name="doiRong"/> (đổi bề rộng thật)
        /// LUÔN được gọi đúng 1 lần, kể cả khi không làm được hiệu ứng.
        /// </summary>
        public static void Chay(Form chu, Control menu, Control noiDung, int rongMoi, Action doiRong)
        {
            LopTruotMenu? lop = null;
            if (!DangChay)
            {
                try { lop = PhuAnhTruoc(chu, menu, noiDung, rongMoi); }
                catch (Exception ex) { Debug.WriteLine("[TruotMenu] phủ: " + ex.Message); lop = null; }
            }
            if (lop == null) { doiRong(); return; }
            var sw = Stopwatch.StartNew();
            try { doiRong(); }
            catch { lop._huyBo = true; lop.Huy(); throw; }
            long msDoi = sw.ElapsedMilliseconds;
            try { lop.ChupAnhSau(chu, menu); }
            catch (Exception ex) { Debug.WriteLine("[TruotMenu] chụp: " + ex.Message); lop._huyBo = true; }
            DoCuoi = $"đổi rộng {msDoi} ms | vẽ + chụp {sw.ElapsedMilliseconds - msDoi} ms | có ảnh sau: {lop._coAnhSau} | loại khỏi chụp: {lop._anKhoiChup}";
        }
        /// <summary>
        /// Biên dịch sẵn (JIT) mã hiệu ứng ở nền: lần bấm ĐẦU TIÊN không phải chờ biên dịch (cảm giác "nút không nhận").
        /// </summary>
        public static void ChuanBiNen()
        {
            Task.Run(() =>
            {
                try
                {
                    const System.Reflection.BindingFlags bf = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Static |
                        System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.DeclaredOnly;
                    foreach (var m in typeof(LopTruotMenu).GetMethods(bf))
                        if (!m.IsAbstract && !m.ContainsGenericParameters)
                            try { System.Runtime.CompilerServices.RuntimeHelpers.PrepareMethod(m.MethodHandle); } catch { }
                    DuongCong(0.5);
                }
                catch { }
            });
        }
        private static LopTruotMenu? PhuAnhTruoc(Form chu, Control menu, Control noiDung, int rongMoi)
        {
            if (!chu.Visible || chu.WindowState == FormWindowState.Minimized || !chu.IsHandleCreated) return null;
            if (!menu.IsHandleCreated || !noiDung.IsHandleCreated || !menu.Visible) return null;
            if (!ReferenceEquals(Form.ActiveForm, chu)) return null;          // chỉ khi người dùng đang thao tác trên Form1_05_HeThong_KhungChinh
            if (!LopChuyenTrang.ToaDoManHinhTinCay(chu)) return null;         // tọa độ bị ảo hóa DPI => chụp lệch chỗ
            Rectangle rMenu = menu.RectangleToScreen(menu.ClientRectangle);
            Rectangle rNoiDung = noiDung.RectangleToScreen(noiDung.ClientRectangle);
            Rectangle r = Rectangle.Union(rMenu, rNoiDung);
            // Bố cục phải đúng kiểu "menu bên trái, nội dung bên phải" (Dock Left + Fill)
            if (rMenu.Left != r.Left || rMenu.Top != r.Top || rMenu.Height != r.Height) return null;
            if (r.Width < 80 || r.Height < 40 || rongMoi < 0 || rongMoi >= r.Width || rongMoi == menu.Width) return null;
            if (!Screen.FromControl(chu).Bounds.Contains(r)) return null;    // phần ngoài màn hình chụp ra đen
            var lop = new LopTruotMenu(r, menu.Width, rongMoi) { Owner = chu };
            if (!lop.Hien()) { lop.Dispose(); return null; }
            DangChay = true;
            lop._luongXong = false;
            new Thread(lop.LamTruot) { IsBackground = true, Priority = ThreadPriority.Highest, Name = "TruotMenuMuot" }.Start();
            return lop;
        }
        private LopTruotMenu(Rectangle vung, int rongTruoc, int rongSau)
        {
            _vung = vung;
            _rongTruoc = rongTruoc;
            _rongSau = rongSau;
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            Bounds = vung;
        }
        protected override CreateParams CreateParams
        {
            get
            {
                var cp = base.CreateParams;
                // layered | không hiện Alt+Tab | không lấy focus | chuột xuyên qua
                cp.ExStyle |= 0x00080000 | 0x00000080 | 0x08000000 | 0x00000020;
                return cp;
            }
        }
        protected override bool ShowWithoutActivation => true;
        protected override void OnPaintBackground(PaintEventArgs e) { }
        protected override void OnPaint(PaintEventArgs e) { }
        private bool Hien()
        {
            _hwnd = Handle;
            IntPtr man = GetDC(IntPtr.Zero);
            try
            {
                TaoDc(man, _vung.Width, _vung.Height, out _dcTruoc, out _bmpTruoc, out _cuTruoc);
                TaoDc(man, _vung.Width, _vung.Height, out _dcSau, out _bmpSau, out _cuSau);
                TaoDc(man, _vung.Width, _vung.Height, out _dcKhung, out _bmpKhung, out _cuKhung);
                TaoDc(man, _vung.Width, _vung.Height, out _dcTam, out _bmpTam, out _cuTam);
                if (!BitBlt(_dcTruoc, 0, 0, _vung.Width, _vung.Height, man, _vung.X, _vung.Y, SRCCOPY)) return false;
            }
            finally { ReleaseDC(IntPtr.Zero, man); }
            BitBlt(_dcKhung, 0, 0, _vung.Width, _vung.Height, _dcTruoc, 0, 0, SRCCOPY);
            if (!CapNhat(255)) return false;                        // có hình TRƯỚC khi hiện => không chớp
            try { _anKhoiChup = SetWindowDisplayAffinity(_hwnd, 0x11 /*WDA_EXCLUDEFROMCAPTURE*/); } catch { _anKhoiChup = false; }
            ShowWindow(_hwnd, 4 /*SW_SHOWNOACTIVATE*/);
            GetWindowRect(_hwnd, out var thuc);
            if (Rectangle.FromLTRB(thuc.L, thuc.T, thuc.R, thuc.B) != _vung) { ShowWindow(_hwnd, 0); return false; }
            return true;
        }
        /// <summary>Bề rộng thật đã đổi xong phía sau lớp phủ: vẽ xong ngay rồi chụp màn hình (bỏ qua lớp phủ) làm ảnh SAU.</summary>
        private void ChupAnhSau(Form chu, Control menu)
        {
            if (IsDisposed || chu.IsDisposed) { _huyBo = true; return; }
            Rectangle rMenu = menu.RectangleToScreen(menu.ClientRectangle);
            if (menu.Width != _rongSau || rMenu.Left != _vung.Left || rMenu.Top != _vung.Top) { _huyBo = true; return; }
            // Vẽ đồng bộ toàn bộ rồi chờ DWM ghép xong khung đó => màn hình (dưới lớp phủ) đã là giao diện mới
            RedrawWindow(chu.Handle, IntPtr.Zero, IntPtr.Zero, RDW_INVALIDATE | RDW_ERASE | RDW_ALLCHILDREN | RDW_UPDATENOW);
            try { DwmFlush(); } catch { }
            bool ok;
            if (_anKhoiChup)
            {
                // Lớp phủ đã loại khỏi ảnh chụp => chụp màn hình ra đúng giao diện thật bên dưới
                IntPtr man = GetDC(IntPtr.Zero);
                try { ok = BitBlt(_dcSau, 0, 0, _vung.Width, _vung.Height, man, _vung.X, _vung.Y, SRCCOPY); }
                finally { ReleaseDC(IntPtr.Zero, man); }
            }
            else ok = ChupBangPrintWindow(chu);
            GdiFlush();
            if (ok) _coAnhSau = true; else _huyBo = true;
        }
        /// <summary>Máy không hỗ trợ WDA_EXCLUDEFROMCAPTURE: vẽ cả vùng khách của Form1_05_HeThong_KhungChinh qua DWM rồi cắt đúng vùng.</summary>
        private bool ChupBangPrintWindow(Form chu)
        {
            Size khach = chu.ClientSize;
            Point goc = chu.PointToScreen(Point.Empty);
            int lx = _vung.X - goc.X, ly = _vung.Y - goc.Y;
            if (lx < 0 || ly < 0 || lx + _vung.Width > khach.Width || ly + _vung.Height > khach.Height) return false;
            IntPtr man = GetDC(IntPtr.Zero);
            IntPtr dc = IntPtr.Zero, bmp = IntPtr.Zero, cu = IntPtr.Zero;
            try
            {
                TaoDc(man, khach.Width, khach.Height, out dc, out bmp, out cu);
                if (!PrintWindow(chu.Handle, dc, 0x1 /*PW_CLIENTONLY*/ | 0x2 /*PW_RENDERFULLCONTENT*/)) return false;
                return BitBlt(_dcSau, 0, 0, _vung.Width, _vung.Height, dc, lx, ly, SRCCOPY);
            }
            finally { XoaDc(ref dc, ref bmp, cu); ReleaseDC(IntPtr.Zero, man); }
        }
        private void LuuKhungKiemThu()
        {
            var ds = KiemThuKhung;
            if (ds == null) return;
            var anh = new Bitmap(_vung.Width, _vung.Height, System.Drawing.Imaging.PixelFormat.Format32bppRgb);
            using (var g = Graphics.FromImage(anh)) { IntPtr d = g.GetHdc(); BitBlt(d, 0, 0, _vung.Width, _vung.Height, _dcKhung, 0, 0, SRCCOPY); g.ReleaseHdc(d); }
            lock (ds) ds.Add((_tuLucBam.ElapsedMilliseconds, anh));
        }
        private void LamTruot()
        {
            var sw = Stopwatch.StartNew();
            try
            {
                bool moRong = _rongSau > _rongTruoc;
                // Thanh menu đang ẩn hẳn (kiểu Cổ điển) thì không có nền menu để kéo dài => chờ ảnh SAU rồi mới trượt
                if (_rongTruoc < 8)
                    while (!_coAnhSau && !_huyBo && !IsDisposed && sw.ElapsedMilliseconds < ToiDaMs) ChoKhungSau();
                // Trượt + chuyển dần ảnh: mép menu chạy theo đường cong chuẩn Material (0.4, 0, 0.2, 1) - khởi động êm, dừng êm.
                // Ảnh SAU về tới (giữa chừng) thì KHÔNG đổi phắt mà hòa dần từ ảnh ghép tạm sang ảnh sau trong ThoiGianHoaMs
                // => không có cú "nhảy" thanh icon -> menu đầy đủ / chữ -> icon. Khung cuối trùng khít giao diện thật.
                var swTruot = Stopwatch.StartNew();
                long tCoSau = -1;
                while (!_huyBo && !IsDisposed && sw.ElapsedMilliseconds < ToiDaMs)
                {
                    long ms = swTruot.ElapsedMilliseconds;
                    double t = Math.Min(1, ms / (double)ThoiGianTruotMs);
                    int w = (int)Math.Round(_rongTruoc + (_rongSau - _rongTruoc) * DuongCong(t));
                    double k = 0;
                    if (_coAnhSau)
                    {
                        if (tCoSau < 0) tCoSau = _rongTruoc < 8 ? -ThoiGianHoaMs : ms;   // đã chờ sẵn ảnh sau => dùng luôn
                        k = Math.Min(1, (ms - tCoSau) / (double)ThoiGianHoaMs);
                    }
                    VeKhung(w, moRong, k);
                    CapNhat(255);
                    LuuKhungKiemThu();
                    if (t >= 1 && k >= 1) break;
                    ChoKhungSau();
                }
                // Khung cuối = giao diện thật => mờ rất nhanh rồi gỡ (chỉ để che nếu giao diện vừa tự đổi gì đó)
                var swMo = Stopwatch.StartNew();
                while (!_huyBo && !IsDisposed && sw.ElapsedMilliseconds < ToiDaMs + ThoiGianMoMs)
                {
                    double t = Math.Min(1, swMo.ElapsedMilliseconds / (double)ThoiGianMoMs);
                    CapNhat((int)(255 * (1 - t)));
                    if (t >= 1) break;
                    ChoKhungSau();
                }
                if (!IsDisposed) CapNhat(0);
            }
            catch { }
            _luongXong = true;
            try { if (!IsDisposed && IsHandleCreated) BeginInvoke(new Action(Huy)); } catch { }
        }
        /// <summary>cubic-bezier(0.4, 0, 0.2, 1) (đường cong "standard" của Material, như transition CSS của các trang web).</summary>
        private static double DuongCong(double x)
        {
            if (x <= 0) return 0;
            if (x >= 1) return 1;
            const double x1 = 0.4, y1 = 0, x2 = 0.2, y2 = 1;
            static double B(double u, double a, double b) => 3 * (1 - u) * (1 - u) * u * a + 3 * (1 - u) * u * u * b + u * u * u;
            double lo = 0, hi = 1, s = x;
            for (int i = 0; i < 24; i++) { s = (lo + hi) / 2; if (B(s, x1, x2) < x) lo = s; else hi = s; }
            return B(s, y1, y2);
        }
        /// <summary>
        /// Ghép 1 khung bề rộng menu w. Nội dung: có ảnh SAU (k &gt; 0) là dùng ngay nội dung đã dàn lại - KHÔNG hòa trộn, vì
        /// 2 bố cục khác nhau chồng lên thành "bóng ma" (nút/cột nhân đôi, đã thử). Dải menu: hòa dần ảnh tạm -> ảnh sau theo
        /// <paramref name="k"/> (chữ mờ dần thành icon / icon thành menu đầy đủ).
        /// </summary>
        private void VeKhung(int w, bool moRong, double k)
        {
            int W = _vung.Width, H = _vung.Height;
            w = Math.Clamp(w, 0, W);
            GhepNoiDung(_dcKhung, w, k > 0);
            if (w > 0)
            {
                if (k >= 1) GhepMenu(_dcKhung, w, moRong, true);
                else
                {
                    GhepMenu(_dcKhung, w, moRong, false);
                    if (k > 0)
                    {
                        GhepMenu(_dcTam, w, moRong, true);
                        var blend = new TronNative { BlendOp = 0, BlendFlags = 0, SourceConstantAlpha = (byte)Math.Clamp((int)(k * 255), 0, 255), AlphaFormat = 0 };
                        GdiAlphaBlend(_dcKhung, 0, 0, w, H, _dcTam, 0, 0, w, H, blend);
                    }
                }
            }
            GdiFlush();
        }
        /// <summary>Dải menu rộng w từ ảnh TRƯỚC hoặc ảnh SAU.</summary>
        private void GhepMenu(IntPtr dich, int w, bool moRong, bool sau)
        {
            int H = _vung.Height;
            IntPtr nguon = sau ? _dcSau : _dcTruoc;
            int rNguon = sau ? _rongSau : _rongTruoc;            // bề rộng menu trong ảnh nguồn
            bool laMenuDayDu = moRong == sau;                    // ảnh nguồn là menu ĐẦY ĐỦ (rộng) hay thanh icon (hẹp)
            if (laMenuDayDu) BitBlt(dich, 0, 0, w, H, nguon, 0, 0, SRCCOPY);   // menu đầy đủ bị cắt / lộ dần theo mép
            else if (rNguon < 8)
            {
                // Menu ẩn hẳn (Cổ điển): không có thanh icon => dùng menu đầy đủ của ảnh kia, cắt theo mép
                BitBlt(dich, 0, 0, w, H, sau ? _dcTruoc : _dcSau, 0, 0, SRCCOPY);
            }
            else
            {
                // Thanh icon + kéo dài nền menu (cột trong phần đệm sát mép phải), giữ đường mép
                int mep = Math.Min(2, rNguon);
                BitBlt(dich, 0, 0, Math.Min(w, rNguon), H, nguon, 0, 0, SRCCOPY);
                if (w > rNguon)
                {
                    StretchBlt(dich, rNguon - mep, 0, w - rNguon, H, nguon, Math.Max(0, rNguon - 4), 0, 1, H, SRCCOPY);
                    BitBlt(dich, w - mep, 0, mep, H, nguon, rNguon - mep, 0, SRCCOPY);
                }
            }
        }
        /// <summary>Nội dung đặt từ mép menu w; thừa thì cắt bên phải, thiếu thì kéo dài cột mép phải.</summary>
        private void GhepNoiDung(IntPtr dich, int w, bool sau)
        {
            int W = _vung.Width, H = _vung.Height;
            int con = W - w;
            if (con <= 0) return;
            IntPtr nguon = sau ? _dcSau : _dcTruoc;
            int rNguon = sau ? _rongSau : _rongTruoc;
            int rongNd = W - rNguon;
            BitBlt(dich, w, 0, Math.Min(con, rongNd), H, nguon, rNguon, 0, SRCCOPY);
            int thieu = con - rongNd;
            if (thieu > 0) StretchBlt(dich, w + rongNd, 0, thieu, H, nguon, W - 1, 0, 1, H, SRCCOPY);
        }
        private static void ChoKhungSau()
        {
            // Khớp nhịp làm tươi màn hình (60/120/144 Hz); DWM không chạy => ngủ ~1 khung
            try { if (DwmFlush() == 0) return; } catch { }
            Thread.Sleep(8);
        }
        private bool CapNhat(int alpha)
        {
            var dst = new DiemNative { X = _vung.X, Y = _vung.Y };
            var size = new CoNative { Cx = _vung.Width, Cy = _vung.Height };
            var src = new DiemNative();
            var blend = new TronNative { BlendOp = 0, BlendFlags = 0, SourceConstantAlpha = (byte)Math.Clamp(alpha, 0, 255), AlphaFormat = 0 };
            return UpdateLayeredWindow(_hwnd, IntPtr.Zero, ref dst, ref size, _dcKhung, ref src, 0, ref blend, 2 /*ULW_ALPHA*/);
        }
        private void Huy()
        {
            if (IsDisposed) return;
            DangChay = false;
            try { Close(); } catch { }
            Dispose();
        }
        protected override void Dispose(bool disposing)
        {
            if (disposing && !_luongXong)
            {
                // Luồng trượt còn chạy (vd. Form1_05_HeThong_KhungChinh đóng giữa chừng): báo dừng và chờ nó xong trước khi xóa DC/ảnh nó đang dùng
                _huyBo = true;
                var sw = Stopwatch.StartNew();
                while (!_luongXong && sw.ElapsedMilliseconds < 500) Thread.Sleep(5);
            }
            if (disposing) DangChay = false;
            if (_luongXong)
            {
                XoaDc(ref _dcTruoc, ref _bmpTruoc, _cuTruoc);
                XoaDc(ref _dcSau, ref _bmpSau, _cuSau);
                XoaDc(ref _dcKhung, ref _bmpKhung, _cuKhung);
                XoaDc(ref _dcTam, ref _bmpTam, _cuTam);
            }
            base.Dispose(disposing);
        }
        private static void TaoDc(IntPtr man, int w, int h, out IntPtr dc, out IntPtr bmp, out IntPtr cu)
        {
            dc = CreateCompatibleDC(man);
            bmp = CreateCompatibleBitmap(man, w, h);
            cu = SelectObject(dc, bmp);
        }
        private static void XoaDc(ref IntPtr dc, ref IntPtr bmp, IntPtr cu)
        {
            if (dc != IntPtr.Zero)
            {
                if (cu != IntPtr.Zero) SelectObject(dc, cu);
                DeleteDC(dc); dc = IntPtr.Zero;
            }
            if (bmp != IntPtr.Zero) { DeleteObject(bmp); bmp = IntPtr.Zero; }
        }
        // ====== Win32 ======
        private const int SRCCOPY = 0x00CC0020;
        private const uint RDW_INVALIDATE = 0x1, RDW_ERASE = 0x4, RDW_ALLCHILDREN = 0x80, RDW_UPDATENOW = 0x100;
        [StructLayout(LayoutKind.Sequential)] private struct DiemNative { public int X, Y; }
        [StructLayout(LayoutKind.Sequential)] private struct CoNative { public int Cx, Cy; }
        [StructLayout(LayoutKind.Sequential)] private struct TronNative { public byte BlendOp, BlendFlags, SourceConstantAlpha, AlphaFormat; }
        [StructLayout(LayoutKind.Sequential)] private struct ChuNhatNative { public int L, T, R, B; }
        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool UpdateLayeredWindow(IntPtr hwnd, IntPtr hdcDst, ref DiemNative pptDst, ref CoNative psize,
            IntPtr hdcSrc, ref DiemNative pprSrc, int crKey, ref TronNative pblend, int dwFlags);
        [DllImport("user32.dll")] private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);
        [DllImport("user32.dll")] private static extern bool GetWindowRect(IntPtr h, out ChuNhatNative r);
        [DllImport("user32.dll")] private static extern IntPtr GetDC(IntPtr hWnd);
        [DllImport("user32.dll")] private static extern int ReleaseDC(IntPtr hWnd, IntPtr hdc);
        [DllImport("user32.dll")] private static extern bool RedrawWindow(IntPtr hWnd, IntPtr lprcUpdate, IntPtr hrgnUpdate, uint flags);
        [DllImport("dwmapi.dll")] private static extern int DwmFlush();
        [DllImport("user32.dll")] private static extern bool SetWindowDisplayAffinity(IntPtr hWnd, uint affinity);
        [DllImport("user32.dll")] private static extern bool PrintWindow(IntPtr hwnd, IntPtr hdc, uint flags);
        [DllImport("gdi32.dll")] private static extern IntPtr CreateCompatibleDC(IntPtr hdc);
        [DllImport("gdi32.dll")] private static extern IntPtr CreateCompatibleBitmap(IntPtr hdc, int w, int h);
        [DllImport("gdi32.dll")] private static extern bool DeleteDC(IntPtr hdc);
        [DllImport("gdi32.dll")] private static extern IntPtr SelectObject(IntPtr hdc, IntPtr h);
        [DllImport("gdi32.dll")] private static extern bool DeleteObject(IntPtr h);
        [DllImport("gdi32.dll")] private static extern bool GdiFlush();
        [DllImport("gdi32.dll")]
        private static extern bool GdiAlphaBlend(IntPtr hdcDest, int x, int y, int w, int h, IntPtr hdcSrc, int sx, int sy, int sw, int sh, TronNative blend);
        [DllImport("gdi32.dll")]
        private static extern bool BitBlt(IntPtr hdcDest, int x, int y, int w, int h, IntPtr hdcSrc, int sx, int sy, int rop);
        [DllImport("gdi32.dll")]
        private static extern bool StretchBlt(IntPtr hdcDest, int x, int y, int w, int h, IntPtr hdcSrc, int sx, int sy, int sw, int sh, int rop);
    }
}

// ════════════════════ Phần gộp từ Module_ChuyenTrangMuot.cs (2026-11-30) ════════════════════
namespace PhanMemThiDua2026
{
    /// <summary>
    /// Hiệu ứng chuyển trang mờ dần kiểu web cho Form1_05_HeThong_KhungChinh (kiểu giao diện "Hiện đại").
    /// Vì sao cần: chuyển trang = ẩn trang cũ + hiện trang mới + vẽ lại cả trang (đo 23/11/2026: 50–125 ms, chủ yếu vẽ lưới
    /// Krypton) => người dùng thấy "đứng hình rồi nhảy cóc". Không làm nhanh hơn được nhiều, nhưng có thể CHE đi:
    ///  1) BatDau: chụp vùng nội dung đang hiển thị (BitBlt màn hình ~vài ms) và phủ lên đúng chỗ bằng 1 cửa sổ "layered"
    ///     (không nhận chuột, không lấy focus, thuộc Form1_05_HeThong_KhungChinh);
    ///  2) trang mới dựng + vẽ PHÍA SAU lớp phủ (không thấy cảnh vẽ dở);
    ///  3) KetThuc: lớp phủ mờ dần ~160 ms (chỉ đổi độ trong suốt bằng UpdateLayeredWindow — DWM ghép hình, gần như không tốn CPU)
    ///     rồi tự hủy. Quá 600 ms (luồng giao diện bận) thì hủy ngay, không bao giờ che trang mới lâu.
    /// Mọi lỗi đều bỏ qua => chuyển trang như cũ.
    /// </summary>
    internal sealed class LopChuyenTrang : Form
    {
        private int ThoiGianMoMs = 160;   // ảnh trang CŨ: mờ 160 ms; ảnh trang ĐÍCH (giống trang thật): mờ ngắn hơn
        private const int ToiDaMs = 600;
        private Bitmap? _anh;   // ảnh của NGƯỜI GỌI (chỉ mượn để tạo HBITMAP, không hủy)
        private readonly System.Windows.Forms.Timer _timer = new() { Interval = 15 };
        private readonly Stopwatch _dong = new();
        private readonly Stopwatch _tong = Stopwatch.StartNew();
        private IntPtr _memDc, _hBmp, _cu;
        // Chẩn đoán (đọc bằng công cụ kiểm thử): số lớp phủ đã tạo / đã hủy, thời điểm hủy gần nhất (ms kể từ lúc tạo)
        internal static int DemTao, DemHuy;
        /// <summary>CHỈ để kiểm thử: tắt hẳn hiệu ứng (so sánh có/không).</summary>
        internal static bool TatDeKiemThu;
        internal static string ViTriCuoi = "";   // chẩn đoán: vị trí mong muốn / thực tế của lớp phủ
        internal static long MsTonTaiCuoi;
        private Rectangle _vung;
        /// <summary>
        /// Chụp vùng nội dung đang hiển thị (BitBlt màn hình, vài ms). Trả null nếu không nên/không thể
        /// (form ẩn, thu nhỏ, không phải cửa sổ đang được dùng...). Người gọi giữ và tự hủy ảnh.
        /// </summary>
        public static Bitmap? ChupVung(Control vungNoiDung, out Rectangle vungManHinh)
        {
            vungManHinh = Rectangle.Empty;
            if (TatDeKiemThu) return null;
            try
            {
                var f = vungNoiDung.FindForm();
                if (f == null || !f.Visible || f.WindowState == FormWindowState.Minimized || !vungNoiDung.IsHandleCreated) return null;
                if (!ReferenceEquals(Form.ActiveForm, f)) return null;             // chỉ khi người dùng đang thao tác trên Form1_05_HeThong_KhungChinh
                if (!ToaDoManHinhTinCay(f)) return null;                           // tọa độ bị Windows "ảo hóa DPI" => chụp lệch chỗ
                Rectangle r = vungNoiDung.RectangleToScreen(vungNoiDung.ClientRectangle);
                r.Intersect(Screen.FromControl(f).Bounds);
                if (r.Width < 40 || r.Height < 40) return null;
                var anh = new Bitmap(r.Width, r.Height, PixelFormat.Format32bppRgb);
                using (var g = Graphics.FromImage(anh)) g.CopyFromScreen(r.Location, Point.Empty, r.Size);
                vungManHinh = r;
                return anh;
            }
            catch (Exception ex) { Debug.WriteLine("[ChuyenTrangMuot] chụp: " + ex.Message); return null; }
        }
        /// <summary>
        /// Phủ ảnh <paramref name="anh"/> lên đúng vùng màn hình (hiện NGAY, DWM ghép hình — không chờ luồng giao diện).
        /// Lớp phủ chép ảnh sang bộ nhớ riêng => người gọi vẫn giữ/hủy ảnh của mình bình thường.
        /// </summary>
        public static LopChuyenTrang? BatDau(Form chu, Bitmap anh, Rectangle vungManHinh, int thoiGianMoMs = 160)
        {
            try
            {
                if (anh.Width != vungManHinh.Width || anh.Height != vungManHinh.Height) return null;
                var lop = new LopChuyenTrang(anh, vungManHinh) { Owner = chu, ThoiGianMoMs = Math.Clamp(thoiGianMoMs, 40, 400) };
                if (!lop.Hien()) { lop.Dispose(); return null; }
                DemTao++;
                return lop;
            }
            catch (Exception ex) { Debug.WriteLine("[ChuyenTrangMuot] " + ex.Message); return null; }
        }
        private LopChuyenTrang(Bitmap anh, Rectangle vung)
        {
            _anh = anh;
            _vung = vung;
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            Bounds = vung;
            _timer.Tick += (s, e) => BuocMo();
        }
        protected override CreateParams CreateParams
        {
            get
            {
                var cp = base.CreateParams;
                // layered (ghép hình bằng DWM) | không hiện Alt+Tab | không lấy focus | chuột xuyên qua
                cp.ExStyle |= 0x00080000 | 0x00000080 | 0x08000000 | 0x00000020;
                return cp;
            }
        }
        protected override bool ShowWithoutActivation => true;
        protected override void OnPaintBackground(PaintEventArgs e) { }
        protected override void OnPaint(PaintEventArgs e) { }
        private bool Hien()
        {
            _ = Handle;   // tạo cửa sổ (chưa hiện)
            _memDc = CreateCompatibleDC(IntPtr.Zero);
            _hBmp = _anh!.GetHbitmap();
            _cu = SelectObject(_memDc, _hBmp);
            _anh = null;                                            // đã chép sang HBITMAP riêng: không giữ ảnh của người gọi
            if (!CapNhat(255)) return false;                        // có hình TRƯỚC khi hiện => không chớp
            ShowWindow(Handle, 4 /*SW_SHOWNOACTIVATE*/);
            GetWindowRect(Handle, out var thuc);
            var rThuc = Rectangle.FromLTRB(thuc.L, thuc.T, thuc.R, thuc.B);
            ViTriCuoi = $"muốn {_vung} | thực {rThuc} | Bounds {Bounds}";
            // Lớp phủ không nằm ĐÚNG vùng nội dung (lệch DPI giữa các màn hình...) => gỡ ngay: thà chuyển trang thường còn hơn
            // phủ một mảng ảnh lệch chỗ lên thanh menu / nội dung (người dùng thấy menu trái "thòi ra thụt vào").
            if (rThuc != _vung) { ShowWindow(Handle, 0 /*SW_HIDE*/); return false; }
            return true;
        }
        /// <summary>
        /// true khi tọa độ màn hình của form là px THẬT: luồng chạy ở chế độ Per-Monitor và DPI của cửa sổ = DPI màn hình chứa nó.
        /// Sai một trong hai (đổi tỷ lệ 125% -> 100% chưa đăng xuất, exe bị đặt "Override high DPI scaling" trong Compatibility,
        /// cửa sổ đang vắt giữa 2 màn hình khác tỷ lệ) thì Windows co giãn tọa độ => ảnh chụp và lớp phủ lệch khỏi vùng nội dung.
        /// Máy cũ không có các API này => giữ hành vi cũ.
        /// </summary>
        internal static bool ToaDoManHinhTinCay(Form f)
        {
            try
            {
                if (GetAwarenessFromDpiAwarenessContext(GetThreadDpiAwarenessContext()) != 2 /*DPI_AWARENESS_PER_MONITOR_AWARE*/) return false;
                uint dpiCuaSo = GetDpiForWindow(f.Handle);
                IntPtr man = MonitorFromWindow(f.Handle, 2 /*MONITOR_DEFAULTTONEAREST*/);
                if (dpiCuaSo == 0 || man == IntPtr.Zero || GetDpiForMonitor(man, 0 /*MDT_EFFECTIVE_DPI*/, out uint dx, out _) != 0) return true;
                return dx == dpiCuaSo && f.DeviceDpi == (int)dpiCuaSo;
            }
            catch (EntryPointNotFoundException) { return true; }
            catch (DllNotFoundException) { return true; }
        }
        [DllImport("user32.dll")] private static extern IntPtr GetThreadDpiAwarenessContext();
        [DllImport("user32.dll")] private static extern int GetAwarenessFromDpiAwarenessContext(IntPtr ctx);
        [DllImport("user32.dll")] private static extern uint GetDpiForWindow(IntPtr hwnd);
        [DllImport("user32.dll")] private static extern IntPtr MonitorFromWindow(IntPtr hwnd, uint flags);
        [DllImport("shcore.dll")] private static extern int GetDpiForMonitor(IntPtr hmon, int type, out uint dpiX, out uint dpiY);
        private bool CapNhat(int alpha)
        {
            var dst = new DiemNative { X = _vung.X, Y = _vung.Y };
            var size = new CoNative { Cx = _vung.Width, Cy = _vung.Height };
            var src = new DiemNative();
            var blend = new TronNative { BlendOp = 0, BlendFlags = 0, SourceConstantAlpha = (byte)Math.Clamp(alpha, 0, 255), AlphaFormat = 0 };
            IntPtr h = _hwnd != IntPtr.Zero ? _hwnd : Handle;   // luồng làm mờ dùng hwnd đã lưu (không gọi Control.Handle khác luồng)
            return UpdateLayeredWindow(h, IntPtr.Zero, ref dst, ref size, _memDc, ref src, 0, ref blend, 2 /*ULW_ALPHA*/);
        }
        /// <summary>Trang mới đã dựng + vẽ xong phía sau: bắt đầu mờ dần rồi tự hủy.</summary>
        public void KetThuc()
        {
            if (IsDisposed) return;
            if (_tong.ElapsedMilliseconds > ToiDaMs) { Huy(); return; }
            _hwnd = Handle;
            // Làm mờ trên LUỒNG RIÊNG: ngay sau khi chuyển, trang mới thường nạp dữ liệu làm luồng giao diện bận => bộ đếm của
            // luồng giao diện không chạy được và lớp phủ đứng yên che trang mới (đo: tới 1,2 giây). UpdateLayeredWindow chỉ đổi độ
            // trong suốt (không gửi thông điệp vào cửa sổ) nên gọi từ luồng khác được; hủy cửa sổ vẫn chuyển về luồng giao diện.
            var luong = new Thread(LamMoNen) { IsBackground = true, Priority = ThreadPriority.AboveNormal, Name = "ChuyenTrangMuot" };
            luong.Start();
        }
        private IntPtr _hwnd;
        private volatile bool _daMoXong;
        private void LamMoNen()
        {
            var sw = Stopwatch.StartNew();
            try
            {
                while (!IsDisposed)
                {
                    double t = sw.ElapsedMilliseconds / (double)ThoiGianMoMs;
                    if (t >= 1) break;
                    double e = 1 - Math.Pow(1 - t, 2);              // chậm dần cuối
                    CapNhat((int)(255 * (1 - e)));
                    Thread.Sleep(12);
                }
                if (!IsDisposed) CapNhat(0);                        // trong suốt hẳn (vô hình, chuột xuyên qua)
            }
            catch { }
            _daMoXong = true;
            try { if (!IsDisposed && IsHandleCreated) BeginInvoke(new Action(Huy)); } catch { }
        }
        private void BuocMo()
        {
            // (Dự phòng — không dùng nữa: làm mờ chạy ở luồng riêng LamMoNen)
            if (IsDisposed || !_daMoXong) return;
            Huy();
        }
        private void Huy()
        {
            if (IsDisposed) return;
            DemHuy++;
            MsTonTaiCuoi = _tong.ElapsedMilliseconds;
            _timer.Stop();
            try { Close(); } catch { }
            Dispose();
        }
        protected override void Dispose(bool disposing)
        {
            // Luồng làm mờ còn chạy (vd. Form1_05_HeThong_KhungChinh đóng giữa chừng): chờ tối đa ~ThoiGianMoMs để nó xong trước khi xóa DC/ảnh nó đang dùng
            if (disposing && _hwnd != IntPtr.Zero && !_daMoXong)
            {
                var sw = Stopwatch.StartNew();
                while (!_daMoXong && sw.ElapsedMilliseconds < ThoiGianMoMs + 100) Thread.Sleep(5);
            }
            if (disposing)
            {
                _timer.Stop(); _timer.Dispose();
            }
            if (_memDc != IntPtr.Zero)
            {
                if (_cu != IntPtr.Zero) SelectObject(_memDc, _cu);
                DeleteDC(_memDc); _memDc = IntPtr.Zero;
            }
            if (_hBmp != IntPtr.Zero) { DeleteObject(_hBmp); _hBmp = IntPtr.Zero; }
            base.Dispose(disposing);
        }
        // ====== Win32 ======
        [StructLayout(LayoutKind.Sequential)] private struct DiemNative { public int X, Y; }
        [StructLayout(LayoutKind.Sequential)] private struct CoNative { public int Cx, Cy; }
        [StructLayout(LayoutKind.Sequential)] private struct TronNative { public byte BlendOp, BlendFlags, SourceConstantAlpha, AlphaFormat; }
        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool UpdateLayeredWindow(IntPtr hwnd, IntPtr hdcDst, ref DiemNative pptDst, ref CoNative psize,
            IntPtr hdcSrc, ref DiemNative pprSrc, int crKey, ref TronNative pblend, int dwFlags);
        [DllImport("user32.dll")] private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);
        [StructLayout(LayoutKind.Sequential)] private struct ChuNhatNative { public int L, T, R, B; }
        [DllImport("user32.dll")] private static extern bool GetWindowRect(IntPtr h, out ChuNhatNative r);
        [DllImport("gdi32.dll")] private static extern IntPtr CreateCompatibleDC(IntPtr hdc);
        [DllImport("gdi32.dll")] private static extern bool DeleteDC(IntPtr hdc);
        [DllImport("gdi32.dll")] private static extern IntPtr SelectObject(IntPtr hdc, IntPtr h);
        [DllImport("gdi32.dll")] private static extern bool DeleteObject(IntPtr h);
    }
}
