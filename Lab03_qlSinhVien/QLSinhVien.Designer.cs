namespace Lab03_qlSinhVien
{
    partial class QLSinhVien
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
            dataGridView1 = new DataGridView();
            bt_Them = new Button();
            bt_Sua = new Button();
            bt_Xoa = new Button();
            groupBox1 = new GroupBox();
            txt_MaSV = new DataGridViewTextBoxColumn();
            txt_Name = new DataGridViewTextBoxColumn();
            txt_NgaySinh = new DataGridViewTextBoxColumn();
            txt_Gender = new DataGridViewTextBoxColumn();
            txt_Khoa = new DataGridViewTextBoxColumn();
            txt_DiemTB = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = SystemColors.ButtonHighlight;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { txt_MaSV, txt_Name, txt_NgaySinh, txt_Gender, txt_Khoa, txt_DiemTB });
            dataGridView1.GridColor = SystemColors.MenuText;
            dataGridView1.Location = new Point(25, 84);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowTemplate.Resizable = DataGridViewTriState.True;
            dataGridView1.Size = new Size(635, 336);
            dataGridView1.TabIndex = 16;
            // 
            // bt_Them
            // 
            bt_Them.Location = new Point(56, 36);
            bt_Them.Name = "bt_Them";
            bt_Them.Size = new Size(75, 23);
            bt_Them.TabIndex = 17;
            bt_Them.Text = "Them";
            bt_Them.UseVisualStyleBackColor = true;
            bt_Them.Click += bt_Them_Click;
            // 
            // bt_Sua
            // 
            bt_Sua.Location = new Point(211, 36);
            bt_Sua.Name = "bt_Sua";
            bt_Sua.Size = new Size(75, 23);
            bt_Sua.TabIndex = 18;
            bt_Sua.Text = "Sua";
            bt_Sua.UseVisualStyleBackColor = true;
            bt_Sua.Click += bt_Sua_Click;
            // 
            // bt_Xoa
            // 
            bt_Xoa.Location = new Point(367, 36);
            bt_Xoa.Name = "bt_Xoa";
            bt_Xoa.Size = new Size(75, 23);
            bt_Xoa.TabIndex = 19;
            bt_Xoa.Text = "Xoa";
            bt_Xoa.UseVisualStyleBackColor = true;
            bt_Xoa.Click += bt_Xoa_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(bt_Xoa);
            groupBox1.Controls.Add(bt_Sua);
            groupBox1.Controls.Add(bt_Them);
            groupBox1.Controls.Add(dataGridView1);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(675, 426);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thong Tin Sinh Vien";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // txt_MaSV
            // 
            txt_MaSV.HeaderText = "MaSV";
            txt_MaSV.Name = "txt_MaSV";
            // 
            // txt_Name
            // 
            txt_Name.HeaderText = "Họ Và Tên";
            txt_Name.Name = "txt_Name";
            // 
            // txt_NgaySinh
            // 
            txt_NgaySinh.HeaderText = "Ngày Sinh";
            txt_NgaySinh.Name = "txt_NgaySinh";
            // 
            // txt_Gender
            // 
            txt_Gender.HeaderText = "Giới Tính";
            txt_Gender.Name = "txt_Gender";
            // 
            // txt_Khoa
            // 
            txt_Khoa.HeaderText = "Khoa";
            txt_Khoa.Name = "txt_Khoa";
            // 
            // txt_DiemTB
            // 
            txt_DiemTB.HeaderText = "Điểm Trung Bình";
            txt_DiemTB.Name = "txt_DiemTB";
            // 
            // QLSinhVien
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(699, 450);
            Controls.Add(groupBox1);
            Name = "QLSinhVien";
            Text = "QLSinhVien";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            groupBox1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private DataGridView dataGridView1;
        private Button bt_Them;
        private Button bt_Sua;
        private Button bt_Xoa;
        private GroupBox groupBox1;
        private DataGridViewTextBoxColumn txt_MaSV;
        private DataGridViewTextBoxColumn txt_Name;
        private DataGridViewTextBoxColumn txt_NgaySinh;
        private DataGridViewTextBoxColumn txt_Gender;
        private DataGridViewTextBoxColumn txt_Khoa;
        private DataGridViewTextBoxColumn txt_DiemTB;

        public ComboBox Combo_Khoa { get; private set; }
    }
}