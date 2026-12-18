// TÓM TẮT MODULE Module_DamBaoCauTruc (tự sinh bằng công cụ quét Roslyn E:\25. TomTatModule, không sửa tay, chạy lại công cụ để cập nhật)
// Khai báo: Module_DamBaoCauTruc (static class)
// Được dùng ở 3 tệp: 3 module.
//    Các module gọi: Module_BangKhenThuong, Module_CheDoDoiTuong, Module_DanduongGPS
//
// 1. Hàm BoSungCotThieu được gọi ở 2 tệp:
//    - Module_BangKhenThuong, trong hàm: DamBaoMotBang
//    - Module_CheDoDoiTuong, trong hàm: DamBaoMotTep
//
// 2. Hàm DamBaoTatCa được gọi ở 1 tệp:
//    - Module_DanduongGPS, trong hàm: NapLaiDuongDan
// HẾT TÓM TẮT MODULE Module_DamBaoCauTruc
using System.Diagnostics;
using Microsoft.Data.Sqlite;
namespace PhanMemThiDua2026
{
    /// <summary>
    /// Bảo đảm CSDL (csdl2, csdl3, csdl4) có ĐỦ BẢNG cho bản phần mềm hiện tại.
    ///
    /// CSDL triển khai từ bản cũ (copy sang máy khác, khôi phục, chuyển giao) có thể thiếu bảng mà bản mới cần.
    /// Phần lớn bảng đã có mã tự tạo rải rác ở từng form; module này gom lại để chạy MỘT LẦN lúc nạp đường dẫn CSDL
    /// (Module_DanduongGPS.NapLaiDuongDan), không phải đợi người dùng mở đúng form mới tạo.
    ///
    /// Quy ước:
    ///  - Chỉ TẠO bảng còn thiếu (CREATE TABLE IF NOT EXISTS); không sửa bảng hay dữ liệu đang có.
    ///    Ngoại lệ duy nhất: bảng đã ngừng dùng hẳn (Module_CheDoDoiTuong.BangThuaCSDL2) thì xóa khi gặp.
    ///  - Kiểm tra tên bảng trong sqlite_master trước; đủ bảng thì không ghi gì vào tệp (tệp không đổi, manifest không báo).
    ///  - Phải chạy SAU Module_TenCotKhongDau.ChuanHoaTatCa (đổi tên bảng cũ -> tên mới), nếu không bảng mới trống sẽ chặn dữ liệu cũ.
    ///  - csdl1 (tài khoản, khóa, token) KHÔNG nằm ở đây: bảng trống không thay được dữ liệu bảo mật.
    ///  - Mọi lỗi chỉ ghi Debug, không ném ra ngoài (CSDL đang bị khóa thì lần khởi động/nạp lại sau sẽ thử lại).
    /// </summary>
    internal static class Module_DamBaoCauTruc
    {
        /// <summary>(tên bảng, lệnh tạo bảng, lệnh gieo dòng mặc định - chạy ngay sau khi bảng VỪA được tạo; null nếu không cần).</summary>
        private readonly record struct Bang(string Ten, string Tao, string? Gieo = null);

        private static readonly Bang[] BangCSDL2 =
        {
            new("CaiDat_AnhDaiDien", @"CREATE TABLE IF NOT EXISTS ""CaiDat_AnhDaiDien"" (""ID"" INTEGER NOT NULL, ""HinhAnh"" TEXT, PRIMARY KEY(""ID"" AUTOINCREMENT))"),
            new(Module_XuatBienBan.BangCanBoLapDanhSach, Module_XuatBienBan.TaoBangCanBoLapDanhSach),
            new("CauHinh_BCH_CBCS", @"CREATE TABLE IF NOT EXISTS [CauHinh_BCH_CBCS] (ID INTEGER PRIMARY KEY, DonViChiHuy TEXT, CachTinh TEXT, SoLoai1 INTEGER, SoLoai2 INTEGER, SoLoai3 INTEGER)"),
            new("CauHinh_TuDongThuGonMenu", "CREATE TABLE IF NOT EXISTS CauHinh_TuDongThuGonMenu(ID INTEGER PRIMARY KEY, TuDongThuGon INTEGER NOT NULL DEFAULT 0)"),
            new("CheDo_XemHuongDan", "CREATE TABLE IF NOT EXISTS CheDo_XemHuongDan(ID INTEGER PRIMARY KEY, CheDoXem_HuongDanSD TEXT)"),
            new("CheDo_XetThiDuaNam_CBCS", @"CREATE TABLE IF NOT EXISTS ""CheDo_XetThiDuaNam_CBCS"" (""ID"" INTEGER NOT NULL, ""ChoPhepCheDoXetThiDuaNam"" TEXT, PRIMARY KEY(""ID""))"),
            new("CoChuVanBan_HeThong", "CREATE TABLE IF NOT EXISTS CoChuVanBan_HeThong(TenForm TEXT PRIMARY KEY, CoChu REAL NOT NULL)"),
            new("DanhSachDonVi_CapTrucThuoc", @"CREATE TABLE IF NOT EXISTS ""DanhSachDonVi_CapTrucThuoc"" (""ID"" INTEGER NOT NULL, ""STT"" INTEGER, ""TenDonVi"" TEXT, ""KyHieu"" TEXT, ""ThoiGian"" TEXT, PRIMARY KEY(""ID"" AUTOINCREMENT))"),
            new("DanhSach_ChucVu", @"CREATE TABLE IF NOT EXISTS ""DanhSach_ChucVu"" (""ID"" INTEGER NOT NULL, ""Ten_ChucVu"" TEXT, ""ThoiGian"" TEXT, PRIMARY KEY(""ID"" AUTOINCREMENT))"),
            new("DanhSach_DonViBanHanhToTrinh", @"CREATE TABLE IF NOT EXISTS ""DanhSach_DonViBanHanhToTrinh"" (""ID"" INTEGER NOT NULL, ""TenDonVi"" TEXT, PRIMARY KEY(""ID"" AUTOINCREMENT))"),
            new("DanhSach_Nhap", @"CREATE TABLE IF NOT EXISTS ""DanhSach_Nhap"" (""ID"" INTEGER, ""STT"" INTEGER NOT NULL DEFAULT 0, ""HoVaTen"" TEXT NOT NULL, ""SoHieu"" TEXT NOT NULL, ""NamSinh"" TEXT NOT NULL, ""QueQuan"" TEXT, ""NgayVaoCAND"" TEXT, ""CapBac"" TEXT, ""ChucVu"" TEXT, ""DonVi"" TEXT, ""PhanLoai"" TEXT, ""GhiChu"" TEXT, ""ThuTuSapXep"" INTEGER NOT NULL DEFAULT 0, ""ThoiGianTao"" TEXT NOT NULL, ""ThoiGianCapNhat"" TEXT, PRIMARY KEY(""ID"" AUTOINCREMENT))"),
            new("KieuGiaoDien_HeThong", @"CREATE TABLE IF NOT EXISTS ""KieuGiaoDien_HeThong"" (""ID"" INTEGER, ""KieuGiaoDien"" TEXT, PRIMARY KEY(""ID""))"),
            new("KieuIcon_HeThong", "CREATE TABLE IF NOT EXISTS KieuIcon_HeThong(ID INTEGER PRIMARY KEY, KieuIcon TEXT)"),
            new("KyHieu_DonVi", @"CREATE TABLE IF NOT EXISTS ""KyHieu_DonVi"" (""ID"" INTEGER NOT NULL, ""KyHieu_TrungDoan"" TEXT, ""KyHieu_TieuDoan"" TEXT, PRIMARY KEY(""ID"" AUTOINCREMENT))"),
            new("MauSacMenuHeThong", @"CREATE TABLE IF NOT EXISTS ""MauSacMenuHeThong"" (""ID"" INTEGER NOT NULL, ""MauSacNguoiDungChon"" TEXT, PRIMARY KEY(""ID""))"),
            new("NamHeThong", @"CREATE TABLE IF NOT EXISTS ""NamHeThong"" (""ID"" INTEGER, ""NAM"" INTEGER, PRIMARY KEY(""ID""))"),
            new("NamHeThong_TuDong", "CREATE TABLE IF NOT EXISTS NamHeThong_TuDong(ID INTEGER PRIMARY KEY, NamDaXet INTEGER)"),
            new("PhienBan_DoiTuong", @"CREATE TABLE IF NOT EXISTS ""PhienBan_DoiTuong"" (""ID"" INTEGER NOT NULL, ""DoiTuong"" TEXT, PRIMARY KEY(""ID"" AUTOINCREMENT))"),
            new("QuyDinhTyLe_BCH_CBCS", @"CREATE TABLE IF NOT EXISTS ""QuyDinhTyLe_BCH_CBCS"" (""ID"" INTEGER NOT NULL, ""TenLoaiTapThe"" TEXT, ""Loai_1"" TEXT, ""Loai_2"" TEXT, ""Loai_3"" TEXT, ""Loai_4"" TEXT, ""Khong_PL"" TEXT, PRIMARY KEY(""ID"" AUTOINCREMENT))"),
            new("QuyDinhTyLe_XetThiDuaNam_CBCS", @"CREATE TABLE IF NOT EXISTS ""QuyDinhTyLe_XetThiDuaNam_CBCS"" (""ID"" INTEGER NOT NULL, ""TyLe_CSTD"" TEXT, ""TyLe_CSTT"" TEXT, ""TyLe_HTNV"" TEXT, PRIMARY KEY(""ID"" AUTOINCREMENT))"),
            // Tên cột đã không dấu (Module_TenCotKhongDau); CSDL cũ có bảng với cột có dấu đã được đổi tên trước khi tới đây
            new("SuKien_ThoatPhanMem", @"CREATE TABLE IF NOT EXISTS SuKien_ThoatPhanMem (ID INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT, ""SuKien_DuocChon"" TEXT)"),
            new("ThangHeThong", @"CREATE TABLE IF NOT EXISTS ""ThangHeThong"" (""ID"" INTEGER, ""Thang"" TEXT, PRIMARY KEY(""ID""))"),
            new("ThongTin", @"CREATE TABLE IF NOT EXISTS ""ThongTin"" (""ID"" INTEGER NOT NULL, ""TenTrungDoan"" TEXT, ""TenTieuDoan"" TEXT, ""TomTatGhiChu"" TEXT, ""SoLanChoPhepHienThi"" TEXT, ""ChoPhepGoiYMatKhau"" TEXT, ""ChonDuongDanXuatTep"" TEXT, ""DiaDiem"" TEXT, ""Ngay"" TEXT, ""Thang"" TEXT, ""Nam"" TEXT, ""ChiHuyD"" TEXT, ""LoaiDeNghi"" TEXT, ""PTLoai1"" TEXT, ""PTLoai2"" TEXT, ""PTLoai3"" TEXT, ""ChonDanhSachXuat"" TEXT, ""Chex_MoiThuMucXuat"" TEXT, ""LinkLabel1_DangKyTaiKhoanMoi"" TEXT, ""textBox1_TenTrungDoanDong1"" TEXT, ""ChoPhepDupChuotVaoAnh_GoiYMatKhau"" TEXT, ""KyHieuBaoCao"" TEXT, ""TuDongGanNgayThangNamHienTai"" TEXT, PRIMARY KEY(""ID"" AUTOINCREMENT))",
                "INSERT OR IGNORE INTO \"ThongTin\" (ID) VALUES (1)"),
            new("TinhVaThanhPho", "CREATE TABLE IF NOT EXISTS TinhVaThanhPho (ID INTEGER NOT NULL, TenTinhVaThanhPho TEXT, ThoiGian TEXT, PRIMARY KEY (ID))"),
            new("Welcome", @"CREATE TABLE IF NOT EXISTS ""Welcome"" (""ID"" INTEGER NOT NULL, ""TrangThai"" TEXT, PRIMARY KEY(""ID"" AUTOINCREMENT))"),
        };

        private static readonly Bang[] BangCSDL3 =
        {
            new("LichSuNapDuLieu", "CREATE TABLE IF NOT EXISTS LichSuNapDuLieu (ID INTEGER NOT NULL PRIMARY KEY, PhienBanSaoLuu TEXT, ThoiGianNap TEXT)"),
            new("NhatKyUngDung", @"CREATE TABLE IF NOT EXISTS ""NhatKyUngDung"" (""ID"" INTEGER NOT NULL, ""ThoiGian"" TEXT, ""TenMay"" TEXT, ""ID_CPU"" TEXT, ""TaiKhoan"" TEXT, ""HanhDong"" TEXT, ""GhiChu"" TEXT, PRIMARY KEY(""ID"" AUTOINCREMENT))"),
            new("SystemInfo", "CREATE TABLE IF NOT EXISTS SystemInfo (Key TEXT PRIMARY KEY, Value TEXT)"),
            new("TuDong_XoaNhatKy", @"CREATE TABLE IF NOT EXISTS ""TuDong_XoaNhatKy"" (""ID"" INTEGER NOT NULL, ""Chon_GiaiTri"" TEXT, PRIMARY KEY(""ID"" AUTOINCREMENT))"),
        };

        // Chỉ mục của các bản trước, không câu truy vấn nào dùng tới: cột lọc đều mã hóa (nonce ngẫu nhiên) hoặc không có
        // câu WHERE/ORDER BY theo cột đó; tra cứu thật đi theo khóa chính ID. Chỉ thêm khóa chính, đừng thêm chỉ mục
        // khi chưa có câu lệnh dùng được nó (kiểm bằng EXPLAIN QUERY PLAN).
        private static readonly string[] ChiMucThuaCSDL2 = { "idx_DonVi_Ten" };   // UNIQUE trên bản mã => không bao giờ chặn được trùng tên
        private static readonly string[] ChiMucThuaCSDL3 = { "IDX_NhatKy_ThoiGian", "IDX_NhatKy_TaiKhoan" };
        private static readonly string[] ChiMucThuaCSDL4 = { "idx_SoHieu_ThiDua", "idx_kt_tentapthe", "idx_kt_tentapthe_tanbinh", "idx_kt_tentapthe_hocvien",
            "idx_SoHieu_DanhSach", "IX_HoSoTepMaHoa_MaHoSo", "IX_HoSoTepMaHoa_Nam_Loai" };   // 3 cái cuối: trên bảng chết csdl4.DanhSach/HoSoTepMaHoa của bản rất cũ

        private static readonly Lock _khoa = new();

        /// <summary>
        /// Tạo mọi bảng còn thiếu của csdl2/csdl3/csdl4 theo đường dẫn hiện tại. Gọi sau Module_TenCotKhongDau.ChuanHoaTatCa.
        /// Trả về danh sách "csdlN: tên bảng" đã tạo mới và "csdlN: xóa tên bảng" đã xóa (rỗng nếu CSDL đã đúng).
        /// </summary>
        public static List<string> DamBaoTatCa()
        {
            DonChiMucCu("csdl1", Module_DanduongGPS.DuongDanCSDL1, Array.Empty<string>());
            return DamBaoTatCa(Module_DanduongGPS.DuongDanCSDL2, Module_DanduongGPS.DuongDanCSDL3, Module_DanduongGPS.DuongDanCSDL4);
        }

        /// <summary>Như <see cref="DamBaoTatCa()"/> nhưng chỉ định đường dẫn từng CSDL (dùng cho kiểm thử trên tệp tạm).</summary>
        internal static List<string> DamBaoTatCa(string? db2, string? db3, string? db4)
        {
            var daTao = new List<string>();
            lock (_khoa)
            {

                // CSDL2: bảng không theo chế độ + bảng CBCS + bảng Tân binh/Học viên (hàm có sẵn của Module_CheDoDoiTuong)
                DamBaoDanhSach("csdl2", db2, BangCSDL2, daTao);
                BoBangThua("csdl2", db2, Module_CheDoDoiTuong.BangThuaCSDL2, daTao);
                Chay("csdl2/CBCS", () => Module_CheDoDoiTuong.DamBaoBangCBCS(db2));
                foreach (CheDoDoiTuong c in Enum.GetValues<CheDoDoiTuong>())
                    Chay("csdl2+4/" + c, () => Module_CheDoDoiTuong.DamBaoBang(c, db2, db4));   // gồm bỏ qua cảnh báo, khen thưởng (csdl4)

                // CSDL3: nhật ký
                DamBaoDanhSach("csdl3", db3, BangCSDL3, daTao);

                // CSDL4: thi đua tháng CBCS (bảng Tân binh/Học viên do DamBaoBang ở trên) + phân loại tập thể
                DamBaoCSDL4(db4, daTao);

                DonChiMucCu("csdl2", db2, ChiMucThuaCSDL2);
                DonChiMucCu("csdl3", db3, ChiMucThuaCSDL3);
                DonChiMucCu("csdl4", db4, ChiMucThuaCSDL4);
            }
            if (daTao.Count > 0)
                Debug.WriteLine("[DamBaoCauTruc] Đã tạo bảng còn thiếu: " + string.Join(", ", daTao));
            return daTao;
        }

        private static void Chay(string nhan, Action viec)
        {
            try { viec(); }
            catch (Exception ex) { Debug.WriteLine($"[DamBaoCauTruc] {nhan}: {ex.Message}"); }
        }

        private static SqliteConnection? Mo(string? db)
        {
            if (string.IsNullOrWhiteSpace(db) || !File.Exists(db)) return null;
            return Module_KetNoiCSDL.MoKetNoi(db, thoiGianCho: 10);
        }

        private static HashSet<string> TenBangCo(SqliteConnection cn) => TenBangCo(cn, null);

        private static void Thuc(SqliteConnection cn, SqliteTransaction? tran, string sql)
        {
            using var cmd = cn.CreateCommand();
            cmd.Transaction = tran;
            cmd.CommandText = sql;
            cmd.ExecuteNonQuery();
        }

        private static void DamBaoDanhSach(string nhan, string? db, Bang[] danhSach, List<string> daTao)
        {
            try
            {
                using var cn = Mo(db);
                if (cn == null) return;
                var co = TenBangCo(cn);
                var thieu = danhSach.Where(b => !co.Contains(b.Ten)).ToList();
                if (thieu.Count > 0)
                {
                    using (var tran = cn.BeginTransaction())
                    {
                        foreach (var b in thieu)
                        {
                            Thuc(cn, tran, b.Tao);
                            if (b.Gieo != null) Thuc(cn, tran, b.Gieo);
                            daTao.Add(nhan + ": " + b.Ten);
                        }
                        tran.Commit();
                    }
                }
                // Bảng có sẵn (CSDL bản cũ) nhưng thiếu cột mới => thêm cột. Đủ cột thì không ghi gì vào tệp.
                BoSungCotThieu(cn, null, danhSach.Select(b => b.Tao), nhan, daTao);
            }
            catch (Exception ex) { Debug.WriteLine($"[DamBaoCauTruc] {nhan}: {ex.Message}"); }
        }

        /// <summary>
        /// Bổ sung CỘT còn thiếu cho các bảng ĐÃ CÓ trong tệp, theo đúng lệnh CREATE TABLE chuẩn của bản hiện tại.
        /// Lược đồ chuẩn lấy bằng cách chạy các lệnh đó trên CSDL tạm trong RAM rồi đọc PRAGMA table_info, nên không phải
        /// khai báo cột lần thứ hai. Chỉ ALTER TABLE ... ADD COLUMN (giữ nguyên dữ liệu; cột mới = NULL hoặc giá trị mặc định);
        /// không xóa / đổi kiểu / đổi tên cột nào. Bảng chưa có trong tệp thì bỏ qua (việc tạo bảng do nơi gọi lo).
        /// Cột khóa chính không thêm được bằng ALTER => bỏ qua. Cột NOT NULL không có DEFAULT thì thêm thành cột cho phép NULL
        /// (SQLite không cho thêm cột NOT NULL thiếu DEFAULT vào bảng đã có dòng).
        /// Phải gọi SAU các bước đổi tên bảng/cột cũ (Module_TenCotKhongDau) và nâng cấp lược đồ (Module_LichXet.NangCapBang),
        /// nếu không cột mới trống sẽ được thêm trước khi dữ liệu cũ kịp chuyển sang.
        /// </summary>
        internal static void BoSungCotThieu(SqliteConnection cn, SqliteTransaction? tran, IEnumerable<string> lenhTao, string nhan, List<string>? daThem)
        {
            using var mau = new SqliteConnection("Data Source=:memory:");
            mau.Open();
            foreach (string sql in lenhTao)
            {
                try { Thuc(mau, null, sql); }
                catch (Exception ex) { Debug.WriteLine($"[DamBaoCauTruc] {nhan} lược đồ mẫu: {ex.Message}"); }
            }
            var bangMau = TenBangCo(mau);
            var coTrongTep = TenBangCo(cn, tran);
            if (tran == null)
            {
                // Đọc trước, chỉ mở giao dịch khi thật sự có cột cần thêm
                var canThem = new List<string>();
                foreach (string bang in bangMau)
                    if (coTrongTep.Contains(bang)) canThem.AddRange(LenhThemCot(mau, cn, null, bang));
                if (canThem.Count == 0) return;
                using var tx = cn.BeginTransaction();
                foreach (string sql in canThem) Thuc(cn, tx, sql);
                tx.Commit();
                daThem?.AddRange(canThem.Select(s => nhan + ": " + s));
                return;
            }
            foreach (string bang in bangMau)
            {
                if (!coTrongTep.Contains(bang)) continue;
                foreach (string sql in LenhThemCot(mau, cn, tran, bang))
                {
                    Thuc(cn, tran, sql);
                    daThem?.Add(nhan + ": " + sql);
                }
            }
        }

        private static HashSet<string> TenBangCo(SqliteConnection cn, SqliteTransaction? tran)
        {
            var kq = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            using var cmd = cn.CreateCommand();
            cmd.Transaction = tran;
            cmd.CommandText = "SELECT name FROM sqlite_master WHERE type='table'";
            using var rd = cmd.ExecuteReader();
            while (rd.Read()) kq.Add(rd.GetString(0));
            return kq;
        }

        /// <summary>Các lệnh ALTER TABLE ADD COLUMN để bảng <paramref name="bang"/> trong tệp có đủ cột như bảng mẫu.</summary>
        private static List<string> LenhThemCot(SqliteConnection mau, SqliteConnection cn, SqliteTransaction? tran, string bang)
        {
            var coSan = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            using (var cmd = cn.CreateCommand())
            {
                cmd.Transaction = tran;
                cmd.CommandText = "SELECT name FROM pragma_table_info(@b)";
                cmd.Parameters.AddWithValue("@b", bang);
                using var rd = cmd.ExecuteReader();
                while (rd.Read()) coSan.Add(rd.GetString(0));
            }
            var kq = new List<string>();
            if (coSan.Count == 0) return kq;
            using (var cmd = mau.CreateCommand())
            {
                cmd.CommandText = "SELECT name, type, \"notnull\", dflt_value, pk FROM pragma_table_info(@b)";
                cmd.Parameters.AddWithValue("@b", bang);
                using var rd = cmd.ExecuteReader();
                while (rd.Read())
                {
                    string ten = rd.GetString(0);
                    if (coSan.Contains(ten) || rd.GetInt64(4) > 0) continue;
                    string kieu = rd.IsDBNull(1) ? "" : rd.GetString(1);
                    string? macDinh = rd.IsDBNull(3) ? null : rd.GetString(3);
                    string rangBuoc = macDinh == null ? "" : (rd.GetInt64(2) != 0 ? " NOT NULL" : "") + " DEFAULT " + macDinh;
                    kq.Add($"ALTER TABLE \"{bang.Replace("\"", "\"\"")}\" ADD COLUMN \"{ten.Replace("\"", "\"\"")}\" {kieu}{rangBuoc}".TrimEnd());
                }
            }
            return kq;
        }

        /// <summary>
        /// Xóa chỉ mục thừa và bảng thống kê cũ (sqlite_stat1, do ANALYZE của bản trước: còn ghi tên bảng đã đổi, số dòng
        /// từ lâu) nếu còn trong tệp; dữ liệu giữ nguyên. Không còn gì thì không ghi vào tệp.
        /// </summary>
        private static void DonChiMucCu(string nhan, string? db, string[] tenChiMuc)
        {
            try
            {
                using var cn = Mo(db);
                if (cn == null) return;
                foreach (string ten in tenChiMuc)
                {
                    using var cmd = cn.CreateCommand();
                    cmd.CommandText = "SELECT 1 FROM sqlite_master WHERE type='index' AND name=@t COLLATE NOCASE";
                    cmd.Parameters.AddWithValue("@t", ten);
                    if (cmd.ExecuteScalar() != null) Thuc(cn, null, $"DROP INDEX IF EXISTS \"{ten}\"");
                }
                if (TenBangCo(cn).Contains("sqlite_stat1")) Thuc(cn, null, "DROP TABLE sqlite_stat1");
            }
            catch (Exception ex) { Debug.WriteLine($"[DamBaoCauTruc] {nhan} (chỉ mục thừa): {ex.Message}"); }
        }

        /// <summary>Xóa các bảng đã ngừng dùng nếu còn trong tệp. Không còn bảng nào thì không ghi gì vào tệp.</summary>
        private static void BoBangThua(string nhan, string? db, string[] tenBang, List<string> daXoa)
        {
            try
            {
                using var cn = Mo(db);
                if (cn == null) return;
                var co = TenBangCo(cn);
                var thua = tenBang.Where(co.Contains).ToList();
                if (thua.Count == 0) return;
                using (var tran = cn.BeginTransaction())
                {
                    foreach (string t in thua) Thuc(cn, tran, $"DROP TABLE IF EXISTS \"{t}\"");
                    tran.Commit();
                }
                foreach (string t in thua) daXoa.Add(nhan + ": xóa " + t);
            }
            catch (Exception ex) { Debug.WriteLine($"[DamBaoCauTruc] {nhan} (bảng thừa): {ex.Message}"); }
        }

        private static void DamBaoCSDL4(string? db4, List<string> daTao)
        {
            try
            {
                using var cn = Mo(db4);
                if (cn == null) return;
                var co = TenBangCo(cn);
                string thiDua = Module_CheDoDoiTuong.ThiDuaThang(CheDoDoiTuong.CBCS);
                // Cùng lược đồ với bảng thi đua tháng CBCS của CSDL mẫu; cột theo thứ tự các kỳ của Module_ThiDuaTapThe
                string taoThiDua = $@"CREATE TABLE IF NOT EXISTS ""{thiDua}"" (""ID"" INTEGER NOT NULL, ""HoVaTen"" TEXT, ""SoHieu"" TEXT, ""DonVi"" TEXT, ""TinhTrang"" TEXT, " +
                    @"""KQ_ThiDua_Nam_Cu"" TEXT, ""KQ_XepLoaiCB_Nam_Cu"" TEXT, ""KQ_XepLoaiDangVien_Nam_Cu"" TEXT, ""Thang_12_Nam_Cu"" TEXT, ""Thang_1"" TEXT, ""Thang_2"" TEXT, ""Thang_3"" TEXT, " +
                    @"""Thang_4"" TEXT, ""Thang_5"" TEXT, ""Sau_Thang_Dau_Nam"" TEXT, ""Thang_6"" TEXT, ""Thang_7"" TEXT, ""Thang_8"" TEXT, ""Thang_9"" TEXT, ""Thang_10"" TEXT, ""Thang_11"" TEXT, " +
                    @"""TongKet_Nam"" TEXT, ""TS_Loai1"" TEXT, ""TS_Loai2"" TEXT, ""TS_Loai3"" TEXT, ""TS_Loai4"" TEXT, PRIMARY KEY(""ID"" AUTOINCREMENT))";
                if (!co.Contains(thiDua))
                {
                    Thuc(cn, null, taoThiDua);
                    daTao.Add("csdl4: " + thiDua);
                }
                if (!co.Contains(Module_ThiDuaTapThe.Bang))
                {
                    Module_ThiDuaTapThe.DamBaoBang(cn);   // tạo bảng + dòng đơn vị cấp trên (ID = 1)
                    daTao.Add("csdl4: " + Module_ThiDuaTapThe.Bang);
                }
                BoSungCotThieu(cn, null, new[] { taoThiDua, Module_ThiDuaTapThe.Ddl }, "csdl4", daTao);
            }
            catch (Exception ex) { Debug.WriteLine("[DamBaoCauTruc] csdl4: " + ex.Message); }
        }
    }
}
