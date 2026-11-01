using ECommerce.ProductService.Models;

namespace ECommerce.ProductService.Repositories.Interfaces {
    public interface IProductRepository {
        Task<List<Product>> GetProductsForHomepageAsync();
        Task<List<Product>> GetAllProductsAsync(int? categoryId);
        Task<Product?> GetProductByIdAsync(int id);
        Task AddProductAsync(Product product);
        Task UpdateProductAsync(Product product);
        Task DeleteProductAsync(int id);
    }
}
