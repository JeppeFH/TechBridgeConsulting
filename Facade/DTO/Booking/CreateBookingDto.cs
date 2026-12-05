using Facade.DTO.Product;

namespace Facade.DTO.Booking;

public class CreateBookingDto
{
    public Guid CustomerId { get; set; }
    public DateOnly Date { get; set; }
    public bool OnSite { get; set; }
    public List<CreateBookingLineDto> BookingLines { get; set; } = new();
    public List<CreateProductLineDto> ProductLines { get; set; } = new();
}
