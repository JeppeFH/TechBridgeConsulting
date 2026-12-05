using Domain;
using Facade.Commands.Booking;
using Facade.DTO.Booking;
using Facade.DTO.Product;
using Infrastructure.Interfaces;

namespace UseCases.Commands.Booking;

public class CreateBookingUseCase : ICreateBookingUseCase
{
    private readonly IBookingRepository _bookingRepository;
    private readonly IProductRepository _productRepository;

    public CreateBookingUseCase(IBookingRepository bookingRepository, IProductRepository productRepository)
    {
        _bookingRepository = bookingRepository;
        _productRepository = productRepository;
    }

    public async Task<Guid> Execute(CreateBookingDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);

        if (dto.BookingLines.Count == 0)
        {
            throw new ArgumentException("Der skal være mindst en bookingLinje");
        }

        BookingEntity booking = new BookingEntity(dto.CustomerId, dto.Date, dto.OnSite);

        foreach (CreateBookingLineDto line in dto.BookingLines)
        {
            bool isBooked = await _bookingRepository.IsEmployeeBooked(line.EmployeeId, dto.Date);

            if (isBooked)
            {
                throw new InvalidOperationException("Denne medarbejder er allerede booked");
            }

            booking.AddBookingLine(line.ServiceId, line.EmployeeId);
        }

        foreach (CreateProductLineDto line in dto.ProductLines)
        {
            ProductEntity? product = await _productRepository.GetById(line.ProductId);

            if (product is null)
            {
                throw new InvalidOperationException("Dette product findes ikke");
            }

            booking.AddProductLine(product, line.Quantity);
        }

        await _bookingRepository.Add(booking);

        return booking.BookingId;
    }
}
