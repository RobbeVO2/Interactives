using System.ComponentModel.DataAnnotations;
using IA.Domain;

namespace UI_MVC.Models.Dto;

public class CompanyProjectsDto
{
    [Key] public int Id { get; init; }

    [Required] [StringLength(255)] public string Name { get; set; }

    public bool IsActive { get; set; }
    public DateOnly StartDate { get; init; }
    public DateOnly? EndDate { get; set; }
    [StringLength(2500)] public string Description { get; set; }
    [StringLength(255)] public string ImageName { get; set; }
}