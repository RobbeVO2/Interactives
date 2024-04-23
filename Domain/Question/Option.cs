using System.ComponentModel.DataAnnotations;

namespace IA.Domain.Question;

public class Option
{
    [Key]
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
    
    /*public Option(string text)
    {
        Text = text;
    }*/
    public Option()
    {
        
    }
}