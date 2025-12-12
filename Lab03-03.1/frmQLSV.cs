using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Lab03_03._1
{
    public partial class frmQLSV : Form
    {
        List<Student> studentList = new List<Student>();

        public frmQLSV() { InitializeComponent(); }

        private void frmQLSV_Load(object sender, EventArgs e)
        {
            studentList.Add(new Student("SV01", "Nguyen Van A", "Công nghệ thông tin", 8));
            BindGrid(studentList);
        }

        private void BindGrid(List<Student> list)
        {
            dgvStudent.Rows.Clear();
            int stt = 1;
            foreach (var s in list)
                dgvStudent.Rows.Add(stt++, s.StudentID, s.FullName, s.Faculty, s.AverageScore);
        }

        private void OpenAddForm_Click(object sender, EventArgs e)
        {
            var ids = studentList.Select(s => s.StudentID).ToList();
            frmEdit frm = new frmEdit(ids);
            frm.OnAddStudent = (id, name, fac, score) => {
                studentList.Add(new Student(id, name, fac, score));
                BindGrid(studentList);
            };
            frm.ShowDialog();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string key = txtSearch.Text.ToLower();
            BindGrid(studentList.Where(s => s.FullName.ToLower().Contains(key)).ToList());
        }
    }
}