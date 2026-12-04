using Domain;
using Facade.DTO.Product;
using Facade.Queries.Product;
using Infrastructure.Interfaces;
using UseCases.Mapping;

namespace UseCases.Queries.Product;

/* Returnere alle produkter som DTO'er. Læser kun, ændrer ingenting. */
public class GetAllProductsQuery : IGetAllProductsQuery
{
    private readonly IProductRepository _productRepository;

    public GetAllProductsQuery(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<List<ProductDto>> Execute()
    {
        List<ProductEntity> products = await _productRepository.GetAll();

        return products.Select(ProductMapper.ToDto).ToList();
    }

}
