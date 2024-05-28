using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IA.Domain.Question;

public class Question
{
    public Question(string content)
    {
        Content = content;
    }

    public Question()
    {
    }

    [Key] public int Id { get; init; }

    [Required] [StringLength(255)] public string Content { get; init; }

    public Type Type { get; init; }
    public bool IsAnswered { get; init; }

    [Range(1, int.MaxValue)] public int QuestionOrderPlacement { get; set; }

    public int QuestionIdBeforeConditional { get; set; }

    [StringLength(255)]public string ImageName { get; set; }

    public IEnumerable<Answer> Answers { get; init; }
    public Subtheme Subtheme { get; set; }

    public IEnumerable<Option> Option { get; set; }

    [NotMapped] public UserInfo User { get; init; }
}