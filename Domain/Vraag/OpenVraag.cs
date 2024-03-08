namespace IA.Domain;

public class OpenVraag : Vraag
{
    public override string Type => "Open";

    public OpenVraag(string inhoud) : base(inhoud) { }

    public override void ToonVraag()
    {
        Console.WriteLine($"Open Vraag: {Inhoud}");
        // Logica om de vraag te tonen
    }
}
