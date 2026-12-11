using System.Data;
using System.Windows.Forms;
using PhanMemThiDua2026;
using Xunit;

namespace PhanMemThiDua2026.Tests
{
    /// <summary>Kéo thả tệp Excel dùng chung (Module_KeoThaExcel): nhận đúng 1 tệp .xlsx/.xlsm có thật; bảng trống = không ai có Họ và tên.</summary>
    public class KeoThaExcelTests
    {
        private static DataObject Tha(params string[] tep)
        {
            var d = new DataObject();
            d.SetData(DataFormats.FileDrop, tep);
            return d;
        }

        [Fact]
        public void LayTepExcel_ChiNhanMotTepExcelCoThat()
        {
            string thuMuc = Directory.CreateTempSubdirectory("keotha").FullName;
            try
            {
                string xlsx = Path.Combine(thuMuc, "a.xlsx"), xlsm = Path.Combine(thuMuc, "b.XLSM"), txt = Path.Combine(thuMuc, "c.txt");
                foreach (var p in new[] { xlsx, xlsm, txt }) File.WriteAllText(p, "x");
                Assert.Equal(xlsx, Module_KeoThaExcel.LayTepExcel(Tha(xlsx)));
                Assert.Equal(xlsm, Module_KeoThaExcel.LayTepExcel(Tha(xlsm)));
                Assert.Null(Module_KeoThaExcel.LayTepExcel(Tha(txt)));
                Assert.Null(Module_KeoThaExcel.LayTepExcel(Tha(xlsx, xlsm)));                       // nhiều tệp
                Assert.Null(Module_KeoThaExcel.LayTepExcel(Tha(Path.Combine(thuMuc, "khongco.xlsx")))); // không tồn tại
                var chu = new DataObject(DataFormats.Text, "a.xlsx");
                Assert.Null(Module_KeoThaExcel.LayTepExcel(chu));                                     // kéo chữ, không phải tệp
                Assert.Null(Module_KeoThaExcel.LayTepExcel(null));
            }
            finally { Directory.Delete(thuMuc, true); }
        }

        [Fact]
        public void KiemTraCauTrucSoVang_SaiCotSoHieuThiTuChoi()
        {
            string thuMuc = Directory.CreateTempSubdirectory("keotha").FullName;
            try
            {
                string dung = Path.Combine(thuMuc, "dung.xlsx"), sai = Path.Combine(thuMuc, "sai.xlsx");
                using (var wb = new ClosedXML.Excel.XLWorkbook())
                {
                    var ws = wb.AddWorksheet("SO_VANG");
                    ws.Cell(2, 2).Value = "Họ và tên";
                    ws.Cell(2, 3).Value = "Số hiệu";
                    wb.SaveAs(dung);
                }
                using (var wb = new ClosedXML.Excel.XLWorkbook())
                {
                    var ws = wb.AddWorksheet("Sheet1");
                    ws.Cell(1, 2).Value = "Số hiệu";   // sai cột (B thay vì C)
                    wb.SaveAs(sai);
                }
                Module_BaNhat.KiemTraCauTrucSoVang(dung);
                var loi = Assert.ThrowsAny<Exception>(() => Module_BaNhat.KiemTraCauTrucSoVang(sai));
                Assert.Contains("Số hiệu", loi.Message);
            }
            finally { Directory.Delete(thuMuc, true); }
        }

        [Fact]
        public void BangTrong_TheoHoVaTen()
        {
            Assert.True(Module_KeoThaExcel.BangTrong(null));
            var dt = new DataTable();
            dt.Columns.Add("ID", typeof(int));
            dt.Columns.Add("HoVaTen", typeof(string));
            Assert.True(Module_KeoThaExcel.BangTrong(dt));
            dt.Rows.Add(-1, "");                 // dòng giữ chỗ không tên
            Assert.True(Module_KeoThaExcel.BangTrong(dt));
            dt.Rows.Add(1, "Nguyễn Văn A");
            Assert.False(Module_KeoThaExcel.BangTrong(dt));
            dt.AcceptChanges();
            dt.Rows[1].Delete();                 // dòng đã xóa không tính
            Assert.True(Module_KeoThaExcel.BangTrong(dt));

            var khongCot = new DataTable();
            khongCot.Columns.Add("X");
            Assert.True(Module_KeoThaExcel.BangTrong(khongCot));
            khongCot.Rows.Add("1");
            Assert.False(Module_KeoThaExcel.BangTrong(khongCot));
        }
    }
}
