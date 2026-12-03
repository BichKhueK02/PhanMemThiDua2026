using System.Drawing.Drawing2D;
namespace PhanMemThiDua2026
{
    //TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026
    // Biểu tượng tự vẽ (GDI+, không dùng ảnh nhúng) cho 2 tab của Form2_00_PhanLoai_Vo:
    //   Tab 1 "Xét thi đua tháng/năm": lá cờ đỏ phấp phới trên cột, có sao vàng nhỏ giữa cờ.
    //   Tab 2 "Xét thi đua Ba nhất"  : ngôi sao vàng lớn có viền.
    internal static class Module_BieuTuongTabDuLieu
    {
        public static Bitmap VeCoDo(int kichThuoc)
        {
            float s = kichThuoc;
            var bmp = new Bitmap(kichThuoc, kichThuoc);
            using var g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            // lá cờ đỏ lượn sóng, không cột, không viền (giống biểu tượng phần mềm)
            using var duong = new GraphicsPath();
            duong.AddBezier(0.04f * s, 0.20f * s, 0.30f * s, 0.04f * s, 0.62f * s, 0.34f * s, 0.96f * s, 0.16f * s);
            duong.AddLine(0.96f * s, 0.16f * s, 0.96f * s, 0.78f * s);
            duong.AddBezier(0.96f * s, 0.78f * s, 0.62f * s, 0.96f * s, 0.30f * s, 0.66f * s, 0.04f * s, 0.82f * s);
            duong.CloseFigure();
            using (var nen = new LinearGradientBrush(new RectangleF(0, 0, s, s),
                       Color.FromArgb(239, 68, 68), Color.FromArgb(200, 30, 30), 0f))
                g.FillPath(nen, duong);
            // sao vàng giữa cờ
            using (var sao = new SolidBrush(Color.FromArgb(255, 221, 0)))
                g.FillPolygon(sao, Module_HinhVe.Sao(0.50f * s, 0.50f * s, 0.24f * s, 0.095f * s));
            return bmp;
        }
        public static Bitmap VeSaoVang(int kichThuoc)
        {
            float s = kichThuoc;
            var bmp = new Bitmap(kichThuoc, kichThuoc);
            using var g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var diem = Module_HinhVe.Sao(0.5f * s, 0.53f * s, 0.47f * s, 0.19f * s);
            using (var nen = new LinearGradientBrush(new RectangleF(0, 0, s, s),
                       Color.FromArgb(255, 230, 80), Color.FromArgb(245, 158, 11), 90f))
                g.FillPolygon(nen, diem);
            using var vien = new Pen(Color.FromArgb(202, 138, 4), Math.Max(1f, s / 22f)) { LineJoin = LineJoin.Round };
            g.DrawPolygon(vien, diem);
            return bmp;
        }
    }
}
