using System;
using System.Windows.Forms;
using ElectricityBillManagementSystem.Forms;
namespace ElectricityBillManagementSystem
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new SplashScreenForm());
        }
    }
}
