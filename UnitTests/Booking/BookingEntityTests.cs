using Domain;
using Domain.Enums;

namespace UnitTests.Booking;

public class BookingEntityTests
{
    private static readonly Guid _customerId = Guid.NewGuid();
    private static readonly Guid _serviceId = Guid.NewGuid();
    private static readonly Guid _employeeId = Guid.NewGuid();
    private static BookingEntity CreateBooking()
    {
        return new BookingEntity(_customerId, DateOnly.FromDateTime(DateTime.Today.AddDays(1)), false);
    }

    [Fact]
    public void WhenCreateBooking_WithValidInput_shouldPass()
    {
        //Arrange
        DateOnly date = DateOnly.FromDateTime(DateTime.Today.AddDays(1));

        // ACT
        BookingEntity booking = new BookingEntity(_customerId, date, false);

        // ASSERT
        Assert.NotEqual(Guid.Empty, booking.BookingId);
        Assert.Equal(_customerId, booking.CustomerId);
        Assert.Equal(date, booking.Date);
        Assert.Equal(BookingStatusEnum.Created, booking.BookingStatus);
        Assert.False(booking.OnSite);
        Assert.Empty(booking.BookingLines);
        Assert.Empty(booking.ProductLines);

    }

    [Fact]
    public void WhenCreateBooking_WithNoDate_ShouldThrowArgumentException()
    {
        // ACT OG ASSERT
        Assert.Throws<ArgumentException>(() => new BookingEntity(_customerId, default, false));
    }

    [Fact]
    public void WhenCreateBooking_WithPastDate_ShouldThrowArgumentException()
    {
        // ARRAGNE
        DateOnly date = DateOnly.FromDateTime(DateTime.Today.AddDays(-1));

        // ACT OG ASSERT
        Assert.Throws<ArgumentException>(() => new BookingEntity(_customerId, date, false));
    }

    [Fact]
    public void WhenSetDate_WithVlidDate_ShouldUpdateDate()
    {
        // ARRAGNE
        BookingEntity booking = CreateBooking();
        DateOnly newDate = booking.Date.AddDays(5);

        // ACT
        booking.SetDate(newDate);

        //Assert
        Assert.Equal(newDate, booking.Date);
    }

    [Fact]
    public void WhenAddBookingLine_ShouldAddLineToBooking()
    {
        // ARRANGE
        BookingEntity booking = CreateBooking();

        // ACT
        booking.AddBookingLine(_serviceId, _employeeId, 1200m);

        // Assert
        BookingLine line = Assert.Single(booking.BookingLines);
        Assert.Equal(booking.BookingId, line.BookingId);
        Assert.Equal(_serviceId, line.ServiceId);
        Assert.Equal(_employeeId, line.EmployeeId);
    }

    [Fact]
    public void WhenRemoveBookingLine_ShouldRemoveLineFromBooking()
    {
        // Arrange
        BookingEntity booking = CreateBooking();
        booking.AddBookingLine(_serviceId, _employeeId, 1200m);
        BookingLine line = booking.BookingLines[0];

        // ACT
        booking.RemoveBookingLine(line);

        // ASSERT
        Assert.Empty(booking.BookingLines);
    }

    [Fact]
    public void WhenAddBookingLine_WithDoubleBooking_ShouldThrowInvalidOperationException()
    {
        // ARRANGE
        BookingEntity booking = CreateBooking();
        booking.AddBookingLine(_serviceId, _employeeId, 1200m);
        Guid newServiceId = Guid.NewGuid();

        // ACT OG ASSERT
        Assert.Throws<InvalidOperationException>(() => booking.AddBookingLine(newServiceId, _employeeId, 1200m));
        Assert.Single(booking.BookingLines);
    }

    [Fact]
    public void WhenAddProductLine_ShouldAddLineToBooking()
    {
        // ARRANGE
        BookingEntity booking = CreateBooking();
        ProductEntity product = new ProductEntity("Opsætningspakke", 5000m);

        // Act
        booking.AddProductLine(product, 2);

        // Assert
        ProductLine line = Assert.Single(booking.ProductLines);
        Assert.Equal(booking.BookingId, line.BookingId);
        Assert.Equal(product.ProductId, line.ProductId);
        Assert.Equal(2, line.Quantity);
    }

    [Fact]
    public void WhenRemoveProductLine_ShouldRemoveLineFromBooking()
    {
        // ARRANGE
        BookingEntity booking = CreateBooking();
        ProductEntity product = new ProductEntity("Opsætningspakke", 5000m);
        booking.AddProductLine(product, 2);
        ProductLine line = booking.ProductLines[0];

        // ACT
        booking.RemoveProductLine(line);

        // Assert
        Assert.Empty(booking.ProductLines);
    }
}
