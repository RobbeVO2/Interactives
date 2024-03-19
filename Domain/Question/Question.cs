using Microsoft.Extensions.Options;

namespace IA.Domain.Question;

public class Question
{
    public int Id { get; set; }
    public string Content { get; set; }
    public Type Type { get; set; }
    public bool IsAnswered { get; set; }
    public int NextQuestionId { get; set; }

    public List<Answer> Answers { get; set; }
    public Subtheme Subtheme { get; set; }
    
    public int MinValue { get; set; }
    public int MaxValue { get; set; }
  public IEnumerable<Option> Option { get; set; }
  

    
    public Question(string content)
    {
        Content = content;
    }

    protected Question()
    {
    }
}
