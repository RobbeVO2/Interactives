namespace IA.Domain;

public class MultipleChoiceQuestion : Question.Question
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
