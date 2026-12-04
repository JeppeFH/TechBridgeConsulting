using Domain;
using Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly IDbContextFactory<AppDbContext> _contextFactory;

    public ProductRepository(IDbContextFactory<AppDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }


    public async Task<ProductEntity?> GetById(Guid productId)
    {
        using AppDbContext context = _contextFactory.CreateDbContext();

        return await context.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.ProductId == productId);
    }

    public async Task<List<ProductEntity>> GetAll()
    {
        using AppDbContext context = _contextFactory.CreateDbContext();

        return await context.Products
           .AsNoTracking()
           .OrderBy(p => p.Name)
           .ToListAsync();
    }

    public async Task Add(ProductEntity product)
    {
        using AppDbContext context = _contextFactory.CreateDbContext();

        context.Products.Add(product);
        await context.SaveChangesAsync();
    }

    public async Task Update(ProductEntity product)
    {
        using AppDbContext context = _contextFactory.CreateDbContext();

        ProductEntity? existing = await context.Products
            .FirstOrDefaultAsync(p => p.ProductId == product.ProductId);

        if (existing is null)
        {
            throw new InvalidOperationException("Produktet findes ikke.");
        }

        /* Overføre de nye værdier fra product til existing */
        existing.ChangeName(product.Name);
        existing.ChangePrice(product.Price);

        await context.SaveChangesAsync();
    }
}

