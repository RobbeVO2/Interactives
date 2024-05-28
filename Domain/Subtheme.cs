using System.ComponentModel.DataAnnotations;

namespace IA.Domain;

public class Subtheme
{
    public Subtheme(string title, string description)
    {
        Title = title;
        Description = description;
    }

    public Subtheme()
    {
    }

    [Key] public int Id { get; init; }

    [StringLength(2500)] public string Description { get; set; }

    [Required] [StringLength(255)] public string Title { get; set; }

    [StringLength(255)] public string ImageName { get; set; }
    public IEnumerable<Question.Question> Questions { get; init; }
    public Flow Flow { get; set; }
}