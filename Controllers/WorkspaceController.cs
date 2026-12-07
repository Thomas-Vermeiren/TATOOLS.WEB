using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TATOOLS.Web.Data;

namespace TATOOLS.Web.Controllers;

[Authorize]
public class WorkspaceController : Controller
{
    private readonly AppDbContext _db;

    public WorkspaceController(AppDbContext db)
    {
        _db = db;
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Select(int workspaceId)
    {
        var exists = await _db.Workspaces
            .AnyAsync(w => w.Id == workspaceId && w.IsActive);

        if (!exists)
            return BadRequest("Ongeldige workspace.");

        HttpContext.Session.SetInt32("WorkspaceId", workspaceId);

        return RedirectToAction("Index", "Home");
    }
}