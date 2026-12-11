using Microsoft.Data.Sqlite;
using Xunit;
using S = PhanMemThiDua2026.Module_ChiTieuSoLuong;

namespace PhanMemThiDua2026.Tests
{
    /// <summary>Chỉ tiêu theo số lượng cụ thể (Tân binh / Học viên): đọc/ghi cài đặt + Bảng 2 dùng đúng số đã nhập.</summary>
    public class ChiTieuSoLuongTests
    {
        private static SqliteConnection MoRam()
        {
            var cn = new SqliteConnection("Data Source=:memory:");
            cn.Open();
            return cn;
        }

        [Fact]
        public void ChuaCaiDat_TheoTyLe_CBCSKhongCoLuaChon()
        {
            using var cn = MoRam();
            Assert.False(S.Doc(cn, CheDoDoiTuong.TanBinh).TheoSoLuong);
            Assert.False(S.CoLuaChon(CheDoDoiTuong.CBCS));
            Assert.True(S.CoLuaChon(CheDoDoiTuong.HocVien));
            using var tran = cn.BeginTransaction();
            Assert.Throws<InvalidOperationException>(() => S.Ghi(cn, tran, CheDoDoiTuong.CBCS, new S.CauHinh(true, 1, 1, 1)));
        }

        [Fact]
        public void Ghi_DocLai_TachRiengTanBinhVaHocVien()
        {
            using var cn = MoRam();
            using (var tran = cn.BeginTransaction())
            {
                S.Ghi(cn, tran, CheDoDoiTuong.TanBinh, new S.CauHinh(true, 25, 75, 25));
                tran.Commit();
            }
            Assert.Equal(new S.CauHinh(true, 25, 75, 25), S.Doc(cn, CheDoDoiTuong.TanBinh));
            Assert.Equal(125, S.Doc(cn, CheDoDoiTuong.TanBinh).Tong);
            Assert.False(S.Doc(cn, CheDoDoiTuong.HocVien).TheoSoLuong);   // Học viên không bị ảnh hưởng
            // Đổi về tỷ lệ %: số lượng vẫn giữ để lần sau chọn lại không phải nhập
            using (var tran = cn.BeginTransaction())
            {
                S.Ghi(cn, tran, CheDoDoiTuong.TanBinh, new S.CauHinh(false, 25, 75, 25));
                tran.Commit();
            }
            Assert.Equal(new S.CauHinh(false, 25, 75, 25), S.Doc(cn, CheDoDoiTuong.TanBinh));
        }

        [Fact]
        public void Bang2_TheoSoLuong_DungSoDaNhap_Loai2Rieng()
        {
            // Ví dụ người dùng: Loại 1: 25, Loại 2: 75, Loại 3: 25, tổng 125
            var kq = Module_TyLeBang2.TinhTheoSoLuong(125, 25, 75, 25, 0, 0, 25, 75, 25);
            Assert.True(kq.TheoSoLuong);
            Assert.Equal(125, kq.DuDieuKien);
            Assert.Equal(25, kq.CanDatLoai1);
            Assert.Equal(100, kq.CanDatLoai2Tong);   // quy ước cũ cho mẫu Excel: Loại 2 tổng = Loại 1 + Loại 2
            Assert.Equal(75, kq.CanDatLoai2Rieng);
            Assert.Equal(25, kq.CanDatLoai3);
            Assert.Equal((75, 100), kq.ToTyLe()[3]);

            var dt = Module_TyLeBang2.TaoBangTyLe(kq);
            Assert.Equal(75, dt.Rows[2]["KQ Can dat"]);   // dòng Loại 2 ghi đúng số đã nhập
            Assert.Equal($"25/125 = {20.0:0.00}%", dt.Rows[1]["KQ Gui E29"]);
            Assert.Equal($"75/125 = {60.0:0.00}%", dt.Rows[2]["KQ Gui E29"]);
            Assert.Equal("Đạt chỉ tiêu số lượng", dt.Rows[0]["Ket luan"]);
            Assert.Equal("", dt.Rows[1]["Ket luan"]);
        }

        [Fact]
        public void Bang2_TheoSoLuong_ThieuThua_VaLechQuanSo()
        {
            var kq = Module_TyLeBang2.TinhTheoSoLuong(120, 20, 80, 20, 0, 0, 25, 75, 25);
            var dt = Module_TyLeBang2.TaoBangTyLe(kq);
            Assert.StartsWith("Chưa đạt chỉ tiêu số lượng", (string)dt.Rows[0]["Ket luan"]);
            Assert.Contains("tổng chỉ tiêu 125, quân số xét 120", (string)dt.Rows[0]["Ket luan"]);
            Assert.StartsWith("Đang thiếu 5", (string)dt.Rows[1]["Ket luan"]);
            Assert.StartsWith("Đang thừa 5", (string)dt.Rows[2]["Ket luan"]);
        }

        [Fact]
        public void Bang2_TheoTyLe_KhongDoi()
        {
            // Công thức % giữ nguyên: đủ ĐK 10, 80% => Loại 2 tổng 8, Loại 1 = 50% của 8 = 4, Loại 3 = 2
            var kq = Module_TyLeBang2.Tinh(10, 4, 4, 2, 0, 0, 50, 80);
            Assert.False(kq.TheoSoLuong);
            var dt = Module_TyLeBang2.TaoBangTyLe(kq);
            Assert.Equal(8, dt.Rows[2]["KQ Can dat"]);
            Assert.Equal($"4/8 = {50.0:0.00}%", dt.Rows[1]["KQ Gui E29"]);
            Assert.Equal($"8/10 = {80.0:0.00}%", dt.Rows[2]["KQ Gui E29"]);
            Assert.Equal("Đạt tỷ lệ quy định", dt.Rows[0]["Ket luan"]);
        }
    }
}
