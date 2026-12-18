// TÓM TẮT MODULE Module_HopThoaiViTriSai (tự sinh bằng công cụ quét Roslyn E:\25. TomTatModule, không sửa tay, chạy lại công cụ để cập nhật)
// Khai báo: Module_HopThoaiViTriSai (static class), FormViTriSai (class), TheViTri (class)
// Được dùng ở 1 tệp: 1 tệp khác.
//    Tệp khác gọi: Program
//
// 1. Hàm Hien được gọi ở 1 tệp:
//    - Program, trong hàm: KiemTraViTriPhanMem
// HẾT TÓM TẮT MODULE Module_HopThoaiViTriSai
using System.ComponentModel;
using System.Drawing.Drawing2D;
using Color = System.Drawing.Color;
using Font = System.Drawing.Font;
namespace PhanMemThiDua2026
{
    // =====================================================================================
    //  HỘP THOẠI "PHẦN MỀM ĐẶT SAI VỊ TRÍ" (tông xanh lá, chia thẻ thay cho khối chữ dài)
    //  Thẻ 1: thư mục hiện tại | Thẻ 2: các mục lạ phát hiện | Thẻ 3-4: hai cách khắc phục đánh số
    //  Dải ghi chú: phần mềm không xóa gì + liên hệ hỗ trợ. Dùng chung DauTrang, NutBoGoc, BoGocCuaSo.
    //  Kích thước tính theo 96 DPI rồi nhân DeviceDpi. Không ghi đĩa, không tài nguyên ngoài exe.
    // =====================================================================================
    internal static class Module_HopThoaiViTriSai
    {
        public static void Hien(string thuMuc, IReadOnlyList<string> mucLaHienThi, int tongMucLa, string lienHe)
        {
            using var f = new FormViTriSai(thuMuc, mucLaHienThi, tongMucLa, lienHe);
            f.ShowDialog();
        }
    }

    [DesignerCategory("Code")]
    internal sealed class FormViTriSai : Form
    {
        private const int RongChuan = 640, LeNgang = 24, Khe = 10;
        private bool _boGocBangDwm;

        public FormViTriSai(string thuMuc, IReadOnlyList<string> mucLa, int tong, string lienHe)
        {
            float k = DeviceDpi / 96f;
            AutoScaleMode = AutoScaleMode.None;
            Text = "Phần mềm đặt sai vị trí";
            FormBorderStyle = FormBorderStyle.None;
            Padding = new Padding(1);
            MaximizeBox = false; MinimizeBox = false;
            ShowInTaskbar = true;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(150, 200, 168);
            KeyPreview = true;
            if (Module_GiaoDienCapKhoa.BieuTuongExe(32) is { } bieuTuong) Icon = bieuTuong;

            var dauTrang = Module_GiaoDienXanhLa.TaoDauTrang(this, "Phần mềm đặt sai vị trí",
                "Thư mục chứa phần mềm có tệp, thư mục không thuộc phần mềm");
            dauTrang.Dock = DockStyle.Top;
            dauTrang.Height = (int)Math.Round(Module_GiaoDienXanhLa.CaoDauTrang * k);
            dauTrang.MouseDown += (_, e) => { if (e.Button == MouseButtons.Left) BoGocCuaSo.Keo(this); };
            Resize += (_, _) => { if (!_boGocBangDwm && IsHandleCreated) BoGocCuaSo.DatRegion(this, (int)Math.Round(12 * k)); };

            var chanTrang = new Panel { Dock = DockStyle.Bottom, BackColor = Module_GiaoDienXanhLa.Nen, Height = (int)Math.Round(68 * k) };
            chanTrang.Paint += (_, e) =>
            {
                using var but = new Pen(Module_GiaoDienXanhLa.Vien);
                e.Graphics.DrawLine(but, 0, 0, chanTrang.Width, 0);
            };
            const string chuNut = "Đã hiểu, đóng phần mềm";
            var nut = new NutBoGoc(chuNut, chinh: true);
            nut.Size = new Size(TextRenderer.MeasureText(chuNut, nut.Font).Width + (int)Math.Round(56 * k), (int)Math.Round(40 * k));
            nut.Click += (_, _) => Close();
            chanTrang.Controls.Add(nut);
            chanTrang.Layout += (_, _) =>
                nut.Location = new Point(chanTrang.Width - nut.Width - (int)Math.Round(LeNgang * k), (chanTrang.Height - nut.Height) / 2);

            var than = new Panel { Dock = DockStyle.Fill, BackColor = Module_GiaoDienXanhLa.Nen };
            int rongClient = (int)Math.Round(RongChuan * k);
            int le = (int)Math.Round(LeNgang * k), khe = (int)Math.Round(Khe * k);
            int rongKhoi = rongClient - 2 * le;
            int y = (int)Math.Round(16 * k);

            string danhSach = string.Join("\n", mucLa.Select(m => "•  " + m));
            if (tong > mucLa.Count) danhSach += $"\n…  và {tong - mucLa.Count} mục khác.";

            var cacThe = new List<TheViTri>
            {
                new("THƯ MỤC HIỆN TẠI", thuMuc, TheViTri.Kieu.DuongDan),
                new($"PHÁT HIỆN {tong} MỤC KHÔNG THUỘC PHẦN MỀM", danhSach, TheViTri.Kieu.CanhBao),
                new("CÁCH 1", "Di chuyển các tệp, thư mục nêu trên ra nơi khác rồi mở lại phần mềm.", TheViTri.Kieu.Buoc, 1),
                new("CÁCH 2",
                    "Tạo thư mục mới tên \"PhanMemThiDua2026\" rồi đưa phần mềm vào trong đó (tệp PhanMemThiDua2026.exe " +
                    "cùng các tệp đi kèm, thư mục \"Database\" và \"Database Backup\").\n" +
                    "Nếu bạn vừa lỡ tay cắt phần mềm sang đây, hãy chuyển nó trở lại thư mục cũ.", TheViTri.Kieu.Buoc, 2),
                new("AN TOÀN DỮ LIỆU",
                    "Phần mềm KHÔNG xóa tệp, thư mục nào trong danh sách trên.\nNếu cần hỗ trợ, vui lòng liên hệ " + lienHe + ".",
                    TheViTri.Kieu.GhiChu),
            };
            foreach (var the in cacThe)
            {
                int cao = the.DoChieuCao(rongKhoi);
                the.Bounds = new Rectangle(le, y, rongKhoi, cao);
                than.Controls.Add(the);
                y += cao + khe;
            }
            y += (int)Math.Round(4 * k);

            int caoToiDa = (int)(Screen.FromPoint(Cursor.Position).WorkingArea.Height * 0.95);
            ClientSize = new Size(rongClient + 2, Math.Min(caoToiDa, dauTrang.Height + y + chanTrang.Height + 2));
            Controls.Add(than);
            Controls.Add(chanTrang);
            Controls.Add(dauTrang);
            than.BringToFront();
            AcceptButton = nut;
            CancelButton = nut;
            Shown += (_, _) => nut.Focus();
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            _boGocBangDwm = BoGocCuaSo.BoBangDwm(this);
            if (!_boGocBangDwm) BoGocCuaSo.DatRegion(this, (int)Math.Round(12 * DeviceDpi / 96f));
        }
    }

    /// <summary>Một thẻ trắng bo góc: nhãn nhỏ viết hoa + nội dung; kiểu quyết định màu và biểu tượng bên trái.</summary>
    [DesignerCategory("Code")]
    internal sealed class TheViTri : Control
    {
        public enum Kieu { DuongDan, CanhBao, Buoc, GhiChu }

        private readonly string _nhan, _noiDung;
        private readonly Kieu _kieu;
        private readonly int _soBuoc;
        private readonly Font _fontNhan = new(Module_HeThong.TenFontHeThongDam, 8.5F);
        private readonly Font _fontNoiDung;
        private const int LeTrong = 16, RongBieuTuong = 40, LeDoc = 12;

        public TheViTri(string nhan, string noiDung, Kieu kieu, int soBuoc = 0)
        {
            _nhan = nhan; _noiDung = noiDung; _kieu = kieu; _soBuoc = soBuoc;
            _fontNoiDung = kieu == Kieu.DuongDan ? new Font("Consolas", 9.75F) : new Font(Module_HeThong.TenFontHeThong, 10F);
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                     | ControlStyles.ResizeRedraw, true);
        }

        private bool CoBieuTuong => _kieu != Kieu.DuongDan;

        private Rectangle VungChu(int rongThe, float k)
        {
            int trai = (int)Math.Round((LeTrong + (CoBieuTuong ? RongBieuTuong : 0)) * k);
            return new Rectangle(trai, 0, rongThe - trai - (int)Math.Round(LeTrong * k), 0);
        }

        public int DoChieuCao(int rongThe)
        {
            float k = DeviceDpi / 96f;
            int rongChu = VungChu(rongThe, k).Width;
            int cNhan = TextRenderer.MeasureText(_nhan, _fontNhan, new Size(rongChu, int.MaxValue), TextFormatFlags.WordBreak | TextFormatFlags.NoPadding).Height;
            int cChu = TextRenderer.MeasureText(_noiDung, _fontNoiDung, new Size(rongChu, int.MaxValue), TextFormatFlags.WordBreak | TextFormatFlags.NoPadding).Height;
            return cNhan + cChu + (int)Math.Round((2 * LeDoc + 5) * k);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            float k = DeviceDpi / 96f;
            g.Clear(Parent?.BackColor ?? Module_GiaoDienXanhLa.Nen);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            bool canhBao = _kieu == Kieu.CanhBao, ghiChu = _kieu == Kieu.GhiChu;
            Color nenThe = ghiChu ? Color.FromArgb(226, 242, 231) : canhBao ? Color.FromArgb(255, 251, 246) : Color.White;
            Color vien = ghiChu ? Color.FromArgb(160, 208, 178) : canhBao ? Color.FromArgb(244, 214, 188) : Module_GiaoDienXanhLa.Vien;
            Color mau = canhBao ? Color.FromArgb(194, 94, 10) : Module_GiaoDienCapKhoa.XanhDam;

            using (var duong = Module_GiaoDienCapKhoa.BoGoc(new RectangleF(0.5f, 0.5f, Width - 2, Height - 2), 10 * k))
            using (var but = new Pen(vien))
            using (var co = new SolidBrush(nenThe))
            {
                g.FillPath(co, duong);
                g.DrawPath(but, duong);
            }

            var vung = VungChu(Width, k);
            if (CoBieuTuong)
            {
                float d = 28 * k;
                var o = new RectangleF(LeTrong * k, LeDoc * k, d, d);
                using var cob = new SolidBrush(ghiChu ? Module_GiaoDienCapKhoa.Xanh : mau);
                g.FillEllipse(cob, o);
                string chu = _kieu == Kieu.Buoc ? _soBuoc.ToString() : canhBao ? "!" : "✓";
                using var fb = new Font(Module_HeThong.TenFontHeThongDam, 11F);
                TextRenderer.DrawText(g, chu, fb, Rectangle.Round(o), Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }

            int cNhan = TextRenderer.MeasureText(_nhan, _fontNhan, new Size(vung.Width, int.MaxValue), TextFormatFlags.WordBreak | TextFormatFlags.NoPadding).Height;
            int y = (int)Math.Round(LeDoc * k);
            TextRenderer.DrawText(g, _nhan, _fontNhan, new Rectangle(vung.X, y, vung.Width, cNhan),
                canhBao ? mau : Module_GiaoDienCapKhoa.ChuPhu, TextFormatFlags.WordBreak | TextFormatFlags.NoPadding);
            y += cNhan + (int)Math.Round(5 * k);
            TextRenderer.DrawText(g, _noiDung, _fontNoiDung, new Rectangle(vung.X, y, vung.Width, Height - y),
                Module_GiaoDienCapKhoa.Chu, TextFormatFlags.WordBreak | TextFormatFlags.NoPadding);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) { _fontNhan.Dispose(); _fontNoiDung.Dispose(); }
            base.Dispose(disposing);
        }
    }
}
