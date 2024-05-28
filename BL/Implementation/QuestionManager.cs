using IA.DAL;
using IA.Domain;
using IA.Domain.Question;

namespace IA.BL.Implementation;

public class QuestionManager : IQuestionManager
{
    private readonly IAnswerRepository _answerRepository;
    private readonly IQuestionRepository _questionRepository;

    public QuestionManager(IQuestionRepository questionRepository, IAnswerRepository answerRepository)
    {
        _questionRepository = questionRepository;
        _answerRepository = answerRepository;
    }


    public Question GetQuestionWithSubThemeAndFlowAndSession(int id)
    {
        return _questionRepository.ReadQuestionWithSubThemeAndFlowAndSession(id);
    }


    public Question LinkImageToQuestion(string fileName, int questionId)
    {
        return _questionRepository.LinkImageToQuestion(fileName, questionId);
    }


    public Question GetQuestion(int id)
    {
        return _questionRepository.ReadQuestion(id);
    }

    public IEnumerable<Question> GetAllQuestions()
    {
        return _questionRepository.ReadAllQuestions();
    }


    public Question AddQuestion(Question question, Subtheme subtheme)
    {
        var maxOrder = _questionRepository.GetMaxQuestionOrderPlacement() ?? 0;

        var q = new Question
        {
            Content = question.Content,
            QuestionOrderPlacement = maxOrder + 1,
            Option = question.Option,
            Type = question.Type,
            Subtheme = subtheme
        };

        return _questionRepository.CreateQuestion(q);
    }


    public void DeleteQuestion(int id)
    {
        _questionRepository.DeleteQuestion(id);
    }

    public Task<Question> GetNextQuestion()
    {
        var allQuestions = _questionRepository.ReadAllQuestions();

        var nextQuestion = allQuestions.SingleOrDefault(q => !q.IsAnswered);

        return Task.FromResult(nextQuestion);
    }
}