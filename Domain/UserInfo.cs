using System.ComponentModel.DataAnnotations;

namespace IA.Domain;

public class UserInfo
{
    [Key]
    public int Id { get; set; }
    public string Name { get; set; }
    [Required]
    [EmailAddress]
    public string Email { get; set; }
    [Phone]
    public string PhoneNumber { get; set; }
    public int FlowId { get; set; }
}