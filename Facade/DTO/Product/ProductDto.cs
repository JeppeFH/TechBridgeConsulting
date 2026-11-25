namespace Facade.DTO.Product;

public class ProductDto
{
    public Guid ProductId { get; set; }
    public int ProductNumber { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }

}
