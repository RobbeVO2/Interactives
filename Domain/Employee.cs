using Microsoft.AspNetCore.Identity;

namespace IA.Domain;

public class Employee : IdentityUser
{
    public Company Company { get; set; }
}