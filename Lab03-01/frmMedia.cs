using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab03_01
{
    public partial class frmMedia : Form
    {
        public frmMedia()
        {
            InitializeComponent();
        }

        // Sự kiện Timer: Cập nhật giờ mỗi giây (Sửa lỗi CS1061 của bạn tại đây)
        private void timer1_Tick(object sender, EventArgs e)
        {
            string s = "Hôm nay là ngày: " + DateTime.Now.ToString("dd/MM/yyyy");
            s = s + " - Bây giờ là: " + DateTime.Now.ToString("hh:mm:ss tt");
            toolStripStatusLabel1.Text = s;
        }

        // Sự kiện Menu Exit: Thoát chương trình
        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // Sự kiện Menu Open: Mở file nhạc/video (Bổ sung để tránh lỗi tiếp theo)
        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "Media Files|*.avi;*.mpeg;*.wav;*.midi;*.mp4;*.mp3|All Files|*.*";
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                axWindowsMediaPlayer1.URL = dlg.FileName;
            }
        }

        // Sự kiện Form Load (Có thể cần để bật Timer)
        private void frmMedia_Load(object sender, EventArgs e)
        {
            timer1.Enabled = true; // Đảm bảo timer chạy
            timer1.Start();
        }
    }
}