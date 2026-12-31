using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartCafeteria.Data;
using SmartCafeteria.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SmartCafeteria.Controllers
{
    public class MenuController : Controller
    {
        private readonly CafeteriaDbContext _db;

        public MenuController(CafeteriaDbContext db)
        {
            _db = db;
        }

        // GET: Menu/Index
        public async Task<IActionResult> Index(string? category, string? search, string? sortBy)
        {
            var allDbItems = await _db.MenuItems.ToListAsync();

            // Order counts & feedback ratings for sorting
            var orderCounts = await _db.OrderItems
                .GroupBy(oi => oi.MenuItemId)
                .Select(g => new { MenuItemId = g.Key, TotalCount = g.Sum(oi => oi.Quantity) })
                .ToDictionaryAsync(x => x.MenuItemId, x => x.TotalCount);

            var ratings = await _db.Feedbacks
                .GroupBy(f => f.MenuItemId)
                .Select(g => new { MenuItemId = g.Key, AvgRating = g.Average(f => f.Rating), Count = g.Count() })
                .ToDictionaryAsync(x => x.MenuItemId, x => new { x.AvgRating, x.Count });

            // Map to view models
            var browseItems = allDbItems.Select(m =>
            {
                var count = orderCounts.ContainsKey(m.Id) ? orderCounts[m.Id] : 0;
                var avgRate = ratings.ContainsKey(m.Id) ? ratings[m.Id].AvgRating : 0.0;
                var totalRate = ratings.ContainsKey(m.Id) ? ratings[m.Id].Count : 0;

                return new MenuBrowseItemViewModel
                {
                    MenuItem = m,
                    TotalOrdersCount = count,
                    AverageRating = avgRate,
                    TotalRatingsCount = totalRate
                };
            }).ToList();

            // Filter Query
            var filteredItems = browseItems.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(category) && category != "All")
            {
                filteredItems = filteredItems.Where(m => m.MenuItem.Category.Equals(category, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim().ToLower();
                filteredItems = filteredItems.Where(m => 
                    m.MenuItem.Name.ToLower().Contains(s) || 
                    m.MenuItem.Description.ToLower().Contains(s) || 
                    m.MenuItem.Category.ToLower().Contains(s));
            }

            // Sort
            switch (sortBy)
            {
                case "price_asc":
                    filteredItems = filteredItems.OrderBy(x => x.MenuItem.Price);
                    break;
                case "price_desc":
                    filteredItems = filteredItems.OrderByDescending(x => x.MenuItem.Price);
                    break;
                case "popularity":
                    filteredItems = filteredItems.OrderByDescending(x => x.TotalOrdersCount).ThenBy(x => x.MenuItem.Name);
                    break;
                case "rating":
                    filteredItems = filteredItems.OrderByDescending(x => x.AverageRating).ThenByDescending(x => x.TotalRatingsCount);
                    break;
                default:
                    filteredItems = filteredItems.OrderBy(x => x.MenuItem.Category).ThenBy(x => x.MenuItem.Name);
                    break;
            }

            var viewModel = new MenuBrowseViewModel
            {
                Items = filteredItems.ToList(),
                SelectedCategory = category ?? "All",
                SortBy = sortBy ?? "default",
                SearchKeyword = search ?? string.Empty,
                Categories = new List<string> { "Breakfast", "Mains", "Beverages", "Desserts" }
            };

            return View(viewModel);
        }
    }
}
