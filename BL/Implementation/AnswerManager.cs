using System.ComponentModel.DataAnnotations;
using System.Text;
using IA.DAL;
using IA.Domain;
using IA.Domain.Question;
using Microsoft.AspNetCore.Identity;

namespace IA.BL.Implementation;

public class AnswerManager : IAnswerManager
{
    private readonly IAnswerRepository _answerRepository;
    private readonly IQuestionRepository _questionRepository;
    private readonly IUserRepository _userRepository;

    public AnswerManager(IAnswerRepository  answerRepository, IQuestionRepository questionRepository, IUserRepository userRepository)
    {
        _answerRepository = answerRepository;
        _questionRepository = questionRepository;
        _userRepository = userRepository;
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
    
    public Answer AddAnswerToQuestion(int questionId, string answerText, IdentityUser user)
    {
       var question = _questionRepository.ReadQuestion(questionId);
       var  answer = new Answer
       {
           Question = question,
           Content = answerText,
           User = user
       };
       var errors = new List<ValidationResult>();
       var isValid = Validator.TryValidateObject(answer, new ValidationContext(answer), errors,
           validateAllProperties: true);
       if (!isValid)
       {
           var sb = new StringBuilder();
           foreach (var err in errors)
           {
               sb.Append("|" + err.ErrorMessage);
           }
           throw new ValidationException(sb.ToString());
       }
       return _answerRepository.CreateAnswerToQuestion(answer);
    }
}