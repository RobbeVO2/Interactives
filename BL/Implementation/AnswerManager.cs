using IA.DAL;
using IA.Domain;
using IA.Domain.Question;

namespace IA.BL.Implementation;

public class AnswerManager : IAnswerManager
{
    private readonly IAnswerRepository _answerRepository;

    public AnswerManager(IAnswerRepository  answerRepository)
    {
        _answerRepository = answerRepository;
    }
    
    public Answer GetAnswer(int id)
    {
        return _answerRepository.ReadAnswer(id);
    }

    public IQueryable<Answer> GetAllAnswers()
    {
        return _answerRepository.ReadAllAnswers();
    }
    
    public void AddAnswer(string answerText)
    {
        var answer = new Answer { Content = answerText };
        _answerRepository.CreateAnswer(answer);
    }
    
    public void UpdateAnswer(Answer answer)
    {
        _answerRepository.UpdateAnswer(answer);
    }

    public void DeleteAnswer(int id)
    {
        _answerRepository.DeleteAnswer(id);
    }
    
    public Answer AddAnswerToQuestion(int questionId, string answerText)
    {
        var answer = new Answer
        {
            Content = answerText
        };
        return _answerRepository.CreateAnswerToOpenQuestion(questionId, answer);
    }
    
    //waarom doen we hier alleen maar answerId?
    public Answer AddAnswerToMultipleChoiceQuestion(int questionId, int answerId)
    {
        var answer = new Answer { Id = answerId };
        return _answerRepository.CreateAnswerToMultipleChoiceQuestion(questionId, answer);
    }
}