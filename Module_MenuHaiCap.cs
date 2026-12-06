namespace PhanMemThiDua2026
{
    //TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026
    /// <summary>
    /// Kiểu dáng menu strip 2 cấp dùng chung cho vỏ Thi đua (Form3_1_ThiDua_Vo) và vỏ Khen thưởng (Form4_1_KhenThuong_Vo),
    /// cùng kiểu "tab" như Form2_1_PhanLoai_Vo: mục đang chọn chữ đậm + nền sáng.
    ///   Cấp 1: Năm hiện tại | Năm cũ.   Cấp 2: CBCS | Tập thể (mở cùng loại trang ở nhóm năm đang chọn).
    /// </summary>
    internal static class Module_MenuHaiCap
    {
        private static readonly Font _fontThuong = new("Segoe UI", 12F);
        private static readonly Font _fontDam = new("Segoe UI", 12F, FontStyle.Bold);
        private static readonly Color _mauNenCap1 = Color.FromArgb(192, 192, 255);
        private static readonly Color _mauNenCap2 = Color.FromArgb(214, 214, 255);
        /// <summary>Chữ tên mục menu của các form vỏ: xanh lá đậm (dùng chung cả 4 form vỏ).</summary>
        public static readonly Color MauChuXanhLa = Color.FromArgb(22, 128, 61);
        private static readonly Color _mauTabChon = Color.FromArgb(245, 243, 255);

        /// <summary>Đặt kiểu cho cả 2 thanh theo trang đang xem.</summary>
        public static void DatKieu(ToolStripMenuItem namHienTai, ToolStripMenuItem namCu,
                                   ToolStripMenuItem caNhan, ToolStripMenuItem tapThe,
                                   bool dangNamCu, bool dangTapThe)
        {
            Kieu(namHienTai, !dangNamCu, _mauNenCap1);
            Kieu(namCu, dangNamCu, _mauNenCap1);
            Kieu(caNhan, !dangTapThe, _mauNenCap2);
            Kieu(tapThe, dangTapThe, _mauNenCap2);
        }

        /// <summary>Thanh cấp 2 nhạt hơn cấp 1 để phân biệt 2 cấp.</summary>
        public static void TaoNenCap2(MenuStrip cap2) => cap2.BackColor = _mauNenCap2;

        /// <summary>Mục cấp 1 đứng riêng (vd Tra cứu quyết định): chữ đậm + nền sáng khi đang chọn.</summary>
        public static void DatKieuCap1(ToolStripMenuItem muc, bool chon) => Kieu(muc, chon, _mauNenCap1);

        private static void Kieu(ToolStripMenuItem muc, bool chon, Color mauNen)
        {
            muc.Font = chon ? _fontDam : _fontThuong;
            muc.ForeColor = MauChuXanhLa;
            muc.BackColor = chon ? _mauTabChon : mauNen;
        }
    }
}
