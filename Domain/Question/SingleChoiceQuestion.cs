using System.ComponentModel.DataAnnotations;

namespace IA.Domain.Question;

public class SingleChoiceQuestion : Question
{
    public SingleChoiceQuestion()
    {
        Type = Type.SingleChoice;
    }

    public IEnumerable<Option> Choices { get; set; }

    public void ShowQuestion()
    {
        Console.WriteLine($"Single Choice Question: {Content}");
        foreach (var choice in Choices) Console.WriteLine($"- {choice}");
    }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        var errors = new List<ValidationResult>();
        if (Choices.Count() > 15)
        {
            var error = new ValidationResult("No more then 15 options for a single choice " +
                                             "question are allowed",
                new[] { nameof(Choices) });
            errors.Add(error);
        }

        return errors;
    }
}