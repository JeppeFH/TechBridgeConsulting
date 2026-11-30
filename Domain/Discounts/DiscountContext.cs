namespace Domain.Discounts;

/* Data om bookingen som alle rabatberegnere får */
// Hentes fra databasen før den parallele beregning, så beregneren ikke selv tilgår databasen
// samtidig (DbContext er ikke trådsikker) og så regner de på det samme data.
public class DiscountContext
{
    public DateOnly BookingDate { get; }
    public int CompletedBookingsBefore { get; }
    public IReadOnlyList<DiscountServiceLine> ServiceLines { get; }

    /* Ydelsessummen som stamkunde- og kampagnerabat beregnes af. */
    public decimal ServiceSum => ServiceLines.Sum(l => l.LineAmount);

    public DiscountContext(DateOnly bookingDate, int completedBookingsBefore, IEnumerable<DiscountServiceLine> serviceLines)
    {
        if (completedBookingsBefore < 0) 
        {
            throw new ArgumentOutOfRangeException(nameof(completedBookingsBefore), "Antal bookings kan ikke ligge være negativt.");
        }

        ArgumentNullException.ThrowIfNull(serviceLines);

        BookingDate = bookingDate;
        CompletedBookingsBefore = completedBookingsBefore;
        ServiceLines = serviceLines.ToList();
    }
}
