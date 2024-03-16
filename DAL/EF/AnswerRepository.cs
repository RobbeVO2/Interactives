using IA.Domain;
using IA.Domain.Question;

namespace IA.DAL.EF;

public class AnswerRepository : IAnswerRepository
{
    private readonly IaDbContext _context;
    
    public AnswerRepository(IaDbContext context)
    {
        _context = context;
    }
    public IQueryable<Answer> ReadAllAnswers()
    {
        throw new NotImplementedException();
    }

    public Answer ReadAnswer(int id)
    {
        throw new NotImplementedException();
    }

    public Answer CreateAnswer(Answer entity)
    {
        throw new NotImplementedException();
    }

    public void UpdateAnswer(Answer entity)
    {
        throw new NotImplementedException();
    }

    public void DeleteAnswer(int id)
    {
        throw new NotImplementedException();
    }
    
    public void CreateAnswerToOpenQuestion(int questionId, string answerText)
    {
        var question = _context.Questions.Find(questionId);
        
        _context.Answers.Add(new Answer()
        {
            Content = answerText,
            Question = question
        });
        
        _context.SaveChanges();
    }

    public void CreateAnswerToMultipleChoiceQuestion(int questionId, int answerId)
    {
        var question = _context.Questions.Find(questionId);
        _context.Answers.Add(new Answer()
        {
            Question = question,
            Id = answerId
        });
        _context.SaveChanges();
    }
}