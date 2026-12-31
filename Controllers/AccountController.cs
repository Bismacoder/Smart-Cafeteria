using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartCafeteria.Data;
using SmartCafeteria.Models;
using System.Security.Claims;

namespace SmartCafeteria.Controllers
{
    public class AccountController : Controller
    {
        private readonly CafeteriaDbContext _db;

        public AccountController(CafeteriaDbContext db)
        {
            _db = db;
        }

        // GET: Account/CustomerRegister
        [HttpGet]
        public IActionResult CustomerRegister()
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Menu");
            }
            return View(new CustomerRegisterViewModel());
        }

        // POST: Account/CustomerRegister
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CustomerRegister(CustomerRegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var existingUser = await _db.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == model.Email.ToLower());
            if (existingUser != null)
            {
                ModelState.AddModelError("Email", "An account with this email address already exists.");
                return View(model);
            }

            var newUser = new User
            {
                FullName = model.FullName.Trim(),
                Email = model.Email.Trim().ToLower(),
                PasswordHash = CafeteriaDbContext.HashPassword(model.Password),
                Role = "Customer",
                Status = "Approved",
                CreatedAt = DateTime.UtcNow
            };

            _db.Users.Add(newUser);
            await _db.SaveChangesAsync();

            await SignInUserAsync(newUser);
            TempData["SuccessMessage"] = "Customer account registered successfully.";
            return RedirectToAction("Index", "Menu");
        }

        // GET: Account/CustomerLogin
        [HttpGet]
        public IActionResult CustomerLogin()
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Menu");
            }
            return View(new CustomerLoginViewModel());
        }

        // POST: Account/CustomerLogin
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CustomerLogin(CustomerLoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var emailInput = model.Email.Trim().ToLower();
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == emailInput || (emailInput == "admin" && u.Role == "Admin"));
            if (user == null || user.PasswordHash != CafeteriaDbContext.HashPassword(model.Password))
            {
                ModelState.AddModelError(string.Empty, "Invalid credentials. Please check your email and password.");
                return View(model);
            }

            if (user.Status == "Deactivated")
            {
                ModelState.AddModelError(string.Empty, "Account deactivated. Contact cafeteria administration.");
                return View(model);
            }

            if (user.Status == "Pending")
            {
                ModelState.AddModelError(string.Empty, "Account pending admin approval. Access restricted until approved.");
                return View(model);
            }

            await SignInUserAsync(user);

            if (user.Role == "Admin")
            {
                TempData["SuccessMessage"] = "Signed in as Administrator.";
                return RedirectToAction("StaffAccounts", "Admin");
            }
            if (user.Role == "Staff")
            {
                TempData["SuccessMessage"] = "Signed in as Staff.";
                return RedirectToAction("Index", "Staff");
            }

            TempData["SuccessMessage"] = "Signed in as customer.";
            return RedirectToAction("Index", "Menu");
        }

        // GET: Account/StaffRegister
        [HttpGet]
        public IActionResult StaffRegister()
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Staff");
            }
            return View(new StaffRegisterViewModel());
        }

        // POST: Account/StaffRegister
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> StaffRegister(StaffRegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var existingUser = await _db.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == model.Email.ToLower());
            if (existingUser != null)
            {
                ModelState.AddModelError("Email", "An account with this work email already exists.");
                return View(model);
            }

            var newUser = new User
            {
                FullName = model.FullName.Trim(),
                Email = model.Email.Trim().ToLower(),
                PasswordHash = CafeteriaDbContext.HashPassword(model.Password),
                Role = "Staff",
                Status = "Pending",
                CreatedAt = DateTime.UtcNow
            };

            _db.Users.Add(newUser);
            await _db.SaveChangesAsync();

            TempData["SuccessMessage"] = "Staff registration submitted. Account status is pending administrator approval.";
            return RedirectToAction("StaffLogin");
        }

        // GET: Account/StaffLogin
        [HttpGet]
        public IActionResult StaffLogin()
        {
            if (User.Identity != null && User.Identity.IsAuthenticated && User.IsInRole("Staff"))
            {
                return RedirectToAction("Index", "Staff");
            }
            return View(new StaffLoginViewModel());
        }

        // POST: Account/StaffLogin
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> StaffLogin(StaffLoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var emailInput = model.Email.Trim().ToLower();
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == emailInput || (emailInput == "admin" && u.Role == "Admin"));
            if (user == null || user.PasswordHash != CafeteriaDbContext.HashPassword(model.Password))
            {
                ModelState.AddModelError(string.Empty, "Invalid staff credentials.");
                return View(model);
            }

            if (user.Status == "Pending")
            {
                ModelState.AddModelError(string.Empty, "Account pending admin approval. Access restricted until approved.");
                return View(model);
            }

            if (user.Status == "Deactivated")
            {
                ModelState.AddModelError(string.Empty, "Account deactivated. Contact cafeteria administrator.");
                return View(model);
            }

            await SignInUserAsync(user);

            if (user.Role == "Admin")
            {
                TempData["SuccessMessage"] = "Signed in as Administrator.";
                return RedirectToAction("StaffAccounts", "Admin");
            }

            TempData["SuccessMessage"] = "Signed in to staff portal.";
            return RedirectToAction("Index", "Staff");
        }

        // GET: Account/AdminLogin
        [HttpGet]
        public IActionResult AdminLogin()
        {
            if (User.Identity != null && User.Identity.IsAuthenticated && User.IsInRole("Admin"))
            {
                return RedirectToAction("StaffAccounts", "Admin");
            }
            return View(new AdminLoginViewModel());
        }

        // POST: Account/AdminLogin
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AdminLogin(AdminLoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var emailInput = model.Email.Trim().ToLower();
            var user = await _db.Users.FirstOrDefaultAsync(u => (u.Email.ToLower() == emailInput || (emailInput == "admin" && u.Role == "Admin")));
            if (user == null || user.PasswordHash != CafeteriaDbContext.HashPassword(model.Password))
            {
                ModelState.AddModelError(string.Empty, "Invalid administrator credentials.");
                return View(model);
            }

            if (user.Status == "Deactivated")
            {
                ModelState.AddModelError(string.Empty, "Account deactivated. Contact cafeteria administrator.");
                return View(model);
            }

            await SignInUserAsync(user);
            TempData["SuccessMessage"] = "Administrator signed in successfully.";
            return RedirectToAction("StaffAccounts", "Admin");
        }

        // POST/GET: Account/Logout
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            HttpContext.Session.Clear();
            TempData["SuccessMessage"] = "Signed out.";
            return RedirectToAction("Index", "Menu");
        }

        private async Task SignInUserAsync(User user)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var authProperties = new AuthenticationProperties
            {
                IsPersistent = false,
                ExpiresUtc = DateTimeOffset.UtcNow.AddHours(8)
            };

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity), authProperties);
        }
    }
}
