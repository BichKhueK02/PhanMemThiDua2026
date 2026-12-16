using Microsoft.Data.Sqlite;
using PhanMemThiDua2026;
using Xunit;
namespace PhanMemThiDua2026.Tests;
/// <summary>
/// Module_KhoaDangNhapTangDan ("3. Cơ chế chống dò mật khẩu"): mặc định tắt; bật thì sai lần 5 khóa 2 phút, lần 6 khóa 4 phút...;
/// đúng mật khẩu đếm lại; tắt/mở lại phần mềm (QuenTrangThaiRam) vẫn còn khóa; thời gian tính theo giờ máy;
/// môi trường phát triển bỏ thời gian khóa khi mở lại. Chỉ dùng csdl1 tạm.
/// Trạng thái là static nên gom vào 1 lớp test (xUnit chạy tuần tự các test trong cùng lớp).
/// </summary>
public sealed class KhoaDangNhapTangDanTests : IDisposable
{
    private static readonly DateTime T0 = new(2026, 12, 9, 8, 0, 0, DateTimeKind.Utc);
    private readonly string _thuMuc = Directory.CreateTempSubdirectory("pmtd_khoadn_").FullName;
    private string Db => Path.Combine(_thuMuc, "csdl1.db");
    public KhoaDangNhapTangDanTests()
    {
        using (Module_KetNoiCSDL.MoKetNoi(Db, pooling: false)) { }   // tạo tệp rỗng (chưa có bảng Check_KhoiDong)
        Module_KhoaDangNhapTangDan.DuongDanThu = Db;
        Module_KhoaDangNhapTangDan.LaMoiTruongPhatTrien = () => false;
        Module_KhoaDangNhapTangDan.QuenTrangThaiRam();
    }
    public void Dispose()
    {
        Module_KhoaDangNhapTangDan.QuenTrangThaiRam();
        Module_KhoaDangNhapTangDan.DuongDanThu = null;
        Module_KhoaDangNhapTangDan.LaMoiTruongPhatTrien = Module_ManifestCSDL.DangChayTrongDuAn;
        SqliteConnection.ClearAllPools();
        try { Directory.Delete(_thuMuc, true); } catch (IOException) { } catch (UnauthorizedAccessException) { }
    }
    private static void MoLaiPhanMem() => Module_KhoaDangNhapTangDan.QuenTrangThaiRam();
    private string? DocDong(int id)
    {
        using var cn = Module_KetNoiCSDL.MoKetNoi(Db, chiDoc: true, pooling: false);
        using var cmd = cn.CreateCommand();
        cmd.CommandText = $"SELECT GiaTri_Luu FROM Check_KhoiDong WHERE ID = {id}";
        return cmd.ExecuteScalar() as string;
    }
    private static void SaiNamLan(DateTime luc)
    {
        for (int i = 0; i < 5; i++) Module_KhoaDangNhapTangDan.GhiNhanSai(luc);
    }

    [Theory]
    [InlineData(1, 0)]
    [InlineData(4, 0)]
    [InlineData(5, 2)]
    [InlineData(6, 4)]
    [InlineData(7, 6)]
    [InlineData(8, 8)]
    [InlineData(9, 10)]
    public void SoPhutKhoa_CapSoCong(int soLanSai, int soPhut)
        => Assert.Equal(soPhut, Module_KhoaDangNhapTangDan.SoPhutKhoa(soLanSai));

    [Fact]
    public void MacDinhTat_KhongKhoa()
    {
        Assert.False(Module_KhoaDangNhapTangDan.DangBat());
        Assert.Equal(TimeSpan.Zero, Module_KhoaDangNhapTangDan.ConLai(T0));
    }

    [Fact]
    public void BatTat_LuuBen_MaHoa()
    {
        Module_KhoaDangNhapTangDan.GhiBatTat(true);
        string? ma = DocDong(3);
        Assert.NotNull(ma);
        Assert.True(Module_BaoMatAES.LaChuoiMa(ma!));
        MoLaiPhanMem();
        Assert.True(Module_KhoaDangNhapTangDan.DangBat());
        Module_KhoaDangNhapTangDan.GhiBatTat(false);
        MoLaiPhanMem();
        Assert.False(Module_KhoaDangNhapTangDan.DangBat());
    }

    [Fact]
    public void BonLanDau_KhongKhoa_LanThuNam_Khoa2Phut()
    {
        Module_KhoaDangNhapTangDan.GhiBatTat(true);
        for (int i = 1; i <= 4; i++)
        {
            Assert.Equal((i, 0), Module_KhoaDangNhapTangDan.GhiNhanSai(T0));
            Assert.Equal(TimeSpan.Zero, Module_KhoaDangNhapTangDan.ConLai(T0));
        }
        Assert.Equal((5, 2), Module_KhoaDangNhapTangDan.GhiNhanSai(T0));
        Assert.Equal(TimeSpan.FromMinutes(2), Module_KhoaDangNhapTangDan.ConLai(T0));
        Assert.Equal(TimeSpan.FromSeconds(1), Module_KhoaDangNhapTangDan.ConLai(T0.AddSeconds(119)));
        Assert.Equal(TimeSpan.Zero, Module_KhoaDangNhapTangDan.ConLai(T0.AddMinutes(2)));
        // hết khóa mà sai tiếp: khóa lâu hơn
        Assert.Equal((6, 4), Module_KhoaDangNhapTangDan.GhiNhanSai(T0.AddMinutes(2)));
        Assert.Equal(TimeSpan.FromMinutes(4), Module_KhoaDangNhapTangDan.ConLai(T0.AddMinutes(2)));
    }

    [Fact]
    public void TatMoLaiPhanMem_VanConDemSaiVaKhoa_ThoiGianVanTroi()
    {
        Module_KhoaDangNhapTangDan.GhiBatTat(true);
        for (int i = 0; i < 3; i++) Module_KhoaDangNhapTangDan.GhiNhanSai(T0);
        MoLaiPhanMem();
        Assert.Equal((4, 0), Module_KhoaDangNhapTangDan.GhiNhanSai(T0));   // vẫn đếm tiếp, không về 1
        Assert.Equal((5, 2), Module_KhoaDangNhapTangDan.GhiNhanSai(T0));
        MoLaiPhanMem();
        // tắt phần mềm 30 giây rồi mở lại: còn 90 giây (thời gian khóa trôi cả khi phần mềm tắt)
        Assert.Equal(TimeSpan.FromSeconds(90), Module_KhoaDangNhapTangDan.ConLai(T0.AddSeconds(30)));
        MoLaiPhanMem();
        Assert.Equal((6, 4), Module_KhoaDangNhapTangDan.GhiNhanSai(T0.AddMinutes(5)));
    }

    [Fact]
    public void LuiGioWindows_KhongKhoaLauHonMucKhoa()
    {
        Module_KhoaDangNhapTangDan.GhiBatTat(true);
        SaiNamLan(T0);
        Assert.Equal(TimeSpan.FromMinutes(2), Module_KhoaDangNhapTangDan.ConLai(T0.AddDays(-30)));
        // đếm ngược phải chạy tiếp từ giờ mới, không đứng yên ở 02:00 chờ giờ máy đuổi kịp mốc cũ
        Assert.Equal(TimeSpan.FromSeconds(90), Module_KhoaDangNhapTangDan.ConLai(T0.AddDays(-30).AddSeconds(30)));
        Assert.Equal(TimeSpan.Zero, Module_KhoaDangNhapTangDan.ConLai(T0.AddDays(-30).AddMinutes(2)));
        // mốc mới đã lưu bền: mở lại phần mềm vẫn đúng
        MoLaiPhanMem();
        Assert.Equal(TimeSpan.FromSeconds(60), Module_KhoaDangNhapTangDan.ConLai(T0.AddDays(-30).AddSeconds(60)));
    }

    [Fact]
    public void MoiTruongPhatTrien_MoLaiKhongPhaiCho_VanGiuSoLanSai()
    {
        Module_KhoaDangNhapTangDan.GhiBatTat(true);
        SaiNamLan(T0);
        Module_KhoaDangNhapTangDan.LaMoiTruongPhatTrien = () => true;
        MoLaiPhanMem();
        Assert.Equal(TimeSpan.Zero, Module_KhoaDangNhapTangDan.ConLai(T0));
        Assert.Equal((6, 4), Module_KhoaDangNhapTangDan.GhiNhanSai(T0));   // trong lần chạy này vẫn khóa bình thường
        Assert.Equal(TimeSpan.FromMinutes(4), Module_KhoaDangNhapTangDan.ConLai(T0));
    }

    [Fact]
    public void LuuDangMaHoa_KhongChuRo()
    {
        Module_KhoaDangNhapTangDan.GhiBatTat(true);
        SaiNamLan(T0);
        string? ma = DocDong(2);
        Assert.NotNull(ma);
        Assert.True(Module_BaoMatAES.LaChuoiMa(ma!));
        Assert.DoesNotContain("5|", ma!.Substring(3));   // bỏ tiền tố "v5|"/"v6|": phần Base64 không có "|" => có "5|" là chữ rõ
    }

    [Fact]
    public void DangNhapDung_DatLaiTuDau_XoaDongDaLuu()
    {
        Module_KhoaDangNhapTangDan.GhiBatTat(true);
        SaiNamLan(T0);
        Module_KhoaDangNhapTangDan.DatLai();
        Assert.Equal(TimeSpan.Zero, Module_KhoaDangNhapTangDan.ConLai(T0));
        Assert.Null(DocDong(2));
        MoLaiPhanMem();
        Assert.Equal((1, 0), Module_KhoaDangNhapTangDan.GhiNhanSai(T0));
    }

    [Fact]
    public void DoiBatTat_XoaKhoaDangCo()
    {
        Module_KhoaDangNhapTangDan.GhiBatTat(true);
        SaiNamLan(T0);
        Module_KhoaDangNhapTangDan.GhiBatTat(false);
        Assert.Null(DocDong(2));
        Assert.Equal(TimeSpan.Zero, Module_KhoaDangNhapTangDan.ConLai(T0));
        Module_KhoaDangNhapTangDan.GhiBatTat(true);
        Assert.Equal(TimeSpan.Zero, Module_KhoaDangNhapTangDan.ConLai(T0));
        Assert.Equal((1, 0), Module_KhoaDangNhapTangDan.GhiNhanSai(T0));
    }

    /// <summary>Giờ máy (local) => UTC, để test không phụ thuộc múi giờ của máy chạy test.</summary>
    private static DateTime GioMay(int nam, int thang, int ngay, int gio, int phut, int giay = 0)
        => new DateTime(nam, thang, ngay, gio, phut, giay, DateTimeKind.Local).ToUniversalTime();

    [Fact]
    public void QuaNuaDem_TuDatLai_GoKhoaDangChay()
    {
        Module_KhoaDangNhapTangDan.GhiBatTat(true);
        DateTime truocNuaDem = GioMay(2026, 12, 9, 23, 59, 0);
        for (int i = 0; i < 4; i++) Module_KhoaDangNhapTangDan.GhiNhanSai(truocNuaDem);
        Assert.Equal((5, 2), Module_KhoaDangNhapTangDan.GhiNhanSai(truocNuaDem));
        // 23:59:59 vẫn khóa
        Assert.Equal(TimeSpan.FromSeconds(61), Module_KhoaDangNhapTangDan.ConLai(GioMay(2026, 12, 9, 23, 59, 59)));
        // 00:00:00 ngày mới: khóa gỡ, đếm lại từ đầu, dòng lưu bị xóa
        Assert.Equal(TimeSpan.Zero, Module_KhoaDangNhapTangDan.ConLai(GioMay(2026, 12, 10, 0, 0, 0)));
        Assert.Null(DocDong(2));
        Assert.Equal((1, 0), Module_KhoaDangNhapTangDan.GhiNhanSai(GioMay(2026, 12, 10, 0, 0, 5)));
    }

    [Fact]
    public void QuaNuaDem_KhiPhanMemDangTat_MoLaiDemTuDau()
    {
        Module_KhoaDangNhapTangDan.GhiBatTat(true);
        for (int i = 0; i < 3; i++) Module_KhoaDangNhapTangDan.GhiNhanSai(GioMay(2026, 12, 9, 15, 0));
        MoLaiPhanMem();
        // cùng ngày: đếm tiếp
        Assert.Equal((4, 0), Module_KhoaDangNhapTangDan.GhiNhanSai(GioMay(2026, 12, 9, 22, 0)));
        MoLaiPhanMem();
        // sáng hôm sau: đếm lại
        Assert.Equal((1, 0), Module_KhoaDangNhapTangDan.GhiNhanSai(GioMay(2026, 12, 10, 7, 0)));
    }

    [Fact]
    public void LuiGioVeNgayTruoc_KhongDatLai()
    {
        Module_KhoaDangNhapTangDan.GhiBatTat(true);
        for (int i = 0; i < 3; i++) Module_KhoaDangNhapTangDan.GhiNhanSai(GioMay(2026, 12, 9, 15, 0));
        Assert.Equal((4, 0), Module_KhoaDangNhapTangDan.GhiNhanSai(GioMay(2026, 12, 8, 15, 0)));
    }

    [Fact]
    public void DuLieuDangCu_KhongCoNgay_CoiNhuSaiHomNay()
    {
        using (var cn = Module_KetNoiCSDL.MoKetNoi(Db, pooling: false))
        using (var cmd = cn.CreateCommand())
        {
            cmd.CommandText = "CREATE TABLE IF NOT EXISTS Check_KhoiDong (ID INTEGER NOT NULL, GiaTri_Luu TEXT, PRIMARY KEY(ID AUTOINCREMENT));"
                + "INSERT INTO Check_KhoiDong (ID, GiaTri_Luu) VALUES (2, @V), (3, @B);";
            cmd.Parameters.AddWithValue("@V", Module_BaoMatAES.MaHoa_CSDL1("3|0", OCSDL1.HienMatKhau));
            cmd.Parameters.AddWithValue("@B", Module_BaoMatAES.MaHoa_CSDL1("TRUE", OCSDL1.HienMatKhau));
            cmd.ExecuteNonQuery();
        }
        MoLaiPhanMem();
        Assert.Equal((4, 0), Module_KhoaDangNhapTangDan.GhiNhanSai(GioMay(2026, 12, 9, 15, 0)));
        Assert.Equal((1, 0), Module_KhoaDangNhapTangDan.GhiNhanSai(GioMay(2026, 12, 10, 15, 0)));
    }

    [Theory]
    [InlineData(null, 0, 0L, 0)]
    [InlineData("", 0, 0L, 0)]
    [InlineData("rac", 0, 0L, 0)]
    [InlineData("3|0", 3, 0L, 0)]
    [InlineData("5|638690000000000000", 5, 638690000000000000L, 0)]
    [InlineData("5|638690000000000000|20261209", 5, 638690000000000000L, 20261209)]
    [InlineData("-1|5", 0, 0L, 0)]
    [InlineData("5|-7", 0, 0L, 0)]
    [InlineData("5|7|-1", 0, 0L, 0)]
    [InlineData("5|7|x", 0, 0L, 0)]
    [InlineData("5|7|1|2", 0, 0L, 0)]
    public void TachGiaTri_KiemTraHopLe(string? s, int soLan, long het, int ngay)
        => Assert.Equal((soLan, het, ngay), Module_KhoaDangNhapTangDan.TachGiaTri(s));

    [Theory]
    [InlineData(120_000, "02:00")]
    [InlineData(119_001, "02:00")]
    [InlineData(61_000, "01:01")]
    [InlineData(1, "00:01")]
    public void DinhDang_LamTronLenGiay(long ms, string mong)
        => Assert.Equal(mong, Module_KhoaDangNhapTangDan.DinhDang(TimeSpan.FromMilliseconds(ms)));
}
