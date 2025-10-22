using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using MealPlanner.WinForms.Domain;
using MealPlanner.WinForms.Services;

namespace MealPlanner.WinForms.UI
{
    public class ProfileForm : Form
    {
        private TextBox txtName = new(){ Anchor = AnchorStyles.Left | AnchorStyles.Right, Font = new Font("Segoe UI", 10F) };
        private NumericUpDown numAge = new(){ Minimum = 10, Maximum = 100, Value = 20, Font = new Font("Segoe UI", 10F) };
        private NumericUpDown numHeight = new(){ Minimum = 120, Maximum = 230, Value = 170, Font = new Font("Segoe UI", 10F) };
        private NumericUpDown numWeight = new(){ Minimum = 30, Maximum = 220, Value = 70, Font = new Font("Segoe UI", 10F) };
        private ComboBox cmbGender = new(){ DropDownStyle = ComboBoxStyle.DropDownList, DataSource = Enum.GetValues(typeof(Gender)), Font = new Font("Segoe UI", 10F) };
        private ComboBox cmbActivity = new(){ DropDownStyle = ComboBoxStyle.DropDownList, DataSource = Enum.GetValues(typeof(ActivityLevel)), Font = new Font("Segoe UI", 10F) };
        private ComboBox cmbGoal = new(){ DropDownStyle = ComboBoxStyle.DropDownList, DataSource = Enum.GetValues(typeof(Goal)), Font = new Font("Segoe UI", 10F) };
        private CheckBox chkGym = new(){ Text = "Goes to gym", Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = Color.FromArgb(52, 73, 94) };

        private NumericUpDown numProteinPerKg = new(){ Minimum=1, Maximum=3, DecimalPlaces=1, Increment=0.1M, Value=1.2M, Font = new Font("Segoe UI", 10F) };
        private NumericUpDown numFatPercent = new(){ Minimum=15, Maximum=40, Value=25, Font = new Font("Segoe UI", 10F) };

        private Label lblBMI = new(){ AutoSize = true, Font = new Font("Segoe UI", 12F, FontStyle.Bold), ForeColor = Color.FromArgb(41, 128, 185) };
        private Label lblBMICat = new(){ AutoSize = true, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
        private Label lblBMR = new(){ AutoSize = true, Font = new Font("Segoe UI", 10F), ForeColor = Color.FromArgb(52, 73, 94) };
        private Label lblTDEE = new(){ AutoSize = true, Font = new Font("Segoe UI", 10F), ForeColor = Color.FromArgb(52, 73, 94) };
        private Label lblTarget = new(){ AutoSize = true, Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = Color.FromArgb(46, 204, 113) };
        private Button btnSave = new(){ Text = "💾 Save Profile", Font = new Font("Segoe UI", 11F, FontStyle.Bold), ForeColor = Color.White, BackColor = Color.FromArgb(52, 152, 219), FlatStyle = FlatStyle.Flat, Height = 45, Cursor = Cursors.Hand };

        private string ProfilePath => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "MealPlanner", "profile.json");

        public ProfileForm()
        {
            Text = "Profile & Nutrition Targets";
            Width = 900; Height = 620;
            MinimumSize = new Size(700, 500);
            BackColor = Color.FromArgb(245, 245, 250);
            StartPosition = FormStartPosition.CenterScreen;
            btnSave.FlatAppearance.BorderSize = 0;

            var main = new TableLayoutPanel{ Dock = DockStyle.Fill, ColumnCount=2, RowCount=2, Padding = new Padding(20), BackColor = Color.FromArgb(245, 245, 250) };
            main.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            main.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            main.RowStyles.Add(new RowStyle(SizeType.Percent, 75));
            main.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            var gInputs = new GroupBox{ Text="👤 Your Details", Dock=DockStyle.Fill, Font = new Font("Segoe UI", 12F, FontStyle.Bold), ForeColor = Color.FromArgb(52, 73, 94), BackColor = Color.White, Padding = new Padding(15) };
            var gCalc = new GroupBox{ Text="📊 Calculated Targets", Dock=DockStyle.Fill, Font = new Font("Segoe UI", 12F, FontStyle.Bold), ForeColor = Color.FromArgb(52, 73, 94), BackColor = Color.White, Padding = new Padding(15) };

            var grid = new TableLayoutPanel{ Dock=DockStyle.Fill, ColumnCount=2, AutoSize=true, BackColor = Color.White, Padding = new Padding(10) };
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));
            void add(string label, Control c){ grid.Controls.Add(new Label{ Text=label, AutoSize=true, Font = new Font("Segoe UI", 10F, FontStyle.Regular), ForeColor = Color.FromArgb(52, 73, 94), Padding = new Padding(0, 5, 0, 5) },0, grid.RowCount); grid.Controls.Add(c,1, grid.RowCount); grid.RowStyles.Add(new RowStyle(SizeType.AutoSize)); grid.RowCount++; }

            add("Name", txtName);
            add("Age", numAge);
            add("Height (cm)", numHeight);
            add("Weight (kg)", numWeight);
            add("Gender", cmbGender);
            add("Activity", cmbActivity);
            add("Goal", cmbGoal);
            add("", chkGym);
            add("Protein per kg (g)", numProteinPerKg);
            add("Fat % of calories", numFatPercent);
            gInputs.Controls.Add(grid);

            var calc = new TableLayoutPanel{ Dock=DockStyle.Fill, ColumnCount=2, AutoSize=true, BackColor = Color.White, Padding = new Padding(10) };
            void addCalc(string label, Control c){ calc.Controls.Add(new Label{ Text=label, AutoSize=true, Font = new Font("Segoe UI", 10F, FontStyle.Regular), ForeColor = Color.FromArgb(52, 73, 94), Padding = new Padding(0, 8, 0, 8) },0, calc.RowCount); calc.Controls.Add(c,1, calc.RowCount); calc.RowStyles.Add(new RowStyle(SizeType.AutoSize)); calc.RowCount++; }
            addCalc("📏 BMI", lblBMI);
            addCalc("📊 Category", lblBMICat);
            addCalc("🔥 BMR", lblBMR);
            addCalc("⚡ TDEE", lblTDEE);
            addCalc("🎯 Daily Target", lblTarget);
            gCalc.Controls.Add(calc);

            main.Controls.Add(gInputs,0,0);
            main.Controls.Add(gCalc,1,0);
            main.SetColumnSpan(btnSave,2);
            btnSave.Dock=DockStyle.Bottom;
            main.Controls.Add(btnSave,0,1);
            Controls.Add(main);

            Load += (_,__) => LoadProfile();
            foreach (var c in new Control[]{ numAge, numHeight, numWeight, cmbGender, cmbActivity, cmbGoal, chkGym, numProteinPerKg, numFatPercent })
                c.TextChanged += (_,__) => Recalc();
            chkGym.CheckedChanged += (_,__) => Recalc();
            numProteinPerKg.ValueChanged += (_,__) => Recalc();
            numFatPercent.ValueChanged += (_,__) => Recalc();
            btnSave.Click += (_,__) => SaveProfile();
        }

        private void Recalc()
        {
            var p = Current();
            var bmi = NutritionCalculator.Bmi(p.WeightKg, p.HeightCm);
            var opt = new NutritionOptions{ ProteinPerKg = (double)numProteinPerKg.Value, FatPercent = (double)numFatPercent.Value/100.0 };
            var (cals, macro, bmr, tdee) = NutritionCalculator.Target(p, opt);
            lblBMI.Text = $"{bmi:F1}";
            var cat = NutritionCalculator.BmiCategory(bmi);
            lblBMICat.Text = cat;
            lblBMICat.ForeColor = cat == "Normal" ? Color.FromArgb(46, 204, 113) : 
                                   cat == "Underweight" ? Color.FromArgb(230, 126, 34) : 
                                   cat == "Overweight" ? Color.FromArgb(243, 156, 18) : 
                                   Color.FromArgb(231, 76, 60);
            lblBMR.Text = $"{bmr:F0} kcal";
            lblTDEE.Text = $"{tdee:F0} kcal";
            lblTarget.Text = $"{cals} kcal  |  P: {macro.ProteinG}g  C: {macro.CarbsG}g  F: {macro.FatG}g";
        }

        private UserProfile Current() => new(
            txtName.Text,
            (int)numAge.Value,
            (double)numHeight.Value,
            (double)numWeight.Value,
            (Gender)cmbGender.SelectedItem!,
            (ActivityLevel)cmbActivity.SelectedItem!,
            chkGym.Checked,
            (Goal)cmbGoal.SelectedItem!
        );

        private void SaveProfile()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(ProfilePath)!);
            File.WriteAllText(ProfilePath, System.Text.Json.JsonSerializer.Serialize(Current()));
            MessageBox.Show("Saved!", "Profile");
        }

        private void LoadProfile()
        {
            if (!File.Exists(ProfilePath)) { Recalc(); return; }
            var p = System.Text.Json.JsonSerializer.Deserialize<UserProfile>(File.ReadAllText(ProfilePath));
            if (p == null) return;
            txtName.Text = p.Name;
            numAge.Value = p.Age;
            numHeight.Value = (decimal)p.HeightCm;
            numWeight.Value = (decimal)p.WeightKg;
            cmbGender.SelectedItem = p.Gender;
            cmbActivity.SelectedItem = p.Activity;
            chkGym.Checked = p.GoesToGym;
            cmbGoal.SelectedItem = p.Goal;
            Recalc();
        }
    }
}
