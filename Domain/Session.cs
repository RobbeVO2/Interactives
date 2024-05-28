using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace IA.Domain;

public class Session
{
    [Key] public int Id { get; init; }

    public DateTime StartTime { get; init; }
    public DateTime? EndTime { get; set; } //if null = ongoing or planned
    public IEnumerable<Note> Notes { get; init; }
    public IEnumerable<IdentityUser> Users { get; init; }
    public Flow Flow { get; init; }

    // ReSharper disable once UnusedMember.Global
    // ReSharper disable once UnusedParameter.Global
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        var errors = new List<ValidationResult>();
        if (StartTime > DateTime.Now)
        {
            var error = new ValidationResult("A project cannot be made in the future!",
                new[] { nameof(StartTime) });
            errors.Add(error);
        }

        // ReSharper disable once InvertIf
        if (EndTime < StartTime)
        {
            var error = new ValidationResult("A project cannot be ended before it started!",
                new[] { nameof(EndTime), nameof(StartTime) });
            errors.Add(error);
        }

        return errors;
    }
}