namespace Lab03_qlSinhVien
{
    partial class FormChinh
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            quanLiSinhVienToolStripMenuItem = new ToolStripMenuItem();
            quanLiSinhVienToolStripMenuItem1 = new ToolStripMenuItem();
            quanLiKhoaHocToolStripMenuItem = new ToolStripMenuItem();
            thoatToolStripMenuItem = new ToolStripMenuItem();
            cuaSoToolStripMenuItem = new ToolStripMenuItem();
            sapXepTangToolStripMenuItem = new ToolStripMenuItem();
            sapXepToolStripMenuItem = new ToolStripMenuItem();
            sapXepDọcToolStripMenuItem = new ToolStripMenuItem();
            dongTatCaToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { quanLiSinhVienToolStripMenuItem, cuaSoToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(669, 24);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // quanLiSinhVienToolStripMenuItem
            // 
            quanLiSinhVienToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { quanLiSinhVienToolStripMenuItem1, quanLiKhoaHocToolStripMenuItem, thoatToolStripMenuItem });
            quanLiSinhVienToolStripMenuItem.Name = "quanLiSinhVienToolStripMenuItem";
            quanLiSinhVienToolStripMenuItem.Size = new Size(72, 20);
            quanLiSinhVienToolStripMenuItem.Text = "He Thong";
            // 
            // quanLiSinhVienToolStripMenuItem1
            // 
            quanLiSinhVienToolStripMenuItem1.Name = "quanLiSinhVienToolStripMenuItem1";
            quanLiSinhVienToolStripMenuItem1.Size = new Size(161, 22);
            quanLiSinhVienToolStripMenuItem1.Text = "QuanLiSinhVien";
            quanLiSinhVienToolStripMenuItem1.Click += quanLiSinhVienToolStripMenuItem1_Click;
            // 
            // quanLiKhoaHocToolStripMenuItem
            // 
            quanLiKhoaHocToolStripMenuItem.Name = "quanLiKhoaHocToolStripMenuItem";
            quanLiKhoaHocToolStripMenuItem.Size = new Size(161, 22);
            quanLiKhoaHocToolStripMenuItem.Text = "QuanLiKhoaHoc";
            quanLiKhoaHocToolStripMenuItem.Click += quanLiKhoaHocToolStripMenuItem_Click;
            // 
            // thoatToolStripMenuItem
            // 
            thoatToolStripMenuItem.Name = "thoatToolStripMenuItem";
            thoatToolStripMenuItem.Size = new Size(161, 22);
            thoatToolStripMenuItem.Text = "Thoat";
            // 
            // cuaSoToolStripMenuItem
            // 
            cuaSoToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { sapXepTangToolStripMenuItem, sapXepToolStripMenuItem, sapXepDọcToolStripMenuItem, dongTatCaToolStripMenuItem });
            cuaSoToolStripMenuItem.Name = "cuaSoToolStripMenuItem";
            cuaSoToolStripMenuItem.Size = new Size(56, 20);
            cuaSoToolStripMenuItem.Text = "Cua So";
            // 
            // sapXepTangToolStripMenuItem
            // 
            sapXepTangToolStripMenuItem.Name = "sapXepTangToolStripMenuItem";
            sapXepTangToolStripMenuItem.Size = new Size(158, 22);
            sapXepTangToolStripMenuItem.Text = "Sap Xep Tang";
            sapXepTangToolStripMenuItem.Click += sapXepTangToolStripMenuItem_Click;
            // 
            // sapXepToolStripMenuItem
            // 
            sapXepToolStripMenuItem.Name = "sapXepToolStripMenuItem";
            sapXepToolStripMenuItem.Size = new Size(158, 22);
            sapXepToolStripMenuItem.Text = " Sap Xep Ngang";
            sapXepToolStripMenuItem.Click += sapXepToolStripMenuItem_Click;
            // 
            // sapXepDọcToolStripMenuItem
            // 
            sapXepDọcToolStripMenuItem.Name = "sapXepDọcToolStripMenuItem";
            sapXepDọcToolStripMenuItem.Size = new Size(158, 22);
            sapXepDọcToolStripMenuItem.Text = "Sap Xep Dọc";
            sapXepDọcToolStripMenuItem.Click += sapXepDọcToolStripMenuItem_Click;
            // 
            // dongTatCaToolStripMenuItem
            // 
            dongTatCaToolStripMenuItem.Name = "dongTatCaToolStripMenuItem";
            dongTatCaToolStripMenuItem.Size = new Size(158, 22);
            dongTatCaToolStripMenuItem.Text = "Dong Tat Ca";
            dongTatCaToolStripMenuItem.Click += dongTatCaToolStripMenuItem_Click;
            // 
            // FormChinh
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(669, 450);
            Controls.Add(menuStrip1);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Name = "FormChinh";
            Text = "FormQuanLi";
            Load += FormChinh_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem quanLiSinhVienToolStripMenuItem;
        private ToolStripMenuItem quanLiSinhVienToolStripMenuItem1;
        private ToolStripMenuItem quanLiKhoaHocToolStripMenuItem;
        private ToolStripMenuItem thoatToolStripMenuItem;
        private ToolStripMenuItem cuaSoToolStripMenuItem;
        private ToolStripMenuItem sapXepTangToolStripMenuItem;
        private ToolStripMenuItem sapXepToolStripMenuItem;
        private ToolStripMenuItem sapXepDọcToolStripMenuItem;
        private ToolStripMenuItem dongTatCaToolStripMenuItem;
    }
}
