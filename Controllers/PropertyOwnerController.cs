using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyMvcApp.Models;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace MyMvcApp.Controllers
{
    [Authorize(Roles = "Owner")]
    public class PropertyOwnerController : Controller
    {
        private readonly AppDbContext _context;

        public PropertyOwnerController(AppDbContext context)
        {
            _context = context;
        }

        #region Dashboard & Property Management
        public async Task<IActionResult> Index()
        {
            var ownerId = GetCurrentOwnerId();
            var ownerProperties = _context.Properties.Where(p => p.OwnerId == ownerId);
            var ownerSeats = _context.Seats.Where(s => ownerProperties.Any(p => p.Id == s.PropertyId));
            var ownerBookings = _context.Bookings.Where(b => ownerProperties.Any(p => p.Id == b.PropertyId));

            ViewBag.TotalProperties = await ownerProperties.CountAsync();
            ViewBag.TotalSeats = await ownerSeats.CountAsync();
            ViewBag.AvailableSeats = await ownerSeats.CountAsync(s => s.IsAvailable);
            ViewBag.TotalBookings = await ownerBookings.CountAsync();
            ViewBag.TotalEarnings = await ownerBookings.Where(b => b.Status == "Confirmed").SumAsync(b => b.AmountPaid);
            ViewBag.RecentBookings = await ownerBookings.Include(b => b.User).Include(b => b.Property).OrderByDescending(b => b.BookingDate).Take(5).ToListAsync();

            var bookingsPerProperty = await ownerBookings.Include(b => b.Property).GroupBy(b => b.Property.Name).Select(g => new { PropertyName = g.Key, Count = g.Count() }).ToListAsync();
            ViewBag.ChartLabels = bookingsPerProperty.Select(p => p.PropertyName).ToList();
            ViewBag.ChartData = bookingsPerProperty.Select(p => p.Count).ToList();

            return View();
        }

        [HttpGet]
        public async Task<IActionResult> MyProperties()
        {
            var ownerId = GetCurrentOwnerId();
            var properties = await _context.Properties.Where(p => p.OwnerId == ownerId).ToListAsync();
            return View(properties);
        }

        [HttpGet]
        public async Task<IActionResult> AddOrEditProperty(int id = 0)
        {
            if (id == 0) return PartialView("_PropertyFormPartial", new Property());
            
            var ownerId = GetCurrentOwnerId();
            var property = await _context.Properties.FirstOrDefaultAsync(p => p.Id == id && p.OwnerId == ownerId);
            if (property == null) return NotFound();

            return PartialView("_PropertyFormPartial", property);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddOrEditProperty(int id, [Bind("Id,Name,Location,Description,Price,ImageUrl,Category,Latitude,Longitude")] Property property)
        {
            var ownerId = GetCurrentOwnerId();
            if (id != 0)
            {
                var existingProp = await _context.Properties.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id && p.OwnerId == ownerId);
                if (existingProp == null) return Unauthorized();
            }

            ModelState.Remove("OwnerId");
            ModelState.Remove("Seats");
            ModelState.Remove("Bookings");
            ModelState.Remove("User");

            if (ModelState.IsValid)
            {
                property.OwnerId = ownerId;
                if (id == 0) _context.Add(property);
                else _context.Update(property);
                
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = id == 0 ? "Property added successfully!" : "Property updated successfully!";
                return Json(new { success = true });
            }
            return PartialView("_PropertyFormPartial", property);
        }
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteProperty(int id)
        {
            var ownerId = GetCurrentOwnerId();
            var property = await _context.Properties.FirstOrDefaultAsync(p => p.Id == id && p.OwnerId == ownerId);
            if (property != null)
            {
                // Also remove associated seats to prevent orphaned data
                var seats = _context.Seats.Where(s => s.PropertyId == id);
                _context.Seats.RemoveRange(seats);
                
                _context.Properties.Remove(property);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Property and all its seats deleted successfully.";
            }
            return RedirectToAction(nameof(MyProperties));
        }
        #endregion

        #region Seat Management CRUD
        // --- THIS ACTION HANDLES THE SIDEBAR LINK ---
        [HttpGet]
        public async Task<IActionResult> ManageAllSeats()
        {
            var ownerId = GetCurrentOwnerId();
            var seats = await _context.Seats
                .Include(s => s.Property)
                .Where(s => s.Property.OwnerId == ownerId)
                .OrderBy(s => s.Property.Name).ThenBy(s => s.SeatNumber)
                .ToListAsync();
            return View("OwnerAllSeats", seats); 
        }

        // --- THIS ACTION HANDLES THE BUTTON ON THE "MY PROPERTIES" PAGE ---
        [HttpGet]
        public async Task<IActionResult> ManageSeatsForProperty(int id)
        {
            var ownerId = GetCurrentOwnerId();
            var property = await _context.Properties
                .Include(p => p.Seats)
                .FirstOrDefaultAsync(p => p.Id == id && p.OwnerId == ownerId);
            
            if (property == null) return NotFound();

            if (property.Category == "Family")
            {
                TempData["ErrorMessage"] = "Seat management is not available for 'Family' type properties.";
                return RedirectToAction(nameof(MyProperties));
            }
            
            return View(property);
        }

        [HttpGet]
        public async Task<IActionResult> AddOrEditSeat(int propertyId, int seatId = 0)
        {
            var ownerId = GetCurrentOwnerId();
            var property = await _context.Properties.AsNoTracking().FirstOrDefaultAsync(p => p.Id == propertyId && p.OwnerId == ownerId);
            if (property == null) return Unauthorized();

            if (seatId == 0) return PartialView("_OwnerSeatFormPartial", new Seat { PropertyId = propertyId });

            var seat = await _context.Seats.FindAsync(seatId);
            if (seat == null || seat.PropertyId != propertyId) return NotFound();
            return PartialView("_OwnerSeatFormPartial", seat);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddOrEditSeat([Bind("Id,SeatNumber,Price,Description,IsAvailable,PropertyId")] Seat seat)
        {
            var ownerId = GetCurrentOwnerId();
            var property = await _context.Properties.AsNoTracking().FirstOrDefaultAsync(p => p.Id == seat.PropertyId && p.OwnerId == ownerId);
            if (property == null) ModelState.AddModelError("PropertyId", "You do not have permission to edit this property.");

            ModelState.Remove("Property");
            if (ModelState.IsValid)
            {
                if (seat.Id == 0) _context.Add(seat);
                else _context.Update(seat);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = seat.Id == 0 ? "Seat added successfully!" : "Seat updated successfully!";
                return Json(new { success = true });
            }
            return PartialView("_OwnerSeatFormPartial", seat);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteSeat(int id)
        {
            var ownerId = GetCurrentOwnerId();
            var seat = await _context.Seats.Include(s => s.Property).FirstOrDefaultAsync(s => s.Id == id && s.Property.OwnerId == ownerId);
            if (seat != null)
            {
                var propertyId = seat.PropertyId;
                _context.Seats.Remove(seat);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Seat deleted successfully.";
                return RedirectToAction("ManageSeatsForProperty", new { id = propertyId });
            }
            return NotFound();
        }
        #endregion
        
        #region Booking Management
        public async Task<IActionResult> ViewBookings()
        {
            var ownerId = GetCurrentOwnerId();
            var bookings = await _context.Bookings.Include(b => b.User).Include(b => b.Property).Include(b => b.Seat).Where(b => b.Property.OwnerId == ownerId).OrderByDescending(b => b.BookingDate).ToListAsync();
            return View(bookings);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeBookingStatus(int bookingId, string newStatus)
        {
            var ownerId = GetCurrentOwnerId();
            var booking = await _context.Bookings.Include(b => b.Property).FirstOrDefaultAsync(b => b.Id == bookingId && b.Property.OwnerId == ownerId);
            if (booking != null)
            {
                booking.Status = newStatus;
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Booking status updated to {newStatus}.";
            }
            return RedirectToAction("ViewBookings");
        }
        #endregion

        private int GetCurrentOwnerId()
        {
            var ownerIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (int.TryParse(ownerIdStr, out var ownerId))
            {
                return ownerId;
            }
            throw new UnauthorizedAccessException("User ID could not be determined from claims.");
        }
    }
}

