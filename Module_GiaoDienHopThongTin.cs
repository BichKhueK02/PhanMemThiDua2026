// TÓM TẮT MODULE Module_GiaoDienHopThongTin (tự sinh bằng công cụ quét Roslyn E:\25. TomTatModule, không sửa tay, chạy lại công cụ để cập nhật)
// Khai báo: Module_GiaoDienHopThongTin (static class)
// Được dùng ở 4 tệp: 4 form.
//    Các form gọi: Form1_1_HeThong_DangNhap, Form1_9_HeThong_NhatKy, Form6_1_CaiDat_TrangChinh, Form7_1_CongCu_SucKhoeCSDL
//
// 1. Hàm HienChiTiet được gọi ở 2 tệp:
//    - Form1_9_HeThong_NhatKy, trong hàm: HienChiTietNhatKy
//    - Form7_1_CongCu_SucKhoeCSDL, trong hàm: kryptonButton1_KiemTraTaiNguyenLoi_Click
//
// 2. Hàm HienKyThuat được gọi ở 1 tệp:
//    - Form7_1_CongCu_SucKhoeCSDL, trong hàm: KryptonDataGridView1_CellDoubleClick, ThuGonCacCSDLAsync
//
// 3. Hàm HienPhienBan được gọi ở 2 tệp:
//    - Form1_1_HeThong_DangNhap, trong hàm: label1_PhienBanPhanMem_Click
//    - Form6_1_CaiDat_TrangChinh, trong hàm: thongTin_ToolStripMenuItem_Click
//
// 4. Hàm HienTrangThaiCsdl được gọi ở 1 tệp:
//    - Form7_1_CongCu_SucKhoeCSDL, trong hàm: kiemTraKetNoi_ToolStripMenuItem_Click
// HẾT TÓM TẮT MODULE Module_GiaoDienHopThongTin
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Color = System.Drawing.Color;
using Font = System.Drawing.Font;
using static PhanMemThiDua2026.Module_GiaoDienXanhLa;
namespace PhanMemThiDua2026
{
    // =====================================================================================
    //  HỘP THÔNG TIN "thông số - giá trị" tông xanh lá (mẫu chung: Module_GiaoDienXanhLa.cs)
    //  - Hộp "Phiên bản" (menu ở Form6_1_CaiDat_TrangChinh): chuỗi của Module_DanduongGPS.LayThongTinPhienBanVaToken.
    //  - Hộp "Trạng thái Cơ sở dữ liệu" (Form7_1_CongCu_SucKhoeCSDL): chuỗi của Form7_1_CongCu_SucKhoeCSDL.LayTrangThaiKetNoi hoặc thông báo lỗi.
    //  - HienKyThuat: thông số chuyên môn CSDL, kết quả thu gọn CSDL (Form7_1_CongCu_SucKhoeCSDL).
    //  - HienChiTiet: danh sách cặp có sẵn (chi tiết nhật ký, báo cáo tài nguyên).
    //  Mỗi dòng chuỗi là: "Thông số: giá trị"  |  "Tên mục:" (không có giá trị)  |  dòng chữ thường (ý trong mục).
    // =====================================================================================
    internal static class Module_GiaoDienHopThongTin
    {
        private const int RongForm = 720, RongFormLon = 900;
        private const int CaoChan = 66;
        private const string TIEU_DE_THUA = "THÔNG TIN PHẦN MỀM";
        private const string TU_KHOA_TOKEN = "Token hệ thống:";

        private enum LoaiMau { Thuong, Tot, Xau, Ma }

        public static void HienPhienBan(Form chu, string tieuDe, string duLieu) =>
            Hien(chu, "Thông tin phần mềm", tieuDe,
                $"{Module_PhienBan.TenPhanMem}  •  Phiên bản {Module_PhienBan.SoftwareVersion}", "Chi tiết",
                TachDong(duLieu), MauPhienBan, "Sao chép Token", (f, _) => SaoChepToken(f, duLieu));

        public static void HienTrangThaiCsdl(Form chu, string tieuDeThe, string duLieu) =>
            Hien(chu, "Trạng thái Cơ sở dữ liệu", "Trạng thái cơ sở dữ liệu", Module_PhienBan.TenPhanMem, tieuDeThe,
                TachDong(duLieu), MauTrangThai);

        /// <summary>Chuỗi gồm các dòng: "=== TÊN MỤC ===" | "- thông số: giá trị" | dòng chữ thường.</summary>
        public static void HienKyThuat(Form chu, string tenCuaSo, string tieuDe, string dongPhu, string tieuDeThe, string duLieu)
        {
            var cacDong = new List<(string Ten, string? GiaTri)>();
            foreach (string dongGoc in duLieu.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries))
            {
                string dong = dongGoc.Trim();
                if (dong.Length == 0) continue;
                if (dong.StartsWith("===", StringComparison.Ordinal))
                {
                    cacDong.Add((dong.Trim('=', ' '), ""));
                    continue;
                }
                dong = dong.TrimStart('-', '↳', ' ');
                int viTri = dong.IndexOf(':');
                cacDong.Add(viTri > 0 ? (dong[..viTri].Trim(), dong[(viTri + 1)..].Trim()) : (dong, null));
            }
            Hien(chu, tenCuaSo, tieuDe, dongPhu, tieuDeThe, cacDong, MauKyThuat, "Sao chép", (_, nut) => SaoChep(nut, cacDong), RongFormLon);
        }

        public static void HienChiTiet(Form chu, string tenCuaSo, string tieuDe, string dongPhu, string tieuDeThe,
            List<(string Ten, string? GiaTri)> cacDong, bool toMau = true) =>
            Hien(chu, tenCuaSo, tieuDe, dongPhu, tieuDeThe, cacDong, toMau ? MauTrangThai : (_, _) => LoaiMau.Thuong,
                "Sao chép", (_, nut) => SaoChep(nut, cacDong));

        private static void Hien(Form chu, string tenCuaSo, string tieuDe, string dongPhu, string tieuDeThe,
            List<(string Ten, string? GiaTri)> cacDong, Func<string, string, LoaiMau> chonMau,
            string? chuNutPhu = null, Action<Form, NutBoGoc>? khiBamNutPhu = null, int rongForm = RongForm)
        {
            // Cửa sổ không viền, bo góc, kéo bằng dải đầu trang: cùng kiểu với Module_HopThoaiXanhLa
            using var f = new Form
            {
                Text = tenCuaSo,
                AutoScaleMode = AutoScaleMode.None,
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.None,
                MaximizeBox = false,
                MinimizeBox = false,
                ShowInTaskbar = false
            };
            f.Load += (_, _) => { if (!BoGocCuaSo.BoBangDwm(f)) BoGocCuaSo.DatRegion(f, Px(f, 12)); };
            rongForm = Math.Min(rongForm, (int)(Screen.FromControl(chu).WorkingArea.Width * 0.92 * 96 / f.DeviceDpi));

            // Bảng cao theo nội dung (thông báo dài tự xuống dòng); quá cao so với màn hình thì cuộn
            int rongBang = Px(f, rongForm - 2 * 20 - 2 * TheXanh.LeNgang);
            var bang = new BangThongTin(cacDong, chonMau, rongForm > RongForm ? 320 : 220);
            int caoBang = bang.TinhCao(rongBang);
            int caoToiDa = Screen.FromControl(chu).WorkingArea.Height
                           - Px(f, CaoDauTrang + 12 + TheXanh.CaoTieuDe + TheXanh.LeDuoi + CaoChan + 60);
            var vungCuon = new Panel { BackColor = Color.White, AutoScroll = caoBang > caoToiDa };
            bang.Size = new Size(vungCuon.AutoScroll ? rongBang - SystemInformation.VerticalScrollBarWidth : rongBang, caoBang);
            if (vungCuon.AutoScroll) bang.Height = bang.TinhCao(bang.Width);
            vungCuon.Controls.Add(bang);
            int caoVung = Math.Min(caoBang, Math.Max(Px(f, 120), caoToiDa));

            var the = new TheXanh(tieuDeThe);
            int caoThe = Px(f, TheXanh.CaoTieuDe + TheXanh.LeDuoi) + caoVung;
            the.ThemTuDo(vungCuon, t => new Rectangle(t.Px(TheXanh.LeNgang), t.Px(TheXanh.CaoTieuDe), rongBang, caoVung));

            var nutDong = new NutBoGoc("Đóng", true) { DialogResult = DialogResult.OK };
            var cacNut = new List<NutBoGoc>();
            if (chuNutPhu != null)
            {
                var nutPhu = new NutBoGoc(chuNutPhu, false);
                nutPhu.Click += (_, _) => khiBamNutPhu?.Invoke(f, nutPhu);
                cacNut.Add(nutPhu);
            }
            cacNut.Add(nutDong);

            var dauTrang = TaoDauTrang(chu, tieuDe, dongPhu);
            dauTrang.MouseDown += (_, e) => { if (e.Button == MouseButtons.Left) BoGocCuaSo.Keo(f); };
            var khung = new KhungXanh(k =>
            {
                int le = Px(k, 20);
                dauTrang.SetBounds(0, 0, k.Width, Px(k, CaoDauTrang));
                the.SetBounds(le, Px(k, CaoDauTrang + 12), k.Width - 2 * le, caoThe);
                int rong = Px(k, 160), cao = Px(k, 40), khe = Px(k, 12);
                int x = (k.Width - cacNut.Count * rong - (cacNut.Count - 1) * khe) / 2;
                int y = k.Height - Px(k, CaoChan) + (Px(k, CaoChan) - cao) / 2;
                foreach (var nut in cacNut)
                {
                    nut.SetBounds(x, y, rong, cao);
                    x += rong + khe;
                }
            });
            khung.Controls.Add(dauTrang);
            khung.Controls.Add(the);
            khung.Controls.AddRange(cacNut.AsEnumerable().Reverse().ToArray<Control>());

            f.BackColor = Nen;
            f.ClientSize = new Size(Px(f, rongForm), Px(f, CaoDauTrang + 12 + CaoChan) + caoThe);
            f.Controls.Add(khung);
            f.AcceptButton = nutDong;
            f.CancelButton = nutDong;
            f.Shown += (_, _) => nutDong.Focus();
            f.ShowDialog(chu);
        }

        private static List<(string Ten, string? GiaTri)> TachDong(string duLieu)
        {
            var ketQua = new List<(string, string?)>();
            foreach (string dongGoc in duLieu.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries))
            {
                string dong = dongGoc.Trim();
                if (dong.Length == 0 || dong == TIEU_DE_THUA) continue;
                int viTri = dong.IndexOf(':');
                ketQua.Add(viTri > 0
                    ? (dong[..viTri].Trim(), dong[(viTri + 1)..].Trim())
                    : (dong.TrimStart('-').Trim(), null));
            }
            return ketQua;
        }

        private static LoaiMau MauPhienBan(string ten, string giaTri)
        {
            string thuong = giaTri.ToLower();
            if (thuong.Contains("chưa") || thuong.Contains("lỗi") || thuong.Contains("hết hạn") || thuong.Contains("không tìm thấy"))
                return LoaiMau.Xau;
            return ten.Contains("Token", StringComparison.OrdinalIgnoreCase) ? LoaiMau.Ma : LoaiMau.Thuong;
        }

        private static LoaiMau MauTrangThai(string ten, string giaTri)
        {
            if (ten.StartsWith("Lỗi", StringComparison.OrdinalIgnoreCase)) return LoaiMau.Xau;
            string thuong = giaTri.ToLower();
            if (thuong == "ok" || thuong == "có" || thuong.Contains("bình thường")) return LoaiMau.Tot;
            return thuong.Contains("không") || thuong.Contains("lỗi") || thuong.Contains("bị khóa") || thuong.Contains("rỗng")
                ? LoaiMau.Xau
                : LoaiMau.Thuong;
        }

        private static LoaiMau MauKyThuat(string ten, string giaTri)
        {
            if (ten.StartsWith("Lỗi", StringComparison.OrdinalIgnoreCase) || ten.StartsWith("Mã lỗi", StringComparison.OrdinalIgnoreCase))
                return LoaiMau.Xau;
            string thuong = giaTri.ToLower();
            if (thuong.Contains("tối ưu") || thuong.Contains("bật (an toàn") || thuong.Contains("full - đảm bảo")) return LoaiMau.Tot;
            return thuong.Contains("khuyến nghị") || thuong.Contains("nguy cơ") || thuong.Contains("thủ công") ? LoaiMau.Xau : LoaiMau.Thuong;
        }

        private static void SaoChep(NutBoGoc nut, List<(string Ten, string? GiaTri)> cacDong)
        {
            try
            {
                Clipboard.SetText(string.Join(Environment.NewLine,
                    cacDong.Select(d => string.IsNullOrEmpty(d.GiaTri) ? d.Ten : d.Ten + ": " + d.GiaTri)));
                nut.Text = "Đã sao chép";
            }
            catch (ExternalException)   // chương trình khác đang giữ bộ nhớ tạm
            {
                nut.Text = "Chưa chép được";
            }
        }

        private static void SaoChepToken(Form f, string duLieu)
        {
            int viTri = duLieu.LastIndexOf(TU_KHOA_TOKEN, StringComparison.Ordinal);
            string noiDung = viTri >= 0 ? duLieu[(viTri + TU_KHOA_TOKEN.Length)..].Trim() : duLieu;
            if (string.IsNullOrWhiteSpace(noiDung)) return;
            try
            {
                Clipboard.SetText(noiDung);
                MessageBox.Show(f, "Đã sao chép Token nội bộ vào bộ nhớ tạm!", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (ExternalException ex)   // chương trình khác đang giữ bộ nhớ tạm
            {
                Debug.WriteLine("[Phiên bản] Không sao chép được: " + ex.Message);
            }
        }

        /// <summary>Danh sách "thông số - giá trị" tự vẽ, kẻ mảnh giữa các dòng, chữ dài tự xuống dòng.</summary>
        [DesignerCategory("Code")]
        private sealed class BangThongTin : Control
        {
            private const int CaoDong = 32, CaoY = 26, LeY = 12;
            private const TextFormatFlags CO_VE = TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak
                                                  | TextFormatFlags.TextBoxControl | TextFormatFlags.NoPrefix;
            private readonly List<(string Ten, string? GiaTri)> _cacDong;
            private readonly Func<string, string, LoaiMau> _chonMau;
            private readonly int _rongTen;   // cột tên thông số, tính theo 96 DPI
            private readonly Font _fontTen = new(Module_HeThong.TenFontHeThong, 9.5F);
            private readonly Font _fontGiaTri = new(Module_HeThong.TenFontHeThongDam, 10F);
            private readonly Font _fontMa = new("Consolas", 10.5F);

            public BangThongTin(List<(string Ten, string? GiaTri)> cacDong, Func<string, string, LoaiMau> chonMau, int rongTen)
            {
                _rongTen = rongTen;
                _cacDong = cacDong;
                _chonMau = chonMau;
                BackColor = Color.White;
                TabStop = false;
                SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                         | ControlStyles.ResizeRedraw, true);
            }

            /// <summary>Tổng chiều cao (điểm ảnh) khi bảng rộng chừng này.</summary>
            public int TinhCao(int rong) => _cacDong.Sum(d => CaoCua(d.Ten, d.GiaTri, rong));

            private int CaoCua(string ten, string? giaTri, int rong)
            {
                if (giaTri != null && giaTri.Length == 0) return Px(this, CaoY);
                string chu = giaTri ?? "•  " + ten;
                int rongChu = Math.Max(1, giaTri == null ? rong - Px(this, LeY) : rong - Px(this, _rongTen));
                int caoChu = TextRenderer.MeasureText(chu, giaTri == null ? _fontTen : _fontGiaTri,
                    new Size(rongChu, int.MaxValue), CO_VE).Height;
                if (giaTri != null)   // tên thông số dài cũng được xuống dòng, không bị cắt
                    caoChu = Math.Max(caoChu, TextRenderer.MeasureText(ten, _fontTen,
                        new Size(Px(this, _rongTen) - Px(this, 8), int.MaxValue), CO_VE).Height);
                return Math.Max(Px(this, giaTri == null ? CaoY : CaoDong), caoChu + Px(this, 10));
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                var g = e.Graphics;
                g.Clear(Color.White);
                int y = 0, rongTen = Px(this, _rongTen);
                using var but = new Pen(Color.FromArgb(232, 241, 235));
                foreach (var (ten, giaTri) in _cacDong)
                {
                    int cao = CaoCua(ten, giaTri, Width);
                    if (giaTri == null)   // ý nhỏ trong mục
                        TextRenderer.DrawText(g, "•  " + ten, _fontTen,
                            new Rectangle(Px(this, LeY), y, Width - Px(this, LeY), cao), Module_GiaoDienCapKhoa.Chu, CO_VE);
                    else if (giaTri.Length == 0)   // tên mục
                        TextRenderer.DrawText(g, ten, _fontGiaTri, new Rectangle(0, y, Width, cao),
                            Module_GiaoDienCapKhoa.XanhDam, CO_VE);
                    else
                    {
                        TextRenderer.DrawText(g, ten, _fontTen, new Rectangle(0, y, rongTen - Px(this, 8), cao),
                            Module_GiaoDienCapKhoa.ChuPhu, CO_VE);
                        var loai = _chonMau(ten, giaTri);
                        Color mau = loai switch
                        {
                            LoaiMau.Tot or LoaiMau.Ma => Module_GiaoDienCapKhoa.XanhDam,
                            LoaiMau.Xau => Module_GiaoDienCapKhoa.Do,
                            _ => Module_GiaoDienCapKhoa.Chu
                        };
                        TextRenderer.DrawText(g, giaTri, loai == LoaiMau.Ma ? _fontMa : _fontGiaTri,
                            new Rectangle(rongTen, y, Width - rongTen, cao), mau, CO_VE);
                        g.DrawLine(but, 0, y + cao - 1, Width, y + cao - 1);
                    }
                    y += cao;
                }
            }

            protected override void Dispose(bool disposing)
            {
                if (disposing)
                {
                    _fontTen.Dispose();
                    _fontGiaTri.Dispose();
                    _fontMa.Dispose();
                }
                base.Dispose(disposing);
            }
        }
    }
}
