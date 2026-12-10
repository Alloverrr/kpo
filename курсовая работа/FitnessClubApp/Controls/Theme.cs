using System.Drawing;
using System.Windows.Forms;

namespace FitnessClubApp.Controls
{
    internal static class Theme
    {
        private static readonly Color Background = Color.FromArgb(255, 240, 245);
        private static readonly Color Light = Color.FromArgb(255, 214, 229);
        private static readonly Color Accent = Color.FromArgb(219, 70, 130);

        public static void Apply(Control control)
        {
            switch (control)
            {
                case Button button:
                    button.FlatStyle = FlatStyle.Flat;
                    button.FlatAppearance.BorderSize = 0;
                    button.BackColor = Accent;
                    button.ForeColor = Color.White;
                    break;

                case DataGridView grid:
                    grid.BackgroundColor = Color.White;
                    grid.GridColor = Light;
                    grid.EnableHeadersVisualStyles = false;
                    grid.ColumnHeadersDefaultCellStyle.BackColor = Light;
                    grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Light;
                    grid.DefaultCellStyle.SelectionBackColor = Accent;
                    grid.DefaultCellStyle.SelectionForeColor = Color.White;
                    break;

                case TabPage page:
                    page.UseVisualStyleBackColor = false;
                    page.BackColor = Background;
                    break;

                case Form or UserControl or Panel:
                    control.BackColor = Background;
                    break;
            }

            foreach (Control child in control.Controls)
                Apply(child);

            // красим и то, что добавится позже
            control.ControlAdded += (_, e) =>
            {
                if (e.Control != null) Apply(e.Control);
            };
        }
    }
}