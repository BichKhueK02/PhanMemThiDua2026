///TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026
namespace PhanMemThiDua2026
{
    /// <summary>Họ tên / Đơn vị / Tình trạng mới nhất của 1 người theo trang nguồn (đã đối chiếu Form6).</summary>
    public readonly record struct ThongTinNguoiKhenThuong(string? HoVaTen, string? DonVi, string? TinhTrang);

    /// <summary>
    /// Trang danh sách mở Form35 (Form34 = khen thưởng hiện hành, Form64 = tệp năm cũ): Form35 chỉ cần 3 việc này
    /// nên 2 trang dùng chung 1 Form35, không còn bản sao riêng cho năm cũ.
    /// </summary>
    public interface INguonChiTietKhenThuong
    {
        bool IsDisposed { get; }
        ThongTinNguoiKhenThuong? LayThongTinNguoi(string soHieu);
        Task ReloadDuLieu();
        /// <summary>Form35 đã ghi giấy khen vào tệp: trang nguồn đánh dấu để các trang khác đọc lại tệp.</summary>
        void BaoDaThayDoi();
    }
}
