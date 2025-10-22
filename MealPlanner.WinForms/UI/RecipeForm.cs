using System;
using System.Drawing;
using System.Windows.Forms;
using MealPlanner.WinForms.Domain;
// explicit alias to avoid ambiguity
using WinFormsTimer = System.Windows.Forms.Timer;

namespace MealPlanner.WinForms.UI
{
    public class RecipeForm : Form
    {
        private Meal meal;
        private WinFormsTimer timer = new() { Interval = 1000 };
        private int remaining = 0;
        private Label lblTimer = new(){ Text = "⏱️ Timer: 00:00", AutoSize = false, Height = 50, TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 16F, FontStyle.Bold), ForeColor = Color.FromArgb(52, 73, 94), BackColor = Color.FromArgb(236, 240, 241) };
        public RecipeForm(Meal meal)
        {
            this.meal = meal;
            Text = $"🍳 Recipe - {meal.Name}";
            Width = 700; Height = 600;
            MinimumSize = new Size(500, 450);
            BackColor = Color.FromArgb(245, 245, 250);
            StartPosition = FormStartPosition.CenterScreen;
            var split = new TableLayoutPanel{ Dock = DockStyle.Fill, ColumnCount=1, RowCount=5, Padding = new Padding(15), BackColor = Color.FromArgb(245, 245, 250) };
            split.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            split.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            split.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            split.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            split.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            var macroLabel = new Label{ 
                Text=$"🔥 {meal.Macro.Calories} kcal  |  💪 Protein: {meal.Macro.ProteinG}g  |  🍞 Carbs: {meal.Macro.CarbsG}g  |  🥑 Fat: {meal.Macro.FatG}g", 
                AutoSize = false, 
                Height = 40,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(52, 73, 94),
                Padding = new Padding(10, 10, 10, 10)
            };
            split.Controls.Add(macroLabel, 0, 0);
            
            var txtIng = new TextBox{ Multiline=true, ReadOnly=true, Dock=DockStyle.Fill, Text=meal.Ingredients ?? "No ingredients", Font = new Font("Segoe UI", 10F), BackColor = Color.White, BorderStyle = BorderStyle.None, Padding = new Padding(10) };
            var txtIns = new TextBox{ Multiline=true, ReadOnly=true, Dock=DockStyle.Fill, Text=meal.Instructions ?? "No instructions", Font = new Font("Segoe UI", 10F), BackColor = Color.White, BorderStyle = BorderStyle.None, Padding = new Padding(10) };
            
            var gboxIng = new GroupBox{ Text="🛒 Ingredients", Dock=DockStyle.Fill, Font = new Font("Segoe UI", 11F, FontStyle.Bold), ForeColor = Color.FromArgb(52, 73, 94), BackColor = Color.White, Padding = new Padding(10) };
            gboxIng.Controls.Add(txtIng);
            split.Controls.Add(gboxIng, 0, 1);
            
            var gboxIns = new GroupBox{ Text="👨‍🍳 Instructions", Dock=DockStyle.Fill, Font = new Font("Segoe UI", 11F, FontStyle.Bold), ForeColor = Color.FromArgb(52, 73, 94), BackColor = Color.White, Padding = new Padding(10) };
            gboxIns.Controls.Add(txtIns);
            split.Controls.Add(gboxIns, 0, 2);

            var pnlTimers = new FlowLayoutPanel{ Dock=DockStyle.Fill, AutoSize=false, Height = 60, BackColor = Color.White, Padding = new Padding(10, 10, 10, 10) };
            foreach (var m in new[]{5,10,15})
            {
                var b = new Button{ 
                    Text=$"⏱️ {m} min", 
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                    BackColor = Color.FromArgb(46, 204, 113),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Width = 90,
                    Height = 40,
                    Cursor = Cursors.Hand
                };
                b.FlatAppearance.BorderSize = 0;
                b.Click += (_,__) => StartTimer(m*60);
                pnlTimers.Controls.Add(b);
            }
            var custom = new NumericUpDown{ Minimum=1, Maximum=120, Value=3, Font = new Font("Segoe UI", 10F), Width = 60, Height = 40 };
            var bCustom = new Button{ 
                Text="🕐 Custom", 
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Width = 100,
                Height = 40,
                Cursor = Cursors.Hand
            };
            bCustom.FlatAppearance.BorderSize = 0;
            bCustom.Click += (_,__) => StartTimer((int)custom.Value*60);
            pnlTimers.Controls.Add(custom);
            pnlTimers.Controls.Add(bCustom);
            split.Controls.Add(pnlTimers,0,3);
            split.Controls.Add(lblTimer,0,4);
            Controls.Add(split);

            timer.Tick += (_,__) => {
                remaining--;
                if (remaining < 0){
                    timer.Stop();
                    System.Media.SystemSounds.Beep.Play();
                    lblTimer.Text = "✅ Timer Complete!";
                    lblTimer.BackColor = Color.FromArgb(46, 204, 113);
                    lblTimer.ForeColor = Color.White;
                } else {
                    lblTimer.Text = $"⏱️ Timer: {remaining/60:00}:{remaining%60:00}";
                    lblTimer.BackColor = Color.FromArgb(236, 240, 241);
                    lblTimer.ForeColor = Color.FromArgb(52, 73, 94);
                }
            };
        }

        private void StartTimer(int seconds){ 
            remaining = seconds; 
            timer.Start();
            lblTimer.BackColor = Color.FromArgb(52, 152, 219);
            lblTimer.ForeColor = Color.White;
        }
    }
}
