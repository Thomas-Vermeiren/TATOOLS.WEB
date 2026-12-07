using Microsoft.AspNetCore.Mvc;

namespace TATOOLS.Web.Controllers
{
    public class MaterialsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
