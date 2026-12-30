using System;
using System.Globalization;
using System.Threading;
using System.Windows.Forms;

namespace Sarf
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Thread.CurrentThread.CurrentCulture = new CultureInfo("en-GB", false);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            while (true)
            {
                using (var signIn = new Login())
                    if (signIn.ShowDialog() != DialogResult.OK) return;

                var session = new Session();
                using (var window = new MainWindow(session))
                {
                    Application.Run(window);
                    if (!window.LoggedOut) return;
                }
            }
        }
    }
}

