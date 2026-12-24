using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static Lab03_qlSinhVien.ChiTietSV;

namespace Lab03_qlSinhVien
{
    public partial class QLSinhVien : Form
    {

        private BindingList<Student> _Stud = new();
        public QLSinhVien()
        {
            InitializeComponent();
            dataGridView1.DataSource = _Stud;


        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void bt_Them_Click(object sender, EventArgs e)
        {
            ChiTietSV CT = new ChiTietSV();

            CT.OnTrans += NhanSV;
            CT.Show();
        }

        private void NhanSV(Student sv)
        {
            _Stud.Add(sv);
        }



        private void bt_Sua_Click(object sender, EventArgs e)
        {

            if (dataGridView1.CurrentRow?.DataBoundItem is not Student selectedStudent)
            {
                MessageBox.Show("Chọn một sinh viên để sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int rowIndex = dataGridView1.CurrentRow.Index;

            ChiTietSV CT = new ChiTietSV(selectedStudent);
            CT.OnTrans += _ =>
            {
                if (rowIndex >= 0 && rowIndex < _Stud.Count)
                {
                    _Stud.ResetItem(rowIndex);
                }
            };
            CT.ShowDialog();

        }

        private void bt_Xoa_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow?.DataBoundItem is not Student selectedStudent)
            {
                MessageBox.Show("Chọn một sinh viên để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            _Stud.Remove(selectedStudent);
        }

        private void bt_Refresh_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = null;

        }
    }
}
