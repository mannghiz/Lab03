using System;
using System.Windows.Forms;

namespace Lab03_03
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // QUAN TRỌNG: Phải là new frmQLSV()
            Application.Run(new frmQLSV());
        }
    }
}