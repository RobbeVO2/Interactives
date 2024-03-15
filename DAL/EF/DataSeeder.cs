using IA.Domain;
using IA.Domain.Question;
using Microsoft.EntityFrameworkCore;

// Vervang met de werkelijke locatie van je entiteiten

namespace IA.DAL.EF;

public static class DataSeeder
{
    
    public static void Seed(IaDbContext dbContext)
    {
        var pr1 = new Project
        {
            Name = "TestProject", StartDate = new DateTime(2024, 3, 22), EndDate = new DateTime(2024, 6, 26),
            Description = "Testproject for devs"
        };
        var pr2 = new Project
        {
            Name = "Verkiezingen", StartDate = new DateTime(2024, 6, 26),
            Description =
                "Project bedoeld voor verzamelen informatie omtrend verkiezingsvoorkeuren jongeren op vlak van gemeentebestuur"
        };


        var su1 = new Subtheme { Title = "TestThema", Description = "Test thema voor devs" };
        var su2 = new Subtheme
            { Title = "Milieu", Description = "Alle informatie van belang van milieubewustheid tot eigen input" };
        var su3 = new Subtheme { Title = "Technologie" };

        var q1 = new MultipleChoiceQuestion
        {
            Content = "Jij gaf aan dat je waarschijnlijk niet zal gaan stemmen. Om welke reden(en) komt dit?",
        };

        var o1 = new Option { Text = "Geen interesse", Question = q1 };
        var o2 = new Option { Text = "Geen tijd om te gaan stemmen", Question = q1 };
        var o3 = new Option { Text = "Stemkantoor niet beschikbaar", Question = q1 };
        var o4 = new Option { Text = "Mijn stem maakt geen verschil", Question = q1 };
        var o5 = new Option { Text = "Geen idee voor wie ik moet stemmen", Question = q1 };

        q1.Choices = new List<Option> { o1, o2, o3, o4, o5 };


        var q2 = new OpenQuestion { Content = "Wat vind je van milieuverandering?" };
        var q3 = new RangeQuestion { Content = "Hoe belangrijk is technologie voor jou?", Minimum = 1, Maximum = 5 };
        var q4 = new OpenQuestion { Content = "Wat vind je van milieuverandering?" };
        var q5 = new RangeQuestion { Content = "Hoe belangrijk is technologie voor jou?", Minimum = 1, Maximum = 5 };


        var op1 = new Option
        {
            Text =
                "Het verder ontwikkelen van artificiële inteligentie dan het punt waar we nu zijn zal een keerpunt zijn in de volledige creative jobmarkt.",
            NextQuestionId = 3
        };
        var op2 = new Option
            { Text = "het grootste obstakel voor de mens op dit moment is het stoppen van de opwarming van de aarde" };


        var an1 = new Answer { Content = "Goed" };
        var an2 = new Answer { Content = "Slecht" };


        var fl1 = new Flow { Name = "TestFlow", Type = "circulair" };
        var fl2 = new Flow { Name = "Verkiezingen 2024", Type = "lineair" };


        var se1 = new Session
            { StartTime = new DateTime(2024, 3, 22, 11, 0, 0), EndTime = new DateTime(2024, 3, 22, 11, 10, 17) };
        var se2 = new Session { StartTime = new DateTime(2024, 6, 26, 14, 0, 0) };


        pr1.Flows = new List<Flow>
        {
            fl1
        };

        pr2.Flows = new List<Flow>
        {
            fl2
        };

        fl1.Project = pr1;
        fl1.Subthemes = new List<Subtheme>
        {
            su1
        };
        fl1.Sessions = new List<Session>
        {
            se1
        };

        fl2.Project = pr2;
        fl2.Subthemes = new List<Subtheme>
        {
            su2,
            su3
        };
        fl2.Sessions = new List<Session>
        {
            se2
        };

        su1.Flow = fl1;
        su1.Questions = new List<Question>
        {
            q1,
            q2,
            q3
        };

        su2.Flow = fl2;
        su2.Questions = new List<Question>
        {
            q4
        };

        su3.Flow = fl2;
        su3.Questions = new List<Question>
        {
            q5
        };

        q1.Subtheme = su1;
        q1.Choices = new List<Option>
        {
            op1,
            op2
        };

        q2.Subtheme = su1;

        q3.Subtheme = su1;

        q4.Subtheme = su2;
        q4.Answers = new List<Answer>
        {
            an1,
            an2
        };

        q5.Subtheme = su3;

        op1.Question = q1;
        op2.Question = q1;

        an1.Question = q4;

        an2.Question = q4;

        se1.Flow = fl1;

        se2.Flow = fl2;

        dbContext.Projects.AddRange(
            pr1,
            pr2
        );

        dbContext.Subthemes.AddRange(
            su1,
            su2,
            su3
        );

        dbContext.Questions.AddRange(
            q1,
            q2,
            q3,
            q4,
            q5
        );

        dbContext.Options.AddRange(
            op1,
            op2
        );

        dbContext.Answers.AddRange(
            an1,
            an2
        );

        dbContext.Flows.AddRange(
            fl1,
            fl2
        );

        dbContext.Sessions.AddRange(
            se1,
            se2
        );

        dbContext.SaveChanges();
    }
}