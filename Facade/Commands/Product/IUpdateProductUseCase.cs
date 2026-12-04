using Facade.DTO.Product;

namespace Facade.Commands.Product;

public interface IUpdateProductUseCase
{
    Task Execute(UpdateProductDto dto);
}
