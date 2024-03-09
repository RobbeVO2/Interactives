namespace IA.Domain;

public class Flow
{
    public int Id { get; set; }
    public string Name { get; set; }
    public List<Subthema> Subthemas { get; set; }
    public List<Session> Sessions { get; set; }
    public Project Project { get; set; }
}
