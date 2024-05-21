using System.ComponentModel.DataAnnotations;
using System.Text;
using IA.DAL;
using IA.Domain;
using IA.Domain.Question;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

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

    public  IEnumerable<Answer> GetAllAnswers()
    {
        return _answerRepository.ReadAllAnswers();
    }

    public Answer AddAnswer(Answer answer)
    {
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

        return _answerRepository.CreateAnswer(answer);

    }


    public Answer UpdateAnswer(Answer answer)
    {
      return   _answerRepository.UpdateAnswer(answer);
    }

    public void DeleteAnswer(int id)
    {
        _answerRepository.DeleteAnswer(id);
    }
    
    public Answer AddAnswerToQuestion(int questionId, string answerText, Participant user)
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

    public IEnumerable<AnswerSummary> GetAnswersSummary(int questionId)
    {
        return _answerRepository.ReadAnswersSummary(questionId);
    }

    public IEnumerable<FlowSummary> GetFlowUsage()
    {
        return _answerRepository.ReadFlowUsage();
    }

    public IEnumerable<SubthemeSummary> GetSubthemeUsage()
    {
        return _answerRepository.ReadSubthemeUsage();
    }

    public IEnumerable<Answer> GetAnswers()
    {
        return _answerRepository.ReadAllAnswers();
    }

    public IEnumerable<Answer> GetAnswersForExport()
    {
        return _answerRepository.ReadAnswersForExport();
    }

    public IEnumerable<Answer> GetAnswersWithQuestionAndSubtheme()
    {
        return _answerRepository.GetAnswersWithQuestionAndSubtheme();
    }
}