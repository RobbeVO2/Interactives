using IA.Domain;
using Microsoft.EntityFrameworkCore;

namespace IA.DAL.EF;

public class AnswerRepository : IAnswerRepository
{
    private readonly IaDbContext _context;

    public AnswerRepository(IaDbContext context)
    {
        _context = context;
    }

    public IEnumerable<Answer> ReadAllAnswers()
    {
        return _context.Answers;
    }

    public Answer ReadAnswer(int id)
    {
        return _context.Answers.Find(id);
    }

    

    public Answer UpdateAnswer(Answer entity)
    {
        var existingAnswer = ReadAnswer(entity.Id);

        if (existingAnswer == null) return null;

        var entityProperties = typeof(Answer).GetProperties();

        foreach (var prop in entityProperties)
        {
            // Only update properties that are not the Id
            if (prop.Name == "Id") continue;
            // Get the value of the property from the updated object
            var updatedValue = prop.GetValue(entity);

            // Set the value of the corresponding property in the existing entity
            prop.SetValue(existingAnswer, updatedValue);
        }

        return entity;
    }

    public void DeleteAnswer(int id)
    {
        _context.Answers.Remove(ReadAnswer(id));
    }

    public Answer CreateAnswerToQuestion(Answer answer)
    {
        _context.Answers.Add(answer);
        return answer;
    }

    public IEnumerable<AnswerSummary> ReadAnswersSummary(int questionId)
    {
        return _context.Answers.Include(answer => answer.Question)
            .AsEnumerable()
            .Where(a => a.Question.Id == questionId)
            .GroupBy(a => a.Content)
            .Select(g => new AnswerSummary { Response = g.Key, Count = g.Count() });
    }

    public IEnumerable<FlowSummary> ReadFlowUsage(Company company)
    {
        return _context.Answers
            .Include(a => a.Question)
            .ThenInclude(q => q.Subtheme)
            .ThenInclude(s => s.Flow)
            .Where(a => a.Question.Subtheme.Flow.Project.OwnerCompany == company)
            .GroupBy(a => new { a.Question.Subtheme.Flow.Name, a.Question.Subtheme.Title })
            .Select(g => new FlowSummary { Flow = g.Key.Name, Subtheme = g.Key.Title, Usage = g.Count() })
            .ToList();
    }

    public IEnumerable<SubthemeSummary> ReadSubthemeUsage(Company company)
    {
        return _context.Answers
            .Include(a => a.Question)
            .ThenInclude(q => q.Subtheme)
            .Where(a => a.Question.Subtheme.Flow.Project.OwnerCompany == company)
            .GroupBy(a => a.Question.Subtheme.Title)
            .Select(g => new SubthemeSummary { Subtheme = g.Key, Usage = g.Count() })
            .ToList();
    }
    

    public IEnumerable<Answer> ReadAnswersForExport(Company company)
    {
        return _context.Answers
            .Where(a => a.Question.Subtheme.Flow.Project.OwnerCompany == company)
            .Select(a => new Answer
            {
                Id = a.Id,
                Content = a.Content,
                Question = a.Question
            })
            .ToList();
    }

    public IEnumerable<Answer> GetAnswersWithQuestionAndSubthemeOfCompany(Company company)
    {
        return _context.Answers
            .Include(a => a.Question)
            .ThenInclude(q => q.Subtheme)
            .Where(a => a.Question.Subtheme.Flow.Project.OwnerCompany == company)
            .ToList();
    }

    public IEnumerable<FlowSummary> ReadFlowUsage()
    {
        return _context.Answers
            .Include(a => a.Question)
            .ThenInclude(q => q.Subtheme)
            .ThenInclude(s => s.Flow)
            .GroupBy(a => new { a.Question.Subtheme.Flow.Name, a.Question.Subtheme.Title })
            .Select(g => new FlowSummary { Flow = g.Key.Name, Subtheme = g.Key.Title, Usage = g.Count() })
            .ToList();
    }

    public IEnumerable<SubthemeSummary> ReadSubthemeUsage()
    {
        return _context.Answers
            .Include(a => a.Question)
            .ThenInclude(q => q.Subtheme)
            .GroupBy(a => a.Question.Subtheme.Title)
            .Select(g => new SubthemeSummary { Subtheme = g.Key, Usage = g.Count() })
            .ToList();
    }

    public IEnumerable<Answer> ReadAnswersForExport()
    {
        return _context.Answers
            .Select(a => new Answer
            {
                Id = a.Id,
                Content = a.Content,
                Question = a.Question
            })
            .ToList();
    }

    public IEnumerable<Answer> GetAnswersWithQuestionAndSubtheme()
    {
        return _context.Answers
            .Include(a => a.Question)
            .ThenInclude(q => q.Subtheme)
            .ToList();
    }
}