using System.Windows.Forms;

namespace MealPlanner.WinForms.UI
{
    public class MainForm : Form
    {
        private MenuStrip menu = new();
        public MainForm()
        {
            Text = "Smart Meal Planner";
            Width = 1200; Height = 800;

            var profile = new ToolStripMenuItem("Profile");
            var planner = new ToolStripMenuItem("Planner");
            var db = new ToolStripMenuItem("Meal Database");
            var exit = new ToolStripMenuItem("Exit");

            profile.Click += (_,__) => new ProfileForm().ShowDialog();
            planner.Click += (_,__) => new PlannerForm().ShowDialog();
            db.Click += (_,__) => new MealDatabaseForm().ShowDialog();
            exit.Click += (_,__) => Close();

            menu.Items.AddRange(new ToolStripItem[]{ profile, planner, db, exit });
            Controls.Add(menu);
            MainMenuStrip = menu;
        }
    }
}
