using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Lab03_04
{
    // Khai báo Delegate
    public delegate void AddStudentDelegate(string studentID, string fullName, string faculty, float averageScore);

    public partial class frmEdit : Form
    {
        public AddStudentDelegate OnAddStudent;
        private List<string> existingIDs;

        public frmEdit()
        {
            InitializeComponent();
        }

        // Constructor nhận danh sách ID để check trùng
        public frmEdit(List<string> ids) : this()
        {
            existingIDs = ids;
        }

        private void frmEdit_Load(object sender, EventArgs e)
        {
            // Nạp dữ liệu cho ComboBox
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
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                    return;
                }

                if (existingIDs != null && existingIDs.Contains(txtStudentID.Text))
                {
                    MessageBox.Show("Mã sinh viên đã tồn tại!");
                    return;
                }

                if (!float.TryParse(txtScore.Text, out float score) || score < 0 || score > 10)
                {
                    MessageBox.Show("Điểm phải là số từ 0 đến 10!");
                    return;
                }

                // Gọi Delegate truyền dữ liệu về form cha
                OnAddStudent?.Invoke(txtStudentID.Text, txtFullName.Text, cmbFaculty.SelectedItem.ToString(), score);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}