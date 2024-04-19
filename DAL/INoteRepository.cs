using IA.Domain;
using IA.Domain.Question;

namespace IA.DAL;

public interface INoteRepository
{
    Note CreateNote(Note note);
}