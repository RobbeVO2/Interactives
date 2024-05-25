using IA.Domain;
using Microsoft.EntityFrameworkCore;

namespace IA.DAL.EF;

public class ForumRepository : IForumRepository
{
    private readonly IaDbContext _context;

    public ForumRepository(IaDbContext context)
    {
        _context = context;
    }

    public ForumQuestion ReadForumQuestion(int id)
    {
        return _context.ForumQuestions.Find(id);
    }

    public ForumAnswer ReadForumAnswer(int id)
    {
        return _context.ForumAnswers.Find(id);
    }

    public ForumAnswer ReadForumAnswerWithAnswers(int id)
    {
        return _context.ForumAnswers
            .Include(fa => fa.ForumAnswers)
            .FirstOrDefault(fa => fa.Id == id);
    }

    public IEnumerable<ForumQuestion> ReadAllForumQuestionsWithAnswers()
    {
        return _context.ForumQuestions
            .Include(fq => fq.ForumAnswers)
            .ThenInclude(fa => fa.ForumAnswers)
            .ToList();
    }

    public void CreateForumQuestion(ForumQuestion forumQuestion)
    {   
        _context.ForumQuestions.Add(forumQuestion);
    }

    public void CreateForumAnswer(ForumAnswer forumAnswer)
    {
        _context.ForumAnswers.Add(forumAnswer);
    }

    public void DeleteForumQuestion(int forumQuestionId)
    {
        var forumQuestion = _context.ForumQuestions
            .Include(fq => fq.ForumAnswers)
            .FirstOrDefault(q => q.Id == forumQuestionId);

        if (forumQuestion != null)
        {
            _context.ForumQuestions.Remove(forumQuestion);
        }
    }

    public void DeleteForumAnswer(int forumAnswerId)
    {
        var forumAnswer = _context.ForumAnswers
            .Include(fa => fa.ForumAnswers)
            .FirstOrDefault(a => a.Id == forumAnswerId);

        if (forumAnswer != null)
        {
            _context.ForumAnswers.Remove(forumAnswer);
        }
    }
}