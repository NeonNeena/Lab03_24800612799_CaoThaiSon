using Bai01_qlSinhVien_SQL;
using Bai01_qlSinhVien_SQL.Models;
using Microsoft.EntityFrameworkCore;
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


        private readonly Student? _StudEdit;


        public ChiTietSV(Student? editingStudent = null)
        {
            InitializeComponent();

            _StudEdit = editingStudent;

            if (_StudEdit != null)
            {
                txt_MaSV.Text = _StudEdit.MaSV;
                txt_Name.Text = _StudEdit.Ten;
                txt_Date.Value = _StudEdit.NgaySinh;
                bt_Nam.Checked = _StudEdit.GioiTinh == "Nam";
                txt_Khoa.Text = _StudEdit.Khoa;
                txt_DiemTB.Text = _StudEdit.DTB.ToString(CultureInfo.CurrentCulture);
            }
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

        private void bt_ThemKhoa_Click(object sender, EventArgs e)
        {
            {
                using var dlg = new ChiTietKhoa();
                if (dlg.ShowDialog(this) != DialogResult.OK || string.IsNullOrWhiteSpace(dlg.TenKhoaMoi))
                    return;

                using var db = new DBContext();
                var khoaMoi = new Khoa { TenKhoa = dlg.TenKhoaMoi };
                db.Khoas.Add(khoaMoi);
                db.SaveChanges();

                LoadKhoaComboBox(khoaMoi.ID);
            }
        }


        private void LoadKhoaComboBox(int? ID = null)
        {
            using var db = new DBContext();
            var khoas = db.Khoas
                .AsNoTracking()
                .OrderBy(k => k.TenKhoa)
                .ToList();

            txt_Khoa.DataSource = null;
            txt_Khoa.DisplayMember = nameof(Khoa.TenKhoa);
            txt_Khoa.ValueMember = nameof(Khoa.ID);
            txt_Khoa.DataSource = khoas;

            if (ID.HasValue)
            {
                txt_Khoa.SelectedValue = ID.Value;
            }
        }

    }
}
