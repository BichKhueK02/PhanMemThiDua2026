// TÓM TẮT MODULE Module_TepKhoa (tự sinh bằng công cụ quét Roslyn E:\25. TomTatModule, không sửa tay, chạy lại công cụ để cập nhật)
// Khai báo: Module_TepKhoa (static class)
// Được dùng ở 5 tệp: 1 form, 3 module, 1 tệp khác.
//    Các form gọi: Form_CapKhoa
//    Các module gọi: Module_DanduongGPS, Module_HeThong, Module_KhoiTaoCSDL
//    Tệp khác gọi: Program
//
// 1. Hàm CaiKey được gọi ở 1 tệp:
//    - Form_CapKhoa, trong hàm: CaiTepKhoa
//
// 2. Thuộc tính DuongDanChinh được dùng ở 1 tệp:
//    - Form_CapKhoa, trong hàm: TaoYeuCauVaCapTuDong
//
// 3. Thuộc tính LoiGanNhat được dùng ở 3 tệp:
//    - Form_CapKhoa, trong hàm: khởi tạo
//    - Program, trong hàm: DamBaoCoKhoaBaoMat, InitializeCore
//    - Module_DanduongGPS, trong hàm: XinTraLaiThoiGianNapKeyBase64
//
// 4. Hàm Nap được gọi ở 3 tệp:
//    - Form_CapKhoa, trong hàm: TaoYeuCauVaCapTuDong
//    - Program, trong hàm: DamBaoCoKhoaBaoMat
//    - Module_DanduongGPS, trong hàm: XinTraLaiThoiGianNapKeyBase64
//
// 5. Hằng TEN_THU_MUC được dùng ở 2 tệp:
//    - Module_HeThong, trong hàm: ThuMucConDatabase, ThuMucConDatabaseBackup
//    - Module_KhoiTaoCSDL, trong hàm: AllowDirsBackup, AllowDirsDatabase, ThuMucGocHopLe
//
// 6. Hàm ThongBaoThieuKhoa được gọi ở 1 tệp:
//    - Program, trong hàm: ShowKeyFileFailure
// HẾT TÓM TẮT MODULE Module_TepKhoa
#nullable enable
using System.Diagnostics;
namespace PhanMemThiDua2026
{
    /// <summary>
    /// TỆP KHÓA HỆ THỐNG — khóa dữ liệu KHÔNG nằm trong tệp .exe và chỉ dùng được trên ĐÚNG MÁY đã được cấp key.
    ///
    /// NGUYÊN TẮC
    ///  1) Phần mềm chỉ chạy khi có key cấp cho máy này (công cụ ServiceKey, định dạng ở Module_DinhDangKhoa).
    ///     Chép cả thư mục phần mềm sang máy khác => máy đó bị đòi key.
    ///  2) Khóa gốc bên trong key GIỮ NGUYÊN mọi lần cấp => máy nào được cấp cũng đọc được toàn bộ CSDL cũ.
    ///     Mỗi lần nạp đều đối chiếu khóa gốc với dấu kiểm tra nhúng trong exe; key chứa khóa khác bị từ chối.
    ///  3) Cài key = chép tệp được cấp vào Database và Database Backup. Chỉ đọc/ghi tệp trong thư mục phần mềm.
    ///  4) Có bản dự phòng; mất/hỏng 1 bản thì tự phục hồi từ bản còn lại.
    ///  5) Không có key hợp lệ => KHÔNG sinh khóa mới, KHÔNG dùng khóa cứng (tránh ghi dữ liệu không giải mã được).
    ///  6) Tệp khóa kiểu cũ (không gắn máy) không còn được chấp nhận; chỉ bị xóa sau khi máy đã cài được key
    ///     chứa ĐÚNG khóa gốc đó.
    /// </summary>
    internal static class Module_TepKhoa
    {
        public const string TEN_THU_MUC = "KhoaBaoMat";
        public const string TEN_TEP = Module_DinhDangKhoa.TEN_TEP_KHOA;
        // LƯU Ý: thư mục "KhoaBaoMat" PHẢI có trong danh sách trắng AllowDirsDatabase / AllowDirsBackup của
        // Module_KhoiTaoCSDL.ChinhSachLamSach, nếu không chính sách làm sạch sẽ xóa mất tệp khóa.
        /// <summary>Bản chính: &lt;thư mục phần mềm&gt;\Database\KhoaBaoMat\PhanMemThiDua2026.pmtdkey</summary>
        public static string DuongDanChinh { get; } = Path.Combine(AppContext.BaseDirectory, "Database", TEN_THU_MUC, TEN_TEP);
        /// <summary>Bản dự phòng: &lt;thư mục phần mềm&gt;\Database Backup\KhoaBaoMat\PhanMemThiDua2026.pmtdkey</summary>
        public static string DuongDanDuPhong { get; } = Path.Combine(AppContext.BaseDirectory, "Database Backup", TEN_THU_MUC, TEN_TEP);
        /// <summary>Vị trí của bản thử nghiệm trước (cạnh .exe). Chỉ đọc; không bao giờ ghi vào đây.</summary>
        private static string DuongDanCu { get; } = Path.Combine(AppContext.BaseDirectory, TEN_THU_MUC, TEN_TEP);
        /// <summary>Mô tả lỗi của lần nạp gần nhất (null nếu nạp thành công).</summary>
        public static string? LoiGanNhat { get; private set; }
        private static readonly Lock _khoa = new();
        private static BoKhoaGoc? _khoaDaDoiChieu;

        // ===================== NẠP =====================
        /// <summary>Đọc key theo thứ tự: bản chính → bản dự phòng → vị trí cũ. Null nếu máy này chưa có key hợp lệ.</summary>
        public static BoKhoaGoc? Nap()
        {
            lock (_khoa)
            {
                var loi = new List<string>();
                try
                {
                    byte[] vanTay = Module_MaMay.LayVanTay();
                    foreach (string p in new[] { DuongDanChinh, DuongDanDuPhong, DuongDanCu })
                    {
                        if (!File.Exists(p)) continue;
                        var (kq, noiDung) = DocKey(p, vanTay);
                        if (kq.Khoa != null)
                        {
                            LoiGanNhat = null;
                            TuPhucHoi(noiDung, kq.Khoa, vanTay);
                            return kq.Khoa;
                        }
                        if (!loi.Contains(kq.ThongBao)) loi.Add(kq.ThongBao);
                    }
                    LoiGanNhat = loi.Count == 0
                        ? "Máy này chưa có tệp khóa \"" + TEN_TEP + "\"."
                        : string.Join("\n", loi);
                }
                catch (Exception ex)
                {
                    LoiGanNhat = "Không kiểm tra được khóa: " + ex.Message;
                }
                Debug.WriteLine("[TepKhoa] " + LoiGanNhat);
                return null;
            }
        }

        /// <summary>Mở tệp key của máy này. Chỉ trả khóa khi đúng máy VÀ đúng khóa gốc.</summary>
        private static (KetQuaMoKey KetQua, string NoiDung) DocKey(string path, byte[] vanTay)
        {
            try
            {
                string vanBan = Module_DinhDangKhoa.DocTepVanBan(path);
                KetQuaMoKey kq = Module_DinhDangKhoa.MoKey(vanBan, vanTay);
                if (kq.Khoa != null && !LaKhoaGocChapNhan(kq.Khoa))
                    kq = new KetQuaMoKey(TrangThaiKey.Hong, null, kq.ThongTin,
                        "Tệp này KHÔNG chứa đúng khóa gốc của phần mềm, nếu dùng sẽ không đọc được dữ liệu.\nĐề nghị cấp lại khóa.");
                return (kq, vanBan);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException)
            {
                return (new KetQuaMoKey(TrangThaiKey.Hong, null, null, ex.Message), "");
            }
        }

        /// <summary>Phép đối chiếu cố ý chậm (PBKDF2) nên nhớ khóa đã đạt, mỗi phiên chỉ tính 1 lần. Gọi trong lock.</summary>
        private static bool LaKhoaGocChapNhan(BoKhoaGoc bo)
        {
            if (bo == _khoaDaDoiChieu) return true;
            // Fail-closed: null (bản build không nhúng dấu kiểm tra) cũng bị từ chối, không coi là "chưa có gì để so"
            if (Module_DinhDangKhoa.LaDungKhoaGoc(bo) != true) return false;
            _khoaDaDoiChieu = bo;
            return true;
        }

        // ===================== CÀI KEY ĐƯỢC CẤP =====================
        /// <summary>
        /// Giải mã, đối chiếu máy + khóa gốc; đúng thì chép vào Database và Database Backup rồi XÓA tệp đã chọn
        /// ở chỗ cũ (chỉ xóa khi cả 2 bản trong phần mềm đã đọc lại được). Sai thì không ghi, không xóa gì.
        /// </summary>
        public static bool CaiKey(string path, out string thongBao)
        {
            lock (_khoa)
            {
                try
                {
                    byte[] vanTay = Module_MaMay.LayVanTay();
                    var (kq, noiDung) = DocKey(path, vanTay);
                    if (kq.Khoa == null) { thongBao = kq.ThongBao; return false; }
                    Module_DinhDangKhoa.GhiNguyenTu(DuongDanChinh, noiDung);
                    // Nap() đọc lại bản chính, chép sang Database Backup và dọn khóa kiểu cũ (TuPhucHoi)
                    if (Nap() != kq.Khoa) { thongBao = "Đã chép khóa nhưng không đọc lại được:\n" + LoiGanNhat; return false; }
                    XoaTepDaCai(path, kq.Khoa, vanTay);
                    thongBao = "Đã cài khóa bảo mật cho máy này.";
                    return true;
                }
                catch (Exception ex)
                {
                    thongBao = "Không cài được khóa: " + ex.Message;
                    return false;
                }
            }
        }

        /// <summary>Xóa tệp khóa người dùng vừa chọn. Không xóa được (vd. USB chống ghi) thì bỏ qua: khóa đã cài xong.</summary>
        private static void XoaTepDaCai(string path, BoKhoaGoc bo, byte[] vanTay)
        {
            try
            {
                string tep = Path.GetFullPath(path);
                // Người dùng chọn đúng một bản đang nằm trong phần mềm => giữ nguyên
                foreach (string dich in new[] { DuongDanChinh, DuongDanDuPhong })
                    if (string.Equals(tep, Path.GetFullPath(dich), StringComparison.OrdinalIgnoreCase)) return;
                // Cả 2 bản trong phần mềm phải dùng được rồi mới xóa bản ngoài
                if (DocKey(DuongDanChinh, vanTay).KetQua.Khoa != bo || DocKey(DuongDanDuPhong, vanTay).KetQua.Khoa != bo) return;
                Module_DinhDangKhoa.BoChiDoc(tep);
                File.Delete(tep);
            }
            catch (Exception ex) { Debug.WriteLine("[TepKhoa] Không xóa được tệp đã cài " + path + ": " + ex.Message); }
        }

        // ===================== TỰ PHỤC HỒI =====================
        /// <summary>Đảm bảo bản chính và bản dự phòng đều là key hợp lệ của đúng khóa gốc. Lỗi ghi không ảnh hưởng việc chạy.</summary>
        private static void TuPhucHoi(string noiDung, BoKhoaGoc bo, byte[] vanTay)
        {
            bool daGhiDu = true;
            foreach (string dich in new[] { DuongDanChinh, DuongDanDuPhong })
            {
                try
                {
                    if (File.Exists(dich) && DocKey(dich, vanTay).KetQua.Khoa == bo) continue;
                    Module_DinhDangKhoa.GhiNguyenTu(dich, noiDung);
                }
                catch (Exception ex)
                {
                    daGhiDu = false;
                    Debug.WriteLine("[TepKhoa] Không phục hồi được " + dich + ": " + ex.Message);
                }
            }
            if (daGhiDu) XoaKhoaThoDaThayThe(bo);
        }

        /// <summary>
        /// Xóa các bản khóa kiểu cũ còn sót trong thư mục phần mềm (vị trí cũ, tệp ".hong-...") — để nguyên thì chép thư mục
        /// là chép luôn khóa gốc. CHỈ xóa tệp chứa đúng khóa gốc vừa cài (khóa vẫn còn trong key), tệp khác giữ nguyên.
        /// </summary>
        private static void XoaKhoaThoDaThayThe(BoKhoaGoc bo)
        {
            try
            {
                var ds = new List<string> { DuongDanCu };
                foreach (string p in new[] { DuongDanChinh, DuongDanDuPhong, DuongDanCu })
                {
                    string thuMuc = Path.GetDirectoryName(p)!;
                    if (Directory.Exists(thuMuc)) ds.AddRange(Directory.GetFiles(thuMuc, TEN_TEP + ".hong-*"));
                }
                foreach (string p in ds)
                {
                    try
                    {
                        if (!File.Exists(p)) continue;
                        if (!Module_DinhDangKhoa.DocKhoaTho(Module_DinhDangKhoa.DocTepVanBan(p), out BoKhoaGoc? cu, out _) || cu != bo)
                            continue;
                        Module_DinhDangKhoa.BoChiDoc(p);
                        File.Delete(p);
                    }
                    catch (Exception ex) { Debug.WriteLine("[TepKhoa] Không xóa được " + p + ": " + ex.Message); }
                }
            }
            catch (Exception ex) { Debug.WriteLine("[TepKhoa] Dọn khóa cũ: " + ex.Message); }
        }

        // ===================== THÔNG BÁO =====================
        public static string ThongBaoThieuKhoa() =>
            "Tình trạng: Không nạp được KHÓA BẢO MẬT của phần mềm.\n\n" +
            (LoiGanNhat ?? "Không rõ nguyên nhân.") + "\n\n" +
            "Khắc phục: mở lại phần mềm và làm theo cửa sổ xin cấp khóa bảo mật.\n\n" +
            "Phần mềm đã dừng để bảo vệ dữ liệu: KHÔNG có dữ liệu nào bị ghi hoặc thay đổi.";
    }
}
