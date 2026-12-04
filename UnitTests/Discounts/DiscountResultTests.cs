using Domain.Discounts;
using Domain.Enums;

namespace UnitTests.Discounts;

public class DiscountResultTests
{
    [Fact]
    public void When_UpdateIfBetter_BestDiscountCandidate_ShouldWin()
    {
        // ARRANGE
        DiscountResult result = new DiscountResult();
        DiscountCandidate loyalty = new DiscountCandidate(DiscountType.Loyalty, "Stamkundeniveau: Guld (15%", 1620m );
        DiscountCandidate campaign = new DiscountCandidate(DiscountType.Campaign, "Kampagne: Sæson (20%)", 2160m);

        // ACT
        result.UpdateIfBetter(loyalty);
        result.UpdateIfBetter(campaign);

        // ASSERT
        Assert.NotNull(result.Best);
        Assert.Equal(DiscountType.Campaign, result.Best.Type);
        Assert.Equal(2160m, result.Best.DiscountAmount);
    }

    [Fact]
    public void When_UpdateIfBetter_BestDiscountCandidate_ShouldNotBeOverWrittenByWorse()
    {
        // ARRANGE
        DiscountResult result = new DiscountResult();
        result.UpdateIfBetter(new DiscountCandidate(DiscountType.Campaign, "Kampagne: Sæson (20%)", 2160m));

        // ACT
        bool updated = result.UpdateIfBetter(new DiscountCandidate(DiscountType.Loyalty, "Stamkundeniveau: Guld (15%)", 1620m));


        // ASSERT
        Assert.False(updated);
        Assert.Equal(2160m, result.Best?.DiscountAmount);
    }

    /* Trådsikkerhed, Kører mange opdateringer parallelt mange gange, og tjekker om det største
     * beløb altid bliver valgt */
    // Dette beviser vores acceptkriterie i US-13.2 med test af flere omgange.
    [Fact]
    public void When_ManyCandidates_UpdatedInParallel_ShouldAlwaysKeepBest()
    {
        for (int run = 0; run < 100; run++)
        {
            // ARRANGE
            DiscountResult result = new DiscountResult();

            List<DiscountCandidate> candidates = Enumerable.Range(1, 1000)
                    .Select(i => new DiscountCandidate(DiscountType.Campaign, $"Kandidat: {i}", i))
                    .ToList();

            // ACT /* Parallel.ForEach gør at tallene kommer i tilfældig rækkefølge */
            Parallel.ForEach(candidates, candidate => result.UpdateIfBetter(candidate));

            // ASSERT
            Assert.NotNull(result.Best);
            Assert.Equal(1000m, result.Best.DiscountAmount);
        }
    }
}
