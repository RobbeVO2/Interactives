using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.Extensions.Options;

namespace IA.Domain.Question;

public class Question 
{
    [Key]
    public int Id { get; set; }
    [Required]
    [StringLength(255)]
    public string Content { get; set; }
    public Type Type { get; set; }
    public bool IsAnswered { get; set; }
    [Range(1, Int32.MaxValue)]
    public int QuestionOrderPlacement { get; set; }
    public int QuestionIdBeforeConditional { get; set; }

    public string ImageName { get; set; }
    
    public IEnumerable<Answer> Answers { get; set; }
    public Subtheme Subtheme { get; set; }
    
    public IEnumerable<Option> Option { get; set; }
    [NotMapped]
    public UserInfo User { get; set; }


    public Question(string content)
    {
        Content = content;
    }

    public Question()
    {
       
    }
}
