using System;
using System.Drawing;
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
        private Button btnCopyDay = new(){ Text = "📋 Copy Day", Font = new Font("Segoe UI", 10F, FontStyle.Bold), BackColor = Color.FromArgb(230, 126, 34), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Height = 40, Width = 120, Cursor = Cursors.Hand };
        private Button btnCalendar = new(){ Text = "📅 Calendar", Font = new Font("Segoe UI", 10F, FontStyle.Bold), BackColor = Color.FromArgb(52, 152, 219), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Height = 40, Width = 120, Cursor = Cursors.Hand };
        private Button btnShopWeek = new(){ Text = "🛒 Week List", Font = new Font("Segoe UI", 10F, FontStyle.Bold), BackColor = Color.FromArgb(155, 89, 182), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Height = 40, Width = 120, Cursor = Cursors.Hand };
        private Button btnShopToday = new(){ Text = "🛍️ Today List", Font = new Font("Segoe UI", 10F, FontStyle.Bold), BackColor = Color.FromArgb(142, 68, 173), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Height = 40, Width = 120, Cursor = Cursors.Hand };
        private Button btnExport = new(){ Text = "💾 Export", Font = new Font("Segoe UI", 10F, FontStyle.Bold), BackColor = Color.FromArgb(52, 73, 94), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Height = 40, Width = 100, Cursor = Cursors.Hand };
        private Label lblSummary = new(){ Dock = DockStyle.Bottom, AutoSize = false, Height = 50, Font = new Font("Segoe UI", 10F), BackColor = Color.FromArgb(236, 240, 241), Padding = new Padding(15, 12, 15, 12), ForeColor = Color.FromArgb(52, 73, 94) };
        private ContextMenuStrip ctx = new();

        private string MealsPath => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "MealPlanner", "meals.json");
        private string ProfilePath => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "MealPlanner", "profile.json");
        private string PlanPath => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "MealPlanner", "weeklyplan.json");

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
            btnCopyDay.FlatAppearance.BorderSize = 0;
            btnCalendar.FlatAppearance.BorderSize = 0;
            btnShopWeek.FlatAppearance.BorderSize = 0;
            btnShopToday.FlatAppearance.BorderSize = 0;
            btnExport.FlatAppearance.BorderSize = 0;

            var top = new FlowLayoutPanel{ Dock = DockStyle.Top, AutoSize = false, Height = 60, BackColor = Color.White, Padding = new Padding(10, 10, 10, 10) };
            top.Controls.AddRange(new Control[]{ btnGenerate, btnCopyDay, btnCalendar, btnShopToday, btnShopWeek, btnExport });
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
            btnCopyDay.Click += (_,__) => CopyDay();
            btnCalendar.Click += (_,__) => OpenCalendar();
            btnShopWeek.Click += (_,__) => OpenShopping(false);
            btnShopToday.Click += (_,__) => OpenShopping(true);
            btnExport.Click += (_,__) => ExportCsv();

            grid.MouseDown += Grid_MouseDown;
            
            // Load saved plan on form load
            Load += (_,__) => LoadSavedPlan();
        }

        private void LoadSavedPlan()
        {
            if (!File.Exists(PlanPath)) return;

            try
            {
                var json = File.ReadAllText(PlanPath);
                plan = System.Text.Json.JsonSerializer.Deserialize<WeeklyPlan>(json);
                
                if (plan != null && plan.Days.Count > 0)
                {
                    // Load profile to get target macros
                    if (File.Exists(ProfilePath))
                    {
                        profile = System.Text.Json.JsonSerializer.Deserialize<UserProfile>(File.ReadAllText(ProfilePath));
                        if (profile != null)
                        {
                            var (calories, macro, _, _) = NutritionCalculator.Target(profile);
                            targetMacro = macro;
                            targetCalories = calories;
                        }
                    }
                    
                    BindGrid();
                }
            }
            catch (Exception ex)
            {
                // Silently fail - plan file might be corrupted, user can generate new one
                System.Diagnostics.Debug.WriteLine($"Failed to load saved plan: {ex.Message}");
            }
        }

        private void SavePlan()
        {
            if (plan == null) return;
            
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(PlanPath)!);
                var options = new System.Text.Json.JsonSerializerOptions { WriteIndented = true };
                var json = System.Text.Json.JsonSerializer.Serialize(plan, options);
                File.WriteAllText(PlanPath, json);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to save plan: {ex.Message}", "Save Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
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
            
            // Auto-save the plan
            SavePlan();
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
            SavePlan(); // Auto-save after calendar changes
        }

        private void CopyDay()
        {
            if (plan == null) 
            { 
                MessageBox.Show("Please generate a plan first.", "No Plan", MessageBoxButtons.OK, MessageBoxIcon.Warning); 
                return; 
            }

            // Create a dialog to select source and target days
            var copyDialog = new Form
            {
                Text = "📋 Copy Day Meals",
                Width = 520,
                Height = 280,
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Color.FromArgb(245, 245, 250)
            };

            var mainPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 4,
                Padding = new Padding(20)
            };
            mainPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
            mainPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));
            mainPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            mainPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            mainPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            mainPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            var lblSource = new Label 
            { 
                Text = "Copy from:", 
                AutoSize = true, 
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Padding = new Padding(0, 8, 0, 0)
            };
            var cmbSource = new ComboBox 
            { 
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10F),
                Dock = DockStyle.Fill
            };

            var lblTarget = new Label 
            { 
                Text = "Copy to date:", 
                AutoSize = true, 
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Padding = new Padding(0, 8, 0, 0)
            };
            var dtpTarget = new DateTimePicker
            {
                Font = new Font("Segoe UI", 10F),
                Format = DateTimePickerFormat.Long,
                MinDate = DateTime.Today,
                Value = DateTime.Today.AddDays(7),
                Dock = DockStyle.Fill
            };

            // Populate source dropdown with all days
            foreach (var day in plan.Days)
            {
                cmbSource.Items.Add(new { Display = $"{day.Date:ddd, MMM dd} ({day.Meals.Count} meals, {day.TotalCalories} kcal)", Day = day });
            }
            cmbSource.DisplayMember = "Display";
            if (cmbSource.Items.Count > 0) cmbSource.SelectedIndex = 0;

            var infoLabel = new Label
            {
                Text = "ℹ️ Select a date in the future to copy meals. If the date already exists in your plan, its meals will be replaced.",
                AutoSize = true,
                Font = new Font("Segoe UI", 9F, FontStyle.Italic),
                ForeColor = Color.FromArgb(127, 140, 141),
                Dock = DockStyle.Fill,
                Padding = new Padding(0, 10, 0, 10)
            };

            var buttonPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                AutoSize = true
            };

            var btnOk = new Button 
            { 
                Text = "✅ Copy", 
                DialogResult = DialogResult.OK,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Width = 100,
                Height = 35,
                Cursor = Cursors.Hand
            };
            btnOk.FlatAppearance.BorderSize = 0;

            var btnCancel = new Button 
            { 
                Text = "❌ Cancel", 
                DialogResult = DialogResult.Cancel,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                BackColor = Color.FromArgb(231, 76, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Width = 100,
                Height = 35,
                Cursor = Cursors.Hand,
                Margin = new Padding(10, 0, 0, 0)
            };
            btnCancel.FlatAppearance.BorderSize = 0;

            buttonPanel.Controls.Add(btnCancel);
            buttonPanel.Controls.Add(btnOk);

            mainPanel.Controls.Add(lblSource, 0, 0);
            mainPanel.Controls.Add(cmbSource, 1, 0);
            mainPanel.Controls.Add(lblTarget, 0, 1);
            mainPanel.Controls.Add(dtpTarget, 1, 1);
            mainPanel.SetColumnSpan(infoLabel, 2);
            mainPanel.Controls.Add(infoLabel, 0, 2);
            mainPanel.SetColumnSpan(buttonPanel, 2);
            mainPanel.Controls.Add(buttonPanel, 0, 3);

            copyDialog.Controls.Add(mainPanel);
            copyDialog.AcceptButton = btnOk;
            copyDialog.CancelButton = btnCancel;

            if (copyDialog.ShowDialog() == DialogResult.OK)
            {
                var sourceItem = cmbSource.SelectedItem as dynamic;
                if (sourceItem == null) return;

                var sourceDay = sourceItem.Day as DailyPlan;
                if (sourceDay == null) return;

                var targetDate = DateOnly.FromDateTime(dtpTarget.Value);

                if (sourceDay.Date == targetDate)
                {
                    MessageBox.Show("Source and target dates cannot be the same!", "Invalid Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Check if target date already exists in the plan
                var targetDay = plan.Days.FirstOrDefault(d => d.Date == targetDate);

                if (targetDay != null)
                {
                    // Target day exists - replace meals
                    var result = MessageBox.Show(
                        $"The date {targetDate:MMM dd, yyyy} already exists in your plan with {targetDay.Meals.Count} meals.\n\nDo you want to replace them?",
                        "Replace Existing Meals?",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (result == DialogResult.No) return;

                    targetDay.Meals.Clear();
                    foreach (var meal in sourceDay.Meals)
                    {
                        targetDay.Meals.Add(meal);
                    }
                }
                else
                {
                    // Target day doesn't exist - create new day
                    targetDay = new DailyPlan { Date = targetDate };
                    foreach (var meal in sourceDay.Meals)
                    {
                        targetDay.Meals.Add(meal);
                    }
                    plan.Days.Add(targetDay);
                    plan.Days = plan.Days.OrderBy(d => d.Date).ToList();
                }

                BindGrid();
                SavePlan(); // Auto-save after copying
                MessageBox.Show($"✅ Successfully copied {sourceDay.Meals.Count} meals from {sourceDay.Date:MMM dd} to {targetDate:MMM dd, yyyy}!", 
                    "Copy Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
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
