using Microsoft.AspNetCore.Identity;

namespace IA.Domain;

public class Employee : IdentityUser
{
    public string Company { get; set; }
}