// TÓM TẮT MODULE Module_DatabaseBackup (tự sinh bằng công cụ quét Roslyn E:\25. TomTatModule, không sửa tay, chạy lại công cụ để cập nhật)
// Khai báo: Module_DatabaseBackup (static class)
// Được dùng ở 1 tệp: 1 form.
//    Các form gọi: Form1_5_HeThong_KhungChinh
//
// 1. Hàm HienThiLoi được gọi ở 1 tệp:
//    - Form1_5_HeThong_KhungChinh, trong hàm: pictureBox3_Click
//
// 2. Hàm HienThiThongTinChungThuAsync được gọi ở 1 tệp:
//    - Form1_5_HeThong_KhungChinh, trong hàm: pictureBox3_Click
// HẾT TÓM TẮT MODULE Module_DatabaseBackup
using System.Drawing.Drawing2D;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
namespace PhanMemThiDua2026
{
    internal static class Module_DatabaseBackup
    {
        //TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026
        private const string TIEU_DE_CUA_SO = "Hệ thống xác thực";
        private const string OID_TO_CHUC = "2.5.4.10";
        internal enum MucXacThuc { HopLe, CanhBao, Loi }
        /// <summary>Một dòng thông tin: nhãn, giá trị hiển thị gọn và nội dung đầy đủ (hiện khi rê chuột, đưa vào bản sao chép).</summary>
        internal sealed record DongThongTin(string Nhan, string GiaTri, string? DayDu = null, bool ChuDeu = false);
        /// <summary>Kết quả đọc chứng thư — tách khỏi giao diện để kiểm tra được mà không cần mở cửa sổ.</summary>
        internal sealed record KetQuaXacThuc(
            MucXacThuc Muc,
            string TieuDe,
            string MoTa,
            IReadOnlyList<DongThongTin> ThongTin,
            IReadOnlyList<string> DanhGia,
            DateTime? HieuLucTu = null,
            DateTime? HieuLucDen = null);
        // ===== HÀM HIỂN THỊ CHÍNH =====
        /// <summary>
        /// Xác minh chữ ký ở luồng nền (phải băm cả tệp .exe, ~1 giây) rồi mới mở hộp thoại.
        /// Trả false nếu trong lúc chờ cửa sổ đã đóng/ẩn hoặc đang có hộp thoại khác: không mở chen vào.
        /// </summary>
        public static async Task<bool> HienThiThongTinChungThuAsync(Form chuSoHuu)
        {
            string exePath = Application.ExecutablePath;
            KetQuaXacThuc ketQua = await Task.Run(() => DocChungThu(exePath));
            if (chuSoHuu.IsDisposed || !chuSoHuu.CanFocus) return false;
            HienThi(ketQua, chuSoHuu);
            return true;
        }
        public static void HienThiLoi(string noiDungLoi, IWin32Window? chuSoHuu = null)
            => HienThi(new KetQuaXacThuc(MucXacThuc.Loi, "Lỗi hệ thống", "Hệ thống không thể khởi chạy",
                Array.Empty<DongThongTin>(), new[] { noiDungLoi }), chuSoHuu);
        private static void HienThi(KetQuaXacThuc ketQua, IWin32Window? chuSoHuu)
        {
            using var form = new HopThoaiXacThuc(ketQua, TIEU_DE_CUA_SO);
            if (chuSoHuu == null)
            {
                form.StartPosition = FormStartPosition.CenterScreen;
                form.ShowDialog();
            }
            else form.ShowDialog(chuSoHuu);
        }
        // ===== ĐỌC CHỨNG THƯ VÀ XÁC MINH CHỮ KÝ (chỉ đọc tệp .exe, không truy cập mạng) =====
        internal static KetQuaXacThuc DocChungThu(string exePath)
        {
            if (!File.Exists(exePath))
                return KhongDocDuoc(MucXacThuc.CanhBao, "Không tìm thấy tệp chương trình", "Application executable file not found",
                    "Không thể kiểm tra chữ ký số của phần mềm.");
            try
            {
                // SYSLIB0057 (.NET 9+): chưa có API thay thế để lấy chứng thư người ký Authenticode từ tệp exe => giữ nguyên.
#pragma warning disable SYSLIB0057
                using var chungThuGoc = X509Certificate.CreateFromSignedFile(exePath);
#pragma warning restore SYSLIB0057
                using var chungThu = new X509Certificate2(chungThuGoc);
                var trangThai = Module_KiemTraChuKy.KiemTra(exePath);
                string nguoiKy = VanBan(chungThu.GetNameInfo(X509NameType.SimpleName, false));
                var thongTin = new List<DongThongTin>
                {
                    new("Người ký", nguoiKy, VanBan(chungThu.Subject))
                };
                string? toChuc = LayToChuc(chungThu.SubjectName);
                if (toChuc != null && !string.Equals(toChuc, nguoiKy, StringComparison.OrdinalIgnoreCase))
                    thongTin.Add(new("Tổ chức", toChuc));
                thongTin.Add(new("Đơn vị cấp", VanBan(chungThu.GetNameInfo(X509NameType.SimpleName, true)), VanBan(chungThu.Issuer)));
                thongTin.Add(new("Hiệu lực từ", chungThu.NotBefore.ToString(Module_HeThong.DinhDang_NgayGio_Gach)));
                thongTin.Add(new("Hiệu lực đến", chungThu.NotAfter.ToString(Module_HeThong.DinhDang_NgayGio_Gach)));
                thongTin.Add(new("Dấu vân tay", VanBan(chungThu.Thumbprint), ChuDeu: true));
                var (muc, tieuDe, moTa, danhGia) = trangThai switch
                {
                    Module_KiemTraChuKy.TrangThai.HopLe => (MucXacThuc.HopLe, "Phần mềm đã được ký số",
                        "The software is digitally signed",
                        "Chữ ký hợp lệ, tệp (.exe) chưa bị thay đổi kể từ khi ký."),
                    Module_KiemTraChuKy.TrangThai.BiSua => (MucXacThuc.Loi, "Tệp đã bị thay đổi",
                        "The file was modified after signing",
                        "Nội dung tệp (.exe) không còn khớp chữ ký. Hãy cài lại từ bản phát hành gốc."),
                    Module_KiemTraChuKy.TrangThai.KhacNguoiPhatHanh => (MucXacThuc.CanhBao, "Chữ ký không phải của nhà phát triển",
                        "Signed by another publisher",
                        "Tệp được ký bằng chứng thư không thuộc chứng thư gốc của nhà phát triển."),
                    Module_KiemTraChuKy.TrangThai.HetHan => (MucXacThuc.CanhBao, "Chứng thư số đã hết hạn",
                        "The digital certificate has expired",
                        "Phần mềm đã ký số nhưng chứng thư đã hết hạn và chữ ký không có dấu thời gian."),
                    Module_KiemTraChuKy.TrangThai.ChuaTinCay => (MucXacThuc.CanhBao, "Chưa cài chứng thư trên máy này",
                        "The certificate is not trusted",
                        "Máy chưa tin chứng thư gốc nên chưa xác nhận được người ký."),
                    Module_KiemTraChuKy.TrangThai.ChuaKy => (MucXacThuc.CanhBao, "Phần mềm chưa được ký số",
                        "The software is not digitally signed",
                        "Không thể xác minh nguồn gốc và tính toàn vẹn."),
                    Module_KiemTraChuKy.TrangThai.DaThuHoi => (MucXacThuc.Loi, "Chứng thư ký đã bị thu hồi",
                        "The signing certificate was revoked",
                        "Nhà phát triển đã thu hồi chứng thư dùng để ký tệp này. Hãy cài lại từ bản phát hành mới."),
                    _ => (MucXacThuc.Loi, "Chữ ký không hợp lệ", "Invalid digital signature",
                        "Windows không xác minh được chữ ký số của tệp (.exe).")
                };
                return new KetQuaXacThuc(muc, tieuDe, moTa, thongTin, new[] { danhGia },
                    chungThu.NotBefore, chungThu.NotAfter);
            }
            catch (CryptographicException)
            {
                // Tệp tồn tại nhưng không có chữ ký số nhúng
                return KhongDocDuoc(MucXacThuc.CanhBao, "Phần mềm chưa được ký số", "The software is not digitally signed",
                    "Không thể xác minh nguồn gốc và tính toàn vẹn.");
            }
            catch (Exception ex)
            {
                return KhongDocDuoc(MucXacThuc.Loi, "Lỗi đọc chứng thư số", "Cannot read the digital certificate", ex.Message);
            }
        }
        private static KetQuaXacThuc KhongDocDuoc(MucXacThuc muc, string tieuDe, string moTa, string danhGia)
            => new(muc, tieuDe, moTa, Array.Empty<DongThongTin>(), new[] { danhGia });
        private static string? LayToChuc(X500DistinguishedName ten)
        {
            foreach (var phan in ten.EnumerateRelativeDistinguishedNames())
            {
                if (!phan.HasMultipleElements && phan.GetSingleElementType().Value == OID_TO_CHUC)
                    return phan.GetSingleElementValue();
            }
            return null;
        }
        private static string VanBan(string? v) => string.IsNullOrWhiteSpace(v) ? "N/A" : v.Trim();
        internal static string TaoBanSaoChep(KetQuaXacThuc kq)
        {
            var sb = new StringBuilder();
            sb.AppendLine("THÔNG TIN CHỨNG THƯ SỐ PHẦN MỀM");
            sb.AppendLine($"Trạng thái: {kq.TieuDe} ({kq.MoTa})");
            foreach (var d in kq.ThongTin) sb.AppendLine($"{d.Nhan}: {d.DayDu ?? d.GiaTri}");
            foreach (var d in kq.DanhGia) sb.AppendLine($"- {d}");
            return sb.ToString();
        }
        // ======================================================================
        //  GIAO DIỆN
        // ======================================================================
        private static readonly Color ChuDam = Color.FromArgb(17, 24, 39);
        private static readonly Color ChuMo = Color.FromArgb(107, 114, 128);
        private static readonly Color DuongKe = Color.FromArgb(229, 231, 235);
        private static readonly Color NenChanTrang = Color.FromArgb(249, 250, 251);
        private static (Color Dam, Color Nhat, Color Sang) BangMau(MucXacThuc muc) => muc switch
        {
            MucXacThuc.HopLe => (Color.FromArgb(21, 128, 61), Color.FromArgb(240, 253, 244), Color.FromArgb(34, 197, 94)),
            MucXacThuc.CanhBao => (Color.FromArgb(180, 83, 9), Color.FromArgb(255, 251, 235), Color.FromArgb(245, 158, 11)),
            _ => (Color.FromArgb(185, 28, 28), Color.FromArgb(254, 242, 242), Color.FromArgb(239, 68, 68))
        };
        private static GraphicsPath BoGoc(Rectangle r, int banKinh) => Module_HinhVe.BoGocBanKinhToiThieu2(r, banKinh);
        internal sealed class HopThoaiXacThuc : Form
        {
            private const int RONG = 520;
            private const int CAO_CHAN = 60;
            private readonly KetQuaXacThuc _ketQua;
            private readonly VungNoiDung _noiDung;
            private readonly Panel _khungCuon = new() { Dock = DockStyle.Fill, AutoScroll = true };
            private readonly Panel _chan = new() { Dock = DockStyle.Bottom, BackColor = NenChanTrang };
            private readonly NutPhang _nutDong = new() { Text = "Đóng", LaNutChinh = true, DialogResult = DialogResult.OK };
            private readonly NutPhang _nutSaoChep = new() { Text = "Sao chép thông tin" };
            private Font? _fontNut;
            public HopThoaiXacThuc(KetQuaXacThuc ketQua, string tieuDeCuaSo)
            {
                _ketQua = ketQua;
                Text = tieuDeCuaSo;
                AutoScaleMode = AutoScaleMode.None;   // tự nhân theo DeviceDpi
                FormBorderStyle = FormBorderStyle.FixedDialog;
                StartPosition = FormStartPosition.CenterParent;
                MaximizeBox = false;
                MinimizeBox = false;
                ShowIcon = false;
                ShowInTaskbar = false;
                BackColor = Color.White;
                _noiDung = new VungNoiDung(ketQua);
                _khungCuon.Controls.Add(_noiDung);
                _chan.Paint += (s, e) =>
                {
                    using var but = new Pen(DuongKe);
                    e.Graphics.DrawLine(but, 0, 0, _chan.Width, 0);
                };
                _nutSaoChep.Click += (s, e) => SaoChep();
                _chan.Controls.Add(_nutDong);
                _chan.Controls.Add(_nutSaoChep);
                Controls.Add(_khungCuon);
                Controls.Add(_chan);
                AcceptButton = _nutDong;
                CancelButton = _nutDong;
                ActiveControl = _nutDong;
            }
            protected override void OnLoad(EventArgs e)
            {
                SapXep();
                base.OnLoad(e);
                // Windows đã đặt vị trí theo cỡ mặc định lúc tạo cửa sổ => căn giữa lại theo cỡ thật
                if (StartPosition == FormStartPosition.CenterParent && Owner != null) CenterToParent();
                else CenterToScreen();
            }
            protected override void OnDpiChanged(DpiChangedEventArgs e)
            {
                base.OnDpiChanged(e);
                SapXep();
            }
            private int S(int px) => (int)Math.Round(px * DeviceDpi / 96f);
            private void SapXep()
            {
                SuspendLayout();
                var fontCu = _fontNut;
                _fontNut = new Font(Module_HeThong.TenFontHeThong, 9.5f * DeviceDpi / 72f, FontStyle.Bold, GraphicsUnit.Pixel);
                _nutDong.Font = _fontNut;
                _nutSaoChep.Font = _fontNut;
                fontCu?.Dispose();
                int rong = S(RONG);
                _khungCuon.AutoScrollPosition = Point.Empty;
                int caoNoiDung = _noiDung.DatKichThuoc(rong, DeviceDpi);
                int caoChan = S(CAO_CHAN);
                // Màn hình thấp: giới hạn chiều cao và cho cuộn phần nội dung
                int caoToiDa = Screen.FromControl(this).WorkingArea.Height - S(80) - caoChan;
                bool canCuon = caoNoiDung > caoToiDa;
                _chan.Height = caoChan;
                ClientSize = new Size(canCuon ? rong + SystemInformation.GetVerticalScrollBarWidthForDpi(DeviceDpi) : rong,
                    (canCuon ? caoToiDa : caoNoiDung) + caoChan);
                _nutDong.SetBounds(ClientSize.Width - S(24) - S(110), S(13), S(110), S(34));
                _nutSaoChep.SetBounds(S(24), S(13), S(170), S(34));
                ResumeLayout(true);
            }
            private void SaoChep()
            {
                try
                {
                    Clipboard.SetText(TaoBanSaoChep(_ketQua));
                    _nutSaoChep.Text = "Đã sao chép";
                }
                catch (System.Runtime.InteropServices.ExternalException)
                {
                    _nutSaoChep.Text = "Chưa chép được";   // bộ nhớ tạm đang bị ứng dụng khác giữ
                }
            }
            protected override void Dispose(bool disposing)
            {
                base.Dispose(disposing);
                if (disposing) _fontNut?.Dispose();
            }
        }
        /// <summary>Phần thân hộp thoại, tự vẽ: dải trạng thái, bảng thông tin chứng thư, khung đánh giá.</summary>
        private sealed class VungNoiDung : Control
        {
            private const TextFormatFlags CO_CHU = TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix | TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl;
            private readonly KetQuaXacThuc _kq;
            private readonly ToolTip _goiY = new() { InitialDelay = 300, AutoPopDelay = 15000 };
            private readonly List<(Rectangle Vung, string DayDu)> _vungGoiY = new();
            private Font? _fTieuDe, _fPhu, _fThuong, _fDam, _fDeu;
            private int _dpi = 96;
            private string? _goiYDangHien;
            public VungNoiDung(KetQuaXacThuc ketQua)
            {
                _kq = ketQua;
                SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
                SetStyle(ControlStyles.Selectable, false);
                BackColor = Color.White;
            }
            private int S(int px) => (int)Math.Round(px * _dpi / 96f);
            private Font TaoFont(float co, FontStyle kieu = FontStyle.Regular, string? ten = null)
                => new(ten ?? Module_HeThong.TenFontHeThong, co * _dpi / 72f, kieu, GraphicsUnit.Pixel);
            private void HuyFont()
            {
                _fTieuDe?.Dispose();
                _fPhu?.Dispose();
                _fThuong?.Dispose();
                _fDam?.Dispose();
                _fDeu?.Dispose();
            }
            /// <summary>Đặt bề rộng theo DPI, trả về chiều cao vừa đủ cho toàn bộ nội dung.</summary>
            public int DatKichThuoc(int rong, int dpi)
            {
                _dpi = dpi;
                HuyFont();
                _fTieuDe = TaoFont(14f, FontStyle.Bold);
                _fPhu = TaoFont(9f);
                _fThuong = TaoFont(9.75f);
                _fDam = TaoFont(9.75f, FontStyle.Bold);
                _fDeu = TaoFont(9.5f, FontStyle.Regular, "Consolas");
                int cao = BoTri(null, rong);
                Size = new Size(rong, cao);
                Invalidate();
                return cao;
            }
            protected override void OnPaint(PaintEventArgs e)
            {
                if (_fTieuDe == null) return;
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                BoTri(e.Graphics, Width);
            }
            // Một hàm cho cả đo (g = null) lẫn vẽ, để hai bước không bao giờ lệch nhau
            private int BoTri(Graphics? g, int rong)
            {
                var mau = BangMau(_kq.Muc);
                int le = S(24);
                _vungGoiY.Clear();
                // ----- Dải trạng thái -----
                int coKhien = S(48);
                int xChu = le + coKhien + S(16);
                int rongChu = rong - xChu - le;
                int caoTieuDe = Do(_kq.TieuDe, _fTieuDe!, rongChu);
                int caoMoTa = Do(_kq.MoTa, _fPhu!, rongChu);
                int caoKhoiChu = caoTieuDe + S(3) + caoMoTa;
                int caoDai = Math.Max(coKhien, caoKhoiChu) + S(36);
                if (g != null)
                {
                    using (var nen = new SolidBrush(mau.Nhat)) g.FillRectangle(nen, 0, 0, rong, caoDai);
                    VeKhien(g, new Rectangle(le, (caoDai - coKhien) / 2, coKhien, coKhien), mau.Sang, mau.Dam);
                    int yChu = (caoDai - caoKhoiChu) / 2;
                    Ve(g, _kq.TieuDe, _fTieuDe!, mau.Dam, new Rectangle(xChu, yChu, rongChu, caoTieuDe));
                    Ve(g, _kq.MoTa, _fPhu!, ChuMo, new Rectangle(xChu, yChu + caoTieuDe + S(3), rongChu, caoMoTa));
                }
                int y = caoDai;
                // ----- Thông tin chứng thư -----
                if (_kq.ThongTin.Count > 0)
                {
                    y += S(6);
                    int rongNhan = S(112);
                    int xGiaTri = le + rongNhan;
                    int rongGiaTri = rong - xGiaTri - le;
                    for (int i = 0; i < _kq.ThongTin.Count; i++)
                    {
                        var dong = _kq.ThongTin[i];
                        Font font = dong.ChuDeu ? _fDeu! : _fThuong!;
                        int caoChu = Do(dong.GiaTri, font, rongGiaTri);
                        int caoDong = caoChu + S(16);
                        if (g != null)
                        {
                            Ve(g, dong.Nhan, _fThuong!, ChuMo, new Rectangle(le, y + S(8), rongNhan, caoChu));
                            Ve(g, dong.GiaTri, font, ChuDam, new Rectangle(xGiaTri, y + S(8), rongGiaTri, caoChu));
                            if (i < _kq.ThongTin.Count - 1)
                            {
                                using var but = new Pen(DuongKe);
                                g.DrawLine(but, le, y + caoDong - 1, rong - le, y + caoDong - 1);
                            }
                        }
                        if (dong.DayDu != null)
                            _vungGoiY.Add((new Rectangle(xGiaTri, y, rongGiaTri, caoDong), dong.DayDu));
                        y += caoDong;
                    }
                    if (_kq.HieuLucTu is DateTime tu && _kq.HieuLucDen is DateTime den)
                        y = VeThoiHan(g, y + S(6), rong, le, tu, den, mau.Sang, mau.Dam);
                }
                // ----- Đánh giá an toàn -----
                y += S(14);
                int xMuc = le + S(40);
                int rongMuc = rong - xMuc - le - S(12);
                int caoKhung = S(10) * 2;
                foreach (var muc in _kq.DanhGia) caoKhung += Do(muc, _fThuong!, rongMuc) + S(8);
                var khung = new Rectangle(le, y, rong - le * 2, caoKhung);
                if (g != null)
                {
                    using var duong = BoGoc(khung, S(8));
                    using var nen = new SolidBrush(mau.Nhat);
                    g.FillPath(nen, duong);
                    int yMuc = y + S(14);
                    foreach (var muc in _kq.DanhGia)
                    {
                        int caoChu = Do(muc, _fThuong!, rongMuc);
                        VeDauMuc(g, new Rectangle(le + S(14), yMuc + S(1), S(16), S(16)), mau.Dam);
                        Ve(g, muc, _fThuong!, ChuDam, new Rectangle(xMuc, yMuc, rongMuc, caoChu));
                        yMuc += caoChu + S(8);
                    }
                }
                return y + caoKhung + S(18);
            }
            // Thanh thời gian hiệu lực: phần đã dùng + số ngày còn lại
            private int VeThoiHan(Graphics? g, int y, int rong, int le, DateTime tu, DateTime den, Color mauThanh, Color mauChu)
            {
                DateTime nay = DateTime.Now;
                bool hetHan = nay > den;
                int soNgay = Math.Abs((den.Date - nay.Date).Days);
                string chu = !hetHan ? $"Còn {soNgay:N0} ngày hiệu lực"
                    : soNgay == 0 ? "Hết hạn trong hôm nay" : $"Đã hết hạn {soNgay:N0} ngày";
                int caoChu = Do(chu, _fDam!, rong - le * 2);
                int caoThanh = S(6);
                if (g != null)
                {
                    double tong = (den - tu).TotalSeconds;
                    double tyLe = tong <= 0 ? 1 : Math.Clamp((nay - tu).TotalSeconds / tong, 0, 1);
                    var thanh = new Rectangle(le, y, rong - le * 2, caoThanh);
                    using (var duong = BoGoc(thanh, caoThanh / 2))
                    using (var nen = new SolidBrush(DuongKe))
                        g.FillPath(nen, duong);
                    var daDung = new Rectangle(thanh.X, thanh.Y, Math.Max(caoThanh, (int)(thanh.Width * tyLe)), caoThanh);
                    using (var duong = BoGoc(daDung, caoThanh / 2))
                    using (var to = new SolidBrush(mauThanh))
                        g.FillPath(to, duong);
                    Ve(g, chu, _fDam!, mauChu, new Rectangle(le, y + caoThanh + S(6), rong - le * 2, caoChu));
                }
                return y + caoThanh + S(6) + caoChu;
            }
            private void VeKhien(Graphics g, Rectangle r, Color sang, Color dam)
            {
                if (_kq.Muc == MucXacThuc.HopLe)
                {
                    using var anh = Module_BieuTuongMenu.VeChungThu(r.Width);
                    g.DrawImage(anh, r);
                    return;
                }
                var trangThai = g.Save();
                g.TranslateTransform(r.X, r.Y);
                g.ScaleTransform(r.Width / 24f, r.Height / 24f);
                using (var khien = new GraphicsPath())
                {
                    khien.AddBezier(12f, 1.6f, 15f, 3.4f, 18.2f, 4.2f, 21f, 4.3f);
                    khien.AddLine(21f, 4.3f, 21f, 11f);
                    khien.AddBezier(21f, 11f, 21f, 16.6f, 17.2f, 20.4f, 12f, 22.6f);
                    khien.AddBezier(12f, 22.6f, 6.8f, 20.4f, 3f, 16.6f, 3f, 11f);
                    khien.AddLine(3f, 11f, 3f, 4.3f);
                    khien.AddBezier(3f, 4.3f, 5.8f, 4.2f, 9f, 3.4f, 12f, 1.6f);
                    khien.CloseFigure();
                    using var to = new LinearGradientBrush(new RectangleF(3f, 1.6f, 18f, 21f), sang, dam, 60f);
                    g.FillPath(to, khien);
                }
                // Dấu chấm than trắng
                using (var but = new Pen(Color.White, 2.4f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                    g.DrawLine(but, 12f, 7.4f, 12f, 13.2f);
                g.FillEllipse(Brushes.White, 10.6f, 15.4f, 2.8f, 2.8f);
                g.Restore(trangThai);
            }
            private void VeDauMuc(Graphics g, Rectangle r, Color mau)
            {
                using (var nen = new SolidBrush(mau)) g.FillEllipse(nen, r);
                float k = r.Width / 16f;
                using var but = new Pen(Color.White, 1.8f * k) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
                if (_kq.Muc == MucXacThuc.HopLe)
                {
                    g.DrawLines(but, new PointF[]
                    {
                        new(r.X + 4.4f * k, r.Y + 8.3f * k), new(r.X + 7f * k, r.Y + 10.8f * k), new(r.X + 11.7f * k, r.Y + 5.6f * k)
                    });
                    return;
                }
                g.DrawLine(but, r.X + 8f * k, r.Y + 4.2f * k, r.X + 8f * k, r.Y + 8.6f * k);
                g.FillEllipse(Brushes.White, r.X + 7f * k, r.Y + 10.6f * k, 2f * k, 2f * k);
            }
            private static int Do(string chu, Font font, int rong)
                => TextRenderer.MeasureText(chu, font, new Size(rong, int.MaxValue), CO_CHU).Height;
            private static void Ve(Graphics g, string chu, Font font, Color mau, Rectangle vung)
                => TextRenderer.DrawText(g, chu, font, vung, mau, CO_CHU);
            protected override void OnMouseMove(MouseEventArgs e)
            {
                base.OnMouseMove(e);
                string? moi = null;
                foreach (var v in _vungGoiY)
                {
                    if (v.Vung.Contains(e.Location)) { moi = v.DayDu; break; }
                }
                if (moi == _goiYDangHien) return;
                _goiYDangHien = moi;
                _goiY.SetToolTip(this, moi);
            }
            protected override void Dispose(bool disposing)
            {
                if (disposing)
                {
                    _goiY.Dispose();
                    HuyFont();
                }
                base.Dispose(disposing);
            }
        }
        /// <summary>Nút bo góc phẳng; kế thừa Button nên giữ nguyên Enter/Esc/Tab.</summary>
        private sealed class NutPhang : Button
        {
            private bool _re, _nhan;
            [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
            public bool LaNutChinh { get; set; }
            public NutPhang()
            {
                SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
                Cursor = Cursors.Hand;
            }
            protected override void OnMouseEnter(EventArgs e) { _re = true; Invalidate(); base.OnMouseEnter(e); }
            protected override void OnMouseLeave(EventArgs e) { _re = false; _nhan = false; Invalidate(); base.OnMouseLeave(e); }
            protected override void OnMouseDown(MouseEventArgs e) { _nhan = true; Invalidate(); base.OnMouseDown(e); }
            protected override void OnMouseUp(MouseEventArgs e) { _nhan = false; Invalidate(); base.OnMouseUp(e); }
            protected override void OnPaint(PaintEventArgs e)
            {
                var g = e.Graphics;
                g.Clear(Parent?.BackColor ?? Color.White);
                g.SmoothingMode = SmoothingMode.AntiAlias;
                Color nen = LaNutChinh
                    ? (_nhan ? Color.FromArgb(30, 64, 175) : _re ? Color.FromArgb(29, 78, 216) : Color.FromArgb(37, 99, 235))
                    : (_nhan ? DuongKe : _re ? Color.FromArgb(243, 244, 246) : Color.White);
                var r = new Rectangle(0, 0, Width - 1, Height - 1);
                int banKinh = Math.Max(4, Height / 5);
                using (var duong = BoGoc(r, banKinh))
                {
                    using (var to = new SolidBrush(nen)) g.FillPath(to, duong);
                    if (!LaNutChinh)
                    {
                        using var vien = new Pen(Color.FromArgb(209, 213, 219));
                        g.DrawPath(vien, duong);
                    }
                }
                TextRenderer.DrawText(g, Text, Font, r, LaNutChinh ? Color.White : ChuDam,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
                if (Focused && ShowFocusCues)
                {
                    using var duongChon = BoGoc(Rectangle.Inflate(r, -3, -3), Math.Max(2, banKinh - 3));
                    using var but = new Pen(LaNutChinh ? Color.White : ChuMo) { DashStyle = DashStyle.Dot };
                    g.DrawPath(but, duongChon);
                }
            }
        }
    }
}
