using Microsoft.Data.Sqlite;
using Xunit;
using T = PhanMemThiDua2026.Module_TraCuuGanDay;

namespace PhanMemThiDua2026.Tests
{
    public sealed class TraCuuGanDayTests : IDisposable
    {
        private readonly string _thuMuc = Path.Combine(Path.GetTempPath(), "pmtd_tracuu_" + Guid.NewGuid().ToString("N"));

        public TraCuuGanDayTests() => Directory.CreateDirectory(_thuMuc);

        public void Dispose()
        {
            try { Directory.Delete(_thuMuc, true); } catch (IOException) { }
        }

        private static string M(string s) => Module_BaoMatAES.MaHoa(s);

        private void Chay(string tenTep, string sql)
        {
            using var cn = new SqliteConnection($"Data Source={Path.Combine(_thuMuc, tenTep)};Pooling=False");
            cn.Open();
            using var cmd = cn.CreateCommand();
            cmd.CommandText = sql;
            cmd.ExecuteNonQuery();
        }

        private void TaoThiDua(int namTep, string soHieu, string thiDua, string canBo = "", string dangVien = "") =>
            Chay($"ThiDua_CBCS_Nam{namTep}.db",
                "CREATE TABLE IF NOT EXISTS ThiDuaThang_CBCS (ID INTEGER PRIMARY KEY, SoHieu TEXT, KQ_ThiDua_Nam_Cu TEXT, " +
                "KQ_XepLoaiCB_Nam_Cu TEXT, KQ_XepLoaiDangVien_Nam_Cu TEXT);" +
                $"INSERT INTO ThiDuaThang_CBCS (SoHieu, KQ_ThiDua_Nam_Cu, KQ_XepLoaiCB_Nam_Cu, KQ_XepLoaiDangVien_Nam_Cu) " +
                $"VALUES ('{M(soHieu)}', '{thiDua}', '{canBo}', '{dangVien}');");

        private void TaoKhen(int namTep, string soHieu, params string[] veViec)
        {
            string sql = "CREATE TABLE IF NOT EXISTS ThongKe_GiayKhen_CBCS (ID INTEGER PRIMARY KEY, SoHieu TEXT, DonVi TEXT, " +
                         "HinhThuc_Khen TEXT, QuyetDinh_Khen TEXT, NgayCapQD_Khen TEXT, VeViec_Khen TEXT, TienThuong TEXT, " +
                         "NgayCapPhat TEXT, CanBoCapPhat TEXT, GhiChu_Khen TEXT);";
            foreach (string v in veViec)
                sql += "INSERT INTO ThongKe_GiayKhen_CBCS (SoHieu, DonVi, HinhThuc_Khen, VeViec_Khen, TienThuong) " +
                       $"VALUES ('{M(soHieu)}', '{M("C1")}', '{M("Giấy khen")}', '{M(v)}', '{M("500.000")}');";
            Chay($"KhenThuong_CBCS_Nam{namTep}.db", sql);
        }

        [Fact]
        public async Task ThiDua_TepNamN_LaKetQuaNamNTru1_VaThieuTepThiKhongTimThay()
        {
            TaoThiDua(2025, "123-456", "CSTĐ", "HTXSNV", "HTTNV");
            TaoThiDua(2025, "999-999", "HTNV");

            var kq = await T.TraCuuAsync(_thuMuc, " 123-456 ");
            var nam = T.ChonNamThiDua(kq, namHeThong: 2026, soNam: 3);
            var bang = T.BangTheoNam(kq, nam, "Thi đua", d => d.ThiDua);

            Assert.Equal(new[] { 2023, 2024, 2025 }, nam);
            Assert.Equal(new[] { "Kết quả", "Năm 2023", "Năm 2024", "Năm 2025" }, bang.Cot);
            Assert.Equal(new[] { "Thi đua", T.KHONG_TIM_THAY, "CSTĐ", T.KHONG_TIM_THAY }, bang.Dong[0]);
            Assert.Contains("ThiDua_CBCS_Nam2024.db", bang.LyDo[0][1]);
            Assert.Null(bang.LyDo[0][2]);
            Assert.Equal("HTXSNV", T.BangTheoNam(kq, nam, "x", d => d.XepLoaiCanBo).Dong[0][2]);
            Assert.Equal("HTTNV", T.BangTheoNam(kq, nam, "x", d => d.XepLoaiDangVien).Dong[0][2]);
        }

        [Fact]
        public async Task KhenThuong_NhieuGiayKhenMotNam_MoiGiayMotDong_NamKhongCoThiKhongTimThay()
        {
            TaoKhen(2025, "123-456", "Thành tích A", "Thành tích B");
            TaoKhen(2025, "999-999", "Của người khác");
            TaoKhen(2026, "999-999", "Của người khác");

            var kq = await T.TraCuuAsync(_thuMuc, "123-456");
            var nam = T.ChonNamKhenThuong(kq, namHeThong: 2026, soNam: 3);
            var bang = T.BangKhenThuong(kq, nam);

            Assert.Equal(new[] { "Năm 2024", "Năm 2025", "Năm 2025", "Năm 2026" }, bang.Dong.Select(d => d[0]));
            Assert.All(bang.Dong[0].Skip(1), o => Assert.Equal(T.KHONG_TIM_THAY, o));
            Assert.Equal(new[] { "Năm 2025", "C1", "Giấy khen", "", "", "Thành tích A", "500.000", "", "", "" }, bang.Dong[1]);
            Assert.Equal("Thành tích B", bang.Dong[2][5]);
            Assert.Equal(T.KHONG_TIM_THAY, bang.Dong[3][1]);
        }

        [Fact]
        public async Task TepDoi_ThiChiMucDuocLapLai_TepHongKhongLamHongCaLuot()
        {
            TaoThiDua(2025, "111", "CSTT");
            File.WriteAllText(Path.Combine(_thuMuc, "ThiDua_CBCS_Nam2024.db"), "không phải sqlite, đủ dài để SQLite đọc header và báo lỗi");

            var lan1 = await T.TraCuuAsync(_thuMuc, "222");
            Assert.Equal(T.TrangThaiTep.KhongCoSoHieu, lan1.ThiDua[2025].TrangThai);
            Assert.Equal(T.TrangThaiTep.LoiDoc, lan1.ThiDua[2024].TrangThai);

            TaoThiDua(2025, "222", "CSTĐ");
            File.SetLastWriteTimeUtc(Path.Combine(_thuMuc, "ThiDua_CBCS_Nam2025.db"), DateTime.UtcNow.AddSeconds(5));
            var lan2 = await T.TraCuuAsync(_thuMuc, "222");
            Assert.Equal("CSTĐ", Assert.Single(lan2.ThiDua[2025].Dong).ThiDua);
        }

        [Fact]
        public async Task TraCuuXong_KhongGiuTep()
        {
            TaoThiDua(2025, "111", "CSTT");
            await T.TraCuuAsync(_thuMuc, "111");
            File.Delete(Path.Combine(_thuMuc, "ThiDua_CBCS_Nam2025.db"));   // còn giữ tệp thì ném IOException
        }

        [Fact]
        public async Task SoHieu_KhongPhanBietHoaThuong_LayDuMoiDongGiuaNhieuNguoi()
        {
            TaoKhen(2025, "ab-2", "của người đứng trước");
            TaoKhen(2025, "ab-10", "của người đứng sau");
            TaoKhen(2025, "AB-5", "A", "B");
            TaoKhen(2025, "ab-5", "C");

            var kq = await T.TraCuuAsync(_thuMuc, "Ab-5");

            Assert.Equal(new[] { "A", "B", "C" }, kq.KhenThuong[2025].Dong.Select(d => d.VeViec));
        }

        [Theory]
        [InlineData(0, new[] { 2021, 2022, 2023, 2024 })]   // tất cả = đúng khoảng năm có tệp
        [InlineData(3, new[] { 2023, 2024, 2025 })]
        public void ChonNam_TheoSoNam(int soNam, int[] mongDoi) =>
            Assert.Equal(mongDoi, T.ChonNam(new[] { 2021, 2024 }, 2025, soNam));

        [Fact]
        public void ChonNam_KhongCoTep_ChiNamHeThong() => Assert.Equal(new[] { 2025 }, T.ChonNam(Array.Empty<int>(), 2025, 0));

        [Fact]
        public async Task XuatExcel_GhiDungCacPhan()
        {
            TaoThiDua(2025, "111", "CSTT");
            TaoKhen(2025, "111", "=1+1");
            var kq = await T.TraCuuAsync(_thuMuc, "111");
            string tep = Path.Combine(_thuMuc, "xuat.xlsx");

            T.XuatExcel(tep, new[] { "Số hiệu: 111" }, new[]
            {
                ("Thi đua", T.BangTheoNam(kq, new[] { 2024 }, "Thi đua", d => d.ThiDua)),
                ("Khen thưởng", T.BangKhenThuong(kq, new[] { 2025 }))
            });

            using var wb = new ClosedXML.Excel.XLWorkbook(tep);
            var ws = wb.Worksheet("ThongTinGanDay");
            var cacO = ws.CellsUsed().ToList();
            Assert.Contains(cacO, o => o.GetString() == "CSTT");
            Assert.Contains(cacO, o => o.GetString() == "I. Thi đua");
            Assert.Contains(cacO, o => o.GetString() == "II. Khen thưởng");
            var veViec = Assert.Single(cacO, o => o.GetString() == "=1+1");
            Assert.False(veViec.HasFormula);
        }
    }
}
