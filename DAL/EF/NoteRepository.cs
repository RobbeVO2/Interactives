using System.Collections;
using IA.Domain;
using IA.Domain.Question;
using Microsoft.EntityFrameworkCore;

namespace IA.DAL.EF;

public class NoteRepository : INoteRepository
{
    private readonly IaDbContext _context;

    public NoteRepository(IaDbContext context)
    {
        _context = context;
    }

    public Note CreateNote(Note note, int sessionId)
    {
        var session = _context.Sessions.Find(sessionId);
        note.Session = session;
        var noteExists = _context.Notes
            .Any(existingNote => existingNote.QuestionId == note.QuestionId && existingNote.Text == note.Text);

        if (!noteExists)
        {
            var newNote = _context.Notes.Add(note).Entity;
            _context.SaveChanges();
            return newNote;
        }

        return null;
    }

    public IEnumerable<Note> ReadNotesOfSubtheme(int subthemeId)
    {
        var subtheme = _context.Subthemes
            .Include(s => s.Questions)
            .SingleOrDefault(s => s.Id == subthemeId);

        if (subtheme != null)
        {
            var questionIds = subtheme.Questions.Select(q => q.Id).ToList();
            var notes = _context.Notes.Where(n => questionIds.Contains(n.QuestionId)).ToList();
            return notes;
        }

        return null;
    }
}