using System.Data;
using System.Reflection;
using Microsoft.Data.Sqlite;
using System.Drawing;
using System.Windows.Forms;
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
        Module_HoTroLuuDataTheoNamCu.CapNhatTinhTrangLichSuTuDanhSachGoc(_c2, tep);
        Module_HoTroLuuDataTheoNamCu.CapNhatTinhTrangThiDuaNamCu(_c2, tep);
        Assert.Equal(Module_HeThong.TT_DANG_CONG_TAC, Chay(tep, $"SELECT TinhTrang FROM {bang}"));
    }

    [Fact]
    public void TepNamCu_GocCoSoHieuHong_KhongChuyenNhamSangChuyenCongTac()
    {
        DatCheDo(Module_CheDoDoiTuong.TEN_TANBINH);
        ThemNguoi(CheDoDoiTuong.TanBinh, "Tân binh A", "TB00001");
        // Người thứ hai của danh sách gốc có ô Số hiệu không giải mã được (không biết là ai)
        char[] c = M("TB00002").ToCharArray(); c[25] = c[25] == 'A' ? 'B' : 'A';
        string hong = new string(c);
        Assert.True(Module_BaoMatAES.LaOHong(hong));
        Chay(_c2, $"INSERT INTO {Module_CheDoDoiTuong.DanhSach(CheDoDoiTuong.TanBinh)} (STT, HoVaTen, SoHieu, NamSinh, DonVi) VALUES (2, @p0, @p1, @p2, @p3)",
            M("Tân binh B"), hong, M("2000"), M("Đơn vị A"));
        string tep = Path.Combine(_thuMuc, "ThiDua_TanBinh_Nam2025.db"), bang = Module_CheDoDoiTuong.ThiDuaThang(CheDoDoiTuong.TanBinh);
        Chay(tep, Module_CheDoDoiTuong.DdlThiDuaThangNhomTuan(bang));
        Chay(tep, $"INSERT INTO {bang} (HoVaTen, SoHieu, TinhTrang) VALUES (@p0, @p1, @p2)", M("Tân binh B"), M("TB00002"), Module_HeThong.TT_DANG_CONG_TAC);
        Module_HoTroLuuDataTheoNamCu.CapNhatTinhTrangLichSuTuDanhSachGoc(_c2, tep);
        Module_HoTroLuuDataTheoNamCu.CapNhatTinhTrangThiDuaNamCu(_c2, tep);
        Assert.Equal(Module_HeThong.TT_DANG_CONG_TAC, Chay(tep, $"SELECT TinhTrang FROM {bang}"));
        // Gốc đọc được hết thì người không còn trong danh sách mới bị chuyển
        Chay(_c2, $"DELETE FROM {Module_CheDoDoiTuong.DanhSach(CheDoDoiTuong.TanBinh)} WHERE STT = 2");
        Module_HoTroLuuDataTheoNamCu.CapNhatTinhTrangLichSuTuDanhSachGoc(_c2, tep);
        Assert.Equal(Module_HeThong.TT_CHUYEN_CONG_TAC, Chay(tep, $"SELECT TinhTrang FROM {bang}"));
    }

    [Fact]
    public void NapExcel_DanhSachCoSoHieuHong_ChiXoaHetRoiNapMoiDuocGhi()
    {
        DatCheDo(Module_CheDoDoiTuong.TEN_CBCS);
        string bang = Module_CheDoDoiTuong.DanhSach(CheDoDoiTuong.CBCS);
        ThemNguoi(CheDoDoiTuong.CBCS, "Cán bộ A", "123456");
        char[] c = M("654321").ToCharArray(); c[25] = c[25] == 'A' ? 'B' : 'A';
        Chay(_c2, $"INSERT INTO {bang} (STT, HoVaTen, SoHieu, NamSinh, DonVi) VALUES (2, @p0, @p1, @p2, @p3)", M("Cán bộ B"), new string(c), M("1990"), M("Đơn vị A"));
        string tep = Path.Combine(_thuMuc, "nap.xlsx");
        using (var wb = new ClosedXML.Excel.XLWorkbook())
        {
            var ws = wb.Worksheets.Add("DSCBCS_PhanMemThiDua2026");
            string[] tieuDe = { "STT", "Họ và tên", "Số hiệu", "Năm sinh", "Quê quán", "Ngày vào CAND", "Cấp bậc", "Chức vụ", "Đơn vị", "Phân loại", "Ghi chú" };
            for (int i = 0; i < tieuDe.Length; i++) ws.Cell(1, i + 1).Value = tieuDe[i];
            string[] dong = { "1", "Cán bộ C", "777777", "1995", "Hà Nội", "01/2015", "Thượng úy", "Cán bộ", "Đơn vị A", "Loại 2", "" };
            for (int i = 0; i < dong.Length; i++) ws.Cell(2, i + 1).Value = dong[i];
            wb.SaveAs(tep);
        }
        foreach (var cach in new[] { CachNapExcel.NapThem, CachNapExcel.ChiCapNhat })
            Assert.Throws<InvalidDataException>(() => Module_XuatNhapDuLieuThiDua.NhapDanhSachExcel(tep, cach, dongYCanhBao: true));
        Assert.Equal(2L, Chay(_c2, $"SELECT COUNT(*) FROM {bang}"));   // chưa ghi gì
        var kq = Module_XuatNhapDuLieuThiDua.NhapDanhSachExcel(tep, CachNapExcel.XoaHetRoiNap, dongYCanhBao: true);
        Assert.Equal(1, kq.SoDongNap);
        Assert.Equal(1L, Chay(_c2, $"SELECT COUNT(*) FROM {bang}"));
    }

    private static readonly string[] TieuDeDanhSach = { "STT", "Họ và tên", "Số hiệu", "Năm sinh", "Quê quán", "Ngày vào CAND", "Cấp bậc", "Chức vụ", "Đơn vị", "Phân loại", "Ghi chú" };
    private static string SheetDanhSach(CheDoDoiTuong c) => c switch
    {
        CheDoDoiTuong.TanBinh => "DSTanBinh_PhanMemThiDua2026",
        CheDoDoiTuong.HocVien => "DSHocVien_PhanMemThiDua2026",
        _ => "DSCBCS_PhanMemThiDua2026"
    };
    private string TaoTepDanhSach(string ten, string sheet, params string[][] dong)
    {
        string tep = Path.Combine(_thuMuc, ten);
        using var wb = new ClosedXML.Excel.XLWorkbook();
        var ws = wb.Worksheets.Add(sheet);
        for (int i = 0; i < TieuDeDanhSach.Length; i++) ws.Cell(1, i + 1).Value = TieuDeDanhSach[i];
        for (int r = 0; r < dong.Length; r++)
            for (int i = 0; i < dong[r].Length; i++) ws.Cell(r + 2, i + 1).Value = dong[r][i];
        wb.SaveAs(tep);
        return tep;
    }
    /// <summary>(Họ tên, Số hiệu) đã giải mã của bảng danh sách một chế độ.</summary>
    private List<(string Ten, string SoHieu)> DocDanhSach(CheDoDoiTuong c)
    {
        var ds = new List<(string, string)>();
        using var cn = Module_KetNoiCSDL.MoKetNoi(_c2, pooling: false);
        using var cmd = cn.CreateCommand();
        cmd.CommandText = $"SELECT HoVaTen, SoHieu FROM {Module_CheDoDoiTuong.DanhSach(c)} ORDER BY STT";
        using var rd = cmd.ExecuteReader();
        while (rd.Read()) ds.Add((Module_BaoMatAES.GiaiMa(rd.GetString(0)), Module_BaoMatAES.GiaiMa(rd.GetString(1))));
        return ds;
    }
    /// <summary>Xuất danh sách bằng đúng hàm dựng tệp của phần mềm (không qua hộp lưu tệp).</summary>
    private string XuatDanhSach(string ten, bool laNhomTuan)
    {
        var ham = typeof(Module_XuatNhapDuLieuThiDua).GetMethod("TaoWorkbookDanhSach", BindingFlags.NonPublic | BindingFlags.Static)!;
        var thamSo = new object?[] { laNhomTuan, false, 0 };
        using var wb = (ClosedXML.Excel.XLWorkbook)ham.Invoke(null, thamSo)!;
        string tep = Path.Combine(_thuMuc, ten);
        wb.SaveAs(tep);
        return tep;
    }

    /// <summary>
    /// Tân binh / Học viên: nạp tệp gõ tay (chưa có Số hiệu) => cấp mã tạm đúng chế độ; xuất ra rồi nạp lại không đổi người, không đổi mã;
    /// tệp này đem sang chế độ kia hoặc CBCS thì bị từ chối; dữ liệu của 2 chế độ còn lại không bị đụng.
    /// </summary>
    [Theory]
    [InlineData(Module_CheDoDoiTuong.TEN_TANBINH, CheDoDoiTuong.TanBinh, Module_CheDoDoiTuong.TEN_HOCVIEN, CheDoDoiTuong.HocVien)]
    [InlineData(Module_CheDoDoiTuong.TEN_HOCVIEN, CheDoDoiTuong.HocVien, Module_CheDoDoiTuong.TEN_TANBINH, CheDoDoiTuong.TanBinh)]
    public void XuatNapExcelDanhSach_NhomTuan_KhuHoiDungCheDo_KhongLanSangCheDoKhac(string ten, CheDoDoiTuong c, string tenKhac, CheDoDoiTuong khac)
    {
        ThemNguoi(CheDoDoiTuong.CBCS, "Cán bộ giữ nguyên", "123456");
        ThemNguoi(khac, "Người chế độ kia", Module_CheDoDoiTuong.TaoMaTam(khac, 1));
        DatCheDo(ten);
        Assert.Equal(c, Module_CheDoDoiTuong.Hien);

        // 1. Tệp gõ tay, chưa có Số hiệu
        string tep1 = TaoTepDanhSach("go_tay.xlsx", SheetDanhSach(c),
            new[] { "1", "Nguyễn Văn An", "", "2005", "Hà Nội", "", "Binh nhì", "", "Đại đội 1", "", "" },
            new[] { "2", "Trần Thị Bình", "", "2006", "Nam Định", "", "Binh nhì", "", "Đại đội 1", "", "" },
            new[] { "3", "Lê Văn Cường", "", "2005", "Thái Bình", "", "Binh nhì", "", "Đại đội 2", "", "" });
        var kq = Module_XuatNhapDuLieuThiDua.NhapDanhSachExcel(tep1, CachNapExcel.XoaHetRoiNap, dongYCanhBao: true);
        Assert.Equal(3, kq.SoDongNap);
        var sau1 = DocDanhSach(c);
        Assert.Equal(3, sau1.Count);
        Assert.All(sau1, x => Assert.True(Module_CheDoDoiTuong.LaMaTamDungMau(c, x.SoHieu), x.SoHieu));
        Assert.Equal(3, sau1.Select(x => x.SoHieu).Distinct(StringComparer.OrdinalIgnoreCase).Count());

        // 2. Xuất bằng hàm của phần mềm: đúng sheet của chế độ, đủ 3 người + mã
        string tep2 = XuatDanhSach("xuat.xlsx", laNhomTuan: true);
        using (var wb = new ClosedXML.Excel.XLWorkbook(tep2))
        {
            Assert.True(wb.Worksheets.Contains(SheetDanhSach(c)));
            var ws = wb.Worksheet(SheetDanhSach(c));
            var maTrongTep = Enumerable.Range(2, 3).Select(r => ws.Cell(r, 3).GetString().Trim()).ToHashSet(StringComparer.OrdinalIgnoreCase);
            Assert.True(maTrongTep.SetEquals(sau1.Select(x => x.SoHieu)));
        }
        // 3. Nạp lại tệp vừa xuất: "Chỉ cập nhật" và "Nạp thêm" không sinh người / mã mới
        Module_XuatNhapDuLieuThiDua.NhapDanhSachExcel(tep2, CachNapExcel.ChiCapNhat, dongYCanhBao: true);
        Assert.Equal(sau1, DocDanhSach(c));
        var kqThem = Module_XuatNhapDuLieuThiDua.NhapDanhSachExcel(tep2, CachNapExcel.NapThem, dongYCanhBao: true);
        Assert.Equal(0, kqThem.SoDongNap);
        Assert.Equal(sau1, DocDanhSach(c));
        // "Xóa hết rồi nạp" bằng tệp đã xuất: giữ đúng mã cũ (không cấp lại)
        Module_XuatNhapDuLieuThiDua.NhapDanhSachExcel(tep2, CachNapExcel.XoaHetRoiNap, dongYCanhBao: true);
        Assert.Equal(sau1, DocDanhSach(c));

        // 4. Đem tệp sang chế độ kia / CBCS: từ chối, không ghi gì
        DatCheDo(tenKhac);
        foreach (var cach in Enum.GetValues<CachNapExcel>())
            Assert.Throws<InvalidDataException>(() => Module_XuatNhapDuLieuThiDua.NhapDanhSachExcel(tep2, cach, dongYCanhBao: true));
        DatCheDo(Module_CheDoDoiTuong.TEN_CBCS);
        foreach (var cach in Enum.GetValues<CachNapExcel>())
            Assert.Throws<InvalidDataException>(() => Module_XuatNhapDuLieuThiDua.NhapDanhSachExcel(tep2, cach, dongYCanhBao: true));

        // 5. Tệp mang mã tạm của chế độ kia nhưng đặt đúng tên sheet: từng dòng bị từ chối, không lẫn vào
        DatCheDo(ten);
        string tepLan = TaoTepDanhSach("lan.xlsx", SheetDanhSach(c),
            new[] { "1", "Người lạc chế độ", Module_CheDoDoiTuong.TaoMaTam(khac, 7), "2005", "Hà Nội", "", "", "", "Đại đội 1", "", "" });
        var kqLan = Module_XuatNhapDuLieuThiDua.NhapDanhSachExcel(tepLan, CachNapExcel.NapThem, dongYCanhBao: true);
        Assert.Equal(0, kqLan.SoDongNap);
        Assert.Contains(kqLan.DongLoi, l => l.Contains(Module_CheDoDoiTuong.TaoMaTam(khac, 7)));
        Assert.Equal(sau1, DocDanhSach(c));

        // Hai chế độ còn lại nguyên vẹn
        Assert.Equal(new[] { ("Cán bộ giữ nguyên", "123456") }, DocDanhSach(CheDoDoiTuong.CBCS));
        Assert.Equal(new[] { ("Người chế độ kia", Module_CheDoDoiTuong.TaoMaTam(khac, 1)) }, DocDanhSach(khac));
    }

    /// <summary>Nạp Excel thi đua ở chế độ tương thích (tệp mất dấu phiên bản) XÓA HẾT bảng rồi ghi: tệp của chế độ khác phải bị chặn.</summary>
    [Fact]
    public void NapThiDuaTuongThich_TepCheDoKhac_BiChan()
    {
        ThemNguoi(CheDoDoiTuong.TanBinh, "Tân binh A", "TB00001");
        ThemNguoi(CheDoDoiTuong.HocVien, "Học viên A", "HV00001");
        ThemNguoi(CheDoDoiTuong.CBCS, "Cán bộ A", "123456");
        void Chan(CheDoDoiTuong c, params string[] tep) =>
            Assert.Throws<InvalidDataException>(() => Module_XuatNhapDuLieuThiDua.KiemTraSoHieuTepThiDua(tep, c, _c2));
        void Cho(CheDoDoiTuong c, params string[] tep) => Module_XuatNhapDuLieuThiDua.KiemTraSoHieuTepThiDua(tep, c, _c2);
        // Mã tạm của chế độ khác
        Chan(CheDoDoiTuong.HocVien, "HV00001", "TB00001");
        Chan(CheDoDoiTuong.TanBinh, "TB00001", "hv00002");
        Chan(CheDoDoiTuong.CBCS, "123456", "TB00009");
        // Không ai khớp danh sách của chế độ đang chạy
        Chan(CheDoDoiTuong.TanBinh, "TB00077");
        Chan(CheDoDoiTuong.CBCS, "654321");
        // Đúng chế độ (kể cả Số hiệu đang mã hóa, có khoảng trắng, khác hoa/thường) => cho nạp
        Cho(CheDoDoiTuong.TanBinh, " tb00001 ", "TB00002", "");
        Cho(CheDoDoiTuong.HocVien, Module_BaoMatAES.MaHoa("HV00001"));
        Cho(CheDoDoiTuong.CBCS, "123456", "111111");
        // Tệp không có Số hiệu nào / danh sách đang trống => không chặn (không có gì để đối chiếu)
        Cho(CheDoDoiTuong.TanBinh, "", "  ");
        Chay(_c2, $"DELETE FROM {Module_CheDoDoiTuong.DanhSach(CheDoDoiTuong.HocVien)}");
        Cho(CheDoDoiTuong.HocVien, "HV00005");
        Chan(CheDoDoiTuong.HocVien, "TB00005");   // mã của chế độ khác vẫn chặn
    }

    /// <summary>Mã tạm "ID....." của dữ liệu cũ: phần mềm vẫn coi là mã hợp lệ ở Tân binh/Học viên => nạp Excel cũng phải nhận.</summary>
    [Fact]
    public void MaCuID_HopLeChoNhomTuan_KhongChoCBCS()
    {
        Assert.True(Module_SoHieuKhiNhap.HopLe(CheDoDoiTuong.TanBinh, "ID00005"));
        Assert.True(Module_SoHieuKhiNhap.HopLe(CheDoDoiTuong.HocVien, "id12345"));
        Assert.False(Module_SoHieuKhiNhap.HopLe(CheDoDoiTuong.CBCS, "ID00005"));
        Assert.False(Module_SoHieuKhiNhap.HopLe(CheDoDoiTuong.TanBinh, "ID12"));
        Assert.False(Module_CheDoDoiTuong.LaMaTamDungMau(CheDoDoiTuong.HocVien, "ID00005"));   // không bị coi là mã của chế độ khác
    }

    /// <summary>Đọc chế độ: ưu tiên dòng ID = 1, CSDL cũ không có dòng đó / lưu chữ rõ vẫn ra đúng chế độ (không tự về CBCS).</summary>
    [Fact]
    public void DocCheDo_DongKhacID1HoacChuRo_VanDungCheDo()
    {
        Chay(_c2, "DELETE FROM PhienBan_DoiTuong");
        Chay(_c2, "INSERT INTO PhienBan_DoiTuong (ID, DoiTuong) VALUES (5, @p0)", M(Module_CheDoDoiTuong.TEN_HOCVIEN));
        Module_TaiKhoan.XoaBoDemPhienBan();
        Assert.Equal(CheDoDoiTuong.HocVien, Module_CheDoDoiTuong.Hien);
        Chay(_c2, "INSERT INTO PhienBan_DoiTuong (ID, DoiTuong) VALUES (1, @p0)", Module_CheDoDoiTuong.TEN_TANBINH);   // chữ rõ, ID = 1 được ưu tiên
        Module_TaiKhoan.XoaBoDemPhienBan();
        Assert.Equal(CheDoDoiTuong.TanBinh, Module_CheDoDoiTuong.Hien);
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

    [Fact]
    public void ThongKeTruyVanCu_DuocBo()
    {
        Chay(_c2, "ANALYZE;");
        Assert.Equal(1L, Chay(_c2, "SELECT COUNT(*) FROM sqlite_master WHERE name = 'sqlite_stat1'"));
        Module_DamBaoCauTruc.DamBaoTatCa(_c2, null, _c4);
        Assert.Equal(0L, Chay(_c2, "SELECT COUNT(*) FROM sqlite_master WHERE name = 'sqlite_stat1'"));
    }

    private static Module_NapKetQuaTuDonVi.DongTep Dong(int dong, string soHieu, string donVi, string phanLoai, string hoTen, string namSinh = "1990", string? ngay = null)
    {
        var d = new Module_NapKetQuaTuDonVi.DongTep { Dong = dong, SoHieu = soHieu, DonVi = donVi, PhanLoai = phanLoai };
        d.ThongTin[0] = hoTen; d.ThongTin[1] = namSinh; d.ThongTin[3] = ngay;
        return d;
    }
    private void ThemDayDu(string ten, string soHieu, string donVi, string ngay = "01/02/2010") =>
        Chay(_c2, "INSERT INTO DanhSach_CBCS (STT, HoVaTen, SoHieu, NamSinh, DonVi, NgayVaoCAND, PhanLoai) VALUES (1, @p0, @p1, @p2, @p3, @p4, @p5)",
            M(ten), M(soHieu), M("1990"), M(donVi), M(ngay), M("Cũ"));
    private string PhanLoaiCua(string soHieu, out string hoTen)
    {
        using var cn = Module_KetNoiCSDL.MoKetNoi(_c2, pooling: false);
        using var cmd = cn.CreateCommand();
        cmd.CommandText = "SELECT SoHieu, PhanLoai, HoVaTen FROM DanhSach_CBCS";
        using var rd = cmd.ExecuteReader();
        while (rd.Read())
            if (Module_BaoMatAES.GiaiMa(rd.GetString(0)) == soHieu) { hoTen = Module_BaoMatAES.GiaiMa(rd.GetString(2)); return Module_BaoMatAES.GiaiMa(rd.GetString(1)); }
        throw new InvalidOperationException(soHieu);
    }

    [Fact]
    public void NapTuDonVi_NhanDienTheoSoHieu_KhongCanKhopTenDonVi_VaChuaGhiThongTin()
    {
        DatCheDo(Module_CheDoDoiTuong.TEN_CBCS);
        // Máy cấp trên đặt tên đơn vị kiểu "C1-D2-E09"; tệp từ Tiểu đoàn ghi "C1,D2"
        ThemDayDu("Nguyễn Văn A", "111111", "C1-D2-E09");
        ThemDayDu("Trần Văn B", "222222", "C2-D2-E09");
        ThemDayDu("Lê Văn C", "333333", "C1-D2-E09");
        ThemDayDu("Phạm Văn D", "444444", "C1-D2-E09");
        var tep = new List<Module_NapKetQuaTuDonVi.DongTep>
        {
            Dong(2, "111111", "C1,D2", "Loại 1", "Nguyễn Văn Anh", ngay: "1/2/2010"),   // đổi tên: liệt kê; ngày cùng ngày khác cách ghi: không tính
            Dong(3, "222222", "", "Loại 2", "Trần Văn B"),                              // tên đơn vị trong tệp không dùng
            Dong(4, "333333", "C1,D2", "Loại 2", "Lê Văn C"),
            Dong(5, "333333", "C1,D2", "Loại 3", "Lê Văn C"),                           // lặp số hiệu trong tệp: bỏ cả hai
            Dong(6, "", "C1,D2", "Loại 1", "Phạm Văn D"),                               // thiếu số hiệu: không dò theo tên
            Dong(7, "555555", "C1,D2", "Loại 1", "Người lạ"),                           // không có trong phần mềm
        };
        // Nhận dạng (chỉ xem): không ghi gì
        var xem = Module_NapKetQuaTuDonVi.CapNhatPhanLoai(_c2, tep, chiXem: true);
        Assert.Equal(2, xem.SoCapNhat);
        Assert.Equal(4, xem.KhongTimThay.Count);
        Assert.Equal(new[] { ("C1-D2-E09", 1), ("C2-D2-E09", 1) }, xem.DonVi);
        Assert.Equal("Cũ", PhanLoaiCua("111111", out _));
        // Nạp
        var kq = Module_NapKetQuaTuDonVi.CapNhatPhanLoai(_c2, tep);
        Assert.Equal(2, kq.SoCapNhat);
        Assert.Equal("Loại 1", PhanLoaiCua("111111", out string ten));
        Assert.Equal("Nguyễn Văn A", ten);                       // chưa đồng ý thì họ tên KHÔNG bị ghi
        Assert.Equal("Loại 2", PhanLoaiCua("222222", out _));
        Assert.Equal("Cũ", PhanLoaiCua("333333", out _));
        Assert.Equal("Cũ", PhanLoaiCua("444444", out _));
        var khac = Assert.Single(kq.KhacThongTin);
        var sua = Assert.Single(khac.Sua);
        Assert.Equal(("Nguyễn Văn A", "Nguyễn Văn Anh"), (sua.Cu, sua.Moi));
        // Người dùng đánh dấu cập nhật thông tin: ghi tên mới theo tệp
        Assert.Single(Module_NapKetQuaTuDonVi.GhiThongTin(_c2, kq.KhacThongTin));
        Assert.Equal("Loại 1", PhanLoaiCua("111111", out ten));
        Assert.Equal("Nguyễn Văn Anh", ten);
    }

    private string TaoTep(string ten, params (string SoHieu, string HoTen, string PhanLoai)[] dong) => TaoTep(ten, "DS", dong);
    private string TaoTep(string ten, string sheet, params (string SoHieu, string HoTen, string PhanLoai)[] dong)
    {
        string tep = Path.Combine(_thuMuc, ten);
        using var wb = new ClosedXML.Excel.XLWorkbook();
        var ws = wb.AddWorksheet(sheet);
        string[] tieuDe = { "STT", "Họ và tên", "Số hiệu", "Đơn vị", "Phân loại" };
        for (int c = 0; c < tieuDe.Length; c++) ws.Cell(1, c + 1).Value = tieuDe[c];
        for (int r = 0; r < dong.Length; r++)
        {
            ws.Cell(r + 2, 1).Value = r + 1;
            ws.Cell(r + 2, 2).Value = dong[r].HoTen;
            ws.Cell(r + 2, 3).Value = dong[r].SoHieu;
            ws.Cell(r + 2, 4).Value = "C1,D2";
            ws.Cell(r + 2, 5).Value = dong[r].PhanLoai;
        }
        wb.SaveAs(tep);
        return tep;
    }
    /// <summary>Chạy việc bất đồng bộ của cửa sổ trên luồng STA, bơm thông điệp tới khi xong.</summary>
    [ThreadStatic] private static Exception? _loiGiaoDien;
    private static void Cho(Func<Task> viec, int toiDaMs = 15000)
    {
        // Không có Application.Run: DoEvents gỡ ngữ cảnh WinForms khi thoát => cài lại để await quay về luồng giao diện như khi chạy thật
        if (SynchronizationContext.Current is not WindowsFormsSynchronizationContext)
            SynchronizationContext.SetSynchronizationContext(new WindowsFormsSynchronizationContext());
        var t = viec();
        var dh = System.Diagnostics.Stopwatch.StartNew();
        while (!t.IsCompleted && _loiGiaoDien == null && dh.ElapsedMilliseconds < toiDaMs) { System.Windows.Forms.Application.DoEvents(); Thread.Sleep(5); }
        if (_loiGiaoDien != null) System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(_loiGiaoDien).Throw();
        Assert.True(t.IsCompleted, "quá thời gian");
        t.GetAwaiter().GetResult();
    }
    private static void BomThongDiep(int ms)
    {
        var dh = System.Diagnostics.Stopwatch.StartNew();
        while (dh.ElapsedMilliseconds < ms) { System.Windows.Forms.Application.DoEvents(); Thread.Sleep(5); }
    }

    [Fact]
    public void NapTuDonVi_CuaSo_KiemTraTep_NapMotLan_TronVenThiTuDong()
    {
        DatCheDo(Module_CheDoDoiTuong.TEN_CBCS);
        ThemDayDu("Nguyễn Văn A", "111111", "C1-D2-E09");
        ThemDayDu("Trần Văn B", "222222", "C1-D2-E09");
        string tepThieuCot = Path.Combine(_thuMuc, "thieu.xlsx");
        using (var wb = new ClosedXML.Excel.XLWorkbook()) { wb.AddWorksheet("DS").Cell(1, 1).Value = "Họ và tên"; wb.SaveAs(tepThieuCot); }
        string tepThieuNguoi = TaoTep("thieu_nguoi.xlsx", ("111111", "Nguyễn Văn A", "Loại 1"), ("999999", "Người lạ", "Loại 1"));
        string tepDu = TaoTep("du.xlsx", ("111111", "Nguyễn Văn A", "Loại 2"), ("222222", "Trần Văn B", "Loại 3"));
        string tepKhongAi = TaoTep("khong_ai.xlsx", ("888888", "Người lạ", "Loại 1"));
        string tepHocVien = TaoTep("hoc_vien.xlsx", "DSHocVien_PhanMemThiDua2026", ("111111", "Nguyễn Văn A", "Loại 1"));
        ChaySTA(() =>
        {
            var bf = BindingFlags.NonPublic | BindingFlags.Instance;
            var ty = typeof(CuaSoNapKetQuaTuDonVi);
            Label Nhan(CuaSoNapKetQuaTuDonVi f, string ten) => (Label)ty.GetField(ten, bf)!.GetValue(f)!;
            Task NhanTep(CuaSoNapKetQuaTuDonVi f, string tep) => (Task)ty.GetMethod("NhanTepAsync", bf)!.Invoke(f, new object[] { tep })!;
            Task Nap(CuaSoNapKetQuaTuDonVi f) => (Task)ty.GetMethod("NapAsync", bf)!.Invoke(f, null)!;
            Control NutNap(CuaSoNapKetQuaTuDonVi f) => (Control)ty.GetField("_nutNap", bf)!.GetValue(f)!;

            Application.OleRequired();   // kéo thả cần OLE như luồng chính
            Application.ThreadException += (_, e) => _loiGiaoDien ??= e.Exception;   // lỗi trên luồng giao diện => làm bài thử thất bại, không hiện hộp lỗi
            var f = new CuaSoNapKetQuaTuDonVi(null) { StartPosition = FormStartPosition.Manual, Location = new Point(-3000, 0) };
            f.Show();
            // Hộp thông báo từ chối là hộp modal => tự đóng và đếm số lần hiện
            var hopDaHien = new List<string>();
            using var dongHop = new System.Windows.Forms.Timer { Interval = 50 };
            dongHop.Tick += (_, _) =>
            {
                foreach (var h in Application.OpenForms.Cast<Form>().Where(x => x != f && x.Modal).ToList()) { hopDaHien.Add(h.GetType().Name); h.Close(); }
            };
            dongHop.Start();
            // Tệp lỗi (thiếu cột / không ai khớp / tệp Học viên khi đang ở CBCS): từ chối bằng hộp thông báo, bỏ chọn tệp, nút Nạp tắt
            foreach (string tepLoi in new[] { tepThieuCot, tepKhongAi, tepHocVien })
            {
                int truoc = hopDaHien.Count;
                Cho(() => NhanTep(f, tepLoi));
                Assert.Equal(truoc + 1, hopDaHien.Count);
                Assert.Contains("từ chối", Nhan(f, "_hopLe").Text);
                Assert.Equal("", (string)ty.GetField("_tep", bf)!.GetValue(f)!);
                Assert.False(NutNap(f).Enabled);
            }
            Assert.Equal("Cũ", PhanLoaiCua("111111", out _));
            // Còn dòng chưa nạp: nạp phần tìm thấy, giữ cửa sổ + link chi tiết; bấm lại không nạp lần 2
            Cho(() => NhanTep(f, tepThieuNguoi));
            Assert.Contains("nhận diện được 1/2", Nhan(f, "_hopLe").Text);
            Assert.True(NutNap(f).Enabled);
            Cho(() => Nap(f));
            Assert.Contains("Đã nạp 1", Nhan(f, "_ketQua").Text);
            Assert.Contains("chưa nạp 1", Nhan(f, "_ketQua").Text);
            Assert.True(((LinkLabel)ty.GetField("_xemChiTiet", bf)!.GetValue(f)!).Visible);
            Assert.Equal("Loại 1", PhanLoaiCua("111111", out _));
            Assert.False(NutNap(f).Enabled);
            Chay(_c2, "UPDATE DanhSach_CBCS SET PhanLoai=@p0", M("Cũ"));
            Cho(() => Nap(f));                                    // gọi thẳng lần 2 cũng không ghi
            Assert.Equal("Cũ", PhanLoaiCua("111111", out _));
            BomThongDiep(1300);
            Assert.False(f.IsDisposed);                           // còn dòng chưa nạp: không tự đóng
            // Nạp trọn vẹn: hiện "Đã nạp 2 đồng chí" rồi tự đóng sau 1 giây
            Cho(() => NhanTep(f, tepDu));
            Cho(() => Nap(f));
            Assert.Equal("Loại 2", PhanLoaiCua("111111", out _));
            Assert.Equal("Loại 3", PhanLoaiCua("222222", out _));
            BomThongDiep(1600);
            Assert.True(f.IsDisposed);
            Assert.Equal(3, hopDaHien.Count);                     // nạp được thì không hiện hộp thông báo nào
        });
    }

    [Fact]
    public void NapTuDonVi_PhanLoaiChuanHoa_TrongHoacLaThiKhongGhiDe()
    {
        DatCheDo(Module_CheDoDoiTuong.TEN_CBCS);
        ThemDayDu("Nguyễn Văn A", "111111", "C1");
        ThemDayDu("Trần Văn B", "222222", "C1");
        ThemDayDu("Lê Văn C", "333333", "C1");
        ThemDayDu("Phạm Văn D", "444444", "C1");
        var tep = new List<Module_NapKetQuaTuDonVi.DongTep>
        {
            Dong(2, "111111", "C1", "CSTĐ", "Nguyễn Văn A"),       // tên danh hiệu -> Loại 1
            Dong(3, "222222", "C1", " loai  2 ", "Trần Văn B"),   // viết thường, không dấu, thừa khoảng trắng
            Dong(4, "333333", "C1", "", "Lê Văn C"),              // trống: KHÔNG xóa phân loại đang có
            Dong(5, "444444", "C1", "Xuất sắc", "Phạm Văn D"),    // chữ lạ: không ghi
        };
        var kq = Module_NapKetQuaTuDonVi.CapNhatPhanLoai(_c2, tep);
        Assert.Equal(2, kq.SoCapNhat);
        Assert.Equal(2, kq.KhongTimThay.Count);
        Assert.Equal("Loại 1", PhanLoaiCua("111111", out _));
        Assert.Equal("Loại 2", PhanLoaiCua("222222", out _));
        Assert.Equal("Cũ", PhanLoaiCua("333333", out _));
        Assert.Equal("Cũ", PhanLoaiCua("444444", out _));
        Assert.Equal(Module_HeThong.PL_KHONG_PL, Module_NapKetQuaTuDonVi.ChuanPhanLoai("Không xét"));
        Assert.Equal(Module_HeThong.Loai_4, Module_NapKetQuaTuDonVi.ChuanPhanLoai("khtnv"));
    }

    [Fact]
    public void NapTuDonVi_SuaTen_OTrongKhongXoa_DoiDonViThiKhongGhi()
    {
        DatCheDo(Module_CheDoDoiTuong.TEN_CBCS);
        ThemDayDu("Võ Quốc Vương", "027575", "Đại đội 1");
        ThemDayDu("Lê Văn C", "333333", "Đại đội 1");
        var tep = new List<Module_NapKetQuaTuDonVi.DongTep>
        {
            Dong(2, "027575", "Đại đội 1", "Loại 1", "Vỏ  Quốc Vương ", namSinh: ""),   // năm sinh trống: không xóa, không báo
            Dong(3, "333333", "Đại đội 1", "Loại 2", "Lê Văn Cường"),
        };
        var kq = Module_NapKetQuaTuDonVi.CapNhatPhanLoai(_c2, tep);
        Assert.Equal(2, kq.KhacThongTin.Count);
        Assert.All(kq.KhacThongTin, k => Assert.Single(k.Sua));
        Assert.Equal("Vỏ Quốc Vương", kq.KhacThongTin[0].Sua[0].Moi);   // khoảng trắng thừa đã bỏ
        // Trước khi ghi, người thứ hai bị chuyển sang đơn vị khác => không ghi người đó
        using (var cn = Module_KetNoiCSDL.MoKetNoi(_c2, pooling: false))
        using (var cmd = cn.CreateCommand())
        {
            cmd.CommandText = "UPDATE DanhSach_CBCS SET DonVi=@p WHERE ID=@id";
            cmd.Parameters.AddWithValue("@p", M("Đại đội 2"));
            cmd.Parameters.AddWithValue("@id", kq.KhacThongTin[1].Id);
            cmd.ExecuteNonQuery();
        }
        var daGhi = Module_NapKetQuaTuDonVi.GhiThongTin(_c2, kq.KhacThongTin);
        Assert.Equal("027575", Assert.Single(daGhi).SoHieu);
        Assert.Equal("Loại 1", PhanLoaiCua("027575", out string ten));
        Assert.Equal("Vỏ Quốc Vương", ten);
        PhanLoaiCua("333333", out ten);
        Assert.Equal("Lê Văn C", ten);
        using var cn2 = Module_KetNoiCSDL.MoKetNoi(_c2, pooling: false);
        using var c2 = cn2.CreateCommand();
        c2.CommandText = "SELECT NamSinh FROM DanhSach_CBCS WHERE ID=" + kq.KhacThongTin[0].Id;
        Assert.Equal("1990", Module_BaoMatAES.GiaiMa((string)c2.ExecuteScalar()!));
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
