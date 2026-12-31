using Microsoft.EntityFrameworkCore;
using SmartCafeteria.Models;
using System;
using System.Security.Cryptography;
using System.Text;

namespace SmartCafeteria.Data
{
    public class CafeteriaDbContext : DbContext
    {
        public CafeteriaDbContext(DbContextOptions<CafeteriaDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; } = null!;
        public DbSet<MenuItem> MenuItems { get; set; } = null!;
        public DbSet<Order> Orders { get; set; } = null!;
        public DbSet<OrderItem> OrderItems { get; set; } = null!;
        public DbSet<Cart> Carts { get; set; } = null!;
        public DbSet<CartItem> CartItems { get; set; } = null!;
        public DbSet<Feedback> Feedbacks { get; set; } = null!;
        public DbSet<Notification> Notifications { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure decimal precision
            modelBuilder.Entity<MenuItem>()
                .Property(m => m.Price)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Order>()
                .Property(o => o.TotalAmount)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<OrderItem>()
                .Property(oi => oi.UnitPrice)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<CartItem>()
                .Property(ci => ci.UnitPrice)
                .HasColumnType("decimal(18,2)");

            // Seed Users
            var adminUser = new User
            {
                Id = 1,
                FullName = "Chief Cafeteria Administrator",
                Email = "admin@cafeteria.local",
                PasswordHash = HashPassword("AdminPass123!"),
                Role = "Admin",
                Status = "Approved",
                CreatedAt = DateTime.UtcNow.AddDays(-30)
            };

            var staff1 = new User
            {
                Id = 2,
                FullName = "Marcus Tan (Counter Staff)",
                Email = "marcus@cafeteria.local",
                PasswordHash = HashPassword("StaffPass123!"),
                Role = "Staff",
                Status = "Approved",
                CreatedAt = DateTime.UtcNow.AddDays(-14)
            };

            var staff2 = new User
            {
                Id = 3,
                FullName = "Siti Rahmah (Kitchen Staff)",
                Email = "siti@cafeteria.local",
                PasswordHash = HashPassword("StaffPass123!"),
                Role = "Staff",
                Status = "Approved",
                CreatedAt = DateTime.UtcNow.AddDays(-2)
            };

            var customer1 = new User
            {
                Id = 4,
                FullName = "Jane Doe (Customer)",
                Email = "jane.doe@cafeteria.local",
                PasswordHash = HashPassword("CustomerPass123!"),
                Role = "Customer",
                Status = "Approved",
                CreatedAt = DateTime.UtcNow.AddDays(-5)
            };

            modelBuilder.Entity<User>().HasData(adminUser, staff1, staff2, customer1);

            // Seed Menu Items
            modelBuilder.Entity<MenuItem>().HasData(
                new MenuItem
                {
                    Id = 1,
                    Name = "Classic Soft Boiled Eggs & Toast",
                    Category = "Breakfast",
                    Description = "Two kampung eggs cooked soft with buttered Hainan toast slices.",
                    Price = 4.50m,
                    IsAvailable = true,
                    ImageUrl = "https://images.unsplash.com/photo-1525351484163-7529414344d8?w=400",
                    CreatedAt = DateTime.UtcNow.AddDays(-20),
                    UpdatedAt = DateTime.UtcNow.AddDays(-20)
                },
                new MenuItem
                {
                    Id = 2,
                    Name = "Traditional Nasi Lemak Sambal",
                    Category = "Breakfast",
                    Description = "Fragrant coconut rice served with spicy sambal, anchovies, peanuts, and boiled egg.",
                    Price = 6.80m,
                    IsAvailable = true,
                    ImageUrl = "https://images.unsplash.com/photo-1626777552726-4a6b54c97e46?w=400",
                    CreatedAt = DateTime.UtcNow.AddDays(-20),
                    UpdatedAt = DateTime.UtcNow.AddDays(-20)
                },
                new MenuItem
                {
                    Id = 3,
                    Name = "Chicken Cutlet Rice with Gravy",
                    Category = "Mains",
                    Description = "Crispy panko-crusted chicken cutlet served over steamed rice with savory brown gravy.",
                    Price = 11.50m,
                    IsAvailable = true,
                    ImageUrl = "https://images.unsplash.com/photo-1562967914-608f82629710?w=400",
                    CreatedAt = DateTime.UtcNow.AddDays(-15),
                    UpdatedAt = DateTime.UtcNow.AddDays(-15)
                },
                new MenuItem
                {
                    Id = 4,
                    Name = "Hainanese Steamed Chicken Rice",
                    Category = "Mains",
                    Description = "Tender poached chicken with ginger chilli sauce and fragrant chicken rice.",
                    Price = 9.80m,
                    IsAvailable = true,
                    ImageUrl = "https://images.unsplash.com/photo-1512058564366-18510be2db19?w=400",
                    CreatedAt = DateTime.UtcNow.AddDays(-15),
                    UpdatedAt = DateTime.UtcNow.AddDays(-15)
                },
                new MenuItem
                {
                    Id = 5,
                    Name = "Beef Stew Ticket Special",
                    Category = "Mains",
                    Description = "Slow-braised beef brisket with carrots, potatoes, and thick reduction sauce.",
                    Price = 14.20m,
                    IsAvailable = false,
                    ImageUrl = "https://images.unsplash.com/photo-1534939561126-855b8675edd7?w=400",
                    CreatedAt = DateTime.UtcNow.AddDays(-10),
                    UpdatedAt = DateTime.UtcNow.AddDays(-10)
                },
                new MenuItem
                {
                    Id = 6,
                    Name = "Fresh Brewed Kopi O",
                    Category = "Beverages",
                    Description = "Traditional dark roasted coffee served hot with light cane sugar.",
                    Price = 2.20m,
                    IsAvailable = true,
                    ImageUrl = null,
                    CreatedAt = DateTime.UtcNow.AddDays(-20),
                    UpdatedAt = DateTime.UtcNow.AddDays(-20)
                },
                new MenuItem
                {
                    Id = 7,
                    Name = "Iced Teh Tarik",
                    Category = "Beverages",
                    Description = "Pulled black tea with condensed milk over crushed ice.",
                    Price = 2.80m,
                    IsAvailable = true,
                    ImageUrl = null,
                    CreatedAt = DateTime.UtcNow.AddDays(-20),
                    UpdatedAt = DateTime.UtcNow.AddDays(-20)
                },
                new MenuItem
                {
                    Id = 8,
                    Name = "Pandan Chiffon Slice",
                    Category = "Desserts",
                    Description = "Airy sponge cake infused with natural screwpine pandan juice.",
                    Price = 3.50m,
                    IsAvailable = true,
                    ImageUrl = null,
                    CreatedAt = DateTime.UtcNow.AddDays(-5),
                    UpdatedAt = DateTime.UtcNow.AddDays(-5)
                }
            );

            // Seed Orders
            modelBuilder.Entity<Order>().HasData(
                new Order { Id = 1, OrderTicketNo = "TKT-1001", CustomerId = 4, CustomerName = "Jane Doe", StaffId = 2, StaffName = "Marcus Tan", Status = "Completed", TotalAmount = 18.30m, PickupTime = DateTime.UtcNow.AddHours(-11), CreatedAt = DateTime.UtcNow.AddHours(-12) },
                new Order { Id = 2, OrderTicketNo = "TKT-1002", CustomerId = 4, CustomerName = "Jane Doe", StaffId = 2, StaffName = "Marcus Tan", Status = "Completed", TotalAmount = 9.80m, PickupTime = DateTime.UtcNow.AddHours(-9), CreatedAt = DateTime.UtcNow.AddHours(-10) },
                new Order { Id = 3, OrderTicketNo = "TKT-1003", CustomerId = 4, CustomerName = "Jane Doe", StaffId = 2, StaffName = "Marcus Tan", Status = "Completed", TotalAmount = 14.50m, PickupTime = DateTime.UtcNow.AddHours(-7), CreatedAt = DateTime.UtcNow.AddHours(-8) },
                new Order { Id = 4, OrderTicketNo = "TKT-1004", CustomerId = 4, CustomerName = "Jane Doe", StaffId = 2, StaffName = "Marcus Tan", Status = "Preparing", TotalAmount = 21.00m, PickupTime = DateTime.UtcNow.AddMinutes(30), CreatedAt = DateTime.UtcNow.AddHours(-2) },
                new Order { Id = 5, OrderTicketNo = "TKT-1005", CustomerId = 4, CustomerName = "Jane Doe", StaffId = 2, StaffName = "Marcus Tan", Status = "Pending", TotalAmount = 6.80m, PickupTime = DateTime.UtcNow.AddHours(1), CreatedAt = DateTime.UtcNow.AddMinutes(-45) }
            );

            // Seed Order Items
            modelBuilder.Entity<OrderItem>().HasData(
                new OrderItem { Id = 1, OrderId = 1, MenuItemId = 3, ItemName = "Chicken Cutlet Rice with Gravy", Quantity = 1, UnitPrice = 11.50m },
                new OrderItem { Id = 2, OrderId = 1, MenuItemId = 2, ItemName = "Traditional Nasi Lemak Sambal", Quantity = 1, UnitPrice = 6.80m },
                new OrderItem { Id = 3, OrderId = 2, MenuItemId = 4, ItemName = "Hainanese Steamed Chicken Rice", Quantity = 1, UnitPrice = 9.80m },
                new OrderItem { Id = 4, OrderId = 3, MenuItemId = 3, ItemName = "Chicken Cutlet Rice with Gravy", Quantity = 1, UnitPrice = 11.50m },
                new OrderItem { Id = 5, OrderId = 3, MenuItemId = 7, ItemName = "Iced Teh Tarik", Quantity = 1, UnitPrice = 2.80m },
                new OrderItem { Id = 6, OrderId = 4, MenuItemId = 3, ItemName = "Chicken Cutlet Rice with Gravy", Quantity = 1, UnitPrice = 11.50m },
                new OrderItem { Id = 7, OrderId = 4, MenuItemId = 4, ItemName = "Hainanese Steamed Chicken Rice", Quantity = 1, UnitPrice = 9.50m },
                new OrderItem { Id = 8, OrderId = 5, MenuItemId = 2, ItemName = "Traditional Nasi Lemak Sambal", Quantity = 1, UnitPrice = 6.80m }
            );

            // Seed Feedbacks
            modelBuilder.Entity<Feedback>().HasData(
                new Feedback { Id = 1, CustomerId = 4, CustomerName = "Jane Doe", MenuItemId = 3, OrderId = 1, Rating = 5, Comment = "Chicken cutlet was super crisp and gravy was rich!", CreatedAt = DateTime.UtcNow.AddHours(-10) },
                new Feedback { Id = 2, CustomerId = 4, CustomerName = "Jane Doe", MenuItemId = 4, OrderId = 2, Rating = 4, Comment = "Tender steamed chicken, chilli sauce had nice kick.", CreatedAt = DateTime.UtcNow.AddHours(-8) }
            );

            // Seed Notifications
            modelBuilder.Entity<Notification>().HasData(
                new Notification { Id = 1, UserId = 4, Message = "Order #TKT-1003 has been completed.", IsRead = true, CreatedAt = DateTime.UtcNow.AddHours(-7) },
                new Notification { Id = 2, UserId = 4, Message = "Order #TKT-1004 is confirmed and preparing.", IsRead = false, CreatedAt = DateTime.UtcNow.AddHours(-2) }
            );
        }

        public static string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }
    }
}

