using IA.DAL;
using IA.Domain.Question;
using IA.Domain;

namespace IA.BL.Implementation;

public class QuestionManager : IQuestionManager
{
    private readonly IQuestionRepository _questionRepository;
    private readonly IAnswerRepository _answerRepository;

    public QuestionManager(IQuestionRepository questionRepository, IAnswerRepository answerRepository)
    {
        _questionRepository = questionRepository;
        _answerRepository = answerRepository;
    }
    public void ProcessAnswer(int questionId, int answerId)
    {
        var question = _questionRepository.ReadQuestion(questionId);

        var answer = _answerRepository.ReadAnswer(answerId);

        if (question == null || answer == null) return;

        question.IsAnswered = true;
        _questionRepository.UpdateQuestion(question);

        answer.Question = _questionRepository.ReadQuestion(questionId);
        _answerRepository.UpdateAnswer(answer);
    }

    public void AddRangeQuestion(RangeQuestion rangeQuestion)
    {
        _questionRepository.CreateQuestions(rangeQuestion);
    }

    public Question GetQuestionWithSubThemeAndFlowAndSession(int id)
    {
        return _questionRepository.ReadQuestionWithSubThemeAndFlowAndSession(id);
    }

    public IEnumerable<Question> GetDataQuestions()
    {
        return _questionRepository.ReadDataQuestions();
    }

    public Question LinkImageToQuestion(string fileName, int questionId)
    {
        return _questionRepository.LinkImageToQuestion(fileName, questionId);
    }
    
    public IEnumerable<Question> GetQuestionsForData()
    {
        return _questionRepository.ReadQuestionsForData();
    }

    public Question GetQuestion(int id)
    {
        return _questionRepository.ReadQuestion(id);
    }

    public IEnumerable<Question> GetAllQuestions()
    {
        return _questionRepository.ReadAllQuestions();
    }

    public void AddQuestion(Question question)
    {
        _questionRepository.CreateQuestions(question);
    }

    public Question AddQuestion(Question question, Subtheme subtheme)
    {
        int maxOrder = _questionRepository.GetMaxQuestionOrderPlacement() ?? 0;
        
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

    public void UpdateQuestion(Question question)
    {
        _questionRepository.UpdateQuestion(question);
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