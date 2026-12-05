using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UniSpace.Data;
using UniSpace.Models;
using UniSpace.ViewModels;

namespace UniSpace.Controllers;

public sealed class HomeController(ApplicationDbContext context) : Controller
{
    [Authorize]
    public async Task<IActionResult> Index()
    {
        var studentCount = await context.Students.CountAsync();
        return View(new DashboardViewModel
        {
            StudentCount = studentCount,
            SpecialtyCount = await context.Students.Select(s => s.Specialty).Distinct().CountAsync(),
            WithAvatarCount = await context.Students.CountAsync(s => s.ProfileImagePath != null),
            RecentStudents = await context.Students.AsNoTracking().OrderByDescending(s => s.Id).Take(5).ToListAsync()
        });
    }

    [AllowAnonymous]
    public IActionResult Privacy() => View();

    [AllowAnonymous, ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() => View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}
