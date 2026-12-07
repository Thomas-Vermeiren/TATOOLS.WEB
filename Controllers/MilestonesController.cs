using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;
using TATOOLS.Web.Data;
using TATOOLS.Web.Models;

namespace TATOOLS.Web.Controllers;

[Authorize]
public class MilestonesController : Controller
{
    private readonly AppDbContext _db;

    public MilestonesController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> Create(int projectId)
    {
        var project = await _db.Projects
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == projectId);

        if (project == null)
            return NotFound();

        ViewBag.ProjectName = project.Name;

        return View(new ProjectMilestone
        {
            ProjectId = projectId,
            PlannedDate = project.StartDate
                ?? DateOnly.FromDateTime(DateTime.Today)
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("ProjectId,Name,PlannedDate,Color,Category")]
        ProjectMilestone milestone)
    {
        if (!Regex.IsMatch(
                milestone.Color ?? "",
                "^#[0-9a-fA-F]{6}$"))
        {
            ModelState.AddModelError(
                nameof(milestone.Color),
                "Ongeldige kleurcode.");
        }

        var project = await _db.Projects
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == milestone.ProjectId);

        if (project == null)
            return NotFound();

        if (project.StartDate.HasValue &&
            milestone.PlannedDate < project.StartDate.Value)
        {
            ModelState.AddModelError(
                nameof(milestone.PlannedDate),
                "De milestone ligt vóór de projectstart.");
        }

        if (project.FinishDate.HasValue &&
            milestone.PlannedDate > project.FinishDate.Value)
        {
            ModelState.AddModelError(
                nameof(milestone.PlannedDate),
                "De milestone ligt na de projecteinddatum.");
        }

        if (!ModelState.IsValid)
        {
            ViewBag.ProjectName = project.Name;
            return View(milestone);
        }

        _db.ProjectMilestones.Add(milestone);
        await _db.SaveChangesAsync();

        return RedirectToAction(
            "Edit",
            "Projects",
            new { id = milestone.ProjectId });
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var milestone = await _db.ProjectMilestones
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == id);

        if (milestone == null)
            return NotFound();

        return View(milestone);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ProjectMilestone input)
    {
        if (id != input.Id)
            return BadRequest();

        if (!ModelState.IsValid)
            return View(input);

        var milestone = await _db.ProjectMilestones.FindAsync(id);

        if (milestone == null)
            return NotFound();

        // Alleen toegestane velden aanpassen
        milestone.Name = input.Name;
        milestone.Description = input.Description;
        milestone.PlannedDate = input.PlannedDate;
        milestone.BaselineDate = input.BaselineDate;
        milestone.ActualDate = input.ActualDate;
        milestone.Category = input.Category;
        milestone.Color = input.Color;
        milestone.IsCompleted = input.IsCompleted;

        await _db.SaveChangesAsync();

        return RedirectToAction(
            "Edit",
            "Projects",
            new { id = milestone.ProjectId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var milestone = await _db.ProjectMilestones.FindAsync(id);

        if (milestone == null)
            return NotFound();

        int projectId = milestone.ProjectId;

        _db.ProjectMilestones.Remove(milestone);

        await _db.SaveChangesAsync();

        return RedirectToAction(
            "Edit",
            "Projects",
            new { id = projectId });
    }
}