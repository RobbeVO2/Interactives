namespace IA.Domain;

public class User
{
    public string Id { get; set; }
    public string Naam { get; set; }
    public string Email { get; set; }
    public string Rol { get; set; } // Bijvoorbeeld "Begeleider", "Eindgebruiker", "Beheerder"
}
