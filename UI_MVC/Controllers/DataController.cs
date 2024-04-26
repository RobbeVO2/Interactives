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
        var data = _context.Answers.Include(a => a.Question).ToList();
        return View(data); // Dit gebruikt de View methode van de Controller klasse
    }
}
