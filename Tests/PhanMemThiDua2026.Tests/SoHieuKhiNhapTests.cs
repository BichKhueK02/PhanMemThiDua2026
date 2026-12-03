using PhanMemThiDua2026;
using Xunit;
using S = PhanMemThiDua2026.Module_SoHieuKhiNhap;
using N = PhanMemThiDua2026.CachNapExcel;

namespace PhanMemThiDua2026.Tests
{
    /// <summary>Luật nhập Excel ở Form_201_PhanLoai_DanhSach (QuyTatSoHieu.txt).</summary>
    public class SoHieuKhiNhapTests
    {
        private const CheDoDoiTuong TB = CheDoDoiTuong.TanBinh, HV = CheDoDoiTuong.HocVien, CB = CheDoDoiTuong.CBCS;
        private static S.DongNhap D(int dong, string ten, string so, string ns = "2006", string qq = "An Giang", string dv = "C1") =>
            new(dong, ten, so, ns, qq, dv);
        private static S.NguoiCu C(string ten, string so, string ns = "2006", string qq = "An Giang", string dv = "C1") =>
            new(ten, so, ns, qq, dv);
        private static S.KetQua Chay(CheDoDoiTuong c, N cach, S.DongNhap[] dong, S.NguoiCu[]? cu = null,
            params (string, string)[] lichSu) => S.PhanTich(c, dong, cu ?? Array.Empty<S.NguoiCu>(), lichSu, cach);

        [Theory]
        [InlineData("'092912", "092912")]
        [InlineData(" '725792 ", "725792")]
        [InlineData("725792'", "725792'")]     // chỉ bỏ dấu nháy ở đầu
        [InlineData("H40-769", "H40-769")]     // không sửa nội dung
        [InlineData("h40769", "h40769")]       // không viết hoa
        [InlineData("(Bỏ trống)", "")]
        public void LamSachSoHieu(string vao, string ra) => Assert.Equal(ra, S.LamSachSoHieu(vao));

        [Theory]
        [InlineData(CB, "'725792", true)]
        [InlineData(CB, "093122", true)]
        [InlineData(CB, "H40769", true)]
        [InlineData(TB, "040769", true)]
        [InlineData(HV, "H40769", true)]
        [InlineData(TB, "TB0922", true)]
        [InlineData(HV, "HV0929", true)]
        [InlineData(TB, "TB00001", true)]
        [InlineData(HV, "HV00001", true)]
        [InlineData(HV, "TB00001", false)]
        [InlineData(TB, "HV00001", false)]
        [InlineData(CB, "TB00001", false)]
        [InlineData(TB, "ID00007", false)]
        [InlineData(TB, "TB12345X", false)]
        [InlineData(CB, "92912", false)]
        [InlineData(CB, "7257920", false)]
        [InlineData(CB, "H40-769", false)]
        [InlineData(CB, "H40-69", false)]
        [InlineData(CB, "'H90-769", false)]
        [InlineData(CB, "725 79", false)]
        [InlineData(CB, "72579'", false)]
        [InlineData(CB, "Đ40769", false)]
        public void SoHieuHopLe(CheDoDoiTuong c, string vao, bool dung) =>
            Assert.Equal(dung, S.HopLe(c, S.LamSachSoHieu(vao)));

        [Theory]
        [InlineData(N.NapThem)]
        [InlineData(N.XoaHetRoiNap)]
        public void SaiHoacTrung_TuChoiDungDong_KhongChonDongDau(N cach)
        {
            var dong = new[] { D(2, "A", "111111"), D(3, "B", "222222"), D(4, "C", "111111"), D(5, "D", "123"), D(6, "E", "") };
            var kq = Chay(CB, cach, dong);
            Assert.Equal(new[] { true, false, true, true, true }, kq.BoQua);
            Assert.Equal(4, kq.DongLoi.Count);
            Assert.Equal("222222", kq.SoHieu[1]);
        }

        [Theory]
        [InlineData(TB, N.NapThem)]
        [InlineData(HV, N.NapThem)]
        [InlineData(TB, N.XoaHetRoiNap)]
        [InlineData(HV, N.XoaHetRoiNap)]
        public void NhomTuan_BoTrong_CapMaChuaTungDung(CheDoDoiTuong c, N cach)
        {
            string M(int i) => Module_CheDoDoiTuong.TaoMaTam(c, i);
            var cu = new[] { C("Cu", M(1)) };
            var kq = Chay(c, cach, new[] { D(2, "A", M(2)), D(3, "B", "") }, cu, (M(3), "Da xoa"));
            Assert.Equal(new[] { M(2), M(4) }, kq.SoHieu);
            Assert.Single(kq.DongCapMoi);
        }

        // ---------- NẠP THÊM ----------
        [Fact]
        public void NapThem_TuChoiNguoiDaCo_VaSoCuaNguoiKhac()
        {
            var cu = new[] { C("A", "111111") };
            var kq = Chay(TB, N.NapThem, new[]
            {
                D(2, "B", "111111"),                 // số đã có
                D(3, "C", "333333"),                 // số còn dữ liệu của người khác
                D(4, "A", ""),                       // người đã có, bỏ trống
                D(5, "A", "555555"),                 // người đã có, ghi số khác
                D(6, "A", "666666", dv: "C9"),       // trùng tên nhưng khác đơn vị: người khác
                D(7, "D", "777777"),                 // số cũ của chính người này (quay lại)
            }, cu, ("333333", "Nguoi Cu"), ("777777", "D"));
            Assert.Equal(new[] { true, true, true, true, false, false }, kq.BoQua);
            Assert.Empty(kq.CanhBao);
        }

        // ---------- CHỈ CẬP NHẬT ----------
        [Fact]
        public void CapNhat_KhongThemNguoi_KhongGhiSoHieu()
        {
            var cu = new[] { C("A", "111111"), C("B", "222222") };
            var kq = Chay(CB, N.ChiCapNhat, new[] { D(2, "A", "111111"), D(3, "Moi", "999999"), D(4, "B", "888888"), D(5, "B", "") }, cu);
            Assert.Equal(new[] { false, true, true, true }, kq.BoQua);
            Assert.Same(cu[0], kq.CapNhatCho[0]);
            Assert.Equal("", kq.SoHieu[0]);
        }

        [Fact]
        public void CapNhat_SaiHoacTrung_TuChoi()
        {
            var cu = new[] { C("A", "111111"), C("B", "222222") };
            var kq = Chay(CB, N.ChiCapNhat, new[] { D(2, "A", "111111"), D(3, "B", "111111"), D(4, "B", "22-222") }, cu);
            Assert.Equal(0, kq.SoDongNap);
        }

        [Fact]
        public void CapNhat_SoTrungKhacTen()
        {
            var cu = new[] { C("Nguyễn Văn A", "111111") };
            var suaTen = Chay(CB, N.ChiCapNhat, new[] { D(2, "Nguyễn Văn Á", "111111") }, cu);
            Assert.False(suaTen.BoQua[0]);
            Assert.Single(suaTen.CanhBao);
            Assert.True(Chay(CB, N.ChiCapNhat, new[] { D(2, "Trần B", "111111", ns: "1990") }, cu).BoQua[0]);
        }

        [Fact]
        public void CapNhat_NhomTuanBoTrong_GiuSoCu_ChuaCoMoiCap()
        {
            var cu = new[] { C("A", "TB00001"), C("B", "") };
            var kq = Chay(TB, N.ChiCapNhat, new[] { D(2, "A", ""), D(3, "B", ""), D(4, "Moi", "") }, cu);
            Assert.Equal(new[] { false, false, true }, kq.BoQua);
            Assert.Equal(new[] { "", "TB00002", "" }, kq.SoHieu);
            Assert.Single(kq.DongCapMoi);
        }

        [Fact]
        public void CapNhat_NhieuDongMotNguoi_TuChoiHet()
        {
            var kq = Chay(TB, N.ChiCapNhat, new[] { D(2, "A", "111111"), D(3, "A", "") }, new[] { C("A", "111111") });
            Assert.Equal(new[] { true, true }, kq.BoQua);
        }

        // ---------- XÓA HẾT RỒI NẠP ----------
        [Fact]
        public void XoaHet_BoTrong_LayLaiSoCu_KhongPhuThuocThuTu()
        {
            var cu = new[] { C("A", "TB00001"), C("B", "H40769") };
            var kq = Chay(TB, N.XoaHetRoiNap, new[] { D(2, "B", ""), D(3, "A", "(Bỏ trống)") }, cu);
            Assert.Equal(new[] { "H40769", "TB00001" }, kq.SoHieu);
            Assert.Equal(2, kq.LayLaiSoCu);
            Assert.Empty(kq.DongCapMoi);
        }

        [Fact]
        public void XoaHet_Cbcs_BoTrongBiTuChoi() =>
            Assert.Equal(0, Chay(CB, N.XoaHetRoiNap, new[] { D(2, "A", "") }, new[] { C("A", "111111") }).SoDongNap);

        [Fact]
        public void XoaHet_SoDoiChu_PhaiCanhBao()
        {
            var cu = new[] { C("Nguyễn A", "111111") };
            Assert.Single(Chay(TB, N.XoaHetRoiNap, new[] { D(2, "Trần B", "111111", ns: "1990") }, cu).CanhBao);
            Assert.Single(Chay(TB, N.XoaHetRoiNap, new[] { D(2, "Trần B", "777777") }, null, ("777777", "Nguyễn A")).CanhBao);
            Assert.Single(Chay(TB, N.XoaHetRoiNap, new[] { D(2, "Nguyễn A", "999999") }, cu).CanhBao);
            Assert.Empty(Chay(TB, N.XoaHetRoiNap, new[] { D(2, "nguyễn  a", "111111") }, cu).CanhBao);
        }

        [Fact]
        public void XoaHet_KhongXacDinhDuoc_CapMoiVaCanhBao()
        {
            var cu = new[] { C("A", "TB00001"), C("A", "TB00002") };
            var kq = Chay(TB, N.XoaHetRoiNap, new[] { D(2, "A", "") }, cu);
            Assert.Equal("TB00003", kq.SoHieu[0]);
            Assert.Single(kq.CanhBao);
            cu = new[] { C("A", "TB00001", dv: "C1"), C("A", "TB00002", dv: "C2") };
            Assert.Equal("TB00002", Chay(TB, N.XoaHetRoiNap, new[] { D(2, "A", "", dv: "C2") }, cu).SoHieu[0]);
        }
    }
}
