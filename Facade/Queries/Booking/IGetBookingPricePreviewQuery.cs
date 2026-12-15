using Facade.DTO.Booking;

namespace Facade.Queries.Booking;

/* Beregner prisen på en booking, før den oprettes. Gemmer ikke noget */
public interface IGetBookingPricePreviewQuery
{
    Task<ReadBookingDto> Execute(CreateBookingDto dto);
}
