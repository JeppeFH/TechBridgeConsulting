using Domain;

namespace UnitTests.Product;

public class ProductEntityTests
{
    [Fact]
    public void When_CreateProduct_With_ValidInput_Should_Pass()
    {
        // ACT
        ProductEntity product = new ProductEntity("Opsætningspakke", 5999.99m);

        // ASSERT
        Assert.NotEqual(Guid.Empty, product.ProductId);
        Assert.Equal(5999.99m, product.Price);
    }

    [Fact]
    public void When_CreateProduct_With_PriceZero_Should_Pass()
    {
        // ACT
        ProductEntity product = new ProductEntity("Opsætningspakke (startups)", 0m);

        // ASSERT
        Assert.Equal(0m, product.Price);
    }

    [Fact]
    public void When_CreateProduct_With_NegativePrice_ShouldThrow_ArgumentOutOfRangeException()
    {
        // ACT OG ASSERT
        Assert.Throws<ArgumentOutOfRangeException>(() => new ProductEntity("Opsætningspakke", -1m));
    }

    [Fact]
    public void When_CreateProduct_With_EmptyName_ShouldThrow_ArgumentException()
    {
        // ACT OG ASSERT
        Assert.Throws<ArgumentException>(() => new ProductEntity("", 5999.99m));
    }
}
