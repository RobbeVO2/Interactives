using IA.Domain;

namespace IA.DAL;

public interface INoteRepository
{
    Note CreateNote(Note note, int sessionId);
}