namespace IA.Domain;

public class Subtheme
{
    public int Id { get; set; }
    //waarom?
    public string Name { get; set; }
    public string Description { get; set; }
    public string Title { get; set; }
    public IEnumerable<Question.Question> Questions { get; set; }
    public Flow Flow { get; set; }
}
