using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Runtime.CompilerServices;

namespace PhanMemThiDua2026
{
    /// <summary>
    /// Khung "Gợi ý thao tác" dùng chung cho cả phần mềm: thẻ bo tròn, tiêu đề xanh đậm, biểu tượng theo chức năng, mũi nhọn chỉ vào nút.
    /// Thẻ luôn nằm NGOÀI nút (phía dưới, sát đáy màn hình thì lên trên) nên không che nút đang định bấm; chỉ hiện khi chuột
    /// dừng lại, bấm chuột là tắt. Không dùng ToolTip của Windows vì không bo góc / đổi màu được và hay đè lên giữa nút.
    /// Nhẹ: chỉ tạo 1 cửa sổ + 1 ảnh khi đang hiện, tắt là hủy ngay.
    /// </summary>
    internal static class Module_GoiY
    {
        private const int ChoHienMs = 600;      // lướt chuột qua hoặc bấm nhanh thì không hiện
        private const int HienItNhatMs = 4000;
        private const int NhipXetMs = 200;      // đang hiện: xét chuột còn đó không
        private const int CaoToiDaCoMui = 80;   // control cao hơn mức này (lưới, ảnh...) thì đặt thẻ dưới con trỏ, không mũi nhọn

        internal enum Mui { Khong, Tren, Duoi, Trai }   // cạnh của thẻ mang mũi nhọn

        private sealed class Muc { public string NoiDung = string.Empty; public bool BenPhai; }

        private static readonly ConditionalWeakTable<Control, Muc> _bang = new();
        private static readonly Font FontTieuDe = new(Module_HeThong.TenFontHeThong, 10f, FontStyle.Bold);
        private static readonly Font FontNoiDung = new(Module_HeThong.TenFontHeThong, 9f);
        private static readonly Dictionary<(string Loai, int Co, string Kieu), Bitmap> _bieuTuong = new();
        private static System.Windows.Forms.Timer? _hen;
        private static Control? _dich;          // control đang chờ hiện / đang hiện
        private static Module_MenuChuotPhai.CuaSoBong? _the;
        private static long _hetHan;

        /// <summary>Gán (hoặc đổi) gợi ý cho control; chuỗi rỗng = không hiện nữa.</summary>
        /// <param name="benPhai">Hiện bên phải control (thanh menu dọc) thay vì phía dưới.</param>
        public static void Gan(Control? control, string? noiDung, bool benPhai = false)
        {
            if (control == null || control.IsDisposed || control.Disposing) return;
            if (_bang.TryGetValue(control, out var muc))
            {
                muc.NoiDung = noiDung ?? string.Empty;
                muc.BenPhai = benPhai;
                if (_dich == control) An();
                return;
            }
            _bang.Add(control, new Muc { NoiDung = noiDung ?? string.Empty, BenPhai = benPhai });
            NoiSuKien(control, control);
        }

        // Ô ghép của Krypton: chuột nằm trên control con nên phải nối sự kiện cả cây con
        private static void NoiSuKien(Control nhan, Control goc)
        {
            nhan.MouseEnter += (_, _) => Hen(goc);
            nhan.MouseLeave += (_, _) => { if (_dich == goc && !ChuotDangO(goc)) An(); };
            nhan.MouseDown += (_, _) => TatThe();   // giữ _dich: bấm xong chuột còn trên nút thì không bật lại
            nhan.VisibleChanged += (_, _) => { if (_dich == goc && !goc.Visible) An(); };
            nhan.Disposed += (_, _) => { if (_dich == goc) An(); };
            foreach (Control con in nhan.Controls) NoiSuKien(con, goc);
        }

        private static bool ChuotDangO(Control c)
            => !c.IsDisposed && c.IsHandleCreated && c.Visible && c.RectangleToScreen(c.ClientRectangle).Contains(Cursor.Position);

        private static void Hen(Control goc)
        {
            if (_dich == goc && (_the != null || _hen!.Enabled)) return;
            An();
            _dich = goc;
            if (_hen == null)
            {
                _hen = new System.Windows.Forms.Timer();
                _hen.Tick += (_, _) => Nhip();
            }
            _hen.Interval = ChoHienMs;
            _hen.Start();
        }

        private static void Nhip()
        {
            var c = _dich;
            // Đang ở cửa sổ ứng dụng khác thì không bật gợi ý đè lên
            if (c == null || Form.ActiveForm == null || !ChuotDangO(c)) { An(); return; }
            if (_the != null)
            {
                if (Environment.TickCount64 >= _hetHan) TatThe();
                return;
            }
            _hen!.Stop();
            if (!_bang.TryGetValue(c, out var muc) || string.IsNullOrWhiteSpace(muc.NoiDung)) return;
            try
            {
                Hien(c, muc);
                _hetHan = Environment.TickCount64 + Math.Max(HienItNhatMs, muc.NoiDung.Length * 70);
                _hen.Interval = NhipXetMs;
                _hen.Start();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[GoiY] " + ex.Message);   // gợi ý hỏng không được ảnh hưởng thao tác
                TatThe();
            }
        }

        private static void Hien(Control c, Muc muc)
        {
            float k = Math.Max(1f, c.DeviceDpi / 96f);
            int S(float px) => (int)Math.Round(px * k);
            var man = Screen.FromControl(c).WorkingArea;
            var nut = c.RectangleToScreen(c.ClientRectangle);
            var kichThuoc = KichThuocThe(muc.NoiDung, k);
            var hinh = BieuTuongCho(c, muc.NoiDung, S(18));

            Mui mui;
            Point the;          // góc trên trái của thẻ (tính theo màn hình)
            int viTriMui = 0;   // tâm mũi nhọn, tính từ góc thẻ
            int cach = S(9);    // đủ chỗ cho mũi nhọn, thẻ không chạm nút
            if (muc.BenPhai)
            {
                mui = Mui.Trai;
                the = new Point(nut.Right + cach, Kep(nut.Top + (nut.Height - kichThuoc.Height) / 2, man.Top, man.Bottom - kichThuoc.Height));
                viTriMui = nut.Top + nut.Height / 2 - the.Y;
            }
            else
            {
                bool nho = c.Height <= CaoToiDaCoMui * k;
                var moc = nho ? nut : new Rectangle(Cursor.Position.X - S(20), Cursor.Position.Y - S(4), S(40), S(24));
                bool duoi = moc.Bottom + cach + kichThuoc.Height <= man.Bottom;
                mui = !nho ? Mui.Khong : duoi ? Mui.Tren : Mui.Duoi;
                the = new Point(Kep(moc.Left + (moc.Width - kichThuoc.Width) / 2, man.Left, man.Right - kichThuoc.Width),
                                duoi ? moc.Bottom + cach : moc.Top - cach - kichThuoc.Height);
                viTriMui = moc.Left + moc.Width / 2 - the.X;
            }

            using var anh = VeThe(muc.NoiDung, hinh, kichThuoc, mui, viTriMui, k, out var le);
            _the = new Module_MenuChuotPhai.CuaSoBong();
            _the.Hien(anh, new Point(the.X - le, the.Y - le), new IntPtr(-1));   // -1 = luôn nằm trên cùng, không giành focus
        }

        private static int Kep(int v, int nhoNhat, int lonNhat) => Math.Max(nhoNhat, Math.Min(v, lonNhat));

        // Biểu tượng dùng chung: mỗi (loại, cỡ, kiểu biểu tượng) chỉ vẽ 1 lần
        private static Bitmap BieuTuongCho(Control c, string noiDung, int co)
        {
            string loai = Module_BieuTuongNut.LoaiChoGoiY(c, noiDung);
            var khoa = (loai, co, Module_KieuIcon.HienTai);
            if (!_bieuTuong.TryGetValue(khoa, out var anh))
                _bieuTuong[khoa] = anh = Module_BieuTuongNut.VeBieuTuong(loai, co, Module_BieuTuongNut.MauCua(loai));
            return anh;
        }

        private static Size KichThuocThe(string noiDung, float k)
        {
            int S(float px) => (int)Math.Round(px * k);
            using var bmp = new Bitmap(1, 1);
            bmp.SetResolution(96 * k, 96 * k);
            using var g = Graphics.FromImage(bmp);
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            var tieuDe = g.MeasureString(Module_HeThong.Goi_Y_Thao_Tac, FontTieuDe);
            var chu = g.MeasureString(noiDung, FontNoiDung, S(300));
            int rong = S(52) + (int)Math.Ceiling(Math.Max(tieuDe.Width, chu.Width)) + S(12);
            int cao = S(9) + (int)Math.Ceiling(tieuDe.Height) + S(1) + (int)Math.Ceiling(chu.Height) + S(9);
            return new Size(rong, Math.Max(cao, S(48)));
        }

        /// <summary>Vẽ thẻ (kèm bóng) ra ảnh trong suốt; <paramref name="le"/> = lề từ mép ảnh tới mép thẻ.</summary>
        internal static Bitmap VeThe(string noiDung, Image bieuTuong, Size the, Mui mui, int viTriMui, float k, out int le)
        {
            int S(float px) => (int)Math.Round(px * k);
            le = S(12);
            var bmp = new Bitmap(the.Width + 2 * le, the.Height + 2 * le, PixelFormat.Format32bppPArgb);
            bmp.SetResolution(96 * k, 96 * k);
            using var g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            var o = new Rectangle(le, le, the.Width, the.Height);
            using var duong = DuongThe(o, S(11), mui, viTriMui, S(7));

            // Bóng mềm: vài nét viền mờ chồng lên nhau, lệch xuống dưới
            var trangThai = g.Save();
            g.TranslateTransform(0, S(2));
            for (int i = 4; i >= 1; i--)
                using (var but = new Pen(Color.FromArgb(11, 15, 40, 90), S(i * 2)) { LineJoin = LineJoin.Round })
                    g.DrawPath(but, duong);
            g.Restore(trangThai);

            using (var nen = new SolidBrush(Color.White)) g.FillPath(nen, duong);
            using (var vien = new Pen(Color.FromArgb(150, 178, 222), Math.Max(1f, k))) g.DrawPath(vien, duong);

            // Ô tròn nhạt đỡ biểu tượng
            var oHinh = new Rectangle(o.X + S(10), o.Y + S(9), S(32), S(32));
            using (var nenHinh = new SolidBrush(Color.FromArgb(232, 240, 253)))
            using (var p = Module_HinhVe.BoGocBanKinh(oHinh, S(9)))
                g.FillPath(nenHinh, p);
            g.DrawImage(bieuTuong, oHinh.X + (oHinh.Width - bieuTuong.Width) / 2, oHinh.Y + (oHinh.Height - bieuTuong.Height) / 2,
                        bieuTuong.Width, bieuTuong.Height);

            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            float x = o.X + S(50), y = o.Y + S(9);
            using (var mauTieuDe = new SolidBrush(Color.FromArgb(13, 58, 140)))   // xanh đậm cho dễ chú ý
            using (var mauChu = new SolidBrush(Color.FromArgb(55, 65, 81)))
            {
                g.DrawString(Module_HeThong.Goi_Y_Thao_Tac, FontTieuDe, mauTieuDe, x, y);
                float caoTieuDe = g.MeasureString(Module_HeThong.Goi_Y_Thao_Tac, FontTieuDe).Height;
                g.DrawString(noiDung, FontNoiDung, mauChu, new RectangleF(x, y + caoTieuDe + S(1), o.Right - x - S(6), o.Bottom - y - caoTieuDe));
            }
            return bmp;
        }

        // Khung bo tròn liền một nét với mũi nhọn
        private static GraphicsPath DuongThe(Rectangle r, int bk, Mui mui, int viTri, int nhon)
        {
            int d = bk * 2;
            var p = new GraphicsPath();
            // Tâm mũi nhọn không được lấn vào góc bo
            int x = Kep(r.Left + viTri, r.Left + bk + nhon, r.Right - bk - nhon);
            int y = Kep(r.Top + viTri, r.Top + bk + nhon, r.Bottom - bk - nhon);
            p.AddArc(r.Left, r.Top, d, d, 180, 90);
            if (mui == Mui.Tren) p.AddLines(new[] { new Point(x - nhon, r.Top), new Point(x, r.Top - nhon), new Point(x + nhon, r.Top) });
            p.AddArc(r.Right - d, r.Top, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            if (mui == Mui.Duoi) p.AddLines(new[] { new Point(x + nhon, r.Bottom), new Point(x, r.Bottom + nhon), new Point(x - nhon, r.Bottom) });
            p.AddArc(r.Left, r.Bottom - d, d, d, 90, 90);
            if (mui == Mui.Trai) p.AddLines(new[] { new Point(r.Left, y + nhon), new Point(r.Left - nhon, y), new Point(r.Left, y - nhon) });
            p.CloseFigure();
            return p;
        }

        private static void TatThe()
        {
            _hen?.Stop();
            var the = _the;
            _the = null;
            the?.Dispose();
        }

        private static void An()
        {
            TatThe();
            _dich = null;
        }
    }
}
