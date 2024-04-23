using System.ComponentModel.DataAnnotations;
using IA.Domain.Question;

namespace IA.Domain;

public class Flow
{
    [Key]
    public int Id { get; set; }
    [Required]
    public string Name { get; set; }
    [Required]
    public FlowType FlowType { get; set; }
    public IEnumerable<SubTheme> SubThemes { get; set;}
    public IEnumerable<Session> Sessions { get; set; }
    public Project Project { get; set; }
    public IEnumerable<Participant> Participants { get; set; }
    
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        List<ValidationResult> errors = new List<ValidationResult>();
        if (SubThemes.Count() > 10)
        {
            ValidationResult error = new ValidationResult("No more then 10 sub themes for a flow are allowed!",
                new string[] { nameof(SubThemes) });
            errors.Add(error);
        }
        return errors;
    }
}
