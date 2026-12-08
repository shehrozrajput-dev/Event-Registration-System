using Evebt_Registration_System.Data;
//using Evebt_Registration_System.Migrations;
using Evebt_Registration_System.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Concurrent;
using System.Net.WebSockets;

namespace Evebt_Registration_System.Controllers
{
    public class EventController : Controller
    {
        private readonly ApplicationDbContext db;

        public EventController(ApplicationDbContext db)
        {
            this.db = db;
        }


        [HttpGet]
        public IActionResult AddEvent()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AddEvent(IFormFile imageFile, UserEvents events)
        {
            if (imageFile != null && imageFile.Length > 0)
            {
                string extension = Path.GetExtension(imageFile.FileName).ToLower();

                string[] allowedExtension = { ".jpeg", ".jpg", ".png", ".jfif" };

                if(!allowedExtension.Contains(extension))
                {
                    return Content("only JPG, JPEG, PNG, JFIF images are allowed");
                }

                if(imageFile.Length > 5 * 1024 * 1024)
                {
                    return Content("Images size must be less then 5 MB");
                }

                string fileName = Guid.NewGuid().ToString() + extension; 

                string folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "EventImage");

                if(!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }


                string filePath = Path.Combine(folderPath, fileName);


                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    imageFile.CopyTo(stream);
                }

                events.eventImage = "/uploads/EventImage/" + fileName;
            }

                db.UserEvents.Add(events);

                db.SaveChanges();

                return Content("Event Added Successfully !");

        }


        public IActionResult ShowEvents()
        {
            var events = db.UserEvents.ToList();

            var imagePath = events.Select(e => e.eventImage).ToList();
            
            return View(events);
        }


        [HttpGet]
        public async Task<IActionResult> ViewEventDetail(int id)
        {
            var events = await db.UserEvents.FirstOrDefaultAsync(x => x.Id == id);

            if(events == null)
            {
                return NotFound();
            }

            return View(events);
        }



        [HttpGet]
        //[Authorize(Roles ="Admin")]
        public async Task<IActionResult> UpdateEvent(int id)
        {
            var events = await db.UserEvents.FindAsync(id);

            if(events == null)
            {
                return NotFound();
            }

            return View(events);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        //[Authorize(Roles ="Admin")]
        public async Task<IActionResult> UpdateEvent(UserEvents userEvents, IFormFile? imageFile, int id)
        {
            if(id != userEvents.Id)
            {
                return BadRequest();
            }

            var existingevents = await db.UserEvents.FindAsync(id);

            if(existingevents == null)
            {
                return BadRequest();
            }

            if (imageFile != null && imageFile.Length > 0)
            {
                string[] allowedExtension = { ".jpg", ".jpeg", ".png", ".webp" };

                string extension = Path.GetExtension(imageFile.FileName).ToLowerInvariant();

                if (!allowedExtension.Contains(extension))
                {
                    ModelState.AddModelError("imageFile", "Sirf JPG, JPEG, PNG ya WEBP images allowed hain.");
                    return BadRequest(ModelState);
                }

                if (imageFile.Length > 5 * 1024 * 1024)
                {
                    ModelState.AddModelError("imageFile", "Image Size Must Be Less then 5 Mb");
                    return BadRequest(ModelState);
                }

                // Delete old image
                if (!string.IsNullOrEmpty(existingevents.eventImage))
                {
                    string oldImagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", existingevents.eventImage.TrimStart('/'));

                    if (System.IO.File.Exists(oldImagePath))
                    {
                        System.IO.File.Delete(oldImagePath);
                    }
                }


                // Create unique filename
                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);

                string folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "EventImage");


                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                string filePath = Path.Combine(folderPath, fileName);

                // Save new image
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await imageFile.CopyToAsync(stream);
                }

                // Save image path
                userEvents.eventImage = "/uploads/EventImage/" + fileName;

            }

                existingevents.Title = userEvents.Title;
                existingevents.Description = userEvents.Description;
                existingevents.Location = userEvents.Location;
                existingevents.StartTime = userEvents.StartTime;
                existingevents.EndTime = userEvents.EndTime;
                existingevents.EventDate = userEvents.EventDate;
                existingevents.CreatedAt = userEvents.CreatedAt;
                existingevents.IsActive = userEvents.IsActive;
                
                await db.SaveChangesAsync();

                return Content("Record Updated Successfully....");
          
        }

        [HttpGet]
        public IActionResult DeleteEvent(int id)
        {
            var events = db.UserEvents.Find(id);


            return View(events);
        }

        [HttpPost]
        [ActionName("DeleteEvent")]
        public IActionResult DeleteEventPage(int id)
        {
            var events = db.UserEvents.Find(id);
            
            if(events == null)
            {
                return NotFound();
            }

            db.UserEvents.Remove(events);

            db.SaveChanges();

            return Content("Event Deleted Successfully...");
        }


        public async Task<IActionResult> Index()
        {
            return View();
        }
    }
}
