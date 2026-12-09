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
    [Fact]
    public void DuongDanSaiHoacRong_KhongNemLoi()
    {
        Module_DamBaoCauTruc.DamBaoTatCa(null, "", Path.Combine(_thuMuc, "khong_co.db"));
        Assert.False(File.Exists(Path.Combine(_thuMuc, "khong_co.db")));
    }
}
