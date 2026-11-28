using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;

namespace BraSurr.Controllers;

public class AdminController(IConfiguration configuration) : Controller
{
    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(string username, string password)
    {
        // Användarnamn och lösenord läses från inställningarna (user secrets), inte från koden.
        var adminUser = configuration["Admin:Username"];
        var adminPassword = configuration["Admin:Password"];

        var isValid = !string.IsNullOrEmpty(adminUser)
                      && !string.IsNullOrEmpty(adminPassword)
                      && username == adminUser
                      && password == adminPassword;

        if (!isValid)
        {
            ModelState.AddModelError("", "Fel användarnamn eller lösenord.");
            return View();
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.Name, username),
            new(ClaimTypes.Role, "Admin")
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));

        return RedirectToAction("Index", "Category");
    }

    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Index", "Category");
    }
}
