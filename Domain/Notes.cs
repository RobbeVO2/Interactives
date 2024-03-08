namespace IA.Domain;

public class Notes
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Text { get; set; }
    public DateTime CreatedOn { get; set; } = DateTime.Now;
}
