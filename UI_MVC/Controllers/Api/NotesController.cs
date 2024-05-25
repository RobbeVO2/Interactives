using System.ComponentModel.DataAnnotations;
using IA.BL;
using IA.DAL;
using IA.Domain;
using IA.Domain.Question;
using Microsoft.AspNetCore.Mvc;
using UI_MVC.Models.Dto;

namespace UI_MVC.Controllers.Api;

[ApiController]
[Route("/api/{controller}")]
public class NotesController : Controller
{
    private readonly INoteManager _noteManager;
    private readonly UnitOfWork _uow;
    public NotesController(INoteManager nmgr, UnitOfWork uow)
    {
        _noteManager = nmgr;
        _uow = uow;
    }
    
    [HttpPost("{questionId:int}")]
    public IActionResult AddNoteToQuestion(AddNoteDto note)
    {
        try
        {
            if (DateTime.TryParse(note.CreatedOn, out var creationDate))
            {
                _uow.StartTransaction();
                _noteManager.AddNote(note.Text, creationDate, note.QuestionId, note.SessionId);
                _uow.Commit();
            }
            _uow.StartTransaction();
            _noteManager.AddNote(note.Text, DateTime.Now, note.QuestionId, note.SessionId);
            _uow.Commit();
            return Json(new { success = true, message = "Note successfully added" });
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return BadRequest(new { success = false, message = "Failed to add note" + e.Message });
        }
    }
}