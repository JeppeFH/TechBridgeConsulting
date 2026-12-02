using Domain;
using Facade.DTO.Product;
using Facade.Commands.Product;
using Infrastructure.Interfaces;

namespace UseCases.Commands.Product;

public class UpdateProductUseCase : IUpdateProductUseCase
{
    private readonly IProductRepository _productRepository;

    public UpdateProductUseCase(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task Execute(UpdateProductDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);

        ProductEntity? product = await _productRepository.GetById(dto.ProductId);

        if (product is null)
        {
            throw new InvalidOperationException("Produktet findes ikke.");
        }

        /* Rediger produkter gennem domænet */
        product.ChangeName(dto.Name);
        product.ChangePrice(dto.Price);

        await _productRepository.Update(product);

    } 

}
