namespace UI_MVC.Models;

public class MultipleChoiceViewModel
{
    public int Id { get; set; }
    public string Content { get; set; }
    public List<string> Options { get; set; }
    public List<Int32> Answers { get; set; }
}