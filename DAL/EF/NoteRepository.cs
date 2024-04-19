using IA.Domain;
using IA.Domain.Question;

namespace IA.DAL.EF;

public class NoteRepository : INoteRepository
{
    private readonly IaDbContext _context;

    public NoteRepository(IaDbContext context)
    {
        _context = context;
    }

    public Note CreateNote(Note note)
    {
        var newNote = _context.Notes.Add(note).Entity;
        _context.SaveChanges();
        return newNote;
    }
}