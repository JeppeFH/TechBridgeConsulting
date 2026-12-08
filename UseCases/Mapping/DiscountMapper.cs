using Domain.Discounts;
using Facade.DTO.Discount;

namespace UseCases.Mapping;

public static class DiscountMapper
{
    public static DiscountResultDto ToDto(DiscountCandidate candidate)
    {
        return new DiscountResultDto
        {
            Type = candidate.Type,
            DiscountAmount = candidate.DiscountAmount,
            Description = candidate.Description
        };
    }
}
