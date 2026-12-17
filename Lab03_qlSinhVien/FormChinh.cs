namespace Lab03_qlSinhVien
{
    public partial class FormChinh : Form
    {
        public FormChinh()
        {
            InitializeComponent();
        }

        private void MoFormKhongTrung<T>() where T : Form, new()
        {
            foreach (Form formCon in this.MdiChildren)
            {
                if (formCon is T)
                {
                    formCon.Activate();
                    return;
                }
            }

            T formMoi = new T();
            formMoi.MdiParent = this;
            formMoi.Show();
        }

        private void quanLiSinhVienToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            MoFormKhongTrung<QLSinhVien>();

        }

        private void quanLiKhoaHocToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MoFormKhongTrung<QLKhoaHoc>();

        }

        private void sapXepTangToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!KiemTraCoCuaSoDangMo()) return;
            this.LayoutMdi(MdiLayout.Cascade);
        }

        private void sapXepToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!KiemTraCoCuaSoDangMo()) return;
            this.LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void sapXepDọcToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!KiemTraCoCuaSoDangMo()) return;
            this.LayoutMdi(MdiLayout.TileVertical);

        }

        private void dongTatCaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (this.MdiChildren.Length == 0)
            {
                MessageBox.Show("Không có cửa sổ nào đang mở!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var ketQua = MessageBox.Show($"Bạn có chắc muốn đóng tất cả {this.MdiChildren.Length} cửa sổ đang mở?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (ketQua == DialogResult.Yes)
            {
                foreach (Form formCon in this.MdiChildren.ToList())
                {
                    formCon.Close();
                }
            }
        }

        private bool KiemTraCoCuaSoDangMo()
        {
            if (this.MdiChildren.Length == 0)
            {
                MessageBox.Show(
                    "Chưa có cửa sổ nào để sắp xếp!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return false;
            }
            return true;
        }

        private void FormChinh_Load(object sender, EventArgs e)
        {

        }
    }
}
