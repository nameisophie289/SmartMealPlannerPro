using System.Drawing;
using System.Windows.Forms;

namespace MealPlanner.WinForms.UI
{
    public class MainForm : Form
    {
        private MenuStrip menu = new();
        public MainForm()
        {
            Text = "Smart Meal Planner Pro";
            Width = 1200; Height = 800;
            BackColor = Color.FromArgb(245, 245, 250);
            StartPosition = FormStartPosition.CenterScreen;

            // Enhanced Menu
            menu.BackColor = Color.FromArgb(52, 73, 94);
            menu.ForeColor = Color.White;
            menu.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            menu.Padding = new Padding(10, 8, 0, 8);

            var profile = new ToolStripMenuItem("👤 Profile") { ForeColor = Color.White };
            var planner = new ToolStripMenuItem("📅 Planner") { ForeColor = Color.White };
            var db = new ToolStripMenuItem("🍽️ Meal Database") { ForeColor = Color.White };
            var exit = new ToolStripMenuItem("❌ Exit") { ForeColor = Color.White };

            profile.Click += (_,__) => new ProfileForm().ShowDialog();
            planner.Click += (_,__) => new PlannerForm().ShowDialog();
            db.Click += (_,__) => new MealDatabaseForm().ShowDialog();
            exit.Click += (_,__) => Close();

            menu.Items.AddRange(new ToolStripItem[]{ profile, planner, db, exit });
            Controls.Add(menu);
            MainMenuStrip = menu;

            // Welcome Panel
            var welcomePanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(245, 245, 250),
                Padding = new Padding(40)
            };

            var contentPanel = new Panel
            {
                Width = 700,
                Height = 500,
                BackColor = Color.White,
                Location = new Point((welcomePanel.Width - 700) / 2, 80)
            };
            contentPanel.Anchor = AnchorStyles.None;

            // Add shadow effect with border
            contentPanel.Paint += (s, e) =>
            {
                var g = e.Graphics;
                using var shadowPen = new Pen(Color.FromArgb(30, 0, 0, 0), 8);
                g.DrawRectangle(shadowPen, 4, 4, contentPanel.Width - 8, contentPanel.Height - 8);
            };

            var titleLabel = new Label
            {
                Text = "🍽️ Smart Meal Planner Pro",
                Font = new Font("Segoe UI", 28F, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 73, 94),
                AutoSize = true,
                Location = new Point(60, 40)
            };

            var subtitleLabel = new Label
            {
                Text = "Your Personal Nutrition & Meal Planning Assistant",
                Font = new Font("Segoe UI", 12F, FontStyle.Regular),
                ForeColor = Color.FromArgb(127, 140, 141),
                AutoSize = true,
                Location = new Point(60, 90)
            };

            var versionLabel = new Label
            {
                Text = "Version 4.2",
                Font = new Font("Segoe UI", 9F, FontStyle.Italic),
                ForeColor = Color.FromArgb(149, 165, 166),
                AutoSize = true,
                Location = new Point(60, 120)
            };

            var featuresLabel = new Label
            {
                Text = "✓ Personalized nutrition targets (BMI, BMR, TDEE)\n" +
                       "✓ AI-powered weekly meal planning\n" +
                       "✓ Drag & drop calendar interface\n" +
                       "✓ Smart shopping list generation\n" +
                       "✓ Recipe library with cooking timers\n" +
                       "✓ Export to CSV for easy tracking",
                Font = new Font("Segoe UI", 11F, FontStyle.Regular),
                ForeColor = Color.FromArgb(52, 73, 94),
                AutoSize = true,
                Location = new Point(80, 170)
            };

            var getStartedBtn = new Button
            {
                Text = "🚀 Get Started - Set Up Profile",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Width = 300,
                Height = 50,
                Location = new Point(200, 390),
                Cursor = Cursors.Hand
            };
            getStartedBtn.FlatAppearance.BorderSize = 0;
            getStartedBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(39, 174, 96);
            getStartedBtn.Click += (_,__) => new ProfileForm().ShowDialog();

            contentPanel.Controls.AddRange(new Control[] { titleLabel, subtitleLabel, versionLabel, featuresLabel, getStartedBtn });
            welcomePanel.Controls.Add(contentPanel);
            welcomePanel.Resize += (s, e) =>
            {
                contentPanel.Location = new Point((welcomePanel.Width - 700) / 2, 80);
            };

            Controls.Add(welcomePanel);
        }
    }
}
