// TÓM TẮT MODULE Module_XuatPhanLoai (tự sinh bằng công cụ quét Roslyn E:\25. TomTatModule, không sửa tay, chạy lại công cụ để cập nhật)
// Khai báo: Module_XuatPhanLoai (static class), CbcDTO (class)
// Được dùng ở 10 tệp: 5 form, 5 module.
//    Các form gọi: Form1_6_HeThong_TrangChu, Form2_6_PhanLoai_XuatSangThongKe, Form6_11_CaiDat_TyLeXetThiDuaNam, Form7_4_CongCu_XuatTepPdf,
//       Form7_7_CongCu_XemTruocKhiIn
//    Các module gọi: Module_BaNhat, Module_GiaoDien_7_7_CongCu_XemTruocKhiIn, Module_XuatBienBan, Module_XuatPhieu, Module_XuatTongHop
//
// 1. Hàm GetLinkLuuDuongDanTepXuat được gọi ở 1 tệp:
//    - Form1_6_HeThong_TrangChu, trong hàm: kryptonButton_ChonDuongDanLuu_Click
//
// 2. Hàm GetTenSheet được gọi ở 1 tệp:
//    - Form1_6_HeThong_TrangChu, trong hàm: kryptonButton_XemTep_Click
//
// 3. Biến LastFilePath được dùng ở 1 tệp:
//    - Form1_6_HeThong_TrangChu, trong hàm: kryptonButton_XuatPhieu_Click
//
// 4. Hàm LayNamHeThong được gọi ở 3 tệp:
//    - Form6_11_CaiDat_TyLeXetThiDuaNam, trong hàm: Form6_11_CaiDat_TyLeXetThiDuaNam_Load
//    - Form7_4_CongCu_XuatTepPdf, trong hàm: TaiThongTinDonViVaThoiGian
//    - Module_XuatTongHop, trong hàm: GhiKhenThuongMucII, GhiTieuDeThoiGian
//
// 5. Hàm LayThangHeThong được gọi ở 6 tệp:
//    - Form1_6_HeThong_TrangChu, trong hàm: kryptonButton_MoThuMuc_Click, kryptonButton_XuatTatCa_Click
//    - Form2_6_PhanLoai_XuatSangThongKe, trong hàm: GoiYMocNhomTuan
//    - Form7_4_CongCu_XuatTepPdf, trong hàm: TaiThongTinDonViVaThoiGian
//    - Module_BaNhat, trong hàm: GhiBaoCaoTongHop
//    - Module_XuatPhieu, trong hàm: DocDauPhieu
//    - Module_XuatTongHop, trong hàm: GhiTieuDeThoiGian
//
// 6. Biến LinkDanTep được dùng ở 1 tệp:
//    - Form1_6_HeThong_TrangChu, trong hàm: kryptonButton_MoThuMuc_Click, kryptonButton_XuatPhieu_Click, kryptonButton_XuatTatCa_Click
//
// 7. Hàm MoThuMucVaChonTep được gọi ở 2 tệp:
//    - Form1_6_HeThong_TrangChu, trong hàm: kryptonButton_MoThuMuc_Click, kryptonButton_XuatPhieu_Click, kryptonButton_XuatTatCa_Click
//    - Form7_7_CongCu_XemTruocKhiIn, trong hàm: XuatPdf
//
// 8. Hàm NapLinkLuuDuongDanTepXuat được gọi ở 1 tệp:
//    - Form1_6_HeThong_TrangChu, trong hàm: ThucHienReloadAsync
//
// 9. Hàm TenSheetBaoCaoTongHop được gọi ở 1 tệp:
//    - Form1_6_HeThong_TrangChu, trong hàm: kryptonButton_XemTep_Click
//
// 10. Hàm ViTriGachChan được gọi ở 2 tệp:
//    - Module_XuatBienBan, trong hàm: GhiDauTrang
//    - Module_XuatPhieu, trong hàm: GhiDauTrangNam
//
// 11. Hàm XemTatCaTrongRam được gọi ở 1 tệp:
//    - Module_GiaoDien_7_7_CongCu_XemTruocKhiIn, trong hàm: Dung
//
// 12. Hàm XemTrinhKyTrongRam được gọi ở 1 tệp:
//    - Module_GiaoDien_7_7_CongCu_XemTruocKhiIn, trong hàm: Dung
//
// 13. Hàm XuatTatCaVaTongHop được gọi ở 1 tệp:
//    - Form1_6_HeThong_TrangChu, trong hàm: kryptonButton_XuatTatCa_Click
//
// 14. Hàm XuatTrinhKyCBCS được gọi ở 1 tệp:
//    - Form1_6_HeThong_TrangChu, trong hàm: kryptonButton_XuatTrinhKy_Click
//
// 15. Hàm XuatTrinhKyTanBinh được gọi ở 1 tệp:
//    - Form1_6_HeThong_TrangChu, trong hàm: kryptonButton_XuatTrinhKy_Click
// HẾT TÓM TẮT MODULE Module_XuatPhanLoai
///Phiên bản 3 – tối ưu hiệu năng / RAM / an toàn. GIỮ NGUYÊN toàn bộ thành viên public của phiên bản 2.
//TrungKien - https://github.com/BichKhueK02/PhanMemThiDua2026
using ClosedXML.Excel;
using Microsoft.Data.Sqlite;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
namespace PhanMemThiDua2026
{
    public static class Module_XuatPhanLoai
    {
        #region 1. Trạng thái công khai (GIỮ NGUYÊN TÊN)
        public static string LastFilePath = "";
        public static string LinkDanTep = "";
        public static string LinkLuuDuongDanTepXuat = string.Empty;
        private static readonly Lock _khoaThongTin = new();
        private static volatile bool _daNapThongTin;
        // cờ hiệu đảm bảo nhận được link mới khi người dùng thay đổi / khi lần đọc trước thất bại
        private static volatile bool _canReloadLink = true;
        private static volatile bool _daDamBaoBangThang;
        private const string KhoangTrang = "      ";
        // Làm tròn tỷ lệ hiển thị (Banker's: 2.5 -> 2); công thức phân bổ chỉ tiêu chỉ huy nằm ở Module_ChiHuy.
        private const MidpointRounding CheDoLamTron = MidpointRounding.ToEven;
        public static int soLuongBCHD;
        public static int soLuongBCHDLoai1;
        public static int soLuongBCHDLoai2;
        public static int soLuongBCHDLoai3;
        public static int soLuongBCHDLoai4;
        public static int soLuongBCHDKhongPhanLoai;
        public static void NapThongTinDonVi()
        {
            if (_daNapThongTin) return;
            lock (_khoaThongTin)
            {
                if (_daNapThongTin) return;
                if (LayThongTinDonVi(out _, out _, out _))
                {
                    _daNapThongTin = true;
                }
            }
        }
        #endregion
        #region 2. Hạ tầng nội bộ: kết nối CSDL, giải mã có đệm, lưu tệp an toàn
        /// <summary>Mở kết nối. Mặc định CHỈ ĐỌC: không khoá ghi, không vô tình tạo CSDL rỗng khi sai đường dẫn.</summary>
        private static SqliteConnection MoKetNoi(string duongDanDB, bool chiDoc = true)
        {
            if (string.IsNullOrWhiteSpace(duongDanDB) || !File.Exists(duongDanDB))
                throw new FileNotFoundException("Không tìm thấy cơ sở dữ liệu của phần mềm.", duongDanDB);
            var cs = new SqliteConnectionStringBuilder   // Builder tự escape ký tự đặc biệt trong đường dẫn (; = ...)
            {
                DataSource = duongDanDB,
                Mode = chiDoc ? SqliteOpenMode.ReadOnly : SqliteOpenMode.ReadWriteCreate
            };
            var conn = new SqliteConnection(cs.ToString());
            try { conn.Open(); return conn; }
            catch { conn.Dispose(); throw; }
        }
        /// <summary>Bộ đệm giải mã sống trong PHẠM VI MỘT LẦN XUẤT (xong là giải phóng): mỗi chuỗi mã hoá chỉ giải 1 lần.</summary>
        private sealed class GiaiMaCache
        {
            private readonly Dictionary<string, string> _map = new(StringComparer.Ordinal);
            private const int GioiHan = 8192;
            /// <summary>Giải mã + Trim. Rỗng/lỗi giải mã => trả về chính chuỗi gốc (tương thích dữ liệu V1 chưa mã hoá).</summary>
            public string Lay(string? raw)
            {
                if (string.IsNullOrWhiteSpace(raw)) return "";
                if (_map.TryGetValue(raw, out string? daCo)) return daCo;
                string? kq;
                try { kq = Module_BaoMatAES.GiaiMa(raw)?.Trim(); }
                catch { kq = null; }
                if (string.IsNullOrEmpty(kq)) kq = raw.Trim();
                if (_map.Count < GioiHan) _map[raw] = kq;
                return kq;
            }
        }
        private static void GhiNhatKyLoi(string hanhDong, Exception ex)
        {
            Debug.WriteLine($"[{hanhDong}] {ex.Message}");
            try
            {
                Module_NhatKy.GhiNhatKy(
                    taiKhoan: Module_TaiKhoan.TenTaiKhoan_RAM,
                    hanhDong: hanhDong,
                    ghiChu: ex.Message);
            }
            catch { /* ghi nhật ký không bao giờ được làm hỏng luồng xuất */ }
        }
        private static string LayChuoi(DataRow r, string tenCot) => Convert.ToString(r[tenCot], CultureInfo.InvariantCulture) ?? "";
        private static string LayChuoi(DataRow r, DataColumn cot) => Convert.ToString(r[cot], CultureInfo.InvariantCulture) ?? "";
        private static string LamSachTenTep(string ten)
        {
            if (string.IsNullOrEmpty(ten)) return "";
            char[] cam = Path.GetInvalidFileNameChars();
            var sb = new System.Text.StringBuilder(ten.Length);
            foreach (char c in ten) sb.Append(Array.IndexOf(cam, c) >= 0 ? '_' : c);
            return sb.ToString().Trim().TrimEnd('.');
        }
        /// <summary>Lưu qua tệp tạm rồi đổi tên: không bao giờ để lại tệp .xlsx hỏng dở khi mất điện/lỗi/diệt virus quét giữa chừng.</summary>
        /// <summary>
        /// Lưu Excel an toàn bằng tệp tạm duy nhất; xác minh gói XLSX trước khi thay thế.
        /// Giữ nguyên tệp đích cũ nếu quá trình lưu hoặc thay thế thất bại.
        /// </summary>
        private static void LuuAnToan(XLWorkbook wb, string fileDich) => Module_ExcelAnToan.LuuAnToan(wb, fileDich);
        private static string VietHoaChuDau(string s, string macDinh)
        {
            if (string.IsNullOrWhiteSpace(s)) return macDinh;
            string t = s.ToLowerInvariant();
            return char.ToUpperInvariant(t[0]) + t.Substring(1);
        }
        private static bool LaKhongPhanLoai(string upper) =>
            upper.Contains("KHÔNG PL") || upper.Contains("KHONG PL") || upper.Contains("KPL") || upper.Contains("KHÔNG PHÂN LOẠI");
        private static string ChuanHoaPhanLoaiTieuDe(GiaiMaCache gm, string phanLoai)
        {
            string up = gm.Lay(phanLoai ?? "").ToUpperInvariant();
            return LaKhongPhanLoai(up) ? "KHÔNG PHÂN LOẠI" : up;
        }
        // Quy định ghi ngày/tháng: số < nguong thì thêm số 0 phía trước (tháng: 1,2 -> 01,02 ; ngày: 1..9 -> 01..09)
        private static string DinhDangSo(string v, int nguong)
        {
            if (string.IsNullOrWhiteSpace(v)) return KhoangTrang;
            if (!int.TryParse(v, NumberStyles.Integer, CultureInfo.InvariantCulture, out int n)) return v;
            return n < nguong ? n.ToString("00", CultureInfo.InvariantCulture) : n.ToString(CultureInfo.InvariantCulture);
        }
        #endregion
        #region 3. Windows API: Mở thư mục và chọn tệp thông minh
        [DllImport("shell32.dll", ExactSpelling = true)]
        private static extern void ILFree(IntPtr pidl);
        [DllImport("shell32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
        private static extern IntPtr ILCreateFromPathW(string pszPath);
        [DllImport("shell32.dll", ExactSpelling = true)]
        private static extern int SHOpenFolderAndSelectItems(IntPtr pidlFolder, uint cidl, [In, MarshalAs(UnmanagedType.LPArray)] IntPtr[]? apidl, uint dwFlags);
        /// <summary>
        /// Gọi thư mục chứa tệp lên màn hình và bôi đen tệp. Không mở thêm cửa sổ nếu thư mục đã mở.
        /// Phải gọi trên luồng giao diện (STA).
        /// </summary>
        public static void MoThuMucVaChonTep(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath)) return;
            IntPtr pidlList = ILCreateFromPathW(Path.GetFullPath(filePath));
            if (pidlList == IntPtr.Zero) return;
            try { SHOpenFolderAndSelectItems(pidlList, 0, null, 0); }
            catch (Exception ex) { Debug.WriteLine("MoThuMucVaChonTep: " + ex.Message); }
            finally { ILFree(pidlList); }
        }
        #endregion
        #region 4. Đọc thông tin đơn vị / báo cáo (MỘT kết nối, MỘT lần đọc cho mỗi lần xuất)
        private sealed class ThongTinXuat
        {
            public string Thang = KhoangTrang, Nam = KhoangTrang, Ngay = KhoangTrang, DiaDiem = KhoangTrang; // dùng hiển thị
            public string NamGoc = "";                                        // năm giải mã, có thể rỗng
            public string ThangHT = "";                                       // tháng hệ thống đã định dạng
            public string NamHT = DateTime.Now.Year.ToString(CultureInfo.InvariantCulture);
            public string ChiHuyD = "";
            public string TenTrungDoanDong1 = "", TenTrungDoan = "", TenTieuDoan = "";
            public string KyHieuBaoCao = "...............";
            public string TomTatGhiChu = "";
            public string PTLoai1 = "", PTLoai2 = "", PTLoai3 = "";
            public string LoaiDeNghi = "";
            public string LoaiBaoCao = "", ChonTuan = "";
            public string TenDonViBanHanh = KhoangTrang;
            public string ChucVuDauTien = "", ChucVuNguoiKy = "";
            public bool NguoiKyLaDauTien = true;
        }
        private sealed class ThamSoBCH
        {
            public Module_ChiHuy.CauHinh ChiHuy = new();   // đơn vị chỉ huy chọn ở Form6_2_CaiDat_DanhSachDonVi, cách tính cài ở Form6_9_CaiDat_TyLeBanChiHuy
            public string KyHieuTieuDoan = "D2";
            public string LoaiDeNghi = "";
        }
        private sealed class KetQuaXuat
        {
            public string FilePath = "";
            public string ThuMuc = "";
            public int SoLuong;
            public string ThongBaoKhongDuLieu = null!;   // khác null => không có dữ liệu để xuất
        }
        private static KetQuaXuat TaoKetQuaKhongDuLieu(string thongBao) => new() { ThongBaoKhongDuLieu = thongBao };
        /// <summary>
        /// Mở tệp mẫu Excel ở luồng khác ngay từ đầu, chạy song song với bước đọc CSDL (mở mẫu ~150-300 ms).
        /// Lay() nhận workbook (lỗi mở mẫu ném ra y như gọi new XLWorkbook trực tiếp); không Lay() (dừng sớm/lỗi) thì Dispose tự giải phóng.
        /// Mẫu không tồn tại => không mở trước, Lay() mở như cũ (nơi gọi đã kiểm tra và báo lỗi trước đó).
        /// </summary>
        private sealed class MauMoSong : IDisposable
        {
            private Task<XLWorkbook>? _viec;
            public MauMoSong(string fileMau)
            {
                if (!string.IsNullOrWhiteSpace(fileMau) && File.Exists(fileMau))
                    _viec = Task.Run(() => new XLWorkbook(fileMau));
            }
            public XLWorkbook Lay(string fileMau)
            {
                var v = _viec;
                _viec = null;
                return v != null ? v.GetAwaiter().GetResult() : new XLWorkbook(fileMau);
            }
            public void Dispose()
            {
                var v = _viec;
                _viec = null;
                v?.ContinueWith(t =>
                {
                    if (t.Status == TaskStatus.RanToCompletion) t.Result.Dispose();
                    else _ = t.Exception;   // đã quan sát lỗi: không thành lỗi "chưa quan sát"
                }, TaskScheduler.Default);
            }
        }
        /// <summary>Ảnh chụp bối cảnh (đọc từ các module/UI) lấy trên luồng gọi, để phần xử lý nặng chạy nền an toàn.</summary>
        private readonly record struct BoiCanh(string DuongDanDB, string FileMau, bool LaTanBinh, bool CheDoNam, string[] DonViHopLe);
        private static BoiCanh ChupBoiCanh(bool canDonViHopLe = false)
        {
            string db = Module_DanduongGPS.DuongDanCSDL2;
            DamBaoBangThangHeThong(db);
            bool laTanBinh = Module_TaiKhoan.LayPhienBanPhanMem()?.LaCheDoTanBinh() == true;
            string[] donVi = canDonViHopLe
                ? Module_DonVi.LayDanhSachDonViUuTienArray().Where(x => !string.IsNullOrWhiteSpace(x)).ToArray()
                : Array.Empty<string>();
            return new BoiCanh(db, Module_DanduongGPS.DuongDanCSDL4ex, laTanBinh, Module_HeThong.IsCheDoXetThiDuaNam(), donVi);
        }
        private static string DocCot(SqliteDataReader rd, Dictionary<string, int> ord, GiaiMaCache gm, string tenCot)
        {
            if (!ord.TryGetValue(tenCot, out int i) || rd.IsDBNull(i)) return "";
            return gm.Lay(Convert.ToString(rd.GetValue(i), CultureInfo.InvariantCulture) ?? "");
        }
        private static ThongTinXuat DocThongTinXuat(SqliteConnection conn, GiaiMaCache gm, bool canNguoiKy, bool canDonViBanHanh)
        {
            var tt = new ThongTinXuat();
            // 1) Bảng ThongTin (ID = 1): SELECT * nhưng chỉ lấy đúng các cột cần (chịu được CSDL thiếu cột, không nạp cột nặng)
            using (var cmdTT = conn.CreateCommand())
            {
                cmdTT.CommandText = "SELECT * FROM ThongTin WHERE ID = 1 LIMIT 1";
                using var rdTT = cmdTT.ExecuteReader();
                if (rdTT.Read())
                {
                    var ord = new Dictionary<string, int>(rdTT.FieldCount, StringComparer.OrdinalIgnoreCase);
                    for (int i = 0; i < rdTT.FieldCount; i++) ord[rdTT.GetName(i)] = i;
                    string Doc(string cot) => DocCot(rdTT, ord, gm, cot);
                    tt.Thang = DinhDangSo(Doc("Thang"), 3);
                    tt.Ngay = DinhDangSo(Doc("Ngay"), 10);
                    tt.NamGoc = Doc("Nam");
                    if (tt.NamGoc.Length > 0) { tt.Nam = tt.NamGoc; tt.NamHT = tt.NamGoc; }
                    string diaDiem = Doc("DiaDiem");
                    if (diaDiem.Length > 0) tt.DiaDiem = diaDiem;
                    tt.ChiHuyD = Doc("ChiHuyD");
                    tt.TenTrungDoanDong1 = Doc("textBox1_TenTrungDoanDong1");
                    tt.TenTrungDoan = Doc("TenTrungDoan");
                    tt.TenTieuDoan = Doc("TenTieuDoan");
                    string kyHieu = Doc("KyHieuBaoCao");
                    if (kyHieu.Length > 0) tt.KyHieuBaoCao = kyHieu;
                    tt.TomTatGhiChu = Doc("TomTatGhiChu");
                    tt.PTLoai1 = Doc("PTLoai1");
                    tt.PTLoai2 = Doc("PTLoai2");
                    tt.PTLoai3 = Doc("PTLoai3");
                    tt.LoaiDeNghi = Doc("LoaiDeNghi");
                }
            }
            tt.ThangHT = DocThangHeThong(conn);
            // 2) Loại báo cáo (Tháng/Tuần)
            try
            {
                using var cmdBC = conn.CreateCommand();
                string? bangBC = Module_CheDoDoiTuong.BangChonLoaiBaoCao;   // CBCS: không có => báo cáo theo tháng
                cmdBC.CommandText = bangBC == null ? "SELECT NULL, NULL WHERE 0" : $"SELECT ChonLoaiBaoCao, ChonTuan FROM [{bangBC}] WHERE ID = 1";
                using var rdBC = cmdBC.ExecuteReader();
                if (rdBC.Read())
                {
                    tt.LoaiBaoCao = gm.Lay(rdBC.IsDBNull(0) ? "" : rdBC.GetValue(0).ToString());
                    tt.ChonTuan = gm.Lay(rdBC.IsDBNull(1) ? "" : rdBC.GetValue(1).ToString());
                }
            }
            catch (Exception ex) { GhiNhatKyLoi("Xuất PL: đọc ChonLoaiBaoCao", ex); }
            // 3) Đơn vị ban hành tờ trình (Trình ký CBCS + Tân binh/Học viên)
            if (canDonViBanHanh)
            {
                try
                {
                    using var cmdDV = conn.CreateCommand();
                    cmdDV.CommandText = "SELECT TenDonVi FROM DanhSach_DonViBanHanhToTrinh WHERE ID = 1";
                    object? kq = cmdDV.ExecuteScalar();
                    if (kq != null && kq != DBNull.Value)
                    {
                        string v = gm.Lay(kq.ToString());
                        // Giải mã lỗi => gm.Lay trả lại chính bản mã "v2|/v5|": không in bản mã ra ô A2
                        if (v.Length > 0 && !Module_BaoMatAES.LaChuoiMa(v)) tt.TenDonViBanHanh = v;
                    }
                }
                catch (Exception ex) { GhiNhatKyLoi("Xuất PL: đọc đơn vị ban hành", ex); }
            }
            // 4) Người ký (ChiHuyD / ChiHuyD_TanBinh / ChiHuyD_HocVien – tên bảng cố định, không nhận từ bên ngoài)
            if (canNguoiKy)
            {
                string bang = Module_CheDoDoiTuong.BangChiHuyD;
                using var cmdCH = conn.CreateCommand();
                cmdCH.CommandText = $"SELECT HoVaTen, ChucVu FROM [{bang}] ORDER BY ID ASC";
                using var rdCH = cmdCH.ExecuteReader();
                int soDong = 0;
                bool khop = false;
                while (rdCH.Read())
                {
                    soDong++;
                    string ht = gm.Lay(rdCH.IsDBNull(0) ? "" : rdCH.GetValue(0).ToString());
                    string cv = gm.Lay(rdCH.IsDBNull(1) ? "" : rdCH.GetValue(1).ToString());
                    if (soDong == 1) tt.ChucVuDauTien = cv;
                    if (!khop && ht.Equals(tt.ChiHuyD, StringComparison.OrdinalIgnoreCase))
                    {
                        khop = true;
                        tt.ChucVuNguoiKy = cv;
                        tt.NguoiKyLaDauTien = soDong == 1;
                    }
                }
                if (!khop) { tt.ChucVuNguoiKy = tt.ChucVuDauTien; tt.NguoiKyLaDauTien = true; }
            }
            return tt;
        }
        /// <summary>
        /// Đọc cả bảng danh sách. Không dùng DataTable.Load (10.000 dòng ~300 ms: dựng khóa chính + ràng buộc + đổi kiểu từng ô);
        /// cột kiểu object giữ nguyên giá trị SQLite trả về (chuỗi/số/null) nên LayChuoi ra đúng chuỗi như trước (~55 ms).
        /// </summary>
        private static DataTable DocDanhSach(SqliteConnection conn)
        {
            var dt = new DataTable();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = $"SELECT * FROM {Module_TaiKhoan.BangDanhSach}";
            using var rd = cmd.ExecuteReader();
            int soCot = rd.FieldCount;
            for (int i = 0; i < soCot; i++) dt.Columns.Add(rd.GetName(i), typeof(object));
            var giaTri = new object[soCot];
            dt.BeginLoadData();
            while (rd.Read())
            {
                rd.GetValues(giaTri);
                dt.Rows.Add(giaTri);
            }
            dt.EndLoadData();
            return dt;
        }
        /// <summary>
        /// Chế độ Năm: tóm tắt kết quả các tháng của từng người ("6 Loại 1; 6 Loại 2") lấy từ TS_Loai1..4 của bảng thi đua năm hiện tại (CSDL4),
        /// ghép MỘT-MỘT với danh sách theo Số hiệu (chưa có thì Họ tên + Đơn vị) như Module_XuatPhieu. Người không có trong bảng thi đua => "".
        /// </summary>
        private static string[] TomTatSoThangTheoLoai(GiaiMaCache gm, DataTable dt)
        {
            int n = dt.Rows.Count;
            var kq = new string[n];
            Array.Fill(kq, "");
            string csdl4 = Module_DanduongGPS.DuongDanCSDL4;
            if (n == 0 || string.IsNullOrWhiteSpace(csdl4)) return kq;
            var nguon = new Module_DongBoThiDua.Nguoi[n];
            for (int i = 0; i < n; i++)
            {
                DataRow r = dt.Rows[i];
                nguon[i] = new Module_DongBoThiDua.Nguoi(gm.Lay(LayChuoi(r, "HoVaTen")), gm.Lay(LayChuoi(r, "SoHieu")), gm.Lay(LayChuoi(r, "DonVi")));
            }
            var dich = new List<Module_DongBoThiDua.Nguoi>(n);
            var soThang = new List<int[]>(n);
            using (var conn = MoKetNoi(csdl4))
            {
                using var cmd = conn.CreateCommand();
                cmd.CommandText = $"SELECT HoVaTen, SoHieu, DonVi, TS_Loai1, TS_Loai2, TS_Loai3, TS_Loai4 FROM [{Module_CheDoDoiTuong.ThiDuaThang(CheDoDoiTuong.CBCS)}] ORDER BY ID";
                using var rd = cmd.ExecuteReader();
                while (rd.Read())
                {
                    string Doc(int c) => rd.IsDBNull(c) ? "" : gm.Lay(Convert.ToString(rd.GetValue(c), CultureInfo.InvariantCulture));
                    dich.Add(new Module_DongBoThiDua.Nguoi(Doc(0), Doc(1), Doc(2)));
                    var so = new int[4];
                    for (int k = 0; k < 4; k++) int.TryParse(Doc(3 + k), NumberStyles.Integer, CultureInfo.InvariantCulture, out so[k]);
                    soThang.Add(so);
                }
            }
            int[] ghep = Module_DongBoThiDua.GhepMotMot(nguon, dich, out _);
            string[] ten = { Module_HeThong.Loai_1, Module_HeThong.Loai_2, Module_HeThong.Loai_3, Module_HeThong.Loai_4 };
            for (int i = 0; i < n; i++)
            {
                if (ghep[i] < 0) continue;
                var so = soThang[ghep[i]];
                var phan = new List<string>(4);
                for (int k = 0; k < 4; k++) if (so[k] > 0) phan.Add($"{so[k]} {ten[k]}");
                kq[i] = string.Join("; ", phan);
            }
            return kq;
        }
        /// <summary>Ô "Xin ý kiến": dòng trên là ghi chú/"Họp xét", dòng dưới là tóm tắt các tháng (chế độ Năm).</summary>
        private static string GopYKien(string dongTren, string tomTat)
            => tomTat.Length == 0 ? dongTren : dongTren.Length == 0 ? tomTat : dongTren + "\n" + tomTat;
        private static DataTable DocBangTyLe()
        {
            // Dùng đúng kết quả Bảng 2 mà Form1_6_HeThong_TrangChu vừa tính cho CHẾ ĐỘ ĐANG CHẠY (CBCS / Tân binh / Học viên).
            // Không còn bảng TyLe trong CSDL; chưa tính (hoặc vừa đổi chế độ) => dừng xuất, không ghi số sai.
            if (Module_TyLeBang2.Hien is KetQuaBang2 kq) return Module_TyLeBang2.TaoBangTyLe(kq);
            throw new InvalidOperationException(Module_TyLeBang2.ThongBaoChuaTinh);
        }
        // Đọc ô bảng TyLe an toàn (thiếu dòng/cột => rỗng, không văng IndexOutOfRange)
        private static string TyLeStr(DataTable dt, int dong, string cot) =>
            dong >= 0 && dong < dt.Rows.Count && dt.Columns.Contains(cot)
                ? Convert.ToString(dt.Rows[dong][cot], CultureInfo.InvariantCulture) ?? ""
                : "";
        private static ThamSoBCH DocThamSoBCH(SqliteConnection conn, GiaiMaCache gm, ThongTinXuat tt)
        {
            var ts = new ThamSoBCH { LoaiDeNghi = tt.LoaiDeNghi };
            // Lỗi đọc cài đặt => ném ra ngoài, không lặng lẽ xuất sai đơn vị / sai cách tính.
            ts.ChiHuy = Module_ChiHuy.DocCauHinh(conn);
            try
            {
                using var cmd = conn.CreateCommand();
                cmd.CommandText = "SELECT KyHieu_TieuDoan FROM KyHieu_DonVi WHERE ID = 1";
                object? res = cmd.ExecuteScalar();
                if (res != null && res != DBNull.Value)
                {
                    string v = gm.Lay(res.ToString());
                    if (v.Length > 0) ts.KyHieuTieuDoan = v;
                }
            }
            catch { /* giữ mặc định "D2" */ }
            return ts;
        }
        private static void DamBaoBangThangHeThong(string db)
        {
            if (_daDamBaoBangThang) return;
            try
            {
                using var conn = MoKetNoi(db, chiDoc: false);
                using var cmd = conn.CreateCommand();
                cmd.CommandText = "CREATE TABLE IF NOT EXISTS ThangHeThong (ID INTEGER PRIMARY KEY, Thang TEXT);";
                cmd.ExecuteNonQuery();
                _daDamBaoBangThang = true;
            }
            catch (Exception ex) { Debug.WriteLine("DamBaoBangThangHeThong: " + ex.Message); }
        }
        private static string DinhDangThangHeThong(string thang) =>
            int.TryParse(thang, NumberStyles.Integer, CultureInfo.InvariantCulture, out int so)
                ? (so == 1 || so == 2 ? so.ToString("00", CultureInfo.InvariantCulture) : so.ToString(CultureInfo.InvariantCulture))
                : thang;
        private static string DocThangHeThong(SqliteConnection conn)
        {
            string thang = DateTime.Now.Month.ToString(CultureInfo.InvariantCulture);
            try
            {
                using var cmd = conn.CreateCommand();
                cmd.CommandText = "SELECT Thang FROM ThangHeThong WHERE ID = 1";
                object? res = cmd.ExecuteScalar();
                if (res != null && res != DBNull.Value)
                {
                    string? t = Convert.ToString(res, CultureInfo.InvariantCulture)?.Trim();
                    if (!string.IsNullOrEmpty(t)) thang = t;
                }
            }
            catch (Exception ex) { Debug.WriteLine("DocThangHeThong: " + ex.Message); }
            return DinhDangThangHeThong(thang);
        }
        private static string ChuoiThoiGian(ThongTinXuat tt)
        {
            if (tt.LoaiBaoCao.Equals("Tuần", StringComparison.OrdinalIgnoreCase) && !string.IsNullOrWhiteSpace(tt.ChonTuan))
            {
                string t = tt.ChonTuan.Trim().ToUpperInvariant();
                if (!t.Contains("TUẦN")) t = "TUẦN " + t;
                return $"{t} THÁNG {tt.ThangHT}/{tt.NamHT}";
            }
            return $"THÁNG {tt.ThangHT}/{tt.NamHT}";
        }
        private static string TaoTieuDeBaoCao(ThongTinXuat tt)
        {
            if (string.IsNullOrWhiteSpace(tt.ThangHT) || string.IsNullOrWhiteSpace(tt.NamGoc)) return "";
            if (tt.LoaiBaoCao.Equals("Tháng", StringComparison.OrdinalIgnoreCase))
                return $"DANH SÁCH ĐỀ NGHỊ XÉT PHÂN LOẠI THI ĐUA THÁNG {tt.ThangHT}/{tt.NamGoc}";
            if (tt.LoaiBaoCao.Equals("Tuần", StringComparison.OrdinalIgnoreCase))
            {
                if (string.IsNullOrWhiteSpace(tt.ChonTuan))
                    return $"DANH SÁCH ĐỀ NGHỊ XÉT PHÂN LOẠI THI ĐUA THÁNG {tt.ThangHT}/{tt.NamGoc}";
                return $"DANH SÁCH ĐỀ NGHỊ XÉT PHÂN LOẠI THI ĐUA {tt.ChonTuan.ToUpperInvariant()} THÁNG {tt.ThangHT}/{tt.NamGoc}";
            }
            return "";
        }
        public static bool LayThongTinDonVi(out string tenTrungDoan, out string tenTieuDoan, out string tomTatGhiChu)
        {
            tenTrungDoan = "";
            tenTieuDoan = "";
            tomTatGhiChu = "";
            try
            {
                string dbPath = Module_DanduongGPS.DuongDanCSDL2;
                if (string.IsNullOrWhiteSpace(dbPath) || !File.Exists(dbPath)) return false;
                using var cn = MoKetNoi(dbPath);
                using var cmd = cn.CreateCommand();
                cmd.CommandText = "SELECT TenTrungDoan, TenTieuDoan, TomTatGhiChu FROM ThongTin ORDER BY ID ASC LIMIT 1";
                using var rd = cmd.ExecuteReader();
                if (!rd.Read()) return false;
                tenTrungDoan = SafeDecrypt(rd, "TenTrungDoan");
                tenTieuDoan = SafeDecrypt(rd, "TenTieuDoan");
                tomTatGhiChu = SafeDecrypt(rd, "TomTatGhiChu");
                return true;
            }
            catch
            {
                return false;
            }
        }
        private static string SafeDecrypt(SqliteDataReader rd, string columnName)
        {
            try
            {
                int idx = rd.GetOrdinal(columnName);
                if (rd.IsDBNull(idx)) return "";
                string raw = rd.GetString(idx);
                if (string.IsNullOrWhiteSpace(raw)) return "";
                return Module_BaoMatAES.GiaiMa(raw);
            }
            catch
            {
                return "";
            }
        }
        #endregion
        #region 5. Hàm dựng Excel dùng chung (định dạng theo khối thay vì từng ô)
        private static void GhiO(IXLCell cell, string text, int size, bool bold = false, bool italic = false,
            XLAlignmentHorizontalValues ngang = XLAlignmentHorizontalValues.Center)
        {
            cell.Value = text;
            var st = cell.Style;
            st.Font.FontName = Module_HeThong.Font_Times_New_Roman;
            st.Font.FontSize = size;
            st.Font.Bold = bold;
            st.Font.Italic = italic;
            st.Alignment.Horizontal = ngang;
            st.Alignment.Vertical = XLAlignmentVerticalValues.Center;
        }
        // Gạch chân phần giữa chuỗi: motPhanHai=true => 1/2 chuỗi (xuất lẻ), false => 1/3 chuỗi (xuất tất cả) – giữ đúng hành vi cũ
        private static void GachChan(IXLCell cell, string text, bool motPhanHai)
        {
            if (cell == null || string.IsNullOrWhiteSpace(text)) return;
            cell.Value = text;
            int n = text.Length;
            int gach = motPhanHai ? (int)Math.Ceiling(n / 2.0) : (int)Math.Round(n / 3.0);
            if (gach <= 0) return;
            cell.GetRichText().Substring((n - gach) / 2, gach).SetUnderline();
        }
        private static void GachChanTenDonViBanHanh(IXLRange range, string text)
        {
            if (range == null || string.IsNullOrWhiteSpace(text)) return;
            range.Merge();
            range.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            range.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
            var cell = range.Cell(1, 1);
            cell.Value = string.Empty;
            var rt = cell.GetRichText();
            rt.ClearText();
            var (start, gach) = ViTriGachChan(text.Length);
            void Them(string s, bool gachChan)
            {
                if (string.IsNullOrEmpty(s)) return;
                rt.AddText(s).SetFontName(Module_HeThong.Font_Times_New_Roman).SetFontSize(12).SetBold(true)
                  .SetUnderline(gachChan ? XLFontUnderlineValues.Single : XLFontUnderlineValues.None);
            }
            Them(text.Substring(0, start), false);
            Them(text.Substring(start, gach), true);
            Them(text.Substring(start + gach), false);
        }
        /// <summary>Đoạn giữa được gạch chân của tên đơn vị dài <paramref name="n"/> ký tự (tờ trình và phiếu biểu quyết dùng chung).</summary>
        internal static (int Start, int Gach) ViTriGachChan(int n)
        {
            if (n <= 2) return (0, n);                    // 1-2 ký tự: gạch hết
            if (n == 3) return (1, 1);                    // 3 ký tự: chỉ gạch ký tự giữa
            int half = (int)Math.Round(n / 2.0);
            int gach = n % 2 != 0 ? (half % 2 != 0 ? half : half + 1) : (half % 2 == 0 ? half : half + 1);
            if (gach > n) gach = n;
            return ((n - gach) / 2, gach);
        }
        private static void DinhDangKhoiDuLieu(IXLWorksheet ws, int tuDong, int denDong, int soCot)
        {
            Module_ExcelAnToan.ApKieuKhoi(ws, tuDong, 1, denDong, soCot, st =>
            {
                st.Font.FontName = Module_HeThong.Font_Times_New_Roman;
                st.Font.FontSize = 13;
                st.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                st.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                Module_ExcelAnToan.VienManh(st);
                st.NumberFormat.Format = "@";
            });
        }
        private static void ThuNhoGhiChuDai(IXLWorksheet ws, List<int> cacDong, int cot)
        {
            foreach (int d in cacDong)
            {
                var st = ws.Cell(d, cot).Style;
                st.Font.FontSize = 12;
                st.Alignment.WrapText = true;
            }
        }
        /// <summary>Dòng có ô "Xin ý kiến" nhiều dòng/dài: cao tối thiểu 30 (đơn vị hiển thị trong Excel, = 40 pixel) để 2 dòng chữ 12 không bị cắt. Gọi SAU AdjustToContents.</summary>
        private static void NangChieuCaoDongGhiChu(IXLWorksheet ws, List<int> cacDong)
        {
            foreach (int d in cacDong)
                if (ws.Row(d).Height < 30) ws.Row(d).Height = 30;
        }
        private static void GhiDongNhom(IXLWorksheet ws, int row, int soCot, string text, bool fontChuan)
        {
            var rg = ws.Range(row, 1, row, soCot);
            rg.Merge();
            rg.Value = text;
            var st = rg.Style;
            st.Font.Bold = true;
            if (fontChuan)
            {
                st.Font.FontName = Module_HeThong.Font_Times_New_Roman;
                st.Font.FontSize = 13;
                st.Alignment.Vertical = XLAlignmentVerticalValues.Center;
            }
            st.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            st.Fill.BackgroundColor = XLColor.LightGray;
            st.Border.OutsideBorder = XLBorderStyleValues.Thin;
            if (fontChuan) st.Border.OutsideBorderColor = XLColor.Black;
        }
        private static List<DataColumn> LayCotXuat(DataTable dt)
        {
            var ds = new List<DataColumn>(dt.Columns.Count);
            foreach (DataColumn c in dt.Columns)
                if (c.ColumnName is not ("ID" or "STT" or "PhanLoai" or "GhiChu")) ds.Add(c);
            return ds;
        }
        private static int KhoaSTT(DataRow r, bool coCot) =>
            coCot && int.TryParse(Convert.ToString(r["STT"], CultureInfo.InvariantCulture), NumberStyles.Integer, CultureInfo.InvariantCulture, out int s)
                ? s : int.MaxValue;
        // Sắp theo STT tăng dần, STT không phải số xếp cuối (OrderBy ổn định, khoá tính 1 lần/dòng)
        private static List<DataRow> SapXepTheoSTT(DataTable dt, IEnumerable<DataRow> data)
        {
            bool co = dt.Columns.Contains("STT");
            return data.OrderBy(r => KhoaSTT(r, co)).ToList();
        }
        private static void GhiODongKy(IXLWorksheet ws, ref int dong, string text)
        {
            ws.Range(dong, 6, dong, 10).Merge();
            var c = ws.Cell(dong, 6);
            c.Value = text;
            var st = c.Style;
            st.Font.Bold = true;
            st.Font.FontName = Module_HeThong.Font_Times_New_Roman;
            st.Font.FontSize = 14;
            st.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            st.Alignment.Vertical = XLAlignmentVerticalValues.Center;
            dong++;
        }
        private static void GhiDonViA1A3(IXLWorksheet ws, ThongTinXuat tt, bool gachMotPhanHai)
        {
            GhiO(ws.Cell("A1"), string.IsNullOrWhiteSpace(tt.TenTrungDoanDong1) ? KhoangTrang : tt.TenTrungDoanDong1, 13);
            if (!string.IsNullOrWhiteSpace(tt.TenTrungDoan))
            {
                GhiO(ws.Cell("A2"), tt.TenTrungDoan, 13);
                GhiO(ws.Cell("A3"), tt.TenTieuDoan, 13, bold: true);
                GachChan(ws.Cell("A3"), tt.TenTieuDoan, gachMotPhanHai);
            }
            else
            {
                GhiO(ws.Cell("A2"), tt.TenTieuDoan, 13, bold: true);
                GachChan(ws.Cell("A2"), tt.TenTieuDoan, gachMotPhanHai);
                var a3 = ws.Cell("A3");
                a3.Value = "";
                a3.Style.Font.Bold = false;
            }
        }
        /// <summary>Chữ ký + A1..A3 + A6 + A7 + E4 của một sheet danh sách (dùng chung cho xuất lẻ và xuất tất cả).</summary>
        private static void GhiTieuDeVaKyTen(IXLWorksheet ws, ThongTinXuat tt, string phanLoai, int dongTong,
            bool inHoaChucVu, bool gachMotPhanHai, GiaiMaCache gm)
        {
            string CV(string s) => inHoaChucVu ? s.ToUpperInvariant() : s;
            int dongKy = dongTong + 1;
            if (tt.NguoiKyLaDauTien) GhiODongKy(ws, ref dongKy, CV(tt.ChucVuDauTien));
            else
            {
                GhiODongKy(ws, ref dongKy, "KT. " + CV(tt.ChucVuDauTien));
                GhiODongKy(ws, ref dongKy, CV(tt.ChucVuNguoiKy));
            }
            dongKy += 4;
            GhiODongKy(ws, ref dongKy, tt.ChiHuyD);
            GhiDonViA1A3(ws, tt, gachMotPhanHai);
            GhiO(ws.Cell("A6"),
                $"CBCS ĐỀ NGHỊ {ChuanHoaPhanLoaiTieuDe(gm, phanLoai)} TRONG PHONG TRÀO THI ĐUA \"VÌ ANTQ\" {ChuoiThoiGian(tt)}",
                14, bold: true);
            var cellA7 = ws.Cell("A7");
            cellA7.Clear(XLClearOptions.Contents);
            var rt = cellA7.GetRichText();
            rt.AddText("(Kèm theo Báo cáo ").SetFontName(Module_HeThong.Font_Times_New_Roman).SetFontSize(14).SetItalic();
            rt.AddText($"số:             {tt.KyHieuBaoCao}, ngày {tt.Ngay}/{tt.Thang}/{tt.Nam}")
              .SetFontName(Module_HeThong.Font_Times_New_Roman).SetFontSize(14).SetItalic().SetUnderline();
            rt.AddText(" của " + VietHoaChuDau(tt.TenTieuDoan, "      ") + ")")
              .SetFontName(Module_HeThong.Font_Times_New_Roman).SetFontSize(14).SetItalic();
            cellA7.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            GhiO(ws.Cell("E4"), $"{tt.DiaDiem}, ngày {tt.Ngay} tháng {tt.Thang} năm {tt.Nam}", 14, italic: true);
        }
        /// <summary>Đổ bảng CBCS vào sheet (từ dòng 10) – dữ liệu ghi từng ô, định dạng theo KHỐI. Trả về dòng "Tổng cộng".</summary>
        private static void GhiSheetCBCS(IXLWorksheet ws, DataTable dt, List<DataRow> data, GiaiMaCache gm,
            bool laTanBinh, int coChuSTT, string? phanLoaiCotJ, out int dongTong)
        {
            const int rowStart = 10;
            var cols = LayCotXuat(dt);
            var dataXuat = SapXepTheoSTT(dt, data);
            // Dựng dòng trên RAM rồi nạp bằng InsertData (2 khối: A..[cột cuối] và cột J), thay vì gán từng ô.
            // Cột J nạp SAU để giữ đúng thứ tự ghi đè như bản cũ khi số cột xuất chạm tới cột J.
            var khoiChinh = new List<object?[]>();
            var khoiJ = new List<object?[]>();
            int stt = 1;
            foreach (DataRow r in dataXuat)
            {
                var d = new object?[cols.Count + 1];
                d[0] = stt++;
                for (int c = 0; c < cols.Count; c++)
                {
                    int excelCol = c + 2;
                    d[c + 1] = (laTanBinh && excelCol == 3) ? "" : gm.Lay(LayChuoi(r, cols[c]));
                }
                khoiChinh.Add(d);
                khoiJ.Add(new object?[] { phanLoaiCotJ ?? gm.Lay(LayChuoi(r, "PhanLoai")) });
            }
            Module_ExcelAnToan.NapDong(ws, rowStart, 1, khoiChinh);
            Module_ExcelAnToan.NapDong(ws, rowStart, 10, khoiJ);
            int row = rowStart + khoiChinh.Count;
            if (row > rowStart)
            {
                int cuoi = row - 1;
                // ApKieuKhoi: cùng kết quả gán Range(...).Style nhưng không duyệt lại cả khối cho mỗi thuộc tính
                Module_ExcelAnToan.ApKieuKhoi(ws, rowStart, 1, cuoi, 1, stSTT =>
                {
                    stSTT.Font.FontName = Module_HeThong.Font_Times_New_Roman;
                    stSTT.Font.FontSize = coChuSTT;
                    stSTT.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    stSTT.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                });
                if (cols.Count > 0)
                {
                    Module_ExcelAnToan.ApKieuKhoi(ws, rowStart, 2, cuoi, cols.Count + 1, stBody =>
                    {
                        stBody.NumberFormat.Format = "@";
                        stBody.Font.FontName = Module_HeThong.Font_Times_New_Roman;
                        stBody.Font.FontSize = 13;
                        stBody.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        stBody.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    });
                    ws.Range(rowStart, 2, cuoi, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                    if (cols.Count >= 4)
                        ws.Range(rowStart, 5, cuoi, 5).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                }
                Module_ExcelAnToan.ApKieuKhoi(ws, rowStart, 10, cuoi, 10, stJ =>
                {
                    stJ.Font.FontName = Module_HeThong.Font_Times_New_Roman;
                    stJ.Font.FontSize = 13;
                    stJ.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    stJ.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                });
                Module_ExcelAnToan.ApKieuKhoi(ws, rowStart, 1, cuoi, 11, Module_ExcelAnToan.VienManh);
            }
            ws.Range(row, 1, row, 11).Merge();
            var tong = ws.Cell(row, 1);
            tong.Value = $"Tổng cộng: {data.Count} {Module_HeThong.Tu_dong_chi}./.";
            var stTong = tong.Style;
            stTong.Font.Bold = true;
            stTong.Font.Italic = true;
            stTong.Font.FontName = Module_HeThong.Font_Times_New_Roman;
            stTong.Font.FontSize = 14;
            stTong.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
            dongTong = row;
        }
        /// <summary>Đổ bảng Tân binh bằng InsertData (1 lệnh) + định dạng theo khối.</summary>
        private static bool GhiSheetTanBinh(IXLWorksheet ws, List<DataRow> data, GiaiMaCache gm, out int dongTong, out string phanLoaiDau)
        {
            const int rowStart = 10;
            dongTong = 0;
            phanLoaiDau = "";
            var list = new List<CbcDTO>(data.Count);
            for (int i = 0; i < data.Count; i++)
            {
                DataRow r = data[i];
                list.Add(new CbcDTO
                {
                    STT = i + 1,
                    HoVaTen = gm.Lay(LayChuoi(r, "HoVaTen")),
                    SoHieuCAND = "",   // TÂN BINH KHÔNG CÓ SỐ HIỆU
                    NamSinh = gm.Lay(LayChuoi(r, "NamSinh")),
                    QueQuan = gm.Lay(LayChuoi(r, "QueQuan")),
                    NgayVaoCAND = gm.Lay(LayChuoi(r, "NgayVaoCAND")),
                    CapBac = gm.Lay(LayChuoi(r, "CapBac")),
                    ChucVu = gm.Lay(LayChuoi(r, "ChucVu")),
                    DonVi = gm.Lay(LayChuoi(r, "DonVi")),
                    PhanLoai = gm.Lay(LayChuoi(r, "PhanLoai")),
                    GhiChu = ""
                });
            }
            if (list.Count == 0) return false;
            ws.Cell(rowStart, 1).InsertData(list);
            int rowEnd = rowStart + list.Count - 1;
            Module_ExcelAnToan.ApKieuKhoi(ws, rowStart, 1, rowEnd, 11, st =>
            {
                st.Font.FontName = Module_HeThong.Font_Times_New_Roman;
                st.Font.FontSize = 13;
                st.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                Module_ExcelAnToan.VienManh(st);
                st.NumberFormat.Format = "@";
            });
            ws.Range(rowStart, 2, rowEnd, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
            ws.Range(rowStart, 5, rowEnd, 5).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
            foreach (int col in new[] { 1, 3, 4, 6, 7, 8, 9, 10, 11 })
                ws.Range(rowStart, col, rowEnd, col).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            // (Bỏ vòng lặp thu nhỏ chữ cột Ghi chú: Tân binh luôn để trống GhiChu nên không bao giờ chạy)
            int rowTong = rowEnd + 1;
            var rangeTong = ws.Range(rowTong, 1, rowTong, 11);
            rangeTong.Merge();
            rangeTong.Value = $"Tổng cộng: {list.Count} {Module_HeThong.Tu_dong_chi}./.";
            var stTong = rangeTong.Style;
            stTong.Font.Bold = true;
            stTong.Font.Italic = true;
            stTong.Font.FontName = Module_HeThong.Font_Times_New_Roman;
            stTong.Font.FontSize = 14;
            stTong.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
            dongTong = rowTong;
            phanLoaiDau = list[0].PhanLoai;
            return true;
        }
        /// <summary>Ghi dòng "Tổng QS ..." (A7) + khối "Ghi chú" chi tiết bảng TyLe. Trả về dòng trống kế tiếp.</summary>
        private static int GhiTongQSVaGhiChu(IXLWorksheet ws, DataTable dtTyLe, ThongTinXuat tt, string tuTongQS,
            string nhan1, string nhan2, string nhan3, bool thayLoaiTrongMoTa)
        {
            var rangeTQS = ws.Range(7, 1, 7, 7);
            rangeTQS.Merge();
            var stQS = rangeTQS.Style;
            stQS.Font.FontName = Module_HeThong.Font_Times_New_Roman;
            stQS.Font.FontSize = 12;
            stQS.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            stQS.Alignment.Vertical = XLAlignmentVerticalValues.Center;
            // % lấy cùng nguồn với số "Cần đạt" (Bảng 2 Form1_6_HeThong_TrangChu vừa tính); PTLoai trong CSDL chỉ có sau khi bấm Lưu nên có thể cũ.
            var kq = Module_TyLeBang2.Hien;
            string SoPT(double v) => v.ToString("0.##", CultureInfo.InvariantCulture);
            string pt1 = kq != null ? SoPT(kq.TyLeLoai1) : tt.PTLoai1;
            string pt2 = kq != null ? SoPT(kq.TyLeLoai2) : tt.PTLoai2;
            string pt3 = kq != null ? SoPT(kq.TyLeLoai3) : tt.PTLoai3;
            // Chỉ tiêu theo số lượng cụ thể (Tân binh / Học viên): không có % để ghi, chỉ ghi số đồng chí (Loại 2 là Loại 2 riêng)
            string Pt(string pt) => kq?.TheoSoLuong == true ? "" : $" {pt}%";
            rangeTQS.Value = $"Tổng QS {TyLeStr(dtTyLe, 0, "KQ Can dat")} {tuTongQS} (Trong đó: " +
                             $"{nhan1}{Pt(pt1)} = {TyLeStr(dtTyLe, 1, "KQ Can dat")} đ/c, " +
                             $"{nhan2}{Pt(pt2)} = {TyLeStr(dtTyLe, 2, "KQ Can dat")} đ/c, " +
                             $"{nhan3}{Pt(pt3)} = {TyLeStr(dtTyLe, 3, "KQ Can dat")} đ/c)";
            stQS.Font.FontSize = ChonCoChuVuaMotDong(ws, 1, 7, rangeTQS.FirstCell().GetString(), 14, 7);
            int lastRowB = ws.Column(2).LastCellUsed()?.Address.RowNumber ?? 11;
            int startRow = lastRowB + 2;
            var rangeGhiChu = ws.Range(startRow, 1, startRow, 7);
            rangeGhiChu.Merge();
            rangeGhiChu.Value = "Ghi chú:";
            var stGC = rangeGhiChu.Style;
            stGC.Font.FontName = Module_HeThong.Font_Times_New_Roman;
            stGC.Font.FontSize = 12;
            stGC.Font.Bold = true;
            stGC.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
            stGC.Alignment.Vertical = XLAlignmentVerticalValues.Center;
            startRow++;
            for (int i = 0; i < dtTyLe.Rows.Count && i < 6; i++)
            {
                if (int.TryParse(TyLeStr(dtTyLe, i, "KQ Can dat"), out int kqCanDat) && kqCanDat == 0) continue;
                string thongTin = TyLeStr(dtTyLe, i, "Thong tin");
                string kqGuiE29 = TyLeStr(dtTyLe, i, "KQ Gui E29");
                string ketLuan = TyLeStr(dtTyLe, i, "Ket luan");
                if (thayLoaiTrongMoTa)
                {
                    thongTin = thongTin.Replace(Module_HeThong.Loai_1, Module_HeThong.PL_CSTD)
                                       .Replace(Module_HeThong.Loai_2, Module_HeThong.PL_CSTT)
                                       .Replace(Module_HeThong.Loai_3, Module_HeThong.PL_HTNV)
                                       .Replace(Module_HeThong.Loai_4, Module_HeThong.PL_KHTNV);
                }
                string cellValue = thongTin + " " + kqGuiE29;
                if (!string.IsNullOrWhiteSpace(ketLuan)) cellValue += " - " + ketLuan;
                if (i == 0) cellValue += ".";
                var range = ws.Range(startRow, 1, startRow, 7);
                range.Merge();
                range.Value = cellValue;
                var st = range.Style;
                st.Font.FontName = Module_HeThong.Font_Times_New_Roman;
                st.Font.FontSize = 13;
                st.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                st.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                startRow++;
            }
            return startRow;
        }
        /// <summary>Cỡ chữ Times New Roman lớn nhất (bước 0,5; từ <paramref name="toiDa"/> xuống <paramref name="toiThieu"/>) để <paramref name="text"/> nằm gọn MỘT dòng trong vùng gộp từ cột <paramref name="cotDau"/> đến <paramref name="cotCuoi"/>.</summary>
        private static double ChonCoChuVuaMotDong(IXLWorksheet ws, int cotDau, int cotCuoi, string text, double toiDa, double toiThieu)
        {
            double chieuRongCot = 0;
            for (int c = cotDau; c <= cotCuoi; c++) chieuRongCot += ws.Column(c).Width;
            double diem = (chieuRongCot * 7 + 5 * (cotCuoi - cotDau + 1)) * 0.75 * 0.94;   // ký tự -> pixel -> điểm, chừa lề an toàn
            using var bmp = new System.Drawing.Bitmap(1, 1);
            using var g = System.Drawing.Graphics.FromImage(bmp);
            g.PageUnit = System.Drawing.GraphicsUnit.Point;
            for (double co = toiDa; co > toiThieu; co -= 0.5)
            {
                using var f = new System.Drawing.Font(Module_HeThong.Font_Times_New_Roman, (float)co, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
                if (g.MeasureString(text, f, int.MaxValue, System.Drawing.StringFormat.GenericTypographic).Width <= diem) return co;
            }
            return toiThieu;
        }
        private static void GhiNgayDiaDiemC4(IXLWorksheet ws, ThongTinXuat tt)
        {
            var c = ws.Cell("C4");
            c.Value = $"{tt.DiaDiem}, ngày {tt.Ngay} tháng {tt.Thang} năm {tt.Nam}";
            c.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            c.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
        }
        private static void GhiTieuDeA6(IXLWorksheet ws, ThongTinXuat tt)
        {
            string tieuDe = TaoTieuDeBaoCao(tt);
            if (tieuDe.Length == 0) return;   // không có tiêu đề hợp lệ thì GIỮ NGUYÊN nội dung mẫu, không xoá trắng A6
            var rg = ws.Range("A6:G6");
            rg.Value = tieuDe.ToUpperInvariant();
            var st = rg.Style;
            st.Font.Bold = true;
            st.Font.FontName = Module_HeThong.Font_Times_New_Roman;
            st.Font.FontSize = 13;
            st.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            st.Alignment.Vertical = XLAlignmentVerticalValues.Center;
        }
        #endregion
        #region 6. Ánh xạ tên danh hiệu theo Chế độ xét NĂM
        public static string GetTenSheet(string pl) => pl switch
        {
            Module_HeThong.Loai_1 => "LOAI_1",
            Module_HeThong.Loai_2 => "LOAI_2",
            Module_HeThong.Loai_3 => "LOAI_3",
            Module_HeThong.Loai_4 => "LOAI_4",
            _ => "KHONG_PL"
        };
        // Lõi duy nhất thay cho 2 bản sao trước đây (bản cũ còn gõ nhầm Loai_3 cho LOAI_4 ở từ khoá A6).
        private static void AnhXaCheDoNamCore(XLWorkbook wb, string? singlePhanLoai, bool cheDoNam, string thayKhongPlCotJ)
        {
            if (wb == null || !cheDoNam) return;
            var cauHinh = new (string Sheet, string[] KhoaJ, string ThayJ, string[] KhoaA6, string ThayA6)[]
            {
                ("LOAI_1", new[] { Module_HeThong.Loai_1, "LOẠI 1" }, Module_HeThong.PL_CSTD, new[] { "LOẠI 1", Module_HeThong.Loai_1 }, Module_HeThong.PL_CSTD),
                ("LOAI_2", new[] { Module_HeThong.Loai_2, "LOẠI 2" }, Module_HeThong.PL_CSTT, new[] { "LOẠI 2", Module_HeThong.Loai_2 }, Module_HeThong.PL_CSTT),
                ("LOAI_3", new[] { Module_HeThong.Loai_3, "LOẠI 3" }, Module_HeThong.PL_HTNV, new[] { "LOẠI 3", Module_HeThong.Loai_3 }, Module_HeThong.PL_HTNV),
                ("LOAI_4", new[] { Module_HeThong.Loai_4, "LOẠI 4" }, Module_HeThong.PL_KHTNV, new[] { "LOẠI 4", Module_HeThong.Loai_4 }, Module_HeThong.PL_KHTNV),
                ("KHONG_PL", new[] { "Không PL", "KHÔNG PL", "Chưa PL", Module_HeThong.PL_KHONG_PL }, thayKhongPlCotJ, new[] { "Không PL", "KHÔNG PL" }, "KHÔNG PHÂN LOẠI")
            };
            string? sheetDich = string.IsNullOrEmpty(singlePhanLoai) ? null : GetTenSheet(singlePhanLoai);
            foreach (var cfg in cauHinh)
            {
                if (sheetDich != null && !cfg.Sheet.Equals(sheetDich, StringComparison.OrdinalIgnoreCase)) continue;
                if (!wb.Worksheets.Contains(cfg.Sheet)) continue;
                var ws = wb.Worksheet(cfg.Sheet);
                // A6: tiêu đề danh sách
                var cellA6 = ws.Cell("A6");
                string a6 = cellA6.GetString();
                if (a6.Length > 0)
                {
                    string moi = a6;
                    foreach (string tk in cfg.KhoaA6)
                    {
                        if (string.IsNullOrEmpty(tk)) continue;     // từ khoá rỗng sẽ thay thế tràn lan => bỏ qua
                        if (moi.Contains(tk, StringComparison.OrdinalIgnoreCase))
                        {
                            moi = moi.Replace(tk, cfg.ThayA6, StringComparison.OrdinalIgnoreCase);
                            break;
                        }
                    }
                    if (!ReferenceEquals(moi, a6) && moi != a6) cellA6.SetValue(moi);
                }
                // Cột J (từ dòng 10): chỉ duyệt các ô có dữ liệu
                int lastRow = ws.LastRowUsed()?.RowNumber() ?? 0;
                if (lastRow < 10) continue;
                foreach (var cellJ in ws.Range(10, 10, lastRow, 10).CellsUsed().ToList())
                {
                    string v = cellJ.GetString().Trim();
                    if (v.Length == 0) continue;
                    foreach (string tk in cfg.KhoaJ)
                    {
                        if (string.IsNullOrEmpty(tk)) continue;
                        if (v.Contains(tk, StringComparison.OrdinalIgnoreCase))
                        {
                            cellJ.SetValue(cfg.ThayJ);
                            break;
                        }
                    }
                }
            }
            // Sheet tổng hợp (chỉ khi xuất tất cả)
            if (sheetDich == null && wb.Worksheets.Contains("BAOCAOTONGHOP_NAM"))
            {
                var wsTH = wb.Worksheet("BAOCAOTONGHOP_NAM");
                wsTH.Cell("E10").SetValue(Module_HeThong.PL_CSTD);
                wsTH.Cell("F10").SetValue(Module_HeThong.PL_CSTT);
                wsTH.Cell("G10").SetValue(Module_HeThong.PL_HTNV);
                wsTH.Cell("H10").SetValue(Module_HeThong.PL_KHTNV);
            }
        }
        #endregion
        #region 7. Tính phân bổ BCH
        private static void TinhVaGhiChiHuyCore(XLWorkbook wb, int tongBCH, ThamSoBCH ts, ThongTinXuat tt, bool cheDoNam)
        {
            var ct = ts.ChiHuy.TinhChiTieu(tongBCH, ts.LoaiDeNghi);
            soLuongBCHD = tongBCH;
            soLuongBCHDLoai1 = ct.Loai1;
            soLuongBCHDLoai2 = ct.Loai2;
            soLuongBCHDLoai3 = ct.Loai3;
            soLuongBCHDLoai4 = ct.Loai4;
            soLuongBCHDKhongPhanLoai = ct.KhongPL;
            var ws = wb.Worksheet("DE XUAT");
            GhiTieuDeA6(ws, tt);
            if (tongBCH == 0)
            {
                ws.Row(11).Delete();
                return;
            }
            var range = ws.Range("A11:G11");
            range.Clear(XLClearOptions.Contents);
            range.Merge();
            string deNghiRaw = ts.LoaiDeNghi;
            string tenLoaiHienThi = "...";
            if (!string.IsNullOrWhiteSpace(deNghiRaw))
            {
                if (cheDoNam)
                {
                    tenLoaiHienThi = deNghiRaw.Trim().ToUpperInvariant() switch
                    {
                        "LOẠI 1" or "LOAI 1" => Module_HeThong.Loai_1,
                        "LOẠI 2" or "LOAI 2" => Module_HeThong.Loai_2,
                        "LOẠI 3" or "LOAI 3" => Module_HeThong.Loai_3,
                        "LOẠI 4" or "LOAI 4" => Module_HeThong.Loai_4,
                        "KHÔNG PL" or "KHONG PL" or "KPL" or "KHÔNG PHÂN LOẠI" => Module_HeThong.PL_KHONG_PL,
                        _ => deNghiRaw
                    };
                }
                else tenLoaiHienThi = VietHoaChuDau(deNghiRaw.Trim(), "...");
            }
            // Chế độ Năm dùng tên CSTĐ/CSTT/HTNV thay cho Loại 1/2/3 (như các dòng khác của tờ trình)
            string NhanPL(string s) => cheDoNam
                ? s.Replace(Module_HeThong.Loai_1, Module_HeThong.PL_CSTD)
                   .Replace(Module_HeThong.Loai_2, Module_HeThong.PL_CSTT)
                   .Replace(Module_HeThong.Loai_3, Module_HeThong.PL_HTNV)
                   .Replace(Module_HeThong.Loai_4, Module_HeThong.PL_KHTNV)
                : s;
            tenLoaiHienThi = NhanPL(tenLoaiHienThi);
            string line1 = $"Tập thể {ts.KyHieuTieuDoan} đạt {tenLoaiHienThi} thì {ts.ChiHuy.TenDonVi} xét";
            if (ts.ChiHuy.Cach == Module_ChiHuy.CachTinh.TyLe)   // tùy chỉnh số lượng thì không ghi %
                line1 += $" {(int)Math.Round((double)soLuongBCHDLoai1 / tongBCH * 100, CheDoLamTron)}%";
            string line2 = $"({NhanPL(Module_HeThong.Loai_1)}: {soLuongBCHDLoai1} {Module_HeThong.Tu_dong_chi}; " +
                           $"{NhanPL(Module_HeThong.Loai_2)}: {soLuongBCHDLoai2} {Module_HeThong.Tu_dong_chi}; " +
                           $"{NhanPL(Module_HeThong.Loai_3)}: {soLuongBCHDLoai3} {Module_HeThong.Tu_dong_chi})";
            var cell = ws.Cell(11, 1);
            cell.Value = $"{line1}\n{line2}";
            var st = cell.Style;
            st.Font.Bold = true;
            st.Font.FontName = Module_HeThong.Font_Times_New_Roman;
            st.Font.FontSize = 13;
            st.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            st.Alignment.Vertical = XLAlignmentVerticalValues.Center;
            st.Fill.BackgroundColor = XLColor.LightGray;
            st.Alignment.WrapText = true;
            // Gộp ô làm mất viền trái/phải của A11:G11 => vẽ lại viền ngoài + viền trong cho cả vùng
            range.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            range.Style.Border.LeftBorder = XLBorderStyleValues.Thin;
            range.Style.Border.RightBorder = XLBorderStyleValues.Thin;
            range.Style.Border.TopBorder = XLBorderStyleValues.Thin;
            range.Style.Border.BottomBorder = XLBorderStyleValues.Thin;
            ws.Row(11).Height = 36;   // cố định cho 2 dòng chữ cỡ 13
        }
        #endregion
        #region 8. Ghi nhận tệp vừa xuất
        private static void GhiNhanTep(KetQuaXuat kq)
        {
            LastFilePath = kq.FilePath;
            LinkDanTep = kq.FilePath;
            if (string.IsNullOrEmpty(kq.ThuMuc)) return;
            try { Module_HeThong.GanIconThuMuc(kq.ThuMuc); }
            catch (Exception ex) { Debug.WriteLine("GanIconThuMuc: " + ex.Message); }
        }
        #endregion
        #region 9. XUẤT TẤT CẢ PHÂN LOẠI
        /// <summary>
        /// Nút "Xuất tất cả": danh sách tất cả phân loại + Báo cáo tổng hợp trong MỘT lần mở mẫu / MỘT lần lưu.
        /// Trước đây lưu tệp xong lại mở tệp đó ra ghi báo cáo tổng hợp rồi lưu lần 2 (10.000 người: thêm ~1 s, lần đầu ~2 s).
        /// Báo cáo tổng hợp lỗi thì vẫn lưu phần danh sách, chỉ báo lỗi (như trước). Trả về true khi đã tạo được tệp.
        /// </summary>
        public static bool XuatTatCaVaTongHop(string fileXuat)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(fileXuat)) throw new Exception("Đường dẫn file xuất không hợp lệ.");
                Module_XuatTongHop.LinkDanTep = null;
                HienKetQuaTatCa(TaoFileTatCaCore(ChupBoiCanh(), fileXuat, ghiTongHop: true));
                return true;
            }
            catch (Exception ex)
            {
                Module_ThongBao.Loi("Lỗi xuất tất cả phân loại:\n" + ex.Message);
                return false;
            }
        }
        private static void HienKetQuaTatCa(KetQuaXuat kq)
        {
            GhiNhanTep(kq);
            Module_ThongBao.ThanhCong("Xuất tất cả phân loại thành công!");
        }
        // xemTrongRam khác null: KHÔNG tạo thư mục/tệp nào, dựng xong thì trao workbook cho xemTrongRam (xem trước khi in) rồi giải phóng.
        // ghiTongHop: ghi luôn Báo cáo tổng hợp vào workbook trước khi lưu (nút Xuất tất cả).
        private static KetQuaXuat TaoFileTatCaCore(BoiCanh ctx, string fileXuat, Action<XLWorkbook>? xemTrongRam = null, bool ghiTongHop = false)
        {
            using var mau = new MauMoSong(ctx.FileMau);
            var gm = new GiaiMaCache();
            DataTable dt;
            ThongTinXuat tt;
            using (var conn = MoKetNoi(ctx.DuongDanDB))
            {
                dt = DocDanhSach(conn);
                tt = DocThongTinXuat(conn, gm, canNguoiKy: true, canDonViBanHanh: false);
            }
            string thuMucDich = "", fileDich = "";
            if (xemTrongRam != null) { }
            else if (string.IsNullOrWhiteSpace(fileXuat))
            {
                string thuMucGoc = GetLinkLuuDuongDanTepXuat(true);
                if (string.IsNullOrWhiteSpace(thuMucGoc)) throw new Exception("Bạn chưa chọn thư mục lưu!");
                thuMucDich = Path.Combine(thuMucGoc, LamSachTenTep($"DANH SÁCH PHÂN LOẠI THI ĐUA THÁNG {tt.ThangHT} NĂM {DateTime.Now.Year}"));
                Directory.CreateDirectory(thuMucDich);
                int sttFile = Directory.EnumerateFiles(thuMucDich, "*.xlsx").Count() + 1;
                fileDich = Path.Combine(thuMucDich, LamSachTenTep($"{sttFile}. DANH SÁCH TẤT CẢ PHÂN LOẠI - {DateTime.Now:yyyyMMdd-HHmmss}.xlsx"));
            }
            else
            {
                fileDich = Path.GetFullPath(fileXuat);
                Directory.CreateDirectory(Path.GetDirectoryName(fileDich)!);
                thuMucDich = "";
            }
            if (string.IsNullOrWhiteSpace(ctx.FileMau) || !File.Exists(ctx.FileMau)) throw new Exception("Không tìm thấy file mẫu Excel!");
            using var wb = mau.Lay(ctx.FileMau);
            string tenSheetTongHop = ctx.CheDoNam ? "BAOCAOTONGHOP_NAM" : "BAO CAO TONG HOP";
            if (wb.Worksheets.Contains(tenSheetTongHop))
            {
                var wsTH = wb.Worksheet(tenSheetTongHop);
                var range = wsTH.Range("L11:L12");
                if (!range.IsMerged()) range.Merge();
                var cell = wsTH.Cell("L11");
                cell.Value = tt.TomTatGhiChu;
                cell.Style.NumberFormat.Format = "@";
                cell.Style.Alignment.WrapText = true;
                cell.Style.Alignment.Vertical = XLAlignmentVerticalValues.Top;
            }
            // Gom nhóm theo phân loại MỘT lần (bản cũ lọc + giải mã lại toàn bộ bảng cho từng loại)
            var theoLoai = new Dictionary<string, List<DataRow>>(StringComparer.OrdinalIgnoreCase);
            foreach (DataRow r in dt.Rows)
            {
                string k = gm.Lay(LayChuoi(r, "PhanLoai"));
                if (!theoLoai.TryGetValue(k, out var ds)) theoLoai[k] = ds = new List<DataRow>();
                ds.Add(r);
            }
            string[] phanLoaiArr = { Module_HeThong.Loai_1, Module_HeThong.Loai_2, Module_HeThong.Loai_3, Module_HeThong.Loai_4, Module_HeThong.PL_KHONG_PL };
            var usedSheets = new HashSet<string>(StringComparer.Ordinal);
            var chanBang = new List<(IXLWorksheet Ws, int DongTong)>();
            foreach (string pl in phanLoaiArr)
            {
                if (!theoLoai.TryGetValue(pl.Trim(), out var data) || data.Count == 0) continue;
                string sheetName = GetTenSheet(pl);
                IXLWorksheet ws = wb.Worksheets.Contains(sheetName) ? wb.Worksheet(sheetName) : wb.AddWorksheet(sheetName);
                int dongTong;
                string phanLoaiHeader;
                if (ctx.LaTanBinh)
                {
                    if (!GhiSheetTanBinh(ws, data, gm, out dongTong, out phanLoaiHeader)) continue;
                }
                else
                {
                    GhiSheetCBCS(ws, dt, data, gm, false, 14, null, out dongTong);
                    phanLoaiHeader = gm.Lay(LayChuoi(data[0], "PhanLoai"));
                }
                GhiTieuDeVaKyTen(ws, tt, phanLoaiHeader, dongTong, inHoaChucVu: false, gachMotPhanHai: false, gm);
                usedSheets.Add(ws.Name);
                chanBang.Add((ws, dongTong));
            }
            AnhXaCheDoNamCore(wb, null, ctx.CheDoNam, "Không xét");
            foreach (var s in wb.Worksheets.Where(s => !usedSheets.Contains(s.Name) && s.Name != tenSheetTongHop && s.Name != "GIOI_THIEU").ToList())
                wb.Worksheets.Delete(s.Name);
            // Quy định trình bày: "Tổng cộng" + chữ ký không đứng một mình ở trang cuối, chữ ký không bị tách đôi
            // => trang cuối luôn có ít nhất 1 dòng danh sách (chèn ngắt trang tay khi cần). Dùng chung cho xem trước và xuất tệp.
            foreach (var (wsDs, dongTongDs) in chanBang)
                MoHinhTrangIn.GiuChanBangCungTrang(wsDs, 10, dongTongDs - 1, giuMoHinh: xemTrongRam != null);
            Module_BanQuyen.DongDauExcel(wb);
            if (xemTrongRam != null) { xemTrongRam(wb); return new KetQuaXuat(); }
            // Cùng thứ tự với bản cũ (báo cáo tổng hợp ghi SAU đóng dấu), chỉ khác là ghi trong RAM thay vì mở lại tệp đã lưu
            bool coTongHop = ghiTongHop && Module_XuatTongHop.GhiBaoCaoTongHop(wb, "Lỗi xuất báo cáo tổng hợp: ");
            LuuAnToan(wb, fileDich);
            if (coTongHop) Module_XuatTongHop.LinkDanTep = fileDich;
            return new KetQuaXuat { FilePath = fileDich, ThuMuc = thuMucDich };
        }
        #endregion
        #region 10. TRÌNH KÝ TÂN BINH
        public static void XuatTrinhKyTanBinh(string duongDanLuu, bool xoaXinYKien = false)
        {
            try { HienKetQuaTrinhKyTanBinh(TaoTrinhKyTanBinhCore(ChupBoiCanh(), duongDanLuu, xoaXinYKien)); }
            catch (Exception ex) { BaoLoiTrinhKyTanBinh(ex); }
        }
        private static void HienKetQuaTrinhKyTanBinh(KetQuaXuat kq)
        {
            if (kq.ThongBaoKhongDuLieu != null) { Module_ThongBao.DangXuLy(kq.ThongBaoKhongDuLieu); return; }
            GhiNhanTep(kq);
            MoThuMucVaChonTep(kq.FilePath);
            Module_ThongBao.ThanhCong($"Xuất Trình Ký {Module_TaiKhoan.TenTB_Hoa} thành công!");
        }
        private static void BaoLoiTrinhKyTanBinh(Exception ex)
        {
            Module_ThongBao.DangXuLy("Lỗi xuất Trình Ký:\n" + ex.Message);
            MessageBox.Show(ex.Message, Module_HeThong.TieuDe_Loi, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        private static KetQuaXuat TaoTrinhKyTanBinhCore(BoiCanh ctx, string duongDanLuu, bool xoaXinYKien, Action<XLWorkbook>? xemTrongRam = null)
        {
            using var mau = new MauMoSong(ctx.FileMau);
            var gm = new GiaiMaCache();
            DataTable dt, dtTyLe;
            ThongTinXuat tt;
            using (var conn = MoKetNoi(ctx.DuongDanDB))
            {
                dt = DocDanhSach(conn);
                if (dt.Rows.Count == 0) return TaoKetQuaKhongDuLieu("SDL không có dữ liệu để xuất!");
                tt = DocThongTinXuat(conn, gm, canNguoiKy: false, canDonViBanHanh: true);
                dtTyLe = DocBangTyLe();
            }
            if (xemTrongRam == null && string.IsNullOrWhiteSpace(duongDanLuu)) throw new Exception("Bạn chưa chọn thư mục lưu!");
            if (string.IsNullOrWhiteSpace(ctx.FileMau) || !File.Exists(ctx.FileMau)) throw new Exception("Không tìm thấy file mẫu Excel!");
            string thuMucDich = "", fileDich = "";
            if (xemTrongRam == null)
            {
                thuMucDich = Path.Combine(duongDanLuu, LamSachTenTep($"DANH SÁCH PHÂN LOẠI THI ĐUA THÁNG {tt.ThangHT} NĂM {DateTime.Now.Year}"));
                Directory.CreateDirectory(thuMucDich);
                int soThuTu = Directory.EnumerateFiles(thuMucDich, "*.xlsx").Count() + 1;
                fileDich = Path.Combine(thuMucDich, $"{soThuTu}. DANH SÁCH TỜ TRÌNH - {DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
            }
            using var wb = mau.Lay(ctx.FileMau);
            // Giữ sheet DE XUAT + GIOI_THIEU (ẩn)
            foreach (var s in wb.Worksheets.Where(s =>
                         !s.Name.Equals("DE XUAT", StringComparison.OrdinalIgnoreCase) &&
                         !s.Name.Equals("GIOI_THIEU", StringComparison.OrdinalIgnoreCase) &&
                         s.Visibility == XLWorksheetVisibility.Visible).ToList())
                wb.Worksheets.Delete(s.Name);
            var ws = wb.Worksheet("DE XUAT");
            GhiTieuDeA6(ws, tt);
            // Xoá dữ liệu cũ + header
            int lastRow = ws.LastRowUsed()?.RowNumber() ?? 11;
            if (lastRow >= 12) ws.Rows(12, lastRow).Clear(XLClearOptions.Contents);
            var a1 = ws.Cell("A1");
            a1.Value = string.IsNullOrWhiteSpace(tt.TenTieuDoan) ? "" : tt.TenTieuDoan;
            a1.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            GachChanTenDonViBanHanh(ws.Range("A2:B2"), tt.TenDonViBanHanh);
            GhiNgayDiaDiemC4(ws, tt);
            int row = 11;
            GhiDongNhom(ws, row, 7, $"DANH SÁCH PHÂN LOẠI {Module_TaiKhoan.TenTB_InHoa}", false);
            row++;
            // Giải mã PhanLoai đúng 1 lần/dòng rồi gom nhóm
            var theoLoai = new Dictionary<string, List<int>>(StringComparer.Ordinal);
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                string k = gm.Lay(LayChuoi(dt.Rows[i], "PhanLoai")).ToUpperInvariant();
                if (!theoLoai.TryGetValue(k, out var ds)) theoLoai[k] = ds = new List<int>();
                ds.Add(i);
            }
            string[] cacLoai = { "LOẠI 1", "LOẠI 2", "LOẠI 3", "LOẠI 4", "KHÔNG PL" };
            var tatCaDongDai = new List<int>();
            foreach (string loai in cacLoai)
            {
                if (!theoLoai.TryGetValue(loai, out var chiMuc) || chiMuc.Count == 0) continue;
                GhiDongNhom(ws, row, 7, $"{Loai(loai)}: {chiMuc.Count} {Module_HeThong.Tu_dong_chi}", false);
                row++;
                int dauKhoi = row, stt = 1;
                var dongGhiChuDai = new List<int>();
                var khoi = new List<object?[]>(chiMuc.Count);
                foreach (int i in chiMuc)
                {
                    DataRow r = dt.Rows[i];
                    string ghiChu = gm.Lay(LayChuoi(r, "GhiChu"));
                    khoi.Add(new object?[] { stt++, gm.Lay(LayChuoi(r, "HoVaTen")), gm.Lay(LayChuoi(r, "NamSinh")),
                        gm.Lay(LayChuoi(r, "ChucVu")), gm.Lay(LayChuoi(r, "DonVi")), gm.Lay(LayChuoi(r, "PhanLoai")), ghiChu });
                    if (ghiChu.Length > 15) dongGhiChuDai.Add(row);
                    row++;
                }
                Module_ExcelAnToan.NapDong(ws, dauKhoi, 1, khoi);   // nạp cả khối 1 lần
                int cuoiKhoi = row - 1;
                DinhDangKhoiDuLieu(ws, dauKhoi, cuoiKhoi, 7);
                if (cuoiKhoi >= 13)   // căn trái cột Họ và tên từ B13 trở xuống
                    ws.Range(Math.Max(dauKhoi, 13), 2, cuoiKhoi, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                ThuNhoGhiChuDai(ws, dongGhiChuDai, 7);
                tatCaDongDai.AddRange(dongGhiChuDai);
            }
            // Tổng QS (A7) + Ghi chú tỷ lệ
            int startRow = GhiTongQSVaGhiChu(ws, dtTyLe, tt, "đồng chí",
                Module_HeThong.Loai_1, Module_HeThong.Loai_2, Module_HeThong.Loai_3, thayLoaiTrongMoTa: false);
            Module_ExcelAnToan.TuCoDongNhanh(ws, 12, startRow);   // = Rows(12, startRow).AdjustToContents() 1 lần, mỗi kiểu dòng chỉ đo 1 dòng
            NangChieuCaoDongGhiChu(ws, tatCaDongDai);
            if (xoaXinYKien)
            {
                int lastRowUsed = ws.LastRowUsed()?.RowNumber() ?? 12;
                for (int r = 12; r <= lastRowUsed; r++)
                    if (!ws.Cell(r, 7).IsMerged() && !ws.Cell(r, 2).IsEmpty())
                        ws.Cell(r, 7).Clear(XLClearOptions.Contents);
            }
            Module_BanQuyen.DongDauExcel(wb);
            GiuChanBangTrinhKy(ws, xemTrongRam != null);
            if (xemTrongRam != null) { xemTrongRam(wb); return new KetQuaXuat { SoLuong = dt.Rows.Count }; }
            LuuAnToan(wb, fileDich);
            return new KetQuaXuat { FilePath = fileDich, ThuMuc = thuMucDich, SoLuong = dt.Rows.Count };
        }
        #endregion
        #region 11. TRÌNH KÝ CBCS
        /// <summary>Trả về true khi đã tạo được tệp tờ trình.</summary>
        public static bool XuatTrinhKyCBCS(string duongDanLuu)
        {
            try
            {
                NapThongTinDonVi();
                var kq = TaoTrinhKyCBCSCore(ChupBoiCanh(canDonViHopLe: true), duongDanLuu);
                HienKetQuaTrinhKyCBCS(kq);
                return kq.ThongBaoKhongDuLieu == null;
            }
            catch (Exception ex) { BaoLoiTrinhKyCBCS(ex); return false; }
        }
        private static void HienKetQuaTrinhKyCBCS(KetQuaXuat kq)
        {
            if (kq.ThongBaoKhongDuLieu != null) { Module_ThongBao.DangXuLy(kq.ThongBaoKhongDuLieu); return; }
            GhiNhanTep(kq);
            MoThuMucVaChonTep(kq.FilePath);
            Module_ThongBao.ThanhCong("Xuất Trình Ký thành công!");
        }
        private static void BaoLoiTrinhKyCBCS(Exception ex)
        {
            Module_ThongBao.Loi("Lỗi xuất Trình Ký:\n" + ex.Message);
            MessageBox.Show("Lỗi xuất Trình Ký: \n" + ex.Message, Module_HeThong.TieuDe_Loi, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        private static KetQuaXuat TaoTrinhKyCBCSCore(BoiCanh ctx, string duongDanLuu, Action<XLWorkbook>? xemTrongRam = null)
        {
            bool isCheDoNam = ctx.CheDoNam;
            string GetTenDanhHieu(string loaiGoc)
            {
                if (!isCheDoNam) return Loai(loaiGoc);
                return loaiGoc.ToUpperInvariant() switch
                {
                    "LOẠI 1" => Module_HeThong.PL_CSTD,
                    "LOẠI 2" => Module_HeThong.PL_CSTT,
                    "LOẠI 3" => Module_HeThong.PL_HTNV,
                    "LOẠI 4" => Module_HeThong.PL_KHTNV,
                    "KHÔNG PL" => "Không xét",
                    _ => loaiGoc
                };
            }
            using var mau = new MauMoSong(ctx.FileMau);
            var gm = new GiaiMaCache();
            DataTable dt, dtTyLe;
            ThongTinXuat tt;
            ThamSoBCH ts;
            using (var conn = MoKetNoi(ctx.DuongDanDB))
            {
                dt = DocDanhSach(conn);
                if (dt.Rows.Count == 0) return TaoKetQuaKhongDuLieu("SDL không có dữ liệu để xuất!");
                tt = DocThongTinXuat(conn, gm, canNguoiKy: false, canDonViBanHanh: true);
                ts = DocThamSoBCH(conn, gm, tt);
                dtTyLe = DocBangTyLe();
            }
            if (xemTrongRam == null && string.IsNullOrWhiteSpace(duongDanLuu)) throw new Exception("Bạn chưa chọn thư mục lưu!");
            if (string.IsNullOrWhiteSpace(ctx.FileMau) || !File.Exists(ctx.FileMau)) throw new Exception("Không tìm thấy file mẫu Excel!");
            // ===== Giải mã PhanLoai/DonVi + khoá STT đúng 1 lần/dòng, rồi gom nhóm (bản cũ giải mã lại ~5 lần/dòng/cột) =====
            int n = dt.Rows.Count;
            bool coSTT = dt.Columns.Contains("STT");
            var chiMucBCH = new List<int>();
            var theoLoai = new Dictionary<string, List<int>>(StringComparer.Ordinal);   // chỉ nhóm KHÔNG BCH
            var plUp = new string[n];
            var dvGoc = new string[n];   // tên đơn vị nguyên văn: so với danh sách khai báo
            var khoaSTT = new int[n];
            for (int i = 0; i < n; i++)
            {
                DataRow r = dt.Rows[i];
                plUp[i] = gm.Lay(LayChuoi(r, "PhanLoai")).ToUpperInvariant();
                dvGoc[i] = gm.Lay(LayChuoi(r, "DonVi")).Trim();
                khoaSTT[i] = KhoaSTT(r, coSTT);
                if (ts.ChiHuy.LaDonViChiHuy(dvGoc[i])) chiMucBCH.Add(i);
                else
                {
                    if (!theoLoai.TryGetValue(plUp[i], out var ds)) theoLoai[plUp[i]] = ds = new List<int>();
                    ds.Add(i);
                }
            }
            // Tùy chỉnh số lượng: số đã nhập không được vượt quân số chỉ huy đang có
            if (ts.ChiHuy.Cach == Module_ChiHuy.CachTinh.SoLuong)
            {
                int tongNhap = ts.ChiHuy.SoLoai1 + ts.ChiHuy.SoLoai2 + ts.ChiHuy.SoLoai3;
                if (tongNhap > chiMucBCH.Count)
                    throw new InvalidOperationException(
                        $"Ban chỉ huy đang cài đặt {tongNhap} {Module_HeThong.Tu_dong_chi}, nhưng đơn vị \"{ts.ChiHuy.TenDonVi}\" " +
                        $"chỉ có {chiMucBCH.Count} {Module_HeThong.Tu_dong_chi} trong danh sách.\n" +
                        "Vào Cài đặt > Danh sách đơn vị để chọn lại đơn vị, hoặc Cài đặt > Tỷ lệ % BCH để sửa số lượng.");
            }
            string tenThuMuc = isCheDoNam
                ? $"DANH SÁCH PHÂN LOẠI THI ĐUA NĂM {DateTime.Now.Year}"
                : $"DANH SÁCH PHÂN LOẠI THI ĐUA THÁNG {tt.ThangHT} NĂM {DateTime.Now.Year}";
            string thuMucDich = "", fileDich = "";
            if (xemTrongRam == null)
            {
                thuMucDich = Path.Combine(duongDanLuu, LamSachTenTep(tenThuMuc));
                Directory.CreateDirectory(thuMucDich);
                int soThuTu = Directory.EnumerateFiles(thuMucDich, "*.xlsx").Count() + 1;
                fileDich = Path.Combine(thuMucDich, $"{soThuTu}. DANH SÁCH TỜ TRÌNH - {DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
            }
            // So tên đơn vị NGUYÊN VĂN (dvGoc) với danh sách khai báo — bản cũ so bản đã viết HOA nên "Trung đội 1" bị loại khỏi tờ trình
            var donViHopLe = new HashSet<string>(ctx.DonViHopLe, Module_DonVi.SoSanhBang);
            using var wb = mau.Lay(ctx.FileMau);
            foreach (var s in wb.Worksheets.Where(s => !s.Name.Equals("DE XUAT", StringComparison.OrdinalIgnoreCase)).ToList())
                wb.Worksheets.Delete(s.Name);
            var ws = wb.Worksheet("DE XUAT");
            // ===== Đầu trang =====
            GhiO(ws.Cell("A1"), string.IsNullOrWhiteSpace(tt.TenTieuDoan) ? KhoangTrang : tt.TenTieuDoan, 13);
            GachChanTenDonViBanHanh(ws.Range("A2:B2"), tt.TenDonViBanHanh);
            GhiNgayDiaDiemC4(ws, tt);
            ws.Cell("A6").Value = isCheDoNam
                ? $"DANH SÁCH ĐỀ NGHỊ XÉT PHÂN LOẠI THI ĐUA NĂM {tt.Nam}"
                : $"DANH SÁCH ĐỀ NGHỊ XÉT PHÂN LOẠI THI ĐUA THÁNG {tt.Thang}/{tt.Nam}";
            int lastRow = ws.LastRowUsed()?.RowNumber() ?? 11;
            if (lastRow >= 12) ws.Rows(12, lastRow).Clear(XLClearOptions.Contents);
            // ===== Phân bổ BCH (dùng luôn số BCH đã đếm, không đọc lại CSDL) =====
            TinhVaGhiChiHuyCore(wb, chiMucBCH.Count, ts, tt, isCheDoNam);
            if (isCheDoNam)
            {
                var cellA10 = ws.Cell("A10");
                string textA10 = cellA10.GetString();
                if (textA10.Length > 0)
                {
                    cellA10.Value = textA10.Replace(Module_HeThong.Loai_1, Module_HeThong.PL_CSTD)
                                           .Replace(Module_HeThong.Loai_2, Module_HeThong.PL_CSTT)
                                           .Replace(Module_HeThong.Loai_3, Module_HeThong.PL_HTNV)
                                           .Replace(Module_HeThong.Loai_4, Module_HeThong.PL_KHTNV);
                }
            }
            // Chế độ Năm: tóm tắt kết quả các tháng của từng người cho cột "Xin ý kiến"
            string[] tomTatThang = isCheDoNam ? TomTatSoThangTheoLoai(gm, dt) : Array.Empty<string>();
            string TomTat(int i) => isCheDoNam ? tomTatThang[i] : "";
            // ===== Danh sách BCH =====
            int row = 12, stt = 1;
            int dauBCH = row;
            var khoiBCH = new List<object?[]>(chiMucBCH.Count);
            var dongYKienDaiBCH = new List<int>();
            foreach (int i in chiMucBCH)
            {
                DataRow r = dt.Rows[i];
                khoiBCH.Add(new object?[] { stt++, gm.Lay(LayChuoi(r, "HoVaTen")), gm.Lay(LayChuoi(r, "NamSinh")),
                    gm.Lay(LayChuoi(r, "ChucVu")), gm.Lay(LayChuoi(r, "DonVi")),
                    "",          // Đề xuất
                    GopYKien("Họp xét", TomTat(i)) }); // Xin ý kiến
                if (TomTat(i).Length > 0) dongYKienDaiBCH.Add(row);
                row++;
            }
            Module_ExcelAnToan.NapDong(ws, dauBCH, 1, khoiBCH);
            DinhDangKhoiDuLieu(ws, dauBCH, row - 1, 7);
            ThuNhoGhiChuDai(ws, dongYKienDaiBCH, 7);
            var tatCaDongDaiCBCS = new List<int>(dongYKienDaiBCH);
            GhiDongNhom(ws, row, 7, "DANH SÁCH PHÂN LOẠI CBCS", true);
            row++;
            // ===== Từng loại =====
            string[] cacLoai = { "LOẠI 1", "LOẠI 2", "LOẠI 3", "LOẠI 4", "KHÔNG PL" };
            foreach (string loai in cacLoai)
            {
                theoLoai.TryGetValue(loai, out var chiMucLoai);
                int soLuongKhongBCH = chiMucLoai?.Count ?? 0;
                int soLuongBCHTheoLoai = chiMucBCH.Count == 0 ? 0 : loai switch
                {
                    "LOẠI 1" => soLuongBCHDLoai1,
                    "LOẠI 2" => soLuongBCHDLoai2,
                    "LOẠI 3" => soLuongBCHDLoai3,
                    "LOẠI 4" => soLuongBCHDLoai4,
                    "KHÔNG PL" => soLuongBCHDKhongPhanLoai,
                    _ => 0
                };
                if (soLuongKhongBCH == 0 && soLuongBCHTheoLoai == 0) continue;
                string tenDanhHieu = GetTenDanhHieu(loai);
                GhiDongNhom(ws, row, 7, $"{tenDanhHieu}: {soLuongKhongBCH} {Module_HeThong.Tu_dong_chi}", true);
                row++;
                int dauKhoi = row, sttChung = 1;
                var khoi = new List<object?[]>();
                // BCH đề nghị (dòng trống điền sau)
                for (int i = 0; i < soLuongBCHTheoLoai; i++)
                {
                    khoi.Add(new object?[] { sttChung++, "", "", "", ts.ChiHuy.TenDonVi, tenDanhHieu, "Họp xét" });
                    row++;
                }
                // CBCS (không BCH), thuộc đơn vị hợp lệ, theo STT tăng dần
                var dsCBCS = (chiMucLoai ?? new List<int>())
                    .Where(i => donViHopLe.Contains(dvGoc[i]))
                    .OrderBy(i => khoaSTT[i])
                    .ToList();
                var dongGhiChuDai = new List<int>();
                foreach (int i in dsCBCS)
                {
                    DataRow r = dt.Rows[i];
                    string ghiChu = GopYKien(gm.Lay(LayChuoi(r, "GhiChu")), TomTat(i));
                    khoi.Add(new object?[] { sttChung++, gm.Lay(LayChuoi(r, "HoVaTen")), gm.Lay(LayChuoi(r, "NamSinh")),
                        gm.Lay(LayChuoi(r, "ChucVu")), gm.Lay(LayChuoi(r, "DonVi")), tenDanhHieu, ghiChu });
                    if (ghiChu.Length > 15 || ghiChu.Contains('\n')) dongGhiChuDai.Add(row);
                    row++;
                }
                Module_ExcelAnToan.NapDong(ws, dauKhoi, 1, khoi);   // BCH đề nghị + CBCS: nạp cả khối 1 lần
                DinhDangKhoiDuLieu(ws, dauKhoi, row - 1, 7);
                ThuNhoGhiChuDai(ws, dongGhiChuDai, 7);
                tatCaDongDaiCBCS.AddRange(dongGhiChuDai);
            }
            // Căn lề cột B
            int lastRowCotB = ws.Column(2).LastCellUsed()?.Address.RowNumber ?? 1;
            if (lastRowCotB >= 1)
                ws.Range(1, 2, Math.Min(9, lastRowCotB), 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            if (lastRowCotB >= 11)
                ws.Range(11, 2, lastRowCotB, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
            // Tổng QS + ghi chú tỷ lệ
            string lblL1 = isCheDoNam ? Module_HeThong.PL_CSTD : Module_HeThong.Loai_1;
            string lblL2 = isCheDoNam ? Module_HeThong.PL_CSTT : Module_HeThong.Loai_2;
            string lblL3 = isCheDoNam ? Module_HeThong.PL_HTNV : Module_HeThong.Loai_3;
            int startRow = GhiTongQSVaGhiChu(ws, dtTyLe, tt, Module_HeThong.Tu_dong_chi, lblL1, lblL2, lblL3, thayLoaiTrongMoTa: isCheDoNam);
            // GIỮ NGUYÊN: TinhVaGhiChiHuyCore đã xoá dòng 11 khi không có BCH; lệnh xoá thứ hai dưới đây khép kín khoảng trống do dữ liệu bắt đầu từ dòng 12.
            if (chiMucBCH.Count == 0) ws.Row(11).Delete();
            Module_ExcelAnToan.TuCoDongNhanh(ws, 12, startRow);   // = Rows(12, startRow).AdjustToContents(), mỗi kiểu dòng chỉ đo 1 dòng
            if (chiMucBCH.Count == 0) tatCaDongDaiCBCS = tatCaDongDaiCBCS.ConvertAll(d => d - 1);   // dòng 11 đã bị xoá phía trên
            NangChieuCaoDongGhiChu(ws, tatCaDongDaiCBCS);
            Module_BanQuyen.DongDauExcel(wb);
            AnhXaCheDoNamCore(wb, null, isCheDoNam, "Không xét");
            GiuChanBangTrinhKy(ws, xemTrongRam != null);
            if (xemTrongRam != null) { xemTrongRam(wb); return new KetQuaXuat { SoLuong = n }; }
            LuuAnToan(wb, fileDich);
            return new KetQuaXuat { FilePath = fileDich, ThuMuc = thuMucDich, SoLuong = n };
        }
        #endregion
        /// <summary>
        /// Tờ trình (sheet DE XUAT): quy định trình bày - trang cuối phải có ít nhất 1 dòng danh sách đi cùng phần "Ghi chú",
        /// không để "Ghi chú" đứng một mình. Chia trang dè dặt + ghi ngắt trang ở mọi trang (Excel tự chia lệch mô hình với dòng
        /// 2 hàng chữ, đo 10/12/2026) => Excel in và bản xem trước giống hệt nhau. Bảng: dòng 11 (sau tiêu đề cột) tới dòng trên
        /// dòng trống ngay trước "Ghi chú:". Dùng chung xuất tệp và xem trước.
        /// </summary>
        private static void GiuChanBangTrinhKy(IXLWorksheet ws, bool giuMoHinh)
        {
            int cuoi = ws.LastRowUsed()?.RowNumber() ?? 0;
            int dongGhiChu = 0;
            for (int r = cuoi; r > 11; r--)
                if (ws.Cell(r, 1).GetString().StartsWith("Ghi chú", StringComparison.Ordinal)) { dongGhiChu = r; break; }
            if (dongGhiChu == 0) return;
            int dongCuoiBang = dongGhiChu - 1;
            while (dongCuoiBang > 11 && ws.Cell(dongCuoiBang, 1).GetString().Length == 0 && ws.Cell(dongCuoiBang, 2).GetString().Length == 0) dongCuoiBang--;   // bỏ dòng trống ngăn cách
            if (dongCuoiBang <= 11) return;
            MoHinhTrangIn.GiuChanBangCungTrang(ws, 11, dongCuoiBang, giuMoHinh, coDinhMoiTrang: true);
        }
        #region 11b. XEM TRƯỚC KHI IN (dựng trong RAM, không tạo tệp)
        /// <summary>
        /// Dựng tờ trình ký trong RAM (không tạo thư mục/tệp) rồi trao workbook cho xuLy trước khi giải phóng.
        /// Trả về thông báo khi không có dữ liệu (null = đã gọi xuLy). Lỗi dựng tệp ném ra cho nơi gọi. Chạy ở luồng nền.
        /// </summary>
        public static string? XemTrinhKyTrongRam(Action<XLWorkbook> xuLy)
        {
            bool laTanBinh = Module_TaiKhoan.LayPhienBanPhanMem()?.LaCheDoTanBinh() == true;
            KetQuaXuat kq;
            if (laTanBinh) kq = TaoTrinhKyTanBinhCore(ChupBoiCanh(), "", xoaXinYKien: false, xemTrongRam: xuLy);
            else
            {
                NapThongTinDonVi();
                kq = TaoTrinhKyCBCSCore(ChupBoiCanh(canDonViHopLe: true), "", xuLy);
            }
            return kq.ThongBaoKhongDuLieu;
        }
        /// <summary>Dựng "Tất cả phân loại" + Báo cáo tổng hợp trong RAM (như nút Xuất tất cả nhưng không tạo tệp) rồi trao cho xuLy.</summary>
        public static void XemTatCaTrongRam(Action<XLWorkbook> xuLy)
        {
            TaoFileTatCaCore(ChupBoiCanh(), "", wb =>
            {
                Module_XuatTongHop.GhiBaoCaoTongHop(wb);
                xuLy(wb);
            });
        }
        /// <summary>Tên trang tính chứa báo cáo tổng hợp theo chế độ xét Tháng / Năm.</summary>
        public static string TenSheetBaoCaoTongHop() => Module_HeThong.IsCheDoXetThiDuaNam() ? "BAOCAOTONGHOP_NAM" : "BAO CAO TONG HOP";
        #endregion
        #region 12. Đường dẫn lưu tệp, tiêu đề, tháng/năm hệ thống
        public static string GetLinkLuuDuongDanTepXuat(bool forceReload = false)
        {
            if (forceReload || string.IsNullOrWhiteSpace(LinkLuuDuongDanTepXuat) || _canReloadLink)
                NapLinkLuuDuongDanTepXuat();   // cờ _canReloadLink do chính hàm này đặt (bản cũ bị ghi đè ngay sau khi lỗi)
            return LinkLuuDuongDanTepXuat ?? string.Empty;
        }
        public static void NapLinkLuuDuongDanTepXuat()
        {
            string csdl2Path = Module_DanduongGPS.DuongDanCSDL2;
            if (string.IsNullOrWhiteSpace(csdl2Path))
            {
                LinkLuuDuongDanTepXuat = string.Empty;
                return;
            }
            try
            {
                using var conn = MoKetNoi(csdl2Path);
                using var cmd = conn.CreateCommand();
                cmd.CommandText = "SELECT ChonDuongDanXuatTep FROM ThongTin WHERE ID=1";
                object? result = cmd.ExecuteScalar();
                string giaiMa = result == null || result == DBNull.Value ? "" : new GiaiMaCache().Lay(result.ToString());
                LinkLuuDuongDanTepXuat = !string.IsNullOrWhiteSpace(giaiMa) && Directory.Exists(giaiMa) ? giaiMa : string.Empty;
                _canReloadLink = false;
            }
            catch (Exception ex)
            {
                // ghi log nội bộ, KHÔNG làm rối UX
                GhiNhatKyLoi("Lỗi đọc đường dẫn xuất", ex);
                LinkLuuDuongDanTepXuat = string.Empty;
                _canReloadLink = true; // cho phép lần sau đọc lại
            }
        }
        private static string Loai(string loai)
        {
            if (string.IsNullOrWhiteSpace(loai)) return "";
            loai = loai.Trim().ToLowerInvariant();            // "loại 1"
            return char.ToUpperInvariant(loai[0]) + loai.Substring(1);   // "Loại 1"
        }
        // Chỉ giữ số 0 cho tháng 1 và 2. Từ tháng 3-12 trả về số tự nhiên.
        public static string LayThangHeThong()
        {
            string db = Module_DanduongGPS.DuongDanCSDL2;
            DamBaoBangThangHeThong(db);
            try
            {
                using var conn = MoKetNoi(db);
                return DocThangHeThong(conn);
            }
            catch
            {
                return DinhDangThangHeThong(DateTime.Now.Month.ToString(CultureInfo.InvariantCulture));
            }
        }
        public static string LayNamHeThong()
        {
            try
            {
                using var conn = MoKetNoi(Module_DanduongGPS.DuongDanCSDL2);
                using var cmd = conn.CreateCommand();
                cmd.CommandText = "SELECT Nam FROM ThongTin WHERE ID = 1";
                object? res = cmd.ExecuteScalar();
                if (res != null && res != DBNull.Value)
                {
                    string nam = new GiaiMaCache().Lay(res.ToString());
                    if (nam.Length > 0) return nam;
                }
            }
            catch { }
            // Chỉ lấy năm của máy tính làm phương án dự phòng cuối cùng nếu CSDL hỏng
            return DateTime.Now.Year.ToString(CultureInfo.InvariantCulture);
        }
        #endregion
        #region 13. Chạy nền an toàn (cho các hàm ...Async)
        #endregion
    }
    //Data Transfer Object (DTO) dùng cho InsertData
    public class CbcDTO
    {
        public int STT { get; set; }
        public string HoVaTen { get; set; } = null!;
        public string SoHieuCAND { get; set; } = null!;
        public string NamSinh { get; set; } = null!;
        public string QueQuan { get; set; } = null!;
        public string NgayVaoCAND { get; set; } = null!;
        public string CapBac { get; set; } = null!;
        public string ChucVu { get; set; } = null!;
        public string DonVi { get; set; } = null!;
        public string PhanLoai { get; set; } = null!;
        public string GhiChu { get; set; } = null!;
    }
}