# Kiến trúc và quy ước bảo trì

Tài liệu cho người sửa mã. Tên form tra ở `BANDO_FORM.md`. Tài liệu chỉ mô tả cách mã đang chạy, không đặt quy tắc nghiệp vụ mới.

## 1. Bố cục mã nguồn

| Loại tệp | Vai trò |
|---|---|
| `Form<Nhóm>_<Số>_<Nhóm>_<ChứcNăng>.cs` | Logic của form: sự kiện, nạp/ghi dữ liệu |
| `*.Designer.cs`, `*.resx` | Visual Studio tự sinh: **không sửa hàng loạt** (chỉ sửa tay đúng khối khi thêm/chuyển control) |
| `Module_GiaoDien_<Nhóm>_<Số>_...cs` | Chỉ trình bày giao diện của form cùng số (màu, bo góc, bố cục). Gọi 1 dòng `ApDung(this)` trong constructor; tìm control theo tên |
| `Module_*.cs` khác | Lớp `static` dùng chung (CSDL, mã hóa, chế độ, xuất Excel/PDF...) |
| `Tests/PhanMemThiDua2026.Tests` | xUnit, bị loại khỏi Compile của dự án chính (dự án chính có `InternalsVisibleTo`) |

Quy ước đặt tên:
- Tên hàm/biến/tham số: tiếng Việt **không dấu**. Chỉ chú thích và chuỗi hiển thị có dấu.
- Mọi tệp `.cs` tự tạo (trừ Form và mã tự sinh) phải có tiền tố `Module_`.
- Hàm phụ chỉ phục vụ một form thì đặt vào `Module_GiaoDien_<form>` sẵn có, không tạo tệp mới.
- Form chỉ có mã (không có `.Designer.cs`) phải có `[System.ComponentModel.DesignerCategory("Code")]`.
- Form lớn chia `#region` theo chủ đề. Vùng chỉ gom các hàm nằm liền nhau, không di chuyển mã.

## 2. Cơ sở dữ liệu

SQLite (Microsoft.Data.Sqlite), 4 tệp trong `Database`, đường dẫn lấy từ `Module_DanduongGPS.DuongDanCSDL1..4`:

| Tệp | Nội dung |
|---|---|
| `csdl1.db` | Tài khoản, đăng nhập |
| `csdl2.db` | Cấu hình, danh sách gốc CBCS (`DanhSach_*`), đơn vị, chỉ huy, quy định tỷ lệ, Ba nhất |
| `csdl3.db` | Nhật ký |
| `csdl4.db` | Thi đua tháng (`ThiDuaThang_*`), khen thưởng (`ThongKe_*`), thi đua tập thể |
| `LuuTruThiDua_LichSu\ThiDua_<CheDo>_Nam<năm>.db`, `KhenThuong_<CheDo>_Nam<năm>.db` | Dữ liệu năm cũ (tệp năm N chứa kết quả năm N-1) |

Quy tắc khi viết truy vấn:
- **Kết nối:** luôn qua `Module_KetNoiCSDL.ChuoiKetNoi(...)` / `MoKetNoi(...)`. Không ghép tay `"Data Source=..."`, vì đường dẫn có `;` sẽ làm hỏng chuỗi kết nối.
- **Tên bảng theo chế độ:** lấy từ `Module_CheDoDoiTuong` (ví dụ `Module_CheDoDoiTuong.BangDanhSach`), không viết cứng. Mọi bảng theo chế độ có hậu tố `_CBCS` / `_TanBinh` / `_HocVien`, kể cả bảng chỉ một chế độ dùng.
- **Tên bảng/cột:** không dấu. Đổi tên thì thêm cặp cũ → mới vào danh sách đổi tên (`Module_CheDoDoiTuong.BangDoiTenCSDL2/4`, `Module_TenCotKhongDau`) để CSDL cũ tự đổi theo.
- **Bảng/cột mới:** chỉ cần thêm vào lệnh `CREATE TABLE IF NOT EXISTS` ở danh sách đảm bảo cấu trúc. `Module_DamBaoCauTruc.BoSungCotThieu` tự `ALTER ADD COLUMN` cho CSDL cũ, không viết `ALTER` riêng.
- **Dữ liệu mã hóa theo ô** (mỗi lần mã hóa sinh nonce ngẫu nhiên): không `WHERE SoHieu=@x` trên cột mã hóa và chỉ mục trên các cột đó vô dụng. Muốn so khớp thì giải mã, `Trim`, rồi so `OrdinalIgnoreCase`. Chỉ mục hiện chỉ có khóa chính và `STT` của 3 bảng danh sách. Thêm chỉ mục thì phải đo trước.
- **Ghi hàng loạt** vào bảng đang gắn lưới: tháo `DataSource` trước, ghi xong gắn lại (giữ nguyên lưới thì 6.000 dòng mất khoảng 12 s, tháo ra còn khoảng 0,15 s).

Thứ tự lúc nạp đường dẫn (`Module_DanduongGPS.NapLaiDuongDan`): `Module_TenCotKhongDau.ChuanHoaTatCa` (đổi tên cũ) → `Module_DamBaoCauTruc.DamBaoTatCa` (tạo bảng/cột thiếu). Bước nâng cấp lược đồ (`Module_LichXet.NangCapBang`) phải chạy **trước** `BoSungCotThieu`, nếu không sẽ mất bước chuyển dữ liệu.

## 3. Ba chế độ: CBCS / Tân binh / Học viên

- `enum CheDoDoiTuong { CBCS, TanBinh, HocVien }`. Chế độ hiện tại: `Module_TaiKhoan.CheDoHienTai`.
- Tân binh và Học viên chung logic ("nhóm tuần"): không có Ban chỉ huy, không xét năm, không thi đua tập thể. Lịch tuần/tháng lấy từ `Module_LichXet` (nguồn duy nhất về cột tuần và nhãn).
- `LaCheDoTanBinh()` chỉ dùng để **rẽ nhánh logic**, không dùng để chọn bảng.
- Mỗi lượt đọc/đồng bộ chỉ lấy chế độ **một lần** rồi truyền xuống. Không đọc lại giữa chừng, vì nếu chế độ đổi giữa lượt sẽ ghi nhầm vào bảng của chế độ khác.
- Tính năng chỉ dành cho CBCS: ẩn nút, đồng thời chặn trong hàm.
- Tân binh/Học viên chưa có Số hiệu dùng mã tạm `TB00001` / `HV00001`.

## 4. Luồng dữ liệu chính

```
Danh sách gốc (csdl2 DanhSach_*)  ←  Form2_2 (sửa, xóa, nạp Excel), Form2_3 (thêm CBCS)
        │ Module_DongBoThongTinCBCS: đổi họ tên/đơn vị... thì cập nhật Ba nhất, thi đua, khen thưởng (không sửa dữ liệu lịch sử)
        ▼
Thi đua tháng (csdl4 ThiDuaThang_*)  ←  Form3_2 đồng bộ từ danh sách gốc
        │ Form3_9 tính phân loại tháng (lấy dữ liệu từ RAM của Form3_2)
        ▼
Trang chủ Form1_6: Bảng 1 / Bảng 2, tỷ lệ %, xuất phiếu / trình ký / PDF
Lưu theo năm → LuuTruThiDua_LichSu (đọc lại ở các form "Năm cũ")
```

Khen thưởng (nhóm Form4) tách khỏi thi đua. Danh sách khen thưởng cá nhân lấy gốc từ Form2_2, khóa là Số hiệu.

### Làm mới sau khi dữ liệu đổi
- Mọi chỗ ghi danh sách gốc phải gọi `Module_DataCache.Clear()` (hàm này tăng `Module_ChuKyCSDL`). Trang giữ trong RAM so chữ ký khi hiện lại.
- Trang được giữ trong RAM để dùng lại thì phải so chữ ký trong `OnVisibleChanged`, và phải được hủy khi đổi chế độ ở khung chính (`Form1_5`).
- Form3_2: thêm nguồn dữ liệu hiển thị mới thì đưa vào `TinhVanTay`. Sửa dữ liệu RAM thì tăng `_phienDuLieu`, nếu không Form3_9 sẽ hiện dữ liệu cũ.
- Trang bị che trong `PanelContainer` vẫn có `Visible = true`. `PerformClick` trên nút của form đang ẩn không chạy, nên phải gọi thẳng hàm nạp.

## 5. Giao diện

- Hộp thoại: `Module_HopThoaiXanhLa` (`Hien`, `HienLoi`, `HoiDongY`, `ChonCach`). Không dùng `MessageBox` trực tiếp cho hộp thoại mới.
- Gợi ý nút: `Module_GoiY.Gan`. Biểu tượng nút: tự vẽ qua `Module_BieuTuongNut` / `Module_KieuIcon`.
- Thanh tiến trình trên `StatusStrip`: `Module_ThanhTienTrinh`.
- Menu chuột phải của lưới Krypton: gọi `Module_MenuChuotPhai.TichHopGiaoDien` **sau** lần gán `grid.ContextMenuStrip` cuối cùng.
- Bố cục và DPI: `Module_BoCucThichUng`, `Module_LuoiTuDanCot`. Thay đổi bố cục thì chạy thử ở 100% / 125% / 150%.
- `Module_TamDungBoCuc.ChayKhongDanTrang` chỉ được bọc quanh `ApDung` của những module đã so tọa độ. Có 12 module **không được** bọc, vì control neo theo `Anchor` sẽ lệch.
- Tên đơn vị: so **nguyên văn** (Trim + Ordinal) qua `Module_DonVi`. Không đổi hoa/thường, không gộp khoảng trắng, không nối danh sách đơn vị bằng dấu phẩy.
- Hàm dùng chung có sẵn: `Module_HeThong`, `Module_HamDungChung`, `Module_GiaoDienChung`, `Module_HinhVe`. Tìm ở đây trước khi chép thêm một bản hàm.

## 6. Những chỗ cố ý không gộp

Các chỗ dưới đây trông giống nhau nhưng được giữ riêng có lý do. Muốn gộp thì phải có test bao phủ và so IL.

- **Hàm giải mã bọc tại chỗ** (`GiaiMaAnToan`, `GiaiMaSafe`, `SafeDecrypt`, `GiaiMaO`...): mỗi nơi xử lý lỗi khác nhau (trả rỗng / trả nguyên văn / bỏ qua).
- **Cặp form năm hiện tại / năm cũ** (Form3_2/3_4, Form4_2/4_4, Form4_3/4_5, Form3_3/3_5): nguồn tệp và giao diện khác nhau. Riêng các hàm tĩnh **giống y hệt** của Form4_2/4_4 (lọc combo, kiểm tra bảng, định dạng lưới danh sách CBCS...) đã gom vào `Module_KhenThuongCaNhanChung`, hai form gọi qua `using static`. Sửa các hàm này thì cả hai trang cùng đổi.
- **4 form vỏ** `Form2_1`, `Form3_1`, `Form4_1`, `Form5_1`: khung chính nhận diện chúng theo kiểu, và mỗi form có bước dựng sẵn/nạp nền riêng.
- `Module_MaMay.cs`, `Module_DinhDangKhoa.cs`, `Module_GiaoDienCapKhoa.cs`: một dự án khác liên kết thẳng tới 3 tệp này. Phải tìm ở dự án đó trước khi xóa hay đổi gì.
- Tên được gọi qua reflection hoặc ghép chuỗi: `ReloadDuLieu*`, `ReloadData*`, `DuongDanCSDL1..4`, ảnh `desktop_1..5`, control tìm theo tên trong các `Module_GiaoDien_*`. Công cụ "tìm tham chiếu" không thấy các tên này, nên đổi tên sẽ làm hỏng chương trình lúc chạy.

## 7. An toàn khi chạy trên máy người dùng

- Phần mềm **không xóa gì** ở thư mục chứa exe. Gặp mục lạ thì cảnh báo và thoát. Thêm tệp/thư mục mới ở thư mục gốc thì phải thêm vào danh sách hợp lệ (`ThuMucGocHopLe` / `TepGocHopLe`).
- Không ghi vào AppData. Tệp tạm và nhật ký phát triển để trong `Database\NhatKyNhaPhatTrien`.
- Tránh các hành vi dễ bị phần mềm diệt virus nghi ngờ (dò phím toàn cục, ghi Registry, chụp màn hình, nạp DLL ngoài System32). Cần làm thì trao đổi trước.
- Mã hóa dữ liệu nằm trong `Module_BaoMatAES`. Không đổi định dạng mã hóa hay thiết kế bảo mật khi refactor.

## 8. Quy trình sửa an toàn

1. Chỉ build và test ở **Release**: `dotnet build -c Release`, `dotnet test Tests/PhanMemThiDua2026.Tests -c Release`.
2. Trước một đợt sửa lớn, tạo mốc: `git update-ref refs/backup/<tên> $(git stash create)` (hoặc dùng commit nếu không còn thay đổi dở).
3. Với thay đổi không được làm đổi mã chạy (xóa chú thích, `#region`, đổi định dạng): build tất định rồi so hash DLL.
   ```
   dotnet build PhanMemThiDua2026.csproj -c Release -p:DebugType=none -o <thư mục tạm>/truoc
   ... sửa ...
   dotnet build PhanMemThiDua2026.csproj -c Release -p:DebugType=none -o <thư mục tạm>/sau
   sha256sum <thư mục tạm>/truoc/PhanMemThiDua2026.dll <thư mục tạm>/sau/PhanMemThiDua2026.dll
   ```
   Hai hash phải trùng nhau.
4. Giữ nguyên kiểu xuống dòng của từng tệp (đa số CRLF; `Form1_6_HeThong_TrangChu.cs` là LF). `sed -i` / `perl -i` trong Git Bash có thể đổi CRLF thành LF và làm đổi chuỗi verbatim, nên phải sửa ở chế độ nhị phân.
5. Sửa giao diện thì chạy thử form đó ở 100% và 125%.
