namespace Lab03_qlSinhVien
{
    partial class ChiTietSV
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
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            txt_MaSV = new TextBox();
            txt_Name = new TextBox();
            txt_Date = new DateTimePicker();
            bt_Nam = new RadioButton();
            bt_Nu = new RadioButton();
            txt_Khoa = new ComboBox();
            txt_DiemTB = new TextBox();
            bt_Save = new Button();
            bt_Cancel = new Button();
            bt_ThemKhoa = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(31, 24);
            label1.Name = "label1";
            label1.Size = new Size(40, 15);
            label1.TabIndex = 0;
            label1.Text = "Mã SV";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(31, 132);
            label2.Name = "label2";
            label2.Size = new Size(55, 15);
            label2.TabIndex = 1;
            label2.Text = "Giới Tính";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(31, 164);
            label3.Name = "label3";
            label3.Size = new Size(34, 15);
            label3.TabIndex = 2;
            label3.Text = "Khoa";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(31, 60);
            label4.Name = "label4";
            label4.Size = new Size(60, 15);
            label4.TabIndex = 3;
            label4.Text = "Họ Và Tên";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(31, 95);
            label5.Name = "label5";
            label5.Size = new Size(61, 15);
            label5.TabIndex = 4;
            label5.Text = "Ngày Sinh";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(31, 194);
            label6.Name = "label6";
            label6.Size = new Size(52, 15);
            label6.TabIndex = 5;
            label6.Text = "Điểm TB";
            // 
            // txt_MaSV
            // 
            txt_MaSV.Location = new Point(98, 21);
            txt_MaSV.Name = "txt_MaSV";
            txt_MaSV.Size = new Size(177, 23);
            txt_MaSV.TabIndex = 6;
            // 
            // txt_Name
            // 
            txt_Name.Location = new Point(98, 60);
            txt_Name.Name = "txt_Name";
            txt_Name.Size = new Size(177, 23);
            txt_Name.TabIndex = 7;
            // 
            // txt_Date
            // 
            txt_Date.Format = DateTimePickerFormat.Short;
            txt_Date.Location = new Point(98, 95);
            txt_Date.Name = "txt_Date";
            txt_Date.Size = new Size(177, 23);
            txt_Date.TabIndex = 8;
            // 
            // bt_Nam
            // 
            bt_Nam.AutoSize = true;
            bt_Nam.Location = new Point(98, 130);
            bt_Nam.Name = "bt_Nam";
            bt_Nam.Size = new Size(51, 19);
            bt_Nam.TabIndex = 9;
            bt_Nam.TabStop = true;
            bt_Nam.Text = "Nam";
            bt_Nam.UseVisualStyleBackColor = true;
            // 
            // bt_Nu
            // 
            bt_Nu.AutoSize = true;
            bt_Nu.Location = new Point(155, 132);
            bt_Nu.Name = "bt_Nu";
            bt_Nu.Size = new Size(41, 19);
            bt_Nu.TabIndex = 10;
            bt_Nu.TabStop = true;
            bt_Nu.Text = "Nữ";
            bt_Nu.UseVisualStyleBackColor = true;
            // 
            // txt_Khoa
            // 
            txt_Khoa.FormattingEnabled = true;
            txt_Khoa.Items.AddRange(new object[] { "Công Nghê Thông Tin" });
            txt_Khoa.Location = new Point(98, 157);
            txt_Khoa.Name = "txt_Khoa";
            txt_Khoa.Size = new Size(177, 23);
            txt_Khoa.TabIndex = 11;
            // 
            // txt_DiemTB
            // 
            txt_DiemTB.Location = new Point(98, 191);
            txt_DiemTB.Name = "txt_DiemTB";
            txt_DiemTB.Size = new Size(177, 23);
            txt_DiemTB.TabIndex = 12;
            // 
            // bt_Save
            // 
            bt_Save.Location = new Point(35, 243);
            bt_Save.Name = "bt_Save";
            bt_Save.Size = new Size(75, 23);
            bt_Save.TabIndex = 13;
            bt_Save.Text = "Lưu";
            bt_Save.UseVisualStyleBackColor = true;
            bt_Save.Click += bt_Save_Click;
            // 
            // bt_Cancel
            // 
            bt_Cancel.Location = new Point(199, 243);
            bt_Cancel.Name = "bt_Cancel";
            bt_Cancel.Size = new Size(75, 23);
            bt_Cancel.TabIndex = 14;
            bt_Cancel.Text = "Hủy";
            bt_Cancel.UseVisualStyleBackColor = true;
            bt_Cancel.Click += bt_Cancel_Click;
            // 
            // bt_ThemKhoa
            // 
            bt_ThemKhoa.BackColor = Color.FromArgb(255, 192, 128);
            bt_ThemKhoa.BackgroundImageLayout = ImageLayout.None;
            bt_ThemKhoa.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            bt_ThemKhoa.ForeColor = SystemColors.ButtonHighlight;
            bt_ThemKhoa.ImageAlign = ContentAlignment.MiddleLeft;
            bt_ThemKhoa.Location = new Point(281, 157);
            bt_ThemKhoa.Name = "bt_ThemKhoa";
            bt_ThemKhoa.Size = new Size(36, 22);
            bt_ThemKhoa.TabIndex = 15;
            bt_ThemKhoa.Text = "+";
            bt_ThemKhoa.UseVisualStyleBackColor = false;
            bt_ThemKhoa.Click += bt_ThemKhoa_Click;
            // 
            // ChiTietSV
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(366, 297);
            Controls.Add(bt_ThemKhoa);
            Controls.Add(bt_Cancel);
            Controls.Add(bt_Save);
            Controls.Add(txt_DiemTB);
            Controls.Add(txt_Khoa);
            Controls.Add(bt_Nu);
            Controls.Add(bt_Nam);
            Controls.Add(txt_Date);
            Controls.Add(txt_Name);
            Controls.Add(txt_MaSV);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "ChiTietSV";
            Text = "ChiTietSV";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox txt_MaSV;
        private TextBox txt_Name;
        private DateTimePicker txt_Date;
        private RadioButton bt_Nam;
        private RadioButton bt_Nu;
        private ComboBox txt_Khoa;
        private TextBox txt_DiemTB;
        private Button bt_Save;
        private Button bt_Cancel;
        private Button bt_ThemKhoa;
    }
}