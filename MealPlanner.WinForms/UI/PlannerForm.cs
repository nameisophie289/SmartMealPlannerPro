using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using MealPlanner.WinForms.Domain;
using MealPlanner.WinForms.Services;

namespace MealPlanner.WinForms.UI
{
    public class PlannerForm : Form
    {
        private DataGridView grid = new(){ Dock = DockStyle.Fill, ReadOnly = true, AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = Color.White, BorderStyle = BorderStyle.None, Font = new Font("Segoe UI", 9.5F), RowTemplate = { Height = 32 }, EnableHeadersVisualStyles = false };
        private Button btnGenerate = new(){ Text = "🎲 Generate Plan", Font = new Font("Segoe UI", 10F, FontStyle.Bold), BackColor = Color.FromArgb(46, 204, 113), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Height = 40, Width = 150, Cursor = Cursors.Hand };
        private Button btnCalendar = new(){ Text = "📅 Calendar", Font = new Font("Segoe UI", 10F, FontStyle.Bold), BackColor = Color.FromArgb(52, 152, 219), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Height = 40, Width = 120, Cursor = Cursors.Hand };
        private Button btnShopWeek = new(){ Text = "🛒 Week List", Font = new Font("Segoe UI", 10F, FontStyle.Bold), BackColor = Color.FromArgb(155, 89, 182), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Height = 40, Width = 120, Cursor = Cursors.Hand };
        private Button btnShopToday = new(){ Text = "🛍️ Today List", Font = new Font("Segoe UI", 10F, FontStyle.Bold), BackColor = Color.FromArgb(142, 68, 173), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Height = 40, Width = 120, Cursor = Cursors.Hand };
        private Button btnExport = new(){ Text = "💾 Export", Font = new Font("Segoe UI", 10F, FontStyle.Bold), BackColor = Color.FromArgb(52, 73, 94), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Height = 40, Width = 100, Cursor = Cursors.Hand };
        private Label lblSummary = new(){ Dock = DockStyle.Bottom, AutoSize = false, Height = 50, Font = new Font("Segoe UI", 10F), BackColor = Color.FromArgb(236, 240, 241), Padding = new Padding(15, 12, 15, 12), ForeColor = Color.FromArgb(52, 73, 94) };
        private ContextMenuStrip ctx = new();

        private string MealsPath => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "MealPlanner", "meals.json");
        private string ProfilePath => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "MealPlanner", "profile.json");

        private WeeklyPlan? plan;
        private UserProfile? profile;
        private Macro targetMacro = new Macro(0,0,0);
        private int targetCalories;

        public PlannerForm()
        {
            Text = "Weekly Meal Planner";
            Width = 1100; Height = 700;
            MinimumSize = new Size(800, 500);
            BackColor = Color.FromArgb(245, 245, 250);
            StartPosition = FormStartPosition.CenterScreen;

            // Remove button borders
            btnGenerate.FlatAppearance.BorderSize = 0;
            btnCalendar.FlatAppearance.BorderSize = 0;
            btnShopWeek.FlatAppearance.BorderSize = 0;
            btnShopToday.FlatAppearance.BorderSize = 0;
            btnExport.FlatAppearance.BorderSize = 0;

            var top = new FlowLayoutPanel{ Dock = DockStyle.Top, AutoSize = false, Height = 60, BackColor = Color.White, Padding = new Padding(10, 10, 10, 10) };
            top.Controls.AddRange(new Control[]{ btnGenerate, btnCalendar, btnShopToday, btnShopWeek, btnExport });
            Controls.Add(top);
            
            // Style grid headers
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 73, 94);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(5);
            grid.ColumnHeadersHeight = 35;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 250, 252);
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(52, 152, 219);
            grid.DefaultCellStyle.SelectionForeColor = Color.White;

            Controls.Add(grid);
            Controls.Add(lblSummary);

            btnGenerate.Click += (_,__) => Generate();
            btnCalendar.Click += (_,__) => OpenCalendar();
            btnShopWeek.Click += (_,__) => OpenShopping(false);
            btnShopToday.Click += (_,__) => OpenShopping(true);
            btnExport.Click += (_,__) => ExportCsv();

            grid.MouseDown += Grid_MouseDown;
        }

        private void Generate()
        {
            var repo = new FileMealRepository(MealsPath);
            var meals = repo.GetAll().ToList();

            if (!File.Exists(ProfilePath)) { MessageBox.Show("Please save your profile first."); return; }
            profile = System.Text.Json.JsonSerializer.Deserialize<UserProfile>(File.ReadAllText(ProfilePath))!;
            var (calories, macro, _, _) = NutritionCalculator.Target(profile);
            targetMacro = macro;
            targetCalories = calories;

            var planner = new PlannerService(() => meals);
            plan = planner.BuildWeeklyPlan(profile, macro);
            BindGrid();
        }

        private void BindGrid()
        {
            if (plan == null) return;
            var rows = plan.Days.SelectMany(d => d.Meals.Select(m => new {
                Date = d.Date,
                Meal = m.Name,
                Type = m.Type,
                ProteinG = m.Macro.ProteinG,
                CarbsG = m.Macro.CarbsG,
                FatG = m.Macro.FatG,
                Calories = m.Macro.Calories
            })).ToList();

            grid.DataSource = rows;
            var today = plan.Days.First();
            var delta = today.TotalCalories - targetCalories;
            var deltaColor = delta > 0 ? "🔴" : delta < 0 ? "🔵" : "🟢";
            lblSummary.Text = $"🎯 Daily Target: {targetCalories} kcal  |  📅 Today: {today.TotalCalories} kcal {deltaColor} (Δ {delta:+#;-#;0})  |  💪 P: {targetMacro.ProteinG}g  🍞 C: {targetMacro.CarbsG}g  🥑 F: {targetMacro.FatG}g";
        }

        private void OpenCalendar()
        {
            if (plan == null) { MessageBox.Show("Generate a week first."); return; }
            new CalendarViewForm(plan).ShowDialog();
            BindGrid();
        }

        private void OpenShopping(bool todayOnly)
        {
            if (plan == null) { MessageBox.Show("Generate a week first."); return; }
            if (todayOnly)
            {
                var day = plan.Days.First();
                new ShoppingListForm(new WeeklyPlan { Days = new List<DailyPlan> { day } }).ShowDialog();
            }
            else new ShoppingListForm(plan).ShowDialog();
        }

        private void ExportCsv()
        {
            if (plan == null) return;
            var sfd = new SaveFileDialog{ Filter = "CSV|*.csv", FileName = "MealPlan.csv" };
            if (sfd.ShowDialog() != DialogResult.OK) return;
            using var w = new StreamWriter(sfd.FileName);
            w.WriteLine("Date,Meal,Type,ProteinG,CarbsG,FatG,Calories");
            foreach (var d in plan.Days)
                foreach (var m in d.Meals)
                    w.WriteLine($"{d.Date},{m.Name},{m.Type},{m.Macro.ProteinG},{m.Macro.CarbsG},{m.Macro.FatG},{m.Macro.Calories}");
            MessageBox.Show("Exported.");
        }

        private void Grid_MouseDown(object? sender, MouseEventArgs e)
        {
            if (plan == null) return;
            if (e.Button != MouseButtons.Right) return;
            var hit = grid.HitTest(e.X, e.Y);
            if (hit.RowIndex < 0) return;
            grid.ClearSelection();
            grid.Rows[hit.RowIndex].Selected = true;
            ctx.Items.Clear();
            ctx.Items.Add("Open Recipe", null, (_,__) => OpenRecipeForRow(hit.RowIndex));
            ctx.Show(grid, e.Location);
        }

        private void OpenRecipeForRow(int rowIndex)
        {
            if (plan == null) return;
            var row = grid.Rows[rowIndex];
            var date = (DateOnly)row.Cells["Date"].Value;
            var mealName = row.Cells["Meal"].Value?.ToString();
            if (string.IsNullOrWhiteSpace(mealName)) return;
            var day = plan.Days.FirstOrDefault(d => d.Date == date);
            var meal = day?.Meals.FirstOrDefault(m => m.Name == mealName);
            if (meal != null) new RecipeForm(meal).ShowDialog();
        }
    }
}
