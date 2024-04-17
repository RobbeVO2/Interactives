namespace IA.Domain;

public class Session
{
    public int Id { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime? EndTime { get; set; } //if null = ongoing or planned
    public IEnumerable<Note> Notes { get; set; }
    public IEnumerable<User> Users { get; set; }
    public Flow Flow { get; set; }
}
