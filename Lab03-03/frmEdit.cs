using System;
using System.Collections.Generic;
using System.Drawing; // Thư viện để chỉnh vị trí (Point, Size)
using System.Windows.Forms; // Thư viện tạo giao diện

namespace Lab03_03
{
    // Khai báo Delegate
    public delegate void AddStudentDelegate(string studentID, string fullName, string faculty, float averageScore);

    public partial class frmEdit : Form
    {
        public AddStudentDelegate OnAddStudent;
        private List<string> existingIDs;

        // Khai báo các Control bằng Code
        private TextBox txtStudentID;
        private TextBox txtFullName;
        private TextBox txtScore;
        private ComboBox cmbFaculty;
        private Button btnAdd;
        private Button btnExit;

        public frmEdit(List<string> ids)
        {
            // Cấu hình Form
            this.Text = "Thêm Sinh Viên";
            this.Size = new Size(400, 300);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            existingIDs = ids;

            // Gọi hàm tự vẽ giao diện
            InitializeCustomComponent();
        }

        // Hàm tự vẽ giao diện (Thay thế cho Designer)
        private void InitializeCustomComponent()
        {
            // 1. Label và TextBox Mã SV
            Label lblID = new Label { Text = "Mã Số SV:", Location = new Point(30, 30), AutoSize = true };
            txtStudentID = new TextBox { Location = new Point(150, 27), Width = 200 };

            // 2. Label và TextBox Tên SV
            Label lblName = new Label { Text = "Tên Sinh Viên:", Location = new Point(30, 70), AutoSize = true };
            txtFullName = new TextBox { Location = new Point(150, 67), Width = 200 };

            // 3. Label và ComboBox Khoa
            Label lblFaculty = new Label { Text = "Khoa:", Location = new Point(30, 110), AutoSize = true };
            cmbFaculty = new ComboBox { Location = new Point(150, 107), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbFaculty.Items.AddRange(new string[] { "Công nghệ thông tin", "Ngôn ngữ Anh", "Quản trị kinh doanh" });
            cmbFaculty.SelectedIndex = 0;

            // 4. Label và TextBox Điểm
            Label lblScore = new Label { Text = "Điểm TB:", Location = new Point(30, 150), AutoSize = true };
            txtScore = new TextBox { Location = new Point(150, 147), Width = 100 };

            // 5. Button Thêm
            btnAdd = new Button { Text = "Thêm Mới", Location = new Point(150, 200), Size = new Size(90, 30), BackColor = Color.LightGreen };
            btnAdd.Click += BtnAdd_Click; // Gán sự kiện Click

            // 6. Button Thoát
            btnExit = new Button { Text = "Thoát", Location = new Point(260, 200), Size = new Size(90, 30) };
            btnExit.Click += (s, e) => this.Close();

            // Thêm tất cả vào Form
            this.Controls.AddRange(new Control[] { lblID, txtStudentID, lblName, txtFullName, lblFaculty, cmbFaculty, lblScore, txtScore, btnAdd, btnExit });
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate
                if (string.IsNullOrWhiteSpace(txtStudentID.Text) || string.IsNullOrWhiteSpace(txtFullName.Text) || string.IsNullOrWhiteSpace(txtScore.Text))
                {
                    MessageBox.Show("Vui lòng nhập đủ thông tin!");
                    return;
                }

                if (existingIDs != null && existingIDs.Contains(txtStudentID.Text))
                {
                    MessageBox.Show("Mã sinh viên đã tồn tại!");
                    return;
                }

                if (!float.TryParse(txtScore.Text, out float score) || score < 0 || score > 10)
                {
                    MessageBox.Show("Điểm phải là số từ 0-10!");
                    return;
                }

                // Gọi Delegate
                OnAddStudent?.Invoke(txtStudentID.Text, txtFullName.Text, cmbFaculty.SelectedItem.ToString(), score);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // frmEdit
            // 
            this.ClientSize = new System.Drawing.Size(284, 261);
            this.Name = "frmEdit";
            this.Load += new System.EventHandler(this.frmEdit_Load);
            this.ResumeLayout(false);

        }

        private void frmEdit_Load(object sender, EventArgs e)
        {

        }
    }
}