using System.ComponentModel.DataAnnotations;
using IA.Domain.Question;

namespace UI_MVC.Models;

public class AddOptionsViewModel
{
    [Required]
    [StringLength(255)]
    public string Text { get; set; }

    public AddOptionsViewModel()
    {
        
    }
    
}