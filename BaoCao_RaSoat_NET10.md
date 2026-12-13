# **Nghiên cứu tối ưu xuất Excel cho PhanMemThiDua2026**

Mục tiêu không chỉ là làm lệnh xuất Excel chạy nhanh hơn, mà phải tối ưu toàn bộ đường đi dữ liệu:

**SQLite → lấy dữ liệu → xử lý/giải mã → tạo workbook → ghi định dạng → lưu file → thông báo hoàn tất.**

Một điểm quan trọng: không nên mặc định rằng cứ dùng `async`, `Parallel.For`, `ArrayPool` hay tăng số luồng là Excel sẽ xuất nhanh hơn. Có những đoạn cần chạy nền để giao diện không bị đơ; có đoạn nên xử lý tuần tự để tránh tranh chấp RAM; và có đoạn cần giảm số lần tạo ô/định dạng mới để giảm thời gian đáng kể.

Tôi sẽ đối chiếu hướng tối ưu với công nghệ xuất Excel và mã nguồn hiện tại, đặc biệt là ClosedXML, thay vì đề xuất thay thư viện một cách máy móc.

## **1. Những gì mã nguồn hiện tại đã làm tốt**

Tôi đã đối chiếu mã nguồn trên nhánh mặc định tại commit `7d71bf9` và thấy dự án đã có một số tối ưu xuất Excel khá đáng kể. Vì vậy, không nên đánh giá rằng hệ thống đang xuất Excel theo kiểu cũ hoàn toàn.

| Thành phần                              | Kỹ thuật hiện có                                                 | Nhận xét                                 |
| --------------------------------------- | ---------------------------------------------------------------- | ---------------------------------------- |
| `Module_ExcelAnToan.NapDong()`          | Dùng `InsertData()` thay cho gán từng ô                          | Đúng hướng, giảm thao tác lặp            |
| `NapDongLuoi()`                         | Đưa dữ liệu từ `IEnumerable` vào ClosedXML theo kiểu lazy        | Tốt, giảm danh sách trung gian           |
| `DatDoRongCot()`                        | Tự tính độ rộng, tránh `AdjustToContents()` trên toàn bộ dữ liệu | Đúng hướng                               |
| `ApKieuKhoi()`                          | Tái sử dụng kiểu ô theo nhóm                                     | Có tiềm năng giảm chi phí định dạng      |
| `TuCoDongNhanh()`                       | Gom các dòng có cùng chữ ký chiều cao                            | Tối ưu chuyên sâu, nhưng cần kiểm thử kỹ |
| `LuuAnToan()`                           | Ghi tệp tạm, xác minh ZIP/XLSX, sau đó thay thế tệp đích         | Ưu tiên độ an toàn dữ liệu               |
| `MauMoSong` trong `Module_XuatPhanLoai` | Mở workbook mẫu song song với đọc CSDL                           | Che giấu một phần thời gian chờ          |

Đặc biệt, `Module_XuatNhapDuLieuThiDua` đã có luồng đọc SQLite → giải mã → tạo từng dòng bằng iterator → `NapDongLuoi()`. Đây là một nền tảng tốt để tiếp tục tối ưu, không cần viết lại toàn bộ hệ thống.

## **2. Điểm nghẽn đáng ưu tiên nhất: bộ nhớ khi lưu workbook**

Ưu tiên P1 – cần benchmark và kiểm tra thiết kế

Trong `Module_ExcelAnToan.LuuAnToan()`, quy trình hiện tại có dạng:

1. ClosedXML dựng workbook trong bộ nhớ.
2. `wb.SaveAs(bo)` ghi toàn bộ XLSX vào `MemoryStream`.
3. Mở `FileStream` cho tệp tạm.
4. `bo.CopyTo(fs)` sao chép nội dung từ RAM xuống đĩa.
5. Đọc lại gói ZIP để xác minh.
6. Thay thế tệp đích.

Cách này an toàn, nhưng có một chi phí: trong thời gian lưu, RAM phải giữ cả workbook nội bộ lẫn bộ đệm XLSX đã nén. Ngoài ra còn có bộ đệm I/O và các đối tượng tạm do quá trình ghi tạo ra.

**Đề xuất nghiên cứu: ghi trực tiếp vào tệp tạm bằng FileStream, sau đó xác minh và thay thế nguyên tử.**

Luồng dự kiến:

```
Workbook
   │
   ▼
FileStream (tệp .tmp cùng thư mục)
   │
   ▼
Flush + đóng luồng
   │
   ▼
Xác minh gói XLSX
   │
   ▼
File.Replace / File.Move
```

Không có nghĩa là phải bỏ `LuuAnToan()`. Nên giữ nguyên giao diện hàm hiện tại, bổ sung một đường ghi trực tiếp có kiểm soát và chỉ chuyển sang dùng sau khi kiểm thử:

- Workbook có được lưu đầy đủ khi ghi trực tiếp không?
- Có thể mở lại file bằng ClosedXML và Excel không?
- Có giữ được `.xlsx`, `.xlsm` và các mẫu hiện tại không?
- Nếu lưu thất bại, tệp cũ có còn nguyên không?
- Có phát sinh lỗi khi workbook được lưu lần thứ hai không?

Lưu ý: mã nguồn hiện có giải thích việc giữ `MemoryStream` để hỗ trợ trường hợp workbook còn được lưu lại. Vì vậy, không nên thay tất cả bằng `FileStream` ngay. Cần phân loại nơi gọi: workbook chỉ lưu một lần và workbook có khả năng lưu nhiều lần. Đây là tối ưu có khả năng giảm đỉnh RAM, nhưng phải đo trước khi kết luận.

Một chi tiết khác: `ThuXuatVaoRam()` dùng `noiDung.ToArray()`, tạo thêm một bản sao toàn bộ nội dung XLSX. Đường này chỉ phục vụ kiểm thử giao diện theo chú thích hiện tại, không phải luồng xuất thông thường; không nên nhầm nó với chi phí RAM của người dùng cuối.

## **3. Giảm dữ liệu trung gian trước khi đưa vào Excel**

Ưu tiên P1 – tối ưu RAM

Tôi thấy một điểm đáng chú ý trong `Module_HoTroLuuDataTheoNamCu.XuatExcelLichSuCore()`:

```
var dongDuLieu = new List<object?[]>(rowCount);

for (int r = 0; r < rowCount; r++)
{
    int actualIndex = filteredIndexes[r];
    var d = new object?[colCount];
    d[0] = r + 1;

    for (int c = 0; c < layCot.Length; c++)
        d[c + 1] = layCot[c](actualIndex);

    dongDuLieu.Add(d);
}

Module_ExcelAnToan.NapDong(
    ws, excelStartRow + 1, 1, dongDuLieu);
```

Đoạn này tạo trước toàn bộ danh sách `object[]`, sau đó mới đưa vào workbook. Trong khi đó, ClosedXML còn phải giữ các ô và dữ liệu của workbook để ghi ra tệp.

**Hướng cải tiến:** chuyển sang iterator và dùng `NapDongLuoi()`:

```
IEnumerable<object?[]> TaoDongDuLieu()
{
    for (int r = 0; r < rowCount; r++)
    {
        int actualIndex = filteredIndexes[r];
        var dong = new object?[colCount];

        dong[0] = r + 1;

        for (int c = 0; c < layCot.Length; c++)
            dong[c + 1] = layCot[c](actualIndex);

        yield return dong;
    }
}

Module_ExcelAnToan.NapDongLuoi(
    ws,
    excelStartRow + 1,
    1,
    TaoDongDuLieu());
```

Đây là ví dụ hướng thay đổi, chưa phải bản vá có thể đưa thẳng vào dự án: cần kiểm tra đầy đủ cách xử lý dòng rỗng, kiểu dữ liệu và thời điểm sử dụng `rowCount`.

Lợi ích:

- Không phải giữ đồng thời một danh sách lớn các mảng dòng trung gian.
- Tạo từng dòng khi ClosedXML yêu cầu.
- Giảm áp lực bộ nhớ khi xuất danh sách dài.
- Tận dụng luôn hàm `NapDongLuoi()` đã có.

Tuy nhiên, cần hiểu đúng: **iterator không biến ClosedXML thành thư viện xuất Excel streaming hoàn toàn**. ClosedXML vẫn phải lưu mô hình workbook trong RAM. Nó chỉ loại bỏ một phần dữ liệu trung gian.

### **Các vị trí nên kiểm tra tiếp**

| Vị trí                                     | Hiện trạng tôi tìm thấy                              | Hướng tối ưu                                                                          |
| ------------------------------------------ | ---------------------------------------------------- | ------------------------------------------------------------------------------------- |
| `Module_HoTroLuuDataTheoNamCu.cs`          | Tạo `List<object?[]>`                                | Chuyển sang iterator                                                                  |
| `Form2_10_PhanLoai_CBCSTrongDienQuanLy.cs` | Có danh sách model rồi mới chiếu sang dữ liệu Excel  | Xem có thể xuất từ snapshot hiện tại mà không tạo thêm danh sách trung gian hay không |
| `Module_XuatNhapDuLieuThiDua.cs`           | Đã đọc SQLite bằng `SqliteDataReader`, tạo dòng lười | Giữ kiến trúc này                                                                     |
| `Module_ExcelAnToan.cs`                    | Đã có `NapDong`, `NapDongLuoi`                       | Chuẩn hóa thành bộ công cụ xuất chung                                                 |

Không nên xóa `List<CBCSQuanLyModel>` trong Form2_10 một cách máy móc. Nếu người dùng đang xuất danh sách đã lọc, sắp xếp hoặc chỉnh sửa trên giao diện thì phải giữ đúng snapshot dữ liệu mà họ nhìn thấy.

## **4. Tối ưu định dạng Excel – giảm số thao tác trên từng ô**

Đây là một trong những nơi có thể tăng tốc mà không cần thay thư viện.

### **4.1. Đặt định dạng cấp Sheet trước khi ghi dữ liệu**

Dự án đã thực hiện đúng cách này ở `Module_XuatNhapDuLieuThiDua.TaoWorkbookDanhSach()`:

```
var ws = wb.Worksheets.Add("DanhSach");

ws.Style.Font.FontName =
    Module_HeThong.Font_Times_New_Roman;

ws.Style.Font.FontSize = 13;
```

Nên tiếp tục áp dụng nguyên tắc:

- Đặt font mặc định của Sheet trước khi nạp dữ liệu.
- Đặt định dạng số cho cả cột nếu toàn cột có cùng quy tắc.
- Đặt căn lề theo vùng, không gán từng ô.
- Dùng một số kiểu định dạng dùng chung.
- Hạn chế tạo hàng nghìn biến thể `XLStyle`.

### **4.2. Không dùng&#x20;**`AdjustToContents()`**&#x20;tràn lan**

Dự án đã có `DatDoRongCot()` và `TuCoDongNhanh()` để giảm chi phí đo kích thước nội dung.

Đây là hướng đáng giữ.

Với báo cáo có cấu trúc ổn định, nên ưu tiên độ rộng cột định trước. Ví dụ, cột Số hiệu có thể đặt cố định; cột Họ và tên có giới hạn; cột Ghi chú có độ rộng tối đa.

Không cần đo lại từng ô của hàng chục nghìn dòng sau khi đã biết cấu trúc biểu mẫu.

### **4.3. Kiểm tra lại tối ưu định dạng bằng Reflection**

Trong `Module_ExcelAnToan.ApKieuKhoi()`, dự án lấy thuộc tính nội bộ `StyleValue` của `ClosedXML.Excel.XLCell` thông qua Reflection.

Đây là kỹ thuật tối ưu chuyên sâu, nhưng có nhược điểm:

- Phụ thuộc cấu trúc nội bộ của ClosedXML.
- Có thể thay đổi khi nâng cấp thư viện.
- Nếu thuộc tính vẫn tồn tại nhưng thay đổi ý nghĩa, fallback hiện tại chưa chắc phát hiện được.

Tôi đề xuất giữ kỹ thuật này trong ngắn hạn, nhưng bổ sung kiểm thử đối chiếu kết quả định dạng với cách dùng `Range.Style` thông thường. Mỗi lần nâng ClosedXML phải chạy lại bộ kiểm thử đó.

Không nên loại bỏ chỉ vì nó dùng Reflection; cũng không nên coi nó là API ổn định.

## **5. Có nên thay ClosedXML bằng công nghệ xuất Excel mới hơn?**

Đây là hướng đáng nghiên cứu nhất về lâu dài.

Hiện tại dự án dùng `ClosedXML 0.105.1`. ClosedXML rất tiện khi phải tạo workbook có nhiều định dạng, biểu mẫu, vùng gộp, công thức, trang in và mẫu Excel có sẵn.

Nhưng nếu chỉ xuất hàng chục nghìn dòng dữ liệu dạng bảng, mô hình workbook đầy đủ có thể tốn RAM không cần thiết.

Có ba hướng đáng thử:

[Bot Verification](https://images.openai.com/static-rsc-4/sqy93wtHF8u1Bs8DC5knQ6u39lWXIl-Va3RugO6xOst4Q8Y1uRYMDaaji_x9xkq3nfdtyvJD5fe70GSGeIe43Ff-dYVhLd7IaeYKp71L6zIz3hH1R2uLyA7DcI1FtFR6p_OhjQHmuqPbijGOdXCNM7vxb9i4TETOTda3yY0FaqA?purpose=inline)

**A. MiniExcel – xuất dữ liệu dạng bảng**

Nên thử nghiệm trước

- Thiết kế theo hướng xử lý dữ liệu từng dòng.
- Hỗ trợ `IEnumerable` lazy.
- Phù hợp xuất danh sách lớn, ít định dạng phức tạp.
- Có thể giữ riêng ClosedXML cho các biểu mẫu phức tạp.

Tài liệu: [MiniExcel](https://github.com/mini-software/MiniExcel/blob/master/src/README.md?utm_source=chatgpt.com).

[TSM - Getting started with OpenXML](https://images.openai.com/static-rsc-4/vmHpxYFEEDxtfx9Pm-NeAsTMmCeM12gde2zZukzIFa5qHTsQ64o8ORfFwP4KcQFXwkqBqXagGYUizQagbV0PzY3L3F4lgr7qcO3-GLL2EWBddPitmrp7yZT92F9P483TNRHprnrtkWbsBIguvBu3y0ufjaUP-dLS265sYeovink?purpose=inline)

**B. Open XML SDK – ghi Excel theo kiểu streaming**

Tiềm năng RAM tốt nhất cho bảng lớn

- Dùng `OpenXmlWriter` để ghi tuần tự từng phần của worksheet.
- Không phải giữ toàn bộ cây XML của sheet trong RAM.
- Kiểm soát sâu cấu trúc XLSX.
- Đổi lại, code phức tạp hơn và phải tự quản lý nhiều chi tiết định dạng.

Microsoft: [SAX và xử lý worksheet lớn](https://learn.microsoft.com/en-us/office/open-xml/spreadsheet/how-to-copy-a-worksheet-with-sax?utm_source=chatgpt.com).

[Working with Excel files in .NET: OpenXML vs EPPlus vs ClosedXML](https://images.openai.com/static-rsc-4/0go0bDPAtcGmw-r52zLzjXwtYM8r5Vf6iNESXeC2Kd3HwicSKWwLKoWT9y3Z6a_BFLZBiXsSt2Fodudvsx6_zdbhZ2UzmRkz4PEuZJp7MWIBfLGBBQ0CI8DqXNEhlVzFbCHqSJ-Ctx5Lt5z63knjGS8cmGMeum3t-GUhRGjJEyU?purpose=inline)

**C. Tiếp tục ClosedXML – tối ưu có chọn lọc**

Ít rủi ro nhất

- Giữ nguyên các biểu mẫu hiện tại.
- Không phải viết lại logic định dạng, công thức, in ấn.
- Tập trung tối ưu luồng dữ liệu, RAM, lưu tệp và định dạng.

### **Số liệu tham khảo để thấy sự khác biệt**

Một bộ benchmark độc lập chạy trên .NET 10, với ClosedXML 0.105.1, MiniExcel 2.0.0 và Open XML SDK 3.5.1, có kết quả ở phép thử tạo workbook và lưu:

| Thư viện     | Thời gian trong phép thử |
| ------------ | ------------------------ |
| MiniExcel    | 58 ms                    |
| Open XML SDK | 157 ms                   |
| ClosedXML    | 376 ms                   |

Nguồn: [XLBench – kết quả benchmark](https://jafin.github.io/XLBench/charts.html?utm_source=chatgpt.com).

Đây là phép thử tổng quát, không phải phép đo trên dữ liệu thi đua hoặc các biểu mẫu thực tế của dự án. Không thể lấy tỷ lệ này để khẳng định phần mềm sẽ nhanh hơn 6 lần nếu chuyển thư viện.

Microsoft cũng giải thích rằng mô hình DOM có thể phải nạp cả phần XML vào RAM, trong khi SAX cho phép đọc/ghi tuần tự từng phần.&#x20;

[image](https://www.google.com/s2/favicons?domain=https://learn.microsoft.com\&sz=32)

Microsoft Learn+1



**Kiến trúc tôi khuyến nghị:**

| Nhóm chức năng                                          | Công nghệ                                            |
| ------------------------------------------------------- | ---------------------------------------------------- |
| Xuất danh sách CBCS lớn, dữ liệu bảng đơn giản          | Thử nghiệm MiniExcel hoặc Open XML streaming         |
| Báo cáo tổng hợp, khen thưởng, biểu mẫu nhiều định dạng | Giữ ClosedXML                                        |
| Phiếu, biểu mẫu có công thức, trang in và mẫu có sẵn    | Giữ ClosedXML                                        |
| Các chức năng đang hoạt động ổn định                    | Không thay thư viện nếu chưa chứng minh được lợi ích |

Như vậy, có thể sử dụng hai cơ chế xuất Excel trong cùng phần mềm mà không cần chuyển đổi toàn bộ.

## **6. Tận dụng RAM và CPU của .NET 10 đúng cách**

Đây là các kỹ thuật nên áp dụng có chọn lọc.

| Kỹ thuật                | Tác dụng                                                | Đề xuất                                                     |
| ----------------------- | ------------------------------------------------------- | ----------------------------------------------------------- |
| `ArrayPool<T>`          | Tái sử dụng mảng tạm, giảm cấp phát                     | Dùng trong xử lý buffer I/O hoặc chuyển đổi dữ liệu phù hợp |
| `IAsyncEnumerable<T>`   | Đọc dữ liệu bất đồng bộ theo từng phần                  | Hữu ích khi nguồn dữ liệu thực sự hỗ trợ async              |
| `CancellationToken`     | Hủy tác vụ xuất khi người dùng yêu cầu                  | Nên bổ sung                                                 |
| `ValueTask`             | Giảm cấp phát trong một số API bất đồng bộ thường xuyên | Không đáng ưu tiên cho một lần xuất Excel                   |
| `Span<T>` / `Memory<T>` | Xử lý buffer hiệu quả, giảm sao chép                    | Dùng ở tầng xử lý dữ liệu phù hợp                           |
| `Channel<T>`            | Pipeline có giới hạn số phần tử chờ                     | Chỉ cần khi có luồng xử lý song song thực sự                |
| `GC.GetGCMemoryInfo()`  | Theo dõi trạng thái GC và bộ nhớ                        | Nên dùng trong benchmark                                    |

### **Không nên lạm dụng Parallel.For**

Workbook ClosedXML không nên được nhiều luồng cùng ghi đồng thời.

Không nên làm kiểu:

```
Parallel.For(0, soDong, i =>
{
    ws.Cell(i + 1, 1).Value = ...;
});
```

Cách này không đảm bảo an toàn luồng và có thể khiến workbook lỗi hoặc kết quả không nhất quán.

Nếu phần giải mã dữ liệu thực sự tốn thời gian, có thể thử pipeline:

```
SQLite Reader
     │
     ▼
Giải mã / chuyển đổi dữ liệu
     │
     ▼
Hàng đợi có giới hạn
     │
     ▼
Một luồng duy nhất ghi ClosedXML
     │
     ▼
Lưu Excel
```

Nhưng với dữ liệu khoảng 10.000 người, cần benchmark trước. Pipeline có hàng đợi cũng tạo thêm bộ đệm, có thể làm tăng RAM nếu thiết kế không tốt.

### **Không ép GC thu gom sau mỗi lần xuất**

Tôi không đề xuất thêm:

```
GC.Collect();
GC.WaitForPendingFinalizers();
```

sau mỗi lần xuất Excel.

Việc ép thu gom có thể gây dừng chương trình và làm thao tác tiếp theo chậm hơn. Nên để GC hoạt động tự nhiên, sau đó đo bộ nhớ trước và sau khi workbook được `Dispose`.

## **7. Một vấn đề kiến trúc khác: nhiều tác vụ xuất cùng lúc**

Trong `Module_ExcelAnToan`, có:

```
private static readonly Lock _khoaLuu = new();
```

và `LuuAnToan()` khóa toàn bộ phần lưu.

Khóa này giúp tránh một số xung đột, nhưng cần kiểm tra trường hợp người dùng xuất từ hai biểu mẫu khác nhau:

- Workbook thứ nhất đã được dựng và đang chờ lưu.
- Workbook thứ hai cũng đã được dựng và đang chờ khóa.
- Cả hai workbook đều giữ dữ liệu trong RAM.

Như vậy, dù thao tác lưu bị tuần tự hóa, đỉnh RAM vẫn có thể tăng vì các workbook đã được tạo trước khi vào khóa.

**Đề xuất:** xây dựng một `Module_DieuPhoiXuatExcel` dùng `SemaphoreSlim` để kiểm soát số tác vụ xuất đồng thời. Với máy cấu hình thấp, giới hạn một tác vụ xuất nặng tại một thời điểm là lựa chọn an toàn. Không cần mặc định khóa mọi loại xuất nhỏ.

Cần phân biệt:

- Giới hạn số tác vụ dựng workbook.
- Giới hạn số tác vụ ghi tệp.
- Khóa theo đường dẫn tệp đích để tránh hai tác vụ ghi cùng một tệp.

Ba vấn đề này không nên gộp thành một khóa toàn cục duy nhất.

## **8. Kế hoạch triển khai tôi đề xuất**

Không thay đổi toàn bộ cùng lúc. Nên triển khai theo thứ tự sau:

## **Giai đoạn 1 – Tối ưu ngay trên ClosedXML**

Ưu tiên cao

- Đo thời gian riêng từng giai đoạn xuất.
- Thử ghi trực tiếp vào tệp tạm bằng FileStream.
- Loại bỏ danh sách `object[]` trung gian ở các luồng phù hợp.
- Rà soát các vòng lặp định dạng từng ô.
- Kiểm tra các lần gọi `AdjustToContents()`.
- Giới hạn số tác vụ xuất đồng thời.\
  ## **Giai đoạn 2 – Tối ưu trải nghiệm**
- Thêm tiến trình xuất theo các giai đoạn: chuẩn bị, lấy dữ liệu, dựng Excel, lưu, xác minh.
- Thêm `CancellationToken` cho các giai đoạn có thể hủy.
- Không để giao diện WinForms bị khóa khi xuất.
- Chỉ mở Explorer sau khi tệp đã lưu thành công.\
  ## **Giai đoạn 3 – Thử nghiệm công nghệ mới**
- Tạo benchmark MiniExcel.
- Tạo benchmark Open XML SDK với `OpenXmlWriter`.
- So sánh RAM cực đại và thời gian với ClosedXML.
- Chỉ chuyển những loại báo cáo có lợi ích rõ ràng.\
  ## **Giai đoạn 4 – Kiểm thử phát hành**
- Kiểm tra mẫu Excel cũ, công thức, định dạng và trang in.
- Kiểm tra tên tiếng Việt, ký tự đặc biệt và số hiệu có số 0 đầu.
- Kiểm tra lỗi ghi tệp, tệp đang mở và ổ USB.
- Kiểm tra xuất liên tiếp nhiều lần, RAM có tăng không hồi phục không.
- Kiểm tra trên máy cấu hình thấp.

## **9. Bộ benchmark cần có trước khi sửa hàng loạt**

Tôi muốn dự án có một bộ kiểm thử hiệu suất độc lập, không dùng số liệu cảm tính.

Các mốc dữ liệu:

| Quy mô            | Số dòng | Số cột |
| ----------------- | ------- | ------ |
| Nhỏ               | 1.000   | 11     |
| Vừa               | 5.000   | 11     |
| Mục tiêu hiện tại | 10.000  | 11     |
| Lớn               | 25.000  | 15     |
| Stress test       | 100.000 | 15     |

Đo riêng các chỉ số:

- Thời gian lấy dữ liệu.
- Thời gian giải mã.
- Thời gian đưa dữ liệu vào workbook.
- Thời gian định dạng.
- Thời gian `SaveAs`.
- Thời gian xác minh và thay thế tệp.
- RAM cực đại trong toàn bộ tác vụ.
- Tổng lượng cấp phát bộ nhớ.
- Số lần GC Gen 0, Gen 1, Gen 2.
- Dung lượng XLSX sau khi lưu.

Nên chạy cả lượt đầu tiên và các lượt tiếp theo để tách chi phí JIT/warm-up khỏi hiệu suất thực tế. Benchmark phải dùng cùng dữ liệu, cùng số cột, cùng định dạng, cùng máy tính và cùng điều kiện lưu.

## **Kết luận kỹ thuật**

Tôi không khuyến nghị chuyển toàn bộ dự án khỏi ClosedXML ngay. Mã nguồn đã có những tối ưu tốt như `InsertData`, iterator, tính độ rộng cột riêng, tối ưu chiều cao dòng và lưu tệp an toàn.

Ba việc đáng làm trước nhất là:

1. **Giảm đỉnh RAM khi lưu:** thử nghiệm đường ghi trực tiếp vào tệp tạm, tránh giữ thêm bản XLSX lớn trong `MemoryStream`.
2. **Giảm dữ liệu trung gian:** sửa những luồng còn tạo `List<object[]>` lớn trước khi nạp vào workbook.
3. **Tách loại xuất:** giữ ClosedXML cho biểu mẫu phức tạp, thử MiniExcel hoặc Open XML streaming cho danh sách lớn, ít định dạng.

Điều tôi đặc biệt muốn tránh là đổi thư viện chỉ để đạt một con số benchmark đẹp, nhưng lại làm sai biểu mẫu thi đua, mất định dạng, sai công thức hoặc ảnh hưởng dữ liệu đang sử dụng.

**Bước tiếp theo hợp lý nhất là lập một bản thiết kế kỹ thuật và danh sách sửa đổi cụ thể theo từng file, từng phương thức, có mức độ ưu tiên và tiêu chí kiểm thử trước/sau.** Như vậy có thể giao cho Claude Code triển khai từng phần mà không phá vỡ cấu trúc hiện tại của PhanMemThiDua2026.&#x20;

