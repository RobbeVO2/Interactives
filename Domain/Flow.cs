namespace IA.Domain;

public class Flow
{
    public int Id { get; set; }
    public string Naam { get; set; }
    public List<Vraag> Vragen { get; set; } = new List<Vraag>();
}
