///TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026
using Microsoft.Data.Sqlite;
namespace PhanMemThiDua2026
{
    //TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026
            // Lê Trung Kiên -  Yêu mèo cam
    public partial class Form6_10_CaiDat_TyLeBaNhat : Form
    {
        private readonly string _csdl2Path = Module_DanduongGPS.DuongDanCSDL2;
        public Form6_10_CaiDat_TyLeBaNhat()
        {
            InitializeComponent();
            Module_GoiY.Gan(btnLuu, "Lưu tỷ lệ % Ba nhất");
            Module_BieuTuongNut.ApDung(this);   // biểu tượng nút: Hiện đại = tự vẽ, Cổ điển = ảnh gốc nhúng trong exe
            Module_GiaoDien_6_10_CaiDat_TyLeBaNhat.ApDung(this);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            this.AcceptButton = btnLuu; // ✅ Enter = Thêm
            Load += Form6_10_CaiDat_TyLeBaNhat_Load;
            // Gắn sự kiện chặn phím chữ ngay trong Constructor (Cách làm của bạn rất hay)
            textBoxKrypton_TyLePhanTramBaNhat.KeyPress += txtTyLe_KeyPress;
        }
        private async void Form6_10_CaiDat_TyLeBaNhat_Load(object? sender, EventArgs e)
        {
            // Bỏ hàm KhoiTaoBangTyLeBaNhat() ở ngoài, gộp thẳng vào tiến trình nền của hàm Load để giao diện mượt hơn
            await LoadTyLeBaNhatAsync();
        }
        private async Task LoadTyLeBaNhatAsync()
        {
            try
            {
                string tyLe = await Task.Run(() =>
                {
                    // Thêm Mode=ReadWriteCreate để SQLite tự động sinh ra file nếu file chưa tồn tại
                    using var cn = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(_csdl2Path));
                    cn.Open();
                    using (var cmd = cn.CreateCommand())
                    {
                        cmd.CommandText = $@"
                            CREATE TABLE IF NOT EXISTS [{Module_CheDoDoiTuong.BangQuyDinhTyLeBaNhat}]
                            (
                                ID INTEGER PRIMARY KEY,
                                TyLe TEXT NOT NULL
                            );
                            INSERT OR IGNORE INTO [{Module_CheDoDoiTuong.BangQuyDinhTyLeBaNhat}](ID, TyLe)
                            VALUES(1, '');
                            ";
                        cmd.ExecuteNonQuery();
                    }
                    using var cmdLoad = cn.CreateCommand();
                    cmdLoad.CommandText = $"SELECT TyLe FROM [{Module_CheDoDoiTuong.BangQuyDinhTyLeBaNhat}] WHERE ID = 1;";
                    object? obj = cmdLoad.ExecuteScalar();
                    if (obj == null || obj == DBNull.Value) return "";
                    string? value = obj.ToString();
                    if (string.IsNullOrWhiteSpace(value)) return "";
                    try
                    {
                        return Module_BaoMatAES.GiaiMa(value);
                    }
                    catch
                    {
                        return ""; // Trả về rỗng nếu AES đổi key
                    }
                });
                textBoxKrypton_TyLePhanTramBaNhat.Text = tyLe;
                // Đưa con trỏ về cuối chuỗi
                textBoxKrypton_TyLePhanTramBaNhat.SelectionStart = textBoxKrypton_TyLePhanTramBaNhat.TextLength;
                textBoxKrypton_TyLePhanTramBaNhat.SelectionLength = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không thể đọc dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        // Lê Trung Kiên -  Yêu mèo cam
        private async void btnLuu_Click(object? sender, EventArgs e)
        {
            string text = textBoxKrypton_TyLePhanTramBaNhat.Text.Trim();
            if (!int.TryParse(text, out int tyLe) || tyLe < 0 || tyLe > 100)
            {
                MessageBox.Show("Vui lòng nhập một số nguyên từ 0 đến 100.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxKrypton_TyLePhanTramBaNhat.Focus();
                textBoxKrypton_TyLePhanTramBaNhat.SelectAll();
                return;
            }
            await SaveTyLeBaNhatAsync(tyLe);
        }
        private async Task SaveTyLeBaNhatAsync(int tyLe)
        {
            string textGoc = btnLuu.Values.Text;
            btnLuu.Enabled = false;
            btnLuu.Values.Text = "Đang lưu...";
            try
            {
                await Task.Run(() =>
                {
                    using var cn = new SqliteConnection(Module_KetNoiCSDL.ChuoiKetNoi(_csdl2Path));
                    cn.Open();
                    using var tran = cn.BeginTransaction();
                    try
                    {
                        using var cmd = cn.CreateCommand();
                        cmd.Transaction = tran;
                        cmd.CommandText = $@"CREATE TABLE IF NOT EXISTS [{Module_CheDoDoiTuong.BangQuyDinhTyLeBaNhat}](    ID INTEGER PRIMARY KEY,    TyLe TEXT NOT NULL);INSERT INTO [{Module_CheDoDoiTuong.BangQuyDinhTyLeBaNhat}](ID, TyLe)VALUES(1, @TyLe)ON CONFLICT(ID)DO UPDATE SET TyLe=excluded.TyLe;";
                        cmd.Parameters.AddWithValue("@TyLe", Module_BaoMatAES.MaHoa(tyLe.ToString()));
                        cmd.ExecuteNonQuery();
                        tran.Commit();
                    }
                    catch
                    {
                        tran.Rollback();
                        throw;
                    }
                });
                Module_NhatKy.GhiNhatKy(Module_TaiKhoan.TenTaiKhoan_RAM, "Cập nhật tỷ lệ Ba nhất", $"Tỷ lệ mới: {tyLe}%");
                // 1. Nếu lưu DB xong, đổi chữ hiển thị báo thành công
                btnLuu.Values.Text = "Lưu thành công!";
                // 2. Dừng lại chờ theo đúng yêu cầu
                await Task.Delay(200);
                // ⭐ THÊM 2 DÒNG NÀY ĐỂ FORM TỰ ĐÓNG:
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                // Chỉ khi nào lỗi mới quăng MessageBox ra
                MessageBox.Show(ex.Message, "Không thể lưu dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // Cuối cùng (dù thành công hay lỗi), luôn trả lại trạng thái gốc cho nút bấm
                btnLuu.Enabled = true;
                btnLuu.Values.Text = textGoc;
            }
        }
        private void txtTyLe_KeyPress(object? sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}
