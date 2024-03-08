namespace IA.Domain;

public class RangeVraag : Vraag
{
    public int Minimum { get; set; }
    public int Maximum { get; set; }
    public override string Type => "Range";

    public RangeVraag(string inhoud, int minimum, int maximum) : base(inhoud)
    {
        Minimum = minimum;
        Maximum = maximum;
    }

    public override void ToonVraag()
    {
        Console.WriteLine($"Range Vraag: {Inhoud} (kies tussen {Minimum} en {Maximum})");
        // Logica om de vraag en het bereik te tonen
    }
}
