---
Status: Accepteret
Dato: 01.12.2026
Beslutningstager(e): Jeppe
---

# 0004 - Trådsikker opdatering af `DiscountResult` med lock

## Kontekst og problemstilling
Systemet skal automatisk vælge den rabat der er bedst for kunden. Stamkunderabat og kampagnerabat
beregnes parallelt med `Task.Run` og `Task.WhenAll` i `ParallelDiscountCalculator`, og resultatet
skal samles i ét delt `DiscountResult`.

Hver beregner gør det samme. Sammenligner sit tilbud med det bedste indtil nu, og gemmer det nye, hvis
det er større. Det er to trin, først læs og så skriv. Kører to tråde samtidig, kan begge læse
"ingen rabat endnu", og begge skriver. Den sidste vinder, også selvom det er den rabat med det mindste
afslag. Det er en race condition, hvilket giver kunden en forkert pris.

Hvordan sikrer vi at opdateringen af `DiscountResult` er trådsikker?

## Beslutningsdrivere
* Korrekt rabat. Kunden skal altid få den største rabat.
* Casens krav om ét RabatResultat (`DiscountResult`)  og trådsikker opdatering.
* Ydeevnen er mindre vigtig, når der kun er to beregner (stamkunde og kampagne).

## Overvejede muligheder
* lock
* Interlocked.CompareExchange

## Beslutningsudfald
Valgt mulighed: **"lock"**, fordi sammenligning og tildeling af den bedste rabat skal ske som én samlet
handling. Kun én tråd ad gangen kan være inde i låsen, så to beregnere kan ikke læse og skrive samtidig.
Men vi har kun to beregnere så derfor er ventetiden minimal.

## Konsekvenser
* **Godt:** Den største rabat vinder altid uanset hvilken tråd der bliver færdig først. 
* **Godt:** Ingen risiko for deadlock (når to tråde venter på hinanden forevigt). Der er kun én lås, låseobjektet er privat, så ingen anden kode kan
låse på det, og der laves kun en sammenligning og tildeling inde i låsen, ingen metode eller databasekald
* **Skidt:** Tråde skal vente på hinanden. Det er mindre vigtig når vi kun har to beregnere
men kan mærkes på ydeevnen hvis man har flere.
* **Skidt:** Forkert brug af lock kan give deadlock.
Det undgår vi ved at bruge en privat lock-objekt og ikke kalde andre metoder i låsen.

## Kodeeksempel
```csharp
private readonly object _lock = new object();
private DiscountCandidate? _best;

public bool UpdateIfBetter(DiscountCandidate candidate)
{
    lock (_lock)   // kun én tråd ad gangen
    {
        if (_best is null || candidate.DiscountAmount > _best.DiscountAmount)
        {
            _best = candidate;
            return true;
        }

        return false;
    }
}
```

## Fordele og ulemper ved muligheder
### lock
* Fordel: Sammenligning og tildeling af rabatter sker som én samlet handling
* Ulempe: Tråde venter på hinanden, mens låsen er taget. Det kan mærkes ved mange samtidige tråde.

### Interlocked.CompareExchange
* Fordel: Låsefri og hurtig, ingen tråde venter.
* Ulempe: Kræver en løkke der prøver igen hvis en anden tråd nåede først.
