using Facade.DTO.Booking;

namespace Facade.Queries.Booking;

public interface IGetBookingByIdQuery
{
    Task<BookingDto?> Execute(Guid bookingId);
}
