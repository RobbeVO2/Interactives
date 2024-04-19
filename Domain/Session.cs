using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace IA.Domain;

public class Session
{
    [Key]
    public int Id { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime? EndTime { get; set; } //if null = ongoing or planned
    public IEnumerable<Note> Notes { get; set; }
    public IEnumerable<IdentityUser> Users { get; set; }
    public IdentityUser Supervisor { get; set; }
    public Flow Flow { get; set; }
    
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        List<ValidationResult> errors = new List<ValidationResult>();
        if (StartTime > DateTime.Now)
        {
            ValidationResult error = new ValidationResult("A project cannot be made in the future!",
                new string[] { nameof(StartTime) });
            errors.Add(error);
        }
        if (EndTime < StartTime)
        {
            ValidationResult error = new ValidationResult("A project cannot be ended before it started!",
                new string[] { nameof(EndTime), nameof(StartTime) });
            errors.Add(error);
        }
        return errors;
    }

}
