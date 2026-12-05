namespace Facade.DTO.Product;

public class UpdateProductLineDto
{
    public Guid? ProductLineId { get; set; }
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
}
