using Domain;
using Domain.Discounts;
using Domain.Discounts.Campaign;
using Domain.Discounts.Loyalty;
using Facade.DTO.Discount;
using Facade.Queries.Discount;
using Infrastructure.Interfaces;
using UseCases.Mapping;

namespace UseCases.Queries.Discount;

/* Finder den bedste rabat til en booking. Data hentes først, derefter beregnes den bedste rabat */
public class GetBestDiscountQuery : IGetBestDiscountQuery
{
    private readonly IBookingRepository _bookingRepository;
    private readonly ICampaignRepository _campaignRepository;

    public GetBestDiscountQuery(IBookingRepository bookingRepository, ICampaignRepository campaignRepository)
    {
        _bookingRepository = bookingRepository;
        _campaignRepository = campaignRepository;
    }

    public async Task<DiscountResultDto?> Execute(BestDiscountRequestDto request)
    {
        ArgumentNullException.ThrowIfNull(request);

        /* 1. Henter data (I/O-bound) De to kald kører samtidig, det kan de pga. DbContextFactory*/
        Task<int> completedTask = _bookingRepository.CountCompletedBookings(request.CustomerId);
        Task<List<CampaignEntity>> campaignsTask = _campaignRepository.GetAllAsync();
        await Task.WhenAll(completedTask, campaignsTask);

        /* 2. Saml det beregnerene skal bruge */
        DiscountContext context = new DiscountContext(
            request.BookingDate,
            completedTask.Result,
            request.Lines.Select(l => new DiscountServiceLine(l.ServiceId, l.LineAmount))
            );

        /* 3. Beregn parallelt, og behold den bedste rabat */
        ParallelDiscountCalculator calculator = new ParallelDiscountCalculator(new IDiscountCalculator[]
        {
            new LoyaltyDiscountCalculator(),
            new CampaignDiscountCalculator(campaignsTask.Result)
        });

        DiscountResult result = await calculator.ParallelCalculationAsync(context);

        return result.Best is null ? null : DiscountMapper.ToDto(result.Best);

    }

   
}
