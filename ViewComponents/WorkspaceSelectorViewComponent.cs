using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TATOOLS.Web.Data;

namespace TATOOLS.Web.ViewComponents;

public class WorkspaceSelectorViewComponent : ViewComponent
{
    private readonly AppDbContext _db;

    public WorkspaceSelectorViewComponent(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var workspaces = await _db.Workspaces
            .AsNoTracking()
            .Where(w => w.IsActive)
            .OrderBy(w => w.Name)
            .ToListAsync();

        ViewBag.SelectedWorkspaceId =
            HttpContext.Session.GetInt32("WorkspaceId");

        return View("Index", workspaces);
    }
}