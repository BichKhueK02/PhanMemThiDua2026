// TÓM TẮT MODULE Module_BangKhenThuong (tự sinh bằng công cụ quét Roslyn E:\25. TomTatModule, không sửa tay, chạy lại công cụ để cập nhật)
// Khai báo: Module_BangKhenThuong (static class), Module_GhiChuKhenThuong (static class)
// Được dùng ở 12 tệp: 5 form, 7 module.
//    Các form gọi: Form4_2_KhenThuong_CaNhan, Form4_3_KhenThuong_TapThe, Form4_4_KhenThuong_CaNhanNamCu, Form4_5_KhenThuong_TapTheNamCu,
//       Form4_6_KhenThuong_ChiTiet
//    Các module gọi: Module_CheDoDoiTuong, Module_DongBo, Module_GiaoDien_4_3_KhenThuong_TapThe, Module_GiaoDien_4_5_KhenThuong_TapTheNamCu,
//       Module_HoTroLuuDataTheoNamCu, Module_SaoLuuKhoiPhucKhenThuong, Module_XuatBienBan
//
// 1. Hàm DamBao được gọi ở 6 tệp:
//    - Form4_2_KhenThuong_CaNhan, trong hàm: DocDanhSachKhenThuongToanBoDTO, TaiDanhSachTuCSDL
//    - Form4_4_KhenThuong_CaNhanNamCu, trong hàm: TaiDanhSachTuCSDL
//    - Form4_6_KhenThuong_ChiTiet, trong hàm: LamNongLuoiAsync, ReloadDuLieuGiayKhen_CuaMotNguoiAsync, kryptonButton_Them_Click
//    - Module_DongBo, trong hàm: ChayMotLan
//    - Module_SaoLuuKhoiPhucKhenThuong, trong hàm: LuuVaoDatabase
//    - Module_XuatBienBan, trong hàm: DocGiayKhen
//
// 2. Hàm DamBaoTapThe được gọi ở 2 tệp:
//    - Form4_3_KhenThuong_TapThe, trong hàm: KiemTraVaTaoBangThongKeKhenThuongTapThe
//    - Module_SaoLuuKhoiPhucKhenThuong, trong hàm: LuuVaoDatabase
//
// 3. Hàm DamBaoTrongTep được gọi ở 2 tệp:
//    - Module_CheDoDoiTuong, trong hàm: DamBaoBang
//    - Module_HoTroLuuDataTheoNamCu, trong hàm: LuuTruDuLieuKhenThuongToanDienNam
//
// 4. Hằng Module_GhiChuKhenThuong.TenCombo được dùng ở 2 tệp:
//    - Module_GiaoDien_4_3_KhenThuong_TapThe, trong hàm: BoTronCacCombo, DinhTheNhapLieu
//    - Module_GiaoDien_4_5_KhenThuong_TapTheNamCu, trong hàm: BoTronCacCombo, DinhTheNhapLieu
//
// 5. Hàm Module_GhiChuKhenThuong.ThayONhap được gọi ở 2 tệp:
//    - Form4_3_KhenThuong_TapThe, trong hàm: khởi tạo
//    - Form4_5_KhenThuong_TapTheNamCu, trong hàm: khởi tạo
//
// 6. Hàm XoaBoDem được gọi ở 1 tệp:
//    - Module_CheDoDoiTuong, trong hàm: XoaBoDemDamBao
// HẾT TÓM TẮT MODULE Module_BangKhenThuong
// Tệp gộp (2026-11-30) từ 2 module: Module_BangKhenThuong, Module_GhiChuKhenThuong. Mỗi phần sau phần đầu bắt đầu bằng dòng "═══ Phần gộp từ ...".
using Microsoft.Data.Sqlite;
using System.Diagnostics;
namespace PhanMemThiDua2026
{
    /// <summary>
    /// Lược đồ DUY NHẤT của 3 bảng khen thưởng (CSDL4 + tệp năm cũ KhenThuong_*_Nam*.db), cho CẢ 3 CHẾ ĐỘ:
    ///   người được khen : ThongKe_DuocKhenThuong_CBCS / _TanBinh / _HocVien
    ///   giấy khen       : ThongKe_GiayKhen_CBCS / _TanBinh / _HocVien
    ///   tập thể         : ThongKe_KhenThuongTapThe_CBCS / _TanBinh / _HocVien
    /// (tên bảng: Module_CheDoDoiTuong). Khớp cột Module_SaoLuuKhoiPhucKhenThuong sao lưu/khôi phục.
    /// Mọi nơi gọi DamBao: chưa có bảng thì tạo đủ cột, bảng cũ (CSDL phát hành trước) thiếu cột thì bổ sung.
    /// Không bao giờ đụng dữ liệu đã có. Không truyền chế độ => chế độ đang chạy.
    /// </summary>
    internal static class Module_BangKhenThuong
    {
        private static readonly string[] CotBangTong = { "HoVaTen", "SoHieu", "DonVi", "TinhTrang", "SoLuong_Khen", "GhiChu_Khen" };
        private static readonly string[] CotGiayKhen = { "HoVaTen", "SoHieu", "DonVi", "TinhTrang", "HinhThuc_Khen", "QuyetDinh_Khen",
            "NgayCapQD_Khen", "DonVi_Khen", "VeViec_Khen", "TienThuong", "NgayCapPhat", "CanBoCapPhat", "GhiChu_Khen" };
        private static readonly string[] CotTapThe = { "STT", "TenTapThe", "HinhThuc_KhenThuong", "DonVi_CapKhenThuong", "SoQuyetDinh",
            "NgayQuyetDinh", "NguoiKy", "NoiDung_KhenThuong", "TienThuong", "NgayCapPhat", "CanBoCapPhat", "NguoiDaiDienNhan", "GhiChu" };

        // Cùng cấu trúc với bảng CBCS đang có trong CSDL mẫu (ID INTEGER NOT NULL, PRIMARY KEY AUTOINCREMENT)
        private static string LenhTaoBangTong(string ten) => $@"CREATE TABLE IF NOT EXISTS ""{ten}"" (
            ""ID"" INTEGER NOT NULL, ""HoVaTen"" TEXT, ""SoHieu"" TEXT, ""DonVi"" TEXT, ""TinhTrang"" TEXT,
            ""SoLuong_Khen"" TEXT, ""GhiChu_Khen"" TEXT, PRIMARY KEY(""ID"" AUTOINCREMENT));";
        private static string LenhTaoGiayKhen(string ten) => $@"CREATE TABLE IF NOT EXISTS ""{ten}"" (
            ""ID"" INTEGER NOT NULL, ""HoVaTen"" TEXT, ""SoHieu"" TEXT, ""DonVi"" TEXT, ""TinhTrang"" TEXT,
            ""HinhThuc_Khen"" TEXT, ""QuyetDinh_Khen"" TEXT, ""NgayCapQD_Khen"" TEXT, ""DonVi_Khen"" TEXT, ""VeViec_Khen"" TEXT,
            ""TienThuong"" TEXT, ""NgayCapPhat"" TEXT, ""CanBoCapPhat"" TEXT, ""GhiChu_Khen"" TEXT, PRIMARY KEY(""ID"" AUTOINCREMENT));";
        // Tập thể: giữ đúng lược đồ Form4_3_KhenThuong_TapThe xưa nay vẫn tạo (ID INTEGER PRIMARY KEY - là rowid nên tự tăng khi chèn NULL)
        private static string LenhTaoTapThe(string ten) => $@"CREATE TABLE IF NOT EXISTS ""{ten}"" (
            ""ID"" INTEGER, ""STT"" INTEGER, ""TenTapThe"" TEXT, ""HinhThuc_KhenThuong"" TEXT, ""DonVi_CapKhenThuong"" TEXT,
            ""SoQuyetDinh"" TEXT, ""NgayQuyetDinh"" TEXT, ""NguoiKy"" TEXT, ""NoiDung_KhenThuong"" TEXT, ""TienThuong"" TEXT,
            ""NgayCapPhat"" TEXT, ""CanBoCapPhat"" TEXT, ""NguoiDaiDienNhan"" TEXT, ""GhiChu"" TEXT, PRIMARY KEY(""ID""));";

        /// <summary>Tạo/bổ sung cột cho 2 bảng cá nhân (người + giấy khen). Gọi được trong hoặc ngoài giao dịch; an toàn gọi nhiều lần.</summary>
        public static void DamBao(SqliteConnection conn, SqliteTransaction? tran = null) => DamBao(conn, tran, Module_CheDoDoiTuong.Hien);
        public static void DamBao(SqliteConnection conn, SqliteTransaction? tran, CheDoDoiTuong c)
        {
            string tong = Module_CheDoDoiTuong.KhenThuongNguoi(c), gk = Module_CheDoDoiTuong.GiayKhen(c);
            DamBaoMotBang(conn, tran, tong, LenhTaoBangTong(tong), CotBangTong);
            DamBaoMotBang(conn, tran, gk, LenhTaoGiayKhen(gk), CotGiayKhen);
        }
        /// <summary>Bảng khen thưởng tập thể . Bảng cũ thiếu cột thì bổ sung; ID NULL (lỗi chèn cũ) thì vá = rowid.</summary>
        public static void DamBaoTapThe(SqliteConnection conn, SqliteTransaction? tran = null) => DamBaoTapThe(conn, tran, Module_CheDoDoiTuong.Hien);
        public static void DamBaoTapThe(SqliteConnection conn, SqliteTransaction? tran, CheDoDoiTuong c)
        {
            string ten = Module_CheDoDoiTuong.KhenThuongTapThe(c);
            DamBaoMotBang(conn, tran, ten, LenhTaoTapThe(ten), CotTapThe);
            using var vaId = new SqliteCommand($@"UPDATE ""{ten}"" SET ID = rowid WHERE ID IS NULL;", conn, tran);
            vaId.ExecuteNonQuery();
        }
        /// <summary>Cả 3 bảng khen thưởng của chế độ <paramref name="c"/>.</summary>
        public static void DamBaoTatCa(SqliteConnection conn, SqliteTransaction? tran, CheDoDoiTuong c)
        {
            DamBao(conn, tran, c);
            DamBaoTapThe(conn, tran, c);
        }

        private static readonly HashSet<string> _daDamBaoTep = new(StringComparer.OrdinalIgnoreCase);
        /// <summary>
        /// Bảo đảm đủ 3 bảng khen thưởng của chế độ trong tệp CSDL4 (CSDL phát hành trước chưa có bảng Tân binh/Học viên,
        /// hoặc bảng CBCS thiếu cột). Mỗi tệp + chế độ chỉ chạy 1 lần mỗi phiên; lỗi (CSDL đang khóa) thì lần sau thử lại.
        /// </summary>
        public static void DamBaoTrongTep(string? csdl4, CheDoDoiTuong c)
        {
            if (string.IsNullOrWhiteSpace(csdl4) || !File.Exists(csdl4)) return;
            string khoa = c + "|" + csdl4;
            lock (_daDamBaoTep)
            {
                if (_daDamBaoTep.Contains(khoa)) return;
                try
                {
                    using var cn = new SqliteConnection(new SqliteConnectionStringBuilder { DataSource = csdl4, DefaultTimeout = 10 }.ToString());
                    cn.Open();
                    using var tran = cn.BeginTransaction();
                    DamBaoTatCa(cn, tran, c);
                    tran.Commit();
                    _daDamBaoTep.Add(khoa);
                }
                catch (Exception ex) { Debug.WriteLine($"[Module_BangKhenThuong.DamBaoTrongTep {c}] " + ex.Message); }
            }
        }
        /// <summary>Quên trạng thái "đã bảo đảm" (khôi phục/chuyển giao ghi đè tệp CSDL).</summary>
        public static void XoaBoDem() { lock (_daDamBaoTep) _daDamBaoTep.Clear(); }

        private static void DamBaoMotBang(SqliteConnection conn, SqliteTransaction? tran, string tenBang, string lenhTao, string[] cacCot)
        {
            // Bảng cũ thiếu cột thì thêm trước theo đúng lệnh tạo
            Module_DamBaoCauTruc.BoSungCotThieu(conn, tran, new[] { lenhTao }, tenBang, null);
            using (var cmdTao = new SqliteCommand(lenhTao, conn, tran))
                cmdTao.ExecuteNonQuery();
            var coSan = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            using (var cmdCot = new SqliteCommand($@"PRAGMA table_info(""{tenBang}"");", conn, tran))
            using (var rd = cmdCot.ExecuteReader())
                while (rd.Read()) coSan.Add(rd.GetString(1));
            foreach (string cot in cacCot)
            {
                if (coSan.Contains(cot)) continue;
                string kieu = cot == "STT" ? "INTEGER" : "TEXT";
                using var cmdThem = new SqliteCommand($@"ALTER TABLE ""{tenBang}"" ADD COLUMN ""{cot}"" {kieu};", conn, tran);
                cmdThem.ExecuteNonQuery();
            }
        }
    }
}

// ════════════════════ Phần gộp từ Module_GhiChuKhenThuong.cs (2026-11-30) ════════════════════
namespace PhanMemThiDua2026
{
    // =====================================================================================
    //  Ô "GHI CHÚ" DẠNG COMBOBOX CHO Form4_3_KhenThuong_TapThe / Form4_5_KhenThuong_TapTheNamCu (khen thưởng tập thể)
    //  - Designer vẫn giữ kryptonTextBox_GhiChu; lúc chạy ô này được thay bằng 1 ComboBox (Name = "comboBox_GhiChu")
    //    đặt đúng ô lưới cũ, cùng TabIndex. Ô cũ gỡ khỏi bố cục và giải phóng cùng ComboBox.
    //  - 3 giá trị: rỗng | "Đã dùng để xét phân loại tổng kết năm <năm>" | "Chưa dùng để xét tổng kết năm <năm>"
    //    với <năm> = năm hệ thống lưu trong CSDL (Module_HeThong.LayNamHeThong).
    //  - Kiểu DropDown (vẫn gõ được) => ghi chú tự do của bản ghi cũ vẫn hiện đủ, sửa rồi lưu không bị mất.
    //  - Phải gọi TRƯỚC Module_GiaoDien_4_3_KhenThuong_TapThe/51Web.ApDung (module giao diện đổi font + bo góc bằng OComboWebF12).
    // =====================================================================================
    internal static class Module_GhiChuKhenThuong
    {
        public const string TenCombo = "comboBox_GhiChu";
        public static string[] DanhSachGiaTri(int nam) =>
        [
            "",
            $"Đã dùng để xét phân loại tổng kết năm {nam}",
            $"Chưa dùng để xét tổng kết năm {nam}",
        ];
        /// <summary>Thay ô nhập ghi chú cũ bằng ComboBox cùng vị trí; trả về ComboBox mới.</summary>
        public static ComboBox ThayONhap(Control oCu)
        {
            var cb = new ComboBox
            {
                Name = TenCombo,
                DropDownStyle = ComboBoxStyle.DropDown,
                FormattingEnabled = true,
                Anchor = AnchorStyles.Left | AnchorStyles.Right,
                Margin = oCu.Margin,
                Font = oCu.Font,
                TabIndex = oCu.TabIndex,
                Width = oCu.Width,
            };
            cb.Items.AddRange(DanhSachGiaTri(Module_HeThong.LayNamHeThong()));
            var cha = oCu.Parent;
            if (cha is TableLayoutPanel tlp)
            {
                var vt = tlp.GetPositionFromControl(oCu);
                tlp.SuspendLayout();
                try
                {
                    tlp.Controls.Remove(oCu);
                    tlp.Controls.Add(cb, vt.Column, vt.Row);
                }
                finally { tlp.ResumeLayout(true); }
            }
            else if (cha != null)
            {
                int viTri = cha.Controls.GetChildIndex(oCu);
                cb.Location = oCu.Location;
                cha.Controls.Remove(oCu);
                cha.Controls.Add(cb);
                cha.Controls.SetChildIndex(cb, viTri);
            }
            oCu.Visible = false;
            cb.Disposed += (_, _) => oCu.Dispose();   // ô cũ đã rời cây control => form không tự giải phóng nó
            return cb;
        }
    }
}
