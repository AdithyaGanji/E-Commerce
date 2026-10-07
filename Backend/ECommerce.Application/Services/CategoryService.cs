using ECommerce.Application.Repositories;
using ECommerce.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Application.Services {
    public class CategoryService {
        private readonly CategoryRepository _repository;

        public CategoryService(CategoryRepository repository) {
            _repository = repository;
        }

        public async Task<List<Category>> GetAllCategoriesAsync() {
            return await _repository.GetAllCategoriesAsync();
        }

        public async Task<Category?> GetCategoryByIdAsync(int id) {
            return await _repository.GetCategoryByIdAsync(id);
        }

        public async Task AddCategoryAsync(Category category) {
            await _repository.AddCategoryAsync(category);
        }

        public async Task UpdateCategoryAsync(Category category) {
            var existingCategory = await _repository.GetCategoryByIdAsync(category.Id);
            await _repository.UpdateCategoryAsync(category);
        }

        public async Task<bool> DeleteCategoryAsync(int id) {
            var existingCategory = await _repository.GetCategoryByIdAsync(id);
            if (existingCategory == null) {
                return false;
            }

            await _repository.DeleteCategoryAsync(id);
            return true;
        }
    }
}
