using Domain;
using Facade.DTO.Booking;
using Facade.DTO.Discount;
using Facade.DTO.Product;
using Facade.Queries.Booking;
using Facade.Queries.Discount;
using Infrastructure.Interfaces;
using UseCases.Mapping;

namespace UseCases.Queries.Booking;

public class GetBookingByPricePreviewQuery : IGetBookingPricePreviewQuery
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IServiceRepository _serviceRepository;
    private readonly IProductRepository _productRepository;
    private readonly IGetBestDiscountQuery _getBestDiscountQuery;

    public GetBookingByPricePreviewQuery(
        IEmployeeRepository employeeRepository,
        IServiceRepository serviceRepository,
        IProductRepository productRepository,
        IGetBestDiscountQuery getBestDiscountQuery)
    {
        _employeeRepository = employeeRepository;
        _serviceRepository = serviceRepository;
        _productRepository = productRepository;
        _getBestDiscountQuery = getBestDiscountQuery;
    }

    public async Task<ReadBookingDto> Execute(CreateBookingDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);

        BookingEntity booking = new BookingEntity(dto.CustomerId, dto.Date, dto.OnSite);

        /* Linjer der ikke er udfyldt endnu springes over */
        foreach (CreateBookingLineDto line in dto.BookingLines.Where(l => l.ServiceId != Guid.Empty && l.EmployeeId != Guid.Empty))
        {
            EmployeeEntity? employee = await _employeeRepository.GetById(line.EmployeeId);
            ServiceEntity? service = await _serviceRepository.GetByIdAsync(line.ServiceId);

            if (employee is null || service is null)
            {
                continue;
            }

            decimal hourlyRate = employee.CalculateHourlyRate(service.StandardHourlyRate);
            booking.AddBookingLine(line.ServiceId, line.EmployeeId, hourlyRate);
        }

        foreach (CreateProductLineDto line in dto.ProductLines.Where(l => l.ProductId != Guid.Empty && l.Quantity > 0))
        {
            ProductEntity? product = await _productRepository.GetById(line.ProductId);

            if (product is not null)
            {
                booking.AddProductLine(product, line.Quantity);
            }
        }

        /* Samme rabatberegning som ved oprettelse */
        if (booking.BookingLines.Count > 0)
        {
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
        }

        return BookingMapper.ToDto(booking);
    }
}
