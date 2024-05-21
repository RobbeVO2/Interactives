using IA.Domain;

namespace IA.BL;

public interface INoteManager
{
    void AddNote(string text, DateTime createdOn, int questionId , int sessionId);
}