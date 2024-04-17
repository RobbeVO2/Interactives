using System.ComponentModel.DataAnnotations;

namespace UI_MVC.Models;

public class ProjectViewModel : IValidatableObject
{
    
    
    [Required(ErrorMessage = "The name of the project is required")]
    [MinLength(1)]
    [MaxLength(50)]
    public string Name { get; set; }
    
    [Required(ErrorMessage = "The start date of the project is required")]
    public DateOnly StartDate { get; set; }
    
    [MaxLength(500)]
    public string Description { get; set; }
    
    IEnumerable<ValidationResult> IValidatableObject.Validate(ValidationContext validationContext)
    {
        var errors = new List<ValidationResult>();
        
        var todayDateOnly = DateOnly.FromDateTime(DateTime.Today);

        if (StartDate < todayDateOnly)
        {
            errors.Add(new ValidationResult("The start date of the project cannot be in the past.",
                new[] { nameof(StartDate) }));
        }
        
        return errors;
    }
    
    public ProjectViewModel() {
        
    }
    
}