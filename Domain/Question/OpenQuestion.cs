namespace IA.Domain;

public class OpenQuestion : Question.Question
{
    public OpenQuestion()
    {
        Type = "Open";
    }

    public void ShowQuestion()
    {
        Console.WriteLine($"Open Question: {Content}");
        // Logica om de vraag te tonen
    }
}
