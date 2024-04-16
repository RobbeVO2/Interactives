using System.ComponentModel.DataAnnotations;

namespace IA.Domain;

public class Note : IValidatableObject
{
    [Required]
    public int Id { get; set; }
    [Required]
    public int UserId { get; set; }
    [Required]
    public string Text { get; set; }
    public DateTime CreatedOn { get; set; } = DateTime.Now;
    
    public Answer Answer { get; set; }
    public Session Session { get; set; }
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        List<ValidationResult> errors = new List<ValidationResult>();
        if (CreatedOn > DateTime.Now)
        {
            ValidationResult error = new ValidationResult("notes cannot be made in the future",
                new string[] { nameof(CreatedOn) });
            errors.Add(error);
        }
        return errors;
    }
}
