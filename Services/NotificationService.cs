using Microsoft.AspNetCore.SignalR;
using SmartCafeteria.Data;
using SmartCafeteria.Hubs;
using SmartCafeteria.Models;

namespace SmartCafeteria.Services
{
    public class NotificationService
    {
        private readonly CafeteriaDbContext _db;
        private readonly IHubContext<CafeteriaHub> _hubContext;

        public NotificationService(CafeteriaDbContext db, IHubContext<CafeteriaHub> hubContext)
        {
            _db = db;
            _hubContext = hubContext;
        }

        public async Task NotifyUserAsync(int userId, string message)
        {
            var notification = new Notification
            {
                UserId = userId,
                Message = message,
                IsRead = false,
                CreatedAt = DateTime.UtcNow
            };

            _db.Notifications.Add(notification);
            await _db.SaveChangesAsync();

            await _hubContext.Clients.All.SendAsync("NotificationReceived", new { userId, message, notificationId = notification.Id });
        }

        public async Task BroadcastOrderStatusUpdateAsync(int orderId, string ticketNo, string newStatus)
        {
            await _hubContext.Clients.Group($"order-{orderId}").SendAsync("OrderStatusUpdated", new { orderId, ticketNo, status = newStatus });
            await _hubContext.Clients.Group("kitchen-queue").SendAsync("KitchenQueueUpdated", new { orderId, ticketNo, status = newStatus });
        }
    }
}
