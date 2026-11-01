using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ECommerce.Application.Migrations
{
    /// <inheritdoc />
    public partial class SeedCategoriesAndProducts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 4, "Home & Kitchen" },
                    { 5, "Sports" },
                    { 6, "Beauty" }
                });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Description", "ImageURL" },
                values: new object[] { "Comfortable everyday T-shirt made for casual wear and easy styling.", "https://m.media-amazon.com/images/I/61HDLkKA2CL._AC_UL320_.jpg" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Description", "ImageURL", "Name", "Price", "StockQuantity" },
                values: new object[] { "Soft hooded sweatshirt offering a warm, relaxed fit for everyday comfort.", "https://m.media-amazon.com/images/I/81CTdXTkETL._AC_UL320_.jpg", "Hooded Sweatshirt", 39.99m, 75 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CategoryId", "Description", "ImageURL", "Name", "Price", "StockQuantity" },
                values: new object[] { 1, "Classic denim jacket that adds a versatile layer to casual outfits.", "https://m.media-amazon.com/images/I/71e9EcsXkhL._AC_UL320_.jpg", "Denim Jacket", 79.99m, 35 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CategoryId", "Description", "ImageURL", "Name", "Price", "StockQuantity" },
                values: new object[] { 1, "Everyday leather belt designed to complement both casual and formal looks.", "https://m.media-amazon.com/images/I/71QTUucV5mL._AC_UL320_.jpg", "Leather Belt", 24.99m, 90 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CategoryId", "Description", "ImageURL", "Name", "Price", "StockQuantity" },
                values: new object[] { 1, "Adjustable baseball cap providing a sporty style and shade for outdoor use.", "https://m.media-amazon.com/images/I/719AL4uk7KL._AC_UL320_.jpg", "Baseball Cap", 18.99m, 80 });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "CategoryId", "Description", "ImageURL", "Name", "Price", "StockQuantity" },
                values: new object[,]
                {
                    { 6, 1, "Smart formal blazer suitable for office wear, events, and special occasions.", "https://m.media-amazon.com/images/I/51EJ9ciX16L._AC_UL320_.jpg", "Formal Blazer", 119.99m, 20 },
                    { 7, 1, "Comfortable cotton socks designed for everyday use and a soft feel.", "https://m.media-amazon.com/images/I/81IDE76aVbL._AC_UL320_.jpg", "Cotton Socks", 9.99m, 150 },
                    { 8, 2, "An engaging novel for readers looking for an enjoyable story to get lost in.", "https://m.media-amazon.com/images/I/81GDiR3g2NL._AC_UL320_.jpg", "Novel", 14.99m, 150 },
                    { 9, 2, "A suspenseful mystery thriller filled with twists, clues, and unexpected turns.", "https://m.media-amazon.com/images/I/81cL29Eol6L._AC_UL320_.jpg", "Mystery Thriller", 16.99m, 90 },
                    { 10, 2, "A science fiction classic exploring imaginative worlds and futuristic ideas.", "https://m.media-amazon.com/images/I/71AVmBcnKlL._AC_UY218_.jpg", "Science Fiction Classic", 18.99m, 70 },
                    { 11, 2, "A practical cookbook with recipes and inspiration for preparing meals at home.", "https://m.media-amazon.com/images/I/81c8Wt86RUL._AC_UL320_.jpg", "Cookbook", 24.99m, 55 },
                    { 12, 2, "A travel guide offering useful ideas and information for planning a trip.", "https://m.media-amazon.com/images/I/91lylDWrqpL._AC_UL320_.jpg", "Travel Guide", 21.99m, 40 },
                    { 13, 2, "A programming handbook covering useful concepts and techniques for developers.", "https://m.media-amazon.com/images/I/71NkGa4C5uL._AC_UY218_.jpg", "Programming Handbook", 39.99m, 45 },
                    { 14, 2, "A personal finance guide with practical ideas for budgeting, saving, and managing money.", "https://m.media-amazon.com/images/I/61yaBmyMceL._AC_UY218_.jpg", "Personal Finance Guide", 22.99m, 60 },
                    { 15, 3, "A versatile smartphone for communication, apps, photography, and everyday tasks.", "https://m.media-amazon.com/images/I/61w-1c1nOzL._AC_UY218_.jpg", "Smartphone", 699.99m, 40 },
                    { 16, 3, "A laptop suited to work, study, browsing, and everyday computing.", "https://m.media-amazon.com/images/I/71LJOnsrP7L._AC_UY218_.jpg", "Laptop", 899.99m, 25 },
                    { 17, 3, "Wireless headphones for convenient listening to music, calls, and other audio.", "https://m.media-amazon.com/images/I/71XBzSvq-NL._AC_UY218_.jpg", "Wireless Headphones", 129.99m, 75 },
                    { 18, 3, "A smartwatch that helps you check notifications and track everyday activity.", "https://m.media-amazon.com/images/I/61eLhGc40TL._AC_UY218_.jpg", "Smartwatch", 199.99m, 50 },
                    { 19, 3, "A Bluetooth speaker for portable wireless audio at home or on the go.", "https://m.media-amazon.com/images/I/71izIXUYy0L._AC_UY218_.jpg", "Bluetooth Speaker", 79.99m, 85 },
                    { 20, 3, "A wireless keyboard that keeps your desk setup tidy and convenient.", "https://m.media-amazon.com/images/I/71ncSOmlNBL._AC_UY218_.jpg", "Wireless Keyboard", 59.99m, 65 },
                    { 21, 3, "A computer mouse designed for comfortable, precise everyday navigation.", "https://m.media-amazon.com/images/I/518Hsrn8n1L._AC_UY218_.jpg", "Computer Mouse", 29.99m, 120 },
                    { 22, 4, "A ceramic dinner set for serving meals at family dinners and gatherings.", "https://m.media-amazon.com/images/I/81hi1HO1oLL._AC_UL320_.jpg", "Ceramic Dinner Set", 64.99m, 35 },
                    { 23, 4, "A stainless steel cookware set for preparing a variety of everyday dishes.", "https://m.media-amazon.com/images/I/61UOG9dfk0L._AC_UL320_.jpg", "Stainless Steel Cookware Set", 119.99m, 25 },
                    { 24, 4, "An electric coffee maker for conveniently brewing coffee at home.", "https://m.media-amazon.com/images/I/71AHIIU8PQL._AC_UL320_.jpg", "Electric Coffee Maker", 89.99m, 45 },
                    { 25, 4, "A durable bamboo cutting board for everyday food preparation in the kitchen.", "https://m.media-amazon.com/images/I/61cn-ko9iqL._AC_UL320_.jpg", "Bamboo Cutting Board", 24.99m, 70 },
                    { 26, 4, "A table lamp that provides focused lighting for reading, work, or relaxing.", "https://m.media-amazon.com/images/I/71Xa0fzUiGL._AC_UL320_.jpg", "Table Lamp", 39.99m, 55 },
                    { 27, 4, "Soft cotton bed sheets designed to add comfort to your bedroom.", "https://m.media-amazon.com/images/I/618HN5QBitL._AC_UL320_.jpg", "Cotton Bed Sheets", 49.99m, 60 },
                    { 28, 4, "A non-stick frying pan that helps make cooking and cleanup easier.", "https://m.media-amazon.com/images/I/71ucBezDfUL._AC_UL320_.jpg", "Non-Stick Frying Pan", 32.99m, 50 },
                    { 29, 5, "A yoga mat providing a comfortable surface for stretching, yoga, and workouts.", "https://m.media-amazon.com/images/I/61KZlPKYscL._AC_UL320_.jpg", "Yoga Mat", 29.99m, 75 },
                    { 30, 5, "A cycling helmet designed to provide head protection while riding.", "https://m.media-amazon.com/images/I/61So05KTpwL._AC_UL320_.jpg", "Cycling Helmet", 44.99m, 55 },
                    { 31, 5, "A dumbbell set for strength training and a variety of home workouts.", "https://m.media-amazon.com/images/I/61wYPvUPq6L._AC_UL320_.jpg", "Dumbbell Set", 74.99m, 35 },
                    { 32, 5, "A football suitable for practice, casual games, and team play.", "https://m.media-amazon.com/images/I/71vIGIlMYHL._AC_UL320_.jpg", "Football", 24.99m, 100 },
                    { 33, 5, "A basketball for shooting practice, training, and games on the court.", "https://m.media-amazon.com/images/I/91e4zFijrHL._AC_UL320_.jpg", "Basketball", 27.99m, 85 },
                    { 34, 5, "A tennis racket for recreational play and practice on the court.", "https://m.media-amazon.com/images/I/51eEpDWDaoL._AC_UL320_.jpg", "Tennis Racket", 59.99m, 30 },
                    { 35, 5, "A reusable water bottle for keeping water handy during exercise and daily activities.", "https://m.media-amazon.com/images/I/61Gvw0-b0eL._AC_UL320_.jpg", "Water Bottle", 16.99m, 150 },
                    { 36, 6, "A moisturizing face cream to help keep skin feeling soft and hydrated.", "https://m.media-amazon.com/images/I/61EidjXUBrL._AC_UL320_.jpg", "Moisturizing Face Cream", 24.99m, 80 },
                    { 37, 6, "A shampoo for cleansing hair as part of your regular hair-care routine.", "https://m.media-amazon.com/images/I/71RmlkRx54L._AC_UL320_.jpg", "Shampoo", 14.99m, 100 },
                    { 38, 6, "A perfume that adds a distinctive fragrance for everyday wear or special occasions.", "https://m.media-amazon.com/images/I/61cxAMIqmBL._AC_UL320_.jpg", "Perfume", 59.99m, 45 },
                    { 39, 6, "A lipstick to add color and finish to your makeup look.", "https://m.media-amazon.com/images/I/71WvLqFhKJL._AC_UL320_.jpg", "Lipstick", 19.99m, 75 },
                    { 40, 6, "A makeup brush set for applying and blending different makeup products.", "https://m.media-amazon.com/images/I/817cpJ3R3dL._AC_UL320_.jpg", "Makeup Brush Set", 29.99m, 65 },
                    { 41, 6, "A facial cleanser for washing away everyday dirt, oil, and makeup.", "https://m.media-amazon.com/images/I/71V-hFCug0L._AC_UL320_.jpg", "Facial Cleanser", 17.99m, 90 },
                    { 42, 6, "A sunscreen lotion to help protect skin from sun exposure when used as directed.", "https://m.media-amazon.com/images/I/71rXqMjR9JL._AC_UL320_.jpg", "Sunscreen Lotion", 18.99m, 110 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Description", "ImageURL" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Description", "ImageURL", "Name", "Price", "StockQuantity" },
                values: new object[] { null, null, "Jeans", 49.99m, 50 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CategoryId", "Description", "ImageURL", "Name", "Price", "StockQuantity" },
                values: new object[] { 2, null, null, "Novel", 14.99m, 150 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CategoryId", "Description", "ImageURL", "Name", "Price", "StockQuantity" },
                values: new object[] { 3, null, null, "Smartphone", 699.99m, 40 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CategoryId", "Description", "ImageURL", "Name", "Price", "StockQuantity" },
                values: new object[] { 3, null, null, "Laptop", 899.99m, 25 });
        }
    }
}
