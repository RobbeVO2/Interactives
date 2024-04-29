using IA.Domain.Question;

namespace IA.DAL.EF;

public class OptionRepository : IOptionRepository
{
    private readonly IaDbContext _context;
    
    public OptionRepository(IaDbContext context)
    {
        _context = context;
    }
    public IQueryable<Option> ReadAllOptions()
    {
        return _context.Options;
    }
    
    //
    public Option ReadOption(int id)
    {
        return _context.Options.Find(id);
    }

    public void CreateOption(Option option)
    {
        var dbOption = _context.Options.Add(option);
        _context.SaveChanges();
    }

    public void UpdateOption(Option option)
    {
        var existingOption = ReadOption(option.Id);

        if (existingOption == null)
        {
            return;
        }

        var entityProperties = typeof(Option).GetProperties();

        foreach (var prop in entityProperties)
        {
            if (prop.Name == "Id") continue;
            var updatedValue = prop.GetValue(option);

            prop.SetValue(existingOption, updatedValue);
        }
        //_context.SaveChanges(); zou vervangen moeten zijn door de UnitOfWork
    }

    public void DeleteOption(int id)
    {
        _context.Options.Remove(ReadOption(id));
    }
}