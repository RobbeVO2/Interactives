namespace IA.Domain;

public class Antwoord
{
    public int Id { get; set; }
    public int VraagId { get; set; }
    public string GebruikerId { get; set; }
    public string Inhoud { get; set; }
}
