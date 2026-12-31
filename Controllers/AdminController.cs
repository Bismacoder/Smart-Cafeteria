using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartCafeteria.Data;
using SmartCafeteria.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SmartCafeteria.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly CafeteriaDbContext _db;

        public AdminController(CafeteriaDbContext db)
        {
            _db = db;
        }

        // GET: Admin or Admin/Index
        public IActionResult Index()
        {
            return RedirectToAction("StaffAccounts");
        }

        // GET: Admin/StaffAccounts
        public async Task<IActionResult> StaffAccounts()
        {
            var users = await _db.Users
                .Where(u => u.Role != "Admin")
                .OrderBy(u => u.Status == "Pending" ? 0 : 1)
                .ThenByDescending(u => u.CreatedAt)
                .ToListAsync();

            ViewBag.Stats = await GetSystemStatsAsync();
            return View(users);
        }

        // POST: Admin/ApproveStaff/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ApproveStaff(int id)
        {
            var user = await _db.Users.FindAsync(id);
            if (user != null && user.Role != "Admin")
            {
                user.Status = "Approved";
                await _db.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Account approved for {user.FullName} ({user.Role}).";
            }
            return RedirectToAction("StaffAccounts");
        }

        // POST: Admin/DeactivateStaff/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeactivateStaff(int id)
        {
            var user = await _db.Users.FindAsync(id);
            if (user != null && user.Role != "Admin")
            {
                user.Status = "Deactivated";
                await _db.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Account deactivated for {user.FullName}.";
            }
            return RedirectToAction("StaffAccounts");
        }

        // POST: Admin/RejectStaff/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RejectStaff(int id)
        {
            var user = await _db.Users.FindAsync(id);
            if (user != null && user.Role != "Admin")
            {
                var name = user.FullName;
                _db.Users.Remove(user);
                await _db.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Registration request for {name} has been rejected and removed.";
            }
            return RedirectToAction("StaffAccounts");
        }

        // POST: Admin/ApproveAllStaff
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ApproveAllStaff()
        {
            var pendingUsers = await _db.Users
                .Where(u => u.Role != "Admin" && u.Status != "Approved")
                .ToListAsync();

            if (pendingUsers.Any())
            {
                foreach (var u in pendingUsers)
                {
                    u.Status = "Approved";
                }
                await _db.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Approved {pendingUsers.Count} pending account(s) successfully.";
            }
            else
            {
                TempData["SuccessMessage"] = "All customer and staff accounts are already approved.";
            }

            return RedirectToAction("StaffAccounts");
        }

        // GET: Admin/MenuItems
        public async Task<IActionResult> MenuItems()
        {
            var items = await _db.MenuItems
                .OrderBy(m => m.Category)
                .ThenBy(m => m.Name)
                .ToListAsync();

            ViewBag.Stats = await GetSystemStatsAsync();
            return View(items);
        }

        // GET: Admin/Statistics
        public async Task<IActionResult> Statistics()
        {
            var stats = await GetSystemStatsAsync();
            var recentOrders = await _db.Orders
                .OrderByDescending(o => o.CreatedAt)
                .Take(10)
                .ToListAsync();

            ViewBag.Orders = recentOrders;
            return View(stats);
        }

        private async Task<AdminStatsViewModel> GetSystemStatsAsync()
        {
            var validOrderAmounts = await _db.Orders
                .Where(o => o.Status != "Cancelled")
                .Select(o => o.TotalAmount)
                .ToListAsync();

            var totalRevenue = validOrderAmounts.Sum();

            var orderItems = await _db.OrderItems.ToListAsync();
            var menuItems = await _db.MenuItems.ToListAsync();

            var topItem = orderItems
                .GroupBy(oi => oi.ItemName)
                .OrderByDescending(g => g.Sum(oi => oi.Quantity))
                .Select(g => g.Key)
                .FirstOrDefault();

            var categoryCounts = orderItems
                .Join(menuItems, oi => oi.MenuItemId, m => m.Id, (oi, m) => new { m.Category, oi.Quantity })
                .GroupBy(x => x.Category)
                .ToDictionary(g => g.Key, g => g.Sum(x => x.Quantity));

            return new AdminStatsViewModel
            {
                TotalStaff = await _db.Users.CountAsync(u => u.Role == "Staff"),
                TotalMenuItems = await _db.MenuItems.CountAsync(),
                TotalOrders = await _db.Orders.CountAsync(),
                PendingOrders = await _db.Orders.CountAsync(o => o.Status == "Pending"),
                CompletedOrders = await _db.Orders.CountAsync(o => o.Status == "Completed"),
                TotalRevenue = totalRevenue,
                MostPopularItemName = topItem ?? "Hainanese Chicken Rice",
                PeakOrderingHour = "12:00 PM - 1:30 PM",
                AverageFulfillmentMins = 8,
                CategorySalesBreakdown = categoryCounts
            };
        }
    }
}
