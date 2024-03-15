using IA.Domain.Question;

namespace IA.Domain;

public class Option
{
    public int Id { get; set; }
    public string Text { get; set; }
    public int? NextQuestionId { get; set; }

    public MultipleChoiceQuestion Question { get; set; }

    public override string ToString()
    {
        return Text;
    }
}