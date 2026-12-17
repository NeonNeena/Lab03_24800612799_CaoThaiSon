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
            ChiTietSV CT = new ChiTietSV();
            CT.MdiParent = this;
            CT.Show();
        }

        private void bt_Xoa_Click(object sender, EventArgs e)
        {
            ChiTietSV CT = new ChiTietSV();
            CT.MdiParent = this;
            CT.Show();
        }
    }
}
