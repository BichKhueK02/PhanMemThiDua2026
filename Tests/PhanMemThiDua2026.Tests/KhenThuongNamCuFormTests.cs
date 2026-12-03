using System.Reflection;
using Microsoft.Data.Sqlite;
using PhanMemThiDua2026;
using Xunit;

namespace PhanMemThiDua2026.Tests
{
    /// <summary>
    /// Form4_03_KhenThuong_CaNhanNamCu (bản sao Form4_01_KhenThuong_CaNhan) + Form4_05_KhenThuong_ChiTiet ở chế độ tệp năm cũ: nạp được danh sách người + giấy khen từ tệp năm cũ,
    /// 1 người nhiều giấy khen hiện đủ, người chỉ có giấy khen (bảng người thiếu dòng) vẫn hiện.
    /// Dựng form thật trên luồng STA riêng, khóa giả của bộ kiểm thử.
    /// </summary>
    public sealed class KhenThuongNamCuFormTests : IDisposable
    {
        private readonly string _tep = Path.Combine(Path.GetTempPath(), $"pmtd_f64_{Guid.NewGuid():N}.db");
        private static string M(string s) => Module_BaoMatAES.MaHoa(s);

        public KhenThuongNamCuFormTests()
        {
            using var cn = new SqliteConnection($"Data Source={_tep};Pooling=False");
            cn.Open();
            Module_BangKhenThuong.DamBao(cn);
            void Chay(string sql, params string[] gt)
            {
                using var cmd = cn.CreateCommand();
                cmd.CommandText = sql;
                for (int i = 0; i < gt.Length; i++) cmd.Parameters.AddWithValue($"@p{i}", gt[i]);
                cmd.ExecuteNonQuery();
            }
            string nguoi = Module_CheDoDoiTuong.BangKhenThuongNguoi, gk = Module_CheDoDoiTuong.BangGiayKhen;
            Chay($"INSERT INTO {nguoi} (HoVaTen, SoHieu, DonVi, TinhTrang, SoLuong_Khen) VALUES (@p0,@p1,@p2,'Đang công tác','2')", M("Nguyễn Văn A"), M("100001"), M("Đội 1"));
            Chay($"INSERT INTO {nguoi} (HoVaTen, SoHieu, DonVi, TinhTrang, SoLuong_Khen) VALUES (@p0,@p1,@p2,'Đang công tác','0')", M("Trần Văn B"), M("100002"), M("Đội 2"));
            foreach (var (sh, ten, ht) in new[] { ("100001", "Nguyễn Văn A", "Giấy khen"), ("100001", "Nguyễn Văn A", "Bằng khen"), ("100003", "Lê Văn C", "Giấy khen") })
                Chay($@"INSERT INTO {gk} (HoVaTen, SoHieu, DonVi, TinhTrang, HinhThuc_Khen, QuyetDinh_Khen, NgayCapQD_Khen, DonVi_Khen, VeViec_Khen, TienThuong, NgayCapPhat, CanBoCapPhat, GhiChu_Khen)
                       VALUES (@p0,@p1,@p2,'Chuyển công tác',@p3,@p4,@p5,@p6,@p7,@p8,@p9,@p10,@p11)",
                    M(ten), M(sh), M("Đội 1"), M(ht), M("01/QĐ"), M("01/01/2025"), M("Tiểu đoàn"), M("Về việc X"), M("500000"), M(""), M(""), M(""));
        }
        public void Dispose()
        {
            SqliteConnection.ClearAllPools();
            try { File.Delete(_tep); } catch { }
        }

        /// <summary>Chạy trên luồng STA riêng (WinForms) và trả lỗi về luồng test.</summary>
        private static T ChaySta<T>(Func<T> viec)
        {
            T? kq = default; Exception? loi = null;
            var t = new Thread(() => { try { kq = viec(); } catch (Exception ex) { loi = ex; } });
            t.SetApartmentState(ApartmentState.STA);
            t.Start();
            Assert.True(t.Join(TimeSpan.FromSeconds(60)), "form treo");
            if (loi != null) throw new Exception("Lỗi trong luồng STA: " + loi, loi);
            return kq!;
        }
        /// <summary>Chờ tác vụ mà vẫn bơm thông điệp (await trong form trả về luồng giao diện: chặn cứng sẽ treo).</summary>
        private static void Cho(Task t)
        {
            var dong = DateTime.UtcNow.AddSeconds(40);
            while (!t.IsCompleted && DateTime.UtcNow < dong) { System.Windows.Forms.Application.DoEvents(); Thread.Sleep(5); }
            t.GetAwaiter().GetResult();
        }
        /// <summary>Form4_03_KhenThuong_CaNhanNamCu tự chọn tệp từ combo năm cũ; bài test trỏ thẳng vào tệp tạm.</summary>
        private Form4_03_KhenThuong_CaNhanNamCu TaoKhenThuongCaNhanNamCu()
        {
            var f = new Form4_03_KhenThuong_CaNhanNamCu();
            var bf = BindingFlags.Instance | BindingFlags.NonPublic;
            typeof(Form4_03_KhenThuong_CaNhanNamCu).GetField("_duongDanNamCu", bf)!.SetValue(f, _tep);
            typeof(Form4_03_KhenThuong_CaNhanNamCu).GetField("_tenNam", bf)!.SetValue(f, "2025");
            typeof(Form4_03_KhenThuong_CaNhanNamCu).GetMethod("CapNhatChiBaoKetNoi", bf)!.Invoke(f, null);   // có tệp -> lưới hiện
            return f;
        }
        private static object? Lay(object o, string ten) =>
            o.GetType().GetField(ten, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public)?.GetValue(o);

        [Fact]
        public void Form4_03_KhenThuong_CaNhanNamCu_NapNguoiTuTepNamCu_DuMotNguoiNhieuGiayKhen()
        {
            var ds = ChaySta(() =>
            {
                using var f = TaoKhenThuongCaNhanNamCu();
                var nap = f.NapTruocDuLieuAsync();
                Cho(nap);
                var goc = (List<Form4_03_KhenThuong_CaNhanNamCu.ThongTinKhenThuongCBCS>)Lay(f, "_danhSachGoc")!;
                return goc.Select(x => (x.SoHieu, x.SoLuong_Khen, x.IdGiayKhen.Length)).OrderBy(x => x.SoHieu).ToList();
            });
            Assert.Equal(new[] { ("100001", 2, 2), ("100002", 0, 0), ("100003", 1, 1) }, ds.ToArray());   // người chỉ có giấy khen vẫn hiện
        }

        /// <summary>Số lượng ghi về bảng tổng cùng giao dịch: người có dòng -> cập nhật; người chưa có dòng -> chèn; về 0 -> dòng giữ lại (SL=0).</summary>
        [Fact]
        public void Form4_05_KhenThuong_ChiTiet_GhiSoLuongVeBangTong_CapNhatVaChen()
        {
            var kq = ChaySta(() =>
            {
                using var f65 = new Form4_05_KhenThuong_ChiTiet(_tep, "2025");
                var m = typeof(Form4_05_KhenThuong_ChiTiet).GetMethod("GhiSoLuongVeBangTong", BindingFlags.Instance | BindingFlags.NonPublic)!;
                using (var cn = new SqliteConnection($"Data Source={_tep};Pooling=False"))
                {
                    cn.Open();
                    using var tran = cn.BeginTransaction();
                    m.Invoke(f65, new object[] { cn, tran, -1L, "Nguyễn Văn A", "100001", "Đội 1", "Đang công tác", 3 });   // có dòng -> cập nhật
                    m.Invoke(f65, new object[] { cn, tran, -1L, "Lê Văn C", "100003", "Đội 1", "Chuyển công tác", 1 });      // chưa có dòng -> chèn
                    m.Invoke(f65, new object[] { cn, tran, -1L, "Trần Văn B", "100002", "Đội 2", "Đang công tác", 0 });      // về 0 -> giữ dòng
                    tran.Commit();
                }
                using var cn2 = new SqliteConnection($"Data Source={_tep};Pooling=False");
                cn2.Open();
                using var cmd = cn2.CreateCommand();
                cmd.CommandText = $"SELECT SoHieu, SoLuong_Khen FROM {Module_CheDoDoiTuong.BangKhenThuongNguoi}";
                using var rd = cmd.ExecuteReader();
                var ds = new List<(string, string)>();
                while (rd.Read()) ds.Add((Module_BaoMatAES.GiaiMa(rd.GetString(0)), rd.GetString(1)));
                return ds.OrderBy(x => x.Item1).ToList();
            });
            Assert.Equal(new[] { ("100001", "3"), ("100002", "0"), ("100003", "1") }, kq.ToArray());
        }

        [Fact]
        public void Form4_05_KhenThuong_ChiTiet_NapDungGiayKhenCuaTungNguoi()
        {
            int soDong = ChaySta(() =>
            {
                using var f64 = TaoKhenThuongCaNhanNamCu();
                Cho(f64.NapTruocDuLieuAsync());
                using var f65 = new Form4_05_KhenThuong_ChiTiet(_tep, "2025");
                Cho(f65.NhanDuLieuTuKhenThuongCaNhan("Nguyễn Văn A", "100001", "Đội 1", "Đang công tác", f64, 0, null));   // null = quét cả bảng
                var luoi = (System.Windows.Forms.DataGridView)Lay(f65, "kryptonDataGridView1_DanhSachCBCS")!;
                return luoi.Rows.Count;
            });
            Assert.Equal(2, soDong);
        }

        /// <summary>
        /// Bố cục Form4_03_KhenThuong_CaNhanNamCu lồng trong 1 panel ở 3 cỡ (nhỏ / vừa / rất rộng, px thiết kế): mọi ô nhập nằm trọn trong thẻ (không bị cắt),
        /// thẻ không đè lên nhau hoặc lên lưới, màn hình rộng thì lưới chiếm gần hết chiều ngang và ô nhập không giãn thưa quá mức.
        /// (Tiến trình test chạy ở 100% DPI; 125% đã kiểm bằng ảnh chụp khi đặt tiến trình PerMonitorV2.)
        /// </summary>
        [Theory]
        [InlineData(1000, 560)]
        [InlineData(1366, 700)]
        [InlineData(2300, 1100)]
        public void Form4_03_KhenThuong_CaNhanNamCu_BoCucKhongCatKhongThua(int rong, int cao)
        {
            var loi = ChaySta(() =>
            {
                var kq = new List<string>();
                using var host = new System.Windows.Forms.Form { Size = new System.Drawing.Size(rong + 16, cao + 39), StartPosition = System.Windows.Forms.FormStartPosition.Manual, Location = new System.Drawing.Point(0, 0) };
                var pn = new System.Windows.Forms.Panel { Dock = System.Windows.Forms.DockStyle.Fill };
                host.Controls.Add(pn);
                var f = TaoKhenThuongCaNhanNamCu();
                f.TopLevel = false; f.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None; f.Dock = System.Windows.Forms.DockStyle.Fill;
                pn.Controls.Add(f); host.Show(); f.Show();
                for (int i = 0; i < 60; i++) { System.Windows.Forms.Application.DoEvents(); Thread.Sleep(10); }
                System.Drawing.Rectangle Man(System.Windows.Forms.Control c) => c.RectangleToScreen(c.ClientRectangle);
                var the = All(f).OfType<TheBoGocF4>().Where(t => t.Visible).ToList();
                if (the.Count < 4) kq.Add($"chỉ có {the.Count} thẻ (cần >= 4: chọn năm, tìm kiếm, quản lý, lưới)");
                foreach (var t in the)
                    foreach (var c in All(t).Where(c => c is System.Windows.Forms.ComboBox || c is System.Windows.Forms.TextBox || c is Krypton.Toolkit.KryptonTextBox || c is Krypton.Toolkit.KryptonButton))
                    {
                        var r = Man(c); var rt = Man(t);
                        if (c.Visible && c.Width > 0 && !rt.Contains(r)) kq.Add($"{c.Name} bị cắt ngoài thẻ '{t.TieuDe}' ({r} ngoài {rt})");
                    }
                foreach (var t in the)
                {
                    var o = All(t).Where(c => c.Visible && c.Width > 0 && (c is System.Windows.Forms.ComboBox || c is Krypton.Toolkit.KryptonTextBox || c is Krypton.Toolkit.KryptonButton)).ToList();
                    for (int i = 0; i < o.Count; i++)
                        for (int j = i + 1; j < o.Count; j++)
                            if (!All(o[i]).Contains(o[j]) && !All(o[j]).Contains(o[i]))
                            {
                                var gx = System.Drawing.Rectangle.Intersect(Man(o[i]), Man(o[j]));
                                if (gx.Width > 2 && gx.Height > 2) kq.Add($"{o[i].Name} đè lên {o[j].Name} trong thẻ '{t.TieuDe}'");
                            }
                }
                for (int i = 0; i < the.Count; i++)
                    for (int j = i + 1; j < the.Count; j++)
                        if (Man(the[i]).IntersectsWith(Man(the[j])) && !All(the[i]).Contains(the[j]) && !All(the[j]).Contains(the[i]))
                        {
                            var giao = System.Drawing.Rectangle.Intersect(Man(the[i]), Man(the[j]));
                            if (giao.Width > 1 && giao.Height > 1) kq.Add($"thẻ '{the[i].TieuDe}' đè lên thẻ '{the[j].TieuDe}'");
                        }
                var luoi = (System.Windows.Forms.DataGridView)Lay(f, "kryptonDataGridView1_DanhSachCBCS")!;
                if (Man(luoi).Width < Man(f).Width * 0.9) kq.Add($"lưới chỉ rộng {Man(luoi).Width}/{Man(f).Width}");
                if (rong >= 2000)
                    foreach (var cb in All(f).OfType<System.Windows.Forms.ComboBox>().Where(c => c.Visible && c.Name != "comboBox_ChonCSDLNam"))
                        if (cb.Width > 420) kq.Add($"{cb.Name} giãn thưa: {cb.Width}px");
                return kq;
            });
            Assert.True(loi.Count == 0, string.Join(" | ", loi));
        }
        [Fact]
        public void Form4_03_KhenThuong_CaNhanNamCu_TieuDeTheGhepNamDangChon()
        {
            var tieuDe = ChaySta(() =>
            {
                var f = TaoKhenThuongCaNhanNamCu();
                var bf = BindingFlags.Instance | BindingFlags.NonPublic;
                typeof(Form4_03_KhenThuong_CaNhanNamCu).GetField("_tenNam", bf)!.SetValue(f, "2023");
                typeof(Form4_03_KhenThuong_CaNhanNamCu).GetMethod("CapNhatTieuDeTheoNam", bf)!.Invoke(f, null);
                return All(f).OfType<TheBoGocF4>().Select(t => t.TieuDe).Where(t => t.Contains("năm 2023")).ToList();
            });
            Assert.Equal(3, tieuDe.Count);   // thẻ 2, 3, 4
            Assert.All(tieuDe, t => Assert.EndsWith(" năm 2023", t));
        }
        private static IEnumerable<System.Windows.Forms.Control> All(System.Windows.Forms.Control g)
        {
            foreach (System.Windows.Forms.Control c in g.Controls) { yield return c; foreach (var x in All(c)) yield return x; }
        }
    }
}
