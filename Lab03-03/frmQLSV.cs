using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Lab03_03
{
    public partial class frmQLSV : Form
    {
        // --- KHAI BÁO BIẾN ---
        private DataGridView dgvStudent;

        // SỬA LỖI TẠI ĐÂY: Đổi từ TextBox sang ToolStripTextBox
        private ToolStripTextBox txtSearch;

        private ToolStripButton tsbAdd;

        List<Student> studentList = new List<Student>();

        public frmQLSV()
        {
            // Cấu hình Form Chính
            this.Text = "Quản Lý Sinh Viên (Giao diện Code)";
            this.Size = new Size(800, 500);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Gọi hàm vẽ giao diện
            InitializeCustomInterface();
        }

        private void InitializeCustomInterface()
        {
            // 1. Tạo MenuStrip
            MenuStrip menuStrip = new MenuStrip();
            ToolStripMenuItem mnuChucNang = new ToolStripMenuItem("Chức năng");
            ToolStripMenuItem mnuThem = new ToolStripMenuItem("Thêm mới");
            mnuThem.ShortcutKeys = Keys.Control | Keys.N;
            mnuThem.Click += OpenAddForm_Click;
            mnuChucNang.DropDownItems.Add(mnuThem);
            menuStrip.Items.Add(mnuChucNang);
            this.MainMenuStrip = menuStrip;
            this.Controls.Add(menuStrip);

            // 2. Tạo ToolStrip (Thanh công cụ)
            ToolStrip toolStrip = new ToolStrip();

            tsbAdd = new ToolStripButton("Thêm mới");
            tsbAdd.Image = null;
            tsbAdd.Click += OpenAddForm_Click;

            ToolStripLabel lblSearch = new ToolStripLabel("Tìm kiếm theo tên:");

            // Khởi tạo đúng kiểu ToolStripTextBox
            txtSearch = new ToolStripTextBox();
            txtSearch.Size = new Size(200, 25);
            txtSearch.TextChanged += TxtSearch_TextChanged;

            // Add vào ToolStrip (Lúc này txtSearch đã là ToolStripItem nên không còn lỗi CS0029)
            toolStrip.Items.AddRange(new ToolStripItem[] { tsbAdd, new ToolStripSeparator(), lblSearch, txtSearch });
            this.Controls.Add(toolStrip);

            // 3. Tạo DataGridView (Lưới)
            dgvStudent = new DataGridView();
            dgvStudent.Dock = DockStyle.Fill;
            dgvStudent.AllowUserToAddRows = false;
            dgvStudent.ReadOnly = true;
            dgvStudent.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStudent.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Thêm cột cho lưới
            dgvStudent.Columns.Add("colSTT", "STT");
            dgvStudent.Columns.Add("colID", "Mã Số SV");
            dgvStudent.Columns.Add("colName", "Tên Sinh Viên");
            dgvStudent.Columns.Add("colFaculty", "Khoa");
            dgvStudent.Columns.Add("colScore", "Điểm TB");

            this.Controls.Add(dgvStudent);
            dgvStudent.BringToFront();
            toolStrip.BringToFront();
        }

        // Override OnLoad để nạp dữ liệu khi form hiện lên
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            // Load dữ liệu mẫu
            studentList.Add(new Student("SV01", "Nguyễn Văn A", "Công nghệ thông tin", 8.5f));
            studentList.Add(new Student("SV02", "Trần Thị B", "Ngôn ngữ Anh", 7.0f));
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

        // Hàm mở form thêm
        private void OpenAddForm_Click(object sender, EventArgs e)
        {
            List<string> currentIDs = studentList.Select(s => s.StudentID).ToList();

            // Gọi form Edit (Form này dùng code frmEdit.cs ở bước trước)
            frmEdit frm = new frmEdit(currentIDs);
            frm.OnAddStudent = AddStudentCallback;
            frm.ShowDialog();
        }

        // Callback nhận dữ liệu
        private void AddStudentCallback(string id, string name, string faculty, float score)
        {
            studentList.Add(new Student(id, name, faculty, score));
            BindGrid(studentList);
            MessageBox.Show("Đã thêm sinh viên mới!");
        }

        // Tìm kiếm
        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.ToLower();
            var result = studentList.Where(s => s.FullName.ToLower().Contains(keyword)).ToList();
            BindGrid(result);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // frmQLSV
            // 
            this.ClientSize = new System.Drawing.Size(528, 275);
            this.Name = "frmQLSV";
            this.Load += new System.EventHandler(this.frmQLSV_Load);
            this.ResumeLayout(false);

        }

        private void frmQLSV_Load(object sender, EventArgs e)
        {

        }
    }
}