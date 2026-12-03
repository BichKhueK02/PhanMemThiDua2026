// Tệp gộp (2026-11-30) từ 3 module: Module_DataLoader, Module_DataCache, Module_NapDanhSach. Mỗi phần sau phần đầu bắt đầu bằng dòng "═══ Phần gộp từ ...".
using Microsoft.Data.Sqlite;
using PhanMemThiDua2026;
using System.Data;
using System.Diagnostics;
using System.Globalization;
public static class Module_DataLoader
{
    // Hai nơi gọi (Form_105_HeThong_KhungChinh + làm nóng Form_105_HeThong_KhungChinh) có thể chạy song song ở luồng nền lúc đăng nhập:
    // khóa để lượt thứ hai chờ rồi dùng lại bộ đệm, không đọc + giải mã cả bảng thêm lần nữa.
    // Chỉ gọi từ luồng nền (luồng UI không bao giờ chờ khóa này => không thể khóa chéo với Invoke của Module_ThongBao).
    private static readonly object _khoaNap = new();
    public static void PreloadDanhSach(string csdlPath)
    {
        if (Module_DataCache.IsLoaded) return;
        lock (_khoaNap)
        {
            NapDanhSachKhongKhoa(csdlPath);
        }
    }
    private static void NapDanhSachKhongKhoa(string csdlPath)
    {
        if (Module_DataCache.IsLoaded) return;
        if (string.IsNullOrWhiteSpace(csdlPath) || !File.Exists(csdlPath))
            return;
        try
        {
            using var conn = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(csdlPath));
            try
            {
                conn.Open();
            }
            catch (SqliteException sqlEx)
            {
                Debug.WriteLine($"[Lỗi Nghiêm Trọng] Không thể mở CSDL '{csdlPath}': {sqlEx.Message}");
                Debug.WriteLine($"[Nguyên Nhân] {sqlEx.InnerException?.Message}");
                Module_ThongBao.Loi($"Lỗi cơ sở dữ liệu: Không thể kết nối.\n\nChi tiết: {sqlEx.Message}\n\nVui lòng khởi động lại ứng dụng hoặc kiểm tra file CSDL.");
                return;
            }
            // 🔥 GIẢI MÃ song song ngay khi đọc (GiaiMa không ném lỗi: ô hỏng thành rỗng).
            // Chạy lúc đăng nhập nên chỉ dùng một nửa số nhân, không tranh với giao diện.
            DataTable dt = Module_NapDanhSach.Doc(conn, Module_TaiKhoan.BangDanhSach,
                new[] { "HoVaTen", "SoHieu", "NamSinh", "QueQuan", "NgayVaoCAND", "CapBac", "ChucVu", "DonVi", "PhanLoai", "GhiChu" },
                s => Module_BaoMatAES.GiaiMa(s), soLuong: Math.Max(1, Environment.ProcessorCount / 2));
            // 🔥 SORT SẴN
            string[] thuTuUuTien = Module_DonVi
                .LayDanhSachDonViUuTienArray()
                .Where(s => !string.IsNullOrWhiteSpace(s))
                .ToArray();
            // Đơn vị trùng tên trong cấu hình: giữ thứ tự xuất hiện đầu tiên (ToDictionary bản trước ném lỗi khi trùng khóa)
            var map = new Dictionary<string, int>(thuTuUuTien.Length, Module_DonVi.SoSanhBang);   // khớp mọi cách viết của đơn vị
            for (int i = 0; i < thuTuUuTien.Length; i++)
                map.TryAdd(thuTuUuTien[i], i);
            // Bảng rỗng: CopyToDataTable() ném InvalidOperationException => bản trước hiện nhầm lỗi "Bảng hoặc cột không tồn tại".
            // Giữ hành vi cũ là KHÔNG lưu bộ đệm (lần sau đọc lại CSDL), chỉ bỏ thông báo lỗi sai.
            if (dt.Rows.Count == 0)
            {
                Debug.WriteLine("[OK] Danh sách trống: chưa có bản ghi, không lưu bộ đệm.");
                return;
            }
            DataTable sorted = dt.AsEnumerable()
                .OrderBy(r => map.TryGetValue(r["DonVi"] as string ?? "", out int thuTu) ? thuTu : int.MaxValue)
                .ThenBy(r => LaySttDeSapXep(r["STT"]))
                .CopyToDataTable();
            Module_DataCache.SetDanhSach(sorted);
            Debug.WriteLine($"[OK] Tải danh sách thành công: {sorted.Rows.Count} bản ghi.");
        }
        catch (FileNotFoundException fileEx)
        {
            Debug.WriteLine($"[Lỗi] Không tìm thấy file CSDL: {csdlPath}");
            Debug.WriteLine($"[Chi tiết] {fileEx.Message}");
            Module_ThongBao.Loi($"Không tìm thấy cơ sở dữ liệu:\n{csdlPath}");
        }
        catch (SqliteException sqlEx)
        {
            Debug.WriteLine($"[Lỗi] Lỗi SQLite khi tải danh sách: {sqlEx.Message}");
            Debug.WriteLine($"[Chi tiết] {sqlEx.InnerException?.Message}");
            Module_ThongBao.Loi($"Lỗi cơ sở dữ liệu:\n{sqlEx.Message}");
        }
        catch (InvalidOperationException invOpEx)
        {
            Debug.WriteLine($"[Lỗi] Lỗi hoạt động không hợp lệ: {invOpEx.Message}");
            Module_ThongBao.Loi($"Lỗi dữ liệu: Bảng hoặc cột không tồn tại trong CSDL.\n{invOpEx.Message}");
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[Lỗi Tổng Quát] Lỗi tải danh sách: {ex.Message}");
            Debug.WriteLine($"[Chi tiết] {ex.InnerException?.Message}");
            Module_ThongBao.Loi($"Lỗi hệ thống: {ex.Message}");
        }
    }
    /// <summary>
    /// Khóa sắp xếp theo STT, chịu được NULL / kiểu chữ (bản trước dùng Field&lt;long&gt; => 1 dòng STT rỗng làm hỏng cả lần nạp).
    /// STT không hợp lệ xếp cuối, giữ nguyên thứ tự tương đối (OrderBy của LINQ là sắp xếp ổn định).
    /// </summary>
    internal static long LaySttDeSapXep(object? giaTri) => giaTri switch
    {
        long l => l,
        int i => i,
        string s when long.TryParse(s.Trim(), System.Globalization.NumberStyles.Integer,
                                    System.Globalization.CultureInfo.InvariantCulture, out long kq) => kq,
        null or DBNull => long.MaxValue,
        IConvertible c => TryChuyenLong(c),
        _ => long.MaxValue
    };
    private static long TryChuyenLong(IConvertible c)
    {
        try { return c.ToInt64(System.Globalization.CultureInfo.InvariantCulture); }
        catch (Exception ex) when (ex is FormatException or InvalidCastException or OverflowException) { return long.MaxValue; }
    }
}

// ════════════════════ Phần gộp từ Module_DataCache.cs (2026-11-30) ════════════════════
public static class Module_DataCache
{
    private static DataTable? _cacheDanhSach;
    private static readonly object _lock = new object();
    public static bool IsLoaded
    {
        get
        {
            lock (_lock)
                return _cacheDanhSach != null;
        }
    }
    public static DataTable? GetDanhSach()
    {
        lock (_lock)
        {
            return _cacheDanhSach?.Copy(); // tránh sửa trực tiếp
        }
    }
    public static void SetDanhSach(DataTable dt)
    {
        lock (_lock)
        {
            _cacheDanhSach = dt;
        }
    }
    public static void Clear()
    {
        lock (_lock)
        {
            _cacheDanhSach = null;
        }
        // Dữ liệu vừa đổi -> các trang đã nạp sẵn (Trang chủ, Thống kê, Khen thưởng) sẽ nạp lại ở lần mở kế tiếp
        PhanMemThiDua2026.Module_ChuKyCSDL.DanhDauThayDoi();
    }
}

// ════════════════════ Phần gộp từ Module_NapDanhSach.cs (2026-11-30) ════════════════════
// Đọc bảng danh sách CBCS (CSDL2) vào DataTable theo cách nhanh, dùng chung cho Form_201_PhanLoai_DanhSach và Module_DataLoader.
//
// Cách cũ: DataTable.Load rồi gán lại từng ô đã giải mã. Đo với 10.000 người: Load ~260 ms, gán 3 cột ~400 ms
// (mỗi lần gán ô trong bảng đã nạp đều phải cập nhật phiên bản dòng + chỉ mục).
// Cách này: đọc ra mảng, giải mã song song NGAY TRÊN MẢNG, sắp theo STT rồi mới đưa vào bảng 1 lần.
namespace PhanMemThiDua2026
{
    internal static class Module_NapDanhSach
    {
        /// <summary>Các cột kiểu số của bảng danh sách; mọi cột còn lại là chuỗi.</summary>
        private static bool LaCotSo(string ten) =>
            ten.Equals("ID", StringComparison.OrdinalIgnoreCase) || ten.Equals("STT", StringComparison.OrdinalIgnoreCase)
            || ten.Equals("ThuTuSapXep", StringComparison.OrdinalIgnoreCase);

        /// <summary>
        /// Trả về cả bảng, đã sắp theo STT rồi ID (cùng thứ tự Form_202_PhanLoai_NhapCBCS).
        /// </summary>
        /// <param name="cotGiaiMa">Cột được thay bằng giá trị đã giải mã.</param>
        /// <param name="giaiMa">Hàm giải mã (phải an toàn đa luồng).</param>
        /// <param name="cotLamNong">Cột giữ nguyên bản mã trong bảng nhưng giải mã trước để nạp bộ đệm.</param>
        /// <param name="soLuong">Số luồng giải mã tối đa (0 = chừa lại 1 nhân cho giao diện).</param>
        public static DataTable Doc(SqliteConnection cn, string bang, IReadOnlyCollection<string> cotGiaiMa,
            Func<string, string> giaiMa, IReadOnlyCollection<string>? cotLamNong = null, int soLuong = 0)
        {
            var dt = new DataTable();
            var dong = new List<object[]>();
            using (var cmd = cn.CreateCommand())
            {
                cmd.CommandText = $"SELECT * FROM {bang}";
                using var rd = cmd.ExecuteReader();
                int n = rd.FieldCount;
                var laSo = new bool[n];
                for (int c = 0; c < n; c++)
                {
                    string ten = rd.GetName(c);
                    laSo[c] = LaCotSo(ten);
                    dt.Columns.Add(ten, laSo[c] ? typeof(long) : typeof(string));
                }
                while (rd.Read())
                {
                    var o = new object[n];
                    for (int c = 0; c < n; c++)
                    {
                        if (rd.IsDBNull(c)) { o[c] = DBNull.Value; continue; }
                        object v = rd.GetValue(c);
                        if (!laSo[c]) o[c] = v as string ?? Convert.ToString(v, CultureInfo.InvariantCulture) ?? "";
                        else if (v is long so) o[c] = so;
                        else o[c] = long.TryParse(Convert.ToString(v, CultureInfo.InvariantCulture), NumberStyles.Integer,
                                                  CultureInfo.InvariantCulture, out long kq) ? kq : DBNull.Value;
                    }
                    dong.Add(o);
                }
            }
            int[] oGiaiMa = TimCot(dt, cotGiaiMa);
            int[] oLamNong = TimCot(dt, cotLamNong);
            if (oGiaiMa.Length + oLamNong.Length > 0 && dong.Count > 0)
            {
                var tuyChon = new ParallelOptions
                {
                    MaxDegreeOfParallelism = soLuong > 0 ? soLuong : Math.Max(1, Environment.ProcessorCount - 1)
                };
                Parallel.For(0, dong.Count, tuyChon, i =>
                {
                    var o = dong[i];
                    foreach (int c in oGiaiMa)
                        if (o[c] is string s && s.Length > 0) o[c] = giaiMa(s);
                    foreach (int c in oLamNong)
                        if (o[c] is string s && s.Length > 0) giaiMa(s);
                });
            }
            // STT rỗng coi như 0 (giữ đúng thứ tự cũ của Form_201_PhanLoai_DanhSach)
            int oStt = dt.Columns.IndexOf("STT"), oId = dt.Columns.IndexOf("ID");
            static long So(object[] o, int c) => c >= 0 && o[c] is long v ? v : 0;
            IEnumerable<object[]> thuTu = oStt < 0 ? dong : dong.OrderBy(o => So(o, oStt)).ThenBy(o => So(o, oId));
            dt.BeginLoadData();
            foreach (var o in thuTu) dt.Rows.Add(o);
            dt.EndLoadData();
            dt.AcceptChanges();
            return dt;
        }

        private static int[] TimCot(DataTable dt, IReadOnlyCollection<string>? ten) =>
            ten == null ? Array.Empty<int>() : ten.Select(t => dt.Columns.IndexOf(t)).Where(c => c >= 0).ToArray();
    }
}
