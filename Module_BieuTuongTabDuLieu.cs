using System.Drawing.Drawing2D;
namespace PhanMemThiDua2026
{
    //TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026
    // Biểu tượng tự vẽ (GDI+, không dùng ảnh nhúng) cho 2 tab của Form2_1_PhanLoai_Vo:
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
        /// <summary>Cuốn sách mở màu xanh lá (menu "Tra cứu quyết định").</summary>
        public static Bitmap VeCuonSach(int kichThuoc)
        {
            float s = kichThuoc;
            var bmp = new Bitmap(kichThuoc, kichThuoc);
            using var g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            // bìa sách xanh đậm phía sau
            using (var bia = new GraphicsPath())
            {
                bia.AddBezier(0.50f * s, 0.26f * s, 0.34f * s, 0.14f * s, 0.14f * s, 0.14f * s, 0.04f * s, 0.20f * s);
                bia.AddLine(0.04f * s, 0.20f * s, 0.04f * s, 0.84f * s);
                bia.AddBezier(0.04f * s, 0.84f * s, 0.14f * s, 0.78f * s, 0.34f * s, 0.78f * s, 0.50f * s, 0.90f * s);
                bia.AddBezier(0.50f * s, 0.90f * s, 0.66f * s, 0.78f * s, 0.86f * s, 0.78f * s, 0.96f * s, 0.84f * s);
                bia.AddLine(0.96f * s, 0.84f * s, 0.96f * s, 0.20f * s);
                bia.AddBezier(0.96f * s, 0.20f * s, 0.86f * s, 0.14f * s, 0.66f * s, 0.14f * s, 0.50f * s, 0.26f * s);
                bia.CloseFigure();
                using var nen = new LinearGradientBrush(new RectangleF(0, 0, s, s), Color.FromArgb(34, 160, 90), Color.FromArgb(16, 110, 60), 90f);
                g.FillPath(nen, bia);
            }
            // hai trang giấy sáng, hơi thụt vào
            using (var trai = new GraphicsPath())
            {
                trai.AddBezier(0.47f * s, 0.30f * s, 0.34f * s, 0.21f * s, 0.18f * s, 0.21f * s, 0.11f * s, 0.25f * s);
                trai.AddLine(0.11f * s, 0.25f * s, 0.11f * s, 0.72f * s);
                trai.AddBezier(0.11f * s, 0.72f * s, 0.18f * s, 0.69f * s, 0.34f * s, 0.69f * s, 0.47f * s, 0.78f * s);
                trai.CloseFigure();
                using var giay = new SolidBrush(Color.FromArgb(245, 252, 247));
                g.FillPath(giay, trai);
                using var phai = new Matrix(-1, 0, 0, 1, s, 0);
                trai.Transform(phai);
                g.FillPath(giay, trai);
            }
            // vài dòng chữ trên trang
            using var net = new Pen(Color.FromArgb(120, 190, 150), Math.Max(1f, s / 24f));
            for (int i = 0; i < 3; i++)
            {
                float y = (0.36f + i * 0.11f) * s;
                g.DrawLine(net, 0.17f * s, y, 0.40f * s, y + 0.02f * s);
                g.DrawLine(net, 0.60f * s, y + 0.02f * s, 0.83f * s, y);
            }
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
