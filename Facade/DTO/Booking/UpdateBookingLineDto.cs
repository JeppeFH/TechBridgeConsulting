namespace Facade.DTO.Booking;

public class UpdateBookingLineDto
{
    public Guid? BookingLineId { get; set; }
    public Guid ServiceId { get; set; }
    public Guid EmployeeId { get; set; }
    public decimal HourlyRate { get; set; }
}
