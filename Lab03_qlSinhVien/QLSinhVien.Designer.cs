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
            bt_Refresh = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = SystemColors.ButtonHighlight;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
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
            bt_Them.BackColor = Color.DarkSeaGreen;
            bt_Them.BackgroundImageLayout = ImageLayout.None;
            bt_Them.Font = new Font("Sitka Banner", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            bt_Them.ForeColor = SystemColors.ButtonHighlight;
            bt_Them.Location = new Point(25, 36);
            bt_Them.Name = "bt_Them";
            bt_Them.Size = new Size(102, 42);
            bt_Them.TabIndex = 17;
            bt_Them.Text = "Thêm";
            bt_Them.UseVisualStyleBackColor = false;
            bt_Them.Click += bt_Them_Click;
            // 
            // bt_Sua
            // 
            bt_Sua.BackColor = Color.DodgerBlue;
            bt_Sua.Font = new Font("Sitka Banner", 12F, FontStyle.Bold);
            bt_Sua.ForeColor = SystemColors.ControlLightLight;
            bt_Sua.Location = new Point(185, 36);
            bt_Sua.Name = "bt_Sua";
            bt_Sua.Size = new Size(101, 42);
            bt_Sua.TabIndex = 18;
            bt_Sua.Text = "Sửa";
            bt_Sua.UseVisualStyleBackColor = false;
            bt_Sua.Click += bt_Sua_Click;
            // 
            // bt_Xoa
            // 
            bt_Xoa.BackColor = Color.Red;
            bt_Xoa.Font = new Font("Sitka Banner", 12F, FontStyle.Bold);
            bt_Xoa.ForeColor = SystemColors.ControlLightLight;
            bt_Xoa.Location = new Point(378, 36);
            bt_Xoa.Name = "bt_Xoa";
            bt_Xoa.Size = new Size(91, 42);
            bt_Xoa.TabIndex = 19;
            bt_Xoa.Text = "Xóa";
            bt_Xoa.UseVisualStyleBackColor = false;
            bt_Xoa.Click += bt_Xoa_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(bt_Refresh);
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
            // bt_Refresh
            // 
            bt_Refresh.BackColor = Color.LightGray;
            bt_Refresh.Font = new Font("Sitka Banner", 12F, FontStyle.Bold);
            bt_Refresh.ForeColor = SystemColors.ControlLightLight;
            bt_Refresh.Location = new Point(569, 36);
            bt_Refresh.Name = "bt_Refresh";
            bt_Refresh.Size = new Size(91, 42);
            bt_Refresh.TabIndex = 20;
            bt_Refresh.Text = "Làm Mới";
            bt_Refresh.UseVisualStyleBackColor = false;
            bt_Refresh.Click += bt_Refresh_Click;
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
        private Button bt_Refresh;

        public ComboBox Combo_Khoa { get; private set; }
    }
}