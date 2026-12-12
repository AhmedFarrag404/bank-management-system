using System;
using System.IO;
using System.Windows.Forms;
using BankSystemWinForms.Core;
using BankSystemWinForms.UI;

namespace BankSystemWinForms
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            EnsureFirstRunAdmin();

            using var login = new frmLogin();
            if (login.ShowDialog() == DialogResult.OK)
            {
                AppSession.CurrentUser = login.LoggedInUser;
                Application.Run(new frmMain());
            }
        }

        /// <summary>
        /// On a brand new install there's no Users.txt yet, and the only way to create a user
        /// is from inside the app - which needs a login. This creates one default admin account
        /// the first time the app runs with no users file, so there's always a way in.
        /// </summary>
        private static void EnsureFirstRunAdmin()
        {
            if (File.Exists("Users.txt")) return;

            var admin = clsUser.GetAddNewUserObject("admin");
            admin.setFirstName("System");
            admin.setLastName("Administrator");
            admin.SetPassword("admin");
            admin.SetPermissions((int)clsUser.enPermissions.eAll);
            admin.Save();

            MessageBox.Show(
                "First-time setup: a default admin account was created.\n\nUsername: admin\nPassword: admin\n\nPlease change the password after logging in.",
                "Welcome", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
