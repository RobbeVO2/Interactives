using IA.DAL;
using IA.Domain;

namespace IA.BL.Implementation;

public class ForumManager : IForumManager
{
    private readonly IForumRepository _forumRepository;

    public ForumManager(IForumRepository forumRepository)
    {
        _forumRepository = forumRepository;
    }

    public ForumQuestion GetForumQuestion(int id)
    {
        return _forumRepository.ReadForumQuestion(id);
    }

    public ForumAnswer GetForumAnswer(int id)
    {
        return _forumRepository.ReadForumAnswer(id);
    }

    public ForumQuestion GetForumQuestionWithAnswers(int? id)
    {
        throw new NotImplementedException();
    }

    public IEnumerable<ForumQuestion> GetAllForumQuestionsWithAnswer()
    {
        return _forumRepository.ReadAllForumQuestionsWithAnswers();
    }

    public void AddForumQuestion(ForumQuestion forumQuestion)
    {
        _forumRepository.CreateForumQuestion(forumQuestion);
    }

    public void AddForumQuestion(string author, string questionTitle, string questionContent)
    {
        var newForumQuestion = new ForumQuestion
        {
            Author = author,
            Title = questionTitle,
            Content = questionContent,
            ForumAnswers = new List<ForumAnswer>(),
            CreatedAt = DateTime.Now,
            Likes = 0,
            Dislikes = 0
        };
        
        _forumRepository.CreateForumQuestion(newForumQuestion);
    }

    public void AddAnswerToQuestion(string author, string content, int forumQuestionId)
    {
        var forumQuestion = _forumRepository.ReadForumQuestion(forumQuestionId);
        var forumAnswer = new ForumAnswer
        {
            Content = content,
            Author = author,
            CreatedAt = DateTime.Now,
            Dislikes = 0,
            Likes = 0,
            ForumQuestion = forumQuestion,
            ForumQuestionId = forumQuestionId,
            ForumAnswers = new List<ForumAnswer>()
        };
        
        _forumRepository.CreateForumAnswer(forumAnswer);
    }

    public void AddAnswerToAnswer(string author, string content, int forumAnswerId)
    {
        var forumAnswer = _forumRepository.ReadForumAnswerWithAnswers(forumAnswerId);
        
        var newForumAnswer = new ForumAnswer
        {
            Author = author,
            Content = content,
            CreatedAt = DateTime.Now,
            Dislikes = 0,
            Likes = 0,
            ParentForumAnswer = forumAnswer
        };
        
        forumAnswer.ForumAnswers.Add(newForumAnswer);
        
        _forumRepository.CreateForumAnswer(newForumAnswer);
    }

    public void DeleteForumQuestion(int forumQuestionId)
    {
        _forumRepository.DeleteForumQuestion(forumQuestionId);
    }

    public void DeleteForumAnswer(int forumAnswerId)
    {
        _forumRepository.DeleteForumAnswer(forumAnswerId);
    }
}