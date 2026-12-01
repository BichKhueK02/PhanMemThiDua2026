using System.ComponentModel;
using System.Diagnostics;
namespace PhanMemThiDua2026
{
    /// <summary>
    /// Đóng hẳn phần mềm rồi TỰ MỞ LẠI (vd. sau khi đổi kiểu giao diện ở Form12).
    /// Cách làm an toàn:
    ///  1) Tiến trình hiện tại chạy 1 bản mới của chính nó với tham số --mo-lai-sau-pid=&lt;pid hiện tại&gt;;
    ///  2) chờ bản mới hiện màn hình chờ (để màn hình không bị trống giữa 2 bản)
    ///     rồi thoát dứt khoát (Module_ThoatAnToan.ThoatDutKhoat: không bị FormClosing của Form2 chặn, ghi nốt nhật ký);
    ///  3) bản mới (Program.Main gọi ChoTienTrinhCuThoat) CHỜ tiến trình cũ kết thúc hẳn — nhả khóa "1 phiên bản" và tệp CSDL —
    ///     rồi mới khởi động bình thường (màn hình đăng nhập). Màn hình chờ đóng khi màn hình đăng nhập đã hiện.
    /// </summary>
    internal static class Module_KhoiDongLai
    {
        private const string TienToThamSo = "--mo-lai-sau-pid=";
        private const string TienToTinHieu = @"Local\PhanMemThiDua2026_ManHinhCho_";
        private const int ChoToiDaMs = 20000;
        private const int ChoManHinhChoMs = 2500;
        private static ManHinhCho? _manHinhCho;
        /// <summary>Mở bản mới rồi thoát bản hiện tại. Không mở được bản mới => báo người dùng tự mở lại, vẫn thoát.</summary>
        public static void KhoiDongLaiPhanMem()
        {
            bool daMo = false;
            try
            {
                int pid = Environment.ProcessId;
                string? exe = Environment.ProcessPath;
                if (!string.IsNullOrWhiteSpace(exe) && File.Exists(exe))
                {
                    var psi = new ProcessStartInfo
                    {
                        UseShellExecute = false,
                        WorkingDirectory = AppContext.BaseDirectory
                    };
                    // Chạy bằng "dotnet PhanMemThiDua2026.dll" (hiếm) => phải truyền lại tệp dll
                    if (string.Equals(Path.GetFileNameWithoutExtension(exe), "dotnet", StringComparison.OrdinalIgnoreCase))
                    {
                        psi.FileName = exe;
                        psi.ArgumentList.Add(typeof(Module_KhoiDongLai).Assembly.Location);
                    }
                    else psi.FileName = exe;
                    psi.ArgumentList.Add(TienToThamSo + pid);
                    // Tạo cờ TRƯỚC khi mở bản mới để bản mới chắc chắn tìm thấy
                    using var daHien = new EventWaitHandle(false, EventResetMode.ManualReset, TienToTinHieu + pid);
                    using var p = Process.Start(psi);
                    daMo = p != null;
                    if (p != null)
                    {
                        var dongHo = Stopwatch.StartNew();
                        while (!daHien.WaitOne(50) && !p.HasExited && dongHo.ElapsedMilliseconds < ChoManHinhChoMs) { }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[KhoiDongLai] Mở bản mới: " + ex.Message);
            }
            if (!daMo)
            {
                try
                {
                    MessageBox.Show("Không tự mở lại được phần mềm.\nPhần mềm sẽ đóng, vui lòng mở lại thủ công để dùng giao diện mới.",
                        "Khởi động lại", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                catch { }
            }
            Module_ThoatAnToan.ThoatDutKhoat();
        }
        /// <summary>
        /// Gọi ĐẦU Program.Main (trước khi giữ khóa "1 phiên bản"): nếu được mở lại bằng KhoiDongLaiPhanMem thì hiện màn hình chờ
        /// rồi chờ tiến trình cũ thoát hẳn (tối đa 20 giây). Không có tham số / lỗi bất kỳ => bỏ qua, khởi động như thường.
        /// </summary>
        public static void ChoTienTrinhCuThoat()
        {
            try
            {
                foreach (string ts in Environment.GetCommandLineArgs())
                {
                    if (!ts.StartsWith(TienToThamSo, StringComparison.OrdinalIgnoreCase)) continue;
                    if (!int.TryParse(ts.AsSpan(TienToThamSo.Length), out int pid) || pid == Environment.ProcessId) return;
                    MoManHinhCho(pid);
                    try
                    {
                        using var cu = Process.GetProcessById(pid);   // đã thoát => ArgumentException
                        cu.WaitForExit(ChoToiDaMs);
                    }
                    catch (ArgumentException) { }                     // tiến trình cũ đã kết thúc
                    // Bản cũ đã tắt: bỏ "luôn trên cùng" để hộp thoại khởi động (nếu có) không bị che
                    GuiToiManHinhCho(f => f.TopMost = false);
                    return;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[KhoiDongLai] Chờ tiến trình cũ: " + ex.Message);
            }
        }
        /// <summary>Đóng màn hình chờ (không có thì không làm gì). Gọi khi màn hình đăng nhập đã hiện.</summary>
        public static void DongManHinhCho()
        {
            GuiToiManHinhCho(f => f.Close());
            _manHinhCho = null;
        }
        private static void GuiToiManHinhCho(Action<Form> viec)
        {
            try
            {
                var f = _manHinhCho;
                if (f != null && f.IsHandleCreated && !f.IsDisposed) f.BeginInvoke(() => viec(f));
            }
            catch (Exception ex) { Debug.WriteLine("[KhoiDongLai] Màn hình chờ: " + ex.Message); }
        }
        // Màn hình chờ chạy trên luồng riêng: luồng chính còn bận chờ bản cũ, khởi tạo CSDL, dựng Form1
        private static void MoManHinhCho(int pidCu)
        {
            try
            {
                var sanSang = new ManualResetEventSlim();
                var luong = new Thread(() =>
                {
                    try
                    {
                        using var f = new ManHinhCho();
                        f.Shown += (_, _) =>
                        {
                            f.Refresh();
                            _manHinhCho = f;
                            sanSang.Set();
                            try
                            {
                                if (EventWaitHandle.TryOpenExisting(TienToTinHieu + pidCu, out EventWaitHandle? co))
                                    using (co) co.Set();
                            }
                            catch (Exception ex) { Debug.WriteLine("[KhoiDongLai] Báo bản cũ: " + ex.Message); }
                        };
                        Application.Run(f);
                    }
                    catch (Exception ex) { Debug.WriteLine("[KhoiDongLai] Màn hình chờ: " + ex.Message); }
                    finally { sanSang.Set(); }
                })
                { IsBackground = true, Name = "KhoiDongLai.ManHinhCho" };
                luong.SetApartmentState(ApartmentState.STA);
                luong.Start();
                sanSang.Wait(1500);
            }
            catch (Exception ex) { Debug.WriteLine("[KhoiDongLai] Mở màn hình chờ: " + ex.Message); }
        }
        /// <summary>Thẻ nhỏ giữa màn hình "Đang khởi động lại...", không giành tiêu điểm, tự đóng sau 20 giây.</summary>
        [DesignerCategory("Code")]
        private sealed class ManHinhCho : Form
        {
            private readonly System.Windows.Forms.Timer _hetHan = new() { Interval = ChoToiDaMs };
            public ManHinhCho()
            {
                AutoScaleMode = AutoScaleMode.None;
                FormBorderStyle = FormBorderStyle.None;
                ShowInTaskbar = false;
                StartPosition = FormStartPosition.CenterScreen;
                TopMost = true;
                BackColor = Color.White;
                float k = DeviceDpi / 96f;
                ClientSize = new Size((int)(360 * k), (int)(104 * k));
                var thanh = new ProgressBar
                {
                    Style = ProgressBarStyle.Marquee,
                    MarqueeAnimationSpeed = 25,
                    Bounds = new Rectangle((int)(32 * k), (int)(68 * k), (int)(296 * k), (int)(6 * k))
                };
                var chu = new Label
                {
                    Text = "Đang khởi động lại phần mềm...",
                    Font = new Font("Segoe UI", 11.5F),
                    ForeColor = Color.FromArgb(30, 41, 59),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Bounds = new Rectangle((int)(8 * k), (int)(16 * k), (int)(344 * k), (int)(40 * k))
                };
                Controls.Add(chu);
                Controls.Add(thanh);
                _hetHan.Tick += (_, _) => Close();
                _hetHan.Start();
            }
            protected override bool ShowWithoutActivation => true;
            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);
                using var vien = new Pen(Color.FromArgb(200, 206, 216));
                e.Graphics.DrawRectangle(vien, 0, 0, Width - 1, Height - 1);
            }
            protected override void Dispose(bool disposing)
            {
                if (disposing) _hetHan.Dispose();
                base.Dispose(disposing);
            }
        }
    }
}
