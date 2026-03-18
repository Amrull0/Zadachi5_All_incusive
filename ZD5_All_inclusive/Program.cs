using System;
using System.Windows.Forms;
using ZD5_All_inclusive;

namespace ZD5_All_inclusive
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }
}