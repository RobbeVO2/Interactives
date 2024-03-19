namespace IA.Domain.Question;

public class OpenQuestion : Question
{
    public OpenQuestion()
    {
        Type = Type.Open;
    }

    public void ShowQuestion()
    {
        Console.WriteLine($"Open Question: {Content}");
        // Logica om de vraag te tonen
    }
}
