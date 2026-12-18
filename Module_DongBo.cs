// TÓM TẮT MODULE Module_DongBo (tự sinh bằng công cụ quét Roslyn E:\25. TomTatModule, không sửa tay, chạy lại công cụ để cập nhật)
// Khai báo: Module_DongBoThongTinCBCS (static class), Module_DongBoThiDua (static class), Module_DongBoKhenThuong (static class)
// Được dùng ở 15 tệp: 7 form, 8 module.
//    Các form gọi: Form2_2_PhanLoai_DanhSach, Form2_6_PhanLoai_XuatSangThongKe, Form3_2_ThiDua_CaNhan, Form4_2_KhenThuong_CaNhan,
//       Form4_4_KhenThuong_CaNhanNamCu, Form5_2_BaNhat_QuanLy, Form5_3_BaNhat_SoVang
//    Các module gọi: Module_BaNhat, Module_NapKetQuaTuDonVi, Module_SaoLuuKhoiPhucKhenThuong, Module_SoHieuKhiNhap, Module_XuatBienBan,
//       Module_XuatNhapDuLieuThiDua, Module_XuatPhanLoai, Module_XuatPhieu
//
// 1. Lớp GiayKhenTom được dùng ở 1 tệp:
//    - Form4_2_KhenThuong_CaNhan, trong hàm: TaiDanhSachTuCSDL
//
// 2. Biến GiayKhenTom.RawDonVi được dùng ở 1 tệp:
//    - Form4_2_KhenThuong_CaNhan, trong hàm: TaiDanhSachTuCSDL
//
// 3. Biến GiayKhenTom.RawHoTen được dùng ở 1 tệp:
//    - Form4_2_KhenThuong_CaNhan, trong hàm: TaiDanhSachTuCSDL
//
// 4. Biến GiayKhenTom.RawSoHieu được dùng ở 1 tệp:
//    - Form4_2_KhenThuong_CaNhan, trong hàm: TaiDanhSachTuCSDL
//
// 5. Biến GiayKhenTom.SoLuong được dùng ở 1 tệp:
//    - Form4_2_KhenThuong_CaNhan, trong hàm: TaiDanhSachTuCSDL
//
// 6. Lớp KetQua được dùng ở 2 tệp:
//    - Form2_2_PhanLoai_DanhSach, trong hàm: kryptonButton_LuuDataCapNhat_Click
//    - Form4_2_KhenThuong_CaNhan, trong hàm: TaiDanhSachTuCSDL
//
// 7. Biến KetQua.CapNhat được dùng ở 1 tệp:
//    - Form4_2_KhenThuong_CaNhan, trong hàm: TaiDanhSachTuCSDL
//
// 8. Biến KetQua.DaGhi được dùng ở 1 tệp:
//    - Form4_2_KhenThuong_CaNhan, trong hàm: TaiDanhSachTuCSDL
//
// 9. Biến KetQua.DanhSach được dùng ở 1 tệp:
//    - Form4_2_KhenThuong_CaNhan, trong hàm: TaiDanhSachTuCSDL
//
// 10. Biến KetQua.GopTrung được dùng ở 1 tệp:
//    - Form4_2_KhenThuong_CaNhan, trong hàm: TaiDanhSachTuCSDL
//
// 11. Biến KetQua.Loi được dùng ở 1 tệp:
//    - Form2_2_PhanLoai_DanhSach, trong hàm: kryptonButton_LuuDataCapNhat_Click
//
// 12. Biến KetQua.Them được dùng ở 1 tệp:
//    - Form4_2_KhenThuong_CaNhan, trong hàm: TaiDanhSachTuCSDL
//
// 13. Hàm Module_DongBoKhenThuong.DongBo được gọi ở 1 tệp:
//    - Form4_2_KhenThuong_CaNhan, trong hàm: TaiDanhSachTuCSDL
//
// 14. Hàm Module_DongBoKhenThuong.GiaiMa được gọi ở 3 tệp:
//    - Form4_2_KhenThuong_CaNhan, trong hàm: DocDanhSachKhenThuongToanBoDTO, TaiDanhSachTuCSDL, XoaTheoBang
//    - Form4_4_KhenThuong_CaNhanNamCu, trong hàm: TaiDanhSachTuCSDL
//    - Module_SaoLuuKhoiPhucKhenThuong, trong hàm: Ro
//
// 15. Biến Module_DongBoKhenThuong.SoSanhSoHieu được dùng ở 4 tệp:
//    - Form4_2_KhenThuong_CaNhan, trong hàm: DocDanhSachKhenThuongToanBoDTO, GhiFileExcelKhenThuongToanBo, LayNguoiTheoSoHieu, LaySoHieuCacDongDaChon,
//         TaiDanhSachTuCSDL
//    - Form4_4_KhenThuong_CaNhanNamCu, trong hàm: LayNguoiTheoSoHieu, TaiDanhSachTuCSDL
//    - Module_SaoLuuKhoiPhucKhenThuong, trong hàm: LuuCBCS
//    - Module_XuatBienBan, trong hàm: DocGiayKhen
//
// 16. Hàm Module_DongBoThiDua.BoQua được gọi ở 2 tệp:
//    - Form2_6_PhanLoai_XuatSangThongKe, trong hàm: LayDanhSachCBCS
//    - Form3_2_ThiDua_CaNhan, trong hàm: CapNhatThongKe
//
// 17. Hàm Module_DongBoThiDua.ChuanHoa được gọi ở 2 tệp:
//    - Module_SoHieuKhiNhap, trong hàm: Chu
//    - Module_XuatNhapDuLieuThiDua, trong hàm: KiemTraTieuDeCot
//
// 18. Hàm Module_DongBoThiDua.GhepMotMot được gọi ở 4 tệp:
//    - Form2_6_PhanLoai_XuatSangThongKe, trong hàm: GhiThiDuaThang
//    - Form3_2_ThiDua_CaNhan, trong hàm: CapNhatThongKe
//    - Module_XuatPhanLoai, trong hàm: TomTatSoThangTheoLoai
//    - Module_XuatPhieu, trong hàm: DocSoThangLoai1
//
// 19. Hàm Module_DongBoThiDua.GiaiMaAnToan được gọi ở 2 tệp:
//    - Form2_6_PhanLoai_XuatSangThongKe, trong hàm: LayDanhSachCBCS, LayDanhSachDich
//    - Form3_2_ThiDua_CaNhan, trong hàm: GiaiMaDongBo
//
// 20. Hàm Module_DongBoThiDua.TaoKey được gọi ở 1 tệp:
//    - Module_XuatPhieu, trong hàm: DocSoThangLoai1
//
// 21. Hàm Module_DongBoThongTinCBCS.BaoBaNhatDaDoi được gọi ở 1 tệp:
//    - Module_BaNhat, trong hàm: NhapDuLieuVaoBangQuanLyBaNhat
//
// 22. Hàm Module_DongBoThongTinCBCS.DongBoNenAsync được gọi ở 2 tệp:
//    - Form2_2_PhanLoai_DanhSach, trong hàm: ChayNhapDuLieuTuFileExcelAsync, NapLaiSauKhiNhapCBCSDongAsync, NapLaiSauThayDoiTuNgoaiAsync,
//         kryptonButton_LuuDataCapNhat_Click, kryptonButton_RefershCSDL_Click
//    - Module_NapKetQuaTuDonVi, trong hàm: NapAsync
//
// 23. Thuộc tính Module_DongBoThongTinCBCS.PhienBanBaNhat được dùng ở 2 tệp:
//    - Form5_2_BaNhat_QuanLy, trong hàm: DongBoNenSauKhiMoAsync, LoadDuLieuToanBoDanhSachBaNhatAsync
//    - Form5_3_BaNhat_SoVang, trong hàm: DuLieuDaCu, NapLuoiAsync
//
// 24. Kiểu Nguoi được dùng ở 4 tệp:
//    - Form2_6_PhanLoai_XuatSangThongKe, trong hàm: GhiThiDuaThang, LayDanhSachDich
//    - Form3_2_ThiDua_CaNhan, trong hàm: CapNhatThongKe, GiaiMaDongBo
//    - Module_XuatPhanLoai, trong hàm: TomTatSoThangTheoLoai
//    - Module_XuatPhieu, trong hàm: DocSoThangLoai1
//
// 25. Thuộc tính Nguoi.Dv được dùng ở 1 tệp:
//    - Form3_2_ThiDua_CaNhan, trong hàm: CapNhatThongKe
//
// 26. Thuộc tính Nguoi.Ht được dùng ở 1 tệp:
//    - Form3_2_ThiDua_CaNhan, trong hàm: CapNhatThongKe
//
// 27. Thuộc tính Nguoi.Sh được dùng ở 1 tệp:
//    - Form3_2_ThiDua_CaNhan, trong hàm: CapNhatThongKe
//
// 28. Lớp NguoiKhenThuong được dùng ở 1 tệp:
//    - Form4_2_KhenThuong_CaNhan, trong hàm: TaiDanhSachTuCSDL
//
// 29. Biến NguoiKhenThuong.DonVi được dùng ở 1 tệp:
//    - Form4_2_KhenThuong_CaNhan, trong hàm: TaiDanhSachTuCSDL
//
// 30. Biến NguoiKhenThuong.GhiChu được dùng ở 1 tệp:
//    - Form4_2_KhenThuong_CaNhan, trong hàm: TaiDanhSachTuCSDL
//
// 31. Biến NguoiKhenThuong.HoTen được dùng ở 1 tệp:
//    - Form4_2_KhenThuong_CaNhan, trong hàm: TaiDanhSachTuCSDL
//
// 32. Biến NguoiKhenThuong.Id được dùng ở 1 tệp:
//    - Form4_2_KhenThuong_CaNhan, trong hàm: TaiDanhSachTuCSDL
//
// 33. Biến NguoiKhenThuong.SoHieu được dùng ở 1 tệp:
//    - Form4_2_KhenThuong_CaNhan, trong hàm: TaiDanhSachTuCSDL
//
// 34. Lớp NguoiPhanLoai được dùng ở 1 tệp:
//    - Form4_2_KhenThuong_CaNhan, trong hàm: TaiDanhSachTuCSDL
//
// 35. Biến NguoiPhanLoai.DonVi được dùng ở 1 tệp:
//    - Form4_2_KhenThuong_CaNhan, trong hàm: TaiDanhSachTuCSDL
//
// 36. Biến NguoiPhanLoai.GhiChu được dùng ở 1 tệp:
//    - Form4_2_KhenThuong_CaNhan, trong hàm: TaiDanhSachTuCSDL
//
// 37. Biến NguoiPhanLoai.HoTen được dùng ở 1 tệp:
//    - Form4_2_KhenThuong_CaNhan, trong hàm: TaiDanhSachTuCSDL
//
// 38. Biến NguoiPhanLoai.Stt được dùng ở 1 tệp:
//    - Form4_2_KhenThuong_CaNhan, trong hàm: TaiDanhSachTuCSDL
// HẾT TÓM TẮT MODULE Module_DongBo
// Tệp gộp (2026-11-30) từ 3 module: Module_DongBoThongTinCBCS, Module_DongBoThiDua, Module_DongBoKhenThuong. Mỗi phần sau phần đầu bắt đầu bằng dòng "═══ Phần gộp từ ...".
using Microsoft.Data.Sqlite;
using System.Text;
using System.Globalization;
// Giữ thông tin CBCS ĐỒNG NHẤT giữa Form2_2_PhanLoai_DanhSach (bảng danh sách gốc, CSDL2) và các bảng ĐANG DÙNG.
// Khóa nối: Số hiệu. Chỉ ghi ô thật sự khác; chạy bao nhiêu lần cũng cho cùng kết quả.
//
//   Bảng được cập nhật theo Form2_2_PhanLoai_DanhSach                 Cột
//   - Ba nhất (CSDL2)                             Họ tên, Năm sinh, Quê quán, Ngày vào CAND, Cấp bậc, Chức vụ, Đơn vị, Ghi chú
//   - Thống kê thi đua năm hiện tại (CSDL4)       Họ tên, Đơn vị
//   - Danh sách được khen thưởng (CSDL4)          Họ tên, Đơn vị
//
// CỐ Ý KHÔNG đụng tới dữ liệu lưu trữ lịch sử (giữ đúng thông tin tại thời điểm ghi): Sổ vàng Ba nhất, giấy khen đã cấp,
// khen thưởng / thi đua tập thể, mọi tệp năm cũ. Phân loại ở Ba nhất do Form5_2_BaNhat_QuanLy quyết định (thêm/bỏ người Loại 1).
//
// Số hiệu trống, hoặc nhiều người trong Form2_2_PhanLoai_DanhSach trùng một Số hiệu => bỏ qua người đó (không đoán).
namespace PhanMemThiDua2026
{
    internal static class Module_DongBoThongTinCBCS
    {
        public sealed class KetQua
        {
            public int BaNhat, ThiDua, KhenThuong;
            public List<string> Loi = new();
            public int TongSoDong => BaNhat + ThiDua + KhenThuong;
        }

        private static readonly string[] CotBaNhat =
            { "HoVaTen", "NamSinh", "QueQuan", "NgayVaoCAND", "CapBac", "ChucVu", "DonVi", "GhiChu" };
        private static readonly string[] CotTomTat = { "HoVaTen", "DonVi" };
        // Họ tên / Đơn vị trống ở Form2_2_PhanLoai_DanhSach thì giữ giá trị đang có (cùng luật với Module_DongBoKhenThuong)
        private static bool KhongGhiDeBangRong(string cot) => cot is "HoVaTen" or "DonVi";

        private static int _phienBanBaNhat;
        /// <summary>
        /// Tăng mỗi lần bảng Ba nhất / Sổ vàng được ghi từ NGOÀI trang Ba nhất (đồng bộ từ Form2_2_PhanLoai_DanhSach, nhập Excel):
        /// Form5_2_BaNhat_QuanLy / Form5_3_BaNhat_SoVang dựa vào đó để nạp lại lưới đang giữ trong RAM.
        /// </summary>
        public static int PhienBanBaNhat => Volatile.Read(ref _phienBanBaNhat);
        public static void BaoBaNhatDaDoi() => Interlocked.Increment(ref _phienBanBaNhat);
        // Mỗi lúc chỉ 1 lượt: lượt sau luôn đọc Form2_2_PhanLoai_DanhSach SAU khi lượt trước ghi xong
        private static readonly Lock _khoa = new();

        /// <summary>Chạy ở luồng nền cho chế độ đang dùng. <paramref name="soHieu"/> = null: đối chiếu mọi người.</summary>
        public static Task<KetQua> DongBoNenAsync(IReadOnlyCollection<string>? soHieu = null)
        {
            // Chụp chế độ + đường dẫn ngay trên luồng gọi
            string csdl2 = Module_DanduongGPS.DuongDanCSDL2, csdl4 = Module_DanduongGPS.DuongDanCSDL4;
            var cheDo = Module_CheDoDoiTuong.Hien;
            return Task.Run(() =>
            {
                var kq = DongBo(csdl2, csdl4, cheDo, soHieu);
                if (kq.TongSoDong > 0) Module_DataCache.Clear();   // các trang khác nạp lại ở lần mở kế tiếp
                foreach (string loi in kq.Loi) System.Diagnostics.Debug.WriteLine("[DongBoThongTin] " + loi);
                return kq;
            });
        }

        public static KetQua DongBo(string csdl2, string csdl4, CheDoDoiTuong cheDo, IReadOnlyCollection<string>? soHieu = null)
        {
            lock (_khoa)
            {
                var kq = new KetQua();
                HashSet<string>? chiLay = soHieu == null
                    ? null
                    : new HashSet<string>(soHieu.Select(Module_DongBoThiDua.ChuanHoa).Where(s => s.Length > 0), StringComparer.Ordinal);
                if (chiLay is { Count: 0 } || !File.Exists(csdl2)) return kq;
                Dictionary<string, string[]> goc;
                try { goc = DocPhanLoai(csdl2, Module_CheDoDoiTuong.DanhSach(cheDo), chiLay); }
                catch (Exception ex) { kq.Loi.Add("Đọc Form2_2_PhanLoai_DanhSach: " + ex.Message); return kq; }
                if (goc.Count == 0) return kq;

                // Một bảng lỗi (CSDL đang khóa...) không chặn các bảng còn lại
                int Thu(string csdl, string bang, string[] cot)
                {
                    try { return File.Exists(csdl) ? CapNhatBang(csdl, bang, cot, goc) : 0; }
                    catch (Exception ex) { kq.Loi.Add($"{bang}: {ex.Message}"); return 0; }
                }
                kq.BaNhat = Thu(csdl2, Module_CheDoDoiTuong.BaNhat(cheDo), CotBaNhat);
                if (kq.BaNhat > 0) BaoBaNhatDaDoi();
                kq.ThiDua = Thu(csdl4, Module_CheDoDoiTuong.ThiDuaThang(cheDo), CotTomTat);
                kq.KhenThuong = Thu(csdl4, Module_CheDoDoiTuong.KhenThuongNguoi(cheDo), CotTomTat);
                return kq;
            }
        }

        /// <summary>Số hiệu (đã chuẩn hóa) -> bản mã các cột theo thứ tự <see cref="CotBaNhat"/>.</summary>
        private static Dictionary<string, string[]> DocPhanLoai(string csdl2, string bang, HashSet<string>? chiLay)
        {
            var kq = new Dictionary<string, string[]>(StringComparer.Ordinal);
            var trung = new HashSet<string>(StringComparer.Ordinal);
            using var cn = Module_KetNoiCSDL.MoKetNoi(csdl2, chiDoc: true, pooling: false);
            using var cmd = cn.CreateCommand();
            cmd.CommandText = $"SELECT SoHieu, {string.Join(", ", CotBaNhat)} FROM {bang}";
            using var rd = cmd.ExecuteReader();
            while (rd.Read())
            {
                string khoa = Module_DongBoThiDua.ChuanHoa(Module_DongBoThiDua.GiaiMaAnToan(Chu(rd, 0)));
                if (khoa.Length == 0 || (chiLay != null && !chiLay.Contains(khoa))) continue;
                var v = new string[CotBaNhat.Length];
                for (int i = 0; i < v.Length; i++) v[i] = Chu(rd, i + 1);
                if (!kq.TryAdd(khoa, v)) trung.Add(khoa);
            }
            foreach (string k in trung) kq.Remove(k);
            return kq;
        }

        private static int CapNhatBang(string csdl, string bang, string[] cot, Dictionary<string, string[]> goc)
        {
            using var cn = Module_KetNoiCSDL.MoKetNoi(csdl, khongTaoMoi: true, pooling: false);
            if (!Module_HeThong.TonTaiBang(cn, null, bang)) return 0;
            var viTri = cot.Select(c => Array.IndexOf(CotBaNhat, c)).ToArray();
            var canGhi = new List<(long RowId, string[] GiaTri)>();
            using (var cmd = cn.CreateCommand())
            {
                cmd.CommandText = $"SELECT rowid, SoHieu, {string.Join(", ", cot)} FROM \"{bang}\"";
                using var rd = cmd.ExecuteReader();
                while (rd.Read())
                {
                    string khoa = Module_DongBoThiDua.ChuanHoa(Module_DongBoThiDua.GiaiMaAnToan(Chu(rd, 1)));
                    if (khoa.Length == 0 || !goc.TryGetValue(khoa, out var moi)) continue;
                    var giaTri = new string[cot.Length];
                    bool khac = false;
                    for (int i = 0; i < cot.Length; i++)
                    {
                        string cu = Chu(rd, i + 2), ma = moi[viTri[i]];
                        giaTri[i] = cu;
                        if (string.Equals(cu, ma, StringComparison.Ordinal)) continue;
                        string roMoi = Module_DongBoThiDua.GiaiMaAnToan(ma);
                        if (roMoi.Length == 0 && (KhongGhiDeBangRong(cot[i]) || Module_BaoMatAES.LaChuoiMa(ma.TrimStart()))) continue;   // trống / ô nguồn hỏng
                        // Khác bản mã nhưng cùng nội dung (chỉ khác IV) thì không ghi
                        if (string.Equals(Module_DongBoThiDua.GiaiMaAnToan(cu), roMoi, StringComparison.Ordinal)) continue;
                        giaTri[i] = ma;   // chép nguyên bản mã của Form2_2_PhanLoai_DanhSach
                        khac = true;
                    }
                    if (khac) canGhi.Add((rd.GetInt64(0), giaTri));
                }
            }
            if (canGhi.Count == 0) return 0;
            using var tran = cn.BeginTransaction();
            using var ghi = cn.CreateCommand();
            ghi.Transaction = tran;
            ghi.CommandText = $"UPDATE \"{bang}\" SET {string.Join(", ", cot.Select((c, i) => $"{c} = @p{i}"))} WHERE rowid = @id";
            var p = cot.Select((_, i) => ghi.Parameters.Add($"@p{i}", SqliteType.Text)).ToArray();
            var pId = ghi.Parameters.Add("@id", SqliteType.Integer);
            foreach (var (rowId, giaTri) in canGhi)
            {
                for (int i = 0; i < p.Length; i++) p[i].Value = giaTri[i];
                pId.Value = rowId;
                ghi.ExecuteNonQuery();
            }
            tran.Commit();
            return canGhi.Count;
        }

        private static string Chu(SqliteDataReader rd, int i) =>
            rd.IsDBNull(i) ? "" : Convert.ToString(rd.GetValue(i), System.Globalization.CultureInfo.InvariantCulture) ?? "";
    }
}

// ════════════════════ Phần gộp từ Module_DongBoThiDua.cs (2026-11-30) ════════════════════
///Hổ trợ dịch vụ chuyển dữ liệu tù form6 sang form15 thông qua form17 (xuất dữ liệu sang thống kê) và ngược lại.
///
// Quy tắc "cùng một người" dùng CHUNG cho Form3_2_ThiDua_CaNhan (Đồng bộ CSDL2 -> CSDL4) và Form2_6_PhanLoai_XuatSangThongKe (Xuất dữ liệu sang thống kê).
// Trước đây mỗi nơi tự ghép theo một khóa khác nhau (Form3_2_ThiDua_CaNhan: chỉ Số hiệu và GỘP người trùng; Form2_6_PhanLoai_XuatSangThongKe: Họ tên + Số hiệu
// nhưng bảng tra chỉ dựng 1 lần) nên 2 chức năng "đạp chân nhau": thiếu người hoặc tạo thêm dòng trùng.
namespace PhanMemThiDua2026
{
    internal static class Module_DongBoThiDua
    {
        /// <summary>Một người ở dạng BẢN RÕ (đã giải mã).</summary>
        public readonly record struct Nguoi(string Ht, string Sh, string Dv);
        /// <summary>
        /// Giải mã không bao giờ ném lỗi. GiaiMa trả "" khi không giải được:
        ///  - chuỗi KHÔNG mang tiền tố bản mã (dữ liệu cũ chưa mã hóa) => dùng lại chuỗi gốc;
        ///  - chuỗi mang tiền tố bản mã (v2|/v5|) mà giải thất bại (bản mã hỏng) => trả "" (không dùng bản mã làm khóa/giá trị nghiệp vụ).
        /// </summary>
        public static string GiaiMaAnToan(string? giaTri)
        {
            if (string.IsNullOrWhiteSpace(giaTri)) return string.Empty;
            try
            {
                string kq = Module_BaoMatAES.GiaiMa(giaTri);
                if (!string.IsNullOrEmpty(kq)) return kq.Trim();
                return Module_BaoMatAES.LaChuoiMa(giaTri.TrimStart()) ? string.Empty : giaTri.Trim();
            }
            catch { return Module_BaoMatAES.LaChuoiMa(giaTri.TrimStart()) ? string.Empty : giaTri.Trim(); }
        }
        /// <summary>Dòng không có cả Họ tên lẫn Số hiệu thì bỏ qua (giữ đúng luật cũ của Form3_2_ThiDua_CaNhan).</summary>
        public static bool BoQua(string ht, string sh) => string.IsNullOrWhiteSpace(ht) && string.IsNullOrWhiteSpace(sh);
        // Chuẩn hóa CHỈ để so sánh: Unicode NFC, bỏ khoảng trắng thừa/lạ (NBSP, zero-width...), không phân biệt hoa/thường.
        internal static string ChuanHoa(string? s)
        {
            if (string.IsNullOrWhiteSpace(s)) return string.Empty;
            string t = s.Normalize(NormalizationForm.FormC);
            var sb = new StringBuilder(t.Length);
            bool cach = false;
            foreach (char c in t)
            {
                if (char.IsWhiteSpace(c) || c == '​' || c == '‌' || c == '‍' || c == '﻿')
                {
                    cach = sb.Length > 0;
                    continue;
                }
                if (cach) { sb.Append(' '); cach = false; }
                sb.Append(c);
            }
            return sb.ToString().ToUpperInvariant();
        }
        /// <summary>Có Số hiệu thì Số hiệu là khóa; chưa có (tân binh mới) thì dùng Họ tên + Đơn vị.</summary>
        public static string TaoKey(string ht, string sh, string dv)
        {
            string s = ChuanHoa(sh);
            return s.Length > 0 ? "SH|" + s : "TEN|" + ChuanHoa(ht) + "|" + ChuanHoa(dv);
        }
        /// <summary>
        /// Ghép MỘT-MỘT: mỗi dòng nguồn (CSDL2) nhận tối đa 1 dòng đích (CSDL4) và mỗi dòng đích chỉ được nhận 1 lần.
        /// Trả mảng cùng độ dài nguồn: chỉ số dòng đích, hoặc -1 nếu đích chưa có (cần thêm mới).
        /// <paramref name="dichDaGhep"/>[j] = true nếu dòng đích j đã có nguồn (false => dòng đích "mồ côi").
        /// Nhiều người trùng Số hiệu: ưu tiên ghép cùng Họ tên; còn dư thì ghép theo thứ tự xuất hiện (ID tăng dần).
        /// => 6.000 dòng nguồn luôn ra đúng 6.000 dòng đích, chạy bao nhiêu lần cũng không sinh thêm dòng.
        /// </summary>
        public static int[] GhepMotMot(IReadOnlyList<Nguoi> nguon, IReadOnlyList<Nguoi> dich, out bool[] dichDaGhep)
        {
            var theoKey = new Dictionary<string, List<int>>(dich.Count, StringComparer.Ordinal);
            var tenDich = new string[dich.Count];
            for (int j = 0; j < dich.Count; j++)
            {
                var d = dich[j];
                tenDich[j] = ChuanHoa(d.Ht);
                string k = TaoKey(d.Ht, d.Sh, d.Dv);
                if (!theoKey.TryGetValue(k, out var ds)) theoKey[k] = ds = new List<int>(1);
                ds.Add(j);
            }
            var ketQua = new int[nguon.Count];
            var daDung = new bool[dich.Count];
            var keyNguon = new string[nguon.Count];
            var luot2 = new List<int>();
            // Lượt 1: cùng khóa + cùng Họ tên
            for (int i = 0; i < nguon.Count; i++)
            {
                ketQua[i] = -1;
                var n = nguon[i];
                string k = keyNguon[i] = TaoKey(n.Ht, n.Sh, n.Dv);
                int tim = -1;
                if (theoKey.TryGetValue(k, out var ds))
                {
                    string ten = ChuanHoa(n.Ht);
                    foreach (int j in ds)
                        if (!daDung[j] && tenDich[j] == ten) { tim = j; break; }
                }
                if (tim >= 0) { ketQua[i] = tim; daDung[tim] = true; }
                else luot2.Add(i);
            }
            // Lượt 2: cùng khóa nhưng khác Họ tên (đổi tên / trùng Số hiệu) => lấy dòng đích còn rảnh đầu tiên
            foreach (int i in luot2)
            {
                if (!theoKey.TryGetValue(keyNguon[i], out var ds)) continue;
                foreach (int j in ds)
                    if (!daDung[j]) { ketQua[i] = j; daDung[j] = true; break; }
            }
            dichDaGhep = daDung;
            return ketQua;
        }
    }
}

// ════════════════════ Phần gộp từ Module_DongBoKhenThuong.cs (2026-11-30) ════════════════════
namespace PhanMemThiDua2026
{
    /// <summary>
    /// Danh sách người của phần KHEN THƯỞNG (bảng ThongKeCBCS_DuocKhenThuong, CSDL4), tách hẳn khỏi phần thi đua (ThiDuaThang).
    /// Quy tắc (Form2_2_PhanLoai_DanhSach là gốc duy nhất, Số hiệu là khóa duy nhất):
    ///  - Số hiệu có trong DanhSach (Form2_2_PhanLoai_DanhSach)      => có 1 dòng, "Đang công tác", họ tên/đơn vị lấy theo Form2_2_PhanLoai_DanhSach.
    ///  - Số hiệu không còn trong DanhSach        => giữ dòng (giữ giấy khen), chuyển "Chuyển công tác".
    ///  - Số hiệu chỉ còn ở giấy khen (vd. vừa khôi phục) => tạo dòng từ thông tin trên giấy khen, "Chuyển công tác".
    ///  - Mỗi Số hiệu chỉ 1 dòng (dòng trùng do dữ liệu cũ được gộp); SoLuong_Khen = số giấy khen thực tế.
    /// Không bao giờ xóa giấy khen. Chỉ ghi khi có khác biệt (CSDL không đổi thì tệp không bị chạm).
    /// </summary>
    internal static class Module_DongBoKhenThuong
    {
        /// <summary>So Số hiệu: bỏ khoảng trắng 2 đầu, không phân biệt hoa/thường (đúng cách Form4_6_KhenThuong_ChiTiet vẫn so).</summary>
        public static readonly StringComparer SoSanhSoHieu = StringComparer.OrdinalIgnoreCase;
        public sealed class NguoiPhanLoai
        {
            public string HoTen = "", DonVi = "", GhiChu = "";
            public int Stt = int.MaxValue;
        }
        /// <summary>Tóm tắt giấy khen của 1 Số hiệu (đọc sẵn ở nơi gọi).</summary>
        public sealed class GiayKhenTom
        {
            public int SoLuong;
            public string RawHoTen = "", RawSoHieu = "", RawDonVi = "";   // bản mã nguyên gốc của giấy khen đầu tiên
        }
        /// <summary>Một dòng của danh sách khen thưởng sau đồng bộ (bản rõ).</summary>
        public sealed class NguoiKhenThuong
        {
            public long Id;
            public string SoHieu = "", HoTen = "", DonVi = "", GhiChu = "";
        }
        public sealed class KetQua
        {
            public List<NguoiKhenThuong> DanhSach = new();
            public int Them, CapNhat, GopTrung;
            public bool DaGhi;
        }
        private sealed class DongCu
        {
            public long RowId;
            public string Sh = "", Ht = "", Dv = "", Tt = "", GhiChu = "", RawGhiChu = "";
            public int SoLuong;
        }
        internal static string GiaiMa(string? s)
        {
            if (string.IsNullOrWhiteSpace(s)) return "";
            string kq = Module_BaoMatAES.GiaiMa(s);   // có bộ đệm: Form4_2_KhenThuong_CaNhan nạp lại danh sách này nhiều lần
            if (!string.IsNullOrEmpty(kq)) return kq.Trim();
            return Module_BaoMatAES.LaChuoiMa(s) ? "" : s.Trim();   // bản mã hỏng: coi như rỗng, không lấy bản mã làm số hiệu
        }
        private static string Doc(SqliteDataReader rd, int i) => rd.IsDBNull(i) ? "" : (Convert.ToString(rd.GetValue(i), CultureInfo.InvariantCulture) ?? "");
        /// <summary>
        /// Đối chiếu danh sách khen thưởng với Form2_2_PhanLoai_DanhSach và trả về danh sách cuối cùng.
        /// <paramref name="cheDo"/>: chế độ của <paramref name="form6"/> và <paramref name="giayKhen"/>, nơi gọi chụp 1 lần trước khi đọc. Không hỏi lại
        /// chế độ đang chạy ở đây: người dùng đổi chế độ giữa chừng thì người của chế độ này bị ghi sang bảng của chế độ kia.
        /// <paramref name="choPhepGhi"/> = false (hoặc ghi lỗi do CSDL đang khóa): chỉ tính trên RAM, không ghi gì.
        /// </summary>
        public static KetQua DongBo(SqliteConnection cn4, CheDoDoiTuong cheDo, IReadOnlyDictionary<string, NguoiPhanLoai> form6,
            IReadOnlyDictionary<string, GiayKhenTom> giayKhen, bool choPhepGhi, CancellationToken ct = default)
        {
            if (choPhepGhi)
            {
                try { return ChayMotLan(cn4, cheDo, form6, giayKhen, ghi: true, ct); }
                catch (SqliteException ex)
                {
                    System.Diagnostics.Debug.WriteLine("[DongBoKhenThuong] Không ghi được, chỉ đối chiếu trên RAM: " + ex.Message);
                }
            }
            return ChayMotLan(cn4, cheDo, form6, giayKhen, ghi: false, ct);
        }
        private static KetQua ChayMotLan(SqliteConnection cn4, CheDoDoiTuong cheDo, IReadOnlyDictionary<string, NguoiPhanLoai> form6,
            IReadOnlyDictionary<string, GiayKhenTom> giayKhen, bool ghi, CancellationToken ct)
        {
            string ttDang = Module_HeThong.TT_DANG_CONG_TAC, ttChuyen = Module_HeThong.TT_CHUYEN_CONG_TAC;
            string bang = Module_CheDoDoiTuong.KhenThuongNguoi(cheDo);
            using var tran = ghi ? cn4.BeginTransaction() : null;
            try
            {
                if (ghi) Module_BangKhenThuong.DamBao(cn4, tran, cheDo);
                // 1. Đọc bảng hiện có, gộp dòng trùng Số hiệu (giữ dòng có rowid nhỏ nhất)
                var theoSoHieu = new Dictionary<string, DongCu>(SoSanhSoHieu);
                var thuTu = new List<DongCu>();
                var rowIdCanXoa = new List<long>();
                var ghiChuCanGop = new List<DongCu>();
                bool coBang;
                using (var cmdCo = new SqliteCommand($"SELECT 1 FROM sqlite_master WHERE type='table' AND name='{bang}' LIMIT 1", cn4, tran))
                    coBang = cmdCo.ExecuteScalar() != null;
                if (coBang)
                using (var cmd = new SqliteCommand($"SELECT rowid, HoVaTen, SoHieu, DonVi, TinhTrang, SoLuong_Khen, GhiChu_Khen FROM {bang} ORDER BY rowid", cn4, tran))
                using (var rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        ct.ThrowIfCancellationRequested();
                        string sh = GiaiMa(Doc(rd, 2));
                        if (sh.Length == 0) continue;
                        string rawGc = Doc(rd, 6);
                        string gc = GiaiMa(rawGc);
                        if (theoSoHieu.TryGetValue(sh, out var chu))
                        {
                            rowIdCanXoa.Add(rd.GetInt64(0));
                            if (chu.GhiChu.Length == 0 && gc.Length > 0) { chu.GhiChu = gc; chu.RawGhiChu = rawGc; ghiChuCanGop.Add(chu); }
                            continue;
                        }
                        int.TryParse(Doc(rd, 5).Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int sl);
                        var d = new DongCu
                        {
                            RowId = rd.GetInt64(0), Sh = sh, Ht = GiaiMa(Doc(rd, 1)), Dv = GiaiMa(Doc(rd, 3)),
                            Tt = GiaiMa(Doc(rd, 4)), SoLuong = sl, GhiChu = gc, RawGhiChu = rawGc
                        };
                        theoSoHieu[sh] = d;
                        thuTu.Add(d);
                    }
                }
                var kq = new KetQua { GopTrung = rowIdCanXoa.Count };
                SqliteCommand? cmdCapNhat = null, cmdThem = null;
                if (ghi)
                {
                    cmdCapNhat = new SqliteCommand($"UPDATE {bang} SET HoVaTen=IFNULL(@ht, HoVaTen), DonVi=IFNULL(@dv, DonVi), TinhTrang=@tt, SoLuong_Khen=@sl, GhiChu_Khen=@gc WHERE rowid=@id", cn4, tran);
                    foreach (var p in new[] { "@ht", "@dv", "@tt", "@sl", "@gc" }) cmdCapNhat.Parameters.Add(p, SqliteType.Text);
                    cmdCapNhat.Parameters.Add("@id", SqliteType.Integer);
                    cmdThem = new SqliteCommand($"INSERT INTO {bang} (HoVaTen, SoHieu, DonVi, TinhTrang, SoLuong_Khen) VALUES (@ht, @sh, @dv, @tt, @sl); SELECT last_insert_rowid();", cn4, tran);
                    foreach (var p in new[] { "@ht", "@sh", "@dv", "@tt", "@sl" }) cmdThem.Parameters.Add(p, SqliteType.Text);
                }
                try
                {
                    if (ghi)
                    {
                        using var cmdXoa = new SqliteCommand($"DELETE FROM {bang} WHERE rowid=@id", cn4, tran);
                        var pId = cmdXoa.Parameters.Add("@id", SqliteType.Integer);
                        foreach (long id in rowIdCanXoa) { pId.Value = id; cmdXoa.ExecuteNonQuery(); }
                    }
                    int SoGiayKhen(string sh) => giayKhen.TryGetValue(sh, out var g) ? g.SoLuong : 0;
                    var gopGhiChu = new HashSet<DongCu>(ghiChuCanGop);
                    // 2. Dòng đã có: cập nhật tình trạng / họ tên / đơn vị theo Form2_2_PhanLoai_DanhSach, số lượng theo giấy khen thực tế
                    foreach (var d in thuTu)
                    {
                        ct.ThrowIfCancellationRequested();
                        bool trongPhanLoai = form6.TryGetValue(d.Sh, out var nguoi);
                        string ht = trongPhanLoai && nguoi!.HoTen.Length > 0 ? nguoi.HoTen : d.Ht;
                        string dv = trongPhanLoai && nguoi!.DonVi.Length > 0 ? nguoi.DonVi : d.Dv;
                        string tt = trongPhanLoai ? ttDang : ttChuyen;
                        int sl = SoGiayKhen(d.Sh);
                        bool doiTen = !string.Equals(ht, d.Ht, StringComparison.Ordinal);
                        bool doiDv = !string.Equals(dv, d.Dv, StringComparison.Ordinal);
                        bool khac = doiTen || doiDv || !string.Equals(tt, d.Tt, StringComparison.Ordinal) || sl != d.SoLuong || gopGhiChu.Contains(d);
                        if (khac)
                        {
                            kq.CapNhat++;
                            if (cmdCapNhat != null)
                            {
                                // NULL = giữ nguyên ô: không đổi thì không mã hóa lại, ô hỏng (giải ra rỗng) không bị ghi rỗng đè lên
                                cmdCapNhat.Parameters["@ht"].Value = doiTen ? Module_BaoMatAES.MaHoa(ht) : DBNull.Value;
                                cmdCapNhat.Parameters["@dv"].Value = doiDv ? Module_BaoMatAES.MaHoa(dv) : DBNull.Value;
                                cmdCapNhat.Parameters["@tt"].Value = tt;
                                cmdCapNhat.Parameters["@sl"].Value = sl.ToString(CultureInfo.InvariantCulture);
                                cmdCapNhat.Parameters["@gc"].Value = string.IsNullOrEmpty(d.RawGhiChu) ? DBNull.Value : d.RawGhiChu;
                                cmdCapNhat.Parameters["@id"].Value = d.RowId;
                                cmdCapNhat.ExecuteNonQuery();
                            }
                        }
                        kq.DanhSach.Add(new NguoiKhenThuong { Id = d.RowId, SoHieu = d.Sh, HoTen = ht, DonVi = dv, GhiChu = d.GhiChu });
                    }
                    long idTam = long.MaxValue;   // dòng chỉ có trên RAM (không ghi được): ID tạm, xếp sau cùng
                    // 3. Người có trong Form2_2_PhanLoai_DanhSach mà chưa có dòng => thêm "Đang công tác"
                    foreach (var kv in form6)
                    {
                        ct.ThrowIfCancellationRequested();
                        if (theoSoHieu.ContainsKey(kv.Key)) continue;
                        long id = idTam--;
                        if (cmdThem != null)
                        {
                            cmdThem.Parameters["@ht"].Value = Module_BaoMatAES.MaHoa(kv.Value.HoTen);
                            cmdThem.Parameters["@sh"].Value = Module_BaoMatAES.MaHoa(kv.Key);
                            cmdThem.Parameters["@dv"].Value = Module_BaoMatAES.MaHoa(kv.Value.DonVi);
                            cmdThem.Parameters["@tt"].Value = ttDang;
                            cmdThem.Parameters["@sl"].Value = SoGiayKhen(kv.Key).ToString(CultureInfo.InvariantCulture);
                            id = Convert.ToInt64(cmdThem.ExecuteScalar(), CultureInfo.InvariantCulture);
                        }
                        kq.Them++;
                        theoSoHieu[kv.Key] = new DongCu { RowId = id, Sh = kv.Key };
                        kq.DanhSach.Add(new NguoiKhenThuong { Id = id, SoHieu = kv.Key, HoTen = kv.Value.HoTen, DonVi = kv.Value.DonVi });
                    }
                    // 4. Số hiệu chỉ còn ở giấy khen (không có trong Form2_2_PhanLoai_DanhSach, chưa có dòng) => thêm "Chuyển công tác"
                    foreach (var kv in giayKhen)
                    {
                        ct.ThrowIfCancellationRequested();
                        if (theoSoHieu.ContainsKey(kv.Key)) continue;
                        long id = idTam--;
                        var g = kv.Value;
                        if (cmdThem != null)
                        {
                            cmdThem.Parameters["@ht"].Value = g.RawHoTen;
                            cmdThem.Parameters["@sh"].Value = g.RawSoHieu.Length > 0 ? g.RawSoHieu : Module_BaoMatAES.MaHoa(kv.Key);
                            cmdThem.Parameters["@dv"].Value = g.RawDonVi;
                            cmdThem.Parameters["@tt"].Value = ttChuyen;
                            cmdThem.Parameters["@sl"].Value = g.SoLuong.ToString(CultureInfo.InvariantCulture);
                            id = Convert.ToInt64(cmdThem.ExecuteScalar(), CultureInfo.InvariantCulture);
                        }
                        kq.Them++;
                        theoSoHieu[kv.Key] = new DongCu { RowId = id, Sh = kv.Key };
                        kq.DanhSach.Add(new NguoiKhenThuong { Id = id, SoHieu = kv.Key, HoTen = GiaiMa(g.RawHoTen), DonVi = GiaiMa(g.RawDonVi) });
                    }
                }
                finally
                {
                    cmdCapNhat?.Dispose();
                    cmdThem?.Dispose();
                }
                if (tran != null)
                {
                    kq.DaGhi = kq.Them > 0 || kq.CapNhat > 0 || kq.GopTrung > 0;
                    if (kq.DaGhi) tran.Commit(); else tran.Rollback();
                }
                return kq;
            }
            catch
            {
                try { tran?.Rollback(); } catch { }
                throw;
            }
        }
    }
}
