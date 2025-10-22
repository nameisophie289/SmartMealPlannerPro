using System.Linq;
using System.Text;
using System.Windows.Forms;
using MealPlanner.WinForms.Domain;
using System.Collections.Generic;

namespace MealPlanner.WinForms.UI
{
    public class ShoppingListForm : Form
    {
        private TextBox txt = new(){ Dock = DockStyle.Fill, Multiline = true, ScrollBars = ScrollBars.Both, ReadOnly = true };
        private Button btnCopy = new(){ Text = "Copy to Clipboard", Dock = DockStyle.Bottom };
        public ShoppingListForm(WeeklyPlan plan)
        {
            Text = "Shopping List";
            Width = 700; Height = 500;
            Controls.Add(txt);
            Controls.Add(btnCopy);

            var items = new List<string>();
            foreach (var d in plan.Days)
                foreach (var m in d.Meals)
                    if (!string.IsNullOrWhiteSpace(m.Ingredients))
                        items.AddRange(m.Ingredients.Split(',').Select(x => x.Trim()));

            var groups = items.Where(x => x!="")
                              .GroupBy(x => x.ToLower())
                              .OrderBy(g => g.Key)
                              .Select(g => (name:g.First(), count:g.Count()));

            var sb = new StringBuilder();
            sb.AppendLine("Shopping List:");
            foreach (var (name,count) in groups)
                sb.AppendLine(count>1 ? $"- {name} x{count}" : $"- {name}");
            txt.Text = sb.ToString();
            btnCopy.Click += (_,__) => { Clipboard.SetText(txt.Text); MessageBox.Show("Copied!"); };
        }
    }
}
