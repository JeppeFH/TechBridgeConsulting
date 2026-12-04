namespace Domain;

public class BookingLine
{
    public Guid BookingLineId { get; private set; }
    public int BookingLineNumber { get; private set; }
    public Guid BookingId { get; private set; }
    public Guid ServiceId { get; private set; }
    public Guid EmployeeId { get; private set; }
    public decimal Duration { get; private set; }



    private BookingLine()
    {

    }

    internal BookingLine(Guid bookingId, Guid serviceId, Guid employeeId)
    {
        BookingLineId = Guid.NewGuid();
        BookingId = bookingId;
        ServiceId = serviceId;
        EmployeeId = employeeId;
        Duration = 7.5M;
    }

    public void SetServiceId(Guid serviceId)
    {
        ServiceId = serviceId;
    }

    public void SetEmployeeId(Guid employeeId)
    {
        EmployeeId = employeeId;
    }
}
