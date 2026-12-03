namespace PhanMemThiDua2026
{
    public static class Module_PhimTat
    {
        private static DateTime _lastKeyTime = DateTime.MinValue;
        private const int KEY_DELAY_MS = 200; // Tăng nhẹ lên 200ms để chống spam click nút an toàn hơn
        public static bool XuLy(
            Keys keyData,
            Action? actionLamMoi = null,
            Action? actionLuu_TinhToan = null,
            Action? actionXuatExcel = null,
            Action? actionTimKiem = null,
            Action? actionDongForm = null,
            Action? actionThemMoi = null,
            Action? actionSua = null,
            Action? actionXoa = null,
            Action? actionInAn = null,
            Action? actionTroGiup = null,
            Action? actionSelectAll = null,
            Action? actionHuyThaoTac = null,
            Action? actionXacNhan = null
            )
        {
            // ĐÃ XÓA CHẶN KEY Ở ĐÂY ĐỂ TRẢ LẠI TỐC ĐỘ GÕ CHỮ 100% CHO NGƯỜI DÙNG
            Keys key = keyData & Keys.KeyCode;
            Keys modifier = keyData & Keys.Modifiers;
            try
            {
                if (modifier == Keys.None)
                {
                    switch (key)
                    {
                        case Keys.F1: return Invoke(actionTroGiup);
                        case Keys.F2: return Invoke(actionSua);
                        case Keys.F5: return Invoke(actionLamMoi);
                        case Keys.Delete: return Invoke(actionXoa);
                        case Keys.Escape: return Invoke(actionDongForm);
                        case Keys.Enter: return Invoke(actionXacNhan);
                    }
                }
                if (modifier == Keys.Control)
                {
                    switch (key)
                    {
                        case Keys.A: return Invoke(actionSelectAll);
                        case Keys.Z: return Invoke(actionHuyThaoTac);
                        case Keys.N: return Invoke(actionThemMoi);
                        case Keys.S: return Invoke(actionLuu_TinhToan);
                        case Keys.D: return Invoke(actionXoa);
                        case Keys.E: return Invoke(actionXuatExcel);
                        case Keys.F: return Invoke(actionTimKiem);
                        case Keys.P: return Invoke(actionInAn);
                    }
                }
                if (modifier == Keys.Alt)
                {
                    switch (key)
                    {
                        case Keys.F4: return Invoke(actionDongForm);
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Lỗi Module Phím Tắt [{keyData}]: {ex.Message}");
                return true;
            }
            // Nếu không trúng phím tắt nào -> lập tức trả về false để hệ điều hành lo việc gõ chữ
            return false;
        }    
        // ===== CHUYỂN PHÍM TẮT VÀO TRANG ĐANG XEM =====
        // Các trang là form con nhúng: ProcessCmdKey / phím tắt menu của trang chỉ chạy khi con trỏ nhập nằm TRONG trang.
        // Vừa bấm menu trái, thanh trên hay nút chuyển tab thì con trỏ nhập ở ngoài => cửa sổ chính phải chuyển phím vào.
        private static bool _dangChuyenPhim;
        /// <summary>Gọi trong ProcessCmdKey của cửa sổ chính. true = trang đang xem đã nhận và xử lý phím.</summary>
        public static bool ChuyenVaoTrangDangXem(ref Message msg, Keys keyData, Control vungTrang)
        {
            if (_dangChuyenPhim || !LaPhimLenhChung(keyData)) return false;
            Form? trang = TimTrangTrenCung(vungTrang);
            // Con trỏ nhập đã ở trong trang: trang đã được nhận phím theo đường bình thường rồi
            if (trang == null || !trang.IsHandleCreated || !trang.Enabled || trang.ContainsFocus) return false;
            Message banSao = msg;
            banSao.HWnd = trang.Handle;   // ToolStripManager dựa vào HWnd để tìm đúng menu của trang
            _dangChuyenPhim = true;       // phím trang không dùng sẽ nổi ngược lên cửa sổ chính: không chuyển lần nữa
            try { return trang.PreProcessMessage(ref banSao); }
            finally { _dangChuyenPhim = false; }
        }
        // Chỉ F1..F12 và Ctrl / Ctrl+Shift (trừ chọn tất cả, chép, cắt, dán, hoàn tác).
        // Delete, Enter, Esc, phím chữ phụ thuộc ô đang chọn nên không chuyển.
        private static bool LaPhimLenhChung(Keys keyData)
        {
            Keys phim = keyData & Keys.KeyCode;
            Keys boTro = keyData & Keys.Modifiers;
            if ((boTro & Keys.Alt) != 0) return false;
            if (phim >= Keys.F1 && phim <= Keys.F12) return true;
            if ((boTro & Keys.Control) == 0) return false;
            if (phim is Keys.ControlKey or Keys.ShiftKey) return false;
            return boTro != Keys.Control || phim is not (Keys.A or Keys.C or Keys.V or Keys.X or Keys.Z or Keys.Insert);
        }
        // Trang đang nhìn thấy: form con trên cùng của vùng chứa, đi tiếp vào form con lồng bên trong (Form_200_PhanLoai_Vo -> Form_201_PhanLoai_DanhSach...)
        private static Form? TimTrangTrenCung(Control vung)
        {
            foreach (Control c in vung.Controls)   // thứ tự Controls = từ trên xuống dưới
            {
                if (!c.Visible) continue;
                if (c is Form f) return TimTrangTrenCung((Control)f) is { } con ? con : f;
                if (TimTrangTrenCung(c) is { } trongKhung) return trongKhung;
            }
            return null;
        }
        // HÀM GỌI (INVOKE) AN TOÀN VÀ CHỐNG SPAM
        private static bool Invoke(Action? action)
        {
            if (action == null) return false;
            // CHỈ CHỐNG SPAM KHI ĐÓ LÀ PHÍM TẮT ĐƯỢC GỌI
            if ((DateTime.Now - _lastKeyTime).TotalMilliseconds < KEY_DELAY_MS)
            {
                return true; // Vẫn "nuốt" phím tắt này để chống gọi hàm 2 lần liên tục, nhưng ko ảnh hưởng gõ chữ
            }
            _lastKeyTime = DateTime.Now;
            action.Invoke();
            return true;
        }
    }
}