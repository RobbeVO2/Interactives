namespace UI_MVC.Models;

public class RangeQuestionViewModel
{
    public int RangeQuestionId { get; set; }
    public string QuestionText { get; set; }
    public int SelectedValue { get; set; }
    public IEnumerable<string> Labels { get; set; } = new List<string>
    {
        "Helemaal oneens", "Oneens", "Enigszins oneens",
        "Neutraal", "Enigszins eens", "Eens", "Helemaal eens"
    };
}
