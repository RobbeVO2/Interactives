using IA.Domain;
using IA.Domain.Question;
using Microsoft.EntityFrameworkCore;
using Type = IA.Domain.Question.Type;

namespace IA.DAL.EF;

public class QuestionRepository : IQuestionRepository
{
    private readonly IaDbContext _context;

    public QuestionRepository(IaDbContext context)
    {
        _context = context;
    }

    public IEnumerable<Question> ReadAllQuestions()
    {
        return _context.Questions;
    }

    public Question ReadQuestion(int id)
    {
        return _context.Questions.Include(q => q.Option)
            .Include(q => q.Subtheme)
            .ThenInclude(s => s.Flow)
            .SingleOrDefault(q => q.Id == id);
    }


    public void DeleteQuestion(int id)
    {
        var question = ReadQuestion(id);
        _context.Questions.Remove(question);
        foreach (var option in question.Option)
            if (option.NextQuestionId != null)
                _context.Questions.Remove(ReadQuestion((int)option.NextQuestionId));
    }

    public Question ReadQuestionWithSubThemeAndFlowAndSession(int id)
    {
        return _context.Questions.Include(q => q.Option)
            .Include(q => q.Subtheme)
            .ThenInclude(s => s.Flow)
            .ThenInclude(f => f.Sessions)
            .SingleOrDefault(q => q.Id == id);
    }

    public Question CreateQuestion(Question question)
    {
        var dbQuestion = _context.Questions.Add(question);
        return dbQuestion.Entity;
    }

    public int? GetMaxQuestionOrderPlacement()
    {
        return _context.Questions.Max(q => (int?)q.QuestionOrderPlacement);
    }


    public Question LinkImageToQuestion(string fileName, int questionId)
    {
        var question = _context.Questions.Find(questionId);
        if (question != null) question.ImageName = fileName;
        return question;
    }
}