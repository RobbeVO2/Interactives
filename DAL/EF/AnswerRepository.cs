using IA.Domain;
using IA.Domain.Question;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace IA.DAL.EF;

public class AnswerRepository : IAnswerRepository
{
    private readonly IaDbContext _context;
    
    public AnswerRepository(IaDbContext context)
    {
        _context = context;
    }
    public IQueryable<Answer> ReadAllAnswers()
    {
        return _context.Answers;
    }

    public Answer ReadAnswer(int id)
    {
        return _context.Answers.Find(id);
    }

    public Answer CreateAnswer(Answer entity)
    {
        var dbAnswer = _context.Answers.Add(entity);
        return dbAnswer.Entity;
    }
    
    //zou het niet logisch zijn dat je ook het id van de entiteit meegeeft (ik weet dat je dat kan afleiden vanuit
    // de entiteit maar het is gwn voor clarity gewijs)
    public void UpdateAnswer(Answer entity)
    {
        var existingAnswer = ReadAnswer(entity.Id);

        if (existingAnswer == null)
        {
            return;
        }

        var entityProperties = typeof(Answer).GetProperties();

        foreach (var prop in entityProperties)
        {
            // Only update properties that are not the Id
            if (prop.Name == "Id") continue;
            // Get the value of the property from the updated object
            var updatedValue = prop.GetValue(entity);

            // Set the value of the corresponding property in the existing entity
            prop.SetValue(existingAnswer, updatedValue);
        }
        _context.SaveChanges();
    }

    public void DeleteAnswer(int id)
    {
        _context.Answers.Remove(ReadAnswer(id));
    }
    
    public Answer CreateAnswerToOpenQuestion(int questionId, Answer answer)
    {
        var question = _context.Questions.Find(questionId);

        answer.Question = question;

        answer = CreateAnswer(answer);

        _context.SaveChanges();

        return answer;
    }

    public Answer CreateAnswerToMultipleChoiceQuestion(int questionId, Answer answer)
    {
        var question = _context.Questions.Find(questionId);

        answer.Question = question;

        answer = CreateAnswer(answer);
        
        _context.SaveChanges();
        
        return answer;
    }
}