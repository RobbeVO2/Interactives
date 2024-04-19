using IA.Domain;
using IA.Domain.Question;

namespace IA.BL;

public interface INoteManager
{
    void AddNote(string text,/* string superVisorId,*/ DateTime createdOn, int questionId/*, Session session*/);
}