///TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026
using Microsoft.Data.Sqlite;
namespace PhanMemThiDua2026
{
    //TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026
    public partial class Form3_11_ThiDua_XoaDuLieuThang : Form
    {
        private readonly Form3_2_ThiDua_CaNhan _parentThiDuaCaNhan;
        private readonly string _csdl4Path = Module_DanduongGPS.DuongDanCSDL4;    
        // CBCS
        private static readonly string[] ThangDisplay ={
            "Tháng 12 (Năm cũ)", "Tháng 1", "Tháng 2", "Tháng 3",
            "Tháng 4", "Tháng 5", "6 Tháng đầu năm", "Tháng 6",
            "Tháng 7", "Tháng 8", "Tháng 9", "Tháng 10",
            "Tháng 11", "Tổng kết năm"
        };
        private static readonly string[] ThangNames = {
            "Thang_12_Nam_Cu", "Thang_1", "Thang_2", "Thang_3",
            "Thang_4", "Thang_5", "Sau_Thang_Dau_Nam", "Thang_6",
            "Thang_7", "Thang_8", "Thang_9", "Thang_10",
            "Thang_11", "TongKet_Nam"
        };
        // TÂN BINH
        // Tân binh / Học viên: mốc theo lịch xét (Module_LichXet), cùng thứ tự hiển thị <-> tên cột
        private static string[] ThangDisplayTanBinh => Module_LichXet.DanhSachChon(Module_CheDoDoiTuong.Hien).Keys.ToArray();
        private static string[] ThangNamesTanBinh => Module_LichXet.DanhSachChon(Module_CheDoDoiTuong.Hien).Values.ToArray();
        private const string MucTatCa = "Tất cả";
        public Form3_11_ThiDua_XoaDuLieuThang(Form3_2_ThiDua_CaNhan frm15)
        {
            InitializeComponent();
            Module_GoiY.Gan(kryptonButton_XoaDuLieuThangThongKe, "Xóa dữ liệu thống kê đã chọn (không khôi phục được)");
            Module_GoiY.Gan(btn_Huy, "Đóng, không xóa dữ liệu");
            Module_BieuTuongNut.ApDung(this);   // biểu tượng nút: Hiện đại = tự vẽ, Cổ điển = ảnh gốc nhúng trong exe
            Module_GiaoDien_2_10_PhanLoai_CBCSTrongDienQuanLy.ThayComboBoTronTrongKhung(comboBox1_ChonThangCanXoaDuLieu);   // ô chọn bo tròn như Form CBCS trong diện quản lý
            _parentThiDuaCaNhan = frm15;
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
        }
        private void Form3_11_ThiDua_XoaDuLieuThang_Load(object? sender, EventArgs e)
        {
            try
            {
                comboBox1_ChonThangCanXoaDuLieu.Items.Clear();
                bool laTanBinh = Module_TaiKhoan
                    .LayPhienBanPhanMem()
                    .LaCheDoTanBinh();
                comboBox1_ChonThangCanXoaDuLieu.Items.Add(MucTatCa);
                comboBox1_ChonThangCanXoaDuLieu.Items.AddRange(
                    laTanBinh
                        ? ThangDisplayTanBinh
                        : ThangDisplay
                );
                if (comboBox1_ChonThangCanXoaDuLieu.Items.Count > 0)
                {
                    comboBox1_ChonThangCanXoaDuLieu.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể tải danh sách dữ liệu.\n" + ex.Message,
                    Module_HeThong.TieuDe_Loi,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        private void kryptonButton_XoaDuLieuThangThongKe_Click(object? sender, EventArgs e)
        {
            kryptonButton_XoaDuLieuThangThongKe.Enabled = false;
            try
            {
                int index = comboBox1_ChonThangCanXoaDuLieu.SelectedIndex;
                if (index < 0)
                {
                    MessageBox.Show(
                        "Vui lòng chọn dữ liệu cần xóa.",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }
                if (!File.Exists(_csdl4Path))
                {
                    MessageBox.Show(
                        "Không tìm thấy cơ sở dữ liệu.",
                        Module_HeThong.TieuDe_Loi,
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }
                string tenHienThi =
                    comboBox1_ChonThangCanXoaDuLieu.Text.Trim();
                bool tatCa = index == 0;
                int chiSoThang = index - 1;
                DialogResult rs = MessageBox.Show(
                    tatCa
                        ? "Bạn có chắc chắn muốn xóa TOÀN BỘ dữ liệu thi đua của tất cả các tháng?"
                        : $"Bạn có chắc chắn muốn xóa dữ liệu của \"{tenHienThi}\" ?",
                    "Xác nhận",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);
                if (rs != DialogResult.Yes)
                    return;
                bool laTanBinh = Module_TaiKhoan
                    .LayPhienBanPhanMem()
                    .LaCheDoTanBinh();
                using var cn = new SqliteConnection(
                    Module_KetNoiCSDL.ChuoiKetNoi(_csdl4Path));
                cn.Open();
                using var tran = cn.BeginTransaction();
                try
                {
                    using var cmd = cn.CreateCommand();
                    cmd.Transaction = tran;
                    if (!laTanBinh)
                    {
                        string[] cacCot = tatCa ? ThangNames
                            : chiSoThang < ThangNames.Length ? new[] { ThangNames[chiSoThang] }
                            : throw new InvalidOperationException(
                                "Dữ liệu tháng không hợp lệ.");
                        string gan = string.Join(", ", cacCot.Select(c => $"[{c}] = NULL"));
                        cmd.CommandText =
                            $"UPDATE [{Module_CheDoDoiTuong.ThiDuaThang(CheDoDoiTuong.CBCS)}] SET {gan}";
                        cmd.ExecuteNonQuery();
                    }
                    else
                    {
                        string[] cacCotTb = ThangNamesTanBinh;
                        if (!tatCa && chiSoThang >= cacCotTb.Length)
                            throw new InvalidOperationException(
                                "Dữ liệu tuần/tháng không hợp lệ.");
                        string gan = string.Join(", ",
                            (tatCa ? cacCotTb : new[] { cacCotTb[chiSoThang] }).Select(c => $"[{c}] = NULL"));
                        cmd.CommandText =
                            $"UPDATE [{Module_CheDoDoiTuong.BangThiDuaThang}] " +
                            $"SET {gan}";
                        cmd.ExecuteNonQuery();
                        using var cmdReset = cn.CreateCommand();
                        cmdReset.Transaction = tran;
                        cmdReset.CommandText =
                        $@"UPDATE [{Module_CheDoDoiTuong.BangThiDuaThang}]
                          SET TS_Loai1 = NULL,
                              TS_Loai2 = NULL,
                              TS_Loai3 = NULL,
                              TS_Loai4 = NULL";
                        cmdReset.ExecuteNonQuery();
                    }
                    tran.Commit();
                }
                catch
                {
                    tran.Rollback();
                    throw;
                }
                // ================= NHẬT KÝ =================
                Module_NhatKy.GhiNhatKy(
                    Module_TaiKhoan.TenTaiKhoan_RAM,
                    "Xóa dữ liệu thi đua",
                    $"Mục: {tenHienThi}");
                // ================= LOAD LẠI FORM =================
                if (_parentThiDuaCaNhan != null &&
                    !_parentThiDuaCaNhan.IsDisposed)
                {
                    if (laTanBinh)
                        _parentThiDuaCaNhan.LoadThongKe_TanBinh();
                    else
                        _parentThiDuaCaNhan.CapNhatThiDuaCaNhan();
                }
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi khi xóa dữ liệu:\n" + ex.Message,
                    Module_HeThong.TieuDe_Loi,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                if (!IsDisposed &&
                    kryptonButton_XoaDuLieuThangThongKe != null)
                {
                    kryptonButton_XoaDuLieuThangThongKe.Enabled = true;
                }
            }
        }
    }
}