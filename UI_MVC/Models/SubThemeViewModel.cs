using System.ComponentModel.DataAnnotations;

namespace UI_MVC.Models;

public class SubThemeViewModel
{
    [Required(ErrorMessage = "The description of the SubTheme is required")]
    [MaxLength(500)]
    // ReSharper disable once UnusedAutoPropertyAccessor.Global
    public string Description { get; set; }


    [Required(ErrorMessage = "The name of the SubTheme is required")]
    [MinLength(1)]
    [MaxLength(50)]
    // ReSharper disable once UnusedAutoPropertyAccessor.Global
    public string Title { get; set; }
}