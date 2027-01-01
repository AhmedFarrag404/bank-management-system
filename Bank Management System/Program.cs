using BankBusinessLayer;
using BankMangementSystem;

namespace Bank_Management_System
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.ThreadException += (s, e) => MessageBox.Show(e.Exception.Message);
            try
            {
                if (clsUser.CreateDefaultAdminIfNeeded())
                {
                    MessageBox.Show("First admin account created.\nUsername: admin\nPassword: admin");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }
            while (true)
            {
                using (var login = new Login())
                {
                    if (login.ShowDialog() != DialogResult.OK)
                        break;
                }

                using (var main = new BankSystem())
                {
                    if (main.ShowDialog() != DialogResult.Retry)
                        break;
                }
            }
        }
    }
}