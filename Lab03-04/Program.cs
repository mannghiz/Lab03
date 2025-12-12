using System;
using System.Windows.Forms;

namespace Lab03_04
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            // Chạy Form Quản Lý đầu tiên
            Application.Run(new frmQLSV());
        }
    }
}