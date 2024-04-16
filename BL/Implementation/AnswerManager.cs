using IA.DAL;
using IA.Domain;
using IA.Domain.Question;

namespace IA.BL.Implementation;

public class AnswerManager : IAnswerManager
{
    private readonly IAnswerRepository _answerRepository;
    private readonly IQuestionRepository _questionRepository;

    public AnswerManager(IAnswerRepository  answerRepository, IQuestionRepository questionRepository)
    {
        _answerRepository = answerRepository;
        _questionRepository = questionRepository;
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
    
    public Answer AddAnswerToQuestion(int questionId, string answerText, string userId)
    {
        
       var question = _questionRepository.ReadQuestion(questionId);
       var  answer = new Answer()
       {
           Question = question,
           Content = answerText,
           UserId = userId
           
       };
       
       
       return _answerRepository.CreateAnswerToQuestion(answer);
    }
}