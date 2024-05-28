using System.ComponentModel.DataAnnotations;
// ReSharper disable All
namespace UI_MVC.Models;

public class AddOptionsViewModel
{
    [Required] [StringLength(255)] public string Text { get; set; }
}