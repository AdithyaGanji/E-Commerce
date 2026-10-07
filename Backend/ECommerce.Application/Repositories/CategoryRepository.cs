using ECommerce.Application.Data;
using ECommerce.Domain.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace ECommerce.Application.Repositories {
    public class CategoryRepository {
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
