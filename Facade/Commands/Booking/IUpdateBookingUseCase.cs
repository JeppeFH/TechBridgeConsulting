using Facade.DTO.Booking;

namespace Facade.Commands.Booking;

public interface IUpdateBookingUseCase
{
    Task Execute(UpdateBookingDto dto);
}
