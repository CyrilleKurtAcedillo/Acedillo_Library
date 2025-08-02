using Microsoft.AspNetCore.Mvc;

namespace Acedillo_Library.Controllers
{
    public class LibraryController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
