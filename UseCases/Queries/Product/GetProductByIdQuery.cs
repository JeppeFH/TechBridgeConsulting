using Domain;
using Facade.DTO.Product;
using Facade.Queries.Product;
using Infrastructure.Interfaces;
using UseCases.Mapping;

namespace UseCases.Queries.Product;

public class GetProductByIdQuery : IGetProductByIdQuery
{
    private readonly IProductRepository _productRepository;

    public GetProductByIdQuery(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<ProductDto?> Execute(Guid productId)
    {
        ProductEntity? product = await _productRepository.GetById(productId);

        if (product is null)
        {
            return null;
        }

        return ProductMapper.ToDto(product);
    }
}
