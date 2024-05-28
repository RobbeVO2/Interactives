using Microsoft.Build.Framework;
// ReSharper disable All
namespace UI_MVC.Models.Dto;

public class UpdateQuestionOrderDto
{
    [Required] public List<int> QuestionIds { get; set; }
}