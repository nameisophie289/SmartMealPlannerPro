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
        private DataGridView grid = new(){ Dock = DockStyle.Fill, ReadOnly = true, AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill };
        private Button btnGenerate = new(){ Text = "Generate Week Plan" };
        private Button btnCalendar = new(){ Text = "Calendar View" };
        private Button btnShopWeek = new(){ Text = "Shopping List (Week)" };
        private Button btnShopToday = new(){ Text = "Shopping List (Today)" };
        private Button btnExport = new(){ Text = "Export CSV" };
        private Label lblSummary = new(){ Dock = DockStyle.Bottom, AutoSize = true };
        private ContextMenuStrip ctx = new();

        private string MealsPath => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "MealPlanner", "meals.json");
        private string ProfilePath => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "MealPlanner", "profile.json");

        private WeeklyPlan? plan;
        private UserProfile? profile;
        private Macro targetMacro = new Macro(0,0,0);
        private int targetCalories;

        public PlannerForm()
        {
            Text = "Weekly Planner";
            Width = 1000; Height = 650;

            var top = new FlowLayoutPanel{ Dock = DockStyle.Top, AutoSize = true };
            top.Controls.AddRange(new Control[]{ btnGenerate, btnCalendar, btnShopToday, btnShopWeek, btnExport });
            Controls.Add(top);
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
            lblSummary.Text = $"Daily target: {targetCalories} kcal | Today: {today.TotalCalories} kcal (Δ {delta:+#;-#;0}) | P {targetMacro.ProteinG}g C {targetMacro.CarbsG}g F {targetMacro.FatG}g";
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
