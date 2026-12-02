namespace PhanMemThiDua2026
{
    partial class Form56_QuanLyDuLieuThiDua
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
            panelContent = new Panel();
            menuStrip1 = new MenuStrip();
            xetThiDua_ToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem1 = new ToolStripMenuItem();
            xetThiDuaBaNhat_ToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            //
            // panelContent
            //
            panelContent.Dock = DockStyle.Fill;
            panelContent.Location = new Point(0, 29);
            panelContent.Name = "panelContent";
            panelContent.Size = new Size(1264, 652);
            panelContent.TabIndex = 5;
            //
            // menuStrip1
            //
            menuStrip1.BackColor = Color.FromArgb(192, 192, 255);
            menuStrip1.Font = new Font("Segoe UI", 9F);
            menuStrip1.Items.AddRange(new ToolStripItem[] { xetThiDua_ToolStripMenuItem, toolStripMenuItem1, xetThiDuaBaNhat_ToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1264, 29);
            menuStrip1.TabIndex = 4;
            menuStrip1.Text = "menuStrip1";
            //
            // xetThiDua_ToolStripMenuItem
            //
            xetThiDua_ToolStripMenuItem.Font = new Font("Segoe UI", 12F);
            xetThiDua_ToolStripMenuItem.Name = "xetThiDua_ToolStripMenuItem";
            xetThiDua_ToolStripMenuItem.Size = new Size(170, 25);
            xetThiDua_ToolStripMenuItem.Text = "Xét thi đua tháng";
            xetThiDua_ToolStripMenuItem.Click += xetThiDua_ToolStripMenuItem_Click;
            //
            // toolStripMenuItem1
            //
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new Size(22, 25);
            toolStripMenuItem1.Text = "|";
            //
            // xetThiDuaBaNhat_ToolStripMenuItem
            //
            xetThiDuaBaNhat_ToolStripMenuItem.Font = new Font("Segoe UI", 12F);
            xetThiDuaBaNhat_ToolStripMenuItem.Name = "xetThiDuaBaNhat_ToolStripMenuItem";
            xetThiDuaBaNhat_ToolStripMenuItem.Size = new Size(190, 25);
            xetThiDuaBaNhat_ToolStripMenuItem.Text = "Xét thi đua Ba nhất";
            xetThiDuaBaNhat_ToolStripMenuItem.Click += xetThiDuaBaNhat_ToolStripMenuItem_Click;
            //
            // Form56_QuanLyDuLieuThiDua
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1264, 681);
            Controls.Add(panelContent);
            Controls.Add(menuStrip1);
            Name = "Form56_QuanLyDuLieuThiDua";
            Text = "Form56_QuanLyDuLieuThiDua";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
        #endregion
        private Panel panelContent;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem xetThiDua_ToolStripMenuItem;
        private ToolStripMenuItem xetThiDuaBaNhat_ToolStripMenuItem;
        private ToolStripMenuItem toolStripMenuItem1;
    }
}
