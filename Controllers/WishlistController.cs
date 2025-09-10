using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyMvcApp.Models;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

[Authorize(Roles = "User")]
public class WishlistController : Controller
{
    private readonly AppDbContext _context;

    public WishlistController(AppDbContext context)
    {
        _context = context;
    }

    // --- IMPROVED: This action now correctly loads all data needed by the view ---
    public async Task<IActionResult> Index()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

        var wishlistItems = await _context.WishlistItems
            .Where(w => w.UserId == userId)
            .Include(w => w.Property) // Eager load the property for ALL items
            .Include(w => w.Seat)
                .ThenInclude(s => s!.Property) // Eager load the seat AND its related property
            .OrderByDescending(w => w.Id)
            .ToListAsync();

        return View(wishlistItems);
    }

    // --- This action is no longer needed as it's handled by HomeController for the details page ---
    /*
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleWishlist(int propertyId, int? seatId)
    {
        // This logic now resides in HomeController.cs for AJAX calls from the PropertyDetails page.
    }
    */

    // --- FIX: Renamed parameter to 'id' to match the form's asp-route-id ---
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Remove(int id)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

        var wishlistItem = await _context.WishlistItems
            .FirstOrDefaultAsync(w => w.Id == id && w.UserId == userId);

        if (wishlistItem != null)
        {
            _context.WishlistItems.Remove(wishlistItem);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Item removed from your wishlist.";
        }

        return RedirectToAction("Index");
    }
}

