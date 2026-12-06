namespace PhanMemThiDua2026
{
    partial class Form4_1_KhenThuong_Vo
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form4_1_KhenThuong_Vo));
            menuStrip1 = new MenuStrip();
            quanLyKhenThuongNamHienTai_ToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem_KhenThuongCBCSNamHienTai = new ToolStripMenuItem();
            toolStripMenuItem_KhenThuongTapTheNamHienTai = new ToolStripMenuItem();
            toolStripMenuItem1 = new ToolStripMenuItem();
            quanLyKhenThuongNamCu_ToolStripMenuItem = new ToolStripMenuItem();
            panelContent = new Panel();
            menuStrip2 = new MenuStrip();
            menuStrip1.SuspendLayout();
            menuStrip2.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.BackColor = Color.FromArgb(192, 192, 255);
            menuStrip1.Font = new Font("Segoe UI", 9F);
            menuStrip1.Items.AddRange(new ToolStripItem[] { quanLyKhenThuongNamHienTai_ToolStripMenuItem, toolStripMenuItem1, quanLyKhenThuongNamCu_ToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1264, 29);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // quanLyKhenThuongNamHienTai_ToolStripMenuItem
            // 
                        quanLyKhenThuongNamHienTai_ToolStripMenuItem.Font = new Font("Segoe UI", 12F);
            quanLyKhenThuongNamHienTai_ToolStripMenuItem.Name = "quanLyKhenThuongNamHienTai_ToolStripMenuItem";
            quanLyKhenThuongNamHienTai_ToolStripMenuItem.Size = new Size(275, 25);
            quanLyKhenThuongNamHienTai_ToolStripMenuItem.Text = "Quản lý khen thưởng năm hiện tại";
            quanLyKhenThuongNamHienTai_ToolStripMenuItem.Click += quanLyKhenThuongNamHienTai_ToolStripMenuItem_Click;
            // 
            // toolStripMenuItem_KhenThuongCBCSNamHienTai
            // 
            toolStripMenuItem_KhenThuongCBCSNamHienTai.Font = new Font("Segoe UI", 12F);
            toolStripMenuItem_KhenThuongCBCSNamHienTai.Name = "toolStripMenuItem_KhenThuongCBCSNamHienTai";
            toolStripMenuItem_KhenThuongCBCSNamHienTai.Size = new Size(210, 25);
            toolStripMenuItem_KhenThuongCBCSNamHienTai.Text = "Khen thưởng CBCS";
            toolStripMenuItem_KhenThuongCBCSNamHienTai.Click += toolStripMenuItem_KhenThuongCBCSNamHienTai_Click;
            // 
            // toolStripMenuItem_KhenThuongTapTheNamHienTai
            // 
            toolStripMenuItem_KhenThuongTapTheNamHienTai.Font = new Font("Segoe UI", 12F);
            toolStripMenuItem_KhenThuongTapTheNamHienTai.Name = "toolStripMenuItem_KhenThuongTapTheNamHienTai";
            toolStripMenuItem_KhenThuongTapTheNamHienTai.Size = new Size(210, 25);
            toolStripMenuItem_KhenThuongTapTheNamHienTai.Text = "Khen thưởng tập thể";
            toolStripMenuItem_KhenThuongTapTheNamHienTai.Click += toolStripMenuItem_KhenThuongTapTheNamHienTai_Click;
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new Size(22, 25);
            toolStripMenuItem1.Text = "|";
            // 
            // quanLyKhenThuongNamCu_ToolStripMenuItem
            // 
                        quanLyKhenThuongNamCu_ToolStripMenuItem.Font = new Font("Segoe UI", 12F);
            quanLyKhenThuongNamCu_ToolStripMenuItem.Name = "quanLyKhenThuongNamCu_ToolStripMenuItem";
            quanLyKhenThuongNamCu_ToolStripMenuItem.Size = new Size(240, 25);
            quanLyKhenThuongNamCu_ToolStripMenuItem.Text = "Quản lý khen thưởng năm cũ";
            quanLyKhenThuongNamCu_ToolStripMenuItem.Click += quanLyKhenThuongNamCu_ToolStripMenuItem_Click;
            // 
            // menuStrip2
            // 
            menuStrip2.BackColor = Color.FromArgb(214, 214, 255);
            menuStrip2.Font = new Font("Segoe UI", 9F);
            menuStrip2.Items.AddRange(new ToolStripItem[] { toolStripMenuItem_KhenThuongCBCSNamHienTai, toolStripMenuItem_KhenThuongTapTheNamHienTai });
            menuStrip2.Location = new Point(0, 29);
            menuStrip2.Name = "menuStrip2";
            menuStrip2.Size = new Size(1264, 29);
            menuStrip2.TabIndex = 2;
            menuStrip2.Text = "menuStrip2";
            // 
            // panelContent
            // 
            panelContent.Dock = DockStyle.Fill;
            panelContent.Location = new Point(0, 58);
            panelContent.Name = "panelContent";
            panelContent.Size = new Size(1264, 623);
            panelContent.TabIndex = 1;
            // 
            // Form4_1_KhenThuong_Vo
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1264, 681);
            Controls.Add(panelContent);
            Controls.Add(menuStrip2);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form4_1_KhenThuong_Vo";
            Text = "Form4_1_KhenThuong_Vo";
            Load += Form4_1_KhenThuong_Vo_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            menuStrip2.ResumeLayout(false);
            menuStrip2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
        #endregion
        private MenuStrip menuStrip1;
        private ToolStripMenuItem quanLyKhenThuongNamHienTai_ToolStripMenuItem;
        private ToolStripMenuItem toolStripMenuItem_KhenThuongCBCSNamHienTai;
        private ToolStripMenuItem toolStripMenuItem_KhenThuongTapTheNamHienTai;
        private ToolStripMenuItem quanLyKhenThuongNamCu_ToolStripMenuItem;
        private MenuStrip menuStrip2;
        private Panel panelContent;
        private ToolStripMenuItem toolStripMenuItem1;
    }
}