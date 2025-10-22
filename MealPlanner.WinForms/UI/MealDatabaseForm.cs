using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using MealPlanner.WinForms.Domain;
using MealPlanner.WinForms.Services;

namespace MealPlanner.WinForms.UI
{
    public class MealDatabaseForm : Form
    {
        private DataGridView grid = new(){ Dock = DockStyle.Fill, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = Color.White, BorderStyle = BorderStyle.None, Font = new Font("Segoe UI", 9.5F), RowTemplate = { Height = 32 }, EnableHeadersVisualStyles = false };
        private Button btnAdd = new(){ Text = "➕ Auto Generate", Font = new Font("Segoe UI", 10F, FontStyle.Bold), BackColor = Color.FromArgb(46, 204, 113), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Height = 40, Width = 150, Cursor = Cursors.Hand };
        private Button btnSave = new(){ Text = "💾 Save All", Font = new Font("Segoe UI", 10F, FontStyle.Bold), BackColor = Color.FromArgb(52, 152, 219), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Height = 40, Width = 120, Cursor = Cursors.Hand };
        private Button btnImport = new(){ Text = "📥 Import", Font = new Font("Segoe UI", 10F, FontStyle.Bold), BackColor = Color.FromArgb(155, 89, 182), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Height = 40, Width = 110, Cursor = Cursors.Hand };
        private Button btnExport = new(){ Text = "📤 Export", Font = new Font("Segoe UI", 10F, FontStyle.Bold), BackColor = Color.FromArgb(52, 73, 94), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Height = 40, Width = 110, Cursor = Cursors.Hand };
        private ComboBox filterType = new(){ DropDownStyle = ComboBoxStyle.DropDownList, DataSource = Enum.GetValues(typeof(MealType)), Font = new Font("Segoe UI", 10F), Height = 40 };
        private string MealsPath => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "MealPlanner", "meals.json");

        public MealDatabaseForm()
        {
            Text = "🍽️ Meal Database Manager";
            Width = 1200; Height = 700;
            MinimumSize = new Size(800, 500);
            BackColor = Color.FromArgb(245, 245, 250);
            StartPosition = FormStartPosition.CenterScreen;

            // Remove button borders
            btnAdd.FlatAppearance.BorderSize = 0;
            btnSave.FlatAppearance.BorderSize = 0;
            btnImport.FlatAppearance.BorderSize = 0;
            btnExport.FlatAppearance.BorderSize = 0;

            var panel = new FlowLayoutPanel{ Dock = DockStyle.Top, AutoSize = false, Height = 60, BackColor = Color.White, Padding = new Padding(10, 10, 10, 10) };
            panel.Controls.AddRange(new Control[]{ new Label{ Text="🔍 Filter:", AutoSize = true, Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = Color.FromArgb(52, 73, 94), Padding = new Padding(0, 10, 5, 0) }, filterType, btnAdd, btnSave, btnImport, btnExport });
            Controls.Add(panel);
            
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

            Load += (_,__) => RefreshData();
            btnAdd.Click += (_,__) => AutoGenerate();
            btnSave.Click += (_,__) => SaveAll();
            btnImport.Click += (_,__) => ImportJson();
            btnExport.Click += (_,__) => ExportJson();
            filterType.SelectedIndexChanged += (_,__) => RefreshData();
        }

        private void RefreshData()
        {
            var repo = new FileMealRepository(MealsPath);
            var meals = repo.GetAll().OrderBy(m => m.Type).ThenBy(m => m.Name).ToList();
            var type = (MealType)filterType.SelectedItem!;
            var filtered = meals.Where(m => m.Type == type).ToList();
            grid.DataSource = filtered;
        }

        private void AutoGenerate()
        {
            var list = ((System.Collections.IEnumerable)grid.DataSource).Cast<Meal>().ToList();
            for (int i=0;i<5;i++)
            {
                list.Add(new Meal{
                    Name=$"New {(MealType)filterType.SelectedItem!} {i+1}",
                    Type=(MealType)filterType.SelectedItem!,
                    Macro=new Macro(25+i*2, 40+i*5, 8+i),
                    Ingredients="Auto: protein, carb source, vegetables",
                    Instructions="Edit with your own recipe steps."
                });
            }
            grid.DataSource = list.ToList();
        }

        private void SaveAll()
        {
            var all = ((System.Collections.IEnumerable)grid.DataSource).Cast<Meal>().ToList();
            var repo = new FileMealRepository(MealsPath);
            var current = repo.GetAll().ToList();
            current.RemoveAll(m => m.Type == (MealType)filterType.SelectedItem!);
            current.AddRange(all);
            repo.SaveAll(current);
            MessageBox.Show("Saved database.");
        }

        private void ImportJson()
        {
            var ofd = new OpenFileDialog{ Filter = "JSON|*.json" };
            if (ofd.ShowDialog() != DialogResult.OK) return;
            var imported = System.Text.Json.JsonSerializer.Deserialize<List<Meal>>(File.ReadAllText(ofd.FileName)) ?? new List<Meal>();
            var repo = new FileMealRepository(MealsPath);
            var current = repo.GetAll().ToList();
            current.AddRange(imported);
            repo.SaveAll(current);
            RefreshData();
        }

        private void ExportJson()
        {
            var sfd = new SaveFileDialog{ Filter = "JSON|*.json", FileName = "meals.json" };
            if (sfd.ShowDialog() != DialogResult.OK) return;
            var repo = new FileMealRepository(MealsPath);
            var data = repo.GetAll().ToList();
            File.WriteAllText(sfd.FileName, System.Text.Json.JsonSerializer.Serialize(data, new System.Text.Json.JsonSerializerOptions{ WriteIndented = true }));
            MessageBox.Show("Exported.");
        }
    }
}
