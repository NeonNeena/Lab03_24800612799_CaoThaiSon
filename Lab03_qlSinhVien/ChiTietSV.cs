using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Windows.Forms;


namespace Lab03_qlSinhVien
{
    public partial class ChiTietSV : Form
    {

        public class Student
        {
            public string MaSV { get; set; } = string.Empty;
            public string Ten { get; set; } = string.Empty;
            public DateTime NgaySinh { get; set; }
            public string GioiTinh { get; set; } = string.Empty;
            public string Khoa { get; set; } = string.Empty;
            public double DTB { get; set; }
        }

        public delegate void Trans(Student SV);
        public event Trans? OnTrans;

        public ChiTietSV()
        {
            InitializeComponent();
        }

        private void ChiTietSV_Load(object sender, EventArgs e)
        {

        }

        private void bt_Save_Click(object sender, EventArgs e)
        {

            if (!double.TryParse(txt_DiemTB.Text.Trim(), NumberStyles.Any, CultureInfo.CurrentCulture, out double Dtb))
            {
                MessageBox.Show("Điểm TB không hợp lệ.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Student SV = new Student
            {
                MaSV = txt_MaSV.Text,
                Ten = txt_Name.Text,
                NgaySinh = txt_Date.Value,
                GioiTinh = bt_Nam.Checked ? "Nam" : "Nữ",
                Khoa = txt_Khoa.Text,
                DTB = Dtb,
            };
            OnTrans?.Invoke(SV);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void bt_Cancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
