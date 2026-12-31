using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartCafeteria.Data;
using SmartCafeteria.Models;

namespace SmartCafeteria.Controllers
{
    public class StaffController : Controller
    {
        private readonly CafeteriaDbContext _db;

        public StaffController(CafeteriaDbContext db)
        {
            _db = db;
        }

        // GET: Staff/Index (Menu Board View)
        public async Task<IActionResult> Index(string? category, string? search)
        {
            var query = _db.MenuItems.AsQueryable();

            if (!string.IsNullOrWhiteSpace(category))
            {
                query = query.Where(m => m.Category.ToLower() == category.ToLower());
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(m => m.Name.ToLower().Contains(search.ToLower()) || m.Description.ToLower().Contains(search.ToLower()));
            }

            var items = await query.OrderBy(m => m.Category).ThenBy(m => m.Name).ToListAsync();
            
            ViewBag.SelectedCategory = category ?? "All";
            ViewBag.SearchTerm = search ?? "";
            ViewBag.Categories = new List<string> { "Breakfast", "Mains", "Beverages", "Desserts" };

            return View(items);
        }

        // GET: Staff/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View(new MenuItemFormViewModel());
        }

        // POST: Staff/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MenuItemFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var item = new MenuItem
            {
                Name = model.Name.Trim(),
                Category = model.Category,
                Description = model.Description?.Trim() ?? string.Empty,
                Price = model.Price,
                IsAvailable = model.IsAvailable,
                ImageUrl = string.IsNullOrWhiteSpace(model.ImageUrl) ? null : model.ImageUrl.Trim(),
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _db.MenuItems.Add(item);
            await _db.SaveChangesAsync();

            TempData["SuccessMessage"] = "Item saved";
            return RedirectToAction("Index");
        }

        // GET: Staff/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var item = await _db.MenuItems.FindAsync(id);
            if (item == null)
            {
                return NotFound();
            }

            var vm = new MenuItemFormViewModel
            {
                Id = item.Id,
                Name = item.Name,
                Category = item.Category,
                Description = item.Description,
                Price = item.Price,
                IsAvailable = item.IsAvailable,
                ImageUrl = item.ImageUrl
            };

            return View(vm);
        }

        // POST: Staff/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, MenuItemFormViewModel model)
        {
            if (id != model.Id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var item = await _db.MenuItems.FindAsync(id);
            if (item == null)
            {
                return NotFound();
            }

            item.Name = model.Name.Trim();
            item.Category = model.Category;
            item.Description = model.Description?.Trim() ?? string.Empty;
            item.Price = model.Price;
            item.IsAvailable = model.IsAvailable;
            item.ImageUrl = string.IsNullOrWhiteSpace(model.ImageUrl) ? null : model.ImageUrl.Trim();
            item.UpdatedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync();

            TempData["SuccessMessage"] = "Item saved";
            return RedirectToAction("Index");
        }

        // GET: Staff/Delete/5
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _db.MenuItems.FindAsync(id);
            if (item == null)
            {
                return NotFound();
            }

            return View(item);
        }

        // POST: Staff/DeleteConfirmed/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var item = await _db.MenuItems.FindAsync(id);
            if (item != null)
            {
                _db.MenuItems.Remove(item);
                await _db.SaveChangesAsync();
                TempData["SuccessMessage"] = "Item deleted";
            }

            return RedirectToAction("Index");
        }

        // POST: Staff/ToggleAvailability/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleAvailability(int id, string returnUrl)
        {
            var item = await _db.MenuItems.FindAsync(id);
            if (item != null)
            {
                item.IsAvailable = !item.IsAvailable;
                item.UpdatedAt = DateTime.UtcNow;
                await _db.SaveChangesAsync();

                TempData["SuccessMessage"] = item.IsAvailable ? "Status updated to Available" : "Status updated to Unavailable";
            }

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return RedirectToAction("Index");
        }
    }
}
