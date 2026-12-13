Phần mềm chạy ổn và khâu vận hành được lo kỹ, nhưng kiến trúc là chỗ yếu: giao diện, nghiệp vụ và SQL trộn chung trong các Form rất lớn.

Điểm mạnh: có test riêng cho mã hóa V1 đến V6, CI chạy 271 test, SQL dùng tham số, ghi có giao dịch, mật khẩu băm BCrypt.
Kiến trúc: 51 trên 68 form tự mở kết nối và viết SQL. Form2_2 dài 5.317 dòng. Module gọi ngược lên Form và tự hiện MessageBox, nên không test được và không dùng lại cho web được.
Biến dùng chung: khoảng 94 biến static ai cũng gán được, như Module_TaiKhoan.TenTaiKhoan_RAM, sẽ sai ngay khi lên web nhiều người dùng.
Nuốt lỗi: 306 catch { } rỗng. Ở Module_DonVi.cs:50, giải mã lỗi thì chuỗi còn mã hóa hiện ra như tên đơn vị.
Async: 24 hàm async void không phải sự kiện, nên đổi sang async Task.
Triển khai: chưa có bộ cài, chưa ký số. ServiceBackup và ServiceRestore không nằm trong repo.

Lộ trình gồm 3 giai đoạn:

Ngắn hạn: ký số, làm bộ cài, ghi nhật ký thay cho catch rỗng, sửa async void.
Trung hạn: tách thư viện Core không phụ thuộc WinForms, làm thử trên Form2_2 trước.
Dài hạn: làm bản web dùng lại Core. Bản này cần CSDL máy chủ, tức là phải nhập dữ liệu cũ sang, khác nguyên tắc không chuyển dữ liệu hiện tại, nên để bạn quyết.

CSDL đang đặt trên từng máy, hay nhiều máy cùng ghi vào một thư mục chia sẻ mạng? Nếu là thư mục chia sẻ thì SQLite dễ hỏng tệp.
Nhận xét chuyên sâu: Phần mềm Thi đua 2026 (góc nhìn kỹ sư phần mềm)

Nguồn: repo BichKhueK02/PhanMemThiDua2026, commit 7d71bf9 (master), ngày 13/12/2026. Chưa build (máy rà không có .NET 10 SDK). Ràng buộc giữ nguyên: đọc được CSDL cũ, giữ mã hóa V1–V6 và khóa cũ, không chuyển đổi dữ liệu.

0. Đánh giá chung

Đây là một sản phẩm chạy được, được chăm chút về chi tiết vận hành (thoát an toàn, chống diệt virus báo nhầm, tương thích dữ liệu, CI có kiểm lỗ hổng). Điểm yếu nằm ở kiến trúc: nghiệp vụ, truy cập dữ liệu và giao diện trộn vào nhau trong các Form rất lớn, trạng thái dùng chung là biến tĩnh. Ở quy mô hiện tại (~162 nghìn dòng, 68 form, 124 module) cách làm này còn giữ được, nhưng mỗi tính năng mới sẽ đắt dần, và đây là rào cản chính cho mục tiêu đưa lên web nội bộ.

Số liệu đo trên mã (không tính ThuVien, Tests):

Chỉ số	Giá trị
Tệp .cs / tổng dòng	257 / ~162.000
Form / Module	68 / 124
Form tự viết SQL (CommandText, SqliteCommand, MoKetNoi)	51/68 form; 175 lệnh SQL trong Form, 230 trong Module
Hàm > 100 dòng / > 200 dòng	79 / 10 (dài nhất 592 dòng)
catch { } rỗng / chỉ có chú thích	306 / 69
async void	247 (24 không phải hàm sự kiện)
Trường static có thể ghi (public/internal)	~94
Module gọi MessageBox.Show	42 lần
Tệp Module có nhắc tới kiểu Form cụ thể	95
Interface tự định nghĩa / DI	4 / không có
Kiểm thử xUnit	39 tệp, 271 ca
Giao dịch (BeginTransaction) / tham số SQL	92 / 412
1. Điểm mạnh thật
Tương thích dữ liệu được kiểm thử: có TuongThichMaHoaTests, MaHoaCSDL1Tests, GiaiMaAnToanTests, NhatKyMaHoaTests. Đây là thứ quý nhất khi phần mềm đã triển khai nhiều máy.
CI nghiêm túc (.github/workflows/build.yml): ghim SHA cho action, quyền chỉ đọc, kiểm lỗ hổng NuGet kể cả gián tiếp, build Release, chạy test. Nhiều dự án lớn chưa có.
SQL an toàn với injection: giá trị đi qua tham số (412 chỗ), phần nội suy chủ yếu là tên bảng/cột lấy từ hằng và được bọc [ ]/Q(). Không thấy chỗ nào ghép giá trị người dùng vào câu lệnh.
Ghi dữ liệu có giao dịch (92 chỗ), nhật ký dùng WAL + synchronous=NORMAL hợp lý (Module_NhatKy.cs:136).
Xử lý lỗi toàn cục đủ (Program.cs:523–549) và thoát an toàn có giới hạn thời gian (Module_ThoatAnToan).
Mật khẩu dùng BCrypt, khóa hệ thống đã thôi trả khóa dự phòng cứng.
Ý thức về môi trường cơ quan: tránh API nhạy cảm, không cần quyền admin, lối tắt bằng IShellLinkW, kiểm chữ ký tệp đi kèm.
Đã theo kịp .NET 10: Nullable bật, System.Threading.Lock, [GeneratedRegex], Microsoft.Data.Sqlite 10, PdfiumViewer biên dịch lại thay BinaryFormatter.
Phiên bản một nguồn (csproj:10–17) và chú thích tiếng Việt kỹ, giải thích lý do chứ không chỉ mô tả.
2. Điểm yếu và rủi ro (theo mức nặng)
2.1 Kiến trúc: Form "toàn năng", không có tầng nghiệp vụ (NẶNG)
Form lớn: Form2_2_PhanLoai_DanhSach.cs 5.317 dòng, Form3_2_ThiDua_CaNhan.cs 4.009, Form1_6_HeThong_TrangChu.cs 3.825, Form4_2 2.511, Form6_1 2.337.
Hàm lớn: Module_ChuyenGiaoDuLieu.cs:604 DocMangJsonTheoLuong 592 dòng; Form6_6:340 kryptonButton1_NhapData_Click 362 dòng; Form3_2:2994 kryptonButton_XuatData_Click 350 dòng; Form3_2:3531 NhapTuTepExcelAsync 302; Form2_2:3919 ChayNhapDuLieuTuFileExcelAsync 282.
51/68 form tự mở kết nối và viết SQL. Quy tắc tính thi đua, đọc Excel, ghi CSDL và cập nhật lưới nằm chung một hàm sự kiện.
Chiều phụ thuộc bị vòng: Module gọi ngược Form (95 tệp) và tự hiện MessageBox (42 lần), nên Module cũng không tách khỏi WinForms được.
Hệ quả:
Không kiểm thử được phần nghiệp vụ nằm trong Form (271 test hiện chỉ phủ phần đã tách ra Module).
Không dùng lại được cho web: mọi quy tắc phải viết lại hoặc tách ra trước.
Sửa một chỗ dễ vỡ chỗ khác vì trạng thái và luồng nằm rải rác.
2.2 Trạng thái toàn cục có thể ghi (NẶNG với web, VỪA với WinForms)
~94 trường static public/internal không readonly. Ví dụ Module_TaiKhoan.TenTaiKhoan_RAM (Module_DanduongGPS.cs:367) là public static string ai cũng gán được, 352 chỗ dùng Module_TaiKhoan..
Khóa phiên làm việc (Module_DanduongGPS.ToiYeuMeoCam1_KeyMaHoa...) cũng là static dùng chung.
Với một người dùng/một tiến trình thì chạy được. Trên web (nhiều người cùng lúc, một tiến trình) thì sai ngay: người này thấy tài khoản/khóa của người kia.
2.3 Nuốt lỗi im lặng (VỪA)
306 catch { } rỗng, 69 catch chỉ có chú thích. Phần lớn ở mã giao diện (vẽ, hoạt ảnh) là chấp nhận được.
Ở đường dữ liệu thì nguy hiểm: lỗi đọc/giải mã bị nuốt thì kết quả sai mà không ai biết. Ví dụ:
Form2_2_PhanLoai_DanhSach.cs:4326: lỗi khi nạp danh sách chức vụ bị nuốt cả khối → danh sách rỗng im lặng.
Module_DonVi.cs:50: giải mã tên đơn vị lỗi → giữ nguyên chuỗi mã hóa và hiển thị như tên đơn vị.
Form3_2_ThiDua_CaNhan.cs:3646: giải mã phiên bản tệp Excel lỗi → coi như tệp không có phiên bản, không ghi lý do.
Các try { Rollback(); } catch { } (Form2_3:566, 1304, 1863; Module_DongBo:493) là chấp nhận được.
Đề xuất: quy ước 2 loại. Mã vẽ/hoạt ảnh: giữ. Mã đọc/ghi tệp, CSDL, giải mã: ít nhất ghi Module_NhatKy hoặc Debug.WriteLine + trả trạng thái lỗi.
2.4 Bất đồng bộ (VỪA)
247 async void, trong đó 24 không phải hàm sự kiện. Lỗi trong đó chỉ được bắt bởi handler toàn cục, mất ngữ cảnh (đang lưu gì, form nào).
Đề xuất: hàm không phải sự kiện đổi thành async Task; hàm sự kiện bọc try/catch ở đầu và báo lỗi theo ngữ cảnh.
2.5 Truy cập dữ liệu (VỪA)
Không có lớp truy cập dữ liệu thống nhất: mỗi Form tự viết SQL, tự đọc DataReader, tự giải mã. Cùng một bảng được đọc ở nhiều nơi với SQL khác nhau.
CSDL chính dùng journal mặc định (rollback), chỉ nhật ký dùng WAL. Nếu cơ quan đặt CSDL trên thư mục chia sẻ mạng cho nhiều máy cùng ghi, SQLite qua SMB dễ hỏng khóa/hỏng tệp. Cần xác nhận cách triển khai thực tế.
Mã hóa theo từng trường (V5/V6 GCM) khiến không dùng được chỉ mục/tìm kiếm SQL trên cột mã hóa; hiện bù bằng giải mã song song + cache 300k mục. Cách này có trần khi dữ liệu tăng nhiều năm.
30 chỗ new DataTable: nặng RAM với bảng lớn, không có kiểu.
2.6 Bảo mật (VỪA, biết rõ giới hạn)
Khóa giải mã nằm trong tệp khóa đi kèm và một phần nhúng trong mã. Ai có exe + tệp khóa + CSDL đều giải mã được. Đây là bảo vệ ở mức "người dùng thường không đọc được", không phải chống người có quyền vào máy. Không đổi được vì ràng buộc V1–V6; nên ghi rõ mô hình đe dọa này trong tài liệu.
Quyền (admin/người dùng) kiểm ở phía giao diện, trạng thái đăng nhập là biến static. Chấp nhận được cho ứng dụng cài máy, không dùng lại được cho web.
Chưa ký số exe/DLL (xem RaSoat_DiemNghen_va_DietVirus.md).
2.7 Kiểm thử (VỪA)
Tốt: 271 ca, có test tương thích mã hóa, CI chạy test.
Thiếu: không có test cho luồng nghiệp vụ trong Form (nhập Excel, tính phân loại tháng, xuất biên bản…) vì logic chưa tách ra.
Không có số đo độ phủ. Nên thêm coverlet vào CI để biết phần nào chưa có test.
2.8 Triển khai và cập nhật (VỪA)
Không có bộ cài chuẩn, chưa ký số, không có cơ chế cập nhật; ServiceBackup/ServiceRestore không nằm trong repo này (csproj:51 loại trừ thư mục nhưng thư mục không có trên git) nên không build lại được toàn bộ sản phẩm từ một repo.
Đề xuất: đưa 2 dự án dịch vụ vào cùng solution (hoặc repo riêng có CI), bộ cài Inno Setup/WiX có ký số, ghi phiên bản CSDL tối thiểu trong bộ cài.
2.9 Đặt tên và tổ chức tệp (NHẸ nhưng tốn công bảo trì)
Tên mặc định của Designer còn nhiều: label11, kryptonButton1_NhapData_Click, richTextBox1_TomTatThanhTichBaNhat.
Tên không gợi nghĩa: ToiYeuMeoCam1, HanhTrinhToiColombiaAsync, HoaVanNoTrenDuongRaChienDich256v1, Module_DanduongGPS (chứa khóa và tài khoản). Người mới không đoán được chức năng. Không đổi tên phần liên quan khóa nếu chưa có test bao quanh; có thể thêm chú thích /// <summary> nói rõ vai trò.
Một tệp nhiều lớp/nhiều namespace: Module_TaiKhoan nằm trong Module_DanduongGPS.cs:365; Module_GiaoDien_1_5_HeThong_KhungChinh.cs có 4 khối namespace.
Báo cáo (BaoCao_RaSoat_NET10.md, 2.192 dòng thay đổi ở commit 7d71bf9) nằm lẫn với mã ở thư mục gốc; nên chuyển vào docs/.
2.10 Ghi chú về commit 7d71bf9
Đã áp đúng bản vá GeneratedRegex và sửa so sánh chữ hoa/thường (Form1_6:3027/3142, Form7_1). Tốt.
DoiFontRieng (Form1_6_HeThong_TrangChu.cs:1879, Form5_4_BaNhat_TomTatThanhTich.cs:420):
Đúng ở 2 chỗ đang dùng vì Designer có gán Font riêng cho label11 và richTextBox1_TomTatThanhTichBaNhat.
Nhưng hàm bị chép 2 lần, và nếu sau này dùng cho control không có Font riêng thì c.Font là font kế thừa từ Panel cha, hàm sẽ Dispose font của Panel (lỗi "Parameter is not valid" khi vẽ).
Đề xuất: đưa vào 1 module dùng chung và thêm điều kiện !ReferenceEquals(cu, c.Parent?.Font).
3. Lộ trình cải thiện (giữ CSDL cũ và V1–V6)
Ngắn hạn (1–4 tuần, rủi ro thấp)
Ký số + bộ cài chuẩn; đưa ServiceBackup/ServiceRestore vào cùng solution và CI.
Quy ước xử lý lỗi: thay catch { } ở đường đọc/ghi dữ liệu bằng ghi nhật ký (bắt đầu từ Form2_2, Form3_2, Module_DonVi và các chỗ giải mã).
24 async void không phải sự kiện → async Task.
Gộp DoiFontRieng vào module chung; dọn 10 mục ở DanhSach_DiemToiUu_NET10.md.
Thêm đo độ phủ test vào CI; chuyển các tệp báo cáo vào docs/.
Xác nhận cách đặt CSDL trên các máy (từng máy hay thư mục chia sẻ). Nếu chia sẻ: cảnh báo và có quy trình một người ghi.
Trung hạn (1–3 tháng): tách tầng nghiệp vụ, KHÔNG đổi dữ liệu
Tạo dự án thư viện PhanMemThiDua2026.Core (net10.0, không tham chiếu WinForms).
Chuyển dần theo từng nghiệp vụ, mỗi lần một form, bắt đầu từ form lớn nhất:
KhoDuLieu (repository) theo bảng: đọc/ghi + giải mã V1–V6 tập trung một chỗ, trả về lớp dữ liệu có kiểu (record) thay DataTable.
DichVu nghiệp vụ: PhanLoai, ThiDua, KhenThuong, BaNhat. Nhận dữ liệu vào, trả kết quả/lỗi ra, không MessageBox.
Form chỉ còn: lấy dữ liệu từ ô nhập → gọi dịch vụ → hiển thị.
Thay biến static phiên làm việc bằng đối tượng PhienLamViec (tài khoản, quyền, khóa) truyền vào dịch vụ. WinForms vẫn giữ một thể hiện duy nhất nên hành vi không đổi.
Viết test cho từng dịch vụ trước khi chuyển (chụp kết quả cũ làm chuẩn, so sánh sau khi chuyển).
Tách hàm > 200 dòng thành các bước có tên.
Dài hạn (3–12 tháng): web nội bộ
Khi Core đã có đủ dịch vụ: dựng ASP.NET Core (Blazor Server hoặc API + giao diện web) dùng lại nguyên Core.
Xác thực theo người dùng trên máy chủ (cookie/Windows Authentication trong mạng cơ quan), phân quyền ở máy chủ, không ở giao diện.
Dữ liệu:
Web nhiều người ghi đồng thời thì SQLite một tệp không phù hợp; nên dùng SQL Server Express hoặc PostgreSQL.
Việc này buộc phải có bước nhập dữ liệu từ CSDL cũ. Đề xuất công cụ chỉ đọc CSDL cũ (dùng lại bộ giải mã V1–V6 trong Core), không sửa tệp gốc; bản WinForms vẫn chạy song song với CSDL cũ. Đây là quyết định của bạn vì khác với nguyên tắc "không chuyển đổi dữ liệu" hiện tại.
Mã hóa trên máy chủ: dùng mã hóa ổ đĩa/CSDL (TDE) + quản lý khóa trên máy chủ, thay cho khóa nằm ở máy người dùng.
Ghi nhật ký tập trung, sao lưu theo lịch trên máy chủ thay cho ServiceBackup trên từng máy.
4. Ưu tiên nếu chỉ làm 3 việc
Ký số + bộ cài (giảm báo nhầm, triển khai sạch).
Tách Core cho một nghiệp vụ lớn nhất (Form2_2 phân loại) kèm test, làm mẫu cho các form còn lại.
Quy ước xử lý lỗi ở đường dữ liệu (bớt "tưởng đã lưu").