using System;
using System.Linq;
using System.Windows.Forms;
using MealPlanner.WinForms.Domain;

namespace MealPlanner.WinForms.UI
{
    public class CalendarViewForm : Form
    {
        private WeeklyPlan plan;
        private TableLayoutPanel table = new(){ Dock = DockStyle.Fill, ColumnCount = 7, RowCount = 1 };

        public CalendarViewForm(WeeklyPlan plan)
        {
            this.plan = plan;
            Text = "Calendar - Drag & Drop meals between days";
            Width = 1200; Height = 600;
            for (int i=0;i<7;i++) table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f/7f));
            Controls.Add(table);
            Load += (_,__) => Build();
        }

        private void Build()
        {
            table.Controls.Clear();
            foreach (var d in plan.Days)
            {
                var panel = new Panel{ Dock = DockStyle.Fill, Padding = new Padding(6) };
                var lbl = new Label{ Text = d.Date.ToString("ddd\ndd/MM"), Dock = DockStyle.Top, AutoSize = true, TextAlign = System.Drawing.ContentAlignment.MiddleCenter };
                var list = new ListBox{ Dock = DockStyle.Fill, AllowDrop = true };
                list.Tag = d;
                foreach (var m in d.Meals) list.Items.Add(m.Name);

                list.MouseDown += (s,e) => {
                    if (list.SelectedItem is string name && !string.IsNullOrWhiteSpace(name))
                        list.DoDragDrop(name, DragDropEffects.Move);
                };
                list.DragEnter += (s,e) => { e.Effect = DragDropEffects.Move; };
                list.DragDrop += (s,e) => {
                    var mealName = e.Data?.GetData(typeof(string)) as string;
                    if (string.IsNullOrWhiteSpace(mealName)) return;

                    ListBox? src = null;
                    foreach (var control in table.Controls)
                    {
                        if (control is not Panel p) continue;
                        var lb = p.Controls.OfType<ListBox>().FirstOrDefault();
                        if (lb is null) continue;
                        var hasItem = lb.Items.Cast<object?>().Any(i => string.Equals(i?.ToString(), mealName, StringComparison.Ordinal));
                        if (hasItem) { src = lb; break; }
                    }
                    if (src is null || src == list) return;

                    var srcDay = src.Tag as DailyPlan;
                    var dstDay = list.Tag as DailyPlan;
                    if (srcDay is null || dstDay is null) return;

                    var meal = srcDay.Meals.FirstOrDefault(m => string.Equals(m.Name, mealName, StringComparison.Ordinal));
                    if (meal is null) return;

                    srcDay.Meals.Remove(meal);
                    dstDay.Meals.Add(meal);

                    src.Items.Remove(mealName);
                    list.Items.Add(mealName);
                };

                var ctx = new ContextMenuStrip();
                ctx.Items.Add("View Recipe", null, (_,__) => {
                    var name = list.SelectedItem?.ToString();
                    if (!string.IsNullOrWhiteSpace(name)) OpenRecipe(d, name);
                });
                panel.ContextMenuStrip = ctx;
                list.ContextMenuStrip = ctx;

                panel.Controls.Add(list);
                panel.Controls.Add(lbl);
                table.Controls.Add(panel);
            }
        }

        private void OpenRecipe(DailyPlan d, string name)
        {
            var meal = d.Meals.FirstOrDefault(m => m.Name==name);
            if (meal==null) return;
            new RecipeForm(meal).ShowDialog();
        }
    }
}
