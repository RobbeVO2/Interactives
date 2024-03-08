using IA.DAL;
using IA.Domain;

namespace IA.BL;

public class QuestionManager : IManager<Question>
{
    private readonly IRepository<Question> _questionRepository;

    public QuestionManager(IRepository<Question> questionRepository)
    {
        _questionRepository = questionRepository;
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
}