using Domain;

namespace Infrastructure.Interfaces;

public interface IBookingRepository
{
    Task<BookingEntity?> GetById(Guid bookingId);
    Task<List<BookingEntity>> GetAll();
    Task Add(BookingEntity booking);
    Task Update(BookingEntity booking);

    Task<bool> IsEmployeeBooked(Guid employeeId, DateOnly date, Guid? excludeBookingId = null);

    Task<int> CountCompletedBookings(Guid customerId);

    /* Antal gennemførte bookinger pr. kunde, hentet i én forespørgsel */
    Task<Dictionary<Guid, int>> CountCompletedBookingsPerCustomer();
}
