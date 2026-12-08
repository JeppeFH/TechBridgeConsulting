using Facade.DTO.Booking;

namespace Facade.Queries.Booking;

public interface IGetAllBookingsQuery
{
    Task<List<ReadBookingDto>> Execute();
}
