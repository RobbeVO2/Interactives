using IA.Domain;

namespace IA.DAL;

public interface ISuggestionRepository
{
    Suggestion CreateSuggestion(Suggestion suggestion);
}