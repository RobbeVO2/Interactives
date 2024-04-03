namespace IA.Domain.Question;

public class SingleChoiceQuestion : Question
{
    public IEnumerable<Option> Choices { get; set; }

    public SingleChoiceQuestion() : base()
    {
        Type = Type.SingleChoice;
    }

    public void ShowQuestion()
    {
        Console.WriteLine($"Single Choice Question: {Content}");
        foreach (var choice in Choices)
        {
            Console.WriteLine($"- {choice}");
        }
        
    }
}