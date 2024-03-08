using IA.DAL;
using IA.Domain;

namespace IA.BL;

public class AnswerManager
{
    private readonly IRepository<Answer> _answerRepository;

    public AnswerManager(IRepository<Answer> answerRepository)
    {
        _answerRepository = answerRepository;
    }

    public IEnumerable<Answer> GetAll()
    {
        return _answerRepository.GetAll();
    }

    public Answer GetById(int id)
    {
        return _answerRepository.GetById(id);
    }

    public void Create(Answer answer)
    {
        _answerRepository.Add(answer);
    }

    public void Update(Answer answer)
    {
        _answerRepository.Update(answer);
    }

    public void Delete(int id)
    {
        _answerRepository.Delete(id);
    }
}