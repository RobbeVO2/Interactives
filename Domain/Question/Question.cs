namespace IA.Domain;

public class Question
{
    public int Id { get; set; }
    public string Content { get; set; }
    public string Type { get; }
    public bool IsAnswered { get; set; }

    public Question(){}
    public Question(string content)
    {
        Content = content;
    }
    
}
