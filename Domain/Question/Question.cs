using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Options;

namespace IA.Domain.Question;

public class Question
{
    [Required]
    public int Id { get; set; }
    [Required]
    [StringLength(255)]
    public string Content { get; set; }
    public Type Type { get; set; }
    //een question is toch niet afhankelijk van de session dus waarom zou je dit bijhouden?
    public bool IsAnswered { get; set; }
    public int NextQuestionId { get; set; }
    
    public IEnumerable<Answer> Answers { get; set; }
    public Subtheme Subtheme { get; set; }
    
    //hoort bij range toch?
    public int MinValue { get; set; }
    public int MaxValue { get; set; }
    //en deze bij multiple choice?
    public IEnumerable<Option> Option { get; set; }
  

    
    public Question(string content)
    {
        Content = content;
    }

    protected Question()
    {
    }
}
