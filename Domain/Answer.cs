using System.ComponentModel.DataAnnotations;

namespace IA.Domain;

public class Answer
{
    [Required]
    public int Id { get; set; }
    [Required]
    [StringLength(255)]
    public string Content { get; set; }

    //public User User { get; set; }
    public Question.Question Question { get; set; }
    //public IEnumerable<Note> Notes { get; set; }
}
