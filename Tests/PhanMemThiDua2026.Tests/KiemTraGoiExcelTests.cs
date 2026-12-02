using System.IO.Compression;
using PhanMemThiDua2026;
using Xunit;

namespace PhanMemThiDua2026.Tests
{
    /// <summary>Chốt tệp Excel đầu vào: gói hợp lệ qua, tệp hỏng/không phải xlsx/phình to sau giải nén bị từ chối.</summary>
    public sealed class KiemTraGoiExcelTests : IDisposable
    {
        private readonly string _thuMuc = Path.Combine(Path.GetTempPath(), "pmtd_goi_" + Guid.NewGuid().ToString("N"));
        public KiemTraGoiExcelTests() => Directory.CreateDirectory(_thuMuc);
        public void Dispose() { try { Directory.Delete(_thuMuc, true); } catch { } }

        private string TaoZip(string ten, params (string Ten, long ByteLen)[] muc)
        {
            string p = Path.Combine(_thuMuc, ten);
            using var fs = File.Create(p);
            using var zip = new ZipArchive(fs, ZipArchiveMode.Create);
            foreach (var (tenMuc, len) in muc)
            {
                using var s = zip.CreateEntry(tenMuc, CompressionLevel.Fastest).Open();
                byte[] khoi = new byte[1 << 20];
                for (long ghi = 0; ghi < len; ghi += khoi.Length)
                    s.Write(khoi, 0, (int)Math.Min(khoi.Length, len - ghi));
            }
            return p;
        }

        [Fact]
        public void GoiHopLe_Qua() =>
            Assert.Null(Module_ExcelAnToan.KiemTraGoiDoc(TaoZip("ok.xlsx", ("xl/workbook.xml", 1000), ("[Content_Types].xml", 500))));

        [Fact]
        public void ZipKhongCoWorkbook_BiTuChoi() =>
            Assert.NotNull(Module_ExcelAnToan.KiemTraGoiDoc(TaoZip("khac.xlsx", ("abc.txt", 100))));

        [Fact]
        public void TepRac_BiTuChoi()
        {
            string p = Path.Combine(_thuMuc, "rac.xlsx");
            File.WriteAllText(p, "day khong phai zip");
            Assert.NotNull(Module_ExcelAnToan.KiemTraGoiDoc(p));
        }

        [Fact]
        public void PhinhToSauGiaiNen_BiTuChoi() =>
            Assert.NotNull(Module_ExcelAnToan.KiemTraGoiDoc(
                TaoZip("bom.xlsx", ("xl/workbook.xml", 100), ("xl/worksheets/sheet1.xml", Module_ExcelAnToan.GiaiNenToiDaBytes + (1 << 20)))));
    }
}
