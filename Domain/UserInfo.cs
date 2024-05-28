using System.ComponentModel.DataAnnotations;

namespace IA.Domain;

//splitsen in participant met Id en flow + contactgegevens (participant: suggestie owned type)
public class UserInfo
{
    [StringLength(255)] public string Name { get; init; }

    [StringLength(500)][Required] [EmailAddress] public string Email { get; init; }

    [StringLength(255)][Phone] public string PhoneNumber { get; init; }
    


    public Participant Participant { get; set; }
}