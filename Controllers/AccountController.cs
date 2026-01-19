using Microsoft.AspNetCore.Mvc;

namespace Simulationticket17.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
