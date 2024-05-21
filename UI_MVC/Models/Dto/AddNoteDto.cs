namespace UI_MVC.Models.Dto;

public class AddNoteDto
{
    public string Text { get; set; }
    public string CreatedOn { get; set; }
    public int QuestionId { get; set; }
    public int SessionId { get; set; }
}