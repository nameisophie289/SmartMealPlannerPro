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
            MinimumSize = new Size(800, 600);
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

            // Welcome Panel - Responsive Layout
            var welcomePanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(245, 245, 250),
                ColumnCount = 3,
                RowCount = 3,
                Padding = new Padding(20)
            };
            
            // Column setup: 20% - 60% - 20% for centering
            welcomePanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20));
            welcomePanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));
            welcomePanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20));
            
            // Row setup: 10% - 80% - 10% for centering
            welcomePanel.RowStyles.Add(new RowStyle(SizeType.Percent, 10));
            welcomePanel.RowStyles.Add(new RowStyle(SizeType.Percent, 80));
            welcomePanel.RowStyles.Add(new RowStyle(SizeType.Percent, 10));

            var contentPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                ColumnCount = 1,
                RowCount = 6,
                Padding = new Padding(40, 30, 40, 30)
            };
            
            // Responsive row layout
            contentPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize)); // Title
            contentPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize)); // Subtitle
            contentPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize)); // Version
            contentPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 20)); // Spacer
            contentPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); // Features
            contentPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize)); // Button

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
                Dock = DockStyle.Top,
                TextAlign = ContentAlignment.TopLeft
            };

            var subtitleLabel = new Label
            {
                Text = "Your Personal Nutrition & Meal Planning Assistant",
                Font = new Font("Segoe UI", 12F, FontStyle.Regular),
                ForeColor = Color.FromArgb(127, 140, 141),
                AutoSize = true,
                Dock = DockStyle.Top,
                Padding = new Padding(0, 10, 0, 0)
            };

            var versionLabel = new Label
            {
                Text = "Version 4.2",
                Font = new Font("Segoe UI", 9F, FontStyle.Italic),
                ForeColor = Color.FromArgb(149, 165, 166),
                AutoSize = true,
                Dock = DockStyle.Top,
                Padding = new Padding(0, 5, 0, 0)
            };

            var spacer = new Label { AutoSize = false, Height = 20 };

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
                Dock = DockStyle.Fill,
                Padding = new Padding(20, 10, 0, 10)
            };

            var buttonPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Height = 60,
                Padding = new Padding(0, 10, 0, 0)
            };

            var getStartedBtn = new Button
            {
                Text = "🚀 Get Started - Set Up Profile",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Height = 50,
                Dock = DockStyle.None,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                Cursor = Cursors.Hand,
                MinimumSize = new Size(250, 50),
                MaximumSize = new Size(600, 50)
            };
            getStartedBtn.FlatAppearance.BorderSize = 0;
            getStartedBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(39, 174, 96);
            getStartedBtn.Click += (_,__) => new ProfileForm().ShowDialog();
            
            // Center the button horizontally
            buttonPanel.Resize += (s, e) => {
                var panel = s as Panel;
                if (panel == null || panel.Controls.Count == 0) return;
                var btn = panel.Controls[0];
                var btnWidth = Math.Min(600, Math.Max(250, panel.Width - 100));
                btn.Width = btnWidth;
                btn.Left = (panel.Width - btnWidth) / 2;
            };
            
            buttonPanel.Controls.Add(getStartedBtn);

            contentPanel.Controls.Add(titleLabel, 0, 0);
            contentPanel.Controls.Add(subtitleLabel, 0, 1);
            contentPanel.Controls.Add(versionLabel, 0, 2);
            contentPanel.Controls.Add(spacer, 0, 3);
            contentPanel.Controls.Add(featuresLabel, 0, 4);
            contentPanel.Controls.Add(buttonPanel, 0, 5);
            
            welcomePanel.Controls.Add(contentPanel, 1, 1);
            Controls.Add(welcomePanel);
        }
    }
}
