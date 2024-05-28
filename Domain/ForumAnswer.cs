using System.ComponentModel.DataAnnotations;

namespace IA.Domain;

public class ForumAnswer
{
    public int Id { get; init; }

    [StringLength(2550)] public string Content { get; init; }

    [StringLength(100)] public string Author { get; init; }
    public DateTime CreatedAt { get; init; }
    public int? ForumQuestionId { get; init; }
    public ForumQuestion ForumQuestion { get; init; }
    public ICollection<ForumAnswer> ForumAnswers { get; init; } = new List<ForumAnswer>();
    public ForumAnswer ParentForumAnswer { get; init; }
    public int Likes { get; set; }
    public int Dislikes { get; set; }
}