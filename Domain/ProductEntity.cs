namespace Domain;

internal class ProductEntity
{
    public Guid Produktnummer { get; private set; }
    public string Name { get; private set; } = null!;
    public decimal Price { get; set; }

    private ProductEntity()
    {

    }

    public ProductEntity(string name, decimal price)
    {
        Produktnummer = Guid.NewGuid();
        ChangeName(name);
        ChangePrice(price);
    }

    public void ChangeName(String name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Name can't be empty or whitespace");
        }

        Name = name.Trim();
    }

    public void ChangePrice(int price)
    {
        if (price < 0)
        {
            throw new ArgumentException("price can't be less than 0");
        }

        Price = price;
    }
}
