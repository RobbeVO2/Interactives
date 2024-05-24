using System.Globalization;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;

namespace UI_MVC.Controllers.Api;

[ApiController]
[Route("api/[controller]")]
public class CookieController : ControllerBase
{
    [HttpPost("{language}")]
    public IActionResult UpdateLanguage(string language)
    {
        try
        {
            var requestCulture = new RequestCulture(language);
            var cookieValue = CookieRequestCultureProvider.MakeCookieValue(requestCulture);
            HttpContext.Response.Cookies.Append(CookieRequestCultureProvider.DefaultCookieName, cookieValue);
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }

        return Ok();
    }

    [HttpGet]
    public ActionResult<string> GetLanguage()
    {
        var language = HttpContext.Features.Get<IRequestCultureFeature>()?.RequestCulture.Culture.Name;
        return Ok(language);
    }
}