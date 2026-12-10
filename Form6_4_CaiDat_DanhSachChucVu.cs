///TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026 - https://github.com/BichKhueK02/PhanMemThiDua2026
namespace PhanMemThiDua2026
{
    /// <summary>Quản lý danh sách chức vụ: cùng form với danh sách đơn vị, bật chế độ chức vụ (xem <see cref="Form6_2_CaiDat_DanhSachDonVi"/>).</summary>
    // Chỉ có mã (giao diện kế thừa Form6_2): không cho Visual Studio mở trình thiết kế (sẽ tự sinh InitializeComponent rỗng + .resx)
    [System.ComponentModel.DesignerCategory("Code")]
    public sealed class Form6_4_CaiDat_DanhSachChucVu : Form6_2_CaiDat_DanhSachDonVi
    {
        public Form6_4_CaiDat_DanhSachChucVu() : base(true) { }
    }
}
