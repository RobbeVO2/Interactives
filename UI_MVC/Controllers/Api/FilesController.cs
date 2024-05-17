using Microsoft.AspNetCore.Mvc;
using UI_MVC.Services;

namespace UI_MVC.Controllers.Api;

[ApiController]
[Route("/api/files")]
public class FilesController : ControllerBase
{
    
    private readonly CloudStorageService _cloudStorageService;

    public FilesController(CloudStorageService cloudStorageService)
    {
        _cloudStorageService = cloudStorageService;
    }

    [HttpPost]
    public ActionResult UploadFile(IFormFile file)
    {
        using var memoryStream = new MemoryStream();
        file.CopyTo(memoryStream);
        var url = _cloudStorageService.UploadFileToBucket(memoryStream);
        return Ok(new { url });
    }

    
    
}