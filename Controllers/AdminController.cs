using Microsoft.AspNetCore.Mvc;
using OnlineVehicleParkingSystem.Models;
using System.Linq;
using Microsoft.AspNetCore.Http;

namespace OnlineVehicleParkingSystem.Controllers
{
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;
        public AdminController(AppDbContext context) { _context = context; }

        private bool IsAdmin()
        {
            return HttpContext.Session.GetString("IsAdmin") == "True";
        }

        public IActionResult Slots()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            return View(_context.Slots.ToList());
        }

        public IActionResult AddSlot() {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            return View();
        }

        [HttpPost]
        public IActionResult AddSlot(string slotNumber)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            if (_context.Slots.Any(s => s.SlotNumber == slotNumber))
            {
                ModelState.AddModelError("", "Slot already exists.");
                return View();
            }
            var slot = new Slot { SlotNumber = slotNumber, IsAvailable = true };
            _context.Slots.Add(slot);
            _context.SaveChanges();
            return RedirectToAction("Slots");
        }

        public IActionResult Bookings()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            var bookings = _context.Bookings
                .Select(b => new { b.Id, b.BookedAt, b.User.Name, b.Slot.SlotNumber })
                .ToList();
            return View(bookings);
        }
    }
}
