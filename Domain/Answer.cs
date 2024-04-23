using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace IA.Domain;

public class Answer
{
    [Key]
    public int Id { get; set; }
    [StringLength(255)]
    public string Content { get; set; }
    
    //verbinden met nieuwe klasse participant
    public IdentityUser User { get; set; }
    public Question.Question Question { get; set; }
    //public IEnumerable<Note> Notes { get; set; }
}
