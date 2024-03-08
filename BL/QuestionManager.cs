using IA.DAL;
using IA.Domain;

namespace IA.BL;

public class QuestionManager : IManager<Question>
{
    private readonly IRepository<Question> _questionRepository;
    private readonly IRepository<Answer> _answerRepository;

    public QuestionManager(IRepository<Question> questionRepository, IRepository<Answer> answerRepository)
    {
        _questionRepository = questionRepository;
        _answerRepository = answerRepository;
    }

    public IEnumerable<Question> GetAll()
    {
        return _questionRepository.ReadAll();
    }

    public Question GetById(int id)
    {
        return _questionRepository.ReadById(id);
    }

    public Question Create(Question question)
    {
        return _questionRepository.Create(question);
    }

    public void Update(Question question)
    {
        _questionRepository.Update(question);
    }

    public void Delete(int id)
    {
        _questionRepository.Delete(id);
    }

    public Task<Question> GetNextQuestion()
    {
        // Retrieve all questions
        var allQuestions = _questionRepository.ReadAll();

        // Find the first question that hasn't been answered yet
        var nextQuestion = allQuestions.FirstOrDefault(q => !q.IsAnswered);

        return Task.FromResult(nextQuestion);
    }

    public void ProcessAnswer(int questionId, int answerId)
    {
        // Retrieve the question
        var question = _questionRepository.ReadById(questionId);

        // Assuming you have an _answerRepository field of type IRepository<Answer>
        var answer = _answerRepository.ReadById(answerId);

        if (question != null && answer != null)
        {
            // Update the question to indicate that it has been answered
            question.IsAnswered = true;
            _questionRepository.Update(question);

            // Save the user's answer to the database
            answer.QuestionId = questionId;
            _answerRepository.Update(answer);
        }
    }
}