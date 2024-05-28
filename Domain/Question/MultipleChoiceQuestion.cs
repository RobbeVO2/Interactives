namespace IA.Domain.Question;

public class MultipleChoiceQuestion : Question
{
    public MultipleChoiceQuestion()
    {
        Type = Type.MultipleChoice;
    }

    public void ShowQuestion()
    {
        Console.WriteLine($"Multiple Choice Question: {Content}");
    }
}