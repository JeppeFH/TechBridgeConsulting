using Facade.DTO.Discount;

namespace Facade.Queries.Discount;

public interface IGetBestDiscountQuery
{
    Task<DiscountResultDto?> Execute(BestDiscountRequestDto request);
}
