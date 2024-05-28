using System.ComponentModel.DataAnnotations;

namespace IA.Domain;

public class Company
{
    [Key] public int Id { get; init; }

    [StringLength(255)] public string Name { get; init; }
    [StringLength(255)] public string LogoFileName { get; set; }

    public IEnumerable<Project> Projects { get; init; }
    public IEnumerable<Employee> Employees { get; init; }
}