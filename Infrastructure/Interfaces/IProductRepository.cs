using Domain;

namespace Infrastructure.Interfaces;

public interface IProductRepository
{
    Task<ProductEntity?> GetById(Guid productId);
    Task<List<ProductEntity>> GetAll();
    Task Add(ProductEntity product);
    Task Update(ProductEntity product);
}
