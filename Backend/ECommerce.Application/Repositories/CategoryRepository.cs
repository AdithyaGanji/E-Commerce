using ECommerce.Application.Data;
using ECommerce.Application.Repositories.Interfaces;
using ECommerce.Domain.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace ECommerce.Application.Repositories {
    public class CategoryRepository : ICategoryRepository {
        public readonly AppDBContext _db;

        public CategoryRepository(AppDBContext db) {
            _db = db;
        }
        public async Task<List<Category>> GetAllCategoriesAsync() {
            return await _db.Categories.ToListAsync();
        }

        public async Task<Category?> GetCategoryByIdAsync(int id) {
            return await _db.Categories.FindAsync(id);
        }

        public async Task<int?> GetCategoryIdByNameAsync(string categoryName) {
            var category = await _db.Categories.FirstOrDefaultAsync(
                c => c.Name.ToLower() == categoryName.Trim().ToLower()
            );
            if (category != null)
                return category.Id;

            return null;
        }

        public async Task AddCategoryAsync(Category category) {
            await _db.Categories.AddAsync(category);
            await _db.SaveChangesAsync();
        }

        public async Task UpdateCategoryAsync(Category category) {
            _db.Categories.Update(category);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteCategoryAsync(int id) {
            var category = await _db.Categories.FindAsync(id);
            if (category != null) {
                _db.Categories.Remove(category);
                await _db.SaveChangesAsync();
            } 
        }
    }
}
