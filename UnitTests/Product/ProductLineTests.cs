using Domain;

namespace UnitTests.Product;

public class ProductLineTests
{
    [Fact]
    public void When_CreateProductLine_With_ValidInput_Should_StoreProductIdAndPrice()
    {
        // ARRANGE
        ProductEntity product = new ProductEntity("Opsætningspakke", 5000m);

        // ACT
        ProductLine line = new ProductLine(product, 2);

        // ASSERT
        Assert.Equal(product.ProductId, line.ProductId);
        Assert.Equal(5000m, line.ProductPrice);
        Assert.Equal(2, line.Quantity);
    }

    [Fact]
    public void When_CreateProductLine_TotalPrice_ShouldBe_QuantityTimesPrice()
    {
        // ARRANGE
        ProductEntity product = new ProductEntity("Opsætningspakke", 5000m);

        // ACT
        ProductLine line = new ProductLine(product, 2);

        // ASSERT
        Assert.Equal(10000m, line.TotalPrice);
    }

    [Fact]
    public void When_ProductPrice_ChangesLater_ProductLine_Should_KeepOldPrice()
    {
        // ARRANGE
        ProductEntity product = new ProductEntity("Opsætningspakke", 5000m);
        ProductLine line = new ProductLine(product, 1);

        // ACT
        product.ChangePrice(2000m);

        // ASSERT
        Assert.Equal(5000m, line.ProductPrice);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void When_CreateProductLine_With_QuantityBelowOne_ShouldThrow_ArgumentOutOfRangeException(int quantity)
    {
        // ARRANGE
        ProductEntity product = new ProductEntity("Opsætningspakke", 5000m);

        // ACT OG ASSERT
        Assert.Throws<ArgumentOutOfRangeException>(() => new ProductLine(product, quantity));
    }

    [Fact]
    public void When_CreateProductLine_With_NoProduct_ShouldThrow_ArgumentNullException()
    {
        // ACT OG ASSERT
        Assert.Throws<ArgumentNullException>(() => new ProductLine(null!, 1));
    }
}
