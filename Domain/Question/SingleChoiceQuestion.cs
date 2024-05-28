using System.ComponentModel.DataAnnotations;

namespace IA.Domain.Question;

public class SingleChoiceQuestion : Question
{
    public SingleChoiceQuestion()
    {
        Type = Type.SingleChoice;
    }

    public IEnumerable<Option> Choices { get; set; }

    // ReSharper disable once UnusedMember.Global
    // ReSharper disable once UnusedParameter.Global
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        var errors = new List<ValidationResult>();
        if (Choices.Count() <= 15) return errors;
        var error = new ValidationResult("No more then 15 options for a single choice " +
                                         "question are allowed",
            new[] { nameof(Choices) });
        errors.Add(error);

        return errors;
    }
}