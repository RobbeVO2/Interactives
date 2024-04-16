using System.ComponentModel.DataAnnotations;

namespace IA.Domain.Question;

public class Option
{
    [Required]
    public int Id { get; set; }
    [Required]
    [StringLength(255)]
    public string Text { get; set; }
    public int? NextQuestionId { get; set; }

    public Question Question { get; set; }

    public override string ToString()
    {
        return Text;
    }
}