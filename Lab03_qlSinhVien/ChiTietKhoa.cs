using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Bai01_qlSinhVien_SQL
{
    public partial class ChiTietKhoa : Form
    {
        public string? TenKhoaMoi { get; private set; }
        public ChiTietKhoa()
        {
            InitializeComponent();
        }
        private void bt_SaveKhoa_Click(object sender, EventArgs e)
        {
            var tenKhoa = txt_TenKhoaThem.Text.Trim();
            if (string.IsNullOrWhiteSpace(tenKhoa))
            {
                MessageBox.Show("Vui lòng nhập tên Khoa!", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            TenKhoaMoi = tenKhoa;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void bt_CancelKhoa_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
