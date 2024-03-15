namespace IA.Domain;

public class Answer
{
    public int Id { get; set; }
    public string Content { get; set; }

    //public User User { get; set; }
    public Question.Question Question { get; set; }
    //public List<Note> Notes { get; set; }
}
