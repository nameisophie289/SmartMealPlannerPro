using System;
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
        private Label lblTimer = new(){ Text = "Timer: 00:00", AutoSize = true };
        public RecipeForm(Meal meal)
        {
            this.meal = meal;
            Text = $"Recipe - {meal.Name}";
            Width = 600; Height = 450;
            var split = new TableLayoutPanel{ Dock = DockStyle.Fill, ColumnCount=1, RowCount=5 };
            split.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            split.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            split.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            split.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            split.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            split.Controls.Add(new Label{ Text=$"Calories: {meal.Macro.Calories} | P {meal.Macro.ProteinG}g C {meal.Macro.CarbsG}g F {meal.Macro.FatG}g", AutoSize=true },0,0);
            var txtIng = new TextBox{ Multiline=true, ReadOnly=true, Dock=DockStyle.Fill, Text=meal.Ingredients ?? "No ingredients" };
            var txtIns = new TextBox{ Multiline=true, ReadOnly=true, Dock=DockStyle.Fill, Text=meal.Instructions ?? "No instructions" };
            split.Controls.Add(new GroupBox{ Text="Ingredients", Dock=DockStyle.Fill, Controls={ txtIng }},0,1);
            split.Controls.Add(new GroupBox{ Text="Instructions", Dock=DockStyle.Fill, Controls={ txtIns }},0,2);

            var pnlTimers = new FlowLayoutPanel{ Dock=DockStyle.Fill, AutoSize=true };
            foreach (var m in new[]{5,10,15})
            {
                var b = new Button{ Text=$"Start {m} min" };
                b.Click += (_,__) => StartTimer(m*60);
                pnlTimers.Controls.Add(b);
            }
            var custom = new NumericUpDown{ Minimum=1, Maximum=120, Value=3 };
            var bCustom = new Button{ Text="Start Custom (min)" };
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
                    lblTimer.Text = "Timer: done!";
                } else {
                    lblTimer.Text = $"Timer: {remaining/60:00}:{remaining%60:00}";
                }
            };
        }

        private void StartTimer(int seconds){ remaining = seconds; timer.Start(); }
    }
}
