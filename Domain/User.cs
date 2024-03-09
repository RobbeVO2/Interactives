namespace IA.Domain;

public class User
{
    public string Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public string Role { get; set; } // Bijvoorbeeld "Begeleider", "Eindgebruiker", "Beheerder"
    
    public List<Answer> Answers { get; set; }
    public Session Session { get; set; }
}
