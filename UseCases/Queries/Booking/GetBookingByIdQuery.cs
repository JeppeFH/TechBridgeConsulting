using Domain;
using Facade.DTO.Booking;
using Facade.DTO.Product;
using Facade.Queries.Booking;
using Infrastructure.Interfaces;
using UseCases.Mapping;

namespace UseCases.Queries.Booking;

public class GetBookingByIdQuery : IGetBookingByIdQuery
{
    private readonly IBookingRepository _bookingRepository;
    private readonly IProductRepository _productRepository;

    public GetBookingByIdQuery(IBookingRepository bookingRepository, IProductRepository productRepository)
    {
        _bookingRepository = bookingRepository;
        _productRepository = productRepository;
    }

    public async Task<ReadBookingDto?> Execute(Guid bookingId)
    {
        BookingEntity? booking = await _bookingRepository.GetById(bookingId);

        if (booking is null)
        {
            return null;
        }

        ReadBookingDto dto = BookingMapper.ToDto(booking);

        foreach (ProductLineDto line in dto.ProductLines)
        {
            ProductEntity? product = await _productRepository.GetById(line.ProductId);

            if (product is not null)
            {
                line.Name = product.Name;
            }
        }

        return dto;
    }
}
