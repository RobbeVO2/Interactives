using System.ComponentModel.DataAnnotations;

namespace IA.Domain;

public class Project
{
    [Key]
    public int Id { get; set; }
    [Required]
    [StringLength(255)]
    public string Name { get; set; } 
    public bool IsActive { get; set; } 
    public DateOnly StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public string Description { get; set; }
    public string ImageName { get; set; }
    public Company OwnerCompany { get; set; }
    
    
    public ICollection<Flow> Flows { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        List<ValidationResult> errors = new List<ValidationResult>();
        if (StartDate > new DateOnly(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day))
        {
            ValidationResult error = new ValidationResult("A project cannot be made in the future!",
                new string[] { nameof(StartDate) });
            errors.Add(error);
        }
        if (EndDate < StartDate)
        {
            ValidationResult error = new ValidationResult("A project cannot be ended before it started!",
                new string[] { nameof(EndDate), nameof(StartDate) });
            errors.Add(error);
        }
        return errors;
    }
}
