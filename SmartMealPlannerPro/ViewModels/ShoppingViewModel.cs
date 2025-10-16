using SmartMealPlannerPro.Core; using SmartMealPlannerPro.Domain;
namespace SmartMealPlannerPro.ViewModels;
public class ShoppingViewModel
{
    readonly Planner _planner; readonly IShoppingListExporter _exporter = new CsvShoppingListExporter();
    public ShoppingViewModel(Planner p){ _planner=p; }
    public async System.Threading.Tasks.Task<System.Collections.Generic.IEnumerable<(string aisle,string name,double qty,Unit unit)>> BuildAsync()=> await _planner.BuildShoppingAsync();
    public async System.Threading.Tasks.Task<string> ExportCsvAsync(System.Collections.Generic.IEnumerable<(string aisle,string name,double qty,Unit unit)> items){ var path=System.IO.Path.Combine(FileSystem.AppDataDirectory,"shopping.csv"); return await System.Threading.Tasks.Task.Run(()=>_exporter.ExportCsv(items,path)); }
}
