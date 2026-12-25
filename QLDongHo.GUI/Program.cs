using System;
using System.Windows.Forms;
using QLDongHo.GUI.Forms.HeThong;

namespace QLDongHo.GUI
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            while (true)
            {
                using (var loginForm = new FormDangNhap())
                {
                    if (loginForm.ShowDialog() != DialogResult.OK)
                        break;
                }

                using (var mainForm = new FormMain())
                {
                    Application.Run(mainForm);
                    if (!mainForm.RestartToLogin)
                        break;
                }
            }
        }
    }
}
