using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TATOOLS.Web.Data;
using TATOOLS.Web.Models;

namespace TATOOLS.Web.Controllers;

//[Authorize]
[AllowAnonymous]
public class ProjectsController : Controller
{
    private readonly AppDbContext _db;

    public ProjectsController(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var projects = await _db.Projects
            .AsNoTracking()
            .Include(p => p.Milestones)
            .OrderBy(p => p.StartDate)
            .ThenBy(p => p.Name)
            .ToListAsync();

        var plannedProjects = projects
            .Where(p => p.StartDate.HasValue &&
                        p.FinishDate.HasValue &&
                        p.FinishDate >= p.StartDate)
            .ToList();

        var today = DateOnly.FromDateTime(DateTime.Today);

        DateOnly minDate = plannedProjects.Count > 0
            ? plannedProjects.Min(p => p.StartDate!.Value)
            : today;

        DateOnly maxDate = plannedProjects.Count > 0
            ? plannedProjects.Max(p => p.FinishDate!.Value)
            : today;

        // Begin van de eerste maand
        var timelineStart = new DateOnly(
            minDate.Year,
            minDate.Month,
            1);

        // Begin van de maand na de laatste projectdatum
        var timelineEnd = new DateOnly(
            maxDate.Year,
            maxDate.Month,
            1).AddMonths(1);

        int totalDays =
            timelineEnd.DayNumber - timelineStart.DayNumber;

        var model = new ProjectTimelineViewModel
        {
            Projects = projects,
            TimelineStart = timelineStart,
            TimelineEnd = timelineEnd
        };

        // Maanden op de tijdlijn berekenen
        for (var date = timelineStart;
             date < timelineEnd;
             date = date.AddMonths(1))
        {
            var nextMonth = date.AddMonths(1);

            int leftDays =
                date.DayNumber - timelineStart.DayNumber;

            int monthDays =
                nextMonth.DayNumber - date.DayNumber;

            model.Months.Add(new TimelineMonth
            {
                Label = date.ToString("MMM yyyy",
                    new System.Globalization.CultureInfo("nl-BE")),

                Left = leftDays * 100.0 / totalDays,

                Width = monthDays * 100.0 / totalDays
            });
        }

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var project = await _db.Projects
            .AsNoTracking()
            .Include(p => p.Milestones)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (project == null)
            return NotFound();

        return View(project);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
    int id,
    [Bind("Id,Name,Description,StartDate,FinishDate,IsActive")]
    Project input)
    {
        if (id != input.Id)
            return BadRequest();

        if (input.StartDate.HasValue &&
            input.FinishDate.HasValue &&
            input.FinishDate < input.StartDate)
        {
            ModelState.AddModelError(
                nameof(Project.FinishDate),
                "De einddatum mag niet vóór de startdatum liggen.");
        }

        if (!ModelState.IsValid)
            return View(input);

        var project = await _db.Projects.FindAsync(id);

        if (project == null)
            return NotFound();

        // Enkel toegestane velden wijzigen
        project.Name = input.Name;
        project.Description = input.Description;
        project.StartDate = input.StartDate;
        project.FinishDate = input.FinishDate;
        project.IsActive = input.IsActive;

        await _db.SaveChangesAsync();

        TempData["SuccessMessage"] =
            "Project succesvol bijgewerkt.";

        return RedirectToAction(nameof(Index));
    }


}