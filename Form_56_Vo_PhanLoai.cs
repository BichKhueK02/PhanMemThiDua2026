using System.Diagnostics;
namespace PhanMemThiDua2026
{
    //TrungKien- Yeu Meo Cam - https://github.com/BichKhueK02/PhanMemThiDua2026
    // =====================================================================================================
    //  Form_56_Vo_PhanLoai = "vỏ" trang Dữ liệu (nút "Dữ liệu" ở Form_02_HeThong_KhungChinh), chứa 2 tab:
    //    Tab 1: "Xét thi đua tháng" / "Xét thi đua năm" (theo chế độ đang dùng)  -> Form_06_PhanLoai_DanhSach (phân loại thi đua)
    //    Tab 2: "Xét thi đua Ba nhất"                                         -> Form_55_Vo_BaNhat (Form_42_BaNhat_QuanLy/Form_44_BaNhat_SoVang)
    //
    //  - Chuyển tab chỉ là Show/Hide 2 form đã nằm sẵn trong RAM (cùng cách Form_55_Vo_BaNhat chuyển Form_42_BaNhat_QuanLy/Form_44_BaNhat_SoVang).
    //  - Form_06_PhanLoai_DanhSach dựng ngay trong hàm khởi tạo (Form_02_HeThong_KhungChinh dựng sẵn Form_56_Vo_PhanLoai trong kho như đã làm với Form_06_PhanLoai_DanhSach trước đây).
    //  - Form_55_Vo_BaNhat dựng lúc rảnh do Form_06_PhanLoai_DanhSach lên lịch (ChuanBiTruocVoBaNhatAsync) hoặc lúc bấm tab Ba nhất lần đầu.
    //  - Các trang đè lên (Form_60_PhanLoai_NhapCBCS, Form_26_PhanLoai_PhanTichQuanSo, Form_28_PhanLoai_TrungTen, Form_29_PhanLoai_CBCSTrongDienQuanLy, Form_30_PhanLoai_TraCuuThiDuaGanDay) vẫn nằm trong PanelContainer của Form_02_HeThong_KhungChinh như cũ;
    //    khi đóng chúng gọi Form_06_PhanLoai_DanhSach.HienLaiTrangPhanLoai() để hiện lại đúng Form_56_Vo_PhanLoai.
    // =====================================================================================================
    public partial class Form_56_Vo_PhanLoai : Form
    {
        private enum Tab { XetThiDua, BaNhat }
        private static readonly Font _fontThuong = new("Segoe UI", 12F);
        private static readonly Font _fontDam = new("Segoe UI", 12F, FontStyle.Bold);
        private static readonly Color _mauNen = Color.FromArgb(192, 192, 255);
        private static readonly Color _mauTabChon = Color.FromArgb(245, 243, 255);
        private readonly Form_06_PhanLoai_DanhSach _f6;
        private Form_55_Vo_BaNhat? _f55;
        private Tab _tab = Tab.XetThiDua;
        public Form_56_Vo_PhanLoai()
        {
            InitializeComponent();
            _f6 = new Form_06_PhanLoai_DanhSach
            {
                TopLevel = false,
                FormBorderStyle = FormBorderStyle.None,
                Dock = DockStyle.Fill
            };
            panelContent.Controls.Add(_f6);
            _f6.Visible = true;                       // form con không tự hiện: Load chạy khi Form_56_Vo_PhanLoai hiện
            _f6.CheDoXetThiDuaDaNap += CapNhatNhanTab;
            VisibleChanged += (s, e) => { if (Visible) CapNhatNhanTab(); };
            // Biểu tượng tự vẽ cho 2 tab: cờ đỏ (xét thi đua) / sao vàng (Ba nhất). Vẽ 28 px, menu tự co về 22 px theo DPI.
            menuStrip1.ImageScalingSize = new Size(22, 22);
            xetThiDua_ToolStripMenuItem.Image = Module_BieuTuongTabDuLieu.VeCoDo(28);
            xetThiDuaBaNhat_ToolStripMenuItem.Image = Module_BieuTuongTabDuLieu.VeSaoVang(28);
            xetThiDua_ToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.SizeToFit;
            xetThiDuaBaNhat_ToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.SizeToFit;
            Disposed += (s, e) =>
            {
                xetThiDua_ToolStripMenuItem.Image?.Dispose();
                xetThiDuaBaNhat_ToolStripMenuItem.Image?.Dispose();
            };
            CapNhatNhanTab();
        }
        // ===================== CẦU NỐI CHO Form_02_HeThong_KhungChinh (trước đây gọi thẳng Form_06_PhanLoai_DanhSach) =====================
        /// <summary>Trang Xét thi đua (Form_06_PhanLoai_DanhSach) nằm trong vỏ này.</summary>
        internal Form_06_PhanLoai_DanhSach TrangXetThiDua => _f6;
        internal bool DaLoadDuLieu => _f6.DaLoadDuLieu;
        internal Task NapTruocDuLieuAsync() => _f6.NapTruocDuLieuAsync();
        /// <summary>Form_02_HeThong_KhungChinh gọi ngay trước lần Show đầu tiên: đặt đúng cỡ vùng chứa rồi dựng sẵn cửa sổ con của Form_06_PhanLoai_DanhSach.</summary>
        internal void ChuanBiHienLanDau(Rectangle vungChua)
        {
            if (IsDisposed) return;
            if (vungChua.Width > 0 && vungChua.Height > 0)
            {
                Bounds = vungChua;
                PerformLayout();
            }
            _f6.ChuanBiHienLanDau(panelContent.ClientRectangle);
        }
        // ===================== TAB =====================
        private void CapNhatNhanTab()
        {
            if (IsDisposed) return;
            if (InvokeRequired && IsHandleCreated) { BeginInvoke(new Action(CapNhatNhanTab)); return; }
            xetThiDua_ToolStripMenuItem.Text = _f6.LaCheDoXetNam ? "Xét thi đua năm" : "Xét thi đua tháng";
            DatKieuTab(xetThiDua_ToolStripMenuItem, _tab == Tab.XetThiDua);
            DatKieuTab(xetThiDuaBaNhat_ToolStripMenuItem, _tab == Tab.BaNhat);
        }
        private static void DatKieuTab(ToolStripMenuItem muc, bool chon)
        {
            muc.Font = chon ? _fontDam : _fontThuong;
            muc.BackColor = chon ? _mauTabChon : _mauNen;
        }
        private void DatTieuDeFormChinh(string tieuDe)
        {
            var formCha = Application.OpenForms.OfType<Form_02_HeThong_KhungChinh>().FirstOrDefault();
            if (formCha == null || formCha.IsDisposed) return;
            formCha.CapNhatTieuDe(tieuDe);
        }
        /// <summary>Hiện tab 1 (Form_06_PhanLoai_DanhSach) NGAY, ẩn tab Ba nhất.</summary>
        public void MoTabXetThiDua()
        {
            if (IsDisposed) return;
            _tab = Tab.XetThiDua;
            Module_ChuyenTrangMuot.Chuyen(panelContent, _f6);
            CapNhatNhanTab();
            DatTieuDeFormChinh("Trang phân loại thi đua");
        }
        /// <summary>Hiện tab 2 (Form_55_Vo_BaNhat: Ba nhất / Sổ vàng) NGAY, dữ liệu nạp nền.</summary>
        public async Task MoTabBaNhatAsync()
        {
            if (IsDisposed) return;
            if (!_f6.CoDuLieuChoBaNhat()) return;       // CSDL trống: báo như nút "Thi đua Ba nhất" cũ
            Module_DoHieuNang.BatDau("Mở trang Ba Nhất (Form_55_Vo_BaNhat/Form_42_BaNhat_QuanLy)", toiDaMs: 5000);
            var f55 = _f55;
            bool daCo = f55 != null && !f55.IsDisposed;
            if (!daCo) f55 = TaoVoBaNhatAn();             // chưa kịp dựng sẵn: Form_55_Vo_BaNhat.Load hiện khung chờ rồi dựng Form_42_BaNhat_QuanLy
            else f55!.DanhDauCanNapLai();               // đã nạp sẵn: đồng bộ NỀN với Loại 1 vừa sửa ở Form_06_PhanLoai_DanhSach
            _tab = Tab.BaNhat;
            using (Module_DoHieuNang.Doan("Ba Nhất: Show Form_55_Vo_BaNhat (chuyển tab)"))
                Module_ChuyenTrangMuot.Chuyen(panelContent, f55!);
            using (Module_DoHieuNang.Doan("Form_56_Vo_PhanLoai: CapNhatNhanTab")) CapNhatNhanTab();
            using (Module_DoHieuNang.Doan("Form_56_Vo_PhanLoai: DatTieuDe")) DatTieuDeFormChinh("Hệ thống quản lý phong trào thi đua Ba Nhất");
            if (daCo) await f55!.MoQuanLyBaNhatAsync();       // lần đầu Show đã chạy Form_55_Vo_BaNhat.Load; gọi lại chỉ gộp vào lượt nạp đang chạy
        }
        /// <summary>Form_55_Vo_BaNhat đã có (dựng sẵn / đã mở), chưa có thì null.</summary>
        internal Form_55_Vo_BaNhat? LayVoBaNhatHienCo()
        {
            var f = _f55;
            return f != null && !f.IsDisposed ? f : null;
        }
        /// <summary>Tạo Form_55_Vo_BaNhat ở trạng thái ẨN trong vùng nội dung của tab (chưa Show => chưa vẽ, chưa chạy Load).</summary>
        internal Form_55_Vo_BaNhat TaoVoBaNhatAn()
        {
            var f = new Form_55_Vo_BaNhat
            {
                TopLevel = false,
                FormBorderStyle = FormBorderStyle.None,
                Dock = DockStyle.Fill
            };
            // Đặt sẵn đúng cỡ vùng chứa (form ẩn không được Dock dàn trang): Form_42_BaNhat_QuanLy dựng bên trong khỏi phải bố trí lại lần 2
            Rectangle r = panelContent.ClientRectangle;
            if (r.Width > 0 && r.Height > 0) f.Bounds = r;
            panelContent.Controls.Add(f);
            _f55 = f;
            return f;
        }
        private void xetThiDua_ToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            try { MoTabXetThiDua(); }
            catch (Exception ex) { BaoLoi("Không thể mở trang xét thi đua.", ex); }
        }
        private async void xetThiDuaBaNhat_ToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            try { await MoTabBaNhatAsync(); }
            catch (Exception ex) { BaoLoi("Không thể mở trang xét thi đua Ba nhất.", ex); }
        }
        private void BaoLoi(string thongBao, Exception ex)
        {
            if (IsDisposed) return;
            Debug.WriteLine("[Form_56_Vo_PhanLoai] " + ex);
            MessageBox.Show(this, thongBao + "\n\n" + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
