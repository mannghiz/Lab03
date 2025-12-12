using System;
using System.Windows.Forms;

namespace Lab03_03._1
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            // Sửa Form1 thành frmQLSV
            Application.Run(new frmQLSV());
        }
    }
}