using GymManagement.Models;

namespace GymManagement.Data;

public static class DbInitializer
{
    public static void Seed(GymDbContext db)
    {
        if (!db.Plans.Any())
        {
            db.Plans.AddRange(
                new Plan { Name = "Basic", DurationDays = 30, Price = 500 },
                new Plan { Name = "Standard", DurationDays = 90, Price = 1300 },
                new Plan { Name = "Premium", DurationDays = 180, Price = 2400 }
            );
        }

        if (!db.Trainers.Any())
        {
            db.Trainers.AddRange(
                new Trainer { Name = "Ahmed Ali", Phone = "01000000001" },
                new Trainer { Name = "Mona Samir", Phone = "01000000002" }
            );
        }

        if (!db.Members.Any())
        {
            db.Members.AddRange(
                new Member { Name = "Mohamed Hassan", Phone = "01011111111" },
                new Member { Name = "Sara Mahmoud", Phone = "01022222222" }
            );
        }

        db.SaveChanges();
    }
}
