using System.ComponentModel.DataAnnotations;

namespace UI_MVC.Models;

public class ContactViewModel
{
    [Required]
    [StringLength(30, MinimumLength = 3)]
    public string Subject { get; init; }

    [Required(ErrorMessage = "Please enter a message.")]
    public string Message { get; init; }
}