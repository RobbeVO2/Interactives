using System.ComponentModel.DataAnnotations;

namespace IA.Domain;

public class Post
{
    [Key]
    public int Id { get; set; }
    public string Title { get; set; }
    public string Content { get; set; }
    public DateTime CreatedOn { get; set; } = DateTime.Now;
    public int Score { get; set; }
    public Flow Flow { get; set; }
}