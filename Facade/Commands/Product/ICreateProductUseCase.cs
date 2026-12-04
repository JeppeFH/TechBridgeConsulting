using Facade.DTO.Product;

namespace Facade.Commands.Product;

public interface ICreateProductUseCase
{
    Task<Guid> Execute(CreateProductDto dto);
}
