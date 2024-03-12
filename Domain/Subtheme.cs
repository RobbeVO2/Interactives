namespace IA.Domain;

public class Subtheme
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string Title { get; set; }
    public List<Question.Question> Questions { get; set; }
    public Flow Flow { get; set; }
}
