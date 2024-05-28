using System.ComponentModel.DataAnnotations;

namespace IA.Domain;

public class Answer
{
    [Key] public int Id { get; init; }

    [StringLength(255)] public string Content { get; init; }

    public Question.Question Question { get; init; }
    public Participant User { get; init; }
}