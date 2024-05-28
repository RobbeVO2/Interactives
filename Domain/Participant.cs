using System.ComponentModel.DataAnnotations;

namespace IA.Domain;

public class Participant
{
    [Key] public Guid Id { get; init; }

    public int? FlowId { get; set; }

    public UserInfo UserInfo { get; set; }
    // ReSharper disable once CollectionNeverUpdated.Global
    public ICollection<ForumQuestion> ForumQuestions { get; init; }
    // ReSharper disable once CollectionNeverUpdated.Global
    public ICollection<ForumAnswer> ForumAnswers { get; init; }
}