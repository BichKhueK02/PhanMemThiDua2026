using Microsoft.Data.Sqlite;
using SQLitePCL;
using System.Runtime.InteropServices;
//TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026
namespace PhanMemThiDua2026
{
    /// <summary>
    /// "Vân tay" 64 bit của NỘI DUNG một truy vấn: đọc thẳng byte trong SQLite, không tạo chuỗi, không giải mã.
    /// Dùng để trang đang giữ dữ liệu trong RAM biết có cần nạp lại không (rẻ hơn nạp lại hàng chục lần).
    /// Khác Module_ChuKyCSDL (theo thuộc tính tệp): ghi vào bảng không liên quan KHÔNG làm đổi vân tay.
    /// </summary>
    internal static class Module_VanTayDuLieu
    {
        public const ulong KhoiDau = 14695981039346656037UL;
        private const ulong HeSo = 1099511628211UL;
        public static ulong Tron(ulong h, ulong giaTri)
        {
            h = (h ^ giaTri) * HeSo;
            return h ^ (h >> 29);
        }
        private static ulong TronByte(ulong h, ReadOnlySpan<byte> dl)
        {
            h = Tron(h, (ulong)dl.Length);
            var tu = MemoryMarshal.Cast<byte, ulong>(dl);
            for (int i = 0; i < tu.Length; i++) h = Tron(h, tu[i]);
            ulong duoi = 0;
            for (int i = tu.Length * sizeof(ulong); i < dl.Length; i++) duoi = (duoi << 8) | dl[i];
            return Tron(h, duoi);
        }
        public static ulong TronChuoi(ulong h, string? s) => TronByte(h, MemoryMarshal.AsBytes((s ?? "").AsSpan()));
        /// <summary>Vân tay của toàn bộ kết quả (tên cột + kiểu + giá trị từng ô). Lỗi đọc CSDL thì ném ra cho nơi gọi.</summary>
        public static ulong CuaTruyVan(string duongDan, string sql)
        {
            using var cn = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(duongDan));
            cn.Open();
            using var cmd = new SqliteCommand(sql, cn);
            using var rd = cmd.ExecuteReader();
            var lenh = rd.Handle!;
            int soCot = rd.FieldCount;
            ulong h = KhoiDau;
            for (int c = 0; c < soCot; c++) h = TronChuoi(h, rd.GetName(c));
            ulong soDong = 0;
            while (rd.Read())
            {
                for (int c = 0; c < soCot; c++)
                {
                    int kieu = raw.sqlite3_column_type(lenh, c);
                    h = Tron(h, (ulong)kieu);
                    if (kieu != raw.SQLITE_NULL) h = TronByte(h, raw.sqlite3_column_blob(lenh, c));
                }
                soDong++;
            }
            return Tron(h, soDong);
        }
    }
}
