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

    public Question CreateQuestions(Question entity)
    {
        var dbQuestion = _context.Questions.Add(entity);
        return dbQuestion.Entity;
    }

    public void UpdateQuestion(Question entity)
    {
        var existingQuestion = ReadQuestion(entity.Id);

        if (existingQuestion == null)
        {
            return;
        }

        var entityProperties = typeof(Question).GetProperties();

        foreach (var prop in entityProperties)
        {
            if (prop.Name == "Id") continue;
            var updatedValue = prop.GetValue(entity);

            prop.SetValue(existingQuestion, updatedValue);
        }
    }

    public void DeleteQuestion(int id)
    {
        var question = ReadQuestion(id);
        _context.Questions.Remove(question);
        foreach (var option in question.Option)
        {
            if (option.NextQuestionId != null)
            {
                _context.Questions.Remove(ReadQuestion((int)option.NextQuestionId));
            }
        }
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

    public IEnumerable<Question> ReadDataQuestions()
    {
        if (_context.Questions == null)
        {
            throw new InvalidOperationException("Questions collection in the context is null.");
        }

        return _context.Questions
            .Include(q => q.Option)
            .Include(q => q.Subtheme)
            .Where(q => (q.Type == Type.Range || q.Type == Type.MultipleChoice || q.Type == Type.SingleChoice) && q.Answers.Any())
            .Select(q => new Question
            {
                Id = q.Id,
                Content = q.Content,
                Type = q.Type,
                Subtheme = q.Subtheme != null ? new Subtheme { Id = q.Subtheme.Id, Title = q.Subtheme.Title } : null,
                Option = q.Option.Select(o => new Option { Id = o.Id, Text = o.Text }).ToList()
            })
            .ToList();
    }

    public Question LinkImageToQuestion(string fileName, int questionId)
    {
        var question = _context.Questions.Find(questionId);
        if (question != null) question.ImageName = fileName;
        return question;
    }

    public IEnumerable<Question> ReadQuestionsForData()
    {
        return _context.Questions
            .Include(q => q.Answers)
            .Include(q => q.Option)
            .Include(q => q.Subtheme)
            .Where(q => (q.Type == Type.Range || q.Type == Type.MultipleChoice || q.Type == Type.SingleChoice) && q.Answers.Any())
            .ToList();
    }
}