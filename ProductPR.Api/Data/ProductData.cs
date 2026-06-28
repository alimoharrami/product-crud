using System.Security.Cryptography.X509Certificates;
using ProductPR.Api.Models;

namespace ProductPR.Api.Data;

public static class ProductData
{
    public static List<Product> Products = new()
    {
      new Product {Id =1, Name = "ali", Price= 1000},
      new Product {Id =2, Name = "mamad", Price=3000}  
    };
}
