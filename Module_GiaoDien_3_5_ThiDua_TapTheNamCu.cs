// TÓM TẮT MODULE Module_GiaoDien_3_5_ThiDua_TapTheNamCu (tự sinh bằng công cụ quét Roslyn E:\25. TomTatModule, không sửa tay, chạy lại công cụ để cập nhật)
// Khai báo: Module_GiaoDien_3_5_ThiDua_TapTheNamCu (static class)
// Được dùng ở 1 tệp: 1 form.
//    Các form gọi: Form3_5_ThiDua_TapTheNamCu
//
// 1. Hàm ApDung được gọi ở 1 tệp:
//    - Form3_5_ThiDua_TapTheNamCu, trong hàm: khởi tạo
// HẾT TÓM TẮT MODULE Module_GiaoDien_3_5_ThiDua_TapTheNamCu
using System.Diagnostics;
using G33 = PhanMemThiDua2026.Module_GiaoDien_3_3_ThiDua_TapThe;
namespace PhanMemThiDua2026
{
    // =====================================================================================
    //  GIAO DIỆN "KIỂU TRANG WEB" CHO Form3_5_ThiDua_TapTheNamCu — CHỈ TRÌNH BÀY, KHÔNG CÓ LOGIC NGHIỆP VỤ
    //  DÙNG CHUNG với Form3_3_ThiDua_TapThe (thi đua tập thể năm hiện tại): thẻ, bảng (khung bo tròn + vạch cột tiêu đề),
    //  nhãn, combo bo tròn, nút, thanh trạng thái đều gọi Module_GiaoDien_3_3_ThiDua_TapThe => 2 trang trông như một.
    //  Bố cục:
    //    [hình CSDL | 1. Chọn cơ sở dữ liệu (Chọn năm | Làm mới)]     — riêng năm cũ
    //    [Bảng thống kê phân loại thi đua tập thể năm cũ]              — co giãn
    //    [2. Cập nhật phân loại/danh hiệu (Đơn vị | Kỳ | Loại | Cập nhật) | 3. Lệnh điều hướng (Xóa | Xuất excel)]
    //                                                                    — cùng tỉ lệ 70/30, cùng chiều cao với Form3_3
    //  Mọi bước bọc try/catch: lỗi trình bày không bao giờ làm form không mở được.
    // =====================================================================================
    internal static class Module_GiaoDien_3_5_ThiDua_TapTheNamCu
    {
        private static readonly Color MauNen = Color.FromArgb(244, 246, 250);
        private const int CaoHangChonNam = 96;   // thẻ chọn năm (gồm khe 10px phía dưới), px thiết kế

        public static void ApDung(Form f)
        {
            Module_TamDungBoCuc.ChayKhongDanTrang(f, () =>
            {
                f.BackColor = MauNen;
                An(() => G33.BatDoubleBuffer(f, "tableLayoutPanel1", "tableLayoutPanel2", "tableLayoutPanel5", "tableLayoutPanel6", "tableLayoutPanel7"), "DoubleBuffer");
                An(() => DinhBoCuc(f), "BoCuc");
                An(() => BocCacThe(f), "CacThe");
                An(() => DinhTheChonNam(f), "TheChonNam");
                An(() => DinhTheCapNhat(f), "TheCapNhat");
                An(() => DinhTheDieuHuong(f), "TheDieuHuong");
                An(() => G33.BoTronCacCombo(f), "Combo");
                An(() => G33.BocLuoi(f, "Bảng thống kê phân loại thi đua tập thể năm cũ"), "Luoi");
                An(() => G33.DinhThanhTrangThai(f, "kryptonStatusStrip1"), "TrangThai");
            });
        }
        private static void An(Action viec, string ten)
        {
            try { viec(); }
            catch (Exception ex) { Debug.WriteLine($"[Module_GiaoDien_3_5_ThiDua_TapTheNamCu.{ten}] {ex.Message}"); }
        }
        private static T? Tim<T>(Control goc, string ten) where T : Control
            => goc.Controls.Find(ten, true).OfType<T>().FirstOrDefault();

        // ===================== BỐ CỤC TỔNG =====================
        private static void DinhBoCuc(Form f)
        {
            var t1 = Tim<TableLayoutPanel>(f, "tableLayoutPanel1");
            if (t1 != null)
            {
                t1.BackColor = MauNen;
                t1.Margin = new Padding(0);
                t1.Padding = new Padding(12, 10, 12, 6);
                t1.RowStyles.Clear();
                t1.RowStyles.Add(new RowStyle(SizeType.Absolute, G33.Px(f, CaoHangChonNam)));
                t1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
                t1.RowStyles.Add(new RowStyle(SizeType.Absolute, G33.CaoHangTheDuoi(f)));
            }
            // Hàng trên: [hình CSDL | thẻ chọn năm] — hình đứng ngoài thẻ, bên trái thẻ số 1
            var t2 = Tim<TableLayoutPanel>(f, "tableLayoutPanel2");
            if (t2 != null)
            {
                t2.BackColor = MauNen;
                t2.Margin = new Padding(0, 0, 0, G33.Px(f, 10));
                t2.ColumnStyles.Clear();
                t2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, G33.Px(f, 88)));
                t2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            }
            var t3 = Tim<TableLayoutPanel>(f, "tableLayoutPanel3");
            if (t3 != null)
            {
                t3.BackColor = MauNen;
                t3.Margin = new Padding(0);
            }
            // Hàng dưới: 2 thẻ 70/30 như Form3_3_ThiDua_TapThe
            var t7 = Tim<TableLayoutPanel>(f, "tableLayoutPanel7");
            if (t7 != null)
            {
                t7.BackColor = MauNen;
                t7.Margin = new Padding(0);
                t7.ColumnStyles.Clear();
                t7.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));
                t7.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            }
            var anh = Tim<PictureBox>(f, "pictureBox1");
            if (anh != null)
            {
                anh.Dock = DockStyle.Fill;
                anh.Margin = new Padding(0, 0, G33.Px(f, 10), 0);
            }
        }

        // ===================== THẺ =====================
        // GroupBox giữ lại (ẩn): code gốc đổi groupBox1.Text theo năm => thẻ tự đổi tiêu đề theo
        private static void BocCacThe(Form f)
        {
            var gbNam = Tim<GroupBox>(f, "groupBox1_TimKiemThongTinCBCS");
            if (gbNam != null) G33.ThayGroupBoxBangThe(gbNam, new Padding(0));
            var gbCapNhat = Tim<GroupBox>(f, "groupBox1");
            if (gbCapNhat != null) G33.ThayGroupBoxBangThe(gbCapNhat, new Padding(0, 6, 6, 0));
            var gbLenh = Tim<GroupBox>(f, "groupBox2");
            if (gbLenh != null) G33.ThayGroupBoxBangThe(gbLenh, new Padding(6, 6, 0, 0));
        }

        // ===================== THẺ 1: CHỌN NĂM =====================
        private static void DinhTheChonNam(Form f)
        {
            var t5 = Tim<TableLayoutPanel>(f, "tableLayoutPanel5");
            if (t5 != null)
            {
                t5.Margin = new Padding(0);
                t5.ColumnStyles.Clear();
                t5.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));                       // Chọn năm
                t5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));                  // combo năm
                t5.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, G33.Px(f, 150)));       // Làm mới
            }
            G33.DinhNhan(Tim<Label>(f, "label10"), dauHang: true);
            G33.KieuCombo(Tim<ComboBox>(f, "comboBox1_ChonCscdThiDuaTapTheNamCu"));
            G33.NutTrongO(f, "kryptonButton1_LamMoi", G33.NutTimDam, new Padding(14, 0, 0, 0));
        }

        // ===================== THẺ 2: CẬP NHẬT (y hệt Form3_3_ThiDua_TapThe) =====================
        private static void DinhTheCapNhat(Form f)
        {
            var t6 = Tim<TableLayoutPanel>(f, "tableLayoutPanel6");
            if (t6 != null)
            {
                t6.Margin = new Padding(0);
                t6.ColumnStyles.Clear();
                t6.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));                       // 0 Đơn vị
                t6.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));                   // 1 combo đơn vị
                t6.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));                       // 2 Kỳ
                t6.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33F));                   // 3 combo kỳ
                t6.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));                       // 4 Loại
                t6.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));                   // 5 combo loại
                t6.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, G33.Px(f, 130)));       // 6 nút Cập nhật
            }
            G33.DinhNhan(Tim<Label>(f, "label_DonVi"), dauHang: true);
            G33.DinhNhan(Tim<Label>(f, "label_Ky"));
            G33.DinhNhan(Tim<Label>(f, "label7"));
            foreach (var ten in new[] { "comboBox_ChonDonVi", "comboBox1_ChonThang", "comboBox_ChonPhanLoai" })
                G33.KieuCombo(Tim<ComboBox>(f, ten));
            G33.NutTrongO(f, "kryptonButton_CapNhatThiDuaTapTheNamCu", G33.NutTimDam, new Padding(14, 0, 0, 0));
        }

        // ===================== THẺ 3: LỆNH ĐIỀU HƯỚNG =====================
        private static void DinhTheDieuHuong(Form f)
        {
            var t4 = Tim<TableLayoutPanel>(f, "tableLayoutPanel4");
            if (t4 != null)
            {
                t4.Margin = new Padding(0);
                t4.ColumnStyles.Clear();
                t4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
                t4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            }
            G33.NutTrongO(f, "kryptonButton_XoaThiDuaTapThe", G33.NutDo, new Padding(0, 0, 6, 0));
            G33.NutTrongO(f, "kryptonButton_XuatTepExcel", G33.NutTim, new Padding(6, 0, 0, 0));
        }
    }
}
