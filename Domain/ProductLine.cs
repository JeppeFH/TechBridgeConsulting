namespace Domain;

/* Child-entitet for booking-aggregatet, oprettes kun via BookingEntity */
public class ProductLine
{
    public Guid ProductLineId { get; private set; }
    public Guid BookingId { get; private set; }
    public Guid ProductId { get; private set; }
    public int Quantity { get; private set; }
    public decimal ProductPrice { get; private set; }

    public decimal TotalPrice => Quantity * ProductPrice;

    private ProductLine() { }

    /* Er sat som internal for at det kun er domænet som kan lave den (og senere booking) */
    internal ProductLine(Guid bookingId, ProductEntity product, int quantity)
    {
        ArgumentNullException.ThrowIfNull(product);

        ProductLineId = Guid.NewGuid();
        ProductId = product.ProductId;
        ProductPrice = product.Price; // Gemmes så senere prisændringer ikke påvirker booking
        ChangeQuantity(quantity);
        BookingId = bookingId;
    }

    public void ChangeQuantity(int quantity)
    {
        if (quantity < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), "Der skal bestilles mindst ét produkt");
        }

        Quantity = quantity;
    }
}
