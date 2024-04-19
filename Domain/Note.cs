using System.ComponentModel.DataAnnotations;

namespace IA.Domain;

public class Note
{
    [Key]
    public int Id { get; set; }
    //public string SuperVisorId { get; set; }
    public string Text { get; set; }
    public DateTime CreatedOn { get; set; } = DateTime.Now;
    
    public int QuestionId { get; set; }
    //public Session Session { get; set; }
    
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
