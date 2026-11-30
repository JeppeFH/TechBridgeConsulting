using Domain;
using Facade.Commands.Product;
using Facade.DTO.Product;
using Infrastructure.Interfaces;

namespace UseCases.Commands.Product;

/* US04.1 Opret Produkt */
public class CreateProductUseCase : ICreateProductUseCase
{
    private readonly IProductRepository _productRepository;

    public CreateProductUseCase(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<Guid> Execute(CreateProductDto dto) 
    {
        ArgumentNullException.ThrowIfNull(dto);

        ProductEntity product = new ProductEntity(
            dto.Name,
            dto.Price
            );

        await _productRepository.Add(product);

        return product.ProductId;

    }

}
