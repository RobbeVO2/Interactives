namespace IA.Domain;

public abstract class Question
{
    public int Id { get; set; }
    public string Content { get; set; }
    public abstract string Type { get; }

    protected Question(string content)
    {
        Content = content;
    }

    public abstract void ShowQuestion();
}
