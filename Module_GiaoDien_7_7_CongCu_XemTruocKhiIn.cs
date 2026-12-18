// TÓM TẮT MODULE Module_GiaoDien_7_7_CongCu_XemTruocKhiIn (tự sinh bằng công cụ quét Roslyn E:\25. TomTatModule, không sửa tay, chạy lại công cụ để cập nhật)
// Khai báo: MoHinhTrangIn (partial class), BoTrangIn (class), KhungXemTrangIn (class), KhoXemTruocKhiIn (static class), IBeMatVe (interface), BeMatGdi (class), GhiPdf (class), PhongPdf (class), BeMatPdf (class), ChiMucPhong (static class), PhongTtf (class)
// Được dùng ở 4 tệp: 2 form, 2 module.
//    Các form gọi: Form1_6_HeThong_TrangChu, Form7_7_CongCu_XemTruocKhiIn
//    Các module gọi: Module_GiaoDien_7_4_CongCu_XuatTepPdf, Module_XuatPhanLoai
//
// 1. Lớp BoTrangIn được dùng ở 3 tệp:
//    - Form1_6_HeThong_TrangChu, trong hàm: kryptonButton_XemTep_Click
//    - Form7_7_CongCu_XemTruocKhiIn, trong hàm: XuatPdf, _m, khởi tạo
//    - Module_GiaoDien_7_4_CongCu_XuatTepPdf, trong hàm: XuatBangBoVe
//
// 2. Hàm BoTrangIn.ChiSoTaiLieu được gọi ở 1 tệp:
//    - Form7_7_CongCu_XemTruocKhiIn, trong hàm: CapNhatThanhTrangThai
//
// 3. Thuộc tính BoTrangIn.DanhSach được dùng ở 2 tệp:
//    - Form1_6_HeThong_TrangChu, trong hàm: kryptonButton_XemTep_Click
//    - Form7_7_CongCu_XemTruocKhiIn, trong hàm: khởi tạo
//
// 4. Hàm BoTrangIn.MoHinhCuaTrang được gọi ở 1 tệp:
//    - Form7_7_CongCu_XemTruocKhiIn, trong hàm: GanTrang
//
// 5. Thuộc tính BoTrangIn.SoTrang được dùng ở 1 tệp:
//    - Form7_7_CongCu_XemTruocKhiIn, trong hàm: CapNhatThanhTrangThai, In, XuatPdf
//
// 6. Hàm BoTrangIn.TaiLieuCuaTrang được gọi ở 1 tệp:
//    - Form7_7_CongCu_XemTruocKhiIn, trong hàm: CapNhatThanhTrangThai
//
// 7. Hàm BoTrangIn.Them được gọi ở 1 tệp:
//    - Form1_6_HeThong_TrangChu, trong hàm: kryptonButton_XemTep_Click
//
// 8. Hàm BoTrangIn.VeTrang được gọi ở 1 tệp:
//    - Form7_7_CongCu_XemTruocKhiIn, trong hàm: GanTrang
//
// 9. Hàm BoTrangIn.XuatPdf được gọi ở 2 tệp:
//    - Form7_7_CongCu_XemTruocKhiIn, trong hàm: XuatPdf
//    - Module_GiaoDien_7_4_CongCu_XuatTepPdf, trong hàm: XuatBangBoVe
//
// 10. Kiểu enum CheDoVua được dùng ở 1 tệp:
//    - Form7_7_CongCu_XemTruocKhiIn, trong hàm: CapNhatThanhTrangThai, ChonKhungXem, ChonZoom
//
// 11. Giá trị CheDoVua.KhongVua được dùng ở 1 tệp:
//    - Form7_7_CongCu_XemTruocKhiIn, trong hàm: ChonKhungXem
//
// 12. Giá trị CheDoVua.TuDong được dùng ở 1 tệp:
//    - Form7_7_CongCu_XemTruocKhiIn, trong hàm: CapNhatThanhTrangThai, ChonZoom
//
// 13. Giá trị CheDoVua.VuaRong được dùng ở 1 tệp:
//    - Form7_7_CongCu_XemTruocKhiIn, trong hàm: CapNhatThanhTrangThai, ChonZoom
//
// 14. Giá trị CheDoVua.VuaTrang được dùng ở 1 tệp:
//    - Form7_7_CongCu_XemTruocKhiIn, trong hàm: CapNhatThanhTrangThai, ChonZoom
//
// 15. Lớp KetQua được dùng ở 1 tệp:
//    - Form1_6_HeThong_TrangChu, trong hàm: kryptonButton_XemTep_Click
//
// 16. Biến KetQua.TheoSheet được dùng ở 1 tệp:
//    - Form1_6_HeThong_TrangChu, trong hàm: kryptonButton_XemTep_Click
//
// 17. Biến KetQua.ThongBao được dùng ở 1 tệp:
//    - Form1_6_HeThong_TrangChu, trong hàm: kryptonButton_XemTep_Click
//
// 18. Hàm KhoXemTruocKhiIn.DungSan được gọi ở 1 tệp:
//    - Form1_6_HeThong_TrangChu, trong hàm: HenDungSanXemTruoc, TaoHangXemTep
//
// 19. Hàm KhoXemTruocKhiIn.Lay được gọi ở 1 tệp:
//    - Form1_6_HeThong_TrangChu, trong hàm: kryptonButton_XemTep_Click
//
// 20. Lớp KhungXemTrangIn được dùng ở 1 tệp:
//    - Form7_7_CongCu_XemTruocKhiIn, trong hàm: _khung, khởi tạo
//
// 21. Sự kiện KhungXemTrangIn.DaDoiHienThi được dùng ở 1 tệp:
//    - Form7_7_CongCu_XemTruocKhiIn, trong hàm: khởi tạo
//
// 22. Hàm KhungXemTrangIn.DatVua được gọi ở 1 tệp:
//    - Form7_7_CongCu_XemTruocKhiIn, trong hàm: ChonKhungXem, ChonZoom
//
// 23. Hàm KhungXemTrangIn.DatZoom được gọi ở 1 tệp:
//    - Form7_7_CongCu_XemTruocKhiIn, trong hàm: ChonZoom, ProcessCmdKey, khởi tạo
//
// 24. Hàm KhungXemTrangIn.DenTrang được gọi ở 1 tệp:
//    - Form7_7_CongCu_XemTruocKhiIn, trong hàm: ChonKhungXem, khởi tạo
//
// 25. Biến KhungXemTrangIn.MauNen được dùng ở 1 tệp:
//    - Form7_7_CongCu_XemTruocKhiIn, trong hàm: khởi tạo
//
// 26. Thuộc tính KhungXemTrangIn.MoHinh được dùng ở 1 tệp:
//    - Form7_7_CongCu_XemTruocKhiIn, trong hàm: khởi tạo
//
// 27. Thuộc tính KhungXemTrangIn.TrangHienTai được dùng ở 1 tệp:
//    - Form7_7_CongCu_XemTruocKhiIn, trong hàm: CapNhatThanhTrangThai, In, khởi tạo
//
// 28. Thuộc tính KhungXemTrangIn.Vua được dùng ở 1 tệp:
//    - Form7_7_CongCu_XemTruocKhiIn, trong hàm: CapNhatThanhTrangThai, ChonKhungXem
//
// 29. Thuộc tính KhungXemTrangIn.Zoom được dùng ở 1 tệp:
//    - Form7_7_CongCu_XemTruocKhiIn, trong hàm: CapNhatThanhTrangThai, ProcessCmdKey, khởi tạo
//
// 30. Lớp MoHinhTrangIn được dùng ở 3 tệp:
//    - Form1_6_HeThong_TrangChu, trong hàm: kryptonButton_XemTep_Click
//    - Form7_7_CongCu_XemTruocKhiIn, trong hàm: CapNhatThanhTrangThai, DatKhoGiay, khởi tạo
//    - Module_GiaoDien_7_4_CongCu_XuatTepPdf, trong hàm: XuatBangBoVe
//
// 31. Hàm MoHinhTrangIn.Dung được gọi ở 1 tệp:
//    - Module_GiaoDien_7_4_CongCu_XuatTepPdf, trong hàm: XuatBangBoVe
//
// 32. Hàm MoHinhTrangIn.GiuChanBangCungTrang được gọi ở 1 tệp:
//    - Module_XuatPhanLoai, trong hàm: GiuChanBangTrinhKy, TaoFileTatCaCore
//
// 33. Thuộc tính MoHinhTrangIn.KhoGiay được dùng ở 1 tệp:
//    - Form7_7_CongCu_XemTruocKhiIn, trong hàm: CapNhatThanhTrangThai, DatKhoGiay
//
// 34. Thuộc tính MoHinhTrangIn.Ngang được dùng ở 1 tệp:
//    - Form7_7_CongCu_XemTruocKhiIn, trong hàm: CapNhatThanhTrangThai, DatKhoGiay
//
// 35. Thuộc tính MoHinhTrangIn.SoTrang được dùng ở 1 tệp:
//    - Form7_7_CongCu_XemTruocKhiIn, trong hàm: CapNhatThanhTrangThai, khởi tạo
//
// 36. Lớp TaiLieu được dùng ở 1 tệp:
//    - Form7_7_CongCu_XemTruocKhiIn, trong hàm: CapNhatThanhTrangThai, khởi tạo
//
// 37. Biến TaiLieu.MoHinh được dùng ở 1 tệp:
//    - Form7_7_CongCu_XemTruocKhiIn, trong hàm: CapNhatThanhTrangThai, khởi tạo
//
// 38. Biến TaiLieu.Ten được dùng ở 1 tệp:
//    - Form7_7_CongCu_XemTruocKhiIn, trong hàm: CapNhatThanhTrangThai, khởi tạo
//
// 39. Biến TaiLieu.TrangDau được dùng ở 1 tệp:
//    - Form7_7_CongCu_XemTruocKhiIn, trong hàm: CapNhatThanhTrangThai, khởi tạo
// HẾT TÓM TẮT MODULE Module_GiaoDien_7_7_CongCu_XemTruocKhiIn
//TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026
// Phần vẽ của Form7_7_CongCu_XemTruocKhiIn: chụp MỘT trang tính ClosedXML (đang nằm trong RAM) thành mô hình trang in,
// rồi vẽ từng trang giấy bằng GDI+. Cùng một hàm VeTrang dùng cho cả khung xem trước lẫn máy in thật,
// nên bản in giống hệt bản xem. Không tạo tệp tạm, không cần Excel/Office.
// Hỗ trợ: khổ giấy + hướng giấy, lề, tỷ lệ / vừa N trang, vùng in, dòng tiêu đề lặp lại, ngắt trang tay,
// cột/dòng ẩn, ô gộp, viền, nền, phông chữ (cả rich text), căn lề, xuống dòng, thu nhỏ vừa ô, chữ tràn sang ô trống, chân trang.
using ClosedXML.Excel;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Text;
using System.Text.RegularExpressions;
namespace PhanMemThiDua2026
{
    internal sealed partial class MoHinhTrangIn : IDisposable
    {
        // ======================= DỮ LIỆU CHỤP TỪ TRANG TÍNH =======================
        private readonly record struct KieuChu(string Ten, float Co, FontStyle Kieu, Color Mau);
        private readonly record struct Doan(string Chu, KieuChu Kieu);
        private readonly record struct Vien(XLBorderStyleValues Kieu, Color Mau)
        {
            public bool Co => Kieu != XLBorderStyleValues.None;
        }
        private readonly record struct VungGop(int R1, int C1, int R2, int C2);
        private sealed class O
        {
            public Doan[]? Chu;
            public Color? Nen;
            public Vien Tren, Duoi, Trai, Phai;
            public XLAlignmentHorizontalValues CanNgang;
            public XLAlignmentVerticalValues CanDoc;
            public bool XuongDong, ThuNho, LaSo;
            public int Thut;
            public KieuChu KieuO;                 // phông của ô (chiều cao dòng trống)
            public BoTri? BoTriDem;               // bố trí chữ đã tính cho chiều rộng BoTriRong
            public float BoTriRong = -1;
        }
        private sealed class Manh { public string Chu = ""; public KieuChu Kieu; public float X, Rong; }
        private sealed class DongChu { public readonly List<Manh> Manh = new(); public float Rong, Cao, Tren; }
        private sealed class BoTri { public readonly List<DongChu> Dong = new(); public float Cao, RongMax; }
        private sealed class TrangIn { public int[] Dong = Array.Empty<int>(); public int CotDau, CotCuoi; }

        public string TenSheet { get; private set; } = "";
        public float RongGiay { get; private set; }     // point (1/72 inch), đã tính hướng giấy
        public float CaoGiay { get; private set; }
        public bool Ngang { get; private set; }
        public XLPaperSize KhoGiay { get; private set; }
        public int SoTrang => _trang.Count;
        private float _leTrai, _lePhai, _leTren, _leDuoi, _leChan, _tyLe = 1f, _heSoIn = 1f, _dpi = 96f;
        private bool _giuaNgang, _giuaDoc;
        private int _r1, _r2, _c1, _c2, _tdR1, _tdR2, _soTrangDau = 1;
        private float[] _rong = Array.Empty<float>(), _cao = Array.Empty<float>();
        private string _chanTrai = "", _chanGiua = "", _chanPhai = "";
        private readonly Dictionary<long, O> _o = new();
        private readonly Dictionary<long, VungGop> _gop = new();   // mọi ô thuộc vùng gộp -> vùng gộp
        private readonly List<TrangIn> _trang = new();
        private static long Khoa(int r, int c) => ((long)r << 20) | (uint)c;

        // ======================= DỰNG MÔ HÌNH (chạy được ở luồng nền) =======================
        public static MoHinhTrangIn Dung(IXLWorksheet ws)
        {
            var m = new MoHinhTrangIn { TenSheet = ws.Name };
            var wb = ws.Workbook;
            var ps = ws.PageSetup;
            // ---- Khổ giấy, hướng, lề ----
            m.KhoGiay = ps.PaperSize;
            (float w, float h) = ps.PaperSize switch
            {
                XLPaperSize.LetterPaper => (612f, 792f),
                XLPaperSize.LegalPaper => (612f, 1008f),
                XLPaperSize.A3Paper => (842f, 1191f),
                XLPaperSize.A5Paper => (420f, 595f),
                _ => (595f, 842f)                      // A4
            };
            m.Ngang = ps.PageOrientation == XLPageOrientation.Landscape;
            m.RongGiay = m.Ngang ? h : w;
            m.CaoGiay = m.Ngang ? w : h;
            m._leTrai = (float)ps.Margins.Left * 72f;
            m._lePhai = (float)ps.Margins.Right * 72f;
            m._leTren = (float)ps.Margins.Top * 72f;
            m._leDuoi = (float)ps.Margins.Bottom * 72f;
            m._leChan = (float)ps.Margins.Footer * 72f;
            m._giuaNgang = ps.CenterHorizontally;
            m._giuaDoc = ps.CenterVertically;
            try { int d = Convert.ToInt32(ps.FirstPageNumber); if (d > 0) m._soTrangDau = d; } catch { }
            try
            {
                m._chanTrai = ps.Footer.Left.GetText(XLHFOccurrence.OddPages) ?? "";
                m._chanGiua = ps.Footer.Center.GetText(XLHFOccurrence.OddPages) ?? "";
                m._chanPhai = ps.Footer.Right.GetText(XLHFOccurrence.OddPages) ?? "";
                // (Chân trang không ghi mã vùng, vd. "Page &P": Excel in ở BÊN TRÁI - đã đối chiếu bản in PDF của Excel)
            }
            catch { }
            // ---- Ô gộp ----
            var cacVungGop = new List<VungGop>();
            foreach (var rg in ws.MergedRanges)
            {
                var a = rg.RangeAddress;
                cacVungGop.Add(new VungGop(a.FirstAddress.RowNumber, a.FirstAddress.ColumnNumber, a.LastAddress.RowNumber, a.LastAddress.ColumnNumber));
            }
            // ---- Vùng in: vùng in đã đặt, không có thì từ A1 tới ô cuối cùng có chữ / viền / nền ----
            int r1 = 1, c1 = 1, r2 = 0, c2 = 0;
            var vungIn = ps.PrintAreas.FirstOrDefault();
            var cacO = ws.CellsUsed(XLCellsUsedOptions.All).ToList();
            if (vungIn != null)
            {
                var a = vungIn.RangeAddress;
                r1 = a.FirstAddress.RowNumber; c1 = a.FirstAddress.ColumnNumber;
                r2 = a.LastAddress.RowNumber; c2 = a.LastAddress.ColumnNumber;
            }
            else
            {
                foreach (var cell in cacO)
                {
                    if (!CoHienThi(cell)) continue;
                    var ad = cell.Address;
                    r2 = Math.Max(r2, ad.RowNumber); c2 = Math.Max(c2, ad.ColumnNumber);
                }
                foreach (var g in cacVungGop)
                {
                    r2 = Math.Max(r2, g.R2); c2 = Math.Max(c2, g.C2);
                }
            }
            if (r2 < r1 || c2 < c1) { r2 = r1; c2 = c1; }   // trang tính trống: vẫn có 1 trang trắng
            m._r1 = r1; m._r2 = r2; m._c1 = c1; m._c2 = c2;
            foreach (var g in cacVungGop)
                for (int r = g.R1; r <= g.R2; r++)
                    for (int c = g.C1; c <= g.C2; c++)
                        m._gop[Khoa(r, c)] = g;
            // ---- Độ rộng cột / chiều cao dòng (point) ----
            // Excel đo độ rộng cột bằng điểm ảnh ở DPI MÀN HÌNH (chữ số làm tròn tới px), còn khi in thì phóng cả trang theo
            // tỷ lệ "chữ số thật / chữ số đã làm tròn" (đo bản in PDF của Excel ở 125%: Aptos Narrow 11 => x1,046, khớp từng cột ±0,5%)
            float dpi = DpiManHinh();
            m._dpi = dpi;   // CaoTuCo đổi chữ ra px theo DPI này (trước đây quên gán => luôn tính như 100%: TNR 13 ra 16,5 thay vì 16,8 ở 125%)
            float chuSoPt = ChuSoThatPoint(wb.Style.Font.FontName, (float)wb.Style.Font.FontSize);
            float mdw = Math.Max(1f, MathF.Round(chuSoPt * dpi / 72f));
            m._heSoIn = Math.Clamp(chuSoPt / (mdw * 72f / dpi), 0.8f, 1.25f);
            // Dòng: Excel in cao hơn cột thêm một chút (đo ngắt trang thật: Aptos Narrow dòng x1,054 so với cột x1,046)
            float heSoDong = HeSoDongTheoPhong.TryGetValue(wb.Style.Font.FontName ?? "", out var hd) ? hd : 1f;
            m._rong = new float[c2 - c1 + 1];
            for (int c = c1; c <= c2; c++)
            {
                var col = ws.Column(c);
                m._rong[c - c1] = col.IsHidden ? 0f : RongCotPoint(col.Width, mdw, dpi);
            }
            // ---- Nội dung + kiểu từng ô ----
            foreach (var cell in cacO)
            {
                var ad = cell.Address;
                int r = ad.RowNumber, c = ad.ColumnNumber;
                if (r < r1 || r > r2 || c < c1 || c > c2) continue;
                var o = ChupO(cell, wb);
                if (o != null) m._o[Khoa(r, c)] = o;
            }
            // Chiều cao dòng: dòng có đặt chiều cao riêng => giữ; dòng KHÔNG đặt (chỉ có chiều cao mặc định của trang tính) => lấy số NHỎ hơn
            // giữa mặc định và chiều cao tự co theo chữ (đối chiếu số trang Excel: mặc định 21/18/16,65 => in 18/18/16,65), nhưng không thấp hơn
            // chiều cao dòng chữ thật (khỏi cắt chữ). Dòng nào tự co sẽ được GHI CỐ ĐỊNH vào tệp (CoDinhChieuCaoDong) nên Excel in đúng số này.
            m._cao = new float[r2 - r1 + 1];
            m._caoTuDong = new float[r2 - r1 + 1];
            for (int r = r1; r <= r2; r++)
            {
                var row = ws.Row(r);
                float cao = row.IsHidden ? 0f : (float)row.Height;
                if (!row.IsHidden && !DaDatCaoRieng(row))
                {
                    if (m.CaoTuCo(r) is float tuCo) cao = Math.Max(Math.Min(cao, tuCo), m.CaoChuThat(r));
                    if (!m.CoChuXuongDong(r)) m._caoTuDong[r - r1] = cao;   // Excel tự co dòng này: cao ĐOÁN được, có thể cố định
                }
                m._cao[r - r1] = cao * heSoDong;
            }
            // ---- Dòng tiêu đề lặp lại ở đầu mỗi trang ----
            m._tdR1 = ps.FirstRowToRepeatAtTop;
            m._tdR2 = ps.LastRowToRepeatAtTop;
            if (m._tdR1 <= 0 || m._tdR2 < m._tdR1 || m._tdR1 < r1 || m._tdR2 > r2) { m._tdR1 = 0; m._tdR2 = 0; }
            m.ChiaTrang(ps);
            return m;
        }
        private static bool CoHienThi(IXLCell cell)
        {
            if (!cell.IsEmpty()) return true;
            var s = cell.Style;
            if (s.Fill.PatternType != XLFillPatternValues.None) return true;
            var b = s.Border;
            return b.TopBorder != XLBorderStyleValues.None || b.BottomBorder != XLBorderStyleValues.None
                || b.LeftBorder != XLBorderStyleValues.None || b.RightBorder != XLBorderStyleValues.None;
        }
        // Độ rộng chữ số (phần của 1 em) của phông chỉ có trong Office, GDI không đo được (Aptos Narrow: suy từ bản in PDF của Excel)
        private static readonly Dictionary<string, float> ChuSoTheoEm = new(StringComparer.OrdinalIgnoreCase)
        {
            ["Aptos Narrow"] = 0.5135f, ["Calibri"] = 0.5068f, ["Arial"] = 0.5562f,
            ["Times New Roman"] = 0.5f, ["Cambria"] = 0.5552f, ["Tahoma"] = 0.5459f, ["Segoe UI"] = 0.5591f
        };
        private static readonly Dictionary<string, float> HeSoDongTheoPhong = new(StringComparer.OrdinalIgnoreCase) { ["Aptos Narrow"] = 1.008f };
        private static readonly System.Collections.Concurrent.ConcurrentDictionary<string, float> _chuSoDaDo = new(StringComparer.OrdinalIgnoreCase);
        /// <summary>Độ rộng THẬT (point, không làm tròn) của chữ số rộng nhất ở phông Normal.</summary>
        private static float ChuSoThatPoint(string tenFont, float co)
        {
            if (co <= 0) co = 11f;
            float em = _chuSoDaDo.GetOrAdd(tenFont ?? "", ten =>
            {
                if (ChuSoTheoEm.TryGetValue(ten, out var biet)) return biet;
                try
                {
                    using var f = new Font(ten, 1000f, FontStyle.Regular, GraphicsUnit.Point);
                    if (!f.Name.Equals(ten, StringComparison.OrdinalIgnoreCase)) return ChuSoTheoEm["Calibri"];   // máy không có phông
                    using var bmp = new Bitmap(1, 1);
                    using var g = Graphics.FromImage(bmp);
                    g.PageUnit = GraphicsUnit.Point;
                    float w = 0;
                    foreach (char ch in "0123456789")
                        w = Math.Max(w, g.MeasureString(ch.ToString(), f, PointF.Empty, StringFormat.GenericTypographic).Width);
                    float kq = w / 1000f;
                    return kq is > 0.3f and < 0.9f ? kq : ChuSoTheoEm["Calibri"];
                }
                catch { return ChuSoTheoEm["Calibri"]; }
            });
            return em * co;
        }
        private static readonly System.Reflection.PropertyInfo? _ppDaDoiCao =
            typeof(XLWorkbook).Assembly.GetType("ClosedXML.Excel.XLRow")?.GetProperty("HeightChanged",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
        /// <summary>Dòng có chiều cao đặt riêng (customHeight) hay không. Không đọc được cờ => coi như có (giữ chiều cao ClosedXML trả).</summary>
        private static bool DaDatCaoRieng(IXLRow row)
        {
            try { return _ppDaDoiCao?.GetValue(row) is not bool b || b; }
            catch { return true; }
        }
        /// <summary>
        /// Chiều cao Excel tự co cho 1 dòng chữ: khoảng cách dòng của phông đổi ra px ở DPI màn hình, làm tròn lên, cộng đệm 2 px (96 dpi);
        /// lấy phông cao nhất trong dòng. Ô gộp NHIỀU dòng thì bỏ qua; ô gộp trong 1 dòng vẫn tính (Excel cũng tính).
        /// Dòng không có chữ => null (dùng chiều cao mặc định). Đối chiếu Excel ở 125%: Times New Roman 14 => 18 pt, 13 => 16,8 pt
        /// (TNR 14 đậm không nghiêng Excel in 17,4: tính theo phông thường ra 18, dư chút, không cắt chữ).
        /// </summary>
        /// <summary>Chiều cao dòng chữ thật (point, không đệm) của phông cao nhất trong dòng: dòng thấp hơn số này là cắt chữ.</summary>
        private float CaoChuThat(int r)
        {
            float max = 0;
            for (int c = _c1; c <= _c2; c++)
            {
                if (!_o.TryGetValue(Khoa(r, c), out var o) || o.Chu == null) continue;
                if (_gop.TryGetValue(Khoa(r, c), out var g) && g.R2 > g.R1) continue;
                foreach (var d in o.Chu)
                    if (d.Chu.Length > 0) max = Math.Max(max, d.Kieu.Co * KhoangDongTheoEm(d.Kieu.Ten));
            }
            return max;
        }
        private float? CaoTuCo(int r)
        {
            float pxMax = 0;
            float dem = MathF.Ceiling(2f * _dpi / 96f);
            for (int c = _c1; c <= _c2; c++)
            {
                if (!_o.TryGetValue(Khoa(r, c), out var o) || o.Chu == null || o.Chu.Length == 0) continue;
                if (_gop.TryGetValue(Khoa(r, c), out var g) && g.R2 > g.R1) continue;
                foreach (var d in o.Chu)
                {
                    if (d.Chu.Length == 0) continue;
                    float px = MathF.Ceiling(d.Kieu.Co * KhoangDongTheoEm(d.Kieu.Ten) * _dpi / 72f - 0.01f) + dem;
                    pxMax = Math.Max(pxMax, px);
                }
            }
            return pxMax <= 0 ? null : pxMax * 72f / _dpi;
        }
        private static readonly System.Collections.Concurrent.ConcurrentDictionary<string, float> _khoangDong = new(StringComparer.OrdinalIgnoreCase);
        /// <summary>Khoảng cách dòng (phần của 1 em) theo số đo của phông; máy không có phông => 1,22 (Calibri).</summary>
        private static float KhoangDongTheoEm(string ten) => _khoangDong.GetOrAdd(ten ?? "", t =>
        {
            try
            {
                using var f = new Font(t, 10f);
                if (!f.Name.Equals(t, StringComparison.OrdinalIgnoreCase)) return 1.2207f;
                var ff = f.FontFamily;
                float kq = (float)ff.GetLineSpacing(FontStyle.Regular) / ff.GetEmHeight(FontStyle.Regular);
                return kq is > 0.8f and < 2f ? kq : 1.2207f;
            }
            catch { return 1.2207f; }
        });
        /// <summary>DPI màn hình hệ thống (Excel đặt độ rộng cột theo điểm ảnh ở DPI này).</summary>
        private static float DpiManHinh()
        {
            try { using var g = Graphics.FromHwnd(IntPtr.Zero); return g.DpiX is >= 72 and <= 480 ? g.DpiX : 96f; }
            catch { return 96f; }
        }
        private static float RongCotPoint(double rongKyTu, float mdw, float dpi)
        {
            rongKyTu += 0.710625;   // ClosedXML trả độ rộng đã trừ phần đệm ô (ColumnWidthOffset); Excel tính cả phần này
            double px = Math.Truncate((256 * rongKyTu + Math.Truncate(128 / mdw)) / 256 * mdw);
            return (float)(Math.Max(0, px) * 72.0 / dpi);
        }
        private static O? ChupO(IXLCell cell, XLWorkbook wb)
        {
            var s = cell.Style;
            var o = new O();
            var f = s.Font;
            o.KieuO = new KieuChu(f.FontName, (float)f.FontSize, KieuPhong(f.Bold, f.Italic, f.Underline != XLFontUnderlineValues.None, f.Strikethrough),
                                  DoiMau(f.FontColor, wb, Color.Black));
            if (s.Fill.PatternType != XLFillPatternValues.None)
            {
                var nen = DoiMau(s.Fill.BackgroundColor, wb, Color.Empty);
                if (!nen.IsEmpty && nen.A > 0) o.Nen = nen;
            }
            var b = s.Border;
            o.Tren = new Vien(b.TopBorder, DoiMau(b.TopBorderColor, wb, Color.Black));
            o.Duoi = new Vien(b.BottomBorder, DoiMau(b.BottomBorderColor, wb, Color.Black));
            o.Trai = new Vien(b.LeftBorder, DoiMau(b.LeftBorderColor, wb, Color.Black));
            o.Phai = new Vien(b.RightBorder, DoiMau(b.RightBorderColor, wb, Color.Black));
            var al = s.Alignment;
            o.CanNgang = al.Horizontal;
            o.CanDoc = al.Vertical;
            o.XuongDong = al.WrapText;
            o.ThuNho = al.ShrinkToFit;
            o.Thut = al.Indent;
            if (!cell.IsEmpty())
            {
                try { o.LaSo = cell.Value.IsNumber; } catch { }
                if (cell.HasRichText)
                {
                    var ds = new List<Doan>();
                    foreach (var rs in cell.GetRichText())
                    {
                        if (string.IsNullOrEmpty(rs.Text)) continue;
                        ds.Add(new Doan(rs.Text, new KieuChu(rs.FontName, (float)rs.FontSize,
                            KieuPhong(rs.Bold, rs.Italic, rs.Underline != XLFontUnderlineValues.None, rs.Strikethrough),
                            DoiMau(rs.FontColor, wb, o.KieuO.Mau))));
                    }
                    if (ds.Count > 0) o.Chu = ds.ToArray();
                }
                else
                {
                    string chu;
                    try { chu = cell.GetFormattedString(); }
                    catch { try { chu = cell.CachedValue.ToString(); } catch { chu = ""; } }
                    if (chu.Length > 0) o.Chu = new[] { new Doan(chu, o.KieuO) };
                }
            }
            bool coVien = o.Tren.Co || o.Duoi.Co || o.Trai.Co || o.Phai.Co;
            return o.Chu != null || o.Nen != null || coVien ? o : null;
        }
        private static FontStyle KieuPhong(bool dam, bool nghieng, bool gach, bool ngang)
            => (dam ? FontStyle.Bold : 0) | (nghieng ? FontStyle.Italic : 0) | (gach ? FontStyle.Underline : 0) | (ngang ? FontStyle.Strikeout : 0);
        private static Color DoiMau(XLColor? c, XLWorkbook wb, Color macDinh)
        {
            if (c == null) return macDinh;
            try
            {
                switch (c.ColorType)
                {
                    case XLColorType.Color:
                        return Color.FromArgb(255, c.Color);          // Excel bỏ qua kênh alpha (vd. "00000000" vẫn là đen)
                    case XLColorType.Indexed:
                        return c.Indexed == 64 ? macDinh : Color.FromArgb(255, c.Color);   // 64 = màu chữ hệ thống
                    case XLColorType.Theme:
                        var goc = wb.Theme.ResolveThemeColor(c.ThemeColor).Color;
                        return ApTint(Color.FromArgb(255, goc), c.ThemeTint);
                }
            }
            catch { }
            return macDinh;
        }
        private static Color ApTint(Color c, double tint)
        {
            if (Math.Abs(tint) < 1e-6) return c;
            int Kenh(int v) => (int)Math.Round(tint < 0 ? v * (1 + tint) : v + (255 - v) * tint);
            return Color.FromArgb(c.A, Math.Clamp(Kenh(c.R), 0, 255), Math.Clamp(Kenh(c.G), 0, 255), Math.Clamp(Kenh(c.B), 0, 255));
        }

        // ======================= CHIA TRANG =======================
        private float Rong(int c) => _rong[c - _c1];
        private float Cao(int r) => _cao[r - _r1];
        private readonly List<(int Dau, int Cuoi)> _khoiDong = new();   // các khối dòng theo trang (kết quả ChiaTrang)
        private float _chuaCao, _caoTieuDe;
        private float[] _caoTuDong = Array.Empty<float>();   // > 0: dòng Excel tự co (không đặt cao riêng, không xuống dòng) và cao đã đoán (point, chưa nhân hệ số dòng)
        private bool CoChuXuongDong(int r)
        {
            for (int c = _c1; c <= _c2; c++)
                if (_o.TryGetValue(Khoa(r, c), out var o) && o.XuongDong && o.Chu != null) return true;
            return false;
        }
        /// <summary>
        /// Ghi CỐ ĐỊNH chiều cao các dòng đang để Excel tự co (đúng số mô hình đã tính). Excel tự co theo DPI của máy MỞ tệp
        /// (125% khác 100%), ô gộp có luật riêng... => vị trí sang trang lệch với mô hình và chữ ký lại rơi sang trang riêng.
        /// Cố định rồi thì máy nào in cũng y hệt mô hình. Dòng có chữ xuống dòng giữ tự co (cố định sẽ cắt mất chữ).
        /// </summary>
        private void CoDinhChieuCaoDong(IXLWorksheet ws)
        {
            for (int i = 0; i < _caoTuDong.Length; i++)
                if (_caoTuDong[i] > 0) ws.Row(_r1 + i).Height = Math.Round(_caoTuDong[i], 2);
        }
        /// <summary>Sức chứa (point, chưa phóng) của trang bắt đầu ở dòng batDau: trang sau trang đầu chừa chỗ cho dòng tiêu đề lặp lại.</summary>
        private float Suc(int batDau) => (_tdR1 > 0 && batDau > _tdR2 ? Math.Max(_chuaCao * 0.25f, _chuaCao - _caoTieuDe) : _chuaCao) - _duPhongTrang;
        // > 0 chỉ khi chia trang "dè dặt" để ghi ngắt trang cố định (GiuChanBangCungTrang, coDinhMoiTrang).
        // Excel tự chia trang có sai số theo TỪNG DÒNG, tùy chiều cao dòng (đo 10/12/2026 ở 125%, máy in 600 dpi: -0,01..+0,09 pt/dòng,
        // dòng 15,75 => +0,087; 30 => +0,08), nên trang mô hình còn dư ít có thể bị Excel đẩy 1 dòng sang trang sau => mọi trang sau lệch theo.
        // Chừa theo số dòng (không chừa cố định 6 pt: dòng 30 pt làm trang nào cũng mất 1 dòng, tờ trình Năm 400 -> 416 trang).
        private float _duPhongTrang, _duPhongDong;
        private const float DuPhongDongDeDat = 0.1f, DuPhongTrangDeDat = 1f;
        private float CaoChia(int r) => Cao(r) + (Cao(r) > 0 ? _duPhongDong : 0f);   // chiều cao dùng để chia trang (có dư phòng khi dè dặt)
        private const int ToiDaNgatTay = 1000;   // Excel giữ tối đa 1026 ngắt trang tay / trang tính

        // ======================= GIỮ CHÂN BẢNG CÙNG TRANG =======================
        // Quy định trình bày: phần sau bảng (dòng "Tổng cộng" + khối chữ ký) KHÔNG được đứng một mình ở trang cuối,
        // và khối chữ ký không được tách đôi (chức vụ trang trước, tên người ký trang sau).
        // => Trang chứa phần chân phải có ít nhất 1 dòng dữ liệu của bảng; không đủ chỗ thì chèn ngắt trang tay
        //    TRƯỚC dòng dữ liệu cuối cùng để dòng đó qua trang sau cùng phần chân.
        private const float DuPhongNgat = 6f;   // point: chân bảng còn dư ít hơn mức này thì vẫn ngắt (bù sai số nhỏ so với Excel)
        private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<IXLWorksheet, MoHinhTrangIn> _daDung = new();
        /// <summary>Mô hình đã dựng sẵn khi xử lý ngắt trang (xem trước khi in) thì lấy lại, không dựng lần 2.</summary>
        public static MoHinhTrangIn LayHoacDung(IXLWorksheet ws)
        {
            if (_daDung.TryGetValue(ws, out var m)) { _daDung.Remove(ws); return m; }
            return Dung(ws);
        }
        /// <summary>
        /// Áp quy định giữ chân bảng cho trang tính danh sách. dongDauBang/dongCuoiBang: dòng dữ liệu đầu/cuối của bảng
        /// (không gồm tiêu đề cột). Chân bảng là mọi dòng sau dongCuoiBang tới hết vùng in.
        /// giuMoHinh: giữ mô hình cho LayHoacDung (xem trước) thay vì giải phóng (xuất tệp). Trả về true nếu đã chèn ngắt trang.
        /// coDinhMoiTrang: chia trang "dè dặt" (mỗi trang chừa DuPhongNgat) rồi GHI ngắt trang tay ở MỌI trang => Excel không còn tự
        /// chia trang, ngắt đúng chỗ mô hình chọn (bản xem trước = bản in Excel, chân bảng chắc chắn có dòng dữ liệu đi kèm).
        /// Dùng cho trang tính mà Excel tự chia lệch mô hình (tờ trình có dòng 2 hàng chữ). Quá ToiDaNgatTay trang thì như cách thường.
        /// </summary>
        public static bool GiuChanBangCungTrang(IXLWorksheet ws, int dongDauBang, int dongCuoiBang, bool giuMoHinh, bool coDinhMoiTrang = false)
        {
            var m = Dung(ws);
            bool daNgat = false;
            try
            {
                m.CoDinhChieuCaoDong(ws);   // chiều cao trong tệp = chiều cao mô hình dùng để chia trang (không phụ thuộc máy mở tệp)
                if (coDinhMoiTrang && m.SoTrang <= ToiDaNgatTay && m._trang.All(t => t.CotDau == m._c1))   // chỉ 1 khối cột (không tràn ngang)
                {
                    m._duPhongTrang = DuPhongTrangDeDat;
                    m._duPhongDong = DuPhongDongDeDat;
                    try
                    {
                        m.ChiaTrang(ws.PageSetup);
                        int ngat = m.DongNgatGiuChanBang(dongDauBang, dongCuoiBang, duPhongCuoi: 0f);   // đã chừa dư phòng trong sức chứa
                        if (ngat > 0) { ws.PageSetup.AddHorizontalPageBreak(ngat); m.ChiaTrang(ws.PageSetup); }
                        var daCo = new HashSet<int>(ws.PageSetup.RowBreaks);
                        foreach (var kd in m._khoiDong.Take(m._khoiDong.Count - 1))
                            if (daCo.Add(kd.Cuoi)) ws.PageSetup.AddHorizontalPageBreak(kd.Cuoi);
                    }
                    finally { m._duPhongTrang = 0f; m._duPhongDong = 0f; }
                    m.ChiaTrang(ws.PageSetup);   // sức chứa thật + ngắt tay ở mọi trang => đúng các khối vừa chọn
                    return true;
                }
                int ngatSau = m.DongNgatGiuChanBang(dongDauBang, dongCuoiBang);
                if (ngatSau > 0)
                {
                    ws.PageSetup.AddHorizontalPageBreak(ngatSau);
                    m.ChiaTrang(ws.PageSetup);
                    daNgat = true;
                }
            }
            finally
            {
                if (giuMoHinh) _daDung.AddOrUpdate(ws, m); else m.Dispose();
            }
            return daNgat;
        }
        /// <summary>Dòng cần chèn ngắt trang SAU nó (0 = không cần / không làm được).</summary>
        private int DongNgatGiuChanBang(int dongDauBang, int dongCuoiBang, float duPhongCuoi = DuPhongNgat)
        {
            if (dongCuoiBang < _r1 || dongCuoiBang >= _r2 || dongCuoiBang < dongDauBang) return 0;   // không có chân bảng
            int b = _khoiDong.FindIndex(k => k.Dau <= dongCuoiBang && dongCuoiBang <= k.Cuoi);
            if (b < 0) return 0;
            var khoi = _khoiDong[b];
            if (khoi.Cuoi >= _r2)
            {
                // Dòng cuối bảng và toàn bộ chân bảng đã cùng một trang: chỉ ngắt khi trang gần như đầy (sai số so với Excel)
                float dung = 0;
                for (int r = khoi.Dau; r <= _r2; r++) dung += CaoChia(r);
                if (Suc(khoi.Dau) - dung >= duPhongCuoi) return 0;
            }
            // Đưa dòng dữ liệu cuối sang trang mới cùng chân bảng. Bảng chỉ có 1 dòng thì không ngắt (trang trước chỉ còn tiêu đề cột).
            if (dongCuoiBang - 1 < dongDauBang) return 0;
            float duoi = 0;
            for (int r = dongCuoiBang; r <= _r2; r++) duoi += CaoChia(r);
            if (duoi > Suc(dongCuoiBang) + 0.01f) return 0;   // chân bảng tự nó dài hơn 1 trang: không có cách xếp hợp lệ
            return dongCuoiBang - 1;
        }
        private void ChiaTrang(IXLPageSetup ps)
        {
            float vungRong = Math.Max(36f, RongGiay - _leTrai - _lePhai);
            float vungCao = Math.Max(36f, CaoGiay - _leTren - _leDuoi);
            float tongRong = _rong.Sum(), tongCao = _cao.Sum();
            // Cỡ in thật = cỡ màn hình x _heSoIn (xem Dung); "vừa N trang" của Excel không phóng quá 100% cỡ in thật
            float k = _heSoIn;
            float s = 1f;
            if (ps.PagesWide > 0 || ps.PagesTall > 0)
            {
                if (ps.PagesWide > 0 && tongRong > 0) s = Math.Min(s, vungRong * ps.PagesWide / (tongRong * k));
                if (ps.PagesTall > 0 && tongCao > 0) s = Math.Min(s, vungCao * ps.PagesTall / (tongCao * k));
            }
            else if (ps.Scale > 0) s = ps.Scale / 100f;
            _tyLe = Math.Clamp(s * k, 0.1f, 4f);
            float chuaRong = vungRong / _tyLe, chuaCao = vungCao / _tyLe;
            var ngatDong = new HashSet<int>(ps.RowBreaks);
            var ngatCot = new HashSet<int>(ps.ColumnBreaks);
            // Khối cột
            var khoiCot = new List<(int Dau, int Cuoi)>();
            int dau = _c1; float cong = 0;
            for (int c = _c1; c <= _c2; c++)
            {
                if (c > dau && cong + Rong(c) > chuaRong + 0.01f) { khoiCot.Add((dau, c - 1)); dau = c; cong = 0; }
                cong += Rong(c);
                if (ngatCot.Contains(c) && c < _c2) { khoiCot.Add((dau, c)); dau = c + 1; cong = 0; }
            }
            if (dau <= _c2) khoiCot.Add((dau, _c2));
            // Khối dòng (trang sau chừa chỗ cho dòng tiêu đề lặp lại)
            _caoTieuDe = 0;
            if (_tdR1 > 0) for (int r = _tdR1; r <= _tdR2; r++) _caoTieuDe += CaoChia(r);
            _chuaCao = chuaCao;
            var khoiDong = _khoiDong;
            khoiDong.Clear();
            dau = _r1; cong = 0;
            for (int r = _r1; r <= _r2; r++)
            {
                if (r > dau && cong + CaoChia(r) > Suc(dau) + 0.01f) { khoiDong.Add((dau, r - 1)); dau = r; cong = 0; }
                cong += CaoChia(r);
                if (ngatDong.Contains(r) && r < _r2) { khoiDong.Add((dau, r)); dau = r + 1; cong = 0; }
            }
            if (dau <= _r2) khoiDong.Add((dau, _r2));
            TrangIn Tao((int Dau, int Cuoi) kc, (int Dau, int Cuoi) kd)
            {
                var dong = new List<int>();
                if (_tdR1 > 0 && kd.Dau > _tdR2)
                    for (int r = _tdR1; r <= _tdR2; r++) dong.Add(r);
                for (int r = kd.Dau; r <= kd.Cuoi; r++) dong.Add(r);
                return new TrangIn { Dong = dong.ToArray(), CotDau = kc.Dau, CotCuoi = kc.Cuoi };
            }
            _trang.Clear();
            if (ps.PageOrder == XLPageOrderValues.OverThenDown)
            {
                foreach (var kd in khoiDong) foreach (var kc in khoiCot) _trang.Add(Tao(kc, kd));
            }
            else
            {
                foreach (var kc in khoiCot) foreach (var kd in khoiDong) _trang.Add(Tao(kc, kd));
            }
        }

        // ======================= VẼ MỘT TRANG =======================
        private const float DemNgang = 1.5f;   // khoảng cách chữ - mép ô (point), như Excel
        private readonly Dictionary<(string, float, FontStyle), Font> _phong = new();
        private readonly Dictionary<Color, SolidBrush> _co = new();
        private readonly Dictionary<(XLBorderStyleValues, Color), Pen> _but = new();
        private Bitmap? _bmpDo;
        private Graphics? _gDo;
        [GeneratedRegex(@"\r?\n|[ \t]+|[^ \t\r\n]+")]
        private static partial Regex RxTu { get; }
        private static readonly StringFormat KieuDo = TaoKieuDo();
        private static StringFormat TaoKieuDo()
        {
            var f = (StringFormat)StringFormat.GenericTypographic.Clone();
            f.FormatFlags |= StringFormatFlags.MeasureTrailingSpaces | StringFormatFlags.NoWrap | StringFormatFlags.NoClip;
            return f;
        }
        private Font Phong(KieuChu k)
        {
            var khoa = (k.Ten, k.Co, k.Kieu);
            if (!_phong.TryGetValue(khoa, out var f))
            {
                // Đơn vị World: 1 đơn vị phông = 1 đơn vị tọa độ = 1 point, đúng cả khi khung xem co giãn bằng ScaleTransform
                // (phông Point trên Graphics đơn vị pixel sẽ bị nhân thêm 96/72 => chữ to, đè lên nhau)
                try { f = new Font(string.IsNullOrWhiteSpace(k.Ten) ? "Times New Roman" : k.Ten, k.Co <= 0 ? 11f : k.Co, k.Kieu, GraphicsUnit.World); }
                catch { f = new Font("Times New Roman", k.Co <= 0 ? 11f : k.Co, k.Kieu, GraphicsUnit.World); }
                _phong[khoa] = f;
            }
            return f;
        }
        private SolidBrush Co(Color c)
        {
            if (!_co.TryGetValue(c, out var b)) _co[c] = b = new SolidBrush(c);
            return b;
        }
        private Graphics GDo()
        {
            if (_gDo == null)
            {
                _bmpDo = new Bitmap(1, 1);
                _gDo = Graphics.FromImage(_bmpDo);
                _gDo.PageUnit = GraphicsUnit.Point;
                _gDo.TextRenderingHint = TextRenderingHint.AntiAlias;
            }
            return _gDo;
        }
        private float Do(string s, Font f) => s.Length == 0 ? 0 : GDo().MeasureString(s, f, PointF.Empty, KieuDo).Width;
        private static (float Cao, float Tren) SoDoDong(Font f)
        {
            var ff = f.FontFamily;
            float em = ff.GetEmHeight(f.Style);
            float co = f.Size;   // phông đơn vị World = point
            return (co * ff.GetLineSpacing(f.Style) / em, co * ff.GetCellAscent(f.Style) / em);
        }
        /// <summary>Bố trí chữ của ô thành các dòng (đơn vị point). rongToiDa &lt;= 0: không xuống dòng.</summary>
        private BoTri BoTriChu(O o, float rongToiDa)
        {
            var bt = new BoTri();
            var dong = new DongChu();
            bool xuong = rongToiDa > 0;
            void Day()
            {
                // bỏ khoảng trắng cuối dòng khi xuống dòng
                while (dong.Manh.Count > 0 && string.IsNullOrWhiteSpace(dong.Manh[^1].Chu) && bt.Dong.Count >= 0 && xuong)
                { dong.Rong -= dong.Manh[^1].Rong; dong.Manh.RemoveAt(dong.Manh.Count - 1); }
                bt.Dong.Add(dong);
                dong = new DongChu();
            }
            void Them(string chu, KieuChu k, float rong)
            {
                var cuoi = dong.Manh.Count > 0 ? dong.Manh[^1] : null;
                if (cuoi != null && cuoi.Kieu == k) { cuoi.Chu += chu; cuoi.Rong += rong; }
                else dong.Manh.Add(new Manh { Chu = chu, Kieu = k, X = dong.Rong, Rong = rong });
                dong.Rong += rong;
            }
            foreach (var d in o.Chu!)
            {
                var f = Phong(d.Kieu);
                foreach (Match mt in RxTu.Matches(d.Chu))
                {
                    string t = mt.Value;
                    if (t[0] == '\n' || t[0] == '\r')
                    {
                        if (xuong) Day(); else Them(" ", d.Kieu, Do(" ", f));
                        continue;
                    }
                    bool trang = t[0] == ' ' || t[0] == '\t';
                    if (trang && xuong && dong.Manh.Count == 0 && bt.Dong.Count > 0) continue;   // đầu dòng ngắt mềm: bỏ dấu cách
                    float w = Do(t, f);
                    if (!trang && xuong && dong.Rong + w > rongToiDa && dong.Manh.Count > 0) Day();
                    if (!trang && xuong && w > rongToiDa)
                    {
                        // Một từ dài hơn cả ô: ngắt theo ký tự
                        int i = 0;
                        while (i < t.Length)
                        {
                            int j = i + 1;
                            while (j < t.Length && Do(t[i..(j + 1)], f) + dong.Rong <= rongToiDa) j++;
                            string phan = t[i..j];
                            Them(phan, d.Kieu, Do(phan, f));
                            i = j;
                            if (i < t.Length) Day();
                        }
                        continue;
                    }
                    Them(t, d.Kieu, w);
                }
            }
            if (dong.Manh.Count > 0 || bt.Dong.Count == 0) bt.Dong.Add(dong);
            foreach (var dg in bt.Dong)
            {
                float cao = 0, tren = 0;
                if (dg.Manh.Count == 0) (cao, tren) = SoDoDong(Phong(o.KieuO));
                foreach (var mh in dg.Manh)
                {
                    var (c, t) = SoDoDong(Phong(mh.Kieu));
                    cao = Math.Max(cao, c); tren = Math.Max(tren, t);
                }
                dg.Cao = cao; dg.Tren = tren;
                bt.Cao += cao;
                bt.RongMax = Math.Max(bt.RongMax, dg.Rong);
            }
            return bt;
        }
        private O? LayO(int r, int c) => _o.TryGetValue(Khoa(r, c), out var o) ? o : null;
        private bool CoChu(int r, int c) => _o.TryGetValue(Khoa(r, c), out var o) && o.Chu != null;

        /// <summary>
        /// Vẽ trang thứ chiSo (0..SoTrang-1) lên g. Đơn vị của g phải là point, gốc tọa độ ở góc trên-trái tờ giấy.
        /// </summary>
        public void VeTrang(Graphics g, int chiSo) => VeTrang(new BeMatGdi(g, this), chiSo);
        internal SolidBrush CoChu(Color c) => Co(c);
        internal static StringFormat KieuDoChu => KieuDo;
        // Khóa vẽ: bộ đệm phông/cọ/bút/bố trí chữ dùng chung giữa khung xem (luồng giao diện) và luồng ghi PDF
        private readonly Lock _khoaVe = new();
        private bool _daHuy;
        internal bool DaHuy { get { lock (_khoaVe) return _daHuy; } }
        /// <summary>Vẽ trang lên bề mặt bất kỳ (màn hình / máy in: BeMatGdi; tệp PDF: BeMatPdf). Cùng một hàm => PDF giống hệt bản xem.</summary>
        internal void VeTrang(IBeMatVe g, int chiSo)
        {
            lock (_khoaVe) { if (!_daHuy) VeTrangCore(g, chiSo); }
        }
        private void VeTrangCore(IBeMatVe g, int chiSo)
        {
            if (chiSo < 0 || chiSo >= _trang.Count) return;
            var tr = _trang[chiSo];
            int soCot = tr.CotCuoi - tr.CotDau + 1;
            var x = new float[soCot + 1];
            for (int i = 0; i < soCot; i++) x[i + 1] = x[i] + Rong(tr.CotDau + i);
            var yTheoDong = new Dictionary<int, int>(tr.Dong.Length);   // số dòng -> vị trí trong trang
            var y = new float[tr.Dong.Length + 1];
            for (int i = 0; i < tr.Dong.Length; i++)
            {
                yTheoDong[tr.Dong[i]] = i;
                y[i + 1] = y[i] + Cao(tr.Dong[i]);
            }
            float rongND = x[soCot] * _tyLe, caoND = y[^1] * _tyLe;
            float ox = _leTrai, oy = _leTren;
            if (_giuaNgang) ox += Math.Max(0, (RongGiay - _leTrai - _lePhai - rongND) / 2);
            if (_giuaDoc) oy += Math.Max(0, (CaoGiay - _leTren - _leDuoi - caoND) / 2);
            var trangThai = g.Luu();
            g.DoiGoc(ox, oy);
            g.PhongTo(_tyLe, _tyLe);
            // Khung (point, đã co theo tỷ lệ) của ô (r, c) — ô gộp thì lấy cả vùng gộp phần nằm trên trang này
            RectangleF Khung(int iDong, int iCot, int r, int c)
            {
                if (_gop.TryGetValue(Khoa(r, c), out var gp))
                {
                    int cotCuoi = Math.Min(gp.C2, tr.CotCuoi) - tr.CotDau;
                    int dongCuoi = iDong;
                    while (dongCuoi + 1 < tr.Dong.Length && tr.Dong[dongCuoi + 1] <= gp.R2 && tr.Dong[dongCuoi + 1] == tr.Dong[dongCuoi] + 1) dongCuoi++;
                    return RectangleF.FromLTRB(x[iCot], y[iDong], x[cotCuoi + 1], y[dongCuoi + 1]);
                }
                return RectangleF.FromLTRB(x[iCot], y[iDong], x[iCot + 1], y[iDong + 1]);
            }
            // Ô gộp: chỉ ô đầu vùng (hoặc ô đầu tiên của vùng xuất hiện trên trang) mang nền + chữ
            bool LaODauVung(int r, int c, out bool laGop)
            {
                laGop = _gop.TryGetValue(Khoa(r, c), out var gp);
                if (!laGop) return true;
                int rDau = gp.R1, cDau = Math.Max(gp.C1, tr.CotDau);
                if (!yTheoDong.ContainsKey(rDau))
                {
                    // dòng đầu vùng không có trên trang (vùng gộp vắt qua ngắt trang): dòng đầu tiên của vùng trên trang thay thế
                    rDau = tr.Dong.Where(d => d >= gp.R1 && d <= gp.R2).DefaultIfEmpty(r).First();
                }
                return r == rDau && c == cDau;
            }
            // ---- 1. Nền ----
            for (int i = 0; i < tr.Dong.Length; i++)
            {
                int r = tr.Dong[i];
                if (Cao(r) <= 0) continue;
                for (int j = 0; j < soCot; j++)
                {
                    int c = tr.CotDau + j;
                    var o = LayO(r, c);
                    if (o?.Nen == null || !LaODauVung(r, c, out _)) continue;
                    var k = Khung(i, j, r, c);
                    g.ToNen(o.Nen.Value, k);
                }
            }
            // ---- 2. Chữ ----
            for (int i = 0; i < tr.Dong.Length; i++)
            {
                int r = tr.Dong[i];
                if (Cao(r) <= 0) continue;
                for (int j = 0; j < soCot; j++)
                {
                    int c = tr.CotDau + j;
                    var o = LayO(r, c);
                    if (o?.Chu == null || Rong(c) <= 0 || !LaODauVung(r, c, out bool laGop)) continue;
                    VeChu(g, o, Khung(i, j, r, c), laGop, r, j, tr, x);
                }
            }
            // ---- 3. Viền ----
            for (int i = 0; i < tr.Dong.Length; i++)
            {
                int r = tr.Dong[i];
                for (int j = 0; j < soCot; j++)
                {
                    int c = tr.CotDau + j;
                    var o = LayO(r, c);
                    if (o == null) continue;
                    bool laGop = _gop.TryGetValue(Khoa(r, c), out var gp);
                    float x1 = x[j], x2 = x[j + 1], y1 = y[i], y2 = y[i + 1];
                    if (o.Tren.Co && (!laGop || r == gp.R1)) KeNgang(g, o.Tren, x1, x2, y1);
                    if (o.Duoi.Co && (!laGop || r == gp.R2)) KeNgang(g, o.Duoi, x1, x2, y2);
                    if (o.Trai.Co && (!laGop || c == gp.C1)) KeDoc(g, o.Trai, x1, y1, y2);
                    if (o.Phai.Co && (!laGop || c == gp.C2)) KeDoc(g, o.Phai, x2, y1, y2);
                }
            }
            g.KhoiPhuc(trangThai);
            VeChanTrang(g, chiSo);
        }
        private void VeChu(IBeMatVe g, O o, RectangleF k, bool laGop, int r, int iCot, TrangIn tr, float[] x)
        {
            float thut = o.Thut * 7.5f;
            float rongKhaDung = Math.Max(1f, k.Width - 2 * DemNgang - thut);
            if (o.BoTriDem == null || Math.Abs(o.BoTriRong - (o.XuongDong ? rongKhaDung : 0)) > 0.01f)
            {
                o.BoTriDem = BoTriChu(o, o.XuongDong ? rongKhaDung : 0);
                o.BoTriRong = o.XuongDong ? rongKhaDung : 0;
            }
            var bt = o.BoTriDem;
            var canNgang = o.CanNgang switch
            {
                XLAlignmentHorizontalValues.General => o.LaSo ? XLAlignmentHorizontalValues.Right : XLAlignmentHorizontalValues.Left,
                XLAlignmentHorizontalValues.Justify or XLAlignmentHorizontalValues.Fill => XLAlignmentHorizontalValues.Left,
                XLAlignmentHorizontalValues.CenterContinuous or XLAlignmentHorizontalValues.Distributed => XLAlignmentHorizontalValues.Center,
                _ => o.CanNgang
            };
            float co = 1f;
            if (o.ThuNho && !o.XuongDong && bt.RongMax > rongKhaDung) co = rongKhaDung / bt.RongMax;
            // Vùng được vẽ: chữ không xuống dòng tràn sang ô trống bên cạnh (như Excel), còn lại cắt trong ô
            var vung = k;
            if (!o.XuongDong && !laGop && !o.LaSo && co >= 1f && bt.RongMax > rongKhaDung)
            {
                float thieu = bt.RongMax - rongKhaDung;
                int soCot = tr.CotCuoi - tr.CotDau + 1;
                float trai = vung.Left, phai = vung.Right;
                bool sangPhai = canNgang != XLAlignmentHorizontalValues.Right, sangTrai = canNgang != XLAlignmentHorizontalValues.Left;
                float canPhai = canNgang == XLAlignmentHorizontalValues.Center ? thieu / 2 : thieu;
                for (int j = iCot + 1; sangPhai && j < soCot && phai - k.Right < canPhai; j++)
                {
                    int c = tr.CotDau + j;
                    if (CoChu(r, c) || _gop.ContainsKey(Khoa(r, c))) break;
                    phai = x[j + 1];
                }
                for (int j = iCot - 1; sangTrai && j >= 0 && k.Left - trai < canPhai; j--)
                {
                    int c = tr.CotDau + j;
                    if (CoChu(r, c) || _gop.ContainsKey(Khoa(r, c))) break;
                    trai = x[j];
                }
                vung = RectangleF.FromLTRB(trai, k.Top, phai, k.Bottom);
            }
            float caoChu = bt.Cao * co;
            float y0 = o.CanDoc switch
            {
                XLAlignmentVerticalValues.Top or XLAlignmentVerticalValues.Justify or XLAlignmentVerticalValues.Distributed => k.Top + 1f,
                XLAlignmentVerticalValues.Center => k.Top + (k.Height - caoChu) / 2,
                _ => k.Bottom - caoChu - 1f
            };
            var st = g.Luu();
            g.CatVung(vung);
            float yd = y0;
            foreach (var dong in bt.Dong)
            {
                float rongDong = dong.Rong * co;
                float xd = canNgang switch
                {
                    XLAlignmentHorizontalValues.Center => k.Left + (k.Width - rongDong) / 2,
                    XLAlignmentHorizontalValues.Right => k.Right - DemNgang - thut - rongDong,
                    _ => k.Left + DemNgang + thut
                };
                float chanChu = yd + dong.Tren * co;
                foreach (var mh in dong.Manh)
                {
                    if (string.IsNullOrWhiteSpace(mh.Chu) && (mh.Kieu.Kieu & (FontStyle.Underline | FontStyle.Strikeout)) == 0) continue;
                    var f = Phong(mh.Kieu);
                    var (_, tren) = SoDoDong(f);
                    float px = xd + mh.X * co, py = chanChu - tren * co;
                    if (co < 1f)
                    {
                        var st2 = g.Luu();
                        g.DoiGoc(px, py);
                        g.PhongTo(co, co);
                        g.VietChu(mh.Chu, f, mh.Kieu.Mau, 0, 0);
                        g.KhoiPhuc(st2);
                    }
                    else g.VietChu(mh.Chu, f, mh.Kieu.Mau, px, py);
                }
                yd += dong.Cao * co;
            }
            g.KhoiPhuc(st);
        }
        private Pen But(Vien v)
        {
            var khoa = (v.Kieu, v.Mau);
            if (_but.TryGetValue(khoa, out var p)) return p;
            float w = v.Kieu switch
            {
                XLBorderStyleValues.Hair => 0.25f,
                XLBorderStyleValues.Medium or XLBorderStyleValues.MediumDashed or XLBorderStyleValues.MediumDashDot
                    or XLBorderStyleValues.MediumDashDotDot or XLBorderStyleValues.SlantDashDot => 1.25f,
                XLBorderStyleValues.Thick => 2f,
                _ => 0.6f
            };
            p = new Pen(v.Mau, w);
            p.DashStyle = v.Kieu switch
            {
                XLBorderStyleValues.Dotted or XLBorderStyleValues.Hair => DashStyle.Dot,
                XLBorderStyleValues.Dashed or XLBorderStyleValues.MediumDashed => DashStyle.Dash,
                XLBorderStyleValues.DashDot or XLBorderStyleValues.MediumDashDot or XLBorderStyleValues.SlantDashDot => DashStyle.DashDot,
                XLBorderStyleValues.DashDotDot or XLBorderStyleValues.MediumDashDotDot => DashStyle.DashDotDot,
                _ => DashStyle.Solid
            };
            _but[khoa] = p;
            return p;
        }
        private void KeNgang(IBeMatVe g, Vien v, float x1, float x2, float yv)
        {
            var p = But(v);
            if (v.Kieu == XLBorderStyleValues.Double) { g.KeDuong(p, x1, yv - 0.75f, x2, yv - 0.75f); g.KeDuong(p, x1, yv + 0.75f, x2, yv + 0.75f); }
            else g.KeDuong(p, x1, yv, x2, yv);
        }
        private void KeDoc(IBeMatVe g, Vien v, float xv, float y1, float y2)
        {
            var p = But(v);
            if (v.Kieu == XLBorderStyleValues.Double) { g.KeDuong(p, xv - 0.75f, y1, xv - 0.75f, y2); g.KeDuong(p, xv + 0.75f, y1, xv + 0.75f, y2); }
            else g.KeDuong(p, xv, y1, xv, y2);
        }
        [GeneratedRegex(@"&""[^""]*""|&\d+|&[BIUSEXYKbiusexyk](?:[0-9A-Fa-f]{6})?")]
        private static partial Regex RxMaChan { get; }
        private string ThayMaChan(string s, int chiSo)
        {
            if (string.IsNullOrEmpty(s)) return "";
            s = s.Replace("&&", "\u0001");
            s = RxMaChan.Replace(s, "");
            s = s.Replace("&P", (chiSo + _soTrangDau).ToString()).Replace("&N", (_trang.Count + _soTrangDau - 1).ToString())
                 .Replace("&D", DateTime.Now.ToString("dd/MM/yyyy")).Replace("&T", DateTime.Now.ToString("HH:mm"))
                 .Replace("&A", TenSheet).Replace("&F", TenSheet).Replace("&Z", "").Replace("&G", "");
            return s.Replace("\u0001", "&");
        }
        private void VeChanTrang(IBeMatVe g, int chiSo)
        {
            if (_chanTrai.Length + _chanGiua.Length + _chanPhai.Length == 0) return;
            var f = Phong(new KieuChu("Times New Roman", 11f, FontStyle.Regular, Color.Black));
            float cao = SoDoDong(f).Cao;
            float yv = CaoGiay - _leChan - cao;
            var b = Color.Black;
            string t = ThayMaChan(_chanTrai, chiSo), giua = ThayMaChan(_chanGiua, chiSo), p = ThayMaChan(_chanPhai, chiSo);
            if (t.Length > 0) g.VietChu(t, f, b, _leTrai, yv);
            if (giua.Length > 0) g.VietChu(giua, f, b, (RongGiay - Do(giua, f)) / 2, yv);
            if (p.Length > 0) g.VietChu(p, f, b, RongGiay - _lePhai - Do(p, f), yv);
        }
        public void Dispose()
        {
            lock (_khoaVe) DisposeCore();
        }
        private void DisposeCore()
        {
            _daHuy = true;
            foreach (var f in _phong.Values) f.Dispose();
            foreach (var b in _co.Values) b.Dispose();
            foreach (var p in _but.Values) p.Dispose();
            _phong.Clear(); _co.Clear(); _but.Clear();
            _gDo?.Dispose(); _bmpDo?.Dispose();
            _gDo = null; _bmpDo = null;
        }
    }

    /// <summary>
    /// Các trang của một hoặc NHIỀU tài liệu (sheet) xếp nối tiếp: trình xem/in đi qua chỉ số trang chung 0..SoTrang-1.
    /// Mỗi tài liệu giữ khổ + hướng giấy riêng (vd. danh sách nằm ngang, báo cáo tổng hợp đứng).
    /// </summary>
    internal sealed class BoTrangIn
    {
        internal sealed class TaiLieu
        {
            public string Ten = "";
            public MoHinhTrangIn MoHinh = null!;
            public int TrangDau;   // chỉ số trang chung của trang đầu tài liệu này
        }
        private readonly List<TaiLieu> _ds = new();
        public IReadOnlyList<TaiLieu> DanhSach => _ds;
        public int SoTrang { get; private set; }
        public BoTrangIn() { }
        public BoTrangIn(string ten, MoHinhTrangIn moHinh) { Them(ten, moHinh); }
        /// <summary>Thêm tài liệu vào cuối. Tài liệu không có trang nào vẫn giữ (để ô chọn khổ giấy không rỗng) nhưng không chiếm trang.</summary>
        public void Them(string ten, MoHinhTrangIn moHinh)
        {
            _ds.Add(new TaiLieu { Ten = ten, MoHinh = moHinh, TrangDau = SoTrang });
            SoTrang += moHinh.SoTrang;
        }
        /// <summary>Vị trí (trong danh sách tài liệu) của tài liệu chứa trang chung i; -1 nếu không có tài liệu nào.</summary>
        public int ChiSoTaiLieu(int i)
        {
            if (_ds.Count == 0) return -1;
            int k = 0;
            for (int j = 1; j < _ds.Count; j++)
                if (_ds[j].MoHinh.SoTrang > 0 && _ds[j].TrangDau <= i) k = j;
            return k;
        }
        public TaiLieu? TaiLieuCuaTrang(int i) { int k = ChiSoTaiLieu(i); return k < 0 ? null : _ds[k]; }
        public MoHinhTrangIn? MoHinhCuaTrang(int i) => TaiLieuCuaTrang(i)?.MoHinh;
        public float RongGiay(int i) => MoHinhCuaTrang(i)?.RongGiay ?? 0;
        public float CaoGiay(int i) => MoHinhCuaTrang(i)?.CaoGiay ?? 0;
        public float RongGiayMax => _ds.Count == 0 ? 0 : _ds.Where(t => t.MoHinh.SoTrang > 0).Select(t => t.MoHinh.RongGiay).DefaultIfEmpty(0).Max();
        public float CaoGiayMax => _ds.Count == 0 ? 0 : _ds.Where(t => t.MoHinh.SoTrang > 0).Select(t => t.MoHinh.CaoGiay).DefaultIfEmpty(0).Max();
        /// <summary>Vẽ trang chung i (đơn vị point, gốc góc trên-trái tờ giấy).</summary>
        public void VeTrang(Graphics g, int i)
        {
            var t = TaiLieuCuaTrang(i);
            t?.MoHinh.VeTrang(g, i - t.TrangDau);
        }
        /// <summary>
        /// Ghi mọi trang ra tệp PDF (vector, chữ thật) bằng đúng hàm vẽ của bản xem — không qua máy in, chạy được trên luồng nền.
        /// Ghi vào tệp tạm cạnh tệp đích rồi mới đổi tên: lỗi / hủy giữa chừng không để lại tệp PDF hỏng.
        /// </summary>
        public void XuatPdf(string tep, Action<int>? daXong = null, CancellationToken huy = default, string? tieuDe = null, string? tacGia = null)
        {
            string tam = tep + ".dangghi";
            try
            {
                using (var fs = new FileStream(tam, FileMode.Create, FileAccess.Write, FileShare.None, 1 << 16))
                {
                    var pdf = new GhiPdf(fs) { TieuDe = tieuDe, TacGia = tacGia };
                    for (int i = 0; i < SoTrang; i++)
                    {
                        huy.ThrowIfCancellationRequested();
                        var t = TaiLieuCuaTrang(i);
                        if (t == null) continue;
                        int trong = i - t.TrangDau;
                        pdf.ThemTrang(t.MoHinh.RongGiay, t.MoHinh.CaoGiay, b => t.MoHinh.VeTrang(b, trong));
                        // mô hình bị giải phóng giữa chừng => báo lỗi, không ra tệp có trang trắng
                        if (t.MoHinh.DaHuy) throw new ObjectDisposedException(nameof(MoHinhTrangIn), "Bản xem đã bị đóng trong lúc xuất PDF.");
                        daXong?.Invoke(i + 1);
                    }
                    huy.ThrowIfCancellationRequested();
                    pdf.KetThuc();
                }
                File.Move(tam, tep, overwrite: true);
            }
            finally
            {
                try { if (File.Exists(tam)) File.Delete(tam); } catch { }
            }
        }
    }

    /// <summary>Khung cuộn hiển thị các trang giấy xếp dọc, có bóng đổ; thu phóng bằng Ctrl + lăn chuột. Trang khác khổ/hướng giấy vẫn xếp đúng.</summary>
    internal sealed class KhungXemTrangIn : ScrollableControl
    {
        // TuDong: rộng gần bằng khung (tối đa 100%) nhưng không nhỏ hơn "Vừa trang" => trang dọc không bị bé giữa khoảng trống lớn
        public enum CheDoVua { KhongVua, VuaTrang, VuaRong, TuDong }
        private BoTrangIn? _m;
        private float _zoom = 1f;
        private CheDoVua _vua = CheDoVua.TuDong;
        // Cỡ (px) + vị trí trên (px, tính từ đầu vùng cuộn) của từng trang ở mức thu phóng hiện tại
        private int[] _w = Array.Empty<int>(), _h = Array.Empty<int>(), _y = Array.Empty<int>();
        private int _wMax;
        public event EventHandler? DaDoiHienThi;
        public static readonly Color MauNen = Color.FromArgb(226, 230, 236);
        private int Khe => LogicalToDeviceUnits(18);
        public KhungXemTrangIn()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint
                     | ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
            AutoScroll = true;
            BackColor = MauNen;
            TabStop = true;
        }
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Visible)]
        public BoTrangIn? MoHinh
        {
            get => _m;
            set { _m = value; CapNhatCo(); AutoScrollPosition = Point.Empty; Invalidate(); DaDoiHienThi?.Invoke(this, EventArgs.Empty); }
        }
        public float Zoom => _zoom;
        public CheDoVua Vua => _vua;
        private float HeSo => _zoom * DeviceDpi / 72f;   // px trên 1 point
        private int SoTrang => _m?.SoTrang ?? 0;
        public int TrangHienTai
        {
            get
            {
                int n = Math.Min(SoTrang, _y.Length);
                if (n == 0) return 0;
                int giua = -AutoScrollPosition.Y + ClientSize.Height / 3 + Khe / 2;
                // Trang cuối cùng có mép trên <= điểm dò (tìm nhị phân trên _y tăng dần)
                int lo = 0, hi = n - 1;
                while (lo < hi)
                {
                    int mid = (lo + hi + 1) / 2;
                    if (_y[mid] <= giua) lo = mid; else hi = mid - 1;
                }
                return lo;
            }
        }
        public void DatZoom(float zoom, CheDoVua vua = CheDoVua.KhongVua)
        {
            _vua = vua;
            int trang = TrangHienTai;
            _zoom = Math.Clamp(zoom, 0.1f, 5f);
            CapNhatCo();
            DenTrang(trang);
            Invalidate();
            DaDoiHienThi?.Invoke(this, EventArgs.Empty);
        }
        public void DatVua(CheDoVua vua)
        {
            if (_m == null || _m.SoTrang == 0) { _vua = vua; return; }
            float px1 = DeviceDpi / 72f;
            int rongKhung = ClientSize.Width - 2 * Khe - SystemInformation.VerticalScrollBarWidth;
            int caoKhung = ClientSize.Height - 2 * Khe;
            // Nhiều tài liệu khác khổ: vừa theo trang rộng nhất / cao nhất để trang nào cũng nằm gọn
            float vuaRong = rongKhung / (_m.RongGiayMax * px1);
            float vuaTrang = Math.Min(vuaRong, caoKhung / (_m.CaoGiayMax * px1));
            float z = vua switch
            {
                CheDoVua.VuaRong => vuaRong,
                CheDoVua.TuDong => Math.Max(vuaTrang, Math.Min(vuaRong, 1f)),
                _ => vuaTrang
            };
            DatZoom(z, vua);
        }
        public void DenTrang(int i)
        {
            if (_m == null) return;
            int n = Math.Min(SoTrang, _y.Length);
            i = Math.Clamp(i, 0, Math.Max(0, n - 1));
            AutoScrollPosition = new Point(-AutoScrollPosition.X, n == 0 ? 0 : _y[i] - Khe);
            Invalidate();
            DaDoiHienThi?.Invoke(this, EventArgs.Empty);
        }
        private void CapNhatCo()
        {
            int n = SoTrang;
            if (_m == null || n == 0)
            {
                _w = _h = _y = Array.Empty<int>();
                _wMax = 0;
                AutoScrollMinSize = Size.Empty;
                return;
            }
            float hs = HeSo;
            int khe = Khe;
            _w = new int[n]; _h = new int[n]; _y = new int[n];
            _wMax = 0;
            int y = khe;
            // Tính theo từng tài liệu (mọi trang của một tài liệu cùng khổ) => không phải dò tài liệu cho từng trang
            foreach (var t in _m.DanhSach)
            {
                int w = (int)Math.Round(t.MoHinh.RongGiay * hs), h = (int)Math.Round(t.MoHinh.CaoGiay * hs);
                for (int k = 0; k < t.MoHinh.SoTrang; k++)
                {
                    int i = t.TrangDau + k;
                    _w[i] = w; _h[i] = h; _y[i] = y;
                    y += h + khe;
                }
                if (t.MoHinh.SoTrang > 0) _wMax = Math.Max(_wMax, w);
            }
            AutoScrollMinSize = new Size(_wMax + 2 * khe, y);
        }
        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (_vua != CheDoVua.KhongVua && _m != null && ClientSize.Width > 50 && ClientSize.Height > 50) DatVua(_vua);
        }
        protected override void OnScroll(ScrollEventArgs se)
        {
            base.OnScroll(se);
            Invalidate();
            DaDoiHienThi?.Invoke(this, EventArgs.Empty);
        }
        protected override void OnMouseWheel(MouseEventArgs e)
        {
            if ((ModifierKeys & Keys.Control) != 0)
            {
                DatZoom(_zoom * (e.Delta > 0 ? 1.1f : 1 / 1.1f));
                return;
            }
            base.OnMouseWheel(e);
            Invalidate();
            DaDoiHienThi?.Invoke(this, EventArgs.Empty);
        }
        // Kéo bằng bàn tay: giữ chuột trái rồi kéo lên/xuống (trái/phải) để cuộn trang như cầm tờ giấy
        private bool _dangKeo;
        private Point _diemKeo, _cuonLucKeo;
        private bool CoTheCuon => VScroll || HScroll;
        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            Focus();
            if (e.Button == MouseButtons.Left && CoTheCuon)
            {
                _dangKeo = true;
                _diemKeo = e.Location;
                _cuonLucKeo = new Point(-AutoScrollPosition.X, -AutoScrollPosition.Y);
                Capture = true;
            }
        }
        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (!_dangKeo)
            {
                var con = CoTheCuon ? Cursors.Hand : Cursors.Default;
                if (Cursor != con) Cursor = con;
                return;
            }
            var cu = AutoScrollPosition;
            AutoScrollPosition = new Point(_cuonLucKeo.X - (e.X - _diemKeo.X), _cuonLucKeo.Y - (e.Y - _diemKeo.Y));
            if (AutoScrollPosition != cu)
            {
                Invalidate();
                DaDoiHienThi?.Invoke(this, EventArgs.Empty);
            }
        }
        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (e.Button == MouseButtons.Left && _dangKeo) { _dangKeo = false; Capture = false; }
        }
        protected override void OnMouseCaptureChanged(EventArgs e)
        {
            base.OnMouseCaptureChanged(e);
            if (!Capture) _dangKeo = false;
        }
        protected override bool IsInputKey(Keys keyData)
            => (keyData & Keys.KeyCode) is Keys.Up or Keys.Down or Keys.Left or Keys.Right or Keys.PageUp or Keys.PageDown or Keys.Home or Keys.End
               || base.IsInputKey(keyData);
        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            int buoc = LogicalToDeviceUnits(40);
            var p = new Point(-AutoScrollPosition.X, -AutoScrollPosition.Y);
            switch (e.KeyCode)
            {
                case Keys.Down: p.Y += buoc; break;
                case Keys.Up: p.Y -= buoc; break;
                case Keys.Right: p.X += buoc; break;
                case Keys.Left: p.X -= buoc; break;
                case Keys.PageDown: DenTrang(TrangHienTai + 1); return;
                case Keys.PageUp: DenTrang(TrangHienTai - 1); return;
                case Keys.Home: DenTrang(0); return;
                case Keys.End: DenTrang(int.MaxValue); return;
                default: return;
            }
            AutoScrollPosition = p;
            Invalidate();
            DaDoiHienThi?.Invoke(this, EventArgs.Empty);
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(MauNen);
            int n = Math.Min(SoTrang, _y.Length);
            if (_m == null || n == 0) return;
            int khe = Khe;
            float hs = HeSo;
            // Trang đầu có thể chạm vùng nhìn: trang cuối có mép trên <= đỉnh vùng nhìn
            int dinh = -AutoScrollPosition.Y, dau = 0, hi = n - 1;
            while (dau < hi)
            {
                int mid = (dau + hi + 1) / 2;
                if (_y[mid] <= dinh) dau = mid; else hi = mid - 1;
            }
            using var bong = new SolidBrush(Color.FromArgb(40, 15, 23, 42));
            using var vien = new Pen(Color.FromArgb(203, 213, 225));
            for (int i = dau; i < n; i++)
            {
                int y0 = _y[i] + AutoScrollPosition.Y;
                if (y0 > ClientSize.Height) break;
                // Căn giữa theo khung; trang hẹp hơn trang rộng nhất thì căn giữa trong cột trang rộng nhất
                int x0 = Math.Max(khe + (_wMax - _w[i]) / 2, (ClientSize.Width - _w[i]) / 2) + AutoScrollPosition.X;
                var trang = new Rectangle(x0, y0, _w[i], _h[i]);
                if (!trang.IntersectsWith(e.ClipRectangle) && !Rectangle.Inflate(trang, 6, 6).IntersectsWith(e.ClipRectangle)) continue;
                g.FillRectangle(bong, trang.X + 3, trang.Y + 4, trang.Width, trang.Height);
                g.FillRectangle(Brushes.White, trang);
                var st = g.Save();
                g.SetClip(trang);
                g.TranslateTransform(trang.X, trang.Y);
                g.ScaleTransform(hs, hs);
                g.SmoothingMode = SmoothingMode.None;
                g.PixelOffsetMode = PixelOffsetMode.Half;
                g.TextRenderingHint = TextRenderingHint.AntiAlias;
                try { _m.VeTrang(g, i); }
                catch (Exception ex) { System.Diagnostics.Debug.WriteLine("[KhungXemTrangIn] " + ex.Message); }
                g.Restore(st);
                g.DrawRectangle(vien, trang.X, trang.Y, trang.Width - 1, trang.Height - 1);
            }
        }
    }
    /// <summary>
    /// Kho bản xem trước khi in DỰNG SẴN: dựng ở luồng nền (ưu tiên thấp) khi Trang chủ vừa có dữ liệu / người dùng mở ô "Xem tệp",
    /// giữ lại theo chữ ký dữ liệu => bấm "Xem" là mở ngay. Dữ liệu đổi (CSDL, tệp mẫu, chế độ, ngày) thì chữ ký đổi => dựng lại.
    /// Cùng loại thì dựng LẦN LƯỢT (Trình ký ghi số BCH vào biến tĩnh); Trình ký và Tất cả chạy song song để bấm loại này không phải chờ loại kia. Không tạo tệp nào.
    /// </summary>
    internal static class KhoXemTruocKhiIn
    {
        internal sealed class KetQua
        {
            public readonly Dictionary<string, MoHinhTrangIn> TheoSheet = new(StringComparer.OrdinalIgnoreCase);
            public string? ThongBao;   // Trình ký: lý do không có dữ liệu
        }
        private sealed class Viec
        {
            public string Khoa = "";
            public Task<KetQua> Task = null!;
            public volatile Thread? Luong;
        }
        private static readonly Lock _khoa = new();
        private static readonly SemaphoreSlim _lanLuotTrinhKy = new(1, 1), _lanLuotTatCa = new(1, 1);
        private static Viec? _trinhKy, _tatCa;

        /// <summary>Bản xem (đã dựng hoặc đang dựng) đúng với dữ liệu hiện tại; chưa có thì bắt đầu dựng. nguoiDungCho: nâng ưu tiên.</summary>
        public static Task<KetQua> Lay(bool trinhKy, bool nguoiDungCho)
        {
            string khoa = TinhKhoa(trinhKy);
            lock (_khoa)
            {
                if (nguoiDungCho) { NangUuTien(_trinhKy); NangUuTien(_tatCa); }
                var v = trinhKy ? _trinhKy : _tatCa;
                if (v != null && v.Khoa == khoa && !v.Task.IsFaulted && !v.Task.IsCanceled) return v.Task;
                var moi = new Viec { Khoa = khoa };
                moi.Task = System.Threading.Tasks.Task.Run(() => Dung(moi, trinhKy, nguoiDungCho));
                if (trinhKy) _trinhKy = moi; else _tatCa = moi;   // bản cũ bỏ lại cho GC (có thể đang hiện trên trình xem)
                return moi.Task;
            }
        }
        /// <summary>Dựng sẵn ở nền nếu chưa có bản đúng dữ liệu hiện tại (không chờ, lỗi bỏ qua - lúc bấm Xem sẽ dựng lại và báo lỗi).</summary>
        public static void DungSan(bool trinhKy)
        {
            try { _ = Lay(trinhKy, nguoiDungCho: false).ContinueWith(t => _ = t.Exception, TaskContinuationOptions.OnlyOnFaulted); }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine("[KhoXemTruocKhiIn] " + ex.Message); }
        }
        private static string TinhKhoa(bool trinhKy)
        {
            string mau = "";
            try
            {
                var fi = new FileInfo(Module_DanduongGPS.DuongDanCSDL4ex ?? "");
                if (fi.Exists) mau = fi.Length + ":" + fi.LastWriteTimeUtc.Ticks;
            }
            catch { }
            bool tanBinh = Module_TaiKhoan.LayPhienBanPhanMem()?.LaCheDoTanBinh() == true;
            return string.Join("|", trinhKy ? "TK" : "TC", Module_ChuKyCSDL.Lay(), mau, tanBinh, Module_HeThong.IsCheDoXetThiDuaNam(), DateTime.Today.Ticks);
        }
        private static void NangUuTien(Viec? v)
        {
            try { var l = v?.Luong; if (l != null && l.IsAlive) l.Priority = ThreadPriority.Normal; } catch { }
        }
        private static KetQua Dung(Viec v, bool trinhKy, bool uuTien)
        {
            var lanLuot = trinhKy ? _lanLuotTrinhKy : _lanLuotTatCa;
            lanLuot.Wait();
            var luong = Thread.CurrentThread;
            var uuTienCu = luong.Priority;
            try
            {
                v.Luong = luong;
                if (!uuTien) luong.Priority = ThreadPriority.BelowNormal;   // dựng sẵn: không giành CPU với giao diện
                using var _do = Module_DoHieuNang.Khoang("Dựng bản xem trước khi in " + (trinhKy ? "Trình ký" : "Tất cả"));
                var kq = new KetQua();
                void Chup(XLWorkbook wb)
                {
                    foreach (var ws in wb.Worksheets)
                    {
                        if (ws.Visibility != XLWorksheetVisibility.Visible) continue;
                        if (trinhKy && !ws.Name.Equals("DE XUAT", StringComparison.OrdinalIgnoreCase)) continue;
                        kq.TheoSheet[ws.Name] = MoHinhTrangIn.LayHoacDung(ws);   // sheet danh sách: mô hình đã dựng khi giữ chân bảng cùng trang
                    }
                }
                if (trinhKy) kq.ThongBao = Module_XuatPhanLoai.XemTrinhKyTrongRam(Chup);
                else Module_XuatPhanLoai.XemTatCaTrongRam(Chup);
                Module_ExcelAnToan.LamNongLuu();   // 1 lần/phiên: biên dịch sẵn đường lưu tệp cho lần bấm Xuất đầu tiên
                return kq;
            }
            finally
            {
                v.Luong = null;
                try { luong.Priority = uuTienCu; } catch { }
                lanLuot.Release();
            }
        }
    }    // ======================= BỀ MẶT VẼ DÙNG CHUNG (màn hình / máy in / PDF) =======================
    /// <summary>Các thao tác vẽ mà MoHinhTrangIn.VeTrang dùng. Đơn vị point, gốc góc trên-trái tờ giấy, trục y hướng xuống.</summary>
    internal interface IBeMatVe
    {
        object Luu();
        void KhoiPhuc(object trangThai);
        void DoiGoc(float dx, float dy);
        void PhongTo(float sx, float sy);
        void CatVung(RectangleF vung);
        void ToNen(Color mau, RectangleF vung);
        void KeDuong(Pen but, float x1, float y1, float x2, float y2);
        /// <summary>(x, y): góc trên-trái hộp chữ, như Graphics.DrawString với StringFormat KieuDo (GenericTypographic).</summary>
        void VietChu(string chu, Font phong, Color mau, float x, float y);
    }
    /// <summary>Vẽ bằng GDI+ (khung xem trước, máy in) — đúng các lệnh trước khi tách bề mặt.</summary>
    internal sealed class BeMatGdi : IBeMatVe
    {
        private readonly Graphics _g;
        private readonly MoHinhTrangIn _m;
        public BeMatGdi(Graphics g, MoHinhTrangIn m) { _g = g; _m = m; }
        public object Luu() => _g.Save();
        public void KhoiPhuc(object trangThai) => _g.Restore((GraphicsState)trangThai);
        public void DoiGoc(float dx, float dy) => _g.TranslateTransform(dx, dy);
        public void PhongTo(float sx, float sy) => _g.ScaleTransform(sx, sy);
        public void CatVung(RectangleF vung) => _g.IntersectClip(vung);
        public void ToNen(Color mau, RectangleF vung) => _g.FillRectangle(_m.CoChu(mau), vung);
        public void KeDuong(Pen but, float x1, float y1, float x2, float y2) => _g.DrawLine(but, x1, y1, x2, y2);
        public void VietChu(string chu, Font phong, Color mau, float x, float y) => _g.DrawString(chu, phong, _m.CoChu(mau), x, y, MoHinhTrangIn.KieuDoChu);
    }

    // ======================= GHI TỆP PDF (C# thuần, không thư viện ngoài) =======================
    /// <summary>
    /// Ghi tệp PDF vector từ các trang vẽ qua IBeMatVe: chữ thật (tìm kiếm / chép được), phông TrueType lấy từ thư mục Fonts của
    /// Windows và chỉ nhúng hình các ký tự đã dùng. Phông không đọc được (không có tệp .ttf, thiếu ký tự) => chữ vẽ thành đường viền
    /// (GraphicsPath), vẫn đúng hình. Ghi tuần tự xuống luồng: mỗi trang ghi xong là thả khỏi RAM, phông ghi ở cuối tệp.
    /// </summary>
    internal sealed class GhiPdf
    {
        internal static readonly System.Globalization.CultureInfo IC = System.Globalization.CultureInfo.InvariantCulture;
        private readonly Stream _ra;
        private long _daGhi;
        private readonly List<long> _viTri = new() { 0, 0, 0 };   // [số đối tượng] = vị trí byte; 1 = Catalog, 2 = Pages
        private readonly List<int> _cacTrang = new();
        private readonly Dictionary<string, PhongPdf?> _phong = new(StringComparer.OrdinalIgnoreCase);
        public GhiPdf(Stream ra)
        {
            _ra = ra;
            Ghi(new byte[] { (byte)'%', (byte)'P', (byte)'D', (byte)'F', (byte)'-', (byte)'1', (byte)'.', (byte)'7', 10, (byte)'%', 0xE2, 0xE3, 0xCF, 0xD3, 10 });
        }
        public int SoTrang => _cacTrang.Count;
        /// <summary>Tên tài liệu (thanh tiêu đề trình đọc PDF). Đặt trước KetThuc.</summary>
        public string? TieuDe { get; set; }
        public string? TacGia { get; set; }
        internal static string S(float v) => float.IsFinite(v) ? Math.Round(v, 3).ToString("0.###", IC) : "0";   // NaN/vô cực làm hỏng tệp PDF
        private void Ghi(byte[] b) { _ra.Write(b, 0, b.Length); _daGhi += b.Length; }
        private void GhiChu(string s) => Ghi(Encoding.ASCII.GetBytes(s));
        private int CapSo() { _viTri.Add(0); return _viTri.Count - 1; }
        private void MoDoiTuong(int so) { _viTri[so] = _daGhi; GhiChu($"{so} 0 obj\n"); }
        private void GhiLuong(int so, byte[] duLieu, string themTuDien = "")
        {
            var nen = NenZlib(duLieu);
            MoDoiTuong(so);
            GhiChu($"<< /Length {nen.Length} /Filter /FlateDecode{themTuDien} >>\nstream\n");
            Ghi(nen);
            GhiChu("\nendstream\nendobj\n");
        }
        private static byte[] NenZlib(byte[] b)
        {
            using var ms = new MemoryStream();
            using (var z = new System.IO.Compression.ZLibStream(ms, System.IO.Compression.CompressionLevel.Optimal, leaveOpen: true)) z.Write(b, 0, b.Length);
            return ms.ToArray();
        }
        /// <summary>Thêm một trang rong x cao (point); ve vẽ nội dung lên bề mặt PDF.</summary>
        public void ThemTrang(float rong, float cao, Action<IBeMatVe> ve)
        {
            var bm = new BeMatPdf(this, cao);
            ve(bm);
            var noiDung = bm.KetThuc();
            int soND = CapSo();
            GhiLuong(soND, noiDung);
            int soTrang = CapSo();
            MoDoiTuong(soTrang);
            string phong = string.Join(" ", bm.PhongDaDung.Select(p => $"/{p.TenTaiNguyen} {p.So} 0 R"));
            GhiChu($"<< /Type /Page /Parent 2 0 R /MediaBox [0 0 {S(rong)} {S(cao)}] /Resources << /Font << {phong} >> >> /Contents {soND} 0 R >>\nendobj\n");
            _cacTrang.Add(soTrang);
        }
        /// <summary>Phông PDF cho phông GDI+ (theo tệp .ttf thật); null = không dùng được, chữ sẽ vẽ thành đường viền.</summary>
        internal PhongPdf? LayPhong(Font f)
        {
            string? tep = ChiMucPhong.Tim(f.FontFamily.Name, f.Bold, f.Italic);
            if (tep == null) return null;
            if (_phong.TryGetValue(tep, out var p)) return p;
            PhongTtf? ttf = null;
            try { ttf = PhongTtf.Doc(tep); } catch { }
            p = ttf == null ? null : new PhongPdf(ttf, CapSo(), "F" + (_phong.Count + 1));
            _phong[tep] = p;
            return p;
        }
        /// <summary>Ghi phông, cây trang, mục lục đối tượng. Gọi 1 lần sau trang cuối.</summary>
        public void KetThuc()
        {
            foreach (var p in _phong.Values) if (p != null) GhiPhong(p);
            MoDoiTuong(2);
            GhiChu($"<< /Type /Pages /Count {_cacTrang.Count} /Kids [{string.Join(" ", _cacTrang.Select(t => t + " 0 R"))}] >>\nendobj\n");
            MoDoiTuong(1);
            GhiChu("<< /Type /Catalog /Pages 2 0 R" + (string.IsNullOrWhiteSpace(TieuDe) ? "" : " /ViewerPreferences << /DisplayDocTitle true >>") + " >>\nendobj\n");
            int soInfo = CapSo();
            MoDoiTuong(soInfo);
            GhiChu($"<< /Producer {ChuoiHex("PhanMemThiDua2026")} /CreationDate (D:{DateTime.Now.ToString("yyyyMMddHHmmss", IC)})" +
                   (string.IsNullOrWhiteSpace(TieuDe) ? "" : $" /Title {ChuoiHex(TieuDe!)}") +
                   (string.IsNullOrWhiteSpace(TacGia) ? "" : $" /Author {ChuoiHex(TacGia!)}") + " >>\nendobj\n");
            long xref = _daGhi;
            var sb = new StringBuilder();
            sb.Append("xref\n0 ").Append(_viTri.Count).Append("\n0000000000 65535 f \n");
            for (int i = 1; i < _viTri.Count; i++) sb.Append(_viTri[i].ToString("D10", IC)).Append(" 00000 n \n");
            sb.Append("trailer\n<< /Size ").Append(_viTri.Count).Append(" /Root 1 0 R /Info ").Append(soInfo).Append(" 0 R >>\nstartxref\n").Append(xref).Append("\n%%EOF\n");
            GhiChu(sb.ToString());
            _ra.Flush();
        }
        private void GhiPhong(PhongPdf p)
        {
            var t = p.Ttf;
            string ten = TaoNhan(p.So) + "+" + t.TenPs;
            int soCid = CapSo(), soMoTa = CapSo(), soTep = CapSo(), soMa = CapSo();
            var dung = p.GlyphDaDung.OrderBy(g => g).ToList();
            // Bề rộng ký tự (đơn vị 1/1000 em) chỉ cho các ký tự đã dùng
            var w = new StringBuilder();
            foreach (var g in dung) w.Append(g).Append(" [").Append(Math.Round(t.BeRong(g) * 1000.0 / t.DonViEm).ToString(IC)).Append("] ");
            float k = 1000f / t.DonViEm;
            MoDoiTuong(p.So);
            GhiChu($"<< /Type /Font /Subtype /Type0 /BaseFont /{ten} /Encoding /Identity-H /DescendantFonts [{soCid} 0 R] /ToUnicode {soMa} 0 R >>\nendobj\n");
            MoDoiTuong(soCid);
            GhiChu($"<< /Type /Font /Subtype /CIDFontType2 /BaseFont /{ten} /CIDSystemInfo << /Registry (Adobe) /Ordering (Identity) /Supplement 0 >> " +
                   $"/FontDescriptor {soMoTa} 0 R /CIDToGIDMap /Identity /DW 1000 /W [{w}] >>\nendobj\n");
            int co = 32 | (t.Nghieng ? 64 : 0);
            MoDoiTuong(soMoTa);
            GhiChu($"<< /Type /FontDescriptor /FontName /{ten} /Flags {co} /FontBBox [{S(t.XMin * k)} {S(t.YMin * k)} {S(t.XMax * k)} {S(t.YMax * k)}] " +
                   $"/ItalicAngle {S(t.GocNghieng)} /Ascent {S(t.Ascent * k)} /Descent {S(t.Descent * k)} /CapHeight {S(t.CapHeight * k)} /StemV {(t.Dam ? 120 : 80)} " +
                   $"/FontFile2 {soTep} 0 R >>\nendobj\n");
            byte[] tepCon;
            try { tepCon = t.TaoBanRutGon(p.GlyphDaDung); }
            catch (Exception ex) when (ex is IndexOutOfRangeException or ArgumentException or KeyNotFoundException or InvalidOperationException)
            {
                tepCon = t.DuLieuGoc;   // tệp phông cấu trúc lạ: nhúng nguyên tệp (to hơn nhưng vẫn đúng)
            }
            GhiLuong(soTep, tepCon, $" /Length1 {tepCon.Length}");
            // Bảng ánh xạ hình ký tự -> chữ (để tìm kiếm / chép chữ trong PDF)
            var cm = new StringBuilder();
            cm.Append("/CIDInit /ProcSet findresource begin\n12 dict begin\nbegincmap\n/CIDSystemInfo << /Registry (Adobe) /Ordering (UCS) /Supplement 0 >> def\n")
              .Append("/CMapName /Adobe-Identity-UCS def\n/CMapType 2 def\n1 begincodespacerange\n<0000> <FFFF>\nendcodespacerange\n");
            var ma = dung.Where(p.ChuCuaGlyph.ContainsKey).ToList();
            for (int i = 0; i < ma.Count; i += 100)
            {
                var khoi = ma.Skip(i).Take(100).ToList();
                cm.Append(khoi.Count).Append(" beginbfchar\n");
                foreach (var g in khoi)
                {
                    cm.Append('<').Append(g.ToString("X4")).Append("> <");
                    foreach (char ch in p.ChuCuaGlyph[g]) cm.Append(((int)ch).ToString("X4"));
                    cm.Append(">\n");
                }
                cm.Append("endbfchar\n");
            }
            cm.Append("endcmap\nCMapName currentdict /CMap defineresource pop\nend\nend\n");
            GhiLuong(soMa, Encoding.ASCII.GetBytes(cm.ToString()));
        }
        /// <summary>Chuỗi PDF dạng hex UTF-16BE có BOM: đúng tiếng Việt, không phải thoát ký tự ( ) \.</summary>
        private static string ChuoiHex(string s)
        {
            var sb = new StringBuilder("<FEFF", 6 + s.Length * 4);
            foreach (char c in s) sb.Append(((int)c).ToString("X4"));
            return sb.Append('>').ToString();
        }
        private static string TaoNhan(int so)
        {
            var c = new char[6];
            uint h = (uint)so * 2654435761u;
            for (int i = 0; i < 6; i++) { c[i] = (char)('A' + h % 26); h /= 26; }
            return new string(c);
        }
    }
    /// <summary>Một phông đã dùng trong tệp PDF: số đối tượng, tên tài nguyên, các ký tự đã dùng.</summary>
    internal sealed class PhongPdf
    {
        public readonly PhongTtf Ttf;
        public readonly int So;
        public readonly string TenTaiNguyen;
        public readonly HashSet<ushort> GlyphDaDung = new() { 0 };
        public readonly Dictionary<ushort, string> ChuCuaGlyph = new();
        public PhongPdf(PhongTtf ttf, int so, string ten) { Ttf = ttf; So = so; TenTaiNguyen = ten; }
    }
    /// <summary>Bề mặt vẽ ghi lệnh PDF của một trang. Trục y lật một lần ở đầu trang để dùng chung tọa độ với GDI+.</summary>
    internal sealed class BeMatPdf : IBeMatVe
    {
        private readonly GhiPdf _pdf;
        private readonly StringBuilder _l = new(64 * 1024);
        private int _sau;   // độ sâu q/Q
        public readonly List<PhongPdf> PhongDaDung = new();
        private static string S(float v) => GhiPdf.S(v);
        public BeMatPdf(GhiPdf pdf, float caoTrang)
        {
            _pdf = pdf;
            _l.Append("1 0 0 -1 0 ").Append(S(caoTrang)).Append(" cm\n");
        }
        public byte[] KetThuc()
        {
            while (_sau > 0) { _l.Append("Q\n"); _sau--; }
            return Encoding.ASCII.GetBytes(_l.ToString());
        }
        public object Luu() { _l.Append("q\n"); return ++_sau; }
        public void KhoiPhuc(object trangThai)
        {
            int ve = (int)trangThai - 1;
            while (_sau > ve && _sau > 0) { _l.Append("Q\n"); _sau--; }
        }
        public void DoiGoc(float dx, float dy) => _l.Append("1 0 0 1 ").Append(S(dx)).Append(' ').Append(S(dy)).Append(" cm\n");
        public void PhongTo(float sx, float sy) => _l.Append(S(sx)).Append(" 0 0 ").Append(S(sy)).Append(" 0 0 cm\n");
        public void CatVung(RectangleF v) => _l.Append(S(v.X)).Append(' ').Append(S(v.Y)).Append(' ').Append(S(v.Width)).Append(' ').Append(S(v.Height)).Append(" re W n\n");
        private void Mau(Color c, string lenh) => _l.Append(S(c.R / 255f)).Append(' ').Append(S(c.G / 255f)).Append(' ').Append(S(c.B / 255f)).Append(' ').Append(lenh).Append('\n');
        public void ToNen(Color mau, RectangleF v)
        {
            if (mau.A == 0) return;   // màu trong suốt: GDI+ không vẽ gì, PDF không có alpha => bỏ (tránh ô đen)
            Mau(mau, "rg");
            _l.Append(S(v.X)).Append(' ').Append(S(v.Y)).Append(' ').Append(S(v.Width)).Append(' ').Append(S(v.Height)).Append(" re f\n");
        }
        public void KeDuong(Pen p, float x1, float y1, float x2, float y2)
        {
            if (p.Color.A == 0) return;
            float w = Math.Max(0.1f, p.Width);   // nét 0 + mảng nét đứt toàn số 0 là lỗi cú pháp PDF
            Mau(p.Color, "RG");
            float[] net = p.DashStyle switch
            {
                DashStyle.Dot => new[] { 1f, 1f },
                DashStyle.Dash => new[] { 3f, 1f },
                DashStyle.DashDot => new[] { 3f, 1f, 1f, 1f },
                DashStyle.DashDotDot => new[] { 3f, 1f, 1f, 1f, 1f, 1f },
                _ => Array.Empty<float>()
            };
            _l.Append(S(w)).Append(" w [").Append(string.Join(" ", net.Select(d => S(d * w)))).Append("] 0 d ")
              .Append(S(x1)).Append(' ').Append(S(y1)).Append(" m ").Append(S(x2)).Append(' ').Append(S(y2)).Append(" l S\n");
        }
        public void VietChu(string chu, Font f, Color mau, float x, float y)
        {
            if (string.IsNullOrEmpty(chu) || mau.A == 0) return;
            try { chu = chu.Normalize(NormalizationForm.FormC); } catch (ArgumentException) { }   // chuỗi có ký tự hỏng: giữ nguyên
            var ff = f.FontFamily;
            float em = ff.GetEmHeight(f.Style);
            float chan = y + f.Size * ff.GetCellAscent(f.Style) / em;   // đường chân chữ (như GDI+ với GenericTypographic)
            var p = _pdf.LayPhong(f);
            ushort[]? glyph = p?.Ttf.LayGlyph(chu);
            Mau(mau, "rg");
            float rong = 0;
            if (p != null && glyph != null)
            {
                if (!PhongDaDung.Contains(p)) PhongDaDung.Add(p);
                var hex = new StringBuilder(glyph.Length * 4);
                int iChu = 0;
                foreach (var g in glyph)
                {
                    p.GlyphDaDung.Add(g);
                    int dai = iChu + 1 < chu.Length && char.IsHighSurrogate(chu[iChu]) ? 2 : 1;
                    if (iChu < chu.Length && !p.ChuCuaGlyph.ContainsKey(g)) p.ChuCuaGlyph[g] = chu.Substring(iChu, dai);
                    iChu += dai;
                    hex.Append(g.ToString("X4"));
                    rong += p.Ttf.BeRong(g) * f.Size / p.Ttf.DonViEm;
                }
                _l.Append("BT /").Append(p.TenTaiNguyen).Append(' ').Append(S(f.Size)).Append(" Tf 1 0 0 -1 ").Append(S(x)).Append(' ').Append(S(chan))
                  .Append(" Tm <").Append(hex).Append("> Tj ET\n");
            }
            else
            {
                // Không nhúng được phông: vẽ chữ thành đường viền (đúng hình, không chép được chữ)
                using var gp = new GraphicsPath();
                var kieu = f.Style & (FontStyle.Bold | FontStyle.Italic);   // gạch chân/ngang tự kẻ ở dưới
                try { gp.AddString(chu, ff, (int)kieu, f.Size, new PointF(x, y), MoHinhTrangIn.KieuDoChu); }
                catch (ArgumentException)
                {
                    try { gp.Reset(); gp.AddString(chu, ff, (int)FontStyle.Regular, f.Size, new PointF(x, y), MoHinhTrangIn.KieuDoChu); }
                    catch (ArgumentException) { gp.Reset(); }
                }
                var diem = gp.PathPoints;
                var loai = gp.PathTypes;
                for (int i = 0; i < diem.Length; i++)
                {
                    int t = loai[i] & 0x07;
                    if (t == 0) _l.Append(S(diem[i].X)).Append(' ').Append(S(diem[i].Y)).Append(" m ");
                    else if (t == 1) _l.Append(S(diem[i].X)).Append(' ').Append(S(diem[i].Y)).Append(" l ");
                    else if (t == 3 && i + 2 < diem.Length)
                    {
                        for (int j = 0; j < 3; j++) _l.Append(S(diem[i + j].X)).Append(' ').Append(S(diem[i + j].Y)).Append(' ');
                        _l.Append("c ");
                        i += 2;
                    }
                    if ((loai[i] & 0x80) != 0) _l.Append("h ");
                }
                if (diem.Length > 0) { _l.Append("f*\n"); rong = gp.GetBounds().Right - x; }
            }
            // Gạch chân / gạch ngang (rich text, vd. "TỔ CHÍNH TRỊ")
            if ((f.Style & (FontStyle.Underline | FontStyle.Strikeout)) != 0 && rong > 0)
            {
                float day = Math.Max(0.4f, f.Size * (p?.Ttf.DayGachChan ?? 0.05f));
                void Gach(float yv)
                {
                    Mau(mau, "RG");
                    _l.Append(S(day)).Append(" w [] 0 d ").Append(S(x)).Append(' ').Append(S(yv)).Append(" m ").Append(S(x + rong)).Append(' ').Append(S(yv)).Append(" l S\n");
                }
                if (f.Underline) Gach(chan + f.Size * (p?.Ttf.ViTriGachChan ?? 0.1f));
                if (f.Strikeout) Gach(chan - f.Size * (p?.Ttf.ViTriGachNgang ?? 0.3f));
            }
        }
    }
    /// <summary>Tìm tệp .ttf trong thư mục Fonts của Windows (và phông cài riêng cho người dùng) theo tên họ phông + đậm/nghiêng.</summary>
    internal static class ChiMucPhong
    {
        private static readonly Lock _khoa = new();
        private static Dictionary<(string, bool, bool), string>? _bang;
        public static string? Tim(string ho, bool dam, bool nghieng)
            => Bang().TryGetValue((ho.ToLowerInvariant(), dam, nghieng), out var tep) ? tep : null;
        private static Dictionary<(string, bool, bool), string> Bang()
        {
            lock (_khoa)
            {
                if (_bang != null) return _bang;
                var b = new Dictionary<(string, bool, bool), string>();
                var cacThuMuc = new[]
                {
                    Environment.GetFolderPath(Environment.SpecialFolder.Fonts),
                    Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Microsoft", "Windows", "Fonts")
                };
                foreach (var tm in cacThuMuc)
                {
                    if (string.IsNullOrEmpty(tm) || !Directory.Exists(tm)) continue;
                    foreach (var tep in Directory.EnumerateFiles(tm, "*.ttf"))
                    {
                        try
                        {
                            var tt = PhongTtf.DocTen(tep);
                            if (tt != null) b.TryAdd((tt.Value.Ho.ToLowerInvariant(), tt.Value.Dam, tt.Value.Nghieng), tep);
                        }
                        catch { }
                    }
                }
                return _bang = b;
            }
        }
    }
    /// <summary>Đọc tệp phông TrueType (chỉ phông có bảng glyf): bảng mã ký tự, bề rộng, số đo, và rút gọn hình ký tự không dùng.</summary>
    internal sealed class PhongTtf
    {
        private byte[] _d = Array.Empty<byte>();
        private readonly Dictionary<string, (int Vt, int Dai)> _bang = new();
        private readonly Dictionary<int, ushort> _ma = new();
        private ushort[] _rong = Array.Empty<ushort>();
        private int _soGlyph, _locaDai;
        public int DonViEm { get; private set; } = 1000;
        public short XMin, YMin, XMax, YMax, Ascent, Descent, CapHeight;
        public float GocNghieng, ViTriGachChan = 0.1f, ViTriGachNgang = 0.3f, DayGachChan = 0.05f;
        public bool Dam, Nghieng;
        public string TenPs = "Font";
        internal byte[] DuLieuGoc => _d;
        private int U16(int i) => (_d[i] << 8) | _d[i + 1];
        private short S16(int i) => (short)U16(i);
        private uint U32(int i) => (uint)((_d[i] << 24) | (_d[i + 1] << 16) | (_d[i + 2] << 8) | _d[i + 3]);
        private bool DocMucLuc()
        {
            if (_d.Length < 12) return false;
            uint ver = U32(0);
            if (ver != 0x00010000 && ver != 0x74727565) return false;   // chỉ TrueType (không CFF/OTTO, không .ttc)
            int n = U16(4);
            for (int i = 0; i < n; i++)
            {
                int r = 12 + 16 * i;
                string tag = Encoding.ASCII.GetString(_d, r, 4);
                _bang[tag] = ((int)U32(r + 8), (int)U32(r + 12));
            }
            foreach (var tag in new[] { "glyf", "loca", "head", "hhea", "hmtx", "maxp", "cmap" })
                if (!_bang.TryGetValue(tag, out var v) || v.Vt < 0 || v.Vt + v.Dai > _d.Length) return false;
            return true;
        }
        /// <summary>
        /// Chỉ đọc tên họ + đậm/nghiêng (lập chỉ mục phông): đọc mục lục bảng rồi chỉ các bảng name/head/OS2,
        /// không đọc trọn tệp (máy cài hàng trăm phông vẫn nhanh). Đậm/nghiêng lấy từ OS/2 fsSelection như Windows, thiếu thì head.macStyle.
        /// </summary>
        public static (string Ho, bool Dam, bool Nghieng)? DocTen(string tep)
        {
            using var fs = new FileStream(tep, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete, 4096, FileOptions.RandomAccess);
            long dai = fs.Length;
            if (dai < 12 || dai > int.MaxValue) return null;
            byte[] Doc(long vt, int n)
            {
                if (vt < 0 || n < 0 || vt + n > dai) throw new InvalidDataException();
                var b = new byte[n];
                fs.Position = vt;
                fs.ReadExactly(b, 0, n);
                return b;
            }
            var dau = Doc(0, 12);
            uint ver = (uint)((dau[0] << 24) | (dau[1] << 16) | (dau[2] << 8) | dau[3]);
            if (ver != 0x00010000 && ver != 0x74727565) return null;
            int soBang = (dau[4] << 8) | dau[5];
            if (soBang <= 0 || soBang > 200) return null;
            var mucLuc = Doc(12, 16 * soBang);
            (long Vt, int Dai) Tim(string tag)
            {
                for (int i = 0; i < soBang; i++)
                {
                    int r = 16 * i;
                    if (mucLuc[r] == tag[0] && mucLuc[r + 1] == tag[1] && mucLuc[r + 2] == tag[2] && mucLuc[r + 3] == tag[3])
                        return ((uint)((mucLuc[r + 8] << 24) | (mucLuc[r + 9] << 16) | (mucLuc[r + 10] << 8) | mucLuc[r + 11]),
                                (int)(uint)((mucLuc[r + 12] << 24) | (mucLuc[r + 13] << 16) | (mucLuc[r + 14] << 8) | mucLuc[r + 15]));
                }
                return (-1, 0);
            }
            var name = Tim("name"); var head = Tim("head"); var os2 = Tim("OS/2");
            if (name.Vt < 0 || head.Vt < 0 || Tim("glyf").Vt < 0 || name.Dai <= 6 || name.Dai > (1 << 20) || head.Dai < 54) return null;
            var t = new PhongTtf { _d = Doc(name.Vt, name.Dai) };
            string? ho = t.TenTrongBang(0, 1);
            if (string.IsNullOrWhiteSpace(ho)) return null;
            var h = Doc(head.Vt, 54);
            int mac = (h[44] << 8) | h[45];
            bool dam = (mac & 1) != 0, nghieng = (mac & 2) != 0;
            if (os2.Vt >= 0 && os2.Dai >= 64)
            {
                var o = Doc(os2.Vt, 64);
                int sel = (o[62] << 8) | o[63];
                dam = (sel & 0x20) != 0; nghieng = (sel & 0x01) != 0;
            }
            return (ho, dam, nghieng);
        }
        private string? TenTrongBang(int vt, int id)
        {
            int n = U16(vt + 2), chuoi = vt + U16(vt + 4);
            if (vt + 6 + 12 * n > _d.Length) return null;
            string? kq = null;
            for (int i = 0; i < n; i++)
            {
                int r = vt + 6 + 12 * i;
                int nen = U16(r), ngonNgu = U16(r + 4), ma = U16(r + 6), dai = U16(r + 8), lech = U16(r + 10);
                if (ma != id || chuoi + lech + dai > _d.Length) continue;
                if (nen == 3 && (ngonNgu == 0x409 || kq == null))
                {
                    kq = Encoding.BigEndianUnicode.GetString(_d, chuoi + lech, dai);
                    if (ngonNgu == 0x409) return kq;
                }
                else if (nen == 1 && kq == null) kq = Encoding.Latin1.GetString(_d, chuoi + lech, dai);
            }
            return kq;
        }
        public static PhongTtf? Doc(string tep)
        {
            var t = new PhongTtf { _d = File.ReadAllBytes(tep) };
            if (!t.DocMucLuc()) return null;
            int head = t._bang["head"].Vt;
            t.DonViEm = Math.Max(16, t.U16(head + 18));
            t.XMin = t.S16(head + 36); t.YMin = t.S16(head + 38); t.XMax = t.S16(head + 40); t.YMax = t.S16(head + 42);
            int mac = t.U16(head + 44);
            t.Dam = (mac & 1) != 0; t.Nghieng = (mac & 2) != 0;
            t._locaDai = t.S16(head + 50);
            t._soGlyph = t.U16(t._bang["maxp"].Vt + 4);
            int hhea = t._bang["hhea"].Vt;
            t.Ascent = t.S16(hhea + 4); t.Descent = t.S16(hhea + 6);
            t.CapHeight = (short)(t.Ascent * 0.7);
            int soDo = Math.Max(1, t.U16(hhea + 34));
            int hmtx = t._bang["hmtx"].Vt;
            t._rong = new ushort[t._soGlyph];
            ushort cuoi = 0;
            for (int g = 0; g < t._soGlyph; g++)
            {
                if (g < soDo) cuoi = (ushort)t.U16(hmtx + 4 * g);
                t._rong[g] = cuoi;
            }
            if (t._bang.TryGetValue("OS/2", out var os2))
            {
                int v = os2.Vt;
                // fsType: 0x0002 = cấm nhúng; 0x0200 = chỉ nhúng ảnh bitmap => không nhúng, chữ vẽ thành đường viền
                if (os2.Dai >= 10 && ((t.U16(v + 8) & 0x000F) == 0x0002 || (t.U16(v + 8) & 0x0200) != 0)) return null;
                if (os2.Dai >= 30) t.ViTriGachNgang = t.S16(v + 28) / (float)t.DonViEm;
                if (t.U16(v) >= 2 && os2.Dai >= 90) t.CapHeight = t.S16(v + 88);
            }
            if (t._bang.TryGetValue("post", out var post) && post.Dai >= 12)
            {
                t.GocNghieng = (int)t.U32(post.Vt + 4) / 65536f;
                t.ViTriGachChan = -t.S16(post.Vt + 8) / (float)t.DonViEm;
                t.DayGachChan = t.U16(post.Vt + 10) / (float)t.DonViEm;
            }
            if (t._bang.TryGetValue("name", out var nm))
            {
                string ps = t.TenTrongBang(nm.Vt, 6) ?? Path.GetFileNameWithoutExtension(tep);
                t.TenPs = new string(ps.Where(char.IsAsciiLetterOrDigit).ToArray());
                if (t.TenPs.Length == 0) t.TenPs = "Font";
            }
            t.DocBangMa();
            return t;
        }
        private void DocBangMa()
        {
            int cmap = _bang["cmap"].Vt, n = U16(cmap + 2);
            int bang4 = -1, bang12 = -1;
            for (int i = 0; i < n; i++)
            {
                int r = cmap + 4 + 8 * i;
                int nen = U16(r), mh = U16(r + 2), vt = cmap + (int)U32(r + 4);
                int dang = U16(vt);
                if (dang == 12 && (nen == 3 && mh == 10 || nen == 0)) bang12 = vt;
                else if (dang == 4 && (nen == 3 && (mh == 1 || mh == 0) || nen == 0)) bang4 = vt;
            }
            if (bang12 >= 0)
            {
                uint soNhom = U32(bang12 + 12);
                for (uint i = 0; i < soNhom; i++)
                {
                    int r = bang12 + 16 + (int)i * 12;
                    uint dau = U32(r), cuoi = U32(r + 4), g = U32(r + 8);
                    for (uint c = dau; c <= cuoi && c < 0x110000; c++) _ma[(int)c] = (ushort)(g + c - dau);
                }
                return;
            }
            if (bang4 < 0) return;
            int seg = U16(bang4 + 6) / 2;
            int ends = bang4 + 14, starts = ends + 2 * seg + 2, deltas = starts + 2 * seg, offs = deltas + 2 * seg;
            for (int s = 0; s < seg; s++)
            {
                int cuoi = U16(ends + 2 * s), dau = U16(starts + 2 * s), delta = S16(deltas + 2 * s), off = U16(offs + 2 * s);
                for (int c = dau; c <= cuoi && c != 0xFFFF; c++)
                {
                    int g;
                    if (off == 0) g = (c + delta) & 0xFFFF;
                    else
                    {
                        g = U16(offs + 2 * s + off + 2 * (c - dau));
                        if (g != 0) g = (g + delta) & 0xFFFF;
                    }
                    if (g != 0) _ma[c] = (ushort)g;
                }
            }
        }
        public int BeRong(ushort g) => g < _rong.Length ? _rong[g] : 0;
        /// <summary>Mã hình cho từng ký tự; null nếu phông thiếu ký tự nào (khi đó chữ vẽ thành đường viền).</summary>
        public ushort[]? LayGlyph(string s)
        {
            var kq = new List<ushort>(s.Length);
            for (int i = 0; i < s.Length; i++)
            {
                int c = s[i];
                if (char.IsHighSurrogate(s[i]) && i + 1 < s.Length) { c = char.ConvertToUtf32(s[i], s[i + 1]); i++; }
                if (!_ma.TryGetValue(c, out var g))
                {
                    if (c <= 0xFFFF && char.IsWhiteSpace((char)c) && _ma.TryGetValue(' ', out var gs)) g = gs;
                    else return null;
                }
                kq.Add(g);
            }
            return kq.ToArray();
        }
        private int ViTriGlyph(int g) => _locaDai == 0 ? U16(_bang["loca"].Vt + 2 * g) * 2 : (int)U32(_bang["loca"].Vt + 4 * g);
        /// <summary>
        /// Tệp phông rút gọn: GIỮ NGUYÊN mã hình (CIDToGIDMap Identity), chỉ bỏ dữ liệu hình của ký tự không dùng
        /// (ký tự ghép giữ cả các thành phần). Bảng loca ghi lại dạng 32 bit.
        /// </summary>
        public byte[] TaoBanRutGon(HashSet<ushort> dung)
        {
            int glyf = _bang["glyf"].Vt;
            var giu = new HashSet<int>(dung.Select(g => (int)g)) { 0 };
            var cho = new Stack<int>(giu);
            while (cho.Count > 0)
            {
                int g = cho.Pop();
                if (g >= _soGlyph) continue;
                int a = ViTriGlyph(g), b = ViTriGlyph(g + 1);
                if (b - a < 10 || S16(glyf + a) >= 0) continue;   // hình đơn
                int p = glyf + a + 10;
                while (p + 4 <= glyf + b)
                {
                    int co = U16(p), con = U16(p + 2);
                    if (giu.Add(con)) cho.Push(con);
                    p += 4 + ((co & 1) != 0 ? 4 : 2);
                    if ((co & 8) != 0) p += 2; else if ((co & 0x40) != 0) p += 4; else if ((co & 0x80) != 0) p += 8;
                    if ((co & 0x20) == 0) break;
                }
            }
            using var glyfMoi = new MemoryStream();
            var loca = new byte[4 * (_soGlyph + 1)];
            for (int g = 0; g < _soGlyph; g++)
            {
                GhiU32(loca, 4 * g, (uint)glyfMoi.Length);
                if (!giu.Contains(g)) continue;
                int a = ViTriGlyph(g), b = ViTriGlyph(g + 1);
                if (b > a) { glyfMoi.Write(_d, glyf + a, b - a); while (glyfMoi.Length % 4 != 0) glyfMoi.WriteByte(0); }
            }
            GhiU32(loca, 4 * _soGlyph, (uint)glyfMoi.Length);
            var bang = new SortedDictionary<string, byte[]>(StringComparer.Ordinal);
            foreach (var tag in new[] { "head", "hhea", "hmtx", "maxp", "cvt ", "fpgm", "prep", "OS/2", "post" })
                if (_bang.TryGetValue(tag, out var v) && v.Vt + v.Dai <= _d.Length) bang[tag] = _d.AsSpan(v.Vt, v.Dai).ToArray();
            bang["glyf"] = glyfMoi.ToArray();
            bang["loca"] = loca;
            var head = bang["head"];
            head[50] = 0; head[51] = 1;                                   // indexToLocFormat = 1 (loca 32 bit)
            head[8] = head[9] = head[10] = head[11] = 0;                  // checkSumAdjustment
            if (bang.TryGetValue("post", out var postB) && postB.Length >= 32)
            {
                postB[0] = 0; postB[1] = 3; postB[2] = postB[3] = 0;       // post 3.0: bỏ bảng tên ký tự
                bang["post"] = postB.AsSpan(0, 32).ToArray();
            }
            int soBang = bang.Count, mu = 1, lt = 0;
            while (mu * 2 <= soBang) { mu *= 2; lt++; }
            var dau = new byte[12 + 16 * soBang];
            GhiU32(dau, 0, 0x00010000);
            GhiU16(dau, 4, soBang); GhiU16(dau, 6, mu * 16); GhiU16(dau, 8, lt); GhiU16(dau, 10, soBang * 16 - mu * 16);
            int vt = dau.Length, i = 0;
            foreach (var (tag, d) in bang)
            {
                int r = 12 + 16 * i++;
                Encoding.ASCII.GetBytes(tag, 0, 4, dau, r);
                GhiU32(dau, r + 4, TongKiem(d)); GhiU32(dau, r + 8, (uint)vt); GhiU32(dau, r + 12, (uint)d.Length);
                vt += (d.Length + 3) & ~3;
            }
            using var ms = new MemoryStream();
            ms.Write(dau);
            foreach (var d in bang.Values) { ms.Write(d); for (int k = d.Length; (k & 3) != 0; k++) ms.WriteByte(0); }
            return ms.ToArray();
        }
        private static uint TongKiem(byte[] d)
        {
            uint s = 0;
            for (int i = 0; i < d.Length; i += 4)
            {
                uint v = 0;
                for (int k = 0; k < 4; k++) v = (v << 8) | (i + k < d.Length ? d[i + k] : 0u);
                s += v;
            }
            return s;
        }
        private static void GhiU32(byte[] b, int i, uint v) { b[i] = (byte)(v >> 24); b[i + 1] = (byte)(v >> 16); b[i + 2] = (byte)(v >> 8); b[i + 3] = (byte)v; }
        private static void GhiU16(byte[] b, int i, int v) { b[i] = (byte)(v >> 8); b[i + 1] = (byte)v; }
    }
}
