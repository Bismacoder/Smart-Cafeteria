using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartCafeteria.Data;
using SmartCafeteria.Models;
using SmartCafeteria.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SmartCafeteria.Controllers
{
    public class KitchenController : Controller
    {
        private readonly CafeteriaDbContext _db;
        private readonly NotificationService _notificationService;

        public KitchenController(CafeteriaDbContext db, NotificationService notificationService)
        {
            _db = db;
            _notificationService = notificationService;
        }

        // GET: Kitchen/Queue
        public async Task<IActionResult> Queue()
        {
            var activeOrders = await _db.Orders
                .Include(o => o.OrderItems)
                .Where(o => o.Status != "Cancelled")
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();

            var today = DateTime.UtcNow.Date;
            var completedToday = await _db.Orders
                .CountAsync(o => o.Status == "Completed" && o.CreatedAt >= today);

            var vm = new SmartKitchenQueueViewModel
            {
                ActiveOrders = activeOrders,
                TotalCompletedToday = completedToday
            };

            return View(vm);
        }

        // GET: Kitchen/QueueJson (For 10-second AJAX polling fallback)
        [HttpGet]
        public async Task<IActionResult> QueueJson()
        {
            var orders = await _db.Orders
                .Where(o => o.Status != "Cancelled")
                .OrderByDescending(o => o.CreatedAt)
                .Select(o => new { o.Id, o.OrderTicketNo, o.CustomerName, o.Status, o.PickupTime, o.TotalAmount })
                .ToListAsync();

            return Json(orders);
        }

        // POST: Kitchen/AdvanceStatus
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AdvanceStatus(int orderId, string nextStatus)
        {
            var order = await _db.Orders.FindAsync(orderId);
            if (order != null)
            {
                order.Status = nextStatus;
                await _db.SaveChangesAsync();

                // Send notification when order is ready for pickup
                if (nextStatus == "Ready")
                {
                    string message = $"Order #{order.OrderTicketNo} is ready for pickup.";
                    await _notificationService.NotifyUserAsync(order.CustomerId, message);
                }
                else if (nextStatus == "Completed")
                {
                    string message = $"Order #{order.OrderTicketNo} has been completed.";
                    await _notificationService.NotifyUserAsync(order.CustomerId, message);
                }

                await _notificationService.BroadcastOrderStatusUpdateAsync(order.Id, order.OrderTicketNo, nextStatus);

                TempData["SuccessMessage"] = $"Order #{order.OrderTicketNo} status updated to {nextStatus.ToUpper()}.";
            }

            return RedirectToAction("Queue");
        }

        // GET: Kitchen/Detail/5
        public async Task<IActionResult> Detail(int id)
        {
            var order = await _db.Orders
                .Include(o => o.OrderItems)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }
    }
}
