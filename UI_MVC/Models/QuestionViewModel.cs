using IA.Domain.Question;

namespace UI_MVC.Models;

public class QuestionViewModel
{
    public string Subtheme { get; set; }
    public List<Question> Questions { get; set; }
}