using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using MealPlanner.WinForms.Domain;
using System.Collections.Generic;

namespace MealPlanner.WinForms.UI
{
    public class ShoppingListForm : Form
    {
        private TextBox txt = new(){ Dock = DockStyle.Fill, Multiline = true, ScrollBars = ScrollBars.Both, ReadOnly = true, Font = new Font("Segoe UI", 11F), BackColor = Color.White, BorderStyle = BorderStyle.None, Padding = new Padding(20) };
        private Button btnCopy = new(){ Text = "📋 Copy to Clipboard", Dock = DockStyle.Bottom, Font = new Font("Segoe UI", 11F, FontStyle.Bold), BackColor = Color.FromArgb(52, 152, 219), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Height = 50, Cursor = Cursors.Hand };
        public ShoppingListForm(WeeklyPlan plan)
        {
            Text = "🛒 Shopping List";
            Width = 750; Height = 650;
            MinimumSize = new Size(500, 400);
            BackColor = Color.FromArgb(245, 245, 250);
            StartPosition = FormStartPosition.CenterScreen;
            btnCopy.FlatAppearance.BorderSize = 0;
            
            var container = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20), BackColor = Color.FromArgb(245, 245, 250) };
            container.Controls.Add(txt);
            Controls.Add(container);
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
            sb.AppendLine("🛒 SHOPPING LIST");
            sb.AppendLine("═══════════════════════════════════════\n");
            foreach (var (name,count) in groups)
                sb.AppendLine(count>1 ? $"☐  {name} (×{count})" : $"☐  {name}");
            sb.AppendLine("\n═══════════════════════════════════════");
            sb.AppendLine($"Total unique items: {groups.Count()}");
            txt.Text = sb.ToString();
            btnCopy.Click += (_,__) => { 
                Clipboard.SetText(txt.Text); 
                MessageBox.Show("✅ Shopping list copied to clipboard!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information); 
            };
        }
    }
}
