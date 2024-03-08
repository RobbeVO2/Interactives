namespace IA.Domain;

public class OpenQuestion : Question
{
    public string Type => "Open";

    public OpenQuestion(string content) : base(content) { }

    public void ShowQuestion()
    {
        Console.WriteLine($"Open Question: {Content}");
        // Logica om de vraag te tonen
    }
}
