//TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026
// Xuất DANH SÁCH CẤP PHÁT khen thưởng (người nhận ký bàn giao) (cả 3 chế độ) từ 2 sheet mẫu trong csdlex.xlsx:
//  - Cá nhân (Form4_01_KhenThuong_CaNhan): DSCN_KHENTHUONG - mỗi giấy khen của người được chọn là 1 dòng.
//  - Tập thể (Form4_02_KhenThuong_TapThe): DSTT_KHENTHUONG - mỗi dòng khen thưởng được chọn trên lưới là 1 dòng.
// Mọi giấy khen CÙNG nội dung => tiêu đề ghi nội dung đó, bảng không có cột "Nội dung".
// KHÁC nội dung             => tiêu đề chỉ ghi hình thức khen, bảng có cột "Nội dung".
// Đầu trang, địa danh, ngày tháng, chức vụ người ký lấy giống các tệp xuất khác (ThongTin + bảng chỉ huy).
// Người dùng chọn nơi lưu (gợi ý "N. DANH SÁCH CẤP PHÁT ... - giờPhútGiây_NgàyThángNăm.xlsx" trong thư mục xuất ở Trang chủ);
// xuất xong chỉ mở thư mục chứa tệp.
// Bố cục tệp (4 #region): điều phối, soạn chữ (kiểm thử được), đọc dữ liệu, dựng sheet.
using ClosedXML.Excel;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
namespace PhanMemThiDua2026
{
    internal static class Module_XuatBienBan
    {
        public const string SheetCaNhan = "DSCN_KHENTHUONG";
        public const string SheetTapThe = "DSTT_KHENTHUONG";
        private const int CotCuoiMau = 13;   // sheet cá nhân rộng nhất: A..M
        private const int NgatTrangToiDa = 1000;   // giới hạn của Excel là 1026 mỗi sheet
        private const double DiemMotDonViCot = 6.15;   // bề rộng in của 1 đơn vị cột với phông mặc định của mẫu (đo bản in Excel)

        /// <summary>Một dòng của biên bản cá nhân = 1 giấy khen (bản rõ).</summary>
        public sealed record BienBanCaNhanDTO(string HoVaTen, string SoHieu, string NamSinh, string QueQuan, string CapBac, string ChucVu,
            string DonVi, string HinhThuc, string NoiDung, long TienThuong, string CanBoCapPhat, string GhiChu = "");

        /// <summary>Một dòng của biên bản tập thể = 1 lượt khen thưởng (bản rõ).</summary>
        public sealed record BienBanTapTheDTO(string TenTapThe, string DonViTang, string HinhThuc, string NoiDung, long TienThuong, string CanBoCapPhat);

        // Dòng đọc từ CSDL (bản rõ): giấy khen và người trong danh sách gốc
        private sealed record GiayKhenDTO(string SoHieu, string HoVaTen, string DonVi, string HinhThuc, string NoiDung, string TienThuong, string CanBoCapPhat);
        private sealed record NguoiGocDTO(string SoHieu, string HoVaTen, string NamSinh, string QueQuan, string CapBac, string ChucVu, string DonVi);

        /// <summary>Đầu trang + người ký (bản rõ). <paramref name="ChucVuKy"/>: 1 dòng chức vụ, hoặc 2 dòng "KT. cấp trưởng" + cấp phó.</summary>
        public sealed record ThongTinDau(string ChuQuan, string BanHanh, string DiaDiem, string Thang, string Nam, string[] ChucVuKy, string NguoiKy);

        public sealed class KetQua
        {
            public string FilePath { get; init; } = "";
            public int SoDong { get; init; }
            public List<string> LuuY { get; } = new();
        }

        #region 1. ĐIỀU PHỐI
        /// <summary>Biên bản cá nhân cho những người có Số hiệu trong <paramref name="soHieu"/> (giữ thứ tự đang hiển thị).</summary>
        public static KetQua XuatCaNhan(string fileDich, IReadOnlyList<string> soHieu)
        {
            var (dong, soKhongCoGiayKhen, ngoaiDanhSach) = DocGiayKhen(Module_DanduongGPS.DuongDanCSDL2, Module_DanduongGPS.DuongDanCSDL4,
                Module_TaiKhoan.BangDanhSach, soHieu);
            if (dong.Count == 0)
                throw new InvalidOperationException($"{Module_CheDoDoiTuong.TenDoiTuongHienTai} đã chọn chưa có giấy khen nào để lập danh sách cấp phát.");
            string doiTuong = Module_CheDoDoiTuong.TenDoiTuongHienTai;
            var kq = Xuat(fileDich, SheetCaNhan, dong.Count, dong.Select(d => d.CanBoCapPhat),
                (ws, dau) => DungSheetCaNhan(ws, dau, dong, doiTuong));
            if (soKhongCoGiayKhen > 0)
                kq.LuuY.Add($"{soKhongCoGiayKhen} {Module_HeThong.Tu_dong_chi} được chọn chưa có giấy khen nên không có trong danh sách cấp phát.");
            if (ngoaiDanhSach.Count > 0)
                kq.LuuY.Add($"{ngoaiDanhSach.Count} {Module_HeThong.Tu_dong_chi} có Số hiệu không có trong danh sách ở trang Xử lý dữ liệu "
                    + $"nên được ghi chú \"{Module_HeThong.TT_CHUYEN_CONG_TAC}\" và để trống Năm sinh, Quê quán, Cấp bậc, Chức vụ: " + string.Join(", ", ngoaiDanhSach.Take(10))
                    + (ngoaiDanhSach.Count > 10 ? ", ..." : "") + ".");
            return kq;
        }

        /// <summary>Biên bản tập thể cho các dòng đã chọn trên lưới.</summary>
        public static KetQua XuatTapThe(string fileDich, IReadOnlyList<BienBanTapTheDTO> dong)
        {
            if (dong.Count == 0) throw new InvalidOperationException("Chưa chọn tập thể nào để lập danh sách cấp phát.");
            return Xuat(fileDich, SheetTapThe, dong.Count, dong.Select(d => d.CanBoCapPhat),
                (ws, dau) => DungSheetTapThe(ws, dau, dong));
        }

        /// <summary>Thư mục xuất tệp đã chọn ở Trang chủ; "" nếu chưa chọn hoặc không còn tồn tại.</summary>
        public static string DocThuMucXuat()
        {
            using var conn = Module_XuatPhieu.MoChiDoc(Module_DanduongGPS.DuongDanCSDL2);
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT ChonDuongDanXuatTep FROM ThongTin WHERE ID = 1";
            string duongDan = Module_XuatPhieu.GiaiMaO(Convert.ToString(cmd.ExecuteScalar(), CultureInfo.InvariantCulture) ?? "");
            return Directory.Exists(duongDan) ? duongDan : "";
        }

        private static KetQua Xuat(string fileDich, string tenSheet, int soDong, IEnumerable<string> canBoCapPhat,
            Action<IXLWorksheet, ThongTinDau> dung)
        {
            if (string.IsNullOrWhiteSpace(fileDich)) throw new InvalidOperationException("Bạn chưa chọn nơi lưu tệp!");
            string fileMau = Module_DanduongGPS.DuongDanCSDL4ex;
            if (string.IsNullOrWhiteSpace(fileMau) || !File.Exists(fileMau)) throw new FileNotFoundException("Không tìm thấy file mẫu Excel!", fileMau);

            var dau = DocThongTinDau();
            using var luongMau = Module_XuatPhieu.NapMau(fileMau, CotCuoiMau);
            using var wb = new XLWorkbook(luongMau);
            if (!wb.Worksheets.Contains(tenSheet)) throw new InvalidOperationException("Tệp mẫu Excel thiếu sheet: " + tenSheet);
            foreach (var s in wb.Worksheets.Where(s => s.Name != tenSheet).ToList()) wb.Worksheets.Delete(s.Name);
            var ws = wb.Worksheet(tenSheet);
            dung(ws, dau);
            ws.TabSelected = true;
            ws.TabActive = true;
            wb.RecalculateAllFormulas();   // ô tổng tiền có sẵn giá trị kể cả khi Excel mở ở chế độ chỉ xem
            Module_BanQuyen.DongDauExcel(wb);
            Module_ExcelAnToan.LuuAnToan(wb, fileDich);

            var kq = new KetQua { FilePath = fileDich, SoDong = soDong };
            if (CacGiaTri(canBoCapPhat).Count > 1)
                kq.LuuY.Add("Các dòng đã chọn có nhiều Cán bộ cấp phát khác nhau nên phần họ tên người cấp phát được để trống.");
            return kq;
        }

        /// <summary>Tên tệp gợi ý trong hộp thoại lưu.</summary>
        public static string TenTepXuat(string loai, int soThuTu, DateTime thoiDiem) =>
            $"{soThuTu}. DANH SÁCH CẤP PHÁT KHEN THƯỞNG {loai} - {thoiDiem.ToString("HHmmss_ddMMyyyy", CultureInfo.InvariantCulture)}.xlsx";
        #endregion

        #region 2. SOẠN CHỮ (không đọc CSDL - kiểm thử được)
        private static string Gon(string? chu) => Regex.Replace((chu ?? "").Normalize(NormalizationForm.FormC), @"\s+", " ").Trim();

        /// <summary>Các giá trị khác nhau (bỏ trống, không phân biệt hoa thường / khoảng trắng thừa / dấu chấm cuối), giữ thứ tự gặp.</summary>
        public static List<string> CacGiaTri(IEnumerable<string> ds) =>
            ds.Distinct(StringComparer.Ordinal)   // hàng vạn dòng thường chỉ vài giá trị: gộp trước khi chuẩn hóa
              .Select(x => Gon(x).TrimEnd('.', ' ', '/')).Where(x => x.Length > 0).Distinct(StringComparer.OrdinalIgnoreCase).ToList();

        // Chỉ hạ chữ hoa đầu câu khi từ đầu viết thường phần còn lại ("Công tác" -> "công tác", giữ "CAND")
        private static string HaChuDau(string s) =>
            s.Length > 1 && char.IsUpper(s[0]) && !char.IsUpper(s[1]) ? char.ToLowerInvariant(s[0]) + s.Substring(1) : s;

        private static string TenHinhThuc(IEnumerable<string> hinhThuc)
        {
            var ds = CacGiaTri(hinhThuc);
            return ds.Count == 0 ? "khen thưởng" : string.Join(", ", ds.Select(HaChuDau));
        }

        /// <summary>
        /// Nối nội dung khen vào sau "cho CBCS ...": nội dung đã tự là câu ("Đã đạt thành tích trong ...") thì giữ nguyên ý,
        /// chỉ ghi việc ("tham gia diễn tập ...") thì thêm "đã có thành tích xuất sắc trong".
        /// </summary>
        public static string NoiTiepNoiDung(string noiDung)
        {
            string s = Gon(noiDung).TrimEnd('.', ' ', '/');
            s = Regex.Replace(s, @"^về việc\s+", "", RegexOptions.IgnoreCase);
            if (s.Length == 0) return "";
            bool BatDau(string mau) => Regex.IsMatch(s, "^(" + mau + @")\b", RegexOptions.IgnoreCase);
            if (BatDau("đã")) return HaChuDau(s);
            if (BatDau("có thành tích|đạt|lập thành tích|hoàn thành")) return "đã " + HaChuDau(s);
            if (BatDau("trong")) return "đã có thành tích xuất sắc " + HaChuDau(s);
            return "đã có thành tích xuất sắc trong " + HaChuDau(s);
        }

        /// <summary>Tiêu đề biên bản. <paramref name="doiTuong"/>: "CBCS", "tập thể Tiểu đoàn 2", "các tập thể"...</summary>
        public static string TaoTieuDe(IEnumerable<string> hinhThuc, IEnumerable<string> noiDung, long tongTien, string doiTuong)
        {
            var nd = CacGiaTri(noiDung);
            string dau = "Về việc cấp phát " + TenHinhThuc(hinhThuc);
            if (nd.Count > 1) return $"{dau} cho {doiTuong}";   // nội dung từng dòng nằm ở cột "Nội dung"
            string tien = tongTien > 0 ? " và tiền thưởng" : "";
            string viec = nd.Count == 1 ? " " + NoiTiepNoiDung(nd[0]) : "";
            return $"{dau}{tien} cho {doiTuong}{viec}";
        }

        /// <summary>"700.000", "700,000 đ" -> 700000; không có chữ số nào => 0.</summary>
        public static long DocTien(string? chu)
        {
            string so = new string((chu ?? "").Where(char.IsAsciiDigit).ToArray());
            return long.TryParse(so, NumberStyles.None, CultureInfo.InvariantCulture, out long kq) ? kq : 0;
        }

        public static string DinhDangTien(long tien) => tien.ToString("#,##0", CultureInfo.InvariantCulture).Replace(',', '.');

        private static readonly string[] ChuSo = { "không", "một", "hai", "ba", "bốn", "năm", "sáu", "bảy", "tám", "chín" };

        /// <summary>700000 -> "Bảy trăm nghìn đồng chẵn".</summary>
        public static string TienBangChu(long tien)
        {
            string chu = tien <= 0 ? ChuSo[0] : DocSoNguyen(tien, false);
            return char.ToUpperInvariant(chu[0]) + chu.Substring(1) + (tien % 1000 == 0 && tien > 0 ? " đồng chẵn" : " đồng");
        }

        // coPhanTruoc: phía trước đã đọc hàng lớn hơn => phải đọc đủ "không trăm", "linh"
        private static string DocSoNguyen(long n, bool coPhanTruoc)
        {
            const long Ty = 1_000_000_000;
            var phan = new List<string>();
            if (n >= Ty)
            {
                phan.Add(DocSoNguyen(n / Ty, coPhanTruoc) + " tỷ");
                coPhanTruoc = true;
                n %= Ty;
            }
            foreach (var (heSo, hang) in new[] { (1_000_000L, " triệu"), (1_000L, " nghìn"), (1L, "") })
            {
                int nhom = (int)(n / heSo % 1000);
                if (nhom == 0) continue;
                phan.Add(DocBaChuSo(nhom, coPhanTruoc) + hang);
                coPhanTruoc = true;
            }
            return string.Join(' ', phan);
        }

        private static string DocBaChuSo(int n, bool docDu)
        {
            int tram = n / 100, chuc = n / 10 % 10, donVi = n % 10;
            var tu = new List<string>();
            if (tram > 0 || docDu) tu.Add(ChuSo[tram] + " trăm");
            if (chuc > 1) tu.Add(ChuSo[chuc] + " mươi");
            else if (chuc == 1) tu.Add("mười");
            else if (donVi > 0 && tu.Count > 0) tu.Add("linh");
            if (donVi > 0)
                tu.Add(donVi == 1 && chuc > 1 ? "mốt" : donVi == 5 && chuc > 0 ? "lăm" : ChuSo[donVi]);
            return string.Join(' ', tu);
        }
        #endregion

        #region 3. ĐỌC DỮ LIỆU
        // Dữ liệu thật rất lớn: đọc thô 1 lượt rồi đóng CSDL ngay, giải mã SONG SONG; chỉ giải mã đủ cột cho dòng của người được chọn.
        // GiaiMaKhongLuuDem: mỗi ô chỉ đọc 1 lần, không đẩy dữ liệu danh sách đang dùng ra khỏi bộ đệm.
        private static string GiaiMaMotLan(string tho)
        {
            if (string.IsNullOrWhiteSpace(tho)) return "";
            string ro = Module_BaoMatAES.GiaiMaKhongLuuDem(tho);
            if (ro.Length > 0) return ro.Trim();
            return Module_BaoMatAES.LaChuoiMa(tho) ? "" : tho.Trim();   // bản mã hỏng: coi như rỗng
        }

        // Cột đầu của câu lệnh phải là SoHieu. Trả về DTO của các dòng thuộc người được chọn, giữ nguyên thứ tự trong bảng.
        private static List<T> DocTheoSoHieu<T>(Microsoft.Data.Sqlite.SqliteConnection cn, string sql, HashSet<string> chon,
            Func<string, string[], T> taoDTO) where T : class
        {
            var tho = new List<string[]>();
            using (var cmd = cn.CreateCommand())
            {
                cmd.CommandText = sql;
                using var rd = cmd.ExecuteReader();
                while (rd.Read())
                {
                    var o = new string[rd.FieldCount];
                    for (int i = 0; i < o.Length; i++) o[i] = Module_XuatPhieu.Tho(rd, i);
                    tho.Add(o);
                }
            }
            cn.Close();   // không giữ khóa đọc trong lúc giải mã
            var kq = new T?[tho.Count];
            Parallel.For(0, tho.Count, i =>
            {
                var o = tho[i];
                string sh = GiaiMaMotLan(o[0]);
                if (!chon.Contains(sh)) return;
                for (int c = 1; c < o.Length; c++) o[c] = GiaiMaMotLan(o[c]);
                kq[i] = taoDTO(sh, o);
            });
            return kq.OfType<T>().ToList();
        }

        /// <summary>
        /// Giấy khen của những người được chọn, theo thứ tự <paramref name="soHieu"/> rồi theo thứ tự nhập. Thông tin cá nhân lấy
        /// theo danh sách gốc (Form2_01_PhanLoai_DanhSach); người đã chuyển đi giữ họ tên / đơn vị ghi trên giấy khen, các cột khác để trống.
        /// </summary>
        internal static (List<BienBanCaNhanDTO> Dong, int SoKhongCoGiayKhen, List<string> NgoaiDanhSach) DocGiayKhen(string csdl2, string csdl4,
            string bangDanhSach, IReadOnlyList<string> soHieu)
        {
            var soSanh = Module_DongBoKhenThuong.SoSanhSoHieu;
            var chon = new HashSet<string>(soSanh);
            var thuTu = new List<string>(soHieu.Count);
            foreach (string s in soHieu)
                if (!string.IsNullOrWhiteSpace(s) && chon.Add(s.Trim())) thuTu.Add(s.Trim());

            ILookup<string, GiayKhenDTO> giayKhen;
            using (var cn4 = new Microsoft.Data.Sqlite.SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(csdl4)))
            {
                cn4.Open();
                Module_BangKhenThuong.DamBao(cn4);
                giayKhen = DocTheoSoHieu(cn4, $@"SELECT SoHieu, HoVaTen, DonVi, HinhThuc_Khen, VeViec_Khen, TienThuong, CanBoCapPhat
                        FROM [{Module_CheDoDoiTuong.BangGiayKhen}] ORDER BY ID", chon,
                        (sh, o) => new GiayKhenDTO(sh, o[1], o[2], o[3], o[4], o[5], o[6]))
                    .ToLookup(x => x.SoHieu, soSanh);
            }

            var goc = new Dictionary<string, NguoiGocDTO>(soSanh);
            using (var cn2 = Module_XuatPhieu.MoChiDoc(csdl2))
            {
                foreach (var n in DocTheoSoHieu(cn2, $"SELECT SoHieu, HoVaTen, NamSinh, QueQuan, CapBac, ChucVu, DonVi FROM [{bangDanhSach}] ORDER BY ID",
                             chon, (sh, o) => new NguoiGocDTO(sh, o[1], o[2], o[3], o[4], o[5], o[6])))
                    goc.TryAdd(n.SoHieu, n);
            }

            var cheDo = Module_CheDoDoiTuong.Hien;
            var kq = new List<BienBanCaNhanDTO>();
            var ngoaiDanhSach = new List<string>();
            int soKhong = 0;
            foreach (string sh in thuTu)
            {
                if (!giayKhen.Contains(sh)) { soKhong++; continue; }
                goc.TryGetValue(sh, out var g);
                if (g == null) ngoaiDanhSach.Add($"{giayKhen[sh].First().HoVaTen} ({sh})");
                string soHieuHien = Module_CheDoDoiTuong.LaMaTam(cheDo, sh) ? "" : sh;   // mã tạm của phần mềm không phải số hiệu
                string namSinh = Module_XuatPhieu.LayNamSinh(g?.NamSinh ?? "");
                foreach (var k in giayKhen[sh])
                    kq.Add(new BienBanCaNhanDTO(
                        g is { HoVaTen.Length: > 0 } ? g.HoVaTen : k.HoVaTen, soHieuHien, namSinh,
                        g?.QueQuan ?? "", g?.CapBac ?? "", g?.ChucVu ?? "",
                        g is { DonVi.Length: > 0 } ? g.DonVi : k.DonVi,
                        k.HinhThuc, k.NoiDung, DocTien(k.TienThuong), k.CanBoCapPhat,
                        g == null ? Module_HeThong.TT_CHUYEN_CONG_TAC : ""));   // cùng quy tắc tình trạng của Form4_01_KhenThuong_CaNhan
            }
            return (kq, soKhong, ngoaiDanhSach);
        }

        private static ThongTinDau DocThongTinDau()
        {
            using var conn = Module_XuatPhieu.MoChiDoc(Module_DanduongGPS.DuongDanCSDL2);
            var d = Module_XuatPhieu.DocDauPhieu(conn);
            string chiHuy;
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT ChiHuyD FROM ThongTin WHERE ID = 1";
                chiHuy = Module_XuatPhieu.GiaiMaO(Convert.ToString(cmd.ExecuteScalar(), CultureInfo.InvariantCulture) ?? "");
            }
            // Cùng quy tắc ký của các danh sách phân loại: người đang chọn không đứng đầu bảng chỉ huy => "KT. <cấp trưởng>"
            string cvTruong = "", cvNguoiKy = "";
            bool laDauTien = true;
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = $"SELECT HoVaTen, ChucVu FROM [{Module_CheDoDoiTuong.BangChiHuyD}] ORDER BY ID";
                using var rd = cmd.ExecuteReader();
                for (int i = 0; rd.Read(); i++)
                {
                    string cv = Module_XuatPhieu.GiaiMaO(Module_XuatPhieu.Tho(rd, 1));
                    if (i == 0) cvTruong = cvNguoiKy = cv;
                    if (chiHuy.Length > 0 && Module_XuatPhieu.GiaiMaO(Module_XuatPhieu.Tho(rd, 0)).Equals(chiHuy, StringComparison.OrdinalIgnoreCase))
                    {
                        cvNguoiKy = cv;
                        laDauTien = i == 0;
                        break;
                    }
                }
            }
            string chuQuan = string.Join("\n", new[] { d.ChuQuanDong1, d.ChuQuan }.Where(s => s.Length > 0));
            string[] chucVuKy = laDauTien
                ? new[] { cvTruong.ToUpperInvariant() }
                : new[] { "KT. " + cvTruong.ToUpperInvariant(), cvNguoiKy.ToUpperInvariant() };
            return new ThongTinDau(chuQuan, d.BanHanh, d.DiaDiem, d.ThangNgay, d.Nam, chucVuKy, chiHuy);
        }
        #endregion

        #region 4. DỰNG SHEET
        // Cột nhận biết theo chữ ở dòng tiêu đề bảng của mẫu (người dùng đổi thứ tự / độ rộng cột trong mẫu vẫn đúng)
        private enum Cot { SoThuTu, HoTen, SoHieu, NamSinh, QueQuan, CapBac, ChucVu, DonVi, TheLoai, NoiDung, TienThuong, TenTapThe, DonViTang, GhiChu, DeTrong }

        private static Cot NhanBietCot(string tieuDe)
        {
            string t = Gon(tieuDe).ToLowerInvariant();
            if (t is "stt" or "tt") return Cot.SoThuTu;
            if (t.Contains("ký nhận")) return Cot.DeTrong;
            if (t.Contains("ghi chú")) return Cot.GhiChu;
            if (t.Contains("tên tập thể")) return Cot.TenTapThe;
            if (t.Contains("đơn vị tặng")) return Cot.DonViTang;
            if (t.Contains("họ và tên")) return Cot.HoTen;
            if (t.Contains("số hiệu")) return Cot.SoHieu;
            if (t.Contains("sinh")) return Cot.NamSinh;
            if (t.Contains("quê")) return Cot.QueQuan;
            if (t.Contains("cấp bậc")) return Cot.CapBac;
            if (t.Contains("chức vụ")) return Cot.ChucVu;
            if (t.Contains("đơn vị")) return Cot.DonVi;
            if (t.Contains("thể loại") || t.Contains("hình thức")) return Cot.TheLoai;
            if (t.Contains("nội dung")) return Cot.NoiDung;
            if (t.Contains("tiền")) return Cot.TienThuong;
            return Cot.DeTrong;
        }

        internal static void DungSheetCaNhan(IXLWorksheet ws, ThongTinDau dau, IReadOnlyList<BienBanCaNhanDTO> dong, string doiTuong)
        {
            int dongTieuDe = TimDongTieuDe(ws);
            bool khacNoiDung = CacGiaTri(dong.Select(d => d.NoiDung)).Count > 1;
            int cotNoiDung = TimCot(ws, dongTieuDe, Cot.NoiDung);
            if (!khacNoiDung && cotNoiDung > 0)
            {
                // Bỏ cột "Nội dung", chia bề rộng của nó cho các cột chữ dài để bảng vẫn kín trang
                double rong = ws.Column(cotNoiDung).Width;
                ws.Column(cotNoiDung).Delete();
                NoiRong(ws, dongTieuDe, rong, (Cot.QueQuan, 0.45), (Cot.HoTen, 0.3), (Cot.DonVi, 0.25));
            }
            else if (khacNoiDung)
            {
                if (cotNoiDung == 0) throw new InvalidOperationException($"Sheet '{ws.Name}' trong tệp mẫu thiếu cột \"Nội dung\".");
                // Cột nội dung đủ rộng để dòng không quá cao (bớt chỗ ở cột ký nhận, trang in tự thu nhỏ phần còn lại)
                ws.Column(cotNoiDung).Width = Math.Max(ws.Column(cotNoiDung).Width, 34);
                int cotKy = TimCot(ws, dongTieuDe, Cot.DeTrong);
                if (cotKy > 0) ws.Column(cotKy).Width = Math.Min(ws.Column(cotKy).Width, 17);
            }

            // Cột ghi chú của mẫu hẹp: nới đủ để "Chuyển công tác" nằm gọn 1 dòng
            int cotGhiChu = TimCot(ws, dongTieuDe, Cot.GhiChu);
            if (cotGhiChu > 0 && dong.Any(d => d.GhiChu.Length > 0)) ws.Column(cotGhiChu).Width = Math.Max(ws.Column(cotGhiChu).Width, 16);

            long tong = dong.Sum(d => d.TienThuong);
            int soNguoi = dong.Select(d => (d.SoHieu, d.HoVaTen, d.DonVi)).Distinct().Count();
            string tongCong = $"Tổng cộng: {soNguoi:00} {Module_HeThong.Tu_dong_chi}"
                              + (dong.Count > soNguoi ? $" ({dong.Count:00} lượt khen thưởng)" : "") + "./.";
            DienSheet(ws, dau, dongTieuDe, dong.Count,
                TaoTieuDe(dong.Select(d => d.HinhThuc), dong.Select(d => d.NoiDung), tong, doiTuong),
                (cot, i) =>
                {
                    var d = dong[i];
                    return cot switch
                    {
                        Cot.HoTen => d.HoVaTen,
                        Cot.SoHieu => d.SoHieu,
                        Cot.NamSinh => int.TryParse(d.NamSinh, NumberStyles.None, CultureInfo.InvariantCulture, out int n) ? n : d.NamSinh,
                        Cot.QueQuan => d.QueQuan,
                        Cot.CapBac => d.CapBac,
                        Cot.ChucVu => d.ChucVu,
                        Cot.DonVi => d.DonVi,
                        Cot.TheLoai => d.HinhThuc,
                        Cot.NoiDung => d.NoiDung,
                        Cot.TienThuong => d.TienThuong,
                        Cot.GhiChu => d.GhiChu,
                        _ => ""
                    };
                },
                tongCong, tong, CacGiaTri(dong.Select(d => d.CanBoCapPhat)));
        }

        internal static void DungSheetTapThe(IXLWorksheet ws, ThongTinDau dau, IReadOnlyList<BienBanTapTheDTO> dong)
        {
            int dongTieuDe = TimDongTieuDe(ws);
            // Mẫu tập thể không có cột nội dung: khác nội dung thì chèn sau "Đơn vị tặng", hai cột chia đôi chỗ của cột đó
            int cotTang = TimCot(ws, dongTieuDe, Cot.DonViTang);
            if (CacGiaTri(dong.Select(d => d.NoiDung)).Count > 1 && TimCot(ws, dongTieuDe, Cot.NoiDung) == 0)
            {
                if (cotTang == 0) throw new InvalidOperationException($"Sheet '{ws.Name}' trong tệp mẫu thiếu cột \"Đơn vị tặng\".");
                double rong = ws.Column(cotTang).Width;
                ws.Column(cotTang).InsertColumnsAfter(1);
                ws.Column(cotTang).Width = Math.Round(rong * 0.38, 2);
                ws.Column(cotTang + 1).Width = rong - ws.Column(cotTang).Width;
                for (int r = dongTieuDe; !ws.Cell(r, 1).GetString().TrimStart().StartsWith("Tổng cộng", StringComparison.OrdinalIgnoreCase); r++)
                    ws.Cell(r, cotTang + 1).Style = ws.Cell(r, cotTang).Style;
                ws.Cell(dongTieuDe, cotTang + 1).Value = "Nội dung";
            }

            long tong = dong.Sum(d => d.TienThuong);
            var ten = CacGiaTri(dong.Select(d => d.TenTapThe));
            string doiTuong = ten.Count == 1 ? "tập thể " + ten[0] : "các tập thể";
            string tongCong = $"Tổng cộng: {ten.Count:00} tập thể" + (dong.Count > ten.Count ? $" ({dong.Count:00} lượt khen thưởng)" : "") + "./.";
            DienSheet(ws, dau, dongTieuDe, dong.Count,
                TaoTieuDe(dong.Select(d => d.HinhThuc), dong.Select(d => d.NoiDung), tong, doiTuong),
                (cot, i) =>
                {
                    var d = dong[i];
                    return cot switch
                    {
                        Cot.TenTapThe => d.TenTapThe,
                        Cot.DonViTang => d.DonViTang,
                        Cot.TheLoai => d.HinhThuc,
                        Cot.NoiDung => d.NoiDung,
                        Cot.TienThuong => d.TienThuong,
                        _ => ""
                    };
                },
                tongCong, tong, CacGiaTri(dong.Select(d => d.CanBoCapPhat)));
        }

        private static int TimDongTieuDe(IXLWorksheet ws) =>
            ws.Column(1).CellsUsed().FirstOrDefault(c => c.GetString().Trim() is "TT" or "STT")?.Address.RowNumber
            ?? throw new InvalidOperationException($"Sheet '{ws.Name}' trong tệp mẫu không có dòng tiêu đề bảng (ô \"STT\" ở cột A).");

        private static int SoCotBang(IXLWorksheet ws, int dongTieuDe)
        {
            int so = 1;
            while (!ws.Cell(dongTieuDe, so + 1).IsEmpty()) so++;
            return so;
        }

        // Số thứ tự cột đầu tiên thuộc loại cần tìm, 0 nếu không có
        private static int TimCot(IXLWorksheet ws, int dongTieuDe, Cot loai)
        {
            for (int c = 1, so = SoCotBang(ws, dongTieuDe); c <= so; c++)
                if (NhanBietCot(ws.Cell(dongTieuDe, c).GetString()) == loai) return c;
            return 0;
        }

        private static void NoiRong(IXLWorksheet ws, int dongTieuDe, double rong, params (Cot Loai, double Phan)[] chia)
        {
            foreach (var (loai, phan) in chia)
            {
                int c = TimCot(ws, dongTieuDe, loai);
                if (c > 0) ws.Column(c).Width += rong * phan;
            }
        }

        private static void DienSheet(IXLWorksheet ws, ThongTinDau dau, int dongTieuDe, int soDong, string tieuDe,
            Func<Cot, int, object> giaTri, string chuTongCong, long tongTien, IReadOnlyList<string> canBoCapPhat)
        {
            IXLCell DongBatDauBang(string chu) =>
                ws.Column(1).CellsUsed().FirstOrDefault(c => c.Address.RowNumber > dongTieuDe
                    && c.GetString().TrimStart().StartsWith(chu, StringComparison.OrdinalIgnoreCase))
                ?? throw new InvalidOperationException($"Sheet '{ws.Name}' trong tệp mẫu thiếu dòng \"{chu}\" ở cột A.");

            int soCot = SoCotBang(ws, dongTieuDe);
            int dongDau = dongTieuDe + 1, dongTong = DongBatDauBang("Tổng cộng").Address.RowNumber;
            if (dongTong <= dongDau) throw new InvalidOperationException($"Sheet '{ws.Name}' trong tệp mẫu phải có ít nhất 1 dòng ví dụ dưới tiêu đề bảng.");

            // ---- Bảng: giữ 1 dòng mẫu (chiều cao lấy theo dòng ví dụ cuối = chỗ ký nhận), nhân theo dữ liệu ----
            double caoToiThieu = ws.Row(dongTong - 1).Height;
            ws.AutoFilter.Clear();
            if (dongTong - 1 > dongDau) ws.Rows(dongDau + 1, dongTong - 1).Delete();
            if (soDong > 1) ws.Row(dongDau).InsertRowsBelow(soDong - 1);
            int dongCuoi = dongDau + soDong - 1;
            using var doChu = new BoDoChuBienBan();
            var cao = new double[soDong];
            Array.Fill(cao, caoToiThieu);
            int cotTien = 0;
            for (int c = 1; c <= soCot; c++)
            {
                Cot loai = NhanBietCot(ws.Cell(dongTieuDe, c).GetString());
                var mau = ws.Cell(dongDau, c);
                mau.Clear(XLClearOptions.Contents);
                var kieu = mau.Style;
                kieu.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                kieu.Border.OutsideBorder = XLBorderStyleValues.Thin;
                if (loai is Cot.SoThuTu or Cot.NamSinh) kieu.NumberFormat.NumberFormatId = 0;
                else if (loai == Cot.TienThuong) { kieu.NumberFormat.NumberFormatId = 3; kieu.Alignment.ShrinkToFit = true; cotTien = c; }
                else
                {
                    kieu.Alignment.WrapText = true;
                    if (loai == Cot.SoHieu) kieu.NumberFormat.Format = "@";   // giữ số 0 đầu khi người dùng sửa tay
                    if (loai == Cot.NoiDung) kieu.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                }
                var vung = ws.Range(dongDau, c, dongCuoi, c);
                vung.Style = mau.Style;
                double rong = ws.Column(c).Width, coChu = mau.Style.Font.FontSize;
                for (int i = 0; i < soDong; i++)
                {
                    object v = loai == Cot.SoThuTu ? i + 1 : giaTri(loai, i);
                    var o = ws.Cell(dongDau + i, c);
                    switch (v)
                    {
                        case int so: o.Value = so; break;
                        case long tien: o.Value = tien; break;
                        case string { Length: > 0 } chu:
                            o.Value = chu;
                            int soDongChu = doChu.XuongDong(chu, rong * 7.5, coChu, false).Count;
                            if (soDongChu > 1) cao[i] = Math.Max(cao[i], Math.Ceiling(soDongChu * coChu * 1.28 + 6));
                            break;
                    }
                }
            }
            var vien = ws.Range(dongTieuDe, 1, dongTieuDe, soCot).Style;
            vien.Border.OutsideBorder = XLBorderStyleValues.Thin;
            vien.Border.InsideBorder = XLBorderStyleValues.Thin;
            for (int i = 0; i < soDong; i++) ws.Row(dongDau + i).Height = Math.Min(409, cao[i]);

            // ---- Tổng cộng + ghi chú số tiền ----
            dongTong = dongCuoi + 1;
            ws.Cell(dongTong, 1).Value = chuTongCong;
            if (cotTien > 0)
            {
                string chuCot = ws.Column(cotTien).ColumnLetter();
                ws.Cell(dongTong, cotTien).FormulaA1 = $"SUM({chuCot}{dongDau}:{chuCot}{dongCuoi})";
                ws.Cell(dongTong, cotTien).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell(dongTong, cotTien).Style.Alignment.ShrinkToFit = true;
            }
            var oGhiChu = DongBatDauBang("Ghi chú");
            GhiGhiChuTien(oGhiChu, tongTien);
            int dongGhiChu = doChu.XuongDong(oGhiChu.GetString(), Enumerable.Range(1, soCot).Sum(c => ws.Column(c).Width) * 7 * 0.95,
                oGhiChu.Style.Font.FontSize, false).Count;
            if (dongGhiChu > 1)   // số tiền rất lớn: dòng bằng chữ xuống dòng thay vì bị cắt
            {
                oGhiChu.Style.Alignment.WrapText = true;
                oGhiChu.WorksheetRow().Height = Math.Max(oGhiChu.WorksheetRow().Height, dongGhiChu * 18 + 6);
            }

            GhiDauTrang(ws, dau, dongTieuDe);
            GhiTieuDe(ws, tieuDe, dongTieuDe, soCot, doChu);
            GhiChuKy(ws, dau, DongBatDauBang("CÁN BỘ").Address.RowNumber, soCot, canBoCapPhat.Count == 1 ? canBoCapPhat[0] : "");

            ChiaTrang(ws, dongTieuDe, dongCuoi, soCot);
            // ClosedXML làm mất chế độ xem Page Layout của mẫu khi lưu => đặt lại, mở ra ở đầu trang
            ws.SheetView.View = XLSheetViewOptions.PageLayout;
            ws.SheetView.TopLeftCellAddress = ws.Cell("A1").Address;
            ws.SelectedRanges.RemoveAll();   // mẫu còn lưu vùng đang chọn lúc người soạn bấm Lưu
            ws.Cell("A1").SetActive().Select();
        }

        /// <summary>
        /// A4 ngang, vừa bề rộng trang, lặp tiêu đề bảng; tự đặt ngắt trang để phần "Tổng cộng + chữ ký" luôn nằm cùng nhau
        /// và đi kèm ít nhất dòng cuối của bảng. (Dùng tỷ lệ cố định: chế độ "vừa N trang" của Excel bỏ qua ngắt trang thủ công.)
        /// </summary>
        private static void ChiaTrang(IXLWorksheet ws, int dongTieuDe, int dongCuoi, int soCot)
        {
            var trang = ws.PageSetup;
            trang.PaperSize = XLPaperSize.A4Paper;
            trang.PageOrientation = XLPageOrientation.Landscape;
            trang.PrintAreas.Clear();
            trang.SetRowsToRepeatAtTop(dongTieuDe, dongTieuDe);
            double rongBang = Enumerable.Range(1, soCot).Sum(c => ws.Column(c).Width) * DiemMotDonViCot;
            double rongIn = 841.89 - (trang.Margins.Left + trang.Margins.Right) * 72;
            int tyLe = (int)Math.Clamp(Math.Floor(rongIn / rongBang * 100), 10, 100);
            trang.Scale = tyLe;
            // Excel dựng dòng cao hơn khai báo vài phần trăm => chừa dư
            double caoIn = (595.28 - (trang.Margins.Top + trang.Margins.Bottom) * 72) * 100 / tyLe / 1.07;
            double Cao(int tu, int den) => Enumerable.Range(tu, Math.Max(0, den - tu + 1)).Sum(r => ws.Row(r).Height);
            double duoiBang = Cao(dongCuoi + 1, ws.LastRowUsed(XLCellsUsedOptions.Contents)!.RowNumber());
            double daDung = Cao(1, dongTieuDe);
            var ngat = new List<int>();
            for (int r = dongTieuDe + 1; r <= dongCuoi; r++)
            {
                double cao = ws.Row(r).Height, can = r == dongCuoi ? cao + duoiBang : cao;
                if (daDung + can > caoIn && r > dongTieuDe + 1)
                {
                    ngat.Add(r - 1);
                    daDung = ws.Row(dongTieuDe).Height;
                }
                daDung += cao;
            }
            if (daDung + duoiBang > caoIn) ngat.Add(dongCuoi);
            // Excel không mở được sheet có quá nhiều ngắt trang thủ công => bảng rất dài để Excel tự ngắt, chỉ giữ ngắt cuối
            if (ngat.Count > NgatTrangToiDa) ngat.RemoveRange(0, ngat.Count - 1);
            foreach (int r in ngat) trang.AddHorizontalPageBreak(r);
        }

        private static IXLRichString Them(IXLRichText rt, string chu, double co, bool dam, bool nghieng = false) =>
            rt.AddText(chu).SetFontName(Module_HeThong.Font_Times_New_Roman).SetFontSize(co).SetBold(dam).SetItalic(nghieng)
              .SetUnderline(XLFontUnderlineValues.None).SetFontColor(XLColor.Black);

        // "Ghi chú: Tổng số tiền cấp phát là 700.000 đ (Bằng chữ: ...)./."
        private static void GhiGhiChuTien(IXLCell o, long tien)
        {
            double co = o.Style.Font.FontSize;
            o.Value = "";
            var rt = o.GetRichText();
            rt.ClearText();
            Them(rt, "Ghi chú: ", co, true, true);
            if (tien <= 0) { Them(rt, "Không kèm tiền thưởng./.", co, false, true); return; }
            Them(rt, "Tổng số tiền cấp phát là ", co, false, true);
            Them(rt, DinhDangTien(tien), co, true, true);
            Them(rt, $" đ (Bằng chữ: {TienBangChu(tien)})./.", co, false, true);
        }

        // Góc trái: cơ quan chủ quản + cơ quan ban hành (đậm, gạch chân đoạn giữa). Bên phải: địa danh, ngày tháng
        private static void GhiDauTrang(IXLWorksheet ws, ThongTinDau d, int dongTieuDe)
        {
            // Ô tên cơ quan: ô chữ đầu tiên ở cột A phía trên "DANH SÁCH" / "Về việc" (không phụ thuộc mẫu có dòng trống đầu trang hay không)
            var a = ws.Column(1).CellsUsed().FirstOrDefault(c => c.Address.RowNumber < dongTieuDe && c.GetString().Trim().Length > 0);
            if (a == null || Gon(a.GetString()).StartsWith("DANH SÁCH", StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException($"Sheet '{ws.Name}' trong tệp mẫu thiếu ô tên cơ quan ở góc trên bên trái.");
            a.Value = "";
            a.Style.Font.Underline = XLFontUnderlineValues.None;
            var rt = a.GetRichText();
            rt.ClearText();
            if (d.ChuQuan.Length > 0) Them(rt, d.ChuQuan, 13, false);
            if (d.BanHanh.Length > 0)
            {
                string noi = d.ChuQuan.Length > 0 ? "\n" : "";
                var (batDau, doDai) = Module_XuatPhanLoai.ViTriGachChan(d.BanHanh.Length);
                if (batDau > 0 || noi.Length > 0) Them(rt, noi + d.BanHanh.Substring(0, batDau), 13, true);
                Them(rt, d.BanHanh.Substring(batDau, doDai), 13, true).SetUnderline(XLFontUnderlineValues.Single);
                if (batDau + doDai < d.BanHanh.Length) Them(rt, d.BanHanh.Substring(batDau + doDai), 13, true);
            }
            int soDong = d.ChuQuan.Split('\n', StringSplitOptions.RemoveEmptyEntries).Length + 1;
            int dongDauO = a.Address.RowNumber, dongCuoiO = a.MergedRange()?.RangeAddress.LastAddress.RowNumber ?? dongDauO;
            double thieu = soDong * 17.5 - Enumerable.Range(dongDauO, dongCuoiO - dongDauO + 1).Sum(r => ws.Row(r).Height);
            if (thieu > 0) ws.Row(dongCuoiO).Height += thieu;

            var oNgay = ws.CellsUsed(c => c.Address.RowNumber < dongTieuDe && c.GetString().Contains("ngày", StringComparison.OrdinalIgnoreCase)
                                          && c.GetString().Contains("năm", StringComparison.OrdinalIgnoreCase)
                                          && c.Address.ColumnNumber > 1).FirstOrDefault();
            if (oNgay != null)
            {
                const string trong = "          ";   // chừa chỗ ghi tay
                oNgay.Value = $"{(d.DiaDiem.Length > 0 ? d.DiaDiem : "............")}, ngày{trong}tháng {(d.Thang.Length > 0 ? d.Thang : trong)} năm {d.Nam}";
            }
        }

        // Tiêu đề: tự ngắt dòng cho các dòng dài gần bằng nhau; từ 2 dòng trở lên thì gạch chân đoạn giữa dòng cuối như mẫu
        private static void GhiTieuDe(IXLWorksheet ws, string tieuDe, int dongTieuDe, int soCot, BoDoChuBienBan doChu)
        {
            var o = ws.Column(1).CellsUsed().FirstOrDefault(c => c.Address.RowNumber < dongTieuDe
                        && c.GetString().TrimStart().StartsWith("Về việc", StringComparison.OrdinalIgnoreCase))
                    ?? throw new InvalidOperationException($"Sheet '{ws.Name}' trong tệp mẫu thiếu dòng tiêu đề \"Về việc ...\".");
            double co = 14, rongToiDa = Enumerable.Range(1, soCot).Sum(c => ws.Column(c).Width) * 7 * 0.82;
            var dong = doChu.XuongDong(tieuDe, rongToiDa, co, true);
            // Thu hẹp dần khi số dòng chưa đổi => không còn dòng cuối cụt ngủn
            for (double r = rongToiDa * 0.96; dong.Count > 1 && r > rongToiDa * 0.45; r -= rongToiDa * 0.04)
            {
                var thu = doChu.XuongDong(tieuDe, r, co, true);
                if (thu.Count > dong.Count) break;
                dong = thu;
            }
            string cuoi = dong[^1];
            var tu = cuoi.Split(' ');
            int boDau = tu.Length / 4, soTu = Math.Max(1, tu.Length - 2 * boDau);
            string truocGach = string.Concat(tu.Take(boDau).Select(x => x + " "));
            string gach = string.Join(' ', tu.Skip(boDau).Take(soTu));
            if (dong.Count == 1) { truocGach = cuoi; gach = ""; }
            string sauGach = cuoi.Substring(truocGach.Length + gach.Length);

            o.Value = "";
            var rt = o.GetRichText();
            rt.ClearText();
            string dau = string.Concat(dong.Take(dong.Count - 1).Select(x => x + "\n")) + truocGach;
            if (dau.Length > 0) Them(rt, dau, co, true);
            if (gach.Length > 0) Them(rt, gach, co, true).SetUnderline(XLFontUnderlineValues.Single);
            if (sauGach.Length > 0) Them(rt, sauGach, co, true);
            o.Style.Alignment.WrapText = true;
            o.WorksheetRow().Height = Math.Max(24, dong.Count * 19 + 5);
        }

        private static void GhiChuKy(IXLWorksheet ws, ThongTinDau d, int dongKy, int soCot, string canBoCapPhat)
        {
            // Ô chức vụ người ký: ô có chữ đầu tiên bên phải "CÁN BỘ CẤP PHÁT"
            var oChucVu = ws.Row(dongKy).CellsUsed().FirstOrDefault(c => c.Address.ColumnNumber > 1)
                ?? throw new InvalidOperationException($"Sheet '{ws.Name}' trong tệp mẫu thiếu ô chức vụ người ký.");
            int cot = oChucVu.Address.ColumnNumber;
            int dongTen = ws.LastRowUsed(XLCellsUsedOptions.Contents)!.RowNumber();
            if (dongTen <= dongKy + 1) throw new InvalidOperationException($"Sheet '{ws.Name}' trong tệp mẫu thiếu dòng họ tên dưới phần ký.");

            oChucVu.Value = d.ChucVuKy[0];
            if (d.ChucVuKy.Length > 1)
            {
                var vung = ws.Range(dongKy + 1, cot, dongKy + 1, soCot);
                vung.Merge();
                vung.Style = oChucVu.Style;
                ws.Cell(dongKy + 1, cot).Value = d.ChucVuKy[1];
            }
            ws.Cell(dongTen, 1).Value = canBoCapPhat;
            ws.Cell(dongTen, cot).Value = d.NguoiKy;
        }

        /// <summary>Ngắt dòng một đoạn chữ Times New Roman theo bề rộng (điểm ảnh ở 96 DPI) để tính chiều cao dòng Excel.</summary>
        private sealed class BoDoChuBienBan : IDisposable
        {
            private readonly Bitmap _anh = new(1, 1);
            private readonly Graphics _g;
            private readonly Dictionary<(double, bool), System.Drawing.Font> _phong = new();
            private readonly Dictionary<(string, double, double, bool), List<string>> _daNgat = new();
            // Hàng vạn ô nhưng số TỪ khác nhau ít hơn nhiều: đo mỗi từ 1 lần rồi cộng lại (đo cả dòng bằng GDI là điểm nghẽn)
            private readonly Dictionary<(string, double, bool), float> _rongTu = new();

            public BoDoChuBienBan() => _g = Graphics.FromImage(_anh);

            public List<string> XuongDong(string chu, double rong, double coChu, bool dam)
            {
                if (_daNgat.TryGetValue((chu, rong, coChu, dam), out var kq)) return kq;
                if (!_phong.TryGetValue((coChu, dam), out var phong))
                    _phong[(coChu, dam)] = phong = new System.Drawing.Font(Module_HeThong.Font_Times_New_Roman, (float)(coChu * 96 / 72),
                        dam ? System.Drawing.FontStyle.Bold : System.Drawing.FontStyle.Regular, GraphicsUnit.Pixel);
                kq = new List<string>();
                foreach (string doan in chu.Replace("\r", "").Split('\n'))
                {
                    float Rong(string tu)
                    {
                        if (!_rongTu.TryGetValue((tu, coChu, dam), out float r))
                            _rongTu[(tu, coChu, dam)] = r = _g.MeasureString(tu, phong, int.MaxValue, StringFormat.GenericTypographic).Width;
                        return r;
                    }
                    double khoangCach = Rong("a a") - Rong("aa") + coChu * 0.33;
                    var dong = new StringBuilder();
                    double daRong = 0;
                    foreach (string tu in doan.Split(' ', StringSplitOptions.RemoveEmptyEntries))
                    {
                        double them = Rong(tu);
                        if (dong.Length > 0 && daRong + khoangCach + them > rong)
                        {
                            kq.Add(dong.ToString());
                            dong.Clear();
                            daRong = 0;
                        }
                        if (dong.Length > 0) { dong.Append(' '); daRong += khoangCach; }
                        dong.Append(tu);
                        daRong += them;
                    }
                    kq.Add(dong.ToString());
                }
                return _daNgat[(chu, rong, coChu, dam)] = kq;
            }

            public void Dispose()
            {
                foreach (var f in _phong.Values) f.Dispose();
                _g.Dispose();
                _anh.Dispose();
            }
        }
        #endregion
    }

    /// <summary>Phần giao diện dùng chung của nút "Xuất danh sách cấp phát" ở Form4_01_KhenThuong_CaNhan và Form4_02_KhenThuong_TapThe.</summary>
    internal static class Module_XuatBienBanGiaoDien
    {
        /// <summary>Hộp thoại lưu: gợi ý sẵn tên tệp, mở ở thư mục xuất đã chọn ở Trang chủ. null = người dùng bỏ qua.</summary>
        public static string? ChonTepLuu(IWin32Window cha, string loai)
        {
            string thuMuc = "";
            int soThuTu = 1;
            try
            {
                thuMuc = Module_XuatBienBan.DocThuMucXuat();
                if (thuMuc.Length > 0) soThuTu = Module_XuatPhieu.DemTepExcel(thuMuc) + 1;
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine("[BienBan] Đọc thư mục xuất: " + ex.Message); }
            using var hop = new SaveFileDialog
            {
                Title = "Chọn nơi lưu danh sách cấp phát",
                Filter = Module_HeThong.BoLoc_Excel,
                DefaultExt = "xlsx",
                AddExtension = true,
                OverwritePrompt = true,
                InitialDirectory = thuMuc,
                FileName = Module_XuatBienBan.TenTepXuat(loai.ToUpper(CultureInfo.GetCultureInfo("vi-VN")), soThuTu, DateTime.Now)
            };
            return hop.ShowDialog(cha) == DialogResult.OK ? hop.FileName : null;
        }

        /// <summary>Ghi nhật ký (kèm các điểm cần lưu ý) rồi mở thư mục, chọn sẵn tệp vừa xuất - không mở tệp, không hiện hộp báo.</summary>
        public static void HoanTat(Module_XuatBienBan.KetQua kq, string loai)
        {
            Module_NhatKy.GhiNhatKy(Module_TaiKhoan.TenTaiKhoan_RAM, $"Xuất danh sách cấp phát khen thưởng {loai}",
                $"{kq.SoDong} dòng | Tệp: {Path.GetFileName(kq.FilePath)}" + string.Concat(kq.LuuY.Select(x => " | Lưu ý: " + x)));
            Module_ThongBao.ThanhCong($"Đã xuất \"{Path.GetFileName(kq.FilePath)}\".");
            try { Module_XuatNhapDuLieuThiDua.MoVaChonTepTrongExplorer(kq.FilePath); }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine("[BienBan] Mở thư mục: " + ex.Message); }
        }
    }
}
