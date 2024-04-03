using IA.DAL;
using IA.Domain.Question;
using IA.Domain;
using IA.Domain.Question;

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
        // Retrieve the question
        var question = _questionRepository.ReadQuestion(questionId);

        // Assuming you have an _answerRepository field of type IRepository<Answer>
        var answer = _answerRepository.ReadAnswer(answerId);

        if (question == null || answer == null) return;
        // Update the question to indicate that it has been answered
        question.IsAnswered = true;
        _questionRepository.UpdateQuestion(question);

        // Save the user's answer to the database
        answer.Question = _questionRepository.ReadQuestion(questionId);
        _answerRepository.UpdateAnswer(answer);
    }

    //lijkt me overbodig
    public void AddRangeQuestion(RangeQuestion rangeQuestion)
    {
        _questionRepository.CreateQuestions(rangeQuestion);
    }

    public Question GetQuestionWithSubthemeAndFlow(int id)
    {
        return _questionRepository.ReadQuestionWithSubThemeAndFlow(id);
    }

    //waarom hier? wat is het nut? En naamgeving is verwarrend
    public void SaveMultipleChoice(Answer answer)
    {
        _answerRepository.CreateAnswer(answer);
    }

    public Question GetQuestion(int id)
    {
        return _questionRepository.ReadQuestion(id);
    }

    public IQueryable<Question> GetAllQuestions()
    {
        return _questionRepository.ReadAllQuestions();
    }

    public void AddQuestion(Question question)
    {
        _questionRepository.CreateQuestions(question);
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
        // Retrieve all questions
        var allQuestions = _questionRepository.ReadAllQuestions();

        // Find the first question that hasn't been answered yet
        var nextQuestion = allQuestions.FirstOrDefault(q => !q.IsAnswered);

        return Task.FromResult(nextQuestion);
    }
}