using Domain;
using Facade.DTO.Booking;
using Facade.DTO.Product;

namespace UseCases.Mapping;

internal static class BookingMapper
{
    public static ReadBookingDto ToDto(BookingEntity booking)
    {
        ReadBookingDto dto = new ReadBookingDto
        {
            BookingId = booking.BookingId,
            BookingNumber = booking.BookingNumber,
            CustomerId = booking.CustomerId,
            Date = booking.Date,
            BookingStatus = booking.BookingStatus,
            OnSite = booking.OnSite,
            TravelFee = booking.TravelFee,
            ServiceSum = booking.ServiceSum,
            ProductSum = booking.ProductSum,
            DiscountAmount = booking.DiscountAmount,
            DiscountDescription = booking.DiscountDescription ?? string.Empty,
            TotalSum = booking.TotalSum
        };

        foreach (BookingLine line in booking.BookingLines)
        {
            ReadBookingLineDto lineDto = new ReadBookingLineDto
            {
                BookingLineId = line.BookingLineId,
                BookingLineNumber = line.BookingLineNumber,
                BookingId = line.BookingId,
                ServiceId = line.ServiceId,
                EmployeeId = line.EmployeeId,
                Duration = line.Duration,
                HourlyRate = line.HourlyRate,
                LineAmount = line.LineAmount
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
