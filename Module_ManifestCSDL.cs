// TÓM TẮT MODULE Module_ManifestCSDL (tự sinh bằng công cụ quét Roslyn E:\25. TomTatModule, không sửa tay, chạy lại công cụ để cập nhật)
// Khai báo: Module_ManifestCSDL (static class)
// Được dùng ở 6 tệp: 2 form, 3 module, 1 tệp khác.
//    Các form gọi: Form1_5_HeThong_KhungChinh, Form6_1_CaiDat_TrangChinh
//    Các module gọi: Module_ChuyenGiaoDuLieu, Module_GiaoDien_1_1_HeThong_DangNhap, Module_KhoiTaoCSDL
//    Tệp khác gọi: Program
//
// 1. Hằng BANG_DA_KICH_HOAT được dùng ở 1 tệp:
//    - Module_ChuyenGiaoDuLieu, trong hàm: LayDanhSachBang
//
// 2. Hàm BaoTruocDichVu được gọi ở 1 tệp:
//    - Form6_1_CaiDat_TrangChinh, trong hàm: kryptonButton1_Khoiphuc_Click, kryptonButton1_SaoLuu_Click
//
// 3. Hàm ChotKhiThoat được gọi ở 1 tệp:
//    - Program, trong hàm: CleanupResources
//
// 4. Hàm DangChayMoiTruongPhatTrien được gọi ở 1 tệp:
//    - Program, trong hàm: ShowDatabaseRecoveryWarning
//
// 5. Hàm DangChayTrongDuAn được gọi ở 1 tệp:
//    - Module_GiaoDien_1_1_HeThong_DangNhap, trong hàm: LaMoiTruongPhatTrien
//
// 6. Hàm DoiChieuLucKhoiDong được gọi ở 1 tệp:
//    - Program, trong hàm: Main
//
// 7. Hàm HienThongBaoSauDangNhap được gọi ở 1 tệp:
//    - Form1_5_HeThong_KhungChinh, trong hàm: ApDungPhienDangNhap
//
// 8. Hằng TEN_TEP được dùng ở 1 tệp:
//    - Module_KhoiTaoCSDL, trong hàm: AllowFilesDatabase
//
// 9. Hàm ThemCanhBaoKhoiPhuc được gọi ở 1 tệp:
//    - Program, trong hàm: ShowDatabaseRecoveryWarning
// HẾT TÓM TẮT MODULE Module_ManifestCSDL
// Phát hiện CSDL bị thay đổi / thay thế trong lúc phần mềm KHÔNG chạy, bằng tệp manifest ghi mã SHA-256.
//  - Lúc thoát      : ghi mã của 5 tệp vào Database\NhatKyNhaPhatTrien\ManifestCSDL.dat (có chữ ký HMAC).
//  - Lúc khởi động  : băm lại TRƯỚC khi phần mềm đụng tới CSDL rồi đối chiếu.
//  - Sau đăng nhập  : báo gộp 1 lần (kèm cảnh báo tự khôi phục CSDL nếu có).
// Không ghi gì vào csdlex.xlsx; không sửa dữ liệu nghiệp vụ.
using Microsoft.Data.Sqlite;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
namespace PhanMemThiDua2026
{
    internal static class Module_ManifestCSDL
    {
        internal const string TEN_TEP = "ManifestCSDL.dat";
        /// <summary>Bảng đánh dấu trong csdl2: phần mềm đã từng lập manifest => mất tệp manifest là bất thường.</summary>
        internal const string BANG_DA_KICH_HOAT = "Manifest_DaKichHoat";
        internal const string LY_DO_SAO_LUU = "SaoLuu";
        internal const string LY_DO_KHOI_PHUC = "KhoiPhuc";
        private const string TEP_NHAT_KY = "csdl3.db";
        private const string NHAN_KHOA = "PMTD2026|MANIFEST-CSDL|1";
        private const string TIEU_DE = "Cảnh báo dữ liệu";
        private const int SO_DONG_CHO_BAO_TOI_DA = 30;
        internal static readonly string[] TepTheoDoi = { "csdl1.db", "csdl2.db", "csdl3.db", "csdl4.db", "csdlex.xlsx" };

        internal sealed class DuLieuManifest
        {
            /// <summary>true = phần mềm đang chạy. Khởi động mà vẫn thấy true => lần trước tắt không đúng cách.</summary>
            public bool DangMo { get; set; }
            /// <summary>Lý do dữ liệu được phép đổi sau khi thoát (bàn giao cho dịch vụ sao lưu / khôi phục).</summary>
            public string LyDo { get; set; } = "";
            public string ThoiDiemDong { get; set; } = "";
            /// <summary>Tên tệp => mã SHA-256.</summary>
            public Dictionary<string, string> Tep { get; set; } = new();
            /// <summary>Cảnh báo chưa được người dùng xem (đóng phần mềm ở màn hình đăng nhập cũng không mất).</summary>
            public List<string> ChoBao { get; set; } = new();
            /// <summary>Thư mục LuuTruThiDua_LichSu: đường dẫn tương đối => "kích thước|thời điểm ghi|SHA-256". null = manifest bản cũ (chưa có mốc).</summary>
            public Dictionary<string, string>? LichSu { get; set; }
        }

        private static readonly Lock _khoa = new();
        private static DuLieuManifest? _phien;   // null = chưa đối chiếu (không được phép ghi đè manifest lúc thoát)
        private static string _lyDoThoat = "";
        private static int _daChot;
        private static int _dangHien;

        private static string ThuMuc => Module_DanduongGPS.ThuMucCoSoDuLieu;
        // Manifest nằm trong Database\NhatKyNhaPhatTrien cho gọn (cạnh các tệp kỹ thuật khác)
        private static string DuongDanManifest => Path.Combine(Module_NhatKyNhaPhatTrien.ThuMuc, TEN_TEP);

        /// <summary>Chuyển manifest từ vị trí cũ (Database\) sang NhatKyNhaPhatTrien, giữ nguyên nội dung. Không ném lỗi.</summary>
        private static void ChuyenManifestCu()
        {
            try
            {
                string cu = Path.Combine(ThuMuc, TEN_TEP);
                if (!File.Exists(cu)) return;
                Directory.CreateDirectory(Module_NhatKyNhaPhatTrien.ThuMuc);
                if (File.Exists(DuongDanManifest)) File.Delete(cu);
                else File.Move(cu, DuongDanManifest);
            }
            catch (Exception ex) { Debug.WriteLine("[ManifestCSDL] Chuyển manifest cũ: " + ex.Message); }
        }

        // ===================== 1. LÚC KHỞI ĐỘNG =====================
        /// <summary>Gọi TRƯỚC mọi thao tác mở/khôi phục CSDL (sau khi máy đã có tệp khóa).</summary>
        public static void DoiChieuLucKhoiDong()
        {
            Module_DanduongGPS.DamBaoKhoaDaNap();
            if (!Module_DanduongGPS.KhoaDaSanSang || !Directory.Exists(ThuMuc)) return;

            ChuyenManifestCu();
            var hienTai = BamTatCa(ThuMuc);
            DuLieuManifest? cu = Doc(out bool coTep);
            var moi = new DuLieuManifest
            {
                DangMo = true,
                ThoiDiemDong = cu?.ThoiDiemDong ?? "",
                ChoBao = cu?.ChoBao ?? new()
            };

            if (cu != null)
                ThemChoBao(moi, DoiChieu(cu, hienTai, MoTaTep));
            else if (coTep)
                ThemChoBao(moi, new[] { $"• Tệp đối chiếu {TEN_TEP} bị sửa hoặc hỏng nên không kiểm tra được dữ liệu." });
            else if (DaTungKichHoat())
                ThemChoBao(moi, new[] { $"• Không tìm thấy tệp đối chiếu {TEN_TEP} (đã bị xóa hoặc dữ liệu được chép từ nơi khác sang)." });

            CapNhatMa(moi, hienTai, cu);

            // Thư mục lịch sử: so nhanh theo kích thước + thời điểm ghi, tệp nghi ngờ mới băm SHA-256
            var quet = QuetLichSu();
            if (cu?.LichSu != null)
                ThemChoBao(moi, DoiChieuLichSu(cu, quet, BamTepLichSu));
            moi.LichSu = CapNhatLichSu(quet, cu?.LichSu);

            lock (_khoa)
            {
                _phien = moi;
                Ghi(moi);
            }
            // Environment.Exit không chạy khối finally của Program.Main nên phải chốt thêm ở đây
            AppDomain.CurrentDomain.ProcessExit += (_, _) => ChotKhiThoat();
        }

        /// <summary>So manifest lần trước với mã hiện tại. Giá trị mã: "" = thiếu tệp, null = không đọc được (không kết luận).</summary>
        internal static List<string> DoiChieu(DuLieuManifest cu, IReadOnlyDictionary<string, string?> hienTai, Func<string, string> moTa)
        {
            var thieu = new List<string>();
            var doi = new List<string>();
            foreach (string ten in TepTheoDoi)
            {
                if (!cu.Tep.TryGetValue(ten, out string? maCu) || !hienTai.TryGetValue(ten, out string? ma) || ma == null) continue;
                if (ma.Length == 0) thieu.Add(ten);
                else if (!string.Equals(ma, maCu, StringComparison.Ordinal)) doi.Add(ten);
            }
            // Dịch vụ sao lưu / khôi phục ghi nhật ký vào csdl3 sau khi phần mềm đã thoát: thay đổi đó là đúng
            if (cu.LyDo == LY_DO_SAO_LUU || cu.LyDo == LY_DO_KHOI_PHUC) doi.Remove(TEP_NHAT_KY);

            var kq = thieu.Select(t => $"• {t}: không tìm thấy tệp.").ToList();
            if (doi.Count == 0) return kq;

            if (cu.LyDo == LY_DO_KHOI_PHUC)
                kq.Add($"• Dữ liệu đã thay đổi sau khi chạy chức năng Khôi phục: {string.Join(", ", doi)}.");
            else if (cu.DangMo)
                kq.Add("• Lần trước phần mềm tắt không đúng cách (mất điện, bị tắt ngang) nên không xác định được " +
                       $"các tệp sau có bị thay đổi từ bên ngoài hay không: {string.Join(", ", doi)}.");
            else
                kq.AddRange(doi.Select(t => $"• {t}: đã bị thay đổi hoặc thay thế{moTa(t)}."));
            return kq;
        }

        /// <summary>
        /// So mốc lần trước của thư mục lịch sử với hiện tại. Người dùng vẫn được thêm/sửa/xóa tệp; chỉ báo lại.
        /// Chỉ băm các tệp có kích thước/thời điểm ghi khác mốc (băm giống mốc => chỉ đổi giờ, không báo).
        /// <paramref name="bam"/>: đường dẫn tương đối => SHA-256, null nếu không đọc được (không kết luận).
        /// </summary>
        internal static List<string> DoiChieuLichSu(DuLieuManifest cu, IReadOnlyDictionary<string, (long Size, long Ticks)> quet, Func<string, string?> bam)
        {
            var cu_ = cu.LichSu;
            var xoa = new List<string>(); var sua = new List<string>(); var them = new List<string>();
            if (cu_ == null) return new();
            foreach (var (ten, giaTri) in cu_)
            {
                if (!quet.TryGetValue(ten, out var hienTai)) { xoa.Add(ten); continue; }
                var (size, ticks, ma) = TachMoc(giaTri);
                if (size == hienTai.Size && ticks == hienTai.Ticks) continue;
                string? maMoi = bam(ten);
                if (maMoi == null) continue;
                if (size != hienTai.Size || !string.Equals(ma, maMoi, StringComparison.Ordinal)) sua.Add(ten);
            }
            foreach (string ten in quet.Keys) if (!cu_.ContainsKey(ten)) them.Add(ten);
            int tong = xoa.Count + sua.Count + them.Count;
            if (tong == 0) return new();

            const string TT = "LuuTruThiDua_LichSu";
            if (cu.LyDo == LY_DO_KHOI_PHUC)
                return new() { $"• Thư mục {TT} đã thay đổi sau khi chạy chức năng Khôi phục ({tong} tệp)." };
            if (cu.DangMo)
                return new() { $"• Lần trước phần mềm tắt không đúng cách nên không xác định được {tong} tệp trong thư mục {TT} có bị thay đổi từ bên ngoài hay không." };

            var kq = new List<string>();
            void Them(string nhan, List<string> ds)
            {
                if (ds.Count == 0) return;
                ds.Sort(StringComparer.OrdinalIgnoreCase);
                string chiTiet = string.Join(", ", ds.Take(5)) + (ds.Count > 5 ? $" và {ds.Count - 5} tệp khác" : "");
                kq.Add($"• {TT} — {nhan} ({ds.Count}): {chiTiet}.");
            }
            Them("tệp bị thay đổi", sua);
            Them("tệp bị xóa", xoa);
            Them("tệp mới xuất hiện", them);
            return kq;
        }

        /// <summary>Gộp cảnh báo "tự khôi phục CSDL khi khởi động" vào cùng thông báo sau đăng nhập.</summary>
        public static void ThemCanhBaoKhoiPhuc(IReadOnlyList<string> canhBao)
        {
            lock (_khoa)
            {
                if (_phien == null || canhBao.Count == 0) return;
                foreach (string dong in canhBao)
                {
                    // Cùng một tệp: dòng khôi phục nói rõ hơn nên thay cho dòng "đã bị thay đổi / không tìm thấy"
                    int haiCham = dong.IndexOf(':');
                    if (haiCham > 0) _phien.ChoBao.RemoveAll(x => x.StartsWith("• " + dong[..(haiCham + 1)], StringComparison.OrdinalIgnoreCase));
                }
                ThemChoBao(_phien, canhBao.Select(x => "• " + x));
                Ghi(_phien);
            }
        }

        // ===================== 2. SAU ĐĂNG NHẬP =====================
        /// <summary>
        /// Đang chạy trong môi trường phát triển (gắn trình gỡ lỗi F5, exe nằm trong thư mục bin\Release / bin\Debug,
        /// hoặc chạy Ctrl+F5 / mở exe nằm dưới thư mục có tệp dự án):
        /// CSDL test bị chép, xóa, đổi liên tục nên không hiện cảnh báo. Bản đóng gói (cài ở thư mục khác) vẫn báo như thường.
        /// </summary>
        internal static bool DangChayMoiTruongPhatTrien()
        {
            try { return DangChayTrongDuAn() || Module_KhoiTaoCSDL.LaMoiTruongPhatTrien(); }   // + exe trong ...\bin\Release\ | ...\bin\Debug\ (kể cả bản chép ra chạy thử)
            catch { return false; }
        }
        /// <summary>
        /// Điều kiện HẸP (gắn trình gỡ lỗi hoặc exe nằm dưới thư mục có tệp dự án). Khóa đăng nhập tăng dần dùng điều kiện này:
        /// chỉ đặt tên thư mục cài đặt là bin\Release không được bỏ giờ khóa.
        /// </summary>
        internal static bool DangChayTrongDuAn()
        {
            try { return Debugger.IsAttached || (Environment.ProcessPath is { } exe && Module_LoiTatDesktop.NamTrongDuAn(exe)); }
            catch { return false; }
        }
        /// <summary>Chờ trang chính hiện xong rồi báo. Gọi trên luồng giao diện; không có gì để báo thì thoát ngay.</summary>
        public static async void HienThongBaoSauDangNhap(Form1_5_HeThong_KhungChinh form)
        {
            if (DangChayMoiTruongPhatTrien()) return;   // chạy thử trong Visual Studio: không hiện cảnh báo
            lock (_khoa) { if (_phien == null || _phien.ChoBao.Count == 0) return; }
            if (Interlocked.Exchange(ref _dangHien, 1) != 0) return;
            try
            {
                for (int i = 0; i < 100; i++)
                {
                    await Task.Delay(200);
                    if (form.IsDisposed) return;
                    if (form.Visible && !form.DangAnChoHien) break;
                }
                if (form.IsDisposed || !form.Visible) return;

                List<string> ds;
                string lanDong;
                lock (_khoa) { ds = _phien!.ChoBao.ToList(); lanDong = _phien.ThoiDiemDong; }
                if (ds.Count == 0) return;
                string chiTiet = string.Join("\n", ds);
                Module_NhatKy.GhiNhatKy(Module_TaiKhoan.TenTaiKhoan_RAM, "Cảnh báo dữ liệu bị thay đổi khi phần mềm đang tắt", chiTiet);

                Module_HopThoaiXanhLa.Hien(form, TIEU_DE, TIEU_DE, "Dữ liệu đã thay đổi so với lần sử dụng trước",
                    "Phát hiện dữ liệu có thay đổi so với lần sử dụng trước" +
                    (lanDong.Length > 0 ? $" (đóng phần mềm lúc {lanDong})" : "") + ":\n\n" +
                    chiTiet + "\n\n" +
                    "Nếu bạn không tự thay đổi, hãy vào Cài đặt → Khôi phục CSDL và chọn bản sao lưu gần nhất.");

                lock (_khoa)
                {
                    _phien!.ChoBao.RemoveAll(ds.Contains);
                    if (_daChot == 0) Ghi(_phien);
                }
            }
            catch (Exception ex) { Debug.WriteLine("[ManifestCSDL] Hiện thông báo: " + ex.Message); }
            finally { Interlocked.Exchange(ref _dangHien, 0); }
        }

        // ===================== 3. LÚC THOÁT =====================
        /// <summary>Gọi khi đã trao việc cho ServiceData, ngay trước khi phần mềm tự đóng.</summary>
        public static void BaoTruocDichVu(bool laKhoiPhuc) => _lyDoThoat = laKhoiPhuc ? LY_DO_KHOI_PHUC : LY_DO_SAO_LUU;

        /// <summary>Chốt mã của 5 tệp. Chạy đúng 1 lần, không ném lỗi.</summary>
        public static void ChotKhiThoat()
        {
            if (_phien == null || Interlocked.Exchange(ref _daChot, 1) != 0) return;
            try
            {
                if (Module_GoCaiDat.DangGoCaiDat()) return;   // trình gỡ đang xóa thư mục: không mở CSDL
                Module_NhatKy.XaVaKhoaNhatKy();               // từ đây không còn dòng nhật ký nào ghi vào csdl3
                SqliteConnection.ClearAllPools();
                DanhDauKichHoat();
                foreach (string ten in TepTheoDoi) GopWal(Path.Combine(ThuMuc, ten));
                foreach (string db in LietKeDbLichSu()) GopWal(db);
                var hienTai = BamTatCa(ThuMuc);
                var quet = QuetLichSu();
                lock (_khoa)
                {
                    CapNhatMa(_phien, hienTai, _phien);
                    _phien.LichSu = CapNhatLichSu(quet, _phien.LichSu);
                    _phien.DangMo = false;
                    _phien.LyDo = _lyDoThoat;
                    _phien.ThoiDiemDong = DateTime.Now.ToString(Module_HeThong.DinhDang_NgayGio);
                    Ghi(_phien);
                }
            }
            catch (Exception ex)
            {
                // Không chốt được => manifest giữ trạng thái "đang mở", lần sau báo là tắt không đúng cách
                Module_NhatKyNhaPhatTrien.GhiTep("error", $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] Chốt manifest CSDL: {ex}{Environment.NewLine}");
            }
        }

        // ===================== 4. TIỆN ÍCH =====================
        private static string ThuMucLichSu => Module_DanduongGPS.ThuMucLichSuThiDua;

        private static IEnumerable<string> LietKeDbLichSu()
        {
            try
            {
                if (!Directory.Exists(ThuMucLichSu)) return Array.Empty<string>();
                return Directory.EnumerateFiles(ThuMucLichSu, "*.db", SearchOption.AllDirectories).ToList();
            }
            catch { return Array.Empty<string>(); }
        }

        /// <summary>Liệt kê tệp trong thư mục lịch sử (bỏ -wal/-shm/.tmp): đường dẫn tương đối => (kích thước, thời điểm ghi).</summary>
        private static Dictionary<string, (long Size, long Ticks)> QuetLichSu()
        {
            var kq = new Dictionary<string, (long, long)>(StringComparer.OrdinalIgnoreCase);
            try
            {
                if (!Directory.Exists(ThuMucLichSu)) return kq;
                foreach (string f in Directory.EnumerateFiles(ThuMucLichSu, "*", SearchOption.AllDirectories))
                {
                    if (f.EndsWith("-wal", StringComparison.OrdinalIgnoreCase) || f.EndsWith("-shm", StringComparison.OrdinalIgnoreCase)
                        || f.EndsWith(".tmp", StringComparison.OrdinalIgnoreCase)) continue;
                    try
                    {
                        var fi = new FileInfo(f);
                        kq[Path.GetRelativePath(ThuMucLichSu, f).Replace('\\', '/')] = (fi.Length, fi.LastWriteTimeUtc.Ticks);
                    }
                    catch { /* tệp đang bị khóa / vừa bị xóa: bỏ qua */ }
                }
            }
            catch (Exception ex) { Debug.WriteLine("[ManifestCSDL] Quét thư mục lịch sử: " + ex.Message); }
            return kq;
        }

        private static string? BamTepLichSu(string tuongDoi)
        {
            try { return BamMotTep(Path.Combine(ThuMucLichSu, tuongDoi.Replace('/', Path.DirectorySeparatorChar))); }
            catch (Exception ex) { Debug.WriteLine($"[ManifestCSDL] Không băm được '{tuongDoi}': {ex.Message}"); return null; }
        }

        private static (long Size, long Ticks, string Ma) TachMoc(string giaTri)
        {
            string[] p = giaTri.Split('|');
            return p.Length == 3 && long.TryParse(p[0], out long s) && long.TryParse(p[1], out long t) ? (s, t, p[2]) : (-1, -1, "");
        }

        /// <summary>Lập mốc mới: tệp không đổi kích thước/giờ ghi thì dùng lại mã cũ (không băm lại); không băm được thì giữ mốc cũ.</summary>
        private static Dictionary<string, string> CapNhatLichSu(IReadOnlyDictionary<string, (long Size, long Ticks)> quet, Dictionary<string, string>? cu)
        {
            var moi = new Dictionary<string, string>(quet.Count, StringComparer.OrdinalIgnoreCase);
            foreach (var (ten, h) in quet)
            {
                if (cu != null && cu.TryGetValue(ten, out string? giaTriCu))
                {
                    var (s, t, _) = TachMoc(giaTriCu);
                    if (s == h.Size && t == h.Ticks) { moi[ten] = giaTriCu; continue; }
                }
                string? ma = BamTepLichSu(ten);
                if (ma != null) moi[ten] = $"{h.Size}|{h.Ticks}|{ma}";
                else if (cu != null && cu.TryGetValue(ten, out string? giu)) moi[ten] = giu;
            }
            return moi;
        }

        internal static Dictionary<string, string?> BamTatCa(string thuMuc)
        {
            var kq = new Dictionary<string, string?>(TepTheoDoi.Length);
            foreach (string ten in TepTheoDoi) kq[ten] = Bam(Path.Combine(thuMuc, ten));
            return kq;
        }

        /// <summary>"" = không có tệp; null = có nhưng không đọc được. CSDL còn tệp -wal có dữ liệu thì tính cả -wal.</summary>
        private static string? Bam(string duongDan)
        {
            try
            {
                if (!File.Exists(duongDan)) return "";
                string ma = BamMotTep(duongDan);
                var wal = new FileInfo(duongDan + "-wal");
                return wal.Exists && wal.Length > 0 ? ma + "+" + BamMotTep(wal.FullName) : ma;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ManifestCSDL] Không băm được '{duongDan}': {ex.Message}");
                return null;
            }
        }

        private static string BamMotTep(string duongDan)
        {
            using var fs = new FileStream(duongDan, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete,
                                          1 << 16, FileOptions.SequentialScan);
            return Convert.ToHexString(SHA256.HashData(fs));
        }

        /// <summary>Tệp đọc được thì ghi mã mới; không đọc được thì giữ mã cũ; thiếu tệp thì bỏ (đã báo 1 lần).</summary>
        private static void CapNhatMa(DuLieuManifest dich, IReadOnlyDictionary<string, string?> hienTai, DuLieuManifest? cu)
        {
            var moi = new Dictionary<string, string>(TepTheoDoi.Length);
            foreach (var (ten, ma) in hienTai)
            {
                if (ma == null) { if (cu != null && cu.Tep.TryGetValue(ten, out string? maCu)) moi[ten] = maCu; }
                else if (ma.Length > 0) moi[ten] = ma;
            }
            dich.Tep = moi;
        }

        private static void ThemChoBao(DuLieuManifest m, IEnumerable<string> dong)
        {
            foreach (string d in dong)
                if (!m.ChoBao.Contains(d)) m.ChoBao.Add(d);
            if (m.ChoBao.Count > SO_DONG_CHO_BAO_TOI_DA) m.ChoBao.RemoveRange(0, m.ChoBao.Count - SO_DONG_CHO_BAO_TOI_DA);
        }

        private static string MoTaTep(string ten)
        {
            try { return $" (tệp ghi lần cuối {File.GetLastWriteTime(Path.Combine(ThuMuc, ten)):dd/MM/yyyy HH:mm})"; }
            catch { return ""; }
        }

        /// <summary>Gộp -wal vào tệp .db để mã chốt ra ổn định. CSDL không có -wal thì không mở.</summary>
        private static void GopWal(string duongDan)
        {
            try
            {
                var wal = new FileInfo(duongDan + "-wal");
                if (!wal.Exists || wal.Length == 0) return;
                using var cn = Module_KetNoiCSDL.MoKetNoi(duongDan, khongTaoMoi: true, pooling: false, thoiGianCho: 1);
                using var cmd = cn.CreateCommand();
                cmd.CommandText = "PRAGMA busy_timeout=500; PRAGMA wal_checkpoint(TRUNCATE);";
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex) { Debug.WriteLine($"[ManifestCSDL] Chưa gộp được WAL '{duongDan}': {ex.Message}"); }
        }

        /// <summary>Bảng đã có thì lệnh này không ghi gì vào tệp.</summary>
        private static void DanhDauKichHoat()
        {
            try
            {
                using var cn = Module_KetNoiCSDL.MoKetNoi(Path.Combine(ThuMuc, "csdl2.db"), khongTaoMoi: true, pooling: false, thoiGianCho: 1);
                using var cmd = cn.CreateCommand();
                cmd.CommandText = $"CREATE TABLE IF NOT EXISTS {BANG_DA_KICH_HOAT} (ID INTEGER NOT NULL PRIMARY KEY);";
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex) { Debug.WriteLine("[ManifestCSDL] Đánh dấu kích hoạt: " + ex.Message); }
        }

        private static bool DaTungKichHoat()
        {
            try
            {
                string duongDan = Path.Combine(ThuMuc, "csdl2.db");
                if (!File.Exists(duongDan)) return false;
                using var cn = Module_KetNoiCSDL.MoKetNoi(duongDan, chiDoc: true, pooling: false, thoiGianCho: 2);
                using var cmd = cn.CreateCommand();
                cmd.CommandText = $"SELECT 1 FROM sqlite_master WHERE type='table' AND name='{BANG_DA_KICH_HOAT}'";
                return cmd.ExecuteScalar() != null;
            }
            catch { return false; }
        }

        // Tệp manifest: dòng đầu là JSON, dòng cuối là HMAC-SHA256 của dòng đầu (sửa tay là lộ)
        private static string KyTen(string json)
        {
            byte[] k = Module_BaoMatAES.TaoKhoaPhu(NHAN_KHOA);
            try { return Convert.ToHexString(HMACSHA256.HashData(k, Encoding.UTF8.GetBytes(json))); }
            finally { CryptographicOperations.ZeroMemory(k); }
        }

        /// <summary>null = không có tệp, hoặc tệp sai chữ ký / hỏng (phân biệt bằng <paramref name="coTep"/>).</summary>
        private static DuLieuManifest? Doc(out bool coTep)
        {
            coTep = File.Exists(DuongDanManifest);
            if (!coTep) return null;
            try
            {
                string[] dong = File.ReadAllText(DuongDanManifest, Encoding.UTF8).Split('\n');
                if (dong.Length != 2 || !string.Equals(KyTen(dong[0]), dong[1], StringComparison.Ordinal)) return null;
                return JsonSerializer.Deserialize<DuLieuManifest>(dong[0]);
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[ManifestCSDL] Đọc manifest: " + ex.Message);
                return null;
            }
        }

        /// <summary>Ghi qua tệp tạm rồi thay thế: mất điện giữa chừng không để lại tệp cụt.</summary>
        private static void Ghi(DuLieuManifest m)
        {
            try
            {
                Directory.CreateDirectory(Module_NhatKyNhaPhatTrien.ThuMuc);
                string json = JsonSerializer.Serialize(m);   // JSON 1 dòng
                string tam = DuongDanManifest + ".tmp";
                File.WriteAllText(tam, json + "\n" + KyTen(json), new UTF8Encoding(false));
                File.Move(tam, DuongDanManifest, overwrite: true);
            }
            catch (Exception ex) { Debug.WriteLine("[ManifestCSDL] Ghi manifest: " + ex.Message); }
        }
    }
}
