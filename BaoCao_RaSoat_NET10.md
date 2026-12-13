Đối chiếu BaoCao_RaSoat_NET10.md và AI.txt với mã nguồn (commit 537179e, 13-12-2026)

Bản vá: ban-va/0001-toi-uu-net10.patch (áp trên 537179e bằng git am), hoặc chép đè các tệp trong ban-va/tep-thay-the/. Chưa build: máy rà không có .NET SDK; cài SDK và tải gói NuGet cần bạn đồng ý. Mọi chỗ sửa đã đọc lại từng dòng, nhưng vẫn cần build một lần trên máy bạn.

1. Bạn đã tự sửa (có trong 537179e), mình kiểm lại thấy đúng
Module_BaoMatAES.LaySignatureHeThong dùng MoKetNoiDoc (bỏ chuỗi ghép tay, Pooling=True).
Module_NhatKy: MoKetNoiGhi() đặt lại synchronous=NORMAL mỗi kết nối, chỉ khi tệp ở WAL. Tốt hơn đề xuất gốc của mình.
Program.cs bỏ SetHighDpiMode thừa; .csproj bỏ <None Include="Module_BaoMatAES.cs"/>; Microsoft.Data.Sqlite 10.0.16.
2. Mình vừa sửa trong bản vá
Tệp	Sửa gì	Vì sao
Form4_3_KhenThuong_TapThe.cs, Form4_5_KhenThuong_TapTheNamCu.cs	thêm DoiFontNoiDung(): gán font mới rồi giải phóng font cũ ở 3 chỗ phóng/thu chữ và nạp cỡ chữ đã lưu	mỗi lần bấm phóng/thu chữ trước đây rò 1 handle GDI (Windows giới hạn 10.000 handle/tiến trình)
Module_GiaoDien_2_8_PhanLoai_PhanTichQuanSo.cs	DinhThanhTrangThai: dùng chung 1 Font cho thanh trạng thái	trước đây mỗi lần định dạng form tạo 1 Font cho từng mục, không bao giờ giải phóng
PhanMemThiDua2026.csproj	BCrypt.Net-Next 4.2.0 → 4.2.1	bản vá cùng dòng
Tests/...Tests.csproj	Microsoft.NET.Test.Sdk 17.12.0 → 18.13.0; xunit.runner.visualstudio 2.8.2 → 3.1.5	gói thời .NET 8; runner 3.1.5 vẫn chạy với xunit 2.9.3

Logic nghiệp vụ, tên hàm, tên biến không đổi.

3. Mục trong AI.txt: đúng hay sai
Nhận xét AI.txt	Kết luận	Xử lý
Debug trong .sln trỏ sang Release	Đúng một phần: dự án chính và PdfiumViewer (Debug|Any CPU → Release); dự án Tests thì đúng Debug	Chưa sửa: có thể bạn cố ý chạy Release khi bấm F5. Bạn xác nhận thì mình sửa
Test Excel thiếu mẫu vẫn "xanh" (XuatCapPhatCSTDTests)	Đúng	Chưa sửa: đổi thành báo lỗi có thể làm CI đỏ nếu máy CI không có mẫu
BatBoDo = true, canh gác 20 ms chạy thường trực	Sai một nửa: chỉ chạy trong phiên đo có giới hạn (90 s lúc khởi động, 3 s khi chuyển trang, 5–10 s vài chỗ), không thường trực	Không sửa. Nhật ký hieunang-*.log của nó chính là dữ liệu tốt nhất để tìm chỗ chậm thật
Task.WaitAll trước Application.Run chặn khởi động	Có thật nhưng cố ý: 3 việc chạy song song với lúc dựng form đăng nhập, chờ để form không nháy màu. AI cũng khuyên không xóa	Không sửa khi chưa có số đo
Băm SHA-256 manifest đồng bộ lúc khởi động	Đúng là đồng bộ, và bắt buộc trước khi mở CSDL. Băm song song 5 tệp có thể chậm hơn trên ổ HDD	Không sửa khi chưa đo trên máy HDD
Form3_2 gọi GC.Collect() khi xóa tệp lỗi	Có, nhưng chỉ ở nhánh dự phòng hiếm (xóa tệp lỗi lần 1), đã ClearAllPools() trước	Không sửa, ảnh hưởng không đáng kể
Kho giao diện gọi CreateControl(bool) qua reflection	Đúng, là API nội bộ của WinForms	Không sửa: đang chạy được trên .NET 10; thay bằng cách khác có thể đổi hành vi nạp trang
Đã bỏ chép *_cor3.dll, chỉ còn tên trong danh sách trắng	Đúng	Giữ (phục vụ máy nâng cấp từ bản cũ)
ReadyToRun chỉ bật khi publish có RID	Đúng (trùng mục B5 của báo cáo)	Chưa sửa: đổi .csproj làm đổi thư mục bin, ảnh hưởng LaMoiTruongPhatTrien và test
PdfiumViewer tắt analyzer	Đúng, cố ý cho mã thư viện cũ	Không sửa
Native AOT/Trimming không nên bật	Đúng	Không làm
4. Mình tự đính chính báo cáo trước
A3 (field khóa public static): nói quá. Chỉ chính phần mềm và dự án Tests ghi vào; đổi sang property không tăng an toàn thật. Bỏ.
C9 (reader["Cot"] ở Module_XuatTongHop:345): bảng chỉ huy rất ít dòng, lợi ích không đáng kể. Bỏ.
C6 (InvokeAsync Form3_9): đúng nhưng không giúp tốc độ; chưa build được để chắc không vướng cảnh báo API thử nghiệm. Hoãn.
B6 (Form.ScreenCaptureMode): chưa kiểm được tên kiểu enum trên tài liệu API; sẽ thêm khi build được.
5. Về "nhanh gấp 10 lần"

Bản vá này sửa độ ổn định (rò handle GDI khi dùng lâu), không phải tăng tốc gấp 10. Mã hiện tại đã có hầu hết kỹ thuật tăng tốc chính (ReadyToRun, Multicore JIT, kho giao diện dựng sẵn, bộ nhớ đệm, ghi nền). Muốn nhanh hơn rõ rệt phải biết chính xác bước nào chậm trên máy cơ quan. Phần mềm đã tự ghi số đo đó vào Database\NhatKyNhaPhatTrien\hieunang-*.log. Có vài tệp log từ máy chậm, mình sửa đúng chỗ và báo số trước/sau.


Nhận xét 2

From 0bb31b531f4290034860382dd368c85aa0d4523f Mon Sep 17 00:00:00 2001
From: Claude <noreply@anthropic.com>
Date: Sun, 13 Dec 2026 15:17:56 +0000
Subject: [PATCH] =?UTF-8?q?S=E1=BB=ADa=20r=C3=B2=20Font=20GDI=20(Form4=5F3?=
 =?UTF-8?q?,=20Form4=5F5,=20thanh=20tr=E1=BA=A1ng=20th=C3=A1i=202=5F8);=20?=
 =?UTF-8?q?n=C3=A2ng=20BCrypt=204.2.1=20v=C3=A0=20g=C3=B3i=20ki=E1=BB=83m?=
 =?UTF-8?q?=20th=E1=BB=AD?=
MIME-Version: 1.0
Content-Type: text/plain; charset=UTF-8
Content-Transfer-Encoding: 8bit

Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
---
 Form4_3_KhenThuong_TapThe.cs                       | 14 +++++++++++---
 Form4_5_KhenThuong_TapTheNamCu.cs                  | 14 +++++++++++---
 Module_GiaoDien_2_8_PhanLoai_PhanTichQuanSo.cs     |  6 +++++-
 PhanMemThiDua2026.csproj                           |  2 +-
 .../PhanMemThiDua2026.Tests.csproj                 |  4 ++--
 5 files changed, 30 insertions(+), 10 deletions(-)

diff --git a/Form4_3_KhenThuong_TapThe.cs b/Form4_3_KhenThuong_TapThe.cs
index ea7bea2..a866d20 100644
--- a/Form4_3_KhenThuong_TapThe.cs
+++ b/Form4_3_KhenThuong_TapThe.cs
@@ -890,7 +890,7 @@ namespace PhanMemThiDua2026
             float currentSize = richTextBox1_NoiDungKhenThuong.Font.Size;
             if (currentSize < 36.0f)
             {
-                richTextBox1_NoiDungKhenThuong.Font = new Font(richTextBox1_NoiDungKhenThuong.Font.FontFamily, currentSize + 2, richTextBox1_NoiDungKhenThuong.Font.Style);
+                DoiFontNoiDung(richTextBox1_NoiDungKhenThuong, new Font(richTextBox1_NoiDungKhenThuong.Font.FontFamily, currentSize + 2, richTextBox1_NoiDungKhenThuong.Font.Style));
                 Module_CoChuVanBan.Ghi(Module_CoChuVanBan.KhoaKhenThuongTapThe, richTextBox1_NoiDungKhenThuong.Font.Size);
             }
         }
@@ -899,7 +899,7 @@ namespace PhanMemThiDua2026
             float currentSize = richTextBox1_NoiDungKhenThuong.Font.Size;
             if (currentSize > 8.0f)
             {
-                richTextBox1_NoiDungKhenThuong.Font = new Font(richTextBox1_NoiDungKhenThuong.Font.FontFamily, currentSize - 2, richTextBox1_NoiDungKhenThuong.Font.Style);
+                DoiFontNoiDung(richTextBox1_NoiDungKhenThuong, new Font(richTextBox1_NoiDungKhenThuong.Font.FontFamily, currentSize - 2, richTextBox1_NoiDungKhenThuong.Font.Style));
                 Module_CoChuVanBan.Ghi(Module_CoChuVanBan.KhoaKhenThuongTapThe, richTextBox1_NoiDungKhenThuong.Font.Size);
             }
         }
@@ -910,7 +910,15 @@ namespace PhanMemThiDua2026
             if (rtb == null || rtb.IsDisposed) return;
             float? coChu = Module_CoChuVanBan.Doc(Module_CoChuVanBan.KhoaKhenThuongTapThe, 6f, 40f);
             if (coChu == null || Math.Abs(coChu.Value - rtb.Font.Size) < 0.01f) return;
-            rtb.Font = new Font(rtb.Font.FontFamily, coChu.Value, rtb.Font.Style);
+            DoiFontNoiDung(rtb, new Font(rtb.Font.FontFamily, coChu.Value, rtb.Font.Style));
+        }
+        /// <summary>Gán font mới rồi giải phóng font cũ (mỗi lần phóng/thu chữ trước đây rò 1 handle GDI).
+        /// Font cũ do Designer/hàm này tạo riêng cho ô nội dung; không giải phóng font dùng chung của form/hệ thống.</summary>
+        private void DoiFontNoiDung(RichTextBox rtb, Font moi)
+        {
+            Font cu = rtb.Font;
+            rtb.Font = moi;
+            if (!ReferenceEquals(cu, moi) && !ReferenceEquals(cu, Font) && !ReferenceEquals(cu, Control.DefaultFont)) cu.Dispose();
         }
         private Task LoadComboBoxHinhThucKTAsync(bool forceReload = false) => BuildGlobalCacheAsync(forceReload);
         private async void xoaToanBoDuLieu_ToolStripMenuItem_Click(object? sender, EventArgs e)
diff --git a/Form4_5_KhenThuong_TapTheNamCu.cs b/Form4_5_KhenThuong_TapTheNamCu.cs
index c6044a5..4563948 100644
--- a/Form4_5_KhenThuong_TapTheNamCu.cs
+++ b/Form4_5_KhenThuong_TapTheNamCu.cs
@@ -1206,7 +1206,7 @@ namespace PhanMemThiDua2026
             float currentSize = richTextBox1_NoiDungKhenThuong.Font.Size;
             if (currentSize < 36.0f)
             {
-                richTextBox1_NoiDungKhenThuong.Font = new Font(richTextBox1_NoiDungKhenThuong.Font.FontFamily, currentSize + 2, richTextBox1_NoiDungKhenThuong.Font.Style);
+                DoiFontNoiDung(richTextBox1_NoiDungKhenThuong, new Font(richTextBox1_NoiDungKhenThuong.Font.FontFamily, currentSize + 2, richTextBox1_NoiDungKhenThuong.Font.Style));
                 Module_CoChuVanBan.Ghi(Module_CoChuVanBan.KhoaKhenThuongTapTheNamCu, richTextBox1_NoiDungKhenThuong.Font.Size);
             }
         }
@@ -1216,7 +1216,7 @@ namespace PhanMemThiDua2026
             float currentSize = richTextBox1_NoiDungKhenThuong.Font.Size;
             if (currentSize > 8.0f)
             {
-                richTextBox1_NoiDungKhenThuong.Font = new Font(richTextBox1_NoiDungKhenThuong.Font.FontFamily, currentSize - 2, richTextBox1_NoiDungKhenThuong.Font.Style);
+                DoiFontNoiDung(richTextBox1_NoiDungKhenThuong, new Font(richTextBox1_NoiDungKhenThuong.Font.FontFamily, currentSize - 2, richTextBox1_NoiDungKhenThuong.Font.Style));
                 Module_CoChuVanBan.Ghi(Module_CoChuVanBan.KhoaKhenThuongTapTheNamCu, richTextBox1_NoiDungKhenThuong.Font.Size);
             }
         }
@@ -1227,7 +1227,15 @@ namespace PhanMemThiDua2026
             if (rtb == null || rtb.IsDisposed) return;
             float? coChu = Module_CoChuVanBan.Doc(Module_CoChuVanBan.KhoaKhenThuongTapTheNamCu, 6f, 40f);
             if (coChu == null || Math.Abs(coChu.Value - rtb.Font.Size) < 0.01f) return;
-            rtb.Font = new Font(rtb.Font.FontFamily, coChu.Value, rtb.Font.Style);
+            DoiFontNoiDung(rtb, new Font(rtb.Font.FontFamily, coChu.Value, rtb.Font.Style));
+        }
+        /// <summary>Gán font mới rồi giải phóng font cũ (mỗi lần phóng/thu chữ trước đây rò 1 handle GDI).
+        /// Font cũ do Designer/hàm này tạo riêng cho ô nội dung; không giải phóng font dùng chung của form/hệ thống.</summary>
+        private void DoiFontNoiDung(RichTextBox rtb, Font moi)
+        {
+            Font cu = rtb.Font;
+            rtb.Font = moi;
+            if (!ReferenceEquals(cu, moi) && !ReferenceEquals(cu, Font) && !ReferenceEquals(cu, Control.DefaultFont)) cu.Dispose();
         }
         //private void kryptonButton1_Thoat_Click(object? sender, EventArgs e)
         //{
diff --git a/Module_GiaoDien_2_8_PhanLoai_PhanTichQuanSo.cs b/Module_GiaoDien_2_8_PhanLoai_PhanTichQuanSo.cs
index 4704e10..06b6969 100644
--- a/Module_GiaoDien_2_8_PhanLoai_PhanTichQuanSo.cs
+++ b/Module_GiaoDien_2_8_PhanLoai_PhanTichQuanSo.cs
@@ -149,6 +149,9 @@ namespace PhanMemThiDua2026
             d.StateSelected.DataCell.Back.Color1 = Color.FromArgb(237, 233, 254);
             d.StateSelected.DataCell.Back.Color2 = Color.FromArgb(237, 233, 254);
         }
+        // Font thanh trạng thái dùng chung (trước đây mỗi lần định dạng form tạo 1 Font mới cho TỪNG mục => rò handle GDI).
+        // ToolStripItem không sở hữu Font được gán nên dùng chung an toàn; chỉ chạy trên luồng UI.
+        private static Font? _fontThanhTrangThai;
         private static void DinhThanhTrangThai(Form f)
         {
             var ss = Tim<StatusStrip>(f, "statusStrip1");
@@ -157,7 +160,8 @@ namespace PhanMemThiDua2026
             ss.ForeColor = MauChuPhu;
             ss.SizingGrip = false;
             ss.Padding = new Padding(10, 0, 10, 0);
-            foreach (ToolStripItem it in ss.Items) it.Font = new Font(Module_HeThong.TenFontHeThong, 9F, FontStyle.Regular, GraphicsUnit.Point);
+            _fontThanhTrangThai ??= new Font(Module_HeThong.TenFontHeThong, 9F, FontStyle.Regular, GraphicsUnit.Point);
+            foreach (ToolStripItem it in ss.Items) it.Font = _fontThanhTrangThai;
         }
     }
     /// <summary>
diff --git a/PhanMemThiDua2026.csproj b/PhanMemThiDua2026.csproj
index 8222ae0..8564823 100644
--- a/PhanMemThiDua2026.csproj
+++ b/PhanMemThiDua2026.csproj
@@ -66,7 +66,7 @@
     <EmbeddedResource Include="Icon\CoDien\Form1_2_HeThong_DangKyTaiKhoan__pictureBox2_AnhDaiDienAdmin.png" LogicalName="CoDien.%(Filename)%(Extension)" />
   </ItemGroup>
   <ItemGroup>
-    <PackageReference Include="BCrypt.Net-Next" Version="4.2.0" />
+    <PackageReference Include="BCrypt.Net-Next" Version="4.2.1" />
     <PackageReference Include="ClosedXML" Version="0.105.1" />
     <PackageReference Include="ExcelDataReader" Version="3.9.0" />
     <PackageReference Include="ExcelDataReader.DataSet" Version="3.9.0" />
diff --git a/Tests/PhanMemThiDua2026.Tests/PhanMemThiDua2026.Tests.csproj b/Tests/PhanMemThiDua2026.Tests/PhanMemThiDua2026.Tests.csproj
index 54977d6..9132f47 100644
--- a/Tests/PhanMemThiDua2026.Tests/PhanMemThiDua2026.Tests.csproj
+++ b/Tests/PhanMemThiDua2026.Tests/PhanMemThiDua2026.Tests.csproj
@@ -9,9 +9,9 @@
     <IsTestProject>true</IsTestProject>
   </PropertyGroup>
   <ItemGroup>
-    <PackageReference Include="Microsoft.NET.Test.Sdk" Version="17.12.0" />
+    <PackageReference Include="Microsoft.NET.Test.Sdk" Version="18.13.0" />
     <PackageReference Include="xunit" Version="2.9.3" />
-    <PackageReference Include="xunit.runner.visualstudio" Version="2.8.2">
+    <PackageReference Include="xunit.runner.visualstudio" Version="3.1.5">
       <PrivateAssets>all</PrivateAssets>
       <IncludeAssets>runtime; build; native; contentfiles; analyzers; buildtransitive</IncludeAssets>
     </PackageReference>
-- 
2.43.0



Nhận xét 3
Tôi sẽ rà soát theo hướng kiểm toán kỹ thuật và tối ưu thực chất, không mặc định các nhận xét trong BaoCao_RaSoat_NET10.md hay AI.txt đều đúng.

Có 5 mục tiêu chính:
1. Tốc độ phản hồi: mở chức năng nhanh, bấm là phản hồi, hạn chế treo giao diện, giảm thời gian chờ và tải dữ liệu.
2. Hiệu năng: tối ưu CPU, RAM, SQLite, truy vấn, cấp phát bộ nhớ, xử lý bất đồng bộ và khởi tạo WinForms.
3. Tương thích .NET 10: loại bỏ phần cấu hình, API và kỹ thuật cũ không còn phù hợp; tận dụng các cải tiến thực sự có lợi của .NET 10 và C#.
4. An toàn, ổn định: giữ nguyên logic nghiệp vụ, dữ liệu, cấu trúc bảng, tên module và khả năng chạy trên máy tính cơ quan cấu hình thấp.
5. Không tối ưu mù quáng: chỉ sửa khi có căn cứ từ mã nguồn, phân tích tác động và kiểm thử.
Một lưu ý quan trọng: mục tiêu tăng tốc 10 lần là mục tiêu phấn đấu, không thể cam kết trước khi đo benchmark. Có chức năng có thể nhanh hơn nhiều lần, nhưng cũng có chức năng chỉ cải thiện một tỷ lệ nhỏ. Tôi sẽ ưu tiên tốc độ cảm nhận thực tế thay vì chỉ làm đẹp các con số benchmark.
1. Kết quả đối chiếu GitHub
Tôi đã truy cập repository và đọc trực tiếp hai tài liệu cùng các tệp nguồn quan trọng.
- BaoCao_RaSoat_NET10.md
- AI.txt
- PhanMemThiDua2026.csproj
- Module_HieuNangGiaoDien.cs
- Module_BaoMatAES.cs

Đã xác nhận
 Dự án hiện thực sự sử dụng .NET 10, không còn đơn thuần là kế hoạch nâng cấp.
Hạng mục	Trạng thái thực tế
TargetFramework	net10.0-windows
SDK	10.0.405
Microsoft.Data.Sqlite	10.0.16
Tiered PGO	Đã cấu hình
ReadyToRun	Đã cấu hình có điều kiện
AES-GCM	Đã triển khai
Span / ArrayPool	Đã sử dụng
System.Threading.Lock	Đã sử dụng
Test project	Đã chuyển .NET 10
PdfiumViewer	Có project biên dịch riêng cho .NET 10

2. Những nhận xét AI đúng và sai
Có một số điểm quan trọng cần điều chỉnh.
Nhận xét	Đánh giá	Kết quả đối chiếu
Tối ưu SQLite ghi nhật ký	Đã xử lý	Mã hiện tại đã có MoKetNoiGhi() kiểm tra WAL và thiết lập NORMAL
Kết nối SQLite trong AES	Đã xử lý	LaySignatureHeThong() đã sử dụng MoKetNoiDoc(), không còn cách kết nối cũ
Package SQLite cần nâng 10.0.16	Đã xử lý	Đang là 10.0.16
Package kiểm thử cũ	Còn tồn tại	Test SDK 17.12.0, runner 2.8.2
CI thiếu Publish thực tế	Còn tồn tại	Workflow hiện chỉ Restore, kiểm tra lỗ hổng, Build và Test
Khóa mã hóa có field public ghi được	Cần xử lý	Các field khóa trong Module_DanduongGPS vẫn có thể bị gán từ bên ngoài
Tàn dư DLL WPF	Cần phân biệt	Đã bỏ khỏi ánh xạ thư viện lõi nhưng vẫn giữ tên trong danh sách cho phép để tương thích bản cũ
Ép GC khi rảnh	Cần đo	Chưa có căn cứ để kết luận nên bỏ hoặc thay bằng GC.ConserveMemory

Một lỗi kỹ thuật trong báo cáo cần sửa:

Báo cáo đề xuất:
ScreenCaptureMode = ScreenCaptureMode.HideContent;


Tên thuộc tính WinForms chính xác là:
FormScreenCaptureMode = ScreenCaptureMode.HideContent;


Đây là tính năng có thật của WinForms .NET 10, nhưng cũng cần lưu ý nó không bảo vệ khỏi mọi hình thức chụp màn hình. 

Microsoft Learn+1

3. Những điểm tôi muốn ưu tiên hơn các tối ưu nhỏ
P0 – Tốc độ mở giao diện
Module_HieuNangGiaoDien.cs có cơ chế kho giao diện:
- Khởi tạo Form.
- Chạy Load.
- Nạp dữ liệu.
- Vẽ giao diện trước khi người dùng sử dụng.
Cách này có thể làm thao tác chuyển trang nhanh hơn, nhưng phải trả giá bằng RAM và CPU.

Tôi ưu tiên chuyển sang mô hình:
- Form nhẹ: có thể chuẩn bị trước.
- Form nặng: chỉ khởi tạo khi thực sự cần.
- Dữ liệu đã tải: giữ cache có giới hạn.
- Dữ liệu thay đổi: chỉ tải lại phần cần thiết.
- Không tải lại toàn bộ Form khi chuyển menu.
Đặc biệt cần tránh preload ngầm các Form nghiệp vụ nặng trước đăng nhập.
P1 – Tối ưu DataLoader
Đây là khu vực cần kiểm toán sâu:
- Tránh truy vấn SQLite lặp lại.
- Giảm sao chép DataTable không cần thiết.
- Đọc dữ liệu theo lô.
- Tối ưu giải mã AES hàng loạt.
- Không chạy xử lý nặng trên UI thread.
- Hủy tác vụ khi Form đóng.
- Tránh nhiều Form cùng nạp một dữ liệu.
P2 – SQLite
Không thêm chỉ mục hàng loạt.

Phải kiểm tra:
- EXPLAIN QUERY PLAN.
- Full Table Scan.
- Chỉ mục trùng lặp.
- Truy vấn JOIN.
- Truy vấn lọc theo năm, đơn vị, số hiệu.
- WAL và thời gian transaction.
Giữ nguyên cấu trúc bốn CSDL và toàn bộ tên bảng, cột hiện có.
P3 – .NET 10 và C# 14
Microsoft đã có những cải tiến JIT, devirtualization, stack allocation và tối ưu GC trong .NET 10. C# 14 bổ sung các khả năng Span, extension members và field-backed properties.

Không cần viết lại toàn bộ mã C# để hưởng lợi từ các tối ưu JIT của runtime. 

.NET Blog+2

4. Một điểm quan trọng về quyền sửa GitHub
Chưa thể ghi thay đổi lên GitHub
Tôi đã thử tạo nhánh riêng audit/net10-performance-review-2026-12-13 để không ảnh hưởng master, nhưng GitHub trả về lỗi 403 – integration không có quyền tạo nhánh.

Vì vậy, tôi chưa sửa hoặc commit hai tài liệu và không tuyên bố đã sửa mã nguồn.

5. Kế hoạch kiểm toán tiếp theo
Tôi đề xuất thực hiện theo thứ tự:
Giai đoạn	Nội dung
01	Sửa và hợp nhất các nhận xét sai trong hai báo cáo
02	Kiểm toán toàn bộ cơ chế khởi động và kho giao diện
03	Kiểm toán DataLoader, cache AES và SQLite
04	Kiểm toán đa luồng, async, UI thread
05	Kiểm toán rò rỉ RAM, GDI, Handle và GC
06	Tối ưu Excel, PDF và DataGridView
07	Rà soát kỹ thuật C# 14 và .NET 10
08	Kiểm thử hồi quy toàn bộ nghiệp vụ
09	Benchmark trước và sau tối ưu
10	Kiểm thử phát hành trên nhiều cấu hình máy

Tiêu chuẩn nghiệm thu:
- Không mất dữ liệu.
- Không thay đổi logic nghiệp vụ.
- Không đổi cấu trúc CSDL.
- Không phá cơ chế cấp phép và mã hóa.
- Không làm hỏng backup/restore.
- Hoạt động offline.
- Hỗ trợ CBCS, Tân binh, Học viên.
- Kiểm thử quy mô 10.000 người.
- Đo thời gian mở Form, chuyển trang, truy vấn và xuất báo cáo.
Quan điểm cuối cùng: Tôi không muốn biến PhanMemThiDua2026 thành một dự án có thật nhiều kỹ thuật mới nhưng lại nặng hơn, tốn RAM hơn hoặc khó bảo trì hơn.

Mục tiêu là cảm giác sử dụng gần như ứng dụng web: nhấn nút phản hồi ngay, chuyển trang nhanh, dữ liệu xuất hiện nhanh, nhưng vẫn giữ độ tin cậy của phần mềm WinForms offline.

Bước tiếp theo nên là kiểm toán sâu từng module và tạo các bản sửa nhỏ, có kiểm thử, trên nhánh riêng trước khi đưa vào bản phát hành.

Nhận xét 5
Đối chiếu NET 10 -- PhanMemThiDua2026
Snapshot đã kiểm tra: master -- commit
537179e569c64a0c38ac4084d2f9ea18b5ce9acb
Thời điểm commit: 13/12/2026 15:15:36 UTC
Phạm vi: BaoCao_RaSoat_NET10.md, toàn bộ các phần báo cáo được
ghép trong AI.txt, project files, solution, CI workflow và các mã
nguồn liên quan trực tiếp tới khởi động, kho giao diện, SQLite,
DataLoader, AES, WinForms và kiểm thử.
Đây là kiểm toán tĩnh theo snapshot Git. Chưa chạy build/test Windows
hoặc benchmark trên máy cơ quan. Các đề xuất ảnh hưởng thứ tự khởi
tạo, CSDL, khóa hoặc dữ liệu phải được kiểm thử trước khi đưa vào bản
phát hành.

1. Kết luận điều hành
Dự án đã nhắm .NET 10 thực chất, không phải chỉ đổi TargetFramework.
Không cần viết lại ứng dụng hoặc thay toàn bộ kiến trúc. Các cơ hội lớn
nhất nằm ở độ trễ trước khi màn hình hiện, thời gian từ lúc bấm
menu đến khi trang dùng được, tranh chấp CPU/SQLite khi tải nền,
và vòng đời Form/Control/tài nguyên native.

Không thể bảo đảm tăng tốc 10 lần cho toàn bộ ứng dụng nếu chưa đo. Mục
tiêu 10x chỉ có thể đặt cho một thao tác cụ thể sau khi xác định đúng
nút thắt và đo cùng dữ liệu, cùng máy, cùng bản phát hành.
2. Những điểm trong hai tài liệu cần sửa lại
  Nhận xét cũ               Kết quả đối chiếu snapshot hiện tại       Xử lý
  SQLite app đang ở         PhanMemThiDua2026.csproj hiện dùng      Cập nhật tài liệu
10.0.15                 Microsoft.Data.Sqlite 10.0.16           

  LaySignatureHeThong()   Hàm hiện gọi                              Đã xử lý; không sửa lại
còn ghép chuỗi SQLite thủ Module_DanduongGPS.MoKetNoiDoc(path)
công và bật pooling                                                 

  Nhật ký không đặt         Module_NhatKy.MoKetNoiGhi() kiểm tra    Đã xử lý; không chèn PRAGMA trùng
synchronous=NORMAL cho  journal mode; nếu là WAL thì đặt
kết nối ghi mới           synchronous=NORMAL và
temp_store=MEMORY trên chính kết nối
mới                                       

  Program.cs gọi          Hiện chỉ gọi                              Nhận xét cũ đã lỗi thời
SetHighDpiMode lần hai  ApplicationConfiguration.Initialize()
và ghi chú DPI đã cấu hình từ project     

  AI.txt đang phản ánh    HEAD hiện tại là 537179e                Hai tài liệu phải ghi rõ snapshot
commit 08ee65a; báo cáo                                           mới
chính phản ánh a740b3d                                            

  Test project Debug cũng   Trong .sln, app chính và PdfiumViewer   Lỗi cấu hình chỉ ở app/Pdfium,
ánh xạ sang Release       ánh xạ Debug|Any CPU sang Release;    không phải cả ba
test project ánh xạ Debug đúng            

  Module_DataLoader có    Có thật, nhưng Module_NapDanhSach.Doc   Không bỏ trung gian theo phỏng
List<object[]> nên cần  chủ động đọc mảng, giải mã song song rồi  đoán; benchmark trước
bỏ                        mới DataTable.BeginLoadData; comment mã
nguồn ghi nhận phép đo 10.000 dòng của
cách cũ/mới                               

  SELECT * trong          DataLoader tạo cache dùng chung, giữ cả   Chưa đủ căn cứ thu hẹp SELECT
DataLoader chắc chắn thừa cột động/phát sinh để tương thích các màn
hình                                      

  Không có GetData()      Có các lời gọi IDataObject.GetData() ở  Nhận xét cũ sai; nên chuyển sang
thuộc nhóm WFDEV005       Module_KeoThaExcel.cs,                  TryGetData<T>
Form7_4_CongCu_XuatTepPdf.cs,
Form3_14_ThiDua_QuanLyQuyetDinh.cs,
Form3_15_ThiDua_NapQuyetDinh.cs,
Form2_3_PhanLoai_NhapCBCS.cs            

  Tất cả Form nặng đều      Không đúng hoàn toàn. Tuy nhiên luồng     Cần sửa theo chính sách không
preload trước đăng nhập   NapKhoAsync(..., truocDangNhap:true)    preload Form4/Form6 trước đăng
hiện có thể preload                       nhập
Form6_1_CaiDat_TrangChinh và
Form4_1_KhenThuong_Vo trước đăng nhập
trên máy không yếu                        
CI đã kiểm tra bản        Workflow hiện Restore, vulnerability      Đúng là còn thiếu; Publish bị chặn
Publish                   check, Build Release và Test; chưa        nếu thiếu
Publish                                   KhoaBaoMat/KiemTraKhoaGoc.txt,
nên không được thêm bước publish
bằng khóa giả vào artifact phát
hành
3. Các phát hiện đã xác minh
P1 -- Preload Form4/Form6 trước đăng nhập trái với chính sách sử dụng
Vị trí: Form1_5_HeThong_KhungChinh.cs, NapKhoAsync /
ChayKhoAsync; lời gọi pre-login nằm trong
Module_GiaoDien_1_5_HeThong_KhungChinh.cs.

Mã hiện tại gọi NapKhoAsync(..., truocDangNhap:true). Trong chuỗi dựng
kho: - NapTruocFormConCaiDat đang bật và gọi
BuocKho<Form6_1_CaiDat_TrangChinh>() mà không chặn theo
truocDangNhap. - NapTruocFormConKhenThuong đang bật và trên máy
không yếu gọi BuocKho<Form4_1_KhenThuong_Vo>() mà không chặn theo
truocDangNhap.

Như vậy, nhận xét "đã tránh preload Form4/Form6 trước đăng nhập" là
không đúng với mã hiện tại. Hướng sửa an toàn là chỉ bỏ hai trang này
khỏi lượt truocDangNhap:true, nhưng vẫn cho lượt
truocDangNhap:false nạp sau khi khung chính đã hiện và người dùng
rảnh. Không xóa kho giao diện và không bỏ preload Trang chủ/Phân loại
nếu benchmark chứng minh có lợi.
P1 -- Task.WaitAll vẫn chặn trước Application.Run
Vị trí: Program.cs, Main().

Ba tác vụ theme, màu menu và tạo bảng nhật ký chạy song song, nhưng
luồng STA vẫn Task.WaitAll(tacVuSong) trước Application.Run(form1).
Đây là nút thắt tiềm năng của thời gian hiện màn hình đăng nhập.

Không xóa WaitAll ngay. Cần phân loại: 1. Theme tối thiểu bắt buộc
trước khi hiển thị để tránh nháy màu. 2. Màu menu có thể hoàn thiện sau
khi hiện nếu không có phụ thuộc. 3. Tạo bảng nhật ký có thể chạy sau khi
hiện chỉ khi đã xác nhận GhiNhatKy() chỉ enqueue và không mở/ghi trực
tiếp vào bảng trước TaoBangNhatKy().

Chỉ chuyển việc không thiết yếu sau Shown sau khi kiểm thử thứ tự khởi
tạo và ghi log trong giai đoạn đăng nhập.
P1 -- Các API WinForms .NET 10 còn dùng GetData() cũ
Vị trí: năm tệp nêu trong bảng ở mục 2.

.NET 10 có cảnh báo WFDEV005 đối với các phương thức
DataObject.GetData; hướng thay thế là TryGetData<T>. Đây là nâng cấp
tương thích/bảo mật clipboard-drag-drop, không phải tối ưu tốc độ lớn.
Cần giữ nguyên format và kiểu dữ liệu (string[] cho FileDrop, int
cho định dạng kéo dòng), rồi chạy kiểm thử kéo-thả Excel/PDF và kéo dòng
trong DataGridView.
P1 -- Cấu hình Debug của Solution đang build Release
Vị trí: PhanMemThiDua2026.sln.

Project ứng dụng chính và PdfiumViewer ánh xạ Debug|Any CPU sang
Release|Any CPU; project test ánh xạ Debug đúng. Điều này làm việc
debug ứng dụng không phản ánh cấu hình Debug như mong đợi. Nên sửa riêng
mapping của app và PdfiumViewer, sau đó thêm bước build Solution Debug
trong CI.
P1 -- Bí mật/khóa lớp ngoài nằm trong mã nguồn công khai
Vị trí: Module_DinhDangKhoa.cs (KhoaUngDung),
Module_CapKhoaDichVu.cs (MAT_KHAU_V1), Module_BaoMatAES.cs (khóa
fallback chỉ đọc dữ liệu cũ).

Các giá trị này không giống nhau về vai trò: - KhoaUngDung là khóa đối
xứng của lớp ngoài dùng trong định dạng yêu cầu/cấp key. Vì repo công
khai, lớp ngoài không thể được xem là bí mật chống đối thủ có mã nguồn.
Lớp khóa trong theo vân tay thiết bị vẫn là một lớp bảo vệ khác; chưa có
mã nguồn công cụ cấp key trong repo để kết luận toàn bộ quy trình cấp
khóa bị phá. - MAT_KHAU_V1 được mô tả là khóa tương thích định dạng
backup cũ. Không xóa nếu còn cần đọc backup cũ. - KhoaV3CuDeDoc() là
đường đọc dữ liệu Excel legacy; không dùng làm khóa ghi mới theo comment
và flow hiện tại.

Không đổi các hằng số trực tiếp vì có thể làm mất khả năng đọc tệp cũ.
Cần thiết kế phiên bản mới có xác thực bằng chữ ký số, khóa riêng chỉ ở
công cụ cấp phép offline, ứng dụng chỉ chứa khóa công khai; giữ reader
cũ ở chế độ chỉ đọc và có test migration. Chuyển repo Private không xóa
được lịch sử Git đã lộ.
P2 -- GC cưỡng bức và bộ đo hiệu năng cần A/B
- Module_DonBoNhoRanh gọi forced Gen2 GC khi người dùng rảnh và
  managed memory tăng theo ngưỡng.
- Module_DoHieuNang có watchdog chu kỳ 20 ms và thread riêng trong
  phiên đo.
Không kết luận đây là lỗi chỉ vì có GC.Collect() hoặc watchdog. Đo A/B
trên máy yếu và máy trung bình: CPU nền, p50/p95 UI latency, GC pause,
Working Set/Private Bytes, Gen2 count và số GDI/USER handles. Không bật
GC.ConserveMemory hoặc tắt bộ đo mặc định khi chưa có kết quả.
P2 -- PdfiumViewer
ThuVien/PdfiumViewer/PdfiumViewer.csproj tắt analyzers và
WarningLevel. Có lý do vì đây là mã nguồn cũ biên dịch lại, nhưng không
nên để cảnh báo bị che khuất vô thời hạn. Giữ thư viện trước mắt; lập
cấu hình audit riêng, thu hẹp suppression theo cảnh báo đã xác minh,
kiểm tra nguồn/hash/kiến trúc của pdfium-x64.dll, PDF hỏng/lớn,
mở-đóng liên tục và native handles. Không thay PdfiumViewer chỉ để chạy
theo phiên bản mới.
P2 -- Kiểm thử mẫu Excel chưa thực sự bắt buộc
XuatCapPhatCSTDTests.DungSheet_TuMauThat() trả về bình thường nếu
không tìm thấy csdlex.xlsx hoặc thiếu sheet. Cách này phù hợp khi
fixture không được phân phối trong repo, nhưng CI xanh không chứng minh
mẫu thật đã được kiểm thử. Nên có fixture đã ẩn danh/không chứa dữ liệu
thật hoặc một job kiểm thử mẫu riêng; nếu fixture không có thì báo rõ
trạng thái "không chạy", không coi là coverage đã đạt.
P2 -- Các dự án phụ không có mã nguồn trong cây Git hiện tại
Cây Git có 485 mục và đúng 3 .csproj: app, test, PdfiumViewer. Không
thấy project source cho ServiceBackup, ServiceRestore, ServiceData,
Uninstall hoặc LicenseAuthority. Điều này không chứng minh các EXE không
tồn tại ở bản cài, nhưng việc build/audit source các công cụ phụ chưa
thể xác nhận từ repo này.
4. Các nhận xét AI không nên áp dụng nguyên văn
1. Bỏ List<object[]> khỏi DataLoader: chưa có căn cứ; cách hiện
   tại được thiết kế để giải mã trên mảng trước khi nạp DataTable,
   tránh cập nhật từng ô sau DataTable.Load.
2. Thu hẹp SELECT * trong DataLoader: có thể làm mất cột phát
   sinh/dynamic được cache dùng chung. Chỉ tối ưu theo từng màn hình
   hoặc sau khi chứng minh không còn consumer cần cột đó.
3. Thêm synchronous=NORMAL ở mọi kết nối SQLite: sai và nguy
   hiểm. Hiện nhật ký đã áp dụng theo kết nối khi journal mode là WAL.
   Không hạ synchronous đại trà ở DB dùng journal DELETE.
4. Xóa tên DLL *_cor3.dll khỏi danh sách nhận diện: không nên;
   tên còn để nhận diện dấu vết từ bản nâng cấp cũ. Danh sách thư viện
   lõi thực tế đã bỏ các DLL đó.
5. Đổi mọi async void thành async Task: chỉ đúng với hàm không
   phải event handler và khi caller có thể await/quan sát vòng đời.
   HienThongBaoSauDangNhap hiện có try/catch; không mô tả là lỗi
   ngoại lệ không được bắt.
6. Dùng GC.ConserveMemory=5 mặc định: chỉ là thử nghiệm cấu hình
   GC, không phải nút tăng tốc chắc chắn.
7. Thay toàn bộ DataTable, bật NativeAOT/trimming/single-file:
   không làm đại trà với WinForms/Krypton/reflection/PDFium/native
   SQLite.
8. Chuyển mọi DllImport sang LibraryImport, mọi Dictionary sang
   FrozenDictionary: không tạo ra mức tăng tốc đáng kể nếu không phải
   hot path; nhiều API được đề xuất không phải tính năng riêng của .NET10.
5. Phân biệt kỹ thuật .NET 10 và kỹ thuật có từ trước
  Kỹ thuật/API                  Phiên bản/ý nghĩa       Khuyến nghị
  JIT inlining,                 Runtime .NET 10; tự     Giữ mã rõ ràng,
devirtualization, loop        động áp dụng khi JIT    benchmark hot path;
inversion, stack allocation   thấy phù hợp            không viết lại toàn bộ
improvements                                          

  Form.ScreenCaptureMode      WinForms .NET 10        Chỉ cân nhắc cho form
chứa thông tin nhạy
cảm; không tăng tốc và
không bảo vệ mọi cách
chụp màn hình

  IDataObject.TryGetData<T> / WinForms .NET 10        Nên thay các
WFDEV005                                              GetData() hiện có

  Control.InvokeAsync         Có từ .NET 9, dùng được Dùng cho marshal UI
trên .NET 10            async đúng chỗ; không
chạy việc nặng bên
trong callback UI

  System.Threading.Lock       .NET 9 / C# 13          Dự án đã sử dụng; không
thay lock máy móc

  FrozenDictionary            .NET 8                  Chỉ dùng cho lookup bất
biến, đo được lợi ích

  PeriodicTimer               .NET 6                  Không phải API mới của
.NET 10

  Span<T>, Memory<T>,       Có từ các phiên bản     Tiếp tục dùng ở đường
ArrayPool<T>                trước .NET 10           xử lý nóng phù hợp

  LibraryImport,              Có từ .NET 7            Chuyển đổi có chọn lọc;
GeneratedRegex                                      không kỳ vọng tăng tốc
giao diện rõ rệt
Tiered PGO / ReadyToRun       Đã có trong project     Xác minh bản Publish có
RID; so sánh cold/warm
start
6. Lộ trình tối ưu đúng trọng tâm "bấm là hiện"
Đợt 1 -- phản hồi giao diện
- Không preload Form4/Form6 trước đăng nhập; chỉ nạp sau khi khung
  chính hiện và người dùng rảnh.
- Đo từng giai đoạn Program.Main, Form1_1, xác thực, dựng
  Form1_5, first paint và trang đầu tiên.
- Phân loại tác vụ trước Application.Run; chỉ giữ công việc bắt buộc
  trước hiển thị.
- Khi người dùng bấm trang chưa sẵn sàng: hiện khung trang ngay, tải
  dữ liệu nền, có trạng thái chờ/hủy; không khóa UI.
Đợt 2 -- dữ liệu
- Giữ DataLoader hiện tại làm baseline; đo đọc SQLite, giải mã AES,
  tạo DataTable, sort và bind riêng.
- Dùng EXPLAIN QUERY PLAN với truy vấn thật; kiểm tra index theo
  điều kiện lọc/sắp xếp; không index tất cả cột.
- Đo cache AES hit/miss/eviction và invalidation sau đổi năm/chế
  độ/restore.
Đợt 3 -- RAM và độ ổn định
- A/B forced GC và watchdog.
- Kiểm tra Form/Control/Font/Bitmap/Workbook/SQLite/native PDFium
  disposal.
- Stress mở/đóng Form và chuyển CBCS/Tân binh/Học viên.
- Không thay format AES, schema SQLite hoặc thứ tự nghiệp vụ.
Đợt 4 -- build/test/release
- Sửa mapping Debug cho app/PdfiumViewer.
- CI build Solution Debug, Release và test.
- Thêm Publish win-x64 có kiểm soát. Publish hiện yêu cầu
  KhoaBaoMat/KiemTraKhoaGoc.txt; không đưa khóa giả vào bản phát
  hành.
- Bổ sung test fixture Excel đã ẩn danh và tích hợp backup/restore.
7. Tiêu chí nghiệm thu
Đo cùng máy, cùng dữ liệu, cùng cấu hình Release: - Cold start và warm
start. - Login click → main form interactive. - Menu click → first paint
và first usable data. - p50/p95 thời gian phản hồi UI; mục tiêu thao tác
thường dưới 100 ms khi không phải chờ I/O. - CPU/RAM lúc idle và khi
preload. - 1.000 / 5.000 / 10.000 người; CBCS/Tân binh/Học viên. -
GDI/USER handles trước và sau chu kỳ mở/đóng Form. - Không mất dữ liệu,
không thay đổi kết quả phân loại/khen thưởng, backup/restore đọc được dữ
liệu cũ.

Kết luận: ưu tiên sửa chiến lược preload và các đường UI bị chặn
trước khi tối ưu vi mô C#. Những thay đổi GC, SQLite PRAGMA, khóa và
định dạng dữ liệu chỉ được thực hiện sau khi có số liệu và test hồi quy.

Nhận xét 7
AI.txt – BẢN ĐÃ LỌC NHẬN XÉT (snapshot master 537179e)

Tài liệu AI.txt cũ là nhiều báo cáo ghép nối, chứa các snapshot/commit cũ và một số nhận định đã được sửa trong mã nguồn. Không dùng nguyên văn các phần cũ làm chỉ thị sửa code.

ĐÚNG / NÊN GIỮ
- Dự án chính, test và PdfiumViewer nhắm net10.0-windows; SDK 10.0.405.
- ReadyToRun chỉ bật khi có RuntimeIdentifier; CI hiện chưa Publish.
- Program.Main còn Task.WaitAll trước Application.Run.
- Module_DonBoNhoRanh có forced Gen2 GC; cần A/B, không tự kết luận phải bỏ.
- Module_DoHieuNang có watchdog 20 ms; cần đo chi phí.
- PdfiumViewer 2.13 đã ngừng phát triển và project tắt analyzers/WarningLevel; cần audit riêng, không thay ngay.
- Kho giao diện dùng reflection gọi Control.CreateControl(bool) non-public; đây là phụ thuộc implementation nội bộ, cần kế hoạch thay bằng khởi tạo dữ liệu/giao diện rõ ràng.
- SQLite indexes phải kiểm bằng EXPLAIN QUERY PLAN; không thêm index hàng loạt.
- CI thiếu Publish; cần xử lý điều kiện KiemTraKhoaGoc.txt trước khi thêm job Publish.
- Test DungSheet_TuMauThat có thể return nếu thiếu mẫu Excel; CI không chứng minh mẫu thật đã được kiểm thử.
- Cây Git có 3 csproj; không thấy source project ServiceBackup/ServiceRestore/ServiceData/Uninstall/LicenseAuthority.
- GetData() còn ở Module_KeoThaExcel, Form7_4, Form3_14, Form3_15, Form2_3; chuyển sang IDataObject.TryGetData<T> để xử lý WFDEV005.

ĐÃ ĐƯỢC SỬA / NHẬN XÉT CŨ LỖI THỜI
- Module_BaoMatAES.LaySignatureHeThong đã dùng Module_DanduongGPS.MoKetNoiDoc; không còn đoạn ghép chuỗi SQLite được nêu trong báo cáo cũ.
- Module_NhatKy.MoKetNoiGhi đặt synchronous=NORMAL và temp_store=MEMORY trên kết nối ghi mới khi DB đang WAL; không chèn PRAGMA trùng và không áp dụng đại trà.
- Program.cs chỉ gọi ApplicationConfiguration.Initialize; nhận xét gọi SetHighDpiMode lần hai đã cũ.
- Microsoft.Data.Sqlite hiện là 10.0.16, không phải 10.0.15.
- Không thấy bằng chứng để kết luận BinaryFormatter đang được thực thi chỉ từ chuỗi/comment trong RESX.
- `List<object[]>` trong Module_NapDanhSach.Doc là một phần thiết kế đọc/giải mã song song rồi bulk-load DataTable; không bỏ nếu chưa benchmark.
- `SELECT *` trong DataLoader giữ schema/cột động của cache dùng chung; không thu hẹp tùy tiện.

PHÁT HIỆN CỤ THỂ CẦN SỬA
- Form1_5_HeThong_KhungChinh.ChayKhoAsync được gọi với truocDangNhap:true từ Module_GiaoDien_1_5. Hiện Form6_1_CaiDat luôn có thể được preload trước login; Form4_1_KhenThuong có thể preload trên máy không yếu. Cần thêm điều kiện `!truocDangNhap` cho hai bước này; vẫn cho preload sau khi Form1_5 hiện và người dùng rảnh.
- PhanMemThiDua2026.sln ánh xạ Debug|Any CPU của app chính và PdfiumViewer sang Release; test project Debug mapping đúng. Sửa riêng app/Pdfium rồi build Solution Debug trong CI.
- `KhoaUngDung` và `MAT_KHAU_V1` là giá trị hardcode trong repo public. Không thay thẳng vì tương thích file key/backup cũ; cần thiết kế định dạng mới có chữ ký số và reader legacy chỉ đọc.

KHÔNG ÁP DỤNG MÁY MÓC
- Không hứa 10x nếu chưa benchmark.
- Không bỏ Task.WaitAll trước khi tách phụ thuộc theme/menu/nhật ký.
- Không xóa danh sách nhận diện DLL *_cor3.dll; nó có thể cần cho nâng cấp bản cũ.
- Không đổi mọi async void; event handler vẫn cần async void và caller phải quản lý Task khi chuyển đổi.
- Không bật GC.ConserveMemory mặc định khi chưa A/B.
- Không bật NativeAOT, trimming hoặc single-file đại trà cho WinForms/Krypton/reflection/PDFium.
- Không xóa List<object[]> hoặc thay DataTable toàn dự án.
- Không đổi schema SQLite, tên bảng/cột/Form/Module hoặc định dạng AES khi chưa có test migration.

KỸ THUẬT .NET
- .NET 10 runtime tự có cải tiến JIT/inlining/devirtualization/loop inversion/stack allocation; không cần viết lại code chỉ để “gọi API mới”.
- ScreenCaptureMode là WinForms .NET 10 nhưng phục vụ bảo mật chụp màn hình, không tăng tốc.
- IDataObject.TryGetData<T> là thay thế đúng cho GetData cũ (WFDEV005).
- Control.InvokeAsync có từ .NET 9, dùng được trên .NET 10.
- System.Threading.Lock là .NET 9/C#13; FrozenDictionary là .NET 8; PeriodicTimer là .NET 6; Span/ArrayPool/LibraryImport/GeneratedRegex có từ trước .NET 10.

ƯU TIÊN THỰC HIỆN
1. Không preload Form4/Form6 trước đăng nhập.
2. Đo và phân loại tác vụ chặn trước Application.Run.
3. Chuyển các IDataObject.GetData sang TryGetData<T>.
4. Sửa mapping Debug và bổ sung build Solution Debug trong CI.
5. Benchmark DataLoader/SQLite/AES/GC/UI latency với 1k/5k/10k người.
6. Kiểm toán Pdfium/native DLL và khóa lớp ngoài.

Nhận xét 8
Rà soát code nào tàn dư của NET8 để sửa đổi sang NET10. Không sửa những gì đã đúng và không cần thiết.

nHẬN XÉT 9
Phân tích mã hóa / giải mã (Module_BaoMatAES) trên .NET 10

Ngày 13/12/2026, đọc trên mã nguồn bản 537179e.

Kết luận

Cơ chế hiện tại đã ổn và đã nhanh. Lớp mã hóa không phải chỗ làm phần mềm chậm. Nếu tối ưu thêm ở đây thì chỉ nhanh hơn vài phần trăm, không thể "nhanh như web". Tôi có sửa 1 điểm an toàn (mục 3). Không đổi định dạng dữ liệu, không đổi khóa mặc định. Dữ liệu cũ đọc được như trước.

1. Vì sao đã nhanh
Mỗi luồng có engine AES riêng, dùng lại, không tạo mới mỗi lần gọi (v2 dùng ECB + XOR tay, v5 dùng AesGcm theo luồng, NK5 có pool 8 engine).
Nonce lấy từ pool 64, dùng stackalloc / ArrayPool / string.Create, nên hầu như không cấp phát rác.
Có cache bản rõ (tối đa 300k mục). Các vòng quét một lượt dùng GiaiMaKhongLuuDem để khỏi làm đầy cache.
Khi giải mã hàng loạt đã chạy song song: Module_DataLoader (Parallel.For, số luồng bằng ProcessorCount/2), Form2_2, Form3_2, Form5_2, Form1_9, Module_XuatPhieu, Module_GiaoDien_2_11.
Tệp CSDL mã hóa theo khối 64 KB (GCM, kiểu streaming), nên RAM không tăng theo kích thước tệp.
.NET 10 không có API mã hóa mới nào nhanh hơn những gì mã đang dùng. AesGcm, AES-NI và Span đã được tận dụng hết.
2. Mức an toàn từng định dạng
Định dạng	Cơ chế	Đánh giá
v5 (csdl2–5)	AES-256-GCM, nonce ngẫu nhiên, AAD, khóa con qua HMAC	Tốt
v6 (csdl1)	GCM, AAD = bảng.cột, đệm 32 byte	Tốt
AES:v4 / AES:v5 (nhật ký)	GCM / NK5 (tất định, có xác thực)	Tốt. NK5 để lộ việc hai giá trị nhật ký bằng nhau, chấp nhận được
v3 (Excel)	PBKDF2 2000 vòng + HMAC	Ổn. Số vòng PBKDF2 thấp, nhưng tăng lên sẽ làm chậm và không đọc được tệp cũ
v1 / v2 (dữ liệu cũ)	CBC, không có MAC	Yếu hơn. Phần kiểm tra UTF-8 đã giảm rủi ro. Chỉ còn để đọc dữ liệu cũ
3. Đã sửa (bản vá 0002, nằm trong ban-va/)
LayKhoaHeThongDungChung(): khi chưa nạp được khóa hệ thống, hàm này rơi về một khóa dự phòng viết cứng trong mã nguồn, ai có mã nguồn cũng biết khóa đó. Bản sao lưu tạo bằng khóa này kém an toàn và không khôi phục được ở máy bình thường. Nay hàm ném InvalidOperationException. Nơi gọi duy nhất (Module_CapKhoaDichVu.KhoiChay) đã kiểm tra KhoaDaSanSang trước và có try/catch, Form6_1 cũng kiểm tra trước. Vì vậy khi chạy bình thường, hành vi không đổi.
Sửa lại chú thích tương ứng ở Form6_1 (dòng 1975).
Tệp thay thế trực tiếp: ban-va/tep-thay-the/Module_BaoMatAES.cs, Form6_1_CaiDat_TrangChinh.cs.
4. Nên làm sau (đề xuất, chưa sửa vì cần đổi định dạng)
Đầu tệp sao lưu CSDL chưa được xác thực. Phần đầu (magic, phiên bản, nonce, số khối) không nằm trong AAD, và không có cờ "khối cuối". Người sửa được tệp có thể cắt bớt tệp đúng ranh giới khối rồi sửa số khối mà không bị phát hiện. Cách sửa: thêm phiên bản 0x2027. Đưa đầu tệp vào AAD và thêm cờ khối cuối vào AAD của khối cuối. Khi đọc, vẫn nhận được 0x2026 cũ.
Dữ liệu v1/v2 cũ: có thể chuyển dần sang v5 khi ghi lại. Lưu ý: máy chạy bản phần mềm cũ sẽ không đọc được dữ liệu v5, nên chỉ làm khi mọi máy đã lên bản mới.
Trường hợp biên: MaHoa để nguyên đầu vào nào trông giống "v5|…" base64 (coi như đã mã hóa rồi). Người dùng gõ đúng chuỗi như vậy thì dữ liệu sẽ lưu ở dạng rõ. Rất hiếm, nên ghi nhận thay vì sửa.
Cache 300k bản rõ trong RAM: đây là đánh đổi có chủ ý để chạy nhanh. Trên máy ít RAM (4 GB) có thể hạ xuống 100k.
Khóa dạng string: không xóa được khỏi RAM. Muốn đổi thì phải sửa nhiều chỗ, nên không đáng làm lúc này.
Bí mật viết cứng trong mã: đã nêu ở BaoCao_RaSoat_NET10.md. Đổi khóa là việc của bạn quyết định.
5. Muốn phần mềm nhanh thật thì cần gì

Chỗ chậm nhiều khả năng nằm ở tải dữ liệu, vẽ giao diện Krypton/lưới, hoặc ổ đĩa, không nằm ở AES. Cần các tệp hieunang-*.log lấy từ một máy cơ quan bị chậm để đo đúng chỗ, rồi mới sửa có số liệu.

nHẬN XÉT 10
From 2aaa8098811a9888ee5cbfd7fd376eaf58a809b4 Mon Sep 17 00:00:00 2001
From: Claude <noreply@anthropic.com>
Date: Sun, 13 Dec 2026 15:23:53 +0000
Subject: [PATCH 2/2] =?UTF-8?q?Kh=C3=B4ng=20r=C6=A1i=20v=E1=BB=81=20kh?=
 =?UTF-8?q?=C3=B3a=20d=E1=BB=B1=20ph=C3=B2ng=20c=E1=BB=A9ng=20khi=20kh?=
 =?UTF-8?q?=C3=B3a=20h=E1=BB=87=20th=E1=BB=91ng=20ch=C6=B0a=20n=E1=BA=A1p?=
MIME-Version: 1.0
Content-Type: text/plain; charset=UTF-8
Content-Transfer-Encoding: 8bit

Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
---
 Form6_1_CaiDat_TrangChinh.cs |  2 +-
 Module_BaoMatAES.cs          | 22 +++++++++-------------
 2 files changed, 10 insertions(+), 14 deletions(-)

diff --git a/Form6_1_CaiDat_TrangChinh.cs b/Form6_1_CaiDat_TrangChinh.cs
index c847a20..133e5a5 100644
--- a/Form6_1_CaiDat_TrangChinh.cs
+++ b/Form6_1_CaiDat_TrangChinh.cs
@@ -1972,7 +1972,7 @@ PRAGMA busy_timeout=15000;
         // ⭐ HÀM DÙNG CHUNG MỞ FORM CACHE RAM
         /// <summary>
         /// Chuẩn bị TRƯỚC khi trao quyền cho ServiceBackup / ServiceRestore (KHÔNG đụng tới khóa hay định dạng của dịch vụ):
-        ///  1) Khóa hệ thống phải nạp xong. Nếu chưa, LayKhoaHeThongDungChung sẽ rơi về khóa dự phòng cứng
+        ///  1) Khóa hệ thống phải nạp xong. Nếu chưa, LayKhoaHeThongDungChung sẽ ném lỗi (trước đây rơi về khóa dự phòng cứng)
         ///     => bản sao lưu tạo ra không khôi phục được ở máy bình thường. Thà dừng và báo lỗi còn hơn.
         ///  2) csdl2/csdl3 chạy chế độ WAL: dữ liệu mới nhất có thể còn nằm trong tệp "-wal", mà dịch vụ chỉ chép tệp .db.
         ///     Gộp WAL vào .db (checkpoint TRUNCATE) và đóng mọi kết nối trong pool để tệp .db trên đĩa đầy đủ, nhất quán,
diff --git a/Module_BaoMatAES.cs b/Module_BaoMatAES.cs
index 97134c5..49aa03d 100644
--- a/Module_BaoMatAES.cs
+++ b/Module_BaoMatAES.cs
@@ -1175,21 +1175,17 @@ public static class Module_BaoMatAES
             outNonce[GCM_NONCE_SIZE - 1 - i] ^= (byte)(chunkIndex >> (8 * i));
         }
     }
+    /// <summary>
+    /// Khóa hệ thống 32 byte (SHA-256 của khóa GPS). Nơi gọi PHẢI tự xóa mảng trả về.
+    /// Khóa chưa nạp => NÉM InvalidOperationException. Trước đây rơi về khóa dự phòng cứng (ai có mã nguồn cũng biết);
+    /// nơi gọi duy nhất (Module_CapKhoaDichVu.KhoiChay) đã chặn trường hợp này nên hành vi khi chạy đúng không đổi.
+    /// </summary>
     public static byte[] LayKhoaHeThongDungChung()
     {
-        // Tận dụng cơ chế sinh khóa 256-bit chuẩn đang chạy ngầm của hệ thống
-        string k1 = Module_DanduongGPS.ToiYeuMeoCam1;
-        string k2 = Module_DanduongGPS.ToiYeuMeoCam2;
-        string rawKeyFromGPS = TraLaiTenChoMeoCam(k1 + k2);
-        string keyFinal;
-        if (!string.IsNullOrEmpty(rawKeyFromGPS)) keyFinal = rawKeyFromGPS;
-        else
-        {
-            // Khóa dự phòng (giữ nguyên hành vi cũ để không làm hỏng dữ liệu đã mã hóa bằng nó)
-            string mKpassKey = Encoding.UTF8.GetString(Convert.FromBase64String("eWVLZGV4aUZfNjIwMmF1RGlpaFRtZU1uYWhQ"));
-            keyFinal = TraLaiTenChoMeoCam(mKpassKey);
-        }
-        return VanLyDocHanhTaoKey256(keyFinal);
+        string rawKeyFromGPS = TraLaiTenChoMeoCam(Module_DanduongGPS.ToiYeuMeoCam1 + Module_DanduongGPS.ToiYeuMeoCam2);
+        if (string.IsNullOrEmpty(rawKeyFromGPS))
+            throw new InvalidOperationException("Chưa nạp được tệp khóa bảo mật của phần mềm.");
+        return VanLyDocHanhTaoKey256(rawKeyFromGPS);
     }
     // ===================== 10. MÃ HÓA RIÊNG CHO NHẬT KÝ — V4 (AES-GCM) =====================
     public const string PREFIX_STEALTH_V2 = "AES:v2|";
-- 
2.43.0

