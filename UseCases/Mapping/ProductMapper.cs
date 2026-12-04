using Domain;
using Facade.DTO.Product;

namespace UseCases.Mapping;

/* Konvertere domæne-entiteten til DTO'en i Facade som UI modtager */
// Holder det et sted, så alle queries returneres i samme format.
internal static class ProductMapper
{
    public static ProductDto ToDto(ProductEntity product)
    {
        return new ProductDto
        {
            ProductId = product.ProductId,
            ProductNumber = product.ProductNumber,
            Name = product.Name,
            Price = product.Price
        };
    }
}
