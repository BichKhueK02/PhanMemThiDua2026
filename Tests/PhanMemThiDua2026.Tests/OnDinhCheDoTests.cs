using System.Data;
using System.Reflection;
using Microsoft.Data.Sqlite;
using Xunit;
namespace PhanMemThiDua2026.Tests;
/// <summary>Đổi đường dẫn CSDL dùng chung của cả phần mềm nên không được chạy song song với bài khác.</summary>
[CollectionDefinition("OnDinhCheDo", DisableParallelization = true)]
public sealed class NhomOnDinhCheDo { }
/// <summary>Các form nối nhau bằng Số hiệu phải luôn dùng đúng bảng của MỘT chế độ, kể cả khi đọc lỗi hoặc đổi chế độ giữa chừng.</summary>
[Collection("OnDinhCheDo")]
public sealed class OnDinhCheDoTests : IDisposable
{
    private readonly string _thuMuc = Path.Combine(Path.GetTempPath(), "PMTD_CheDo_" + Guid.NewGuid().ToString("N"));
    private readonly string _c2, _c4, _cu2, _cu4;
    public OnDinhCheDoTests()
    {
        Directory.CreateDirectory(_thuMuc);
        _c2 = Path.Combine(_thuMuc, "csdl2.db");
        _c4 = Path.Combine(_thuMuc, "csdl4.db");
        foreach (string f in new[] { _c2, _c4 }) Chay(f, "CREATE TABLE _x(a); DROP TABLE _x;");
        Module_DamBaoCauTruc.DamBaoTatCa(_c2, null, _c4);
        _cu2 = Module_DanduongGPS.DuongDanCSDL2;
        _cu4 = Module_DanduongGPS.DuongDanCSDL4;
        DatDuongDan(_c2, _c4);
    }
    public void Dispose()
    {
        DatDuongDan(_cu2, _cu4);
        Module_DataCache.Clear();
        SqliteConnection.ClearAllPools();
        try { Directory.Delete(_thuMuc, true); } catch (IOException) { } catch (UnauthorizedAccessException) { }
    }
    private static void DatDuongDan(string c2, string c4)
    {
        typeof(Module_DanduongGPS).GetProperty("DuongDanCSDL2")!.SetValue(null, c2);
        typeof(Module_DanduongGPS).GetProperty("DuongDanCSDL4")!.SetValue(null, c4);
        Module_TaiKhoan.XoaBoDemPhienBan();
    }
    private static string M(string s) => Module_BaoMatAES.MaHoa(s);
    private static object? Chay(string db, string sql, params string[] p)
    {
        using var cn = Module_KetNoiCSDL.MoKetNoi(db, pooling: false);
        using var cmd = cn.CreateCommand();
        cmd.CommandText = sql;
        for (int i = 0; i < p.Length; i++) cmd.Parameters.AddWithValue("@p" + i, p[i]);
        return cmd.ExecuteScalar();
    }
    private void DatCheDo(string ten)
    {
        Chay(_c2, "INSERT OR REPLACE INTO PhienBan_DoiTuong (ID, DoiTuong) VALUES (1, @p0)", M(ten));
        Module_TaiKhoan.XoaBoDemPhienBan();
    }
    private void ThemNguoi(CheDoDoiTuong c, string ten, string soHieu) =>
        Chay(_c2, $"INSERT INTO {Module_CheDoDoiTuong.DanhSach(c)} (STT, HoVaTen, SoHieu, NamSinh, DonVi) VALUES (1, @p0, @p1, @p2, @p3)", M(ten), M(soHieu), M("2000"), M("Đơn vị A"));

    [Theory]
    [InlineData(Module_CheDoDoiTuong.TEN_TANBINH, CheDoDoiTuong.TanBinh)]
    [InlineData(Module_CheDoDoiTuong.TEN_HOCVIEN, CheDoDoiTuong.HocVien)]
    [InlineData(Module_CheDoDoiTuong.TEN_CBCS, CheDoDoiTuong.CBCS)]
    public void DocPhienBanLoi_GiuCheDoDangChay(string ten, CheDoDoiTuong mongDoi)
    {
        DatCheDo(ten);
        Assert.Equal(mongDoi, Module_CheDoDoiTuong.Hien);
        // Bảng tạm thời không đọc được (như lúc CSDL đang khóa / đang được thay)
        Chay(_c2, "ALTER TABLE PhienBan_DoiTuong RENAME TO PB_Tam");
        Module_TaiKhoan.XoaBoDemPhienBan();
        Assert.Equal(mongDoi, Module_CheDoDoiTuong.Hien);
        Assert.Equal(mongDoi, Module_TaiKhoan.LayPhienBanPhanMem().LayCheDo());
        // Đọc lại được thì nhận ngay chế độ mới, không kẹt giá trị của lần lỗi
        Chay(_c2, "ALTER TABLE PB_Tam RENAME TO PhienBan_DoiTuong");
        Chay(_c2, "UPDATE PhienBan_DoiTuong SET DoiTuong = @p0", M(Module_CheDoDoiTuong.TEN_HOCVIEN));
        Assert.Equal(CheDoDoiTuong.HocVien, Module_CheDoDoiTuong.Hien);
    }

    [Fact]
    public void BoDemDanhSach_BoBanDocTruocKhiDoi()
    {
        int phien = Module_DataCache.Phien;
        Module_DataCache.Clear();   // dữ liệu / chế độ đổi trong lúc luồng nền còn đang đọc
        Assert.False(Module_DataCache.SetDanhSach(new DataTable(), phien));
        Assert.False(Module_DataCache.IsLoaded);
        Assert.True(Module_DataCache.SetDanhSach(new DataTable(), Module_DataCache.Phien));
        Assert.True(Module_DataCache.IsLoaded);
    }

    [Fact]
    public void DongBoKhenThuong_DoiCheDoGiuaChung_KhongGhiSangBangKhac()
    {
        DatCheDo(Module_CheDoDoiTuong.TEN_CBCS);   // chế độ đang chạy đã là CBCS, lượt đồng bộ vẫn của Học viên
        var nguoi = new Dictionary<string, Module_DongBoKhenThuong.NguoiPhanLoai> { ["HV00001"] = new() { HoTen = "Nguyễn A", DonVi = "Đơn vị A" } };
        using (var cn = Module_KetNoiCSDL.MoKetNoi(_c4, pooling: false))
            Assert.True(Module_DongBoKhenThuong.DongBo(cn, CheDoDoiTuong.HocVien, nguoi, new Dictionary<string, Module_DongBoKhenThuong.GiayKhenTom>(), true).DaGhi);
        long Dem(CheDoDoiTuong c) => (long)Chay(_c4, $"SELECT COUNT(*) FROM {Module_CheDoDoiTuong.KhenThuongNguoi(c)}")!;
        Assert.Equal(1, Dem(CheDoDoiTuong.HocVien));
        Assert.Equal(0, Dem(CheDoDoiTuong.CBCS));
        Assert.Equal(0, Dem(CheDoDoiTuong.TanBinh));
    }

    [Fact]
    public void TepNamCu_DoiChieuDanhSachCungCheDoVoiTep()
    {
        DatCheDo(Module_CheDoDoiTuong.TEN_CBCS);
        ThemNguoi(CheDoDoiTuong.CBCS, "Cán bộ", "123456");
        ThemNguoi(CheDoDoiTuong.TanBinh, "Tân binh", "TB00001");
        string tep = Path.Combine(_thuMuc, "ThiDua_TanBinh_Nam2025.db"), bang = Module_CheDoDoiTuong.ThiDuaThang(CheDoDoiTuong.TanBinh);
        Chay(tep, Module_CheDoDoiTuong.DdlThiDuaThangNhomTuan(bang));
        Chay(tep, $"INSERT INTO {bang} (HoVaTen, SoHieu, TinhTrang) VALUES (@p0, @p1, @p2)", M("Tân binh"), M("TB00001"), Module_HeThong.TT_DANG_CONG_TAC);
        Module_HoTroLuuDataTheoNamCu.CapNhatTinhTrangLichSuTuDanhSachGoc(_c2, tep, false);
        Module_HoTroLuuDataTheoNamCu.CapNhatTinhTrangThiDuaNamCu(_c2, tep, false);
        Assert.Equal(Module_HeThong.TT_DANG_CONG_TAC, Chay(tep, $"SELECT TinhTrang FROM {bang}"));
    }

    [Fact]
    public void ChiMucSoHieuCu_DuocBo_DuLieuGiuNguyen()
    {
        Chay(_c4, "INSERT INTO ThiDuaThang_CBCS (HoVaTen, SoHieu) VALUES (@p0, @p1); CREATE INDEX idx_SoHieu_ThiDua ON ThiDuaThang_CBCS (SoHieu);", M("A"), M("123456"));
        Module_DamBaoCauTruc.DamBaoTatCa(_c2, null, _c4);
        Assert.Equal(0L, Chay(_c4, "SELECT COUNT(*) FROM sqlite_master WHERE name = 'idx_SoHieu_ThiDua'"));
        Assert.Equal(1L, Chay(_c4, "SELECT COUNT(*) FROM ThiDuaThang_CBCS"));
    }

    [Fact]
    public void ChiMucThuaCuaCsdl2VaNhatKy_DuocBo_DuLieuGiuNguyen()
    {
        string c3 = Path.Combine(_thuMuc, "c3.db");
        Chay(c3, "CREATE TABLE _x(a); DROP TABLE _x;");
        Module_DamBaoCauTruc.DamBaoTatCa(_c2, c3, null);
        Chay(_c2, "INSERT INTO DanhSach_DonVi_CBCS (Ten_DonVi) VALUES (@p0); CREATE UNIQUE INDEX idx_DonVi_Ten ON DanhSach_DonVi_CBCS (Ten_DonVi);", M("Đại đội 1"));
        Chay(c3, "CREATE INDEX IDX_NhatKy_ThoiGian ON NhatKyUngDung(ThoiGian); CREATE INDEX IDX_NhatKy_TaiKhoan ON NhatKyUngDung(TaiKhoan);");
        Module_DamBaoCauTruc.DamBaoTatCa(_c2, c3, null);
        Assert.Equal(0L, Chay(_c2, "SELECT COUNT(*) FROM sqlite_master WHERE name = 'idx_DonVi_Ten'"));
        Assert.Equal(0L, Chay(c3, "SELECT COUNT(*) FROM sqlite_master WHERE type = 'index' AND sql IS NOT NULL"));
        Assert.Equal(1L, Chay(_c2, "SELECT COUNT(*) FROM DanhSach_DonVi_CBCS"));
    }

    [Fact]
    public void ChiMucSTT_CoOCa3BangDanhSach_VaDuocDung()
    {
        Module_DamBaoCauTruc.DamBaoTatCa(_c2, null, _c4);   // gọi lại: an toàn
        foreach (CheDoDoiTuong c in Enum.GetValues<CheDoDoiTuong>())
        {
            string bang = Module_CheDoDoiTuong.DanhSach(c);
            using var cn = Module_KetNoiCSDL.MoKetNoi(_c2, pooling: false);
            using var cmd = cn.CreateCommand();
            cmd.CommandText = $"EXPLAIN QUERY PLAN SELECT SoHieu FROM {bang} WHERE STT = 1";
            using var rd = cmd.ExecuteReader();
            Assert.True(rd.Read());
            Assert.Contains("idx_STT_" + bang, rd.GetString(3));
        }
    }

    private static void ChaySTA(Action viec)
    {
        Exception? loi = null;
        var t = new Thread(() => { try { viec(); } catch (Exception ex) { loi = ex; } });
        t.SetApartmentState(ApartmentState.STA);
        t.Start();
        t.Join();
        if (loi != null) System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(loi).Throw();
    }

    [Theory]
    [InlineData(Module_CheDoDoiTuong.TEN_TANBINH, CheDoDoiTuong.TanBinh, "TB")]
    [InlineData(Module_CheDoDoiTuong.TEN_HOCVIEN, CheDoDoiTuong.HocVien, "HV")]
    public void MaTam_KhongCapLaiMaConKetQuaThiDua(string ten, CheDoDoiTuong c, string tienTo)
    {
        DatCheDo(ten);
        ThemNguoi(c, "Còn trong danh sách", tienTo + "00001");
        // Người mang mã 2 đã bị xóa khỏi danh sách nhưng còn kết quả thi đua
        Chay(_c4, $"INSERT INTO {Module_CheDoDoiTuong.ThiDuaThang(c)} (HoVaTen, SoHieu) VALUES (@p0, @p1)", M("Đã xóa"), M(tienTo + "00002"));
        ChaySTA(() =>
        {
            using var f = new Form2_3_PhanLoai_NhapCBCS();
            Assert.Equal(tienTo + "00003", f.SinhSoHieuTanBinhTiepTheo());
        });
    }

    [Fact]
    public void ThemCBCS_SoHieuChiKhacHoaThuong_BiBaoTrung()
    {
        DatCheDo(Module_CheDoDoiTuong.TEN_CBCS);
        Chay(_c2, "INSERT INTO DanhSach_Nhap (STT, HoVaTen, SoHieu, NamSinh, ThoiGianTao) VALUES (1, 'A', 'H40769', '1990', '')");
        ChaySTA(() =>
        {
            using var f = new Form2_3_PhanLoai_NhapCBCS();
            var ham = typeof(Form2_3_PhanLoai_NhapCBCS).GetMethod("ThemMoiTrongCSDL", BindingFlags.NonPublic | BindingFlags.Instance)!;
            object Them(string soHieu) => ham.Invoke(f, new object[] { new CanBoDTO { HoVaTen = "B", SoHieu = soHieu, NamSinh = "1991" }, false })!;
            static object? CanhBao(object kq) => kq.GetType().GetField("CanhBao")!.GetValue(kq);
            Assert.NotNull(CanhBao(Them("h40769")));
            Assert.Null(CanhBao(Them("H40770")));
        });
    }
}
