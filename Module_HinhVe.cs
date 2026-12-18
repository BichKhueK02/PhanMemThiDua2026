// TÓM TẮT MODULE Module_HinhVe (tự sinh bằng công cụ quét Roslyn E:\25. TomTatModule, không sửa tay, chạy lại công cụ để cập nhật)
// Khai báo: Module_HinhVe (static class)
// Được dùng ở 26 tệp: 7 form, 19 module.
//    Các form gọi: Form2_2_PhanLoai_DanhSach, Form2_9_PhanLoai_TrungTen, Form3_4_ThiDua_CaNhanNamCu, Form3_5_ThiDua_TapTheNamCu,
//       Form4_4_KhenThuong_CaNhanNamCu, Form4_5_KhenThuong_TapTheNamCu, Form7_5_CongCu_HuongDanPDF
//    Các module gọi: Module_BieuTuong, Module_DatabaseBackup, Module_GiaoDien_1_1_HeThong_DangNhap, Module_GiaoDien_1_6_HeThong_TrangChu,
//       Module_GiaoDien_2_2_PhanLoai_DanhSach, Module_GiaoDien_2_3_PhanLoai_NhapCBCS, Module_GiaoDien_3_7_ThiDua_HoSoCBCS,
//       Module_GiaoDien_6_1_CaiDat_TrangChinh, Module_GiaoDien_7_1_CongCu_SucKhoeCSDL, Module_GiaoDien_7_3_CongCu_ChuyenGiaoDuLieu,
//       Module_GiaoDien_7_4_CongCu_XuatTepPdf, Module_GiaoDienChung, Module_GoiY, Module_HeThong, Module_KeoThaExcel, Module_KieuIcon,
//       Module_MenuChuotPhai, Module_MenuHaiCap, Module_NapKetQuaTuDonVi
//
// 1. Hàm BoGocBanKinh được gọi ở 8 tệp:
//    - Form2_9_PhanLoai_TrungTen, trong hàm: RoundedRect
//    - Module_GiaoDien_7_1_CongCu_SucKhoeCSDL, trong hàm: ChinhTheDauTrang
//    - Module_GiaoDien_7_4_CongCu_XuatTepPdf, trong hàm: VeVienKeoTha
//    - Module_GiaoDienChung, trong hàm: VeKhungBangNhap
//    - Module_GoiY, trong hàm: VeThe
//    - Module_HeThong, trong hàm: RoundedRect
//    - Module_MenuChuotPhai, trong hàm: RoundRect
//    - Module_NapKetQuaTuDonVi, trong hàm: OnPaint
//
// 2. Hàm BoGocBanKinhThuc được gọi ở 6 tệp:
//    - Module_BieuTuong, trong hàm: BoGoc
//    - Module_GiaoDien_1_1_HeThong_DangNhap, trong hàm: Dung, NutCuaSo, OnPaint
//    - Module_GiaoDien_6_1_CaiDat_TrangChinh, trong hàm: BoGoc
//    - Module_GiaoDien_7_4_CongCu_XuatTepPdf, trong hàm: VeHinhTepPdf
//    - Module_KieuIcon, trong hàm: VeHienDai
//    - Module_MenuHaiCap, trong hàm: OnRenderMenuItemBackground
//
// 3. Hàm BoGocBanKinhToiThieu2 được gọi ở 2 tệp:
//    - Module_DatabaseBackup, trong hàm: BoGoc
//    - Module_GiaoDien_3_7_ThiDua_HoSoCBCS, trong hàm: BoGoc
//
// 4. Hàm GanHinhCSDL được gọi ở 6 tệp:
//    - Form2_2_PhanLoai_DanhSach, trong hàm: CapNhatHienTrangChuaCoDuLieu
//    - Form3_4_ThiDua_CaNhanNamCu, trong hàm: khởi tạo
//    - Form3_5_ThiDua_TapTheNamCu, trong hàm: khởi tạo
//    - Form4_4_KhenThuong_CaNhanNamCu, trong hàm: ThemBoChonNam
//    - Form4_5_KhenThuong_TapTheNamCu, trong hàm: khởi tạo
//    - Module_KeoThaExcel, trong hàm: CapNhat
//
// 5. Hàm HinhDauBang được gọi ở 1 tệp:
//    - Module_GiaoDienChung, trong hàm: VeKhungBangNhap
//
// 6. Hàm Sao được gọi ở 3 tệp:
//    - Module_BieuTuong, trong hàm: VeCoDo, VeHinh, VeSaoVang
//    - Module_GiaoDien_1_1_HeThong_DangNhap, trong hàm: VeTranh
//    - Module_GiaoDien_6_1_CaiDat_TrangChinh, trong hàm: VeHinh
//
// 7. Hàm TaoDuongBoGoc được gọi ở 6 tệp:
//    - Module_GiaoDien_1_6_HeThong_TrangChu, trong hàm: OnPaint, VeKhungBang
//    - Module_GiaoDien_2_2_PhanLoai_DanhSach, trong hàm: OnPaint
//    - Module_GiaoDien_2_3_PhanLoai_NhapCBCS, trong hàm: OnPaint
//    - Module_GiaoDien_7_3_CongCu_ChuyenGiaoDuLieu, trong hàm: OnPaint
//    - Module_GiaoDien_7_4_CongCu_XuatTepPdf, trong hàm: OnPaint
//    - Module_KeoThaExcel, trong hàm: OnPaint
//
// 8. Hàm TronMau được gọi ở 2 tệp:
//    - Form7_5_CongCu_HuongDanPDF, trong hàm: Pha
//    - Module_GiaoDien_1_1_HeThong_DangNhap, trong hàm: Tron
//
// 9. Hàm VeHinhCSDL3D được gọi ở 1 tệp:
//    - Module_KeoThaExcel, trong hàm: OnPaint
//
// 10. Hàm VeHinhCSDLXanhLa được gọi ở 1 tệp:
//    - Module_GiaoDien_2_3_PhanLoai_NhapCBCS, trong hàm: DinhBoCucTong
// HẾT TÓM TẮT MODULE Module_HinhVe
using System.Drawing.Drawing2D;

namespace PhanMemThiDua2026
{
    // HÌNH HỌC DÙNG CHUNG để tự vẽ giao diện. Chỉ tạo đối tượng và trả về, KHÔNG giữ lại:
    // nơi gọi chịu trách nhiệm giải phóng GraphicsPath (using).
    // Các hàm bo góc KHÁC NHAU ở cách tính đường kính: chọn đúng hàm, đừng thay lẫn cho nhau.
    internal static class Module_HinhVe
    {
        /// <summary>Trộn màu a -> b theo t (0 = a, 1 = b); cắt phần lẻ, KHÔNG kẹp t, alpha = 255.</summary>
        public static Color TronMau(Color a, Color b, float t)
            => Color.FromArgb((int)(a.R + (b.R - a.R) * t), (int)(a.G + (b.G - a.G) * t), (int)(a.B + (b.B - a.B) * t));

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

        // Gắn vào sự kiện Paint của PictureBox (nhớ Invalidate khi Resize). Hình CSDL (3 tầng đĩa) màu xanh lá, vẽ vector nên nét ở mọi tỉ lệ màn hình
        public static void VeHinhCSDLXanhLa(object? sender, PaintEventArgs e)
        {
            if (sender is not Control c) return;
            float cao = Math.Min(c.ClientSize.Height - 2f, (c.ClientSize.Width - 2f) / 0.82f);
            if (cao < 16) return;
            float rong = cao * 0.82f, x = (c.ClientSize.Width - rong) / 2f, y = (c.ClientSize.Height - cao) / 2f;
            float matDia = rong * 0.34f;             // chiều cao hình elip mặt đĩa
            float tang = (cao - matDia) / 3f;        // chiều cao mỗi tầng
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using var than = new LinearGradientBrush(new RectangleF(x - 1, y, rong + 2, cao),
                Color.FromArgb(34, 197, 94), Color.FromArgb(21, 128, 61), LinearGradientMode.Horizontal);
            using var mat = new SolidBrush(Color.FromArgb(134, 239, 172));
            using var vien = new Pen(Color.White, Math.Max(1.5f, cao / 32f));
            using var den = new SolidBrush(Color.White);
            for (int i = 2; i >= 0; i--)             // vẽ từ tầng dưới lên
            {
                float tren = y + i * tang;
                using var dia = new GraphicsPath();
                dia.AddArc(x, tren, rong, matDia, 180, 180);
                dia.AddArc(x, tren + tang, rong, matDia, 0, 180);
                dia.CloseFigure();
                g.FillPath(than, dia);
                g.DrawArc(vien, x, tren + tang, rong, matDia, 0, 180);
                float cham = Math.Max(2.5f, tang * 0.24f);
                g.FillEllipse(den, x + rong * 0.16f, tren + matDia * 0.78f + tang * 0.28f, cham, cham);
            }
            g.FillEllipse(mat, x, y, rong, matDia);
        }

        /// <summary>
        /// Thay ảnh của PictureBox bằng hình CSDL 3D vẽ vector (nét ở mọi tỉ lệ màn hình): thi đua = xanh lá, khen thưởng = tím.
        /// </summary>
        public static void GanHinhCSDL(PictureBox pb, bool tim)
        {
            pb.Image = null;
            pb.BackColor = Color.Transparent;
            pb.Paint += (_, e) => VeHinhCSDL3D(e.Graphics, pb.ClientSize, tim);
            pb.Resize += (_, _) => pb.Invalidate();
        }

        // 3 tầng đĩa tách rời: thân đổ bóng trụ (tối - sáng - tối), mặt trên chuyển sắc, viền sáng mép trước, đèn LED, bóng đổ dưới đáy
        internal static void VeHinhCSDL3D(Graphics g, Size khung, bool tim)
        {
            float cao = Math.Min(khung.Height - 4f, (khung.Width - 4f) / 0.86f);
            cao = Math.Min(cao, 96f * g.DpiY / 96f);   // ô cao quá thì hình không phình theo
            if (cao < 16) return;
            float rong = cao * 0.84f, x = (khung.Width - rong) / 2f, y = (khung.Height - cao) / 2f;
            float matDia = rong * 0.34f, khe = cao * 0.035f;
            float than = (cao * 0.95f - matDia - 2 * khe) / 3f;   // chiều dày mỗi đĩa

            Color dam = tim ? Color.FromArgb(76, 29, 149) : Color.FromArgb(20, 83, 45);
            Color vua = tim ? Color.FromArgb(124, 58, 237) : Color.FromArgb(22, 163, 74);
            Color sang = tim ? Color.FromArgb(196, 181, 253) : Color.FromArgb(134, 239, 172);
            Color rat = tim ? Color.FromArgb(237, 233, 254) : Color.FromArgb(220, 252, 231);

            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Bóng đổ
            var vungBong = new RectangleF(x - rong * 0.04f, y + cao - matDia * 0.75f, rong * 1.08f, matDia * 0.8f);
            using (var p = new GraphicsPath())
            {
                p.AddEllipse(vungBong);
                using var bong = new PathGradientBrush(p) { CenterColor = Color.FromArgb(90, dam), SurroundColors = new[] { Color.FromArgb(0, dam) } };
                g.FillPath(bong, p);
            }

            using var chuyenThan = new LinearGradientBrush(new RectangleF(x - 1, y, rong + 2, cao), dam, dam, LinearGradientMode.Horizontal)
            {
                InterpolationColors = new ColorBlend
                {
                    Colors = new[] { dam, vua, sang, vua, dam },
                    Positions = new[] { 0f, 0.18f, 0.36f, 0.66f, 1f }
                }
            };
            using var mepSang = new Pen(Color.FromArgb(170, Color.White), Math.Max(1f, cao / 70f));

            for (int i = 2; i >= 0; i--)             // vẽ từ tầng dưới lên
            {
                float tren = y + i * (than + khe);
                using (var dia = new GraphicsPath())
                {
                    dia.AddArc(x, tren, rong, matDia, 180, -180);          // mép trước của mặt trên
                    dia.AddArc(x, tren + than, rong, matDia, 0, 180);      // mép trước của đáy
                    dia.CloseFigure();
                    g.FillPath(chuyenThan, dia);
                }
                using (var mat = new LinearGradientBrush(new RectangleF(x - 1, tren - 1, rong + 2, matDia + 2), rat, vua, 60f))
                    g.FillEllipse(mat, x, tren, rong, matDia);
                g.DrawArc(mepSang, x, tren, rong, matDia, 8, 164);

                float cham = Math.Max(2.5f, than * 0.22f), yCham = tren + matDia * 0.86f + (than - cham) / 2f;
                using var den = new SolidBrush(Color.White);
                g.FillEllipse(den, x + rong * 0.17f, yCham, cham, cham);
                g.FillEllipse(den, x + rong * 0.17f + cham * 1.7f, yCham + cham * 0.4f, cham, cham);
            }

            // Vệt sáng trên mặt đĩa trên cùng
            using var loa = new SolidBrush(Color.FromArgb(150, Color.White));
            g.FillEllipse(loa, x + rong * 0.18f, y + matDia * 0.14f, rong * 0.38f, matDia * 0.26f);
        }
    }
}
