using System.ComponentModel.DataAnnotations;

namespace IA.Domain;

public class UserInfo
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    
    public string PhoneNumber { get; set; }
    public Flow? Flow { get; set; }
}