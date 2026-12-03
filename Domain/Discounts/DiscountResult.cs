namespace Domain.Discounts;

/* RabatResultat, beholderen som gemmer/samler de forskellige parallele rabatberegnere og beholder det bedste */
// Der oprettes én instans pr. rabatberegning. Den må ikke være static, ellers kan beregninger
// fra forskellige bookinger blande sig.
public class DiscountResult
{
    /* Object som bruges til at låse med. Kun én tråd kan være inde i en lock af gangen */
    private readonly object _lock = new object();

    private DiscountCandidate? _best;

    /* Den bedste rabat indtil nu. Null hvis ingen beregner har givet rabat */
    public DiscountCandidate? Best
    {
        get
        {
            lock (_lock)
            {
                return _best;
            }
        }
    }

    /* Sammenligner den bedste kandidat med nye (hvis der kommer) og gemmer derefter udfra den der er bedst */
    public bool UpdateIfBetter(DiscountCandidate candidate)
    {
        ArgumentNullException.ThrowIfNull(candidate);

        lock (_lock)
        {
            if (_best is null || candidate.DiscountAmount > _best.DiscountAmount)
            {
                _best = candidate;
                return true;
            }

            return false;
        }
    }

}
