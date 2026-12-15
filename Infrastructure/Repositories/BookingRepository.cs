using Domain;
using Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;
using Domain.Enums;

namespace Infrastructure.Repositories;

public class BookingRepository : IBookingRepository
{
    private readonly IDbContextFactory<AppDbContext> _contextFactory;

    public BookingRepository(IDbContextFactory<AppDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<BookingEntity?> GetById(Guid bookingId)
    {

        using AppDbContext context = _contextFactory.CreateDbContext();

        return await context.Bookings
            .AsNoTracking()
            .Include(e => e.BookingLines)
            .Include(e => e.ProductLines)
            .FirstOrDefaultAsync(e => e.BookingId == bookingId);
    }

    public async Task<List<BookingEntity>> GetAll()
    {
        using AppDbContext context = _contextFactory.CreateDbContext();

        return await context.Bookings
            .AsNoTracking()
            .Include(e => e.BookingLines)
            .Include(e => e.ProductLines)
            .OrderBy(e => e.Date)
            .ToListAsync();
    }

    public async Task Add(BookingEntity booking)
    {
        using AppDbContext context = _contextFactory.CreateDbContext();

        context.Bookings.Add(booking);
        await context.SaveChangesAsync();
    }

    public async Task Update(BookingEntity booking)
    {
        using AppDbContext context = _contextFactory.CreateDbContext();


        BookingEntity? existing = await context.Bookings
            .Include(e => e.BookingLines)
            .Include(e => e.ProductLines)
            .FirstOrDefaultAsync(e => e.BookingId == booking.BookingId);

        if (existing is null)
        {
            throw new InvalidOperationException("Denne booking findes ikke.");
        }

        existing.SetBookingStatus(booking.BookingStatus);
        existing.SetOnSite(booking.OnSite);

        if (existing.Date != booking.Date)
        {
            existing.SetDate(booking.Date);
        }


        foreach (BookingLine line in existing.BookingLines.ToList())
        {
            if (!booking.BookingLines.Any(e => e.BookingLineId == line.BookingLineId))
            {
                existing.RemoveBookingLine(line);
                context.Remove(line);
            }
        }

        foreach (ProductLine line in existing.ProductLines.ToList())
        {
            if (!booking.ProductLines.Any(e => e.ProductLineId == line.ProductLineId))
            {
                existing.RemoveProductLine(line);
                context.Remove(line);
            }
        }

        foreach (BookingLine line in booking.BookingLines)
        {
            bool existingLine = existing.BookingLines.Any(e => e.BookingLineId == line.BookingLineId);

            /* Nye linjer (inkl. opdaterede, som har fået ny id) tilføjes. Eksisterende linjer er uændret */
            if (!existingLine)
            {
                existing.BookingLines.Add(line);
                context.Add(line);
            }
        }

        foreach (ProductLine line in booking.ProductLines)
        {
            ProductLine? existingLine = existing.ProductLines.FirstOrDefault(e => e.ProductLineId == line.ProductLineId);

            if (existingLine is null)
            {
                existing.ProductLines.Add(line);
                context.Add(line);
            }
            else
            {
                existingLine.ChangeQuantity(line.Quantity);
            }

        }

        existing.ApplyDiscountToBooking(booking.DiscountDescription ?? string.Empty,
                                        booking.DiscountAmount);

        await context.SaveChangesAsync();
    }

    public async Task<bool> IsEmployeeBooked(Guid employeeId, DateOnly date, Guid? excludedBookingId = null)
    {
        using AppDbContext context = _contextFactory.CreateDbContext();

        return await context.Bookings
            .Where(e => e.Date == date)
            .Where(e => e.BookingStatus != BookingStatusEnum.Cancelled && e.BookingStatus != BookingStatusEnum.Absent)
            .Where(e => excludedBookingId == null || e.BookingId != excludedBookingId)
            .AnyAsync(e => e.BookingLines.Any(line => line.EmployeeId == employeeId));
    }

    public async Task<int> CountCompletedBookings(Guid customerId)
    {
        using AppDbContext context = _contextFactory.CreateDbContext();
        return await context.Bookings.CountAsync(b => b.CustomerId == customerId && b.BookingStatus == BookingStatusEnum.Completed);
    }

    public async Task<Dictionary<Guid, int>> CountCompletedBookingsPerCustomer()
    {
        using AppDbContext context = _contextFactory.CreateDbContext();

        return await context.Bookings
            .Where(b => b.BookingStatus == BookingStatusEnum.Completed)
            .GroupBy(b => b.CustomerId)
            .Select(b => new { CustomerId = b.Key, Count = b.Count() })
            .ToDictionaryAsync(b => b.CustomerId, b => b.Count);
    }
}
