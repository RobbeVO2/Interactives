namespace IA.Domain.Question;

public class MultipleChoiceQuestion : Question
{
    public List<Option> Choices { get; set; }

    public MultipleChoiceQuestion()
    {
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
