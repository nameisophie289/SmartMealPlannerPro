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
        private DataGridView grid = new(){ Dock = DockStyle.Fill, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
        private Button btnAdd = new(){ Text = "Auto Generate" };
        private Button btnSave = new(){ Text = "Save All" };
        private Button btnImport = new(){ Text = "Import JSON" };
        private Button btnExport = new(){ Text = "Export JSON" };
        private ComboBox filterType = new(){ DropDownStyle = ComboBoxStyle.DropDownList, DataSource = Enum.GetValues(typeof(MealType)) };
        private string MealsPath => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "MealPlanner", "meals.json");

        public MealDatabaseForm()
        {
            Text = "Meal Database (CRUD)";
            Width = 1100; Height = 650;

            var panel = new FlowLayoutPanel{ Dock = DockStyle.Top, AutoSize = true };
            panel.Controls.AddRange(new Control[]{ new Label{ Text="Filter:"}, filterType, btnAdd, btnSave, btnImport, btnExport });
            Controls.Add(panel);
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
