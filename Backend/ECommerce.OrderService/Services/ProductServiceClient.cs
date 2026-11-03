using ECommerce.OrderService.DTOs.Product;
using System.Net;

namespace ECommerce.OrderService.Services {
    public class ProductServiceClient {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly string _apiKey;

        public ProductServiceClient(
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration
        ) {
            _httpClient = httpClientFactory.CreateClient("ProductService");

            _configuration = configuration;
            _apiKey = _configuration["ServiceAuthentication:ApiKey"]!;
        }

        public async Task<ProductDTO?> GetProductByIdAsync(int productId) {
            var response = await _httpClient.GetAsync(
                $"api/products/{productId}"
            );

            if (response.StatusCode == HttpStatusCode.NotFound)
                return null;

            return await response.Content.ReadFromJsonAsync<ProductDTO>();
        }

        public async Task UpdateProductAsync(int productId, ProductStockReduceDTO product) {
            var request = new HttpRequestMessage(
                HttpMethod.Put,
                $"api/products/{productId}/stock/reduce"
            );

            request.Headers.Add("API_KEY", _apiKey);
            request.Content = JsonContent.Create(product);

            var response = await _httpClient.SendAsync(request);

            response.EnsureSuccessStatusCode();
        }
    }
}
