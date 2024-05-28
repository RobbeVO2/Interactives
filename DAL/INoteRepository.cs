using IA.Domain;

namespace IA.DAL;

public interface INoteRepository
{
    // ReSharper disable once UnusedMethodReturnValue.Global
    Note CreateNote(Note note, int sessionId);
    IEnumerable<Note> ReadNotesOfSubtheme(int subthemeId);
}