using Domain;
using Infrastructure.Interfaces;
using Facade.Commands.Booking;
using Facade.DTO.Booking;
using Facade.DTO.Product;
using Facade.DTO.Discount;
using Facade.Queries.Discount;

namespace UseCases.Commands.Booking;

public class CreateBookingUseCase : ICreateBookingUseCase
{
    private readonly IBookingRepository _bookingRepository;
    private readonly IProductRepository _productRepository;
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IServiceRepository _serviceRepository;
    private readonly IGetBestDiscountQuery _getBestDiscountQuery;

    public CreateBookingUseCase(
        IBookingRepository bookingRepository,
        IProductRepository productRepository,
        IEmployeeRepository employeeRepository,
        IServiceRepository serviceRepository,
        IGetBestDiscountQuery getBestDiscountQuery)
    {
        _bookingRepository = bookingRepository;
        _productRepository = productRepository;
        _employeeRepository = employeeRepository;
        _serviceRepository = serviceRepository;
        _getBestDiscountQuery = getBestDiscountQuery;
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
            /* Henter medarbejder og ydelser */
            EmployeeEntity? employee = await _employeeRepository.GetById(line.EmployeeId);
            ServiceEntity? service = await _serviceRepository.GetByIdAsync(line.ServiceId);

            if (employee is null || service is null)
            {
                throw new InvalidOperationException("Medarbejder eller ydelse findes ikke.");
            }

            if (!employee.CanPerform(service.ServiceId))
            {
                throw new InvalidOperationException("Medarbejderen kan ikke udføre denne ydelse.");
            }

            bool isBooked = await _bookingRepository.IsEmployeeBooked(line.EmployeeId, dto.Date);

            if (isBooked)
            {
                throw new InvalidOperationException("Denne medarbejder er allerede booked");
            }

            /* Beregner timeprisen ud fra medarbejderens niveau og ydelsens standardpris */
            decimal hourlyRate = employee.CalculateHourlyRate(service.StandardHourlyRate);

            booking.AddBookingLine(line.ServiceId, line.EmployeeId, hourlyRate);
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

        /* Henter den bedste rabat for bookingen */
        BestDiscountRequestDto discountRequest = new BestDiscountRequestDto
        {
            CustomerId = dto.CustomerId,
            BookingDate = dto.Date,
            Lines = booking.BookingLines
                .Select(l => new DiscountLineDto { ServiceId = l.ServiceId, LineAmount = l.LineAmount })
                .ToList()
        };

        DiscountResultDto? discount = await _getBestDiscountQuery.Execute(discountRequest);

        if (discount is not null)
        {
            booking.ApplyDiscountToBooking(discount.Description, discount.DiscountAmount);
        }

        await _bookingRepository.Add(booking);

        return booking.BookingId;
    }
}
