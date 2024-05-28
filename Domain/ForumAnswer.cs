using System.ComponentModel.DataAnnotations;

namespace IA.Domain;

public class ForumAnswer
{
    public int Id { get; set; }

    [StringLength(2550)] public string Content { get; set; }

    [StringLength(100)] public string Author { get; set; }
    public DateTime CreatedAt { get; set; }
    public int? ForumQuestionId { get; set; }
    public ForumQuestion ForumQuestion { get; set; }
    public ICollection<ForumAnswer> ForumAnswers { get; set; } = new List<ForumAnswer>();
    public ForumAnswer ParentForumAnswer { get; set; }
    public int Likes { get; set; }
    public int Dislikes { get; set; }
}