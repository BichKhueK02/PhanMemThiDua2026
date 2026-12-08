#nullable enable
using System.ComponentModel;
using System.Diagnostics;
namespace PhanMemThiDua2026
{
    /// <summary>
    /// Cửa sổ hiện lúc khởi động khi máy này CHƯA CÓ KHÓA BẢO MẬT hợp lệ (xem Module_TepKhoa).
    /// Người dùng chỉ cần: tạo yêu cầu (gửi người cấp khóa) → chọn tệp khóa được cấp. Khóa đúng thì phần mềm TỰ chép
    /// vào Database và Database Backup, xóa tệp ở chỗ cũ, đóng cửa sổ này và mở màn hình đăng nhập.
    /// Giao diện dùng chung Module_GiaoDienCapKhoa với công cụ cấp khóa (ServiceKey). Không đụng CSDL (chưa có khóa để đọc).
    /// </summary>
    [DesignerCategory("Code")]
    internal sealed class Form_CapKhoa : Form
    {
        private const int RONG = 520;
        private const int LE = 24;
        private const int RONG_THE = RONG - 2 * LE;

        private readonly string _lienHe;
        private readonly TheBuoc _buocTao;
        private readonly TheBuoc _buocChon;
        private readonly Label _nhanKetQua;
        private string? _tepDeNghiDaLuu;

        public Form_CapKhoa(string lienHe)
        {
            _lienHe = lienHe;
            SuspendLayout();
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Text = "Cấp khóa bảo mật - PhanMemThiDua2026";
            Font = new Font("Segoe UI", 9.75F);
            BackColor = Module_GiaoDienCapKhoa.Nen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(RONG, 510);
            try { if (Environment.ProcessPath is string exe) Icon = Icon.ExtractAssociatedIcon(exe); }
            catch (Exception ex) { Debug.WriteLine("[Form_CapKhoa] " + ex.Message); }

            var dau = new DauTrang("Cấp khóa bảo mật", "Máy tính này cần được cấp khóa để sử dụng phần mềm",
                Module_GiaoDienCapKhoa.BieuTuongExe(128)) { Bounds = new Rectangle(0, 0, RONG, 96) };
            var lyDo = new Label
            {
                Bounds = new Rectangle(LE, 106, RONG_THE, 38),
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Module_GiaoDienCapKhoa.Cam,
                Font = new Font("Segoe UI", 9F),
                AutoEllipsis = true,
                UseMnemonic = false,
                Text = Module_TepKhoa.LoiGanNhat ?? "Máy này chưa có khóa bảo mật."
            };
            var theMay = new TheThongTin { Bounds = new Rectangle(LE, 148, RONG_THE, 66) };
            theMay.Hien(new[] { ("Tên máy", Environment.MachineName), ("Mã máy", LayMaMay()) });

            _buocTao = new TheBuoc(1, "Tạo yêu cầu cấp khóa",
                CoServiceKey()
                    ? "Phần mềm tự mở " + Module_DinhDangKhoa.TEN_EXE_CAP_KEY + ": nhập mật khẩu để được cấp khóa."
                    : "Lưu tệp " + Module_DinhDangKhoa.TEN_TEP_DE_NGHI + " rồi gửi cho người cấp khóa.",
                "Tạo yêu cầu", false, RONG_THE) { Location = new Point(LE, 226), TabIndex = 0 };
            _buocChon = new TheBuoc(2, "Chọn tệp khóa được cấp",
                "Chọn tệp " + Module_DinhDangKhoa.TEN_TEP_KHOA + ", phần mềm tự làm phần còn lại.",
                "Chọn tệp khóa", true, RONG_THE) { Location = new Point(LE, 314), TabIndex = 1 };

            _nhanKetQua = new Label
            {
                Bounds = new Rectangle(LE, 400, RONG_THE, 46),
                TextAlign = ContentAlignment.MiddleCenter,
                AutoEllipsis = true,
                UseMnemonic = false
            };
            var nutHuongDan = new NutBoGoc("Hướng dẫn", false) { Bounds = new Rectangle(LE, 454, 136, 38), TabIndex = 2 };
            var nhanLienHe = new Label
            {
                Bounds = new Rectangle(LE + 148, 454, RONG_THE - 148, 38),
                TextAlign = ContentAlignment.MiddleRight,
                ForeColor = Module_GiaoDienCapKhoa.ChuPhu,
                Font = new Font("Segoe UI", 8.5F),
                UseMnemonic = false,
                Text = "Hỗ trợ cấp khóa\n" + _lienHe
            };
            Controls.AddRange(new Control[] { dau, lyDo, theMay, _buocTao, _buocChon, _nhanKetQua, nutHuongDan, nhanLienHe });
            ResumeLayout(false);
            PerformLayout();

            _buocTao.Nut.Click += (_, _) => TaoYeuCau();
            _buocChon.Nut.Click += (_, _) => ChonTepKhoa();
            nutHuongDan.Click += (_, _) => HienHuongDan();
        }

        private static string LayMaMay()
        {
            try { return Module_MaMay.MaHienThi(Module_MaMay.LayVanTay()); }
            catch (Exception ex) { Debug.WriteLine("[Form_CapKhoa] " + ex.Message); return "(không đọc được)"; }
        }

        // ===================== BƯỚC 1 =====================
        private static string DuongDanServiceKey => Path.Combine(AppContext.BaseDirectory, Module_DinhDangKhoa.TEN_EXE_CAP_KEY);
        private static bool CoServiceKey() => File.Exists(DuongDanServiceKey);

        private async void TaoYeuCau()
        {
            // Có ServiceKey.exe đi kèm: yêu cầu ghi thẳng vào Database\KhoaBaoMat rồi mở ServiceKey cấp khóa tại chỗ
            if (CoServiceKey()) { await TaoYeuCauVaCapTuDong(); return; }
            using var hop = new SaveFileDialog
            {
                Title = "Lưu tệp yêu cầu cấp khóa",
                FileName = Module_DinhDangKhoa.TEN_TEP_DE_NGHI,
                Filter = "Yêu cầu cấp khóa (*" + Module_DinhDangKhoa.DUOI_TEP_DE_NGHI + ")|*" + Module_DinhDangKhoa.DUOI_TEP_DE_NGHI,
                DefaultExt = Module_DinhDangKhoa.DUOI_TEP_DE_NGHI,
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),
                OverwritePrompt = true
            };
            if (hop.ShowDialog(this) != DialogResult.OK) return;
            try
            {
                GhiTepDeNghi(hop.FileName);
                _tepDeNghiDaLuu = Path.GetFullPath(hop.FileName);
                _buocTao.HoanThanh = true;
                BaoKetQua("Đã lưu " + Path.GetFileName(hop.FileName) + ". Gửi tệp này cho người cấp khóa,\n" +
                          "nhận được khóa thì làm tiếp bước 2.", Module_GiaoDienCapKhoa.XanhDam);
            }
            catch (Exception ex)
            {
                BaoKetQua("Không tạo được tệp yêu cầu: " + ex.Message, Module_GiaoDienCapKhoa.Do);
            }
        }

        /// <summary>
        /// Tạo yêu cầu trong Database\KhoaBaoMat, mở ServiceKey.exe (cán bộ nhập mật khẩu), chờ nó đóng rồi nạp khóa vừa cấp.
        /// Nhập sai/đóng ServiceKey thì ở lại cửa sổ này như bình thường; đúng thì đóng cửa sổ để vào đăng nhập.
        /// </summary>
        private async Task TaoYeuCauVaCapTuDong()
        {
            string tepDeNghi = Path.Combine(Path.GetDirectoryName(Module_TepKhoa.DuongDanChinh)!, Module_DinhDangKhoa.TEN_TEP_DE_NGHI);
            _buocTao.Nut.Enabled = false;
            _buocChon.Nut.Enabled = false;
            try
            {
                GhiTepDeNghi(tepDeNghi);
                _tepDeNghiDaLuu = tepDeNghi;
                _buocTao.HoanThanh = true;
                BaoKetQua("Đang chờ cấp khóa: nhập mật khẩu trong cửa sổ " + Module_DinhDangKhoa.TEN_EXE_CAP_KEY + "...",
                    Module_GiaoDienCapKhoa.XanhDam);
                var psi = new ProcessStartInfo
                {
                    FileName = DuongDanServiceKey,
                    WorkingDirectory = AppContext.BaseDirectory,
                    UseShellExecute = false
                };
                psi.ArgumentList.Add(Module_DinhDangKhoa.THAM_SO_TU_DONG);
                psi.ArgumentList.Add(AppContext.BaseDirectory.TrimEnd(Path.DirectorySeparatorChar));
                // Kiểm tra ở luồng nền (băm cả tệp exe), giữ tệp tới khi tiến trình đã mở
                string loiChuKy = "";
                using FileStream giuTep = await Task.Run(() => Module_KiemTraChuKy.KhoaVaKiemTraTepDiKem(DuongDanServiceKey, out loiChuKy))
                    ?? throw new InvalidOperationException(loiChuKy);
                using (var p = Process.Start(psi) ?? throw new InvalidOperationException("Không mở được " + Module_DinhDangKhoa.TEN_EXE_CAP_KEY + "."))
                    await p.WaitForExitAsync();
                if (IsDisposed) return;
                // ServiceKey đã ghi khóa vào Database\KhoaBaoMat: đối chiếu máy + khóa gốc như mọi lần nạp
                if (Module_TepKhoa.Nap() != null)
                {
                    _buocChon.HoanThanh = true;
                    DonTepDeNghi(null);
                    DialogResult = DialogResult.OK;
                    Close();
                    return;
                }
                _buocTao.HoanThanh = false;
                BaoKetQua("Chưa cấp được khóa (chưa nhập đúng mật khẩu hoặc đã đóng " + Module_DinhDangKhoa.TEN_EXE_CAP_KEY +
                          "). Bấm \"Tạo yêu cầu\" để thử lại.", Module_GiaoDienCapKhoa.Do);
            }
            catch (Exception ex)
            {
                BaoKetQua("Không cấp được khóa tự động: " + ex.Message, Module_GiaoDienCapKhoa.Do);
            }
            finally
            {
                if (!IsDisposed) { _buocTao.Nut.Enabled = true; _buocChon.Nut.Enabled = true; }
            }
        }

        internal static void GhiTepDeNghi(string duongDan)
        {
            var deNghi = new DeNghiCapKey(Environment.MachineName, Environment.UserName,
                Convert.ToBase64String(Module_MaMay.LayVanTay()),
                DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture),
                Module_PhienBan.SoftwareVersion);
            Module_DinhDangKhoa.GhiNguyenTu(duongDan, Module_DinhDangKhoa.TaoDeNghi(deNghi));
        }

        // ===================== BƯỚC 2 =====================
        private void ChonTepKhoa()
        {
            using var hop = new OpenFileDialog
            {
                Title = "Chọn tệp khóa được cấp",
                Filter = "Khóa bảo mật (*.pmtdkey)|*.pmtdkey",
                // Công cụ cấp khóa lưu khóa ngay cạnh tệp yêu cầu => mở sẵn thư mục đó
                InitialDirectory = Path.GetDirectoryName(_tepDeNghiDaLuu) ?? ""
            };
            if (hop.ShowDialog(this) != DialogResult.OK) return;
            CaiTepKhoa(hop.FileName);
        }

        /// <summary>Kiểm tra và cài tệp khóa. Đúng: đóng cửa sổ để phần mềm mở tiếp màn hình đăng nhập.</summary>
        internal void CaiTepKhoa(string tep)
        {
            Cursor = Cursors.WaitCursor;
            bool ok;
            string thongBao;
            try { ok = Module_TepKhoa.CaiKey(tep, out thongBao); }
            finally { Cursor = Cursors.Default; }
            if (!ok)
            {
                BaoKetQua(thongBao, Module_GiaoDienCapKhoa.Do);
                return;
            }
            _buocChon.HoanThanh = true;
            DonTepDeNghi(Path.GetDirectoryName(Path.GetFullPath(tep)));
            DialogResult = DialogResult.OK;
            Close();
        }

        /// <summary>
        /// Đã có khóa thì tệp yêu cầu thành tệp thừa: xóa ở thư mục chứa khóa, ở nơi vừa lưu và trên Desktop.
        /// CHỈ xóa tệp đọc được là yêu cầu của CHÍNH MÁY NÀY (không đụng yêu cầu đang chờ của máy khác).
        /// </summary>
        private void DonTepDeNghi(string? thuMucKhoa)
        {
            var ds = new List<string?>
            {
                _tepDeNghiDaLuu,
                thuMucKhoa == null ? null : Path.Combine(thuMucKhoa, Module_DinhDangKhoa.TEN_TEP_DE_NGHI),
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),
                    Module_DinhDangKhoa.TEN_TEP_DE_NGHI)
            };
            foreach (string? tepDeNghi in ds)
            {
                try
                {
                    if (tepDeNghi == null || !File.Exists(tepDeNghi)) continue;
                    var dn = Module_DinhDangKhoa.DocDeNghi(Module_DinhDangKhoa.DocTepVanBan(tepDeNghi));
                    if (dn.VanTay != Convert.ToBase64String(Module_MaMay.LayVanTay())) continue;
                    Module_DinhDangKhoa.BoChiDoc(tepDeNghi);
                    File.Delete(tepDeNghi);
                }
                // Dọn rác không được phép cản việc mở phần mềm (khóa đã cài xong)
                catch (Exception ex) { Debug.WriteLine("[Form_CapKhoa] Không dọn được " + tepDeNghi + ": " + ex.Message); }
            }
        }

        // ===================== HƯỚNG DẪN =====================
        private void HienHuongDan() => MessageBox.Show(this,
            "Mỗi máy tính được cấp một khóa riêng. Chép phần mềm sang máy khác thì phải xin cấp khóa mới; " +
            "dữ liệu cũ vẫn đọc được bình thường.\n\n" +
            "1. Bấm \"Tạo yêu cầu\", lưu tệp " + Module_DinhDangKhoa.TEN_TEP_DE_NGHI + " (vd. ra USB).\n\n" +
            "2. Người cấp khóa mở " + Module_DinhDangKhoa.TEN_EXE_CAP_KEY + ", bấm \"Nạp yêu cầu\" rồi \"Tạo khóa\". " +
            "Tệp " + Module_DinhDangKhoa.TEN_TEP_KHOA + " được tạo ngay trong thư mục chứa tệp yêu cầu.\n\n" +
            "3. Tại đây bấm \"Chọn tệp khóa\" và chọn tệp đó. Khóa đúng thì phần mềm tự cài, xóa tệp ở chỗ cũ " +
            "và mở màn hình đăng nhập.\n\n" +
            "Đổi tên máy tính, format hoặc thay ổ đĩa cài Windows thì phải xin cấp khóa lại.\n\n" +
            "Hỗ trợ: " + _lienHe,
            "Hướng dẫn cấp khóa bảo mật", MessageBoxButtons.OK, MessageBoxIcon.Information);

        private void BaoKetQua(string chu, Color mau)
        {
            _nhanKetQua.ForeColor = mau;
            _nhanKetQua.Text = chu;
        }
    }
}
