///TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026
using Krypton.Toolkit;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
// ==== HẰNG SỐ DÙNG CHUNG (TRÁNH MAGIC STRING RẢI RÁC) ====
namespace PhanMemThiDua2026
{
    //TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026
    public partial class Form6_13_CaiDat_PhienBanVaLienHe : Form
    {
        private readonly Color _focusColor = Module_GiaoDienCapKhoa.Xanh; // cùng tông xanh lá của giao diện
        private readonly Dictionary<Control, Color> _originalBorderColors = new();
        public Form6_13_CaiDat_PhienBanVaLienHe()
        {
            InitializeComponent();
            Module_BieuTuongNut.ApDung(this);   // biểu tượng nút: Hiện đại = tự vẽ, Cổ điển = ảnh gốc nhúng trong exe
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MaximizeBox = false;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            // THÊM DÒNG NÀY ĐỂ ÁP DỤNG GIAO DIỆN WEB
            Module_GiaoDien_6_13_CaiDat_PhienBanVaLienHe.ApDung(this);
        }
        private void Form6_13_CaiDat_PhienBanVaLienHe_Load(object? sender, EventArgs e)
        {
            textBox_PhienBanPhanMem.Text += Module_PhienBan.SoftwareVersion;
            textBox_ThongTinNgayCapNhat.Text += Module_PhienBan.NgayThangNamCapNhat;
            InitToolTips(); // Đã thêm gọi hàm khởi tạo ToolTips
            HienThiThongTinChuKySo();
            InitFocusHighlight(tabPage1);
            InitFocusHighlight(tabPage2);
        }
        private void kryptonButton1_Dong_Click(object? sender, EventArgs e) => this.Close();
        private void kryptonButton1_DongFrom_Click(object? sender, EventArgs e) => this.Close();
        private void InitToolTips()
        {
            toolTip1.IsBalloon = true;
            toolTip1.ToolTipTitle = Module_HeThong.Goi_Y_Thao_Tac;
            toolTip1.ToolTipIcon = ToolTipIcon.Info;
            toolTip1.InitialDelay = 300;
            toolTip1.AutoPopDelay = 2000;
            toolTip1.ReshowDelay = 100;
            toolTip1.ShowAlways = true;
            var tips = new Dictionary<Control, string>
                    {
                        { kryptonButton1_DongFrom, "Đóng cửa sổ hiện tại" },
                        { kryptonButton1_Dong, "Đóng cửa sổ hiện tại" }
                    };
            foreach (var tip in tips)
            {
                if (tip.Key != null) toolTip1.SetToolTip(tip.Key, tip.Value);
            }
        }
        #region Thông tin chữ ký số (Textbox + màu)
    private const string PLACEHOLDER = "—";
    //private const string DATE_FORMAT = "dd/MM/yyyy";
    /// <summary>
    /// Kết quả xác thực chữ ký số — tách biệt hoàn toàn khỏi tầng hiển thị (UI),
    /// giúp hàm kiểm tra có thể unit-test độc lập, không phụ thuộc Form/Control.
    /// </summary>
    private sealed record KetQuaChuKySo(string TrangThai, string NguoiKyHoacNhaPhatHanh, string ThoiHanHieuLuc, string Thumbprint, string GhiChu,  Color MauHienThi);
    /// <summary>
    /// Hiển thị thông tin chữ ký số của file thực thi hiện tại lên giao diện.
    /// Chạy bất đồng bộ để không chặn luồng UI trong lúc kiểm tra revocation qua mạng.
    /// </summary>
    private async void HienThiThongTinChuKySo()
    {
        string exePath = Application.ExecutablePath;
        textBox_TenPhanMem.Text = Module_PhienBan.TenPhanMem;
        textBox_PhienBan.Text = Module_PhienBan.SoftwareVersion;
        // Trạng thái khởi tạo trong lúc chờ kiểm tra
        SetTrangThai("Unknown", "Unknown", PLACEHOLDER, PLACEHOLDER,
            "Software integrity has not been evaluated", Color.DimGray);
        if (!File.Exists(exePath))
        {
            SetTrangThai("Executable file not found", PLACEHOLDER, PLACEHOLDER, PLACEHOLDER,
                "⚠ The application executable file does not exist", Color.Red);
            return;
        }
        // Băm toàn bộ tệp .exe mất thời gian: chạy ở luồng nền để không đơ form
        KetQuaChuKySo ketQua = await Task.Run(() => KiemTraChuKySo(exePath));
        if (IsDisposed) return;
        SetTrangThai(
            ketQua.TrangThai,
            ketQua.NguoiKyHoacNhaPhatHanh,
            ketQua.ThoiHanHieuLuc,
            ketQua.Thumbprint,
            ketQua.GhiChu,
            ketQua.MauHienThi);
    }
    /// <summary>
    /// Kiểm tra chữ ký số của file thực thi — KHÔNG đụng tới UI.
    /// Tính hợp lệ do Module_KiemTraChuKy quyết định (có đối chiếu nội dung tệp); chứng thư chỉ để hiển thị.
    /// </summary>
    private static KetQuaChuKySo KiemTraChuKySo(string exePath)
    {
        try
        {
            var trangThai = Module_KiemTraChuKy.KiemTra(exePath);
            if (trangThai == Module_KiemTraChuKy.TrangThai.ChuaKy)
                return new KetQuaChuKySo("Not digitally signed", PLACEHOLDER, PLACEHOLDER, PLACEHOLDER,
                    "⚠ The software origin cannot be verified", Color.Red);
            // SYSLIB0057 (.NET 9+): chưa có API thay thế để lấy chứng thư người ký Authenticode từ tệp exe => giữ nguyên.
#pragma warning disable SYSLIB0057
            using var cert = new X509Certificate2(X509Certificate.CreateFromSignedFile(exePath));
#pragma warning restore SYSLIB0057
            var (tieuDe, ketLuan, mau) = trangThai switch
            {
                Module_KiemTraChuKy.TrangThai.HopLe => ("Digitally signed – Verified",
                    "✔ Software integrity verified. Certificate chain valid.", Color.Green),
                Module_KiemTraChuKy.TrangThai.BiSua => ("File has been modified",
                    "⚠ The file was changed after it was signed", Color.Red),
                Module_KiemTraChuKy.TrangThai.KhacNguoiPhatHanh => ("Signed by another publisher",
                    "⚠ Not signed with the developer's root certificate", Color.Red),
                Module_KiemTraChuKy.TrangThai.HetHan => ("Digital signature expired",
                    "⚠ The digital certificate is no longer valid", Color.OrangeRed),
                Module_KiemTraChuKy.TrangThai.ChuaTinCay => ("Certificate not trusted",
                    "⚠ The root certificate is not installed on this computer", Color.OrangeRed),
                Module_KiemTraChuKy.TrangThai.DaThuHoi => ("Certificate revoked",
                    "⚠ The signing certificate has been revoked by the developer", Color.Red),
                _ => ("Invalid digital signature", "⚠ Digital signature verification failed", Color.Red)
            };
            return new KetQuaChuKySo(tieuDe,
                trangThai == Module_KiemTraChuKy.TrangThai.HopLe ? LayNguoiKy(cert) : LayTenNhaPhatHanh(cert),
                $"{cert.NotBefore:dd/MM/yyyy HH:mm:ss} → {cert.NotAfter:dd/MM/yyyy HH:mm:ss}",
                cert.Thumbprint, ketLuan, mau);
        }
        catch (Exception ex)
        {
            // Lỗi không lường trước (I/O, quyền truy cập...) — ghi log để chẩn đoán sau này
            Module_NhatKy.GhiNhatKy("System", "Kiểm tra chữ ký số",
                $"Lỗi không xác định khi kiểm tra chữ ký số: {ex.Message}");
            return new KetQuaChuKySo("Unable to read digital signature", PLACEHOLDER, PLACEHOLDER, PLACEHOLDER,
                "⚠ Digital signature verification failed", Color.Red);
        }
    }
    private void SetTrangThai(
                    string trangThai,
                    string nhaPhatHanh,
                    string thoiGianKy,
                    string dauVanTay,
                    string ketLuan,
                    Color mau)
        {
            textBox_TrangThai.Text = trangThai;
            textBox_TrangThai.ForeColor = mau;
            textBox_ChuKySo.Text = nhaPhatHanh;
            textBox_ThoiGianKy.Text = thoiGianKy;
            textBox_DauVanTayDienTu.Text = dauVanTay;
            textBox_KetLuan.Text = ketLuan;
            textBox_KetLuan.ForeColor = mau;
        }
        private static string LayTenNhaPhatHanh(X509Certificate2 cert)
        {
            if (cert == null || string.IsNullOrWhiteSpace(cert.Subject))
                return "Không xác định";
            // Ưu tiên tổ chức (O=)
            foreach (string part in cert.Subject.Split(','))
            {
                string item = part.Trim();
                if (item.StartsWith("O=", StringComparison.OrdinalIgnoreCase))
                    return item.Substring(2).Trim();
            }
            // Fallback
            return cert.GetNameInfo(X509NameType.SimpleName, false);
        }
        private static string LayNguoiKy(X509Certificate2 cert)
        {
            if (cert == null)
                return "Không xác định";
            // Ưu tiên CN / SimpleName
            string ten = cert.GetNameInfo(X509NameType.SimpleName, false);
            if (!string.IsNullOrWhiteSpace(ten))
                return ten;
            // Fallback cuối
            return cert.Subject;
        }
        #endregion
        private void InitFocusHighlight(Control parent)
        {
            foreach (Control ctrl in parent.Controls)
            {
                if (ctrl is KryptonTextBox ktb)
                {
                    ktb.GotFocus -= KryptonTextBox_GotFocus;
                    ktb.LostFocus -= KryptonTextBox_LostFocus;
                    ktb.GotFocus += KryptonTextBox_GotFocus;
                    ktb.LostFocus += KryptonTextBox_LostFocus;
                    // Lưu trạng thái viền ban đầu (chỉ lưu 1 lần)
                    if (!_originalBorderColors.ContainsKey(ktb))
                        _originalBorderColors[ktb] = ktb.StateCommon.Border.Color1;
                }
                if (ctrl.HasChildren)
                    InitFocusHighlight(ctrl);
            }
        }
        private void KryptonTextBox_GotFocus(object? sender, EventArgs e)
        {
            if (sender is KryptonTextBox ktb)
            {
                ktb.StateCommon.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.All;
                ktb.StateCommon.Border.Color1 = _focusColor;
                ktb.StateCommon.Border.Color2 = _focusColor;
                ktb.StateCommon.Border.Width = 1;   // giữ 1 px: viền 2 px làm ô cao hơn khung, bị cắt cạnh dưới
                ktb.Refresh(); // nhẹ hơn Update()
            }
        }
        private void KryptonTextBox_LostFocus(object? sender, EventArgs e)
        {
            if (sender is KryptonTextBox ktb)
            {
                if (_originalBorderColors.TryGetValue(ktb, out Color originalColor))
                {
                    ktb.StateCommon.Border.Color1 = originalColor;
                    ktb.StateCommon.Border.Color2 = originalColor;
                }
                ktb.StateCommon.Border.Width = 1;
                ktb.Refresh();
            }
        }
    }
}
//TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026
