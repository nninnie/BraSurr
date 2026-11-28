using Microsoft.AspNetCore.Mvc;

namespace BraSurr.Controllers;

public class ErrorController : Controller
{
    // Visas när något går fel (/Error) eller när en sida saknas (/Error/404).
    [Route("Error/{statusCode?}")]
    public IActionResult Index(int? statusCode)
    {
        ViewData["StatusCode"] = statusCode ?? 500;
        return View();
    }
}
