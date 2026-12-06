namespace Facade.DTO.Booking;

public class BookingLineDto
{
    public Guid BookingLineId { get; set; }
    public int BookingLineNumber { get; set; }
    public Guid BookingId { get; set; }
    public Guid ServiceId { get; set; }
    public Guid EmployeeId { get; set; }
    public decimal Duration { get; set; }

    // public decimal HourlyRate { get; set; }
    // public decimal LineAmount { get; set; }
}
