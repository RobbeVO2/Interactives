using System.ComponentModel.DataAnnotations;

namespace IA.Domain;

public class Project
{
    [Key] public int Id { get; init; }

    [Required] [StringLength(255)] public string Name { get; set; }

    public bool IsActive { get; set; }
    public DateOnly StartDate { get; init; }
    public DateOnly? EndDate { get; set; }
    [StringLength(2500)]public string Description { get; set; }
    [StringLength(255)]public string ImageName { get; set; }
    public Company OwnerCompany { get; set; }


    public ICollection<Flow> Flows { get; init; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        var errors = new List<ValidationResult>();
        if (StartDate > new DateOnly(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day))
        {
            var error = new ValidationResult("A project cannot be made in the future!",
                new[] { nameof(StartDate) });
            errors.Add(error);
        }

        if (!(EndDate < StartDate)) return errors;
        {
            var error = new ValidationResult("A project cannot be ended before it started!",
                new[] { nameof(EndDate), nameof(StartDate) });
            errors.Add(error);
        }

        return errors;
    }
}