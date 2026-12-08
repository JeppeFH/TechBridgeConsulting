using Facade.DTO.Booking;

namespace Facade.Queries.Booking;

public interface IGetBookingByIdQuery
{
    Task<ReadBookingDto?> Execute(Guid bookingId);
}
