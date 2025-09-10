using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyMvcApp.Models;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using MyMvcApp.Services;

namespace MyMvcApp.Controllers
{
    public class UserController : Controller
    {
        private readonly AppDbContext _context;
        private readonly EmailService _emailService;

        public UserController(AppDbContext context, EmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        #region Standard Actions (Login, Register, Logout, Profile)
        [HttpGet]
        public IActionResult Register() => View(new RegisterViewModel());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == model.Email.ToLower());
                if (existingUser != null)
                {
                    ModelState.AddModelError("Email", "This email address is already registered.");
                    return View(model);
                }
                var user = new User
                {
                    Name = model.Name, Email = model.Email, Password = model.Password, // WARNING: HASH PASSWORDS IN PRODUCTION
                    Role = model.Role, Number = model.Number, Address = model.Address
                };
                _context.Users.Add(user);
                await _context.SaveChangesAsync();
                return RedirectToAction("Login");
            }
            return View(model);
        }

        [HttpGet]
        public IActionResult Login() => View(new LoginViewModel());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == model.Email && u.Password == model.Password);
                if (user != null)
                {
                    var claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.Name, user.Name),
                        new Claim(ClaimTypes.Email, user.Email),
                        new Claim(ClaimTypes.Role, user.Role),
                        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString())
                    };
                    var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                    await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity));
                    TempData["SuccessMessage"] = $"Welcome back, {user.Name}!";
                    return user.Role switch
                    {
                        "Admin" => RedirectToAction("Index", "Admin"),
                        "Owner" => RedirectToAction("Index", "PropertyOwner"),
                        _ => RedirectToAction("Index", "Home"), // Catches "User" and any other role
                    };
                }
                ModelState.AddModelError(string.Empty, "Invalid login attempt.");
            }
            return View(model);
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            var userId = GetCurrentUserId();
            if (!userId.HasValue) return Unauthorized();
            var user = await _context.Users.FindAsync(userId.Value);
            if (user == null) return NotFound();
            return View(user);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Profile([Bind("Id,Name,Number,Address")] User updatedUser)
        {
            var currentUserId = GetCurrentUserId();
            if (!currentUserId.HasValue || currentUserId.Value != updatedUser.Id) return Unauthorized();

            ModelState.Remove("Email");
            ModelState.Remove("Password");
            ModelState.Remove("Role");
            ModelState.Remove("Bookings");

            if (ModelState.IsValid)
            {
                var userFromDb = await _context.Users.FindAsync(updatedUser.Id);
                if (userFromDb == null) return NotFound();
                userFromDb.Name = updatedUser.Name;
                userFromDb.Number = updatedUser.Number;
                userFromDb.Address = updatedUser.Address;
                _context.Update(userFromDb);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Your profile has been updated successfully.";
                return RedirectToAction(nameof(Profile));
            }
            return View(updatedUser);
        }
        #endregion

        #region Forgot Password Workflow
        [HttpGet]
        public IActionResult ForgotPassword() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == model.Email);
                if (user != null)
                {
                    // Generate a secure, URL-safe random token
                    user.PasswordResetToken = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
                    user.ResetTokenExpires = DateTime.UtcNow.AddHours(1);
                    await _context.SaveChangesAsync();

                    var resetLink = Url.Action("ResetPassword", "User", new { token = user.PasswordResetToken }, Request.Scheme);
                    if(resetLink != null)
                    {
                        await _emailService.SendPasswordResetEmailAsync(user.Email, user.Name, resetLink);
                    }
                }
                return RedirectToAction("ForgotPasswordConfirmation");
            }
            return View(model);
        }

        [HttpGet]
        public IActionResult ForgotPasswordConfirmation() => View();

        [HttpGet]
        public async Task<IActionResult> ResetPassword(string token)
        {
            if (string.IsNullOrWhiteSpace(token)) return BadRequest("A token is required.");

            var user = await _context.Users.FirstOrDefaultAsync(u => u.PasswordResetToken == token && u.ResetTokenExpires > DateTime.UtcNow);
            if (user == null)
            {
                ViewData["ErrorMessage"] = "The password reset link is invalid or has expired.";
                return View("ResetPasswordError");
            }

            var model = new ResetPasswordViewModel { Token = token, Email = user.Email };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await _context.Users.FirstOrDefaultAsync(u => u.PasswordResetToken == model.Token && u.ResetTokenExpires > DateTime.UtcNow);
                if (user == null)
                {
                    ViewData["ErrorMessage"] = "The password reset link is invalid or has expired.";
                    return View("ResetPasswordError");
                }
                user.Password = model.Password;
                user.PasswordResetToken = null;
                user.ResetTokenExpires = null;
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Your password has been reset successfully. Please log in.";
                return RedirectToAction("Login");
            }
            return View(model);
        }
        #endregion

        private int? GetCurrentUserId()
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (int.TryParse(userIdStr, out var userId)) return userId;
            return null;
        }
    }
}

