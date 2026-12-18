// TÓM TẮT MODULE Module_DonVi (tự sinh bằng công cụ quét Roslyn E:\25. TomTatModule, không sửa tay, chạy lại công cụ để cập nhật)
// Khai báo: Module_DonVi (static class), Module_ChucVu (static class)
// Được dùng ở 26 tệp: 17 form, 9 module.
//    Các form gọi: Form1_6_HeThong_TrangChu, Form2_2_PhanLoai_DanhSach, Form2_3_PhanLoai_NhapCBCS, Form2_5_PhanLoai_LamMoiKetQua,
//       Form2_8_PhanLoai_PhanTichQuanSo, Form2_10_PhanLoai_CBCSTrongDienQuanLy, Form3_2_ThiDua_CaNhan, Form3_4_ThiDua_CaNhanNamCu,
//       Form3_9_ThiDua_TinhPhanLoaiThang, Form4_2_KhenThuong_CaNhan, Form4_4_KhenThuong_CaNhanNamCu, Form4_5_KhenThuong_TapTheNamCu,
//       Form5_2_BaNhat_QuanLy, Form5_3_BaNhat_SoVang, Form6_1_CaiDat_TrangChinh, Form6_2_CaiDat_DanhSachDonVi, Form6_12_CaiDat_BoQuaCanhBaoTyLe
//    Các module gọi: Module_BoLoc, Module_ChiHuy, Module_LuoiTuDanCot, Module_NapKetQuaTuDonVi, Module_ThiDuaTapThe, Module_ThongKeQuanSo,
//       Module_XuatNhapDuLieuThiDua, Module_XuatPhanLoai, Module_XuatPhieu
//
// 1. Hàm BangThuTuDonVi.SapXep được gọi ở 1 tệp:
//    - Module_BoLoc, trong hàm: SapTheoThuTuChuan
//
// 2. Hàm CungDonVi được gọi ở 7 tệp:
//    - Form2_2_PhanLoai_DanhSach, trong hàm: LoadComboBoxDonVi, NapDanhSachDonVi
//    - Form5_3_BaNhat_SoVang, trong hàm: CapNhatDanhSachDonVi
//    - Form6_2_CaiDat_DanhSachDonVi, trong hàm: CboDonViChiHuy_SelectedIndexChanged, LoaiDonVi, NapDonViChiHuyAsync
//    - Module_BoLoc, trong hàm: NapLaiCombo
//    - Module_ChiHuy, trong hàm: LaDonViChiHuy
//    - Module_NapKetQuaTuDonVi, trong hàm: GhiThongTin
//    - Module_ThiDuaTapThe, trong hàm: CoTen, DocBangTenDonVi, GhepDanhSach, TenDayDu, TimDonVi, TimId
//
// 3. Hàm DieuKienRowFilter được gọi ở 4 tệp:
//    - Form2_3_PhanLoai_NhapCBCS, trong hàm: ApDungBoLoc
//    - Form3_9_ThiDua_TinhPhanLoaiThang, trong hàm: BuildFilterString
//    - Form5_2_BaNhat_QuanLy, trong hàm: ThucHienLocDuLieu
//    - Form5_3_BaNhat_SoVang, trong hàm: LocDuLieu
//
// 4. Hàm GetDanhSachDonVi được gọi ở 11 tệp:
//    - Form2_2_PhanLoai_DanhSach, trong hàm: NapDanhSachDonVi, TaoSnapshot
//    - Form2_8_PhanLoai_PhanTichQuanSo, trong hàm: TaiDuLieuAsync
//    - Form2_10_PhanLoai_CBCSTrongDienQuanLy, trong hàm: ApplyFilter_Virtual
//    - Form3_2_ThiDua_CaNhan, trong hàm: LoadComboBoxDonVi
//    - Form3_4_ThiDua_CaNhanNamCu, trong hàm: KhoiTaoBoLocComboBox
//    - Form4_2_KhenThuong_CaNhan, trong hàm: TaiDanhSachTuCSDL
//    - Form4_4_KhenThuong_CaNhanNamCu, trong hàm: TaiDanhSachTuCSDL
//    - Form5_3_BaNhat_SoVang, trong hàm: LocDuLieu
//    - Form6_2_CaiDat_DanhSachDonVi, trong hàm: NapDonViChiHuyAsync
//    - Module_LuoiTuDanCot, trong hàm: LayTenDonVi
//    - Module_ThiDuaTapThe, trong hàm: DocDongHienThi, LayBoDoiChieu, PhanTichKetQuaTep
//
// 5. Hàm GiaTriSoKhop được gọi ở 4 tệp:
//    - Form3_4_ThiDua_CaNhanNamCu, trong hàm: ApplyFilter
//    - Form4_2_KhenThuong_CaNhan, trong hàm: ApDungBoLoc
//    - Form4_4_KhenThuong_CaNhanNamCu, trong hàm: ApDungBoLoc
//    - Module_BoLoc, trong hàm: GhiDong, Khop, Loc, khởi tạo
//
// 6. Hàm KhoaSapXep được gọi ở 3 tệp:
//    - Form3_2_ThiDua_CaNhan, trong hàm: ChuanHoaDonViSoSanh
//    - Form4_2_KhenThuong_CaNhan, trong hàm: ChuanHoaDonViSoSanh
//    - Form4_4_KhenThuong_CaNhanNamCu, trong hàm: ChuanHoaDonViSoSanh
//
// 7. Hàm KhoiTao được gọi ở 4 tệp:
//    - Form3_2_ThiDua_CaNhan, trong hàm: DinhDangDataGirdView_HienThi
//    - Form3_4_ThiDua_CaNhanNamCu, trong hàm: Form3_4_ThiDua_CaNhanNamCu_Load
//    - Form4_5_KhenThuong_TapTheNamCu, trong hàm: Form4_5_KhenThuong_TapTheNamCu_Load
//    - Form6_1_CaiDat_TrangChinh, trong hàm: ApDungCauHinhDaLuu, DocDuLieuKhoiTao
//
// 8. Hàm LaBCH được gọi ở 2 tệp:
//    - Module_ChiHuy, trong hàm: LaDonViChiHuy
//    - Module_ThiDuaTapThe, trong hàm: GhepDanhSach, TimDonVi
//
// 9. Hàm LayDanhSachDonViUuTienArray được gọi ở 9 tệp:
//    - Form1_6_HeThong_TrangChu, trong hàm: Bang1_Async, kryptonButton_XuatPhieu_Click
//    - Form2_2_PhanLoai_DanhSach, trong hàm: CapNhatComboDonViTheoBoLocKep, LoadComboBoxDonVi, NapDanhSachDonVi, TaoSnapshot
//    - Form2_3_PhanLoai_NhapCBCS, trong hàm: NapDuLieuNen
//    - Form2_5_PhanLoai_LamMoiKetQua, trong hàm: LoadDanhSachDonViAsync
//    - Form3_2_ThiDua_CaNhan, trong hàm: TaoBangUuTienDonVi
//    - Form3_4_ThiDua_CaNhanNamCu, trong hàm: DocGoiLichSu
//    - Form4_2_KhenThuong_CaNhan, trong hàm: TaiDanhSachTuCSDL
//    - Form4_4_KhenThuong_CaNhanNamCu, trong hàm: TaiDanhSachTuCSDL
//    - Module_XuatPhanLoai, trong hàm: ChupBoiCanh
//
// 10. Hàm LayTenBangDonVi được gọi ở 4 tệp:
//    - Form2_5_PhanLoai_LamMoiKetQua, trong hàm: LoadDanhSachDonViAsync
//    - Form3_2_ThiDua_CaNhan, trong hàm: TinhVanTay
//    - Form6_2_CaiDat_DanhSachDonVi, trong hàm: LoaiDonVi
//    - Form6_12_CaiDat_BoQuaCanhBaoTyLe, trong hàm: _bangDonVi
//
// 11. Hàm LayThuTu được gọi ở 1 tệp:
//    - Form3_2_ThiDua_CaNhan, trong hàm: TinhUuTienDonVi
//
// 12. Hàm Module_ChucVu.GetDanhSachChucVu được gọi ở 1 tệp:
//    - Form2_2_PhanLoai_DanhSach, trong hàm: LoadComboBoxChucVu, TaoSnapshot
//
// 13. Hàm SapXep được gọi ở 4 tệp:
//    - Form2_2_PhanLoai_DanhSach, trong hàm: LoadComboBoxDonVi, NapDanhSachDonVi
//    - Form2_5_PhanLoai_LamMoiKetQua, trong hàm: LoadDanhSachDonViAsync
//    - Form5_3_BaNhat_SoVang, trong hàm: CapNhatDanhSachDonVi
//    - Form6_2_CaiDat_DanhSachDonVi, trong hàm: NapDonViChiHuyAsync
//
// 14. Biến SoSanhBang được dùng ở 15 tệp:
//    - Form1_6_HeThong_TrangChu, trong hàm: QuetVaTinhBang1
//    - Form2_2_PhanLoai_DanhSach, trong hàm: ApDungBoLoc
//    - Form2_5_PhanLoai_LamMoiKetQua, trong hàm: btn_ResetPhanLoai_Click
//    - Form2_8_PhanLoai_PhanTichQuanSo, trong hàm: DocVaPhanTich
//    - Form3_2_ThiDua_CaNhan, trong hàm: TaoBangUuTienDonVi
//    - Form3_4_ThiDua_CaNhanNamCu, trong hàm: ApplyFilter, DocGoiLichSu
//    - Form4_2_KhenThuong_CaNhan, trong hàm: ApDungBoLoc, TaiDanhSachTuCSDL
//    - Form4_4_KhenThuong_CaNhanNamCu, trong hàm: ApDungBoLoc, TaiDanhSachTuCSDL
//    - Form6_2_CaiDat_DanhSachDonVi, trong hàm: _quanSoTheoDonVi
//    - Module_BoLoc, trong hàm: khởi tạo
//    - Module_ThiDuaTapThe, trong hàm: Doc, GhepDanhSach, TaoDongHienThi, TenDayDu, TimDonVi
//    - Module_ThongKeQuanSo, trong hàm: Dem, QuanSoTheoDonVi, SapTheoUuTien, khởi tạo
//    - Module_XuatNhapDuLieuThiDua, trong hàm: GhiTapTheVoi
//    - Module_XuatPhanLoai, trong hàm: TaoTrinhKyCBCSCore
//    - Module_XuatPhieu, trong hàm: ChiaPhieu
//
// 15. Biến SoSanhTuNhien được dùng ở 1 tệp:
//    - Form2_8_PhanLoai_PhanTichQuanSo, trong hàm: DocVaPhanTich
//
// 16. Hàm TaoBangThuTu được gọi ở 1 tệp:
//    - Module_BoLoc, trong hàm: SapTheoThuTuChuan
// HẾT TÓM TẮT MODULE Module_DonVi
// Tệp gộp (2026-11-30) từ 2 module: Module_DonVi, Module_ChucVu. Mỗi phần sau phần đầu bắt đầu bằng dòng "═══ Phần gộp từ ...".
using Microsoft.Data.Sqlite;
using System.Globalization;
using System.Diagnostics;
namespace PhanMemThiDua2026
{
    internal static class Module_DonVi
    {
        //TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026
        // Khóa + danh sách gán CÙNG MỘT LẦN (một đối tượng không đổi): 2 luồng nạp song song không ghép nhầm khóa chế độ này với danh sách chế độ kia
        private sealed record BoDemDonVi(string Khoa, List<string> DanhSach);
        private static volatile BoDemDonVi? _boDem;
        // Bộ đệm nạp từ bảng nào / CSDL nào: đổi phiên bản (DanhSach_DonVi_CBCS <-> DanhSach_DonVi_TanBinh) hoặc đổi CSDL thì tự đọc lại.
        // (Trước đây đổi CBCS -> Tân binh vẫn trả đơn vị CBCS => Form2_8_PhanLoai_PhanTichQuanSo/Form3_2_ThiDua_CaNhan/Form1_6_HeThong_TrangChu không khớp đơn vị nào.)
        // Thứ tự đơn vị đã khai báo (theo ID trong bảng đơn vị của chế độ đang chạy), tra theo chuỗi tên nguyên văn.
        // Dựng lại mỗi khi nạp lại danh sách; đọc từ luồng nền an toàn (đối tượng không đổi sau khi tạo).
        private static volatile BangThuTuDonVi _bangThuTu = BangThuTuDonVi.Rong;
        // HÀM MỚI: TỰ ĐỘNG NHẬN DIỆN BẢNG THEO PHIÊN BẢN PHẦN MỀM
        public static string LayTenBangDonVi()
        {
            try { return Module_CheDoDoiTuong.BangDonVi; }   // DanhSach_DonVi_CBCS / _TanBinh / _HocVien
            catch { return Module_CheDoDoiTuong.DonVi(CheDoDoiTuong.CBCS); }
        }
        // LẤY DANH SÁCH ĐƠN VỊ (CHO COMBOBOX / SORT / BIẾN) — đúng thứ tự cán bộ đã khai báo (ID tăng dần)
        public static List<string> GetDanhSachDonVi(bool forceReload = false)
        {
            string csdl2Path = Module_DanduongGPS.DuongDanCSDL2;
            string tenBang = LayTenBangDonVi(); // Gọi hàm tự nhận diện bảng
            string khoa = tenBang + "|" + csdl2Path;
            var cache = _boDem;
            if (cache != null && !forceReload && cache.Khoa == khoa)
                return new List<string>(cache.DanhSach);
            var result = new List<string>();
            if (string.IsNullOrWhiteSpace(csdl2Path)) return result;
            try
            {
                using var cn = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(csdl2Path));
                cn.Open();
                using var cmd = cn.CreateCommand();
                cmd.CommandText = $"SELECT Ten_DonVi FROM {tenBang} ORDER BY ID ASC";
                using var rd = cmd.ExecuteReader();
                while (rd.Read())
                {
                    string val = rd["Ten_DonVi"]?.ToString()?.Trim() ?? "";
                    if (!string.IsNullOrWhiteSpace(val))
                    {
                        try
                        {
                            val = Module_BaoMatAES.GiaiMa(val); // giải mã nếu cần
                        }
                        catch { }
                        val = (val ?? "").Trim();
                        if (val.Length > 0) result.Add(val);
                    }
                }
                _boDem = new BoDemDonVi(khoa, result);
            }
            catch
            {
                result = new List<string>();
                _boDem = null;   // lỗi đọc: lần sau thử lại
            }
            _bangThuTu = new BangThuTuDonVi(result);
            return new List<string>(result);
        }
        // Trả về mảng string để dùng toàn hệ thống
        public static string[] LayDanhSachDonViUuTienArray()
        {
            // Luôn load mới từ CSDL để chắc chắn giá trị cập nhật
            Reload();
            return GetDanhSachDonVi().ToArray();
        }
        // Xóa cache để reload nếu cần
        public static void Reload()
        {
            _boDem = null;
        }
        // HÀM KHOI TAO (giữ tương thích code cũ)
        public static void KhoiTao()
        {
            GetDanhSachDonVi();
        }

        // =====================================================================================================
        //  SO KHỚP + SẮP XẾP ĐƠN VỊ DÙNG CHUNG
        //  Tên đơn vị là tên theo quy định (viết liền, tiếng Việt có khoảng trắng, ký tự đặc biệt...) => coi là CHUỖI NGUYÊN VĂN,
        //  KHÔNG chuẩn hóa / đổi hoa thường / bỏ ký tự. Chỉ cắt khoảng trắng hai đầu (như mọi chỗ đọc CSDL/Excel vẫn làm).
        //  Thứ tự = mảng đơn vị đã khai báo (ID tăng dần trong bảng đơn vị của chế độ đang chạy).
        // =====================================================================================================

        /// <summary>Giá trị dùng để so khớp đơn vị: chính chuỗi tên, chỉ cắt khoảng trắng hai đầu.</summary>
        public static string GiaTriSoKhop(string? ten) => (ten ?? "").Trim();

        /// <summary>Khóa sắp xếp/lọc của Form3_2_ThiDua_CaNhan, Form4_2_KhenThuong_CaNhan: chính chuỗi tên (đã Trim).</summary>
        public static string KhoaSapXep(string? ten) => (ten ?? "").Trim();

        /// <summary>Hai tên có phải cùng một đơn vị không: so sánh chuỗi CHÍNH XÁC (đã Trim).</summary>
        public static bool CungDonVi(string? a, string? b) => string.Equals((a ?? "").Trim(), (b ?? "").Trim(), StringComparison.Ordinal);

        /// <summary>Đơn vị "BCH" (Ban chỉ huy) — giữ đúng cách kiểm tra cũ (không phân biệt hoa/thường).</summary>
        public static bool LaBCH(string? ten) => string.Equals((ten ?? "").Trim(), "BCH", StringComparison.OrdinalIgnoreCase);

        /// <summary>So sánh bằng CHÍNH XÁC (đã Trim) — dùng cho HashSet/Dictionary tên đơn vị.</summary>
        public static readonly IEqualityComparer<string> SoSanhBang = new SoSanhBangDonVi();
        private sealed class SoSanhBangDonVi : IEqualityComparer<string>
        {
            public bool Equals(string? x, string? y) => CungDonVi(x, y);
            public int GetHashCode(string obj) => StringComparer.Ordinal.GetHashCode((obj ?? "").Trim());
        }

        /// <summary>
        /// Thứ tự cho đơn vị CHƯA khai báo (đơn vị đã khai báo luôn theo mảng khai báo): số so theo giá trị
        /// ("Trung đội 2" trước "Trung đội 10"). Chỉ để xếp chỗ, không đổi tên.
        /// </summary>
        public static readonly IComparer<string> SoSanhTuNhien = new SoSanhTuNhienDonVi();
        private sealed class SoSanhTuNhienDonVi : IComparer<string>
        {
            private static readonly CompareInfo Vi = CultureInfo.GetCultureInfo("vi-VN").CompareInfo;
            public int Compare(string? x, string? y)
            {
                string a = x ?? "", b = y ?? "";
                int i = 0, j = 0;
                while (i < a.Length && j < b.Length)
                {
                    if (char.IsAsciiDigit(a[i]) && char.IsAsciiDigit(b[j]))
                    {
                        int si = i, sj = j;
                        while (i < a.Length && char.IsAsciiDigit(a[i])) i++;
                        while (j < b.Length && char.IsAsciiDigit(b[j])) j++;
                        string na = a.Substring(si, i - si).TrimStart('0'), nb = b.Substring(sj, j - sj).TrimStart('0');
                        if (na.Length != nb.Length) return na.Length.CompareTo(nb.Length);
                        int ss = string.CompareOrdinal(na, nb);
                        if (ss != 0) return ss;
                    }
                    else
                    {
                        int si = i, sj = j;
                        while (i < a.Length && !char.IsAsciiDigit(a[i])) i++;
                        while (j < b.Length && !char.IsAsciiDigit(b[j])) j++;
                        int ss = Vi.Compare(a, si, i - si, b, sj, j - sj, CompareOptions.None);
                        if (ss != 0) return ss;
                    }
                }
                int kq = (a.Length - i).CompareTo(b.Length - j);
                return kq != 0 ? kq : string.CompareOrdinal(a, b);
            }
        }

        /// <summary>Bảng tra thứ tự dựng từ MẢNG đơn vị đã khai báo (tên trùng: giữ vị trí đầu tiên).</summary>
        public sealed class BangThuTuDonVi
        {
            internal static readonly BangThuTuDonVi Rong = new(Array.Empty<string>());
            private readonly Dictionary<string, int> _viTri = new(StringComparer.Ordinal);
            private readonly Dictionary<string, string> _tenChuan = new(StringComparer.Ordinal);
            public IReadOnlyList<string> DanhSach { get; }
            public BangThuTuDonVi(IEnumerable<string>? thuTu)
            {
                var ds = new List<string>();
                if (thuTu != null)
                    foreach (var dv in thuTu)
                    {
                        string k = GiaTriSoKhop(dv);
                        if (k.Length == 0 || _viTri.ContainsKey(k)) continue;
                        _viTri[k] = ds.Count;
                        _tenChuan[k] = dv.Trim();
                        ds.Add(dv.Trim());
                    }
                DanhSach = ds;
            }
            /// <summary>Vị trí theo thứ tự đã khai báo; không có => int.MaxValue (xếp cuối).</summary>
            public int ThuTu(string? donVi) => _viTri.TryGetValue(GiaTriSoKhop(donVi), out int p) ? p : int.MaxValue;
            /// <summary>
            /// Bỏ trùng (chuỗi chính xác), đơn vị đã khai báo đứng trước (đúng thứ tự khai báo, hiện bằng tên đã khai báo),
            /// đơn vị lạ xếp sau theo thứ tự tự nhiên.
            /// </summary>
            public List<string> SapXep(IEnumerable<string?> tap)
            {
                var daGap = new HashSet<string>(StringComparer.Ordinal);
                var coKhaiBao = new List<(int P, string Ten)>();
                var la = new List<string>();
                foreach (var s in tap)
                {
                    string goc = (s ?? "").Trim();
                    string k = GiaTriSoKhop(goc);
                    if (k.Length == 0 || !daGap.Add(k)) continue;
                    if (_viTri.TryGetValue(k, out int p)) coKhaiBao.Add((p, _tenChuan[k]));
                    else la.Add(goc);
                }
                coKhaiBao.Sort((x, y) => x.P.CompareTo(y.P));
                la.Sort(SoSanhTuNhien);
                var kq = new List<string>(coKhaiBao.Count + la.Count);
                foreach (var x in coKhaiBao) kq.Add(x.Ten);
                kq.AddRange(la);
                return kq;
            }
        }

        /// <summary>Bảng thứ tự theo danh sách đơn vị đã khai báo của chế độ đang chạy.</summary>
        public static BangThuTuDonVi LayBangThuTu()
        {
            GetDanhSachDonVi();   // bộ đệm còn hạn thì không đọc CSDL
            return _bangThuTu;
        }
        /// <summary>Bảng thứ tự từ một danh sách có sẵn (ảnh chụp lấy ở luồng UI rồi dùng ở luồng nền).</summary>
        public static BangThuTuDonVi TaoBangThuTu(IEnumerable<string>? thuTu) => new(thuTu);

        /// <summary>Vị trí của đơn vị theo thứ tự đã khai báo; không có => int.MaxValue.</summary>
        public static int LayThuTu(string? donVi) => LayBangThuTu().ThuTu(donVi);


        /// <summary>Sắp xếp tập đơn vị: đã khai báo trước (đúng thứ tự cán bộ quy định), lạ sau (tự nhiên).</summary>
        public static List<string> SapXep(IEnumerable<string?> tap, IEnumerable<string>? thuTu = null)
            => (thuTu == null ? LayBangThuTu() : new BangThuTuDonVi(thuTu)).SapXep(tap);

        /// <summary>Điều kiện DataView.RowFilter chọn đúng một đơn vị (chuỗi nguyên văn; chỉ thoát dấu nháy đơn).</summary>
        public static string DieuKienRowFilter(string cot, string donVi)
            => "[" + cot.Replace("]", @"\]") + "] = '" + donVi.Trim().Replace("'", "''") + "'";
    }
}

// ════════════════════ Phần gộp từ Module_ChucVu.cs (2026-11-30) ════════════════════
namespace PhanMemThiDua2026
{
    internal static class Module_ChucVu
    {
        public static List<string> GetDanhSachChucVu()
        {
            var list = new List<string>();
            try
            {
                // Sử dụng chuỗi kết nối an toàn (ReadOnly để tránh khóa file không cần thiết)
                string connStr = Module_KetNoiCSDL.ChuoiKetNoi(Module_DanduongGPS.DuongDanCSDL2, chiDoc: true);
                using var cn = new SqliteConnection(connStr);
                cn.Open();
                using var cmd = cn.CreateCommand();
                cmd.CommandText = @"SELECT Ten_ChucVu FROM DanhSach_ChucVu ORDER BY ID ASC";
                using var rd = cmd.ExecuteReader();
                while (rd.Read())
                {
                    // Ô NULL: bỏ qua. Trước đây GetString ném lỗi => catch => mất toàn bộ chức vụ từ dòng NULL trở đi mà không báo
                    if (!rd.IsDBNull(0)) list.Add(rd.GetString(0));
                }
            }
            catch (Exception ex)
            {
                // Ghi log lỗi vào hệ thống nhật ký thay vì để ứng dụng crash
                Debug.WriteLine($"[Module_ChucVu Error]: {ex.Message}");
            }
            return list;
        }
    }
}
