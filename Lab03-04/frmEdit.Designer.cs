namespace Lab03_04
{
    partial class frmEdit
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtStudentID = new System.Windows.Forms.TextBox();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.cmbFaculty = new System.Windows.Forms.ComboBox();
            this.txtScore = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // Cấu hình các Control
            // 
            this.label1.AutoSize = true; this.label1.Location = new System.Drawing.Point(30, 30); this.label1.Text = "Mã SV:";
            this.txtStudentID.Location = new System.Drawing.Point(120, 27); this.txtStudentID.Size = new System.Drawing.Size(200, 20); this.txtStudentID.Name = "txtStudentID";

            this.label2.AutoSize = true; this.label2.Location = new System.Drawing.Point(30, 70); this.label2.Text = "Họ Tên:";
            this.txtFullName.Location = new System.Drawing.Point(120, 67); this.txtFullName.Size = new System.Drawing.Size(200, 20); this.txtFullName.Name = "txtFullName";

            this.label3.AutoSize = true; this.label3.Location = new System.Drawing.Point(30, 110); this.label3.Text = "Khoa:";
            this.cmbFaculty.Location = new System.Drawing.Point(120, 107); this.cmbFaculty.Size = new System.Drawing.Size(200, 21); this.cmbFaculty.Name = "cmbFaculty"; this.cmbFaculty.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            this.label4.AutoSize = true; this.label4.Location = new System.Drawing.Point(30, 150); this.label4.Text = "Điểm:";
            this.txtScore.Location = new System.Drawing.Point(120, 147); this.txtScore.Size = new System.Drawing.Size(100, 20); this.txtScore.Name = "txtScore";

            this.btnAdd.Location = new System.Drawing.Point(120, 200); this.btnAdd.Size = new System.Drawing.Size(90, 30); this.btnAdd.Text = "Thêm"; this.btnAdd.Name = "btnAdd";
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            this.btnExit.Location = new System.Drawing.Point(230, 200); this.btnExit.Size = new System.Drawing.Size(90, 30); this.btnExit.Text = "Thoát"; this.btnExit.Name = "btnExit";
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(380, 260);
            this.Controls.Add(this.btnExit); this.Controls.Add(this.btnAdd); this.Controls.Add(this.txtScore); this.Controls.Add(this.cmbFaculty); this.Controls.Add(this.txtFullName); this.Controls.Add(this.txtStudentID); this.Controls.Add(this.label4); this.Controls.Add(this.label3); this.Controls.Add(this.label2); this.Controls.Add(this.label1);
            this.Name = "frmEdit";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Thêm Sinh Viên";
            this.Load += new System.EventHandler(this.frmEdit_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.TextBox txtStudentID;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.ComboBox cmbFaculty;
        private System.Windows.Forms.TextBox txtScore;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
    }
}