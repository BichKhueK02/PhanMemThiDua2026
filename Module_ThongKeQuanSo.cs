// TÓM TẮT MODULE Module_ThongKeQuanSo (tự sinh bằng công cụ quét Roslyn E:\25. TomTatModule, không sửa tay, chạy lại công cụ để cập nhật)
// Khai báo: DongQuanSo (record), AnhQuanSo (class), Module_ThongKeQuanSo (static class)
// Được dùng ở 5 tệp: 2 form, 3 module.
//    Các form gọi: Form1_6_HeThong_TrangChu, Form6_8_CaiDat_TyLeQuyDinhE29
//    Các module gọi: Module_CheDoDoiTuong, Module_ChiHuy, Module_TyLeBang2
//
// 1. Lớp AnhQuanSo được dùng ở 3 tệp:
//    - Form1_6_HeThong_TrangChu, trong hàm: Bang2_Async, QuetVaTinhBang1, _anhQuanSo
//    - Form6_8_CaiDat_TyLeQuyDinhE29, trong hàm: NapCachTinhAsync
//    - Module_TyLeBang2, trong hàm: Hien
//
// 2. Thuộc tính AnhQuanSo.CheDo được dùng ở 1 tệp:
//    - Form1_6_HeThong_TrangChu, trong hàm: Bang2_Async, NapMucXemTep
//
// 3. Thuộc tính AnhQuanSo.DonVi được dùng ở 3 tệp:
//    - Form1_6_HeThong_TrangChu, trong hàm: Bang2_Async, QuetVaTinhBang1
//    - Form6_8_CaiDat_TyLeQuyDinhE29, trong hàm: NapCachTinhAsync
//    - Module_TyLeBang2, trong hàm: Hien
//
// 4. Thuộc tính AnhQuanSo.PhanLoaiLa được dùng ở 1 tệp:
//    - Form1_6_HeThong_TrangChu, trong hàm: QuetVaTinhBang1
//
// 5. Hàm AnhQuanSo.QuanSoTheoDonVi được gọi ở 1 tệp:
//    - Module_ChiHuy, trong hàm: DemQuanSoTheoDonVi
//
// 6. Thuộc tính AnhQuanSo.SoDonViHong được dùng ở 1 tệp:
//    - Form1_6_HeThong_TrangChu, trong hàm: QuetVaTinhBang1
//
// 7. Thuộc tính AnhQuanSo.SoKhongDonVi được dùng ở 1 tệp:
//    - Form1_6_HeThong_TrangChu, trong hàm: QuetVaTinhBang1
//
// 8. Thuộc tính AnhQuanSo.SoPhanLoaiHong được dùng ở 1 tệp:
//    - Form1_6_HeThong_TrangChu, trong hàm: QuetVaTinhBang1
//
// 9. Thuộc tính AnhQuanSo.Tong được dùng ở 3 tệp:
//    - Form1_6_HeThong_TrangChu, trong hàm: Bang2_Async, NapMucXemTep
//    - Form6_8_CaiDat_TyLeQuyDinhE29, trong hàm: NapCachTinhAsync
//    - Module_TyLeBang2, trong hàm: Hien
//
// 10. Lớp DongQuanSo được dùng ở 2 tệp:
//    - Form1_6_HeThong_TrangChu, trong hàm: Bang2_Async, NapMucXemTep, QuetVaTinhBang1
//    - Module_TyLeBang2, trong hàm: Hien
//
// 11. Thuộc tính DongQuanSo.DonVi được dùng ở 1 tệp:
//    - Form1_6_HeThong_TrangChu, trong hàm: QuetVaTinhBang1
//
// 12. Thuộc tính DongQuanSo.KhongPL được dùng ở 3 tệp:
//    - Form1_6_HeThong_TrangChu, trong hàm: Bang2_Async, NapMucXemTep
//    - Form6_8_CaiDat_TyLeQuyDinhE29, trong hàm: NapCachTinhAsync
//    - Module_TyLeBang2, trong hàm: Hien
//
// 13. Thuộc tính DongQuanSo.Loai1 được dùng ở 2 tệp:
//    - Form1_6_HeThong_TrangChu, trong hàm: Bang2_Async
//    - Module_TyLeBang2, trong hàm: Hien
//
// 14. Thuộc tính DongQuanSo.Loai2 được dùng ở 2 tệp:
//    - Form1_6_HeThong_TrangChu, trong hàm: Bang2_Async
//    - Module_TyLeBang2, trong hàm: Hien
//
// 15. Thuộc tính DongQuanSo.Loai3 được dùng ở 2 tệp:
//    - Form1_6_HeThong_TrangChu, trong hàm: Bang2_Async
//    - Module_TyLeBang2, trong hàm: Hien
//
// 16. Thuộc tính DongQuanSo.Loai4 được dùng ở 3 tệp:
//    - Form1_6_HeThong_TrangChu, trong hàm: Bang2_Async, NapMucXemTep
//    - Form6_8_CaiDat_TyLeQuyDinhE29, trong hàm: NapCachTinhAsync
//    - Module_TyLeBang2, trong hàm: Hien
//
// 17. Thuộc tính DongQuanSo.TongQS được dùng ở 3 tệp:
//    - Form1_6_HeThong_TrangChu, trong hàm: Bang2_Async, QuetVaTinhBang1
//    - Form6_8_CaiDat_TyLeQuyDinhE29, trong hàm: NapCachTinhAsync
//    - Module_TyLeBang2, trong hàm: Hien
//
// 18. Hàm Lay được gọi ở 4 tệp:
//    - Form1_6_HeThong_TrangChu, trong hàm: Bang2_Async, QuetVaTinhBang1
//    - Form6_8_CaiDat_TyLeQuyDinhE29, trong hàm: NapCachTinhAsync
//    - Module_ChiHuy, trong hàm: DemQuanSoTheoDonVi
//    - Module_TyLeBang2, trong hàm: Hien
//
// 19. Hàm TaoBang1 được gọi ở 1 tệp:
//    - Form1_6_HeThong_TrangChu, trong hàm: QuetVaTinhBang1
//
// 20. Hằng TenDongTong được dùng ở 1 tệp:
//    - Module_TyLeBang2, trong hàm: Hien
//
// 21. Hàm XoaBoDem được gọi ở 1 tệp:
//    - Module_CheDoDoiTuong, trong hàm: XoaBoDemDamBao
// HẾT TÓM TẮT MODULE Module_ThongKeQuanSo
using System.Data;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Data.Sqlite;
namespace PhanMemThiDua2026
{
    /// <summary>Số người của MỘT đơn vị (hoặc dòng tổng) theo 5 nhóm phân loại. Loai2 là Loại 2 THUẦN (không gồm Loại 1).</summary>
    internal sealed record DongQuanSo(string DonVi, int TongQS, int Loai1, int Loai2, int Loai3, int Loai4, int KhongPL);

    /// <summary>
    /// Ảnh chụp quân số của MỘT chế độ (CBCS / Tân binh / Học viên), đếm hoàn toàn trên RAM từ bảng DanhSach_*.
    /// Bất biến => nhiều nơi/luồng dùng chung một đối tượng an toàn.
    /// </summary>
    internal sealed class AnhQuanSo
    {
        public CheDoDoiTuong CheDo { get; }
        /// <summary>Các đơn vị có ít nhất 1 người, theo thứ tự gặp trong danh sách (tên nguyên văn đã giải mã).</summary>
        public IReadOnlyList<DongQuanSo> DonVi { get; }
        /// <summary>Tổng của mọi đơn vị (KHÔNG gồm người thiếu đơn vị / ô đơn vị hỏng).</summary>
        public DongQuanSo Tong { get; }
        /// <summary>Số dòng DanhSach có ô Đơn vị trống => không nằm trong bảng.</summary>
        public int SoKhongDonVi { get; }
        /// <summary>Số dòng có ô Đơn vị là bản mã không giải được => không nằm trong bảng.</summary>
        public int SoDonViHong { get; }
        /// <summary>Số dòng có ô Phân loại là bản mã không giải được (đã tính vào Không PL).</summary>
        public int SoPhanLoaiHong { get; }
        /// <summary>Các giá trị Phân loại lạ (không phải Loại 1..4, không trống) và số lần gặp — đã tính vào Không PL.</summary>
        public IReadOnlyDictionary<string, int> PhanLoaiLa { get; }
        private readonly Dictionary<string, DongQuanSo> _theoTen;

        internal AnhQuanSo(CheDoDoiTuong cheDo, List<DongQuanSo> donVi, int khongDonVi, int dvHong, int plHong, Dictionary<string, int> phanLoaiLa)
        {
            CheDo = cheDo;
            DonVi = donVi.AsReadOnly();
            _theoTen = new Dictionary<string, DongQuanSo>(Module_DonVi.SoSanhBang);
            int q = 0, a = 0, b = 0, c = 0, d = 0, k = 0;
            foreach (var r in donVi)
            {
                _theoTen[r.DonVi] = r;
                q += r.TongQS; a += r.Loai1; b += r.Loai2; c += r.Loai3; d += r.Loai4; k += r.KhongPL;
            }
            Tong = new DongQuanSo(Module_ThongKeQuanSo.TenDongTong, q, a, b, c, d, k);
            SoKhongDonVi = khongDonVi;
            SoDonViHong = dvHong;
            SoPhanLoaiHong = plHong;
            PhanLoaiLa = phanLoaiLa;
        }

        /// <summary>Quân số từng đơn vị (thay cho đếm riêng ở Module_ChiHuy).</summary>
        public Dictionary<string, int> QuanSoTheoDonVi()
        {
            var d = new Dictionary<string, int>(Module_DonVi.SoSanhBang);
            foreach (var r in DonVi) d[r.DonVi] = r.TongQS;
            return d;
        }

        /// <summary>Danh sách đơn vị sắp theo thứ tự ưu tiên đã khai báo, đơn vị chưa khai báo nối sau theo thứ tự gặp.</summary>
        public List<DongQuanSo> SapTheoUuTien(IEnumerable<string>? uuTien)
        {
            var kq = new List<DongQuanSo>(DonVi.Count);
            var daCo = new HashSet<string>(Module_DonVi.SoSanhBang);
            if (uuTien != null)
                foreach (var t in uuTien)
                {
                    string ten = (t ?? "").Trim();
                    if (ten.Length == 0 || !daCo.Add(ten)) continue;
                    if (_theoTen.TryGetValue(ten, out var r)) kq.Add(r);
                }
            foreach (var r in DonVi)
                if (daCo.Add(r.DonVi)) kq.Add(r);
            return kq;
        }
    }

    /// <summary>
    /// NGUỒN DÙNG CHUNG cho quân số theo đơn vị + phân loại (Bảng 1 Trang chủ, Bảng 2, quân số Ban chỉ huy...).
    ///  • Đếm hoàn toàn trên RAM, KHÔNG ghi gì vào CSDL (bảng QuanSoThiDuaD2_* đã ngừng dùng).
    ///  • MỖI LẦN HỎI đều đọc lại 2 cột thô DonVi, PhanLoai (chưa giải mã) và băm SHA-256 => số liệu luôn đúng CSDL ngay lúc hỏi,
    ///    không phụ thuộc form ghi có báo thay đổi hay không, không dựa vào giờ ghi tệp.
    ///  • Nội dung trùng lần trước (cùng tệp, cùng chế độ) thì dùng lại kết quả đếm, bỏ qua phần tốn kém là giải mã.
    /// </summary>
    internal static class Module_ThongKeQuanSo
    {
        public const string TenDongTong = "Tổng cộng";
        private sealed record MucDem(byte[] VanTay, AnhQuanSo Anh);
        private static readonly Lock _khoa = new();
        private static readonly Dictionary<(string, CheDoDoiTuong), MucDem> _dem = new();

        /// <summary>Ảnh chụp quân số đúng với CSDL lúc gọi. Mở kết nối chỉ đọc riêng. Chạy được ở luồng nền.</summary>
        public static AnhQuanSo Lay(string csdl2Path, CheDoDoiTuong cheDo)
        {
            using var conn = Module_KetNoiCSDL.MoKetNoi(csdl2Path, chiDoc: true);
            return Lay(conn, csdl2Path, cheDo);
        }

        /// <summary>Như <see cref="Lay(string, CheDoDoiTuong)"/> nhưng dùng kết nối đã mở sẵn tới csdl2Path (chỉ đọc là đủ).</summary>
        public static AnhQuanSo Lay(SqliteConnection conn, string csdl2Path, CheDoDoiTuong cheDo)
        {
            var (donVi, phanLoai, vanTay) = DocTho(conn, cheDo);
            var khoa = (csdl2Path, cheDo);
            lock (_khoa)
                if (_dem.TryGetValue(khoa, out var m) && m.VanTay.AsSpan().SequenceEqual(vanTay)) return m.Anh;
            var anh = Dem(cheDo, donVi, phanLoai);
            lock (_khoa) _dem[khoa] = new MucDem(vanTay, anh);
            return anh;
        }

        /// <summary>Bỏ mọi ảnh chụp — gọi cùng Module_CheDoDoiTuong.XoaBoDemDamBao (khôi phục / chuyển giao ghi đè tệp CSDL).</summary>
        public static void XoaBoDem()
        {
            lock (_khoa) _dem.Clear();
        }

        /// <summary>Đọc 2 cột thô (một câu SELECT, không giải mã) + vân tay SHA-256 của toàn bộ nội dung theo đúng thứ tự dòng.</summary>
        private static (List<string?> DonVi, List<string?> PhanLoai, byte[] VanTay) DocTho(SqliteConnection conn, CheDoDoiTuong cheDo)
        {
            var dv = new List<string?>();
            var pl = new List<string?>();
            using var bam = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
            var dau = new byte[5];
            void Them(string? s)
            {
                // Mỗi ô: 1 byte loại (NULL / có giá trị) + 4 byte độ dài + nội dung UTF-16 => không thể ghép nhầm 2 ô liền nhau
                dau[0] = s == null ? (byte)0 : (byte)1;
                BitConverter.TryWriteBytes(dau.AsSpan(1), s?.Length ?? 0);
                bam.AppendData(dau);
                if (!string.IsNullOrEmpty(s)) bam.AppendData(MemoryMarshal.AsBytes(s.AsSpan()));
            }
            using var cmd = conn.CreateCommand();
            cmd.CommandText = $"SELECT DonVi, PhanLoai FROM \"{Module_CheDoDoiTuong.DanhSach(cheDo)}\"";
            using var rd = cmd.ExecuteReader();
            while (rd.Read())
            {
                string? a = rd.IsDBNull(0) ? null : Convert.ToString(rd.GetValue(0));
                string? b = rd.IsDBNull(1) ? null : Convert.ToString(rd.GetValue(1));
                dv.Add(a); pl.Add(b);
                Them(a); Them(b);
            }
            return (dv, pl, bam.GetHashAndReset());
        }

        /// <summary>Đếm 1 lượt; mỗi bản mã khác nhau giải đúng 1 lần.</summary>
        private static AnhQuanSo Dem(CheDoDoiTuong cheDo, List<string?> dsDonVi, List<string?> dsPhanLoai)
        {
            var thuTu = new List<string>();
            var dem = new Dictionary<string, int[]>(Module_DonVi.SoSanhBang);   // [Tong, L1, L2, L3, L4, KPL]
            var giaiMa = new Dictionary<string, string?>(StringComparer.Ordinal);
            var phanLoaiLa = new Dictionary<string, int>(StringComparer.Ordinal);
            int khongDonVi = 0, dvHong = 0, plHong = 0;
            for (int i = 0; i < dsDonVi.Count; i++)
            {
                string? donVi = GiaiMa(dsDonVi[i], giaiMa);
                if (donVi == null) { dvHong++; continue; }
                if (donVi.Length == 0) { khongDonVi++; continue; }
                if (!dem.TryGetValue(donVi, out var o))
                {
                    dem[donVi] = o = new int[6];
                    thuTu.Add(donVi);
                }
                o[0]++;
                string? pl = GiaiMa(dsPhanLoai[i], giaiMa);
                if (pl == null) plHong++;
                int nhom = NhomPhanLoai(pl);
                if (nhom == 5 && !string.IsNullOrEmpty(pl))
                    phanLoaiLa[pl] = phanLoaiLa.GetValueOrDefault(pl) + 1;
                o[nhom]++;
            }

            var ds = new List<DongQuanSo>(thuTu.Count);
            foreach (var ten in thuTu)
            {
                var o = dem[ten];
                ds.Add(new DongQuanSo(ten, o[0], o[1], o[2], o[3], o[4], o[5]));
            }
            return new AnhQuanSo(cheDo, ds, khongDonVi, dvHong, plHong, phanLoaiLa);
        }

        /// <summary>
        /// "" nếu ô trống; null nếu ô là bản mã không giải được; còn lại là chuỗi đã giải mã (đã Trim).
        /// Ô không mang tiền tố bản mã: thử giải (dữ liệu v1 cũ), không được thì coi là văn bản thường.
        /// </summary>
        private static string? GiaiMa(string? s, Dictionary<string, string?> daGiai)
        {
            if (string.IsNullOrEmpty(s)) return "";
            if (daGiai.TryGetValue(s, out var kq)) return kq;
            string t = s.Trim();
            if (t.Length == 0) kq = "";
            else
            {
                string g = Module_BaoMatAES.GiaiMa(t);
                if (!string.IsNullOrEmpty(g)) kq = g.Trim();
                else kq = Module_BaoMatAES.LaChuoiMa(t) ? null : t;
            }
            daGiai[s] = kq;
            return kq;
        }

        /// <summary>1..4 = Loại 1..4; 5 = Không PL (trống, hỏng, hoặc giá trị lạ). Không phân biệt hoa/thường, chấp nhận "Loai N".</summary>
        internal static int NhomPhanLoai(string? pl)
        {
            if (string.IsNullOrWhiteSpace(pl)) return 5;
            string s = pl.Trim();
            if (!s.IsNormalized(NormalizationForm.FormC)) s = s.Normalize(NormalizationForm.FormC);
            if (s.Length != 6) return 5;
            char so = s[5];
            if (so < '1' || so > '4') return 5;
            string dau = s.Substring(0, 5);
            return dau.Equals("Loại ", StringComparison.OrdinalIgnoreCase) || dau.Equals("Loai ", StringComparison.OrdinalIgnoreCase)
                ? so - '0' : 5;
        }

        /// <summary>
        /// Dựng DataTable Bảng 1 (cột như cũ: DonVi, TongQS, Loai_1..4, Khong_PL, PhanTram...) + dòng "Tổng cộng" từ ảnh chụp.
        /// % Loại 1 = L1/(L1+L2); % Loại 2 = (L1+L2)/Tổng; % Loại 3/4/Không PL = số đó/Tổng.
        /// </summary>
        public static DataTable TaoBang1(AnhQuanSo anh, IEnumerable<string>? uuTien)
        {
            static string Pt(int tu, int mau) => mau > 0 ? Math.Round(tu * 100.0 / mau, 2).ToString() : "0";
            var dt = new DataTable();
            dt.Columns.Add("DonVi", typeof(string));
            dt.Columns.Add("TongQS", typeof(int));
            dt.Columns.Add("Loai_1", typeof(int));
            dt.Columns.Add("Loai_2", typeof(int));
            dt.Columns.Add("Loai_3", typeof(int));
            dt.Columns.Add("Loai_4", typeof(int));
            dt.Columns.Add("Khong_PL", typeof(int));
            dt.Columns.Add("PhanTramLoai_1", typeof(string));
            dt.Columns.Add("PhanTramLoai_2", typeof(string));
            dt.Columns.Add("PhanTramLoai_3", typeof(string));
            dt.Columns.Add("PhanTramLoai_4", typeof(string));
            dt.Columns.Add("PhanTramKhong_PL", typeof(string));
            void Them(DongQuanSo r) => dt.Rows.Add(r.DonVi, r.TongQS, r.Loai1, r.Loai2, r.Loai3, r.Loai4, r.KhongPL,
                Pt(r.Loai1, r.Loai1 + r.Loai2), Pt(r.Loai1 + r.Loai2, r.TongQS),
                Pt(r.Loai3, r.TongQS), Pt(r.Loai4, r.TongQS), Pt(r.KhongPL, r.TongQS));
            dt.BeginLoadData();
            foreach (var r in anh.SapTheoUuTien(uuTien)) Them(r);
            if (anh.DonVi.Count > 0) Them(anh.Tong);
            dt.EndLoadData();
            return dt;
        }
    }
}
