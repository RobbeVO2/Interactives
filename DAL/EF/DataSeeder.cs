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
            Name = "TestProject", StartDate = new DateOnly(2024, 3, 22), EndDate = new DateOnly(2024, 6, 26),
            Description = "Testproject for devs", OwnerCompany = "interactives"
        };
        var pr2 = new Project
        {
            Name = "Verkiezingen", StartDate = new DateOnly(2024, 6, 26),
            Description =
                "Project bedoeld voor verzamelen informatie omtrend verkiezingsvoorkeuren jongeren op vlak van gemeentebestuur",
            OwnerCompany = "interactives"
        };
        var pr3 = new Project
        {
            Name = "Kantine hervorming", StartDate = new DateOnly(2024, 5, 3), EndDate = new DateOnly(2024, 7, 1),
            Description = "het menu word herwerkt en we willen  weten wat jullie interesse trekt", OwnerCompany = "KVMechelen"
        };
        var pr4 = new Project
        {
            Name = "Campus Meir", StartDate = new DateOnly(2024, 12, 25), EndDate = new DateOnly(2026, 9, 20),
            Description = "prioriteiten voor het aangenaam maken voor de studenten", OwnerCompany = "Karel De Grote"
        };
        var pr5 = new Project
        {
            Name = "Collaboratie met de lijn", StartDate = new DateOnly(2024, 12, 25), EndDate = new DateOnly(2026, 9, 20),
            Description = "we willen het transport tussen de campussen vergemakkelijken voor de studenten. Dit project is met het doel te weten te" +
                          " komen welke connecties voorrang krijgen en welke transportmogelijkheden de voorkeur horen te krijgen.",
            OwnerCompany = "Karel De Grote"
        };


        var su1 = new Subtheme { Title = "TestThema", Description = "Test thema voor devs" };
        var su2 = new Subtheme
            { Title = "Milieu", Description = "Alle informatie van belang van milieubewustheid tot eigen input" };
        var su3 = new Subtheme { Title = "Technologie" };
        var su4 = new Subtheme { Title = "Verkiezingen" };
        var su5 = new Subtheme
            { Title = "Biermerken", Description = "Wat verkoopt en wat geeft de meeste return" };
        var su6 = new Subtheme
            { Title = "Snacks", Description = "croques, hotdogs, burgers? Snickers, kauwgom, etc.?" };
        var su7 = new Subtheme
            { Title = "Cafetaria", Description = "welke drankjes en etensvoorzieningen moeten we voorzien?" };
        var su8 = new Subtheme
            { Title = "Chill ruimtes" };
        var su9 = new Subtheme
            { Title = "Groenplaats connecties", Description = "welke campussen hebben het drukste onderlinge verkeer" };
        var su10 = new Subtheme
            { Title = "Groenplaats transportmogelijkheden", Description = "Bus, tram, metro?" };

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
        var o20 = new Option { Text = "Helemaal niet belangrijk" };
        var o21 = new Option { Text = "niet belangrijk" };
        var o22 = new Option { Text = "gemiddeld" };
        var o23 = new Option { Text = "wel belangrijk" };
        var o24 = new Option { Text = "Heel belangrijk" };
        var o25 = new Option { Text = "Helemaal niet belangrijk" };
        var o26 = new Option { Text = "niet belangrijk" };
        var o27 = new Option { Text = "gemiddeld" };
        var o28 = new Option { Text = "wel belangrijk" };
        var o29 = new Option { Text = "Heel belangrijk" }; 
        var o30 = new Option { Text = "Helemaal niet belangrijk" };
        var o31 = new Option { Text = "niet belangrijk" };
        var o32 = new Option { Text = "gemiddeld" };
        var o33 = new Option { Text = "wel belangrijk" };
        var o34 = new Option { Text = "Heel belangrijk" }; 
        var o35 = new Option { Text = "Helemaal niet belangrijk" };
        var o36 = new Option { Text = "niet belangrijk" };
        var o37 = new Option { Text = "gemiddeld" };
        var o38 = new Option { Text = "wel belangrijk" };
        var o39 = new Option { Text = "Heel belangrijk" };
        q3.Option = new List<Option> { o20, o21, o22, o23, o24 };

        
        var q4 = new OpenQuestion { Content = "Wat vind je van milieuverandering?" };
        var q5 = new RangeQuestion { Content = "Hoe belangrijk is technologie voor jou?" };
        var q6 = new OpenQuestion { Content = "Op welke manier zou de gemeente jongeren kunnen betrekken bij het maken bij relevante beleidskeuzes?"};
        var q7 = new OpenQuestion { Content = "Welke politieke partij spreekt jou het meeste aan en waarom?" };
        var q8 = new RangeQuestion { Content = "Iedereen zou moeten stemmen." };
        var q9 = new OpenQuestion
        {
            Content =
                "Als jij de begroting van je stad of gemeente zou opmaken, waar zou je dan in de komende jaren vooral op inzetten?"
        };
        var q10 = new RangeQuestion
            { Content = "Mijn gemeente heeft voldoende aandacht voor de jeugd" };
        var q11 = new SingleChoiceQuestion
        {
            Content = "Welke politieke partij is volgends jou nu aan de macht?"} ;
        
        var q12 = new MultipleChoiceQuestion()
        {
            Content = "Welke merken willen jullie?"} ;
        var q13 = new OpenQuestion()
        {
            Content = "Waren er nog andere suggesties van Bier die niet in de vorige lijst stonden?"};
        var q14 = new OpenQuestion()
        {
            Content = "Welke Warme snacks willen jullie hebben?"};
        var q15 = new OpenQuestion()
        {
            Content = "Welke energy bars willen jullie hebben?"};
        var q16 = new MultipleChoiceQuestion()
        {
            Content = "Welke koffies willen jullie hebben?"};
        var q17 = new OpenQuestion()
        {
            Content = "welke warme maaltijden willen jullie hebben"};
        var q18 = new RangeQuestion()
        {
            Content = "Hoe belangrijk is het dat er een aparte ruimte voorzien moet worden om tot rust te komen"};
        var q19 = new SingleChoiceQuestion()
        {
            Content = "Willen jullie een mooi uitzicht hebben in de chill ruimte"};
        var q20 = new SingleChoiceQuestion()
        {
            Content = "Naar welke campus moet jij het vaakst transporteren vanuit de Groenplaats"};
        var q21 = new SingleChoiceQuestion()
        {
            Content = "Welke service van de lijn lijkt jouw het makkelijkst"};
        var o40 = new Option { Text = "Maes" };
        var o41 = new Option { Text = "Jupiler" };
        var o42 = new Option { Text = "Stella" };
        var o43 = new Option { Text = "Heineken" };
        var o44 = new Option { Text = "Duvel" };
        var o45 = new Option { Text = "Hoegaarden" };
        
        var o46 = new Option { Text = "Burgers" };
        var o47 = new Option { Text = "Hot Dogs" };
        var o48 = new Option { Text = "Croques" };
        var o49 = new Option { Text = "Spaghetti" };
        
        
        var o6 = new Option { Text = "CD&V" };
        var o7 = new Option { Text = "N-VA" };
        var o8 = new Option { Text = "Vlaams Belang"};
        var o9 = new Option { Text = "Groen"};
        var o10 = new Option { Text = "Open VLD"};
        var o11 = new Option { Text = "PVDA"};
        q11.Option = new List<Option> { o6, o7, o8, o9, o10, o11 };
        q5.Option = new List<Option> { o25, o26, o27, o28, o29};
        q8.Option = new List<Option> { o30, o31, o32, o33, o34};
        q10.Option = new List<Option> { o35, o36, o37, o38, o39};
        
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


        var se1 = new Session
            { StartTime = new DateTime(2024, 3, 22, 11, 0, 0), EndTime = new DateTime(2024, 3, 22, 11, 10, 17) };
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

        q1.Subtheme = su1;
        

        q2.Subtheme = su1;

        q3.Subtheme = su1;

        q4.Subtheme = su2;
        q4.Answers = new List<Answer>
        {
            an1,
            an2
        };

        q5.Subtheme = su3;
        q6.Subtheme = su4;
        q7.Subtheme = su4;
        q8.Subtheme = su4;
        q9.Subtheme = su4;
        q10.Subtheme = su4;
        q11.Subtheme = su4;
        
        an1.Question = q4;
        an2.Question = q4;

        se1.Flow = fl1;
        se2.Flow = fl2;
        
        dbContext.Projects.AddRange(pr1, pr2);
        dbContext.Subthemes.AddRange(su1, su2, su3, su4);
        dbContext.Questions.AddRange(q1, q2, q3, q4, q5, q6, q7, q8, q9, q10, q11);
        dbContext.Options.AddRange(o1, o2, o3, o4, o5, o6, o7, o8, o9, o10, o11, o20, o22, o21, o23, o24, o25, o26, o27, o28, o29, o30, o31, o32, o33, o34, o35, o36, o37, o38, o39);

        dbContext.Answers.AddRange(an1, an2);
        dbContext.Participants.AddRange(pa1, pa2, pa3, pa4, pa5);
        dbContext.Sessions.AddRange(se1, se2);
        dbContext.Employees.AddRange(e1, e2, e3, e4, e5, e6, e7);


        dbContext.SaveChanges();
        dbContext.ChangeTracker.Clear();
    }
}