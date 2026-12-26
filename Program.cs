using System;
using System.Windows.Forms;

namespace GraduateEmploymentManagementSystem
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new UI.LoginForm()); // 改为 LoginForm
        }
    }
}