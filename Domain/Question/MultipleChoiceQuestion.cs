namespace IA.Domain;

public class MultipleChoiceQuestion : Question
{
    public List<Option> Choices { get; set; }

    public MultipleChoiceQuestion(string content, List<Option> choices) : base(content)
    {
        Choices = choices;
        Type = "Multiple choice";
    }

    public void ShowQuestion()
    {
        Console.WriteLine($"Multiple Choice Question: {Content}");
        foreach (var choice in Choices)
        {
            Console.WriteLine($"- {choice}");
        }
        
    }
}
