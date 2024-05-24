using Type = IA.Domain.Question.Type;

namespace UI_MVC.Models.Dto;

public class QuestionDto
{
    public int Id { get; set; }
    public string Content { get; set; }
    public Type Type { get; set; }
    public List<AnswerDto> Answers { get; set; }
}