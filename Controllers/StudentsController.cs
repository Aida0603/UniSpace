using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UniSpace.Data;
using UniSpace.Models;
using UniSpace.Services;
using UniSpace.ViewModels;

namespace UniSpace.Controllers;

[Authorize]
public sealed class StudentsController(ApplicationDbContext context, IProfileImageService images, ILogger<StudentsController> logger) : Controller
{
    private const int PageSize = 5;

    public async Task<IActionResult> Index(string? searchString, int pageNumber = 1)
    {
        var query = context.Students.AsNoTracking();
        searchString = string.IsNullOrWhiteSpace(searchString) ? null : searchString.Trim();
        if (searchString is not null)
            query = query.Where(s => s.FirstName.Contains(searchString) || s.LastName.Contains(searchString) || s.Specialty.Contains(searchString));

        pageNumber = Math.Max(pageNumber, 1);
        var totalCount = await query.CountAsync();
        var totalPages = (int)Math.Ceiling(totalCount / (double)PageSize);
        pageNumber = Math.Min(pageNumber, Math.Max(totalPages, 1));
        var students = await query.OrderBy(s => s.Id).Skip((pageNumber - 1) * PageSize).Take(PageSize).ToListAsync();

        return View(new StudentListViewModel
        {
            Students = students, SearchString = searchString, CurrentPage = pageNumber,
            PageSize = PageSize, TotalCount = totalCount, TotalPages = totalPages
        });
    }

    public async Task<IActionResult> Details(int id)
    {
        var student = await context.Students.AsNoTracking().FirstOrDefaultAsync(s => s.Id == id);
        return student is null ? NotFound() : View(student);
    }

    [Authorize(Roles = "Admin")]
    public IActionResult Create() => View(new CreateStudentViewModel());

    [HttpPost, Authorize(Roles = "Admin"), ValidateAntiForgeryToken]
    [RequestFormLimits(MultipartBodyLengthLimit = 3_145_728)]
    [RequestSizeLimit(3_145_728)]
    public async Task<IActionResult> Create(CreateStudentViewModel model, CancellationToken cancellationToken)
    {
        string? savedPath = null;
        if (ModelState.IsValid && model.ProfileImage is not null)
        {
            var result = await images.SaveAsync(model.ProfileImage, cancellationToken);
            if (!result.Succeeded) ModelState.AddModelError(nameof(model.ProfileImage), result.ErrorMessage!);
            else savedPath = result.RelativePath;
        }
        if (!ModelState.IsValid) return View(model);

        var student = new Student
        {
            FirstName = model.FirstName.Trim(), LastName = model.LastName.Trim(), Specialty = model.Specialty.Trim(),
            Course = model.Course, GroupName = model.GroupName?.Trim(), ProfileImagePath = savedPath
        };
        try
        {
            context.Add(student);
            await context.SaveChangesAsync(cancellationToken);
            TempData["Success"] = "Студент сәтті қосылды.";
            return RedirectToAction(nameof(Details), new { id = student.Id });
        }
        catch (Exception ex)
        {
            await images.DeleteAsync(savedPath, cancellationToken);
            logger.LogError(ex, "Студентті сақтау кезінде қате пайда болды.");
            ModelState.AddModelError(string.Empty, "Студентті сақтау мүмкін болмады. Қайталап көріңіз.");
            return View(model);
        }
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id)
    {
        var s = await context.Students.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (s is null) return NotFound();
        return View(new EditStudentViewModel
        {
            Id = s.Id, FirstName = s.FirstName, LastName = s.LastName, Specialty = s.Specialty,
            Course = s.Course, GroupName = s.GroupName, ExistingProfileImagePath = s.ProfileImagePath
        });
    }

    [HttpPost, Authorize(Roles = "Admin"), ValidateAntiForgeryToken]
    [RequestFormLimits(MultipartBodyLengthLimit = 3_145_728)]
    [RequestSizeLimit(3_145_728)]
    public async Task<IActionResult> Edit(int id, EditStudentViewModel model, CancellationToken cancellationToken)
    {
        if (id != model.Id) return BadRequest();
        var student = await context.Students.FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
        if (student is null) return NotFound();
        model.ExistingProfileImagePath = student.ProfileImagePath;

        string? newPath = null;
        if (ModelState.IsValid && model.ProfileImage is not null)
        {
            var result = await images.SaveAsync(model.ProfileImage, cancellationToken);
            if (!result.Succeeded) ModelState.AddModelError(nameof(model.ProfileImage), result.ErrorMessage!);
            else newPath = result.RelativePath;
        }
        if (!ModelState.IsValid) return View(model);

        var oldPath = student.ProfileImagePath;
        student.FirstName = model.FirstName.Trim();
        student.LastName = model.LastName.Trim();
        student.Specialty = model.Specialty.Trim();
        student.Course = model.Course;
        student.GroupName = model.GroupName?.Trim();
        if (newPath is not null) student.ProfileImagePath = newPath;

        try
        {
            await context.SaveChangesAsync(cancellationToken);
            if (newPath is not null) await images.DeleteAsync(oldPath, cancellationToken);
            TempData["Success"] = "Студент мәліметтері жаңартылды.";
            return RedirectToAction(nameof(Details), new { id });
        }
        catch (Exception ex)
        {
            await images.DeleteAsync(newPath, cancellationToken);
            logger.LogError(ex, "Студентті жаңарту кезінде қате пайда болды.");
            ModelState.AddModelError(string.Empty, "Өзгерістерді сақтау мүмкін болмады. Қайталап көріңіз.");
            return View(model);
        }
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var student = await context.Students.AsNoTracking().FirstOrDefaultAsync(s => s.Id == id);
        return student is null ? NotFound() : View(student);
    }

    [HttpPost, ActionName("Delete"), Authorize(Roles = "Admin"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken cancellationToken)
    {
        var student = await context.Students.FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
        if (student is null) return NotFound();
        var imagePath = student.ProfileImagePath;
        context.Remove(student);
        await context.SaveChangesAsync(cancellationToken);
        await images.DeleteAsync(imagePath, cancellationToken);
        TempData["Success"] = "Студент жойылды.";
        return RedirectToAction(nameof(Index));
    }
}
