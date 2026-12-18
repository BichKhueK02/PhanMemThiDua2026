// TÓM TẮT MODULE Module_SoHieuKhiNhap (tự sinh bằng công cụ quét Roslyn E:\25. TomTatModule, không sửa tay, chạy lại công cụ để cập nhật)
// Khai báo: CachNapExcel (enum), Module_SoHieuKhiNhap (partial static class)
// Được dùng ở 3 tệp: 1 form, 2 module.
//    Các form gọi: Form2_2_PhanLoai_DanhSach
//    Các module gọi: Module_BaNhat, Module_XuatNhapDuLieuThiDua
//
// 1. Kiểu enum CachNapExcel được dùng ở 2 tệp:
//    - Form2_2_PhanLoai_DanhSach, trong hàm: ChayNhapDuLieuTuFileExcelAsync
//    - Module_XuatNhapDuLieuThiDua, trong hàm: GhiNhatKyNhap, GhiVaoCsdl, NhapDanhSachExcel
//
// 2. Giá trị CachNapExcel.ChiCapNhat được dùng ở 2 tệp:
//    - Form2_2_PhanLoai_DanhSach, trong hàm: ChayNhapDuLieuTuFileExcelAsync
//    - Module_XuatNhapDuLieuThiDua, trong hàm: GhiNhatKyNhap, GhiVaoCsdl
//
// 3. Giá trị CachNapExcel.NapThem được dùng ở 2 tệp:
//    - Form2_2_PhanLoai_DanhSach, trong hàm: ChayNhapDuLieuTuFileExcelAsync
//    - Module_XuatNhapDuLieuThiDua, trong hàm: GhiNhatKyNhap
//
// 4. Giá trị CachNapExcel.XoaHetRoiNap được dùng ở 2 tệp:
//    - Form2_2_PhanLoai_DanhSach, trong hàm: ChayNhapDuLieuTuFileExcelAsync
//    - Module_XuatNhapDuLieuThiDua, trong hàm: GhiVaoCsdl
//
// 5. Kiểu DongNhap được dùng ở 1 tệp:
//    - Module_XuatNhapDuLieuThiDua, trong hàm: GhiVaoCsdl
//
// 6. Hàm HopLe được gọi ở 1 tệp:
//    - Module_BaNhat, trong hàm: NhapDuLieuVaoBangQuanLyBaNhat
//
// 7. Lớp KetQua được dùng ở 2 tệp:
//    - Form2_2_PhanLoai_DanhSach, trong hàm: ChayNhapDuLieuTuFileExcelAsync
//    - Module_XuatNhapDuLieuThiDua, trong hàm: GhiVaoCsdl, NhapDanhSachExcel
//
// 8. Biến KetQua.BoQua được dùng ở 1 tệp:
//    - Module_XuatNhapDuLieuThiDua, trong hàm: GhiVaoCsdl
//
// 9. Biến KetQua.CanhBao được dùng ở 2 tệp:
//    - Form2_2_PhanLoai_DanhSach, trong hàm: ChayNhapDuLieuTuFileExcelAsync
//    - Module_XuatNhapDuLieuThiDua, trong hàm: GhiVaoCsdl, NhapDanhSachExcel
//
// 10. Biến KetQua.CapNhatCho được dùng ở 1 tệp:
//    - Module_XuatNhapDuLieuThiDua, trong hàm: GhiVaoCsdl
//
// 11. Biến KetQua.DongCapMoi được dùng ở 1 tệp:
//    - Form2_2_PhanLoai_DanhSach, trong hàm: ChayNhapDuLieuTuFileExcelAsync
//
// 12. Biến KetQua.DongLoi được dùng ở 1 tệp:
//    - Form2_2_PhanLoai_DanhSach, trong hàm: ChayNhapDuLieuTuFileExcelAsync
//
// 13. Biến KetQua.LayLaiSoCu được dùng ở 1 tệp:
//    - Form2_2_PhanLoai_DanhSach, trong hàm: ChayNhapDuLieuTuFileExcelAsync
//
// 14. Biến KetQua.SoDongKhongTen được dùng ở 2 tệp:
//    - Form2_2_PhanLoai_DanhSach, trong hàm: ChayNhapDuLieuTuFileExcelAsync
//    - Module_XuatNhapDuLieuThiDua, trong hàm: NhapDanhSachExcel
//
// 15. Thuộc tính KetQua.SoDongNap được dùng ở 2 tệp:
//    - Form2_2_PhanLoai_DanhSach, trong hàm: ChayNhapDuLieuTuFileExcelAsync
//    - Module_XuatNhapDuLieuThiDua, trong hàm: GhiVaoCsdl, NhapDanhSachExcel
//
// 16. Biến KetQua.SoHieu được dùng ở 1 tệp:
//    - Module_XuatNhapDuLieuThiDua, trong hàm: GhiVaoCsdl
//
// 17. Hàm LamSachSoHieu được gọi ở 1 tệp:
//    - Module_BaNhat, trong hàm: NhapDuLieuTuTepExcelVaoCSDL, NhapDuLieuVaoBangQuanLyBaNhat
//
// 18. Lớp NguoiCu được dùng ở 1 tệp:
//    - Module_XuatNhapDuLieuThiDua, trong hàm: DocDanhSachCu
//
// 19. Thuộc tính NguoiCu.Id được dùng ở 1 tệp:
//    - Module_XuatNhapDuLieuThiDua, trong hàm: GhiVaoCsdl
//
// 20. Hàm PhanTich được gọi ở 1 tệp:
//    - Module_XuatNhapDuLieuThiDua, trong hàm: GhiVaoCsdl
// HẾT TÓM TẮT MODULE Module_SoHieuKhiNhap
// Luật nhập danh sách từ Excel ở Form2_2_PhanLoai_DanhSach (xem QuyTatSoHieu.txt). Số hiệu là khóa nối Form2_2_PhanLoai_DanhSach với thi đua, khen thưởng, Ba nhất:
//  - Số hiệu trong ô thế nào nạp đúng thế ấy, chỉ bỏ dấu nháy đơn ở đầu và khoảng trắng hai đầu.
//  - Sai quy định hoặc trùng trong tệp: từ chối ĐÚNG các dòng đó (không chọn dòng đầu), dòng khác vẫn nạp.
//  - Để trống: CBCS từ chối; Tân binh / Học viên giữ số đang có, chưa có mới cấp mã chưa từng dùng.
//  - Điều nghi ngờ nhưng không phải lỗi => cảnh báo, người dùng đồng ý mới ghi.
// Thuần xử lý trên bản rõ trong RAM (không đụng CSDL) để kiểm thử được.
namespace PhanMemThiDua2026
{
    /// <summary>Ba phương thức nhập Form2_2_PhanLoai_DanhSach hỏi người dùng.</summary>
    public enum CachNapExcel { ChiCapNhat, NapThem, XoaHetRoiNap }

    internal static partial class Module_SoHieuKhiNhap
    {
        /// <summary>1 dòng trong tệp Excel.</summary>
        public readonly record struct DongNhap(int DongExcel, string HoVaTen, string SoHieu, string NamSinh, string QueQuan, string DonVi);
        /// <summary>1 người đang có trong danh sách gốc (CSDL2), bản rõ.</summary>
        public sealed record NguoiCu(string HoVaTen, string SoHieu, string NamSinh, string QueQuan, string DonVi, int Id = 0);
        public const int DoDaiSoHieu = 6;

        public sealed class KetQua
        {
            /// <summary>Số hiệu sẽ ghi, cùng thứ tự với các dòng của tệp. "Chỉ cập nhật": rỗng = không ghi cột Số hiệu.</summary>
            public string[] SoHieu = Array.Empty<string>();
            /// <summary>true = dòng bị từ chối.</summary>
            public bool[] BoQua = Array.Empty<bool>();
            /// <summary>"Chỉ cập nhật": người đang có mà dòng này cập nhật vào.</summary>
            public NguoiCu?[] CapNhatCho = Array.Empty<NguoiCu?>();
            /// <summary>Lý do từ chối từng dòng.</summary>
            public List<string> DongLoi = new();
            /// <summary>Điều nghi ngờ, chỉ ghi khi người dùng đồng ý.</summary>
            public List<string> CanhBao = new();
            /// <summary>Dòng được cấp số hiệu mới.</summary>
            public List<string> DongCapMoi = new();
            public int LayLaiSoCu;
            /// <summary>Dòng có dữ liệu nhưng không có Họ tên (bên đọc Excel đếm).</summary>
            public int SoDongKhongTen;
            public int SoDongNap => BoQua.Count(b => !b);
        }

        /// <summary>
        /// Số hiệu đúng như trong ô: chỉ bỏ khoảng trắng hai đầu và dấu nháy đơn ở đầu; không sửa, không viết hoa, không thêm số 0.
        /// "(Bỏ trống)" của tệp mẫu = chưa có.
        /// </summary>
        public static string LamSachSoHieu(string? soHieu)
        {
            if (string.IsNullOrWhiteSpace(soHieu)) return "";
            string s = soHieu.Trim().TrimStart('\'', '‘', '’').Trim();
            return s.Equals("(Bỏ trống)", StringComparison.OrdinalIgnoreCase) ? "" : s;
        }

        private const System.Text.RegularExpressions.RegexOptions KieuSoSanh =
            System.Text.RegularExpressions.RegexOptions.IgnoreCase | System.Text.RegularExpressions.RegexOptions.CultureInvariant;
        [System.Text.RegularExpressions.GeneratedRegex(@"^TB[0-9]{4,}$", KieuSoSanh)]
        private static partial System.Text.RegularExpressions.Regex _maTanBinh { get; }
        [System.Text.RegularExpressions.GeneratedRegex(@"^HV[0-9]{4,}$", KieuSoSanh)]
        private static partial System.Text.RegularExpressions.Regex _maHocVien { get; }

        /// <summary>
        /// Số hiệu (đã qua <see cref="LamSachSoHieu"/>) hợp lệ: đúng 6 chữ cái / chữ số không dấu (725792, 092912, H40769);
        /// Tân binh nhận thêm TB + từ 4 chữ số, Học viên nhận thêm HV + từ 4 chữ số.
        /// </summary>
        public static bool HopLe(CheDoDoiTuong cheDo, string soHieu) =>
            (soHieu.Length == DoDaiSoHieu && soHieu.All(char.IsAsciiLetterOrDigit))
            || (cheDo == CheDoDoiTuong.TanBinh && _maTanBinh.IsMatch(soHieu))
            || (cheDo == CheDoDoiTuong.HocVien && _maHocVien.IsMatch(soHieu));

        // Khóa so sánh (không phân biệt hoa/thường)
        private static string Khoa(string? soHieu) => LamSachSoHieu(soHieu).ToUpperInvariant();
        private static string Chu(string? s) => Module_DongBoThiDua.ChuanHoa(s);

        /// <param name="dong">Các dòng của tệp (đã có Họ tên).</param>
        /// <param name="cu">Danh sách gốc hiện có.</param>
        /// <param name="lichSu">(Số hiệu, Họ tên) ở thi đua, khen thưởng, Ba nhất, Sổ vàng: số đã dùng, không cấp lại.</param>
        public static KetQua PhanTich(CheDoDoiTuong cheDo, IReadOnlyList<DongNhap> dong, IReadOnlyList<NguoiCu> cu,
            IEnumerable<(string SoHieu, string HoVaTen)> lichSu, CachNapExcel cach)
        {
            int n = dong.Count;
            var kq = new KetQua { SoHieu = new string[n], BoQua = new bool[n], CapNhatCho = new NguoiCu?[n] };
            Array.Fill(kq.SoHieu, "");
            var lyDo = new string?[n];
            var nghiNgo = new List<string>[n];
            void TuChoi(int i, string ly) { kq.BoQua[i] = true; lyDo[i] = ly; }
            void CanhBao(int i, string noiDung) => (nghiNgo[i] ??= new()).Add(noiDung);

            var cuTheoSo = new Dictionary<string, List<NguoiCu>>(StringComparer.Ordinal);
            var cuTheoNguoi = new Dictionary<string, List<NguoiCu>>(StringComparer.Ordinal);
            static void Them<T>(Dictionary<string, List<T>> d, string k, T v)
            {
                if (!d.TryGetValue(k, out var ds)) d[k] = ds = new List<T>(1);
                ds.Add(v);
            }
            foreach (var x in cu)
            {
                string k = Khoa(x.SoHieu);
                if (k.Length > 0) Them(cuTheoSo, k, x);
                Them(cuTheoNguoi, Chu(x.HoVaTen) + "|" + Chu(x.NamSinh), x);
            }
            var chuCuCuaSo = new Dictionary<string, List<string>>(StringComparer.Ordinal);
            foreach (var (sh, ten) in lichSu)
            {
                string k = Khoa(sh);
                if (k.Length > 0) Them(chuCuCuaSo, k, ten ?? "");
            }
            // Tên người từng gắn với số này mà không ai trùng tên dòng đang xét (null = không có xung đột)
            string? ChuKhacTrongLichSu(string k, string hoTen)
            {
                if (!chuCuCuaSo.TryGetValue(k, out var ds)) return null;
                var coTen = ds.Where(t => !string.IsNullOrWhiteSpace(t)).ToList();
                return coTen.Count == 0 || coTen.Any(t => Chu(t) == Chu(hoTen)) ? null : coTen[0];
            }
            // Cùng người: Họ tên + Năm sinh, Quê quán không mâu thuẫn; nhiều người thì thu hẹp theo Đơn vị
            List<NguoiCu> TimNguoiCu(DongNhap d)
            {
                string ten = Chu(d.HoVaTen), ns = Chu(d.NamSinh), qq = Chu(d.QueQuan);
                if (ten.Length == 0 || ns.Length == 0 || !cuTheoNguoi.TryGetValue(ten + "|" + ns, out var ds)) return new();
                var hop = ds.Where(x => qq.Length == 0 || Chu(x.QueQuan).Length == 0 || Chu(x.QueQuan) == qq).ToList();
                if (hop.Count < 2) return hop;
                var cungDonVi = hop.Where(x => Chu(x.DonVi) == Chu(d.DonVi)).ToList();
                return cungDonVi.Count > 0 ? cungDonVi : hop;
            }
            static string MoTa(DongNhap d) => $"Dòng {d.DongExcel}: {d.HoVaTen} - {d.DonVi}";
            static string CacSo(IEnumerable<NguoiCu> ds)
            {
                string s = string.Join(", ", ds.Select(x => x.SoHieu).Where(x => x.Length > 0));
                return s.Length > 0 ? ", số hiệu " + s : "";
            }

            // BƯỚC 1: kiểm tra Số hiệu của cả tệp (giống nhau cho 3 phương thức)
            var so = new string[n];
            var khoa = new string[n];
            var theoSo = new Dictionary<string, List<int>>(StringComparer.Ordinal);
            for (int i = 0; i < n; i++)
            {
                so[i] = LamSachSoHieu(dong[i].SoHieu);
                khoa[i] = so[i].ToUpperInvariant();
                if (so[i].Length == 0)
                {
                    if (!Module_CheDoDoiTuong.LaNhomTuan(cheDo)) TuChoi(i, "Số hiệu để trống");
                    continue;
                }
                Them(theoSo, khoa[i], i);
                if (!HopLe(cheDo, so[i]))
                    TuChoi(i, $"Số hiệu \"{so[i]}\" sai quy định (" + (so[i].All(char.IsAsciiLetterOrDigit)
                        ? $"{so[i].Length} ký tự" : "có khoảng trắng, dấu hoặc ký tự đặc biệt") + ")");
            }
            foreach (var nhom in theoSo.Values.Where(x => x.Count > 1))
            {
                string cacDong = string.Join(", ", nhom.Select(i => dong[i].DongExcel));
                foreach (int i in nhom)
                    if (!kq.BoQua[i]) TuChoi(i, $"Số hiệu {so[i]} bị trùng trong tệp (dòng {cacDong})");
            }
            var soDuocNap = new HashSet<string>(Enumerable.Range(0, n).Where(i => !kq.BoQua[i] && khoa[i].Length > 0).Select(i => khoa[i]), StringComparer.Ordinal);
            var canCapMoi = new List<int>();

            // BƯỚC 2: theo phương thức nhập
            if (cach == CachNapExcel.NapThem)
            {
                for (int i = 0; i < n; i++)
                {
                    if (kq.BoQua[i]) continue;
                    var d = dong[i];
                    if (so[i].Length == 0)
                    {
                        var daCo = TimNguoiCu(d);
                        if (daCo.Count > 0) TuChoi(i, $"người này đã có trong danh sách{CacSo(daCo)}");
                        else canCapMoi.Add(i);
                        continue;
                    }
                    // Xung đột danh tính khi tệp ghi số khác: phải trùng đủ Họ tên, Năm sinh, Quê quán, Đơn vị
                    var trungNguoi = TimNguoiCu(d).Where(x => Chu(x.QueQuan) == Chu(d.QueQuan) && Chu(x.DonVi) == Chu(d.DonVi)).ToList();
                    if (cuTheoSo.TryGetValue(khoa[i], out var chu))
                        TuChoi(i, $"Số hiệu {so[i]} đã có trong danh sách ({chu[0].HoVaTen})");
                    else if (ChuKhacTrongLichSu(khoa[i], d.HoVaTen) is { } tenKhac)
                        TuChoi(i, $"Số hiệu {so[i]} đã thuộc người khác ({tenKhac}, dữ liệu thi đua/khen thưởng)");
                    else if (trungNguoi.Count > 0)
                        TuChoi(i, $"người này đã có trong danh sách{CacSo(trungNguoi)}");
                    else kq.SoHieu[i] = so[i];
                }
            }
            else if (cach == CachNapExcel.ChiCapNhat)
            {
                for (int i = 0; i < n; i++)
                {
                    if (kq.BoQua[i]) continue;
                    var d = dong[i];
                    if (so[i].Length == 0)
                    {
                        var ds = TimNguoiCu(d);
                        if (ds.Count == 1) kq.CapNhatCho[i] = ds[0];
                        else TuChoi(i, ds.Count == 0 ? "không có trong danh sách (chỉ cập nhật, không thêm người mới)"
                                                     : "trùng họ tên, năm sinh nên không xác định được đúng 1 người");
                        continue;
                    }
                    if (!cuTheoSo.TryGetValue(khoa[i], out var cungSo))
                    {
                        var ds = TimNguoiCu(d);
                        TuChoi(i, $"Số hiệu {so[i]} không có trong danh sách (không thêm người mới)" +
                                  (ds.Count > 0 ? $"; người cùng tên đang có{CacSo(ds)}" : ""));
                        continue;
                    }
                    var cungTen = cungSo.Where(x => Chu(x.HoVaTen) == Chu(d.HoVaTen)).ToList();
                    if (cungTen.Count == 1) kq.CapNhatCho[i] = cungTen[0];
                    else if (cungSo.Count > 1) TuChoi(i, $"danh sách có nhiều người cùng số hiệu {so[i]}");
                    else if (Chu(d.NamSinh).Length > 0 && Chu(d.NamSinh) == Chu(cungSo[0].NamSinh))
                    {
                        kq.CapNhatCho[i] = cungSo[0];
                        CanhBao(i, $"Số hiệu {so[i]} đang là \"{cungSo[0].HoVaTen}\", họ tên sẽ được sửa theo tệp.");
                    }
                    else TuChoi(i, $"Số hiệu {so[i]} đang là của người khác ({cungSo[0].HoVaTen})");
                }
                // Nhiều dòng cùng trỏ tới một người => không chọn dòng nào
                foreach (var nhom in Enumerable.Range(0, n).Where(i => !kq.BoQua[i])
                             .GroupBy(i => kq.CapNhatCho[i]!, (IEqualityComparer<NguoiCu>)ReferenceEqualityComparer.Instance)
                             .Where(g => g.Count() > 1))
                {
                    string cacDong = string.Join(", ", nhom.Select(i => dong[i].DongExcel));
                    foreach (int i in nhom) TuChoi(i, $"nhiều dòng cùng trỏ tới một người (dòng {cacDong})");
                }
                // Người đang chưa có số (Tân binh / Học viên) mà tệp bỏ trống => cấp; không bao giờ đổi số đang có
                canCapMoi.AddRange(Enumerable.Range(0, n).Where(i => !kq.BoQua[i] && so[i].Length == 0
                    && string.IsNullOrWhiteSpace(kq.CapNhatCho[i]!.SoHieu)));
            }
            else // Xóa hết rồi nạp: danh sách cũ chỉ dùng để lấy lại số cho dòng bỏ trống và để cảnh báo
            {
                for (int i = 0; i < n; i++)
                {
                    if (kq.BoQua[i] || so[i].Length == 0) continue;
                    var d = dong[i];
                    kq.SoHieu[i] = so[i];
                    bool coCu = cuTheoSo.TryGetValue(khoa[i], out var chu);
                    if (coCu && chu!.Any(x => Chu(x.HoVaTen) == Chu(d.HoVaTen))) continue;
                    if (coCu) CanhBao(i, $"Số hiệu {so[i]} đang là của \"{chu![0].HoVaTen}\".");
                    else if (ChuKhacTrongLichSu(khoa[i], d.HoVaTen) is { } tenKhac)
                        CanhBao(i, $"Số hiệu {so[i]} còn dữ liệu thi đua/khen thưởng của \"{tenKhac}\".");
                    var khac = TimNguoiCu(d).Where(x => Khoa(x.SoHieu) is { Length: > 0 } k && !soDuocNap.Contains(k)).ToList();
                    if (khac.Count == 1) CanhBao(i, $"tệp ghi số hiệu {so[i]} nhưng đang là {khac[0].SoHieu}.");
                }
                // Dòng bỏ trống (Tân binh / Học viên): nhận diện đúng 1 người thì lấy số cũ, không thì cấp mới
                var ungVien = new List<NguoiCu>?[n];
                var soDongTroToi = new Dictionary<NguoiCu, int>(ReferenceEqualityComparer.Instance);
                for (int i = 0; i < n; i++)
                {
                    if (kq.BoQua[i] || so[i].Length > 0) continue;
                    var ds = ungVien[i] = TimNguoiCu(dong[i]);
                    foreach (var x in ds) soDongTroToi[x] = soDongTroToi.GetValueOrDefault(x) + 1;
                }
                var daLayLai = new HashSet<string>(StringComparer.Ordinal);
                for (int i = 0; i < n; i++)
                {
                    var ds = ungVien[i];
                    if (ds == null) continue;
                    var conRanh = ds.Where(x => Khoa(x.SoHieu) is { Length: > 0 } k && !soDuocNap.Contains(k)).ToList();
                    if (conRanh.Count > 0 && ds.Count == 1 && soDongTroToi[ds[0]] == 1 && daLayLai.Add(Khoa(ds[0].SoHieu)))
                    {
                        kq.SoHieu[i] = ds[0].SoHieu.Trim();
                        kq.LayLaiSoCu++;
                        continue;
                    }
                    if (conRanh.Count > 0)
                        CanhBao(i, $"không xác định được đúng 1 người để lấy số cũ ({string.Join(", ", conRanh.Select(x => x.SoHieu))}), sẽ cấp số mới.");
                    canCapMoi.Add(i);
                }
            }

            // BƯỚC 3: cấp mã mới, không dùng lại mã đã có ở tệp, danh sách, thi đua, khen thưởng, Ba nhất, Sổ vàng
            var daDung = new HashSet<string>(theoSo.Keys, StringComparer.Ordinal);
            daDung.UnionWith(cuTheoSo.Keys);
            daDung.UnionWith(chuCuCuaSo.Keys);
            int chiSo = 1;
            foreach (int i in canCapMoi)
            {
                string ma;
                do { ma = Module_CheDoDoiTuong.TaoMaTam(cheDo, chiSo++); }
                while (!daDung.Add(ma));
                kq.SoHieu[i] = ma;
                kq.DongCapMoi.Add($"{MoTa(dong[i])} → {ma}");
            }

            for (int i = 0; i < n; i++)
            {
                if (kq.BoQua[i]) kq.DongLoi.Add($"{MoTa(dong[i])} - {lyDo[i]}");
                else if (nghiNgo[i] != null) kq.CanhBao.AddRange(nghiNgo[i].Select(x => $"{MoTa(dong[i])} - {x}"));
            }
            return kq;
        }
    }
}
