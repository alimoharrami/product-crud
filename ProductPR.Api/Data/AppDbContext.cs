using Microsoft.EntityFrameworkCore;
using ProductPR.Api.Models;

namespace ProductPR.Api.Data;


public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {}

    public DbSet<Product> Products => Set<Product>();
} 