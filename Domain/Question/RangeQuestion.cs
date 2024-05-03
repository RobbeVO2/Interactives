namespace IA.Domain.Question;

public class RangeQuestion : Question
{


    public RangeQuestion()
    {
        Type = Type.Range;
    }

    public void ShowQuestion()
    {
        Console.WriteLine($"Range Question: {Content}");
        // Logica om de vraag en het bereik te tonen
    }
}
