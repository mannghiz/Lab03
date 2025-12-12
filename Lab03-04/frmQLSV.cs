using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Lab03_04
{
    public partial class frmQLSV : Form
    {
        List<Student> studentList = new List<Student>();

        public frmQLSV()
        {
            InitializeComponent();
        }

        private void frmQLSV_Load(object sender, EventArgs e)
        {
            // Dữ liệu mẫu
            studentList.Add(new Student("SV01", "Nguyen Van A", "Công nghệ thông tin", 8));
            studentList.Add(new Student("SV01", "Nguyen Van B", "Ngôn ngữ anh", 7));
            studentList.Add(new Student("SV01", "Nguyen Van C", "Công nghệ thông tin", 6));
            studentList.Add(new Student("SV01", "Nguyen Van D", "Ngôn ngữ anh", 5));
            studentList.Add(new Student("SV01", "Nguyen Van E", "Quản trị kinh doanh", 4));
            BindGrid(studentList);
        }

        private void BindGrid(List<Student> list)
        {
            dgvStudent.Rows.Clear();
            int stt = 1;
            foreach (var s in list)
            {
                dgvStudent.Rows.Add(stt++, s.StudentID, s.FullName, s.Faculty, s.AverageScore);
            }
        }

        private void OpenAddForm_Click(object sender, EventArgs e)
        {
            // Lấy danh sách ID để truyền sang form con check trùng
            var ids = studentList.Select(s => s.StudentID).ToList();

            frmEdit frm = new frmEdit(ids);

            // Xử lý sự kiện khi form con trả dữ liệu về
            frm.OnAddStudent = (id, name, fac, score) =>
            {
                studentList.Add(new Student(id, name, fac, score));
                BindGrid(studentList);
                MessageBox.Show("Thêm mới thành công!");
            };
            frm.ShowDialog();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string key = txtSearch.Text.ToLower();
            var result = studentList.Where(s => s.FullName.ToLower().Contains(key)).ToList();
            BindGrid(result);
        }

        private void dgvStudent_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}