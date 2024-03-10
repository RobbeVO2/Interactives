namespace IA.Domain;

public class Note
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Text { get; set; }
    public DateTime CreatedOn { get; set; } = DateTime.Now;
    
    public Answer Answer { get; set; }
    public Session Session { get; set; }
}
