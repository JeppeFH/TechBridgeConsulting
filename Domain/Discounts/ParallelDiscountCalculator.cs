namespace Domain.Discounts;

/* US13-1 og US13-2 Kører alle beregnere parallelt (CPU-bound) og samler resultatet i ét DiscountResult.
   Beregerne gives med udefra, så en ny rabattype kun kræver en ny IDiscountCalculator (Open/closed) */
public class ParallelDiscountCalculator
{
    private readonly IReadOnlyList<IDiscountCalculator> _calculators;

    public ParallelDiscountCalculator(IEnumerable<IDiscountCalculator> calculators)
    {
        ArgumentNullException.ThrowIfNull(calculators);
        _calculators = calculators.ToList();
    }

    public async Task<DiscountResult> ParallelCalculationAsync(DiscountContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        /* Opretter ny instans pr. beregning */
        DiscountResult result = new DiscountResult();

        /* Task.Run starter hver beregner på deres egen tråd */
        Task[] tasks = _calculators.Select(calculator => Task.Run(() =>
        {
            DiscountCandidate? candidate = calculator.CalculateAsync(context);

            if (candidate is not null)
            {
                result.UpdateIfBetter(candidate);
            }
        }))
        .ToArray();

        /* Venter på at alle beregnere er færdige */
        await Task.WhenAll(tasks);

        return result;
    }
    

    
}
