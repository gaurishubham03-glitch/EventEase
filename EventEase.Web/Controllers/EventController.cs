using EventEase.Web.Data;
using EventEase.Web.Models;
using EventEase.Web.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using System.Runtime;

namespace EventEase.Web.Controllers
{
    public class EventController : Controller
    {
        private readonly ApplicationDbContext dbContext;
        public EventController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public ApplicationDbContext DbContext { get; }
        [HttpGet]
        public IActionResult Registeration()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Registeration(Registerforlogin reg)
        {
            var user = new Event
            {
                Nmae = reg.Nmae,
                Contact = reg.Contact,
                Email = reg.Email,
                Location = reg.Location,
                Password = reg.Password
            };
            await dbContext.Events.AddAsync(user);
            await dbContext.SaveChangesAsync();
            //return RedirectToAction("Index", "Home");

            return View();
        }
        [HttpGet]
        public IActionResult loginmethod()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> loginmethod(Logincredentials log)
        {
            var user = await dbContext.Events.FirstOrDefaultAsync(u => u.Email == log.Email && u.Password == log.Password);
            if (user != null)
            {
                return RedirectToAction("Index", "Home");
            }
            else
            {
                ViewBag.Message = "Invalid email or password";
                return View();
            }
        }
        [HttpGet]
        public IActionResult Resetpassword()

        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Resetpassword(Resetcredentials reset)
        {
            if (reset.NewPassword1 != reset.NewPassword2)
            {
                ViewBag.Message = "Passwords do not match";
                return View();
            }
            var user = await dbContext.Events.FirstOrDefaultAsync(u => u.Email == reset.Email);
            if (user != null)
            {
                user.Password = reset.NewPassword1;
                await dbContext.SaveChangesAsync();
                ViewBag.Message = "Password reset successful";
                return View();
            }
            else
            {
                ViewBag.Message = "Email not found";
                return View();
            }
        }
        [HttpGet]
        public IActionResult News()
        {
            return View();
        }
        [HttpGet]
        public IActionResult Contact()
        {
            return View();
        }
        [HttpGet]
        public IActionResult AddEvent()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> AddEvent(AddEventOutModel addEvent)
        {
            var newEvent = new AddEvent
            {
                EventType = addEvent.EventType,
                EventCategory = addEvent.EventCategory,
                EventName = addEvent.EventName,
                EventDescription = addEvent.EventDescription,
                EventVenue = addEvent.EventVenue,
                Eventime = addEvent.Eventime,
                OrganizerName = addEvent.OrganizerName,
                OrganizerAddress = addEvent.OrganizerAddress,
                OrganizerContact = addEvent.OrganizerContact,
                InsertDate = DateTime.Now
            };
            await dbContext.AddEvents.AddAsync(newEvent);
            await dbContext.SaveChangesAsync();
            return View();
        }
        [HttpGet]
        public IActionResult ShowEvent()
        {
            var events = dbContext.AddEvents.ToList();
            return View(events);
        }
        [HttpGet]
        public IActionResult BookEvent()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> BookEvent(BookEventOutModel bookEvent)
        {
            var booking = new BookEvent
            {
                VisitorName = bookEvent.VisitorName,
                VisitorContact = bookEvent.VisitorContact,
                VisitorEmail = bookEvent.VisitorEmail
               
            };
            await dbContext.VisitorList.AddAsync(booking);
            await dbContext.SaveChangesAsync();
            return View();
        }
        }
}
