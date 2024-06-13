using IA.BL;
using Microsoft.AspNetCore.Mvc;

namespace UI_MVC.Controllers;

public class DataController : Controller
{
    private readonly IAnswerManager _answerManager;
    private readonly IEmployeeManager _employeeManager;

    public DataController(IAnswerManager answerManager, IEmployeeManager employeeManager)
    {
        _answerManager = answerManager;
        _employeeManager = employeeManager;
    }

    public IActionResult DataAnalysis()
    {
        var company = _employeeManager.GetEmployeeByName(User.Identity?.Name)?.Company;
        var companyData = _answerManager.GetAnswersWithQuestionAndSubthemeOfCompany(company).ToList();
        //var data = _answerManager.GetAnswersWithQuestionAndSubtheme().ToList();
        return View(companyData);
    }
}