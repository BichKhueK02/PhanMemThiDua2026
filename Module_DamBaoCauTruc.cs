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

        /// <summary>Chỉ mục thường (không UNIQUE nên không thể lỗi vì dữ liệu cũ) của bảng csdl3 - tạo kèm khi bảng nhật ký vừa được tạo.</summary>
        private static readonly string[] ChiMucNhatKy =
        {
            "CREATE INDEX IF NOT EXISTS IDX_NhatKy_ThoiGian ON NhatKyUngDung(ThoiGian)",
            "CREATE INDEX IF NOT EXISTS IDX_NhatKy_TaiKhoan ON NhatKyUngDung(TaiKhoan)",
        };

        private static readonly object _khoa = new();

        /// <summary>
        /// Tạo mọi bảng còn thiếu của csdl2/csdl3/csdl4 theo đường dẫn hiện tại. Gọi sau Module_TenCotKhongDau.ChuanHoaTatCa.
        /// Trả về danh sách "csdlN: tên bảng" đã tạo mới và "csdlN: xóa tên bảng" đã xóa (rỗng nếu CSDL đã đúng).
        /// </summary>
        public static List<string> DamBaoTatCa() =>
            DamBaoTatCa(Module_DanduongGPS.DuongDanCSDL2, Module_DanduongGPS.DuongDanCSDL3, Module_DanduongGPS.DuongDanCSDL4);

        /// <summary>Như <see cref="DamBaoTatCa()"/> nhưng chỉ định đường dẫn từng CSDL (dùng cho kiểm thử trên tệp tạm).</summary>
        internal static List<string> DamBaoTatCa(string? db2, string? db3, string? db4)
        {
            var daTao = new List<string>();
            lock (_khoa)
            {

                // CSDL2: bảng không theo chế độ + bảng CBCS + bảng Tân binh/Học viên (hàm có sẵn của Module_CheDoDoiTuong)
                DamBaoDanhSach("csdl2", db2, BangCSDL2, daTao, null);
                BoBangThua("csdl2", db2, Module_CheDoDoiTuong.BangThuaCSDL2, daTao);
                Chay("csdl2/CBCS", () => Module_CheDoDoiTuong.DamBaoBangCBCS(db2));
                foreach (CheDoDoiTuong c in Enum.GetValues<CheDoDoiTuong>())
                    Chay("csdl2+4/" + c, () => Module_CheDoDoiTuong.DamBaoBang(c, db2, db4));   // gồm bỏ qua cảnh báo, khen thưởng (csdl4)

                // CSDL3: nhật ký
                DamBaoDanhSach("csdl3", db3, BangCSDL3, daTao, cn =>
                {
                    foreach (string sql in ChiMucNhatKy) Thuc(cn, null, sql);
                });

                // CSDL4: thi đua tháng CBCS (bảng Tân binh/Học viên do DamBaoBang ở trên) + phân loại tập thể
                DamBaoCSDL4(db4, daTao);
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

        private static HashSet<string> TenBangCo(SqliteConnection cn)
        {
            var kq = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            using var cmd = cn.CreateCommand();
            cmd.CommandText = "SELECT name FROM sqlite_master WHERE type='table'";
            using var rd = cmd.ExecuteReader();
            while (rd.Read()) kq.Add(rd.GetString(0));
            return kq;
        }

        private static void Thuc(SqliteConnection cn, SqliteTransaction? tran, string sql)
        {
            using var cmd = cn.CreateCommand();
            cmd.Transaction = tran;
            cmd.CommandText = sql;
            cmd.ExecuteNonQuery();
        }

        private static void DamBaoDanhSach(string nhan, string? db, Bang[] danhSach, List<string> daTao, Action<SqliteConnection>? sauKhiTao)
        {
            try
            {
                using var cn = Mo(db);
                if (cn == null) return;
                var co = TenBangCo(cn);
                var thieu = danhSach.Where(b => !co.Contains(b.Ten)).ToList();
                if (thieu.Count == 0) return;   // đủ bảng: không ghi gì vào tệp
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
                sauKhiTao?.Invoke(cn);
            }
            catch (Exception ex) { Debug.WriteLine($"[DamBaoCauTruc] {nhan}: {ex.Message}"); }
        }

        /// <summary>
        /// Bỏ chỉ mục trên cột SoHieu của bản trước. SoHieu mã hóa với nonce ngẫu nhiên nên không câu WHERE nào dùng được chỉ mục;
        /// nó chỉ làm chậm việc thêm người (đo 10.000 dòng: 44 ms so với 25 ms) và khiến SELECT không ORDER BY trả dòng theo thứ tự
        /// bản mã thay vì theo ID. Tra theo Số hiệu: giải mã 1 lượt vào Dictionary rồi ghi theo ID. Không có chỉ mục thì không ghi gì.
        /// </summary>
        private static void BoChiMucSoHieu(SqliteConnection cn)
        {
            using (var cmd = cn.CreateCommand())
            {
                cmd.CommandText = "SELECT 1 FROM sqlite_master WHERE type='index' AND name='idx_SoHieu_ThiDua'";
                if (cmd.ExecuteScalar() == null) return;
            }
            Thuc(cn, null, "DROP INDEX IF EXISTS idx_SoHieu_ThiDua");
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
                if (!co.Contains(thiDua))
                {
                    // Cùng lược đồ với bảng thi đua tháng CBCS của CSDL mẫu; cột theo thứ tự các kỳ của Module_ThiDuaTapThe
                    Thuc(cn, null, $@"CREATE TABLE IF NOT EXISTS ""{thiDua}"" (""ID"" INTEGER NOT NULL, ""HoVaTen"" TEXT, ""SoHieu"" TEXT, ""DonVi"" TEXT, ""TinhTrang"" TEXT, " +
                        @"""KQ_ThiDua_Nam_Cu"" TEXT, ""KQ_XepLoaiCB_Nam_Cu"" TEXT, ""KQ_XepLoaiDangVien_Nam_Cu"" TEXT, ""Thang_12_Nam_Cu"" TEXT, ""Thang_1"" TEXT, ""Thang_2"" TEXT, ""Thang_3"" TEXT, " +
                        @"""Thang_4"" TEXT, ""Thang_5"" TEXT, ""Sau_Thang_Dau_Nam"" TEXT, ""Thang_6"" TEXT, ""Thang_7"" TEXT, ""Thang_8"" TEXT, ""Thang_9"" TEXT, ""Thang_10"" TEXT, ""Thang_11"" TEXT, " +
                        @"""TongKet_Nam"" TEXT, ""TS_Loai1"" TEXT, ""TS_Loai2"" TEXT, ""TS_Loai3"" TEXT, ""TS_Loai4"" TEXT, PRIMARY KEY(""ID"" AUTOINCREMENT))");
                    daTao.Add("csdl4: " + thiDua);
                }
                BoChiMucSoHieu(cn);
                if (!co.Contains(Module_ThiDuaTapThe.Bang))
                {
                    Module_ThiDuaTapThe.DamBaoBang(cn);   // tạo bảng + dòng đơn vị cấp trên (ID = 1)
                    daTao.Add("csdl4: " + Module_ThiDuaTapThe.Bang);
                }
            }
            catch (Exception ex) { Debug.WriteLine("[DamBaoCauTruc] csdl4: " + ex.Message); }
        }
    }
}
