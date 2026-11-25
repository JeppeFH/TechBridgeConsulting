using Domaim;
using Domain.Enums;
public class BookingEntity
{
    public Guid BookingId { get; private set; }
    public int BookingNumber { get; private set }
    public Guid CustomerId { get; private set; }
    public DateOnly Date { get; private set; }
    public BookingStatusEnum BookingStatus { get; private set; }
    public bool OnSite { get; private set; }
    public List<BookingLineEntity> BookingLines { get; private set; } = null!;
    public List<ProductLineEntity> ProductLines { get; private set; } = null!;

    private BookingEntity()
    {

    }

    public BookingEntity(Guid customerId, DateOnly date, BookingStatusEnum bookingstatus, bool onSite, List<BookingLineEntity> bookingLines, list<ProductLineEntity> productLines)
    {
        BookingId = Guid.NewGuid();
        CustomerId = customerId;
        SetDate(date);
        SetBookingStatus(bookingstatus);
        OnSite = onSite;
        SetBookingLines(bookingLines);
        SetProductLines(productLines);
    }

    public void SetDate(DateOnly date)
    {
        if (date == default)
        {
            throw new ArgumentException("Etableringsdato skal udfyldes.", nameof(date));
        }

        if (date > DateOnly.FromDateTime(DateTime.Now))
        {
            throw new ArgumentException("Etableringsdato kan ikke være i fremtiden.", nameof(date));
        }

        Date = date;
    }
    
    public void SetBookingStatus(BookingStatusEnum bookingStatus)
    {
        BookingStatus = bookingStatus;
    }
    

    public void SetBookingLines(List<BookingLineEntity> bookingLines)
    {
        if (bookingLines.Count < 1)
        {
            throw new ArgumentOutOfRangeException("Der skal være mindst 1 bookinglinje");
        }
    }

    public void SetProductLines(List<ProductLineEntity> ProductLines)
    {

    }
}
