namespace IA.Domain;

public class Notities
{
    public int Id { get; set; }
    public string GebruikerId { get; set; }
    public string Tekst { get; set; }
    public DateTime AangemaaktOp { get; set; } = DateTime.Now;
}
