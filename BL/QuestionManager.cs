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
        return _questionRepository.GetAll();
    }

    public Question GetById(int id)
    {
        return _questionRepository.GetById(id);
    }

    public Question Create(Question question)
    {
        return _questionRepository.Add(question);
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