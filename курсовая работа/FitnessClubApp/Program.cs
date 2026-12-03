using System;
using System.Windows.Forms;
using FitnessClubApp.Forms;

namespace FitnessClubApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            var ctx = new AppContext();

            using var loginForm = new LoginForm(ctx);
            if (loginForm.ShowDialog() == DialogResult.OK && ctx.Auth.CurrentUser != null)
            {
                MessageBox.Show(
                    $"¬ход выполнен: {ctx.Auth.CurrentUser.FullName} ({ctx.Auth.CurrentUser.Role})",
                    "”спешно",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }

            if (ctx.Settings.AutoSaveOnExit)
            {
                ctx.SaveAll();
            }
        }
    }
}