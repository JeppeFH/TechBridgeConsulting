using Facade.DTO.Product;

namespace Facade.Queries.Product;

/* ! (Returnerer intet hvis produktet ikke findes.) */
public interface IGetProductByIdQuery
{
    Task<ProductDto?> Execute(Guid productId);
}
