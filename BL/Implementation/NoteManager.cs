using System.ComponentModel.DataAnnotations;
using System.Text;
using IA.DAL;
using IA.Domain;
using IA.Domain.Question;

namespace IA.BL.Implementation;

public class NoteManager : INoteManager
{
    private readonly INoteRepository _nrepo;

    public NoteManager(INoteRepository nrepo)
    {
        _nrepo = nrepo;
    }

    public IEnumerable<Note> GetNotesOfSubtheme(int subthemeId)
    {
        return _nrepo.ReadNotesOfSubtheme(subthemeId);
    }

    public void AddNote(string text, DateTime createdOn, int questionId, int sessionId)
    {
        var note = new Note
        {
            Text = text,
            CreatedOn = createdOn,
            QuestionId = questionId
        };
        var errors = new List<ValidationResult>();
        var isValid = Validator.TryValidateObject(note, new ValidationContext(note), errors,
            validateAllProperties: true);
        if (!isValid)
        {
            var sb = new StringBuilder();
            foreach (var err in errors)
            {
                sb.Append("|" + err.ErrorMessage);
            }
            throw new ValidationException(sb.ToString());
        }
        _nrepo.CreateNote(note, sessionId);
    }
}