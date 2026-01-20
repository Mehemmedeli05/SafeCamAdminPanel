using Microsoft.AspNetCore.Mvc;
using SafeCamAdminPanel.Data;

namespace SafeCamAdminPanel.Controllers
{
    public class HomeController : Controller
    {
        private SafeDbContextcs _context { get; }
        public HomeController(SafeDbContextcs context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            return View(_context.Teams.Where(p=> !p.IsDeleted));
        }
    }
}
