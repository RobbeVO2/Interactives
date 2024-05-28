using System.ComponentModel.DataAnnotations;

namespace IA.Domain;

public class Note
{
    [Key] public int Id { get; init; }

    [StringLength(1000)][Required] public string Text { get; init; }

    public DateTime CreatedOn { get; init; } = DateTime.Now;
    public int QuestionId { get; init; }
    public Session Session { get; set; }

    // ReSharper disable once UnusedMember.Global
    // ReSharper disable once UnusedParameter.Global
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        var errors = new List<ValidationResult>();
        if (CreatedOn <= DateTime.Now) return errors;
        var error = new ValidationResult("notes cannot be made in the future",
            new[] { nameof(CreatedOn) });
        errors.Add(error);

        return errors;
    }
}