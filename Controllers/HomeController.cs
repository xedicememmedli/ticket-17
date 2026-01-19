using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Simulationticket17.DAL;
using Simulationticket17.Models;

namespace Simulationticket17.Controllers
{
    public class HomeController : Controller
    {
       private readonly AppDbContext _context;
        public HomeController(AppDbContext cxontext)
        {
            _context = cxontext;
        }
        public async Task<IActionResult> Index()
        {
           List<Worker>workers=await _context.Workers.Include(w=>w.Designation).ToListAsync(); 
            return View(workers);
        }

      
    }
}
