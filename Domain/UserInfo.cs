using System.ComponentModel.DataAnnotations;
namespace IA.Domain;

//splitsen in participant met Id en flow + contactgegevens (participant: suggestie owned type)
public class UserInfo
{
    public string Name { get; set; }
    [Required]
    [EmailAddress]
    public string Email { get; set; }
    [Phone]
    public string PhoneNumber { get; set; }

    public string Password { get; set; }
    public string ConfirmPassword { get; set; }


    public Participant Participant { get; set; }

}