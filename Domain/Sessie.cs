namespace IA.Domain;

public class Sessie
{
    public int Id { get; set; }
    public string GebruikerId { get; set; }
    public int FlowId { get; set; }
    public DateTime StartTijd { get; set; }
    public DateTime? EindTijd { get; set; }
}
