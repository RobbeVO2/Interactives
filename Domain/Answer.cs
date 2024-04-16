namespace IA.Domain;

public class Answer
{
    public int Id { get; set; }
    public string Content { get; set; }

    //public User User { get; set; }
    public Question.Question Question { get; set; }

    public string UserId { get; set; }
    //public IEnumerable<Note> Notes { get; set; }
}
