using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Data.Sqlite;
using Xunit;
namespace PhanMemThiDua2026.Tests;
/// <summary>Nâng cấp từ bản cũ: mọi định dạng cũ đọc được ở mọi đường; ô hỏng không ném lỗi, không bị ghi đè, không kéo theo xóa dữ liệu tốt.</summary>
[Collection("OnDinhCheDo")]
public sealed class TuongThichMaHoaTests : IDisposable
{
    private readonly string _thuMuc = Directory.CreateTempSubdirectory("pmtd_tt_").FullName;
    private readonly string _cu1 = Module_DanduongGPS.DuongDanCSDL1, _cu2 = Module_DanduongGPS.DuongDanCSDL2;
    private string C1 => Path.Combine(_thuMuc, "csdl1.db");
    private string C2 => Path.Combine(_thuMuc, "csdl2.db");
    public void Dispose()
    {
        Dat("DuongDanCSDL1", _cu1);
        Dat("DuongDanCSDL2", _cu2);
        typeof(Module_BaoMatAES).GetField("_cachedSig", BindingFlags.NonPublic | BindingFlags.Static)!.SetValue(null, null);
        Module_TaiKhoan.XoaBoDemPhienBan();
        SqliteConnection.ClearAllPools();
        try { Directory.Delete(_thuMuc, true); } catch (IOException) { }
    }
    private static void Dat(string ten, string v) => typeof(Module_DanduongGPS).GetProperty(ten)!.SetValue(null, v);
    private static string M(string s) => Module_BaoMatAES.MaHoa(s);
    private static string R(string? s) => Module_BaoMatAES.GiaiMa(s);
    private static object? Chay(string db, string sql, params string[] p)
    {
        using var cn = Module_KetNoiCSDL.MoKetNoi(db, pooling: false);
        using var cmd = cn.CreateCommand();
        cmd.CommandText = sql;
        for (int i = 0; i < p.Length; i++) cmd.Parameters.AddWithValue("@p" + i, p[i]);
        return cmd.ExecuteScalar();
    }
    // Dựng lại đúng cách các bản cũ ghi, KHÔNG qua mã hiện tại
    private static byte[] KhoaCu()
    {
        char[] k = (Module_DanduongGPS.ToiYeuMeoCam1 + Module_DanduongGPS.ToiYeuMeoCam2).ToCharArray(); Array.Reverse(k);
        return SHA256.HashData(Encoding.UTF8.GetBytes(new string(k)));
    }
    private static string V1(string s)
    {
        char[] i = (Module_DanduongGPS.ToiCanChuIVMeoCam1 + Module_DanduongGPS.ToiCanChuIVMeoCam2).ToCharArray(); Array.Reverse(i);
        using Aes a = Aes.Create(); a.Key = KhoaCu();
        return Convert.ToBase64String(a.EncryptCbc(Encoding.UTF8.GetBytes(s), MD5.HashData(Encoding.UTF8.GetBytes(new string(i)))));
    }
    private static string V2(byte[] ro, byte[] khoa)
    {
        using Aes a = Aes.Create(); a.Key = khoa;
        byte[] iv = RandomNumberGenerator.GetBytes(16);
        return "v2|" + Convert.ToBase64String(iv.Concat(a.EncryptCbc(ro, iv)).ToArray());
    }
    private static string LamHong(string ma)
    {
        char[] c = ma.ToCharArray(); c[25] = c[25] == 'A' ? 'B' : 'A'; return new string(c);
    }

    [Theory]
    [InlineData("a")]
    [InlineData("Nguyễn Văn Đức – Tiểu đoàn 2")]
    [InlineData("0123456789abcdef")]
    public void DinhDangCu_DocDuocOMoiDuong(string goc)
    {
        foreach (string s in new[] { goc, string.Concat(Enumerable.Repeat(goc + ".", 900)) })   // ngắn và dài (2 đường xử lý)
            foreach (string ma in new[] { V1(s), V2(Encoding.UTF8.GetBytes(s), KhoaCu()), M(s) })
            {
                Assert.Equal(s, R(ma));
                Assert.Equal(s, Module_BaoMatAES.GiaiMaKhongLuuDem(ma));
                Assert.Equal(s, Module_BaoMatAES.GiaiMa_CSDL1(ma, OCSDL1.TenTaiKhoan));
                Assert.Equal(s, Module_BaoMatAES.GiaiMaNhanDang(ma));
                Assert.False(Module_BaoMatAES.LaOHong(ma));
            }
    }

    [Fact]
    public void NhatKyCu_AesV2_DocDuoc()
    {
        // Bản cũ ghi nhật ký "AES:" + chuỗi v2 (IV16 + CBC); trước 16/12 Form1_9/Form1_8 hiện nguyên chuỗi mã
        string cu = "AES:" + Module_BaoMatAES.MaHoaV2("Đăng nhập máy cũ");
        Assert.StartsWith(Module_BaoMatAES.PREFIX_STEALTH_V2, cu);
        Assert.Equal("Đăng nhập máy cũ", Module_BaoMatAES.GiaiMa_NhatKy(cu));
        Assert.Equal("", Module_BaoMatAES.GiaiMa_NhatKy("AES:v2|hong!!"));
        Assert.Equal("", Module_BaoMatAES.GiaiMa_NhatKy(cu.Substring(0, cu.Length - 8)));   // cụt: không ra rác
    }
    [Fact]
    public void GiaiMaNhanDang_ChuKyRong_KhongBienChuThuongThanhRac()
    {
        Chay(C1, "CREATE TABLE Key_KhoiDong (ID INTEGER, Key_1 TEXT, Key_3 TEXT)");   // có bảng, chưa có dòng khóa
        Dat("DuongDanCSDL1", C1);
        typeof(Module_BaoMatAES).GetField("_cachedSig", BindingFlags.NonPublic | BindingFlags.Static)!.SetValue(null, null);
        foreach (string s in new[] { "TRUE", "CBCS", "Thang123" }) Assert.Equal(s, Module_BaoMatAES.GiaiMaNhanDang(s));
    }

    [Fact]
    public void SaiKhoa_BiSua_KhongBaoGioRaRac()
    {
        byte[] khoaKhac = SHA256.HashData("khoa khac"u8);
        byte[] ro = Encoding.UTF8.GetBytes("Nguyễn Văn A, Tiểu đoàn 2");
        for (int i = 0; i < 5000; i++)   // ~1/256 lọt qua kiểm tra đệm => ~20 lượt từng ra chuỗi rác
        {
            string ma = V2(ro, khoaKhac);
            Assert.Equal("", Module_BaoMatAES.GiaiMaKhongLuuDem(ma));
            Assert.Equal("", Module_BaoMatAES.GiaiMaKhongLuuDem(ma[3..]));
        }
        Assert.Equal("ok", R(M("ok")));
        foreach (string x in new[] { "v2|", "v5|", "v5|!!", "v2|AAAA", "v9|AAAA", "=", "v5|" + new string('A', 5000) }) Assert.Equal("", R(x));
    }

    [Fact]
    public void MaHoa_OHongHienNguyenBanMa_LuuLaiKhongDoi_NhanLoiBiChan()
    {
        foreach (string hong in new[] { LamHong(M("Đơn vị A")), V2("x"u8.ToArray(), SHA256.HashData("k"u8)), M("Đơn vị dài dài")[..35] })
        {
            Assert.True(Module_BaoMatAES.LaOHong(hong));
            Assert.Equal(hong, M(hong));
        }
        foreach (string s in new[] { "[Lỗi giải mã]", "[LỖI GIẢI MÃ]", " [Lỗi dữ liệu] " }) Assert.Throws<InvalidOperationException>(() => M(s));
        foreach (string s in new[] { "v2|abc", "v5| ghi chú của người dùng có dấu cách", "[Ghi chú]" }) Assert.Equal(s, R(M(s)));
        Assert.False(Module_BaoMatAES.LaOHong("")); Assert.False(Module_BaoMatAES.LaOHong("chữ thường"));
    }

    [Fact]
    public void ThieuKhoa_MaHoaBaoLoi_KhongTraRong()
    {
        string cu = Module_DanduongGPS.ToiYeuMeoCam1, cu2 = Module_DanduongGPS.ToiYeuMeoCam2;
        Exception? loi = null; string csdl1 = "x", giai = "x"; string ma = M("abc");
        Module_BaoMatAES.XoaBoDemNhatKy();
        try
        {
            Module_DanduongGPS.ToiYeuMeoCam1 = Module_DanduongGPS.ToiYeuMeoCam2 = "";
            var t = new Thread(() =>   // luồng mới: chưa có động cơ mã hóa dựng sẵn
            {
                loi = Record.Exception(() => M("dữ liệu"));
                csdl1 = Module_BaoMatAES.MaHoa_CSDL1("mk", OCSDL1.MatKhau);
                giai = R(ma);
            });
            t.Start(); t.Join();
        }
        finally { Module_DanduongGPS.ToiYeuMeoCam1 = cu; Module_DanduongGPS.ToiYeuMeoCam2 = cu2; }
        Assert.IsType<InvalidOperationException>(loi);
        Assert.Equal("", csdl1);
        Assert.Equal("", giai);
        Assert.Equal("abc", R(ma));   // có khóa lại thì dùng tiếp được
    }

    [Fact]
    public void GcmLoiBatThuong_DungVaBao_KhongHaXuongV2()
    {
        object dongCo = typeof(Module_BaoMatAES).GetField("_dongCoV5", BindingFlags.NonPublic | BindingFlags.Static)!.GetValue(null)!;
        Exception? loi = null; string sau = "";
        var t = new Thread(() =>
        {
            object eng = dongCo.GetType().GetProperty("Value")!.GetValue(dongCo)!;   // động cơ riêng của luồng này
            FieldInfo gcm = eng.GetType().GetField("Gcm")!;
            object that = gcm.GetValue(eng)!;
            gcm.SetValue(eng, null);
            loi = Record.Exception(() => M("dữ liệu"));
            gcm.SetValue(eng, that);
            sau = M("dữ liệu");
        });
        t.Start(); t.Join();
        Assert.IsType<InvalidOperationException>(loi);
        Assert.StartsWith("v5|", sau);   // lỗi một lần không khóa cả phiên xuống định dạng cũ
        Assert.Equal("dữ liệu", R(sau));
    }

    [Fact]
    public void GapOHong_BaoDungMotLan()
    {
        var co = typeof(Module_BaoMatAES).GetField("_daBaoOHong", BindingFlags.NonPublic | BindingFlags.Static)!;
        int so = 0;
        try
        {
            co.SetValue(null, 0);
            Module_BaoMatAES.KhiGapOHong = () => so++;
            R("chữ thường"); R(Module_BaoMatAES.MaHoa_CSDL1("a", OCSDL1.Token));
            Assert.Equal(0, so);
            R(LamHong(M("a b c d e f"))); R(LamHong(M("a b c d e f")));
            Assert.Equal(1, so);
        }
        finally { Module_BaoMatAES.KhiGapOHong = null; co.SetValue(null, 0); }
    }

    [Fact]
    public void BaNhat_OHongODanhSachGoc_KhongXoaThanhTich()
    {
        Chay(C2, "CREATE TABLE _x(a); DROP TABLE _x;");
        Module_DamBaoCauTruc.DamBaoTatCa(C2, null, null);
        Dat("DuongDanCSDL2", C2);
        Chay(C2, "INSERT OR REPLACE INTO PhienBan_DoiTuong (ID, DoiTuong) VALUES (1, @p0)", M(Module_CheDoDoiTuong.TEN_CBCS));
        Module_TaiKhoan.XoaBoDemPhienBan();
        string goc = Module_CheDoDoiTuong.DanhSach(CheDoDoiTuong.CBCS), bn = Module_CheDoDoiTuong.BaNhat(CheDoDoiTuong.CBCS);
        const string cot = "(STT, HoVaTen, SoHieu, NamSinh, QueQuan, NgayVaoCAND, CapBac, ChucVu, DonVi, PhanLoai, GhiChu";
        void Them(string ten, string sh) => Chay(C2, $"INSERT INTO {goc} {cot}) VALUES (1,@p0,@p1,'','','','','',@p2,@p3,'')", M(ten), M(sh), M("Đội 1"), M("Loại 1"));
        Them("Người A", "111111"); Them("Người B", "222222"); Them("Người C", "333333");
        bool DongBo() => (bool)typeof(Form5_2_BaNhat_QuanLy).GetMethod("DongBoLoai1", BindingFlags.NonPublic | BindingFlags.Static)!.Invoke(null, null)!;
        long Dem() => Convert.ToInt64(Chay(C2, $"SELECT COUNT(*) FROM [{bn}] WHERE ID <> -1"));
        Assert.True(DongBo());
        Assert.Equal(3, Dem());
        Chay(C2, $"UPDATE [{bn}] SET ThanhTich = @p0", M("Thành tích"));
        string IdTen(string ten) { using var cn = Module_KetNoiCSDL.MoKetNoi(C2, pooling: false); using var c = cn.CreateCommand(); c.CommandText = $"SELECT ID, HoVaTen FROM {goc}"; using var r = c.ExecuteReader(); while (r.Read()) if (R(r.GetString(1)) == ten) return r.GetInt64(0).ToString(); return "0"; }
        string a = IdTen("Người A"), b = IdTen("Người B"), c3 = IdTen("Người C");
        Chay(C2, $"UPDATE {goc} SET SoHieu = @p0 WHERE ID = {a}", LamHong(M("111111")));
        Chay(C2, $"UPDATE {goc} SET PhanLoai = @p0 WHERE ID = {b}", LamHong(M("Loại 1")));
        Chay(C2, $"UPDATE {goc} SET HoVaTen = @p0, DonVi = @p1 WHERE ID = {c3}", LamHong(M("Người C")), M("Đội 9"));
        DongBo();
        Assert.Equal(3, Dem());
        Assert.Equal(3L, Convert.ToInt64(Chay(C2, $"SELECT COUNT(*) FROM [{bn}] WHERE ThanhTich <> ''")));
        using (var cn = Module_KetNoiCSDL.MoKetNoi(C2, pooling: false))
        using (var cmd = cn.CreateCommand())
        {
            cmd.CommandText = $"SELECT HoVaTen, DonVi FROM [{bn}] WHERE ID <> -1";
            using var rd = cmd.ExecuteReader();
            var ds = new List<string>();
            while (rd.Read()) ds.Add(R(rd.GetString(0)) + "|" + R(rd.GetString(1)));
            Assert.Contains("Người C|Đội 9", ds);   // ô tốt vẫn cập nhật, ô hỏng không đè lên họ tên còn tốt
        }
        // Dữ liệu lành trở lại thì vẫn loại người không còn Loại 1 như trước
        Chay(C2, $"UPDATE {goc} SET SoHieu = @p0 WHERE ID = {a}", M("111111"));
        Chay(C2, $"UPDATE {goc} SET PhanLoai = @p0 WHERE ID = {b}", M("Loại 2"));
        Assert.True(DongBo());
        Assert.Equal(2, Dem());
    }

    [Fact]
    public void KhenThuong_DonViHong_DoiTinhTrangKhongGhiRongDeLen()
    {
        string c4 = Path.Combine(_thuMuc, "csdl4.db");
        using var cn = Module_KetNoiCSDL.MoKetNoi(c4, pooling: false);
        Module_BangKhenThuong.DamBao(cn, null, CheDoDoiTuong.CBCS);
        string bang = Module_CheDoDoiTuong.KhenThuongNguoi(CheDoDoiTuong.CBCS), hong = LamHong(M("Đội 1")), ten = M("Người A");
        using var cmd = cn.CreateCommand();
        cmd.CommandText = $"INSERT INTO {bang} (HoVaTen, SoHieu, DonVi, TinhTrang, SoLuong_Khen) VALUES (@a, @b, @c, 'x', '0')";
        cmd.Parameters.AddWithValue("@a", ten); cmd.Parameters.AddWithValue("@b", M("111111")); cmd.Parameters.AddWithValue("@c", hong);
        cmd.ExecuteNonQuery();
        var kq = Module_DongBoKhenThuong.DongBo(cn, CheDoDoiTuong.CBCS, new Dictionary<string, Module_DongBoKhenThuong.NguoiPhanLoai>(),
            new Dictionary<string, Module_DongBoKhenThuong.GiayKhenTom>(), choPhepGhi: true);
        Assert.Equal(1, kq.CapNhat);
        cmd.CommandText = $"SELECT HoVaTen || ' ' || DonVi || ' ' || TinhTrang FROM {bang}";
        Assert.Equal($"{ten} {hong} {Module_HeThong.TT_CHUYEN_CONG_TAC}", cmd.ExecuteScalar());
    }

    [Fact]
    public void SoVang_SoVaoSoHong_KhongCapSoDeLen()
    {
        using var cn = Module_KetNoiCSDL.MoKetNoi(C2, pooling: false);
        using var cmd = cn.CreateCommand();
        string hong = LamHong(M("so 7 trong so"));
        cmd.CommandText = "CREATE TABLE sv (ID INTEGER PRIMARY KEY, STT INTEGER, SoTTTrongSo TEXT); INSERT INTO sv VALUES (1,1,@h),(2,2,''),(3,3,@n)";
        cmd.Parameters.AddWithValue("@h", hong); cmd.Parameters.AddWithValue("@n", M("5"));
        cmd.ExecuteNonQuery();
        Assert.Equal(new Dictionary<int, string> { [2] = "6" }, Module_BaNhat.CapSoVaoSoConThieu(cn, null, "sv"));
        cmd.CommandText = "SELECT SoTTTrongSo FROM sv WHERE ID = 1";
        Assert.Equal(hong, cmd.ExecuteScalar());
    }

    [Fact]
    public void BangNhapTam_DongTrangLaXoaSach_KhongDungVaoTrangMoi()
    {
        void Ghi() => Chay(C2, "CREATE TABLE IF NOT EXISTS DanhSach_Nhap (ID INTEGER PRIMARY KEY, HoVaTen TEXT); DELETE FROM DanhSach_Nhap; INSERT INTO DanhSach_Nhap (HoVaTen) VALUES ('NGUOI_BI_MAT_123')");
        long Dem() => Convert.ToInt64(Chay(C2, "SELECT COUNT(*) FROM DanhSach_Nhap"));
        Assert.Equal(0, Module_BangNhapTam.XoaConSot(C2));   // chưa có tệp
        Ghi();
        Assert.Equal(1, Module_BangNhapTam.XoaConSot(C2));   // bản cũ để lại
        Assert.DoesNotContain("NGUOI_BI_MAT_123", Encoding.Latin1.GetString(File.ReadAllBytes(C2)));
        // Bản cũ xóa không ghi 0 => hồ sơ còn trong trang trống; lần dọn sau phải xóa luôn phần đó
        Chay(C2, "PRAGMA secure_delete = OFF; CREATE TABLE cu (a TEXT); WITH RECURSIVE s(i) AS (SELECT 1 UNION ALL SELECT i+1 FROM s WHERE i < 3000) INSERT INTO cu SELECT 'HO_SO_CU_' || i || hex(zeroblob(40)) FROM s; DROP TABLE cu;");
        Assert.Contains("HO_SO_CU_", Encoding.Latin1.GetString(File.ReadAllBytes(C2)));
        Ghi();
        Assert.Equal(1, Module_BangNhapTam.XoaConSot(C2));
        Assert.DoesNotContain("HO_SO_CU_", Encoding.Latin1.GetString(File.ReadAllBytes(C2)));
        Assert.Equal("ok", Chay(C2, "PRAGMA integrity_check"));
        object trangCu = new(), trangMoi = new();
        Module_BangNhapTam.Chiem(trangCu, Ghi);
        Module_BangNhapTam.Chiem(trangMoi, Ghi);
        Module_BangNhapTam.XoaKhiDongForm(C2, trangCu);      // lệnh xóa của trang cũ đến muộn
        Assert.Equal(0, Module_BangNhapTam.XoaConSot(C2));   // bước bảo trì chạy lúc trang đang mở
        Assert.Equal(1, Dem());
        Module_BangNhapTam.XoaKhiDongForm(C2, trangMoi);
        Assert.Equal(0, Dem());
    }
}
