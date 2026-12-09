using Domain;
using Facade.Commands.Booking;
using Facade.DTO.Booking;
using Facade.DTO.Product;
using Infrastructure.Interfaces;
using Domain.Enums;

namespace UseCases.Commands.Booking;

public class UpdateBookingUseCase : IUpdateBookingUseCase
{
    private readonly IBookingRepository _bookingRepository;
    private readonly IProductRepository _productRepository;
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IServiceRepository _serviceRepository;

    public UpdateBookingUseCase(
        IBookingRepository bookingRepository,
        IProductRepository productRepository,
        IEmployeeRepository employeeRepository,
        IServiceRepository serviceRepository
        )
    {
        _bookingRepository = bookingRepository;
        _productRepository = productRepository;
        _employeeRepository = employeeRepository;
        _serviceRepository = serviceRepository;
    }

    public async Task Execute(UpdateBookingDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);

        if (dto.BookingLines.Count == 0)
        {
            throw new ArgumentException("Der skal være mindst en bookingLinje");
        }

        BookingEntity? booking = await _bookingRepository.GetById(dto.BookingId);

        if (booking is null)
        {
            throw new InvalidOperationException("Denne booking findes ikke");
        }

        List<Guid> employeeIds = new();

        foreach (UpdateBookingLineDto line in dto.BookingLines)
        {
            if (employeeIds.Contains(line.EmployeeId))
            {
                throw new InvalidOperationException("Denne medarbejder er allerede booked");

            }

            employeeIds.Add(line.EmployeeId);

            if (dto.BookingStatus != BookingStatusEnum.Cancelled && dto.BookingStatus != BookingStatusEnum.Absent)
            {
                bool isBooked = await _bookingRepository.IsEmployeeBooked(line.EmployeeId, dto.Date, dto.BookingId);

                if (isBooked)
                {
                    throw new InvalidOperationException("Denne medarbejder er allerede booked");
                }
            }
        }

        booking.SetBookingStatus(dto.BookingStatus);
        booking.SetOnSite(dto.OnSite);

        if (booking.Date != dto.Date)
        {
            booking.SetDate(dto.Date);
        }

        /* Fjern linjer der er slettet eller hvor medarbejder/ydelser er ændret */
        // En skiftet linje fjernes og tilføjes som en ny linje, så den f.eks. får ny timepris
        foreach (BookingLine line in booking.BookingLines.ToList())
        {
            UpdateBookingLineDto? existingLine = dto.BookingLines.FirstOrDefault(e => e.BookingLineId == line.BookingLineId);

            bool isRemoved = existingLine is null;
            bool isChanged = existingLine is not null
                && (existingLine.ServiceId != line.ServiceId || existingLine.EmployeeId != line.EmployeeId);

            if (isRemoved || isChanged)
            {
                booking.RemoveBookingLine(line);
            }
        }

        /* Tilføje nye linjer, og de skiftede linjer med beregnet timepris */
        // Uændret linjer findes stadig i booking.BookingLines, og beholder deres gamle timepris
        foreach (UpdateBookingLineDto line in dto.BookingLines)
        {
            bool stillOnBooking = booking.BookingLines.Any(b => b.BookingLineId == line.BookingLineId);

            if (stillOnBooking)
            {
                continue;
            }

            decimal hourlyRate = await CalculateHourlyRate(line.ServiceId, line.EmployeeId);
            booking.AddBookingLine(line.ServiceId, line.EmployeeId, hourlyRate);
        }

        
        foreach (ProductLine line in booking.ProductLines.ToList())
        {
            if (!dto.ProductLines.Any(e => e.ProductLineId == line.ProductLineId))
            {
                booking.RemoveProductLine(line);
            }
        }

        foreach (UpdateProductLineDto line in dto.ProductLines)
        {
            if (line.ProductLineId is null)
            {
                ProductEntity? product = await _productRepository.GetById(line.ProductId);

                if (product is null)
                {
                    throw new InvalidOperationException("Dette produkt findes ikke");
                }

                booking.AddProductLine(product, line.Quantity);

            }
            else
            {
                ProductLine? existingLine = booking.ProductLines.FirstOrDefault(e => e.ProductLineId == line.ProductLineId);

                if (existingLine is null)
                {
                    throw new InvalidOperationException("Denne produktlinje findes ikke");
                }

                if (existingLine.ProductId != line.ProductId)
                {
                    throw new InvalidOperationException("Produktet kan ikke ændres");
                }

                existingLine.ChangeQuantity(line.Quantity);
            }
        }

        await _bookingRepository.Update(booking);
    }

    /* Henter medarbejdere og ydelser og beregner timepriser */
    private async Task<decimal> CalculateHourlyRate(Guid serviceId, Guid employeeId)
    {
        EmployeeEntity? employee = await _employeeRepository.GetById(employeeId);
        ServiceEntity? service = await _serviceRepository.GetByIdAsync(serviceId);

        if (employee is null || service is null)
        {
            throw new InvalidOperationException("Medarbejder eller ydelse findes ikke.");
        }

        if (!employee.CanPerform(service.ServiceId))
        {
            throw new InvalidOperationException("Medarbejderen kan ikke udføre denne ydelse.");
        }

        return employee.CalculateHourlyRate(service.StandardHourlyRate);
    }
}
