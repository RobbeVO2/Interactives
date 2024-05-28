using System.ComponentModel.DataAnnotations;
using IA.Domain.Question;
// ReSharper disable All
namespace UI_MVC.Models;

public class FlowViewModel
{
    [Required(ErrorMessage = "The name of the Flow is required")]
    [MinLength(1)]
    [MaxLength(50)]
    public string Name { get; set; }

    [Required(ErrorMessage = "The FlowType is required")]
    public FlowType FlowType { get; set; }
}