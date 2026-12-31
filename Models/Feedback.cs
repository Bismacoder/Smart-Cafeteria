using System;
using System.ComponentModel.DataAnnotations;

namespace SmartCafeteria.Models
{
    public class Feedback
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }

        [StringLength(100)]
        public string CustomerName { get; set; } = string.Empty;

        public int MenuItemId { get; set; }
        public int OrderId { get; set; }

        [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5.")]
        public int Rating { get; set; } // 1 to 5 numeric scale

        [StringLength(500, ErrorMessage = "Comment cannot exceed 500 characters.")]
        public string? Comment { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public MenuItem? MenuItem { get; set; }
    }
}
