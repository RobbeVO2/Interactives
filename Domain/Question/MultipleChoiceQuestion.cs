using System.ComponentModel.DataAnnotations;

namespace IA.Domain.Question;

public class MultipleChoiceQuestion : Question
{
    

    public MultipleChoiceQuestion() : base()
    {
        Type = Type.MultipleChoice;
    }

    public void ShowQuestion()
    {
        Console.WriteLine($"Multiple Choice Question: {Content}");
        
    }
    
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        List<ValidationResult> errors = new List<ValidationResult>();
        if (Choices.Count() > 15)
        {
            ValidationResult error = new ValidationResult("No more then 15 options for a multiple choice " +
                                                          "question are allowed!",
                new string[] { nameof(Choices) });
            errors.Add(error);
        }
        return errors;
    }

}
