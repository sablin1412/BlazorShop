using System.Net.Http.Json;
using BlazorShop.Client.Models;

namespace BlazorShop.Client.Services
{
    public class ProductService
    {
        private readonly HttpClient _http;

        public ProductService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<Product>> GetProductsAsync()
        {
            return await _http.GetFromJsonAsync<List<Product>>("api/products") ?? new List<Product>();
        }

        public async Task AddProductAsync(Product product)
        {
            await _http.PostAsJsonAsync("api/products", product);
        }

        public async Task UpdateProductAsync(Product product)
        {
            await _http.PutAsJsonAsync("api/products", product);
        }

        public async Task DeleteProductAsync(int id)
        {
            await _http.DeleteAsync($"api/products/{id}");
        }
    }
}
