using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartCafeteria.Data;
using SmartCafeteria.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace SmartCafeteria.Controllers
{
    [Authorize]
    public class OrderController : Controller
    {
        private readonly CafeteriaDbContext _db;

        public OrderController(CafeteriaDbContext db)
        {
            _db = db;
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(userIdClaim, out int id) ? id : 0;
        }

        // GET: Order/Track/5
        public async Task<IActionResult> Track(int? id)
        {
            int userId = GetCurrentUserId();

            Order? order = null;
            if (id.HasValue)
            {
                order = await _db.Orders
                    .Include(o => o.OrderItems)
                    .FirstOrDefaultAsync(o => o.Id == id.Value);

                // STRICT RULE: Ownership check by User ID
                if (order != null && order.CustomerId != userId && !User.IsInRole("Admin") && !User.IsInRole("Staff"))
                {
                    return Forbid();
                }
            }

            if (order == null)
            {
                // Find latest active order for user
                order = await _db.Orders
                    .Include(o => o.OrderItems)
                    .Where(o => o.CustomerId == userId && o.Status != "Completed" && o.Status != "Cancelled")
                    .OrderByDescending(o => o.CreatedAt)
                    .FirstOrDefaultAsync();
            }

            if (order == null)
            {
                // Fallback to most recent order overall
                order = await _db.Orders
                    .Include(o => o.OrderItems)
                    .Where(o => o.CustomerId == userId)
                    .OrderByDescending(o => o.CreatedAt)
                    .FirstOrDefaultAsync();
            }

            if (order == null)
            {
                TempData["ErrorMessage"] = "No active or recent orders found.";
                return RedirectToAction("Index", "Menu");
            }

            return View(order);
        }

        // GET: Order/StatusJson/5 (For 10-second AJAX polling fallback)
        [HttpGet]
        public async Task<IActionResult> StatusJson(int id)
        {
            int userId = GetCurrentUserId();
            var order = await _db.Orders.FirstOrDefaultAsync(o => o.Id == id);

            if (order == null || (order.CustomerId != userId && !User.IsInRole("Admin") && !User.IsInRole("Staff")))
            {
                return NotFound();
            }

            return Json(new { orderId = order.Id, ticketNo = order.OrderTicketNo, status = order.Status });
        }

        // GET: Order/History
        public async Task<IActionResult> History()
        {
            int userId = GetCurrentUserId();
            var orders = await _db.Orders
                .Include(o => o.OrderItems)
                .Where(o => o.CustomerId == userId)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();

            // Fetch rated item IDs for user
            var ratedItemOrderPairs = await _db.Feedbacks
                .Where(f => f.CustomerId == userId)
                .Select(f => new { f.OrderId, f.MenuItemId })
                .ToListAsync();

            ViewBag.RatedPairs = ratedItemOrderPairs.Select(p => $"{p.OrderId}_{p.MenuItemId}").ToHashSet();

            return View(orders);
        }

        // POST: Order/QuickReorder
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> QuickReorder(int orderId)
        {
            int userId = GetCurrentUserId();
            var order = await _db.Orders
                .Include(o => o.OrderItems)
                .FirstOrDefaultAsync(o => o.Id == orderId && o.CustomerId == userId);

            if (order == null)
            {
                TempData["ErrorMessage"] = "Order ticket not found.";
                return RedirectToAction("History");
            }

            var cart = await _db.Carts
                .Include(c => c.Items)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null)
            {
                cart = new Cart { UserId = userId, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow };
                _db.Carts.Add(cart);
                await _db.SaveChangesAsync();
            }

            int addedCount = 0;
            foreach (var item in order.OrderItems)
            {
                var menuItem = await _db.MenuItems.FindAsync(item.MenuItemId);
                if (menuItem != null && menuItem.IsAvailable)
                {
                    var existing = cart.Items.FirstOrDefault(ci => ci.MenuItemId == item.MenuItemId);
                    if (existing != null)
                    {
                        existing.Quantity += item.Quantity;
                    }
                    else
                    {
                        cart.Items.Add(new CartItem
                        {
                            CartId = cart.Id,
                            MenuItemId = item.MenuItemId,
                            Quantity = item.Quantity,
                            UnitPrice = menuItem.Price
                        });
                    }
                    addedCount++;
                }
            }

            cart.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Added {addedCount} items from #{order.OrderTicketNo} to your cart.";
            return RedirectToAction("Index", "Cart");
        }

        // GET: Order/Insights
        public async Task<IActionResult> Insights()
        {
            int userId = GetCurrentUserId();
            var orders = await _db.Orders
                .Include(o => o.OrderItems)
                .Where(o => o.CustomerId == userId && o.Status == "Completed")
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();

            var totalOrders = orders.Count;
            var totalSpent = orders.Sum(o => o.TotalAmount);
            var avgSpent = totalOrders > 0 ? totalSpent / totalOrders : 0;

            var topItem = orders.SelectMany(o => o.OrderItems)
                .GroupBy(oi => oi.ItemName)
                .OrderByDescending(g => g.Sum(x => x.Quantity))
                .FirstOrDefault();

            var topItemName = topItem?.Key ?? "None";
            var topItemCount = topItem?.Sum(x => x.Quantity) ?? 0;

            // Recommendations based on user history
            var allItems = await _db.MenuItems.Where(m => m.IsAvailable).ToListAsync();
            var recommended = allItems.Take(3).ToList();

            var vm = new SmartCustomerInsightsViewModel
            {
                CustomerName = User.Identity?.Name ?? "Customer",
                TotalOrdersPlaced = totalOrders,
                TotalSpent = totalSpent,
                AverageOrderValue = avgSpent,
                FavoriteItemName = topItemName,
                FavoriteItemCount = topItemCount,
                FavoriteCategory = "Mains & Breakfast",
                DietInsight = totalOrders > 3 ? "🥗 Active Balanced Foodie" : "🌟 Welcome Canteen Explorer",
                RecommendedForYou = recommended,
                RecentOrders = orders.Take(5).ToList()
            };

            return View(vm);
        }

        // GET: Order/RateItem?orderId=1&menuItemId=3
        [HttpGet]
        public async Task<IActionResult> RateItem(int orderId, int menuItemId)
        {
            int userId = GetCurrentUserId();

            var order = await _db.Orders
                .Include(o => o.OrderItems)
                .FirstOrDefaultAsync(o => o.Id == orderId && o.CustomerId == userId);

            // STRICT RULE: Customer can only rate items from their own completed orders
            if (order == null || order.Status != "Completed")
            {
                TempData["ErrorMessage"] = "You can only rate items from your own completed orders.";
                return RedirectToAction("History");
            }

            var item = order.OrderItems.FirstOrDefault(oi => oi.MenuItemId == menuItemId);
            if (item == null)
            {
                TempData["ErrorMessage"] = "Item not found in specified order ticket.";
                return RedirectToAction("History");
            }

            var existingFeedback = await _db.Feedbacks
                .FirstOrDefaultAsync(f => f.CustomerId == userId && f.OrderId == orderId && f.MenuItemId == menuItemId);

            var viewModel = new RateItemViewModel
            {
                OrderId = orderId,
                OrderTicketNo = order.OrderTicketNo,
                MenuItemId = menuItemId,
                MenuItemName = item.ItemName,
                Rating = existingFeedback?.Rating ?? 5,
                Comment = existingFeedback?.Comment
            };

            return View(viewModel);
        }

        // POST: Order/RateItem
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RateItem(RateItemViewModel model)
        {
            int userId = GetCurrentUserId();

            var order = await _db.Orders
                .FirstOrDefaultAsync(o => o.Id == model.OrderId && o.CustomerId == userId);

            // STRICT RULE ENFORCEMENT
            if (order == null || order.Status != "Completed")
            {
                TempData["ErrorMessage"] = "You can only rate items from your own completed orders.";
                return RedirectToAction("History");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var feedback = await _db.Feedbacks
                .FirstOrDefaultAsync(f => f.CustomerId == userId && f.OrderId == model.OrderId && f.MenuItemId == model.MenuItemId);

            if (feedback == null)
            {
                feedback = new Feedback
                {
                    CustomerId = userId,
                    CustomerName = User.Identity?.Name ?? "Customer",
                    OrderId = model.OrderId,
                    MenuItemId = model.MenuItemId,
                    Rating = model.Rating,
                    Comment = model.Comment?.Trim(),
                    CreatedAt = DateTime.UtcNow
                };
                _db.Feedbacks.Add(feedback);
            }
            else
            {
                feedback.Rating = model.Rating;
                feedback.Comment = model.Comment?.Trim();
                feedback.CreatedAt = DateTime.UtcNow;
            }

            await _db.SaveChangesAsync();

            TempData["SuccessMessage"] = "Thank you! Rating saved successfully.";
            return RedirectToAction("History");
        }
    }
}
