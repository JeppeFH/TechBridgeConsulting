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
        SetServiceId(serviceId);
        SetEmployeeId(employeeId);
        Duration = 7.5M;
    }

    public void SetServiceId(Guid serviceId)
    {
        if (serviceId == Guid.Empty)
        {
            throw new ArgumentException("ydelses Id mangler");
        }

        ServiceId = serviceId;
    }

    public void SetEmployeeId(Guid employeeId)
    {
        if (employeeId == Guid.Empty)
        {
            throw new ArgumentException("medarbejder Id mangler");
        }

        EmployeeId = employeeId;
    }
}
