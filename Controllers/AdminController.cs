using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MyMvcApp.Filters;
using MyMvcApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace MyMvcApp.Controllers
{
    [AdminOnly]
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;

        public AdminController(AppDbContext context)
        {
            _context = context;
        }

        #region Dashboard & Property Management
        public async Task<IActionResult> Index()
        {
            // --- Part 1: Data for Summary Cards ---
            ViewBag.TotalUsers = await _context.Users.CountAsync();
            ViewBag.TotalProperties = await _context.Properties.CountAsync();
            ViewBag.TotalBookings = await _context.Bookings.CountAsync();
            ViewBag.TotalSeats = await _context.Seats.CountAsync(); 

            // --- Part 2: Data for Recent Bookings Feed ---
            ViewBag.RecentBookings = await _context.Bookings
                .Include(b => b.User)
                .Include(b => b.Property)
                .Include(b => b.Seat)
                .OrderByDescending(b => b.BookingDate)
                .Take(5)
                .ToListAsync();

            // --- Part 3: Data for Monthly Bookings Chart ---
            var monthlyBookings = await _context.Bookings
                .Where(b => b.BookingDate.Year == DateTime.Now.Year)
                .GroupBy(b => b.BookingDate.Month)
                .Select(g => new { Month = g.Key, Count = g.Count() })
                .OrderBy(x => x.Month)
                .ToListAsync();

            var labels = new string[12];
            var data = new int[12];
            for (int i = 0; i < 12; i++)
            {
                labels[i] = new DateTime(DateTime.Now.Year, i + 1, 1).ToString("MMM");
                var monthData = monthlyBookings.FirstOrDefault(mb => mb.Month == i + 1);
                data[i] = monthData?.Count ?? 0;
            }
            ViewBag.ChartLabels = labels;
            ViewBag.ChartData = data;

            return View();
        }

        [HttpGet]
        public async Task<IActionResult> ManageProperties()
        {
            var properties = await _context.Properties
                .Include(p => p.User) // Include owner info
                .OrderBy(p => p.Name)
                .ToListAsync();
            return View(properties);
        }

        [HttpGet]
        public async Task<IActionResult> AddOrEditProperty(int? id)
        {
            ViewBag.PropertyOwners = new SelectList(await _context.Users.Where(u => u.Role == "Owner").ToListAsync(), "Id", "Name");
            if (id == null)
            {
                return PartialView("_AdminPropertyFormPartial", new Property());
            }
            else
            {
                var property = await _context.Properties.FindAsync(id.Value);
                if (property == null) return NotFound();
                return PartialView("_AdminPropertyFormPartial", property);
            }
        }
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddOrEditProperty(int? id, [Bind("Id,Name,Location,Description,Price,ImageUrl,OwnerId,Category,Latitude,Longitude")] Property property)
        {
            ModelState.Remove("User");
            ModelState.Remove("Seats");
            ModelState.Remove("Bookings");

            if (ModelState.IsValid)
            {
                if (id == null)
                {
                    _context.Add(property);
                    TempData["SuccessMessage"] = "Property created successfully.";
                }
                else
                {
                    _context.Update(property);
                    TempData["SuccessMessage"] = "Property updated successfully.";
                }
                await _context.SaveChangesAsync();
                return Json(new { success = true });
            }

            ViewBag.PropertyOwners = new SelectList(await _context.Users.Where(u => u.Role == "Owner").ToListAsync(), "Id", "Name", property.OwnerId);
            return PartialView("_AdminPropertyFormPartial", property);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteProperty(int id)
        {
            var property = await _context.Properties.FindAsync(id);
            if (property != null)
            {
                _context.Properties.Remove(property);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Property deleted successfully.";
            }
            return RedirectToAction(nameof(ManageProperties));
        }
        #endregion

        #region Seat Management CRUD
        [HttpGet]
        public async Task<IActionResult> ManageSeats()
        {
            var seats = await _context.Seats
                .Include(s => s.Property)
                .OrderBy(s => s.Property.Name)
                .ThenBy(s => s.SeatNumber)
                .ToListAsync();
            return View(seats);
        }
        
        [HttpGet]
        public async Task<IActionResult> AddOrEditSeat(int? id)
        {
            var properties = await _context.Properties.Where(p => p.Category != "Family").OrderBy(p => p.Category).ThenBy(p => p.Name).ToListAsync();
            var groupedProperties = properties.GroupBy(p => p.Category);
            ViewBag.GroupedProperties = groupedProperties;

            if (id == null) return PartialView("_SeatFormPartial", new Seat());
            
            var seat = await _context.Seats.FindAsync(id.Value);
            if (seat == null) return NotFound();
            
            return PartialView("_SeatFormPartial", seat);
        }
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddOrEditSeat(int? id, [Bind("Id,SeatNumber,Price,Description,IsAvailable,PropertyId")] Seat seat)
        {
            ModelState.Remove("Property");

            if (ModelState.IsValid)
            {
                if (id == null)
                {
                    _context.Add(seat);
                    TempData["SuccessMessage"] = "Seat created successfully.";
                }
                else 
                {
                    _context.Update(seat);
                    TempData["SuccessMessage"] = "Seat updated successfully.";
                }
                await _context.SaveChangesAsync();
                return Json(new { success = true });
            }
            
            var properties = await _context.Properties.Where(p => p.Category != "Family").OrderBy(p => p.Category).ThenBy(p => p.Name).ToListAsync();
            var groupedProperties = properties.GroupBy(p => p.Category);
            ViewBag.GroupedProperties = groupedProperties;
            
            return PartialView("_SeatFormPartial", seat);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteSeat(int id)
        {
            var seat = await _context.Seats.FindAsync(id);
            if (seat != null)
            {
                _context.Seats.Remove(seat);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Seat deleted successfully.";
            }
            else TempData["ErrorMessage"] = "Error: Seat not found.";
            return RedirectToAction(nameof(ManageSeats));
        }
        #endregion
        
        #region User Management CRUD
        [HttpGet]
        public async Task<IActionResult> UserManagement()
        {
            var users = await _context.Users.ToListAsync();
            return View(users);
        }

        [HttpGet]
        public async Task<IActionResult> AddOrEditUser(int? id)
        {
            var roles = new List<string> { "User", "Owner", "Admin" };
            ViewBag.Roles = new SelectList(roles);

            if (id == null) return PartialView("_UserFormPartial", new User());

            var user = await _context.Users.FindAsync(id.Value);
            if (user == null) return NotFound();
            ViewBag.Roles = new SelectList(roles, user.Role);
            return PartialView("_UserFormPartial", user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddOrEditUser(int id, [Bind("Id,Name,Email,Role,Number,Address")] User user)
        {
            ModelState.Remove("Password");
            ModelState.Remove("Bookings");

            if (ModelState.IsValid)
            {
                var userFromDb = await _context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id);
                if (userFromDb == null) return NotFound();

                user.Password = userFromDb.Password;

                _context.Update(user);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "User updated successfully.";
                return Json(new { success = true });
            }

            var roles = new List<string> { "User", "Owner", "Admin" };
            ViewBag.Roles = new SelectList(roles, user.Role);
            return PartialView("_UserFormPartial", user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user != null)
            {
                _context.Users.Remove(user);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "User deleted successfully.";
            }
            else TempData["ErrorMessage"] = "Error: User not found.";
            return RedirectToAction("UserManagement");
        }
        #endregion
        
        #region Bookings and Reports
        public async Task<IActionResult> ViewBookings()
        {
            var bookings = await _context.Bookings
                .Include(b => b.User)
                .Include(b => b.Property)
                .Include(b => b.Seat)
                .OrderByDescending(b => b.BookingDate)
                .ToListAsync();
            return View(bookings);
        }

        [HttpGet]
        public async Task<IActionResult> BookingDetails(int id)
        {
            var booking = await _context.Bookings
                .Include(b => b.User)
                .Include(b => b.Property)
                .Include(b => b.Seat)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (booking == null) return NotFound();
            
            return PartialView("_BookingDetailsPartial", booking);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeBookingStatus(int bookingId, string newStatus)
        {
            if (string.IsNullOrEmpty(newStatus)) return BadRequest("New status cannot be empty.");

            var booking = await _context.Bookings.Include(b => b.Seat).FirstOrDefaultAsync(b => b.Id == bookingId);

            if (booking != null)
            {
                booking.Status = newStatus;
                
                if (booking.Seat != null)
                {
                    booking.Seat.IsAvailable = (newStatus != "Confirmed");
                    _context.Update(booking.Seat);
                }

                _context.Update(booking);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Booking status has been updated to {newStatus}.";
            }
            else
            {
                TempData["ErrorMessage"] = "Error: Booking not found.";
            }
            return RedirectToAction(nameof(ViewBookings));
        }
        
        [HttpGet]
        public async Task<IActionResult> GeneratePdfReport()
        {
            var allProperties = await _context.Properties.Include(p => p.User).OrderBy(p => p.Name).ToListAsync();
            var allUsers = await _context.Users.OrderBy(u => u.Name).ToListAsync();
            var allBookings = await _context.Bookings.Include(b => b.User).Include(b => b.Property).OrderByDescending(b => b.BookingDate).ToListAsync();
            var totalSeats = await _context.Seats.CountAsync();

            QuestPDF.Settings.License = LicenseType.Community;
            var pdfBytes = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(12));

                    page.Header()
                        .Text($"Key2Stay System Report - {DateTime.Now:dd MMMM yyyy}")
                        .SemiBold().FontSize(16).FontColor(Colors.Blue.Medium);

                    page.Content()
                        .PaddingVertical(1, Unit.Centimetre)
                        .Column(col =>
                        {
                            col.Spacing(20);
                            col.Item().Text("Summary").Bold().FontSize(14);
                            col.Item().Table(table =>
                            {
                                table.ColumnsDefinition(columns =>
                                {
                                    columns.RelativeColumn(); columns.RelativeColumn();
                                    columns.RelativeColumn(); columns.RelativeColumn();
                                });

                                table.Cell().Text("Total Users").SemiBold();
                                table.Cell().Text("Total Properties").SemiBold();
                                table.Cell().Text("Total Bookings").SemiBold();
                                table.Cell().Text("Total Seats").SemiBold();
                                
                                table.Cell().Text($"{allUsers.Count}");
                                table.Cell().Text($"{allProperties.Count}");
                                table.Cell().Text($"{allBookings.Count}");
                                table.Cell().Text($"{totalSeats}");
                            });

                            col.Item().Text("All Properties").Bold().FontSize(14);
                            col.Item().Table(table =>
                            {
                                table.ColumnsDefinition(columns => {
                                    columns.ConstantColumn(120); columns.ConstantColumn(120); columns.RelativeColumn();
                                });
                                table.Header(header =>
                                {
                                    header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("Property Name").Bold();
                                    header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("Owner").Bold();
                                    header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("Location").Bold();
                                });
                                foreach (var prop in allProperties)
                                {
                                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).Text(prop.Name);
                                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).Text(prop.User?.Name ?? "N/A");
                                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).Text(prop.Location);
                                }
                            });
                        });

                    page.Footer()
                        .AlignCenter()
                        .Text(x => { x.Span("Page "); x.CurrentPageNumber(); });
                });
            }).GeneratePdf();

            string fileName = $"Key2Stay_Report_{DateTime.Now:yyyy-MM-dd}.pdf";
            return File(pdfBytes, "application/pdf", fileName);
        }
        #endregion
    }
}

