using IA.Domain;
using Microsoft.EntityFrameworkCore;

// Vervang met de werkelijke locatie van je entiteiten

namespace IA.DAL.EF;

public static class DataSeeder
{
    //TODO: Seeding
    public static void Seed(IaDbContext dbContext)
    {
        // ModelBuilder modelBuilder
        // modelBuilder.Entity<Subthema>().HasData(
        //     new Subthema { Title = "Milieu" },
        //     new Subthema { Title = "Technologie" }
        // );
        //
        // modelBuilder.Entity<Question>().HasData(
        //     new Question { Content = "Wat vind je van milieuverandering?" },
        //     new Question { Content = "Hoe belangrijk is technologie voor jou?" }
        // );
        //
        // // En zo verder voor 'Answers' en 'Flows'...
        // modelBuilder.Entity<Answer>().HasData(
        //     new Answer { Content = "Goed", QuestionId = 1 },
        //     new Answer { Content = "Slecht", QuestionId = 1 }
        // );
        //
        // modelBuilder.Entity<Flow>().HasData(
        //     new Flow { }
        // );
    }
}