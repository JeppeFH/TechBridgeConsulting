using Domain.Enums;
using Facade.DTO.Product;

namespace Facade.DTO.Booking;

public class ReadBookingDto
{
    public Guid BookingId { get; set; }
    public int BookingNumber { get; set; }
    public Guid CustomerId { get; set; }
    public DateOnly Date { get; set; }
    public BookingStatusEnum BookingStatus { get; set; }
    public bool OnSite { get; set; }
    public List<ReadBookingLineDto> BookingLines { get; set; } = new();
    public List<ProductLineDto> ProductLines { get; set; } = new();

    public decimal TravelFee { get; set; }
    public decimal ServiceSum { get; set; }
    public decimal ProductSum { get; set; }
    public decimal TotalSum { get; set; }
    public decimal DiscountAmount { get; set; }
    public string DiscountDescription { get; set; } = string.Empty;

}
