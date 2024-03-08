namespace IA.Domain;

public class Flow
{
    public int Id { get; set; }
    public string Name { get; set; }
    public List<Question> Questions { get; set; } = new List<Question>();
}
