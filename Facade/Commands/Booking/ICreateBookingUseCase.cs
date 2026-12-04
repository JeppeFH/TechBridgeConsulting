using Facade.DTO.Booking;

namespace Facade.Commands.Booking;

public interface ICreateBookingUseCase
{
    Task<Guid> Execute(CreateBookingDto dto);
}
