using ClosedXML.Excel;
using Microsoft.Data.Sqlite;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Globalization;
using System.Text.RegularExpressions;
namespace PhanMemThiDua2026
{
    // =====================================================================================
    //  TRA CỨU THI ĐUA - KHEN THƯỞNG GẦN ĐÂY CỦA 1 CBCS (theo Số hiệu) — dùng cho Form2_10_PhanLoai_TraCuuThiDuaGanDay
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
    internal static class Module_TraCuuGanDay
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
            public int SoTepCoNguoi => ThiDua.Values.Count(t => t.TrangThai == TrangThaiTep.CoDuLieu)
                                       + KhenThuong.Values.Count(t => t.TrangThai == TrangThaiTep.CoDuLieu);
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
                MaxDegreeOfParallelism = Math.Clamp(Environment.ProcessorCount, 1, 4)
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
                var chiMuc = LayChiMuc(cn, duongDan, bang, moc, ct);
                var cacDong = chiMuc.Tim(soHieu);
                if (cacDong.Count == 0)
                    return new TepNam<T>(tenTep, TrangThaiTep.KhongCoSoHieu, Array.Empty<T>());
                // Tệp bản trước có thể thiếu cột => thay bằng chuỗi rỗng, giữ đúng thứ tự
                string chon = string.Join(", ", cacCot.Select(c => cotCo.Contains(c) ? $"[{c}]" : "''"));
                using var cmd = cn.CreateCommand();
                cmd.CommandText = $"SELECT {chon} FROM [{bang}] WHERE rowid IN ({string.Join(",", cacDong)}) ORDER BY rowid";
                using var rd = cmd.ExecuteReader();
                var ketQua = new List<T>(cacDong.Count);
                var o = new string[cacCot.Length];
                while (rd.Read())
                {
                    for (int i = 0; i < o.Length; i++) o[i] = rd.IsDBNull(i) ? "" : GiaiMaO(rd.GetValue(i));
                    ketQua.Add(taoDong(o));
                }
                return new TepNam<T>(tenTep, TrangThaiTep.CoDuLieu, ketQua);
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

            public ChiMuc(string moc, List<(string SoHieu, long RowId)> cacDong)
            {
                Moc = moc;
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

        private static readonly ConcurrentDictionary<string, ChiMuc> _chiMuc = new(StringComparer.OrdinalIgnoreCase);
        private static readonly ConcurrentDictionary<string, string> _chuoiDungChung = new(StringComparer.Ordinal);

        private static ChiMuc LayChiMuc(SqliteConnection cn, string duongDan, string bang, string moc, CancellationToken ct)
        {
            string khoa = duongDan + "|" + bang;
            if (_chiMuc.TryGetValue(khoa, out var cu) && cu.Moc == moc) return cu;
            var cacDong = new List<(string SoHieu, long RowId)>();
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
                    if (soHieu.Length > 0) cacDong.Add((_chuoiDungChung.GetOrAdd(soHieu, soHieu), rd.GetInt64(0)));
                }
            }
            return _chiMuc[khoa] = new ChiMuc(moc, cacDong);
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
        /// <paramref name="soNam"/> = 0: tất cả, từ năm cũ nhất có tệp. Năm thiếu tệp ở giữa vẫn liệt kê (hiện "Không tìm thấy").
        /// </summary>
        public static int[] ChonNam(IEnumerable<int> namCoTep, int namMoiNhatTheoHeThong, int soNam)
        {
            var coTep = namCoTep.ToList();
            int moiNhat = coTep.Count == 0 ? namMoiNhatTheoHeThong : Math.Max(namMoiNhatTheoHeThong, coTep.Max());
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
