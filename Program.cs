// Program.cs
// This is where the application starts.
// It opens the LoginForm first.

using System;
using System.Windows.Forms;
using BookstoreApp.Forms;

namespace BookstoreApp
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Start with the Login form
            Application.Run(new LoginForm());
        }
    }
}
