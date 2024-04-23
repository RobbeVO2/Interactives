using System.ComponentModel.DataAnnotations;

namespace IA.Domain;

//splitsen in user met Id en flow + contactgegevens (participant: suggestie owned type)
public class UserInfo
{
    [Key]
    public Guid Id { get; set; }
    public string Name { get; set; }
    [Required]
    [EmailAddress]
    public string Email { get; set; }
    [Phone]
    public string PhoneNumber { get; set; }
    public Flow Flow { get; set; }
}