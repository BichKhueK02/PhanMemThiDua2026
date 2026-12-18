// TÓM TẮT MODULE Module_KieuIcon (tự sinh bằng công cụ quét Roslyn E:\25. TomTatModule, không sửa tay, chạy lại công cụ để cập nhật)
// Khai báo: Module_KieuIcon (static class)
// Được dùng ở 4 tệp: 1 form, 3 module.
//    Các form gọi: Form6_1_CaiDat_TrangChinh
//    Các module gọi: Module_BieuTuong, Module_GiaoDien_6_1_CaiDat_TrangChinh, Module_GoiY
//
// 1. Hàm ApDungNgay được gọi ở 1 tệp:
//    - Form6_1_CaiDat_TrangChinh, trong hàm: kryptonButton_LuuCauHinh_Click, kryptonButton_LuuThongTin_Click
//
// 2. Hàm ChuanHoa được gọi ở 1 tệp:
//    - Form6_1_CaiDat_TrangChinh, trong hàm: ApCauHinhChung, CaptureUIData
//
// 3. Biến DanhSach được dùng ở 1 tệp:
//    - Form6_1_CaiDat_TrangChinh, trong hàm: ApCauHinhChung
//
// 4. Hàm Ghi được gọi ở 1 tệp:
//    - Form6_1_CaiDat_TrangChinh, trong hàm: SaveToSQLiteCore
//
// 5. Hàm GhiNhoForm được gọi ở 2 tệp:
//    - Module_BieuTuong, trong hàm: ApDung
//    - Module_GiaoDien_6_1_CaiDat_TrangChinh, trong hàm: ApDung
//
// 6. Thuộc tính HienTai được dùng ở 2 tệp:
//    - Form6_1_CaiDat_TrangChinh, trong hàm: DocCauHinhChung
//    - Module_GoiY, trong hàm: BieuTuongCho
//
// 7. Hằng MacDinh được dùng ở 1 tệp:
//    - Form6_1_CaiDat_TrangChinh, trong hàm: KieuIcon
//
// 8. Hàm Ve được gọi ở 2 tệp:
//    - Module_BieuTuong, trong hàm: Ve, VeBieuTuong
//    - Module_GiaoDien_6_1_CaiDat_TrangChinh, trong hàm: Ve
// HẾT TÓM TẮT MODULE Module_KieuIcon
using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Reflection;
using System.Runtime.CompilerServices;
using Krypton.Toolkit;
using Microsoft.Data.Sqlite;
namespace PhanMemThiDua2026
{
    /// <summary>
    /// Kiểu biểu tượng toàn hệ thống (Form6_1_CaiDat_TrangChinh > Tab 2 > mục 12), lưu ở csdl2, bảng KieuIcon_HeThong (ID = 1).
    ///  - "Mặc định"     : nét mảnh có màu theo chức năng (giữ nguyên như trước).
    ///  - "Icon cổ điển" : không nền; viền đậm cùng tông, lòng hình đổ màu chuyển sắc, bóng đổ nhẹ.
    ///  - "Icon hiện đại": khung nền nhạt cùng tông có viền rõ, hình đậm màu nét vừa (kiểu huy hiệu web).
    /// Mọi hàm vẽ biểu tượng nút / menu đi qua <see cref="Ve"/>. Hàm này nhớ "công thức vẽ" kèm từng ảnh
    /// (bảng khóa yếu, ảnh bị thu gom thì công thức mất theo) nên đổi kiểu là vẽ lại được ngay trên các form đang mở.
    /// </summary>
    internal static class Module_KieuIcon
    {
        public const string MacDinh = "Mặc định";
        public const string CoDien = "Icon cổ điển";
        public const string HienDai = "Icon hiện đại";
        public static readonly string[] DanhSach = { MacDinh, CoDien, HienDai };

        private const float NetCoDien = 1.9f;
        private const float NetHienDai = 2.1f;

        /// <summary>Đủ để vẽ lại một ảnh ở kiểu khác. VeNet = (cỡ px, màu, độ dày nét) -> ảnh hình trơn.</summary>
        private sealed record CongThuc(int CoPx, Color Mau, float Net, Func<int, Color, float, Bitmap> VeNet);

        private static readonly ConditionalWeakTable<Image, CongThuc> _congThuc = new();
        private static readonly ConditionalWeakTable<Form, object> _cacForm = new();   // gồm cả form ẩn đang giữ trong RAM
        private static string? _hienTai;

        public static string HienTai => _hienTai ??= DocChiDoc();

        public static string ChuanHoa(string? giaTri)
        {
            string s = (giaTri ?? "").Trim();
            return DanhSach.FirstOrDefault(k => string.Equals(k, s, StringComparison.OrdinalIgnoreCase)) ?? MacDinh;
        }

        // ===================== CSDL2 =====================
        private static string DocChiDoc()
        {
            try
            {
                string duongDan = Module_DanduongGPS.DuongDanCSDL2;
                if (string.IsNullOrWhiteSpace(duongDan) || !File.Exists(duongDan)) return MacDinh;
                using var cn = Module_KetNoiCSDL.MoKetNoi(duongDan, chiDoc: true, thoiGianCho: 5);
                using var cmd = cn.CreateCommand();
                cmd.CommandText = "SELECT KieuIcon FROM KieuIcon_HeThong WHERE ID = 1 LIMIT 1;";
                return ChuanHoa(cmd.ExecuteScalar()?.ToString());
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[KieuIcon] Đọc: " + ex.Message);   // vd. chưa có bảng
                return MacDinh;
            }
        }

        /// <summary>Ghi (tự tạo bảng) trong giao dịch có sẵn của Form6_1_CaiDat_TrangChinh.</summary>
        public static void Ghi(SqliteConnection cn, SqliteTransaction? tran, string? kieu)
        {
            using var cmd = cn.CreateCommand();
            cmd.Transaction = tran;
            cmd.CommandText = "CREATE TABLE IF NOT EXISTS KieuIcon_HeThong(ID INTEGER PRIMARY KEY, KieuIcon TEXT);" +
                              "INSERT INTO KieuIcon_HeThong (ID, KieuIcon) VALUES (1, @kieu) " +
                              "ON CONFLICT(ID) DO UPDATE SET KieuIcon = excluded.KieuIcon;";
            cmd.Parameters.AddWithValue("@kieu", ChuanHoa(kieu));
            cmd.ExecuteNonQuery();
        }

        // ===================== VẼ =====================
        public static Bitmap Ve(int coPx, Color mau, float netMacDinh, Func<int, Color, float, Bitmap> veNet)
        {
            var congThuc = new CongThuc(coPx, mau, netMacDinh, veNet);
            return Dung(congThuc);
        }

        private static Bitmap Dung(CongThuc c)
        {
            // Màu để trống = hình tự có nhiều màu (biểu đồ tròn) => kiểu nào cũng giữ nguyên
            Bitmap anh = (c.Mau.IsEmpty ? MacDinh : HienTai) switch
            {
                CoDien => VeCoDien(c),
                HienDai => VeHienDai(c),
                _ => c.VeNet(c.CoPx, c.Mau, c.Net)
            };
            _congThuc.Add(anh, c);
            return anh;
        }

        private static bool LaTrang(Color mau) => mau.R > 245 && mau.G > 245 && mau.B > 245;

        // Kiểu cổ điển: không nền. Viền đậm cùng tông, lòng hình kín được đổ màu chuyển sắc, có bóng đổ 1 điểm ảnh.
        private static Bitmap VeCoDien(CongThuc c)
        {
            int co = Math.Max(12, c.CoPx);
            int lech = Math.Max(1, co / 20);
            bool trang = LaTrang(c.Mau);
            Color mau = trang ? c.Mau : TuoiMau(c.Mau);
            using var hinh = c.VeNet(co, trang ? mau : ControlPaint.Dark(mau, 0.05f), NetCoDien);
            using var bong = c.VeNet(co, Color.FromArgb(55, 30, 41, 59), NetCoDien);
            var bmp = new Bitmap(co, co, PixelFormat.Format32bppPArgb);
            using var g = Graphics.FromImage(bmp);
            g.DrawImageUnscaled(bong, lech, lech);
            if (!trang)
            {
                using var long_ = ToLongHinh(hinh, PhaTrang(mau, 0.82f), PhaTrang(mau, 0.35f));
                g.DrawImageUnscaled(long_, 0, 0);
            }
            g.DrawImageUnscaled(hinh, 0, 0);
            return bmp;
        }

        /// <summary>
        /// Ảnh chỉ gồm phần lòng của các nét khép kín: loang từ mép ảnh qua vùng trong suốt, chỗ không loang tới là lòng hình.
        /// Chuyển sắc từ trên (sáng) xuống dưới (đậm). Ảnh biểu tượng rất nhỏ nên chi phí không đáng kể.
        /// </summary>
        private static Bitmap ToLongHinh(Bitmap hinh, Color tren, Color duoi)
        {
            int w = hinh.Width, h = hinh.Height;
            var vung = new Rectangle(0, 0, w, h);
            var diem = new int[w * h];
            var du = hinh.LockBits(vung, ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
            try { System.Runtime.InteropServices.Marshal.Copy(du.Scan0, diem, 0, diem.Length); }
            finally { hinh.UnlockBits(du); }

            var ngoai = new bool[diem.Length];
            var cho = new Stack<int>(diem.Length);
            void Loang(int i)
            {
                if (ngoai[i] || (uint)diem[i] >> 24 >= 110) return;
                ngoai[i] = true;
                cho.Push(i);
            }
            for (int x = 0; x < w; x++) { Loang(x); Loang((h - 1) * w + x); }
            for (int y = 0; y < h; y++) { Loang(y * w); Loang(y * w + w - 1); }
            while (cho.Count > 0)
            {
                int i = cho.Pop(), x = i % w;
                if (x > 0) Loang(i - 1);
                if (x < w - 1) Loang(i + 1);
                if (i >= w) Loang(i - w);
                if (i < diem.Length - w) Loang(i + w);
            }

            var ra = new int[diem.Length];
            for (int y = 1; y < h - 1; y++)
            {
                float k = y / (float)(h - 1);
                int argb = Color.FromArgb((int)(tren.R + (duoi.R - tren.R) * k), (int)(tren.G + (duoi.G - tren.G) * k),
                    (int)(tren.B + (duoi.B - tren.B) * k)).ToArgb();
                for (int x = 1; x < w - 1; x++)
                {
                    int i = y * w + x;
                    // Bỏ điểm giáp vùng ngoài để màu lòng không lem ra mép viền
                    if (ngoai[i] || ngoai[i - 1] || ngoai[i + 1] || ngoai[i - w] || ngoai[i + w]) continue;
                    ra[i] = argb;
                }
            }
            var kq = new Bitmap(w, h, PixelFormat.Format32bppArgb);
            var ghi = kq.LockBits(vung, ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
            try { System.Runtime.InteropServices.Marshal.Copy(ra, 0, ghi.Scan0, ra.Length); }
            finally { kq.UnlockBits(ghi); }
            return kq;
        }

        // Kiểu "huy hiệu" trên web: nền rất nhạt cùng tông, viền khung 1 nét rõ, hình đậm màu nét vừa
        private static Bitmap VeHienDai(CongThuc c)
        {
            if (LaTrang(c.Mau)) return c.VeNet(c.CoPx, c.Mau, NetHienDai);
            int co = Math.Max(12, c.CoPx);
            var bmp = new Bitmap(co, co, PixelFormat.Format32bppPArgb);
            using var g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            Color mau = TuoiMau(c.Mau);
            float rongVien = Math.Max(1f, co / 24f);
            var o = new RectangleF(rongVien / 2, rongVien / 2, co - rongVien, co - rongVien);
            using (var duong = Module_HinhVe.BoGocBanKinhThuc(o, co * 0.3f))
            using (var nen = new SolidBrush(PhaTrang(mau, 0.88f)))
            using (var vien = new Pen(PhaTrang(mau, 0.35f), rongVien))
            {
                g.FillPath(nen, duong);
                g.DrawPath(vien, duong);
            }
            // Chênh lệch chẵn so với khung => hình nằm đúng điểm ảnh, không bị nhòe
            int trong = (int)Math.Round(co * 0.78f);
            if ((co - trong) % 2 != 0) trong++;
            using var hinh = c.VeNet(trong, ControlPaint.Dark(mau, 0.05f), NetHienDai);
            g.DrawImageUnscaled(hinh, (co - hinh.Width) / 2, (co - hinh.Height) / 2);
            return bmp;
        }

        private static Color PhaTrang(Color mau, float tyLe) => Color.FromArgb(
            (int)(mau.R + (255 - mau.R) * tyLe), (int)(mau.G + (255 - mau.G) * tyLe), (int)(mau.B + (255 - mau.B) * tyLe));

        /// <summary>Giữ sắc độ, đẩy độ bão hòa / độ sáng về tông tươi, tương phản kiểu web. Màu xám giữ xám đậm.</summary>
        private static Color TuoiMau(Color mau)
        {
            if (mau.GetSaturation() < 0.3f) return Color.FromArgb(51, 65, 85);
            float h = mau.GetHue() / 60f;
            const float s = 0.92f;
            float l = h is > 0.75f and < 3.3f ? 0.40f : 0.52f;   // vàng / xanh lá vốn chói => tối hơn cho rõ
            float c = (1 - Math.Abs(2 * l - 1)) * s;
            float x = c * (1 - Math.Abs(h % 2 - 1));
            var (r, g, b) = (int)h switch
            {
                0 => (c, x, 0f),
                1 => (x, c, 0f),
                2 => (0f, c, x),
                3 => (0f, x, c),
                4 => (x, 0f, c),
                _ => (c, 0f, x)
            };
            float m = l - c / 2;
            return Color.FromArgb(mau.A, (int)((r + m) * 255), (int)((g + m) * 255), (int)((b + m) * 255));
        }

        // ===================== ÁP DỤNG NGAY =====================
        /// <summary>Gọi trong constructor của form có biểu tượng để đổi kiểu về sau vẫn tìm được form đó.</summary>
        public static void GhiNhoForm(Form f) => _cacForm.AddOrUpdate(f, f);

        /// <summary>Đổi kiểu và thay ảnh trên mọi form còn sống (gọi trên luồng giao diện, sau khi đã lưu CSDL).</summary>
        public static void ApDungNgay(string? kieuMoi)
        {
            string kieu = ChuanHoa(kieuMoi);
            if (kieu == HienTai) return;
            _hienTai = kieu;
            Module_BieuTuongNut.XoaBoDemBieuTuongForm();

            // Nhiều nơi dùng chung một ảnh => ảnh mới cũng dùng chung
            var daDoi = new Dictionary<Image, Image>(ReferenceEqualityComparer.Instance);
            Image? Doi(Image? cu)
            {
                if (cu == null) return null;
                if (daDoi.TryGetValue(cu, out var moi)) return moi;
                if (!_congThuc.TryGetValue(cu, out var congThuc)) return cu;   // không phải biểu tượng của hệ thống
                return daDoi[cu] = Dung(congThuc);
            }

            var daDuyet = new HashSet<object>(ReferenceEqualityComparer.Instance);
            var forms = _cacForm.Select(p => p.Key).Concat(Application.OpenForms.Cast<Form>()).ToList();
            foreach (var f in forms)
            {
                try
                {
                    if (f.IsDisposed) continue;
                    DuyetControl(f, Doi, daDuyet);
                    // Menu chuột phải / mục menu chỉ được form giữ trong biến, không nằm trong cây control
                    foreach (var truong in f.GetType().GetFields(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public))
                    {
                        switch (truong.GetValue(f))
                        {
                            case ToolStrip dai: DuyetControl(dai, Doi, daDuyet); break;
                            case ToolStripItem muc: DuyetMuc(muc, Doi, daDuyet); break;
                        }
                    }
                }
                catch (Exception ex) { Debug.WriteLine("[KieuIcon] " + f.GetType().Name + ": " + ex.Message); }
            }
        }

        private static void DuyetControl(Control c, Func<Image?, Image?> doi, HashSet<object> daDuyet)
        {
            if (!daDuyet.Add(c)) return;
            switch (c)
            {
                case KryptonButton nut:
                    Module_BieuTuongMenu.DoiCapAnh(nut, doi);
                    nut.Values.Image = doi(nut.Values.Image);
                    var tt = nut.Values.ImageStates;
                    tt.ImageNormal = doi(tt.ImageNormal);
                    tt.ImageDisabled = doi(tt.ImageDisabled);
                    tt.ImageTracking = doi(tt.ImageTracking);
                    tt.ImagePressed = doi(tt.ImagePressed);
                    tt.ImageCheckedNormal = doi(tt.ImageCheckedNormal);
                    tt.ImageCheckedTracking = doi(tt.ImageCheckedTracking);
                    tt.ImageCheckedPressed = doi(tt.ImageCheckedPressed);
                    break;
                case ButtonBase b when b.Image != null: b.Image = doi(b.Image); break;
                case Label nhan when nhan.Image != null: nhan.Image = doi(nhan.Image); break;
                case PictureBox hop when hop.Image != null: hop.Image = doi(hop.Image); break;
                case ToolStrip dai:
                    foreach (ToolStripItem muc in dai.Items) DuyetMuc(muc, doi, daDuyet);
                    break;
            }
            if (c.ContextMenuStrip != null) DuyetControl(c.ContextMenuStrip, doi, daDuyet);
            foreach (Control con in c.Controls) DuyetControl(con, doi, daDuyet);
        }

        private static void DuyetMuc(ToolStripItem muc, Func<Image?, Image?> doi, HashSet<object> daDuyet)
        {
            if (!daDuyet.Add(muc)) return;
            if (muc.Image != null) muc.Image = doi(muc.Image);
            if (muc is ToolStripDropDownItem { HasDropDownItems: true } cha)
                foreach (ToolStripItem con in cha.DropDownItems) DuyetMuc(con, doi, daDuyet);
        }
    }
}
