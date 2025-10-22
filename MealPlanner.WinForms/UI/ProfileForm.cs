using System;
using System.IO;
using System.Windows.Forms;
using MealPlanner.WinForms.Domain;
using MealPlanner.WinForms.Services;

namespace MealPlanner.WinForms.UI
{
    public class ProfileForm : Form
    {
        private TextBox txtName = new(){ Anchor = AnchorStyles.Left | AnchorStyles.Right };
        private NumericUpDown numAge = new(){ Minimum = 10, Maximum = 100, Value = 20 };
        private NumericUpDown numHeight = new(){ Minimum = 120, Maximum = 230, Value = 170 };
        private NumericUpDown numWeight = new(){ Minimum = 30, Maximum = 220, Value = 70 };
        private ComboBox cmbGender = new(){ DropDownStyle = ComboBoxStyle.DropDownList, DataSource = Enum.GetValues(typeof(Gender)) };
        private ComboBox cmbActivity = new(){ DropDownStyle = ComboBoxStyle.DropDownList, DataSource = Enum.GetValues(typeof(ActivityLevel)) };
        private ComboBox cmbGoal = new(){ DropDownStyle = ComboBoxStyle.DropDownList, DataSource = Enum.GetValues(typeof(Goal)) };
        private CheckBox chkGym = new(){ Text = "Goes to gym" };

        private NumericUpDown numProteinPerKg = new(){ Minimum=1, Maximum=3, DecimalPlaces=1, Increment=0.1M, Value=1.2M };
        private NumericUpDown numFatPercent = new(){ Minimum=15, Maximum=40, Value=25 };

        private Label lblBMI = new(){ AutoSize = true };
        private Label lblBMICat = new(){ AutoSize = true };
        private Label lblBMR = new(){ AutoSize = true };
        private Label lblTDEE = new(){ AutoSize = true };
        private Label lblTarget = new(){ AutoSize = true };
        private Button btnSave = new(){ Text = "Save Profile" };

        private string ProfilePath => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "MealPlanner", "profile.json");

        public ProfileForm()
        {
            Text = "Profile & Targets";
            Width = 740; Height = 520;

            var main = new TableLayoutPanel{ Dock = DockStyle.Fill, ColumnCount=2, RowCount=2 };
            main.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            main.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            main.RowStyles.Add(new RowStyle(SizeType.Percent, 70));
            main.RowStyles.Add(new RowStyle(SizeType.Percent, 30));

            var gInputs = new GroupBox{ Text="Your Details", Dock=DockStyle.Fill };
            var gCalc = new GroupBox{ Text="Calculated Targets", Dock=DockStyle.Fill };

            var grid = new TableLayoutPanel{ Dock=DockStyle.Fill, ColumnCount=2, AutoSize=true };
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));
            void add(string label, Control c){ grid.Controls.Add(new Label{ Text=label, AutoSize=true },0, grid.RowCount); grid.Controls.Add(c,1, grid.RowCount); grid.RowStyles.Add(new RowStyle(SizeType.AutoSize)); grid.RowCount++; }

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

            var calc = new TableLayoutPanel{ Dock=DockStyle.Fill, ColumnCount=2, AutoSize=true };
            void addCalc(string label, Control c){ calc.Controls.Add(new Label{ Text=label, AutoSize=true },0, calc.RowCount); calc.Controls.Add(c,1, calc.RowCount); calc.RowStyles.Add(new RowStyle(SizeType.AutoSize)); calc.RowCount++; }
            addCalc("BMI", lblBMI);
            addCalc("BMI Category", lblBMICat);
            addCalc("BMR", lblBMR);
            addCalc("TDEE", lblTDEE);
            addCalc("Daily Target (kcal & macros)", lblTarget);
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
            lblBMICat.Text = NutritionCalculator.BmiCategory(bmi);
            lblBMR.Text = $"{bmr:F0} kcal";
            lblTDEE.Text = $"{tdee:F0} kcal";
            lblTarget.Text = $"{cals} kcal  |  Protein {macro.ProteinG}g, Carbs {macro.CarbsG}g, Fat {macro.FatG}g";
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
