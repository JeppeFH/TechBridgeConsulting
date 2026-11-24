namespace Domain;

public class BookingLineEntity
{
    public Guid BookingLineId { get; private set; }
    public Guid BookingId { get; private set; }
    public Guid ServiceId { get; private set; }
    public Guid EmployeeId { get; private set; }
    public decimal Duration { get; private set; }



    private BookingLineEntity()
    {

    }

    //public BookingLineEntity()
}
