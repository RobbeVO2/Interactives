namespace IA.Domain.Question;

public class MultipleChoiceQuestion : Question
{
    public IEnumerable<Option> Choices { get; set; }

    public MultipleChoiceQuestion() : base()
    {
        Type = Type.MultipleChoice;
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
