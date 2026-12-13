nhận xét 1
From 67c02f469d774d249f44984411967722523c05e2 Mon Sep 17 00:00:00 2001
From: Claude <noreply@anthropic.com>
Date: Sun, 13 Dec 2026 15:34:53 +0000
Subject: [PATCH] =?UTF-8?q?Chuy=E1=BB=83n=20c=C3=A1c=20Regex=20t=C4=A9nh?=
 =?UTF-8?q?=20sang=20[GeneratedRegex]=20(thu=E1=BB=99c=20t=C3=ADnh=20parti?=
 =?UTF-8?q?al,=20C#=2013+)?=
MIME-Version: 1.0
Content-Type: text/plain; charset=UTF-8
Content-Transfer-Encoding: 8bit

Không dựng/biên dịch Regex lúc chạy (RegexOptions.Compiled dùng Reflection.Emit), giữ nguyên tên và nơi gọi.

Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
---
 Form6_8_CaiDat_TyLeQuyDinhE29.cs                    |  4 ++--
 Module_CheDoDoiTuong.cs                             |  6 +++---
 Module_GiaoDien_2_11_PhanLoai_TraCuuThiDuaGanDay.cs |  6 +++---
 Module_GiaoDien_7_7_CongCu_XemTruocKhiIn.cs         |  8 +++++---
 Module_QuyetDinhThiDua.cs                           | 13 +++++++------
 Module_SoHieuKhiNhap.cs                             |  8 +++++---
 Module_ThongBao.cs                                  |  5 +++--
 Module_ThuGonCSDL.cs                                |  5 +++--
 Module_XuatTongHop.cs                               | 12 ++++++------
 9 files changed, 37 insertions(+), 30 deletions(-)

diff --git a/Form6_8_CaiDat_TyLeQuyDinhE29.cs b/Form6_8_CaiDat_TyLeQuyDinhE29.cs
index 374ad81..fb4d8ee 100644
--- a/Form6_8_CaiDat_TyLeQuyDinhE29.cs
+++ b/Form6_8_CaiDat_TyLeQuyDinhE29.cs
@@ -209,8 +209,8 @@ namespace PhanMemThiDua2026
             }
         }
         private static readonly string[] CotDuLieuTyLe = { "Loai_1", "Loai_2", "Loai_3", "Loai_4", "Khong_PL" };
-        private static readonly System.Text.RegularExpressions.Regex QuyTacTenBangHopLe =
-            new(@"^[A-Za-z0-9_]+$", System.Text.RegularExpressions.RegexOptions.Compiled);
+        [System.Text.RegularExpressions.GeneratedRegex(@"^[A-Za-z0-9_]+$")]
+        private static partial System.Text.RegularExpressions.Regex QuyTacTenBangHopLe { get; }
         /// <summary>
         /// Tải quy định tỷ lệ phân loại tập thể từ CSDL2 lên lưới nhập liệu (_txtGrid).
         /// Tự động khởi tạo bảng + dữ liệu mặc định nếu chưa tồn tại.
diff --git a/Module_CheDoDoiTuong.cs b/Module_CheDoDoiTuong.cs
index e1c180d..2bb725f 100644
--- a/Module_CheDoDoiTuong.cs
+++ b/Module_CheDoDoiTuong.cs
@@ -17,7 +17,7 @@ namespace PhanMemThiDua2026
     /// không thống kê thi đua tập thể) nên LaPhienBanTanBinh()/LaCheDoTanBinh() vẫn trả true cho cả hai;
     /// chỉ DỮ LIỆU là tách riêng. Không bao giờ viết cứng "..._TanBinh" ở form/module: luôn gọi qua đây.
     /// </summary>
-    internal static class Module_CheDoDoiTuong
+    internal static partial class Module_CheDoDoiTuong
     {
         public const string TEN_CBCS = "Phiên bản dành cho CBCS";
         public const string TEN_TANBINH = "Phiên bản dành cho tân binh";
@@ -87,8 +87,8 @@ namespace PhanMemThiDua2026
 
         // ===================== NHÃN GIAO DIỆN THEO CHẾ ĐỘ =====================
         // Chữ "CBCS" đứng riêng (không dính chữ/số/_ : "DanhSachCBCS", "ThongKeCBCS_" giữ nguyên)
-        private static readonly System.Text.RegularExpressions.Regex _chuCBCS =
-            new(@"(?<![\p{L}\p{N}_])CBCS(?![\p{L}\p{N}_])", System.Text.RegularExpressions.RegexOptions.CultureInvariant);
+        [System.Text.RegularExpressions.GeneratedRegex(@"(?<![\p{L}\p{N}_])CBCS(?![\p{L}\p{N}_])", System.Text.RegularExpressions.RegexOptions.CultureInvariant)]
+        private static partial System.Text.RegularExpressions.Regex _chuCBCS { get; }
         /// <summary>Đổi chữ "CBCS" trong nhãn thành "Tân binh"/"Học viên" theo chế độ đang chạy (CBCS: giữ nguyên).</summary>
         public static string DoiChuCBCS(string? s)
         {
diff --git a/Module_GiaoDien_2_11_PhanLoai_TraCuuThiDuaGanDay.cs b/Module_GiaoDien_2_11_PhanLoai_TraCuuThiDuaGanDay.cs
index 1288fd4..5d937d7 100644
--- a/Module_GiaoDien_2_11_PhanLoai_TraCuuThiDuaGanDay.cs
+++ b/Module_GiaoDien_2_11_PhanLoai_TraCuuThiDuaGanDay.cs
@@ -171,7 +171,7 @@ namespace PhanMemThiDua2026
     //   chỉ mục SQLite không dùng được. Thay vào đó mỗi tệp chỉ quét + giải mã 1 lần để lập chỉ mục TRONG RAM
     //   (Số hiệu -> rowid), các tệp chạy song song; lần tra sau chỉ đọc đúng rowid. Tệp đổi (giờ sửa / kích thước) => lập lại.
     // =====================================================================================
-    internal static class Module_TraCuuGanDay
+    internal static partial class Module_TraCuuGanDay
     {
         public const string KHONG_TIM_THAY = "Không tìm thấy";
 
@@ -208,8 +208,8 @@ namespace PhanMemThiDua2026
         }
 
         // ===================== 1. TRA CỨU =====================
-        private static readonly Regex _tenTep = new(@"^(ThiDua|KhenThuong)_CBCS_Nam(\d{4})\.db$",
-            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
+        [GeneratedRegex(@"^(ThiDua|KhenThuong)_CBCS_Nam(\d{4})\.db$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
+        private static partial Regex _tenTep { get; }
 
         public static Task<KetQua> TraCuuAsync(string thuMuc, string soHieu, CancellationToken ct = default) =>
             Task.Run(() => TraCuu(thuMuc, soHieu, ct), ct);
diff --git a/Module_GiaoDien_7_7_CongCu_XemTruocKhiIn.cs b/Module_GiaoDien_7_7_CongCu_XemTruocKhiIn.cs
index 860fe8f..f929531 100644
--- a/Module_GiaoDien_7_7_CongCu_XemTruocKhiIn.cs
+++ b/Module_GiaoDien_7_7_CongCu_XemTruocKhiIn.cs
@@ -11,7 +11,7 @@ using System.Text;
 using System.Text.RegularExpressions;
 namespace PhanMemThiDua2026
 {
-    internal sealed class MoHinhTrangIn : IDisposable
+    internal sealed partial class MoHinhTrangIn : IDisposable
     {
         // ======================= DỮ LIỆU CHỤP TỪ TRANG TÍNH =======================
         private readonly record struct KieuChu(string Ten, float Co, FontStyle Kieu, Color Mau);
@@ -544,7 +544,8 @@ namespace PhanMemThiDua2026
         private readonly Dictionary<(XLBorderStyleValues, Color), Pen> _but = new();
         private Bitmap? _bmpDo;
         private Graphics? _gDo;
-        private static readonly Regex RxTu = new(@"\r?\n|[ \t]+|[^ \t\r\n]+", RegexOptions.Compiled);
+        [GeneratedRegex(@"\r?\n|[ \t]+|[^ \t\r\n]+")]
+        private static partial Regex RxTu { get; }
         private static readonly StringFormat KieuDo = TaoKieuDo();
         private static StringFormat TaoKieuDo()
         {
@@ -888,7 +889,8 @@ namespace PhanMemThiDua2026
             if (v.Kieu == XLBorderStyleValues.Double) { g.KeDuong(p, xv - 0.75f, y1, xv - 0.75f, y2); g.KeDuong(p, xv + 0.75f, y1, xv + 0.75f, y2); }
             else g.KeDuong(p, xv, y1, xv, y2);
         }
-        private static readonly Regex RxMaChan = new(@"&""[^""]*""|&\d+|&[BIUSEXYKbiusexyk](?:[0-9A-Fa-f]{6})?", RegexOptions.Compiled);
+        [GeneratedRegex(@"&""[^""]*""|&\d+|&[BIUSEXYKbiusexyk](?:[0-9A-Fa-f]{6})?")]
+        private static partial Regex RxMaChan { get; }
         private string ThayMaChan(string s, int chiSo)
         {
             if (string.IsNullOrEmpty(s)) return "";
diff --git a/Module_QuyetDinhThiDua.cs b/Module_QuyetDinhThiDua.cs
index 93b7072..e95898f 100644
--- a/Module_QuyetDinhThiDua.cs
+++ b/Module_QuyetDinhThiDua.cs
@@ -24,7 +24,7 @@ namespace PhanMemThiDua2026
         /// <summary>Tên tệp lưu bỏ đuôi .bak, dùng làm chữ hiển thị trong cây.</summary>
         public string TenHienThi => Path.GetFileNameWithoutExtension(DuongDan);
     }
-    internal static class Module_QuyetDinhThiDua
+    internal static partial class Module_QuyetDinhThiDua
     {
         /// <summary>Tệp từ ngưỡng này trở lên bị từ chối.</summary>
         public const long DungLuongToiDa = 100L * 1024 * 1024;
@@ -33,10 +33,10 @@ namespace PhanMemThiDua2026
         private const string TenChiMuc = "ChiMuc.json";
         private const string DuoiLuu = ".bak";
         private static readonly Lock _khoa = new();
-        private static readonly Regex _mauThuMucNam = new(@"^Nam_\d{4}$", RegexOptions.Compiled | RegexOptions.CultureInvariant | RegexOptions.IgnoreCase);
-        private static readonly Regex _mauTen = new(
-            @"^(?<stt>\d+)\. QuyetDinh_ThiDua_(?<nam>\d{4})_(?<ma>[A-Z0-9]{6})_(?<ngay>\d{8})\.bak$",
-            RegexOptions.Compiled | RegexOptions.CultureInvariant);
+        [GeneratedRegex(@"^Nam_\d{4}$", RegexOptions.CultureInvariant | RegexOptions.IgnoreCase)]
+        private static partial Regex _mauThuMucNam { get; }
+        [GeneratedRegex(@"^(?<stt>\d+)\. QuyetDinh_ThiDua_(?<nam>\d{4})_(?<ma>[A-Z0-9]{6})_(?<ngay>\d{8})\.bak$", RegexOptions.CultureInvariant)]
+        private static partial Regex _mauTen { get; }
         private sealed class BanGhiChiMuc
         {
             public string Tep { get; set; } = "";        // tên tệp lưu (không kèm thư mục)
@@ -424,7 +424,8 @@ namespace PhanMemThiDua2026
             }
         }
         // ===================== THÔNG MINH: ĐOÁN NĂM, PHÁT HIỆN TRÙNG =====================
-        private static readonly Regex _mauNam = new(@"(?<!\d)(20\d{2})(?!\d)", RegexOptions.Compiled | RegexOptions.CultureInvariant);
+        [GeneratedRegex(@"(?<!\d)(20\d{2})(?!\d)", RegexOptions.CultureInvariant)]
+        private static partial Regex _mauNam { get; }
         /// <summary>
         /// Đoán năm của quyết định: ưu tiên tên tệp (vd "2021-1.pdf", "QD năm 2019"), sau đó tên thư mục cha gần nhất
         /// nếu thư mục đó chỉ chứa ĐÚNG MỘT năm (thư mục "NĂM 2020-2021" mơ hồ nên bỏ qua). Không đoán được -> null.
diff --git a/Module_SoHieuKhiNhap.cs b/Module_SoHieuKhiNhap.cs
index a27b88a..66bfd15 100644
--- a/Module_SoHieuKhiNhap.cs
+++ b/Module_SoHieuKhiNhap.cs
@@ -9,7 +9,7 @@ namespace PhanMemThiDua2026
     /// <summary>Ba phương thức nhập Form2_2_PhanLoai_DanhSach hỏi người dùng.</summary>
     public enum CachNapExcel { ChiCapNhat, NapThem, XoaHetRoiNap }
 
-    internal static class Module_SoHieuKhiNhap
+    internal static partial class Module_SoHieuKhiNhap
     {
         /// <summary>1 dòng trong tệp Excel.</summary>
         public readonly record struct DongNhap(int DongExcel, string HoVaTen, string SoHieu, string NamSinh, string QueQuan, string DonVi);
@@ -50,8 +50,10 @@ namespace PhanMemThiDua2026
 
         private const System.Text.RegularExpressions.RegexOptions KieuSoSanh =
             System.Text.RegularExpressions.RegexOptions.IgnoreCase | System.Text.RegularExpressions.RegexOptions.CultureInvariant;
-        private static readonly System.Text.RegularExpressions.Regex _maTanBinh = new(@"^TB[0-9]{4,}$", KieuSoSanh);
-        private static readonly System.Text.RegularExpressions.Regex _maHocVien = new(@"^HV[0-9]{4,}$", KieuSoSanh);
+        [System.Text.RegularExpressions.GeneratedRegex(@"^TB[0-9]{4,}$", KieuSoSanh)]
+        private static partial System.Text.RegularExpressions.Regex _maTanBinh { get; }
+        [System.Text.RegularExpressions.GeneratedRegex(@"^HV[0-9]{4,}$", KieuSoSanh)]
+        private static partial System.Text.RegularExpressions.Regex _maHocVien { get; }
 
         /// <summary>
         /// Số hiệu (đã qua <see cref="LamSachSoHieu"/>) hợp lệ: đúng 6 chữ cái / chữ số không dấu (725792, 092912, H40769);
diff --git a/Module_ThongBao.cs b/Module_ThongBao.cs
index 3330ceb..ae8cb4a 100644
--- a/Module_ThongBao.cs
+++ b/Module_ThongBao.cs
@@ -371,7 +371,7 @@ namespace PhanMemThiDua2026
     ///  - Dòng thông báo "HH:mm:ss ✔ ..." => biểu tượng tròn TỰ VẼ theo loại (không dùng emoji bị vỡ font) + nội dung + giờ mờ bên phải.
     ///  - Chữ vẽ bằng TextRenderer (nền đặc => ClearType sắc nét), chiều cao dòng nhân theo DPI (trước: cố định 23 px nên bị cắt ở 125–150%).
     /// </summary>
-    internal static class Module_ThongBaoHienDai
+    internal static partial class Module_ThongBaoHienDai
     {
         private static readonly Font FontNhan = new Font(Module_HeThong.TenFontHeThong, 9F, FontStyle.Regular);
         private static readonly Font FontGiaTri = new Font(Module_HeThong.TenFontHeThongDam, 9F, FontStyle.Regular);
@@ -384,7 +384,8 @@ namespace PhanMemThiDua2026
         private static readonly Color MauKe = Color.FromArgb(226, 232, 240);
         private static readonly Color MauChon = Color.FromArgb(245, 243, 255);
         private static readonly Color MauVienChon = Color.FromArgb(221, 214, 254);
-        private static readonly Regex MauGioDau = new(@"^(\d{2}:\d{2}:\d{2})\s*", RegexOptions.Compiled);
+        [GeneratedRegex(@"^(\d{2}:\d{2}:\d{2})\s*")]
+        private static partial Regex MauGioDau { get; }
         private const TextFormatFlags CoChu = TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter |
                                               TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding | TextFormatFlags.Left;
         // Dòng gọn (trước 30 px/96 DPI => quá thưa, ít dòng hiện được): 22 px vừa chữ 9pt + biểu tượng 14 px, vẫn nhân theo DPI
diff --git a/Module_ThuGonCSDL.cs b/Module_ThuGonCSDL.cs
index 38ba427..93ebcfa 100644
--- a/Module_ThuGonCSDL.cs
+++ b/Module_ThuGonCSDL.cs
@@ -26,7 +26,7 @@ namespace PhanMemThiDua2026
     /// Module KHÔNG phụ thuộc module khác của phần mềm (kiểm thử độc lập được). Người gọi chịu trách nhiệm lấy khóa bảo trì
     /// (Module_BaoVeDuLieu.ChayDocQuyenAsync) để không chạy song song với VACUUM nền.
     /// </summary>
-    internal static class Module_ThuGonCSDL
+    internal static partial class Module_ThuGonCSDL
     {
         // ===================== NGƯỠNG =====================
         private const long SO_DONG_TOI_THIEU_DE_QUET = 1_000;        // bảng nhỏ hơn: không thể đủ 500 dòng trùng với tỉ lệ ≥ 50%
@@ -41,7 +41,8 @@ namespace PhanMemThiDua2026
         private const string BANG_TAM_BAN = "temp.\"__pmtd_ban\"";
         private const string COT_RID = "__pmtd_rid";
         private static readonly string[] BiDanhRowid = { "rowid", "_rowid_", "oid" };
-        private static readonly Regex ReWithoutRowid = new(@"\bWITHOUT\s+ROWID\b", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled);
+        [GeneratedRegex(@"\bWITHOUT\s+ROWID\b", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
+        private static partial Regex ReWithoutRowid { get; }
         // ===================== KẾT QUẢ =====================
         internal sealed record BangTrungLap(string Ten, long SoDong, long SoDongTrung, long ByteTrungUocTinh)
         {
diff --git a/Module_XuatTongHop.cs b/Module_XuatTongHop.cs
index c907f4c..e7f0e39 100644
--- a/Module_XuatTongHop.cs
+++ b/Module_XuatTongHop.cs
@@ -6,7 +6,7 @@ using System.Diagnostics;
 using System.Text.RegularExpressions;
 namespace PhanMemThiDua2026
 {
-    internal static class Module_XuatTongHop
+    internal static partial class Module_XuatTongHop
     {
         // ===================== API CÔNG KHAI (giữ nguyên) =====================
         public static string? LinkDanTep;
@@ -25,11 +25,11 @@ namespace PhanMemThiDua2026
         private const double CO_CHU_TOI_DA = 16;
         private const double CO_CHU_TOI_THIEU = 8;
         private const double BUOC_CO_CHU = 0.5;
-        // Regex tạo 1 lần, không dùng RegexOptions.Compiled (tránh tốn RAM/JIT cho vài lần gọi)
-        private static readonly Regex RxNgayThuan =
-            new(@"^\d{1,2}\s*[/\-.]\s*\d{1,2}\s*[/\-.]\s*\d{2,4}$");
-        private static readonly Regex RxNgayHaiSo =
-            new(@"^\D*\d{1,2}\s*[/\-.]\s*\d{1,2}\s*[/\-.]\s*(\d{2})\s*$");
+        // Regex sinh sẵn lúc biên dịch: không dựng/JIT lúc chạy, không tốn RAM như RegexOptions.Compiled
+        [GeneratedRegex(@"^\d{1,2}\s*[/\-.]\s*\d{1,2}\s*[/\-.]\s*\d{2,4}$")]
+        private static partial Regex RxNgayThuan { get; }
+        [GeneratedRegex(@"^\D*\d{1,2}\s*[/\-.]\s*\d{1,2}\s*[/\-.]\s*(\d{2})\s*$")]
+        private static partial Regex RxNgayHaiSo { get; }
         // ===================== LƯU FILE AN TOÀN =====================
         /// <summary>
         /// Lưu Excel an toàn bằng tệp tạm duy nhất cùng thư mục; xác minh gói XLSX trước khi thay thế.
-- 
2.43.0



Nhận xét 2
Danh sách 10 điểm đã xong. Mã của bạn đã khá hiện đại, nên không còn mục nào làm nhanh gấp nhiều lần. Bảy mục đáng làm nhất:

Phát hành bằng dotnet publish -r win-x64: chép thẳng bin\Release thì ReadyToRun không chạy, nên mở form lần đầu sẽ chậm.
JSON source generator: cho Module_ManifestCSDL và Module_DinhDangKhoa, khởi động nhanh hơn vài chục ms, tệp khóa cũ vẫn đọc được.
Font còn rò: Form5_4 dòng 398 và 417, Form1_6 dòng 1875. Dùng lại DoiFontNoiDung.
Lưới dùng AllCells: Form4_6 dòng 673 và Form2_11 dòng 220. Đổi sang DisplayedCells, nhanh rõ với lưới nhiều dòng.
PRAGMA cache_size, temp_store=MEMORY: thêm trong MoKetNoi. Hai PRAGMA này không ghi vào tệp, nên an toàn với máy chạy bản cũ.
InvokeAsync tự viết: Form3_9 dòng 491, có thể xóa vì .NET 9 đã có sẵn.
ToLower() khi so sánh chuỗi: Form7_1 dòng 818 và Form1_6 dòng 3054, 3064. Đổi sang OrdinalIgnoreCase.

Tệp có code thay thế cho từng mục, kèm phần "không nên làm", ví dụ ScreenCaptureMode, vì bạn cố ý tránh để phần mềm diệt virus không bắt.


Danh sách điểm chưa tối ưu / chưa dùng kỹ thuật mới (để đối chiếu và tự sửa)

Rà trên commit 07ae48b (13/12/2026). Xếp theo lợi ích giảm dần, đã bỏ các mục bạn đã sửa. Ràng buộc: giữ nguyên mã hóa v1 đến v6 và khóa cũ; không mục nào dưới đây đổi định dạng dữ liệu hay CSDL. Mức lợi là ước lượng. Muốn biết chính xác thì cần đo bằng tệp hieunang-*.log trên máy cơ quan.

Nhận xét chung: mã đã hiện đại hơn mức thường gặp. Đã dùng kiểu Lock (32 chỗ, chỉ còn 1 chỗ dùng object nhưng đó là thẻ định danh, không phải khóa), ArrayPool, stackalloc, string.Create, giải mã song song, lệnh SQL chuẩn bị sẵn dùng lại trong vòng lặp, và có bắt lỗi toàn cục cho async void (Program.cs:523–549). Vì vậy không còn mục nào cho tăng tốc gấp nhiều lần.

1. ReadyToRun chỉ có tác dụng khi publish kèm RID (lợi: CAO cho khởi động, nếu đang phát hành bằng bản build thường)
Hiện trạng: PhanMemThiDua2026.csproj:42 có <PublishReadyToRun Condition="'$(RuntimeIdentifier)' != ''">true</PublishReadyToRun>. Repo không có tệp .pubxml nào. Nếu bạn chép thư mục bin\Release sang máy cơ quan thì R2R không chạy, và lần mở đầu mỗi form vẫn phải JIT các InitializeComponent rất lớn.
Đề xuất: không cần sửa .csproj. Chỉ cần phát hành bằng lệnh sau rồi chép thư mục publish đi:
dotnet publish PhanMemThiDua2026.csproj -c Release -r win-x64 --self-contained false -o publish

Hoặc tạo Properties\PublishProfiles\MayCoQuan.pubxml với RuntimeIdentifier=win-x64, SelfContained=false.

Rủi ro: thấp. Tệp phát hành lớn hơn. Máy vẫn cần .NET 10 Desktop Runtime như hiện nay.
2. System.Text.Json chưa dùng source generator (lợi: VỪA, khởi động; khoảng vài chục ms ở lần gọi đầu)
Hiện trạng: Module_ManifestCSDL.cs:468 và :483 (chạy lúc khởi động, trước khi mở CSDL), Module_DinhDangKhoa.cs:62, 70, 80, 86, 105, 117, 168, 186 (đọc tệp khóa lúc khởi động), Module_QuyetDinhThiDua.cs:97, 112, Module_ChuyenGiaoDuLieu.cs:1177. Cả 13 chỗ gọi JsonSerializer theo reflection, nên lần đầu phải dựng metadata.
Đề xuất (Module_ManifestCSDL): thêm partial cho lớp, thêm context lồng bên trong, rồi truyền context vào 2 chỗ gọi:
csharp
internal static partial class Module_ManifestCSDL
{
    [System.Text.Json.Serialization.JsonSerializable(typeof(DuLieuManifest))]
    private sealed partial class NguCanhJson : System.Text.Json.Serialization.JsonSerializerContext { }
    // dòng 468:
    return JsonSerializer.Deserialize(dong[0], NguCanhJson.Default.DuLieuManifest);
    // dòng 483:
    string json = JsonSerializer.Serialize(m, NguCanhJson.Default.DuLieuManifest);

Module_DinhDangKhoa làm tương tự: [JsonSerializable(typeof(Lop1))], Lop2, DeNghiCapKey, BoKhoaGoc. Context phải lồng trong lớp, vì Lop1 và Lop2 là private.

Rủi ro: thấp đến vừa. Với tùy chọn mặc định, JSON đọc và ghi giống bản reflection. Tệp khóa cũ vẫn đọc được vì phần giải mã và xác thực nằm trước bước Deserialize. Nên thử mở 1 tệp khóa cũ và 1 manifest cũ trước khi phát hành.
3. Font gán thẳng, lặp lại nhiều lần, không giải phóng font cũ (lợi: VỪA, chống rò handle GDI khi dùng lâu)

Cùng lỗi với Form4_3 mà bạn đã sửa:

Form5_4_BaNhat_TomTatThanhTich.cs:398 (nút tăng/giảm cỡ chữ) và :417 (ApDungCoChuDaLuu).
Form1_6_HeThong_TrangChu.cs:1875 (DieuChinhCoChuLabel11, chạy mỗi lần label11.TextChanged).
Đề xuất: chép hàm DoiFontNoiDung đã dùng ở Form4_3 vào từng form, đổi kiểu tham số thành Control:
csharp
private void DoiFontNoiDung(Control c, Font moi)
{
    Font cu = c.Font;
    c.Font = moi;
    if (!ReferenceEquals(cu, moi) && !ReferenceEquals(cu, Font) && !ReferenceEquals(cu, Control.DefaultFont)) cu.Dispose();
}
// Form5_4:398 => DoiFontNoiDung(richTextBox1_TomTatThanhTichBaNhat, new Font(fontHienTai.FontFamily, kichThuocMoi, fontHienTai.Style, GraphicsUnit.Point));
// Form1_6:1875 => DoiFontNoiDung(label11, new Font(label11.Font.FontFamily, coChuMoi, label11.Font.Style));
Các chỗ new Font(...) chỉ chạy một lần lúc dựng form (Module_GiaoDien_1_1 dòng 61–130, 267, 372, 391; Form3_9:815, 1082; Form7_6:85, 121; Form2_7:101; Module_GiaoDien_2_10:365, 371) thì không cần sửa gấp. Bộ dọn rác (GC) sẽ thu hồi khi form đóng.
Rủi ro: thấp.
4. Lưới tự đo chiều cao mọi dòng (AutoSizeRowsMode.AllCells) (lợi: VỪA đến CAO nếu lưới có hàng trăm dòng trở lên)
Hiện trạng: Form4_6_KhenThuong_ChiTiet.cs:673 (AllCells cùng WrapMode = True), Form2_11_PhanLoai_TraCuuThiDuaGanDay.cs:220. Với AllCells, mỗi lần nạp lại hay đổi cột, lưới đo chữ của mọi dòng.
Đề xuất: đổi thành DataGridViewAutoSizeRowsMode.DisplayedCells, chỉ đo các dòng đang hiện trên màn hình:
csharp
grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCells;
Rủi ro: thấp. Chiều cao dòng tính khi dòng cuộn vào màn hình, nên thanh cuộn có thể nhảy nhẹ lúc cuộn nhanh. Nếu lưới chỉ có vài chục dòng thì giữ nguyên.
5. SQLite chưa đặt bộ đệm cho kết nối đọc thường (lợi: NHỎ đến VỪA, cần đo)
Hiện trạng: chỉ Module_ChuyenGiaoDuLieu.cs:83 và Form2_9_PhanLoai_TrungTen.cs:431 đặt cache_size, temp_store, mmap_size. Mọi kết nối khác dùng mặc định của SQLite (bộ đệm khoảng 2 MB, sắp xếp và GROUP BY ghi ra tệp tạm).
Đề xuất: trong Module_KetNoiCSDL.MoKetNoi (dòng 56, có 59 nơi gọi), ngay sau cn.Open();, thêm:
csharp
using (var p = cn.CreateCommand())
{
    p.CommandText = "PRAGMA cache_size=-16384; PRAGMA temp_store=MEMORY;";   // 16 MB đệm, bảng tạm trong RAM
    p.ExecuteNonQuery();
}

Cả hai PRAGMA chỉ có tác dụng trên kết nối đang mở, không ghi vào tệp CSDL, nên máy chạy bản cũ không bị ảnh hưởng.

Rủi ro: thấp. Mỗi kết nối tốn thêm tối đa 16 MB RAM khi thật sự dùng tới. Nhiều chỗ khác vẫn tự gọi new SqliteConnection( mà không qua MoKetNoi, nên lợi ích chỉ có ở 59 nơi gọi hàm này.
6. InvokeAsync tự viết trong khi .NET 9 đã có sẵn (lợi: NHỎ, mã gọn hơn)
Hiện trạng: Form3_9_ThiDua_TinhPhanLoaiThang.cs:491 tự viết Task InvokeAsync(Action) bằng TaskCompletionSource và BeginInvoke.
Đề xuất: xóa hàm này. Từ .NET 9, Control.InvokeAsync(Action, CancellationToken = default) có sẵn, nên chỗ gọi ở dòng 341 giữ nguyên.
Rủi ro: thấp. Có một khác biệt: khi form đã đóng, bản tự viết trả về Task bị hủy, còn bản có sẵn có thể ném lỗi. Nên giữ if (IsDisposed) return; trước lời gọi.
7. So sánh chuỗi bằng ToLower()/ToUpper() (lợi: NHỎ)
Hiện trạng: Form7_1_CongCu_SucKhoeCSDL.cs:818 (journalMode.ToLower() == "wal"), Form1_6_HeThong_TrangChu.cs:3054 và 3064 (so đường dẫn).
Đề xuất:
csharp
if (string.Equals(journalMode, "wal", StringComparison.OrdinalIgnoreCase))
// đường dẫn: string.Equals(a.TrimEnd('\\'), b.TrimEnd('\\'), StringComparison.OrdinalIgnoreCase)
Các chỗ ToUpper() dùng để hiển thị tiếng Việt thì giữ nguyên, vì cần theo culture.
8. Lệnh SQL tạo lại trong vòng lặp (lợi: NHỎ)
Module_NhatKy.cs:450: mỗi dòng nhật ký tạo một SqliteCommand mới. Nên tạo một lệnh trước vòng lặp và chỉ đổi giá trị tham số, giống cách Form5_2 và Module_DongBo đang làm.
9. Bảng tra tĩnh chỉ đọc chưa dùng FrozenDictionary/FrozenSet (.NET 8+) (lợi: RẤT NHỎ)
Module_Sidebar.cs:280 BangChuDe, Form3_13:16 KetQuaChuan, Module_KhoiTaoCSDL.cs:54 và 65, Module_BaNhat.cs:81. Đã kiểm: không chỗ nào thêm hay xóa phần tử sau khi khởi tạo.
Ví dụ: private static readonly FrozenDictionary<string,string> KetQuaChuan = new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase){...}.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase); (cần using System.Collections.Frozen;). Số lần tra ít nên chỉ làm nếu muốn mã đồng bộ kiểu mới.
10. DllImport → LibraryImport (lợi: NHỎ, chủ yếu cho tương lai)
165 khai báo DllImport trong 39 tệp, nhiều nhất ở Module_GiaoDien_1_5_HeThong_KhungChinh.cs (28) và Module_HeThong.cs (12).
[LibraryImport] (.NET 7+) sinh sẵn mã chuyển đổi lúc biên dịch. Tốc độ gần như không đổi với các hàm Win32 chỉ nhận số và con trỏ.
Không nên đổi hàng loạt: phải khai báo rõ cách chuyển chuỗi và bool (11 chỗ có tham số string), làm sai sẽ lỗi lúc chạy. Chỉ đổi dần khi sửa từng tệp.
Không nên làm (đã cân nhắc)
Form.FormScreenCaptureMode (.NET 9): chặn chụp màn hình nhưng dùng SetWindowDisplayAffinity. Chính bạn đã ghi ở Module_GiaoDien_1_5:388 là cố ý tránh API này vì phần mềm diệt virus hay bắt.
Native AOT, trimming: WinForms chưa hỗ trợ.
Đổi các async void không phải hàm sự kiện: Program.cs đã bắt lỗi toàn cục, nên lỗi không làm sập phần mềm.
Các Thread.Sleep và .GetAwaiter().GetResult(): đã xem từng chỗ. Chúng chạy ở luồng nền, hoặc là vòng chờ có giới hạn, hoặc cố ý chạy lúc khởi động, nên không gây đứng giao diện.
Đổi DataTable sang kiểu dữ liệu riêng (186 chỗ): phải viết lại nhiều, mà chưa có số đo cho thấy đây là chỗ chậm.
Mọi thay đổi định dạng mã hóa hay CSDL: giữ nguyên theo quyết định của bạn.

Tôi sẽ tách rõ hai vấn đề để bạn đối chiếu khi sửa:
1. Điểm chưa tối ưu trong mã nguồn hiện tại: chỉ ra module, hàm hoặc cách triển khai đã thấy trong lần rà soát trước; không suy diễn rằng mọi đoạn mã đều có lỗi.
2. Kỹ thuật C# 14 và .NET 10 nên cân nhắc áp dụng: phân biệt tính năng mới thực sự có ích với tính năng mới nhưng không đem lại lợi ích đáng kể cho ứng dụng WinForms/SQLite.
Một nguyên tắc quan trọng: không phải cứ chuyển mã sang API mới của .NET 10 là nhanh hơn. Mỗi thay đổi phải có lý do, giữ nguyên định dạng dữ liệu và nghiệp vụ, đồng thời đo được hiệu quả trước/sau.

Tôi đã đối chiếu lại mã nguồn trên nhánh mặc định của GitHub, tập trung vào ba tệp Module_BaoMatAES.cs, Module_DataLoader.cs, Module_DanduongGPS.cs và cấu hình .csproj.

Có một điểm đáng chú ý: mã nguồn đã áp dụng khá nhiều kỹ thuật hiện đại rồi. Không thể nói hệ thống đang dùng cách mã hóa cũ hoặc chưa tận dụng .NET 10. Những điểm cần sửa chủ yếu là giới hạn đầu vào, cấp phát bộ nhớ, vòng đời buffer nhạy cảm và cách tải dữ liệu.

Dưới đây là danh sách để bạn đối chiếu trực tiếp.
I. Các điểm chưa tối ưu trong mã nguồn hiện tại
1. GiaiMaV6() – cần ưu tiên sửa
P1 – Ưu tiên cao
Vị trí: Module_BaoMatAES.cs, dòng 720–735.

Hiện tại:
private static string GiaiMaV6(string s, OCSDL1 o)
{
    byte[] goi = Convert.FromBase64String(
        s.Substring(PREFIX_V6.Length));

    int n = goi.Length - V5_PHU;

    if (n <= 0 || n % V6_KHOI_DEM != 0)
        return string.Empty;

    byte[] ro = new byte[n];

    // ...
}


Vấn đề:
- Substring() tạo chuỗi trung gian.
- Convert.FromBase64String() tạo mảng mới.
- Chưa kiểm tra giới hạn độ dài trước khi giải mã Base64.
- Sau đó tiếp tục tạo thêm mảng plaintext.
- AesGcm và khóa phụ được tạo lại ở mỗi lần gọi.
- AadV6() cũng tạo mảng byte mới mỗi lần.
Nếu dữ liệu đầu vào bị lỗi hoặc có một trường dữ liệu bất thường rất lớn, chương trình có thể phải cấp phát lượng RAM lớn trước khi xác định dữ liệu không hợp lệ.

Phương án sửa:
1. Kiểm tra tiền tố và độ dài Base64 trước.
2. Kiểm tra giới hạn kích thước phù hợp với từng loại dữ liệu CSDL1.
3. Dùng Convert.TryFromBase64Chars().
4. Dùng ArrayPool<byte> cho dữ liệu lớn, hoặc stackalloc cho dữ liệu nhỏ.
5. Xác minh cấu trúc nonce, ciphertext, tag và padding trước khi giải mã.
6. Tái sử dụng các AAD cố định thay vì tạo mảng mỗi lần.
7. Luôn xóa buffer plaintext trong finally.
Ví dụ hướng xử lý:
ReadOnlySpan<char> b64 =
    s.AsSpan(PREFIX_V6.Length);

// Kiểm tra độ dài trước khi cấp phát
// Giới hạn phải dựa trên kích thước dữ liệu hợp lệ
// của từng trường CSDL1.

byte[]? rented = null;

try
{
    // Dùng buffer có kích thước đã kiểm soát.
    // Convert.TryFromBase64Chars(...)
    // AesGcm.Decrypt(...)
}
finally
{
    // Xóa vùng nhớ chứa plaintext.
    // Trả buffer về ArrayPool với clearArray: true.
}


Không nên copy nguyên ví dụ trên thành mã chạy ngay; cần triển khai đầy đủ phần kiểm tra kích thước và giải mã.
2. GiaiMaV5() – thiếu giới hạn kích thước đầu vào
P1 – Ưu tiên cao
Vị trí: Module_BaoMatAES.cs, dòng 601–630.

Đoạn cần chú ý:
int maxBytes = (b64.Length / 4 + 1) * 3;
int need = maxBytes * 2;

Span<byte> buf = need <= STACK_BYTES
    ? stackalloc byte[STACK_BYTES]
    : (rented = ArrayPool<byte>.Shared.Rent(need));


Ưu điểm là đã sử dụng:
- ReadOnlySpan<char>.
- Convert.TryFromBase64Chars.
- ArrayPool<byte>.
- AesGcm.Decrypt() với Span.
- Xóa buffer sau khi xử lý.
Nhưng có một thiếu sót: kích thước buffer được tính từ độ dài chuỗi đầu vào trước khi xác định dữ liệu có hợp lệ hay không.

Đề xuất:
- Xác định kích thước tối đa hợp lệ theo từng loại cột.
- Kiểm tra Base64 có chiều dài hợp lệ trước khi thuê buffer.
- Kiểm tra kích thước ciphertext sau khi giải Base64.
- Từ chối dữ liệu vượt giới hạn với trạng thái lỗi rõ ràng.
- Không đặt một giới hạn quá nhỏ khiến dữ liệu ghi chú hoặc nội dung hợp lệ hiện có không đọc được.
Điểm này nên áp dụng tương tự cho các đường giải mã v2 và nhật ký.
3. Cache giải mã – giới hạn theo số phần tử chưa đủ
P1 – Hiệu năng và RAM
Vị trí: Module_BaoMatAES.cs, dòng 51–71 và 395–413.

Hiện tại:
private const int MAX_CACHE_SIZE = 300000;

private static readonly ConcurrentDictionary<string, string>
    _giaiMaCache = new(
        Math.Max(Environment.ProcessorCount, 4),
        CACHE_DUNG_LUONG_BAN_DAU,
        StringComparer.Ordinal);


Đây là một quyết định hợp lý về tốc độ: giải mã một lần, các lần hiển thị sau lấy từ cache.

Tuy nhiên:
- Giới hạn 300.000 phần tử không phải giới hạn RAM.
- Dictionary chứa cả khóa là chuỗi mã hóa và giá trị là chuỗi đã giải mã.
- Còn phải tính bộ nhớ của chuỗi, đối tượng và cấu trúc Dictionary.
- Một số dữ liệu có thể dài hơn đáng kể so với tên hoặc đơn vị.
Phương án đề xuất:
Nội dung	Cách cải tiến
Giới hạn cache	Chuyển sang ngân sách RAM ước tính
Dữ liệu thường dùng	Giữ cache ưu tiên
Dữ liệu quét một lần	Dùng GiaiMaKhongLuuDem()
Đăng xuất	Xóa cache plaintext
Đổi khóa	Xóa cache cũ
Khôi phục CSDL	Xóa cache và tăng phiên
Máy ít RAM	Tự giảm giới hạn cache

Không nên thay ConcurrentDictionary bằng một bộ nhớ đệm phức tạp ngay lập tức. Có thể bắt đầu bằng cách bổ sung bộ đếm dung lượng ước tính và cơ chế loại bỏ theo nhóm.

Cần đo RAM thực tế trước khi quyết định giới hạn mới.
4. AES:v5 nhật ký – buffer plaintext chưa được dọn trong mọi trường hợp
P1 – Bảo mật bộ nhớ
Vị trí:
- MaHoaNhatKyV5(): dòng 1328–1348.
- GiaiMaNhatKyV5(): dòng 1350–1379.
Ví dụ hiện tại:
Encoding.UTF8.GetBytes(
    chuoiGoc.AsSpan(), data);

// ...

string r = DongGoi(
    PREFIX_NHATKY_V5, payload);

buf.Slice(0, NK5_V + n).Clear();

return r;


Vấn đề là buf.Clear() được thực hiện trước khi trả kết quả bình thường, nhưng không nằm trong finally.

Nếu xảy ra exception trước đó, plaintext vẫn còn trong vùng nhớ stack cho đến khi vùng stack được sử dụng lại.

Ở hàm giải mã cũng có tình huống tương tự: raw.Clear() không bao phủ toàn bộ đường thoát bất thường.

Đề xuất:

Dùng try/finally bao trùm toàn bộ vòng đời buffer:
Span<byte> buf =
    stackalloc byte[NK5_V + NK5_BAN_RO_TOI_DA];

try
{
    // Mã hóa hoặc giải mã.
}
finally
{
    buf.Clear();
}


Với các buffer khác, bao gồm mac, raw, data, cần xem xét vị trí xóa tương ứng.

Đây là cải tiến bảo mật bộ nhớ, không phải cải tiến tốc độ.
5. AadV6() – tạo dữ liệu không cần thiết lặp đi lặp lại
P2 – Tối ưu nhỏ
Vị trí: dòng 659–663.

Hiện tại:
private static byte[] AadV6(OCSDL1 o)
{
    var (bang, cot) = ViTriO(o);

    return Encoding.ASCII.GetBytes(
        $"PMTD|v6|csdl1|{bang}.{cot}");
}


Các giá trị AAD này là cố định.

Không cần tạo chuỗi nội suy và mảng byte mới ở mỗi lần mã hóa/giải mã.

Đề xuất:

Tạo sẵn AAD cho từng OCSDL1:
private static readonly byte[][] AadV6Cache =
{
    // Các AAD cố định theo đúng thứ tự OCSDL1.
};


Sau đó lấy vùng nhớ tương ứng.

Lưu ý: AAD là một phần của định dạng mật mã. Không được thay đổi nội dung AAD của dữ liệu đã ghi.

Đây là tối ưu nhỏ vì CSDL1 chỉ có một số lượng trường giới hạn. Không nên xếp nó trước các vấn đề cache và DataLoader.
6. MaHoaV6() – nhiều lần cấp phát mảng
Vị trí: dòng 703–718.

Hiện tại:
byte[] ro = new byte[
    (n / V6_KHOI_DEM + 1) * V6_KHOI_DEM
];

byte[] goi = new byte[V5_PHU + ro.Length];


Mỗi lần mã hóa tạo ít nhất hai mảng lớn, chưa kể kết quả Base64.

Đề xuất:
- Sử dụng một vùng nhớ tạm có thể chia thành các phần.
- Với dữ liệu nhỏ, ưu tiên stackalloc.
- Với dữ liệu lớn, cân nhắc ArrayPool<byte>.
- Tạo kết quả Base64 từ Span.
- Xóa vùng plaintext trong finally.
Tuy nhiên, đây là dữ liệu tài khoản, mật khẩu và token; số lượng thao tác thường nhỏ. Tôi xếp tối ưu này sau GiaiMaV6().

Không nên đánh đổi tính đơn giản và an toàn chỉ để giảm một vài lần cấp phát mỗi lần đăng ký tài khoản.

II. Những điểm trong DataLoader chưa khai thác hết khả năng tối ưu
Đây có thể là nơi tạo ra khác biệt lớn hơn cả việc tối ưu AES.
7. Module_NapDanhSach.Doc() – đọc toàn bộ bảng rồi mới xử lý
P1 – Hiệu năng
Vị trí: Module_DataLoader.cs, dòng 155–212.

Hiện tại:
doc.CommandText = $"SELECT * FROM {bang}";


Sau đó:
var dong = new List<object[]>();


Toàn bộ dữ liệu được đọc vào List<object[]>, giải mã song song rồi mới đưa vào DataTable.

Cách này có ưu điểm rõ ràng: không phải sửa từng ô trong DataTable sau khi nạp, tránh chi phí cập nhật chỉ mục nhiều lần.

Nhưng nó cũng có nhược điểm:
- Tất cả dữ liệu phải nằm trong RAM trước khi hiển thị.
- Mỗi dòng tạo một object[].
- DataTable tiếp tục tạo cấu trúc lưu trữ riêng.
- Hai cấu trúc cùng tồn tại trong giai đoạn chuyển đổi.
- Người dùng phải chờ quá trình hoàn thành nếu cần toàn bộ bảng mới được sử dụng.
Phương án đề xuất:

Không xóa cách hiện tại. Hãy phát triển hai đường tải:
Đường tải	Mục đích
Full preload	Dùng cho dữ liệu cần sẵn sàng toàn bộ
Partial/lazy load	Dùng cho danh sách lớn, chỉ tải dữ liệu cần hiển thị

Với Form có hàng nghìn người, nên nghiên cứu DataGridView.VirtualMode hoặc cơ chế phân trang.

Đặc biệt, chỉ giải mã dữ liệu thực sự cần hiển thị. Không nên giải mã mọi cột chỉ vì câu lệnh SELECT * đã đọc toàn bộ chúng.

Tuy nhiên, phải kiểm tra các Form đang sử dụng DataTable trước khi thay đổi danh sách cột. Không được bỏ cột mà nghiệp vụ đang cần.
8. Parallel.For() – chưa có khả năng hủy tác vụ
P2 – Ổn định và phản hồi giao diện
Vị trí: dòng 189–202.

Hiện tại:
var tuyChon = new ParallelOptions
{
    MaxDegreeOfParallelism = soLuong > 0
        ? soLuong
        : Math.Max(1, Environment.ProcessorCount - 1)
};

Parallel.For(0, dong.Count, tuyChon, i =>
{
    // Giải mã dữ liệu.
});


Đây là cách xử lý song song phù hợp cho công việc CPU-bound.

Nhưng hiện chưa có CancellationToken.

Tình huống có thể gặp:
- Người dùng đăng xuất.
- Người dùng đổi chế độ CBCS/Tân binh/Học viên.
- Người dùng đóng Form.
- Một tác vụ preload cũ vẫn đang giải mã dữ liệu.
- Tác vụ mới bắt đầu trong khi tác vụ cũ chưa hoàn tất.
Module_DataCache đã có cơ chế phiên _phien để tránh lưu bảng cũ sau khi dữ liệu thay đổi. Đây là điểm tốt. Nhưng cơ chế phiên không tự động dừng công việc đang chạy.

Đề xuất:

Thêm CancellationToken vào các tầng xử lý:
public static DataTable Doc(
    SqliteConnection cn,
    string bang,
    IReadOnlyCollection<string> cotGiaiMa,
    Func<string, string> giaiMa,
    CancellationToken cancellationToken,
    int soLuong = 0)


Sau đó:
var tuyChon = new ParallelOptions
{
    MaxDegreeOfParallelism = soLuong,
    CancellationToken = cancellationToken
};


Đồng thời kiểm tra token trong vòng đọc SQLite và các bước sắp xếp dữ liệu.

Phải bảo đảm tác vụ bị hủy không ghi một bảng dữ liệu dở dang vào cache.
9. SELECT * – nên đánh giá lại
Vị trí: dòng 162–163.

Đọc tất cả cột không phải lúc nào cũng tối ưu.

Nếu một màn hình chỉ cần 12 cột, việc đọc 40 cột có thể tăng:
- Số byte đọc từ SQLite.
- Số đối tượng được tạo.
- Lượng dữ liệu giữ trong RAM.
- Thời gian chuyển đổi kiểu dữ liệu.
Đề xuất: cho phép người gọi truyền danh sách cột cần lấy, nhưng chỉ áp dụng sau khi rà soát các Form phụ thuộc vào DataTable đầy đủ.

Không nên thay SELECT * bằng danh sách cột cố định rồi làm mất các trường mà Form đang sử dụng.
10. Sắp xếp dữ liệu ở C# – cần benchmark với SQLite
Vị trí: dòng 204–211.

Hiện tại:
IEnumerable<object[]> thuTu =
    oStt < 0
        ? dong
        : dong.OrderBy(o => So(o, oStt))
              .ThenBy(o => So(o, oId));


Có thể cân nhắc đưa ORDER BY STT, ID vào SQLite, tận dụng chỉ mục phù hợp.

Nhưng không thể khẳng định SQLite sẽ nhanh hơn. Nếu chưa có index phù hợp, SQLite có thể phải sắp xếp bằng temporary B-tree.

Đề xuất thử nghiệm:
- Cách A: đọc rồi sắp xếp bằng LINQ hiện tại.
- Cách B: SQLite ORDER BY STT, ID.
- Đo trên 1.000, 5.000, 10.000 bản ghi.
- Kiểm tra thứ tự kết quả phải giống hệt nhau.
Chỉ chọn phương án nhanh hơn trong điều kiện thực tế.

III. Kỹ thuật C# 14 và .NET 10 đã có, chưa có và nên áp dụng
Phần này rất quan trọng: không nên nhầm tính năng ngôn ngữ mới với tối ưu hiệu năng.

Microsoft công bố .NET 10 có cải thiện JIT, inlining, devirtualization, stack allocation và nhiều tối ưu runtime. C# 14 là phiên bản ngôn ngữ tương ứng với .NET 10. 

Microsoft Learn+2

11. Bảng đối chiếu kỹ thuật
Kỹ thuật	Mã nguồn hiện tại	Đề xuất
Span<T> / ReadOnlySpan<T>	Đã áp dụng	Tiếp tục mở rộng ở v6
stackalloc	Đã áp dụng	Rà soát kích thước stack
ArrayPool<T>	Đã áp dụng	Kiểm soát giới hạn và xóa buffer
Convert.TryFromBase64Chars	Đã áp dụng	Bổ sung kiểm tra kích thước trước
Convert.TryToBase64Chars	Đã áp dụng	Tiếp tục dùng
RandomNumberGenerator.Fill	Đã áp dụng	Giữ nguyên
HMACSHA256.HashData	Đã áp dụng	Giữ nguyên
CryptographicOperations.ZeroMemory	Đã áp dụng	Mở rộng đúng vòng đời buffer
System.Threading.Lock	Đã áp dụng	Tiếp tục sử dụng
Parallel.For	Đã áp dụng	Bổ sung hủy tác vụ
C# 14 Span conversions	Chưa khai thác hết	Áp dụng khi giúp mã Span gọn và rõ hơn
C# 14 Extension members	Chưa cần	Không có lợi ích tốc độ rõ ràng
C# 14 field keyword	Chưa cần	Chỉ dùng khi viết property phù hợp
C# 14 null-conditional assignment	Chưa cần	Chủ yếu giảm cú pháp
C# 14 partial constructors/events	Chưa cần	Không phải tối ưu hiệu năng
.NET 10 JIT inlining	Runtime tự tối ưu	Không cần tự viết lại để ép JIT
.NET 10 devirtualization	Runtime tự tối ưu	Benchmark hot path
.NET 10 stack allocation	Runtime tự tối ưu	Tránh tạo cấu trúc dư thừa
.NET 10 AES KeyWrap with Padding	Không phù hợp	Không thay AES-GCM bằng KeyWrap

Lưu ý: Span, ArrayPool, AesGcm Span API và các API Base64 dạng Try đã có từ những phiên bản .NET trước. Không nên ghi nhận chúng là tính năng mới riêng của .NET 10.
12. C# 14: tính năng đáng chú ý nhất đối với dự án
C# 14 có hỗ trợ chuyển đổi Span tự nhiên hơn:
byte[] data = new byte[1024];

ReadOnlySpan<byte> readOnly = data;
Span<byte> writable = data;


Điều này giúp thiết kế API thao tác buffer thuận tiện hơn, nhưng bản thân phép chuyển đổi không tự làm chương trình nhanh gấp nhiều lần.

C# 14 cũng có Extension Members và field-backed properties. Đây là những tính năng tốt cho tổ chức mã nguồn, nhưng không nên đưa vào các module mật mã chỉ để làm mã trông hiện đại hơn. 

Microsoft Learn+1

13. .NET 10 JIT – đang được hưởng lợi mà không cần sửa từng hàm
Trong .csproj hiện có:
<TieredCompilation>true</TieredCompilation>
<TieredPGO>true</TieredPGO>


Và:
<PublishReadyToRun
    Condition="'$(RuntimeIdentifier)' != ''">
    true
</PublishReadyToRun>


Đây là hướng cấu hình tốt.

.NET 10 tự cải thiện khả năng inline, tối ưu vòng lặp và stack allocation. Vì vậy, không cần biến tất cả foreach thành for, hoặc thay toàn bộ LINQ bằng vòng lặp thủ công, nếu chưa có benchmark chứng minh lợi ích. 

Microsoft Learn

Một việc cần kiểm tra thêm là quy trình phát hành có thực sự publish với Runtime Identifier phù hợp hay không. Nếu không có RID, điều kiện PublishReadyToRun không được kích hoạt.

IV. Đánh giá riêng từng cơ chế mã hóa
Cơ chế	Đánh giá	Hướng xử lý
AES-GCM v5 dữ liệu ô	Tốt	Giữ, bổ sung giới hạn đầu vào
AES-GCM v6 CSDL1	Tốt	Tối ưu buffer và AAD
AES-CBC v1/v2	Di sản	Giữ đọc dữ liệu cũ
AES-GCM v4 nhật ký	Tốt	Giữ bộ giải mã
AES-CTR + HMAC nhật ký v5	Cần kiểm toán	Kiểm tra thiết kế, dọn buffer, đánh giá rò rỉ tính bằng nhau
Mã hóa CSDL theo khối	Có tối ưu	Kiểm tra giới hạn khối và phục hồi lỗi
Quản lý khóa	Có thể cải thiện	Tập trung vòng đời khóa

Một lưu ý quan trọng: AES-CTR + HMAC nhật ký v5 hiện là thiết kế xác định, tức cùng plaintext có thể tạo cùng ciphertext. Điều này giúp cache và truy vấn nhanh hơn, nhưng làm lộ thông tin về sự trùng lặp. Không nên gọi nó là chuẩn AES-SIV nếu chưa chứng minh tương đương với một construction đã được chuẩn hóa.

Tôi không đề xuất xóa định dạng này ngay. Cần kiểm toán độc lập trước khi quyết định giữ làm định dạng ghi mới hay chuyển sang AES-GCM.

V. Thứ tự sửa tôi đề nghị
Đây là thứ tự tôi khuyến nghị để bạn và Claude Code đối chiếu, không nên sửa đồng loạt.
Danh sách công việc ưu tiên
Có thể dùng trực tiếp làm checklist kiểm tra mã nguồn
Tiến độ đối chiếu
0/11



[ ] 
GiaiMaV6
P1

Kiểm tra giới hạn Base64 trước khi cấp phát; bỏ Substring và FromBase64String.


[ ] 
GiaiMaV5
P1

Bổ sung giới hạn kích thước dữ liệu và kiểm soát buffer.


[ ] 
MaHoaNhatKyV5 / GiaiMaNhatKyV5
P1

Dọn plaintext, MAC và buffer trong finally ở mọi đường thoát.


[ ] 
Cache giải mã
P1

Đổi từ giới hạn số phần tử đơn thuần sang ngân sách RAM ước tính.


[ ] 
Module_DataLoader
P1

Bổ sung CancellationToken và tránh tác vụ preload cũ chạy dai dẳng.


[ ] 
MaHoaV6
P2

Giảm cấp phát mảng và tái sử dụng AAD cố định.


[ ] 
Module_NapDanhSach.Doc
P2

Đánh giá tải một phần, tránh giữ đồng thời nhiều bản dữ liệu lớn.


[ ] 
Module_NapDanhSach.Doc
P2

Benchmark ORDER BY ở SQLite so với LINQ.


[ ] 
Module_DataCache
P2

Kiểm tra mọi nơi có sửa DataTable trả về từ cache chỉ đọc.


[ ] 
Cấu hình Publish
P3

Xác minh ReadyToRun thực sự bật trong bản phát hành.


[ ] 
Benchmark
P3

Đo 1/2/4 luồng, cache nóng/lạnh, 1.000/5.000/10.000 người.



VI. Các tệp nguồn để bạn kiểm tra trực tiếp
Tôi khuyến nghị mở đúng các vùng mã sau:

1. Module_BaoMatAES.cs – mã hóa và giải mã AES
- Dòng 395–459: cache và giải mã.
- Dòng 535–632: AES-GCM v5.
- Dòng 633–735: AES-GCM v6.
- Dòng 1266–1407: mã hóa nhật ký.
2. Module_DataLoader.cs – tải dữ liệu và cache
- Dòng 13–80: preload.
- Dòng 83–130: DataCache.
- Dòng 141–219: đọc và giải mã danh sách.
3. Module_DanduongGPS.cs – quản lý khóa

4. PhanMemThiDua2026.csproj – cấu hình .NET 10

Các dòng tham chiếu ở trên dựa trên nội dung mã nguồn đã đọc; số dòng có thể thay đổi khi có commit mới.

Kết luận của tôi
Nếu mục tiêu là tăng tốc rõ rệt, tôi sẽ không ưu tiên viết lại AES-GCM. Cơ chế v5 hiện đã tận dụng khá tốt Span, stackalloc, ArrayPool, nonce pool và AES-GCM.

Tôi sẽ tập trung theo thứ tự:
1. Sửa giới hạn đầu vào và cấp phát trong GiaiMaV5/GiaiMaV6.
2. Sửa vòng đời buffer plaintext của nhật ký v5.
3. Tối ưu cache giải mã theo RAM.
4. Bổ sung hủy tác vụ và cải thiện DataLoader.
5. Tối ưu cách hiển thị dữ liệu lớn thay vì giải mã toàn bộ trước khi mở Form.
Đặc biệt, không được thay đổi AAD, khóa dẫn xuất, nonce, tag hoặc cấu trúc bản mã trong đợt tối ưu này. Mỗi thay đổi cần có kiểm thử đọc dữ liệu cũ, ghi dữ liệu mới, sai khóa, sai tag, dữ liệu hỏng và khôi phục sau khi chương trình bị dừng.

Tôi chưa sửa hoặc commit bất kỳ tệp nào trên GitHub. Đây là danh sách phát hiện và đề xuất để bạn kiểm tra, lựa chọn và triển khai có kiểm soát.
Tôi cho rằng đây là một trong những phần cần kiểm toán kỹ nhất của PhanMemThiDua2026. Bởi vì cơ chế mã hóa/giải mã ảnh hưởng đồng thời đến **tốc độ, RAM, độ an toàn dữ liệu, khả năng khôi phục và độ ổn định khi chạy nhiều năm**.

Tôi sẽ không đề xuất thay AES bằng thuật toán khác chỉ vì thuật toán đó mới hơn trong .NET 10.

**Nguyên tắc quan trọng:** .NET 10 không tự động làm cho AES nhanh hơn 10 lần. Lợi ích lớn hơn thường đến từ cách tổ chức giải mã, tái sử dụng dữ liệu, giảm cấp phát bộ nhớ, tránh đọc CSDL lặp lại và không giải mã cùng một dữ liệu nhiều lần.

## **1. Đánh giá cơ chế hiện tại trong mã nguồn**

Tôi đã kiểm tra trực tiếp `Module_BaoMatAES.cs` (1.412 dòng), `Module_DanduongGPS.cs` và các phần quản lý bộ nhớ liên quan trên GitHub.

**Đánh giá tổng thể**

Cấu trúc mã hóa hiện tại

Khá tốt

Hiệu năng giải mã

Đã tối ưu nhiều

Bảo vệ tính toàn vẹn

Tốt ở định dạng mới

Quản lý khóa trong RAM

Cần cải thiện

Tối ưu giải mã hàng loạt

Cần kiểm toán thêm

Khả năng tương thích dữ liệu cũ

Có cơ chế chuyển đổi

**Kết luận:** Không nên viết lại toàn bộ Module_BaoMatAES. Nền tảng hiện tại có nhiều kỹ thuật tốt. Nên giữ kiến trúc đa phiên bản, tập trung xử lý những điểm có nguy cơ gây chậm, tăng RAM hoặc ảnh hưởng an toàn dữ liệu.

### **1.1. Hiện tại đang sử dụng nhiều định dạng mã hóa**

Đây là điểm đáng chú ý: dự án không sử dụng một cơ chế AES duy nhất.

| Định dạng | Thuật toán     | Vai trò                                |
| --------- | -------------- | -------------------------------------- |
| v1/v2     | AES-CBC        | Tương thích dữ liệu cũ                 |
| v5        | AES-256-GCM    | Dữ liệu nghiệp vụ                      |
| v6        | AES-256-GCM    | Tài khoản, mật khẩu, Token trong CSDL1 |
| AES:v2    | AES-CBC        | Nhật ký cũ                             |
| AES:v4    | AES-GCM        | Nhật ký                                |
| AES:v5    | AES-CTR + HMAC | Nhật ký mới                            |
| v3        | AES-CBC + HMAC | Bảo vệ dữ liệu Excel                   |

Điểm tốt là đã có phân chia mục đích sử dụng và giữ khả năng đọc dữ liệu cũ.

Tôi không đề xuất gộp tất cả về một định dạng vì như vậy có thể phá khả năng khôi phục dữ liệu và tương thích các bản phát hành trước.

### **1.2. AES-GCM v5: Đây là nền tảng nên giữ**

Mã nguồn hiện tại có:

- Khóa AES-256.
- Nonce 12 byte.
- Authentication Tag 16 byte.
- AAD phân biệt mục đích sử dụng.
- Sinh nonce bằng bộ sinh số ngẫu nhiên mật mã.
- Tái sử dụng đối tượng `AesGcm` theo luồng.
- Dùng `Span<byte>`, `stackalloc`, `ArrayPool<byte>`.

Đây là thiết kế hợp lý.

Đặc biệt, cơ chế `DongCoV5` lấy 64 nonce từ một lần sinh số ngẫu nhiên rồi cấp từng nonce cho các lần mã hóa.

Điều này giảm chi phí gọi bộ sinh số ngẫu nhiên khi mã hóa nhiều ô.



Nên giữ

&#x20;AES-GCM, 12-byte nonce và 16-byte tag.



Một điều kiện bắt buộc: không được sử dụng lại nonce với cùng khóa. Microsoft cũng nhấn mạnh yêu cầu này đối với AES-GCM.&#x20;

[image](https://www.google.com/s2/favicons?domain=https://learn.microsoft.com\&sz=32)

Microsoft Learn+1



### **1.3. AES-GCM v6: Bảo vệ CSDL1 tốt hơn**

Tôi đánh giá cao việc tách riêng khóa phụ cho CSDL1.

Đặc biệt:

- AAD gắn với bảng và cột.
- Sao chép bản mã từ cột này sang cột khác sẽ không giải mã được.
- Có đệm dữ liệu theo khối 32 byte.
- Không đưa bản rõ vào cache giải mã dùng chung.
- Có cơ chế nâng cấp dữ liệu cũ trong transaction.

Đây là những quyết định có giá trị về bảo mật.

Tuy nhiên, v6 đang tạo `AesGcm` mới cho từng lần mã hóa/giải mã, đồng thời cấp phát các mảng `byte[]` mới.

Vì CSDL1 thường chỉ có ít trường dữ liệu nên hiện tại chưa phải nút thắt lớn.

**Đề xuất:** giữ nguyên v6 trước mắt. Nếu benchmark cho thấy thao tác đăng nhập hoặc chuyển đổi dữ liệu bị ảnh hưởng, mới tối ưu cấp phát và vòng đời đối tượng mã hóa.

Không nên đưa mật khẩu vào cache chỉ để tăng tốc.

### **1.4. AES-CBC v2: Không nên tiếp tục sử dụng để ghi mới**

Đây là điểm cần phân biệt rõ.

AES-CBC không có xác thực toàn vẹn tích hợp. Nếu bản mã bị sửa, chương trình không thể xác nhận chắc chắn dữ liệu còn nguyên vẹn.

Dự án đã làm đúng một việc quan trọng: mặc định chuyển sang ghi v5, chỉ giữ v2 cho tương thích.

Tôi đề nghị:

- Giữ khả năng đọc v1/v2.
- Không ghi v2 ở các bản phát hành thông thường.
- Chỉ bật chế độ ghi v2 khi có nhu cầu tương thích bản cũ đã được xác định.
- Khi gặp bản mã cũ lỗi, không tự động ghi đè bằng chuỗi rỗng.
- Kiểm tra bản mã trước khi nâng cấp hàng loạt.

Không được xóa cơ chế đọc dữ liệu cũ vì nó có thể làm mất khả năng phục hồi những CSDL đã tồn tại nhiều năm.

## **2. Những điểm tôi phát hiện cần ưu tiên sửa**

Đây là phần quan trọng hơn việc thay đổi thuật toán.

### **P0 – Kiểm soát khóa mã hóa trong RAM**

Trong `Module_DanduongGPS.cs`, bốn trường khóa đang được khai báo dạng:

```
public static volatile string ToiCanChuIVMeoCam1_KeyMaHoa;
public static volatile string ToiCanChuIVMeoCam2_KeyMaHoa;
public static volatile string ToiYeuMeoCam1_KeyMaHoa;
public static volatile string ToiYeuMeoCam2_KeyMaHoa;
```

Việc sử dụng `volatile` giải quyết một phần vấn đề nhìn thấy dữ liệu giữa các luồng, nhưng không làm cho khóa trở thành bất biến.

Ngoài ra, các khóa sau khi giải mã cũng được giữ trong những biến chuỗi tĩnh.

Vấn đề:

- Những thành phần khác có thể thay đổi các trường khóa.
- Nhiều bản sao chuỗi nhạy cảm có thể tồn tại trong RAM.
- Không thể chủ động xóa nội dung của đối tượng `string`.
- Việc thay đổi khóa trong lúc ứng dụng đang hoạt động cần được kiểm soát chặt.

**Phương án:** xây dựng một đối tượng quản lý khóa bất biến, chỉ khởi tạo sau khi xác thực tệp khóa thành công.

Đối tượng này nên:

1. Quản lý vòng đời khóa.
2. Không cho module khác ghi trực tiếp.
3. Chỉ cấp quyền sử dụng khóa thông qua các phương thức nội bộ.
4. Có khả năng xóa mảng byte nhạy cảm khi kết thúc phiên.
5. Đảm bảo các luồng không nhìn thấy trạng thái nạp khóa dở dang.

Không thay đổi giá trị khóa gốc hoặc cách suy ra khóa hiện tại khi chưa có kế hoạch tương thích dữ liệu.

### **P1 – Bộ nhớ đệm giải mã: Có thể ảnh hưởng đáng kể đến độ mượt**

Trong mã nguồn:

```
private const int MAX_CACHE_SIZE = 300000;
private const int CACHE_DON_MOI_LAN = 2000;
```

Dự án có `ConcurrentDictionary` để lưu kết quả giải mã.

Đây là một trong những tối ưu quan trọng nhất hiện nay.

Ví dụ:

- Lần đầu mở danh sách: phải giải mã dữ liệu.
- Chuyển sang trang khác rồi quay lại: nếu cache còn dữ liệu thì không cần giải mã lần nữa.
- Mở lại một bảng có nhiều dữ liệu trùng bản mã: giảm đáng kể số lần thực hiện AES.

Tuy nhiên, tôi thấy có ba vấn đề cần giải quyết.

**Vấn đề thứ nhất: giới hạn theo số lượng, không theo dung lượng thực tế.**

300.000 mục không đồng nghĩa với một mức RAM cố định. Mỗi mục có chuỗi khóa, chuỗi kết quả và chi phí cấu trúc dictionary.

**Vấn đề thứ hai: cache chứa dữ liệu đã giải mã.**

Đây là dữ liệu nhạy cảm, nhất là họ tên, đơn vị, thông tin cá nhân.

**Vấn đề thứ ba: chưa có cơ chế giới hạn RAM theo tình trạng máy.**

Máy 8 GB RAM và máy 32 GB RAM không nhất thiết nên dùng cùng một ngân sách cache.

Tôi đề xuất:

| Hạng mục             | Hướng xử lý                         |
| -------------------- | ----------------------------------- |
| Cache                | Giữ nguyên cơ chế                   |
| Dung lượng           | Chuyển sang giới hạn theo byte      |
| Máy RAM thấp         | Tự giảm ngân sách                   |
| Máy RAM cao          | Cho phép cache lớn hơn có kiểm soát |
| Đăng xuất            | Xóa dữ liệu nhạy cảm không còn cần  |
| Khôi phục CSDL       | Xóa cache cũ                        |
| Đổi khóa             | Vô hiệu hóa toàn bộ cache liên quan |
| Dữ liệu quét một lần | Tiếp tục dùng `GiaiMaKhongLuuDem()` |

Không nên xóa cache liên tục. Làm như vậy sẽ khiến người dùng phải giải mã lại và phần mềm có thể chậm hơn.

### **P1 – AES nhật ký v5: Cần kiểm toán mật mã độc lập**

Đây là điểm tôi đặc biệt muốn bạn chú ý.

Mã nguồn hiện sử dụng một cơ chế tự xây dựng:

- HMAC-SHA256 để tạo giá trị tổng hợp.
- Cắt còn 12 byte.
- Dùng giá trị này làm IV.
- AES-CTR để mã hóa.
- So sánh HMAC để xác thực.

Mục tiêu là mã hóa xác định: cùng một nội dung thì tạo cùng bản mã, giúp cache nhật ký hiệu quả hơn.

Ý tưởng này có lợi về hiệu suất, nhưng có hai đánh đổi:

1. Người có bản sao CSDL có thể nhận ra các nội dung giống nhau thông qua bản mã giống nhau.
2. Đây là cấu trúc mật mã tự xây dựng, không phải API AEAD chuẩn có sẵn của .NET.

Tôi không kết luận thuật toán này đã bị phá vỡ. Tuy nhiên, không nên mặc định một cấu trúc AES-CTR + HMAC tự triển khai an toàn chỉ vì từng phép toán thành phần đều là thuật toán chuẩn.

Đề xuất của tôi:

- Tạm giữ khả năng đọc `AES:v5`.
- Chưa tự động chuyển đổi dữ liệu nhật ký.
- Kiểm toán độc lập cấu trúc MAC, CTR, giới hạn bộ đếm, xử lý lỗi và xóa bộ nhớ.
- Nếu không chứng minh được mức an toàn cần thiết, chuyển sang AES-GCM chuẩn cho dữ liệu ghi mới.
- Chấp nhận đánh đổi một phần khả năng cache nếu cần thiết để có thiết kế mật mã dễ kiểm chứng hơn.

Đặc biệt, hai hàm `MaHoaNhatKyV5()` và `GiaiMaNhatKyV5()` hiện chưa bảo đảm xóa vùng đệm bản rõ trong mọi nhánh ngoại lệ. Nên chuyển thao tác xóa buffer vào `finally`.

Đây là một sửa đổi đáng ưu tiên.

### **P1 – Giới hạn kích thước đầu vào khi giải mã v6**

Trong `GiaiMaV6()`, chương trình đang:

```
byte[] goi = Convert.FromBase64String(
    s.Substring(PREFIX_V6.Length));
```

Sau đó mới kiểm tra độ dài dữ liệu.

Với CSDL bình thường, điều này không gây vấn đề đáng kể. Nhưng nếu một ô dữ liệu bị hỏng hoặc chứa chuỗi bất thường rất dài, chương trình có thể cấp phát bộ nhớ lớn trước khi từ chối dữ liệu.

Nên:

1. Kiểm tra độ dài chuỗi trước.
2. Xác định giới hạn dữ liệu hợp lệ.
3. Dùng `Convert.TryFromBase64String` hoặc API Span tương ứng.
4. Dùng `ArrayPool<byte>` khi kích thước phù hợp.
5. Luôn xóa buffer chứa bản rõ.

Không được áp giới hạn quá thấp khiến mất khả năng đọc những bản mã hợp lệ đã được tạo từ trước.

### **P1 – Phân biệt giải mã thất bại và dữ liệu rỗng**

Hiện tại nhiều hàm giải mã trả `string.Empty` khi lỗi.

Đây là cách giúp ứng dụng không bị văng lỗi khi đọc dữ liệu, nhưng có một nguy cơ:

- Ô thực sự rỗng.
- Ô có dữ liệu nhưng sai khóa.
- Ô bị hỏng.
- Ô dùng định dạng chưa được nhận diện.

Có thể bị hiểu giống nhau.

Dự án đã có `LaOHong()` và `LaChuoiMa()`. Đây là nền tảng tốt, nhưng cần tiếp tục kiểm tra các điểm ghi dữ liệu, đồng bộ và xóa dữ liệu.

Tôi đã tìm thấy các vị trí gọi `MaHoa_CSDL1()` trong đăng ký tài khoản và thiết lập đăng nhập. Một số vị trí đã kiểm tra kết quả mã hóa rỗng trước khi ghi. Đây là cách làm đúng.

Đề xuất dài hạn: bổ sung kết quả giải mã có trạng thái rõ ràng, chẳng hạn:

```
enum TrangThaiGiaiMa
{
    ThanhCong,
    DuLieuTrong,
    DuLieuCuChuaMaHoa,
    BanMaHong,
    SaiKhoa,
    KhongHoTroDinhDang
}
```

Không cần sửa tất cả các Form ngay lập tức. Có thể bổ sung lớp tương thích để từng module chuyển đổi dần.

## **3. Tối ưu tốc độ giải mã trên .NET 10**

Đây mới là phần có khả năng cải thiện đáng kể trải nghiệm.

Tôi chia thành ba lớp.

**Lớp 1 – Tối ưu thuật toán và cấp phát**

Đang triển khai tốt

- Span và stackalloc.
- ArrayPool.
- AES-GCM.
- Tái sử dụng đối tượng mật mã.
- SHA256.HashData và HMACSHA256.HashData.

**Hướng tiếp theo:** giảm bản sao chuỗi và mảng byte, kiểm soát buffer trong mọi nhánh lỗi.

**Lớp 2 – Tối ưu luồng xử lý**

Cần benchmark

- Giải mã song song.
- Giới hạn số luồng.
- Không chiếm CPU của giao diện.
- Tránh nhiều tác vụ giải mã cùng một bản mã.
- Không giải mã trước những cột không cần hiển thị.

  **Lớp 3 – Tối ưu kiến trúc dữ liệu**

Tiềm năng lớn

- Cache theo phiên.
- Chỉ giải mã khi cần.
- Giữ dữ liệu đã giải mã trong phạm vi Form cần dùng.
- Không nạp toàn bộ dữ liệu của các Form chưa mở.
- Tách đọc SQLite khỏi xử lý và hiển thị.

### **Một ví dụ cụ thể: Module_DataLoader.cs**

Tôi đã kiểm tra phần nạp danh sách.

Hiện tại:

```
Parallel.For(
    0,
    dong.Count,
    tuyChon,
    i =>
    {
        // Giải mã các cột
    });
```

Đồng thời giới hạn số luồng bằng:

```
Math.Max(1, Environment.ProcessorCount / 2)
```

Đây là quyết định hợp lý khi đăng nhập, vì tránh sử dụng toàn bộ CPU.

Nhưng chưa chắc đó là cấu hình nhanh nhất cho mọi máy.

Tôi đề nghị benchmark ba phương án:

| Cấu hình | Mục tiêu                           |
| -------- | ---------------------------------- |
| 1 luồng  | Máy yếu, ít nhân                   |
| 2 luồng  | Máy cơ quan phổ thông              |
| 4 luồng  | Máy mạnh                           |
| Tự động  | Chọn theo số nhân và lượng dữ liệu |

Không nên mặc định càng nhiều luồng càng nhanh. AES-GCM vốn đã được tối ưu ở tầng thư viện mật mã và phần cứng. Quá nhiều luồng có thể làm tăng tranh chấp cache, CPU và RAM.

Mục tiêu là Form vẫn phản hồi tốt trong lúc giải mã 10.000 người.

## **4. Những kỹ thuật .NET 10 nên áp dụng thêm**

Tôi không muốn thêm kỹ thuật chỉ để làm mã nguồn trông hiện đại. Đây là những kỹ thuật có lợi ích thực tế đối với dự án.

| Kỹ thuật                             | Vị trí áp dụng                              | Ưu tiên                 |
| ------------------------------------ | ------------------------------------------- | ----------------------- |
| `ReadOnlySpan<byte>`                 | Đọc bản mã                                  | Cao                     |
| `MemoryPool<byte>`                   | Xử lý dữ liệu lớn, tồn tại qua nhiều tác vụ | Trung bình              |
| `ArrayPool<byte>`                    | Mã hóa/giải mã hàng loạt                    | Đã có, cần hoàn thiện   |
| `AesGcm` Span API                    | v5, nhật ký                                 | Đã có, tiếp tục sử dụng |
| `CryptographicOperations.ZeroMemory` | Quản lý khóa và buffer                      | Cao                     |
| `Parallel.ForEachAsync`              | Công việc bất đồng bộ theo lô               | Cần đánh giá            |
| `Channel<T>`                         | Pipeline nạp dữ liệu nếu có lợi             | Thấp                    |
| `FrozenDictionary`                   | Bảng tra cứu khóa cố định                   | Thấp                    |
| `GC.GetGCMemoryInfo()`               | Điều chỉnh cache                            | Trung bình              |
| `CancellationToken`                  | Hủy tác vụ giải mã khi đóng Form            | Cao                     |

Microsoft xác nhận các API mã hóa một lần và API Span có thể giảm cấp phát, trong khi AES-GCM có API hỗ trợ trực tiếp các vùng nhớ Span.&#x20;

[image](https://www.google.com/s2/favicons?domain=https://learn.microsoft.com\&sz=32)

Microsoft Learn+2



Một điểm nữa: không nên đổi PBKDF2 2.000 vòng trong định dạng v3 một cách đơn giản. Đây là tham số nằm trong định dạng dữ liệu cũ. Muốn tăng độ mạnh phải có định dạng mới, phiên bản mới và quy trình chuyển đổi có kiểm chứng.

## **5. Tôi đề xuất kiến trúc mã hóa/giải mã sau tối ưu**

**Tệp khóa thiết bị**

DPAPI / xác thực / nạp khóa

**Bộ quản lý khóa**

Khóa bất biến – kiểm soát vòng đời – phân tách mục đích

**Module_BaoMatAES**

**AES-GCM**

Dữ liệu nghiệp vụ mới

**AES-GCM v6**

Thông tin tài khoản

**Legacy Reader**

v1/v2/v3/v4

**Cache có giới hạn**

Theo byte và phiên

**DataLoader / SQLite / WinForms**

Đọc theo lô – giải mã nền – cập nhật giao diện an toàn

Kiến trúc này không yêu cầu đổi tên bảng, cột hay cấu trúc CSDL hiện tại.

## **6. Kế hoạch kiểm thử để chứng minh tốc độ và độ an toàn**

Tôi đề nghị tạo benchmark riêng cho `Module_BaoMatAES`, không đo chung với thời gian mở Form vì sẽ khó xác định chính xác nguyên nhân.

Bộ kiểm thử đề xuất

| Bài kiểm tra         | Nội dung                                               |
| -------------------- | ------------------------------------------------------ |
| AES v5               | Mã hóa 100.000 chuỗi                                   |
| AES v5               | Giải mã 100.000 chuỗi                                  |
| Cache nóng           | Giải mã 100.000 bản mã đã có cache                     |
| Cache lạnh           | Giải mã 100.000 bản mã chưa có cache                   |
| Song song            | 1, 2, 4 luồng                                          |
| CSDL1 v6             | Đọc/ghi tài khoản                                      |
| Nhật ký              | Đọc 100.000 bản ghi                                    |
| RAM                  | Đo trước, trong và sau khi giải mã                     |
| Khả năng chịu lỗi    | Bản mã sai, sai Tag, thiếu khóa, mất điện khi nâng cấp |
| Khả năng tương thích | Dữ liệu từ các phiên bản cũ                            |

**Các cấu hình máy cần kiểm tra:**

- 2 nhân, 4 GB RAM.
- 4 nhân, 8 GB RAM.
- 6 nhân, 16 GB RAM.
- 8 nhân trở lên, 32 GB RAM.

Đặc biệt, phải kiểm tra khi chạy đồng thời Excel, phần mềm diệt virus và phần mềm thi đua.

Các phép đo cần ghi:

- Thời gian trung vị và P95.
- MB RAM sử dụng.
- Allocation MB/s.
- Gen 0/1/2 GC.
- CPU tổng thể.
- Thời gian UI bị chặn.

Không chỉ đo một lần rồi kết luận.

## **7. Thứ tự sửa đổi tôi khuyến nghị**

| Thứ tự | Công việc                                        | Mục tiêu                  |
| ------ | ------------------------------------------------ | ------------------------- |
| 1      | Sửa xóa buffer trong AES nhật ký v5              | An toàn RAM               |
| 2      | Kiểm toán cấu trúc AES-CTR + HMAC                | An toàn mật mã            |
| 3      | Kiểm soát vòng đời khóa                          | An toàn                   |
| 4      | Giới hạn cache theo byte                         | RAM                       |
| 5      | Giới hạn đầu vào v6                              | Chống cấp phát bất thường |
| 6      | Tối ưu DataLoader                                | Tốc độ                    |
| 7      | Benchmark số luồng                               | Độ mượt                   |
| 8      | Kiểm tra tất cả điểm ghi dữ liệu khi giải mã lỗi | Chống mất dữ liệu         |
| 9      | Kiểm thử tương thích và khôi phục                | Ổn định                   |

**Tài liệu và mã nguồn đối chiếu:**

- [Module_BaoMatAES.cs](https://github.com/BichKhueK02/PhanMemThiDua2026/blob/master/Module_BaoMatAES.cs?utm_source=chatgpt.com)
- [Module_DanduongGPS.cs](https://github.com/BichKhueK02/PhanMemThiDua2026/blob/master/Module_DanduongGPS.cs?utm_source=chatgpt.com)
- [Module_DataLoader.cs](https://github.com/BichKhueK02/PhanMemThiDua2026/blob/master/Module_DataLoader.cs?utm_source=chatgpt.com)
- [Microsoft – Cryptography in .NET](https://learn.microsoft.com/en-us/dotnet/standard/security/cross-platform-cryptography?utm_source=chatgpt.com)

## **Kết luận của tôi**

Tôi đánh giá cơ chế mã hóa/giải mã hiện tại đã có nền tảng tốt, đặc biệt là AES-GCM v5/v6, cache, Span, ArrayPool và giải mã song song.

Nhưng có ba việc tôi muốn làm trước tiên:

1. Hoàn thiện quản lý khóa và bộ nhớ nhạy cảm.
2. Kiểm toán AES nhật ký v5 vì đây là thuật toán tự xây dựng.
3. Tối ưu cache và DataLoader để tăng tốc thực tế.

**Tôi không khuyến nghị thay toàn bộ thuật toán AES, không mã hóa lại toàn bộ bốn CSDL và không thay đổi định dạng dữ liệu hàng loạt lúc này.**

Mục tiêu cuối cùng là giải mã nhanh hơn nhưng không đánh đổi độ an toàn, không làm tăng RAM vô tội vạ và tuyệt đối không khiến dữ liệu cũ mất khả năng khôi phục.

Một bước tiếp theo rất đáng làm là kiểm toán riêng toàn bộ luồng `Module_BaoMatAES → Module_DataLoader → Form2_2/Form2_3`, từ lúc đọc SQLite đến lúc dữ liệu xuất hiện trên màn hình, để tìm chính xác những lần giải mã thừa và những điểm đang khiến giao diện phải chờ.