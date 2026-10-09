using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using ECommerce.Domain.Models;

namespace ECommerce.Application.Data {
    public class AppDBContext(DbContextOptions<AppDBContext> options) : DbContext(options) {
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<OrderStatus> OrderStatuses { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<PaymentMethod> PaymentMethods { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder) {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Clothing" },
                new Category { Id = 2, Name = "Books" },
                new Category { Id = 3, Name = "Electronics" }
            );

            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "T-Shirt", Price = 19.99m, StockQuantity = 100, CategoryId = 1 },
                new Product { Id = 2, Name = "Jeans", Price = 49.99m, StockQuantity = 50, CategoryId = 1 },
                new Product { Id = 3, Name = "Novel", Price = 14.99m, StockQuantity = 150, CategoryId = 2 },
                new Product { Id = 4, Name = "Smartphone", Price = 699.99m, StockQuantity = 40, CategoryId = 3 },
                new Product { Id = 5, Name = "Laptop", Price = 899.99m, StockQuantity = 25, CategoryId = 3 }
            );

            modelBuilder.Entity<OrderStatus>().HasData(
                new OrderStatus { Id = 1, Name = "Processing" },
                new OrderStatus { Id = 2, Name = "Shipped" },
                new OrderStatus { Id = 3, Name = "Delivered" },
                new OrderStatus { Id = 4, Name = "Cancelled" }
            );

            modelBuilder.Entity<PaymentMethod>().HasData(
                new PaymentMethod { Id = 1, Name = "Credit Card" },
                new PaymentMethod { Id = 2, Name = "Debit Card" },
                new PaymentMethod { Id = 3, Name = "Net Banking" },
                new PaymentMethod { Id = 4, Name = "Cash on Delivery" }
            );

            modelBuilder.Entity<User>()
                .Property(u => u.Role)
                .HasConversion<string>();
        }
    }
}
