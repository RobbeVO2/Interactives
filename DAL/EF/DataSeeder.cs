using IA.Domain;
using IA.Domain.Question;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace IA.DAL.EF;

public static class DataSeeder
{
    
    public static void Seed(IaDbContext dbContext)
    {
        var pr1 = new Project
        {
            Name = "TestProject", StartDate = new DateOnly(2024, 3, 22), EndDate = new DateOnly(2024, 6, 26),
            Description = "Testproject for devs", OwnerCompany = "interactives"
        };
        var pr2 = new Project
        {
            Name = "Verkiezingen", StartDate = new DateOnly(2024, 6, 26),
            Description =
                "Project bedoeld voor verzamelen informatie omtrend verkiezingsvoorkeuren jongeren op vlak van gemeentebestuur",
            OwnerCompany = "Karel De Grote"
        };


        var su1 = new SubTheme { Title = "TestThema", Description = "Test thema voor devs" };
        var su2 = new SubTheme
            { Title = "Milieu", Description = "Alle informatie van belang van milieubewustheid tot eigen input" };
        var su3 = new SubTheme { Title = "Technologie" };
        var su4 = new SubTheme { Title = "Verkiezingen" };
        var q1 = new MultipleChoiceQuestion
        {
            Content = "Jij gaf aan dat je waarschijnlijk niet zal gaan stemmen. Om welke reden(en) komt dit?",
        };

        var o1 = new Option { Text = "Geen interesse" };
        var o2 = new Option { Text = "Geen tijd om te gaan stemmen" };
        var o3 = new Option { Text = "Stemkantoor niet beschikbaar"};
        var o4 = new Option { Text = "Mijn stem maakt geen verschil"};
        var o5 = new Option { Text = "Geen idee voor wie ik moet stemmen"};
        q1.Option = new List<Option> { o1, o2, o3, o4, o5 };

        var q2 = new OpenQuestion { Content = "Wat vind je van milieuverandering?"};
        var q3 = new RangeQuestion { Content = "Hoe belangrijk is technologie voor jou?" };
        var o12 = new Option { Text = "Helemaal niet belangrijk" };
        var o13 = new Option { Text = "niet belangrijk" };
        var o14 = new Option { Text = "gemiddeld" };
        var o15 = new Option { Text = "wel belangrijk" };
        var o16 = new Option { Text = "Heel belangrijk" };
        q3.Option = new List<Option> { o12, o13, o14, o15, o16 };
        
        var q4 = new OpenQuestion { Content = "Wat vind je van milieuverandering?" };
        var q5 = new RangeQuestion { Content = "Hoe belangrijk is technologie voor jou?" };
        var o17 = new Option { Text = "Helemaal niet belangrijk" };
        var o18 = new Option { Text = "niet belangrijk" };
        var o19 = new Option { Text = "gemiddeld" };
        var o20 = new Option { Text = "wel belangrijk" };
        var o21 = new Option { Text = "Heel belangrijk" };
        q5.Option = new List<Option> { o17, o18, o19, o20, o21 };
        var q6 = new OpenQuestion { Content = "Op welke manier zou de gemeente jongeren kunnen betrekken bij het maken bij relevante beleidskeuzes?"};
        var q7 = new OpenQuestion { Content = "Welke politieke partij spreekt jou het meeste aan en waarom?" };
        var q8 = new RangeQuestion { Content = "Iedereen zou moeten stemmen." };
        var o22 = new Option { Text = "Helemaal niet eens" };
        var o23 = new Option { Text = "niet eens" };
        var o24 = new Option { Text = "neutraal" };
        var o25 = new Option { Text = "eens" };
        var o26 = new Option { Text = "Helemaal eens" };
        q8.Option = new List<Option> { o22, o23, o24, o25, o26};
        var q9 = new OpenQuestion
        {
            Content =
                "Als jij de begroting van je stad of gemeente zou opmaken, waar zou je dan in de komende jaren vooral op inzetten?"
        };
        var q10 = new RangeQuestion
            { Content = "Mijn gemeente heeft voldoende aandacht voor de jeugd" };
        var o27 = new Option { Text = "Helemaal niet eens" };
        var o28 = new Option { Text = "niet eens" };
        var o29 = new Option { Text = "neutraal" };
        var o30 = new Option { Text = "eens" };
        var o31 = new Option { Text = "Helemaal eens" };
        q10.Option = new List<Option> { o27, o28, o29, o30, o31};
        
        var q11 = new SingleChoiceQuestion
        {
            Content = "Welke politieke partij is volgends jou nu aan de macht?"} ;
        
        var o6 = new Option { Text = "CD&V" };
        var o7 = new Option { Text = "N-VA" };
        var o8 = new Option { Text = "Vlaams Belang"};
        var o9 = new Option { Text = "Groen"};
        var o10 = new Option { Text = "Open VLD"};
        var o11 = new Option { Text = "PVDA"};
        q11.Option = new List<Option> { o6, o7, o8, o9, o10, o11 };
        
        q1.QuestionOrderPlacement = 2;
        q2.QuestionOrderPlacement = 3;
        q3.QuestionOrderPlacement = 1;
        
        q4.QuestionOrderPlacement = 4;
        q5.QuestionOrderPlacement = 5;
        q6.QuestionOrderPlacement = 6;
        q7.QuestionOrderPlacement = 7;
        q8.QuestionOrderPlacement = 8;
        q9.QuestionOrderPlacement = 9;
        q10.QuestionOrderPlacement = 10;
        q11.QuestionOrderPlacement = 11;

        

        var an1 = new Answer { Content = "Goed" };
        var an2 = new Answer { Content = "Slecht" };


        var fl1 = new Flow { Name = "TestFlow", FlowType = FlowType.Circular };
        var fl2 = new Flow { Name = "Verkiezingen 2024", FlowType = FlowType.Linear };
        dbContext.Flows.AddRange(fl1, fl2);
        dbContext.SaveChanges();
        
        var Ui1 = new UserInfo { Name = "Robbe Ceulemans", Email = "robbe.ceulemans@student.kdg.be", PhoneNumber = "+32427514408"};
        var Ui2 = new UserInfo { Name = "Robbe van Osselaer", Email = "robbe.vanosselaer@student.kdg.be", PhoneNumber = "+32479299774"};
        var Ui3 = new UserInfo { Name = "Jens Mertens", Email = "jens.mertens1@student.kdg.be", PhoneNumber = "+32466094442"};
        var Ui4 = new UserInfo { Name = "Afidullah Hamid", Email = "afidullah.hamid@student.kdg.be", PhoneNumber = "+32443833515"};
        var Ui5 = new UserInfo { Name = "Mathias Leys", Email = "mathias.leys@student.kdg.be", PhoneNumber = "+32488327027"};
        
        var pa1 = new Participant { FlowId = fl1.Id, UserInfo = Ui1};
        var pa2 = new Participant { FlowId = fl1.Id, UserInfo = Ui2};
        var pa3 = new Participant { FlowId = fl1.Id, UserInfo = Ui3};
        var pa4 = new Participant { FlowId = fl2.Id, UserInfo = Ui4};
        var pa5 = new Participant { FlowId = fl1.Id, UserInfo = Ui5};

        var se1 = new Session { StartTime = new DateTime(2024, 3, 22, 11, 0, 0), EndTime = new DateTime(2024, 3, 22, 11, 10, 17) };
        var se2 = new Session { StartTime = new DateTime(2024, 6, 26, 14, 0, 0) };

        var algBeh = dbContext.Users.Find("algBeheerderId");
        var beheerder = dbContext.Users.Find("beheerderId");
        var begeleider = dbContext.Users.Find("begeleiderId");
        var user = dbContext.Users.Find("userId");
        var bob = dbContext.Users.Find("bobId");
        var bert = dbContext.Users.Find("bertId");
        var berent = dbContext.Users.Find("berentId");
        var e1 = new Employee { Company = "all", Email = algBeh?.Email, PhoneNumber = algBeh?.Email, UserName = algBeh?.UserName};
        var e2 = new Employee { Company = "interactives", Email = beheerder?.Email, PhoneNumber = beheerder?.Email, UserName = beheerder?.UserName};
        var e3 = new Employee { Company = "interactives", Email = begeleider?.Email, PhoneNumber = begeleider?.Email, UserName = begeleider?.UserName};
        var e4 = new Employee { Company = "interactives", Email = user?.Email, PhoneNumber = user?.Email, UserName = user?.UserName};
        var e5 = new Employee { Company = "Karel De Grote", Email = bob?.Email, PhoneNumber = bob?.Email, UserName = bob?.UserName};
        var e6 = new Employee { Company = "Karel De Grote", Email = bert?.Email, PhoneNumber = bert?.Email, UserName = bert?.UserName};
        var e7 = new Employee { Company = "Karel De Grote", Email = berent?.Email, PhoneNumber = berent?.Email, UserName = berent?.UserName};



        
        pr1.Flows = new List<Flow>
        {
            fl1
        };

        pr2.Flows = new List<Flow>
        {
            fl2
        };

        fl1.Project = pr1;
        fl1.SubThemes = new List<SubTheme>
        {
            su1
        };
        fl1.Sessions = new List<Session>
        {
            se1
        };

        fl2.Project = pr2;
        fl2.SubThemes = new List<SubTheme>
        {
            su2,
            su3, 
            su4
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

        q1.SubTheme = su1;
        

        q2.SubTheme = su1;

        q3.SubTheme = su1;

        q4.SubTheme = su2;
        q4.Answers = new List<Answer>
        {
            an1,
            an2
        };

        q5.SubTheme = su3;
        q6.SubTheme = su4;
        q7.SubTheme = su4;
        q8.SubTheme = su4;
        q9.SubTheme = su4;
        q10.SubTheme = su4;
        q11.SubTheme = su4;
        
        an1.Question = q4;
        an2.Question = q4;

        se1.Flow = fl1;
        se2.Flow = fl2;
        
        dbContext.Projects.AddRange(pr1, pr2);
        dbContext.SubThemes.AddRange(su1, su2, su3, su4);
        dbContext.Options.AddRange(o1, o2, o3, o4, o5, o6, o7, o8, o9, o10, o11, o12, o13, o14, o15, o16, o17, o18, o19, o20, o21, o22, o23, o24, o25, o26, o27, o28, o29, o30, o31);
        dbContext.Questions.AddRange(q1, q2, q3, q4, q5, q6, q7, q8, q9, q10, q11);

        dbContext.Answers.AddRange(an1, an2);
        dbContext.Participants.AddRange(pa1, pa2, pa3, pa4, pa5);
        dbContext.Sessions.AddRange(se1, se2);
        dbContext.Employees.AddRange(e1, e2, e3, e4, e5, e6, e7);

        dbContext.SaveChanges();
        dbContext.ChangeTracker.Clear();
    }
}