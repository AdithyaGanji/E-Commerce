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
        public DbSet<RefreshToken> RefreshTokens { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder) {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Clothing" },
                new Category { Id = 2, Name = "Books" },
                new Category { Id = 3, Name = "Electronics" },
                new Category { Id = 4, Name = "Home & Kitchen" },
                new Category { Id = 5, Name = "Sports" },
                new Category { Id = 6, Name = "Beauty" }
            );

            modelBuilder.Entity<Product>().HasData(
                // Clothing
                new Product {
                    Id = 1,
                    Name = "T-Shirt",
                    Description = "Comfortable everyday T-shirt made for casual wear and easy styling.",
                    Price = 19.99m,
                    StockQuantity = 100,
                    CategoryId = 1,
                    ImageURL = "https://m.media-amazon.com/images/I/61HDLkKA2CL._AC_UL320_.jpg"
                },
                new Product {
                    Id = 2,
                    Name = "Hooded Sweatshirt",
                    Description = "Soft hooded sweatshirt offering a warm, relaxed fit for everyday comfort.",
                    Price = 39.99m,
                    StockQuantity = 75,
                    CategoryId = 1,
                    ImageURL = "https://m.media-amazon.com/images/I/81CTdXTkETL._AC_UL320_.jpg"
                },
                new Product {
                    Id = 3,
                    Name = "Denim Jacket",
                    Description = "Classic denim jacket that adds a versatile layer to casual outfits.",
                    Price = 79.99m,
                    StockQuantity = 35,
                    CategoryId = 1,
                    ImageURL = "https://m.media-amazon.com/images/I/71e9EcsXkhL._AC_UL320_.jpg"
                },
                new Product {
                    Id = 4,
                    Name = "Leather Belt",
                    Description = "Everyday leather belt designed to complement both casual and formal looks.",
                    Price = 24.99m,
                    StockQuantity = 90,
                    CategoryId = 1,
                    ImageURL = "https://m.media-amazon.com/images/I/71QTUucV5mL._AC_UL320_.jpg"
                },
                new Product {
                    Id = 5,
                    Name = "Baseball Cap",
                    Description = "Adjustable baseball cap providing a sporty style and shade for outdoor use.",
                    Price = 18.99m,
                    StockQuantity = 80,
                    CategoryId = 1,
                    ImageURL = "https://m.media-amazon.com/images/I/719AL4uk7KL._AC_UL320_.jpg"
                },
                new Product {
                    Id = 6,
                    Name = "Formal Blazer",
                    Description = "Smart formal blazer suitable for office wear, events, and special occasions.",
                    Price = 119.99m,
                    StockQuantity = 20,
                    CategoryId = 1,
                    ImageURL = "https://m.media-amazon.com/images/I/51EJ9ciX16L._AC_UL320_.jpg"
                },
                new Product {
                    Id = 7,
                    Name = "Cotton Socks",
                    Description = "Comfortable cotton socks designed for everyday use and a soft feel.",
                    Price = 9.99m,
                    StockQuantity = 150,
                    CategoryId = 1,
                    ImageURL = "https://m.media-amazon.com/images/I/81IDE76aVbL._AC_UL320_.jpg"
                },

                // Books
                new Product {
                    Id = 8,
                    Name = "Novel",
                    Description = "An engaging novel for readers looking for an enjoyable story to get lost in.",
                    Price = 14.99m,
                    StockQuantity = 150,
                    CategoryId = 2,
                    ImageURL = "https://m.media-amazon.com/images/I/81GDiR3g2NL._AC_UL320_.jpg"
                },
                new Product {
                    Id = 9,
                    Name = "Mystery Thriller",
                    Description = "A suspenseful mystery thriller filled with twists, clues, and unexpected turns.",
                    Price = 16.99m,
                    StockQuantity = 90,
                    CategoryId = 2,
                    ImageURL = "https://m.media-amazon.com/images/I/81cL29Eol6L._AC_UL320_.jpg"
                },
                new Product {
                    Id = 10,
                    Name = "Science Fiction Classic",
                    Description = "A science fiction classic exploring imaginative worlds and futuristic ideas.",
                    Price = 18.99m,
                    StockQuantity = 70,
                    CategoryId = 2,
                    ImageURL = "https://m.media-amazon.com/images/I/71AVmBcnKlL._AC_UY218_.jpg"
                },
                new Product {
                    Id = 11,
                    Name = "Cookbook",
                    Description = "A practical cookbook with recipes and inspiration for preparing meals at home.",
                    Price = 24.99m,
                    StockQuantity = 55,
                    CategoryId = 2,
                    ImageURL = "https://m.media-amazon.com/images/I/81c8Wt86RUL._AC_UL320_.jpg"
                },
                new Product {
                    Id = 12,
                    Name = "Travel Guide",
                    Description = "A travel guide offering useful ideas and information for planning a trip.",
                    Price = 21.99m,
                    StockQuantity = 40,
                    CategoryId = 2,
                    ImageURL = "https://m.media-amazon.com/images/I/91lylDWrqpL._AC_UL320_.jpg"
                },
                new Product {
                    Id = 13,
                    Name = "Programming Handbook",
                    Description = "A programming handbook covering useful concepts and techniques for developers.",
                    Price = 39.99m,
                    StockQuantity = 45,
                    CategoryId = 2,
                    ImageURL = "https://m.media-amazon.com/images/I/71NkGa4C5uL._AC_UY218_.jpg"
                },
                new Product {
                    Id = 14,
                    Name = "Personal Finance Guide",
                    Description = "A personal finance guide with practical ideas for budgeting, saving, and managing money.",
                    Price = 22.99m,
                    StockQuantity = 60,
                    CategoryId = 2,
                    ImageURL = "https://m.media-amazon.com/images/I/61yaBmyMceL._AC_UY218_.jpg"
                },

                // Electronics
                new Product {
                    Id = 15,
                    Name = "Smartphone",
                    Description = "A versatile smartphone for communication, apps, photography, and everyday tasks.",
                    Price = 699.99m,
                    StockQuantity = 40,
                    CategoryId = 3,
                    ImageURL = "https://m.media-amazon.com/images/I/61w-1c1nOzL._AC_UY218_.jpg"
                },
                new Product {
                    Id = 16,
                    Name = "Laptop",
                    Description = "A laptop suited to work, study, browsing, and everyday computing.",
                    Price = 899.99m,
                    StockQuantity = 25,
                    CategoryId = 3,
                    ImageURL = "https://m.media-amazon.com/images/I/71LJOnsrP7L._AC_UY218_.jpg"
                },
                new Product {
                    Id = 17,
                    Name = "Wireless Headphones",
                    Description = "Wireless headphones for convenient listening to music, calls, and other audio.",
                    Price = 129.99m,
                    StockQuantity = 75,
                    CategoryId = 3,
                    ImageURL = "https://m.media-amazon.com/images/I/71XBzSvq-NL._AC_UY218_.jpg"
                },
                new Product {
                    Id = 18,
                    Name = "Smartwatch",
                    Description = "A smartwatch that helps you check notifications and track everyday activity.",
                    Price = 199.99m,
                    StockQuantity = 50,
                    CategoryId = 3,
                    ImageURL = "https://m.media-amazon.com/images/I/61eLhGc40TL._AC_UY218_.jpg"
                },
                new Product {
                    Id = 19,
                    Name = "Bluetooth Speaker",
                    Description = "A Bluetooth speaker for portable wireless audio at home or on the go.",
                    Price = 79.99m,
                    StockQuantity = 85,
                    CategoryId = 3,
                    ImageURL = "https://m.media-amazon.com/images/I/71izIXUYy0L._AC_UY218_.jpg"
                },
                new Product {
                    Id = 20,
                    Name = "Wireless Keyboard",
                    Description = "A wireless keyboard that keeps your desk setup tidy and convenient.",
                    Price = 59.99m,
                    StockQuantity = 65,
                    CategoryId = 3,
                    ImageURL = "https://m.media-amazon.com/images/I/71ncSOmlNBL._AC_UY218_.jpg"
                },
                new Product {
                    Id = 21,
                    Name = "Computer Mouse",
                    Description = "A computer mouse designed for comfortable, precise everyday navigation.",
                    Price = 29.99m,
                    StockQuantity = 120,
                    CategoryId = 3,
                    ImageURL = "https://m.media-amazon.com/images/I/518Hsrn8n1L._AC_UY218_.jpg"
                },

                // Home & Kitchen
                new Product {
                    Id = 22,
                    Name = "Ceramic Dinner Set",
                    Description = "A ceramic dinner set for serving meals at family dinners and gatherings.",
                    Price = 64.99m,
                    StockQuantity = 35,
                    CategoryId = 4,
                    ImageURL = "https://m.media-amazon.com/images/I/81hi1HO1oLL._AC_UL320_.jpg"
                },
                new Product {
                    Id = 23,
                    Name = "Stainless Steel Cookware Set",
                    Description = "A stainless steel cookware set for preparing a variety of everyday dishes.",
                    Price = 119.99m,
                    StockQuantity = 25,
                    CategoryId = 4,
                    ImageURL = "https://m.media-amazon.com/images/I/61UOG9dfk0L._AC_UL320_.jpg"
                },
                new Product {
                    Id = 24,
                    Name = "Electric Coffee Maker",
                    Description = "An electric coffee maker for conveniently brewing coffee at home.",
                    Price = 89.99m,
                    StockQuantity = 45,
                    CategoryId = 4,
                    ImageURL = "https://m.media-amazon.com/images/I/71AHIIU8PQL._AC_UL320_.jpg"
                },
                new Product {
                    Id = 25,
                    Name = "Bamboo Cutting Board",
                    Description = "A durable bamboo cutting board for everyday food preparation in the kitchen.",
                    Price = 24.99m,
                    StockQuantity = 70,
                    CategoryId = 4,
                    ImageURL = "https://m.media-amazon.com/images/I/61cn-ko9iqL._AC_UL320_.jpg"
                },
                new Product {
                    Id = 26,
                    Name = "Table Lamp",
                    Description = "A table lamp that provides focused lighting for reading, work, or relaxing.",
                    Price = 39.99m,
                    StockQuantity = 55,
                    CategoryId = 4,
                    ImageURL = "https://m.media-amazon.com/images/I/71Xa0fzUiGL._AC_UL320_.jpg"
                },
                new Product {
                    Id = 27,
                    Name = "Cotton Bed Sheets",
                    Description = "Soft cotton bed sheets designed to add comfort to your bedroom.",
                    Price = 49.99m,
                    StockQuantity = 60,
                    CategoryId = 4,
                    ImageURL = "https://m.media-amazon.com/images/I/618HN5QBitL._AC_UL320_.jpg"
                },
                new Product {
                    Id = 28,
                    Name = "Non-Stick Frying Pan",
                    Description = "A non-stick frying pan that helps make cooking and cleanup easier.",
                    Price = 32.99m,
                    StockQuantity = 50,
                    CategoryId = 4,
                    ImageURL = "https://m.media-amazon.com/images/I/71ucBezDfUL._AC_UL320_.jpg"
                },

                // Sports
                new Product {
                    Id = 29,
                    Name = "Yoga Mat",
                    Description = "A yoga mat providing a comfortable surface for stretching, yoga, and workouts.",
                    Price = 29.99m,
                    StockQuantity = 75,
                    CategoryId = 5,
                    ImageURL = "https://m.media-amazon.com/images/I/61KZlPKYscL._AC_UL320_.jpg"
                },
                new Product {
                    Id = 30,
                    Name = "Cycling Helmet",
                    Description = "A cycling helmet designed to provide head protection while riding.",
                    Price = 44.99m,
                    StockQuantity = 55,
                    CategoryId = 5,
                    ImageURL = "https://m.media-amazon.com/images/I/61So05KTpwL._AC_UL320_.jpg"
                },
                new Product {
                    Id = 31,
                    Name = "Dumbbell Set",
                    Description = "A dumbbell set for strength training and a variety of home workouts.",
                    Price = 74.99m,
                    StockQuantity = 35,
                    CategoryId = 5,
                    ImageURL = "https://m.media-amazon.com/images/I/61wYPvUPq6L._AC_UL320_.jpg"
                },
                new Product {
                    Id = 32,
                    Name = "Football",
                    Description = "A football suitable for practice, casual games, and team play.",
                    Price = 24.99m,
                    StockQuantity = 100,
                    CategoryId = 5,
                    ImageURL = "https://m.media-amazon.com/images/I/71vIGIlMYHL._AC_UL320_.jpg"
                },
                new Product {
                    Id = 33,
                    Name = "Basketball",
                    Description = "A basketball for shooting practice, training, and games on the court.",
                    Price = 27.99m,
                    StockQuantity = 85,
                    CategoryId = 5,
                    ImageURL = "https://m.media-amazon.com/images/I/91e4zFijrHL._AC_UL320_.jpg"
                },
                new Product {
                    Id = 34,
                    Name = "Tennis Racket",
                    Description = "A tennis racket for recreational play and practice on the court.",
                    Price = 59.99m,
                    StockQuantity = 30,
                    CategoryId = 5,
                    ImageURL = "https://m.media-amazon.com/images/I/51eEpDWDaoL._AC_UL320_.jpg"
                },
                new Product {
                    Id = 35,
                    Name = "Water Bottle",
                    Description = "A reusable water bottle for keeping water handy during exercise and daily activities.",
                    Price = 16.99m,
                    StockQuantity = 150,
                    CategoryId = 5,
                    ImageURL = "https://m.media-amazon.com/images/I/61Gvw0-b0eL._AC_UL320_.jpg"
                },

                // Beauty
                new Product {
                    Id = 36,
                    Name = "Moisturizing Face Cream",
                    Description = "A moisturizing face cream to help keep skin feeling soft and hydrated.",
                    Price = 24.99m,
                    StockQuantity = 80,
                    CategoryId = 6,
                    ImageURL = "https://m.media-amazon.com/images/I/61EidjXUBrL._AC_UL320_.jpg"
                },
                new Product {
                    Id = 37,
                    Name = "Shampoo",
                    Description = "A shampoo for cleansing hair as part of your regular hair-care routine.",
                    Price = 14.99m,
                    StockQuantity = 100,
                    CategoryId = 6,
                    ImageURL = "https://m.media-amazon.com/images/I/71RmlkRx54L._AC_UL320_.jpg"
                },
                new Product {
                    Id = 38,
                    Name = "Perfume",
                    Description = "A perfume that adds a distinctive fragrance for everyday wear or special occasions.",
                    Price = 59.99m,
                    StockQuantity = 45,
                    CategoryId = 6,
                    ImageURL = "https://m.media-amazon.com/images/I/61cxAMIqmBL._AC_UL320_.jpg"
                },
                new Product {
                    Id = 39,
                    Name = "Lipstick",
                    Description = "A lipstick to add color and finish to your makeup look.",
                    Price = 19.99m,
                    StockQuantity = 75,
                    CategoryId = 6,
                    ImageURL = "https://m.media-amazon.com/images/I/71WvLqFhKJL._AC_UL320_.jpg"
                },
                new Product {
                    Id = 40,
                    Name = "Makeup Brush Set",
                    Description = "A makeup brush set for applying and blending different makeup products.",
                    Price = 29.99m,
                    StockQuantity = 65,
                    CategoryId = 6,
                    ImageURL = "https://m.media-amazon.com/images/I/817cpJ3R3dL._AC_UL320_.jpg"
                },
                new Product {
                    Id = 41,
                    Name = "Facial Cleanser",
                    Description = "A facial cleanser for washing away everyday dirt, oil, and makeup.",
                    Price = 17.99m,
                    StockQuantity = 90,
                    CategoryId = 6,
                    ImageURL = "https://m.media-amazon.com/images/I/71V-hFCug0L._AC_UL320_.jpg"
                },
                new Product {
                    Id = 42,
                    Name = "Sunscreen Lotion",
                    Description = "A sunscreen lotion to help protect skin from sun exposure when used as directed.",
                    Price = 18.99m,
                    StockQuantity = 110,
                    CategoryId = 6,
                    ImageURL = "https://m.media-amazon.com/images/I/71rXqMjR9JL._AC_UL320_.jpg"
                }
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
