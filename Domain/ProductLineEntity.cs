namespace Domain;

public class ProductLineEntity
{
    public Guid Id { get; private set; }
    public int Quantity { get; private set; }

    public decimal TotalPrice => Quantity * Product.Price;

    public ProductEntity Product { get; private set; } = null!;
    public InvoiceEntity Invoice { get; private set; } = null!;

    private ProductLineEntity()
    {

    }

    public ProductLineEntity(ProductEntity product, int quantity)
    {
        Id = Guid.NewGuid();
        ChangeQuantity(quantity);
        Product = product;
    }

    public void ChangeQuantity(int quantity)
    {
        if (quantity < 1)
        {
            throw new ArgumentException("Der skal bestilles mindst 1");
        }

        Quantity = quantity;
    }
}
