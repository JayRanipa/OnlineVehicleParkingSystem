using Microsoft.AspNetCore.Mvc;
using OnlineVehicleParkingSystem.Models;
using System.Linq;
using Microsoft.AspNetCore.Http;
using System;

namespace OnlineVehicleParkingSystem.Controllers
{
    public class BookingController : Controller
    {
        private readonly AppDbContext _context;
        public BookingController(AppDbContext context) { _context = context; }

        private int? GetUserId()
        {
            return HttpContext.Session.GetInt32("UserId");
        }

        public IActionResult Available()
        {
            var slots = _context.Slots.Where(s => s.IsAvailable).ToList();
            return View(slots);
        }

        [HttpPost]
        public IActionResult Book(int slotId)
        {
            var userId = GetUserId();
            if (userId == null)
                return RedirectToAction("Login", "Account");
            var slot = _context.Slots.FirstOrDefault(s => s.Id == slotId && s.IsAvailable);
            if (slot == null)
            {
                ModelState.AddModelError("", "Slot not available.");
                return RedirectToAction("Available");
            }
            _context.Bookings.Add(new Booking {
                UserId = userId.Value, SlotId = slot.Id, BookedAt = DateTime.Now });
            slot.IsAvailable = false;
            _context.SaveChanges();
            return RedirectToAction("MyBookings");
        }

        public IActionResult MyBookings()
        {
            var userId = GetUserId();
            if (userId == null)
                return RedirectToAction("Login", "Account");
            var bookings = _context.Bookings
                .Where(b => b.UserId == userId.Value)
                .Select(b => new { b.Id, b.BookedAt, b.Slot.SlotNumber })
                .ToList();
            return View(bookings);
        }
    }
}
