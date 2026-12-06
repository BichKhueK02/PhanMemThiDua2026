namespace PhanMemThiDua2026
{
    //TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026
    /// <summary>
    /// Chia độ rộng cột lưới (chế độ Fill) theo dữ liệu đang có: cột chữ dài được nhiều chỗ, cột ngắn (STT, ngày, số) vừa đủ nên không bị cắt.
    /// Chỉ đo tối đa SoDongMau dòng (dòng dài nhất trong mẫu) bằng TextRenderer nên lưới nhiều nghìn dòng vẫn nhanh.
    /// Chỉ đặt FillWeight/MinimumWidth, không đổi dữ liệu, không ghi gì ra ngoài.
    /// </summary>
    internal static class Module_ChiaCotTheoDuLieu
    {
        private const int SoDongMau = 400;
        private const int RongToiDa = 380;      // một cột không đòi quá mức này (chữ quá dài sẽ tự cắt bằng "…")
        private const int LeTrongO = 22;        // lề trái/phải của ô + viền + dự phòng DPI
        private const int RongToiThieuCotNgan = 110;

        public static void Ap(DataGridView luoi, Font? fontDuLieu = null, Font? fontTieuDe = null)
        {
            if (luoi.IsDisposed || luoi.AutoSizeColumnsMode != DataGridViewAutoSizeColumnsMode.Fill) return;
            var fd = fontDuLieu ?? luoi.DefaultCellStyle.Font ?? luoi.Font;
            var ft = fontTieuDe ?? luoi.ColumnHeadersDefaultCellStyle.Font ?? fd;
            int soDong = luoi.Rows.Count;
            int buoc = Math.Max(1, soDong / SoDongMau);
            const TextFormatFlags Co = TextFormatFlags.NoPadding | TextFormatFlags.SingleLine;

            var can = new List<(DataGridViewColumn Cot, int Rong)>();
            foreach (DataGridViewColumn cot in luoi.Columns)
            {
                if (!cot.Visible) continue;
                int rong = 0;
                for (int r = 0; r < soDong; r += buoc)
                {
                    string chu = luoi.Rows[r].Cells[cot.Index].FormattedValue?.ToString() ?? "";
                    if (chu.Length == 0) continue;
                    rong = Math.Max(rong, TextRenderer.MeasureText(chu, fd, Size.Empty, Co).Width);
                }
                // Tiêu đề được phép xuống dòng: chỉ cần chứa được từ dài nhất
                int rongTieuDe = 0;
                foreach (string tu in (cot.HeaderText ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries))
                    rongTieuDe = Math.Max(rongTieuDe, TextRenderer.MeasureText(tu, ft, Size.Empty, Co).Width);
                rong = Math.Min(Math.Max(rong, rongTieuDe) + LeTrongO, RongToiDa);
                can.Add((cot, Math.Max(rong, 40)));
            }
            if (can.Count == 0) return;

            luoi.SuspendLayout();
            try
            {
                foreach (var (cot, rong) in can)
                {
                    cot.MinimumWidth = Math.Min(rong, RongToiThieuCotNgan);   // cột ngắn không bao giờ bị ép nhỏ hơn dữ liệu
                    cot.FillWeight = rong;                                     // phần còn lại chia theo tỷ lệ độ dài dữ liệu
                }
            }
            finally { luoi.ResumeLayout(); }
        }
    }
}
