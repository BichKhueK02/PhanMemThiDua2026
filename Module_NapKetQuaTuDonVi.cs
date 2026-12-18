// TÓM TẮT MODULE Module_NapKetQuaTuDonVi (tự sinh bằng công cụ quét Roslyn E:\25. TomTatModule, không sửa tay, chạy lại công cụ để cập nhật)
// Khai báo: Module_NapKetQuaTuDonVi (static class), CuaSoNapKetQuaTuDonVi (class), KieuNutHienDai (enum), NutHienDai (class)
// Được dùng ở 1 tệp: 1 form.
//    Các form gọi: Form2_2_PhanLoai_DanhSach
//
// 1. Lớp CuaSoNapKetQuaTuDonVi được dùng ở 1 tệp:
//    - Form2_2_PhanLoai_DanhSach, trong hàm: khởi tạo
//
// 2. Hàm Mo được gọi ở 1 tệp:
//    - Form2_2_PhanLoai_DanhSach, trong hàm: nhapKetQuaPhanLoaiTuDonVi_ToolStripMenuItem_Click
// HẾT TÓM TẮT MODULE Module_NapKetQuaTuDonVi
///TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026
using ClosedXML.Excel;
using Microsoft.Data.Sqlite;
using System.ComponentModel;
using System.Drawing.Drawing2D;
namespace PhanMemThiDua2026
{
    // =====================================================================================
    //  NẠP KẾT QUẢ PHÂN LOẠI TỪ ĐƠN VỊ (menu chuột phải của Danh sách phân loại)
    //  - Mỗi người nhận diện CHỈ bằng Số hiệu (duy nhất). Cột Đơn vị trong tệp không dùng: mỗi cấp ghi tên đơn vị
    //    một kiểu (Tiểu đoàn ghi "C1,D2", cấp trên ghi "C1-D2-E09").
    //  - Ghi Phân loại; thông tin cá nhân khác phần mềm (đơn vị đã sửa lại) cập nhật theo tệp, ô trống không xóa.
    //  - Cửa sổ dựng bằng mã (không Designer) theo bố cục form cũ: ô tệp + Chọn tệp / kéo thả + Bắt đầu nạp, không hộp xác nhận.
    // =====================================================================================
    internal static class Module_NapKetQuaTuDonVi
    {
        /// <summary>Mở cửa sổ nạp (đang mở thì đưa lên trước; mở từ chế độ/CSDL khác thì đóng, mở lại).</summary>
        public static void Mo(Form2_2_PhanLoai_DanhSach danhSach)
        {
            var cs = Application.OpenForms.OfType<CuaSoNapKetQuaTuDonVi>().FirstOrDefault();
            if (cs != null && (cs.CheDoKhiTao != Module_CheDoDoiTuong.Hien || cs.Csdl2KhiTao != Module_DanduongGPS.DuongDanCSDL2))
            {
                cs.Close();
                cs = cs.IsDisposed ? null : cs;
            }
            if (cs == null)
            {
                cs = new CuaSoNapKetQuaTuDonVi(danhSach);
                // Gắn với khung chính: luôn nổi trên phần mềm. Không có chủ thì khi sang Explorer lấy tệp, cửa sổ bị che
                // (không có nút trên thanh tác vụ) => kéo tệp về không thấy chỗ thả, dễ thả nhầm vào trang Danh sách phía sau.
                var chu = danhSach.FindForm();
                if (chu is { IsDisposed: false, Visible: true }) cs.Show(chu);
                else cs.Show();
            }
            else
            {
                cs.WindowState = FormWindowState.Normal;
                cs.Activate();
            }
        }

        // ---------------------------------------------------------------- Đọc tệp
        /// <summary>Tiêu đề cột trong tệp (đúng chữ tệp xuất ra) -> tên cột CSDL.</summary>
        private static readonly Dictionary<string, string> TieuDeCot = new()
        {
            { "STT", "STT" }, { "Họ và tên", "HoVaTen" }, { "Số hiệu", "SoHieu" },
            { "Năm sinh", "NamSinh" }, { "Quê quán", "QueQuan" }, { "Ngày vào CAND", "NgayVaoCAND" },
            { "Cấp bậc", "CapBac" }, { "Chức vụ", "ChucVu" }, { "Đơn vị", "DonVi" },
            { "Phân loại", "PhanLoai" }, { "Ghi chú", "GhiChu" }
        };
        /// <summary>Thông tin cá nhân đối chiếu với tệp; khác CSDL thì GhiThongTin cập nhật theo tệp. Số hiệu + Đơn vị không bao giờ ghi từ tệp.</summary>
        internal static readonly (string Cot, string Ten)[] CotThongTin =
        {
            ("HoVaTen", "Họ và tên"), ("NamSinh", "Năm sinh"), ("QueQuan", "Quê quán"), ("NgayVaoCAND", "Ngày vào CAND"),
            ("CapBac", "Cấp bậc"), ("ChucVu", "Chức vụ"), ("GhiChu", "Ghi chú"),
        };
        /// <summary>Một dòng của tệp. ThongTin[i] = null nghĩa là tệp không có cột CotThongTin[i].</summary>
        internal sealed class DongTep
        {
            public int Dong;
            public string SoHieu = "", DonVi = "", PhanLoai = "";   // DonVi: chỉ để tham khảo, không dùng nhận diện
            public string?[] ThongTin = new string?[CotThongTin.Length];
            public string HoTen => ThongTin[0] ?? "";
        }
        /// <summary>Sheet đầu + dòng tiêu đề phải có cột Số hiệu, Phân loại; thiếu thì ném lỗi kèm tên cột.</summary>
        private static (IXLWorksheet Ws, Dictionary<string, int> Cot) DocTieuDe(XLWorkbook wb)
        {
            var ws = wb.Worksheets.FirstOrDefault() ?? throw new Exception("File Excel không có Sheet.");
            var dong1 = ws.Row(1);
            var cot = new Dictionary<string, int>();
            int cuoi = dong1.LastCellUsed()?.Address.ColumnNumber ?? 0;
            for (int c = 1; c <= cuoi; c++)
                if (TieuDeCot.TryGetValue(dong1.Cell(c).GetString().Trim(), out var ten)) cot[ten] = c;
            foreach (var batBuoc in new[] { "SoHieu", "PhanLoai" })
                if (!cot.ContainsKey(batBuoc))
                    throw new Exception("File Excel thiếu cột bắt buộc: " + TieuDeCot.First(x => x.Value == batBuoc).Key);
            return (ws, cot);
        }
        internal static List<DongTep> DocExcel(string duongDan) => DocExcel(duongDan, out _);
        /// <param name="tenSheet">Tên sheet danh sách (DSCBCS_/DSTanBinh_/DSHocVien_... khi tệp do phần mềm xuất) để nhận ra tệp của chế độ khác.</param>
        internal static List<DongTep> DocExcel(string duongDan, out string tenSheet)
        {
            var ds = new List<DongTep>();
            tenSheet = "";
            try
            {
                string? loiGoi = Module_ExcelAnToan.KiemTraGoiDoc(duongDan);
                if (loiGoi != null) throw new Exception(loiGoi);
                using var stream = File.Open(duongDan, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                using var wb = new XLWorkbook(stream);
                var (ws, cot) = DocTieuDe(wb);
                tenSheet = ws.Name;
                int[] oThongTin = CotThongTin.Select(c => cot.TryGetValue(c.Cot, out int o) ? o : -1).ToArray();
                int cuoi = ws.LastRowUsed()?.RowNumber() ?? 1;
                for (int r = 2; r <= cuoi; r++)
                {
                    var row = ws.Row(r);
                    var d = new DongTep
                    {
                        Dong = r,
                        SoHieu = BoNhay(row.Cell(cot["SoHieu"]).GetString()),
                        DonVi = cot.TryGetValue("DonVi", out int oDv) ? row.Cell(oDv).GetString().Trim() : "",
                        PhanLoai = row.Cell(cot["PhanLoai"]).GetString().Trim(),
                    };
                    for (int i = 0; i < oThongTin.Length; i++)
                        if (oThongTin[i] > 0) d.ThongTin[i] = row.Cell(oThongTin[i]).GetString().Trim();
                    // Dòng phải có số hiệu hoặc họ tên; dòng thiếu số hiệu vẫn giữ để báo lại
                    if (d.SoHieu.Length == 0 && d.HoTen.Length == 0) continue;
                    ds.Add(d);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Không đọc được file Excel: " + ex.Message);
            }
            return ds;
        }
        /// <summary>Chế độ của tệp theo tên sheet do phần mềm xuất (null = tệp tự lập, không rõ).</summary>
        internal static CheDoDoiTuong? CheDoTheoSheet(string tenSheet) =>
            tenSheet.StartsWith("DSCBCS_", StringComparison.OrdinalIgnoreCase) ? CheDoDoiTuong.CBCS
            : tenSheet.StartsWith("DSTanBinh_", StringComparison.OrdinalIgnoreCase) ? CheDoDoiTuong.TanBinh
            : tenSheet.StartsWith("DSHocVien_", StringComparison.OrdinalIgnoreCase) ? CheDoDoiTuong.HocVien
            : null;
        internal static string TenCheDo(CheDoDoiTuong c) => c switch
        {
            CheDoDoiTuong.TanBinh => "Tân binh",
            CheDoDoiTuong.HocVien => "Học viên",
            _ => "CBCS",
        };
        // Tệp xuất ra ghi dấu nháy đơn trước số hiệu/năm sinh để Excel giữ dạng chữ => bỏ nếu còn sót
        private static string BoNhay(string? s) => (s ?? "").Trim().TrimStart('\'').Trim();
        /// <summary>Tân binh / Học viên: số hiệu là mã tạm TB00001 / HV00001 => chuẩn hóa để "tb1" và "TB00001" là một.</summary>
        private static string ChuanSoHieu(CheDoDoiTuong cheDo, string sh)
        {
            sh = BoNhay(sh);
            return Module_CheDoDoiTuong.LaNhomTuan(cheDo) && Module_CheDoDoiTuong.LaMaTam(cheDo, sh) ? Module_CheDoDoiTuong.ChuanHoaMaTam(cheDo, sh) : sh;
        }
        /// <summary>
        /// Phân loại trong tệp -> giá trị gốc lưu CSDL ("Loại 1".."Loại 4", "Không PL"); null = trống hoặc không đúng quy định.
        /// Đơn vị có thể ghi tên danh hiệu (CSTĐ...), viết thường hoặc không dấu ("loai 1"). Trước đây ghi nguyên văn:
        /// ô trống XÓA phân loại đang có, chữ lạ thì thống kê (so "Loại 1") bỏ sót người đó.
        /// </summary>
        internal static string? ChuanPhanLoai(string? s)
        {
            string t = string.Join(" ", BoNhay(s).Normalize(System.Text.NormalizationForm.FormC)
                .Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)).ToUpperInvariant();
            return t switch
            {
                "LOẠI 1" or "LOAI 1" or "LOẠI1" or "LOAI1" or "CSTĐ" or "CSTD" => Module_HeThong.Loai_1,
                "LOẠI 2" or "LOAI 2" or "LOẠI2" or "LOAI2" or "CSTT" => Module_HeThong.Loai_2,
                "LOẠI 3" or "LOAI 3" or "LOẠI3" or "LOAI3" or "HTNV" => Module_HeThong.Loai_3,
                "LOẠI 4" or "LOAI 4" or "LOẠI4" or "LOAI4" or "KHTNV" => Module_HeThong.Loai_4,
                "KHÔNG PL" or "KHONG PL" or "KPL" or "KHÔNG PHÂN LOẠI" or "KHONG PHAN LOAI" or "KHÔNG XÉT" or "KHONG XET" => Module_HeThong.PL_KHONG_PL,
                _ => null
            };
        }

        // ---------------------------------------------------------------- Nhận dạng + ghi
        internal sealed class KetQuaNap
        {
            public int SoDongTep;
            public int SoCapNhat;                                   // số người được (sẽ được) ghi Phân loại
            public List<string> KhongTimThay = new();               // dòng bỏ qua (kèm lý do)
            public List<KhacNguoi> KhacThongTin = new();            // người có thông tin trong tệp khác CSDL (chưa ghi)
            public List<(string DonVi, int SoNguoi)> DonVi = new(); // đơn vị (theo phần mềm này) của người được nạp, đông nhất trước
        }
        /// <summary>Sua = (chỉ số trong CotThongTin, giá trị cũ, giá trị mới).</summary>
        internal sealed class KhacNguoi
        {
            public int Id;
            public string SoHieu = "", DonVi = "", MoTa = "";   // DonVi: đơn vị TRONG PHẦN MỀM lúc đọc (để kiểm lại trước khi ghi)
            public List<(int Cot, string Cu, string Moi)> Sua = new();
        }
        /// <summary>
        /// Nhận dạng từng dòng theo Số hiệu và ghi Phân loại. chiXem = true: chạy y hệt nhưng không ghi (để hiện lên cửa sổ trước khi nạp).
        /// Bỏ qua: thiếu Số hiệu, Số hiệu lặp trong tệp, không có trong phần mềm, trùng nhiều người trong phần mềm.
        /// </summary>
        /// <param name="tienDo">Báo tiến độ 0..100 (đọc danh sách ~30%, phần còn lại theo từng dòng tệp).</param>
        internal static KetQuaNap CapNhatPhanLoai(string csdl2, List<DongTep> dsTep, bool chiXem = false, IProgress<int>? tienDo = null)
        {
            var kq = new KetQuaNap { SoDongTep = dsTep.Count };
            var cheDo = Module_CheDoDoiTuong.Hien;
            static string G(SqliteDataReader rd, int i) => rd.IsDBNull(i) ? "" : Module_BaoMatAES.GiaiMa(rd.GetString(i)).Trim();
            using var cn = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(csdl2));
            cn.Open();
            using var tran = cn.BeginTransaction();
            try
            {
                // Số hiệu -> (ID, đơn vị, thông tin). Cột mã hóa nonce ngẫu nhiên => giải mã Số hiệu 1 lần vào Dictionary. ID = -1: trùng nhiều người.
                // Đơn vị + thông tin giữ BẢN MÃ, chỉ giải mã người có trong tệp: tệp 1 đơn vị (~100 người) trên danh sách 10.000 người
                // trước đây giải mã 8 cột x 10.000 dòng, lại chạy 2 lần mỗi lượt (kiểm tra tệp + nạp thật).
                var theoSoHieu = new Dictionary<string, (int Id, string DonVi, string[] ThongTin)>(StringComparer.OrdinalIgnoreCase);
                static string Tho(SqliteDataReader rd, int i) => rd.IsDBNull(i) ? "" : rd.GetString(i);
                using (var doc = new SqliteCommand(
                    $"SELECT ID, DonVi, SoHieu, {string.Join(", ", CotThongTin.Select(c => c.Cot))} FROM {Module_TaiKhoan.BangDanhSach}", cn, tran))
                using (var rd = doc.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        try
                        {
                            string sh = ChuanSoHieu(cheDo, G(rd, 2));
                            if (sh.Length == 0) continue;
                            if (theoSoHieu.TryGetValue(sh, out var cu)) { theoSoHieu[sh] = (-1, cu.DonVi, cu.ThongTin); continue; }
                            var tt = new string[CotThongTin.Length];
                            for (int i = 0; i < tt.Length; i++) tt[i] = Tho(rd, 3 + i);
                            theoSoHieu[sh] = (rd.GetInt32(0), Tho(rd, 1), tt);
                        }
                        catch { /* bản ghi lỗi giải mã: bỏ qua */ }
                    }
                }
                tienDo?.Report(30);
                // Số hiệu lặp trong tệp => không biết dòng nào đúng, bỏ qua tất cả
                var soLan = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
                foreach (var d in dsTep)
                {
                    string sh = ChuanSoHieu(cheDo, d.SoHieu);
                    if (sh.Length > 0) soLan[sh] = soLan.GetValueOrDefault(sh) + 1;
                }
                using var ghi = new SqliteCommand($"UPDATE {Module_TaiKhoan.BangDanhSach} SET PhanLoai=@PhanLoai WHERE ID=@ID", cn, tran);
                var pPhanLoai = ghi.Parameters.Add("@PhanLoai", SqliteType.Text);
                var pId = ghi.Parameters.Add("@ID", SqliteType.Integer);
                var daNap = new HashSet<int>();
                var theoDonVi = new Dictionary<string, int>(StringComparer.Ordinal);
                int daXet = 0, daBao = 30;
                foreach (var d in dsTep)
                {
                    int pt = 30 + 70 * ++daXet / Math.Max(1, dsTep.Count);
                    if (pt > daBao) tienDo?.Report(daBao = pt);
                    string sh = ChuanSoHieu(cheDo, d.SoHieu);
                    string nhan = $"Dòng {d.Dong}: {d.HoTen} (Số hiệu: {(sh.Length > 0 ? sh : "trống")})";
                    if (sh.Length == 0) { kq.KhongTimThay.Add(nhan + " - thiếu Số hiệu"); continue; }
                    if (soLan[sh] > 1) { kq.KhongTimThay.Add(nhan + " - Số hiệu lặp lại trong tệp"); continue; }
                    if (!theoSoHieu.TryGetValue(sh, out var ng)) { kq.KhongTimThay.Add(nhan + " - không có trong danh sách của phần mềm"); continue; }
                    if (ng.Id < 0) { kq.KhongTimThay.Add(nhan + " - Số hiệu trùng nhiều người trong phần mềm"); continue; }
                    string? phanLoai = ChuanPhanLoai(d.PhanLoai);
                    if (phanLoai == null)
                    {
                        kq.KhongTimThay.Add(nhan + (d.PhanLoai.Length == 0 ? " - Phân loại để trống (giữ phân loại đang có)"
                                                                            : $" - Phân loại \"{d.PhanLoai}\" không đúng quy định"));
                        continue;
                    }
                    // Giải mã đơn vị + thông tin của người khớp (đã đọc dạng mã ở trên)
                    try
                    {
                        var tt = new string[ng.ThongTin.Length];
                        for (int i = 0; i < tt.Length; i++) tt[i] = ng.ThongTin[i].Length == 0 ? "" : Module_BaoMatAES.GiaiMa(ng.ThongTin[i]).Trim();
                        ng = (ng.Id, ng.DonVi.Length == 0 ? "" : Module_BaoMatAES.GiaiMa(ng.DonVi).Trim(), tt);
                    }
                    catch { kq.KhongTimThay.Add(nhan + " - dữ liệu người này trong phần mềm bị lỗi giải mã"); continue; }
                    if (!chiXem)
                    {
                        pPhanLoai.Value = Module_BaoMatAES.MaHoa(phanLoai);
                        pId.Value = ng.Id;
                        ghi.ExecuteNonQuery();
                    }
                    if (!daNap.Add(ng.Id)) continue;
                    kq.SoCapNhat++;
                    theoDonVi[ng.DonVi] = theoDonVi.GetValueOrDefault(ng.DonVi) + 1;
                    // Đối chiếu thông tin cá nhân (chỉ ô tệp có ghi: ô trống không xóa dữ liệu đang có)
                    var khac = new KhacNguoi { Id = ng.Id, SoHieu = sh, DonVi = ng.DonVi, MoTa = $"Số hiệu {sh} - {ng.ThongTin[0]} (dòng {d.Dong}, {ng.DonVi})" };
                    for (int i = 0; i < CotThongTin.Length; i++)
                    {
                        string tep = ChuanSoSanh(d.ThongTin[i]);
                        if (tep.Length > 0 && !GiongNhau(CotThongTin[i].Cot, ng.ThongTin[i], tep)) khac.Sua.Add((i, ng.ThongTin[i], tep));
                    }
                    if (khac.Sua.Count > 0) kq.KhacThongTin.Add(khac);
                }
                if (chiXem) tran.Rollback(); else tran.Commit();
                kq.DonVi = theoDonVi.OrderByDescending(x => x.Value).ThenBy(x => x.Key, StringComparer.Ordinal).Select(x => (x.Key, x.Value)).ToList();
                return kq;
            }
            catch
            {
                tran.Rollback();
                throw;
            }
        }
        /// <summary>
        /// Ghi thông tin theo tệp cho từng người (theo ID). Trước khi ghi đọc lại Số hiệu + Đơn vị của ID:
        /// đã đổi (có người sửa/xóa trong lúc chờ) thì bỏ qua người đó. Trả về các người đã ghi.
        /// </summary>
        internal static List<KhacNguoi> GhiThongTin(string csdl2, IReadOnlyList<KhacNguoi> ds)
        {
            var daGhi = new List<KhacNguoi>();
            if (ds.Count == 0) return daGhi;
            var cheDo = Module_CheDoDoiTuong.Hien;
            using var cn = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(csdl2));
            cn.Open();
            using var tran = cn.BeginTransaction();
            using var doc = new SqliteCommand($"SELECT SoHieu, DonVi FROM {Module_TaiKhoan.BangDanhSach} WHERE ID=@ID", cn, tran);
            var pDocId = doc.Parameters.Add("@ID", SqliteType.Integer);
            foreach (var k in ds)
            {
                pDocId.Value = k.Id;
                string sh, dv;
                using (var rd = doc.ExecuteReader())
                {
                    if (!rd.Read()) continue;
                    sh = rd.IsDBNull(0) ? "" : ChuanSoHieu(cheDo, Module_BaoMatAES.GiaiMa(rd.GetString(0)));
                    dv = rd.IsDBNull(1) ? "" : Module_BaoMatAES.GiaiMa(rd.GetString(1)).Trim();
                }
                if (!string.Equals(sh, k.SoHieu, StringComparison.OrdinalIgnoreCase) || !Module_DonVi.CungDonVi(dv, k.DonVi)) continue;
                using var cmd = new SqliteCommand(
                    $"UPDATE {Module_TaiKhoan.BangDanhSach} SET {string.Join(", ", k.Sua.Select(x => $"{CotThongTin[x.Cot].Cot}=@p{x.Cot}"))} WHERE ID=@ID", cn, tran);
                foreach (var x in k.Sua) cmd.Parameters.AddWithValue("@p" + x.Cot, Module_BaoMatAES.MaHoa(x.Moi));
                cmd.Parameters.AddWithValue("@ID", k.Id);
                if (cmd.ExecuteNonQuery() == 1) daGhi.Add(k);
            }
            tran.Commit();
            return daGhi;
        }
        /// <summary>Mô tả "cũ → mới" của một người.</summary>
        internal static string MoTa(KhacNguoi k) =>
            k.MoTa + ":\n" + string.Join("\n", k.Sua.Select(x => $"   • {CotThongTin[x.Cot].Ten}: \"{HienO(x.Cu)}\" → \"{HienO(x.Moi)}\""));
        private static string HienO(string s) => s.Length == 0 ? "(trống)" : s;
        // Bỏ dấu nháy, khoảng trắng thừa, chuẩn Unicode dựng sẵn (tiếng Việt gõ tổ hợp và dựng sẵn coi là một)
        private static string ChuanSoSanh(string? s) =>
            string.Join(" ", BoNhay(s).Normalize(System.Text.NormalizationForm.FormC).Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
        private static readonly string[] DinhDangNgay =
            { "dd/MM/yyyy", "d/M/yyyy", "dd-MM-yyyy", "d-M-yyyy", "yyyy-MM-dd", "dd/MM/yyyy HH:mm:ss", "d/M/yyyy H:mm:ss", "yyyy-MM-dd HH:mm:ss" };
        /// <summary>Năm sinh / Ngày vào CAND cùng một ngày dù khác cách ghi (01/02/2010 và 1/2/2010) là giống.</summary>
        internal static bool GiongNhau(string cot, string csdl, string tep)
        {
            string a = ChuanSoSanh(csdl), b = ChuanSoSanh(tep);
            if (string.Equals(a, b, StringComparison.Ordinal)) return true;
            var vn = System.Globalization.CultureInfo.InvariantCulture;
            return cot is "NamSinh" or "NgayVaoCAND"
                && DateTime.TryParseExact(a, DinhDangNgay, vn, System.Globalization.DateTimeStyles.None, out var x)
                && DateTime.TryParseExact(b, DinhDangNgay, vn, System.Globalization.DateTimeStyles.None, out var y)
                && x.Date == y.Date;
        }
    }

    // =====================================================================================
    //  CỬA SỔ (theo bố cục form cũ): ô tệp + [Chọn tệp] / kéo thả => kiểm tra tệp ngay (hợp lệ / không, hiện 1 dòng)
    //  => [Bắt đầu nạp] (thanh % chạy mượt). Không hộp thông báo: nạp trọn vẹn thì hiện "Đã nạp N đồng chí" rồi tự đóng
    //  sau 1 giây; còn dòng chưa nạp / có lỗi thì giữ cửa sổ, hiện link "Xem chi tiết" / "Chi tiết lỗi".
    // =====================================================================================
    [DesignerCategory("Code")]
    internal sealed class CuaSoNapKetQuaTuDonVi : Form
    {
        private static readonly Color MauNen = Color.FromArgb(244, 246, 248);
        private static readonly Color MauO = Color.FromArgb(249, 250, 251);
        private static readonly Color MauVien = Color.FromArgb(229, 231, 235);
        private static readonly Color MauChu = Color.FromArgb(17, 24, 39);
        private static readonly Color MauMo = Color.FromArgb(107, 114, 128);
        private static readonly Color MauXanh = Color.FromArgb(21, 128, 61);
        private static readonly Color MauCam = Color.FromArgb(180, 83, 9);
        private static readonly Color MauDo = Color.FromArgb(185, 28, 28);
        private static readonly Color MauXanhDuong = Color.FromArgb(29, 78, 216);
        private const string ChuNutNap = "Bắt đầu nạp";
        private const string BieuTuongNap = "";
        private static readonly string DongChi = Module_HeThong.Tu_dong_chi;

        private readonly Form2_2_PhanLoai_DanhSach? _danhSach;
        private readonly string _csdl2 = Module_DanduongGPS.DuongDanCSDL2;
        /// <summary>Chế độ + CSDL lúc mở: đổi chế độ thì bảng danh sách đã khác => phải mở cửa sổ mới.</summary>
        internal CheDoDoiTuong CheDoKhiTao { get; } = Module_CheDoDoiTuong.Hien;
        internal string Csdl2KhiTao => _csdl2;

        private readonly List<Font> _font = new();
        private readonly Label _duongDan, _hopLe, _ketQua;
        private readonly LinkLabel _xemChiTiet;
        private readonly NutHienDai _nutChonTep, _nutNap;
        private readonly ThanhTienTrinhMuot _thanh;
        private readonly Font _fCoTep, _fChuaCo;
        private readonly ToolTip _goiY = new();
        // Tệp đang chọn: đã đọc + kiểm tra (null = chưa có / không hợp lệ)
        private string _tep = "";
        private List<Module_NapKetQuaTuDonVi.DongTep>? _dsTep;
        private DateTime _ngaySua;
        private string _khoaDaNap = "";   // tệp + thời điểm sửa của lượt nạp thành công gần nhất: chống bấm nạp lại
        private int _lanChon;             // chọn tệp liên tiếp: chỉ nhận kết quả kiểm tra của lần chọn cuối
        private string _chiTiet = "";
        private bool _dangXuLy;

        public CuaSoNapKetQuaTuDonVi(Form2_2_PhanLoai_DanhSach? danhSach)
        {
            _danhSach = danhSach;
            SuspendLayout();
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(640, 300);
            Font = F(Module_HeThong.TenFontHeThong, 9.75F);
            BackColor = MauNen;
            Text = "Nhập kết quả phân loại từ đơn vị";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterScreen;
            MaximizeBox = false;
            ShowInTaskbar = false;
            Padding = new Padding(16);
            Icon = Application.OpenForms.OfType<Form1_5_HeThong_KhungChinh>().FirstOrDefault()?.Icon;
            var fNhan = F(Module_HeThong.TenFontHeThongDam, 9.5F);
            var fNho = F(Module_HeThong.TenFontHeThong, 9F);
            var fNut = F(Module_HeThong.TenFontHeThongDam, 9.75F);
            _fCoTep = F(Module_HeThong.TenFontHeThong, 10F);
            _fChuaCo = F(Module_HeThong.TenFontHeThong, 10F, FontStyle.Italic);

            var the = new RoundedPanel { Dock = DockStyle.Fill, Radius = 12, FillColor = Color.White, BackColor = Color.White, BorderColor = MauVien, Padding = new Padding(20, 12, 20, 14) };
            var luoi = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 6, BackColor = Color.White, Margin = Padding.Empty };
            luoi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            luoi.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140F));
            foreach (var (kieu, co) in new[] { (SizeType.Absolute, 28F), (SizeType.Absolute, 48F), (SizeType.Absolute, 28F), (SizeType.Percent, 100F),
                                               (SizeType.Absolute, 30F), (SizeType.Absolute, 46F) })
                luoi.RowStyles.Add(new RowStyle(kieu, co));
            // Ô đường dẫn (bấm vào cũng chọn tệp) + nút Chọn tệp
            luoi.Controls.Add(Nhan("Tệp Excel kết quả phân loại", fNhan, MauMo), 0, 0);
            var oTep = new RoundedPanel { Dock = DockStyle.Fill, Radius = 8, FillColor = MauO, BackColor = MauO, BorderColor = MauVien, Padding = new Padding(12, 0, 12, 0), Margin = new Padding(0, 5, 10, 5), Cursor = Cursors.Hand };
            _duongDan = Nhan("", _fChuaCo, MauMo);
            _duongDan.BackColor = MauO;
            _duongDan.Cursor = Cursors.Hand;
            oTep.Controls.Add(_duongDan);
            foreach (Control c in new Control[] { oTep, _duongDan }) c.Click += (_, _) => ChonTepTuHopThoai();
            luoi.Controls.Add(oTep, 0, 1);
            _nutChonTep = new NutHienDai { Text = "Chọn tệp", Glyph = "", Font = fNut, KieuNut = KieuNutHienDai.Tim, Dock = DockStyle.Fill, Margin = new Padding(0, 5, 0, 5) };
            _nutChonTep.Click += (_, _) => ChonTepTuHopThoai();
            luoi.Controls.Add(_nutChonTep, 1, 1);
            // Kết quả kiểm tra tệp (hợp lệ / không hợp lệ + lý do)
            _hopLe = Nhan("", fNho, MauMo);
            luoi.Controls.Add(_hopLe, 0, 2);
            luoi.SetColumnSpan(_hopLe, 2);
            // Thanh tiến trình % (ẩn khi rảnh)
            _thanh = new ThanhTienTrinhMuot { Dock = DockStyle.Bottom, Height = 22, Visible = false, Margin = new Padding(0, 0, 0, 6) };
            luoi.Controls.Add(_thanh, 0, 3);
            luoi.SetColumnSpan(_thanh, 2);
            // Kết quả lần nạp (trái) + link chi tiết (phải); không dùng AutoSize để chữ dài không đẩy bố cục
            _ketQua = Nhan("", F(Module_HeThong.TenFontHeThongDam, 10F), MauChu);
            luoi.Controls.Add(_ketQua, 0, 4);
            _xemChiTiet = new LinkLabel
            {
                Dock = DockStyle.Fill, Font = fNho, Visible = false, TextAlign = ContentAlignment.MiddleRight, UseMnemonic = false,
                LinkColor = MauXanhDuong, ActiveLinkColor = MauXanhDuong, LinkBehavior = LinkBehavior.HoverUnderline
            };
            _xemChiTiet.LinkClicked += (_, _) => Module_HopThoaiXanhLa.Hien(this, Text, "Chi tiết lần nạp", Path.GetFileName(_tep), _chiTiet, rong: 780, chuSaoChep: "Sao chép");
            luoi.Controls.Add(_xemChiTiet, 1, 4);
            // Nút Bắt đầu nạp
            _nutNap = new NutHienDai { Text = ChuNutNap, Glyph = BieuTuongNap, Font = fNut, KieuNut = KieuNutHienDai.Chinh, Dock = DockStyle.Fill, Margin = new Padding(0, 4, 0, 0), Enabled = false };
            _nutNap.Click += async (_, _) => await NapAsync();
            luoi.Controls.Add(_nutNap, 1, 5);
            var goiY = Nhan("Có thể kéo thả tệp vào cửa sổ · mỗi người được nhận diện qua Số hiệu", fNho, MauMo);
            luoi.Controls.Add(goiY, 0, 5);
            the.Controls.Add(luoi);
            Controls.Add(the);
            ResumeLayout(false);

            Module_GoiY.Gan(_nutChonTep, "Chọn tệp Excel kết quả phân loại của đơn vị");
            Module_GoiY.Gan(_nutNap, "Nạp Phân loại (và thông tin cán bộ, chiến sĩ) theo Số hiệu trong tệp");
            DatTep("", null, "Chưa chọn tệp. Tệp cần dòng tiêu đề với cột Số hiệu, Phân loại.", MauMo);
            Module_BoCucThichUng.TuDongThichUng(this);
            Module_KeoThaExcel.Gan(this, "để nạp kết quả phân loại (.xlsx, .xlsm)", () => !_dangXuLy, async tep => await NhanTepAsync(tep));
        }
        private Font F(string ten, float co, FontStyle kieu = FontStyle.Regular)
        {
            var f = new Font(ten, co, kieu, GraphicsUnit.Point);
            _font.Add(f);
            return f;
        }
        private static Label Nhan(string chu, Font f, Color mau) =>
            new() { Text = chu, Dock = DockStyle.Fill, Font = f, ForeColor = mau, TextAlign = ContentAlignment.MiddleLeft, AutoEllipsis = true, UseMnemonic = false };
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _goiY.Dispose();
                foreach (var f in _font) f.Dispose();
                _font.Clear();
            }
            base.Dispose(disposing);
        }
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (_dangXuLy && e.CloseReason == CloseReason.UserClosing) { e.Cancel = true; return; }   // đang ghi CSDL: không đóng ngang
            base.OnFormClosing(e);
        }

        // ---------------------------------------------------------------- Trạng thái
        private static string KhoaTep(string tep, DateTime ngaySua) => tep.ToUpperInvariant() + "|" + ngaySua.Ticks;
        /// <summary>Đặt tệp đang chọn + dòng kiểm tra; ds = null nghĩa là chưa có / không hợp lệ (nút Nạp tắt).</summary>
        private void DatTep(string tep, List<Module_NapKetQuaTuDonVi.DongTep>? ds, string kiemTra, Color mau)
        {
            _tep = tep;
            _dsTep = ds;
            bool co = tep.Length > 0;
            _duongDan.Text = co ? tep : "Bấm Chọn tệp hoặc kéo thả tệp Excel vào đây";
            _duongDan.Font = co ? _fCoTep : _fChuaCo;
            _duongDan.ForeColor = co ? MauChu : MauMo;
            _goiY.SetToolTip(_duongDan, co ? tep : "");
            _hopLe.Text = kiemTra;
            _hopLe.ForeColor = mau;
            HienKetQua("", MauChu);
            CapNhatNut();
        }
        private void HienKetQua(string chu, Color mau, string chuLink = "", string chiTiet = "")
        {
            _ketQua.Text = chu;
            _ketQua.ForeColor = mau;
            _chiTiet = chiTiet;
            _xemChiTiet.Text = chuLink;
            _xemChiTiet.Visible = chuLink.Length > 0 && chiTiet.Length > 0;
        }
        private void CapNhatNut()
        {
            bool daNap = _dsTep != null && _khoaDaNap == KhoaTep(_tep, _ngaySua);
            _nutChonTep.Enabled = !_dangXuLy;
            _nutNap.Enabled = !_dangXuLy && _dsTep != null && !daNap;
            _nutNap.Text = _dangXuLy ? "Đang nạp ..." : daNap ? "Đã nạp" : ChuNutNap;
            _nutNap.Glyph = _dangXuLy ? "" : daNap ? "" : BieuTuongNap;
            _nutNap.Invalidate();
            UseWaitCursor = _dangXuLy;
        }

        // ---------------------------------------------------------------- Chọn tệp → kiểm tra
        private async void ChonTepTuHopThoai()
        {
            if (_dangXuLy) return;
            string tep;
            using (var hop = new OpenFileDialog { Filter = "Excel Files|*.xlsx;*.xlsm", Title = "Chọn tệp Excel" })
            {
                if (hop.ShowDialog(this) != DialogResult.OK) return;
                tep = hop.FileName;
            }
            await NhanTepAsync(tep);
        }
        /// <summary>
        /// Đọc + kiểm tra tệp ngay: đọc được, đủ cột, đúng chế độ, có người nhận diện được theo Số hiệu (chạy thử, không ghi).
        /// Không đạt => hộp thông báo từ chối, yêu cầu chọn tệp khác, bỏ chọn tệp. Đạt => 1 dòng "✔ Tệp hợp lệ", chờ bấm Bắt đầu nạp.
        /// </summary>
        private async Task NhanTepAsync(string tep)
        {
            if (_dangXuLy) return;
            int lan = ++_lanChon;
            DatTep(tep, null, "Đang kiểm tra tệp ...", MauMo);
            UseWaitCursor = true;
            var kt = await DocTepAsync(tep, _csdl2, CheDoKhiTao);
            UseWaitCursor = false;
            if (IsDisposed || lan != _lanChon) return;   // đã chọn tệp khác trong lúc đọc
            _ngaySua = kt.NgaySua;
            if (kt.Ds == null) { TuChoi(tep, kt.Loi); return; }
            bool daNap = _khoaDaNap == KhoaTep(tep, kt.NgaySua);
            DatTep(tep, kt.Ds, daNap ? $"✔ Tệp này vừa được nạp ({kt.NhanDien:N0} {DongChi})."
                    : $"✔ Tệp hợp lệ · nhận diện được {kt.NhanDien:N0}/{kt.Ds.Count:N0} {DongChi} theo Số hiệu.",
                daNap ? MauMo : MauXanh);
        }
        /// <summary>Từ chối tệp: bỏ chọn, ghi lý do trên cửa sổ và báo bằng hộp thông báo, yêu cầu chọn tệp khác.</summary>
        private void TuChoi(string tep, string lyDo)
        {
            string ten = Path.GetFileName(tep);
            DatTep("", null, $"✖ Đã từ chối tệp \"{ten}\" — hãy chọn tệp khác.", MauDo);
            Module_HopThoaiXanhLa.Hien(this, Text, "Không nạp được tệp này", ten,
                lyDo + "\n\nDữ liệu chưa thay đổi. Vui lòng chọn tệp khác.", "Đóng", rong: 560);
        }
        private sealed record KiemTraTep(List<Module_NapKetQuaTuDonVi.DongTep>? Ds, DateTime NgaySua, string Loi, int NhanDien);
        /// <summary>Đọc + kiểm tra ở luồng nền; không đạt thì Ds = null kèm lý do (tệp đang mở, thiếu cột, sai chế độ, không ai khớp...).</summary>
        private static Task<KiemTraTep> DocTepAsync(string tep, string csdl2, CheDoDoiTuong cheDo) => Task.Run(() =>
        {
            KiemTraTep Loi(string lyDo) => new(null, default, lyDo, 0);
            try
            {
                if (!File.Exists(tep)) return Loi("Không tìm thấy tệp.");
                if (!new[] { ".xlsx", ".xlsm" }.Contains(Path.GetExtension(tep), StringComparer.OrdinalIgnoreCase))
                    return Loi("Chỉ nhận tệp Excel .xlsx hoặc .xlsm.");
                DateTime ngaySua = File.GetLastWriteTimeUtc(tep);
                var ds = Module_NapKetQuaTuDonVi.DocExcel(tep, out string tenSheet);
                if (ds.Count(d => d.SoHieu.Length > 0) == 0) return Loi("Tệp không có dòng nào ghi Số hiệu.");
                var cheDoTep = Module_NapKetQuaTuDonVi.CheDoTheoSheet(tenSheet);
                if (cheDoTep != null && cheDoTep != cheDo)
                    return Loi($"Tệp là danh sách {Module_NapKetQuaTuDonVi.TenCheDo(cheDoTep.Value)} (sheet \"{tenSheet}\"), "
                               + $"nhưng phần mềm đang ở chế độ {Module_NapKetQuaTuDonVi.TenCheDo(cheDo)}.");
                // Chạy thử nhận dạng (không ghi): không ai khớp thì tệp không thuộc danh sách này
                var thu = Module_NapKetQuaTuDonVi.CapNhatPhanLoai(csdl2, ds, chiXem: true);
                if (thu.SoCapNhat == 0)
                    return Loi($"Không có {DongChi} nào trong tệp ({ds.Count:N0} dòng) có Số hiệu trùng với danh sách "
                               + $"{Module_NapKetQuaTuDonVi.TenCheDo(cheDo)} của phần mềm.");
                return new KiemTraTep(ds, ngaySua, "", thu.SoCapNhat);
            }
            catch (Exception ex)
            {
                string m = ex.Message.Replace("Không đọc được file Excel: ", "");
                return Loi(m.Contains("being used by another process", StringComparison.OrdinalIgnoreCase)
                    ? "Tệp đang được mở bởi phần mềm khác (Excel...). Hãy đóng tệp rồi chọn lại."
                    : "Tệp không đọc được hoặc sai cấu trúc: " + m);
            }
        });

        // ---------------------------------------------------------------- Nạp
        /// <summary>
        /// Phân loại + thông tin cán bộ, chiến sĩ khác phần mềm theo tệp (ô trống không xóa) + Ba nhất + thi đua tập thể (CBCS).
        /// Người nhận diện chỉ qua Số hiệu; dòng không nhận diện được thì bỏ qua và liệt kê ở "Xem chi tiết".
        /// </summary>
        private async Task NapAsync()
        {
            if (_dangXuLy || _dsTep == null) return;
            string tep = _tep, tenTep = Path.GetFileName(tep);
            if (_khoaDaNap == KhoaTep(tep, _ngaySua)) return;   // đã nạp tệp này (chưa sửa): không nạp lần 2
            _dangXuLy = true;
            CapNhatNut();
            HienKetQua("", MauChu);
            _thanh.Visible = true;
            _thanh.GiaTri = 0;
            var tienDo = new Progress<int>(p => { if (!_thanh.IsDisposed) _thanh.GiaTri = Math.Max(_thanh.GiaTri, p); });
            IProgress<int> bao = tienDo;
            var canhBao = new List<string>();
            bool xong = false;
            try
            {
                // Tệp bị sửa sau khi kiểm tra => đọc lại (vẫn không hỏi gì)
                var ds = _dsTep;
                DateTime ngaySua = File.Exists(tep) ? File.GetLastWriteTimeUtc(tep) : default;
                if (ngaySua != _ngaySua)
                {
                    var kt = await DocTepAsync(tep, _csdl2, CheDoKhiTao);
                    if (kt.Ds == null) throw new Exception("Tệp vừa bị thay đổi và không còn hợp lệ: " + kt.Loi);
                    (ds, _ngaySua) = (kt.Ds, kt.NgaySua);
                }
                Module_ThiDuaTapThe.KetQuaDonVi? tapThe = null;
                bool coTapThe = CheDoKhiTao == CheDoDoiTuong.CBCS;   // chỉ CBCS có thống kê thi đua tập thể (B2..B4)
                var (kq, daGhi) = await Task.Run(() =>
                {
                    var k = Module_NapKetQuaTuDonVi.CapNhatPhanLoai(_csdl2, ds, tienDo: new ChuyenTienDo(bao, 0, 70));
                    var ghi = Module_NapKetQuaTuDonVi.GhiThongTin(_csdl2, k.KhacThongTin);
                    bao.Report(78);
                    if (k.SoCapNhat > 0)
                    {
                        Module_BaNhat.NhapDuLieuVaoBangQuanLyBaNhat(tep, _csdl2, baoLoi: s => { lock (canhBao) canhBao.Add(s); });
                        bao.Report(92);
                        if (coTapThe) tapThe = Module_ThiDuaTapThe.DocTuExcel(tep);
                    }
                    return (k, ghi);
                });
                if (IsDisposed) return;
                if (tapThe != null && NapThiDuaTapThe(tapThe, kq.DonVi.Select(x => x.DonVi).ToList(), tenTep) is string loiTapThe)
                    canhBao.Add("Thi đua tập thể chưa nạp: " + loiTapThe);
                if (kq.SoCapNhat > 0)
                {
                    _khoaDaNap = KhoaTep(tep, _ngaySua);
                    Module_NhatKy.GhiNhatKy(Module_TaiKhoan.TenTaiKhoan_RAM, "Nạp kết quả phân loại từ Excel",
                        $"Đơn vị: {string.Join(", ", kq.DonVi.Select(x => x.DonVi))} | Cập nhật {kq.SoCapNhat} người | Thông tin: {daGhi.Count} người | Bỏ qua {kq.KhongTimThay.Count} dòng | Tệp: {tenTep}");
                    Module_DataCache.Clear();   // báo mọi trang dữ liệu đã đổi
                    if (_danhSach is { IsDisposed: false, IsHandleCreated: true }) _danhSach.Invoke(_danhSach.RefreshCSDL);
                    await Module_BieuDoTronTrangChu.CapNhatBieuDoTrangChuAsync();
                    // Tên/năm sinh... mới lan sang thi đua tháng, khen thưởng, Ba nhất như khi sửa trong Danh sách phân loại
                    if (daGhi.Count > 0)
                        try { await Module_DongBoThongTinCBCS.DongBoNenAsync(daGhi.Select(x => x.SoHieu).ToList()); }
                        catch (Exception ex) { System.Diagnostics.Debug.WriteLine("[NapKetQuaTuDonVi] đồng bộ thông tin: " + ex.Message); }
                }
                if (IsDisposed) return;
                _thanh.HoanTat(400);
                // Chi tiết: dòng chưa nạp, cảnh báo, thông tin đã cập nhật theo tệp
                var ct = new List<string>();
                // Hộp chi tiết phải đo cả khối chữ: 6.000 dòng (~500 nghìn ký tự) làm treo giao diện => mỗi mục tối đa 200 dòng
                const int ToiDa = 200;
                void Muc(string tieuDe, IReadOnlyCollection<string> dong)
                {
                    if (ct.Count > 0) ct.Add("");
                    ct.Add(tieuDe);
                    ct.AddRange(dong.Take(ToiDa));
                    if (dong.Count > ToiDa) ct.Add($"... và {dong.Count - ToiDa:N0} dòng khác.");
                }
                if (kq.KhongTimThay.Count > 0) Muc($"CHƯA NẠP ({kq.KhongTimThay.Count}):", kq.KhongTimThay);
                if (canhBao.Count > 0) Muc("CẢNH BÁO:", canhBao);
                if (daGhi.Count > 0) Muc($"THÔNG TIN ĐÃ CẬP NHẬT THEO TỆP ({daGhi.Count} {DongChi}):", daGhi.Select(Module_NapKetQuaTuDonVi.MoTa).ToList());
                string chiTiet = string.Join("\n", ct);
                if (kq.SoCapNhat == 0)
                    HienKetQua($"✖ Chưa nạp được {DongChi} nào: không Số hiệu nào của tệp có trong phần mềm.", MauDo, "Xem chi tiết", chiTiet);
                else if (kq.KhongTimThay.Count > 0 || canhBao.Count > 0)
                    HienKetQua($"✔ Đã nạp {kq.SoCapNhat:N0} {DongChi}" + (kq.KhongTimThay.Count > 0 ? $"; chưa nạp {kq.KhongTimThay.Count:N0} {DongChi}" : "; có cảnh báo"),
                        MauCam, "(Xem chi tiết)", chiTiet);
                else
                {
                    HienKetQua($"✔ Đã nạp {kq.SoCapNhat:N0} {DongChi}.", MauXanh);
                    xong = true;
                }
            }
            catch (Exception ex)
            {
                Module_NhatKy.GhiNhatKy(Module_TaiKhoan.TenTaiKhoan_RAM, "Lỗi nạp kết quả phân loại từ Excel", $"Tệp: {tenTep} | {ex.Message}");
                if (IsDisposed) return;
                _thanh.GiaTri = -1;
                HienKetQua("✖ Nạp không thành công.", MauDo, "Chi tiết lỗi", ex.Message);
                Module_HopThoaiXanhLa.Hien(this, Text, "Nạp không thành công", tenTep,
                    ex.Message + "\n\nVui lòng kiểm tra lại tệp hoặc chọn tệp khác.", "Đóng", rong: 560);
            }
            finally
            {
                if (!IsDisposed)
                {
                    _dangXuLy = false;
                    CapNhatNut();
                }
            }
            // Nạp trọn vẹn: không cần thông báo riêng, đóng cửa sổ sau 1 giây
            if (xong)
            {
                await Task.Delay(1000);
                if (!IsDisposed && !_dangXuLy) Close();
            }
            else if (!IsDisposed) _thanh.Visible = _thanh.GiaTri >= 0;
        }
        /// <summary>Đổi tiến độ 0..100 của một bước sang đoạn [tu, tu+khoang] của cả lượt nạp.</summary>
        private sealed class ChuyenTienDo(IProgress<int> dich, int tu, int khoang) : IProgress<int>
        {
            public void Report(int value) => dich.Report(tu + khoang * Math.Clamp(value, 0, 100) / 100);
        }
        /// <summary>
        /// Kết quả của cả đơn vị (tệp: B2 tên, B3 phân loại, B4 tháng) vào thống kê thi đua tập thể. Tệp gồm người của MỘT đơn vị
        /// thì ghi cho đơn vị đó (không phụ thuộc chữ ở B2 vì mỗi cấp ghi tên một kiểu); nhiều đơn vị thì chỉ ghi khi B2 khớp.
        /// Trả về lý do nếu không ghi được (hiện trong chi tiết), null = đã ghi.
        /// </summary>
        private string? NapThiDuaTapThe(Module_ThiDuaTapThe.KetQuaDonVi tep, IReadOnlyList<string> donVi, string tenTep)
        {
            try
            {
                var pt = Module_ThiDuaTapThe.PhanTichKetQuaTep(tep, _csdl2);
                if (pt.Loi != null) return pt.Loi;
                string? dv = donVi.Count == 1 ? donVi[0] : pt.DonVi != null && donVi.Contains(pt.DonVi, StringComparer.Ordinal) ? pt.DonVi : null;
                if (dv == null)
                    return $"tệp gồm người của {donVi.Count} đơn vị, tên ở ô B2 \"{tep.DonVi}\" không khớp đơn vị nào => không biết kết quả tập thể \"{tep.PhanLoai}\" ({pt.Ky}) của đơn vị nào.";
                Module_ThiDuaTapThe.GhiKetQuaTep(pt, dv, tep.PhanLoai, tenTep);
                return null;
            }
            catch (Exception ex)
            {
                Module_NhatKy.GhiNhatKy(Module_TaiKhoan.TenTaiKhoan_RAM, "Lỗi nạp thi đua tập thể từ tệp đơn vị", ex.Message);
                return "lỗi khi ghi: " + ex.Message;
            }
        }
    }

    public enum KieuNutHienDai { Thuong, Chinh, Tim }

    /// <summary>Nút bo góc phẳng có biểu tượng Segoe MDL2 bên trái chữ (Chinh: xanh lá đặc, Tim: tím nhạt).</summary>
    [DesignerCategory("Code")]
    internal sealed class NutHienDai : Button
    {
        private static readonly Font FontBieuTuong = new("Segoe MDL2 Assets", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        private bool _tren, _nhan;
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Visible)]
        public string Glyph { get; set; } = "";
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Visible)]
        public KieuNutHienDai KieuNut { get; set; }
        public NutHienDai()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            UseVisualStyleBackColor = false;
            Cursor = Cursors.Hand;
        }
        protected override void OnMouseEnter(EventArgs e) { _tren = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _tren = false; _nhan = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { _nhan = true; Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { _nhan = false; Invalidate(); base.OnMouseUp(e); }
        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(Parent?.BackColor ?? SystemColors.Control);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Color nen, vien, chu;
            switch (KieuNut)
            {
                case KieuNutHienDai.Chinh:
                    nen = _nhan ? Color.FromArgb(20, 83, 45) : _tren ? Color.FromArgb(21, 128, 61) : Color.FromArgb(22, 163, 74);
                    vien = nen;
                    chu = Color.White;
                    break;
                case KieuNutHienDai.Tim:
                    nen = _nhan ? Color.FromArgb(196, 181, 253) : _tren ? Color.FromArgb(221, 214, 254) : Color.FromArgb(237, 233, 254);
                    vien = Color.FromArgb(196, 181, 253);
                    chu = Color.FromArgb(109, 40, 217);
                    break;
                default:
                    nen = _nhan ? Color.FromArgb(229, 231, 235) : _tren ? Color.FromArgb(243, 244, 246) : Color.White;
                    vien = Color.FromArgb(209, 213, 219);
                    chu = Color.FromArgb(17, 24, 39);
                    break;
            }
            if (!Enabled)
            {
                nen = Color.FromArgb(243, 244, 246);
                vien = Color.FromArgb(229, 231, 235);
                chu = Color.FromArgb(156, 163, 175);
            }
            using (var path = Module_HinhVe.BoGocBanKinh(new Rectangle(0, 0, Width - 1, Height - 1), 8))
            using (var b = new SolidBrush(nen))
            using (var p = new Pen(vien))
            {
                g.FillPath(b, path);
                g.DrawPath(p, path);
            }
            const TextFormatFlags fl = TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix | TextFormatFlags.VerticalCenter | TextFormatFlags.Left;
            var lon = new Size(int.MaxValue, int.MaxValue);
            Size gs = Glyph.Length == 0 ? Size.Empty : TextRenderer.MeasureText(g, Glyph, FontBieuTuong, lon, fl);
            Size ts = string.IsNullOrEmpty(Text) ? Size.Empty : TextRenderer.MeasureText(g, Text, Font, lon, fl);
            int cach = gs.Width > 0 && ts.Width > 0 ? 8 : 0;
            int x = (Width - (gs.Width + cach + ts.Width)) / 2;
            if (gs.Width > 0)
            {
                TextRenderer.DrawText(g, Glyph, FontBieuTuong, new Rectangle(x, 0, gs.Width + 2, Height), chu, fl);
                x += gs.Width + cach;
            }
            if (ts.Width > 0) TextRenderer.DrawText(g, Text, Font, new Rectangle(x, 0, ts.Width + 2, Height), chu, fl);
        }
    }
}
