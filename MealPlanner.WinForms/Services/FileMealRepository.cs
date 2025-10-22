using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using MealPlanner.WinForms.Domain;

namespace MealPlanner.WinForms.Services
{
    public class FileMealRepository : IMealRepository
    {
        private readonly string _path;
        public FileMealRepository(string path) { _path = path; }

        public IEnumerable<Meal> GetAll()
        {
            if (!File.Exists(_path)) return Seed();
            var json = File.ReadAllText(_path);
            return JsonSerializer.Deserialize<List<Meal>>(json) ?? Seed();
        }

        public void SaveAll(IEnumerable<Meal> meals)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            File.WriteAllText(_path, JsonSerializer.Serialize(meals, options));
        }

        private static List<Meal> Seed()
        {
            return new List<Meal> {
                new Meal { Name="Oats + Greek Yogurt", Type=MealType.Breakfast, HighProtein=true, Macro=new Macro(30,50,10), Ingredients="Rolled oats, Greek yogurt, berries, honey", Instructions="Cook oats with milk. Top with yogurt and berries."},
                new Meal { Name="Yogurt Parfait", Type=MealType.Breakfast, HighProtein=true, Macro=new Macro(22,35,8), Ingredients="Greek yogurt, granola, berries", Instructions="Layer ingredients in a glass."},
                new Meal { Name="Protein Pancakes", Type=MealType.Breakfast, HighProtein=true, Macro=new Macro(28,40,8), Ingredients="Oats, egg whites, banana, baking powder", Instructions="Blend and pan-cook."},
                new Meal { Name="Avocado Toast", Type=MealType.Breakfast, HighProtein=false, Macro=new Macro(10,35,18), Ingredients="Wholegrain bread, avocado, egg", Instructions="Toast bread, mash avocado, top with egg."},

                new Meal { Name="Chicken Brown Rice Bowl", Type=MealType.Lunch, HighProtein=true, Macro=new Macro(45,60,12), Ingredients="Chicken breast, brown rice, broccoli, soy sauce", Instructions="Grill chicken, steam broccoli, serve over rice."},
                new Meal { Name="Turkey Sandwich", Type=MealType.Lunch, HighProtein=true, Macro=new Macro(35,45,12), Ingredients="Turkey, wholegrain bread, lettuce, tomato", Instructions="Assemble sandwich."},
                new Meal { Name="Egg Fried Rice", Type=MealType.Lunch, HighProtein=true, Macro=new Macro(25,60,12), Ingredients="Rice, eggs, peas, soy sauce", Instructions="Fry eggs, then rice and peas."},
                new Meal { Name="Tuna Wrap", Type=MealType.Lunch, HighProtein=true, Macro=new Macro(32,35,9), Ingredients="Wrap, tuna, lettuce, yogurt", Instructions="Mix tuna and yogurt, wrap with lettuce."},
                new Meal { Name="Tofu Stir-fry", Type=MealType.Lunch, HighProtein=true, Macro=new Macro(28,45,14), Ingredients="Tofu, rice, mixed vegetables, stir-fry sauce", Instructions="Stir-fry tofu and veg; serve with rice."},
                new Meal { Name="Beef Burrito Bowl", Type=MealType.Lunch, HighProtein=true, Macro=new Macro(42,55,15), Ingredients="Lean beef, rice, beans, salsa", Instructions="Cook beef; assemble bowl."},

                new Meal { Name="Salmon + Quinoa", Type=MealType.Dinner, HighProtein=true, Macro=new Macro(40,45,18), Ingredients="Salmon fillet, quinoa, lemon, olive oil", Instructions="Bake salmon; cook quinoa."},
                new Meal { Name="Pesto Chicken Pasta", Type=MealType.Dinner, HighProtein=true, Macro=new Macro(38,70,16), Ingredients="Pasta, chicken, pesto, spinach", Instructions="Boil pasta; mix with chicken and pesto."},
                new Meal { Name="Shrimp Stir-fry", Type=MealType.Dinner, HighProtein=true, Macro=new Macro(36,40,10), Ingredients="Shrimp, vegetables, noodles", Instructions="Stir-fry shrimp & veggies; add noodles."},
                new Meal { Name="Lentil Soup", Type=MealType.Dinner, HighProtein=true, Macro=new Macro(24,40,6), Ingredients="Lentils, carrot, celery, stock", Instructions="Simmer until tender."},
                new Meal { Name="Chickpea Curry", Type=MealType.Dinner, HighProtein=false, Macro=new Macro(18,65,14), Ingredients="Chickpeas, tomato, curry paste, rice", Instructions="Simmer curry; serve with rice."},
                new Meal { Name="Steak & Potatoes", Type=MealType.Dinner, HighProtein=true, Macro=new Macro(45,40,20), Ingredients="Sirloin steak, potatoes, green beans", Instructions="Grill steak; roast potatoes; steam beans."},

                new Meal { Name="Banana + Peanut Butter", Type=MealType.Snack, HighProtein=false, Macro=new Macro(8,27,9), Ingredients="Banana, peanut butter", Instructions="Slice banana; add PB."},
                new Meal { Name="Cottage Cheese & Fruit", Type=MealType.Snack, HighProtein=true, Macro=new Macro(20,20,5), Ingredients="Cottage cheese, mixed fruit", Instructions="Combine in bowl."},
                new Meal { Name="Greek Salad", Type=MealType.Snack, HighProtein=false, Macro=new Macro(8,10,14), Ingredients="Cucumber, tomato, feta, olives", Instructions="Chop & toss with olive oil."},
                new Meal { Name="Hummus & Veg", Type=MealType.Snack, HighProtein=false, Macro=new Macro(10,18,12), Ingredients="Hummus, carrot sticks, cucumber", Instructions="Serve as dip."}
            };
        }
    }
}
