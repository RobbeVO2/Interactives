using IA.Domain.Question;
using Microsoft.EntityFrameworkCore;

namespace IA.DAL.EF;

public class OptionRepository : IOptionRepository
{
    private readonly IaDbContext _context;
    
    public OptionRepository(IaDbContext context)
    {
        _context = context;
    }
    public  IEnumerable<Option> ReadAllOptions()
    {
        return _context.Options;
    }
    
    
    public Option ReadOption(int id)
    {
        return _context.Options.Find(id);
    }

    public void CreateOption(Option option)
    {
        var dbOption = _context.Options.Add(option);
    }

    public void UpdateOption(Option option)
    {
        var existingOption = ReadOption(option.Id);

        if (existingOption == null)
        {
            return;
        }

        var entityProperties = typeof(Option).GetProperties();

        foreach (var prop in entityProperties)
        {
            if (prop.Name == "Id") continue;
            var updatedValue = prop.GetValue(option);

            prop.SetValue(existingOption, updatedValue);
        }
    }

    public void DeleteOption(int id)
    {
        var option = ReadOption(id);
        var conditionalQuestion = _context.Questions.Find(option.NextQuestionId);
        if (conditionalQuestion != null)
        {
            _context.Questions.Remove(conditionalQuestion);
        }
        _context.Options.Remove(option);
    }

    public void UpdateOption(int id, string newText)
    {
        var option = _context.Options.Find(id);
        if (option != null) option.Text = newText;
    }

    public Option ReadOptionWithQuestion(int id)
    {
        return _context.Options
            .Include(o => o.Question)
            .SingleOrDefault(o => o.Id == id);
    }

    public void LinkQuestionToOption(int questionId, int optionId)
    {
        var question = _context.Questions.Find(questionId);
        var option = ReadOptionWithQuestion(optionId);

        if (question != null && option != null)
        {
            question.QuestionOrderPlacement = 0;
            question.QuestionIdBeforeConditional = option.Question.Id;
            option.NextQuestionId = questionId;
        }
    }
}