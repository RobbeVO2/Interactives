using System.ComponentModel.DataAnnotations;
using IA.Domain.Question;

namespace IA.Domain;

public class Flow
{
    [Key] public int Id { get; init; }

    [StringLength(255)][Required] public string Name { get; set; }

    [Required] public FlowType FlowType { get; set; }

    public IEnumerable<Subtheme> Subthemes { get; init; }
    public IEnumerable<Session> Sessions { get; init; }
    public Project Project { get; set; }
    public IEnumerable<Participant> Participants { get; init; }
    [StringLength(255)]public string ImageName { get; set; }
    public bool ContactCollection { get; set; } = true;


    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        var errors = new List<ValidationResult>();
        if (Subthemes.Count() <= 10) return errors;
        var error = new ValidationResult("No more then 10 subthemes for a flow are allowed!",
            new[] { nameof(Subthemes) });
        errors.Add(error);

        return errors;
    }
}