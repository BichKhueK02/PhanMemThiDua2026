namespace PhanMemThiDua2026
{
    partial class Form3_10_ThiDua_XuatExcelTinhToan
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }
        #region Windows Form Designer generated code
        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form3_10_ThiDua_XuatExcelTinhToan));
            tableLayoutPanel_Khung = new TableLayoutPanel();
            tableLayoutPanel_DauTrang = new TableLayoutPanel();
            label_TieuDe = new Label();
            label_DongPhu = new Label();
            tableLayoutPanel_Tep = new TableLayoutPanel();
            label2_ChonTep = new Label();
            label_DuongDan = new Label();
            kryptonButton1_ChonDuongDan = new Krypton.Toolkit.KryptonButton();
            tableLayoutPanel_YeuCau = new TableLayoutPanel();
            label_YeuCau = new Label();
            radioButton1_XuatTheoThuTuTrongBienChe = new RadioButton();
            radioButton1_XuatTheoPhanLoaiTangDan = new RadioButton();
            kryptonButton_TaoTepExcel = new Krypton.Toolkit.KryptonButton();
            toolTip1 = new ToolTip(components);
            tableLayoutPanel_Khung.SuspendLayout();
            tableLayoutPanel_DauTrang.SuspendLayout();
            tableLayoutPanel_Tep.SuspendLayout();
            tableLayoutPanel_YeuCau.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel_Khung
            // 
            tableLayoutPanel_Khung.ColumnCount = 1;
            tableLayoutPanel_Khung.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel_Khung.Controls.Add(tableLayoutPanel_DauTrang, 0, 0);
            tableLayoutPanel_Khung.Controls.Add(tableLayoutPanel_Tep, 0, 1);
            tableLayoutPanel_Khung.Controls.Add(tableLayoutPanel_YeuCau, 0, 2);
            tableLayoutPanel_Khung.Controls.Add(kryptonButton_TaoTepExcel, 0, 3);
            tableLayoutPanel_Khung.RowCount = 4;
            tableLayoutPanel_Khung.RowStyles.Add(new RowStyle(SizeType.Absolute, 76F));
            tableLayoutPanel_Khung.RowStyles.Add(new RowStyle(SizeType.Absolute, 92F));
            tableLayoutPanel_Khung.RowStyles.Add(new RowStyle(SizeType.Absolute, 112F));
            tableLayoutPanel_Khung.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel_Khung.Name = "tableLayoutPanel_Khung";
            tableLayoutPanel_Khung.Dock = DockStyle.Fill;
            tableLayoutPanel_Khung.BackColor = Color.FromArgb(241, 248, 243);
            tableLayoutPanel_Khung.TabIndex = 0;
            // 
            // tableLayoutPanel_DauTrang
            // 
            tableLayoutPanel_DauTrang.ColumnCount = 1;
            tableLayoutPanel_DauTrang.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel_DauTrang.Controls.Add(label_TieuDe, 0, 0);
            tableLayoutPanel_DauTrang.Controls.Add(label_DongPhu, 0, 1);
            tableLayoutPanel_DauTrang.RowCount = 2;
            tableLayoutPanel_DauTrang.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            tableLayoutPanel_DauTrang.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel_DauTrang.Name = "tableLayoutPanel_DauTrang";
            tableLayoutPanel_DauTrang.Dock = DockStyle.Fill;
            tableLayoutPanel_DauTrang.BackColor = Color.FromArgb(20, 83, 45);
            tableLayoutPanel_DauTrang.Margin = new Padding(0);
            tableLayoutPanel_DauTrang.Padding = new Padding(16, 0, 16, 6);
            tableLayoutPanel_DauTrang.TabIndex = 0;
            // 
            // label_TieuDe
            // 
            label_TieuDe.Dock = DockStyle.Fill;
            label_TieuDe.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            label_TieuDe.ForeColor = Color.White;
            label_TieuDe.Name = "label_TieuDe";
            label_TieuDe.Text = "Xuất tệp Excel";
            label_TieuDe.TextAlign = ContentAlignment.BottomLeft;
            // 
            // label_DongPhu
            // 
            label_DongPhu.Dock = DockStyle.Fill;
            label_DongPhu.Font = new Font("Segoe UI", 9F);
            label_DongPhu.ForeColor = Color.FromArgb(220, 252, 231);
            label_DongPhu.Name = "label_DongPhu";
            label_DongPhu.Text = "Thống kê kết quả tính phân loại thi đua";
            // 
            // tableLayoutPanel_Tep
            // 
            tableLayoutPanel_Tep.ColumnCount = 2;
            tableLayoutPanel_Tep.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel_Tep.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 52F));
            tableLayoutPanel_Tep.Controls.Add(label2_ChonTep, 0, 0);
            tableLayoutPanel_Tep.Controls.Add(label_DuongDan, 0, 1);
            tableLayoutPanel_Tep.Controls.Add(kryptonButton1_ChonDuongDan, 1, 1);
            tableLayoutPanel_Tep.RowCount = 2;
            tableLayoutPanel_Tep.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            tableLayoutPanel_Tep.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel_Tep.Name = "tableLayoutPanel_Tep";
            tableLayoutPanel_Tep.Dock = DockStyle.Fill;
            tableLayoutPanel_Tep.BackColor = Color.White;
            tableLayoutPanel_Tep.Margin = new Padding(14, 12, 14, 0);
            tableLayoutPanel_Tep.Padding = new Padding(12, 6, 12, 6);
            tableLayoutPanel_Tep.TabIndex = 1;
            // 
            // label2_ChonTep
            // 
            label2_ChonTep.Anchor = AnchorStyles.Left;
            label2_ChonTep.AutoSize = true;
            label2_ChonTep.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            label2_ChonTep.ForeColor = Color.FromArgb(21, 128, 61);
            label2_ChonTep.Name = "label2_ChonTep";
            label2_ChonTep.Text = "Nơi lưu tệp";
            // 
            // label_DuongDan
            // 
            label_DuongDan.AutoEllipsis = true;
            label_DuongDan.Dock = DockStyle.Fill;
            label_DuongDan.Font = new Font("Segoe UI", 9.5F);
            label_DuongDan.ForeColor = Color.FromArgb(55, 65, 81);
            label_DuongDan.Name = "label_DuongDan";
            label_DuongDan.Text = "Chưa chọn tệp";
            label_DuongDan.TextAlign = ContentAlignment.MiddleLeft;
            label_DuongDan.UseMnemonic = false;
            // 
            // kryptonButton1_ChonDuongDan
            // 
            kryptonButton1_ChonDuongDan.Anchor = AnchorStyles.Right;
            kryptonButton1_ChonDuongDan.Name = "kryptonButton1_ChonDuongDan";
            kryptonButton1_ChonDuongDan.Size = new Size(44, 28);
            kryptonButton1_ChonDuongDan.TabIndex = 0;
            kryptonButton1_ChonDuongDan.Values.DropDownArrowColor = Color.Empty;
            kryptonButton1_ChonDuongDan.Values.Text = "...";
            kryptonButton1_ChonDuongDan.Click += kryptonButton1_ChonDuongDan_Click;
            // 
            // tableLayoutPanel_YeuCau
            // 
            tableLayoutPanel_YeuCau.ColumnCount = 1;
            tableLayoutPanel_YeuCau.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel_YeuCau.Controls.Add(label_YeuCau, 0, 0);
            tableLayoutPanel_YeuCau.Controls.Add(radioButton1_XuatTheoThuTuTrongBienChe, 0, 1);
            tableLayoutPanel_YeuCau.Controls.Add(radioButton1_XuatTheoPhanLoaiTangDan, 0, 2);
            tableLayoutPanel_YeuCau.RowCount = 3;
            tableLayoutPanel_YeuCau.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            tableLayoutPanel_YeuCau.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel_YeuCau.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel_YeuCau.Name = "tableLayoutPanel_YeuCau";
            tableLayoutPanel_YeuCau.Dock = DockStyle.Fill;
            tableLayoutPanel_YeuCau.BackColor = Color.White;
            tableLayoutPanel_YeuCau.Margin = new Padding(14, 12, 14, 0);
            tableLayoutPanel_YeuCau.Padding = new Padding(12, 6, 12, 6);
            tableLayoutPanel_YeuCau.TabIndex = 2;
            // 
            // label_YeuCau
            // 
            label_YeuCau.Anchor = AnchorStyles.Left;
            label_YeuCau.AutoSize = true;
            label_YeuCau.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            label_YeuCau.ForeColor = Color.FromArgb(21, 128, 61);
            label_YeuCau.Name = "label_YeuCau";
            label_YeuCau.Text = "Thứ tự xuất";
            // 
            // radioButton1_XuatTheoThuTuTrongBienChe
            // 
            radioButton1_XuatTheoThuTuTrongBienChe.Anchor = AnchorStyles.Left;
            radioButton1_XuatTheoThuTuTrongBienChe.AutoSize = true;
            radioButton1_XuatTheoThuTuTrongBienChe.Checked = true;
            radioButton1_XuatTheoThuTuTrongBienChe.Cursor = Cursors.Hand;
            radioButton1_XuatTheoThuTuTrongBienChe.Font = new Font("Segoe UI", 9.5F);
            radioButton1_XuatTheoThuTuTrongBienChe.Name = "radioButton1_XuatTheoThuTuTrongBienChe";
            radioButton1_XuatTheoThuTuTrongBienChe.TabIndex = 0;
            radioButton1_XuatTheoThuTuTrongBienChe.TabStop = true;
            radioButton1_XuatTheoThuTuTrongBienChe.Text = "Theo thứ tự trong biên chế";
            radioButton1_XuatTheoThuTuTrongBienChe.UseVisualStyleBackColor = true;
            radioButton1_XuatTheoThuTuTrongBienChe.CheckedChanged += RadioThuTu_CheckedChanged;
            // 
            // radioButton1_XuatTheoPhanLoaiTangDan
            // 
            radioButton1_XuatTheoPhanLoaiTangDan.Anchor = AnchorStyles.Left;
            radioButton1_XuatTheoPhanLoaiTangDan.AutoSize = true;
            radioButton1_XuatTheoPhanLoaiTangDan.Cursor = Cursors.Hand;
            radioButton1_XuatTheoPhanLoaiTangDan.Font = new Font("Segoe UI", 9.5F);
            radioButton1_XuatTheoPhanLoaiTangDan.Name = "radioButton1_XuatTheoPhanLoaiTangDan";
            radioButton1_XuatTheoPhanLoaiTangDan.TabIndex = 1;
            radioButton1_XuatTheoPhanLoaiTangDan.Text = "Theo phân loại tăng dần (Loại 1 trước)";
            radioButton1_XuatTheoPhanLoaiTangDan.UseVisualStyleBackColor = true;
            radioButton1_XuatTheoPhanLoaiTangDan.CheckedChanged += RadioThuTu_CheckedChanged;
            // 
            // kryptonButton_TaoTepExcel
            // 
            kryptonButton_TaoTepExcel.Anchor = AnchorStyles.None;
            kryptonButton_TaoTepExcel.Name = "kryptonButton_TaoTepExcel";
            kryptonButton_TaoTepExcel.Size = new Size(170, 36);
            kryptonButton_TaoTepExcel.TabIndex = 3;
            kryptonButton_TaoTepExcel.Values.DropDownArrowColor = Color.Empty;
            kryptonButton_TaoTepExcel.Values.Text = "Tạo tệp";
            kryptonButton_TaoTepExcel.Click += kryptonButton_TaoTepExcel_Click;
            // 
            // Form3_10_ThiDua_XuatExcelTinhToan
            // 
            AcceptButton = kryptonButton_TaoTepExcel;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(600, 350);
            Controls.Add(tableLayoutPanel_Khung);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Form3_10_ThiDua_XuatExcelTinhToan";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Xuất tệp Excel tính toán";
            Load += Form3_10_ThiDua_XuatExcelTinhToan_Load;
            tableLayoutPanel_Khung.ResumeLayout(false);
            tableLayoutPanel_DauTrang.ResumeLayout(false);
            tableLayoutPanel_Tep.ResumeLayout(false);
            tableLayoutPanel_Tep.PerformLayout();
            tableLayoutPanel_YeuCau.ResumeLayout(false);
            tableLayoutPanel_YeuCau.PerformLayout();
            ResumeLayout(false);
        }
        #endregion
        private TableLayoutPanel tableLayoutPanel_Khung;
        private TableLayoutPanel tableLayoutPanel_DauTrang;
        private Label label_TieuDe;
        private Label label_DongPhu;
        private TableLayoutPanel tableLayoutPanel_Tep;
        private Label label2_ChonTep;
        private Label label_DuongDan;
        private Krypton.Toolkit.KryptonButton kryptonButton1_ChonDuongDan;
        private TableLayoutPanel tableLayoutPanel_YeuCau;
        private Label label_YeuCau;
        private RadioButton radioButton1_XuatTheoThuTuTrongBienChe;
        private RadioButton radioButton1_XuatTheoPhanLoaiTangDan;
        private Krypton.Toolkit.KryptonButton kryptonButton_TaoTepExcel;
        private ToolTip toolTip1;
    }
}
