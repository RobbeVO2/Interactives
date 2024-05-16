using IA.Domain;

namespace IA.BL;

public interface ISuggestionManager
{
    Suggestion AddSuggestion(string text, DateTime? creationDate = null);
}