using System.Diagnostics;
using System.Globalization;
using Microsoft.Data.Sqlite;
namespace PhanMemThiDua2026
{
    /// <summary>
    /// Ghi nhớ cỡ chữ ô soạn văn bản (nút Tăng/Giảm cỡ chữ) của từng form, để lần mở sau không phải chỉnh lại.
    /// Lưu ở csdl2.db, bảng CoChuVanBan_HeThong (mỗi form 1 dòng, khóa = tên form). Dùng chung cho mọi chế độ đối tượng.
    /// CSDL cũ chưa có bảng => tự tạo khi đọc/ghi (CREATE TABLE IF NOT EXISTS). Mọi lỗi đều không ném ra ngoài.
    /// </summary>
    internal static class Module_CoChuVanBan
    {
        public const string TenBang = "CoChuVanBan_HeThong";
        public const string Form42_QuanLyBaNhat = "Form42";
        public const string Form43_TomTatBaNhat = "Form43";
        public const string Form44_SoVangBaNhat = "Form44";
        public const string Form56_TomTatTapThe = "Form56";
        public const string Form49_KhenThuongTapThe = "Form49";
        public const string Form51_KhenThuongTapTheNamCu = "Form51";
        private const string SqlTaoBang = @"
            CREATE TABLE IF NOT EXISTS CoChuVanBan_HeThong(TenForm TEXT PRIMARY KEY, CoChu REAL NOT NULL);";

        /// <summary>Tạo bảng nếu chưa có (tương thích CSDL cũ) trên kết nối đang mở.</summary>
        public static void TaoBang(SqliteConnection cn, SqliteTransaction? tran = null)
        {
            using var cmd = cn.CreateCommand();
            cmd.Transaction = tran;
            cmd.CommandText = SqlTaoBang;
            cmd.ExecuteNonQuery();
        }

        /// <summary>Đọc cỡ chữ đã lưu của form. Chưa lưu / lỗi / ngoài [min, max] => null (giữ cỡ chữ mặc định của form).</summary>
        public static float? Doc(string tenForm, float min, float max)
        {
            try
            {
                string duongDan = Module_DanduongGPS.DuongDanCSDL2;
                if (string.IsNullOrWhiteSpace(duongDan) || !File.Exists(duongDan)) return null;
                using var cn = Module_KetNoiCSDL.MoKetNoi(duongDan, khongTaoMoi: true, thoiGianCho: 5);
                TaoBang(cn);
                using var cmd = cn.CreateCommand();
                cmd.CommandText = "SELECT CoChu FROM CoChuVanBan_HeThong WHERE TenForm = @f LIMIT 1;";
                cmd.Parameters.AddWithValue("@f", tenForm);
                object? kq = cmd.ExecuteScalar();
                if (kq == null || kq == DBNull.Value) return null;
                float coChu = Convert.ToSingle(kq, CultureInfo.InvariantCulture);
                return coChu >= min && coChu <= max ? coChu : null;
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[CoChuVanBan] Đọc: " + ex.Message);
                return null;
            }
        }

        /// <summary>Ghi (upsert) cỡ chữ của form. Lỗi => chỉ ghi Debug, không làm phiền người dùng.</summary>
        public static void Ghi(string tenForm, float coChu)
        {
            try
            {
                string duongDan = Module_DanduongGPS.DuongDanCSDL2;
                if (string.IsNullOrWhiteSpace(duongDan) || !File.Exists(duongDan)) return;
                using var cn = Module_KetNoiCSDL.MoKetNoi(duongDan, khongTaoMoi: true, thoiGianCho: 5);
                TaoBang(cn);
                using var cmd = cn.CreateCommand();
                cmd.CommandText = "INSERT INTO CoChuVanBan_HeThong (TenForm, CoChu) VALUES (@f, @c) " +
                                  "ON CONFLICT(TenForm) DO UPDATE SET CoChu = excluded.CoChu;";
                cmd.Parameters.AddWithValue("@f", tenForm);
                cmd.Parameters.AddWithValue("@c", (double)coChu);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[CoChuVanBan] Ghi: " + ex.Message);
            }
        }
    }
}
