using System;
using System.ComponentModel.DataAnnotations;

namespace SmartCafeteria.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string Role { get; set; } = "Customer"; // "Admin", "Staff", "Customer"

        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "Approved"; // "Pending", "Approved", "Deactivated"

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
