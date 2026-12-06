using Domain;

namespace UnitTests.Booking;

public class BookingLineTests
{
    private static readonly Guid _bookingId = Guid.NewGuid();
    private static readonly Guid _serviceId = Guid.NewGuid();
    private static readonly Guid _employeeId = Guid.NewGuid();

    private static BookingLine CreateBookingLine()
    {
        return new BookingLine(_bookingId, _serviceId, _employeeId, 1200m);
    }

    [Fact]
    public void WhenCreateBookingLine_WithValidInput_ShouldPass()
    {
        // ARRANGE OG ACT
        BookingLine line = CreateBookingLine();

        // Assert
        Assert.NotEqual(Guid.Empty, line.BookingLineId);
        Assert.Equal(_bookingId, line.BookingId);
        Assert.Equal(_serviceId, line.ServiceId);
        Assert.Equal(_employeeId, line.EmployeeId);
        Assert.Equal(7.5m, line.Duration);
    }

    [Fact]
    public void WhenCreateBookingLine_WithEmptyServiceId_ShouldThrow()
    {
        // ARRANGE, ACT OG ASSERT
        Assert.Throws<ArgumentException>(() => new BookingLine(_bookingId, Guid.Empty, _employeeId, 1200m));
    }

    [Fact]
    public void WhenCreateBookingLine_WithEmptyEmployeeId_ShouldThrow()
    {
        // ARRANGE, ACT OG ASSERT
        Assert.Throws<ArgumentException>(() => new BookingLine(_bookingId, _serviceId, Guid.Empty, 1200m));
    }
}
