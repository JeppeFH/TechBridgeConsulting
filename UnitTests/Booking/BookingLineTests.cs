using Domain;

namespace UnitTests.Booking;

public class BookingLineTests
{
    private static readonly Guid _bookingId = Guid.NewGuid();
    private static readonly Guid _serviceId = Guid.NewGuid();
    private static readonly Guid _employeeId = Guid.NewGuid();

    private static BookingLine CreateBookingLine()
    {
        return new BookingLine(_bookingId, _serviceId, _employeeId);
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
    public void WhenSetService_ShouldUpdateServiceId()
    {
        // ARRANGE
        BookingLine line = CreateBookingLine();
        Guid newServiceId = Guid.NewGuid();

        // ACT
        line.SetServiceId(newServiceId);

        // ASSERT
        Assert.Equal(newServiceId, line.ServiceId);

    }

    [Fact]
    public void WhenSetEmployeeId_ShouldUpdateEmployeeId()
    {
        // ARRANGE
        BookingLine line = CreateBookingLine();
        Guid newEmployeeId = Guid.NewGuid();

        // ACT
        line.SetEmployeeId(newEmployeeId);

        // ASSERT
        Assert.Equal(newEmployeeId, line.EmployeeId);
    }
}
