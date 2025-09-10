using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MyMvcApp.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace MyMvcApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ILogger<HomeController> _logger;

        public HomeController(AppDbContext context, ILogger<HomeController> logger)
        {
            _context = context;
            _logger = logger;
        }

        #region Standard Actions & Browsing
        public IActionResult Index() => View();
        public IActionResult Privacy() => View();
        public IActionResult About() => View();
        public IActionResult AccessDenied() => View();

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error() => View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        
        public async Task<IActionResult> Browse()
        {
            var properties = await _context.Properties
                .Include(p => p.Seats.Where(s => s.IsAvailable)) // Only include available seats
                .ToListAsync();
            return View(properties);
        }

        public async Task<IActionResult> PropertyDetails(int id)
        {
            var property = await _context.Properties
                .Include(p => p.User) // Owner info
                .Include(p => p.Seats.Where(s => s.IsAvailable))
                .FirstOrDefaultAsync(p => p.Id == id);

            if (property == null) return NotFound();

            var wishlistedSeatIds = new List<int?>();
            bool isPropertyWishlisted = false;

            if (User.Identity?.IsAuthenticated == true)
            {
                var userId = GetCurrentUserId();
                if (userId.HasValue)
                {
                    // For "Bachelor" properties, get IDs of wishlisted seats
                    if (property.Category != "Family")
                    {
                        wishlistedSeatIds = await _context.WishlistItems
                            .Where(w => w.UserId == userId.Value && w.PropertyId == id && w.SeatId != null)
                            .Select(w => w.SeatId)
                            .ToListAsync();
                    }
                    
                    // --- FIX ---
                    // For "Family" properties, check if the *entire property* is wishlisted
                    else 
                    {
                        isPropertyWishlisted = await _context.WishlistItems
                            .AnyAsync(w => w.UserId == userId.Value && w.PropertyId == id && w.SeatId == null);
                    }
                }
            }

            ViewBag.WishlistedSeatIds = wishlistedSeatIds;
            ViewBag.IsPropertyWishlisted = isPropertyWishlisted;
            
            return View(property);
        }
        #endregion

        #region User Actions (Booking & Wishlist)
        [HttpPost]
        [Authorize(Roles = "User")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BookSeat(int seatId)
        {
            var seat = await _context.Seats.Include(s => s.Property).FirstOrDefaultAsync(s => s.Id == seatId);
            if (seat == null || !seat.IsAvailable)
            {
                TempData["ErrorMessage"] = "This seat is no longer available.";
                return RedirectToAction("Browse");
            }

            var userId = GetCurrentUserId();
            if(!userId.HasValue) return Unauthorized();

            // Prevent owner from booking their own seat
            if (seat.Property.OwnerId == userId.Value)
            {
                TempData["ErrorMessage"] = "You cannot book a seat in your own property.";
                return RedirectToAction("PropertyDetails", new { id = seat.PropertyId });
            }

            var booking = new Booking
            {
                UserId = userId.Value, 
                PropertyId = seat.PropertyId, 
                SeatId = seat.Id,
                BookingDate = DateTime.UtcNow, 
                Status = "Pending", 
                AmountPaid = seat.Price
            };
            seat.IsAvailable = false;

            _context.Bookings.Add(booking);
            _context.Seats.Update(seat);
            await _context.SaveChangesAsync();
            
            TempData["SuccessMessage"] = "Your booking request has been sent!";
            return RedirectToAction("PropertyDetails", new { id = seat.PropertyId });
        }

        [HttpPost]
        [Authorize(Roles = "User")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BookProperty(int propertyId)
        {
            var userId = GetCurrentUserId();
            if(!userId.HasValue) return Unauthorized();

            var property = await _context.Properties.FindAsync(propertyId);
            if (property == null || property.Category != "Family")
            {
                TempData["ErrorMessage"] = "This property cannot be booked at this time.";
                return RedirectToAction("Browse");
            }

            // --- IMPROVEMENT ---
            // Prevent a user from booking their own property
            if (property.OwnerId == userId.Value)
            {
                TempData["ErrorMessage"] = "You cannot book your own property.";
                return RedirectToAction("PropertyDetails", new { id = propertyId });
            }

            // --- IMPROVEMENT ---
            // Check if the property is already booked by anyone
            bool isAlreadyBooked = await _context.Bookings.AnyAsync(b => b.PropertyId == propertyId && b.SeatId == null);
            if (isAlreadyBooked)
            {
                TempData["ErrorMessage"] = "Sorry, this property has already been booked.";
                return RedirectToAction("PropertyDetails", new { id = propertyId });
            }

            var booking = new Booking
            {
                UserId = userId.Value, 
                PropertyId = property.Id, 
                SeatId = null, // Null SeatId indicates the entire property is booked
                BookingDate = DateTime.UtcNow, 
                Status = "Booked", 
                AmountPaid = property.Price
            };
            
            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();
            
            TempData["SuccessMessage"] = "Property booked successfully! The owner will contact you soon.";
            return RedirectToAction("PropertyDetails", new { id = property.Id });
        }

        // --- UNIFIED WISHLIST ACTION ---
        [HttpPost]
        [Authorize(Roles = "User")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleWishlist(int propertyId, int? seatId)
        {
            var userId = GetCurrentUserId();
            if (!userId.HasValue) return Unauthorized();

            // Find an existing wishlist item matching the criteria
            var wishlistItem = await _context.WishlistItems
                .FirstOrDefaultAsync(w => w.UserId == userId.Value && w.PropertyId == propertyId && w.SeatId == seatId);

            bool added;
            if (wishlistItem == null)
            {
                // Item does not exist, so add it
                _context.WishlistItems.Add(new WishlistItem { UserId = userId.Value, PropertyId = propertyId, SeatId = seatId });
                added = true;
            }
            else
            {
                // Item exists, so remove it
                _context.WishlistItems.Remove(wishlistItem);
                added = false;
            }

            await _context.SaveChangesAsync();
            return Json(new { success = true, added });
        }


        [HttpGet]
        [Authorize(Roles = "User")]
        public async Task<IActionResult> MyWishlist()
        {
            var userId = GetCurrentUserId();
            if(!userId.HasValue) return Unauthorized();

            var wishlistItems = await _context.WishlistItems
                .Where(w => w.UserId == userId.Value)
                .Include(w => w.Property) // Include property for both types of wishlist items
                .Include(w => w.Seat)
                .ThenInclude(s => s.Property)
                .ToListAsync();
                
            return View(wishlistItems);
        }
        #endregion

        private int? GetCurrentUserId()
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(userIdStr, out var userId) ? userId : null;
        }
    }
}
