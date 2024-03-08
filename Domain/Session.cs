namespace IA.Domain;

public class Session
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int FlowId { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime? EindTime { get; set; }
}
