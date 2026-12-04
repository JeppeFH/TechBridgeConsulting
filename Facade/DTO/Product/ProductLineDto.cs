namespace Facade.DTO.Product;

public class ProductLineDto
{
    public Guid ProductLineId { get; set; }
    public Guid BookingId { get; set; }
    public Guid ProductId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal ProductPrice { get; set; }
    public decimal TotalPrice { get; set; }
}
