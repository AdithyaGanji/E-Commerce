using ECommerce.Application.Exceptions;
using ECommerce.Application.Exceptions.NotFound;
using ECommerce.Application.Repositories;
using ECommerce.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Application.Services {
    public class ProductService {
        private readonly ProductRepository _productRepository;
        private readonly CategoryRepository _categoryRepository;

        public ProductService(ProductRepository repository, CategoryRepository categoryRepository) {
            _productRepository = repository;
            _categoryRepository = categoryRepository;
        }

        public async Task<List<Product>> GetProdcutsForHomepageAsync() {
            return await _productRepository.GetProdcutsForHomepageAsync();
        }

        public async Task<List<Product>> GetAllProductsAsync(string? category) {
            int? categoryId = null;
            if (!string.IsNullOrEmpty(category))
                categoryId = await _categoryRepository.GetCategoryIdByNameAsync(category);
            
            if (category != null && categoryId == null) {
                throw new CategoryNotFoundException($"Category with name '{category}' not found.");
            }

            return await _productRepository.GetAllProductsAsync(categoryId);
        }

        public async Task<Product?> GetProductByIdAsync(int id) {
            return await _productRepository.GetProductByIdAsync(id);
        }

        public async Task AddProductAsync(Product product) {
            await _productRepository.AddProductAsync(product);
        }

        public async Task UpdateProductAsync(Product product) {
            await _productRepository.UpdateProductAsync(product);
        }

        public async Task<bool> DeleteProductAsync(int id) {
            var existingProduct = await _productRepository.GetProductByIdAsync(id);
            if (existingProduct == null) {
                return false;
            }

            await _productRepository.DeleteProductAsync(id);
            return true;
        }
    }
}
