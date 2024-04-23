using System.ComponentModel.DataAnnotations;
using IA.Domain;
using IA.Domain.Question;
using Type = IA.Domain.Question.Type;


namespace UI_MVC.Models;

public class AddQuestionViewModel
{
    [Required]
    [StringLength(255)]
    public string Content { get; set; }
    public Type Type { get; set; }
    public IEnumerable<Option> Option { get; set; }
    
    
}