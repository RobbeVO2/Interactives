namespace IA.Domain;

public class KeuzeVraag : Vraag
{
    public List<string> Keuzes { get; set; }
    public override string Type => "Multiple Choice";

    public KeuzeVraag(string inhoud, List<string> keuzes) : base(inhoud)
    {
        Keuzes = keuzes;
    }

    public override void ToonVraag()
    {
        Console.WriteLine($"Multiple Choice Vraag: {Inhoud}");
        foreach (var keuze in Keuzes)
        {
            Console.WriteLine($"- {keuze}");
        }
        // Logica om de vraag en keuzes te tonen
    }
}
