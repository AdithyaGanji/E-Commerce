using ECommerce.Application.Repositories;
using ECommerce.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Application.Services {
    public class ProductService {
        private readonly ProductRepository _repository;

        public ProductService(ProductRepository repository) {
            _repository = repository;
        }

        public async Task<List<Product>> GetAllProductsAsync() {
            return await _repository.GetAllProductsAsync();
        }

        public async Task<Product?> GetProductByIdAsync(int id) {
            return await _repository.GetProductByIdAsync(id);
        }

        public async Task AddProductAsync(Product product) {
            await _repository.AddProductAsync(product);
        }

        public async Task UpdateProductAsync(Product product) {
            await _repository.UpdateProductAsync(product);
        }

        public async Task<bool> DeleteProductAsync(int id) {
            var existingProduct = await _repository.GetProductByIdAsync(id);
            if (existingProduct == null) {
                return false;
            }

            await _repository.DeleteProductAsync(id);
            return true;
        }
    }
}
