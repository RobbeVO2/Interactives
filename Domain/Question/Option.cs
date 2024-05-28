using System.ComponentModel.DataAnnotations;

namespace IA.Domain.Question;

public class Option
{
    public Option(string text)
    {
        Text = text;
    }

    public Option()
    {
    }

    [Key] public int Id { get; init; }

    [Required] [StringLength(255)] public string Text { get; set; }

    public int? NextQuestionId { get; set; }

    public Question Question { get; init; }

    public override string ToString()
    {
        return Text;
    }
}