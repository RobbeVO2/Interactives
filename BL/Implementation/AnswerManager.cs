using IA.DAL;
using IA.Domain;

namespace IA.BL.Implementation;

public class AnswerManager : IAnswerManager
{
    private readonly IRepository<Answer> _answerRepository;

    public AnswerManager(IRepository<Answer> answerRepository)
    {
        _answerRepository = answerRepository;
    }
    
    public Answer GetAnswer(int id)
    {
        return _answerRepository.ReadById(id);
    }

    public IQueryable<Answer> GetAllAnswers()
    {
        return _answerRepository.ReadAll();
    }

    public void AddAnswer(Answer answer)
    {
        _answerRepository.Create(answer);
    }

    public void UpdateAnswer(Answer answer)
    {
        _answerRepository.Update(answer);
    }

    public void DeleteAnswer(int id)
    {
        _answerRepository.Delete(id);
    }
}