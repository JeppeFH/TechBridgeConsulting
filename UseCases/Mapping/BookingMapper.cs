using Domain;
using Facade.DTO.Booking;
using Facade.DTO.Product;

namespace UseCases.Mapping;

internal static class BookingMapper
{
    public static BookingDto ToDto(BookingEntity booking)
    {
        BookingDto dto = new BookingDto
        {
            BookingId = booking.BookingId,
            BookingNumber = booking.BookingNumber,
            CustomerId = booking.CustomerId,
            Date = booking.Date,
            BookingStatus = booking.BookingStatus,
            OnSite = booking.OnSite
            // ServiceSum = booking.ServiceSum,
            // TravelFee = booking.TravelFee
        };

        foreach (BookingLine line in booking.BookingLines)
        {
            BookingLineDto lineDto = new BookingLineDto
            {
                BookingLineId = line.BookingLineId,
                BookingLineNumber = line.BookingLineNumber,
                BookingId = line.BookingId,
                ServiceId = line.ServiceId,
                EmployeeId = line.EmployeeId,
                Duration = line.Duration
                // HourlyRate = line.HourlyRate,
                // LineAmount = line.LineAmount
            };

            dto.BookingLines.Add(lineDto);
        }

        foreach (ProductLine line in booking.ProductLines)
        {
            ProductLineDto lineDto = new ProductLineDto
            {
                ProductLineId = line.ProductLineId,
                BookingId = line.BookingId,
                ProductId = line.ProductId,
                Quantity = line.Quantity,
                ProductPrice = line.ProductPrice,
                TotalPrice = line.TotalPrice
            };

            dto.ProductLines.Add(lineDto);
        }

        return dto;
    }
}
