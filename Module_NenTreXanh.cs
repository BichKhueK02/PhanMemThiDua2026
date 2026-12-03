using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
namespace PhanMemThiDua2026
{
    /// <summary>
    /// Nền "tre xanh" TỰ VẼ bằng GDI+ cho thanh menu trái Form1_05_HeThong_KhungChinh (Form6_01_CaiDat_TrangChinh > Tab 2 > mục 9, kiểu Hiện đại):
    /// phía trên xanh chuyển dần xuống trắng ở chân, bên trái có 4 cây tre có lá. Không dùng tệp ảnh.
    /// Vẽ 1 lần ra Bitmap theo đúng cỡ panel (Module_SidebarHienDai gán làm BackgroundImage), chỉ vẽ lại khi đổi cỡ.
    /// Hình cố định (không dùng số ngẫu nhiên) nên mỗi lần mở đều giống nhau.
    /// </summary>
    internal static class Module_NenTreXanh
    {
        /// <summary>Một cây tre. Mọi số đo là px ở 96 DPI; chiều cao tính theo tỷ lệ chiều cao panel.</summary>
        private readonly record struct CayTre(float XGoc, float Nghieng, float Cao, float Rong, float Dot, int Sac);

        // Thứ tự vẽ: cây phía sau (nhạt, mảnh) trước, cây phía trước (đậm, to) sau
        private static readonly CayTre[] CacCay =
        {
            new(50f, 16f, 0.50f, 6.0f, 46f, 2),
            new(30f, -7f, 0.76f, 7.5f, 58f, 1),
            new(41f,  9f, 0.31f, 5.5f, 38f, 1),
            new(12f,  4f, 0.96f, 10f,  66f, 0),
        };

        // Mỗi sắc: viền tối, thân, vệt sáng, đốt
        private static readonly Color[][] SacThan =
        {
            new[] { C(27, 94, 32),   C(67, 160, 71),   C(174, 213, 129), C(21, 76, 28) },
            new[] { C(46, 125, 50),  C(102, 187, 106), C(197, 225, 165), C(39, 105, 42) },
            new[] { C(85, 139, 47),  C(139, 195, 74),  C(220, 237, 200), C(76, 120, 40) },
        };
        private static readonly Color[][] SacLa =
        {
            new[] { C(27, 110, 40),  C(76, 175, 80) },
            new[] { C(51, 135, 50),  C(129, 199, 90) },
            new[] { C(90, 150, 45),  C(174, 213, 100) },
        };

        // Góc các lá trong 1 chùm (độ; 0 = sang phải, dương = rủ xuống), chiều dài tương ứng
        private static readonly float[][] ChumLa =
        {
            new[] { -28f, 30f,   8f, 38f,  44f, 31f },
            new[] { -50f, 24f,  -8f, 34f,  26f, 36f,  62f, 24f },
            new[] {   2f, 32f,  38f, 28f },
        };

        private static Color C(int r, int g, int b) => Color.FromArgb(r, g, b);

        /// <param name="rong">Bề rộng panel (px thật).</param>
        /// <param name="cao">Chiều cao panel (px thật).</param>
        /// <param name="tiLe">DPI / 96.</param>
        /// <param name="mauTren">Màu đỉnh panel.</param>
        /// <param name="mauGiua">Màu khoảng giữa, trước khi chuyển dần sang trắng ở chân.</param>
        public static Bitmap Ve(int rong, int cao, float tiLe, Color mauTren, Color mauGiua)
        {
            rong = Math.Max(1, rong);
            cao = Math.Max(1, cao);
            var bmp = new Bitmap(rong, cao, PixelFormat.Format32bppPArgb);
            using var g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            VeTroi(g, rong, cao, mauTren, mauGiua);

            // Từ đây vẽ theo đơn vị 96 DPI
            g.ScaleTransform(tiLe, tiLe);
            float r = rong / tiLe, h = cao / tiLe;
            VeDoi(g, r, h);
            for (int i = 0; i < CacCay.Length; i++) VeCayTre(g, CacCay[i], h, i);
            VeCoVaLaRung(g, r, h);
            VeSuongChan(g, r, h);
            return bmp;
        }

        private static void VeTroi(Graphics g, int rong, int cao, Color mauTren, Color mauGiua)
        {
            using var to = new LinearGradientBrush(new Rectangle(0, -1, rong, cao + 2), mauTren, Color.White, LinearGradientMode.Vertical);
            to.InterpolationColors = new ColorBlend
            {
                Colors = new[] { mauTren, mauGiua, Color.FromArgb(250, 253, 250), Color.White },
                Positions = new[] { 0f, 0.46f, 0.86f, 1f },
            };
            g.FillRectangle(to, 0, 0, rong, cao);
        }

        /// <summary>Hai gợn đồi rất nhạt ở chân, tạo chiều sâu trên phần nền trắng.</summary>
        private static void VeDoi(Graphics g, float r, float h)
        {
            void Doi(float cao, Color mau)
            {
                using var p = new GraphicsPath();
                p.AddBezier(0, h - cao, r * 0.35f, h - cao - 22, r * 0.62f, h - cao + 16, r, h - cao * 0.55f);
                p.AddLine(r, h - cao * 0.55f, r, h);
                p.AddLine(r, h, 0, h);
                p.CloseFigure();
                using var to = new SolidBrush(mau);
                g.FillPath(to, p);
            }
            Doi(62, Color.FromArgb(38, 102, 187, 106));
            Doi(30, Color.FromArgb(48, 124, 179, 66));
        }

        private static void VeCayTre(Graphics g, CayTre cay, float h, int soThuTu)
        {
            float day = h + 4;
            float caoCay = h * cay.Cao;
            Color[] sac = SacThan[cay.Sac];
            int soDot = Math.Max(1, (int)Math.Ceiling(caoCay / cay.Dot));

            // Tâm thân tại độ cao t (0 = gốc, 1 = ngọn): hơi cong dần về ngọn
            PointF Tam(float t) => new(cay.XGoc + cay.Nghieng * t * t, day - caoCay * t);
            float RongTai(float t) => cay.Rong * (1f - 0.45f * t);

            var cacMat = new List<PointF>();
            for (int d = 0; d < soDot; d++)
            {
                float t0 = d / (float)soDot, t1 = (d + 1) / (float)soDot;
                PointF a = Tam(t0), b = Tam(t1);
                float wa = RongTai(t0) / 2f, wb = RongTai(t1) / 2f;
                var diem = new[]
                {
                    new PointF(a.X - wa, a.Y - 0.8f), new PointF(b.X - wb, b.Y + 0.8f),
                    new PointF(b.X + wb, b.Y + 0.8f), new PointF(a.X + wa, a.Y - 0.8f),
                };
                // Tô ngang: tối - sáng - thân - tối => thân tròn như hình trụ
                float trai = Math.Min(a.X - wa, b.X - wb), phai = Math.Max(a.X + wa, b.X + wb);
                using (var to = new LinearGradientBrush(new RectangleF(trai - 0.5f, b.Y, phai - trai + 1f, 4f), sac[0], sac[0], LinearGradientMode.Horizontal))
                {
                    to.InterpolationColors = new ColorBlend
                    {
                        Colors = new[] { sac[0], sac[2], sac[1], sac[0] },
                        Positions = new[] { 0f, 0.34f, 0.66f, 1f },
                    };
                    g.FillPolygon(to, diem);
                }
                // Đốt tre: gờ đậm hơi phình + vệt sáng ngay bên dưới
                if (d < soDot - 1)
                {
                    using var go = new Pen(sac[3], 2.2f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
                    g.DrawLine(go, b.X - wb - 0.8f, b.Y, b.X + wb + 0.8f, b.Y);
                    using var sang = new Pen(Color.FromArgb(190, sac[2]), 1f);
                    g.DrawLine(sang, b.X - wb + 0.5f, b.Y + 2f, b.X + wb - 0.5f, b.Y + 2f);
                    cacMat.Add(b);
                }
            }

            // Cành + chùm lá ở các đốt phần trên (so le), thưa dần về gốc
            for (int i = 0; i < cacMat.Count; i++)
            {
                float t = (i + 1) / (float)soDot;
                if (t < 0.34f || (i + soThuTu) % 2 != 0) continue;
                int huong = (i / 2 + soThuTu) % 3 == 0 ? -1 : 1;   // phần lớn vươn sang phải (vào trong panel)
                if (cay.XGoc < 20 && huong < 0 && i % 4 != 0) huong = 1;
                VeChumLa(g, cacMat[i], huong, 9f + (i % 3) * 4f, ChumLa[(i + soThuTu) % ChumLa.Length], cay.Sac, 1.05f - 0.25f * t);
            }
            // Ngọn tre
            PointF ngon = Tam(1f);
            VeChumLa(g, ngon, 1, 5f, ChumLa[1], cay.Sac, 0.85f);
            VeChumLa(g, ngon, -1, 3f, ChumLa[2], cay.Sac, 0.65f);
        }

        private static void VeChumLa(Graphics g, PointF mat, int huong, float daiCanh, float[] la, int sac, float co)
        {
            var dauCanh = new PointF(mat.X + huong * daiCanh, mat.Y - daiCanh * 0.7f);
            using (var canh = new Pen(SacThan[sac][0], 1.2f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                g.DrawBezier(canh, mat, new PointF(mat.X + huong * daiCanh * 0.35f, mat.Y - daiCanh * 0.55f), dauCanh, dauCanh);
            for (int i = 0; i + 1 < la.Length; i += 2)
            {
                float goc = huong > 0 ? la[i] : 180f - la[i];
                VeLa(g, dauCanh, goc, la[i + 1] * co, SacLa[sac][0], SacLa[sac][1]);
            }
        }

        /// <summary>1 lá tre: hình mũi mác thon, 2 nửa đậm/nhạt theo dải màu + gân giữa.</summary>
        private static void VeLa(Graphics g, PointF cuong, float goc, float dai, Color dam, Color nhat, int doDuc = 255)
        {
            if (dai < 3) return;
            var luu = g.Save();
            g.TranslateTransform(cuong.X, cuong.Y);
            g.RotateTransform(goc);
            float rong = dai * 0.19f;
            using (var p = new GraphicsPath())
            {
                p.AddBezier(0, 0, dai * 0.22f, -rong, dai * 0.58f, -rong * 0.85f, dai, dai * 0.05f);
                p.AddBezier(dai, dai * 0.05f, dai * 0.55f, rong * 0.95f, dai * 0.2f, rong * 0.8f, 0, 0);
                p.CloseFigure();
                using var to = new LinearGradientBrush(new RectangleF(-1, -rong - 1, dai + 2, rong * 2 + 2),
                    Color.FromArgb(doDuc, dam), Color.FromArgb(doDuc, nhat), 20f);
                g.FillPath(to, p);
            }
            using (var gan = new Pen(Color.FromArgb(doDuc * 150 / 255, 232, 245, 200), 0.6f))
                g.DrawBezier(gan, 1.5f, 0, dai * 0.35f, -rong * 0.12f, dai * 0.65f, -rong * 0.1f, dai * 0.88f, dai * 0.03f);
            g.Restore(luu);
        }

        /// <summary>Phủ trắng dần ở chân: gốc tre mờ vào nền trắng, chữ ô "Tự động thu gọn" dễ đọc.</summary>
        private static void VeSuongChan(Graphics g, float r, float h)
        {
            const float cao = 58f;
            using var to = new LinearGradientBrush(new RectangleF(0, h - cao - 1, r, cao + 2),
                Color.FromArgb(0, Color.White), Color.White, LinearGradientMode.Vertical);
            to.InterpolationColors = new ColorBlend
            {
                Colors = new[] { Color.FromArgb(0, Color.White), Color.FromArgb(205, Color.White), Color.FromArgb(225, Color.White) },
                Positions = new[] { 0f, 0.55f, 1f },
            };
            g.FillRectangle(to, 0, h - cao, r, cao);
        }
        private static void VeCoVaLaRung(Graphics g, float r, float h)
        {
            // Bụi cỏ che chân tre
            float[] goc = { 3, 16, 33, 47, 58 };
            for (int i = 0; i < goc.Length; i++)
            {
                var chan = new PointF(goc[i], h + 1);
                float cao = 13f + (i * 5) % 9;
                VeLa(g, chan, -118f, cao, SacLa[0][0], SacLa[0][1]);
                VeLa(g, chan, -86f, cao * 1.25f, SacLa[1][0], SacLa[1][1]);
                VeLa(g, chan, -55f, cao * 0.9f, SacLa[2][0], SacLa[2][1]);
            }
            // Vài lá rơi nhạt phía bên phải (chỉ khi panel đủ rộng, tức không ở dạng thu gọn)
            if (r < 120) return;
            VeLa(g, new PointF(r - 52, h * 0.66f), 34f, 20f, SacLa[1][0], SacLa[1][1], 120);
            VeLa(g, new PointF(r - 30, h * 0.755f), 152f, 16f, SacLa[2][0], SacLa[2][1], 130);
            VeLa(g, new PointF(r - 78, h * 0.835f), -18f, 14f, SacLa[0][0], SacLa[0][1], 95);
        }
    }
}
