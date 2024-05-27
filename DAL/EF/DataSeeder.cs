using IA.Domain;
using IA.Domain.Question;


namespace IA.DAL.EF;

public static class DataSeeder
{
    public static void Seed(IaDbContext dbContext)
    {
        var c1 = new Company { Name = "interactives"};
        var c2 = new Company { Name = "Karel de Grote"};
        var c3 = new Company { Name = "KVMechelen"};
        var c4 = new Company { Name = "levuur" };
        
        var pr1 = new Project
        {
            Name = "TestProject", StartDate = new DateOnly(2024, 3, 22), EndDate = new DateOnly(2024, 6, 26),
            Description = "Testproject for devs", OwnerCompany = c1
        };
        var pr2 = new Project
        {
            Name = "Verkiezingen", StartDate = new DateOnly(2024, 6, 26),
            Description =
                "Project bedoeld voor verzamelen informatie omtrend verkiezingsvoorkeuren jongeren op vlak van gemeentebestuur",
            OwnerCompany = c1
        };
        var pr3 = new Project
        {
            Name = "Kantine hervorming", StartDate = new DateOnly(2024, 5, 3), EndDate = new DateOnly(2024, 7, 1),
            Description = "het menu word herwerkt en we willen  weten wat jullie interesse trekt",
            OwnerCompany = c3
        };
        var pr4 = new Project
        {
            Name = "Campus Meir", StartDate = new DateOnly(2024, 12, 25), EndDate = new DateOnly(2026, 9, 20),
            Description = "prioriteiten voor het aangenaam maken voor de studenten", OwnerCompany = c2
        };
        var pr5 = new Project
        {
            Name = "Collaboratie met de lijn", StartDate = new DateOnly(2024, 12, 25),
            EndDate = new DateOnly(2026, 9, 20),
            Description =
                "we willen het transport tussen de campussen vergemakkelijken voor de studenten. Dit project is met het doel te weten te" +
                " komen welke connecties voorrang krijgen en welke transportmogelijkheden de voorkeur horen te krijgen.",
            OwnerCompany = c2
        };

        var fl1 = new Flow
        {
            Name = "TestFlow", FlowType = FlowType.Circular
        };
        var fl2 = new Flow { Name = "Verkiezingen 2024", FlowType = FlowType.Linear };
        var fl3 = new Flow { Name = "Menu", FlowType = FlowType.Circular };
        var fl4 = new Flow { Name = "Studentenwensen", FlowType = FlowType.Linear };
        var fl5 = new Flow { Name = "connecties en transport mogelijkheden", FlowType = FlowType.Linear };
        
        var su1 = new Subtheme
        {
            Title = "Technologie en stemmen",
            Description = "geef je mening over technologie en je mening voor je stem tijdens de verkiezingen."
        };
        var su2 = new Subtheme
            { Title = "Milieu", Description = "Alle informatie van belang van milieubewustheid tot eigen input" };
        var su3 = new Subtheme { Title = "Technologie" };
        var su4 = new Subtheme { Title = "Verkiezingen" };
        var su5 = new Subtheme { Title = "Biermerken", Description = "Wat verkoopt en wat geeft de meeste return" };
        var su6 = new Subtheme { Title = "Snacks", Description = "croques, hotdogs, burgers? Snickers, kauwgom, etc.?" };
        var su7 = new Subtheme { Title = "Cafetaria", Description = "welke drankjes en etensvoorzieningen moeten we voorzien?" };
        var su8 = new Subtheme { Title = "Chill ruimtes", Description = "wat moet er voorzien worden in de chill ruimtes"};
        var su9 = new Subtheme { Title = "Groenplaats connecties", Description = "welke campussen hebben het drukste onderlinge verkeer" };
        var su10 = new Subtheme { Title = "Groenplaats transportmogelijkheden", Description = "Bus, tram, metro?" };

        var q1 = new MultipleChoiceQuestion
        {
            Content = "Jij gaf aan dat je waarschijnlijk niet zal gaan stemmen. Om welke reden(en) komt dit?",
        };

        var o1 = new Option { Text = "Geen interesse" };
        var o2 = new Option { Text = "Geen tijd om te gaan stemmen" };
        var o3 = new Option { Text = "Stemkantoor niet beschikbaar" };
        var o4 = new Option { Text = "Mijn stem maakt geen verschil" };
        var o5 = new Option { Text = "Geen idee voor wie ik moet stemmen" };
        q1.Option = new List<Option> { o1, o2, o3, o4, o5 };


        var q2 = new OpenQuestion { Content = "Wat vind je van milieuverandering?" };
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
        var q6 = new OpenQuestion
        {
            Content =
                "Op welke manier zou de gemeente jongeren kunnen betrekken bij het maken bij relevante beleidskeuzes?"
        };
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
            Content = "Welke politieke partij is volgends jou nu aan de macht?"
        };

        var q12 = new MultipleChoiceQuestion()
        {
            Content = "Welke merken willen jullie?"
        };
        var q13 = new OpenQuestion()
        {
            Content = "Waren er nog andere suggesties van Bier die niet in de vorige lijst stonden?"
        };
        var q14 = new MultipleChoiceQuestion()
        {
            Content = "Welke Warme snacks willen jullie hebben?"
        };
        var q15 = new OpenQuestion()
        {
            Content = "Welke energy bars willen jullie hebben?"
        };
        var q16 = new OpenQuestion()
        {
            Content = "Welke koffies willen jullie hebben?"
        };
        var q17 = new OpenQuestion()
        {
            Content = "welke warme maaltijden willen jullie hebben"
        };
        var q18 = new RangeQuestion()
        {
            Content = "Hoe belangrijk is het dat er een aparte ruimte voorzien moet worden om tot rust te komen"
        };
        var q19 = new RangeQuestion()
        {
            Content = "Willen jullie een mooi uitzicht hebben in de chill ruimte"
        };
        var q20 = new SingleChoiceQuestion()
        {
            Content = "Naar welke campus moet jij het vaakst transporteren vanuit de Groenplaats"
        };
        var q21 = new SingleChoiceQuestion()
        {
            Content =
                "Welke service van de lijn lijkt jouw het makkelijkst? (vaste lijnen voorzien voor enkel studenten)"
        };
        var q32 = new OpenQuestion()
        {
            Content = "Stel de acceptatievoorwaarden voor migranten worden herwerkt, wat zou jij veranderen?"
        };

        var q33 = new OpenQuestion()
        {
            Content =
                "Wat zijn volgens jouw de belangrijkste initiatieven of projecten die je gemeente heeft opgezet om jongeren te ondersteunen?"
        };

        var o40 = new Option { Text = "Maes" };
        var o41 = new Option { Text = "Jupiler" };
        var o42 = new Option { Text = "Stella" };
        var o43 = new Option { Text = "Heineken" };
        var o44 = new Option { Text = "Duvel" };
        var o45 = new Option { Text = "Hoegaarden" };
        q12.Option = new[] { o40, o41, o42, o43, o44, o45 };

        var o46 = new Option { Text = "Burgers" };
        var o47 = new Option { Text = "Hot Dogs" };
        var o48 = new Option { Text = "Croques" };
        var o49 = new Option { Text = "Spaghetti" };
        q14.Option = new[] { o46, o47, o48, o49 };

        var o50 = new Option { Text = "Helemaal niet belangrijk" };
        var o51 = new Option { Text = "niet belangrijk" };
        var o52 = new Option { Text = "gemiddeld" };
        var o53 = new Option { Text = "wel belangrijk" };
        var o54 = new Option { Text = "Heel belangrijk" };
        q18.Option = new[] { o50, o51, o52, o53, o54 };

        var o55 = new Option { Text = "Ja" };
        var o56 = new Option { Text = "Geen prioriteit, maar zou fijn zijn" };
        var o57 = new Option { Text = "Hoeft niet" };
        q19.Option = new[] { o55, o56, o57 };

        var o58 = new Option { Text = "Hoboken" };
        var o59 = new Option { Text = "Niel" };
        var o60 = new Option { Text = "Pothoek" };
        var o61 = new Option { Text = "Sint-Jozef" };
        var o62 = new Option { Text = "Stadswaag (+ Sint Lucas)" };
        var o63 = new Option { Text = "Zuid" };
        q20.Option = new[] { o58, o59, o60, o61, o62, o63 };

        var o64 = new Option { Text = "Bus" };
        var o65 = new Option { Text = "Tram" };
        var o66 = new Option { Text = "Shuttlebus" };
        var o67 = new Option { Text = "(pre-)metro" };
        q21.Option = new[] { o64, o65, o66, o67 };

        var o6 = new Option { Text = "CD&V" };
        var o7 = new Option { Text = "N-VA" };
        var o8 = new Option { Text = "Vlaams Belang" };
        var o9 = new Option { Text = "Groen" };
        var o10 = new Option { Text = "Open VLD" };
        var o11 = new Option { Text = "PVDA" };
        q11.Option = new List<Option> { o6, o7, o8, o9, o10, o11 };
        q5.Option = new List<Option> { o25, o26, o27, o28, o29 };
        q8.Option = new List<Option> { o30, o31, o32, o33, o34 };
        q10.Option = new List<Option> { o35, o36, o37, o38, o39 };

        var q22 = new RangeQuestion { Content = "Hoe beoordeel je de kwaliteit van de wifi-dekking op de campus?" };

        var o68 = new Option { Text = "Zeer slecht" };
        var o69 = new Option { Text = "Slecht" };
        var o70 = new Option { Text = "Acceptabel" };
        var o71 = new Option { Text = "Goed" };
        var o72 =  new Option { Text = "Uitstekend"} ;

        q22.Option = new List<Option> { o68, o69, o70, o71, o72 };
        
        var q23 = new RangeQuestion { Content = "Hoe effectief vind je de studieadviesdiensten?" };

        var o73 = new Option { Text = "Zeer ineffectief" };
        var o74 = new Option { Text = "Ineffectief" };
        var o75 = new Option { Text = "Neutraal" };
        var o76 = new Option { Text = "Effectief" };
        var o77 = new Option { Text = "Zeer effectief" };

        q23.Option = new List<Option> { o73, o74, o75, o76, o77 };
        
        var q24 = new RangeQuestion { Content = "Hoe tevreden ben je met de parkeervoorzieningen voor studenten?" };

        var o78 = new Option { Text = "Zeer ontevreden" };
        var o79 = new Option { Text = "Ontevreden" };
        var o80 = new Option { Text = "Neutraal" };
        var o81 = new Option { Text = "Tevreden" };
        var o82 =   new Option { Text = "Zeer tevreden"} ;

        q24.Option = new List<Option> { o78, o79, o80, o81, o82 };

        var q25 = new RangeQuestion { Content = "Hoe beoordeel je de toegankelijkheid van gebouwen voor mindervaliden?" };

        var o83 = new Option { Text = "Zeer slecht" };
        var o84 =   new Option { Text = "Slecht" };
        var o85 =   new Option { Text = "Gemiddeld" };
        var o86 =   new Option { Text = "Goed" };
        var o87 =  new Option { Text = "Uitstekend" };

        q25.Option = new List<Option> { o83, o84, o85, o86, o87 };
        
        var q26 = new RangeQuestion { Content = "Hoe tevreden ben je met de sportfaciliteiten?" };

        var o88 = new Option { Text = "Zeer ontevreden" };
        var o89 =   new Option { Text = "Ontevreden" };
        var o90 =   new Option { Text = "Neutraal" };
        var o91 =  new Option { Text = "Tevreden" };
        var o92 =   new Option { Text = "Zeer tevreden" };
  
        q26.Option = new List<Option> { o88, o89, o90, o91, o92 };

        var q27 = new RangeQuestion { Content = "Hoe vaak gebruik je de openbare studieruimtes?" };

        var o93 = new Option { Text = "Nooit" };
        var o94 =   new Option { Text = "Zelden" };
        var o95 =   new Option { Text = "Soms" };
        var o96 =    new Option { Text = "Vaak" };
        var o97 =   new Option { Text = "Altijd" };
        
        q27.Option = new List<Option> { o93, o94, o95, o96, o97 };

        var q28 = new RangeQuestion { Content = "Hoe tevreden ben je met de culturele activiteiten die de universiteit biedt?" };

        var o98 =   new Option { Text = "Zeer ontevreden" };
        var o99 =   new Option { Text = "Ontevreden" };
        var o100 =   new Option { Text = "Neutraal" };
        var o101 =   new Option { Text = "Tevreden" };
        var o102 =   new Option { Text = "Zeer tevreden" };

        q28.Option = new List<Option> { o98, o99, o100, o101, o102 };

        var q29 = new RangeQuestion { Content = "Hoe vaak neem je deel aan studentenorganisaties of -clubs?" };

        var o103 = new Option { Text = "Nooit" };
        var o104 = new Option { Text = "Zelden" };
        var o105 =   new Option { Text = "Soms" };
        var o106 =  new Option { Text = "Vaak" };
        var o107 =  new Option { Text = "Altijd" };
        
        q29.Option = new List<Option> { o103, o104, o105, o106, o107 };


        var q30 = new RangeQuestion { Content = "Hoe adequaat zijn de veiligheidsmaatregelen op de campus?" };

        var o108 = new Option { Text = "Zeer onvoldoende" };
        var o109 = new Option { Text = "Onvoldoende" };
        var o110 = new Option { Text = "Voldoende" };
        var o111 = new Option { Text = "Goed" };
        var o112 = new Option { Text = "Uitstekend" };
        
        q30.Option = new List<Option> { o108, o109, o110, o111, o112 };
        


        var q31 = new RangeQuestion { Content = "Hoe goed zijn de mentorschapsprogramma's voor nieuwe studenten?" };

        var o113 = new Option { Text = "Zeer slecht" };
        var o114 = new Option { Text = "Slecht" };
        var o115 = new Option { Text = "Gemiddeld" };
        var o116 = new Option { Text = "Goed" };
        var o117 = new Option { Text = "Uitstekend" };
        
        q31.Option = new List<Option> { o113, o114, o115, o116, o117 };
        
        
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
        q12.QuestionOrderPlacement = 12;
        q13.QuestionOrderPlacement = 13;
        q14.QuestionOrderPlacement = 14;
        q15.QuestionOrderPlacement = 15;
        q16.QuestionOrderPlacement = 16;
        q17.QuestionOrderPlacement = 17;
        q18.QuestionOrderPlacement = 18;
        q19.QuestionOrderPlacement = 19;
        q20.QuestionOrderPlacement = 20;
        q21.QuestionOrderPlacement = 21;
        q22.QuestionOrderPlacement = 22;
        q23.QuestionOrderPlacement = 23;
        q24.QuestionOrderPlacement = 24;
        q25.QuestionOrderPlacement = 25;
        q26.QuestionOrderPlacement = 26;
        q27.QuestionOrderPlacement = 27;
        q28.QuestionOrderPlacement = 28;
        q29.QuestionOrderPlacement = 29;
        q30.QuestionOrderPlacement = 30;
        q31.QuestionOrderPlacement = 31;
        
        fl1.Project = pr1;
        fl2.Project = pr2;
        fl3.Project = pr3;
        fl4.Project = pr4;
        fl5.Project = pr5;

        su1.Flow = fl1;
        su2.Flow = fl2;
        su3.Flow = fl2;
        su4.Flow = fl2;
        su5.Flow = fl3;
        su6.Flow = fl3;
        su7.Flow = fl4;
        su8.Flow = fl4;
        su9.Flow = fl5;
        su10.Flow = fl5;

        q1.Subtheme = su1;
        q2.Subtheme = su1;
        q3.Subtheme = su1;
        q4.Subtheme = su2;
        q5.Subtheme = su3;
        q6.Subtheme = su4;
        q7.Subtheme = su4;
        q8.Subtheme = su4;
        q9.Subtheme = su4;
        q10.Subtheme = su4;
        q11.Subtheme = su4;
        q12.Subtheme = su5;
        q13.Subtheme = su5;
        q14.Subtheme = su6;
        q15.Subtheme = su6;
        q16.Subtheme = su7;
        q17.Subtheme = su7;
        q18.Subtheme = su8;
        q19.Subtheme = su8;
        q20.Subtheme = su9;
        q21.Subtheme = su8;
        q22.Subtheme = su8;
        q23.Subtheme = su8;
        q24.Subtheme = su9;
        q25.Subtheme = su9;
        q26.Subtheme = su9;
        q27.Subtheme = su9;
        q28.Subtheme = su10;
        q29.Subtheme = su10;
        q30.Subtheme = su10;
        q31.Subtheme = su10;
        q32.Subtheme = su4;
        q33.Subtheme = su4;
        
        dbContext.Projects.AddRange(pr1, pr2, pr3, pr4, pr5);
        dbContext.Flows.AddRange(fl1, fl2, fl3, fl4, fl5);
        dbContext.Subthemes.AddRange(su1, su2, su3, su4, su5, su6, su7, su8, su9, su10);
        
        dbContext.Questions.AddRange(q1, q2, q3, q4, q5, q6, q7, q8, q9, q10, q11, q12, q13, q14, q15, q16, q17, q18,
            q19, q20, q21 , q22 , q23 , q24 , q25 , q26 , q27 , q28 , q29 , q30 , q31, q32, q33);
        
        dbContext.Options.AddRange(o1, o2, o3, o4, o5, o6, o7, o8, o9, o10, o11, o20, o22, o21, o23, o24, o25, o26, o27,
            o28, o29, o30, o31, o32, o33, o34, o35, o36, o37, o38, o39, o40, o41, o42, o43, o44, o45, o46, o47, o48,
            o49, o50, o51, o52, o53, o54, o55, o56, o57, o58, o59, o60, o61, o62, o63, o64, o65, o66, o67, o68, o69, o70, o71, o72, o73, o74, o75, o76, o77, o78, o79
            , o81, o82,o83,o84,o85,o86,o87,o88,o89,o90,o91,o91, o91, o92, o93, o94, o95, o96, o97, o98, o99, o100, o101, o102, o103, o104, o105, o106, o107, o108, o109, o110, o111,
            o112, o113, o114, o115, o116, o117);
        dbContext.SaveChanges();

        o8.NextQuestionId = q32.Id;
        q32.QuestionIdBeforeConditional = q11.Id;
        o39.NextQuestionId = q33.Id;
        q33.QuestionIdBeforeConditional = q10.Id;

        var ui1 = new UserInfo
            { Name = "Robbe Ceulemans", Email = "robbe.ceulemans@student.kdg.be", PhoneNumber = "+32427514408" };
        var ui2 = new UserInfo
            { Name = "Robbe van Osselaer", Email = "robbe.vanosselaer@student.kdg.be", PhoneNumber = "+32479299774" };
        var ui3 = new UserInfo
            { Name = "Jens Mertens", Email = "jens.mertens1@student.kdg.be", PhoneNumber = "+32466094442" };
        var ui4 = new UserInfo
            { Name = "Afidullah Hamid", Email = "afidullah.hamid@student.kdg.be", PhoneNumber = "+32443833515" };
        var ui5 = new UserInfo
            { Name = "Mathias Leys", Email = "mathias.leys@student.kdg.be", PhoneNumber = "+32488327027" };

        var pa1 = new Participant { FlowId = fl1.Id, UserInfo = ui1 };
        var pa2 = new Participant { FlowId = fl1.Id, UserInfo = ui2 };
        var pa3 = new Participant { FlowId = fl1.Id, UserInfo = ui3 };
        var pa4 = new Participant { FlowId = fl2.Id, UserInfo = ui4 };
        var pa5 = new Participant { FlowId = fl1.Id, UserInfo = ui5 };

        var fq1 = new ForumQuestion
        {
            Id = 1, Title = "Is het stemrecht de beste manier om jongeren politiek betrokken te maken?",
            Content =
                "Voor jongeren lijkt politiek soms ver van hun bed te staan. Is het toekennen van stemrecht op jongere leeftijd de oplossing om hen meer bij de politiek te betrekken?",
            CreatedAt = DateTime.Today, Author = "Mathias"
        };

        var fq2 = new ForumQuestion
        {
            Id = 2, Title = "Hoe kunnen we de politieke interesse onder jongeren vergroten?",
            Content =
                "Jongeren lijken vaak minder geïnteresseerd in politiek dan oudere generaties. Wat zijn effectieve manieren om jongeren meer te betrekken bij politieke kwesties?",
            CreatedAt = DateTime.Today,
            Author = "Jens"
        };


        var fa1 = new ForumAnswer
        {
            Id = 1,
            Content =
                "Het verlagen van de stemgerechtigde leeftijd naar 16 kan jongeren vroeg betrekken bij politieke besluitvorming, waardoor ze een stem krijgen in zaken die hun toekomst beïnvloeden.",
            CreatedAt = DateTime.Today, ForumQuestion = fq1,
            ForumQuestionId = 1, Author = "Robbe", ForumAnswers = new List<ForumAnswer>()
        };
        var fa2 = new ForumAnswer
        {
            Id = 2,
            Content =
                "Naast het verlenen van stemrecht op jongere leeftijd, is het essentieel om verschillende vormen van jongerenparticipatie te stimuleren, zoals jeugdparlementen, jongerenpanels en betrokkenheid bij lokale politiek. Door actief deel te nemen aan politieke processen kunnen jongeren hun stem laten horen en zich meer verbonden voelen met de politiek.",
            CreatedAt = DateTime.Today, ForumQuestion = fq1,
            ForumQuestionId = 1, Author = "Erik"
        };
        var fa3 = new ForumAnswer
        {
            Id = 3,
            Content =
                "Om jongeren beter voor te bereiden op hun rol als burgers in een democratische samenleving, is het belangrijk om politiek onderwijs op scholen te versterken. Door middel van vakken als maatschappijleer en actief burgerschap kunnen jongeren niet alleen kennis opdoen over politieke systemen, maar ook leren hoe ze effectief kunnen deelnemen aan politieke processen.",
            CreatedAt = DateTime.Today, ForumQuestion = fq1,
            ForumQuestionId = 1, Author = "Afi"
        };
        var fa4 = new ForumAnswer
        {
            Id = 4,
            Content =
                "Politieke jongerenorganisaties vormen een essentiële brug tussen jongeren en de politiek. Door lid te worden van deze organisaties kunnen jongeren niet alleen hun stem laten horen, maar ook actief deelnemen aan politieke discussies, campagnes voeren en beleidsstandpunten ontwikkelen die hen direct aangaan. Deze betrokkenheid kan jongeren inspireren en empoweren om een verschil te maken in de politieke arena.",
            CreatedAt = DateTime.Today, ForumQuestion = fq2,
            ForumQuestionId = 2, Author = "Robbe vo"
        };

        var fa5 = new ForumAnswer
        {
            Id = 5,
            Content =
                "Het organiseren van jongerendebatten en discussieforums biedt jongeren een platform om hun ideeën en standpunten over politieke kwesties te delen en te bespreken. Door deze open dialoog te faciliteren, kunnen jongeren hun politieke bewustzijn vergroten en zich meer betrokken voelen bij het besluitvormingsproces.\n\n",
            CreatedAt = DateTime.Today, ForumQuestion = fq1,
            ForumQuestionId = 1, Author = "Mathilde"
        };
        var fa6 = new ForumAnswer
        {
            Id = 6,
            Content =
                "Naast traditionele politieke onderwerpen kunnen jongeren ook worden betrokken bij maatschappelijke vraagstukken die hen direct raken, zoals klimaatverandering, onderwijskwaliteit en sociaal beleid. Door jongeren aan te moedigen zich in te zetten voor deze kwesties, kunnen ze een gevoel van empowerment ervaren en zich meer verbonden voelen met de politiek.",
            CreatedAt = DateTime.Today, ForumQuestion = fq1,
            ForumQuestionId = 1, Author = "Phillipe"
        };
        var fa7 = new ForumAnswer
        {
            Id = 7,
            Content =
                "Politieke jongerenorganisaties bieden jongeren een unieke kans om de basis van politiek engagement te leren. Door middel van trainingen, workshops en evenementen kunnen jongeren vaardigheden ontwikkelen zoals debatteren, lobbyen en campagnevoeren. Deze praktische ervaringen helpen jongeren niet alleen om zichzelf te ontwikkelen als toekomstige leiders, maar ook om meer vertrouwd te raken met het politieke proces.",
            CreatedAt = DateTime.Today, ForumQuestion = fq2,
            ForumQuestionId = 2, Author = "Mia"
        };
        var fa8 = new ForumAnswer
        {
            Id = 8,
            Content =
                "Het bevorderen van diversiteit en inclusie binnen politieke jongerenorganisaties is van cruciaal belang voor het creëren van een representatieve en inclusieve democratie. Door een diverse groep jongeren samen te brengen, kunnen deze organisaties verschillende perspectieven en standpunten vertegenwoordigen en een platform bieden voor ondervertegenwoordigde stemmen. Op deze manier kunnen politieke jongerenorganisaties een inclusieve gemeenschap vormen waarin alle jongeren zich vertegenwoordigd en gehoord voelen.",
            CreatedAt = DateTime.Today, ForumQuestion = fq2,
            ForumQuestionId = 2, Author = "Cecilia"
        };
        
        var algBeh = dbContext.Users.Find("algBeheerderId");
        var beheerder = dbContext.Users.Find("beheerderId");
        var begeleider = dbContext.Users.Find("begeleiderId");
        var bob = dbContext.Users.Find("bobId");
        var bert = dbContext.Users.Find("bertId");
        var robbe = dbContext.Users.Find("robbeId");
        var jens = dbContext.Users.Find("jensId");
        var echteRobbe = dbContext.Users.Find("echteRobbeId");
        
        var e1 = new Employee
            { Company = c4, Email = algBeh?.Email, PhoneNumber = algBeh?.Email, UserName = algBeh?.UserName };
        var e2 = new Employee
        {
            Company = c1, Email = beheerder?.Email, PhoneNumber = beheerder?.Email,
            UserName = beheerder?.UserName
        };
        var e3 = new Employee
        {
            Company = c1, Email = begeleider?.Email, PhoneNumber = begeleider?.Email,
            UserName = begeleider?.UserName
        };
        var e4 = new Employee
            { Company = c2, Email = bob?.Email, PhoneNumber = bob?.Email, UserName = bob?.UserName };
        var e5 = new Employee
            { Company = c2, Email = bert?.Email, PhoneNumber = bert?.Email, UserName = bert?.UserName };
        var e6 = new Employee
        {
            Company = c3, Email = robbe?.Email, PhoneNumber = robbe?.PhoneNumber, UserName = robbe?.UserName
        };
        var e7 = new Employee
            { Company = c3, Email = jens?.Email, PhoneNumber = jens?.PhoneNumber, UserName = jens?.UserName };
        var e8 = new Employee { Company = c1, Email = echteRobbe?.Email, PhoneNumber = echteRobbe?.PhoneNumber, UserName = echteRobbe?.UserName};

        
        
        var a1 = new Answer { Content = "vodka", Question = q13, User = null };
        var a2 = new Answer { Content = "NVA want ze zijn leuk idk?", Question = q7, User = null };
        var a3 = new Answer { Content = "jupiler 0.0", Question = q13, User = null };
        
        dbContext.Answers.AddRange(a1, a2, a3);
        dbContext.Participants.AddRange(pa1, pa2, pa3, pa4, pa5);
        dbContext.Employees.AddRange(e1, e2, e3, e4, e5, e6, e7, e8);
        dbContext.ForumAnswers.AddRange(fa1, fa2, fa3, fa4, fa5, fa6, fa7, fa8);
        dbContext.ForumQuestions.AddRange(fq1, fq2);
        
        dbContext.SaveChanges();
        dbContext.ChangeTracker.Clear();
    }
}