using System.ComponentModel.DataAnnotations;
using IA.BL;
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
    public NotesController(INoteManager nmgr)
    {
        _noteManager = nmgr;
    }
    
    [HttpPost("{questionId:int}")]
    public IActionResult AddNoteToQuestion(AddNoteDto note)
    {
        try
        {
            if (DateTime.TryParse(note.CreatedOn, out var creationDate))
            {
                _noteManager.AddNote(note.Text, creationDate, note.QuestionId, note.SessionId);
                return Json(new { success = true, message = "Note successfully added" });            
            }
            return BadRequest(new { success = false, message = "Failed to add note" });
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return BadRequest(new { success = false, message = "Failed to add note" + e.Message });
        }
    }
}