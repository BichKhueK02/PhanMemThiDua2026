// TÓM TẮT MODULE Module_KhoiDongLai (tự sinh bằng công cụ quét Roslyn E:\25. TomTatModule, không sửa tay, chạy lại công cụ để cập nhật)
// Khai báo: Module_KhoiDongLai (static class)
// Được dùng ở 3 tệp: 2 form, 1 tệp khác.
//    Các form gọi: Form6_1_CaiDat_TrangChinh, Form7_3_CongCu_ChuyenGiaoDuLieu
//    Tệp khác gọi: Program
//
// 1. Hàm ChoTienTrinhCuThoat được gọi ở 1 tệp:
//    - Program, trong hàm: Main
//
// 2. Hàm DongManHinhCho được gọi ở 1 tệp:
//    - Program, trong hàm: DamBaoCoKhoaBaoMat, HienThongBaoXanh, KiemTraViTriPhanMem, Main
//
// 3. Hàm KhoiDongLaiPhanMem được gọi ở 2 tệp:
//    - Form6_1_CaiDat_TrangChinh, trong hàm: HoiDongPhanMemDeApDungGiaoDien, kryptonButton_ResetDuLieu_Click
//    - Form7_3_CongCu_ChuyenGiaoDuLieu, trong hàm: HienThiKetQuaAsync
// HẾT TÓM TẮT MODULE Module_KhoiDongLai
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing.Drawing2D;
namespace PhanMemThiDua2026
{
    /// <summary>
    /// Đóng hẳn phần mềm rồi TỰ MỞ LẠI (vd. sau khi đổi kiểu giao diện ở Form6_1_CaiDat_TrangChinh).
    /// Cách làm an toàn:
    ///  1) Tiến trình hiện tại chạy 1 bản mới của chính nó với tham số --mo-lai-sau-pid=&lt;pid hiện tại&gt;;
    ///  2) chờ bản mới hiện màn hình chờ (để màn hình không bị trống giữa 2 bản)
    ///     rồi thoát dứt khoát (Module_ThoatAnToan.ThoatDutKhoat: không bị FormClosing của Form1_5_HeThong_KhungChinh chặn, ghi nốt nhật ký);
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
                        // Không dùng Assembly.Location (rỗng khi đóng gói 1 tệp, cảnh báo IL3000)
                        psi.ArgumentList.Add(Path.Combine(AppContext.BaseDirectory,
                            typeof(Module_KhoiDongLai).Assembly.GetName().Name + ".dll"));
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
        // Màn hình chờ chạy trên luồng riêng: luồng chính còn bận chờ bản cũ, khởi tạo CSDL, dựng Form1_1_HeThong_DangNhap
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
        /// <summary>
        /// Thẻ nhỏ nền xanh lá, bo góc, giữa màn hình "Đang khởi động lại...", không giành tiêu điểm, tự đóng sau 20 giây.
        /// Tự vẽ toàn bộ (không có control con); mỗi nhịp chỉ vẽ lại vùng thanh chạy.
        /// </summary>
        [DesignerCategory("Code")]
        private sealed class ManHinhCho : Form
        {
            private const int ChuKyThanhMs = 1300;   // thời gian vạch sáng chạy hết một lượt
            private static readonly Color XanhChuPhu = Color.FromArgb(220, 252, 231);
            private readonly System.Windows.Forms.Timer _hetHan = new() { Interval = ChoToiDaMs };
            private readonly System.Windows.Forms.Timer _nhip = new() { Interval = 15 };
            private readonly Stopwatch _dongHo = Stopwatch.StartNew();
            private readonly Font _fontChinh;
            private readonly Font _fontPhu;
            private readonly Bitmap? _hinh;
            private readonly float _k;
            private readonly RectangleF _ranh;
            public ManHinhCho()
            {
                AutoScaleMode = AutoScaleMode.None;
                FormBorderStyle = FormBorderStyle.None;
                ShowInTaskbar = false;
                StartPosition = FormStartPosition.CenterScreen;
                TopMost = true;
                BackColor = Module_GiaoDienCapKhoa.XanhDam;
                SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
                _k = DeviceDpi / 96f;
                ClientSize = new Size((int)(390 * _k), (int)(116 * _k));
                _ranh = new RectangleF(22 * _k, 88 * _k, 346 * _k, 6 * _k);
                // Cỡ chữ tính bằng điểm ảnh theo DPI để luôn khớp với khung
                _fontChinh = new Font("Segoe UI Semibold", 16F * _k, GraphicsUnit.Pixel);
                _fontPhu = new Font("Segoe UI", 12.5F * _k, GraphicsUnit.Pixel);
                using (var bieuTuong = Module_GiaoDienCapKhoa.BieuTuongExe(128))
                    _hinh = bieuTuong?.ToBitmap();
                Module_FormKhongVien.BoGocCoVien(this, Module_GiaoDienCapKhoa.Xanh);
                var vungThanh = Rectangle.Inflate(Rectangle.Round(_ranh), 2, 2);
                _nhip.Tick += (_, _) => Invalidate(vungThanh);
                _nhip.Start();
                _hetHan.Tick += (_, _) => Close();
                _hetHan.Start();
            }
            protected override bool ShowWithoutActivation => true;
            protected override void OnPaint(PaintEventArgs e)
            {
                Graphics g = e.Graphics;
                using (var nen = new LinearGradientBrush(ClientRectangle, Module_GiaoDienCapKhoa.XanhSam, Module_GiaoDienCapKhoa.Xanh, 0f))
                    g.FillRectangle(nen, ClientRectangle);
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                var vong = new RectangleF(22 * _k, 20 * _k, 50 * _k, 50 * _k);
                g.FillEllipse(Brushes.White, vong);
                if (_hinh != null)
                {
                    vong.Inflate(-9 * _k, -9 * _k);
                    g.DrawImage(_hinh, vong);
                }
                int x = (int)(86 * _k);
                TextRenderer.DrawText(g, "Đang khởi động lại phần mềm...", _fontChinh, new Point(x, (int)(23 * _k)),
                    Color.White, TextFormatFlags.NoPadding);
                TextRenderer.DrawText(g, "Vui lòng chờ trong giây lát", _fontPhu, new Point(x + (int)_k, (int)(49 * _k)),
                    XanhChuPhu, TextFormatFlags.NoPadding);
                VeThanhChay(g);
            }
            private void VeThanhChay(Graphics g)
            {
                float banKinh = _ranh.Height / 2;
                using (var duong = Module_GiaoDienCapKhoa.BoGoc(_ranh, banKinh))
                using (var to = new SolidBrush(Color.FromArgb(70, Color.White)))
                    g.FillPath(to, duong);
                // Vị trí tính theo thời gian thực nên chuyển động đều dù nhịp vẽ bị trễ
                float dai = _ranh.Width * 0.32f;
                float tienDo = _dongHo.ElapsedMilliseconds % ChuKyThanhMs / (float)ChuKyThanhMs;
                float dau = _ranh.X - dai + tienDo * (_ranh.Width + dai);
                float trai = Math.Max(dau, _ranh.X), phai = Math.Min(dau + dai, _ranh.Right);
                if (phai - trai < _ranh.Height) return;
                using var vach = Module_GiaoDienCapKhoa.BoGoc(new RectangleF(trai, _ranh.Y, phai - trai, _ranh.Height), banKinh);
                using var mauVach = new SolidBrush(XanhChuPhu);
                g.FillPath(mauVach, vach);
            }
            protected override void Dispose(bool disposing)
            {
                if (disposing)
                {
                    _nhip.Dispose();
                    _hetHan.Dispose();
                    _fontChinh.Dispose();
                    _fontPhu.Dispose();
                    _hinh?.Dispose();
                }
                base.Dispose(disposing);
            }
        }
    }
}
