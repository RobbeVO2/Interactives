using IA.DAL.EF;
using IA.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace UI_MVC.Controllers;

public class DataController : Controller
{
    private readonly IaDbContext _context;

    public DataController(IaDbContext context)
    {
        _context = context;
    }

    public IActionResult DataAnalysis()
    {
        // Ensuring that the subtheme data is eagerly loaded with questions
        var data = _context.Answers
            .Include(a => a.Question)
            .ThenInclude(q => q.Subtheme) // Assuming Subtheme is a navigation property in Question
            .ToList();
        return View(data);
    }

}
