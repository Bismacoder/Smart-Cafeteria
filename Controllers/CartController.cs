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
    public class CartController : Controller
    {
        private readonly CafeteriaDbContext _db;

        public CartController(CafeteriaDbContext db)
        {
            _db = db;
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(userIdClaim, out int id) ? id : 0;
        }

        private async Task<Cart> GetOrCreateCartAsync(int userId)
        {
            var cart = await _db.Carts
                .Include(c => c.Items)
                .ThenInclude(i => i.MenuItem)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null)
            {
                cart = new Cart
                {
                    UserId = userId,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };
                _db.Carts.Add(cart);
                await _db.SaveChangesAsync();
            }

            return cart;
        }

        // GET: Cart/Index
        public async Task<IActionResult> Index()
        {
            int userId = GetCurrentUserId();
            var cart = await GetOrCreateCartAsync(userId);
            var cartItems = cart.Items.ToList();
            var totalAmount = cartItems.Sum(ci => ci.UnitPrice * ci.Quantity);

            var vm = new CartViewModel
            {
                CartItems = cartItems,
                TotalAmount = totalAmount
            };

            return View(vm);
        }

        // POST: Cart/AddToCart
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddToCart(int menuItemId, int quantity = 1, string? returnUrl = null)
        {
            int userId = GetCurrentUserId();
            var menuItem = await _db.MenuItems.FindAsync(menuItemId);

            if (menuItem == null)
            {
                TempData["ErrorMessage"] = "The requested menu item could not be found.";
                return RedirectToAction("Index", "Menu");
            }

            // STRICT SERVER-SIDE ENFORCEMENT: Unavailable items cannot be added to cart
            if (!menuItem.IsAvailable)
            {
                TempData["ErrorMessage"] = $"'{menuItem.Name}' is currently unavailable for order and cannot be added to cart.";
                return Redirect(returnUrl ?? Url.Action("Index", "Menu")!);
            }

            var cart = await GetOrCreateCartAsync(userId);
            var cartItem = cart.Items.FirstOrDefault(ci => ci.MenuItemId == menuItemId);

            if (cartItem != null)
            {
                cartItem.Quantity += quantity;
            }
            else
            {
                cartItem = new CartItem
                {
                    CartId = cart.Id,
                    MenuItemId = menuItemId,
                    Quantity = quantity,
                    UnitPrice = menuItem.Price
                };
                _db.CartItems.Add(cartItem);
            }

            cart.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Added '{menuItem.Name}' to cart.";
            
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return RedirectToAction("Index");
        }

        // POST: Cart/UpdateQuantity
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateQuantity(int cartItemId, int change)
        {
            int userId = GetCurrentUserId();
            var cart = await GetOrCreateCartAsync(userId);
            var item = cart.Items.FirstOrDefault(ci => ci.Id == cartItemId);

            if (item != null)
            {
                item.Quantity += change;
                if (item.Quantity <= 0)
                {
                    _db.CartItems.Remove(item);
                }
                cart.UpdatedAt = DateTime.UtcNow;
                await _db.SaveChangesAsync();
                TempData["SuccessMessage"] = "Cart updated.";
            }

            return RedirectToAction("Index");
        }

        // POST: Cart/RemoveItem
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveItem(int cartItemId)
        {
            int userId = GetCurrentUserId();
            var cart = await GetOrCreateCartAsync(userId);
            var item = cart.Items.FirstOrDefault(ci => ci.Id == cartItemId);

            if (item != null)
            {
                _db.CartItems.Remove(item);
                cart.UpdatedAt = DateTime.UtcNow;
                await _db.SaveChangesAsync();
                TempData["SuccessMessage"] = "Item removed from cart.";
            }

            return RedirectToAction("Index");
        }
    }
}
