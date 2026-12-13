# Báo cáo rà soát PhanMemThiDua2026: tàn dư .NET 8, tối ưu .NET 10, ổn định

- Repo: BichKhueK02/PhanMemThiDua2026, commit a740b3d ("Cập nhật vá lỗi"), ngày rà 13-12-2026.
- Phạm vi: 466 tệp, khoảng 142k dòng .cs (không tính Designer). Đọc 3 lượt: (1) cấu hình, CI, Program, module lõi; (2) CSDL, mã hóa, luồng/async, GC, Font; (3) đối chiếu tính năng .NET 10 với tài liệu Microsoft và phiên bản NuGet.
- Chỉ đọc, không sửa hay push repo. Chưa build thật (máy rà là Linux, chưa cài SDK), nên các cảnh báo analyzer (WFDEV/CA) chưa được chạy.
- Ký hiệu: **[KC]** = đã kiểm chứng trong mã/tài liệu; **[SĐ]** = suy đoán, cần xác nhận trên máy Windows.

## Kết luận nhanh

Dự án đã lên .NET 10 khá sạch: TFM net10.0-windows ở cả app, test, PdfiumViewer; SDK 10.0.405; đã dùng `System.Threading.Lock`, Span/ArrayPool/stackalloc, AesGcm, ZeroMemory, Multicore JIT, ReadyToRun, bẫy lỗi toàn cục, ghi nhật ký theo hàng đợi. Không còn tàn dư .NET 8 nào làm hỏng chạy. Những gì còn sót chủ yếu là: bí mật ghi cứng trong repo công khai, vài chỗ kết nối SQLite lệch chuẩn, package test cũ, danh sách tệp *_cor3.dll của bản cũ, và vài tính năng mới của .NET 10 chưa dùng.

---

## A. MỨC CAO

### A1. Bí mật ghi cứng trong repo công khai [KC]
Repo đang để công khai trên GitHub, nên các giá trị dưới đây coi như đã lộ:

| Vị trí | Nội dung |
|---|---|
| Module_CapKhoaDichVu.cs:18 | `MAT_KHAU_V1` (mật khẩu định dạng sao lưu v1) |
| Module_DinhDangKhoa.cs:55 | `KhoaUngDung` (khóa lớp ngoài của tệp .pmtdkey/.pmtdreq, base64) |
| Module_BaoMatAES.cs:894 | `KhoaV3CuDeDoc()` băm từ chuỗi cố định (chỉ để đọc Excel cũ) |
| Module_BaoMatAES.cs:881 | giá trị trả về mặc định của `LaySignatureHeThong()` khi lỗi |
| Program.cs | salt mutex cố định, tên máy nhà phát triển (không phải bí mật, mức thấp) |

Ảnh hưởng: ai có repo đều mở được lớp ngoài của tệp khóa/đề nghị cấp khóa (`KhoaUngDung`) và giải mã được bản sao lưu đời v1. Khóa dữ liệu chính không nằm trong exe (đã đúng hướng), nên rủi ro bị giới hạn ở các lớp này.

Cách xử lý (không đổi kiến trúc):
1. Chuyển repo sang **Private** (việc làm ngay, rẻ nhất).
2. `KhoaUngDung`: sinh khóa mới cho các tệp cấp sau, giữ khóa cũ chỉ để **đọc** (giống mô hình `KhoaV3CuDeDoc`). Thêm tiền tố phiên bản mới (ví dụ `PMTD-KHOAMAY|3`) để phân biệt.
3. `MAT_KHAU_V1`, `KhoaV3CuDeDoc`: đặt hạn gỡ (ví dụ sau khi mọi máy đã chuyển hết bản sao lưu/Excel cũ), ghi rõ trong nhật ký phát hành.
4. Lịch sử git vẫn giữ giá trị cũ, nên chỉ xóa trong mã là chưa đủ: cần xoay khóa (bước 2) chứ không chỉ xóa dòng.

### A2. Chuỗi kết nối ghép tay, bật Pooling trên csdl1 [KC]
`Module_BaoMatAES.cs:868`:
```csharp
using var conn = new SqliteConnection($"Data Source={path};Pooling=True;");
```
Vấn đề: (1) ghép chuỗi tay, đường dẫn có `;` hoặc `=` sẽ vỡ chuỗi; (2) `Pooling=True` giữ handle csdl1 sau `Dispose`, làm kẹt sao lưu/khôi phục/đổi tên tệp, trái với quy ước pooling:false của chính dự án; (3) đây là chỗ ghép tay **duy nhất** còn lại.

Thay thế (giữ nguyên tên hàm):
```csharp
private static string LaySignatureHeThong()
{
    if (!string.IsNullOrEmpty(_cachedSig)) return _cachedSig;
    try
    {
        string path = Module_DanduongGPS.DuongDanCSDL1;
        using var conn = Module_DanduongGPS.MoKetNoiDoc(path);   // khongTaoMoi + pooling:false
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT Key_1, Key_3 FROM Key_KhoiDong WHERE ID = 1";
        using var reader = cmd.ExecuteReader();
        if (reader.Read())
        {
            string k1 = reader.IsDBNull(0) ? "" : reader.GetValue(0)?.ToString() ?? "";
            string k3 = reader.IsDBNull(1) ? "" : reader.GetValue(1)?.ToString() ?? "";
            _cachedSig = k1 + k3;
        }
    }
    catch
    {
        // KHÔNG lưu giá trị mặc định vào bộ đệm: lỗi tạm thời (CSDL đang khôi phục) không được khóa cứng cả phiên
        return "SIG_MAC_DINH_2026_MEO_CAM";
    }
    return _cachedSig ?? string.Empty;
}
```
(Giá trị mặc định khi lỗi giữ nguyên để không đổi nghiệp vụ; xem A1 về việc thay nó.)

### A3. Khóa nằm trong field `public static` ghi được từ mọi nơi [KC]
`Module_DanduongGPS.cs:38-45`: 4 field `public static volatile string ..._KeyMaHoa` và 4 field `public static string ToiCanChuIVMeoCam*/ToiYeuMeoCam*`.
- Bất kỳ lớp nào cũng gán lại được (vô tình ghi đè = mất khả năng giải mã cả phiên).
- `string` bất biến, không xóa được khỏi RAM; bản dump bộ nhớ sẽ thấy khóa.

Cách sửa ít xâm lấn (giữ tên): đổi setter thành `private`/`internal` qua property, mọi chỗ đang đọc vẫn biên dịch được:
```csharp
private static volatile string _keyIV1 = string.Empty;
public static string ToiCanChuIVMeoCam1_KeyMaHoa { get => _keyIV1; private set => _keyIV1 = value; }
// làm tương tự cho 3 field _KeyMaHoa còn lại và 4 field ToiCanChuIVMeoCam*/ToiYeuMeoCam*
```
Nếu build báo lỗi ở chỗ nào đang gán từ ngoài thì đó chính là chỗ cần gom về một hàm nạp khóa trong Module_DanduongGPS. Lâu dài: giữ khóa dạng `byte[]` ghim (`GC.AllocateArray<byte>(..., pinned:true)`) và `ZeroMemory` khi đóng app, giống cách Module_CapKhoaDichVu đã làm. [SĐ: số chỗ gán từ ngoài chưa đếm hết]

---

## B. MỨC TRUNG BÌNH

### B1. Nhật ký mất `synchronous=NORMAL` ở mỗi lần ghi [KC]
`Module_NhatKy.cs:109-116` đặt `PRAGMA synchronous=NORMAL; temp_store=MEMORY` trên **một** kết nối lúc tạo bảng (Pooling=false). Nhưng `synchronous` và `temp_store` là thiết lập **theo kết nối** trong SQLite; hàm ghi lô (dòng 264-268) và `CleanupOldLogs` (dòng 446-459) mở kết nối mới nên chạy lại ở mặc định FULL. Mỗi 750 ms một lần fsync đầy đủ, tốn I/O ổ cứng, nhất là máy HDD.
(`journal_mode=WAL` thì lưu trong tệp nên vẫn giữ.)

Sửa: thêm ngay sau `conn.Open();` ở dòng 266 và dòng 448:
```csharp
using (var pr = conn.CreateCommand())
{
    pr.CommandText = "PRAGMA synchronous=NORMAL; PRAGMA temp_store=MEMORY;";
    pr.ExecuteNonQuery();
}
```
(`busy_timeout` không cần: Microsoft.Data.Sqlite tự chờ theo DefaultTimeout.)

### B2. Chưa có chính sách PRAGMA tập trung [KC số liệu, SĐ ảnh hưởng]
269 chỗ `new SqliteConnection(...)` so với 84 chỗ dùng `Module_KetNoiCSDL.MoKetNoi`. Các thiết lập theo kết nối (synchronous, cache_size, mmap_size) vì vậy rải rác, mỗi nơi một kiểu (ví dụ Form2_9:429 tự tăng cache/mmap).
Đề xuất: không sửa ồ ạt; khi chạm tới tệp nào thì chuyển sang `MoKetNoi`. Nếu muốn thống nhất, thêm tham số tùy chọn vào `MoKetNoi`, mặc định giữ hành vi cũ:
```csharp
public static SqliteConnection MoKetNoi(
    string? duongDan, bool chiDoc = false, bool khongTaoMoi = false, bool pooling = true,
    int thoiGianCho = 30, bool cacheChung = false, string? pragma = null)
{
    var cn = new SqliteConnection(ChuoiKetNoi(duongDan, chiDoc, khongTaoMoi, pooling, thoiGianCho, cacheChung));
    try
    {
        cn.Open();
        if (!string.IsNullOrEmpty(pragma))
        {
            using var cmd = cn.CreateCommand();
            cmd.CommandText = pragma;
            cmd.ExecuteNonQuery();
        }
        return cn;
    }
    catch
    {
        cn.Dispose();
        throw;
    }
}
```
Lưu ý: chỉ hạ `synchronous=NORMAL` cho CSDL đang ở WAL; ở chế độ DELETE thì NORMAL có rủi ro hỏng tệp khi mất điện. Hiện chỉ nhật ký và tệp lưu trữ năm cũ được đặt WAL [KC grep].

### B3. Package test còn của thời .NET 8 [KC]
`Tests/PhanMemThiDua2026.Tests.csproj`: Microsoft.NET.Test.Sdk 17.12.0, xunit.runner.visualstudio 2.8.2. Bản hiện có: Test.Sdk 18.13.0, runner 4.0.2 (hoặc chuyển xunit.v3 4.0.4 khi rảnh).
```xml
<PackageReference Include="Microsoft.NET.Test.Sdk" Version="18.13.0" />
<PackageReference Include="xunit" Version="2.9.3" />
<PackageReference Include="xunit.runner.visualstudio" Version="3.1.5" />
```
[SĐ: runner 3.1.x vẫn hỗ trợ xunit v2; runner 4.x có thể yêu cầu xunit.v3, cần thử build.]

### B4. Bản vá package app [KC qua api.nuget.org]
| Package | Đang dùng | Nên lên | Ghi chú |
|---|---|---|---|
| Microsoft.Data.Sqlite | 10.0.15 | 10.0.16 | ở lại nhánh 10.x (LTS), chưa lên 11 |
| BCrypt.Net-Next | 4.2.0 | 4.2.1 | có lib net10.0 |
| Krypton.Toolkit | 105.26.4.110 | 105.26.7.201 | cùng dòng 105, ít rủi ro; 110.x là dòng mới, chưa cần |
| ClosedXML / ExcelDataReader | 0.105.1 / 3.9.0 | giữ | chưa có bản ổn định mới hơn |

### B5. Cấu hình publish không nằm trong repo [KC]
`.gitignore` loại `*.pubxml`, CI chỉ build + test. Trong khi `PublishReadyToRun` chỉ bật khi có `RuntimeIdentifier`, và danh sách trắng tệp gốc (`Module_KhoiTaoCSDL.cs:1216-1231`) phụ thuộc đúng bố cục publish. Một máy khác publish sai tham số là R2R tắt âm thầm hoặc lệch danh sách trắng.
Sửa: đưa thẳng vào .csproj (không cần pubxml):
```xml
<PropertyGroup Condition="'$(Configuration)' == 'Release'">
  <RuntimeIdentifier>win-x64</RuntimeIdentifier>
  <SelfContained>true</SelfContained>
  <PublishReadyToRun>true</PublishReadyToRun>
  <SatelliteResourceLanguages>vi;en</SatelliteResourceLanguages>
</PropertyGroup>
```
và thêm bước `dotnet publish -c Release` vào `.github/workflows/build.yml` để mỗi lần đẩy mã đều kiểm được bố cục. [SĐ: giá trị SelfContained/single-file đúng với cách bạn đang phát hành, cần đối chiếu.]
`SatelliteResourceLanguages` bỏ được các thư mục ngôn ngữ thừa của package (giảm dung lượng bản cài).

### B6. Tính năng mới .NET 10: chặn chụp màn hình form nhạy cảm [KC tài liệu]
.NET 10 thêm `Form.ScreenCaptureMode` (Allow / HideContent / HideWindow). Hợp cho Form đăng nhập, Form_CapKhoa, form hồ sơ cá nhân:
```csharp
// trong constructor, sau InitializeComponent()
ScreenCaptureMode = ScreenCaptureMode.HideContent;
```
Phần mềm chụp màn hình/điều khiển từ xa sẽ thấy vùng đen. HideWindow cần Windows 10 2004 trở lên.

### B7. Giảm RAM bằng cấu hình GC thay vì ép GC [KC tài liệu, SĐ hiệu quả]
`Module_HieuNangGiaoDien.cs:721-776` (`Module_DonBoNhoRanh`) gọi `GC.Collect(2, Forced, blocking:false)` khi rảnh 20 s và RAM tăng >150 MB. Cách này chạy được, nhưng runtime có sẵn công tắc:
```xml
<ItemGroup>
  <RuntimeHostConfigurationOption Include="System.GC.ConserveMemory" Value="5" />
</ItemGroup>
```
(0-9, càng cao càng ưu tiên nén heap). Nên bật và đo lại; nếu đủ thì nới ngưỡng hoặc bỏ `Module_DonBoNhoRanh`.

### B8. Bật kiểm tra mã và kiểm lỗ hổng tường minh [KC]
.csproj chưa có `AnalysisLevel`, `NuGetAudit`, lock file. CI đang tự kiểm lỗ hổng bằng script pwsh, nên phần audit đã có; còn thiếu analyzer:
```xml
<AnalysisLevel>latest-recommended</AnalysisLevel>
<NuGetAuditMode>all</NuGetAuditMode>
<RestorePackagesWithLockFile>true</RestorePackagesWithLockFile>
```
Bật xong build một lần trên Windows sẽ ra danh sách cảnh báo WFDEV004/005/006 và CA thật, chính xác hơn rà bằng mắt.

---

## C. MỨC THẤP (dọn dẹp, tàn dư)

### C1. Tàn dư .NET 8 trong danh sách trắng tệp gốc [KC]
`Module_KhoiTaoCSDL.cs:1216-1231` còn: `D3DCompiler_47_cor3.dll`, `PenImc_cor3.dll`, `PresentationNative_cor3.dll`, `vcruntime140_cor3.dll`, `wpfgfx_cor3.dll`, `PhanMemThiDua2026.dll.config`. Đây là tệp WPF/bản publish cũ; tác giả giữ có chủ ý cho máy cập nhật từ bản cũ. Đề xuất: ghi chú ngày hết hạn, sau đó bỏ khỏi danh sách và cho dọn khi khởi động.

### C2. Gọi DPI thừa [KC]
`Program.cs:205-207`: `ApplicationConfiguration.Initialize()` đã áp `ApplicationHighDpiMode=PerMonitorV2` từ .csproj, nên `Application.SetHighDpiMode(HighDpiMode.PerMonitorV2)` ngay sau là thừa. Xóa dòng 207 (và comment liền trên).

### C3. Thuộc tính và chú thích cũ trong .csproj [KC]
- `TieredCompilation`, `TieredPGO` = true là mặc định từ .NET 8, comment dòng 40 vẫn ghi "mặc định .NET 8+". Có thể xóa hoặc sửa chú thích.
- Dòng 105 `<None Include="Module_BaoMatAES.cs" />` không có tác dụng (tệp vẫn được biên dịch qua glob) và gây nhầm trong Solution Explorer. Xóa.

### C4. Tệp không thuộc mã nguồn [KC]
`ChatGPT.txt` ở gốc repo là bài rà soát cũ, nhiều chỗ nói về net8 đã lỗi thời. Nên gỡ khỏi repo (hoặc chuyển vào thư mục docs/ và ghi rõ đã cũ).

### C5. Test ghi cứng TFM [KC]
`Tests/XuatCapPhatCSTDTests.cs:106`, `Tests/LoiTatDesktopTests.cs:89` ghép đường dẫn `bin\...\net10.0-windows`. Lần nâng .NET sau sẽ hỏng lại. Nếu đang tìm tệp của app chính, nên đọc từ `AppContext.BaseDirectory` hoặc chép tệp cần dùng vào thư mục test bằng `<None CopyToOutputDirectory>`. [SĐ: cần xem mục đích đường dẫn trong từng test]

### C6. `InvokeAsync` tự viết che hàm có sẵn [KC]
`Form3_9_ThiDua_TinhPhanLoaiThang.cs:491` tự viết `InvokeAsync(Action)` bằng `BeginInvoke + TaskCompletionSource`. Từ .NET 10, `Control.InvokeAsync` không còn là API thử nghiệm. Thay thân hàm, giữ tên và hành vi "hủy khi form đã đóng":
```csharp
private Task InvokeAsync(Action action)
{
    if (IsDisposed || !IsHandleCreated)
        return Task.FromCanceled(new CancellationToken(canceled: true));
    return base.InvokeAsync(action);
}
```

### C7. Rò rỉ Font khi phóng/thu chữ [KC]
`Form4_3_KhenThuong_TapThe.cs:893, 902, 913` và `Form4_5_KhenThuong_TapTheNamCu.cs:1209, 1219, 1230` gán `rtb.Font = new Font(...)` mà không giải phóng font cũ: mỗi lần bấm rò một handle GDI. Font gốc do Designer tạo riêng cho control này nên giải phóng an toàn. Thay 2 hàm click (Form4_3; Form4_5 làm y hệt):
```csharp
private void kryptonButton2_TangCoChuRichText_Click(object? sender, EventArgs e)
{
    var rtb = richTextBox1_NoiDungKhenThuong;
    Font cu = rtb.Font;
    if (cu.Size < 36.0f)
    {
        rtb.Font = new Font(cu.FontFamily, cu.Size + 2, cu.Style);
        if (!ReferenceEquals(cu, Font) && !ReferenceEquals(cu, Control.DefaultFont)) cu.Dispose();
        Module_CoChuVanBan.Ghi(Module_CoChuVanBan.KhoaKhenThuongTapThe, rtb.Font.Size);
    }
}
private void kryptonButton2_GiamCoChuRichText_Click(object? sender, EventArgs e)
{
    var rtb = richTextBox1_NoiDungKhenThuong;
    Font cu = rtb.Font;
    if (cu.Size > 8.0f)
    {
        rtb.Font = new Font(cu.FontFamily, cu.Size - 2, cu.Style);
        if (!ReferenceEquals(cu, Font) && !ReferenceEquals(cu, Control.DefaultFont)) cu.Dispose();
        Module_CoChuVanBan.Ghi(Module_CoChuVanBan.KhoaKhenThuongTapThe, rtb.Font.Size);
    }
}
```
Trong `ApDungCoChuDaLuu()` làm tương tự với dòng `rtb.Font = new Font(...)`. Các chỗ cùng kiểu: `Form2_2:1006` (`style.Font = new Font(dgv.Font, Bold)`, nên tạo 1 lần và giữ ở field), `Module_GiaoDien_2_8:160` (tạo font cho từng ToolStripItem, nên dùng chung một font tĩnh).

### C8. `async void` không phải event handler, không có try [KC]
Khoảng 15 hàm: Module_ManifestCSDL.cs:204, Module_ThanhTienTrinh.cs:83, Form3_14:452 và 509, Form2_2:464, Form6_13:65, Form7_7:301, Form3_7:260, Module_NapKetQuaTuDonVi:520, Form2_9:734, Form_CapKhoa:101, Form3_5:487, Form6_1:663 và 1202. Ngoại lệ ném sau `await` đi về `Application.ThreadException` nên app không sập (đã có bẫy toàn cục), nhưng người dùng thấy hộp lỗi chung thay vì thông báo đúng ngữ cảnh. Bọc thân hàm bằng `try { ... } catch (Exception ex) { Module_NhatKy...; thông báo }` theo cách các form khác đang làm. Đổi sang `async Task` khi hàm không phải event handler.

### C9. Đọc cột theo tên trong vòng lặp [KC]
Khoảng 135 chỗ `reader["TenCot"]`; ví dụ `Module_XuatTongHop.cs:345-349` tra tên cột cho từng dòng. Lấy chỉ số một lần trước vòng lặp:
```csharp
int iMa = reader.GetOrdinal("MaCB"), iTen = reader.GetOrdinal("HoTen");
while (reader.Read())
{
    string ma = reader.IsDBNull(iMa) ? "" : reader.GetString(iMa);
    string ten = reader.IsDBNull(iTen) ? "" : reader.GetString(iTen);
    ...
}
```
(Tên cột minh họa; chỉ đáng làm ở các vòng lặp nhiều dòng như xuất tổng hợp.)

### C10. Các tối ưu nhỏ khác [KC số liệu, SĐ lợi ích]
- 165 `DllImport`, 0 `LibraryImport`: chuyển dần sang `[LibraryImport]` (sinh mã marshal lúc biên dịch, khởi động nhanh hơn chút, an toàn trim). Làm khi chạm tệp, không cần làm hết.
- 10 Regex (2 `new Regex`, 8 static), 0 `[GeneratedRegex]`: đổi các Regex tĩnh sang `[GeneratedRegex]` để bỏ chi phí dựng lúc chạy.
- 20 `static readonly Dictionary` và 21 HashSet chỉ đọc: những bảng tra không đổi sau khởi tạo có thể dùng `FrozenDictionary`/`FrozenSet` (tra nhanh hơn).
- Kéo thả `Form2_3:1372/1433` dùng `e.Data?.GetData(DinhDangKeoDong) is not int`; có thể đổi sang `e.Data.TryGetData<int>(DinhDangKeoDong, out int id)` (API mới, kiểu an toàn). Hiện chưa có lời gọi nào thuộc nhóm bị WFDEV005 đánh dấu (chỉ dùng `Clipboard.SetText/GetText` và `IDataObject.GetData`).
- Không có override `Form.OnClosing/OnClosed` (WFDEV004 không ảnh hưởng).
- Không đề xuất `Application.SetColorMode(System)` (chế độ tối của WinForms .NET 10): Krypton tự vẽ giao diện nên dễ lệch màu.
- `Program.cs:561-565` `GiuLuongNenKhongCho` dùng `Thread.Sleep(Infinite)` trên luồng nền khi có lỗi không bắt được: là cách chặn sập có chủ ý, nhưng để luồng treo mãi; chấp nhận được, ghi nhận để theo dõi.

---

## D. Những điểm đã tốt, không cần sửa
- `System.Threading.Lock`, `volatile` cho double-checked locking, ghi nền bằng hàng đợi.
- Module_BaoMatAES: ThreadLocal Aes, ArrayPool, stackalloc, AesGcm v5/v6, ZeroMemory.
- Multicore JIT, ReadyToRun, làm nóng song song, bảo trì nền ở mức ưu tiên thấp.
- Các lệnh insert hàng loạt đã tạo lệnh và tham số một lần ngoài vòng lặp (Module_NapKetQuaTuDonVi:226, Module_DongBo:396, Form5_2:1495...).
- Các chỗ chờ đồng bộ trên UI (Form1_1:166, Form2_3:1107/1888) là có chủ ý, có WaitCursor, chuỗi ghi chạy trên TaskScheduler.Default nên không deadlock.
- CI ghim SHA action, tự kiểm lỗ hổng NuGet.

## E. Thứ tự làm đề xuất
1. A1 (repo private + kế hoạch xoay khóa), A2, B1: sửa nhỏ, lợi ích lớn.
2. A3, B4, B3, C7, C2, C3, C4.
3. B5, B8 rồi build một lần trên Windows để lấy danh sách cảnh báo thật.
4. B6, B7, C1, C6, C8, C9, C10 dần dần khi chạm tệp.

## Nguồn tài liệu đã đối chiếu
- What's new in Windows Forms for .NET 10 (learn.microsoft.com/dotnet/desktop/winforms/whats-new/net100): ScreenCaptureMode, SetColorMode/ShowAsync hết experimental, WFDEV004/005/006, clipboard JSON.
- Control.InvokeAsync (learn.microsoft.com/dotnet/api/system.windows.forms.control.invokeasync).
- What's new in .NET 10 libraries (learn.microsoft.com/dotnet/core/whats-new/dotnet-10/libraries).
- GC config: System.GC.ConserveMemory (learn.microsoft.com/dotnet/core/runtime-config/garbage-collector).
- SQLite PRAGMA synchronous/temp_store là thiết lập theo kết nối (sqlite.org/pragma.html).
- Phiên bản package: api.nuget.org, đọc ngày 13-12-2026.
