using IA.DAL;
using IA.Domain;

namespace IA.BL.Implementation;

public class SuggestionManager : ISuggestionManager
{
    private readonly ISuggestionRepository _repo;

    public SuggestionManager(ISuggestionRepository repo)
    {
        _repo = repo;
    }

    public Suggestion AddSuggestion(string text, DateTime? creationDate = null)
    {
        if (creationDate == null)
        {
            creationDate = DateTime.Now;
        }
        var suggestion = new Suggestion { Text = text, CreatedOn = (DateTime) creationDate};
        return _repo.CreateSuggestion(suggestion);
    }
}