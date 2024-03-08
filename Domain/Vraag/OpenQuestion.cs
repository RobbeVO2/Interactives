namespace IA.Domain;

public class OpenQuestion : Question
{
    public override string Type => "Open";

    public OpenQuestion(string content) : base(content) { }

    public override void ShowQuestion()
    {
        Console.WriteLine($"Open Question: {Content}");
        // Logica om de vraag te tonen
    }
}
