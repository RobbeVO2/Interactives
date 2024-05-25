using System.ComponentModel.DataAnnotations;

namespace IA.Domain;

public class Subtheme
{
    [Key]
    public int Id { get; set; }
    public string Description { get; set; }
    [Required]
    [StringLength(255)]
    public string Title { get; set; }
    public string ImageName { get; set; }
    public IEnumerable<Question.Question> Questions { get; set; }
    public Flow Flow { get; set; }
    
    public Subtheme(string title, string description)
    {
        Title = title;
        Description = description;
    }

    public Subtheme()
    {
        
    }
}
