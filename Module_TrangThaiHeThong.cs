//Yêu mèo cam
#nullable enable
using Microsoft.VisualBasic.Devices;
using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
namespace PhanMemThiDua2026
{
    internal static class Module_TrangThaiHeThong
    {
        private static readonly ToolTip _sharedToolTip = new ToolTip
        {
            AutoPopDelay = 10000,
            InitialDelay = 500,
            ReshowDelay = 100,
            ShowAlways = true
        };
        private static string _cachedCpuName = string.Empty;
        private static readonly Color MauNen = Color.FromArgb(244, 247, 251);
        private static readonly Color MauThe = Color.White;
        private static readonly Color MauChu = Color.FromArgb(35, 47, 62);
        private static readonly Color MauPhu = Color.FromArgb(105, 119, 138);
        private static readonly Color MauXanh = Color.FromArgb(37, 99, 235);
        private static readonly Color MauXanhLa = Color.FromArgb(5, 150, 105);
        private static readonly Color MauHienDaiHeThong = Color.FromArgb(34, 197, 94);    // xanh lá
        private static readonly Color MauHienDaiApp = Color.FromArgb(239, 68, 68);      // đỏ
        private static readonly Color MauVien = Color.FromArgb(225, 232, 241);
        private static string FontUI
        {
            get
            {
                try
                {
                    string tenFont = Module_HeThong.TenFontHeThong;
                    if (!string.IsNullOrWhiteSpace(tenFont))
                        return tenFont;
                }
                catch { }
                return Module_HeThong.TenFontHeThong;
            }
        }
        // Thanh trạng thái đã từng ghi (Form1_6_HeThong_TrangChu dựng sẵn TRƯỚC khi đăng nhập => nhãn chưa có giờ truy cập).
        // Đăng nhập xong (SessionInfo.ThoiGianDangNhap đổi) thì LamMoiTatCa() ghi lại các nhãn này.
        private static readonly List<(WeakReference<StatusStrip> Status, WeakReference<ToolStripStatusLabel> Label)> _daGhi = new();
        public static void LamMoiTatCa()
        {
            List<(StatusStrip, ToolStripStatusLabel)> ds = new();
            lock (_daGhi)
            {
                _daGhi.RemoveAll(x => !x.Status.TryGetTarget(out var s) || s.IsDisposed || !x.Label.TryGetTarget(out _));
                foreach (var x in _daGhi)
                    if (x.Status.TryGetTarget(out var s) && x.Label.TryGetTarget(out var l)) ds.Add((s, l));
            }
            foreach (var (s, l) in ds)
            {
                if (!s.IsHandleCreated) continue;   // chưa có handle: lần ghi đầu tiên (khi hiện) sẽ tự đúng
                CapNhatStatusCSDL(s, l);
            }
        }
        public static void CapNhatStatusCSDL(StatusStrip status, ToolStripStatusLabel label)
        {
            if (status == null || label == null ||
                status.IsDisposed || label.IsDisposed)
                return;
            lock (_daGhi)
            {
                bool daCo = _daGhi.Exists(x => x.Status.TryGetTarget(out var s) && ReferenceEquals(s, status)
                                              && x.Label.TryGetTarget(out var l) && ReferenceEquals(l, label));
                if (!daCo) _daGhi.Add((new WeakReference<StatusStrip>(status), new WeakReference<ToolStripStatusLabel>(label)));
            }
            try
            {
                if (status.InvokeRequired)
                {
                    try
                    {
                        status.BeginInvoke(new Action(
                            () => CapNhatStatusCSDL(status, label)));
                    }
                    catch (ObjectDisposedException) { }
                    catch (InvalidOperationException) { }
                    return;
                }
                bool csdlSanSang =
                    Module_DanduongGPS.KiemTraTrangThaiSanSangCuaHeThongCSDL();
                DateTime thoiGianDangNhap = SessionInfo.ThoiGianDangNhap;
                // Chưa đăng nhập: bỏ hẳn phần thời gian (không ghi "(chưa đăng nhập)")
                string thoiGianStr = thoiGianDangNhap == default
                    ? ""
                    : $"Truy cập lúc {thoiGianDangNhap:hh:mm tt}, ngày {thoiGianDangNhap:dd/M/yyyy}";
                string phanThoiGian = thoiGianStr.Length > 0 ? " | " + thoiGianStr : "";
                string tenMay = Environment.MachineName;
                string tenUser = Environment.UserName;
                label.Text = csdlSanSang
                    ? $"Đang kết nối CSDL | User: {tenUser}{phanThoiGian}"
                    : $"Mất kết nối | User: {tenUser}{phanThoiGian}";
                label.ForeColor = csdlSanSang ? Color.DarkGreen : Color.DarkRed;
                status.BackColor = csdlSanSang
                    ? Color.FromArgb(220, 248, 198)
                    : Color.FromArgb(255, 224, 224);
                _sharedToolTip.SetToolTip(
                    status,
                    $"Máy tính: {tenMay}\n" +
                    $"Tài khoản Windows: {tenUser}" +
                    (thoiGianStr.Length > 0 ? "\nPhiên kết nối: " + thoiGianStr : ""));
            }
            catch (ObjectDisposedException) { }
            catch (InvalidOperationException) { }
            catch (Exception ex)
            {
                Debug.WriteLine($"CapNhatStatusCSDL Error: {ex}");
            }
        }
        private static GraphicsPath GetRoundedRectanglePath(Rectangle rect, int radius)
        {
            var path = new GraphicsPath();
            int d = radius * 2;
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
        // Pha trộn màu a -> b theo tỷ lệ t (0..1), giữ nguyên độ trong suốt của a
        private static Color PhaMau(Color a, Color b, float t)
        {
            t = Math.Clamp(t, 0f, 1f);
            return Color.FromArgb(
                a.A,
                (int)Math.Round(a.R + (b.R - a.R) * t),
                (int)Math.Round(a.G + (b.G - a.G) * t),
                (int)Math.Round(a.B + (b.B - a.B) * t));
        }
        // Vẽ "thẻ" kiểu web: nền phẳng, bóng đổ mềm phía dưới, bo góc 14px, viền mảnh.
        // Dùng chung cho 2 thẻ RAM và thẻ danh sách cấu hình (gọi trong Paint của thẻ).
        private static void VeTheWeb(Graphics g, int w, int h)
        {
            if (w < 24 || h < 30) return;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var nen = new SolidBrush(MauNen))
                g.FillRectangle(nen, 0, 0, w, h);
            var the = new Rectangle(3, 2, w - 7, h - 9);
            for (int k = 3; k >= 1; k--)
            {
                var rs = new Rectangle(the.X - k, the.Y - k + 2, the.Width + 2 * k, the.Height + 2 * k);
                using (var duongBong = GetRoundedRectanglePath(rs, 14 + k))
                using (var bong = new SolidBrush(Color.FromArgb(12 - 2 * k, 15, 23, 42)))
                    g.FillPath(bong, duongBong);
            }
            using (var duongThe = GetRoundedRectanglePath(the, 14))
            using (var nenThe = new SolidBrush(MauThe))
            using (var vien = new Pen(MauVien, 1f))
            {
                g.FillPath(nenThe, duongThe);
                g.DrawPath(vien, duongThe);
            }
        }
        // Ẩn thanh cuộn ngang của ListView (cột đã được co vừa khung nên không cần)
        [DllImport("user32.dll")]
        private static extern bool ShowScrollBar(IntPtr hWnd, int wBar, bool bShow);
        private const int SB_HORZ = 0;
        public static string LayUUIDMayTinh()
        {
            try
            {
                string rawSysInfo =
                    Environment.MachineName +
                    Environment.UserDomainName +
                    Environment.UserName +
                    Environment.ProcessorCount;
                // 16 ký tự HOA đầu của mã băm = 8 byte đầu (giống hệt BitConverter.ToString().Replace("-","").Substring(0,16) trước đây)
                return "SYS-" + Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(rawSysInfo)), 0, 8);
            }
            catch
            {
                return $"SYS-{Environment.MachineName}";
            }
        }
        public static void NhungFormVaoTabPage(Control targetContainer)
        {
            if (targetContainer == null ||
                targetContainer.IsDisposed ||
                targetContainer.Disposing)
                return;
            try
            {
                Form_TaskManagerMini? taskForm =
                    targetContainer.Controls
                        .OfType<Form_TaskManagerMini>()
                        .FirstOrDefault(f => !f.IsDisposed);
                if (taskForm == null)
                {
                    taskForm = new Form_TaskManagerMini
                    {
                        TopLevel = false,
                        FormBorderStyle = FormBorderStyle.None,
                        Dock = DockStyle.Fill,
                        ShowInTaskbar = false,
                        StartPosition = FormStartPosition.Manual
                    };
                    targetContainer.SuspendLayout();
                    try
                    {
                        targetContainer.Controls.Add(taskForm);
                        taskForm.Dock = DockStyle.Fill;
                        taskForm.Show();
                        taskForm.BringToFront();
                    }
                    finally
                    {
                        targetContainer.ResumeLayout(true);
                    }
                }
                else
                {
                    taskForm.Dock = DockStyle.Fill;
                    if (!ReferenceEquals(taskForm.Parent, targetContainer))
                    {
                        taskForm.Parent?.Controls.Remove(taskForm);
                        targetContainer.Controls.Add(taskForm);
                    }
                    if (!taskForm.Visible)
                        taskForm.Show();
                    taskForm.BringToFront();
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"NhungFormVaoTabPage Error: {ex}");
                MessageBox.Show(
                    targetContainer.FindForm(),
                    "Không thể hiển thị giao diện giám sát hệ thống.\n\n" +
                    ex.GetType().Name + ": " + ex.Message,
                    "Lỗi giao diện",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        private static string LayUngDungDocExcel()
        {
            try
            {
                using (var key =
                    Microsoft.Win32.Registry.ClassesRoot.OpenSubKey(".xlsx"))
                {
                    if (key != null)
                    {
                        string? progId = key.GetValue("")?.ToString();
                        if (!string.IsNullOrEmpty(progId))
                        {
                            if (progId.IndexOf(
                                "Excel", StringComparison.OrdinalIgnoreCase) >= 0)
                                return "Microsoft Office - Microsoft Excel";
                            if (progId.IndexOf(
                                "WPS", StringComparison.OrdinalIgnoreCase) >= 0)
                                return "WPS Office";
                            if (progId.IndexOf(
                                    "opendocument.spreadsheet",
                                    StringComparison.OrdinalIgnoreCase) >= 0 ||
                                progId.IndexOf(
                                    "LibreOffice",
                                    StringComparison.OrdinalIgnoreCase) >= 0)
                                return "LibreOffice / OpenOffice";
                            using (var progIdKey =
                                Microsoft.Win32.Registry.ClassesRoot.OpenSubKey(progId))
                            {
                                string? appName = progIdKey?.GetValue("")?.ToString();
                                if (!string.IsNullOrWhiteSpace(appName))
                                    return appName;
                            }
                            return progId;
                        }
                    }
                }
                return "Chưa cài đặt phần mềm đọc Excel";
            }
            catch
            {
                return "Không thể xác định (Khóa quyền truy cập Registry)";
            }
        }
        private static string GetCpuName()
        {
            if (!string.IsNullOrWhiteSpace(_cachedCpuName))
                return _cachedCpuName;
            try
            {
                _cachedCpuName =
                    Environment.GetEnvironmentVariable("PROCESSOR_IDENTIFIER")
                    ?? "Unknown CPU";
            }
            catch
            {
                _cachedCpuName = "Unknown CPU";
            }
            return _cachedCpuName;
        }
        private static string LayDotNetRuntime()
        {
            try { return RuntimeInformation.FrameworkDescription; }
            catch { return ".NET Unknown"; }
        }
        // Tên Windows dễ đọc: bản dựng >= 22000 là Windows 11 (không đọc Registry)
        private static string LayWindowsVersionChiTiet()
        {
            try
            {
                Version v = Environment.OSVersion.Version;
                if (v.Major == 10)
                    return $"{(v.Build >= 22000 ? "Windows 11" : "Windows 10")} (bản dựng {v.Build})";
                return RuntimeInformation.OSDescription;
            }
            catch { return Environment.OSVersion.ToString(); }
        }
        private static string LayKienTruc(Architecture a) => a switch
        {
            Architecture.X64 => "64-bit (x64)",
            Architecture.X86 => "32-bit (x86)",
            Architecture.Arm64 => "64-bit (ARM64)",
            Architecture.Arm => "32-bit (ARM)",
            _ => a.ToString()
        };
        private static string LayMaNenTang()
        {
            try { return RuntimeInformation.RuntimeIdentifier; }
            catch { return "win"; }
        }
        private static string LayPhienBanPhanMem()
        {
            try { return Module_PhienBan.SoftwareVersion; }
            catch { return Application.ProductVersion; }
        }
        // Nền tảng lúc biên dịch, đọc từ thuộc tính TargetFramework của chính exe (vd ".NET 10.0")
        private static string LayNenTangBienDich()
        {
            try
            {
                var tf = System.Reflection.Assembly.GetEntryAssembly()?
                    .GetCustomAttributes(typeof(System.Runtime.Versioning.TargetFrameworkAttribute), false)
                    .OfType<System.Runtime.Versioning.TargetFrameworkAttribute>().FirstOrDefault();
                if (tf != null)
                {
                    string ten = string.IsNullOrWhiteSpace(tf.FrameworkDisplayName) ? tf.FrameworkName : tf.FrameworkDisplayName!;
                    return $"{ten} cho Windows";
                }
            }
            catch { }
            return $".NET {Environment.Version.Major}.{Environment.Version.Minor} cho Windows";
        }
        private static string LayCheDoGC()
        {
            try
            {
                string kieu = System.Runtime.GCSettings.IsServerGC ? "Server" : "Workstation";
                return $"{kieu} · {System.Runtime.GCSettings.LatencyMode}";
            }
            catch { return "Không xác định"; }
        }
        // Phiên bản thư viện từ AssemblyInformationalVersion (bỏ phần mã commit sau dấu +)
        private static string LayPhienBanThuVien(Type kieu)
        {
            try
            {
                var asm = kieu.Assembly;
                string? v = asm.GetCustomAttributes(typeof(System.Reflection.AssemblyInformationalVersionAttribute), false)
                    .OfType<System.Reflection.AssemblyInformationalVersionAttribute>().FirstOrDefault()?.InformationalVersion;
                if (string.IsNullOrWhiteSpace(v)) v = asm.GetName().Version?.ToString();
                if (string.IsNullOrWhiteSpace(v)) return "?";
                int cong = v.IndexOf('+');
                return cong > 0 ? v.Substring(0, cong) : v;
            }
            catch { return "?"; }
        }
        // Phiên bản lõi SQLite: chỉ đọc hằng của thư viện, không mở tệp CSDL nào
        private static string LayPhienBanSqlite()
        {
            try
            {
                using var kn = new Microsoft.Data.Sqlite.SqliteConnection("Data Source=:memory:");
                kn.Open();
                return kn.ServerVersion;
            }
            catch { return "?"; }
        }
        private static string LayTrangThaiUAC()
        {
            try
            {
                using (var identity =
                    System.Security.Principal.WindowsIdentity.GetCurrent())
                {
                    var principal =
                        new System.Security.Principal.WindowsPrincipal(identity);
                    return principal.IsInRole(
                        System.Security.Principal.WindowsBuiltInRole.Administrator)
                        ? "Đang chạy với quyền Cao nhất (Admin)"
                        : "Tiêu chuẩn (User thường)";
                }
            }
            catch
            {
                return "Không xác định";
            }
        }
        public static string LayLoaiMayTinh()
        {
            try
            {
                PowerStatus powerStatus = SystemInformation.PowerStatus;
                return powerStatus.BatteryChargeStatus ==
                       BatteryChargeStatus.NoSystemBattery
                    ? "Máy bàn"
                    : "Laptop";
            }
            catch
            {
                return "Không xác định";
            }
        }
        private class SmoothPanel : Panel
        {
            public SmoothPanel()
            {
                DoubleBuffered = true;
                ResizeRedraw = true;
                SetStyle(
                    ControlStyles.AllPaintingInWmPaint |
                    ControlStyles.UserPaint |
                    ControlStyles.OptimizedDoubleBuffer |
                    ControlStyles.ResizeRedraw,
                    true);
            }
        }
        private sealed class SmoothListView : ListView
        {
            public SmoothListView()
            {
                // Chỉ bật DoubleBuffered (WinForms tự map sang LVS_EX_DOUBLEBUFFER).
                // KHÔNG SetStyle(AllPaintingInWmPaint/UserPaint...) cho ListView: control gốc Win32
                // sẽ bỏ qua bước vẽ nền/dòng -> dữ liệu bị ẩn, chỉ hiện khi người dùng bấm vào.
                DoubleBuffered = true;
            }
        }
        // 🌟 BIỂU ĐỒ TRÒN 3D NHIỀU PHẦN (RAM / bộ nhớ ổ đĩa)
        //    - Khối bánh tròn nhìn nghiêng, có độ dày, đổ bóng mềm; mỗi phần một màu, ghi % ngay trên mặt bánh.
        //    - Chú thích (ô màu + tên + dung lượng + %) vẽ ngay bên dưới biểu đồ.
        //    - Chỉ dùng GDI+ thuần (không timer hoạt hình, không gọi API hệ thống): chỉ vẽ lại khi số liệu đổi.
        //    - Góc dùng tham số elip nên tỷ lệ diện tích từng phần đúng bằng tỷ lệ số liệu.
        private sealed class BieuDoTron3D : SmoothPanel
        {
            public sealed class PhanManh
            {
                public string Ten = string.Empty;
                public double GiaTri;
                public string ChuGiaTri = string.Empty;
                public Color Mau;
            }
            private const float DoNghieng = 0.55f;   // bán trục dọc / bán trục ngang
            private const float TiLeDay = 0.17f;     // độ dày khối / bán trục ngang
            private const float BuocGoc = 2f;        // độ mịn của đa giác (độ)
            // Phần đầu tiên (thường rất nhỏ: phần mềm này) bắt đầu ở phía phải-trên, nhãn của nó nằm gọn bên phải
            private const float GocBatDau = -25f;
            private PhanManh[] _phan = Array.Empty<PhanManh>();
            private Font? _fontSo;
            private Font? _fontChuThich;
            private float _coSo;
            private float _coChuThich;
            private string _chuKy = string.Empty;
            // Đổ bóng thành trụ: tối 2 mép, sáng nhẹ phía trên-trái
            private static readonly ColorBlend OverlayTru = new ColorBlend(5)
            {
                Positions = new[] { 0f, 0.22f, 0.42f, 0.72f, 1f },
                Colors = new[]
                {
                    Color.FromArgb(110, 0, 0, 0),
                    Color.FromArgb(25, 0, 0, 0),
                    Color.FromArgb(60, 255, 255, 255),
                    Color.FromArgb(25, 0, 0, 0),
                    Color.FromArgb(115, 0, 0, 0)
                }
            };
            public BieuDoTron3D()
            {
                BackColor = MauThe;
            }
            protected override void Dispose(bool disposing)
            {
                if (disposing)
                {
                    _fontSo?.Dispose();
                    _fontSo = null;
                    _fontChuThich?.Dispose();
                    _fontChuThich = null;
                }
                base.Dispose(disposing);
            }
            // Gán số liệu mới; chỉ vẽ lại khi nội dung hiển thị thực sự đổi
            public void DatSoLieu(PhanManh[] phan)
            {
                phan ??= Array.Empty<PhanManh>();
                double tong = TongGiaTri(phan);
                var sb = new StringBuilder();
                foreach (var p in phan)
                    sb.Append(p.Ten).Append('|').Append(p.ChuGiaTri).Append('|')
                      .Append(tong > 0 ? (p.GiaTri / tong * 1000d).ToString("0") : "0").Append('|')
                      .Append(p.Mau.ToArgb()).Append(';');
                string chuKy = sb.ToString();
                _phan = phan;
                if (chuKy == _chuKy) return;
                _chuKy = chuKy;
                Invalidate();
            }
            public static double TongGiaTri(PhanManh[] phan)
            {
                double t = 0;
                foreach (var p in phan) if (p.GiaTri > 0) t += p.GiaTri;
                return t;
            }
            private Font LayFont(ref Font? font, ref float coCu, float co, FontStyle kieu)
            {
                if (font == null || Math.Abs(coCu - co) > 0.4f)
                {
                    font?.Dispose();
                    font = new Font(FontUI, co, kieu, GraphicsUnit.Pixel);
                    coCu = co;
                }
                return font;
            }
            // Điểm trên elip theo góc tham số (độ, 0 = bên phải, chiều kim đồng hồ trên màn hình)
            private static PointF Diem(float cx, float cy, float rx, float ry, float goc)
            {
                double t = goc * Math.PI / 180.0;
                return new PointF(cx + (float)(rx * Math.Cos(t)), cy + (float)(ry * Math.Sin(t)));
            }
            private static int SoDiem(float a0, float a1) => Math.Max(2, (int)Math.Ceiling((a1 - a0) / BuocGoc) + 1);
            // Mặt trên của 1 miếng bánh: tâm + cung ngoài
            private static PointF[] MatTren(float cx, float cy, float rx, float ry, float a0, float a1)
            {
                int n = SoDiem(a0, a1);
                var p = new PointF[n + 1];
                p[0] = new PointF(cx, cy);
                for (int i = 0; i < n; i++)
                    p[i + 1] = Diem(cx, cy, rx, ry, a0 + (a1 - a0) * i / (n - 1));
                return p;
            }
            // Thành trước (mặt cong) của đoạn cung [a0, a1] từ mặt trên xuống đáy
            private static PointF[] ThanhTruoc(float cx, float cy, float rx, float ry, float day, float a0, float a1)
            {
                int n = SoDiem(a0, a1);
                var p = new PointF[2 * n];
                for (int i = 0; i < n; i++)
                {
                    float a = a0 + (a1 - a0) * i / (n - 1);
                    p[i] = Diem(cx, cy, rx, ry, a);
                    p[2 * n - 1 - i] = Diem(cx, cy + day, rx, ry, a);
                }
                return p;
            }
            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);
                var g = e.Graphics;
                using (var nen = new SolidBrush(BackColor))
                    g.FillRectangle(nen, ClientRectangle);
                int w = ClientSize.Width;
                int h = ClientSize.Height;
                if (w < 80 || h < 80) return;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
                float s = DeviceDpi / 96f;
                PhanManh[] phan = _phan;
                double tong = TongGiaTri(phan);
                // ---- Chọn bố cục: chú thích BÊN DƯỚI hoặc BÊN PHẢI (cách nào cho khối bánh to hơn) ----
                Font fCt = LayFont(ref _fontChuThich, ref _coChuThich, Math.Max(10f, 12f * s), FontStyle.Regular);
                float caoChu = fCt.GetHeight(g);
                float dongCt = caoChu + 5f * s;
                float le = 10f * s;
                const float heSoCao = 2f * DoNghieng + TiLeDay;
                float rongCtB = DoRongChuThichPhai(g, phan, tong, fCt, s, false);
                float rongCtC = DoRongChuThichPhai(g, phan, tong, fCt, s, true);
                float leNgang = 0f, rongBieuDo = w, caoBieuDo = h, rx = 0f, caoCtB = 0f, caoCtC = 0f;
                int kieu = -1;
                bool coChuThich = phan.Length > 0;
                bool nhanTrenBanh = true;
                // Lượt 1: chừa 2 bên cho nhãn % ngoài mép. Bánh vẫn nhỏ (thẻ thấp/hẹp) => lượt 2 bỏ nhãn trên bánh
                // (chú thích đã có %) để bánh to, nhãn không chen chúc.
                for (int luot = 0; luot < 2; luot++)
                {
                    nhanTrenBanh = luot == 0;
                    leNgang = nhanTrenBanh ? 44f * s : 6f * s;
                    // A) Dưới: mỗi mục 1 dòng
                    float caoCtA = phan.Length * dongCt + 6f * s;
                    float rxA = Math.Min((w - 2f * leNgang) / 2f, (h - caoCtA - 2f * le) / heSoCao);
                    // B) Phải: mỗi mục 2 dòng (tên / dung lượng · %), cột chú thích rộng theo chữ dài nhất
                    caoCtB = phan.Length * (2f * caoChu + 8f * s);
                    float rxB = Math.Min((w - rongCtB - 2f * leNgang) / 2f, (h - 2f * le) / heSoCao);
                    // C) Phải, gọn: mỗi mục 1 dòng (tên  dung lượng · %) — dùng khi thẻ thấp (màn hình nhỏ / tỷ lệ lớn)
                    caoCtC = phan.Length * dongCt;
                    float rxC = Math.Min((w - rongCtC - 2f * leNgang) / 2f, (h - 2f * le) / heSoCao);
                    float rxToiThieu = 26f * s;
                    bool vuaA = rxA >= rxToiThieu;
                    bool vuaB = caoCtB <= h && rxB >= rxToiThieu;
                    bool vuaC = caoCtC <= h && rxC >= rxToiThieu;
                    // Ưu tiên A (đủ thông tin, cân đối) trừ khi bố cục bên phải cho khối bánh to hơn rõ rệt
                    kieu = 2;
                    float tot = -1f;
                    // Kiểu gọn (chỉ %) chỉ dùng khi kiểu đầy đủ không vừa hoặc làm bánh nhỏ đi quá nhiều
                    if (vuaC) { kieu = 2; tot = rxC * 0.70f; }
                    if (vuaB && rxB >= tot) { kieu = 1; tot = rxB; }
                    if (vuaA && rxA * 1.12f >= tot) { kieu = 0; tot = rxA * 1.12f; }
                    if (!coChuThich) kieu = -1;
                    rongBieuDo = kieu == 1 ? w - rongCtB : kieu == 2 ? w - rongCtC : w;
                    caoBieuDo = kieu == 0 ? h - caoCtA : h;
                    rx = Math.Min((rongBieuDo - 2f * leNgang) / 2f, (caoBieuDo - 2f * le) / heSoCao);
                    if (rx >= 52f * s || !coChuThich) break;
                }
                // ---- Hình học khối bánh ----
                rx = Math.Max(24f, rx);
                float ry = rx * DoNghieng;
                float day = rx * TiLeDay;
                float cx = rongBieuDo / 2f;
                float cy = (caoBieuDo - (2f * ry + day)) / 2f + ry;
                if (tong <= 0)
                {
                    VeKhoiTrong(g, cx, cy, rx, ry, day, s);
                }
                else
                {
                    // Chạy theo chiều kim đồng hồ từ GocBatDau
                    var gocDau = new float[phan.Length];
                    var gocCuoi = new float[phan.Length];
                    float a = GocBatDau;
                    for (int i = 0; i < phan.Length; i++)
                    {
                        float quet = phan[i].GiaTri > 0 ? (float)(phan[i].GiaTri / tong * 360d) : 0f;
                        gocDau[i] = a;
                        gocCuoi[i] = a + quet;
                        a += quet;
                    }
                    gocCuoi[phan.Length - 1] = GocBatDau + 360f;   // khép kín vòng, tránh hở do làm tròn
                    VeBong(g, cx, cy, rx, ry, day);
                    // 1) Thành trước: chỉ nửa trước (góc 0..180) mới nhìn thấy
                    using (var hop = new GraphicsPath(FillMode.Winding))
                    {
                        for (int i = 0; i < phan.Length; i++)
                        {
                            float a0 = Math.Max(gocDau[i], 0f);
                            float a1 = Math.Min(gocCuoi[i], 180f);
                            if (a1 - a0 < 0.05f) continue;
                            PointF[] pts = ThanhTruoc(cx, cy, rx, ry, day, a0, a1);
                            using (var br = new SolidBrush(PhaMau(phan[i].Mau, Color.Black, 0.28f)))
                                g.FillPolygon(br, pts);
                            hop.AddPolygon(pts);
                        }
                        if (hop.PointCount > 0)
                        {
                            var rc = new RectangleF(cx - rx, cy - ry, 2f * rx, 2f * ry + day);
                            using var lg = new LinearGradientBrush(rc, Color.Black, Color.Black, LinearGradientMode.Horizontal);
                            lg.InterpolationColors = OverlayTru;
                            g.FillPath(lg, hop);
                        }
                    }
                    // Đường ranh giữa các phần trên thành trước
                    using (var penRanh = new Pen(Color.FromArgb(150, 255, 255, 255), Math.Max(1f, s)))
                    {
                        for (int i = 0; i < phan.Length; i++)
                        {
                            float b = gocCuoi[i];
                            if (i == phan.Length - 1 || b <= 0.5f || b >= 179.5f) continue;
                            if (gocCuoi[i] - gocDau[i] < 0.05f) continue;
                            PointF tr = Diem(cx, cy, rx, ry, b);
                            g.DrawLine(penRanh, tr, new PointF(tr.X, tr.Y + day));
                        }
                    }
                    // 2) Mặt trên từng phần
                    var vungTren = new RectangleF(cx - rx, cy - ry, 2f * rx, 2f * ry);
                    for (int i = 0; i < phan.Length; i++)
                    {
                        if (gocCuoi[i] - gocDau[i] < 0.05f) continue;
                        PointF[] pts = MatTren(cx, cy, rx, ry, gocDau[i], gocCuoi[i]);
                        using (var br = new LinearGradientBrush(vungTren,
                            PhaMau(phan[i].Mau, Color.White, 0.30f), phan[i].Mau, LinearGradientMode.Vertical))
                            g.FillPolygon(br, pts);
                    }
                    // Vệt bóng sáng nhẹ trên mặt (ánh sáng từ phía trên-trái)
                    using (var duongMat = new GraphicsPath())
                    {
                        duongMat.AddPolygon(MatTren(cx, cy, rx, ry, -90f, 270f));
                        using var pg = new PathGradientBrush(duongMat)
                        {
                            CenterPoint = new PointF(cx - rx * 0.35f, cy - ry * 0.45f),
                            CenterColor = Color.FromArgb(55, 255, 255, 255),
                            SurroundColors = new[] { Color.FromArgb(0, 255, 255, 255) }
                        };
                        g.FillPath(pg, duongMat);
                    }
                    // Đường ranh trên mặt bánh + viền mép
                    using (var penRanh = new Pen(Color.FromArgb(220, 255, 255, 255), Math.Max(1.2f, 1.5f * s)))
                    {
                        if (phan.Count(p => p.GiaTri > 0) > 1)
                        {
                            for (int i = 0; i < phan.Length; i++)
                            {
                                if (gocCuoi[i] - gocDau[i] < 0.05f) continue;
                                g.DrawLine(penRanh, new PointF(cx, cy), Diem(cx, cy, rx, ry, gocDau[i]));
                            }
                        }
                        g.DrawEllipse(penRanh, vungTren);
                    }
                    // 3) Nhãn % trên mặt bánh (phần nhỏ thì đặt ra ngoài mép)
                    if (nhanTrenBanh)
                        VeNhanPhanTram(g, phan, tong, gocDau, gocCuoi, cx, cy, rx, ry, day, s, (int)rongBieuDo);
                }
                if (coChuThich)
                {
                    if (kieu == 1)
                        VeChuThichPhai(g, phan, tong, fCt, caoChu, rongBieuDo, w, h, caoCtB, s, false);
                    else if (kieu == 2)
                        VeChuThichPhai(g, phan, tong, fCt, caoChu, rongBieuDo, w, h, caoCtC, s, true);
                    else
                        VeChuThich(g, phan, tong, fCt, dongCt, caoBieuDo, w, s);
                }
            }
            private static void VeBong(Graphics g, float cx, float cy, float rx, float ry, float day)
            {
                using var br = new SolidBrush(Color.FromArgb(9, 30, 41, 59));
                for (int i = 0; i < 7; i++)
                {
                    float e = 12f - i * 1.7f;
                    g.FillEllipse(br, cx - rx - e, cy + day + 3f - ry - e * DoNghieng, 2f * (rx + e), 2f * (ry + e * DoNghieng));
                }
            }
            private static void VeKhoiTrong(Graphics g, float cx, float cy, float rx, float ry, float day, float s)
            {
                VeBong(g, cx, cy, rx, ry, day);
                using (var br = new SolidBrush(Color.FromArgb(203, 213, 225)))
                    g.FillPolygon(br, ThanhTruoc(cx, cy, rx, ry, day, 0f, 180f));
                using (var br = new SolidBrush(Color.FromArgb(241, 245, 249)))
                    g.FillEllipse(br, cx - rx, cy - ry, 2f * rx, 2f * ry);
                using (var pen = new Pen(Color.FromArgb(226, 232, 240), Math.Max(1f, s)))
                    g.DrawEllipse(pen, cx - rx, cy - ry, 2f * rx, 2f * ry);
            }
            private void VeNhanPhanTram(Graphics g, PhanManh[] phan, double tong, float[] gocDau, float[] gocCuoi,
                float cx, float cy, float rx, float ry, float day, float s, int w)
            {
                Font f = LayFont(ref _fontSo, ref _coSo, Math.Max(11f, Math.Min(20f * s, rx * 0.16f)), FontStyle.Bold);
                float yTruoc = float.MinValue;   // tránh 2 nhãn ngoài mép đè nhau
                for (int i = 0; i < phan.Length; i++)
                {
                    float quet = gocCuoi[i] - gocDau[i];
                    if (quet < 0.05f || phan[i].GiaTri <= 0) continue;
                    double pt = phan[i].GiaTri / tong * 100d;
                    string chu = pt < 0.1 ? "<0,1%" : pt < 10 ? pt.ToString("0.0") + "%" : pt.ToString("0") + "%";
                    float giua = gocDau[i] + quet / 2f;
                    SizeF sz = g.MeasureString(chu, f);
                    // Đủ chỗ: ghi trong mặt bánh, chữ trắng có bóng
                    bool trongMat = quet >= 28f;
                    if (trongMat)
                    {
                        PointF p = Diem(cx, cy, rx * 0.62f, ry * 0.62f, giua);
                        float x = p.X - sz.Width / 2f, y = p.Y - sz.Height / 2f;
                        using (var bong = new SolidBrush(Color.FromArgb(90, 0, 0, 0)))
                            g.DrawString(chu, f, bong, x + 1f, y + 1.2f);
                        using (var trang = new SolidBrush(Color.White))
                            g.DrawString(chu, f, trang, x, y);
                    }
                    else
                    {
                        // Phần nhỏ: đường dẫn từ mép ra ngoài, chữ màu đậm của phần đó
                        bool truoc = giua > 0f && giua < 180f;
                        PointF mep = Diem(cx, cy + (truoc ? day : 0f), rx, ry, giua);
                        PointF ngoai = Diem(cx, cy + (truoc ? day : 0f), rx + 14f * s, ry + 12f * s, giua);
                        bool benPhai = Math.Cos(giua * Math.PI / 180.0) >= 0;
                        float x = benPhai ? ngoai.X + 3f * s : ngoai.X - sz.Width - 3f * s;
                        x = Math.Clamp(x, 0f, Math.Max(0f, w - sz.Width));
                        float y = ngoai.Y - sz.Height / 2f;
                        if (y < yTruoc + sz.Height) y = yTruoc + sz.Height;
                        yTruoc = y;
                        Color dam = PhaMau(phan[i].Mau, Color.Black, 0.35f);
                        using (var pen = new Pen(dam, Math.Max(1f, s)))
                            g.DrawLine(pen, mep, new PointF(ngoai.X, y + sz.Height / 2f));
                        using (var br = new SolidBrush(dam))
                            g.DrawString(chu, f, br, x, y);
                    }
                }
            }
            private static string ChuGiaTriVaPhanTram(PhanManh p, double tong)
            {
                double pt = tong > 0 && p.GiaTri > 0 ? p.GiaTri / tong * 100d : 0d;
                return $"{p.ChuGiaTri}  ·  {pt:0.0}%";
            }
            // Cờ ĐO chữ: không kèm EndEllipsis (kèm thì MeasureText với Size.Empty trả bề rộng đã bị cắt => đo thiếu)
            private const TextFormatFlags CoDoChu = TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding;
            private const TextFormatFlags CoChuThich = TextFormatFlags.Left | TextFormatFlags.VerticalCenter |
                TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding;
            // Bề rộng cột chú thích bên phải: ô màu + chữ dài nhất (tên hoặc giá trị) + lề
            private static float DoRongChuThichPhai(Graphics g, PhanManh[] phan, double tong, Font f, float s, bool gon)
            {
                float rong = 0;
                foreach (var p in phan)
                {
                    if (gon)
                    {
                        rong = Math.Max(rong, TextRenderer.MeasureText(g, p.Ten, f, Size.Empty, CoDoChu).Width
                            + 12f * s + TextRenderer.MeasureText(g, ChuGiaTriVaPhanTram(p, tong), f, Size.Empty, CoDoChu).Width);
                        continue;
                    }
                    rong = Math.Max(rong, TextRenderer.MeasureText(g, p.Ten, f, Size.Empty, CoDoChu).Width);
                    rong = Math.Max(rong, TextRenderer.MeasureText(g, ChuGiaTriVaPhanTram(p, tong), f, Size.Empty, CoDoChu).Width);
                }
                return rong + Math.Max(9f, 11f * s) + 8f * s + 16f * s;
            }
            private static void VeChuThichPhai(Graphics g, PhanManh[] phan, double tong, Font f, float caoChu,
                float x0, int w, int h, float caoTong, float s, bool gon)
            {
                float o = Math.Max(9f, 11f * s);
                float y = (h - caoTong) / 2f;
                int xChu = (int)(x0 + o + 8f * s);
                int rongChu = Math.Max(0, w - xChu - (int)(4 * s));
                foreach (var p in phan)
                {
                    float yo = y + ((gon ? caoChu + 5f * s : caoChu) - o) / 2f;
                    using (var duong = GetRoundedRectanglePath(new Rectangle((int)x0, (int)yo, (int)o, (int)o), Math.Max(2, (int)(3 * s))))
                    using (var br = new SolidBrush(p.Mau))
                        g.FillPath(br, duong);
                    if (gon)
                    {
                        // 1 dòng: tên bên trái (cắt "..." nếu thiếu chỗ), dung lượng · % căn phải — phần số không bao giờ bị cắt
                        string pt = ChuGiaTriVaPhanTram(p, tong);
                        int rongPt = TextRenderer.MeasureText(g, pt, f, Size.Empty, CoDoChu).Width;
                        int cao = (int)Math.Ceiling(caoChu + 5f * s);
                        TextRenderer.DrawText(g, pt, f, new Rectangle(w - (int)(4 * s) - rongPt, (int)y, rongPt + 1, cao), MauChu, CoChuThich);
                        TextRenderer.DrawText(g, p.Ten, f, new Rectangle(xChu, (int)y, Math.Max(0, w - (int)(4 * s) - rongPt - (int)(6 * s) - xChu), cao), MauPhu, CoChuThich);
                        y += caoChu + 5f * s;
                        continue;
                    }
                    TextRenderer.DrawText(g, p.Ten, f, new Rectangle(xChu, (int)y, rongChu, (int)Math.Ceiling(caoChu)), MauPhu, CoChuThich);
                    TextRenderer.DrawText(g, ChuGiaTriVaPhanTram(p, tong), f,
                        new Rectangle(xChu, (int)(y + caoChu), rongChu, (int)Math.Ceiling(caoChu)), MauChu, CoChuThich);
                    y += 2f * caoChu + 8f * s;
                }
            }
            private static void VeChuThich(Graphics g, PhanManh[] phan, double tong, Font f, float dong, float yDau, int w, float s)
            {
                float le = 14f * s;
                float o = Math.Max(9f, 11f * s);
                float y = yDau + 4f * s;
                const TextFormatFlags trai = TextFormatFlags.Left | TextFormatFlags.VerticalCenter |
                    TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding;
                const TextFormatFlags phai = TextFormatFlags.Right | TextFormatFlags.VerticalCenter |
                    TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding;
                foreach (var p in phan)
                {
                    float yo = y + (dong - o) / 2f;
                    using (var duong = GetRoundedRectanglePath(new Rectangle((int)le, (int)yo, (int)o, (int)o), Math.Max(2, (int)(3 * s))))
                    using (var br = new SolidBrush(p.Mau))
                        g.FillPath(br, duong);
                    string giaTri = ChuGiaTriVaPhanTram(p, tong);
                    Size szGt = TextRenderer.MeasureText(g, giaTri, f, Size.Empty, phai);
                    var vungGt = new Rectangle((int)(w - le - szGt.Width), (int)y, szGt.Width + 2, (int)dong);
                    TextRenderer.DrawText(g, giaTri, f, vungGt, MauChu, phai);
                    int xTen = (int)(le + o + 8f * s);
                    var vungTen = new Rectangle(xTen, (int)y, Math.Max(0, vungGt.Left - xTen - (int)(6 * s)), (int)dong);
                    TextRenderer.DrawText(g, p.Ten, f, vungTen, MauPhu, trai);
                    y += dong;
                }
            }
        }
        // 🌟 NÚT BO TRÒN 4 GÓC (vẽ khử răng cưa, không dùng Region nên mép không bị lởm chởm)
        private sealed class NutBoTron : Button
        {
            private readonly int _banKinh;
            private bool _hover;
            private bool _nhan;
            public NutBoTron(int banKinh)
            {
                _banKinh = banKinh;
                SetStyle(
                    ControlStyles.UserPaint |
                    ControlStyles.AllPaintingInWmPaint |
                    ControlStyles.OptimizedDoubleBuffer |
                    ControlStyles.ResizeRedraw,
                    true);
                FlatStyle = FlatStyle.Flat;
                UseVisualStyleBackColor = false;
            }
            protected override void OnMouseEnter(EventArgs e)
            {
                _hover = true;
                Invalidate();
                base.OnMouseEnter(e);
            }
            protected override void OnMouseLeave(EventArgs e)
            {
                _hover = false;
                _nhan = false;
                Invalidate();
                base.OnMouseLeave(e);
            }
            protected override void OnMouseDown(MouseEventArgs mevent)
            {
                if (mevent.Button == MouseButtons.Left)
                {
                    _nhan = true;
                    Invalidate();
                }
                base.OnMouseDown(mevent);
            }
            protected override void OnMouseUp(MouseEventArgs mevent)
            {
                _nhan = false;
                Invalidate();
                base.OnMouseUp(mevent);
            }
            protected override void OnEnabledChanged(EventArgs e)
            {
                Invalidate();
                base.OnEnabledChanged(e);
            }
            protected override void OnPaint(PaintEventArgs pevent)
            {
                var g = pevent.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
                // Tô nền ngoài theo màu của nơi chứa để 4 góc bo trông liền mạch
                using (var nenNgoai = new SolidBrush(Parent?.BackColor ?? MauNen))
                    g.FillRectangle(nenNgoai, ClientRectangle);
                int w = Width - 1;
                int h = Height - 1;
                if (w < 8 || h < 8) return;
                Color mau = !Enabled ? Color.FromArgb(203, 213, 225)
                          : _nhan ? Color.FromArgb(30, 64, 175)
                          : _hover ? Color.FromArgb(29, 78, 216)
                          : MauXanh;
                int r = Math.Min(_banKinh, h / 2);
                using (var duong = GetRoundedRectanglePath(new Rectangle(0, 0, w, h), r))
                {
                    using (var br = new SolidBrush(mau))
                        g.FillPath(br, duong);
                    // Ánh sáng nhẹ ở nửa trên cho nút có chiều sâu
                    if (Enabled && !_nhan)
                    {
                        using (var lg = new LinearGradientBrush(
                            new Rectangle(0, 0, w, Math.Max(2, h)),
                            Color.FromArgb(40, 255, 255, 255),
                            Color.FromArgb(0, 255, 255, 255),
                            LinearGradientMode.Vertical))
                            g.FillPath(lg, duong);
                    }
                }
                using (var sf = new StringFormat
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center,
                    Trimming = StringTrimming.EllipsisCharacter,
                    FormatFlags = StringFormatFlags.NoWrap
                })
                using (var chu = new SolidBrush(Enabled ? ForeColor : Color.White))
                {
                    var vung = new RectangleF(0, _nhan ? 1f : 0f, Width, Height);
                    g.DrawString(Text, Font, chu, vung, sf);
                }
                if (Focused && ShowFocusCues && w > 12 && h > 12)
                {
                    using (var duongFocus = GetRoundedRectanglePath(new Rectangle(3, 3, w - 6, h - 6), Math.Max(2, r - 3)))
                    using (var pen = new Pen(Color.FromArgb(170, 255, 255, 255), 1.5f))
                        g.DrawPath(pen, duongFocus);
                }
            }
        }
        // 🌟 NHÃN TRẠNG THÁI DẠNG VIÊN THUỐC: nền/viền tự lấy từ ForeColor nên đổi màu chữ trong code cũ là đổi cả nền
        private sealed class NhanTrangThai : Label
        {
            public NhanTrangThai()
            {
                SetStyle(
                    ControlStyles.UserPaint |
                    ControlStyles.AllPaintingInWmPaint |
                    ControlStyles.OptimizedDoubleBuffer |
                    ControlStyles.ResizeRedraw,
                    true);
            }
            protected override void OnForeColorChanged(EventArgs e)
            {
                Invalidate();
                base.OnForeColorChanged(e);
            }
            protected override void OnTextChanged(EventArgs e)
            {
                Invalidate();
                base.OnTextChanged(e);
            }
            protected override void OnPaint(PaintEventArgs e)
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
                using (var nenNgoai = new SolidBrush(Parent?.BackColor ?? MauNen))
                    g.FillRectangle(nenNgoai, ClientRectangle);
                int w = Width - 1;
                int h = Height - 1;
                if (w < 12 || h < 12) return;
                using (var duong = GetRoundedRectanglePath(new Rectangle(0, 0, w, h), h / 2))
                using (var nen = new SolidBrush(PhaMau(ForeColor, Color.White, 0.90f)))
                using (var vien = new Pen(PhaMau(ForeColor, Color.White, 0.72f), 1f))
                {
                    g.FillPath(nen, duong);
                    g.DrawPath(vien, duong);
                }
                using (var sf = new StringFormat
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center,
                    Trimming = StringTrimming.EllipsisCharacter,
                    FormatFlags = StringFormatFlags.NoWrap
                })
                using (var chu = new SolidBrush(ForeColor))
                    g.DrawString(Text, Font, chu, new RectangleF(0, 0, Width, Height), sf);
            }
        }
        private sealed class Form_TaskManagerMini : Form
        {
            // Số liệu đọc ở luồng nền: mỗi lần đọc tạo 1 đối tượng mới rồi gán cả tham chiếu (an toàn luồng, không khóa)
            private sealed class SoLieuRam
            {
                public long Tong, ConTrong, PhanMem;
            }
            private sealed class SoLieuODia
            {
                public string ThuMuc = string.Empty;
                public string TenO = string.Empty;
                public string DinhDang = string.Empty;
                public long Tong, ConTrong, PhanMem;
                public bool DaTinhThuMuc;
            }
            private volatile SoLieuRam? _ram;
            private volatile SoLieuODia? _oDia;
            // Màu 3 phần của biểu đồ: phần mềm này / ứng dụng khác / còn trống
            private static readonly Color MauPhanMem = Color.FromArgb(37, 99, 235);
            private static readonly Color MauUngDungKhac = Color.FromArgb(245, 158, 11);
            private static readonly Color MauConTrong = Color.FromArgb(34, 197, 94);
            private CancellationTokenSource? _monitorCts;
            private System.Windows.Forms.Timer? updateTimer;
            private bool _daKhoiTao;
            private bool _dangDong;
            private BieuDoTron3D chartRam = null!;
            private BieuDoTron3D chartODia = null!;
            private SmoothLabel lblRamDetail = null!;
            private SmoothLabel lblODiaDetail = null!;
            private Label lblSystemStatus = null!;
            private SmoothListView lvInfo = null!;
            private SplitContainer split = null!;
            private Button btnExport = null!;
            private Font? _fontDam;
            private Font? _fontTieuDe;
            // Font gán cho control: Control.Dispose KHÔNG giải phóng Font được gán => tự giữ sổ, giải phóng trong Dispose
            private readonly List<Font> _fontTaoRieng = new(12);
            private Font TaoFontRieng(float co, FontStyle kieu = FontStyle.Regular)
            {
                var f = new Font(FontUI, co, kieu);
                _fontTaoRieng.Add(f);
                return f;
            }
            private ImageList? _anhChieuCaoDong;
            private bool _dangCanCot;
            private int _rongCot1CanThiet;
            public Form_TaskManagerMini()
            {
                SetStyle(
                    ControlStyles.AllPaintingInWmPaint |
                    ControlStyles.UserPaint |
                    ControlStyles.OptimizedDoubleBuffer |
                    ControlStyles.ResizeRedraw,
                    true);
                InitializeModernUI_SplitLayout();
                // Đọc RAM ngay (rất nhanh: GlobalMemoryStatusEx + WorkingSet) để lần vẽ đầu tiên
                // đã có số liệu, không phải chờ nạp xong bảng cấu hình + 1 nhịp timer mới hiện.
                DocSoLieuRam(new ComputerInfo());
                DocSoLieuODia(false, CancellationToken.None);
                ApSoLieuLenBieuDo();
                Load += Form_TaskManagerMini_Load;
            }
            private async void Form_TaskManagerMini_Load(object? sender, EventArgs e)
            {
                if (_daKhoiTao || IsDisposed)
                    return;
                _daKhoiTao = true;
                try
                {
                    // Bắt đầu giám sát RAM ngay, song song với việc nạp bảng cấu hình (Registry, ổ đĩa, UUID...)
                    _monitorCts = new CancellationTokenSource();
                    CancellationToken token = _monitorCts.Token;
                    _ = Task.Run(
                        () => HardwareSafePollingLoop(token), token);
                    updateTimer = new System.Windows.Forms.Timer
                    {
                        Interval = 1000
                    };
                    updateTimer.Tick += UpdateTimer_Tick;
                    updateTimer.Start();
                    lblSystemStatus.Text = "● Đang giám sát tài nguyên";
                    lblSystemStatus.ForeColor = Color.FromArgb(22, 128, 72);
                    await LoadListViewDataAsync();
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Khởi tạo giám sát hệ thống: {ex}");
                    if (!IsDisposed && lblSystemStatus != null)
                    {
                        lblSystemStatus.Text = "● Chưa thể khởi tạo giám sát";
                        lblSystemStatus.ForeColor = Color.Firebrick;
                    }
                }
            }
            private void InitializeModernUI_SplitLayout()
            {
                SuspendLayout();
                Text = "Trung tâm giám sát hệ thống";
                Size = new Size(1200, 720);
                MinimumSize = new Size(650, 400);
                StartPosition = FormStartPosition.Manual;
                FormBorderStyle = FormBorderStyle.None;
                ShowIcon = false;
                ShowInTaskbar = false;
                BackColor = MauNen;
                ForeColor = MauChu;
                Font = TaoFontRieng(9.5F);
                AutoScaleMode = AutoScaleMode.Font;
                var root = new TableLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    ColumnCount = 1,
                    RowCount = 3,
                    BackColor = MauNen,
                    Padding = new Padding(16, 12, 16, 10),
                    Margin = Padding.Empty
                };
                root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
                root.RowStyles.Add(new RowStyle(SizeType.Absolute, 68));
                root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
                root.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
                var header = new Panel
                {
                    Dock = DockStyle.Fill,
                    BackColor = MauNen,
                    Margin = Padding.Empty
                };
                var lblTitle = new Label
                {
                    Text = "Tổng quan hệ thống",
                    Font = TaoFontRieng(16F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(140, 140, 215),
                    AutoSize = true,
                    Location = new Point(0, 0)
                };
                var lblSubtitle = new Label
                {
                    Text = "Theo dõi tài nguyên và cấu hình thiết bị",
                    Font = TaoFontRieng(8F),
                    ForeColor = MauPhu,
                    AutoSize = true,
                    Location = new Point(2, 37)
                };
                lblSystemStatus = new NhanTrangThai
                {
                    Text = "● Đang khởi tạo",
                    AutoSize = false,
                    Width = 240,
                    Height = 30,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Anchor = AnchorStyles.Top | AnchorStyles.Right,
                    Font = TaoFontRieng(9F, FontStyle.Bold),
                    ForeColor = MauPhu
                };
                header.Controls.AddRange(new Control[]
                {
                    lblTitle, lblSubtitle, lblSystemStatus
                });
                header.Resize += (s, e) =>
                {
                    lblSystemStatus.Location = new Point(
                        Math.Max(0, header.ClientSize.Width -
                                   lblSystemStatus.Width - 2), 8);
                };
                split = new SplitContainer
                {
                    Name = "splitSystemOverview",
                    Dock = DockStyle.Fill,
                    Orientation = Orientation.Vertical,
                    SplitterWidth = 7,
                    FixedPanel = FixedPanel.Panel1,
                    IsSplitterFixed = false,
                    Panel1MinSize = 0,
                    Panel2MinSize = 0,
                    BackColor = MauNen,
                    Margin = Padding.Empty,
                    TabStop = false
                };
                split.Panel1.BackColor = MauNen;
                split.Panel2.BackColor = MauNen;
                var left = new TableLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    ColumnCount = 1,
                    RowCount = 3,
                    BackColor = MauNen,
                    Padding = new Padding(0, 0, 10, 0),
                    Margin = Padding.Empty
                };
                left.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
                left.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
                left.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
                left.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
                var lblResourceTitle = new Label
                {
                    Text = "TÀI NGUYÊN",
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleLeft,
                    Font = TaoFontRieng(9F, FontStyle.Bold),
                    ForeColor = MauPhu
                };
                left.Controls.Add(lblResourceTitle, 0, 0);
                Panel cardSys = TaoTheBieuDo(
                    "BỘ NHỚ RAM",
                    out chartRam,
                    out lblRamDetail);
                Panel cardApp = TaoTheBieuDo(
                    "DUNG LƯỢNG Ổ ĐĨA CHỨA PHẦN MỀM",
                    out chartODia,
                    out lblODiaDetail);
                left.Controls.Add(cardSys, 0, 1);
                left.Controls.Add(cardApp, 0, 2);
                split.Panel1.Controls.Add(left);
                var right = new TableLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    ColumnCount = 1,
                    RowCount = 2,
                    BackColor = MauNen,
                    Padding = new Padding(4, 0, 0, 0),
                    Margin = Padding.Empty
                };
                right.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
                right.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
                right.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
                var lblInfoTitle = new Label
                {
                    Text = "CHI TIẾT CẤU HÌNH THIẾT BỊ",
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleLeft,
                    Font = TaoFontRieng(9F, FontStyle.Bold),
                    ForeColor = MauPhu
                };
                var infoCard = new SmoothPanel
                {
                    Dock = DockStyle.Fill,
                    BackColor = MauThe,
                    Padding = new Padding(12, 10, 12, 14),
                    Margin = Padding.Empty
                };
                infoCard.Paint += (s, e) => VeTheWeb(e.Graphics, infoCard.Width, infoCard.Height);
                _fontDam = new Font(FontUI, 9F, FontStyle.Bold);
                _fontTieuDe = new Font(FontUI, 9F, FontStyle.Bold);
                // Ảnh 1 x N chỉ để nới chiều cao dòng của ListView (dòng thoáng như bảng trên web)
                _anhChieuCaoDong = new ImageList
                {
                    ImageSize = new Size(1, LogicalToDeviceUnits(22)),
                    ColorDepth = ColorDepth.Depth32Bit
                };
                lvInfo = new SmoothListView
                {
                    Dock = DockStyle.Fill,
                    View = View.Details,
                    FullRowSelect = true,
                    GridLines = false,
                    HeaderStyle = ColumnHeaderStyle.Nonclickable,
                    BorderStyle = BorderStyle.None,
                    Font = TaoFontRieng(9F),
                    BackColor = MauThe,
                    ForeColor = MauChu,
                    HideSelection = false,
                    MultiSelect = false,
                    UseCompatibleStateImageBehavior = false,
                    OwnerDraw = true,
                    SmallImageList = _anhChieuCaoDong
                };
                lvInfo.Columns.Add("Thành phần", 220);
                lvInfo.Columns.Add("Thông tin chi tiết", 440);
                lvInfo.DrawColumnHeader += LvInfo_DrawColumnHeader;
                lvInfo.DrawItem += LvInfo_DrawItem;
                lvInfo.DrawSubItem += LvInfo_DrawSubItem;
                lvInfo.Resize += (s, e) => CanChinhCot();
                lvInfo.ClientSizeChanged += (s, e) => CanChinhCot();
                infoCard.Controls.Add(lvInfo);
                right.Controls.Add(lblInfoTitle, 0, 0);
                right.Controls.Add(infoCard, 0, 1);
                split.Panel2.Controls.Add(right);
                var footer = new Panel
                {
                    Dock = DockStyle.Fill,
                    BackColor = MauNen,
                    Margin = Padding.Empty
                };
                footer.Paint += (s, e) =>
                {
                    using var pen = new Pen(MauVien);
                    e.Graphics.DrawLine(pen, 0, 0, footer.ClientSize.Width, 0);
                };
                var lblFooter = new Label
                {
                    Text = "Trình giám sát tài nguyên",
                    AutoSize = false,
                    Dock = DockStyle.Left,
                    Width = 440,
                    TextAlign = ContentAlignment.MiddleLeft,
                    ForeColor = MauPhu,
                    Font = TaoFontRieng(8.5F, FontStyle.Bold)
                };
                // Nút bo tròn 4 góc (bán kính 12px). Màu hover/nhấn do chính nút tự vẽ.
                btnExport = new NutBoTron(12)
                {
                    Text = "Xuất báo cáo",
                    Size = new Size(155, 36),
                    Anchor = AnchorStyles.Top | AnchorStyles.Right,
                    BackColor = MauXanh,
                    ForeColor = Color.White,
                    Font = TaoFontRieng(9.5F, FontStyle.Bold),
                    Cursor = Cursors.Hand
                };
                btnExport.Click += BtnExport_Click;
                footer.Controls.Add(lblFooter);
                footer.Controls.Add(btnExport);
                footer.Resize += (s, e) =>
                {
                    btnExport.Location = new Point(
                        Math.Max(0, footer.ClientSize.Width -
                                    btnExport.Width - 2),
                        Math.Max(0, (footer.ClientSize.Height -
                                   btnExport.Height) / 2));
                };
                root.Controls.Add(header, 0, 0);
                root.Controls.Add(split, 0, 1);
                root.Controls.Add(footer, 0, 2);
                Controls.Add(root);
                Shown += (s, e) => DatKhoangChiaAnToan();
                SizeChanged += (s, e) => DatKhoangChiaAnToan();
                ResumeLayout(true);
            }
            // ---- Lưới cấu hình kiểu bảng web: tiêu đề nhạt, dòng thoáng, đường kẻ ngang mảnh, không kẻ dọc ----
            private void LvInfo_DrawColumnHeader(object? sender, DrawListViewColumnHeaderEventArgs e)
            {
                var g = e.Graphics;
                using (var nen = new SolidBrush(Color.FromArgb(248, 250, 252)))
                    g.FillRectangle(nen, e.Bounds);
                using (var pen = new Pen(MauVien))
                    g.DrawLine(pen, e.Bounds.Left, e.Bounds.Bottom - 1, e.Bounds.Right, e.Bounds.Bottom - 1);
                var vung = new Rectangle(e.Bounds.X + 14, e.Bounds.Y, Math.Max(0, e.Bounds.Width - 18), e.Bounds.Height);
                TextRenderer.DrawText(
                    g, e.Header?.Text ?? string.Empty, _fontTieuDe ?? lvInfo.Font, vung, MauPhu,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter |
                    TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding);
            }
            // Nền cả dòng: dòng nhóm có thanh nhấn màu xanh bên trái; dòng thường có đường kẻ mảnh; dòng chọn nền xanh nhạt
            private void LvInfo_DrawItem(object? sender, DrawListViewItemEventArgs e)
            {
                if (e.Item == null) return;
                bool laNhom = e.Item.Tag is bool b && b;
                Rectangle r = e.Bounds;
                Color nen = laNhom ? Color.FromArgb(243, 245, 255)
                          : e.Item.Selected ? Color.FromArgb(238, 242, 255)
                          : MauThe;
                using (var br = new SolidBrush(nen))
                    e.Graphics.FillRectangle(br, r);
                if (laNhom)
                {
                    using (var thanh = new SolidBrush(MauXanh))
                        e.Graphics.FillRectangle(thanh, r.X, r.Y + 6, 3, Math.Max(2, r.Height - 12));
                }
                using (var pen = new Pen(Color.FromArgb(241, 245, 249)))
                    e.Graphics.DrawLine(pen, r.Left, r.Bottom - 1, r.Right, r.Bottom - 1);
                // Vẽ luôn chữ của cả dòng tại đây (không phụ thuộc DrawSubItem): Windows có lúc chỉ gọi
                // DrawItem (đổi chọn, hover, cuộn) -> nếu chữ vẽ ở DrawSubItem sẽ bị nền đè mất.
                const TextFormatFlags co = TextFormatFlags.Left | TextFormatFlags.VerticalCenter |
                    TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix |
                    TextFormatFlags.NoPadding | TextFormatFlags.SingleLine;
                if (laNhom)
                {
                    int x = r.X + 16;
                    var vung = new Rectangle(x, r.Y, Math.Max(0, r.Right - x - 8), r.Height - 1);
                    TextRenderer.DrawText(e.Graphics, e.Item.Text, _fontDam ?? lvInfo.Font,
                        vung, Color.FromArgb(30, 41, 59), co);
                }
                else
                {
                    int left = r.X;
                    for (int i = 0; i < lvInfo.Columns.Count && i < e.Item.SubItems.Count; i++)
                    {
                        int w = lvInfo.Columns[i].Width;
                        var vung = new Rectangle(left + 14, r.Y, Math.Max(0, w - 18), r.Height - 1);
                        TextRenderer.DrawText(e.Graphics, e.Item.SubItems[i].Text, lvInfo.Font,
                            vung, i == 0 ? MauPhu : MauChu, co);
                        left += w;
                    }
                }
                e.DrawDefault = false;
            }
            // Mọi thứ đã vẽ ở DrawItem; vẫn phải gắn handler để ListView không tự vẽ mặc định đè lên
            private void LvInfo_DrawSubItem(object? sender, DrawListViewSubItemEventArgs e)
            {
                e.DrawDefault = false;
            }
            // Co 2 cột vừa khít khung (không để lộ thanh cuộn ngang khi thanh cuộn dọc xuất hiện)
            private void CanChinhCot()
            {
                if (_dangCanCot || lvInfo == null || lvInfo.IsDisposed || lvInfo.Columns.Count < 2)
                    return;
                int tong = lvInfo.ClientSize.Width;
                if (tong <= 0) return;
                _dangCanCot = true;
                try
                {
                    // Cột "Thành phần" rộng theo chữ dài nhất (đo thật, đúng mọi DPI), không quá 45% khung
                    float tl = lvInfo.DeviceDpi / 96f;
                    int canThiet = _rongCot1CanThiet > 0 ? _rongCot1CanThiet : (int)(200 * tl);
                    int cot1 = Math.Max((int)(120 * tl), Math.Min(canThiet, (int)(tong * 0.45f)));
                    int cot2 = Math.Max(80, tong - cot1 - 1);
                    if (lvInfo.Columns[0].Width != cot1) lvInfo.Columns[0].Width = cot1;
                    if (lvInfo.Columns[1].Width != cot2) lvInfo.Columns[1].Width = cot2;
                    if (lvInfo.IsHandleCreated)
                        ShowScrollBar(lvInfo.Handle, SB_HORZ, false);
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"CanChinhCot: {ex.Message}");
                }
                finally
                {
                    _dangCanCot = false;
                }
            }
            private Panel TaoTheBieuDo(
                string title,
                out BieuDoTron3D bieuDo,
                out SmoothLabel detailLabel)
            {
                var card = new SmoothPanel
                {
                    Dock = DockStyle.Fill,
                    BackColor = MauThe,
                    Margin = new Padding(0, 4, 0, 8),
                    Padding = new Padding(12, 10, 12, 12)
                };
                card.Paint += (s, e) => VeTheWeb(e.Graphics, card.Width, card.Height);
                var lblTitle = new Label
                {
                    Text = title,
                    Dock = DockStyle.Top,
                    Height = 22,
                    Font = TaoFontRieng(8.5F, FontStyle.Bold),
                    ForeColor = MauPhu,
                    BackColor = Color.Transparent,
                    TextAlign = ContentAlignment.MiddleLeft,
                    AutoEllipsis = true
                };
                detailLabel = new SmoothLabel
                {
                    Text = "Đang thu thập dữ liệu...",
                    Dock = DockStyle.Bottom,
                    Height = 22,
                    Font = TaoFontRieng(8.5F),
                    ForeColor = MauPhu,
                    BackColor = MauThe,
                    TextAlign = ContentAlignment.MiddleCenter
                };
                bieuDo = new BieuDoTron3D
                {
                    Dock = DockStyle.Fill,
                    BackColor = MauThe
                };
                card.Controls.Add(bieuDo);
                card.Controls.Add(detailLabel);
                card.Controls.Add(lblTitle);
                return card;
            }
            private void DatKhoangChiaAnToan()
            {
                if (split == null || split.IsDisposed ||
                    !split.IsHandleCreated || split.ClientSize.Width <= 0)
                    return;
                try
                {
                    // Ưu tiên cột biểu đồ (chú thích đủ tên + dung lượng + %): ~52% bề ngang, tối thiểu 430 / tối đa 760
                    // (px ở 100%, nhân theo DPI); bảng cấu hình bên phải giữ tối thiểu 330 để không quá hẹp.
                    float tl = DeviceDpi / 96f;
                    int targetDistance = (int)Math.Clamp(split.ClientSize.Width * 0.52f, 430f * tl, 760f * tl);
                    targetDistance = Math.Min(targetDistance, split.ClientSize.Width - split.SplitterWidth - (int)(330f * tl));
                    if (targetDistance < split.Panel1MinSize)
                        targetDistance = split.Panel1MinSize;
                    int maxAllowed = split.ClientSize.Width - split.Panel2MinSize - split.SplitterWidth;
                    if (targetDistance > maxAllowed)
                        targetDistance = Math.Max(split.Panel1MinSize, maxAllowed);
                    if (targetDistance > 0 && targetDistance < split.ClientSize.Width)
                    {
                        split.SplitterDistance = targetDistance;
                    }
                }
                catch { }
            }
            private async Task LoadListViewDataAsync()
            {
                lvInfo.Items.Clear();
                var listItems = await Task.Run(() =>
                {
                    var items = new System.Collections.Generic.List<ListViewItem>();
                    void AddGroupHeader(string groupName)
                    {
                        var lvi = new ListViewItem(groupName) { Tag = true };
                        items.Add(lvi);
                    }
                    void AddRow(string title, string value)
                    {
                        var lvi = new ListViewItem(title) { Tag = false };
                        lvi.SubItems.Add(string.IsNullOrWhiteSpace(value) ? "Không xác định" : value);
                        items.Add(lvi);
                    }
                    // 1. Môi trường Windows
                    AddGroupHeader("Môi trường Windows");
                    AddRow("Hệ điều hành", LayWindowsVersionChiTiet());
                    AddRow("Kiến trúc hệ điều hành", LayKienTruc(RuntimeInformation.OSArchitecture));
                    AddRow("Loại máy tính", LayLoaiMayTinh());
                    AddRow("Phân quyền ứng dụng", LayTrangThaiUAC());
                    // 2. Cấu hình hiển thị & Vùng
                    AddGroupHeader("Cấu hình hiển thị & Vùng");
                    try
                    {
                        var screen = Screen.PrimaryScreen;
                        if (screen != null)
                        {
                            AddRow("Độ phân giải màn hình", $"{screen.Bounds.Width} x {screen.Bounds.Height}");
                        }
                    }
                    catch { }
                    try
                    {
                        using var g = CreateGraphics();
                        AddRow("Tỷ lệ thu phóng (Scaling)", $"{g.DpiX / 96d * 100d:0}%");
                    }
                    catch { }
                    AddRow("Định dạng vùng (Culture)", $"{System.Globalization.CultureInfo.CurrentCulture.DisplayName} (dd/MM/yyyy)");
                    // 3. Cấu hình thiết bị
                    AddGroupHeader("Cấu hình thiết bị");
                    AddRow("Vi xử lý (CPU)", GetCpuName());
                    AddRow("Số luồng xử lý", $"{Environment.ProcessorCount} Luồng");
                    AddRow("Định danh thiết bị", LayUUIDMayTinh());
                    // 4. Khả năng lưu trữ
                    AddGroupHeader("Khả năng lưu trữ");
                    string thuMucPM = ThuMucPhanMem();
                    string goiPM = string.Empty;
                    try { goiPM = Path.GetPathRoot(thuMucPM) ?? string.Empty; } catch { }
                    foreach (var drive in DriveInfo.GetDrives())
                    {
                        try
                        {
                            if (!drive.IsReady) continue;
                            double totalGB = drive.TotalSize / 1024d / 1024d / 1024d;
                            double freeGB = drive.AvailableFreeSpace / 1024d / 1024d / 1024d;
                            bool laOPM = string.Equals(drive.Name, goiPM, StringComparison.OrdinalIgnoreCase);
                            AddRow(laOPM ? $"Ổ đĩa [{drive.Name.TrimEnd('\\')}] (chứa phần mềm)" : $"Ổ đĩa [{drive.Name.TrimEnd('\\')}]",
                                $"Trống {freeGB:0} GB / Tổng {totalGB:0} GB ({drive.DriveFormat})");
                        }
                        catch { }
                    }
                    AddRow("Thư mục phần mềm", thuMucPM);
                    // 5. Môi trường triển khai
                    AddGroupHeader("Môi trường triển khai");
                    AddRow("Phiên bản phần mềm", LayPhienBanPhanMem());
                    AddRow("Nền tảng biên dịch", LayNenTangBienDich());
                    AddRow("Môi trường chạy .NET", $"{LayDotNetRuntime()} (Microsoft)");
                    AddRow("Kiến trúc ứng dụng", $"{LayKienTruc(RuntimeInformation.ProcessArchitecture)} ({LayMaNenTang()})");
                    AddRow("Bộ thu gom bộ nhớ (GC)", LayCheDoGC());
                    AddRow("Giao diện", $"Windows Forms {LayPhienBanThuVien(typeof(Form))} · Krypton Toolkit {LayPhienBanThuVien(typeof(Krypton.Toolkit.KryptonForm))}");
                    AddRow("Cơ sở dữ liệu", $"SQLite {LayPhienBanSqlite()} · Microsoft.Data.Sqlite {LayPhienBanThuVien(typeof(Microsoft.Data.Sqlite.SqliteConnection))}");
                    AddRow("Xử lý Excel", $"ClosedXML {LayPhienBanThuVien(typeof(ClosedXML.Excel.XLWorkbook))}");
                    // 6. Phần mềm hỗ trợ
                    AddGroupHeader("Phần mềm hỗ trợ");
                    AddRow("Ứng dụng xử lý Excel", LayUngDungDocExcel());
                    return items;
                });
                if (IsDisposed || !IsHandleCreated) return;
                lvInfo.BeginUpdate();
                lvInfo.Items.AddRange(listItems.ToArray());
                lvInfo.EndUpdate();
                try
                {
                    int max = 0;
                    foreach (ListViewItem it in lvInfo.Items)
                    {
                        if (it.Tag is bool nhom && nhom) continue;
                        max = Math.Max(max, TextRenderer.MeasureText(it.Text, lvInfo.Font).Width);
                    }
                    _rongCot1CanThiet = max + LogicalToDeviceUnits(30);   // lề trái 14 + phải 16
                }
                catch { }
                CanChinhCot();   // thêm dòng có thể làm hiện thanh cuộn dọc -> co lại cột cho vừa khung
                lvInfo.Invalidate();   // vẽ lại ngay, không đợi người dùng bấm/hover
            }
            private void HardwareSafePollingLoop(CancellationToken token)
            {
                var computerInfo = new ComputerInfo();
                // Lượt đầu: tính dung lượng thư mục phần mềm ngay; sau đó 60 giây tính lại 1 lần (chỉ đọc kích thước tệp)
                DocSoLieuODia(true, token);
                int dem = 0;
                while (!token.IsCancellationRequested)
                {
                    try
                    {
                        if (token.WaitHandle.WaitOne(1000))
                            break;
                    }
                    catch (ObjectDisposedException)
                    {
                        break;
                    }
                    DocSoLieuRam(computerInfo);
                    if (++dem % 60 == 0)
                        DocSoLieuODia(true, token);
                }
            }
            private void DocSoLieuRam(ComputerInfo computerInfo)
            {
                try
                {
                    long tong = (long)Math.Min(computerInfo.TotalPhysicalMemory, (ulong)long.MaxValue);
                    long conTrong = (long)Math.Min(computerInfo.AvailablePhysicalMemory, (ulong)long.MaxValue);
                    if (tong <= 0) return;
                    conTrong = Math.Clamp(conTrong, 0, tong);
                    long phanMem = 0;
                    try
                    {
                        using var curProc = Process.GetCurrentProcess();
                        phanMem = curProc.WorkingSet64;
                    }
                    catch
                    {
                        phanMem = GC.GetTotalMemory(false);
                    }
                    phanMem = Math.Clamp(phanMem, 0, tong - conTrong);
                    _ram = new SoLieuRam { Tong = tong, ConTrong = conTrong, PhanMem = phanMem };
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"DocSoLieuRam: {ex.Message}");
                }
            }
            // Thư mục chứa PhanMemThiDua2026.exe (đã bỏ dấu \ cuối)
            private static string ThuMucPhanMem()
            {
                try
                {
                    string d = AppContext.BaseDirectory;
                    return Path.TrimEndingDirectorySeparator(string.IsNullOrEmpty(d) ? Application.StartupPath : d);
                }
                catch
                {
                    return Application.StartupPath;
                }
            }
            // Tổng kích thước mọi tệp trong thư mục (kể cả thư mục con). Chỉ đọc thông tin tệp, không mở nội dung;
            // bỏ qua mục không có quyền và liên kết (reparse point) để không đi lạc ra ngoài thư mục.
            private static long TinhDungLuongThuMuc(string thuMuc, CancellationToken token)
            {
                long tong = 0;
                var tuyChon = new EnumerationOptions
                {
                    RecurseSubdirectories = true,
                    IgnoreInaccessible = true,
                    ReturnSpecialDirectories = false,
                    AttributesToSkip = FileAttributes.ReparsePoint
                };
                foreach (FileInfo tep in new DirectoryInfo(thuMuc).EnumerateFiles("*", tuyChon))
                {
                    if (token.IsCancellationRequested) break;
                    try { tong += tep.Length; } catch { }
                }
                return tong;
            }
            private void DocSoLieuODia(bool tinhThuMuc, CancellationToken token)
            {
                try
                {
                    string thuMuc = ThuMucPhanMem();
                    string? goc = Path.GetPathRoot(thuMuc);
                    if (string.IsNullOrEmpty(goc)) return;
                    var o = new DriveInfo(goc);
                    if (!o.IsReady) return;
                    var kq = new SoLieuODia
                    {
                        ThuMuc = thuMuc,
                        TenO = o.Name.TrimEnd('\\'),
                        DinhDang = o.DriveFormat,
                        Tong = o.TotalSize,
                        ConTrong = Math.Clamp(o.TotalFreeSpace, 0, o.TotalSize)
                    };
                    SoLieuODia? cu = _oDia;
                    if (tinhThuMuc)
                    {
                        kq.PhanMem = TinhDungLuongThuMuc(thuMuc, token);
                        kq.DaTinhThuMuc = !token.IsCancellationRequested;
                        if (!kq.DaTinhThuMuc && cu != null) { kq.PhanMem = cu.PhanMem; kq.DaTinhThuMuc = cu.DaTinhThuMuc; }
                    }
                    else if (cu != null)
                    {
                        kq.PhanMem = cu.PhanMem;
                        kq.DaTinhThuMuc = cu.DaTinhThuMuc;
                    }
                    kq.PhanMem = Math.Clamp(kq.PhanMem, 0, kq.Tong - kq.ConTrong);
                    _oDia = kq;
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"DocSoLieuODia: {ex.Message}");
                }
            }
            private static string DinhDangDungLuong(long b)
            {
                double mb = b / 1024d / 1024d;
                if (mb >= 1024d * 1024d) return $"{mb / 1024d / 1024d:0.00} TB";
                if (mb >= 1024d) return $"{mb / 1024d:0.00} GB";
                return $"{mb:0.0} MB";
            }
            private static double PhanTram(long phan, long tong) => tong > 0 ? phan * 100d / tong : 0d;
            private void ApSoLieuLenBieuDo()
            {
                try
                {
                    SoLieuRam? r = _ram;
                    if (r != null)
                    {
                        long khac = Math.Max(0, r.Tong - r.ConTrong - r.PhanMem);
                        chartRam.DatSoLieu(new[]
                        {
                            new BieuDoTron3D.PhanManh { Ten = "Phần mềm thi đua", GiaTri = r.PhanMem, ChuGiaTri = DinhDangDungLuong(r.PhanMem), Mau = MauPhanMem },
                            new BieuDoTron3D.PhanManh { Ten = "Ứng dụng khác", GiaTri = khac, ChuGiaTri = DinhDangDungLuong(khac), Mau = MauUngDungKhac },
                            new BieuDoTron3D.PhanManh { Ten = "Còn trống", GiaTri = r.ConTrong, ChuGiaTri = DinhDangDungLuong(r.ConTrong), Mau = MauConTrong }
                        });
                        string t = $"Đã dùng {DinhDangDungLuong(r.Tong - r.ConTrong)} / {DinhDangDungLuong(r.Tong)}";
                        if (lblRamDetail.Text != t) lblRamDetail.Text = t;
                    }
                    SoLieuODia? d = _oDia;
                    if (d != null)
                    {
                        if (d.DaTinhThuMuc)
                        {
                            long khac = Math.Max(0, d.Tong - d.ConTrong - d.PhanMem);
                            chartODia.DatSoLieu(new[]
                            {
                                new BieuDoTron3D.PhanManh { Ten = "Thư mục phần mềm", GiaTri = d.PhanMem, ChuGiaTri = DinhDangDungLuong(d.PhanMem), Mau = MauPhanMem },
                                new BieuDoTron3D.PhanManh { Ten = "Ứng dụng, dữ liệu khác", GiaTri = khac, ChuGiaTri = DinhDangDungLuong(khac), Mau = MauUngDungKhac },
                                new BieuDoTron3D.PhanManh { Ten = "Còn trống", GiaTri = d.ConTrong, ChuGiaTri = DinhDangDungLuong(d.ConTrong), Mau = MauConTrong }
                            });
                        }
                        string t = d.DaTinhThuMuc
                            ? $"Ổ {d.TenO} ({d.DinhDang}) · tổng {DinhDangDungLuong(d.Tong)}"
                            : $"Ổ {d.TenO} · đang tính dung lượng thư mục...";
                        if (lblODiaDetail.Text != t) lblODiaDetail.Text = t;
                        string tip = $"Thư mục phần mềm: {d.ThuMuc}";
                        if (_sharedToolTip.GetToolTip(chartODia) != tip)
                        {
                            _sharedToolTip.SetToolTip(chartODia, tip);
                            _sharedToolTip.SetToolTip(lblODiaDetail, tip);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"ApSoLieuLenBieuDo: {ex.Message}");
                }
            }
            private void UpdateTimer_Tick(object? sender, EventArgs e)
            {
                if (_dangDong || IsDisposed || !IsHandleCreated)
                    return;
                ApSoLieuLenBieuDo();
            }
            private void BtnExport_Click(object? sender, EventArgs e)
            {
                try
                {
                    using var sfd = new SaveFileDialog
                    {
                        Title = "Xuất báo cáo trạng thái hệ thống",
                        Filter = "Tệp văn bản (*.txt)|*.txt",
                        FileName = $"BaoCaoHeThong_{DateTime.Now:yyyyMMdd_HHmmss}.txt",
                        OverwritePrompt = true
                    };
                    if (sfd.ShowDialog(this) != DialogResult.OK)
                        return;
                    var sb = new StringBuilder();
                    sb.AppendLine("BÁO CÁO TRẠNG THÁI VÀ CẤU HÌNH HỆ THỐNG");
                    sb.AppendLine($"Thời gian xuất: {DateTime.Now:dd/MM/yyyy HH:mm:ss}");
                    sb.AppendLine(new string('=', 60));
                    SoLieuRam? r = _ram;
                    if (r != null)
                    {
                        long khac = Math.Max(0, r.Tong - r.ConTrong - r.PhanMem);
                        sb.AppendLine($"RAM tổng: {DinhDangDungLuong(r.Tong)}");
                        sb.AppendLine($"  - Phần mềm thi đua : {DinhDangDungLuong(r.PhanMem)} ({PhanTram(r.PhanMem, r.Tong):0.0}%)");
                        sb.AppendLine($"  - Ứng dụng khác    : {DinhDangDungLuong(khac)} ({PhanTram(khac, r.Tong):0.0}%)");
                        sb.AppendLine($"  - Còn trống        : {DinhDangDungLuong(r.ConTrong)} ({PhanTram(r.ConTrong, r.Tong):0.0}%)");
                    }
                    SoLieuODia? d = _oDia;
                    if (d != null)
                    {
                        long khac = Math.Max(0, d.Tong - d.ConTrong - d.PhanMem);
                        sb.AppendLine($"Ổ đĩa {d.TenO} ({d.DinhDang}), tổng: {DinhDangDungLuong(d.Tong)}");
                        sb.AppendLine($"  - Thư mục phần mềm : {(d.DaTinhThuMuc ? DinhDangDungLuong(d.PhanMem) + $" ({PhanTram(d.PhanMem, d.Tong):0.0}%)" : "đang tính")}");
                        sb.AppendLine($"  - Ứng dụng khác    : {DinhDangDungLuong(khac)} ({PhanTram(khac, d.Tong):0.0}%)");
                        sb.AppendLine($"  - Còn trống        : {DinhDangDungLuong(d.ConTrong)} ({PhanTram(d.ConTrong, d.Tong):0.0}%)");
                    }
                    sb.AppendLine(new string('-', 60));
                    foreach (ListViewItem item in lvInfo.Items)
                    {
                        bool isHeader = item.Tag is bool b && b;
                        if (isHeader)
                        {
                            sb.AppendLine();
                            sb.AppendLine($"[{item.Text}]");
                        }
                        else
                        {
                            string val = item.SubItems.Count > 1 ? item.SubItems[1].Text : "";
                            sb.AppendLine($"  {item.Text,-25}: {val}");
                        }
                    }
                    File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(true));
                    Module_NhatKy.GhiNhatKy(Module_TaiKhoan.TenTaiKhoan_RAM, "Xuất báo cáo trạng thái hệ thống", $"Tệp: {Path.GetFileName(sfd.FileName)}");
                    MessageBox.Show(
                        this,
                        "Xuất báo cáo hệ thống thành công!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        this,
                        $"Không thể xuất báo cáo.\nChi tiết lỗi: {ex.Message}",
                        Module_HeThong.TieuDe_Loi,
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            protected override void Dispose(bool disposing)
            {
                base.Dispose(disposing);   // giải phóng ListView trước rồi mới giải phóng font/ImageList nó đang dùng
                if (disposing)
                {
                    _fontDam?.Dispose();
                    _fontDam = null;
                    _fontTieuDe?.Dispose();
                    _fontTieuDe = null;
                    _anhChieuCaoDong?.Dispose();
                    _anhChieuCaoDong = null;
                    foreach (var f in _fontTaoRieng) f.Dispose();
                    _fontTaoRieng.Clear();
                }
            }
            protected override void OnFormClosed(FormClosedEventArgs e)
            {
                _dangDong = true;
                try
                {
                    updateTimer?.Stop();
                    updateTimer?.Dispose();
                    _monitorCts?.Cancel();
                    _monitorCts?.Dispose();
                }
                catch { }
                base.OnFormClosed(e);
            }
        }
        private sealed class SmoothLabel : Label
        {
            public SmoothLabel()
            {
                SetStyle(
                    ControlStyles.OptimizedDoubleBuffer |
                    ControlStyles.AllPaintingInWmPaint |
                    ControlStyles.UserPaint |
                    ControlStyles.ResizeRedraw,
                    true);
                UpdateStyles();
            }
            protected override void OnPaint(PaintEventArgs e)
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
                using var bgBrush = new SolidBrush(BackColor);
                e.Graphics.FillRectangle(bgBrush, ClientRectangle);
                using var textBrush = new SolidBrush(ForeColor);
                var sf = new StringFormat
                {
                    Alignment = GetStringAlignment(TextAlign),
                    LineAlignment = GetStringLineAlignment(TextAlign)
                };
                var rect = new Rectangle(ClientRectangle.X, ClientRectangle.Y, ClientRectangle.Width, ClientRectangle.Height);
                e.Graphics.DrawString(Text, Font, textBrush, rect, sf);
            }
            private static StringAlignment GetStringAlignment(ContentAlignment align) => align switch
            {
                ContentAlignment.TopLeft or ContentAlignment.MiddleLeft or ContentAlignment.BottomLeft => StringAlignment.Near,
                ContentAlignment.TopCenter or ContentAlignment.MiddleCenter or ContentAlignment.BottomCenter => StringAlignment.Center,
                _ => StringAlignment.Far,
            };
            private static StringAlignment GetStringLineAlignment(ContentAlignment align) => align switch
            {
                ContentAlignment.TopLeft or ContentAlignment.TopCenter or ContentAlignment.TopRight => StringAlignment.Near,
                ContentAlignment.MiddleCenter or ContentAlignment.MiddleLeft or ContentAlignment.MiddleRight => StringAlignment.Center,
                _ => StringAlignment.Far, // Thay Bottom thành Far ở đây
            };
        }
    }
}
///Yêu mèo cam
//#nullable enable