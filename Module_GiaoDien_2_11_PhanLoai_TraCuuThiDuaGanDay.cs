// TÓM TẮT MODULE Module_GiaoDien_2_11_PhanLoai_TraCuuThiDuaGanDay (tự sinh bằng công cụ quét Roslyn E:\25. TomTatModule, không sửa tay, chạy lại công cụ để cập nhật)
// Khai báo: Module_GiaoDien_2_11_PhanLoai_TraCuuThiDuaGanDay (static class), Module_TraCuuGanDay (partial static class)
// Được dùng ở 1 tệp: 1 form.
//    Các form gọi: Form2_11_PhanLoai_TraCuuThiDuaGanDay
//
// 1. Hàm ApDung được gọi ở 1 tệp:
//    - Form2_11_PhanLoai_TraCuuThiDuaGanDay, trong hàm: khởi tạo
//
// 2. Lớp BangHienThi được dùng ở 1 tệp:
//    - Form2_11_PhanLoai_TraCuuThiDuaGanDay, trong hàm: DoLenLuoi, HienKetQua, _dangHien
//
// 3. Thuộc tính BangHienThi.Cot được dùng ở 1 tệp:
//    - Form2_11_PhanLoai_TraCuuThiDuaGanDay, trong hàm: DoLenLuoi
//
// 4. Thuộc tính BangHienThi.Dong được dùng ở 1 tệp:
//    - Form2_11_PhanLoai_TraCuuThiDuaGanDay, trong hàm: DoLenLuoi
//
// 5. Thuộc tính BangHienThi.LyDo được dùng ở 1 tệp:
//    - Form2_11_PhanLoai_TraCuuThiDuaGanDay, trong hàm: DoLenLuoi
//
// 6. Thuộc tính DongThiDua.ThiDua được dùng ở 1 tệp:
//    - Form2_11_PhanLoai_TraCuuThiDuaGanDay, trong hàm: HienKetQua
//
// 7. Thuộc tính DongThiDua.XepLoaiCanBo được dùng ở 1 tệp:
//    - Form2_11_PhanLoai_TraCuuThiDuaGanDay, trong hàm: HienKetQua
//
// 8. Thuộc tính DongThiDua.XepLoaiDangVien được dùng ở 1 tệp:
//    - Form2_11_PhanLoai_TraCuuThiDuaGanDay, trong hàm: HienKetQua
//
// 9. Lớp KetQua được dùng ở 1 tệp:
//    - Form2_11_PhanLoai_TraCuuThiDuaGanDay, trong hàm: HienKetQua, TraCuuAsync, _ketQua
//
// 10. Hàm Module_TraCuuGanDay.BangKhenThuong được gọi ở 1 tệp:
//    - Form2_11_PhanLoai_TraCuuThiDuaGanDay, trong hàm: HienKetQua
//
// 11. Hàm Module_TraCuuGanDay.BangTheoNam được gọi ở 1 tệp:
//    - Form2_11_PhanLoai_TraCuuThiDuaGanDay, trong hàm: HienKetQua
//
// 12. Hàm Module_TraCuuGanDay.ChonNamKhenThuong được gọi ở 1 tệp:
//    - Form2_11_PhanLoai_TraCuuThiDuaGanDay, trong hàm: HienKetQua
//
// 13. Hàm Module_TraCuuGanDay.ChonNamThiDua được gọi ở 1 tệp:
//    - Form2_11_PhanLoai_TraCuuThiDuaGanDay, trong hàm: HienKetQua
//
// 14. Hàm Module_TraCuuGanDay.TraCuuAsync được gọi ở 1 tệp:
//    - Form2_11_PhanLoai_TraCuuThiDuaGanDay, trong hàm: TraCuuAsync
//
// 15. Hàm Module_TraCuuGanDay.XuatExcel được gọi ở 1 tệp:
//    - Form2_11_PhanLoai_TraCuuThiDuaGanDay, trong hàm: kryptonButton_XuatData_Click
// HẾT TÓM TẮT MODULE Module_GiaoDien_2_11_PhanLoai_TraCuuThiDuaGanDay
///Phiên bản 2
//using System.Diagnostics;
//using Color = System.Drawing.Color;
//using Font = System.Drawing.Font;
//using ClosedXML.Excel;
//using Microsoft.Data.Sqlite;
//using System.Collections.Concurrent;
//using System.Globalization;
//using System.Text.RegularExpressions;
//namespace PhanMemThiDua2026
//{
//    // =====================================================================================
//    //  GIAO DIỆN "KIỂU TRANG WEB" CHO Form2_11_PhanLoai_TraCuuThiDuaGanDay — CHỈ TRÌNH BÀY, KHÔNG CÓ LOGIC NGHIỆP VỤ
//    //  Cùng ngôn ngữ thiết kế với Form3_4_ThiDua_CaNhanNamCu / Form6_7_CaiDat_LichXet: combo bo tròn, bảng tiêu đề tím nhạt, nút theme tím.
//    //  Bố cục, thẻ bo góc, cỡ chữ nhãn, màu nền: khai báo trong Designer của Form2_11_PhanLoai_TraCuuThiDuaGanDay - ở đây chỉ còn phần Designer không làm được.
//    //  - Dùng lại TheBoGocF4 và OComboWebF4 trong Module_GiaoDien_1_6_HeThong_TrangChu.cs (file đó phải còn trong project).
//    //  - Dùng trong Form2_11_PhanLoai_TraCuuThiDuaGanDay: constructor, sau InitializeComponent:   Module_GiaoDien_2_11_PhanLoai_TraCuuThiDuaGanDay.ApDung(this);
//    // =====================================================================================
//    internal static class Module_GiaoDien_2_11_PhanLoai_TraCuuThiDuaGanDay
//    {
//        private static readonly int CotCuoiKhenThuong = Module_TraCuuGanDay.CotKhenThuong.Length - 1;
//        private static readonly Color MauTieuDeBang = Color.FromArgb(238, 232, 255);
//        private static readonly Color MauChuTieuDeBang = Color.FromArgb(91, 33, 182);
//        private static readonly Color MauKeBang = Color.FromArgb(235, 238, 243);
//        private static readonly Color MauChuBang = Color.FromArgb(51, 65, 85);
//        private static readonly Color MauChonDong = Color.FromArgb(239, 246, 255);
//        private static readonly Color MauChuChon = Color.FromArgb(29, 78, 216);
//        private static readonly Font FontNut = new Font(Module_HeThong.TenFontHeThongDam, 9F, FontStyle.Regular, GraphicsUnit.Point);
//        private static readonly Font FontBang = new Font(Module_HeThong.TenFontHeThong, 9.5F, FontStyle.Regular, GraphicsUnit.Point);
//        private static readonly Font FontTieuDeBang = new Font(Module_HeThong.TenFontHeThongDam, 9F, FontStyle.Regular, GraphicsUnit.Point);

//        public static void ApDung(Form f)
//        {
//            f.SuspendLayout();
//            try
//            {
//                foreach (var luoi in TatCa<DataGridView>(f)) An(() => DinhLuoi(luoi), "Luoi");
//                An(() => DinhDieuKhien(f), "DieuKhien");
//            }
//            finally
//            {
//                f.ResumeLayout(true);
//            }
//        }

//        private static void An(Action viec, string ten)
//        {
//            try { viec(); }
//            catch (Exception ex) { Debug.WriteLine($"[Module_GiaoDien_2_11_PhanLoai_TraCuuThiDuaGanDay.{ten}] {ex.Message}"); }
//        }

//        private static IEnumerable<T> TatCa<T>(Control goc) where T : Control
//            => goc.Controls.Cast<Control>().SelectMany(c => c is T t ? new[] { t } : TatCa<T>(c));

//        private static T? Tim<T>(Control goc, string ten) where T : Control
//            => goc.Controls.Find(ten, true).OfType<T>().FirstOrDefault();

//        private static int Px(Control c, int v) => (int)Math.Round(v * c.DeviceDpi / 96.0);

//        private static void DinhLuoi(DataGridView luoi)
//        {
//            luoi.BackgroundColor = Color.White;
//            luoi.Font = FontBang;
//            luoi.GridColor = MauKeBang;
//            luoi.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
//            luoi.MultiSelect = false;
//            luoi.EnableHeadersVisualStyles = false;
//            var h = luoi.ColumnHeadersDefaultCellStyle;
//            h.BackColor = MauTieuDeBang;
//            h.ForeColor = MauChuTieuDeBang;
//            h.SelectionBackColor = MauTieuDeBang;
//            h.SelectionForeColor = MauChuTieuDeBang;
//            h.Font = FontTieuDeBang;
//            h.WrapMode = DataGridViewTriState.True;
//            // Bảng khen thưởng (tiêu đề dài): cao theo số dòng chữ, màn hình hẹp không bị cắt. Bảng 1 dòng: cao cố định
//            // (chỉ tính lại khi thêm cột / đổi cỡ - chế độ AutoSize của lưới tính lại liên tục, mở trang chậm gấp đôi)
//            if (luoi.Name == "kryptonDataGridView_KhenThuong")
//            {
//                void CaoTheoChu() => An(() => { if (luoi.ColumnCount > 0) luoi.AutoResizeColumnHeadersHeight(); }, "CaoTieuDe");
//                luoi.ColumnAdded += (_, e) => { if (e.Column.Index == CotCuoiKhenThuong) CaoTheoChu(); };
//                luoi.SizeChanged += (_, _) => CaoTheoChu();
//            }
//            else luoi.ColumnHeadersHeight = Px(luoi, 30);
//            luoi.DefaultCellStyle.ForeColor = MauChuBang;
//            luoi.DefaultCellStyle.SelectionBackColor = MauChonDong;
//            luoi.DefaultCellStyle.SelectionForeColor = MauChuChon;
//            if (luoi is not Krypton.Toolkit.KryptonDataGridView k) return;
//            k.GridStyles.Style = Krypton.Toolkit.DataGridViewStyle.List;
//            k.StateCommon.Background.Color1 = Color.White;
//            k.StateCommon.HeaderColumn.Content.Color1 = MauChuTieuDeBang;
//            k.StateCommon.HeaderColumn.Content.Font = FontTieuDeBang;
//            k.StateCommon.HeaderColumn.Content.MultiLine = Krypton.Toolkit.InheritBool.True;
//            k.StateCommon.HeaderColumn.Content.TextH = Krypton.Toolkit.PaletteRelativeAlign.Center;
//            k.StateCommon.DataCell.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.All;
//            k.StateCommon.DataCell.Border.Color1 = MauKeBang;
//            k.StateCommon.DataCell.Border.Width = 1;
//            k.StateCommon.DataCell.Content.Color1 = MauChuBang;
//            k.StateSelected.DataCell.Back.Color1 = MauChonDong;
//            k.StateSelected.DataCell.Back.Color2 = MauChonDong;
//            k.StateSelected.DataCell.Content.Color1 = MauChuChon;
//            foreach (var (nen, vien) in new[]
//                     {
//                         (k.StateCommon.HeaderColumn.Back, k.StateCommon.HeaderColumn.Border),
//                         (k.StateTracking.HeaderColumn.Back, k.StateTracking.HeaderColumn.Border),
//                         (k.StatePressed.HeaderColumn.Back, k.StatePressed.HeaderColumn.Border)
//                     })
//            {
//                nen.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
//                nen.Color1 = MauTieuDeBang; nen.Color2 = MauTieuDeBang;
//                vien.Color1 = MauTieuDeBang; vien.Color2 = MauTieuDeBang;
//            }
//        }

//        private static void DinhDieuKhien(Form f)
//        {
//            var cacNut = TatCa<Krypton.Toolkit.KryptonButton>(f).ToArray();
//            foreach (var nut in cacNut) DinhNut(nut);
//            var combo = Tim<ComboBox>(f, "comboBox_ThoiGianLoc");
//            if (combo == null || cacNut.Length == 0) return;
//            // ComboBox không đặt thẳng Height được: chỉnh ItemHeight cho cao ĐÚNG BẰNG nút (nút lấp đầy dòng của bảng bố cục)
//            var mau = cacNut[0];
//            void CaoBangNut(object? s, EventArgs e)
//            {
//                int lech = mau.Height - combo.Height;
//                if (lech != 0) combo.ItemHeight = Math.Max(15, combo.ItemHeight + lech);
//            }
//            mau.SizeChanged += CaoBangNut;
//            f.Load += CaoBangNut;   // sau khi mọi co giãn theo DPI đã xong
//            OComboWebF4.Gan(combo);
//        }

//        private static void DinhNut(Krypton.Toolkit.KryptonButton nut)
//        {
//            Color nen = Color.FromArgb(237, 233, 254), re = Color.FromArgb(221, 214, 254),
//                  nhanXuong = Color.FromArgb(196, 181, 253), chu = Color.FromArgb(109, 40, 217);
//            nut.StateCommon.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
//            nut.StateCommon.Border.Rounding = 8F;
//            nut.StateCommon.Border.Width = 1;
//            nut.StateCommon.Content.ShortText.Font = FontNut;
//            foreach (var (trangThai, mau) in new[] { (nut.StateNormal, nen), (nut.StateTracking, re), (nut.StatePressed, nhanXuong) })
//            {
//                trangThai.Back.Color1 = mau; trangThai.Back.Color2 = mau;
//                trangThai.Border.Color1 = nhanXuong; trangThai.Border.Color2 = nhanXuong;
//                trangThai.Content.ShortText.Color1 = chu;
//            }
//            foreach (var ghiDe in new[] { nut.OverrideFocus, nut.OverrideDefault })
//            {
//                ghiDe.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
//                ghiDe.Back.Color1 = nen; ghiDe.Back.Color2 = nen;
//                ghiDe.Border.Color1 = nhanXuong; ghiDe.Border.Color2 = nhanXuong;
//                ghiDe.Content.ShortText.Color1 = chu;
//            }
//            nut.Cursor = Cursors.Hand;
//        }
//    }
//}

//// ════════════════════ Phần gộp từ Module_TraCuuGanDay.cs (2026-12-09) ════════════════════
//namespace PhanMemThiDua2026
//{
//    // =====================================================================================
//    //  TRA CỨU THI ĐUA - KHEN THƯỞNG GẦN ĐÂY CỦA 1 CBCS (theo Số hiệu) — dùng cho Form2_11_PhanLoai_TraCuuThiDuaGanDay
//    //  Nguồn: Database\LuuTruThiDua_LichSu\ThiDua_CBCS_Nam<năm>.db và KhenThuong_CBCS_Nam<năm>.db. CHỈ ĐỌC.
//    //
//    //  QUY TẮC NĂM
//    //   - Thi đua / xếp loại cán bộ / xếp loại đảng viên: các cột *_Nam_Cu trong tệp ThiDua năm N là kết quả của năm N-1.
//    //     => muốn xem năm Y thì đọc tệp ThiDua năm Y+1.
//    //   - Khen thưởng: tệp KhenThuong năm Y là của năm Y.
//    //
//    //  HIỆU NĂNG
//    //   Cột SoHieu được mã hóa với nonce ngẫu nhiên => cùng 1 Số hiệu cho ra chuỗi mã khác nhau, nên WHERE SoHieu = ... và
//    //   chỉ mục SQLite không dùng được. Thay vào đó mỗi tệp chỉ quét + giải mã 1 lần để lập chỉ mục TRONG RAM
//    //   (Số hiệu -> rowid), các tệp chạy song song; lần tra sau chỉ đọc đúng rowid. Tệp đổi (giờ sửa / kích thước) => lập lại.
//    // =====================================================================================
//    internal static partial class Module_TraCuuGanDay
//    {
//        public const string KHONG_TIM_THAY = "Không tìm thấy";

//        internal enum TrangThaiTep { CoDuLieu, KhongCoSoHieu, LoiDoc }

//        internal sealed record DongThiDua(string ThiDua, string XepLoaiCanBo, string XepLoaiDangVien);

//        internal sealed record DongKhen(string DonVi, string HinhThuc, string QuyetDinh, string NgayCapQuyetDinh, string VeViec,
//            string TienThuong, string NgayCapPhat, string CanBoCapPhat, string GhiChu);

//        /// <summary>Kết quả đọc 1 tệp năm cũ cho 1 Số hiệu.</summary>
//        internal sealed record TepNam<T>(string TenTep, TrangThaiTep TrangThai, IReadOnlyList<T> Dong, string? Loi = null);

//        /// <summary>Khóa = năm ghi trên TÊN TỆP.</summary>
//        internal sealed class KetQua
//        {
//            public SortedDictionary<int, TepNam<DongThiDua>> ThiDua { get; } = new();
//            public SortedDictionary<int, TepNam<DongKhen>> KhenThuong { get; } = new();
//            public int SoTep => ThiDua.Count + KhenThuong.Count;
//        }

//        /// <summary>Bảng đã sẵn sàng để đổ lên lưới và xuất Excel (một nguồn dùng cho cả hai).</summary>
//        internal sealed class BangHienThi
//        {
//            public BangHienThi(string[] cot) => Cot = cot;
//            public string[] Cot { get; }
//            public List<string[]> Dong { get; } = new();
//            /// <summary>Song song với Dong: lý do của ô "Không tìm thấy" (hiện khi rê chuột); null = ô có dữ liệu.</summary>
//            public List<string?[]> LyDo { get; } = new();
//        }

//        // ===================== 1. TRA CỨU =====================
//        [GeneratedRegex(@"^(ThiDua|KhenThuong)_CBCS_Nam(\d{4})\.db$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
//        private static partial Regex _tenTep { get; }

//        public static Task<KetQua> TraCuuAsync(string thuMuc, string soHieu, CancellationToken ct = default) =>
//            Task.Run(() => TraCuu(thuMuc, soHieu, ct), ct);

//        private static KetQua TraCuu(string thuMuc, string soHieu, CancellationToken ct)
//        {
//            var ketQua = new KetQua();
//            soHieu = (soHieu ?? "").Trim();
//            if (soHieu.Length == 0 || !Directory.Exists(thuMuc)) return ketQua;
//            var cacTep = Directory.EnumerateFiles(thuMuc, "*_CBCS_Nam*.db")
//                .Select(duongDan => (DuongDan: duongDan, Khop: _tenTep.Match(Path.GetFileName(duongDan))))
//                .Where(t => t.Khop.Success)
//                .Select(t => (t.DuongDan,
//                              LaThiDua: t.Khop.Groups[1].Value.Equals("ThiDua", StringComparison.OrdinalIgnoreCase),
//                              Nam: int.Parse(t.Khop.Groups[2].Value, CultureInfo.InvariantCulture)))
//                .ToList();
//            var khoa = new object();
//            var tuyChon = new ParallelOptions
//            {
//                CancellationToken = ct,
//                MaxDegreeOfParallelism = Math.Clamp(Environment.ProcessorCount, 1, 4)
//            };
//            Parallel.ForEach(cacTep, tuyChon, tep =>
//            {
//                if (tep.LaThiDua)
//                {
//                    var doc = DocTep(tep.DuongDan, Module_CheDoDoiTuong.ThiDuaThang(CheDoDoiTuong.CBCS), soHieu,
//                        new[] { "KQ_ThiDua_Nam_Cu", "KQ_XepLoaiCB_Nam_Cu", "KQ_XepLoaiDangVien_Nam_Cu" },
//                        o => new DongThiDua(o[0], o[1], o[2]), ct);
//                    lock (khoa) ketQua.ThiDua[tep.Nam] = doc;
//                }
//                else
//                {
//                    var doc = DocTep(tep.DuongDan, Module_CheDoDoiTuong.GiayKhen(CheDoDoiTuong.CBCS), soHieu,
//                        new[] { "DonVi", "HinhThuc_Khen", "QuyetDinh_Khen", "NgayCapQD_Khen", "VeViec_Khen",
//                                "TienThuong", "NgayCapPhat", "CanBoCapPhat", "GhiChu_Khen" },
//                        o => new DongKhen(o[0], o[1], o[2], o[3], o[4], o[5], o[6], o[7], o[8]), ct);
//                    lock (khoa) ketQua.KhenThuong[tep.Nam] = doc;
//                }
//            });
//            return ketQua;
//        }

//        /// <summary>Đọc các dòng của đúng Số hiệu trong 1 tệp. Tệp lỗi => trạng thái LoiDoc, không làm hỏng cả lượt tra.</summary>
//        private static TepNam<T> DocTep<T>(string duongDan, string tenBang, string soHieu, string[] cacCot,
//            Func<string[], T> taoDong, CancellationToken ct)
//        {
//            string tenTep = Path.GetFileName(duongDan);
//            try
//            {
//                string moc = MocThayDoi(duongDan);   // lấy TRƯỚC khi đọc: tệp đổi giữa chừng thì lần sau lập lại chỉ mục
//                // pooling: false => đóng xong là nhả tệp (không cản việc xóa / lưu lại tệp năm cũ)
//                using var cn = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(duongDan, chiDoc: true, pooling: false, thoiGianCho: 10));
//                cn.Open();
//                string bang = Module_TenCotKhongDau.TenBangCoTrongTep(cn, tenBang);   // tệp bản trước còn tên bảng cũ
//                var cotCo = DocTenCot(cn, bang);
//                if (!cotCo.Contains("SoHieu")) return new TepNam<T>(tenTep, TrangThaiTep.KhongCoSoHieu, Array.Empty<T>());
//                var chiMuc = LayChiMuc(cn, duongDan, bang, moc, ct);
//                var cacDong = chiMuc.Tim(soHieu);
//                if (cacDong.Count == 0)
//                    return new TepNam<T>(tenTep, TrangThaiTep.KhongCoSoHieu, Array.Empty<T>());
//                // Tệp bản trước có thể thiếu cột => thay bằng chuỗi rỗng, giữ đúng thứ tự
//                string chon = string.Join(", ", cacCot.Select(c => cotCo.Contains(c) ? $"[{c}]" : "''"));
//                using var cmd = cn.CreateCommand();
//                cmd.CommandText = $"SELECT {chon} FROM [{bang}] WHERE rowid IN ({string.Join(",", cacDong)}) ORDER BY rowid";
//                using var rd = cmd.ExecuteReader();
//                var ketQua = new List<T>(cacDong.Count);
//                var o = new string[cacCot.Length];
//                while (rd.Read())
//                {
//                    for (int i = 0; i < o.Length; i++) o[i] = rd.IsDBNull(i) ? "" : GiaiMaO(rd.GetValue(i));
//                    ketQua.Add(taoDong(o));
//                }
//                return new TepNam<T>(tenTep, TrangThaiTep.CoDuLieu, ketQua);
//            }
//            catch (Exception ex) when (ex is not OperationCanceledException)
//            {
//                Debug.WriteLine($"[TraCuuGanDay] {tenTep}: {ex.Message}");
//                return new TepNam<T>(tenTep, TrangThaiTep.LoiDoc, Array.Empty<T>(), ex.Message);
//            }
//        }

//        private static HashSet<string> DocTenCot(SqliteConnection cn, string bang)
//        {
//            var kq = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
//            using var cmd = cn.CreateCommand();
//            cmd.CommandText = "SELECT name FROM pragma_table_info($b)";
//            cmd.Parameters.AddWithValue("$b", bang);
//            using var rd = cmd.ExecuteReader();
//            while (rd.Read()) kq.Add(rd.GetString(0));
//            return kq;
//        }

//        // ===================== 2. CHỈ MỤC SỐ HIỆU TRONG RAM =====================
//        /// <summary>
//        /// Gọn RAM: 2 mảng song song đã sắp xếp (mỗi dòng 16 byte) + tìm nhị phân, thay cho từ điển + danh sách rowid.
//        /// Số hiệu lặp lại giữa các tệp năm dùng chung 1 chuỗi.
//        /// </summary>
//        private sealed class ChiMuc
//        {
//            private readonly string[] _soHieu;
//            private readonly long[] _rowId;

//            public ChiMuc(string moc, List<(string SoHieu, long RowId)> cacDong)
//            {
//                Moc = moc;
//                cacDong.Sort((a, b) =>
//                {
//                    int soSanh = StringComparer.OrdinalIgnoreCase.Compare(a.SoHieu, b.SoHieu);
//                    return soSanh != 0 ? soSanh : a.RowId.CompareTo(b.RowId);
//                });
//                _soHieu = new string[cacDong.Count];
//                _rowId = new long[cacDong.Count];
//                for (int i = 0; i < cacDong.Count; i++) (_soHieu[i], _rowId[i]) = cacDong[i];
//            }

//            public string Moc { get; }

//            /// <summary>Mọi rowid của Số hiệu (không phân biệt hoa thường); không có => đoạn rỗng.</summary>
//            public ArraySegment<long> Tim(string soHieu)
//            {
//                int viTri = Array.BinarySearch(_soHieu, soHieu, StringComparer.OrdinalIgnoreCase);
//                if (viTri < 0) return ArraySegment<long>.Empty;
//                int dau = viTri, cuoi = viTri + 1;
//                while (dau > 0 && string.Equals(_soHieu[dau - 1], soHieu, StringComparison.OrdinalIgnoreCase)) dau--;
//                while (cuoi < _soHieu.Length && string.Equals(_soHieu[cuoi], soHieu, StringComparison.OrdinalIgnoreCase)) cuoi++;
//                return new ArraySegment<long>(_rowId, dau, cuoi - dau);
//            }
//        }

//        private static readonly ConcurrentDictionary<string, ChiMuc> _chiMuc = new(StringComparer.OrdinalIgnoreCase);
//        private static readonly ConcurrentDictionary<string, string> _chuoiDungChung = new(StringComparer.Ordinal);

//        private static ChiMuc LayChiMuc(SqliteConnection cn, string duongDan, string bang, string moc, CancellationToken ct)
//        {
//            string khoa = duongDan + "|" + bang;
//            if (_chiMuc.TryGetValue(khoa, out var cu) && cu.Moc == moc) return cu;
//            var cacDong = new List<(string SoHieu, long RowId)>();
//            using (var cmd = cn.CreateCommand())
//            {
//                cmd.CommandText = $"SELECT rowid, SoHieu FROM [{bang}]";
//                using var rd = cmd.ExecuteReader();
//                int dem = 0;
//                while (rd.Read())
//                {
//                    if ((++dem & 0x3FF) == 0) ct.ThrowIfCancellationRequested();
//                    if (rd.IsDBNull(1)) continue;
//                    string soHieu = GiaiMaO(rd.GetValue(1));
//                    if (soHieu.Length > 0) cacDong.Add((_chuoiDungChung.GetOrAdd(soHieu, soHieu), rd.GetInt64(0)));
//                }
//            }
//            return _chiMuc[khoa] = new ChiMuc(moc, cacDong);
//        }

//        private static string MocThayDoi(string duongDan)
//        {
//            var tep = new FileInfo(duongDan);
//            var wal = new FileInfo(duongDan + "-wal");
//            return $"{tep.LastWriteTimeUtc.Ticks}|{tep.Length}|{(wal.Exists ? $"{wal.LastWriteTimeUtc.Ticks}|{wal.Length}" : "")}";
//        }

//        /// <summary>Ô mã hóa => giải mã (hỏng thì để trống, không hiện chuỗi mã); ô chữ thường => giữ nguyên.</summary>
//        private static string GiaiMaO(object giaTri)
//        {
//            string tho = Convert.ToString(giaTri, CultureInfo.InvariantCulture)?.Trim() ?? "";
//            if (tho.Length == 0) return "";
//            string ro = Module_BaoMatAES.GiaiMaKhongLuuDem(tho);   // quét 1 lượt bảng lớn: không đẩy dữ liệu khác khỏi bộ đệm
//            if (ro.Length > 0) return ro.Trim();
//            return Module_BaoMatAES.LaChuoiMa(tho) ? "" : tho;
//        }

//        // ===================== 3. CHỌN NĂM HIỂN THỊ =====================
//        /// <summary>
//        /// Các năm (tăng dần) của "x năm gần nhất". Năm mới nhất = năm lớn hơn giữa <paramref name="namMoiNhatTheoHeThong"/> và dữ liệu.
//        /// <paramref name="soNam"/> = 0: tất cả = đúng khoảng năm có tệp trong CSDL (cũ nhất - mới nhất). Năm thiếu tệp ở giữa vẫn liệt kê (hiện "Không tìm thấy").
//        /// </summary>
//        public static int[] ChonNam(IEnumerable<int> namCoTep, int namMoiNhatTheoHeThong, int soNam)
//        {
//            var coTep = namCoTep.ToList();
//            int moiNhat = coTep.Count == 0 ? namMoiNhatTheoHeThong
//                : soNam > 0 ? Math.Max(namMoiNhatTheoHeThong, coTep.Max()) : coTep.Max();
//            int cuNhat = soNam > 0 ? moiNhat - soNam + 1 : (coTep.Count == 0 ? moiNhat : Math.Min(moiNhat, coTep.Min()));
//            return Enumerable.Range(cuNhat, moiNhat - cuNhat + 1).ToArray();
//        }

//        /// <summary>Năm KẾT QUẢ của thi đua / xếp loại (tệp năm N chứa kết quả năm N-1).</summary>
//        public static int[] ChonNamThiDua(KetQua kq, int namHeThong, int soNam) =>
//            ChonNam(kq.ThiDua.Keys.Select(namTep => namTep - 1), namHeThong - 1, soNam);

//        public static int[] ChonNamKhenThuong(KetQua kq, int namHeThong, int soNam) =>
//            ChonNam(kq.KhenThuong.Keys, namHeThong, soNam);

//        // ===================== 4. DỰNG BẢNG =====================
//        public const string COT_KET_QUA = "Kết quả";

//        /// <summary>Bảng ngang: cột đầu "Kết quả", mỗi năm 1 cột; đúng 1 dòng.</summary>
//        public static BangHienThi BangTheoNam(KetQua kq, int[] cacNam, string tenDong, Func<DongThiDua, string> lay)
//        {
//            var bang = new BangHienThi(new[] { COT_KET_QUA }.Concat(cacNam.Select(n => $"Năm {n}")).ToArray());
//            var dong = new string[cacNam.Length + 1];
//            var lyDo = new string?[cacNam.Length + 1];
//            dong[0] = tenDong;
//            for (int i = 0; i < cacNam.Length; i++)
//            {
//                int namTep = cacNam[i] + 1;
//                string giaTri = "";
//                if (!kq.ThiDua.TryGetValue(namTep, out var tep))
//                    lyDo[i + 1] = $"Chưa có tệp ThiDua_CBCS_Nam{namTep}.db";
//                else if (tep.TrangThai != TrangThaiTep.CoDuLieu || tep.Dong.Count == 0)
//                    lyDo[i + 1] = LyDoKhongCo(tep.TenTep, tep.TrangThai, tep.Loi);
//                else
//                {
//                    giaTri = tep.Dong.Select(lay).FirstOrDefault(v => v.Length > 0) ?? "";
//                    if (giaTri.Length == 0) lyDo[i + 1] = $"{tep.TenTep}: ô kết quả đang để trống";
//                }
//                dong[i + 1] = giaTri.Length > 0 ? giaTri : KHONG_TIM_THAY;
//            }
//            bang.Dong.Add(dong);
//            bang.LyDo.Add(lyDo);
//            return bang;
//        }

//        public static readonly string[] CotKhenThuong =
//        {
//            "Năm", "Đơn vị (thời điểm được khen thưởng)", "Hình thức khen", "Quyết định khen", "Ngày cấp (Quyết định khen)",
//            "Về việc (Khen thưởng)", "Tiền thưởng", "Ngày cấp phát", "Cán bộ phát", "Ghi chú khen"
//        };

//        /// <summary>Bảng dọc: mỗi giấy khen 1 dòng; năm không có giấy khen nào vẫn có 1 dòng "Không tìm thấy".</summary>
//        public static BangHienThi BangKhenThuong(KetQua kq, int[] cacNam)
//        {
//            var bang = new BangHienThi(CotKhenThuong);
//            foreach (int nam in cacNam)
//            {
//                string tenNam = $"Năm {nam}";
//                if (kq.KhenThuong.TryGetValue(nam, out var tep) && tep.Dong.Count > 0)
//                {
//                    foreach (var d in tep.Dong)
//                    {
//                        bang.Dong.Add(new[] { tenNam, d.DonVi, d.HinhThuc, d.QuyetDinh, d.NgayCapQuyetDinh, d.VeViec,
//                                              d.TienThuong, d.NgayCapPhat, d.CanBoCapPhat, d.GhiChu });
//                        bang.LyDo.Add(new string?[CotKhenThuong.Length]);
//                    }
//                    continue;
//                }
//                string lyDo = tep == null ? $"Chưa có tệp KhenThuong_CBCS_Nam{nam}.db"
//                    : tep.TrangThai == TrangThaiTep.LoiDoc ? LyDoKhongCo(tep.TenTep, tep.TrangThai, tep.Loi)
//                    : $"{tep.TenTep}: không có giấy khen của Số hiệu này";
//                var dong = Enumerable.Repeat(KHONG_TIM_THAY, CotKhenThuong.Length).ToArray();
//                var cacLyDo = Enumerable.Repeat<string?>(lyDo, CotKhenThuong.Length).ToArray();
//                dong[0] = tenNam;
//                cacLyDo[0] = null;
//                bang.Dong.Add(dong);
//                bang.LyDo.Add(cacLyDo);
//            }
//            return bang;
//        }

//        private static string LyDoKhongCo(string tenTep, TrangThaiTep trangThai, string? loi) =>
//            trangThai == TrangThaiTep.LoiDoc ? $"Không đọc được {tenTep}: {loi}" : $"{tenTep}: không có Số hiệu này";

//        // ===================== 5. XUẤT EXCEL =====================
//        private static readonly string[] SoLaMa = { "I", "II", "III", "IV", "V", "VI", "VII", "VIII", "IX", "X" };

//        /// <summary>
//        /// 1 trang tính, khổ ngang vừa 1 trang rộng: thông tin CBCS rồi lần lượt từng phần, đánh số La Mã từ I
//        /// (<paramref name="cacPhan"/> truyền tiêu đề KHÔNG kèm số).
//        /// </summary>
//        public static void XuatExcel(string duongDan, IReadOnlyList<string> dongThongTin,
//            IReadOnlyList<(string TieuDe, BangHienThi Bang)> cacPhan)
//        {
//            int soCot = Math.Max(CotKhenThuong.Length, cacPhan.Max(p => p.Bang.Cot.Length));
//            using var wb = new XLWorkbook();
//            var ws = wb.Worksheets.Add("ThongTinGanDay");
//            ws.Style.Font.FontName = "Times New Roman";
//            ws.Style.Font.FontSize = 12;
//            var tieuDe = ws.Cell(1, 1);
//            tieuDe.Value = "THÔNG TIN THI ĐUA, KHEN THƯỞNG CÁC NĂM";
//            ws.Range(1, 1, 1, soCot).Merge().Style.Font.SetBold().Font.SetFontSize(16)
//                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
//            int hang = 2;
//            foreach (string chu in dongThongTin)
//            {
//                ws.Cell(hang, 1).Value = chu;
//                ws.Range(hang, 1, hang, soCot).Merge().Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
//                hang++;
//            }
//            for (int p = 0; p < cacPhan.Count; p++)
//            {
//                var (tenPhan, bang) = cacPhan[p];
//                hang++;
//                ws.Cell(hang, 1).Value = $"{SoLaMa[p]}. {tenPhan}";
//                ws.Range(hang, 1, hang, soCot).Merge().Style.Font.SetBold();
//                hang++;
//                var dau = new List<object?[]> { bang.Cot.Cast<object?>().ToArray() };
//                Module_ExcelAnToan.NapDong(ws, hang, 1, dau);
//                var vungDau = ws.Range(hang, 1, hang, bang.Cot.Length);
//                vungDau.Style.Font.SetBold().Fill.SetBackgroundColor(XLColor.LightGray);
//                hang++;
//                Module_ExcelAnToan.NapDong(ws, hang, 1, bang.Dong.Select(d => d.Cast<object?>().ToArray()).ToList());
//                var vung = ws.Range(hang - 1, 1, hang - 1 + bang.Dong.Count, bang.Cot.Length);
//                vung.Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin);
//                vung.Style.Alignment.SetWrapText().Alignment.SetVertical(XLAlignmentVerticalValues.Center)
//                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
//                hang += bang.Dong.Count;
//            }
//            ws.Column(1).Width = 18;
//            for (int c = 2; c <= soCot; c++) ws.Column(c).Width = 16;
//            ws.Column(2).Width = 22;
//            ws.Column(6).Width = 34;   // "Về việc"
//            ws.PageSetup.PageOrientation = XLPageOrientation.Landscape;
//            ws.PageSetup.PaperSize = XLPaperSize.A4Paper;
//            ws.PageSetup.FitToPages(1, 0);
//            ws.PageSetup.CenterHorizontally = true;
//            ws.PageSetup.Margins.Left = ws.PageSetup.Margins.Right = 0.4;
//            Module_BanQuyen.DongDauExcel(wb);
//            Module_ExcelAnToan.LuuAnToan(wb, duongDan);
//        }
//    }
//}
///Phiên bản 3
///
// TÓM TẮT MODULE Module_GiaoDien_2_11_PhanLoai_TraCuuThiDuaGanDay (tự sinh bằng công cụ quét Roslyn E:\25. TomTatModule, không sửa tay, chạy lại công cụ để cập nhật)
// Khai báo: Module_GiaoDien_2_11_PhanLoai_TraCuuThiDuaGanDay (static class), Module_TraCuuGanDay (partial static class)
// Được dùng ở 1 tệp: 1 form.
//    Các form gọi: Form2_11_PhanLoai_TraCuuThiDuaGanDay
//
// 1. Hàm ApDung được gọi ở 1 tệp:
//    - Form2_11_PhanLoai_TraCuuThiDuaGanDay, trong hàm: khởi tạo
//
// 2. Lớp BangHienThi được dùng ở 1 tệp:
//    - Form2_11_PhanLoai_TraCuuThiDuaGanDay, trong hàm: DoLenLuoi, HienKetQua, _dangHien
//
// 3. Thuộc tính BangHienThi.Cot được dùng ở 1 tệp:
//    - Form2_11_PhanLoai_TraCuuThiDuaGanDay, trong hàm: DoLenLuoi
//
// 4. Thuộc tính BangHienThi.Dong được dùng ở 1 tệp:
//    - Form2_11_PhanLoai_TraCuuThiDuaGanDay, trong hàm: DoLenLuoi
//
// 5. Thuộc tính BangHienThi.LyDo được dùng ở 1 tệp:
//    - Form2_11_PhanLoai_TraCuuThiDuaGanDay, trong hàm: DoLenLuoi
//
// 6. Thuộc tính DongThiDua.ThiDua được dùng ở 1 tệp:
//    - Form2_11_PhanLoai_TraCuuThiDuaGanDay, trong hàm: HienKetQua
//
// 7. Thuộc tính DongThiDua.XepLoaiCanBo được dùng ở 1 tệp:
//    - Form2_11_PhanLoai_TraCuuThiDuaGanDay, trong hàm: HienKetQua
//
// 8. Thuộc tính DongThiDua.XepLoaiDangVien được dùng ở 1 tệp:
//    - Form2_11_PhanLoai_TraCuuThiDuaGanDay, trong hàm: HienKetQua
//
// 9. Lớp KetQua được dùng ở 1 tệp:
//    - Form2_11_PhanLoai_TraCuuThiDuaGanDay, trong hàm: HienKetQua, TraCuuAsync, _ketQua
//
// 10. Hàm Module_TraCuuGanDay.BangKhenThuong được gọi ở 1 tệp:
//    - Form2_11_PhanLoai_TraCuuThiDuaGanDay, trong hàm: HienKetQua
//
// 11. Hàm Module_TraCuuGanDay.BangTheoNam được gọi ở 1 tệp:
//    - Form2_11_PhanLoai_TraCuuThiDuaGanDay, trong hàm: HienKetQua
//
// 12. Hàm Module_TraCuuGanDay.ChonNamKhenThuong được gọi ở 1 tệp:
//    - Form2_11_PhanLoai_TraCuuThiDuaGanDay, trong hàm: HienKetQua
//
// 13. Hàm Module_TraCuuGanDay.ChonNamThiDua được gọi ở 1 tệp:
//    - Form2_11_PhanLoai_TraCuuThiDuaGanDay, trong hàm: HienKetQua
//
// 14. Hàm Module_TraCuuGanDay.TraCuuAsync được gọi ở 1 tệp:
//    - Form2_11_PhanLoai_TraCuuThiDuaGanDay, trong hàm: TraCuuAsync
//
// 15. Hàm Module_TraCuuGanDay.XuatExcel được gọi ở 1 tệp:
//    - Form2_11_PhanLoai_TraCuuThiDuaGanDay, trong hàm: kryptonButton_XuatData_Click
// HẾT TÓM TẮT MODULE Module_GiaoDien_2_11_PhanLoai_TraCuuThiDuaGanDay
using System.Diagnostics;
using Color = System.Drawing.Color;
using Font = System.Drawing.Font;
using ClosedXML.Excel;
using Microsoft.Data.Sqlite;
using System.Collections.Concurrent;
using System.Globalization;
using System.Text.RegularExpressions;
namespace PhanMemThiDua2026
{
    // =====================================================================================
    //  GIAO DIỆN "KIỂU TRANG WEB" CHO Form2_11_PhanLoai_TraCuuThiDuaGanDay — CHỈ TRÌNH BÀY, KHÔNG CÓ LOGIC NGHIỆP VỤ
    //  Cùng ngôn ngữ thiết kế với Form3_4_ThiDua_CaNhanNamCu / Form6_7_CaiDat_LichXet: combo bo tròn, bảng tiêu đề tím nhạt, nút theme tím.
    //  Bố cục, thẻ bo góc, cỡ chữ nhãn, màu nền: khai báo trong Designer của Form2_11_PhanLoai_TraCuuThiDuaGanDay - ở đây chỉ còn phần Designer không làm được.
    //  - Dùng lại TheBoGocF4 và OComboWebF4 trong Module_GiaoDien_1_6_HeThong_TrangChu.cs (file đó phải còn trong project).
    //  - Dùng trong Form2_11_PhanLoai_TraCuuThiDuaGanDay: constructor, sau InitializeComponent:   Module_GiaoDien_2_11_PhanLoai_TraCuuThiDuaGanDay.ApDung(this);
    // =====================================================================================
    internal static class Module_GiaoDien_2_11_PhanLoai_TraCuuThiDuaGanDay
    {
        private static readonly int CotCuoiKhenThuong = Module_TraCuuGanDay.CotKhenThuong.Length - 1;
        private static readonly Color MauTieuDeBang = Color.FromArgb(238, 232, 255);
        private static readonly Color MauChuTieuDeBang = Color.FromArgb(91, 33, 182);
        private static readonly Color MauKeBang = Color.FromArgb(235, 238, 243);
        private static readonly Color MauChuBang = Color.FromArgb(51, 65, 85);
        private static readonly Color MauChonDong = Color.FromArgb(239, 246, 255);
        private static readonly Color MauChuChon = Color.FromArgb(29, 78, 216);
        private static readonly Font FontNut = new Font(Module_HeThong.TenFontHeThongDam, 9F, FontStyle.Regular, GraphicsUnit.Point);
        private static readonly Font FontBang = new Font(Module_HeThong.TenFontHeThong, 9.5F, FontStyle.Regular, GraphicsUnit.Point);
        private static readonly Font FontTieuDeBang = new Font(Module_HeThong.TenFontHeThongDam, 9F, FontStyle.Regular, GraphicsUnit.Point);

        public static void ApDung(Form f)
        {
            f.SuspendLayout();
            try
            {
                foreach (var luoi in TatCa<DataGridView>(f)) An(() => DinhLuoi(luoi), "Luoi");
                An(() => DinhDieuKhien(f), "DieuKhien");
            }
            finally
            {
                f.ResumeLayout(true);
            }
        }

        private static void An(Action viec, string ten)
        {
            try { viec(); }
            catch (Exception ex) { Debug.WriteLine($"[Module_GiaoDien_2_11_PhanLoai_TraCuuThiDuaGanDay.{ten}] {ex.Message}"); }
        }

        private static IEnumerable<T> TatCa<T>(Control goc) where T : Control
            => goc.Controls.Cast<Control>().SelectMany(c => c is T t ? new[] { t } : TatCa<T>(c));

        private static T? Tim<T>(Control goc, string ten) where T : Control
            => goc.Controls.Find(ten, true).OfType<T>().FirstOrDefault();

        private static int Px(Control c, int v) => (int)Math.Round(v * c.DeviceDpi / 96.0);

        private static void DinhLuoi(DataGridView luoi)
        {
            luoi.BackgroundColor = Color.White;
            luoi.Font = FontBang;
            luoi.GridColor = MauKeBang;
            luoi.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            luoi.MultiSelect = false;
            luoi.EnableHeadersVisualStyles = false;
            var h = luoi.ColumnHeadersDefaultCellStyle;
            h.BackColor = MauTieuDeBang;
            h.ForeColor = MauChuTieuDeBang;
            h.SelectionBackColor = MauTieuDeBang;
            h.SelectionForeColor = MauChuTieuDeBang;
            h.Font = FontTieuDeBang;
            h.WrapMode = DataGridViewTriState.True;
            // Bảng khen thưởng (tiêu đề dài): cao theo số dòng chữ, màn hình hẹp không bị cắt. Bảng 1 dòng: cao cố định
            // (chỉ tính lại khi thêm cột / đổi cỡ - chế độ AutoSize của lưới tính lại liên tục, mở trang chậm gấp đôi)
            if (luoi.Name == "kryptonDataGridView_KhenThuong")
            {
                void CaoTheoChu() => An(() => { if (luoi.ColumnCount > 0) luoi.AutoResizeColumnHeadersHeight(); }, "CaoTieuDe");
                luoi.ColumnAdded += (_, e) => { if (e.Column.Index == CotCuoiKhenThuong) CaoTheoChu(); };
                luoi.SizeChanged += (_, _) => CaoTheoChu();
            }
            else luoi.ColumnHeadersHeight = Px(luoi, 30);
            luoi.DefaultCellStyle.ForeColor = MauChuBang;
            luoi.DefaultCellStyle.SelectionBackColor = MauChonDong;
            luoi.DefaultCellStyle.SelectionForeColor = MauChuChon;
            if (luoi is not Krypton.Toolkit.KryptonDataGridView k) return;
            k.GridStyles.Style = Krypton.Toolkit.DataGridViewStyle.List;
            k.StateCommon.Background.Color1 = Color.White;
            k.StateCommon.HeaderColumn.Content.Color1 = MauChuTieuDeBang;
            k.StateCommon.HeaderColumn.Content.Font = FontTieuDeBang;
            k.StateCommon.HeaderColumn.Content.MultiLine = Krypton.Toolkit.InheritBool.True;
            k.StateCommon.HeaderColumn.Content.TextH = Krypton.Toolkit.PaletteRelativeAlign.Center;
            k.StateCommon.DataCell.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.All;
            k.StateCommon.DataCell.Border.Color1 = MauKeBang;
            k.StateCommon.DataCell.Border.Width = 1;
            k.StateCommon.DataCell.Content.Color1 = MauChuBang;
            k.StateSelected.DataCell.Back.Color1 = MauChonDong;
            k.StateSelected.DataCell.Back.Color2 = MauChonDong;
            k.StateSelected.DataCell.Content.Color1 = MauChuChon;
            foreach (var (nen, vien) in new[]
                     {
                         (k.StateCommon.HeaderColumn.Back, k.StateCommon.HeaderColumn.Border),
                         (k.StateTracking.HeaderColumn.Back, k.StateTracking.HeaderColumn.Border),
                         (k.StatePressed.HeaderColumn.Back, k.StatePressed.HeaderColumn.Border)
                     })
            {
                nen.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
                nen.Color1 = MauTieuDeBang; nen.Color2 = MauTieuDeBang;
                vien.Color1 = MauTieuDeBang; vien.Color2 = MauTieuDeBang;
            }
        }

        private static void DinhDieuKhien(Form f)
        {
            var cacNut = TatCa<Krypton.Toolkit.KryptonButton>(f).ToArray();
            foreach (var nut in cacNut) DinhNut(nut);
            var combo = Tim<ComboBox>(f, "comboBox_ThoiGianLoc");
            if (combo == null || cacNut.Length == 0) return;
            // ComboBox không đặt thẳng Height được: chỉnh ItemHeight cho cao ĐÚNG BẰNG nút (nút lấp đầy dòng của bảng bố cục)
            var mau = cacNut[0];
            void CaoBangNut(object? s, EventArgs e)
            {
                int lech = mau.Height - combo.Height;
                if (lech != 0) combo.ItemHeight = Math.Max(15, combo.ItemHeight + lech);
            }
            mau.SizeChanged += CaoBangNut;
            f.Load += CaoBangNut;   // sau khi mọi co giãn theo DPI đã xong
            OComboWebF4.Gan(combo);
        }

        private static void DinhNut(Krypton.Toolkit.KryptonButton nut)
        {
            Color nen = Color.FromArgb(237, 233, 254), re = Color.FromArgb(221, 214, 254),
                  nhanXuong = Color.FromArgb(196, 181, 253), chu = Color.FromArgb(109, 40, 217);
            nut.StateCommon.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            nut.StateCommon.Border.Rounding = 8F;
            nut.StateCommon.Border.Width = 1;
            nut.StateCommon.Content.ShortText.Font = FontNut;
            foreach (var (trangThai, mau) in new[] { (nut.StateNormal, nen), (nut.StateTracking, re), (nut.StatePressed, nhanXuong) })
            {
                trangThai.Back.Color1 = mau; trangThai.Back.Color2 = mau;
                trangThai.Border.Color1 = nhanXuong; trangThai.Border.Color2 = nhanXuong;
                trangThai.Content.ShortText.Color1 = chu;
            }
            foreach (var ghiDe in new[] { nut.OverrideFocus, nut.OverrideDefault })
            {
                ghiDe.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
                ghiDe.Back.Color1 = nen; ghiDe.Back.Color2 = nen;
                ghiDe.Border.Color1 = nhanXuong; ghiDe.Border.Color2 = nhanXuong;
                ghiDe.Content.ShortText.Color1 = chu;
            }
            nut.Cursor = Cursors.Hand;
        }
    }
}

// ════════════════════ Phần gộp từ Module_TraCuuGanDay.cs (2026-12-09) ════════════════════
namespace PhanMemThiDua2026
{
    // =====================================================================================
    //  TRA CỨU THI ĐUA - KHEN THƯỞNG GẦN ĐÂY CỦA 1 CBCS (theo Số hiệu) — dùng cho Form2_11_PhanLoai_TraCuuThiDuaGanDay
    //  Nguồn: Database\LuuTruThiDua_LichSu\ThiDua_CBCS_Nam<năm>.db và KhenThuong_CBCS_Nam<năm>.db. CHỈ ĐỌC.
    //
    //  QUY TẮC NĂM
    //   - Thi đua / xếp loại cán bộ / xếp loại đảng viên: các cột *_Nam_Cu trong tệp ThiDua năm N là kết quả của năm N-1.
    //     => muốn xem năm Y thì đọc tệp ThiDua năm Y+1.
    //   - Khen thưởng: tệp KhenThuong năm Y là của năm Y.
    //
    //  HIỆU NĂNG
    //   Cột SoHieu được mã hóa với nonce ngẫu nhiên => cùng 1 Số hiệu cho ra chuỗi mã khác nhau, nên WHERE SoHieu = ... và
    //   chỉ mục SQLite không dùng được. Thay vào đó mỗi tệp chỉ quét + giải mã 1 lần để lập chỉ mục TRONG RAM
    //   (Số hiệu -> rowid), các tệp chạy song song; lần tra sau chỉ đọc đúng rowid. Tệp đổi (giờ sửa / kích thước) => lập lại.
    // =====================================================================================
    internal static partial class Module_TraCuuGanDay
    {
        public const string KHONG_TIM_THAY = "Không tìm thấy";

        internal enum TrangThaiTep { CoDuLieu, KhongCoSoHieu, LoiDoc }

        internal sealed record DongThiDua(string ThiDua, string XepLoaiCanBo, string XepLoaiDangVien);

        internal sealed record DongKhen(string DonVi, string HinhThuc, string QuyetDinh, string NgayCapQuyetDinh, string VeViec,
            string TienThuong, string NgayCapPhat, string CanBoCapPhat, string GhiChu);

        /// <summary>Kết quả đọc 1 tệp năm cũ cho 1 Số hiệu.</summary>
        internal sealed record TepNam<T>(string TenTep, TrangThaiTep TrangThai, IReadOnlyList<T> Dong, string? Loi = null);

        /// <summary>Khóa = năm ghi trên TÊN TỆP.</summary>
        internal sealed class KetQua
        {
            public SortedDictionary<int, TepNam<DongThiDua>> ThiDua { get; } = new();
            public SortedDictionary<int, TepNam<DongKhen>> KhenThuong { get; } = new();
            public int SoTep => ThiDua.Count + KhenThuong.Count;
            public int SoTepLoi => ThiDua.Values.Count(t => t.TrangThai == TrangThaiTep.LoiDoc)
                                 + KhenThuong.Values.Count(t => t.TrangThai == TrangThaiTep.LoiDoc);
        }

        /// <summary>Bảng đã sẵn sàng để đổ lên lưới và xuất Excel (một nguồn dùng cho cả hai).</summary>
        internal sealed class BangHienThi
        {
            public BangHienThi(string[] cot) => Cot = cot;
            public string[] Cot { get; }
            public List<string[]> Dong { get; } = new();
            /// <summary>Song song với Dong: lý do của ô "Không tìm thấy" (hiện khi rê chuột); null = ô có dữ liệu.</summary>
            public List<string?[]> LyDo { get; } = new();
        }

        // ===================== 1. TRA CỨU =====================
        // Regex thường (không dùng [GeneratedRegex] partial property): build được cả khi trình sinh mã của SDK/IDE không chạy
        private static readonly Regex _tenTep = new(@"^(ThiDua|KhenThuong)_CBCS_Nam(\d{4})\.db$",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        public static Task<KetQua> TraCuuAsync(string thuMuc, string soHieu, CancellationToken ct = default) =>
            Task.Run(() => TraCuu(thuMuc, soHieu, ct), ct);

        private static KetQua TraCuu(string thuMuc, string soHieu, CancellationToken ct)
        {
            var ketQua = new KetQua();
            soHieu = (soHieu ?? "").Trim();
            if (soHieu.Length == 0 || !Directory.Exists(thuMuc)) return ketQua;
            var cacTep = Directory.EnumerateFiles(thuMuc, "*_CBCS_Nam*.db")
                .Select(duongDan => (DuongDan: duongDan, Khop: _tenTep.Match(Path.GetFileName(duongDan))))
                .Where(t => t.Khop.Success)
                .Select(t => (t.DuongDan,
                              LaThiDua: t.Khop.Groups[1].Value.Equals("ThiDua", StringComparison.OrdinalIgnoreCase),
                              Nam: int.Parse(t.Khop.Groups[2].Value, CultureInfo.InvariantCulture)))
                .ToList();
            var khoa = new object();
            var tuyChon = new ParallelOptions
            {
                CancellationToken = ct,
                MaxDegreeOfParallelism = Math.Clamp(Environment.ProcessorCount - 1, 1, 4)   // chừa 1 nhân cho giao diện
            };
            Parallel.ForEach(cacTep, tuyChon, tep =>
            {
                if (tep.LaThiDua)
                {
                    var doc = DocTep(tep.DuongDan, Module_CheDoDoiTuong.ThiDuaThang(CheDoDoiTuong.CBCS), soHieu,
                        new[] { "KQ_ThiDua_Nam_Cu", "KQ_XepLoaiCB_Nam_Cu", "KQ_XepLoaiDangVien_Nam_Cu" },
                        o => new DongThiDua(o[0], o[1], o[2]), ct);
                    lock (khoa) ketQua.ThiDua[tep.Nam] = doc;
                }
                else
                {
                    var doc = DocTep(tep.DuongDan, Module_CheDoDoiTuong.GiayKhen(CheDoDoiTuong.CBCS), soHieu,
                        new[] { "DonVi", "HinhThuc_Khen", "QuyetDinh_Khen", "NgayCapQD_Khen", "VeViec_Khen",
                                "TienThuong", "NgayCapPhat", "CanBoCapPhat", "GhiChu_Khen" },
                        o => new DongKhen(o[0], o[1], o[2], o[3], o[4], o[5], o[6], o[7], o[8]), ct);
                    lock (khoa) ketQua.KhenThuong[tep.Nam] = doc;
                }
            });
            return ketQua;
        }

        /// <summary>Đọc các dòng của đúng Số hiệu trong 1 tệp. Tệp lỗi => trạng thái LoiDoc, không làm hỏng cả lượt tra.</summary>
        private static TepNam<T> DocTep<T>(string duongDan, string tenBang, string soHieu, string[] cacCot,
            Func<string[], T> taoDong, CancellationToken ct)
        {
            string tenTep = Path.GetFileName(duongDan);
            try
            {
                string moc = MocThayDoi(duongDan);   // lấy TRƯỚC khi đọc: tệp đổi giữa chừng thì lần sau lập lại chỉ mục
                // pooling: false => đóng xong là nhả tệp (không cản việc xóa / lưu lại tệp năm cũ)
                using var cn = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(duongDan, chiDoc: true, pooling: false, thoiGianCho: 10));
                cn.Open();
                string bang = Module_TenCotKhongDau.TenBangCoTrongTep(cn, tenBang);   // tệp bản trước còn tên bảng cũ
                var cotCo = DocTenCot(cn, bang);
                if (!cotCo.Contains("SoHieu")) return new TepNam<T>(tenTep, TrangThaiTep.KhongCoSoHieu, Array.Empty<T>());
                // Tệp bản trước có thể thiếu cột => thay bằng chuỗi rỗng, giữ đúng thứ tự. SoHieu đọc kèm để đối chiếu.
                string chon = string.Join(", ", cacCot.Select(c => cotCo.Contains(c) ? $"[{c}]" : "''"));
                var ketQua = new List<T>();
                for (int lan = 0; lan < 2; lan++)
                {
                    var chiMuc = LayChiMuc(cn, duongDan, bang, moc, ct);
                    var cacDong = chiMuc.Tim(soHieu);
                    if (cacDong.Count == 0)
                    {
                        // Có ô không giải mã được thì không thể kết luận là "không có Số hiệu"
                        return chiMuc.SoOLoi > 0
                            ? new TepNam<T>(tenTep, TrangThaiTep.LoiDoc, Array.Empty<T>(), $"{chiMuc.SoOLoi} ô Số hiệu không giải mã được")
                            : new TepNam<T>(tenTep, TrangThaiTep.KhongCoSoHieu, Array.Empty<T>());
                    }
                    ct.ThrowIfCancellationRequested();
                    using var cmd = cn.CreateCommand();
                    cmd.CommandText = $"SELECT SoHieu, {chon} FROM [{bang}] WHERE rowid IN ({string.Join(",", cacDong)}) ORDER BY rowid";
                    using var rd = cmd.ExecuteReader();
                    var o = new string[cacCot.Length];
                    ketQua.Clear();
                    while (rd.Read())
                    {
                        // Tệp vừa bị ghi lại giữa lúc lập chỉ mục và lúc đọc => rowid có thể thuộc người khác: không bao giờ nhận
                        if (rd.IsDBNull(0) || !string.Equals(GiaiMaO(rd.GetValue(0)), soHieu, StringComparison.OrdinalIgnoreCase)) continue;
                        for (int i = 0; i < o.Length; i++) o[i] = rd.IsDBNull(i + 1) ? "" : GiaiMaO(rd.GetValue(i + 1));
                        ketQua.Add(taoDong(o));
                    }
                    if (ketQua.Count == cacDong.Count) return new TepNam<T>(tenTep, TrangThaiTep.CoDuLieu, ketQua);
                    _chiMuc.TryRemove(duongDan + "|" + bang, out _);   // chỉ mục cũ: lập lại 1 lần
                    moc = MocThayDoi(duongDan);
                }
                return new TepNam<T>(tenTep, TrangThaiTep.LoiDoc, Array.Empty<T>(), "tệp đang được ghi, hãy mở lại chức năng");
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                Debug.WriteLine($"[TraCuuGanDay] {tenTep}: {ex.Message}");
                return new TepNam<T>(tenTep, TrangThaiTep.LoiDoc, Array.Empty<T>(), ex.Message);
            }
        }

        private static HashSet<string> DocTenCot(SqliteConnection cn, string bang)
        {
            var kq = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            using var cmd = cn.CreateCommand();
            cmd.CommandText = "SELECT name FROM pragma_table_info($b)";
            cmd.Parameters.AddWithValue("$b", bang);
            using var rd = cmd.ExecuteReader();
            while (rd.Read()) kq.Add(rd.GetString(0));
            return kq;
        }

        // ===================== 2. CHỈ MỤC SỐ HIỆU TRONG RAM =====================
        /// <summary>
        /// Gọn RAM: 2 mảng song song đã sắp xếp (mỗi dòng 16 byte) + tìm nhị phân, thay cho từ điển + danh sách rowid.
        /// Số hiệu lặp lại giữa các tệp năm dùng chung 1 chuỗi.
        /// </summary>
        private sealed class ChiMuc
        {
            private readonly string[] _soHieu;
            private readonly long[] _rowId;

            public ChiMuc(string moc, List<(string SoHieu, long RowId)> cacDong, int soOLoi)
            {
                Moc = moc;
                SoOLoi = soOLoi;
                cacDong.Sort((a, b) =>
                {
                    int soSanh = StringComparer.OrdinalIgnoreCase.Compare(a.SoHieu, b.SoHieu);
                    return soSanh != 0 ? soSanh : a.RowId.CompareTo(b.RowId);
                });
                _soHieu = new string[cacDong.Count];
                _rowId = new long[cacDong.Count];
                for (int i = 0; i < cacDong.Count; i++) (_soHieu[i], _rowId[i]) = cacDong[i];
            }

            public string Moc { get; }
            public int SoOLoi { get; }

            /// <summary>Mọi rowid của Số hiệu (không phân biệt hoa thường); không có => đoạn rỗng.</summary>
            public ArraySegment<long> Tim(string soHieu)
            {
                int viTri = Array.BinarySearch(_soHieu, soHieu, StringComparer.OrdinalIgnoreCase);
                if (viTri < 0) return ArraySegment<long>.Empty;
                int dau = viTri, cuoi = viTri + 1;
                while (dau > 0 && string.Equals(_soHieu[dau - 1], soHieu, StringComparison.OrdinalIgnoreCase)) dau--;
                while (cuoi < _soHieu.Length && string.Equals(_soHieu[cuoi], soHieu, StringComparison.OrdinalIgnoreCase)) cuoi++;
                return new ArraySegment<long>(_rowId, dau, cuoi - dau);
            }
        }

        // Bộ đệm chỉ mục giữ trong RAM suốt phiên: giới hạn số mục, bỏ mục của tệp đã xóa / đổi tên
        private const int SoChiMucToiDa = 48;
        private static readonly ConcurrentDictionary<string, ChiMuc> _chiMuc = new(StringComparer.OrdinalIgnoreCase);

        private static ChiMuc LayChiMuc(SqliteConnection cn, string duongDan, string bang, string moc, CancellationToken ct)
        {
            string khoa = duongDan + "|" + bang;
            if (_chiMuc.TryGetValue(khoa, out var cu) && cu.Moc == moc) return cu;
            var cacDong = new List<(string SoHieu, long RowId)>();
            var chuoiRieng = new Dictionary<string, string>(StringComparer.Ordinal);   // gộp chuỗi Số hiệu trùng trong 1 tệp; không giữ lại sau khi xong
            int soOLoi = 0;
            using (var cmd = cn.CreateCommand())
            {
                cmd.CommandText = $"SELECT rowid, SoHieu FROM [{bang}]";
                using var rd = cmd.ExecuteReader();
                int dem = 0;
                while (rd.Read())
                {
                    if ((++dem & 0x3FF) == 0) ct.ThrowIfCancellationRequested();
                    if (rd.IsDBNull(1)) continue;
                    string soHieu = GiaiMaO(rd.GetValue(1));
                    if (soHieu.Length > 0)
                    {
                        if (!chuoiRieng.TryGetValue(soHieu, out var dung)) chuoiRieng[soHieu] = dung = soHieu;
                        cacDong.Add((dung, rd.GetInt64(0)));
                    }
                    else if (Module_BaoMatAES.LaChuoiMa(Convert.ToString(rd.GetValue(1), CultureInfo.InvariantCulture)?.Trim())) soOLoi++;
                }
            }
            var moi = new ChiMuc(moc, cacDong, soOLoi);
            // Giải mã lỗi (vd khóa chưa sẵn sàng) thì không lưu chỉ mục thiếu: lần sau đọc lại
            if (soOLoi == 0)
            {
                _chiMuc[khoa] = moi;
                DonChiMuc(khoa);
            }
            return moi;
        }

        /// <summary>Bỏ mục của tệp không còn tồn tại, rồi giữ tối đa <see cref="SoChiMucToiDa"/> mục (không tính mục vừa dùng).</summary>
        private static void DonChiMuc(string khoaVuaDung)
        {
            foreach (var k in _chiMuc.Keys)
            {
                int cuoi = k.LastIndexOf('|');
                if (cuoi > 0 && !File.Exists(k[..cuoi])) _chiMuc.TryRemove(k, out _);
            }
            foreach (var k in _chiMuc.Keys)
            {
                if (_chiMuc.Count <= SoChiMucToiDa) break;
                if (k != khoaVuaDung) _chiMuc.TryRemove(k, out _);
            }
        }

        private static string MocThayDoi(string duongDan)
        {
            var tep = new FileInfo(duongDan);
            var wal = new FileInfo(duongDan + "-wal");
            return $"{tep.LastWriteTimeUtc.Ticks}|{tep.Length}|{(wal.Exists ? $"{wal.LastWriteTimeUtc.Ticks}|{wal.Length}" : "")}";
        }

        /// <summary>Ô mã hóa => giải mã (hỏng thì để trống, không hiện chuỗi mã); ô chữ thường => giữ nguyên.</summary>
        private static string GiaiMaO(object giaTri)
        {
            string tho = Convert.ToString(giaTri, CultureInfo.InvariantCulture)?.Trim() ?? "";
            if (tho.Length == 0) return "";
            string ro = Module_BaoMatAES.GiaiMaKhongLuuDem(tho);   // quét 1 lượt bảng lớn: không đẩy dữ liệu khác khỏi bộ đệm
            if (ro.Length > 0) return ro.Trim();
            return Module_BaoMatAES.LaChuoiMa(tho) ? "" : tho;
        }

        // ===================== 3. CHỌN NĂM HIỂN THỊ =====================
        /// <summary>
        /// Các năm (tăng dần) của "x năm gần nhất". Năm mới nhất = năm lớn hơn giữa <paramref name="namMoiNhatTheoHeThong"/> và dữ liệu.
        /// <paramref name="soNam"/> = 0: tất cả = đúng khoảng năm có tệp trong CSDL (cũ nhất - mới nhất). Năm thiếu tệp ở giữa vẫn liệt kê (hiện "Không tìm thấy").
        /// </summary>
        public static int[] ChonNam(IEnumerable<int> namCoTep, int namMoiNhatTheoHeThong, int soNam)
        {
            var coTep = namCoTep.ToList();
            int moiNhat = coTep.Count == 0 ? namMoiNhatTheoHeThong
                : soNam > 0 ? Math.Max(namMoiNhatTheoHeThong, coTep.Max()) : coTep.Max();
            int cuNhat = soNam > 0 ? moiNhat - soNam + 1 : (coTep.Count == 0 ? moiNhat : Math.Min(moiNhat, coTep.Min()));
            return Enumerable.Range(cuNhat, moiNhat - cuNhat + 1).ToArray();
        }

        /// <summary>Năm KẾT QUẢ của thi đua / xếp loại (tệp năm N chứa kết quả năm N-1).</summary>
        public static int[] ChonNamThiDua(KetQua kq, int namHeThong, int soNam) =>
            ChonNam(kq.ThiDua.Keys.Select(namTep => namTep - 1), namHeThong - 1, soNam);

        public static int[] ChonNamKhenThuong(KetQua kq, int namHeThong, int soNam) =>
            ChonNam(kq.KhenThuong.Keys, namHeThong, soNam);

        // ===================== 4. DỰNG BẢNG =====================
        public const string COT_KET_QUA = "Kết quả";

        /// <summary>Bảng ngang: cột đầu "Kết quả", mỗi năm 1 cột; đúng 1 dòng.</summary>
        public static BangHienThi BangTheoNam(KetQua kq, int[] cacNam, string tenDong, Func<DongThiDua, string> lay)
        {
            var bang = new BangHienThi(new[] { COT_KET_QUA }.Concat(cacNam.Select(n => $"Năm {n}")).ToArray());
            var dong = new string[cacNam.Length + 1];
            var lyDo = new string?[cacNam.Length + 1];
            dong[0] = tenDong;
            for (int i = 0; i < cacNam.Length; i++)
            {
                int namTep = cacNam[i] + 1;
                string giaTri = "";
                if (!kq.ThiDua.TryGetValue(namTep, out var tep))
                    lyDo[i + 1] = $"Chưa có tệp ThiDua_CBCS_Nam{namTep}.db";
                else if (tep.TrangThai != TrangThaiTep.CoDuLieu || tep.Dong.Count == 0)
                    lyDo[i + 1] = LyDoKhongCo(tep.TenTep, tep.TrangThai, tep.Loi);
                else
                {
                    giaTri = tep.Dong.Select(lay).FirstOrDefault(v => v.Length > 0) ?? "";
                    if (giaTri.Length == 0) lyDo[i + 1] = $"{tep.TenTep}: ô kết quả đang để trống";
                }
                dong[i + 1] = giaTri.Length > 0 ? giaTri : KHONG_TIM_THAY;
            }
            bang.Dong.Add(dong);
            bang.LyDo.Add(lyDo);
            return bang;
        }

        public static readonly string[] CotKhenThuong =
        {
            "Năm", "Đơn vị (thời điểm được khen thưởng)", "Hình thức khen", "Quyết định khen", "Ngày cấp (Quyết định khen)",
            "Về việc (Khen thưởng)", "Tiền thưởng", "Ngày cấp phát", "Cán bộ phát", "Ghi chú khen"
        };

        /// <summary>Bảng dọc: mỗi giấy khen 1 dòng; năm không có giấy khen nào vẫn có 1 dòng "Không tìm thấy".</summary>
        public static BangHienThi BangKhenThuong(KetQua kq, int[] cacNam)
        {
            var bang = new BangHienThi(CotKhenThuong);
            foreach (int nam in cacNam)
            {
                string tenNam = $"Năm {nam}";
                if (kq.KhenThuong.TryGetValue(nam, out var tep) && tep.Dong.Count > 0)
                {
                    foreach (var d in tep.Dong)
                    {
                        bang.Dong.Add(new[] { tenNam, d.DonVi, d.HinhThuc, d.QuyetDinh, d.NgayCapQuyetDinh, d.VeViec,
                                              d.TienThuong, d.NgayCapPhat, d.CanBoCapPhat, d.GhiChu });
                        bang.LyDo.Add(new string?[CotKhenThuong.Length]);
                    }
                    continue;
                }
                string lyDo = tep == null ? $"Chưa có tệp KhenThuong_CBCS_Nam{nam}.db"
                    : tep.TrangThai == TrangThaiTep.LoiDoc ? LyDoKhongCo(tep.TenTep, tep.TrangThai, tep.Loi)
                    : $"{tep.TenTep}: không có giấy khen của Số hiệu này";
                var dong = Enumerable.Repeat(KHONG_TIM_THAY, CotKhenThuong.Length).ToArray();
                var cacLyDo = Enumerable.Repeat<string?>(lyDo, CotKhenThuong.Length).ToArray();
                dong[0] = tenNam;
                cacLyDo[0] = null;
                bang.Dong.Add(dong);
                bang.LyDo.Add(cacLyDo);
            }
            return bang;
        }

        private static string LyDoKhongCo(string tenTep, TrangThaiTep trangThai, string? loi) =>
            trangThai == TrangThaiTep.LoiDoc ? $"Không đọc được {tenTep}: {loi}" : $"{tenTep}: không có Số hiệu này";

        // ===================== 5. XUẤT EXCEL =====================
        private static readonly string[] SoLaMa = { "I", "II", "III", "IV", "V", "VI", "VII", "VIII", "IX", "X" };

        /// <summary>
        /// 1 trang tính, khổ ngang vừa 1 trang rộng: thông tin CBCS rồi lần lượt từng phần, đánh số La Mã từ I
        /// (<paramref name="cacPhan"/> truyền tiêu đề KHÔNG kèm số).
        /// </summary>
        public static void XuatExcel(string duongDan, IReadOnlyList<string> dongThongTin,
            IReadOnlyList<(string TieuDe, BangHienThi Bang)> cacPhan)
        {
            int soCot = Math.Max(CotKhenThuong.Length, cacPhan.Max(p => p.Bang.Cot.Length));
            using var wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("ThongTinGanDay");
            ws.Style.Font.FontName = "Times New Roman";
            ws.Style.Font.FontSize = 12;
            var tieuDe = ws.Cell(1, 1);
            tieuDe.Value = "THÔNG TIN THI ĐUA, KHEN THƯỞNG CÁC NĂM";
            ws.Range(1, 1, 1, soCot).Merge().Style.Font.SetBold().Font.SetFontSize(16)
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
            int hang = 2;
            foreach (string chu in dongThongTin)
            {
                ws.Cell(hang, 1).Value = chu;
                ws.Range(hang, 1, hang, soCot).Merge().Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                hang++;
            }
            for (int p = 0; p < cacPhan.Count; p++)
            {
                var (tenPhan, bang) = cacPhan[p];
                hang++;
                ws.Cell(hang, 1).Value = $"{SoLaMa[p]}. {tenPhan}";
                ws.Range(hang, 1, hang, soCot).Merge().Style.Font.SetBold();
                hang++;
                var dau = new List<object?[]> { bang.Cot.Cast<object?>().ToArray() };
                Module_ExcelAnToan.NapDong(ws, hang, 1, dau);
                var vungDau = ws.Range(hang, 1, hang, bang.Cot.Length);
                vungDau.Style.Font.SetBold().Fill.SetBackgroundColor(XLColor.LightGray);
                hang++;
                Module_ExcelAnToan.NapDong(ws, hang, 1, bang.Dong.Select(d => d.Cast<object?>().ToArray()).ToList());
                var vung = ws.Range(hang - 1, 1, hang - 1 + bang.Dong.Count, bang.Cot.Length);
                vung.Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin);
                vung.Style.Alignment.SetWrapText().Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                hang += bang.Dong.Count;
            }
            ws.Column(1).Width = 18;
            for (int c = 2; c <= soCot; c++) ws.Column(c).Width = 16;
            ws.Column(2).Width = 22;
            ws.Column(6).Width = 34;   // "Về việc"
            ws.PageSetup.PageOrientation = XLPageOrientation.Landscape;
            ws.PageSetup.PaperSize = XLPaperSize.A4Paper;
            ws.PageSetup.FitToPages(1, 0);
            ws.PageSetup.CenterHorizontally = true;
            ws.PageSetup.Margins.Left = ws.PageSetup.Margins.Right = 0.4;
            Module_BanQuyen.DongDauExcel(wb);
            Module_ExcelAnToan.LuuAnToan(wb, duongDan);
        }
    }
}