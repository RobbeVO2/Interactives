namespace IA.Domain;

public class Session
{
    public int Id { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime? EndTime { get; set; } //if null = ongoing or planned
    public List<Note> Notes { get; set; }
    public List<User> Users { get; set; }
    public Flow Flow { get; set; }
}
