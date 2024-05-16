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
    public IEnumerable<Subtheme> Subthemes { get; set;}
    public IEnumerable<Session> Sessions { get; set; }
    public Project Project { get; set; }
    public IEnumerable<Participant> Participants { get; set; }
    public IEnumerable<Post> Posts { get; set; }

    
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        List<ValidationResult> errors = new List<ValidationResult>();
        if (Subthemes.Count() > 10)
        {
            ValidationResult error = new ValidationResult("No more then 10 subthemes for a flow are allowed!",
                new string[] { nameof(Subthemes) });
            errors.Add(error);
        }
        return errors;
    }

}
