using Domain.Enums;

namespace Domain;

public class BookingEntity
{
    public Guid BookingId { get; private set; }
    public int BookingNumber { get; private set; }
    public Guid CustomerId { get; private set; }
    public DateOnly Date { get; private set; }
    public BookingStatusEnum BookingStatus { get; private set; }
    public bool OnSite { get; private set; }
    public List<BookingLine> BookingLines { get; private set; } = new();
    public List<ProductLine> ProductLines { get; private set; } = new();

    private BookingEntity()
    {

    }

    public BookingEntity(Guid customerId, DateOnly date, bool onSite)
    {
        if (customerId == Guid.Empty)
        {
            throw new ArgumentException("Kunde Id mangler");
        }

        BookingId = Guid.NewGuid();
        CustomerId = customerId;
        SetDate(date);
        BookingStatus = BookingStatusEnum.Created;
        SetOnSite(onSite);
    }

    public void SetDate(DateOnly date)
    {
        if (date == default)
        {
            throw new ArgumentException("Bookingdato skal udfyldes.");
        }

        if (date < DateOnly.FromDateTime(DateTime.Today))
        {
            throw new ArgumentException("BookingDato kan ikke være i fortiden.");
        }

        Date = date;
    }

    public void SetBookingStatus(BookingStatusEnum bookingStatus)
    {
        if (!Enum.IsDefined(bookingStatus))
        {
            throw new ArgumentException("Denne status findes ikke");
        }

        BookingStatus = bookingStatus;
    }



    public void AddBookingLine(Guid serviceId, Guid employeeId)
    {
        if (BookingLines.Any(e => e.EmployeeId == employeeId))
        {
            throw new InvalidOperationException("Denne medarbejder er allerede booked");
        }

        BookingLine bookingLine = new BookingLine(BookingId, serviceId, employeeId);
        BookingLines.Add(bookingLine);
    }

    public void AddProductLine(ProductEntity product, int quantity)
    {
        ProductLine productLine = new ProductLine(BookingId, product, quantity);
        ProductLines.Add(productLine);
    }


    public void SetOnSite(bool onSite)
    {
        OnSite = onSite;
    }


    public void RemoveBookingLine(BookingLine bookingLine)
    {
        BookingLines.Remove(bookingLine);
    }

    public void RemoveProductLine(ProductLine productLine)
    {
        ProductLines.Remove(productLine);
    }
}
