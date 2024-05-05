using System.ComponentModel.DataAnnotations;

namespace IA.Domain;

public class Answer
{
    [Key]
    public int Id { get; set; }
    [StringLength(255)]
    public string Content { get; set; }

    //public User User { get; set; }
    public Question.Question Question { get; set; }
    //public IEnumerable<Note> Notes { get; set; }
    
    public Participant User { get; set; }

}
