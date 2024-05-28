using System.ComponentModel.DataAnnotations;

namespace IA.Domain;

public class Note
{
    [Key] public int Id { get; set; }

    [Required] public string Text { get; set; }

    public DateTime CreatedOn { get; set; } = DateTime.Now;
    public int QuestionId { get; set; }
    public Session Session { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        var errors = new List<ValidationResult>();
        if (CreatedOn > DateTime.Now)
        {
            var error = new ValidationResult("notes cannot be made in the future",
                new[] { nameof(CreatedOn) });
            errors.Add(error);
        }

        return errors;
    }
}