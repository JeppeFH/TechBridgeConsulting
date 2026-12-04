using Domain.Enums;
using Facade.DTO.Product;

namespace Facade.DTO.Booking;

public class UpdateBookingDto
{
    public Guid BookingId { get; set; }
    public DateOnly Date { get; set; }
    public BookingStatusEnum BookingStatus { get; set; }
    public bool OnSite { get; set; }
    public List<UpdateBookingLineDto> BookingLines { get; set; } = new();
    public List<UpdateProductLineDto> ProductLines { get; set; } = new();


}
