namespace SmartMealPlannerPro.Domain;
public enum Unit { Count, Grams, Kilograms, Milliliters, Liters, Packs }
public enum Goal { Normal, LoseWeight, GainWeight }
public class Ingredient { public int Id{get;set;} public required string Name{get;set;} public string Aisle{get;set;}="General"; public string? DietTag{get;set;} }
public class PantryItem { public int Id{get;set;} public int IngredientId{get;set;} public Ingredient Ingredient{get;set;}=null!; public double Quantity{get;set;} public Unit Unit{get;set;} public System.DateTime? Expiry{get;set;} }
public class RecipeLine { public int Id{get;set;} public int RecipeId{get;set;} public Recipe Recipe{get;set;}=null!; public int IngredientId{get;set;} public Ingredient Ingredient{get;set;}=null!; public double Quantity{get;set;} public Unit Unit{get;set;} }
public class Recipe { public int Id{get;set;} public required string Title{get;set;} public string? DietTag{get;set;} public int Calories{get;set;} public System.Collections.Generic.List<RecipeLine> Lines{get;set;}=new(); }
public class UserProfile { public int Id{get;set;} public int Age{get;set;}=21; public double HeightCm{get;set;}=170; public double WeightKg{get;set;}=65; public string Gender{get;set;}="Male"; public Goal Goal{get;set;}=Goal.Normal; public bool GymMuscle{get;set;} public double BMI=>System.Math.Round(WeightKg/System.Math.Pow(HeightCm/100.0,2),1); }
public class MealPlanEntry { public int Id{get;set;} public System.DateTime Day{get;set;} public string MealType{get;set;}="Dinner"; public int RecipeId{get;set;} public Recipe Recipe{get;set;}=null!; }
