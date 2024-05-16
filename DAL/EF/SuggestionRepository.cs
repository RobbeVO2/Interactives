using IA.Domain;

namespace IA.DAL.EF;

public class SuggestionRepository : ISuggestionRepository
{
    private readonly IaDbContext _ctx;

    public SuggestionRepository(IaDbContext ctx)
    {
        _ctx = ctx;
    }

    public Suggestion CreateSuggestion(Suggestion suggestion)
    {
        return _ctx.Suggestions.Add(suggestion).Entity;
    }
}