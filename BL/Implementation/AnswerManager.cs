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

    public void AddAnswer(Answer answer)
    {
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
    
    public void AddAnswerToQuestion(int questionId, string answerText)
    {
        _answerRepository.CreateAnswerToOpenQuestion(questionId, answerText);
    }

    public void AddAnswerToMultipleChoiceQuestion(int questionId, int answerId)
    {
        _answerRepository.CreateAnswerToMultipleChoiceQuestion(questionId, answerId);
    }
}