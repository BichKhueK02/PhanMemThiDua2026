using Microsoft.Data.Sqlite;
using PhanMemThiDua2026;
using Xunit;
namespace PhanMemThiDua2026.Tests;
/// <summary>Module_DamBaoCauTruc: CSDL cũ thiếu bảng thì được tạo đủ; CSDL đã đủ thì không ghi gì. Chỉ dùng tệp tạm.</summary>
public sealed class DamBaoCauTrucTests : IDisposable
{
    private readonly string _thuMuc = Path.Combine(Path.GetTempPath(), "PMTD_Test_" + Guid.NewGuid().ToString("N"));
    public DamBaoCauTrucTests() => Directory.CreateDirectory(_thuMuc);
    public void Dispose()
    {
        SqliteConnection.ClearAllPools();
        try { Directory.Delete(_thuMuc, true); } catch (IOException) { } catch (UnauthorizedAccessException) { }
    }
    private string TaoTepRong(string ten)
    {
        string p = Path.Combine(_thuMuc, ten);
        using (var cn = Module_KetNoiCSDL.MoKetNoi(p)) { using var c = cn.CreateCommand(); c.CommandText = "CREATE TABLE _x(a); DROP TABLE _x;"; c.ExecuteNonQuery(); }
        return p;
    }
    private static HashSet<string> Bang(string db)
    {
        using var cn = Module_KetNoiCSDL.MoKetNoi(db, chiDoc: true);
        using var c = cn.CreateCommand();
        c.CommandText = "SELECT name FROM sqlite_master WHERE type='table'";
        var kq = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        using var rd = c.ExecuteReader();
        while (rd.Read()) kq.Add(rd.GetString(0));
        return kq;
    }
    [Fact]
    public void CSDLRong_DuocTaoDuBang_VaChayLaiKhongTaoThem()
    {
        string d2 = TaoTepRong("csdl2.db"), d3 = TaoTepRong("csdl3.db"), d4 = TaoTepRong("csdl4.db");
        var lan1 = Module_DamBaoCauTruc.DamBaoTatCa(d2, d3, d4);
        Assert.NotEmpty(lan1);
        var b2 = Bang(d2); var b3 = Bang(d3); var b4 = Bang(d4);
        foreach (string t in new[] { "ThongTin", "PhienBan_DoiTuong", "DanhSach_CBCS", "DanhSach_TanBinh", "DanhSach_HocVien", "DanhSach_ChucVu",
                     "DanhSach_DonVi_CBCS", "QuyDinhTyLe_CBCS", "DanhSachBaNhat_CBCS", "ChiHuyD_CBCS", "SuKien_ThoatPhanMem",
                     "DanhSach_SoVangBaNhat_HocVien", "TomTatThanhTichBaNhat_TanBinh", "ChonLoaiBaoCao_HocVien", "CauHinhLichXet_TanBinh" })
            Assert.Contains(t, b2);
        foreach (string t in new[] { "NhatKyUngDung", "TuDong_XoaNhatKy", "SystemInfo", "LichSuNapDuLieu" }) Assert.Contains(t, b3);
        foreach (string t in new[] { "ThiDuaThang_CBCS", "ThiDuaThang_TanBinh", "ThiDuaThang_HocVien", "ThongKe_PhanLoaiTapThe_CBCS",
                     "ThongKe_DuocKhenThuong_CBCS", "ThongKe_GiayKhen_HocVien", "ThongKe_KhenThuongTapThe_TanBinh" })
            Assert.Contains(t, b4);
        // Lần 2: đã đủ => không tạo gì thêm
        Module_CheDoDoiTuong.XoaBoDemDamBao();
        Assert.Empty(Module_DamBaoCauTruc.DamBaoTatCa(d2, d3, d4));
    }
    [Fact]
    public void BangCu_CoDuLieu_KhongBiDong()
    {
        string d2 = TaoTepRong("csdl2.db");
        using (var cn = Module_KetNoiCSDL.MoKetNoi(d2))
        {
            using var c = cn.CreateCommand();
            c.CommandText = "CREATE TABLE ThongTin(ID INTEGER PRIMARY KEY, TenTrungDoan TEXT); INSERT INTO ThongTin VALUES (1,'ABC');";
            c.ExecuteNonQuery();
        }
        Module_DamBaoCauTruc.DamBaoTatCa(d2, null, null);
        using var cn2 = Module_KetNoiCSDL.MoKetNoi(d2, chiDoc: true);
        using var c2 = cn2.CreateCommand();
        c2.CommandText = "SELECT TenTrungDoan FROM ThongTin WHERE ID=1";
        Assert.Equal("ABC", c2.ExecuteScalar());
    }
    [Fact]
    public void BangQuanSoCu_BiXoa_BangKhacGiuNguyen_ChayLaiKhongGhiGi()
    {
        string d2 = TaoTepRong("csdl2.db");
        using (var cn = Module_KetNoiCSDL.MoKetNoi(d2))
        {
            using var c = cn.CreateCommand();
            c.CommandText = "CREATE TABLE QuanSoThiDuaD2(ID INTEGER PRIMARY KEY, DonVi TEXT); INSERT INTO QuanSoThiDuaD2 VALUES (1,'x');" +
                            "CREATE TABLE QuanSoThiDuaD2_CBCS(ID INTEGER PRIMARY KEY); CREATE TABLE QuanSoThiDuaD2_TanBinh(ID INTEGER PRIMARY KEY);" +
                            "CREATE TABLE QuanSoThiDuaD2_HocVien(ID INTEGER PRIMARY KEY);" +
                            "CREATE TABLE ThongTin(ID INTEGER PRIMARY KEY, TenTrungDoan TEXT); INSERT INTO ThongTin VALUES (1,'ABC');";
            c.ExecuteNonQuery();
        }
        var lan1 = Module_DamBaoCauTruc.DamBaoTatCa(d2, null, null);
        var b = Bang(d2);
        Assert.DoesNotContain(b, t => t.StartsWith("QuanSoThiDuaD2", StringComparison.OrdinalIgnoreCase));
        Assert.Equal(4, lan1.Count(x => x.StartsWith("csdl2: xóa QuanSoThiDuaD2")));
        Assert.Contains("ThongTin", b);
        Assert.Contains("DanhSach_CBCS", b);
        // Không còn ai tạo lại bảng quân số; lần 2 không ghi gì
        Module_CheDoDoiTuong.XoaBoDemDamBao();
        Assert.Empty(Module_DamBaoCauTruc.DamBaoTatCa(d2, null, null));
        Assert.DoesNotContain(Bang(d2), t => t.StartsWith("QuanSoThiDuaD2", StringComparison.OrdinalIgnoreCase));
    }
    private static HashSet<string> Cot(string db, string bang)
    {
        using var cn = Module_KetNoiCSDL.MoKetNoi(db, chiDoc: true);
        using var c = cn.CreateCommand();
        c.CommandText = "SELECT name FROM pragma_table_info(@b)";
        c.Parameters.AddWithValue("@b", bang);
        var kq = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        using var rd = c.ExecuteReader();
        while (rd.Read()) kq.Add(rd.GetString(0));
        return kq;
    }
    [Fact]
    public void BangCu_ThieuCot_DuocThemCot_GiuDuLieu_ChayLaiKhongGhiGi()
    {
        // Bảng bản cũ: có sẵn nhưng thiếu cột mới (kể cả cột mà lệnh gieo dòng / tạo chỉ mục cần)
        string d2 = TaoTepRong("csdl2.db"), d3 = TaoTepRong("csdl3.db"), d4 = TaoTepRong("csdl4.db");
        using (var cn = Module_KetNoiCSDL.MoKetNoi(d2))
        {
            using var c = cn.CreateCommand();
            c.CommandText = "CREATE TABLE ThongTin(ID INTEGER PRIMARY KEY, TenTrungDoan TEXT); INSERT INTO ThongTin VALUES (1,'ABC');" +
                            "CREATE TABLE DanhSach_TanBinh(ID INTEGER PRIMARY KEY AUTOINCREMENT, STT INTEGER NOT NULL, HoVaTen TEXT NOT NULL, SoHieu TEXT NOT NULL, NamSinh TEXT NOT NULL);" +
                            "INSERT INTO DanhSach_TanBinh(STT,HoVaTen,SoHieu,NamSinh) VALUES (1,'A','TB00001','2000');" +
                            "CREATE TABLE QuyDinhTyLe_TanBinh(ID INTEGER PRIMARY KEY AUTOINCREMENT, TenLoaiTapThe TEXT, Loai_1 TEXT);";
            c.ExecuteNonQuery();
        }
        using (var cn = Module_KetNoiCSDL.MoKetNoi(d4))
        {
            using var c = cn.CreateCommand();
            c.CommandText = "CREATE TABLE ThiDuaThang_CBCS(ID INTEGER PRIMARY KEY AUTOINCREMENT, HoVaTen TEXT, SoHieu TEXT, Thang_1 TEXT); INSERT INTO ThiDuaThang_CBCS(HoVaTen,Thang_1) VALUES ('B','x');" +
                            "CREATE TABLE ThongKe_KhenThuongTapThe_CBCS(ID INTEGER, STT INTEGER); INSERT INTO ThongKe_KhenThuongTapThe_CBCS VALUES (5,1);";
            c.ExecuteNonQuery();
        }
        Module_CheDoDoiTuong.XoaBoDemDamBao();
        Module_DamBaoCauTruc.DamBaoTatCa(d2, d3, d4);

        Assert.Contains("TuDongGanNgayThangNamHienTai", Cot(d2, "ThongTin"));
        Assert.Contains("ThuTuSapXep", Cot(d2, "DanhSach_TanBinh"));
        Assert.Contains("Khong_PL", Cot(d2, "QuyDinhTyLe_TanBinh"));
        Assert.Contains("TongKet_Nam", Cot(d4, "ThiDuaThang_CBCS"));
        Assert.Contains("TenTapThe", Cot(d4, "ThongKe_KhenThuongTapThe_CBCS"));
        // Lô bảng Tân binh không bị hủy vì bảng cũ thiếu cột => các bảng còn thiếu khác vẫn được tạo, dòng mặc định được gieo
        Assert.Contains("DanhSachBaNhat_TanBinh", Bang(d2));
        using (var cn = Module_KetNoiCSDL.MoKetNoi(d2, chiDoc: true))
        {
            using var c = cn.CreateCommand();
            c.CommandText = "SELECT TenTrungDoan FROM ThongTin WHERE ID=1"; Assert.Equal("ABC", c.ExecuteScalar());
            c.CommandText = "SELECT HoVaTen || '|' || ThuTuSapXep FROM DanhSach_TanBinh"; Assert.Equal("A|0", c.ExecuteScalar());
            c.CommandText = "SELECT COUNT(*) FROM QuyDinhTyLe_TanBinh"; Assert.Equal(3L, c.ExecuteScalar());
        }
        using (var cn = Module_KetNoiCSDL.MoKetNoi(d4, chiDoc: true))
        {
            using var c = cn.CreateCommand();
            c.CommandText = "SELECT HoVaTen || Thang_1 FROM ThiDuaThang_CBCS"; Assert.Equal("Bx", c.ExecuteScalar());
        }
        // Lần 2: đủ cột => tệp không đổi
        SqliteConnection.ClearAllPools();
        byte[] truoc2 = File.ReadAllBytes(d2), truoc4 = File.ReadAllBytes(d4);
        Module_CheDoDoiTuong.XoaBoDemDamBao();
        Assert.Empty(Module_DamBaoCauTruc.DamBaoTatCa(d2, d3, d4));
        SqliteConnection.ClearAllPools();
        Assert.Equal(truoc2, File.ReadAllBytes(d2));
        Assert.Equal(truoc4, File.ReadAllBytes(d4));
    }
    [Fact]
    public void DuongDanSaiHoacRong_KhongNemLoi()
    {
        Module_DamBaoCauTruc.DamBaoTatCa(null, "", Path.Combine(_thuMuc, "khong_co.db"));
        Assert.False(File.Exists(Path.Combine(_thuMuc, "khong_co.db")));
    }
}
