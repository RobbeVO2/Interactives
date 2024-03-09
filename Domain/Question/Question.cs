namespace IA.Domain;

public class Question
{
    public int Id { get; set; }
    public string Content { get; set; }
    public string Type { get; set; }
    public bool IsAnswered { get; set; }

    public List<Answer> Answers { get; set; }
    public Subthema Subthema { get; set; }

    public Question(){}
    public Question(string content)
    {
        Content = content;
    }
}
