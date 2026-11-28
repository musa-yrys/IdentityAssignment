using IdentityAssignment.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace IdentityAssignment.Controllers;

[Authorize]
public class StudentsController(UserManager<ApplicationUser> userManager) : Controller
{
    public async Task<IActionResult> Index()
    {
        var students = await userManager.GetUsersInRoleAsync("Student");
        var model = students
            .OrderBy(student => student.LastName)
            .ThenBy(student => student.FirstName)
            .Select(student => new StudentListItem
            {
                Id = student.Id,
                FirstName = student.FirstName,
                LastName = student.LastName,
                Email = student.Email ?? string.Empty
            });
        return View(model);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string id)
    {
        var student = await userManager.FindByIdAsync(id);
        if (student is null || !await userManager.IsInRoleAsync(student, "Student"))
        {
            return NotFound();
        }

        var result = await userManager.DeleteAsync(student);
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(
                "Студентті жою мүмкін болмады: " +
                string.Join("; ", result.Errors.Select(error => error.Description)));
        }

        TempData["StatusMessage"] = $"{student.FirstName} {student.LastName} жойылды.";
        return RedirectToAction(nameof(Index));
    }
}
