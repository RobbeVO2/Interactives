using IA.BL;
using Microsoft.AspNetCore.Mvc;
using UI_MVC.Models;

namespace UI_MVC.Controllers;

[Route("/{controller}")]
public class NoteController : Controller
{
    private readonly INoteManager _noteManager;
    private readonly ISubThemeManager _subThemeManager;

    public NoteController(INoteManager noteManager, ISubThemeManager subThemeManager)
    {
        _noteManager = noteManager;
        _subThemeManager = subThemeManager;
    }

    [HttpGet("{subthemeId:int}")]
    public IActionResult NotesOfSubtheme(int subthemeId)
    {
        var questions = _subThemeManager.GetSubThemeWithQuestions(subthemeId)?.Questions;
        var notes = _noteManager.GetNotesOfSubtheme(subthemeId);
        
        var noteViewModels = new List<NoteViewModel>();

        foreach (var note in notes)
        {
            foreach (var question in questions)
            {
                if (note.QuestionId == question.Id)
                {
                    noteViewModels.Add(new NoteViewModel
                    {
                        Text = note.Text,
                        CreatedOn = note.CreatedOn,
                        Question = question.Content
                    });
                    break;
                }
            }
        }
        
        return View(noteViewModels);
    }
}