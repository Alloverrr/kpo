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

            if (!ctx.Auth.HasAdmin())
            {
                using var setup = new FirstRunForm(ctx);
                if (setup.ShowDialog() != DialogResult.OK)
                    return;
            }

            while (true)
            {
                using var loginForm = new LoginForm(ctx);
                if (loginForm.ShowDialog() != DialogResult.OK || ctx.Auth.CurrentUser == null)
                    break;

                using var mainForm = new MainForm(ctx);
                mainForm.ShowDialog();

                if (!mainForm.LogoutRequested)
                    break;
            }

            if (ctx.Settings.AutoSaveOnExit)
            {
                ctx.SaveAll();
            }
        }
    }
}