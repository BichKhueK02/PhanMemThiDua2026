using System.Drawing.Drawing2D;

namespace PhanMemThiDua2026
{
    // HÌNH HỌC DÙNG CHUNG để tự vẽ giao diện. Chỉ tạo đối tượng và trả về, KHÔNG giữ lại:
    // nơi gọi chịu trách nhiệm giải phóng GraphicsPath (using).
    // Các hàm bo góc KHÁC NHAU ở cách tính đường kính: chọn đúng hàm, đừng thay lẫn cho nhau.
    internal static class Module_HinhVe
    {
        // d = ĐƯỜNG KÍNH góc bo; d < 2 thì là hình chữ nhật thường
        public static GraphicsPath TaoDuongBoGoc(Rectangle r, int d)
        {
            var path = new GraphicsPath();
            if (d < 2) { path.AddRectangle(r); return path; }
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        // radius = BÁN KÍNH (đường kính tối thiểu 1)
        public static GraphicsPath BoGocBanKinh(Rectangle r, int radius)
        {
            int d = Math.Max(1, radius * 2);
            var path = new GraphicsPath();
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        // banKinh = BÁN KÍNH (đường kính tối thiểu 2)
        public static GraphicsPath BoGocBanKinhToiThieu2(Rectangle r, int banKinh)
        {
            int d = Math.Max(2, banKinh * 2);
            var p = new GraphicsPath();
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        // bk = BÁN KÍNH, toạ độ số thực, không chặn giá trị tối thiểu
        public static GraphicsPath BoGocBanKinhThuc(RectangleF r, float bk)
        {
            var p = new GraphicsPath();
            float d = bk * 2;
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        // 10 đỉnh của ngôi sao 5 cánh
        public static PointF[] Sao(float cx, float cy, float rNgoai, float rTrong)
        {
            var d = new PointF[10];
            for (int i = 0; i < 10; i++)
            {
                double a = -Math.PI / 2 + i * Math.PI / 5;
                float r = i % 2 == 0 ? rNgoai : rTrong;
                d[i] = new PointF(cx + r * (float)Math.Cos(a), cy + r * (float)Math.Sin(a));
            }
            return d;
        }

        // Dải tiêu đề: bo góc trên-trái nếu là ô đầu, trên-phải nếu là ô cuối; các ô giữa vuông
        public static GraphicsPath HinhDauBang(Rectangle r, bool boTrai, bool boPhai, int bk)
        {
            var p = new GraphicsPath();
            int d = bk * 2;
            if (boTrai) p.AddArc(r.Left, r.Top, d, d, 180, 90);
            else p.AddLine(r.Left, r.Top, r.Left + 1, r.Top);
            if (boPhai) p.AddArc(r.Right - d, r.Top, d, d, 270, 90);
            else p.AddLine(r.Right - 1, r.Top, r.Right, r.Top);
            p.AddLine(r.Right, r.Bottom, r.Left, r.Bottom);
            p.CloseFigure();
            return p;
        }
    }
}
