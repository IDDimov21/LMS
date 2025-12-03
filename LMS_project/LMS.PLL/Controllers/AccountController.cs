using Microsoft.AspNetCore.Mvc;
using LMS.BLL.Services;
using LMS.PLL.ViewModels;
using LMS.Models;

namespace LMS.PLL.Controllers;

public class AccountController : Controller
{
    private readonly IAuthService _authService;

    public AccountController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        try
        {
            var user = await _authService.AuthenticateAsync(model.Email, model.Password);
            if (user == null)
            {
                ModelState.AddModelError("", "Invalid email or password.");
                return View(model);
            }

            // Set session
            HttpContext.Session.SetString("UserId", user.Id.ToString());
            HttpContext.Session.SetString("UserRole", user.Role.ToString());
            HttpContext.Session.SetString("UserName", user.Name);
            HttpContext.Session.SetString("UserProfilePicture", user.ProfilePicturePath ?? "");

            // Redirect based on role
            if (user.Role == UserRole.Teacher)
                return RedirectToAction("Index", "TeacherDashboard");
            else
                return RedirectToAction("Index", "StudentDashboard");
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", "An error occurred during login. Please try again.");
            return View(model);
        }
    }

    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        try
        {
            var user = await _authService.RegisterAsync(model.Name, model.Email, model.Password, model.Role);
            
            // Auto-login after registration
            HttpContext.Session.SetString("UserId", user.Id.ToString());
            HttpContext.Session.SetString("UserRole", user.Role.ToString());
            HttpContext.Session.SetString("UserName", user.Name);
            HttpContext.Session.SetString("UserProfilePicture", user.ProfilePicturePath ?? "");

            if (user.Role == UserRole.Teacher)
                return RedirectToAction("Index", "TeacherDashboard");
            else
                return RedirectToAction("Index", "StudentDashboard");
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError("", ex.Message);
            return View(model);
        }
    }

    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Login", "Account");
    }
}