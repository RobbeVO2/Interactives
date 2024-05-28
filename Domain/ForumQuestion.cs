using System.ComponentModel.DataAnnotations;

namespace IA.Domain;

public class ForumQuestion
{
    public int Id { get; init; }

    [StringLength(150)] public string Title { get; init; }

    [StringLength(255)] public string Content { get; init; }

    [StringLength(255)]public string Author { get; init; }
    public DateTime CreatedAt { get; init; }
    public ICollection<ForumAnswer> ForumAnswers { get; init; } = new List<ForumAnswer>();
    public int Likes { get; set; }
    public int Dislikes { get; set; }
}