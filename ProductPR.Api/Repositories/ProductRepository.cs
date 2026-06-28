
using Microsoft.EntityFrameworkCore;
using ProductPR.Api.Data;
using ProductPR.Api.Models;
using ProductPR.Api.Services;

namespace ProductPR.Api.Repositories;

public class ProductRepository : ProductInterface
{
    private readonly AppDbContext _context;

    public ProductRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Product>> GetAll(){
        return await _context.Products.AsNoTracking().ToListAsync();
    }

    public async Task<Product?> GetById(int id){
        return await _context.Products
    .AsNoTracking()
    .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task Create(Product product){
        _context.Products.Add(product);
        await _context.SaveChangesAsync();
    }

public async Task Update(Product product)
{
    _context.Products.Update(product);
    await _context.SaveChangesAsync();
}

    public async Task Delete(int id){
        var product = await _context.Products.FindAsync(id);

        if(product == null)
            return;

        _context.Products.Remove(product);
        await _context.SaveChangesAsync();
    }
}