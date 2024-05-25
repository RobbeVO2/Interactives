using System.ComponentModel.DataAnnotations;

namespace IA.Domain;

public class ForumQuestion
{
    public int Id { get; set; }
    [StringLength(50)]
    public string  Title { get; set; }
    [StringLength(255)]
    public string  Content { get; set; }

    public string Author { get; set; }
    public DateTime CreatedAt { get; set; }
    public ICollection<ForumAnswer> ForumAnswers { get; set; } = new List<ForumAnswer>();
    public int Likes { get; set; }
    public int Dislikes { get; set; }
}