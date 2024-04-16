using Microsoft.AspNetCore.Identity;

namespace IA.Domain;

public class User
{
    public string Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public string Tel { get; set; }
    public string Role { get; set; } // E.G.: "Begeleider", "Eindgebruiker", "Beheerder"
    public IEnumerable<Answer> Answers { get; set; }
    public Session Session { get; set; } //dit klopt niet naar mijn gevoel (geen geschiedenis)
}
