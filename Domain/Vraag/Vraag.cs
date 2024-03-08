namespace IA.Domain;

public abstract class Vraag
{
    public int Id { get; set; }
    public string Inhoud { get; set; }
    public abstract string Type { get; }

    protected Vraag(string inhoud)
    {
        Inhoud = inhoud;
    }

    public abstract void ToonVraag();
}
