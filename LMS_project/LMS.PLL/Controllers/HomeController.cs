using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using LMS.PLL.Models;

namespace LMS.PLL.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        // Check if user is logged in
        var userId = HttpContext.Session.GetString("UserId");
        var userRole = HttpContext.Session.GetString("UserRole");

        if (!string.IsNullOrEmpty(userId) && !string.IsNullOrEmpty(userRole))
        {
            if (userRole == "Teacher")
                return RedirectToAction("Index", "TeacherDashboard");
            else
                return RedirectToAction("Index", "StudentDashboard");
        }

        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}