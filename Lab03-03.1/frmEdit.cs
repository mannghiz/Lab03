using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Lab03_03._1
{
    public delegate void AddStudentDelegate(string studentID, string fullName, string faculty, float averageScore);

    public partial class frmEdit : Form
    {
        public AddStudentDelegate OnAddStudent;
        private List<string> existingIDs;

        public frmEdit() { InitializeComponent(); }

        public frmEdit(List<string> ids) : this()
        {
            existingIDs = ids;
        }

        private void frmEdit_Load(object sender, EventArgs e)
        {
            if (cmbFaculty != null)
            {
                cmbFaculty.Items.Clear();
                cmbFaculty.Items.AddRange(new string[] { "Công nghệ thông tin", "Ngôn ngữ Anh", "Quản trị kinh doanh" });
                cmbFaculty.SelectedIndex = 0;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtStudentID.Text) || string.IsNullOrWhiteSpace(txtFullName.Text) || string.IsNullOrWhiteSpace(txtScore.Text))
                {
                    MessageBox.Show("Vui lòng nhập đủ thông tin!");
                    return;
                }
                if (existingIDs != null && existingIDs.Contains(txtStudentID.Text))
                {
                    MessageBox.Show("Mã SV đã tồn tại!");
                    return;
                }
                if (!float.TryParse(txtScore.Text, out float score) || score < 0 || score > 10)
                {
                    MessageBox.Show("Điểm phải từ 0-10!");
                    return;
                }
                OnAddStudent?.Invoke(txtStudentID.Text, txtFullName.Text, cmbFaculty.SelectedItem.ToString(), score);
                this.Close();
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        private void btnExit_Click(object sender, EventArgs e) { this.Close(); }
    }
}