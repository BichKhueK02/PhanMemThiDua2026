using Microsoft.Data.Sqlite;
using System.Globalization;
namespace PhanMemThiDua2026
{
    /// <summary>
    /// NƠI DUY NHẤT quyết định (chỉ chế độ CBCS): đơn vị nào là Ban chỉ huy và đơn vị đó được xét bao nhiêu đồng chí
    /// mỗi loại. Chọn đơn vị ở Form6_02_CaiDat_DanhSachDonVi, cách tính ở Form6_09_CaiDat_TyLeBanChiHuy; tờ trình (Module_XuatPhanLoai) và Trang chủ (Form1_06_HeThong_TrangChu) cùng gọi vào đây để ra một số.
    /// Hai cách tính, chỉ dùng MỘT:
    ///   TyLe    : theo tỷ lệ % quy định (bảng QuyDinhTyLe_BCH_CBCS: dòng = cá nhân Loại 1..Không PL, cột = tập thể được đề nghị).
    ///   SoLuong : tùy chỉnh, dùng đúng số đồng chí Loại 1 / Loại 2 / Loại 3 đã nhập, không phụ thuộc đề nghị tập thể.
    /// </summary>
    internal static class Module_ChiHuy
    {
        public const string DonViMacDinh = "BCH";
        public const string CachTyLe = "TyLe";
        public const string CachSoLuong = "SoLuong";
        // Giữ nguyên cách làm tròn cũ của tờ trình (2.5 -> 2).
        private const MidpointRounding CheDoLamTron = MidpointRounding.ToEven;
        private const int SoCot = 5;   // Loại 1, Loại 2, Loại 3, Loại 4, Không PL

        public enum CachTinh { TyLe, SoLuong }

        public readonly record struct ChiTieu(int Loai1, int Loai2, int Loai3, int Loai4, int KhongPL)
        {
            public int Tong => Loai1 + Loai2 + Loai3 + Loai4 + KhongPL;
        }

        public sealed class CauHinh
        {
            /// <summary>Tên đơn vị đã chọn ở Form6_02_CaiDat_DanhSachDonVi (nguyên văn). Rỗng = chưa chọn, dùng "BCH" như trước.</summary>
            public string DonVi { get; init; } = "";
            public CachTinh Cach { get; init; } = CachTinh.TyLe;
            public int SoLoai1 { get; init; }
            public int SoLoai2 { get; init; }
            public int SoLoai3 { get; init; }
            // [dòng cá nhân, cột tập thể], giá trị 0..1. Không đọc được bảng => Loại 1 = 50%, Loại 2 = 100% (như bản cũ).
            private readonly double[,] _tyLe = TyLeDuPhong();
            public CauHinh() { }
            internal CauHinh(double[,]? tyLe) { if (tyLe != null) _tyLe = tyLe; }

            public string TenDonVi => DonVi.Length > 0 ? DonVi : DonViMacDinh;

            public bool LaDonViChiHuy(string? ten) =>
                DonVi.Length == 0 ? Module_DonVi.LaBCH(ten) : Module_DonVi.CungDonVi(ten, DonVi);

            /// <summary>Số đồng chí chỉ huy được xét mỗi loại, theo quân số chỉ huy và đề nghị của tập thể.</summary>
            public ChiTieu TinhChiTieu(int quanSo, string? deNghiTapThe)
            {
                if (quanSo <= 0) return default;
                if (Cach == CachTinh.SoLuong) return new ChiTieu(SoLoai1, SoLoai2, SoLoai3, 0, 0);
                int c = CotTheoDeNghi(deNghiTapThe);
                return PhanBoTheoTyLe(quanSo, _tyLe[0, c], _tyLe[1, c], _tyLe[2, c], _tyLe[3, c], _tyLe[4, c]);
            }
        }

        /// <summary>Cột của bảng tỷ lệ ứng với đề nghị tập thể, nhận cả tên xét tháng (Loại 1..) lẫn xét năm (ĐVQT..).</summary>
        public static int CotTheoDeNghi(string? deNghi) => (deNghi ?? "").Trim().ToUpperInvariant() switch
        {
            "LOẠI 1" or "LOAI 1" or Module_HeThong.XLDV_DVQT or "DVQT" => 0,
            "LOẠI 2" or "LOAI 2" or Module_HeThong.XLDV_DVTT or "DVTT" => 1,
            "LOẠI 3" or "LOAI 3" or Module_HeThong.XLDV_HTNV => 2,
            "LOẠI 4" or "LOAI 4" or Module_HeThong.XLDV_KHTNV => 3,
            _ => 4
        };

        /// <summary>Thuật toán trích lập tầng theo tỷ lệ (nguyên công thức cũ của tờ trình).</summary>
        public static ChiTieu PhanBoTheoTyLe(int quanSo, double l1, double l2, double l3, double l4, double kpl)
        {
            if (quanSo <= 0) return default;
            int mocTranLoai2 = (int)Math.Round(quanSo * l2, CheDoLamTron);
            int so1 = (int)Math.Round(mocTranLoai2 * l1, CheDoLamTron);
            int so2 = Math.Max(0, mocTranLoai2 - so1);
            int mocTranLoai3 = (int)Math.Round(quanSo * l3, CheDoLamTron);
            int so3 = Math.Max(0, mocTranLoai3 - (so1 + so2));
            int mocTranLoai4 = (int)Math.Round(quanSo * l4, CheDoLamTron);
            int so4 = Math.Max(0, mocTranLoai4 - (so1 + so2 + so3));
            int soKpl = (int)Math.Round(quanSo * kpl, CheDoLamTron);
            // Bù trừ sai số làm tròn
            int tong = so1 + so2 + so3 + so4 + soKpl;
            if (tong != quanSo && tong > 0) so2 = Math.Max(0, so2 + (quanSo - tong));
            return new ChiTieu(so1, so2, so3, so4, soKpl);
        }

        /// <summary>Đọc cài đặt từ CSDL2 đang mở. CSDL chưa từng lưu cài đặt => "BCH" + cách tính theo tỷ lệ.</summary>
        public static CauHinh DocCauHinh(SqliteConnection conn)
        {
            double[,]? tyLe = DocTyLe(conn);
            if (!CoBang(conn, Module_CheDoDoiTuong.CBCS_CauHinhChiHuy)) return new CauHinh(tyLe);
            using var cmd = conn.CreateCommand();
            cmd.CommandText = $"SELECT DonViChiHuy, CachTinh, SoLoai1, SoLoai2, SoLoai3 FROM [{Module_CheDoDoiTuong.CBCS_CauHinhChiHuy}] WHERE ID = 1";
            using var rd = cmd.ExecuteReader();
            if (!rd.Read()) return new CauHinh(tyLe);
            string Chuoi(int i) => rd.IsDBNull(i) ? "" : Convert.ToString(rd.GetValue(i), CultureInfo.InvariantCulture)?.Trim() ?? "";
            int So(int i) => int.TryParse(Chuoi(i), NumberStyles.Integer, CultureInfo.InvariantCulture, out int n) ? Math.Max(0, n) : 0;
            string donVi = Chuoi(0);
            if (Module_BaoMatAES.LaChuoiMa(donVi))
            {
                donVi = (Module_BaoMatAES.GiaiMa(donVi) ?? "").Trim();
                if (donVi.Length == 0 || Module_BaoMatAES.LaChuoiMa(donVi))
                    throw new InvalidOperationException("Không giải mã được tên đơn vị Ban chỉ huy. Vào Cài đặt > Danh sách đơn vị để chọn lại.");
            }
            return new CauHinh(tyLe)
            {
                DonVi = donVi,
                Cach = Chuoi(1) == CachSoLuong ? CachTinh.SoLuong : CachTinh.TyLe,
                SoLoai1 = So(2),
                SoLoai2 = So(3),
                SoLoai3 = So(4)
            };
        }

        /// <summary>Đọc cài đặt từ CSDL2 của phần mềm; lỗi đọc => mặc định (chỉ dùng cho hiển thị, tờ trình tự mở kết nối).</summary>
        public static CauHinh DocCauHinhHienTai()
        {
            try
            {
                using var conn = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(Module_DanduongGPS.DuongDanCSDL2, chiDoc: true));
                conn.Open();
                return DocCauHinh(conn);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[Module_ChiHuy] " + ex.Message);
                return new CauHinh();
            }
        }

        /// <summary>Ghi đơn vị chỉ huy + cách tính (tên đơn vị được mã hóa). Tạo bảng nếu CSDL chưa có.</summary>
        public static void GhiCauHinh(SqliteConnection conn, SqliteTransaction tran, CauHinh ch)
        {
            string donViMa = MaHoaDonVi(ch.DonVi);
            using var cmd = conn.CreateCommand();
            cmd.Transaction = tran;
            cmd.CommandText = $@"{SqlTaoBang}
                INSERT OR REPLACE INTO [{Module_CheDoDoiTuong.CBCS_CauHinhChiHuy}] (ID, DonViChiHuy, CachTinh, SoLoai1, SoLoai2, SoLoai3)
                VALUES (1, @dv, @cach, @l1, @l2, @l3);";
            cmd.Parameters.AddWithValue("@dv", donViMa);
            cmd.Parameters.AddWithValue("@cach", ch.Cach == CachTinh.SoLuong ? CachSoLuong : CachTyLe);
            cmd.Parameters.AddWithValue("@l1", ch.SoLoai1);
            cmd.Parameters.AddWithValue("@l2", ch.SoLoai2);
            cmd.Parameters.AddWithValue("@l3", ch.SoLoai3);
            cmd.ExecuteNonQuery();
        }

        /// <summary>Chỉ đổi đơn vị chỉ huy (Form6_02_CaiDat_DanhSachDonVi), giữ nguyên cách tính và số lượng đã cài ở Form6_09_CaiDat_TyLeBanChiHuy.</summary>
        public static void GhiDonVi(SqliteConnection conn, SqliteTransaction tran, string donVi)
        {
            string donViMa = MaHoaDonVi(donVi);
            using var cmd = conn.CreateCommand();
            cmd.Transaction = tran;
            cmd.CommandText = $@"{SqlTaoBang}
                INSERT INTO [{Module_CheDoDoiTuong.CBCS_CauHinhChiHuy}] (ID, DonViChiHuy, CachTinh, SoLoai1, SoLoai2, SoLoai3)
                VALUES (1, @dv, @cach, 0, 0, 0)
                ON CONFLICT(ID) DO UPDATE SET DonViChiHuy = excluded.DonViChiHuy;";
            cmd.Parameters.AddWithValue("@dv", donViMa);
            cmd.Parameters.AddWithValue("@cach", CachTyLe);
            cmd.ExecuteNonQuery();
        }

        /// <summary>Quân số từng đơn vị trong danh sách CBCS (tên đã giải mã).</summary>
        public static Dictionary<string, int> DemQuanSoTheoDonVi(SqliteConnection conn)
        {
            var dem = new Dictionary<string, int>(Module_DonVi.SoSanhBang);
            var daGiaiMa = new Dictionary<string, string>(StringComparer.Ordinal);
            using var cmd = conn.CreateCommand();
            cmd.CommandText = $"SELECT DonVi FROM {Module_CheDoDoiTuong.DanhSach(CheDoDoiTuong.CBCS)}";
            using var rd = cmd.ExecuteReader();
            while (rd.Read())
            {
                string ma = rd.IsDBNull(0) ? "" : rd.GetValue(0)?.ToString() ?? "";
                if (ma.Length == 0) continue;
                if (!daGiaiMa.TryGetValue(ma, out var ten))
                {
                    ten = Module_BaoMatAES.LaChuoiMa(ma) ? (Module_BaoMatAES.GiaiMa(ma) ?? "").Trim() : ma.Trim();
                    daGiaiMa[ma] = ten;
                }
                if (ten.Length > 0) dem[ten] = dem.GetValueOrDefault(ten) + 1;
            }
            return dem;
        }

        private static string SqlTaoBang => $@"CREATE TABLE IF NOT EXISTS [{Module_CheDoDoiTuong.CBCS_CauHinhChiHuy}] (
                    ID INTEGER PRIMARY KEY, DonViChiHuy TEXT, CachTinh TEXT, SoLoai1 INTEGER, SoLoai2 INTEGER, SoLoai3 INTEGER);";

        private static string MaHoaDonVi(string donVi)
        {
            if (donVi.Length == 0) return "";
            string ma = Module_BaoMatAES.MaHoa(donVi);
            if (string.IsNullOrEmpty(ma)) throw new InvalidOperationException("Không mã hóa được tên đơn vị Ban chỉ huy.");
            return ma;
        }

        private static bool CoBang(SqliteConnection conn, string ten)
        {
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT 1 FROM sqlite_master WHERE type='table' AND name=$t LIMIT 1";
            cmd.Parameters.AddWithValue("$t", ten);
            return cmd.ExecuteScalar() != null;
        }

        private static double[,] TyLeDuPhong()
        {
            var t = new double[SoCot, SoCot];
            for (int c = 0; c < SoCot; c++) { t[0, c] = 0.50; t[1, c] = 1.00; }
            return t;
        }

        private static double[,]? DocTyLe(SqliteConnection conn)
        {
            try
            {
                var t = new double[SoCot, SoCot];
                using var cmd = conn.CreateCommand();
                cmd.CommandText = $"SELECT ID, Loai_1, Loai_2, Loai_3, Loai_4, Khong_PL FROM [{Module_CheDoDoiTuong.CBCS_QuyDinhTyLeBCH}] WHERE ID BETWEEN 1 AND 5";
                using var rd = cmd.ExecuteReader();
                while (rd.Read())
                {
                    int hang = rd.GetInt32(0) - 1;
                    for (int c = 0; c < SoCot; c++)
                    {
                        string s = (rd.IsDBNull(c + 1) ? "0" : rd.GetValue(c + 1)?.ToString() ?? "0").Replace("%", "");
                        t[hang, c] = (double.TryParse(s, out double v) ? v : 0) / 100.0;
                    }
                }
                return t;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[Module_ChiHuy] đọc tỷ lệ: " + ex.Message);
                return null;
            }
        }
    }
}
