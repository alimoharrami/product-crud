using System.Net.Http.Json;
using ProductPR.Client.Models;

namespace ProductPR.Client.Services;

public class ProductService
{
    private readonly HttpClient _http;

    public ProductService (HttpClient http)
    {
        _http = http;
    }

    public async Task<List<Product>> getProducts()
    {
        var result = await _http.GetFromJsonAsync<List<Product>>("api/product");

        return result ?? new List<Product>(); 
    }
    
    public async Task<Product?> CreateProduct(CreateProduct product)
    {
        var result = await _http.PostAsJsonAsync("api/product", product);

        if(!result.IsSuccessStatusCode)
             return null;
        
        return await result.Content.ReadFromJsonAsync<Product>();
    }

    public async Task<bool> DeleteProduct(int id)
    {
        var result = await _http.DeleteAsync($"api/product/{id}");

        return result.IsSuccessStatusCode;
    }

    public async Task<Product?> GetById(int id)
    {
        var result = await _http.GetFromJsonAsync<Product>($"api/product/{id}");

        return result;
    }

    public async Task<Product?> UpdateProduct(int id,Product product)
    {
        var result = await _http.PutAsJsonAsync($"api/product/{id}", product);

        if (!result.IsSuccessStatusCode)
        return null;

        return await result.Content.ReadFromJsonAsync<Product>();
    }
}