using Microsoft.Data.Sqlite;
using PhanMemThiDua2026;
using Xunit;

namespace PhanMemThiDua2026.Tests
{
    /// <summary>Mã hóa "v6|" riêng cho csdl1: khứ hồi, đọc định dạng cũ, gắn với cột, nâng cấp CSDL cũ an toàn.</summary>
    public sealed class MaHoaCSDL1Tests : IDisposable
    {
        private readonly string _thuMuc = Directory.CreateTempSubdirectory("pmtd_csdl1_").FullName;
        private string Db => Path.Combine(_thuMuc, "csdl1.db");
        public void Dispose() { try { Directory.Delete(_thuMuc, true); } catch { } }

        private void Chay(string sql, params string[] thamSo)
        {
            using var cn = Module_KetNoiCSDL.MoKetNoi(Db, pooling: false);
            using var cmd = cn.CreateCommand();
            cmd.CommandText = sql;
            for (int i = 0; i < thamSo.Length; i++) cmd.Parameters.AddWithValue("@p" + i, thamSo[i]);
            cmd.ExecuteNonQuery();
        }
        private string Doc(string sql)
        {
            using var cn = Module_KetNoiCSDL.MoKetNoi(Db, chiDoc: true, pooling: false);
            using var cmd = cn.CreateCommand();
            cmd.CommandText = sql;
            return Convert.ToString(cmd.ExecuteScalar()) ?? "";
        }

        [Fact]
        public void KhuHoi_MoiCot_MoiDoDai()
        {
            foreach (OCSDL1 o in Enum.GetValues<OCSDL1>())
                foreach (string goc in new[] { "a", "Mật khẩu@2026 🔒", new string('x', 31), new string('x', 32), new string('x', 33), new string('đ', 3000) })
                {
                    string m = Module_BaoMatAES.MaHoa_CSDL1(goc, o);
                    Assert.StartsWith("v6|", m);
                    Assert.True(Module_BaoMatAES.LaChuoiMa(m));
                    Assert.Equal(goc, Module_BaoMatAES.GiaiMa_CSDL1(m, o));
                }
            Assert.Equal("", Module_BaoMatAES.MaHoa_CSDL1("", OCSDL1.Token));
            Assert.Equal("", Module_BaoMatAES.GiaiMa_CSDL1(null, OCSDL1.Token));
        }

        [Fact]
        public void DocDuocDinhDangCu()
        {
            Assert.Equal("Tài khoản", Module_BaoMatAES.GiaiMa_CSDL1(Module_BaoMatAES.MaHoaV2("Tài khoản"), OCSDL1.TenTaiKhoan));
            Assert.Equal("Tài khoản", Module_BaoMatAES.GiaiMa_CSDL1(Module_BaoMatAES.MaHoa("Tài khoản"), OCSDL1.TenTaiKhoan));
        }

        [Fact]
        public void ChepSangCotKhac_BiSua_BiCat_DeuTraRong()
        {
            string m = Module_BaoMatAES.MaHoa_CSDL1("admin", OCSDL1.TenTaiKhoan);
            Assert.Equal("", Module_BaoMatAES.GiaiMa_CSDL1(m, OCSDL1.MatKhau));
            Assert.Equal("", Module_BaoMatAES.GiaiMa(m));
            char[] c = m.ToCharArray();
            c[20] = c[20] == 'A' ? 'B' : 'A';
            Assert.Equal("", Module_BaoMatAES.GiaiMa_CSDL1(new string(c), OCSDL1.TenTaiKhoan));
            Assert.Equal("", Module_BaoMatAES.GiaiMa_CSDL1(m.Substring(0, m.Length / 2), OCSDL1.TenTaiKhoan));
            Assert.Equal("", Module_BaoMatAES.GiaiMa_CSDL1("v6|", OCSDL1.TenTaiKhoan));
            Assert.Equal("", Module_BaoMatAES.GiaiMa_CSDL1("v6|!!!", OCSDL1.TenTaiKhoan));
        }

        [Fact]
        public void DoDaiBanMa_KhongLoDoDaiMatKhau()
            => Assert.Equal(Module_BaoMatAES.MaHoa_CSDL1("123456", OCSDL1.MatKhau).Length,
                            Module_BaoMatAES.MaHoa_CSDL1("mat-khau-dai-hon-nhieu-2026", OCSDL1.MatKhau).Length);

        [Fact]
        public void NangCap_CSDLCu_GiuNguyenNoiDung_VaChuKyHeThong()
        {
            string key1 = Module_BaoMatAES.MaHoaV2("khoa-1"), bcrypt = "$2a$10$abcdefghijklmnopqrstuv";
            // Cố ý KHÔNG có Check_KhoiDong: CSDL rất cũ chưa có bảng này
            Chay(@"CREATE TABLE Admin (ID INTEGER PRIMARY KEY, TenTaiKhoan TEXT, MatKhau TEXT, Token TEXT);
                   CREATE TABLE CauHoiBaoMat (ID INTEGER PRIMARY KEY, CauHoi TEXT, CauTraLoi TEXT);
                   CREATE TABLE Key_KhoiDong (ID INTEGER PRIMARY KEY, Key_1 TEXT);
                   INSERT INTO Admin VALUES (1, @p0, @p1, NULL), (2, 'van-ban-thuong', @p2, 'v5|hong');
                   INSERT INTO CauHoiBaoMat VALUES (1, @p3, @p4);
                   INSERT INTO Key_KhoiDong VALUES (1, @p5);",
                Module_BaoMatAES.MaHoaV2("admin"), Module_BaoMatAES.MaHoa("MậtKhẩu@1"), bcrypt,
                Module_BaoMatAES.MaHoa("Câu hỏi?"), Module_BaoMatAES.MaHoa("Trả lời"), key1);

            Assert.Equal(4, Module_BaoMatAES.NangCapCSDL1(Db));
            Assert.StartsWith("v6|", Doc("SELECT MatKhau FROM Admin WHERE ID=1"));
            Assert.Equal("admin", Module_BaoMatAES.GiaiMa_CSDL1(Doc("SELECT TenTaiKhoan FROM Admin WHERE ID=1"), OCSDL1.TenTaiKhoan));
            Assert.Equal("MậtKhẩu@1", Module_BaoMatAES.GiaiMa_CSDL1(Doc("SELECT MatKhau FROM Admin WHERE ID=1"), OCSDL1.MatKhau));
            Assert.Equal("Trả lời", Module_BaoMatAES.GiaiMa_CSDL1(Doc("SELECT CauTraLoi FROM CauHoiBaoMat"), OCSDL1.CauTraLoi));
            // Ô không chắc chắn và chữ ký hệ thống: nguyên văn
            Assert.Equal("van-ban-thuong", Doc("SELECT TenTaiKhoan FROM Admin WHERE ID=2"));
            Assert.Equal(bcrypt, Doc("SELECT MatKhau FROM Admin WHERE ID=2"));
            Assert.Equal("v5|hong", Doc("SELECT Token FROM Admin WHERE ID=2"));
            Assert.Equal(key1, Doc("SELECT Key_1 FROM Key_KhoiDong"));
            // Chạy lại: không ghi gì thêm
            byte[] truoc = File.ReadAllBytes(Db);
            Assert.Equal(0, Module_BaoMatAES.NangCapCSDL1(Db));
            Assert.Equal(truoc, File.ReadAllBytes(Db));
        }

        [Fact]
        public void NangCap_LoiGiuaChung_DuLieuCuConNguyen()
        {
            string ten = Module_BaoMatAES.MaHoa("admin"), mk = Module_BaoMatAES.MaHoa("mk");
            Chay(@"CREATE TABLE Admin (ID INTEGER PRIMARY KEY, TenTaiKhoan TEXT, MatKhau TEXT, Token TEXT);
                   INSERT INTO Admin VALUES (1, @p0, @p1, NULL);
                   CREATE TRIGGER chan BEFORE UPDATE OF MatKhau ON Admin BEGIN SELECT RAISE(ABORT, 'loi gia'); END;", ten, mk);
            Assert.Throws<SqliteException>(() => Module_BaoMatAES.NangCapCSDL1(Db));
            Assert.Equal(ten, Doc("SELECT TenTaiKhoan FROM Admin"));
            Assert.Equal(mk, Doc("SELECT MatKhau FROM Admin"));
        }

        [Fact]
        public void NangCap_ThieuTep_KhongTaoTepMoi()
        {
            Assert.Equal(0, Module_BaoMatAES.NangCapCSDL1(Db));
            Assert.False(File.Exists(Db));
        }

        /// <summary>Ô tài khoản hỏng giải mã ra "": để trống cả 2 ô nhập KHÔNG được coi là khớp.</summary>
        [Theory]
        [InlineData("v5|hong", "v5|hong", "", "", false)]
        [InlineData("v6|hong", "v6|hong", "", "", false)]
        [InlineData(null, null, "admin", "MatKhau@1", true)]
        [InlineData(null, null, "admin", "", false)]
        public void XacMinhAdmin_OHong_KhongLotKhiDeTrong(string? ten, string? mk, string tenNhap, string mkNhap, bool mongDoi)
        {
            Chay("CREATE TABLE Admin (ID INTEGER PRIMARY KEY, TenTaiKhoan TEXT, MatKhau TEXT); INSERT INTO Admin VALUES (1, @p0, @p1);",
                ten ?? Module_BaoMatAES.MaHoa_CSDL1("admin", OCSDL1.TenTaiKhoan), mk ?? Module_BaoMatAES.MaHoa_CSDL1("MatKhau@1", OCSDL1.MatKhau));
            const System.Reflection.BindingFlags co = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
            Type t = typeof(Form1_4_HeThong_XacMinhAdmin);
            object f = System.Runtime.CompilerServices.RuntimeHelpers.GetUninitializedObject(t);   // không dựng giao diện
            GC.SuppressFinalize(f);
            t.GetField("_csdl1Path", co)!.SetValue(f, Db);
            var kq = ((bool, string))t.GetMethod("KiemTraAdmin", co)!.Invoke(f, new object[] { tenNhap, mkNhap })!;
            SqliteConnection.ClearAllPools();
            Assert.Equal(mongDoi, kq.Item1);
        }
    }

    [CollectionDefinition("DoBoNho", DisableParallelization = true)]
    public sealed class NhomDoBoNho { }

    /// <summary>Đo RAM cả tiến trình nên phải chạy tách khỏi các bài kiểm thử song song.</summary>
    [Collection("DoBoNho")]
    public sealed class MaHoaBoNhoTests
    {
        /// <summary>Luồng đã chết phải nhả động cơ AES của nó (trước đây mỗi luồng để lại ~19 KB tới hết phiên).</summary>
        [Fact]
        public void LuongDaChet_KhongGiuDongCoAes()
        {
            static void ChayLuong(int so)
            {
                for (int i = 0; i < so; i++)
                {
                    var t = new Thread(() =>
                    {
                        Module_BaoMatAES.GiaiMaKhongLuuDem(Module_BaoMatAES.MaHoa("x"));
                        Module_BaoMatAES.GiaiMaKhongLuuDem(Module_BaoMatAES.MaHoaV2("x"));
                    });
                    t.Start();
                    t.Join();
                }
            }
            static long Ram()
            {
                for (int i = 0; i < 3; i++) { GC.Collect(); GC.WaitForPendingFinalizers(); }
                return GC.GetTotalMemory(true);
            }
            ChayLuong(50);
            long truoc = Ram();
            ChayLuong(2000);
            long tang = Ram() - truoc;
            Assert.True(tang < 5_000_000, $"Tăng {tang / 1024} KB sau 2.000 luồng");
        }
    }
}
