using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SmartCafeteria.Models
{
    public class StaffRegisterViewModel
    {
        [Required(ErrorMessage = "Full name is required.")]
        [StringLength(100, ErrorMessage = "Full name cannot exceed 100 characters.")]
        [Display(Name = "FULL NAME")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Work email is required.")]
        [EmailAddress(ErrorMessage = "Enter a valid work email address.")]
        [Display(Name = "WORK EMAIL ADDRESS")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required.")]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters.")]
        [DataType(DataType.Password)]
        [Display(Name = "ACCOUNT PASSWORD")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Confirm password is required.")]
        [Compare("Password", ErrorMessage = "Passwords do not match.")]
        [DataType(DataType.Password)]
        [Display(Name = "CONFIRM PASSWORD")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }

    public class CustomerRegisterViewModel
    {
        [Required(ErrorMessage = "Full name is required.")]
        [StringLength(100, ErrorMessage = "Full name cannot exceed 100 characters.")]
        [Display(Name = "FULL NAME")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email address is required.")]
        [EmailAddress(ErrorMessage = "Enter a valid email address.")]
        [Display(Name = "EMAIL ADDRESS")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required.")]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters.")]
        [DataType(DataType.Password)]
        [Display(Name = "ACCOUNT PASSWORD")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Confirm password is required.")]
        [Compare("Password", ErrorMessage = "Passwords do not match.")]
        [DataType(DataType.Password)]
        [Display(Name = "CONFIRM PASSWORD")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }

    public class StaffLoginViewModel
    {
        [Required(ErrorMessage = "Work email is required.")]
        [EmailAddress(ErrorMessage = "Enter a valid email address.")]
        [Display(Name = "WORK EMAIL ADDRESS")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required.")]
        [DataType(DataType.Password)]
        [Display(Name = "ACCOUNT PASSWORD")]
        public string Password { get; set; } = string.Empty;
    }

    public class CustomerLoginViewModel
    {
        [Required(ErrorMessage = "Email address is required.")]
        [EmailAddress(ErrorMessage = "Enter a valid email address.")]
        [Display(Name = "EMAIL ADDRESS")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required.")]
        [DataType(DataType.Password)]
        [Display(Name = "ACCOUNT PASSWORD")]
        public string Password { get; set; } = string.Empty;
    }

    public class AdminLoginViewModel
    {
        [Required(ErrorMessage = "Admin email is required.")]
        [EmailAddress(ErrorMessage = "Enter a valid admin email address.")]
        [Display(Name = "ADMINISTRATOR EMAIL")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required.")]
        [DataType(DataType.Password)]
        [Display(Name = "ADMINISTRATOR PASSWORD")]
        public string Password { get; set; } = string.Empty;
    }

    public class MenuItemFormViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Item name is required.")]
        [StringLength(120, ErrorMessage = "Item name cannot exceed 120 characters.")]
        [Display(Name = "ITEM NAME")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Category is required.")]
        [Display(Name = "CATEGORY")]
        public string Category { get; set; } = "Mains";

        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
        [Display(Name = "ITEM DESCRIPTION")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Price is required.")]
        [Range(0.01, 10000.00, ErrorMessage = "Enter a price greater than 0.00.")]
        [Display(Name = "PRICE (PRICE IN MONO)")]
        public decimal Price { get; set; }

        [Display(Name = "AVAILABLE FOR ORDER")]
        public bool IsAvailable { get; set; } = true;

        [Display(Name = "IMAGE URL (OPTIONAL)")]
        public string? ImageUrl { get; set; }
    }

    public class AdminStatsViewModel
    {
        public int TotalStaff { get; set; }
        public int TotalMenuItems { get; set; }
        public int TotalOrders { get; set; }
        public int PendingOrders { get; set; }
        public int CompletedOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public string PeakOrderingHour { get; set; } = "12:00 PM - 1:30 PM";
        public string MostPopularItemName { get; set; } = "Hainanese Chicken Rice";
        public int AverageFulfillmentMins { get; set; } = 8;
        public Dictionary<string, int> CategorySalesBreakdown { get; set; } = new Dictionary<string, int>();
    }

    public class MenuBrowseItemViewModel
    {
        public MenuItem MenuItem { get; set; } = null!;
        public int TotalOrdersCount { get; set; }
        public double AverageRating { get; set; }
        public int TotalRatingsCount { get; set; }
        public int EstimatedPrepMins { get; set; } = 8;
        public string SmartTag { get; set; } = string.Empty; // e.g. "Chef's Special", "Quick Prep", "Top Rated"
        public bool IsBudgetFriendly => MenuItem.Price < 5.00m;
    }

    public class SmartKitchenRushViewModel
    {
        public string RushLevel { get; set; } = "Low"; // "Low", "Moderate", "Peak"
        public string EstimatedWaitDisplay { get; set; } = "5 - 8 mins";
        public int ActiveOrdersInQueue { get; set; }
        public string RushColorClass { get; set; } = "rush-low"; // "rush-low", "rush-medium", "rush-high"
        public string Advisory { get; set; } = "Kitchen operating at optimal capacity. Fast pickup!";
    }

    public class SmartPickItemViewModel
    {
        public MenuItem MenuItem { get; set; } = null!;
        public string BadgeText { get; set; } = "Chef's Pick";
        public string RecommendationReason { get; set; } = string.Empty;
        public int EstimatedPrepMins { get; set; } = 8;
        public double AverageRating { get; set; }
    }

    public class SmartComboSuggestionViewModel
    {
        public MenuItem Item { get; set; } = null!;
        public string PairingReason { get; set; } = "Frequently paired with your meal";
        public decimal SpecialComboPrice { get; set; }
    }

    public class MenuBrowseViewModel
    {
        public List<MenuBrowseItemViewModel> Items { get; set; } = new List<MenuBrowseItemViewModel>();
        public string SelectedCategory { get; set; } = "All";
        public string SortBy { get; set; } = "default";
        public string SearchKeyword { get; set; } = string.Empty;
        public string QuickFilter { get; set; } = "all"; // "all", "budget", "fast", "top_rated", "chef_special"
        public List<string> Categories { get; set; } = new List<string>();
        
        // Smart Enhancements
        public string GreetingTitle { get; set; } = "Welcome to Smart Cafeteria";
        public string GreetingSubtitle { get; set; } = "AI-assisted menu ordering & real-time kitchen tracking";
        public string CurrentMealPeriod { get; set; } = "All Day";
        public List<SmartPickItemViewModel> SmartPicks { get; set; } = new List<SmartPickItemViewModel>();
        public SmartKitchenRushViewModel KitchenRush { get; set; } = new SmartKitchenRushViewModel();
        public MenuItem? QuickReorderItem { get; set; }
    }

    public class CartViewModel
    {
        public List<CartItem> CartItems { get; set; } = new List<CartItem>();
        public decimal TotalAmount { get; set; }
        public SmartKitchenRushViewModel KitchenRush { get; set; } = new SmartKitchenRushViewModel();
        public List<SmartComboSuggestionViewModel> SmartCombos { get; set; } = new List<SmartComboSuggestionViewModel>();
    }

    public class CheckoutViewModel
    {
        [Required(ErrorMessage = "Pickup time slot selection is required.")]
        [Display(Name = "PICKUP TIME SLOT (FUTURE SLOTS ONLY)")]
        public string SelectedTimeSlot { get; set; } = string.Empty;

        public List<CartItem> CartItems { get; set; } = new List<CartItem>();
        public decimal TotalAmount { get; set; }
        public List<string> AvailableTimeSlots { get; set; } = new List<string>();
        public SmartKitchenRushViewModel KitchenRush { get; set; } = new SmartKitchenRushViewModel();
        public string SuggestedTimeSlot { get; set; } = string.Empty;
    }

    public class RateItemViewModel
    {
        public int OrderId { get; set; }
        public string OrderTicketNo { get; set; } = string.Empty;
        public int MenuItemId { get; set; }
        public string MenuItemName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select a rating score between 1 and 5.")]
        [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5.")]
        [Display(Name = "SCORE (1 TO 5 SCALE)")]
        public int Rating { get; set; } = 5;

        [StringLength(500, ErrorMessage = "Comment cannot exceed 500 characters.")]
        [Display(Name = "OPTIONAL FEEDBACK COMMENT")]
        public string? Comment { get; set; }
    }

    public class SmartBatchSuggestionViewModel
    {
        public string ItemName { get; set; } = string.Empty;
        public int TotalQuantity { get; set; }
        public string Category { get; set; } = string.Empty;
        public int EstimatedMinutesSaved { get; set; }
        public List<string> OrderTickets { get; set; } = new List<string>();
    }

    public class SmartKitchenQueueViewModel
    {
        public List<Order> ActiveOrders { get; set; } = new List<Order>();
        public SmartKitchenRushViewModel KitchenRush { get; set; } = new SmartKitchenRushViewModel();
        public List<SmartBatchSuggestionViewModel> BatchSuggestions { get; set; } = new List<SmartBatchSuggestionViewModel>();
        public int TotalCompletedToday { get; set; }
        public int AverageFulfillmentMins { get; set; } = 8;
    }

    public class SmartCustomerInsightsViewModel
    {
        public string CustomerName { get; set; } = string.Empty;
        public int TotalOrdersPlaced { get; set; }
        public decimal TotalSpent { get; set; }
        public decimal AverageOrderValue { get; set; }
        public string FavoriteItemName { get; set; } = "None";
        public int FavoriteItemCount { get; set; }
        public string FavoriteCategory { get; set; } = "Mains";
        public string DietInsight { get; set; } = "Balanced Explorer";
        public List<MenuItem> RecommendedForYou { get; set; } = new List<MenuItem>();
        public List<Order> RecentOrders { get; set; } = new List<Order>();
    }
}
