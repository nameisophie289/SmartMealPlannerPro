using NUnit.Framework; using Microsoft.EntityFrameworkCore; using SmartMealPlannerPro.Infrastructure; using SmartMealPlannerPro.Core;
namespace SmartMealPlannerPro.Tests;
public class PlannerTests
{
    AppDbContext CreateDb(){ var opt=new DbContextOptionsBuilder<AppDbContext>().UseInMemoryDatabase("t").Options; var db=new AppDbContext(opt); db.Database.EnsureCreated(); return db; }
    [Test] public void TargetCalories_ChangesWithGoal(){ var db=CreateDb(); var p=db.Profiles.First(); var planner=new Planner(db,new GreedyEngine()); var normal=planner.TargetCalories(p); p.Goal=Domain.Goal.GainWeight; Assert.Greater(planner.TargetCalories(p), normal); }
}
