using System.ComponentModel.DataAnnotations;

namespace IA.Domain;

public class Company
{
    [Key]
    public int Id { get; set; }
    public string Name { get; set; }
    public string LogoFileName { get; set; }

    public IEnumerable<Project> Projects { get; set; }
    public IEnumerable<Employee> Employees { get; set; }
}