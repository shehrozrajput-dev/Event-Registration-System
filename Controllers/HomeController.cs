using Evebt_Registration_System.Data;
using Evebt_Registration_System.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace Evebt_Registration_System.Controllers
{
    public class HomeController : Controller
    {

        private readonly ApplicationDbContext db;

        public HomeController(ApplicationDbContext db)
        {
            this.db = db;
        }


        public async Task<IActionResult> Index(string searchName)
        {
            var fetchingEvent = db.UserEvents.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchName))
            {
                fetchingEvent = db.UserEvents.Where(p => p.Title.Contains(searchName));
            }


            if (fetchingEvent == null)
            {
                return Content("No Record Found..");
            }


            ViewBag.search = searchName;


            var events = await fetchingEvent.ToListAsync();

            return View(events);
        }


        public IActionResult Privacy()
        {
            return View();
        }


        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
