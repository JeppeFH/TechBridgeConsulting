namespace Domain;

public class ProductLineEntity
{
    public Guid Id { get; private set; }
    public int Quantity { get; private set; }

    //Produktets pris ved oprettelse
    public decimal ProductPrice {get; private set;}

    public decimal TotalPrice => Quantity * ProductPrice;

    public ProductEntity Product { get; private set; } = null!;
    
    //Denne kan evt tilføjes senere. Tvivl om der skal refereres til booking i ProductLineEntity
    //public BookingEntity Booking { get; private set; } = null!;

    private ProductLineEntity()
    {

    }

    public ProductLineEntity(ProductEntity product, int quantity)
    {
        if (product == null)
        {
            throw new ArgumentNullException(nameof(product));
        }    
        Id = Guid.NewGuid();
        ChangeQuantity(quantity);
        
        //Gemmer produktets aktuelle pris
        ProductPrice = product.Price;
        
        Product = product;
    }

    public void ChangeQuantity(int quantity)
    {
        if (quantity < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity),"Der skal bestilles mindst 1 produkt");
        }

        Quantity = quantity;
    }
}
