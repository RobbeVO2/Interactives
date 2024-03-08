namespace IA.Domain;

public class RangeQuestion : Question
{
    public int Minimum { get; set; }
    public int Maximum { get; set; }
    public string Type => "Range";

    public RangeQuestion(string content, int minimum, int maximum) : base(content)
    {
        Minimum = minimum;
        Maximum = maximum;
    }

    public void ShowQuestion()
    {
        Console.WriteLine($"Range Question: {Content} (choose between {Minimum} and {Maximum})");
        // Logica om de vraag en het bereik te tonen
    }
}
