using IA.Domain;

namespace IA.BL;

public interface INoteManager
{
    IEnumerable<Note> GetNotesOfSubtheme(int subthemeId);
    void AddNote(string text, DateTime createdOn, int questionId , int sessionId);
}