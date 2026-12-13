Lý do chính khiến phần mềm diệt virus báo nhầm là exe và DLL chưa ký số. Ngoài 10 mục đã gửi trước, không có điểm nghẽn mới nào đáng kể.

Ký số: ký SHA-256 có dấu thời gian cho mọi tệp chạy: exe chính, DLL, ServiceBackup, ServiceRestore, exe cấp khóa và bộ cài, cùng một tên nhà phát hành.
Chụp màn hình: Module_MenuChuotPhai.cs:366 gọi CopyFromScreen để làm nền kính mờ. Đây là chỗ chụp màn hình duy nhất trong mã. Hàm TaoNenMo trong tệp chỉ chụp cửa sổ của chính phần mềm.
Mã hóa CSDL rồi ghi ra Desktop: giống cách phần mềm tống tiền làm, nên máy bật chống tống tiền của Defender có thể chặn bản chưa ký. Định dạng V1 đến V6 vẫn giữ nguyên.
Thông tin phiên bản: Company ghi tên đơn vị, Description bỏ số điện thoại, ba exe khai giống nhau, thêm manifest asInvoker.
Đóng gói: không nén single-file, dùng bộ cài chuẩn.
.NET 10: 3 chỗ SHA256.Create đổi sang SHA256.HashData, kết quả băm y hệt, và một chỗ rò Font ở Form2_7:101.

Mã không có móc bàn phím, không gọi cmd hay PowerShell, không tự chạy cùng Windows và không tải gì từ mạng. Nếu đã ký mà vẫn bị báo nhầm, bạn gửi mẫu cho Microsoft với vai trò nhà phát triển và cho hãng nào báo nhầm.
Rà soát vòng 6: điểm nghẽn, chỗ chưa lên .NET 10, chỗ dễ bị diệt virus báo nhầm

Nguồn: repo BichKhueK02/PhanMemThiDua2026, commit 07ae48b (master), ngày 13/12/2026. Bỏ qua các mục đã có trong BaoCao_RaSoat_NET10.md, KiemTra_Commit_07ae48b.md, DanhSach_DiemToiUu_NET10.md. Giữ nguyên CSDL cũ, mã hóa V1–V6 và khóa cũ. Chưa build (máy rà không có .NET 10 SDK).

Kết luận nhanh
Điểm nghẽn: không thấy điểm nghẽn mới đáng kể ngoài 10 mục đã gửi ở vòng 5. Các form nạp dữ liệu đồng bộ lúc Load chỉ đọc 1–2 dòng; timer hoạt ảnh 15 ms đều có Stop.
Chưa lên .NET 10: 3 chỗ băm SHA-256 kiểu cũ (mục B).
Diệt virus báo nhầm: nguyên nhân lớn nhất là exe chưa ký số. Trong mã chỉ có 1 chỗ chụp màn hình thật (Module_MenuChuotPhai.cs:366), trái với chính nguyên tắc của tác giả ở Module_GiaoDien_1_5:385–389. Nên sửa trước.
A. Điểm nghẽn / tối ưu nhỏ (mới)
#	Vị trí	Hiện trạng	Đề xuất	Lợi ích / rủi ro
A1	Form2_7_PhanLoai_KiemTraTyLe.cs:101	new Font(...) mỗi lần mở form, Font cũ không Dispose	Dùng 1 Font tĩnh static readonly hoặc helper DoiFontNoiDung (mục 3 vòng 5)	Bớt rò GDI. Rủi ro thấp
A2	Module_HieuNangGiaoDien.cs:730 (Module_DonBoNhoRanh)	Ép GC.Collect(2, Forced) khi rảnh	Giữ nguyên. Có thể thêm System.GC.ConserveMemory (mục C6) để heap ít phình, đỡ phải ép GC	Tùy chọn. Đo RAM trước/sau
A3	Module_TrangThaiHeThong.cs:985	Timer 1 s + vòng đọc RAM nền khi mở "Trung tâm giám sát"	Đã có hủy khi đóng; không cần đổi	—
B. Chưa dùng API .NET mới (kết quả giữ y hệt)

Thay nguyên khối băm, chuỗi trả về không đổi nên không ảnh hưởng dữ liệu cũ:

csharp
// Module_GiaoDien_1_6_HeThong_TrangChu.cs:1479 (thay khối using SHA256 + StringBuilder)
return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(rawData)));

// Module_TrangThaiHeThong.cs:175 (giữ "SYS-" + 16 ký tự hoa đầu)
return "SYS-" + Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(rawSysInfo)), 0, 8);

// Module_HuongDanSuDung.cs:238 (bỏ dòng using var sha)
return Convert.ToHexString(SHA256.HashData(fs));

Lợi ích: không cấp phát đối tượng SHA256, ít rác. Rủi ro: không (cùng thuật toán, cùng định dạng chữ).

C. Chỗ dễ bị phần mềm diệt virus báo nhầm

Xếp theo mức ảnh hưởng. Chỉ đề xuất cách hợp lệ; không làm rối mã, không né phát hiện.

C1. Exe và DLL chưa ký số (ảnh hưởng LỚN NHẤT)
Hiện trạng: csproj không có thiết lập ký; exe mới, ít người tải nên không có "uy tín" với Defender/SmartScreen. Các bộ máy học (detection dạng Wacatac, Sabsik, !ml) hay bắt nhầm exe .NET chưa ký.
Đề xuất:
Mua chứng thư Code Signing (OV hoặc EV) đứng tên đơn vị/cơ quan.
Ký mọi tệp chạy: PhanMemThiDua2026.exe và .dll, ServiceBackup.exe, ServiceRestore.exe, exe cấp khóa, PdfiumViewer.dll, bộ cài.
Ký SHA-256 kèm dấu thời gian RFC 3161, ví dụ: signtool sign /fd SHA256 /tr <máy chủ timestamp của nhà cấp> /td SHA256 /a <tệp>
Có dấu thời gian thì chữ ký vẫn hợp lệ sau khi chứng thư hết hạn.
Giữ cùng một tên nhà phát hành qua mọi phiên bản để uy tín cộng dồn.
Ghi chú: Module_KiemTraChuKy đã kiểm chữ ký tệp đi kèm; khi có chứng thư thật thì kiểm luôn đúng tên nhà phát hành.
C2. Chụp màn hình ở menu chuột phải (Module_MenuChuotPhai.cs:366)
Hiện trạng: g.CopyFromScreen(...) chụp vùng màn hình sau menu để làm nền kính mờ. Chụp màn hình là hành vi phần mềm gián điệp hay bị soi. Khung chính (Module_GiaoDien_1_5:390 ChupTuCuaSo) đã cố ý tránh việc này; menu thì chưa.
Đề xuất: chụp từ bề mặt của chính form chủ bằng LopTruotMenu.ChupTuCuaSo có sẵn, không chụp màn hình. Menu tràn ra ngoài form thì dùng nền đặc (đúng như nhánh lỗi hiện tại).
Phương thức thay thế (thay nguyên TaoNenMo, thêm LayFormChu; tên biến giữ nguyên):
csharp
        // Chụp phần form chủ ngay phía sau menu (từ bề mặt của CHÍNH form, không chụp màn hình) -> thu nhỏ rồi phóng lại (làm mờ) -> phủ màu chủ đề.
        // Menu tràn ra ngoài vùng client của form hoặc không có form chủ -> giữ nền đặc như khi chụp lỗi.
        private static void TaoNenMo(ToolStripDropDown dd, MenuTheme theme)
        {
            var tt = LayTrangThai(dd);
            GiaiPhongNen(tt);
            int w = dd.Width, h = dd.Height;
            if (w < 8 || h < 8) return;
            Form? chu = LayFormChu(dd);
            if (chu == null || chu.IsDisposed || !chu.IsHandleCreated) return;
            Bitmap? nen = null, nho = null;
            try
            {
                // 32bppRgb: GDI BitBlt ghi đủ điểm ảnh đục, không lo kênh alpha = 0
                nen = new Bitmap(w, h, PixelFormat.Format32bppRgb);
                bool daChup;
                using (var g = Graphics.FromImage(nen))
                {
                    IntPtr hdc = g.GetHdc();
                    try { daChup = LopTruotMenu.ChupTuCuaSo(hdc, chu, new Rectangle(dd.Left, dd.Top, w, h)); }
                    finally { g.ReleaseHdc(hdc); }
                }
                if (!daChup) return;                               // finally sẽ hủy nen
                int nw = Math.Max(1, w / HeSoLamMo), nh = Math.Max(1, h / HeSoLamMo);
                nho = new Bitmap(nw, nh, PixelFormat.Format32bppPArgb);
                using (var g = Graphics.FromImage(nho))
                {
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                    g.DrawImage(nen, new Rectangle(0, 0, nw, nh), 0, 0, w, h, GraphicsUnit.Pixel);
                }
                using (var g = Graphics.FromImage(nen))
                using (var ia = new ImageAttributes())
                {
                    ia.SetWrapMode(WrapMode.TileFlipXY);          // tránh viền sáng/tối ở mép khi phóng lại
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                    g.DrawImage(nho, new Rectangle(0, 0, w, h), 0, 0, nw, nh, GraphicsUnit.Pixel, ia);
                    using var phuMau = new SolidBrush(Color.FromArgb(theme.DoMo, theme.Back));
                    g.FillRectangle(phuMau, 0, 0, w, h);
                }
                tt.Nen = nen;
                nen = null;                                        // quyền sở hữu đã chuyển cho TrangThai
                dd.Invalidate();
            }
            catch
            {
                // Không chụp được -> renderer tự dùng nền đặc, menu vẫn dùng bình thường
            }
            finally
            {
                nho?.Dispose();
                nen?.Dispose();
            }
        }

        // Form đang chứa menu: ContextMenuStrip -> form của SourceControl; menu con -> lần lên menu gốc
        private static Form? LayFormChu(ToolStripDropDown dd)
        {
            if (dd is ContextMenuStrip cms && cms.SourceControl?.FindForm() is Form f1) return f1;
            ToolStrip? goc = dd.OwnerItem?.Owner;
            while (goc is ToolStripDropDown con && con.OwnerItem?.Owner is ToolStrip cha) goc = cha;
            if (goc is ContextMenuStrip cms2 && cms2.SourceControl?.FindForm() is Form f2) return f2;
            return goc?.FindForm() ?? Form.ActiveForm;
        }
Cần thử: menu chuột phải trên lưới, menu con, menu sát mép form, Win10 và Win11, chủ đề kính. Vì DWM giữ bề mặt riêng từng cửa sổ, sau này có thể bỏ bước đặt Opacity = 0 ở HieuUng_Opening; chưa đổi để giữ nguyên luồng.
C3. Mã hóa tệp CSDL + đổi thuộc tính tệp (giống hành vi mã độc tống tiền)
Hiện trạng:
Mã hóa AES tệp .db, ghi tệp tạm rồi thay, chép giữ thuộc tính (Module_KhoiTaoCSDL.cs:237).
Gán Hidden+System cho icon và desktop.ini, đặt ReadOnly cho thư mục (Module_HeThong.cs:147, 159, 275).
Tạo/quét thư mục gói trên Desktop (Module_ChuyenGiaoDuLieu.cs:170, 701, 977).
Rủi ro: Defender bật "Controlled folder access" (bảo vệ chống tống tiền) sẽ chặn ghi vào Desktop/Documents với app chưa ký, chưa có uy tín.
Đề xuất (không đổi định dạng mã hóa):
Ký số (C1) là điều kiện cần.
Giữ CSDL trong thư mục cài đặt hoặc %LocalAppData%, không đặt mặc định trên Desktop/Documents.
Nếu cơ quan bật Controlled folder access: quản trị viên thêm exe vào danh sách ứng dụng được phép (GPO/Intune).
desktop.ini Hidden+System là cách chuẩn của Windows; giữ nguyên. Tệp icon chỉ cần Hidden, có thể bỏ cờ System (rủi ro thấp).
C4. Chạy tiến trình con và chuyển khóa qua stdin
Hiện trạng: Module_CapKhoaDichVu.cs:114 chạy ServiceBackup/ServiceRestore, ghi khóa vào stdin. Form_CapKhoa.cs:157 chạy exe cấp khóa. Module_KhoiDongLai.cs:47 tự khởi động lại. Module_GiaoDien_7_4:1221 chạy LibreOffice ẩn cửa sổ; :1180, 1188, 1238 Kill(true) đúng PID tự mở.
Đánh giá: cách làm đúng (không cmd/powershell, không quyền admin). Rủi ro báo nhầm đến từ việc exe con chưa ký.
Đề xuất: ký cả exe con cùng nhà phát hành (C1). Không cần sửa mã.
C5. Thông tin phiên bản (VersionInfo) và manifest
Hiện trạng (csproj:8–31): có Version/FileVersion/Product/AssemblyTitle. Company và Authors là tên cá nhân, Description chứa số điện thoại. Không có app.manifest riêng (dùng manifest mặc định asInvoker).
Đề xuất:
Company = tên đơn vị (khớp tên trên chứng thư ký số); Product giống nhau ở 3 exe.
Description chỉ mô tả phần mềm; đưa liên hệ vào form "Phiên bản và liên hệ". Số điện thoại trong VersionInfo không làm tăng độ tin cậy với phần mềm diệt virus.
ServiceBackup/ServiceRestore/exe cấp khóa: đủ Version, Company, Product, Copyright như exe chính.
Thêm app.manifest ghi rõ asInvoker, supportedOS Win10/11; không xin quyền admin.
C6. Cách đóng gói khi phát hành
Không dùng EnableCompressionInSingleFile hoặc công cụ nén/đóng gói exe (UPX...): exe tự giải nén hay bị bắt nhầm.
ReadyToRun (mục 1 vòng 5) không gây báo nhầm.
Dùng bộ cài chuẩn (Inno Setup, WiX hoặc MSIX), ký cả bộ cài, cài vào Program Files hoặc thư mục người dùng, có gỡ cài đặt chuẩn.
Tùy chọn giảm RAM: thêm vào csproj <ItemGroup><RuntimeHostConfigurationOption Include="System.GC.ConserveMemory" Value="5" /></ItemGroup> (đo trước/sau).
C7. Thư viện gốc pdfium.dll
PdfiumViewer nạp pdfium.dll bằng LoadLibrary (ThuVien/PdfiumViewer/NativeMethods.cs:21).
Đề xuất: lấy pdfium.dll từ bản phát hành chính thức, giữ đúng tệp, và ký nếu được phép theo giấy phép. Không tải DLL lúc chạy (hiện không tải, đúng).
C8. Mức thấp, giữ nguyên
Đọc Registry chỉ đọc (Module_TrangThaiHeThong:255, Module_HuongDanSuDung:391): bình thường.
Debugger.IsAttached chỉ để bỏ qua kiểm tra khi chạy trong môi trường dev (Module_ManifestCSDL:210, Module_LoiTatDesktop:200): bình thường.
Băm tên máy/người dùng (TrangChu:1470, TrangThaiHeThong:166, Module_MaMay:31): bình thường, không gửi đi đâu.
IMessageFilter theo dõi phím/chuột trong chính tiến trình (Module_HieuNangGiaoDien): không phải móc bàn phím hệ thống.
Tên biến/hàm khó hiểu (ToiYeuMeoCam1, HoaVanNoTrenDuongRaChienDich256v1...) và chuỗi base64 nhúng: ảnh hưởng nhỏ. Không đổi tên khóa/hàm mã hóa vì liên quan tương thích V1–V6.
Đã kiểm, KHÔNG có: móc bàn phím, đọc/ghi bộ nhớ tiến trình khác, cmd/powershell/schtasks, khóa Run, Assembly.Load, tải mã từ mạng, HttpClient/socket, WMI, SetWindowDisplayAffinity, PrintWindow.
D. Khi vẫn bị báo nhầm sau khi ký
Gửi mẫu cho Microsoft: trang "Submit a file for malware analysis", chọn vai trò "Software developer", ghi rõ tên detection: https://www.microsoft.com/wdsi/filesubmission Hướng dẫn cho nhà phát triển: https://learn.microsoft.com/defender-xdr/developer-faq
Kiểm tra trên VirusTotal, gửi báo nhầm riêng cho hãng nào bắt (Kaspersky, BKAV, ESET...) qua trang báo nhầm của từng hãng.
Gửi lại mỗi khi phát hành bản mới (mỗi bản là tệp mới, uy tín tính lại theo chữ ký).
Trong cơ quan: quản trị viên có thể đưa chứng thư nhà phát hành vào danh sách cho phép (Defender/GPO).
Thứ tự làm đề xuất
C1 ký số toàn bộ tệp chạy + bộ cài (tác dụng lớn nhất).
C2 bỏ CopyFromScreen ở menu.
C5 hoàn thiện VersionInfo + manifest.
B ba chỗ băm SHA-256, A1 Font.
C6 đóng gói không nén, bộ cài chuẩn; D gửi mẫu báo nhầm.