using System.Data;
using System.Drawing.Drawing2D;

namespace PhanMemThiDua2026
{
    // KÉO THẢ TỆP EXCEL dùng chung cho các trang có chức năng nạp Excel (thay cho bấm chuột phải -> chọn tệp).
    // - Gan(): bật nhận thả cho cả vùng (mọi control con, kể cả control thêm sau). Khi kéo 1 tệp .xlsx/.xlsm vào,
    //   phủ một lớp có hình CSDL xanh lá + lời nhắc "Thả tệp Excel vào đây"; thả xuống thì gọi xuLy(đường dẫn).
    // - ManHinhChuaCoDuLieu: khi chưa có dữ liệu, che lưới bằng hình CSDL + hướng dẫn nạp (cùng kiểu Form2_2).
    // Control đã tự bật AllowDrop từ trước (có kéo thả riêng) được giữ nguyên, không gắn thêm.
    internal static class Module_KeoThaExcel
    {
        /// <summary>Đúng 1 tệp .xlsx/.xlsm đang tồn tại thì trả về đường dẫn, ngược lại null.</summary>
        public static string? LayTepExcel(IDataObject? duLieu)
        {
            if (duLieu == null || !duLieu.GetDataPresent(DataFormats.FileDrop)) return null;
            if (duLieu.GetData(DataFormats.FileDrop) is not string[] tep || tep.Length != 1) return null;
            string ext = Path.GetExtension(tep[0]);
            bool laExcel = ext.Equals(".xlsx", StringComparison.OrdinalIgnoreCase) || ext.Equals(".xlsm", StringComparison.OrdinalIgnoreCase);
            return laExcel && File.Exists(tep[0]) ? tep[0] : null;
        }

        /// <summary>
        /// Bật kéo thả tệp Excel cho cả vùng. choPhep: false khi trang đang bận (không nhận thả).
        /// xuLy chạy SAU khi sự kiện thả kết thúc (Explorer không bị treo trong lúc nạp).
        /// </summary>
        public static void Gan(Control vung, string loiNhac, Func<bool> choPhep, Action<string> xuLy)
        {
            // Kéo thả OLE chỉ chạy ở luồng STA (luồng giao diện); luồng khác (dựng thử, kiểm thử) thì bỏ qua
            if (Thread.CurrentThread.GetApartmentState() != ApartmentState.STA) return;
            var lop = new LopThaTepExcel(loiNhac) { Visible = false };
            lop.DragEnter += (_, e) => e.Effect = NhanDuoc(e, choPhep) ? DragDropEffects.Copy : DragDropEffects.None;
            lop.DragOver += (_, e) => e.Effect = NhanDuoc(e, choPhep) ? DragDropEffects.Copy : DragDropEffects.None;
            lop.DragLeave += (_, _) => lop.Visible = false;
            lop.DragDrop += (_, e) =>
            {
                lop.Visible = false;
                string? tep = LayTepExcel(e.Data);
                if (tep == null || !choPhep() || vung.IsDisposed || !vung.IsHandleCreated) return;
                vung.BeginInvoke(new Action(() =>
                {
                    if (vung.IsDisposed || !choPhep()) return;
                    (vung.TopLevelControl as Form)?.Activate();
                    xuLy(tep);
                }));
            };
            lop.AllowDrop = true;

            void Hien(object? s, DragEventArgs e)
            {
                if (!NhanDuoc(e, choPhep)) { e.Effect = DragDropEffects.None; return; }
                e.Effect = DragDropEffects.Copy;
                if (lop.Visible) return;
                // Lớp phủ nằm trên cùng, phủ kín vùng; từ đây lớp phủ nhận tiếp các sự kiện kéo thả
                if (lop.Parent != vung) vung.Controls.Add(lop);
                lop.Bounds = vung.ClientRectangle;
                lop.BringToFront();
                lop.Visible = true;
                lop.Update();
            }

            // Ô sửa của lưới bị gỡ ra/gắn lại mỗi lần sửa ô: nhớ control đã gắn để không gắn sự kiện lặp
            var daGan = new System.Runtime.CompilerServices.ConditionalWeakTable<Control, object>();
            void GanCon(Control c)
            {
                if (c == lop || c is RichTextBox || daGan.TryGetValue(c, out _)) return;
                daGan.Add(c, daGan);
                if (!c.AllowDrop)
                {
                    c.AllowDrop = true;
                    c.DragEnter += Hien;
                    c.DragOver += Hien;
                }
                c.ControlAdded += (_, e) => { if (e.Control != null) GanCon(e.Control); };
                foreach (Control con in c.Controls) GanCon(con);
            }
            GanCon(vung);
        }

        private static bool NhanDuoc(DragEventArgs e, Func<bool> choPhep) => LayTepExcel(e.Data) != null && choPhep();

        /// <summary>Không còn dòng nào có Họ và tên (bảng chưa có ai) => true.</summary>
        public static bool BangTrong(DataTable? dt)
        {
            if (dt == null) return true;
            int cot = dt.Columns.IndexOf("HoVaTen");
            foreach (DataRow r in dt.Rows)
            {
                if (r.RowState == DataRowState.Deleted) continue;
                if (cot < 0) return false;
                if (!string.IsNullOrWhiteSpace(r[cot]?.ToString())) return false;
            }
            return true;
        }

        /// <summary>Nội dung hướng dẫn chung của màn hình chưa có dữ liệu.</summary>
        public static string NoiDungChuaCoDuLieu(string doiTuong, string tenMenuNap) =>
            $"Hiện chưa có dữ liệu {doiTuong}.\r\n\r\n" +
            "Cách nạp dữ liệu:\r\n" +
            "• Kéo thả tệp Excel (.xlsx, .xlsm) vào màn hình này.\r\n" +
            $"• Hoặc bấm chuột phải vào màn hình này, chọn \"{tenMenuNap}\".";
    }

    /// <summary>Che lưới khi chưa có dữ liệu: trái là hình CSDL 3D, phải là hướng dẫn nạp (cùng kiểu Form2_2).</summary>
    internal sealed class ManHinhChuaCoDuLieu
    {
        private readonly Control _khung;
        private readonly ContextMenuStrip? _menu;
        private readonly bool _tim;
        private Panel? _pnl;
        private Label? _lbl;

        public ManHinhChuaCoDuLieu(Control khung, ContextMenuStrip? menu, bool tim = false)
        {
            _khung = khung;
            _menu = menu;
            _tim = tim;
        }

        public void CapNhat(bool trong, string noiDung)
        {
            if (_khung.IsDisposed) return;
            if (!trong)
            {
                if (_pnl != null) _pnl.Visible = false;
                return;
            }
            if (_pnl == null)
            {
                _pnl = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, ContextMenuStrip = _menu };
                var hinh = new PictureBox { Dock = DockStyle.Left, Width = (int)(200 * _khung.DeviceDpi / 96f), ContextMenuStrip = _menu };
                Module_HinhVe.GanHinhCSDL(hinh, _tim);
                _lbl = new Label
                {
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleLeft,
                    Font = new Font(Module_HeThong.TenFontHeThong, 12F),
                    ForeColor = Color.FromArgb(60, 60, 60),
                    BackColor = Color.White,
                    ContextMenuStrip = _menu
                };
                _pnl.Controls.Add(_lbl);
                _pnl.Controls.Add(hinh);
                _khung.Controls.Add(_pnl);
            }
            if (_lbl!.Text != noiDung) _lbl.Text = noiDung;
            _pnl.Visible = true;
            _pnl.BringToFront();
        }
    }

    /// <summary>Lớp phủ lúc đang kéo tệp Excel vào: nền xanh nhạt, viền nét đứt bo góc, hình CSDL + lời nhắc.</summary>
    [System.ComponentModel.DesignerCategory("Code")]
    internal sealed class LopThaTepExcel : Control
    {
        private readonly string _loiNhac;

        public LopThaTepExcel(string loiNhac)
        {
            _loiNhac = loiNhac;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            BackColor = Color.FromArgb(240, 253, 244);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            float s = DeviceDpi / 96f;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            int le = (int)(12 * s);
            var khung = new Rectangle(le, le, ClientSize.Width - 2 * le - 1, ClientSize.Height - 2 * le - 1);
            if (khung.Width < 20 || khung.Height < 20) return;
            using (var duong = Module_HinhVe.TaoDuongBoGoc(khung, (int)(24 * s)))
            using (var but = new Pen(Color.FromArgb(22, 163, 74), Math.Max(2f, 2.5f * s)) { DashStyle = DashStyle.Dash })
                g.DrawPath(but, duong);

            using var fTieuDe = new Font(Module_HeThong.TenFontHeThongDam, 16F);
            using var fPhu = new Font(Module_HeThong.TenFontHeThong, 10.5F);
            const string tieuDe = "Thả tệp Excel vào đây";
            Size coTieuDe = TextRenderer.MeasureText(g, tieuDe, fTieuDe);
            Size coPhu = TextRenderer.MeasureText(g, _loiNhac, fPhu);

            var coHinh = new Size((int)(130 * s), (int)(110 * s));
            int khoang = (int)(10 * s);
            int tong = coHinh.Height + khoang + coTieuDe.Height + coPhu.Height;
            int y = Math.Max(khung.Top + le, (ClientSize.Height - tong) / 2);

            var trangThai = g.Save();
            g.TranslateTransform((ClientSize.Width - coHinh.Width) / 2f, y);
            Module_HinhVe.VeHinhCSDL3D(g, coHinh, tim: false);
            g.Restore(trangThai);
            y += coHinh.Height + khoang;

            TextRenderer.DrawText(g, tieuDe, fTieuDe, new Rectangle(0, y, ClientSize.Width, coTieuDe.Height),
                Color.FromArgb(21, 128, 61), TextFormatFlags.HorizontalCenter | TextFormatFlags.NoPadding);
            y += coTieuDe.Height;
            TextRenderer.DrawText(g, _loiNhac, fPhu, new Rectangle(0, y, ClientSize.Width, coPhu.Height),
                Color.FromArgb(75, 85, 99), TextFormatFlags.HorizontalCenter | TextFormatFlags.NoPadding);
        }
    }
}
