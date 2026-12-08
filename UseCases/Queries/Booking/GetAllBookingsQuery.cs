using Domain;
using Facade.DTO.Booking;
using Facade.DTO.Product;
using Facade.Queries.Booking;
using Infrastructure.Interfaces;
using UseCases.Mapping;

namespace UseCases.Queries.Booking;

public class GetAllBookingsQuery : IGetAllBookingsQuery
{
    private readonly IBookingRepository _bookingRepository;
    private readonly IProductRepository _productRepository;

    public GetAllBookingsQuery(IBookingRepository bookingRepository, IProductRepository productRepository)
    {
        _bookingRepository = bookingRepository;
        _productRepository = productRepository;
    }

    public async Task<List<ReadBookingDto>> Execute()
    {
        List<BookingEntity> bookings = await _bookingRepository.GetAll();
        List<ProductEntity> products = await _productRepository.GetAll();
        List<ReadBookingDto> bookingDtos = new();

        foreach (BookingEntity booking in bookings)
        {
            ReadBookingDto dto = BookingMapper.ToDto(booking);

            foreach (ProductLineDto line in dto.ProductLines)
            {
                ProductEntity? product = products.FirstOrDefault(e => e.ProductId == line.ProductId);

                if (product is not null)
                {
                    line.Name = product.Name;
                }
            }

            bookingDtos.Add(dto);
        }

        return bookingDtos;
    }
}
