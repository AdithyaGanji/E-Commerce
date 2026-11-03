using ECommerce.OrderService.DTOs.User;
using System.Net;

namespace ECommerce.OrderService.Services {
    public class UserServiceClient {
        private readonly HttpClient _httpClient;

        public UserServiceClient(IHttpClientFactory httpClientFactory) {
            _httpClient = httpClientFactory.CreateClient("UserService");
        }

        public async Task<bool> GetUserByIdAsync(int userId) {
            var response = await _httpClient.GetAsync(
                $"api/auth/users/{userId}/exists"
            );

            return response.StatusCode == HttpStatusCode.NoContent;
        }
    }
}
