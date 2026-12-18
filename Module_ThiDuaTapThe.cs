// TÓM TẮT MODULE Module_ThiDuaTapThe (tự sinh bằng công cụ quét Roslyn E:\25. TomTatModule, không sửa tay, chạy lại công cụ để cập nhật)
// Khai báo: Module_ThiDuaTapThe (static class)
// Được dùng ở 7 tệp: 3 form, 4 module.
//    Các form gọi: Form2_2_PhanLoai_DanhSach, Form3_3_ThiDua_TapThe, Form3_5_ThiDua_TapTheNamCu
//    Các module gọi: Module_DamBaoCauTruc, Module_NapKetQuaTuDonVi, Module_TenCotKhongDau, Module_XuatNhapDuLieuThiDua
//
// 1. Hằng Bang được dùng ở 1 tệp:
//    - Module_DamBaoCauTruc, trong hàm: DamBaoCSDL4
//
// 2. Hàm BangTenDonVi.CoTen được gọi ở 1 tệp:
//    - Form2_2_PhanLoai_DanhSach, trong hàm: ChayNhapDuLieuTuFileExcelAsync
//
// 3. Hàm BoSungCotDonVi được gọi ở 2 tệp:
//    - Form3_5_ThiDua_TapTheNamCu, trong hàm: LuuDuLieuLichSu
//    - Module_TenCotKhongDau, trong hàm: ChuanHoaTatCa
//
// 4. Biến CacKy được dùng ở 2 tệp:
//    - Form3_3_ThiDua_TapThe, trong hàm: LoadBangThongKe, _headerMapBangThongKe, kryptonButton_XuatTepExcel_Click
//    - Form3_5_ThiDua_TapTheNamCu, trong hàm: DongBoTheoOChon, TaiDuLieuVaoDataGridView, XuatTepExcel
//
// 5. Hằng CotDonVi được dùng ở 1 tệp:
//    - Module_XuatNhapDuLieuThiDua, trong hàm: GhiTapTheVoi
//
// 6. Hàm DamBaoBang được gọi ở 3 tệp:
//    - Form3_3_ThiDua_TapThe, trong hàm: DamBaoBangThongKeTonTai
//    - Module_DamBaoCauTruc, trong hàm: DamBaoCSDL4
//    - Module_XuatNhapDuLieuThiDua, trong hàm: GhiTapTheVoi
//
// 7. Thuộc tính Ddl được dùng ở 1 tệp:
//    - Module_DamBaoCauTruc, trong hàm: DamBaoCSDL4
//
// 8. Hàm DocDongHienThi được gọi ở 2 tệp:
//    - Form3_3_ThiDua_TapThe, trong hàm: LoadBangThongKe
//    - Form3_5_ThiDua_TapTheNamCu, trong hàm: TaiDuLieuVaoDataGridView
//
// 9. Hàm DocTuExcel được gọi ở 2 tệp:
//    - Form2_2_PhanLoai_DanhSach, trong hàm: ChayNhapDuLieuTuFileExcelAsync
//    - Module_NapKetQuaTuDonVi, trong hàm: NapAsync
//
// 10. Lớp DongHienThi được dùng ở 2 tệp:
//    - Form3_3_ThiDua_TapThe, trong hàm: LoadBangThongKe
//    - Form3_5_ThiDua_TapTheNamCu, trong hàm: TaiDuLieuVaoDataGridView
//
// 11. Thuộc tính DongHienThi.GiaTri được dùng ở 2 tệp:
//    - Form3_3_ThiDua_TapThe, trong hàm: LoadBangThongKe
//    - Form3_5_ThiDua_TapTheNamCu, trong hàm: TaiDuLieuVaoDataGridView
//
// 12. Thuộc tính DongHienThi.Khoa được dùng ở 2 tệp:
//    - Form3_3_ThiDua_TapThe, trong hàm: LoadBangThongKe
//    - Form3_5_ThiDua_TapTheNamCu, trong hàm: TaiDuLieuVaoDataGridView
//
// 13. Thuộc tính DongHienThi.Ten được dùng ở 2 tệp:
//    - Form3_3_ThiDua_TapThe, trong hàm: LoadBangThongKe
//    - Form3_5_ThiDua_TapTheNamCu, trong hàm: TaiDuLieuVaoDataGridView
//
// 14. Hàm Ghi được gọi ở 2 tệp:
//    - Form3_3_ThiDua_TapThe, trong hàm: kryptonButton1_CapNhat_Click
//    - Form3_5_ThiDua_TapTheNamCu, trong hàm: LuuDuLieuLichSu
//
// 15. Hàm GhiKetQuaTep được gọi ở 2 tệp:
//    - Form2_2_PhanLoai_DanhSach, trong hàm: ChayNhapDuLieuTuFileExcelAsync
//    - Module_NapKetQuaTuDonVi, trong hàm: NapThiDuaTapThe
//
// 16. Hằng IdDonViChinh được dùng ở 1 tệp:
//    - Module_XuatNhapDuLieuThiDua, trong hàm: GhiTapTheVoi
//
// 17. Lớp KetQuaDonVi được dùng ở 2 tệp:
//    - Form2_2_PhanLoai_DanhSach, trong hàm: ChayNhapDuLieuTuFileExcelAsync
//    - Module_NapKetQuaTuDonVi, trong hàm: NapAsync, NapThiDuaTapThe
//
// 18. Thuộc tính KetQuaDonVi.DonVi được dùng ở 2 tệp:
//    - Form2_2_PhanLoai_DanhSach, trong hàm: ChayNhapDuLieuTuFileExcelAsync
//    - Module_NapKetQuaTuDonVi, trong hàm: NapThiDuaTapThe
//
// 19. Thuộc tính KetQuaDonVi.PhanLoai được dùng ở 2 tệp:
//    - Form2_2_PhanLoai_DanhSach, trong hàm: ChayNhapDuLieuTuFileExcelAsync
//    - Module_NapKetQuaTuDonVi, trong hàm: NapThiDuaTapThe
//
// 20. Hàm LayBoDoiChieu được gọi ở 1 tệp:
//    - Module_XuatNhapDuLieuThiDua, trong hàm: GhiTapTheVoi
//
// 21. Hàm PhanTichKetQuaTep được gọi ở 2 tệp:
//    - Form2_2_PhanLoai_DanhSach, trong hàm: ChayNhapDuLieuTuFileExcelAsync
//    - Module_NapKetQuaTuDonVi, trong hàm: NapThiDuaTapThe
//
// 22. Lớp PhanTichTep được dùng ở 2 tệp:
//    - Form2_2_PhanLoai_DanhSach, trong hàm: ChayNhapDuLieuTuFileExcelAsync
//    - Module_NapKetQuaTuDonVi, trong hàm: NapThiDuaTapThe
//
// 23. Thuộc tính PhanTichTep.BangTen được dùng ở 1 tệp:
//    - Form2_2_PhanLoai_DanhSach, trong hàm: ChayNhapDuLieuTuFileExcelAsync
//
// 24. Thuộc tính PhanTichTep.DonVi được dùng ở 2 tệp:
//    - Form2_2_PhanLoai_DanhSach, trong hàm: ChayNhapDuLieuTuFileExcelAsync
//    - Module_NapKetQuaTuDonVi, trong hàm: NapThiDuaTapThe
//
// 25. Thuộc tính PhanTichTep.Ky được dùng ở 1 tệp:
//    - Module_NapKetQuaTuDonVi, trong hàm: NapThiDuaTapThe
//
// 26. Thuộc tính PhanTichTep.Loi được dùng ở 2 tệp:
//    - Form2_2_PhanLoai_DanhSach, trong hàm: ChayNhapDuLieuTuFileExcelAsync
//    - Module_NapKetQuaTuDonVi, trong hàm: NapThiDuaTapThe
//
// 27. Hàm TimDonVi được gọi ở 1 tệp:
//    - Module_XuatNhapDuLieuThiDua, trong hàm: GhiTapTheVoi
//
// 28. Biến ValueTuple.Cot được dùng ở 2 tệp:
//    - Form3_3_ThiDua_TapThe, trong hàm: LoadBangThongKe, _headerMapBangThongKe, kryptonButton_XuatTepExcel_Click
//    - Form3_5_ThiDua_TapTheNamCu, trong hàm: DongBoTheoOChon, TaiDuLieuVaoDataGridView, XuatTepExcel
//
// 29. Biến ValueTuple.TieuDe được dùng ở 2 tệp:
//    - Form3_3_ThiDua_TapThe, trong hàm: _headerMapBangThongKe, kryptonButton_XuatTepExcel_Click
//    - Form3_5_ThiDua_TapTheNamCu, trong hàm: DongBoTheoOChon, XuatTepExcel
// HẾT TÓM TẮT MODULE Module_ThiDuaTapThe
using ClosedXML.Excel;
using Microsoft.Data.Sqlite;
namespace PhanMemThiDua2026
{
    /// <summary>
    /// Kết quả phân loại thi đua tập thể (csdl4 + tệp năm cũ, bảng ThongKe_PhanLoaiTapThe_CBCS).
    /// Dòng ID = 1: đơn vị cấp trên (cột DonVi trống) — Form2_6_PhanLoai_XuatSangThongKe, Form3_6_ThiDua_XemTapTheNamCu, Form3_5_ThiDua_TapTheNamCu đọc/ghi đúng dòng này.
    /// Mỗi đơn vị trực thuộc 1 dòng riêng (DonVi mã hóa), chỉ tạo khi có kết quả; xóa hết kết quả thì bỏ dòng.
    /// </summary>
    internal static class Module_ThiDuaTapThe
    {
        public const string Bang = Module_CheDoDoiTuong.CBCS_PhanLoaiTapThe;
        public const string CotDonVi = "DonVi";
        public const long IdDonViChinh = 1;
        /// <summary>Các kỳ xét theo đúng thứ tự hiển thị: tên cột CSDL và tiêu đề.</summary>
        public static readonly IReadOnlyList<(string Cot, string TieuDe)> CacKy = new[]
        {
            ("Thang_12_Nam_Cu", "Tháng 12 (Năm cũ)"),
            ("Thang_1", "Tháng 1"), ("Thang_2", "Tháng 2"), ("Thang_3", "Tháng 3"), ("Thang_4", "Tháng 4"), ("Thang_5", "Tháng 5"),
            ("Sau_Thang_Dau_Nam", "6 Tháng đầu năm"),
            ("Thang_6", "Tháng 6"), ("Thang_7", "Tháng 7"), ("Thang_8", "Tháng 8"), ("Thang_9", "Tháng 9"),
            ("Thang_10", "Tháng 10"), ("Thang_11", "Tháng 11"),
            ("TongKet_Nam", "Tổng kết năm")
        };
        /// <summary>1 dòng hiển thị: DonVi = "" là đơn vị cấp trên; GiaTri đã giải mã, cùng thứ tự với <see cref="CacKy"/>.</summary>
        public sealed record DongTapThe(string DonVi, string[] GiaTri);

        // ===================== LƯỢC ĐỒ =====================
        /// <summary>Tạo bảng nếu chưa có, bổ sung cột DonVi cho CSDL cũ và bảo đảm có dòng ID = 1.</summary>
        /// <summary>Lệnh tạo bảng (cũng là lược đồ chuẩn để Module_DamBaoCauTruc bổ sung cột còn thiếu).</summary>
        public static string Ddl => $"CREATE TABLE IF NOT EXISTS {Bang} (ID INTEGER NOT NULL, " +
            string.Join(", ", CacKy.Select(k => k.Cot + " TEXT")) +
            $", {CotDonVi} TEXT, PRIMARY KEY(ID AUTOINCREMENT));";
        public static void DamBaoBang(SqliteConnection cn)
        {
            using (var cmd = cn.CreateCommand())
            {
                cmd.CommandText = Ddl;
                cmd.ExecuteNonQuery();
            }
            BoSungCotDonVi(cn);
            using var chen = cn.CreateCommand();
            chen.CommandText = $"INSERT OR IGNORE INTO {Bang} (ID) VALUES ({IdDonViChinh});";
            chen.ExecuteNonQuery();
        }
        /// <summary>Bảng đã có mà thiếu cột DonVi thì thêm (dữ liệu cũ giữ nguyên). Chưa có bảng thì không làm gì.</summary>
        public static void BoSungCotDonVi(SqliteConnection cn)
        {
            using var cmd = cn.CreateCommand();
            cmd.CommandText = $"SELECT COUNT(*), COALESCE(SUM(name = '{CotDonVi}' COLLATE NOCASE), 0) FROM pragma_table_info('{Bang}');";
            using (var rd = cmd.ExecuteReader())
            {
                if (!rd.Read() || rd.GetInt64(0) == 0 || rd.GetInt64(1) > 0) return;
            }
            cmd.CommandText = $"ALTER TABLE {Bang} ADD COLUMN {CotDonVi} TEXT;";
            cmd.ExecuteNonQuery();
        }

        // ===================== ĐỌC =====================
        /// <summary>Đơn vị cấp trên (ID = 1) đứng đầu, sau đó các đơn vị trực thuộc đã có kết quả (theo ID).</summary>
        public static List<DongTapThe> Doc(SqliteConnection cn)
        {
            var chinh = new DongTapThe("", Enumerable.Repeat("", CacKy.Count).ToArray());
            var ketQua = new List<DongTapThe>();
            var daGap = new HashSet<string>(Module_DonVi.SoSanhBang);
            using var cmd = cn.CreateCommand();
            // Tệp năm cũ có thể chưa có cột DonVi (hoặc thiếu kỳ): đọc thành trống, không sửa tệp khi chỉ xem
            var coCot = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            cmd.CommandText = $"SELECT name FROM pragma_table_info('{Bang}')";
            using (var ds = cmd.ExecuteReader())
                while (ds.Read()) coCot.Add(ds.GetString(0));
            string Cot(string ten) => coCot.Contains(ten) ? ten : "NULL";
            cmd.CommandText = $"SELECT ID, {Cot(CotDonVi)}, {string.Join(", ", CacKy.Select(k => Cot(k.Cot)))} FROM {Bang} ORDER BY ID";
            using var rd = cmd.ExecuteReader();
            while (rd.Read())
            {
                long id = rd.GetInt64(0);
                string donVi = id == IdDonViChinh ? "" : GiaiMaO(rd, 1).Trim();
                // Dòng không phải ID = 1 mà không có tên đơn vị: dòng thừa, không thuộc đơn vị nào
                if (id != IdDonViChinh && (donVi.Length == 0 || !daGap.Add(donVi))) continue;
                var giaTri = new string[CacKy.Count];
                for (int i = 0; i < giaTri.Length; i++) giaTri[i] = GiaiMaO(rd, i + 2);
                if (id == IdDonViChinh) chinh = new DongTapThe("", giaTri);
                else ketQua.Add(new DongTapThe(donVi, giaTri));
            }
            ketQua.Insert(0, chinh);
            return ketQua;
        }
        /// <summary>
        /// Danh sách dòng của bảng: đơn vị cấp trên, rồi MỌI đơn vị đã khai báo (đúng thứ tự khai báo, bỏ BCH và chính
        /// đơn vị cấp trên), cuối cùng là đơn vị còn kết quả nhưng không còn trong danh sách khai báo (không giấu dữ liệu).
        /// </summary>
        public static List<DongTapThe> GhepDanhSach(IReadOnlyList<DongTapThe> daLuu, IEnumerable<string> donViKhaiBao, string tenDonViChinh,
            bool kemDonViKhongKhaiBao = true)
        {
            var theoTen = new Dictionary<string, DongTapThe>(Module_DonVi.SoSanhBang);
            foreach (var d in daLuu)
                if (d.DonVi.Length > 0) theoTen.TryAdd(d.DonVi, d);
            var ketQua = new List<DongTapThe>
            {
                daLuu.FirstOrDefault(d => d.DonVi.Length == 0) ?? new DongTapThe("", Enumerable.Repeat("", CacKy.Count).ToArray())
            };
            var daThem = new HashSet<string>(Module_DonVi.SoSanhBang);
            foreach (string khaiBao in donViKhaiBao)
            {
                string ten = (khaiBao ?? "").Trim();
                if (ten.Length == 0 || Module_DonVi.LaBCH(ten) || !daThem.Add(ten)) continue;
                if (theoTen.TryGetValue(ten, out var d)) ketQua.Add(d);
                else if (!Module_DonVi.CungDonVi(ten, tenDonViChinh))
                    ketQua.Add(new DongTapThe(ten, Enumerable.Repeat("", CacKy.Count).ToArray()));
            }
            if (kemDonViKhongKhaiBao)   // năm cũ: đơn vị đã bỏ khỏi khai báo mà còn kết quả thì vẫn hiện, không giấu dữ liệu
                foreach (var d in daLuu)
                    if (d.DonVi.Length > 0 && !daThem.Contains(d.DonVi)) ketQua.Add(d);
            return ketQua;
        }

        // ===================== KẾT QUẢ TỪ TỆP CỦA ĐƠN VỊ (sheet BAO_CAO_TONG_HOP do Form2_2_PhanLoai_DanhSach xuất) =====================
        /// <summary>B2 / B3 / B4 đã giải mã: tên đơn vị, phân loại đề nghị, tháng đề nghị. Ô trống hoặc không giải được = "".</summary>
        public sealed record KetQuaDonVi(string DonVi, string PhanLoai, string Thang);

        /// <summary>null: tệp không có sheet BAO_CAO_TONG_HOP hoặc sheet không có B2..B4 (tệp bản cũ).</summary>
        public static KetQuaDonVi? DocTuExcel(string duongDan)
        {
            using var stream = File.Open(duongDan, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            using var wb = new XLWorkbook(stream);
            var ws = wb.Worksheets.FirstOrDefault(x => x.Name.Equals("BAO_CAO_TONG_HOP", StringComparison.OrdinalIgnoreCase));
            if (ws == null) return null;
            string b2 = ws.Cell("B2").GetString().Trim(), b3 = ws.Cell("B3").GetString().Trim(), b4 = ws.Cell("B4").GetString().Trim();
            if (b2.Length == 0 && b3.Length == 0 && b4.Length == 0) return null;
            return new KetQuaDonVi(GiaiMaOExcel(b2), GiaiMaOExcel(b3), GiaiMaOExcel(b4));
        }
        // Ô Excel = lớp gia cố (v3) bọc ngoài bản mã CSDL (v5/v2) => bóc lần lượt 2 lớp
        private static string GiaiMaOExcel(string o)
        {
            string s = Module_BaoMatAES.GiaiMaNhanDang(o);
            if (Module_BaoMatAES.LaChuoiMa(s)) s = Module_BaoMatAES.GiaiMa(s);
            return s.Trim();
        }
        /// <summary>
        /// Cột kỳ nhận kết quả. Danh hiệu năm (ĐVQT, ĐVTT, HTNV, KHTNV; "Không PL" khi đang xét theo năm) => Tổng kết năm.
        /// Phân loại tháng => cột của tháng; tháng 12 => "Tháng 12 (Năm cũ)" (cùng quy ước Form2_6_PhanLoai_XuatSangThongKe). Không xác định được => null.
        /// </summary>
        public static string? XacDinhCotKy(string phanLoai, string thang, bool xetTheoNam)
        {
            bool laDanhHieuNam = phanLoai is Module_HeThong.XLDV_DVQT or Module_HeThong.XLDV_DVTT
                or Module_HeThong.XLDV_HTNV or Module_HeThong.XLDV_KHTNV;
            if (laDanhHieuNam || (xetTheoNam && phanLoai == Module_HeThong.PL_KHONG_PL)) return "TongKet_Nam";
            if (phanLoai is not (Module_HeThong.Loai_1 or Module_HeThong.Loai_2 or Module_HeThong.Loai_3
                or Module_HeThong.Loai_4 or Module_HeThong.PL_KHONG_PL)) return null;
            if (!int.TryParse(thang, out int t) || t < 1 || t > 12) return null;
            return t == 12 ? "Thang_12_Nam_Cu" : "Thang_" + t;
        }
        /// <summary>
        /// Dòng ứng với tên đơn vị trong tệp: "" = đơn vị cấp trên; tên đã khai báo (trùng nguyên văn, hoặc có tên đầy đủ
        /// theo danh mục đúng bằng tên trong tệp - chỉ khi duy nhất 1 đơn vị như vậy); null = không khớp.
        /// </summary>
        public static string? TimDonVi(string tenTrongTep, string tenDonViChinh, IEnumerable<string> donViKhaiBao,
            BangTenDonVi? bangTen = null)
        {
            if (string.IsNullOrWhiteSpace(tenTrongTep)) return null;
            if (Module_DonVi.CungDonVi(tenTrongTep, tenDonViChinh)) return "";
            var ds = donViKhaiBao.Where(d => !Module_DonVi.LaBCH(d)).Select(d => d.Trim()).ToList();
            string? trung = ds.FirstOrDefault(d => Module_DonVi.CungDonVi(d, tenTrongTep));
            if (trung != null) return trung;
            if (bangTen != null)
            {
                var theoTen = ds.Where(d => Module_DonVi.CungDonVi(bangTen.TenDayDu(d), tenTrongTep))
                                .Distinct(Module_DonVi.SoSanhBang).ToList();
                if (theoTen.Count == 1) return theoTen[0];
                if (theoTen.Count > 1) return null;
            }
            // Cuối cùng: tên khai báo có kèm đuôi đơn vị cấp trên
            // ("Đại đội 1, Tiểu đoàn 2"). Chỉ nhận khi duy nhất 1 đơn vị khớp; tên lưu trong CSDL vẫn là tên khai báo.
            static bool Gan(string a, string b) => Module_DonVi.CungDonVi(a, b);
            string BoDuoi(string d)
            {
                int cham = d.LastIndexOf(',');
                return cham > 0 && Gan(d[(cham + 1)..], tenDonViChinh) ? d[..cham].Trim() : d;
            }
            var gan = ds.Where(d => Gan(d, tenTrongTep) || Gan(BoDuoi(d), tenTrongTep)
                                    || (bangTen != null && (Gan(bangTen.TenDayDu(d), tenTrongTep) || Gan(BoDuoi(bangTen.TenDayDu(d)), tenTrongTep))))
                        .Distinct(Module_DonVi.SoSanhBang).ToList();
            return gan.Count == 1 ? gan[0] : null;
        }

        /// <summary>Tên đơn vị cấp trên, các đơn vị đã khai báo và bảng tên đầy đủ - dùng cho <see cref="TimDonVi"/>.</summary>
        public static (string TenChinh, List<string> KhaiBao, BangTenDonVi BangTen) LayBoDoiChieu(string duongDanCsdl2)
        {
            using var cn2 = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(duongDanCsdl2));
            cn2.Open();
            using var cmd = new SqliteCommand("SELECT TenTieuDoan FROM ThongTin WHERE ID = 1", cn2);
            string tenChinh = Module_BaoMatAES.GiaiMa(cmd.ExecuteScalar()?.ToString()).Trim();
            return (tenChinh, Module_DonVi.GetDanhSachDonVi(forceReload: true).ToList(), DocBangTenDonVi(cn2, tenChinh));
        }

        // ===================== NẠP TỪ TỆP CỦA ĐƠN VỊ (dùng chung Form2_2_PhanLoai_DanhSach + Module_NapKetQuaTuDonVi) =====================
        /// <summary>Kết quả đối chiếu B2..B4 của tệp: Loi != null = không nạp được; DonVi == null = tên không khớp đơn vị nào.</summary>
        public sealed record PhanTichTep(string? Loi, string Cot, string Ky, string TenChinh, string? DonVi, BangTenDonVi? BangTen);

        public static PhanTichTep PhanTichKetQuaTep(KetQuaDonVi tep, string duongDanCsdl2)
        {
            PhanTichTep Loi(string s) => new(s, "", "", "", null, null);
            if (tep.DonVi.Length == 0) return Loi("Không đọc được tên đơn vị (ô B2) trong sheet BAO_CAO_TONG_HOP.");
            if (tep.PhanLoai.Length == 0) return Loi($"Không đọc được phân loại đề nghị (ô B3) của đơn vị \"{tep.DonVi}\".");
            string? cot = XacDinhCotKy(tep.PhanLoai, tep.Thang, Module_HeThong.IsCheDoXetThiDuaNam());
            if (cot == null)
                return Loi(tep.Thang.Length == 0
                    ? "Tệp không có tháng đề nghị (ô B4). Hãy xuất lại tệp bằng phiên bản phần mềm mới."
                    : $"Phân loại \"{tep.PhanLoai}\" hoặc tháng \"{tep.Thang}\" không hợp lệ.");
            using var cn2 = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(duongDanCsdl2));
            cn2.Open();
            using var cmd = new SqliteCommand("SELECT TenTieuDoan FROM ThongTin WHERE ID = 1", cn2);
            string tenChinh = Module_BaoMatAES.GiaiMa(cmd.ExecuteScalar()?.ToString()).Trim();
            // Đối chiếu thêm "Danh sách các đơn vị trực thuộc": tệp ghi "ĐẠI ĐỘI 1" khớp đơn vị khai báo "C1,D2"
            var bangTen = DocBangTenDonVi(cn2, tenChinh);
            string? donVi = TimDonVi(tep.DonVi, tenChinh, Module_DonVi.GetDanhSachDonVi(forceReload: true), bangTen);
            return new PhanTichTep(null, cot, CacKy.First(k => k.Cot == cot).TieuDe, tenChinh, donVi, bangTen);
        }

        /// <summary>Ghi kết quả đã phân tích cho đơn vị <paramref name="donVi"/> ("" = cấp trên) vào csdl4 + nhật ký.</summary>
        public static void GhiKetQuaTep(PhanTichTep pt, string donVi, string phanLoai, string tenTep)
        {
            using (var cn = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(Module_DanduongGPS.DuongDanCSDL4)))
            {
                cn.Open();
                DamBaoBang(cn);
                Ghi(cn, donVi, pt.Cot, phanLoai);
            }
            string tenGhi = donVi.Length == 0 ? pt.TenChinh : (pt.BangTen?.TenDayDu(donVi) ?? donVi);
            Module_NhatKy.GhiNhatKy(Module_TaiKhoan.TenTaiKhoan_RAM, "Nạp thi đua tập thể từ tệp đơn vị",
                $"Đơn vị: {tenGhi} | {pt.Ky}: {phanLoai} | Tệp: {tenTep}");
        }

        // ===================== TÊN ĐẦY ĐỦ THEO "DANH SÁCH CÁC ĐƠN VỊ TRỰC THUỘC" (Form6_3_CaiDat_DonViTrucThuoc, csdl2) =====================
        /// <summary>
        /// Đổi ký hiệu đơn vị đã khai báo ("C1,D2") thành tên ghi rõ ("ĐẠI ĐỘI 1") theo danh mục Tên - Ký hiệu dùng chung.
        /// So nguyên văn; phần nào không tra được hoặc ký hiệu bị dùng cho nhiều tên thì giữ nguyên cả chuỗi (không đoán).
        /// </summary>
        public sealed class BangTenDonVi
        {
            private readonly List<(string Ten, string KyHieu)> _danhMuc;
            private readonly string _tenChinh;
            private readonly string _kyHieuChinh;
            public BangTenDonVi(IEnumerable<(string Ten, string KyHieu)> danhMuc, string tenDonViChinh, string kyHieuDonViChinh = "")
            {
                _danhMuc = danhMuc.Select(x => ((x.Ten ?? "").Trim(), (x.KyHieu ?? "").Trim())).Where(x => x.Item1.Length > 0).ToList();
                _tenChinh = (tenDonViChinh ?? "").Trim();
                _kyHieuChinh = (kyHieuDonViChinh ?? "").Trim();
            }
            /// <summary>Tên có được quy định ở cột "Tên đơn vị" của "Danh sách các đơn vị trực thuộc" không (so nguyên văn).</summary>
            public bool CoTen(string ten) => _danhMuc.Any(x => Module_DonVi.CungDonVi(x.Ten, ten));
            public string TenDayDu(string donVi)
            {
                string goc = (donVi ?? "").Trim();
                if (_danhMuc.Any(x => Module_DonVi.CungDonVi(x.Ten, goc))) return goc;
                var phan = goc.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                var ten = new List<string>();
                for (int i = 0; i < phan.Length; i++)
                {
                    // Phần đuôi chỉ chính đơn vị cấp trên ("C1,D2" tại Tiểu đoàn 2) => khỏi lặp lại
                    if (i > 0 && _kyHieuChinh.Length > 0 && Module_DonVi.CungDonVi(phan[i], _kyHieuChinh)) continue;
                    var khop = _danhMuc.Where(x => Module_DonVi.CungDonVi(x.KyHieu, phan[i]) || Module_DonVi.CungDonVi(x.Ten, phan[i]))
                                       .Select(x => x.Ten).Distinct(Module_DonVi.SoSanhBang).ToList();
                    if (khop.Count != 1) return goc;
                    if (i > 0 && Module_DonVi.CungDonVi(khop[0], _tenChinh)) continue;
                    ten.Add(khop[0]);
                }
                return ten.Count == 0 ? goc : string.Join(", ", ten);
            }
        }
        /// <summary>Đọc danh mục Tên - Ký hiệu từ csdl2. Chưa có bảng => danh mục rỗng (giữ nguyên ký hiệu).</summary>
        public static BangTenDonVi DocBangTenDonVi(SqliteConnection cn2, string tenDonViChinh)
        {
            var danhMuc = new List<(string, string)>();
            string kyHieuChinh = "";
            using var cmd = cn2.CreateCommand();
            bool CoBang(string bang)
            {
                cmd.CommandText = $"SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name='{bang}'";
                return Convert.ToInt64(cmd.ExecuteScalar()) > 0;
            }
            // Dòng nhập tay từ bản cũ có thể chưa mã hóa
            static string Giai(SqliteDataReader rd, int i)
            {
                string tho = rd.IsDBNull(i) ? "" : rd.GetString(i);
                return Module_BaoMatAES.LaChuoiMa(tho) ? Module_BaoMatAES.GiaiMa(tho) : tho;
            }
            if (CoBang("DanhSachDonVi_CapTrucThuoc"))
            {
                cmd.CommandText = "SELECT TenDonVi, KyHieu FROM DanhSachDonVi_CapTrucThuoc ORDER BY STT, ID";
                using var rd = cmd.ExecuteReader();
                while (rd.Read()) danhMuc.Add((Giai(rd, 0), Giai(rd, 1)));
            }
            // Ký hiệu đơn vị cấp trên: theo danh mục, không có thì theo ô "Ký hiệu cơ quan ban hành" ở Form6_1_CaiDat_TrangChinh
            kyHieuChinh = danhMuc.FirstOrDefault(x => Module_DonVi.CungDonVi(x.Item1, tenDonViChinh)).Item2 ?? "";
            if (kyHieuChinh.Length == 0 && CoBang("KyHieu_DonVi"))
            {
                cmd.CommandText = "SELECT KyHieu_TieuDoan FROM KyHieu_DonVi WHERE ID = 1";
                using var rd = cmd.ExecuteReader();
                if (rd.Read()) kyHieuChinh = Giai(rd, 0);
            }
            return new BangTenDonVi(danhMuc, tenDonViChinh, kyHieuChinh);
        }

        // ===================== HIỂN THỊ (Form3_3_ThiDua_TapThe năm hiện tại, Form3_5_ThiDua_TapTheNamCu năm cũ) =====================
        /// <summary>1 dòng trên lưới: Khoa = tên đơn vị lưu trong CSDL ("" = cấp trên), Ten = tên ghi rõ để hiển thị.</summary>
        public sealed record DongHienThi(string Khoa, string Ten, string[] GiaTri);

        public static List<DongHienThi> TaoDongHienThi(IReadOnlyList<DongTapThe> daLuu, IEnumerable<string> donViKhaiBao,
            BangTenDonVi bangTen, string tenDonViChinh, bool kemDonViKhongKhaiBao = true)
        {
            var cacDong = GhepDanhSach(daLuu, donViKhaiBao, tenDonViChinh, kemDonViKhongKhaiBao);
            var cacTen = cacDong.Select(d => d.DonVi.Length == 0 ? tenDonViChinh : bangTen.TenDayDu(d.DonVi)).ToList();
            var tenBiTrung = cacTen.GroupBy(x => x, Module_DonVi.SoSanhBang).Where(g => g.Count() > 1)
                .Select(g => g.Key).ToHashSet(Module_DonVi.SoSanhBang);
            // 2 đơn vị khai báo ra cùng 1 tên => kèm ký hiệu để phân biệt
            return cacDong.Select((d, i) => new DongHienThi(d.DonVi,
                d.DonVi.Length > 0 && tenBiTrung.Contains(cacTen[i]) ? $"{cacTen[i]} ({d.DonVi})" : cacTen[i], d.GiaTri)).ToList();
        }
        /// <summary>
        /// Đọc bảng tập thể (csdl4 hoặc tệp năm cũ) kèm tên đơn vị cấp trên, đơn vị đã khai báo và danh mục tên (csdl2).
        /// </summary>
        public static List<DongHienThi> DocDongHienThi(string duongDanTapThe, string duongDanCsdl2, bool kemDonViKhongKhaiBao = true)
        {
            List<DongTapThe> daLuu;
            using (var cn = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(duongDanTapThe)))
            {
                cn.Open();
                daLuu = Doc(cn);
            }
            using var cn2 = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(duongDanCsdl2));
            cn2.Open();
            using var cmd = new SqliteCommand("SELECT TenTieuDoan FROM ThongTin WHERE ID = 1", cn2);
            string tenChinh = Module_BaoMatAES.GiaiMa(cmd.ExecuteScalar()?.ToString()).Trim();
            if (tenChinh.Length == 0) tenChinh = "ĐƠN VỊ";
            return TaoDongHienThi(daLuu, Module_DonVi.GetDanhSachDonVi(forceReload: true), DocBangTenDonVi(cn2, tenChinh), tenChinh,
                kemDonViKhongKhaiBao);
        }

        // ===================== GHI =====================
        /// <summary>Ghi 1 ô kết quả. donVi = "" là đơn vị cấp trên; giaTri = "" là xóa kết quả của kỳ đó.</summary>
        public static void Ghi(SqliteConnection cn, string donVi, string cot, string giaTri)
        {
            if (!CacKy.Any(k => k.Cot == cot)) throw new ArgumentException($"Cột không hợp lệ: {cot}", nameof(cot));
            donVi = (donVi ?? "").Trim();
            bool xoa = string.IsNullOrEmpty(giaTri);
            object luu = xoa ? DBNull.Value : Module_BaoMatAES.MaHoa(giaTri);
            using var tran = cn.BeginTransaction();
            void Chay(string sql, params (string Ten, object GiaTri)[] thamSo)
            {
                using var cmd = cn.CreateCommand();
                cmd.Transaction = tran;
                cmd.CommandText = sql;
                foreach (var (ten, v) in thamSo) cmd.Parameters.AddWithValue(ten, v);
                cmd.ExecuteNonQuery();
            }
            if (donVi.Length == 0)
            {
                Chay($"INSERT OR IGNORE INTO {Bang} (ID) VALUES ({IdDonViChinh})");
                Chay($"UPDATE {Bang} SET {cot} = @gt WHERE ID = {IdDonViChinh}", ("@gt", luu));
            }
            else
            {
                long? id = TimId(cn, tran, donVi);
                if (id != null)
                {
                    Chay($"UPDATE {Bang} SET {cot} = @gt WHERE ID = @id", ("@gt", luu), ("@id", id.Value));
                    if (xoa)   // không còn kết quả kỳ nào => bỏ dòng
                        Chay($"DELETE FROM {Bang} WHERE ID = @id AND " +
                             string.Join(" AND ", CacKy.Select(k => $"COALESCE({k.Cot}, '') = ''")), ("@id", id.Value));
                }
                else if (!xoa)
                {
                    Chay($"INSERT OR IGNORE INTO {Bang} (ID) VALUES ({IdDonViChinh})");   // ID = 1 luôn dành cho đơn vị cấp trên
                    Chay($"INSERT INTO {Bang} ({CotDonVi}, {cot}) VALUES (@dv, @gt)", ("@dv", Module_BaoMatAES.MaHoa(donVi)), ("@gt", luu));
                }
            }
            tran.Commit();
        }
        // Mã hóa mỗi lần ra chuỗi khác nhau => không WHERE theo bản mã được, phải giải mã từng dòng
        private static long? TimId(SqliteConnection cn, SqliteTransaction tran, string donVi)
        {
            using var cmd = cn.CreateCommand();
            cmd.Transaction = tran;
            cmd.CommandText = $"SELECT ID, {CotDonVi} FROM {Bang} WHERE ID <> {IdDonViChinh} ORDER BY ID";
            using var rd = cmd.ExecuteReader();
            while (rd.Read())
                if (Module_DonVi.CungDonVi(GiaiMaO(rd, 1), donVi)) return rd.GetInt64(0);
            return null;
        }
        private static string GiaiMaO(SqliteDataReader rd, int i) =>
            rd.IsDBNull(i) ? "" : Module_BaoMatAES.GiaiMa(rd.GetString(i));
    }
}
