using IA.BL;
using IA.DAL;
using Microsoft.AspNetCore.Mvc;
using UI_MVC.Services;
using System.IO;

namespace UI_MVC.Controllers.Api
{
    [ApiController]
    [Route("/api/files")]
    public class FilesController : ControllerBase
    {
        private readonly CloudStorageService _cloudStorageService;
        private readonly IQuestionManager _questionManager;
        private readonly IEmployeeManager _employeeManager;
        private readonly ICompanyManager _companyManager;
        private readonly IProjectManager _projectManager;
        private readonly IFlowManager _flowManager;
        private readonly ISubThemeManager _subThemeManager;
        private readonly UnitOfWork _uow;

        public FilesController(CloudStorageService cloudStorageService, IQuestionManager questionManager, UnitOfWork uow, IEmployeeManager employeeManager, ICompanyManager companyManager, IProjectManager projectManager, IFlowManager flowManager, ISubThemeManager subThemeManager)
        {
            _cloudStorageService = cloudStorageService;
            _questionManager = questionManager;
            _uow = uow;
            _employeeManager = employeeManager;
            _companyManager = companyManager;
            _projectManager = projectManager;
            _flowManager = flowManager;
            _subThemeManager = subThemeManager;
        }

        [HttpPost("upload/{objectName}")]
        public IActionResult UploadFile([FromForm] IFormFile file, string objectName)
        {
            var logoExists = GetFile(objectName);

            if (logoExists is FileContentResult)
            {
                DeleteFile(objectName);
            }
            
            using var memoryStream = new MemoryStream();
            file.CopyTo(memoryStream);
            var url = _cloudStorageService.UploadFileToBucket(memoryStream, objectName);
            return Ok(new { url });
        }

        [HttpPost("linkQuestion/{questionId:int}")]
        public IActionResult LinkImageToQuestion([FromBody] string fileName, int questionId)
        {
            _uow.StartTransaction();
            _questionManager.LinkImageToQuestion(fileName, questionId);
            _uow.Commit();

            if (_questionManager.GetQuestion(questionId).ImageName != fileName)
            {
                return NotFound();
            }

            return Ok();
        }
        
        [HttpPost("LinkProject/{projectId:int}")]
        public IActionResult LinkImageToProject([FromBody] string fileName, int projectId)
        {
            _uow.StartTransaction();
            _projectManager.LinkImageToProject(fileName, projectId);
            _uow.Commit();

            if (_projectManager.GetProject(projectId).ImageName != fileName)
            {
                return NotFound();
            }
            return Ok();
        }
        
        [HttpPost("LinkFlow/{flowId:int}")]
        public IActionResult LinkImageToFlow([FromBody] string fileName, int flowId)
        {
            _uow.StartTransaction();
            _flowManager.LinkImageToFlow(fileName, flowId);
            _uow.Commit();

            if (_flowManager.GetFlow(flowId).ImageName != fileName)
            {
                return NotFound();
            }

            return Ok();
        }
        
        [HttpPost("LinkSubTheme/{subthemeId:int}")]
        public IActionResult LinkImageToSubTheme([FromBody] string fileName, int subthemeId)
        {
            _uow.StartTransaction();
            _subThemeManager.LinkImageToSubTheme(fileName, subthemeId);
            _uow.Commit();

            if (_subThemeManager.GetSubTheme(subthemeId).ImageName != fileName)
            {
                return NotFound();
            }

            return Ok();
        }
        
        [HttpPost("linkLogo")]
        public IActionResult LinkLogoToCompany([FromBody] string fileName)
        {
            var company = _employeeManager.GetEmployeeByName(User.Identity?.Name)?.Company;

            if (company != null)
            {
                _uow.StartTransaction();
                _companyManager.LinkLogoToCompany(fileName, company.Id);
                _uow.Commit();

                if (_employeeManager.GetEmployeeByName(User.Identity?.Name)?.Company.LogoFileName != fileName)
                {
                    return NotFound();
                }

                return Ok();
            }
            return NotFound();
        }

        [HttpGet("{fileName}")]
        public IActionResult GetFile(string fileName)
        {
            var fileData = _cloudStorageService.GetFileFromBucket(fileName);
            if (fileData == null)
            {
                return NotFound();
            }
            var mimeType = _cloudStorageService.GetMimeType(fileName);
            return File(fileData, mimeType, fileName);
        }
        
        [HttpGet("question/{questionId:int}")]
        public IActionResult GetImageForQuestion(int questionId)
        {
            var question = _questionManager.GetQuestion(questionId);
            if (question == null || string.IsNullOrEmpty(question.ImageName))
            {
                return NotFound();
            }
            return Ok(new { fileName = question.ImageName });
        }
        
        [HttpDelete("delete/{fileName}")]
        public IActionResult DeleteFile(string fileName)
        {
            var result = _cloudStorageService.DeleteFileFromBucket(fileName);
            if (result)
            {
                return Ok();
            }
            return NotFound();
        }
    }
}