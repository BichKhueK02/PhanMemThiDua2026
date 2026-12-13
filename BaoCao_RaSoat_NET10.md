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

## **1. Tôi đã đọc mã xuất Excel trên GitHub — có nền tảng tối ưu khá tốt**

Tôi đã truy cập mã nguồn ở commit `7d71bf9dfaf53378946b172905a82f60b86b0bc1`, tập trung vào:

- `Module_ExcelAnToan.cs`
- `Module_XuatNhapDuLieuThiDua.cs`
- `Module_XuatPhanLoai.cs`
- `Module_XuatTongHop.cs`
- `Form3_10_ThiDua_XuatExcelTinhToan.cs`
- `PhanMemThiDua2026.csproj`

Nhận xét quan trọng: dự án **đã áp dụng một số kỹ thuật hiệu suất đáng kể**, không phải đang xuất Excel theo kiểu gán từng ô đơn giản.

### **Những điểm đang làm đúng**

| Kỹ thuật hiện có | Tác dụng                                                                 |
| ---------------- | ------------------------------------------------------------------------ |
| `Task.Run`       | Đưa phần dựng Excel ra luồng nền, tránh khóa giao diện                   |
| `InsertData`     | Ghi dữ liệu theo khối thay vì gán từng ô                                 |
| `NapDongLuoi`    | Nhận `IEnumerable` lười, tránh tạo thêm một `List` trung gian ở phía gọi |
| `ApKieuKhoi`     | Giảm số lần tính toán kiểu ô khi định dạng vùng lớn                      |
| `DatDoRongCot`   | Dùng độ rộng cột định trước, tránh đo từng ô bằng `AdjustToContents`     |
| `TuCoDongNhanh`  | Tái sử dụng kết quả đo chiều cao cho các dòng có cùng đặc điểm           |
| `GiaiMaCache`    | Tránh giải mã lặp lại cùng một chuỗi trong phạm vi lần xuất              |
| `LamNongLuu`     | Làm nóng đường lưu ClosedXML để giảm độ trễ lần xuất đầu                 |
| `LuuAnToan`      | Ghi tệp tạm, xác minh gói XLSX rồi mới thay thế tệp đích                 |

Đặc biệt, `Module_XuatNhapDuLieuThiDua.DocDanhSachVaoSheet()` đã đọc SQLite bằng `SqliteDataReader`, giải mã từng dòng rồi chuyển thành `IEnumerable<object?[]>` để nạp vào sheet. Đây là hướng tốt hơn nhiều so với đọc toàn bộ thành `List<CBCSModel>` rồi mới ghi Excel.

`Form3_10_ThiDua_XuatExcelTinhToan` cũng đã chụp dữ liệu từ `DataView` thành DTO trước khi chạy nền. Cách này đúng về an toàn đa luồng: không để luồng nền truy cập trực tiếp vào đối tượng giao diện.

## **2. Các điểm tôi cho rằng còn dư địa tối ưu lớn**



Ưu tiên cao

**A. Bộ nhớ khi tạo và lưu workbook**



Trong `Module_ExcelAnToan.LuuAnToan()`, luồng lưu hiện tại về cơ bản là:

1. ClosedXML dựng nội dung workbook.
2. `wb.SaveAs(bo)` ghi gói XLSX vào `MemoryStream`.
3. `bo.CopyTo(fs)` chép toàn bộ nội dung từ RAM xuống tệp tạm.
4. Mở ZIP để xác minh cấu trúc.
5. Thay thế tệp đích.

Đây là cách làm an toàn, nhưng có chi phí bộ nhớ: trong lúc lưu, workbook vẫn tồn tại, đồng thời `MemoryStream` giữ thêm bản XLSX đã nén. Khi xuất tệp lớn, đỉnh RAM có thể cao hơn đáng kể so với kích thước tệp cuối cùng.

**Đề xuất:** nghiên cứu thêm đường lưu trực tiếp vào tệp tạm bằng `FileStream`, sau đó xác minh ZIP và thay thế tệp đích. Tuy nhiên, không được bỏ qua vấn đề ClosedXML giữ trạng thái nguồn lưu giữa các lần `SaveAs`. Cần kiểm tra đúng phiên bản `ClosedXML 0.105.1` và các trường hợp workbook được lưu nhiều lần trước khi thay đổi.

Một lựa chọn khác là dùng `FileStream` làm đích nếu xác nhận API và vòng đời workbook hoạt động đúng; không nên sửa chỉ dựa vào suy đoán rằng ghi thẳng ra đĩa luôn an toàn.



Ưu tiên cao

**B. Các đường xuất đang tạo nhiều bản sao dữ liệu**



Trong `Module_XuatPhanLoai.GhiSheetCBCS()`:

- `SapXepTheoSTT()` tạo danh sách `DataRow` đã sắp xếp.
- `khoiChinh` tạo thêm `List<object?[]>`.
- `khoiJ` tạo thêm một danh sách khác.
- ClosedXML tiếp tục xây dựng mô hình ô trong workbook.

Như vậy, cùng một dữ liệu có thể tồn tại dưới nhiều hình thức trong RAM.

Với 10.000 người, nhiều cột và nhiều năm dữ liệu, đây là điểm đáng đo đạc. Đặc biệt, `DataTable` gốc và các danh sách tạm có thể cùng tồn tại trong suốt quá trình dựng workbook.

**Đề xuất:** tạo một luồng dữ liệu theo từng khối (chunk), chẳng hạn 500–1.000 dòng mỗi lần, thay vì giữ toàn bộ `khoiChinh` và `khoiJ` đến khi ghi xong. Cần kiểm tra khả năng chèn nối tiếp đúng vị trí và giữ nguyên định dạng, thứ tự, cột J cũng như các quy tắc nghiệp vụ hiện tại.



Ưu tiên cao

**C. Chưa phải tất cả đường xuất đều có cùng mô hình xử lý**



`Module_XuatNhapDuLieuThiDua` đã có đường đọc SQLite tương đối gọn. Nhưng `Module_XuatPhanLoai` còn dùng `DataTable`, `List<DataRow>` và danh sách mảng đối tượng.

Đây là hai mô hình bộ nhớ khác nhau. Không nên ép tất cả thành một kiểu xử lý nếu biểu mẫu Excel khác nhau, nhưng nên có một tầng xuất dữ liệu thống nhất về nguyên tắc:

- Chụp dữ liệu cần thiết.
- Xử lý và giải mã theo từng phần.
- Ghi dữ liệu theo khối.
- Định dạng theo vùng.
- Lưu tệp an toàn.

Mục tiêu là giảm dữ liệu trung gian, không phải thay đổi cấu trúc bảng hoặc tên module hiện tại.

### **D. ClosedXML không phải công cụ tối ưu nhất cho mọi loại tệp**

Đây là điểm cần cân nhắc về kiến trúc.

ClosedXML rất phù hợp với các tệp có mẫu sẵn, nhiều kiểu chữ, ô gộp, viền, công thức, thiết lập trang in. Nhưng nó xây dựng mô hình workbook trong bộ nhớ trước khi lưu. Vì vậy, `InsertData` giúp giảm chi phí nạp dữ liệu, chứ không biến ClosedXML thành bộ ghi Excel dạng streaming thực sự.

Tài liệu và mã nguồn ClosedXML xác nhận có các phương thức `SaveAs(Stream)` và `SaveAs(File)`, nhưng việc lưu ra stream không đồng nghĩa với việc toàn bộ quá trình tạo workbook không sử dụng nhiều RAM.&#x20;

[image](https://www.google.com/s2/favicons?domain=https://github.com\&sz=32)

GitHub+1



Tôi đề xuất nghiên cứu thêm **Open XML SDK với&#x20;**`OpenXmlWriter`**&#x20;(SAX)** cho những tệp chỉ có dữ liệu dạng bảng. Microsoft mô tả SAX là cách ghi/đọc tuần tự từng phần tử XML, không cần nạp toàn bộ phần worksheet vào DOM trong bộ nhớ.&#x20;

[image](https://www.google.com/s2/favicons?domain=https://learn.microsoft.com\&sz=32)

Microsoft Learn+2



Có thể chia hệ thống thành hai đường xuất:

**Đường 1 — ClosedXML**

Giữ lại

Dành cho báo cáo thi đua, khen thưởng, tờ trình, biểu mẫu có định dạng phức tạp, ô gộp, chữ ký, thiết lập in.

**Đường 2 — Open XML streaming**

Nghiên cứu thử nghiệm

Dành cho danh sách CBCS, bảng thống kê phẳng, báo cáo nhiều dòng, ít định dạng phức tạp.

Không nên thay toàn bộ ClosedXML bằng Open XML SDK. Open XML SDK cấp thấp hơn, phải tự quản lý nhiều chi tiết như kiểu ô, định dạng, Shared Strings, quan hệ sheet và cấu trúc gói XLSX. Đổi lại, có khả năng giảm đáng kể lượng dữ liệu trung gian.

Một điểm đáng chú ý: `Module_XuatPhieu.HoanThienTep()` hiện đã có cách làm gần với hướng này — xử lý gói ZIP và ghi XML sheet trực tiếp bằng `StreamWriter`, thay vì dùng ClosedXML để dựng lại toàn bộ dữ liệu phiếu. Đây là kinh nghiệm tốt có thể nghiên cứu tái sử dụng, nhưng không nên bê nguyên cơ chế của phiếu sang mọi loại báo cáo.

## **3. Những kỹ thuật hiện đại nên áp dụng**

Tôi xếp theo lợi ích thực tế đối với dự án, không xếp theo độ mới của công nghệ.

| Kỹ thuật               | Lợi ích chính                                | Khuyến nghị                                     |
| ---------------------- | -------------------------------------------- | ----------------------------------------------- |
| Streaming theo chunk   | Giảm danh sách tạm trong RAM                 | Rất nên                                         |
| OpenXmlWriter (SAX)    | Ghi bảng lớn mà không dựng toàn bộ mô hình ô | Thử nghiệm                                      |
| `ArrayPool<T>`         | Tái sử dụng buffer, giảm cấp phát mảng       | Chỉ dùng khi có buffer phù hợp                  |
| `IAsyncEnumerable<T>`  | Đọc dữ liệu bất đồng bộ theo luồng           | Có chọn lọc                                     |
| `CancellationToken`    | Hủy tác vụ khi người dùng yêu cầu            | Nên chuẩn hóa                                   |
| `ValueTask`            | Giảm allocation trong một số API bất đồng bộ | Không phải ưu tiên xuất Excel                   |
| `Channel<T>` bounded   | Điều tiết tốc độ giữa đọc dữ liệu và ghi     | Chỉ cần nếu xây dựng pipeline producer/consumer |
| `Stopwatch` và `Meter` | Đo thời gian, RAM, GC từng giai đoạn         | Bắt buộc trước tối ưu                           |

### **3.1. Chia dữ liệu thành từng khối**

Thay vì tạo một danh sách chứa tất cả dòng:

```
var khoiChinh = new List<object?[]>();
var khoiJ = new List<object?[]>();

foreach (DataRow row in dataXuat)
{
    // Tạo toàn bộ mảng dữ liệu
}

// Sau đó mới InsertData
```

Có thể thử cách xử lý theo khối:

```
const int BatchSize = 500;

foreach (var batch in ReadBatches(dataXuat, BatchSize))
{
    cancellationToken.ThrowIfCancellationRequested();

    // Chuyển batch thành dữ liệu Excel
    // Ghi batch vào vùng tiếp theo
    // Giải phóng tham chiếu batch sau khi hoàn thành
}
```

Đây là mã minh họa hướng thiết kế, chưa phải bản thay thế trực tiếp cho `GhiSheetCBCS()`.

**Lưu ý quan trọng:** chia khối chỉ giảm RAM của dữ liệu trung gian. Nếu vẫn dùng ClosedXML, workbook vẫn giữ các ô đã tạo trong RAM. Muốn giảm mạnh hơn nữa khi xuất hàng rất lớn, phải thử đường Open XML streaming.

### **3.2. Tối ưu đường lưu tệp**

Hiện `LuuAnToan()` có hai mục tiêu khác nhau:

- Tính toàn vẹn và an toàn: ghi tệp tạm, xác minh, thay thế.
- Hiệu suất: hạn chế bản sao dữ liệu và thao tác I/O.

Tôi khuyên giữ nguyên cơ chế an toàn, nhưng làm một nhánh thử nghiệm:

```
XLWorkbook
    |
    v
Ghi vào tệp tạm bằng FileStream
    |
    v
Kiểm tra ZIP / workbook.xml
    |
    v
Flush theo chính sách độ bền dữ liệu
    |
    v
Thay thế tệp đích
```

Cần kiểm tra riêng tình huống workbook được tạo mới, workbook được mở từ tệp mẫu, workbook được mở từ stream và workbook cần lưu nhiều lần. Không được xóa `MemoryStream` hiện tại trước khi xác minh ClosedXML không còn phụ thuộc vào nó.

### **3.3. Giảm cấp phát và tận dụng RAM hợp lý**

Không nên cố gắng ép ứng dụng dùng hết RAM. Mục tiêu đúng là sử dụng RAM có giới hạn, có thể dự đoán, và trả lại bộ nhớ tạm sau khi hoàn tất.

Các nguyên tắc:

- Chỉ giữ các cột cần xuất, không sao chép toàn bộ `DataRow` nếu không cần.
- Không giữ đồng thời `DataTable`, nhiều danh sách `object[]` và DTO nếu có thể chuyển đổi theo từng khối.
- Tránh tạo hàng nghìn đối tượng `IXLCell`, `IXLStyle` không cần thiết.
- Tái sử dụng mảng buffer bằng `ArrayPool<T>` ở những đoạn xử lý dữ liệu thực sự phù hợp.
- Không đưa đối tượng workbook vào pool; workbook có trạng thái riêng, phải Dispose sau khi sử dụng.
- Không gọi `GC.Collect()` sau mỗi lần xuất. Việc này có thể làm ứng dụng chậm và tạo độ trễ không cần thiết.
- Không tăng số luồng xuất lên bằng `Environment.ProcessorCount` một cách máy móc. Xuất Excel thường có phần lớn công việc tuần tự và tốn RAM.

## **4. Kiến trúc tôi đề xuất cho hệ thống xuất Excel**

## **Excel Export Pipeline**

**WinForms UI**

Chụp điều kiện xuất, đường dẫn, bộ lọc, dữ liệu cần thiết

**Export Coordinator**

Giới hạn tác vụ xuất đồng thời · tiến độ · hủy · kiểm tra dung lượng

**Data Reader**

SQLite Reader · giải mã · chọn cột · xử lý theo chunk

**ClosedXML**

Biểu mẫu phức tạp, báo cáo trình ký, in ấn

**OpenXmlWriter**

Danh sách lớn, bảng dữ liệu phẳng

**Atomic Save**

Tệp tạm · xác minh cấu trúc · thay thế tệp đích

**Hoàn tất**

Ghi nhật ký · giải phóng tài nguyên · mở Explorer trên UI thread

Kiến trúc này cho phép nâng cấp từng phần, không phải viết lại toàn bộ hệ thống.

## **5. Một số điểm cần đặc biệt lưu ý trong mã hiện tại**

| Vị trí                                              | Nhận xét                                                                             | Mức độ                          |
| --------------------------------------------------- | ------------------------------------------------------------------------------------ | ------------------------------- |
| `Module_ExcelAnToan.LuuAnToan()`                    | Có bản XLSX trong RAM rồi chép sang tệp; cần đo đỉnh RAM                             | Cao                             |
| `Module_XuatPhanLoai.GhiSheetCBCS()`                | Hai danh sách dữ liệu trung gian cùng tồn tại                                        | Cao                             |
| `Module_XuatNhapDuLieuThiDua.DocDanhSachVaoSheet()` | Đã dùng `SqliteDataReader` và iterator; nên giữ hướng này                            | Tốt                             |
| `Module_ExcelAnToan.NapDongLuoi()`                  | Không tạo List ở phía gọi, nhưng ClosedXML vẫn phải quản lý toàn bộ ô trong workbook | Cần hiểu đúng                   |
| `Module_ExcelAnToan.ApKieuKhoi()`                   | Có tối ưu sâu, nhưng phụ thuộc thuộc tính nội bộ `XLCell.StyleValue` qua Reflection  | Cần kiểm thử khi nâng ClosedXML |
| `Form3_10_ThiDua_XuatExcelTinhToan`                 | Có DTO, `Task.Run`, `CancellationToken`; mô hình nền khá tốt                         | Tốt                             |

Một lưu ý nữa: `LuuAnToan()` có khóa `_khoaLuu`, nhưng khóa này chỉ tuần tự hóa giai đoạn lưu. Nó không ngăn hai tác vụ cùng lúc dựng hai workbook lớn. Nếu nhiều form cho phép xuất đồng thời, RAM vẫn có thể tăng đột biến. Nên có một `ExportCoordinator` giới hạn số tác vụ nặng đồng thời, thay vì chỉ khóa đoạn lưu cuối.

## **6. Cách kiểm chứng để không tối ưu sai**

Tôi không muốn đề xuất thay thư viện rồi chỉ dựa vào cảm giác nhanh hơn. Cần tạo một bộ benchmark riêng cho dự án.

Nên thực hiện trước khi sửa mã xuất chính thức

Các kịch bản cần đo:

| Dữ liệu thử                            | Mục tiêu                     |
| -------------------------------------- | ---------------------------- |
| 1.000 người                            | Tốc độ xuất thông thường     |
| 5.000 người                            | Tải trung bình               |
| 10.000 người                           | Quy mô mục tiêu              |
| 10.000 người, nhiều cột và ghi chú dài | Áp lực bộ nhớ                |
| Xuất nhiều sheet                       | Chi phí workbook phức tạp    |
| Xuất mẫu có định dạng, chữ ký, ô gộp   | Khả năng giữ nguyên biểu mẫu |

Đo riêng các giai đoạn:

1. Đọc SQLite.
2. Giải mã AES.
3. Sắp xếp và chuẩn hóa dữ liệu.
4. Ghi dữ liệu vào workbook.
5. Định dạng ô và dòng.
6. Lưu XLSX.
7. Xác minh ZIP và thay thế tệp.
8. Tổng thời gian từ lúc bấm đến lúc hoàn tất.

Chỉ số cần thu thập:

- Thời gian từng giai đoạn bằng `Stopwatch`.
- RAM trước và sau xuất.
- `GC.GetTotalMemory(false)`.
- `GC.GetGCMemoryInfo()` để theo dõi GC.
- `Process.WorkingSet64` và `Process.PrivateMemorySize64`.
- Tổng số lần Gen 0/1/2 GC.
- Kích thước tệp cuối.
- Tính đúng đắn của dữ liệu, định dạng, công thức và in ấn.

Không dùng riêng `GC.GetTotalMemory()` để kết luận RAM đã được trả về Windows: Working Set, Private Bytes và bộ nhớ heap .NET là những chỉ số khác nhau.

## **7. Lộ trình triển khai tôi khuyên chọn**

1. **Giai đoạn 1 — Đo và tối ưu ClosedXML hiện có**
   - Viết benchmark xuất 1.000 / 5.000 / 10.000 dòng.
   - Đo đỉnh RAM ở `LuuAnToan()`.
   - Giảm danh sách tạm trong `GhiSheetCBCS()`.
   - Chuẩn hóa tiến độ và hủy tác vụ.
2. **Giai đoạn 2 — Thử nghiệm Open XML streaming**
   - Tạo module thử nghiệm độc lập.
   - Thử xuất danh sách CBCS và bảng thống kê phẳng.
   - Đối chiếu dữ liệu và định dạng với tệp ClosedXML.
   - Chỉ đưa vào sản phẩm nếu nhanh hơn và giảm RAM rõ rệt.
3. **Giai đoạn 3 — Điều phối RAM và tác vụ xuất**
   - Giới hạn xuất đồng thời.
   - Theo dõi tiến độ, hủy và lỗi.
   - Giải phóng tài nguyên sau xuất.
   - Không để tác vụ nặng làm nghẽn giao diện.
4. **Giai đoạn 4 — Kiểm thử hồi quy toàn bộ**
   - Kiểm tra CBCS, Tân binh, Học viên.
   - Kiểm tra PL_CSTD, PL_CSTT, PL_HTNV, PL_KHTNV.
   - Kiểm tra số hiệu có số 0 đầu, tiếng Việt, ghi chú dài.
   - Kiểm tra chữ ký, mẫu in, file đang mở, lỗi ổ đĩa và hủy giữa chừng.

## **Kết luận của tôi**

Tôi không khuyên thay ClosedXML ngay. Hướng có tiềm năng nhất là:

1. **Giữ ClosedXML cho báo cáo phức tạp.**
2. **Thử OpenXmlWriter cho bảng dữ liệu lớn, ít định dạng.**
3. **Giảm danh sách trung gian trong&#x20;**`Module_XuatPhanLoai`**.**
4. **Đo và giảm đỉnh RAM trong&#x20;**`LuuAnToan`**.**
5. **Giới hạn số tác vụ xuất nặng chạy đồng thời.**

Đây là cách nâng cấp có kiểm soát, tận dụng được .NET 10 mà không phải viết lại toàn bộ chức năng xuất Excel. .NET 10 có thể giúp runtime/JIT và GC, nhưng không tự biến mô hình workbook của ClosedXML thành streaming.

**Tôi đề nghị bước tiếp theo là lập một bản thiết kế kỹ thuật và danh sách thay đổi theo từng file/method, sau đó mới sửa mã.** Phạm vi cần ưu tiên là `Module_ExcelAnToan.cs`, `Module_XuatPhanLoai.cs`, `Module_XuatNhapDuLieuThiDua.cs` và `Module_XuatTongHop.cs`. Không đổi tên module, bảng, cột hay quy tắc nghiệp vụ hiện hành.

Tôi chưa chạy benchmark trên máy Windows của bạn, nên các mức tăng tốc và giảm RAM vẫn phải được xác nhận bằng phép đo thực tế.

Phần xuất Excel đã gần hết mức tối ưu của ClosedXML, không còn chỗ nào nhanh gấp nhiều lần mà vẫn giữ nguyên tệp ra. Còn 3 việc đáng làm, đều có code thay thế:

Form3_3:414, Form3_5:113, Form3_6:322: xuất trên luồng giao diện nên cửa sổ đứng hình. Nên chụp dữ liệu lưới rồi dựng tệp trong Task.Run. Tệp ra y như cũ, rủi ro thấp.
Bỏ AdjustToContents khi làm nóng ở 2 sheet ẩn: Form3_2:3301 và SaoLuu:113. Lần xuất đầu mỗi phiên nhanh hơn khoảng 0,1 đến 0,5 giây.
Ghi theo luồng cho nhật ký trên 50.000 dòng: chỉ dùng thư viện có sẵn của .NET. RAM gần như cố định, nhanh hơn khoảng 2 đến 4 lần. Code mới nên rủi ro vừa, dưới ngưỡng thì giữ đường cũ.

Các mức lợi ích mới là ước lượng, chưa đo. Báo cáo có sẵn cách đo trước và sau.

Lần trước mình báo chưa có commit mới là sai, d307292 và 80a7473 đã lên master. Các chỗ bạn sửa đều đúng: DoiFont dùng chung, 3 chỗ SHA256.HashData, TaoNenMo không còn chụp màn hình.
Tối ưu xuất Excel trên .NET 10 – Phần mềm Thi đua 2026

Rà trên master 80a7473 (13/12/2026). Chưa build được (máy rà chưa có .NET 10 SDK), mọi code dưới đây cần build và thử trước khi đưa vào bản phát hành.

0. Kết luận trung thực

Đường xuất Excel hiện đã ở mức tốt so với ClosedXML: InsertData một lần, style theo vùng, DatDoRongCot/TuCoDongNhanh thay AdjustToContents, chạy trong Task.Run, giải mã song song (nhật ký) hoặc lười theo luồng đọc CSDL (danh sách CBCS), nạp sẵn template (MauMoSong), lưu nguyên tử (LuuAnToan), làm nóng đường lưu (LamNongLuu). Không còn chỗ nào có thể "nhanh gấp 10 lần" mà vẫn giữ nguyên tệp đầu ra.

Ba việc còn đáng làm, theo thứ tự lợi ích:

#	Việc	Ở đâu	Lợi ích (ước lượng, chưa đo)	Rủi ro
1	Bỏ treo giao diện khi xuất	Form3_3:414, Form3_5:113, Form3_6:322	Cửa sổ không "Not Responding" khi xuất; tốc độ tổng như cũ	Thấp
2	Làm nóng đo cỡ chữ của AdjustToContents + bỏ AdjustToContents ở 2 sheet ẩn	Module_ExcelAnToan:101, Form3_2:3301, Module_SaoLuuKhoiPhucKhenThuong:113	Lần xuất đầu mỗi phiên nhanh hơn khoảng 0,1–0,5 s	Rất thấp, định dạng không đổi
3	Ghi theo luồng (streaming) cho bảng rất lớn	Form1_9:1014 + hàm mới trong Module_ExcelAnToan	Trên 50.000 dòng: RAM gần như cố định thay vì vài trăm MB; nhanh hơn khoảng 2–4 lần	Trung bình (code mới), chỉ bật trên ngưỡng

Không thêm thư viện nào: mục 3 chỉ dùng System.IO.Compression và System.Xml có sẵn trong .NET.

1. Bỏ treo giao diện: Form3_3, Form3_5, Form3_6

Hiện trạng. Form3_5_ThiDua_TapTheNamCu.cs:113 XuatTepExcel() chạy toàn bộ trên luồng UI: đọc lưới, dựng workbook, AdjustToContents (dòng 214), DongDauExcel, LuuAnToan. Cùng mẫu ở Form3_3_ThiDua_TapThe.cs:414 (AdjustToContents dòng 528) và Form3_6_ThiDua_XemTapTheNamCu.cs:322 (dòng 420). Dữ liệu nhỏ (số đơn vị), nên chậm chủ yếu ở lần đầu mỗi phiên (nạp phông chữ để đo cột + biên dịch đường lưu), trong lúc đó cửa sổ đứng hình. Cursor.Current = WaitCursor cũng tự mất khi vòng thông điệp chạy lại.

Cách làm. Chụp dữ liệu lưới thành mảng chuỗi trên luồng UI (DataGridView chỉ đọc được ở luồng UI), dựng và lưu trong Task.Run, dùng UseWaitCursor, chặn bấm 2 lần. Giữ nguyên AdjustToContents để độ rộng cột y như cũ (ClosedXML đo bằng SixLabors.Fonts, không dùng GDI, chạy nền an toàn). Gộp 1 lệnh đặt chiều cao cho cả khối dòng.

Thay thế Form3_5_ThiDua_TapTheNamCu.cs dòng 113–226 (hàm XuatTepExcel):

csharp
private bool _dangXuatExcel;   // chặn bấm Xuất 2 lần khi đang chạy nền

private async Task XuatTepExcel()
{
    if (_dangXuatExcel) return;
    // 1. Kiểm tra: đã chọn năm + lưới có dòng dữ liệu
    if (comboBox1_ChonCscdThiDuaTapTheNamCu.SelectedItem is not NamThiDuaTapTheItem itemChon)
    {
        MessageBox.Show("Vui lòng chọn năm cần xuất dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        return;
    }
    var cacKy = Module_ThiDuaTapThe.CacKy;
    var cacDong = kryptonDataGridView1.Rows.Cast<DataGridViewRow>().Where(r => !r.IsNewRow).ToList();
    if (!kryptonDataGridView1.Visible || !kryptonDataGridView1.Columns.Contains(CotKhoaDonVi) || cacDong.Count == 0)
    {
        MessageBox.Show("Không có dữ liệu hợp lệ để xuất Excel.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        return;
    }
    // 2. Thông tin cơ bản
    string tenDonVi = LayTenTieuDoan();
    if (string.IsNullOrWhiteSpace(tenDonVi)) tenDonVi = "ĐƠN VỊ";
    string tenHienThi = char.ToUpperInvariant(tenDonVi[0]) + tenDonVi.Substring(1).ToLowerInvariant();
    string nam = itemChon.TenHienThi;   // năm của tệp năm cũ đang chọn (không phải năm hệ thống)
    string tenFile = $"BẢNG THỐNG KÊ PHÂN LOẠI THI ĐUA TẬP THỂ {tenDonVi} NĂM {nam}_{DateTime.Now:HHmmss}.xlsx";
    foreach (char c in Path.GetInvalidFileNameChars()) tenFile = tenFile.Replace(c, '_');
    using SaveFileDialog sfd = new()
    {
        ClientGuid = Module_HeThong.NhoThuMuc_ThiDuaTapThe,
        FileName = tenFile,
        Filter = Module_HeThong.BoLoc_Excel,
        AddExtension = true,
        OverwritePrompt = true
    };
    if (sfd.ShowDialog() != DialogResult.OK) return;
    string fileXuat = sfd.FileName;

    // 3. Chụp dữ liệu lưới trên luồng UI (nghiệp vụ đổi Loại -> danh hiệu giữ nguyên)
    var mapTongKetNam = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        [Module_HeThong.Loai_1] = Form3_3_ThiDua_TapThe.DanhHieu_Loai1,
        [Module_HeThong.Loai_2] = Form3_3_ThiDua_TapThe.DanhHieu_Loai2,
        [Module_HeThong.Loai_3] = Form3_3_ThiDua_TapThe.DanhHieu_Loai3,
        [Module_HeThong.Loai_4] = Form3_3_ThiDua_TapThe.DanhHieu_Loai4,
        [Module_HeThong.PL_KHONG_PL] = string.Empty
    };
    string[] tieuDeKy = cacKy.Select(k => k.TieuDe).ToArray();
    var dongXuat = new List<(bool LaDonViChinh, string[] GiaTri)>(cacDong.Count);
    foreach (var rowNguon in cacDong)
    {
        bool laDonViChinh = string.IsNullOrEmpty(rowNguon.Cells[CotKhoaDonVi].Value?.ToString());
        var giaTri = new string[cacKy.Count + 1];
        giaTri[0] = laDonViChinh ? tenHienThi : rowNguon.Cells[CotTenDonVi].Value?.ToString() ?? "";
        for (int i = 0; i < cacKy.Count; i++)
        {
            string giaTriGoc = rowNguon.Cells[cacKy[i].Cot].Value?.ToString()?.Trim() ?? string.Empty;
            bool laTongKetNam = cacKy[i].Cot == "TongKet_Nam";
            giaTri[i + 1] = laTongKetNam && mapTongKetNam.TryGetValue(giaTriGoc, out string? danhHieu) ? danhHieu : giaTriGoc;
        }
        dongXuat.Add((laDonViChinh, giaTri));
    }

    _dangXuatExcel = true;
    kryptonButton_XuatTepExcel.Enabled = false;
    UseWaitCursor = true;
    try
    {
        // 4. Dựng + lưu ở luồng nền: cửa sổ không đứng hình
        await Task.Run(() =>
        {
            using var wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("ThongKe");
            int soCotExcel = tieuDeKy.Length + 1;
            string cotCuoi = XLHelper.GetColumnLetterFromNumber(soCotExcel);
            // Tiêu đề
            var titleRange = ws.Range($"A1:{cotCuoi}1");
            titleRange.Merge();
            titleRange.Value = $"KẾT QUẢ PHÂN LOẠI TẬP THỂ {tenDonVi} NĂM {nam}";
            titleRange.Style.Font.Bold = true;
            titleRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            titleRange.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
            // Hàng tiêu đề cột
            ws.Cell(3, 1).Value = Module_HeThong.TieuDeCot.DonVi;
            for (int i = 0; i < tieuDeKy.Length; i++)
                ws.Cell(3, i + 2).Value = tieuDeKy[i];
            var headerRange = ws.Range($"A3:{cotCuoi}3");
            headerRange.Style.Font.Bold = true;
            headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            headerRange.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
            headerRange.Style.Fill.BackgroundColor = XLColor.FromArgb(217, 234, 211);
            // Dữ liệu: đơn vị cấp trên + mỗi đơn vị trực thuộc 1 dòng
            int dong = 3;
            foreach (var (laDonViChinh, giaTri) in dongXuat)
            {
                dong++;
                ws.Cell(dong, 1).Value = giaTri[0];
                if (laDonViChinh) ws.Cell(dong, 1).Style.Font.Bold = true;
                for (int i = 1; i < giaTri.Length; i++)
                {
                    string giaTriXuat = giaTri[i];
                    var cell = ws.Cell(dong, i + 1);
                    cell.Value = giaTriXuat;
                    if (giaTriXuat is Form3_3_ThiDua_TapThe.DanhHieu_Loai1 or Form3_3_ThiDua_TapThe.DanhHieu_Loai2)
                    {
                        cell.Style.Font.Bold = true;
                        cell.Style.Font.FontColor = XLColor.DarkGreen;
                    }
                    else if (giaTriXuat == Form3_3_ThiDua_TapThe.DanhHieu_Loai4)
                    {
                        cell.Style.Font.Bold = true;
                        cell.Style.Font.FontColor = XLColor.DarkRed;
                    }
                }
            }
            ws.Rows(4, dong).Height = 36;   // 1 lệnh cho cả khối thay vì từng dòng
            var vungDuLieu = ws.Range($"A4:{cotCuoi}{dong}");
            vungDuLieu.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            vungDuLieu.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
            vungDuLieu.Style.Alignment.WrapText = true;
            // Định dạng chung
            var allRange = ws.Range($"A1:{cotCuoi}{dong}");
            allRange.Style.Font.FontName = Module_HeThong.Font_Times_New_Roman;
            allRange.Style.Font.FontSize = 14;
            allRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            ws.Range($"A3:{cotCuoi}{dong}").Style.Border.InsideBorder = XLBorderStyleValues.Thin;
            ws.Columns($"A:{cotCuoi}").AdjustToContents();   // giữ nguyên độ rộng như cũ, nay chạy nền
            Module_BanQuyen.DongDauExcel(wb);
            Module_ExcelAnToan.LuuAnToan(wb, fileXuat);
        });
        Module_NhatKy.GhiNhatKy(Module_TaiKhoan.TenTaiKhoan_RAM, "Xuất dữ liệu Excel",
            $"Xuất kết quả thi đua tập thể năm {nam} | {Path.GetFileName(fileXuat)}");
        if (File.Exists(fileXuat)) Module_XuatNhapDuLieuThiDua.MoVaChonTepTrongExplorer(fileXuat);
    }
    catch (Exception ex)
    {
        MessageBox.Show("Không thể xuất Excel.\nChi tiết: " + ex.Message, Module_HeThong.TieuDe_Loi, MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
    finally
    {
        UseWaitCursor = false;
        kryptonButton_XuatTepExcel.Enabled = true;
        _dangXuatExcel = false;
    }
}

Hai chỗ gọi cũng đổi theo:

csharp
// dòng 68
xuatDuLieuRaTepExcel_ToolStripMenuItem.Click += async (_, _) => await XuatTepExcel();
// dòng 227
private async void kryptonButton_XuatTepExcel_Click(object? sender, EventArgs e) => await XuatTepExcel();

Form3_3:414 và Form3_6:322: áp đúng 3 thay đổi trên (chụp rowNguon.Cells[...] thành string[] trước, phần dựng + AdjustToContents + DongDauExcel + LuuAnToan vào Task.Run, ws.Rows(4, dong).Height = 36 một lần, UseWaitCursor + chặn bấm 2 lần). Hai hàm này là kryptonButton_XuatTepExcel_Click nên chỉ cần đổi thành private async void ..._Click.

Lợi ích: cửa sổ không đứng hình; dữ liệu nhỏ nên thời gian tổng gần như không đổi. Rủi ro: thấp; tệp đầu ra y hệt. Cần thử: bấm Xuất liên tục, đóng form khi đang xuất.

2. Làm nóng đo cỡ chữ + bỏ AdjustToContents ở sheet ẩn

Hiện trạng. ClosedXML 0.105 đo cột bằng SixLabors.Fonts: lần đầu mỗi phiên phải nạp phông hệ thống, chậm thấy rõ trên máy cơ quan nhiều phông. LamNongLuu (Module_ExcelAnToan.cs:101) đã làm nóng đường lưu nhưng chưa làm nóng phần đo chữ. Hai sheet ẩn vẫn gọi AdjustToContents dù không ai nhìn:

Form3_2_ThiDua_CaNhan.cs:3301 wsVersion.Columns().AdjustToContents(); (sheet "Phiên bản", ẩn).
Module_SaoLuuKhoiPhucKhenThuong.cs:113 wsInfo.Columns().AdjustToContents(); (1 cột thông tin).

Thay thế.

csharp
// Module_ExcelAnToan.LamNongLuu: thêm ngay sau dòng 121 `ws.Column(1).Width = 12;`
ws.Cell(5, 1).Value = "Đo cỡ chữ";
ws.Cell(5, 1).Style.Font.FontName = "Calibri";
ws.Column(1).AdjustToContents();   // nạp sẵn bộ đo phông (SixLabors.Fonts) ở nền cho các form còn dùng AdjustToContents
csharp
// Form3_2_ThiDua_CaNhan.cs:3301 – sheet ẩn, không cần đo
wsVersion.Column(1).Width = 50;
wsVersion.Column(2).Width = 60;
csharp
// Module_SaoLuuKhoiPhucKhenThuong.cs:113 – các dòng thông tin ngắn, 1 cột
wsInfo.Column(1).Width = 90;

Lợi ích: lần xuất đầu mỗi phiên nhanh hơn khoảng 0,1–0,5 s (ước lượng, phụ thuộc số phông trên máy). Rủi ro: rất thấp. Ô dài ở sheet "Phiên bản" vẫn đọc lại bình thường vì mã đọc dùng giá trị ô, không dùng độ rộng.

3. Ghi theo luồng cho bảng rất lớn (Nhật ký)

Hiện trạng. Form1_9_HeThong_NhatKy.cs:968 xuất nhật ký: giải mã song song (tốt), rồi dựng cả bảng trong DOM của ClosedXML (dòng 1014–1052). Khi chọn chế độ tự xóa (1.000 / 5.000 / 10.000 dòng, dòng 1134–1139) bảng nhỏ, đường hiện tại là hợp lý. Khi không bật tự xóa, nhật ký tăng không giới hạn; mỗi ô trong DOM ClosedXML tốn thêm khoảng 100–200 byte ngoài chuỗi, cộng bản MemoryStream của tệp nén trong LuuAnToan. Với 200.000 dòng × 7 cột, đỉnh RAM có thể vài trăm MB và vài giây, dễ nghẽn trên máy 4 GB.

Cách làm (đã kiểm chứng rộng rãi: ghi XML tuần tự kiểu SAX). ClosedXML vẫn dựng khung y như cũ (tiêu đề gộp ô, kiểu tiêu đề, viền, căn lề, dòng Tổng cộng, độ rộng cột, sheet ẩn đóng dấu, metadata) nhưng chỉ với 1 dòng mẫu. Khi lưu, hàm mới chép nguyên gói .xlsx, riêng tệp XML của sheet thì đọc tuần tự và thay dòng mẫu bằng N dòng dữ liệu (ghi thẳng xuống đĩa, chuỗi dạng inlineStr), dời dòng Tổng cộng và ô gộp xuống dưới. RAM gần như cố định theo số dòng. Kiểu ô lấy từ dòng mẫu nên nhìn trong Excel y như cũ; tệp không giống từng byte (chuỗi nội tuyến thay bảng chuỗi dùng chung), Excel/LibreOffice/ExcelDataReader đều đọc được.

Chỉ bật khi trên 50.000 dòng, dưới ngưỡng giữ nguyên đường ClosedXML hiện tại.

Giới hạn của hàm (ghi rõ trong chú thích): phía dưới dòng mẫu không được có công thức, định dạng có điều kiện, kiểm tra dữ liệu, bảng (Table), hình, liên kết. Khung Nhật ký thỏa cả. Giá trị số (int, long, double, decimal) ghi dạng số như InsertData; DateTime ghi dạng chuỗi (nhật ký không có cột ngày kiểu DateTime). Chuỗi dài quá 32.767 ký tự bị cắt (ClosedXML ở đường cũ sẽ báo lỗi), ký tự điều khiển không hợp lệ trong XML bị bỏ.

Thêm vào Module_ExcelAnToan.cs (đầu tệp thêm using System.Globalization; using System.Text; using System.Xml; using System.Xml.Linq;):

csharp
// ===================== GHI BẢNG LỚN THEO LUỒNG (không giữ DOM) =====================
private const string NsMain = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";
private const string NsRelDoc = "http://schemas.openxmlformats.org/officeDocument/2006/relationships";
private const string NsRelGoi = "http://schemas.openxmlformats.org/package/2006/relationships";
private const string NsXml = "http://www.w3.org/XML/1998/namespace";
private const int GioiHanO = 32767;   // giới hạn ký tự 1 ô của Excel

/// <summary>
/// Lưu bảng rất lớn với RAM gần như không đổi. <paramref name="khung"/> đã dựng đủ tiêu đề, kiểu, độ rộng cột,
/// sheet ẩn, metadata, và DUY NHẤT 1 dòng mẫu tại <paramref name="dongMau"/> (mỗi ô đặt kiểu + giá trị giữ chỗ);
/// các dòng cuối (Tổng cộng...) nằm ngay dưới dòng mẫu. Hàm chép nguyên gói xlsx, thay dòng mẫu bằng
/// <paramref name="soDong"/> dòng dữ liệu và dời các dòng/ô gộp phía dưới. Ghi tệp tạm -> xác minh -> thay thế như LuuAnToan.
/// Giới hạn: phía dưới dòng mẫu không có công thức, định dạng có điều kiện, kiểm tra dữ liệu, Table, hình, liên kết.
/// </summary>
public static void LuuBangLonTheoLuong(XLWorkbook khung, string tenSheet, int dongMau,
    IEnumerable<object?[]> duLieu, int soDong, string fileDich, IProgress<int>? tienDo = null)
{
    ArgumentNullException.ThrowIfNull(khung);
    ArgumentNullException.ThrowIfNull(duLieu);
    ArgumentException.ThrowIfNullOrWhiteSpace(tenSheet);
    ArgumentException.ThrowIfNullOrWhiteSpace(fileDich);
    ArgumentOutOfRangeException.ThrowIfLessThan(dongMau, 1);
    ArgumentOutOfRangeException.ThrowIfLessThan(soDong, 1);
    string dich = Path.GetFullPath(fileDich);
    string duoi = Path.GetExtension(dich);
    if (string.IsNullOrEmpty(duoi)) { duoi = ".xlsx"; dich += duoi; }
    string thuMuc = Path.GetDirectoryName(dich)
        ?? throw new IOException("Không xác định được thư mục lưu Excel.");
    lock (_khoaLuu)
    {
        var bo = new MemoryStream();   // chỉ chứa khung (vài chục KB); không Dispose, cùng lý do như LuuAnToan
        khung.SaveAs(bo);
        bo.Position = 0;
        Directory.CreateDirectory(thuMuc);
        KiemTraCoTheGhi(dich);
        string tam = Path.Combine(thuMuc, $".{Path.GetFileNameWithoutExtension(dich)}.{Guid.NewGuid():N}.tmp{duoi}");
        try
        {
            using (var nguon = new ZipArchive(bo, ZipArchiveMode.Read, leaveOpen: true))
            using (var fs = new FileStream(tam, FileMode.CreateNew, FileAccess.Write, FileShare.None, 1 << 16))
            {
                using (var goiMoi = new ZipArchive(fs, ZipArchiveMode.Create, leaveOpen: true))
                {
                    string duongSheet = TimDuongSheet(nguon, tenSheet);
                    foreach (var e in nguon.Entries)
                    {
                        var moi = goiMoi.CreateEntry(e.FullName, CompressionLevel.Fastest);
                        moi.LastWriteTime = e.LastWriteTime;
                        using var vao = e.Open();
                        using var ra = moi.Open();
                        if (e.FullName == duongSheet) ChepSheetNhanDong(vao, ra, dongMau, duLieu, soDong, tienDo);
                        else vao.CopyTo(ra);
                    }
                }
                fs.Flush(true);
            }
            XacMinhGoiXlsx(tam);
            ThayThe(tam, dich);
        }
        finally
        {
            try { if (File.Exists(tam)) File.Delete(tam); }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }
    }
}

private static string TimDuongSheet(ZipArchive goi, string tenSheet)
{
    XNamespace m = NsMain, r = NsRelDoc, p = NsRelGoi;
    XDocument wbXml, rels;
    using (var s = (goi.GetEntry("xl/workbook.xml") ?? throw new InvalidDataException("Thiếu workbook.xml")).Open())
        wbXml = XDocument.Load(s);
    using (var s = (goi.GetEntry("xl/_rels/workbook.xml.rels") ?? throw new InvalidDataException("Thiếu workbook.xml.rels")).Open())
        rels = XDocument.Load(s);
    string id = wbXml.Descendants(m + "sheet").First(x => (string?)x.Attribute("name") == tenSheet)
        .Attribute(r + "id")!.Value;
    string dich = rels.Root!.Elements(p + "Relationship").First(x => (string?)x.Attribute("Id") == id)
        .Attribute("Target")!.Value;
    return dich.StartsWith('/') ? dich[1..] : "xl/" + dich;
}

private static void ChepSheetNhanDong(Stream vao, Stream ra, int dongMau, IEnumerable<object?[]> duLieu,
    int soDong, IProgress<int>? tienDo)
{
    int lech = soDong - 1;   // các dòng phía dưới dòng mẫu dời xuống bấy nhiêu dòng
    using var rd = XmlReader.Create(vao, new XmlReaderSettings { IgnoreWhitespace = true, DtdProcessing = DtdProcessing.Prohibit });
    using var wr = XmlWriter.Create(ra, new XmlWriterSettings { Encoding = new UTF8Encoding(false) });
    rd.MoveToContent();                                   // <worksheet>
    wr.WriteStartDocument(true);
    wr.WriteStartElement(rd.Prefix, rd.LocalName, rd.NamespaceURI);
    wr.WriteAttributes(rd, true);                         // giữ khai báo namespace + mc:Ignorable
    rd.Read();
    while (!rd.EOF)
    {
        if (rd.NodeType != XmlNodeType.Element) { rd.Read(); continue; }
        switch (rd.LocalName)
        {
            case "sheetData":
                ChepSheetData(rd, wr, dongMau, lech, duLieu, soDong, tienDo);
                break;
            case "dimension":
            case "mergeCells":
                var el = (XElement)XNode.ReadFrom(rd);
                DoiThamChieu(el, dongMau, lech, laKichThuoc: el.Name.LocalName == "dimension");
                el.WriteTo(wr);
                break;
            default:
                wr.WriteNode(rd, true);                   // sheetViews, cols, pageMargins... chép nguyên
                break;
        }
    }
    wr.WriteEndElement();
    wr.WriteEndDocument();
}

private static void ChepSheetData(XmlReader rd, XmlWriter wr, int dongMau, int lech,
    IEnumerable<object?[]> duLieu, int soDong, IProgress<int>? tienDo)
{
    wr.WriteStartElement(rd.Prefix, "sheetData", NsMain);
    bool daGhi = false;
    if (rd.IsEmptyElement) rd.Read();
    else
    {
        rd.Read();
        while (rd.NodeType == XmlNodeType.Element && rd.LocalName == "row")
        {
            var row = (XElement)XNode.ReadFrom(rd);
            int r = (int)row.Attribute("r")!;
            if (r < dongMau) { row.WriteTo(wr); continue; }
            if (!daGhi)
            {
                GhiDongDuLieu(wr, r == dongMau ? row : null, duLieu, dongMau, soDong, tienDo);
                daGhi = true;
                if (r == dongMau) continue;
            }
            DoiDong(row, r + lech);
            row.WriteTo(wr);
        }
        rd.ReadEndElement();                              // </sheetData>
    }
    if (!daGhi) GhiDongDuLieu(wr, null, duLieu, dongMau, soDong, tienDo);
    wr.WriteEndElement();
}

private static void GhiDongDuLieu(XmlWriter wr, XElement? mau, IEnumerable<object?[]> duLieu,
    int dongMau, int soDong, IProgress<int>? tienDo)
{
    XNamespace m = NsMain;
    var kieuCot = new Dictionary<int, string>();          // cột -> chỉ số kiểu (s) lấy từ dòng mẫu
    int cotKieuMax = 0;
    XAttribute[] thuocTinhDong = [];
    if (mau != null)
    {
        foreach (var c in mau.Elements(m + "c"))
            if (c.Attribute("r") is { } a && c.Attribute("s") is { } s)
            {
                int cot = SoCot(a.Value);
                kieuCot[cot] = s.Value;
                if (cot > cotKieuMax) cotKieuMax = cot;
            }
        thuocTinhDong = mau.Attributes()
            .Where(a => !a.IsNamespaceDeclaration && a.Name.LocalName is not ("r" or "spans")).ToArray();
    }
    var tenCot = new List<string> { "" };
    string TenCot(int c) { while (tenCot.Count <= c) tenCot.Add(ChuCot(tenCot.Count)); return tenCot[c]; }

    int r = dongMau, dem = 0;
    foreach (var dong in duLieu)
    {
        if (dem == soDong) break;
        string sr = r.ToString(CultureInfo.InvariantCulture);
        wr.WriteStartElement("row", NsMain);
        wr.WriteAttributeString("r", sr);
        foreach (var a in thuocTinhDong) wr.WriteAttributeString(a.Name.LocalName, a.Name.NamespaceName, a.Value);
        int soCot = Math.Max(dong.Length, cotKieuMax);
        for (int c = 1; c <= soCot; c++)
        {
            object? v = c <= dong.Length ? dong[c - 1] : null;
            kieuCot.TryGetValue(c, out string? kieu);
            if (v is null or DBNull || v is string { Length: 0 })
            {
                if (kieu is null) continue;                // ô rỗng không kiểu: bỏ
                wr.WriteStartElement("c", NsMain);         // ô rỗng có kiểu: giữ viền/nền
                wr.WriteAttributeString("r", TenCot(c) + sr);
                wr.WriteAttributeString("s", kieu);
                wr.WriteEndElement();
                continue;
            }
            wr.WriteStartElement("c", NsMain);
            wr.WriteAttributeString("r", TenCot(c) + sr);
            if (kieu != null) wr.WriteAttributeString("s", kieu);
            switch (v)
            {
                case int or long or short or byte or uint or ulong or ushort or sbyte or decimal:
                    wr.WriteElementString("v", NsMain, Convert.ToString(v, CultureInfo.InvariantCulture));
                    break;
                case double d when double.IsFinite(d):
                    wr.WriteElementString("v", NsMain, d.ToString("R", CultureInfo.InvariantCulture));
                    break;
                case float f when float.IsFinite(f):
                    wr.WriteElementString("v", NsMain, ((double)f).ToString("R", CultureInfo.InvariantCulture));
                    break;
                case bool b:
                    wr.WriteAttributeString("t", "b");
                    wr.WriteElementString("v", NsMain, b ? "1" : "0");
                    break;
                default:
                    string chuoi = LocChuoiO(v is IFormattable fm ? fm.ToString(null, CultureInfo.CurrentCulture) : v.ToString() ?? "");
                    wr.WriteAttributeString("t", "inlineStr");
                    wr.WriteStartElement("is", NsMain);
                    wr.WriteStartElement("t", NsMain);
                    if (chuoi.Length > 0 && (char.IsWhiteSpace(chuoi[0]) || char.IsWhiteSpace(chuoi[^1])))
                        wr.WriteAttributeString("xml", "space", NsXml, "preserve");
                    wr.WriteString(chuoi);
                    wr.WriteEndElement();
                    wr.WriteEndElement();
                    break;
            }
            wr.WriteEndElement();
        }
        wr.WriteEndElement();
        r++;
        dem++;
        if (tienDo != null && (dem & 4095) == 0) tienDo.Report(dem);
    }
    if (dem < soDong)
        throw new InvalidDataException($"Dữ liệu chỉ có {dem} dòng, ít hơn {soDong} dòng đã khai báo.");
    tienDo?.Report(dem);
}

/// <summary>Bỏ ký tự XML không hợp lệ (ký tự điều khiển, nửa cặp surrogate) và cắt theo giới hạn 1 ô của Excel.</summary>
private static string LocChuoiO(string s)
{
    bool sach = true;
    for (int i = 0; i < s.Length; i++)
    {
        char ch = s[i];
        if (XmlConvert.IsXmlChar(ch)) continue;
        if (char.IsHighSurrogate(ch) && i + 1 < s.Length && char.IsLowSurrogate(s[i + 1])) { i++; continue; }
        sach = false;
        break;
    }
    if (!sach)
    {
        var sb = new StringBuilder(s.Length);
        for (int i = 0; i < s.Length; i++)
        {
            char ch = s[i];
            if (XmlConvert.IsXmlChar(ch)) sb.Append(ch);
            else if (char.IsHighSurrogate(ch) && i + 1 < s.Length && char.IsLowSurrogate(s[i + 1])) sb.Append(ch).Append(s[++i]);
        }
        s = sb.ToString();
    }
    if (s.Length <= GioiHanO) return s;
    int n = char.IsHighSurrogate(s[GioiHanO - 1]) ? GioiHanO - 1 : GioiHanO;   // không cắt đôi cặp surrogate
    return s[..n];
}

private static void DoiDong(XElement row, int dongMoi)
{
    XNamespace m = NsMain;
    string sr = dongMoi.ToString(CultureInfo.InvariantCulture);
    row.SetAttributeValue("r", sr);
    foreach (var c in row.Elements(m + "c"))
        if (c.Attribute("r") is { } a) a.Value = ChuCot(SoCot(a.Value)) + sr;
}

/// <summary>Dời tham chiếu (vd "A6:G6") của các dòng nằm dưới dòng mẫu. dimension dời cả khi kết thúc đúng dòng mẫu.</summary>
private static void DoiThamChieu(XElement el, int dongMau, int lech, bool laKichThuoc)
{
    foreach (var x in el.DescendantsAndSelf())
    {
        if (x.Attribute("ref") is not { } a) continue;
        var phan = a.Value.Split(':');
        for (int i = 0; i < phan.Length; i++)
        {
            int k = 0;
            while (k < phan[i].Length && char.IsLetter(phan[i][k])) k++;
            if (!int.TryParse(phan[i].AsSpan(k), NumberStyles.None, CultureInfo.InvariantCulture, out int dong)) continue;
            if (dong > dongMau || (laKichThuoc && dong == dongMau && i == phan.Length - 1))
                phan[i] = phan[i][..k] + (dong + lech).ToString(CultureInfo.InvariantCulture);
        }
        a.Value = string.Join(':', phan);
    }
}

private static int SoCot(string thamChieu)
{
    int cot = 0;
    foreach (char ch in thamChieu)
    {
        if (ch is < 'A' or > 'Z') break;
        cot = cot * 26 + (ch - 'A' + 1);
    }
    return cot;
}

private static string ChuCot(int cot)
{
    Span<char> b = stackalloc char[3];
    int n = b.Length;
    while (cot > 0) { cot--; b[--n] = (char)('A' + cot % 26); cot /= 26; }
    return new string(b[n..]);
}

Thay khối ghi Excel trong Form1_9_HeThong_NhatKy.cs, dòng 1012–1052 (từ toolStripStatusLabel2.Text = "Đang ghi file Excel..."; tới hết await Task.Run(...); phần giải mã song song phía trên giữ nguyên):

csharp
toolStripStatusLabel2.Text = "Đang ghi file Excel...";
const int NguongGhiLuong = 50_000;            // dưới ngưỡng: giữ nguyên đường ClosedXML cũ
int tong = listExport.Count;
bool theoLuong = tong > NguongGhiLuong;
IProgress<int> tienDo = new Progress<int>(n => toolStripStatusLabel2.Text = $"Đang ghi file Excel... {n:N0}/{tong:N0}");
static object?[] TaoDong(NhatKyModel x) => new object?[] { x.ID, x.ThoiGian, x.TenMay, x.ID_CPU, x.TaiKhoan, x.HanhDong, x.GhiChu };
// 3. XUẤT EXCEL: InsertData 1 chạm (bảng thường) hoặc ghi theo luồng (bảng rất lớn)
await Task.Run(() =>
{
    using var wb = new XLWorkbook();
    var ws = wb.Worksheets.Add("Nhật ký phần mềm");
    // --- Vẽ Header ---
    ws.Cell(1, 1).Value = "THỐNG KÊ";
    ws.Range(1, 1, 1, 7).Merge().Style.Font.SetBold().Font.SetFontSize(14).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
    ws.Cell(2, 1).Value = $"NHẬT KÝ HOẠT ĐỘNG PHẦN MỀM THI ĐUA NĂM {Module_HeThong.LayNamHeThong()}";
    ws.Range(2, 1, 2, 7).Merge().Style.Font.SetBold().Font.SetFontSize(14).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
    // --- Vẽ Tiêu đề cột ---
    string[] headers = { "ID", "Thời gian", "Tên máy", "ID CPU", "Tài khoản", "Hành động", Module_HeThong.TieuDeCot.GhiChu };
    var hangTieuDe = ws.Range(4, 1, 4, headers.Length);
    for (int i = 0; i < headers.Length; i++) ws.Cell(4, i + 1).Value = headers[i];
    hangTieuDe.Style.Font.Bold = true;                                   // style 1 lần cho cả hàng
    hangTieuDe.Style.Fill.BackgroundColor = XLColor.LightGray;
    hangTieuDe.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
    // --- Dữ liệu ---
    // Chế độ luồng: khung chỉ có 1 dòng mẫu (dòng 5) mang kiểu; dữ liệu thật được ghi thẳng xuống đĩa khi lưu
    int soDongKhung = theoLuong ? 1 : tong;
    List<object?[]> dataToInsert = theoLuong
        ? listExport.Take(5000).Select(TaoDong).ToList()                 // chỉ để đo độ rộng cột (DatDoRongCot quét tối đa 5000 dòng)
        : listExport.Select(TaoDong).ToList();
    if (theoLuong) for (int c = 1; c <= 7; c++) ws.Cell(5, c).Value = "x";   // giữ chỗ, bị thay khi lưu
    else ws.Cell(5, 1).InsertData(dataToInsert);
    // --- ĐỊNH DẠNG KHUNG 1 LẦN DUY NHẤT CHO TOÀN BỘ BẢNG ---
    var tableRange = ws.Range(4, 1, soDongKhung + 4, 7);
    tableRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
    tableRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
    tableRange.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
    // Canh trái riêng cho các cột ID, Tài khoản, Hành động, Ghi chú
    ws.Range(5, 1, soDongKhung + 4, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
    ws.Range(5, 5, soDongKhung + 4, 7).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
    // --- Dòng Tổng cộng ---
    int tongCongRow = soDongKhung + 5;
    ws.Cell(tongCongRow, 1).Value = $"Tổng cộng: {tong} hành động./.";
    ws.Range(tongCongRow, 1, tongCongRow, 7).Merge().Style.Font.SetBold().Font.SetItalic().Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
    // Căn chỉnh độ rộng cột
    Module_ExcelAnToan.DatDoRongCot(ws, dataToInsert, 1, headers);   // tính từ RAM, thay AdjustToContents
    Module_BanQuyen.DongDauExcel(wb);
    if (theoLuong)
        Module_ExcelAnToan.LuuBangLonTheoLuong(wb, "Nhật ký phần mềm", 5, listExport.Select(TaoDong), tong, fullPath, tienDo);
    else
        Module_ExcelAnToan.LuuAnToan(wb, fullPath);
});

Ghi chú: hàng tiêu đề đổi từ style từng ô sang style cả hàng; kết quả trong Excel như nhau. Nếu muốn giữ đúng từng dòng cũ thì để nguyên vòng for cũ, không ảnh hưởng tốc độ.

Lợi ích (ước lượng, phải đo): trên 50.000 dòng, RAM đỉnh phần Excel giảm từ hàng trăm MB xuống cỡ vài chục MB (còn lại là chuỗi nhật ký đã giải mã, vốn đã nằm trong _listFiltered); thời gian ghi giảm khoảng 2–4 lần. Dưới 50.000 dòng: không đổi gì.

Rủi ro: trung bình vì là code mới. Cần thử: mở tệp bằng Excel (không báo sửa lỗi), nhập lại bằng ExcelDataReader, kiểm dòng Tổng cộng và ô gộp đúng vị trí, nhật ký có ký tự lạ/rất dài, ổ đĩa đầy giữa chừng (tệp cũ phải còn nguyên).

Có thể dùng lại LuuBangLonTheoLuong cho bảng phẳng lớn khác (Form4_2 GhiFileExcelKhenThuongToanBo, Module_BaNhat sổ vàng) nếu đo thấy cần, với điều kiện khung thỏa giới hạn nêu trên.

4. Những kỹ thuật đã cân nhắc nhưng không nên làm
Đổi thư viện (EPPlus, NPOI, MiniExcel, Interop): EPPlus từ bản 5 cần giấy phép thương mại; NPOI nặng hơn ClosedXML; MiniExcel nhanh nhưng thêm phụ thuộc và không giữ được kiểu chi tiết; Interop cần Office trên máy. Mục 3 đạt lợi ích chính mà không thêm gói nào.
ArrayPool/Span cho dữ liệu ô: dữ liệu là chuỗi đã giải mã và object?[] mỗi dòng, không có bộ đệm byte lớn để thuê lại; lợi ích gần như bằng 0.
Giải mã song song trong Module_XuatNhapDuLieuThiDua.DocDanhSachVaoSheet (dòng 247): giải mã có cache, danh sách vài nghìn dòng mất dưới 0,1 s; SqliteDataReader không an toàn đa luồng nên song song hóa thêm rủi ro mà không đáng.
SaveOptions { GenerateCalculationChain = false }: chỉ bớt vài mili giây; Module_XuatTongHop có công thức nên giữ mặc định cho đơn giản.
IAsyncEnumerable: ClosedXML và XmlWriter ghi đồng bộ; luồng nền + IProgress<int> như mục 3 là đủ, không cần thêm tầng async.
5. Đo trước/sau

Thêm lớp đo nhỏ (chỉ dùng khi thử, có thể để trong #if DEBUG):

csharp
internal static class Module_DoHieuNang
{
    public static IDisposable Do(string ten) => new Phien(ten);
    private sealed class Phien(string ten) : IDisposable
    {
        private readonly long _t0 = System.Diagnostics.Stopwatch.GetTimestamp();
        private readonly long _cap0 = GC.GetTotalAllocatedBytes();
        public void Dispose()
        {
            using var p = System.Diagnostics.Process.GetCurrentProcess();
            System.Diagnostics.Debug.WriteLine(
                $"{ten}: {System.Diagnostics.Stopwatch.GetElapsedTime(_t0).TotalMilliseconds:N0} ms | " +
                $"cấp phát {(GC.GetTotalAllocatedBytes() - _cap0) / 1048576.0:N1} MB | " +
                $"đỉnh RAM tiến trình {p.PeakWorkingSet64 / 1048576.0:N0} MB");
        }
    }
}
// Dùng: đặt dòng đầu tiên trong Task.Run của hàm xuất
// using var _ = Module_DoHieuNang.Do("Xuất nhật ký");

Cách đo: mỗi lần đo mở phần mềm mới (vì "đỉnh RAM" tính cả phiên), dùng bản sao CSDL thử có 10.000 / 100.000 / 300.000 dòng nhật ký, xuất 3 lần lấy số giữa. So sánh đường cũ (đặt NguongGhiLuong = int.MaxValue) với đường mới.

6. Dọn nhỏ phát hiện khi rà
Form3_8_ThiDua_KetQuaTuan.cs:1 using DocumentFormat.OpenXml.Bibliography; và Form2_2_PhanLoai_DanhSach.cs:3 using DocumentFormat.OpenXml; có vẻ do Visual Studio tự thêm. Xóa rồi build lại; nếu build vẫn qua thì bỏ hẳn để tránh trùng tên kiểu về sau.