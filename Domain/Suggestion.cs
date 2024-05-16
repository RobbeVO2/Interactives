using System.ComponentModel.DataAnnotations;

namespace IA.Domain;

public class Suggestion
{
    [Key]
    public int Id { get; set; }
    [Required]
    public string Text { get; set; }
    public DateTime CreatedOn { get; set; } = DateTime.Now;
}