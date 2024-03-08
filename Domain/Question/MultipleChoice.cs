namespace IA.Domain;

public class MultipleChoice : Question
{
    public List<string> Choices { get; set; }
    public override string Type => "Multiple Choice";

    public MultipleChoice(string content, List<string> choices) : base(content)
    {
        Choices = choices;
    }

    public override void ShowQuestion()
    {
        Console.WriteLine($"Multiple Choice Question: {Content}");
        foreach (var choice in Choices)
        {
            Console.WriteLine($"- {choice}");
        }
        
    }
}
