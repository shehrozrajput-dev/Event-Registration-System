using Evebt_Registration_System.Data;
using Evebt_Registration_System.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Evebt_Registration_System.Controllers
{
    public class UserRegistrationController : Controller
    {

        private readonly ApplicationDbContext db;
        private readonly UserManager<ApplicationUser> userManager;


        public UserRegistrationController(UserManager<ApplicationUser> userManager,ApplicationDbContext db)
        {
            this.userManager = userManager;
            this.db = db;
        }

        [HttpGet]
        public async Task<IActionResult> AddUserRegistration()
        {

            ViewBag.UserEvents = db.UserEvents.Where(p => p.IsActive == true).ToList();

            return View();

        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddUserRegistration(int eventId)
        {
            if (eventId <= 0)
            {
                TempData["Error"] = "Please select a valid event.";
                return RedirectToAction("AddUserRegistration");
            }

            // 1. Check user login
            if (!User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Login", "Account");
            }


            // 2. Get logged-in user
            var currentUser = await userManager.GetUserAsync(User);

            if(currentUser == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // 3. Find selected event

            var selectedEvents = await db.UserEvents.FirstOrDefaultAsync(p => p.Id == eventId);

            if (selectedEvents == null)
            {
                TempData["Error"] = "Event not found.";
                return RedirectToAction("Index", "Home");
            }

            // 5. Check event date
            if (!selectedEvents.IsActive)
            {
                TempData["Error"] = "This Event Has Already Pass.";
                return RedirectToAction("AddUserRegistration");
            }

            if(selectedEvents.AvailableSeats <= 0)
            {
                TempData["Error"] = "No Seats Available";
                return RedirectToAction("AddUserRegistration");
            }

            var existingRegistration = await db.UserRegistrations.AnyAsync(r => r.EventId == eventId && r.UserId == currentUser.Id && r.Status == "Confirmed");

            if (existingRegistration)
            {
                TempData["Error"] = "You are already registered for this event.";
                return RedirectToAction("AddUserRegistration");
            }



            // 8. Create registration
            var registration = new EventRegistration
            {
                EventId = eventId,
                UserId = currentUser.Id,
                RegistrationDate = DateTime.Now,
                Status = "Confirmed"
            };

            selectedEvents.AvailableSeats--;

            db.UserRegistrations.Add(registration);

            await db.SaveChangesAsync();
                        
            TempData["Success"] = "You have successfully registered for this event!";

            return RedirectToAction("Index", "Home");

        }


        [HttpGet]
        public async Task<IActionResult> MyRegistrations()
        {
            var logginUser = await userManager.GetUserAsync(User);

            if(logginUser == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var newUserId = logginUser.Id;


            var fetchingRecord = await db.UserRegistrations.Include(p => p.Event).Where(p => p.UserId == newUserId).ToListAsync();

                        
            return View(fetchingRecord);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CancelRegistration(int registrationId)
        {
            var currentLoginUser = await userManager.GetUserAsync(User);

            if(currentLoginUser == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var result = await db.UserRegistrations.FirstOrDefaultAsync(p => p.RegistrationId == registrationId && p.UserId == currentLoginUser.Id);


            if(result == null)
            {
                TempData["Error"] = "Registration not found or you are not authorized to cancel it.";

                return RedirectToAction("MyRegistrations");
            }

            if(result.Status == "Cancelled")
            {
                TempData["Error"] = "Registration is already Cancelled.";

                return RedirectToAction("MyRegistrations");
            }

            if (result.Status == "Confirmed")
            {
                result.Status = "Cancelled";


                var selectedEvent = await db.UserEvents.FirstOrDefaultAsync(p => p.Id == result.EventId);

                if (selectedEvent == null)
                {
                    TempData["Error"] = "Event is not Found";

                    return RedirectToAction("MyRegistrations");

                }

                selectedEvent.AvailableSeats++;

                await db.SaveChangesAsync();
            
                return RedirectToAction("MyRegistrations");

            }

            return RedirectToAction("MyRegistrations");
        }









        public IActionResult Index()
        {
            return View();
        }
    }
}
