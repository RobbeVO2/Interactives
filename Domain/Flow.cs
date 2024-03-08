namespace IA.Domain;

public class Flow
{
    public int Id { get; set; }
    public string Name { get; set; }
    public IEnumerable<Subthema> Subthemas { get; set; }
}
