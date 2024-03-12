using IA.DAL;
using IA.Domain;
using IA.Domain.Question;

namespace IA.BL.Implementation;

public class QuestionManager : IQuestionManager
{
    private readonly IRepository<Question> _questionRepository;
    private readonly IRepository<Answer> _answerRepository;

    public QuestionManager(IRepository<Question> questionRepository, IRepository<Answer> answerRepository)
    {
        _questionRepository = questionRepository;
        _answerRepository = answerRepository;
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
            answer.Question = _questionRepository.ReadById(questionId);
            _answerRepository.Update(answer);
        }
    }

    public void SaveRangeQuestion(RangeQuestion rangeQuestion)
    {
        throw new NotImplementedException();
    }

    public Question GetQuestion(int id)
    {
        return _questionRepository.ReadById(id);
    }

    public IQueryable<Question> GetAllQuestions()
    {
        return _questionRepository.ReadAll();
    }

    public void AddQuestion(Question question)
    {
        _questionRepository.Create(question);
    }

    public void UpdateQuestion(Question question)
    {
        _questionRepository.Update(question);
    }

    public void DeleteQuestion(int id)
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
}