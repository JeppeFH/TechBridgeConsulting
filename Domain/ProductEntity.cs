namespace Domain;

public class ProductEntity
{
    public Guid ProductId { get; private set; }
    public int ProductNumber { get; private set; }
    public string Name { get; private set; } = null!;
    public decimal Price { get; private set; }

    private ProductEntity() { }

    public ProductEntity(string name, decimal price)
    {
        ProductId = Guid.NewGuid();
        ChangeName(name);
        ChangePrice(price);
    }

    public void ChangeName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Navnet må ikke være tomt.", nameof(name));
        }

        Name = name.Trim();
    }

    public void ChangePrice(decimal price)
    {
        if (price < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(price), "Prisen kan ikke være mindre end 0.");
        }

        Price = price;
    }
}
