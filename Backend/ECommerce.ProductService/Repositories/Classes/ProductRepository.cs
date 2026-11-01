using ECommerce.ProductService.Data;
using ECommerce.ProductService.Models;
using ECommerce.ProductService.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace ECommerce.ProductService.Repositories.Classes {
    public class ProductRepository : IProductRepository {
        public readonly ProductDBContext _db;

        public ProductRepository(ProductDBContext db) {
            _db = db;
        }

        public async Task<List<Product>> GetProductsForHomepageAsync() {
            return await _db.Products.Include(p => p.Category).ToListAsync();
        }

        public async Task<List<Product>> GetAllProductsAsync(int? categoryId) {
            var query = _db.Products
                .Include(p => p.Category)
                .Where(p => p.StockQuantity > 0);

            if (categoryId != null) {
                query = query.Where(p => p.Category!.Id == categoryId);
            }

            return await query.ToListAsync();
        }

        public async Task<Product?> GetProductByIdAsync(int id) {
            return await _db.Products.Include(p => p.Category).FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task AddProductAsync(Product product) {
            await _db.Products.AddAsync(product);
            await _db.SaveChangesAsync();
        }

        public async Task UpdateProductAsync(Product product) {
            _db.Products.Update(product);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteProductAsync(int id) {
            var product = await _db.Products.FindAsync(id);
            if (product != null) {
                _db.Products.Remove(product);
                await _db.SaveChangesAsync();
            } 
        }
    }
}
