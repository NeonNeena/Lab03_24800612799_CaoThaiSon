namespace Bai01_qlSinhVien_SQL
{
    partial class ChiTietKhoa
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
            label1 = new Label();
            txt_TenKhoaThem = new TextBox();
            bt_SaveKhoa = new Button();
            bt_CancelKhoa = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(37, 26);
            label1.Name = "label1";
            label1.Size = new Size(62, 15);
            label1.TabIndex = 0;
            label1.Text = "Tên Khoa: ";
            // 
            // txt_TenKhoaThem
            // 
            txt_TenKhoaThem.Location = new Point(37, 44);
            txt_TenKhoaThem.Name = "txt_TenKhoaThem";
            txt_TenKhoaThem.Size = new Size(229, 23);
            txt_TenKhoaThem.TabIndex = 1;
            // 
            // bt_SaveKhoa
            // 
            bt_SaveKhoa.Location = new Point(37, 82);
            bt_SaveKhoa.Name = "bt_SaveKhoa";
            bt_SaveKhoa.Size = new Size(75, 23);
            bt_SaveKhoa.TabIndex = 2;
            bt_SaveKhoa.Text = "Lưu";
            bt_SaveKhoa.UseVisualStyleBackColor = true;
            bt_SaveKhoa.Click += bt_SaveKhoa_Click;
            // 
            // bt_CancelKhoa
            // 
            bt_CancelKhoa.Location = new Point(191, 82);
            bt_CancelKhoa.Name = "bt_CancelKhoa";
            bt_CancelKhoa.Size = new Size(75, 23);
            bt_CancelKhoa.TabIndex = 3;
            bt_CancelKhoa.Text = "Hủy";
            bt_CancelKhoa.UseVisualStyleBackColor = true;
            bt_CancelKhoa.Click += bt_CancelKhoa_Click;
            // 
            // ChiTietKhoa
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(302, 140);
            Controls.Add(bt_CancelKhoa);
            Controls.Add(bt_SaveKhoa);
            Controls.Add(txt_TenKhoaThem);
            Controls.Add(label1);
            Name = "ChiTietKhoa";
            Text = "ChiTietKhoa";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txt_TenKhoaThem;
        private Button bt_SaveKhoa;
        private Button bt_CancelKhoa;
    }
}