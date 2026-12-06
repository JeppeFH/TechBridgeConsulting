using Domain.Enums;
using Facade.DTO.Product;

namespace Facade.DTO.Booking;

public class BookingDto
{
    public Guid BookingId { get; set; }
    public int BookingNumber { get; set; }
    public Guid CustomerId { get; set; }
    public DateOnly Date { get; set; }
    public BookingStatusEnum BookingStatus { get; set; }
    public bool OnSite { get; set; }
    public List<BookingLineDto> BookingLines { get; set; } = new();
    public List<ProductLineDto> ProductLines { get; set; } = new();

    // public decimal ServiceSum { get; set; }
    // public decimal TravelFee { get; set; }
}
