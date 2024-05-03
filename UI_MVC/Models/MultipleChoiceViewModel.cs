namespace UI_MVC.Models;

public class MultipleChoiceViewModel
{
    public int Id { get; set; }
    public string Content { get; set; }
    public IEnumerable<string> Options { get; set; }
    public IEnumerable<Int32> Answers { get; set; }
}