using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartCafeteria.Data;
using SmartCafeteria.Models;
using SmartCafeteria.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace SmartCafeteria.Controllers
{
    [Authorize]
    public class CheckoutController : Controller
    {
        private readonly CafeteriaDbContext _db;
        private readonly NotificationService _notificationService;

        public CheckoutController(CafeteriaDbContext db, NotificationService notificationService)
        {
            _db = db;
            _notificationService = notificationService;
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(userIdClaim, out int id) ? id : 0;
        }

        // GET: Checkout/Index
        public async Task<IActionResult> Index()
        {
            int userId = GetCurrentUserId();
            var cart = await _db.Carts
                .Include(c => c.Items)
                .ThenInclude(i => i.MenuItem)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null || !cart.Items.Any())
            {
                TempData["ErrorMessage"] = "Your cart is empty. Browse the menu to add items.";
                return RedirectToAction("Index", "Cart");
            }

            // Verify all items are still available
            var unavailableItems = cart.Items.Where(i => i.MenuItem != null && !i.MenuItem.IsAvailable).ToList();
            if (unavailableItems.Any())
            {
                var names = string.Join(", ", unavailableItems.Select(i => i.MenuItem?.Name));
                TempData["ErrorMessage"] = $"The following item(s) are currently unavailable and must be removed before checkout: {names}";
                return RedirectToAction("Index", "Cart");
            }

            var activeOrders = await _db.Orders.CountAsync(o => o.Status == "Pending" || o.Status == "Preparing");
            var kitchenRush = new SmartKitchenRushViewModel
            {
                ActiveOrdersInQueue = activeOrders,
                RushLevel = activeOrders <= 2 ? "Low Rush" : (activeOrders <= 5 ? "Moderate" : "Peak Rush"),
                EstimatedWaitDisplay = activeOrders <= 2 ? "5 - 8 mins" : (activeOrders <= 5 ? "10 - 15 mins" : "20 - 25 mins"),
                RushColorClass = activeOrders <= 2 ? "rush-low" : (activeOrders <= 5 ? "rush-medium" : "rush-high"),
                Advisory = activeOrders <= 2 ? "🟢 Speedy kitchen throughput" : "🟡 Schedule your pickup slot below"
            };

            var futureSlots = GenerateFutureTimeSlots();
            var suggestedSlot = futureSlots.FirstOrDefault() ?? DateTime.Now.AddMinutes(20).ToString("yyyy-MM-dd HH:mm");

            var viewModel = new CheckoutViewModel
            {
                CartItems = cart.Items.ToList(),
                TotalAmount = cart.Items.Sum(i => i.Quantity * i.UnitPrice),
                AvailableTimeSlots = futureSlots,
                SelectedTimeSlot = suggestedSlot,
                SuggestedTimeSlot = suggestedSlot,
                KitchenRush = kitchenRush
            };

            return View(viewModel);
        }

        // POST: Checkout/ConfirmOrder
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmOrder(CheckoutViewModel model)
        {
            int userId = GetCurrentUserId();
            var customerName = User.Identity?.Name ?? "Customer";

            var cart = await _db.Carts
                .Include(c => c.Items)
                .ThenInclude(i => i.MenuItem)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null || !cart.Items.Any())
            {
                TempData["ErrorMessage"] = "Your cart is empty. Browse the menu to add items.";
                return RedirectToAction("Index", "Cart");
            }

            // Verify items availability
            var unavailableItems = cart.Items.Where(i => i.MenuItem != null && !i.MenuItem.IsAvailable).ToList();
            if (unavailableItems.Any())
            {
                TempData["ErrorMessage"] = "One or more items in your cart are unavailable. Order cannot be placed.";
                return RedirectToAction("Index", "Cart");
            }

            // Validate selected pickup time
            if (!DateTime.TryParse(model.SelectedTimeSlot, out DateTime pickupTime) || pickupTime <= DateTime.Now.AddMinutes(5))
            {
                ModelState.AddModelError("SelectedTimeSlot", "Please select a valid future pickup time slot.");
                model.CartItems = cart.Items.ToList();
                model.TotalAmount = cart.Items.Sum(i => i.Quantity * i.UnitPrice);
                model.AvailableTimeSlots = GenerateFutureTimeSlots();
                return View("Index", model);
            }

            string ticketNo = $"TKT-{Random.Shared.Next(1000, 9999)}";
            decimal totalAmount = cart.Items.Sum(i => i.Quantity * i.UnitPrice);

            var order = new Order
            {
                OrderTicketNo = ticketNo,
                CustomerId = userId,
                CustomerName = customerName,
                StaffId = 2, // Assigned to main staff counter
                StaffName = "Marcus Tan",
                Status = "Pending",
                TotalAmount = totalAmount,
                PickupTime = pickupTime,
                CreatedAt = DateTime.UtcNow
            };

            _db.Orders.Add(order);
            await _db.SaveChangesAsync();

            // Create OrderItems
            foreach (var item in cart.Items)
            {
                var orderItem = new OrderItem
                {
                    OrderId = order.Id,
                    MenuItemId = item.MenuItemId,
                    ItemName = item.MenuItem?.Name ?? "Menu Item",
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice
                };
                _db.OrderItems.Add(orderItem);
            }

            // Clear Cart
            _db.CartItems.RemoveRange(cart.Items);
            cart.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();

            // Trigger Notifications & Real-Time Events
            string message = $"Order #{ticketNo} is confirmed and preparing.";
            await _notificationService.NotifyUserAsync(userId, message);
            await _notificationService.BroadcastOrderStatusUpdateAsync(order.Id, ticketNo, "Pending");

            TempData["SuccessMessage"] = $"Order #{ticketNo} placed successfully.";
            return RedirectToAction("Track", "Order", new { id = order.Id });
        }

        private List<string> GenerateFutureTimeSlots()
        {
            var slots = new List<string>();
            var now = DateTime.Now;
            // Next 15 minute interval
            int minutesToAdd = 15 - (now.Minute % 15);
            var startTime = now.AddMinutes(minutesToAdd + 15);

            for (int i = 0; i < 12; i++)
            {
                var slot = startTime.AddMinutes(i * 15);
                slots.Add(slot.ToString("yyyy-MM-dd HH:mm"));
            }

            return slots;
        }
    }
}
