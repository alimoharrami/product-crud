
using ProductPR.Api.Models;

namespace ProductPR.Api.Services;

public interface ProductInterface{
    Task<List<Product>> GetAll();

    Task<Product?> GetById(int id);

    Task Create(Product product);

    Task Update(Product product);

    Task Delete(int id);
}