using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using MealPlanner.WinForms.Domain;

namespace MealPlanner.WinForms.UI
{
    public class CalendarViewForm : Form
    {
        private WeeklyPlan plan;
        private TableLayoutPanel table = new(){ Dock = DockStyle.Fill, ColumnCount = 7, RowCount = 1, BackColor = Color.FromArgb(245, 245, 250), Padding = new Padding(10), CellBorderStyle = TableLayoutPanelCellBorderStyle.Single };

        public CalendarViewForm(WeeklyPlan plan)
        {
            this.plan = plan;
            Text = "📅 Calendar View - Drag & Drop Meals";
            Width = 1300; Height = 700;
            MinimumSize = new Size(900, 500);
            BackColor = Color.FromArgb(245, 245, 250);
            StartPosition = FormStartPosition.CenterScreen;
            for (int i=0;i<7;i++) table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f/7f));
            Controls.Add(table);
            Load += (_,__) => Build();
        }

        private void Build()
        {
            table.Controls.Clear();
            var colors = new[] { 
                Color.FromArgb(231, 76, 60),   // Red
                Color.FromArgb(230, 126, 34),  // Orange
                Color.FromArgb(241, 196, 15),  // Yellow
                Color.FromArgb(46, 204, 113),  // Green
                Color.FromArgb(52, 152, 219),  // Blue
                Color.FromArgb(155, 89, 182),  // Purple
                Color.FromArgb(52, 73, 94)     // Dark Gray
            };
            int colorIndex = 0;
            foreach (var d in plan.Days)
            {
                var panel = new Panel{ Dock = DockStyle.Fill, Padding = new Padding(6), BackColor = Color.White };
                var lbl = new Label{ 
                    Text = d.Date.ToString("ddd\ndd/MM"), 
                    Dock = DockStyle.Top, 
                    AutoSize = false, 
                    Height = 55,
                    TextAlign = System.Drawing.ContentAlignment.MiddleCenter,
                    Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                    BackColor = colors[colorIndex++ % colors.Length],
                    ForeColor = Color.White,
                    Padding = new Padding(5)
                };
                var list = new ListBox{ 
                    Dock = DockStyle.Fill, 
                    AllowDrop = true,
                    Font = new Font("Segoe UI", 9.5F),
                    BorderStyle = BorderStyle.None,
                    BackColor = Color.White,
                    ItemHeight = 26
                };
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
